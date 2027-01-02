#!/usr/bin/env bash
# Passi della pubblicazione su GitHub (.github/workflows, docs/PUBBLICARE.md). Nessuno di questi pubblica: esce solo quello che
# l'utente pubblica a mano dal sito.
#   tools/rilascio.sh decidi            all'inizio: serve una bozza? la versione è già uscita? (scrive in GITHUB_OUTPUT)
#   tools/rilascio.sh prima <versione>  l'ultima versione pubblicata prima di questa (mai una bozza, mai una prerelease)
#   tools/rilascio.sh bozza <versione> <cartella> <note.md>    crea o aggiorna la release in bozza, con tutti i file
#   tools/rilascio.sh apt <tag>         dopo la pubblicazione: controlla la firma e aggiorna l'archivio apt (release «apt»)
# Servono gh (GH_TOKEN, GH_REPO) e jq. GPL-3.0-or-later.
set -euo pipefail
cd "$(dirname "$0")/.."
err() { echo "::error::$*" >&2; exit 1; }
avviso() { echo "::warning::$*"; }

# release col tag $1 in JSON; vuoto se non c'è. Vede solo quelle pubblicate; gli errori di rete non valgono come «non c'è»
pubblicata() {
  local o e n
  e="$(mktemp)"
  for n in 1 2 3; do
    if o="$(gh api "repos/{owner}/{repo}/releases/tags/$1" 2>"$e")"; then rm -f "$e"; printf '%s' "$o"; return 0; fi
    if grep -q 'HTTP 404' "$e"; then rm -f "$e"; return 0; fi
    sleep $((n * ${ATTESA:-10}))
  done
  cat "$e" >&2; rm -f "$e"
  return 1
}

# tag delle versioni stabili pubblicate, uno per riga, dalla più vecchia
stabili() {
  gh api --paginate "repos/{owner}/{repo}/releases?per_page=100" --jq '.[] | select((.draft or .prerelease) | not) | .tag_name' |
    { grep -E '^v[0-9]+\.[0-9]+\.[0-9]+$' || true; } | sort -Vu
}

