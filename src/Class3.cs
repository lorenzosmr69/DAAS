using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using IBApi;

internal sealed class Class3 : EWrapper
{
	private sealed class Class4
	{
		public Action<int> action_0;

		public int int_0;

		internal void method_0(object object_0)
		{
			action_0(int_0);
		}
	}

	private sealed class Class5
	{
		public Action<Class154> action_0;

		public string string_0;

		public string string_1;

		public string string_2;

		public string string_3;

		internal void method_0(object object_0)
		{
			action_0(new Class154(string_0, string_1, string_2, string_3));
		}
	}

	private sealed class Class6
	{
		public Action<int, string> action_0;

		public int int_0;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(int_0, string_0);
		}
	}

	private sealed class Class7
	{
		public Action<int, int, string> action_0;

		public int int_0;

		public int int_1;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(int_0, int_1, string_0);
		}
	}

	private sealed class Class8
	{
		public Action<Class316> action_0;

		public int int_0;

		public int int_1;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(new Class316(int_0, int_1, string_0));
		}
	}

	private sealed class Class9
	{
		public Action<Class529> action_0;

		public int int_0;

		public int int_1;

		public int int_2;

		public int int_3;

		public double double_0;

		public decimal decimal_0;

		public string string_0;

		public bool bool_0;

		internal void method_0(object object_0)
		{
			action_0(new Class529(int_0, int_1, int_2, int_3, double_0, decimal_0, string_0, bool_0));
		}
	}

	private sealed class Class10
	{
		public Action<int> action_0;

		public int int_0;

		internal void method_0(object object_0)
		{
			action_0(int_0);
		}
	}

	private sealed class Class11
	{
		public Action<Class307> action_0;

		public int int_0;

		public string string_0;

		public string string_1;

		public string string_2;

		public string string_3;

		public string string_4;

		internal void method_0(object object_0)
		{
			action_0(new Class307(int_0, string_0, string_1, string_2, string_3, string_4));
		}
	}

	private sealed class Class12
	{
		public HistoricalTick historicalTick_0;

		public Class39 class39_0;

		internal void method_0(object object_0)
		{
			class39_0.action_0(new Class195(class39_0.int_0, historicalTick_0.Time, historicalTick_0.Price, historicalTick_0.Size));
		}
	}

	private sealed class Class13
	{
		public Action<bool, string> action_0;

		public bool bool_0;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(bool_0, string_0);
		}
	}

	private sealed class Class14
	{
		public Action<Class332> action_0;

		public int int_0;

		public long long_0;

		public double double_0;

		internal void method_0(object object_0)
		{
			action_0(new Class332(int_0, long_0, double_0));
		}
	}

	private sealed class Class15
	{
		public Action<int> action_0;

		public int int_0;

		internal void method_0(object object_0)
		{
			action_0(int_0);
		}
	}

	private sealed class Class16
	{
		public Action<Class235> action_0;

		public int int_0;

		public ContractDescription[] contractDescription_0;

		internal void method_0(object object_0)
		{
			action_0(new Class235(int_0, contractDescription_0));
		}
	}

	private sealed class Class17
	{
		public Action action_0;

		internal void method_0(object object_0)
		{
			action_0();
		}
	}

	private sealed class Class18
	{
		public Action<Class489> action_0;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(new Class489(string_0));
		}
	}

	private sealed class Class19
	{
		public Action action_0;

		internal void method_0(object object_0)
		{
			action_0();
		}
	}

	private sealed class Class20
	{
		public Action<Class377> action_0;

		public int int_0;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(new Class377(int_0, string_0));
		}
	}

	private sealed class Class21
	{
		public Action<int, Dictionary<int, KeyValuePair<string, char>>> action_0;

		public int int_0;

		public Dictionary<int, KeyValuePair<string, char>> dictionary_0;

		internal void method_0(object object_0)
		{
			action_0(int_0, dictionary_0);
		}
	}

	private sealed class Class22
	{
		public Action<Class520> action_0;

		public int int_0;

		public Bar bar_0;

		internal void method_0(object object_0)
		{
			action_0(new Class520(int_0, bar_0));
		}
	}

	private sealed class Class23
	{
		public Action<Class364> action_0;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(new Class364(string_0));
		}
	}

	private sealed class Class24
	{
		public Action action_0;

		internal void method_0(object object_0)
		{
			action_0();
		}
	}

	private sealed class Class25
	{
		public Action<int, string> action_0;

		public int int_0;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(int_0, string_0);
		}
	}

	private sealed class Class26
	{
		public Action<Class515> action_0;

		public int int_0;

		public double double_0;

		public double double_1;

		public double double_2;

		internal void method_0(object object_0)
		{
			action_0(new Class515(int_0, double_0, double_1, double_2));
		}
	}

	private sealed class Class27
	{
		public Action<string> action_0;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(string_0);
		}
	}

	private sealed class Class28
	{
		public Class3 class3_0;

		public Action<Class357> action_0;

		public int int_0;

		internal void method_0(HistoricalTickLast historicalTickLast_0)
		{
			Class82 @class = new Class82();
			@class.class28_0 = this;
			@class.historicalTickLast_0 = historicalTickLast_0;
			class3_0.synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	private sealed class Class29
	{
		public Action<Class425> action_0;

		public int int_0;

		public int int_1;

		public decimal decimal_0;

		internal void method_0(object object_0)
		{
			action_0(new Class425(int_0, int_1, decimal_0));
		}
	}

	private sealed class Class30
	{
		public Action<Class442> action_0;

		public int int_0;

		public string string_0;

		public int int_1;

		public string string_1;

		public string string_2;

		public HashSet<string> hashSet_0;

		public HashSet<double> hashSet_1;

		internal void method_0(object object_0)
		{
			action_0(new Class442(int_0, string_0, int_1, string_1, string_2, hashSet_0, hashSet_1));
		}
	}

	private sealed class Class31
	{
		public Action<Class322> action_0;

		public int int_0;

		public Contract contract_0;

		public Execution execution_0;

		internal void method_0(object object_0)
		{
			action_0(new Class322(int_0, contract_0, execution_0));
		}
	}

	private sealed class Class32
	{
		public Action<Class204> action_0;

		public int int_0;

		internal void method_0(object object_0)
		{
			action_0(new Class204(int_0));
		}
	}

	private sealed class Class33
	{
		public Action<int, string> action_0;

		public int int_0;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(int_0, string_0);
		}
	}

	private sealed class Class34
	{
		public Action<int, int, string> action_0;

		public int int_0;

		public int int_1;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(int_0, int_1, string_0);
		}
	}

	private sealed class Class35
	{
		public Action action_0;

		internal void method_0(object object_0)
		{
			action_0();
		}
	}

	private sealed class Class36
	{
		public Action<Class529> action_0;

		public int int_0;

		public int int_1;

		public int int_2;

		public int int_3;

		public double double_0;

		public decimal decimal_0;

		internal void method_0(object object_0)
		{
			action_0(new Class529(int_0, int_1, int_2, int_3, double_0, decimal_0, string.Empty, bool_1: false));
		}
	}

	private sealed class Class37
	{
		public Action<Class556> action_0;

		public int int_0;

		public int int_1;

		public ContractDetails contractDetails_0;

		public string string_0;

		public string string_1;

		public string string_2;

		public string string_3;

		internal void method_0(object object_0)
		{
			action_0(new Class556(int_0, int_1, contractDetails_0, string_0, string_1, string_2, string_3));
		}
	}

	private sealed class Class38
	{
		public Action<int, int, string, string, Exception> action_0;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(0, 0, string_0, null, null);
		}
	}

	private sealed class Class39
	{
		public Class3 class3_0;

		public Action<Class195> action_0;

		public int int_0;

		internal void method_0(HistoricalTick historicalTick_0)
		{
			Class12 @class = new Class12();
			@class.class39_0 = this;
			@class.historicalTick_0 = historicalTick_0;
			class3_0.synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	private sealed class Class40
	{
		public int int_0;

		public TaskCompletionSource<Contract> taskCompletionSource_0;

		public Class3 class3_0;

		public Action<int, int, string, string, Exception> action_0;

		public Action<Class111> action_1;

		public Action<int> action_2;

		internal void method_0(int int_1, int int_2, string string_0, string string_1, Exception exception_0)
		{
			if (int_0 == int_1)
			{
				taskCompletionSource_0.SetResult(null);
			}
		}

		internal void method_1(Class111 class111_0)
		{
			if (class111_0.method_2() == int_0)
			{
				taskCompletionSource_0.SetResult(class111_0.method_0().Contract);
			}
		}

		internal void method_2(int int_1)
		{
			if (int_0 == int_1 && !taskCompletionSource_0.Task.IsCompleted)
			{
				taskCompletionSource_0.SetResult(null);
			}
		}

		internal void method_3(Task<Contract> task_0)
		{
			class3_0.action_0 = action_0;
			class3_0.action_22 = action_1;
			class3_0.action_23 = action_2;
		}
	}

	private sealed class Class41
	{
		public Action<Class509> action_0;

		public int int_0;

		public long long_0;

		public double double_0;

		public double double_1;

		public decimal decimal_0;

		public decimal decimal_1;

		public TickAttribBidAsk tickAttribBidAsk_0;

		internal void method_0(object object_0)
		{
			action_0(new Class509(int_0, long_0, double_0, double_1, decimal_0, decimal_1, tickAttribBidAsk_0));
		}
	}

	private sealed class Class42
	{
		public Action<int, int, double, string, double, int, string, double, double> action_0;

		public int int_0;

		public int int_1;

		public double double_0;

		public string string_0;

		public double double_1;

		public int int_2;

		public string string_1;

		public double double_2;

		public double double_3;

		internal void method_0(object object_0)
		{
			action_0(int_0, int_1, double_0, string_0, double_1, int_2, string_1, double_2, double_3);
		}
	}

	private sealed class Class43
	{
		public Action<FamilyCode[]> action_0;

		public FamilyCode[] familyCode_0;

		internal void method_0(object object_0)
		{
			action_0(familyCode_0);
		}
	}

	private sealed class Class44
	{
		public Action<Class450> action_0;

		public int int_0;

		public Contract contract_0;

		public Order order_0;

		public OrderState orderState_0;

		internal void method_0(object object_0)
		{
			action_0(new Class450(int_0, contract_0, order_0, orderState_0));
		}
	}

	private sealed class Class45
	{
		public Action<int, DeltaNeutralContract> action_0;

		public int int_0;

		public DeltaNeutralContract deltaNeutralContract_0;

		internal void method_0(object object_0)
		{
			action_0(int_0, deltaNeutralContract_0);
		}
	}

	private sealed class Class46
	{
		public Action<Class456> action_0;

		public Contract contract_0;

		public Order order_0;

		public OrderState orderState_0;

		internal void method_0(object object_0)
		{
			action_0(new Class456(contract_0, order_0, orderState_0));
		}
	}

	private sealed class Class47
	{
		public Action<Class345> action_0;

		public int int_0;

		public bool bool_0;

		internal void method_0(object object_0)
		{
			action_0(new Class345(int_0, bool_0));
		}
	}

	private sealed class Class48
	{
		public Action<Class458> action_0;

		public int int_0;

		public long long_0;

		public string string_0;

		public string string_1;

		public string string_2;

		public string string_3;

		internal void method_0(object object_0)
		{
			action_0(new Class458(int_0, long_0, string_0, string_1, string_2, string_3));
		}
	}

	private sealed class Class49
	{
		public Action<Class454> action_0;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(new Class454(string_0));
		}
	}

	private sealed class Class50
	{
		public Action<Class337> action_0;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(new Class337(string_0));
		}
	}

	private sealed class Class51
	{
		public Action<Class199> action_0;

		public string string_0;

		public Contract contract_0;

		public decimal decimal_0;

		public double double_0;

		internal void method_0(object object_0)
		{
			action_0(new Class199(string_0, contract_0, decimal_0, double_0));
		}
	}

	private sealed class Class52
	{
		public Action<int, int, string, string, Exception> action_0;

		public Exception exception_0;

		internal void method_0(object object_0)
		{
			action_0(0, 0, null, null, exception_0);
		}
	}

	private sealed class Class53
	{
		public Action<GClass7> action_0;

		public int int_0;

		public PriceIncrement[] priceIncrement_0;

		internal void method_0(object object_0)
		{
			action_0(new GClass7(int_0, priceIncrement_0));
		}
	}

	private sealed class Class54
	{
		public Action<Class327> action_0;

		public int int_0;

		public ContractDetails contractDetails_0;

		internal void method_0(object object_0)
		{
			action_0(new Class327(int_0, contractDetails_0));
		}
	}

	private sealed class Class55
	{
		public HistoricalTickBidAsk historicalTickBidAsk_0;

		public Class93 class93_0;

		internal void method_0(object object_0)
		{
			class93_0.action_0(new Class266(class93_0.int_0, historicalTickBidAsk_0.Time, historicalTickBidAsk_0.TickAttribBidAsk, historicalTickBidAsk_0.PriceBid, historicalTickBidAsk_0.PriceAsk, historicalTickBidAsk_0.SizeBid, historicalTickBidAsk_0.SizeAsk));
		}
	}

	private sealed class Class56
	{
		public Action<string> action_0;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(string_0);
		}
	}

	private sealed class Class57
	{
		public Action<int, int, string, string, Exception> action_0;

		public int int_0;

		public int int_1;

		public string string_0;

		public string string_1;

		internal void method_0(object object_0)
		{
			action_0(int_0, int_1, string_0, string_1, null);
		}
	}

	private sealed class Class58
	{
		public Action<int> action_0;

		public int int_0;

		internal void method_0(object object_0)
		{
			action_0(int_0);
		}
	}

	private sealed class Class59
	{
		public Action<Class502> action_0;

		public int int_0;

		public string string_0;

		public string string_1;

		public string string_2;

		public string string_3;

		internal void method_0(object object_0)
		{
			action_0(new Class502(int_0, string_0, string_1, string_2, string_3));
		}
	}

	private sealed class Class60
	{
		public Action<int, string> action_0;

		public int int_0;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(int_0, string_0);
		}
	}

	private sealed class Class61
	{
		public Action<Class520> action_0;

		public int int_0;

		public Bar bar_0;

		internal void method_0(object object_0)
		{
			action_0(new Class520(int_0, bar_0));
		}
	}

	private sealed class Class62
	{
		public Action<NewsProvider[]> action_0;

		public NewsProvider[] newsProvider_0;

		internal void method_0(object object_0)
		{
			action_0(newsProvider_0);
		}
	}

	private sealed class Class63
	{
		public Action<Class295> action_0;

		public int int_0;

		public int int_1;

		internal void method_0(object object_0)
		{
			action_0(new Class295(int_0, int_1));
		}
	}

	private sealed class Class64
	{
		public Action<string> action_0;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(string_0);
		}
	}

	private sealed class Class65
	{
		public Action<int> action_0;

		public int int_0;

		internal void method_0(object object_0)
		{
			action_0(int_0);
		}
	}

	private sealed class Class66
	{
		public Action<Class360> action_0;

		public int int_0;

		public decimal decimal_0;

		public double double_0;

		public double double_1;

		public double double_2;

		public double double_3;

		internal void method_0(object object_0)
		{
			action_0(new Class360(int_0, decimal_0, double_0, double_1, double_2, double_3));
		}
	}

	private sealed class Class67
	{
		public Action<string, string> action_0;

		public string string_0;

		public string string_1;

		internal void method_0(object object_0)
		{
			action_0(string_0, string_1);
		}
	}

	private sealed class Class68
	{
		public Action<Class2> action_0;

		public int int_0;

		public int int_1;

		public long long_0;

		public double double_0;

		public decimal decimal_0;

		public TickAttribLast tickAttribLast_0;

		public string string_0;

		public string string_1;

		internal void method_0(object object_0)
		{
			action_0(new Class2(int_0, int_1, long_0, double_0, decimal_0, tickAttribLast_0, string_0, string_1));
		}
	}

	private sealed class Class69
	{
		public Action<int, int, double> action_0;

		public int int_0;

		public int int_1;

		public double double_0;

		internal void method_0(object object_0)
		{
			action_0(int_0, int_1, double_0);
		}
	}

	private sealed class Class70
	{
		public Action<Class370> action_0;

		public int int_0;

		public SoftDollarTier[] softDollarTier_0;

		internal void method_0(object object_0)
		{
			action_0(new Class370(int_0, softDollarTier_0));
		}
	}

	private sealed class Class71
	{
		public Action<Class111> action_0;

		public int int_0;

		public ContractDetails contractDetails_0;

		internal void method_0(object object_0)
		{
			action_0(new Class111(int_0, contractDetails_0));
		}
	}

	private sealed class Class72
	{
		public Action<Class424> action_0;

		public int int_0;

		public int int_1;

		public int int_2;

		public double double_0;

		public double double_1;

		public double double_2;

		public double double_3;

		public double double_4;

		public double double_5;

		public double double_6;

		public double double_7;

		internal void method_0(object object_0)
		{
			action_0(new Class424(int_0, int_1, int_2, double_0, double_1, double_2, double_3, double_4, double_5, double_6, double_7));
		}
	}

	private sealed class Class73
	{
		public Action<Class423> action_0;

		public int int_0;

		public int int_1;

		public double double_0;

		public TickAttrib tickAttrib_0;

		internal void method_0(object object_0)
		{
			action_0(new Class423(int_0, int_1, double_0, tickAttrib_0));
		}
	}

	private sealed class Class74
	{
		public Action<Class242> action_0;

		public int int_0;

		public HistogramEntry[] histogramEntry_0;

		internal void method_0(object object_0)
		{
			action_0(new Class242(int_0, histogramEntry_0));
		}
	}

	private sealed class Class75
	{
		public Action<Class118> action_0;

		public int int_0;

		public double double_0;

		public string string_0;

		public int int_1;

		internal void method_0(object object_0)
		{
			action_0(new Class118(int_0, double_0, string_0, int_1));
		}
	}

	private sealed class Class76
	{
		public Action<Class105> action_0;

		public int int_0;

		public string string_0;

		public string string_1;

		internal void method_0(object object_0)
		{
			action_0(new Class105(int_0, string_0, string_1));
		}
	}

	private sealed class Class77
	{
		public Action<Class449> action_0;

		public int int_0;

		public string string_0;

		public decimal decimal_0;

		public decimal decimal_1;

		public double double_0;

		public int int_1;

		public int int_2;

		public double double_1;

		public int int_3;

		public string string_1;

		public double double_2;

		internal void method_0(object object_0)
		{
			action_0(new Class449(int_0, string_0, decimal_0, decimal_1, double_0, int_1, int_2, double_1, int_3, string_1, double_2));
		}
	}

	private sealed class Class78
	{
		public Action<Class521> action_0;

		public int int_0;

		public long long_0;

		public double double_0;

		public double double_1;

		public double double_2;

		public double double_3;

		public decimal decimal_0;

		public decimal decimal_1;

		public int int_1;

		internal void method_0(object object_0)
		{
			action_0(new Class521(int_0, long_0, double_0, double_1, double_2, double_3, decimal_0, decimal_1, int_1));
		}
	}

	private sealed class Class79
	{
		public Action<Class429> action_0;

		public int int_0;

		public string string_0;

		public string string_1;

		public Contract contract_0;

		public decimal decimal_0;

		public double double_0;

		internal void method_0(object object_0)
		{
			action_0(new Class429(int_0, string_0, string_1, contract_0, decimal_0, double_0));
		}
	}

	private sealed class Class80
	{
		public Action<long> action_0;

		public long long_0;

		internal void method_0(object object_0)
		{
			action_0(long_0);
		}
	}

	private sealed class Class81
	{
		public Action<bool, string> action_0;

		public bool bool_0;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(bool_0, string_0);
		}
	}

	private sealed class Class82
	{
		public HistoricalTickLast historicalTickLast_0;

		public Class28 class28_0;

		internal void method_0(object object_0)
		{
			class28_0.action_0(new Class357(class28_0.int_0, historicalTickLast_0.Time, historicalTickLast_0.TickAttribLast, historicalTickLast_0.Price, historicalTickLast_0.Size, historicalTickLast_0.Exchange, historicalTickLast_0.SpecialConditions));
		}
	}

	private sealed class Class83
	{
		public Action<int, int, string> action_0;

		public int int_0;

		public int int_1;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(int_0, int_1, string_0);
		}
	}

	private sealed class Class84
	{
		public Action<int> action_0;

		public int int_0;

		internal void method_0(object object_0)
		{
			action_0(int_0);
		}
	}

	private sealed class Class85
	{
		public Action<CommissionReport> action_0;

		public CommissionReport commissionReport_0;

		internal void method_0(object object_0)
		{
			action_0(commissionReport_0);
		}
	}

	private sealed class Class86
	{
		public Action<Class179> action_0;

		public Contract contract_0;

		public decimal decimal_0;

		public double double_0;

		public double double_1;

		public double double_2;

		public double double_3;

		public double double_4;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(new Class179(contract_0, decimal_0, double_0, double_1, double_2, double_3, double_4, string_0));
		}
	}

	private sealed class Class87
	{
		public Action<Class480> action_0;

		public int int_0;

		public string string_0;

		public string string_1;

		public string string_2;

		public HistoricalSession[] historicalSession_0;

		internal void method_0(object object_0)
		{
			action_0(new Class480(int_0, string_0, string_1, string_2, historicalSession_0));
		}
	}

	private sealed class Class88
	{
		public int int_0;

		public TaskCompletionSource<Contract[]> taskCompletionSource_0;

		public List<Contract> list_0;

		public Class3 class3_0;

		public Action<int, int, string, string, Exception> action_0;

		public Action<Class111> action_1;

		public Action<int> action_2;

		internal void method_0(int int_1, int int_2, string string_0, string string_1, Exception exception_0)
		{
			if (int_0 == int_1)
			{
				taskCompletionSource_0.SetResult(new Contract[0]);
			}
		}

		internal void method_1(Class111 class111_0)
		{
			if (int_0 == class111_0.method_2())
			{
				list_0.Add(class111_0.method_0().Contract);
			}
		}

		internal void method_2(int int_1)
		{
			if (int_0 == int_1)
			{
				taskCompletionSource_0.SetResult(list_0.ToArray());
			}
		}

		internal void method_3(Task<Contract[]> task_0)
		{
			class3_0.action_0 = action_0;
			class3_0.action_22 = action_1;
			class3_0.action_23 = action_2;
		}
	}

	private sealed class Class89
	{
		public Action<Class188> action_0;

		public int int_0;

		public string string_0;

		public string string_1;

		public string string_2;

		public string string_3;

		internal void method_0(object object_0)
		{
			action_0(new Class188(int_0, string_0, string_1, string_2, string_3));
		}
	}

	private sealed class Class90
	{
		public Action<int, int, string, string> action_0;

		public int int_0;

		public int int_1;

		public string string_0;

		public string string_1;

		internal void method_0(object object_0)
		{
			action_0(int_0, int_1, string_0, string_1);
		}
	}

	private sealed class Class91
	{
		public Action<Class560> action_0;

		public int int_0;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(new Class560(int_0, string_0));
		}
	}

	private sealed class Class92
	{
		public Action<int> action_0;

		public int int_0;

		internal void method_0(object object_0)
		{
			action_0(int_0);
		}
	}

	private sealed class Class93
	{
		public Class3 class3_0;

		public Action<Class266> action_0;

		public int int_0;

		internal void method_0(HistoricalTickBidAsk historicalTickBidAsk_0)
		{
			Class55 @class = new Class55();
			@class.class93_0 = this;
			@class.historicalTickBidAsk_0 = historicalTickBidAsk_0;
			class3_0.synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	private sealed class Class94
	{
		public Action<int, string> action_0;

		public int int_0;

		public string string_0;

		internal void method_0(object object_0)
		{
			action_0(int_0, string_0);
		}
	}

	private sealed class Class95
	{
		public Action<Class237> action_0;

		public long long_0;

		public int int_0;

		public int int_1;

		internal void method_0(object object_0)
		{
			action_0(new Class237(long_0, int_0, int_1));
		}
	}

	private sealed class Class96
	{
		public Action<Class383> action_0;

		internal void method_0(object object_0)
		{
			action_0(new Class383(bool_1: true));
		}
	}

	private sealed class Class97
	{
		public Action<DepthMktDataDescription[]> action_0;

		public DepthMktDataDescription[] depthMktDataDescription_0;

		internal void method_0(object object_0)
		{
			action_0(depthMktDataDescription_0);
		}
	}

	private int int_0;

	private SynchronizationContext synchronizationContext_0;

	private EClientSocket eclientSocket_0;

	private int int_1;

	private Action<int, int, string, string, Exception> action_0;

	private Action action_1;

	private Action<long> action_2;

	private Action<Class423> action_3;

	private Action<Class425> action_4;

	private Action<int, int, string> action_5;

	private Action<int, int, double> action_6;

	private Action<int, int, double, string, double, int, string, double, double> action_7;

	private Action<int> action_8;

	private Action<Class383> action_9;

	private Action<int, DeltaNeutralContract> action_10;

	private Action<Class489> action_11;

	private Action<Class424> action_12;

	private Action<Class502> action_13;

	private Action<Class204> action_14;

	private Action<Class154> action_15;

	private Action<Class179> action_16;

	private Action<Class337> action_17;

	private Action<Class364> action_18;

	private Action<Class449> action_19;

	private Action<Class450> action_20;

	private Action action_21;

	private Action<Class111> action_22;

	private Action<int> action_23;

	private Action<Class322> action_24;

	private Action<int> action_25;

	private Action<CommissionReport> action_26;

	private Action<Class454> action_27;

	private Action<Class520> action_28;

	private Action<Class105> action_29;

	private Action<Class295> action_30;

	private Action<Class529> action_31;

	private Action<Class529> action_32;

	private Action<int, int, string, string> action_33;

	private Action<Class199> action_34;

	private Action action_35;

	private Action<Class521> action_36;

	private Action<string> action_37;

	private Action<Class556> action_38;

	private Action<int> action_39;

	private Action<Class560> action_40;

	private Action<Class327> action_41;

	private Action<string> action_42;

	private Action<bool, string> action_43;

	private Action<string, string> action_44;

	private Action<bool, string> action_45;

	private Action<int, string> action_46;

	private Action<int, string> action_47;

	private Action<Class429> action_48;

	private Action<int> action_49;

	private Action<Class307> action_50;

	private Action<int> action_51;

	private Action<Class442> action_52;

	private Action<int> action_53;

	private Action<Class370> action_54;

	private Action<FamilyCode[]> action_55;

	private Action<Class235> action_56;

	private Action<DepthMktDataDescription[]> action_57;

	private Action<Class458> action_58;

	private Action<int, Dictionary<int, KeyValuePair<string, char>>> action_59;

	private Action<Class118> action_60;

	private Action<NewsProvider[]> action_61;

	private Action<Class316> action_62;

	private Action<Class188> action_63;

	private Action<Class345> action_64;

	private Action<Class377> action_65;

	private Action<Class242> action_66;

	private Action<Class520> action_67;

	private Action<int, int, string> action_68;

	private Action<int, int, string> action_69;

	private Action<GClass7> action_70;

	private Action<Class515> action_71;

	private Action<Class360> action_72;

	private Action<Class195> action_73;

	private Action<Class266> action_74;

	private Action<Class357> action_75;

	private Action<Class2> action_76;

	private Action<Class509> action_77;

	private Action<Class332> action_78;

	private Action<Class237> action_79;

	private Action<Class456> action_80;

	private Action action_81;

	private Action<int, string> action_82;

	private Action<int, string> action_83;

	private Action<int, string> action_84;

	private Action<Class480> action_85;

	private Action<string> action_86;

	public Class3(EReaderSignal ereaderSignal_0)
	{
		method_5(new EClientSocket(this, ereaderSignal_0));
		synchronizationContext_0 = SynchronizationContext.Current;
	}

	public Task<Contract> method_0(int int_2, string string_0)
	{
		Class40 @class = new Class40();
		@class.class3_0 = this;
		@class.int_0 = new Random(DateTime.Now.Millisecond).Next();
		@class.taskCompletionSource_0 = new TaskCompletionSource<Contract>();
		Action<int, int, string, string, Exception> action = @class.method_0;
		Action<Class111> action2 = @class.method_1;
		Action<int> action3 = @class.method_2;
		@class.action_0 = action_0;
		@class.action_1 = action_22;
		@class.action_2 = action_23;
		action_0 = action;
		action_22 = action2;
		action_23 = action3;
		@class.taskCompletionSource_0.Task.ContinueWith(@class.method_3);
		method_4().reqContractDetails(@class.int_0, new Contract
		{
			ConId = int_2,
			Exchange = string_0
		});
		return @class.taskCompletionSource_0.Task;
	}

	public Task<Contract[]> method_1(string string_0, string string_1, string string_2, string string_3)
	{
		Class88 @class = new Class88();
		@class.class3_0 = this;
		@class.int_0 = new Random(DateTime.Now.Millisecond).Next();
		@class.taskCompletionSource_0 = new TaskCompletionSource<Contract[]>();
		@class.list_0 = new List<Contract>();
		Action<int, int, string, string, Exception> action = @class.method_0;
		Action<Class111> action2 = @class.method_1;
		Action<int> action3 = @class.method_2;
		@class.action_0 = action_0;
		@class.action_1 = action_22;
		@class.action_2 = action_23;
		action_0 = action;
		action_22 = action2;
		action_23 = action3;
		@class.taskCompletionSource_0.Task.ContinueWith(@class.method_3);
		method_4().reqContractDetails(@class.int_0, new Contract
		{
			SecType = string_0,
			Symbol = string_1,
			Currency = string_2,
			Exchange = string_3
		});
		return @class.taskCompletionSource_0.Task;
	}

	public int method_2()
	{
		return int_0;
	}

	public void method_3(int int_2)
	{
		int_0 = int_2;
	}

	public EClientSocket method_4()
	{
		return eclientSocket_0;
	}

	private void method_5(EClientSocket eclientSocket_1)
	{
		eclientSocket_0 = eclientSocket_1;
	}

	public int method_6()
	{
		return int_1;
	}

	public void method_7(int int_2)
	{
		int_1 = int_2;
	}

	public void method_8(Action<int, int, string, string, Exception> action_87)
	{
		Action<int, int, string, string, Exception> action = action_0;
		Action<int, int, string, string, Exception> action2;
		do
		{
			action2 = action;
			Action<int, int, string, string, Exception> value = (Action<int, int, string, string, Exception>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_0, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_9(Action<int, int, string, string, Exception> action_87)
	{
		Action<int, int, string, string, Exception> action = action_0;
		Action<int, int, string, string, Exception> action2;
		do
		{
			action2 = action;
			Action<int, int, string, string, Exception> value = (Action<int, int, string, string, Exception>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_0, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.error(Exception e)
	{
		Class52 @class = new Class52();
		@class.exception_0 = e;
		@class.action_0 = action_0;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	void EWrapper.error(string str)
	{
		Class38 @class = new Class38();
		@class.string_0 = str;
		@class.action_0 = action_0;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	void EWrapper.error(int id, int errorCode, string errorMsg, string advancedOrderRejectJson)
	{
		Class57 @class = new Class57();
		@class.int_0 = id;
		@class.int_1 = errorCode;
		@class.string_0 = errorMsg;
		@class.string_1 = advancedOrderRejectJson;
		@class.action_0 = action_0;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_10(Action action_87)
	{
		Action action = action_1;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_1, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_11(Action action_87)
	{
		Action action = action_1;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_1, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.connectionClosed()
	{
		Class35 @class = new Class35();
		@class.action_0 = action_1;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_12(Action<long> action_87)
	{
		Action<long> action = action_2;
		Action<long> action2;
		do
		{
			action2 = action;
			Action<long> value = (Action<long>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_2, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_13(Action<long> action_87)
	{
		Action<long> action = action_2;
		Action<long> action2;
		do
		{
			action2 = action;
			Action<long> value = (Action<long>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_2, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.currentTime(long time)
	{
		Class80 @class = new Class80();
		@class.long_0 = time;
		@class.action_0 = action_2;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_14(Action<Class423> action_87)
	{
		Action<Class423> action = action_3;
		Action<Class423> action2;
		do
		{
			action2 = action;
			Action<Class423> value = (Action<Class423>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_3, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_15(Action<Class423> action_87)
	{
		Action<Class423> action = action_3;
		Action<Class423> action2;
		do
		{
			action2 = action;
			Action<Class423> value = (Action<Class423>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_3, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.tickPrice(int tickerId, int field, double price, TickAttrib attribs)
	{
		Class73 @class = new Class73();
		@class.int_0 = tickerId;
		@class.int_1 = field;
		@class.double_0 = price;
		@class.tickAttrib_0 = attribs;
		@class.action_0 = action_3;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_16(Action<Class425> action_87)
	{
		Action<Class425> action = action_4;
		Action<Class425> action2;
		do
		{
			action2 = action;
			Action<Class425> value = (Action<Class425>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_4, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_17(Action<Class425> action_87)
	{
		Action<Class425> action = action_4;
		Action<Class425> action2;
		do
		{
			action2 = action;
			Action<Class425> value = (Action<Class425>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_4, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.tickSize(int tickerId, int field, decimal size)
	{
		Class29 @class = new Class29();
		@class.int_0 = tickerId;
		@class.int_1 = field;
		@class.decimal_0 = size;
		@class.action_0 = action_4;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_18(Action<int, int, string> action_87)
	{
		Action<int, int, string> action = action_5;
		Action<int, int, string> action2;
		do
		{
			action2 = action;
			Action<int, int, string> value = (Action<int, int, string>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_5, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_19(Action<int, int, string> action_87)
	{
		Action<int, int, string> action = action_5;
		Action<int, int, string> action2;
		do
		{
			action2 = action;
			Action<int, int, string> value = (Action<int, int, string>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_5, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.tickString(int tickerId, int field, string value)
	{
		Class83 @class = new Class83();
		@class.int_0 = tickerId;
		@class.int_1 = field;
		@class.string_0 = value;
		@class.action_0 = action_5;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_20(Action<int, int, double> action_87)
	{
		Action<int, int, double> action = action_6;
		Action<int, int, double> action2;
		do
		{
			action2 = action;
			Action<int, int, double> value = (Action<int, int, double>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_6, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_21(Action<int, int, double> action_87)
	{
		Action<int, int, double> action = action_6;
		Action<int, int, double> action2;
		do
		{
			action2 = action;
			Action<int, int, double> value = (Action<int, int, double>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_6, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.tickGeneric(int tickerId, int field, double value)
	{
		Class69 @class = new Class69();
		@class.int_0 = tickerId;
		@class.int_1 = field;
		@class.double_0 = value;
		@class.action_0 = action_6;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_22(Action<int, int, double, string, double, int, string, double, double> action_87)
	{
		Action<int, int, double, string, double, int, string, double, double> action = action_7;
		Action<int, int, double, string, double, int, string, double, double> action2;
		do
		{
			action2 = action;
			Action<int, int, double, string, double, int, string, double, double> value = (Action<int, int, double, string, double, int, string, double, double>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_7, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_23(Action<int, int, double, string, double, int, string, double, double> action_87)
	{
		Action<int, int, double, string, double, int, string, double, double> action = action_7;
		Action<int, int, double, string, double, int, string, double, double> action2;
		do
		{
			action2 = action;
			Action<int, int, double, string, double, int, string, double, double> value = (Action<int, int, double, string, double, int, string, double, double>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_7, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.tickEFP(int tickerId, int tickType, double basisPoints, string formattedBasisPoints, double impliedFuture, int holdDays, string futureLastTradeDate, double dividendImpact, double dividendsToLastTradeDate)
	{
		Class42 @class = new Class42();
		@class.int_0 = tickerId;
		@class.int_1 = tickType;
		@class.double_0 = basisPoints;
		@class.string_0 = formattedBasisPoints;
		@class.double_1 = impliedFuture;
		@class.int_2 = holdDays;
		@class.string_1 = futureLastTradeDate;
		@class.double_2 = dividendImpact;
		@class.double_3 = dividendsToLastTradeDate;
		@class.action_0 = action_7;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_24(Action<int> action_87)
	{
		Action<int> action = action_8;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_8, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_25(Action<int> action_87)
	{
		Action<int> action = action_8;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_8, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.tickSnapshotEnd(int tickerId)
	{
		Class15 @class = new Class15();
		@class.int_0 = tickerId;
		@class.action_0 = action_8;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_26(Action<Class383> action_87)
	{
		Action<Class383> action = action_9;
		Action<Class383> action2;
		do
		{
			action2 = action;
			Action<Class383> value = (Action<Class383>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_9, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_27(Action<Class383> action_87)
	{
		Action<Class383> action = action_9;
		Action<Class383> action2;
		do
		{
			action2 = action;
			Action<Class383> value = (Action<Class383>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_9, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.nextValidId(int orderId)
	{
		Class96 @class = new Class96();
		@class.action_0 = action_9;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
		method_7(orderId);
	}

	public void method_28(Action<int, DeltaNeutralContract> action_87)
	{
		Action<int, DeltaNeutralContract> action = action_10;
		Action<int, DeltaNeutralContract> action2;
		do
		{
			action2 = action;
			Action<int, DeltaNeutralContract> value = (Action<int, DeltaNeutralContract>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_10, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_29(Action<int, DeltaNeutralContract> action_87)
	{
		Action<int, DeltaNeutralContract> action = action_10;
		Action<int, DeltaNeutralContract> action2;
		do
		{
			action2 = action;
			Action<int, DeltaNeutralContract> value = (Action<int, DeltaNeutralContract>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_10, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.deltaNeutralValidation(int reqId, DeltaNeutralContract deltaNeutralContract)
	{
		Class45 @class = new Class45();
		@class.int_0 = reqId;
		@class.deltaNeutralContract_0 = deltaNeutralContract;
		@class.action_0 = action_10;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_30(Action<Class489> action_87)
	{
		Action<Class489> action = action_11;
		Action<Class489> action2;
		do
		{
			action2 = action;
			Action<Class489> value = (Action<Class489>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_11, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_31(Action<Class489> action_87)
	{
		Action<Class489> action = action_11;
		Action<Class489> action2;
		do
		{
			action2 = action;
			Action<Class489> value = (Action<Class489>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_11, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.managedAccounts(string accountsList)
	{
		Class18 @class = new Class18();
		@class.string_0 = accountsList;
		@class.action_0 = action_11;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_32(Action<Class424> action_87)
	{
		Action<Class424> action = action_12;
		Action<Class424> action2;
		do
		{
			action2 = action;
			Action<Class424> value = (Action<Class424>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_12, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_33(Action<Class424> action_87)
	{
		Action<Class424> action = action_12;
		Action<Class424> action2;
		do
		{
			action2 = action;
			Action<Class424> value = (Action<Class424>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_12, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.tickOptionComputation(int tickerId, int field, int tickAttrib, double impliedVolatility, double delta, double optPrice, double pvDividend, double gamma, double vega, double theta, double undPrice)
	{
		Class72 @class = new Class72();
		@class.int_0 = tickerId;
		@class.int_1 = field;
		@class.int_2 = tickAttrib;
		@class.double_0 = impliedVolatility;
		@class.double_1 = delta;
		@class.double_2 = optPrice;
		@class.double_3 = pvDividend;
		@class.double_4 = gamma;
		@class.double_5 = vega;
		@class.double_6 = theta;
		@class.double_7 = undPrice;
		@class.action_0 = action_12;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_34(Action<Class502> action_87)
	{
		Action<Class502> action = action_13;
		Action<Class502> action2;
		do
		{
			action2 = action;
			Action<Class502> value = (Action<Class502>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_13, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_35(Action<Class502> action_87)
	{
		Action<Class502> action = action_13;
		Action<Class502> action2;
		do
		{
			action2 = action;
			Action<Class502> value = (Action<Class502>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_13, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.accountSummary(int reqId, string account, string tag, string value, string currency)
	{
		Class59 @class = new Class59();
		@class.int_0 = reqId;
		@class.string_0 = account;
		@class.string_1 = tag;
		@class.string_2 = value;
		@class.string_3 = currency;
		@class.action_0 = action_13;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_36(Action<Class204> action_87)
	{
		Action<Class204> action = action_14;
		Action<Class204> action2;
		do
		{
			action2 = action;
			Action<Class204> value = (Action<Class204>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_14, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_37(Action<Class204> action_87)
	{
		Action<Class204> action = action_14;
		Action<Class204> action2;
		do
		{
			action2 = action;
			Action<Class204> value = (Action<Class204>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_14, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.accountSummaryEnd(int reqId)
	{
		Class32 @class = new Class32();
		@class.int_0 = reqId;
		@class.action_0 = action_14;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_38(Action<Class154> action_87)
	{
		Action<Class154> action = action_15;
		Action<Class154> action2;
		do
		{
			action2 = action;
			Action<Class154> value = (Action<Class154>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_15, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_39(Action<Class154> action_87)
	{
		Action<Class154> action = action_15;
		Action<Class154> action2;
		do
		{
			action2 = action;
			Action<Class154> value = (Action<Class154>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_15, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.updateAccountValue(string key, string value, string currency, string accountName)
	{
		Class5 @class = new Class5();
		@class.string_0 = key;
		@class.string_1 = value;
		@class.string_2 = currency;
		@class.string_3 = accountName;
		@class.action_0 = action_15;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_40(Action<Class179> action_87)
	{
		Action<Class179> action = action_16;
		Action<Class179> action2;
		do
		{
			action2 = action;
			Action<Class179> value = (Action<Class179>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_16, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_41(Action<Class179> action_87)
	{
		Action<Class179> action = action_16;
		Action<Class179> action2;
		do
		{
			action2 = action;
			Action<Class179> value = (Action<Class179>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_16, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.updatePortfolio(Contract contract, decimal position, double marketPrice, double marketValue, double averageCost, double unrealizedPNL, double realizedPNL, string accountName)
	{
		Class86 @class = new Class86();
		@class.contract_0 = contract;
		@class.decimal_0 = position;
		@class.double_0 = marketPrice;
		@class.double_1 = marketValue;
		@class.double_2 = averageCost;
		@class.double_3 = unrealizedPNL;
		@class.double_4 = realizedPNL;
		@class.string_0 = accountName;
		@class.action_0 = action_16;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_42(Action<Class337> action_87)
	{
		Action<Class337> action = action_17;
		Action<Class337> action2;
		do
		{
			action2 = action;
			Action<Class337> value = (Action<Class337>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_17, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_43(Action<Class337> action_87)
	{
		Action<Class337> action = action_17;
		Action<Class337> action2;
		do
		{
			action2 = action;
			Action<Class337> value = (Action<Class337>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_17, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.updateAccountTime(string timestamp)
	{
		Class50 @class = new Class50();
		@class.string_0 = timestamp;
		@class.action_0 = action_17;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_44(Action<Class364> action_87)
	{
		Action<Class364> action = action_18;
		Action<Class364> action2;
		do
		{
			action2 = action;
			Action<Class364> value = (Action<Class364>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_18, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_45(Action<Class364> action_87)
	{
		Action<Class364> action = action_18;
		Action<Class364> action2;
		do
		{
			action2 = action;
			Action<Class364> value = (Action<Class364>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_18, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.accountDownloadEnd(string account)
	{
		Class23 @class = new Class23();
		@class.string_0 = account;
		@class.action_0 = action_18;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_46(Action<Class449> action_87)
	{
		Action<Class449> action = action_19;
		Action<Class449> action2;
		do
		{
			action2 = action;
			Action<Class449> value = (Action<Class449>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_19, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_47(Action<Class449> action_87)
	{
		Action<Class449> action = action_19;
		Action<Class449> action2;
		do
		{
			action2 = action;
			Action<Class449> value = (Action<Class449>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_19, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.orderStatus(int orderId, string status, decimal filled, decimal remaining, double avgFillPrice, int permId, int parentId, double lastFillPrice, int clientId, string whyHeld, double mktCapPrice)
	{
		Class77 @class = new Class77();
		@class.int_0 = orderId;
		@class.string_0 = status;
		@class.decimal_0 = filled;
		@class.decimal_1 = remaining;
		@class.double_0 = avgFillPrice;
		@class.int_1 = permId;
		@class.int_2 = parentId;
		@class.double_1 = lastFillPrice;
		@class.int_3 = clientId;
		@class.string_1 = whyHeld;
		@class.double_2 = mktCapPrice;
		@class.action_0 = action_19;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_48(Action<Class450> action_87)
	{
		Action<Class450> action = action_20;
		Action<Class450> action2;
		do
		{
			action2 = action;
			Action<Class450> value = (Action<Class450>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_20, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_49(Action<Class450> action_87)
	{
		Action<Class450> action = action_20;
		Action<Class450> action2;
		do
		{
			action2 = action;
			Action<Class450> value = (Action<Class450>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_20, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.openOrder(int orderId, Contract contract, Order order, OrderState orderState)
	{
		Class44 @class = new Class44();
		@class.int_0 = orderId;
		@class.contract_0 = contract;
		@class.order_0 = order;
		@class.orderState_0 = orderState;
		@class.action_0 = action_20;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_50(Action action_87)
	{
		Action action = action_21;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_21, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_51(Action action_87)
	{
		Action action = action_21;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_21, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.openOrderEnd()
	{
		Class17 @class = new Class17();
		@class.action_0 = action_21;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_52(Action<Class111> action_87)
	{
		Action<Class111> action = action_22;
		Action<Class111> action2;
		do
		{
			action2 = action;
			Action<Class111> value = (Action<Class111>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_22, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_53(Action<Class111> action_87)
	{
		Action<Class111> action = action_22;
		Action<Class111> action2;
		do
		{
			action2 = action;
			Action<Class111> value = (Action<Class111>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_22, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.contractDetails(int reqId, ContractDetails contractDetails)
	{
		Class71 @class = new Class71();
		@class.int_0 = reqId;
		@class.contractDetails_0 = contractDetails;
		@class.action_0 = action_22;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_54(Action<int> action_87)
	{
		Action<int> action = action_23;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_23, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_55(Action<int> action_87)
	{
		Action<int> action = action_23;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_23, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.contractDetailsEnd(int reqId)
	{
		Class58 @class = new Class58();
		@class.int_0 = reqId;
		@class.action_0 = action_23;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_56(Action<Class322> action_87)
	{
		Action<Class322> action = action_24;
		Action<Class322> action2;
		do
		{
			action2 = action;
			Action<Class322> value = (Action<Class322>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_24, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_57(Action<Class322> action_87)
	{
		Action<Class322> action = action_24;
		Action<Class322> action2;
		do
		{
			action2 = action;
			Action<Class322> value = (Action<Class322>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_24, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.execDetails(int reqId, Contract contract, Execution execution)
	{
		Class31 @class = new Class31();
		@class.int_0 = reqId;
		@class.contract_0 = contract;
		@class.execution_0 = execution;
		@class.action_0 = action_24;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_58(Action<int> action_87)
	{
		Action<int> action = action_25;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_25, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_59(Action<int> action_87)
	{
		Action<int> action = action_25;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_25, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.execDetailsEnd(int reqId)
	{
		Class4 @class = new Class4();
		@class.int_0 = reqId;
		@class.action_0 = action_25;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_60(Action<CommissionReport> action_87)
	{
		Action<CommissionReport> action = action_26;
		Action<CommissionReport> action2;
		do
		{
			action2 = action;
			Action<CommissionReport> value = (Action<CommissionReport>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_26, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_61(Action<CommissionReport> action_87)
	{
		Action<CommissionReport> action = action_26;
		Action<CommissionReport> action2;
		do
		{
			action2 = action;
			Action<CommissionReport> value = (Action<CommissionReport>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_26, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.commissionReport(CommissionReport commissionReport)
	{
		Class85 @class = new Class85();
		@class.commissionReport_0 = commissionReport;
		@class.action_0 = action_26;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_62(Action<Class454> action_87)
	{
		Action<Class454> action = action_27;
		Action<Class454> action2;
		do
		{
			action2 = action;
			Action<Class454> value = (Action<Class454>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_27, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_63(Action<Class454> action_87)
	{
		Action<Class454> action = action_27;
		Action<Class454> action2;
		do
		{
			action2 = action;
			Action<Class454> value = (Action<Class454>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_27, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.fundamentalData(int reqId, string data)
	{
		Class49 @class = new Class49();
		@class.string_0 = data;
		@class.action_0 = action_27;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_64(Action<Class520> action_87)
	{
		Action<Class520> action = action_28;
		Action<Class520> action2;
		do
		{
			action2 = action;
			Action<Class520> value = (Action<Class520>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_28, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_65(Action<Class520> action_87)
	{
		Action<Class520> action = action_28;
		Action<Class520> action2;
		do
		{
			action2 = action;
			Action<Class520> value = (Action<Class520>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_28, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.historicalData(int reqId, Bar bar)
	{
		Class22 @class = new Class22();
		@class.int_0 = reqId;
		@class.bar_0 = bar;
		@class.action_0 = action_28;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_66(Action<Class105> action_87)
	{
		Action<Class105> action = action_29;
		Action<Class105> action2;
		do
		{
			action2 = action;
			Action<Class105> value = (Action<Class105>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_29, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_67(Action<Class105> action_87)
	{
		Action<Class105> action = action_29;
		Action<Class105> action2;
		do
		{
			action2 = action;
			Action<Class105> value = (Action<Class105>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_29, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.historicalDataEnd(int reqId, string start, string end)
	{
		Class76 @class = new Class76();
		@class.int_0 = reqId;
		@class.string_0 = start;
		@class.string_1 = end;
		@class.action_0 = action_29;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_68(Action<Class295> action_87)
	{
		Action<Class295> action = action_30;
		Action<Class295> action2;
		do
		{
			action2 = action;
			Action<Class295> value = (Action<Class295>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_30, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_69(Action<Class295> action_87)
	{
		Action<Class295> action = action_30;
		Action<Class295> action2;
		do
		{
			action2 = action;
			Action<Class295> value = (Action<Class295>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_30, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.marketDataType(int reqId, int marketDataType)
	{
		Class63 @class = new Class63();
		@class.int_0 = reqId;
		@class.int_1 = marketDataType;
		@class.action_0 = action_30;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_70(Action<Class529> action_87)
	{
		Action<Class529> action = action_31;
		Action<Class529> action2;
		do
		{
			action2 = action;
			Action<Class529> value = (Action<Class529>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_31, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_71(Action<Class529> action_87)
	{
		Action<Class529> action = action_31;
		Action<Class529> action2;
		do
		{
			action2 = action;
			Action<Class529> value = (Action<Class529>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_31, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.updateMktDepth(int tickerId, int position, int operation, int side, double price, decimal size)
	{
		Class36 @class = new Class36();
		@class.int_0 = tickerId;
		@class.int_1 = position;
		@class.int_2 = operation;
		@class.int_3 = side;
		@class.double_0 = price;
		@class.decimal_0 = size;
		@class.action_0 = action_31;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_72(Action<Class529> action_87)
	{
		Action<Class529> action = action_32;
		Action<Class529> action2;
		do
		{
			action2 = action;
			Action<Class529> value = (Action<Class529>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_32, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_73(Action<Class529> action_87)
	{
		Action<Class529> action = action_32;
		Action<Class529> action2;
		do
		{
			action2 = action;
			Action<Class529> value = (Action<Class529>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_32, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.updateMktDepthL2(int tickerId, int position, string marketMaker, int operation, int side, double price, decimal size, bool isSmartDepth)
	{
		Class9 @class = new Class9();
		@class.int_0 = tickerId;
		@class.int_1 = position;
		@class.int_2 = operation;
		@class.int_3 = side;
		@class.double_0 = price;
		@class.decimal_0 = size;
		@class.string_0 = marketMaker;
		@class.bool_0 = isSmartDepth;
		@class.action_0 = action_32;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_74(Action<int, int, string, string> action_87)
	{
		Action<int, int, string, string> action = action_33;
		Action<int, int, string, string> action2;
		do
		{
			action2 = action;
			Action<int, int, string, string> value = (Action<int, int, string, string>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_33, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_75(Action<int, int, string, string> action_87)
	{
		Action<int, int, string, string> action = action_33;
		Action<int, int, string, string> action2;
		do
		{
			action2 = action;
			Action<int, int, string, string> value = (Action<int, int, string, string>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_33, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.updateNewsBulletin(int msgId, int msgType, string message, string origExchange)
	{
		Class90 @class = new Class90();
		@class.int_0 = msgId;
		@class.int_1 = msgType;
		@class.string_0 = message;
		@class.string_1 = origExchange;
		@class.action_0 = action_33;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_76(Action<Class199> action_87)
	{
		Action<Class199> action = action_34;
		Action<Class199> action2;
		do
		{
			action2 = action;
			Action<Class199> value = (Action<Class199>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_34, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_77(Action<Class199> action_87)
	{
		Action<Class199> action = action_34;
		Action<Class199> action2;
		do
		{
			action2 = action;
			Action<Class199> value = (Action<Class199>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_34, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.position(string account, Contract contract, decimal pos, double avgCost)
	{
		Class51 @class = new Class51();
		@class.string_0 = account;
		@class.contract_0 = contract;
		@class.decimal_0 = pos;
		@class.double_0 = avgCost;
		@class.action_0 = action_34;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_78(Action action_87)
	{
		Action action = action_35;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_35, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_79(Action action_87)
	{
		Action action = action_35;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_35, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.positionEnd()
	{
		Class24 @class = new Class24();
		@class.action_0 = action_35;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_80(Action<Class521> action_87)
	{
		Action<Class521> action = action_36;
		Action<Class521> action2;
		do
		{
			action2 = action;
			Action<Class521> value = (Action<Class521>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_36, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_81(Action<Class521> action_87)
	{
		Action<Class521> action = action_36;
		Action<Class521> action2;
		do
		{
			action2 = action;
			Action<Class521> value = (Action<Class521>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_36, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.realtimeBar(int reqId, long date, double open, double high, double low, double close, decimal volume, decimal WAP, int count)
	{
		Class78 @class = new Class78();
		@class.int_0 = reqId;
		@class.long_0 = date;
		@class.double_0 = open;
		@class.double_1 = high;
		@class.double_2 = low;
		@class.double_3 = close;
		@class.decimal_0 = volume;
		@class.decimal_1 = WAP;
		@class.int_1 = count;
		@class.action_0 = action_36;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_82(Action<string> action_87)
	{
		Action<string> action = action_37;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_37, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_83(Action<string> action_87)
	{
		Action<string> action = action_37;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_37, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.scannerParameters(string xml)
	{
		Class64 @class = new Class64();
		@class.string_0 = xml;
		@class.action_0 = action_37;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_84(Action<Class556> action_87)
	{
		Action<Class556> action = action_38;
		Action<Class556> action2;
		do
		{
			action2 = action;
			Action<Class556> value = (Action<Class556>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_38, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_85(Action<Class556> action_87)
	{
		Action<Class556> action = action_38;
		Action<Class556> action2;
		do
		{
			action2 = action;
			Action<Class556> value = (Action<Class556>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_38, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.scannerData(int reqId, int rank, ContractDetails contractDetails, string distance, string benchmark, string projection, string legsStr)
	{
		Class37 @class = new Class37();
		@class.int_0 = reqId;
		@class.int_1 = rank;
		@class.contractDetails_0 = contractDetails;
		@class.string_0 = distance;
		@class.string_1 = benchmark;
		@class.string_2 = projection;
		@class.string_3 = legsStr;
		@class.action_0 = action_38;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_86(Action<int> action_87)
	{
		Action<int> action = action_39;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_39, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_87(Action<int> action_87)
	{
		Action<int> action = action_39;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_39, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.scannerDataEnd(int reqId)
	{
		Class10 @class = new Class10();
		@class.int_0 = reqId;
		@class.action_0 = action_39;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_88(Action<Class560> action_87)
	{
		Action<Class560> action = action_40;
		Action<Class560> action2;
		do
		{
			action2 = action;
			Action<Class560> value = (Action<Class560>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_40, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_89(Action<Class560> action_87)
	{
		Action<Class560> action = action_40;
		Action<Class560> action2;
		do
		{
			action2 = action;
			Action<Class560> value = (Action<Class560>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_40, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.receiveFA(int faDataType, string faXmlData)
	{
		Class91 @class = new Class91();
		@class.int_0 = faDataType;
		@class.string_0 = faXmlData;
		@class.action_0 = action_40;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_90(Action<Class327> action_87)
	{
		Action<Class327> action = action_41;
		Action<Class327> action2;
		do
		{
			action2 = action;
			Action<Class327> value = (Action<Class327>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_41, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_91(Action<Class327> action_87)
	{
		Action<Class327> action = action_41;
		Action<Class327> action2;
		do
		{
			action2 = action;
			Action<Class327> value = (Action<Class327>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_41, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.bondContractDetails(int reqId, ContractDetails contract)
	{
		Class54 @class = new Class54();
		@class.int_0 = reqId;
		@class.contractDetails_0 = contract;
		@class.action_0 = action_41;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_92(Action<string> action_87)
	{
		Action<string> action = action_42;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_42, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_93(Action<string> action_87)
	{
		Action<string> action = action_42;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_42, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.verifyMessageAPI(string apiData)
	{
		Class27 @class = new Class27();
		@class.string_0 = apiData;
		@class.action_0 = action_42;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_94(Action<bool, string> action_87)
	{
		Action<bool, string> action = action_43;
		Action<bool, string> action2;
		do
		{
			action2 = action;
			Action<bool, string> value = (Action<bool, string>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_43, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_95(Action<bool, string> action_87)
	{
		Action<bool, string> action = action_43;
		Action<bool, string> action2;
		do
		{
			action2 = action;
			Action<bool, string> value = (Action<bool, string>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_43, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.verifyCompleted(bool isSuccessful, string errorText)
	{
		Class81 @class = new Class81();
		@class.bool_0 = isSuccessful;
		@class.string_0 = errorText;
		@class.action_0 = action_43;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_96(Action<string, string> action_87)
	{
		Action<string, string> action = action_44;
		Action<string, string> action2;
		do
		{
			action2 = action;
			Action<string, string> value = (Action<string, string>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_44, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_97(Action<string, string> action_87)
	{
		Action<string, string> action = action_44;
		Action<string, string> action2;
		do
		{
			action2 = action;
			Action<string, string> value = (Action<string, string>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_44, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.verifyAndAuthMessageAPI(string apiData, string xyzChallenge)
	{
		Class67 @class = new Class67();
		@class.string_0 = apiData;
		@class.string_1 = xyzChallenge;
		@class.action_0 = action_44;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_98(Action<bool, string> action_87)
	{
		Action<bool, string> action = action_45;
		Action<bool, string> action2;
		do
		{
			action2 = action;
			Action<bool, string> value = (Action<bool, string>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_45, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_99(Action<bool, string> action_87)
	{
		Action<bool, string> action = action_45;
		Action<bool, string> action2;
		do
		{
			action2 = action;
			Action<bool, string> value = (Action<bool, string>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_45, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.verifyAndAuthCompleted(bool isSuccessful, string errorText)
	{
		Class13 @class = new Class13();
		@class.bool_0 = isSuccessful;
		@class.string_0 = errorText;
		@class.action_0 = action_45;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_100(Action<int, string> action_87)
	{
		Action<int, string> action = action_46;
		Action<int, string> action2;
		do
		{
			action2 = action;
			Action<int, string> value = (Action<int, string>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_46, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_101(Action<int, string> action_87)
	{
		Action<int, string> action = action_46;
		Action<int, string> action2;
		do
		{
			action2 = action;
			Action<int, string> value = (Action<int, string>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_46, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.displayGroupList(int reqId, string groups)
	{
		Class94 @class = new Class94();
		@class.int_0 = reqId;
		@class.string_0 = groups;
		@class.action_0 = action_46;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_102(Action<int, string> action_87)
	{
		Action<int, string> action = action_47;
		Action<int, string> action2;
		do
		{
			action2 = action;
			Action<int, string> value = (Action<int, string>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_47, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_103(Action<int, string> action_87)
	{
		Action<int, string> action = action_47;
		Action<int, string> action2;
		do
		{
			action2 = action;
			Action<int, string> value = (Action<int, string>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_47, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.displayGroupUpdated(int reqId, string contractInfo)
	{
		Class25 @class = new Class25();
		@class.int_0 = reqId;
		@class.string_0 = contractInfo;
		@class.action_0 = action_47;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	void EWrapper.connectAck()
	{
		if (method_4().AsyncEConnect)
		{
			method_4().startApi();
		}
	}

	public void method_104(Action<Class429> action_87)
	{
		Action<Class429> action = action_48;
		Action<Class429> action2;
		do
		{
			action2 = action;
			Action<Class429> value = (Action<Class429>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_48, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_105(Action<Class429> action_87)
	{
		Action<Class429> action = action_48;
		Action<Class429> action2;
		do
		{
			action2 = action;
			Action<Class429> value = (Action<Class429>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_48, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.positionMulti(int requestId, string account, string modelCode, Contract contract, decimal pos, double avgCost)
	{
		Class79 @class = new Class79();
		@class.int_0 = requestId;
		@class.string_0 = account;
		@class.string_1 = modelCode;
		@class.contract_0 = contract;
		@class.decimal_0 = pos;
		@class.double_0 = avgCost;
		@class.action_0 = action_48;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_106(Action<int> action_87)
	{
		Action<int> action = action_49;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_49, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_107(Action<int> action_87)
	{
		Action<int> action = action_49;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_49, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.positionMultiEnd(int requestId)
	{
		Class65 @class = new Class65();
		@class.int_0 = requestId;
		@class.action_0 = action_49;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_108(Action<Class307> action_87)
	{
		Action<Class307> action = action_50;
		Action<Class307> action2;
		do
		{
			action2 = action;
			Action<Class307> value = (Action<Class307>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_50, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_109(Action<Class307> action_87)
	{
		Action<Class307> action = action_50;
		Action<Class307> action2;
		do
		{
			action2 = action;
			Action<Class307> value = (Action<Class307>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_50, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.accountUpdateMulti(int requestId, string account, string modelCode, string key, string value, string currency)
	{
		Class11 @class = new Class11();
		@class.int_0 = requestId;
		@class.string_0 = account;
		@class.string_1 = modelCode;
		@class.string_2 = key;
		@class.string_3 = value;
		@class.string_4 = currency;
		@class.action_0 = action_50;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_110(Action<int> action_87)
	{
		Action<int> action = action_51;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_51, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_111(Action<int> action_87)
	{
		Action<int> action = action_51;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_51, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.accountUpdateMultiEnd(int requestId)
	{
		Class92 @class = new Class92();
		@class.int_0 = requestId;
		@class.action_0 = action_51;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_112(Action<Class442> action_87)
	{
		Action<Class442> action = action_52;
		Action<Class442> action2;
		do
		{
			action2 = action;
			Action<Class442> value = (Action<Class442>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_52, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_113(Action<Class442> action_87)
	{
		Action<Class442> action = action_52;
		Action<Class442> action2;
		do
		{
			action2 = action;
			Action<Class442> value = (Action<Class442>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_52, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.securityDefinitionOptionParameter(int reqId, string exchange, int underlyingConId, string tradingClass, string multiplier, HashSet<string> expirations, HashSet<double> strikes)
	{
		Class30 @class = new Class30();
		@class.int_0 = reqId;
		@class.string_0 = exchange;
		@class.int_1 = underlyingConId;
		@class.string_1 = tradingClass;
		@class.string_2 = multiplier;
		@class.hashSet_0 = expirations;
		@class.hashSet_1 = strikes;
		@class.action_0 = action_52;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_114(Action<int> action_87)
	{
		Action<int> action = action_53;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_53, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_115(Action<int> action_87)
	{
		Action<int> action = action_53;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_53, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.securityDefinitionOptionParameterEnd(int reqId)
	{
		Class84 @class = new Class84();
		@class.int_0 = reqId;
		@class.action_0 = action_53;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_116(Action<Class370> action_87)
	{
		Action<Class370> action = action_54;
		Action<Class370> action2;
		do
		{
			action2 = action;
			Action<Class370> value = (Action<Class370>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_54, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_117(Action<Class370> action_87)
	{
		Action<Class370> action = action_54;
		Action<Class370> action2;
		do
		{
			action2 = action;
			Action<Class370> value = (Action<Class370>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_54, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.softDollarTiers(int reqId, SoftDollarTier[] tiers)
	{
		Class70 @class = new Class70();
		@class.int_0 = reqId;
		@class.softDollarTier_0 = tiers;
		@class.action_0 = action_54;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_118(Action<FamilyCode[]> action_87)
	{
		Action<FamilyCode[]> action = action_55;
		Action<FamilyCode[]> action2;
		do
		{
			action2 = action;
			Action<FamilyCode[]> value = (Action<FamilyCode[]>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_55, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_119(Action<FamilyCode[]> action_87)
	{
		Action<FamilyCode[]> action = action_55;
		Action<FamilyCode[]> action2;
		do
		{
			action2 = action;
			Action<FamilyCode[]> value = (Action<FamilyCode[]>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_55, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.familyCodes(FamilyCode[] familyCodes)
	{
		Class43 @class = new Class43();
		@class.familyCode_0 = familyCodes;
		@class.action_0 = action_55;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_120(Action<Class235> action_87)
	{
		Action<Class235> action = action_56;
		Action<Class235> action2;
		do
		{
			action2 = action;
			Action<Class235> value = (Action<Class235>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_56, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_121(Action<Class235> action_87)
	{
		Action<Class235> action = action_56;
		Action<Class235> action2;
		do
		{
			action2 = action;
			Action<Class235> value = (Action<Class235>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_56, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.symbolSamples(int reqId, ContractDescription[] contractDescriptions)
	{
		Class16 @class = new Class16();
		@class.int_0 = reqId;
		@class.contractDescription_0 = contractDescriptions;
		@class.action_0 = action_56;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_122(Action<DepthMktDataDescription[]> action_87)
	{
		Action<DepthMktDataDescription[]> action = action_57;
		Action<DepthMktDataDescription[]> action2;
		do
		{
			action2 = action;
			Action<DepthMktDataDescription[]> value = (Action<DepthMktDataDescription[]>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_57, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_123(Action<DepthMktDataDescription[]> action_87)
	{
		Action<DepthMktDataDescription[]> action = action_57;
		Action<DepthMktDataDescription[]> action2;
		do
		{
			action2 = action;
			Action<DepthMktDataDescription[]> value = (Action<DepthMktDataDescription[]>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_57, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.mktDepthExchanges(DepthMktDataDescription[] depthMktDataDescriptions)
	{
		Class97 @class = new Class97();
		@class.depthMktDataDescription_0 = depthMktDataDescriptions;
		@class.action_0 = action_57;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_124(Action<Class458> action_87)
	{
		Action<Class458> action = action_58;
		Action<Class458> action2;
		do
		{
			action2 = action;
			Action<Class458> value = (Action<Class458>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_58, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_125(Action<Class458> action_87)
	{
		Action<Class458> action = action_58;
		Action<Class458> action2;
		do
		{
			action2 = action;
			Action<Class458> value = (Action<Class458>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_58, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.tickNews(int tickerId, long timeStamp, string providerCode, string articleId, string headline, string extraData)
	{
		Class48 @class = new Class48();
		@class.int_0 = tickerId;
		@class.long_0 = timeStamp;
		@class.string_0 = providerCode;
		@class.string_1 = articleId;
		@class.string_2 = headline;
		@class.string_3 = extraData;
		@class.action_0 = action_58;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_126(Action<int, Dictionary<int, KeyValuePair<string, char>>> action_87)
	{
		Action<int, Dictionary<int, KeyValuePair<string, char>>> action = action_59;
		Action<int, Dictionary<int, KeyValuePair<string, char>>> action2;
		do
		{
			action2 = action;
			Action<int, Dictionary<int, KeyValuePair<string, char>>> value = (Action<int, Dictionary<int, KeyValuePair<string, char>>>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_59, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_127(Action<int, Dictionary<int, KeyValuePair<string, char>>> action_87)
	{
		Action<int, Dictionary<int, KeyValuePair<string, char>>> action = action_59;
		Action<int, Dictionary<int, KeyValuePair<string, char>>> action2;
		do
		{
			action2 = action;
			Action<int, Dictionary<int, KeyValuePair<string, char>>> value = (Action<int, Dictionary<int, KeyValuePair<string, char>>>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_59, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.smartComponents(int reqId, Dictionary<int, KeyValuePair<string, char>> theMap)
	{
		Class21 @class = new Class21();
		@class.int_0 = reqId;
		@class.dictionary_0 = theMap;
		@class.action_0 = action_59;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_128(Action<Class118> action_87)
	{
		Action<Class118> action = action_60;
		Action<Class118> action2;
		do
		{
			action2 = action;
			Action<Class118> value = (Action<Class118>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_60, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_129(Action<Class118> action_87)
	{
		Action<Class118> action = action_60;
		Action<Class118> action2;
		do
		{
			action2 = action;
			Action<Class118> value = (Action<Class118>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_60, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.tickReqParams(int tickerId, double minTick, string bboExchange, int snapshotPermissions)
	{
		Class75 @class = new Class75();
		@class.int_0 = tickerId;
		@class.double_0 = minTick;
		@class.string_0 = bboExchange;
		@class.int_1 = snapshotPermissions;
		@class.action_0 = action_60;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_130(Action<NewsProvider[]> action_87)
	{
		Action<NewsProvider[]> action = action_61;
		Action<NewsProvider[]> action2;
		do
		{
			action2 = action;
			Action<NewsProvider[]> value = (Action<NewsProvider[]>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_61, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_131(Action<NewsProvider[]> action_87)
	{
		Action<NewsProvider[]> action = action_61;
		Action<NewsProvider[]> action2;
		do
		{
			action2 = action;
			Action<NewsProvider[]> value = (Action<NewsProvider[]>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_61, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.newsProviders(NewsProvider[] newsProviders)
	{
		Class62 @class = new Class62();
		@class.newsProvider_0 = newsProviders;
		@class.action_0 = action_61;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_132(Action<Class316> action_87)
	{
		Action<Class316> action = action_62;
		Action<Class316> action2;
		do
		{
			action2 = action;
			Action<Class316> value = (Action<Class316>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_62, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_133(Action<Class316> action_87)
	{
		Action<Class316> action = action_62;
		Action<Class316> action2;
		do
		{
			action2 = action;
			Action<Class316> value = (Action<Class316>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_62, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.newsArticle(int requestId, int articleType, string articleText)
	{
		Class8 @class = new Class8();
		@class.int_0 = requestId;
		@class.int_1 = articleType;
		@class.string_0 = articleText;
		@class.action_0 = action_62;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_134(Action<Class188> action_87)
	{
		Action<Class188> action = action_63;
		Action<Class188> action2;
		do
		{
			action2 = action;
			Action<Class188> value = (Action<Class188>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_63, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_135(Action<Class188> action_87)
	{
		Action<Class188> action = action_63;
		Action<Class188> action2;
		do
		{
			action2 = action;
			Action<Class188> value = (Action<Class188>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_63, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.historicalNews(int requestId, string time, string providerCode, string articleId, string headline)
	{
		Class89 @class = new Class89();
		@class.int_0 = requestId;
		@class.string_0 = time;
		@class.string_1 = providerCode;
		@class.string_2 = articleId;
		@class.string_3 = headline;
		@class.action_0 = action_63;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_136(Action<Class345> action_87)
	{
		Action<Class345> action = action_64;
		Action<Class345> action2;
		do
		{
			action2 = action;
			Action<Class345> value = (Action<Class345>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_64, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_137(Action<Class345> action_87)
	{
		Action<Class345> action = action_64;
		Action<Class345> action2;
		do
		{
			action2 = action;
			Action<Class345> value = (Action<Class345>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_64, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.historicalNewsEnd(int requestId, bool hasMore)
	{
		Class47 @class = new Class47();
		@class.int_0 = requestId;
		@class.bool_0 = hasMore;
		@class.action_0 = action_64;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_138(Action<Class377> action_87)
	{
		Action<Class377> action = action_65;
		Action<Class377> action2;
		do
		{
			action2 = action;
			Action<Class377> value = (Action<Class377>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_65, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_139(Action<Class377> action_87)
	{
		Action<Class377> action = action_65;
		Action<Class377> action2;
		do
		{
			action2 = action;
			Action<Class377> value = (Action<Class377>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_65, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.headTimestamp(int reqId, string headTimestamp)
	{
		Class20 @class = new Class20();
		@class.int_0 = reqId;
		@class.string_0 = headTimestamp;
		@class.action_0 = action_65;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_140(Action<Class242> action_87)
	{
		Action<Class242> action = action_66;
		Action<Class242> action2;
		do
		{
			action2 = action;
			Action<Class242> value = (Action<Class242>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_66, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_141(Action<Class242> action_87)
	{
		Action<Class242> action = action_66;
		Action<Class242> action2;
		do
		{
			action2 = action;
			Action<Class242> value = (Action<Class242>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_66, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.histogramData(int reqId, HistogramEntry[] data)
	{
		Class74 @class = new Class74();
		@class.int_0 = reqId;
		@class.histogramEntry_0 = data;
		@class.action_0 = action_66;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_142(Action<Class520> action_87)
	{
		Action<Class520> action = action_67;
		Action<Class520> action2;
		do
		{
			action2 = action;
			Action<Class520> value = (Action<Class520>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_67, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_143(Action<Class520> action_87)
	{
		Action<Class520> action = action_67;
		Action<Class520> action2;
		do
		{
			action2 = action;
			Action<Class520> value = (Action<Class520>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_67, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.historicalDataUpdate(int reqId, Bar bar)
	{
		Class61 @class = new Class61();
		@class.int_0 = reqId;
		@class.bar_0 = bar;
		@class.action_0 = action_67;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_144(Action<int, int, string> action_87)
	{
		Action<int, int, string> action = action_68;
		Action<int, int, string> action2;
		do
		{
			action2 = action;
			Action<int, int, string> value = (Action<int, int, string>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_68, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_145(Action<int, int, string> action_87)
	{
		Action<int, int, string> action = action_68;
		Action<int, int, string> action2;
		do
		{
			action2 = action;
			Action<int, int, string> value = (Action<int, int, string>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_68, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.rerouteMktDataReq(int reqId, int conId, string exchange)
	{
		Class34 @class = new Class34();
		@class.int_0 = reqId;
		@class.int_1 = conId;
		@class.string_0 = exchange;
		@class.action_0 = action_68;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_146(Action<int, int, string> action_87)
	{
		Action<int, int, string> action = action_69;
		Action<int, int, string> action2;
		do
		{
			action2 = action;
			Action<int, int, string> value = (Action<int, int, string>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_69, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_147(Action<int, int, string> action_87)
	{
		Action<int, int, string> action = action_69;
		Action<int, int, string> action2;
		do
		{
			action2 = action;
			Action<int, int, string> value = (Action<int, int, string>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_69, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.rerouteMktDepthReq(int reqId, int conId, string exchange)
	{
		Class7 @class = new Class7();
		@class.int_0 = reqId;
		@class.int_1 = conId;
		@class.string_0 = exchange;
		@class.action_0 = action_69;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_148(Action<GClass7> action_87)
	{
		Action<GClass7> action = action_70;
		Action<GClass7> action2;
		do
		{
			action2 = action;
			Action<GClass7> value = (Action<GClass7>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_70, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_149(Action<GClass7> action_87)
	{
		Action<GClass7> action = action_70;
		Action<GClass7> action2;
		do
		{
			action2 = action;
			Action<GClass7> value = (Action<GClass7>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_70, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.marketRule(int marketRuleId, PriceIncrement[] priceIncrements)
	{
		Class53 @class = new Class53();
		@class.int_0 = marketRuleId;
		@class.priceIncrement_0 = priceIncrements;
		@class.action_0 = action_70;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_150(Action<Class515> action_87)
	{
		Action<Class515> action = action_71;
		Action<Class515> action2;
		do
		{
			action2 = action;
			Action<Class515> value = (Action<Class515>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_71, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_151(Action<Class515> action_87)
	{
		Action<Class515> action = action_71;
		Action<Class515> action2;
		do
		{
			action2 = action;
			Action<Class515> value = (Action<Class515>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_71, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.pnl(int reqId, double dailyPnL, double unrealizedPnL, double realizedPnL)
	{
		Class26 @class = new Class26();
		@class.int_0 = reqId;
		@class.double_0 = dailyPnL;
		@class.double_1 = unrealizedPnL;
		@class.double_2 = realizedPnL;
		@class.action_0 = action_71;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_152(Action<Class360> action_87)
	{
		Action<Class360> action = action_72;
		Action<Class360> action2;
		do
		{
			action2 = action;
			Action<Class360> value = (Action<Class360>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_72, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_153(Action<Class360> action_87)
	{
		Action<Class360> action = action_72;
		Action<Class360> action2;
		do
		{
			action2 = action;
			Action<Class360> value = (Action<Class360>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_72, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.pnlSingle(int reqId, decimal pos, double dailyPnL, double unrealizedPnL, double realizedPnL, double value)
	{
		Class66 @class = new Class66();
		@class.int_0 = reqId;
		@class.decimal_0 = pos;
		@class.double_0 = dailyPnL;
		@class.double_1 = unrealizedPnL;
		@class.double_2 = realizedPnL;
		@class.double_3 = value;
		@class.action_0 = action_72;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_154(Action<Class195> action_87)
	{
		Action<Class195> action = action_73;
		Action<Class195> action2;
		do
		{
			action2 = action;
			Action<Class195> value = (Action<Class195>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_73, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_155(Action<Class195> action_87)
	{
		Action<Class195> action = action_73;
		Action<Class195> action2;
		do
		{
			action2 = action;
			Action<Class195> value = (Action<Class195>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_73, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.historicalTicks(int reqId, HistoricalTick[] ticks, bool done)
	{
		Class39 @class = new Class39();
		@class.class3_0 = this;
		@class.int_0 = reqId;
		@class.action_0 = action_73;
		if (@class.action_0 != null)
		{
			ticks.ToList().ForEach(@class.method_0);
		}
	}

	public void method_156(Action<Class266> action_87)
	{
		Action<Class266> action = action_74;
		Action<Class266> action2;
		do
		{
			action2 = action;
			Action<Class266> value = (Action<Class266>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_74, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_157(Action<Class266> action_87)
	{
		Action<Class266> action = action_74;
		Action<Class266> action2;
		do
		{
			action2 = action;
			Action<Class266> value = (Action<Class266>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_74, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.historicalTicksBidAsk(int reqId, HistoricalTickBidAsk[] ticks, bool done)
	{
		Class93 @class = new Class93();
		@class.class3_0 = this;
		@class.int_0 = reqId;
		@class.action_0 = action_74;
		if (@class.action_0 != null)
		{
			ticks.ToList().ForEach(@class.method_0);
		}
	}

	public void method_158(Action<Class357> action_87)
	{
		Action<Class357> action = action_75;
		Action<Class357> action2;
		do
		{
			action2 = action;
			Action<Class357> value = (Action<Class357>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_75, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_159(Action<Class357> action_87)
	{
		Action<Class357> action = action_75;
		Action<Class357> action2;
		do
		{
			action2 = action;
			Action<Class357> value = (Action<Class357>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_75, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.historicalTicksLast(int reqId, HistoricalTickLast[] ticks, bool done)
	{
		Class28 @class = new Class28();
		@class.class3_0 = this;
		@class.int_0 = reqId;
		@class.action_0 = action_75;
		if (@class.action_0 != null)
		{
			ticks.ToList().ForEach(@class.method_0);
		}
	}

	public void method_160(Action<Class2> action_87)
	{
		Action<Class2> action = action_76;
		Action<Class2> action2;
		do
		{
			action2 = action;
			Action<Class2> value = (Action<Class2>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_76, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_161(Action<Class2> action_87)
	{
		Action<Class2> action = action_76;
		Action<Class2> action2;
		do
		{
			action2 = action;
			Action<Class2> value = (Action<Class2>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_76, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.tickByTickAllLast(int reqId, int tickType, long time, double price, decimal size, TickAttribLast tickAttribLast, string exchange, string specialConditions)
	{
		Class68 @class = new Class68();
		@class.int_0 = reqId;
		@class.int_1 = tickType;
		@class.long_0 = time;
		@class.double_0 = price;
		@class.decimal_0 = size;
		@class.tickAttribLast_0 = tickAttribLast;
		@class.string_0 = exchange;
		@class.string_1 = specialConditions;
		@class.action_0 = action_76;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_162(Action<Class509> action_87)
	{
		Action<Class509> action = action_77;
		Action<Class509> action2;
		do
		{
			action2 = action;
			Action<Class509> value = (Action<Class509>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_77, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_163(Action<Class509> action_87)
	{
		Action<Class509> action = action_77;
		Action<Class509> action2;
		do
		{
			action2 = action;
			Action<Class509> value = (Action<Class509>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_77, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.tickByTickBidAsk(int reqId, long time, double bidPrice, double askPrice, decimal bidSize, decimal askSize, TickAttribBidAsk tickAttribBidAsk)
	{
		Class41 @class = new Class41();
		@class.int_0 = reqId;
		@class.long_0 = time;
		@class.double_0 = bidPrice;
		@class.double_1 = askPrice;
		@class.decimal_0 = bidSize;
		@class.decimal_1 = askSize;
		@class.tickAttribBidAsk_0 = tickAttribBidAsk;
		@class.action_0 = action_77;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_164(Action<Class332> action_87)
	{
		Action<Class332> action = action_78;
		Action<Class332> action2;
		do
		{
			action2 = action;
			Action<Class332> value = (Action<Class332>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_78, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_165(Action<Class332> action_87)
	{
		Action<Class332> action = action_78;
		Action<Class332> action2;
		do
		{
			action2 = action;
			Action<Class332> value = (Action<Class332>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_78, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.tickByTickMidPoint(int reqId, long time, double midPoint)
	{
		Class14 @class = new Class14();
		@class.int_0 = reqId;
		@class.long_0 = time;
		@class.double_0 = midPoint;
		@class.action_0 = action_78;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_166(Action<Class237> action_87)
	{
		Action<Class237> action = action_79;
		Action<Class237> action2;
		do
		{
			action2 = action;
			Action<Class237> value = (Action<Class237>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_79, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_167(Action<Class237> action_87)
	{
		Action<Class237> action = action_79;
		Action<Class237> action2;
		do
		{
			action2 = action;
			Action<Class237> value = (Action<Class237>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_79, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.orderBound(long orderId, int apiClientId, int apiOrderId)
	{
		Class95 @class = new Class95();
		@class.long_0 = orderId;
		@class.int_0 = apiClientId;
		@class.int_1 = apiOrderId;
		@class.action_0 = action_79;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_168(Action<Class456> action_87)
	{
		Action<Class456> action = action_80;
		Action<Class456> action2;
		do
		{
			action2 = action;
			Action<Class456> value = (Action<Class456>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_80, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_169(Action<Class456> action_87)
	{
		Action<Class456> action = action_80;
		Action<Class456> action2;
		do
		{
			action2 = action;
			Action<Class456> value = (Action<Class456>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_80, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.completedOrder(Contract contract, Order order, OrderState orderState)
	{
		Class46 @class = new Class46();
		@class.contract_0 = contract;
		@class.order_0 = order;
		@class.orderState_0 = orderState;
		@class.action_0 = action_80;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_170(Action action_87)
	{
		Action action = action_81;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_81, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_171(Action action_87)
	{
		Action action = action_81;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_81, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.completedOrdersEnd()
	{
		Class19 @class = new Class19();
		@class.action_0 = action_81;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_172(Action<int, string> action_87)
	{
		Action<int, string> action = action_82;
		Action<int, string> action2;
		do
		{
			action2 = action;
			Action<int, string> value = (Action<int, string>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_82, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_173(Action<int, string> action_87)
	{
		Action<int, string> action = action_82;
		Action<int, string> action2;
		do
		{
			action2 = action;
			Action<int, string> value = (Action<int, string>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_82, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.replaceFAEnd(int reqId, string text)
	{
		Class60 @class = new Class60();
		@class.int_0 = reqId;
		@class.string_0 = text;
		@class.action_0 = action_82;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_174(Action<int, string> action_87)
	{
		Action<int, string> action = action_83;
		Action<int, string> action2;
		do
		{
			action2 = action;
			Action<int, string> value = (Action<int, string>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_83, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_175(Action<int, string> action_87)
	{
		Action<int, string> action = action_83;
		Action<int, string> action2;
		do
		{
			action2 = action;
			Action<int, string> value = (Action<int, string>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_83, value, action2);
		}
		while ((object)action != action2);
	}

	public void wshMetaData(int reqId, string dataJson)
	{
		Class33 @class = new Class33();
		@class.int_0 = reqId;
		@class.string_0 = dataJson;
		@class.action_0 = action_83;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_176(Action<int, string> action_87)
	{
		Action<int, string> action = action_84;
		Action<int, string> action2;
		do
		{
			action2 = action;
			Action<int, string> value = (Action<int, string>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_84, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_177(Action<int, string> action_87)
	{
		Action<int, string> action = action_84;
		Action<int, string> action2;
		do
		{
			action2 = action;
			Action<int, string> value = (Action<int, string>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_84, value, action2);
		}
		while ((object)action != action2);
	}

	public void wshEventData(int reqId, string dataJson)
	{
		Class6 @class = new Class6();
		@class.int_0 = reqId;
		@class.string_0 = dataJson;
		@class.action_0 = action_84;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_178(Action<Class480> action_87)
	{
		Action<Class480> action = action_85;
		Action<Class480> action2;
		do
		{
			action2 = action;
			Action<Class480> value = (Action<Class480>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_85, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_179(Action<Class480> action_87)
	{
		Action<Class480> action = action_85;
		Action<Class480> action2;
		do
		{
			action2 = action;
			Action<Class480> value = (Action<Class480>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_85, value, action2);
		}
		while ((object)action != action2);
	}

	public void historicalSchedule(int reqId, string startDateTime, string endDateTime, string timeZone, HistoricalSession[] sessions)
	{
		Class87 @class = new Class87();
		@class.int_0 = reqId;
		@class.string_0 = startDateTime;
		@class.string_1 = endDateTime;
		@class.string_2 = timeZone;
		@class.historicalSession_0 = sessions;
		@class.action_0 = action_85;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}

	public void method_180(Action<string> action_87)
	{
		Action<string> action = action_86;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Combine(action2, action_87);
			action = Interlocked.CompareExchange(ref action_86, value, action2);
		}
		while ((object)action != action2);
	}

	public void method_181(Action<string> action_87)
	{
		Action<string> action = action_86;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Remove(action2, action_87);
			action = Interlocked.CompareExchange(ref action_86, value, action2);
		}
		while ((object)action != action2);
	}

	void EWrapper.userInfo(int reqId, string whiteBrandingId)
	{
		Class56 @class = new Class56();
		@class.string_0 = whiteBrandingId;
		@class.action_0 = action_86;
		if (@class.action_0 != null)
		{
			synchronizationContext_0.Post(@class.method_0, null);
		}
	}
}
