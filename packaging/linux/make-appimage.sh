#!/usr/bin/env bash
# AppImage: un solo file, gira su quasi tutte le distribuzioni con glibc. Si aggiorna da sola (Updater.ReplaceScript).
# Da packaging/linux/make-appimage.sh di IP-TRX-CTRL di IC8TEM (AGPL-3.0), riusato dall'autore in YA-CONTEST (GPL-3.0).
# Uso: packaging/linux/make-appimage.sh <linux-x64|linux-arm64> <cartella pubblicata> <versione> <cartella di uscita>
# Con argomento «--vhf» o avviata con un nome che finisce per «-VHF» apre il modulo VHF.
set -euo pipefail
. "$(dirname "$0")/comune.sh"
. "$(dirname "$0")/../../tools/strumenti.sh"
arch_di "$1"
src="$(cd "$2" && pwd)"; ver="$3"; out="$(mkdir -p "$4" && cd "$4" && pwd)"
[ "$(uname -m)" = "$GNU" ] || { echo "l'AppImage $GNU si costruisce su un computer $GNU" >&2; exit 1; }
t="$(mktemp -d)"; trap 'rm -rf "$t"' EXIT; a="$t/YA-CONTEST.AppDir"
albero "$src" "$a"
rm -f "$a/usr/bin/ya-contest" "$a/usr/bin/ya-contest-vhf" "$a/usr/share/applications/ya-contest-vhf.desktop"
ln -s ../../opt/ya-contest/YA-CONTEST "$a/usr/bin/ya-contest"
cp "$a/usr/share/applications/ya-contest.desktop" "$a/ya-contest.desktop"
cp "$a/usr/share/icons/hicolor/256x256/apps/ya-contest.png" "$a/ya-contest.png"
cat > "$a/AppRun" <<'RUN'
#!/bin/sh
qui="$(dirname "$(readlink -f "$0")")"
# senza ICU nel sistema .NET non parte: si va avanti senza le regole delle lingue
if ! (ldconfig -p 2>/dev/null || /sbin/ldconfig -p 2>/dev/null) | grep -q libicuuc; then export DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1; fi
p=YA-CONTEST
case "$ARGV0" in *-VHF|*-vhf) p=YA-CONTEST-VHF ;; esac
if [ "$1" = --vhf ]; then shift; p=YA-CONTEST-VHF; fi
exec "$qui/opt/ya-contest/$p" "$@"
RUN
chmod 755 "$a/AppRun"
sha="APPIMAGETOOL_SHA_$GNU"; scarica "$APPIMAGETOOL_URL/appimagetool-$GNU.AppImage" "${!sha}" "$t/appimagetool"
sha="APPRUNTIME_SHA_$GNU"; scarica "$APPRUNTIME_URL/runtime-$GNU" "${!sha}" "$t/runtime"
chmod +x "$t/appimagetool"
f="$out/YA-CONTEST-$ver-$GNU.AppImage"
ARCH=$GNU "$t/appimagetool" --appimage-extract-and-run --runtime-file "$t/runtime" "$a" "$f"
ls -la "$f"
