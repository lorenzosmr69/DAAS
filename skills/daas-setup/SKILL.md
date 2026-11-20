---
name: daas-setup
description: Create or change DAAS strategy setups from a plain-language description - pick the built-in strategy type, sessions, instruments and settings, write a reviewable setup file, create the strategy (as a lab strategy unless told otherwise), verify it and explain every choice. Use when asked to set up / configure / build / create a DAAS strategy, add or remove instruments, or copy / export / import a setup.
---

# DAAS strategy setup

DAAS has a fixed set of built-in strategy **types** (`daas types`). A **setup** is a configured
instance of one: its sessions (price feed / trading accounts), its instruments (symbols, pairs or
rings) and its settings. You build setups with the `daas` CLI (PowerShell, on PATH). You do **not**
write new trading logic - if a request needs logic no type has, say so plainly.

## Rules

1. **Lab by default.** Create with `--lab` (name gets `lab_`; DAAS enforces lot cap, allowed
   sessions, variant count). Create an ordinary (non-lab) strategy only when the user explicitly
   asks for one - its lots are then not capped, so confirm sizes with them.
2. **Never touch existing strategies** (settings, instruments, start/stop, delete) unless the user
   explicitly asks; then show what will change and get a yes first.
3. **Created strategies are stopped.** Start a lab strategy only if asked; start a non-lab one only
   after the user confirms the final review.
4. **Verify, don't guess.** Symbols must exist in the sessions (`daas symbols`); setting names,
   units and defaults come from `daas settings`, not memory. Prices are in **points**: with
   Digits 2, a 1.0 price move is 100 points.
5. Prefer an existing working strategy as the template (`daas export`) over a blank one.

## Strategy types

Session roles: a **Fast** session is the leading price feed (it only provides prices); **Slow** /
numbered sessions are trading accounts. A strategy only gets prices for symbols in its sessions'
symbol lists; mapping/suffix settings translate names between brokers.

| Type | What it is | Sessions | Instrument symbols |
|---|---|---|---|
| OneLeg | Latency arbitrage: trades at one broker when its price lags the fast feed by more than `DiffToOpen`. Optional partial closes (strategy setting `PartialCount` > 0, see below) | Fast, Slow | `Name` |
| OneLegRC | OneLeg variant (`OneLegMartingale` code: adds recovery sizing - read its settings) | Fast, Slow | `Name` |
| Lock, LockCL, LockCL2, LockCL3 | Lock arbitrage: opposite positions at two accounts against a fast feed; `--single` = one account; variants differ in closing logic | Fast, Slow1, Slow2 | `Name` |
| CryptoLock | Lock arbitrage with a different symbol name per leg | Fast, Slow1, Slow2 | `Name1`, `Name2` |
| Hedge, HybridHedge, HybridHedgeCL | Two-account hedge arbitrage on pairs, with a fast feed | FXSession1, FXSession2, Fast | `SymbolNameOn1`, `SymbolNameOn2`, `FastSymbolName` |
| Statistical | Statistical arbitrage between two instruments; `--single` = one account | Slow1, Slow2 | `Name1`, `Name2` |
| Triangular | Triangular arbitrage over three symbols per ring; new rings start disabled | Slow1-3 (`--single`: one) | `Symbol1`-`Symbol3` |
| LPooling, BrightDuo, BrightTrio | Multi-account variants with a fast feed + 2 (Trio: 3) trading sessions | Fast, Slow1-2(3) | `Name` |
| MultiHedge | Hedge across many session combinations | - | app only (CLI can't add its pairs) |

Descriptions of OneLegRC, the Lock variants, LPooling and BrightDuo/Trio are inferred from their
code structure: read `daas settings` of a fresh instance and say what you could confirm.
`ProfitTrailing` exists only as a name - it is not implemented.

### OneLeg partial closes (strategy settings)

`PartialCount` (0 = off, the default), `PartialPercent` (% of the initial lot per partial),
`PartialDelaySec` (first partial after opening), `PartialIntervalSec` (between partials),
`PartialOnlyInProfit` + `PartialMinProfit` (points; waits until reached), `PartialBreakEven` +
`PartialBEOffset` (hidden S/L to open price + offset after the first partial). These are
strategy settings, not instrument settings (`daas settings NAME`, section "Partial closes").

- Hidden SL/TP, trailing, min profit and the instrument's `OrderLifeTime` are **not** suspended:
  if one of them is due before a partial, it closes the whole order and the partial does not
  happen. `OrderLifeTime` (default 60 s) counts from the opening, so `PartialDelaySec` has to be
  shorter than it. After the partials, the rest keeps the normal exits.
- Trade sessions: MT4, MT5, TradeLocker, FIX (on FIX a partial is an opposite-side market order;
  check it on a hedging account first). Other sessions: logged once, no partials.
- A partial smaller than the symbol's minimum lot (after rounding **down** to the lot step) is
  skipped and partials stop for that order (logged once): `0.01` lots at 50 % gets no partial. It is
  never rounded up and never becomes a full close. A partial as large as the remaining volume (for
  example the second of two 50 %) closes the order normally. When the broker's lot rules are not
  known (FIX, rules not loaded yet) a lot step of 0.01 is assumed.
- A refused partial is retried (one try per second) up to 3 times per order, then that order gets
  no more partials; refusals do not count towards `MaxErrors`.
- Each partial is its own record in the closed-orders history, so `daas stats` / `daas deals`
  count it as a trade of its own.
- Example strategy settings: `"settings": { "PartialCount": "1", "PartialPercent": "50", "PartialDelaySec": "10" }`
  (top-level `settings`, not an item).

### OneLeg candles & trend, trading hours, news (strategy settings)

Candles of the fast feed's mid price per instrument, `CandleTimeframeSec` long (default 60 — about
the time a trade is held), built also while the strategy is stopped.

