#!/usr/bin/env python3
# YA-CONTEST — GPL-3.0-or-later
# Controllo delle traduzioni (data/lingue): voci mancanti, di troppo, doppie, segnaposto, spazi ai bordi, a capo, voci uguali all'italiano.
# Uso: controlla.py [codici…] [-v]     esce con 1 se ci sono errori; -v elenca anche le voci uguali all'italiano
import os, re, sys
d = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'data', 'lingue')
qui = os.path.dirname(os.path.abspath(__file__))
def leggi(p): return [l.rstrip('\r\n') for l in open(p, encoding='utf-8', newline='\n') if l.strip('\n') and not l.startswith('# ')]
chiavi = leggi(os.path.join(d, 'chiavi.txt')); insieme = set(chiavi)
# chiavi in cui la traduzione può lasciar cadere un segnaposto (desinenze italiane: «inviat{1}»)
p = os.path.join(qui, 'segnaposto_liberi.txt'); liberi = set(leggi(p)) if os.path.exists(p) else set()
v = '-v' in sys.argv; codici = [a for a in sys.argv[1:] if a != '-v'] or sorted(f[:-4] for f in os.listdir(d) if f.endswith('.txt') and f != 'chiavi.txt')
SEG = re.compile(r'\{\d+(?:[,:][^{}]*)?\}'); err = 0
for c in codici:
    e = []; viste = {}; uguali = []
    for n, l in enumerate(leggi(os.path.join(d, c + '.txt')), 1):
        if l.count('\t') != 1: e.append(f'riga {n}: servono una chiave, un TAB e una traduzione: {l[:80]}'); continue
        k, t = l.split('\t')
        if k in viste: e.append(f'doppia: {k[:80]}')
        viste[k] = t
        if k not in insieme: e.append(f'chiave di troppo: {k[:80]}'); continue
        if not t.strip(): e.append(f'vuota: {k[:80]}'); continue
        a, b = sorted(SEG.findall(k)), sorted(SEG.findall(t))
        if a != b and not (k in liberi and set(b) <= set(a)): e.append(f'segnaposto {a} -> {b}: {k[:80]}')
        if k[:len(k) - len(k.lstrip(' '))] != t[:len(t) - len(t.lstrip(' '))] or len(k) - len(k.rstrip(' ')) != len(t) - len(t.rstrip(' ')): e.append(f'spazi ai bordi: {k[:80]!r}')
        if k.count('\\n') != t.count('\\n'): e.append(f'a capo: {k[:80]}')
        if t == k: uguali.append(k)
    e += [f'manca: {k[:100]}' for k in chiavi if k not in viste]
    print(f'{c}: {len(viste)}/{len(chiavi)} voci, {len(e)} errori, {len(uguali)} uguali all\'italiano')
    for x in e[:None if v else 20]: print('   ', x)
    if v: [print('    uguale:', k) for k in uguali]
    err += len(e)
sys.exit(1 if err else 0)
