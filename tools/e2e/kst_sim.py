#!/usr/bin/env python3
# ON4KST finto (porta 23001, protocollo a campi '|') per le prove del modulo VHF: login, elenco utenti, messaggi.
import socket, sys, threading, time
port = int(sys.argv[1]) if len(sys.argv) > 1 else 23001
users = [("9A2AA", "Ivan", "JN75AA"), ("S51ZO", "Zoran", "JN76TO"), ("OK1KIR", "Kiro", "JO70FD"), ("IK0XYZ", "Mario", "JN61FW"), ("DL1ABC", "Hans", "JO62QM")]
def client(c):
    f = c.makefile("rwb")
    def send(s): f.write((s + "\r\n").encode()); f.flush()
    for raw in f:
        line = raw.decode(errors="replace").strip()
        print("RX:", line, flush=True)
        if line.startswith("LOGINC|"):
            send("LOGSTAT|100|")
            for u in users: send(f"UA0|2|{u[0]}|{u[1]}|{u[2]}|0|")
            send("UE|2|")
            now = int(time.time())
            send(f"CH|2|{now}|9A2AA|Ivan|0|cq 144.300 ssb JN75|0|")
            send(f"CH|2|{now}|S51ZO|Zoran|0|(IU0TEST) sked 144.370 cw?|IU0TEST|")
        elif line.startswith("MSG|"):
            p = line.split("|")
            send(f"CH|2|{int(time.time())}|IU0TEST|Test|0|{p[3]}|0|")
s = socket.socket(); s.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1); s.bind(("127.0.0.1", port)); s.listen(5)
print("kst finto su", port, flush=True)
while True:
    c, _ = s.accept(); threading.Thread(target=client, args=(c,), daemon=True).start()
