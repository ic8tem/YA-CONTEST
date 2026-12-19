#!/usr/bin/env bash
# build.sh — builds the yartty native library:
#   out/linux-x64/libyartty.so      (host gcc/clang)
#   out/win-x64/yartty.dll          (x86_64-w64-mingw32-gcc)
#   out/win-x86/yartty.dll          (i686-w64-mingw32-gcc, Windows 7+)
# On macOS it builds out/osx-arm64 and out/osx-x64 (one universal dylib, copied
# to both) instead.
# usage: ./build.sh [linux|win64|win32|mac|all] [--test]
# GPL-3.0-or-later.
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
cd "$here"
what="${1:-all}"
test_after=0
for a in "$@"; do [ "$a" = "--test" ] && test_after=1; done
jobs="$(nproc 2>/dev/null || sysctl -n hw.ncpu 2>/dev/null || echo 4)"

build() {   # build <rid> <builddir> [cmake args…]
  local rid="$1" bdir="$2"; shift 2
  echo "=== $rid"
  cmake -S . -B "$bdir" -DCMAKE_BUILD_TYPE=Release "$@" >/dev/null
  cmake --build "$bdir" -j "$jobs" >/dev/null
  mkdir -p "out/$rid"
  for f in "$bdir"/yartty.dll "$bdir"/libyartty.so "$bdir"/libyartty.dylib; do
    [ -f "$f" ] && cp "$f" "out/$rid/"
  done
  for f in "$bdir"/test_yartty "$bdir"/test_yartty.exe; do
    [ -f "$f" ] && cp "$f" "out/$rid/"
  done
  ls -la "out/$rid"
}

strip_win() { "$1-w64-mingw32-strip" --strip-unneeded "out/$2/yartty.dll" "out/$2/test_yartty.exe" 2>/dev/null || true; }

case "$(uname -s)" in
  Darwin)
    if [ "$what" = all ] || [ "$what" = mac ]; then
      build osx-arm64 build/osx -DCMAKE_OSX_ARCHITECTURES="arm64;x86_64" -DCMAKE_OSX_DEPLOYMENT_TARGET=11.0
      mkdir -p out/osx-x64 && cp out/osx-arm64/libyartty.dylib out/osx-x64/
      lipo -info out/osx-arm64/libyartty.dylib || true
    fi
    ;;
  *)
    if [ "$what" = all ] || [ "$what" = linux ]; then
      build linux-x64 build/linux-x64
      strip --strip-unneeded out/linux-x64/libyartty.so
    fi
    if [ "$what" = all ] || [ "$what" = win64 ]; then
      build win-x64 build/win-x64 -DCMAKE_TOOLCHAIN_FILE=cmake/mingw-x86_64.cmake
      strip_win x86_64 win-x64
    fi
    if [ "$what" = all ] || [ "$what" = win32 ]; then
      build win-x86 build/win-x86 -DCMAKE_TOOLCHAIN_FILE=cmake/mingw-i686.cmake
      strip_win i686 win-x86
    fi
    ;;
esac

if [ "$test_after" = 1 ] && [ -x out/linux-x64/test_yartty ]; then
  out/linux-x64/test_yartty loop
fi