decidi() {
  local v tag bozza=false urgente=false salta=false gia
  v="$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' Directory.Build.props | head -1 | tr -d '\r')"
  [[ "$v" =~ ^[0-9]+\.[0-9]+\.[0-9]+$ ]] || err "versione non valida in Directory.Build.props: «$v»"
  tag="v$v"
  case "${GITHUB_EVENT_NAME:-}" in
    push)
      if [[ "${GITHUB_REF:-}" == refs/tags/* ]]; then
        bozza=true
        [ "${GITHUB_REF#refs/tags/}" = "$tag" ] || err "il tag è ${GITHUB_REF#refs/tags/} ma Directory.Build.props dice $v"
      elif [[ "${MESSAGGIO:-}" == *'[rilascio]'* ]]; then bozza=true; fi ;;
    workflow_dispatch)
      [ "${URGENTE:-}" = true ] && urgente=true
      if [ "${RILASCIO:-}" = true ] || $urgente; then bozza=true; fi ;;
  esac
  if $bozza; then
    gia="$(pubblicata "$tag")" || err "GitHub non risponde: non so se $tag è già pubblicata"
    if [ -n "$gia" ]; then
      # quando l'utente pubblica la bozza GitHub crea il tag, e il tag fa ripartire questa compilazione: non c'è niente da fare
      if [[ "${GITHUB_REF:-}" == refs/tags/* ]]; then salta=true; bozza=false; echo "::notice::$tag è già pubblicata: niente da compilare"
      else err "$tag è già pubblicata e non si tocca: alza <Version> in Directory.Build.props"; fi
    fi
  fi
  echo "versione $v, bozza $bozza, urgente $urgente, salta $salta"
  printf 'v=%s\ntag=%s\nbozza=%s\nurgente=%s\nsalta=%s\n' "$v" "$tag" "$bozza" "$urgente" "$salta" >> "${GITHUB_OUTPUT:-/dev/null}"
}

prima() {
  local tutte
  tutte="$(stabili)"
  # la versione nuova in mezzo all'elenco: quella che le sta davanti
  printf '%s\n' "$tutte" "v$1" | grep . | sort -Vu | awk -v q="v$1" '$0 == q { print p; exit } { p = $0 }'
}

bozza() {
  local v="$1" cart="$2" note="$3" tag="v$1" gia elenco id n f h corpo url su
  [ -s "$cart/SHA256SUMS.txt" ] || err "manca $cart/SHA256SUMS.txt"
  (cd "$cart" && sha256sum --quiet -c SHA256SUMS.txt) || err "SHA256SUMS.txt non corrisponde ai file"
  gia="$(pubblicata "$tag")" || err "GitHub non risponde: non so se $tag è già pubblicata"
  [ -z "$gia" ] || err "$tag è già pubblicata: non la tocco. Per cambiarla serve una versione nuova"
  elenco="$(gh api --paginate "repos/{owner}/{repo}/releases?per_page=100" --jq ".[] | select(.tag_name == \"$tag\") | \"\(.draft) \(.id)\"")"
  ! grep -q '^false' <<< "$elenco" || err "$tag è già pubblicata: non la tocco"
  n="$(grep -c . <<< "$elenco" || true)"
  [ "$n" -le 1 ] || err "ci sono $n bozze di $tag: cancella quelle di troppo dal sito (Releases) e rilancia questo lavoro"
  id="${elenco#* }"
  corpo="$(mktemp)"
  # senza «draft» quando la bozza c'è già: se intanto l'utente l'ha pubblicata non deve tornare bozza
  jq -n --rawfile b "$note" --arg t "$tag" --arg c "${GITHUB_SHA:?}" --argjson nuova "$([ "$n" = 0 ] && echo true || echo false)" \
    '{tag_name: $t, target_commitish: $c, name: ("YA-CONTEST " + $t), body: $b} + (if $nuova then {draft: true, prerelease: false} else {} end)' > "$corpo"
  if [ "$n" = 0 ]; then
    id="$(gh api -X POST "repos/{owner}/{repo}/releases" --input "$corpo" --jq .id)"
    echo "bozza $tag creata"
  else
    echo "la bozza $tag c'è già: la aggiorno"
    # prima la firma e le impronte: se ci si ferma a metà, la bozza resta senza e si vede che non è completa.
    # Una firma vecchia non vale più, i file sono altri
    gh api --paginate "repos/{owner}/{repo}/releases/$id/assets?per_page=100" --jq '.[] | "\(.name) \(.id)"' | LC_ALL=C sort |
      awk '{ print ($1 ~ /^SHA256SUMS/ ? 0 : 1), $0 }' | LC_ALL=C sort -s -n -k1,1 | while read -r _ f n; do
        if [[ "$f" == SHA256SUMS* ]] || [ ! -e "$cart/$f" ]; then gh api -X DELETE "repos/{owner}/{repo}/releases/assets/$n" < /dev/null; echo "tolto $f"; fi
      done
    gh api -X PATCH "repos/{owner}/{repo}/releases/$id" --input "$corpo" --jq .id >/dev/null
  fi
  rm -f "$corpo"
  # SHA256SUMS.txt per ultimo: è il file che l'utente firma
  for f in "$cart"/*; do [ "${f##*/}" = SHA256SUMS.txt ] || carica "$tag" "$f"; done
  carica "$tag" "$cart/SHA256SUMS.txt"

  # quello che c'è su GitHub è quello che si è compilato: stessi nomi, stesse misure e, dove GitHub lo dichiara, stesso SHA-256
  su="$(gh api --paginate "repos/{owner}/{repo}/releases/$id/assets?per_page=100" --jq '.[] | "\(.name) \(.size) \(.digest // "-")"')"
  for f in "$cart"/*; do
    read -r _ n h <<< "$(grep -F "${f##*/} " <<< "$su" | head -1)" || true
    [ "${n:-}" = "$(stat -c %s "$f")" ] || err "nella bozza ${f##*/} manca o è di un'altra misura: rilancia questo lavoro"
    [ "$h" = - ] || [ "${h#sha256:}" = "$(sha256sum < "$f" | cut -d' ' -f1)" ] || err "nella bozza ${f##*/} è diverso da quello compilato: rilancia questo lavoro"
  done
  [ "$(grep -c . <<< "$su")" = "$(find "$cart" -maxdepth 1 -type f | wc -l)" ] || err "nella bozza ci sono file di troppo: $su"
  # se intanto l'utente l'avesse pubblicata, meglio saperlo
  url="$(gh api "repos/{owner}/{repo}/releases/$id" --jq 'if .draft then .html_url else "" end')"
  [ -n "$url" ] || err "$tag è stata pubblicata mentre si aggiornava: controlla i file nella pagina della release"
  {
    echo "## Bozza $tag pronta: manca il tuo via"
    echo
    echo "Non è ancora pubblica. [Apri la bozza]($url), prova un pacchetto, poi:"
    echo
    echo "- guarda com'è andato il lavoro «prova-mac»: non ferma niente. Se è rosso, o il Mac di GitHub non si è trovato, decidi tu se pubblicare;"
    if grep -q '[^[:space:]]' packaging/chiave-aggiornamenti.pub 2>/dev/null; then
      echo "1. scarica \`SHA256SUMS.txt\` e firmalo con \`tools/firma\`;"
      echo "2. carica \`SHA256SUMS.txt.sig\` nella bozza;"
      echo "3. premi **Publish release**."
      grep -q '[^[:space:]]' packaging/chiave-aggiornamenti-riserva.pub 2>/dev/null ||
        { echo; echo "**Manca la chiave di riserva**: creala prima della 1.0.0 (\`docs/PUBBLICARE.md\`, passo 1). Se perdi quella d'uso, chi ha una versione senza la riserva non riceve più aggiornamenti."; }
    else
      echo "- premi **Publish release** (la chiave per firmare non c'è ancora: vedi \`docs/PUBBLICARE.md\`)."
    fi
  } | tee -a "${GITHUB_STEP_SUMMARY:-/dev/null}"
}

