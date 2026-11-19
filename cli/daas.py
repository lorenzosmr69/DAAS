#!/usr/bin/env python3
"""daas - command line for DAAS by @MelodyTrady.

Talks to the running app over its local control pipe (\\\\.\\pipe\\DAAS.control, only the
Windows user running DAAS can open it). `logs` and `deals` read DAAS's files directly, so
they also work while DAAS is closed.

Two DAAS copies on one PC: a copy named by instance.txt (or env DAAS_INSTANCE) listens on
\\\\.\\pipe\\DAAS.control.NAME. Pick it with `daas --instance NAME ...` or env DAAS_INSTANCE=NAME;
without either, `daas` talks to the unnamed copy. While a named copy is closed, `logs`/`deals`
need DAAS_HOME set to its folder.

  daas status                         strategies, health, PnL, sessions (default)
  daas show STRATEGY                  one strategy in detail
  daas start|stop|flatten STRATEGY    control a strategy (stop/flatten confirm if orders are open)
  daas stopall                        stop every running strategy
  daas sessions                       broker/feed connections
  daas connect|disconnect SESSION     like the app's Connect / Disconnect
  daas session-add NAME --host H --port P --user U --sender-comp C --target-comp C [--ssl]
        [--sender-sub QUOTE] [--target-sub QUOTE] [--account A] [--provider CTRADER]
        [--connect-on-startup] [--symbol ID:NAME:DIGITS ...]   add a FIX price session
        (password from env DAAS_SESSION_PASSWORD, else prompted; never a command-line argument)
  daas session-remove NAME [-y]       remove a disconnected session no strategy uses
  daas session-symbol-add SESSION ID SYMBOL DIGITS / session-symbol-remove SESSION SYMBOL
  daas exit                           close DAAS normally (saves state; confirms)
  daas update [--check|--apply]       version / look for / install a DAAS release (needs all strategies
                                      stopped and flat; DAAS closes, is replaced and restarts, ~1 min)
  daas settings STRATEGY [--item X]   list settings (per-instrument with --item)
  daas set STRATEGY SETTING VALUE     change a setting (strategy must be stopped, except
                                      enabled/autorun), saved to the registry like the app
  daas diff A B                       settings that differ between two strategies

Broker account (from DAAS's own MT5 connection):
  daas account                        balance, equity, margin, floating P/L, profit today / 7 days
  daas positions                      open positions with live P/L and owning strategy
  daas history [--days N|--since T]   closed trades: net, win rate, PF, per strategy, list
  daas tg TEXT | --button DATA        preview the Telegram bot's answer (nothing is sent)

Setup:
  daas types                          strategy types, their session settings and instrument symbols
  daas symbols SESSION [-f TEXT]      symbols a session offers
  daas create TYPE NAME [--single]    empty strategy (stopped); then set sessions, add instruments
  daas add-item NAME SYMBOL... [--set K=V]   add an instrument / pair / ring
  daas remove-item NAME ITEM
  daas export NAME [-o FILE]          strategy setup as JSON
  daas apply FILE [--name N] [--lab]  create a strategy from a setup file
  daas logs NAME [-n 40] [-f]         strategy or session log (chronological)
  daas deals STRATEGY [--days N]      closed orders recorded by DAAS
  daas stats STRATEGY... [--since T]  performance: win rate, PF, expectancy per lot, drawdown
  daas analyze STRATEGY [--since T]   log mechanics: signals, fills, slippage, exit reasons
  daas watch [-n 5]                   live status

Lab (experiments; enforced limits in lab_config.json next to DAAS.exe):
  daas lab                            leaderboard: each variant vs its parent, same time window
  daas lab new BASE NAME K=V ...      clone BASE as lab_NAME with changed settings [--start]
  daas lab note NAME TEXT             record a hypothesis / conclusion
  daas lab journal [NAME]             experiment history
  daas lab retire NAME [--flatten]    stop and delete a variant (keeps its deals/logs)
  daas lab limits                     the lab limits
  daas clone SRC NAME / delete NAME   lower-level create / delete (lab strategies only)

STRATEGY = exact name, list number (from `daas status`), or a unique part of the name.
T = YYYY-MM-DD[ HH:MM] or relative: 90m, 6h, 2d, 1w.
Every command accepts --json. Exit codes: 0 ok, 1 command failed, 2 DAAS not reachable.
"""
import argparse
import csv
import glob
import json
import os
import re
import sys
import threading
import time
from datetime import datetime, timedelta

from tabulate import tabulate

import daaslab as lab
import daasscan as scan

PIPE_BASE = r"\\.\pipe\DAAS.control"
INSTANCE = ""
MAX_INSTANCE = 32
DEFAULT_HOME = r"C:\Users\Administrator\Desktop\DAAS-clean"
ERROR_PIPE_BUSY = 231

COLOR = False


class NotRunning(Exception):
    pass


class CommandFailed(Exception):
    pass


def die(msg, code=1):
    print("daas: " + msg, file=sys.stderr)
    sys.exit(code)


# --------------------------------------------------------------------------- transport

def clean_instance(raw):
    """DAAS's own rule for an instance name: ASCII letters, digits, - and _, at most 32."""
    name = "".join(c for c in (raw or "").strip() if ord(c) < 128 and (c.isalnum() or c in "-_"))
    return name[:MAX_INSTANCE]


def pipe_path():
    return PIPE_BASE + ("." + INSTANCE.lower() if INSTANCE else "")


def not_running(why):
    who = "DAAS instance '%s'" % INSTANCE if INSTANCE else "DAAS"
    return NotRunning("%s %s (pipe %s)" % (who, why, pipe_path()))


def call(cmd, timeout=30, **fields):
    """One request/response over the control pipe. Returns the reply's data."""
    req = dict(cmd=cmd, **{k: v for k, v in fields.items() if v is not None})
    deadline = time.time() + 5
    missing_deadline = time.time() + 1.5
    while True:
        try:
            f = open(pipe_path(), "r+b", buffering=0)
            break
        except FileNotFoundError:
            # Between two connections DAAS briefly has no listening pipe instance; only a
            # pipe that stays missing means DAAS is not running.
            if time.time() < missing_deadline:
                time.sleep(0.05)
                continue
            raise not_running("is not running (or is a build without the CLI server)")
        except PermissionError:
            raise not_running("pipe access was denied - run as the Windows user running DAAS")
        except OSError as e:
            if getattr(e, "winerror", None) == ERROR_PIPE_BUSY and time.time() < deadline:
                time.sleep(0.05)
                continue
            raise not_running("cannot be reached: %s" % e)

    reply = {}

    def exchange():
        try:
            f.write((json.dumps(req) + "\n").encode("utf-8"))
            buf = b""
            while b"\n" not in buf:
                chunk = f.read(65536)
                if not chunk:
                    break
                buf += chunk
            reply["raw"] = buf
        except OSError as e:
            reply["err"] = e

    t = threading.Thread(target=exchange, daemon=True)
    t.start()
    t.join(timeout)
    try:
        f.close()
    except OSError:
        pass
    if t.is_alive():
        raise not_running("did not answer within %ss (UI busy or a dialog open?)" % timeout)
    if "err" in reply:
        raise not_running("connection failed: %s" % reply["err"])
    if not reply.get("raw"):
        raise not_running("closed the connection without a reply")
    msg = json.loads(reply["raw"].decode("utf-8"))
    if not msg.get("ok"):
        raise CommandFailed(msg.get("error") or "unknown error")
    return msg.get("data")


def daas_home():
    env = os.environ.get("DAAS_HOME")
    if env:
        return env
    try:
        return call("ping", timeout=5)["base_dir"].rstrip("\\/")
    except (NotRunning, CommandFailed, KeyError, TypeError):
        if INSTANCE:
            # DEFAULT_HOME is the unnamed copy's folder: reading its files would mix up copies.
            die("DAAS instance '%s' is not running, so its folder is unknown - set DAAS_HOME to it" % INSTANCE, 2)
        return DEFAULT_HOME


# --------------------------------------------------------------------------- formatting

def money(x):
    return "" if x is None else "{:,.2f}".format(x)


def paint(text, code):
    return "\033[%sm%s\033[0m" % (code, text) if COLOR and text else text


def pl(x):
    if x is None:
        return ""
    return paint(money(x), "32" if x > 0 else "31") if x else money(x)


HEALTH = {"ok": ("RUNNING", "32"), "warning": ("RUNNING!", "33"), "stopped": ("stopped", "90")}


def health(s):
    label, code = HEALTH.get(s["health"], (s["status"], "0"))
    return paint(label, code)


def conn(status):
    if status is None:
        return ""
    return paint(status.lower(), "32" if status == "CONNECTED" else "31")


def table(rows, headers, align=None):
    return tabulate(rows, headers=headers, tablefmt="simple", disable_numparse=True, colalign=align)


def kv(pairs):
    return tabulate(pairs, tablefmt="plain", disable_numparse=True)


def enable_ansi():
    if os.name != "nt":
        return True
    import ctypes
    k = ctypes.windll.kernel32
    h = k.GetStdHandle(-11)
    mode = ctypes.c_uint32()
    if not k.GetConsoleMode(h, ctypes.byref(mode)):
        return False
    return bool(k.SetConsoleMode(h, mode.value | 0x0004))


def out(args, data, text):
    if args.json:
        print(json.dumps(data, indent=2, ensure_ascii=False))
    else:
        print(text)


def confirm(args, question):
    if args.yes:
        return
    if not sys.stdin.isatty():
        die(question + " - refusing without a terminal; pass --yes")
    answer = input(question + " Type 'yes' to continue: ").strip().lower()
    if answer != "yes":
        die("cancelled", 1)


# --------------------------------------------------------------------------- views

def strategies_text(st):
    rows = []
    for s in st["strategies"]:
        conn_txt = "" if s["connected"] is None else ("yes" if s["connected"] else paint("NO", "31"))
        trading = "on" if s["trading_enabled"] else paint("OFF", "33")
        rows.append([s.get("index", ""), s["label"], s["type"], health(s), conn_txt, trading,
                     pl(s["pnl"]), s["orders"], s["errors"] or "", s["route"]])
    if not rows:
        return "No strategies configured."
    t = table(rows, ["#", "Strategy", "Type", "Status", "Conn", "Trading", "PnL", "Orders", "Err", "Route"],
              ["right", "left", "left", "left", "left", "left", "right", "right", "right", "left"])
    summary = "%d running, %d stopped, total PnL %s" % (st["running"], st["stopped"], pl(st["total_pnl"]))
    warn = [s["label"] for s in st["strategies"] if s["health"] == "warning"]
    if warn:
        summary += "\n" + paint("WARNING: running but disconnected or trading disabled: " + ", ".join(warn), "33")
    return t + "\n\n" + summary


