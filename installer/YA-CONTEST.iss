; YA-CONTEST — installer per Windows (Inno Setup 6)
; GPL-3.0-or-later
; Lo prepara la compilazione GitHub (.github/workflows/build.yml), con:
;   ISCC /DAppVersion=0.1.0 /DArch=x64 /DRid=win-x64 /DSrc=<cartella del pacchetto> YA-CONTEST.iss
;   ISCC /DAppVersion=0.1.0 /DArch=x86 /DRid=win7-x86 /DSrc=<cartella del pacchetto> YA-CONTEST.iss
; Arch: x64, x86 o arm64. Rid: win-x64, win-x86, win-arm64 (Windows 10/11), win7-x64, win7-x86 (Windows 7 SP1, 8, 8.1).
; Le impostazioni e i log dell'utente restano nei Documenti/AppData: la disinstallazione non li tocca.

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
Source: "{#Src}\*"; DestDir: "{app}"; Excludes: "portable.txt"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\YA-CONTEST"; Filename: "{app}\YA-CONTEST.exe"
Name: "{group}\YA-CONTEST VHF (chat ON4KST e aircraft scatter)"; Filename: "{app}\YA-CONTEST-VHF.exe"
Name: "{group}\Leggimi"; Filename: "{app}\README.md"
Name: "{group}\{cm:UninstallProgram,YA-CONTEST}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\YA-CONTEST"; Filename: "{app}\YA-CONTEST.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\YA-CONTEST.exe"; Description: "{cm:LaunchProgram,YA-CONTEST}"; Flags: nowait postinstall skipifsilent
; aggiornamento automatico dal programma (setup /VERYSILENT /RIAVVIA=1): riapre YA-CONTEST come l'utente, non come amministratore
Filename: "{app}\YA-CONTEST.exe"; Flags: nowait runasoriginaluser; Check: Riavvia

[Code]
function Riavvia: Boolean;
begin
  Result := WizardSilent and (ExpandConstant('{param:RIAVVIA|0}') = '1');
end;
