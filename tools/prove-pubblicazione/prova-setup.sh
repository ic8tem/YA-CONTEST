#!/bin/bash
# YA-CONTEST — GPL-3.0-or-later
# Prova del setup di Windows interrotto: deve tornare da solo alla versione di prima. Solo Windows (Git Bash), con Inno Setup 6.
#   ISCC="C:\...\ISCC.exe" bash tools/prove-pubblicazione/prova-setup.sh
# Il setup è quello vero (installer/YA-CONTEST.iss), con nome e AppId di prova, solo per l'utente e in una cartella temporanea: un YA-CONTEST
# installato non si tocca. Il programma è finto. Dura circa un minuto.
# Esce con 0 se va bene, 1 se il setup sbaglia, 3 se qui la prova non si può preparare.
set -u
cd "$(dirname "$0")/../.."
R="$PWD"
T="$(mktemp -d)"; W="$(cygpath -m "$T")"
ISCC="$(cygpath -u "${ISCC:-$LOCALAPPDATA/Programs/Inno Setup 6/ISCC.exe}")"
APP="$T/app"; A="$W/app"; L="$APP/_aggiornamento"
CHIAVE='HKCU\Software\Microsoft\Windows\CurrentVersion\RunOnce'
export MSYS_NO_PATHCONV=1
male=0
fine() { [ -f "$APP/unins000.exe" ] && "$APP/unins000.exe" /VERYSILENT /SUPPRESSMSGBOXES; reg delete "$CHIAVE" /v YA-CONTEST-PROVA /f >/dev/null 2>&1; rm -rf "$T"; }
trap fine EXIT
prova() { local d="$1"; shift; if "$@"; then echo "sì  $d"; else echo "NO  $d"; male=1; fi; }
foto() { (cd "$APP" && find . -type f ! -name 'unins000.*' ! -path './_aggiornamento/*' ! -name 'RIPRISTINA*' ! -name visto.txt -exec sha256sum {} + | sort -k2); }
uguale() { diff <(echo "$1") <(foto); }
pulito() { [ ! -e "$L" ] && [ ! -e "$APP/RIPRISTINA-YA-CONTEST.cmd" ] && ! reg query "$CHIAVE" /v YA-CONTEST-PROVA >/dev/null 2>&1; }
# tiene occupato data/zzz.txt, come un antivirus: il setup in silenzio rinuncia
bloccato() {
  powershell.exe -NoProfile -Command "\$f=[IO.File]::Open('$A/data/zzz.txt','Open','Read','None'); [IO.File]::WriteAllText('$W/pronto',''); while(-not (Test-Path '$W/basta')){Start-Sleep -m 200}; \$f.Close()" &
  local i; for i in {1..150}; do [ -f "$T/pronto" ] && break; sleep 0.2; done
  setup 2.0.0; local r=$?
  touch "$T/basta"; wait $!; rm -f "$T/basta" "$T/pronto"; return $r
}
setup() { "$T/out/YA-CONTEST-$1-win-x64-setup.exe" /VERYSILENT /SUPPRESSMSGBOXES /NORESTART /NOCLOSEAPPLICATIONS "/DIR=$(cygpath -w "$APP")" "/LOG=$(cygpath -w "$T/log.txt")" "${@:2}"; }

# programma finto: scrive in visto.txt se alla sua partenza la cartella di lavoro c'è ancora
cat > "$T/p.cs" <<'C'
class P { static void Main() { var d = System.AppDomain.CurrentDomain.BaseDirectory; System.IO.File.AppendAllText(d + "visto.txt", System.IO.Directory.Exists(d + "_aggiornamento") ? "sporco\n" : "pulito\n"); } }
C
"$(cygpath -u "$SYSTEMROOT")/Microsoft.NET/Framework/v4.0.30319/csc.exe" /nologo "/out:$(cygpath -w "$T/p.exe")" "$(cygpath -w "$T/p.cs")" || { echo "manca il compilatore C# di Windows"; exit 3; }

for v in 1.0.0 2.0.0; do
  s="$T/s$v"; mkdir -p "$s/data/mappe"
  cp "$T/p.exe" "$s/YA-CONTEST.exe"; printf '%s' "$v" >> "$s/YA-CONTEST.exe"
  for f in LICENSE README.md YaContest.Core.dll data/cty.dat data/zzz.txt; do echo "$f $v" > "$s/$f"; done
  echo uguale > "$s/data/uguale.txt"
done
echo nuovo > "$T/s2.0.0/data/mappe/nuovo.txt"

