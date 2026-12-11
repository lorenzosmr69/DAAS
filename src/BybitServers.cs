using System;

// Server addresses for the Bybit USDT perpetual sessions (crypto REST type BYBIT_USDT_PERPERTUAL and crypto websocket type
// WS_BYBIT_USDT_PERPETUAL). Bybit itself needs no passphrase and its public stream no API key, so those fields of the session
// window choose the server instead:
//   trade session (REST)     -> "Passphrase" field
//   price session (websocket) -> "API key" field
// Empty or "bybit" = Bybit live; "hyro" = the HyroTrader simulator; "demo" = Bybit demo trading; "testnet" = Bybit testnet;
// or a full address (https://... for REST, wss://... for the stream; a stream address without a path gets /v5/public/linear).
internal static class BybitServers
{
	public const string LiveRest = "https://api.bybit.com";

	public const string LiveStream = "wss://stream.bybit.com/v5/public/linear";

	public const string HyroRest = "https://sim-bybit.hyro.trade";

	public const string HyroStream = "wss://sim-bybit.hyro.trade/v5/public/linear";

	public static string Rest(string setting)
	{
		string s = (setting ?? string.Empty).Trim();
		if (s.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || s.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
		{
			return s.TrimEnd('/');
		}
		switch (s.ToLowerInvariant())
		{
		case "hyro":
		case "hyrotrader":
			return HyroRest;
		case "demo":
			return "https://api-demo.bybit.com";
		case "testnet":
			return "https://api-testnet.bybit.com";
		default:
			return LiveRest;
		}
	}

	public static string Stream(string setting)
	{
		string s = (setting ?? string.Empty).Trim();
		if (s.StartsWith("ws://", StringComparison.OrdinalIgnoreCase) || s.StartsWith("wss://", StringComparison.OrdinalIgnoreCase))
		{
			Uri u;
			if (Uri.TryCreate(s, UriKind.Absolute, out u) && (u.AbsolutePath.Length <= 1))
			{
				return s.TrimEnd('/') + "/v5/public/linear";
			}
			return s;
		}
		switch (s.ToLowerInvariant())
		{
		case "hyro":
		case "hyrotrader":
			return HyroStream;
		case "testnet":
			return "wss://stream-testnet.bybit.com/v5/public/linear";
		default:
			// Bybit demo trading has no public stream of its own: its prices are the live ones.
			return LiveStream;
		}
	}
}
