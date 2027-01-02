#!/usr/bin/env bash
# Prova il passaggio dalla versione pubblicata prima a quella appena compilata, come lo farebbe un utente. Se fallisce la bozza non
# si prepara. La versione di partenza è sempre una release pubblicata, mai una bozza (tools/rilascio.sh prima).
#   Se la versione di prima conosce «--prova-aggiornamento» si aggiorna da sola: scarica da un GitHub finto, controlla la firma
#   (chiave usa e getta) e si sostituisce. Altrimenti: setup nuovo in silenzio sopra il vecchio, .deb nuovo sopra il vecchio,
#   cartella nuova ricopiata sulla vecchia.
# Alla fine: i file sono tutti quelli nuovi, il programma dice la versione nuova e supera --prova-pacchetto, e un log e un file di
# impostazioni messi prima sono rimasti identici.
# Installa davvero e scrive nel profilo: va usato solo sui computer di GitHub.
# Uso: tools/prova-passaggio.sh <windows|linux> <versione nuova> <cartella dei pacchetti>     (GH_TOKEN, GH_REPO)  GPL-3.0-or-later.
set -euo pipefail
cd "$(dirname "$0")/.."
so="$1"; nuova="$2"; pack="$(cd "$3" && pwd)"
err() { echo "::error title=Passaggio alla versione $nuova ($so)::$*" >&2; exit 1; }
win() { if [ "$so" = windows ]; then cygpath -m "$1"; else printf '%s' "$1"; fi; }   # percorso per un programma di Windows

case "$so" in
  windows) profilo="$(cygpath -u "${APPDATA:?}")/YA-CONTEST"; exe=YA-CONTEST.exe; cart_nome="YA-CONTEST-$nuova-win-x64"; arc=zip ;;
  linux) profilo="${XDG_CONFIG_HOME:-$HOME/.config}/YA-CONTEST"; exe=YA-CONTEST; cart_nome="YA-CONTEST-$nuova-linux-x64"; arc=tar.gz ;;
  *) echo "sistema sconosciuto: $so" >&2; exit 2 ;;
esac
[ ! -e "$profilo" ] || err "qui c'è già un profilo di YA-CONTEST ($profilo): questa prova si fa solo sui computer di GitHub"

vecchia="$(bash tools/rilascio.sh prima "$nuova")"
if [ -z "$vecchia" ]; then echo "::notice::nessuna versione pubblicata prima della $nuova: niente passaggio da provare"; exit 0; fi
v="${vecchia#v}"
echo "=== passaggio da $v a $nuova su $so"
t="$(mktemp -d)"; srv=""
trap '[ -z "$srv" ] || kill "$srv" 2>/dev/null || true; rm -rf "$t" || true' EXIT

# ---- la versione di prima, com'è stata pubblicata
if [ "$so" = windows ]; then vuole="YA-CONTEST-$v-win-x64-setup.exe YA-CONTEST-$v-win-x64.zip"
else vuole="ya-contest_${v}_amd64.deb YA-CONTEST-$v-linux-x64.tar.gz YA-CONTEST-$v-x86_64.AppImage"; fi
mkdir "$t/prima"
modelli=(--pattern SHA256SUMS.txt); for f in $vuole; do modelli+=(--pattern "$f"); done
gh release download "$vecchia" --dir "$t/prima" "${modelli[@]}"
(cd "$t/prima" && for f in $vuole; do [ -s "$f" ] || err "$vecchia non ha $f"; done && sha256sum --quiet --ignore-missing -c SHA256SUMS.txt)

git rev-parse -q --verify "refs/tags/$vecchia" >/dev/null || git fetch -q --depth 1 origin "refs/tags/$vecchia:refs/tags/$vecchia"
da_sola=false
if git grep -qF -e '--prova-aggiornamento' "refs/tags/$vecchia" -- src/YaContest.App; then da_sola=true; fi
echo "la versione $v sa fare la prova da sola: $da_sola"

