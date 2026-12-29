#!/usr/bin/env bash
# build.sh — builds the yadenoise native library (RNNoise noise reduction for SSB listening):
#   out/linux-x64/libyadenoise.so   (host gcc/clang)
#   out/win-x64/yadenoise.dll       (x86_64-w64-mingw32-gcc)
#   out/win-x86/yadenoise.dll       (i686-w64-mingw32-gcc, Windows 7+)
# On macOS it builds out/osx-arm64 and out/osx-x64 (one universal dylib, copied to both).
# Same toolchains as native/ionotty (cmake/ files and miniaudio.h are shared from there).
# usage: ./build.sh [linux|win64|win32|mac|all] [--test]
# GPL-3.0-or-later.
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
cd "$here"
what="${1:-all}"
test_after=0
for a in "$@"; do [ "$a" = "--test" ] && test_after=1; done
jobs="$(nproc 2>/dev/null || sysctl -n hw.ncpu 2>/dev/null || echo 4)"
tc="$here/../ionotty/cmake"

build() {   # build <rid> <builddir> [cmake args…]
  local rid="$1" bdir="$2"; shift 2
  echo "=== yadenoise $rid"
  cmake -S . -B "$bdir" -DCMAKE_BUILD_TYPE=Release "$@" >/dev/null
  cmake --build "$bdir" -j "$jobs" >/dev/null
  mkdir -p "out/$rid"
  for f in "$bdir"/yadenoise.dll "$bdir"/libyadenoise.so "$bdir"/libyadenoise.dylib \
           "$bdir"/test_yadenoise "$bdir"/test_yadenoise.exe; do
    [ -f "$f" ] && cp "$f" "out/$rid/"
  done
  ls -la "out/$rid"
}
strip_win() { "$1-w64-mingw32-strip" --strip-unneeded "out/$2/yadenoise.dll" "out/$2/test_yadenoise.exe" 2>/dev/null || true; }

case "$(uname -s)" in
  Darwin)
    if [ "$what" = all ] || [ "$what" = mac ]; then
      build osx-arm64 build/osx -DCMAKE_OSX_ARCHITECTURES="arm64;x86_64" -DCMAKE_OSX_DEPLOYMENT_TARGET=11.0
      mkdir -p out/osx-x64 && cp out/osx-arm64/libyadenoise.dylib out/osx-x64/
    fi
    ;;
  *)
    if [ "$what" = all ] || [ "$what" = linux ]; then
      build linux-x64 build/linux-x64
      strip --strip-unneeded out/linux-x64/libyadenoise.so
    fi
    if [ "$what" = all ] || [ "$what" = win64 ]; then
      build win-x64 build/win-x64 -DCMAKE_TOOLCHAIN_FILE="$tc/mingw-x86_64.cmake"
      strip_win x86_64 win-x64
    fi
    if [ "$what" = all ] || [ "$what" = win32 ]; then
      build win-x86 build/win-x86 -DCMAKE_TOOLCHAIN_FILE="$tc/mingw-i686.cmake"
      strip_win i686 win-x86
    fi
    ;;
esac

if [ "$test_after" = 1 ]; then
  for t in out/linux-x64/test_yadenoise out/osx-arm64/test_yadenoise; do
    [ -x "$t" ] && "$t" selftest && YADN_NULL_AUDIO=1 "$t" monitor 2
  done
fi
exit 0
