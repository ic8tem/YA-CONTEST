#!/usr/bin/env python3
"""Finto DX cluster telnet per i test end-to-end di YA-CONTEST.

Accetta il login (chiede "login:"), poi manda righe "DX de ..." ogni INTERVAL secondi.
Uso: cluster_sim.py [porta] [intervallo_s] [file_spot]
Il file_spot (opzionale) contiene righe "freq call comment"; altrimenti usa una lista fissa.
Scrive in stdout le righe ricevute dal client (es. comandi DX inviati con {SPOT}).
"""
import socket, sys, threading, time, datetime

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 7300
INTERVAL = float(sys.argv[2]) if len(sys.argv) > 2 else 3.0
SPOTS = [
    (14025.0, "DL1ABC", "CW 599"), (14031.5, "F5XYZ", "CW"), (14012.2, "JA1AAA", "CW 12 dB 28 WPM"),
    (14044.9, "K1ZZ", "CW"), (14003.1, "VK2AB", "CW"), (7012.0, "OH2BH", "CW"), (21020.0, "PY2XX", "CW"),
    (14080.5, "EA8RTY", "RTTY"), (14085.2, "UA9AA", "RTTY"), (144300.0, "S51ABC", "JN76 SSB"),
    (144050.0, "OE3XYZ", "JN88 CW"), (14074.0, "SV1FT", "FT8 -10 dB"), (3520.0, "G3AAA", "CW"),
]
if len(sys.argv) > 3:
    SPOTS = []
    for line in open(sys.argv[3]):
        p = line.split(None, 2)
        if len(p) >= 2:
            SPOTS.append((float(p[0]), p[1], p[2].strip() if len(p) > 2 else ""))


def handle(conn, addr):
    print(f"connessione da {addr}", flush=True)
    try:
        conn.sendall(b"Welcome to YA-TEST cluster\r\nlogin: ")
        conn.settimeout(0.2)
        buf = b""
        logged = False
        i = 0
        last = 0.0
        while True:
            try:
                d = conn.recv(1024)
                if not d:
                    break
                buf += d
                while b"\n" in buf:
                    line, buf = buf.split(b"\n", 1)
                    s = line.decode(errors="replace").strip()
                    print(f"RX: {s}", flush=True)
                    if not logged:
                        logged = True
                        conn.sendall(f"Hello {s}, this is YATEST-1\r\n{s} de YATEST-1 >\r\n".encode())
            except socket.timeout:
                pass
            if logged and time.time() - last >= INTERVAL:
                last = time.time()
                f, c, cm = SPOTS[i % len(SPOTS)]
                i += 1
                t = datetime.datetime.utcnow().strftime("%H%MZ")
                line = f"DX de IK2XYZ:{f:>12.1f}  {c:<13}{cm:<30} {t}\r\n"
                conn.sendall(line.encode())
                print("TX: " + line.strip(), flush=True)
    except OSError as e:
        print(f"chiusa: {e}", flush=True)
    finally:
        conn.close()


s = socket.socket()
s.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
s.bind(("127.0.0.1", PORT))
s.listen(5)
print(f"cluster finto su 127.0.0.1:{PORT}", flush=True)
while True:
    c, a = s.accept()
    threading.Thread(target=handle, args=(c, a), daemon=True).start()
