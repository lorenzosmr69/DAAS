"""Price scans for `daas scan`: is a symbol arbitrable between a fast feed and a slow broker?

DAAS records both sessions' bid/ask (src/PriceRecorder.cs) to Scans\\<scan>\\<symbol>.csv, rows
"ms;F|S;bid;ask" (ms = epoch milliseconds when the quote reached DAAS). This module replays them the
way OneLeg trades (Standard method, points, spread included):

    buy  difference = ((fastAsk - slowAsk) - average of it) / point - slow spread
    sell difference = ((slowBid - fastBid) - average of it) / point - slow spread

The average is OneLeg's offset; here it is the mean of one sample per second over the last `window`
seconds. A fast quote whose difference is above the threshold is a signal. Each signal is traded on
paper at the slow broker's price `delay` ms later (buy at its ask, sell at its bid) and closed at the
opposite side `hold` seconds after that, one position per symbol at a time. "Instant" is the same
trade without the delay: the gap between the two shows what the broker's fill time costs.
"""
import bisect
import csv
import json
import math
import os
from collections import deque

LAG_STEP_MS = 50
LAG_MAX_MS = 2000
LAG_RETURN_MS = 250
SPREAD_MULTIPLES = (0.5, 1, 2, 3, 5)
MIN_SIGNALS = 10


def scans_dir(home):
    return os.path.join(home, "Scans")


def list_scans(home):
    """Scan folders, oldest first, with their scan.json."""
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
    """(fast, slow): lists of (ms, bid, ask), time-ordered."""
    fast, slow = [], []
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
            (fast if row[1] == "F" else slow).append(q)
    fast.sort(key=lambda q: q[0])
    slow.sort(key=lambda q: q[0])
    return fast, slow


