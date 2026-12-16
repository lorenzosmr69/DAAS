# DAAS by @MelodyTrady

Rebuilt source of the DAAS arbitrage trading application (.NET Framework 4.8, WinForms):
Hedge, Triangular, Statistical, OneLeg, Lock, MultiHedge and crypto strategies over
MT4 / MT5 / TradeLocker / DXtrade / Rithmic / FIX / crypto connectors, and Binance's FIX API as a price feed.

Compared with the original 1.71.0 binary this build:

- **removes an info-stealer** that had been injected into the distributed `DAAS.exe`
  (credential / wallet theft with HTTP exfiltration, run before the real app started);
- removes dead code that read the PC's recent **Remote Desktop logons** (user, domain, client IP)
  and IP addresses and POSTed them to an external URL (`H.method_18` / `method_19`, now empty);
- is rebuilt from deobfuscated source, with the obfuscator's runtime layers replaced
  (string table → `src/daas_strings.dat`, type names → `src/typemap.dat`, packed resources → `tools/`);
- fixes strategies that showed **Running** after their worker had died;
- protects saved strategies from being wiped by a failed load, with automatic `.reg` backups (OneLeg,
  OneLegRC, Lock, CryptoLock, BrightDuo, BrightTrio and LPooling used to swallow their own load errors and
  were then saved half-loaded; a load error now shows the warning and nothing is saved);
- stores the MT4, MT5 and FIX passwords DPAPI-encrypted for the Windows user (as TradeLocker and DXtrade),
  so the registry and the `.reg` backups no longer hold them in plain text. Older DAAS versions cannot read
  the encrypted value, and a `.reg` backup moved to another PC or Windows user needs the passwords entered again;
- checks the FIX server's TLS certificate (it accepted any certificate). For a broker with a self-signed
  certificate set the environment variable `DAAS_FIX_INSECURE_TLS=1`;
- adds **Telegram** remote control and alerts (main menu → *Telegram* → *Telegram settings…*):
  dashboard, start / stop / flatten, and a button editor for every strategy and instrument setting;
- adds a **command line** (`daas status`, `daas stop …`, `daas set …`, `daas logs …`) for local and SSH use.

## Build

Requires the .NET SDK 8 or newer (`dotnet`). No Visual Studio needed.

```powershell
.\build.ps1                                   # -> out\DAAS.exe
.\build.ps1 -Deploy C:\path\to\DAAS-folder    # also replaces DAAS.exe there (close DAAS first)
```

`out\DAAS.exe` runs from a DAAS installation folder (it needs the connector DLLs, `daas.lic`
and the rest of the original runtime files next to it).

## Updates

DAAS updates itself from GitHub releases of `faustodimarco/DAAS-releases`. The displayed version is
`AssemblyInformationalVersion` in `src/Properties/AssemblyInfo.cs` (`AssemblyVersion` must stay
1.71.0.0). A running DAAS checks for a newer release a minute after start and then every 4 hours;
a newer one turns the **Check for updates** menu item into a bold green **Update to vX** and sends
the notes to Telegram with an *Update now* button (`/update` shows it any time, `daas update` from
the command line).

