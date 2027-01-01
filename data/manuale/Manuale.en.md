# YA-CONTEST - User Manual

## 1. What YA-CONTEST is

YA-CONTEST ("Yet Another CONTEST logger") is a logger for HF and VHF amateur radio contests, written by IC8TEM. It runs on Windows (from Windows 7 SP1 to Windows 11), Linux and macOS, in C# with .NET 8 and Avalonia. It is free software: GNU General Public License v3.0 or later.

The program has **a single window**, which adapts to the screen: from a 1024×768 laptop to a 1920×1080 monitor and beyond. Inside the window are the log, the callsign field with the exchange, the F1–F12 macros, the check partial, the score, the cluster, the map, the text received in RTTY and CW with its waterfall, and the QTC pane in WAE.

What it does, in short:

| Part | What's there |
|---|---|
| Contests | 303 contest definitions in `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE with QTC, RTTY contests, IARU and ARI VHF, QSO parties…); N1MM UDC definitions can also be imported |
| Score | in real time: dupes, multipliers, status of the callsign on every band, distances and azimuths, rate, ODX |
| Entry | Enter ESM as in N1MM or CT/QARTest style, check partial (Master.dta, MASTER.SCP), N+1, call history, locators, exchange validation before logging |
| Radio | CAT with Hamlib (COM/USB port with internal bridge, or rigctld), networked Icom and Kenwood TS-890/TS-990 radios with LAN audio, PTT, TUNE |
| CW | WinKeyer, DTR/RTS lines, audio tone or CW via CAT; CW decoder with horizontal waterfall and DeepCW; CW keyboard |
| RTTY | reception with the IonoTTY engine (decoders A, B and C = DeepRTTY), vertical waterfall as in MMTTY, AFC, ATC, single-tone mute, Repeat Match; AFSK or FSK transmission |
| SSB | WAV voice messages processed as in WavPTT (volume, filter, compressor), voice composed letter by letter, TCI |
| Peripherals | amplifiers (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotators (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Network | telnet cluster with skimmer, UDP as in N1MM, WSJT-X/JTDX/MSHV, online score, Club Log, QRZ.com, multi-operator with interlock |
| Exports | Cabrillo 3, ADIF, EDI (one file per band), CSV, QSL labels, summary; import of Cabrillo and ADIF |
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
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 and later, 32-bit | .NET 6, Hamlib included, **without DeepCW** |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 and later | installer for the same package |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 and later, 64-bit | .NET 6, Hamlib included, **without DeepCW** |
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
| `log` | the logs (`.yalog`) and the day's decoded text (`decodifica_AAAAMMGG.txt`) |
| `dati` | databases: Master.dta, MASTER.SCP, call history, CALL3, VHF files |
| `voce` | recorded letters and digits for the composed voice |
| `WAV` | the voice message files |
| `contest` | imported contest definitions (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | downloaded cty.dat (takes precedence over the program's one) |
| `regolamenti.json` | result of the last rules check |

**Portable version.** The package contains the file `portable.txt.esempio`. Rename it to `portable.txt`: from then on settings and logs are kept in the `profilo` folder next to the program, for example on a USB stick. The installer does not copy `portable.txt`.

### First start

1. If the callsign is not set yet, the **Stazione** (Station) window opens by itself: enter callsign and locator (chapter 15).
2. **File › Nuovo contest…** (File › New contest…): choose the contest (chapter 4).
3. **Impostazioni › Radio, keyer e audio…** (Settings › Radio, keyer and audio…): radio connection, PTT, CW, RTTY, audio.
4. **Impostazioni › Rete…** (Settings › Network…): cluster, UDP, online score.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Settings › Databases › Download updated cty.dat and MASTER.SCP).
6. For phone: **Impostazioni › Macro e messaggi vocali…** (Settings › Macros and voice messages…).

### Updating the databases

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** downloads `cty.dat` from country-files.com (AD1C) and `MASTER.SCP` from supercheckpartial.com. The files go into the profile; the program reloads them at once and reopens the contest, so countries and points are recalculated. A message in the bottom bar says what was updated.

**Program updates.** At every start (after 15 seconds) and then every 6 hours, YA-CONTEST checks on GitHub whether there is a newer version. By default it does everything by itself and **never during the contest**: it downloads the new version in the background, checks that the file is identical to the published one (SHA-256 declared by GitHub), tells you with a line at the bottom and installs it **when you close the program**; the next time it opens already updated. The log, the settings and the portable profile are kept. How it updates depends on how you installed it:

| Installation | How it updates |
|---|---|
| Windows with the setup | On closing, the new setup runs silently (if you had installed for all users, Windows asks for administrator permission). |
| Linux with the .deb package | With apt, like the rest of the system: the package adds the signed YA-CONTEST archive by itself, so it arrives with **Aggiornamenti software** (Software Updater) or with `sudo apt update && sudo apt upgrade`; if the system has automatic updates (unattended-upgrades) it also installs by itself. Here the program only notifies. |
| Linux: `.rpm`, Arch, Slackware | Installed from an rpm, Arch or Slackware package: download the new one from the release page and install it over this one. |
| Portable folder (Windows zip, Linux tar.gz, macOS zip), `.AppImage`, `YA-CONTEST.app` | On closing, the new package is copied over the folder: your own files (profile, portable.txt) are not touched. The folder must be writable; if it is not, the release page opens. |

**Aiuto › Aggiornamenti del programma** (Help › Program updates) has: **Controlla adesso** (Check now); **Installa ora l'aggiornamento scaricato (e riapri)** (Install the downloaded update now (and reopen)); **Controllo automatico all'avvio e ogni 6 ore** (Automatic check at startup and every 6 hours) on/off; **Scarica da solo e installa alla chiusura** (Download automatically and install on closing) on/off (with «no» a window opens asking: **Installa ora e riapri** (Install now and reopen), **Alla chiusura** (On closing), **Più tardi** (Later), **Salta questa versione** (Skip this version)); **Anche le versioni di prova** (Test versions too) on/off (with «no» only the official versions arrive).

To install on Linux with apt (only once; then the updates arrive by themselves):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Or download `ya-contest_<versione>_amd64.deb` from the release page and install it with `sudo apt install ./ya-contest_<versione>_amd64.deb`: the archive is added by itself. The commands are `ya-contest` and `ya-contest-vhf`, and the two entries are in the applications menu (Ham Radio). To remove everything: `sudo apt purge ya-contest`.

**Included databases.** The package already contains `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (VHF locators) and `vhfdb_eme_ghz.txt` (EME and GHz), in the program's `data/db` folder: check partial, N+1 and locators work right away. A file with the same name in the profile's `dati` folder takes the place of the included one. At the first start, and then every 7 days, the program downloads updated `cty.dat` and `MASTER.SCP` by itself (silently; a message appears only if there is something new). The VHF locators of the IARU robot are not downloaded automatically, because the site does not allow it to programs: the included copy stays until you put a new one in the `dati` folder. If check partial finds no database, a warning with the remedy appears in the pane.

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
| Menu bar | File, Modifica (Edit), Impostazioni (Settings), Aiuto (Help); on the right contest name, callsign and UTC clock |
| Radio strip | frequency, mode button, RUN/S&P, TUNE, radio status; on the right the contest bands |
| Pane area | log, received text, QTC, check partial, points, cluster, map |
| Entry line | callsign, exchange fields, three information lines; on the right the F1–F12 macros in 3 rows × 4 columns |
| Status bar | QSOs, points, multipliers, QTC, ODX, rate; score; amplifier; on the right the transmitted text and the messages |

### Radio strip

- **Frequency** in kHz, read from the radio.
- **Mode button**. Click: next mode among the contest's modes; on HF it also goes through RTTY when the contest does not include it (a notice reminds you that the QSOs are worth 0 points). Right-click: all modes (CW, SSB, RTTY, PSK, FT8, FT4, FM). A mode not allowed by the rules is marked «non previsto dal regolamento: QSO a 0 punti» (not allowed by the rules: QSO worth 0 points).
- **RUN / S&P**. Click: toggles between the two (also Alt+U). In RUN the button is yellow.
- **TUNE**: carrier for tuning (chapter 10). While tuning the button changes colour and counts the seconds.
- **− 28 WPM +** (CW only, next to TUNE): the CW speed with the mouse, 1 WPM per click or with the wheel; PgUp / PgDn by 2.
- **Station panel** (optional): a row below the strip, only if there is a rotator (chapter 10, «Rotators») or a remote radio with IP-TRX-CTRL.
- **Radio status**: radio name and connection status, split, RIT, keyer and CW speed, rotator azimuth, any RTTY errors.
- **Contest bands** (on the right, at most 10). The band in use is highlighted; for the callsign you are typing the other bands are coloured: multiplier, new, dupe (struck through). Click on a band: QSY to the last frequency used on that band in the current mode, otherwise to a typical frequency.

### Status bar

On the left: `QSO`, `Punti` (Points), `Molt.` (Mults), `QTC`, `ODX` (VHF), `Rate` over the last 10 QSOs; then the score in large type and the amplifier status. If it is on, the noise reduction `NR 1,2 %` also appears there (CPU used; click = on/off). On the right: the text of the last transmission (`TX: …` or `▶ F1 …` in phone) and the program's messages, which disappear after 8 seconds.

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

**Log rows.** Right click on a log row opens the edit window for that QSO (OK saves, Cancel leaves it as it was; the score is recalculated from scratch either way). Right click on the empty part of the log opens the menu to choose how many rows to show (all, last 5, 10, 15, 20). **Visualizza › Righe del log: … — cambia** (View › Log rows: … — change) cycles through all, last 5, 10, 15, 20. With a number the log takes the height of those rows and the rest of the space goes to the received text and the waterfall.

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

**Log.** Columns: UTC, Banda (Band), Modo (Mode), Nominativo (Callsign) (with «(dupe)» for dupes), Inviato (Sent), then one received field per column with the contest's labels, Pt (points) and Molt. (new multipliers; «×2», «×3» if the QSO brings more than one). Double-click on a row: edit the QSO. Del: deletes the selected QSO. After clicking on the log just type: letters, digits and Enter go back to the callsign field.

**Check partial.** Four groups: callsigns from MASTER.SCP/Master.dta that contain what you type (the identical one in colour), **N+1** (callsigns differing by one character, sorted by the typical error of the mode), **Nel log** (In the log) (latest QSOs with similar callsigns; in grey those on the current band), **Call history / locatore** (Call history / locator). Click on a callsign: it goes into the callsign field.

**Multipliers by band and mode** (**Visualizza › Moltiplicatori per banda e per modo…** (View › Multipliers by band and mode…) or **Ctrl+M**): a window with one table for each multiplier type (country, zone, IOTA, province…); for each value worked a tick in the band and mode columns (CW, SSB, DIG) where you have already worked it, and the totals at the bottom. It updates by itself at every QSO; the **Cerca** (Search) box filters (e.g. DL, 14, EU-031). Under each table there is a summary: how many you have worked out of how many possible, and the list of the missing ones when the set is known (provinces, US states, sections and the other lists of the contest; CQ zones 1–40 and ITU zones 1–90); in IOTA, with the official list loaded, the count by continent (EU, AF, AS, NA, OC, SA, AN). For multipliers that count per band (for example the powiats of the SP DX RTTY, 380 abbreviations) there is also one row per band, «20 m: lavorati 12 su 380, mancano 368» (20 m: worked 12 of 380, 368 missing): a click opens it with the list of those missing on that band. In the map, the **Isole IOTA** (IOTA islands) choice shows the worked groups in orange over all the groups of the list.

**Rate trend** (**Visualizza › Andamento del rate…** (View › Rate trend…) or **Ctrl+R**): a window that updates by itself after every QSO (and every 30 seconds, because the rate of the last minutes changes even without new QSOs). Dupes do not count.

