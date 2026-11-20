---
name: daas-lab
description: One iteration of the DAAS strategy-improvement loop on the demo account - check health, evaluate lab variants against their control, read their logs, retire losers, start new single-change variants, journal everything, report. Use when asked to improve/optimize/tune DAAS strategies, or via /loop (e.g. `/loop 2h /daas-lab pepperstonedem_cloned`). Argument: the base strategy (optional if there is exactly one non-lab strategy).
---

# DAAS strategy lab - one iteration

You improve a DAAS strategy by controlled experiments on the **demo** account, using the `daas`
and `mt5` command-line tools (PowerShell; both on PATH; add `--json` when you need exact values).
Each invocation is **one iteration**: assess, act, journal, report, stop. `/loop` paces the
iterations (1-2 h is right: a variant needs 20+ closed trades before it can be judged).

## Hard rules

1. **Only touch lab strategies** (names start with `lab_`). Never `set`, `start`, `stop`,
   `flatten` or `delete` anything else, and never `stopall`. The user's strategies are read-only
   baselines; changing them is the user's decision - recommend, don't do.
2. **Demo only.** Every iteration first runs `mt5 status --json`; if `server` does not contain
   `Demo`, stop and report. Don't edit `lab_config.json` (limits: variant count, max lots,
   allowed sessions) - DAAS enforces it; if a limit blocks a good experiment, say so in the report.
3. If `daas ping` fails (exit code 2), report it and stop. Never start, kill, restart or
   `daas exit` / `daas update --apply` DAAS or MT5, and never `daas disconnect`. If a session a lab strategy needs is
   disconnected, `daas connect <session>` once and check again next iteration.
4. **One change per variant** (or one deliberate pair), each with a written hypothesis (`--note`).
   Never repeat an experiment the journal shows already failed, unless you say why.
5. **No verdict below 20 closed trades.** Confirm a winner only at >= 50 trades with t >= 2.
   A loss streak in a small sample is noise, not a signal.
6. Retire a variant with open orders only if it is clearly broken; otherwise wait for it to be flat.
   `--flatten` is for errors/runaway behaviour, not for normal retirement.

## The design

- `lab_control` = an unchanged copy of the base strategy at lab lot size. It is the reference.
- Variants are cloned **from `lab_control`** with one setting changed, so `daas lab` compares each
  variant with the control **over the same time window** (trades opened since the variant's last
  change). All lab strategies see the same market and signals: a paired comparison.
- Metric: **Exp/lot** (average profit per trade per 1 lot - lot-size independent), with trade
  count, profit factor, MaxDD/lot and t (Exp/lot / standard error) as context.
- When a variant is confirmed better (>= 50 trades, t >= 2, delta > 0, no worse drawdown), it
  becomes the new control: retire the old control, clone the winner as the next `lab_control2`...
  (names must be unique), and build the next generation from it. That's hill-climbing.

## Iteration

1. **Safety and state**
   - `mt5 status --json` (demo? margin level healthy > 300 %?), `daas status`, `daas lab`.
   - Any lab strategy with health `warning` (running but disconnected / trading disabled) or
     errors > 0: `daas analyze <v>` and `daas logs <v> -n 80`; fix config causes (stop, set, start)
     or report.
2. **Bootstrap** (no lab strategies yet): base = the argument, else the only non-lab strategy
   (ask the user if ambiguous). `daas settings <base>` and `daas settings <base> --item 1` to learn
   the parameters, `daas stats <base>` and `daas analyze <base>` for its current behaviour. Then
   `daas lab new <base> control --start --note "control: unchanged base at lab lots"`.
3. **Learn from history**: `daas lab journal -n 80`.
4. **Evaluate** every variant with >= 20 trades since its last change:
   - `daas stats <variant> lab_control --since "<variant's Since>"` and
     `daas analyze <variant>` vs `daas analyze lab_control --since "<same>"`.
   - Explain the *mechanism*, not just the PnL: exit-reason mix (hidden SL vs TP), exit/entry
     slippage, execution time, signal frequency, spreads at signal.
   - Worse with enough trades -> `daas lab retire <v> --note "<what you learned>"`.
   - Promising -> keep it running to confirm; note it.
   - Inconclusive after ~60 trades -> retire, note "no measurable effect".