def sessions_text(sessions):
    if not sessions:
        return "No sessions configured."
    rows = []
    for s in sessions:
        rows.append([s["name"], "%s %s" % (s["quote_type"], conn(s["quote"])),
                     "" if s["trade"] is None else "%s %s" % (s["trade_type"], conn(s["trade"])),
                     money(s["balance"]) if s["balance"] else "", money(s["equity"]) if s["equity"] else "",
                     s["last_tick"] or ""])
    return table(rows, ["Session", "Prices", "Trading", "Balance", "Equity", "Last tick"],
                 ["left", "left", "left", "right", "right", "left"])


def status_text(st):
    return "\n".join([strategies_text(st), "", sessions_text(st["sessions"]),
                      "", "DAAS time " + st["time"]])


def result_text(r):
    return "%s.  Now: %s, PnL %s, %d open order(s)." % (r["message"], health(r), pl(r["pnl"]), r["orders"])


# --------------------------------------------------------------------------- commands (pipe)

def cmd_ping(args):
    p = call("ping")
    out(args, p, kv([("App", p["title"]), ("Version", p.get("version", "")), ("PID", p["pid"]), ("Started", p["started"]),
                     ("Folder", p["base_dir"]), ("Strategies", p["strategies"]),
                     ("Sessions", p["sessions"]), ("Telegram", p["telegram"]), ("DAAS time", p["time"])]))


def cmd_status(args):
    st = call("status")
    out(args, st, status_text(st))


def cmd_sessions(args):
    s = call("sessions")
    out(args, s, sessions_text(s))


