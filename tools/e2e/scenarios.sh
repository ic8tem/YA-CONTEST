#!/usr/bin/env bash
# YA-CONTEST — scenari end-to-end sotto Xvfb (radio rigctld finta, cluster finto, WSJT-X finto).
# Requisiti: Xvfb, xdotool, ImageMagick (import), rigctld/rigctl (Hamlib), python3, app già compilata.
# Uso:  E2E=/tmp/ya-e2e APP=/percorso/bin/Release/net8.0/YA-CONTEST tools/e2e/scenarios.sh cqww|ct|iac|wae|ft8|crash|all
# Le schermate finiscono in $E2E/shots, i profili (HOME finti) in $E2E/home/<nominativo>.
set -u
HERE="$(cd "$(dirname "$0")" && pwd)"
: "${E2E:=/tmp/ya-e2e}"; mkdir -p "$E2E"
[ -e "$E2E/tools" ] || ln -s "$HERE" "$E2E/tools"
source "$HERE/e2e_lib.sh"
esm() { t "$1"; k Return; if [ -n "${2:-}" ]; then t "$2"; k Return; fi; sleep 0.3; }

cqww() {   # (a) CQ WW CW, ESM: QSO, doppio, Alt+W, Alt+U, tasti F, QSY dal campo nominativo, spot
  start_x 1920x1080; start_rig; start_cluster 3
  write_settings IU0TEST JN61FW CQWWCW esm "" 15 28; start_app
  for c in "DL1ABC 14" "F5XYZ 14" "JA1AAA 25" "K1ZZ 5" "VK2AB 30"; do set -- $c; esm $1 $2; done
  t DL1ABC; k Return; shot a_dupe; k alt+w
  t 7012; k Return; sleep 1.5; echo "radio dopo 7012: $(rig f)"
  rig F 21025000; sleep 2; shot a_rig21_chip   # il chip di banda resta sul 40 (bug)
  t 14000; k Return; sleep 4; k ctrl+Down; sleep 1; echo "radio dopo Ctrl+Giù: $(rig f)"
  k alt+w; k alt+u; sleep 0.3; shot a_sp_button   # il pulsante S&P resta senza scritta (bug)
  for f in F1 F2 F3 F4 F5 F6 F7 F8 F9 F12; do k $f; done
  echo "QSO nel log: $(nlog)"
}

ct() {     # (b) modo Invio CT/QARTest
  start_x 1920x1080; start_rig
  write_settings IU0CT JN61FW CQWPXCW ct "" 15 28; start_app
  t DL1ABC; k Return; k space; t 123; k Return
  t F5XYZ; k space; t 7; k plus
  t G3AAA; k Insert; k space; t 55; k Return
  echo "QSO nel log: $(nlog) (attesi 3)"; shot b_ct
}

iac() {    # (d) IAC VHF a 1024x768, locatori, mappa, chip 70cm
  start_x 1024x768; start_rig; rig F 144050000
  write_settings IU0VHF JN61FW IAC esm RM 15 28; start_app
  for c in "S51ABC JN76EB" "OE3XYZ JN88DE" "9A1AA JN75AA" "I5ABC JN53AB" "F6AAA JN23AA"; do set -- $c; esm $1 $2; done
  esm YY1ZZ JN6; echo "locatore non valido registrato? QSO=$(nlog)"
  xdotool mousemove 786 103 click 1; sleep 1; shot d_map
  xdotool mousemove 689 54 click 1; sleep 1.5; echo "chip 70cm -> $(rig f) Hz"
}

wae() {    # (c) WAE RTTY, QTC con Ctrl+Z
  start_x 1920x1080; start_rig; rig F 14085000; rig M PKTUSB 2400
  write_settings IU0WAE JN61FW WAERTTY esm "" 15 28; start_app
  for c in "W1AW 101" "JA1AAA 55" "VK2AB 12"; do set -- $c; esm $1 $2; done
  t W1AW; k ctrl+z; sleep 0.5
  t 1203; k Tab; t K1ZZ; k Tab; t 45; k ctrl+z; shot c_qtc   # Ctrl+Z dal riquadro QTC non chiude (bug)
}

ft8() {    # WSJT-X finto: decodifiche e QSOLogged in ARI FT8
  start_x 1920x1080; start_rig; rig F 144174000; rig M PKTUSB 2400
  write_settings IU0FT JN61FW ARIFT8 esm RM 15 28; start_app
  python3 -W ignore "$HERE/wsjtx_sim.py" 2237 2 FT8 144174000 4 "" JN61    # senza scambio: il quadrato va perso (bug)
  python3 -W ignore "$HERE/wsjtx_sim.py" 2237 3 FT8 144174000 8 "{grid}" JN61
  sleep 2; echo "QSO nel log: $(nlog)"; shot w_ft8
}

crash() {  # (f) kill -9 a metà contest, riavvio, Ctrl+Maiusc+Z
  start_x 1920x1080; start_rig
  write_settings IU0CRASH JN61FW CQWWCW esm "" 15 28; start_app
  for c in "DL1ABC 14" "F5XYZ 14" "JA1AAA 25" "K1ZZ 5" "VK2AB 30"; do set -- $c; esm $1 $2; done
  local before; before=$(nlog); kill9_app; start_app
  echo "prima $before, dopo il riavvio $(nlog)"
  esm HA5ABC 15; k ctrl+shift+z; sleep 0.8
  echo "dopo Ctrl+Maiusc+Z (menu mai aperto): $(nlog)"   # non annulla finché il menu Modifica non è stato aperto (bug)
}

case "${1:-all}" in
  all) for s in cqww ct iac wae ft8 crash; do echo "== $s"; $s; stop_app; done ;;
  *) "$1"; stop_app ;;
esac
stop_all
exit 0
