#!/usr/bin/env python3
"""Finto WSJT-X: manda Heartbeat, Status, Decode e QSOLogged (QDataStream, schema 2 o 3) a 127.0.0.1:2237.

Uso: wsjtx_sim.py [porta] [schema] [modo] [dial_hz] [n_qso] [exch_rcvd_template] [loc]
Formato indipendente da YaContest.Core (scritto dalla specifica NetworkMessage.hpp) per verificare il parser dell'app.
"""
import socket, struct, sys, time, datetime

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 2237
SCHEMA = int(sys.argv[2]) if len(sys.argv) > 2 else 2
MODE = sys.argv[3] if len(sys.argv) > 3 else "FT8"
DIAL = int(sys.argv[4]) if len(sys.argv) > 4 else 14074000
NQ = int(sys.argv[5]) if len(sys.argv) > 5 else 5
EXCH_T = sys.argv[6] if len(sys.argv) > 6 else ""
MYLOC = sys.argv[7] if len(sys.argv) > 7 else "JN61"
MAGIC = 0xADBCCBDA
ID = "WSJT-X"


def qs(s):
    if s is None:
        return struct.pack(">I", 0xFFFFFFFF)
    b = s.encode()
    return struct.pack(">I", len(b)) + b


def qdt(t):
    jd = (t.date() - datetime.date(1970, 1, 1)).days + 2440588
    ms = (t.hour * 3600 + t.minute * 60 + t.second) * 1000 + t.microsecond // 1000
    return struct.pack(">qIB", jd, ms, 1)


def hdr(typ):
    return struct.pack(">III", MAGIC, SCHEMA, typ) + qs(ID)


def heartbeat():
    return hdr(0) + struct.pack(">I", 3) + qs("2.6.1") + qs("abc123")


def status(dxcall=""):
    return (hdr(1) + struct.pack(">Q", DIAL) + qs(MODE) + qs(dxcall) + qs("-10") + qs(MODE)
            + struct.pack(">???II", False, False, True, 1500, 1500)
            + qs("IU0TEST") + qs(MYLOC) + qs("") + struct.pack(">?", False) + qs("") + struct.pack(">?B", False, 0)
            + struct.pack(">II", 0xFFFFFFFF, 15) + qs("Default") + qs(""))


def decode(msg, snr=-10, df=1200):
    now = datetime.datetime.utcnow()
    ms = (now.hour * 3600 + now.minute * 60 + now.second) * 1000
    return hdr(2) + struct.pack(">?IidI", True, ms, snr, 0.1, df) + qs("~") + qs(msg) + struct.pack(">??", False, False)


def qso_logged(call, grid, rs, rr, exs, exr):
    now = datetime.datetime.utcnow()
    return (hdr(5) + qdt(now) + qs(call) + qs(grid) + struct.pack(">Q", DIAL + 1500) + qs(MODE) + qs(rs) + qs(rr)
            + qs("100") + qs("") + qs("") + qdt(now - datetime.timedelta(minutes=1)) + qs("") + qs("IU0TEST") + qs(MYLOC)
            + qs(exs) + qs(exr) + qs(""))


CALLS = [("DL1AAA", "JO62"), ("F4BBB", "JN18"), ("EA3CCC", "JN11"), ("OK1DDD", "JO70"), ("S52EEE", "JN76"),
         ("HA5FFF", "JN97"), ("SP9GGG", "KN09"), ("YU1HHH", "KN04"), ("OE1III", "JN88"), ("I5JJJ", "JN53")]

s = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
dst = ("127.0.0.1", PORT)
s.sendto(heartbeat(), dst)
s.sendto(status(), dst)
for i in range(NQ):
    call, grid = CALLS[i % len(CALLS)]
    s.sendto(heartbeat(), dst)
    s.sendto(decode(f"CQ TEST {call} {grid}", -5 - i, 800 + 100 * i), dst)
    s.sendto(decode(f"IU0TEST {call} {grid}"), dst)
    s.sendto(status(call), dst)
    time.sleep(0.5)
    exr = EXCH_T.format(n=i + 1, grid=grid, call=call) if EXCH_T else ""
    s.sendto(qso_logged(call, grid, "-10", "-12", "", exr), dst)
    print("QSOLogged", call, grid, exr, flush=True)
    time.sleep(0.5)
# stesso QSO due volte (WSJT-X manda QSOLogged e LoggedADIF; o dopo un riavvio)
call, grid = CALLS[0]
s.sendto(qso_logged(call, grid, "-10", "-12", "", EXCH_T.format(n=1, grid=grid, call=call) if EXCH_T else ""), dst)
print("QSOLogged ripetuto", call, flush=True)
