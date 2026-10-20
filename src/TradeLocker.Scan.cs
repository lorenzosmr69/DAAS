using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.WebSockets;
using FXCommonObjects;

// `daas scan` support (IScanSource): the full instrument list and extra price subscriptions that are not part of the
// session. Scan symbols are kept apart from SymbolsList and symbolMap (so no REST polling, no instrument-details calls,
// nothing saved with the session, nothing seen by strategies); they are priced only by the price stream and their quotes
// go to OnScanQuote. Inside the stream session they use the subscription key ScanKeyPrefix + name, so they can never
// collide with a configured symbol's bookkeeping (bySymbol / bySid / streamSubscribed / streamQuotedAt).
public sealed partial class TradeLockerConnector : IScanSource
{
	private sealed class ScanEntry
	{
		public TlInstrument Inst;
		public GClass47 Sym;
	}

	private const string ScanKeyPrefix = "\u0001";

	// RSocket CANCEL: stream id (4 bytes, big endian), then 6 bits frame type 0x09 and 10 bits flags (none):
	// byte 4 = 0x09 << 2 = 0x24, byte 5 = 0x00. No payload. (Same layout as RequestN: 0x08 << 2 = 0x20.)
	private const byte RSocketCancelTypeByte = 0x24;

	private readonly ConcurrentDictionary<string, ScanEntry> scanSymbols = new ConcurrentDictionary<string, ScanEntry>(StringComparer.Ordinal);

	// Subscription keys whose stream the live stream session must cancel.
	private readonly ConcurrentQueue<string> scanCancels = new ConcurrentQueue<string>();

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

	private static bool IsScanKey(string name)
	{
		return name != null && name.StartsWith(ScanKeyPrefix, StringComparison.Ordinal);
	}

	List<CatalogSymbol> IScanSource.ScanCatalog(int timeoutMs, out string why)
	{
		why = null;
		try
		{
			Dictionary<string, TlInstrument> byName = instrumentsByName;
			if (byName == null || byName.Count == 0)
			{
				why = "not connected";
				return null;
			}
			List<CatalogSymbol> list = new List<CatalogSymbol>(byName.Count);
			foreach (TlInstrument inst in byName.Values.ToArray())
			{
				if (inst == null || string.IsNullOrEmpty(inst.Name))
				{
					continue;
				}
				list.Add(new CatalogSymbol
				{
					Name = inst.Name,
					Id = inst.Id,
					Digits = inst.TickDigits,
					Priceable = inst.InfoRoutes != null && inst.InfoRoutes.Count > 0
				});
			}
			return list;
		}
		catch (Exception ex)
		{
			why = "catalog failed: " + ex.Message;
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
			if (!StreamWanted)
			{
				why = "the price stream is switched off (polling)";
				return null;
			}
			Dictionary<string, TlInstrument> byName = instrumentsByName;
			TlInstrument inst = null;
			if (byName != null && !byName.TryGetValue(symbol.Name, out inst))
			{
				inst = FindInstrument(symbol.Name);
			}
			if (inst == null || (symbol.Id > 0 && inst.Id != symbol.Id))
			{
				why = "not in the instrument list";
				return null;
			}
			if (inst.InfoRoutes == null || inst.InfoRoutes.Count == 0)
			{
				why = "no price route";
				return null;
			}
			if (IsInSession(inst))
			{
				why = "already in the session";
				return null;
			}
			string key = ScanKeyPrefix + inst.Name;
			if (scanSymbols.TryGetValue(key, out ScanEntry existing))
			{
				return existing.Sym;
			}
			ScanEntry entry = new ScanEntry
			{
				Inst = inst,
				Sym = new GClass47((int)inst.Id, inst.Name, 0.0, inst.TickDigits >= 0 ? inst.TickDigits : 8)
			};
			if (!scanSymbols.TryAdd(key, entry))
			{
				if (scanSymbols.TryGetValue(key, out existing))
				{
					return existing.Sym;
				}
				why = "subscribe failed";
				return null;
			}
			return entry.Sym;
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
			string key = ScanKeyPrefix + symbol.Name;
			if (!scanSymbols.TryGetValue(key, out ScanEntry entry) || !ReferenceEquals(entry.Sym, symbol))
			{
				return;
			}
			if (((ICollection<KeyValuePair<string, ScanEntry>>)scanSymbols).Remove(new KeyValuePair<string, ScanEntry>(key, entry)))
			{
				scanCancels.Enqueue(key);
			}
		}
		catch (Exception ex)
		{
			WriteToLog("scan unsubscribe error: " + ex.Message);
		}
	}

