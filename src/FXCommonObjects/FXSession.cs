using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using FIX_API_Library;
using Microsoft.Win32;

namespace FXCommonObjects;

public class FXSession
{
	private string string_0 = string.Empty;

	private string string_1 = Class439.smethod_0(-435390424);

	public SessionType quoteConnectionType;

	public SessionType tradeConnectionType;

	public object QuotesSession;

	public object TradeSession;

	public bool ConnectOnStartup;

	public bool ReconnectAfterFreeze;

	public int MaxFreezeInterval;

	public int AllowedTradeInterval;

	public bool MaintancePeriod;

	public double MaxLotPerHour;

	public bool JforexBridge;

	public bool limitOrdersAllowed = true;

	private TimeSpan timeSpan_0 = TimeSpan.Zero;

	private TimeSpan timeSpan_1 = TimeSpan.Zero;

	public int currentHour = DateTime.Now.Hour;

	public double accumulatedVolume;

	public DateTime LastTickTime = DateTime.Now.AddDays(1.0);

	public string ping = Class439.smethod_0(-435380482);

	public string SessionName
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public string AccountCurrency
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
		[CompilerGenerated]
		set
		{
			string_1 = value;
		}
	}

	public TimeSpan TimeToDisconnect
	{
		[CompilerGenerated]
		get
		{
			return timeSpan_0;
		}
		[CompilerGenerated]
		set
		{
			timeSpan_0 = value;
		}
	}

	public TimeSpan TimeToConnect
	{
		[CompilerGenerated]
		get
		{
			return timeSpan_1;
		}
		[CompilerGenerated]
		set
		{
			timeSpan_1 = value;
		}
	}

	public GInterface0 quoteSession => QuotesSession as GInterface0;

	public GInterface0 tradeSession => TradeSession as GInterface0;

	public FXSession()
	{
		QuotesSession = null;
		TradeSession = null;
		ConnectOnStartup = false;
	}

	public FXSession(FXSession srcSession)
	{
		ConnectOnStartup = srcSession.ConnectOnStartup;
		SessionName = srcSession.SessionName;
		quoteConnectionType = srcSession.quoteConnectionType;
		tradeConnectionType = srcSession.tradeConnectionType;
		ReconnectAfterFreeze = srcSession.ReconnectAfterFreeze;
		MaxFreezeInterval = srcSession.MaxFreezeInterval;
		AllowedTradeInterval = srcSession.AllowedTradeInterval;
		MaxLotPerHour = srcSession.MaxLotPerHour;
		JforexBridge = srcSession.JforexBridge;
		LastTickTime = DateTime.Now.AddDays(1.0);
	}

	public static string getTypeApp(SessionType typeS)
	{
		return typeS switch
		{
			SessionType.BJF_FEED => Class439.smethod_0(-435285498), 
			SessionType.MT4 => Class439.smethod_0(-435285482), 
			SessionType.MT5 => Class439.smethod_0(-435284510), 
			_ => typeS.ToString(), 
		};
	}

	public void CreateSymbolLists()
	{
	}

	private bool method_0()
	{
		if (quoteConnectionType == SessionType.FIX && tradeConnectionType == SessionType.FIX)
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo();
			if ((QuotesSession as FIXConnect).fullLog)
			{
				processStartInfo.CreateNoWindow = false;
			}
			else
			{
				processStartInfo.CreateNoWindow = true;
			}
			processStartInfo.UseShellExecute = false;
			processStartInfo.FileName = Class439.smethod_0(-435284482);
			processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
			processStartInfo.WorkingDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Class439.smethod_0(-435284492);
			processStartInfo.Arguments = string.Format(Class439.smethod_0(-435284520), (QuotesSession as FIXConnect)._port.ToString(), (TradeSession as FIXConnect)._port.ToString(), Class439.smethod_0(-435284630), Class439.smethod_0(-435280590), (QuotesSession as FIXConnect)._targetCompID, (QuotesSession as FIXConnect)._senderCompID, (TradeSession as FIXConnect)._targetCompID, (TradeSession as FIXConnect)._senderCompID);
			try
			{
				Process.Start(processStartInfo);
			}
			catch (Exception ex)
			{
				MessageBox.Show(Class439.smethod_0(-435284639) + ex.Message);
				return false;
			}
			string path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + Class439.smethod_0(-435284641);
			int num = 0;
			while (true)
			{
				if (num < 600)
				{
					if (File.Exists(path))
					{
						break;
					}
					Thread.Sleep(1000);
					num++;
					continue;
				}
				return false;
			}
			File.Delete(path);
			return true;
		}
		return false;
	}

	public void Connect()
	{
		if (!JforexBridge || method_0())
		{
			CreateSymbolLists();
			if (QuotesSession != null)
			{
				(QuotesSession as GInterface0).Connect();
			}
			if (QuotesSession != TradeSession && TradeSession != null)
			{
				(TradeSession as GInterface0).Connect();
			}
		}
	}

	public void Disconnect()
	{
		if (QuotesSession != null)
		{
			(QuotesSession as GInterface0).Disconnect();
		}
		if (QuotesSession != TradeSession && TradeSession != null)
		{
			(TradeSession as GInterface0).Disconnect();
		}
	}

	public bool sendOrder(FXOrder order)
	{
		if ((TradeSession as GInterface0).Status != 0)
		{
			return false;
		}
		if (!(TradeSession as GInterface0).SendOrder(order))
		{
			return false;
		}
		return true;
	}

	public bool closeOrder(FXOrder order)
	{
		if ((TradeSession as GInterface0).Status != 0)
		{
			return false;
		}
		if (!(TradeSession as GInterface0).CloseOrder(order))
		{
			return false;
		}
		return true;
	}

	public void SaveToRegistry(string AppKey)
	{
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(AppKey);
		registryKey.SetValue(Class439.smethod_0(-435389215), ReconnectAfterFreeze);
		registryKey.SetValue(Class439.smethod_0(-435389236), MaxFreezeInterval);
		registryKey.SetValue(Class439.smethod_0(-435389228), AllowedTradeInterval);
		registryKey.SetValue(Class439.smethod_0(-435284721), MaxLotPerHour);
		registryKey.SetValue(Class439.smethod_0(-435284717), MaintancePeriod);
		registryKey.SetValue(Class439.smethod_0(-435284763), TimeToConnect.ToString());
		registryKey.SetValue(Class439.smethod_0(-435284791), TimeToDisconnect.ToString());
		registryKey.SetValue(Class439.smethod_0(-435284784), JforexBridge);
		registryKey.SetValue(Class439.smethod_0(-435284825), limitOrdersAllowed);
	}

	public void LoadFromRegistry(string AppKey)
	{
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(AppKey);
			bool result = false;
			bool.TryParse(registryKey.GetValue(Class439.smethod_0(-435389215), Class439.smethod_0(-435413510)).ToString(), out result);
			ReconnectAfterFreeze = result;
			MaxFreezeInterval = int.Parse(registryKey.GetValue(Class439.smethod_0(-435389236), Class439.smethod_0(-435408758)).ToString());
			AllowedTradeInterval = int.Parse(registryKey.GetValue(Class439.smethod_0(-435389228), Class439.smethod_0(-435408758)).ToString());
			MaxLotPerHour = double.Parse(registryKey.GetValue(Class439.smethod_0(-435284721), Class439.smethod_0(-435408758)).ToString());
			bool.TryParse(registryKey.GetValue(Class439.smethod_0(-435284717), Class439.smethod_0(-435413510)).ToString(), out result);
			MaintancePeriod = result;
			TimeToConnect = TimeSpan.Parse(registryKey.GetValue(Class439.smethod_0(-435284763), Class439.smethod_0(-435408758)).ToString());
			TimeToDisconnect = TimeSpan.Parse(registryKey.GetValue(Class439.smethod_0(-435284791), Class439.smethod_0(-435408758)).ToString());
			bool.TryParse(registryKey.GetValue(Class439.smethod_0(-435284784), Class439.smethod_0(-435413510)).ToString(), out result);
			JforexBridge = result;
			bool.TryParse(registryKey.GetValue(Class439.smethod_0(-435284825), Class439.smethod_0(-435413510)).ToString(), out result);
			limitOrdersAllowed = result;
		}
		catch (Exception)
		{
		}
	}
}
