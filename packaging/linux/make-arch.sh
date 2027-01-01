#!/usr/bin/env bash
# Pacchetto per Arch, Manjaro, EndeavourOS e Arch Linux ARM (.pkg.tar.zst) dalla cartella pubblicata, con makepkg in un
# contenitore archlinux (i file sono già compilati: l'architettura del contenitore non conta).
# Da packaging/linux/make-arch.sh di IP-TRX-CTRL di IC8TEM (AGPL-3.0), riusato dall'autore in YA-CONTEST (GPL-3.0).
# Uso: packaging/linux/make-arch.sh <linux-x64|linux-arm64> <cartella pubblicata> <versione> <cartella di uscita>
set -euo pipefail
. "$(dirname "$0")/comune.sh"
arch_di "$1"
src="$(cd "$2" && pwd)"; ver="$3"; out="$(mkdir -p "$4" && cd "$4" && pwd)"
w="$(mktemp -d)"
albero "$src" "$w/albero"
# la parola «Arch» la legge il programma (Updater.LinuxManager)
echo "Installato con un pacchetto Arch: si aggiorna alla chiusura del programma." > "$w/albero/opt/ya-contest/installato-con-pacchetto"
cat > "$w/PKGBUILD" <<PKG
pkgname=ya-contest
pkgver=$ver
pkgrel=1
pkgdesc="Logger per contest radioamatoriali HF e VHF"
arch=('$GNU')
url="https://github.com/ic8tem/YA-CONTEST"
license=('GPL-3.0-or-later')
depends=('fontconfig' 'libx11' 'libice' 'libsm' 'icu' 'zlib' 'gcc-libs')
optdepends=('hamlib: CAT e rotori' 'alsa-lib: audio' 'openssl: collegamenti HTTPS' 'polkit: aggiornamento automatico')
options=('!strip' '!debug')
package() { cp -a "\$startdir/albero/." "\$pkgdir/"; }
PKG
[ "$(uname -m)" = x86_64 ] || docker run --privileged --rm tonistiigi/binfmt --install amd64 >/dev/null
docker run --rm --platform linux/amd64 -v "$w:/w" archlinux:latest bash -c "
  set -e
  (pacman --disable-sandbox -Sy --noconfirm --needed base-devel || pacman -Sy --noconfirm --needed base-devel) >/dev/null 2>&1
  sed -i 's/^CARCH=.*/CARCH=\"$GNU\"/' /etc/makepkg.conf
  useradd -m b && chown -R b /w
  su b -c 'cd /w && makepkg --nodeps --skipinteg -f'
  chmod -R a+rwX /w"
cp "$w"/ya-contest-*.pkg.tar.zst "$out/"
rm -rf "$w" 2>/dev/null || true
ls -la "$out/ya-contest-$ver-1-$GNU.pkg.tar.zst"