- At the top the rates in QSOs/hour: **last 10 QSOs** and **last 100 QSOs** (as in the status bar: the QSOs divided by the time from the oldest of them to now), **last 60 minutes**, **last 10 minutes**, and the **best 60 minutes** and **best 10 minutes** of the contest with the time they ended.
- The upper chart: the QSOs of each UTC hour, split by **band**, by **mode** or into **run / S&P** (choice **Barre** (Bars)). Fixed colours that can be told apart even by people who do not see colours well; beyond eight bands or modes the last ones go into «altre» (others). Hovering over an hour with the mouse shows the detail: QSOs, points, new multipliers, the split by band/mode, run and S&P, the cumulative totals and, if there is one, the previous log at the same hour.
- The lower chart, with the same time axis: the cumulative **QSOs**, **QSO points** or **score** (choice **Cumulato** (Cumulative)). The dotted line continues to the end of the contest at the rate of the last 60 minutes.
- **Confronta con** (Compare with): a log of the same contest (usually last year's) from the log folder, or **Altro file…** (Other file…); it is shown dashed, aligned by hours from the start, with the cumulative QSOs or points. **Togli** (Remove) hides it.
- The **Per banda** (By band) and **Per modo** (By mode) tables: QSOs, points, new multipliers, share of the total and QSOs of the last hour.
- **Proiezione a fine contest** (Projection to the end of the contest): start (the whole hour of the first QSO) and end (from the duration in the rules, if the definition gives it), average and current rate, how many QSOs at the end at the current rate and at the average rate, and an estimated score with the current multipliers (in reality they still grow: it is a cautious estimate).
- **Obiettivo** (Goal): type a number of QSOs or points; the window tells how many are missing and what rate is needed until the end, comparing it with the current one. The goal stays saved.

**Punteggio (Score).** Table per band with QSOs, points and one column for each multiplier type, then the totals, the score, the formula, (from 50 MHz up) the **Media pt** (Avg pts) columns (points per QSO, with the rules' calculation) and **Media km** (Avg km) (real average distance, without multipliers or bonus points), the dupes, the rate over the last 10 and 100 QSOs and the elapsed time.

**Bandmap e cluster (Bandmap and cluster).** The spots on the current band from the last 30 minutes, on a clickable frequency ruler (chapter 11).

**Mappa (Map).** Three views, from the pane's drop-down menu: **Locatori (VHF)** (Locators (VHF)), **Zone CQ** (CQ zones), **Zone ITU** (ITU zones). The initial view depends on the contest.

- Locators: worked squares in green, circles at 250, 500, 750 and 1000 km, a line for each QSO (the longest, the ODX, in yellow), the rotator sector, the station being looked up as a small purple square, the ODX written at the bottom. Your locator must be set in Stazione.
- Zones: world map with worked zones in green and the zone of the current callsign in yellow; at the bottom «zone lavorate: n/40» (zones worked: n/40) (or n/90).

## 4. Opening a contest and Cabrillo header

### New contest

**File › Nuovo contest…** (File › New contest…) opens the contest list. In the **Cerca** (Search) box type part of the name or of the Cabrillo code. It is a table with one row per contest: **Data** (Date: the next time it is run), **Contest**, **Cabrillo / titolo EDI** (Cabrillo / EDI title: the name written in the log file), **Modi** (Modes), **Bande** (Bands), **Ore** (Hours). A click on a column title sorts, another click reverses; by default the order is by date, from today onwards, and your choice is kept. A date in normal type is the published one; **≈** means calculated from the contest's rule (e.g. «second full weekend of March»), to be confirmed; in italics are the contests for which only the month is known («giorno da fissare» (day to be set)) and, at the bottom, those for which only a past edition is known. Resting the mouse on a row shows the text of the rules. On the right you choose the scope (**Tutti** (All), **HF**, **VHF / UHF / SHF**) and the dates (**Tutte le date** (All dates), **Solo date accertate** (Confirmed dates only), **Prossimi 30 giorni** (Next 30 days)). Contests reserved for stations of another country, or in which you score no points from your country, are shown **in grey** with the reason next to the name (e.g. «in classifica solo stazioni in Germania» (only stations in Germany are ranked), «da fuori W/VE non si fanno punti» (no points from outside W/VE)); the country comes from the callsign in **Stazione** (Station). They can still be selected.

At startup the program reopens the last contest and the last log. If a contest is opened without a specified log, the file is `CODICE_AAAA.yalog`.

**The basic data before you start.** Once you have chosen the contest with **Avanti** (Next) or a double-click, a form opens with the data that will go into the Cabrillo or the EDI: callsign, locator, zones, power, antenna, address, the items this contest uses in the exchange (province, section, IOTA, membership number), bands and modes, name, email, club, operators, category or EDI section. It is already filled in with the values last used in that contest, or else with the general ones; **Rimetti i dati di Impostazioni › Stazione** (Restore the data from Settings › Station) goes back to the latter. If you change the callsign (e.g. EA8/IC8XYZ) the zones are recalculated. The name of the file that will be created is shown below the locator. **Apri il contest** (Open the contest) creates the log; with **Annulla** (Cancel) the previous one stays open.

**File › Apri log…** (File › Open log…) opens an existing `.yalog` log: contest, callsign, locator and category go back to those it was made with, because they are written in the log.

When you open a contest:

- if the current mode is not among the contest's modes, the first mode of the contest is selected;
- if the band does not belong to the contest, a contest band is selected;
- the exchange fields and the log columns follow the rules;
- header data and category revert to those saved for that contest.

### The log file

The `.yalog` log is an append-only text file: every insertion, edit, deletion and QTC is a line written to disk immediately. It is named `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog` (contest, callsign, locator, date, time), for example `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` (the «/» becomes «-»): two logs of the same contest, one from home and one portable, can be told apart by name. If you correct the callsign or locator while the log is open, the file name changes too (not in multi-operator). The first line holds the basic data of the log. Logs made with earlier versions keep their name and get the data the first time you open them. If the PC shuts down, at most the QSO in progress is lost; a half-written line left after a crash is skipped on reload. **File › Apri cartella dei log** (File › Open logs folder) opens the folder.

### Data and category of this contest

**Impostazioni › Dati e categoria di questo contest…** (Settings › Data and category of this contest…) contains the header for the Cabrillo, the EDI and the online score. At the top, **Stazione in questo contest** (Station in this contest): callsign and locator used only in this contest (by default the general ones from **Impostazioni › Stazione** (Settings › Station); for example a special callsign or a portable locator). In the radio strip, before the frequency, the callsign and locator of the open contest are shown. These are the same data as in the form that opens before a new contest, and they **belong to the open log**: changing them does not affect the other logs. Those that match the general ones follow **Impostazioni › Stazione** if you change it.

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

The category is also used by multi-operator to choose the transmission rules (chapter 12). With the **CLASSIC** overlay (CQ WW and CQ WPX) the program also calculates the Classic score by itself, next to the normal one (chapter 5, *Operating hours and breaks*); without the word CLASSIC in the category it does not calculate it. The Cabrillo carries the category you chose. In IOTA an already saved DXPEDITION value is kept.

**Station log.** **File › Log di stazione** (File › Station log) opens the everyday log, outside contests: a single file, `STATION_log.yalog`, which never ends. It has no score, multipliers or dupes. You enter callsign, reports, name, QTH and notes; below the fields you read «Mai collegato» (Never worked) or how many times and when you have already worked that station.

**File › Copia questo contest nel log di stazione** (File › Copy this contest to the station log) adds the QSOs of the open contest, skipping those already there.

## 5. Logging QSOs

### The callsign field and the exchange

Type the callsign: everything is converted to upper case automatically. From 3 characters on, three lines appear below the fields:

1. country, continent, CQ zone, distance in km and azimuth;
2. **DOPPIO su questa banda** (DUPE on this band) (grey), or **Nuovo moltiplicatore: …** (New multiplier: …), or **Nuovo · n punti** (New · n points). The callsign is coloured as in N1MM: **green** if it is worth at least two different multipliers (e.g. CQ zone and country), **red** if it is worth one, struck through if it is a dupe;
3. with QRZ.com active, name, city, locator, QSL manager and LoTW (chapter 13).

The exchange fields change according to the contest and, if the rules require it, according to the callsign (e.g. W/VE or DX). In the entry line, after the callsign, comes first what you send: **RST tx** (it can be changed, for example in a mixed CW/SSB QSO) and in bold the **number** and the other data sent when the contest requires them; then what you receive (**RST rx**, number, locator, multiplier). The RST field is filled in automatically with 599 (59 in phone) and follows mode changes: going from CW to SSB 599 becomes 59 and vice versa (a report you typed yourself, other than 59/599, stays). The CQ and ITU zone fields are filled from cty.dat; if you correct the zone, your value is kept. The call history fills empty fields with the already known exchange. A value proposed by the program (call history, zone, IOTA, locator) is **grey and italic** until you confirm it with Space, Tab or Enter in the field, or type it again: this way you can tell what you heard from what the program expects. Logging is not blocked; if you change the callsign, an unconfirmed value is updated or removed.

**Moving between fields.** Space or Tab: next field; moving forward, an already filled RST field is skipped. Shift+Tab: previous field.

**Cut numbers.** With **Numeri abbreviati** (Cut numbers) on (the default, chapter 15) in the serial number you can type N = 9, T or O = 0, A = 1: «1TN» becomes 109 as you type. The log records the digits.

### Enter: ESM or CT/QARTest style

It is chosen in **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Settings › Radio, keyer and audio… › Enter key). The default is ESM.

To turn it on and off while operating there is the **ESM** button next to RUN: green = on. With ESM on, the F buttons that will be sent at the next Enter have a border. It works in CW, RTTY and phone.

**ESM (as in N1MM)**, in RUN:

| Situation | Enter does |
|---|---|
| callsign field empty | F1 (CQ) |
| dupe callsign | F6 (QSO B4) |
| incomplete exchange | F5 + F2 (his callsign and exchange) and focus to the next field |
| you have already answered that callsign and the cursor is on the exchange, still empty | F8 (AGN): asks for a repeat |
| complete exchange | F3 (TU) and logs the QSO |
| exchange complete, but you corrected the callsign after answering | F5 + F3 (correct callsign and TU) and logs the QSO |

In S&P:

| Situation | Enter does |
|---|---|
| callsign field empty | nothing |
| incomplete exchange | F4 (my callsign) and focus to the next field |
| complete exchange | F2 (exchange) and logs |

In phone F5 + F2 are two voice messages one after the other, with PTT keyed.

**CT/QARTest style**: Enter logs the QSO when the exchange is complete; Ins = his callsign and exchange; + = F3 (TU) and logs.

The **Ins** key sends «his callsign + exchange» in ESM mode too.

### Checks before logging

Before logging, the program checks the fields:

| Field | Check |
|---|---|
| Locator | 6 characters (or 8; 4 where the rules allow it), valid |
| 4-character square | valid (e.g. JN61) |
| Serial number | digits only, at most 5 |
| CQ zone | 1–40 |
| ITU zone | 1–90 |
| Field with list | the value is in the allowed list (provinces, states, sections…) |

In the UBA contests (UBA DX, PSK63, Spring, ON Contest) a **UBA section that is not in the list** does not block: the QSO is logged as written and under the fields appears «⚠ sezione … non in elenco — accettata come scritta» (section … not in list — accepted as written); the QSO also ends up among the QSOs to review (File › Verifica del regolamento (Rules check)). «XXX» (non-members) is in the list: no warning, but in the UBA DX it does not count as a multiplier. Belgian special callsigns (OR, OS, OQ, OP0…) count as a separate prefix, calculated as in the WPX (OR50UBA → OR50, OS0S → OS0).

If a field is not valid, the QSO is not logged: the message says what is wrong and the focus goes to the field. **Ctrl+Enter** logs anyway.

Then there are the **soft warnings**, the most frequent errors found in log checking:

- callsign absent from the databases, with similar ones present («forse …» (maybe …));
- locator different from the one known for that callsign (outside VHF contests; in VHF see below);
- serial number much higher than those received in the last two hours (at least 10 QSOs are needed).

- IOTA: reference that does not exist in the list, of a DXCC country other than the callsign's, or different from the one known for that callsign (from the log, the call history, a cluster spot or the country).

At the first Enter the warning appears (in yellow, with «Invio di nuovo per registrare» (Enter again to log)); at the second Enter the QSO is logged.

**VHF contests: locator to confirm.** In contests with a locator exchange (from 50 MHz up), if the received locator does not match the one of the previous QSO with the same station in this log, of the call history or of the databases (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), a small question appears before logging, for example «JN61FW atteso (call history): registro JN61FX?» (JN61FW expected (call history): log JN61FX?). **Enter** = Yes, the QSO is logged with the written locator; **Esc** = No, you go back to the locator field to correct it. If the station is known in several squares and the written locator is one of them, it asks nothing. Unusual distances are not flagged during operation, only in the rules check.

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

**/MM stations in the CQ WW (CW, SSB and RTTY).** Maritime mobiles have no country: they count only as a zone multiplier, never as a country, without warnings. The zone is the one you receive (the home callsign's zone is not proposed and it is not compared with cty.dat); points are counted from the continent of that zone (I2XYZ/MM in zone 15 is worth 1 point for an Italian, not zero as the same country). Zones straddling two continents (20, 28, 40) and an /MM without a zone count as another continent. In the WPX /MM does not change the prefix. The sent serial number is the highest already sent + 1, so it is not repeated after a deletion. Single or from 001 on each band is decided by the contest rules (IARU R1 VHF/UHF/µW and almost all VHF contests scored by km: per band; Field Day di Ferragosto: single): the choice can be read in **Impostazioni › Dati e categoria di questo contest** (Settings › Data and category of this contest), row «Progressivo» (Serial number).

### Correcting the log

| Action | How |
|---|---|
| Edit a QSO | double-click on the row, or **Modifica › Modifica QSO selezionato (o l'ultimo)** (Edit › Edit selected QSO (or the last one)) |
| Delete a QSO | Del on the row, or **Modifica › Cancella QSO selezionato** (Edit › Delete selected QSO) |
| Undo the last change | **Ctrl+Shift+Z**, or **Modifica › Annulla ultima modifica al log** (Edit › Undo last log change) |
| Clear the entry line | **Alt+W** |

The **Modifica QSO** (Edit QSO) window:

| Box | What it does |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (UTC time (yyyy-mm-dd hh:mm:ss)) | QSO time |
| Frequenza (kHz) (Frequency (kHz)) | the band is recalculated from the frequency |
| Modo (Mode) | QSO mode |
| Nominativo (Callsign) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Received: RST, Received: Locator, …) | one box for each item of the contest exchange (like the separate ADIF fields: RST_RCVD, SRX, GRIDSQUARE…); if the QSO has extra values, **Ricevuto: altro** (Received: other) appears |
| RST inviato (RST sent) | if you change it and do not touch the sent exchange, the exchange is updated too (RST_SENT in the ADIF) |
| Progressivo inviato (Sent serial number) | if you change the number and do not touch the sent exchange, the exchange is updated too |
| Scambio inviato (Sent exchange) | as it appears in the Cabrillo (e.g. 599 015) |

A copy is edited: the QSO in the log changes only with OK. Undo applies to insertions, edits and deletions made since the log was opened. **Non contare (X-QSO)** (Do not count): the checkbox in the edit window (right-click on the row), or the item in the Modifica menu, keeps the QSO in the log with 0 points and no multipliers; the row shows «(non conta)» and in the Cabrillo it is written as `X-QSO:`, so the other station does not become «not in log». The station can be worked again. `X-QSO:` lines of an imported Cabrillo do not count either. In EDI files, which have no X-QSO, the QSO is written with 0 points.

### Operating hours and breaks (Ctrl+O)

Many rules limit the operating hours of the single operator: CQ WPX 36 hours out of 48, WAE 36 out of 48, ARRL 10 m 36 out of 48, Sweepstakes 24 out of 30 (all stations), ARRL RTTY Roundup 24 out of 30 with at most two breaks, NAQP 10 out of 12, IOTA 12 out of 24 in the 12-hour category, CQ WW and WPX «Classic» 24 out of 48, VHF «6 hours» in at most two periods. CQ WW, ARRL DX and IARU HF have no limits. **Visualizza › Ore di attività e pause** (View › Operating hours and breaks) (Ctrl+O) shows, for the category chosen in *Dati e categoria di questo contest* (Data and category of this contest):

- the rules: maximum hours, minimum break, maximum number of breaks or periods, the 10-minute rule and band changes per hour in multi categories, with the source in the rules (limits not yet confirmed are marked as provisional);
- in large print the hours used, those left (green, orange below 30 minutes, red when they are over), the break in progress and how much break you still have to take to reach the end;
- the contest timeline: activity in blue, valid breaks in green, gaps too short (which count as activity) in orange, declared breaks above the bar, «now» in red;
- the list of stretches without QSOs, with those that count as a break and those that do not;
- the tips: at what time the hours run out if you operate without stopping, how many breaks are left, the hours of the day with the fewest QSOs so far (the best ones to stop).

**How they are counted.** As log checkers do, every minute with at least one QSO (or one QTC in the WAE) is activity; a series of minutes without QSOs is a valid break only if it reaches the minimum length, otherwise it counts as activity. Between two QSOs, therefore, leave one minute more than the minimum: for a 60-minute break, after a QSO at 12:00 the next one at 13:01 or later (12:00 → 13:00 leaves only 59 free minutes). The time before the first QSO and after the last one is a break; in the Stew Perry those minutes also count as activity if the gap is shorter than 30 minutes. In the ARRL RTTY Roundup only the two longest breaks count. If you exceed the limit, the program tells you from what time and how many QSOs risk not counting (many rules count only the first hours). It is only a warning: you can keep logging and the extra QSOs stay in the log and in the score (also in the Sweepstakes, 24 hours out of 30): the log checker decides.

**Classic score.** If the category has the CLASSIC overlay (CQ WW, CQ WPX), under the score appears «Classic (prime 24 h di attività)» (Classic (first 24 h of activity)) with the score of only the first 24 hours of activity, counted as above with breaks of at least 60 minutes: the rules say that, if the log has more, only the first 24 count. If you have exceeded them, the row says from what time the QSOs do not count for the Classic; the normal score stays that of the whole log. The same row is in the summary and in the rules check.

**FT4 Field Day, 12-hour categories.** Under “Time” choose 12-HOURS: the program itself counts the 12 UTC clock hours with the most points, even if not consecutive; next to the score you read for example “(12/20 h)”.

**Declared breaks.** «Inizio pausa» (Start break) and «Fine pausa» (End break) mark the break you are taking; «Aggiungi pausa…» (Add break…) writes one by hand (`gg/mm hh:mm - gg/mm hh:mm`, or just `hh:mm - hh:mm`, with a note after the semicolon). The program tells you whether it is valid, too short or has a QSO inside it. What always counts is the minutes without QSOs in the log: declaring the break serves to keep track of it. The start of the contest is taken from the rules and from the first QSO; with «Cambia inizio…» (Change start…) you choose it yourself. **Test QSOs.** At the start time, if the log holds a few QSOs (30 at most) made in the previous three hours, the program asks whether to archive them and start again from 001; a full copy of the log stays in the log folder, in a `.prova-….yalog` file. The window does not take the focus, so you can keep typing. If the rules do not give the time, the question appears only after you choose it with «Cambia inizio…».

**CQ Bande Basse Italia, 160 m.** The rules allow at most 10 minutes from the first QSO on 160, then a 10-minute break; a QSO on another band closes the session. Next to the clock there is the countdown (“160 m: until 18:42” or “160 m: break until 18:53”), with a warning 2 minutes before the end. A QSO during the break can be logged, but the program warns you. The MDXC number received goes in the third field: it is worth 10 points (20 for IQ and IY).

When 30 and 10 minutes of activity are left, and when they run out, a warning appears in the bottom bar (it can be turned off in the same window).

**Clock.** At startup the program asks an NTP server for the time (pool.ntp.org, then time.google.com) and warns if the PC clock is off by more than 2 seconds, saying by how much: it must be corrected in Windows before the contest, because QSO times come from the PC. The PC time is not changed. The check can be turned off, or repeated at once, in the operating hours window; if there is no network or UDP port 123 is closed, nothing happens.

### Rules check and QSOs to review

**File › Verifica del regolamento** (File › Rules check) checks the log before submission: category, power sent in the exchange above the category maximum (ARRL DX from outside W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Power sent 1000 W, category LOW (max 100 W))), QSOs not allowed or out of segment, operating hours and breaks, Classic score if declared, 10-minute rule and band changes in multi, serial numbers that do not increase, where and when to send the log. Below is the list of **QSO da rivedere** (QSOs to review), one per row with the reason:

- callsign not in MASTER.SCP (for /P, /MM and similar the home callsign also counts): «unico, non in MASTER.SCP» (unique, not in MASTER.SCP) if you worked it only once, otherwise how many times;
- without MASTER.SCP loaded, all unique callsigns;
- CQ or ITU zone different from the expected one: from the call history, or from cty.dat in countries with a single zone (for USA, Canada, Asiatic Russia, Australia, Brazil and the other countries with several zones only from the call history). The CQ WW /MM stations are not compared.
- VHF contests: distance beyond the plausible maximum for the band and the mode, «spesso un locatore copiato male» (often a miscopied locator). Maximums in phone and CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 and 9 cm 1000, 6 and 3 cm 900, 24 GHz 600, millimetre waves 400–200; with FT8/FT4 and meteor scatter (MSK144, JT6M, FSK441) a little more (2 m: 2500 and 2400 km). 6 m (Es, F2) is not checked.
- ARRL 160 m: ARRL/RAC section that does not match the callsign's area (e.g. W1ABC sending STX; KH6 = PAC, KL7 = AK, KP4 = PR or VI, VE3 = ONE/ONN/ONS/GH). During the QSO the same warning appears under the fields («— accettata come scritta» (accepted as written)) and the QSO is logged as it is: in the USA you can operate outside your own area, the portable «W1ABC/5» counts for area 5.
- value accepted outside the list (e.g. «sezione QQQ non in elenco» (section QQQ not in list) in the UBA contests, or an SP DX RTTY powiat that is not in the official list).
- zone, province, section, island or locator different from those the same station sent in the other QSOs: “Zone 04, in the other QSOs 05”;
- callsign worked only once and almost the same as one worked several times: “similar to K5ZD, worked 3 times”.

**ARRL 10 m, mixed exchange.** W/VE and XE (also KH6 and KL7) send state or province, DX stations a serial number. If a DX station sends an abbreviation or a W/VE/XE sends a number, the QSO is logged as written, with a warning under the fields («… — accettato come scritto» (… — accepted as written)) that does not block; the rules check says how many there are. The QSO is worth its points; a number instead of the state gives no multiplier, while for a DX station the multiplier comes from the callsign anyway.

**Double-click** on a row opens **Modifica QSO** (Edit QSO); after OK the list updates. Correct callsigns stay as they are: the list is for re-checking them, it removes nothing.

In the WAE the list of **QTC da rivedere** (QTCs to review) follows, one row per series: time outside the contest period; callsign of a received row that is not in MASTER.SCP (if loaded); incomplete series (fewer rows than declared in «n/m») or row without time, callsign or number; numbering of your own series skipped, repeated or backwards, and series from the same station received twice; more than 10 QTCs with the same station; QSO reported to the station itself; QTC in the direction not allowed (EU-EU, or DX-DX in CW/SSB).

## 6. F1–F12 macros

The F1–F12 keys (or the buttons to the right of the entry line) send the macro of the current mode: CW, RTTY (also PSK and the other digital modes) or the voice message in SSB, FM and AM. The button shows the macro's label.

**Right-click on a button**: **Macro e messaggi vocali** (Macros and voice messages) opens right on the field of that key and that mode.

### Default macros

| Key | CW | RTTY | SSB (label) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Exchange) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (My call) |
| F5 | `!` | `!` | Suo call (His call) |
| F6 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F7 | `?` | `AGN?` | ? |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

