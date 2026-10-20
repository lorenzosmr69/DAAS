using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Newtonsoft.Json.Linq;

// Records the bid/ask of a fast and a slow session for chosen symbols, so `daas scan report` can replay
// OneLeg's gap formula with the broker's fill delay and tell which symbols are arbitrable.
// Folder Scans\<yyyyMMdd_HHmmss>_<fast>_vs_<slow>\: scan.json (sessions, pairs, digits, times) and one
// <name>.csv per pair with rows "ms;F|S;bid;ask" (ms = local epoch milliseconds, 0.1 ms resolution,
// taken when the quote reached DAAS). Quote threads only enqueue; one background thread writes.
internal sealed class PriceRecorder
{
	internal sealed class Pair
	{
		public string Name;
		public string Fast;
		public string Slow;
		// Slow broker digits; -1 when unknown (the report infers the point from the prices).
		public int Digits;
		// Priced for the scan only (not in the session's symbols).
		public bool FastTemp;
		public bool SlowTemp;
		public long FastRows;
		public long SlowRows;
		public StreamWriter Writer;
	}

	private struct Row
	{
		public Pair P;
		public bool Fast;
		public double Ms;
		public double Bid;
		public double Ask;
	}

	public readonly string FastSession;
	public readonly string SlowSession;
	public readonly string Folder;
	public readonly DateTime Started;
	public readonly DateTime Ends;
	public readonly List<Pair> Pairs;

	private readonly object fastSource;
	private readonly object slowSource;
	private readonly Dictionary<string, Pair> byFast;
	private readonly Dictionary<string, Pair> bySlow;
	private readonly ConcurrentQueue<Row> queue = new ConcurrentQueue<Row>();
	private readonly AutoResetEvent wake = new AutoResetEvent(false);
	private readonly Stopwatch clock = Stopwatch.StartNew();
	private readonly double epochMs;
	private readonly Action<PriceRecorder> finished;
	private readonly JObject extra;
	private volatile bool stopRequested;
	private volatile bool done;
	private DateTime stopped = DateTime.MinValue;
	private string stopReason = string.Empty;

	public bool Done => done;

