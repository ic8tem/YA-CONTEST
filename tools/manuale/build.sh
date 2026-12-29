#!/usr/bin/env bash
# Crea i PDF del manuale (tutte le lingue) in data/manuale/pdf/. Richiede python3, node e Playwright con Chromium.
set -e
root="$(cd "$(dirname "$0")/../.." && pwd)"; cd "$root"
tmp="$(mktemp -d)"; out="data/manuale/pdf"; mkdir -p "$out"
args=()
for f in data/manuale/Manuale*.md; do
  b="$(basename "$f" .md)"; lang="${b#Manuale}"; lang="${lang#.}"; [ -z "$lang" ] && lang=it
  python3 tools/manuale/md2html.py "$f" "$lang" "$tmp/$b.html"
  args+=("$tmp/$b.html" "$out/$b.pdf")
done
node tools/manuale/pdf.js "${args[@]}"
rm -rf "$tmp"
