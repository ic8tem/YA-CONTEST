#!/usr/bin/env bash
# Librerie native (RTTY e riduzione del rumore) per i sistemi che native/*/build.sh non copre, con Docker:
#   arm        linux-arm64 e linux-arm (Raspberry Pi 64 e 32 bit), con Ubuntu 20.04: vanno da glibc 2.31 in su
#   alpine-x64, alpine-arm64   linux-musl-x64 e linux-musl-arm64, dentro Alpine («alpine» li fa tutti e due)
#   win-arm64  Windows su ARM, con llvm-mingw; qui si compila anche Hamlib, che per ARM64 non ha un pacchetto suo
# Uso: tools/nativi-altri.sh arm|alpine|alpine-x64|alpine-arm64|win-arm64      (contenitori e Hamlib: tools/strumenti.sh)
# Gli script stanno fuori da native/ apposta: se cambia native/ionotty o native/rnnoise serve un Mac (tools/mac-nativi.sh).
# GPL-3.0-or-later.
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"; cd "$root"
me="$(id -u):$(id -g)"
. tools/strumenti.sh

# dentro il contenitore: compila <rid> con gli argomenti di cmake; i sorgenti si copiano, /w resta pulito
read -r -d '' COMPILA <<'IN' || true
set -e
rm -rf /tmp/n && mkdir /tmp/n && cp -r /w/native/ionotty /w/native/rnnoise /tmp/n/
compila() {
  rid="$1"; shift
  for l in ionotty:yartty:YARTTY rnnoise:yadenoise:YADN; do
    dir="${l%%:*}"; r="${l#*:}"; lib="${r%%:*}"; op="${r#*:}"
    cmake -S "/tmp/n/$dir" -B "/tmp/b/$rid/$dir" -DCMAKE_BUILD_TYPE=Release "-D${op}_GLIBC_COMPAT=OFF" "$@" >/dev/null
    cmake --build "/tmp/b/$rid/$dir" -j "$(nproc)" >/dev/null
    mkdir -p "/w/native/$dir/out/$rid"
    for f in "lib$lib.so" "$lib.dll" "test_$lib" "test_$lib.exe"; do
      if [ -f "/tmp/b/$rid/$dir/$f" ]; then cp "/tmp/b/$rid/$dir/$f" "/w/native/$dir/out/$rid/"; fi
    done
    ls -la "/w/native/$dir/out/$rid"
  done
}
IN

