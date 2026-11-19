using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Linq;
using FXNews;

public sealed class GClass6 : List<GClass16>, IDisposable
{
	[Serializable]
	private sealed class Class133
	{
		public static readonly Class133 class133_0 = new Class133();

		public static Func<GClass85, bool> func_0;

		public static Func<GClass85, bool> func_1;

		public static Func<GClass85, bool> func_2;

		public static Func<GClass85, bool> func_3;

		public static Func<GClass85, bool> func_4;

		public static Func<GClass85, bool> func_5;

		public static Func<GClass85, bool> func_6;

		public static Func<GClass85, bool> func_7;

		internal bool method_0(GClass85 gclass85_0)
		{
			if (gclass85_0.string_0 == Class439.smethod_0(-435283069))
			{
				return gclass85_0.string_2 == Class439.smethod_0(-435284315);
			}
			return false;
		}

		internal bool method_1(GClass85 gclass85_0)
		{
			if (gclass85_0.string_0 == Class439.smethod_0(-435283078))
			{
				return gclass85_0.string_2 == Class439.smethod_0(-435283084);
			}
			return false;
		}

		internal bool method_2(GClass85 gclass85_0)
		{
			if (gclass85_0.string_0 == Class439.smethod_0(-435283134))
			{
				return gclass85_0.string_2 == Class439.smethod_0(-435283084);
			}
			return false;
		}

		internal bool method_3(GClass85 gclass85_0)
		{
			if (gclass85_0.string_0 == Class439.smethod_0(-435283146))
			{
				return gclass85_0.string_2 == Class439.smethod_0(-435283084);
			}
			return false;
		}

		internal bool method_4(GClass85 gclass85_0)
		{
			if (gclass85_0.string_0 == Class439.smethod_0(-435283175))
			{
				return gclass85_0.string_2 == Class439.smethod_0(-435283084);
			}
			return false;
		}

		internal bool method_5(GClass85 gclass85_0)
		{
			if (gclass85_0.string_0 == Class439.smethod_0(-435283239))
			{
				return gclass85_0.string_2 == Class439.smethod_0(-435283084);
			}
			return false;
		}

		internal bool method_6(GClass85 gclass85_0)
		{
			if (gclass85_0.string_0 == Class439.smethod_0(-435283278))
			{
				return gclass85_0.string_2 == Class439.smethod_0(-435283084);
			}
			return false;
		}

		internal bool method_7(GClass85 gclass85_0)
		{
			if (gclass85_0.string_0 == Class439.smethod_0(-435283302))
			{
				return gclass85_0.string_2 == Class439.smethod_0(-435283346);
			}
			return false;
		}
	}

	public string string_0 = Class439.smethod_0(-435283333);

	public string string_1 = Class439.smethod_0(-435283420);

	private bool bool_0;

	public static string smethod_0(string string_2)
	{
		return string_2.Replace(Class439.smethod_0(-435282485), string.Empty).Replace(Class439.smethod_0(-435282470), string.Empty).Trim();
	}

	// Events skipped by the last Parse: no time of day (All Day, Tentative, ...) or unreadable.
	public int Skipped;

	// News dialog: download and parse, problems shown in a message box.
	public bool method_0()
	{
		if (!Download(out string text, out string error))
		{
			MessageBox.Show(Class439.smethod_0(-435282477) + "\n" + error);
			return false;
		}
		if (!Parse(text, out error))
		{
			MessageBox.Show(Class439.smethod_0(-435282506) + error);
			return false;
		}
		return true;
	}

	// The calendar XML (no message boxes: also used by the automatic refresh).
	public bool Download(out string xml, out string error)
	{
		xml = string.Empty;
		error = string.Empty;
		try
		{
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			HttpWebRequest request = (HttpWebRequest)WebRequest.Create(new Uri(string_0));
			request.Timeout = 20000;
			request.ReadWriteTimeout = 20000;
			request.UserAgent = "DAAS";
			using (WebResponse response = request.GetResponse())
			using (System.IO.StreamReader reader = new System.IO.StreamReader(response.GetResponseStream()))
			{
				xml = reader.ReadToEnd();
			}
			return true;
		}
		catch (Exception ex)
		{
			error = ex.Message;
			return false;
		}
	}