# ---- attrezzi
estrai() {   # estrai <archivio> <cartella nuova>: il contenuto, senza la cartella che porta il nome della versione
  mkdir -p "$2.tmp"
  # sul Windows di GitHub «unzip» non c'è: lo zip lo apre il tar di Windows
  case "$1" in
    *.zip) if [ "$so" = windows ]; then "$(cygpath -u "${SYSTEMROOT:-C:/Windows}")/System32/tar.exe" -xf "$(win "$1")" -C "$(win "$2.tmp")"; else unzip -q "$1" -d "$2.tmp"; fi ;;
    *) tar xzf "$1" -C "$2.tmp" ;;
  esac
  mv "$2.tmp"/* "$2"; rmdir "$2.tmp"
}
estrai "$pack/$cart_nome.$arc" "$t/nuovo"

semina() {   # semina <profilo>: un log e le impostazioni da ritrovare identici
  mkdir -p "$1/log"
  printf '{\n  "Language": "it",\n  "LastContest": "CQWWCW"\n}\n' > "$1/impostazioni.json"
  head -c 300000 /dev/urandom > "$1/log/Prova del passaggio è andata.db"
  (cd "$1" && sha256sum impostazioni.json log/*) > "$t/seme"
}
intatto() { (cd "$1" && sha256sum --quiet -c "$t/seme") || err "$2: il log o le impostazioni sono cambiati"; echo "$2: log e impostazioni identici"; }

dice() {   # dice <programma> <versione> <nome della prova>
  local e=0
  timeout 120 "$1" --prova-pacchetto > "$t/dice" 2>&1 || e=$?
  tr -d '\r' < "$t/dice" > "$t/dice1"; cat "$t/dice1"
  [ $e = 0 ] || err "$3: --prova-pacchetto esce con $e"
  grep -q "^YA-CONTEST ${2//./\\.} " "$t/dice1" || err "$3: il programma non dice di essere la $2 ma «$(head -1 "$t/dice1")»"
}

# ogni file del pacchetto nuovo è lì, identico (i file in più della versione vecchia non contano). La sostituzione avviene dopo la
# chiusura del programma: si aspetta
(cd "$t/nuovo" && find . -type f ! -name portable.txt.esempio -exec sha256sum {} +) > "$t/lista"
aspetta_uguale() {   # aspetta_uguale <cartella> <nome>
  for _ in $(seq 1 "${GIRI:-60}"); do
    if cmp -s "$t/nuovo/YA-CONTEST.dll" "$1/YA-CONTEST.dll" && (cd "$1" && sha256sum --status -c "$t/lista" 2>/dev/null); then
      sleep "${PAUSA:-3}"   # chi sostituisce i file potrebbe non aver ancora finito
      (cd "$1" && sha256sum --quiet -c "$t/lista") || err "$2: i file della $nuova sono cambiati subito dopo la sostituzione"
      echo "$2: tutti i file sono della $nuova"; return 0
    fi
    sleep "${PAUSA:-3}"
  done
  (cd "$1" && sha256sum --quiet -c "$t/lista" 2>&1 | head -20) || true
  err "$2: dopo l'aggiornamento non tutti i file sono della $nuova"
}

# GitHub finto con i pacchetti nuovi, firmati con una chiave usa e getta
finto_github() {
  local py; py="$(command -v python3 || command -v python)"
  mkdir "$t/web"; cp "$pack"/*"$nuova"*.* "$t/web/"
  (cd "$t/web" && sha256sum -- * | sed 's/ \*/  /' > ../somme && mv ../somme SHA256SUMS.txt)
  openssl ecparam -name prime256v1 -genkey -noout -out "$t/k.pem" && openssl pkey -in "$t/k.pem" -pubout -out "$t/k.pub"
  openssl dgst -sha256 -sign "$t/k.pem" -out "$t/k.der" "$t/web/SHA256SUMS.txt" && base64 -w0 "$t/k.der" > "$t/web/SHA256SUMS.txt.sig"
  "$py" tools/finta-release.py "$(win "$t/web")" "$nuova" "$(win "$t/indirizzo")" > "$t/web.log" 2>&1 & srv=$!
  for _ in $(seq 1 30); do [ -s "$t/indirizzo" ] && break; sleep 1; done
  [ -s "$t/indirizzo" ] || { cat "$t/web.log"; err "il GitHub finto non parte"; }
}
# il programma non aggiorna la copia da cui gira: ne serve un'altra, della stessa versione vecchia
si_aggiorna() {   # si_aggiorna <cartella, o file AppImage, da aggiornare> <nome>
  local e=0
  [ -n "$srv" ] || finto_github
  [ -d "$t/strumento" ] || estrai "$t/prima/${cart_nome/$nuova/$v}.$arc" "$t/strumento"
  YA_UPDATE_API="$(tr -d '\r' < "$t/indirizzo")" YA_UPDATE_KEY="$(win "$t/k.pub")" timeout 1200 "$t/strumento/$exe" --prova-aggiornamento "$(win "$1")" > "$t/agg" 2>&1 || e=$?
  cat "$t/agg"
  [ $e = 0 ] || { tail -5 "$t/web.log"; err "$2: --prova-aggiornamento esce con $e: $(tail -3 "$t/agg" | tr '\r\n' '  ')"; }
}

