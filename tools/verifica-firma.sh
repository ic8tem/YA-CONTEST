#!/usr/bin/env bash
# Controlla la firma degli aggiornamenti: SHA256SUMS.txt firmato con la chiave dell'utente (tools/firma, docs/PUBBLICARE.md).
# ECDSA P-256 con SHA-256; il .sig è il base64 della firma DER. Senza chiave pubblica (file assente o vuoto) non si controlla niente.
# Uso: tools/verifica-firma.sh <SHA256SUMS.txt> [SHA256SUMS.txt.sig] [chiave pubblica]
# Esce con 0 se la firma è buona o se la chiave non c'è ancora, con 1 negli altri casi. GPL-3.0-or-later.
set -euo pipefail
somme="$1"; firma="${2:-$1.sig}"; chiave="${3:-$(dirname "$0")/../packaging/chiave-aggiornamenti.pub}"
no() { echo "::error::firma degli aggiornamenti: $*" >&2; exit 1; }
if ! grep -q '[^[:space:]]' "$chiave" 2>/dev/null; then echo "firma: la chiave pubblica non c'è ancora, niente da controllare"; exit 0; fi
# un file pieno ma rovinato non vale come «chiave assente»
openssl pkey -pubin -in "$chiave" -noout 2>/dev/null || no "$chiave non è una chiave pubblica"
[ -s "$somme" ] || no "manca $somme"
[ -s "$firma" ] || no "manca SHA256SUMS.txt.sig: si crea con tools/firma (docs/PUBBLICARE.md)"
t="$(mktemp)"; trap 'rm -f "$t"' EXIT
base64 -d "$firma" > "$t" 2>/dev/null || no "il file .sig è rovinato"
openssl dgst -sha256 -verify "$chiave" -signature "$t" "$somme" >/dev/null 2>&1 || no "la firma non è della chiave pubblica, o SHA256SUMS.txt è cambiato dopo la firma"
echo "firma: buona"
