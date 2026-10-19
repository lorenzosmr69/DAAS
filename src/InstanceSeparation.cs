using System;
using System.IO;
using System.Reflection;
using System.Text;

// Two independent DAAS copies on one PC.
//
// A copy is named by a file "instance.txt" next to DAAS.exe (first non-empty line) or by the
// environment variable DAAS_INSTANCE (which wins when both are set). A named copy has its own
//   - registry branch   SOFTWARE\DAAS_<licence name>_<instance>   (MainForm.string_3)
//   - single-run mutex  DAAS_<licence name>_<instance>             (Class196)
//   - CLI pipe          \\.\pipe\DAAS.control.<instance>           (LocalControl)
//   - window title      "... [<instance>]"
// With no name nothing changes: same registry branch, mutex and pipe as before, so existing
// installs keep their settings. The name is reduced to ASCII letters, digits, '-' and '_' (max 32).
internal static class InstanceSeparation
{
	private const int MaxLength = 32;

	private static string name_0;

	/// <summary>The instance name, or "" for the default (unnamed) copy.</summary>
	internal static string Name
	{
		get
		{
			if (name_0 == null)
			{
				name_0 = Resolve();
			}
			return name_0;
		}
	}

	internal static bool IsNamed => Name.Length > 0;

	/// <summary>"" for the default copy, otherwise "_&lt;name&gt;", ready to append to the registry branch and mutex name. Lower-cased: registry keys ignore case but mutex names do not.</summary>
	internal static string Suffix()
	{
		return IsNamed ? "_" + Name.ToLowerInvariant() : string.Empty;
	}

	/// <summary>"" for the default copy, otherwise ".&lt;name&gt;" appended to the pipe name and its mutex (lower-cased, like Suffix).</summary>
	internal static string PipeSuffix()
	{
		return IsNamed ? "." + Name.ToLowerInvariant() : string.Empty;
	}

	/// <summary>"" for the default copy, otherwise " [&lt;name&gt;]" for window titles and messages.</summary>
	internal static string Label()
	{
		return IsNamed ? " [" + Name + "]" : string.Empty;
	}

	private static string Resolve()
	{
		string raw = null;
		try
		{
			raw = Environment.GetEnvironmentVariable("DAAS_INSTANCE");
			if (string.IsNullOrWhiteSpace(raw))
			{
				string dir = null;
				try
				{
					dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
				}
				catch
				{
				}
				if (string.IsNullOrEmpty(dir))
				{
					dir = AppDomain.CurrentDomain.BaseDirectory;
				}
				string file = Path.Combine(dir, "instance.txt");
				raw = File.Exists(file) ? FirstLine(File.ReadAllLines(file)) : null;
			}
		}
		catch
		{
			raw = null;
		}
		return Sanitize(raw);
	}

	private static string FirstLine(string[] lines)
	{
		foreach (string line in lines)
		{
			if (!string.IsNullOrWhiteSpace(line))
			{
				return line;
			}
		}
		return null;
	}

	internal static string Sanitize(string raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return string.Empty;
		}
		StringBuilder sb = new StringBuilder();
		foreach (char c in raw.Trim())
		{
			if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-' || c == '_')
			{
				sb.Append(c);
				if (sb.Length >= MaxLength)
				{
					break;
				}
			}
		}
		return sb.ToString();
	}
}