Applying an update (menu, Telegram *Update now* → *Yes, update*, or `daas update --apply`) is refused
while any strategy is running or has open orders. DAAS downloads `DAAS-update.zip` into
`Updates\v<ver>\`, checks its sha256 against the `sha256:` line of the release notes, closes
normally (saving everything) and the helper `Updates\apply.ps1` waits for it to exit, backs up
`DAAS.exe` as `DAAS.exe.bak-before-v<ver>`, copies the package's files over the installation
(never `telegram_config.json`, `lab_config.json`, `daas.lic`, `*.bak*`, or anything under `Logs`,
`Deals`, `Lab`, `Backups`, `Setups`, `Updates`; the old `DAAS.exe` is restored if a copy fails) and
starts DAAS again. Strategies stay stopped and sessions need reconnecting afterwards; Telegram
reports the result. The step-by-step log is `Updates\update.log`. DAAS is never killed by the update.

**Releases are automatic:** every push to `main` that changes `src/`, `lib/`, `tools/`, `build.ps1`
or `release.ps1` runs `.github/workflows/release.yml`, which builds on GitHub and publishes
`v<major.minor>.<commit count>` (e.g. `v1.1.13`; major.minor from `AssemblyInformationalVersion`)
with the pushed commits' subjects as the notes. Every running DAAS then offers it as above.
`[skip ci]` in a commit message skips the release; *Run workflow* on the Actions tab releases by hand.
It needs the repository secret `RELEASES_TOKEN`: a fine-grained personal access token with
*Contents: Read and write* on `faustodimarco/DAAS-releases`.

To publish a release from this machine instead: bump `AssemblyInformationalVersion`, then

```powershell
.\release.ps1 -Notes "What changed"     # or -NotesFile notes.md; -Draft to review on GitHub first
```

It builds `out\DAAS.exe`, zips it with the MT4/MT5 connector libraries `mt5api.dll` and `MT4ServerAPI.dll` (from
`lib/`, all at the root) as `out\release\DAAS-update.zip`, creates
release `v<version>` with the zip and its sha256 in the notes (needs the GitHub CLI `gh`, logged in,
or `GH_TOKEN`), and tags the local repository (nothing is pushed). `-Version 1.1.13` releases under
that version instead: it is stamped into `AssemblyInfo.cs` for the build only.

## Layout

| Path | What |
|------|------|
| `src/` | Application source and embedded data (`DAAS-cleaned.csproj`) |
| `src/MainForm.Telegram*.cs`, `src/TelegramControl.cs`, `src/TelegramSettingsForm.cs` | Telegram bot, settings editor, settings window |
| `src/MainForm.Account.cs` | Broker account, positions and trade history for Telegram and the CLI |
| `src/TradeLocker.cs`, `src/GForm43.TradeLocker.cs` | TradeLocker connector and its session window tab |
| `src/DXtrade*.cs`, `src/GForm43.DXtrade.cs` | DXtrade connector and its session window tab |
| `src/Pepperstone*.cs`, `src/GForm43.Pepperstone.cs` | Pepperstone platform connector (DXtrade with Pepperstone's login through Chrome) and its tab |
| `src/BinanceFix*.cs`, `src/GForm43.BinanceFix.cs`, `src/Ed25519.cs` | Binance FIX price feed, its session window tab, the logon signature |
| `src/MainForm.Cli.cs`, `src/LocalControl.cs` | Local control pipe for the command line |
| `src/InstanceSeparation.cs` | Instance name for side-by-side copies (`instance.txt` / `DAAS_INSTANCE`) |
| `src/MainForm.Update.cs`, `release.ps1` | Self-update from GitHub releases; the release script |
| `src/MainForm.Lab.cs` | Lab limits (`lab_config.json`), clone / delete for the command line |
| `cli/` | `daas` command-line client (Python): `daas.py`, analysis in `daaslab.py` and `daasscan.py` |
| `src/PriceRecorder.cs`, `src/MainForm.Scan.cs`, `src/ScanSource.cs`, `src/TradeLocker.Scan.cs`, `src/BinanceFix.Scan.cs`, `src/FIX_API_Library/FIXConnect.Scan.cs` | `daas scan`: symbol discovery, scan-only price subscriptions, recorder |
| `src/SymbolAutoMap.cs`, `src/StrategyAutoMap.cs`, `src/**/*Strategy.AutoMap.cs`, `src/GForm*.AutoMap.cs` | Automatic symbol mapping (matcher, shared per-strategy helper, strategy and window hooks) |
| `src/MainForm.Setup.cs` | Create strategies / add and remove instruments / session symbols for the command line |
| `src/DAAS.Strategies.OneLeg/MarketCandles.cs`, `src/DAAS.Strategies.OneLeg/OneLegStrategy.Market.cs`, `src/GForm19.Market.cs` | OneLeg candles, ATR, trend, entry filters, trade / connection logs, the *Candles & trend* box |
| `src/MainForm.News.cs`, `src/NewsMatch.cs` | News list loading, automatic calendar refresh, which instruments a currency's news affects |
| `skills/daas-lab/` | Claude Code skill for the improvement loop |
| `skills/daas-setup/` | Claude Code skill for building strategy setups |
| `lib/` | Third-party assemblies the app compiles against |
| `tools/` | Post-build resource injector (dnlib) and the extracted WinForms resources |

## Telegram

Configured from the app (*Telegram → Telegram settings…*) and stored in `telegram_config.json`
next to `DAAS.exe` — that file holds the bot token and is deliberately **not** in this repository.
Only the Telegram user IDs listed there can control DAAS; everyone else is just told their ID.
A group ID in the list gets the alerts, but in a group only the listed users' commands are obeyed
(both the chat and the sender must be listed). *Detect my ID* only takes a private chat with the bot.
Commands and button presses sent while DAAS was not polling (closed, updating, offline) are not run
later: at start they are dropped (the *online* message says how many), a message older than 2 min is
answered *Not executed*, and button presses after a polling gap of more than 90 s are answered *Expired*.
Edited messages are not executed. *▶️ Start* / `/run` on a running strategy does nothing.

*💼 Account* (or `/account`, `/positions`, `/history [days]`) shows the broker account from
DAAS's own MT5 connection: balance, equity, floating P/L, margin and level, leverage, profit
closed today and over 7 days; open positions with live P/L and the strategy that owns each one
(matched by order comment); closed trades for today / 7 / 30 days with win rate, profit factor,
per-strategy net and deposits. Server calls run on the bot's thread, never on the UI thread
(`MainForm.Account.cs`). `daas tg TEXT` previews a bot screen locally without sending it; only screens
that read (dashboard, cards, settings pages, account, confirmations) — anything that would start, stop,
close, edit or update is refused, use the matching `daas` command.

`/update` checks for / installs a DAAS update (see *Updates*); a new release is also announced
there by itself, with an *Update now* button.

## OneLeg partial closes

OneLeg can close part of every order. Settings (OneLeg window → Settings tab → *Partials*;
`daas settings` / `daas set`; Telegram section *Partial closes*): `PartialCount` (partials per order,
**0 = off, the default**), `PartialPercent` (% of the initial lot per partial), `PartialDelaySec`
(first partial after opening), `PartialIntervalSec` (between partials), `PartialOnlyInProfit` +
`PartialMinProfit` (wait until the order is that many points in profit), `PartialBreakEven` +
`PartialBEOffset` (after the first partial, hidden stop to open price + offset).

- Hidden SL/TP, trailing, min profit and the order lifetime are never suspended. If one of them is
  due first it closes the whole order and the partial does not happen, so `PartialDelaySec` must be
  shorter than the order lifetime (default 60 s).
- Sessions: MT4, MT5, TradeLocker and FIX (a FIX partial is an opposite-side market order, like the
  normal FIX close). Other sessions log it once and run without partials.
- The partial size is rounded down to the symbol's lot step (0.01 when the broker's rules are not
  known) and never raised to the minimum lot. A partial under the minimum lot, or one that would
  leave less than the minimum, is skipped and partials stop for that order (logged once); it never
  becomes a full close. A partial as large as the remaining volume closes the order normally.
- A refused partial is retried once per second, at most 3 times per order, then that order gets no
  more partials. Refusals do not count towards `MaxErrors`.
- Each partial is its own record in `closed_orders.csv`.
- Test: `dotnet run --project tests\oneleg-partials -c Release` after `.\build.ps1` (fake broker,
  expects `ALL PASSED`).

## OneLeg candles, trend filter, entry filters and logs

Each OneLeg instrument builds candles from the **fast feed's mid price**, `CandleTimeframeSec` long
(default 60 s, about how long a trade is held). They are built also while the strategy is stopped (with
the fast feed connected), so a strategy that starts has them. Settings: OneLeg window → Settings tab →
*Candles & trend*; `daas settings` / `daas set`; Telegram section *Candles & trend*.

- **On / off** — `CandleFilters`, the box's *Use candles & trend* checkbox (off for a new strategy): unticked,
  no candles are built and neither feature below applies, whatever they are set to; their settings are
  kept and greyed out. `daas set NAME CandleFilters on|off`. A strategy saved before this checkbox existed
  loads it ticked if it already used the DiffToOpen floor or the trend filter.

- **DiffToOpen from the candle size** — `CandleDiffFactor` (0 = off, the default): the difference needed
  to open is at least `CandleDiffFactor` × ATR(`CandleAtrPeriod`, default 14), the average candle size,
  in the instrument's units (points or %). The instrument's `DiffToOpen` stays the minimum. A signal
  smaller than a normal candle is noise for a trade that stays open a minute or two.
- **Trend filter** — `TrendFilter` (off by default). On every closed candle: BULLISH when the close is at
  least `TrendStrengthAtr` ATRs (0.5) above the moving average (`TrendMaType` EMA/SMA, `TrendMaPeriod`
  50 candles) and the swing structure is rising (higher swing highs and lows, a swing confirmed by
  `TrendSwingBars` (3) candles on each side, or a close above the last swing high); BEARISH mirrored;
  NEUTRAL otherwise. BULLISH = buy only, BEARISH = sell only, NEUTRAL = both, combined with each
  instrument's *Allowed direction* (both must allow a side). A trend holds while the close stays half
  that distance beyond the MA. No restriction until there are enough candles (logged). Strength is the
  ATR-normalised distance from the MA: the feeds carry no real buy/sell volume.
- **Trading hours** (`TimeToStartTrade` / `TimeToStopTrade`, PC clock): start = stop (e.g. both 00:00)
  = no limit; 00:00 now works as a bound (00:00–08:00 or 22:00–00:00 used to switch the filter off).
  Only new entries are limited.
- **News filter**: the saved news options and list are loaded at start (they were not: after a restart
  the filter had no events and a 10 s window). While a strategy uses the filter, the Forex Factory
  calendar is downloaded every 6 h with the dialog's saved filters, keeping events switched off in the
  dialog. Events without a time (All Day, Tentative) are skipped instead of aborting the load. A
  currency's news also matches its indices, metals and oil (USD: US30, NAS100, US500, UsaInd, GOLD,
  XAUUSD, WTI...; EUR: DE40, GER40, EU50...; GBP: UK100; JPY: JP225; AUD: AUS200; list in
  `src/NewsMatch.cs`), on the instrument name and the broker symbol. *Trade on news* (NewsAction 0, the
  window's default choice) means entries **only** inside news windows.
- `DiffLimit` now also applies with *Reverse trading*.
- `daas show NAME` and the Telegram strategy card list, per instrument, the candles, the average candle,
  the trend, the DiffToOpen in force, and the trading-hours and news state.

Strategy log lines added (the existing signal / opened / closed lines keep their format for
`daas analyze`):

```
Order #501[US30] P/L at open: -3.0 points = -0.30 USD (spread 2.0, slippage 1); at the fast feed's price +37.0 points = +3.70 USD. Balance 10000.00, equity 9998.50.
Order #501[US30] result: +18.0 points = +1.80 USD, commission -0.07, open for 1 min 15 s. Strategy P/L 17.30.
Connection: fast feed FEED (prices) DISCONNECTED (was connected for 2 h 14 min): no fast prices: no new entries. 1 open order.
Connection: fast feed FEED (prices) CONNECTED again after 12.3 s DISCONNECTED. 1 open order.
Connection: trade account Broker (orders) BROKEN (was connected for 5 h 02 min): orders can be neither opened nor closed. 1 open order.
Prices: no price for US30 from the fast feed FEED for 30 s although it is connected. No new entries on it until they come back (signals need fast prices).
Sell signal 50.0 points on US30 not opened: trend BULLISH, buy only.
Buy signal 42.0 points on US30 not opened: news 'Non-Farm Employment Change' (USD) at 06.11 13:30, window 13:27:00-13:33:00.
Trend US30: NEUTRAL -> BULLISH, buy only. Close 44210.50, EMA50 44150.20 (+1.30 ATR, trend needs 0.5), ATR14 4630 points, ...
DiffToOpen US30: 4630.0 points = 1 x average candle 4630.0 (ATR14 of 60 s candles); configured 3000.0.
```

"P/L at open" is the order valued at the trade account's price of that moment (spread and slippage
already paid); "at the fast feed's price" is what it makes if the slow price moves to the fast feed's
price now (the edge left after slippage). The money part is missing when DAAS cannot value the symbol.
At start the log also lists the connections, the trading hours, the news events loaded (next event per
instrument) and the candles / trend / DiffToOpen per instrument.

Test: `dotnet run --project tests\oneleg-market -c Release` after `.\build.ps1` (fake sessions, no
registry use except a temporary `Software\DAAS_market_test` key it deletes; expects `ALL PASSED`).

## Automatic symbol mapping

OneLeg, OneLegRC, Lock / LockCL / LockCL2 / LockCL3, CryptoLock, BrightDuo, BrightTrio, LPooling and
Statistical match each instrument name to every session's own symbol list when a session spells it
differently: broker suffixes (`XAUUSD.r`, `US30.cash`, `EURUSDm`), slashes, and aliases (`DJ30` = `US30`,
`NAS100` = `US100`, `GOLD` = `XAUUSD`, `XBTUSD` = `BTCUSD`; list in `src/SymbolAutoMap.cs`). A line in a
side's Mapping box always wins. Setting `AutoMapping` (default on): the *Auto-map* box next to the suffix in
each strategy window, `daas set NAME AutoMapping on|off`, or Telegram settings. The strategy log shows what
was matched (`Auto mapping: BTCUSD = BTCUSD.r on MockS1, ...`); the map is rebuilt every 30 s while it
runs. Shared logic: `src/StrategyAutoMap.cs`; Hedge, HybridHedge and Triangular name each session's symbol
explicitly and do not use it.

## Rithmic

`src/RithmicApiShim.cs` checks at run time which API the `rapiplus.dll` next to `DAAS.exe` offers.
With the newer API (`REngine.setEnvironmentVariable` and the 14-argument `login`) DAAS uses it;
otherwise it falls back to the older 10-argument `login` without environment variables. This avoids
`Method not found: REngine.setEnvironmentVariable` with either DLL. The `rapiplus.dll` in `lib/`
(11.2) has only the older API.

## TradeLocker

Session type **TRADELOCKER** (`src/TradeLocker.cs`, session window tab in `src/GForm43.TradeLocker.cs`)
connects to TradeLocker's public REST API (`demo` / `live`, or a full `.../backend-api` URL) with the
login email, password and server; *Test login* lists the accounts and can add the account's
instruments to the Symbols tab. The password is stored DPAPI-encrypted for the Windows user.

- Prices come from the web terminal's price stream (`wss://bsb|bsa.tradelocker.com/rsocket`, no
  login). A dropped stream is retried on the same host within seconds; the other host is tried only
  when a host never delivered prices. Symbols the stream refuses are polled within the account's
  `/trade/config` limit; streamed symbols that are silent (closed market) are polled at most every
  15 s, and a 429 backs off exponentially (1.5 s up to 30 s).
