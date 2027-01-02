#!/usr/bin/env bash
# Prove degli script della pubblicazione (rilascio.sh, tools/regole, note-release.py, verifica-firma.sh, mac-nativi.sh, prova-passaggio.sh, tools/firma)
# con pacchetti finti, un GitHub finto su questo computer e chiavi usa e getta: niente di vero viene creato, firmato o pubblicato.
# Lavora in una copia, in una cartella temporanea. Servono Linux, gh, jq, git, python3, openssl, gpg, dpkg-deb; dotnet se c'è.
# Uso: tools/prove-pubblicazione/prova.sh        GPL-3.0-or-later.
set -uo pipefail
qui="$(cd "$(dirname "$0")/../.." && pwd)"
T="$(mktemp -d)"; srv=""
trap '[ -z "$srv" ] || kill "$srv" 2>/dev/null; rm -rf "$T"' EXIT
mkdir -p "$T/r" "$T/gh" "$T/bin" "$T/casa"; export HOME="$T/casa" PATH="$T/bin:$PATH" TMPDIR="$T"
unset XDG_CONFIG_HOME GITHUB_OUTPUT GITHUB_STEP_SUMMARY GITHUB_ENV
(cd "$qui" && tar c --exclude=bin --exclude=obj tools packaging installer README.md LICENSE Directory.Build.props src/YaContest.App/Assets/Icon) | tar x -C "$T/r"
cd "$T/r" || exit 1
fatte=0; male=0
ok() { fatte=$((fatte + 1)); echo "  sì  $1"; }
ko() { fatte=$((fatte + 1)); male=$((male + 1)); echo "  NO  $1"; sed 's/^/        /' "$T/u" | tail -15; }
bene() { local n="$1"; shift; if "$@" > "$T/u" 2>&1; then ok "$n"; else ko "$n (uscita $?)"; fi; }
# sbaglia <nome> <parole attese nell'errore> <comando…>
sbaglia() { local n="$1" p="$2"; shift 2; if "$@" > "$T/u" 2>&1; then ko "$n: doveva fermarsi"; elif grep -qF -- "$p" "$T/u"; then ok "$n"; else ko "$n: errore diverso da «$p»"; fi; }
dice() { if grep -qF -- "$2" "${3:-$T/u}"; then ok "$1"; else ko "$1: manca «$2»"; fi; }
tace() { if grep -qF -- "$2" "${3:-$T/u}"; then ko "$1: c'è «$2»"; else ok "$1"; fi; }

V=1.0.0; sed -i "s:<Version>.*</Version>:<Version>$V</Version>:" Directory.Build.props
git init -q . && git config user.email prova@example.com && git config user.name prova
# tutti i pacchetti della tabella, finti
pacchetti() { mkdir -p "$2"; for f in $(grep -o '@[^@ ]*@' packaging/note-release.md | tr -d @ | sed "s/VER/$1/") YA-CONTEST-"$1"-osx-arm64.zip YA-CONTEST-"$1"-osx-x64.zip; do [ "$f" = SHA256SUMS.txt ] || echo "$f ${3:-}" > "$2/$f"; done; somme "$2"; }
somme() { (cd "$1" && rm -f SHA256SUMS.txt && sha256sum -- * > "$T/somme" && mv "$T/somme" SHA256SUMS.txt); }
chiave() { openssl ecparam -name prime256v1 -genkey -noout -out "$1.pem" && openssl pkey -in "$1.pem" -pubout -out "$1.pub"; }
firma() { openssl dgst -sha256 -sign "$1" "$2" | base64 -w0 > "$2.sig"; }
chiave "$T/k"; chiave "$T/altra"

