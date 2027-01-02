#!/usr/bin/env bash
# Prepara l'archivio apt «piatto» di YA-CONTEST (pubblicato come release GitHub col tag «apt»):
#   Packages, Packages.gz, Release, InRelease, Release.gpg, ya-contest-archive-keyring.gpg e i .deb.
# Uso: packaging/linux/apt-repo.sh <cartella con i .deb> <cartella di uscita>
# Firma con la chiave in APT_GPG_PRIVATE_KEY (segreto di GitHub, armored); senza chiave si ferma.
# GPL-3.0-or-later.
set -euo pipefail
debs="$(cd "$1" && pwd)"; out="$(mkdir -p "$2" && cd "$2" && pwd)"
here="$(cd "$(dirname "$0")" && pwd)"
[ -n "${APT_GPG_PRIVATE_KEY:-}" ] || { echo "manca APT_GPG_PRIVATE_KEY: archivio apt non firmato, non lo pubblico" >&2; exit 2; }
cp "$debs"/*.deb "$out/"
cp "$here/ya-contest-archive-keyring.gpg" "$out/"
cd "$out"
dpkg-scanpackages --multiversion . /dev/null 2>/dev/null > Packages
gzip -9nk Packages
{
  echo "Origin: YA-CONTEST"
  echo "Label: YA-CONTEST"
  echo "Suite: stable"
  echo "Codename: stable"
  echo "Architectures: amd64 arm64 armhf"
  echo "Date: $(LC_ALL=C date -Ru)"
  echo "Description: Archivio apt di YA-CONTEST (https://github.com/ic8tem/YA-CONTEST)"
  for h in MD5Sum:md5sum SHA1:sha1sum SHA256:sha256sum SHA512:sha512sum; do
    echo "${h%%:*}:"
    for f in Packages Packages.gz; do printf ' %s %s %s\n' "$(${h##*:} "$f" | cut -d' ' -f1)" "$(stat -c %s "$f")" "$f"; done
  done
} > Release
export GNUPGHOME="$(mktemp -d)"; trap 'rm -rf "$GNUPGHOME"' EXIT
printf '%s\n' "$APT_GPG_PRIVATE_KEY" | gpg --batch --quiet --import
# la chiave che firma deve essere quella che il pacchetto installa
want="$(gpg --batch --with-colons --show-keys "$here/ya-contest-archive-keyring.gpg" | awk -F: '/^fpr/{print $10; exit}')"
grep -q "$want" <<< "$(gpg --batch --with-colons --list-secret-keys)" || { echo "la chiave segreta non è quella di ya-contest-archive-keyring.gpg" >&2; exit 3; }
gpg --batch --yes --local-user "$want" --clearsign -o InRelease Release
gpg --batch --yes --local-user "$want" --armor --detach-sign -o Release.gpg Release
ls -la "$out"