case "${1:-}" in
  arm)
    docker run --rm -v "$root:/w" "$IMG_UBUNTU" bash -c "$COMPILA
      apt-get update -qq && apt-get install -y -qq cmake make gcc-aarch64-linux-gnu gcc-arm-linux-gnueabihf >/dev/null
      compila linux-arm64 -DCMAKE_SYSTEM_NAME=Linux -DCMAKE_SYSTEM_PROCESSOR=aarch64 -DCMAKE_C_COMPILER=aarch64-linux-gnu-gcc
      compila linux-arm -DCMAKE_SYSTEM_NAME=Linux -DCMAKE_SYSTEM_PROCESSOR=armv7l -DCMAKE_C_COMPILER=arm-linux-gnueabihf-gcc
      aarch64-linux-gnu-strip --strip-unneeded /w/native/*/out/linux-arm64/lib*.so
      arm-linux-gnueabihf-strip --strip-unneeded /w/native/*/out/linux-arm/lib*.so
      chown -R $me /w/native/ionotty/out /w/native/rnnoise/out"
    ;;
  alpine|alpine-x64|alpine-arm64)
    case "$1" in alpine-x64) quali=amd64:x64 ;; alpine-arm64) quali=arm64:arm64 ;; *) quali="amd64:x64 arm64:arm64" ;; esac
    case "$(uname -m)" in x86_64) qui=amd64 ;; aarch64) qui=arm64 ;; *) qui= ;; esac
    for p in $quali; do
      # l'emulatore serve solo per l'altro processore
      [ "${p%%:*}" = "$qui" ] || docker run --privileged --rm "$IMG_BINFMT" --install "${p%%:*}" >/dev/null
      docker run --rm --platform "linux/${p%%:*}" -v "$root:/w" "$IMG_ALPINE" sh -c "apk add -q build-base cmake linux-headers
        $COMPILA
        compila linux-musl-${p#*:}
        strip --strip-unneeded /w/native/*/out/linux-musl-${p#*:}/lib*.so
        chown -R $me /w/native/ionotty/out /w/native/rnnoise/out"
    done
    ;;
  win-arm64)
    v="$HAMLIB_VERSION"
    mkdir -p "$root/native/hamlib-arm64"
    scarica "$HAMLIB_URL/hamlib-$v.tar.gz" "$HAMLIB_SHA_SORGENTI" "$root/native/hamlib-arm64/hamlib.tar.gz"
    # Hamlib 4.6.5, lib/precise_time.c, ramo Windows: manca assert.h, clang ignora il costruttore scritto con
    # __declspec(allocate) e monotonic_seconds() darebbe millesimi invece di secondi. Si corregge la copia.
    # l'opzione -muse-unaligned-vector-move è dell'assemblatore x86: per ARM si toglie dalla copia
    docker run --rm -v "$root:/w" "$IMG_LLVM_MINGW" bash -c "$COMPILA
      sed -i '/-muse-unaligned-vector-move/d' /tmp/n/ionotty/CMakeLists.txt
      compila win-arm64 -DCMAKE_SYSTEM_NAME=Windows -DCMAKE_SYSTEM_PROCESSOR=ARM64 -DCMAKE_C_COMPILER=aarch64-w64-mingw32-clang -DCMAKE_RC_COMPILER=aarch64-w64-mingw32-windres
      mkdir -p /tmp/h && cd /tmp/h && tar xzf /w/native/hamlib-arm64/hamlib.tar.gz --strip-components=1
      sed -i -e 's|^#include <errno.h>|#include <assert.h>\n#include <errno.h>|' \
             -e 's|^__declspec(allocate(.*|static void __attribute__((constructor)) init_pcfreq_run(void) { init_pcfreq(); }|' \
             -e 's|li.QuadPart) / 1000.0;|li.QuadPart);|' lib/precise_time.c
      grep -q init_pcfreq_run lib/precise_time.c && ! grep -qF 'QuadPart) / 1000' lib/precise_time.c || { echo 'precise_time.c è cambiato: rivedere la correzione'; exit 1; }
      ./configure --host=aarch64-w64-mingw32 --prefix=/tmp/hi --disable-static --enable-shared --without-libusb --without-readline --without-cxx-binding CC=aarch64-w64-mingw32-clang >/tmp/conf.log || { tail -40 /tmp/conf.log; exit 1; }
      # opzione per i nomi _nome@n di Windows a 32 bit: il collegatore lld non la conosce e per ARM64 non serve
      grep -rl --include=Makefile add-stdcall-alias . | xargs -r sed -i 's/-Wl,--add-stdcall-alias//g'
      make -k -j\$(nproc) >/tmp/make.log 2>&1 || { tail -60 /tmp/make.log; echo '== errori'; grep -E 'error:|undefined symbol|Error [0-9]' /tmp/make.log | head -30; exit 1; }
      make install >/dev/null 2>&1
      mkdir -p /w/native/hamlib-arm64/bin && cp /tmp/hi/bin/*.dll /w/native/hamlib-arm64/bin/
      cp /opt/llvm-mingw/aarch64-w64-mingw32/bin/libwinpthread-1.dll /w/native/hamlib-arm64/bin/
      { echo \"Hamlib $v, compiled for Windows ARM64 by YA-CONTEST. lib/precise_time.c was modified: see tools/nativi-altri.sh in https://github.com/ic8tem/YA-CONTEST\"; echo; cat COPYING.LIB; } > /w/native/hamlib-arm64/COPYING.LIB.txt
      aarch64-w64-mingw32-objdump -p /w/native/hamlib-arm64/bin/libhamlib-4.dll | grep 'DLL Name'
      chown -R $me /w/native/ionotty/out /w/native/rnnoise/out /w/native/hamlib-arm64"
    rm -f "$root/native/hamlib-arm64/hamlib.tar.gz"
    ;;
  *) echo "uso: tools/nativi-altri.sh arm|alpine|alpine-x64|alpine-arm64|win-arm64" >&2; exit 2 ;;
esac
