"""Price scans for `daas scan`: is a symbol arbitrable between a fast feed and a slow broker?

DAAS records both sessions' bid/ask (src/PriceRecorder.cs) to Scans\\<scan>\\<symbol>.csv, rows
"ms;F|S;bid;ask" (ms = epoch milliseconds when the quote reached DAAS). Per symbol the report:

1. spread      median slow (broker) spread in points over the recording
2. DiffToOpen  spread x the multiplier you give (200% of a 200-point spread = 400)
3. signals     OneLeg's difference (Standard method, points, slow spread included):
                 buy  = ((fastAsk - slowAsk) - its average) / point - slow spread
                 sell = ((slowBid - fastBid) - its average) / point - slow spread
               the average being OneLeg's offset (mean of one sample per second over `window` s);
               a fast quote with a difference above DiffToOpen opens one paper position (one at a time)
4. gross       that position at the broker's prices of the moment: buy at its ask, sell at its bid,
               closed at the other side `hold` seconds later (spread included, no slippage)
5. real fills  slippage and fill time of the real trades of the strategies on the slow session
               (their logs), per symbol: net = gross - average entry slippage - average exit slippage
6. latency     how long each gap stays above the spread vs the real fill time
7. verdict     ARBITRABLE / NOT ARBITRABLE / UNKNOWN, with the reason
"""
import bisect
import csv
import json
import math
import os
import re
from collections import deque

MIN_SIGNALS = 10        # signals needed for ARBITRABLE
MIN_REAL_TRADES = 5     # real fills needed to trust the slippage
MIN_MINUTES = 60        # a recording this long with too few signals means "too rare", shorter "not enough data"
GAP_LOOK_MS = 5000      # how far a gap's life is followed


def scans_dir(home):
    return os.path.join(home, "Scans")


def list_scans(home):
    """Scan folders, oldest first, each with its scan.json."""
    root = scans_dir(home)
    if not os.path.isdir(root):
        return []
    out = []
    for name in sorted(os.listdir(root)):
        meta = os.path.join(root, name, "scan.json")
        if os.path.isfile(meta):
            try:
                with open(meta, encoding="utf-8-sig") as f:
                    m = json.load(f)
            except (OSError, ValueError):
                continue
            m["name"] = name
            m["path"] = os.path.join(root, name)
            out.append(m)
    return out


def read_pair(path):
    """(fast, slow, decimals): time-ordered (ms, bid, ask) lists and the most decimals a slow price had."""
    fast, slow = [], []
    decimals = 0
    with open(path, encoding="utf-8-sig", newline="") as f:
        r = csv.reader(f, delimiter=";")
        next(r, None)
        for row in r:
            if len(row) != 4:
                continue
            try:
                q = (float(row[0]), float(row[2]), float(row[3]))
            except ValueError:
                continue
            if row[1] == "F":
                fast.append(q)
            else:
                slow.append(q)
                for v in (row[2], row[3]):
                    if "." in v:
                        decimals = max(decimals, len(v) - v.index(".") - 1)
    fast.sort(key=lambda q: q[0])
    slow.sort(key=lambda q: q[0])
    return fast, slow, min(decimals, 8)


