using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Microsoft.Win32;

// News filter of the strategies: the list of news events (list_2, menu News > Configure news filter)
// and the window around each event (NewsOptions: SecondsPrior / SecondsAfter, seconds or ms).
//
// - At start DAAS now loads the saved options (NewsOptions) and the saved events (weekly_news.txt,
//   in the DAAS folder). Before, neither was loaded, so after every restart the filter had no
//   events and a 10 s window.
// - While a strategy uses the news filter, the Forex Factory calendar of the week is downloaded again
//   every 6 hours (30 minutes after a failed try) with the dialog's saved filters (impact, currencies,
//   ignored words). Events the user switched off or edited in the dialog keep that choice. The result
//   goes to the log of every strategy using the filter.
// - An event matches an instrument through NewsMatch (currency in the name, or the indices / metals /
//   oil of that currency), on the instrument name and on the broker symbol.
public sealed partial class MainForm
{
	private const double NewsRefreshHours = 6.0;

	private const double NewsRetryMinutes = 30.0;

	private System.Threading.Timer newsTimer;

	private DateTime newsLastOk = DateTime.MinValue;

	private DateTime newsLastAttempt = DateTime.MinValue;

	private int newsRefreshing;

	// The window holding the news list, for the strategies' news filter (set once in News_Init).
	internal static MainForm NewsInstance;

