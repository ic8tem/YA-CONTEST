#!/usr/bin/env bash
# Pacchetto Slackware (.txz) dalla cartella pubblicata. Si installa da root con installpkg, si aggiorna con upgradepkg.
# Da packaging/linux/make-txz.sh di IP-TRX-CTRL di IC8TEM (AGPL-3.0), riusato dall'autore in YA-CONTEST (GPL-3.0).
# Uso: packaging/linux/make-txz.sh <linux-x64|linux-arm64> <cartella pubblicata> <versione> <cartella di uscita>
set -euo pipefail
. "$(dirname "$0")/comune.sh"
arch_di "$1"
src="$(cd "$2" && pwd)"; ver="$3"; out="$(mkdir -p "$4" && cd "$4" && pwd)"
t="$(mktemp -d)"; trap 'rm -rf "$t"' EXIT; chmod 755 "$t"
albero "$src" "$t"
# la parola «Slackware» la legge il programma (Updater.LinuxManager)
echo "Installato con un pacchetto Slackware: si aggiorna alla chiusura del programma." > "$t/opt/ya-contest/installato-con-pacchetto"
mkdir -p "$t/install"
# slack-desc: 11 righe che cominciano col nome del pacchetto
cat > "$t/install/slack-desc" <<'DESC'
          |-----handy-ruler------------------------------------------------------|
ya-contest: ya-contest (logger per contest radioamatoriali HF e VHF)
ya-contest:
ya-contest: Registra i QSO dei contest HF e VHF/UHF/SHF con punteggio,
ya-contest: moltiplicatori, super check partial, CAT, keyer CW, RTTY, band map,
ya-contest: cluster, panadapter, esportazione Cabrillo/ADIF/EDI e modulo VHF.
ya-contest: Per la radio serve Hamlib, per esempio da SlackBuilds.org.
ya-contest:
ya-contest: https://github.com/ic8tem/YA-CONTEST
ya-contest:
ya-contest:
ya-contest:
DESC
# i collegamenti simbolici li crea doinst.sh, come vuole Slackware
rm -f "$t/usr/bin/ya-contest" "$t/usr/bin/ya-contest-vhf"
cat > "$t/install/doinst.sh" <<'INST'
( cd usr/bin ; rm -rf ya-contest ; ln -sf /opt/ya-contest/YA-CONTEST ya-contest )
( cd usr/bin ; rm -rf ya-contest-vhf ; ln -sf /opt/ya-contest/YA-CONTEST-VHF ya-contest-vhf )
if [ -x /usr/bin/update-desktop-database ]; then /usr/bin/update-desktop-database -q usr/share/applications >/dev/null 2>&1; fi
if [ -x /usr/bin/gtk-update-icon-cache ]; then /usr/bin/gtk-update-icon-cache -q usr/share/icons/hicolor >/dev/null 2>&1; fi
INST
f="$out/ya-contest-$ver-$GNU-1_ic8tem.txz"
tar -C "$t" --owner=0 --group=0 -cJf "$f" install opt usr
ls -la "$f"
