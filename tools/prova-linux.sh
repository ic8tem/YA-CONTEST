#!/usr/bin/env bash
# Prove dei pacchetti Linux su GitHub: le esegue tutte anche se una fallisce, e scrive il motivo come annotazione
# (si legge nella pagina senza aprire il log).
# Il pacchetto Arch è facoltativo (tools/note-release.py): se non va si butta e la versione esce senza.
# Uso: tools/prova-linux.sh <linux-x64|linux-arm64> <versione> [cartella dei pacchetti]    GPL-3.0-or-later.
set -u
. "$(dirname "$0")/strumenti.sh"
export IMG_FEDORA IMG_ARCH
g="$1"; v="$2"; p="${3:-publish}"; falliti=0; log="$(mktemp)"

prova() {   # prova <nome> <comando bash> [facoltativo]: esce con 1 se non riesce
  local e=0
  echo "=== $1"
  bash -euo pipefail -c "$2" >"$log" 2>&1 || e=$?
  cat "$log"
  [ $e = 0 ] && { echo "--- $1: riuscita"; return 0; }
  local tipo=error; if [ "${3:-}" = facoltativo ]; then tipo=warning; else falliti=$((falliti + 1)); fi
  echo "::$tipo title=$g, $1 (uscita $e)::$(tail -n 25 "$log" | tail -c 2500 | tr -d '\r' | sed 's/%/%25/g' | awk '{printf "%s%%0A", $0}')"
  return 1
}

export G="$g" V="$v" P="$p"
prova "cartella portatile" 'bash tools/prova-pacchetto.sh "$P/YA-CONTEST-$V-$G"'
# test_yartty ricorda la cartella in cui è stato compilato, che qui non c'è: la libreria gliela si indica
prova "motore RTTY" 'd="native/ionotty/out/$G"; chmod +x "$d/test_yartty"; LD_LIBRARY_PATH="$PWD/$d" "$d/test_yartty" loop'
prova "AppImage" 'chmod +x "$P"/*.AppImage; "$P"/*.AppImage --appimage-extract-and-run --prova-pacchetto'
prova "deb" 'sudo apt-get install -y "./$P"/*.deb >/dev/null; ya-contest --prova-pacchetto; cat /etc/apt/sources.list.d/ya-contest.list; test ! -e /etc/apt/apt.conf.d/52ya-contest-unattended'
if [ "$g" = linux-x64 ]; then
  prova "rpm in Fedora" 'docker run --rm -v "$PWD/$P:/p" "$IMG_FEDORA" sh -c "dnf install -y -q /p/ya-contest-*.rpm >/dev/null && ya-contest --prova-pacchetto"'
  # il contenitore è fermo a una data: prima si porta ad Arch di oggi, cominciando dalle chiavi dei pacchetti
  if ls "$p"/ya-contest-*.pkg.tar.zst >/dev/null 2>&1; then
    prova "Arch" 'docker run --rm -v "$PWD/$P:/p" "$IMG_ARCH" sh -ec "p=\"pacman --disable-sandbox --noconfirm\"; \$p -Sy archlinux-keyring >/dev/null; \$p -Su >/dev/null; \$p -U /p/ya-contest-*.pkg.tar.zst >/dev/null; ya-contest --prova-pacchetto"' facoltativo ||
      rm -f "$p"/ya-contest-*.pkg.tar.zst
  fi
fi
rm -f "$log"
[ $falliti = 0 ] || { echo "prove fallite: $falliti"; exit 1; }
echo "tutte le prove riuscite"