def median(xs):
    xs = sorted(xs)
    n = len(xs)
    if n == 0:
        return None
    return xs[n // 2] if n % 2 else (xs[n // 2 - 1] + xs[n // 2]) / 2.0


def mean(xs):
    return sum(xs) / len(xs) if xs else None


class Quotes:
    """The quote in force at any time (the last one at or before it)."""

    def __init__(self, quotes):
        self.q = quotes
        self.t = [x[0] for x in quotes]

    def at(self, ms):
        i = bisect.bisect_right(self.t, ms) - 1
        return self.q[i] if i >= 0 else None


def offsets(fast, slow, window_s):
    """Per second: (ms, mean buy gap, mean sell gap) over the trailing window, once it is full."""
    if not fast or not slow:
        return []
    start = max(fast[0][0], slow[0][0])
    end = min(fast[-1][0], slow[-1][0])
    f, s = Quotes(fast), Quotes(slow)
    buy, sell = deque(), deque()
    sb = ss = 0.0
    out = []
    t = start
    while t <= end:
        a, b = f.at(t), s.at(t)
        if a and b:
            buy.append(a[2] - b[2])
            sell.append(b[1] - a[1])
            sb += buy[-1]
            ss += sell[-1]
            if len(buy) > window_s:
                sb -= buy.popleft()
                ss -= sell.popleft()
            if len(buy) >= window_s:
                out.append((t, sb / len(buy), ss / len(sell)))
        t += 1000.0
    return out


def differences(fq, sq, avg_buy, avg_sell, point):
    """OneLeg's (buy, sell) difference in points for one fast and one slow quote."""
    spread = (sq[2] - sq[1]) / point
    return (((fq[2] - sq[2]) - avg_buy) / point - spread,
            ((sq[1] - fq[1]) - avg_sell) / point - spread)


def gap_life(events, i0, side, avg_buy, avg_sell, point):
    """ms from the signal until its difference is no longer above zero (the gap stopped paying the
    spread), following both feeds; GAP_LOOK_MS when it is still open by then."""
    t0 = events[i0][0]
    fq = sq = None
    for j in range(i0, -1, -1):           # the quotes in force at the signal
        if fq is None and events[j][1] == "F":
            fq = events[j][2]
        if sq is None and events[j][1] == "S":
            sq = events[j][2]
        if fq and sq:
            break
    for j in range(i0 + 1, len(events)):
        t, who, q = events[j]
        if t - t0 >= GAP_LOOK_MS:
            break
        if who == "F":
            fq = q
        else:
            sq = q
        d = differences(fq, sq, avg_buy, avg_sell, point)[0 if side == 1 else 1]
        if d <= 0:
            return t - t0
    return GAP_LOOK_MS


def paper_trades(fast, slow, offs, point, diff_to_open, hold_s):
    """One paper position at a time; list of dicts (ms, side, diff, gross points, gap life ms)."""
    s = Quotes(slow)
    off_t = [o[0] for o in offs]
    events = sorted([(q[0], "F", q) for q in fast] + [(q[0], "S", q) for q in slow], key=lambda e: e[0])
    trades = []
    busy_until = -1.0
    end = slow[-1][0]
    hold_ms = hold_s * 1000.0
    sq = None
    for i, (ms, who, q) in enumerate(events):
        if who == "S":
            sq = q
            continue
        if ms < busy_until or sq is None:
            continue
        k = bisect.bisect_right(off_t, ms) - 1
        if k < 0:
            continue
        _, avg_buy, avg_sell = offs[k]
        buy_diff, sell_diff = differences(q, sq, avg_buy, avg_sell, point)
        if buy_diff > diff_to_open:
            side, diff = 1, buy_diff
        elif sell_diff > diff_to_open:
            side, diff = -1, sell_diff
        else:
            continue
        if ms + hold_ms > end:
            break
        out = s.at(ms + hold_ms)
        gross = (out[1] - sq[2]) / point if side == 1 else (sq[1] - out[2]) / point
        trades.append(dict(ms=ms, side=side, diff=diff, gross=gross,
                           gap_ms=gap_life(events, i, side, avg_buy, avg_sell, point)))
        busy_until = ms + hold_ms
    return trades


# --------------------------------------------------------------------------- real fills (strategy logs)

_OPENED = re.compile(r"exoid:(\d+) (buy|sell) \w+ \d+(?:\.\d+)? (\S+) at \d+(?:\.\d+)? was opened"
                     r".*?Execution time:\s*(\d+) ms\.\s*Slippage:\s*(-?\d+(?:\.\d+)?)", re.I)
_CLOSED = re.compile(r"Order #(\d+) was closed at price \d+(?:\.\d+)?.*?Execution time:\s*(\d+) ms\.\s*"
                     r"Slippage:\s*(-?\d+(?:\.\d+)?)", re.I)


def real_fills(rows, digits_by_symbol):
    """From strategy log rows (datetime, text): {broker symbol: {"entries": [(ms, slippage price)],
    "exits": [...]}}. OneLeg logs slippage in points of the instrument's Digits (positive = worse)."""
    out = {}
    symbol_of = {}
    for _, text in rows:
        m = _OPENED.search(text)
        if m:
            sym = m.group(3)
            symbol_of[m.group(1)] = sym
            pt = 10.0 ** -digits_by_symbol.get(sym.upper(), 2)
            out.setdefault(sym.upper(), dict(entries=[], exits=[]))["entries"].append((int(m.group(4)), float(m.group(5)) * pt))
            continue
        m = _CLOSED.search(text)
        if m and m.group(1) in symbol_of:
            sym = symbol_of[m.group(1)]
            pt = 10.0 ** -digits_by_symbol.get(sym.upper(), 2)
            out.setdefault(sym.upper(), dict(entries=[], exits=[]))["exits"].append((int(m.group(2)), float(m.group(3)) * pt))
    return out


# --------------------------------------------------------------------------- one symbol

def analyze_pair(path, digits, multiplier, hold_s, window_s, fills):
    """Everything the report shows for one symbol. `fills`: real_fills() entry for it, or None."""
    fast, slow, decimals = read_pair(path)
    res = dict(fast_quotes=len(fast), slow_quotes=len(slow))
    if len(fast) < 2 or len(slow) < 2:
        res.update(verdict="NO PRICES", reason="no prices from %s (market closed, or not priced)"
                   % ("the fast session" if len(fast) < 2 else "the broker"))
        return res
    if digits is None or digits < 0:
        digits = decimals
    point = 10.0 ** -digits
    start = max(fast[0][0], slow[0][0])
    end = min(fast[-1][0], slow[-1][0])
    minutes = max(0.0, end - start) / 60000.0
    spreads = sorted((q[2] - q[1]) / point for q in slow)
    spread = median(spreads)
    res.update(digits=digits, minutes=minutes, spread=spread,
               spread_p90=spreads[min(len(spreads) - 1, int(len(spreads) * 0.9))],
               fast_spread=median([(q[2] - q[1]) / point for q in fast]),
               fast_per_min=len(fast) / max(1e-9, minutes), slow_per_min=len(slow) / max(1e-9, minutes))
    diff_to_open = max(1, int(round(spread * multiplier / 100.0)))
    res["diff_to_open"] = diff_to_open
    offs = offsets(fast, slow, window_s)
    if not offs:
        res.update(verdict="NO PRICES", reason="recording shorter than the %d s offset window" % window_s)
        return res
    trades = paper_trades(fast, slow, offs, point, diff_to_open, hold_s)
    n = len(trades)
    res.update(signals=n, per_hour=n / (minutes / 60.0) if minutes > 0 else 0.0,
               gross=mean([t["gross"] for t in trades]),
               gap_ms=median([t["gap_ms"] for t in trades]))

    entries = (fills or {}).get("entries", [])
    exits = (fills or {}).get("exits", [])
    res["real_trades"] = len(entries)
    if entries:
        res["fill_ms"] = median([e[0] for e in entries])
        res["entry_slip"] = mean([e[1] for e in entries]) / point
        res["entry_slip_median"] = median([e[1] for e in entries]) / point
    if exits:
        res["exit_slip"] = mean([e[1] for e in exits]) / point
    slip = (res.get("entry_slip") or 0.0) + (res.get("exit_slip") or 0.0)
    if entries:
        res["slippage"] = slip
        nets = [t["gross"] - slip for t in trades]
        res["net"] = mean(nets)
        res["net_per_hour"] = sum(nets) / (minutes / 60.0) if minutes > 0 else 0.0
        if n > 1:
            sd = math.sqrt(sum((x - res["net"]) ** 2 for x in nets) / (n - 1))
            res["t_stat"] = res["net"] / (sd / math.sqrt(n)) if sd > 0 else None
        res["late_share"] = (100.0 * sum(1 for t in trades if t["gap_ms"] < res["fill_ms"]) / n) if n else None

    verdict_for(res, hold_s)
    return res


def verdict_for(r, hold_s):
    n = r["signals"]
    gross = r.get("gross")
    if n < MIN_SIGNALS:
        if r["minutes"] >= MIN_MINUTES:
            r.update(verdict="NOT ARBITRABLE",
                     reason="too rare: the gap went above DiffToOpen %d only %d time(s) in %.0f min"
                            % (r["diff_to_open"], n, r["minutes"]))
        else:
            r.update(verdict="NOT ENOUGH DATA",
                     reason="%d signal(s) in %.0f min; record at least %d min (or try a lower multiplier)"
                            % (n, r["minutes"], MIN_MINUTES))
        return
    if gross is not None and gross <= 0:
        r.update(verdict="NOT ARBITRABLE",
                 reason="even without slippage a trade makes %.0f points on average (%d signals): "
                        "the broker's price does not follow the feed's gap within %g s" % (gross, n, hold_s))
        return
    if r["real_trades"] < MIN_REAL_TRADES:
        r.update(verdict="UNKNOWN",
                 reason="%d real trade(s) on this broker, %d needed to know the slippage; before slippage a trade "
                        "makes %.0f points, so it is arbitrable only if slippage (entry + exit) stays under that"
                        % (r["real_trades"], MIN_REAL_TRADES, gross))
        return
    net, slip, late = r["net"], r["slippage"], r.get("late_share") or 0.0
    timing = "gap lasts ~%.0f ms, real fills take ~%.0f ms" % (r["gap_ms"], r["fill_ms"])
    if late >= 50:
        # Real slippage is measured from the price at the order, so it already holds what the delay costs.
        lat = timing + ": %.0f%% of gaps close before the fill" % late
        lat_ok = lat + " (the real slippage %.0f already includes what that costs)" % slip
    else:
        lat = lat_ok = timing + ": the broker is fast enough for %.0f%% of gaps" % (100 - late)
    if net <= 0:
        why = "slippage %.0f (entry + exit, real) eats the %.0f points a trade makes" % (slip, gross)
        if late >= 50:
            why = lat + "; " + why
        r.update(verdict="NOT ARBITRABLE", reason=why)
        return
    t = r.get("t_stat")
    if (t or 0) >= 2:
        r.update(verdict="ARBITRABLE", reason="+%.0f points per trade after real slippage %.0f; %s" % (net, slip, lat_ok))
    else:
        r.update(verdict="PROBABLY", reason="+%.0f points per trade after real slippage %.0f, but trades vary too much "
                                            "to be sure (t %.1f, needs 2): record longer to confirm" % (net, slip, t or 0))
