#!/usr/bin/env bash
# Prove di tools/firma con chiavi usa e getta in una cartella temporanea. Gira su Linux e, con Git Bash, su Windows; servono dotnet e openssl.
# Uso: tools/prove-pubblicazione/prova-firma.sh        GPL-3.0-or-later.
set -uo pipefail
qui="$(cd "$(dirname "$0")/../.." && pwd)"; cd "$qui" || exit 1
T="$(mktemp -d)"; trap 'rm -rf "$T"' EXIT
command -v cygpath > /dev/null && T="$(cygpath -m "$T")"
male=0
esito() { if [ "$1" = 0 ]; then echo "  sì  $2"; else male=$((male + 1)); echo "  NO  $2"; sed 's/^/        /' "$T/u" | tail; fi; }
bene() { local n="$1"; shift; "$@" > "$T/u" 2>&1; esito $? "$n"; }
sbaglia() { local n="$1" p="$2" e=0; shift 2; "$@" > "$T/u" 2>&1 || e=$?; { [ $e != 0 ] && grep -qF -- "$p" "$T/u"; }; esito $? "$n"; }
dotnet build "$qui/tools/firma" -c Release -o "$T/bin" -v q --nologo > "$T/u" 2>&1 || { cat "$T/u"; exit 1; }
f() { dotnet "$T/bin/firma.dll" "$@"; }
PW='una password di prova lunga'
mkdir -p "$T/chiave" "$T/repo/dentro" "$T/worktree"; git init -q "$T/repo"; echo "gitdir: altrove" > "$T/worktree/.git"
crea() { printf '%s\n%s\n' "$1" "$2" | f crea --chiave "$3" --pubblica "$T/p.pub"; }
sbaglia "password corta" "troppo corta" crea breve breve "$T/chiave/k.pem"
sbaglia "password diverse" "sono diverse" crea "$PW" "$PW " "$T/chiave/k.pem"
sbaglia "dentro un repository" "dentro il repository" crea "$PW" "$PW" "$T/repo/dentro/nuova/k.pem"
sbaglia "dentro un worktree" "dentro il repository" crea "$PW" "$PW" "$T/worktree/k.pem"
bene "gli errori non lasciano file" [ ! -e "$T/p.pub" ] && [ -z "$(ls "$T/chiave")" ]
if ln -s "$T/repo/dentro" "$T/scorciatoia" 2>/dev/null && [ -L "$T/scorciatoia" ]; then sbaglia "dentro un repository, da una scorciatoia" "dentro il repository" crea "$PW" "$PW" "$T/scorciatoia/k.pem"; fi
bene "crea" crea "$PW" "$PW" "$T/chiave/k.pem"
bene "la privata è cifrata" grep -q 'BEGIN ENCRYPTED PRIVATE KEY' "$T/chiave/k.pem"
bene "la pubblica è P-256" bash -c "openssl pkey -pubin -in '$T/p.pub' -noout -text | grep -q prime256v1"
bene "la privata la apre anche openssl, con la password" openssl pkey -in "$T/chiave/k.pem" -passin "pass:$PW" -noout
sbaglia "non sostituisce la privata" "non la sostituisco" crea "$PW" "$PW" "$T/chiave/k.pem"
sbaglia "non sostituisce la pubblica" "una chiave nuova" crea "$PW" "$PW" "$T/chiave/k2.pem"
riserva() { printf '%s\n%s\n' "$PW" "$PW" | f crea-riserva "${@:2}" --pubblica "$1"; }
sbaglia "riserva senza dire dove" "di' dove mettere" riserva "$T/p.pub"
sbaglia "riserva prima di quella d'uso" "prima si crea la chiave d'uso" riserva "$T/niente.pub" --chiave "$T/chiave/r0.pem"
bene "riserva" riserva "$T/p.pub" --chiave "$T/chiave/r.pem"
bene "le due chiavi pubbliche sono diverse" bash -c "[ -s '$T/p-riserva.pub' ] && ! cmp -s '$T/p.pub' '$T/p-riserva.pub'"
sbaglia "non sostituisce la riserva" "una chiave nuova" riserva "$T/p.pub" --chiave "$T/chiave/r2.pem"