- Orders are market IOC with the strategy's hard SL/TP as absolute prices and its order comment as
  `strategyId` (31 chars). A LIMIT/IOC/FOK request is rejected locally when the market is already
  past the limit (or the price is older than 120 s), otherwise sent at market. Only orders not yet
  sent can be cancelled. Closing is `DELETE /trade/positions/{id}`; partial closes send the lots.
- Order sizes are rounded to the instrument's lot step. A size below the minimum lot is rejected
  locally (REJECTED event, reason in the log) instead of being raised to the minimum; a partial
  close below the minimum is rejected too, never turned into a full close. A size above the maximum
  is cut to it. While lot rules are unknown the size is sent rounded to 0.01 with no min/max.
  Test: `tests/tradelocker-lotstep` (standalone, command in its header).
- Fills, closes, realized P/L and balance are pushed over TradeLocker's order channel (PFIX
  websocket, web-terminal login); `/ordersHistory` and the positions list confirm them when the
  channel is down. Fills are reported like MT fills: `ExchangeOrderId` = TradeLocker position id.
  Profit is the broker's realized P/L when known, otherwise DAAS's estimate from the instrument's
  contract size (`lotSize`), converted to the account currency via a listed FX pair.
- An order whose outcome is unknown (timeout, network error, 5xx) is never reported as rejected
  blindly: it is matched in `/ordersHistory` / positions and reported late, or rejected after 90 s
  with a warning. Reconnects keep orders already sent; orders not yet sent are rejected.
