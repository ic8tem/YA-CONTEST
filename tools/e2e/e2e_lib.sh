# Funzioni per i test end-to-end di YA-CONTEST sotto Xvfb (source questo file).
# Variabili: E2E (cartella di lavoro), APP (eseguibile YA-CONTEST), DISPLAY_NR (default 99).
: "${E2E:=/tmp/ya-e2e}"
: "${DISPLAY_NR:=99}"
export DISPLAY=":$DISPLAY_NR"
export AVALONIA_TELEMETRY_OPTOUT=1
SHOTS="$E2E/shots"; mkdir -p "$SHOTS"

start_x() {   # start_x 1920x1080
  [ -f "$E2E/xvfb.pid" ] && kill "$(cat "$E2E/xvfb.pid")" 2>/dev/null; sleep 0.5
  nohup Xvfb ":$DISPLAY_NR" -screen 0 "${1:-1920x1080}x24" -nolisten tcp >"$E2E/xvfb.log" 2>&1 & echo $! >"$E2E/xvfb.pid"
  sleep 1.5
}

start_rig() {
  [ -f "$E2E/rig.pid" ] && kill "$(cat "$E2E/rig.pid")" 2>/dev/null; sleep 0.3
  nohup rigctld -m 1 -t 4532 >"$E2E/rigctld.log" 2>&1 & echo $! >"$E2E/rig.pid"
  sleep 0.8
  rigctl -m 2 -r 127.0.0.1:4532 F 14025000; rigctl -m 2 -r 127.0.0.1:4532 M CW 500
}
rig() { rigctl -m 2 -r 127.0.0.1:4532 "$@"; }

start_cluster() {   # start_cluster [intervallo]
  [ -f "$E2E/cluster.pid" ] && kill "$(cat "$E2E/cluster.pid")" 2>/dev/null; sleep 0.3
  nohup python3 "$E2E/tools/cluster_sim.py" 7300 "${1:-3}" >"$E2E/cluster.log" 2>&1 & echo $! >"$E2E/cluster.pid"
  sleep 0.5
}

# profilo: write_settings CALL LOC CONTEST ENTERMODE [PROVINCE] [CQ] [ITU]
write_settings() {
  local h="$E2E/home/$1"; mkdir -p "$h/.config/YA-CONTEST"
  export HOME="$h"; export XDG_CONFIG_HOME="$h/.config"; echo "$h" >"$E2E/current_home"
  cat >"$h/.config/YA-CONTEST/impostazioni.json" <<EOF
{
  "Station": { "Call": "$1", "Locator": "$2", "CqZone": ${6:-15}, "ItuZone": ${7:-28}, "Province": "${5:-}", "AriAsc": "C08", "Section": "", "IotaRef": "" },
  "LastContest": "$3",
  "LastLogFile": "",
  "RigType": "rigctld",
  "RigctldHost": "127.0.0.1:4532",
  "ClusterAutoConnect": true,
  "ClusterHost": "127.0.0.1:7300",
  "SettingsVersion": 2,
  "WsjtxUdp": true,
  "WsjtxPort": 2237,
  "N1mmUdp": false,
  "EnterMode": "$4",
  "CwKeyer": "none",
  "CwDecoder": false
}
EOF
}

start_app() {
  stop_app
  (cd "$E2E" && YA_FULLSCREEN_TEST=${FULL:-1} nohup "$APP" >"$E2E/app.log" 2>&1 & echo $! >"$E2E/app.pid")
  WID=""
  for i in $(seq 1 60); do
    find_wid; [ -n "$WID" ] && break; sleep 0.5
  done
  sleep 2; find_wid
  [ -n "$WID" ] && xdotool windowfocus "$WID" 2>/dev/null
  echo "WID=$WID"
}
find_wid() { WID=""; for w in $(xdotool search --name "YA-CONTEST" 2>/dev/null); do case "$(xdotool getwindowname $w)" in "YA-CONTEST — "*) WID=$w;; esac; done; }
# si fermano solo i processi avviati da qui (altri test possono usare YA-CONTEST sulla stessa macchina)
stop_app() { [ -f "$E2E/app.pid" ] && kill "$(cat "$E2E/app.pid")" 2>/dev/null; sleep 1; }
kill9_app() { kill -9 "$(cat "$E2E/app.pid")"; sleep 1; }
app_pid() { cat "$E2E/app.pid"; }

shot() { import -window root "$SHOTS/$1.png"; echo "$SHOTS/$1.png"; }
k() { xdotool key --delay 60 "$@"; sleep 0.25; }
t() { xdotool type --delay 40 "$1"; sleep 0.3; }
# qso CALL EXCH... : scrive il nominativo, Spazio, scambio, Invio
qso() { local c=$1; shift; t "$c"; for e in "$@"; do k space; t "$e"; done; k Return; sleep 0.4; }
cfg() { echo "$HOME/.config/YA-CONTEST"; }
logfile() { ls -t "$(cfg)/log/"*.yalog 2>/dev/null | head -1; }
nlog() { python3 - "$(logfile)" <<'EOF'
import json,sys
L={}
for line in open(sys.argv[1]):
    try: r=json.loads(line)
    except Exception: continue
    if r["Op"]=="add": L[r["Q"]["Id"]]=r["Q"]
    elif r["Op"]=="upd": L[r["Q"]["Id"]]=r["Q"]
    elif r["Op"]=="del": L.pop(r["Id"],None)
print(len(L))
EOF
}
stop_all() { for f in app rig cluster xvfb; do [ -f "$E2E/$f.pid" ] && kill "$(cat "$E2E/$f.pid")" 2>/dev/null; rm -f "$E2E/$f.pid"; done; }
# il profilo scelto per ultimo con write_settings resta attivo nelle shell successive
if [ -f "$E2E/current_home" ]; then export HOME="$(cat "$E2E/current_home")"; export XDG_CONFIG_HOME="$HOME/.config"; fi
