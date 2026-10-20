using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using FXCommonObjects;

namespace FIX_API_Library;

// `daas scan` support (cTrader only): lists the broker catalog with SecurityListRequest and prices catalog symbols
// that are NOT in SymbolsList. Scan symbols live in _scanSymbols, never in SymbolsList, and their quotes are raised on
// OnScanQuote only. Every method reached from the Parse thread / logon path swallows its exceptions.
public partial class FIXConnect : IScanSource
{
	private sealed class ScanCatalogRequest
	{
		public string Id;

		public int Seq;

		public bool GotFragment;

		public string Error;

		public readonly List<CatalogSymbol> Symbols = new List<CatalogSymbol>();

		public readonly HashSet<long> SeenIds = new HashSet<long>();

		public readonly ManualResetEventSlim Done = new ManualResetEventSlim(false);
	}

	private sealed class ScanEntry
	{
		public GClass47 Symbol;

		// _scanEpoch value of the connection this subscription was last sent on.
		public int SentEpoch = -1;
	}

	private readonly ConcurrentDictionary<int, ScanEntry> _scanSymbols = new ConcurrentDictionary<int, ScanEntry>();

	private readonly object _scanSubLock = new object();

	private readonly object _scanCatalogLock = new object();

	private int _scanEpoch;

	private volatile ScanCatalogRequest _scanCatalogReq;

	public event GDelegate2 OnScanQuote;

	List<CatalogSymbol> IScanSource.ScanCatalog(int timeoutMs, out string why)
	{
		try
		{
			if (_Provider != FIXProvider.CTRADER)
			{
				why = "symbol list not available for provider " + _Provider;
				return null;
			}
			if (_sessionType != SessionQualifier.QUOTE)
			{
				why = "symbol list is only requested on the quote session";
				return null;
			}
			if (Status != ConnectionStatus.CONNECTED)
			{
				why = "not connected";
				return null;
			}
			lock (_scanCatalogLock)
			{
				ScanCatalogRequest scanCatalogRequest = new ScanCatalogRequest();
				scanCatalogRequest.Id = "daas" + Guid.NewGuid().ToString("N");
				_scanCatalogReq = scanCatalogRequest;
				try
				{
					string text = "320=" + scanCatalogRequest.Id + "|559=0|";
					string text2 = ConstructHeader("x", text);
					string text3 = ConstructTrailer(text2 + text);
					string text4 = (text2 + text + text3).Replace('|', '\u0001');
					int.TryParse(GetStrValue(text4.Split('\u0001'), "34=", 0, string.Empty), NumberStyles.Integer, CultureInfo.InvariantCulture, out scanCatalogRequest.Seq);
					SendMessage(text4);
					if (!scanCatalogRequest.Done.Wait(timeoutMs < 0 ? 0 : timeoutMs))
					{
						why = "no SecurityList reply within " + timeoutMs + " ms (the quote session may not answer SecurityListRequest)";
						return null;
					}
					if (scanCatalogRequest.Error != null)
					{
						why = scanCatalogRequest.Error;
						return null;
					}
					if (scanCatalogRequest.Symbols.Count == 0)
					{
						why = "SecurityList reply contained no symbols";
						return null;
					}
					why = null;
					return new List<CatalogSymbol>(scanCatalogRequest.Symbols);
				}
				finally
				{
					_scanCatalogReq = null;
				}
			}
		}
		catch (Exception ex)
		{
			why = "symbol list request failed: " + ex.Message;
			return null;
		}
	}