S="$T/SHA256SUMS.txt"
for n in YA-CONTEST-1.0.0-win-x64-setup.exe ya-contest_1.0.0_amd64.deb ya-contest-1.0.0.x86_64.rpm ya-contest-1.0.0-1-x86_64.pkg.tar.zst YA-CONTEST-1.0.0-x86_64.AppImage; do printf '%064d  %s\n' 7 "$n"; done > "$S"
firma() { printf '%s\n' "${2:-$PW}" | f firma "$1" --chiave "${3:-$T/chiave/k.pem}" --pubblica "$T/p.pub"; }
bene "firma" firma "$S"
bene "la firma la riconosce openssl" bash "$qui/tools/verifica-firma.sh" "$S" "$S.sig" "$T/p.pub"
bene "il .sig è base64 di una firma DER" bash -c "base64 -d '$S.sig' | openssl asn1parse -inform DER | grep -c INTEGER | grep -qx 2"
rm -f "$S.sig"; bene "firma con la riserva" firma "$S" "$PW" "$T/chiave/r.pem"; cp "$T/u" "$T/u1"; bene "lo dice" grep -q 'chiave di riserva' "$T/u1"
bene "anche quella la riconosce openssl" bash "$qui/tools/verifica-firma.sh" "$S" "$S.sig" "$T/p.pub"
controlla() { printf '%s\n' "$2" | f controlla --chiave "$1" --pubblica "$T/p.pub"; }
bene "controlla la chiave di riserva" controlla "$T/chiave/r.pem" "$PW"; cp "$T/u" "$T/u1"; bene "dice quale" grep -q 'la chiave di riserva' "$T/u1"
sbaglia "controlla con la password sbagliata" "password sbagliata" controlla "$T/chiave/r.pem" "un'altra password"
rm -f "$S.sig"; sbaglia "password sbagliata" "password sbagliata" firma "$S" "un'altra password"; bene "nessun .sig" [ ! -e "$S.sig" ]
openssl ecparam -name prime256v1 -genkey -noout | openssl pkcs8 -topk8 -passout "pass:$PW" -out "$T/altra.pem" 2>/dev/null
sbaglia "controlla una chiave che non è la nostra" "nessuna delle due" controlla "$T/altra.pem" "$PW"
sbaglia "una chiave che non è la nostra" "chiave privata non" firma "$S" "$PW" "$T/altra.pem"; bene "nessun .sig" [ ! -e "$S.sig" ]
echo '<html>' > "$T/pagina"; sbaglia "un file che non è un elenco di impronte" "un elenco di impronte" firma "$T/pagina"
sed '2s/1.0.0/1.0.1/' "$S" > "$T/due"; sbaglia "due versioni insieme" "di una sola versione" firma "$T/due"
R="$T/SHA256SUMS-regole-7.txt"; printf '%064d  YA-CONTEST-regole-7.zip\n' 7 > "$R"
bene "firma delle regole dei contest" firma "$R"; cp "$T/u" "$T/u1"; bene "dice che non è il programma" grep -q 'REGOLE DEI CONTEST, pacchetto 7' "$T/u1"
bene "la firma la riconosce openssl" bash "$qui/tools/verifica-firma.sh" "$R" "$R.sig" "$T/p.pub"
cat "$R" "$S" > "$T/misto"; sbaglia "regole e programma insieme" "di una sola versione" firma "$T/misto"
sbaglia "chiave privata che non c'è" "se sta altrove" firma "$S" "$PW" "$T/niente.pem"
[ $male = 0 ] && echo "  tools/firma: tutto riuscito" || exit 1
