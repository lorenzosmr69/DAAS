using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;

// Self-update from GitHub releases (repo UpdateRepo, asset UpdateAsset = a zip with DAAS.exe at its
// root; its sha256 is a "sha256: <hex>" line in the release notes, written by release.ps1).
//
// Flow: a timer checks the latest release (first after 1 minute, then every 4 hours) and the menu
// item / Telegram offer the update. Applying it never kills DAAS: the package is downloaded and
// verified, a helper script (UpdateScript, written to Updates\apply.ps1) is started, DAAS closes
// through its normal exit path (saves everything) and the script swaps the files and starts DAAS
// again. Strategies stay stopped afterwards; sessions need reconnecting. The update is refused while
// any strategy is running or has open orders.
//
// State is only touched on the UI thread; the network work runs on background threads and comes
// back through BeginInvoke (Update_OnChecked / Update_ApplyFinish).
public sealed partial class MainForm
{
	private const string UpdateRepo = "faustodimarco/DAAS-releases";

	private const string UpdateAsset = "DAAS-update.zip";

	// The displayed version: AssemblyInformationalVersion (AssemblyVersion stays 1.71.0.0 for the
	// persisted state, see Properties\AssemblyInfo.cs).
	internal static string AppVersion { get; } = Update_ReadAppVersion();

	private sealed class UpdateInfo
	{
		// Release tag without the leading "v".
		public string Version;

		// Release notes without the sha256 line.
		public string Notes;

		public string DownloadUrl;

		public string Sha256;

		public string HtmlUrl;
	}

	// Info is null when there is no (usable) release yet; Error is set when the check failed.
	private sealed class UpdateCheckResult
	{
		public UpdateInfo Info;

		public string Error;
	}

	private UpdateInfo updateLatest;

	private string updateNotifiedVersion;

	private bool updateBusy;

	private DateTime? updateLastCheck;

	private string updateLastError;

	private ToolStripMenuItem updateMenu;

	private Font updateMenuFont;

	private Font updateMenuBold;

	private System.Threading.Timer updateTimer;

	private static string Update_ReadAppVersion()
	{
		try
		{
			string v = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
			if (!string.IsNullOrWhiteSpace(v))
			{
				int plus = v.IndexOf('+');
				return (plus > 0 ? v.Substring(0, plus) : v).Trim();
			}
		}
		catch
		{
		}
		return "1.0";
	}

	// "v1.2" / "1.2" / "1.2.3" -> Version (missing parts are 0, so 1.1 equals 1.1.0).
	private static bool Update_ParseVersion(string text, out Version version)
	{
		text = (text ?? string.Empty).Trim().TrimStart('v', 'V');
		if (text.IndexOf('.') < 0)
		{
			text += ".0";
		}
		if (!Version.TryParse(text, out Version v))
		{
			version = null;
			return false;
		}
		version = new Version(v.Major, v.Minor, Math.Max(v.Build, 0), Math.Max(v.Revision, 0));
		return true;
	}

	// True only when candidate is strictly greater than current.
	internal static bool Update_IsNewer(string candidate, string current)
	{
		return Update_ParseVersion(candidate, out Version a) && Update_ParseVersion(current, out Version b) && a > b;
	}

	private static bool Update_SameVersion(string a, string b)
	{
		return Update_ParseVersion(a, out Version x) && Update_ParseVersion(b, out Version y) ? x == y : string.Equals((a ?? string.Empty).Trim().TrimStart('v', 'V'), (b ?? string.Empty).Trim().TrimStart('v', 'V'), StringComparison.OrdinalIgnoreCase);
	}

	private bool Update_Available => updateLatest != null && Update_IsNewer(updateLatest.Version, AppVersion);

	private static string Update_Truncate(string text, int max)
	{
		text = (text ?? string.Empty).Trim();
		return (text.Length <= max) ? text : text.Substring(0, max).TrimEnd() + "...";
	}

	// Called from the constructor after SessionsMenu_Init().
	private void Update_Init()
	{
		updateMenuFont = menuStrip_0.Font;
		updateMenuBold = new Font(updateMenuFont, FontStyle.Bold);
		updateMenu = new ToolStripMenuItem("Check for updates", null, delegate
		{
			Update_MenuClick();
		});
		menuStrip_0.Items.Add(updateMenu);
		updateTimer = new System.Threading.Timer(delegate
		{
			Update_CheckInBackground(null);
		}, null, TimeSpan.FromSeconds(60.0), TimeSpan.FromHours(4.0));
		Update_ReportPending();
	}

