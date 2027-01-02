#!/usr/bin/env bash
# Prove di tools/regole (pacchetto delle regole dei contest, controllo dei regolamenti) coi dati di questo progetto e un sito finto su
# 127.0.0.1: nessun sito vero viene letto. Gira su Linux e, con Git Bash, su Windows; servono dotnet e, per il sito finto, node o python3.
# Uso: tools/prove-pubblicazione/prova-regole.sh        GPL-3.0-or-later.
set -uo pipefail
qui="$(cd "$(dirname "$0")/../.." && pwd)"; cd "$qui" || exit 1
T="$(mktemp -d)"; srv=""; trap '[ -z "$srv" ] || kill "$srv" 2>/dev/null; rm -rf "$T"' EXIT
command -v cygpath > /dev/null && T="$(cygpath -m "$T")"
male=0
esito() { if [ "$1" = 0 ]; then echo "  sì  $2"; else male=$((male + 1)); echo "  NO  $2"; sed 's/^/        /' "$T/u" | tail; fi; }
bene() { local n="$1"; shift; "$@" > "$T/u" 2>&1; esito $? "$n"; }
sbaglia() { local n="$1" p="$2" e=0; shift 2; "$@" > "$T/u" 2>&1 || e=$?; { [ $e != 0 ] && grep -qF -- "$p" "$T/u"; }; esito $? "$n"; }
dice() { grep -qF -- "$2" "$3"; esito $? "$1"; }
dotnet build tools/regole -c Release -o "$T/bin" -v q --nologo > "$T/u" 2>&1 || { cat "$T/u"; exit 1; }
r() { dotnet "$T/bin/regole.dll" "$@"; }

bene "le definizioni del progetto sono a posto" r controlla
mkdir -p "$T/p"; cp -r data Directory.Build.props "$T/p/" 2>/dev/null
pr() { r "$@" --progetto "$T/p"; }
n="$(sed -nE 's/.*"number": *([0-9]+).*/\1/p' data/regole.json)"
bene "pacchetto" pr pacchetto "$T/uno"; bene "l'impronta torna" bash -c "cd '$T/uno/file' && sha256sum --quiet -c SHA256SUMS-regole-$n.txt"
bene "due volte, lo stesso file" bash -c "dotnet '$T/bin/regole.dll' pacchetto '$T/uno2' --progetto '$T/p' > /dev/null && cmp '$T/uno/file/YA-CONTEST-regole-$n.zip' '$T/uno2/file/YA-CONTEST-regole-$n.zip'"
c="$T/p/data/contests/CQWWCW.json"; cp "$c" "$T/c"
sed -i "s/\"number\": *$n/\"number\": $((n + 1))/" "$T/p/data/regole.json"; sed -i '0,/"name": *"/s//&Prova /' "$c"
bene "pacchetto dopo una correzione" pr pacchetto "$T/due" "$T/uno/file/YA-CONTEST-regole-$n.zip"; dice "la nota dice quale contest è cambiato" '(`CQWWCW`)' "$T/due/nota.md"
bene "e solo quello" [ "$(grep -c '^- ' "$T/due/nota.md")" = 1 ]
echo '{' > "$c"; sbaglia "una definizione rotta ferma tutto" "CQWWCW" pr pacchetto "$T/tre"; bene "nessun pacchetto" [ ! -e "$T/tre/file" ]
sed 's/{/{ "campoNuovo": 1,/;t' "$T/c" | head -1 > "$T/x"; sed '1d' "$T/c" >> "$T/x"; cp "$T/x" "$c"; sbaglia "un campo che il programma non conosce" "campoNuovo" pr controlla
cp "$T/c" "$c"; rm "$T/p/data/lists/$(grep -rhoE '"list": *"[a-z0-9_]+"' "$T/p/data/contests" | head -1 | sed -E 's/.*"([a-z0-9_]+)"$/\1/').csv"; sbaglia "un elenco che manca" "manca l'elenco" pr controlla

# sito finto
if command -v node > /dev/null; then
  cat > "$T/sito.js" <<'P'
