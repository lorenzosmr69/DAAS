using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

// `daas scan` support (IScanSource): Binance's instrument list as the catalog, and book tickers for catalog symbols that
// are not in the session. Scan symbols are kept apart from SymbolsList (nothing saved with the session, nothing seen by
// strategies); SyncSubscriptions subscribes them like the session's own symbols, also after a reconnect, and their
// quotes go to OnScanQuote only.
public sealed partial class BinanceFixConnector : IScanSource
{
	// Binance symbol -> scan symbol object.
	private readonly ConcurrentDictionary<string, GClass47> scanSymbols = new ConcurrentDictionary<string, GClass47>(StringComparer.Ordinal);

	private readonly object scanEventLock = new object();

	private GDelegate2 scanQuoteHandlers;

	event GDelegate2 IScanSource.OnScanQuote
	{
		add
		{
			lock (scanEventLock)
			{
				scanQuoteHandlers = (GDelegate2)Delegate.Combine(scanQuoteHandlers, value);
			}
		}
		remove
		{
			lock (scanEventLock)
			{
				scanQuoteHandlers = (GDelegate2)Delegate.Remove(scanQuoteHandlers, value);
			}
		}
	}

	List<CatalogSymbol> IScanSource.ScanCatalog(int timeoutMs, out string why)
	{
		why = null;
		try
		{
			Dictionary<string, BnInstrument> cat = catalog;
			if (cat == null || cat.Count == 0 || (DateTime.UtcNow - catalogAtUtc).TotalHours > 6.0)
			{
				BnLink l = link;
				if (l == null || status != FXCommonObjects.ConnectionStatus.CONNECTED)
				{
					why = "not connected";
					return null;
				}
				string id = AskCatalog(l, true);
				if (id == null || !instrumentRequests.TryGetValue(id, out BnInstrumentRequest r))
				{
					why = "instrument list request not sent";
					return null;
				}
				bool got = r.Done.Wait(Math.Max(timeoutMs, 0));
				instrumentRequests.TryRemove(id, out BnInstrumentRequest _);
				cat = catalog;
				if (!got || cat == null || cat.Count == 0)
				{
					why = "no instrument list from Binance within " + timeoutMs + " ms";
					return null;
				}
			}
			return cat.Values.Where(i => !string.IsNullOrEmpty(i.Symbol)).Select(i => new CatalogSymbol
			{
				Name = i.Symbol,
				Id = 0L,
				Digits = i.Digits
			}).ToList();
		}
		catch (Exception ex)
		{
			why = "instrument list failed: " + ex.Message;
			return null;
		}
	}

	GClass47 IScanSource.ScanSubscribe(CatalogSymbol symbol, out string why)
	{
		why = null;
		try
		{
			if (symbol == null || string.IsNullOrEmpty(symbol.Name))
			{
				why = "no symbol";
				return null;
			}
			string name = BinanceName(symbol.Name);
			if (targets.ContainsKey(name))
			{
				why = "already in the session";
				return null;
			}
			if (refused.TryGetValue(name, out string reason))
			{
				why = "refused by Binance: " + reason;
				return null;
			}
			Dictionary<string, BnInstrument> cat = catalog;
			if (cat != null && cat.Count > 0 && !cat.ContainsKey(name))
			{
				why = "not in Binance's instrument list";
				return null;
			}
			int digits = (symbol.Digits >= 0) ? symbol.Digits : TickDigits(name);
			GClass47 sym = scanSymbols.GetOrAdd(name, _ => new GClass47(0, name, 0.0, (digits >= 0) ? digits : 8));
			BnLink l = link;
			if (l != null && l.LoggedOn)
			{
				SyncSubscriptions(l);
			}
			return sym;
		}
		catch (Exception ex)
		{
			why = "subscribe failed: " + ex.Message;
			return null;
		}
	}

	void IScanSource.ScanUnsubscribe(GClass47 symbol)
	{
		try
		{
			if (symbol == null || string.IsNullOrEmpty(symbol.Name))
			{
				return;
			}
			string name = BinanceName(symbol.Name);
			if (scanSymbols.TryGetValue(name, out GClass47 existing) && ReferenceEquals(existing, symbol))
			{
				((ICollection<KeyValuePair<string, GClass47>>)scanSymbols).Remove(new KeyValuePair<string, GClass47>(name, existing));
				BnLink l = link;
				if (l != null && l.LoggedOn)
				{
					SyncSubscriptions(l);
				}
			}
		}
		catch (Exception ex)
		{
			WriteToLog("scan unsubscribe error: " + ex.Message);
		}
	}
}
