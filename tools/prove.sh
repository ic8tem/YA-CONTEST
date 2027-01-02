#!/usr/bin/env bash
# Prove automatiche della compilazione:
#   tools/prove.sh programma     tutte meno quelle sulle traduzioni: se una fallisce ci si ferma sempre
#   tools/prove.sh traduzioni    testi nuovi non ancora in data/lingue/chiavi.txt, lingue e manuali incompleti (docs/PUBBLICARE.md):
#       BOZZA=true               una versione normale si ferma
#       BOZZA=true URGENTE=true  una versione urgente esce lo stesso: avviso nel riepilogo e nella bozza
#       altrimenti               è una compilazione di lavoro: avviso e basta
#     scrive traduzioni=mancanti|complete in GITHUB_OUTPUT
#   tools/prove.sh windows       come «programma», su Windows (Git Bash): ferma solo per un difetto del programma
#   tools/prove.sh setup         il setup di Windows interrotto a metà (tools/prove-pubblicazione/prova-setup.sh)
# GPL-3.0-or-later.
set -euo pipefail
cd "$(dirname "$0")/.."

# le prove che dipendono dalle traduzioni; una prova nuova o rinominata finisce fra quelle che fermano sempre
TRADUZIONI="LangTests.FileCompleti ManualSearchTests.Tutte_le_lingue_hanno_le_stesse_sezioni ManualSearchTests.Trova_in_tutte_le_scritture"
solo=""; senza=""
for p in $TRADUZIONI; do solo="$solo|FullyQualifiedName~$p"; senza="$senza&FullyQualifiedName!~$p"; done
conf="${CONF:-Release}"

programma() {
  ripeti YaContest.Tests --filter "${senza#&}"
  ripeti YaContest.Vhf.Tests
  ripeti YaContest.Sdr.Tests
}

# come su Windows: una prova fallita si ripete una volta, e se passa resta un avviso da guardare prima di pubblicare
ripeti() {   # ripeti <progetto> [opzioni]
  local p="$1" reg rosse n; shift
  reg="$(mktemp)"
  if dotnet test "tests/$p" -c "$conf" "$@" 2>&1 | tee "$reg"; then rm -f "$reg"; return 0; fi
  rosse="$(sed -n 's/^.*\] *\(YaContest[A-Za-z0-9_.]*\).*\[FAIL\].*$/\1/p' "$reg" | tr -d '\r' | sort -u)"; rm -f "$reg"
  n="$(printf '%s\n' "$rosse" | grep -c . || true)"
  # nessun nome (non si compila, si è interrotta) o troppe per essere un caso: ci si ferma
  if [ "$n" = 0 ] || [ "$n" -gt 10 ]; then return 1; fi
  echo "=== $p: si ripetono $n prove"
  dotnet test "tests/$p" -c "$conf" --no-build --filter "$(printf '%s\n' "$rosse" | sed 's/^/FullyQualifiedName~/' | paste -sd '|' -)" || return 1
  echo "::warning title=Prove su Linux::fallite una volta, passate la seconda, da guardare prima di pubblicare: $(printf '%s\n' "$rosse" | paste -sd ' ' -)"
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

# ---- Windows. Un difetto del programma ferma la versione; quello che non dipende dal programma (SDK o rete di GitHub, librerie
# native che non sono arrivate, tempo scaduto) lascia un avviso nel riepilogo e basta. Una prova fallita si ripete da sola: se la seconda volta passa era il
# computer lento, e resta un avviso; se fallisce ancora è un difetto.
LEGGI_TRX='param($f) [Console]::OutputEncoding = [Text.UTF8Encoding]::new($false)
$x = New-Object Xml; $x.Load($f)
foreach ($r in $x.TestRun.Results.UnitTestResult) { if ($r.outcome -eq "Failed") {
  $m = ([string]$r.Output.ErrorInfo.Message -replace "\s+", " "); if ($m.Length -gt 300) { $m = $m.Substring(0, 300) }
  ($r.testName -replace "\(.*$", "") + "|" + $m } }'
fallite() { [ ! -f "$1" ] || powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$(cygpath -w "$t/leggi.ps1")" "$(cygpath -w "$1")" | tr -d '\r' | sort -u; }
# la prova voleva una libreria che qui non c'è? Se il file c'è ma non si carica, invece, è un difetto
manca_libreria() {
  case "$1" in *DllNotFoundException*|*"Unable to load DLL"*) ;; *) return 1 ;; esac
  case "$1" in
    *yartty*) [ ! -f native/ionotty/out/win-x64/yartty.dll ] ;;
    *yadenoise*) [ ! -f native/rnnoise/out/win-x64/yadenoise.dll ] ;;
    *hamlib*) true ;;
    *) false ;;
  esac
}
nota() { printf -- '- %s\n' "$2" >> "$t/$1"; }   # nota <difetti|avvisi> <testo>

