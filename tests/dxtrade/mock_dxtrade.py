"""Fake DXtrade web platform for the connector test (tests/dxtrade/Program.cs). Standard library only.

Trimmed from the DXtrade mock of the EasyFIX bridge (github.com/vincy2002/Tradelocker, dxmock.py): the same login,
csrf page, Atmosphere websocket (/client/connector, "length|json" messages), /api/marketdata, /api/charts,
/api/orders/single and /api/positions/close. Order results are pushed on the websocket as ORDERS + POSITIONS.
Message shapes are the bridge's (only QUOTE and the request bodies were seen on a real server).

Test control (not part of DXtrade):  GET /_test/state   POST /_test/set {key: value}
                                      POST /_test/brokerclose {"code": ...}   POST /_test/kick (drop websockets)
Usage: python mock_dxtrade.py PORT   (prints "ready" when listening)
"""
import base64
import hashlib
import json
import queue
import struct
import sys
import threading
import time
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

USER, PASSWORD, DOMAIN = "user", "secret", "default"
IDS = {"UKOIL": 11, "XAUUSD": 12, "BTCUSD": 1870, "NAS100": 14}
M = {"posts": [], "closes": [], "puts": [], "chart_puts": [], "charts": set(), "positions": {}, "next": 5107114,
     "fill_px": 100.5, "close_px": 101.25, "reject": False, "silent": False, "no_rid": False, "delay": 0.02,
     "ws": [], "logins": 0, "cookie": "JSESSIONID=sess0", "expire": False, "ws_opens": 0, "keepalives": 0}
LOCK = threading.Lock()


def atm(obj):
    s = json.dumps(obj, separators=(",", ":"))
    return f"{len(s)}|{s}"


def ws_text(txt):
    b = txt.encode()
    n = len(b)
    return bytes([0x81]) + (bytes([n]) if n < 126 else b"\x7e" + struct.pack(">H", n) if n < 65536
                            else b"\x7f" + struct.pack(">Q", n)) + b


def positions_msg():
    return {"accountId": "21351", "type": "POSITIONS", "body": [
        {"uid": c, "accountId": "21351", "positionKey": {"instrumentId": p["iid"], "positionCode": c},
         "quantity": p["qty"], "costBasis": p["px"], "time": p.get("time", 1)} for c, p in M["positions"].items()]}


def hello():
    return "40|909ae2e0-e30f-44ee-a334-dd9b58095eff|0||" + atm(
        {"accountId": None, "type": "ACCOUNTS", "body": {"currentAccount": {"id": "21351", "baseCurrencyISO": "USD"}}}) + atm(
        {"accountId": None, "type": "TRADE_STATUSES",
         "body": [{"symbol": s, "instrumentId": i, "tradeStatus": "OPEN"} for s, i in IDS.items()]}) + atm(
        {"accountId": None, "type": "INSTRUMENTS",
         "body": [{"id": 1870, "symbol": "BTCUSD", "currency": "USD", "lotSize": 1, "multiplier": 1, "precision": 2}]}) + atm(
        positions_msg())


def push(*msgs, delay=None):
    txt = "".join(atm(m) for m in msgs)

    def go():
        for q in list(M["ws"]):
            q.put(txt)
    threading.Timer(M["delay"] if delay is None else delay, go).start()


def order_msg(o):
    return {"accountId": "21351", "body": [o], "type": "ORDERS"}