	GClass47 IScanSource.ScanSubscribe(CatalogSymbol symbol, out string why)
	{
		try
		{
			if (symbol == null || string.IsNullOrEmpty(symbol.Name))
			{
				why = "invalid catalog symbol";
				return null;
			}
			if (_Provider != FIXProvider.CTRADER || _sessionType != SessionQualifier.QUOTE)
			{
				why = "scan pricing not available for provider " + _Provider;
				return null;
			}
			if (symbol.Id <= 0 || symbol.Id > int.MaxValue)
			{
				why = "invalid symbol id " + symbol.Id;
				return null;
			}
			int num = (int)symbol.Id;
			if (!ScanIsNotConfigured(num, symbol.Name, out why))
			{
				return null;
			}
			lock (_scanSubLock)
			{
				ScanEntry value;
				if (_scanSymbols.TryGetValue(num, out value))
				{
					why = null;
					return value.Symbol;
				}
				value = new ScanEntry();
				value.Symbol = new GClass47(num, symbol.Name, 0.0, (symbol.Digits >= 0) ? symbol.Digits : 5);
				_scanSymbols[num] = value;
				if (Status == ConnectionStatus.CONNECTED && value.SentEpoch != _scanEpoch)
				{
					value.SentEpoch = _scanEpoch;
					SendMessage(MarketDataRequestMessage(value.Symbol, 1));
				}
				why = null;
				return value.Symbol;
			}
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
			if (symbol == null)
			{
				return;
			}
			lock (_scanSubLock)
			{
				ScanEntry value;
				if (_scanSymbols.TryRemove(symbol.UnicId, out value) && Status == ConnectionStatus.CONNECTED && value.SentEpoch == _scanEpoch)
				{
					SendMessage(MarketDataRequestMessage(value.Symbol, 2));
				}
			}
		}
		catch (Exception ex)
		{
			SafeScanLog("scan unsubscribe failed: " + ex.Message);
		}
	}

	// True when the session does not already hold the symbol (by id or name). Enumerating SymbolsList is unlocked
	// elsewhere too, so a concurrent modification is retried and, if it persists, the subscription is refused.
	private bool ScanIsNotConfigured(int id, string name, out string why)
	{
		for (int i = 0; i < 3; i++)
		{
			try
			{
				FXSymbolList symbolsList = SymbolsList;
				if (symbolsList != null && (symbolsList.GetSymbolByUnicnum(id) != null || symbolsList.GetSymbolByName(name) != null))
				{
					why = "already in the session";
					return false;
				}
				why = null;
				return true;
			}
			catch (Exception)
			{
				Thread.Sleep(5);
			}
		}
		why = "could not check the session symbol list";
		return false;
	}

	private void SafeScanLog(string message)
	{
		try
		{
			WriteToLog(message);
		}
		catch (Exception)
		{
		}
	}

	// Parse thread, case 'A' (before Status becomes CONNECTED): a new connection starts a new subscription epoch.
	private void ScanBeginLogon()
	{
		try
		{
			lock (_scanSubLock)
			{
				_scanEpoch++;
			}
		}
		catch (Exception)
		{
		}
	}

	// Parse thread, case 'A' (after SubsribeAllSymbols): re-subscribes every scan symbol not already sent on this connection.
	private void ScanResubscribeAll()
	{
		try
		{
			if (_Provider != FIXProvider.CTRADER || _sessionType != SessionQualifier.QUOTE || _scanSymbols.IsEmpty)
			{
				return;
			}
			lock (_scanSubLock)
			{
				foreach (ScanEntry value in _scanSymbols.Values)
				{
					if (value.SentEpoch != _scanEpoch)
					{
						value.SentEpoch = _scanEpoch;
						value.Symbol.gclass21_0.list_0.Clear();
						value.Symbol.gclass21_0.list_1.Clear();
						SendMessage(MarketDataRequestMessage(value.Symbol, 1));
					}
				}
			}
		}
		catch (Exception ex)
		{
			SafeScanLog("scan resubscribe failed: " + ex.Message);
		}
	}