echo "== verifica-firma.sh"
pacchetti $V "$T/p"; S="$T/p/SHA256SUMS.txt"; cp "$S" "$T/S"
bene "senza chiave pubblica non si controlla" bash tools/verifica-firma.sh "$T/S"
printf '\n  \n' > "$T/vuota"; bene "chiave vuota: come se non ci fosse" bash tools/verifica-firma.sh "$T/S" "$T/S.sig" "$T/vuota"
sbaglia "firma che manca" "manca S.sig" bash tools/verifica-firma.sh "$T/S" "$T/S.sig" "$T/k.pub"
firma "$T/k.pem" "$T/S"; bene "firma buona" bash tools/verifica-firma.sh "$T/S" "$T/S.sig" "$T/k.pub"
sed 's/$/\r/' "$T/k.pub" > "$T/crlf"; bene "chiave pubblica con fine riga di Windows" bash tools/verifica-firma.sh "$T/S" "$T/S.sig" "$T/crlf"
sbaglia "chiave di un altro" "non è della chiave pubblica" bash tools/verifica-firma.sh "$T/S" "$T/S.sig" "$T/altra.pub"
echo rovinata > "$T/rotta"; sbaglia "chiave pubblica rovinata" "non è una chiave pubblica" bash tools/verifica-firma.sh "$T/S" "$T/S.sig" "$T/rotta"
cp "$T/k.pub" "$T/due.pub"; cp "$T/altra.pub" "$T/due-riserva.pub"
bene "due chiavi: firmata con quella d'uso" bash tools/verifica-firma.sh "$T/S" "$T/S.sig" "$T/due.pub"
cp "$T/altra.pub" "$T/due.pub"; cp "$T/k.pub" "$T/due-riserva.pub"
bene "due chiavi: firmata con quella di riserva" bash tools/verifica-firma.sh "$T/S" "$T/S.sig" "$T/due.pub"; dice "dice quale" "due-riserva.pub"
printf '\n' > "$T/due-riserva.pub"; sbaglia "riserva vuota: come se non ci fosse" "non è della chiave pubblica" bash tools/verifica-firma.sh "$T/S" "$T/S.sig" "$T/due.pub"
cp "$T/k.pub" "$T/due.pub"; echo rovinata > "$T/due-riserva.pub"; sbaglia "riserva rovinata: ci si ferma" "due-riserva.pub non è una chiave pubblica" bash tools/verifica-firma.sh "$T/S" "$T/S.sig" "$T/due.pub"
echo x >> "$T/S"; sbaglia "impronte cambiate dopo la firma" "cambiato dopo la firma" bash tools/verifica-firma.sh "$T/S" "$T/S.sig" "$T/k.pub"
echo '%%%' > "$T/S.sig"; sbaglia ".sig rovinato" "rovinato" bash tools/verifica-firma.sh "$T/S" "$T/S.sig" "$T/k.pub"

echo "== note-release.py"
n() { python3 tools/note-release.py $V "$T/p" "$@" > "$T/note" 2> "$T/u"; }
bene "tutti i pacchetti" n; tace "nessuna nota" "mancano i pacchetti" "$T/note"; tace "nessun segnaposto rimasto" "@" "$T/note"; cp "$T/note" "$T/note-piena"
rm "$T/p/YA-CONTEST-$V-alpine-arm64.tar.gz" "$T/p/ya-contest-$V-1-x86_64.pkg.tar.zst"; somme "$T/p"
bene "senza Alpine ARM64 e Arch x64" n; dice "avviso" "::warning title=Pacchetti mancanti"
dice "la nota dice quali" "mancano i pacchetti per Arch, Manjaro, EndeavourOS (x86_64); Alpine / musl ARM64." "$T/note"
tace "via la riga di Alpine ARM64" "alpine-arm64" "$T/note"; dice "resta Alpine x64" "alpine-x64.tar.gz](" "$T/note"; dice "resta Arch ARM" "aarch64.pkg.tar.zst](" "$T/note"
if [ "$(grep -c '^|' "$T/note")" = "$(($(grep -c '^|' "$T/note-piena") - 2))" ] && grep -q '^| Sistema' <<< "$(grep -A1 '^$' "$T/note")"; then ok "tabella intera, due righe in meno"; else ko "tabella"; fi
bene "urgente" n --traduzioni-mancanti; dice "nota sulle traduzioni" "Versione urgente" "$T/note"
cp "$T/k.pub" packaging/chiave-aggiornamenti.pub; n; dice "con la chiave si parla della firma" "SHA256SUMS.txt.sig" "$T/note"; rm packaging/chiave-aggiornamenti.pub
for f in "ya-contest_${V}_arm64.deb" "YA-CONTEST-$V-win7-x86-setup.exe" "YA-CONTEST-$V-osx-x64.zip" "ya-contest-$V.x86_64.rpm" "YA-CONTEST-$V-x86_64.AppImage"; do
  mv "$T/p/$f" "$T/via"; sbaglia "manca $f: errore" "manca il pacchetto $f" python3 tools/note-release.py $V "$T/p"; mv "$T/via" "$T/p/$f"
done
echo > "$T/p/in-più.zip"; sbaglia "un file che non è in tabella" "non è nella tabella" python3 tools/note-release.py $V "$T/p"; rm "$T/p/in-più.zip"