	public PriceRecorder(string baseDir, string fastSession, object fastSource, string slowSession, object slowSource, List<Pair> pairs, TimeSpan duration, JObject extra, Action<PriceRecorder> finished)
	{
		FastSession = fastSession;
		SlowSession = slowSession;
		this.fastSource = fastSource;
		this.slowSource = slowSource;
		Pairs = pairs;
		this.finished = finished;
		this.extra = extra ?? new JObject();
		Started = DateTime.Now;
		Ends = Started + duration;
		epochMs = (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
		byFast = pairs.ToDictionary(p => p.Fast, StringComparer.Ordinal);
		bySlow = pairs.ToDictionary(p => p.Slow, StringComparer.Ordinal);
		Folder = Path.Combine(baseDir, "Scans", Started.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + "_" + Safe(fastSession) + "_vs_" + Safe(slowSession));
		Directory.CreateDirectory(Folder);
		foreach (Pair p in pairs)
		{
			p.Writer = new StreamWriter(Path.Combine(Folder, Safe(p.Name) + ".csv"), false, new UTF8Encoding(false), 1 << 16);
			p.Writer.WriteLine("ms;side;bid;ask");
		}
		WriteMeta();
		new Thread(WriteLoop) { IsBackground = true, Name = "Price recorder" }.Start();
	}

	private static string Safe(string s)
	{
		StringBuilder b = new StringBuilder();
		foreach (char c in s ?? string.Empty)
		{
			b.Append(char.IsLetterOrDigit(c) || c == '-' || c == '_' || c == '.' ? c : '_');
		}
		return b.Length == 0 ? "_" : b.ToString();
	}

	// Called on the connector's quote thread for every quote of every session: keep it cheap.
	public void OnQuote(object source, GClass47 sym)
	{
		if (done)
		{
			return;
		}
		Pair p;
		bool fast;
		if (source == fastSource && byFast.TryGetValue(sym.Name, out p))
		{
			fast = true;
		}
		else if (source == slowSource && bySlow.TryGetValue(sym.Name, out p))
		{
			fast = false;
		}
		else
		{
			return;
		}
		double bid = sym.double_4;
		double ask = sym.double_5;
		if (bid <= 0.0 || ask <= 0.0)
		{
			return;
		}
		queue.Enqueue(new Row { P = p, Fast = fast, Ms = epochMs + clock.Elapsed.TotalMilliseconds, Bid = bid, Ask = ask });
	}

	public void Stop(string reason)
	{
		stopReason = reason;
		stopRequested = true;
		wake.Set();
	}

	private void WriteLoop()
	{
		long lastFlush = clock.ElapsedMilliseconds;
		try
		{
			while (true)
			{
				wake.WaitOne(200);
				Drain();
				if (clock.ElapsedMilliseconds - lastFlush >= 1000)
				{
					lastFlush = clock.ElapsedMilliseconds;
					foreach (Pair p in Pairs)
					{
						p.Writer.Flush();
					}
				}
				if (stopRequested || DateTime.Now >= Ends)
				{
					break;
				}
			}
		}
		catch (Exception ex)
		{
			stopReason = "write error: " + ex.Message;
		}
		done = true;
		try
		{
			Drain();
		}
		catch
		{
		}
		foreach (Pair p in Pairs)
		{
			try
			{
				p.Writer.Dispose();
			}
			catch
			{
			}
		}
		stopped = DateTime.Now;
		if (stopReason.Length == 0)
		{
			stopReason = "time is up";
		}
		try
		{
			WriteMeta();
		}
		catch
		{
		}
		try
		{
			finished?.Invoke(this);
		}
		catch
		{
		}
	}

	private void Drain()
	{
		while (queue.TryDequeue(out Row r))
		{
			// Full precision: a feed may quote more decimals than the broker's digits.
			r.P.Writer.Write(r.Ms.ToString("F1", CultureInfo.InvariantCulture));
			r.P.Writer.Write(r.Fast ? ";F;" : ";S;");
			r.P.Writer.Write(r.Bid.ToString("0.##########", CultureInfo.InvariantCulture));
			r.P.Writer.Write(';');
			r.P.Writer.WriteLine(r.Ask.ToString("0.##########", CultureInfo.InvariantCulture));
			if (r.Fast)
			{
				r.P.FastRows++;
			}
			else
			{
				r.P.SlowRows++;
			}
		}
	}

	private void WriteMeta()
	{
		File.WriteAllText(Path.Combine(Folder, "scan.json"), ToJson().ToString());
	}

	public JObject ToJson()
	{
		JObject o = new JObject();
		o["folder"] = Folder;
		o["fast"] = FastSession;
		o["slow"] = SlowSession;
		o["started"] = Started.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
		o["ends"] = Ends.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
		o["running"] = !done;
		o["stopped"] = stopped == DateTime.MinValue ? null : stopped.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
		o["stop_reason"] = stopReason.Length == 0 ? null : stopReason;
		JArray pairs = new JArray();
		foreach (Pair p in Pairs)
		{
			JObject x = new JObject();
			x["name"] = p.Name;
			x["fast"] = p.Fast;
			x["slow"] = p.Slow;
			x["digits"] = p.Digits;
			x["fast_temporary"] = p.FastTemp;
			x["slow_temporary"] = p.SlowTemp;
			x["file"] = Safe(p.Name) + ".csv";
			x["fast_quotes"] = Interlocked.Read(ref p.FastRows);
			x["slow_quotes"] = Interlocked.Read(ref p.SlowRows);
			pairs.Add(x);
		}
		o["pairs"] = pairs;
		foreach (JProperty kv in extra.Properties())
		{
			o[kv.Name] = kv.Value.DeepClone();
		}
		return o;
	}
}
