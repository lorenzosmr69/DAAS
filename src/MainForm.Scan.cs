using System;
using System.Collections.Generic;
using System.Linq;
using FXCommonObjects;
using Newtonsoft.Json.Linq;

// `daas scan`: records a fast and a slow session's prices (PriceRecorder) so the CLI can measure which
// symbols are arbitrable. One scan at a time; it only reads quotes, never trades, and needs no strategy.
public sealed partial class MainForm
{
	private volatile PriceRecorder priceRecorder;

	// The last finished scan, for `daas scan status` after it ended.
	private PriceRecorder lastScan;

	private const int MaxScanMinutes = 24 * 60;

	private JObject Cli_ScanStart(JObject req)
	{
		PriceRecorder running = priceRecorder;
		if (running != null && !running.Done)
		{
			return LocalControl.Error("a scan is already running (" + running.Folder + "): daas scan stop");
		}
		FXSession fast = Cli_FindSession((string)req["fast"], out string error);
		if (fast == null)
		{
			return LocalControl.Error(error);
		}
		FXSession slow = Cli_FindSession((string)req["slow"], out error);
		if (slow == null)
		{
			return LocalControl.Error(error);
		}
		if (fast == slow || fast.QuotesSession == slow.QuotesSession)
		{
			return LocalControl.Error("fast and slow must be two different price sessions");
		}
		GInterface0 fq = fast.quoteSession;
		GInterface0 sq = slow.quoteSession;
		if (fq == null || sq == null)
		{
			return LocalControl.Error("session '" + (fq == null ? fast : slow).SessionName + "' has no price connection");
		}
		int minutes = (int?)req["minutes"] ?? 60;
		if (minutes < 1 || minutes > MaxScanMinutes)
		{
			return LocalControl.Error("minutes must be 1.." + MaxScanMinutes);
		}
		List<GClass47> fastSyms = fq.SymbolsList.ToArray().Where(s => s != null && !string.IsNullOrEmpty(s.Name)).ToList();
		List<GClass47> slowSyms = sq.SymbolsList.ToArray().Where(s => s != null && !string.IsNullOrEmpty(s.Name)).ToList();
		List<string> wanted = ((req["symbols"] as JArray) ?? new JArray()).Select(t => ((string)t ?? string.Empty).Trim()).Where(t => t.Length > 0).ToList();
		// No list: every slow-session symbol the fast session also has.
		bool all = wanted.Count == 0;
		if (all)
		{
			wanted = slowSyms.Select(s => s.Name).ToList();
		}
		List<PriceRecorder.Pair> pairs = new List<PriceRecorder.Pair>();
		JArray missing = new JArray();
		foreach (string name in wanted)
		{
			string f = SymbolAutoMap.Find(name, fastSyms.Select(s => s.Name));
			string s2 = SymbolAutoMap.Find(name, slowSyms.Select(s => s.Name));
			if (f == null || s2 == null)
			{
				if (!all)
				{
					missing.Add(name + ": " + (f == null ? "not in " + fast.SessionName : "not in " + slow.SessionName));
				}
				continue;
			}
			if (pairs.Any(p => p.Fast == f || p.Slow == s2))
			{
				continue;
			}
			GClass47 slowSym = slowSyms.First(s => s.Name == s2);
			pairs.Add(new PriceRecorder.Pair { Name = s2, Fast = f, Slow = s2, Digits = slowSym.NumDigits });
		}
		if (pairs.Count == 0)
		{
			return LocalControl.Error("no symbol is in both sessions" + (missing.Count > 0 ? " (" + string.Join("; ", missing.Select(m => (string)m)) + ")" : string.Empty));
		}
		PriceRecorder rec;
		try
		{
			rec = new PriceRecorder(AppDomain.CurrentDomain.BaseDirectory, fast.SessionName, fast.QuotesSession, slow.SessionName, slow.QuotesSession, pairs, TimeSpan.FromMinutes(minutes), ScanFinished);
		}
		catch (Exception ex)
		{
			return LocalControl.Error("cannot start the scan: " + ex.Message);
		}
		priceRecorder = rec;
		JObject o = rec.ToJson();
		o["not_found"] = missing;
		o["fast_status"] = Cli_ConnStatus(fq);
		o["slow_status"] = Cli_ConnStatus(sq);
		return Cli_Ok(o);
	}

	private void ScanFinished(PriceRecorder rec)
	{
		lastScan = rec;
		if (priceRecorder == rec)
		{
			priceRecorder = null;
		}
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
			System.Threading.Thread.Sleep(20);
		}
		return Cli_Ok(rec.ToJson());
	}

	private JObject Cli_ScanStatus()
	{
		PriceRecorder rec = priceRecorder ?? lastScan;
		return Cli_Ok(rec == null ? new JObject(new JProperty("running", false)) : rec.ToJson());
	}
}
