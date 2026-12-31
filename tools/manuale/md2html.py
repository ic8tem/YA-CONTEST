#!/usr/bin/env python3
# YA-CONTEST — GPL-3.0-or-later
# Manuale (data/manuale/Manuale*.md, formato semplice) → HTML da stampare in PDF con Chromium (tools/manuale/pdf.js).
# Formato: # titolo, ## capitolo, ### paragrafo, #### sottoparagrafo, "- " elenchi, "1. " elenchi numerati,
# tabelle | a | b | con riga |---|, "> NOTA:" / "> ATTENZIONE:" (o "> ℹ" / "> ⚠" nelle traduzioni), **grassetto**, `codice`, righe fra ``` e ```.
import base64, html, os, re, sys

# icona del programma in copertina (src/YaContest.App/Assets/Icon/icon-256.png)
_ICON = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "src", "YaContest.App", "Assets", "Icon", "icon-256.png")
LOGO = ('<img class="logo" alt="" src="data:image/png;base64,' + base64.b64encode(open(_ICON, "rb").read()).decode() + '">') if os.path.exists(_ICON) else ""

RTL = {"ar", "he", "ur"}

def inline(t):
    t = html.escape(t, quote=False)
    t = re.sub(r"`([^`]+)`", r"<code>\1</code>", t)
    t = re.sub(r"\*\*([^*]+)\*\*", r"<b>\1</b>", t)
    return t

def convert(md, lang):
    out, lst, tbl, para = [], None, [], []
    title = "YA-CONTEST"
    def flush():
        nonlocal lst, tbl, para
        if para: out.append("<p>" + " ".join(inline(x) for x in para) + "</p>"); para = []
        if lst: out.append(f"</{lst}>"); lst = None
        if tbl:
            rows = [r for r in tbl if not re.match(r"^\|\s*:?-{3,}", r)]
            h = "<table>"
            for i, r in enumerate(rows):
                cells = [c.strip() for c in r.strip().strip("|").split("|")]
                tag = "th" if i == 0 else "td"
                h += "<tr>" + "".join(f"<{tag}>{inline(c)}</{tag}>" for c in cells) + "</tr>"
            out.append(h + "</table>"); tbl = []
    code = None
    for raw in md.splitlines():
        l = raw.rstrip()
        if l.startswith("```"):   # righe da copiare così come sono, fino al ``` di chiusura
            if code is None: flush(); code = []
            else: out.append('<pre dir="ltr">' + html.escape("\n".join(code), quote=False) + "</pre>"); code = None
            continue
        if code is not None: code.append(l); continue
        if l.startswith("|"):
            if para or lst: flush()
            tbl.append(l); continue
        if tbl: flush()
        if not l.strip(): flush(); continue
        m = re.match(r"^(#{1,4}) (.*)", l)
        if m:
            flush(); n = len(m.group(1))
            if n == 1: title = m.group(2); out.append(LOGO + f'<h1 class="cover">{inline(m.group(2))}</h1>'); continue
            out.append(f"<h{n}>{inline(m.group(2))}</h{n}>"); continue
        if l.startswith("> "):
            flush(); t = l[2:]
            warn = t.startswith("ATTENZIONE") or t.startswith("⚠")
            out.append(f'<div class="{"warn" if warn else "note"}">{inline(t)}</div>'); continue
        m = re.match(r"^(\s*)- (.*)", l)
        if m:
            if para: flush()
            if lst != "ul":
                if lst: out.append(f"</{lst}>")
                out.append("<ul>"); lst = "ul"
            out.append(f"<li>{inline(m.group(2))}</li>"); continue
        m = re.match(r"^\d+\. (.*)", l)
        if m:
            if para: flush()
            if lst != "ol":
                if lst: out.append(f"</{lst}>")
                out.append("<ol>"); lst = "ol"
            out.append(f"<li>{inline(m.group(1))}</li>"); continue
        if lst: out.append(f"</{lst}>"); lst = None
        para.append(l.strip())
    flush()
    d = "rtl" if lang in RTL else "ltr"
    css = """
@page { size: A4; margin: 18mm 16mm 18mm 16mm; }
body { font-family: 'Inter','Noto Sans','DejaVu Sans',sans-serif; font-size: 10.5pt; line-height: 1.45; color: #111; }
img.logo { display: block; width: 46mm; height: 46mm; margin: 30mm 0 0; }
h1.cover { font-size: 26pt; margin: 40mm 0 8mm; }
img.logo + h1.cover { margin-top: 10mm; }
h2 { font-size: 17pt; page-break-before: always; border-bottom: 2px solid #1b6fd1; padding-bottom: 3px; }
h3 { font-size: 13pt; margin-top: 14pt; } h4 { font-size: 11pt; }
table { border-collapse: collapse; width: 100%; margin: 6pt 0; font-size: 9.5pt; }
th, td { border: 1px solid #bbb; padding: 3pt 5pt; vertical-align: top; text-align: start; } th { background: #eef3fa; }
code { font-family: 'DejaVu Sans Mono',monospace; background: #f1f1f1; padding: 0 2px; font-size: 9.5pt; }
pre { font-family: 'DejaVu Sans Mono',Consolas,monospace; background: #f1f1f1; border-radius: 4px; padding: 6pt 8pt; margin: 6pt 0; font-size: 9pt; white-space: pre-wrap; overflow-wrap: anywhere; text-align: left; page-break-inside: avoid; }
.note, .warn { border-radius: 4px; padding: 6pt 8pt; margin: 6pt 0; } .note { background: #e8f0fd; } .warn { background: #fdf0e1; }
tr, li, .note, .warn { page-break-inside: avoid; }
"""
    return f'<!DOCTYPE html><html lang="{lang}" dir="{d}"><head><meta charset="utf-8"><title>{html.escape(title)}</title><style>{css}</style></head><body>{"".join(out)}</body></html>'

if __name__ == "__main__":
    src, lang, dst = sys.argv[1], sys.argv[2], sys.argv[3]
    open(dst, "w", encoding="utf-8").write(convert(open(src, encoding="utf-8").read(), lang))
