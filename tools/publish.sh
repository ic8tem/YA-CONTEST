#!/usr/bin/env bash
# Crea i pacchetti portatili di YA-CONTEST in publish/:
#   YA-CONTEST-<ver>-win-x64.zip        Windows 10/11 64 bit (.NET 8, autonomo)
#   YA-CONTEST-<ver>-win7-x86.zip       Windows 7 SP1 e successivi, 32 bit (.NET 6, autonomo)
#   YA-CONTEST-<ver>-linux-x64.tar.gz   Linux 64 bit (.NET 8, autonomo)
#   YA-CONTEST-<ver>-osx-arm64.zip / osx-x64.zip (con "mac", anche da Linux)
# Uso: tools/publish.sh [win64|win7|linux|mac|all]   (HAMLIB_W64 / HAMLIB_W32 = cartelle bin di Hamlib per Windows)
# GPL-3.0-or-later.
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"
cd "$root"
what="${1:-all}"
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
  touch "$dir/portable.txt.esempio"
  # ospiti delle DLL ExtIO (native/extio/build.sh): quasi tutte le DLL sono a 32 bit, servono tutti e due
  if [[ "$rid" == win-* ]]; then
    for b in 32 64; do
      [ -f "native/extio/out/yaextio$b.exe" ] && cp "native/extio/out/yaextio$b.exe" "$dir/" || echo "attenzione: manca yaextio$b.exe (native/extio/build.sh)" >&2
    done
  fi
  case "$rid" in
    win-x64) [ -n "${HAMLIB_W64:-}" ] && cp "$HAMLIB_W64"/*.dll "$dir/" && cp "$HAMLIB_W64"/../COPYING.LIB.txt "$dir/HAMLIB-LGPL.txt" ;;
    win-x86) [ -n "${HAMLIB_W32:-}" ] && cp "$HAMLIB_W32"/*.dll "$dir/" && cp "$HAMLIB_W32"/../COPYING.LIB.txt "$dir/HAMLIB-LGPL.txt" ;;
  esac
  (cd "$out" && rm -f "YA-CONTEST-$ver-$name".{zip,tar.gz}
   if [[ "$rid" == linux-* ]]; then tar czf "YA-CONTEST-$ver-$name.tar.gz" "YA-CONTEST-$ver-$name"
   else zip -qr "YA-CONTEST-$ver-$name.zip" "YA-CONTEST-$ver-$name"; fi)
  ls -la "$out" | grep "$name"
}

[[ "$what" == all || "$what" == win64 ]] && pub win-x64 win-x64
[[ "$what" == all || "$what" == win7  ]] && pub win-x86 win7-x86 -p:Windows7=true
[[ "$what" == all || "$what" == linux ]] && pub linux-x64 linux-x64
if [[ "$what" == mac || ( "$what" == all && "$(uname -s)" == Darwin ) ]]; then
  pub osx-arm64 osx-arm64; pub osx-x64 osx-x64
fi