# il copione del setup con: niente menu, AppId e chiave di prova, e un guasto a comando (/GUASTO=chiudi: chiuso a forza al file data\zzz.txt)
mkdir "$T/i"; cp installer/ripristina.cmd "$T/i/"
sed -e 's/\r$//' -e 's/FAABF228-C023-4782-8110-4CD2B9732753/FAABF228-C023-4782-8110-000000000000/' -e 's/^AppName=.*/AppName=YA-CONTEST-PROVA/' \
  -e 's/^PrivilegesRequired=.*/PrivilegesRequired=lowest/' -e '/^PrivilegesRequiredOverridesAllowed/d' -e '/^Name: "{group}/d' -e '/^Name: "{autodesktop}/d' -e '/^Name: "desktopicon"/d' \
  -e "s/Ripresa, 'YA-CONTEST'/Ripresa, 'YA-CONTEST-PROVA'/" -e "s|^SetupIconFile=.*||" -e "s/^Compression=.*/Compression=none/" -e "s|^OutputDir=.*|OutputDir=$(cygpath -m "$T/out")|" \
  -e "s/^  Qui := ExpandConstant(CurrentFileName);/&\n  if Pos('zzz', Qui) > 0 then Guasto;/" installer/YA-CONTEST.iss > "$T/i/p.iss"
cat > "$T/guasto" <<'P'
function TerminateProcess(H: Integer; C: Cardinal): Boolean; external 'TerminateProcess@kernel32.dll stdcall';
procedure Guasto;
begin
  if ExpandConstant('{param:GUASTO|}') = 'chiudi' then TerminateProcess(-1, 9);
end;

P
sed -i "/^procedure MettiDaParte;/{
r $T/guasto
N
}" "$T/i/p.iss"
grep -q "^procedure Guasto" "$T/i/p.iss" || { echo "il copione del setup è cambiato: prova da aggiornare"; exit 3; }
for v in 1.0.0 2.0.0; do
  "$ISCC" /Q "/DAppVersion=$v" /DArch=x64 /DRid=win-x64 "/DSrc=$(cygpath -w "$T/s$v")" "$(cygpath -w "$T/i/p.iss")" || { echo "ISCC non compila la prova"; exit 3; }
done

prova "prima installazione" setup 1.0.0
prova "non lascia niente di suo" pulito
echo mio > "$APP/data/mio.txt"; uno="$(foto)"

echo x > "$L"; setup 2.0.0; r=$?; rm -f "$L"
prova "non può mettere da parte i file: rinuncia (codice $r)" test $r != 0
prova "non può mettere da parte i file: non tocca niente" uguale "$uno"

bloccato; r=$?
prova "errore a metà: il setup lo dice (codice $r)" test $r != 0
prova "errore a metà: torna la versione di prima" uguale "$uno"
prova "errore a metà: non resta niente" pulito

setup 2.0.0 /GUASTO=chiudi
prova "chiuso a forza: i file sono di due versioni" grep -q 2.0.0 "$APP/YaContest.Core.dll"
prova "chiuso a forza: Windows lo riprende al prossimo accesso" reg query "$CHIAVE" /v YA-CONTEST-PROVA
# quello che farebbe Windows all'accesso: la riga scritta dal setup, così com'è
reg query "$CHIAVE" /v YA-CONTEST-PROVA | sed -n 's/\r$//; s/.*REG_SZ *//p' > "$T/riga"
sed 's/^/@/; s/%/%%/g; s/$/\r/' "$T/riga" > "$T/riga.cmd"
cmd.exe /d /c "$(cygpath -w "$T/riga.cmd")"; reg delete "$CHIAVE" /v YA-CONTEST-PROVA /f >/dev/null
prova "chiuso a forza: torna la versione di prima" uguale "$uno"
prova "chiuso a forza: non resta niente" pulito

setup 2.0.0 /GUASTO=chiudi; bloccato
prova "due guasti di fila: torna la versione di prima" uguale "$uno"
prova "due guasti di fila: non resta niente" pulito

setup 2.0.0 /GUASTO=chiudi; rm -f "$APP/visto.txt"
prova "rifatto dopo un guasto: riesce" setup 2.0.0 /RIAVVIA=1
prova "rifatto dopo un guasto: non resta niente" pulito
prova "rifatto dopo un guasto: i file sono i nuovi" grep -q 2.0.0 "$APP/data/zzz.txt"
prova "il file dell'utente resta" grep -q mio "$APP/data/mio.txt"
for i in 1 2 3 4 5 6 7 8 9 10; do [ -f "$APP/visto.txt" ] && break; sleep 1; done
prova "il programma si riapre a cose finite" grep -qx pulito "$APP/visto.txt"

# disinstallazione in silenzio: non chiede e non toglie niente. Il profilo è di prova, nella cartella del programma (portable.txt)
touch "$APP/portable.txt"; mkdir -p "$APP/profilo/log"
for f in impostazioni.json impostazioni.buona.json messaggi.json modulo-vhf.json log/gara.yalog; do echo mio > "$APP/profilo/$f"; done
prima="$(cd "$APP/profilo" && find . -type f -exec sha256sum {} + | sort -k2)"
"$APP/unins000.exe" /VERYSILENT /SUPPRESSMSGBOXES
for i in {1..50}; do [ -f "$APP/unins000.exe" ] || break; sleep 0.2; done
prova "disinstallato" test ! -f "$APP/YA-CONTEST.exe"
prova "in silenzio impostazioni e log restano" test "$prima" = "$(cd "$APP/profilo" && find . -type f -exec sha256sum {} + | sort -k2)"
[ $male = 0 ] || sed -n '$p' "$T/log.txt"
exit $male