const fs = require("fs"), d = process.argv[2];
require("http").createServer((q, r) => { fs.appendFileSync(d + "/letti", q.url + "\n"); try { const b = fs.readFileSync(d + "/web" + q.url); r.writeHead(200, { "Content-Type": "text/html" }); r.end(b); } catch { r.writeHead(404); r.end(); } })
  .listen(0, "127.0.0.1", function () { fs.writeFileSync(d + "/porta", String(this.address().port)); });
P
  mkdir -p "$T/web"; node "$T/sito.js" "$T" & srv=$!
else
  mkdir -p "$T/web"; python3 - "$T" <<'P' & srv=$!
import http.server, os, sys
d = sys.argv[1]
class H(http.server.BaseHTTPRequestHandler):
    def log_message(self, *a): pass
    def do_GET(self):
        open(d + "/letti", "a").write(self.path + "\n")
        try: b = open(d + "/web" + self.path, "rb").read()
        except OSError: self.send_response(404); self.end_headers(); return
        self.send_response(200); self.send_header("Content-Type", "text/html"); self.end_headers(); self.wfile.write(b)
s = http.server.ThreadingHTTPServer(("127.0.0.1", 0), H)
open(d + "/porta", "w").write(str(s.server_port)); s.serve_forever()
P
fi
for _ in $(seq 50); do [ -s "$T/porta" ] && break; sleep 0.1; done; base="http://127.0.0.1:$(cat "$T/porta")"
rm -rf "$T/p/data"; mkdir -p "$T/p/data/contests" "$T/p/data/lists"; echo '{"number":1,"minProgram":"0.9.12"}' > "$T/p/data/regole.json"
def() { printf '{"id":"%s","name":"Contest %s%s","rulesUrl":"%s"}' "$1" "$1" "${3:-}" "$2" > "$T/p/data/contests/$1.json"; }
def UNO "$base/uno"; def DUE "$base/due"; def NO "$base/privato/x"; def ARI "http://www.ari.it/x"
printf 'User-agent: *\nDisallow: /privato/\n' > "$T/web/robots.txt"; echo '<p>regole uno</p>' > "$T/web/uno"; echo '<p>regole due</p>' > "$T/web/due"
g() { PAUSA=0 SEGNALAZIONE="$T/segn" pr regolamenti "$T/stato.json" "$T/rap.md" "$@"; }
vuoto() { [ -f "$1" ] && [ ! -s "$1" ]; }
bene "primo controllo dei regolamenti" g; dice "è la partenza" "Primo controllo" "$T/rap.md"; dice "robots.txt rispettato" "non vogliono essere letti dai programmi: 1" "$T/rap.md"; dice "www.ari.it escluso" "Siti esclusi: 1" "$T/rap.md"
bene "la partenza non si segnala" vuoto "$T/segn/corpo.md"
if grep -q privato "$T/letti"; then false; fi; esito $? "la pagina vietata non è stata letta"
echo '<p>regole uno, punti doppi</p>' > "$T/web/uno"; bene "secondo" g; dice "dice quale è cambiato" '(`UNO`)' "$T/rap.md"; dice "uno solo" "**1 da riguardare.**" "$T/rap.md"
dice "nella segnalazione nome e indirizzo" "- Contest UNO: <$base/uno>" "$T/segn/commento.md"; if grep -q "punti doppi" "$T/segn/corpo.md" "$T/segn/commento.md"; then false; fi; esito $? "niente testo preso dalla pagina"
bene "terzo, senza cambiamenti" g; dice "resta da riguardare" '(`UNO`)' "$T/rap.md"; bene "niente di nuovo da dire" vuoto "$T/segn/commento.md"; dice "resta nella segnalazione" "Contest UNO" "$T/segn/corpo.md"
bene "riguardato" g UNO; dice "non c'è più" "Nessun regolamento da riguardare" "$T/rap.md"; bene "la segnalazione si chiude" vuoto "$T/segn/corpo.md"
echo '<p>altro</p>' > "$T/web/due"; g > /dev/null 2>&1; def DUE "$base/due" " corretto"; bene "definizione corretta" g; dice "esce da solo" "Nessun regolamento da riguardare" "$T/rap.md"
[ $male = 0 ] && echo "  tools/regole: tutto riuscito" || exit 1
