#!/usr/bin/env bash
# Strumenti di altri usati dalla compilazione, fermati a una versione precisa: contenitori all'impronta (digest), file
# scaricati allo SHA-256. Si legge con «.» dagli script e da .github/workflows; le azioni di GitHub sono fermate nei
# workflow allo SHA del commit. Per vedere se ce n'è una più nuova: tools/controlla-strumenti.sh (non cambia niente).
# Per cambiarne una: versione, indirizzo e impronta insieme, poi una compilazione di prova. GPL-3.0-or-later.
# shellcheck disable=SC2034   # le variabili le usano gli altri script

# ---- contenitori (nome:versione@impronta: vale l'impronta, la versione serve a chi legge)
IMG_UBUNTU=ubuntu:20.04@sha256:8feb4d8ca5354def3d8fce243717141ce31e2c428701f6682bd2fafe15388214
IMG_ALPINE=alpine:3.20@sha256:d9e853e87e55526f6b2917df91a2115c36dd7c696a35be12163d44e6e2a4b6bc
IMG_LLVM_MINGW=mstorsjo/llvm-mingw:20261215@sha256:2fc94d9f1dcaec79bbbaf90b382be558f5577a9d89b6317bc49082301b41c3d0
IMG_ARCH_DEVEL=archlinux:base-devel-20261227.0.654923@sha256:b24d40a3edadc14246e3a45f250e92e4f3b64a2ba56d0ba9af91e22e3f5f9dd8
IMG_BINFMT=tonistiigi/binfmt:qemu-v10.2.3-68@sha256:400a4873b838d1b89194d982c45e5fb3cda4593fbfd7e08a02e76b03b21166f0
# solo per provare i pacchetti finiti
IMG_ARCH=archlinux:base-20261227.0.654923@sha256:2ae190ae22928877ca9c8c3b6f4843db3462597fea2c376958402e05715f731c
IMG_DEBIAN=debian:12@sha256:b67460dbc208490b4a9bc304fbf64bdbba683ac535343686e2fe5639eeffd9e6
IMG_FEDORA=fedora:45@sha256:a7d72ba2745b100a3351087472e5ee7b2450af7cf331e7673007e3817612839c

# ---- .NET SDK (l'ultimo della serie 8 e della 6, tutte e due chiuse da Microsoft)
DOTNET8=8.0.428
DOTNET6=6.0.428

# ---- file scaricati
HAMLIB_VERSION=4.6.5
HAMLIB_URL=https://github.com/Hamlib/Hamlib/releases/download/$HAMLIB_VERSION
HAMLIB_SHA_W64=2a7bfae280ec8aef1d42558b73eaef7f5f0d1dfa9fd8463c15adde5fdec63851
HAMLIB_SHA_W32=a23ee74952fc7c1e14dcebc6070b0ec829cfdac3b435610ff45d73a7a553b169
HAMLIB_SHA_SORGENTI=90d6f1dba59417c00f8f4545131c7efd31930cd0e178598980a8210425e3852e

RCODESIGN_VERSION=0.29.0
RCODESIGN_URL=https://github.com/indygreg/apple-platform-rs/releases/download/apple-codesign%2F$RCODESIGN_VERSION/apple-codesign-$RCODESIGN_VERSION-x86_64-unknown-linux-musl.tar.gz
RCODESIGN_SHA=dbe85cedd8ee4217b64e9a0e4c2aef92ab8bcaaa41f20bde99781ff02e600002

INNO_VERSION=6.7.4
INNO_URL=https://github.com/jrsoftware/issrc/releases/download/is-${INNO_VERSION//./_}/innosetup-$INNO_VERSION.exe
INNO_SHA=a549929319f9120716677c685535ca4671e4b937b5fdc87e2585f32d8eb30e8c

# appimagetool e l'avviatore che mette in testa all'AppImage (se non glielo si dà lo scarica da sé, sempre l'ultimo)
APPIMAGETOOL_VERSION=1.9.1
APPIMAGETOOL_URL=https://github.com/AppImage/appimagetool/releases/download/$APPIMAGETOOL_VERSION
APPIMAGETOOL_SHA_x86_64=ed4ce84f0d9caff66f50bcca6ff6f35aae54ce8135408b3fa33abfc3cb384eb0
APPIMAGETOOL_SHA_aarch64=f0837e7448a0c1e4e650a93bb3e85802546e60654ef287576f46c71c126a9158
APPRUNTIME_VERSION=20251108
APPRUNTIME_URL=https://github.com/AppImage/type2-runtime/releases/download/$APPRUNTIME_VERSION
APPRUNTIME_SHA_x86_64=2fca8b443c92510f1483a883f60061ad09b46b978b2631c807cd873a47ec260d
APPRUNTIME_SHA_aarch64=00cbdfcf917cc6c0ff6d3347d59e0ca1f7f45a6df1a428a0d6d8a78664d87444

# scarica <indirizzo> <sha256> <file>: se l'impronta non è quella attesa il file si butta e si esce con 1
scarica() {
  local h
  curl -fsSL --retry 3 -o "$3" "$1" || { echo "non si scarica: $1" >&2; rm -f "$3"; return 1; }
  h="$(sha256sum < "$3" | cut -d' ' -f1)"
  [ "$h" = "$2" ] || { echo "::error::impronta sbagliata per $1: attesa $2, trovata $h" >&2; rm -f "$3"; return 1; }
}
