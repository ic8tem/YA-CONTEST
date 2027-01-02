#!/usr/bin/env python3
"""Note della release da packaging/note-release.md: VER diventa la versione, @file@ un collegamento.
Si ferma se nella tabella c'è un file obbligatorio che non è stato compilato, o se manca nella tabella un pacchetto compilato.
I pacchetti facoltativi (Alpine e Arch) possono mancare: la loro riga si toglie e sopra la tabella si scrive quali mancano.
Uso: tools/note-release.py <versione> <cartella dei pacchetti> [--traduzioni-mancanti] > note.md        GPL-3.0-or-later."""
import os, re, sys

FACOLTATIVI = re.compile(r"-alpine-(x64|arm64)\.|\.pkg\.tar\.zst$")

arg = [a for a in sys.argv[1:] if a != "--traduzioni-mancanti"]
ver, cart = arg
qui = os.path.dirname(os.path.abspath(__file__))
pack = os.path.join(qui, "..", "packaging")
t = open(os.path.join(pack, "note-release.md"), encoding="utf-8").read()
t = re.sub(r"(?<![A-Z])VER(?![A-Z])", ver, t)
NOME = re.compile(r"@([^@\s]+)@")
citati = set(NOME.findall(t))
citati |= {f"YA-CONTEST-{ver}-osx-arm64.zip", f"YA-CONTEST-{ver}-osx-x64.zip"}
ci_sono = set(os.listdir(cart))
manca, avanza = sorted(citati - ci_sono), sorted(ci_sono - citati)
salta = {f for f in manca if FACOLTATIVI.search(f)}
errori = [f"manca il pacchetto {f}" for f in manca if f not in salta] + [f"{f} non è nella tabella" for f in avanza]
for e in errori:
    print(f"::error::{e}", file=sys.stderr)
if errori:
    sys.exit(1)

avvisi, sistemi, righe = [], [], []
for r in t.splitlines(keepends=True):
    if salta & set(NOME.findall(r)):
        if not r.startswith("|"):   # fuori dalla tabella una riga non si può togliere senza guardarla
            sys.exit(f"::error::{sorted(salta & set(NOME.findall(r)))} è citato fuori dalla tabella")
        sistemi.append(r.split("|")[1].strip())
    else:
        righe.append(r)
if sistemi:
    avvisi.append(f"> **In questa versione mancano i pacchetti per {'; '.join(sistemi)}.** Chi li usa resta alla versione che ha, fino alla prossima.\n")
    print(f"::warning title=Pacchetti mancanti::la versione esce senza {', '.join(sorted(salta))}", file=sys.stderr)
if "--traduzioni-mancanti" in sys.argv:
    avvisi.append("> **Versione urgente.** Alcune frasi nuove del programma o del manuale sono ancora in italiano anche nelle altre lingue: le traduzioni arrivano con la prossima versione.\n")
    print("::warning title=Traduzioni mancanti::versione urgente: esce con frasi non tradotte", file=sys.stderr)
if avvisi:
    # la nota va sopra la tabella, dove chi scarica la vede
    i = next((n for n, r in enumerate(righe) if r.startswith("|")), None)
    if i is None:
        sys.exit("::error::in packaging/note-release.md non c'è la tabella dei pacchetti")
    righe[i:i] = ["\n".join(avvisi), "\n"]
t = "".join(righe)
# con la chiave dell'utente ogni versione è firmata (docs/PUBBLICARE.md): il .sig si carica nella bozza, qui si dice solo che c'è
pub = os.path.join(pack, "chiave-aggiornamenti.pub")
if os.path.exists(pub) and open(pub, encoding="utf-8").read().strip():
    t = t.rstrip("\n") + "\n- `SHA256SUMS.txt` è firmato: la firma è in `SHA256SUMS.txt.sig`, la chiave pubblica in `packaging/chiave-aggiornamenti.pub`.\n"
sys.stdout.reconfigure(encoding="utf-8", newline="\n")
print(NOME.sub(rf"[\1](https://github.com/ic8tem/YA-CONTEST/releases/download/v{ver}/\1)", t), end="")
