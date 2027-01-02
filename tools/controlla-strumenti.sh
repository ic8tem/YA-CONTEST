#!/usr/bin/env bash
# Elenca gli strumenti di altri usati dalla compilazione che hanno una versione più nuova di quella fissata (tools/strumenti.sh e
# le azioni in .github/workflows), e quelli il cui tag oggi porta a qualcosa di diverso da ciò che abbiamo fermato.
# Non cambia niente: la compilazione continua a usare le versioni fissate. Serve la rete; bastano curl e git.
# Uso: tools/controlla-strumenti.sh        GPL-3.0-or-later.
set -uo pipefail
cd "$(dirname "$0")/.." || exit 1
. tools/strumenti.sh
nuovi=0; incerti=0
riga() { printf '| %s | %s | %s |\n' "$1" "$2" "$3"; }
nuovo() { nuovi=$((nuovi + 1)); riga "$@"; }
incerto() { incerti=$((incerti + 1)); riga "$1" "$2" "non controllato: la fonte non risponde"; }
echo "| Strumento | Fissato a | Novità |"; echo "|---|---|---|"

# tag di un progetto GitHub: «commit nome», coi tag annotati portati al commit vero
tag_di() { git ls-remote --tags "https://github.com/$1" 2>/dev/null | sed 's#refs/tags/##' | awk '{ c = $1; n = $2; if (sub(/\^\{\}$/, "", n)) v[n] = c; else if (!(n in v)) v[n] = c } END { for (n in v) print v[n], n }'; }

# ---- azioni: «uses: chi/cosa@commit   # v1.2.3»
while read -r chi sha ver; do
  t="$(tag_di "$chi")"
  [ -n "$t" ] || { incerto "$chi" "$ver"; continue; }
  ora="$(awk -v v="$ver" '$2 == v { print $1 }' <<< "$t")"
  [ "$ora" = "$sha" ] || nuovo "$chi" "$ver" "ATTENZIONE: il tag $ver oggi porta a un altro commit (${ora:-nessuno})"
  u="$(awk '$2 ~ /^v[0-9]+\.[0-9]+\.[0-9]+$/ { print $2 }' <<< "$t" | sort -V | tail -1)"
  [ "$u" = "$ver" ] || nuovo "$chi" "$ver" "$u"
done < <(cat .github/workflows/*.yml | tr -d '\r' | sed -nE 's/.*uses: *([^@ ]+)@([0-9a-f]{40}) +# *(v[0-9.]+).*/\1 \2 \3/p' | sort -u)

# un'azione non fermata a un commit non deve esserci
while read -r u; do [ -z "$u" ] || nuovo "${u%%@*}" "${u#*@}" "ATTENZIONE: non è fermata a un commit"; done < <(
  cat .github/workflows/*.yml | tr -d '\r' | sed -nE 's/^ *(- )?uses: *([^ ]+).*/\2/p' | grep -vE '@[0-9a-f]{40}$|^\./' | sort -u)

# ---- file scaricati: confronto coi tag del progetto
progetto() {   # progetto <nome> <chi/cosa> <versione> <espressione che dal tag ricava la versione>
  local t u
  t="$(tag_di "$2")"
  [ -n "$t" ] || { incerto "$1" "$3"; return; }
  u="$(awk '{ print $2 }' <<< "$t" | sed -nE "$4" | sort -V | tail -1)"
  [ "$u" = "$3" ] || nuovo "$1" "$3" "${u:-nessuna versione trovata}"
}
progetto Hamlib Hamlib/Hamlib "$HAMLIB_VERSION" 's/^([0-9]+\.[0-9]+(\.[0-9]+)?)$/\1/p'
progetto rcodesign indygreg/apple-platform-rs "$RCODESIGN_VERSION" 's#^apple-codesign/([0-9.]+)$#\1#p'
progetto "Inno Setup" jrsoftware/issrc "$INNO_VERSION" 's/^is-([0-9]+)_([0-9]+)_([0-9]+)$/\1.\2.\3/p'
progetto appimagetool AppImage/appimagetool "$APPIMAGETOOL_VERSION" 's/^([0-9]+\.[0-9]+\.[0-9]+)$/\1/p'
progetto "AppImage, avviatore" AppImage/type2-runtime "$APPRUNTIME_VERSION" 's/^(20[0-9]{6})$/\1/p'

# ---- contenitori: l'impronta che ha oggi il tag indicato
impronta() {   # impronta <nome> <tag>
  local r="$1" k
  [[ "$r" == */* ]] || r="library/$r"
  k="$(curl -fsS --retry 2 "https://auth.docker.io/token?service=registry.docker.io&scope=repository:$r:pull" 2>/dev/null | sed -nE 's/.*"token" *: *"([^"]+)".*/\1/p')"
  [ -n "$k" ] || return 0
  curl -fsSI --retry 2 -H "Authorization: Bearer $k" -H "Accept: application/vnd.oci.image.index.v1+json" -H "Accept: application/vnd.docker.distribution.manifest.list.v2+json" \
    "https://registry-1.docker.io/v2/$r/manifests/$2" 2>/dev/null | tr -d '\r' | sed -nE 's/^docker-content-digest: *//Ip'
}
contenitore() {   # contenitore <immagine fissata> [tag da guardare]: senza tag, lo stesso della nostra (aggiornato dal produttore)
  local n="${1%%:*}" tg="${1#*:}" ora
  tg="${tg%@*}"; ora="$(impronta "$n" "${2:-$tg}")"
  [ -n "$ora" ] || { incerto "$n" "$tg"; return; }
  [ "$ora" = "${1#*@}" ] || nuovo "$n" "$tg" "$n:${2:-$tg}@$ora"
}
contenitore "$IMG_UBUNTU"; contenitore "$IMG_ALPINE"; contenitore "$IMG_DEBIAN"
contenitore "$IMG_FEDORA" latest; contenitore "$IMG_LLVM_MINGW" latest; contenitore "$IMG_BINFMT" latest
contenitore "$IMG_ARCH_DEVEL" base-devel; contenitore "$IMG_ARCH" latest

# ---- .NET SDK
for s in "8.0 $DOTNET8" "6.0 $DOTNET6"; do
  u="$(curl -fsS --retry 2 "https://raw.githubusercontent.com/dotnet/core/main/release-notes/${s% *}/releases.json" 2>/dev/null | sed -nE 's/^ *"latest-sdk": *"([^"]+)".*/\1/p' | head -1)"
  if [ -z "$u" ]; then incerto ".NET SDK ${s% *}" "${s#* }"; elif [ "$u" != "${s#* }" ]; then nuovo ".NET SDK ${s% *}" "${s#* }" "$u"; fi
done

echo
echo "$nuovi novità, $incerti non controllati. Non è cambiato niente: per passare a una versione nuova si modifica tools/strumenti.sh (o il workflow) e si fa una compilazione di prova."
