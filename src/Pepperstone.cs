// Pepperstone platform connector (session type PEPPERSTONE). The Pepperstone platform / WebTrader is a white-label DXtrade 5,
// so everything after the login is DXtradeConnector: prices and order results over the platform websocket, orders by
// POST /api/orders/single, closes by POST /api/positions/close, the same rules for unknown outcomes. The only difference
// is how the session is opened: through Pepperstone's own login in a Chrome window (PepperstoneChrome.cs), because
// Pepperstone accounts have no DXtrade username / password.
public sealed class PepperstoneConnector : DXtradeConnector
{
	public PepperstoneConnector()
	{
		Sso = new PepperstoneLogin();
		Domain = "default";
	}

	public PepperstoneLogin Pepper => Sso;
}
