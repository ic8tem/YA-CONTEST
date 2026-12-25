#!/usr/bin/env python3
# YA-CONTEST — GPL-3.0-or-later
# Lavoro su una lingua nuova a pezzi numerati (il numero evita le voci scalate di una riga).
#   pezzi.py elenco [da] [a]            stampa  numero|italiano|inglese   (## file = dove compare, se c'è il contesto)
#   pezzi.py glossario <codice>         nomi di menu e campi già tradotti nel manuale (data/manuale/Manuale.<codice>.md)
#   pezzi.py unisci <codice> <file…>    dai file «numero|traduzione» scrive data/lingue/<codice>.txt, solo se la lingua è completa
# I numeri valgono finché chiavi.txt non cambia: conviene unire prima di rifare l'estrazione.
import os, re, subprocess, sys
qui = os.path.dirname(os.path.abspath(__file__)); L = os.path.join(qui, '..', '..', 'data', 'lingue'); M = os.path.join(qui, '..', '..', 'data', 'manuale')
def righe(f): return [l.rstrip('\n') for l in open(os.path.join(L, f), encoding='utf-8', newline='\n') if l.strip('\n') and not l.startswith('# ')]
chiavi = righe('chiavi.txt'); cmd = sys.argv[1] if len(sys.argv) > 1 else ''
if cmd == 'elenco':
    en = dict(l.split('\t') for l in righe('en.txt')); a = int(sys.argv[2]) if len(sys.argv) > 2 else 1; b = int(sys.argv[3]) if len(sys.argv) > 3 else len(chiavi)
    for n, k in enumerate(chiavi, 1):
        if a <= n <= b: print(n, k, en.get(k, ''), sep='|')
elif cmd == 'glossario':
    t = open(os.path.join(M, f'Manuale.{sys.argv[2]}.md'), encoding='utf-8').read(); g = {}
    for x in (r'\*\*([^*\n]{2,90})\*\* \(([^()\n]{2,110})\)', r'\*([^*\n]{3,90})\* \(([^()\n]{2,110})\)', r'^\| ([^|\n]{3,60}?) \(([^()\n]{2,80})\) \|'):
        for i, v in re.findall(x, t, re.M): g.setdefault(i.strip(), v)
    for i, v in g.items(): print(i, '=', v)
elif cmd == 'unisci':
    c = sys.argv[2]; tr = {}
    for f in sys.argv[3:]:
        for l in open(f, encoding='utf-8'):
            if not l.strip(): continue
            n, v = l.rstrip('\n').split('|', 1)
            if int(n) in tr: sys.exit(f'numero doppio {n} in {f}')
            tr[int(n)] = v
    mancano = [n for n in range(1, len(chiavi) + 1) if not tr.get(n, '').strip()]
    if mancano: sys.exit(f'{c}: mancano {len(mancano)} voci: {mancano[:40]}')   # il programma mostra solo le lingue complete
    with open(os.path.join(L, c + '.txt'), 'w', encoding='utf-8', newline='\n') as o:
        o.write(f'# YA-CONTEST - finestre in {c}. Chiave italiana, TAB, traduzione; \\n = a capo.\n')
        o.writelines(f'{k}\t{tr[n]}\n' for n, k in enumerate(chiavi, 1))
    sys.exit(subprocess.call([sys.executable, os.path.join(qui, 'controlla.py'), c]))
else: print(open(__file__, encoding='utf-8').read().split('import os')[0])
