using System.Collections.Generic;

// A connector that can list every symbol it could price and price extra ones for a `daas scan` only.
// Scan symbols never enter the connector's SymbolsList (so they are never saved with the session, never
// replaced by the session window, never seen by strategies): their quotes are raised on OnScanQuote, not
// OnNewQuote. A reconnect re-subscribes them until ScanUnsubscribe.
internal sealed class CatalogSymbol
{
	public string Name;

	// Connector id (cTrader FIX symbol id, TradeLocker tradableInstrumentId).
	public long Id;

	// Price digits, -1 when the connector does not know them.
	public int Digits = -1;

	// False when the connector knows it cannot stream this symbol (e.g. TradeLocker without an INFO route).
	public bool Priceable = true;
}

internal interface IScanSource
{
	// Every symbol the connector can price. Null (with why) when it cannot list them; blocks up to timeoutMs.
	List<CatalogSymbol> ScanCatalog(int timeoutMs, out string why);

	// Starts pricing a catalog symbol for the scan. Returns its symbol object (quotes arrive on OnScanQuote with
	// it), or null with why. A symbol already in SymbolsList is not a scan symbol: callers use the normal one.
	GClass47 ScanSubscribe(CatalogSymbol symbol, out string why);

	// Stops pricing a scan symbol (idempotent).
	void ScanUnsubscribe(GClass47 symbol);

	event GDelegate2 OnScanQuote;
}