# errori passeggeri di GitHub: si riprova
carica() {
  local n
  for n in 1 2 3; do
    gh release upload "$1" "$2" --clobber && { echo "caricato ${2##*/}"; return 0; }
    sleep $((n * ${ATTESA:-10}))
  done
  err "non si carica ${2##*/}"
}

apt() {
  local tag="$1" v="${1#v}" r t ultima f
  [[ "$tag" =~ ^v[0-9]+\.[0-9]+\.[0-9]+$ ]] || err "«$tag» non è una versione: l'archivio apt non si tocca"
  r="$(pubblicata "$tag")" || err "GitHub non risponde"
  [ -n "$r" ] || err "$tag non è pubblicata"
  if [ "$(jq .prerelease <<< "$r")" = true ]; then avviso "$tag è segnata come «pre-release»: l'archivio apt resta com'è"; return 0; fi
  ultima="$(stabili | tail -1)"
  if [ "$ultima" != "$tag" ]; then avviso "$tag non è la versione più alta ($ultima): l'archivio apt resta com'è"; return 0; fi
  [ "$(gh api "repos/{owner}/{repo}/releases/latest" --jq .tag_name)" = "$tag" ] ||
    avviso "$tag non è segnata come «Latest»: chi apre la pagina del progetto vede un'altra versione. Modifica la release e spunta «Set as the latest release»"

  t="$(mktemp -d)"
  gh release download "$tag" --dir "$t/deb" --pattern '*.deb' --pattern 'SHA256SUMS.txt' --pattern 'SHA256SUMS.txt.sig'
  bash tools/verifica-firma.sh "$t/deb/SHA256SUMS.txt"
  # i tre .deb, e nessun altro, ognuno con la sua riga firmata
  [ "$(cd "$t/deb" && echo *.deb)" = "ya-contest_${v}_amd64.deb ya-contest_${v}_arm64.deb ya-contest_${v}_armhf.deb" ] || err "i .deb di $tag non sono quelli attesi: $(cd "$t/deb" && echo *.deb)"
  for f in "$t"/deb/*.deb; do
    grep -qxF "$(sha256sum < "$f" | cut -d' ' -f1)  ${f##*/}" "$t/deb/SHA256SUMS.txt" || err "${f##*/} non corrisponde a SHA256SUMS.txt"
  done
  echo "i tre .deb corrispondono a SHA256SUMS.txt"

  if [ -z "${APT_GPG_PRIVATE_KEY:-}" ]; then
    avviso "Manca il segreto APT_GPG_PRIVATE_KEY: archivio apt non pubblicato (il .deb è comunque nella release)"; return 0
  fi
  packaging/linux/apt-repo.sh "$t/deb" "$t/apt"
  gh release view apt >/dev/null 2>&1 || gh release create apt --prerelease --title "Archivio apt di YA-CONTEST" \
    --notes "Archivio apt firmato di YA-CONTEST (non è una versione: contiene sempre l'ultimo pacchetto .deb). Istruzioni nel manuale, capitolo «Aggiornamenti del programma»." --target "${GITHUB_SHA:?}"
  # prima i .deb nuovi, poi l'indice, poi via i vecchi: in ogni momento l'indice parla di file che ci sono
  for f in "$t"/apt/*.deb; do carica apt "$f"; done
  for f in "$t"/apt/*; do [[ "$f" == *.deb ]] || carica apt "$f"; done
  for f in $(gh release view apt --json assets --jq '.assets[].name'); do
    [ -e "$t/apt/$f" ] || gh release delete-asset apt "$f" -y
  done
  rm -rf "$t"
  echo "archivio apt aggiornato a $tag"
}

c="${1:-}"; [ $# = 0 ] || shift
case "$c" in
  decidi) decidi ;;
  prima) prima "$1" ;;
  bozza) bozza "$1" "$2" "$3" ;;
  apt) apt "$1" ;;
  *) echo "uso: tools/rilascio.sh decidi | prima <versione> | bozza <versione> <cartella> <note> | apt <tag>" >&2; exit 2 ;;
esac
