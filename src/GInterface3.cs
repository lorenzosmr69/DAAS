using System.Collections.Generic;
using DAAS.Strategies;
using FXCommonObjects;

public interface GInterface3
{
	bool autorun { get; set; }

	bool enabled { get; set; }

	string label { get; set; }

	StrategyStatus status { get; set; }

	StrategyType type { get; set; }

	int errorCounter { get; set; }

	int NewsAction { get; set; }

	bool UseNewsFilter { get; set; }

	double PnL { get; set; }

	List<PendingAlert> pendingAlerts { get; set; }

	void start();

	void stop();

	void saveToRegistry(string Key);

	void loadFromRegistry(string Key);

	void editParameters(List<object> arbStrategies, List<FXSession> SessionsList, string Permissions, GClass57 pGlobalTranslater);

	void showStatistics();

	string connectionsInfo();

	int ordersCount();

	bool ProcessOrder(FXSession session, FXOrder order);

	void ProcessTick(FXSession session, GClass47 Symbol);

	double GetTotalEquity();

	string getEquityPerBroker();

	string getEquityPercentPerBroker();

	void CloseAllPositions();

	double getCurrentPnL();

	bool AllConnected();
}
