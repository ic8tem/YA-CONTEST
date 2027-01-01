#!/usr/bin/env bash
# Pacchetto .rpm (Fedora, openSUSE e derivate) dalla cartella pubblicata. Serve rpmbuild (pacchetto «rpm» su Ubuntu).
# Da packaging/linux/make-rpm.sh di IP-TRX-CTRL di IC8TEM (AGPL-3.0), riusato dall'autore in YA-CONTEST (GPL-3.0).
# Uso: packaging/linux/make-rpm.sh <linux-x64|linux-arm64|linux-armv7l> <cartella pubblicata> <versione> <cartella di uscita>
set -euo pipefail
. "$(dirname "$0")/comune.sh"
arch_di "$1"
src="$(cd "$2" && pwd)"; ver="$3"; out="$(mkdir -p "$4" && cd "$4" && pwd)"
top="$(mktemp -d)"; trap 'rm -rf "$top"' EXIT
albero "$src" "$top/albero"
# la parola «.rpm» la legge il programma (Updater.LinuxManager)
echo "Installato con un pacchetto .rpm: si aggiorna alla chiusura del programma." > "$top/albero/opt/ya-contest/installato-con-pacchetto"
# le librerie si chiedono col nome del file, uguale in Fedora e openSUSE (i pacchetti hanno nomi diversi)
b="()(64bit)"; [ "$GNU" = armv7hl ] && b=""
mkdir -p "$top/SPECS"
cat > "$top/SPECS/ya-contest.spec" <<SPEC
Name:           ya-contest
Version:        $ver
Release:        1
Summary:        Logger per contest radioamatoriali HF e VHF
License:        GPL-3.0-or-later
URL:            https://github.com/ic8tem/YA-CONTEST
Packager:       YA-CONTEST (IC8TEM) <https://github.com/ic8tem/YA-CONTEST/issues>
AutoReqProv:    no
Requires:       libfontconfig.so.1$b, libX11.so.6$b, libICE.so.6$b, libSM.so.6$b, libstdc++.so.6$b, libz.so.1$b
Recommends:     polkit, hamlib, libicu, libasound.so.2$b
%global debug_package %{nil}
%global __strip /bin/true
%global __os_install_post %{nil}
%global _build_id_links none

%description
YA-CONTEST registra i QSO dei contest HF e VHF/UHF/SHF con punteggio,
moltiplicatori, super check partial, CAT, keyer CW, RTTY, band map,
cluster, panadapter, esportazione Cabrillo/ADIF/EDI, e il modulo
YA-CONTEST-VHF (chat ON4KST, aircraft scatter, tropo, sked).

%install
mkdir -p %{buildroot}
cp -a $top/albero/. %{buildroot}/

%post
command -v update-desktop-database >/dev/null 2>&1 && update-desktop-database -q || true
command -v gtk-update-icon-cache >/dev/null 2>&1 && gtk-update-icon-cache -q /usr/share/icons/hicolor || true
exit 0

%files
%defattr(-,root,root,-)
/opt/ya-contest
/usr/bin/ya-contest
/usr/bin/ya-contest-vhf
/usr/share/applications/ya-contest.desktop
/usr/share/applications/ya-contest-vhf.desktop
/usr/share/icons/hicolor/256x256/apps/ya-contest.png
/usr/share/icons/hicolor/scalable/apps/ya-contest.svg
%doc /usr/share/doc/ya-contest
SPEC
rpmbuild --define "_topdir $top" --target "$GNU" -bb "$top/SPECS/ya-contest.spec" > "$top/log" 2>&1 || { tail -30 "$top/log" >&2; exit 1; }
cp "$top"/RPMS/*/ya-contest-*.rpm "$out/ya-contest-$ver.$GNU.rpm"
rpm -qpi "$out/ya-contest-$ver.$GNU.rpm" 2>/dev/null | head -5
