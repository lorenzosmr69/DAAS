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

	public bool method_0()
	{
		WebClient webClient = new WebClient();
		string text = string.Empty;
		XDocument xDocument = null;
		ServicePointManager.Expect100Continue = false;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		bool flag = false;
		try
		{
			text = webClient.DownloadString(new Uri(string_0));
			flag = true;
		}
		catch (Exception)
		{
		}
		if (!flag)
		{
			MessageBox.Show(Class439.smethod_0(-435282477));
			return false;
		}
		try
		{
			xDocument = XDocument.Parse(text, LoadOptions.None);
		}
		catch (Exception ex2)
		{
			MessageBox.Show(Class439.smethod_0(-435282506) + ex2.Message);
			return false;
		}
		Clear();
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		foreach (XElement item in xDocument.Root.Elements(Class439.smethod_0(-435374427)))
		{
			try
			{
				GClass16 gClass = new GClass16();
				gClass.string_0 = item.Element(Class439.smethod_0(-435282575)).Value;
				gClass.string_1 = item.Element(Class439.smethod_0(-435282611)).Value;
				gClass.impact_0 = (Impact)Enum.Parse(typeof(Impact), item.Element(Class439.smethod_0(-435282593)).Value);
				Match match = Regex.Match(item.Element(Class439.smethod_0(-435282648)).Value.Replace(Class439.smethod_0(-435282629), string.Empty), Class439.smethod_0(-435282634));
				if (match.Value != string.Empty)
				{
					gClass.double_0 = double.Parse(match.Value);
				}
				match = Regex.Match(item.Element(Class439.smethod_0(-435282670)).Value.Replace(Class439.smethod_0(-435282629), string.Empty), Class439.smethod_0(-435282634));
				if (match.Value != string.Empty)
				{
					gClass.double_1 = double.Parse(match.Value);
				}
				gClass.dateTime_0 = DateTime.ParseExact(item.Element(Class439.smethod_0(-435282707)).Value.Trim(), Class439.smethod_0(-435282696), invariantCulture).Add(DateTime.ParseExact(item.Element(Class439.smethod_0(-435389861)).Value.Trim(), Class439.smethod_0(-435282743), invariantCulture).TimeOfDay).AddSeconds((DateTime.Now - DateTime.UtcNow).TotalSeconds);
				Add(gClass);
			}
			catch (Exception ex3)
			{
				MessageBox.Show(Class439.smethod_0(-435282726) + item.Element(Class439.smethod_0(-435282575)).Value + Class439.smethod_0(-435282811) + ex3.Message);
				return false;
			}
		}
		return true;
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
