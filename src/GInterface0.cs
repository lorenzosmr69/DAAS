using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FXCommonObjects;

public interface GInterface0
{
	string SymbolsFilePath { get; set; }

	FXSymbolList SymbolsList { get; set; }

	List<GClass36> indicesList { get; set; }

	List<string> ConnectionLog { get; set; }

	ConnectionStatus Status { get; set; }

	DateTime LastOrderSendTime { get; set; }

	bool ProcessingOrder { get; set; }

	string Host { get; }

	event GDelegate2 OnNewQuote;

	event GDelegate7 OnOrderUpdate;

	event GDelegate5 OnConnectionStatusChanged;

	Task Connect();

	Task Disconnect();

	void SubcribeSymbol(string SymbName);

	void UnsubcribeSymbol(string SymbName);

	bool SendOrder(FXOrder Order);

	bool CloseOrder(FXOrder Order);

	bool CancelOrder(FXOrder Order);

	bool CloseOrderPart(FXOrder Order, double volume);

	void SaveToRegistry(string AppKey);

	void LoadFromRegistry(string AppKey);

	GClass47 GetSymbolByName(string SymbName);

	void WriteToLog(string message);

	double GetBalance();

	double GetEquity();

	double GetMargin();

	double GetLeverage();
}