- Each order's log line `placed … (N ms: queued Q, request R)` splits the placement time: Q = waiting
  for a worker thread, R = the request itself (rate limiter, token refresh, HTTP); rate-limited (429)
  retries are named. The fill comes later (`Filled … (ms, push)`): that wait is the broker's execution.
- A position DAAS opened (this run, or carrying a `strategyId`) that the broker closes (SL/TP,
  web terminal, stop-out) is reported to the strategy as a fill (`Closed by broker TLX…` in the
  log). OneLeg books it; Hedge-family strategies match fills by their own order ids and still
  ignore it.
- Balance, equity, margin and open positions refresh every 2 s (5 s while the push channel is up)
  and appear in *💼 Account* / `daas account|positions`. Positions opened before a DAAS restart are
  not re-adopted by strategies (as with FIX sessions).
- A lost session reconnects after 0.5 s, 1 s, 2 s, … up to 30 s between attempts, starting over
  after a connection that stayed up 30 s (or when you press Connect). After refused credentials
  (wrong email/password/server, or 401/403) attempts are at least 60 s apart.
- While the stream is up the log shows once a minute `Price delay, last minute: about A-B ms`: PC time
  minus the tick's server timestamp, so the PC clock must be synchronized (a warning is added when it is
  more than 1.5 s off the broker's). TradeLocker stamps prices to the whole second, so the delay is
  estimated from the earliest and latest arrival within a second; servers with millisecond timestamps
  get `median / 95% / min / max ms`. `DAAS_CONNECTOR_DEBUG=1` logs connect and order errors with the
  full exception.