	// "Check for updates", or the bold green "Update to vX" once a newer release is known.
	private void Update_RefreshMenu()
	{
		if (updateMenu == null)
		{
			return;
		}
		if (Update_Available)
		{
			updateMenu.Text = "⬆ Update to v" + updateLatest.Version;
			updateMenu.Font = updateMenuBold;
			updateMenu.ForeColor = Color.DarkGreen;
		}
		else
		{
			updateMenu.Text = "Check for updates";
			updateMenu.Font = updateMenuFont;
			updateMenu.ForeColor = Color.Empty;
		}
	}

	private void Update_MenuClick()
	{
		if (Update_Available)
		{
			Update_Prompt();
			return;
		}
		updateMenu.Enabled = false;
		Update_CheckInBackground(delegate(UpdateCheckResult r)
		{
			updateMenu.Enabled = true;
			if (r.Error != null)
			{
				MessageBox.Show(this, "Could not check for updates:\n\n" + r.Error, "DAAS update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
			else if (Update_Available)
			{
				Update_Prompt();
			}
			else
			{
				MessageBox.Show(this, "You have the latest version v" + AppVersion, "DAAS update", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
		});
	}

	private async void Update_Prompt()
	{
		try
		{
			UpdateInfo u = updateLatest;
			if (u == null)
			{
				return;
			}
			string notes = Update_Truncate(u.Notes, 1500);
			string text = "DAAS v" + u.Version + " is available (you have v" + AppVersion + ").\n\n" +
				((notes.Length > 0) ? notes + "\n\n" : string.Empty) +
				"Update now? DAAS will close and restart (about a minute). Strategies stay stopped; sessions must be reconnected afterwards.";
			if (MessageBox.Show(this, text, "DAAS update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
			{
				return;
			}
			updateMenu.Enabled = false;
			updateMenu.Text = "Downloading update...";
			string error = await Update_ApplyAsync();
			if (error != null)
			{
				updateMenu.Enabled = true;
				Update_RefreshMenu();
				MessageBox.Show(this, error, "DAAS update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
		catch (Exception ex)
		{
			updateMenu.Enabled = true;
			Update_RefreshMenu();
			MessageBox.Show(this, "Update failed: " + ex.Message, "DAAS update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		}
	}

	// ---------------------------------------------------------------- check

	// Fetches the latest release on a background thread, then runs Update_OnChecked (and after) on
	// the UI thread. Safe to call from any thread.
	private void Update_CheckInBackground(Action<UpdateCheckResult> after)
	{
		Task.Run(delegate
		{
			UpdateCheckResult r = Update_Fetch();
			try
			{
				BeginInvoke(new Action(delegate
				{
					Update_OnChecked(r);
					after?.Invoke(r);
				}));
			}
			catch
			{
				// Form is closing.
			}
		});
	}

	// GitHub "latest release" (drafts and pre-releases are never returned by that endpoint). 404 = no
	// release yet = nothing to update, not an error. Blocking: never call on the UI thread.
	private static UpdateCheckResult Update_Fetch()
	{
		UpdateCheckResult result = new UpdateCheckResult();
		try
		{
			ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
			HttpWebRequest rq = (HttpWebRequest)WebRequest.Create("https://api.github.com/repos/" + UpdateRepo + "/releases/latest");
			rq.UserAgent = "DAAS-updater";
			rq.Accept = "application/vnd.github+json";
			rq.Timeout = 20000;
			rq.ReadWriteTimeout = 20000;
			string json;
			using (HttpWebResponse rs = (HttpWebResponse)rq.GetResponse())
			using (StreamReader reader = new StreamReader(rs.GetResponseStream(), Encoding.UTF8))
			{
				json = reader.ReadToEnd();
			}
			JObject j = JObject.Parse(json);
			if ((bool?)j["draft"] == true || (bool?)j["prerelease"] == true)
			{
				return result;
			}
			string tag = ((string)j["tag_name"] ?? string.Empty).Trim().TrimStart('v', 'V');
			if (tag.Length == 0)
			{
				return result;
			}
			string body = (string)j["body"] ?? string.Empty;
			UpdateInfo info = new UpdateInfo
			{
				Version = tag,
				HtmlUrl = (string)j["html_url"] ?? string.Empty
			};
			Match m = Regex.Match(body, "sha256:\\s*([0-9a-fA-F]{64})", RegexOptions.IgnoreCase);
			info.Sha256 = m.Success ? m.Groups[1].Value : null;
			string notes = Regex.Replace(body, "^[ \\t]*sha256:[ \\t]*[0-9a-fA-F]{64}[ \\t]*\\r?$", string.Empty, RegexOptions.IgnoreCase | RegexOptions.Multiline).Trim();
			if (notes.EndsWith("---", StringComparison.Ordinal))
			{
				notes = notes.Substring(0, notes.Length - 3).TrimEnd();
			}
			info.Notes = notes;
			if (j["assets"] is JArray assets)
			{
				foreach (JToken a in assets)
				{
					if (string.Equals((string)a["name"], UpdateAsset, StringComparison.OrdinalIgnoreCase))
					{
						info.DownloadUrl = (string)a["browser_download_url"];
						break;
					}
				}
			}
			result.Info = info;
		}
		catch (WebException ex) when (ex.Response is HttpWebResponse hr && hr.StatusCode == HttpStatusCode.NotFound)
		{
			// No releases yet.
		}
		catch (Exception ex)
		{
			result.Error = (ex.InnerException ?? ex).Message;
		}
		return result;
	}

	// UI thread. A failed check keeps what was known before; a release that is not newer than the
	// running version is simply "up to date". A newer version is announced once per version.
	private void Update_OnChecked(UpdateCheckResult r)
	{
		updateLastCheck = DateTime.Now;
		updateLastError = r.Error;
		if (r.Error == null)
		{
			updateLatest = r.Info;
		}
		Update_RefreshMenu();
		if (r.Error == null && Update_Available && updateNotifiedVersion != updateLatest.Version)
		{
			updateNotifiedVersion = updateLatest.Version;
			Telegram_SendView(Update_View());
		}
	}

	// ---------------------------------------------------------------- apply

	// One line per strategy that is running or has open orders (the update is refused meanwhile).
	internal List<string> Update_Blockers()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < list_1.Count; i++)
		{
			GInterface3 s = GClass10.smethod_0(list_1[i]);
			if (s == null)
			{
				continue;
			}
			bool running = s.status == DAAS.Strategies.StrategyStatus.Running;
			int orders = Telegram_Orders(s);
			if (running && orders > 0)
			{
				list.Add("'" + s.label + "' is running and has " + orders + " open order(s)");
			}
			else if (running)
			{
				list.Add("'" + s.label + "' is running");
			}
			else if (orders > 0)
			{
				list.Add("'" + s.label + "' has " + orders + " open order(s)");
			}
		}
		return list;
	}

	// Call on the UI thread. The task result is null when DAAS is now closing for the update,
	// otherwise the reason it did not start. Never throws.
	internal Task<string> Update_ApplyAsync()
	{
		TaskCompletionSource<string> done = new TaskCompletionSource<string>();
		try
		{
			Update_ApplyStart(done);
		}
		catch (Exception ex)
		{
			updateBusy = false;
			done.TrySetResult("update failed: " + ex.Message);
		}
		return done.Task;
	}

	private void Update_ApplyStart(TaskCompletionSource<string> done)
	{
		if (updateBusy)
		{
			done.SetResult("an update is already in progress");
			return;
		}
		UpdateInfo u = updateLatest;
		if (u == null || !Update_Available)
		{
			done.SetResult("no update available");
			return;
		}
		if (string.IsNullOrEmpty(u.DownloadUrl))
		{
			done.SetResult("release v" + u.Version + " has no " + UpdateAsset);
			return;
		}
		if (string.IsNullOrEmpty(u.Sha256))
		{
			done.SetResult("release v" + u.Version + " has no sha256 line in its notes");
			return;
		}
		List<string> blockers = Update_Blockers();
		if (blockers.Count > 0)
		{
			done.SetResult("Stop these first: " + string.Join("; ", blockers));
			return;
		}
		updateBusy = true;
		string baseDir = AppDomain.CurrentDomain.BaseDirectory;
		Task.Run(delegate
		{
			string zip = null;
			string error = null;
			try
			{
				zip = Update_Download(u, baseDir);
			}
			catch (Exception ex)
			{
				error = "update download failed: " + (ex.InnerException ?? ex).Message;
			}
			try
			{
				BeginInvoke(new Action(delegate
				{
					Update_ApplyFinish(done, u, baseDir, zip, error);
				}));
			}
			catch
			{
				updateBusy = false;
				done.TrySetResult("DAAS is closing");
			}
		});
	}

	// Background thread: downloads and verifies the package, writes the helper script. Returns the zip path.
	private static string Update_Download(UpdateInfo u, string baseDir)
	{
		string dir = Path.Combine(baseDir, "Updates", "v" + u.Version);
		Directory.CreateDirectory(dir);
		string zip = Path.Combine(dir, UpdateAsset);
		if (File.Exists(zip))
		{
			File.Delete(zip);
		}
		ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		HttpWebRequest rq = (HttpWebRequest)WebRequest.Create(u.DownloadUrl);
		rq.UserAgent = "DAAS-updater";
		rq.Accept = "application/octet-stream";
		rq.Timeout = 30000;
		rq.ReadWriteTimeout = 30000;
		using (HttpWebResponse rs = (HttpWebResponse)rq.GetResponse())
		using (Stream input = rs.GetResponseStream())
		using (FileStream output = File.Create(zip))
		{
			input.CopyTo(output);
		}
		string actual;
		using (SHA256 sha = SHA256.Create())
		using (FileStream f = File.OpenRead(zip))
		{
			actual = BitConverter.ToString(sha.ComputeHash(f)).Replace("-", string.Empty);
		}
		if (!string.Equals(actual, u.Sha256, StringComparison.OrdinalIgnoreCase))
		{
			File.Delete(zip);
			throw new InvalidOperationException("sha256 mismatch (expected " + u.Sha256.ToLowerInvariant() + ", got " + actual.ToLowerInvariant() + ")");
		}
		string script = Path.Combine(baseDir, "Updates", "apply.ps1");
		File.WriteAllText(script, UpdateScript.Replace("\r\n", "\n").Replace("\n", "\r\n") + "\r\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
		return zip;
	}

	// UI thread, after the download: last check for blockers, then hand over to the helper script and close.
	private void Update_ApplyFinish(TaskCompletionSource<string> done, UpdateInfo u, string baseDir, string zip, string error)
	{
		string pending = Path.Combine(baseDir, "Updates", "pending.json");
		try
		{
			if (error != null)
			{
				updateBusy = false;
				done.TrySetResult(error);
				return;
			}
			List<string> blockers = Update_Blockers();
			if (blockers.Count > 0)
			{
				updateBusy = false;
				done.TrySetResult("Stop these first: " + string.Join("; ", blockers));
				return;
			}
			string from = AppVersion;
			File.WriteAllText(pending, new JObject(
				new JProperty("from", from),
				new JProperty("to", u.Version),
				new JProperty("time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture))).ToString());
			string script = Path.Combine(baseDir, "Updates", "apply.ps1");
			string args = "-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"" + script + "\" -DaasPid " + Process.GetCurrentProcess().Id +
				" -Zip \"" + zip + "\" -AppDir \"" + baseDir.TrimEnd('\\') + "\" -Version \"" + u.Version + "\"";
			try
			{
				Process.Start(new ProcessStartInfo("powershell.exe", args)
				{
					UseShellExecute = false,
					CreateNoWindow = true
				})?.Dispose();
			}
			catch (Exception ex)
			{
				try
				{
					File.Delete(pending);
				}
				catch
				{
				}
				updateBusy = false;
				done.TrySetResult("could not start the update helper: " + ex.Message);
				return;
			}
			Telegram_SendAlert("⬆️ Updating DAAS v" + from + " → v" + u.Version + ". DAAS is closing and will restart in about a minute.");
			// Normal shutdown (saves settings, writes closed orders) without the confirmation box.
			// Slightly delayed so the Telegram notice and a pending CLI reply go out first.
			cliExitRequested = true;
			Task.Delay(2000).ContinueWith(delegate
			{
				try
				{
					BeginInvoke(new Action(Close));
				}
				catch
				{
				}
			});
			done.TrySetResult(null);
		}
		catch (Exception ex)
		{
			updateBusy = false;
			done.TrySetResult("update failed: " + ex.Message);
		}
	}

	// At start-up: if an update was in progress, tell Telegram how it went (once Telegram is up).
	private void Update_ReportPending()
	{
		try
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Updates", "pending.json");
			if (!File.Exists(path))
			{
				return;
			}
			string to = null;
			try
			{
				to = (string)JObject.Parse(File.ReadAllText(path))["to"];
			}
			catch
			{
			}
			File.Delete(path);
			if (string.IsNullOrEmpty(to))
			{
				return;
			}
			Task.Delay(20000).ContinueWith(delegate
			{
				try
				{
					BeginInvoke(new Action(delegate
					{
						Telegram_SendAlert(Update_SameVersion(AppVersion, to)
							? "✅ DAAS updated to v" + to + ". Strategies are stopped — reconnect sessions and start them when ready."
							: "⚠️ Update to v" + to + " failed — still on v" + AppVersion + ". See Updates\\update.log.");
					}));
				}
				catch
				{
				}
			});
		}
		catch
		{
		}
	}

	// ---------------------------------------------------------------- Telegram

	// "Update available" (with the notes) or "up to date" (with the last check).
	internal TelegramView Update_View()
	{
		if (Update_Available)
		{
			string text = "⬆️ <b>DAAS v" + Esc(updateLatest.Version) + " is available</b> (you have v" + Esc(AppVersion) + ")\n\n" + Esc(Update_Truncate(updateLatest.Notes, 3000));
			return new TelegramView(text.TrimEnd(), Inline(new JArray(
				new JArray(Button("⬆️ Update now", "up?")),
				new JArray(Button("Later", "h")))), html: true);
		}
		StringBuilder sb = new StringBuilder("✅ DAAS v" + Esc(AppVersion) + " is up to date");
		if (updateLastCheck.HasValue)
		{
			sb.Append("\nLast check: " + updateLastCheck.Value.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));
			if (updateLastError != null)
			{
				sb.Append("\n⚠️ It failed: " + Esc(updateLastError));
			}
		}
		else
		{
			sb.Append("\nNot checked yet.");
		}
		return new TelegramView(sb.ToString(), Inline(new JArray(
			new JArray(Button("🔄 Check now", "upc"), Button("⬅️ Back", "h")))), html: true);
	}

	// Buttons "up?" (confirm), "up!" (go) and "upc" (check now). Returns null for anything else.
	private TelegramView Update_TgCallback(string action)
	{
		switch (action)
		{
		case "up?":
		{
			if (!Update_Available)
			{
				return Update_View();
			}
			List<string> blockers = Update_Blockers();
			if (blockers.Count > 0)
			{
				StringBuilder sb = new StringBuilder("⚠️ Stop these first, then update:\n");
				foreach (string b in blockers)
				{
					sb.Append("\n• " + Esc(b));
				}
				return new TelegramView(sb.ToString(), Inline(new JArray(
					new JArray(Button("🔄 Check again", "up?"), Button("⬅️ Back", "h")))), html: true);
			}
			return new TelegramView("Update to v" + Esc(updateLatest.Version) + " now?\n\nDAAS will close and restart (about a minute). Strategies stay stopped; sessions need reconnecting afterwards.",
				Inline(new JArray(new JArray(Button("✅ Yes, update", "up!"), Button("❌ Cancel", "h")))), html: true);
		}
		case "up!":
		{
			Task<string> task = Update_ApplyAsync();
			TelegramView home = Telegram_HomeView();
			home.Toast = "⬇️ Downloading update…";
			task.ContinueWith(delegate(Task<string> t)
			{
				string err = (t.Status == TaskStatus.RanToCompletion) ? t.Result : ((t.Exception?.GetBaseException().Message) ?? "update failed");
				if (err != null)
				{
					Telegram_SendAlert("⚠️ Update failed: " + err);
				}
			});
			return home;
		}
		case "upc":
		{
			Update_CheckInBackground(null);
			TelegramView view = Update_View();
			view.Toast = "Checking…";
			return view;
		}
		default:
			return null;
		}
	}

	// ---------------------------------------------------------------- CLI

	// `daas update [--check|--apply]`. Runs on the pipe thread (not the UI thread): the check and the
	// apply wait for the network. Everything that touches UI state goes through Invoke.
	internal JObject Cli_Update(JObject req)
	{
		string action = ((string)req["action"] ?? "status").ToLowerInvariant();
		switch (action)
		{
		case "status":
			return Cli_Ok((JObject)Invoke(new Func<JObject>(Update_Status)));
		case "check":
		{
			UpdateCheckResult r = Update_Fetch();
			Invoke(new Action(delegate
			{
				Update_OnChecked(r);
			}));
			if (r.Error != null)
			{
				return LocalControl.Error("update check failed: " + r.Error);
			}
			return Cli_Ok((JObject)Invoke(new Func<JObject>(Update_Status)));
		}
		case "apply":
		{
			Task<string> task = (Task<string>)Invoke(new Func<Task<string>>(Update_ApplyAsync));
			if (!task.Wait(TimeSpan.FromMinutes(10.0)))
			{
				return LocalControl.Error("the update is still downloading inside DAAS (check: daas update)");
			}
			if (task.Result != null)
			{
				return LocalControl.Error(task.Result);
			}
			JObject data = (JObject)Invoke(new Func<JObject>(Update_Status));
			data["message"] = "Updating to v" + (string)data["latest"] + " - DAAS is closing and will restart (check: daas ping in ~1 min)";
			return Cli_Ok(data);
		}
		default:
			return LocalControl.Error("unknown update action '" + action + "' (status, check, apply)");
		}
	}

	// UI thread.
	private JObject Update_Status()
	{
		bool available = Update_Available;
		string message;
		if (available)
		{
			message = "DAAS v" + updateLatest.Version + " is available (you have v" + AppVersion + "). Install: daas update --apply";
		}
		else if (!updateLastCheck.HasValue)
		{
			message = "DAAS v" + AppVersion + " - not checked yet (daas update --check)";
		}
		else if (updateLastError != null)
		{
			message = "DAAS v" + AppVersion + " - the last check failed: " + updateLastError;
		}
		else
		{
			message = "DAAS v" + AppVersion + " is up to date";
		}
		return new JObject(
			new JProperty("current", AppVersion),
			new JProperty("latest", updateLatest?.Version),
			new JProperty("available", available),
			new JProperty("notes", updateLatest?.Notes),
			new JProperty("url", updateLatest?.HtmlUrl),
			new JProperty("last_check", updateLastCheck.HasValue ? updateLastCheck.Value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) : null),
			new JProperty("last_error", updateLastError),
			new JProperty("blockers", new JArray(Update_Blockers())),
			new JProperty("message", message));
	}

	// ---------------------------------------------------------------- helper script

	// Written to Updates\apply.ps1 (UTF-8 with BOM, CRLF) and run by Windows PowerShell 5.1 after DAAS
	// has closed. Tested standalone; keep it self-contained.
	private const string UpdateScript = """
# DAAS self-update helper. Written by DAAS (MainForm.Update.cs) to Updates\apply.ps1 and started
# just before DAAS closes itself. It never kills DAAS: it waits for the normal exit, swaps in the
# files from the downloaded package and starts DAAS again. Log: Updates\update.log.
param([int]$DaasPid, [string]$Zip, [string]$AppDir, [string]$Version, [int]$WaitSeconds = 180)

$ErrorActionPreference = 'Stop'
$updates = Join-Path $AppDir 'Updates'
$logFile = Join-Path $updates 'update.log'

function Write-Log([string]$Message)
{
	try
	{
		$line = '{0}  {1}' -f (Get-Date -Format 'yyyy-MM-dd HH:mm:ss'), $Message
		[System.IO.File]::AppendAllText($logFile, $line + "`r`n", (New-Object System.Text.UTF8Encoding($false)))
	}
	catch
	{
	}
}

# Names and folders that belong to the installation, never to the package.
$protectedNames = @('telegram_config.json', 'lab_config.json', 'daas.lic')
$protectedDirs = @('Logs', 'Deals', 'Lab', 'Backups', 'Setups', 'Updates')

function Test-Protected([string]$RelativePath)
{
	$parts = $RelativePath.Split('\')
	$leaf = $parts[$parts.Length - 1]
	if ($protectedNames -contains $leaf) { return $true }
	if ($leaf -like '*.bak*') { return $true }
	if ($parts.Length -gt 1 -and ($protectedDirs -contains $parts[0])) { return $true }
	return $false
}

# Every file below $Dir with its path relative to the package root (built name by name, so it
# does not depend on how the OS spells the root: long or 8.3 short names).
function Get-PackageFiles([string]$Dir, [string]$Prefix)
{
	foreach ($item in (Get-ChildItem -LiteralPath $Dir -Force))
	{
		$relative = $Prefix + $item.Name
		if ($item.PSIsContainer)
		{
			Get-PackageFiles $item.FullName ($relative + '\')
		}
		else
		{
			[pscustomobject]@{ Relative = $relative; File = $item }
		}
	}
}

# Copy-Item with retries: DAAS or antivirus may still hold a lock for a moment.
function Copy-WithRetry([string]$From, [string]$To)
{
	for ($try = 1; $try -le 10; $try++)
	{
		try
		{
			Copy-Item -LiteralPath $From -Destination $To -Force
			return $true
		}
		catch
		{
			if ($try -eq 10)
			{
				Write-Log ("copy failed: {0}: {1}" -f $To, $_.Exception.Message)
				return $false
			}
			Start-Sleep -Seconds 1
		}
	}
	return $false
}

Write-Log "update to v$Version started (DAAS pid $DaasPid, wait up to ${WaitSeconds}s)"

# DAAS closes itself through its normal exit path (saves everything). Never kill it.
Wait-Process -Id $DaasPid -Timeout $WaitSeconds -ErrorAction SilentlyContinue
if (Get-Process -Id $DaasPid -ErrorAction SilentlyContinue)
{
	Write-Log 'DAAS did not exit, update aborted, nothing changed'
	exit 1
}
Write-Log 'DAAS has exited'

$exe = Join-Path $AppDir 'DAAS.exe'
$backup = Join-Path $AppDir "DAAS.exe.bak-before-v$Version"
$ok = $false
$backedUp = $false
try
{
	Start-Sleep -Seconds 2
	$files = Join-Path $updates "v$Version\files"
	if (Test-Path -LiteralPath $files)
	{
		Remove-Item -LiteralPath $files -Recurse -Force
	}
	Expand-Archive -LiteralPath $Zip -DestinationPath $files -Force
	Write-Log "package extracted to $files"
	if (-not (Test-Path -LiteralPath (Join-Path $files 'DAAS.exe')))
	{
		throw 'package has no DAAS.exe at its root'
	}
	Copy-Item -LiteralPath $exe -Destination $backup -Force
	$backedUp = $true
	Write-Log "backup: $backup"
	$failed = 0
	$copied = 0
	foreach ($entry in (Get-PackageFiles $files ''))
	{
		$relative = $entry.Relative
		$file = $entry.File
		if (Test-Protected $relative)
		{
			Write-Log "skipped (protected): $relative"
			continue
		}
		$target = Join-Path $AppDir $relative
		$targetDir = Split-Path -Parent $target
		if (-not (Test-Path -LiteralPath $targetDir))
		{
			New-Item -ItemType Directory -Force -Path $targetDir | Out-Null
		}
		if (Copy-WithRetry $file.FullName $target)
		{
			$copied++
			Write-Log "updated: $relative"
		}
		else
		{
			$failed++
		}
	}
	if ($failed -gt 0)
	{
		throw "$failed file(s) could not be copied"
	}
	$ok = $true
	Write-Log "update to v$Version applied ($copied file(s))"
}
catch
{
	Write-Log ("update FAILED: " + $_.Exception.Message)
	if ($backedUp)
	{
		if (Copy-WithRetry $backup $exe)
		{
			Write-Log 'DAAS.exe restored from the backup'
		}
		else
		{
			Write-Log 'could not restore DAAS.exe - copy the backup over it by hand'
		}
	}
}

# Always bring DAAS back (new version after success, the old one otherwise).
try
{
	Start-Process -FilePath $exe -WorkingDirectory $AppDir
	Write-Log ('DAAS started' + $(if ($ok) { " (v$Version)" } else { ' (old version)' }))
}
catch
{
	Write-Log ("could not start DAAS: " + $_.Exception.Message)
}
""";
}
