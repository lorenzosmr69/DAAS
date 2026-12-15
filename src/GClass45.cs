using System.Collections.Generic;
using System.Linq;
using CryptoWebSocketAPI;
using DAAS.Strategies.MultiHedge;
using FXCommonObjects;

public static class GClass45
{
	private sealed class Class365
	{
		public FXSession fxsession_0;

		internal bool method_0(SessionMapping sessionMapping_0)
		{
			return sessionMapping_0.sessionName == fxsession_0.SessionName;
		}
	}

	public static string smethod_0(this FXSession fxsession_0, string string_0, List<SessionMapping> list_0)
	{
		Class365 @class = new Class365();
		@class.fxsession_0 = fxsession_0;
		SessionMapping sessionMapping = list_0.FirstOrDefault(@class.method_0);
		if (sessionMapping == null)
		{
			return string_0;
		}
		return sessionMapping.getNameForInstrument(string_0);
	}

	public static bool smethod_1(this FXSession fxsession_0)
	{
		if (fxsession_0.tradeConnectionType != SessionType.MT4 && fxsession_0.tradeConnectionType != SessionType.MT5)
		{
			return true;
		}
		return false;
	}

	public static string smethod_2(this FXSession fxsession_0)
	{
		string result = Class439.smethod_0(-435311354);
		if (fxsession_0.quoteConnectionType == SessionType.BJF_FEED)
		{
			result = Class439.smethod_0(-435311329);
		}
		else if (fxsession_0.quoteConnectionType == SessionType.FIX)
		{
			result = Class439.smethod_0(-435311340);
		}
		else if (fxsession_0.quoteConnectionType == SessionType.MT4)
		{
			result = Class439.smethod_0(-435311329);
		}
		else if (fxsession_0.quoteConnectionType == SessionType.MT5 || fxsession_0.quoteConnectionType == SessionType.TRADELOCKER || fxsession_0.quoteConnectionType == SessionType.DXTRADE || fxsession_0.quoteConnectionType == SessionType.PEPPERSTONE || fxsession_0.quoteConnectionType == SessionType.BINANCE_FIX)
		{
			result = Class439.smethod_0(-435311329);
		}
		else if (fxsession_0.quoteConnectionType == SessionType.CRYPTO_WS && fxsession_0.QuotesSession != null)
		{
			switch ((fxsession_0.QuotesSession as Class363).method_8())
			{
			case CryptoWebSocketExchange.WS_BITBANK:
				result = Class439.smethod_0(-435311370);
				break;
			case CryptoWebSocketExchange.WS_CEX_IO:
			case CryptoWebSocketExchange.WS_FTX:
				result = Class439.smethod_0(-435311340);
				break;
			case CryptoWebSocketExchange.WS_GMOCOIN:
				result = Class439.smethod_0(-435311412);
				break;
			case CryptoWebSocketExchange.WS_BITSTAMP:
			case CryptoWebSocketExchange.WS_HUOBI:
				result = Class439.smethod_0(-435311354);
				break;
			case CryptoWebSocketExchange.WS_BINANCE:
			case CryptoWebSocketExchange.WS_BINANCE_USDT_FUTURES:
			case CryptoWebSocketExchange.WS_BITFINEX:
			case CryptoWebSocketExchange.WS_BYBIT:
			case CryptoWebSocketExchange.WS_BYBIT_USDT_PERPETUAL:
			case CryptoWebSocketExchange.WS_COINMETRO:
			case CryptoWebSocketExchange.WS_HITBTC:
			case CryptoWebSocketExchange.WS_KRAKEN:
			case CryptoWebSocketExchange.WS_KUKOIN_FUTURES:
				result = Class439.smethod_0(-435311329);
				break;
			case CryptoWebSocketExchange.WS_BITTREX:
			case CryptoWebSocketExchange.WS_DERIBIT:
			case CryptoWebSocketExchange.WS_GDAX:
			case CryptoWebSocketExchange.WS_HUOBI_SWAP:
			case CryptoWebSocketExchange.WS_HUOBI_USDT_SWAP:
			case CryptoWebSocketExchange.WS_OKEX_V5:
				result = Class439.smethod_0(-435311390);
				break;
			case CryptoWebSocketExchange.WS_POLONIEX:
				result = Class439.smethod_0(-435311368);
				break;
			}
		}
		return result;
	}
}