## DXtrade

Session type **DXTRADE** (`src/DXtrade.cs`, session window tab in `src/GForm43.DXtrade.cs`) logs in
the way the DXtrade web platform does, with the platform address (for example
`https://dx.broker.com`), the domain (almost always `default`), the username and the password; *Test
login* opens the websocket, shows the account and lists its instruments, which can be added to the
Symbols tab (unticked). The password is stored DPAPI-encrypted for the Windows user.

- Prices and order results come over the platform's websocket (`/client/connector`). *Fast quotes*
  (default on) also subscribes the chart channel (about 300 ms); off, only the normal quote channel
  is used (batches about every 750 ms).
- Orders are `POST /api/orders/single`, closes `POST /api/positions/close`. Market orders only
  (a LIMIT order is refused locally when the market is already beyond its price, otherwise sent at
  market), quantities in lots rounded to 0.01 (DXtrade sends no lot rules). No partial close (OneLeg
  partials are not available on DXtrade sessions) and no broker SL/TP: DAAS's hidden SL/TP do that work.
- Fills are reported like MT fills: `ExchangeOrderId` = the DXtrade position code. The P/L of a
  close is DAAS's estimate (the broker's figure is not read). A position DAAS opened that the broker
  closes (web platform, stop-out) is reported as a close (`DXX…` client id) at the close price, or at
  the last price when DXtrade only drops it from the position list.
