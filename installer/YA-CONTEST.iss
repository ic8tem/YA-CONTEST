; YA-CONTEST — installer per Windows (Inno Setup 6)
; GPL-3.0-or-later
; Lo prepara la compilazione GitHub (.github/workflows/build.yml), con:
;   ISCC /DAppVersion=0.1.0 /DArch=x64 /DRid=win-x64 /DSrc=<cartella del pacchetto> YA-CONTEST.iss
;   ISCC /DAppVersion=0.1.0 /DArch=x86 /DRid=win7-x86 /DSrc=<cartella del pacchetto> YA-CONTEST.iss
; Arch: x64, x86 o arm64. Rid: win-x64, win-x86, win-arm64 (Windows 10/11), win7-x64, win7-x86 (Windows 7 SP1, 8, 8.1).
; La disinstallazione dice dove sono i log, che restano sempre, e chiede se togliere le impostazioni con le password; in silenzio non chiede e non toglie niente.

#ifndef AppVersion
  #define AppVersion "0.1.0"
#endif
#ifndef Arch
  #define Arch "x64"
#endif
#ifndef Rid
  #define Rid "win-x64"
#endif
#ifndef Src
  #error "Manca /DSrc=<cartella del pacchetto pubblicato>"
#endif

[Setup]
SetupIconFile=..\src\YaContest.App\Assets\Icon\icon.ico
AppId={{FAABF228-C023-4782-8110-4CD2B9732753}
AppName=YA-CONTEST
AppVersion={#AppVersion}
AppVerName=YA-CONTEST {#AppVersion}
AppPublisher=YA-CONTEST (IC8TEM e collaboratori)
AppPublisherURL=https://github.com/ic8tem/YA-CONTEST
AppSupportURL=https://github.com/ic8tem/YA-CONTEST/issues
AppUpdatesURL=https://github.com/ic8tem/YA-CONTEST/releases
DefaultDirName={autopf}\YA-CONTEST
DefaultGroupName=YA-CONTEST
DisableProgramGroupPage=yes
LicenseFile={#Src}\LICENSE
OutputDir=..\publish
OutputBaseFilename=YA-CONTEST-{#AppVersion}-{#Rid}-setup
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\YA-CONTEST.exe
; installazione per tutti (Programmi) o solo per l'utente, a scelta all'avvio
PrivilegesRequired=admin
PrivilegesRequiredOverridesAllowed=dialog
; .NET 8 vuole Windows 10; i pacchetti win7-* (.NET 6) vanno da Windows 7 SP1 in su
#if Copy(Rid, 1, 5) == "win7-"
MinVersion=6.1sp1
#else
MinVersion=10.0
#endif
#if Arch == "x64"
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
#endif
#if Arch == "arm64"
ArchitecturesAllowed=arm64
ArchitecturesInstallIn64BitMode=arm64
#endif
CloseApplications=yes
; in silenzio rifà l'installazione come la volta prima (per tutti o solo per l'utente)
UsePreviousPrivileges=yes

[Languages]
Name: "it"; MessagesFile: "compiler:Languages\Italian.isl"
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "es"; MessagesFile: "compiler:Languages\Spanish.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "{#Src}\*"; DestDir: "{app}"; Excludes: "portable.txt"; Flags: ignoreversion recursesubdirs createallsubdirs; BeforeInstall: MettiDaParte
; copione che rimette la versione di prima (uguale a Updater.SwapScript, src/YaContest.App/UpdateInstall.cs: lo controlla una prova)
Source: "ripristina.cmd"; Flags: dontcopy

[Icons]
Name: "{group}\YA-CONTEST"; Filename: "{app}\YA-CONTEST.exe"
Name: "{group}\YA-CONTEST VHF (chat ON4KST e aircraft scatter)"; Filename: "{app}\YA-CONTEST-VHF.exe"
Name: "{group}\Leggimi"; Filename: "{app}\README.md"
Name: "{group}\{cm:UninstallProgram,YA-CONTEST}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\YA-CONTEST"; Filename: "{app}\YA-CONTEST.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\YA-CONTEST.exe"; Description: "{cm:LaunchProgram,YA-CONTEST}"; Flags: nowait postinstall skipifsilent
; aggiornamento automatico dal programma (setup /VERYSILENT /RIAVVIA=1): riapre YA-CONTEST come l'utente, non come amministratore
Filename: "{app}\YA-CONTEST.exe"; Flags: nowait runasoriginaluser; Check: Riavvia; BeforeInstall: Finito

[Code]
function Riavvia: Boolean;
begin
  Result := WizardSilent and (ExpandConstant('{param:RIAVVIA|0}') = '1');
end;

{ Setup interrotto: torna la versione di prima. Prima di sostituire un file, quello vecchio va in _aggiornamento\vecchia, e il nome in
  elenco.txt (o in aggiunti.txt se prima non c'era). Annullato o fallito: rimette tutto DeinitializeSetup. Spento il PC o chiuso a forza: lo fa
  RIPRISTINA-YA-CONTEST.cmd, avviato da Windows al prossimo accesso oppure dal programma (Updater.AtStart), o a mano. }
const
  Ripresa = 'Software\Microsoft\Windows\CurrentVersion\RunOnce';

var
  Iniziato: Boolean;
  Elenco, Aggiunti: TStringList;

function CreateHardLink(Nuovo, Vecchio: String; Zero: Integer): Boolean; external 'CreateHardLinkW@kernel32.dll stdcall';
function GetCurrentProcessId: Cardinal; external 'GetCurrentProcessId@kernel32.dll stdcall';
function CreateFile(Nome: String; Accesso, Condivisione, Zero, Modo, Attributi, Zero2: Cardinal): Integer; external 'CreateFileW@kernel32.dll stdcall';
function FlushFileBuffers(H: Integer): Boolean; external 'FlushFileBuffers@kernel32.dll stdcall';
function CloseHandle(H: Integer): Boolean; external 'CloseHandle@kernel32.dll stdcall';

function Lavoro(Nome: String): String;
begin
  Result := RemoveBackslash(ExpandConstant('{app}\_aggiornamento\') + Nome);
end;

{ sul disco adesso: se manca la corrente il file non deve risultare vuoto }
procedure SulDisco(Nome: String);
var
  H: Integer;
begin
  H := CreateFile(Nome, $40000000, 7, 0, 3, 0, 0);
  if H <> -1 then begin FlushFileBuffers(H); CloseHandle(H); end;
end;

{ l'errore ferma il setup solo all'inizio (ssInstall), quando non è ancora cambiato niente; dopo, Inno lo mostra e va avanti }
procedure Scrivi(Nome, Testo: String; InCoda: Boolean);
begin
  if not SaveStringToFile(Lavoro(Nome), Testo, InCoda) then RaiseException('Non riesco a scrivere ' + Lavoro(Nome));
  SulDisco(Lavoro(Nome));
end;

procedure Inizia;
var
  Righe: TArrayOfString;
  Copione: String;
begin
  if not FileExists(ExpandConstant('{app}\YA-CONTEST.exe')) then exit;
  Elenco := TStringList.Create;
  Aggiunti := TStringList.Create;
  { un altro setup si era fermato a metà: la copia intera della versione di prima è quella che ha messo da parte lui }
  if FileExists(Lavoro('setup')) and FileExists(Lavoro('stato')) then begin
    if FileExists(Lavoro('elenco.txt')) then Elenco.LoadFromFile(Lavoro('elenco.txt'));
    if FileExists(Lavoro('aggiunti.txt')) then Aggiunti.LoadFromFile(Lavoro('aggiunti.txt'));
  end else
    DelTree(Lavoro(''), True, True, True);
  if not ForceDirectories(Lavoro('vecchia')) or not ForceDirectories(Lavoro('nuova')) then RaiseException('Non riesco a creare ' + Lavoro(''));
  Copione := ExpandConstant('{app}\RIPRISTINA-YA-CONTEST.cmd');
  ExtractTemporaryFile('ripristina.cmd');
  if not LoadStringsFromFile(ExpandConstant('{tmp}\ripristina.cmd'), Righe) or not SaveStringsToFile(Copione, Righe, False) then RaiseException('Non riesco a scrivere ' + Copione);
  SulDisco(Copione);
  Scrivi('setup', '', False);
  Scrivi('elenco.txt', '', True);
  Scrivi('aggiunti.txt', '', True);
  Scrivi('versione', '{#AppVersion}', False);
  Scrivi('pid', IntToStr(GetCurrentProcessId), False);
  Scrivi('stato', 'in-corso', False);
  RegWriteStringValue(HKA, Ripresa, 'YA-CONTEST', ExpandConstant('"{sys}\cmd.exe" /d /s /c ""') + Copione + '" eseguo"');
  Iniziato := True;
end;

procedure MettiDaParte;
var
  Qui, Nome, Copia: String;
begin
  if not Iniziato then exit;
  Qui := ExpandConstant(CurrentFileName);
  Nome := Copy(Qui, Length(ExpandConstant('{app}\')) + 1, Length(Qui));
  Copia := Lavoro('vecchia\' + Nome);
  if (Elenco.IndexOf(Nome) >= 0) or (Aggiunti.IndexOf(Nome) >= 0) then exit;
  if not FileExists(Qui) then begin
    Scrivi('aggiunti.txt', Nome + #13#10, True);
    Aggiunti.Add(Nome);
    exit;
  end;
  ForceDirectories(ExtractFileDir(Copia));
  ForceDirectories(ExtractFileDir(Lavoro('nuova\' + Nome)));
  { un secondo nome per lo stesso file (il setup non ci scrive sopra: ne mette uno nuovo al suo posto); dove il disco non lo permette, una copia }
  if not CreateHardLink(Copia, Qui, 0) then begin
    if not CopyFile(Qui, Copia, False) then RaiseException('Non riesco a mettere da parte ' + Nome);
    SulDisco(Copia);
  end;
  Scrivi('elenco.txt', Nome + #13#10, True);
  Elenco.Add(Nome);
end;

procedure Pulisci;
var
  I: Integer;
begin
  { i file provvisori di un setup chiuso a forza, accanto a quelli che stava scrivendo }
  for I := 0 to Elenco.Count - 1 do DelTree(ExtractFilePath(ExpandConstant('{app}\') + Elenco[I]) + 'is-*.tmp', False, True, False);
  RegDeleteValue(HKA, Ripresa, 'YA-CONTEST');
  DelTree(Lavoro(''), True, True, True);
  DeleteFile(ExpandConstant('{app}\RIPRISTINA-YA-CONTEST.cmd'));
  Iniziato := False;
end;

{ tutti i file nuovi sono al loro posto: la versione di prima non serve più }
procedure Finito;
var
  I: Integer;
begin
  if not Iniziato then exit;
  for I := 0 to Elenco.Count - 1 do SulDisco(ExpandConstant('{app}\') + Elenco[I]);
  for I := 0 to Aggiunti.Count - 1 do SulDisco(ExpandConstant('{app}\') + Aggiunti[I]);
  Scrivi('stato', 'fatto', False);
  Pulisci;
end;

procedure CurStepChanged(Passo: TSetupStep);
begin
  if Passo = ssInstall then Inizia;
  if Passo = ssPostInstall then Finito;
end;

{ non arrivato in fondo: se un file è occupato non si cancella niente, e ci pensa il copione }
procedure DeinitializeSetup;
var
  I: Integer;
  Qui, Copia: String;
  Male: Boolean;
begin
  if not Iniziato then exit;
  Male := False;
  for I := 0 to Elenco.Count - 1 do begin
    Qui := ExpandConstant('{app}\') + Elenco[I];
    Copia := Lavoro('vecchia\' + Elenco[I]);
    if FileExists(Copia) then begin
      DeleteFile(Qui);
      if not RenameFile(Copia, Qui) then Male := True;
    end;
  end;
  for I := 0 to Aggiunti.Count - 1 do DeleteFile(ExpandConstant('{app}\') + Aggiunti[I]);
  if Male then Log('Versione di prima non rimessa del tutto') else Pulisci;
end;

{ Disinstallazione. Log, registrazioni, copie di riserva, messaggi vocali e tutto il resto della cartella del profilo non si toccano mai: con un
  si' se ne vanno solo i file scritti qui sotto, uno per uno (tests/YaContest.Tests/UninstallTests.cs li confronta col programma). }
function Profilo: String;
begin
  if FileExists(ExpandConstant('{app}\portable.txt')) then Result := ExpandConstant('{app}\profilo')
  else Result := ExpandConstant('{userappdata}\YA-CONTEST');
end;

{ il nome e' Inizio, poi AAAAMMGG-HHMMSS, poi .json: un file rovinato che il programma ha messo da parte }
function ConData(Nome, Inizio: String): Boolean;
var
  I: Integer;
  C: String;
begin
  Result := (Length(Nome) = Length(Inizio) + 20) and (Copy(Nome, 1, Length(Inizio)) = Inizio) and (Copy(Nome, Length(Inizio) + 16, 5) = '.json');
  if not Result then exit;
  for I := 1 to 15 do begin
    C := Copy(Nome, Length(Inizio) + I, 1);
    if I = 9 then begin
      if C <> '-' then Result := False;
    end else if Pos(C, '0123456789') = 0 then Result := False;
  end;
end;

procedure Togli(Nome: String; var Restano: String);
begin
  if FileExists(Nome) and not DeleteFile(Nome) then Restano := Restano + #13#10 + Nome;
end;

procedure TogliMessiDaParte(Dove, Inizio: String; var Restano: String);
var
  F: TFindRec;
  Nomi: TStringList;
  I: Integer;
begin
  Nomi := TStringList.Create;
  if FindFirst(Dove + '\' + Inizio + '*.json', F) then
    try
      repeat
        if ConData(F.Name, Inizio) then Nomi.Add(F.Name);
      until not FindNext(F);
    finally
      FindClose(F);
    end;
  for I := 0 to Nomi.Count - 1 do Togli(Dove + '\' + Nomi[I], Restano);
  Nomi.Free;
end;

procedure TogliImpostazioni(Dove: String);
var
  Restano: String;
begin
  Restano := '';
  Togli(Dove + '\impostazioni.json', Restano);
  Togli(Dove + '\impostazioni.json.tmp', Restano);
  Togli(Dove + '\impostazioni.buona.json', Restano);
  Togli(Dove + '\impostazioni.buona.json.tmp', Restano);
  TogliMessiDaParte(Dove, 'impostazioni.illeggibile-', Restano);
  Togli(Dove + '\messaggi.json', Restano);
  Togli(Dove + '\messaggi.json.tmp', Restano);
  Togli(Dove + '\messaggi.buona.json', Restano);
  Togli(Dove + '\messaggi.buona.json.tmp', Restano);
  TogliMessiDaParte(Dove, 'messaggi.illeggibile-', Restano);
  Togli(Dove + '\modulo-vhf.json', Restano);
  Togli(Dove + '\modulo-vhf.json.tmp', Restano);
  Togli(Dove + '\chiave-password.key', Restano);
  if Restano <> '' then MsgBox('Questi file non si sono potuti togliere, e possono contenere password:' + #13#10 + Restano, mbError, MB_OK);
end;

{ profili di altri giorni, messi da parte passando da un PC all'altro: non si toccano, ma dentro ci sono altre password }
function AltriProfili(Dove: String): String;
var
  F: TFindRec;
begin
  Result := '';
  if DirExists(Dove + '.arrivo') then Result := Result + #13#10 + Dove + '.arrivo';
  if FindFirst(Dove + '-prima-*', F) then
    try
      repeat
        if (F.Attributes and FILE_ATTRIBUTE_DIRECTORY) <> 0 then Result := Result + #13#10 + ExtractFilePath(Dove) + F.Name;
      until not FindNext(F);
    finally
      FindClose(F);
    end;
end;

procedure CurUninstallStepChanged(Passo: TUninstallStep);
var
  Dove, Dice, Altri: String;
begin
  if (Passo <> usPostUninstall) or UninstallSilent then exit;
  Dove := Profilo;
  if not DirExists(Dove) then begin
    MsgBox('YA-CONTEST non tocca i log. Ogni utente del PC li trova nella sua cartella:' + #13#10 + '%APPDATA%\YA-CONTEST\log', mbInformation, MB_OK);
    exit;
  end;
  Dice := 'I tuoi log restano sul PC, in questa cartella e dove li hai salvati tu:' + #13#10 + Dove + '\log' + #13#10#13#10;
  { ancora aperto: chiudendosi riscriverebbe le impostazioni }
  if FileExists(ExpandConstant('{app}\YA-CONTEST.exe')) or FileExists(ExpandConstant('{app}\YA-CONTEST-VHF.exe')) then begin
    MsgBox(Dice + 'YA-CONTEST era ancora aperto: le impostazioni e le password salvate restano.', mbInformation, MB_OK);
    exit;
  end;
  Dice := Dice + 'Vuoi togliere anche le impostazioni, i messaggi dei tasti F1-F12 e le password salvate? Non si recuperano.' + #13#10#13#10 +
    'Log, registrazioni, copie di riserva e messaggi vocali restano in ogni caso.';
  Altri := AltriProfili(Dove);
  if Altri <> '' then Dice := Dice + #13#10#13#10 + 'Restano anche questi profili messi da parte, con le loro password:' + Altri;
  if MsgBox(Dice, mbConfirmation, MB_YESNO or MB_DEFBUTTON2) = IDYES then TogliImpostazioni(Dove);
end;
