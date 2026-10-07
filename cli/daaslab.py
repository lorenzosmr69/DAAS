"""Analysis helpers for the daas CLI: deal statistics, log analysis and the lab journal.

Pure functions over DAAS's files (no pipe access), so they work while DAAS is closed.
All times are DAAS local time, like its logs and deal files.
"""
import csv
import glob
import json
import math
import os
import re
from collections import Counter
from datetime import datetime, timedelta

# --------------------------------------------------------------------------- time

_REL = re.compile(r"^(\d+(?:\.\d+)?)\s*([mhdw])$", re.I)


def parse_since(text, now=None):
    """'2026-10-07 09:30', '2026-10-07', '90m', '6h', '2d', '1w' -> datetime (None for '')."""
    if not text:
        return None
    now = now or datetime.now()
    m = _REL.match(text.strip())
    if m:
        n, unit = float(m.group(1)), m.group(2).lower()
        return now - timedelta(minutes=n * {"m": 1, "h": 60, "d": 1440, "w": 10080}[unit])
    for fmt in ("%Y-%m-%d %H:%M:%S", "%Y-%m-%d %H:%M", "%Y-%m-%d"):
        try:
            return datetime.strptime(text.strip(), fmt)
        except ValueError:
            pass
    raise ValueError("bad time %r (use YYYY-MM-DD[ HH:MM] or 90m / 6h / 2d)" % text)


def fmt_dt(d):
    return d.strftime("%Y-%m-%d %H:%M:%S") if d else ""


# --------------------------------------------------------------------------- folders

def strategy_dir(home, kind, label):
    """Exact (case-insensitive) folder of a strategy under Logs/ or Deals/, or None."""
    parent = os.path.join(home, kind)
    if not os.path.isdir(parent):
        return None
    for d in os.listdir(parent):
        if d.lower() == label.lower() and os.path.isdir(os.path.join(parent, d)):
            return os.path.join(parent, d)
    return None


# --------------------------------------------------------------------------- deals

def _deal_time(s):
    for fmt in ("%Y.%m.%d %H.%M.%S", "%Y.%m.%d %H:%M:%S"):
        try:
            return datetime.strptime(s.strip(), fmt)
        except ValueError:
            pass
    return None


def read_deals(folder):
    """Closed orders from every closed_orders*.csv in a Deals/<strategy> folder, oldest first.

    Rows are ';'-separated: id;opened;type;side;volume;symbol;open;closed;close;profit;
    """
    deals = {}
    if not folder:
        return []
    for path in glob.glob(os.path.join(folder, "closed_orders*.csv")):
        with open(path, encoding="utf-8", errors="replace") as f:
            for row in csv.reader(f, delimiter=";"):
                if len(row) < 10 or row[0].startswith("ClientOrderId"):
                    continue
                try:
                    d = dict(id=row[0], opened=_deal_time(row[1]), type=row[2], side=row[3],
                             volume=float(row[4]), symbol=row[5], open=row[6],
                             closed=_deal_time(row[7]), close=row[8], profit=float(row[9]))
                except ValueError:
                    continue
                if d["closed"]:
                    deals[(d["id"], row[7])] = d
    return sorted(deals.values(), key=lambda d: d["closed"])


def filter_deals(deals, since=None, until=None):
    """Trades OPENED inside the window, so every trade ran entirely under one configuration."""
    out = []
    for d in deals:
        t = d["opened"] or d["closed"]
        if since and t < since:
            continue
        if until and t >= until:
            continue
        out.append(d)
    return out