echo "== GitHub finto"
openssl req -x509 -newkey rsa:2048 -nodes -keyout "$T/gh/chiave.pem" -out "$T/gh/cert.pem" -days 2 -subj /CN=localhost -addext subjectAltName=DNS:localhost 2>/dev/null
porta=$((20000 + RANDOM % 20000))
python3 tools/prove-pubblicazione/finto-github.py "$T/gh" $porta > "$T/gh/log" 2>&1 & srv=$!
sleep 2
export SSL_CERT_FILE="$T/gh/cert.pem" GH_HOST="localhost:$porta" GH_REPO="localhost:$porta/ic8tem/YA-CONTEST" GH_CONFIG_DIR="$T/gh/conf" GH_PROMPT_DISABLED=1
export GITHUB_SHA=0123456789012345678901234567890123456789 ATTESA=0
unset GH_TOKEN GITHUB_TOKEN
legge() { GH_ENTERPRISE_TOKEN=legge "$@"; }; scrive() { GH_ENTERPRISE_TOKEN=scrive "$@"; }
pubblica() { curl -fsS --cacert "$T/gh/cert.pem" -X POST "https://localhost:$porta/prova/pubblica?$1" > /dev/null; }
stato() { scrive gh api --paginate "repos/{owner}/{repo}/releases" --jq ".[] | select(.tag_name == \"$1\") | \"\(.draft) \(.assets | length)\""; }
files() { scrive gh api "repos/{owner}/{repo}/releases" --jq ".[] | select(.tag_name == \"$1\") | .assets[].name" | sort; }
scrittura() { : > "$T/gh/registro"; }
metti() {   # metti <tag> [opzioni] [file…]
  local o=() f=() x; for x in "${@:2}"; do if [[ "$x" == -* ]]; then o+=("$x"); else f+=("$x"); fi; done
  scrive gh api -X POST "repos/{owner}/{repo}/releases" -f tag_name="$1" -F draft="$([[ "${o[*]:-}" == *draft* ]] && echo true || echo false)" -F prerelease="$([[ "${o[*]:-}" == *pre* ]] && echo true || echo false)" > "$T/u" 2>&1 || ko "preparazione di $1"
  [ ${#f[@]} = 0 ] || scrive gh release upload "$1" "${f[@]}" > "$T/u" 2>&1 || ko "file di $1"
}

echo "== rilascio.sh decidi"
d() { : > "$T/out"; env "$@" GITHUB_OUTPUT="$T/out" GH_ENTERPRISE_TOKEN=legge bash tools/rilascio.sh decidi; }
bene "commit normale" d GITHUB_EVENT_NAME=push GITHUB_REF=refs/heads/claude/x MESSAGGIO="lavoro"; dice "niente bozza" bozza=false "$T/out"
bene "commit [rilascio]" d GITHUB_EVENT_NAME=push GITHUB_REF=refs/heads/claude/x MESSAGGIO='Versione 1 $(touch /tmp/no) [rilascio]'; dice "bozza" bozza=true "$T/out"
bene "richiesta di unione con [rilascio]" d GITHUB_EVENT_NAME=pull_request MESSAGGIO='[rilascio]'; dice "niente bozza" bozza=false "$T/out"
bene "tag giusto" d GITHUB_EVENT_NAME=push GITHUB_REF=refs/tags/v$V; dice "bozza" bozza=true "$T/out"
sbaglia "tag di un'altra versione" "Directory.Build.props dice" d GITHUB_EVENT_NAME=push GITHUB_REF=refs/tags/v9.9.9
bene "a mano senza caselle" d GITHUB_EVENT_NAME=workflow_dispatch RILASCIO=false URGENTE=false; dice "niente bozza" bozza=false "$T/out"
bene "a mano, bozza" d GITHUB_EVENT_NAME=workflow_dispatch RILASCIO=true URGENTE=false; dice "bozza" bozza=true "$T/out"; dice "non urgente" urgente=false "$T/out"
bene "a mano, urgente" d GITHUB_EVENT_NAME=workflow_dispatch RILASCIO=false URGENTE=true; dice "bozza" bozza=true "$T/out"; dice "urgente" urgente=true "$T/out"
echo 'GET .*/releases/tags' > "$T/gh/guasto"; bene "un errore passeggero di GitHub non ferma" d GITHUB_EVENT_NAME=push GITHUB_REF=refs/tags/v$V
sbaglia "GitHub che non risponde non vale «non c'è»" "non so se" env GH_HOST=localhost:1 GH_REPO=localhost:1/a/b GITHUB_EVENT_NAME=workflow_dispatch RILASCIO=true GH_ENTERPRISE_TOKEN=legge bash tools/rilascio.sh decidi

echo "== rilascio.sh bozza e prima"
metti v0.9.5; metti v0.9.10; metti v0.9.11-prova --prerelease; metti apt --prerelease; metti v0.9.12 --draft
p() { [ "$(scrive bash tools/rilascio.sh prima "$1")" = "$2" ]; }
bene "prima della 1.0.0: la 0.9.10, non la bozza né la prerelease" p 1.0.0 v0.9.10; bene "prima della 0.9.10: la 0.9.5" p 0.9.10 v0.9.5; bene "prima della 0.9.5: nessuna" p 0.9.5 ""
b() { scrive env GITHUB_STEP_SUMMARY="$T/riepilogo" bash tools/rilascio.sh bozza $V "$T/p" "$T/note"; }
n; N=$(ls "$T/p" | wc -l)
bene "bozza nuova" b; bene "è in bozza, con tutti i file" [ "$(stato v$V)" = "true $N" ]; dice "il riepilogo dice cosa fare" "Publish release" "$T/riepilogo"
bene "chi può solo leggere non la vede" [ -z "$(legge gh api "repos/{owner}/{repo}/releases" --jq '.[] | select(.draft)')" ]
sbaglia "chi può solo leggere non scrive" "403" env GH_ENTERPRISE_TOKEN=legge bash tools/rilascio.sh bozza $V "$T/p" "$T/note"
# rilancio: file cambiati, uno in meno, e una firma vecchia che non vale più
scrive gh release delete-asset v$V SHA256SUMS.txt -y > /dev/null 2>&1; scrive gh release upload v$V "$T/p/SHA256SUMS.txt" > /dev/null 2>&1; echo vecchia > "$T/SHA256SUMS.txt.sig"; scrive gh release upload v$V "$T/SHA256SUMS.txt.sig" > /dev/null 2>&1
rm "$T/p/YA-CONTEST-$V-alpine-x64.tar.gz"; echo nuovo >> "$T/p/ya-contest_${V}_amd64.deb"; somme "$T/p"; n
echo 'POST /carica/.*win-x64.zip' > "$T/gh/guasto"; scrittura
bene "rilancio sulla bozza che c'è, con un caricamento che fallisce una volta" b; bene "ancora una bozza sola, coi file nuovi" [ "$(stato v$V)" = "true $((N - 1))" ]
tace "la firma vecchia è sparita" ".sig" <(files v$V); tace "il file che non c'è più è sparito" "alpine" <(files v$V); tace "il rilancio non tocca lo stato di bozza" '"draft"' "$T/gh/registro"
bene "le impronte si caricano per ultime" grep -q 'name=SHA256SUMS.txt' <(grep '^POST /carica' "$T/gh/registro" | tail -1)
echo rotto > "$T/p/LEGGIMI"; sbaglia "file diversi dalle impronte: niente bozza" "" bash -c 'echo x >> "$1/ya-contest_'$V'_amd64.deb"; GH_ENTERPRISE_TOKEN=scrive bash tools/rilascio.sh bozza '$V' "$1" "$2"' _ "$T/p" "$T/note"; rm "$T/p/LEGGIMI"; somme "$T/p"
b > /dev/null 2>&1; pubblica v$V; scrittura
sbaglia "già pubblicata: non la tocca" "già pubblicata" b; bene "nessuna scrittura" [ ! -s "$T/gh/registro" ]
sbaglia "decidi: versione già uscita" "alza <Version>" d GITHUB_EVENT_NAME=push GITHUB_REF=refs/heads/x MESSAGGIO='[rilascio]'
bene "decidi: il tag creato dalla pubblicazione non ricompila" d GITHUB_EVENT_NAME=push GITHUB_REF=refs/tags/v$V; dice "salta" salta=true "$T/out"; dice "niente bozza" bozza=false "$T/out"
metti v1.0.9 --draft; metti v1.0.9 --draft; pacchetti 1.0.9 "$T/p9"; sbaglia "due bozze della stessa versione" "ci sono 2 bozze" env GH_ENTERPRISE_TOKEN=scrive bash tools/rilascio.sh bozza 1.0.9 "$T/p9" "$T/note"

echo "== rilascio.sh apt"
# sempre finto: quello vero apre i .deb, e qui sono finti anche loro
printf '#!/bin/sh\nfor f in *.deb; do echo "Package: ya-contest"; echo "Filename: ./$f"; echo; done\n' > "$T/bin/dpkg-scanpackages"
chmod +x "$T/bin/"* 2>/dev/null
mkdir -m 700 "$T/gpg"; GNUPGHOME="$T/gpg" gpg --batch --quiet --passphrase '' --quick-gen-key prova-apt ed25519 sign 2>/dev/null
GNUPGHOME="$T/gpg" gpg --batch --export prova-apt > packaging/linux/ya-contest-archive-keyring.gpg
GPG="$(GNUPGHOME="$T/gpg" gpg --batch --armor --export-secret-keys prova-apt)"
a() { APT_GPG_PRIVATE_KEY="${3-$GPG}" GH_ENTERPRISE_TOKEN=scrive bash tools/rilascio.sh apt "$1"; }
scrittura
sbaglia "il tag apt non fa girare in tondo" "non è una versione" a apt
sbaglia "una bozza non basta" "non è pubblicata" a v0.9.12
bene "una versione più vecchia dell'ultima" a v0.9.5; dice "non torna indietro" "non è la versione più alta"
cp "$T/k.pub" packaging/chiave-aggiornamenti.pub
sbaglia "con la chiave ma senza firma" "manca SHA256SUMS.txt.sig" a v$V
cp "$T/p/SHA256SUMS.txt" "$T/SHA256SUMS.txt"; firma "$T/altra.pem" "$T/SHA256SUMS.txt"; scrive gh release upload v$V "$T/SHA256SUMS.txt.sig" > /dev/null 2>&1; scrittura
sbaglia "firmata con un'altra chiave" "non è della chiave pubblica" a v$V; bene "archivio non toccato" [ ! -s "$T/gh/registro" ]
firma "$T/k.pem" "$T/SHA256SUMS.txt"; scrive gh release upload v$V "$T/SHA256SUMS.txt.sig" --clobber > /dev/null 2>&1
bene "senza il segreto: avviso" a v$V "" ""; dice "lo dice" "Manca il segreto"
echo vecchio > "$T/ya-contest_0.9.10_amd64.deb"; scrive gh release upload apt "$T/ya-contest_0.9.10_amd64.deb" > /dev/null 2>&1
bene "firma buona: archivio aggiornato" a v$V; files apt > "$T/u"; dice "c'è il .deb nuovo" "ya-contest_${V}_armhf.deb"; dice "c'è l'indice" InRelease; tace "via il .deb vecchio" 0.9.10
cp "$T/p/ya-contest_${V}_arm64.deb" "$T/b"; echo manomesso > "$T/ya-contest_${V}_arm64.deb"; scrive gh release upload v$V "$T/ya-contest_${V}_arm64.deb" --clobber > /dev/null 2>&1; scrittura
sbaglia "un .deb cambiato dopo la firma" "non corrisponde a SHA256SUMS.txt" a v$V; bene "archivio non toccato" [ ! -s "$T/gh/registro" ]
rm packaging/chiave-aggiornamenti.pub

echo "== regole dei contest"
regole() { rm -rf "$T/rg"; mkdir -p "$T/rg"; echo "regole $1 ${2:-}" > "$T/rg/YA-CONTEST-regole-$1.zip"; (cd "$T/rg" && sha256sum -- *.zip > "SHA256SUMS-regole-$1.txt"); echo "Nota del pacchetto $1" > "$T/rnota"; }
rb() { : > "$T/riepilogo"; scrive env GITHUB_STEP_SUMMARY="$T/riepilogo" bash tools/rilascio.sh regole-bozza "$T/rg" "$T/rnota"; }
campo() { scrive gh api "repos/{owner}/{repo}/releases" --jq ".[] | select(.tag_name == \"$1\") | .$2"; }
ultima="$(legge gh release view --json tagName --jq .tagName)"
bene "nessun pacchetto ancora" legge bash tools/rilascio.sh regole-prima "$T/prima.zip"; bene "niente da confrontare" [ ! -e "$T/prima.zip" ]
regole 1; bene "bozza delle regole" rb; dice "senza la chiave dice di non pubblicarla" "Non pubblicarla" "$T/riepilogo"
bene "in bozza, due file, pre-release" [ "$(stato regole-1) $(campo regole-1 prerelease)" = "true 2 true" ]; dice "la nota" "Nota del pacchetto 1" <(campo regole-1 body)
cp "$T/k.pub" packaging/chiave-aggiornamenti.pub
firma "$T/k.pem" "$T/rg/SHA256SUMS-regole-1.txt"; scrive gh release upload regole-1 "$T/rg/SHA256SUMS-regole-1.txt.sig" > /dev/null 2>&1
regole 1 corrette; bene "rilancio sulla stessa bozza" rb; bene "ancora una, senza la firma vecchia" [ "$(stato regole-1)" = "true 2" ]; dice "adesso dice di firmare" "SHA256SUMS-regole-1.txt.sig" "$T/riepilogo"
u() { scrive bash tools/rilascio.sh regole-uscite "$1"; }
sbaglia "una bozza non è uscita" "non è pubblicata" u regole-1
pubblica regole-1; sbaglia "uscita senza firma" "manca SHA256SUMS-regole-1.txt.sig" u regole-1
firma "$T/altra.pem" "$T/rg/SHA256SUMS-regole-1.txt"; scrive gh release upload regole-1 "$T/rg/SHA256SUMS-regole-1.txt.sig" > /dev/null 2>&1; sbaglia "firmata con un'altra chiave" "non è della chiave pubblica" u regole-1
firma "$T/k.pem" "$T/rg/SHA256SUMS-regole-1.txt"; scrive gh release upload regole-1 "$T/rg/SHA256SUMS-regole-1.txt.sig" --clobber > /dev/null 2>&1; bene "firmata: a posto" u regole-1
scrive gh api -X PATCH "repos/{owner}/{repo}/releases/$(campo regole-1 id)" -F prerelease=false > /dev/null 2>&1
bene "se non è «pre-release» la rimette" u regole-1; dice "lo dice" "non era segnata"; bene "è tornata pre-release" [ "$(campo regole-1 prerelease)" = true ]
bene "l'ultima versione del programma è sempre la stessa" [ "$(legge gh release view --json tagName --jq .tagName)" = "$ultima" ]; bene "e non entra fra le versioni" p 9.0.0 "$ultima"
sbaglia "un pacchetto già uscito non si tocca" "alza «number»" rb
bene "il pacchetto di prima" legge bash tools/rilascio.sh regole-prima "$T/prima.zip"; bene "è quello" cmp "$T/prima.zip" "$T/rg/YA-CONTEST-regole-1.zip"
regole 2; echo x >> "$T/rg/YA-CONTEST-regole-2.zip"; sbaglia "impronta sbagliata: niente bozza" "non corrisponde" rb
regole 2; cp "$T/rg/YA-CONTEST-regole-2.zip" "$T/rg/YA-CONTEST-regole-3.zip"; sbaglia "due pacchetti insieme" "pacchetto di regole solo" rb
sbaglia "l'archivio apt non parte con le regole" "non è una versione" a regole-1
for x in apt v$V "regole-1 x" regolamenti; do sbaglia "regole-uscite non tocca «$x»" "non è un pacchetto di regole" u "$x"; done
if command -v dotnet > /dev/null; then bash "$qui/tools/prove-pubblicazione/prova-regole.sh" || male=$((male + 1)); else echo "  --  manca dotnet: tools/prove-pubblicazione/prova-regole.sh non eseguita"; fi

echo "== controllo dei regolamenti"
S="$T/st/regolamenti.json"; mkdir -p "$T/st"; echo '# rapporto è' > "$T/rap"
bene "prima volta: nessuno stato" scrive bash tools/rilascio.sh regolamenti-leggi "$S"; bene "niente file" [ ! -e "$S" ]
echo '{"uno":1}' > "$S"; bene "scrive lo stato" scrive bash tools/rilascio.sh regolamenti-scrivi "$S" "$T/rap"; bene "in bozza, un file" [ "$(stato regolamenti)" = "true 1" ]; dice "il rapporto si legge nella bozza" "rapporto è" <(campo regolamenti body)
echo '{"due":2}' > "$S"; bene "la seconda volta aggiorna la stessa" scrive bash tools/rilascio.sh regolamenti-scrivi "$S" "$T/rap"; bene "sempre una" [ "$(stato regolamenti)" = "true 1" ]
rm "$S"; bene "rilegge" scrive bash tools/rilascio.sh regolamenti-leggi "$S"; dice "è l'ultimo" '"due"' "$S"
bene "chi può solo leggere non la vede" [ -z "$(legge gh api "repos/{owner}/{repo}/releases" --jq '.[] | select(.tag_name == "regolamenti")')" ]

echo "== segnalazione dei regolamenti cambiati"
G="$T/segn"; mkdir -p "$G"; : > "$G/corpo.md"; : > "$G/commento.md"
sg() { scrive bash tools/rilascio.sh regolamenti-segnala "$G"; }
issue() { legge gh api "repos/{owner}/{repo}/issues?state=${2:-open}" --jq "[.[] | select(.user.login == \"github-actions[bot]\")] | $1"; }
bene "niente da riguardare" sg; bene "niente segnalazione" [ "$(issue length all)" = 0 ]
echo '- Contest "uno" è $(touch /tmp/no): <https://a.it/x>' > "$G/corpo.md"; bene "in elenco ma niente di nuovo" sg; bene "non si apre" [ "$(issue length all)" = 0 ]
GH_ENTERPRISE_TOKEN=altro-scrive gh api -X POST "repos/{owner}/{repo}/issues" -f title="Regolamenti dei contest da riguardare" -f body="di un altro" > /dev/null
echo '- uno' > "$G/commento.md"; bene "un cambiamento" sg; bene "se ne apre una, non si usa quella di un altro" [ "$(issue length)" = 1 ]
dice "il testo passa com'è" '$(touch /tmp/no)' <(issue '.[0].body'); bene "chi l'ha scritta non viene toccato" [ "$(legge gh api "repos/{owner}/{repo}/issues" --jq '.[] | select(.user.login == "un-altro") | .body')" = "di un altro" ]
bene "il mese dopo, un altro cambiamento" sg; bene "sempre una, con un commento" [ "$(issue 'length, (.[0].commenti | length)' | tr '\n' ' ')" = "1 1 " ]
: > "$G/commento.md"; echo '- due' > "$G/corpo.md"; bene "niente di nuovo" sg; bene "testo nuovo, nessun commento in più" [ "$(issue '.[0].body, (.[0].commenti | length)' | tr -s '\n' ' ')" = "- due 1 " ]
: > "$G/corpo.md"; bene "tutti riguardati" sg; bene "si chiude" [ "$(issue length)/$(issue length all)" = 0/1 ]
rm "$G/corpo.md"; sbaglia "senza i file si ferma" "mancano" sg
rm packaging/chiave-aggiornamenti.pub

echo "== mac-nativi.sh"
command -v unzip > /dev/null || { printf '#!/usr/bin/env python3\nimport sys,zipfile,fnmatch,os\na=sys.argv[1:];z=zipfile.ZipFile(a[1]);d=a[a.index("-d")+1]\nn=[x for x in z.namelist() if fnmatch.fnmatch(x,a[2])]\nfor x in n: open(os.path.join(d,os.path.basename(x)),"wb").write(z.read(x))\nsys.exit(0 if n else 11)\n' > "$T/bin/unzip"; chmod +x "$T/bin/unzip"; }
mac() {   # mac <versione> [chiave con cui firmare]: una versione pubblicata, col suo tag e le librerie finte
  mkdir -p native/ionotty native/rnnoise "$T/mac"; echo sorgente > native/ionotty/a.c; echo sorgente > native/rnnoise/a.c
  printf 'out/\n' > .gitignore; git add -A . > /dev/null 2>&1; git commit -qm "$1" --allow-empty; git tag -f "v$1" > /dev/null 2>&1; rm -f "$T/mac"/*
  python3 - "$T/mac/YA-CONTEST-$1-osx-arm64.zip" "$1" <<'P'
import sys,zipfile
z=zipfile.ZipFile(sys.argv[1],"w")
for l in ("libyartty","libyadenoise"): z.writestr(f"YA-CONTEST-{sys.argv[2]}-osx-arm64/{l}.dylib", bytes.fromhex("cafebabe0000000201000007"+"00"*16+"0100000c"+"00"*16))
P
  somme "$T/mac"; [ -z "${2:-}" ] || firma "$2" "$T/mac/SHA256SUMS.txt"
  metti "v$1" "$T/mac"/*
}
m() { rm -rf native/*/out; GH_ENTERPRISE_TOKEN=legge bash tools/mac-nativi.sh; }
mac 1.1.0; bene "librerie dall'ultima versione pubblicata, senza chiave" m; bene "al loro posto" [ -s native/rnnoise/out/osx-x64/libyadenoise.dylib ]
metti v1.9.0 --draft; bene "una bozza più nuova non conta" m
cp "$T/k.pub" packaging/chiave-aggiornamenti.pub
bene "la versione di prima non aveva ancora la chiave" m
mac 1.2.0; sbaglia "aveva la chiave ma non è firmata" "manca SHA256SUMS.txt.sig" m
mac 1.3.0 "$T/k.pem"; bene "firmata" m
echo x >> "$T/mac/YA-CONTEST-1.3.0-osx-arm64.zip"; scrive gh release upload v1.3.0 "$T/mac/YA-CONTEST-1.3.0-osx-arm64.zip" --clobber > /dev/null 2>&1; sbaglia "pacchetto cambiato dopo la pubblicazione" "non corrisponde a SHA256SUMS.txt" m
echo altro > native/ionotty/a.c; git add -A .; git commit -qm x; sbaglia "sorgenti cambiati: serve un Mac" "è cambiata dopo" m
rm packaging/chiave-aggiornamenti.pub

echo "== prova-passaggio.sh (programmi finti)"
# il programma finto: dice la sua versione e, se la sa fare, l'aggiornamento (scarica, controlla la firma, si sostituisce dopo la chiusura)
programma() {   # programma <versione> <cartella> [sa|no] [difetto]
  mkdir -p "$2/data"; echo "dati $1" > "$2/data/dati.txt"; echo "libreria $1" > "$2/YA-CONTEST.dll"; echo solo-$1 > "$2/file-$1"
  sed -e "s/@V@/$1/" -e "s/@SA@/${3:-no}/" -e "s/@DIFETTO@/${4:-}/g" > "$2/YA-CONTEST" <<'P'
#!/usr/bin/env bash
v=@V@; io="$(readlink -f "$0")"; d="$(dirname "$io")"
case "$1" in
  --prova-pacchetto) [ "@DIFETTO@" != pacchetto ] || { echo "ESITO: mancano 1 librerie"; exit 1; }; echo "YA-CONTEST $v (linux-x64) .NET finto"; echo "ESITO: pacchetto a posto"; exit 0 ;;
  --prova-aggiornamento) [ @SA@ = sa ] || exit 99
    c="$2"; case "$c/" in "$d"/*) exit 2 ;; esac; [ -e "$c" ] || exit 2
    cd "$(mktemp -d)" && curl -fsS "$YA_UPDATE_API" > r.json && curl -fsSO "$(jq -r '.[0].assets[] | select(.name == "SHA256SUMS.txt") | .browser_download_url' r.json)" &&
      curl -fsS "$(jq -r '.[0].assets[] | select(.name == "SHA256SUMS.txt.sig") | .browser_download_url' r.json)" | base64 -d > s && openssl dgst -sha256 -verify "$YA_UPDATE_KEY" -signature s SHA256SUMS.txt || exit 6
    case "$c" in *.AppImage) q=x86_64.AppImage ;; *) q=linux-x64.tar.gz ;; esac
    u="$(jq -r --arg q "$q" '.[0].assets[] | select(.name | endswith($q)) | .browser_download_url' r.json)"; curl -fsSO "$u"; f="${u##*/}"; grep -qxF "$(sha256sum < "$f" | cut -d' ' -f1)  $f" SHA256SUMS.txt || exit 6
    ( sleep 1; case "$f" in *.AppImage) cp "$f" "$c.n"; chmod +x "$c.n"; mv "$c.n" "$c" ;; *) tar xzf "$f"; cp -Rf YA-CONTEST-*/. "$c/"
        [ "@DIFETTO@" != meta ] || echo "libreria vecchia" > "$c/YA-CONTEST.dll"; [ "@DIFETTO@" != profilo ] || echo >> "$c/profilo/impostazioni.json" ;; esac ) > /dev/null 2>&1 & ;;
