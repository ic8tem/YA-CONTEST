#!/usr/bin/env python3
"""Note della release da packaging/note-release.md: VER diventa la versione, @file@ un collegamento.
Si ferma se nella tabella c'è un file che non è stato compilato, o se manca nella tabella un pacchetto compilato.
Uso: tools/note-release.py <versione> <cartella dei pacchetti> > note.md        GPL-3.0-or-later."""
import os, re, sys
ver, cart = sys.argv[1], sys.argv[2]
qui = os.path.dirname(os.path.abspath(__file__))
t = open(os.path.join(qui, "..", "packaging", "note-release.md"), encoding="utf-8").read()
t = re.sub(r"(?<![A-Z])VER(?![A-Z])", ver, t)
citati = set(re.findall(r"@([^@\s]+)@", t))
citati |= {f"YA-CONTEST-{ver}-osx-arm64.zip", f"YA-CONTEST-{ver}-osx-x64.zip"}
ci_sono = set(os.listdir(cart))
manca, avanza = sorted(citati - ci_sono), sorted(ci_sono - citati)
for f in manca:
    print(f"::error::manca il pacchetto {f}", file=sys.stderr)
for f in avanza:
    print(f"::error::{f} non è nella tabella", file=sys.stderr)
if manca or avanza:
    sys.exit(1)
sys.stdout.reconfigure(encoding="utf-8", newline="\n")
print(re.sub(r"@([^@\s]+)@", rf"[\1](https://github.com/ic8tem/YA-CONTEST/releases/download/v{ver}/\1)", t), end="")