def stats(deals):
    """Performance of a list of closed deals. Per-lot figures make different lot sizes comparable."""
    n = len(deals)
    per_lot = [d["profit"] / d["volume"] for d in deals if d["volume"] > 0]
    wins = [d["profit"] for d in deals if d["profit"] > 0]
    losses = [d["profit"] for d in deals if d["profit"] < 0]
    s = dict(trades=n, wins=len(wins), losses=len(losses),
             win_rate=round(100.0 * len(wins) / n, 1) if n else None,
             net=round(sum(d["profit"] for d in deals), 2),
             gross_profit=round(sum(wins), 2), gross_loss=round(sum(losses), 2),
             profit_factor=round(sum(wins) / -sum(losses), 2) if losses else None,
             avg_win=round(sum(wins) / len(wins), 2) if wins else None,
             avg_loss=round(sum(losses) / len(losses), 2) if losses else None,
             lots=round(sum(d["volume"] for d in deals), 2))
    if per_lot:
        mean = sum(per_lot) / len(per_lot)
        sd = math.sqrt(sum((x - mean) ** 2 for x in per_lot) / (len(per_lot) - 1)) if len(per_lot) > 1 else 0.0
        # Max drawdown of the cumulative per-lot curve (closed trades).
        peak = cur = dd = 0.0
        for x in per_lot:
            cur += x
            peak = max(peak, cur)
            dd = max(dd, peak - cur)
        s.update(exp_per_lot=round(mean, 2), net_per_lot=round(sum(per_lot), 2), sd_per_lot=round(sd, 2),
                 t_stat=round(mean / (sd / math.sqrt(len(per_lot))), 2) if sd > 0 else None,
                 max_dd_per_lot=round(dd, 2))
    else:
        s.update(exp_per_lot=None, net_per_lot=None, sd_per_lot=None, t_stat=None, max_dd_per_lot=None)
    holds = [(d["closed"] - d["opened"]).total_seconds() / 60.0 for d in deals if d["opened"] and d["closed"]]
    s["avg_hold_min"] = round(sum(holds) / len(holds), 1) if holds else None
    if n >= 2:
        span_h = (deals[-1]["closed"] - (deals[0]["opened"] or deals[0]["closed"])).total_seconds() / 3600.0
        s["trades_per_hour"] = round(n / span_h, 2) if span_h > 0 else None
    else:
        s["trades_per_hour"] = None
    return s


# --------------------------------------------------------------------------- logs

_TS = re.compile(r"^(\d{2})[.-](\d{2})[.-](\d{4}) (\d{2}):(\d{2}):(\d{2})(?:\.(\d{1,3}))?: ?(.*)$")
_SIGNAL = re.compile(r"(Buy|Sell) difference (-?\d+(?:\.\d+)?)\((-?\d+(?:\.\d+)?)\) points detected on (\S+?)\[.*?Spread Fast/Slow:\s*(-?\d+(?:\.\d+)?)/(-?\d+(?:\.\d+)?)", re.I)
_OPENED = re.compile(r"exoid:(\d+) (buy|sell) (\w+) (\d+(?:\.\d+)?) (\S+) at (\d+(?:\.\d+)?) was opened.*?Execution time:\s*(\d+) ms\.\s*Slippage:\s*(-?\d+(?:\.\d+)?)", re.I)
# DAAS writes "trigged" (sic).
_CLOSING = re.compile(r"Closing order #(\d+)\[(\S+?)\] \(\s*(.*?) was trigg", re.I)
_CLOSED = re.compile(r"Order #(\d+) was closed at price (\d+(?:\.\d+)?).*?Execution time:\s*(\d+) ms\.\s*Slippage:\s*(-?\d+(?:\.\d+)?)", re.I)
_PROBLEM = re.compile(r"error|reject|fail|not in a correct format|disconnect|timeout|requote|no money|invalid", re.I)


def read_log_lines(folder, since=None, extra=()):
    """(datetime, text) for every timestamped line of every log in the folder plus `extra` lines
    (DAAS's not-yet-written in-memory log), oldest first."""
    rows = []

    def add(line):
        m = _TS.match(line.rstrip("\r\n"))
        if not m:
            return
        dd, mm, yy, h, mi, s, ms, text = m.groups()
        t = datetime(int(yy), int(mm), int(dd), int(h), int(mi), int(s), int((ms or "0").ljust(3, "0")) * 1000)
        if not since or t >= since:
            rows.append((t, text))

    for path in glob.glob(os.path.join(folder, "*.txt")) if folder else ():
        with open(path, encoding="utf-8", errors="replace") as f:
            for line in f:
                add(line)
    for line in extra:
        add(line)
    rows.sort(key=lambda r: r[0])
    # current_logs.txt and a rotated copy can overlap.
    out, seen = [], set()
    for r in rows:
        if r not in seen:
            seen.add(r)
            out.append(r)
    return out


