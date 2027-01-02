#!/usr/bin/env python3
"""Rigenera docs/CONTEST.md dai file data/contests/*.json (YA-CONTEST): elenco dei contest diviso in HF e VHF/UHF,
con sponsor, bande, modi, link al regolamento e stato delle regole."""
import glob, json, os, re

root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
doc_path = os.path.join(root, "docs", "CONTEST.md")

HF = ["160", "80", "60", "40", "30", "20", "17", "15", "12", "10"]
VHF_ORDER = ["6", "4", "2", "1.25m", "70cm", "33cm", "23cm", "13cm", "9cm", "6cm", "3cm", "1.2cm", "6mm", "4mm", "2.5mm", "2mm", "1.2mm"]
VHF_LABEL = {"6": "50", "4": "70", "2": "144", "1.25m": "222", "70cm": "432", "33cm": "902", "23cm": "1,3G", "13cm": "2,3G",
             "9cm": "3,4G", "6cm": "5,7G", "3cm": "10G", "1.2cm": "24G", "6mm": "47G", "4mm": "76G", "2.5mm": "122G",
             "2mm": "134G", "1.2mm": "241G"}
GENERIC = {"DX", "DXPEDITION", "STATION", "ATTIVAZIONE"}


def cell(s):
    return (s or "").replace("|", "/").replace("\n", " ").strip()


def bands_text(bands):
    hf = [b for b in HF if b in bands]
    vu = [VHF_LABEL[b] for b in VHF_ORDER if b in bands]
    parts = []
    if hf:
        # 160–10 m per gli elenchi continui, altrimenti la lista
        idx = [HF.index(b) for b in hf]
        cont = idx == list(range(idx[0], idx[-1] + 1)) and len(hf) > 3
        parts.append(f"{hf[0]}–{hf[-1]} m" if cont else "/".join(hf) + " m")
    mhz = [v for v in vu if not v.endswith("G")]
    ghz = [v[:-1] for v in vu if v.endswith("G")]
    if mhz: parts.append("/".join(mhz) + " MHz")
    if ghz: parts.append("/".join(ghz) + " GHz")
    return ", ".join(parts)


def rules_state(d):
    rv = (d.get("rulesVersion") or "").upper()
    txt = rv + " " + (d.get("notes") or "").upper()
    full = "rules" in d
    if "PLACEHOLDER" in txt:
        s = "segnaposto"
    elif "DA VERIFICARE" in rv or ("VERIFIC" not in rv and "DA VERIFICARE" in txt):
        s = "da verificare"
    elif "DA VERIFICARE" in txt or "NON MODELLAT" in txt:
        s = "verificate (dettagli nelle note)"
    else:
        s = "verificate"
    return s + (", regolamento completo" if full else "")


def year(d):
    # prima l'anno nel link del regolamento (l'edizione letta), poi il primo anno citato in rulesVersion
    for src in (d.get("rulesUrl") or "", d.get("rulesVersion") or ""):
        m = re.findall(r"(?<!\d)(20[0-3]\d)(?!\d)", src)
        if m: return m[0]
    return ""


hf_rows, vu_rows = [], []
for f in sorted(glob.glob(os.path.join(root, "data", "contests", "*.json"))):
    fid = os.path.basename(f)[:-5]
    if fid in GENERIC:
        continue
    d = json.load(open(f, encoding="utf-8"))
    bands = d.get("bands", [])
    name = cell(d.get("name", fid) + (f" ({d['altName']})" if d.get("altName") else ""))
    url = (d.get("rulesUrl") or "").strip()
    y = year(d)
    link = f"[regolamento{' ' + y if y else ''}]({url})" if url.startswith("http") else (y or "—")
    fmt = (d.get("logFormat") or "cabrillo").lower()
    cab = d.get("cabrillo", "")
    log = f"`{cab}`" if cab and fmt == "cabrillo" else (f"{fmt.upper()}" + (f" (`{cab}`)" if cab else ""))
    row = (name.lower(), f"| {name} | {cell(d.get('sponsor'))} | {bands_text(bands)} | {cell('/'.join(d.get('modes', [])))} | {link} | {rules_state(d)} | {log} | `{fid}.json` |")
    (hf_rows if any(b in HF for b in bands) else vu_rows).append(row)

hf_rows.sort(); vu_rows.sort()
head = "| Contest | Sponsor | Bande | Modi | Regolamento | Regole nel programma | Log | File |\n|---|---|---|---|---|---|---|---|"
out = [
    "# Contest supportati da YA-CONTEST", "",
    f"{len(hf_rows) + len(vu_rows)} contest: **{len(hf_rows)} HF** (anche quelli che hanno in più i 6 m o le VHF) e **{len(vu_rows)} VHF/UHF/microonde**. "
    "Elenco generato da `tools/gen_contest_list.py` dai file in `data/contests/`; oltre ai contest ci sono i profili generici DX, DXpedition e Attivazione (POTA, SOTA, WWFF, castelli).", "",
    "«Regolamento» porta al regolamento ufficiale usato per la definizione (l'anno è quello dell'edizione letta). "
    "«Regolamento completo» vuol dire che il programma conosce anche QSO ammessi, categorie, tempi, segmenti e invio del log "
    "(File › Verifica del regolamento); «da verificare» vuol dire che punti o moltiplicatori vanno confrontati col regolamento prima della gara.", "",
    "## HF", "", head, *[r[1] for r in hf_rows], "",
    "## VHF, UHF e microonde", "", head, *[r[1] for r in vu_rows], "",
]
open(doc_path, "w", encoding="utf-8").write("\n".join(out))
print(len(hf_rows), "HF,", len(vu_rows), "VHF/UHF")
