using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DAAS.Strategies;
using FXCommonObjects;

public sealed class GClass18 : GInterface3
{
	private List<PendingAlert> list_0;

	private double double_0;

	private bool bool_0;

	private bool bool_1 = true;

	private string string_0 = string.Empty;

	private StrategyStatus strategyStatus_0 = StrategyStatus.Stopped;

	private StrategyType strategyType_0 = StrategyType.Hedge;

	private int int_0;

	private int int_1;

	private bool bool_2;

	public List<PendingAlert> pendingAlerts
	{
		[CompilerGenerated]
		get
		{
			return list_0;
		}
		[CompilerGenerated]
		set
		{
			list_0 = value;
		}
	}

	public double PnL
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	public bool autorun
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}

	public bool enabled
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		set
		{
			bool_1 = value;
		}
	}

	public string label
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

	public StrategyStatus status
	{
		[CompilerGenerated]
		get
		{
			return strategyStatus_0;
		}
		[CompilerGenerated]
		set
		{
			strategyStatus_0 = value;
		}
	}

	public StrategyType type
	{
		[CompilerGenerated]
		get
		{
			return strategyType_0;
		}
		[CompilerGenerated]
		set
		{
			strategyType_0 = value;
		}
	}

	public int errorCounter
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	public int NewsAction
	{
		[CompilerGenerated]
		get
		{
			return int_1;
		}
		[CompilerGenerated]
		set
		{
			int_1 = value;
		}
	}

	public bool UseNewsFilter
	{
		[CompilerGenerated]
		get
		{
			return bool_2;
		}
		[CompilerGenerated]
		set
		{
			bool_2 = value;
		}
	}

	public bool AllConnected()
	{
		return true;
	}

	public void CloseAllPositions()
	{
	}

	public string connectionsInfo()
	{
		return string.Empty;
	}

	public void editParameters(List<object> arbStrategies, List<FXSession> SessionsList, string Permissions, GClass57 pGlobalTranslater)
	{
		throw new NotImplementedException();
	}

	public double getCurrentPnL()
	{
		return PnL;
	}

	public string getEquityPerBroker()
	{
		return Class439.smethod_0(-435364124);
	}

	public string getEquityPercentPerBroker()
	{
		return Class439.smethod_0(-435364124);
	}

	public double GetTotalEquity()
	{
		return 0.0;
	}

	public void loadFromRegistry(string Key)
	{
	}

	public int ordersCount()
	{
		return 0;
	}

	public bool ProcessOrder(FXSession session, FXOrder order)
	{
		return true;
	}

	public void ProcessTick(FXSession session, GClass47 Symbol)
	{
	}

	public void saveToRegistry(string Key)
	{
	}

	public void showStatistics()
	{
	}

	public void start()
	{
	}

	public void stop()
	{
	}
}