### Variables

| Variable | Becomes |
|---|---|
| `*` or `{MYCALL}` | your callsign |
| `!` or `{CALL}` | the callsign in the field |
| `#` or `{NR}` | the serial number to send (3 digits) |
| `{EXCH}` | the exchange to send according to the contest |
| `{LOC}` | your locator |
| `{WIPE}` | does not transmit: clears the entry line |
| `{SPOT}` | does not transmit: sends to the cluster the spot of the callsign in the field on the current frequency |
| `{LOG}` | logs the QSO after the message, in CW, RTTY and phone. With an incomplete exchange it does not transmit and warns you; with an empty callsign field it only sends the message |
| `<` and `>` (CW only) | speed +2 or −2 WPM from that point; at the end of the message it returns to the previous speed |
| `{CR}` (RTTY only) | new line at that point |

In CW 599 always becomes 5NN; in the serial number zeros and nines are cut according to **Numeri tagliati in CW** (Cut numbers in CW) (chapter 15). Zones and the other fields always stay in digits: in the CQ WW «5NN 15» is sent, even when the serial number of the QSO is the same number as the zone. In the ARRL DX from outside W/VE the power is sent exactly as you write it in *Potenza (W)* (Power (W)) of the station data («5NN 100», «5NN 1000»): no automatic 1K or KW and no cut numbers; if you prefer «KW» or «1TT» write them in the macros.

