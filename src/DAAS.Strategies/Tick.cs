using System;

namespace DAAS.Strategies;

public class Tick
{
	public DateTime Time;

	public double Bid;

	public double Ask;

	public Tick(DateTime _Time, double _Bid, double _Ask)
	{
		Time = _Time;
		Bid = _Bid;
		Ask = _Ask;
	}
}
