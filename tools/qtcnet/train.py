#!/usr/bin/env python3
"""YA-CONTEST — GPL-3.0-or-later
Addestra la piccola rete neurale che trova le righe QTC («0000 IC8TEM 999», «0000-IC8TEM-999») nel testo RTTY.

Dati: tutti sintetici. Si scrivono testi da contest (serie di QTC, CQ, scambi, rumore), si codificano in Baudot, si guastano i
codici come fa la propagazione (bit sbagliati, raffiche, cambi LTRS/FIGS persi, caratteri mancanti o in più) e si decodificano.
Rete: per ogni carattere, una finestra di 25 caratteri (codice a 5 bit + registro) -> 64 -> 32 -> 5 classi
(altro, ora, nominativo, numero, separatore). Solo numpy. Uso: train.py uscita.bin [passi]
"""
import sys, struct, random
import numpy as np

W, NC, H1, H2, K = 12, 29, 64, 32, 5        # mezza finestra, simboli, strati, classi
O, T, C, N, S = range(5)
LET = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
CODE_LET = "\0E\nA SIU\rDRJNFCKTZLWHYPQOBG\0MXV\0"
CODE_FIG = "\x003\n- \a87\r$4',!:(5\")2#6019?&\0./;\0"
LTRS, FIGS, SP, CR, LF = 0x1F, 0x1B, 4, 8, 2
L2C = {c: i for i, c in enumerate(CODE_LET) if c > ' '}
F2C = {c: i for i, c in enumerate(CODE_FIG) if c > ' '}
# simbolo d'ingresso: lettera dello stesso codice (0-25), 26 spazio, 27 a capo, 28 fuori dal testo; più il registro (figure)
def sym(ch):
    if ch == ' ': return 26, 0
    if ch == '\n': return 27, 0
    if ch in L2C: return LET.index(ch), 0
    if ch in F2C: return LET.index(CODE_LET[F2C[ch]]), 1
    return 26, 0

def call(r):
    x = r.random()
    a = lambda n: ''.join(r.choice(LET) for _ in range(n))
    pre = r.choice(["DL","DK","DJ","DG","DP","OK","OM","OL","SP","SQ","F","G","M","GM","EA","EC","I","IK","IZ","IC","II","IU","HA","HG","S5","9A","YU","YT","LZ","YO","ER","UR","UT","UA","RA","RK","R","LY","YL","ES","OH","SM","LA","OZ","PA","PE","ON","OE","HB","CT","SV","4Z","4X","JA","JH","JE","7K","K","W","N","AA","KC","WA","VE","VA","PY","LU","CE","VK","ZL","ZS","BY","BG","HL","YB","VU","A6","3V","CN","EA8","TK","TM","5B","P3","UN","EY","EX"])
    if x < .04: pre = a(r.choice([1, 2]))
    c = pre + ('' if pre[-1].isdigit() and r.random() < .6 else r.choice("0123456789")) + a(r.choices([1, 2, 3, 4], [18, 38, 42, 2])[0])
    if r.random() < .04: c += r.choice(["/P", "/M", "/QRP", "/1", "/4"])
    if r.random() < .02: c = r.choice(["F/", "EA6/", "OH0/", "9A/"]) + c
    return c

def tm(r): return f"{r.randrange(24):02d}{r.randrange(60):02d}"
def nr(r):
    n = int(r.choice([10, 100, 1000, 2500]) * r.random()) + 1
    if n < 100 and r.random() < .3: return f"{r.randrange(100):02d}"
    return str(n) if r.random() < .3 else f"{n:03d}" if r.random() < .5 else f"{n:04d}"

def qtc(r):
    out = []
    add = lambda s, k: out.extend((c, k) for c in s)
    n = r.randint(1, 10); g = f"{r.randint(1, 99)}/{n}"
    if r.random() < .8: add(r.choice([f"QTC {g} {g}", f"QTC {g} QTC {g}", f"QTC {g} QTC {g}", f"R U QRV BK\nQTC {g} QTC {g}", f"QTC {g}", f"{call(r)} DE {call(r)} QTC {g} {g}"]), O); add(r.choice(["\n", "\n", " "]), O)
    sep = r.choice([" ", " ", "-", "-", "-", "/", "  ", " - "]); end = r.choice(["\n", "\n", "\n", " ", "  "])
    h = r.randrange(24) * 60 + r.randrange(60)
    for i in range(n):
        h = (h + r.choice([0, 0, 1, 1, 2, 5])) % 1440
        add(f"{h//60:02d}{h%60:02d}", T); add(sep, S); add(call(r), C); add(sep, S); add(nr(r), N); add(end, O)
    if r.random() < .5: add(r.choice(["QSL?", "QSL? K", f"QSL?? BK DE {call(r)} K", f"{g} BK", f"DE {call(r)} K"]) + "\n", O)
    return out