class H(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def log_message(self, *a):
        pass

    def reply(self, obj=None, code=200):
        b = b"" if obj is None else json.dumps(obj, default=list).encode()
        self.send_response(code)
        self.send_header("Content-Type", "application/json")
        self.send_header("Content-Length", str(len(b)))
        self.end_headers()
        self.wfile.write(b)

    def body(self):
        n = int(self.headers.get("Content-Length") or 0)
        return json.loads(self.rfile.read(n)) if n else {}

    def websocket(self):
        key = self.headers.get("Sec-WebSocket-Key", "")
        acc = base64.b64encode(hashlib.sha1((key + "258EAFA5-E914-47DA-95CA-C5AB0DC85B11").encode()).digest()).decode()
        self.wfile.write(("HTTP/1.1 101 Switching Protocols\r\nUpgrade: websocket\r\nConnection: Upgrade\r\n"
                          f"Sec-WebSocket-Accept: {acc}\r\n\r\n").encode())
        self.wfile.flush()
        self.close_connection = True
        M["ws_opens"] += 1
        q = queue.Queue()
        M["ws"].append(q)
        px = 84700.0
        try:
            self.wfile.write(ws_text(hello()))
            while True:
                try:
                    txt = q.get(timeout=0.05)
                    if txt is None:
                        return
                except queue.Empty:
                    px += 0.5
                    txt = atm({"accountId": None, "type": "QUOTE", "body": [
                        {"stale": False, "symbol": "BTCUSD", "bid": px, "ask": px + 53.27, "date": 1791056790000}]})
                    for sub in sorted(M["charts"]):
                        if "symbol=BTCUSD|" in sub:  # chart channel: recognisable prices (end in .25)
                            c = round(px + 0.25 + (53.27 if sub.endswith("ask") else 0), 2)
                            txt += atm({"accountId": None, "type": "chartFeedSubtopic", "body": {
                                "subtopic": sub, "candleUpdateType": "UPDATE", "data": [{"close": c}]}})
                self.wfile.write(ws_text(txt))
                self.wfile.flush()
        except OSError:
            pass
        finally:
            M["ws"].remove(q)

    def authed(self):
        if M["expire"] or self.headers.get("Cookie") != M["cookie"]:
            self.reply({"error": "session"}, 401)
            return False
        if self.headers.get("x-csrf-token") != "tok":
            self.reply({"error": "forbidden"}, 403)
            return False
        return True

    def do_GET(self):
        if self.path == "/_test/state":
            return self.reply({k: v for k, v in M.items() if k != "ws"} | {"ws_count": len(M["ws"])})
        if self.path.startswith("/client/connector"):
            if self.headers.get("Cookie") != M["cookie"] or M["expire"]:
                return self.reply({"error": "login"}, 401)
            return self.websocket()
        if self.path == "/":
            b = b'<html><head><meta name="csrf" content="tok"></head></html>'
            self.send_response(200)
            self.send_header("Content-Length", str(len(b)))
            self.end_headers()
            return self.wfile.write(b)
        if not self.authed():
            return
        if self.path.startswith("/api/headerCurrencies"):
            M["keepalives"] += 1
            return self.reply([])
        self.reply({}, 404)

    def do_PUT(self):
        b = self.body()
        if not self.authed():
            return
        if self.path == "/api/marketdata":
            M["puts"].append(b)
            return self.reply()
        if self.path == "/api/charts":
            M["chart_puts"].append(b)
            M["charts"].update(r["subtopic"] for r in b.get("requests") or [])
            M["charts"].difference_update(b.get("chartIds") or [])
            return self.reply()
        self.reply({}, 404)

    def do_POST(self):
        b = self.body()
        if self.path == "/_test/set":
            M.update(b)
            return self.reply({})
        if self.path == "/_test/kick":
            for q in list(M["ws"]):
                q.put(None)
            return self.reply({})
        if self.path == "/_test/brokerclose":
            code = b["code"]
            p = M["positions"].pop(code, None)
            M["next"] += 1
            push(order_msg({"orderId": M["next"], "requestId": None, "status": "COMPLETED", "averagePrice": M["close_px"],
                            "side": "SELL" if p and p["qty"] > 0 else "BUY",
                            "legs": [{"positionEffect": "CLOSING", "positionCode": code}]}),
                 {"accountId": "21351", "type": "POSITIONS", "body": [
                     {"uid": code, "positionKey": {"instrumentId": p["iid"] if p else 0, "positionCode": code},
                      "quantity": 0, "removed": True}]})
            return self.reply({})
        if self.path == "/api/auth/login":
            if (b.get("username"), b.get("password"), b.get("domain")) != (USER, PASSWORD, DOMAIN):
                return self.reply({"error": "bad credentials"}, 401)
            M["logins"] += 1
            M["cookie"] = f"JSESSIONID=sess{M['logins']}"
            M["expire"] = False
            self.send_response(200)
            self.send_header("Set-Cookie", M["cookie"] + "; Path=/; HttpOnly")
            self.send_header("Content-Length", "0")
            self.end_headers()
            return
        if not self.authed():
            return
        if self.path == "/api/orders/single":
            with LOCK:
                M["posts"].append(b)
                leg = b["legs"][0]
                M["next"] += 1
                code = str(M["next"])
            o = {"orderId": M["next"], "accountId": "21351", "requestId": None if M["no_rid"] else b["requestId"],
                 "type": "MARKET", "side": b["orderSide"], "quantity": b["quantity"], "filledQuantity": b["quantity"],
                 "legs": [{"positionEffect": "OPENING", "positionCode": code, "instrumentId": leg["instrumentId"]}],
                 "instruments": {leg["symbol"]: {"id": leg["instrumentId"], "symbol": leg["symbol"]}}}
            if M["reject"]:
                o.update(status="REJECTED", statusDescription="Not enough margin")
                self.reply()
                return push(order_msg(o))
            o.update(status="COMPLETED", averagePrice=M["fill_px"])
            M["positions"][code] = {"iid": leg["instrumentId"], "qty": b["quantity"], "px": M["fill_px"],
                                    "time": int(time.time() * 1000)}
            self.reply()
            if not M["silent"]:
                push(order_msg(o), positions_msg())
            return
        if self.path == "/api/positions/close":
            M["closes"].append(b)
            leg = b["legs"][0]
            code = leg["positionCode"]
            p = M["positions"].get(code)
            self.reply()
            if p and (b["quantity"] > 0) == (p["qty"] > 0):  # a close must have the opposite sign
                M["next"] += 1
                return push(order_msg({"orderId": M["next"], "requestId": None, "status": "REJECTED",
                                       "statusDescription": "Order should have opposite direction to existing position",
                                       "legs": [{"positionEffect": "CLOSING", "positionCode": code}]}))
            M["positions"].pop(code, None)
            if p:
                M["next"] += 1
                o = {"orderId": M["next"], "requestId": None, "status": "COMPLETED", "averagePrice": M["close_px"],
                     "side": "SELL" if p["qty"] > 0 else "BUY",
                     "legs": [{"positionEffect": "CLOSING", "positionCode": code, "instrumentId": leg["instrumentId"]}]}
                push(order_msg(o), {"accountId": "21351", "type": "POSITIONS", "body": [
                    {"uid": code, "positionKey": {"instrumentId": p["iid"], "positionCode": code}, "quantity": 0}]})
            return
        self.reply({}, 404)


class Server(ThreadingHTTPServer):
    daemon_threads = True


if __name__ == "__main__":
    srv = Server(("127.0.0.1", int(sys.argv[1])), H)
    print("ready", flush=True)
    srv.serve_forever()
