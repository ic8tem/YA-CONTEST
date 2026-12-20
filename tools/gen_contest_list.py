#!/usr/bin/env python3
"""Rigenera docs/CONTEST.md dai file data/contests/*.json (YA-CONTEST).
Le note "Regole" già scritte a mano nella tabella si conservano; per i contest nuovi si deducono
da rulesVersion/notes ("DA VERIFICARE" → da verificare)."""
import glob, json, os, re, sys

root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
doc_path = os.path.join(root, "docs", "CONTEST.md")
old = open(doc_path, encoding="utf-8").read() if os.path.exists(doc_path) else ""
keep = {}
for line in old.splitlines():
    m = re.match(r"^\|(.*)\|(.*)\|(.*)\|(.*)\|\s*`([^`]+)\.json`\s*\|$", line)
    if m: keep[m.group(5)] = m.group(4).strip()

rows = []
for f in sorted(glob.glob(os.path.join(root, "data", "contests", "*.json"))):
    fid = os.path.basename(f)[:-5]
    d = json.load(open(f, encoding="utf-8"))
    fmt = d.get("logFormat", "cabrillo")
    cab = d.get("cabrillo", "")
    code = f"`{cab}`" if cab and fmt == "cabrillo" else (f"`{cab}` (log {fmt.upper()})" if cab else f"— (log {fmt.upper()})")
    modes = "/".join(d.get("modes", []))
    txt = (d.get("rulesVersion", "") + " " + d.get("notes", "")).upper()
    rv = d.get("rulesVersion", "").upper()
    if "PLACEHOLDER" in txt: auto = "da verificare (segnaposto)"
    elif "DA VERIFICARE" in rv or ("VERIFIC" not in rv and "DA VERIFICARE" in txt): auto = "da verificare"
    elif "DA VERIFICARE" in txt: auto = "verificate, qualche dettaglio da controllare (vedi note)"
    else: auto = "verificate"
    regole = keep.get(fid) or auto
    rows.append((d.get("name", fid), f"| {code} | {d.get('name', fid)} | {modes} | {regole} | `{fid}.json` |"))

rows.sort(key=lambda r: r[0].lower())
out = ["# Contest supportati da YA-CONTEST", "",
       f"Elenco generato da `tools/gen_contest_list.py` dai {len(rows)} file in `data/contests/`.", "",
       "| Codice Cabrillo | Contest | Modi | Regole | File |", "|---|---|---|---|---|"]
out += [r[1] for r in rows]
open(doc_path, "w", encoding="utf-8").write("\n".join(out) + "\n")
print(len(rows), "contest")