esac
P
  cp "$2/YA-CONTEST" "$2/YA-CONTEST-VHF"; chmod +x "$2"/YA-CONTEST*
}
versione() {   # versione <versione> <cartella dei pacchetti> [sa|no] [difetto]: portatile, .deb vero e AppImage
  rm -rf "$2"; mkdir -p "$2"; local c="$T/c/YA-CONTEST-$1-linux-x64"; rm -rf "$T/c"; programma "$@" && mv "$2" "$T/c0" && mkdir -p "$T/c" "$2" && mv "$T/c0" "$c"
  tar czf "$2/YA-CONTEST-$1-linux-x64.tar.gz" -C "$T/c" "YA-CONTEST-$1-linux-x64"
  bash packaging/linux/make-deb.sh linux-x64 "$c" "$1" "$2" > /dev/null; cp "$c/YA-CONTEST" "$2/YA-CONTEST-$1-x86_64.AppImage"; somme "$2"
}
# apt-get finto: apre il .deb in una cartella, senza installare
printf '#!/bin/sh\n[ "$1" != -E ] || shift\nexec "$@"\n' > "$T/bin/sudo"
printf '#!/bin/sh\nfor f; do :; done\n[ -n "$APT_ROTTO" ] && exit 100\nrm -rf "%s/radice"; dpkg-deb -x "$f" "%s/radice"\n' "$T" "$T" > "$T/bin/apt-get"; chmod +x "$T/bin/"*
export YA_OPT="$T/radice/opt/ya-contest" GIRI=4 PAUSA=1
passa() { rm -rf "$HOME/.config" "$T/radice"; GH_ENTERPRISE_TOKEN=legge bash tools/prova-passaggio.sh linux "$1" "$T/n"; }
mkdir -p src/YaContest.App; echo '// niente' > src/YaContest.App/Program.cs; git add -A .; git commit -qm a; git tag v2.0.0
versione 2.0.0 "$T/v"; metti v2.0.0 "$T/v"/*; versione 2.1.0 "$T/n" sa
bene "da una versione che non sa aggiornarsi da sola" passa 2.1.0; dice "esito" "ESITO: il passaggio da 2.0.0 a 2.1.0"; dice "log intatto" ".deb: log e impostazioni identici"
(export APT_ROTTO=1; sbaglia ".deb che non si installa" "non si installa" passa 2.1.0; exit $male) || male=$((male + 1))
mkdir -p "$HOME/.config/YA-CONTEST"; sbaglia "dove c'è un profilo vero non parte" "si fa solo sui computer di GitHub" env GH_ENTERPRISE_TOKEN=legge bash tools/prova-passaggio.sh linux 2.1.0 "$T/n"
versione 2.1.0 "$T/n" sa pacchetto; sbaglia "la versione nuova non parte" "--prova-pacchetto esce con 1" passa 2.1.0
echo 'if (args.Contains("--prova-aggiornamento"))' > src/YaContest.App/Program.cs; git add -A .; git commit -qm b; git tag v2.1.0
versione 2.1.0 "$T/v" sa; metti v2.1.0 "$T/v"/*; versione 2.2.0 "$T/n" sa; metti v2.1.9 --draft
bene "da una versione che si aggiorna da sola" passa 2.2.0; dice "non parte da una bozza" "passaggio da 2.1.0"; dice "AppImage" "AppImage: log e impostazioni identici"
git tag v2.2.0; versione 2.2.0 "$T/v" sa meta; metti v2.2.0 "$T/v"/*; versione 2.3.0 "$T/n" sa; sbaglia "resta un file vecchio" "non tutti i file sono della 2.3.0" passa 2.3.0
git tag v2.3.0; versione 2.3.0 "$T/v" sa profilo; metti v2.3.0 "$T/v"/*; versione 2.4.0 "$T/n" sa; sbaglia "le impostazioni cambiano" "il log o le impostazioni sono cambiati" passa 2.4.0

echo "== pacchetto .deb (postinst)"
bash "$qui/tools/prove-pubblicazione/prova-postinst.sh" || male=$((male + 1))

echo "== tools/firma"
if command -v dotnet > /dev/null; then env -u SSL_CERT_FILE bash "$qui/tools/prove-pubblicazione/prova-firma.sh" || male=$((male + 1)); else echo "  --  manca dotnet: tools/prove-pubblicazione/prova-firma.sh non eseguita"; fi

echo; if [ $male = 0 ]; then echo "ESITO: $fatte prove riuscite"; else echo "ESITO: $male prove non riuscite su $fatte"; exit 1; fi
