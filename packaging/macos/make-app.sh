#!/usr/bin/env bash
# YA-CONTEST.app per macOS, in un .dmg e in uno zip, dalla cartella pubblicata osx-arm64 o osx-x64 (tools/publish.sh mac).
# Si fa su Linux, senza un Mac: firma «ad hoc» con rcodesign (i Mac Apple Silicon non avviano programmi senza firma),
# immagine con xorriso e compressione con mac.py. Non è la firma di Apple: alla prima apertura macOS chiede conferma.
# Uso: packaging/macos/make-app.sh <osx-arm64|osx-x64> <cartella pubblicata> <versione> <cartella di uscita>
# Servono: python3, zip, xorriso, rcodesign (nel PATH o in RCODESIGN). GPL-3.0-or-later.
set -euo pipefail
case "$1" in osx-arm64) nome=apple-silicon ;; osx-x64) nome=intel ;; *) echo "sistema non gestito: $1" >&2; exit 2 ;; esac
src="$(cd "$2" && pwd)"; ver="$3"; out="$(mkdir -p "$4" && cd "$4" && pwd)"
here="$(cd "$(dirname "$0")" && pwd)"; rc="${RCODESIGN:-rcodesign}"
t="$(mktemp -d)"; trap 'rm -rf "$t"' EXIT
mkdir "$t/disco"; app="$t/disco/YA-CONTEST.app"
python3 "$here/mac.py" app "$src" "$ver" "$app"
# prima ogni programma e libreria, poi l'app intera (che sigilla anche i dati)
python3 "$here/mac.py" macho "$app/Contents/Resources/app" | while IFS= read -r f; do "$rc" sign "$f" >/dev/null 2>&1 || { echo "firma non riuscita: $f" >&2; exit 1; }; done
"$rc" sign "$app" 2>&1 | tail -3
test -f "$app/Contents/_CodeSignature/CodeResources"
base="$out/YA-CONTEST-$ver-mac-$nome"
rm -f "$base-app.zip" "$base.dmg"
(cd "$t/disco" && zip -qry "$base-app.zip" YA-CONTEST.app)
ln -s /Applications "$t/disco/Applicazioni"
xorriso -as mkisofs -quiet -D -l -V "YA-CONTEST" -no-pad -r -dir-mode 0755 -o "$t/a.iso" "$t/disco"
python3 "$here/mac.py" dmg "$t/a.iso" "$base.dmg"
python3 "$here/mac.py" prova "$base.dmg" "$t/a.iso"
ls -la "$base"*
