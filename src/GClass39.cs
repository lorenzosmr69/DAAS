using System;
using System.Collections.Generic;
using System.Linq;
using TradingAPI.MT4Server;

public sealed class GClass39
{
	private sealed class Class352
	{
		public string string_0;

		internal bool method_0(SymbolInfo symbolInfo_0)
		{
			return symbolInfo_0.Currency == string_0;
		}
	}

	private sealed class Class353
	{
		public int int_0;

		internal bool method_0(Order order_0)
		{
			return order_0.Ticket == int_0;
		}
	}

	private sealed class Class354
	{
		public string string_0;

		internal bool method_0(SymbolInfo symbolInfo_0)
		{
			return symbolInfo_0.Currency == string_0;
		}
	}

	private sealed class Class355
	{
		public string string_0;

		internal bool method_0(QuoteEventArgs quoteEventArgs_0)
		{
			return quoteEventArgs_0.Symbol == string_0;
		}
	}

	public GClass65 gclass65_0;

	public bool bool_0;

	public double double_0;

	public double double_1;

	public double double_2;

	public double double_3;

	public QuoteEventHandler quoteEventHandler_0;

	public OrderUpdateEventHandler orderUpdateEventHandler_0;

	public ConnectEventHandler connectEventHandler_0;

	public DisconnectEventHandler disconnectEventHandler_0;

	public List<Order> list_0 = new List<Order>();

	public List<QuoteEventArgs> list_1 = new List<QuoteEventArgs>();

	public List<SymbolInfo> list_2 = new List<SymbolInfo>();

	public TimeSpan timeSpan_0 = TimeSpan.MinValue;

	public Order[] method_0()
	{
		return list_0.ToArray();
	}

	public Order method_1(int int_0)
	{
		Class353 @class = new Class353();
		@class.int_0 = int_0;
		return list_0.FirstOrDefault(@class.method_0);
	}

	public SymbolInfo method_2(string string_0)
	{
		Class352 @class = new Class352();
		@class.string_0 = string_0;
		return list_2.FirstOrDefault(@class.method_0);
	}

	public QuoteEventArgs method_3(string string_0)
	{
		Class355 @class = new Class355();
		@class.string_0 = string_0;
		return list_1.FirstOrDefault(@class.method_0);
	}

	public bool method_4(string string_0)
	{
		Class354 @class = new Class354();
		@class.string_0 = string_0;
		return list_2.Exists(@class.method_0);
	}
}
