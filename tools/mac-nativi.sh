#!/usr/bin/env bash
# Librerie native per macOS (RTTY e riduzione del rumore) senza un computer Mac: se native/ionotty e native/rnnoise sono
# identiche a quelle dell'ultima versione pubblicata, si riprendono dal suo pacchetto; altrimenti si esce con 1 e
# vanno compilate su un Mac (native/ionotty/build.sh mac, native/rnnoise/build.sh mac).
# Uso: tools/mac-nativi.sh [pacchetto-osx.zip tag]   senza argomenti: ultima release, scaricata con gh (GH_TOKEN, GH_REPO)
# GPL-3.0-or-later.
set -euo pipefail
cd "$(dirname "$0")/.."
zip="${1:-}"; tag="${2:-}"
no() { echo "mac-nativi: $* — serve un Mac" >&2; exit 1; }

[ -n "$tag" ] || tag="$(gh release view --json tagName --jq .tagName)" || no "nessuna release pubblicata"
git rev-parse -q --verify "refs/tags/$tag" >/dev/null || git fetch -q --depth 1 origin "refs/tags/$tag:refs/tags/$tag" || no "manca il tag $tag"
for d in native/ionotty native/rnnoise; do
  a="$(git rev-parse -q --verify "HEAD:$d")" || no "$d non c'è"
  b="$(git rev-parse -q --verify "refs/tags/$tag:$d")" || no "$d non c'era in $tag"
  [ "$a" = "$b" ] || no "$d è cambiata dopo $tag"
done

tmp="$(mktemp -d)"; trap 'rm -rf "$tmp"' EXIT
if [ -z "$zip" ]; then
  gh release download "$tag" --pattern '*-osx-arm64.zip' --dir "$tmp" || no "$tag non ha il pacchetto osx-arm64"
  zip="$(ls "$tmp"/*-osx-arm64.zip)"
fi
# prima si controllano tutte e due, poi si mettono al loro posto
for l in libyartty libyadenoise; do
  unzip -qjo "$zip" "*/$l.dylib" -d "$tmp" || no "$l.dylib non è nel pacchetto"
  # universale (0xCAFEBABE) con le due architetture: x86_64 (01000007) e arm64 (0100000c)
  h="$(od -An -tx1 -N 48 "$tmp/$l.dylib" | tr -d ' \n')"
  [[ "$h" == cafebabe00000002* && "$h" == *01000007* && "$h" == *0100000c* ]] || no "$l.dylib non è universale"
done
for rid in osx-arm64 osx-x64; do
  mkdir -p "native/ionotty/out/$rid" "native/rnnoise/out/$rid"
  cp "$tmp/libyartty.dylib" "native/ionotty/out/$rid/"
  cp "$tmp/libyadenoise.dylib" "native/rnnoise/out/$rid/"
done
echo "mac-nativi: librerie riprese da $tag (sorgenti identici)"