	// Parse thread, ProcessMarketDataUpdate: the scan symbol for a 55= value, or null.
	private GClass47 ScanFindSymbol(string idText)
	{
		try
		{
			int result;
			ScanEntry value;
			if (_Provider == FIXProvider.CTRADER && !_scanSymbols.IsEmpty && int.TryParse(idText, NumberStyles.Integer, CultureInfo.InvariantCulture, out result) && _scanSymbols.TryGetValue(result, out value))
			{
				return value.Symbol;
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private void ScanRaiseQuote(GClass47 symbol)
	{
		try
		{
			this.OnScanQuote?.Invoke(this, symbol);
		}
		catch (Exception ex)
		{
			SafeScanLog("scan quote handler failed: " + ex.Message);
		}
	}

	// Parse thread, case 'Y' (MarketDataRequestReject): true when it concerns a scan symbol, which must not reach
	// OnSubscriptionFailed (strategies/UI only know configured symbols).
	private bool ScanIsScanSymbolReject(string[] key_values)
	{
		try
		{
			if (_Provider == FIXProvider.CTRADER && !_scanSymbols.IsEmpty)
			{
				int result;
				return int.TryParse(GetStrValue(key_values, "262=", 0, string.Empty), NumberStyles.Integer, CultureInfo.InvariantCulture, out result) && _scanSymbols.ContainsKey(result);
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	// Parse thread, cases '3' and 'j': true when the message rejects our pending SecurityListRequest (then the normal
	// handler, which would reconnect the session on a session-level reject, is skipped).
	private bool ScanOnReject(string[] key_values, bool sessionLevel)
	{
		try
		{
			ScanCatalogRequest scanCatalogRequest = _scanCatalogReq;
			if (scanCatalogRequest == null || scanCatalogRequest.Done.IsSet)
			{
				return false;
			}
			bool flag = GetStrValue(key_values, "372=", 0, string.Empty) == "x";
			if (!flag)
			{
				flag = (sessionLevel ? (scanCatalogRequest.Seq > 0 && GetStrValue(key_values, "45=", 0, string.Empty) == scanCatalogRequest.Seq.ToString(CultureInfo.InvariantCulture)) : (GetStrValue(key_values, "379=", 0, string.Empty) == scanCatalogRequest.Id));
			}
			if (!flag)
			{
				return false;
			}
			scanCatalogRequest.Error = "SecurityListRequest rejected by the broker (" + (sessionLevel ? "session reject" : "business reject") + "): " + GetStrValue(key_values, "58=", 0, string.Empty);
			scanCatalogRequest.Done.Set();
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	// Parse thread, case 'y': collects the SecurityList reply (possibly several fragments, 893=N = more to come).
	private void ScanOnSecurityList(string[] key_values)
	{
		try
		{
			ScanCatalogRequest scanCatalogRequest = _scanCatalogReq;
			if (scanCatalogRequest == null || scanCatalogRequest.Done.IsSet)
			{
				return;
			}
			string strValue = GetStrValue(key_values, "320=", 0, string.Empty);
			if (strValue != scanCatalogRequest.Id && (strValue.Length != 0 || !scanCatalogRequest.GotFragment))
			{
				return;
			}
			string strValue2 = GetStrValue(key_values, "560=", 0, "0");
			if (strValue2 != "0")
			{
				scanCatalogRequest.Error = "SecurityListRequest rejected by the broker (560=" + strValue2 + "): " + GetStrValue(key_values, "58=", 0, string.Empty);
				scanCatalogRequest.Done.Set();
				return;
			}
			scanCatalogRequest.GotFragment = true;
			int i = 0;
			while (i < key_values.Length)
			{
				string text = key_values[i];
				int result;
				if (!text.StartsWith("55=", StringComparison.Ordinal))
				{
					i++;
					continue;
				}
				string text2 = null;
				int num = -1;
				int j;
				for (j = i + 1; j < key_values.Length && !key_values[j].StartsWith("55=", StringComparison.Ordinal); j++)
				{
					string text3 = key_values[j];
					if (text3.StartsWith("1007=", StringComparison.Ordinal))
					{
						text2 = text3.Substring(5);
					}
					else if (text3.StartsWith("1008=", StringComparison.Ordinal) && !int.TryParse(text3.Substring(5), NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
					{
						num = -1;
					}
				}
				if (int.TryParse(text.Substring(3), NumberStyles.Integer, CultureInfo.InvariantCulture, out result) && !string.IsNullOrEmpty(text2) && scanCatalogRequest.SeenIds.Add(result))
				{
					CatalogSymbol catalogSymbol = new CatalogSymbol();
					catalogSymbol.Name = text2;
					catalogSymbol.Id = result;
					catalogSymbol.Digits = num;
					catalogSymbol.Priceable = true;
					scanCatalogRequest.Symbols.Add(catalogSymbol);
				}
				i = j;
			}
			if (GetStrValue(key_values, "893=", 0, "Y") != "N")
			{
				scanCatalogRequest.Done.Set();
			}
		}
		catch (Exception ex)
		{
			SafeScanLog("SecurityList parse failed: " + ex.Message);
		}
	}
}
