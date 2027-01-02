#!/bin/bash
# Prova di YA-CONTEST su un Mac vero: apre il .dmg, controlla la firma e le librerie, avvia l'app e guarda che resti aperta.
# Informa e basta: se fallisce, o se il Mac di GitHub manca, la bozza si prepara lo stesso e decide l'utente (docs/PUBBLICARE.md).
# Uso: tools/prova-mac.sh <file.dmg>    su un Mac; va bene la bash 3.2 di macOS. GPL-3.0-or-later.
set -u
riep="${GITHUB_STEP_SUMMARY:-/dev/null}"
t="$(mktemp -d)"; app="$t/YA-CONTEST.app"; mkdir "$t/disco"
fine() { osascript -e 'quit app "YA-CONTEST"' > /dev/null 2>&1; pkill -f "$app/Contents/" 2> /dev/null; hdiutil detach "$t/disco" -quiet 2> /dev/null; rm -rf "$t"; }
trap fine EXIT
err() {
  echo "::warning title=Prova sul Mac::$1"
  { echo "## Prova sul Mac: non riuscita"; echo; echo "$1."; echo; echo "La bozza si prepara lo stesso. **Decidi tu** se pubblicarla: il resto delle prove non dipende da questa."; } | tee -a "$riep"
  exit 1
}
aperta() { pgrep -f "$app/Contents/.*YA-CONTEST" > /dev/null; }

hdiutil attach "$1" -nobrowse -readonly -mountpoint "$t/disco" > "$t/log" 2>&1 || { cat "$t/log"; err "il .dmg non si apre: $(tail -1 "$t/log")"; }
cp -R "$t/disco/YA-CONTEST.app" "$app" || err "nel .dmg non c'è YA-CONTEST.app"
codesign --verify --deep --strict "$app" 2> "$t/log" || { cat "$t/log"; err "la firma dell'app non torna"; }
"$app/Contents/MacOS/YA-CONTEST" --prova-pacchetto 2>&1 | tee "$t/log"
[ "${PIPESTATUS[0]}" = 0 ] || err "mancano delle librerie (--prova-pacchetto)"
open -n "$app" || err "macOS non apre l'app"
n=0; while ! aperta; do n=$((n + 1)); [ $n -lt 30 ] || err "l'app non parte"; sleep 1; done
# deve restare aperta: un errore all'avvio la chiude nei primi secondi
n=0; while [ $n -lt "${SECONDI:-25}" ]; do sleep 1; n=$((n + 1)); aperta || err "l'app si è chiusa da sola dopo $n secondi"; done
{ echo "## Prova sul Mac: riuscita"; echo; echo "Su macOS $(sw_vers -productVersion) ($(uname -m)) il .dmg si apre, l'app parte e resta aperta."; } | tee -a "$riep"
