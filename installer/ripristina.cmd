@echo off
setlocal EnableExtensions DisableDelayedExpansion
echo Rimetto la versione precedente di YA-CONTEST...
set "YA_APP=%~dp0."
if not defined YA_DASOLO set "YA_MODO=a-mano" & set "YA_PID=" & set "YA_RIAPRI=1"
if "%~1"=="eseguo" set "YA_RIAPRI=0"
set "S=%SystemRoot%\System32"
:attendi
if not defined YA_PID goto chiuso
"%S%\tasklist.exe" /NH /FI "PID eq %YA_PID%" 2>nul | "%S%\find.exe" " %YA_PID% " >nul || goto chiuso
"%S%\ping.exe" -n 2 127.0.0.1 >nul
goto attendi
:chiuso
if "%~1"=="eseguo" goto lavora
2>nul >"%~dp0_aggiornamento\prova" echo prova
if exist "%~dp0_aggiornamento\prova" goto scrivibile
if not exist "%~dp0_aggiornamento\elenco.txt" goto lavora
rem installato per tutti: il permesso di amministratore lo chiede Windows
set "YA_IO=%~f0"
set "YA_RIAPERTO=1"
set "YA_RIPRISTINO=1"
(
  "%S%\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -NonInteractive -Command "$q=[char]34; Start-Process -FilePath $env:ComSpec -ArgumentList ('/d /s /c '+$q+$q+$env:YA_IO+$q+' eseguo'+$q) -Verb RunAs -WindowStyle Hidden -Wait"
  if "%YA_RIAPRI%"=="1" start "" /D "%YA_APP%" "%YA_APP%\YA-CONTEST.exe"
  exit /b 0
)
:scrivibile
del /f /q "%~dp0_aggiornamento\prova"
:lavora
rem pushd: anche una cartella di rete
pushd "%YA_APP%" || exit /b 1
set "L=_aggiornamento"
if not exist "%L%\elenco.txt" goto apri
set "N=0"
if defined YA_MODO goto torna
rem se manca un file nuovo (antivirus) non si tocca niente
set "E="
for /f "usebackq delims=" %%F in ("%L%\elenco.txt") do if not exist "%L%\nuova\%%F" set "E=1"
if defined E goto intatto
>"%L%\stato" echo in-corso
if not exist "%L%\stato" goto apri
:avanti
set "E="
for /f "usebackq delims=" %%F in ("%L%\elenco.txt") do if exist "%L%\nuova\%%F" (
  if exist "%%F" if not exist "%L%\vecchia\%%F" move /y "%%F" "%L%\vecchia\%%F" >nul 2>&1
  if not exist "%%F" move /y "%L%\nuova\%%F" "%%F" >nul 2>&1
  if exist "%L%\nuova\%%F" set "E=1"
)
if not defined E goto controlla
rem file occupato (antivirus, modulo VHF che si chiude): altri tentativi
set /a N+=1
if %N% GEQ 10 goto torna
"%S%\ping.exe" -n 3 127.0.0.1 >nul
goto avanti
:controlla
for /f "usebackq delims=" %%F in ("%L%\elenco.txt") do if not exist "%%F" set "E=1"
if defined E goto torna
>"%L%\stato" echo fatto
goto apri
:torna
if not defined YA_MODO set "YA_MODO=annullato"
set "N=0"
:indietro
set "E="
for /f "usebackq delims=" %%F in ("%L%\elenco.txt") do if exist "%L%\vecchia\%%F" (
  if exist "%%F" if not exist "%L%\nuova\%%F" move /y "%%F" "%L%\nuova\%%F" >nul 2>&1
  move /y "%L%\vecchia\%%F" "%%F" >nul 2>&1
  if exist "%L%\vecchia\%%F" set "E=1"
)
for /f "usebackq delims=" %%F in ("%L%\aggiunti.txt") do if exist "%%F" del /f /q "%%F" >nul 2>&1
if not defined E goto tornato
set /a N+=1
if %N% GEQ 10 goto guasto
"%S%\ping.exe" -n 3 127.0.0.1 >nul
goto indietro
:guasto
>"%L%\stato" echo guasto
goto apri
:intatto
set "YA_MODO=annullato"
:tornato
>"%L%\stato" echo %YA_MODO%
rem messa da parte dal setup: il programma potrebbe non avere il permesso di cancellare
if not exist "%L%\setup" goto apri
set "YA_VIA=1"
rd /s /q "%L%"
rem i file provvisori di Inno Setup
del /f /s /q "is-*.tmp" >nul 2>&1
:apri
popd
set "YA_RIAPERTO=1"
if "%YA_RIAPRI%"=="1" start "" /D "%YA_APP%" "%YA_APP%\YA-CONTEST.exe"
if defined YA_VIA (goto) 2>nul & del /f /q "%~f0"
exit /b 0