setup() {   # setup <file> [opzioni]: in silenzio, con le stesse opzioni che usa il programma (Updater.WindowsSetupScript)
  local e=0 f="$1"; shift
  MSYS_NO_PATHCONV=1 MSYS2_ARG_CONV_EXCL='*' timeout 600 "$f" /VERYSILENT /SUPPRESSMSGBOXES /NORESTART /CLOSEAPPLICATIONS /RIAVVIA=0 "/LOG=$(cygpath -w "$t/setup.log")" "$@" || e=$?
  [ $e = 0 ] || { tail -40 "$t/setup.log" 2>/dev/null || true; err "${f##*/} esce con $e"; }
}

# ---- programma installato (setup su Windows, .deb su Linux)
if [ "$so" = windows ]; then
  prog="$t/Programmi di Nicolò/YA-CONTEST"; nome="setup"
  setup "$t/prima/YA-CONTEST-$v-win-x64-setup.exe" /ALLUSERS "/DIR=$(cygpath -w "$prog")"
  dice "$prog/$exe" "$v" "$nome, prima"
  semina "$profilo"
  # senza /DIR: il setup deve ritrovare da solo la cartella di prima
  if $da_sola; then si_aggiorna "$prog" "$nome"; else setup "$pack/YA-CONTEST-$nuova-win-x64-setup.exe"; fi
else
  prog="${YA_OPT:-/opt/ya-contest}"; nome=".deb"
  sudo apt-get install -y "$t/prima/ya-contest_${v}_amd64.deb" > "$t/apt" 2>&1 || { tail -20 "$t/apt"; err "il .deb della $v non si installa"; }
  dice "$prog/$exe" "$v" "$nome, prima"
  semina "$profilo"
  # il .deb si aggiorna sempre col gestore dei pacchetti: il programma chiederebbe la password in una finestra
  sudo apt-get install -y "$pack/ya-contest_${nuova}_amd64.deb" > "$t/apt" 2>&1 || { tail -20 "$t/apt"; err "il .deb della $nuova non si installa sopra la $v"; }
  [ ! -e /etc/apt/apt.conf.d/52ya-contest-unattended ] || err "$nome: c'è ancora la regola degli aggiornamenti automatici del sistema"
fi
aspetta_uguale "$prog" "$nome"
dice "$prog/$exe" "$nuova" "$nome"
intatto "$profilo" "$nome"

# ---- cartella senza installazione, col profilo dentro
prog="$t/Nicolò/YA-CONTEST"; nome="cartella"; mkdir -p "$t/Nicolò"
estrai "$t/prima/${cart_nome/$nuova/$v}.$arc" "$prog"
touch "$prog/portable.txt"; semina "$prog/profilo"
dice "$prog/$exe" "$v" "$nome, prima"
if $da_sola; then si_aggiorna "$prog" "$nome"; else cp -Rf "$t/nuovo/." "$prog/"; fi
aspetta_uguale "$prog" "$nome"
dice "$prog/$exe" "$nuova" "$nome"
[ -e "$prog/portable.txt" ] || err "$nome: portable.txt è sparito"
intatto "$prog/profilo" "$nome"

# ---- AppImage: la si sostituisce intera, c'è da provare solo se lo fa il programma
if [ "$so" = linux ] && $da_sola; then
  prog="$t/Nicolò/YA-CONTEST-$v-x86_64.AppImage"; nome="AppImage"
  cp "$t/prima/YA-CONTEST-$v-x86_64.AppImage" "$prog"; chmod +x "$prog"
  export APPIMAGE_EXTRACT_AND_RUN=1
  dice "$prog" "$v" "$nome, prima"
  semina "$profilo"
  si_aggiorna "$prog" "$nome"
  for _ in $(seq 1 "${GIRI:-60}"); do if cmp -s "$pack/YA-CONTEST-$nuova-x86_64.AppImage" "$prog"; then break; fi; sleep "${PAUSA:-3}"; done
  sleep "${PAUSA:-3}"
  cmp -s "$pack/YA-CONTEST-$nuova-x86_64.AppImage" "$prog" || err "$nome: il file non è quello della $nuova"
  dice "$prog" "$nuova" "$nome"
  intatto "$profilo" "$nome"
fi
echo "ESITO: il passaggio da $v a $nuova su $so è riuscito"
