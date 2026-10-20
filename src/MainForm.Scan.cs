using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using DAAS.Strategies.OneLeg;
using FXCommonObjects;
using Newtonsoft.Json.Linq;

// `daas scan`: which symbols are arbitrable between a fast price session and a slow broker session.
//   scan-discover  lists every symbol both connectors can price (their full catalogs when they implement
//                  IScanSource, else the session's symbols), paired like OneLeg's auto mapping; runs on a
//                  worker thread (a FIX symbol list is a network round trip), the CLI polls it.
//   scan-start     records the discovered pairs (PriceRecorder). Symbols the session already has come through
//                  the normal quote path; the others are priced for the scan only (IScanSource.ScanSubscribe)
//                  and dropped when it ends. Also notes which OneLeg strategies trade on the slow session, so
//                  the report can take real slippage and fill times from their logs.
// It only reads prices: nothing is traded, no strategy is needed or touched.
public sealed partial class MainForm
{
	private volatile PriceRecorder priceRecorder;

	// The last finished scan, for `daas scan status` after it ended.
	private PriceRecorder lastScan;

	private const int MaxScanMinutes = 24 * 60;

	private const int MaxScanPairs = 40;

	private const int CatalogTimeoutMs = 15000;

	private sealed class ScanSide
	{
		public string Name;
		public long Id;
		public int Digits = -1;
		// The session's own symbol of that market (normal quote path), else null: priced for the scan only.
		public GClass47 Configured;
		public CatalogSymbol Catalog;
	}

	private sealed class ScanPairCandidate
	{
		public string Name;
		public ScanSide Fast;
		public ScanSide Slow;
	}

	private sealed class ScanDiscovery
	{
		public string Fast;
		public string Slow;
		public DateTime Started = DateTime.Now;
		public DateTime Finished = DateTime.MinValue;
		public volatile bool Done;
		public string Error;
		public int FastCount;
		public int SlowCount;
		public bool FastFull;
		public bool SlowFull;
		public List<string> Notes = new List<string>();
		public List<ScanPairCandidate> Pairs = new List<ScanPairCandidate>();
	}

	private ScanDiscovery scanDiscovery;

	// Scan-only subscriptions of the running scan, dropped when it ends.
	private readonly List<KeyValuePair<IScanSource, GClass47>> scanSubscriptions = new List<KeyValuePair<IScanSource, GClass47>>();

	private readonly List<IScanSource> scanHooked = new List<IScanSource>();

	private bool Cli_ScanSessions(JObject req, out FXSession fast, out FXSession slow, out JObject error)
	{
		error = null;
		slow = null;
		fast = Cli_FindSession((string)req["fast"], out string why);
		if (fast != null)
		{
			slow = Cli_FindSession((string)req["slow"], out why);
		}
		if (fast == null || slow == null)
		{
			error = LocalControl.Error(why);
			return false;
		}
		if (fast == slow || fast.QuotesSession == slow.QuotesSession)
		{
			error = LocalControl.Error("fast and slow must be two different price sessions");
			return false;
		}
		if (fast.quoteSession == null || slow.quoteSession == null)
		{
			error = LocalControl.Error("session '" + (fast.quoteSession == null ? fast : slow).SessionName + "' has no price connection");
			return false;
		}
		return true;
	}

	private JObject Cli_ScanDiscover(JObject req)
	{
		if (!Cli_ScanSessions(req, out FXSession fast, out FXSession slow, out JObject error))
		{
			return error;
		}
		ScanDiscovery d = scanDiscovery;
		bool same = d != null && d.Fast == fast.SessionName && d.Slow == slow.SessionName;
		bool fresh = same && (!d.Done || (d.Error == null && (DateTime.Now - d.Finished).TotalMinutes < 10.0 && (bool?)req["refresh"] != true));
		if (!fresh)
		{
			d = new ScanDiscovery { Fast = fast.SessionName, Slow = slow.SessionName };
			scanDiscovery = d;
			GInterface0 fq = fast.quoteSession;
			GInterface0 sq = slow.quoteSession;
			ScanDiscovery job = d;
			new Thread(() => RunScanDiscovery(job, fq, sq)) { IsBackground = true, Name = "Scan discovery" }.Start();
		}
		return Cli_Ok(ScanDiscoveryJson(d));
	}