The default macros have no `{LOG}`: to use it, write it at the end of the closing message, for example F3 = `TU * {LOG}`. With ESM on the QSO is still logged only once.

### Automatic new line in RTTY

In the RTTY section of the macro window there is **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Automatic new line — New line before and after each RTTY macro (recommended)), on by default. Each macro starts on a new line and ends with a new line, as in MMTTY and contest programs: the receiving station sees each over on its own line. When off, only the text followed by a space is transmitted.

### Importing N1MM macros

**File › Importa › Macro N1MM (.mc)…** (File › Import › N1MM macros (.mc)…) reads one or more `.mc` files. The F1–F12 keys of the first section (RUN) are used; the S&P macros that follow are not read. The group is determined as follows: files with WAV or with «SSB» in the name → voice messages; «Digi» or «RTTY» in the name, or `{TX}` in the text → RTTY; otherwise CW. N1MM variables are converted (`{SENTRST}` → 599, `#` → `{NR}`); those YA-CONTEST does not know are removed.

## 7. CW

### Transmission

The keyer is chosen in **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Settings › Radio, keyer and audio › CW keying):

| Choice | How it transmits |
|---|---|
| none | no keyer |
| winkeyer | WinKeyer on the chosen port; speed, weight and PTT timing come from YA-CONTEST |
| dtr / rts | DTR or RTS line of a serial port (also the same as the CAT one, with the internal bridge) |
| audio | CW tone to the radio's audio input, the radio stays in USB/AM/FM |
| cat | the CW is generated by the radio via CAT, if Hamlib allows it |

With DTR/RTS, if the PTT uses the same line as the keyer, no separate PTT is used.

**Speed.** PgUp / PgDn: ±2 WPM, applied immediately to the keyer too (from 10 to 60 WPM). The speed is saved. In macros `<` and `>` change it for a stretch.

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

**Audio skimmer (receiver passband).** With the box on (default), the same radio audio also goes to a skimmer that decodes **all the CW inside the filter at once** (from 200 to 3200 Hz of tone, up to 8 signals, strongest first, even only 70 Hz apart), not only the one on the pitch. Callsigns calling **CQ or TEST** (e.g. «CQ IZ0JNY», «TEST IZ0JNY») or that repeat go into the band map as **SKM** spots (light blue diamond, «SKM nn wpm»), at the true frequency: dial + (tone − pitch), reversed in CW-R. To see more of them a wide filter helps (2.4–3 kHz): the default dedicated filter in CW is 600 Hz, and you can widen it with Ctrl+Shift+F or in the settings (chapter 10); while transmitting the skimmer does not listen and it restarts at every QSY. The status line of the pane says how many channels are open and how many spots it has given. It handles clean signals well from about 5 dB above the noise in 500 Hz (about 10 dB in its 31 Hz channel), even at 38 WPM; with QRM, strong QSB or irregular hand keying it may lose or get characters wrong, which is why only what repeats or follows CQ/TEST counts.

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

**Ritardo PTT → RTTY** (PTT → RTTY delay) (default 150 ms): before the first character. In AFSK the mark tone is transmitted, in FSK the PTT stays keyed on mark; the receiving station locks on and does not lose the first letters.

The transmitted text appears in red in the **Testo ricevuto** (Received text) pane, on a new line, **as it goes out**: in FSK character by character as the keyer sends it, in AFSK following the transmission timing (PTT delays, mark tone, about 165 ms per character at 45.45 baud). With **Esc** the echo stops where the transmission stopped. In the file `decodifica_AAAAMMGG.txt` it is marked `[TX]`.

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

**Width.** With a sound card or LAN audio the window is **600 Hz around the pair** (wheel: 600, 500, 350 Hz): the radio has already filtered, RTTY filters are narrow. The whole 0–3000 Hz band will be useful with an SDR, which is not yet a reception source today.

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

**Callsigns on hold.** While you work a station, **Ctrl + click** on another callsign puts it on hold, in a line above the free text, with the band map colours. In RUN, once the QSO is logged, the next one goes into the field by itself; with Enter (ESM) a single message is sent instead of F3: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. Click on a callsign on hold: into the field now; right-click: removed. Stations already worked are not added; changing mode, or frequency by more than 1 kHz, empties the line.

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

The WAV files are kept in a folder next to the log, about 0.4 MB per QSO. Beyond the maximum space (by default 2 GB per log) the oldest ones are deleted. To listen again: right click on the QSO in the log, **▶ Replay this QSO**. Playback goes to the PC headphones, never to the radio, and stops if you transmit.

### Receive noise reduction (RNNoise)

> **IMPORTANT — you listen from the PC, not from the radio.** The cleaned audio comes out **only from the headphones or speakers connected to the PC** (the output chosen in **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Settings › Radio, keyer and audio › Audio › Listening output)). The **radio's** speaker and headphone jack keep giving the original audio, with all the noise: the program cannot change it. Turn the radio volume down (or move the headphones to the PC), otherwise you hear the two audios together, a few tens of milliseconds apart. At the first switch-on the program reminds you with a warning.

In SSB, AM and FM the program can clean the receive audio with **RNNoise**, a small neural network for removing noise from speech (Xiph.Org, BSD licence). It is a test feature, **off by default**.

