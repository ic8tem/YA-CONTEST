#!/bin/bash
# Prova dei copioni del pacchetto .deb (packaging/linux/postinst e postrm) in una cartella finta: non tocca il sistema e non serve essere root.
# Uso: tools/prove-pubblicazione/prova-postinst.sh        GPL-3.0-or-later.
set -u
qui="$(cd "$(dirname "$0")/../.." && pwd)"; T="$(mktemp -d)"; trap 'rm -rf "$T"' EXIT; male=0
bene() { local d="$1"; shift; if "$@" > /dev/null 2>&1; then echo "  sì  $d"; else echo "  NO  $d"; male=1; fi; }
non() { ! "$@"; }
mkdir "$T/bin"; printf '#!/bin/sh\necho amd64\n' > "$T/bin/dpkg"; for c in update-desktop-database gtk-update-icon-cache; do printf '#!/bin/sh\n' > "$T/bin/$c"; done; chmod +x "$T/bin/"*
sed 's/\r$//' "$qui/packaging/linux/postinst" > "$T/postinst"
L="$T/r/etc/apt/sources.list.d/ya-contest.list"; U="$T/r/etc/apt/apt.conf.d/52ya-contest-unattended"
nuovo() { rm -rf "$T/r"; mkdir -p "$T/r/etc/apt/sources.list.d" "$T/r/etc/apt/apt.conf.d"; }
posta() { DPKG_ROOT="$T/r" PATH="$T/bin:$PATH" sh "$T/postinst" configure "$@"; }

nuovo; bene "prima installazione" posta
bene "aggiunge l'archivio" grep -q '^deb \[arch=amd64 signed-by=.*ic8tem/YA-CONTEST' "$L"
bene "niente aggiornamenti automatici del sistema" test ! -e "$U"
echo vecchia > "$U"; echo "# mia" >> "$L"
bene "aggiornamento" posta 0.9.11
bene "la regola degli aggiornamenti automatici se ne va da chi ce l'ha" test ! -e "$U"
bene "l'archivio resta com'era" grep -q "# mia" "$L"
rm "$L"; bene "aggiornamento senza archivio" posta 0.9.11
bene "l'archivio tolto non torna" test ! -e "$L"
nuovo; echo "deb https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" > "$T/r/etc/apt/sources.list.d/mio.list"
bene "archivio messo a mano" posta; bene "non se ne aggiunge un altro" test ! -e "$L"
exit $male