	// Replaces the list with the calendar's events. The calendar's times are UTC; they are converted
	// to the PC clock with the offset of the event's own date (correct across a DST change). An event
	// without a time of day (All Day, Tentative, a date range) cannot have a news window and is
	// skipped, as is one that cannot be read; the other events still load (one such event used to
	// abort the whole load). An impact the list does not know (e.g. Non-Economic) becomes None.
	public bool Parse(string xml, out string error)
	{
		error = string.Empty;
		Skipped = 0;
		XDocument xDocument;
		try
		{
			xDocument = XDocument.Parse(xml, LoadOptions.None);
		}
		catch (Exception ex)
		{
			error = ex.Message;
			return false;
		}
		if (xDocument.Root == null)
		{
			error = "empty document";
			return false;
		}
		Clear();
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		foreach (XElement item in xDocument.Root.Elements("event"))
		{
			try
			{
				GClass16 gClass = new GClass16();
				gClass.string_0 = smethod_0(item.Element("title")?.Value ?? string.Empty);
				gClass.string_1 = smethod_0(item.Element("country")?.Value ?? string.Empty);
				gClass.impact_0 = Enum.TryParse(smethod_0(item.Element("impact")?.Value ?? string.Empty), ignoreCase: true, out Impact impact) ? impact : Impact.None;
				gClass.double_0 = smethod_2(item.Element("forecast")?.Value);
				gClass.double_1 = smethod_2(item.Element("previous")?.Value);
				string date = smethod_0(item.Element("date")?.Value ?? string.Empty);
				string time = smethod_0(item.Element("time")?.Value ?? string.Empty);
				if (!DateTime.TryParseExact(date, "MM-dd-yyyy", invariantCulture, DateTimeStyles.None, out DateTime day) || !DateTime.TryParseExact(time, "h:mmtt", invariantCulture, DateTimeStyles.None, out DateTime clock))
				{
					Skipped++;
					continue;
				}
				DateTime utc = DateTime.SpecifyKind(day.Date.Add(clock.TimeOfDay), DateTimeKind.Utc);
				gClass.dateTime_0 = DateTime.SpecifyKind(TimeZoneInfo.ConvertTimeFromUtc(utc, TimeZoneInfo.Local), DateTimeKind.Unspecified);
				Add(gClass);
			}
			catch (Exception)
			{
				Skipped++;
			}
		}
		return true;
	}

	// Leading number of a forecast / previous value ("0.3%", "&lt;1.0", "65K"), 0 when none.
	private static double smethod_2(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return 0.0;
		}
		Match match = Regex.Match(smethod_0(value).Replace("&lt;", string.Empty).Replace("<", string.Empty), "^[-+]?[0-9]*\\.?[0-9]+");
		if (match.Value != string.Empty && double.TryParse(match.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
		{
			return result;
		}
		return 0.0;
	}

	public static GClass85 smethod_1(string string_2, string string_3, IndicatorSource indicatorSource_0, GClass38 gclass38_0)
	{
		if (indicatorSource_0 == IndicatorSource.Haawks)
		{
			if (string_3 == Class439.smethod_0(-435282795) && string_2 == Class439.smethod_0(-435390426))
			{
				return gclass38_0.FirstOrDefault(Class133.class133_0.method_0);
			}
			if (string_3 == Class439.smethod_0(-435282831) && string_2 == Class439.smethod_0(-435390424))
			{
				return gclass38_0.FirstOrDefault(Class133.class133_0.method_1);
			}
			if (string_3 == Class439.smethod_0(-435282877) && string_2 == Class439.smethod_0(-435390424))
			{
				return gclass38_0.FirstOrDefault(Class133.class133_0.method_2);
			}
			if (string_3 == Class439.smethod_0(-435282858) && string_2 == Class439.smethod_0(-435390424))
			{
				return gclass38_0.FirstOrDefault(Class133.class133_0.method_3);
			}
			if (string_3 == Class439.smethod_0(-435282887) && string_2 == Class439.smethod_0(-435390424))
			{
				return gclass38_0.FirstOrDefault(Class133.class133_0.method_4);
			}
			if (string_3 == Class439.smethod_0(-435282939) && string_2 == Class439.smethod_0(-435390424))
			{
				return gclass38_0.FirstOrDefault(Class133.class133_0.method_5);
			}
			if (string_3 == Class439.smethod_0(-435281950) && string_2 == Class439.smethod_0(-435390424))
			{
				return gclass38_0.FirstOrDefault(Class133.class133_0.method_6);
			}
			if (string_3 == Class439.smethod_0(-435283302) && string_2 == Class439.smethod_0(-435284409))
			{
				return gclass38_0.FirstOrDefault(Class133.class133_0.method_7);
			}
		}
		return null;
	}

	protected void vmethod_0(bool bool_1)
	{
		if (!bool_0)
		{
			bool_0 = true;
		}
	}

	public void Dispose()
	{
		vmethod_0(bool_1: true);
	}
}
