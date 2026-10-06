using System;

namespace DAAS.Strategies.OneLegMartingale;

public class DelayedEntry
{
	public double priceDetected;

	public DateTime time = DateTime.MinValue;

	public string direction = Class439.smethod_0(-435419836);

	public bool Active = true;

	public DelayedEntry(double _priceDetected, DateTime _time, string _direction)
	{
		priceDetected = _priceDetected;
		time = _time;
		direction = _direction;
		Active = true;
	}
}
