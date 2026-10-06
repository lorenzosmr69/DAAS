using System;

namespace DAAS.Strategies.LPooling;

public class ArbitrageEntry
{
	public DateTime entryTime;

	public int entryDirection;

	public double entryDiff;

	public ArbitrageEntry(DateTime _entryTime, int _entryDirection, double _entryDiff)
	{
		entryTime = _entryTime;
		entryDirection = _entryDirection;
		entryDiff = _entryDiff;
	}
}
