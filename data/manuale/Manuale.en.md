# YA-CONTEST - User Manual

## 1. What YA-CONTEST is

YA-CONTEST ("Yet Another CONTEST logger") is a logger for HF and VHF amateur radio contests, written by IC8TEM. It runs on Windows (from Windows 7 SP1 to Windows 11), Linux and macOS, in C# with .NET 8 and Avalonia. It is free software: GNU General Public License v3.0 or later.

The program has **a single window**, which adapts to the screen: from a 1024×768 laptop to a 1920×1080 monitor and beyond. Inside the window are the log, the callsign field with the exchange, the F1–F12 macros, the check partial, the score, the cluster, the map, the text received in RTTY and CW with its waterfall, and the QTC pane in WAE.

What it does, in short:

| Part | What's there |
|---|---|
| Contests | 435 contest definitions in `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE with QTC, RTTY contests, IARU and ARI VHF, QSO parties…); N1MM UDC definitions can also be imported |
| Score | in real time: dupes, multipliers, status of the callsign on every band, distances and azimuths, rate, ODX |
| Entry | Enter ESM as in N1MM or CT/QARTest style, check partial (Master.dta, MASTER.SCP), N+1, call history, locators, exchange validation before logging |
| Radio | CAT with Hamlib (COM/USB port with internal bridge, or rigctld), networked Icom and Kenwood TS-890/TS-990 radios with LAN audio, PTT, TUNE |
| CW | WinKeyer, DTR/RTS lines, audio tone or CW via CAT; CW decoder with horizontal waterfall and DeepCW; CW keyboard |
| RTTY | reception with the IonoTTY engine (decoders A, B and C = DeepRTTY), vertical waterfall as in MMTTY, AFC, ATC, single-tone mute, Repeat Match; AFSK or FSK transmission |
| SSB | WAV voice messages processed as in WavPTT (volume, filter, compressor), voice composed letter by letter, TCI |
| Peripherals | amplifiers (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotators (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Network | telnet cluster with skimmer, UDP as in N1MM, WSJT-X/JTDX/MSHV, online score, Club Log, QRZ.com, multi-operator with interlock |
| Exports | Cabrillo 3, ADIF, EDI (one file per band), CSV, QSL labels, summary; import of Cabrillo, ADIF and EDI |
| Log safety | every QSO is written to disk immediately, undo, backup copy to a folder |

**Main credits.** RTTY engine: IonoTTY by OK2ZAW (GPL-3). Decoder C: DeepRTTY by e04. CW decoder: CWKey by IZ0JNY (GPL-3), co-developed by IC8TEM; DeepCW by e04 (MIT) with ONNX Runtime. CAT and rotators: Hamlib (LGPL). Rotator protocols and CALL3 from YA-ROT by IC8TEM. Networked Icom: ported from wfview. Countries: cty.dat by AD1C. CQ and ITU zone boundaries: HB9HIL (MIT). Interface: Avalonia; Inter and Roboto Mono fonts. Inspiration: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). The full list is in chapter 19.

> ⚠ Warning: Contest rules marked «da verificare» (to be verified) in the contest list must be checked against the official rules before the contest.

## 2. Installation and first start

### Packages

You do not need to install .NET: each package already contains everything.

| Package | System | Notes |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64-bit | Hamlib included, with DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64-bit | installer for the same package |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32-bit | Hamlib included, with DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib included, with DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 and later, 32-bit | .NET 6, Hamlib included, **without DeepCW**. Internet connections use TLS 1.2: not tested on Windows 7 |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 and later | installer for the same package. Internet connections use TLS 1.2: not tested on Windows 7 |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 and later, 64-bit | .NET 6, Hamlib included, **without DeepCW**. Internet connections use TLS 1.2: not tested on Windows 7 |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64-bit | Hamlib from the `libhamlib4` package |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib from the `libhamlib4` package |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib from the `libhamlib4` package, **without DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **without DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib from Homebrew; unsigned app |

The packages are on the project's *Releases* page on GitHub.

**Windows.** With the zip: extract the folder and run `YA-CONTEST.exe`. With the installer: follow the pages (Italian, English or Spanish); you can choose the desktop icon. The installer asks for administrator rights, or to install for you only.

**Windows warning at the first installation.** YA-CONTEST for Windows does not have the paid digital signature. The first time, Windows may show «PC protetto da Windows» (Windows protected your PC) with «autore sconosciuto» (unknown publisher). Download the program only from the official page, `https://github.com/ic8tem/YA-CONTEST/releases`. If you got it from there, press **Ulteriori informazioni** (More info) and then **Esegui comunque** (Run anyway). To be sure that the file is the published one, open the Command Prompt in the file's folder and type `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: the number must be the same as the one next to the file name in `SHA256SUMS.txt`, on the same page. If it is different, do not open the file and download it again.

**Linux.** Extract and run `./YA-CONTEST`. The radio needs the `libhamlib4` package; for serial ports your user must be in the `dialout` group.

**macOS.** Extract; the app is not signed, so the system asks for confirmation the first time it is opened. Hamlib is installed with Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Data folders

Settings, logs and databases are not in the program folder but in the profile folder:

| System | Profile folder |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux and macOS | `~/.config/YA-CONTEST` |
| Portable version | `profilo` inside the program folder |

Inside the profile folder:

| File or folder | Contents |
|---|---|
| `impostazioni.json` | all settings |
| `impostazioni.buona.json` | copy of the settings made at the last successful start: it is used automatically if the file gets damaged |
| `impostazioni.illeggibile-DATA.json` | the damaged file, set aside |
| `edi-scritti.json` | used to recognise the EDI files changed by hand |
| `log` | the logs (`.yalog`) and the day's decoded text (`decodifica_AAAAMMGG.txt`) |
| `dati` | databases: Master.dta, MASTER.SCP, call history, CALL3, VHF files |
| `voce` | recorded letters and digits for the composed voice |
| `WAV` | the voice message files |
| `contest` | imported contest definitions (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | downloaded cty.dat (takes precedence over the program's one) |
| `regolamenti.json` | result of the last rules check |
| `eccezioni-nominativi.txt` | the countries you have given to callsigns yourself («… è di…» (… is from…), chapter 5) |

**Portable version.** The package contains the file `portable.txt.esempio`. Rename it to `portable.txt`: from then on settings and logs are kept in the `profilo` folder next to the program, for example on a USB stick. The installer does not copy `portable.txt`.

### First start

1. The first time on each PC **Bande di questa postazione** (Bands of this position) opens: tick the ones you can use from here. Then, in a new installation, the **Verifica guidata** (Guided check) opens: one step at a time it checks callsign, radio, transmission, audio and the rest (chapter 15). If you have turned it off and the callsign is missing, the **Stazione** (Station) window opens: enter callsign and locator.
2. **File › Nuovo contest…** (File › New contest…): choose the contest (chapter 4).
3. **Impostazioni › Radio, keyer e audio…** (Settings › Radio, keyer and audio…): radio connection, PTT, CW, RTTY, audio.
4. **Impostazioni › Rete…** (Settings › Network…): cluster, UDP, online score.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Settings › Databases › Download updated cty.dat and MASTER.SCP).
6. For phone: **Impostazioni › Macro e messaggi vocali…** (Settings › Macros and voice messages…).

### Updating the databases

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** downloads `cty.dat` from country-files.com (AD1C) and `MASTER.SCP` from supercheckpartial.com. The files go into the profile; the program reloads them at once, even during the contest: countries and points are recalculated and the open log stays as it is, with its Undo. A message in the bottom bar says what was updated. The countries you have corrected yourself («… è di…» (… is from…)) are kept.

**Program updates.** At every start (after 15 seconds) and then every 6 hours, YA-CONTEST checks on GitHub whether there is a newer version. By default it does everything by itself and **never during the contest**: while the contest is on it neither checks nor downloads anything, it waits for the end (**Controlla adesso** (Check now) always works). Then it downloads the new version in the background, checks that the file is identical to the published one (SHA-256 declared by GitHub), tells you with a line at the bottom and installs it **when you close the program**; the next time it opens already updated. If the contest of the open log is in progress, or the last QSO was less than an hour ago, it installs nothing and waits for the next time you close. The same applies if you are shutting down the PC. If another copy of YA-CONTEST is open from the same folder, or the VHF module opened by you, the update waits for the next time you close: in that case close the module before the program. A module opened by the program closes by itself. The log, the settings and the portable profile are kept. The same choices are in **Impostazioni › Rete… › Aggiornamento automatico** (Settings › Network… › Automatic update), with the type of installation and the date of the last check. How it updates depends on how you installed it:

| Installation | How it updates |
|---|---|
| Windows with the setup | On closing, the new setup runs silently (if you had installed for all users, Windows asks for administrator permission). |
| Linux with the .deb package | With apt, like the rest of the system: the package adds the signed YA-CONTEST archive by itself, so it arrives with **Aggiornamenti software** (Software Updater) or with `sudo apt update && sudo apt upgrade`. The system's automatic updates (unattended-upgrades) leave it alone, so it does not change in the middle of a contest. The program does it too: it downloads the new package and installs it on closing; the system asks you for the password. If apt has already updated it, it asks nothing. |
| Linux: `.rpm`, Arch, Slackware | The program downloads the new package and installs it on closing; the system asks you for the password. |
| Portable folder (Windows zip, Linux tar.gz, macOS zip), `.AppImage`, `YA-CONTEST.app` | On closing, the new version takes the place of the old one: your own files (profile, portable.txt, logs) are not touched. If something goes wrong the previous version comes back by itself. With `.AppImage` and `YA-CONTEST.app` the old one stays next to it, with a name ending in `.vecchio`, until the new one has opened: if the new one does not start, delete it and remove `.vecchio` from the name. The folder must be writable; if it is not, the release page opens. |

**How long it takes.** Swapping the files is usually a matter of seconds; on a slow or busy PC it can take a couple of minutes. If you double-click YA-CONTEST in the meantime it does not open at once: it waits for the end and opens by itself, only once.

**If the update is interrupted** (power cut, antivirus), with the folder or with the Windows setup, at the next start YA-CONTEST puts the previous version back, reopens and tells you. If instead it does not open, in its folder you will find `RIPRISTINA-YA-CONTEST.cmd` (`ripristina-ya-contest.sh` on Linux and Mac): double-click it and the previous version comes back. The file is there only until the new version has opened properly. With the setup, Windows also puts the previous version back by itself, the first time you sign in again; if you had installed it for all users it may ask you for administrator permission.

> ℹ Note: if the Windows path contains an accented letter (for example the user «Nicolò»), up to 0.9.9 the automatic update did not install: download this version by hand, the following ones arrive by themselves.

**Aiuto › Aggiornamenti del programma** (Help › Program updates) has: **Controlla adesso** (Check now); **Installa ora l'aggiornamento scaricato (e riapri)** (Install the downloaded update now (and reopen)); **Torna alla versione precedente…** (Go back to the previous version…); **Controllo automatico all'avvio e ogni 6 ore** (Automatic check at startup and every 6 hours) on/off; **Scarica da solo e installa alla chiusura** (Download automatically and install on closing) on/off (with «no» a window opens asking: **Installa ora e riapri** (Install now and reopen), **Alla chiusura** (On closing), **Più tardi** (Later), **Salta questa versione** (Skip this version)); **Anche le versioni di prova** (Test versions too) on/off (with «no» only the official versions arrive).

**Going back to the previous version.** If a new version does not suit you, **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Help › Program updates › Go back to the previous version…) downloads the one you had before, checks it and puts it back; log and settings are kept. The discarded version no longer installs by itself: the program waits for the next one. Internet is needed and you cannot go below 0.9.5. If you have opened logs with the new version, make a copy of them first. With the Linux packages the program downloads the file and gives you the command to type.

**Linux packages.** It is the system that asks for the password (polkit, `pkexec` command), not YA-CONTEST. If you cancel, if the password is wrong or if the system is busy, the previous version stays and the program says so once; that version is not offered again by itself. In **Impostazioni › Rete… › Aggiornamento automatico** (Settings › Network… › Automatic update) you find the reason and the command to give by hand; to try again: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Help › Program updates › Check now). If `pkexec` is missing, the package is downloaded and you install it yourself with that command. Where packages cannot be installed this way (for example Fedora Silverblue) the release page opens.

> ℹ Note: With `.rpm`, Arch and Slackware the automatic update starts from the version that contains it: you install that one by hand, the following ones arrive by themselves. Installing the Linux packages from the program has not yet been tested on real systems.

To install on Linux with apt (only once; then the updates arrive by themselves):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Or download `ya-contest_<versione>_amd64.deb` from the release page and install it with `sudo apt install ./ya-contest_<versione>_amd64.deb`: the archive is added by itself, the first time; if you later remove it, it does not come back. The commands are `ya-contest` and `ya-contest-vhf`, and the two entries are in the applications menu (Ham Radio). To remove everything: `sudo apt purge ya-contest`.