def age(seconds):
    s = int(seconds or 0)
    if s < 60:
        return "%ds" % s
    if s < 3600:
        return "%dm" % (s // 60)
    if s < 86400:
        return "%dh %02dm" % (s // 3600, s % 3600 // 60)
    return "%dd %02dh" % (s // 86400, s % 86400 // 3600)


def cmd_account(args):
    accounts = call("account", timeout=60, session=args.session)
    blocks = []
    for a in accounts:
        title = "%s  %s%s%s" % (a["session"], a["platform"], " #%s" % a["login"] if a.get("login") else "",
                                "  " + a["company"] if a.get("company") else "")
        rows = [("Connected", "yes" if a["connected"] else paint("NO", "31"))]
        if a.get("balance") is not None:
            rows.append(("Balance", "%s %s" % (money(a["balance"]), a.get("currency") or "")))
            if a.get("credit"):
                rows.append(("Credit", money(a["credit"])))
            rows.append(("Equity", money(a.get("equity"))))
        if a.get("floating") is not None:
            rows.append(("Floating P/L", "%s  (%d positions%s)" % (pl(a["floating"]), a["positions"],
                                                                 ", %d pending" % a["pending"] if a["pending"] else "")))
            lvl = "" if a.get("margin_level") is None else "   level %s%%" % "{:,.0f}".format(a["margin_level"])
            rows.append(("Margin", "%s   free %s%s" % (money(a["margin"]), money(a["free_margin"]), lvl)))
        if a.get("leverage"):
            rows.append(("Leverage", "1:%d" % a["leverage"]))
        if a.get("today"):
            rows.append(("Closed today", "%s  (%d trades)" % (pl(a["today"]["net"]), a["today"]["trades"])))
            rows.append(("Last 7 days", "%s  (%d trades)" % (pl(a["last_7_days"]["net"]), a["last_7_days"]["trades"])))
        if a.get("history_error"):
            rows.append(("History", a["history_error"]))
        blocks.append(title + "\n" + kv(rows))
    out(args, accounts, "\n\n".join(blocks))


def cmd_positions(args):
    ps = call("positions", timeout=60, session=args.session)
    rows = []
    for p in ps:
        rows.append([p["ticket"], p["symbol"], p["side"], p["lots"], p["open_price"], p["price"] or "",
                     p["sl"] or "", p["tp"] or "", pl(p["net"]), age(p["age_seconds"]), p["strategy"] or "",
                     p["session"]])
    if not rows:
        text = "No open positions."
    else:
        text = table(rows, ["Ticket", "Symbol", "Side", "Lots", "Open", "Now", "SL", "TP", "P/L", "Age", "Strategy",
                            "Session"]) + "\n\nFloating P/L: %s" % pl(sum(p["net"] for p in ps if p["kind"] == "position"))
    out(args, ps, text)


def cmd_history(args):
    fields = dict(session=args.session)
    if args.since:
        fields["from"] = lab.parse_since(args.since).strftime("%Y-%m-%d %H:%M:%S")
    else:
        fields["days"] = args.days or 1
    hs = call("history", timeout=120, **fields)
    blocks = []
    for h in hs:
        if h.get("error"):
            blocks.append("%s: %s" % (h["session"], h["error"]))
            continue
        s = h["summary"]
        head = "%s  %s -> %s" % (h["session"], h["from"], h["to"])
        summary = kv([("Net", "%s %s" % (pl(s["net"]), h.get("currency") or "")),
                      ("Trades", "%d  (won %d, lost %d, win rate %s%%)" % (s["trades"], s["wins"], s["losses"],
                                                                         s["win_rate"] if s["win_rate"] is not None else "-")),
                      ("Gross", "%s / %s   PF %s" % (money(s["gross_profit"]), money(s["gross_loss"]),
                                                    s["profit_factor"] if s["profit_factor"] is not None else "-")),
                      ("Best / worst", "%s / %s" % (money(s["best"]), money(s["worst"]))),
                      ("Swap+comm", money(s["costs"])), ("Lots", s["lots"])])
        parts = [head, summary]
        if s["by_strategy"]:
            parts.append(table([[b["strategy"], b["trades"], pl(b["net"])] for b in s["by_strategy"]],
                               ["Strategy", "Trades", "Net"]))
        trades = h["trades"] if args.limit == 0 else h["trades"][:args.limit]
        if trades:
            parts.append(table([[t["close_time"], t["ticket"], t["symbol"], t["side"], t["lots"], t["open_price"],
                                 t["close_price"], pl(t["net"]), age(t["duration_seconds"]), t["strategy"] or ""]
                                for t in reversed(trades)],
                               ["Closed", "Ticket", "Symbol", "Side", "Lots", "Open", "Close", "Net", "Held", "Strategy"]))
        if h["deposits_withdrawals"]:
            parts.append(table([[c["time"], c["type"], money(c["amount"]), c["comment"] or ""]
                                for c in h["deposits_withdrawals"]], ["Time", "Type", "Amount", "Comment"]))
        blocks.append("\n\n".join(parts))
    out(args, hs, "\n\n".join(blocks))


def cmd_tg(args):
    v = call("tg", timeout=120, text=" ".join(args.text) if args.text else None, button=args.button)
    text = re.sub(r"<[^>]+>", "", (v["text"] or "").replace("\r\n", "\n")).replace("&lt;", "<").replace("&gt;", ">").replace("&amp;", "&")
    if v.get("toast"):
        text = "[toast] %s\n\n%s" % (v["toast"], text)
    if v["buttons"]:
        text += "\n\n" + "\n".join("  ".join("[%s]" % b for b in row) for row in v["buttons"])
    out(args, v, text)


def cmd_types(args):
    types = call("types")
    rows = []
    for t in types:
        if not t["available"]:
            rows.append([t["type"], "not implemented in DAAS", "", ""])
            continue
        items = ("%s: %s" % (t["items"], " + ".join(t["item_symbols"])) if t["items_supported"]
                 else ("%s (app only)" % t["items"] if t["items"] else "-"))
        rows.append([t["type"], ", ".join(t["sessions"]), items, "--single" if t["single_session_option"] else ""])
    out(args, types, table(rows, ["Type", "Session settings", "Instruments", "Option"]))


def cmd_create(args):
    name = lab_cfg()["prefix"] + args.name if args.lab and not is_lab(args.name) else args.name
    r = call("create", type=args.type, name=name, single=args.single or None)
    if r.get("lab"):
        lab.journal_add(daas_home(), "new", r["label"], parent=None, changes={}, note="created from scratch as " + r["type"])
    out(args, r, r["message"] + "\nSession settings: " + ", ".join(r["sessions"]))


def cmd_session_add(args):
    symbols = []
    for spec in args.symbol:
        parts = spec.split(":")
        if len(parts) != 3 or not parts[1]:
            die("bad --symbol '%s' (want ID:NAME:DIGITS)" % spec)
        try:
            symbols.append({"id": int(parts[0]), "name": parts[1], "digits": int(parts[2])})
        except ValueError:
            die("bad --symbol '%s' (ID and DIGITS must be integers)" % spec)
    password = os.environ.get("DAAS_SESSION_PASSWORD")
    if not password:
        import getpass
        password = getpass.getpass("FIX password for %s: " % args.name)
    r = call("session-add", name=args.name, host=args.host, port=args.port, ssl=args.ssl, user=args.user,
             password=password, sender_comp=args.sender_comp, sender_sub=args.sender_sub,
             target_comp=args.target_comp, target_sub=args.target_sub, account=args.account,
             provider=args.provider, connect_on_startup=args.connect_on_startup, symbols=symbols or None)
    r.pop("password", None)
    out(args, r, "Added session '%s' (%s %s:%s%s), %d symbol(s). Connect with: daas connect %s"
        % (r["name"], r["provider"], r["host"], r["port"], " ssl" if r["ssl"] else "", len(r["symbols"]), r["name"]))


def cmd_session_remove(args):
    if not args.yes:
        if not sys.stdin.isatty():
            die("Remove session %s? - refusing without a terminal; pass -y" % args.name)
        if input("Remove session %s? [y/N] " % args.name).strip().lower() not in ("y", "yes"):
            die("cancelled", 1)
    r = call("session-remove", name=args.name)
    out(args, r, "Removed session '%s'" % r["removed"])


def session_symbols_text(r):
    rows = [[s["id"], s["name"], s["digits"]] for s in r["symbols"]]
    return "%s now has %d symbol(s)\n%s" % (r["session"], len(rows), table(rows, ["Id", "Symbol", "Digits"]) if rows else "(none)")


def cmd_session_symbol_add(args):
    r = call("session-symbol-add", session=args.session, id=args.id, name=args.symbol, digits=args.digits)
    out(args, r, session_symbols_text(r))


def cmd_session_symbol_remove(args):
    r = call("session-symbol-remove", session=args.session, symbol=args.symbol)
    out(args, r, session_symbols_text(r))


def cmd_symbols(args):
    r = call("symbols", session=args.session, filter=args.filter, limit=args.limit)
    if args.json:
        print(json.dumps(r, indent=2))
        return
    parts = []
    for side in ("quote", "trade"):
        # (DAAS's per-symbol "enabled" flag is false even for streaming symbols - not shown.)
        rows = [[s["name"], s["digits"], s["bid"] or "", s["ask"] or "", "%g" % s["min_size"] if s["min_size"] else "",
                 "%g" % s["max_size"] if s["max_size"] else ""] for s in r[side]]
        if rows or side == "quote":
            parts.append(paint("== %s %s symbols (%d) ==" % (r["session"], "price" if side == "quote" else "trading", len(rows)), "36"))
            parts.append(table(rows, ["Symbol", "Digits", "Bid", "Ask", "Min lots", "Max lots"]) if rows else "(none)")
    print("\n".join(parts))


def cmd_add_item(args):
    r = call("add-item", strategy=args.strategy, symbols=args.symbols, label=args.label)
    lines = [r["message"] + " (" + ", ".join("%s=%s" % kv_ for kv_ in zip(r["symbols"], args.symbols)) + ")"]
    lines += ["  lots capped: " + c for c in r["capped"]]
    lines += [paint("  warning: " + w, "33") for w in r["warnings"]]
    for a in args.assign:
        if "=" not in a:
            die("expected SETTING=VALUE, got %r" % a)
        k, v = a.split("=", 1)
        s = call("set", strategy=r["strategy"], setting=k.strip(), value=v.strip(), item=str(r["item"]))
        lines.append("  %s" % s["message"])
    out(args, r, "\n".join(lines))


def cmd_remove_item(args):
    s = call("show", strategy=args.strategy)
    confirm(args, "Remove item '%s' from '%s'?" % (args.item, s["label"]))
    r = call("remove-item", strategy=s["label"], item=args.item)
    out(args, r, r["message"])


# Settings never written into setup files: identity, generated, or set by 'create'.
SETUP_SKIP = {"label", "autorun", "comment", "comment1", "comment2"}


# Same pattern DAAS uses for the lab lot cap (MainForm.Lab.cs LabLotSetting).
LOT_SETTING = re.compile(r"^(Lots?\d*|TradingLot|InitialLot|maxRandomLot|MaxLotSizeTotal)$", re.I)


def _lab_value(key, value, max_lots, notes):
    """Lot sizes above the lab cap are lowered to it (as 'clone' does), with a note."""
    try:
        if LOT_SETTING.match(key) and float(value) > max_lots:
            notes.append("%s %s -> %g (lab cap)" % (key, value, max_lots))
            return "%g" % max_lots
    except ValueError:
        pass
    return value


def _setup_value(s):
    raw = s.get("raw")
    if isinstance(raw, bool):
        return "on" if raw else "off"
    if raw is None:
        return None
    return str(raw)


def export_spec(name):
    d = call("settings", strategy=name)
    show = call("show", strategy=d["strategy"])
    spec = {"type": show["type"], "name": d["strategy"], "settings": {}, "items": []}
    for s in d["settings"]:
        v = _setup_value(s)
        if v is not None and s["member"].lower() not in SETUP_SKIP:
            spec["settings"][s["member"]] = v
    types = {t["type"]: t for t in call("types")}
    symbol_members = types.get(show["type"], {}).get("item_symbols") or []
    for i, _ in enumerate(d.get("items") or []):
        it = call("settings", strategy=d["strategy"], item=str(i + 1))
        values = {s["member"]: _setup_value(s) for s in it["settings"]}
        item = {"symbols": [values.get(m) or "" for m in symbol_members], "settings": {}}
        for s in it["settings"]:
            v = _setup_value(s)
            if v is not None and s["member"] not in symbol_members and s["member"].lower() not in SETUP_SKIP:
                item["settings"][s["member"]] = v
        spec["items"].append(item)
    return spec


def cmd_export(args):
    spec = export_spec(args.strategy)
    text = json.dumps(spec, indent=2, ensure_ascii=False)
    if args.output:
        with open(args.output, "w", encoding="utf-8") as f:
            f.write(text + "\n")
        print("Wrote %s (%d settings, %d instrument(s))" % (args.output, len(spec["settings"]), len(spec["items"])))
    else:
        print(text)


def cmd_apply(args):
    with open(args.file, encoding="utf-8") as f:
        spec = json.load(f)
    name = args.name or spec.get("name")
    if not name:
        die("the setup has no name; pass --name")
    if args.lab and not is_lab(name):
        name = lab_cfg()["prefix"] + name
    r = call("create", type=spec["type"], name=name, single=bool(spec.get("single")) or None)
    label = r["label"]
    report, errors, notes = [r["message"].split(".")[0]], [], []
    cap = lab_cfg()["max_lots"] if r.get("lab") else None
    settings = {k: (_lab_value(k, str(v), cap, notes) if cap else v) for k, v in (spec.get("settings") or {}).items()}
    # Sessions first: they decide which symbols exist for the instruments.
    ordered = sorted(settings.items(), key=lambda kv_: 0 if "Session" in kv_[0] else 1)
    changed = 0
    for k, v in ordered:
        try:
            if call("set", strategy=label, setting=k, value=str(v)).get("changed"):
                changed += 1
        except CommandFailed as e:
            errors.append("%s=%s: %s" % (k, v, e))
    report.append("%d strategy setting(s) applied" % changed)
    for n, item in enumerate(spec.get("items") or [], 1):
        try:
            a = call("add-item", strategy=label, symbols=item["symbols"], label=item.get("label"))
        except CommandFailed as e:
            errors.append("item %d %s: %s" % (n, "/".join(item["symbols"]), e))
            continue
        report += ["warning: " + w for w in a["warnings"]]
        c = 0
        for k, v in (item.get("settings") or {}).items():
            if cap:
                v = _lab_value(k, str(v), cap, notes)
            try:
                if call("set", strategy=label, setting=k, value=str(v), item=str(a["item"])).get("changed"):
                    c += 1
            except CommandFailed as e:
                errors.append("item %d %s=%s: %s" % (n, k, v, e))
        report.append("item %d %s: %d setting(s)" % (a["item"], a["name"], c))
    if r.get("lab"):
        lab.journal_add(daas_home(), "new", label, parent=None, changes={},
                        note="setup from %s" % os.path.basename(args.file))
    report += ["lab: " + n for n in notes]
    report += [paint("error: " + e, "31") for e in errors]
    report.append("'%s' is stopped. Review: daas settings \"%s\"; start: daas start \"%s\"" % (label, label, label))
    out(args, dict(strategy=label, errors=errors), "\n".join(report))
    if errors:
        sys.exit(1)


def cmd_connect(args):
    r = call(args.cmd, session=args.session)
    out(args, r, r["message"])


def cmd_show(args):
    s = call("show", strategy=args.strategy)
    pairs = [("Strategy", s["label"]), ("Type", s["type"]), ("Status", health(s) + "  (" + s["status"] + ")"),
             ("Connected", "unknown" if s["connected"] is None else ("yes" if s["connected"] else paint("NO", "31"))),
             ("Trading enabled", "yes" if s["trading_enabled"] else paint("NO", "33")),
             ("Auto-start", "yes" if s["autorun"] else "no"),
             ("Route", s["route"]), ("PnL", pl(s["pnl"])), ("Open orders", s["orders"]),
             ("Errors", s["errors"])]
    if s.get("equity"):
        pairs.append(("Equity", s["equity"]))
    if s.get("equity_pct"):
        pairs.append(("Equity %", s["equity_pct"]))
    if s.get("items"):
        pairs.append(("Instruments", ", ".join("%d=%s" % (i + 1, n) for i, n in enumerate(s["items"]))))
    for i, line in enumerate(s.get("market") or []):
        pairs.append(("Entry filters" if i == 0 else "", line))
    out(args, s, kv(pairs))


def cmd_start(args):
    r = call("start", strategy=args.strategy)
    if r.get("lab") and "already" not in r["message"]:
        lab.journal_add(daas_home(), "start", r["label"])
    out(args, r, result_text(r))


def cmd_stop(args):
    s = call("show", strategy=args.strategy)
    if s["running"] and s["orders"] > 0:
        confirm(args, "'%s' has %d open order(s); stopping leaves them unmanaged (no hidden SL/TP)."
                % (s["label"], s["orders"]))
    r = call("stop", strategy=s["label"])
    if r.get("lab") and "already" not in r["message"]:
        lab.journal_add(daas_home(), "stop", r["label"])
    out(args, r, result_text(r))


def cmd_flatten(args):
    s = call("show", strategy=args.strategy)
    confirm(args, "Close ALL positions of '%s' now (%d open order(s))?" % (s["label"], s["orders"]))
    r = call("flatten", strategy=s["label"])
    out(args, r, result_text(r))


def cmd_stopall(args):
    st = call("status")
    running = [s for s in st["strategies"] if s["running"]]
    if not running:
        out(args, {"message": "Nothing is running", "stopped": []}, "Nothing is running.")
        return
    orders = sum(s["orders"] for s in running)
    confirm(args, "Stop %d running strategy(ies): %s (%d open order(s))?"
            % (len(running), ", ".join(s["label"] for s in running), orders))
    r = call("stopall")
    out(args, r, r["message"] + ": " + ", ".join(r["stopped"]))


def cmd_settings(args):
    d = call("settings", strategy=args.strategy, item=args.item)
    rows = []
    flt = (args.filter or "").lower()
    for s in d["settings"]:
        if flt and flt not in (s["member"] + " " + s["name"] + " " + s["section"]).lower():
            continue
        choices = " | ".join(s["choices"]) if s.get("choices") else s["type"]
        rows.append([s["index"], s["section"], s["member"], s["name"], s["value"],
                     paint("locked", "90") if s["locked"] else "", choices])
    if args.json:
        print(json.dumps(d, indent=2, ensure_ascii=False))
        return
    head = "Settings of '%s'%s%s" % (d["strategy"], "" if d["scope"] == "strategy" else " / " + d["scope"],
                                     "  (running: only enabled/autorun can change)" if d["running"] else "")
    parts = [head, table(rows, ["#", "Section", "Setting", "Name", "Value", "", "Allowed"])]
    if d.get("items"):
        parts.append("Per-instrument settings: daas settings \"%s\" --item N   (%s)"
                     % (d["strategy"], ", ".join("%d=%s" % (i + 1, n) for i, n in enumerate(d["items"]))))
    print("\n".join(parts))


def set_value(strategy, setting, value, item=None):
    """set, falling back to the instrument when a single-instrument strategy has no such
    strategy-level setting (e.g. OneLeg's DiffToOpen lives on its instrument)."""
    try:
        return call("set", strategy=strategy, setting=setting, value=value, item=item)
    except CommandFailed as e:
        if item is not None or "has no setting" not in str(e):
            raise
        items = call("show", strategy=strategy).get("items") or []
        if len(items) == 1:
            r = call("set", strategy=strategy, setting=setting, value=value, item="1")
            r["item"] = items[0]
            return r
        if items:
            raise CommandFailed("%s; for a per-instrument setting add --item N (%s)"
                                % (e, ", ".join("%d=%s" % (i + 1, n) for i, n in enumerate(items))))
        raise


def change_key(r):
    return r["member"] + ("@" + r["item"] if r.get("item") else "")


def cmd_set(args):
    r = set_value(args.strategy, args.setting, " ".join(args.value), args.item)
    if args.item:
        r["item"] = args.item
    if r.get("changed") and is_lab(r["strategy"]):
        lab.journal_add(daas_home(), "set", r["strategy"], changes={change_key(r): [r["old"], r["new"]]})
    out(args, r, "%s: %s" % (r["strategy"], r["message"]))


_lab_cfg = None


def lab_cfg():
    global _lab_cfg
    if _lab_cfg is None:
        _lab_cfg = call("lab")
    return _lab_cfg


def is_lab(label):
    return label.lower().startswith(lab_cfg()["prefix"].lower())


def cmd_clone(args):
    r = call("clone", strategy=args.source, name=args.name)
    lab.journal_add(daas_home(), "new", r["label"], parent=r["parent"], changes={},
                    capped=r["capped"] or None)
    out(args, r, r["message"])


def cmd_delete(args):
    s = call("show", strategy=args.strategy)
    confirm(args, "Delete strategy '%s'?" % s["label"])
    r = call("delete", strategy=s["label"])
    lab.journal_add(daas_home(), "retire", r["label"])
    out(args, r, r["message"])


def cmd_diff(args):
    a = call("settings", strategy=args.a)
    b = call("settings", strategy=args.b)
    scopes = [("strategy", a, b)]
    for i in range(min(len(a.get("items") or []), len(b.get("items") or []))):
        scopes.append(("item %d (%s / %s)" % (i + 1, a["items"][i], b["items"][i]),
                       call("settings", strategy=a["strategy"], item=str(i + 1)),
                       call("settings", strategy=b["strategy"], item=str(i + 1))))
    rows, data = [], []
    for scope, sa, sb in scopes:
        vb = {s["member"]: s["value"] for s in sb["settings"]}
        for s in sa["settings"]:
            if s["member"] in vb and vb[s["member"]] != s["value"] and s["member"] != "label":
                rows.append([scope, s["member"], s["value"], vb[s["member"]]])
                data.append(dict(scope=scope, setting=s["member"], a=s["value"], b=vb[s["member"]]))
    out(args, data, table(rows, ["Scope", "Setting", a["strategy"], b["strategy"]]) if rows
        else "No setting differs between '%s' and '%s'." % (a["strategy"], b["strategy"]))


# --------------------------------------------------------------------------- analysis + lab

def flush(label=None):
    """Have DAAS write its in-memory closed orders and logs to disk (no-op if unreachable)."""
    try:
        call("flush", strategy=label, timeout=15)
    except (NotRunning, CommandFailed):
        pass


def cmd_exit(args):
    st = call("status")
    orders = sum(s["orders"] for s in st["strategies"])
    confirm(args, "Close DAAS (%d running strategy(ies), %d open order(s) - hidden SL/TP stop being managed)?"
            % (st["running"], orders))
    r = call("exit")
    out(args, r, r["message"] + ". After starting it again, sessions without 'connect on startup' and "
                               "strategies without auto-start need 'daas connect' / 'daas start'.")


def update_text(d):
    rows = [("Current", "v" + d["current"]),
            ("Latest", ("v" + d["latest"]) if d.get("latest") else "(no release found)"),
            ("Update available", "yes" if d["available"] else "no"),
            ("Last check", d.get("last_check") or "never")]
    if d.get("last_error"):
        rows.append(("Last check failed", d["last_error"]))
    if d.get("url") and d["available"]:
        rows.append(("Release", d["url"]))
    parts = [kv(rows)]
    if d["available"] and d.get("notes"):
        parts += ["", "Release notes:", d["notes"]]
    if d["available"] and d.get("blockers"):
        parts += ["", paint("Cannot update yet - stop these first:", "33")] + ["  " + b for b in d["blockers"]]
    parts += ["", d["message"]]
    return "\n".join(parts)


def cmd_update(args):
    """daas update [--check | --apply]: GitHub release self-update (apply closes and restarts DAAS)."""
    if args.apply:
        d = call("update", action="check", timeout=60)
        if not d["available"]:
            out(args, d, update_text(d))
            return
        if d["blockers"]:
            out(args, d, update_text(d))
            sys.exit(1)
        confirm(args, "Update DAAS v%s -> v%s? DAAS closes and restarts (about a minute); strategies stay "
                      "stopped and sessions must be reconnected." % (d["current"], d["latest"]))
        # The download happens inside this call: allow minutes, unlike the other commands.
        r = call("update", action="apply", timeout=660)
        out(args, r, r["message"])
        return
    d = call("update", action="check" if args.check else "status", timeout=60 if args.check else 30)
    out(args, d, update_text(d))


def resolve_label(name):
    """Exact label via DAAS when it is running, else the name as given (for files)."""
    try:
        return call("show", strategy=name, timeout=10)["label"]
    except NotRunning:
        return name


def window(args, label, entries):
    """(since, description): --since / --days / --all, else a lab strategy's last change, else all."""
    if getattr(args, "all", False):
        return None, "all"
    if getattr(args, "since", None):
        try:
            return lab.parse_since(args.since), "since " + args.since
        except ValueError as e:
            die(str(e))
    if getattr(args, "days", None):
        start = datetime.now().replace(hour=0, minute=0, second=0, microsecond=0) - timedelta(days=args.days - 1)
        return start, "last %d day(s)" % args.days
    st = lab.experiment_state(entries, label)
    if st["changed"]:
        return datetime.strptime(st["changed"], "%Y-%m-%d %H:%M:%S"), "since last change " + st["changed"]
    return None, "all"


def num(x, fmt="{:,.2f}"):
    return "-" if x is None else fmt.format(x)


def cmd_stats(args):
    home = daas_home()
    entries = lab.journal_read(home)
    rows, data = [], []
    flush()
    for name in args.strategies:
        label = resolve_label(name)
        since, desc = window(args, label, entries)
        s = lab.stats(lab.filter_deals(lab.read_deals(lab.strategy_dir(home, "Deals", label)), since))
        s.update(strategy=label, window=desc)
        data.append(s)
        rows.append([label, desc, s["trades"], num(s["win_rate"], "{:.1f}%"), pl(s["net"]),
                     num(s["profit_factor"]), pl(s["exp_per_lot"]), num(s["max_dd_per_lot"]),
                     num(s["t_stat"]), num(s["avg_hold_min"], "{:.0f}m"), num(s["trades_per_hour"])])
    out(args, data, table(rows, ["Strategy", "Window", "Trades", "Win", "Net", "PF", "Exp/lot",
                                 "MaxDD/lot", "t", "Hold", "Tr/h"]) +
        "\n\nExp/lot = average profit per trade per 1 lot; t = Exp/lot / standard error (|t| < 2: not yet significant).")


def cmd_analyze(args):
    home = daas_home()
    label = resolve_label(args.strategy)
    folder = lab.strategy_dir(home, "Logs", label)
    live = memory_lines(("strategy", label), 100000)
    if not folder and not live:
        die("no log for '%s' yet" % label)
    since, desc = window(args, label, lab.journal_read(home))
    a = lab.analyze_log(lab.read_log_lines(folder, since, live))
    a.update(strategy=label, window=desc)
    if args.json:
        print(json.dumps(a, indent=2, ensure_ascii=False))
        return
    pairs = [("Strategy", label), ("Window", "%s  (%s .. %s)" % (desc, a["first"], a["last"])),
             ("Starts / stops", "%d / %d" % (a["starts"], a["stops"])),
             ("Signals", "%d  (buy %d, sell %d)" % (a["signals"], a["buy_signals"], a["sell_signals"])),
             ("Signal difference", "avg %s, median %s points" % (num(a["signal_diff_avg"]), num(a["signal_diff_median"]))),
             ("Spread at signal", "fast %s / slow %s" % (num(a["spread_fast_avg"]), num(a["spread_slow_avg"]))),
             ("Entries", "%d, exec avg %s ms (max %s), slippage avg %s" % (
                 a["opened"], num(a["open_exec_ms_avg"]), num(a["open_exec_ms_max"], "{}"), num(a["open_slippage_avg"]))),
             ("Exits", "%d, exec avg %s ms, slippage avg %s" % (a["closed"], num(a["close_exec_ms_avg"]), num(a["close_slippage_avg"]))),
             ("Exit reasons", ", ".join("%s %d" % kv_ for kv_ in a["exit_reasons"].items()) or "-"),
             ("Problems", a["problems"])]
    text = kv(pairs)
    if a["problem_samples"]:
        text += "\n\nRecent problems:\n" + "\n".join("  " + p for p in a["problem_samples"])
    print(text)


# --------------------------------------------------------------------------- scan (arbitrability)

def scan_text(s, just_started=False):
    if not s or not s.get("folder"):
        return "No scan yet. Start one: daas scan start FAST SLOW [SYMBOL ...]"
    state = "running until %s" % s["ends"] if s["running"] else "finished %s (%s)" % (s["stopped"], s["stop_reason"])
    rows = [[p["name"], p["fast"] + (" (scan)" if p.get("fast_temporary") else ""),
             p["slow"] + (" (scan)" if p.get("slow_temporary") else ""), p["fast_quotes"], p["slow_quotes"]]
            for p in s["pairs"]]
    text = kv([("Scan", os.path.basename(s["folder"])), ("Sessions", "%s (fast) vs %s (slow)" % (s["fast"], s["slow"])),
               ("Started", s["started"]), ("State", state)])
    text += "\n\n" + table(rows, ["Symbol", "Fast name", "Slow name", "Fast quotes", "Slow quotes"],
                           ["left", "left", "left", "right", "right"])
    silent = [p["name"] for p in s["pairs"]
              if s["running"] and not just_started and (p["fast_quotes"] == 0 or p["slow_quotes"] == 0)]
    if silent:
        text += "\n\nNo prices yet from one side for: %s (market closed?)" % ", ".join(silent)
    if s.get("notes"):
        text += "\n\nNotes:\n" + "\n".join("  " + n for n in s["notes"])
    return text


def scan_discover(args, refresh=False):
    """Both sessions' symbols paired (DAAS lists them on a worker thread: a FIX symbol list is a round trip)."""
    d = call("scan-discover", fast=args.fast, slow=args.slow, refresh=refresh or None)
    deadline = time.time() + 40
    while not d["done"]:
        if time.time() > deadline:
            die("DAAS did not finish listing the symbols within 40 s")
        time.sleep(0.5)
        d = call("scan-discover", fast=args.fast, slow=args.slow)
    if d.get("error"):
        die("symbol discovery failed: " + d["error"])
    return d


def cmd_scan_symbols(args):
    d = scan_discover(args, refresh=args.refresh)
    rows = [[p["name"], p["fast"], "yes" if p["fast_in_session"] else "scan only", "yes" if p["slow_in_session"] else "scan only",
             "?" if p["digits"] < 0 else p["digits"]] for p in d["pairs"]]
    head = kv([("Fast", "%s: %d symbols (%s)" % (d["fast"], d["fast_symbols"], "full list" if d["fast_full_list"] else "session symbols only")),
               ("Slow", "%s: %d symbols (%s)" % (d["slow"], d["slow_symbols"], "full list" if d["slow_full_list"] else "session symbols only")),
               ("In both", len(rows))])
    text = head + "\n\n" + (table(rows, ["Symbol", "Fast name", "In %s" % d["fast"], "In %s" % d["slow"], "Digits"])
                            if rows else "No symbol is offered by both.")
    if d["notes"]:
        text += "\n\nNotes:\n" + "\n".join("  " + n for n in d["notes"])
    text += "\n\n'scan only' symbols are priced just while a scan runs; the sessions' settings are not changed."
    out(args, d, text)


def cmd_scan_start(args):
    scan_discover(args)
    r = call("scan-start", fast=args.fast, slow=args.slow, symbols=args.symbols, minutes=args.minutes)
    text = scan_text(r, just_started=True)
    for name, st in (("fast", r["fast_status"]), ("slow", r["slow_status"])):
        if st != "CONNECTED":
            text += "\n" + paint("WARNING: the %s session is %s" % (name, st.lower()), "33")
    if not r.get("strategies"):
        text += "\n" + paint("Note: no OneLeg strategy trades on %s, so the report will have no real slippage for it" % args.slow, "33")
    text += "\n\nWhen it is done: daas scan report --multiplier PERCENT   (e.g. 200 = DiffToOpen at twice the spread)"
    out(args, r, text)


def cmd_scan_stop(args):
    r = call("scan-stop")
    out(args, r, scan_text(r))


def cmd_scan_status(args):
    r = call("scan-status")
    out(args, r, scan_text(r))


def cmd_scan_list(args):
    scans = scan.list_scans(daas_home())
    rows = [[i + 1, s["name"], "%s vs %s" % (s["fast"], s["slow"]), s["started"], s.get("stopped") or "running",
             len(s["pairs"])] for i, s in enumerate(scans)]
    out(args, scans, table(rows, ["#", "Scan", "Sessions", "Started", "Ended", "Symbols"]) if rows else
        "No scans yet. Start one: daas scan start FAST SLOW [SYMBOL ...]")


def pick_scan(home, which):
    scans = scan.list_scans(home)
    if not scans:
        die("no scans in %s" % scan.scans_dir(home))
    if not which:
        return scans[-1]
    if which.isdigit() and 1 <= int(which) <= len(scans):
        return scans[int(which) - 1]
    hits = [s for s in scans if which.lower() in s["name"].lower()]
    if len(hits) != 1:
        die("scan '%s' %s (see: daas scan list)" % (which, "matches several" if hits else "not found"))
    return hits[0]


def scan_real_fills(home, s):
    """Real fills per broker symbol from the logs of the strategies that traded on the scan's slow session."""
    flush()
    rows, digits = [], {}
    for st in s.get("strategies") or []:
        for i in st["instruments"]:
            digits[i["broker"].upper()] = i["digits"]
        folder = lab.strategy_dir(home, "Logs", st["label"])
        rows += lab.read_log_lines(folder, None, memory_lines(("strategy", st["label"]), 100000))
    return scan.real_fills(rows, digits), [st["label"] for st in s.get("strategies") or []]


def cmd_scan_report(args):
    home = daas_home()
    s = pick_scan(home, args.scan)
    fills, sources = scan_real_fills(home, s)
    only = {x.upper() for x in args.symbol} if args.symbol else None
    results = []
    for p in s["pairs"]:
        if only and p["name"].upper() not in only:
            continue
        r = scan.analyze_pair(os.path.join(s["path"], p["file"]), p["digits"], args.multiplier, args.hold, args.window,
                              fills.get(p["slow"].upper()))
        r.update(symbol=p["name"], fast=p["fast"], slow=p["slow"])
        results.append(r)
    order = {"ARBITRABLE": 0, "PROBABLY": 1, "UNKNOWN": 2, "NOT ENOUGH DATA": 3, "NOT ARBITRABLE": 4, "NO PRICES": 5}
    results.sort(key=lambda r: (order.get(r["verdict"], 9), -(r.get("net") or r.get("gross") or -1e9)))
    data = dict(scan=s["name"], fast=s["fast"], slow=s["slow"], multiplier=args.multiplier, hold_s=args.hold,
                window_s=args.window, real_fills_from=sources, symbols=results)
    if args.json:
        print(json.dumps(data, indent=2))
        return
    f0 = lambda x: "-" if x is None else "{:.0f}".format(x)
    colour = {"ARBITRABLE": "32", "PROBABLY": "32", "UNKNOWN": "33", "NOT ENOUGH DATA": "33", "NOT ARBITRABLE": "31",
              "NO PRICES": "90"}
    gap = lambda x: "-" if x is None else (">=%d" % x if x >= scan.GAP_LOOK_MS else "%.0f" % x)
    rows = []
    for r in results:
        if r["verdict"] == "NO PRICES":
            rows.append([r["symbol"], "", "", "", "", "", "", "", "", "", paint(r["verdict"], colour[r["verdict"]])])
            continue
        rows.append([r["symbol"], f0(r["spread"]), r["diff_to_open"], "%d (%.1f/h)" % (r["signals"], r["per_hour"]),
                     gap(r["gap_ms"]), f0(r.get("fill_ms")), f0(r["gross"]),
                     "-" if r.get("slippage") is None else "%.0f (%d)" % (r["slippage"], r["real_trades"]),
                     f0(r.get("net")), f0(r.get("net_per_hour")), paint(r["verdict"], colour[r["verdict"]])])
    text = kv([("Scan", "%s  (%s fast vs %s slow, %.0f min)" % (s["name"], s["fast"], s["slow"],
                                                                  max([r.get("minutes") or 0 for r in results] or [0]))),
               ("DiffToOpen", "spread x %g%%" % args.multiplier),
               ("Exit", "%g s after the signal" % args.hold),
               ("Real fills", ", ".join(sources) if sources else "none (no OneLeg strategy on %s)" % s["slow"])])
    text += "\n\n" + table(rows, ["Symbol", "Spread", "DiffToOpen", "Signals", "Gap ms", "Fill ms", "Gross",
                                  "Slippage (trades)", "Net", "Net/hour", "Result"],
                           ["left"] + ["right"] * 9 + ["left"])
    text += "\n\n" + "\n".join("%-10s %s" % (r["symbol"], r["reason"]) for r in results)
    text += ("\n\nAll values in the broker's points. Spread = median broker spread; DiffToOpen = spread x multiplier.\n"
             "Gross = average points per signal at the broker's prices of the moment (spread paid, no slippage).\n"
             "Slippage = average real entry + exit slippage of the strategies' trades on this broker for the symbol.\n"
             "Net = Gross - Slippage. Gap ms = how long a signal's gap stays above the spread (median); "
             "Fill ms = real fill time (median).\n"
             "ARBITRABLE = Net > 0 with %d+ signals and t >= 2; UNKNOWN = fewer than %d real trades to know the slippage;\n"
             "fewer than %d signals: NOT ENOUGH DATA under %d min of recording, NOT ARBITRABLE (too rare) beyond."
             % (scan.MIN_SIGNALS, scan.MIN_REAL_TRADES, scan.MIN_SIGNALS, scan.MIN_MINUTES))
    print(text)


def board_rows(home, min_trades):
    flush()
    st = call("status")
    entries = lab.journal_read(home)
    rows = []
    for s in st["strategies"]:
        if not s["lab"]:
            continue
        e = lab.experiment_state(entries, s["label"])
        since = datetime.strptime(e["changed"], "%Y-%m-%d %H:%M:%S") if e["changed"] else None
        v = lab.stats(lab.filter_deals(lab.read_deals(lab.strategy_dir(home, "Deals", s["label"])), since))
        b = (lab.stats(lab.filter_deals(lab.read_deals(lab.strategy_dir(home, "Deals", e["parent"])), since))
             if e["parent"] else None)
        delta = (round(v["exp_per_lot"] - b["exp_per_lot"], 2)
                 if b and v["exp_per_lot"] is not None and b["exp_per_lot"] is not None else None)
        if v["trades"] < min_trades:
            verdict = "collecting %d/%d" % (v["trades"], min_trades)
        elif delta is None:
            verdict = "no baseline"
        elif delta > 0 and (v["t_stat"] or 0) >= 1.5:
            verdict = "promising"
        elif delta < 0:
            verdict = "worse"
        else:
            verdict = "inconclusive"
        rows.append(dict(strategy=s["label"], health=s["health"], status=s["status"], orders=s["orders"],
                         pnl=s["pnl"], parent=e["parent"], since=e["changed"], changes=e["changes"],
                         variant=v, baseline=b, delta_exp_per_lot=delta, verdict=verdict))
    return rows


def cmd_lab_board(args):
    home = daas_home()
    cfg = lab_cfg()
    rows = board_rows(home, args.min_trades)
    if args.json:
        print(json.dumps(dict(limits=cfg, variants=rows), indent=2, ensure_ascii=False))
        return
    if not rows:
        print("No lab strategies. Create one: daas lab new BASE NAME SETTING=VALUE ...")
    else:
        body = []
        for r in rows:
            v, b = r["variant"], r["baseline"] or {}
            changes = "; ".join("%s %s->%s" % (k, ov[0], ov[1]) if isinstance(ov, list) else "%s=%s" % (k, ov)
                                for k, ov in r["changes"].items()) or "(same as parent)"
            body.append([r["strategy"], health(r), r["parent"] or "", (r["since"] or "")[5:16], v["trades"],
                         num(v["win_rate"], "{:.0f}%"), pl(v["exp_per_lot"]), pl(b.get("exp_per_lot")),
                         pl(r["delta_exp_per_lot"]), num(v["profit_factor"]), num(v["max_dd_per_lot"]),
                         num(v["t_stat"]), r["verdict"], changes])
        print(table(body, ["Variant", "Status", "Parent", "Since", "Trades", "Win", "Exp/lot", "Parent",
                           "Delta", "PF", "MaxDD/lot", "t", "Verdict", "Changes"]))
        print("\nBoth columns use only trades opened since the variant's last change, so they "
              "compare the same market window. Exp/lot = profit per trade per 1 lot.")
    print("Lab limits: %d/%d variants, max %s lots, sessions %s  (%s)"
          % (len(rows), cfg["max_strategies"], cfg["max_lots"], ", ".join(cfg["sessions"]) or "NONE", cfg["file"]))


def cmd_lab_new(args):
    home = daas_home()
    assigns = []
    for a in args.assign:
        if "=" not in a:
            die("expected SETTING=VALUE, got %r" % a)
        k, v = a.split("=", 1)
        assigns.append((k.strip(), v.strip()))
    r = call("clone", strategy=args.base, name=args.name)
    label = r["label"]
    changes = {}
    try:
        for k, v in assigns:
            res = set_value(label, k, v, args.item)
            if args.item:
                res["item"] = args.item
            changes[change_key(res)] = [res["old"], res["new"]]
    except (CommandFailed, NotRunning) as e:
        try:
            call("delete", strategy=label)
        except (CommandFailed, NotRunning):
            pass
        raise CommandFailed("%s - variant not created" % e)
    lab.journal_add(home, "new", label, parent=r["parent"], changes=changes, capped=r["capped"] or None,
                    note=args.note)
    lines = [r["message"]] + ["  %s: %s -> %s" % (k, ov[0], ov[1]) for k, ov in changes.items()]
    if args.start:
        s = call("start", strategy=label)
        lab.journal_add(home, "start", label)
        lines.append(result_text(s))
    out(args, dict(r, changes=changes), "\n".join(lines))


def cmd_lab_note(args):
    label = resolve_label(args.strategy)
    e = lab.journal_add(daas_home(), "note", label, note=" ".join(args.text))
    out(args, e, "Noted for %s." % label)


def cmd_lab_journal(args):
    entries = lab.journal_read(daas_home())
    if args.strategy:
        label = resolve_label(args.strategy).lower()
        entries = [e for e in entries if e.get("strategy", "").lower() == label]
    entries = entries[-args.lines:] if args.lines else entries
    if args.json:
        print(json.dumps(entries, indent=2, ensure_ascii=False))
        return
    rows = []
    for e in entries:
        detail = []
        if e.get("parent"):
            detail.append("from " + e["parent"])
        for k, v in (e.get("changes") or {}).items():
            detail.append("%s %s->%s" % (k, v[0], v[1]) if isinstance(v, list) else "%s=%s" % (k, v))
        if e.get("capped"):
            detail.append("capped: " + ", ".join(e["capped"]))
        if e.get("result"):
            res = e["result"]
            detail.append("result: %s trades, exp/lot %s, PF %s" % (res.get("trades"), res.get("exp_per_lot"), res.get("profit_factor")))
        if e.get("note"):
            detail.append('"' + e["note"] + '"')
        rows.append([e["t"], e["event"], e["strategy"], "; ".join(detail)])
    print(table(rows, ["Time", "Event", "Strategy", "Details"]) if rows else "Journal is empty.")


def cmd_lab_retire(args):
    home = daas_home()
    s = call("show", strategy=args.strategy)
    label = s["label"]
    if not s["lab"]:
        die("'%s' is not a lab strategy" % label)
    if s["orders"] > 0:
        if not args.flatten:
            die("'%s' has %d open order(s): wait for them to close, or pass --flatten" % (label, s["orders"]))
        call("flatten", strategy=label)
        deadline = time.time() + 60
        while time.time() < deadline:
            time.sleep(2)
            s = call("show", strategy=label)
            if s["orders"] == 0:
                break
        else:
            die("'%s' still has %d open order(s) after flatten; not retired" % (label, s["orders"]))
    if s["running"]:
        call("stop", strategy=label)
    flush(label)
    e = lab.experiment_state(lab.journal_read(home), label)
    since = datetime.strptime(e["changed"], "%Y-%m-%d %H:%M:%S") if e["changed"] else None
    result = lab.stats(lab.filter_deals(lab.read_deals(lab.strategy_dir(home, "Deals", label)), since))
    call("delete", strategy=label)
    lab.journal_add(home, "retire", label, note=args.note,
                    result={k: result[k] for k in ("trades", "win_rate", "net", "exp_per_lot", "profit_factor", "t_stat")})
    out(args, result, "Retired '%s' (%d trades, exp/lot %s). Its logs and deals stay on disk."
        % (label, result["trades"], num(result["exp_per_lot"])))


def cmd_lab_limits(args):
    cfg = lab_cfg()
    out(args, cfg, kv([("Config file", cfg["file"]), ("Name prefix", cfg["prefix"]),
                       ("Max variants", cfg["max_strategies"]), ("Max lots", cfg["max_lots"]),
                       ("Allowed sessions", ", ".join(cfg["sessions"]) or "NONE (lab strategies cannot start)")]))


def cmd_watch(args):
    if args.json:
        die("watch does not support --json; use 'status --json' in a loop")
    try:
        while True:
            try:
                text = status_text(call("status"))
            except (NotRunning, CommandFailed) as e:
                text = paint("DAAS unreachable: %s" % e, "31")
            sys.stdout.write("\033[2J\033[H" if COLOR else "")
            if not COLOR:
                os.system("cls" if os.name == "nt" else "clear")
            print(text + "\n\nrefresh %ss - Ctrl+C to quit" % args.interval)
            sys.stdout.flush()
            time.sleep(args.interval)
    except KeyboardInterrupt:
        print()


# --------------------------------------------------------------------------- commands (files)

def find_dir(parent, name, what):
    """Folder under parent matching name exactly, case-insensitively, or as a unique part."""
    if not os.path.isdir(parent):
        die("%s folder not found: %s (set DAAS_HOME)" % (what, parent))
    dirs = [d for d in os.listdir(parent) if os.path.isdir(os.path.join(parent, d))]
    for d in dirs:
        if d.lower() == name.lower():
            return os.path.join(parent, d)
    part = [d for d in dirs if name.lower() in d.lower()]
    if len(part) == 1:
        return os.path.join(parent, part[0])
    return part or None


def log_sources(home, name, side):
    """What to read for `logs NAME`: list of (label, file or None, ("session", name, side) |
    ("strategy", label)). Files lag behind DAAS's in-memory log, which is merged in when
    DAAS is running."""
    logs = os.path.join(home, "Logs")
    sessions = os.path.join(logs, "sessions")
    hit = find_dir(sessions, name, "Logs\\sessions") if os.path.isdir(sessions) else None
    if isinstance(hit, str):
        session = os.path.basename(hit)
        out_ = []
        for s in ([side] if side else ["quote", "trade"]):
            path = os.path.join(hit, s, "current_logs.txt")
            out_.append((session + "/" + s, path if os.path.isfile(path) else None, ("session", session, s)))
        return out_
    try:
        label = call("show", strategy=name, timeout=10)["label"]
    except NotRunning:
        label = None
    except CommandFailed:
        label = None
    folder = lab.strategy_dir(home, "Logs", label) if label else None
    if not label:
        hit2 = find_dir(logs, name, "Logs") if os.path.isdir(logs) else None
        if isinstance(hit2, str) and os.path.basename(hit2).lower() != "sessions":
            folder, label = hit2, os.path.basename(hit2)
    if label:
        path = os.path.join(folder, "current_logs.txt") if folder else None
        return [(label, path if path and os.path.isfile(path) else None, ("strategy", label))]
    options = ([d for d in os.listdir(logs) if d.lower() != "sessions"] if os.path.isdir(logs) else []) + \
              (["session " + d for d in os.listdir(sessions)] if os.path.isdir(sessions) else [])
    die("no log for '%s' (have: %s)" % (name, ", ".join(options)))


# FIX logon fields that carry credentials: Username, Password, NewPassword, RawData.
FIX_SECRET = re.compile(r"(^|[\x01|])(553|554|925|96)=[^\x01|]*")


def clean_log_line(line):
    line = FIX_SECRET.sub(r"\1\2=***", line)
    return line.replace("\x01", "|")


def head_lines(path, n):
    """DAAS writes its logs newest-first: the first n lines are the latest n."""
    lines = []
    if not path:
        return lines
    with open(path, encoding="utf-8", errors="replace") as f:
        for line in f:
            line = line.rstrip("\r\n")
            if line:
                lines.append(clean_log_line(line))
                if len(lines) >= n:
                    break
    return lines


def memory_lines(source, n):
    """Newest-first lines DAAS holds in memory and has not written to disk yet ([] if unreachable)."""
    try:
        if source[0] == "session":
            raw = call("log", session=source[1], lines=n, timeout=10)[source[2]]
        else:
            raw = call("log", strategy=source[1], lines=n, timeout=10)["lines"]
    except (NotRunning, CommandFailed):
        return []
    return [clean_log_line(l) for l in raw if l and l.strip()]


def _line_time(line):
    m = lab._TS.match(line)
    if not m:
        return datetime.min
    dd, mm, yy, h, mi, s, ms, _ = m.groups()
    return datetime(int(yy), int(mm), int(dd), int(h), int(mi), int(s), int((ms or "0").ljust(3, "0")) * 1000)


def latest_lines(path, source, n):
    """Latest n lines (newest first) from the file and DAAS's memory combined."""
    seen, merged = set(), []
    for line in memory_lines(source, n) + head_lines(path, n):
        if line not in seen:
            seen.add(line)
            merged.append(line)
    merged.sort(key=_line_time, reverse=True)
    return merged[:n]


def cmd_logs(args):
    sources = log_sources(daas_home(), args.name, args.side)
    if args.json:
        print(json.dumps({label: list(reversed(latest_lines(p, src, args.lines))) for label, p, src in sources}, indent=2))
        return
    many = len(sources) > 1
    last_top = {}
    for label, path, src in sources:
        lines = latest_lines(path, src, args.lines)
        last_top[label] = lines[0] if lines else None
        if args.grep:
            lines = [l for l in lines if args.grep.lower() in l.lower()]
        if many:
            print(paint("== %s ==" % label, "36"))
        print("\n".join(reversed(lines)) if lines else "(empty)")
    if not args.follow:
        return
    try:
        while True:
            time.sleep(1)
            for label, path, src in sources:
                fresh = []
                for line in latest_lines(path, src, 500):
                    if line == last_top[label]:
                        break
                    fresh.append(line)
                if fresh:
                    last_top[label] = fresh[0]
                    if args.grep:
                        fresh = [l for l in fresh if args.grep.lower() in l.lower()]
                    for line in reversed(fresh):
                        print(("[%s] " % label if many else "") + line)
                    sys.stdout.flush()
    except KeyboardInterrupt:
        pass


def parse_deal_time(s):
    for fmt in ("%Y.%m.%d %H.%M.%S", "%Y.%m.%d %H:%M:%S"):
        try:
            return datetime.strptime(s.strip(), fmt)
        except ValueError:
            pass
    return None


def read_deals(folder):
    deals = {}
    for path in glob.glob(os.path.join(folder, "closed_orders*.csv")):
        with open(path, encoding="utf-8", errors="replace") as f:
            for row in csv.reader(f, delimiter=";"):
                if len(row) < 10 or row[0].startswith("ClientOrderId"):
                    continue
                try:
                    d = dict(id=row[0], opened=parse_deal_time(row[1]), type=row[2], side=row[3],
                             volume=float(row[4]), symbol=row[5], open=row[6],
                             closed=parse_deal_time(row[7]), close=row[8], profit=float(row[9]))
                except ValueError:
                    continue
                if d["closed"]:
                    deals[(d["id"], row[7])] = d
    return sorted(deals.values(), key=lambda d: d["closed"])


def cmd_deals(args):
    home = daas_home()
    flush()
    folder = find_dir(os.path.join(home, "Deals"), args.strategy, "Deals")
    if not isinstance(folder, str):
        have = ", ".join(folder) if folder else ", ".join(os.listdir(os.path.join(home, "Deals")))
        die("no deals folder for '%s' (have: %s)" % (args.strategy, have))
    deals = read_deals(folder)
    today = datetime.now().replace(hour=0, minute=0, second=0, microsecond=0)
    if args.all:
        label = "all recorded"
    elif args.days:
        start = today - timedelta(days=args.days - 1)
        deals = [d for d in deals if d["closed"] >= start]
        label = "last %d day(s)" % args.days
    else:
        deals = [d for d in deals if d["closed"] >= today]
        label = "today " + today.strftime("%Y-%m-%d")
    wins = [d for d in deals if d["profit"] > 0]
    losses = [d for d in deals if d["profit"] < 0]
    total = round(sum(d["profit"] for d in deals), 2)
    summary = dict(strategy=os.path.basename(folder), range=label, trades=len(deals), wins=len(wins),
                   losses=len(losses), net=total,
                   win_rate=round(100.0 * len(wins) / len(deals), 1) if deals else None)
    if args.json:
        print(json.dumps(dict(summary, deals=[dict(d, opened=d["opened"].isoformat() if d["opened"] else None,
                                                     closed=d["closed"].isoformat()) for d in deals]), indent=2))
        return
    shown = deals if args.limit == 0 else deals[-args.limit:]
    rows = [[d["id"], d["opened"].strftime("%Y-%m-%d %H:%M:%S") if d["opened"] else "", d["symbol"], d["side"],
             "%g" % d["volume"], d["open"], d["closed"].strftime("%Y-%m-%d %H:%M:%S"), d["close"], pl(d["profit"])]
            for d in shown]
    parts = ["Closed orders of '%s' - %s (DAAS local time, profit as recorded by DAAS)" % (summary["strategy"], label)]
    parts.append(table(rows, ["Order", "Opened", "Symbol", "Side", "Lots", "Open", "Closed", "Close", "Profit"],
                       ["left", "left", "left", "left", "right", "right", "left", "right", "right"])
                 if rows else "No closed orders in this range.")
    if len(shown) < len(deals):
        parts.append("(showing last %d of %d; --limit 0 for all)" % (len(shown), len(deals)))
    wr = "" if summary["win_rate"] is None else ", %.1f%%" % summary["win_rate"]
    parts.append("\nNet %s  |  %d trades (%d W / %d L%s)" % (pl(total), len(deals), len(wins), len(losses), wr))
    print("\n".join(parts))


# --------------------------------------------------------------------------- main

def main():
    def global_flags(default):
        g = argparse.ArgumentParser(add_help=False, argument_default=default)
        g.add_argument("--json", action="store_true", help="machine-readable output")
        g.add_argument("--no-color", action="store_true", help="disable colours")
        g.add_argument("--instance", metavar="NAME",
                       help="talk to the named DAAS copy (its instance.txt / DAAS_INSTANCE); default: the unnamed copy")
        return g

    # Flags work before or after the command; SUPPRESS keeps a subcommand's defaults from
    # overwriting a flag given before it (daas --json status).
    common = global_flags(argparse.SUPPRESS)
    p = argparse.ArgumentParser(prog="daas", parents=[global_flags(None)],
                                description="Command line for DAAS by @MelodyTrady.",
                                epilog="STRATEGY = exact name, number from 'daas status', or a unique part of "
                                       "the name. Env: DAAS_HOME (DAAS folder, for logs/deals), "
                                       "DAAS_INSTANCE (same as --instance).")
    sub = p.add_subparsers(dest="cmd", metavar="COMMAND")

    def add(name, fn, help, aliases=()):
        sp = sub.add_parser(name, aliases=list(aliases), parents=[common], help=help)
        sp.set_defaults(fn=fn)
        return sp

    add("status", cmd_status, "strategies, health, PnL and sessions (default)", ["st"])
    add("ping", cmd_ping, "is DAAS running; app info")
    add("sessions", cmd_sessions, "broker/feed connections")
    add("show", cmd_show, "one strategy in detail").add_argument("strategy")
    add("start", cmd_start, "start a strategy").add_argument("strategy")
    for name, fn, help in (("stop", cmd_stop, "stop a strategy (confirms if orders are open)"),
                           ("flatten", cmd_flatten, "close all positions of a strategy (confirms)")):
        sp = add(name, fn, help)
        sp.add_argument("strategy")
        sp.add_argument("--yes", "-y", action="store_true", help="do not ask for confirmation")
    sp = add("stopall", cmd_stopall, "stop every running strategy (confirms)")
    sp.add_argument("--yes", "-y", action="store_true", help="do not ask for confirmation")

    sp = add("settings", cmd_settings, "list a strategy's settings")
    sp.add_argument("strategy")
    sp.add_argument("--item", "-i", help="instrument/pair number or name for per-instrument settings")
    sp.add_argument("--filter", "-f", help="only settings whose name/section contains this text")

    sp = add("set", cmd_set, "change a setting: daas set STRATEGY SETTING VALUE")
    sp.add_argument("strategy")
    sp.add_argument("setting", help="setting name (e.g. Lots), friendly name, or # from 'settings'")
    sp.add_argument("value", nargs="+")
    sp.add_argument("--item", "-i", help="instrument/pair number or name")

    sp = add("logs", cmd_logs, "show a strategy or session log", ["log"])
    sp.add_argument("name", help="strategy label or session name (e.g. FEED, Pepper)")
    sp.add_argument("--lines", "-n", type=int, default=40, help="number of latest lines (default 40)")
    sp.add_argument("--follow", "-f", action="store_true", help="keep printing new lines")
    sp.add_argument("--grep", "-g", help="only lines containing this text")
    side = sp.add_mutually_exclusive_group()
    side.add_argument("--quote", dest="side", action="store_const", const="quote", help="session: price feed log only")
    side.add_argument("--trade", dest="side", action="store_const", const="trade", help="session: trading log only")

    sp = add("deals", cmd_deals, "closed orders recorded by DAAS (default: today)")
    sp.add_argument("strategy")
    g = sp.add_mutually_exclusive_group()
    g.add_argument("--days", type=int, metavar="N", help="last N days incl. today")
    g.add_argument("--all", action="store_true", help="everything recorded")
    sp.add_argument("--limit", "-n", type=int, default=30, help="show the last N (0 = all, default 30)")

    sp = add("account", cmd_account, "broker account: balance, equity, margin, profit today / 7 days", ["acc"])
    sp.add_argument("--session", "-s", help="only this session")
    sp = add("positions", cmd_positions, "open positions at the broker, live P/L", ["pos"])
    sp.add_argument("--session", "-s", help="only this session")
    sp = add("history", cmd_history, "closed trades at the broker (default: today)", ["hist"])
    sp.add_argument("--session", "-s", help="only this session")
    g = sp.add_mutually_exclusive_group()
    g.add_argument("--days", type=int, metavar="N", help="last N days incl. today")
    g.add_argument("--since", metavar="T", help="from T: YYYY-MM-DD[ HH:MM] or 90m, 6h, 2d, 1w")
    sp.add_argument("--limit", "-n", type=int, default=30, help="list the last N trades (0 = all, default 30)")
    sp = add("tg", cmd_tg, "preview a read-only Telegram bot screen (nothing is sent or changed)")
    sp.add_argument("text", nargs="*", help="message, e.g. /account")
    sp.add_argument("--button", "-b", help="button data instead of a message, e.g. ps or hy:7")

    sp = add("watch", cmd_watch, "live status")
    sp.add_argument("--interval", "-n", type=float, default=5, help="seconds (default 5)")

    add("types", cmd_types, "strategy types: session settings, instrument symbols")
    sp = add("create", cmd_create, "create an empty strategy of a type (stopped)")
    sp.add_argument("type")
    sp.add_argument("name")
    sp.add_argument("--single", action="store_true", help="single-session variant (Lock, Statistical, Triangular)")
    sp.add_argument("--lab", action="store_true", help="create as a lab strategy (lab_ prefix, lab limits)")
    sp = add("symbols", cmd_symbols, "symbols a session offers (with prices)")
    sp.add_argument("session")
    sp.add_argument("--filter", "-f", help="only names containing this text")
    sp.add_argument("--limit", "-n", type=int, default=0, help="at most N per side")
    sp = add("session-add", cmd_session_add, "add a FIX price session (password: env DAAS_SESSION_PASSWORD or prompt)")
    sp.add_argument("name")
    sp.add_argument("--host", required=True)
    sp.add_argument("--port", type=int, required=True)
    sp.add_argument("--ssl", action="store_true")
    sp.add_argument("--user", required=True)
    sp.add_argument("--sender-comp", required=True)
    sp.add_argument("--sender-sub", default="QUOTE")
    sp.add_argument("--target-comp", required=True)
    sp.add_argument("--target-sub", default="QUOTE")
    sp.add_argument("--account", default="")
    sp.add_argument("--provider", default="CTRADER", help="FIX provider (default CTRADER)")
    sp.add_argument("--connect-on-startup", action="store_true")
    sp.add_argument("--symbol", action="append", default=[], metavar="ID:NAME:DIGITS",
                    help="symbol to add (repeatable)")
    sp = add("session-remove", cmd_session_remove, "remove a session (disconnected, used by no strategy)")
    sp.add_argument("name")
    sp.add_argument("--yes", "-y", action="store_true", help="do not ask for confirmation")
    sp = add("session-symbol-add", cmd_session_symbol_add, "add a symbol to a FIX session (disconnected)")
    sp.add_argument("session")
    sp.add_argument("id", type=int)
    sp.add_argument("symbol")
    sp.add_argument("digits", type=int)
    sp = add("session-symbol-remove", cmd_session_symbol_remove, "remove a symbol (name or id) from a FIX session")
    sp.add_argument("session")
    sp.add_argument("symbol")
    sp = add("add-item", cmd_add_item, "add an instrument / pair / ring: daas add-item NAME SYMBOL... [K=V ...]")
    sp.add_argument("strategy")
    sp.add_argument("symbols", nargs="+", help="symbol(s), as many as the type needs (see: daas types)")
    sp.add_argument("--label", help="pair / ring label")
    sp.add_argument("--set", dest="assign", action="append", default=[], metavar="K=V",
                    help="setting for the new item (repeatable)")
    sp = add("remove-item", cmd_remove_item, "remove an instrument (strategy stopped and flat)")
    sp.add_argument("strategy")
    sp.add_argument("item", help="item number or name")
    sp.add_argument("--yes", "-y", action="store_true")
    sp = add("export", cmd_export, "write a strategy's setup (type, sessions, settings, instruments) as JSON")
    sp.add_argument("strategy")
    sp.add_argument("--output", "-o", help="file (default: print)")
    sp = add("apply", cmd_apply, "create a strategy from a setup JSON file (stopped)")
    sp.add_argument("file")
    sp.add_argument("--name", help="strategy name (default: the file's name field)")
    sp.add_argument("--lab", action="store_true", help="create as a lab strategy")

    sp = add("exit", cmd_exit, "close DAAS normally (saves everything; confirms)")
    sp.add_argument("--yes", "-y", action="store_true", help="do not ask for confirmation")
    sp = add("update", cmd_update, "DAAS update from GitHub releases: status, --check, --apply (restarts DAAS)")
    g = sp.add_mutually_exclusive_group()
    g.add_argument("--check", action="store_true", help="look for a new release now")
    g.add_argument("--apply", action="store_true", help="download, verify and install it (DAAS closes and restarts)")
    sp.add_argument("--yes", "-y", action="store_true", help="do not ask for confirmation")
    add("connect", cmd_connect, "connect a session (like the app's Connect)").add_argument("session")
    add("disconnect", cmd_connect, "disconnect a session").add_argument("session")

    sp = add("diff", cmd_diff, "settings that differ between two strategies")
    sp.add_argument("a")
    sp.add_argument("b")

    def add_window(sp):
        g = sp.add_mutually_exclusive_group()
        g.add_argument("--since", metavar="T", help="YYYY-MM-DD[ HH:MM] or 90m / 6h / 2d / 1w")
        g.add_argument("--days", type=int, metavar="N", help="last N days incl. today")
        g.add_argument("--all", action="store_true", help="everything recorded")

    sp = add("stats", cmd_stats, "performance per strategy (default window: since last lab change, else all)")
    sp.add_argument("strategies", nargs="+", metavar="STRATEGY")
    add_window(sp)

    sp = add("analyze", cmd_analyze, "log mechanics: signals, fills, slippage, exit reasons, problems")
    sp.add_argument("strategy")
    add_window(sp)

    sp = add("clone", cmd_clone, "copy a strategy as a stopped lab strategy (lab_ prefix added)")
    sp.add_argument("source")
    sp.add_argument("name")

    sp = add("delete", cmd_delete, "delete a stopped, flat lab strategy (confirms)")
    sp.add_argument("strategy")
    sp.add_argument("--yes", "-y", action="store_true", help="do not ask for confirmation")

    lp = sub.add_parser("lab", parents=[common], help="strategy experiments (default: leaderboard)")
    lp.set_defaults(fn=cmd_lab_board, min_trades=20)
    lsub = lp.add_subparsers(dest="labcmd", metavar="LABCOMMAND")

    def ladd(name, fn, help):
        x = lsub.add_parser(name, parents=[common], help=help)
        x.set_defaults(fn=fn)
        return x

    x = ladd("board", cmd_lab_board, "leaderboard of variants vs their parents")
    x.add_argument("--min-trades", type=int, default=20, help="trades needed before a verdict (default 20)")
    x = ladd("new", cmd_lab_new, "create a variant: daas lab new BASE NAME SETTING=VALUE ...")
    x.add_argument("base")
    x.add_argument("name", help="variant name (lab_ prefix is added)")
    x.add_argument("assign", nargs="*", metavar="SETTING=VALUE")
    x.add_argument("--item", "-i", help="instrument for the settings (default: auto for single-instrument strategies)")
    x.add_argument("--note", help="hypothesis being tested")
    x.add_argument("--start", action="store_true", help="start it right away")
    x = ladd("note", cmd_lab_note, "add a note (hypothesis, conclusion) to the journal")
    x.add_argument("strategy")
    x.add_argument("text", nargs="+")
    x = ladd("journal", cmd_lab_journal, "experiment history")
    x.add_argument("strategy", nargs="?")
    x.add_argument("--lines", "-n", type=int, default=40, help="last N entries (0 = all)")
    x = ladd("retire", cmd_lab_retire, "stop and delete a variant, recording its result")
    x.add_argument("strategy")
    x.add_argument("--flatten", action="store_true", help="close its open orders first")
    x.add_argument("--note", help="conclusion")
    ladd("limits", cmd_lab_limits, "show the lab limits")

    sp = sub.add_parser("scan", parents=[common], help="record two sessions' prices and test which symbols are arbitrable")
    sp.set_defaults(fn=cmd_scan_status)
    ssub = sp.add_subparsers(dest="scancmd", metavar="SCANCOMMAND")

    def sadd(name, fn, help):
        x = ssub.add_parser(name, parents=[common], help=help)
        x.set_defaults(fn=fn)
        return x

    x = sadd("symbols", cmd_scan_symbols, "symbols both sessions can price (full lists where the connection gives one)")
    x.add_argument("fast", help="fast price session, e.g. FEED")
    x.add_argument("slow", help="slow broker session, e.g. BlueGuardian")
    x.add_argument("--refresh", action="store_true", help="ask the connections again (lists are kept 10 minutes)")
    x = sadd("start", cmd_scan_start, "record prices: daas scan start FAST SLOW [SYMBOL ...] (default: every common symbol)")
    x.add_argument("fast", help="fast price session, e.g. FEED")
    x.add_argument("slow", help="slow broker session, e.g. BlueGuardian")
    x.add_argument("symbols", nargs="*", help="only these symbols (either session's name, e.g. US100 or NAS100)")
    x.add_argument("--minutes", "-m", type=int, default=60, help="how long to record (default 60, max 1440)")
    sadd("stop", cmd_scan_stop, "stop the running scan (keeps what it recorded)")
    sadd("status", cmd_scan_status, "the running or last scan, quotes recorded per symbol")
    sadd("list", cmd_scan_list, "recorded scans")
    x = sadd("report", cmd_scan_report, "arbitrable or not per symbol: spread, DiffToOpen, signals, real slippage, latency")
    x.add_argument("scan", nargs="?", help="scan number or name part from 'daas scan list' (default: the latest)")
    x.add_argument("--multiplier", "-m", type=float, required=True, metavar="PERCENT",
                   help="DiffToOpen = spread x PERCENT/100 per symbol (e.g. 200: spread 200 -> DiffToOpen 400)")
    x.add_argument("--hold", type=float, default=30, help="seconds a position is held (default 30, like MinOrdLifetime)")
    x.add_argument("--window", type=int, default=60, help="seconds averaged for the offset (default 60)")
    x.add_argument("--symbol", "-s", action="append", help="only this symbol (repeatable)")

    args = p.parse_args()
    if not getattr(args, "fn", None):
        args.fn = cmd_status
    if not hasattr(args, "yes"):
        args.yes = False

    global INSTANCE
    raw_instance = args.instance if args.instance is not None else os.environ.get("DAAS_INSTANCE", "")
    INSTANCE = clean_instance(raw_instance)
    if raw_instance.strip() and not INSTANCE:
        die("instance name '%s' has no letters, digits, - or _" % raw_instance.strip(), 1)

    global COLOR
    COLOR = (not args.no_color and not args.json and sys.stdout.isatty()
             and "NO_COLOR" not in os.environ and enable_ansi())
    try:
        sys.stdout.reconfigure(errors="replace")
    except (AttributeError, ValueError):
        pass

    try:
        args.fn(args)
    except NotRunning as e:
        die(str(e), 2)
    except CommandFailed as e:
        die(str(e), 1)


if __name__ == "__main__":
    main()
