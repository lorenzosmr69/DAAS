# Work log — OneLeg: candle-based DiffToOpen, trend filter, filter fixes, trade/connection logs

Purpose of this file: complete, up-to-date record of this change set, for (a) a reviewer model and
(b) a later session that continues the work. Updated as the work progresses; newest status first in
"Status", details below.

Repository: `C:\Users\Administrator\DAAS-src` (GitHub `faustodimarco/DAAS`, branch `main`).
Base commit: `7fe0866` (Binance FIX price feed). Working tree was clean at the start.
A push to `main` publishes a release that every running DAAS offers as an update (see README
"Updates"). On 2026-11-19 the user asked for the release: branch `oneleg-market-filters` (parts 1–3)
fast-forwarded into `main`, so `.github/workflows/release.yml` builds, tests and publishes it as
`v1.1.<commit count>`. Result of that run: see "Release" below.

Build: `.\build.ps1` (needs `C:\dotnet` on PATH in bash: `export PATH=/c/dotnet:$PATH`).
Runtime install used by the user: `C:\Users\Administrator\Desktop\DAAS-clean` (not modified).

## Status

- [x] Investigation (findings below)
- [x] Candle engine + ATR + MA + swing points (`MarketCandles.cs`)
- [x] DiffToOpen floor from the average candle size
- [x] Trend filter (Both / BuyOnly / SellOnly per instrument)
- [x] Time filter fix + state logging
- [x] News filter fixes (load at startup, options, parsing, index matching, refresh) + state logging
- [x] Trade logs: P/L at open, result at close
- [x] Connection / price-silence logs in the strategy log
- [x] Tests (`tests/oneleg-market`, 105 checks) — ALL PASSED; `tests/oneleg-partials` still ALL PASSED
- [x] Settings: window (GForm19 "Candles & trend" box, verified by an offscreen render + load/apply
      round trip), Telegram section, CLI (`daas settings/set`), `daas show` + Telegram card market state
- [x] README / skills docs
- [x] Final full build (`build.ps1`: 0 errors) + both tests
- [x] Committed on branch `oneleg-market-filters` and pushed (parts 1–3)
- [x] Part 3: review fixes (`d70c952`), 5 test programs ALL PASSED under Mono
- [x] `main` fast-forwarded to this branch; CI builds and passes all five test programs on Windows (run #5)
- [x] Published: **v1.1.37** on 2026-11-20 from the PC with `release.ps1` (see "Release"); CI publishing still
      needs the `RELEASES_TOKEN` secret
- [x] Part 4: *Use candles & trend* checkbox (`CandleFilters`), tests 121 checks ALL PASSED under Mono
- [ ] Publish part 4: NOT in v1.1.37 (made after it); goes into the next release (1.1.38+)
- [ ] Live check on a demo account (not possible here: DAAS not running on this machine) — see
      "How to verify live" below

## Release

- 2026-11-19: `main` fast-forwarded from `7fe0866` to this branch at the user's request; the push starts the
  release workflow (build, the five test programs, then `release.ps1` to `faustodimarco/DAAS-releases`).
  - Run #4 (`d832f08`, would have been v1.1.35): `build.ps1` OK on windows-latest; oneleg-market, oneleg-partials,
    binance-fix and dxtrade ALL PASSED on Windows; the lot-step test did not compile (csc took the forward-slash
    paths for options). Nothing was published. Fixed in the workflow (backslash paths).
  - Note: runs #2 and #3 (v1.1.30 / v1.1.31) also published nothing, failing at "Build and publish" with
    `secret RELEASES_TOKEN is not set`; the installed v1.1.31 was released with `release.ps1` from the PC.
  - Run #5 (`cb43ef6`, v1.1.36): `build.ps1` OK and all five test programs ALL PASSED on windows-latest (lot-step
    included). Stopped at "Build and publish": `secret RELEASES_TOKEN is not set`. **Nothing published yet.**
  - 2026-11-20: the user's *Check for updates* found nothing new at that moment: correct, the newest release on
    `faustodimarco/DAAS-releases` was still v1.1.31. This cloud session cannot build the Windows exe for release
    nor upload to DAAS-releases, so publishing was left to the user's PC.
