#!/usr/bin/env bash
# Crea i pacchetti portatili di YA-CONTEST in publish/ (tutti autonomi: .NET è dentro):
#   win-x64 win-x86 win-arm64 .zip        Windows 10/11 (.NET 8)
#   win7-x64 win7-x86 .zip                Windows 7 SP1, 8, 8.1 (.NET 6, senza DeepCW)
#   linux-x64 linux-arm64 linux-armv7l .tar.gz   Linux con glibc, Raspberry Pi 64 e 32 bit (32 bit senza DeepCW)
#   alpine-x64 alpine-arm64 .tar.gz       Alpine e altri Linux con musl (senza DeepCW)
#   osx-arm64 osx-x64 .zip                macOS (packaging/macos/make-app.sh ne ricava .dmg e app)
# I nomi li usa l'aggiornamento automatico (Updater.PackageName): non si cambiano.
# Uso: tools/publish.sh <nome>… | windows | linux | alpine | mac | all
#   HAMLIB_W64 / HAMLIB_W32 / HAMLIB_WARM = cartelle bin di Hamlib per Windows
# GPL-3.0-or-later.
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"
cd "$root"
ver="$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' Directory.Build.props | head -1)"
out="$root/publish"; mkdir -p "$out"
export AVALONIA_TELEMETRY_OPTOUT=1 DOTNET_CLI_TELEMETRY_OPTOUT=1

pub() {   # pub <rid> <nome> [proprietà msbuild…]
  local rid="$1" name="$2"; shift 2
  local dir="$out/YA-CONTEST-$ver-$name"
  rm -rf "$dir"
  echo "=== $name ($rid)"
  dotnet publish src/YaContest.App -c Release -r "$rid" --self-contained true \
    -p:YarttyRid="$rid" -p:DebugType=none -p:PublishReadyToRun=true -o "$dir" "$@" >/dev/null
  # modulo VHF opzionale (YA-CONTEST-VHF): stessa cartella, stesso runtime
  # (con il panadapter porta anche YaContest.Sdr/Rtty: la libreria nativa RTTY è quella dello stesso RID)
  dotnet publish src/YaContest.Vhf -c Release -r "$rid" --self-contained true -p:YarttyRid="$rid" \
    -p:DebugType=none -p:PublishReadyToRun=true -o "$dir" "$@" >/dev/null
  cp README.md LICENSE "$dir/" 2>/dev/null || true
  cp docs/CONTEST.md "$dir/CONTEST.md" 2>/dev/null || true
  cp docs/LEGGIMI-PRIMA.txt "$dir/" 2>/dev/null || true
  cp native/rnnoise/vendor/COPYING "$dir/RNNOISE-BSD.txt" 2>/dev/null || true   # riduzione del rumore in SSB (BSD-3-Clause)
  # licenze delle parti di altri: senza, il pacchetto non si fa
  rm -rf "$dir/licenze"; cp -r packaging/licenze "$dir/"
  cp models/LICENSE-DeepCW.txt "$dir/licenze/DeepCW.txt"
  for f in Inter RobotoMono; do cp "src/YaContest.App/Assets/Fonts/OFL-$f.txt" "$dir/licenze/$f-OFL.txt"; done
  touch "$dir/portable.txt.esempio"
  # ospiti delle DLL ExtIO (native/extio/build.sh): quasi tutte le DLL sono a 32 bit, servono tutti e due
  # (su ARM girano con l'emulazione di Windows 11)
  if [[ "$rid" == win-* ]]; then
    for b in 32 64; do
      [ -f "native/extio/out/yaextio$b.exe" ] && cp "native/extio/out/yaextio$b.exe" "$dir/" || echo "attenzione: manca yaextio$b.exe (native/extio/build.sh)" >&2
    done
  fi
  local ham=""
  case "$rid" in
    win-x64) ham="${HAMLIB_W64:-}" ;;
    win-x86) ham="${HAMLIB_W32:-}" ;;
    win-arm64) ham="${HAMLIB_WARM:-}" ;;
  esac
  if [ -n "$ham" ]; then cp "$ham"/*.dll "$dir/"; cp "$ham"/../COPYING.LIB.txt "$dir/HAMLIB-LGPL.txt"; fi
  # i Mac Apple Silicon non avviano programmi senza firma, e .NET 8 firma gli avviatori solo se si compila su un Mac
  if [[ "$rid" == osx-* ]]; then
    if [ -n "${RCODESIGN:-}" ]; then for p in YA-CONTEST YA-CONTEST-VHF; do "$RCODESIGN" sign "$dir/$p" 2>/dev/null; done
    else echo "attenzione: RCODESIGN non impostato, avviatori per macOS senza firma" >&2; fi
  fi
  (cd "$out" && rm -f "YA-CONTEST-$ver-$name".{zip,tar.gz}
   if [[ "$rid" == linux-* ]]; then tar czf "YA-CONTEST-$ver-$name.tar.gz" "YA-CONTEST-$ver-$name"
   else zip -qr "YA-CONTEST-$ver-$name.zip" "YA-CONTEST-$ver-$name"; fi)
  ls -la "$out" | grep -- "-$name\."
}

uno() {
  case "$1" in
    win-x64|win-x86|win-arm64|linux-x64|linux-arm64|osx-arm64|osx-x64) pub "$1" "$1" ;;
    # .NET 6 e .NET 8 con lo stesso RID non si mescolano: obj si rifà
    win7-x64|win7-x86) rm -rf src/*/obj; pub "win-${1#win7-}" "$1" -p:Windows7=true; rm -rf src/*/obj ;;
    linux-armv7l) pub linux-arm linux-armv7l ;;
    alpine-x64|alpine-arm64) pub "linux-musl-${1#alpine-}" "$1" ;;
    windows) for n in win-x64 win-x86 win-arm64 win7-x64 win7-x86; do uno $n; done ;;
    linux) for n in linux-x64 linux-arm64 linux-armv7l; do uno $n; done ;;
    alpine) uno alpine-x64; uno alpine-arm64 ;;
    mac) uno osx-arm64; uno osx-x64 ;;
    all) uno windows; uno linux; uno alpine; uno mac ;;
    *) echo "pacchetto sconosciuto: $1" >&2; exit 2 ;;
  esac
}
[ $# -gt 0 ] || set -- all
for n in "$@"; do uno "$n"; done
