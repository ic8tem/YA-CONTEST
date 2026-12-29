YA-CONTEST, logger per contest HF e VHF. Novità nel manuale e nel programma, Aiuto › Aggiornamenti.

## Novità di questa versione

- **Pacchetti per molti più sistemi**: Windows a 32 bit e ARM, Raspberry Pi, Fedora, openSUSE, Arch, Slackware, Alpine, AppImage, e immagini .dmg per Mac.
- **Registro dettagliato** (Aiuto › Registro dettagliato): spento di base, scrive cosa fa il programma per capire un problema. Se la finestra non si apre, avvia il programma con `--verboso`.
- **File di diagnosi più riservato**: nella 0.9.2 poteva contenere la chiave di abbinamento della radio a distanza (IP-TRX-CTRL). Se ne hai mandato uno a qualcuno, rifai l'abbinamento.

## Scarica la versione per il tuo sistema

| Sistema | Installatore | Zip / archivio (senza installare) |
|---|---|---|
| Windows 10/11 64 bit | @YA-CONTEST-VER-win-x64-setup.exe@ | @YA-CONTEST-VER-win-x64.zip@ |
| Windows 10/11 32 bit | @YA-CONTEST-VER-win-x86-setup.exe@ | @YA-CONTEST-VER-win-x86.zip@ |
| Windows su ARM (Snapdragon) | @YA-CONTEST-VER-win-arm64-setup.exe@ | @YA-CONTEST-VER-win-arm64.zip@ |
| Windows 7 SP1, 8, 8.1 - 64 bit | @YA-CONTEST-VER-win7-x64-setup.exe@ | @YA-CONTEST-VER-win7-x64.zip@ |
| Windows 7 SP1, 8, 8.1 - 32 bit | @YA-CONTEST-VER-win7-x86-setup.exe@ | @YA-CONTEST-VER-win7-x86.zip@ |
| macOS Apple Silicon (M1 e successivi) | @YA-CONTEST-VER-mac-apple-silicon.dmg@ | @YA-CONTEST-VER-mac-apple-silicon-app.zip@ |
| macOS Intel | @YA-CONTEST-VER-mac-intel.dmg@ | @YA-CONTEST-VER-mac-intel-app.zip@ |
| Debian, Ubuntu, Mint (x86_64) | @ya-contest_VER_amd64.deb@ | @YA-CONTEST-VER-linux-x64.tar.gz@ |
| Fedora, openSUSE (x86_64) | @ya-contest-VER.x86_64.rpm@ | @YA-CONTEST-VER-linux-x64.tar.gz@ |
| Arch, Manjaro, EndeavourOS (x86_64) | @ya-contest-VER-1-x86_64.pkg.tar.zst@ | @YA-CONTEST-VER-linux-x64.tar.gz@ |
| Slackware (x86_64) | @ya-contest-VER-x86_64-1_ic8tem.txz@ | @YA-CONTEST-VER-linux-x64.tar.gz@ |
| Qualsiasi Linux x86_64 (AppImage) | @YA-CONTEST-VER-x86_64.AppImage@ | @YA-CONTEST-VER-linux-x64.tar.gz@ |
| Raspberry Pi OS 64 bit (e altri Linux ARM64) | @ya-contest_VER_arm64.deb@ | @YA-CONTEST-VER-linux-arm64.tar.gz@ |
| Raspberry Pi OS 32 bit (armv7l) | @ya-contest_VER_armhf.deb@ | @YA-CONTEST-VER-linux-armv7l.tar.gz@ |
| Linux ARM64 rpm (Fedora ARM...) | @ya-contest-VER.aarch64.rpm@ | @YA-CONTEST-VER-linux-arm64.tar.gz@ |
| Linux ARMv7 rpm (armv7hl) | @ya-contest-VER.armv7hl.rpm@ | @YA-CONTEST-VER-linux-armv7l.tar.gz@ |
| Arch Linux ARM (aarch64) | @ya-contest-VER-1-aarch64.pkg.tar.zst@ | @YA-CONTEST-VER-linux-arm64.tar.gz@ |
| Slackware ARM64 | @ya-contest-VER-aarch64-1_ic8tem.txz@ | @YA-CONTEST-VER-linux-arm64.tar.gz@ |
| Qualsiasi Linux ARM64 (AppImage) | @YA-CONTEST-VER-aarch64.AppImage@ | @YA-CONTEST-VER-linux-arm64.tar.gz@ |
| Alpine / musl x64 | - | @YA-CONTEST-VER-alpine-x64.tar.gz@ |
| Alpine / musl ARM64 | - | @YA-CONTEST-VER-alpine-arm64.tar.gz@ |

## Note per l'installazione

- Non serve installare .NET: è dentro ogni pacchetto.
- **Senza DeepCW** (il CW si decodifica col metodo classico): Windows 7/8, ARM a 32 bit, Alpine.
- **Hamlib** (CAT e rotori): inclusa in Windows; su Linux è il pacchetto `libhamlib4` o `hamlib`, su macOS `brew install hamlib`.
- **Debian, Ubuntu, Mint, Raspberry Pi OS**: `sudo apt install ./ya-contest_VER_amd64.deb` (o `arm64`, `armhf`); gli aggiornamenti arrivano poi con apt.
- **Fedora**: `sudo dnf install ./ya-contest-VER.x86_64.rpm`. **openSUSE**: `sudo zypper install ./ya-contest-VER.x86_64.rpm`.
- **Arch**: `sudo pacman -U ya-contest-VER-1-x86_64.pkg.tar.zst`. **Slackware**: da root `installpkg` (la prima volta) o `upgradepkg`.
- **AppImage**: rendila eseguibile (`chmod +x`) e avviala; con `--vhf` apre il modulo VHF.
- **Alpine**: `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`, poi `./YA-CONTEST`.
- **macOS**: apri il .dmg e trascina YA-CONTEST in Applicazioni. L'app non ha la firma di Apple: al primo avvio macOS la blocca, si sblocca da Impostazioni di Sistema › Privacy e sicurezza › Apri comunque.
- Si aggiornano da soli Windows, AppImage, macOS e gli archivi senza installazione; rpm, Arch e Slackware avvisano e aprono questa pagina.
- Impronte SHA-256 di tutti i file: @SHA256SUMS.txt@
- I file `osx-arm64.zip` e `osx-x64.zip` servono agli aggiornamenti di chi usa la cartella per Mac delle versioni fino alla 0.9.2.