	// True when a configured (SymbolsList) symbol is this instrument.
	private bool IsInSession(TlInstrument inst)
	{
		GClass47[] session;
		try
		{
			session = SymbolsList.ToArray();
		}
		catch
		{
			return true;
		}
		Dictionary<string, TlInstrument> map = symbolMap;
		foreach (GClass47 s in session)
		{
			if (s == null)
			{
				continue;
			}
			if (string.Equals(s.Name, inst.Name, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (map.TryGetValue(s.Name, out TlInstrument mapped) && mapped.Id == inst.Id)
			{
				return true;
			}
		}
		return false;
	}

	// Stream session, every loop pass: cancel the streams of unsubscribed scan symbols and forget their bookkeeping, so a
	// later ScanSubscribe of the same symbol subscribes again. A key that has no stream in this session needs nothing.
	private void ScanSendCancels(ClientWebSocket ws, Dictionary<int, string> bySid, Dictionary<string, int> bySymbol, Dictionary<int, int> received)
	{
		string key;
		while (scanCancels.TryDequeue(out key))
		{
			try
			{
				if (!bySymbol.TryGetValue(key, out int sid))
				{
					continue;
				}
				// Forget first: whatever happens to the send, a reconnect starts clean and this session never keeps a stale entry.
				Unsubscribed(sid, bySid, bySymbol, received);
				WsSend(ws, new byte[6]
				{
					(byte)(sid >> 24),
					(byte)(sid >> 16),
					(byte)(sid >> 8),
					(byte)sid,
					RSocketCancelTypeByte,
					0
				});
			}
			catch (Exception ex) when (!(ex is WebSocketException || ex is IOException || ex is ObjectDisposedException || ex is OperationCanceledException))
			{
				WriteToLog("scan cancel error: " + ex.Message);
			}
		}
	}

	// Stream session, in the subscribe pass: subscribe the scan symbols that have no stream yet (also after a reconnect,
	// the bookkeeping of the new session is empty).
	private void ScanSubscribePass(ClientWebSocket ws, Dictionary<int, string> bySid, Dictionary<string, int> bySymbol, Dictionary<int, int> received, HashSet<string> refused, ref int nextSid, ref DateTime firstSubscribe)
	{
		KeyValuePair<string, ScanEntry>[] entries;
		try
		{
			entries = scanSymbols.ToArray();
		}
		catch (Exception ex)
		{
			WriteToLog("scan subscribe error: " + ex.Message);
			return;
		}
		foreach (KeyValuePair<string, ScanEntry> kv in entries)
		{
			try
			{
				TlInstrument inst = kv.Value.Inst;
				if (bySymbol.ContainsKey(kv.Key) || refused.Contains(kv.Key) || inst.InfoRoutes.Count == 0)
				{
					continue;
				}
				int sid = nextSid;
				nextSid += 2;
				WsSend(ws, RequestStream(sid, "quotes." + inst.InfoRoutes[0] + "." + inst.Id));
				bySid[sid] = kv.Key;
				bySymbol[kv.Key] = sid;
				streamSubscribed[kv.Key] = 0;
				received[sid] = 0;
				if (firstSubscribe == DateTime.MinValue)
				{
					firstSubscribe = DateTime.Now;
				}
			}
			catch (Exception ex) when (!(ex is WebSocketException || ex is IOException || ex is ObjectDisposedException || ex is OperationCanceledException))
			{
				WriteToLog("scan subscribe error on " + kv.Value.Sym.Name + ": " + ex.Message);
			}
		}
	}

	// A stream tick of a scan symbol (key = ScanKeyPrefix + name). Same price/timestamp/change rules as ApplyQuote, but the
	// quote goes to OnScanQuote only. A key that is no longer in scanSymbols (unsubscribed) is ignored.
	private void ApplyScanQuote(string key, double bid, double ask)
	{
		try
		{
			if (bid <= 0.0 || ask <= 0.0 || !scanSymbols.TryGetValue(key, out ScanEntry entry))
			{
				return;
			}
			GClass47 sym = entry.Sym;
			double oldBid = sym.double_4;
			double oldAsk = sym.double_5;
			sym.double_4 = bid;
			sym.double_5 = ask;
			sym.dateTime_0 = DateTime.Now;
			sym.dateTime_1 = DateTime.Now;
			double eps = Math.Pow(10.0, -Math.Max(sym.NumDigits, 0) - 1);
			if (Math.Abs(bid - oldBid) <= eps && Math.Abs(ask - oldAsk) <= eps)
			{
				return;
			}
			GDelegate2 handlers;
			lock (scanEventLock)
			{
				handlers = scanQuoteHandlers;
			}
			if (handlers == null)
			{
				return;
			}
			try
			{
				handlers(this, sym);
			}
			catch (Exception ex)
			{
				WriteToLog("scan quote handler error on " + sym.Name + ": " + ex.Message);
			}
		}
		catch (Exception ex)
		{
			WriteToLog("scan quote error: " + ex.Message);
		}
	}
}
