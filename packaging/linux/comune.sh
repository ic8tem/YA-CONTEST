# Parti comuni dei pacchetti Linux: architettura e contenuto (si legge con «.» dagli altri script).
# GPL-3.0-or-later.
arch_di() {   # arch_di <rid>: DEB (Debian), GNU (rpm, Arch, Slackware, AppImage)
  case "$1" in
    linux-x64)    DEB=amd64; GNU=x86_64 ;;
    linux-arm64)  DEB=arm64; GNU=aarch64 ;;
    linux-armv7l) DEB=armhf; GNU=armv7hl ;;
    *) echo "sistema non gestito: $1" >&2; exit 2 ;;
  esac
}

# albero <cartella pubblicata> <radice>: programma in /opt/ya-contest, comandi, menu e icone (uguali in tutti i pacchetti)
albero() {
  local src="$1" pkg="$2" here root
  here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"; root="$here/../.."
  mkdir -p "$pkg/opt/ya-contest" "$pkg/usr/bin" "$pkg/usr/share/applications" "$pkg/usr/share/doc/ya-contest" \
           "$pkg/usr/share/icons/hicolor/256x256/apps" "$pkg/usr/share/icons/hicolor/scalable/apps"
  cp -a "$src"/. "$pkg/opt/ya-contest/"
  rm -f "$pkg/opt/ya-contest/portable.txt" "$pkg/opt/ya-contest/portable.txt.esempio"
  chmod 755 "$pkg/opt/ya-contest/YA-CONTEST" "$pkg/opt/ya-contest/YA-CONTEST-VHF"
  # installa da solo la versione nuova alla chiusura del programma, con la password chiesta dal sistema (pkexec)
  cp "$here/aggiorna-pacchetto" "$pkg/opt/ya-contest/"; chmod 755 "$pkg/opt/ya-contest/aggiorna-pacchetto"
  ln -s /opt/ya-contest/YA-CONTEST "$pkg/usr/bin/ya-contest"
  ln -s /opt/ya-contest/YA-CONTEST-VHF "$pkg/usr/bin/ya-contest-vhf"
  cp "$root/src/YaContest.App/Assets/Icon/icon-256.png" "$pkg/usr/share/icons/hicolor/256x256/apps/ya-contest.png"
  cp "$root/src/YaContest.App/Assets/Icon/icon.svg" "$pkg/usr/share/icons/hicolor/scalable/apps/ya-contest.svg"
  cp "$here/ya-contest.desktop" "$here/ya-contest-vhf.desktop" "$pkg/usr/share/applications/"
  cp "$root/LICENSE" "$pkg/usr/share/doc/ya-contest/copyright"
}
