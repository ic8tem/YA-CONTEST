#!/usr/bin/env bash
# Prova un pacchetto Linux già estratto: librerie native (--prova-pacchetto) e apertura della finestra su uno schermo finto (Xvfb).
# Uso: tools/prova-pacchetto.sh <cartella col programma>    GPL-3.0-or-later.
set -eu
t="$(mktemp -d)"; cp -r "$1"/. "$t/"; cd "$t"; touch portable.txt   # profilo dentro la copia
chmod +x YA-CONTEST YA-CONTEST-VHF
./YA-CONTEST --prova-pacchetto
for f in Avalonia dotnet ONNX-Runtime DeepCW DeepRTTY Concentus-Opus SkiaSharp-HarfBuzzSharp; do [ -s "licenze/$f.txt" ] || { echo "manca licenze/$f.txt"; exit 1; }; done
command -v xvfb-run >/dev/null || { echo "manca xvfb-run: finestra non provata"; exit 0; }
for p in YA-CONTEST YA-CONTEST-VHF; do
  # deve restare aperto finché non lo si ferma: timeout esce con 124 (143 in Alpine)
  e=0; timeout "${SECONDI:-25}" xvfb-run -a "./$p" --render=software >"$p.log" 2>&1 || e=$?
  case $e in 124|143) echo "$p: la finestra resta aperta" ;; *) echo "$p si è chiuso da solo ($e)"; tail -30 "$p.log"; cat profilo/diagnosi/errori.log 2>/dev/null | tail -20; exit 1 ;; esac
done
rm -rf "$t"