def other(r):
    a, b = call(r), call(r)
    s = r.choice([f"CQ CQ TEST {a} {a} CQ", f"CQ WAE {a} {a} TEST", f"{a} 599 {nr(r)} {nr(r)} {a}", f"{a} {a}", f"DE {a} {a} K", f"599 {nr(r)} {nr(r)}", f"{a} TU {b} 599 {nr(r)}",
        f"TU {a} QRZ TEST", "QRV QRV", "R U QRV BK", "QRV QTC?", "AGN AGN", "NR? NR?", f"QTC? {a}", f"R {nr(r)} TU", f"{a} QSL QTC {r.randint(1,50)}/{r.randint(1,10)} TU", f"599 {nr(r)} {a} 599 {nr(r)}",
        f"{nr(r)} {a}", f"{a} 599-{nr(r)}-{nr(r)}", f"{a} UR 599 {nr(r)} BK", f"QRZ {a} CQ", f"{tm(r)}Z {a}", "RYRYRYRYRYRY", f"AGN {r.randint(1,10)}", f"{a} NIL SRI"])
    return [(c, O) for c in s + r.choice(["\n", " "])]

def noise(r): return None, r.randint(10, 80)

def channel(chars, r, p):
    """testo etichettato -> codici -> guasti -> testo ricevuto etichettato; k<0 nei codici di cambio"""
    codes, figs = [(LTRS, O)], False
    for c, k in chars:
        if c == ' ': codes.append((SP, k)); figs = False; continue
        if c == '\n': codes += [(CR, k), (LF, k)]; continue
        if c in L2C:
            if figs: codes.append((LTRS, k)); figs = False
            codes.append((L2C[c], k))
        elif c in F2C:
            if not figs: codes.append((FIGS, k)); figs = True
            codes.append((F2C[c], k))
    out, burst = [], 0
    for c, k in codes:
        if burst == 0 and r.random() < p * .12: burst = r.randint(2, 6)
        q = .5 if burst else p
        burst = max(0, burst - 1)
        if r.random() < q * .08: continue
        if r.random() < q * .08: out.append((r.randrange(32), k))
        if r.random() < q: c ^= 1 << r.randrange(5)
        if burst and r.random() < .4: c = r.randrange(32)
        out.append((c, k))
    return decode(out)

def decode(codes):
    out, figs = [], False
    for c, k in codes:
        if c == LTRS: figs = False; continue
        if c == FIGS: figs = True; continue
        if c == SP: out.append((' ', k)); figs = False; continue
        if c == CR: continue
        if c == LF: out.append(('\n', O)); continue
        ch = (CODE_FIG if figs else CODE_LET)[c]
        if ch > ' ': out.append((ch, k))
    return out

RATES = [0, .01, .02, .04, .07, .11, .16]
def sample(r):
    out = []
    p = r.choice(RATES)
    for _ in range(r.randint(2, 5)):
        x = r.random()
        if x < .5: out += channel(qtc(r), r, p)
        elif x < .85: out += channel(other(r), r, p)
        else: out += decode([(r.randrange(32), O) for _ in range(r.randint(10, 80))])
    return out

def tensors(r, count):
    X, F, Y = [], [], []
    while len(Y) < count:
        s = sample(r)
        ids = [28] * W + [sym(c)[0] for c, _ in s] + [28] * W; fl = [0] * W + [sym(c)[1] for c, _ in s] + [0] * W
        ids = np.array(ids, np.int16); fl = np.array(fl, np.int8)
        ix = np.arange(len(s))[:, None] + np.arange(2 * W + 1)[None]
        X.append(ids[ix]); F.append(fl[ix]); Y.extend(k for _, k in s)
        if len(Y) > count: break
    return np.concatenate(X), np.concatenate(F).astype(np.float32), np.array(Y, np.int64)

def forward(P, X, F):
    E, G, b1, W2, b2, W3, b3 = P
    pos = np.arange(2 * W + 1)
    z1 = E[pos, X].sum(1) + F @ G + b1; a1 = np.maximum(z1, 0)
    a2 = np.maximum(a1 @ W2 + b2, 0)
    z = a2 @ W3 + b3
    z = z - z.max(1, keepdims=True); p = np.exp(z); p /= p.sum(1, keepdims=True)
    return a1, a2, p