**Included databases.** The package already contains `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (VHF locators) and `vhfdb_eme_ghz.txt` (EME and GHz), in the program's `data/db` folder: check partial, N+1 and locators work right away. `vhf.csv` and `MasterVHF.dta` come from the database of the IARU Region 1 European VHF contests. A file with the same name in the profile's `dati` folder takes the place of the included one. At the first start, and then every 7 days, the program downloads updated `cty.dat` and `MASTER.SCP` by itself (silently; a message appears only if there is something new). The VHF locators of the IARU robot are not downloaded automatically, because the site does not allow it to programs: the included copy stays until you put a new one in the `dati` folder. If check partial finds no database, a warning with the remedy appears in the pane.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Settings › Databases › Open databases folder…) opens the `dati` folder. You can copy into it by hand:

| File | Use |
|---|---|
| `*.dta` (Master.dta) | check partial; a name containing «VHF» counts as a VHF database |
| `*.scp` (MASTER.SCP) | check partial and N+1; RTTY decoder C uses it to correct callsigns |
| `*history*.txt` | call history: the callsign's already known exchange. If the name starts with the contest code (e.g. `CQWWCW_history.txt`) it applies to that contest only |
| `CALL3*` | callsign locators (VHF) |
| `*VHF*.csv` | callsign locators (VHF) |
| `*EME*.txt` | EME station locators |
| `groups.json`, `dxcc_matches_one_iota.json` | official IOTA list: group name, reference check, proposed reference (see below) |

Databases are read at startup, in the background; **Impostazioni › Banche dati › Ricarica le banche dati** (Settings › Databases › Reload the databases) reads them again without restarting.

**IOTA list.** The official files of iota-world.org are for personal non-commercial use, so they are not in the package and the program does not download them by itself. Download them yourself from the **Downloads** page of iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…** (Settings › Databases › IOTA list: Downloads page of iota-world.org…)): you need `groups.json` and `dxcc_matches_one_iota.json`. Put them in the `dati` folder (**Elenco IOTA: apri la cartella dove metterlo…** (IOTA list: open the folder to put it in…)) and reload the databases. If they are missing, opening a contest with the IOTA field shows the warning with the remedy once; the program works anyway, without group names and without the reference check.

## 3. The main window

From top to bottom:

| Area | What it contains |
|---|---|
| Menu bar | File, Modifica (Edit), Visualizza (View), Impostazioni (Settings), Aiuto (Help); on the right contest name, callsign and UTC clock; next to it, when needed, the break in progress, the times on the band and the countdown to the end of the contest (chapter 5) |
| Radio strip | frequency, mode button, RUN/S&P, TUNE, radio status; on the right the contest bands among those of this position |
| Pane area | log, received text, QTC, check partial, points, cluster, map |
| Entry line | callsign, exchange fields, three information lines and, when needed, the warnings and the «Da finire» (To finish) QSOs; on the right the F1–F12 macros in 3 rows × 4 columns |
| Status bar | QSOs, points, multipliers, QTC, ODX, rate; score; amplifier; on the right the transmitted text and the messages |

### Radio strip

- **Frequency** in kHz, read from the radio. It turns red, with «CAT perso» (CAT lost), when the radio no longer answers (chapter 10). Next to it «PTT non rilasciato: controlla la radio» (PTT not released: check the radio) may appear in red (chapter 10). With the IC-9700, if the SUB is selected on the radio, the line below shows **ascolto 432,200 ⇄** (listening 432.200 ⇄): log, numbers and rotator stay on the MAIN, and a click swaps them. With the «?» at the end the program does not yet know which of the two receivers has changed band (chapter 10).
- **Mode button**. Click: next mode among the contest's modes; on HF it also goes through RTTY when the contest does not include it (a notice reminds you that the QSOs are worth 0 points). Right-click: all modes (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). A mode not allowed by the rules is marked «non previsto dal regolamento: QSO a 0 punti» (not allowed by the rules: QSO worth 0 points): those QSOs give no multipliers and the station can be worked again in the right mode. A mode not allowed only on the band in use has «solo un avviso» (only a warning) written next to it: the QSO is logged anyway. FM and AM count as SSB.
- **RUN / S&P**. Click: toggles between the two (also Alt+U). In RUN the button is yellow. On HF it also changes by itself: F1 switches to RUN, and turning the VFO away from the CQ frequency switches to S&P. **Ctrl+Q** goes back to the CQ frequency and mode, in RUN (chapter 5).
- **TUNE**: carrier for tuning (chapter 10). While tuning the button changes colour and counts the seconds.
- **− 28 WPM +** (CW only, next to TUNE): the CW speed with the mouse, 1 WPM per click or with the wheel; PgUp / PgDn by 2.
- **Station panel** (optional): a row below the strip, only if there is a rotator (chapter 10, «Rotators») or a remote radio with IP-TRX-CTRL.
- **Radio status**: radio name and connection status, split, RIT, keyer and CW speed, rotator azimuth, any RTTY errors.
- **Contest bands** (on the right, at most 10), among those of this position (chapter 15). The band in use is highlighted; for the callsign you are typing the other bands are coloured: multiplier, new, dupe (struck through). Click on a band: QSY to the last frequency used on that band in the current mode, otherwise to a typical frequency.

### Status bar

On the left: `QSO`, `Punti` (Points), `Molt.` (Mults), `QTC`, `ODX` (VHF), `Rate` over the last 10 QSOs; then the score in large type and the amplifier status. If it is on, the noise reduction `NR 1,2 %` also appears there (CPU used; click = on/off). With the replay on there is also **↺ 30 s** (chapter 9). On the right: the text of the last transmission (`TX: …` or `▶ F1 …` in phone) and the program's messages, which disappear after 8 seconds.

### Automatic layout

With **Visualizza › Disposizione pannelli…** (View › Pane layout…) set to «automatica» (automatic) (the default) the layout depends on the window width, divided by the size chosen in Caratteri e dimensione (Fonts and size):

| Width | Layout |
|---|---|
| less than 1200 px (compact) | the band map on the left; then the log, with the received text below it in digital modes; tabs on the right: Check, QTC, Punti (Points), Mappa (Map) |
| 1200–1700 px (medium) | the band map on the left; log, fixed Check partial, tabs (Mappa, QTC, Punti) |
| over 1700 px (wide) | the band map on the left; in the centre the log with received text and QTC side by side below it; on the right Check at the top and tabs at the bottom (in VHF contests with the map: large map at the top right, Check and Punti in tabs below it) |

In VHF contests the map is optional: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (View › Map in VHF contests: yes/no — change) (default yes).

Between one column and the next there is a divider you can drag with the mouse to widen or narrow the columns (band map, log, check, points/map); the chosen widths are kept, for each layout.

The **Testo ricevuto** (Received text) pane appears only in digital modes (RTTY, PSK, FT8, FT4) and in CW with the decoder on. The **QTC** pane appears only in contests that have QTCs (WAE). In contests with locators the map is the locator map. The locator map is moved by dragging it with the mouse; the wheel changes the zoom (the point under the mouse stays still); double-click = centred on your locator again. A click on a dot shows the QSO details for 15 seconds: callsign, time, band, mode, sent and received exchange, km, points and bonus. In the map title: **Etichette** (Labels) (names of the squares, when there is room) and **Confini** (Borders) (coastlines and national borders, also on the zone maps); the choices are kept. The **Stati USA** (US States) choice shows the 50 states (Alaska and Hawaii in the box at the bottom): those worked (from the received exchange) in green, with the count at the bottom.

**Score strip.** Below the radio strip, in large type: QSOs, points, multipliers (if the contest has them), QTCs and rate. In the radio strip, next to the radio status: in VHF contests the **ODX** (callsign and km) with the score on the right in the strip; in HF the **score**. In the log the last column shows the new multipliers and, in contests with bonuses (IAC: new square), the bonus earned with that QSO (e.g. «bonus +500 JN61»).

**Mode or band not allowed.** If the rules do not want the mode you are in on that band, a bordered line with the reason appears under the fields, for example «⚠ 2 m FM: …». It is only a warning: the QSO is logged anyway. Where FM is allowed from 10 GHz up, there is no warning on those bands. It is turned off in **Tasto Invio** (Enter key) (chapter 15).

**End of the contest.** In the last 15 minutes next to the clock you read «Fine fra 12 min» (Ends in 12 min), then «GARA FINITA» (CONTEST OVER). QSOs made afterwards stay in the log with «(dopo la fine)» (after the end) and are worth 0 points. This happens only where the dates and duration of the contest are certain; the start is corrected in the operating hours window (Ctrl+O). It is turned off in **Tasto Invio** (Enter key) (chapter 15).

**Log rows.** Right click on a log row opens the edit window for that QSO (OK saves, Cancel leaves it as it was; the score is recalculated from scratch either way). Right click on the empty part of the log opens the menu to choose how many rows to show (all, last 5, 10, 15, 20), with the items for the selected QSO; **Ctrl+right click** on a row opens it for that QSO. **Visualizza › Righe del log: … — cambia** (View › Log rows: … — change) cycles through all, last 5, 10, 15, 20. With a number the log takes the height of those rows and the rest of the space goes to the received text and the waterfall.

### Custom zone layout

In **Visualizza › Disposizione pannelli…** tick **Personalizzata** (Custom) and choose a zone for each pane:

| Zone | Position |
|---|---|
| Sinistra (Left) | left column |
| Centro (Centre) | upper part of the centre |
| Centro in basso (Bottom centre) | lower part of the centre |
| Destra in alto (Top right) | right column, upper |
| Destra in basso (Bottom right) | right column, lower |
| Nascosto (Hidden) | the pane is not shown |

| Pane | Default zone |
|---|---|
| Log | Centro |
| Testo RTTY/CW (RTTY/CW text) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (Points) | Destra in basso |
| Cluster | Sinistra |
| Mappa (Map) | Destra in basso |

Several panes in the same zone become tabs. An empty zone disappears; without a centre the last column takes the rest of the space. The dividers between zones can be dragged with the mouse and the sizes are kept from one start to the next. **Ripristina le zone di serie** (Restore default zones) restores the table above.

> ℹ Note: If you have set QTC to «Nascosto», Ctrl+Z in WAE brings it back to its default zone.

### Fonts and size

**Visualizza › Caratteri e dimensione…** (View › Fonts and size…):

| Box | What it does |
|---|---|
| Interfaccia (Interface) | font for menus, panes, buttons and windows. Default Inter (included, slashed zero); or a system font |
| Spaziatura fissa (Monospace) | font for callsigns, exchange fields, log, received text. Default Roboto Mono (included, slashed zero) |
| Dimensione (Size) | 80, 90, 100, 110, 125, 140, 160 %: enlarges or shrinks the whole window, text included |
| Anteprima (Preview) | a sample line in the monospace font |

The interface font takes full effect from the next start; size and monospace font immediately (some fields from the next start).

**Per window section.** Below the general boxes there is a table with one row for each part of the window: Log, Bandmap and cluster, Check partial, Received text (RTTY/CW), Points, QTC, Map and Entry line (callsign, exchange fields and the information lines below; not the F1–F12 keys). For each one choose the **font** («come il resto» (same as the rest) = the general one) and the **size** in points, referred to the main text of the section (for example the check partial callsigns or the callsign field); «auto» = default size, shown in brackets. The rest of the section (titles, headers, fields) grows or shrinks in proportion, including the callsigns drawn in the bandmap and the map labels. The preview shows the choice; **Ripristina** (Reset) brings a row back to «come il resto / auto», **Ripristina tutte le sezioni** (Reset all sections) brings them all back. The choices apply right after OK, without restarting, and add to the general Size (%).

**Tema** (Theme) (menu Visualizza › Tema (View › Theme)) chooses one of the six NBMODES-IC8TEM themes: **Chiaro** (Light), **Notte** (Night), **Nero** (Black), **Pastello azzurro** (Pastel blue), **Malva** (Mauve) and **Scia meteorica** (Meteor trail) (Notte, Nero and Scia meteorica are dark), or, after the separator line, one of the three YA-CONTEST themes of its own, all dark and designed for long sessions: **Arancione** (Orange: warm brown background, controls in orange, warnings in golden yellow), **Verde** (Green: dark green console, second-series multipliers in lime green) and **Rosso** (Red: almost black background with red accents, little blue light: suited to the night). In the three themes the status colours stay distinct: new callsign in light blue (in Rosso in pale gold), new multiplier in red, dupe in grey struck through. The dot marks the theme in use; the change applies at once, without restarting, also to the band map, maps and dialog windows, and stays saved. The default theme is Notte; whoever used the old dark theme finds Notte, whoever used the light one finds Chiaro.

### The panes

**Log.** Columns: UTC, Banda (Band), Modo (Mode), Nominativo (Callsign) (with «(dupe)» for dupes), Inviato (Sent), then one received field per column with the contest's labels, Pt (points) and Molt. (new multipliers; «×2», «×3» if the QSO brings more than one). In the Banda column «⚠» marks a QSO made with CAT lost; «(da completare)» (to be completed) a QSO saved with an incomplete exchange; «(dopo la fine)» (after the end) a QSO made when the contest was over, which is worth 0 points; «(loc. non confermato)» (loc. not confirmed) a locator proposed by the program and never heard. Double-click on a row: edit the QSO. Right-click on a row: the same. Del: deletes the selected QSO, after a question. For the other choices, including **Locatore confermato** (Locator confirmed) and **… è di…** (… is from…) (the right country, chapter 5), Ctrl+right click on the row. After clicking on the log just type: letters, digits and Enter go back to the callsign field.

**Check partial.** Four groups: callsigns from MASTER.SCP/Master.dta that contain what you type (the identical one in colour), **N+1** (callsigns differing by one character, sorted by the typical error of the mode), **Nel log** (In the log) (latest QSOs with similar callsigns; in grey those on the current band), **Call history / locatore** (Call history / locator). Click on a callsign: it goes into the callsign field.

**Multipliers by band and mode** (**Visualizza › Moltiplicatori per banda e per modo…** (View › Multipliers by band and mode…) or **Ctrl+M**): a window with one table for each multiplier type (country, zone, IOTA, province…); for each value worked a tick in the band and mode columns (CW, SSB, DIG) where you have already worked it, and the totals at the bottom. Where the multiplier counts per band **and** per mode, the band cell holds the letters of the modes: **C** = CW, **S** = SSB, **R** = RTTY (**D** = digital, if the contest allows more than one digital mode); solid = done, faint = missing. Moving the mouse over it shows it in full. The letters are also there in the ARI DX (C, S, R), where however the multiplier counts only once per band. It updates by itself at every QSO; the **Cerca** (Search) box filters (e.g. DL, 14, EU-031). Under each table there is a summary: how many you have worked out of how many possible, and the list of the missing ones when the set is known (provinces, US states, sections and the other lists of the contest; CQ zones 1–40 and ITU zones 1–90); in IOTA, with the official list loaded, the count by continent (EU, AF, AS, NA, OC, SA, AN). For multipliers that count per band (for example the powiats of the SP DX RTTY, 380 abbreviations) there is also one row per band, «20 m: lavorati 12 su 380, mancano 368» (20 m: worked 12 of 380, 368 missing): a click opens it with the list of those missing on that band. In the map, the **Isole IOTA** (IOTA islands) choice shows the worked groups in orange over all the groups of the list.

**Rate trend** (**Visualizza › Andamento del rate…** (View › Rate trend…) or **Ctrl+R**): a window that updates by itself after every QSO (and every 30 seconds, because the rate of the last minutes changes even without new QSOs). Dupes do not count.

- At the top the rates in QSOs/hour: **last 10 QSOs** and **last 100 QSOs** (as in the status bar: the QSOs divided by the time from the oldest of them to now), **last 60 minutes**, **last 10 minutes**, and the **best 60 minutes** and **best 10 minutes** of the contest with the time they ended.
- The upper chart: the QSOs of each UTC hour, split by **band**, by **mode** or into **run / S&P** (choice **Barre** (Bars)). Fixed colours that can be told apart even by people who do not see colours well; beyond eight bands or modes the last ones go into «altre» (others). Hovering over an hour with the mouse shows the detail: QSOs, points, new multipliers, the split by band/mode, run and S&P, the cumulative totals and, if there is one, the previous log at the same hour.
- The lower chart, with the same time axis: the cumulative **QSOs**, **QSO points** or **score** (choice **Cumulato** (Cumulative)). The dotted line continues to the end of the contest at the rate of the last 60 minutes.
- **Confronta con** (Compare with): a log of the same contest (usually last year's) from the log folder, or **Altro file…** (Other file…); it is shown dashed, aligned by hours from the start, with the cumulative QSOs or points. **Togli** (Remove) hides it.
- The **Per banda** (By band) and **Per modo** (By mode) tables: QSOs, points, new multipliers, share of the total and QSOs of the last hour.
- **Proiezione a fine contest** (Projection to the end of the contest): start (the whole hour of the first QSO) and end (from the duration in the rules, if the definition gives it), average and current rate, how many QSOs at the end at the current rate and at the average rate, and an estimated score with the current multipliers (in reality they still grow: it is a cautious estimate).
- **Obiettivo** (Goal): type a number of QSOs or points; the window tells how many are missing and what rate is needed until the end, comparing it with the current one. The goal stays saved.

**Punteggio (Score).** Table per band with QSOs, points and one column for each multiplier type, then the totals, the score, the formula, (from 50 MHz up) the **Media pt** (Avg pts) columns (points per QSO, with the rules' calculation) and **Media km** (Avg km) (real average distance, without multipliers or bonus points), the dupes, the rate over the last 10 and 100 QSOs and the elapsed time.

**Bandmap e cluster (Bandmap and cluster).** The spots on the current band (by default from the last 30 minutes), on a clickable frequency ruler (chapter 11).

**Mappa (Map).** Three views, from the pane's drop-down menu: **Locatori (VHF)** (Locators (VHF)), **Zone CQ** (CQ zones), **Zone ITU** (ITU zones). The initial view depends on the contest.

- Locators: worked squares in green, circles at 250, 500, 750 and 1000 km, a line for each QSO (the longest, the ODX, in yellow), the rotator sector, the station being looked up as a small purple square, the ODX written at the bottom. Your locator must be set in Stazione.
- Zones: world map with worked zones in green and the zone of the current callsign in yellow; at the bottom «zone lavorate: n/40» (zones worked: n/40) (or n/90).

## 4. Opening a contest and Cabrillo header

### New contest

**File › Nuovo contest…** (File › New contest…) opens the contest list. In the **Cerca** (Search) box type part of the name or of the Cabrillo code. It is a table with one row per contest: **Data** (Date: the next time it is run), **Contest**, **Cabrillo / titolo EDI** (Cabrillo / EDI title: the name written in the log file), **Modi** (Modes), **Bande** (Bands), **Ore** (Hours). A click on a column title sorts, another click reverses; by default the order is by date, from today onwards, and your choice is kept. A date in normal type is the published one; **≈** means calculated from the contest's rule (e.g. «second full weekend of March»), to be confirmed; in italics are the contests for which only the month is known («giorno da fissare» (day to be set)) and, at the bottom, those for which only a past edition is known. Resting the mouse on a row shows the text of the rules. On the right you choose the scope (**Tutti** (All), **HF**, **VHF / UHF / SHF**) and the dates (**Tutte le date** (All dates), **Solo date accertate** (Confirmed dates only), **Prossimi 30 giorni** (Next 30 days)). Contests reserved for stations of another country, or in which you score no points from your country, are shown **in grey** with the reason next to the name (e.g. «in classifica solo stazioni in Germania» (only stations in Germany are ranked), «da fuori W/VE non si fanno punti» (no points from outside W/VE)); the country comes from the callsign in **Stazione** (Station). They can still be selected.

At startup the program reopens the last contest and the last log. If a contest is opened without a specified log, the file is `CODICE_AAAA.yalog`. If that log cannot be found (USB stick, network drive or cloud not ready yet) it stops and asks: **Riprova** (Try again), **Scegli il log** (Choose the log) or **Comincia un log nuovo** (Start a new log). If you start a new log, the previous one is not forgotten: when it turns up again the program offers it to you.

**Contests in stages or activity evenings.** If at startup the stage of the open log is over and another one of the same contest is in progress, or begins within 6 hours, the program opens a new log by itself with the same data and tells you. The previous log stays intact: you find it in **File › Apri log…** (File › Open log…). This does not happen with a log you opened yourself in the last 24 hours; in multi-operator, or if the dates are not certain, there is only a notice. It is turned off in **Dati e categoria** (Data and category), item **Contest a tappe** (Contests in stages).

**The basic data before you start.** Once you have chosen the contest with **Avanti** (Next) or a double-click, a form opens with the data that will go into the Cabrillo or the EDI: callsign, locator, zones, power, antenna, address, the items this contest uses in the exchange (province, section, IOTA, membership number), bands and modes, name, email, club, operators, category or EDI section. It is already filled in with the values last used in that contest, or else with the general ones; **Rimetti i dati di Impostazioni › Stazione** (Restore the data from Settings › Station) goes back to the latter. If you change the callsign (e.g. EA8/IC8XYZ) the zones are recalculated. The name of the file that will be created is shown below the locator. **Apri il contest** (Open the contest) creates the log; with **Annulla** (Cancel) the previous one stays open. Right after that, **Controlla i messaggi** (Check the messages) opens (chapter 6).

**File › Apri log…** (File › Open log…) opens an existing `.yalog` log: contest, callsign, locator and category go back to those it was made with, because they are written in the log.

When you open a contest:

- if the current mode is not among the contest's modes, the first mode of the contest is selected;
- if the band does not belong to the contest, a contest band is selected;
- the exchange fields and the log columns follow the rules;
- header data and category revert to those saved for that contest.

### The log file

The `.yalog` log is an append-only text file: every insertion, edit, deletion and QTC is a line written to disk immediately. It is named `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog` (contest, callsign, locator, date, time), for example `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` (the «/» becomes «-»): two logs of the same contest, one from home and one portable, can be told apart by name. If you correct the callsign or locator while the log is open, the file name changes too (not in multi-operator). The first line holds the basic data of the log. Logs made with earlier versions keep their name and get the data the first time you open them. If the PC shuts down, at most the QSO in progress is lost; a half-written line left after a crash is skipped on reload. **File › Apri cartella dei log** (File › Open logs folder) opens the folder.

**The same log opened twice.** If the log is already open in another copy of YA-CONTEST, on this PC or on another one on the network, here it opens **read-only**, with a red strip at the top: you can look at it and export it, but not log, correct or delete. This way serial numbers are not repeated. To write from here, close the other copy and press **Rileggi il log** (Reread the log) in the strip. Settings changed from a read-only copy are not saved either. With two copies open on different logs, each one saves only what you changed there.

**Log made with a newer version.** From 1.0 on, every log records which version of YA-CONTEST it was made with. If you open a log from a newer version, for example on a second PC that has not been updated, the program first makes a copy of it next to the log, `…_versione-1-2-0.copia-data-ora.yalog`, then says so in a yellow strip at the top with the path of the copy. You can work straight away: the data this version does not know are not shown, but when you correct a QSO or a QTC they stay in the log. There is only one copy for each log and version. If the copy fails the strip says why, and the log opens anyway. The notice appears only when the log format has really changed, not at every version; it is removed from **Impostazioni › Rete › Backup** (Settings › Network › Backup), box **Log di una versione più nuova** (Log from a newer version), but the copy is made in any case.

### Data and category of this contest

**Impostazioni › Dati e categoria di questo contest…** (Settings › Data and category of this contest…) contains the header for the Cabrillo, the EDI and the online score. At the top, **Stazione in questo contest** (Station in this contest): callsign and locator used only in this contest (by default the general ones from **Impostazioni › Stazione** (Settings › Station); for example a special callsign or a portable locator). In the radio strip, before the frequency, the callsign and locator of the open contest are shown. These are the same data as in the form that opens before a new contest, and they **belong to the open log**: changing them does not affect the other logs. Those that match the general ones follow **Impostazioni › Stazione** if you change it.

If the watts exceed the limit of the chosen category the window says so: «⚠ 1000 W superano il limite della categoria LOW (100 W): correggi la categoria o i watt, se è un errore.» (⚠ 1000 W exceed the limit of the category LOW (100 W): correct the category or the watts, if it is a mistake.) It is only a warning. If you change power, zone or province when there are already QSOs, another notice says how many still have the previous exchange: the log does not change by itself.

| Box | What it does |
|---|---|
| Nome, Email, Club (Name, Email, Club) | log header |
| Operatori (multi-op) (Operators) | operators' callsigns |
| Operatore (Operator) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (Assistance) | NON-ASSISTED, ASSISTED (if you use cluster, RBN or skimmer) |
| Banda (Band) | ALL or a single band (also VHF/UHF/SHF, e.g. 20M, 2M, 432) |
| Potenza (Power) | HIGH, LOW, QRP (the limits are in the rules) |
| Modo (Mode) | MIXED, CW, SSB, RTTY, DIGI, FM; in single-mode contests the contest's mode applies anyway |
| Trasmettitori (Transmitters) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (Station) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (Time) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (only if the rules provide for them) |
| Progressivo (Serial number) | read-only: single, or from 001 on each band, depending on the contest and the category |
| Controllo della categoria (Category check) | **Prima dell'invio controlla i QSO fuori dalla categoria** (Before sending, check the QSOs outside the category): on by default, applies to all contests. On, the claimed score in the Cabrillo is that of your category; off, that of the whole log (chapter 14) |
| Promemoria d'invio (Sending reminder) | **All'avvio ricordami i log ancora da mandare** (At startup remind me of the logs still to be sent): on by default, applies to all contests (chapter 14) |
| Contest a tappe (Contests in stages) | **All'avvio apri un log nuovo se ne comincia un'altra** (At startup open a new log if another stage is beginning): on by default, applies to all contests in stages or activity evenings |

The category is also used by multi-operator to choose the transmission rules (chapter 12). With the **CLASSIC** overlay (CQ WW and CQ WPX) the program also calculates the Classic score by itself, next to the normal one (chapter 5, *Operating hours and breaks*); without the word CLASSIC in the category it does not calculate it. The Cabrillo carries the category you chose. In IOTA an already saved DXPEDITION value is kept.

**Station log.** **File › Log di stazione** (File › Station log) opens the everyday log, outside contests: a single file, `STATION_log.yalog`, which never ends. It has no score, multipliers or dupes. You enter callsign, reports, name, QTH and notes; below the fields you read «Mai collegato» (Never worked) or how many times and when you have already worked that station.

**File › Copia questo contest nel log di stazione** (File › Copy this contest to the station log) adds the QSOs of the open contest, skipping those already there.

## 5. Logging QSOs

### The callsign field and the exchange

Type the callsign: everything is converted to upper case automatically. From 3 characters on, three lines appear below the fields:

1. country, continent, CQ zone, distance in km and azimuth;
2. **DOPPIO su questa banda** (DUPE on this band) (grey), or **Nuovo moltiplicatore: …** (New multiplier: …), or **Nuovo · n punti** (New · n points). The callsign is coloured as in N1MM: **green** if it is worth at least two different multipliers (e.g. CQ zone and country), **red** if it is worth one, struck through if it is a dupe;
3. with QRZ.com active, name, city, locator, QSL manager and LoTW (chapter 13).

The exchange fields change according to the contest and, if the rules require it, according to the callsign (e.g. W/VE or DX). In the entry line, after the callsign, comes first what you send: **RST tx** (it can be changed, for example in a mixed CW/SSB QSO) and in bold the **number** and the other data sent when the contest requires them; then what you receive (**RST rx**, number, locator, multiplier). The RST field is filled in automatically with 599 (59 in phone) and follows mode changes: going from CW to SSB 599 becomes 59 and vice versa (a report you typed yourself, other than 59/599, stays). The program proposes the already known exchange, in this order: the **log of this contest** (the most recent QSO with the station), the **call history** and, for the CQ and ITU zones, **cty.dat**. If you correct the zone, your value is kept. For stations on the move (/M, /MM, /AM, /R) the position is not proposed again from the log. In the IARU HF the society stations send their abbreviation (DARC, R1…): the field accepts it instead of the ITU zone, and for DA0HQ and the like no zone is proposed. A value proposed by the program (log, call history, zone, IOTA, locator) is **grey and italic** until you confirm it with Space, Tab or Enter in the field, or type it again: this way you can tell what you heard from what the program expects. Logging is not blocked; if you change the callsign, an unconfirmed value is updated or removed.

**Moving between fields.** Space or Tab: next field, going through all of them: callsign, RST tx, RST rx, number, locator. Shift+Tab: previous field. In the two reports the second digit is already selected: with `2` 59 becomes 52. If you prefer to go straight to the number, in **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Settings › Radio, keyer and audio… › Enter key) turn on **Con Spazio: Salta i rapporti già scritti** (With Space: Skip the reports already filled in); Tab always goes through all the fields.

**Changing the report.** From any field **Alt+V** goes to the received report and **Alt+Shift+V** to the sent one, with the second digit already selected; Enter, Space or Tab take you back to where you were. At the end of the report you can type **s** (scatter), **a** (aurora) or **m** (multipath): `59s`.

**Changing station.** If you choose another station (a spot, a callsign in the received text or in the check partial) the line is cleared and starts afresh; if you are only correcting the callsign the exchange already typed stays. A complete QSO not yet logged is not lost with a click: the first time «⚠ QSO con … completo ma non registrato» (⚠ QSO with … complete but not logged) appears, and only by repeating the same command within 5 seconds do you leave it.

**Cut numbers.** With **Numeri abbreviati** (Cut numbers) on (the default, chapter 15) in the serial number you can type N = 9, T or O = 0, A = 1: «1TN» becomes 109 as you type. The log records the digits.

### Free entry: the whole QSO on one line

If you prefer to type everything on one line, as in TACLog, turn on **Scrittura libera** (Free entry) in **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Settings › Radio, keyer and audio… › Enter key) (it is off by default). In the callsign field type the pieces in any order, separated by a space: `IK1ABC JN45OM 59R 014`. Below you read where each one goes: in orange the doubtful ones, in red those not understood.

- **Space** separates the pieces; **Tab** puts them in the fields and moves there; **Enter** puts each piece in its field and the QSO goes on as usual.
- A piece not understood stays on the line and the QSO is not logged, not even with Ctrl+Enter. To correct it, type the piece again.
- If a piece is doubtful, a second Enter is needed to log.

| Type | It means |
|---|---|
| `59R` | received report 59 |
| `59SR`, `59AR`, `59MR` | received report, via scatter, aurora or multipath |
| `59SS`, `59AS`, `59MS` | sent report, via scatter, aurora or multipath |
| `59S` | received report, via scatter; below 5 GHz it is doubtful, because it may mean «sent» |
| `45` | the number; if it is the report type `45R` |

### Enter: ESM or CT/QARTest style

It is chosen in **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Settings › Radio, keyer and audio… › Enter key). The default is ESM.

To turn it on and off while operating there is the **ESM** button next to RUN: green = on. With ESM on, the F buttons that will be sent at the next Enter have a border. It works in CW, RTTY and phone.

**From RUN to S&P by itself** (HF only; it is turned off with **Run/S&P automatico** (Automatic Run/S&P), chapter 15). F1 switches to RUN and remembers the CQ frequency, one per band. If you turn the VFO by more than 300 Hz in CW and RTTY, or 1 kHz in phone, it switches to S&P; split does not count. **Ctrl+Q**, or a click on the **CQ** mark in the band map, goes back to the CQ frequency and mode, in RUN. If you change it yourself, with the button or with Alt+U, you decide until you press F1 again. If the frequency changes, the automatic CQ stops.

**ESM (as in N1MM)**, in RUN:

| Situation | Enter does |
|---|---|
| callsign field empty | F1 (CQ) |
| dupe callsign | like the others: often whoever calls again does not have you in their log. With **Lavora i doppi in RUN** (Work dupes in RUN) off (chapter 15): the key with «QSO B4» (default F7) |
| incomplete exchange | F5 + F2 (his callsign and exchange) and focus to the next field |
| you have already answered that callsign and the cursor is on the exchange, still empty | F8 (AGN): asks for a repeat |
| as above, but in a contest with the locator only the locator, or only the number, is missing | «LOC?», or the key that has «NR?» in its text or label (default F9): asks only for what is missing |
| complete exchange | F3 (TU) and logs the QSO |
| exchange complete, but you corrected the callsign after answering | F5 + F3 (correct callsign and TU) and logs the QSO |
| you have typed another station over the previous one | F5 + F2 to the new station; the exchange of the first one is cleared |

In S&P:

| Situation | Enter does |
|---|---|
| callsign field empty | nothing |
| cursor on the callsign | F4 (my callsign), every time you press it; the cursor stays there |
| cursor in the exchange, still incomplete | F4 (my callsign) |
| cursor in the exchange, complete (even if only proposed) | F2 (exchange) and logs |
| Ctrl+Enter with the exchange complete | F2 (exchange) and logs, from any field |

When the station answers you, go to the exchange with Space or Tab. So after an answer you move on only if you decide to, and an exchange proposed by the program does not log anything by itself.

**VFO turned in S&P** (HF only). If you move away from a station typed but not yet called, the callsign is removed from the field, so you do not log a station on another one's frequency. It stays in the band map, where it was, with a faint «non chiamata» (not called) mark. If you have already typed the exchange nothing is touched. It is turned off with **Cambio di stazione in S&P** (Changing station in S&P) (chapter 15).

**When the QSO goes into the log.** The QSO is logged when the message that closes it really goes out. If it does not (radio or port disconnected, PTT not ready, transmission not allowed, Esc before it starts) the fields stay filled and you read «⚠ … non registrato, il messaggio non è partito» (⚠ … not logged, the message was not sent): press Enter again, or **Ctrl+Enter** to log anyway. With Esc when the message is already on the air the QSO is in the log, and the program says so. If there is nothing to transmit it is logged at once.

In phone F5 + F2 are two voice messages one after the other, with PTT keyed.

**LOC? and NR?** In phone, if the message has no WAV file or no key is called «NR?», nothing is transmitted and a notice tells you to ask by voice: «Manca il numero: chiedilo a voce» (Still missing the number: ask for it by voice). To have the program ask for it, choose a WAV file and write `NR?` in its label. In CW and RTTY, AGN is sent if the «LOC?» message is empty or if no key has «NR?». To always get AGN turn off **Manca un pezzo** (One piece missing) (chapter 15).

**CT/QARTest style**: Enter logs the QSO when the exchange is complete; Ins = his callsign and exchange; + (the one on the numeric keypad too) = F3 (TU) and logs. If a field is missing: «⚠ manca …: QSO non registrato» (⚠ … missing: QSO not logged).

The **Ins** key sends «his callsign + exchange» in ESM mode too.

**«NR?» after logging.** With the callsign field empty, F2, Ins and the other messages with the serial number repeat the exchange of the last QSO you logged, with its number (F1 and F3 do not). In phone the bottom bar shows you the number to repeat by voice: «Ripeto 123 a …» (Repeating 123 to …).

### Callsigns on hold (Alt+A)

You are in RUN and two stations call you: type the first callsign and press **Alt+A** (or **Modifica › Metti in attesa il nominativo scritto** (Edit › Put the typed callsign on hold)). The callsign goes to the «In attesa» (On hold) line, the field is freed and you work the other one. Once the QSO is logged, the first one on hold goes **by itself into the field**: nothing is transmitted, you answer with Enter. It works in CW, SSB and RTTY; in CW and RTTY you can also **Ctrl + click** the callsign in the received text.

- **Click** on a callsign on hold: into the field now; **right-click**: removed. The colours are those of the band map.
- Stations already worked go in with a warning; with **Lavora i doppi in RUN** (Work dupes in RUN) off (chapter 15) they do not go in.
- If you have already typed that station's exchange, the callsign stays in the field.
- The line is emptied if you change mode, if you move by more than 1 kHz or if you switch to S&P.

**A single message.** In RTTY, with someone on hold, the Enter that closes the QSO sends instead of F3 a single message that also calls the next one: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. In CW this happens only if you turn on **Nominativi in attesa in CW** (Callsigns on hold in CW) (chapter 15): `DL1ABC TU NOW OK2XYZ 5NN 124`. In phone never.

**Half-finished QSOs on VHF.** From 50 MHz up, if you have already answered a station or copied something and the signal disappears, **Alt+A** puts it among the **Da finire** (To finish) QSOs, under the fields. In S&P it always goes there. The number becomes free again: if the station calls back it will get a new one.

- **Click** on a callsign: frequency, mode and what you had copied go back to their place, even the pieces the program had not understood.
- **Right-click**: **Gira l'antenna a …°** (Turn the antenna to …°), in the direction of that moment, or **Togli dall'elenco** (Remove from the list). The antenna turns only from here.
- Six of them are shown; the others are in **altri … ▾** (… more ▾).
- The list stays even if you close the program. The station leaves it when you log the QSO on that band, even with the callsign corrected; if you undo that logging it goes back to the list, as long as the log stays open. In a group in the IAC each operator sees their own.

### Checks before logging

Before logging, the program checks the fields:

| Field | Check |
|---|---|
| Locator | 6 characters (or 8; 4 where the rules allow it), valid |
| 4-character square | if the contest wants the square, valid (e.g. JN61); if it wants 6 characters the QSO is logged only with Ctrl+Enter and is worth 0 points until you complete it. On 50 MHz, for stations outside Region 1, 4 are enough |
| Serial number | digits only, at most 5 |
| CQ zone | 1–40 |
| ITU zone | 1–90 (in the IARU HF also the abbreviation of a society) |
| Field with list | the value is in the allowed list (provinces, states, sections…) |

In the UBA contests (UBA DX, PSK63, Spring, ON Contest) a **UBA section that is not in the list** does not block: the QSO is logged as written and under the fields appears «⚠ sezione … non in elenco — accettata come scritta» (section … not in list — accepted as written); the QSO also ends up among the QSOs to review (File › Verifica del regolamento (Rules check)). «XXX» (non-members) is in the list: no warning, but in the UBA DX it does not count as a multiplier. Belgian special callsigns (OR, OS, OQ, OP0…) count as a separate prefix, calculated as in the WPX (OR50UBA → OR50, OS0S → OS0).

The same applies to states, provinces and sections in the ARRL contests (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day and in the QSO parties: an abbreviation outside the list is logged as written, with the warning, but **does not give the multiplier** until you correct it. Abbreviations that mean the same place count as one: PQ and QC, PEI and PE, NWT and NT, and almost everywhere NL and NF.

If a field is not valid, the QSO is not logged: the message says what is wrong and the focus goes to the field. **Ctrl+Enter** logs anyway.

If the **exchange is incomplete**, Ctrl+Enter opens the «QSO incompleto» (Incomplete QSO) window: it says what is missing and that this way the QSO is worth 0 points. **Salvalo lo stesso (S)** (Save it anyway (S)) puts it in the log with «(da completare)» (to be completed), **Non salvarlo (N)** (Do not save it (N)) drops it, Esc goes back to the fields. In **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Settings › Radio, keyer and audio… › Incomplete QSO) you can choose **Salva e consuma il numero** (Save and use up the number): it is saved at once, without questions. In neither case is anything transmitted. A QSO to be completed does not make the good one made afterwards a dupe; when you complete it, it gets its points back.

**Doubtful callsign.** If the callsign is not in the databases and there is a similar one, as soon as you stop typing (or leave the field) «… non è nel database; forse …» (… is not in the database; maybe …) appears under the fields. It is only a warning: it does not stop Enter.

**Unknown country and portables.** Under the fields «paese sconosciuto: controlla il nominativo» (unknown country: check the callsign) may also appear, when cty.dat does not recognise it, and «già collegato come IK1ABC alle 12:34» (already worked as IK1ABC at 12:34), when the station is already in the log with or without /P, /QRP, /M or /A. They are turned off in **Tasto Invio** (Enter key) (chapter 15).

Then there are the **soft warnings**, which ask for a second Enter:

- locator different from the one known for that callsign (outside VHF contests; in VHF see below);
- serial number much higher than those received in the last two hours (at least 10 QSOs are needed);
- frequency outside every band («… kHz è fuori da ogni banda: nel log andrebbe nei …» (… kHz is outside every band: in the log it would go under …)).
- impossible report (e.g. 95);
- callsign left half-typed (e.g. «IK8?»);

- IOTA: reference that does not exist in the list, of a DXCC country other than the callsign's, or different from the one known for that callsign (from the log, the call history, a cluster spot or the country).

At the first Enter the warning appears (in yellow, with «Invio di nuovo per registrare» (Enter again to log)); at the second Enter the QSO is logged.

**VHF contests: locator to confirm.** In contests with a locator exchange (from 50 MHz up), if the received locator does not match the one of the previous QSO with the same station in this log, of the call history or of the databases (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), a small question appears before logging, for example «JN61FW atteso (call history): registro JN61FX?» (JN61FW expected (call history): log JN61FX?). **Enter** = Yes, the QSO is logged with the written locator; **Esc** = No, you go back to the locator field to correct it. If the station is known in several squares and the written locator is one of them, it asks nothing. Unusual distances are not flagged during operation, only in the rules check.

**Locator and country.** If no stations of that country are known in that square, under the fields you see for example «JN41: qui non si conoscono stazioni DL» (JN41: no DL stations are known here). It does not stop Enter; in Moon contests it is not there.

**Locator never heard.** If you log with the locator still in grey, that is, proposed by the program, the QSO stays marked «(loc. non confermato)» (loc. not confirmed). To confirm it, move through the field with Space, Tab or Enter before logging; afterwards, use **Locatore confermato** (Locator confirmed) (Ctrl+right click on the QSO) or remove the mark in **Modifica QSO** (Edit QSO). The mark stays in your log: it does not go into the files to send.

### IOTA: group and multiplier in the other mode

In contests with the IOTA field (RSGB IOTA):

- when the field has a reference, the first line under the fields shows **reference · group name** (e.g. «EU-017 · Eolie (Aeolian) Islands»); the IOTA list must be in the `dati` folder (chapter 2);
- once the callsign is typed, the empty IOTA field fills itself with the expected reference: first the one in the contest log, then the call history, then the last cluster spot with the reference in the comment, finally the DXCC country if it matches a single IOTA group (e.g. G = EU-005). If you correct it, yours stays;
- warnings in yellow: non-existent reference, of another DXCC country, different from the expected one;
- in contests where the same multiplier counts by band **and by mode** (IOTA: CW and SSB), if the reference is worked in one mode and not in the other you see for example «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 worked in CW on 20 m, missing in SSB): it is the moment to ask for a QSY to phone, or to remember it when the station moves to SSB.

### Commands in the callsign field

Type and press Enter:

| Type | What happens |
|---|---|
| a frequency in kHz (e.g. `14025.3`) | QSY to that frequency |
| a frequency below 1000 (e.g. `025.3`) | QSY within the same band: the current MHz are kept |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | mode change |

### Dupes, multipliers and score

The score is recalculated automatically at every QSO, edit or deletion. Dupes stay in the log with «(dupe)» and count zero.

**/MM stations in the CQ WW (CW, SSB and RTTY).** Maritime mobiles have no country: they count only as a zone multiplier, never as a country, without warnings. The zone is the one you receive (the home callsign's zone is not proposed and it is not compared with cty.dat); points are counted from the continent of that zone (I2XYZ/MM in zone 15 is worth 1 point for an Italian, not zero as the same country). Zones straddling two continents (20, 28, 40) and an /MM without a zone count as another continent. In the WPX /MM does not change the prefix. The sent serial number is the highest already sent + 1, so it is not repeated after a deletion. Single or from 001 on each band is decided by the contest rules (IARU R1 VHF/UHF/µW and almost all VHF contests scored by km: per band; Field Day di Ferragosto: single). In some contests it depends on the **category**: in the CQ WPX multi-two and multi-multi, in the ARI DX and Russian DX multi-multi, in the OK-OM DX multi-two and in the Trans-Tasman multi-multi it starts again from 001 on each band, in the other categories it is single. The choice can be read in **Impostazioni › Dati e categoria di questo contest** (Settings › Data and category of this contest), row «Progressivo» (Serial number).

### Correcting the log

| Action | How |
|---|---|
| Edit a QSO | double-click on the row, or **Modifica › Modifica QSO selezionato (o l'ultimo)** (Edit › Edit selected QSO (or the last one)) |
| Delete a QSO | Del on the row, or **Modifica › Cancella QSO selezionato** (Edit › Delete selected QSO); the program asks for confirmation |
| Undo the last change | **Ctrl+Shift+Z**, or **Modifica › Annulla ultima modifica al log** (Edit › Undo last log change) |
| Clear the entry line | **Alt+W** |
| Give a callsign the right country | Ctrl+right click on the QSO in the log, **… è di…** (… is from…) |

**Before deleting** a window says which QSO it is and what you lose (multipliers and points): **Cancella (C)** (Delete (C)), **Non contare, X-QSO (N)** (Do not count, X-QSO (N)), **Annulla (A)** (Cancel (A)). Enter and Esc cancel. The question is turned off in **Modifica › Chiedi prima di cancellare** (Edit › Ask before deleting).

The **Modifica QSO** (Edit QSO) window:

| Box | What it does |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (UTC time (yyyy-mm-dd hh:mm:ss)) | QSO time |
| Frequenza (Frequency) | in kHz (14025.0) or in MHz (14.025); the band is recalculated from the frequency |
| Modo (Mode) | QSO mode; going from CW to SSB the default reports 599 become 59, and vice versa, in the sent exchange too |
| Nominativo (Callsign) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Received: RST, Received: Locator, …) | one box for each item of the contest exchange (like the separate ADIF fields: RST_RCVD, SRX, GRIDSQUARE…); if the QSO has extra values, **Ricevuto: altro** (Received: other) appears |
| RST inviato (RST sent) | if you change it and do not touch the sent exchange, the exchange is updated too (RST_SENT in the ADIF) |
| Progressivo inviato (Sent serial number) | if you change the number and do not touch the sent exchange, the exchange is updated too |
| Scambio inviato (Sent exchange) | as it appears in the Cabrillo (e.g. 599 015) |
| Trasmettitore (Transmitter) | only in categories with two signals: who made the QSO, TX1 or TX2 (run or mult); it is the last column of the Cabrillo |
| Registrato col CAT perso (Logged with CAT lost) | only in those QSOs: remove the mark after checking band and frequency |
| Locatore non confermato (Locator not confirmed) | only in those QSOs: remove the mark if you really heard it; if you change the locator it goes away by itself |

A copy is edited: the QSO in the log changes only with OK. If the time, the frequency or the serial number are not valid the window stays open and says what is wrong; an impossible value (zone 82, a province that does not exist) can be kept with **Salva lo stesso** (Save anyway). Undo applies to insertions, edits and deletions made since the log was opened; a series of QTCs saved together is removed in one go, and so is an import. In multi-operator it undoes only what you did on this PC, and it reaches the other positions too. **Non contare (X-QSO)** (Do not count): the checkbox in the edit window (right-click on the row), or the item in the Modifica menu, keeps the QSO in the log with 0 points and no multipliers; the row shows «(non conta)» and in the Cabrillo it is written as `X-QSO:`, so the other station does not become «not in log». The station can be worked again. `X-QSO:` lines of an imported Cabrillo do not count either. In EDI files it is written as an `ERROR` line: 0 points, the time and the number you sent are kept.

**This callsign is from…** If cty.dat gives a station the wrong country (an expedition, a special callsign), right-click on the spot and **… è di…** (… is from…), or Ctrl+right click on the QSO in the log: search for the country and, if needed, enter the CQ and ITU zones. It also applies with /P, /M and /QRP, for all contests; points and multipliers are recalculated at once. With **Togli l'eccezione** (Remove the exception) it goes back to what cty.dat says.

### Operating hours and breaks (Ctrl+O)

Many rules limit the operating hours of the single operator: CQ WPX 36 hours out of 48, WAE 36 out of 48, ARRL 10 m 36 out of 48, Sweepstakes 24 out of 30 (all stations), ARRL RTTY Roundup 24 out of 30 with at most two breaks, NAQP 10 out of 12, IOTA 12 out of 24 in the 12-hour category, CQ WW and WPX «Classic» 24 out of 48, VHF «6 hours» in at most two periods. CQ WW, ARRL DX and IARU HF have no limits. **Visualizza › Ore di attività e pause** (View › Operating hours and breaks) (Ctrl+O) shows, for the category chosen in *Dati e categoria di questo contest* (Data and category of this contest):

- the rules: maximum hours, minimum break, maximum number of breaks or periods, the 10-minute rule and band changes per hour in multi categories, with the source in the rules (limits not yet confirmed are marked as provisional);
- in large print the hours used, those left (green, orange below 30 minutes, red when they are over), the break in progress and how much break you still have to take to reach the end;
- the contest timeline: activity in blue, valid breaks in green, gaps too short (which count as activity) in orange, declared breaks above the bar, «now» in red;
- the list of stretches without QSOs, with those that count as a break and those that do not;
- the tips: at what time the hours run out if you operate without stopping, how many breaks are left, the hours of the day with the fewest QSOs so far (the best ones to stop).

**How they are counted.** As log checkers do, every minute with at least one QSO (or one QTC in the WAE) is activity; a series of minutes without QSOs is a valid break only if it reaches the minimum length, otherwise it counts as activity. Between two QSOs, therefore, leave one minute more than the minimum: for a 60-minute break, after a QSO at 12:00 the next one at 13:01 or later (12:00 → 13:00 leaves only 59 free minutes). The time before the first QSO and after the last one is a break; in the Stew Perry those minutes also count as activity if the gap is shorter than 30 minutes. In the ARRL RTTY Roundup only the two longest breaks count. If you exceed the limit, the program tells you from what time and how many QSOs risk not counting (many rules count only the first hours). It is only a warning, except in the 6-hour VHF categories (see below): you can keep logging and the extra QSOs stay in the log and in the score (also in the Sweepstakes, 24 hours out of 30): the log checker decides.

**6-hour VHF categories** (Trofeo ARI 59 and 60, Marconi 59, IARU 6H and similar). The count starts from the first QSO and is not a choice: the first long enough break counts, measured from one QSO to the next. Here the QSOs made after the 6 hours stay in the log but are worth 0 points. In the Marconi the 6 hours are consecutive, breaks included. Where the hours are counted band by band (Trofeo ARI, Marconi, IARU 6H), the window and the warnings also count each band on its own: the window shows the band in use, or that of the last QSO, and says which one. In the rules check the band comes before the line, e.g. «2 m: …».

**Classic score.** If the category has the CLASSIC overlay (CQ WW, CQ WPX), under the score appears «Classic (prime 24 h di attività)» (Classic (first 24 h of activity)) with the score of only the first 24 hours of activity, counted as above with breaks of at least 60 minutes: the rules say that, if the log has more, only the first 24 count. If you have exceeded them, the row says from what time the QSOs do not count for the Classic; the normal score stays that of the whole log. The same row is in the summary and in the rules check.

**FT4 Field Day, 12-hour categories.** Under “Time” choose 12-HOURS: the program itself counts the 12 UTC clock hours with the most points, even if not consecutive; next to the score you read for example “(12/20 h)”.

**Declared breaks.** «Inizio pausa» (Start break) and «Fine pausa» (End break) mark the break you are taking; «Aggiungi pausa…» (Add break…) writes one by hand (`gg/mm hh:mm - gg/mm hh:mm`, or just `hh:mm - hh:mm`, with a note after the semicolon). The program tells you whether it is valid, too short or has a QSO inside it. What always counts is the minutes without QSOs in the log: declaring the break serves to keep track of it. The start of the contest is taken from the rules and from the first QSO; with «Cambia inizio…» (Change start…) you choose it yourself. In contests in rounds or activity evenings the start written by hand applies only to its own round, the one on that day with the closest time: the other bands and the other evenings keep their own times. **Test QSOs.** At the start time, if the log holds a few QSOs (30 at most) made in the previous three hours, the program asks whether to archive them and start again from 001; a full copy of the log stays in the log folder, in a `.prova-….yalog` file. The window does not take the focus, so you can keep typing. If the rules do not give the time, the question appears only after you choose it with «Cambia inizio…».

**Break in progress.** In contests with a limit of hours, after 10 minutes without QSOs you see next to the clock for example «Pausa 0:42, valida alle 04:01» (Break 0:42, valid at 04:01); when it counts it becomes «già valida» (already valid). If you resume in the last 20 minutes before it counts, and you need that break, the program warns you and the command does not go out: repeat it to resume, Esc to stay on the break. If you are already calling it asks nothing.

**Times on the band.** If your category has the 10-minute rule or a maximum number of changes per hour, next to the clock you read «20 m: libero alle 14:13» (20 m: free at 14:13) and «cambi 9/10» (changes 9/10): this also applies to single operators (for example in the EUHFC, where a mode change counts too). In orange you are at the limit, in red a QSO now is against the rules; if you move too soon a warning says why. With a single PC transmission is not blocked; with several networked positions it is, except for the microphone (chapter 12, **TX VIETATO** (TX NOT ALLOWED)).

The two counts and their warnings are turned off in the operating hours window (Ctrl+O).

**CQ Bande Basse Italia, 160 m.** The rules allow at most 10 minutes from the first QSO on 160, then a 10-minute break; a QSO on another band closes the session. Next to the clock there is the countdown (“160 m: until 18:42” or “160 m: break until 18:53”), with a warning 2 minutes before the end. A QSO during the break can be logged, but the program warns you; it also tells you if you move to 160 m before the break is over. The MDXC number received goes in the third field: it is worth 10 points (20 for IQ and IY).

When 30 and 10 minutes of activity are left, and when they run out, a warning appears in the bottom bar (it can be turned off in the same window).

**PC kept awake.** During the contest, with the log open, the PC does not go to sleep and the screen stays on; when the contest is over, or the program is closed, everything goes back to how it was. It is on by default and is turned off in this window. On Linux it needs `systemd-inhibit`, on Mac `caffeinate`, usually already present; on Linux and Mac it has not been tested yet.

**Clock.** At startup and then every hour the program asks an NTP server for the time (pool.ntp.org, then time.google.com) and warns if the PC clock is off by more than 2 seconds, saying by how much: synchronise the time in the operating system, preferably before the contest, because QSO times come from the PC. The PC time is not changed. The check can be turned off, or repeated at once, in the operating hours window; if there is no network or UDP port 123 is closed the program says so once: compare the time by hand.

### Rules check and QSOs to review

**File › Verifica del regolamento** (File › Rules check) checks the log before submission: category, power sent in the exchange above the category maximum (ARRL DX from outside W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Power sent 1000 W, category LOW (max 100 W))), QSOs not allowed or out of segment, operating hours and breaks, Classic score if declared, 10-minute rule and band changes (counted per transmitter, and also per mode where the rules say so), serial numbers that do not increase, where and when to send the log. Below is the list of **QSO da rivedere** (QSOs to review), one per row with the reason:

- callsign not in MASTER.SCP (for /P, /MM and similar the home callsign also counts): «unico, non in MASTER.SCP» (unique, not in MASTER.SCP) if you worked it only once, otherwise how many times;
- without MASTER.SCP loaded, all unique callsigns;
- CQ or ITU zone different from the expected one: from the call history, or from cty.dat in countries with a single zone (for USA, Canada, Asiatic Russia, Australia, Brazil and the other countries with several zones only from the call history). The CQ WW /MM stations are not compared.
- VHF contests (not the Moon ones): distance beyond the plausible maximum for the band and the mode, «spesso un locatore copiato male» (often a miscopied locator). Maximums in phone and CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 and 9 cm 1000, 6 and 3 cm 900, 24 GHz 600, millimetre waves 400–200; with FT8/FT4 and meteor scatter (MSK144, JT6M, FSK441) a little more (2 m: 2500 and 2400 km). 6 m (Es, F2) is not checked.
- ARRL 160 m: ARRL/RAC section that does not match the callsign's area (e.g. W1ABC sending STX; KH6 = PAC, KL7 = AK, KP4 = PR or VI, VE3 = ONE/ONN/ONS/GH). During the QSO the same warning appears under the fields («— accettata come scritta» (accepted as written)) and the QSO is logged as it is: in the USA you can operate outside your own area, the portable «W1ABC/5» counts for area 5.
- value accepted outside the list (e.g. «sezione QQQ non in elenco» (section QQQ not in list), or an SP DX RTTY powiat that is not in the official list);
- QSO logged with CAT lost: «controlla banda e frequenza» (check band and frequency);
- QSO made in multi-operator while the rule did not allow transmitting: «controlla i cambi di banda» (check the band changes) (chapter 12);
- mode not included in the contest: 0 points;
- band, or mode on that band, not allowed by the rules;
- QSOs to be completed, with what is missing, and QSOs made after the end of the contest;
- locator not confirmed, and locator that does not match the country;
- impossible report and incomplete callsign;
- unknown country, and same station worked with and without /P, /QRP, /M or /A;
- zone, province, section, island or locator different from those the same station sent in the other QSOs: “Zone 04, in the other QSOs 05”;
- callsign worked only once and almost the same as one worked several times: “similar to K5ZD, worked 3 times”.

**ARRL 10 m, mixed exchange.** W/VE and XE (also KH6 and KL7) send state or province, DX stations a serial number. If a DX station sends an abbreviation or a W/VE/XE sends a number, the QSO is logged as written, with a warning under the fields («… — accettato come scritto» (… — accepted as written)) that does not block; the rules check says how many there are. The QSO is worth its points; a number instead of the state gives no multiplier, while for a DX station the multiplier comes from the callsign anyway.

**WAE QTCs.** The rules check and the Cabrillo checks also say if a QTC you sent is different from the QSO as it is now in the log («mandato «0648 DL1ABC 12», nel log adesso «0648 DL1ABD 12»» (sent «0648 DL1ABC 12», now in the log «0648 DL1ABD 12»)), or if that QSO is no longer there. In the file the QTC stays as it was really sent.

**Double-click** on a row opens **Modifica QSO** (Edit QSO); after OK the list updates. Correct callsigns stay as they are: the list is for re-checking them, it removes nothing.

In the WAE the list of **QTC da rivedere** (QTCs to review) follows, one row per series: time outside the contest period; callsign of a received row that is not in MASTER.SCP (if loaded); incomplete series (fewer rows than declared in «n/m») or row without time, callsign or number; numbering of your own series skipped, repeated or backwards, and series from the same station received twice; more than 10 QTCs with the same station; QSO reported to the station itself; QTC in the direction not allowed (EU-EU, or DX-DX in CW/SSB).

## 6. F1–F12 macros

The F1–F12 keys (or the buttons to the right of the entry line) send the macro of the current mode: CW, RTTY (also PSK and the other digital modes) or the voice message in SSB, FM and AM. The button shows the macro's label.

**Right-click on a button**: a small window opens with that key's message, in the mode and set in use; **Tutte le macro…** (All macros…) opens the full window.

**Different messages in S&P.** Each key can have its own message for S&P, in CW, RTTY and phone. It is optional: if it is empty, in S&P the RUN one is used, and by default they are all empty. To write it switch to S&P and right-click on the button: **Messaggio di RUN…** (RUN message…) opens the RUN one, **Togli la versione S&P** (Remove the S&P version) goes back to the common message. Buttons with an S&P message are in *italics*. If F1 in S&P has a message without «CQ» (for example `QRL?`) it does not switch to RUN. The QTC messages are a single set.

### Default macros

| Key | CW | RTTY | SSB (label) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Exchange) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (My call) |
| F5 | `!` | `!` | Suo call (His call) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** is a message without a key: ESM sends it when only the locator is missing. In CW and RTTY it is written in **Controlla i messaggi** (Check the messages) (see below) or in the message window, row **ESM: manca il locatore** (ESM: locator missing); in phone it is a WAV file, which is chosen there.

### Check the messages

Every time you start a new contest, after the basic data, **Controlla i messaggi** (Check the messages) opens. There is a tab for each mode of the contest: on the left how each message is written, on the right how it will go on the air, with an example callsign. Nothing is transmitted here.

- Problems are marked with ⚠: CQ empty or without your callsign, exchange empty or missing, command in braces not recognised, WAV file that is no longer there.
- In CW and RTTY correct the text there; in phone **▶** plays the file, without PTT.
- In contests with the locator the last row, **ESM**, is the «LOC?» message.
- **Vanno bene, comincia** (They are fine, start) (also Enter) saves; **Tutte le macro…** (All macros…) opens the full window; **Chiudi senza cambiare** (Close without changing) leaves everything as it was.

### Variables

| Variable | Becomes |
|---|---|
| `*` or `{MYCALL}` | your callsign |
| `!` or `{CALL}` | the callsign in the field |
| `#` or `{NR}` | the serial number to send (3 digits) |
| `{EXCH}` | the exchange to send according to the contest; the report is the one in the **RST tx** box |
| `{LOC}` | your locator |
| `{WIPE}` | does not transmit: clears the entry line |
| `{SPOT}` | does not transmit: sends to the cluster the spot of the callsign in the field on the current frequency |
| `{LOG}` | logs the QSO after the message, in CW, RTTY and phone. With an incomplete exchange it does not transmit and warns you; with an empty callsign field it only sends the message |
| `<` and `>` (CW only) | speed +2 or −2 WPM from that point; at the end of the message it returns to the speed chosen with PgUp / PgDn, even if you have changed it in the meantime |
| `{CR}` (RTTY only) | new line at that point |