- **2026-11-20: v1.1.37 published** from this PC (`main` = `5eccde9`, commit count 37, so the number follows the
  workflow's scheme and the next CI release would be 1.1.38+): `.\release.ps1 -Version 1.1.37 -NotesFile
  out/release-notes-1.1.37.md`. Before it: clean `build.ps1` and all five test programs ALL PASSED locally
  (oneleg-market, oneleg-partials, binance-fix, dxtrade, tradelocker-lotstep). Release
  https://github.com/faustodimarco/DAAS-releases/releases/tag/v1.1.37, asset `DAAS-update.zip` 41,711,810 B
  (`DAAS.exe` + `mt5api.dll` + `MT4ServerAPI.dll`), sha256
  `f079dcd3ec9ed0982ec41dfffe09b94ba1c1e4fca9c8018f70661a1e672b97d1` = the notes' last line = the downloaded
  asset. Local tag `v1.1.37` (not pushed, like v1.1.24-31). Running DAAS copies offer it at their next check.
  Not done: a live run on a demo (DAAS was not running here) — see "How to verify live"; the first MT5 login
  with the new DLL shows whether mtapi's licence service accepts the default key.
- **Part 4 (checkbox) is not in v1.1.37**: it was committed after `5eccde9`. To publish it: from the PC,
  `git pull origin main`, then `.\release.ps1 -Version 1.1.<commit count of main> -Notes "..."`; or add the
  repository secret `RELEASES_TOKEN` (fine-grained PAT, Contents: Read and write on `faustodimarco/DAAS-releases`)
  and *Run workflow* on `main`.
- What users get with it (README "Updates" applies: strategies stay stopped, sessions reconnect): parts 1–3 and
  the new MT4 / MT5 DLLs. After it, MT4 / MT5 / FIX passwords are re-saved encrypted, so going back to an older
  DAAS.exe needs them entered again; FIX brokers with self-signed certificates need `DAAS_FIX_INSECURE_TLS=1`;
  in a Telegram group the users' own IDs must be listed too.

## Part 4 — "Use candles & trend" checkbox (user request, 2026-11-20)

User asked whether ATR / EMA can come from MT5 (no: platforms compute them from bars; MT4 / MT5 libraries can
download bars, `MT5API.DownloadQuoteHistory`, `QuoteClient.DownloadQuoteHistory`, not used yet), whether it is
always on (no: off by default) and asked for a checkbox; chose a master on/off checkbox.

- `OneLegStrategy.CandleFilters` (bool, saved as `CandleFilters`, off for a new strategy). `DiffFloorOn` =
  CandleFilters && CandleDiffFactor > 0, `TrendOn` = CandleFilters && TrendFilter; every decision, log and status
  line uses them. Off: no candles built, no floor, no trend filter, settings kept; start log says so when a
  feature is set; `daas show` / Telegram card: "candles & trend off".
- Loading a configuration without the value: on if it used either feature (no change for existing strategies).
- Window: checkbox at the top of the box (box 27 px taller, ends at y≈718 of the 834 px tab); everything below it
  except the note is greyed while unticked. Rendered under Mono / Xvfb ticked and unticked: fits, no overflow.
- Telegram (section Candles & trend) and `daas set NAME CandleFilters on|off`; README, daas-lab and daas-setup
  skills (setup example now includes `"CandleFilters": "True"`).
- Tests: `Make()` switches the box on; group 12 defaults / round trip / clone / migration (old config with trend
  on loads on, saved off stays off); group 14 has 9 settings; new group 16 (box off: no candles, a buy opens in a
  bearish market, status and start log). oneleg-market 121, partials 60, binance-fix 100, dxtrade 39, lot-step:
  ALL PASSED under Mono.

## Part 3 — fixes from the code review (same branch)

Built in a Linux scratch copy (SDK swapped to compile without the WindowsDesktop SDK: not `build.ps1`), 0 errors;
tests run under Mono: oneleg-market 114 (new group 15), oneleg-partials 60, binance-fix 100, dxtrade 39,
tradelocker-lotstep, all ALL PASSED. Group 15 was checked to fail with the close / start / news fixes taken out.

- OneLeg: `start()` on a running strategy is ignored (it reset ProcessingOrder / tempId of an order in flight and
  started a second MT5 worker); the grid *Run* and Telegram *Start* / `/run` check the status too.
- OneLeg: a fill releases the instrument only after the order is in `lstOpenedOrders` (one signal could open two).
- OneLeg: `CloseOrderByMarket` claims the order under its lock before sending (close-all + slow tick + manual
  close could send two closes; on FIX the second opens a reverse position).
- Load errors in OneLeg, OneLegRC, Lock, CryptoLock, BrightDuo, BrightTrio, LPooling are rethrown, so MainForm's
  failed-load guard applies (they were swallowed, and the half-loaded strategy was saved every 5 min).
- OneLeg logs `WARNING Equity protection is INACTIVE` once (30 s after start) when equity control is on and the
  account reports no equity (DXtrade).
- Market filters: candles / fast-feed watch keep running while the trade account's prices are down; the news
  filter fails closed and uses `MainForm.NewsInstance` instead of `Application.OpenForms` from feed threads;
  hours / news are evaluated only when there is a signal; MT4 "at the fast feed's price" money scaled from the
  broker's P/L (it repeated the first figure).
- Telegram: commands need both the chat and the sender in the list; backlog dropped at start (count in the
  online message), messages older than 120 s and button presses after a 90 s polling gap not executed; edited
  messages not executed; *Detect my ID* takes private chats only. `daas tg` shows read-only screens only.
- Connectors: DXtrade close-side fallback (strategies pass the closing side), DXtrade silence backoff and
  quick-close reconnect backoff, TradeLocker positions reply without a list = failed refresh, Ed25519 key-type
  check on PEM headers only, FIX TLS certificates validated (`DAAS_FIX_INSECURE_TLS=1` to opt out).
- MT4 / MT5 / FIX / GClass67 passwords DPAPI-encrypted in the registry (read back plain values from older saves).
- No forced full GCs every 5 min; MT5 tick worker waits on an event instead of `Thread.Sleep(1)`; the
  interpreted `method_13` is wrapped so a failure cannot skip the periodic save.
- Release workflow runs all five test programs before publishing.

Not changed (need a decision or something outside the code): the 44 interpreted methods and encrypted embedded
assemblies; the MT4/MT5 `LoginIdPath` / `LoginIdExPath` plain-HTTP host; update signing (needs a key pair, the
private key as a CI secret); "Auto-start with DAAS" (`MainForm.bool_0` is never set, so autorun never runs).

## Part 2 — updated MT4 / MT5 connector DLLs (after the MT5 platform update)

User supplied `Desktop\mt5api.dll` and `Desktop\MT4ServerAPI.dll` (dated 2026-11-19). Before using
them they were inspected **statically** (dnlib metadata/IL reads, nothing executed; scratch tools in
`~/scratch-daas/{dllinspect,ildump,bincompat}`, reports in `~/scratch-daas/dllreport`):

| | old (`lib/`, Feb 2026) | new |
|---|---|---|
| mt5api.dll | 451,584 B, asm 5.3677.1.2, info 5.4850.0.0 | 609,792 B, asm 5.3677.1.2, info `5.5500.0.0-wp+e55789e…` (mtapi.online, newer MT5 build support) |
| MT4ServerAPI.dll | 214,016 B, asm 4.1380.1.0 (mtapi.tech) | 231,424 B, asm **0.0.0.0, no company/product attributes** |

None are Authenticode-signed (old ones were not either). Findings:
- Only `netstandard` referenced, no P/Invoke, no native modules; no new types of capability vs the
  old DLLs (both old and new already use WebRequest, Dns, Process.Start, File I/O).
- New: mtapi.io **licence service** — MT5 "FB80" handshake (new MT5 server protocol) posts to
  `https://lic5.mtapi.io` (`MT5API.CheckLoginIdUrl` default); MT4 on newer server builds posts to
  `https://lic4.mtapi.io` (`/check|/checknew`, env `MT4_LOGINID_REST_URL[_NEW]`). Payload: ApiKey,
  broker host, account number, client/server build, session, handshake hash/pool data — **no
  password**. Responses must be signed by mtapi.io. Default ApiKey `5a5a59f3-c4a1-4150-91b0-f823427ad3ca`
  (same as in the old DLL); `Trial::check` is empty in both.
- `Environment.MachineName` (new in mt5api) only goes into the terminal identification string sent
  to the broker (`RequestTradeInfo`, like terminal64.exe). Base64 only for FB80/licence envelopes.
  Env var `MT5API_SHARE_SYMBOLS`.
- The credential-carrying `ExLogin` path (`/mt4/Connect?user=&password=`) exists in old and new and
  only runs when `ExLoginManagers/ExLoginProxies` are set — DAAS never sets them.
- DAAS (GClass28/GClass31) points `LoginIdExPath`/`LoginIdPath` at a private server
  `http://107.161.75.156:6901/6902` (inherited from the original DAAS): it receives the broker's
  login challenge bytes + ApiKey, not the password. With the new DLLs, servers on new builds use the
  mtapi.io licence service instead (FB80 / DecodeAllLicenseCheckMt4).
- Public API: removed members only `MT5API.DisconnectOnSymbolUpdate`, `RequiredMargin`,
  `UpdateAccountProfit`, one `MarketCloseWaiterAsync` ctor — none used by DAAS. Binary check: all
  188 member references of both the installed DAAS.exe (v1.1.31) and the new build resolve with the
  same signatures in the new DLLs. Constructing MT5API / QuoteClient / OrderClient (no connect) works.

Changes: `lib/mt5api.dll`, `lib/MT4ServerAPI.dll` replaced; `build.ps1` copies both to `out\` and,
with `-Deploy`, into the target (old ones kept as `<name>.bak` when different); `release.ps1` zips
`DAAS.exe` + both DLLs (the updater copies every package file); README "Updates" text. Clean rebuild
0 errors; both OneLeg tests ALL PASSED; the zip step tested in isolation (3 entries).
Not verified: a real MT4/MT5 login (needs a broker account and DAAS running) — in particular whether
mtapi's licence service accepts the default ApiKey for the user's brokers.

## User requests (verbatim intent)

1. Candle size for DiffToOpen: if DiffToOpen is smaller than the average candle size it must be
   adjusted, because trades stay open 1–2 min (not HFT).
2. Market trend: bearish / bullish / standard → buy only / sell only / both, by the strength of the
   move; the user normally uses ATR(14). Follow-up: "use a moving average indicator to detect the
   trend, needs to set dynamic high and low points, so it can smartly choose if open both or buy
   only or sell only inside a OneLeg".
3. Check that the trading time filter, news filter and everything else work correctly.
4. Trade logs: log the real P&L at the moment of opening; more logs about connections and
   disconnections of the price feed and the trade connection.
5. Keep this .md log updated.

Scope: **OneLeg** (all four strategies in the user's registry are OneLeg:
BlueGuardian-Test, pepperstonedem_cloned, Tradeify-Demo, ActivTrades; fast session `FEED`).

## Findings (before changes)

Code references are to the base commit. Strings in the source are behind `Class439.smethod_0(id)`;
to read them, `~/scratch-daas/annotate.py` makes annotated copies with the strings inlined
(scratch only, not part of the repo).

### News filter (`H.cs` MainForm `method_31` / `method_32`, `GForm35`, `GClass6`, `GClass88`)
- **N1 – news list never loaded at startup.** `method_31()` (reads `weekly_news.txt` into `list_2`)
  is never called. After every DAAS restart `list_2` is empty, so `method_32()` always returns
  false: with "Don't trade on news" (NewsAction 1) the strategy trades through news; with "Trade on
  news" (NewsAction 0, the default radio button) it never trades.
- **N2 – news options never loaded.** `GForm35` saves `gclass88_0` to `...\NewsOptions`
  (`method_0`), nothing ever loads it (`method_2`). After a restart the window is the class default
  10 s before / 10 s after (the user's saved values are 180 / 180), units seconds.
- **N3 – one "All Day" / "Tentative" event aborts the calendar load.** `GClass6.method_0` parses
  `time` with `h:mmtt`; any non-time value throws, shows a MessageBox and returns false, so every
  later event of the week is missing (the dialog still shows the ones before). Same for an impact
  value not in the `Impact` enum.
- **N4 – no refresh.** The calendar is only loaded when the user clicks Load + OK in the dialog. The
  user's `weekly_news.txt` covers 03–06 Nov 2026 (today 19 Nov).
- **N5 – matching misses indices / metals.** `method_32` matches when the instrument name contains
  the event currency. USD events never match `US30`, `NAS100`, `UsaInd`, `UsaTec`, `Usa500`,
  `GOLD`, `DE40` (EUR) etc.
- **N6 – DST.** Event times are converted UTC→local with the offset of the download moment, not of
  the event date (wrong by 1 h in a DST-change week).
- N7 – `weekly_news.txt` is read/written relative to the current directory, not the DAAS folder.
- Semantics confirmed from GForm19: NewsAction 1 = "Don't trade on news", 0 = "Trade on news"
  (trade ONLY inside news windows). The window is SecondsPrior before to SecondsAfter after the
  event (units seconds or ms per side).

### Time filter (`OneLegStrategy.CheckForOpen`)
- **T1 – 00:00 disables the filter.** It applies only when *both* start and stop are non-zero, so
  00:00–08:00 or 22:00–00:00 are ignored silently. Telegram's hint says "00:00 = off".
- Uses the PC clock (`DateTime.Now`), inclusive bounds, overnight windows handled. Only blocks new
  entries (open orders keep being managed) — correct.

### Other entry checks (`CheckForOpen`)
- **D1 – DiffLimit ignored with ReverseTrading** (the diff is negated before the check).
- `(Now - orderLastSentTime) < AllowedTradeInterval` is checked twice (harmless).
- Max spread fast/slow, min spread, TradePause, MaxDelay (slow price age), MaxErrors, offset
  warm-up, MaxAccumulatedLots, allowed direction, one order per instrument: read and look correct.

### Logs
- Strategy log has nothing when the fast feed or the slow quotes/trade connection drops or comes
  back; only the session logs (`Logs\sessions\...`) show `CONNECTION PROGRESS`.
- Open line has execution time and slippage but no P/L; close line has no P/L either.
- `cli/daaslab.py` parses: signal line `(Buy|Sell) difference X(Y) points detected on NAME[...
  Spread Fast/Slow: a/b`, opened line `exoid:N side type vol sym at px was opened ... Execution
  time: N ms. Slippage: N`, closed line `Order #N was closed at price P ... Execution time ...
  Slippage`. `_PROBLEM` counts lines with error|reject|fail|disconnect|timeout|invalid|... — new
  lines keep those formats untouched and avoid those words unless it is a real problem.

### Candles
- No candle / ATR / MA code exists. Ticks reach a strategy only while it runs (`H.cs` `method_46`),
  so candles built only inside a running strategy would need a warm-up after every start.

## Design (decisions)

### Candles (`MarketCandles`, one per instrument in `TInstrument.Market`)
- Built from the **fast feed's mid price** ((bid+ask)/2) — the reference market — on PC time
  (UTC for the period index), `CandleTimeframeSec` long (default 60 s = the 1–2 min hold).
- Empty periods create no candle; the true range of a candle that does not directly follow the
  previous one is high−low only (no weekend/feed-gap candle inflating the ATR).
- Max 600 candles kept; all indicators recomputed from them at each candle close (cheap, no
  incremental drift, a changed period applies at the next candle). A new timeframe clears them.
- **Fed while the strategy is stopped** too: `H.cs method_46` calls `OneLegStrategy.FeedIdleQuote`
  for stopped OneLeg strategies (only when a candle feature is on), so a start needs no warm-up
  while DAAS has been running with the feed connected.
- ATR = Wilder (seed = SMA of the first N TRs). MA = EMA (seed SMA) or SMA of closes.

### 1. DiffToOpen floor (`CandleDiffFactor`, 0 = off, default)
- effective DiffToOpen = max(instrument DiffToOpen, CandleDiffFactor × ATR(CandleAtrPeriod)).
- ATR converted to the instrument's units: points (ATR / 10^-Digits) or percent (ATR / close × 100).
- Until ATR exists (CandleAtrPeriod candles) the configured DiffToOpen applies.
- Applied in `CheckForOpen` (`num3`), shown in the signal line `(X)` field (the effective value) and
  `. DiffToOpen D raised to the candle size F` appended at the end; changes logged at candle close
  (only when it switches raised/not raised or moves > 10 %).

### 2. Trend filter (`TrendFilter`, default off)
- Per closed candle: dist = (close − MA) / ATR; structure from the last two swing highs/lows
  (fractals, `TrendSwingBars` each side): "up" if close > last swing high (break) or HH+HL; "down"
  if close < last swing low or LH+LL; else none.
- BULLISH (buy only): dist ≥ TrendStrengthAtr and structure up. BEARISH (sell only): mirror.
  NEUTRAL (both): anything else. Hysteresis: an existing trend holds while |dist| ≥ strength/2 and
  the structure has not turned against it.
- Warm-up (fewer than max(MA, ATR) candles): no restriction (classic behaviour), logged at start.
- Combined with the instrument's `allowedDirection` as an intersection (both must allow a side;
  manual BuyOnly + trend BEARISH = no entries). Copiers (copyFrom) apply their own filter too.
- "Strength of buy/sell volume": the feeds give no real traded volume, so strength is measured as
  the ATR-normalised distance from the MA (what the user described with ATR(14)).

### 3. Entry filters in `CheckForOpen`
- Time and news are computed first but applied after the signal is known, so a blocked signal
  is logged (`<Side> signal X points on SYM not opened: <reason>.`, max once/min per instrument and
  reason). Same behaviour as before: a blocked master still returns before the copier loop.
- Trading hours: active when start ≠ stop (both 00:00 = off; also 09:00–09:00 = off). Inclusive
  bounds, overnight windows, PC clock (`ClockSource` test seam).
- News: `EntryNewsBlock` asks the main window (`NewsEventNow`) with the instrument name AND the
  broker symbol (`NewsNowSource` test seam).
- DiffLimit now compares the un-negated difference (D1 fix).

### 4. News (MainForm)
- `News_Init` (constructor, before autorun): loads `NewsOptions` and `weekly_news.txt` (DAAS
  folder; falls back to a file in the working directory written by older versions).
- `NewsEventNow / NewsEventNext / NewsEventCount`; `method_32` (other strategy types) delegates to
  `NewsEventNow`. Window inclusive (the old code missed the exact event second).
- Auto refresh: timer every 5 min; downloads when a strategy (any type, property
  `UseNewsFilter`) uses the filter and the list is older than 6 h (retry 30 min after a failure).
  Applies the dialog's saved filters (impact, currencies trimmed, ignore words; not "show only
  current day"), keeps the user's per-event choices (switched off / edited currency, matched by
  title + time), writes `weekly_news.txt`, logs the result to every strategy using the filter.
  Only the original URL (nfs.faireconomy.media) is used; the unused S3 mirror in GClass6 is not.
- `GClass6.Parse`: skips untimed events, unknown impact → None, UTC→local per event date,
  invariant numbers; `Download` with 20 s timeout and no message boxes; `method_0` (dialog) keeps
  its message boxes.
- `NewsMatch.Affects`: currency in the normalised name, or name prefix aliases (USD: US30, US100,
  US500, USTEC, USA*, NAS, NDX, SPX, DJ, DOW, WS30, XAU/GOLD, XAG/SILVER, WTI/USOIL/OIL/BRENT …;
  EUR: DE30/DE40/GER/DAX/EU50/STOXX/FRA40/CAC/IBEX…; GBP: UK100/FTSE; JPY: JP225/NIKKEI; AUD:
  AUS200/ASX; …). Short codes that collide (ES, NQ, YM, UK) deliberately left out.

### 5. Logs (strategy log)
- After `... was opened` (unchanged): `Order #T[SYM] P/L at open: -3.0 points = -0.30 USD (spread 2.0,
  slippage 1); at the fast feed's price +37.0 points = +3.70 USD. Balance …, equity ….`
  Points from the slow bid/ask of that moment; money via `smethod_5` on a probe copy (MT5 /
  TradeLocker / DXtrade: their price formula, not the broker's figure, which can still be 0 for a
  fresh position; MT4: broker's floating P/L); no money part when DAAS cannot value the symbol.
  "At the fast feed's price" = what the order makes if the slow price moves to the fast price
  (corrected by the instrument's offsets) — the edge actually captured after slippage.
- After every close (fill, broker/manual close, emulator): `Order #T[SYM] result: +18.0 points =
  +18.00 USD, commission -0.70, open for 1 min 15 s. Strategy P/L 17.30.`
- 1 s timer: `Connection: fast feed FEED (prices) DISCONNECTED (was connected for 2 h 14 min): no fast
  prices: no new entries. 1 open order.` / `... CONNECTED again after 12.3 s DISCONNECTED.`, the same
  for the trade account's prices and (separate) orders connection; `Connections at start: …`.
- `Prices: no price for SYM from the fast feed FEED for 30 s although it is connected. …` (fast 30 s,
  slow 60 s; text says whether MaxDelay actually blocks entries) and `... prices ... are back.`
- Filter state changes: trading hours started/ended; news window start/end per instrument; trend
  changes per instrument at candle close; DiffToOpen floor changes; start summary (hours, news
  events loaded + next event per instrument, candles/trend/DiffToOpen per instrument).
- Words: only real problems contain words that `daaslab._PROBLEM` counts (DISCONNECTED/BROKEN,
  "did not work" is used instead of "failed" for the news download).

## Changes (per file)

- `src/DAAS.Strategies.OneLeg/MarketCandles.cs` (new): candles, ATR, EMA/SMA, swings, trend.
- `src/DAAS.Strategies.OneLeg/OneLegStrategy.Market.cs` (new): settings (8), save/load, candle feed
  (running + idle), decisions, entry filters, skip/trend/diff logs, connection & price watch,
  start summary, P/L at open, close result; `InstrumentMarket` runtime state class; test seams
  `NewsNowSource`, `NewsNextSource`, `NewsCountSource`, `ClockSource`.
- `src/DAAS.Strategies.OneLeg/OneLegStrategy.cs`: `MarketLoad/MarketSave` next to Partial*;
  `MarketTimer()` in the 1 s timer; `MarketStart()` in `start()`; `MarketFastQuote` in
  `OnFastNewQuote` (before `PartialFastDue`, before copyFrom/CheckForOpen); `CheckForOpen`
  restructured (see 3.); `MarketLogOpen` after the opened lines (fill + emulator);
  `MarketLogClose` after the 4 close bookings (fill close, broker/manual close, emulator close in
  method_3, emulator close in CloseOrderByMarket).
- `src/DAAS.Strategies.OneLeg/TInstrument.cs`: field `Market` (runtime, not persisted/copied).
- `src/NewsMatch.cs` (new): `NewsHit`, `NewsMatch.Affects/Normalize`.
- `src/MainForm.News.cs` (new): News_Init, lookups, auto refresh.
- `src/H.cs`: `News_Init()` call in the constructor (try/catch like Update_Init); `method_32`
  delegates; dialog OK → `News_SavedByUser()`; `method_46` feeds stopped OneLeg strategies.
- `src/GClass6.cs`: `method_0` → `Download` + `Parse` (+ `Skipped`, `smethod_2` number parser).
- `src/GForm35.cs`: list replace under `lock(list_0)`; `weekly_news.txt` written to the DAAS folder.
- `tests/oneleg-market/` (new): fake-session test, 13 groups.

- `src/GForm19.Market.cs` (new) + 3 hook lines in `src/GForm19.cs`: "Candles & trend" box under
  "Partials" (8 controls), tool tips on the trading-hours pickers and news options.
- `src/MainForm.TelegramSettings.cs`: section `market` "🕯 Candles & trend" (`candle*`/`trend*`
  names), friendly names, `TgAlwaysPersisted` + 8 names, `TrendMaType` choices EMA/SMA, TimeSpan hint
  "start = stop (e.g. both 00:00) = no limit".
- `src/MainForm.Cli.cs` (`market` array in `show` detail), `cli/daas.py` (`daas show` prints it as
  "Entry filters"), `src/MainForm.Telegram.cs` (strategy card shows the same lines).
- `README.md` (new section + layout rows), `skills/daas-lab/SKILL.md` (new params; no-op params
  flagged), `skills/daas-setup/SKILL.md` (new section).

## Other findings (reported, NOT changed)

- OneLeg settings that are saved/shown but never read by the strategy: `MaxOrdersTotal` (UI "Max
  total orders on one instrument"; OneLeg always opens at most 1 order per instrument),
  `DealyedEntry`, `MaxSecondsToEntry`, `PreExitTolerance`, `PostExitTolerance`, `DynamicTolerance`
  (+ Enabled flags). The daas-lab skill recommended experimenting with some — now flagged there.
- Hidden SL/TP and `OrderLifeTime` exits are evaluated on slow-feed ticks (existing design); on a
  sparse slow feed a lifetime close happens at the next slow tick.
- `TradePause` waits TradePause + 1 s (`< TradePause + 1`).
- The "Trade on news" radio button (NewsAction 0) is the window default: ticking "Check news filter"
  without changing it means entries only inside news windows (now logged at start and in tooltips).
- User's current registry: all 4 OneLeg strategies have trading hours 00:00/00:00 (off) and the
  news filter off, so none of the filter bugs affected them so far.
- The installed skill copies in `~/.claude/skills/` are not updated (only the repo versions).

## Known limits / notes for the reviewer

- Candles come from the fast feed only; trend and DiffToOpen floor use closed candles (≤ one
  candle of lag). MA period max 500 (600 candles kept).
- Connection changes are polled every 1 s by the strategy timer: a sub-second flap only shows in
  the session log. Price-silence thresholds are fixed (fast 30 s, slow 60 s).
- News refresh runs on a thread-pool timer; it writes to strategy logs via reflection (`WriteLog`)
  and swaps `list_2` under `lock(list_2)` (the dialog also locks it now).
- `MarketProfitAt` relies on `GClass13.smethod_5`; for MT5/TradeLocker/DXtrade the probe has no
  ExchangeOrderId so the price formula is used instead of the broker's (possibly still 0) figure.
- Trading hours stay on the PC clock (this VPS: GMT Standard Time), as before.
- Not exercised against a real broker/feed; logic covered by fake-session tests, UI by offscreen
  render (`~/scratch-daas/render`, scratch only).

## How to verify live (demo)

1. Close DAAS, `.\build.ps1 -Deploy C:\Users\Administrator\Desktop\DAAS-clean` (keeps DAAS.exe.bak).
2. Start DAAS, open a OneLeg strategy → Settings: set *DiffToOpen at least x candles* = 1 and/or tick
   *Trend filter*; Apply; Run. The log shows `Connections at start`, `Trading hours`, `Market <sym>:
   N candles ...` (N grows while DAAS runs, even with the strategy stopped).
3. `daas show <name>` → "Entry filters" lines (trend, average candle, DiffToOpen in force, news).
4. Disconnect/reconnect the FEED session → `Connection: fast feed FEED (prices) ...` lines.
5. News: menu News → Configure news filter → Load → OK, tick *Check news filter* + *Don't trade on
   news* in a strategy → log `News filter on ... N news events loaded`, `News filter <sym>: next ...`.

## Tests

Baseline before changes: build OK (909 warnings, 0 errors); `tests/oneleg-partials` ALL PASSED.

After: `.\build.ps1` OK (0 errors); `dotnet run --project tests\oneleg-market -c Release` → 105
checks, ALL PASSED; `dotnet run --project tests\oneleg-partials -c Release` → ALL PASSED;
`python -m py_compile cli/daas.py` OK. Groups in `tests/oneleg-market`: 1 candles/gaps/TR,
2 ATR/EMA/SMA vs reference, 3 swings/trend/hysteresis/break, 4 DiffToOpen floor (points, %, off,
no candles, daaslab regex), 5 trend filter sides + manual direction + skip log, 6 trading hours
(00:00 bounds, overnight, inclusive, equal = off), 7 news filter actions + names asked, 8 NewsMatch +
calendar parsing (All Day/Tentative/unknown impact/UTC→local/"<0.3%"), 9 MainForm news window/
matching/count/ms units, 10 P/L at open + close result + daaslab regexes + emulator, 11 connection/
price/hours/news state logs, 12 settings defaults/limits/registry/clone/old config, 13 idle + running
candle feed, 14 status lines + Telegram/CLI section, choices, always-listed names.