def main():
    out = sys.argv[1]; steps = int(sys.argv[2]) if len(sys.argv) > 2 else 6000
    r = random.Random(2026); g = np.random.default_rng(1)
    P = [g.normal(0, .08, (2 * W + 1, NC, H1)), g.normal(0, .08, (2 * W + 1, H1)), np.zeros(H1), g.normal(0, .15, (H1, H2)), np.zeros(H2), g.normal(0, .15, (H2, K)), np.zeros(K)]
    P = [p.astype(np.float32) for p in P]; M = [np.zeros_like(p) for p in P]; V = [np.zeros_like(p) for p in P]
    B, pool = 1024, None; pos = np.arange(2 * W + 1)
    Xv, Fv, Yv = tensors(random.Random(99), 60000)
    for step in range(1, steps + 1):
        if step % 400 == 1: pool = tensors(r, 150000)
        ix = g.integers(0, len(pool[2]), B); X, F, Y = pool[0][ix], pool[1][ix], pool[2][ix]
        a1, a2, p = forward(P, X, F)
        d = p; d[np.arange(B), Y] -= 1; d /= B
        gW3, gb3 = a2.T @ d, d.sum(0)
        d2 = (d @ P[5].T) * (a2 > 0); gW2, gb2 = a1.T @ d2, d2.sum(0)
        d1 = (d2 @ P[3].T) * (a1 > 0)
        gE = np.zeros_like(P[0])
        flat = (X + pos * NC).ravel(); rep = np.repeat(d1, 2 * W + 1, 0)
        o = np.argsort(flat, kind='stable'); fs = flat[o]; st = np.flatnonzero(np.r_[True, fs[1:] != fs[:-1]])
        gE.reshape(-1, H1)[fs[st]] = np.add.reduceat(rep[o], st, 0)
        lr = 2e-3 * (1 - step / steps) + 2e-5
        for i, gr in enumerate([gE, F.T @ d1, d1.sum(0), gW2, gb2, gW3, gb3]):
            M[i] = .9 * M[i] + .1 * gr; V[i] = .999 * V[i] + .001 * gr * gr
            P[i] -= (lr * (M[i] / (1 - .9 ** step)) / (np.sqrt(V[i] / (1 - .999 ** step)) + 1e-8)).astype(np.float32)
        if step % 1000 == 0:
            q = forward(P, Xv, Fv)[2]; print(step, "esatti", round(float((q.argmax(1) == Yv).mean()), 4), "perdita", round(float(-np.log(q[np.arange(len(Yv)), Yv] + 1e-9).mean()), 4), flush=True)
    # file: «QTCN», dimensioni, poi ogni matrice con la sua scala e i pesi a 8 bit
    with open(out, 'wb') as f:
        f.write(b"QTCN" + struct.pack('<5i', W, NC, H1, H2, K))
        for p in P:
            s = float(np.abs(p).max()) / 127 or 1.0
            f.write(struct.pack('<f', s)); f.write(np.clip(np.round(p / s), -127, 127).astype(np.int8).tobytes())

def testset(path, seed=777):
    """Prove mai viste in addestramento: tasso, testo ricevuto della serie (o altro), righe giuste. Un caso per riga, a capo = |"""
    r = random.Random(seed)
    with open(path, 'w', encoding='ascii', newline='\n') as f:
        for p in RATES:
            for _ in range(150):
                q = qtc(r); rows, cur = [], ["", "", ""]; last = O
                for c, k in q:
                    if k == T and last not in (T,): cur = ["", "", ""]
                    if k in (T, C, N): cur[k - 1] += c
                    if k != N and last == N: rows.append(' '.join(cur))
                    last = k
                f.write(f"Q\t{p}\t{';'.join(rows)}\t{''.join(c for c, _ in channel(q, r, p)).replace(chr(10), '|')}\n")
            for _ in range(150):
                o = [x for _ in range(4) for x in other(r)]
                f.write(f"O\t{p}\t\t{''.join(c for c, _ in channel(o, r, p)).replace(chr(10), '|')}\n")
        for _ in range(300): f.write(f"O\t1\t\t{''.join(c for c, _ in decode([(r.randrange(32), O) for _ in range(120)])).replace(chr(10), '|')}\n")

if __name__ == "__main__":
    if sys.argv[1] == "prove": testset(sys.argv[2])
    else: main()