In CW 599 always becomes 5NN; in the serial number zeros and nines are cut according to **Numeri tagliati in CW** (Cut numbers in CW) (chapter 15). Zones and the other fields always stay in digits: in the CQ WW «5NN 15» is sent, even when the serial number of the QSO is the same number as the zone. In the ARRL DX from outside W/VE the power is sent exactly as you write it in *Potenza (W)* (Power (W)) of the station data («5NN 100», «5NN 1000»): no automatic 1K or KW and no cut numbers; if you prefer «KW» or «1TT» write them in the macros.

The default macros have no `{LOG}`: to use it, write it at the end of the closing message, for example F3 = `TU * {LOG}`. With ESM on the QSO is still logged only once.

### Automatic new line in RTTY

In the RTTY section of the macro window there is **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Automatic new line — New line before and after each RTTY macro (recommended)), on by default. Each macro starts on a new line and ends with a new line, as in MMTTY and contest programs: the receiving station sees each over on its own line. When off, only the text followed by a space is transmitted.

### Importing N1MM macros

**File › Importa › Macro N1MM (.mc)…** (File › Import › N1MM macros (.mc)…) reads one or more `.mc` files. The F1–F12 keys of the two sections, RUN and S&P, are used; S&P keys identical to the RUN ones are not copied. The group is determined as follows: files with WAV or with «SSB» in the name → voice messages; «Digi» or «RTTY» in the name, or `{TX}` in the text → RTTY; otherwise CW. N1MM variables are converted (`{SENTRST}` → 599, `#` → `{NR}`); those YA-CONTEST does not know are removed.

## 7. CW

### Transmission

The keyer is chosen in **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Settings › Radio, keyer and audio › CW keying):

| Choice | How it transmits |
|---|---|
| none | no keyer |
| winkeyer | WinKeyer on the chosen port; speed, weight and PTT timing (of the band in use) come from YA-CONTEST |
| dtr / rts | DTR or RTS line of a serial port (also the same as the CAT one, with the internal bridge) |
| audio | CW tone to the radio's audio input, the radio stays in USB/AM/FM; messages pressed one after the other are queued |
| cat | the CW is generated by the radio via CAT, if Hamlib allows it |

With DTR/RTS, if the PTT uses the same line as the keyer, no separate PTT is used.

**Speed.** PgUp / PgDn: ±2 WPM, applied immediately to the keyer too (from 10 to 60 WPM). The speed is saved. In macros `<` and `>` change it for a stretch; if you press PgUp or PgDn during that stretch, the difference stays.

**CW via CAT.** The YA-CONTEST speed also goes to the radio's keyer, if it accepts the command; otherwise the speed set on the radio remains. **Yaesu** radios (e.g. FTDX10, FT-891) transmit only whole words: what you type on the CW keyboard is sent at the space, or after a short pause, and each word waits for the end of the previous one. Icom, Kenwood and Elecraft also accept one letter at a time. **CW keyboard via CAT** (Settings › Radio, keyer and audio) chooses: automatic, letter by letter, whole words. If something does not work turn on **Detailed log**: the file `dettaglio.log` in the diagnostics folder tells what was sent, when and with which error.

**Weight.** **Peso del CW** (CW weight): 50 = normal (dash = 3 dots), higher = heavier elements, from 25 to 75. Applies to DTR/RTS, WinKeyer and audio.

**Esc** stops the transmission immediately, wherever the focus is.

The transmitted text appears in red in the **Testo ricevuto** (Received text) pane, on a new line, **character by character as it is sent** (with WinKeyer and with the keyer on DTR/RTS; with CW via CAT all at the start), when the pane is visible (CW with the decoder on). If you interrupt with **Esc** you see how far it got.

### CW keyboard (Ctrl+K or Alt+K)

CW only. **Ctrl+K** or **Alt+K** opens the small **Tastiera CW** (CW keyboard) window:

- on opening, PTT is keyed (after the multi-operator and amplifier checks);
- every character you type is sent immediately (with CW via CAT on Yaesu radios, every word); deleting does not recall what has already been transmitted;
- **Enter**, or **Ctrl+K** / **Alt+K** again, closes the window after the last queued character and releases PTT;
- **Esc** stops the transmission immediately and closes, even while waiting for the last word;
- the sent text appears in red in the Testo ricevuto, as it goes out.

In RTTY **Ctrl+K** / **Alt+K** instead moves the cursor to the free text box (see the RTTY chapter).

A configured CW keyer is needed; in another mode the program says «Tastiera CW: passa prima in CW» (CW keyboard: switch to CW first).

### Reception: decoder and waterfall

With **Decodificatore CW** (CW decoder) on (the default), in CW mode the **Testo ricevuto** pane shows the text decoded from the radio's audio input, with the **horizontal waterfall** above it. The decoder comes from CWKey by IZ0JNY.

- The decoder locks onto the signal within the CW filter width read from the radio (if the radio does not report it, the one entered in **Filtro CW della radio** (Radio CW filter), default 500 Hz) around the **Pitch CW** (CW pitch) (default 600 Hz) and tracks it.
- **DeepCW** (neural network by e04, ported by IZ0JNY) copies weak and fading signals much better, with about 2 seconds of delay on the text; speed and lock remain those of the classic decoder. It is not in the Windows 7 package.
- The pane's status line shows speed (with «~» until locked), decoded frequency, pitch, SNR and whether DeepCW is active.

**The CW waterfall.** Time flows from left to right (the present on the right), frequency is vertical. The band of the decoded signal is highlighted and the decoded letters appear below it, aligned with the elements.

| Mouse | Effect |
|---|---|
| click on a trace | with the radio connected, the radio moves onto the signal, which lands on the pitch (zero beat); without a radio, the decoder moves to that frequency |
| right click on a trace | split: the transmit frequency goes to the clicked signal, reception stays where it is; right click on the pitch line = split off |
| wheel | visible seconds (from 3 to 20): fewer seconds = faster scrolling and wider elements |
| Ctrl + wheel | intensity |
| Shift + wheel | white for strong signals: at 0 the scale stops at green |

The drop-down menu in the pane title chooses the visible seconds: 3, 5, 8, 10, 15, 20 s (default 10); the choice is kept.

The decoded text does not show times; with UTC times it goes into the file `log/decodifica_AAAAMMGG.txt`.

**Callsigns from the decoder.** The program reads the decoded text and extracts the callsign even when it arrives «mashed», as happens with real signals: in «CQCQW3RJ W3R J W3RJ» it strips the CQ stuck in front, rejoins broken pieces («W3R J» → W3RJ) and keeps the form repeated most often. A callsign counts if it arrived twice or after CQ, TEST, DE or QRZ; MASTER.SCP, the call history and the log confirm it (one the databases do not know must be both repeated and after CQ). When it is recognised, the callsign turns **green** in the received text (clicking «CQCQW3RJ» puts W3RJ in the field), under the field and at the top of the check partial **«Dal decodificatore: W3RJ (CQ)»** (From the decoder) appears (click = into the field) and an **SKM** spot is created in the band map at its frequency. In **S&P**, if the callsign field is empty, the callsign goes there by itself (**Nominativo dal decodificatore** (Callsign from the decoder) box, on by default; never for a dupe); in **RUN** the field is not touched: one click is enough. After a QSY of more than 150 Hz it starts over.

**Audio skimmer (receiver passband).** With the box on (default), the same radio audio also goes to a skimmer that decodes **all the CW inside the filter at once** (from 200 to 3200 Hz of tone, up to 8 signals, strongest first, even only 70 Hz apart), not only the one on the pitch. Callsigns calling **CQ or TEST** (e.g. «CQ IZ0JNY», «TEST IZ0JNY») or that repeat go into the band map as **SKM** spots (light blue diamond, «SKM nn wpm»), at the true frequency: dial + (tone − pitch), reversed in CW-R. On HF stations answering another station do not go there; this is changed in **Filtri › Skimmer: anche chi è in QSO** (Filters › Skimmer: also those in QSO) (chapter 11). To see more of them a wide filter helps (2.4–3 kHz): the default dedicated filter in CW is 600 Hz, and you can widen it with Ctrl+Shift+F or in the settings (chapter 10); while transmitting the skimmer does not listen and it restarts at every QSY. The status line of the pane says how many channels are open and how many spots it has given. It handles clean signals well from about 5 dB above the noise in 500 Hz (about 10 dB in its 31 Hz channel), even at 38 WPM; with QRM, strong QSB or irregular hand keying it may lose or get characters wrong, which is why only what repeats or follows CQ/TEST counts.

**Decoding guided by MASTER.SCP and call history.** With the checkbox on by default (Impostazioni › Radio, keyer e audio (Settings › Radio, keyer and audio), valid for CW and RTTY) the callsigns from the decoder and the skimmers are compared with those you expect to hear: MASTER.SCP/Master.dta, call history, callsigns already in the log and those in the band map (these last two weigh more). The comparison takes into account the typical errors of the mode: in CW dots and dashes swapped, lost or extra (E↔T, S↔H, H↔5), a spurious E or T in front or behind, a character split or two merged (W → AT), an unrecognised character «*»; in RTTY the lost letters/figures shift (DLQABC → DL1ABC) and wrong bits of the code; in both, words stuck together by the lost space («DL1ABCTEST»). Several copies of the same callsign with different errors add up. The rules: a callsign read that is already in a list **is not changed** unless the evidence is much stronger; one that has the right form but is in no list (a **new station**) stays as it is, with the **«?»**, and is corrected only if the candidate is already in the log or in the band map; a text that is not a callsign («TDL1ABC», «W*WP») is corrected only if the candidate is clearly the most likely. The **received text is never rewritten**: the pane keeps what was decoded; the proposal «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» (From the decoder: DL1ABC (CQ · read TDL1ABC)) shows the text read next to it; an **uncertain** callsign appears with the **«?»** and fainter, and in S&P it goes into the field by itself only if it arrived the same several times without corrections (new station), never if it is an uncertain correction; in the band map an uncertain SKM spot is in italics with «?» and «forse …» (maybe …, the most likely alternative), a corrected one carries «letto …» (read …) in the comment. In RTTY the callsigns called after CQ/TEST/DE/QRZ or repeated (also inside the { } words of Repeat Match) are highlighted and proposed as in CW, but the field is not filled by itself. In contests that forbid databases (e.g. WRTC) only the callsigns of the log are used. Bench measurements (`YaBench calls`, synthetic audio with real callsigns from MASTER.SCP, one in five removed from the list as a new station): correct callsigns in CW from 52 to 55 % (58 % with the band map), in RTTY with DeepRTTY from 66 to 68 % (73 % with the band map; at −12 dB from 24 to 34 %, 48 % with the band map), no correct callsign changed into a wrong one and no new station spoiled; details in tools/bench/README.md.

## 8. RTTY

### Transmission

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Settings › Radio, keyer and audio › RTTY transmission):

| Choice | How it transmits |
|---|---|
| afsk | audio tones (mark and space) to the radio, from the sound card, LAN audio or TCI |
| fsk-dtr | FSK on the DTR line of a serial port |
| fsk-rts | FSK on the RTS line |
| fsk-uart | FSK from a serial port at 45.45 baud |

**Tono mark** (Mark tone) (default 2125 Hz; 1275 can be used for older radios) and **Shift** (default 170 Hz) apply to AFSK transmission and to reception. They can also be changed from the RTTY column (below, «Reception»). Hamlib does not report the radio's mark tone: in FSK, enter here the same value as in the radio's menu.

**FSK on DTR/RTS and shared port.** The FSK port is the one chosen in **Porta FSK** (FSK port); if empty, the one of the PTT on a line, otherwise the one of the CW on DTR/RTS (e.g. an interface on COM2), otherwise the CAT one. So FSK, CW and PTT can be on the same port. If FSK is selected but the line or the port is not available, the program **does not transmit** and says so: with the radio in RTTY, AFSK audio would give only the mark.

**Ritardo PTT → RTTY** (PTT → RTTY delay) (default 150 ms): before the first character. In AFSK the mark tone is transmitted, in FSK the PTT stays keyed on mark; the receiving station locks on and does not lose the first letters. On a band with the mast preamplifier the delay does not go below the chosen minimum (chapter 10). In FSK the radio puts out RF as soon as the PTT is keyed: there you need a sequencer.

The transmitted text appears in red in the **Testo ricevuto** (Received text) pane, on a new line, **as it goes out**: in FSK character by character as the keyer sends it, in AFSK following the transmission timing (PTT delays, mark tone, about 165 ms per character at 45.45 baud). An AFSK message pressed while another is on the air waits for its turn. With **Esc** everything stops, waiting messages included, and the echo stops where the transmission stopped. In the file `decodifica_AAAAMMGG.txt` it is marked `[TX]`.

### RTTY free text

Below the received text, in RTTY only, there is a 2–3 line box (just one on small screens) for typing free text, like the MMTTY transmit window:

| Key | What it does |
|---|---|
| Enter, or the red **TX** button in the box | transmits the typed text (with the new line before and after, if the RTTY macro box is ticked) and clears the box |
| Shift+Enter | new line inside the box, without transmitting |
| Esc | clears the box |
| Ctrl+K, Alt+K | in RTTY they move the cursor to the box |

**Transmit while typing** (optional, macro window, RTTY section): PTT is keyed at the first character and the letters are sent at once, without waiting for Enter. **Enter** (or **TX**) closes after the last one, **Esc** stops everything; after 20 seconds without typing the transmission closes by itself. Deleting does not recall what has already been transmitted. In FSK, when you are not typing, idle characters are sent to keep the receiving station locked; in AFSK the text is sent in groups and there is no tone during the pauses.

### Reception

In RTTY the **Testo ricevuto** (Received text) pane shows the text from the IonoTTY engine by OK2ZAW on the left and, on the right, a **column** with the spectrum and the **vertical waterfall**, the **tuning cross**, the RTTY settings and the **radio tuning** controls (below the cross, or beside it if the pane is short). The status line is in the pane title.

| Control | What it does |
|---|---|
| status line | shift, centre of the tone pair (with the AFC offset), SNR, locked / searching, reversed, tone muted |
| decoder: C (DeepRTTY) / A / B | which decoder is shown; the choice is kept from one start to the next (default C) |
| AFC | the decoder tracks the centre of the pair within ±60 Hz (off: ±20 Hz). On by default |
| ATC | levels the two tones: selective fading (one tone disappearing) does not cause characters to be lost. On by default |
| { } | Repeat Match on or off. On by default |
| mark / shift | tones in Hz: type them and confirm with Enter, or use the up/down arrows and the mouse wheel (±5 Hz). The decoder, waterfall, cross and radio filter follow them |
| filter (e.g. 250 Hz) | width read from the radio; click = narrow / wide |
| Altre… (More…) | opens Impostazioni › Radio, keyer e audio (Settings › Radio, keyer and audio) |

AFC, ATC, { }, mark and shift take effect immediately and are saved.

**Tuning cross.** Like MMTTY's XY scope: the mark draws a horizontal ellipse (M), the space a vertical one (S). When the signal is tuned correctly the two ellipses are straight and form a cross; if they tilt and shrink, the signal is off tune; if one disappears, the shift is different or that tone is missing. The cross uses the tones you have set, not the ones tracked by the AFC, so you can see how far off you are.

**Radio tuning.** For those who use the radio remotely and do not have the tuning knob in front of them: **−** and **+** move the radio by 1 kHz, 100 Hz or 10 Hz (hold them down to keep going), the mouse wheel over the pane by 10 Hz (100 Hz with Shift); the RIT row moves only the receive frequency, by 10 Hz, and a click on «RIT» resets it to zero. **Centra** (Centre) moves the radio until the locked RTTY signal falls on the tones you have set. In all modes the wheel also works on the frequency at the top: the digit under the mouse changes. The radio does not move while transmitting. If the pane is too small the buttons do not appear, and you still have the wheel on the frequency.

### The three decoders

| Decoder | What it is |
|---|---|
| A | IonoTTY decoder with the **raised cosine** tone filter (−6 dB = baud), as in 2Tone |
| B | IonoTTY decoder with moving sum, ATC and Bayesian timing; copes better with flutter and fading |
| C | **DeepRTTY**, neural network by e04: by far the best at 45.45 Bd and 170 Hz |

Decoder C works only at 45.45 Bd with 170 Hz shift. If it is not running (different shift) or if a tone is muted, A is shown when C is selected. If MASTER.SCP is present, decoder C uses it to correct callsigns. On PCs without AVX2 and with 1–2 processors decoder C works in light mode (text about 4 s late).

Test bench measurements (December 2026, character error rate): with white noise C makes no errors down to −6 dB and 2 % at −9 dB, while A and B lose 4–14 % even with a strong signal. The only case where A beats C is a CW carrier 60 Hz next to the signal. The raised cosine lowers the average error of A from 16.1 to 15.4 %; on B it makes things worse, which is why it is on A only.

### The RTTY waterfall

Frequency is horizontal. At the top the spectrum (10 dB per division), below it the waterfall with the newest line at the top. The orange lines are mark (solid) and space (dashed), with a ±0.8 baud band; the green triangles show where the AFC is actually tracking the signal (when locked and the SNR is at least 6 dB). Under the mouse two dashed lines show where mark and space will go on clicking, and the frequency in Hz. At the bottom right: AFC, SNR, REV if the signal is reversed, width.

**Width.** With a sound card or LAN audio the window is **600 Hz around the pair** (wheel: 600, 500, 350 Hz): the radio has already filtered, RTTY filters are narrow. Today in RTTY the SDR is used only by the skimmer (chapter 10), not by this waterfall.

| Mouse | Effect |
|---|---|
| click halfway between the two traces | tuning: mark and space move around the clicked point |
| click on a tone (mark or space) | **mutes** it (2Tone-style mute), useful with QRM on one tone: decoding uses the other |
| click again on the muted tone, or at the centre of the pair | the tone is restored: back on both |
| right-click | HAM tones: back to the mark and shift from the settings |
| wheel | width (up = narrower) |
| Ctrl + wheel | brightness |
| Shift + wheel | contrast |

Width, brightness and contrast are saved. The muted tone appears greyed out with «✕» on its label; the mute applies to decoders A and B.

### Repeat Match

An idea from 2Tone (G3YYD). In a contest, callsigns and exchanges are repeated («IC8TEM IC8TEM», «599 123 123»). When a word comes back, the copies are combined: with A and B **bit by bit** (bit LLRs), with C **character by character** (network confidence). The combined word appears **between { }**, in light blue, at the end of the displayed word, if it differs from those just received. Words of at least 3 characters count, searched among the last 12.

### Clickable text, digits and letters

| Mouse on the text | Effect |
|---|---|
| click on a word | into the callsign field |
| Ctrl + click on a callsign | on hold: worked after the QSO in progress (see below) |
| Shift + click | the whole exchange of the row (see below); if there is no exchange in the row, the word into an exchange field |
| click on a number, on a 6-character locator, or on a word made only of the letters Q…P; with the callsign already written, also on an abbreviation without digits (KR, MA) | the whole exchange of the row, like Shift + click |
| drag | selects; the click uses the selection |
| right-click on a word | letters ↔ digits (e.g. «TOO» → «599», «QPQ» → «101»); again, back to as received |

Words converted with the right-click appear in orange.

**Clearing the text.** In CW a **right-click** on the Received text, and in RTTY a right-click away from the words, opens the **Clear the text** menu.

**Callsigns on hold.** While you work a station, **Ctrl + click** on another callsign puts it on hold; in RTTY the line is above the free text. How it works is in chapter 5, «Callsigns on hold (Alt+A)».

**Exchange of the whole row.** A click on the exchange fills all the fields at once, taking repeated values only once: «599 123 123» → 599 and 123; «599 KR KR» → 599 and KR; «599 05 MA 05 MA» → 599, 05 and MA. Callsigns, TU, DE, BK and the other service words are skipped. If the repetitions do not match («599 123 128») the most likely value goes into the field (the one in the list, then the most repeated, then the closest to the serial number already received from the same station) and under the fields appears **«scambio incerto: Nr 123/128 — controlla»** (uncertain exchange: Nr 123/128 — check), until you change the fields. It applies in all RTTY contests and in the other digital modes.

**Lost digits (lost FIGS).** In RTTY a number may arrive as letters: the ten letters of the top row (Q W E R T Y U I O P) are the digits 1…0. A value sent to a numeric field (RST, serial number, zone…) is converted automatically, but only if the result is plausible for that field (RST 5x9, CQ zone 1–40…). Nothing changes in alphabetic fields and in the callsign. The value goes into the first empty exchange field (or one with 599/59), skipping the RST.

### QTC in WAE in RTTY

With a QTC session open (Ctrl+Z) in receive, the lines of the received text fill the table by themselves, whether with spaces (`0000 IC8TEM 999`), with dashes (`0000-IC8TEM-999`) or with slashes; the header `QTC 43/8` fills in the series.

The lines are found by a small **neural network** running on the PC, without Internet: it recognises time, callsign and number even when a character is garbled or there is other text around. The lines it is sure of turn green, the others **yellow**: look at the text, then confirm with **OK** or ask for **AGN**. If the same line arrives twice with differences it stays yellow until the two copies agree.

> ⚠ Warning: With many reception errors even a green line may be wrong: a character changed into another possible one (DL5JS → DL6JS) cannot be seen from the text. If in doubt, ask for AGN. The network is trained on computer-generated RTTY text, not on off-air recordings.

## 9. SSB, voice messages and QTC

### Voice messages as in WavPTT

In SSB, FM and AM the F1–F12 keys play one WAV file each, with PTT keyed. A key pressed during transmission is **queued**: 50 ms pause and PTT stays keyed. **Esc** interrupts and clears the queue.

In **Impostazioni › Macro e messaggi vocali…** (Settings › Macros and voice messages…), Fonia (Phone) section:

| Box | What it does |
|---|---|
| Volume | logarithmic: 0 = silence, 1 ≈ the file as it is (default), 50 ≈ ×32, 100 = ×1000; peaks above the maximum are limited |
| Filtro (Filter) | none, 300–2700 Hz (default), 500–2400 Hz, 500–2100 Hz: 4th-order Butterworth band-pass, after the compressor |
| Compressore (Compressor) | Spento (Off), 3 (default) … 13 dB: 2:1, the strongest peaks drop by that many dB, then the same dB of make-up gain |
| Ritardo PTT → voce (ms) (PTT → voice delay (ms)) | wait between PTT keying and the start of the message, 0–300 (default 100) |

For each key, a row **SSB F1…F12**:

| Element | What it does |
|---|---|
| Etichetta (Label) | the text on the button |
| Testo (Text) | reminder of what the message says |
| File WAV (WAV file) | the file; with **…** you choose it and it is copied into the profile's `WAV` folder |
| ▶ | test playback on the default sound card, without PTT, with the chosen volume, filter and compressor |
| ■ | stops playback |
| composta (composed) | after the file, the callsign spoken letter by letter |
| log | the key also logs the QSO, like `{LOG}`; it works even without a WAV file, if you say the closing by voice |

**Composed voice.** In the profile's `voce` folder (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella** (Settings › Macros and voice messages… › Composed voice › Open the folder)) put one recording per letter and digit: `a.wav` … `z.wav`, `0.wav` … `9.wav`, and `stroke.wav` for the slash «/». A message marked «composta» speaks the callsign in the field using these recordings.

> ℹ Note: On Linux and macOS file names are case-sensitive: use lower case (`a.wav`).

**TCI.** With **Audio e PTT via TCI** (Audio and PTT via TCI) (chapter 10) the messages go to the SunSDR/ExpertSDR radio via TCI, PTT included, instead of from the sound card.

The F button shows `▶ Fn etichetta` (label) at the bottom right during transmission. If the file is missing the program says so.

### QSO recorder

In **Settings › Radio, keyer and audio… › Audio**, **QSO recorder** saves a piece of audio for each QSO: by default from 10 seconds before to 15 seconds after it is logged. It is off until you turn it on. It takes the audio from the input chosen in the same section, or from the network for networked radios.

The WAV files are kept in a folder next to the log, about 0.4 MB per QSO. Beyond the maximum space (by default 2 GB per log) the oldest ones are deleted. To listen again: Ctrl+right click on the QSO in the log, **▶ Replay this QSO**. Playback goes to the PC headphones, never to the radio, and stops if you transmit; if it does not start, choose the **Uscita per l'ascolto** (Listening output) (see below).

### Replay of the last 30 seconds

Did you miss the callsign or the number? With **Riascolto degli ultimi 30 secondi** (Replay of the last 30 seconds) on, in **Impostazioni › Radio, keyer e audio… › Audio** (Settings › Radio, keyer and audio… › Audio) (off by default), **Alt+Y** lets you hear again what you have just received; pressed again, it stops. **Alt+Shift+Y** saves it to a file. The same from the **↺ 30 s** mark in the bottom bar: click to replay, right-click to save.

- The audio stays only in memory until you save it. The files, `ascolto_…wav` with date, time, callsign, band and mode, go into the audio folder next to the log and are not deleted by themselves.
- Your own transmissions are not in it. If you transmit, the replay stops.
- It is heard from the **Uscita per l'ascolto** (Listening output), that is, from the PC headphones: choose it in the same **Audio** section. The replay does not start if this output and the **Uscita (verso la radio)** (Output (to the radio)) are both on «predefinito» (default), if they are the same sound card or have the same name, or if the chosen sound card is no longer there. The message «Riascolto fermo: …» (Playback stopped: …) gives the reason. This also applies to recorded QSOs.
- With the 12 kHz IF no audio to replay comes from the sound card.

### Receive noise reduction (RNNoise)

> **IMPORTANT — you listen from the PC, not from the radio.** The cleaned audio comes out **only from the headphones or speakers connected to the PC** (the output chosen in **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Settings › Radio, keyer and audio › Audio › Listening output)). The **radio's** speaker and headphone jack keep giving the original audio, with all the noise: the program cannot change it. Turn the radio volume down (or move the headphones to the PC), otherwise you hear the two audios together, a few tens of milliseconds apart. At the first switch-on the program reminds you with a warning.

In SSB, AM and FM the program can clean the receive audio with **RNNoise**, a small neural network for removing noise from speech (Xiph.Org, BSD licence). It is a test feature, **off by default**.