The path is: audio from the radio (the same **Ingresso (dalla radio)** (Input (from the radio)) as the decoders, or the radio's network audio with **Audio dalla rete** (Audio from the network)) → 48 kHz → RNNoise in 10 ms chunks → mix with the original → PC **Uscita per l'ascolto** (Listening output).

| Checkbox (Impostazioni › Radio, keyer e audio › Audio) | Default | What it does |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (SSB noise reduction (RNNoise neural network)) | off | turns on the cleaned listening on the PC headphones |
| Uscita per l'ascolto (cuffie del PC) (Listening output (PC headphones)) | default | the PC sound card or headphones; **not** the sound card connected to the radio (that one is for transmitting) |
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
| Salva (Save) | puts the QTCs in the log |

In **CW** and **SSB** type the dictated line and press **Enter** on the number: the roger goes out (in CW just `R`) and the cursor moves to the next line. In SSB you say the roger yourself, or a WAV file chosen by right-clicking the button says it. In **RTTY** the lines fill in by themselves from the received text (see the RTTY chapter).

**Transmitting.** When the session opens the lines are already prepared, with the oldest QSOs not yet passed: at most 10 per station, never the QSOs with the station itself.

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

**Saving.** Only with «Salva» do the QTCs enter the log and the score grow: 1 point per QTC, for both stations. First the callsign, series, times, numbers, duplicates and the limit of 10 per station are checked. If there are fewer lines than announced the program warns you; press «Salva» once more to keep the ones you copied. In the Cabrillo they come out as `QTC:` lines.

The texts for roger, AGN, ready and closing are changed by right-clicking their button.

**QTCs in the log.** Each QTC has its own row in the log, in time order and in a different colour: the Modo (Mode) column shows «RQTC» (received) or «SQTC» (sent), as in N1MM, Nominativo (Callsign) the station you exchanged it with, the exchange columns the series, the time, the callsign and the number, and at the end «QTC ricevuto» (QTC received) or «QTC mandato» (QTC sent). Double-click or right-click to correct it, Del to delete it; Ctrl+Shift+Z undoes.

**QTC window (Alt+Q).** Opens a separate window for the callsign in the field or, if it is empty, for the last QSO. As a European it opens in **Ricezione** (Receive): the series already has the number of possible rows (e.g. «/10», or «/3» if you have already received 7) and the cursor on the series number, which is given by the sender; rows beyond the limit of 10 QTCs per station are disabled. In CW and SSB type the dictated rows (Enter on the number = next row); in RTTY click on the rows of the received text or paste them into the «Riga» (Row) field. **Ctrl+Enter** logs the series. From outside Europe (or when you choose «Invio» (Send)) the window prepares the next series from the **queue** of QSOs not yet passed: at most 10, never the QSOs of the station itself, within the QTCs left with it, with the series number following the last one sent; **Trasmetti serie** (Transmit series) sends it (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Mark as passed) logs it and prepares the next one.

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

If the radio does not respond, the program retries on its own. The frequency read goes into the strip; the radio's mode changes the program's mode (in an FT8/FT4-only contest, or with WSJT-X active, DATA/USB counts as FT8/FT4). The program remembers the last frequency on each band and mode.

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
- The **pairing key** is in the YA-CONTEST settings (impostazioni.json) like the radio and service passwords: do not give that file to others. To revoke access: on the server «togli l'accesso» (revoke access) for that client, in YA-CONTEST «Dimentica» (Forget).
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

**CW skimmer.** On HF and on VHF, in contests that include CW and with all four I/Q sources, while the SDR is receiving (panadapter open or CW reception from the SDR), YA-CONTEST decodes by itself the CW of the whole received band: it finds the narrow carriers above the noise (the strongest first, up to 24 at once by default), decodes each one with the classic decoder and extracts the callsigns. **They do not have to be calling CQ:** callsigns read inside a contact are spotted too, even if with the antenna turned elsewhere you hear only one of the two. That way you can turn the antenna and try to work one of them. A station that is calling has a **solid** diamond and the label «CQ»; one that is in a contact has a **hollow** diamond and «in QSO» (it is not always known which of the two is transmitting: «IK1ABC 599012» is said by the station working IK1ABC). Every callsign is **verified**: if it is known (MASTER.SCP, locator databases, log, band map, ON4KST chat) it goes in at once; if it is unknown it goes in only if it has been read twice or is calling CQ, and it carries the «?» until it is heard again after more than a minute. Wrong copies of an already verified station on the same frequency are discarded. The locator sent right after goes next to it (SKM JN45). Skimmer spots have a **light blue diamond** (solid or hollow) in front of the callsign and «SKM» with the speed on the right; in the panadapter the label has a dashed box and in the side column the tag SKM. The frequency is the real one of the carrier (with transverters). Callsigns ending in **/B** are **beacons**, and so are all decodes in the beacon segments (144.400–144.500, 432.400–432.490, 1296.800–1296.994 MHz): in **amber**, in italics, with the word «beacon»; they are neither new nor multipliers, Ctrl+Up/Down skips them and a click only brings the radio to listen to them, without a callsign in the field. If it is off, it **turns on by itself** when CW signals are seen on the spectrum (**CW skimmer on its own** in the settings); if you turn it off by hand it stays off until the next start. The **Skimmer CW** (CW skimmer) box in the panadapter bar turns it on or off (next to it: open channels and callsigns found); in **Impostazioni › Radio, keyer e audio… › Panadapter** (Settings › Radio, keyer and audio… › Panadapter) there are also the number of **channels** and the **minimum SNR** (10 dB by default, measured in the channel of about 100 Hz). Decoding handles well signals from about 6 dB above the noise in 500 Hz; below that, or with strong QSB and irregular hand keying, it may lose characters or get them wrong: a callsign with «?» in the band map may be wrong (it is not in MASTER.SCP but a similar one is).

**SSB voices.** With the panadapter open, in contests that include SSB, the program recognises from the spectrum where someone is talking, without listening to the voice, and puts **SSB?** on the band map at that frequency. If the occupied width reaches 1500 Hz, the frequency is assigned to SSB: the mark becomes **SSB**, with the width beside it, and the occupied stretch is shown on the spectrum. A click (or Ctrl+Up/Down) takes the radio there, without writing anything in the field. The mark does not say who it is: it also appears on the frequency of a station already worked, because it may be another one. It fades 20 seconds after the last voice and comes back if someone talks again. It is turned off from **Filters › Mark voices seen on the panadapter (SSB?)**; the seconds are changed in **Settings › Network… › Band map**. It needs signals about 6–10 dB above the noise and a spectrum at least 12 kHz wide; the frequency is accurate to within about 100–200 Hz. It also works from the VHF module panadapter.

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

The IC-7610 has on its rear panel a **USB 3** socket that sends the receiver's I/Q: 1.92 million samples per second, i.e. about **±960 kHz** around the radio's frequency. YA-CONTEST can use it instead of an SDRplay as the source of the **panadapter** and of the **CW and RTTY skimmers**: same spectrum, waterfall, spot labels, click = QSY, right button = split, zoom. On HF you see almost a whole band; on VHF, with the radio on a transverter IF, the scale shows the true frequencies (144 MHz, not 28 MHz) thanks to the radio's transverter (**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio** (Settings › Radio, keyer and audio… › Transverter › On the radio)). With the IC-7610 the skimmers work over about ±200 kHz around the radio's frequency (their I/Q is reduced to 480 kS/s so as not to load the PC). The diversity CW channel remains SDRplay-only.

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

- **Sulla radio** (On the radio): the radio works on the intermediate frequency (e.g. 28 MHz) and the transverter takes it to the band (e.g. 144 MHz with a 116 MHz oscillator). The program shows, logs and sends to the cluster the real frequency; when you change frequency (bandmap, callsign field, macros) the radio receives the right intermediate frequency.
- **SDR sulla IF della radio** (SDR on the radio's IF) (on by default): the SDR connected to the intermediate frequency of the radio's transverter does the same subtraction, RF − oscillator: with 144.350 MHz and a 116 MHz oscillator the SDR goes to 28.350 MHz, not to 144.350.
- **Sull'SDR** (On the SDR): an SDR that receives behind its own transverter (takes precedence over the box above).
- **Oscillatore sopra** (Oscillator above): for transverters in which the real frequency is oscillator minus IF.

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

### TUNE

The **TUNE** button transmits a carrier for the seconds in **TUNE (secondi)** (TUNE (seconds)) (default 5, from 1 to 60). Press TUNE again, or Esc, to stop.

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

The status appears in the bottom bar: OPER/STBY/TX, band, power, SWR, temperature and any fault (with ⚠, in alarm colour). **Click** on the status: OPER/STBY. **Ctrl+click**: alarm reset. With **Banda automatica** (Automatic band) the amp follows the radio's band, never during transmission.

> ⚠ Warning: The amplifier protocols have been tested with simulators built from the official documents, not with a real amplifier. Details in `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Amplifier bands

The amplifier works only on the **allowed** bands: those the model covers, minus those you exclude in **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Settings › Radio, keyer and audio… › Amplifier › Bands excluded for the amp) (for example 6 m without an antenna, or 60 m if you do not want the amp there: on the Italab 60 m goes through the 40 m filter and it is your choice).

| Model | Bands covered |
|---|---|
| ACOM S series, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, 60 m included |
| ACOM 2000A | 160–10 m, without 60 and 6 m |
| PowerGenius XL | 160–6 m, without 60 m |

When the radio goes to a band that is not allowed, according to **Fuori dalle bande ammesse** (Outside the allowed bands):

- **STBY automatico** (Automatic STBY) (default): the amp goes to STBY and you transmit without it; no band command is sent for that band. Before every transmission by the program (CW, RTTY, voice, CW keyboard) the program waits for the amp to confirm STBY: if it does not confirm within one second, it does not transmit.
- **Blocca la trasmissione del programma** (Block the program's transmission): no PTT until you go back to an allowed band.
- **Solo avviso** (Warning only).

With **Rimetti OPER** (Restore OPER) the amp goes back to OPER by itself when you return to an allowed band, but only if the STBY had been set by the program, with no alarms and after the amp has confirmed the right band. Never band, STBY or OPER commands while transmitting.

The contest bands **never block** the amplifier: outside the contest you also operate for awards, WARC and 60 m included. With **Avvisa quando la banda non è del contest aperto** (Warn when the band is not in the open contest) only a warning appears.

> ⚠ Warning: The program controls only the transmissions that go through it. Foot-switch PTT, VOX or a key connected to the radio, and amplifiers that follow the radio by themselves (CAT, BCD, Flex), escape that control: the program can only put the amp in STBY. A safe block needs hardware (for example the INHIBIT line of the KPA500 and the KPA1500).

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

**For each rotator**: name, colour (needle and lobe on the map), **bands served** (none ticked = all), lobe width, bidirectional antenna, reading correction, **offset** for when they turn together (180 = antenna mounted backwards), elevation (if the rotator has it). The **ramp** makes the rotator start and stop gently: 50% speed, then 75%, then 100%, and the reverse before arriving, with the seconds of each stretch as you choose. It works with the Yaesu GS-232B and with rotctld (YA-ROT server): the other controllers have no speed command.

**Panel.** A row below the radio strip: on the left the controlled rotator (**All** = those of the band in use), the degrees to type by hand (with elevation: `120/35`), **±°** (steps of 1, 2, 5 and 10 degrees in both directions: clicks in a row add up), **→ DX**, **LP** (long path), **⟲** and **⟳** (free rotation) and **STOP**; then a box for each rotator with the compass rose, the position, the target and, if there is more than one, its own **→ DX** and **STOP**. It is turned off in the **Options** tab. With **free rotation** the antenna turns that way until you press STOP, or up to the end stop or the edge of a forbidden sector; a rotator that reports its position is needed. From 50 MHz up, next to STOP, a warning appears when the typed station is outside the beam, or the direction suggested by the VHF module: **Turn** takes the antenna there. With **Strong wind** turned on in the options (off by default) the program reads the wind from Open-Meteo every quarter of an hour and, above the threshold, suggests putting the antenna in line with the wind; it does not move it by itself.

| Key | What it does |
|---|---|
| Alt+L / Alt+Shift+L | turns the rotators of the band toward the station in the callsign field / long path |
| Ctrl+Shift+B | **stops all rotators** |

**Forbidden sectors.** They are written in degrees, clockwise and separated by «;»: `300-20; 90-110`. The rotator does not go there and, if directly controlled, chooses a way that does not cross them; if there is none, it does not move and the program says so. With YA-ROT, PstRotator, the N1MM format and the remote server only the target is checked, because they decide the way.

**Safety.** If the rotator is commanded but the position does not change for 10 seconds, or it has been turning for more than 120 seconds, the program stops it and warns you (**Rotator stuck** and **Longest turn**, 0 = check off). This needs a rotator that reports its position.

If the rotator does not start at all, the command may have been lost: the program repeats it twice, with a warning, before stopping the rotator. The total time before the stop stays the same.

> ⚠ Important: The STOP and the program's checks do not replace the rotator's end stops.

**Automatic rotation** (**Options** tab): chosen separately for HF, for 50 and 70 MHz and from 144 MHz up, among **never**, **only if outside the beam** and **always**. On HF the default is **never**, and whoever had it on before finds it again from 50 MHz up. When the locator of the station in the callsign field is known (typed, from the call history or from the KST chat), after 1.2 seconds without typing the rotator turns toward it; it does not move for differences below 3°. In Moon contests it never turns by itself: there you have **Moon**, in the rotator panel. With one click the antenna tracks the Moon, in azimuth and, if the rotator has it, in elevation, moving every 2° (step and minimum elevation are in the options); if the Moon is low it waits for it to rise. STOP, or any other command to the rotator, switches tracking off. The button appears in contests with EME or MOON in the name, such as the ARRL EME.

**Travel and overlap.** Start and end of travel are 0 and 360° by default. Some rotators turn beyond a full circle, up to 450° (e.g. Yaesu G-450/G-800/G-1000 with the GS-232, many SPIDs): with **End of travel** above 360 the program takes the **shortest way** from the current position. If the antenna is at 400° (i.e. 40° in the overlap) and you ask for 30°, the rotator goes to 390° instead of turning back 370°; from 350° towards 10° it passes north and stops at 370°. Applies to GS-232, SPID, EasyComm and Hamlib (check that the model accepts more than 359°). **End stop at South** is for rotators that cross north. YA-ROT, PstRotator and the remote server handle the travel themselves.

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

In **Impostazioni › Rete…** (Settings › Network…), section **Cluster / RBN / skimmer**, choose a node from the list: 58 public nodes with CW/RTTY skimmer (file `data/clusters.csv`), first the RBN servers, then the Italian nodes, the European ones and the rest of the world. Next to the name is the skimmer type. Or choose one of your two **indirizzi tuoi** (your own addresses) (host:port). With **Connetti all'avvio** (Connect at startup) the program connects with your callsign; it is off by default.

| Activity | Recommended node |
|---|---|
| CW contests | a nearby node with CW skimmer |
| RTTY contests | `telnet.reversebeacon.net:7000`, or a cluster with RTTY enabled (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

In a contest the RBN stream is hundreds of spots per minute: better a nearby node with server-side filters. The filter commands are in `docs/CLUSTER.md`.

### The bandmap

The **Bandmap e cluster** (Bandmap and cluster) pane shows the spots on the current band from the last 30 minutes (at most 200) at their frequency, on a vertical ruler as in QARTest:

- **ruler on the left** with the frequencies; **click on the ruler**: the radio goes to that frequency (the tooltip under the mouse says where);
- **orange line**: the radio's frequency; the band map follows it;
- **wheel**: scrolls the band; **Ctrl + wheel** or the **+ / −** buttons in the title: zoom (the choice is kept);
- nearby labels do not overlap: they move down one line, with a dash pointing to the real frequency;
- in all automatic layouts the band map is the first column on the left;
- **Ctrl+A**: shows or hides the band map (in the large layout the column closes and the log widens);
- in **Impostazioni › Rete…** (Settings › Network…), section **Band map**: the **order** (frequencies increasing or decreasing from top to bottom) and the **free spaces**: if the box is ticked, the parts of the band at least 500 Hz (CW, RTTY, digital) or 3.5 kHz (SSB, AM, FM) away from any spot are coloured with the chosen colour (default transparent green, #3338B000); both values are changed there. They are worked out only from the spots received: a gap without spots is not necessarily free on the air;

- colours as in N1MM: in green the stations worth at least two different multipliers, in red those worth one, in light blue the new ones, in grey struck through the dupes; in dim grey (not struck through) the stations the rules do not let you work (ARRL DX from Italy: anyone who is not W/VE). They stay visible, count as occupied frequencies in the free gaps for CQ and Ctrl+Up/Down skips them; the status is recalculated against the log at every change, by band and by mode; Multipliers stand out: callsign on a solid green or red background.
- **the spot comment counts**: the program reads in it the exchange values the open contest needs and uses them to tell whether the spot is a multiplier. It recognises IOTA references («IOTA EU-123», «EU123», «EU-123 Isle of X»), locators («JN61FW»; with two locators in the form «IO91<ES>JN70» the second one counts, that of the spotted station), CQ zones («Z14», «zone 14», «CQZ 14») and ITU zones («ITU 28»), the codes of the contest's lists (provinces, US states, VE provinces, sections…) when there is only one in the comment or the keyword is there («PROV NA», «STATE IN», «DOK P03»). Common words that look like codes (IN, OR, ME, NA, TO…) count only after the keyword. What a spot said stays known for the station even when a later spot arrives without a comment (e.g. from the RBN); if the comment says nothing, the log, the call history, the country (IOTA) and the known locators apply;
- in IOTA contests the reference read is shown next to the callsign; if the multiplier is already worked in the spot's mode but missing in the other mode on the same band, **→SSB** (or **→CW**) appears, and when the spot arrives a short message at the bottom («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). This applies to all contests whose multipliers count by mode;
- spots on bands outside the contest are not taken in; spots in modes outside the contest are not shown (the mode is the one declared by the spot, otherwise it is deduced from the frequency);
- **click** on a spot: QSY, callsign into the field and switch to S&P, as in N1MM;
- **Ctrl+Up / Ctrl+Down**: previous or next spot on the band, skipping dupes and spots hidden by the filters;
- **while transmitting** (CW, RTTY or voice message, CW keyboard, PTT closed, or the radio saying it is in TX) clicks on spots and on the ruler, Ctrl+Up/Down, clicks on the labels and the panadapter spectrum and QSYs requested by the VHF module **do not move the radio**: only the warning «In trasmissione: QSY bloccato» (Transmitting: QSY blocked) appears. So a careless click does not change frequency (and amp or band decoder band) while RF is going out.

**Filters.** The **Filtri** (Filters) button in the band map title opens a menu; the choices are kept from one start to the next and also apply to the panadapter labels (and the VHF module panadapter) and to Ctrl+Up/Down:

- **Show worked stations on their frequency**: stations worked in S&P stay on the band map where you worked them, for the time chosen in **Keep worked stations for** (default 1 hour). If a cluster spot places them elsewhere, they move at once. QSOs made in Run are not marked: there the frequency is yours;
- **Mark voices seen on the panadapter (SSB?)**: see the panadapter;
- **Discard FT8 and FT4 spots**: on by default, removes the spots that the FT8 skimmers of some clusters send by the dozen on the same frequency. They are recognised by mode, comment or frequency. It does not apply if you are working in FT8 or FT4 or in a digital-only contest;
- **Nascondi i doppi** (Hide dupes);
- **Nascondi i già collegati (banda e modo)** (Hide already worked (band and mode)): also the stations the rules would allow to be worked again;
- **Solo moltiplicatori** (Multipliers only);
- **Punti minimi** (Minimum points): only spots that would be worth at least those points (stations that cannot be worked disappear);
- the **sources**: cluster spots, RBN and cluster skimmers, this PC's skimmer, ON4KST chat (panadapter only);
- **Mostra tutto** (Show all) removes the filters.
- **Alert me when I am spotted**: an alert when your callsign appears on the cluster while you are calling CQ, and in particular if the frequency or the callsign are wrong. It is on by default. If the rules of your category forbid the cluster, do not use it.

With a filter on, the button is bold and says how many spots it hides, e.g. «Filtri (12)». The grey stations that cannot be worked stay visible until a filter removes them. Hidden spots **still count** as occupied frequencies in the free CQ gaps: a hidden dupe does not make a free gap appear where someone is on the air.

Without a cluster the pane says «Cluster non collegato: Impostazioni › Rete.» (Cluster not connected: Settings › Network.).

**Sending a spot.** The `{SPOT}` macro (default CW F10) sends `DX frequenza nominativo` (DX frequency callsign) for the callsign in the field.

### Band openings (from spots)

**View › Band openings (from spots)…** shows, for each HF band and continent, how many different stations have been heard from your continent in the last 10 minutes and the trend of the last 3 hours. With at least 5 stations the band is highlighted: it is open. A click on the band takes the radio there. It needs the cluster connected, preferably with the RBN.

### Where am I being heard (RBN)

**View › Where am I being heard (RBN)…** shows which skimmers hear your CQ: for each band and continent how many there are in the last 15 minutes, the median strength and the trend over the last 3 hours. Below is the list of skimmers, strongest first. It helps you choose band and antenna, or see whether it is worth changing frequency. Skimmers hear only CW and RTTY, and you need a cluster node that sends RBN spots.

## 12. Multi-operator

Several copies of YA-CONTEST on a network share the log, with transmit interlock. It is set in **Impostazioni › Rete…** (Settings › Network…), section **Multi-operatore (più PC in rete)** (Multi-operator (several networked PCs)).

1. All stations open the same contest.
2. On one station: **Collega più postazioni** (Link several stations) on, **Questa postazione** (This station) = principale (main).
3. On the others: secondaria (secondary), with the **Indirizzo della principale** (Main station address) (e.g. 192.168.1.10).
4. **Nome della postazione** (Station name) different on each (e.g. RUN1, MULT; empty = PC name).
5. Same **Porta TCP** (TCP port) (default 12070) and same **Parola segreta** (Secret word) on all.
6. **Trasmettitore** (Transmitter): 1 (run) or 2 (mult / TX2).

The QSOs of each station arrive in the others' logs; edits and deletions too. An already filled log starts with the first synchronisation. The connection status and received chat messages appear in the bottom bar. Next to the log there is the `.multiop.json` file with the sharing status. In contests with a serial number, the number is **reserved from the main station** when you send the exchange (in phone, when you move from the callsign to the exchange): that is the one that goes into the log, and two operators never send the same one. If the QSO is not completed, the number stays as a gap in the series. If the main station does not answer, a warning says that the counter of that PC is used.

### Transmission rules

With **Regole di trasmissione** (Transmission rules) set to «Automatica (dal contest e dalla categoria)» (Automatic (from contest and category)) the rules come from the open contest's rules and from the category (chapter 4):

| Category | Contest | Rules |
|---|---|---|
| single-op | all | Multi-Single (10 minutes): one signal at a time |
| MULTI-OP, LIMITED or UNLIMITED | all | no limits (multi-multi): one signal per band |
| MULTI-OP, TWO | CQ WW, CQ WPX | the contest's Multi-Two: two signals on different bands, 8 band changes per clock hour per transmitter |
| MULTI-OP, TWO | others | generic Multi-Two (8 changes/hour per TX) |
| MULTI-OP, ONE | CQ WW, CQ WPX, ARRL DX | Multi-Single with a mult station on another band only for new multipliers, 10-minute rule |
| MULTI-OP, ONE | IARU HF, WAE, All Asian | one signal at a time, 10 minutes per band, no mult station |
| MULTI-OP, ONE | WW Digi | one signal at a time, at most 8 band changes per hour |
| MULTI-OP, ONE | others | Multi-Single (10 minutes) |

The window says which rule applies to the open contest. The other entries in the list force a specific rule set.

Before every transmission (macro, voice, TUNE, CW keyboard) the station asks for permission; if the rules do not allow it, the transmission does not start and the bottom bar says why. The TX2 station transmits only if the current callsign is a new multiplier, where the rule requires it.

> ⚠ Warning: The ARRL DX, WAE, All Asian and WW Digi rules are marked in the code as to be verified against the current rules.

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

The **nominativo di stazione** (station callsign) of a route replaces yours on that route: it is for an Award on HamAward, which wants the callsign of the special station. By default there are two routes: HamConnect/N1MM and the station log on 2237 (off).

> ⚠ Warning: Do not send a route to the same port on which YA-CONTEST receives from WSJT-X: two programs on the same machine cannot listen on the same port (except with multicast). YA-CONTEST's own QSOs that come back are ignored anyway.

**WSJT-X / JTDX / MSHV / NBMODES** (off by default, port 2237): the decodes appear in the Testo ricevuto (Received text), the QSOs logged by WSJT-X go into the log automatically («Registrato da …» (Logged by …)), with the decoded locator if the exchange does not contain it; the same QSO arriving twice is discarded. The mode follows WSJT-X. If the port is already used by another program (JTAlert, GridTracker, another logger) use the **Indirizzo multicast** (Multicast address) 224.0.0.1, the same in WSJT-X (Settings › Reporting › UDP Server): that way everyone receives.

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

> ℹ Note: Compared with previous versions the upload has moved to the format documented by contestonlinescore.com: raw XML with callsign and password. Before, a form field was sent without authentication. If you had turned on **Invia il punteggio** (Send score), the choice remains and applies to all contests. At the first startup a warning reminds you to enter the COSB callsign and password. If you had not turned it on, it stays off.

> ⚠ Warning: Some rules limit what a NON-ASSISTED station may look at during the contest. ContestScope, for example, hides band details according to the declared category. Check the contest rules.

### Backup

**Cartella di copia (anche cloud)** (Backup folder (cloud too)): for example the OneDrive or Dropbox folder. The log is copied every 10 QSOs and every 10 minutes.

### Club Log

With **Invia i QSO a Club Log** (Send QSOs to Club Log) every newly logged QSO goes to clublog.org in the **DXpedition** contest; with **Anche nei contest** (In contests too) in all contests. Without network the QSOs stay queued and are sent when it comes back. Needed: **E-mail**, **Password** (preferably the Club Log «Application Password»), **Nominativo del log** (Log callsign) (empty = the station's one) and the **Chiave API** (API key), which Club Log provides on request to its helpdesk.

**File › Invia tutto il log a Club Log** (File › Send whole log to Club Log) sends the whole log in one file: for the first upload or after a long network outage.

### QRZ.com

**Cerca i nominativi su QRZ** (Look up callsigns on QRZ): after a short pause in typing, name, city, locator, QSL manager and LoTW appear below the field. Full data with the QRZ XML subscription; without it, only part. **Invia i QSO al logbook QRZ** (Send QSOs to the QRZ logbook) (DXpedition, or in contests too) with the **Chiave API del logbook** (Logbook API key), which is copied from the logbook settings on qrz.com.

> ℹ Note: In contests that forbid callsign databases (WRTC) the check partial uses only the callsigns already worked; N+1 and QRZ are off.

**LoTW and QRZ after the contest.** **File › Invia i QSO a LoTW e QRZ…** (File › Send QSOs to LoTW and QRZ…) sends to the two platforms the QSOs of the open log that you have not sent yet. It works for every contest and for the station log. Tick where to send and press **Invia** (Send); the outcome appears below each item, and the log keeps track of what has already gone out.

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
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = day of the first QSO), Cabrillo 3 with the contest's header and category, the claimed score and the QTCs |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | one file per band (REG1TEST), never different bands in the same file: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, in the folder you choose; the mode of each QSO in SSB/CW is derived from the two reports (2 digits = phone, 3 digits = CW): 1 SSB, 2 CW, 3 sent SSB and received CW, 4 sent CW and received SSB. For a mixed QSO just correct the received report |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (QSL labels (CSV for printing)…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Score summary…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSOs, points and multipliers per band, dupes, QTC, ODX, score |

Cabrillo specifics, according to the rules:

- LOCATION: state or section for USA and Canada, «DX» for the others; for ARI Sezioni and 40/80 the ASC code (or NM);
- RST in the exchange only if the contest requires it;
- received serial number with 3 digits («7» → «007»);
- IOTA references in hyphenated form (EU-031) in contests with an IOTA field;
- transmitter column for WRTC and multi-two;
- CQ WW RTTY: «DX» for stations outside USA and Canada; IOTA: CATEGORY-DXPEDITION.

**Importing.** **File › Importa › Log Cabrillo o ADIF…** (File › Import › Cabrillo or ADIF log…) adds the QSOs to the open contest, skipping those already present (same callsign, band, mode and time). In WAE contests, the Cabrillo import (including N1MM's Cabrillo) also brings in the **QTCs**, received and sent, without repeating those already there. **File › Importa › Definizione di contest N1MM (.udc)…** (File › Import › N1MM contest definition (.udc)…) adds a contest (saved in `contest` in the profile): check points and multipliers, the UDC does not describe them all.

The log is submitted to the organiser through their website or by e-mail, with the exported Cabrillo (or EDI) file.

### Preparing the EDI logs for submission

**File › Prepara i log EDI per l'invio…** (File › Prepare EDI logs for submission…) immediately writes one EDI file for each band worked in `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (with **Cambia cartella…** (Change folder…) you choose another one), plus the report `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, and checks them as the log-checking robots do (IARU/ARI robot, VHFcc, UBN reports). At the top, the summary per band: QSOs, dupes, points, score, ODX, section and category. Below, the findings, band by band and errors first: missing, invalid or 4-character locators; locator different from the one in the databases (call history, MasterVHF, CALL3, vhf.csv: both are shown) or from the one given by the same station on another band; locator equal to yours; frequency outside the band of the file; unmarked dupes; QSOs outside the dates or longer than the contest duration; RST and serial numbers missing, non-numeric, repeated or with gaps; mode code that does not match the RSTs; invalid callsigns; incomplete header (PCall, PWWLo, PSect, PBand, RName, e-mail in RHBBS, operators for multi-operator, TName); points, totals and ODX recalculated; unusual distances on the microwaves. In Europe the locator is not changed during the contest: a QSO sent with another locator, or files of different bands with different PWWLo, are errors. A click on a finding selects the QSO in the log (double-click on the log to correct it); then **Ricontrolla e riscrivi** (Check again and rewrite). If the rules section has not been chosen, the window says so and **Dati e categoria…** (Data and category…) lets you choose it. **Apri cartella** (Open folder) shows the files ready to upload to the contest website.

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

**Trasmissione** (Transmission)

| Box | Default | What it does |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (PTT → CW delay (ms)) | 50 | 0–1000 |
| Ritardo PTT → RTTY (ms) (PTT → RTTY delay (ms)) | 150 | 0–2000 |
| Coda del PTT (ms) (PTT tail (ms)) | 30 | 0–2000 |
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

**Audio**: **Ingresso (dalla radio)** (Input (from the radio)) and **Uscita (verso la radio)** (Output (to the radio)), by default the default sound cards. Then the **riduzione del rumore in SSB** (SSB noise reduction) (RNNoise, off by default), the **Uscita per l'ascolto** (Listening output) (the headphones or speakers **of the PC**: the cleaned audio is heard only there, not from the radio), the **Miscela** (Mix) (70 %) and the **Riserva audio** (Audio reserve) (30 ms): chapter 9.

**Schermo** (Display): **Disegno software** (Software rendering) for black window, flickering or freezes with old video drivers; takes effect from the next start.

**Amplificatore** (Amplifier): Modello (Model), Porta COM dell'ampli (Amp COM port), Velocità (Speed) (0 = model standard), Indirizzo IP (IP address) (networked amp; empty = COM port), Porta di rete (Network port) (0 = standard), Banda automatica (Automatic band) (on by default).

**SO2R (dispositivo OTRSP)** (SO2R (OTRSP device)): Dispositivo (Device, default none), Porta COM del dispositivo (Device COM port), Velocità (Speed) (9600), Cuffie (Headphones, default only the radio with focus), Banda al dispositivo (Band to device) (off) and the **Prova manuale…** (Manual test…) button. Details in chapter 10, «SO2R: OTRSP device».

**Antenna rotators**: separate window (**Settings › Antenna rotators…**), with the Options tab and four Rotator tabs (chapter 10).

### Rete (Network)

| Section | Boxes |
|---|---|
| Cluster / RBN / skimmer | Cluster (list or your own address), Indirizzo tuo n. 1 e n. 2 (Your own address no. 1 and no. 2), Connetti all'avvio (Connect at startup) |
| Altri programmi (Other programs) | Messaggi UDP come N1MM (UDP messages as in N1MM), Destinazione (Destination) and RadioInfo subito oltre (Hz) (RadioInfo immediately above (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Porta UDP (UDP port), Indirizzo multicast (Multicast address) |
| Punteggio online (Online score) | Questo contest (This contest), Tutti i contest (All contests), Ogni (minuti) (Every (minutes)), contestonlinescore.com with Nominativo and Password COSB (COSB callsign and password), contestscope.com, contest.run with Utente (User) and Password, Altri server (Other servers) with Utente and Password, Ultimo invio (Last upload) and Invia ora (Send now) |
| Backup | Cartella di copia (Backup folder) |
| Club Log | Invia i QSO (Send QSOs), Anche nei contest (In contests too), E-mail, Password, Nominativo del log (Log callsign), Chiave API (API key) |
| QRZ.com | Cerca i nominativi (Look up callsigns), Utente (User), Password, Invia i QSO al logbook (Send QSOs to the logbook), Anche nei contest (In contests too), Chiave API del logbook (Logbook API key) |
| QLog | Invia i QSO a QLog (Send QSOs to QLog), Metodo (Method: Database or UDP), File qlog.db and Sfoglia (Browse), Copia di sicurezza (Backup copy), Schemi più recenti (Newer schemas), Indirizzo UDP di QLog (QLog UDP address), Prova (Test) |
| Multi-operatore (Multi-operator) | Collega più postazioni (Link several stations), Questa postazione (This station), Nome (Name), Indirizzo della principale (Main station address), Porta TCP (TCP port), Parola segreta (Secret word), Regole di trasmissione (Transmission rules), Trasmettitore (Transmitter) |

The meaning is in chapters 11, 12 and 13.

### Macro e messaggi vocali (Macros and voice messages)

Sections **Macro CW** (CW macros) and **Macro RTTY** (RTTY macros) (12 rows each; in the RTTY section also **A capo automatico** (Automatic new line)) and **Fonia (SSB)** (Phone (SSB)): chapters 6 and 9. The window also opens with a right-click on an F button.

### The menus at a glance

| Menu | Items |
|---|---|
| File | New contest, Open log, Open logs folder; **Esporta** (Export: Cabrillo, ADIF, EDI, CSV, QSL labels, score summary); **Importa** (Import: Cabrillo or ADIF log, N1MM definition, N1MM macros); Send whole log to Club Log; Send whole log to QLog; Prepare EDI logs for submission; Rules check; Exit (Alt+E); Statistics and log checking |
| Modifica (Edit) | Undo last change to the log (Ctrl+Shift+Z); Edit selected QSO or the last one (Ctrl+Shift+S); Delete selected QSO (Del); Do not count / count again the selected QSO (X-QSO); Note for the current QSO (Alt+N) |
| Visualizza (View) | Multipliers by band and mode (Ctrl+M); Operating hours and breaks (Ctrl+O); Rate trend (Ctrl+R); Score (Alt+S); Band map show/hide (Ctrl+A); Panadapter (SDRplay / IC-7610); Radio filter narrow / wide (Ctrl+Shift+F); Map in VHF contests yes/no; Log rows (all, last 5, 10, 15, 20); Pane layout; Fonts and size; **Tema** (Theme: the six NBMODES themes plus Arancione, Verde and Rosso); Band openings (from spots); Where am I being heard (RBN) |
| Impostazioni (Settings) | Station; Data and category of this contest; Radio, keyer and audio; Network; Macros and voice messages (with the button for the `voce` folder); **Banche dati** (Databases: download cty.dat and MASTER.SCP, open the `dati` folder, IOTA list: download page and folder, reload the databases) |
| Aiuto (Help) | User manual (Shift+F1; text search Ctrl+F, next match F3), PDF manual, Shortcut keys (Alt+H); Changed rules, Check the rules now; Program updates (Check now, Install now, automatic check, install on closing, test versions); diagnostic file; About and credits; Detailed log |

## 16. Keyboard shortcuts

| Key | What it does |
|---|---|
| Enter | ESM or CT-style logging (chapter 5); after a click on the log returns to the callsign field |
| Ctrl+Enter | logs even if a field fails the check |
| Space, Tab | next field (skips the already filled RST) |
| Shift+Tab | previous field |
| Ins | his callsign + exchange (in phone F5 + F2) |
| + | CT style: F3 (TU) and logs |
| F1–F12 | CW/RTTY macros or voice messages |
| Esc | stops the transmission (also TUNE and the voice message queue), wherever the focus is |
| Ctrl+F1 / Ctrl+F2 | next / previous mode among those of the contest (as in QARTest) |
| Alt+F1 / Alt+F2 | next / previous band among those of the contest |
| Alt+F9 / Alt+F10 | CW speed −2 / +2 WPM |
| Ctrl+T | tune (CW only) |
| Ctrl+Home / Ctrl+End | first / last QSO of the log |
| Alt+E | exits the program |
| Ctrl+A | shows or hides the band map / cluster |
| Ctrl+O | operating hours and breaks (chapter 5) |
| Ctrl+B / Ctrl+Shift+B | turns the rotators of the band toward the station / stops all rotators |
| Ctrl+Shift+F | radio filter narrow / wide in CW, RTTY and SSB (chapter 10) |
| Ctrl+Shift+N | SSB noise reduction (RNNoise) on / off; heard only from the headphones connected to the PC (chapter 9) |
| Alt+F3 | spot to the cluster for the callsign in the field (or for the last QSO) |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: your own callsign on the current frequency (check that the rules allow it) |
| Alt+T | command to the cluster |
| Alt+N | note for the current QSO (stays in the log) |
| Ctrl+Shift+S | edits the selected QSO or the last one (sent serial) |
| Alt+R / Alt+S / Alt+Z / Alt+M | brings the Punti (Points) pane into view (rate, summary, zones, multipliers) |
| Ctrl+R | «Andamento del rate» (Rate trend) window (QSOs per hour, best 60/10 minutes, projection, goal) |
| Ctrl+M | multipliers by band and mode window |
| Alt+W | clears the entry line |
| Alt+U | RUN / S&P |
| Ctrl+Shift+Z | undoes the last log change |
| Ctrl+Z | QTC session (WAE contests): receive, then transmit, then closed |
| Alt+Q | WAE QTC window: receive, or sending the series from outside Europe |
| Shift+Alt+Q | asks «QTC?» in CW or RTTY |
| Ctrl+K, Alt+K | in CW the CW keyboard; in RTTY the free text box |
| Ctrl+Up / Ctrl+Down | previous / next spot that is not a dupe and not hidden by the filters (switches to S&P; not while transmitting) |
| PgUp / PgDn | CW speed ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotator toward the station |
| Alt+Shift+L | rotator, long path |
| Del (on the log) | deletes the selected QSO |
| Alt+H | keyboard shortcuts window (also **Aiuto › Tasti rapidi** (Help › Keyboard shortcuts)) |

**Comandi nel campo nominativo** (Commands in the callsign field) (as in QARTest: type them and confirm with Enter):

| Command | Effect |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | changes mode |
| BM | shows or hides the band map (= Ctrl+A) |
| RPT / NORPT | automatic CQ on / off: with RPT on, in RUN, F1 (or Enter with the field empty) starts the CQ, which repeats by itself after a 3 s pause from the end of the message; it stops as soon as you type a callsign, with Esc, with another macro, by switching to S&P or with NORPT |
| RPTn | like RPT with a pause of n seconds (e.g. RPT5), which is kept as a setting |
| CWABBREV or CWA | abbreviated numbers in the CW serial, each command goes to the next step: none → 0 = T → 0 = T and 9 = N |
| NOCWABBREV or NOCWA | CW serial with digits (599 stays 5NN) |
| LEADINGZERO or LZ / NOLEADINGZERO or NOLZ | CW serial with or without leading zeros (001 / 1) |
| IMPORTCAB | imports a Cabrillo or ADIF log |
| RUN / MULT | multi-operator: this PC is RUN (TX1) or MULT (TX2) |
| OPON | changes the current operator (goes into the QSOs) |
| CLEARLOG | deletes all QSOs in the log, after you type CANCELLA to confirm |
| SAVELOGX | copy of the log in the root of drive X (Windows only), e.g. SAVELOGE |
| a number | QSY: frequency in kHz (or just the kHz within the current band) |

| Mouse | Where | What it does |
|---|---|---|
| click / right-click | mode button | next mode (on HF also RTTY) / all modes |
| right-click | F button | opens that key's macro |
| click | band in the strip | QSY to that band |
| click / Ctrl+click | amp status | OPER/STBY / alarm reset |
| double-click | log row | edits the QSO |
| click | callsign in Check partial | into the callsign field |
| click | spot | QSY, callsign, S&P |
| click / Shift+click / right-click | Testo ricevuto (Received text) | callsign / exchange / letters ↔ digits |
| right-click | Received text in CW, or away from the words in RTTY | «Clear the text» menu |
| right-click | band map | removes the spot under the mouse, those of the band or all of them |
| click on − and +, wheel | CW speed next to TUNE | ±1 WPM |
| click, wheel | waterfalls | chapters 7 and 8 |

## 17. Contest rules: monthly check and included contests

### Included contests

The definitions are 303 JSON files in `data/contests/`; the full list, with Cabrillo code, modes and rules status, is in `docs/CONTEST.md`. Each definition comes from the official rules; those marked «da verificare» (to be verified) (about fifty) must be checked against the rules before the contest. The lists of allowed values (provinces, states, sections, counties…) are in `data/lists/`; N1MM `.sec` files and QARTest `.mlt` files can be added to the same folder.

### Monthly check

Once a month, two minutes after startup and without getting in the way, the program downloads the official rules pages (301 contests have the address) and compares them with the previous time. The first check only records the starting situation.

- **Aiuto › Controlla adesso i regolamenti** (Help › Check rules now): check immediately (a few minutes).
- **Aiuto › Regolamenti cambiati…** (Help › Changed rules…): date of the last check and the contests whose page has changed; click on a row to open the official page. Re-check the rules and, if needed, points and multipliers.

If there are changed rules, a message in the bottom bar says so.

## 18. Troubleshooting and diagnostic files

### Errors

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
| «Hamlib non trovata» (Hamlib not found) | Windows: Hamlib is in the package; Linux: install `libhamlib4`; macOS: Hamlib from Homebrew; or enter the **Cartella di Hamlib** (Hamlib folder) |
| «La porta del CAT è aperta da Hamlib» (The CAT port is opened by Hamlib) | turn on **Porta condivisa (ponte interno)** (Shared port (internal bridge)) to use DTR/RTS on the same port |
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

The VHF module is a second program, **YA-CONTEST-VHF**, meant for a second screen during VHF/UHF contests. It is installed together with YA-CONTEST (in the Start menu: «YA-CONTEST VHF») but starts only if YA-CONTEST is already running: otherwise it shows a warning and closes. This keeps the main program light.

> ℹ Note: The link between the two programs is local (127.0.0.1, port 12071). It is turned on in **Impostazioni › Rete e cluster… › Collegamento modulo VHF** (Settings › Network and cluster… › VHF module link) (on by default).

### What it takes from YA-CONTEST

- your callsign and your locator, the contest and its bands;
- the log: who you have already worked and on which bands;
- the radio's band;
- the callsign you are typing in the field: if it is in the chat, it becomes the selected station.

From the module you can send the selected callsign to YA-CONTEST (**Metti nel campo** (Put in the field), or double click on the user) and turn the rotator towards it (**Gira il rotore** (Turn the rotator)); from skeds also the frequency and the mode (see **Sked** below).

### ON4KST chat

You need an account on on4kst.org (callsign and password). Enter them in the module's **Impostazioni…** (Settings…); the password travels in clear text, so use one only for the chat. The room is chosen automatically from the band (50/70 MHz, 144/432 MHz, microwaves…) or by hand.

- On the left the messages: in orange those for you, in yellow those of the selected station, in grey yours.
- On the right the users with locator, IARU distance in km, azimuth, next aircraft scatter window (✈) and bands already worked. In **green** those still to work on the current band, in **grey** those already worked; in italics those who are away. **Nascondi già collegati** (Hide already worked) removes them from the list. Many users write their bands in the name («Ronny 2m-9cm», «23/13/6/3», «SWL»): the module shows them after a «+», and shows in **light blue** those who declare only other bands. Above the list you choose the order (callsign, azimuth, distance), the maximum distance in km, **Nascondi assenti** (Hide away users) and **Solo questa banda** (This band only); users who declare no bands always stay in the list.
- **Enter** sends the message; with **Diretto alla stazione scelta** (Direct to the selected station) it becomes a «/cq CALLSIGN …» for that station only.

> ⚠ Warning: The module never writes in the chat by itself: every message is sent by you.

### Sked

Under the users there is the **Sked** pane. The module reads the messages between you and another station (direct, or public with your callsign) and recognises sked proposals with frequency and time, for example «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». It understands sked words (proposals, confirmations, «thanks for the QSO», cancellations, «in 5 minutes», «now») in English, Italian, German (also Swiss, Austrian and Luxembourgish), French (also Belgian), Dutch/Flemish, Danish, Swedish, Norwegian, Icelandic, Finnish, Estonian, Latvian, Lithuanian, Polish, Czech, Slovak, Slovenian, Croatian, Serbian, Bosnian, Montenegrin, Macedonian, Bulgarian, Russian, Ukrainian, Belarusian, Romanian, Hungarian, Albanian, Greek, Turkish, Spanish, Catalan, Galician, Basque, Portuguese, Maltese, Irish, Welsh, Georgian and Armenian (also written in Latin letters and without accents). For each sked: UTC time, callsign, locator (from the message or from the user list), frequency, band, mode and status.

| Status | When |
|---|---|
| proposto (proposed) | one of the two stations has proposed frequency and time |
| confermato (confirmed) | an «ok», «cfm», «rr», «va bene»… has arrived (also in the same message as the proposal) |
| fatto (done) | the QSO with that station on that band is in the YA-CONTEST log, or «tnx qso» has arrived in the chat |
| scaduto (expired) | 15 minutes have passed since the agreed time without a QSO |

- One minute before the time the row turns **orange**, at the time **purple** (for two minutes); a warning appears above the list and in the YA-CONTEST message line. With **Suono** (Sound) you also hear the system warning sound.
- **Vai** (Go) (or double click on the row, or Enter): YA-CONTEST goes to the sked frequency (the true one: the program takes care of the transverter), sets the mode, puts callsign and locator in the field and, with **Gira il rotore** (Turn the rotator) active and a rotator configured, turns the antenna towards the station. **Shift+click** on Vai (or the menu item with the right button) turns via the long path.
- **Nuovo…** (New…), **Modifica…** (Edit…) and **Elimina** (Delete) (or the Del key) are for skeds made by voice, by phone or in another chat. With the right button you can also change the status.
- Skeds are saved per session, in the `sked` folder of the profile: reopening the same log you find the list again.

> ℹ Note: Recognition is cautious: a message without a frequency inside the contest bands, or without a time or a sked word (sked, QRV, pse, try, ok…), creates nothing. If a sked is missing, add it with **Nuovo…** (New…).

### Aircraft scatter

Once a station is selected, the module looks for the aircraft that in the next 15 minutes pass above the radio horizon of both of you, near the path (25 km corridor). For each one it shows the start, the duration, the flight, the flight level, the distance from the path and the elevation seen from you and from the DX. In purple the windows open now, in red those opening within 3 minutes. **Testo AS in chat** (AS text in chat) prepares a message with the next window, to be read over and sent.

**Zona forte** tells for how many seconds the aircraft passes very close to the line between the two stations, where the reflection is much stronger: halfway along a 650 km path it is about 5 km each side at 144 MHz and 1.7 km at 432 MHz. **Riflessi laterali (beta)**, to be turned on in the settings, helps when a mountain blocks the direct line: it lists the aircraft off the line seen by both stations. Both of you must point at the aircraft, not at the other station; a click on the row turns your antenna. The loss has two estimates, an optimistic and a cautious one, because measurements are still missing. Mountains are considered only with the Copernicus terrain; with AirScout active the list does not appear.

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

Without AirScout the module can also check the line of sight over the terrain, yours and the DX's towards the aircraft, with the Copernicus digital model (GLO-90, about 90 m; GLO-30 on request). The tiles are downloaded only if you turn on **Scarica il terreno Copernicus** (Download the Copernicus terrain) and only along the path; they stay in the `dem` folder of the profile. In **Impostazioni…** (Settings…) you also choose the height of your antenna and the k factor (4/3 by default).

> ℹ Note: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### VHF tools: Tropo, In the beam, Multiband, MS / EME

At the bottom, next to the **Aircraft scatter** tab, there are five contest-aid tabs. Their settings are at the end of the module's **Impostazioni…** (Settings…), in the «Strumenti VHF» (VHF tools) part. The first, **Pointing**, tells where it is worth turning the antenna: it adds up the kilometres of the stations still to be worked in each direction (ON4KST chat, cluster, skeds of the next 10 minutes and, with little weight, the locator databases) and moves recently listened directions down. **Turn**, or a click on the rose, takes the antenna there. The **Listening tour** goes from one direction to the next with the times you type (azimuth/seconds, e.g. `325/60, 0/60`), with those taken **From best directions** or **From the most crowded subsquares**: it waits while you transmit or there is a callsign in the field, and pauses if you turn the antenna some other way. Next to each stop are the city and the 6-character subsquares with the most stations in that direction (e.g. «Roma JN61FU 23, JN61GV 23»), counted in the IARU robot database (iaru.oevsv.at) within 750 km of you; the distance is changed in **Subsquares within km**. **All subsquares** opens the complete list, square by square and for all countries: a click turns the antenna there. Below are the steps of **±1, ±2, ±5 and ±10** degrees, **free rotation** in both directions and **STOP**. With **Take the tropo forecast into account**, stations beyond 200 km weigh more where the tropo is open. It applies from 144 MHz up; on 50 and 70 MHz with its box; on HF it is off. Without a rotator it remains a reminder to turn by hand.

**Tropo** — forecast of tropospheric propagation for the next 72 hours, computed with the engine of **LIVETROPOVHF** by IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): the tropo index maps of William Hepburn (dxinfocentre.com) and of F5LEN (tropo.f5len.org) are read colour by colour and sampled along the great circle from your locator towards the main countries (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, North Africa…). In the box next to **Refresh** you choose the source: the two maps or just one, or **own (GFS)**, LIVETROPOVHF's «Own» forecast computed by the module from the profiles of the GFS model (NOAA). It covers about 1000 km around your 4-character square, every 3 hours for 3 days, with the same index from 0 to 10, for 144 MHz. It downloads about 1.5 MB in a minute and a half, only if you choose it, at every new run of the model (four a day); if NOAA does not respond it tries Open-Meteo. Thin ducts close to the ground may escape it.

- The table has one row per direction (azimuth and distance) and one column every 6 hours; the number is the average index over the path, with the colours of Hepburn's legend. «Fino a» (Up to) is the distance up to which the average stays at 3 or above.
- The rose on the left shows the same directions at the time chosen in **Ora** (Time): the coloured ray reaches as far as the duct stays open.
- At the top the best opening forecast, with the azimuth to turn the antenna to and the bands to try (index 2–4: 144; 4–6: also 432; 6–8: also 1296; from 8: duct, microwaves too), limited to the bands of the contest.
- Click on a row (or on the ray): details and **Gira il rotore** (Turn the rotator) towards that direction.
- The maps are downloaded as LIVETROPOVHF does (same pages, same files, every 6 hours) and kept in the `tropo` folder of the profile: reopening the module within 6 hours they are not downloaded again. If you give the folder of an installed **LIVETROPOVHF** and there are recent maps there (`Dati` folder), the module uses those without downloading anything; **Apri LIVETROPOVHF** (Open LIVETROPOVHF) starts the program for the full map and the real-time spots.

> ℹ Note: The index is a model forecast: always confirm with beacons and with cluster spots.

**Nel fascio** (In the beam) — who is inside the antenna lobe right now. The azimuth comes from the YA-CONTEST rotator (with **Segui il rotore** (Follow the rotator)); without a rotator you choose it by hand. The beamwidth per band is set in **Impostazioni…** (Settings…) (default 30° on 144, 20° on 432, 12° on 1296).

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

**IC-7610 above 50 MHz.** The IC-7610 receives up to 60 MHz (HF and 6 m). From 4 m up (70, 144, 432 MHz…) the radio's transverter is needed (**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio** (Settings › Radio, keyer and audio… › Transverter › On the radio)): the scale then shows the true frequency (IF + oscillator) and clicks go back to the IF. If the transverter is missing, or its oscillator does not bring the band within the radio's coverage, instead of the scale the warning «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 above 50 MHz: the transverter is needed … for the band …) appears with the **Apri le impostazioni…** (Open the settings…) button (it opens the Transverter tab in YA-CONTEST); the skimmer stops until the scale is true. The same rule applies in the YA-CONTEST panadapter.