- `CandleFilters` (off by default): the *Use candles & trend* checkbox. `CandleDiffFactor` and `TrendFilter`
  below only apply while it is `True`; no candles are built while it is off.
- `CandleDiffFactor` (0 = off, the default): DiffToOpen is at least this many average candles
  (ATR(`CandleAtrPeriod`, default 14)); the instrument's `DiffToOpen` stays the minimum. Until
  `CandleAtrPeriod` candles exist the configured DiffToOpen applies.
- `TrendFilter` (off by default): BULLISH = buy only, BEARISH = sell only, NEUTRAL = both, combined
  with each instrument's `allowedDirection` (both must allow a side). BULLISH needs the close at least
  `TrendStrengthAtr` ATRs (default 0.5) above the `TrendMaType` (EMA/SMA) `TrendMaPeriod` (50) and a
  rising structure (higher swing highs and lows, swings confirmed by `TrendSwingBars` (3) candles each
  side, or a close above the last swing high); BEARISH mirrored. No restriction until
  max(`TrendMaPeriod`, `CandleAtrPeriod`) candles exist.
- `TimeToStartTrade` / `TimeToStopTrade`: PC clock; start = stop (e.g. both 00:00) = no limit;
  00:00 works as a bound (00:00-08:00, 22:00-00:00). Only new entries are limited.
- `UseNewsFilter` + `NewsAction`: 1 = don't trade on news, **0 = trade ONLY on news** (the window
  default). Events: menu News > Configure news filter (window seconds before / after, currencies,
  impact); loaded at DAAS start and downloaded again every 6 h while a strategy uses the filter. A
  USD event also pauses US indices, gold, silver and oil; EUR: DAX/DE40/EU50/CAC...; GBP: UK100; JPY:
  JP225; AUD: AUS200.
- Not used by OneLeg (saved only): `MaxOrdersTotal`, `DealyedEntry`, `MaxSecondsToEntry`,
  `PreExitTolerance`, `PostExitTolerance`, `DynamicTolerance`.
