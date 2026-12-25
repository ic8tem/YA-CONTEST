#!/usr/bin/env bash
# Compila l'ospite delle DLL ExtIO con MinGW-w64 (Linux o MSYS2): out/yaextio32.exe e out/yaextio64.exe.
# Con "prova" compila anche la DLL finta delle prove. GPL-3.0-or-later.
set -euo pipefail
cd "$(dirname "$0")"; mkdir -p out
for a in i686:32 x86_64:64; do
  cc="${a%%:*}-w64-mingw32-gcc"; b="${a##*:}"
  command -v "$cc" >/dev/null || { echo "$cc non trovato: salto yaextio$b.exe" >&2; continue; }
  "$cc" -O2 -Wall -municode -mwindows -static -s -o "out/yaextio$b.exe" yaextio.c
  if [[ "${1:-}" == prova ]]; then "$cc" -O2 -shared -static -s -o "out/ExtIO_Prova$b.dll" extio_prova.c extio_prova.def; fi
done
ls -la out
