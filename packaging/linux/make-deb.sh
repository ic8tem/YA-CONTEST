#!/usr/bin/env bash
# Crea il pacchetto .deb di YA-CONTEST dalla cartella pubblicata linux-x64 (tools/publish.sh linux).
# Uso: packaging/linux/make-deb.sh <cartella pubblicata> <versione> <cartella di uscita>
# Il pacchetto mette il programma in /opt/ya-contest, i comandi ya-contest e ya-contest-vhf, le voci del menu,
# e (postinst) l'archivio apt firmato di YA-CONTEST, così gli aggiornamenti arrivano con apt.
# GPL-3.0-or-later.
set -euo pipefail
src="$(cd "$1" && pwd)"; ver="$2"; out="$(mkdir -p "$3" && cd "$3" && pwd)"
here="$(cd "$(dirname "$0")" && pwd)"; root="$here/../.."
pkg="$(mktemp -d)"; chmod 755 "$pkg"; trap 'rm -rf "$pkg"' EXIT

mkdir -p "$pkg/opt/ya-contest" "$pkg/usr/bin" "$pkg/usr/share/applications" \
         "$pkg/usr/share/icons/hicolor/256x256/apps" "$pkg/usr/share/icons/hicolor/scalable/apps" \
         "$pkg/usr/share/keyrings" "$pkg/usr/share/doc/ya-contest" "$pkg/DEBIAN"
cp -a "$src"/. "$pkg/opt/ya-contest/"
rm -f "$pkg/opt/ya-contest/portable.txt" "$pkg/opt/ya-contest/portable.txt.esempio"
# segno per il programma: installato con apt, gli aggiornamenti li fa il sistema
echo "Installato col pacchetto .deb: si aggiorna con apt." > "$pkg/opt/ya-contest/installato-con-apt"
chmod 755 "$pkg/opt/ya-contest/YA-CONTEST" "$pkg/opt/ya-contest/YA-CONTEST-VHF"
ln -s /opt/ya-contest/YA-CONTEST "$pkg/usr/bin/ya-contest"
ln -s /opt/ya-contest/YA-CONTEST-VHF "$pkg/usr/bin/ya-contest-vhf"
cp "$root/src/YaContest.App/Assets/Icon/icon-256.png" "$pkg/usr/share/icons/hicolor/256x256/apps/ya-contest.png"
cp "$root/src/YaContest.App/Assets/Icon/icon.svg" "$pkg/usr/share/icons/hicolor/scalable/apps/ya-contest.svg"
cp "$here/ya-contest.desktop" "$here/ya-contest-vhf.desktop" "$pkg/usr/share/applications/"
cp "$here/ya-contest-archive-keyring.gpg" "$pkg/usr/share/keyrings/ya-contest-archive-keyring.gpg"
cp "$root/LICENSE" "$pkg/usr/share/doc/ya-contest/copyright"
cp "$here/postinst" "$here/postrm" "$pkg/DEBIAN/"
chmod 755 "$pkg/DEBIAN/postinst" "$pkg/DEBIAN/postrm"

size=$(du -sk "$pkg" | cut -f1)
cat > "$pkg/DEBIAN/control" <<CTL
Package: ya-contest
Version: $ver
Section: hamradio
Priority: optional
Architecture: amd64
Maintainer: YA-CONTEST (IC8TEM) <https://github.com/ic8tem/YA-CONTEST/issues>
Installed-Size: $size
Depends: libc6 (>= 2.27), libgcc-s1 | libgcc1, libstdc++6, zlib1g, libfontconfig1, libx11-6, libice6, libsm6,
 libicu78 | libicu77 | libicu76 | libicu75 | libicu74 | libicu73 | libicu72 | libicu71 | libicu70 | libicu69 | libicu67 | libicu66 | libicu63 | libicu60
Recommends: libhamlib4t64 | libhamlib4, libssl3t64 | libssl3 | libssl1.1, libasound2t64 | libasound2
Homepage: https://github.com/ic8tem/YA-CONTEST
Description: logger per contest radioamatoriali HF e VHF
 YA-CONTEST registra i QSO dei contest HF e VHF/UHF/SHF con punteggio,
 moltiplicatori, super check partial, CAT, keyer CW, RTTY, band map,
 cluster, panadapter, esportazione Cabrillo/ADIF/EDI, e il modulo
 YA-CONTEST-VHF (chat ON4KST, aircraft scatter, tropo, sked).
CTL
fakeroot=""; command -v fakeroot >/dev/null && fakeroot=fakeroot
$fakeroot dpkg-deb --root-owner-group -Zxz --build "$pkg" "$out/ya-contest_${ver}_amd64.deb" >/dev/null
echo "$out/ya-contest_${ver}_amd64.deb"