- Balance and equity are not shown yet (*💼 Account* says so; the open positions and floating P/L
  are shown). So a strategy's **equity protection** (MaxEquityLossPercent / MaxEquityLossValue /
  EquityLowBarrier) **cannot trigger on a DXtrade account**; OneLeg logs a `WARNING Equity protection is
  INACTIVE` line 30 s after the start when it is switched on.
- An order is never resent: if DXtrade does not answer the request, the outcome is looked up on the
  websocket, and after 90 s it is reported with 'check at the broker'.
- Tested only against a mock server so far: try it on a demo account first. Test:
  `dotnet build tests\dxtrade -o %TEMP%\dxtest` then `%TEMP%\dxtest\dxtrade-tests.exe` after
  `.\build.ps1` (fake platform `tests/dxtrade/mock_dxtrade.py`, needs Python; expects `ALL PASSED`).

## Binance FIX (price feed)

Session type **BINANCE_FIX** (`src/BinanceFix.cs`, session window tab in `src/GForm43.BinanceFix.cs`) takes
prices from Binance's spot FIX API, market data session (`fix-md.binance.com:9000`, or
`fix-md.testnet.binance.vision` for testnet keys). It is a **feed only**: use it as a strategy's Fast session;
the strategy windows refuse it as a trading session (like the BJF feed) and orders sent to it are refused.

- **Key.** Binance FIX accepts only **Ed25519** API keys with the `FIX_API` or `FIX_API_READ_ONLY`
  permission (create one in the API management page; read-only is enough). Enter the API key and the private
  key: paste the `.pem` file's content or its base64 line, or load the file with *Key file...*. It is stored
  DPAPI-encrypted for the Windows user. *Test login* logs on, shows the public key of the private key (it
  must be the one registered at Binance) and lists Binance's instruments; *Add instruments to symbol list*
  adds those quoted in the asset you enter (default USDT) to the Symbols tab, unticked, with digits from
  Binance's tick size.
- **Prices.** One book ticker stream (best bid / ask, real time) per ticked symbol, named as on Binance
  (`BTCUSDT`; `BTC/USDT` works too). A quote is raised once per FIX message, so bid and ask always belong to the
  same book update; never with one side missing or crossed; only when a price changed (not for size-only
  changes). Updates older than the symbol's last book update id are dropped. Symbols ticked or unticked while
  connected are (un)subscribed within a second. Binance limits: 1000 streams and 2000 messages a minute per
  connection.
- **Symbols Binance refuses** (unknown, delisted) are logged with Binance's reason and not asked for again until
  you Connect. At connect the instrument list is loaded once: unknown names and Digits that differ from the
  tick size are logged.
