#!/usr/bin/env bash
# Pacchetto della versione di prova («PROVA 1.0»), da dare a mano: prende un pacchetto già fatto da tools/publish.sh (zip di Windows o macOS,
# tar.gz di Linux) e ci mette il segno che le dà una cartella e un profilo suoi. Non il setup, .deb, AppImage o .dmg: quelli stanno dove non
# si può scrivere, o aggiornano il programma già installato.
# Uso: tools/prova.sh <pacchetto.zip|.tar.gz> <cartella di uscita>      Servono: zip e unzip, oppure tar. GPL-3.0-or-later.
set -euo pipefail
src="$(cd "$(dirname "$1")" && pwd)/$(basename "$1")"; out="$(mkdir -p "$2" && cd "$2" && pwd)"
here="$(cd "$(dirname "$0")/.." && pwd)"
case "$src" in
  *-app.zip) echo "serve lo zip della cartella, non quello della app" >&2; exit 2 ;;
  *.zip) tipo=zip ;; *.tar.gz) tipo=tar ;; *) echo "pacchetto non adatto: $src" >&2; exit 2 ;;
esac
nome="$(basename "$src")"; nome="${nome%.zip}"; nome="${nome%.tar.gz}"; nome="${nome/YA-CONTEST-/YA-CONTEST-PROVA-}"
t="$(mktemp -d)"; trap 'rm -rf "$t"' EXIT
if [ $tipo = zip ]; then unzip -q "$src" -d "$t/da"; else mkdir "$t/da"; tar xzf "$src" -C "$t/da"; fi
set -- "$t/da"/*
[ $# = 1 ] && { [ -f "$1/YA-CONTEST" ] || [ -f "$1/YA-CONTEST.exe" ]; } || { echo "nel pacchetto non c'è una cartella sola col programma" >&2; exit 1; }
[ ! -e "$1/profilo" ] || { echo "nel pacchetto c'è già un profilo: non si distribuisce" >&2; exit 1; }
mv "$1" "$t/$nome"
: > "$t/$nome/profilo-di-prova"; : > "$t/$nome/portable.txt"; rm -f "$t/$nome/portable.txt.esempio"
cp "$here/packaging/prova/LEGGIMI-PROVA.txt" "$t/$nome/"
if [ $tipo = zip ]; then rm -f "$out/$nome.zip"; (cd "$t" && zip -qry "$out/$nome.zip" "$nome"); ls -la "$out/$nome.zip"
else tar czf "$out/$nome.tar.gz" -C "$t" "$nome"; ls -la "$out/$nome.tar.gz"; fi