def _avg(xs):
    return round(sum(xs) / len(xs), 2) if xs else None


def _median(xs):
    if not xs:
        return None
    xs = sorted(xs)
    m = len(xs) // 2
    return round(xs[m] if len(xs) % 2 else (xs[m - 1] + xs[m]) / 2, 2)


def analyze_log(rows):
    """Entry/exit mechanics from a strategy log: signals, fills, slippage, exit reasons, problems."""
    signals = Counter()
    diffs, spread_fast, spread_slow = [], [], []
    open_exec, open_slip = [], []
    close_exec, close_slip = [], []
    reasons = Counter()
    problems = []
    started = stopped = 0
    for t, text in rows:
        m = _SIGNAL.search(text)
        if m:
            signals[m.group(1).lower()] += 1
            diffs.append(float(m.group(2)))
            spread_fast.append(float(m.group(5)))
            spread_slow.append(float(m.group(6)))
            continue
        m = _OPENED.search(text)
        if m:
            open_exec.append(int(m.group(7)))
            open_slip.append(float(m.group(8)))
            continue
        m = _CLOSING.search(text)
        if m:
            reason = m.group(3).strip()
            reasons[re.sub(r"\s*-?\d+(?:\.\d+)?$", "", reason) or "other"] += 1
            continue
        m = _CLOSED.search(text)
        if m:
            close_exec.append(int(m.group(3)))
            close_slip.append(float(m.group(4)))
            continue
        low = text.lower()
        if "strategy started" in low:
            started += 1
        elif "strategy stopped" in low:
            stopped += 1
        if _PROBLEM.search(text):
            problems.append((t, text))
    return dict(
        lines=len(rows),
        first=fmt_dt(rows[0][0]) if rows else None, last=fmt_dt(rows[-1][0]) if rows else None,
        starts=started, stops=stopped,
        signals=sum(signals.values()), buy_signals=signals["buy"], sell_signals=signals["sell"],
        signal_diff_avg=_avg(diffs), signal_diff_median=_median(diffs),
        spread_fast_avg=_avg(spread_fast), spread_slow_avg=_avg(spread_slow),
        opened=len(open_exec), open_exec_ms_avg=_avg(open_exec), open_exec_ms_max=max(open_exec) if open_exec else None,
        open_slippage_avg=_avg(open_slip),
        closed=len(close_exec), close_exec_ms_avg=_avg(close_exec), close_slippage_avg=_avg(close_slip),
        exit_reasons=dict(reasons.most_common()),
        problems=len(problems),
        problem_samples=[fmt_dt(t) + "  " + text[:200] for t, text in problems[-8:]],
    )


# --------------------------------------------------------------------------- journal

def journal_path(home):
    return os.path.join(home, "Lab", "journal.jsonl")


def journal_add(home, event, strategy, **fields):
    entry = dict(t=fmt_dt(datetime.now()), event=event, strategy=strategy)
    entry.update({k: v for k, v in fields.items() if v is not None})
    path = journal_path(home)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, "a", encoding="utf-8") as f:
        f.write(json.dumps(entry, ensure_ascii=False) + "\n")
    return entry


def journal_read(home):
    path = journal_path(home)
    if not os.path.isfile(path):
        return []
    out = []
    with open(path, encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if line:
                try:
                    out.append(json.loads(line))
                except ValueError:
                    pass
    return out


def experiment_state(entries, label):
    """parent, last configuration change, accumulated changes vs parent, notes - for one strategy."""
    st = dict(parent=None, created=None, changed=None, changes={}, notes=[], retired=False)
    for e in entries:
        if e.get("strategy", "").lower() != label.lower():
            continue
        ev = e.get("event")
        if ev == "new":
            st.update(parent=e.get("parent"), created=e["t"], changed=e["t"], changes=dict(e.get("changes") or {}),
                      notes=[], retired=False)
        elif ev == "set":
            st["changed"] = e["t"]
            for k, v in (e.get("changes") or {}).items():
                st["changes"][k] = v
        elif ev == "note":
            st["notes"].append(e["t"] + "  " + e.get("note", ""))
        elif ev == "retire":
            st["retired"] = True
        if e.get("note") and ev != "note":
            st["notes"].append(e["t"] + "  " + e["note"])
    return st