- **Connection.** TLS with SNI and certificate check. Every connection logs on with a new random SenderCompID
  (Binance requires it unique among the account's sessions). Heartbeat interval 5–60 s (default 10): DAAS
  sends a TestRequest after that long without data and closes the connection if it is not answered. A lost
  connection reconnects after 0.5 s, 1 s, 2 s, … up to 30 s; after a refused key at least 60 s apart.
- **Maintenance.** When Binance announces it (News messages), a second connection logs on, subscribes, gets
  its snapshots and replaces the first, which is then logged out: prices keep coming and the session stays
  connected.
- **PC clock.** Binance refuses a logon whose time is more than 1 s ahead of or 5 s behind its own. DAAS then
  measures the difference from the refusal, logs on again with corrected times and logs a warning. Once a
  minute the log shows `Price delay, last minute: median / 95% / min / max ms` (PC time minus Binance's send
  time), which is only meaningful with a synchronized clock.
- Auto mapping does not treat USDT as USD: map a broker's `BTCUSD` to the feed's `BTCUSDT` in the strategy's
  Mapping box.
- `daas scan` uses Binance's instrument list and prices symbols outside the session for the scan only.
- Checked against Binance's documented Logon sample and a mock server, and the logon against Binance's testnet
  server with an unregistered key; not yet with a registered key. Test:
  `dotnet build tests\binance-fix -o %TEMP%\bnfixtest` then `%TEMP%\bnfixtest\binance-fix-tests.exe` after
  `.\build.ps1` (in-process mock server, no Binance contact; expects `ALL PASSED`, takes about a minute).

## Pepperstone platform

Session type **PEPPERSTONE** (`src/Pepperstone.cs`, `src/PepperstoneChrome.cs`, tab in `src/GForm43.Pepperstone.cs`).
The Pepperstone platform (WebTrader, e.g. `https://uk-demo.oms.pepperstone.com`) is a white-label **DXtrade 5**, so after
the login the connector is `DXtradeConnector` unchanged (prices, orders, closes, unknown outcomes: see *DXtrade*).

- Login: Pepperstone accounts have no DXtrade username / password; the platform is opened from the client area
  (`secure.pepperstone.com`, Auth0 login on `auth.pepperstone.com`, then *Launch* on the account card). As on the XTB
  branch, DAAS opens a real Chrome with its own profile (`pepperstone-chrome\<profile>`) and a DevTools port on 127.0.0.1;
  **the person logs in and presses Launch**, DAAS types nothing. When a `*.oms.pepperstone.com` tab is logged in
  (`/api/auth/status` = 200) DAAS reads the page's csrf token, the browser's user agent and the platform cookies, and
  minimizes Chrome. Leave that Chrome open: on a refused session DAAS reloads the platform tab and takes the session
  again; only when that fails does the window come back for a new login (DAAS waits 10 min).
- If Pepperstone's AWS WAF refuses requests from outside the browser, the connect fails with a message saying so.
- Websocket: the platform closes `/client/connector` at once (code 1000) without `X-CSRF-Token` in the address. DAAS
  uses the address the page itself opens (captured while the platform tab reloads) and adds the token otherwise.
- Tested on the demo platform (Dec 2026): Test login (account, 3839 instruments), quotes, market open (NAS100 0.10 buy,
  same ticket as WebTrader's position id, 55 ms) and close. Symbol names are Pepperstone's (GER40, not GER30).

## Command line

`cli\daas.cmd` (Python 3 + `pip install tabulate`; put `cli\` on PATH). It talks to the running
app over the named pipe `\\.\pipe\DAAS.control`, which only the Windows user running DAAS can
open; commands run on the UI thread exactly like Telegram commands.

```
daas status                         strategies (health, PnL, orders, errors) and sessions
daas show|start|stop|flatten NAME   NAME = exact name, number from `daas status`, or unique part
daas stopall                        stop/flatten/stopall ask for confirmation (--yes to skip)
daas sessions                       connection state, balance/equity per session
daas settings NAME [--item N]       every persisted setting, with allowed values
daas set NAME SETTING VALUE         same rules/side effects as the Telegram editor, saved to registry
daas logs NAME [-n 40] [-f]         strategy or session log, chronological (FIX credentials masked)
daas deals NAME [--days N|--all]    closed orders recorded by DAAS
daas watch                          live status
daas account | positions            broker account / open positions (DAAS's MT5 connection)
daas history [--days N|--since T]   closed trades at the broker, summary per strategy
daas update [--check|--apply]       version / look for / install a DAAS release (see Updates)
```

`--json` on every command. `logs` and `deals` read the files in the DAAS folder and also work
while DAAS is closed (`DAAS_HOME` overrides the folder). Exit codes: 0 ok, 1 command failed,
2 DAAS not reachable.

### Two independent copies on one PC

Put a file `instance.txt` next to `DAAS.exe` whose first non-empty line is a short name (for example
`Partials`), or set the environment variable `DAAS_INSTANCE` before starting DAAS (the variable wins
if both are set). Only letters, digits, `-` and `_` are kept, 32 characters at most. A named copy
has its own registry branch (`SOFTWARE\DAAS_<licence>_<name>`: separate strategies, sessions and
settings), its own single-run lock, its own command-line pipe (`\\.\pipe\DAAS.control.<name>`) and
shows `[<name>]` in the window title. Without a name nothing changes: same registry branch, lock and
pipe as before.

Put each copy in its own folder (logs, `telegram_config.json`, `lab_config.json` and updates live
there). Self-update works per folder and keeps the name, because `instance.txt` stays in the folder.

Command line: `daas --instance Partials status`, or `set DAAS_INSTANCE=Partials`. Without either,
`daas` talks to the unnamed copy. While a named copy is closed, `daas logs` and `daas deals` need
`DAAS_HOME` set to its folder.

Telegram: two copies on the same bot token fight over `getUpdates` (HTTP 409); DAAS warns once when
the conflict lasts about a minute. Give each copy its own bot.

### Strategy setup

```
daas types                              built-in types: session settings, instrument symbols
daas symbols SESSION [-f TEXT]          symbols a session streams (others get no prices)
daas create TYPE NAME [--single] [--lab]    empty, stopped strategy (no parameter dialog)
daas add-item NAME SYMBOL... [--set K=V]    instrument / hedge pair / triangular ring
daas remove-item NAME ITEM
daas export NAME -o setup.json          type + sessions + settings + instruments as JSON
daas apply setup.json [--name N] [--lab]    build a strategy from such a file
```

`create` and `add-item` do what the app's *Add strategy* menu and parameter dialogs do (new
instance, session wiring, mapping lists, unique order comments for hedge pairs) and save at once.
MultiHedge pairs can only be edited in the app; `ProfitTrailing` is not implemented in DAAS.
`skills/daas-setup/SKILL.md` is the Claude Code skill that turns a description into a setup.

### Strategy lab (automated improvement loop)

```
daas stats NAME... [--since T]      win rate, profit factor, expectancy per lot, drawdown, t
daas analyze NAME [--since T]       signals, entry/exit slippage and latency, exit reasons, problems
daas lab                            each variant vs its parent over the same time window
daas lab new BASE NAME K=V ... [--note "hypothesis"] [--start]
daas lab retire NAME [--note "conclusion"]      daas lab journal / note / limits
```

Lab strategies are clones named `lab_…`. DAAS itself enforces `lab_config.json` (next to
`DAAS.exe`, example in `cli/`): maximum number of variants, maximum lot size, and the sessions
they may trade on. Lab strategies can only be deleted when stopped and flat, clones get fresh
order comments and start stopped with auto-start off. The experiment journal is
`<DAAS folder>\Lab\journal.jsonl`.

`skills/daas-lab/SKILL.md` is a Claude Code skill (copy to `~/.claude/skills/daas-lab/`) that runs
one iteration of the loop: control + single-change variants, evaluation, retire / keep, new
hypotheses, journal, report. Run it repeatedly with `/loop 2h /daas-lab <base strategy>`.

### Price scan: which symbols are arbitrable

```
daas scan symbols FAST SLOW                    symbols both can price (full lists where the connection gives one)
daas scan start FAST SLOW [SYMBOL ...] [--minutes 60]   record (default: every symbol both offer, up to 40)
daas scan / daas scan status / daas scan stop / daas scan list
daas scan report [SCAN] --multiplier PERCENT [--hold 30] [--window 60] [--symbol S]
```

1. **Symbols.** `scan symbols` / `scan start` list every symbol each connection can price: TradeLocker's
   whole instrument list, a cTrader FIX feed's SecurityList (`35=x`/`35=y`), Binance FIX's InstrumentList;
   other connection types use the session's own symbols. They are paired like OneLeg's auto mapping
   (US100 = NAS100). Symbols a session does not have are priced **for the scan only** (TradeLocker price
   stream, FIX market data request, Binance book ticker): never added to the session, never seen by
   strategies, dropped when the scan ends, and subscribed again after a reconnect while it runs.
2. **Recording.** Both sides' bid/ask with the time each reached DAAS, to `Scans\<time>_<fast>_vs_<slow>\`
   next to `DAAS.exe` (`scan.json` + one CSV per symbol). Nothing is traded; one scan at a time, max 24 h.
3. **Spread** per symbol: the median broker spread of the recording.
4. **DiffToOpen** = spread x `--multiplier` / 100 (spread 200, multiplier 200 -> 400), per symbol.
5. **Signals**: OneLeg's difference (Standard method, points, slow spread included, offset = average gap
   over `--window` s) above DiffToOpen, one paper position at a time, closed `--hold` s later at the
   broker's prices of the moment: *Gross* points per trade, spread paid.
6. **Slippage and fill time are real**: from the logs of the OneLeg strategies trading on the slow session
   (recorded in `scan.json` at the start), per symbol, converted from each instrument's Digits. *Net* =
   Gross - average entry slippage - average exit slippage. No real trades for a symbol: UNKNOWN, with the
   slippage it could afford.
7. **Latency**: how long each gap stays above the spread vs the real fill time; named as the reason when
   gaps close before the fill and the result is negative (real slippage already contains its cost).
8. **Result** per symbol with the reason: ARBITRABLE (Net > 0, 10+ signals, t >= 2), PROBABLY, UNKNOWN,
   NOT ENOUGH DATA (under 10 signals in less than 60 min), NOT ARBITRABLE.

`scan report` reads the files only, so it also works while DAAS is closed.