una() {   # una <progetto> <minuti> [filtro]
  local p="$1" min="$2" filtro="${3:-}" e=0 nomi="" r n m
  if ! dotnet build "tests/$p" -c "$conf" --nologo -v q > "$t/log" 2>&1; then
    cat "$t/log"
    if grep -qE 'NU1301|NU1101|NU1102' "$t/log"; then nota avvisi "$p: i pacchetti NuGet non si sono scaricati, prove non eseguite"
    else nota difetti "$p: non si compila"; fi
    return 0
  fi
  rm -f "$t"/*.trx
  timeout -k 30 "${min}m" dotnet test "tests/$p" -c "$conf" --no-build ${filtro:+--filter "$filtro"} --logger "trx;LogFileName=uno.trx" --results-directory "$(cygpath -w "$t")" > "$t/log" 2>&1 || e=$?
  cat "$t/log"
  [ $e != 0 ] || return 0
  fallite "$t/uno.trx" > "$t/rosse"
  # tempo scaduto: l'esito non si scrive, ma le prove già fallite si leggono nel registro
  if [ $e = 124 ] || [ $e = 137 ]; then
    nota avvisi "$p: non ha finito in $min minuti"
    sed -n 's/^.*\] *\(YaContest[A-Za-z0-9_.]*\).*\[FAIL\].*$/\1|fallita prima che scadesse il tempo/p' "$t/log" | tr -d '\r' | sort -u > "$t/rosse"
    [ -s "$t/rosse" ] || return 0
  fi
  if [ ! -s "$t/rosse" ]; then
    if [ -f "$t/uno.trx" ] || grep -qi 'crash' "$t/log"; then nota difetti "$p: le prove si sono interrotte (codice $e)"
    else nota avvisi "$p: le prove non sono partite (codice $e)"; fi
    return 0
  fi
  : > "$t/vere"
  while IFS= read -r r; do
    n="${r%%|*}"; m="${r#*|}"
    if manca_libreria "$m"; then nota avvisi "$n: manca una libreria nativa, prova non eseguita"; else printf '%s\n' "$n" >> "$t/vere"; fi
  done < "$t/rosse"
  [ -s "$t/vere" ] || return 0
  sort -u "$t/vere" -o "$t/vere"
  # troppe per essere un caso: non si ripetono
  if [ "$(wc -l < "$t/vere")" -le 40 ]; then
    echo "=== $p: si ripetono $(wc -l < "$t/vere") prove"
    nomi="$(sed 's/^/FullyQualifiedName~/' "$t/vere" | paste -sd '|' -)"; e=0
    timeout -k 30 "${min}m" dotnet test "tests/$p" -c "$conf" --no-build --filter "$nomi" --logger "trx;LogFileName=due.trx" --results-directory "$(cygpath -w "$t")" > "$t/log" 2>&1 || e=$?
    cat "$t/log"
    if [ $e = 0 ]; then
      while IFS= read -r n; do nota avvisi "$n: fallita una volta, passata la seconda"; done < "$t/vere"; return 0
    fi
    fallite "$t/due.trx" > "$t/ancora"
    if [ -s "$t/ancora" ]; then
      while IFS= read -r n; do grep -qF "$n|" "$t/ancora" || nota avvisi "$n: fallita una volta, passata la seconda"; done < "$t/vere"
      cp "$t/ancora" "$t/rosse"
    fi
  fi
  while IFS= read -r r; do
    n="${r%%|*}"; m="${r#*|}"
    ! grep -qxF "$n" "$t/vere" || manca_libreria "$m" || nota difetti "$n: $m"
  done < "$t/rosse"
}

riferisci() {   # riferisci <titolo>: riepilogo e annotazioni; 1 se c'è un difetto
  local riep="${GITHUB_STEP_SUMMARY:-/dev/null}"
  {
    if [ -s "$t/difetti" ]; then echo "## $1: difetti del programma"; echo; echo "**La bozza non si prepara.**"; echo; cat "$t/difetti"; echo; fi
    if [ -s "$t/avvisi" ]; then echo "## $1: da guardare prima di pubblicare"; echo; echo "Non fermano la bozza: non dipendono dal programma, o non si sono ripetute."; echo; cat "$t/avvisi"; echo; fi
    [ -s "$t/difetti" ] || [ -s "$t/avvisi" ] || echo "## $1: tutto a posto"
  } | tee -a "$riep"
  [ ! -s "$t/avvisi" ] || echo "::warning title=$1::$(wc -l < "$t/avvisi") da guardare prima di pubblicare: $(head -1 "$t/avvisi" | cut -c3-250)"
  [ -s "$t/difetti" ] || return 0
  echo "::error title=$1::$(wc -l < "$t/difetti") difetti: $(head -1 "$t/difetti" | cut -c3-250)"
  return 1
}

windows() {
  t="$(mktemp -d)"; : > "$t/difetti"; : > "$t/avvisi"; printf '%s\n' "$LEGGI_TRX" > "$t/leggi.ps1"
  if ! dotnet --version > /dev/null 2>&1; then nota avvisi "manca il .NET SDK: prove non eseguite"
  else
    una YaContest.Tests 40 "${FILTRO:-FullyQualifiedName!~SimulationTests$senza}"
    # le simulazioni dei contest da ultime: sono lunghe, e se il tempo non basta l'esito delle altre prove c'è già
    [ -n "${FILTRO:-}" ] || { una YaContest.Vhf.Tests 10; una YaContest.Sdr.Tests 10; una YaContest.Tests 25 "FullyQualifiedName~SimulationTests"; }
  fi
  local e=0; riferisci "Prove su Windows" || e=1
  rm -rf "$t"; return $e
}

# il setup interrotto torna alla versione di prima? 3 = qui la prova non si può preparare
setup() {
  local e=0 n
  t="$(mktemp -d)"; : > "$t/difetti"; : > "$t/avvisi"
  for n in 1 2; do
    e=0; timeout -k 30 6m bash tools/prove-pubblicazione/prova-setup.sh > "$t/log" 2>&1 || e=$?
    cat "$t/log"; [ $e != 0 ] && [ $e != 3 ] || break
  done
  if [ $e = 3 ]; then nota avvisi "la prova non si è potuta preparare"
  elif [ $e != 0 ]; then nota difetti "$(grep '^NO' "$t/log" | head -5 | paste -sd ';' - | grep . || echo "non finisce (codice $e)")"
  elif [ $n = 2 ]; then nota avvisi "fallita una volta, passata la seconda"; fi
  e=0; riferisci "Setup interrotto" || e=1
  rm -rf "$t"; return $e
}

case "${1:-}" in programma|traduzioni|windows|setup) "$1" ;; *) echo "uso: tools/prove.sh programma|traduzioni|windows|setup" >&2; exit 2 ;; esac