	private static void RunScanDiscovery(ScanDiscovery d, GInterface0 fq, GInterface0 sq)
	{
		try
		{
			List<ScanSide> fast = ScanCatalogOf(d.Fast, fq, d.Notes, out d.FastFull);
			List<ScanSide> slow = ScanCatalogOf(d.Slow, sq, d.Notes, out d.SlowFull);
			d.FastCount = fast.Count;
			d.SlowCount = slow.Count;
			Dictionary<string, ScanSide> fastByName = new Dictionary<string, ScanSide>(StringComparer.Ordinal);
			foreach (ScanSide s in fast)
			{
				fastByName[s.Name] = s;
			}
			HashSet<string> usedFast = new HashSet<string>(StringComparer.Ordinal);
			// Slow (broker) symbols drive the pairing: configured ones first, then alphabetical.
			foreach (ScanSide s in slow.OrderBy(x => x.Configured == null).ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase))
			{
				if (s.Catalog != null && !s.Catalog.Priceable)
				{
					continue;
				}
				string f = SymbolAutoMap.Find(s.Name, fastByName.Keys.Where(k => !usedFast.Contains(k)));
				if (f == null)
				{
					continue;
				}
				usedFast.Add(f);
				d.Pairs.Add(new ScanPairCandidate { Name = s.Name, Fast = fastByName[f], Slow = s });
			}
		}
		catch (Exception ex)
		{
			d.Error = ex.Message;
		}
		d.Finished = DateTime.Now;
		d.Done = true;
	}

	// A session's priceable symbols: the connector's full catalog when it can list one, else its own symbols.
	private static List<ScanSide> ScanCatalogOf(string session, GInterface0 c, List<string> notes, out bool full)
	{
		GClass47[] configured = c.SymbolsList.ToArray().Where(s => s != null && !string.IsNullOrEmpty(s.Name)).ToArray();
		List<CatalogSymbol> catalog = null;
		string why = null;
		if (c is IScanSource src)
		{
			try
			{
				catalog = src.ScanCatalog(CatalogTimeoutMs, out why);
			}
			catch (Exception ex)
			{
				why = ex.Message;
			}
		}
		else
		{
			why = "this connection type cannot list its symbols";
		}
		full = catalog != null;
		if (catalog == null)
		{
			notes.Add(session + ": " + (why ?? "no symbol list") + "; only its " + configured.Length + " session symbols are used");
			return configured.Select(g => new ScanSide { Name = g.Name, Id = g.UnicId, Digits = g.NumDigits, Configured = g }).ToList();
		}
		List<ScanSide> list = new List<ScanSide>();
		HashSet<GClass47> seen = new HashSet<GClass47>();
		foreach (CatalogSymbol cs in catalog.Where(x => x != null && !string.IsNullOrEmpty(x.Name)))
		{
			// The session's symbol of the same market: same name, or same id naming the same market.
			GClass47 own = configured.FirstOrDefault(g => g.Name.Equals(cs.Name, StringComparison.OrdinalIgnoreCase))
				?? configured.FirstOrDefault(g => cs.Id > 0 && g.UnicId == cs.Id && SymbolAutoMap.SameMarket(g.Name, cs.Name));
			if (own != null)
			{
				if (!seen.Add(own))
				{
					continue;
				}
				list.Add(new ScanSide { Name = own.Name, Id = cs.Id, Digits = own.NumDigits, Configured = own, Catalog = cs });
			}
			else
			{
				list.Add(new ScanSide { Name = cs.Name, Id = cs.Id, Digits = cs.Digits, Catalog = cs });
			}
		}
		// Session symbols the catalog did not list (renamed, or a catalog without them) still count.
		foreach (GClass47 g in configured.Where(g => !seen.Contains(g) && !list.Any(x => x.Name.Equals(g.Name, StringComparison.OrdinalIgnoreCase))))
		{
			list.Add(new ScanSide { Name = g.Name, Id = g.UnicId, Digits = g.NumDigits, Configured = g });
		}
		return list;
	}

	private static JObject ScanDiscoveryJson(ScanDiscovery d)
	{
		JObject o = new JObject();
		o["fast"] = d.Fast;
		o["slow"] = d.Slow;
		o["done"] = d.Done;
		o["error"] = d.Error;
		if (!d.Done)
		{
			return o;
		}
		o["fast_symbols"] = d.FastCount;
		o["slow_symbols"] = d.SlowCount;
		o["fast_full_list"] = d.FastFull;
		o["slow_full_list"] = d.SlowFull;
		o["notes"] = new JArray(d.Notes);
		JArray pairs = new JArray();
		foreach (ScanPairCandidate p in d.Pairs)
		{
			pairs.Add(new JObject
			{
				["name"] = p.Name,
				["fast"] = p.Fast.Name,
				["slow"] = p.Slow.Name,
				["fast_in_session"] = p.Fast.Configured != null,
				["slow_in_session"] = p.Slow.Configured != null,
				["digits"] = p.Slow.Digits
			});
		}
		o["pairs"] = pairs;
		return o;
	}

	private JObject Cli_ScanStart(JObject req)
	{
		PriceRecorder running = priceRecorder;
		if (running != null && !running.Done)
		{
			return LocalControl.Error("a scan is already running (" + running.Folder + "): daas scan stop");
		}
		if (!Cli_ScanSessions(req, out FXSession fast, out FXSession slow, out JObject error))
		{
			return error;
		}
		ScanDiscovery d = scanDiscovery;
		if (d == null || !d.Done || d.Fast != fast.SessionName || d.Slow != slow.SessionName)
		{
			return LocalControl.Error("find the symbols first (scan-discover " + fast.SessionName + " " + slow.SessionName + ")");
		}
		if (d.Error != null)
		{
			return LocalControl.Error("symbol discovery failed: " + d.Error);
		}
		int minutes = (int?)req["minutes"] ?? 60;
		if (minutes < 1 || minutes > MaxScanMinutes)
		{
			return LocalControl.Error("minutes must be 1.." + MaxScanMinutes);
		}
		List<string> wanted = ((req["symbols"] as JArray) ?? new JArray()).Select(t => ((string)t ?? string.Empty).Trim()).Where(t => t.Length > 0).ToList();
		List<ScanPairCandidate> chosen = new List<ScanPairCandidate>();
		JArray notes = new JArray(d.Notes);
		if (wanted.Count == 0)
		{
			chosen.AddRange(d.Pairs);
		}
		else
		{
			foreach (string w in wanted)
			{
				string hit = SymbolAutoMap.Find(w, d.Pairs.Select(p => p.Slow.Name)) ?? SymbolAutoMap.Find(w, d.Pairs.Select(p => p.Fast.Name));
				ScanPairCandidate p = d.Pairs.FirstOrDefault(x => x.Slow.Name == hit || x.Fast.Name == hit);
				if (p == null)
				{
					notes.Add(w + ": not offered by both " + fast.SessionName + " and " + slow.SessionName);
				}
				else if (!chosen.Contains(p))
				{
					chosen.Add(p);
				}
			}
		}
		if (chosen.Count > MaxScanPairs)
		{
			notes.Add(chosen.Count + " symbols found; recording the first " + MaxScanPairs + " (name them to choose)");
			chosen = chosen.Take(MaxScanPairs).ToList();
		}
		if (chosen.Count == 0)
		{
			return LocalControl.Error("no symbol to record" + (notes.Count > 0 ? " (" + string.Join("; ", notes.Select(n => (string)n)) + ")" : string.Empty));
		}
		GInterface0 fq = fast.quoteSession;
		GInterface0 sq = slow.quoteSession;
		List<PriceRecorder.Pair> pairs = new List<PriceRecorder.Pair>();
		List<KeyValuePair<IScanSource, GClass47>> subs = new List<KeyValuePair<IScanSource, GClass47>>();
		foreach (ScanPairCandidate p in chosen)
		{
			string fName = ScanPrice(fq, p.Fast, subs, out string fWhy);
			string sName = fName == null ? null : ScanPrice(sq, p.Slow, subs, out fWhy);
			if (fName == null || sName == null)
			{
				notes.Add(p.Name + ": " + fWhy);
				continue;
			}
			pairs.Add(new PriceRecorder.Pair { Name = p.Slow.Name, Fast = fName, Slow = sName, Digits = p.Slow.Digits, FastTemp = p.Fast.Configured == null, SlowTemp = p.Slow.Configured == null });
		}
		if (pairs.Count == 0)
		{
			ScanUnsubscribe(subs);
			return LocalControl.Error("no symbol could be priced (" + string.Join("; ", notes.Select(n => (string)n)) + ")");
		}
		JObject extra = new JObject { ["notes"] = notes, ["strategies"] = ScanStrategiesOn(slow.SessionName) };
		PriceRecorder rec;
		try
		{
			rec = new PriceRecorder(AppDomain.CurrentDomain.BaseDirectory, fast.SessionName, fast.QuotesSession, slow.SessionName, slow.QuotesSession, pairs, TimeSpan.FromMinutes(minutes), extra, ScanFinished);
		}
		catch (Exception ex)
		{
			ScanUnsubscribe(subs);
			return LocalControl.Error("cannot start the scan: " + ex.Message);
		}
		lock (scanSubscriptions)
		{
			scanSubscriptions.AddRange(subs);
		}
		foreach (IScanSource src in new object[] { fq, sq }.OfType<IScanSource>().Distinct())
		{
			src.OnScanQuote += ScanQuote;
			scanHooked.Add(src);
		}
		priceRecorder = rec;
		JObject o = rec.ToJson();
		o["fast_status"] = Cli_ConnStatus(fq);
		o["slow_status"] = Cli_ConnStatus(sq);
		return Cli_Ok(o);
	}

	// The symbol name the recorder will see for one side: the session's own symbol, or a scan subscription.
	private static string ScanPrice(GInterface0 c, ScanSide side, List<KeyValuePair<IScanSource, GClass47>> subs, out string why)
	{
		why = null;
		if (side.Configured != null)
		{
			return side.Configured.Name;
		}
		if (!(c is IScanSource src) || side.Catalog == null)
		{
			why = side.Name + " cannot be priced for a scan on this connection";
			return null;
		}
		try
		{
			GClass47 g = src.ScanSubscribe(side.Catalog, out why);
			if (g == null)
			{
				why = side.Name + ": " + (why ?? "not priced");
				return null;
			}
			subs.Add(new KeyValuePair<IScanSource, GClass47>(src, g));
			return g.Name;
		}
		catch (Exception ex)
		{
			why = side.Name + ": " + ex.Message;
			return null;
		}
	}

	private void ScanQuote(object sender, GClass47 sym)
	{
		priceRecorder?.OnQuote(sender, sym);
	}

	private static void ScanUnsubscribe(IEnumerable<KeyValuePair<IScanSource, GClass47>> subs)
	{
		foreach (KeyValuePair<IScanSource, GClass47> s in subs)
		{
			try
			{
				s.Key.ScanUnsubscribe(s.Value);
			}
			catch
			{
			}
		}
	}

	// OneLeg strategies trading on the slow session, with each instrument's broker name and Digits: their logs
	// hold the real fill times and slippage (in points of the instrument's Digits) the report uses.
	private JArray ScanStrategiesOn(string slowSession)
	{
		JArray arr = new JArray();
		foreach (object o in list_1)
		{
			if (!(o is OneLegStrategy one) || !string.Equals(one.SlowSessionName, slowSession, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			JArray inst = new JArray();
			foreach (TInstrument i in (one.lstInstruments ?? new List<TInstrument>()).ToArray())
			{
				string broker;
				try
				{
					broker = one.GetNameForInstrument(i.Name);
				}
				catch
				{
					broker = i.Name;
				}
				inst.Add(new JObject { ["name"] = i.Name, ["broker"] = string.IsNullOrEmpty(broker) ? i.Name : broker, ["digits"] = i.Digits });
			}
			arr.Add(new JObject { ["label"] = one.label, ["fast"] = one.FastSessionName, ["instruments"] = inst });
		}
		return arr;
	}

	// Recorder thread: hand the clean-up to the UI thread (subscriptions are made there).
	private void ScanFinished(PriceRecorder rec)
	{
		try
		{
			BeginInvoke(new Action(() => ScanCleanup(rec)));
		}
		catch
		{
			ScanCleanup(rec);
		}
	}

	private void ScanCleanup(PriceRecorder rec)
	{
		lastScan = rec;
		if (priceRecorder == rec)
		{
			priceRecorder = null;
		}
		foreach (IScanSource src in scanHooked)
		{
			src.OnScanQuote -= ScanQuote;
		}
		scanHooked.Clear();
		List<KeyValuePair<IScanSource, GClass47>> subs;
		lock (scanSubscriptions)
		{
			subs = scanSubscriptions.ToList();
			scanSubscriptions.Clear();
		}
		ScanUnsubscribe(subs);
	}

	private JObject Cli_ScanStop()
	{
		PriceRecorder rec = priceRecorder;
		if (rec == null || rec.Done)
		{
			return LocalControl.Error("no scan is running");
		}
		rec.Stop("stopped from the command line");
		for (int i = 0; i < 50 && !rec.Done; i++)
		{
			Thread.Sleep(20);
		}
		return Cli_Ok(rec.ToJson());
	}

	private JObject Cli_ScanStatus()
	{
		PriceRecorder rec = priceRecorder ?? lastScan;
		return Cli_Ok(rec == null ? new JObject(new JProperty("running", false)) : rec.ToJson());
	}
}