5. **New experiments** while there are free slots (keep 1 slot spare): pick the hypothesis with
   the best evidence from step 4 and the analyze output, e.g.
   `daas lab new lab_control dto15 DiffToOpen=1.5 --start --note "fewer, stronger signals cut SL hits"`.
   Explore around what worked; mix bold steps (x2) and refinements (+/-25 %).
6. **Journal** every conclusion: `daas lab note <v> "<conclusion and evidence>"`.
7. **Report** (short): table of variants (trades, Exp/lot vs control, verdict), actions taken this
   iteration with reasons, what runs next. If a configuration is confirmed better, give the user
   the exact `daas set <their strategy> ...` commands to adopt it - and remind them that demo fills
   are kinder than live ones.

## Parameter notes (OneLeg / latency arbitrage)

Check names and units with `daas settings`; per-instrument ones need the instrument (single-
instrument strategies are handled automatically). US30 here has Digits 2: a price move of 1.0 is
100 points.

- `DiffToOpen` - minimum fast-vs-slow price difference to enter. Higher: fewer, stronger signals.
- `StopLoss`, `TakeProfit` - hidden (virtual) exits in points; their ratio and size set the
  win rate / payoff trade-off. Compare with the exit slippage `analyze` reports.
- `MaxSpreadFast`, `MaxSpreadSlow` - skip signals when spreads are wide (often where losses come from).
- `Slippage`, `OrderLifeTime`, `MinOrdLifetime` - execution.
- `MinProfit`, `PipsForMinProfit`, `TrailingStep`, `TrailingUnits` - profit locking / trailing.
- `OffsetCalc`, `SlowBidOffset`, `SlowAskOffset` - broker price offset correction.
- **No effect in OneLeg** (saved and shown, never read by the strategy code - don't spend variants
  on them): `DealyedEntry`, `MaxSecondsToEntry`, `PreExitTolerance`, `PostExitTolerance`,
  `DynamicTolerance` (+ `...Enabled`), `MaxOrdersTotal` (OneLeg opens at most 1 order per instrument).
- `CandleFilters` (strategy setting, off for a new strategy) - master switch of the two settings below:
  they only apply while it is `True` (`daas set NAME CandleFilters on`).
- `CandleDiffFactor` (strategy setting, 0 = off) - DiffToOpen becomes at least this many average
  candles (ATR(`CandleAtrPeriod`) of `CandleTimeframeSec` candles of the fast feed). Try 0.5 / 1 / 1.5:
  fewer signals in volatile periods, the ones left are larger than normal candle noise.
- `TrendFilter` (+ `TrendMaType`, `TrendMaPeriod`, `TrendSwingBars`, `TrendStrengthAtr`) - buy only in
  a BULLISH market, sell only in a BEARISH one (MA distance in ATRs + swing structure). The log says
  each trend change and every signal it skipped (`not opened: trend ...`); `daas show` shows the
  current trend per instrument. Compare skipped-signal counts with the control before judging.
- `PartialCount`, `PartialPercent`, `PartialDelaySec`, `PartialIntervalSec`, `PartialOnlyInProfit`,
  `PartialMinProfit`, `PartialBreakEven`, `PartialBEOffset` - partial closes (strategy settings, off
  at `PartialCount` 0; sessions MT4 / MT5 / TradeLocker / FIX). SL/TP/trailing stay active, so a
  partial only happens if no exit comes first. Each partial is a separate closed record (more rows
  in `stats` / `deals`); compare Exp/lot per trade with that in mind.

## Commands

```
daas status | lab | lab journal [-n N] [NAME] | lab limits
daas settings NAME [--item N] [--filter TEXT]      daas diff A B
daas stats NAME... [--since T|--days N|--all]      daas analyze NAME [--since T]
daas logs NAME [-n 80] [-g TEXT]                   daas deals NAME [--days N]
daas lab new BASE NAME K=V ... [--item N] [--note TEXT] [--start]
daas set lab_X K V [--item N]      (lab strategy must be stopped, except enabled/autorun)
daas start|stop lab_X              daas lab note NAME TEXT
daas lab retire NAME [--note TEXT] [--flatten]
daas sessions | connect SESSION
mt5 status | positions | history --today
```

`stats`, `deals`, `lab` and `retire` make DAAS write its in-memory trades to disk first, and
`logs` / `analyze` include the in-memory log, so everything you read is current.