The path is: audio from the radio (the same **Ingresso (dalla radio)** (Input (from the radio)) as the decoders, or the radio's network audio with **Audio dalla rete** (Audio from the network)) → 48 kHz → RNNoise in 10 ms chunks → mix with the original → PC **Uscita per l'ascolto** (Listening output).

| Checkbox (Impostazioni › Radio, keyer e audio › Audio) | Default | What it does |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (SSB noise reduction (RNNoise neural network)) | off | turns on the cleaned listening on the PC headphones |
| Uscita per l'ascolto (cuffie del PC) (Listening output (PC headphones)) | default | the PC sound card or headphones; **not** the sound card connected to the radio (that one is for transmitting). For the replay it must be chosen, not left on default |
| Miscela (% di audio ripulito) (Mix (% of cleaned audio)) | 70 | 100 = cleaned audio only; 70 = 70 % cleaned and 30 % original; 0 = original only |
| Riserva audio (ms) (Audio reserve (ms)) | 30 | margin between input and output: higher = fewer dropouts but more delay (with the radio's network audio at least 60) |

**Ctrl+Shift+N** (or a click on `NR` in the bottom bar, or **Visualizza › Riduzione del rumore in SSB** (View › SSB noise reduction)) turns it on and off.

**Phone only.** In CW, RTTY and the digital modes the audio passes **as it is**: the network takes steady tones for noise and removes them (in tests from 0 to −50 dB depending on the level, so unpredictably). The PC headphones keep playing anyway.

> ℹ Note: The input sound card stays open for the CW and RTTY decoders too: Windows and macOS always allow it; on Linux PulseAudio or PipeWire is needed (or the ALSA «default» device with dsnoop), otherwise one of the two cannot open it and the program reports it.

**What to expect** (measurements with synthetic speech filtered 300–2700 Hz and hiss of the same band):

| Signal/noise | Mix 70 % | Mix 100 % |
|---|---|---|
| 20 dB | hiss between words −9 dB, speech unchanged | hiss −16 dB, speech unchanged, some artefacts |
| 10 dB | hiss −10 dB, speech −2 dB, intelligibility unchanged | hiss −26 dB, speech −2 dB, intelligibility a little lower |
| 5 dB | hiss −10 dB, speech −4 dB | speech −6 dB: pieces of words are lost |
| 0 dB | no advantage | removes the speech too (−14 dB) |

In practice: with **strong and medium** signals listening is much more restful (the hiss between words disappears); with signals **at the limit** lower the mix or turn it off, because the network can remove weak speech too. That is why the default mix is 70 %.

**Delay and CPU.** About 60–70 ms from input to headphones (10 ms of sound card, 20 ms of the network, the reserve, 10 ms of output). RNNoise uses about 1–2 % of one core (0.12 ms every 10 ms of audio on a 2.3 GHz Xeon) and less than 1 MB of memory. In the bottom bar `NR 1,2 %` shows the CPU used; hovering over it with the mouse shows delay, peak, speech probability and audio dropouts (also in the diagnostic file in case of error).

**Why the 2018 model.** The most recent RNNoise model (2025) removes SSB speech when the lows below 250–300 Hz are cut, as every SSB filter does (−20 dB even on clean speech); the 2018 one (RNNoise 0.1.1) leaves it intact. Details in `native/rnnoise/README.md`.

### QTC (WAE)

In WAE contests the **QTC session** is opened with **Ctrl+Z**; while it is closed its pane is not shown. Each Ctrl+Z moves to the next state: **receive**, **transmit**, closed. Directions the rules do not allow are skipped: in CW and SSB a European has only receive, a station outside Europe only transmit. With the mouse there are the two buttons **Ricevi QTC** (Receive QTC) and **Trasmetti QTC** (Transmit QTC) next to the fields, only in WAE contests; the active one is green, another click closes the session.

The station you receive from, or send to, is the one in the **Nominativo** (Callsign) field at the bottom left.

**The series.** `QTC 43/8` means: series number 43, with 8 QTCs. The first number counts the series from 1 upwards and is given by the sender; it has nothing to do with the QSO serial numbers. When transmitting the program sets it, when receiving you type it (or the program reads it from the RTTY text).

**The colours.** Each box is red if it is missing, yellow if it does not add up or needs checking, **green when the data is plausible**: time between 0000 and 2359, plausible callsign, number of 1 to 4 digits. Green means «written in a possible way», not «copied correctly»: a 5 taken for a 6 stays green. In receive, a callsign that is neither in MASTER.SCP nor in the log stays yellow; if it is right, the line is saved all the same.

**Receiving**

| Button | What it does |
|---|---|
| Pronto (Ready) | says that you are ready to receive (`QRV`) |
| Intest. AGN (Header AGN) | asks again for the header, that is series and number of QTCs |
| AGN 1 … AGN 10 | asks again for that line; when it comes back it replaces the previous one |
| AGN mancanti (AGN missing) | asks for all the missing or yellow lines at once; with the numbers on the left you choose which ones |
| Tutto AGN (All AGN) | asks again for the whole series |
| Roger | confirms the line; in CW and SSB it goes out by itself when you press Enter on the number |
| OK | in RTTY: the yellow line is fine as it is |
| Salva (Save) | puts the QTCs in the log and closes |

In **CW** and **SSB** type the dictated line and press **Enter** on the number: the roger goes out (in CW just `R`) and the cursor moves to the next line. In SSB you say the roger yourself, or a WAV file chosen by right-clicking the button says it. In **RTTY** the lines fill in by themselves from the received text (see the RTTY chapter).

**Transmitting.** When the session opens the lines are already prepared, with the oldest QSOs not yet passed: at most 10 per station, never the QSOs with the station itself. A QSO already sent as a QTC is not sent again, even if you later correct its callsign, time or number; in logs made with old versions and in imported ones a correction may bring it back among those to send: check there.

| Button | What it does |
|---|---|
| Pronto? (Ready?) | asks whether the other station is ready (`QRV QTC?`, in RTTY `R U QRV BK`) |
| Manda intest. (Send header) | sends, or repeats, the header |
| Manda 1 … Manda 10 (Send 1 … Send 10) | sends, or repeats, that line; ✓ = already sent |
| Manda tutto (Send all) | RTTY only: header, all the lines and the request for confirmation |
| Manda scelte (Send selected) | repeats the lines selected with the numbers on the left |
| Prepara dal log (Prepare from log) | rebuilds the series |
| Salva (Save) | puts the QTCs in the log |

In CW and SSB you go one line at a time: Enter sends the line and moves to the next one, and you wait for the roger. In SSB you read it out; if you have the WAV files of the letters and digits the program does it.

In RTTY each QTC goes out **on its own line**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Saving the received QTCs.** When you press «Salva» (Save), close the pane or move to another station, the program looks at the series:

- if it is **complete and readable** (as many lines as the header says, nothing in yellow) it is logged by itself;
- if **something is missing** it asks, for example «Ricevute 5 righe su 10 da W1AW: salvarle o cancellarle?» (5 lines out of 10 received from W1AW: save them or delete them?), with the reasons: **Salva** (Save) keeps the complete lines, **Cancella** (Delete) throws them away, **Continua a copiare** (Keep copying) (also Enter and Esc) goes back to the series.

The lines always belong to the station that sends them: if you correct its callsign they follow it, if you type another station those lines are settled first. If the program closes with a series open the lines are not lost: when you reopen it you read «… righe QTC di … non ancora salvate: Ctrl+Z per riprenderle» (… QTC lines from … not saved yet: Ctrl+Z to go back to them).

The QTCs enter the log, and the score grows, only when they are saved: 1 point per QTC, for both stations. When transmitting, «Salva» checks the callsign, series, times, numbers and the limit of 10 per station. A direction the rules do not allow is flagged, but not forbidden. In the Cabrillo they come out as `QTC:` lines.

The texts for roger, AGN, ready and closing are changed by right-clicking their button.

**QTCs in the log.** Each QTC has its own row in the log, in time order and in a different colour: the Modo (Mode) column shows «RQTC» (received) or «SQTC» (sent), as in N1MM, Nominativo (Callsign) the station you exchanged it with, the exchange columns the series, the time, the callsign and the number, and at the end «QTC ricevuto» (QTC received) or «QTC mandato» (QTC sent). Double-click or right-click to correct it, Del to delete it (it asks for confirmation); Ctrl+Shift+Z undoes, and removes in one go a series saved together.

**QTC window (Alt+Q).** Opens a separate window for the callsign in the field or, if it is empty, for the last QSO. As a European it opens in **Ricezione** (Receive): the series already has the number of possible rows (e.g. «/10», or «/3» if you have already received 7) and the cursor on the series number, which is given by the sender; rows beyond the limit of 10 QTCs per station are disabled. In CW and SSB type the dictated rows (Enter on the number = next row); in RTTY click on the rows of the received text or paste them into the «Riga» (Row) field. **Ctrl+Enter** logs the series; when you close the window the same rules as for the pane apply. From outside Europe (or when you choose «Invio» (Send)) the window prepares the next series from the **queue** of QSOs not yet passed: at most 10, never the QSOs of the station itself, within the QTCs left with it, with the series number following the last one sent; **Trasmetti serie** (Transmit series) sends it (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Mark as passed) logs it and prepares the next one.

**Reminder.** After a QSO with a station that can still give you QTCs, «QTC? 3 ancora possibili con W1AW» (QTC? 3 still possible with W1AW) appears; **Shift+Alt+Q** sends «QTC?» in CW or RTTY (in phone you ask by voice). When you type a callsign, the row under the fields says «QTC: 7 ricevuti, 3 ancora possibili» (QTC: 7 received, 3 still possible).

**QTC direction.** CW and SSB: only from non-Europeans to Europeans. RTTY: the DARC rules (§12) say «Only QTC traffic must be performed between different continents», that is between stations of different continents; for a European it is the same as «only with the rest of the world». So in RTTY a European can exchange them with the whole world outside Europe, but the rules also allow, for example, Japan–United States: the program follows the rules.

**Multiplier weight.** In the WAE a new country is worth ×4 on 80 m, ×3 on 40 m and ×2 on 20, 15 and 10 m: the row under the fields and the band map show it («+4 molt.» (+4 mults)). For Europeans W, VE, VK, ZL, ZS, JA, BY, PY and Asiatic Russia count by call area: a portable K1ABC/6 counts for the area after the slash (W6).

## 10. Radio, PTT, TUNE, networked radios, amplifiers, rotators

Everything is set in **Impostazioni › Radio, keyer e audio…** (Settings › Radio, keyer and audio…); with OK the connection restarts immediately. Each box is described in chapter 15.

### Radio connection

| Connection | Use |
|---|---|
| nessuna radio (no radio) | frequency and mode are changed by hand |
| porta COM / USB (Hamlib) (COM / USB port) | Hamlib inside YA-CONTEST. With **Porta condivisa** (Shared port) YA-CONTEST opens the port and Hamlib goes through an internal bridge: CAT, PTT, CW and FSK can be on the same port (e.g. IC-7300) |
| Icom in rete LAN (Icom on LAN) | RS-BA1 protocol, as in wfview: YA-CONTEST does the UDP login and Hamlib talks CI-V through the local bridge |
| Kenwood TS-890 / TS-990 in rete LAN (on LAN) | KNS: YA-CONTEST does the login and Hamlib talks CAT through the local bridge |
| rigctld esterno (external rigctld) | the Hamlib daemon, at the address entered (default 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (remote server) | the station radio through an IP-TRX-CTRL server next to the radio: CAT, PTT, CW and audio encrypted over the network (see «Remote station with IP-TRX-CTRL») |

The radio list comes from the loaded Hamlib library (otherwise from `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache at the top, then the other makes. Type the first letters to search. The number in brackets is the Hamlib model.

If the radio does not respond, or the USB cable comes off, the program retries on its own: when it comes back there is no need to reopen the settings. The frequency read goes into the strip; the radio's mode changes the program's mode (in an FT8/FT4-only contest, or with WSJT-X active, DATA/USB counts as FT8/FT4). The program remembers the last frequency on each band and mode. If the radio refuses a frequency (a band it does not have, a limit exceeded), the screen and the log go back to the real one.

**DATA means.** Many radios use the DATA mode (USB-D, LSB-D) both for RTTY and for voice messages from the PC. In **Impostazioni › Radio, keyer e audio…** (Settings › Radio, keyer and audio…) you choose what it means for the log: **secondo il contest** (according to the contest) (default), **RTTY** or **SSB**. «Secondo il contest» means SSB in contests with phone and without RTTY or digital modes, RTTY in the others. With SSB the radio stays in DATA.

**CAT lost.** If the radio no longer answers, the frequency turns red with «CAT perso» (CAT lost) and the log goes on with the last one read. At the first QSO a window asks «Su che banda era il QSO con …?» (Which band was the QSO with … on?): ← → changes the band, ↑ ↓ the mode, Enter confirms, Esc leaves it as it is; then it does not ask again until the CAT comes back. QSOs made this way have «⚠» in the Banda (Band) column and end up among those to review (chapter 5). When the CAT comes back, the screen realigns with the radio. It is turned off with **Se il CAT cade** (If the CAT drops) (chapter 15).

**IC-9700: MAIN and SUB.** The program works with the MAIN, which is the one that transmits. When you change band from the radio's front panel, and on connection, **ascolto 432,200 ?** (listening 432.200 ?) may appear: it is not yet known whether you have selected the SUB or whether it is the MAIN that has changed band.

- **It checks by itself** before transmitting, giving a number or logging: it goes to the MAIN for a moment and returns to the SUB.
- If the MAIN is on another band the message does not go out and the QSO is not logged. Log, number and rotator move to that band: look at the number and repeat.
- If the radio is already transmitting, or does not answer, nothing is transmitted and nothing is logged: release the PTT and repeat.
- **A click on «ascolto»** (listening) settles it at once: from then on the MAIN is on the frequency you are listening to.

> ⚠ Warning: With manual PTT the program cannot check beforehand. After a band change from the front panel click on **ascolto** (listening) and then transmit: until then amplifier and rotator stay on the previous band.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (up to ±9900 Hz), shown in the radio status.

**Dedicated filter for each mode.** When the mode changes, from the program or from the radio, YA-CONTEST sends the radio the filter width for that mode: by default 600 Hz in CW, 250 Hz in RTTY, 2400 Hz in SSB. **Ctrl+Shift+F** (or a click on «Filtro … Hz» (Filter … Hz) in the bottom bar) switches from narrow to wide and back; if you change the filter on the radio, your choice stays until the next mode change. Every radio has its own widths: if it picks one narrower than requested, the program tries the next one up. The filter is not touched while transmitting; in AM and FM the radio's own filter stays. It works with Hamlib (cable and network), rigctld and IP-TRX-CTRL, if the radio allows it.

**RTTY filter and tones.** In FSK (radio in RTTY mode) the radio itself centres the filter on its own mark. In AFSK the radio is in LSB data mode and its filter is centred on 1500 Hz: with mark 2125 a 250 Hz filter would cut off the tones, so the program requests the width that contains them (1700 Hz). To really get 250 Hz in AFSK, use mark **1415** with shift 170: the tones then fall in the centre of the filter.

### Networked radios with LAN audio

For networked Icom and Kenwood enter the radio's IP address, port (0 = standard: Icom 50001, Kenwood 60000), user and password. With **Audio dalla rete** (Audio from network) reception (CW, RTTY, waterfall) and the transmission of AFSK, voice messages and TUNE go via LAN, without a sound card. Icom: the radio's audio stream (port 50003). Kenwood: KNS VoIP (UDP port 60001; in the radio's menu the modulation source must be set to LAN).

> ⚠ Warning: Network audio still needs testing: the formats are taken from wfview and open890. With the Kenwood, if another program (ARCP-890) is connected to the radio, the radio refuses the connection.

**As in IP-TRX-CTRL.** The direct connection to networked radios uses some solutions from IP-TRX-CTRL (by IC8TEM):
- Icom: the stream request always carries the radio's full identifier (16 bytes), as in IP-TRX-CTRL and MSHV-IC8TEM: the IC-7300MK2 needs it;
- Icom: audio is never requested at 24 kHz (the radios accept that combination but then send no audio): 16 or 48 kHz is used;
- Icom: the **radio's scope** (CI-V command 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) arrives on the network CI-V stream and becomes the panadapter: in **Impostazioni › Radio › Panadapter › Sorgente** (Settings › Radio › Panadapter › Source) choose «Spettro della radio» (Radio spectrum). The scope lines do not reach Hamlib. If the radio stops sending them (changes in the scope settings) the program switches them back on after 5 seconds;
- Kenwood TS-890S: the audio to the radio starts attenuated (0.09, a measurement by open890rc taken over by IP-TRX-CTRL), because the radio reaches full scale long before full PCM. Check the ALC the first time.

### Remote station with IP-TRX-CTRL

With **IP-TRX-CTRL** (a program by IC8TEM) a PC next to the radio acts as **server**: it controls the radio (Hamlib, networked Icom or Kenwood, TCI) and sends its audio. With the **IP-TRX-CTRL (server remoto)** (remote server) connection YA-CONTEST takes the place of the IP-TRX-CTRL graphical client: it speaks its protocol directly, so **no virtual serial ports are needed** and no programs in between. The logger is on the operator's PC, the radio at home or at the club.

**What goes through.**
- **CAT**: frequency, mode, split (VFO B). The remote radio's frequency is the program's normal frequency: band map, log, cluster, UDP RadioInfo to band decoders follow the remote radio.
- **PTT**: from the program (macros, voice messages, TUNE, manual PTT); YA-CONTEST renews it every 250 ms and the server drops it by itself after 1 second without renewal (link lost while transmitting). The PC's PTT method (DTR/RTS, VOX) does not count here: PTT always goes through the server.
- **CW**: macros and typed text leave as text, at the YA-CONTEST speed. The server transmits it with the method chosen there (radio keyer via CAT or key on DTR/RTS): YA-CONTEST does not need to know. The bottom bar (tooltip of «Remoto…») and the settings show how the server works, for example «PTT CAT · CW via CAT».
- **Headphone audio**: reception arrives compressed (Opus, 16 kbit/s, 8 kHz) and goes to the CW and RTTY decoders, to the waterfall and to the **headphones connected to the PC** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC (Settings › Radio › IP-TRX-CTRL › PC headphones)). With noise reduction on (Ctrl+Shift+N) it goes through RNNoise in SSB, AM and FM.
- **Microphone and messages**: in SSB, AM and FM, during PTT, the PC microphone goes to the radio; voice messages (WAV), AFSK and TUNE go through the network audio and take precedence over the microphone.
- **Panadapter** (wideband stream, optional): the radio's spectrum, if the server provides it (on the server: Settings › Panadapter). Panadapter source: «Spettro della radio» (Radio spectrum).

> ⚠ Important: The remote radio's audio can only be heard from the headphones or speakers **connected to the PC**. The radio is far away: its headphone jack and its speaker are at the station.

**Remote radio controls.** In the panel below the radio strip, as long as the server is connected, there are:
- **ATU**: the radio's antenna tuner, on or bypassed (server 0.6.3 or later; greyed out if the radio does not report it);
- **FIL**: the filter width the radio really has; click to change it;
- **Reset SWR**: appears when the server has stopped the transmission because of high SWR. Check the antenna, then reset.

If the tuner is available the **TUNE** button starts the tuning of the remote radio. With server **0.6.3** tuning can block transmission for a few minutes: update the server to 0.6.4. The remote station's rotators are in the «Rotators» section (server 0.6.5 or later).

**No QSY while transmitting.** While transmitting (program PTT or radio transmitting according to the server) frequency, mode and split cannot be changed: the program says so with a warning. The server refuses it too (IP-TRX-CTRL option «no frequency changes while transmitting»).

**Preparing the server (once).**
1. On the radio PC install IP-TRX-CTRL (version 0.3.6 or later; tested with 0.5.4) and set it up as **server** with radio and audio.
2. In **Impostazioni › PORTE APERTE SUL ROUTER** (Settings › PORTS OPEN ON THE ROUTER) choose two fixed ports, **Controllo** (Control, TCP) and **Audio** (TCP and UDP), and press **Usa queste porte** (Use these ports). Without fixed ports the server picks new ones at every start and YA-CONTEST would not know them.
3. From outside home: forward the two ports on the station router to the server PC (or use a VPN). On the local network nothing is needed.

**Connecting YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Settings › Radio, keyer and audio › Connection): «IP-TRX-CTRL (server remoto)».
2. **IP-TRX-CTRL** tab: server address (IP, name or VPN address), control port and audio port.
3. **Abbinamento** (Pairing), only once: on the server open «Abbina un nuovo client» (Pair a new client) and type in YA-CONTEST the **10-digit number** (valid for 10 minutes), then **Abbina** (Pair). Alternatively the server's **fixed 12-digit code**, if enabled (clients paired this way usually start in **listen-only**: they are enabled on the server). Compare the fingerprint shown (e.g. «BA7E 5C3B AB82 5F24») with the server's, then **OK**.
4. Choose the PC headphones and microphone and the **Flusso a banda larga** (Wideband stream).

The automatic server discovery over MQTT brokers, the port cycling and the UPnP of the IP-TRX-CTRL graphical client are not in YA-CONTEST: address and ports are entered by hand.

**Wideband stream: Automatico / Sempre / Mai (Automatic / Always / Never).** Commands and headphone audio always go through; the panadapter (and slightly better audio to the radio, Opus 24 instead of 16 kbit/s) only if the line can take it.
- **Automatico** (Automatic, recommended): every 2 seconds the program measures delay (ping), jitter and audio loss and how much of the expected audio arrives. If for two measurements in a row loss exceeds 3 %, jitter 40 ms, delay 400 ms or less than 85 % of the audio arrives, wideband is **suspended**: only commands and headphone audio remain. It comes back after 10 seconds of good line (loss below 1 %, jitter below 20 ms, delay below 250 ms); each new suspension doubles the wait (up to 2 minutes), so the panadapter does not come and go. These are the same thresholds as IP-TRX-CTRL 0.6.0.
- **Sempre** (Always): the panadapter goes through even with a bad line (it may take bandwidth from the audio).
- **Mai** (Never): only commands and headphone audio (slow, metered mobile lines).

The **bottom bar** shows «Remoto: banda larga» (Remote: wideband) or «Remoto: solo comandi e audio» (Remote: commands and audio only, highlighted), with the measurements in the tooltip; in the panadapter, until the spectrum arrives, the reason («banda larga sospesa, collegamento instabile» (wideband suspended, unstable link)).

**Other clients.** An IP-TRX-CTRL server lets one operator at a time transmit. If someone is already there, YA-CONTEST receives «server occupato» (server busy) and retries by itself every 30 seconds, or enters **listen-only** (audio and radio, no transmitting). If the local operator transmits at the radio, the server blocks remote transmission for a few minutes and says so.

**Security.**
- All traffic (commands, audio, spectrum) is encrypted with **AES-256-GCM**; every session has new keys (ECDH P-256 exchange authenticated with the pairing key: whoever stole the key could not decrypt sessions recorded earlier).
- The **pairing key** is in the YA-CONTEST settings (impostazioni.json and its `.buona` and `.illeggibile` copies) like the radio and service passwords: do not give those files to others. To revoke access: on the server «togli l'accesso» (revoke access) for that client, in YA-CONTEST «Dimentica» (Forget).
- Numbers and keys never go into the logs: `diagnosi/remoto.log` contains only states and line measurements.
- The server's **fixed code** is handy but less secure than the temporary number: give it only to trusted people. The server suspends pairing after too many wrong codes.
- The server ports open on the internet accept only paired clients; with a VPN there is no need to open them.
- CW and PTT are always decided by the server: maximum transmit time, SWR protection (transmission blocked with high SWR, unblocked from the server), local operator with precedence.

### SDRplay in CW reception and diversity

As in NBMODES-IC8TEM, an SDRplay receiver (RSP1A, RSPdx, RSPduo…) can work alongside the radio in CW reception. It needs the SDRplay API, which is installed from the SDRplay website: it is not included in YA-CONTEST. It is turned on in **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Settings › Radio, keyer and audio… › SDRplay in CW reception), with the CW decoder on.

- The SDR follows the radio's frequency on its own. Its centre sits 25 kHz to the side of the signal, so the noise at the centre does not cover it.
- **LO lock** (on by default, like the LO LOCK button in SDRuno): the SDR's centre (LO) stays put and only the channel moves; it recentres only when the frequency leaves the received band. Off: it also recentres when the signal gets close to the centre.
- The CW channel is obtained from the IQ, with the filter as wide as the radio's and at the same note (pitch).
- **Diversity** on: radio and SDR work together. The program continuously measures the delay between the two (sound card versus USB) and compensates for it; every 10 ms the decoder listens to the receiver with the better signal, and switches in less than a fifth of a second when one of the two fades. The CW line shows which one is receiving, the signal-to-noise ratio of both and the delay.
- Diversity off: the decoder listens only to the SDR.

> ℹ Note: Diversity works with the radio's audio from the sound card. With networked radios (LAN audio) the SDR can be used on its own.

**TCI and ExtIO.** There are four I/Q sources for the panadapter and the skimmers: SDRplay, IC-7610 (below), TCI and ExtIO. You choose one in **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Settings › Radio, keyer and audio… › Panadapter › I/Q source).

- **TCI (SunSDR and compatibles)**: the I/Q comes from ExpertSDR over the network, with no other programs. Enable TCI in ExpertSDR, check **Indirizzo TCI** (TCI address), then choose **TCI: ricevitore** (TCI: receiver; 0 = the first one) and **TCI: larghezza dell'I/Q** (TCI: I/Q width; 48, 96, 192 or 384 kHz). The centre of the spectrum is the one set in ExpertSDR; YA-CONTEST moves it only if the radio's frequency falls outside the received band. If the connection drops, it retries by itself.
- **ExtIO (Winrad/HDSDR DLLs, Windows only)**: in **ExtIO: DLL del ricevitore** (ExtIO: receiver DLL) enter the path of the DLL supplied by the manufacturer, 32-bit or 64-bit. The DLL is not included in YA-CONTEST and runs in a separate program: if it hangs, the log carries on. **ExtIO: finestra della DLL** (ExtIO: DLL window) shows its controls (gain, antenna, sample rate); its settings are remembered for next time.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (View › Panadapter (SDRplay / IC-7610)…) opens a separate window (it can be moved to another screen) with the spectrum (top) and the waterfall (bottom) of the whole band received by the SDR (192 kHz by default), also outside CW: if the SDR is not already on, it is turned on for the panadapter. The window opens only when you choose it: if the chosen source is missing, it uses the radio's spectrum or, if there is none, the radio's audio.

- the scale at the top is in the real frequency, also with transverters (the radio's or the SDR's);
- the **orange line** is the radio's frequency; under the mouse a dashed line gives the frequency of that point;
- **click** on a signal: the radio goes to that frequency (with the radio's transverter, to the right IF);
- **zoom**: the width menu (**all**, 100, 50, 20, 10, 5 or **3 kHz**) narrows the spectrum around the radio's frequency; also with **+ / −** or **Ctrl + wheel**. Below about 30 kHz, with an SDR or with the I/Q of the IC-7610, the spectrum is recalculated in finer detail and two CW stations 50 Hz apart are seen separately; with a spectrum already computed by the radio only the drawing is enlarged. The view follows the radio and the chosen width is kept;
- **wheel**: scale dynamic range (from 20 to 100 dB); **Shift + wheel**: base level;
- with **LO lock** on the window stays still while the radio moves within the received band; it moves only when the frequency leaves the edges.

**Split from the panadapter.** **Right click** on a point of the spectrum: the radio transmits on that frequency and stays in receive where it is (split with VFO B, via Hamlib or rigctld). The transmit frequency is the **dashed red line** (with «TX» and the frequency at the bottom and in the top bar). To turn split off: **right click on the red line** or the **Split off** button. If transmitting in the beacon segments is blocked (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Settings › Radio, keyer and audio… › Transverter › Beacon)), split in those segments is refused with a warning; in split the beacon block checks the transmit frequency, not the receive one. No split while transmitting.

**Spots on the spectrum.** Cluster spots appear above the spectrum at their frequency, as in the band map: callsign coloured by status (multiplier, dupe struck through, new), labels arranged on several rows so they do not overlap (those that find no room remain a dash on the frequency). **Click on the callsign** = QSY, callsign in the field and S&P, as in the band map; the mouse over the label tells who spotted it and the comment. The **Spot** box in the bar hides them.

**VHF contests: ON4KST chat and cluster.** With the **YA-CONTEST-VHF** module open and connected to the ON4KST chat, messages containing a frequency of the contest band («QRV 144.300», «cq 144,050 cw», «144300», also the abbreviation «.370», which applies to the current band) reach the panadapter: the station appears on the spectrum with a **purple** label and a box. In VHF contests (bands from 50 MHz up) on the right there is a **column** with the ON4KST messages with a frequency (marked KST) and the cluster spots of the band, the most recent at the top; a click on a row = QSY and callsign in the field. The **Elenco** (List) box shows or hides it. If you do not want chat text to move stations, turn off **Recognise frequencies announced in messages** in the VHF module settings.

**Speed, averaging and colours.** In the panadapter bar, and in **Impostazioni › Radio, keyer e audio… › Panadapter** (Settings › Radio, keyer and audio… › Panadapter):

- **righe/s** (rows/s): waterfall speed (from 2 to 40 rows per second);
- **media** (average): spectrum averaged over about N rows (1 = none): a calmer line makes weak signals easier to see;
- waterfall **colori** (colours): **blu notte** (night blue) (default) and **NBMODES default**, the same as NBMODES-IC8TEM, then classic, fire, greys, phosphor, rainbow; the spectrum line is green as in NBMODES-IC8TEM.
- **scala fissa** (fixed scale) (it does not adapt by itself): the **base level** (dB) is the darkest colour of the waterfall and the bottom of the spectrum, the **dynamic range** (dB) goes from the base level to the lightest colour. **base − / base +** (or **Shift + wheel**) move the base level, the **wheel** changes the dynamic range; **base = rumore** (base = noise) sets the base level once just below the current noise, then it stays fixed. The **Auto** box (off by default) makes the base level follow the noise. Level and dynamic range are saved.

On opening, the waterfall fills from the top: below it there is the lowest colour of the palette until the history reaches the bottom. With the **Always visible** box the panadapter reopens by itself with the program, in the same place, and stays on top of the main window. **View › Log above and spectrum below** arranges the two windows one above the other over the whole screen (a screen at least 1000 pixels high is needed).

**CW skimmer.** On HF and on VHF, in contests that include CW and with all four I/Q sources, while the SDR is receiving (panadapter open or CW reception from the SDR), YA-CONTEST decodes by itself the CW of the whole received band: it finds the narrow carriers above the noise (the strongest first, up to 24 at once by default), decodes each one with the classic decoder and extracts the callsigns. **On VHF they do not have to be calling CQ:** callsigns read inside a contact are spotted too, even if with the antenna turned elsewhere you hear only one of the two. That way you can turn the antenna and try to work one of them. On HF stations answering another station do not go into the band map. The choice is in **Filtri › Skimmer: anche chi è in QSO** (Filters › Skimmer: also those in QSO) (chapter 11). A station that is calling has a **solid** diamond and the label «CQ»; one that is in a contact has a **hollow** diamond and «in QSO» (it is not always known which of the two is transmitting: «IK1ABC 599012» is said by the station working IK1ABC). Every callsign is **verified**: if it is known (MASTER.SCP, locator databases, log, band map, ON4KST chat) it goes in at once; if it is unknown it goes in only if it has been read twice or is calling CQ, and it carries the «?» until it is heard again after more than a minute. Wrong copies of an already verified station on the same frequency are discarded. The locator sent right after goes next to it (SKM JN45). Skimmer spots have a **light blue diamond** (solid or hollow) in front of the callsign and «SKM» with the speed on the right; in the panadapter the label has a dashed box and in the side column the tag SKM. The frequency is the real one of the carrier (with transverters). Callsigns ending in **/B** are **beacons**, and so are all decodes in the beacon segments (144.400–144.500, 432.400–432.490, 1296.800–1296.994 MHz): in **amber**, in italics, with the word «beacon»; they are neither new nor multipliers, Ctrl+Up/Down skips them and a click only brings the radio to listen to them, without a callsign in the field. The same applies to beacons arriving from the cluster: they are recognised by /B, by the segment or by the word «beacon» in the comment. If it is off, it **turns on by itself** when CW signals are seen on the spectrum (**CW skimmer on its own** in the settings); if you turn it off by hand it stays off until the next start. The **Skimmer CW** (CW skimmer) box in the panadapter bar turns it on or off (next to it: open channels and callsigns found); in **Impostazioni › Radio, keyer e audio… › Panadapter** (Settings › Radio, keyer and audio… › Panadapter) there are also the number of **channels** and the **minimum SNR** (10 dB by default, measured in the channel of about 100 Hz). Decoding handles well signals from about 6 dB above the noise in 500 Hz; below that, or with strong QSB and irregular hand keying, it may lose characters or get them wrong: a callsign with «?» in the band map may be wrong (it is not in MASTER.SCP but a similar one is).

**SSB voices.** With the panadapter open, in contests that include SSB, the program recognises from the spectrum where someone is talking, without listening to the voice, and puts **SSB?** on the band map at that frequency. If the occupied width reaches 1500 Hz, the frequency is assigned to SSB: the mark becomes **SSB**, with the width beside it, and the occupied stretch is shown on the spectrum. A click (or Ctrl+Up/Down) takes the radio there, without writing anything in the field. The mark does not say who it is. Within 500 Hz of a station already worked in S&P and seen less than half an hour ago it turns grey, «forse IK2ABC» (maybe IK2ABC): Ctrl+Up/Down skips it, a click still goes there, because it may be another one. The grey is turned off from the **Filtri** (Filters) menu. It fades 20 seconds after the last voice and comes back if someone talks again. It is turned off from **Filters › Mark voices seen on the panadapter (SSB?)**; the seconds are changed in **Settings › Network… › Band map**. It needs signals about 6–10 dB above the noise and a spectrum at least 12 kHz wide; the frequency is accurate to within about 100–200 Hz. It also works from the VHF module panadapter.

**RTTY skimmer.** With the same four sources, in contests that include RTTY, it finds the tone pairs with 170 Hz shift and decodes up to 8 stations at once at 45.45 Bd. The callsigns go into the band map with the same rules as the CW skimmer and the comment «RTTY». The spot frequency is that of the **mark**: with one click the radio goes to the right place both in FSK and in AFSK on LSB. It is turned on and off separately with the **Skimmer RTTY** (RTTY skimmer) box, in the panadapter bar or in the settings.

**Radio spectrum with Kenwood and Yaesu.** With the source «Spettro della radio» (Radio spectrum) the panadapter shows the radio's band scope with these models too. CAT keeps working as before.

- **Kenwood TS-890S and TS-990S over the network**: the LAN connection is all you need. It is the fastest way.
- **Kenwood TS-890S and TS-990S over USB**: you need the shared port (internal bridge) and 115200 baud, both in the radio and in the settings. The TS-890S sends about one line per second: fine for watching the band, not for the skimmer. The scope must be on in the radio; on the TS-890S turn EXPAND off.
- **Yaesu FT-710**: the spectrum comes out of the same USB cable, but FTDI's **D2XX** and **LibFT4222** libraries are needed. Download them from the FTDI website (they are not included in YA-CONTEST) and enter the folder in **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: FTDI libraries). In the radio set **SCU-LAN10** to ON (OPERATION SETTING › GENERAL), turn the radio off and on again, then unplug and replug the USB cable. About 11 lines per second arrive.
- **Yaesu FTDX10 and FTDX101**: the spectrum does not come out of the USB cable. You need an adapter on the rear ACC socket, like the one from the Yaesu_ACC_Spectrum project by MM5AGM. Choose its port in **Yaesu: porta dell'adattatore** (Yaesu: adapter port): it is different from the CAT port. 25 lines per second arrive; on the FTDX101 you see the Main receiver.
- **Yaesu FTX-1 and FT-991**, **Kenwood TS-590**: they do not send the spectrum to the PC. The SCU-LAN10 network box is not supported.

> ⚠ Warning: these sources have been tested with simulated radios and, for Yaesu, with recordings from real radios, not yet with a radio connected. Check that a signal of known frequency falls in the right place.

**CW skimmer from the scope (beta).** For radios that show the spectrum but do not let you listen to it, like the IC-7300. Without an SDR, it reads CW from the lines of the band scope: Icom with the scope over USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom over the network, IP-TRX-CTRL, or the Kenwood and Yaesu radios listed above. Choose the source «Spettro della radio» (Radio spectrum): the skimmer turns on by itself when the spectrum is wider than 3 kHz, and is turned off with the box **Skimmer CW dallo scopio (beta)** (CW skimmer from the scope). With Icom radios over USB you need the «Porta condivisa» (shared port, internal bridge), 115200 baud and, in the radio, **CI-V USB Port** set to «Unlink from [REMOTE]». With DeepCW the highest readable speed is about one word per minute for each line per second (with 25 lines, about 25 words per minute); with the classic decoder, the only one on Windows 7, about half that. Next to the box you see the lines per second coming in and the highest speed.

**SDR on the radio's IF output.** Some radios have an IF output for an SDR: the Elecraft K3 at 8215 kHz. Choose SDRplay or ExtIO as the source, tick **SDR sulla presa IF della radio** (SDR on the radio's IF output) and enter the frequency in **IF della radio (kHz)** (Radio IF (kHz)). The SDR stays put on the IF even when you QSY: the program works out the real frequencies. A click on the spectrum moves the radio by the right difference, and the skimmer spots carry the stations' real transmit frequency.

- **Verso dello spettro sulla IF** (Spectrum direction on the IF): if a station higher than the radio shows up below, choose the opposite direction;
- **Tara qui** (Calibrate here): the radio shifts the IF a little with the mode and the filter. Tune a strong station accurately (in SSB and RTTY a carrier, at zero beat) and press **Tara qui** in the panadapter bar: the program measures the difference and saves it for that mode. The corrections can also be entered by hand in the settings.

**Icom 12 kHz IF (beta).** The IC-7300, IC-7300MK2, IC-705 and IC-9700 can send a 12 kHz IF over the USB cable instead of the audio. With the source «IF 12 kHz di una Icom sul cavo USB» (12 kHz IF of an Icom on the USB cable) about 10 kHz around the radio can be seen and decoded. This output comes after the filter, which is narrow in CW: so the radio receives in **AM** and goes back to **CW** for each message, then to AM again. The message therefore starts with a slight delay. CW is heard in the PC headphones, not from the radio. On leaving CW or closing the panadapter the radio goes back to how it was.

**The IF turns on and off with the mode.** When you go to CW the program reads from the radio whether the USB output is already on IF and changes it only if needed. When you leave CW it sets it back to audio (AF) and checks that the radio did it. When you return to CW the IF turns on again by itself. If the program had closed badly and the radio was left in AM, at the next start it puts it back in CW and tells you. With **Icom IF 12 kHz: anche in RTTY (beta)** all this also applies to RTTY.

**Who is calling you in split.** On HF, in RUN and with split on, the **Elenco** column of the panadapter shows who is calling you: callsign, frequency and strength. Multipliers and new stations come first; those already worked are grey, at the bottom. With a click you listen there and the callsign goes into the field; transmit stays where it is. The skimmer must be on.

**Radio audio.** Shows only the roughly 3 kHz of the filter. It is the fallback when everything else is missing; the audio skimmer works there (chapter 7).

**If the chosen source is missing or stops**, the panadapter switches to the fallback by itself. When the source comes back, the program tells you and stops the panadapter: press **Riapri con…** (Reopen with…) in the bar when it suits you.

> ⚠ Warning: the IF output and the 12 kHz IF have been tested only with simulated signals and radios. On your first try, check that a station of known frequency falls in the right place.

Closing the window turns the SDR off, if it is not needed for CW.

### IC-7610: I/Q from the USB 3 port for panadapter and skimmer

The IC-7610 has on its rear panel a **USB 3** socket that sends the receiver's I/Q: 1.92 million samples per second, i.e. about **±960 kHz** around the radio's frequency. YA-CONTEST can use it instead of an SDRplay as the source of the **panadapter** and of the **CW and RTTY skimmers**: same spectrum, waterfall, spot labels, click = QSY, right button = split, zoom. On HF you see almost a whole band; on VHF, with the radio on a transverter IF, the scale shows the true frequencies (144 MHz, not 28 MHz) thanks to the radio's transverter (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Settings › Radio, keyer and audio… › Transverter › Table per band…)). With the IC-7610 the skimmers work over about ±200 kHz around the radio's frequency (their I/Q is reduced to 480 kS/s so as not to load the PC). The diversity CW channel remains SDRplay-only.

**What you need.**

- The **FTDI D3XX driver** (the IC-7610's USB 3 socket is an FTDI FT60x chip, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). The user installs it from the FTDI site («D3XX drivers» page): FTD3XX.dll on Windows, libftd3xx.so on Linux, libftd3xx.dylib on macOS. **It is not included in YA-CONTEST** and the program loads it only if it is there; without it, the IC-7610 panadapter says it is missing and the rest of the program works as always. Icom also distributes the driver in its I/Q package for HDSDR (to be checked with the installed version).
- A **good USB 3 cable** connected **directly** to the PC, without a hub. If the device disappears after a while, reconnect the cable or switch the radio off and on again.
- The radio's CAT connected as usual (USB 2, LAN or COM): the centre of the spectrum is the frequency read via CAT.
- No other program (HDSDR or similar) must keep the I/Q port open at the same time.

**Settings** (**Impostazioni › Radio, keyer e audio… › Panadapter** (Settings › Radio, keyer and audio… › Panadapter)):

- **Sorgente I/Q** (I/Q source): choose **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: D3XX library): empty = search for the library in the standard paths; otherwise the file (e.g. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) or the folder containing it. Next to it, it says whether the library was found;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: centre offset (Hz)) and **IC-7610: spettro invertito** (IC-7610: inverted spectrum): see below.

When the panadapter opens, YA-CONTEST opens the USB 3 socket, switches on the radio's I/Q output (CI-V command 1A 0B 01) and always switches it off on closing (1A 0B 00), also when quitting the program. If the radio is not there or the cable comes off, the panadapter says so and retries by itself every 3 seconds. When the radio changes frequency the centre of the spectrum follows it and the waterfall scrolls sideways instead of starting over.

**To be checked at the first test with the radio.** Two things could not be tested without an IC-7610:

1. **Where the centre is.** YA-CONTEST takes as the centre of the I/Q the radio's frequency read via CAT (VFO MAIN). Tune a known signal (a beacon, a calibrator carrier, a CW station at zero beat) and see whether the radio's orange line falls on the signal. If the signal appears shifted by a fixed amount, write the difference in **spostamento del centro (Hz)** (centre offset (Hz)) (positive if the centre of the I/Q is above the radio's frequency). Also check whether the I/Q follows the MAIN or the SUB receiver and the frequency shown by the radio (for example in CW or with the RIT); if it follows the SUB, keep the working frequency on the MAIN.
2. **Inverted spectrum.** Raise the radio's frequency by a few kHz: the signals on the spectrum must move to the left. Or put the radio a few kHz below a known signal: it must appear to the right of the orange line. If it is the other way round, tick **spettro invertito** (inverted spectrum).

**Linux: permissions on the USB device.** Without permissions the IC-7610 shows up but does not open (the panadapter says so). As administrator create the file `/etc/udev/rules.d/60-ic7610.rules` with a line that gives access to your user's group, not to everyone (no `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Then `sudo udevadm control --reload-rules && sudo udevadm trigger`, check that you are in the group (`groups`; if missing: `sudo usermod -aG plugdev $USER` and log in again) and reconnect the cable. Instead of `plugdev` you can use a dedicated group to which only your user belongs.

> ℹ Note: The protocol of the USB 3 socket (CI-V commands on pipe 0x02, replies on 0x82, 16-bit I/Q on 0x84) is the one documented by ic7610ftdi by Christoph Berg DF7CB (MIT licence). With YA_FAKE_IC7610=1 in the environment the IC-7610 panadapter uses a simulated radio, to try the interface without a radio.

### Transverter

In **Impostazioni › Radio, keyer e audio… › Transverter** (Settings › Radio, keyer and audio… › Transverter):

- **Tabella per banda…** (Table per band…): says on which bands the radio works with the transverter, and with which oscillator (see below). The radio works on the intermediate frequency (e.g. 28 MHz) and the transverter takes it to the band (e.g. 144 MHz with a 116 MHz oscillator). The program shows, logs and sends to the cluster the real frequency; when you change frequency (bandmap, callsign field, macros) the radio receives the right intermediate frequency.
- **SDR sulla IF della radio** (SDR on the radio's IF) (on by default): the SDR connected to the intermediate frequency of the radio's transverter does the same subtraction, RF − oscillator: with 144.350 MHz and a 116 MHz oscillator the SDR goes to 28.350 MHz, not to 144.350.
- **Sull'SDR** (On the SDR): an SDR that receives behind its own transverter (takes precedence over the box above).
- **Oscillatore sopra** (Oscillator above): for transverters in which the real frequency is oscillator minus IF. In the table per band it is the **sopra** (above) box.

### Table per band: transverter, amplifier and PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Settings › Radio, keyer and audio… › Transverter › Table per band…) has one row for each band. When you change band the right row applies by itself. A band you do not touch works as always: direct radio, general amplifier and PTT timing.

| Column | What it does |
|---|---|
| Radio | diretta (direct), or with the transverter |
| Oscillatore (MHz) (Oscillator (MHz)) | the oscillator of that band's transverter (e.g. 116 for 144 MHz from 28 MHz) |
| sopra (above) | the oscillator is above: the real frequency is oscillator minus IF |
| ampli (amp) | unticked = on that band the amplifier does not work |
| W max (max W) | maximum power from the radio: a reminder when you arrive on the band, from the program or from the radio's front panel, and on connection. The program does not adjust it |
| ritardo PTT (ms), coda PTT (ms) (PTT delay (ms), PTT tail (ms)) | empty = the general ones |
| preampl. sul palo (mast preamp) | the PTT stays keyed for at least the **Ritardo minimo col preamplificatore** (Minimum delay with the preamplifier) before the signal |

The **Ritardo minimo col preamplificatore** (Minimum delay with the preamplifier) is at the top of the same window: 200 ms by default, from 50 to 1000. It applies to CW, voice, RTTY and digital modes. If with that oscillator the radio would have to go to an impossible frequency, the program says so, does not transmit and changes nothing: frequency, mode and callsign stay as before. This also applies to spots, skeds and «Da finire» (To finish) QSOs.

**Two bands with the same intermediate frequency** (for example 432 with a 404 oscillator and 1296 with 1268, both from 28 MHz): going from one to the other the radio stays put, but the amplifier and the SO2R device follow the real band. If the amplifier has to go to STBY, antennas and transverters controlled by the SO2R device change only after the confirmation. If the confirmation does not arrive you read «L'amplificatore non conferma lo STBY: antenne e transverter (SO2R) restano sulla banda di prima. Non trasmettere» (The amplifier does not confirm STBY: antennas and transverter (SO2R) stay on the previous band. Do not transmit).

### Beacons

In **Impostazioni › Radio, keyer e audio…** (Settings › Radio, keyer and audio…) the **Beacon** box (on by default) blocks transmission in the beacon segments: 144.400–144.500, 432.400–432.490 and 1296.800–1296.994 MHz (real frequency, also with the transverter). You can go there to listen and check the frequency; if you try to transmit (macros, CW, voice, TUNE) a warning appears and the radio does not go into transmission.

### PTT and delays

| PTT | How |
|---|---|
| cat | CAT command to the radio |
| dtr / rts | line of the **Porta PTT** (PTT port); empty = the CW port if CW is on DTR/RTS (e.g. DTR = CW, RTS = PTT), otherwise the CAT port |
| vox | no command from the program |

| Delay | Default | What it does |
|---|---|---|
| Ritardo PTT → CW (PTT → CW delay) | 50 ms | wait between PTT and the first CW element (radio and amp relay) |
| Ritardo PTT → RTTY (PTT → RTTY delay) | 150 ms | mark tone (AFSK) or PTT keyed on mark (FSK) before the first character |
| Ritardo PTT → voce (PTT → voice delay) | 100 ms | in the macro window; only the part the PTT has not already waited counts |
| Coda del PTT (PTT tail) | 30 ms | the PTT stays keyed after the end of the message |

Delay and tail can be changed band by band in the **Tabella per banda…** (Table per band…); where there is the mast preamplifier the delay does not go below the chosen minimum.

**PTT not released.** RF in the USB cable, or the CAT dropping while you transmit, can leave the radio in transmission. If the program asks to go back to receive and gets no confirmation, **«PTT non rilasciato: controlla la radio»** (PTT not released: check the radio) appears in red next to the frequency and the command is repeated every second until the radio answers; **Esc** tries again at once. The text disappears by itself. If it happens often, put ferrites on the cables.

**Maximum transmission time** (120 seconds by default, chapter 15): if a message or the PTT controlled by the program stays on the air longer, the transmission stops, automatic CQ included; a warning arrives 10 seconds before. The count starts again at every message and at every character typed live. The microphone and the radio's key are not touched.

**Watchdog.** Together with the program a second YA-CONTEST process starts, without a window. If the program crashes or is forced to close while it is transmitting, the watchdog puts the radio back to receive at once; if the program hangs, it does so after 5 seconds. While receiving it does nothing, and it closes with the program. With a serial port and the program completely frozen, it can act only after you close the program from Task Manager. With IP-TRX-CTRL the server takes care of it.

> ⚠ Warning: These protections have not been tested with real radios, and can do nothing if the radio no longer listens to the PC: keep the switch of the radio or of the amplifier within reach.

### TUNE

The **TUNE** button transmits a carrier for the seconds in **TUNE (secondi)** (TUNE (seconds)) (default 5, from 1 to 60). Press TUNE again, or Esc, to stop. During a message TUNE does not start; a CW macro on DTR/RTS pressed during TUNE starts at the end.

| Mode | What it transmits |
|---|---|
| CW, SSB | the radio switches to CW with key down; with the audio keyer a continuous tone at the CW pitch, the radio stays in SSB |
| CW via CAT only | steady carrier in RTTY, on mark, with PTT |
| RTTY | in AFSK the mark tone only; in FSK the PTT keyed with the line idle on mark |

At the end of tuning the radio returns to the previous mode.

### Amplifiers

**Amplificatore** (Amplifier) section of the radio window:

| Model | Connection |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM S series (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, or network |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, or network |
| FlexRadio PowerGenius XL | network |

The status appears in the bottom bar: OPER/STBY/TX, band, power, SWR, temperature and any fault (with ⚠, in alarm colour). **Click** on the status: OPER/STBY. **Ctrl+click**: alarm reset. With **Banda automatica** (Automatic band) the amp follows the radio's band, never during transmission. With an SPE Expert the **right button** opens its panel.

**Pannello SPE Expert** (SPE Expert panel) (Impostazioni › Pannello SPE Expert… (Settings › SPE Expert panel…)): OPER, STBY, TUNE, antenna, input, L/M/H power, display backlight, power-off, and the meters: power, antenna SWR and SWR before the ATU, voltage, current, temperatures. While transmitting only STBY and backlight work; TUNE only in STBY. If the amp does not show the effect of a key the program says so and does not repeat it: look at the display. With the Taurus 1.0K there are only OPER/STBY, backlight and meters. It is removed with **Pannello SPE Expert** (SPE Expert panel) in the Amplificatore (Amplifier) section.

**Accendi…** (Power on…) switches on the Expert from the PC with the USB cable only, after a confirmation. Not over the network, not with RS-232, not with the Expert 1K-FA nor with the Taurus 1.0K.

> ⚠ Warning: Power-on from the PC has never been tested on a real amplifier.

> ⚠ Warning: The amplifier protocols have been tested with simulators built from the official documents, not with a real amplifier. Details in `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Amplifier bands

The amplifier works only on the **allowed** bands: those the model covers, minus those you exclude in **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Settings › Radio, keyer and audio… › Amplifier › Bands excluded for the amp) (for example 6 m without an antenna, or 60 m if you do not want the amp there: on the Italab 60 m goes through the 40 m filter and it is your choice). A band without the **ampli** (amp) tick in the **Tabella per banda…** (Table per band…) is excluded too.

| Model | Bands covered |
|---|---|
| ACOM S series, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, 60 m included |
| ACOM 2000A | 160–10 m, without 60 and 6 m |
| PowerGenius XL | 160–6 m, without 60 m |

When the radio goes to a band that is not allowed, according to **Fuori dalle bande ammesse** (Outside the allowed bands):

- **STBY automatico** (Automatic STBY) (default): the amp goes to STBY and you transmit without it; no band command is sent for that band. Before every transmission by the program (CW, RTTY, voice, CW keyboard) the program waits for the amp to confirm STBY: if it does not confirm within one second, it does not transmit. On an allowed band too it waits up to one second for the amp to confirm the band: if it does not confirm, the program puts it in STBY and transmits with the radio alone.
- **Blocca la trasmissione del programma** (Block the program's transmission): no PTT until you go back to an allowed band.
- **Solo avviso** (Warning only).

With **Rimetti OPER** (Restore OPER) the amp goes back to OPER by itself when you return to an allowed band, but only if the STBY had been set by the program, with no alarms and after the amp has confirmed the right band. Never band, STBY or OPER commands while transmitting. A band change or an STBY requested while transmitting is carried out as soon as you are back in receive.

The contest bands **never block** the amplifier: outside the contest you also operate for awards, WARC and 60 m included. With **Avvisa quando la banda non è del contest aperto** (Warn when the band is not in the open contest) only a warning appears.

> ⚠ Warning: The program controls only the transmissions that go through it. Foot-switch PTT, VOX or a key connected to the radio, and amplifiers that follow the radio by themselves (CAT, BCD, Flex), escape that control: the program can only put the amp in STBY. After a band change wait until you read STBY before pressing the PTT. A safe block needs hardware (for example the INHIBIT line of the KPA500 and the KPA1500).

#### ACOM 2000A: warm-up, high voltage and «not responding»

At switch-on the 2000A tubes warm up for **2 and a half minutes** (ACOM manual, sec. 4.1; less if you switch it back on within a minute of switching off). During this time the amplifier stays in STBY and you transmit with the radio only.

- The bottom bar shows **RISCALDAMENTO 2:13** (WARM-UP 2:13) with the countdown. The count starts from the amplifier's «power on done» message, or from the switch-on pulse sent by the program.
- **OPER stays blocked** until the amplifier confirms the high voltage: «HV ON» message, switch to OPERATE, or a high-voltage reading above 1000 V. If the count reaches zero without confirmation, the bar shows **RISCALDAMENTO: attesa alta tensione** (WARM-UP: waiting for high voltage) and OPER stays blocked. A click on OPER shows the reason.
- If the program connects to a 2000A that is already on, the high voltage arrives within a couple of seconds from the readings (the «pl» pair in the standard readings). Until it arrives, the bar shows **HV non confermata** (HV not confirmed).
- After switch-off (command or remote-control button) **RAFFREDDAMENTO** (COOLING) appears with the minutes elapsed: the fans run until the amplifier switches itself off.

**Amplificatore non risponde: è acceso?** (Amplifier not responding: is it on?) If the amplifier (ACOM S or 2000A) sends nothing for 5 seconds, this warning appears. If the program can switch it on (DTR/RTS lines, both by default), the warning has the **Accendi** (Switch on) button: it sends the pulse on the port's DTR/RTS lines (3 seconds for the 2000A, 1 for the S). The 2000A protocol has no switch-on command: a cable bringing DTR/RTS to the power-on input is needed. While the amplifier is silent, a **click on the amp status** also switches it on instead of toggling OPER/STBY. After a commanded switch-off the warning does not appear, but the click to switch on remains.

**2000A error messages.** The amplifier sends errors as a number (Exx) and a parameter. Neither the protocol nor the official manual says which text each number corresponds to, so the bar shows «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Error Exx (parameter yy): the message is on the ACOM remote-control display). The real text is on the display. Below, the messages of table 8-1 of the ACOM 2000A manual (July 2020), translated, with the suggested remedy. The warnings V1–V4 (remove drive, drive too high, user data lost, battery warning) already have their name.

| Message on the display | In English | What to do |
|---|---|---|
| ADC - OVERFLOW | A/D converter over range | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | antenna control unit fault | check the cable between the INTERFACE socket and the antenna unit |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | antenna relay closed (or open) when it should not be | CTR |
| ARC FAULT | arc discharge | try again; check cable, switch, antenna and ground (loose contacts, insulation) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | automatic protection: drive removed | drive was not removed within 10 s of «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | band switch fault | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | bias fault or bias voltage too low | SP5; CTR |
| CAT CONNECTION FAULT | CAT connection fault | check the CAT cable and the CAT settings of amplifier and radio |
| COVER INTERLOCK OPEN | cover safety interlock open | check the cover; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF present at the wrong time | power induced by a nearby transmitter? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | drive frequency out of range | check the radio frequency; SP5 |
| DRIVE POWER TOO HIGH | drive too high | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | excessive screen grid / plate current | RPA |
| FREQUENCY VIOLATION | frequency not allowed | the dealer's enabling for that band is needed (licence) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | exhaust air of the front / rear tube too hot | air inlets (rear) and outlet (above the tubes) clear; RPA |
| G1: EXCESSIVE GRID CURRENT | excessive control grid current | RPA |
| G2: CURRENT TOO HIGH | screen grid current too high | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | screen grid circuit fault | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | screen grid voltage too high / low | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | heater current / voltage out of limits | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | heaters on before the waiting time started | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | high voltage too high / low | RETE |
| HV TOO LOW AT POWER ON | high voltage too low at switch-on | check the transformer connection (ACOM manual, sec. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | screen / control grid / plate current present when it should be zero | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | input relay closed when it should be open | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | LOAD / TUNE capacitor fault | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | stored data lost: check the battery | ACOM manual, sec. 8.2 |
| LOW BATTERY DATA IS IN DANGER | low battery, data at risk | ACOM manual, sec. 8.2 |
| LOW AIRFLOW | insufficient airflow | air inlets clear; RPA |
| LOW GAIN | low gain | RPA; check the cable between the radio output and the amp input |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | microprocessor conflict / QSK fault | SP5 (for QSK also CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | motor voltage too high / low | RETE (too low: also check the transformer) |
| REFLECTED POWER TOO HIGH | reflected power too high | check cable, switch, antenna and ground; adjust the antenna for minimum SWR or use a tuner; try another antenna; RF induced by a nearby transmitter? |
| REMOVE AND REDUCE DRIVE POWER | remove and reduce drive | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF on the plate / grid when it should be zero | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | screen voltage present before the end of the wait | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | internal supply out of limits | RETE |

Abbreviations: **SP5** = switch the amplifier off for 5 minutes and try again; **RPA** = reduce the radio drive and do AUTO TUNE; **RETE** = check the mains voltage and that it matches the voltage selector; **CTR** = check the control cable from the radio to the KEY-IN input.


### Rotators

One to four rotators, in **Settings › Antenna rotators…**. The rotator configured in previous versions automatically becomes rotator 1. Without rotators the main window stays as it was.

| Type | Connection |
|---|---|
| YA-ROT on this PC | UDP commands on port 12000 and return position on 12001 (in YA-ROT the «PstRotator» listener must be active) |
| YA-ROT network server | rotctld protocol: port 4533 for the first rotator, 4534 for the second… |
| Remote station (IP-TRX-CTRL) | rotator 1–4 of the server, or all together, on the same connection as the radio (server 0.6.5 or later) |
| Hamlib | Hamlib rotator model and port |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | serial port |
| PstRotator | UDP commands (default 127.0.0.1:12000) |
| N1MM format | UDP, port 12040 |

**For each rotator**: name, colour (needle and lobe on the map), **bands served** (none ticked = all), lobe width, bidirectional antenna, reading correction, **offset** for when they turn together (180 = antenna mounted backwards), elevation (if the rotator has it). The **ramp** makes the rotator start and stop gently: 50% speed, then 75%, then 100%, and the reverse before arriving, with the seconds of each stretch as you choose. It works with the Yaesu GS-232B and with rotctld (YA-ROT server): the other controllers have no speed command. The lobe is used for the map, for the «outside the beam» warning and for automatic rotation; from 50 MHz up, with the VHF module open, the width per band written in the module applies.

**Panel.** A row below the radio strip: on the left the controlled rotator (**All** = those of the band in use; when you change band it goes back to All and no antenna moves), the degrees to type by hand (with elevation: `120/35`), **±°** (steps of 1, 2, 5 and 10 degrees in both directions: clicks in a row add up), **→ DX**, **LP** (long path), **⟲** and **⟳** (free rotation) and **STOP**; then a box for each rotator with the compass rose, the position, the target and, if there is more than one, its own **→ DX** and **STOP**. If no rotator serves the band in use, the panel says so. It is turned off in the **Options** tab. With **free rotation** the antenna turns that way until you press STOP, or up to the end stop or the edge of a forbidden sector; a rotator that reports its position is needed. From 50 MHz up, next to STOP, a warning appears when the typed station is outside the beam, or the direction suggested by the VHF module: **Turn** takes the antenna there. With **Strong wind** turned on in the options (off by default) the program reads the wind from Open-Meteo every quarter of an hour and, above the threshold, suggests putting the antenna in line with the wind; it does not move it by itself. If the VHF module's listening tour stops because you turned the antenna some other way, **Tour paused** appears with **Resume** and **Back to …°**: the antenna moves only with the click.

| Key | What it does |
|---|---|
| Alt+L / Alt+Shift+L | turns the rotators of the band toward the station in the callsign field / long path |
| Ctrl+Shift+B | **stops all rotators** |

After a **STOP** the program says «fermo» (stopped) only when it sees that the antenna is still. If the STOP does not get through it repeats it for two minutes and tells you; if the antenna is still turning after three STOPs, cut the power to the controller. EasyComm I has no STOP command.

**Forbidden sectors.** They are written one per line, in degrees and clockwise, with a name if you like: `120-150 tetto del vicino`. A second range on the same line, or a name containing two numbers joined by a hyphen (`casa 12-14`), is refused. The earlier form, without names and with the semicolon (`300-20; 90-110`), is still fine. They are shown in red on the compass roses and on the map (they are removed in the **Options** tab), and the listening tour skips the stops that fall inside them. The rotator does not go there and, if directly controlled, chooses a way that does not cross them; if there is none, it does not move and the program says which sector prevents it. With YA-ROT, PstRotator, the N1MM format and the remote server only the target is checked, because they decide the way.

**Safety.** If the rotator is commanded but the position does not change for 10 seconds, or it has been turning for more than 120 seconds, the program stops it and warns you (**Rotator stuck** and **Longest turn**, 0 = check off). This needs a rotator that reports its position.

After a safety stop, automatic rotation, Moon and listening tour no longer move that rotator until you turn it by hand the first time; STOP is not enough. The program reminds you: «Rotore …: fermato per sicurezza. Prova prima a girarlo a mano» (Rotator …: stopped for safety. Try turning it by hand first).

If the rotator does not start at all, the command may have been lost: the program repeats it twice, with a warning, before stopping the rotator. The total time before the stop stays the same.

> ⚠ Important: The STOP and the program's checks do not replace the rotator's end stops.

**Automatic rotation** (**Options** tab): chosen separately for HF, for 50 and 70 MHz and from 144 MHz up, among **never**, **only if outside the beam** and **always**. On HF the default is **never**, and whoever had it on before finds it again from 50 MHz up. When the locator of the station in the callsign field is known (typed, from the call history or from the KST chat), after 1.2 seconds without typing the rotator turns toward it; it does not move for differences below 3°. While you are calling CQ (RUN) it never turns by itself, on any band: «outside the beam» appears with **Turn** (on HF only if automatic rotation is on for that band). While you transmit, even with the PTT pressed by hand, it does not start. After a STOP or a manual command (degrees, **→ DX**, free rotation) the antenna does not start again by itself for that station, not even if you correct its callsign: the panel says «… is at 45°: outside the beam» with **Turn**, and automatic rotation resumes with the next station. Nor does it start for a station taken back from the «Da finire» (To finish) QSOs. From 50 MHz up, without a locator, the direction stays unknown. In Moon contests it never turns by itself: there you have **Moon**, in the rotator panel. With one click the antenna tracks the Moon, in azimuth and, if the rotator has it, in elevation, moving every 2° (step and minimum elevation are in the options); if the Moon is low it waits for it to rise. STOP, or any other command to the rotator, switches tracking off. The button appears in contests with EME or MOON in the name, such as the ARRL EME.

**Travel and overlap.** Start and end of travel are 0 and 360° by default. Some rotators turn beyond a full circle, up to 450° (e.g. Yaesu G-450/G-800/G-1000 with the GS-232, many SPIDs): with **End of travel** above 360 the program takes the **shortest way** from the current position. If the antenna is at 400° (i.e. 40° in the overlap) and you ask for 30°, the rotator goes to 390° instead of turning back 370°; from 350° towards 10° it passes north and stops at 370°. Applies to GS-232, SPID, EasyComm and Hamlib (check that the model accepts more than 359°). **North-passing (end stop at South)** is for rotators that cross north; their overlap is at South and is entered in **Overlap at South** (SPID, EasyComm and Hamlib; not the GS-232). The guided check asks for end stops, overlap and sectors for each rotator, and has **Test: turn by 10°**, which starts only with a click. YA-ROT, PstRotator and the remote server handle the travel themselves.

### SO2R: OTRSP device

YA-CONTEST controls SO2R switches with the **OTRSP** protocol (Open Two Radio Switching Protocol by K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI and the like. It is set in **Impostazioni › Radio, keyer e audio › SO2R** (Settings › Radio, keyer and audio › SO2R).

| Box | Default | What it does |
|---|---|---|
| Dispositivo (Device) | none | OTRSP |
| Porta COM del dispositivo (Device COM port) | | serial port (also virtual) of the switch |
| Velocità (Speed) | 9600 | 9600 8N1 according to the protocol |
| Cuffie (Headphones) | only the radio with focus | mono (RX1/RX2), stereo with radio 1 on the left (RX1S/RX2S), reverse stereo (RX1R/RX2R) |
| Banda al dispositivo (Band to device) | off | at every band change sends BAND1 and AUX1 with the Yaesu BCD code (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), for the auxiliary outputs used as band decoder |

What the program does:

- At start-up it asks for name and firmware (**?NAME**, **?FW**) and shows them in the bar; some devices do not answer, and the commands are sent anyway. Then it sends **TX1** and the headphone choice for the radio with focus.
- **Before every transmission** by the program (CW, RTTY, voice, TUNE) it brings the transmit focus to the transmitting radio (TX1/TX2) and waits 20 ms for the relays. **Never during transmission**: the command is refused.
- The headphones follow the radio with focus, in the chosen mode. If the device cannot do stereo, or reverse, it uses what it can do (protocol rule).
- If the device asks to interrupt transmission (event **$AB**, for example because you switched radio from its panel during PTT), the program interrupts it.
- PTT and CW can go through the RTS (PTT) and DTR (CW) lines of the same port: choose that port for PTT (rts) and for CW (dtr) in the **Trasmissione** (Transmission) tab.

**Manual test**: the **Prova manuale…** (Manual test…) button opens a panel with TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, the AUX1 output and the queries «?» (ping), ?NAME, ?FW, ?TX and ?RX. Below is the log of what goes through the port. It uses the device already on, or opens the port chosen in the window.

> ⚠ Warning: Today YA-CONTEST controls **only one radio**: focus is always on radio 1, and radio 2 can only be tried from the manual panel. For full SO2R the second radio (CAT), the second entry line, the keys to swap focus and stereo (like DXLog's Ctrl+Alt) and alternate CQ between the two radios are missing. The protocol has been tested with a simulated device, not with a real switch.

## 11. Cluster and spots

In **Impostazioni › Rete…** (Settings › Network…), section **Cluster / RBN / skimmer**, choose a node from the list: 58 public nodes with CW/RTTY skimmer (file `data/clusters.csv`), first the RBN servers, then the Italian nodes, the European ones and the rest of the world. Next to the name is the skimmer type. Or choose one of your two **indirizzi tuoi** (your own addresses) (host:port). With **Connetti all'avvio** (Connect at startup) the program connects with your callsign; it is off by default. If the cluster sends nothing for 15 minutes the program reconnects by itself and says so in the bottom bar.

| Activity | Recommended node |
|---|---|
| CW contests | a nearby node with CW skimmer |
| RTTY contests | `telnet.reversebeacon.net:7000`, or a cluster with RTTY enabled (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

In a contest the RBN stream is hundreds of spots per minute: better a nearby node with server-side filters. The filter commands are in `docs/CLUSTER.md`.

### The bandmap

The **Bandmap e cluster** (Bandmap and cluster) pane shows the spots on the current band at their frequency, with no limit on their number (a spot disappears only when it expires, by default after 30 minutes), on a vertical ruler as in QARTest:

- **ruler on the left** with the frequencies; **click on the ruler**: the radio goes to that frequency (the tooltip under the mouse says where);
- **orange line**: the radio's frequency; the band map follows it;
- **«CQ» mark** with a dashed line (HF only): where you were calling; a click goes back there in RUN, like Ctrl+Q;
- **faint «non chiamata» mark** (not called): a station typed in S&P and left before calling it (chapter 5). It does not go to the cluster;
- **wheel**: scrolls the band; **Ctrl + wheel** or the **+ / −** buttons in the title: zoom (the choice is kept);
- nearby labels do not overlap: they move down one line, with a dash pointing to the real frequency;
- in all automatic layouts the band map is the first column on the left;
- **Ctrl+A**: shows or hides the band map (in the large layout the column closes and the log widens);
- in **Impostazioni › Rete…** (Settings › Network…), section **Band map**: the **order** (frequencies increasing or decreasing from top to bottom) and the **free spaces**: if the box is ticked, the parts of the band at least 500 Hz (CW, RTTY, digital) or 3.5 kHz (SSB, AM, FM) away from any spot are coloured with the chosen colour (default transparent green, #3338B000); both values are changed there. They are worked out only from the spots received: a gap without spots is not necessarily free on the air. On VHF and UHF the beacon segments are left out, and so is what lies beyond the band (146 MHz on 2 m) and, in phone, the lower CW and EME part (below 144.150). From 50 MHz up, in phone, the distance depends on the strength seen on the spectrum: 3 kHz from weak voices, up to 10 kHz from very strong ones. If the automatic CQ starts near the calling frequency (e.g. 144.300) a warning appears, but the CQ starts anyway. In the same section you choose **how long the spots stay**, from 5 to 240 minutes: one duration for those written by people (cluster and chat) and one for the automatic ones (RBN and skimmer), by default 30 and 30. The same duration applies to the panadapter. If with the RBN the band map is too crowded, lower the second one;

- colours as in N1MM: in green the stations worth at least two different multipliers, in red those worth one, in light blue the new ones, in grey struck through the dupes; in dim grey (not struck through) the stations the rules do not let you work (ARRL DX from Italy: anyone who is not W/VE). They stay visible, count as occupied frequencies in the free gaps for CQ and Ctrl+Up/Down skips them; the status is recalculated against the log at every change, by band and by mode; Multipliers stand out: callsign on a solid green or red background.
- **the spot comment counts**: the program reads in it the exchange values the open contest needs and uses them to tell whether the spot is a multiplier. It recognises IOTA references («IOTA EU-123», «EU123», «EU-123 Isle of X»), locators («JN61FW»; with two locators in the form «IO91<ES>JN70» the second one counts, that of the spotted station), CQ zones («Z14», «zone 14», «CQZ 14») and ITU zones («ITU 28»), the codes of the contest's lists (provinces, US states, VE provinces, sections…) when there is only one in the comment or the keyword is there («PROV NA», «STATE IN», «DOK P03»). Common words that look like codes (IN, OR, ME, NA, TO…) count only after the keyword. What a spot said stays known for the station even when a later spot arrives without a comment (e.g. from the RBN); if the comment says nothing, the log, the call history, the country (IOTA) and the known locators apply;
- in IOTA contests the reference read is shown next to the callsign; if the multiplier is already worked in the spot's mode but missing in the other mode on the same band, **→SSB** (or **→CW**) appears, and when the spot arrives a short message at the bottom («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). This applies to all contests whose multipliers count by mode;
- spots on bands outside the contest are not taken in; spots in modes outside the contest are not shown (the mode is the one declared by the spot, otherwise it is deduced from the frequency);
- **one entry only**: of each station only the latest spot per band and mode stays; if two spots are within 1 kHz the more precise frequency is used. Uncertain spots («forse …» (maybe …)) do not have the solid background of the multipliers;
- **click** on a spot: QSY, callsign into the field and switch to S&P, as in N1MM. The radio also takes the **mode of the spot**, if the spot states it, if the contest has only one mode, or if the frequency is in a clear-cut part of the band (20 m: CW up to 14070, SSB from 14112; 144, 432 and 1296 MHz: CW below .150, SSB from there up), and only if the contest includes it; in uncertain parts the mode does not change;
- **split and RIT** are turned off when you go to a spot, type a frequency or change band; when you turn the VFO they stay. If the comment says where the station is listening («UP 2», «DN 1», «QSX 14205») the spot shows it, and **a second click on the same spot turns on split** on that frequency. «UP» without a number means 1 kHz in CW and digital modes, 5 kHz in phone;
- **Ctrl+Up / Ctrl+Down**: previous or next spot on the band, skipping dupes, «forse …» (maybe …) spots and those hidden by the filters;
- **right-click** on a spot: remove it, or **… è di…** (… is from…) to give the station the right country (chapter 5);
- **while transmitting** (CW, RTTY or voice message, CW keyboard, PTT closed, or the radio saying it is in TX, also with the microphone PTT or the foot switch) clicks on spots and on the ruler, Ctrl+Up/Down, clicks on the labels and the panadapter spectrum and QSYs requested by the VHF module **do not move the radio**: only the warning «In trasmissione: QSY bloccato» (Transmitting: QSY blocked) appears. So a careless click does not change frequency (and amp or band decoder band) while RF is going out. The listening tour and automatic rotation stop too. If the radio always appears to be transmitting, turn off **Trasmissione letta dalla radio** (Transmission read from the radio) (chapter 15).

**Filters.** The **Filtri** (Filters) button in the band map title opens a menu; the choices are kept from one start to the next and also apply to the panadapter labels (and the VHF module panadapter) and to Ctrl+Up/Down:

- **Show worked stations on their frequency**: stations worked in S&P stay on the band map where you worked them, for the time chosen in **Keep worked stations for** (default 1 hour). If a cluster spot places them elsewhere, they move at once. QSOs made in Run are not marked: there the frequency is yours;
- **Mark voices seen on the panadapter (SSB?)**: see the panadapter;
- **Voci dove c'è un collegato: in grigio («forse…») e saltate con Ctrl+Su/Giù** (Voices where there is a worked station: in grey («maybe…») and skipped with Ctrl+Up/Down): on by default;
- **Discard FT8 and FT4 spots**: on by default, removes the spots that the FT8 skimmers of some clusters send by the dozen on the same frequency. They are recognised by mode, comment or frequency. It does not apply if you are working in FT8 or FT4 or in a digital-only contest;
- **Nascondi i doppi** (Hide dupes);
- **Nascondi i già collegati (banda e modo)** (Hide already worked (band and mode)): also the stations the rules would allow to be worked again;
- **Solo moltiplicatori** (Multipliers only);
- **Nascondi oltre 800 km (dai 50 MHz in su)** (Hide beyond 800 km (from 50 MHz up)): off by default; the km are changed in **Impostazioni › Rete…** (Settings › Network…). Stations without a known locator stay, and so do those who have written to you in chat or have a sked with you;
- **Un posto solo per stazione, banda e modo; salta gli spot «forse…»** (One entry only per station, band and mode; skip the «maybe…» spots): on by default;
- **Andando su uno spot metti la radio nel suo modo (CW, SSB, RTTY)** (When going to a spot put the radio in its mode (CW, SSB, RTTY)): on by default;
- **Cambiando stazione spegni split e RIT, e proponi lo split degli spot «UP»** (When changing station turn off split and RIT, and suggest split for «UP» spots): on by default;
- **Skimmer: anche chi è in QSO** (Skimmer: also those in QSO): whether to show also the stations that this PC's skimmer hears answering another one, without calling CQ. It is chosen separately **on HF** (off by default) and **from 50 MHz up** (on by default);
- **Punti minimi** (Minimum points): only spots that would be worth at least those points (stations that cannot be worked disappear);
- the **sources**: cluster spots, RBN and cluster skimmers, this PC's skimmer, ON4KST chat (panadapter only);
- **Mostra tutto** (Show all) removes the filters.
- **Alert me when I am spotted**: an alert when your callsign appears on the cluster while you are calling CQ, and in particular if the frequency or the callsign are wrong. It is on by default. If the rules of your category forbid the cluster, do not use it.

With a filter on, the button is bold and says how many spots it hides, e.g. «Filtri (12)». The grey stations that cannot be worked stay visible until a filter removes them. Hidden spots **still count** as occupied frequencies in the free CQ gaps: a hidden dupe does not make a free gap appear where someone is on the air.

Without a cluster the pane says «Cluster non collegato: Impostazioni › Rete.» (Cluster not connected: Settings › Network.).

**Sending a spot.** The `{SPOT}` macro (default CW F10) sends `DX frequenza nominativo` (DX frequency callsign) for the callsign in the field. **Alt+F3** does the same; with the field empty it sends the last QSO made here, with **its own** frequency, if it is less than 10 minutes old. **Ctrl+Alt+F3** spots yourself: in contests where the program knows it is forbidden it asks for confirmation first (**Manda lo stesso** (Send anyway) or **Annulla (Esc)** (Cancel (Esc))); in the others check the rules yourself.

### Band openings (from spots)

**View › Band openings (from spots)…** shows, for each HF band of this position and continent, how many different stations have been heard from your continent in the last 10 minutes and the trend of the last 3 hours. With at least 5 stations the band is highlighted: it is open. A click on the band takes the radio there. It needs the cluster connected, preferably with the RBN.

### Where am I being heard (RBN)

**View › Where am I being heard (RBN)…** shows which skimmers hear your CQ: for each band of this position and continent how many there are in the last 15 minutes, the median strength and the trend over the last 3 hours. Below is the list of skimmers, strongest first. It helps you choose band and antenna, or see whether it is worth changing frequency. Skimmers hear only CW and RTTY, and you need a cluster node that sends RBN spots.

## 12. Multi-operator

Several copies of YA-CONTEST on a network share the log, with transmit interlock. It is set in **Impostazioni › Rete…** (Settings › Network…), section **Multi-operatore (più PC in rete)** (Multi-operator (several networked PCs)).

1. All stations open the same contest.
2. On one station: **Collega più postazioni** (Link several stations) on, **Questa postazione** (This station) = principale (main).
3. On the others: secondaria (secondary), with the **Indirizzo della principale** (Main station address) (e.g. 192.168.1.10).
4. **Nome della postazione** (Station name) different on each (e.g. RUN1, MULT; empty = PC name). If two PCs have the same name, the second one is refused with a message telling you to change it.
5. Same **Porta TCP** (TCP port) (default 12070). The **Parola segreta** (Secret word) is created by the main position itself: do not type it on the others.
6. **Trasmettitore** (Transmitter): 1 (run) or 2 (mult / TX2).

**Letting a PC join.** The first time, a secondary position asks to join: at the top, on both PCs, the same 6-digit code appears. If it matches, press **Accetta** (Accept) on the main position. The PC receives the word and stays among the **PC di fiducia** (Trusted PCs) (**Impostazioni › Rete…** (Settings › Network…)): from then on it joins by itself. After a **Rifiuta** (Refuse) that PC does not insist: **Chiedi di nuovo** (Ask again) tries again.

If a trusted PC presents a different key, the network stops and asks: **È lo stesso PC** (It is the same PC) only if you have reinstalled it or put an older version on it. **Togli** (Remove), on the main position, takes a PC out and changes the word; the others receive the new one by themselves.

A PC with an older version does not know how to ask: update it, or copy the word to it by hand (**Mostra** (Show) or **Copia** (Copy) on the main position). Update all the PCs together, never during a contest.

The QSOs and QTCs of each station arrive in the others' logs; edits and deletions too. An already filled log starts with the first synchronisation. The connection status appears in the bottom bar. Next to the log there is the `.multiop.json` file with the sharing status. In contests with a serial number, the number is **reserved from the main station** when you send the exchange (in phone, when you move from the callsign to the exchange): that is the one that goes into the log and, as long as the network works, two operators never send the same one. If the QSO is not completed, the number stays as a gap in the series. If the main station does not answer, a warning says that the counter of that PC is used.

**Different log.** If the log of a secondary position has another callsign (even if it is empty), or QSOs more than 3 hours away from those of the network, no QSO is exchanged until you choose: **Log nuovo vuoto** (New empty log) (it fills up with the network's QSOs; the present one stays in the archive), **Unisci** (Merge) (the two logs become one, for everyone) or **Annulla** (Cancel) (the position stays disconnected; **Collega** (Connect), in the strip at the top, tries again). A test log made shortly before the contest may look the same: check it yourself.

**PC clocks.** If the clock of a position and that of the main one differ by more than 2 seconds, a warning appears. The clocks are not changed: synchronise them in the operating system.

**CLEARLOG and deletions.** On a network there is only one log. **CLEARLOG** can be given only from the main position and empties everyone's log, after making a copy of it (chapter 16). A QSO deleted with Del also disappears from all of them: if another position made it, the question says which one.

### Networked positions and messages (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (View › Networked positions and messages…) (**Alt+J** or **Alt+I**, which also close it) opens a window that says what each position is doing: operator, band, frequency, mode, RUN or S&P, QSOs made, last QSO and the bands it can use (**Sue bande** (Its bands) column). Your row is highlighted; the yellow dot marks whoever is transmitting. If another position has chosen bands that are also yours, a strip at the top says so: **Va bene così** (That's fine) removes it. It does not block anything.

- **Messages.** Type at the bottom and press **Enter**: the cursor goes back to the callsign. **Alt+G** takes you straight to typing. In **A:** (To:) choose **tutti** (all) or a single position, also with a click on its row. The asterisk marks the messages written only to you.
- **Passa nominativo** (Pass callsign) sends the chosen position the callsign in the field, the frequency and the mode. Whoever receives it finds the **Vai a …** (Go to …) button and the spot in their band map.
- When a message arrives the window appears by itself and the cursor stays on the callsign. If you untick **Compare da sola quando arriva un messaggio** (Appears by itself when a message arrives), with the window closed the message is read in the bottom bar.

The messages stay as long as the program is open.

### If the main position stops

If the main position answers but does not let the PC join, the strip says «Non collegato» (Not connected) and the reason: secret word, clock, name already used, different contest. In that case **Diventa principale** (Become main) does not appear: there would be two of them.

After 5 seconds without an answer, the strip «Rete caduta dalle …» (Network down since …) appears at the top on the secondary positions. Everyone goes on logging on their own PC.

1. On **one PC only** press **Diventa principale** (Become main) and confirm: from then on it is that PC that gives serial numbers and permission to transmit.
2. The other positions on the same local network connect to it by themselves and the QSOs are merged, without duplicates. With a VPN, or if the firewall blocks the announcements (UDP, same number as the TCP port), change the **Indirizzo della principale** (Address of the main) by hand in **Impostazioni › Rete…** (Settings › Network…).
3. When the old main position comes back, it asks what to do: **Diventa secondaria** (Become secondary) or **Resta principale** (Stay main).

Serial numbers sent by two positions while the network was down are reported (**Vedi** (Show) opens the list), never changed: those are the ones the other stations copied. The network-down strip is turned off in **Impostazioni › Rete… › Rete caduta** (Settings › Network… › Network down).

### Transmission rules

With **Regole di trasmissione** (Transmission rules) set to «Automatica (dal contest e dalla categoria)» (Automatic (from contest and category)) the rules come from the open contest's rules and from the category (chapter 4):

| Category | Contest | Rules |
|---|---|---|
| single-op | all | one signal at a time; band changes only if the category limits them (e.g. EUHFC: 10 band and mode changes per hour) |
| MULTI-OP, LIMITED or UNLIMITED | all | one signal per band |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | two signals on different bands, at most 8 band changes per hour per transmitter |
| MULTI-OP, TWO | ARRL DX | as above, with 6 changes per hour |
| MULTI-OP, TWO | IARU HF | two signals on different bands |
| MULTI-OP, ONE | CQ WW CW and SSB, All Asian, ARI DX, Russian DX, SAC | run plus mult station on another band, new multipliers only; 10 minutes per band |
| MULTI-OP, ONE | CQ WW RTTY | run plus mult station on another band, new multipliers only; at most 8 band changes per hour per transmitter |
| MULTI-OP | WAE | run plus mult stations on other bands, new multipliers only; 10 minutes per band for the run only |
| MULTI-OP, ONE | CQ WPX, ARRL DX | one signal at a time, at most 10 band changes per hour |
| MULTI-OP, ONE | IARU HF | one signal at a time, 10 minutes per band |
| MULTI-OP, ONE | WW Digi | one signal at a time, at most 8 band changes per hour |
| MULTI-OP, ONE | ARRL 10 m | one signal at a time |

The other contests follow their own definition. The window says which rule applies to the open contest. The other entries in the list force a specific rule set.

Before every transmission (macro, voice, TUNE, CW keyboard) the station asks for permission; if the rules do not allow it, the transmission does not start and the bottom bar says why. The mult station transmits only if the current callsign is a new multiplier, where the rule requires it.

**TX NOT ALLOWED.** When the rule does not let you transmit, a red box flashes above the log with the yellow text **TX VIETATO** (TX NOT ALLOWED), the reason and how long is left: «20 m libera alle 18:32 · mancano 4:10» (20 m free at 18:32 · 4:10 left), «cambi finiti: libera alle …» (changes used up: free at …), «stazione mult: solo nuovi moltiplicatori» (mult station: new multipliers only), «è la banda della run» (this is the run's band), or which position is transmitting. CW, RTTY, digital modes, voice messages and TUNE are blocked, even if the network goes down; **the microphone is not**: in phone you decide. A QSO made while the rule did not allow it stays in the log and ends up among those to review (chapter 5). The box is turned off in **Impostazioni › Rete… › TX VIETATO** (Settings › Network… › TX NOT ALLOWED); the block stays.

**One operator, two PCs and two radios.** A QSO message stops the other radio's CQ, the automatic one too; to resume it press F1. If the other one is sending a QSO message, yours waits and goes out by itself when it finishes, for 30 seconds at most; **Esc** removes it. Here the other radio's signal does not make **TX VIETATO** (TX NOT ALLOWED) appear.

**Several operators on the same band.** A QSO takes priority over a CQ. If another position is in QSO, your automatic CQ stops, the transmission line says who you are waiting for («CQ: aspetto, POSTO2 è in QSO con DL1ABC» (CQ: waiting, POSTO2 is in QSO with DL1ABC)) and then it resumes by itself. The other position's QSO counts as long as it has the callsign in the field, and for 45 seconds from its last transmission. F1 pressed by hand, without automatic CQ, goes out at once. It is turned off in **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Settings › Network… › Automatic CQ and the others' QSOs).

**Who made the QSO.** Type **RUN** or **MULT** in the callsign field to say whether this PC is transmitter 1 or 2. Even with a single PC they apply to the QSOs that follow, if the category has two signals. The number goes in the last column of the Cabrillo and is corrected in **Modifica QSO** (Edit QSO).

> ⚠ Warning: The rules come from the contest definitions and contest rules change from one year to the next: check them before the contest. Multi-operator has been tested only with simulated tests, not with two real PCs on a network: do a test before the contest.

### IAC in a group: several operators, each with their own callsign

In the IAC each callsign is used only by its holder. A group can operate with a single log, from the same PC or from several networked PCs: each operator has their own dupes, their own bonuses, their own points and their own EDI files. With a section callsign (IQ) the log remains a single one, with the operators in the operators field.

**The operators.** In **Impostazioni › Operatori, ognuno col suo nominativo…** (Settings › Operators, each with their own callsign…) press **Aggiungi un operatore** (Add an operator) and enter callsign, locator, watts, name, e-mail, PClub (the ARI section code, 3 characters) and, if needed, the subcategory. If locator and watts are empty, those of the log's holder apply. At the top there are the rules to know before starting. If you correct a callsign, the holder's included, it changes in the QSOs already made and in the entries to finish, here and on the other connected positions; whoever is operating there with that callsign gets the right one. A new log is started by the holder.

**Changing operator.** Click on the callsign next to **Operatore:** (Operator:), under the fields, and choose who is operating now; or type **OPON** and Enter. From then on callsign, locator and power are theirs in the messages, in the QSOs and in the score. In the log the **Operatore** (Operator) column says whose each QSO is. When you reopen the log it starts again from whoever was operating.

**Several networked PCs.** Each QSO stays with whoever made it. But **the operators' data do not travel over the network**: callsign, locator and the rest must be entered on every PC. Only the correction of a callsign is passed on, to the PCs connected at that moment: on a PC that was disconnected, correct it there too. If a QSO arrives from an operator who is not there, **⚠ NOMINATIVO: da completare** (⚠ CALLSIGN: to be completed) appears in the **Operatore** (Operator) line: click, check callsign and locator, then **OK**. Their QSOs do not count for the others; as long as the locator is empty the km are counted from the holder's. If there is «?» instead of the callsign, enter who made those QSOs.

**Copy from previous log.** It prepares a list, **it does not log QSOs**: the rules require each operator to really make their own.

- The list shows the stations worked by the previous operator, or by another one you choose, on that band and in that round.
- A click on a station, or **Alt+D** for the first one, puts the callsign and the locator in the fields, to be confirmed. The frequency does not change and nothing is transmitted.
- Call the station and make the QSO: it goes into the log with Enter, with its own report and its own time. Then the station disappears from the list.

**One EDI per operator and per band.** **File › Prepara i log EDI per l'invio…** (File › Prepare the EDI logs to send…) writes them all together; with **File di:** (Files of:) you choose whose check to look at. Each operator sends their own. The subcategory (NEWBIE, PORTATILE) goes in the notes of the file. If you import the EDI, Cabrillo or ADIF file of an operator who is not in the log, they join the group with their QSOs; the summary before the import says so. Then check their data among the operators.

**What goes out, and with which callsign.** A QSO goes out only with the callsign of whoever made it. Where the service holds a single callsign, the other QSOs are left out and a notice says how many they are.

| Output | QSOs that go out | Callsign |
|---|---|---|
| LoTW, and QRZ from the sending window | those of whoever is operating now; for the others change operator and repeat | whoever is operating, with their own Station Location and their own QRZ key |
| QRZ, while you operate | the holder's | holder |
| Club Log | those of one operator only | the one entered in **Nominativo del log** (Log callsign); if it is empty, the holder |
| QLog, ADIF, CSV, QSL labels | all | each their own |
| UDP sending routes | all; if the route has a **nominativo di stazione** (station callsign), only the QSOs of that callsign | each their own |
| Cabrillo and summary | those of whoever is operating now | whoever is operating |
| EDI | all, one file per operator and per band | each their own |
| Online score | the score of whoever is operating now | whoever is operating |
| Copy to the station log | those of that log's callsign | the station log's one |

> ℹ Note: A warning appears if your callsign has /QRP, /P or /M, or if in a group you are in CW or in a digital mode: the rules forbid them, the program does not block. Never two operators transmitting at the same time. The **Operatore** (Operator) line is turned off with **Operatori in gruppo** (Operators in a group) (chapter 15).

## 13. Network: Club Log, QRZ, QLog, online score, WSJT-X

Everything is in **Impostazioni › Rete…** (Settings › Network…); with OK the connections restart.

### Other programs (UDP)

**Messaggi UDP come N1MM** (N1MM-style UDP messages) (to 127.0.0.1:12060): RadioInfo and spots, for programs such as HamContestMap, rotators, statistics and **network band decoders**. QSOs are sent through the sending routes. Several destinations are separated by a space, e.g. `127.0.0.1:12060 192.168.1.255:12060` (the second is the broadcast of the home network).

**RadioInfo** is sent **immediately** at every change of band, mode, transmission (start and end of TX), split or TX frequency, Run/S&P, and when the frequency moves more than the **RadioInfo subito oltre (Hz)** (RadioInfo immediately above (Hz)) threshold (default 1000 Hz; small moves add up). Rapid changes, such as the VFO turned fast, are gathered: at most 5 packets per second, and the last state is always sent. Without changes it is sent anyway every 10 seconds, like N1MM. The packet has the fields of the N1MM documentation: `Freq` and `TXFreq` in **tens of Hz** (14025.37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` and `FocusRadioNr` (1 for now), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (the operator on duty), `FunctionKeyCaption` (the last F key used), `RadioName` and `IsConnected` (the radio connected via CAT).

**Network band decoders.** Band decoders that read N1MM's RadioInfo, such as the **StationLink 8** and the **GhostBD** by HRS (Ham Radio Server), switch antennas and filters from `Freq` and `RadioNr`: add to the destination the band decoder's address (or the network broadcast) with the port it listens on, usually 12060. In StationLink the scale is «Hz per unit = 10». With immediate sending the band decoder switches a moment after the band change, not up to 10 seconds later.

**Vie d'invio dei QSO** (QSO sending routes): every logged QSO goes out on all the routes that are on, as many as you like, each with its own format, address and port (several destinations separated by «;»):

| Format | For | Notes |
|---|---|---|
| N1MM (XML) | HamConnect by HamAward (127.0.0.1:12060), N1MM and programs that read it | also QSO corrections and deletions |
| WSJT-X ADIF | station logs that receive QSOs from WSJT-X (e.g. Log4OM on 2237), other log instances | like the «Logged ADIF» message of WSJT-X |
| ADIF | logs that accept a QSO in ADIF via UDP | plain ADIF text |

The **nominativo di stazione** (station callsign) of a route replaces yours on that route: it is for an Award on HamAward, which wants the callsign of the special station. In a group in the IAC, instead, the route sends only the QSOs of that callsign (chapter 12). By default there are two routes: HamConnect/N1MM and the station log on 2237 (off).

> ⚠ Warning: Do not send a route to the same port on which YA-CONTEST receives from WSJT-X: two programs on the same machine cannot listen on the same port (except with multicast). YA-CONTEST's own QSOs that come back are ignored anyway.

**WSJT-X / JTDX / MSHV / NBMODES** (off by default, port 2237): the decodes appear in the Testo ricevuto (Received text), the QSOs logged by WSJT-X go into the log automatically («Registrato da …» (Logged by …)), with the decoded locator if the exchange does not contain it; the same QSO arriving twice is discarded. The mode follows WSJT-X only if the radio is in DATA or if there is no CAT; in CW, SSB and FM it stays the radio's. In contests without phone it follows it in SSB too. Without CAT it is WSJT-X that gives the band: 28.074 MHz is 10 metres, or 144 MHz if the **Tabella per banda…** (Table per band…) has that transverter and the contest is VHF only. If the contest does not allow that mode the QSO does not go into the log: it stays in the WSJT-X one, and a message says so. If the port is already used by another program (JTAlert, GridTracker, another logger) use the **Indirizzo multicast** (Multicast address) 224.0.0.1, the same in WSJT-X (Settings › Reporting › UDP Server): that way everyone receives. Only the programs running on this PC count; if your WSJT-X is on another computer turn on **Da un altro PC** (From another PC).

### Online score

The online score publishes your claimed score on real-time scoreboards while the contest is running. **It is off by default**: YA-CONTEST sends nothing until you turn it on.

**How to turn it on.** In two ways, as you prefer:

- for one contest only: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Settings › Data and category of this contest… › Send score), or **Impostazioni › Rete… › Questo contest** (Settings › Network… › This contest);
- for all contests: **Impostazioni › Rete… › Tutti i contest** (Settings › Network… › All contests).

New contests always start switched off, unless you have chosen **Tutti i contest** (All contests).

**What is sent and to whom.** Every **n minutes** (default 5, from 2 to 60) an XML `<dynamicresults>` message is sent, the same format as N1MM, Win-Test, DXLog and QARTest. It contains:

- callsign, operators (callsigns only) and club;
- the contest category: operator, assistance (ASSISTED or NON-ASSISTED), bands, power, mode, transmitters, station, time and overlay;
- CQ and ITU zone, section or province, DXCC prefix and locator;
- for each band QSOs, points and multipliers; then the totals and the score.

The log is not sent: no worked callsigns, no e-mail, no address. Choose the servers:

| Server | How it is sent | Account |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST to `https://contestonlinescore.com/post/`, XML in UTF-8, HTTP Basic authentication | Free profile at contestonlinescore.com/profile: **Nominativo COSB** (COSB callsign) and **Password COSB** (COSB password). The main callsign also authenticates the other callsigns of the profile. |
| **contestscope.com** (ContestScope) | No separate upload: ContestScope shows the scores that reached COSB | Ticking it turns COSB on. The ContestScope account is needed only for the personal views (MY RACE, Cockpit). |
| **contest.run** (R4WW Live Score) | POST to `http://contest.run`, same XML | Optional. Without **utente** (user) and **password** the upload is anonymous and during the contest the callsign appears partly hidden. With a registered user (free, it must match the contest callsign) the score is protected. The documented address is not encrypted. |
| **Altri server** (Other servers) | One per line, same XML (e.g. `https://hamscore.com/postxml/`), with common **Utente** (User) and **Password** | Depends on the server. |

Some contests have different names from one server to another, and YA-CONTEST adapts them by itself. For example the ARI Sections Contest becomes ARI-SEZIONI. The IARU R1 VHF becomes VHF-REG-1 on COSB and REG1-50, REG1-145 or REG1-432-UP on contest.run, according to the band of the category.

**Errors and retries.** The bar shows a warning only when the outcome changes. The warnings are in Italian: callsign or password not accepted, contest closed or not recognised, category rejected, server not reachable. Without a network, or with the server temporarily out of service, the upload is retried after 1, 2, 4… minutes, never more often than the chosen interval. Errors that do not resolve by themselves, such as a wrong password or a closed contest, are retried only at the next interval. Only the latest score counts: intermediate ones not sent are discarded. **Ultimo invio** (Last upload) shows the outcome and **Invia ora** (Send now) sends at once, with the settings already saved.

**When it is sent.** The score is sent by itself during the contest and up to 6 hours after the end. If you reopen the log later to correct it, nothing more is sent; **Invia ora** (Send now) sends it anyway, once. If the program does not know the dates of the contest, it is always sent.

> ℹ Note: Compared with previous versions the upload has moved to the format documented by contestonlinescore.com: raw XML with callsign and password. Before, a form field was sent without authentication. If you had turned on **Invia il punteggio** (Send score), the choice remains and applies to all contests. At the first startup a warning reminds you to enter the COSB callsign and password. If you had not turned it on, it stays off.

> ⚠ Warning: Some rules limit what a NON-ASSISTED station may look at during the contest. ContestScope, for example, hides band details according to the declared category. Check the contest rules.

### Backup

**Cartella di copia (anche cloud)** (Backup folder (cloud too)): for example the OneDrive or Dropbox folder, or a USB stick. Type it or choose it with **Sfoglia…** (Browse…). The log is copied every 10 QSOs and every 10 minutes to a new file, `… .copia-data-ora.yalog`; the last 5 copies of each log are kept.

If the folder is missing, when you open a new contest a yellow strip at the top offers it: **Scegli la cartella…** (Choose the folder…), **Non chiedermelo più** (Don't ask me again) or **Chiudi** (Close) (box **Senza cartella** (No folder)). If the copy stops working, for example because the USB stick has come loose, the strip says so with the reason until it works again; the open log is not touched.

### Club Log

With **Invia i QSO a Club Log** (Send QSOs to Club Log) every newly logged QSO goes to clublog.org in the **DXpedition** contest; with **Anche nei contest** (In contests too) in all contests. Without network the QSOs stay queued and are sent when it comes back. If Club Log refuses a QSO, the bottom bar says which one and why, and the others are still being sent. Needed: **E-mail**, **Password** (preferably the Club Log «Application Password»), **Nominativo del log** (Log callsign) (empty = the one of the open contest) and the **Chiave API** (API key), which Club Log provides on request to its helpdesk.

**File › Invia tutto il log a Club Log** (File › Send whole log to Club Log) sends the whole log in one file: for the first upload or after a long network outage. In a group in the IAC only the QSOs of one callsign are sent (chapter 12).

### QRZ.com

**Cerca i nominativi su QRZ** (Look up callsigns on QRZ): after a short pause in typing, name, city, locator, QSL manager and LoTW appear below the field. Full data with the QRZ XML subscription; without it, only part. **Invia i QSO al logbook QRZ** (Send QSOs to the QRZ logbook) (DXpedition, or in contests too) with the **Chiave API del logbook** (Logbook API key), which is copied from the logbook settings on qrz.com. In a group in the IAC only the holder's QSOs are sent by themselves (chapter 12).

> ℹ Note: In contests that forbid callsign databases (WRTC) the check partial uses only the callsigns already worked; N+1 and QRZ are off.

**LoTW and QRZ after the contest.** **File › Invia i QSO a LoTW e QRZ…** (File › Send QSOs to LoTW and QRZ…) sends to the two platforms the QSOs of the open log that you have not sent yet. It works for every contest and for the station log. Tick where to send and press **Invia** (Send); the outcome appears below each item, and the log keeps track of what has already gone out. In a group in the IAC only the QSOs of the operator on shift are sent (chapter 12).

- **LoTW** goes through the ARRL's **TQSL**, which you must have installed with your certificate. Choose the **Station Location** (it must be for the callsign used in the log). The certificate password, if there is one, is asked for by TQSL.
- **QRZ.com** needs the **Chiave API del logbook** (Logbook API key), found in the logbook settings on qrz.com. The QSOs go out one at a time, about two per second: 1000 QSOs take about ten minutes. **Ferma** (Stop) interrupts; next time it resumes from where you were.

Dupes and «Non contare» (Do not count) QSOs are not sent. A QSO corrected after sending goes back among those to be sent. **Invia di nuovo anche i QSO già inviati** (Also resend QSOs already sent) starts again from scratch: QRZ and LoTW recognise duplicates.

### QLog

[QLog](https://github.com/foldynl/QLog) is OK1MLG's station logbook. With **Invia i QSO a QLog** (Send QSOs to QLog) (Impostazioni › Rete › QLog (Settings › Network › QLog)) every logged QSO also goes into the QLog log, in all contests (dupes do not). **File › Invia tutto il log a QLog** (File › Send whole log to QLog) sends the whole log and skips the QSOs QLog already has (same callsign, band, mode and minute): it can be repeated without creating duplicates. There are two **Metodi** (Methods):

- **Database (qlog.db)**: YA-CONTEST writes directly into the QLog file. **File qlog.db** (qlog.db file) empty = the default one: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Browse…) for another file. Before writing YA-CONTEST checks the log schema version (tested up to 45) and the columns it needs: if it does not recognise them it does not write and says so. With **Copia di sicurezza** (Backup copy) on, before the first write of each session it copies qlog.db next to the original (`qlog.db.yacontest-data-ora.bak`, the last 5 are kept). **Prova** (Test) opens the file read-only and shows its schema.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST sends each QSO the way WSJT-X does to the **Indirizzo UDP di QLog** (QLog UDP address) (default 127.0.0.1:2237; in QLog: Settings › WSJT-X). It is the safest method while QLog is open: QLog logs the QSO by itself, with its station profile. If YA-CONTEST also receives from WSJT-X on 2237, change one of the two ports.

What goes through: callsign, date and time, frequency, band, mode and submode, reports, exchange sent and received (STX/SRX and STX_STRING/SRX_STRING), locator and distance if present, CONTEST_ID (Cabrillo name of the contest), operator, station callsign and locator, DXCC country, continent, CQ and ITU zones (from cty.dat), power, comment. ADIF fields without a column in QLog (such as the full YA-CONTEST exchange) go into QLog's «fields» field and come back out in its ADIF exports.

> ⚠ Warning: With the Database method and QLog open, the QSOs are in the file at once, but the QLog log table does not refresh by itself: QLog rereads the table when you change filter or search, when you log a QSO in QLog or on restart. YA-CONTEST writes only new rows and never touches QLog's own: **corrections and deletions made in YA-CONTEST do not reach QLog** (with either method); they must be repeated in QLog.

## 14. Exports and log submission

**File › Esporta** (File › Export) menu:

| Item | File |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = day of the first QSO), Cabrillo 3 with the contest's header and category, the claimed score and the QTCs. The same window as **Prepara il Cabrillo per l'invio** (Prepare the Cabrillo to send) opens |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | one file per band (REG1TEST), never different bands in the same file: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, in the folder you choose; if the rules want a name of their own, that one is used (Romagna: `NOMINATIVO_432F.edi`); the mode of each QSO in SSB/CW is derived from the two reports (2 digits = phone, 3 digits = CW): 1 SSB, 2 CW, 3 sent SSB and received CW, 4 sent CW and received SSB. For a mixed QSO just correct the received report. Reports ending in s, a or m (59s, 55a) stay as you typed them and do not change the mode |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (QSL labels (CSV for printing)…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Score summary…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSOs, points and multipliers per band, dupes, QTC, ODX, score |

Cabrillo specifics, according to the rules:

- LOCATION: state or section for USA and Canada, «DX» for the others; for ARI Sezioni and 40/80 the ASC code (or NM);
- RST in the exchange only if the contest requires it;
- received serial number with 3 digits («7» → «007»);
- IOTA references in hyphenated form (EU-031) in contests with an IOTA field;
- transmitter column for WRTC, for multi-two and for the multi-single categories that allow the mult station;
- CQ WW RTTY: «DX» for stations outside USA and Canada; IOTA: CATEGORY-DXPEDITION.

**Importing.** **File › Importa › Log Cabrillo, ADIF o EDI…** (File › Import › Cabrillo, ADIF or EDI log…) first shows a summary of all the chosen files: callsign, dates, QSOs that are new and already in the log, and the warnings (another contest, another callsign, outside the contest hours). With **Importa** (Import) the program makes a copy of the log next to the original and adds the QSOs, skipping those already present (same callsign, band, mode and minute; if the file has two in the same minute and the log only one, the other one goes in). In WAE contests, the Cabrillo import (including N1MM's Cabrillo) also brings in the **QTCs**, received and sent, without repeating those already there. **File › Importa › Definizione di contest N1MM (.udc)…** (File › Import › N1MM contest definition (.udc)…) adds a contest (saved in `contest` in the profile): check points and multipliers, the UDC does not describe them all. **Modifica › Annulla ultima modifica al log** (Edit › Undo last change to the log) removes everything together, QTCs included, on the other positions too.

**Importing an EDI file.** In the summary a QSO is already in the log if it has the same station and band within 10 minutes (where the mode counts for dupes, CW and phone are two QSOs). The `ERROR` lines are left out.

The log is submitted to the organiser through their website or by e-mail, with the exported Cabrillo (or EDI) file.

### Preparing the Cabrillo for submission

**File › Prepara il Cabrillo per l'invio…** (File › Prepare the Cabrillo to send…) checks the log again and prepares the file, in a single window:

- the chosen **category** and the other possible ones, with QSOs, points, multipliers and score of each and how many QSOs would be left out; **Passa a questa** (Switch to this one) changes it;
- the **claimed score**: that of your category, not of the whole log (if for example you are in 20 m, only 20 m counts);
- **where to send it** and the deadline, worked out from the rules: check it on the contest website;
- the **findings**: missing data (name, e-mail, operators), incomplete exchanges, zones at 00, QSOs outside the contest time, bands or modes not included, and what the rules check finds. Double-click on a row: correct the QSO.

**Salva il Cabrillo…** (Save the Cabrillo…) writes the file; you can save it even if there are still findings. **Ricontrolla** (Check again) does the count again. **Log inviato** (Log sent) marks in the log that you have sent it, and is removed by pressing it again; it is also in the EDI logs window.

**File › Quale categoria?…** (File › Which category?…) shows only the comparison between the categories, during the contest too. The check is turned off there or in **Dati e categoria** (Data and category): then the claimed score is that of the whole log.

**Logs still to be sent.** At startup a window reminds you of the contest logs that are finished and not yet marked as sent, with the deadline and the time left (up to 7 days after): **Apri il log** (Open the log), **Log inviato** (Log sent) or **Ricordamelo la prossima volta** (Remind me next time). It is turned off in the same window or in **Dati e categoria** (Data and category).

### Preparing the EDI logs for submission

**File › Prepara i log EDI per l'invio…** (File › Prepare EDI logs for submission…) immediately writes one EDI file for each band worked in `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (in the portable version in `profilo/EDI`; with **Cambia cartella…** (Change folder…) you choose another one), plus the report `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, and checks them as the log-checking robots do (IARU/ARI robot, VHFcc, UBN reports). At the top, the summary per band: QSOs, dupes, points, score, ODX, section and category. Below, the findings, band by band and errors first: missing, invalid or 4-character locators; locator different from the one in the databases (call history, MasterVHF, CALL3, vhf.csv: both are shown) or from the one given by the same station on another band; locator equal to yours; frequency outside the band of the file; unmarked dupes; QSOs outside the dates or longer than the contest duration; RST and serial numbers missing, non-numeric, repeated or with gaps; mode code that does not match the RSTs; invalid callsigns; incomplete header (PCall, PWWLo, PSect, PBand, RName, e-mail in RHBBS, operators for multi-operator, TName); points, totals and ODX recalculated; unusual distances on the microwaves. In Europe the locator is not changed during the contest: a QSO sent with another locator, or files of different bands with different PWWLo, are errors. A click on a finding selects the QSO in the log (double-click on the log to correct it); then **Ricontrolla e riscrivi** (Check again and rewrite). If the rules section has not been chosen, the window says so and **Dati e categoria…** (Data and category…) lets you choose it. **Apri cartella** (Open folder) shows the files ready to upload to the contest website. If you have changed an EDI file by hand the program does not rewrite it on its own: it asks **Tieni il mio** (Keep mine) or **Riscrivi** (Rewrite). A file you keep stays as it is even if you correct the log later; **Ricontrolla e riscrivi** (Check again and rewrite) asks again.

**Where to send them.** At the top there are the address to send the logs to, the deadline and the notes from the rules, with **Apri** (Open) to go to the website or to the mail. The program does not send anything by itself. If the bands expire on different days, the **Entro il** (Send by) column, next to each band, gives its date; at the top and in the startup reminder there is the nearest one. In a group in the IAC there is one file for each operator and for each band (chapter 12).

**Section and station data.** The section is chosen band by band in the table. **Stazione per banda…** (Station per band…) holds power, antenna, height and radio of each band, and applies to all contests; an empty box takes the station's single value. If the operators written in the file are not those who made the QSOs, a line says so and **Usa chi ha fatto i QSO** (Use those who made the QSOs) fixes them; **Elenco della stazione** (Station list) goes back to the previous one. The choices made band by band apply only to that log; if you change section or operators in **Dati e categoria** (Data and category), the new ones apply on all bands.

**QSOs worth 0 points.** «Non contare» (Do not count) QSOs are written as an `ERROR` line. Those made after the end, beyond the 6 hours of the category, without a locator or with a 4-character locator where 6 are needed stay in the file with 0 points, outside the totals.

The check also reports: a callsign never seen and almost the same as a known one from the same locator, a locator different from a station's usual one, callsigns longer than 14 characters, lines over 75 characters, accented letters, header entries repeated or out of order.

### Statistics and log checking

**File › Statistics and log checking…** creates web pages to publish: score, QSOs per hour and per band, continents, multipliers, countries and a zoomable map with DXCC countries, call areas, squares and IOTA groups. In contests with the locator there are also the distances and the furthest QSOs. The pages open even without the Internet and can be copied as they are to any web space.

**The open contest**: the page of your log.

**A folder of logs**: the Cabrillo, EDI or `.yalog` logs of several stations, for example those received by a contest organiser. The program recognises the contest, recalculates the scores and looks up each QSO in the other station's log. The results are:

| Result | Meaning |
|---|---|
| confirmed | the two logs agree |
| not verifiable | the other station did not send its log: the QSO counts |
| wrong callsign | the QSO is in the log of a station with an almost identical callsign: removed |
| wrong exchange | the exchange logged is not the one sent: removed |
| not in the other log | the other station sent its log, but the QSO is not there: removed |
| different band | the two stations logged it on different bands: removed |
| different time | the two times are too far apart: the QSO counts, with a warning |
| not allowed | outside the contest hours, band not allowed or not permitted by the rules: removed |

The allowed time difference and the penalty are chosen in the window. The RST is not compared. The WAE QTC lines are not cross-checked. The standings are calculated by the program, not the official result of the contest.

**Comparison of 2–4 logs from the same contest**: a page with score and QSO hour by hour, QSO and multipliers per band, off times and stations worked by only one. For each station it lists the missed multipliers, with the time and callsign of who worked them. Your own logs from different years work too. The page contains the QSO of all the compared logs: publish it only if those who made them agree.

Below each station's map, **Replay the contest** shows the contacts in the order they came in; use the slider to jump to a precise time.

In CW contests the check also lists the most frequently miscopied characters, for example 5 written H: each station's own in its private report, everyone's on the home page.

The result goes in `Documenti/YA-CONTEST/statistiche`: the `sito` folder is for publishing; the `rapporti-privati` folder has one file per station with its errors and **must not be published**: send each station its own. The pages contain no names, e-mail, addresses or precise station locators, only the square (JN70).

The IOTA groups appear on the map if you have downloaded the list (**Settings › Databases**): filled those worked on the chosen band, outline only those worked on other bands. Only the worked groups end up in the pages, not the list.

The same without windows, from the command line:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

The first command needs only `--statistiche`, the second two logs; the rest can be omitted.

## 15. Settings, one window at a time

### Bands of this position

It opens by itself the first time on each PC, never during a contest, and is reopened from **Impostazioni › Bande di questa postazione…** (Settings › Bands of this position…) (also from the **Aiuto** (Help) menu). Tick the bands you can use from here: the others disappear from buttons, spot alerts and tables, but are not blocked.

- If the radio goes to a band you have not chosen, the program follows it, logs and says so once, with **Aggiungila** (Add it) or **Nascondi** (Hide).
- QSOs already in the log are always shown and always count.
- If you close the window without answering, all the bands stay.
- To always see everything turn off **Impostazioni › Nascondi le bande che questa postazione non usa** (Settings › Hide the bands this position does not use).

### Guided check

In a new installation it opens by itself at the first start; those who update see instead, only once, a short guide with just the **new options**. It does not open during a contest. You can reopen it whenever you like from **Aiuto › Verifica guidata delle impostazioni…** (Help › Guided settings check…), and the short one from **Aiuto › Opzioni nuove di questa versione…** (Help › New options in this version…). Only the steps needed for your bands and your equipment are shown; **Mostra tutto** (Show everything) shows all 16 of them:

| Step | What it checks |
|---|---|
| Lingua (Language) | language of menus and windows |
| Stazione (Station) | callsign and locator |
| Bande di questa postazione (Bands of this position) | the bands you use from this PC, and whether the VHF module opens by itself |
| Radio | CAT connection, with the «leggi frequenza e modo» (read frequency and mode) test (it only reads) |
| Trasmissione (Transmission) | PTT, CW and RTTY, with an on-air test |
| Audio | the radio's sound card, with the level measurement (listening only) |
| Messaggi F1–F6 (Messages F1–F6) | the first six messages |
| Avvisi in gara (Warnings during the contest) | mode or band not allowed, end of the contest, voices already worked in grey |
| Contest VHF (VHF contests) | locators, half-finished QSOs, room for the CQ, and the VHF module setup wizard |
| Cluster e rete (Cluster and network) | cluster, online score and the other services |
| Rotore e amplificatore (Rotator and amplifier) | only if you control them from the PC: bands of each rotator, end stops, forbidden sectors and the 10° test |
| Banche dati e ora (Databases and time) | cty.dat, MASTER.SCP and the PC clock |
| Copia di sicurezza (Backup copy) | the folder for the copies of the log |
| Aggiornamenti (Updates) | whether to look for them and install them automatically |
| Funzioni facoltative (Optional features) | free entry, Space skipping the reports, replay of the last 30 seconds, distant spots hidden: all off by default |
| Riepilogo (Summary) | what is left to check |

Next to each step there is ✓ (fine), **!** (to be checked) or **–** (not used). **Avanti** (Next) (also Enter) and **Indietro** (Back) move between steps; **Salta questo passo** (Skip this step) goes on and the summary reminds you of it; **Finisci dopo** (Finish later) (or Esc) closes, and at the next start it continues from there; **Non mostrarla più** (Do not show it again) turns it off. The choices are those of the windows in this chapter: the guide opens the same windows. At the first start it can also be turned off from **Impostazioni › Verifica guidata al primo avvio** (Settings › Guided check at first startup). In the short guide **Finisci dopo** (Finish later) remembers the step, but the guide does not reopen by itself: you find it in **Aiuto** (Help). It is turned off from **Impostazioni › Opzioni nuove dopo un aggiornamento** (Settings › New options after an update).

> ⚠ Warning: In the **Trasmissione** (Transmission) step the TUNE button really transmits, for the chosen seconds. Connect a dummy load first, or set the power to minimum on a free frequency in the band of your antenna. It starts only with a click or with the space bar, never with Enter; Esc stops it. In the **Rotore e amplificatore** (Rotator and amplifier) step the **Prova: gira di 10°** (Test: turn by 10°) button really moves the antenna, only with a click; **STOP** stops it.

### Stazione (Station)

| Box | What it does |
|---|---|
| Nominativo (Callsign) | your callsign |
| Locatore (6 caratteri) (Locator (6 characters)) | for distances, azimuths and VHF contests |
| Zona CQ, Zona ITU (CQ zone, ITU zone) | derived from the callsign (cty.dat) at every change; change them only if you operate from another zone |
| Sezione / stato (ARRL, RAC…) (Section / state) | state or section for USA and Canada; everyone else «DX», which is filled in automatically |
| Provincia (Province) | province abbreviation (e.g. NA): ARI DX, 40/80, Italian contests |
| Codice ASC Sezione ARI (ARI Section ASC code) | e.g. C08: goes into the LOCATION field for ARI Sezioni and 40/80; empty = non-member (NM) |
| Club e numero socio (Club and member number) | for club contests (e.g. INORC 123, MF 456); empty = serial number |
| Riferimento IOTA (IOTA reference) | only if you transmit from an island (e.g. EU-031) |
| Potenza (W) (Power (W)) | |
| Antenna | |

With OK the contest is reopened and the points are recalculated.

### Radio, keyer e audio (Radio, keyer and audio)

**Radio (CAT con Hamlib)** (Radio (CAT with Hamlib))

| Box | Default | What it does |
|---|---|---|
| Collegamento (Connection) | nessuna radio (no radio) | chapter 10 |
| Radio | | model from the Hamlib list |
| Porta COM del CAT (CAT COM port) | | only for COM/USB port |
| Indirizzo IP della radio (Radio IP address) | | only for LAN |
| Porta di rete (Network port) | 0 | 0 = standard (Icom 50001, Kenwood 60000) |
| Utente della radio (Radio user) | | Icom: user from the radio's Network menu; Kenwood: administrator or KNS user |
| Password della radio (Radio password) | | |
| Audio dalla rete (Audio from network) | off | audio reception and transmission via LAN |
| Account Kenwood (Kenwood account) | amministratore (administrator) | unticked = KNS registered user (the TS-990S has only one account) |
| Velocità (Speed) | 19200 | baud rate of the CAT port |
| Porta condivisa (ponte interno) (Shared port (internal bridge)) | on | needed when CAT, PTT and keying are on the same port |
| Indirizzo rigctld (rigctld address) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Hamlib folder) | empty | empty = libhamlib in the program folder and in the standard paths |
| DATA significa (DATA means) | according to the contest | what the radio's DATA mode means: according to the contest, RTTY or SSB (chapter 10) |
| Se il CAT cade (If the CAT drops) | on | frequency in red, band confirmation at the first QSO and QSOs marked for review (chapter 10) |

**Tasto Invio** (Enter key) (chapter 5)

| Box | Default | What it does |
|---|---|---|
| Con Invio (With Enter) | ESM | ESM as in N1MM, or CT/QARTest style |
| Scrittura libera (Free entry) | off | the whole QSO in the callsign field, in any order (chapter 5) |
| Con Spazio (With Space) | off | Space skips the reports already filled in (59, 599); Tab always goes through all the fields |
| Run/S&P automatico (Automatic Run/S&P) | on | F1 switches to RUN, turning the VFO away from the CQ switches to S&P; HF only |
| Cambio di stazione in S&P (Changing station in S&P) | on | when you turn the VFO the callsign not yet called is removed from the field; HF only, beyond 300 Hz in CW and RTTY and 1 kHz in phone |
| Paese sconosciuto (Unknown country) | on | warns if cty.dat does not know the callsign |
| Con e senza /P (With and without /P) | on | warns if the station is already in the log with or without /P, /QRP, /M, /A |
| Manca un pezzo (One piece missing) | on | with ESM in RUN, in contests with the locator, Enter asks only for what is missing: LOC? or NR? |
| Doppi in RUN (Dupes in RUN) | on | with ESM Enter works dupes too; off, it sends the key with «QSO B4» (default F7) |
| Modo o banda non ammessi (Mode or band not allowed) | on | warning under the fields, looking at the band in use; the QSO is logged anyway |
| Fine della gara (End of the contest) | on | countdown in the last 15 minutes; QSOs made afterwards are worth 0 |
| QSO a metà in VHF (Half-finished QSOs on VHF) | on | from 50 MHz up Alt+A puts them in the «Da finire» (To finish) list |
| Operatori in gruppo (Operators in a group) | on | in the IAC, the «Operatore» (Operator) line under the fields and the stations to work again (chapter 12) |
| Locatore mai sentito (Locator never heard) | on | marks the QSOs with the locator proposed and not confirmed |
| Locatore e paese (Locator and country) | on | warns if no stations of that country are known in that square; not in Moon contests |
| Nominativi in attesa in CW (Callsigns on hold in CW) | off | in RUN, with a callsign on hold, Enter ends the QSO and calls the next one in a single message |
| QSO incompleto (Incomplete QSO) | warns that the QSO is not valid | with Ctrl+Enter: asks, or saves and uses up the number |

**Trasmissione** (Transmission)

| Box | Default | What it does |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (PTT → CW delay (ms)) | 50 | 0–1000; changed per band in the Tabella per banda (Table per band) |
| Ritardo PTT → RTTY (ms) (PTT → RTTY delay (ms)) | 150 | 0–2000 |
| Coda del PTT (ms) (PTT tail (ms)) | 30 | 0–2000; changed per band in the Tabella per banda (Table per band) |
| Trasmissione letta dalla radio (Transmission read from the radio) | on | asks the radio whether it is transmitting, also with the microphone PTT or the foot switch; turn it off if the radio always appears to be transmitting |
| IC-9700: MAIN e SUB (IC-9700: MAIN and SUB) | on | log, numbers and rotator stay on the MAIN (chapter 10); off, they follow the receiver selected on the radio |
| Tempo massimo di trasmissione (s) (Maximum transmission time (s)) | 120 | 0–3600; stops the program's messages and PTT left on the air. 0 = no limit, below 15 it counts as 15 (chapter 10) |
| Porta PTT (DTR/RTS) (PTT port (DTR/RTS)) | empty | chapter 10 |
| Manipolazione CW (CW keying) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (CW / Winkeyer port) | empty | empty = PTT port if the PTT is on DTR/RTS of another port (two-line interface: DTR = CW, RTS = PTT), otherwise CAT port |
| Velocità CW (WPM) (CW speed (WPM)) | 28 | 10–60; then changed with PgUp/PgDn |
| Peso del CW (CW weight) | 50 | 25–75 |
| Audio e PTT via TCI (Audio and PTT via TCI) | off | SunSDR / ExpertSDR: voice messages, AFSK and TUNE in RTTY via TCI, PTT included |
| Indirizzo TCI (host:porta) (TCI address (host:port)) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE (seconds)) | 5 | 1–60 |
| Numeri tagliati in CW (Cut numbers in CW) | solo 5NN (5NN only) | «solo 5NN», «5NN, 0 → T», «5NN, 0 → T, 9 → N» in the sent serial number (e.g. 001 → TT1) |
| Trasmissione RTTY (RTTY transmission) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (FSK port) | empty | chapter 8 |
| Tono mark (Hz) (Mark tone (Hz)) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter**: Beacon (Beacons) (on by default), the **Tabella per banda…** (Table per band…) button (transverter, amplifier, PTT timing and preamplifier of each band), SDR on the radio's IF and the SDR's transverter: chapter 10.

**Filtri della radio** (Radio filters)

| Box | Default | What it does |
|---|---|---|
| Filtro per ogni modo (Filter for each mode) | on | at every mode change the radio takes the filter for that mode |
| CW, stretto / largo (Hz) (CW, narrow / wide (Hz)) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, narrow / wide (Hz)) | 250 / 500 | 200–3000, around the tones |
| SSB, stretto / largo (Hz) (SSB, narrow / wide (Hz)) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (CW reception)

| Box | Default | What it does |
|---|---|---|
| Decodificatore CW (CW decoder) | on | CW text from the audio input |
| DeepCW | on where available | greyed out if the model or ONNX Runtime are missing (Windows 7 package) |
| Numeri abbreviati (Cut numbers) | on | in the received serial number N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (Radio CW filter (Hz)) | 500 | width used when the radio does not report its own: the decoder searches there and the waterfall shows it |
| Pitch CW (Hz) (CW pitch (Hz)) | 600 | received CW tone set on the radio |
| Nominativo dal decodificatore (Callsign from the decoder) | on | in S&P the recognised callsign goes by itself into the empty field; in RUN it is only proposed |
| Decodifica guidata da MASTER.SCP e call history (Decoding guided by MASTER.SCP and call history) | on | callsigns from the decoder and the skimmers (CW and RTTY) compared with MASTER.SCP, call history, log and band map; uncertain ones with «?», received text never rewritten |
| Skimmer audio (banda passante del ricevitore) (Audio skimmer (receiver passband)) | on | decodes together all the CW inside the radio's filter and puts them in the band map (SKM) |
| Canali dello skimmer audio (Audio skimmer channels) | 8 | signals decoded together (1–16) |
| SNR minimo dello skimmer audio (dB) (Audio skimmer minimum SNR (dB)) | 10 | 4–30; lower = more weak signals but more errors |

**Audio**: **Ingresso (dalla radio)** (Input (from the radio)) and **Uscita (verso la radio)** (Output (to the radio)), by default the default sound cards. Then the **riduzione del rumore in SSB** (SSB noise reduction) (RNNoise, off by default), the **Uscita per l'ascolto** (Listening output) (the headphones or speakers **of the PC**: the cleaned audio is heard only there, not from the radio; for the replay it must be chosen), the **Miscela** (Mix) (70 %) and the **Riserva audio** (Audio reserve) (30 ms), the **Riascolto degli ultimi 30 secondi** (Replay of the last 30 seconds) (off by default) and the **Registratore dei QSO** (QSO recorder): chapter 9.

**Schermo** (Display): **Disegno software** (Software rendering) for black window, flickering or freezes with old video drivers; takes effect from the next start.

**Amplificatore** (Amplifier): Modello (Model), Porta COM dell'ampli (Amp COM port), Velocità (Speed) (0 = model standard), Indirizzo IP (IP address) (networked amp; empty = COM port), Porta di rete (Network port) (0 = standard), Banda automatica (Automatic band) (on by default), Pannello SPE Expert (SPE Expert panel) (on by default).

**SO2R (dispositivo OTRSP)** (SO2R (OTRSP device)): Dispositivo (Device, default none), Porta COM del dispositivo (Device COM port), Velocità (Speed) (9600), Cuffie (Headphones, default only the radio with focus), Banda al dispositivo (Band to device) (off) and the **Prova manuale…** (Manual test…) button. Details in chapter 10, «SO2R: OTRSP device».

**Antenna rotators**: separate window (**Settings › Antenna rotators…**), with the Options tab (automatic rotation, outside-the-beam warning, forbidden sectors in red) and four Rotator tabs (chapter 10).

### Rete (Network)

| Section | Boxes |
|---|---|
| Cluster / RBN / skimmer | Cluster (list or your own address), Indirizzo tuo n. 1 e n. 2 (Your own address no. 1 and no. 2), Connetti all'avvio (Connect at startup) |
| Band map | order, free spaces with colour and distances; Tieni gli spot scritti da persone (Keep spots written by people) (30 minutes) and Tieni gli spot automatici (Keep automatic spots) (30 minutes), from 5 to 240; distance for the CQ from 50 MHz up, from a weak voice (3000 Hz) and from a very strong one (10000 Hz); Frequenza di chiamata (Calling frequency) (warning, on); Distanza per «Nascondi oltre… km» (Distance for «Hide beyond… km») (800) (chapter 11) |
| Altri programmi (Other programs) | Messaggi UDP come N1MM (UDP messages as in N1MM), Destinazione (Destination) and RadioInfo subito oltre (Hz) (RadioInfo immediately above (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (From another PC) (off), Porta UDP (UDP port), Indirizzo multicast (Multicast address) |
| Punteggio online (Online score) | Questo contest (This contest), Tutti i contest (All contests), Ogni (minuti) (Every (minutes)), contestonlinescore.com with Nominativo and Password COSB (COSB callsign and password), contestscope.com, contest.run with Utente (User) and Password, Altri server (Other servers) with Utente and Password, Ultimo invio (Last upload) and Invia ora (Send now) |
| Aggiornamento automatico (Automatic update) | Cerca da solo le versioni nuove (Look for new versions automatically); Versione nuova (New version) (download it and install it when I close the program); Questa installazione (This installation): type, last check and command to give by hand, if any (chapter 2) |
| Backup | Cartella di copia (Backup folder); Senza cartella (No folder) (offer it when I open a new contest); Log di una versione più nuova (Log from a newer version) (notice, on) |
| Club Log | Invia i QSO (Send QSOs), Anche nei contest (In contests too), E-mail, Password, Nominativo del log (Log callsign), Chiave API (API key) |
| QRZ.com | Cerca i nominativi (Look up callsigns), Utente (User), Password, Invia i QSO al logbook (Send QSOs to the logbook), Anche nei contest (In contests too), Chiave API del logbook (Logbook API key) |
| QLog | Invia i QSO a QLog (Send QSOs to QLog), Metodo (Method: Database or UDP), File qlog.db and Sfoglia (Browse), Copia di sicurezza (Backup copy), Schemi più recenti (Newer schemas), Indirizzo UDP di QLog (QLog UDP address), Prova (Test) |
| Multi-operatore (Multi-operator) | Collega più postazioni (Link several stations), Questa postazione (This station), Nome (Name), Indirizzo della principale (Main station address), Porta TCP (TCP port), Parola segreta (Secret word), PC di fiducia (Trusted PCs), Regole di trasmissione (Transmission rules), Trasmettitore (Transmitter); Rete caduta (Network down) (strip at the top, on); TX VIETATO (TX NOT ALLOWED) (red box above the log, on); CQ automatico e QSO degli altri (Automatic CQ and the others' QSOs) (on) |

The meaning is in chapters 11, 12 and 13.

### Macro e messaggi vocali (Macros and voice messages)

Sections **Macro CW** (CW macros) and **Macro RTTY** (RTTY macros) (12 rows each; in the RTTY section also **A capo automatico** (Automatic new line)) and **Fonia (SSB)** (Phone (SSB)), each also **in S&P** (optional: empty = the same message as RUN): chapters 6 and 9. With a right-click on an F button you change a single message.

### The menus at a glance

| Menu | Items |
|---|---|
| File | New contest, Open log, Station log, Open logs folder; **Esporta** (Export: Cabrillo, ADIF, EDI, CSV, QSL labels, score summary); **Importa** (Import: Cabrillo, ADIF or EDI log, N1MM definition, N1MM macros); Send QSOs to LoTW and QRZ; Copy this contest to the station log; Send whole log to Club Log; Send whole log to QLog; Prepare the EDI logs to send; Prepare the Cabrillo to send; Which category?; Rules check; Exit (Alt+E); Statistics and log checking |
| Modifica (Edit) | Undo last change to the log (Ctrl+Shift+Z); Edit selected QSO or the last one (Ctrl+Shift+S); Delete selected QSO (Del); Do not count / count again the selected QSO (X-QSO); Ask before deleting yes/no; Put the typed callsign on hold (Alt+A); Note for the current QSO (Alt+N); Change the received report (Alt+V); Change the sent report (Alt+Shift+V) |
| Visualizza (View) | Multipliers by band and mode (Ctrl+M); Operating hours and breaks (Ctrl+O); Rate trend (Ctrl+R); Networked positions and messages (Alt+J); Write a message to the positions (Alt+G); Score (Alt+S); Band map show/hide (Ctrl+A); Panadapter (SDRplay / IC-7610); Log above and spectrum below; Open the VHF module; Noise reduction in SSB (Ctrl+Shift+N); Radio filter narrow / wide (Ctrl+Shift+F); Map in VHF contests yes/no; Log rows (all, last 5, 10, 15, 20); Pane layout; Fonts and size; **Tema** (Theme: the six NBMODES themes plus Arancione, Verde and Rosso); Band openings (from spots); Where am I being heard (RBN) |
| Impostazioni (Settings) | Station; Data and category of this contest; Operators, each with their own callsign; Guided check at first startup yes/no; New options after an update yes/no; Bands of this position; Hide the bands this position does not use yes/no; VHF module by itself in VHF contests yes/no; Radio, keyer and audio; Antenna rotators; Network; Macros and voice messages (with the button for the `voce` folder); **Banche dati** (Databases: download cty.dat and MASTER.SCP, open the `dati` folder, IOTA list: download page and folder, reload the databases) |
| Aiuto (Help) | User manual (Shift+F1; text search Ctrl+F, next match F3), PDF manual, Shortcut keys (Alt+H); Guided settings check; New options in this version; Bands of this position; Changed rules, Check the rules now; Program updates (Check now, Install now, Go back to the previous version, automatic check, install on closing, test versions); diagnostic file; About and credits; Detailed log |

## 16. Keyboard shortcuts

| Key | What it does |
|---|---|
| Enter | ESM or CT-style logging (chapter 5); after a click on the log returns to the callsign field |
| Ctrl+Enter | logs even if a field fails the check; with an incomplete exchange it asks (chapter 5) |
| Space, Tab | next field, reports included; with free entry, in the callsign field Space separates the pieces |
| Shift+Tab | previous field |
| Alt+V / Alt+Shift+V | goes to the received / sent report, with the second digit already selected |
| Ins | his callsign + exchange (in phone F5 + F2); with the field empty it repeats the exchange of the last QSO |
| + (on the numeric keypad too) | CT style: F3 (TU) and logs |
| F1–F12 | CW/RTTY macros or voice messages |
| Esc | stops the transmission (also TUNE and the voice message queue), wherever the focus is |
| Ctrl+F1 / Ctrl+F2 | next / previous mode among those of the contest (as in QARTest) |
| Alt+F1 / Alt+F2 | next / previous band among those of the contest and of this position |
| Alt+F9 / Alt+F10 | CW speed −2 / +2 WPM |
| Ctrl+T | tune (CW only) |
| Ctrl+Home / Ctrl+End | first / last QSO of the log |
| Alt+E | exits the program; during a contest, while transmitting or with a half-typed QSO it asks first (**Chiudi** (Close) C, **Resta** (Stay) R) |
| Ctrl+A | shows or hides the band map / cluster |
| Ctrl+O | operating hours and breaks (chapter 5) |
| Ctrl+B / Ctrl+Shift+B | turns the rotators of the band toward the station / stops all rotators |
| Ctrl+Shift+F | radio filter narrow / wide in CW, RTTY and SSB (chapter 10) |
| Ctrl+Shift+N | SSB noise reduction (RNNoise) on / off; heard only from the headphones connected to the PC (chapter 9) |
| Alt+F3 | spot to the cluster for the callsign in the field; with the field empty, for the last QSO with its own frequency, if it is less than 10 minutes old |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: your own callsign on the current frequency (it asks for confirmation where the program knows it is forbidden; in the other contests check yourself) |
| Alt+T | command to the cluster |
| Alt+N | note for the current QSO (stays in the log) |
| Ctrl+Shift+S | edits the selected QSO or the last one (sent serial) |
| Alt+R / Alt+S / Alt+Z / Alt+M | brings the Punti (Points) pane into view (rate, summary, zones, multipliers) |
| Ctrl+R | «Andamento del rate» (Rate trend) window (QSOs per hour, best 60/10 minutes, projection, goal) |
| Ctrl+M | multipliers by band and mode window |
| Alt+W | clears the entry line |
| Alt+U | RUN / S&P |
| Ctrl+Q | goes back to the CQ frequency and mode, in RUN |
| Alt+A | in RUN puts the typed callsign on hold and frees the field; from 50 MHz up, if you have already answered it, puts it among the QSOs to finish |
| Alt+D | in a group in the IAC, with **Copia dal log precedente** (Copy from previous log) open: the first station to work again goes into the fields (chapter 12) |
| Alt+O / Alt+P / Alt+X | with a VHF module alert on the screen, on the first line: Go, Reply, Move, Try again or Write in chat / wait 5 minutes (skeds only) / close |
| Alt+Y / Alt+Shift+Y | replays the last 30 seconds received / saves them to a file (chapter 9) |
| Alt+J, Alt+I | multi-operator: networked positions and messages, opens and closes (chapter 12) |
| Alt+G | multi-operator: writes a message to all the positions or to a single one |
| Ctrl+Shift+Z | undoes the last log change |
| Ctrl+Z | QTC session (WAE contests): receive, then transmit, then closed |
| Alt+Q | WAE QTC window: receive, or sending the series from outside Europe |
| Shift+Alt+Q | asks «QTC?» in CW or RTTY |
| Ctrl+K, Alt+K | in CW the CW keyboard; in RTTY the free text box |
| Ctrl+Up / Ctrl+Down | previous / next spot that is not a dupe, not uncertain and not hidden by the filters (switches to S&P; not while transmitting) |
| PgUp / PgDn | CW speed ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotator toward the station |
| Alt+Shift+L | rotator, long path |
| Del (on the log) | deletes the selected QSO, after confirmation |
| Alt+H | keyboard shortcuts window (also **Aiuto › Tasti rapidi** (Help › Keyboard shortcuts)) |

**Comandi nel campo nominativo** (Commands in the callsign field) (as in QARTest: type them and confirm with Enter):

| Command | Effect |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | changes mode |
| BM | shows or hides the band map (= Ctrl+A) |
| RPT / NORPT | automatic CQ on / off: with RPT on, in RUN, F1 (or Enter with the field empty) starts the CQ, which repeats by itself after a 3 s pause from the end of the message; it stops as soon as you type a callsign, if you change frequency, with Esc, with another macro, by switching to S&P, if the message does not go out or with NORPT |
| RPTn | like RPT with a pause of n seconds (e.g. RPT5), which is kept as a setting |
| CWABBREV or CWA | abbreviated numbers in the CW serial, each command goes to the next step: none → 0 = T → 0 = T and 9 = N |
| NOCWABBREV or NOCWA | CW serial with digits (599 stays 5NN) |
| LEADINGZERO or LZ / NOLEADINGZERO or NOLZ | CW serial with or without leading zeros (001 / 1) |
| IMPORTCAB | imports a Cabrillo, ADIF or EDI log |
| RUN / MULT | this PC is RUN (TX1) or MULT (TX2); with a single PC it applies to the QSOs that follow, if the category has two signals |
| OPON | changes the current operator (goes into the QSOs, also into those from WSJT-X); when you open another log it goes back to the station's one. In the IAC it chooses the operator of the group, who brings their own callsign |
| CLEARLOG | deletes all QSOs and QTCs in the log, after you type CANCELLA to confirm. First it makes a copy next to the log (the last 5 are kept): if the copy fails it deletes nothing. In multi-operator only from the main position |
| SAVELOGX | copy of the log in the root of drive X (Windows only), e.g. SAVELOGE; if it fails it says so |
| a number | QSY: frequency in kHz (or just the kHz within the current band) |

| Mouse | Where | What it does |
|---|---|---|
| click / right-click | mode button | next mode (on HF also RTTY) / all modes |
| right-click | F button | opens that key's macro, in the set in use (RUN or S&P) |
| click | band in the strip | QSY to that band |
| click / Ctrl+click | amp status | OPER/STBY / alarm reset |
| right-click | amp status (SPE Expert) | the Expert's panel |
| double-click | log row | edits the QSO |
| click / right-click | station among the «Da finire» (To finish) QSOs | restores frequency, mode and fields / turns the antenna or removes it |
| click / right-click | «↺ 30 s» in the bottom bar | replays the last 30 seconds / saves them to a file |
| click | callsign in Check partial | into the callsign field |
| click | spot | QSY, mode of the spot, callsign, S&P; a second click on an «UP 2» spot turns on split |
| click | «CQ» mark in the band map | goes back to the CQ, like Ctrl+Q |
| click / Shift+click / right-click | Testo ricevuto (Received text) | callsign / exchange / letters ↔ digits |
| Ctrl+click | callsign in the Testo ricevuto (Received text) (CW and RTTY) | on hold (chapter 5) |
| right-click | Received text in CW, or away from the words in RTTY | «Clear the text» menu |
| right-click | band map | removes the spot under the mouse, those of the band or all of them; «… è di…» (… is from…) |
| right-click | log row | edits the QSO |
| Ctrl+right-click | log row | menu for that QSO: edit, do not count, delete, «… è di…» (… is from…), replay; and rows shown |
| right-click | empty part of the log | rows shown; for the selected QSO: edit, do not count, delete, «… è di…» (… is from…), replay |
| click on − and +, wheel | CW speed next to TUNE | ±1 WPM |
| click, wheel | waterfalls | chapters 7 and 8 |

## 17. Contest rules: monthly check and included contests

### Included contests

The definitions are 435 JSON files in `data/contests/`; the full list, with Cabrillo code, modes and rules status, is in `docs/CONTEST.md`. Each definition comes from the official rules; those marked «da verificare» (to be verified) (about fifty) must be checked against the rules before the contest. The lists of allowed values (provinces, states, sections, counties…) are in `data/lists/`; N1MM `.sec` files and QARTest `.mlt` files can be added to the same folder.

### Monthly check

Once a month, two minutes after startup and without getting in the way, the program downloads the official rules pages (301 contests have the address) and compares them with the previous time. The first check only records the starting situation.

- **Aiuto › Controlla adesso i regolamenti** (Help › Check rules now): check immediately (a few minutes).
- **Aiuto › Regolamenti cambiati…** (Help › Changed rules…): date of the last check and the contests whose page has changed; click on a row to open the official page. Re-check the rules and, if needed, points and multipliers.

If there are changed rules, a message in the bottom bar says so.

## 18. Troubleshooting and diagnostic files

### Errors

An unexpected error does not close the program: the transmission stops, the **Errore imprevisto** (Unexpected error) notice appears with the reason and you carry on.

Errors are written to `errori.log` in the profile's `diagnosi` folder (**Aiuto › Apri cartella della diagnosi** (Help › Open diagnostics folder)). Above 2 MB the file becomes `errori.log.1` and a new one is opened.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Help › Create diagnostic file (to send to the developers)…) saves a zip where you choose, with:

- `sistema.txt`: version, system, processors, AVX2, audio, DeepRTTY, DeepCW, contest, QSOs, databases, radio;
- `errori.log` (and `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: the settings without passwords, keys, e-mails, users and addresses.

Nothing is sent automatically: you send the zip yourself if you want.

### Detailed log

**Aiuto › Registro dettagliato › Acceso** (Help › Detailed log › On) writes to `dettaglio.log` (`diagnosi` folder) what the program does, with times and errors. It is off by default: turn it on, repeat the problem and create the diagnostic file. In the same menu you choose the topics (radio, audio, network, panadapter, contest) and delete the log.

The **All spots and the band map** topic writes every cluster line, the discarded spots with the reason, the moved stations, the SSB? marks and the clicks. That is a lot of lines: if you do not need them, turn it off.

Times are in UTC, and identical lines close together are counted. At most 4 files of 5 MB are kept. Passwords, keys and e-mails are removed and the locator is shortened to 6 characters; callsigns and transmitted messages remain.

If the program does not open, start it with `--verboso`: it records everything from the first moment, for that run only. The VHF module writes to `dettaglio-vhf.log`.

### Common problems

| Problem | What to do |
|---|---|
| «il PTT non è pronto» (the PTT is not ready) | the PTT port is missing or the radio does not respond: check the cable and **PTT** in Impostazioni › Radio (Settings › Radio). At the next message the program tries again |
| «Hamlib non trovata» (Hamlib not found) | Windows: Hamlib is in the package; Linux: install `libhamlib4`; macOS: Hamlib from Homebrew; or enter the **Cartella di Hamlib** (Hamlib folder) |
| «La porta del CAT è aperta da Hamlib» (The CAT port is opened by Hamlib) | turn on **Porta condivisa (ponte interno)** (Shared port (internal bridge)) to use DTR/RTS on the same port |
| «CAT perso» (CAT lost), frequency in red | the radio does not answer: check cable, power supply and port. The log goes on; confirm the band at the first QSO (chapter 10) |
| «PTT non rilasciato: controlla la radio» (PTT not released: check the radio) | see whether the radio is still transmitting and, if necessary, switch it off; Esc tries again. It is often RF in the USB cable (chapter 10) |
| the serial port does not open on Linux | add the user to the `dialout` group |
| RTTY in FSK does not transmit | check the FSK port and line, or choose AFSK |
| «WSJT-X non collegato» (WSJT-X not connected) | port 2237 is used by another program: use the multicast address 224.0.0.1 |
| CW decoder not available | the audio input may be busy: the program retries 5 times; check the audio **Ingresso** (Input) |
| black window, flickering, freezes | **Disegno software** (Software rendering) in Radio, keyer e audio; or start with `--render=software` (or `--render=wgl` for OpenGL) |
| the PC is slow with decoder C | light mode starts automatically on PCs without AVX2 with 1–2 processors; the variable `YA_DEEPRTTY=low` forces it, `full` disables it |
| «Nessuna banca dati» (No database) | copy Master.dta, MASTER.SCP or call history into the `dati` folder, or download MASTER.SCP from the menu |
| «Cluster non collegato» (Cluster not connected) | choose a node and turn on **Connetti all'avvio** (Connect at startup); the callsign must be set in Stazione (Station) |

### Testing without a radio

The environment variables `YA_RTTY_WAV` and `YA_CW_WAV`, set to the path of a WAV file, act as the radio's audio, in real time and looping: they are used to test the RTTY and CW decoders without a radio.

## 19. Licence and credits

YA-CONTEST is free software: GNU General Public License v3.0 or later (file `LICENSE`). No warranty. Author: IC8TEM.

| Part | Credits |
|---|---|
| RTTY engine | IonoTTY by OK2ZAW (GPL-3) |
| Decoder C | DeepRTTY by e04, run as in IonoSpotter |
| CW decoder and waterfall | CWKey by IZ0JNY (GPL-3), co-developed by IC8TEM; palette from IP-TRX-CTRL by IC8TEM |
| DeepCW | network by e04 (deepcw-engine, MIT), C# port by IZ0JNY, with ONNX Runtime (MIT, Microsoft) |
| CAT and rotators | Hamlib (LGPL-2.1) |
| Rotators and CALL3 | ideas and drivers from YA-ROT by IC8TEM |
| Networked Icom | ported from wfview (GPL-3), itself based on kappanhang (HA2NON, ES1AKOS, W6EL) |
| Kenwood and Yaesu scope | Kenwood command manuals; formats (data only) from wfview and n1mm-scope-bridge by N0RC (GPL-3), Yaesu_ACC_Spectrum by MM5AGM (GPL-3), open890 and ts890-n1mm-spectrum by G4IVV (MIT) |
| IP-TRX-CTRL remote station | protocol, encryption, pairing, codec and Icom scope taken from IP-TRX-CTRL by IC8TEM (AGPL-3.0, reused by the author in YA-CONTEST under GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), from libopus by Xiph.Org and others |
| Italab | from PC Controller 1K by IC8TEM |
| Thanks to | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Audio | miniaudio |
| SSB noise reduction | RNNoise 0.1.1 by Jean-Marc Valin, Xiph.Org and Mozilla (BSD-3-Clause, file `RNNOISE-BSD.txt`) |
| Countries | cty.dat by AD1C (country-files.com) |
| CQ and ITU zones | HB9HIL/hamradio-zones-geojson (MIT) |
| Statistics map | Natural Earth coasts and borders (public domain); map style and call areas from YA-PROP by IC8TEM (GPL-3), areas derived from the website of Tim Makins EI8IC |
| Sending to QLog | database and UDP message format derived from the QLog code by OK1MLG (GPL-3) |
| Interface | Avalonia (MIT); Inter and Roboto Mono fonts (SIL Open Font License) |
| RTTY ideas | MMTTY (AFC, ATC, waterfall), 2Tone by G3YYD (raised cosine, single-tone mute, Repeat Match) |
| Voice messages | as in WavPTT |
| VHF module | ON4KST chat and aircraft scatter from NBMODES-IC8TEM (GPL-3, IC8TEM); ON4KST protocol format from KST4Contest by DO5AMF (GPL-3); AirScout UDP format by DL2ALF; bands from the name in the chat, idea and examples from wtKST by DL2ALF and DL8AAU (GPL-3); Copernicus DEM terrain (DLR, Airbus, EU/ESA) |
| Inspiration | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Contest rules | from the organisers' official rules |

**Aiuto › Informazioni e crediti** (Help › About and credits) shows version and credits inside the program.

## 20. VHF module: ON4KST chat and aircraft scatter

The VHF module is a second program, **YA-CONTEST-VHF**, meant for a second screen during VHF/UHF contests. It is installed together with YA-CONTEST (in the Start menu: «YA-CONTEST VHF») but starts only if YA-CONTEST is already running: otherwise it shows a warning and closes. Only one can be open at a time: if you open it again a warning tells you it is already there. This keeps the main program light. In VHF contests that use one of the bands of this position it opens by itself, without taking the keyboard, and closes together with the program. In contests that also have HF bands it opens only when the radio goes to one of those bands from 50 MHz up. If you close it yourself, it does not come back until you change contest. It is also opened from **Visualizza › Apri il modulo VHF** (View › Open the VHF module); it is turned off from **Impostazioni › Modulo VHF da solo nei contest VHF** (Settings › VHF module by itself in VHF contests).

> ℹ Note: The link between the two programs is local (127.0.0.1, port 12071). It is turned on in **Impostazioni › Rete… › Collegamento modulo VHF** (Settings › Network… › VHF module link) (on by default).

### What it takes from YA-CONTEST

- your callsign and your locator, the contest and its bands;
- the log: who you have already worked and on which bands;
- the radio's band;
- the callsign you are typing in the field: if it is in the chat, it becomes the selected station.

From the module you can send the selected callsign to YA-CONTEST (**Metti nel campo** (Put in the field), or double click on the user) and turn the rotator towards it (**Gira il rotore** (Turn the rotator)); from skeds also the frequency and the mode (see **Sked** below). The locator goes in as proposed, to be confirmed. If there is a complete QSO not yet logged in the fields, the first command warns you and the second one goes ahead; while transmitting the command is not carried out.

### VHF module setup wizard

**Procedura guidata** (Setup wizard), next to **Impostazioni…** (Settings…), sets up the module one page at a time: connection, chat, alerts, aircraft, antenna, listening tour, terrain and tropo, panadapter, optional features. It shows only the pages useful for the bands of the contest and the connected equipment; **Mostra tutto** (Show everything) shows them all.

- **Avanti** (Next) confirms and saves the page; **Salta** (Skip) leaves it as it was.
- **Finisci dopo** (Finish later) (or Esc) exits and keeps what you have confirmed; **Annulla** (Cancel) puts everything back as it was.
- **Prova la chat** (Test the chat) and **Prova le fonti** (Test the sources) start only with a click.
- The first time a line at the top offers it, never during a contest: **Comincia** (Start) opens it, **Togli questa riga** (Remove this line) removes the line for good.

### ON4KST chat

You need an account on on4kst.org (callsign and password). Enter them in the **Procedura guidata** (Setup wizard) or in the module's **Impostazioni…** (Settings…); the password travels in clear text, so use one only for the chat. The room is chosen automatically from the band (50/70 MHz, 144/432 MHz, microwaves…) or by hand, and is always shown in the status bar. If you change band and another one is needed, **Passa a …** (Switch to …) appears: the room changes only if you press it.

- On the left the messages: in orange those for you, in yellow those of the selected station, in grey yours.
- On the right the users with locator, IARU distance in km, azimuth, next aircraft scatter window (✈) and bands already worked. In **green** those still to work on the current band, in **grey** those already worked; in italics those who are away. **Nascondi già collegati** (Hide already worked) removes them from the list. Many users write their bands in the name («Ronny 2m-9cm», «23/13/6/3», «SWL»): the module shows them after a «+», and shows in **light blue** those who declare only other bands. Above the list you choose the order (callsign, azimuth, distance), the maximum distance in km, **Nascondi assenti** (Hide away users) and **Solo questa banda** (This band only); users who declare no bands always stay in the list.
- **Enter** sends the message; with **Diretto a …** (Direct to …) on it becomes a «/cq CALLSIGN …» for that station only, the one written next to it. You change that callsign yourself by choosing a station; while you are typing it does not change by itself, not even if you put another callsign in the YA-CONTEST field.
- The **ready message buttons** (Sked now, Calling you, Wait, Thanks…) write the text in the line: you read it over and send it yourself. They are changed in **Impostazioni…** (Settings…), one per line, «label | text», 12 at most; in the text you can use `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` and `{TIME+10}`. Empty list = no buttons.
- During a contest, if the message contains the QSO data (report with number or locator) a warning says so, because many rules forbid passing them in chat; to send it a second Enter is needed.
- If you are reading the old messages the list does not move: **↓ N nuovi** (↓ N new) takes you to the bottom.
- When someone writes to you, or the chat drops, a yellow strip appears in YA-CONTEST too: **Rispondi** (Reply) (Alt+O) prepares the answer. If there is already a message for another station in the box it stays there, and the module says so: send it or delete it, then reply.

> ⚠ Warning: The module never writes in the chat by itself: every message is sent by you.

### Sked

Under the users there is the **Sked** pane. The module reads the messages between you and another station (direct, or public with your callsign) and recognises sked proposals with frequency and time, for example «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». It understands sked words (proposals, confirmations, «thanks for the QSO», cancellations, «in 5 minutes», «now») in English, Italian, German (also Swiss, Austrian and Luxembourgish), French (also Belgian), Dutch/Flemish, Danish, Swedish, Norwegian, Icelandic, Finnish, Estonian, Latvian, Lithuanian, Polish, Czech, Slovak, Slovenian, Croatian, Serbian, Bosnian, Montenegrin, Macedonian, Bulgarian, Russian, Ukrainian, Belarusian, Romanian, Hungarian, Albanian, Greek, Turkish, Spanish, Catalan, Galician, Basque, Portuguese, Maltese, Irish, Welsh, Georgian and Armenian (also written in Latin letters and without accents). For each sked: UTC time, callsign, locator (from the message or from the user list), frequency, band, mode and status.

| Status | When |
|---|---|
| proposto (proposed) | one of the two stations has proposed frequency and time |
| confermato (confirmed) | an «ok», «cfm», «rr», «va bene»… has arrived (also in the same message as the proposal) |
| fatto (done) | the QSO with that station on that band is in the YA-CONTEST log, or «tnx qso» has arrived in the chat |
| scaduto (expired) | 15 minutes have passed since the agreed time without a QSO |
| annullato (cancelled) | one of the two has given up in chat |

- Three minutes before (changed in **Impostazioni…** (Settings…)) and at the time a yellow strip appears, here and in YA-CONTEST, and stays until you respond: **Vai** (Go) (Alt+O), **Aspetta** (Wait) 2, 5 (Alt+P) or 10 minutes, or ✕ (Alt+X). The sked row turns **orange**, and at the time **purple** for two minutes. With **Suono** (Sound) you also hear the system warning sound.
- Alerts are given for confirmed skeds and for the others' proposals, not for your own invitations without an answer: those stay in yellow and are removed 5 minutes after the time.
- An alert also appears if two skeds are less than 5 minutes apart, or if after 5 minutes the QSO is not there: **Sposta …** (Move …) and **Riprova…** (Try again…) prepare the message, you send it.
- **Vai** (Go) (or double click on the row, or Enter): YA-CONTEST goes to the sked frequency (the true one: the program takes care of the transverter), sets the mode, puts callsign and locator in the field and, with **Gira il rotore** (Turn the rotator) active and a rotator configured, turns the antenna towards the station. **Shift+click** on Vai (or the menu item with the right button) turns via the long path. While transmitting **Vai** does nothing and the alert stays.
- **Nuovo…** (New…), **Modifica…** (Edit…) and **Elimina** (Delete) (or the Del key) are for skeds made by voice, by phone or in another chat. With the right button you can also change the status.
- Skeds are saved per session, in the `sked` folder of the profile: reopening the same log you find the list again.

> ℹ Note: Recognition is cautious: a message without a frequency inside the contest bands, or without a time or a sked word (sked, QRV, pse, try, ok…), creates nothing. If a sked is missing, add it with **Nuovo…** (New…).

### Aircraft scatter

Once a station is selected, the module looks for the aircraft that in the next 15 minutes pass above the radio horizon of both of you, near the path (25 km corridor). For each one it shows the start, the duration, the flight, the flight level, the distance from the path and the elevation seen from you and from the DX. In purple the windows open now, in red those opening within 3 minutes. **Testo AS in chat** (AS text in chat) prepares a message with the time of the strongest reflection between 2 and 15 minutes from now, to be read over and sent; the **Da proporre** (To suggest) line says which aircraft and at what time.

**Reflection alert.** One minute before the strongest reflection towards the selected station an alert appears, without sound: **Scrivi in chat…** (Write in chat…) (Alt+O) prepares the message. Antenna and radio do not move. It is turned off in **Impostazioni…** (Settings…), section **Avvisi** (Warnings).

**Zona forte** tells for how many seconds the aircraft passes very close to the line between the two stations, where the reflection is much stronger: halfway along a 650 km path it is about 5 km each side at 144 MHz and 1.7 km at 432 MHz. **Riflessi laterali (beta)**, to be turned on in the settings, helps when a mountain blocks the direct line: it lists the aircraft off the line seen by both stations. Both of you must point at the aircraft, not at the other station; a click on the row turns your antenna. The loss has two estimates, an optimistic and a cautious one, because measurements are still missing. Mountains are considered only with the Copernicus terrain; with AirScout active the list does not appear.

**Rain scatter and FM.** On the microwaves, when the signal bounces off the rain, the voice in SSB often arrives distorted: in FM it is usually easier to understand. The IARU Region 1 rules allow CW, SSB and FM; other contests limit FM to some bands, and the program warns only where it is not allowed (in the Contest Romagna it is valid from 10 GHz up). The report of a reflected signal can end with «s», for example 59s; with «a» if it arrives via aurora.

The aircraft sources, tried in this order:

| Source | What it needs |
|---|---|
| VRS server (Virtual Radar Server) | address, user and password; **Importa il file .feed di AirScout** (Import the AirScout .feed file) reads them from the file you already use with AirScout |
| airplanes.live | an API key (plans are paid today) |
| adsb.fi | nothing: open data, for personal use only |
| OpenSky | client_id and client_secret of your account; requests use up daily credits |

The credentials stay in the file `modulo-vhf.json` of your profile, on this computer: they do not end up in logs or in diagnostic files.

### AirScout

If you use AirScout by DL2ALF, turn on its server in the AirScout options (UDP, port 9872): the module asks it for the path towards the selected station and shows the nearest aircraft with their «potential» (100 = useful now, 50 = may become so). **Mostra in AirScout** (Show in AirScout) opens the path on its map. If AirScout does not answer for 30 seconds, the module uses its internal calculation.

### Terrain (Copernicus)

Without AirScout the module can also check the line of sight over the terrain, yours and the DX's towards the aircraft, with the Copernicus digital model (GLO-90, about 90 m; GLO-30 on request). The tiles are downloaded only if you turn on **Scarica il terreno Copernicus** (Download the Copernicus terrain) and only along the path; they stay in the `dem` folder of the profile. In memory the terrain takes up 300 MB at most. In **Impostazioni…** (Settings…), under **Terreno sul disco** (Terrain on disk), you can read how much space it takes and delete it with **Svuota** (Clear) (the first click asks for confirmation); the areas needed are downloaded again. The height of your antenna is entered in the **Procedura guidata** (Setup wizard) or in **Impostazioni…** (Settings…), where there is also the k factor (4/3 by default).

> ℹ Note: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### VHF tools: Tropo, In the beam, Multiband, MS / EME

At the bottom, next to the **Aircraft scatter** tab, there are five contest-aid tabs. Their settings are at the end of the module's **Impostazioni…** (Settings…), in the «Strumenti VHF» (VHF tools) part. The first, **Pointing**, tells where it is worth turning the antenna: it adds up the kilometres of the stations still to be worked in each direction (ON4KST chat, cluster, skeds of the next 10 minutes and, with little weight, the locator databases) and moves recently listened directions down. **Turn**, or a click on the rose, takes the antenna there. The **Listening tour** goes from one direction to the next with the times you type (azimuth/seconds, e.g. `325/60, 0/60`), with those taken **From best directions** or **From the most crowded subsquares**: it waits while you transmit or there is a callsign in the field, and pauses if you turn the antenna some other way. Stops in forbidden sectors are skipped. While you are calling CQ the antenna does not move by itself, not even in the pauses, and the tour starts again one minute after the last CQ. With **Also turn while I call CQ, every N CQs** (off by default, N = 3) it makes N CQs per direction, listens for the whole pause after the last one, then turns; the automatic CQ waits for the antenna to arrive, a minute and a half at most. If you press F1 yourself, the CQ goes out at once. Next to each stop are the city and the 6-character subsquares with the most stations in that direction (e.g. «Roma JN61FU 23, JN61GV 23»), counted in the IARU robot database (iaru.oevsv.at) within 750 km of you; the distance is changed in **Subsquares within km**. **All subsquares** opens the complete list, square by square and for all countries: a click turns the antenna there. Below are the steps of **±1, ±2, ±5 and ±10** degrees, **free rotation** in both directions and **STOP**. With **Take the tropo forecast into account**, stations beyond 200 km weigh more where the tropo is open. It applies from 144 MHz up; on 50 and 70 MHz with its box; on HF it is off. Without a rotator it remains a reminder to turn by hand.

**Tropo** — forecast of tropospheric propagation for the next 72 hours, computed with the engine of **LIVETROPOVHF** by IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): the tropo index maps of William Hepburn (dxinfocentre.com) and of F5LEN (tropo.f5len.org) are read colour by colour and sampled along the great circle from your locator towards the main countries (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, North Africa…). In the box next to **Refresh** you choose the source: the two maps or just one, or **own (GFS)**, the default: LIVETROPOVHF's «Own» forecast computed by the module from the profiles of the GFS model (NOAA). It covers about 1000 km around your 4-character square, every 3 hours for 3 days, with the same index from 0 to 10, for 144 MHz. It downloads about 1.5 MB in a minute and a half, if downloading is on, at every new run of the model (four a day); if NOAA does not respond it tries Open-Meteo. Thin ducts close to the ground may escape it.

- The table has one row per direction (azimuth and distance) and one column every 6 hours; the number is the average index over the path, with the colours of Hepburn's legend. «Fino a» (Up to) is the distance up to which the average stays at 3 or above.
- The rose on the left shows the same directions at the time chosen in **Ora** (Time): the coloured ray reaches as far as the duct stays open.
- At the top the best opening forecast, with the azimuth to turn the antenna to and the bands to try (index 2–4: 144; 4–6: also 432; 6–8: also 1296; from 8: duct, microwaves too), limited to the bands of the contest.
- Click on a row (or on the ray): details and **Gira il rotore** (Turn the rotator) towards that direction.
- The maps are downloaded as LIVETROPOVHF does (same pages, same files, every 6 hours) and kept in the `tropo` folder of the profile: reopening the module within 6 hours they are not downloaded again. If the connection drops halfway, the previous maps stay for the missing hours and another attempt is made after an hour. If you give the folder of an installed **LIVETROPOVHF** and there are recent maps there (`Dati` folder), the module uses those without downloading anything; **Apri LIVETROPOVHF** (Open LIVETROPOVHF) starts the program for the full map and the real-time spots.

**Mappa tropo** (Tropo map), the button at the top of the module, opens a window with the forecast computed by YA-CONTEST from the data of the GFS weather model. The colours go from weak to very strong: with the arrows you look at the next 24 hours, with the buttons at the top you change band. The window does not take the keyboard away from the QSO field and you can put it wherever you like.

As soon as it opens, the module looks by itself for ducts, that is, the layers of air that carry the signal a long way. Green line towards a country: probable duct; orange: possible; dashed purple: not enough data; thin grey: no duct. A dashed green or orange line means that the duct arrives later, at the hours written under the country. With a click on a country you read at the bottom between which heights the duct lies, whether your antenna is inside it, at which hours (UTC) and on which bands. **Gira a…** (Turn to…) turns the antenna; it never moves by itself.

The first time it takes about two minutes to download the data, and you can cancel it; after that, once every 6 hours at most. In **Impostazioni…** (Settings…), in the «Strumenti VHF» (VHF tools) part, you turn off the button, the automatic search or the downloading, and enter the ground height: if it is empty, that of the terrain already downloaded is used or, if missing, that of the model, which near coasts and mountains can be far from the real one. The grid cells are about 100 km: the forecast tells you where to try, it does not guarantee the contact.

> ℹ Note: The index is a model forecast: always confirm with beacons and with cluster spots.

**Nel fascio** (In the beam) — who is inside the antenna lobe right now. The azimuth comes from the YA-CONTEST rotator (with **Segui il rotore** (Follow the rotator)); without a rotator you choose it by hand. The beamwidth per band is set in **Impostazioni…** (Settings…) (default 30° on 144, 20° on 432, 12° on 1296). As long as the module is open it also applies to the YA-CONTEST «outside the beam» warning.

- Sources: ON4KST chat users (in bold), cluster spots from 50 MHz up with a locator (from the comment or from the databases), locator databases (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, from the same folders as YA-CONTEST).
- In grey those you have already worked on the current band, in orange with ★ the new squares; at the bottom the list of new squares in that direction. Sorted by points (new ones first) or by distance.
- A click on a row puts callsign and locator into the YA-CONTEST field.

**Multibanda** (Multiband) — after every QSO the higher bands of the contest with that station appear: already done or to do, where it shows up as active (ON4KST chat right now, EME/GHz database, logs of previous contests in the log folder) and the points (IARU km). Click on a band to prepare the message (default «QSY 432.200?», editable). **Invia in chat e crea gli sked** (Send in chat and create the skeds) sends it privately in the ON4KST chat and adds to the Sked list one entry for each band to do (the first in 3 minutes, then every 3); **Solo sked** (Skeds only) does not write in the chat. The bands the station declares in its chat name are marked «dichiarata in chat» (declared in chat).

**MS / EME** — type the locator of the other station (or choose a station in the chat).

- On the left the next peaks of the main meteor showers (Quadrantids, Lyrids, Eta Aquariids, daytime Arietids and Zeta Perseids, Southern Delta Aquariids, Perseids, Draconids, Orionids, Leonids, Geminids, Ursids), with the date computed every year from the solar longitude and the ZHR from the calendar of the IMO (International Meteor Organization). Click on a shower to choose it.
- In the centre, hour by hour, the position of the radiant seen from the midpoint of the path and an estimate of the yield (the best hours in yellow): the radiant must be above the horizon, better at medium height and to the side of the path. The side tells you which way to move the antenna by a few degrees.
- On the right the Moon (azimuth and elevation from you and from the other station) and the EME windows of the next 48 hours, that is when the Moon is above the minimum elevation (default 5°) from both stations. The Moon position comes from LIVETROPOVHF (accuracy of about 0.3°). At the top there are also the Doppler of your echo and that with the other station, and **Track the Moon**, which makes the YA-CONTEST rotator follow it (chapter 10, «Rotators»).

### Panadapter in the VHF module

The **Panadapter** tab (at the bottom, next to **Aircraft scatter**) shows the same panadapter as YA-CONTEST — spectrum, waterfall, zoom, fixed scale, colours, cluster labels, ON4KST chat (in purple) and skimmer — but on the second screen, together with the chat. **Stacca in una finestra** (Detach into a window) moves it to a separate window; closing it returns it to the tab.

- **Only one program at a time uses the SDR.** **Apri il panadapter** (Open the panadapter) asks YA-CONTEST for the SDR: there the panadapter (and CW reception from the SDR) closes and the SDR opens in the module. If you reopen the panadapter in YA-CONTEST, the module closes its own and the SDR goes back to the main program; closing the module frees the SDR. To keep the SDR always in the main program untick **Panadapter nel modulo VHF** (Panadapter in the VHF module) in **Impostazioni › Radio, keyer e audio… › Panadapter** (Settings › Radio, keyer and audio… › Panadapter): the module receives a no with the reason.
- **Source and settings** (SDRplay, IC-7610, TCI or ExtIO, gains, transverter, the radio's IF output, IC-7610 offset and inversion, skimmer channels and threshold) remain those of YA-CONTEST: the module receives them with the link. From the module you choose only waterfall speed, averaging, colours, scale, spots and skimmer.
- **Clicks are carried out by YA-CONTEST**: click = QSY, right click = split (TX on the clicked frequency; right click on the red line = split off), click on a label = QSY and callsign in the field as in the band map. The same rules as in the main program apply: no transmission in the beacon segments, no command during transmission.
- **CW and RTTY skimmers**: they run in the module on the I/Q the module receives, with a box for each; the callsigns go into the YA-CONTEST band map (SKM, beacons in amber) and come back to the panadapter as labels.

**IC-7610 above 50 MHz.** The IC-7610 receives up to 60 MHz (HF and 6 m). From 4 m up (70, 144, 432 MHz…) the radio's transverter is needed (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Settings › Radio, keyer and audio… › Transverter › Table per band…)): the scale then shows the true frequency (IF + oscillator) and clicks go back to the IF. If the transverter is missing, or its oscillator does not bring the band within the radio's coverage, instead of the scale the warning «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 above 50 MHz: the transverter is needed … for the band …) appears with the **Apri le impostazioni…** (Open the settings…) button (it opens the Transverter tab in YA-CONTEST); the skimmer stops until the scale is true. The same rule applies in the YA-CONTEST panadapter.