def median(xs):
    xs = sorted(xs)
    n = len(xs)
    if n == 0:
        return None
    return xs[n // 2] if n % 2 else (xs[n // 2 - 1] + xs[n // 2]) / 2.0


class Slow:
    """The slow quote in force at any time (the last one at or before it)."""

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
    s = Slow(slow)
    fi = 0
    cur_f = None
    buy, sell = deque(), deque()
    sb = ss = 0.0
    out = []
    t = start
    while t <= end:
        while fi < len(fast) and fast[fi][0] <= t:
            cur_f = fast[fi]
            fi += 1
        q = s.at(t)
        if cur_f and q:
            g_buy = cur_f[2] - q[2]
            g_sell = q[1] - cur_f[1]
            buy.append(g_buy)
            sell.append(g_sell)
            sb += g_buy
            ss += g_sell
            if len(buy) > window_s:
                sb -= buy.popleft()
                ss -= sell.popleft()
            if len(buy) >= window_s:
                out.append((t, sb / len(buy), ss / len(sell)))
        t += 1000.0
    return out


def simulate(fast, slow, offs, point, threshold, delay_ms, hold_s):
    """Paper trades for one threshold: list of dicts (side, net, instant, delay_cost)."""
    s = Slow(slow)
    off_t = [o[0] for o in offs]
    trades = []
    busy_until = -1.0
    end = slow[-1][0]
    hold_ms = hold_s * 1000.0
    for ms, fbid, fask in fast:
        if ms < busy_until:
            continue
        i = bisect.bisect_right(off_t, ms) - 1
        if i < 0:
            continue
        q = s.at(ms)
        if not q:
            continue
        _, sbid, sask = q
        spread = (sask - sbid) / point
        _, avg_buy, avg_sell = offs[i]
        buy_diff = ((fask - sask) - avg_buy) / point - spread
        sell_diff = ((sbid - fbid) - avg_sell) / point - spread
        if buy_diff > threshold:
            side = 1
        elif sell_diff > threshold:
            side = -1
        else:
            continue
        t_in = ms + delay_ms
        t_out = t_in + hold_ms
        if t_out > end:
            break
        qi, qo, q0, q0o = s.at(t_in), s.at(t_out), q, s.at(ms + hold_ms)
        if side == 1:
            net = (qo[1] - qi[2]) / point
            instant = (q0o[1] - q0[2]) / point
            delay_cost = (qi[2] - q0[2]) / point
        else:
            net = (qi[1] - qo[2]) / point
            instant = (q0[1] - q0o[2]) / point
            delay_cost = (q0[1] - qi[1]) / point
        trades.append(dict(ms=ms, side=side, diff=buy_diff if side == 1 else sell_diff,
                           net=net, instant=instant, delay_cost=delay_cost))
        busy_until = t_out
    return trades


def summarize(trades, hours):
    n = len(trades)
    if n == 0:
        return dict(signals=0, per_hour=0.0, win_rate=None, avg_net=None, avg_instant=None,
                    avg_delay_cost=None, net_per_hour=0.0, t_stat=None)
    nets = [t["net"] for t in trades]
    avg = sum(nets) / n
    sd = math.sqrt(sum((x - avg) ** 2 for x in nets) / (n - 1)) if n > 1 else 0.0
    return dict(signals=n, per_hour=n / hours if hours > 0 else 0.0,
                win_rate=100.0 * sum(1 for x in nets if x > 0) / n,
                avg_net=avg, avg_instant=sum(t["instant"] for t in trades) / n,
                avg_delay_cost=sum(t["delay_cost"] for t in trades) / n,
                net_per_hour=sum(nets) / hours if hours > 0 else 0.0,
                t_stat=(avg / (sd / math.sqrt(n))) if n > 1 and sd > 0 else None)


def lag(fast, slow, point):
    """(ms, correlation): how long the slow mid takes to follow the fast mid's moves."""
    if len(fast) < 50 or len(slow) < 50:
        return None, None
    start = max(fast[0][0], slow[0][0])
    end = min(fast[-1][0], slow[-1][0])
    if end - start < 60000:
        return None, None
    s = Slow(slow)
    f = Slow(fast)
    grid = []
    t = start
    while t <= end:
        a, b = f.at(t), s.at(t)
        grid.append(((a[1] + a[2]) / 2.0 / point, (b[1] + b[2]) / 2.0 / point))
        t += LAG_STEP_MS
    k = LAG_RETURN_MS // LAG_STEP_MS
    rf = [grid[i + k][0] - grid[i][0] for i in range(len(grid) - k)]
    rs = [grid[i + k][1] - grid[i][1] for i in range(len(grid) - k)]
    best = (None, None)
    for shift in range(0, LAG_MAX_MS // LAG_STEP_MS + 1):
        x = rf[:len(rf) - shift] if shift else rf
        y = rs[shift:]
        c = corr(x, y)
        if c is not None and (best[1] is None or c > best[1]):
            best = (shift * LAG_STEP_MS, c)
    return best


def corr(x, y):
    n = len(x)
    if n < 10:
        return None
    mx, my = sum(x) / n, sum(y) / n
    sxy = sxx = syy = 0.0
    for a, b in zip(x, y):
        da, db = a - mx, b - my
        sxy += da * db
        sxx += da * da
        syy += db * db
    if sxx == 0 or syy == 0:
        return None
    return sxy / math.sqrt(sxx * syy)


def verdict(s):
    if s["signals"] < 3:
        return "too few signals"
    if s["avg_net"] is None or s["avg_net"] <= 0:
        return "NO"
    if s["signals"] >= MIN_SIGNALS and (s["t_stat"] or 0) >= 2:
        return "YES"
    return "maybe"


def analyze_pair(path, digits, delay_ms, hold_s, window_s, thresholds=None):
    fast, slow = read_pair(path)
    res = dict(fast_quotes=len(fast), slow_quotes=len(slow))
    if len(fast) < 2 or len(slow) < 2:
        res["error"] = "no prices from %s" % ("the fast session" if len(fast) < 2 else "the slow session")
        return res
    point = 10.0 ** -digits
    start = max(fast[0][0], slow[0][0])
    end = min(fast[-1][0], slow[-1][0])
    hours = max(0.0, end - start) / 3600000.0
    res.update(minutes=hours * 60.0, point=point,
               fast_per_min=len(fast) / max(1e-9, (fast[-1][0] - fast[0][0]) / 60000.0),
               slow_per_min=len(slow) / max(1e-9, (slow[-1][0] - slow[0][0]) / 60000.0),
               fast_spread=median([(q[2] - q[1]) / point for q in fast]),
               slow_spread=median([(q[2] - q[1]) / point for q in slow]))
    res["lag_ms"], res["lag_corr"] = lag(fast, slow, point)
    offs = offsets(fast, slow, window_s)
    if not offs:
        res["error"] = "recording shorter than the %d s offset window" % window_s
        return res
    if not thresholds:
        sp = max(1.0, res["slow_spread"] or 1.0)
        thresholds = sorted({max(1, int(round(m * sp))) for m in SPREAD_MULTIPLES})
    rows = []
    for th in thresholds:
        s = summarize(simulate(fast, slow, offs, point, th, delay_ms, hold_s), hours)
        s["threshold"] = th
        s["verdict"] = verdict(s)
        rows.append(s)
    res["thresholds"] = rows
    ranked = [r for r in rows if r["signals"] >= 3]
    res["best"] = max(ranked, key=lambda r: r["net_per_hour"]) if ranked else rows[0]
    return res


def parse_diff(text):
    """'80' -> {'*': [80]}; 'XAUUSD=80,NAS100=500' -> per symbol; '80/160' -> several thresholds."""
    out = {}
    if not text:
        return out
    for part in text.split(","):
        part = part.strip()
        if not part:
            continue
        name, _, val = part.rpartition("=")
        out[(name or "*").strip().upper()] = [float(v) for v in val.split("/") if v.strip()]
    return out
