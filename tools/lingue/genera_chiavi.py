#!/usr/bin/env python3
# YA-CONTEST — GPL-3.0-or-later
# Dall'estrazione grezza (Estrai) ricava data/lingue/chiavi.txt: tiene i testi italiani per l'utente e scarta codice, comandi e dati.
# Le scelte a mano stanno in escludi.txt (una chiave per riga; «file:» davanti = tutto il file) e in aggiungi.txt (chiavi da tenere comunque).
# Uso: genera_chiavi.py <grezzo.tsv> <chiavi.txt> [contesto.tsv]
import os, re, sys, collections

qui = os.path.dirname(os.path.abspath(__file__))
def righe(n):
    p = os.path.join(qui, n)
    return [l.rstrip('\r\n') for l in open(p, encoding='utf-8', newline='\n') if l.strip() and not l.startswith('# ')] if os.path.exists(p) else []

esc = righe('escludi.txt'); agg = righe('aggiungi.txt')
file_no = [l[5:] for l in esc if l.startswith('file:')]
no = {l for l in esc if not l.startswith('file:')}
PAROLA = re.compile(r"[A-Za-zàèéìòùÀÈÉÌÒÙ]{2,}")
CODICE = re.compile(r"\\[bsdSwx]|\(\?|^SELECT |^</?\w|;$|\bavares:|^https?://\S+$|^[#*.^/]\S*$")

voci = collections.OrderedDict()
for l in open(sys.argv[1], encoding='utf-8', newline='\n'):
    k, dove, ctx, esito = l.rstrip('\r\n').split('\t')
    dove = dove.replace('\\', '/')   # su Windows Estrai scrive i percorsi con la barra rovescia
    if esito == 'ok' and not any(dove.startswith(f) for f in file_no): voci.setdefault(k, []).append((dove, ctx))

lessico = collections.Counter()
frasi = set()
for k in voci:
    t = re.sub(r'\{\d+\}', ' ', k)
    p = PAROLA.findall(t)
    if len(p) >= 3 and re.search(r'[a-z]{3}', t) and not CODICE.search(k): frasi.add(k); lessico.update({x.lower() for x in p})
tieni = []
for k in voci:
    if k in no: continue
    if k in frasi or k in agg: tieni.append(k); continue
    p = [x for x in PAROLA.findall(re.sub(r'\{\d+\}', ' ', k)) if len(x) > 1]
    if CODICE.search(k): continue
    if any(lessico[x.lower()] >= 1 and len(x) > 2 for x in p) or re.search('[àèéìòù]', k): tieni.append(k)
tieni += [k for k in agg if k not in voci]
with open(sys.argv[2], 'w', encoding='utf-8', newline='\n') as f:
    f.write("# Testi italiani da tradurre (una chiave per riga), ricavati dal codice con tools/lingue/estrai.sh: non modificare a mano.\n")
    f.writelines(k + '\n' for k in tieni)
if len(sys.argv) > 3:
    with open(sys.argv[3], 'w', encoding='utf-8', newline='\n') as f:
        f.writelines(f"{k}\t{'; '.join(d + ' ' + c for d, c in voci.get(k, [('aggiungi.txt', '')])[:3])}\n" for k in tieni)
print(len(tieni), 'chiavi,', sum(len(PAROLA.findall(re.sub(r'\{\d+\}', ' ', k))) for k in tieni), 'parole,', sum(map(len, tieni)), 'caratteri')
