#!/usr/bin/env python3
"""Finto elenco delle release di GitHub per la prova dell'aggiornamento (tools/prova-passaggio.sh): serve su 127.0.0.1 i file di una
cartella come se fossero l'ultima versione pubblicata. Il programma lo legge da YA_UPDATE_API.
Uso: tools/finta-release.py <cartella> <versione> <file in cui scrivere l'indirizzo>        GPL-3.0-or-later."""
import functools, hashlib, http.server, json, os, sys

cart, ver, dove = os.path.abspath(sys.argv[1]), sys.argv[2], sys.argv[3]
srv = http.server.ThreadingHTTPServer(("127.0.0.1", 0), functools.partial(http.server.SimpleHTTPRequestHandler, directory=cart))
base = f"http://127.0.0.1:{srv.server_address[1]}"
assets = []
for f in sorted(os.listdir(cart)):
    with open(os.path.join(cart, f), "rb") as h:
        dati = h.read()
    assets.append({"name": f, "size": len(dati), "digest": "sha256:" + hashlib.sha256(dati).hexdigest(), "browser_download_url": f"{base}/{f}"})
with open(os.path.join(cart, "releases.json"), "w", encoding="utf-8") as h:
    json.dump([{"tag_name": f"v{ver}", "name": f"YA-CONTEST v{ver}", "draft": False, "prerelease": False, "html_url": base, "body": "Prova del passaggio", "assets": assets}], h)
with open(dove + ".tmp", "w") as h:
    h.write(f"{base}/releases.json")
os.replace(dove + ".tmp", dove)
srv.serve_forever()