- Example: `"settings": { "CandleFilters": "True", "CandleDiffFactor": "1", "TrendFilter": "True", "CandleTimeframeSec": "60" }`.

## Known pitfalls (verified)

- **A session only streams the symbols in its own symbol list** - e.g. `Pepper` currently lists
  only `US30`. `daas symbols <session>` shows the list; a symbol that is missing must be added to
  that session in the app (session settings) - the CLI can't, and the strategy would silently get
  no prices. `add-item` warns about this; treat the warning as a blocker unless a mapping/suffix
  explains it.
- **New instruments default to 0.01 lots**, below many brokers' minimum (US30 at Pepperstone:
  0.1). Always set the lot size explicitly; for the MT5 account check minimum and step with
  `mt5 quote <symbol>` (Min lot / Step columns), since DAAS often reports no min/max.
- **Triangular rings start disabled** - set the ring's enabled setting on with `--item N`.
- A Hedge pair needs its sessions set **before** the pair is added, so the symbols can be checked.

## Workflow

1. **Understand** what the user wants (market, symbols, feed vs broker, size, risk). Ask only
   what you cannot resolve from the tools.
2. **Inventory**
   - `daas types`, `daas sessions` (which are connected; balances)
   - `daas symbols <session> -f <text>` for every session involved - exact symbol names, digits,
     min/max order size, live prices
   - `daas status`; for a similar existing strategy: `daas export <it>` as a starting point
3. **Write the setup file** `<DAAS folder>\Setups\<name>.json` (`daas ping` shows the folder):
   ```json
   {
     "type": "OneLeg",
     "name": "us30_feed_pepper",
     "single": false,
     "settings": { "FastSessionName": "FEED", "SlowSessionName": "Pepper" },
     "items": [
       { "symbols": ["US30"], "settings": { "Lots": "0.1", "DiffToOpen": "1.5", "StopLoss": "2000", "TakeProfit": "2000" } }
     ]
   }
   ```
   Only list settings you deliberately set; everything else keeps the type's defaults (or the
   template's, when you started from an export). `symbols` follow the type's order (table above).
   Values are text as `daas set` takes them: numbers, `on`/`off`, times `08:30`, enum names.
4. **Review with the user** before creating anything non-lab: a short table of each choice and
   why (type, sessions, symbols, size, entry/exit, risk limits), plus what you left at default.
5. **Create**: `daas apply <file> --lab` (or without `--lab` when asked). Read every warning and
   error it prints: unknown symbol, refused setting, lab cap. Fix the file and re-apply under a
   new name, or fix in place with `daas set` / `daas add-item` / `daas remove-item` (strategy stopped).
6. **Verify**: `daas settings <name>` and `daas settings <name> --item N`; `daas diff <template> <name>`
   when you used a template; `daas show <name>`.
7. **Start** only as allowed by the rules: `daas start <name>`; then `daas status` (health ok?
   connected?) and `daas logs <name> -n 30` after a minute.
8. **Report**: what was created (name, type, sessions, instruments, key settings), anything
   unverified, how to start it, and that `/daas-lab` can tune it from here (it becomes the base
   for `lab_control`).

## Step-by-step commands (instead of a file)

```
daas create TYPE NAME [--single] [--lab]
daas set NAME FastSessionName FEED            (session settings first)
daas add-item NAME SYMBOL... [--label L] [--set Lots=0.1 --set DiffToOpen=1.5]
daas set NAME SETTING VALUE --item N          (per-instrument settings)
daas remove-item NAME ITEM
daas export NAME -o file.json                 daas apply file.json [--name N] [--lab]
```

`daas create`/`add-item`/`remove-item`/`apply` work only on stopped strategies; `remove-item`
also needs the strategy flat. Deleting is lab-only (`daas lab retire` / `daas delete`); ordinary
strategies are deleted in the app.
