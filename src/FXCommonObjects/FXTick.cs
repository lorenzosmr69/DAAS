using System;

namespace FXCommonObjects;

public class FXTick
{
	public double Bid;

	public double Ask;

	public DateTime TickDate;

	public FXTick(double pBid, double pAsk)
	{
		TickDate = DateTime.Now;
		Bid = pBid;
		Ask = pAsk;
	}
}