	private static string News_FilePath()
	{
		return Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty, "weekly_news.txt");
	}

	private void News_Init()
	{
		NewsInstance = this;
		try
		{
			using (RegistryKey key = Registry.CurrentUser.OpenSubKey(string_3 + "\\NewsOptions"))
			{
				if (key != null)
				{
					gclass88_0.method_2(string_3 + "\\NewsOptions");
				}
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("news options: " + ex.Message);
		}
		try
		{
			string path = News_FilePath();
			if (!File.Exists(path) && File.Exists("weekly_news.txt"))
			{
				// Written by an older version into the working directory.
				path = Path.GetFullPath("weekly_news.txt");
			}
			if (File.Exists(path))
			{
				List<GClass16> events = new List<GClass16>();
				foreach (string line in File.ReadAllLines(path))
				{
					GClass16 g = new GClass16();
					if (g.method_2(line))
					{
						events.Add(g);
					}
				}
				lock (list_2)
				{
					list_2.Clear();
					list_2.AddRange(events);
				}
				newsLastOk = File.GetLastWriteTime(path);
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("news file: " + ex.Message);
		}
		newsTimer = new System.Threading.Timer(News_Tick, null, TimeSpan.FromSeconds(30.0), TimeSpan.FromMinutes(5.0));
	}

	// The dialog saved a list (OK): that is the newest list.
	public void News_SavedByUser()
	{
		newsLastOk = DateTime.Now;
	}

	private GClass16[] News_Snapshot()
	{
		lock (list_2)
		{
			return list_2.ToArray();
		}
	}

	private void News_Window(GClass16 g, out DateTime start, out DateTime end)
	{
		TimeSpan before = (gclass88_0.UnitsPrior == 1) ? TimeSpan.FromMilliseconds(gclass88_0.SecondsPrior) : TimeSpan.FromSeconds(gclass88_0.SecondsPrior);
		TimeSpan after = (gclass88_0.UnitsAfter == 1) ? TimeSpan.FromMilliseconds(gclass88_0.SecondsAfter) : TimeSpan.FromSeconds(gclass88_0.SecondsAfter);
		start = g.dateTime_0 - before;
		end = g.dateTime_0 + after;
	}

	private static bool News_Affects(GClass16 g, string[] names)
	{
		foreach (string n in names)
		{
			if (!string.IsNullOrEmpty(n) && NewsMatch.Affects(n, g.string_1))
			{
				return true;
			}
		}
		return false;
	}

	private NewsHit News_Hit(GClass16 g)
	{
		News_Window(g, out DateTime start, out DateTime end);
		return new NewsHit { Title = g.string_0 ?? string.Empty, Currency = g.string_1 ?? string.Empty, Time = g.dateTime_0, WindowStart = start, WindowEnd = end };
	}

	// The event whose window (SecondsPrior before to SecondsAfter after) contains now and that
	// affects one of the names, else null.
	public NewsHit NewsEventNow(string[] names)
	{
		DateTime now = DateTime.Now;
		foreach (GClass16 g in News_Snapshot())
		{
			if (g == null || !g.bool_0)
			{
				continue;
			}
			News_Window(g, out DateTime start, out DateTime end);
			if (now >= start && now <= end && News_Affects(g, names))
			{
				return News_Hit(g);
			}
		}
		return null;
	}

	// The next event (window not over yet) that affects one of the names, else null.
	public NewsHit NewsEventNext(string[] names)
	{
		DateTime now = DateTime.Now;
		GClass16 best = null;
		foreach (GClass16 g in News_Snapshot())
		{
			if (g == null || !g.bool_0)
			{
				continue;
			}
			News_Window(g, out DateTime _, out DateTime end);
			if (end >= now && News_Affects(g, names) && (best == null || g.dateTime_0 < best.dateTime_0))
			{
				best = g;
			}
		}
		return (best != null) ? News_Hit(best) : null;
	}

	// Switched-on events whose window is not over yet.
	public int NewsEventCount()
	{
		DateTime now = DateTime.Now;
		int n = 0;
		foreach (GClass16 g in News_Snapshot())
		{
			if (g != null && g.bool_0)
			{
				News_Window(g, out DateTime _, out DateTime end);
				if (end >= now)
				{
					n++;
				}
			}
		}
		return n;
	}

	// Strategies (any type) with the news filter switched on.
	private List<object> News_Users()
	{
		List<object> users = new List<object>();
		try
		{
			foreach (object item in list_1.ToArray())
			{
				object s = GClass10.smethod_0(item);
				PropertyInfo p = s?.GetType().GetProperty("UseNewsFilter", BindingFlags.Instance | BindingFlags.Public);
				if (p != null && p.PropertyType == typeof(bool) && (bool)p.GetValue(s))
				{
					users.Add(s);
				}
			}
		}
		catch
		{
		}
		return users;
	}

	private static void News_Log(List<object> users, string text)
	{
		foreach (object s in users)
		{
			try
			{
				s.GetType().GetMethod("WriteLog", new Type[] { typeof(string) })?.Invoke(s, new object[] { text });
			}
			catch
			{
			}
		}
	}

	private void News_Tick(object state)
	{
		if (System.Threading.Interlocked.Exchange(ref newsRefreshing, 1) == 1)
		{
			return;
		}
		try
		{
			DateTime now = DateTime.Now;
			if ((now - newsLastOk).TotalHours < NewsRefreshHours || (now - newsLastAttempt).TotalMinutes < NewsRetryMinutes)
			{
				return;
			}
			List<object> users = News_Users();
			if (users.Count == 0)
			{
				return;
			}
			newsLastAttempt = now;
			News_Refresh(users);
		}
		catch (Exception ex)
		{
			Trace.WriteLine("news refresh: " + ex);
		}
		finally
		{
			System.Threading.Interlocked.Exchange(ref newsRefreshing, 0);
		}
	}

	private void News_Refresh(List<object> users)
	{
		GClass6 calendar = new GClass6();
		if (!calendar.Download(out string xml, out string error) || !calendar.Parse(xml, out error))
		{
			News_Log(users, "News calendar: download did not work (" + error + "); the saved list stays, next try in " + NewsRetryMinutes.ToString("0") + " min.");
			return;
		}
		List<GClass16> events = News_ApplyOptions(calendar, out int filtered);
		Dictionary<string, GClass16> previous = new Dictionary<string, GClass16>();
		foreach (GClass16 g in News_Snapshot())
		{
			if (g != null)
			{
				previous[News_Key(g)] = g;
			}
		}
		foreach (GClass16 g in events)
		{
			if (previous.TryGetValue(News_Key(g), out GClass16 old))
			{
				// The user's choices in the dialog: switched off, or another currency.
				g.bool_0 = old.bool_0;
				g.string_1 = old.string_1;
			}
		}
		lock (list_2)
		{
			list_2.Clear();
			list_2.AddRange(events);
		}
		try
		{
			StringBuilder sb = new StringBuilder();
			foreach (GClass16 g in events)
			{
				sb.Append(g.method_1()).Append("\r\n");
			}
			File.WriteAllText(News_FilePath(), sb.ToString());
		}
		catch (Exception ex)
		{
			Trace.WriteLine("news file write: " + ex.Message);
		}
		newsLastOk = DateTime.Now;
		int coming = NewsEventCount();
		News_Log(users, "News calendar updated: " + events.Count + " events this week kept by the news filter settings (" + filtered + " filtered out, " + calendar.Skipped + " without a time skipped), " + coming + " still to come.");
	}

	private static string News_Key(GClass16 g)
	{
		return (g.string_0 ?? string.Empty) + "|" + g.dateTime_0.ToString("yyyyMMddHHmm");
	}

	// The dialog's saved filters (GForm35 "Load"): impact, currencies, ignored words. "Show only the
	// current day" is a display option of the dialog and is not applied here (the whole week loads).
	private List<GClass16> News_ApplyOptions(GClass6 calendar, out int filtered)
	{
		filtered = 0;
		List<GClass16> kept = new List<GClass16>();
		string[] currencies = (gclass88_0.SymbolsFilter ?? string.Empty).Split(',').Select(c => c.Trim().ToUpperInvariant()).Where(c => c.Length > 0).ToArray();
		string[] ignore = (gclass88_0.IgnoreFilter ?? string.Empty).Split(',').Select(c => c.Trim().ToUpperInvariant()).Where(c => c.Length > 0).ToArray();
		foreach (GClass16 g in calendar)
		{
			string impact = g.impact_0.ToString().ToUpperInvariant();
			bool skip = (!gclass88_0.IncludeHigh && impact.Contains("HIGH")) || (!gclass88_0.IncludeMedium && impact.Contains("MEDIUM")) || (!gclass88_0.IncludeLow && impact.Contains("LOW"));
			if (!skip && gclass88_0.SymbolsFilterEnabled && currencies.Length > 0 && !currencies.Contains((g.string_1 ?? string.Empty).Trim().ToUpperInvariant()))
			{
				skip = true;
			}
			if (!skip && gclass88_0.IgnoreFilterEnabled)
			{
				string title = (g.string_0 ?? string.Empty).ToUpperInvariant();
				skip = ignore.Any(w => title.Contains(w) || impact.Contains(w));
			}
			if (skip)
			{
				filtered++;
				continue;
			}
			g.bool_0 = true;
			kept.Add(g);
		}
		return kept;
	}
}
