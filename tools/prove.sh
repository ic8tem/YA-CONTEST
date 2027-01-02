#!/usr/bin/env bash
# Prove automatiche della compilazione, divise in due:
#   tools/prove.sh programma     tutte meno quelle sulle traduzioni: se una fallisce ci si ferma sempre
#   tools/prove.sh traduzioni    testi nuovi non ancora in data/lingue/chiavi.txt, lingue e manuali incompleti (docs/PUBBLICARE.md):
#       BOZZA=true               una versione normale si ferma
#       BOZZA=true URGENTE=true  una versione urgente esce lo stesso: avviso nel riepilogo e nella bozza
#       altrimenti               è una compilazione di lavoro: avviso e basta
#     scrive traduzioni=mancanti|complete in GITHUB_OUTPUT
# GPL-3.0-or-later.
set -euo pipefail
cd "$(dirname "$0")/.."

# le prove che dipendono dalle traduzioni; una prova nuova o rinominata finisce fra quelle che fermano sempre
TRADUZIONI="LangTests.FileCompleti ManualSearchTests.Tutte_le_lingue_hanno_le_stesse_sezioni ManualSearchTests.Trova_in_tutte_le_scritture"
solo=""; senza=""
for p in $TRADUZIONI; do solo="$solo|FullyQualifiedName~$p"; senza="$senza&FullyQualifiedName!~$p"; done
conf="${CONF:-Release}"

programma() {
  dotnet test tests/YaContest.Tests -c "$conf" --filter "${senza#&}"
  dotnet test tests/YaContest.Vhf.Tests -c "$conf"
  dotnet test tests/YaContest.Sdr.Tests -c "$conf"
}

traduzioni() {
  local t male="" testo n
  t="$(mktemp -d)"
  # i testi del codice sono tutti in chiavi.txt? (tools/lingue/estrai.sh, ma senza scrivere niente)
  if dotnet build tools/lingue/Estrai -c Release -o "$t/bin" -v q --nologo > "$t/log" 2>&1 && dotnet "$t/bin/Estrai.dll" src "$t/grezzo.tsv" >> "$t/log" 2>&1 &&
     python3 tools/lingue/genera_chiavi.py "$t/grezzo.tsv" "$t/chiavi.txt" >> "$t/log" 2>&1; then
    tr -d '\r' < data/lingue/chiavi.txt | LC_ALL=C sort > "$t/a"; LC_ALL=C sort "$t/chiavi.txt" > "$t/b"
    LC_ALL=C comm -13 "$t/a" "$t/b" > "$t/nuove"
    n="$(wc -l < "$t/nuove")"
    [ "$n" = 0 ] || male="$male"$'\n'"- $n testi nuovi del programma non sono ancora in \`data/lingue/chiavi.txt\`: si vedono in italiano in tutte le lingue"
  else
    cat "$t/log"; male="$male"$'\n'"- non sono riuscito a estrarre i testi dal codice (\`tools/lingue/estrai.sh\`)"; : > "$t/nuove"
  fi
  if ! dotnet test tests/YaContest.Tests -c "$conf" --filter "${solo#|}" > "$t/prove" 2>&1; then
    male="$male"$'\n'"- prove non superate: $(grep -oE '(LangTests|ManualSearchTests)\.[A-Za-z_]+' "$t/prove" | grep -v '\.cs$' | sort -u | tr '\n' ' ' || true)"
  fi
  cat "$t/prove"
  if [ -z "$male" ]; then
    echo "traduzioni complete"; echo "traduzioni=complete" >> "${GITHUB_OUTPUT:-/dev/null}"; rm -rf "$t"; return 0
  fi
  {
    echo "## Traduzioni mancanti"; echo "$male"; echo
    if [ -s "$t/nuove" ]; then echo "<details><summary>Primi testi nuovi</summary>"; echo; head -40 "$t/nuove" | cut -c1-200 | sed 's/^/    /'; echo; echo "</details>"; echo; fi
  } | tee -a "${GITHUB_STEP_SUMMARY:-/dev/null}"
  rm -rf "$t"
  echo "traduzioni=mancanti" >> "${GITHUB_OUTPUT:-/dev/null}"
  if [ "${BOZZA:-}" = true ] && [ "${URGENTE:-}" != true ]; then
    testo="una versione normale non esce senza le traduzioni. Se è un'urgenza: Actions › build › Run workflow, con «Versione urgente» spuntato"
    echo "::error title=Traduzioni mancanti::$testo"; echo "**Ferma:** $testo" >> "${GITHUB_STEP_SUMMARY:-/dev/null}"
    return 1
  fi
  echo "::warning title=Traduzioni mancanti::$([ "${URGENTE:-}" = true ] && echo "versione urgente: esce con frasi non tradotte" || echo "una versione normale così non uscirebbe")"
}

case "${1:-}" in programma|traduzioni) "$1" ;; *) echo "uso: tools/prove.sh programma|traduzioni" >&2; exit 2 ;; esac
