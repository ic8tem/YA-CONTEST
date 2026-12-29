#!/usr/bin/env bash
# Rifà data/lingue/chiavi.txt dal codice (testi italiani da tradurre) e controlla le traduzioni. GPL-3.0-or-later.
# Uso: tools/lingue/estrai.sh      (serve il .NET SDK; la prima volta scarica Microsoft.CodeAnalysis da nuget.org)
set -euo pipefail
cd "$(dirname "$0")/../.."
tmp="$(mktemp -d)"; trap 'rm -rf "$tmp"' EXIT
dotnet build tools/lingue/Estrai -c Release -o "$tmp/bin" -v q --nologo
dotnet "$tmp/bin/Estrai.dll" src "$tmp/grezzo.tsv"
python3 tools/lingue/genera_chiavi.py "$tmp/grezzo.tsv" data/lingue/chiavi.txt ${CONTESTO:+"$CONTESTO"}
python3 tools/lingue/controlla.py || true
