# YA-CONTEST - Benutzerhandbuch

## 1. Was ist YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") ist ein Logprogramm für Amateurfunk-Contests auf KW und UKW, geschrieben von IC8TEM. Es läuft unter Windows (von Windows 7 SP1 bis Windows 11), Linux und macOS, in C# mit .NET 8 und Avalonia. Es ist freie Software: GNU General Public License v3.0 oder später.

Das Programm hat **ein einziges Fenster**, das sich dem Bildschirm anpasst: vom Laptop mit 1024×768 bis zum Monitor mit 1920×1080 und mehr. Im Fenster befinden sich das Log, das Rufzeichenfeld mit dem Austausch, die Makros F1–F12, der Check Partial, die Punktzahl, der Cluster, die Karte, der in RTTY und CW empfangene Text mit seinem Wasserfall und der QTC-Bereich im WAE.

Was es kann, in Kürze:

| Teil | Was es gibt |
|---|---|
| Contests | 303 Contest-Definitionen in `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE mit QTC, RTTY-Contests, UKW IARU und ARI, QSO-Partys…); auch UDC-Definitionen von N1MM lassen sich importieren |
| Punktzahl | in Echtzeit: Doppel (Dupes), Multiplikatoren, Status des Rufzeichens auf jedem Band, Entfernungen und Azimute, Rate, ODX |
| Eingabe | Enter-ESM wie bei N1MM oder im Stil CT/QARTest, Check Partial (Master.dta, MASTER.SCP), N+1, Call History, Locator, Prüfung des Austauschs vor dem Loggen |
| Funkgerät | CAT mit Hamlib (COM/USB-Port mit interner Brücke oder rigctld), Netzwerk-Funkgeräte Icom und Kenwood TS-890/TS-990 mit LAN-Audio, PTT, TUNE |
| CW | WinKeyer, DTR/RTS-Leitungen, Audioton oder CW über CAT; CW-Decoder mit horizontalem Wasserfall und DeepCW; CW-Tastatur |
| RTTY | Empfang mit der IonoTTY-Engine (Decoder A, B und C = DeepRTTY), vertikaler Wasserfall wie bei MMTTY, AFC, ATC, Stummschalten eines Tons, Repeat Match; Senden in AFSK oder FSK |
| SSB | WAV-Sprachnachrichten, bearbeitet wie bei WavPTT (Lautstärke, Filter, Kompressor), Buchstabe für Buchstabe zusammengesetzte Sprache, TCI |
| Peripherie | Endstufen (Italab, ACOM, SPE, Elecraft, PowerGenius XL), Rotoren (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Netzwerk | Telnet-Cluster mit Skimmer, UDP wie bei N1MM, WSJT-X/JTDX/MSHV, Online-Score, Club Log, QRZ.com, Multi-Operator mit Interlock |
| Exporte | Cabrillo 3, ADIF, EDI (eine Datei pro Band), CSV, QSL-Etiketten, Zusammenfassung; Import von Cabrillo und ADIF |
| Sicherheit des Logs | jedes QSO wird sofort auf die Festplatte geschrieben, Rückgängig, Sicherungskopie in einen Ordner |

**Wichtigste Danksagungen.** RTTY-Engine: IonoTTY von OK2ZAW (GPL-3). Decoder C: DeepRTTY von e04. CW-Decoder: CWKey von IZ0JNY (GPL-3), Mitentwicklung IC8TEM; DeepCW von e04 (MIT) mit ONNX Runtime. CAT und Rotoren: Hamlib (LGPL). Rotorprotokolle und CALL3 aus YA-ROT von IC8TEM. Icom im Netzwerk: Portierung von wfview. Länder: cty.dat von AD1C. Grenzen der CQ- und ITU-Zonen: HB9HIL (MIT). Oberfläche: Avalonia; Schriften Inter und Roboto Mono. Inspiration: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). Die vollständige Liste steht in Kapitel 19.

> ⚠ Achtung: Contest-Regeln, die in der Contest-Liste mit «da verificare» (zu prüfen) markiert sind, müssen vor dem Contest mit der offiziellen Ausschreibung abgeglichen werden.

## 2. Installation und erster Start

### Pakete

.NET muss nicht installiert werden: Jedes Paket enthält bereits alles.

| Paket | System | Hinweise |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 Bit | Hamlib enthalten, mit DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 Bit | Installationsprogramm desselben Pakets |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 Bit | Hamlib enthalten, mit DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib enthalten, mit DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 und neuer, 32 Bit | .NET 6, Hamlib enthalten, **ohne DeepCW** |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 und neuer | Installationsprogramm desselben Pakets |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 und neuer, 64 Bit | .NET 6, Hamlib enthalten, **ohne DeepCW** |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 Bit | Hamlib aus dem Paket `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib aus dem Paket `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib aus dem Paket `libhamlib4`, **ohne DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **ohne DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib aus Homebrew; App nicht signiert |

Die Pakete finden Sie auf der Seite *Releases* des Projekts auf GitHub.

**Windows.** Mit dem Zip: Ordner entpacken und `YA-CONTEST.exe` starten. Mit dem Installationsprogramm: den Seiten folgen (Italienisch, Englisch oder Spanisch); Sie können das Desktop-Symbol wählen. Das Installationsprogramm fragt nach Administratorrechten oder bietet die Installation nur für Sie an.

**Linux.** Entpacken und `./YA-CONTEST` starten. Für das Funkgerät wird das Paket `libhamlib4` benötigt; für serielle Ports muss Ihr Benutzer in der Gruppe `dialout` sein.

**macOS.** Entpacken; die App ist nicht signiert, daher fragt das System beim ersten Öffnen nach einer Bestätigung. Hamlib wird mit Homebrew installiert. `.dmg` → YA-CONTEST.app → `/Applications`.

### Datenordner

Einstellungen, Logs und Datenbanken liegen nicht im Programmordner, sondern im Profilordner:

| System | Profilordner |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux und macOS | `~/.config/YA-CONTEST` |
| Portable Version | `profilo` im Programmordner |

Im Profilordner:

| Datei oder Ordner | Inhalt |
|---|---|
| `impostazioni.json` | alle Einstellungen |
| `log` | die Logs (`.yalog`) und der dekodierte Text des Tages (`decodifica_AAAAMMGG.txt`) |
| `dati` | Datenbanken: Master.dta, MASTER.SCP, Call History, CALL3, UKW-Dateien |
| `voce` | aufgenommene Buchstaben und Ziffern für die zusammengesetzte Sprache |
| `WAV` | die Dateien der Sprachnachrichten |
| `contest` | importierte Contest-Definitionen (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | heruntergeladene cty.dat (hat Vorrang vor der des Programms) |
| `regolamenti.json` | Ergebnis der letzten Prüfung der Ausschreibungen |

**Portable Version.** Im Paket befindet sich die Datei `portable.txt.esempio`. Benennen Sie sie in `portable.txt` um: Ab dann liegen Einstellungen und Logs im Ordner `profilo` neben dem Programm, zum Beispiel auf einem USB-Stick. Das Installationsprogramm kopiert `portable.txt` nicht.

### Erster Start

1. Wenn das Rufzeichen noch nicht eingestellt ist, öffnet sich von selbst das Fenster **Stazione** (Station): Rufzeichen und Locator eingeben (Kapitel 15).
2. **File › Nuovo contest…** (Datei › Neuer Contest…): den Contest wählen (Kapitel 4).
3. **Impostazioni › Radio, keyer e audio…** (Einstellungen › Funkgerät, Keyer und Audio…): Verbindung zum Funkgerät, PTT, CW, RTTY, Audio.
4. **Impostazioni › Rete…** (Einstellungen › Netzwerk…): Cluster, UDP, Online-Score.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Einstellungen › Datenbanken › Aktuelle cty.dat und MASTER.SCP herunterladen).
6. Für Fonie: **Impostazioni › Macro e messaggi vocali…** (Einstellungen › Makros und Sprachnachrichten…).

### Datenbanken aktualisieren

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** lädt `cty.dat` von country-files.com (AD1C) und `MASTER.SCP` von supercheckpartial.com herunter. Die Dateien kommen ins Profil; das Programm liest sie sofort neu ein und öffnet den Contest erneut, sodass Länder und Punkte neu berechnet werden. Eine Meldung in der unteren Leiste zeigt, was aktualisiert wurde.

**Programmaktualisierungen.** Bei jedem Start (nach 15 Sekunden) und danach alle 6 Stunden prüft YA-CONTEST auf GitHub, ob es eine neuere Version gibt. Standardmäßig erledigt es alles selbst und **nie während des Contests**: Es lädt die neue Version im Hintergrund herunter, prüft, ob die Datei mit der veröffentlichten identisch ist (von GitHub angegebener SHA-256), meldet es mit einem Hinweis unten und installiert sie **beim Schließen des Programms**; beim nächsten Mal startet es bereits aktualisiert. Log, Einstellungen und das portable Profil bleiben erhalten. Wie aktualisiert wird, hängt davon ab, wie Sie es installiert haben:

| Installation | Wie aktualisiert wird |
|---|---|
| Windows mit dem Setup | Beim Schließen startet das neue Setup im Hintergrund (wenn Sie für alle Benutzer installiert hatten, fragt Windows nach Administratorrechten). |
| Linux mit dem .deb-Paket | Mit apt, wie der Rest des Systems: Das Paket fügt das signierte Archiv von YA-CONTEST selbst hinzu, das Update kommt also über **Aggiornamenti software** (Aktualisierungsverwaltung) oder mit `sudo apt update && sudo apt upgrade`; hat das System automatische Updates (unattended-upgrades), wird es auch von selbst installiert. Das Programm meldet hier nur. |
| Linux: `.rpm`, Arch, Slackware | Aus einem rpm-, Arch- oder Slackware-Paket installiert: Laden Sie das neue von der Release-Seite herunter und installieren Sie es darüber. |
| Portabler Ordner (Windows-zip, Linux-tar.gz, macOS-zip), `.AppImage`, `YA-CONTEST.app` | Beim Schließen wird das neue Paket über den Ordner kopiert: Ihre eigenen Dateien (Profil, portable.txt) werden nicht angetastet. Der Ordner muss beschreibbar sein; ist er es nicht, öffnet sich die Release-Seite. |

**Aiuto › Aggiornamenti del programma** (Hilfe › Programmaktualisierungen) enthält: **Controlla adesso** (Jetzt prüfen); **Installa ora l'aggiornamento scaricato (e riapri)** (Heruntergeladenes Update jetzt installieren (und neu öffnen)); **Controllo automatico all'avvio e ogni 6 ore** (Automatische Prüfung beim Start und alle 6 Stunden) ja/nein; **Scarica da solo e installa alla chiusura** (Selbst herunterladen und beim Schließen installieren) ja/nein (bei «nein» öffnet sich ein Fenster mit der Frage: **Installa ora e riapri** (Jetzt installieren und neu öffnen), **Alla chiusura** (Beim Schließen), **Più tardi** (Später), **Salta questa versione** (Diese Version überspringen)); **Anche le versioni di prova** (Auch Testversionen) ja/nein (bei «nein» kommen nur die offiziellen Versionen).

Installation unter Linux mit apt (nur einmal; danach kommen die Updates von selbst):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Oder laden Sie `ya-contest_<versione>_amd64.deb` von der Release-Seite herunter und installieren Sie es mit `sudo apt install ./ya-contest_<versione>_amd64.deb`: Das Archiv wird von selbst hinzugefügt. Die Befehle sind `ya-contest` und `ya-contest-vhf`, und die beiden Einträge stehen im Anwendungsmenü (Amateurfunk). Um alles zu entfernen: `sudo apt purge ya-contest`.

**Mitgelieferte Datenbanken.** Das Paket enthält bereits `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (VHF-Locatoren) und `vhfdb_eme_ghz.txt` (EME und GHz) im Ordner `data/db` des Programms: Check partial, N+1 und Locatoren funktionieren sofort. Eine gleichnamige Datei im Ordner `dati` des Profils ersetzt die mitgelieferte. Beim ersten Start und danach alle 7 Tage lädt das Programm selbst aktuelle `cty.dat` und `MASTER.SCP` herunter (still; nur wenn es etwas Neues gibt, erscheint eine Meldung). Die VHF-Locatoren des IARU-Robots werden nicht automatisch heruntergeladen, weil die Website das Programmen nicht erlaubt: Die mitgelieferte Kopie bleibt, bis Sie eine neue in den Ordner `dati` legen. Findet Check partial keine Datenbank, erscheint im Bereich ein Hinweis mit der Abhilfe.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Einstellungen › Datenbanken › Datenbankordner öffnen…) öffnet den Ordner `dati`. Dorthin können Sie von Hand kopieren:

| Datei | Verwendung |
|---|---|
| `*.dta` (Master.dta) | Check Partial; ein Name mit «VHF» gilt als UKW-Datenbank |
| `*.scp` (MASTER.SCP) | Check Partial und N+1; der RTTY-Decoder C verwendet sie zur Korrektur der Rufzeichen |
| `*history*.txt` | Call History: bereits bekannter Austausch des Rufzeichens. Beginnt der Name mit dem Contest-Code (z. B. `CQWWCW_history.txt`), gilt sie nur für diesen Contest |
| `CALL3*` | Locator der Rufzeichen (UKW) |
| `*VHF*.csv` | Locator der Rufzeichen (UKW) |
| `*EME*.txt` | Locator der EME-Stationen |
| `groups.json`, `dxcc_matches_one_iota.json` | offizielle IOTA-Liste: Gruppenname, Prüfung der Referenz, vorgeschlagene Referenz (siehe unten) |

Die Datenbanken werden beim Start im Hintergrund gelesen; **Impostazioni › Banche dati › Ricarica le banche dati** (Einstellungen › Datenbanken › Datenbanken neu laden) liest sie ohne Neustart neu ein.

**IOTA-Liste.** Die offiziellen Dateien von iota-world.org sind für den persönlichen, nicht kommerziellen Gebrauch bestimmt; deshalb sind sie nicht im Paket, und das Programm lädt sie nicht selbst herunter. Laden Sie sie selbst von der Seite **Downloads** von iota-world.org herunter (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…** (Einstellungen › Datenbanken › IOTA-Liste: Downloads-Seite von iota-world.org…)): Sie brauchen `groups.json` und `dxcc_matches_one_iota.json`. Legen Sie sie in den Ordner `dati` (**Elenco IOTA: apri la cartella dove metterlo…** (IOTA-Liste: Ordner zum Ablegen öffnen…)) und laden Sie die Datenbanken neu. Fehlen sie, erscheint beim Öffnen eines Contests mit IOTA-Feld einmal der Hinweis mit der Abhilfe; das Programm funktioniert trotzdem, ohne Gruppennamen und ohne Prüfung der Referenzen.

## 3. Das Hauptfenster

Von oben nach unten:

| Bereich | Inhalt |
|---|---|
| Menüleiste | File (Datei), Modifica (Bearbeiten), Impostazioni (Einstellungen), Aiuto (Hilfe); rechts Name des Contests, Rufzeichen und UTC-Uhr |
| Funkgeräteleiste | Frequenz, Betriebsarttaste, RUN/S&P, TUNE, Status des Funkgeräts; rechts die Bänder des Contests |
| Bereichsfläche | Log, empfangener Text, QTC, Check Partial, Punkte, Cluster, Karte |
| Eingabezeile | Rufzeichen, Felder des Austauschs, drei Informationszeilen; rechts die Makros F1–F12 in 3 Zeilen × 4 Spalten |
| Statusleiste | QSOs, Punkte, Multiplikatoren, QTC, ODX, Rate; Punktzahl; Endstufe; rechts der gesendete Text und die Meldungen |

### Funkgeräteleiste

- **Frequenz** in kHz, vom Funkgerät gelesen.
- **Betriebsarttaste**. Klick: nächste Betriebsart unter denen des Contests; auf KW ist auch RTTY dabei, wenn der Contest es nicht vorsieht (ein Hinweis erinnert daran, dass die QSOs 0 Punkte zählen). Rechtsklick: alle Betriebsarten (CW, SSB, RTTY, PSK, FT8, FT4, FM). Eine Betriebsart, die die Ausschreibung nicht vorsieht, ist mit «non previsto dal regolamento: QSO a 0 punti» (in der Ausschreibung nicht vorgesehen: QSO mit 0 Punkten) gekennzeichnet.
- **RUN / S&P**. Klick: wechselt zwischen beiden (auch Alt+U). Im RUN ist die Taste gelb.
- **TUNE**: Träger zum Abstimmen (Kapitel 10). Während des Abstimmens ändert die Taste ihre Farbe und zählt die Sekunden.
- **− 28 WPM +** (nur in CW, neben TUNE): die CW-Geschwindigkeit mit der Maus, 1 WPM pro Klick oder mit dem Mausrad; Bild↑ / Bild↓ um 2.
- **Stationsleiste** (optional): eine Zeile unter der Leiste, nur wenn ein Rotor (Kapitel 10, «Rotoren») oder ein entferntes Funkgerät mit IP-TRX-CTRL vorhanden ist.
- **Status des Funkgeräts**: Name des Funkgeräts und Verbindungsstatus, Split, RIT, Keyer und CW-Geschwindigkeit, Azimut des Rotors, eventuelle RTTY-Fehler.
- **Bänder des Contests** (rechts, höchstens 10). Das aktuelle Band ist hervorgehoben; für das gerade eingegebene Rufzeichen sind die anderen Bänder eingefärbt: Multiplikator, neu, Doppel (durchgestrichen). Klick auf ein Band: QSY auf die zuletzt auf diesem Band in der aktuellen Betriebsart benutzte Frequenz, sonst auf eine typische Frequenz.

### Statusleiste

Links: `QSO`, `Punti` (Punkte), `Molt.` (Mult.), `QTC`, `ODX` (UKW), `Rate` über die letzten 10 QSOs; dann die Punktzahl in großer Schrift und der Status der Endstufe. Wenn eingeschaltet, steht dort auch die Rauschunterdrückung `NR 1,2 %` (verwendete CPU; Klick = ein/aus). Rechts: der Text der letzten Sendung (`TX: …` oder `▶ F1 …` in Fonie) und die Meldungen des Programms, die nach 8 Sekunden verschwinden.

### Automatische Anordnung

Mit **Visualizza › Disposizione pannelli…** (Ansicht › Anordnung der Bereiche…) auf «automatica» (automatisch) (Standard) hängt die Anordnung von der Fensterbreite ab, geteilt durch die in Caratteri e dimensione (Schriften und Größe) gewählte Größe:

| Breite | Anordnung |
|---|---|
| unter 1200 px (kompakt) | links die Bandmap; dann das Log, darunter der empfangene Text in den digitalen Betriebsarten; rechts Registerkarten: Check, QTC, Punti (Punkte), Mappa (Karte) |
| 1200–1700 px (mittel) | links die Bandmap; Log, fester Check Partial, Registerkarten (Mappa, QTC, Punti) |
| über 1700 px (breit) | links die Bandmap; in der Mitte das Log mit empfangenem Text und QTC nebeneinander darunter; rechts oben Check und unten Registerkarten (in UKW-Contests mit Karte: große Karte oben rechts, Check und Punti in Registerkarten darunter) |

In UKW-Contests ist die Karte optional: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Ansicht › Karte in UKW-Contests: ja/nein — ändern) (Standard ja).

Zwischen den Spalten liegt ein Trenner, den man mit der Maus zieht, um die Spalten (Bandmap, Log, Check, Punkte/Karte) breiter oder schmaler zu machen; die gewählten Breiten bleiben erhalten, für jede Anordnung.

Der Bereich **Testo ricevuto** (Empfangener Text) erscheint nur in den digitalen Betriebsarten (RTTY, PSK, FT8, FT4) und in CW bei eingeschaltetem Decoder. Der Bereich **QTC** erscheint nur in Contests mit QTCs (WAE). In Contests mit Locatoren ist die Karte die Locator-Karte. Die Locator-Karte verschiebt man durch Ziehen mit der Maus; das Mausrad ändert den Zoom (der Punkt unter der Maus bleibt stehen); Doppelklick = wieder auf Ihren Locator zentriert. Ein Klick auf einen Punkt zeigt 15 Sekunden lang die Details des QSO: Rufzeichen, Uhrzeit, Band, Betriebsart, gesendeter und empfangener Austausch, km, Punkte und Bonus. Im Titel der Karte: **Etichette** (Beschriftungen) (Namen der Felder, wenn Platz ist) und **Confini** (Grenzen) (Küsten und Staatsgrenzen, auch auf den Zonenkarten); die Auswahl bleibt erhalten. Die Auswahl **Stati USA** (US-Staaten) zeigt die 50 Staaten (Alaska und Hawaii im Kasten unten): grün die gearbeiteten (aus dem empfangenen Austausch), mit der Zählung unten.

**Punkteleiste.** Unter der Funkgeräteleiste, groß: QSOs, Punkte, Multiplikatoren (wenn der Contest welche hat), QTCs und Rate. In der Funkgeräteleiste, neben dem Status des Funkgeräts: in VHF-Contests das **ODX** (Rufzeichen und km), die Punktzahl rechts in der Leiste; auf KW die **Punktzahl**. Im Log zeigt die letzte Spalte die neuen Multiplikatoren und, in Contests mit Bonus (IAC: neues Feld), den mit diesem QSO erzielten Bonus (z. B. «bonus +500 JN61»).

**Logzeilen.** Ein Rechtsklick auf eine Logzeile öffnet das Bearbeitungsfenster dieses QSO (OK speichert, Abbrechen lässt alles wie es war; die Punktzahl wird in jedem Fall neu berechnet). Ein Rechtsklick auf den leeren Teil des Logs öffnet das Menü, in dem man wählt, wie viele Zeilen sichtbar sind (alle, letzte 5, 10, 15, 20). **Visualizza › Righe del log: … — cambia** (Ansicht › Logzeilen: … — ändern) schaltet der Reihe nach zwischen alle, letzte 5, 10, 15, 20 um. Mit einer Zahl nimmt das Log die Höhe dieser Zeilen ein, der restliche Platz geht an den empfangenen Text und den Wasserfall.

### Benutzerdefinierte Zonen-Anordnung

In **Visualizza › Disposizione pannelli…** **Personalizzata** (Benutzerdefiniert) ankreuzen und für jeden Bereich eine Zone wählen:

| Zone | Position |
|---|---|
| Sinistra (Links) | linke Spalte |
| Centro (Mitte) | oberer Teil der Mitte |
| Centro in basso (Mitte unten) | unterer Teil der Mitte |
| Destra in alto (Rechts oben) | rechte Spalte, oben |
| Destra in basso (Rechts unten) | rechte Spalte, unten |
| Nascosto (Ausgeblendet) | der Bereich ist nicht sichtbar |

| Bereich | Standardzone |
|---|---|
| Log | Centro |
| Testo RTTY/CW (RTTY/CW-Text) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (Punkte) | Destra in basso |
| Cluster | Sinistra |
| Mappa (Karte) | Destra in basso |

Mehrere Bereiche in derselben Zone werden zu Registerkarten. Eine leere Zone verschwindet; ohne Mitte nimmt die letzte Spalte den restlichen Platz ein. Die Trennlinien zwischen den Zonen lassen sich mit der Maus ziehen, und die Maße bleiben von einem Start zum nächsten erhalten. **Ripristina le zone di serie** (Standardzonen wiederherstellen) stellt die obige Tabelle wieder her.

> ℹ Hinweis: Wenn Sie QTC auf «Nascosto» gesetzt haben, holt Ctrl+Z im WAE es in seine Standardzone zurück.

### Schriften und Größe

**Visualizza › Caratteri e dimensione…** (Ansicht › Schriften und Größe…):

| Feld | Funktion |
|---|---|
| Interfaccia (Oberfläche) | Schrift für Menüs, Bereiche, Tasten und Fenster. Standard Inter (enthalten, durchgestrichene Null); oder eine Systemschrift |
| Spaziatura fissa (Feste Breite) | Schrift für Rufzeichen, Felder des Austauschs, Log, empfangenen Text. Standard Roboto Mono (enthalten, durchgestrichene Null) |
| Dimensione (Größe) | 80, 90, 100, 110, 125, 140, 160 %: vergrößert oder verkleinert das ganze Fenster, Text eingeschlossen |
| Anteprima (Vorschau) | eine Probezeile mit der Schrift fester Breite |

Die Oberflächenschrift wirkt vollständig ab dem nächsten Start; Größe und Schrift fester Breite sofort (einige Felder ab dem nächsten Start).

**Pro Fensterbereich.** Unter den allgemeinen Feldern steht eine Tabelle mit einer Zeile für jeden Teil des Fensters: Log, Bandmap und Cluster, Check partial, empfangener Text (RTTY/CW), Punkte, QTC, Karte und Eingabezeile (Rufzeichen, Austauschfelder und die Infozeilen darunter; nicht die Tasten F1–F12). Für jeden wählen Sie die **Schriftart** («come il resto» (wie der Rest) = die allgemeine) und die **Größe** in Punkt, bezogen auf den Haupttext des Bereichs (zum Beispiel die Rufzeichen im Check partial oder das Rufzeichenfeld); «auto» = Standardgröße, in Klammern angegeben. Der Rest des Bereichs (Titel, Überschriften, Felder) wächst oder schrumpft im Verhältnis mit, einschließlich der in der Bandmap gezeichneten Rufzeichen und der Beschriftungen der Karte. Die Vorschau zeigt die Auswahl; **Ripristina** (Zurücksetzen) setzt eine Zeile auf «come il resto / auto» zurück, **Ripristina tutte le sezioni** (Alle Bereiche zurücksetzen) setzt alle zurück. Die Auswahl gilt sofort nach OK, ohne Neustart, und kommt zur allgemeinen Größe (%) hinzu.

**Tema** (Thema) (Menü Visualizza › Tema (Ansicht › Thema)) wählt eines der sechs Themen von NBMODES-IC8TEM: **Chiaro** (Hell), **Notte** (Nacht), **Nero** (Schwarz), **Pastello azzurro** (Pastellblau), **Malva** (Malve) und **Scia meteorica** (Meteorspur) (Notte, Nero und Scia meteorica sind dunkel), oder, nach der Trennlinie, eines der drei eigenen Themen von YA-CONTEST, alle dunkel und für lange Sitzungen gedacht: **Arancione** (Orange: warmer brauner Hintergrund, Bedienelemente in Orange, Warnungen in Goldgelb), **Verde** (Grün: dunkelgrüne Konsole, Multiplikatoren der zweiten Reihe in Limettengrün) und **Rosso** (Rot: fast schwarzer Hintergrund mit roten Akzenten, wenig blaues Licht: geeignet für die Nacht). In den drei Themen bleiben die Statusfarben unterscheidbar: neues Rufzeichen in Hellblau (in Rosso in blassem Gold), neuer Multiplikator in Rot, Doppel-QSO in Grau durchgestrichen. Der Punkt markiert das aktive Thema; der Wechsel gilt sofort, ohne Neustart, auch für Bandmap, Karten und Dialogfenster, und bleibt gespeichert. Standard ist Notte; wer das alte dunkle Thema benutzte, findet Notte, wer das helle benutzte, findet Chiaro.

### Die Bereiche

**Log.** Spalten: UTC, Banda (Band), Modo (Betriebsart), Nominativo (Rufzeichen) (mit «(dupe)» für Doppel), Inviato (Gesendet), dann pro Spalte ein empfangenes Feld mit den Bezeichnungen des Contests, Pt (Punkte) und Molt. (neue Multiplikatoren; «×2», «×3», wenn das QSO mehr als einen bringt). Doppelklick auf eine Zeile: QSO bearbeiten. Entf: löscht das ausgewählte QSO. Nach einem Klick ins Log einfach weitertippen: Buchstaben, Ziffern und Enter gehen zurück ins Rufzeichenfeld.

**Check partial.** Vier Gruppen: Rufzeichen aus MASTER.SCP/Master.dta, die das Eingegebene enthalten (das identische farbig), **N+1** (Rufzeichen, die sich um ein Zeichen unterscheiden, sortiert nach dem typischen Fehler der Betriebsart), **Nel log** (Im Log) (letzte QSOs mit ähnlichen Rufzeichen; grau die auf dem aktuellen Band), **Call history / locatore** (Call History / Locator). Klick auf ein Rufzeichen: es kommt ins Rufzeichenfeld.

**Multiplikatoren nach Band und Betriebsart** (**Visualizza › Moltiplicatori per banda e per modo…** (Ansicht › Multiplikatoren nach Band und Betriebsart…) oder **Ctrl+M**): ein Fenster mit einer Tabelle für jeden Multiplikatortyp (Land, Zone, IOTA, Provinz…); für jeden gearbeiteten Wert ein Häkchen in den Spalten der Bänder und Betriebsarten (CW, SSB, DIG), in denen Sie ihn schon gearbeitet haben, unten die Summen. Es aktualisiert sich bei jedem QSO selbst; das Feld **Cerca** (Suchen) filtert (z. B. DL, 14, EU-031). Unter jeder Tabelle steht eine Übersicht: wie viele Sie von wie vielen möglichen gearbeitet haben und die Liste der fehlenden, wenn die Menge bekannt ist (Provinzen, US-Staaten, Sektionen und die anderen Listen des Contests; CQ-Zonen 1–40 und ITU-Zonen 1–90); beim IOTA, mit geladener offizieller Liste, die Zählung nach Kontinent (EU, AF, AS, NA, OC, SA, AN). Für Multiplikatoren, die pro Band zählen (zum Beispiel die Powiats des SP DX RTTY, 380 Kürzel), gibt es auch eine Zeile pro Band, «20 m: lavorati 12 su 380, mancano 368» (20 m: 12 von 380 gearbeitet, 368 fehlen): Ein Klick öffnet sie mit der Liste der auf diesem Band fehlenden. In der Karte zeigt die Auswahl **Isole IOTA** (IOTA-Inseln) die gearbeiteten Gruppen in Orange über allen Gruppen der Liste.

**Rate-Verlauf** (**Visualizza › Andamento del rate…** (Ansicht › Rate-Verlauf…) oder **Ctrl+R**): ein Fenster, das sich nach jedem QSO selbst aktualisiert (und alle 30 Sekunden, weil sich die Rate der letzten Minuten auch ohne neue QSOs ändert). Doppel-QSOs zählen nicht.

- Oben die Raten in QSOs/Stunde: **letzte 10 QSOs** und **letzte 100 QSOs** (wie in der Statusleiste: die QSOs geteilt durch die Zeit vom ältesten von ihnen bis jetzt), **letzte 60 Minuten**, **letzte 10 Minuten** sowie die **besten 60 Minuten** und **besten 10 Minuten** des Contests mit der Uhrzeit, zu der sie endeten.
- Das obere Diagramm: die QSOs jeder UTC-Stunde, aufgeteilt nach **Band**, nach **Betriebsart** oder in **Run / S&P** (Auswahl **Barre** (Balken)). Feste Farben, die auch Menschen mit Farbsehschwäche unterscheiden können; über acht Bänder oder Betriebsarten hinaus kommen die letzten unter «altre» (andere). Fährt man mit der Maus über eine Stunde, erscheinen die Details: QSOs, Punkte, neue Multiplikatoren, die Aufteilung nach Band/Betriebsart, Run und S&P, die kumulierten Werte und, falls vorhanden, das frühere Log zur selben Stunde.
- Das untere Diagramm, mit derselben Zeitachse: die kumulierten **QSOs**, **QSO-Punkte** oder der **Punktestand** (Auswahl **Cumulato** (Kumuliert)). Die gepunktete Linie läuft mit der Rate der letzten 60 Minuten bis zum Ende des Contests weiter.
- **Confronta con** (Vergleichen mit): ein Log desselben Contests (meist das vom Vorjahr) aus dem Log-Ordner oder **Altro file…** (Andere Datei…); es wird gestrichelt gezeigt, nach Stunden ab dem Beginn ausgerichtet, mit den kumulierten QSOs oder Punkten. **Togli** (Entfernen) blendet es aus.
- Die Tabellen **Per banda** (Nach Band) und **Per modo** (Nach Betriebsart): QSOs, Punkte, neue Multiplikatoren, Anteil am Gesamtwert und QSOs der letzten Stunde.
- **Proiezione a fine contest** (Hochrechnung bis zum Contestende): Beginn (die volle Stunde des ersten QSOs) und Ende (aus der Dauer laut Regeln, falls die Definition sie angibt), durchschnittliche und aktuelle Rate, wie viele QSOs am Ende bei aktueller und bei durchschnittlicher Rate, und ein geschätzter Punktestand mit den jetzigen Multiplikatoren (in Wirklichkeit wachsen sie noch: es ist eine vorsichtige Schätzung).
- **Obiettivo** (Ziel): Geben Sie eine Zahl von QSOs oder Punkten ein; das Fenster sagt, wie viele noch fehlen und welche Rate bis zum Ende nötig ist, und vergleicht sie mit der aktuellen. Das Ziel bleibt gespeichert.

**Punteggio (Punktzahl).** Tabelle pro Band mit QSOs, Punkten und einer Spalte für jeden Multiplikatortyp, dann die Summen, die Punktzahl, die Formel, (ab 50 MHz) die Spalten **Media pt** (Mittel Pkt.) (Punkte pro QSO, nach der Berechnung der Ausschreibung) und **Media km** (Mittel km) (echter Mittelwert der Entfernung, ohne Multiplikatoren und Bonuspunkte), die Doppel, die Rate über die letzten 10 und 100 QSOs und die Dauer.

**Bandmap e cluster (Bandmap und Cluster).** Die Spots des aktuellen Bands aus den letzten 30 Minuten, auf einem anklickbaren Frequenzlineal (Kapitel 11).

**Mappa (Karte).** Drei Ansichten, über das Auswahlmenü des Bereichs: **Locatori (VHF)** (Locatoren (UKW)), **Zone CQ** (CQ-Zonen), **Zone ITU** (ITU-Zonen). Die Startansicht hängt vom Contest ab.

- Locatoren: gearbeitete Felder grün, Kreise bei 250, 500, 750 und 1000 km, eine Linie für jedes QSO (die längste, das ODX, gelb), der Rotorsektor, die gesuchte Station als kleines violettes Quadrat, das ODX unten angezeigt. Ihr Locator muss in Stazione eingetragen sein.
- Zonen: Weltkarte mit den gearbeiteten Zonen grün und der Zone des aktuellen Rufzeichens gelb; unten «zone lavorate: n/40» (gearbeitete Zonen: n/40) (oder n/90).

## 4. Einen Contest öffnen und Cabrillo-Kopf

### Neuer Contest

**File › Nuovo contest…** (Datei › Neuer Contest…) öffnet die Contest-Liste. Im Feld **Cerca** (Suchen) einen Teil des Namens oder des Cabrillo-Codes eingeben. Es ist eine Tabelle mit einer Zeile pro Contest: **Data** (Datum: der nächste Termin), **Contest**, **Cabrillo / titolo EDI** (Cabrillo / EDI-Titel: der Name, der in der Logdatei steht), **Modi** (Betriebsarten), **Bande** (Bänder), **Ore** (Stunden). Ein Klick auf einen Spaltentitel sortiert, ein weiterer kehrt die Reihenfolge um; standardmäßig ist nach Datum sortiert, von heute an vorwärts, und die Wahl bleibt erhalten. Ein normal geschriebenes Datum ist das veröffentlichte; **≈** bedeutet aus der Regel des Contests berechnet (z. B. «zweites volles Wochenende im März») und noch zu bestätigen; kursiv stehen die Contests, von denen nur der Monat bekannt ist («giorno da fissare» (Tag noch offen)), und ganz unten jene, von denen man nur eine vergangene Ausgabe kennt. Bleibt die Maus auf einer Zeile stehen, erscheint der Text der Ausschreibung. Rechts wählt man den Bereich (**Tutti** (Alle), **HF**, **VHF / UHF / SHF**) und die Termine (**Tutte le date** (Alle Termine), **Solo date accertate** (Nur gesicherte Termine), **Prossimi 30 giorni** (Nächste 30 Tage)). Contests, die Stationen eines anderen Landes vorbehalten sind oder in denen man aus Ihrem Land keine Punkte macht, erscheinen **grau** mit dem Grund neben dem Namen (z. B. «in classifica solo stazioni in Germania» (in der Wertung nur Stationen in Deutschland), «da fuori W/VE non si fanno punti» (außerhalb W/VE keine Punkte)); das Land ergibt sich aus dem Rufzeichen unter **Stazione** (Station). Sie bleiben auswählbar.

Beim Start öffnet das Programm den letzten Contest und das letzte Log wieder. Wird ein Contest ohne angegebenes Log geöffnet, heißt die Datei `CODICE_AAAA.yalog`.

**Die Grunddaten vor dem Start.** Ist der Contest mit **Avanti** (Weiter) oder per Doppelklick gewählt, öffnet sich die Eingabemaske mit den Daten, die ins Cabrillo oder EDI kommen: Rufzeichen, Locator, Zonen, Leistung, Antenne, Adresse, die Angaben, die dieser Contest im Austausch verwendet (Provinz, Sektion, IOTA, Mitgliedsnummer), Bänder und Betriebsarten, Name, E-Mail, Club, Operatoren, Kategorie oder EDI-Sektion. Eingetragen sind bereits die zuletzt in diesem Contest verwendeten Werte oder sonst die allgemeinen; **Rimetti i dati di Impostazioni › Stazione** (Daten aus Einstellungen › Station wiederherstellen) kehrt zu Letzteren zurück. Ändert man das Rufzeichen (z. B. EA8/IC8XYZ), werden die Zonen neu berechnet. Der Name der Datei, die angelegt wird, steht unter dem Locator. **Apri il contest** (Contest öffnen) legt das Log an; mit **Annulla** (Abbrechen) bleibt das vorherige geöffnet.

**File › Apri log…** (Datei › Log öffnen…) öffnet ein vorhandenes `.yalog`-Log: Contest, Rufzeichen, Locator und Kategorie sind wieder die, mit denen es geführt wurde, denn sie stehen im Log.

Beim Öffnen eines Contests:

- ist die aktuelle Betriebsart nicht unter denen des Contests, wird zur ersten Betriebsart des Contests gewechselt;
- gehört das Band nicht zum Contest, wird auf ein Band des Contests gewechselt;
- die Felder des Austauschs und die Logspalten folgen der Ausschreibung;
- Kopfdaten und Kategorie werden auf die für diesen Contest gespeicherten Werte zurückgesetzt.

### Die Logdatei

Das Log `.yalog` ist eine Textdatei, an die nur angehängt wird: Jede Eingabe, Änderung, Löschung und jedes QTC ist eine Zeile, die sofort auf die Festplatte geschrieben wird. Es heißt `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog` (Contest, Rufzeichen, Locator, Datum, Uhrzeit), zum Beispiel `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` (aus «/» wird «-»): Zwei Logs desselben Contests, eines von zu Hause und eines portabel, lassen sich so am Namen unterscheiden. Korrigieren Sie Rufzeichen oder Locator bei geöffnetem Log, ändert sich auch der Dateiname (nicht im Multi-Operator-Betrieb). In der ersten Zeile stehen die Grunddaten des Logs. Mit früheren Versionen angelegte Logs behalten ihren Namen und erhalten die Daten beim ersten Öffnen. Geht der PC aus, geht höchstens das laufende QSO verloren; eine nach einem Absturz halb geschriebene Zeile wird beim erneuten Einlesen übersprungen. **File › Apri cartella dei log** (Datei › Logordner öffnen) öffnet den Ordner.

### Daten und Kategorie dieses Contests

**Impostazioni › Dati e categoria di questo contest…** (Einstellungen › Daten und Kategorie dieses Contests…) enthält den Kopf für Cabrillo, EDI und Online-Score. Oben, **Stazione in questo contest** (Station in diesem Contest): Rufzeichen und Locator, die nur in diesem Contest verwendet werden (standardmäßig die allgemeinen aus **Impostazioni › Stazione** (Einstellungen › Station); zum Beispiel ein Sonderrufzeichen oder ein Portabel-Locator). In der Funkgeräteleiste erscheinen vor der Frequenz Rufzeichen und Locator des geöffneten Contests. Es sind dieselben Daten wie in der Eingabemaske, die sich vor einem neuen Contest öffnet, und sie **gehören zum geöffneten Log**: Werden sie geändert, bleiben die anderen Logs unberührt. Angaben, die mit den allgemeinen übereinstimmen, folgen **Impostazioni › Stazione**, wenn Sie dort etwas ändern.

| Feld | Funktion |
|---|---|
| Nome, Email, Club (Name, E-Mail, Club) | Kopf des Logs |
| Operatori (multi-op) (Operatoren) | Rufzeichen der Operatoren |
| Operatore (Operator) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (Unterstützung) | NON-ASSISTED, ASSISTED (wenn Sie Cluster, RBN oder Skimmer nutzen) |
| Banda (Band) | ALL oder ein einzelnes Band (auch VHF/UHF/SHF, z. B. 20M, 2M, 432) |
| Potenza (Leistung) | HIGH, LOW, QRP (die Grenzen stehen in der Ausschreibung) |
| Modo (Betriebsart) | MIXED, CW, SSB, RTTY, DIGI, FM; in Contests mit nur einer Betriebsart gilt ohnehin die des Contests |
| Trasmettitori (Sender) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (Station) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (Zeit) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (nur wenn die Ausschreibung sie vorsieht) |

Die Kategorie dient auch dem Multi-Operator-Betrieb zur Wahl der Senderegeln (Kapitel 12). Mit dem Overlay **CLASSIC** (CQ WW und CQ WPX) berechnet das Programm auch die Classic-Punktzahl selbst, neben der normalen (Kapitel 5, *Betriebsstunden und Pausen*); ohne das Wort CLASSIC in der Kategorie wird sie nicht berechnet. Das Cabrillo enthält die von Ihnen gewählte Kategorie. Im IOTA bleibt das bereits gespeicherte Wort DXPEDITION erhalten.

**Stationslog.** **File › Log di stazione** (Datei › Stationslog) öffnet das Log für den Alltag außerhalb der Contests: eine einzige Datei, `STATION_log.yalog`, die nie endet. Es hat weder Punktzahl noch Multiplikatoren noch Doppel. Eingetragen werden Rufzeichen, Rapporte, Name, QTH und Notizen; unter den Feldern steht «Mai collegato» (Noch nie gearbeitet) oder wie oft und wann Sie diese Station schon gearbeitet haben.

**File › Copia questo contest nel log di stazione** (Datei › Diesen Contest ins Stationslog kopieren) fügt die QSOs des geöffneten Contests hinzu und überspringt die bereits vorhandenen.

## 5. QSOs eingeben

### Das Rufzeichenfeld und der Austausch

Geben Sie das Rufzeichen ein: Alles wird automatisch in Großbuchstaben umgewandelt. Ab 3 Zeichen erscheinen unter den Feldern drei Zeilen:

1. Land, Kontinent, CQ-Zone, Entfernung in km und Azimut;
2. **DOPPIO su questa banda** (DOPPEL auf diesem Band) (grau) oder **Nuovo moltiplicatore: …** (Neuer Multiplikator: …) oder **Nuovo · n punti** (Neu · n Punkte). Das Rufzeichen wird wie in N1MM eingefärbt: **grün**, wenn es mindestens zwei verschiedene Multiplikatoren wert ist (z. B. CQ-Zone und Land), **rot**, wenn es einen wert ist, durchgestrichen, wenn es ein Doppel ist;
3. bei aktivem QRZ.com Name, Ort, Locator, QSL-Manager und LoTW (Kapitel 13).

Die Felder des Austauschs ändern sich je nach Contest und, falls die Ausschreibung es vorsieht, je nach Rufzeichen (z. B. W/VE oder DX). In der Eingabezeile steht nach dem Rufzeichen zuerst, was Sie senden: **RST tx** (änderbar, zum Beispiel in einem gemischten CW/SSB-QSO) und fett die **Nummer** und die anderen gesendeten Daten, wenn der Contest sie vorsieht; dann, was Sie empfangen (**RST rx**, Nummer, Locator, Multiplikator). Das RST-Feld wird automatisch mit 599 (59 in Fonie) ausgefüllt und folgt dem Wechsel der Betriebsart: Beim Wechsel von CW auf SSB wird aus 599 eine 59 und umgekehrt (ein von Ihnen geschriebener Rapport, der nicht 59/599 ist, bleibt). Die Felder für CQ- und ITU-Zone werden aus der cty.dat gefüllt; korrigieren Sie die Zone, bleibt Ihr Wert erhalten. Die Call History füllt leere Felder mit dem bereits bekannten Austausch. Ein vom Programm vorgeschlagener Wert (Call History, Zone, IOTA, Locator) ist **grau und kursiv**, bis Sie ihn im Feld mit Leertaste, Tab oder Enter bestätigen oder neu schreiben: So unterscheiden Sie, was Sie gehört haben, von dem, was das Programm erwartet. Das Loggen wird nicht angehalten; ändern Sie das Rufzeichen, wird ein nicht bestätigter Wert aktualisiert oder entfernt.

**Zwischen den Feldern wechseln.** Leertaste oder Tab: nächstes Feld; vorwärts wird das bereits ausgefüllte RST-Feld übersprungen. Shift+Tab: vorheriges Feld.

**Abgekürzte Zahlen.** Mit eingeschaltetem **Numeri abbreviati** (Abgekürzte Zahlen) (Standard, Kapitel 15) können Sie in der laufenden Nummer N = 9, T oder O = 0, A = 1 eingeben: «1TN» wird beim Tippen zu 109. Das Log speichert die Ziffern.

### Enter: ESM oder Stil CT/QARTest

Gewählt wird unter **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Einstellungen › Funkgerät, Keyer und Audio… › Enter-Taste). Standard ist ESM.

Zum Ein- und Ausschalten während des Betriebs gibt es neben RUN die Taste **ESM**: grün = an. Ist ESM an, haben die F-Tasten, die beim nächsten Enter gesendet werden, einen Rahmen. Das funktioniert in CW, RTTY und Fonie.

**ESM (wie bei N1MM)**, im RUN:

| Situation | Enter bewirkt |
|---|---|
| Rufzeichenfeld leer | F1 (CQ) |
| Rufzeichen ist Doppel | F6 (QSO B4) |
| Austausch unvollständig | F5 + F2 (sein Rufzeichen und Austausch) und Fokus auf das nächste Feld |
| Sie haben diesem Rufzeichen schon geantwortet und der Cursor steht im noch leeren Austauschfeld | F8 (AGN): bittet um Wiederholung |
| Austausch vollständig | F3 (TU) und loggt das QSO |
| Austausch vollständig, aber Sie haben das Rufzeichen nach der Antwort korrigiert | F5 + F3 (richtiges Rufzeichen und TU) und loggt das QSO |

Im S&P:

| Situation | Enter bewirkt |
|---|---|
| Rufzeichenfeld leer | nichts |
| Austausch unvollständig | F4 (mein Rufzeichen) und Fokus auf das nächste Feld |
| Austausch vollständig | F2 (Austausch) und loggt |

In Fonie sind F5 + F2 zwei Sprachnachrichten nacheinander, bei gedrückter PTT.

**Stil CT/QARTest**: Enter loggt das QSO, wenn der Austausch vollständig ist; Einfg = sein Rufzeichen und Austausch; + = F3 (TU) und loggt.

Die Taste **Einfg** sendet «sein Rufzeichen + Austausch» auch im ESM-Modus.

### Prüfungen vor dem Loggen

Vor dem Loggen prüft das Programm die Felder:

| Feld | Prüfung |
|---|---|
| Locator | 6 Zeichen (oder 8; 4, wo die Ausschreibung es zulässt), gültig |
| Feld mit 4 Zeichen | gültig (z. B. JN61) |
| Laufende Nummer | nur Ziffern, höchstens 5 |
| CQ-Zone | 1–40 |
| ITU-Zone | 1–90 |
| Feld mit Liste | der Wert steht in der zulässigen Liste (Provinzen, Staaten, Sektionen…) |

In den UBA-Contests (UBA DX, PSK63, Spring, ON Contest) blockiert eine **UBA-Sektion, die nicht in der Liste steht**, nicht: Das QSO wird wie geschrieben geloggt, und unter den Feldern erscheint «⚠ sezione … non in elenco — accettata come scritta» (Sektion … nicht in der Liste — wie geschrieben akzeptiert); das QSO landet auch unter den zu prüfenden QSOs (File › Verifica del regolamento (Datei › Regelprüfung)). «XXX» (Nichtmitglieder) steht in der Liste: keine Warnung, aber im UBA DX zählt es nicht als Multiplikator. Belgische Sonderrufzeichen (OR, OS, OQ, OP0…) zählen als eigenes Präfix, berechnet wie im WPX (OR50UBA → OR50, OS0S → OS0).

Ist ein Feld nicht in Ordnung, wird das QSO nicht geloggt: Die Meldung sagt, was nicht stimmt, und der Fokus geht auf das Feld. **Ctrl+Enter** loggt trotzdem.

Dann gibt es die **weichen Warnungen**, die häufigsten Fehler bei der Logprüfung:

- Rufzeichen nicht in den Datenbanken, aber ähnliche vorhanden («forse …» (vielleicht …));
- Locator anders als der für dieses Rufzeichen bekannte (außerhalb von UKW-Contests; für UKW siehe unten);
- laufende Nummer viel höher als die in den letzten zwei Stunden empfangenen (mindestens 10 QSOs nötig).

- IOTA: Referenz, die es in der Liste nicht gibt, die zu einem anderen DXCC-Gebiet als das Rufzeichen gehört oder die von der für dieses Rufzeichen bekannten abweicht (aus dem Log, der Call History, einem Cluster-Spot oder dem Land).

Beim ersten Enter erscheint die Warnung (gelb, mit «Invio di nuovo per registrare» (Erneut Enter zum Loggen)); beim zweiten Enter wird das QSO geloggt.

**UKW-Contests: Locator bestätigen.** In Contests mit Locator-Austausch (ab 50 MHz), wenn der empfangene Locator nicht zu dem des vorigen QSO mit derselben Station in diesem Log, der Call History oder der Datenbanken (MasterVHF.dta, CALL3, EME/GHz, vhf.csv) passt, erscheint vor dem Loggen eine kleine Frage, zum Beispiel «JN61FW atteso (call history): registro JN61FX?» (JN61FW erwartet (Call History): JN61FX loggen?). **Enter** = Ja, das QSO wird mit dem geschriebenen Locator geloggt; **Esc** = Nein, zurück ins Locator-Feld zum Korrigieren. Ist die Station in mehreren Feldern bekannt und der geschriebene Locator einer davon, fragt es nichts. Ungewöhnliche Entfernungen werden während des Funkbetriebs nicht gemeldet, nur in der Regelprüfung.

### IOTA: Gruppe und Multiplikator in der anderen Betriebsart

In Contests mit IOTA-Feld (RSGB IOTA):

- wenn das Feld eine Referenz enthält, erscheint in der ersten Zeile unter den Feldern **Referenz · Gruppenname** (z. B. «EU-017 · Eolie (Aeolian) Islands»); dazu muss die IOTA-Liste im Ordner `dati` liegen (Kapitel 2);
- nach Eingabe des Rufzeichens füllt sich das leere IOTA-Feld selbst mit der erwarteten Referenz: zuerst die aus dem Contest-Log, dann die Call History, dann der letzte Cluster-Spot mit der Referenz im Kommentar, zuletzt das DXCC-Gebiet, wenn es genau einer IOTA-Gruppe entspricht (z. B. G = EU-005). Wenn Sie sie korrigieren, bleibt Ihre;
- gelb die Warnungen: Referenz existiert nicht, gehört zu einem anderen DXCC-Gebiet, weicht von der erwarteten ab;
- in Contests, in denen derselbe Multiplikator nach Band **und nach Betriebsart** zählt (IOTA: CW und SSB), erscheint, wenn die Referenz in einer Betriebsart gearbeitet ist und in der anderen nicht, zum Beispiel «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 in CW auf 20 m gearbeitet, fehlt in SSB): der Moment, um um einen QSY in Fonie zu bitten oder daran zu denken, wenn die Station auf SSB wechselt.

### Befehle im Rufzeichenfeld

Eingeben und Enter drücken:

| Eingabe | Ergebnis |
|---|---|
| eine Frequenz in kHz (z. B. `14025.3`) | QSY auf diese Frequenz |
| eine Frequenz unter 1000 (z. B. `025.3`) | QSY im selben Band: die aktuellen MHz bleiben |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | Wechsel der Betriebsart |

### Doppel, Multiplikatoren und Punktzahl

Die Punktzahl wird bei jedem QSO, jeder Änderung oder Löschung automatisch neu berechnet. Doppel bleiben mit «(dupe)» im Log und zählen null.

**/MM-Stationen im CQ WW (CW, SSB und RTTY).** Maritime-Mobile-Stationen haben kein Land: Sie zählen nur als Zonen-Multiplikator, nie als Land, ohne Warnungen. Die Zone ist die empfangene (die Zone des Heimatrufzeichens wird nicht vorgeschlagen und nicht mit cty.dat verglichen); die Punkte zählen nach dem Kontinent dieser Zone (I2XYZ/MM in Zone 15 ist für einen Italiener 1 Punkt wert, nicht null wie das eigene Land). Zonen auf zwei Kontinenten (20, 28, 40) und eine /MM ohne Zone zählen als anderer Kontinent. Im WPX ändert /MM das Präfix nicht. Die gesendete laufende Nummer ist die höchste bereits gesendete + 1, sie wiederholt sich also nach einer Löschung nicht. Ob durchgehend oder auf jedem Band ab 001, entscheidet die Ausschreibung des Contests (IARU R1 VHF/UHF/µW und fast alle UKW-Contests mit km-Wertung: pro Band; Field Day di Ferragosto: durchgehend): Die Wahl steht unter **Impostazioni › Dati e categoria di questo contest** (Einstellungen › Daten und Kategorie dieses Contests), Zeile «Progressivo» (Laufende Nummer).

### Das Log korrigieren

| Aktion | Wie |
|---|---|
| Ein QSO ändern | Doppelklick auf die Zeile oder **Modifica › Modifica QSO selezionato (o l'ultimo)** (Bearbeiten › Ausgewähltes QSO bearbeiten (oder das letzte)) |
| Ein QSO löschen | Entf auf der Zeile oder **Modifica › Cancella QSO selezionato** (Bearbeiten › Ausgewähltes QSO löschen) |
| Die letzte Änderung rückgängig machen | **Ctrl+Shift+Z** oder **Modifica › Annulla ultima modifica al log** (Bearbeiten › Letzte Änderung am Log rückgängig) |
| Die Eingabezeile löschen | **Alt+W** |

Das Fenster **Modifica QSO** (QSO bearbeiten):

| Feld | Funktion |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (UTC-Zeit (jjjj-mm-tt hh:mm:ss)) | Zeit des QSOs |
| Frequenza (kHz) (Frequenz (kHz)) | das Band wird aus der Frequenz neu berechnet |
| Modo (Betriebsart) | Betriebsart des QSOs |
| Nominativo (Rufzeichen) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Empfangen: RST, Empfangen: Locator, …) | ein Feld für jedes Element des Contest-Austauschs (wie die getrennten ADIF-Felder: RST_RCVD, SRX, GRIDSQUARE…); hat das QSO zusätzliche Werte, erscheint **Ricevuto: altro** (Empfangen: Sonstiges) |
| RST inviato (Gesendeter RST) | ändern Sie ihn, ohne den gesendeten Austausch anzufassen, wird auch der Austausch aktualisiert (RST_SENT im ADIF) |
| Progressivo inviato (Gesendete laufende Nummer) | ändern Sie die Nummer, ohne den gesendeten Austausch anzufassen, wird auch der Austausch aktualisiert |
| Scambio inviato (Gesendeter Austausch) | wie er im Cabrillo erscheint (z. B. 599 015) |

Bearbeitet wird eine Kopie: Das QSO im Log ändert sich erst mit OK. Rückgängig gilt für Eingaben, Änderungen und Löschungen seit dem Öffnen des Logs. **Non contare (X-QSO)** (Nicht zählen): Das Kästchen im Bearbeitungsfenster (Rechtsklick auf die Zeile) oder der Eintrag im Menü Modifica behält das QSO mit 0 Punkten und ohne Multiplikatoren im Log; die Zeile zeigt «(non conta)», und im Cabrillo steht es als `X-QSO:`, damit die Gegenstation nicht als «nicht im Log» gilt. Die Station kann erneut gearbeitet werden. Auch `X-QSO:`-Zeilen eines importierten Cabrillo zählen nicht. In EDI-Dateien, die keine X-QSOs kennen, steht das QSO mit 0 Punkten.

### Betriebsstunden und Pausen (Ctrl+O)

Viele Regeln begrenzen die Betriebsstunden des Einzelbetreibers: CQ WPX 36 von 48 Stunden, WAE 36 von 48, ARRL 10 m 36 von 48, Sweepstakes 24 von 30 (alle Stationen), ARRL RTTY Roundup 24 von 30 mit höchstens zwei Pausen, NAQP 10 von 12, IOTA 12 von 24 in der 12-Stunden-Kategorie, CQ WW und WPX «Classic» 24 von 48, UKW «6 Stunden» in höchstens zwei Abschnitten. CQ WW, ARRL DX und IARU HF haben keine Begrenzung. **Visualizza › Ore di attività e pause** (Ansicht › Betriebsstunden und Pausen) (Ctrl+O) zeigt, für die in *Dati e categoria di questo contest* (Daten und Kategorie dieses Contests) gewählte Kategorie:

- die Regeln: maximale Stunden, Mindestpause, Höchstzahl der Pausen oder Abschnitte, die 10-Minuten-Regel und Bandwechsel pro Stunde bei Multi, mit der Quelle in den Regeln (noch nicht bestätigte Grenzen sind als vorläufig markiert);
- groß die verbrauchten Stunden, die verbleibenden (grün, orange unter 30 Minuten, rot wenn sie aufgebraucht sind), die laufende Pause und wie viel Pause Sie bis zum Ende noch machen müssen;
- die Zeitleiste des Contests: Betrieb in Blau, gültige Pausen in Grün, zu kurze Lücken (die als Betrieb zählen) in Orange, erklärte Pausen über dem Balken, «jetzt» in Rot;
- die Liste der Abschnitte ohne QSO, mit denen, die als Pause gelten, und denen, die es nicht tun;
- die Tipps: um wie viel Uhr die Stunden enden, wenn Sie ohne Unterbrechung funken, wie viele Pausen bleiben, die Tageszeiten mit den bisher wenigsten QSOs (die besten zum Pausieren).

**Wie gezählt wird.** Wie bei den Log-Checkern ist jede Minute mit mindestens einem QSO (oder einem QTC im WAE) Betrieb; eine Folge von Minuten ohne QSO ist nur dann eine gültige Pause, wenn sie die Mindestdauer erreicht, sonst zählt sie als Betrieb. Lassen Sie zwischen zwei QSOs also eine Minute mehr als das Minimum: für eine Pause von 60 Minuten nach einem QSO um 12:00 das nächste um 13:01 oder später (12:00 → 13:00 lässt nur 59 freie Minuten). Die Zeit vor dem ersten QSO und nach dem letzten ist Pause; beim Stew Perry zählen auch diese Minuten als Betrieb, wenn die Lücke kürzer als 30 Minuten ist. Im ARRL RTTY Roundup gelten nur die zwei längsten Pausen. Wenn Sie die Grenze überschreiten, sagt das Programm, ab welcher Uhrzeit und wie viele QSOs möglicherweise nicht zählen (viele Regeln werten nur die ersten Stunden). Es ist nur eine Warnung: Sie können weiter loggen, und die zusätzlichen QSOs bleiben im Log und in der Punktzahl (auch im Sweepstakes, 24 von 30 Stunden): Es entscheidet der Logchecker.

**Classic-Punktzahl.** Steht in der Kategorie das Overlay CLASSIC (CQ WW, CQ WPX), erscheint unter der Punktzahl «Classic (prime 24 h di attività)» (Classic (erste 24 h Aktivität)) mit der Punktzahl nur der ersten 24 Stunden Aktivität, gezählt wie oben mit Pausen von mindestens 60 Minuten: Die Ausschreibung sagt, dass bei mehr Stunden im Log nur die ersten 24 zählen. Haben Sie sie überschritten, sagt die Zeile, ab welcher Uhrzeit die QSOs für Classic nicht zählen; die normale Punktzahl bleibt die des ganzen Logs. Dieselbe Zeile steht in der Zusammenfassung und in der Regelprüfung.

**FT4 Field Day, 12-Stunden-Kategorien.** Wähle unter «Zeit» 12-HOURS: Das Programm zählt von selbst die 12 UTC-Uhrstunden mit den meisten Punkten, auch wenn sie nicht aufeinanderfolgen; neben der Punktzahl steht zum Beispiel «(12/20 h)».

**Erklärte Pausen.** «Inizio pausa» (Pause beginnen) und «Fine pausa» (Pause beenden) markieren die Pause, die Sie gerade machen; «Aggiungi pausa…» (Pause hinzufügen…) trägt eine von Hand ein (`gg/mm hh:mm - gg/mm hh:mm`, auch nur `hh:mm - hh:mm`, mit einer Notiz nach dem Semikolon). Das Programm sagt, ob sie gültig oder zu kurz ist oder ob ein QSO darin liegt. Es zählen immer die Minuten ohne QSO im Log: das Erklären der Pause dient dazu, sie zu verfolgen. Der Beginn des Contests ergibt sich aus den Regeln und dem ersten QSO; mit «Cambia inizio…» (Beginn ändern…) wählen Sie ihn selbst. **Test-QSOs.** Sind zur Startzeit nur wenige QSOs (höchstens 30) aus den drei Stunden davor im Log, fragt das Programm, ob es sie archivieren und wieder bei 001 beginnen soll; eine vollständige Kopie des Logs bleibt im Log-Ordner in einer Datei `.prova-….yalog`. Das Fenster übernimmt den Fokus nicht, Sie können also weiterschreiben. Nennen die Regeln keine Uhrzeit, erscheint die Frage erst, nachdem Sie sie mit «Cambia inizio…» gewählt haben.

**CQ Bande Basse Italia, 160 m.** Die Ausschreibung erlaubt höchstens 10 Minuten ab dem ersten QSO auf 160, danach 10 Minuten Pause; ein QSO auf einem anderen Band beendet die Sitzung. Neben der Uhr steht der Countdown („160 m: bis 18:42“ oder „160 m: Pause bis 18:53“), mit einer Warnung 2 Minuten vor dem Ende. Ein QSO während der Pause kann geloggt werden, aber das Programm warnt. Die empfangene MDXC-Nummer kommt in das dritte Feld: Sie zählt 10 Punkte (20 für IQ und IY).

Wenn noch 30 und 10 Minuten Betrieb übrig sind und wenn sie aufgebraucht sind, erscheint ein Hinweis in der unteren Leiste (abschaltbar im selben Fenster).

**Uhr.** Beim Start fragt das Programm einen NTP-Server nach der Uhrzeit (pool.ntp.org, dann time.google.com) und warnt, wenn die PC-Uhr um mehr als 2 Sekunden abweicht, und sagt um wie viel: Sie muss vor dem Contest in Windows korrigiert werden, weil die QSO-Zeiten vom PC kommen. Die PC-Uhrzeit wird nicht verändert. Die Prüfung lässt sich im Fenster der Betriebsstunden abschalten oder sofort wiederholen; ohne Netz oder bei geschlossenem UDP-Port 123 passiert nichts.

### Regelprüfung und zu prüfende QSOs

**File › Verifica del regolamento** (Datei › Regelprüfung) prüft das Log vor dem Einsenden: Kategorie, im Austausch gesendete Leistung über dem Maximum der Kategorie (ARRL DX von außerhalb W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Gesendete Leistung 1000 W, Kategorie LOW (max. 100 W))), nicht zulässige QSOs oder außerhalb des Segments, Betriebsstunden und Pausen, Classic-Punktzahl falls angegeben, 10-Minuten-Regel und Bandwechsel bei Multi, nicht steigende laufende Nummern, wohin und wann das Log zu senden ist. Darunter steht die Liste der **QSO da rivedere** (zu prüfende QSOs), eines pro Zeile mit dem Grund:

- Rufzeichen, das nicht in MASTER.SCP steht (bei /P, /MM und ähnlichen gilt auch das Heimatrufzeichen): «unico, non in MASTER.SCP» (einmalig, nicht in MASTER.SCP), wenn Sie es nur einmal gearbeitet haben, sonst wie oft;
- ohne geladene MASTER.SCP alle einmaligen Rufzeichen;
- CQ- oder ITU-Zone anders als erwartet: aus der Call History oder aus cty.dat in Ländern mit nur einer Zone (für USA, Kanada, asiatisches Russland, Australien, Brasilien und die anderen Länder mit mehreren Zonen nur aus der Call History). Die /MM-Stationen des CQ WW werden nicht verglichen.
- UKW-Contests: Entfernung über dem plausiblen Maximum für Band und Betriebsart, «spesso un locatore copiato male» (oft ein falsch mitgeschriebener Locator). Maxima in Fonie und CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 und 9 cm 1000, 6 und 3 cm 900, 24 GHz 600, Millimeterwellen 400–200; mit FT8/FT4 und Meteorscatter (MSK144, JT6M, FSK441) etwas mehr (2 m: 2500 und 2400 km). 6 m (Es, F2) wird nicht geprüft.
- ARRL 160 m: ARRL/RAC-Sektion, die nicht zum Gebiet des Rufzeichens passt (z. B. W1ABC, der STX gibt; KH6 = PAC, KL7 = AK, KP4 = PR oder VI, VE3 = ONE/ONN/ONS/GH). Während des QSO erscheint dieselbe Warnung unter den Feldern («— accettata come scritta» (wie geschrieben akzeptiert)), und das QSO wird so geloggt: In den USA darf man außerhalb des eigenen Gebiets funken, der Portabelbetrieb «W1ABC/5» gilt für Gebiet 5.
- außerhalb der Liste akzeptierter Wert (z. B. «sezione QQQ non in elenco» (Sektion QQQ nicht in der Liste) in den UBA-Contests oder ein Powiat des SP DX RTTY, der nicht in der offiziellen Liste steht).
- Zone, Provinz, Sektion, Insel oder Locator anders als das, was dieselbe Station in den anderen QSOs gesendet hat: «Zone 04, in den anderen QSOs 05»;
- nur einmal gearbeitetes Rufzeichen, fast gleich wie ein mehrfach gearbeitetes: «ähnlich wie K5ZD, 3-mal gearbeitet».

**ARRL 10 m, gemischter Austausch.** W/VE und XE (auch KH6 und KL7) geben Staat oder Provinz, DX-Stationen eine laufende Nummer. Gibt eine DX-Station ein Kürzel oder eine W/VE/XE-Station eine Zahl, wird das QSO wie geschrieben geloggt, mit einer nicht blockierenden Warnung unter den Feldern («… — accettato come scritto» (… — wie geschrieben akzeptiert)); die Regelprüfung sagt, wie viele es sind. Das QSO bringt seine Punkte; eine Zahl statt des Staates gibt keinen Multiplikator, während bei einer DX-Station der Multiplikator ohnehin aus dem Rufzeichen kommt.

**Doppelklick** auf eine Zeile öffnet **Modifica QSO** (QSO bearbeiten); nach OK wird die Liste aktualisiert. Richtige Rufzeichen bleiben, wie sie sind: Die Liste dient zum erneuten Prüfen, sie entfernt nichts.

Im WAE folgt die Liste der **QTC da rivedere** (zu prüfende QTCs), eine Zeile pro Serie: Uhrzeit außerhalb der Contestzeit; Rufzeichen einer empfangenen Zeile, das nicht in MASTER.SCP steht (falls geladen); unvollständige Serie (weniger Zeilen als in «n/m» angegeben) oder Zeile ohne Uhrzeit, Rufzeichen oder Nummer; Nummerierung der eigenen Serien übersprungen, wiederholt oder rückwärts, und Serie derselben Station zweimal empfangen; mehr als 10 QTCs mit derselben Station; QSO an die Station selbst gemeldet; QTC in nicht zulässiger Richtung (EU-EU, oder DX-DX in CW/SSB).

## 6. Makros F1–F12

Die Tasten F1–F12 (oder die Schaltflächen rechts der Eingabezeile) senden das Makro der aktuellen Betriebsart: CW, RTTY (auch PSK und die anderen digitalen Betriebsarten) oder die Sprachnachricht in SSB, FM und AM. Auf der Schaltfläche erscheint die Beschriftung des Makros.

**Rechtsklick auf eine Schaltfläche**: **Macro e messaggi vocali** (Makros und Sprachnachrichten) öffnet sich direkt beim Feld dieser Taste und dieser Betriebsart.

### Standardmakros

| Taste | CW | RTTY | SSB (Beschriftung) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Austausch) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (Mein Call) |
| F5 | `!` | `!` | Suo call (Sein Call) |
| F6 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F7 | `?` | `AGN?` | ? |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

### Variablen

| Variable | Wird zu |
|---|---|
| `*` oder `{MYCALL}` | Ihr Rufzeichen |
| `!` oder `{CALL}` | das Rufzeichen im Feld |
| `#` oder `{NR}` | die zu sendende laufende Nummer (3 Ziffern) |
| `{EXCH}` | der je nach Contest zu sendende Austausch |
| `{LOC}` | Ihr Locator |
| `{WIPE}` | sendet nicht: löscht die Eingabezeile |
| `{SPOT}` | sendet nicht: schickt an den Cluster den Spot des Rufzeichens im Feld auf der aktuellen Frequenz |
| `{LOG}` | loggt das QSO nach der Nachricht, in CW, RTTY und Fonie. Bei unvollständigem Austausch wird nicht gesendet, sondern gewarnt; bei leerem Rufzeichenfeld wird nur die Nachricht gesendet |
| `<` und `>` (nur CW) | Geschwindigkeit +2 oder −2 WPM ab dieser Stelle; am Ende der Nachricht zurück zur vorherigen |
| `{CR}` (nur RTTY) | Zeilenumbruch an dieser Stelle |

In CW wird 599 immer zu 5NN; in der laufenden Nummer werden Nullen und Neunen gemäß **Numeri tagliati in CW** (Abgekürzte Zahlen in CW) abgekürzt (Kapitel 15). Zonen und die anderen Felder bleiben immer in Ziffern: Im CQ WW wird «5NN 15» gesendet, auch wenn die laufende Nummer des QSO dieselbe Zahl wie die Zone ist. Im ARRL DX von außerhalb W/VE wird die Leistung genau so gesendet, wie Sie sie unter *Potenza (W)* (Leistung (W)) in den Stationsdaten eintragen («5NN 100», «5NN 1000»): kein automatisches 1K oder KW und keine gekürzten Zahlen; wenn Sie «KW» oder «1TT» bevorzugen, schreiben Sie es in die Makros.

Die Standardmakros enthalten kein `{LOG}`: um es zu nutzen, schreiben Sie es ans Ende der Grußnachricht, zum Beispiel F3 = `TU * {LOG}`. Bei eingeschaltetem ESM wird das QSO trotzdem nur einmal geloggt.

### Automatischer Zeilenumbruch in RTTY

Im RTTY-Abschnitt des Makrofensters gibt es **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Automatischer Zeilenumbruch — Zeilenumbruch vor und nach jedem RTTY-Makro (empfohlen)), standardmäßig eingeschaltet. Jedes Makro beginnt in einer neuen Zeile und endet mit einem Zeilenumbruch, wie bei MMTTY und Contest-Programmen: Die Gegenstation sieht jeden Durchgang in einer eigenen Zeile. Ausgeschaltet wird nur der Text, gefolgt von einem Leerzeichen, gesendet.

### N1MM-Makros importieren

**File › Importa › Macro N1MM (.mc)…** (Datei › Importieren › N1MM-Makros (.mc)…) liest eine oder mehrere `.mc`-Dateien. Verwendet werden die Tasten F1–F12 des ersten Abschnitts (RUN); die folgenden S&P-Makros werden nicht gelesen. Die Gruppe wird so bestimmt: Dateien mit WAV oder «SSB» im Namen → Sprachnachrichten; «Digi» oder «RTTY» im Namen oder `{TX}` im Text → RTTY; sonst CW. Die N1MM-Variablen werden umgewandelt (`{SENTRST}` → 599, `#` → `{NR}`); solche, die YA-CONTEST nicht kennt, werden entfernt.

## 7. CW

### Senden

Der Keyer wird in **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Einstellungen › Funkgerät, Keyer und Audio › CW-Tastung) gewählt:

| Auswahl | Wie gesendet wird |
|---|---|
| none | kein Keyer |
| winkeyer | WinKeyer am gewählten Port; Geschwindigkeit, Gewichtung und PTT-Zeiten kommen von YA-CONTEST |
| dtr / rts | DTR- oder RTS-Leitung eines seriellen Ports (auch derselbe wie für CAT, mit der internen Brücke) |
| audio | CW-Ton zum Audioeingang des Funkgeräts, das in USB/AM/FM bleibt |
| cat | das CW erzeugt das Funkgerät über CAT, sofern Hamlib es erlaubt |

Bei DTR/RTS wird keine separate PTT verwendet, wenn die PTT dieselbe Leitung wie der Keyer nutzt.

**Geschwindigkeit.** Bild↑ / Bild↓: ±2 WPM, sofort auch am Keyer (von 10 bis 60 WPM). Die Geschwindigkeit wird gespeichert. In Makros ändern `<` und `>` sie für einen Abschnitt.

**CW über CAT.** Die Geschwindigkeit von YA-CONTEST geht auch an den Keyer des Funkgeräts, wenn es den Befehl annimmt; sonst bleibt die am Funkgerät eingestellte. **Yaesu**-Geräte (z. B. FTDX10, FT-891) senden nur ganze Wörter: Was Sie auf der CW-Tastatur schreiben, geht beim Leerzeichen oder nach einer kurzen Pause hinaus, und jedes Wort wartet auf das Ende des vorherigen. Icom, Kenwood und Elecraft nehmen auch einzelne Buchstaben an. **CW-Tastatur über CAT** (Einstellungen › Funkgerät, Keyer und Audio) bietet zur Wahl: automatisch, Buchstabe für Buchstabe, ganze Wörter. Wenn etwas nicht klappt, schalten Sie **Ausführliches Protokoll** ein: Die Datei `dettaglio.log` im Diagnoseordner zeigt, was wann und mit welchem Fehler hinausging.

**Gewichtung.** **Peso del CW** (CW-Gewichtung): 50 = normal (Strich = 3 Punkte), höher = schwerere Zeichen, von 25 bis 75. Gilt für DTR/RTS, WinKeyer und Audio.

**Esc** stoppt die Sendung sofort, egal wo der Fokus ist.

Der gesendete Text erscheint rot im Bereich **Testo ricevuto** (Empfangener Text), in einer neuen Zeile, **Zeichen für Zeichen, während er hinausgeht** (mit WinKeyer und mit dem Keyer an DTR/RTS; bei CW über CAT alles beim Start), wenn der Bereich sichtbar ist (CW mit eingeschaltetem Decoder). Unterbrechen Sie mit **Esc**, sehen Sie, wie weit die Sendung gekommen ist.

### CW-Tastatur (Ctrl+K oder Alt+K)

Nur in CW. **Ctrl+K** oder **Alt+K** öffnet das kleine Fenster **Tastiera CW** (CW-Tastatur):

- beim Öffnen wird die PTT gedrückt (nach der Prüfung von Multi-Operator und Endstufe);
- jedes eingegebene Zeichen geht sofort hinaus (bei CW über CAT mit Yaesu jedes Wort); Löschen holt bereits Gesendetes nicht zurück;
- **Enter** oder erneut **Ctrl+K** / **Alt+K** schließt das Fenster nach dem letzten Zeichen in der Warteschlange und lässt die PTT los;
- **Esc** stoppt die Sendung sofort und schließt, auch während auf das letzte Wort gewartet wird;
- der gesendete Text erscheint rot im Testo ricevuto, während er hinausgeht.

In RTTY setzt **Ctrl+K** / **Alt+K** stattdessen den Cursor in das Freitextfeld (siehe Kapitel RTTY).

Ein konfigurierter CW-Keyer wird benötigt; in einer anderen Betriebsart meldet das Programm «Tastiera CW: passa prima in CW» (CW-Tastatur: zuerst auf CW wechseln).

### Empfang: Decoder und Wasserfall

Mit eingeschaltetem **Decodificatore CW** (CW-Decoder) (Standard) zeigt der Bereich **Testo ricevuto** in CW den aus dem Audioeingang des Funkgeräts dekodierten Text, darüber den **horizontalen Wasserfall**. Der Decoder stammt aus CWKey von IZ0JNY.

- Der Decoder rastet auf das Signal innerhalb des vom Funkgerät gelesenen CW-Filters (meldet das Funkgerät es nicht, gilt der Wert in **Filtro CW della radio** (CW-Filter des Funkgeräts), Standard 500 Hz) um den **Pitch CW** (CW-Tonhöhe) (Standard 600 Hz) ein und folgt ihm.
- **DeepCW** (neuronales Netz von e04, portiert von IZ0JNY) liest schwache Signale und Signale mit QSB viel besser, mit etwa 2 Sekunden Verzögerung beim Text; Geschwindigkeit und Einrasten bleiben die des klassischen Decoders. Im Paket für Windows 7 nicht enthalten.
- Die Statuszeile des Bereichs zeigt Geschwindigkeit (mit «~», solange nicht eingerastet), dekodierte Frequenz, Tonhöhe, SNR und ob DeepCW aktiv ist.

**Der CW-Wasserfall.** Die Zeit läuft von links nach rechts (die Gegenwart rechts), die Frequenz ist vertikal. Das Band des dekodierten Signals ist hervorgehoben, darunter erscheinen die dekodierten Buchstaben, ausgerichtet an den Zeichen.

| Maus | Wirkung |
|---|---|
| Klick auf eine Spur | mit angeschlossenem Funkgerät stellt sich das Gerät auf das Signal, das dann auf der Tonhöhe (Pitch) liegt (Schwebungsnull); ohne Funkgerät wechselt der Decoder auf diese Frequenz |
| Rechtsklick auf eine Spur | Split: die Sendefrequenz geht auf das angeklickte Signal, der Empfang bleibt, wo er ist; Rechtsklick auf die Pitch-Linie = Split aus |
| Mausrad | sichtbare Sekunden (3 bis 20): weniger Sekunden = schnellerer Lauf und breitere Zeichen |
| Ctrl + Mausrad | Intensität |
| Shift + Mausrad | Weiß der starken Signale: bei 0 endet die Skala bei Grün |

Das Auswahlmenü im Titel des Bereichs wählt die sichtbaren Sekunden: 3, 5, 8, 10, 15, 20 s (Standard 10); die Auswahl bleibt erhalten.

Der dekodierte Text zeigt keine Uhrzeiten; mit UTC-Zeiten wird er in die Datei `log/decodifica_AAAAMMGG.txt` geschrieben.

**Rufzeichen aus dem Decoder.** Das Programm liest den decodierten Text und gewinnt das Rufzeichen auch dann, wenn es «verklebt» ankommt, wie bei echten Signalen: in «CQCQW3RJ W3R J W3RJ» trennt es das vorn angeklebte CQ ab, fügt zerbrochene Teile zusammen («W3R J» → W3RJ) und behält die am häufigsten wiederholte Form. Ein Rufzeichen gilt, wenn es zweimal oder nach CQ, TEST, DE oder QRZ angekommen ist; MASTER.SCP, Call History und Log bestätigen es (eines, das die Datenbanken nicht kennen, muss sowohl wiederholt als auch nach CQ kommen). Wird es erkannt, wird das Rufzeichen im empfangenen Text **grün** (ein Klick auf «CQCQW3RJ» setzt W3RJ ins Feld), unter dem Feld und oben im Check Partial erscheint **«Dal decodificatore: W3RJ (CQ)»** (Vom Decoder) (Klick = ins Feld), und in der Bandmap entsteht auf seiner Frequenz ein **SKM**-Spot. In **S&P** kommt das Rufzeichen von selbst ins leere Rufzeichenfeld (Kästchen **Nominativo dal decodificatore** (Rufzeichen aus dem Decoder), standardmäßig an; nie bei einem Doppel); in **RUN** bleibt das Feld unberührt: ein Klick genügt. Nach einem QSY von mehr als 150 Hz beginnt alles von vorn.

**Audio-Skimmer (Durchlassbereich des Empfängers).** Mit dem standardmäßig eingeschalteten Kästchen geht dasselbe Audio des Funkgeräts auch an einen Skimmer, der **alle CW-Signale im Filter gleichzeitig** decodiert (200 bis 3200 Hz Tonhöhe, bis zu 8 Signale, die stärksten zuerst, auch nur 70 Hz auseinander), nicht nur das auf dem Pitch. Rufzeichen, die **CQ oder TEST** rufen (z. B. «CQ IZ0JNY», «TEST IZ0JNY») oder sich wiederholen, kommen als **SKM**-Spots (hellblaue Raute, «SKM nn wpm») auf der wahren Frequenz in die Bandmap: Dial + (Ton − Pitch), umgekehrt in CW-R. Um mehr zu sehen, hilft ein breites Filter (2,4–3 kHz): Das eigene Filter für CW ist standardmäßig 600 Hz breit und lässt sich mit Ctrl+Shift+F oder in den Einstellungen verbreitern (Kapitel 10); beim Senden hört der Skimmer nicht zu, und bei jedem QSY beginnt er neu. Die Statuszeile des Bereichs zeigt, wie viele Kanäle offen sind und wie viele Spots er geliefert hat. Saubere Signale ab etwa 5 dB über dem Rauschen in 500 Hz (etwa 10 dB in seinem 31-Hz-Kanal) verarbeitet er gut, auch bei 38 WPM; bei QRM, starkem QSB oder unregelmäßiger Handtastung kann er Zeichen verlieren oder falsch lesen, deshalb gilt nur, was sich wiederholt oder auf CQ/TEST folgt.

**Durch MASTER.SCP und Call History geführte Dekodierung.** Mit dem standardmäßig eingeschalteten Kästchen (Impostazioni › Radio, keyer e audio (Einstellungen › Funkgerät, Keyer und Audio), gilt für CW und RTTY) werden die Rufzeichen des Decoders und der Skimmer mit denen verglichen, die man zu hören erwartet: MASTER.SCP/Master.dta, Call History, bereits geloggte Rufzeichen und die in der Bandmap (diese beiden zählen mehr). Der Vergleich berücksichtigt die typischen Fehler der Betriebsart: in CW vertauschte, verlorene oder zusätzliche Punkte und Striche (E↔T, S↔H, H↔5), ein falsches E oder T vorne oder hinten, ein zerteiltes Zeichen oder zwei verschmolzene (W → AT), ein nicht erkanntes Zeichen «*»; in RTTY die verlorene Buchstaben/Ziffern-Umschaltung (DLQABC → DL1ABC) und falsche Bits des Codes; in beiden durch das verlorene Leerzeichen zusammengeklebte Wörter («DL1ABCTEST»). Mehrere Kopien desselben Rufzeichens mit verschiedenen Fehlern summieren sich. Die Regeln: Ein gelesenes Rufzeichen, das schon in einer Liste steht, **wird nicht geändert**, außer bei viel stärkeren Hinweisen; eines mit richtiger Form, das in keiner Liste steht (eine **neue Station**), bleibt, wie es ist, mit dem **«?»**, und wird nur korrigiert, wenn der Kandidat schon im Log oder in der Bandmap ist; ein Text, der kein Rufzeichen ist («TDL1ABC», «W*WP»), wird nur korrigiert, wenn der Kandidat klar der wahrscheinlichste ist. Der **empfangene Text wird nie umgeschrieben**: Im Fenster bleibt der dekodierte; der Vorschlag «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» (Vom Decoder: DL1ABC (CQ · gelesen TDL1ABC)) zeigt den gelesenen Text daneben; ein **unsicheres** Rufzeichen erscheint mit dem **«?»** und blasser und geht in S&P nur dann von selbst ins Feld, wenn es mehrmals gleich ohne Korrekturen kam (neue Station), nie bei einer unsicheren Korrektur; in der Bandmap ist ein unsicherer SKM-Spot kursiv mit «?» und «forse …» (vielleicht …, die wahrscheinlichste Alternative), ein korrigierter trägt «letto …» (gelesen …) im Kommentar. In RTTY werden die nach CQ/TEST/DE/QRZ gerufenen oder wiederholten Rufzeichen (auch in den { }-Wörtern von Repeat Match) hervorgehoben und wie in CW vorgeschlagen, aber das Feld füllt sich nicht von selbst. In Contests, die Datenbanken verbieten (z. B. WRTC), werden nur die Rufzeichen des Logs verwendet. Messungen auf dem Prüfstand (`YaBench calls`, synthetisches Audio mit echten Rufzeichen aus MASTER.SCP, jedes fünfte als neue Station aus der Liste genommen): richtige Rufzeichen in CW von 52 auf 55 % (58 % mit Bandmap), in RTTY mit DeepRTTY von 66 auf 68 % (73 % mit Bandmap; bei −12 dB von 24 auf 34 %, 48 % mit Bandmap), kein richtiges Rufzeichen in ein falsches geändert und keine neue Station verdorben; Details in tools/bench/README.md.

## 8. RTTY

### Senden

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Einstellungen › Funkgerät, Keyer und Audio › RTTY-Senden):

| Auswahl | Wie gesendet wird |
|---|---|
| afsk | Audiotöne (Mark und Space) zum Funkgerät, von der Soundkarte, vom LAN-Audio oder über TCI |
| fsk-dtr | FSK auf der DTR-Leitung eines seriellen Ports |
| fsk-rts | FSK auf der RTS-Leitung |
| fsk-uart | FSK über einen seriellen Port mit 45,45 Baud |

**Tono mark** (Mark-Ton) (Standard 2125 Hz; für ältere Funkgeräte kann 1275 verwendet werden) und **Shift** (Standard 170 Hz) gelten für das AFSK-Senden und für den Empfang. Sie lassen sich auch in der RTTY-Spalte ändern (weiter unten, «Empfang»). Hamlib liefert den Mark-Ton des Funkgeräts nicht: Trage bei FSK hier denselben Wert ein wie im Menü des Funkgeräts.

**FSK über DTR/RTS und gemeinsamer Port.** Der FSK-Port ist der in **Porta FSK** (FSK-Port) gewählte; ist er leer, der der Leitungs-PTT, sonst der des CW an DTR/RTS (z. B. ein Interface an COM2), sonst der des CAT. So können FSK, CW und PTT auf demselben Port liegen. Ist FSK gewählt, aber Leitung oder Port nicht verfügbar, **sendet** das Programm **nicht** und meldet es: Mit dem Funkgerät in RTTY würde AFSK-Audio nur den Mark ergeben.

**Ritardo PTT → RTTY** (Verzögerung PTT → RTTY) (Standard 150 ms): vor dem ersten Zeichen. In AFSK wird der Mark-Ton gesendet, in FSK bleibt die PTT auf Mark gedrückt; die Gegenstation rastet ein und verliert die ersten Buchstaben nicht.

Der gesendete Text erscheint rot im Bereich **Testo ricevuto** (Empfangener Text), in einer neuen Zeile, **während er hinausgeht**: in FSK Zeichen für Zeichen, wie der Keyer es sendet, in AFSK entsprechend dem Zeitablauf der Sendung (PTT-Verzögerungen, Mark-Ton, etwa 165 ms pro Zeichen bei 45,45 Baud). Mit **Esc** stoppt das Echo dort, wo die Sendung gestoppt hat. In der Datei `decodifica_AAAAMMGG.txt` ist es mit `[TX]` markiert.

### RTTY-Freitext

Unter dem empfangenen Text gibt es, nur in RTTY, ein Feld mit 2–3 Zeilen zur Eingabe von freiem Text, wie das Sendefenster von MMTTY (auf kleinen Bildschirmen nur eine):

| Taste | Funktion |
|---|---|
| Enter oder der rote Knopf **TX** im Feld | sendet den eingegebenen Text (mit Zeilenumbruch davor und danach, wenn das Kästchen der RTTY-Makros eingeschaltet ist) und leert das Feld |
| Shift+Enter | Zeilenumbruch im Feld, ohne zu senden |
| Esc | leert das Feld |
| Ctrl+K, Alt+K | setzen in RTTY den Cursor in das Feld |

**Beim Tippen senden** (optional, Makrofenster, Abschnitt RTTY): Die PTT wird beim ersten Zeichen gedrückt und die Buchstaben gehen sofort hinaus, ohne auf Enter zu warten. **Enter** (oder **TX**) schließt nach dem letzten, **Esc** stoppt alles; nach 20 Sekunden ohne Eingabe endet die Sendung von selbst. Löschen holt bereits Gesendetes nicht zurück. In FSK gehen in den Schreibpausen Leerlaufzeichen hinaus, damit die Gegenstation synchron bleibt; in AFSK geht der Text in Gruppen hinaus und in den Pausen gibt es keinen Ton.

### Empfang

In RTTY zeigt der Bereich **Testo ricevuto** (Empfangener Text) links den Text der IonoTTY-Engine von OK2ZAW und rechts eine **Spalte** mit dem Spektrum und dem **vertikalen Wasserfall**, dem **Abstimmkreuz**, den RTTY-Einstellungen und den Bedienelementen zur **Abstimmung des Funkgeräts** (unter dem Kreuz oder daneben, wenn der Bereich niedrig ist). Die Statuszeile steht im Titel.

| Bedienelement | Funktion |
|---|---|
| Statuszeile | Shift, Mitte des Tonpaars (mit der AFC-Abweichung), SNR, eingerastet / suchend, invertiert, Ton ausgeblendet |
| decoder: C (DeepRTTY) / A / B | welcher Decoder angezeigt wird; die Auswahl bleibt von einem Start zum nächsten erhalten (Standard C) |
| AFC | der Decoder folgt der Mitte des Paars innerhalb ±60 Hz (aus: ±20 Hz). Standardmäßig ein |
| ATC | gleicht die beiden Töne an: selektives Fading (ein Ton verschwindet) führt nicht zum Verlust von Zeichen. Standardmäßig ein |
| { } | Repeat Match ein oder aus. Standardmäßig ein |
| mark / shift | Töne in Hz: eintippen und mit Enter bestätigen, oder Pfeiltasten auf/ab und Mausrad (±5 Hz). Decoder, Wasserfall, Kreuz und Filter des Funkgeräts folgen ihnen |
| Filter (z. B. 250 Hz) | vom Funkgerät gelesene Breite; Klick = schmal / breit |
| Altre… (Weitere…) | öffnet Impostazioni › Radio, keyer e audio (Einstellungen › Funkgerät, Keyer und Audio) |

AFC, ATC, { }, Mark und Shift wirken sofort und werden gespeichert.

**Abstimmkreuz.** Wie das XY scope von MMTTY: Mark zeichnet eine waagerechte Ellipse (M), Space eine senkrechte (S). Bei richtiger Abstimmung stehen die beiden Ellipsen gerade und bilden ein Kreuz; neigen sie sich und werden kürzer, ist das Signal verstimmt; verschwindet eine, ist die Shift anders oder der betreffende Ton fehlt. Das Kreuz verwendet die eingestellten Töne, nicht die von der AFC nachgeführten: So sieht man, wie viel noch fehlt.

**Abstimmung des Funkgeräts.** Für alle, die das Funkgerät aus der Ferne bedienen und den Abstimmknopf nicht vor sich haben: **−** und **+** verstellen das Funkgerät um 1 kHz, 100 Hz oder 10 Hz (bei gedrückter Taste fortlaufend), das Mausrad über dem Bereich um 10 Hz (mit Shift 100 Hz); die Zeile RIT verschiebt nur den Empfang um 10 Hz, und ein Klick auf «RIT» setzt sie auf null. **Centra** (Zentrieren) verstellt das Funkgerät, bis das eingerastete RTTY-Signal auf den eingestellten Tönen liegt. In allen Betriebsarten funktioniert das Mausrad auch auf der Frequenz oben: Es ändert sich die Ziffer unter dem Mauszeiger. Während des Sendens wird das Funkgerät nicht verstellt. Ist der Bereich zu klein, erscheinen die Schaltflächen nicht, und es bleibt das Mausrad auf der Frequenz.

### Die drei Decoder

| Decoder | Was er ist |
|---|---|
| A | IonoTTY-Decoder mit dem Tonfilter **raised cosine** (−6 dB = Baud), wie bei 2Tone |
| B | IonoTTY-Decoder mit gleitender Summe, ATC und bayesscher Synchronisation; verträgt Flattern und Fading besser |
| C | **DeepRTTY**, neuronales Netz von e04: mit Abstand der beste bei 45,45 Bd und 170 Hz |

Decoder C arbeitet nur bei 45,45 Bd mit 170 Hz Shift. Läuft er nicht (anderer Shift) oder ist ein Ton ausgeblendet, wird bei gewähltem C der Decoder A angezeigt. Ist MASTER.SCP vorhanden, verwendet Decoder C sie zur Korrektur der Rufzeichen. Auf PCs ohne AVX2 und mit 1–2 Prozessoren arbeitet Decoder C im leichten Modus (Text etwa 4 s verzögert).

Messungen am Prüfstand (Dezember 2026, Zeichenfehler): Bei weißem Rauschen macht C bis −6 dB keine Fehler und bei −9 dB 2 %, während A und B selbst bei starkem Signal 4–14 % verlieren. Der einzige Fall, in dem A besser ist als C, ist ein CW-Träger 60 Hz neben dem Signal. Der Raised Cosine senkt den mittleren Fehler von A von 16,1 auf 15,4 %; bei B verschlechtert er ihn, deshalb ist er nur bei A aktiv.

### Der RTTY-Wasserfall

Frequenz horizontal. Oben das Spektrum (10 dB pro Teilung), darunter der Wasserfall mit der neuesten Zeile oben. Die orangefarbenen Linien sind Mark (durchgezogen) und Space (gestrichelt), mit einem Band von ±0,8 Baud; die grünen Dreiecke zeigen, wo die AFC dem Signal tatsächlich folgt (wenn eingerastet und der SNR mindestens 6 dB beträgt). Unter der Maus zeigen zwei gestrichelte Linien, wo Mark und Space beim Klick hinkommen, sowie die Frequenz in Hz. Unten rechts: AFC, SNR, REV bei invertiertem Signal, Breite.

**Breite.** Mit Soundkarte oder LAN-Audio umfasst das Fenster **600 Hz um das Paar** (Mausrad: 600, 500, 350 Hz): Das Funkgerät hat bereits gefiltert, RTTY-Filter sind schmal. Das ganze Band 0–3000 Hz wird mit einem SDR nützlich sein, das heute noch keine Empfangsquelle ist.

| Maus | Wirkung |
|---|---|
| Klick mittig zwischen den beiden Spuren | Abstimmung: Mark und Space verschieben sich um den angeklickten Punkt |
| Klick auf einen Ton (Mark oder Space) | **blendet** ihn **aus** (Stummschaltung wie bei 2Tone), nützlich bei QRM auf einem Ton: dekodiert wird auf dem anderen |
| erneuter Klick auf den ausgeblendeten Ton oder in die Mitte des Paars | der Ton wird wieder aufgenommen: wieder auf beiden |
| Rechtsklick | HAM-Töne: zurück zu Mark und Shift aus den Einstellungen |
| Mausrad | Breite (nach oben = schmaler) |
| Ctrl + Mausrad | Helligkeit |
| Shift + Mausrad | Kontrast |

Breite, Helligkeit und Kontrast werden gespeichert. Der ausgeblendete Ton erscheint grau verschleiert mit «✕» in der Beschriftung; die Stummschaltung gilt für die Decoder A und B.

### Repeat Match

Eine Idee von 2Tone (G3YYD). In einem Contest wiederholen sich Rufzeichen und Austausch («IC8TEM IC8TEM», «599 123 123»). Kommt ein Wort wieder, werden die Kopien kombiniert: bei A und B **Bit für Bit** (LLR der Bits), bei C **Zeichen für Zeichen** (Konfidenz des Netzes). Das kombinierte Wort erscheint **zwischen { }**, hellblau, am Ende des angezeigten Worts, wenn es sich von den unmittelbar zuvor empfangenen unterscheidet. Es zählen Wörter mit mindestens 3 Zeichen, gesucht unter den letzten 12.

### Anklickbarer Text, Ziffern und Buchstaben

| Maus auf dem Text | Wirkung |
|---|---|
| Klick auf ein Wort | ins Rufzeichenfeld |
| Strg + Klick auf ein Rufzeichen | in Wartestellung: nach dem laufenden QSO (siehe unten) |
| Shift + Klick | der ganze Austausch der Zeile (siehe unten); steht in der Zeile kein Austausch, das Wort in ein Feld des Austauschs |
| Klick auf eine Zahl, einen 6-stelligen Locator oder ein Wort nur aus den Buchstaben Q…P; mit bereits geschriebenem Rufzeichen auch auf ein Kürzel ohne Ziffern (KR, MA) | der ganze Austausch der Zeile, wie Shift + Klick |
| Ziehen | markiert; der Klick verwendet die Markierung |
| Rechtsklick auf ein Wort | Buchstaben ↔ Ziffern (z. B. «TOO» → «599», «QPQ» → «101»); erneut, zurück wie empfangen |

Mit Rechtsklick umgewandelte Wörter erscheinen orange.

**Text löschen.** In CW öffnet der **Rechtsklick** auf den Empfangenen Text, in RTTY der Rechtsklick abseits der Wörter, das Menü **Text löschen**.

**Wartende Rufzeichen.** Während Sie eine Station arbeiten, setzt **Strg + Klick** auf ein anderes Rufzeichen es in Wartestellung, in einer Zeile über dem Freitext, mit den Farben der Bandmap. Im RUN geht nach dem Loggen das nächste von selbst ins Feld; mit Enter (ESM) wird statt F3 eine einzige Meldung gesendet: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. Klick auf ein wartendes Rufzeichen: sofort ins Feld; Rechtsklick: entfernen. Bereits gearbeitete Stationen werden nicht aufgenommen; bei Wechsel der Betriebsart oder der Frequenz um mehr als 1 kHz wird die Zeile geleert.

**Austausch der ganzen Zeile.** Ein Klick auf den Austausch füllt alle Felder auf einmal und nimmt wiederholte Werte nur einmal: «599 123 123» → 599 und 123; «599 KR KR» → 599 und KR; «599 05 MA 05 MA» → 599, 05 und MA. Rufzeichen, TU, DE, BK und die anderen Dienstwörter werden übersprungen. Stimmen die Wiederholungen nicht überein («599 123 128»), kommt der wahrscheinlichste Wert ins Feld (der aus der Liste, dann der am häufigsten wiederholte, dann der, der der bereits von derselben Station empfangenen Nummer am nächsten ist), und unter den Feldern erscheint **«scambio incerto: Nr 123/128 — controlla»** (unsicherer Austausch: Nr 123/128 — prüfen), bis Sie die Felder ändern. Gilt in allen RTTY-Contests und in den anderen digitalen Betriebsarten.

**Verlorene Ziffern (verlorenes FIGS).** In RTTY kann eine Zahl als Buchstaben ankommen: Die zehn Buchstaben der oberen Reihe (Q W E R T Y U I O P) sind die Ziffern 1…0. Ein an ein numerisches Feld (RST, laufende Nummer, Zone…) übergebener Wert wird automatisch umgewandelt, aber nur, wenn das Ergebnis für dieses Feld plausibel ist (RST 5x9, CQ-Zone 1–40…). In alphabetischen Feldern und im Rufzeichen ändert sich nichts. Der Wert kommt in das erste leere Feld des Austauschs (oder eines mit 599/59), wobei das RST übersprungen wird.

### QTC im WAE in RTTY

Bei geöffneter QTC-Sitzung (Ctrl+Z) im Empfang füllen die Zeilen des empfangenen Textes die Tabelle von selbst, ob mit Leerzeichen (`0000 IC8TEM 999`), mit Bindestrichen (`0000-IC8TEM-999`) oder mit Schrägstrichen; der Kopf `QTC 43/8` füllt die Serie aus.

Die Zeilen sucht ein kleines **neuronales Netz**, das auf dem PC läuft, ohne Internet: Es erkennt Uhrzeit, Rufzeichen und Nummer auch dann, wenn ein Zeichen verstümmelt ist oder anderer Text drumherum steht. Zeilen, bei denen es sicher ist, werden grün, die anderen **gelb**: Sehen Sie sich den Text an und bestätigen Sie dann mit **OK** oder fordern Sie **AGN** an. Kommt dieselbe Zeile zweimal unterschiedlich an, bleibt sie gelb, bis beide Kopien übereinstimmen.

> ⚠ Achtung: Bei vielen Empfangsfehlern kann auch eine grüne Zeile falsch sein: Ein Zeichen, das sich in ein anderes mögliches verwandelt hat (DL5JS → DL6JS), ist dem Text nicht anzusehen. Im Zweifel AGN anfordern. Das Netz ist mit am Computer erzeugtem RTTY-Text trainiert, nicht mit Aufnahmen vom Band.

## 9. SSB, Sprachnachrichten und QTC

### Sprachnachrichten wie bei WavPTT

In SSB, FM und AM spielen die Tasten F1–F12 je eine WAV-Datei ab, bei gedrückter PTT. Eine während der Sendung gedrückte Taste kommt **in die Warteschlange**: 50 ms Pause, und die PTT bleibt gedrückt. **Esc** bricht ab und leert die Warteschlange.

In **Impostazioni › Macro e messaggi vocali…** (Einstellungen › Makros und Sprachnachrichten…), Abschnitt Fonia (Fonie):

| Feld | Funktion |
|---|---|
| Volume (Lautstärke) | logarithmisch: 0 = Stille, 1 ≈ die Datei unverändert (Standard), 50 ≈ ×32, 100 = ×1000; Spitzen über dem Maximum werden begrenzt |
| Filtro (Filter) | keiner, 300–2700 Hz (Standard), 500–2400 Hz, 500–2100 Hz: Butterworth-Bandpass 4. Ordnung, nach dem Kompressor |
| Compressore (Kompressor) | Spento (Aus), 3 (Standard) … 13 dB: 2:1, die stärksten Spitzen sinken um so viele dB, dann ebenso viele dB Aufholverstärkung |
| Ritardo PTT → voce (ms) (Verzögerung PTT → Sprache (ms)) | Wartezeit zwischen dem Drücken der PTT und dem Beginn der Nachricht, 0–300 (Standard 100) |

Für jede Taste eine Zeile **SSB F1…F12**:

| Element | Funktion |
|---|---|
| Etichetta (Beschriftung) | der Text auf der Schaltfläche |
| Testo (Text) | Gedächtnisstütze, was die Nachricht sagt |
| File WAV (WAV-Datei) | die Datei; mit **…** wählen Sie sie, und sie wird in den Ordner `WAV` des Profils kopiert |
| ▶ | Probehören über die Standard-Soundkarte, ohne PTT, mit der gewählten Lautstärke, dem Filter und dem Kompressor |
| ■ | stoppt das Probehören |
| composta (zusammengesetzt) | nach der Datei das Rufzeichen, Buchstabe für Buchstabe gesprochen |
| loggen | die Taste loggt auch das QSO, wie `{LOG}`; gilt auch ohne WAV-Datei, wenn Sie den Gruß selbst sprechen |

**Zusammengesetzte Sprache.** Legen Sie in den Ordner `voce` des Profils (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella** (Einstellungen › Makros und Sprachnachrichten… › Zusammengesetzte Sprache › Ordner öffnen)) eine Aufnahme pro Buchstabe und Ziffer: `a.wav` … `z.wav`, `0.wav` … `9.wav` und `stroke.wav` für den Schrägstrich «/». Eine mit «composta» markierte Nachricht spricht das Rufzeichen im Feld mit diesen Aufnahmen.

> ℹ Hinweis: Unter Linux und macOS unterscheiden Dateinamen Groß- und Kleinschreibung: Verwenden Sie Kleinbuchstaben (`a.wav`).

**TCI.** Mit **Audio e PTT via TCI** (Audio und PTT über TCI) (Kapitel 10) gehen die Nachrichten über TCI an das Funkgerät SunSDR/ExpertSDR, PTT eingeschlossen, statt über die Soundkarte.

Die F-Schaltfläche zeigt während der Sendung unten rechts `▶ Fn etichetta` (Beschriftung). Fehlt die Datei, meldet es das Programm.

### QSO-Rekorder

Unter **Einstellungen › Funkgerät, Keyer und Audio… › Audio** speichert der **QSO-Rekorder** ein Stück Audio für jedes QSO: standardmäßig von 10 Sekunden vor bis 15 Sekunden nach dem Loggen. Er ist aus, bis Sie ihn einschalten. Er nimmt das Audio vom im selben Abschnitt gewählten Eingang oder, bei Netzwerk-Funkgeräten, aus dem Netzwerk.

Die WAV-Dateien liegen in einem Ordner neben dem Log, etwa 0,4 MB pro QSO. Über dem Höchstspeicher (standardmäßig 2 GB pro Log) werden die ältesten gelöscht. Zum Nachhören: Rechtsklick auf das QSO im Log, **▶ Dieses QSO nachhören**. Die Wiedergabe geht an den PC-Kopfhörer, nie ans Funkgerät, und stoppt, wenn Sie senden.

### Rauschunterdrückung im Empfang (RNNoise)

> **WICHTIG — gehört wird am PC, nicht am Funkgerät.** Das bereinigte Audio kommt **nur aus den am PC angeschlossenen Kopfhörern oder Lautsprechern** (der Ausgang, der unter **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Einstellungen › Funkgerät, Keyer und Audio › Audio › Ausgang zum Hören) gewählt ist). Lautsprecher und Kopfhörerbuchse **des Funkgeräts** liefern weiter das Originalaudio mit dem ganzen Rauschen: Das Programm kann das nicht ändern. Drehen Sie die Lautstärke des Funkgeräts herunter (oder stecken Sie die Kopfhörer am PC an), sonst hören Sie beide Audios zusammen, um einige zehn Millisekunden versetzt. Beim ersten Einschalten erinnert das Programm mit einem Hinweis daran.

In SSB, AM und FM kann das Programm das Empfangsaudio mit **RNNoise** bereinigen, einem kleinen neuronalen Netz, das Rauschen aus Sprache entfernt (Xiph.Org, BSD-Lizenz). Es ist eine Testfunktion, **standardmäßig aus**.

Der Weg ist: Audio vom Funkgerät (derselbe **Ingresso (dalla radio)** (Eingang (vom Funkgerät)) wie für die Decoder oder das Netzwerk-Audio des Funkgeräts mit **Audio dalla rete** (Audio aus dem Netzwerk)) → 48 kHz → RNNoise in Stücken zu 10 ms → Mischung mit dem Original → **Uscita per l'ascolto** (Ausgang zum Hören) des PCs.

| Kästchen (Impostazioni › Radio, keyer e audio › Audio) | Standard | Funktion |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Rauschunterdrückung in SSB (neuronales Netz RNNoise)) | aus | schaltet das bereinigte Hören über die PC-Kopfhörer ein |
| Uscita per l'ascolto (cuffie del PC) (Ausgang zum Hören (PC-Kopfhörer)) | Standard | die Soundkarte oder die Kopfhörer des PCs; **nicht** die mit dem Funkgerät verbundene Soundkarte (die dient zum Senden) |
| Miscela (% di audio ripulito) (Mischung (% bereinigtes Audio)) | 70 | 100 = nur bereinigtes Audio; 70 = 70 % bereinigt und 30 % Original; 0 = nur Original |
| Riserva audio (ms) (Audioreserve (ms)) | 30 | Puffer zwischen Eingang und Ausgang: höher = weniger Aussetzer, aber mehr Verzögerung (mit Netzwerk-Audio des Funkgeräts mindestens 60) |

**Ctrl+Shift+N** (oder ein Klick auf `NR` in der unteren Leiste, oder **Visualizza › Riduzione del rumore in SSB** (Ansicht › Rauschunterdrückung in SSB)) schaltet sie ein und aus.

**Nur in Fonie.** In CW, RTTY und den digitalen Betriebsarten geht das Audio **unverändert** durch: Das Netz hält feste Töne für Rauschen und entfernt sie (in den Tests zwischen 0 und −50 dB je nach Pegel, also unvorhersehbar). Die PC-Kopfhörer spielen trotzdem weiter.

> ℹ Hinweis: Die Eingangs-Soundkarte bleibt auch für die CW- und RTTY-Decoder geöffnet: Windows und macOS erlauben das immer; unter Linux braucht es PulseAudio oder PipeWire (oder das ALSA-Gerät «default» mit dsnoop), sonst kann einer der beiden sie nicht öffnen, und das Programm meldet es.

**Was zu erwarten ist** (Messungen mit synthetischer Sprache, gefiltert auf 300–2700 Hz, und Rauschen im selben Band):

| Signal/Rauschen | Mischung 70 % | Mischung 100 % |
|---|---|---|
| 20 dB | Rauschen zwischen den Wörtern −9 dB, Sprache unverändert | Rauschen −16 dB, Sprache unverändert, einige Artefakte |
| 10 dB | Rauschen −10 dB, Sprache −2 dB, Verständlichkeit unverändert | Rauschen −26 dB, Sprache −2 dB, Verständlichkeit etwas geringer |
| 5 dB | Rauschen −10 dB, Sprache −4 dB | Sprache −6 dB: Wortteile gehen verloren |
| 0 dB | kein Vorteil | entfernt auch die Sprache (−14 dB) |

In der Praxis: Bei **starken und mittleren** Signalen ist das Zuhören viel entspannter (das Rauschen zwischen den Wörtern verschwindet); bei Signalen **an der Grenze** die Mischung verringern oder ausschalten, weil das Netz auch schwache Sprache entfernen kann. Deshalb ist die Standardmischung 70 %.

**Verzögerung und CPU.** Etwa 60–70 ms vom Eingang bis zu den Kopfhörern (10 ms Soundkarte, 20 ms Netz, die Reserve, 10 ms Ausgang). RNNoise braucht etwa 1–2 % eines Kerns (0,12 ms je 10 ms Audio auf einem Xeon mit 2,3 GHz) und weniger als 1 MB Speicher. In der unteren Leiste zeigt `NR 1,2 %` die verwendete CPU; mit der Maus darüber sieht man Verzögerung, Spitze, Sprachwahrscheinlichkeit und Audioaussetzer (bei einem Fehler auch in der Diagnosedatei).

**Warum das Modell von 2018.** Das neueste RNNoise-Modell (2025) entfernt SSB-Sprache, wenn die Tiefen unter 250–300 Hz abgeschnitten sind, wie es jedes SSB-Filter tut (−20 dB auch bei sauberer Sprache); das von 2018 (RNNoise 0.1.1) lässt sie unberührt. Details in `native/rnnoise/README.md`.

### QTC (WAE)

In WAE-Contests wird die **QTC-Sitzung** mit **Ctrl+Z** geöffnet; solange sie geschlossen ist, ist ihr Bereich nicht zu sehen. Jedes Ctrl+Z wechselt zum nächsten Zustand: **Empfang**, **Senden**, geschlossen. Richtungen, die die Ausschreibung nicht erlaubt, werden übersprungen: In CW und SSB hat ein Europäer nur den Empfang, wer außerhalb Europas ist, nur das Senden. Für die Maus gibt es neben den Feldern die beiden Knöpfe **Ricevi QTC** (QTC empfangen) und **Trasmetti QTC** (QTC senden), nur in WAE-Contests; der aktive ist grün, ein weiterer Klick schließt die Sitzung.

Die Station, von der Sie empfangen oder an die Sie senden, ist die im Feld **Nominativo** (Rufzeichen) unten links.

**Die Serie.** `QTC 43/8` bedeutet: Serie Nummer 43 mit 8 QTCs. Die erste Zahl zählt die Serien ab 1 aufwärts und wird vom Sender vergeben; mit den laufenden Nummern der QSOs hat sie nichts zu tun. Beim Senden setzt sie das Programm, beim Empfang tragen Sie sie ein (oder das Programm liest sie aus dem RTTY-Text).

**Die Farben.** Jedes Feld ist rot, wenn etwas fehlt, gelb, wenn etwas nicht stimmt oder zu prüfen ist, **grün, wenn die Angabe plausibel ist**: Uhrzeit zwischen 0000 und 2359, plausibles Rufzeichen, Nummer mit 1 bis 4 Ziffern. Grün heißt «so geschrieben möglich», nicht «richtig aufgenommen»: Eine 5, die als 6 gehört wurde, bleibt grün. Beim Empfang bleibt ein Rufzeichen, das weder in MASTER.SCP noch im Log steht, gelb; ist es richtig, wird die Zeile trotzdem gespeichert.

**Empfangen**

| Knopf | Funktion |
|---|---|
| Pronto (Bereit) | meldet, dass Sie empfangsbereit sind (`QRV`) |
| Intest. AGN (Kopf AGN) | fordert den Kopf erneut an, also Serie und Anzahl der QTCs |
| AGN 1 … AGN 10 | fordert diese Zeile erneut an; kommt sie wieder, ersetzt sie die vorherige |
| AGN mancanti (Fehlende AGN) | fordert alle fehlenden oder gelben Zeilen zusammen an; mit den Nummern links wählen Sie selbst, welche |
| Tutto AGN (Alles AGN) | fordert die ganze Serie erneut an |
| Roger | bestätigt die Zeile; in CW und SSB geht es mit Enter auf der Nummer von selbst hinaus |
| OK | in RTTY: Die gelbe Zeile ist so in Ordnung |
| Salva (Speichern) | übernimmt die QTCs ins Log |

In **CW** und **SSB** tippen Sie die diktierte Zeile und drücken **Enter** auf der Nummer: Das Roger geht hinaus (in CW nur `R`), und der Cursor springt in die nächste Zeile. In SSB sprechen Sie das Roger selbst, oder eine WAV-Datei übernimmt das, die Sie mit Rechtsklick auf den Knopf wählen. In **RTTY** füllen sich die Zeilen von selbst aus dem empfangenen Text (siehe das RTTY-Kapitel).

**Senden.** Beim Öffnen sind die Zeilen schon vorbereitet, mit den ältesten noch nicht übermittelten QSOs: höchstens 10 pro Station, nie die QSOs mit der Station selbst.

| Knopf | Funktion |
|---|---|
| Pronto? (Bereit?) | fragt, ob die Gegenstation bereit ist (`QRV QTC?`, in RTTY `R U QRV BK`) |
| Manda intest. (Kopf senden) | sendet oder wiederholt den Kopf |
| Manda 1 … Manda 10 (Sende 1 … Sende 10) | sendet oder wiederholt diese Zeile; ✓ = schon gesendet |
| Manda tutto (Alles senden) | nur RTTY: Kopf, alle Zeilen und die Bitte um Bestätigung |
| Manda scelte (Auswahl senden) | wiederholt die mit den Nummern links gewählten Zeilen |
| Prepara dal log (Aus dem Log vorbereiten) | stellt die Serie neu zusammen |
| Salva (Speichern) | übernimmt die QTCs ins Log |

In CW und SSB geht es Zeile für Zeile: Enter sendet die Zeile und springt zur nächsten, Sie warten das Roger ab. In SSB lesen Sie selbst vor; haben Sie die WAV-Dateien der Buchstaben und Ziffern, übernimmt das das Programm.

In RTTY geht jedes QTC **in einer eigenen Zeile** hinaus:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Speichern.** Erst mit «Salva» kommen die QTCs ins Log und die Punktzahl steigt: 1 Punkt pro QTC, für beide Seiten. Vorher werden Rufzeichen, Serie, Uhrzeiten, Nummern, Dubletten und die Grenze von 10 pro Station geprüft. Sind es weniger Zeilen als angekündigt, warnt das Programm; drücken Sie noch einmal «Salva», um die aufgenommenen zu behalten. Im Cabrillo erscheinen sie als Zeilen `QTC:`.

Die Texte für Roger, AGN, Bereitschaft und Abschluss ändert man mit Rechtsklick auf den jeweiligen Knopf.

**QTCs im Log.** Jedes QTC hat eine eigene Zeile im Log, in zeitlicher Reihenfolge und in einer anderen Farbe: In der Spalte Modo (Betriebsart) steht «RQTC» (empfangen) oder «SQTC» (gesendet), wie in N1MM, in Nominativo (Rufzeichen) die Station, mit der Sie es ausgetauscht haben, in den Spalten des Austauschs die Serie, die Uhrzeit, das Rufzeichen und die Nummer, am Ende «QTC ricevuto» (QTC empfangen) oder «QTC mandato» (QTC gesendet). Doppelklick oder Rechtsklick, um es zu korrigieren, Entf, um es zu löschen; Ctrl+Shift+Z macht die Änderung rückgängig.

**QTC-Fenster (Alt+Q).** Öffnet ein eigenes Fenster für das Rufzeichen im Feld oder, wenn es leer ist, für das letzte QSO. Als Europäer öffnet es sich in **Ricezione** (Empfang): Die Serie hat schon die Zahl der möglichen Zeilen (z. B. «/10» oder «/3», wenn Sie schon 7 empfangen haben) und den Cursor auf der Seriennummer, die der Sender vorgibt; Zeilen über der Grenze von 10 QTCs pro Station sind gesperrt. In CW und SSB tippen Sie die diktierten Zeilen (Enter auf der Nummer = nächste Zeile); in RTTY klicken Sie auf die Zeilen des empfangenen Textes oder fügen sie in das Feld «Riga» (Zeile) ein. **Ctrl+Enter** loggt die Serie. Von außerhalb Europas (oder wenn Sie «Invio» (Senden) wählen) bereitet das Fenster die nächste Serie aus der **Warteschlange** der noch nicht übermittelten QSOs vor: höchstens 10, nie die QSOs der Station selbst, innerhalb der mit ihr verbleibenden QTCs, mit der Seriennummer nach der zuletzt gesendeten; **Trasmetti serie** (Serie senden) sendet sie (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Als übermittelt markieren) loggt sie und bereitet die nächste vor.

**Erinnerung.** Nach einem QSO mit einer Station, die Ihnen noch QTCs geben kann, erscheint «QTC? 3 ancora possibili con W1AW» (QTC? noch 3 möglich mit W1AW); **Shift+Alt+Q** sendet «QTC?» in CW oder RTTY (in Fonie fragt man mündlich). Beim Eingeben eines Rufzeichens sagt die Zeile unter den Feldern «QTC: 7 ricevuti, 3 ancora possibili» (QTC: 7 empfangen, noch 3 möglich).

**Richtung der QTCs.** CW und SSB: nur von Nichteuropäern zu Europäern. RTTY: Die DARC-Ausschreibung (§12) sagt «Only QTC traffic must be performed between different continents», also zwischen Stationen verschiedener Kontinente; für einen Europäer ist das dasselbe wie «nur mit dem Rest der Welt». Ein Europäer kann sie in RTTY also mit der ganzen Welt außerhalb Europas austauschen, die Ausschreibung erlaubt aber zum Beispiel auch Japan–USA: Das Programm folgt der Ausschreibung.

**Gewicht der Multiplikatoren.** Im WAE zählt ein neues Land ×4 auf 80 m, ×3 auf 40 m und ×2 auf 20, 15 und 10 m: Die Zeile unter den Feldern und die Bandmap zeigen es («+4 molt.» (+4 Mult.)). Für Europäer zählen W, VE, VK, ZL, ZS, JA, BY, PY und das asiatische Russland nach Rufzeichengebiet: ein Portabelrufzeichen K1ABC/6 zählt für das Gebiet nach dem Schrägstrich (W6).

## 10. Funkgerät, PTT, TUNE, Netzwerk-Funkgeräte, Endstufen, Rotoren

Alles wird in **Impostazioni › Radio, keyer e audio…** (Einstellungen › Funkgerät, Keyer und Audio…) eingestellt; mit OK startet die Verbindung sofort neu. Jedes Feld ist in Kapitel 15 beschrieben.

### Verbindung zum Funkgerät

| Verbindung | Verwendung |
|---|---|
| nessuna radio (kein Funkgerät) | Frequenz und Betriebsart werden von Hand geändert |
| porta COM / USB (Hamlib) (COM / USB-Port) | Hamlib in YA-CONTEST. Mit **Porta condivisa** (Gemeinsamer Port) öffnet YA-CONTEST den Port, und Hamlib läuft über eine interne Brücke: CAT, PTT, CW und FSK können auf demselben Port liegen (z. B. IC-7300) |
| Icom in rete LAN (Icom im LAN) | Protokoll von RS-BA1, wie wfview: YA-CONTEST übernimmt den UDP-Login, und Hamlib spricht CI-V über die lokale Brücke |
| Kenwood TS-890 / TS-990 in rete LAN (im LAN) | KNS: YA-CONTEST übernimmt den Login, und Hamlib spricht CAT über die lokale Brücke |
| rigctld esterno (externes rigctld) | der Hamlib-Daemon unter der eingegebenen Adresse (Standard 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (Remote-Server) | das Funkgerät der Station über einen IP-TRX-CTRL-Server neben dem Funkgerät: CAT, PTT, CW und Audio verschlüsselt im Netzwerk (siehe «Remote-Station mit IP-TRX-CTRL») |

Die Liste der Funkgeräte kommt aus der geladenen Hamlib-Bibliothek (sonst aus `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache oben, dann die anderen Hersteller. Zum Suchen die ersten Buchstaben eingeben. Die Zahl in Klammern ist das Hamlib-Modell.

Antwortet das Funkgerät nicht, versucht das Programm es selbstständig erneut. Die gelesene Frequenz erscheint in der Leiste; die Betriebsart des Funkgeräts ändert die Betriebsart des Programms (in einem reinen FT8/FT4-Contest oder bei aktivem WSJT-X gilt DATA/USB als FT8/FT4). Das Programm merkt sich die letzte Frequenz auf jedem Band und in jeder Betriebsart.

**RIT.** Ctrl+Bild↑ / Ctrl+Bild↓: RIT ±100 Hz (bis ±9900 Hz), angezeigt im Status des Funkgeräts.

**Eigenes Filter für jede Betriebsart.** Wenn die Betriebsart wechselt, im Programm oder am Funkgerät, schickt YA-CONTEST dem Funkgerät die Filterbreite dieser Betriebsart: standardmäßig 600 Hz in CW, 250 Hz in RTTY, 2400 Hz in SSB. **Ctrl+Shift+F** (oder ein Klick auf «Filtro … Hz» (Filter … Hz) in der unteren Leiste) schaltet zwischen schmal und breit um; änderst du das Filter am Funkgerät, bleibt deine Wahl bis zum nächsten Wechsel der Betriebsart erhalten. Jedes Funkgerät hat seine eigenen Breiten: Wählt es eine schmalere als verlangt, versucht das Programm die nächstgrößere. Beim Senden wird das Filter nicht angetastet; in AM und FM bleibt das des Funkgeräts. Das funktioniert mit Hamlib (Kabel und Netzwerk), rigctld und IP-TRX-CTRL, sofern das Funkgerät es zulässt.

**RTTY-Filter und Töne.** Bei FSK (Funkgerät in Betriebsart RTTY) zentriert das Funkgerät das Filter selbst auf sein eigenes Mark. Bei AFSK steht das Funkgerät auf LSB-Data, und sein Filter ist auf 1500 Hz zentriert: Mit Mark 2125 würde ein 250-Hz-Filter die Töne abschneiden, deshalb fordert das Programm die Breite an, die sie einschließt (1700 Hz). Um bei AFSK wirklich 250 Hz zu haben, verwende Mark **1415** mit Shift 170: Dann liegen die Töne in der Mitte des Filters.

### Netzwerk-Funkgeräte mit LAN-Audio

Für Icom und Kenwood im Netzwerk geben Sie IP-Adresse, Port (0 = Standard: Icom 50001, Kenwood 60000), Benutzer und Passwort des Funkgeräts ein. Mit **Audio dalla rete** (Audio über das Netzwerk) laufen Empfang (CW, RTTY, Wasserfall) und das Senden von AFSK, Sprachnachrichten und TUNE über LAN, ohne Soundkarte. Icom: Audiostream des Funkgeräts (Port 50003). Kenwood: KNS-VoIP (UDP-Port 60001; im Menü des Funkgeräts muss die Modulationsquelle auf LAN stehen).

> ⚠ Achtung: Das Netzwerk-Audio ist noch zu erproben: Die Formate stammen aus wfview und open890. Beim Kenwood weist das Funkgerät die Verbindung ab, wenn ein anderes Programm (ARCP-890) mit ihm verbunden ist.

**Wie in IP-TRX-CTRL.** Die direkte Verbindung zu Funkgeräten im Netzwerk nutzt einige Lösungen aus IP-TRX-CTRL (von IC8TEM):
- Icom: Die Anforderung der Streams enthält immer die vollständige Kennung des Funkgeräts (16 Byte), wie IP-TRX-CTRL und MSHV-IC8TEM: Das IC-7300MK2 braucht sie;
- Icom: Audio wird nie mit 24 kHz angefordert (die Geräte akzeptieren diese Kombination, senden dann aber kein Audio): Es werden 16 oder 48 kHz verwendet;
- Icom: Das **Scope des Funkgeräts** (CI-V-Befehl 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) kommt über den CI-V-Netzwerkstream und wird zum Panadapter: Unter **Impostazioni › Radio › Panadapter › Sorgente** (Einstellungen › Funkgerät › Panadapter › Quelle) «Spettro della radio» (Spektrum des Funkgeräts) wählen. Die Scope-Zeilen erreichen Hamlib nicht. Hört das Funkgerät auf, sie zu senden (Änderungen in den Scope-Einstellungen), schaltet das Programm sie nach 5 Sekunden wieder ein;
- Kenwood TS-890S: Das Audio zum Funkgerät startet abgeschwächt (0,09, Messung von open890rc, übernommen von IP-TRX-CTRL), weil das Funkgerät den Vollausschlag lange vor vollem PCM erreicht. Beim ersten Mal die ALC prüfen.

### Remote-Station mit IP-TRX-CTRL

Mit **IP-TRX-CTRL** (Programm von IC8TEM) arbeitet ein PC neben dem Funkgerät als **Server**: Er steuert das Funkgerät (Hamlib, Icom oder Kenwood im Netzwerk, TCI) und sendet dessen Audio. Mit der Verbindung **IP-TRX-CTRL (server remoto)** (Remote-Server) ersetzt YA-CONTEST den grafischen Client von IP-TRX-CTRL: Es spricht direkt dessen Protokoll, daher **sind keine virtuellen seriellen Ports nötig** und keine Programme dazwischen. Der Logger läuft auf dem PC des Operators, das Funkgerät steht zu Hause oder im Club.

**Was übertragen wird.**
- **CAT**: Frequenz, Betriebsart, Split (VFO B). Die Frequenz des entfernten Funkgeräts ist die normale Frequenz des Programms: Bandmap, Log, Cluster, UDP-RadioInfo an die Banddecoder folgen dem entfernten Funkgerät.
- **PTT**: aus dem Programm (Makros, Sprachnachrichten, TUNE, PTT von Hand); YA-CONTEST erneuert ihn alle 250 ms, und der Server nimmt ihn nach 1 Sekunde ohne Erneuerung selbst weg (Verbindung beim Senden abgerissen). Die PTT-Methode des PCs (DTR/RTS, VOX) zählt hier nicht: Der PTT läuft immer über den Server.
- **CW**: Makros und getippter Text gehen als Text hinaus, mit der Geschwindigkeit von YA-CONTEST. Der Server sendet ihn mit der dort gewählten Methode (Keyer des Funkgeräts über CAT oder Taste an DTR/RTS): YA-CONTEST muss das nicht wissen. In der unteren Leiste (Tooltip von «Remoto…») und in den Einstellungen steht, wie der Server arbeitet, zum Beispiel «PTT CAT · CW via CAT».
- **Kopfhörer-Audio**: Der Empfang kommt komprimiert an (Opus, 16 kbit/s, 8 kHz) und geht an die CW- und RTTY-Decoder, an den Wasserfall und an die **am PC angeschlossenen Kopfhörer** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC (Einstellungen › Funkgerät › IP-TRX-CTRL › Kopfhörer des PCs)). Mit eingeschalteter Rauschunterdrückung (Ctrl+Shift+N) läuft er in SSB, AM und FM durch RNNoise.
- **Mikrofon und Nachrichten**: In SSB, AM und FM geht während des PTT das Mikrofon des PCs zum Funkgerät; Sprachnachrichten (WAV), AFSK und TUNE laufen über das Netzwerk-Audio und haben Vorrang vor dem Mikrofon.
- **Panadapter** (Breitband-Stream, optional): das Spektrum des Funkgeräts, wenn der Server es liefert (am Server: Einstellungen › Panadapter). Quelle des Panadapters: «Spettro della radio» (Spektrum des Funkgeräts).

> ⚠ Wichtig: Das Audio des entfernten Funkgeräts hört man nur über die Kopfhörer oder Lautsprecher, die **am PC angeschlossen** sind. Das Funkgerät ist weit weg: Seine Kopfhörerbuchse und sein Lautsprecher sind an der Station.

**Bedienung des entfernten Funkgeräts.** In der Leiste unter der Funkgeräteleiste gibt es, solange der Server verbunden ist:
- **ATU**: Antennentuner des Funkgeräts, eingeschaltet oder überbrückt (Server 0.6.3 oder neuer; ausgegraut, wenn das Funkgerät ihn nicht meldet);
- **FIL**: die tatsächliche Filterbreite des Funkgeräts; Klick zum Ändern;
- **SWR-Sperre aufheben**: erscheint, wenn der Server das Senden wegen hohem SWR gestoppt hat. Antenne prüfen, dann die Sperre aufheben.

Wenn der Tuner verfügbar ist, startet die Schaltfläche **TUNE** das Abstimmen des entfernten Funkgeräts. Mit dem Server **0.6.3** kann das Abstimmen das Senden einige Minuten sperren: Aktualisieren Sie den Server auf 0.6.4. Die Rotoren der Remote-Station stehen im Abschnitt «Rotoren» (Server 0.6.5 oder neuer).

**Kein QSY beim Senden.** Während gesendet wird (PTT des Programms oder Funkgerät laut Server auf Sendung), lassen sich Frequenz, Betriebsart und Split nicht ändern: Das Programm meldet es mit einem Hinweis. Auch der Server lehnt es ab (Option «keine Frequenzwechsel beim Senden» von IP-TRX-CTRL).

**Den Server vorbereiten (einmalig).**
1. Auf dem PC am Funkgerät IP-TRX-CTRL installieren (Version 0.3.6 oder neuer; getestet mit 0.5.4) und als **Server** mit Funkgerät und Audio einrichten.
2. Unter **Impostazioni › PORTE APERTE SUL ROUTER** (Einstellungen › OFFENE PORTS AM ROUTER) zwei feste Ports wählen, **Controllo** (Steuerung, TCP) und **Audio** (TCP und UDP), und **Usa queste porte** (Diese Ports verwenden) drücken. Ohne feste Ports wählt der Server bei jedem Start neue, und YA-CONTEST würde sie nicht kennen.
3. Von außerhalb: die beiden Ports am Router der Station auf den Server-PC weiterleiten (oder ein VPN verwenden). Im lokalen Netz ist nichts nötig.

**YA-CONTEST verbinden.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Einstellungen › Funkgerät, Keyer und Audio › Verbindung): «IP-TRX-CTRL (server remoto)».
2. Reiter **IP-TRX-CTRL**: Adresse des Servers (IP, Name oder VPN-Adresse), Steuerport und Audioport.
3. **Abbinamento** (Kopplung), nur einmal: Auf dem Server «Abbina un nuovo client» (Neuen Client koppeln) öffnen und in YA-CONTEST die **10-stellige Nummer** eingeben (gilt 10 Minuten), dann **Abbina** (Koppeln). Alternativ der **feste 12-stellige Code** des Servers, wenn er aktiv ist (so gekoppelte Clients starten meist im **Nur-Hören-Modus**: Sie werden am Server freigeschaltet). Den angezeigten Fingerabdruck (z. B. «BA7E 5C3B AB82 5F24») mit dem des Servers vergleichen, dann **OK**.
4. Kopfhörer und Mikrofon des PCs und den **Flusso a banda larga** (Breitband-Stream) wählen.

Die automatische Suche des Servers über MQTT-Broker, das Durchprobieren der Ports und das UPnP des grafischen Clients von IP-TRX-CTRL gibt es in YA-CONTEST nicht: Adresse und Ports werden von Hand eingetragen.

**Breitband-Stream: Automatico / Sempre / Mai (Automatisch / Immer / Nie).** Befehle und Kopfhörer-Audio laufen immer; der Panadapter (und ein etwas besseres Audio zum Funkgerät, Opus 24 statt 16 kbit/s) nur, wenn die Leitung es verkraftet.
- **Automatico** (Automatisch, empfohlen): Alle 2 Sekunden misst das Programm Verzögerung (Ping), Jitter und Verlust des Audios und wie viel vom erwarteten Audio ankommt. Übersteigt bei zwei Messungen hintereinander der Verlust 3 %, der Jitter 40 ms, die Verzögerung 400 ms oder kommt weniger als 85 % des Audios an, wird das Breitband **ausgesetzt**: Es bleiben nur Befehle und Kopfhörer-Audio. Es kehrt nach 10 Sekunden guter Leitung zurück (Verlust unter 1 %, Jitter unter 20 ms, Verzögerung unter 250 ms); jede neue Aussetzung verdoppelt die Wartezeit (bis 2 Minuten), damit der Panadapter nicht ständig kommt und geht. Es sind dieselben Schwellen wie in IP-TRX-CTRL 0.6.0.
- **Sempre** (Immer): Der Panadapter läuft auch bei schlechter Leitung (er kann dem Audio Bandbreite nehmen).
- **Mai** (Nie): nur Befehle und Kopfhörer-Audio (langsame, volumenbegrenzte Mobilfunkleitungen).

In der **unteren Leiste** erscheint «Remoto: banda larga» (Remote: Breitband) oder «Remoto: solo comandi e audio» (Remote: nur Befehle und Audio, hervorgehoben), mit den Messwerten im Tooltip; im Panadapter steht, bis das Spektrum ankommt, der Grund («banda larga sospesa, collegamento instabile» (Breitband ausgesetzt, Verbindung instabil)).

**Andere Clients.** Ein IP-TRX-CTRL-Server lässt immer nur einen Operator senden. Ist schon jemand da, erhält YA-CONTEST «server occupato» (Server belegt) und versucht es alle 30 Sekunden selbst erneut, oder es geht in den **Nur-Hören-Modus** (Audio und Funkgerät, kein Senden). Sendet der lokale Operator am Funkgerät, sperrt der Server das Senden aus der Ferne für einige Minuten und meldet es.

**Sicherheit.**
- Der gesamte Verkehr (Befehle, Audio, Spektrum) ist mit **AES-256-GCM** verschlüsselt; jede Sitzung hat neue Schlüssel (ECDH-P-256-Austausch, authentifiziert mit dem Kopplungsschlüssel: Wer den Schlüssel stiehlt, könnte früher aufgezeichnete Sitzungen nicht entschlüsseln).
- Der **Kopplungsschlüssel** liegt in den Einstellungen von YA-CONTEST (impostazioni.json) wie die Passwörter der Funkgeräte und Dienste: Diese Datei nicht an andere weitergeben. Zugang entziehen: am Server «togli l'accesso» (Zugang entziehen) für diesen Client, in YA-CONTEST «Dimentica» (Vergessen).
- Nummern und Schlüssel kommen nie in die Protokolldateien: In `diagnosi/remoto.log` stehen nur Zustände und Messwerte der Leitung.
- Der **feste Code** des Servers ist bequem, aber weniger sicher als die befristete Nummer: Nur an vertrauenswürdige Personen weitergeben. Der Server setzt die Kopplung nach zu vielen falschen Codes aus.
- Die im Internet offenen Ports des Servers nehmen nur gekoppelte Clients an; mit einem VPN muss man sie nicht öffnen.
- Über CW und PTT entscheidet immer der Server: maximale Sendezeit, SWR-Schutz (Senden bei hohem SWR gesperrt, Freigabe am Server), Vorrang des lokalen Operators.

### SDRplay beim CW-Empfang und Diversity

Wie in NBMODES-IC8TEM kann ein SDRplay-Empfänger (RSP1A, RSPdx, RSPduo…) das Funkgerät beim CW-Empfang unterstützen. Dazu wird die SDRplay-API benötigt, die von der SDRplay-Website installiert wird: sie ist nicht in YA-CONTEST enthalten. Eingeschaltet wird er unter **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Einstellungen › Funkgerät, Keyer und Audio… › SDRplay beim CW-Empfang), bei eingeschaltetem CW-Decoder.

- Das SDR folgt der Frequenz des Funkgeräts von selbst. Seine Mitte liegt 25 kHz neben dem Signal, damit die Störung in der Mitte es nicht überdeckt.
- **LO lock** (standardmäßig an, wie die Schaltfläche LO LOCK in SDRuno): die Mitte (LO) des SDR bleibt stehen und nur der Kanal verschiebt sich; neu zentriert wird nur, wenn die Frequenz das empfangene Band verlässt. Aus: es wird auch neu zentriert, wenn sich das Signal der Mitte nähert.
- Aus den IQ-Daten wird der CW-Kanal gewonnen, mit einem Filter so breit wie das des Funkgeräts und auf demselben Ton (Pitch).
- **Diversity** an: Funkgerät und SDR arbeiten zusammen. Das Programm misst laufend die Verzögerung zwischen beiden (Soundkarte gegen USB) und gleicht sie aus; alle 10 ms hört der Decoder auf den Empfänger mit dem besseren Signal und wechselt in weniger als einer Fünftelsekunde, wenn einer der beiden in ein Fading gerät. In der CW-Zeile sieht man, wer gerade empfängt, den Signal-Rausch-Abstand beider und die Verzögerung.
- Diversity aus: der Decoder hört nur auf das SDR.

> ℹ Hinweis: Diversity arbeitet mit dem Audio des Funkgeräts über die Soundkarte. Bei Funkgeräten im Netzwerk (LAN-Audio) kann das SDR allein verwendet werden.

**TCI und ExtIO.** Für Panadapter und Skimmer gibt es vier I/Q-Quellen: SDRplay, IC-7610 (siehe unten), TCI und ExtIO. Ausgewählt werden sie unter **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Einstellungen › Funkgerät, Keyer und Audio… › Panadapter › I/Q-Quelle).

- **TCI (SunSDR und kompatible)**: Das I/Q kommt über das Netzwerk von ExpertSDR, ohne weitere Programme. TCI in ExpertSDR aktivieren, **Indirizzo TCI** (TCI-Adresse) prüfen, dann **TCI: ricevitore** (TCI: Empfänger; 0 = der erste) und **TCI: larghezza dell'I/Q** (TCI: I/Q-Bandbreite; 48, 96, 192 oder 384 kHz) wählen. Die Mitte des Spektrums ist die von ExpertSDR; YA-CONTEST verschiebt sie nur, wenn die Frequenz des Funkgeräts den empfangenen Bereich verlässt. Bricht die Verbindung ab, versucht es das Programm von selbst erneut.
- **ExtIO (DLLs von Winrad/HDSDR, nur Windows)**: Unter **ExtIO: DLL del ricevitore** (ExtIO: DLL des Empfängers) den Pfad der vom Hersteller gelieferten DLL eintragen, 32 oder 64 Bit. Die DLL ist nicht in YA-CONTEST enthalten und läuft in einem separaten Programm: Hängt sie sich auf, läuft das Log weiter. **ExtIO: finestra della DLL** (ExtIO: Fenster der DLL) zeigt ihre Bedienelemente (Verstärkung, Antenne, Abtastrate); ihre Einstellungen bleiben für das nächste Mal gespeichert.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Ansicht › Panadapter (SDRplay / IC-7610)…) öffnet ein eigenes Fenster (es lässt sich auf einen anderen Bildschirm verschieben) mit dem Spektrum (oben) und dem Wasserfall (unten) des gesamten vom SDR empfangenen Bereichs (standardmäßig 192 kHz), auch außerhalb von CW: ist das SDR noch nicht eingeschaltet, wird es für den Panadapter eingeschaltet. Das Fenster öffnet sich nur, wenn du es auswählst: Fehlt die gewählte Quelle, nutzt es das Spektrum des Funkgeräts oder, wenn es keines gibt, dessen Audio.

- die Skala oben zeigt die wahre Frequenz, auch mit Transvertern (dem des Funkgeräts oder dem des SDR);
- die **orange Linie** ist die Frequenz des Funkgeräts; unter der Maus zeigt eine gestrichelte Linie die Frequenz dieser Stelle;
- **Klick** auf ein Signal: das Funkgerät geht auf diese Frequenz (mit dem Transverter des Funkgeräts auf die richtige ZF);
- **Zoom**: Das Breitenmenü (**alles**, 100, 50, 20, 10, 5 oder **3 kHz**) verengt das Spektrum um die Frequenz des Funkgeräts; auch mit **+ / −** oder **Ctrl + Mausrad**. Unterhalb von etwa 30 kHz wird das Spektrum mit einem SDR oder mit dem I/Q des IC-7610 feiner neu berechnet, und zwei CW-Stationen im Abstand von 50 Hz sind getrennt zu sehen; bei einem bereits vom Funkgerät berechneten Spektrum wird nur die Zeichnung vergrößert. Die Ansicht folgt dem Funkgerät, und die gewählte Breite bleibt erhalten;
- **Mausrad**: Dynamik der Skala (von 20 bis 100 dB); **Shift + Mausrad**: Grundpegel;
- bei eingeschaltetem **LO lock** bleibt das Fenster stehen, während sich das Funkgerät innerhalb des empfangenen Bereichs bewegt; es verschiebt sich erst, wenn die Frequenz die Ränder verlässt.

**Split aus dem Panadapter.** **Rechtsklick** auf einen Punkt des Spektrums: Das Funkgerät sendet auf dieser Frequenz und bleibt zum Empfang, wo es ist (Split mit VFO B, über Hamlib oder rigctld). Die Sendefrequenz ist die **rote gestrichelte Linie** (mit «TX» und der Frequenz unten und in der oberen Leiste). Split ausschalten: **Rechtsklick auf die rote Linie** oder die Schaltfläche **Split off**. Ist das Senden in den Bakensegmenten gesperrt (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Einstellungen › Funkgerät, Keyer und Audio… › Transverter › Baken)), wird Split in diesen Segmenten mit einem Hinweis abgelehnt; im Split prüft die Bakensperre die Sendefrequenz, nicht die Empfangsfrequenz. Kein Split während des Sendens.

**Spots auf dem Spektrum.** Die Cluster-Spots erscheinen über dem Spektrum auf ihrer Frequenz, wie in der Bandmap: Rufzeichen farbig nach Status (Multiplikator, Doppel durchgestrichen, neu), Beschriftungen auf mehrere Zeilen verteilt, damit sie sich nicht überlappen (die keinen Platz finden, bleiben ein Strich auf der Frequenz). **Klick auf das Rufzeichen** = QSY, Rufzeichen ins Feld und S&P, wie in der Bandmap; die Maus über der Beschriftung zeigt, wer gespottet hat, und den Kommentar. Das Feld **Spot** in der Leiste blendet sie aus.

**VHF-Contests: ON4KST-Chat und Cluster.** Ist das Modul **YA-CONTEST-VHF** geöffnet und mit dem ON4KST-Chat verbunden, gelangen Nachrichten mit einer Frequenz des Contestbands («QRV 144.300», «cq 144,050 cw», «144300», auch die Abkürzung «.370», die im aktuellen Band gilt) zum Panadapter: Die Station erscheint auf dem Spektrum mit **violetter** Beschriftung und einem Kasten. In VHF-Contests (Bänder ab 50 MHz) gibt es rechts eine **Spalte** mit den ON4KST-Nachrichten mit Frequenz (mit KST markiert) und den Cluster-Spots des Bands, die neuesten oben; ein Klick auf eine Zeile = QSY und Rufzeichen ins Feld. Das Feld **Elenco** (Liste) blendet sie ein oder aus. Soll der Chattext keine Stationen verschieben, schalten Sie in den Einstellungen des VHF-Moduls **In Nachrichten angekündigte Frequenzen erkennen** aus.

**Geschwindigkeit, Mittelung und Farben.** In der Leiste des Panadapters und unter **Impostazioni › Radio, keyer e audio… › Panadapter** (Einstellungen › Funkgerät, Keyer und Audio… › Panadapter):

- **righe/s** (Zeilen/s): Geschwindigkeit des Wasserfalls (von 2 bis 40 Zeilen pro Sekunde);
- **media** (Mittelung): Mittelung des Spektrums über etwa N Zeilen (1 = keine): Eine ruhigere Linie lässt schwache Signale besser erkennen;
- **colori** (Farben) des Wasserfalls: **blu notte** (Nachtblau) (Standard) und **NBMODES default**, dieselben wie in NBMODES-IC8TEM, dann klassisch, Feuer, Graustufen, Phosphor, Regenbogen; die Spektrumlinie ist grün wie in NBMODES-IC8TEM.
- **scala fissa** (feste Skala) (passt sich nicht selbst an): der **Grundpegel** (dB) ist die dunkelste Farbe des Wasserfalls und der Boden des Spektrums, die **Dynamik** (dB) reicht vom Grundpegel bis zur hellsten Farbe. **base − / base +** (oder **Shift + Mausrad**) verschieben den Grundpegel, das **Mausrad** ändert die Dynamik; **base = rumore** (Grundpegel = Rauschen) setzt den Grundpegel einmal knapp unter das aktuelle Rauschen, danach bleibt er fest. Das Feld **Auto** (standardmäßig aus) lässt den Grundpegel dem Rauschen folgen. Pegel und Dynamik werden gespeichert.

Beim Öffnen füllt sich der Wasserfall von oben: Darunter steht die tiefste Farbe der Palette, bis die Historie unten ankommt. Mit dem Kästchen **Immer sichtbar** öffnet sich der Panadapter mit dem Programm von selbst wieder, an derselben Stelle, und bleibt über dem Hauptfenster. **Ansicht › Log oben, Spektrum unten** ordnet die beiden Fenster übereinander auf dem ganzen Bildschirm an (nötig ist ein Bildschirm mit mindestens 1000 Punkten Höhe).

**CW-Skimmer.** Auf KW und UKW, in Contests mit CW und mit allen vier I/Q-Quellen, dekodiert YA-CONTEST, solange das SDR empfängt (Panadapter offen oder CW-Empfang vom SDR), selbstständig das CW des gesamten empfangenen Bands: Es findet die schmalen Träger über dem Rauschen (die stärksten zuerst, standardmäßig bis zu 24 gleichzeitig), dekodiert jeden mit dem klassischen Decoder und gewinnt daraus die Rufzeichen. **Niemand muss dafür CQ rufen:** Gemeldet werden auch Rufzeichen, die innerhalb einer Verbindung gelesen wurden, selbst wenn Sie bei anderswohin gedrehter Antenne nur eine der beiden Stationen hören. So können Sie die Antenne drehen und versuchen, eine davon zu arbeiten. Wer ruft, hat eine **gefüllte** Raute und den Hinweis «CQ»; wer in einer Verbindung ist, hat eine **leere** Raute und «in QSO» (man weiß nicht immer, welche der beiden Stationen gerade sendet: «IK1ABC 599012» sagt die Gegenstation von IK1ABC). Jedes Rufzeichen wird **verifiziert**: Ist es bekannt (MASTER.SCP, Locator-Datenbanken, Log, Bandmap, ON4KST-Chat), wird es sofort aufgenommen; ist es unbekannt, nur, wenn es zweimal gelesen wurde oder CQ ruft, und es trägt das «?», bis es nach mehr als einer Minute erneut gehört wird. Falsche Kopien einer bereits verifizierten Station auf derselben Frequenz werden verworfen. Der direkt danach gesendete Locator kommt daneben (SKM JN45). Die Skimmer-Spots haben eine **hellblaue Raute** (gefüllt oder leer) vor dem Rufzeichen und «SKM» mit der Geschwindigkeit rechts; im Panadapter hat die Beschriftung einen gestrichelten Kasten und in der Seitenspalte das Kürzel SKM. Die Frequenz ist die echte des Trägers (mit Transvertern). Rufzeichen, die auf **/B** enden, sind **Baken**, ebenso alle Dekodierungen in den Bakensegmenten (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): in **Bernstein**, kursiv, mit dem Wort «beacon»; sie sind weder neu noch Multiplikatoren, Ctrl+Auf/Ab überspringt sie und der Klick bringt nur das Funkgerät zum Abhören dorthin, ohne Rufzeichen ins Feld. Ist er aus, **schaltet er sich von selbst ein**, wenn im Spektrum CW-Signale zu sehen sind (**CW-Skimmer von selbst** in den Einstellungen); schalten Sie ihn von Hand aus, bleibt er bis zum nächsten Start aus. Das Kästchen **Skimmer CW** (CW-Skimmer) in der Leiste des Panadapters schaltet ihn ein oder aus (daneben: offene Kanäle und gefundene Rufzeichen); unter **Impostazioni › Radio, keyer e audio… › Panadapter** (Einstellungen › Funkgerät, Keyer und Audio… › Panadapter) gibt es auch die Zahl der **Kanäle** und das **minimale SNR** (standardmäßig 10 dB, gemessen im Kanal von etwa 100 Hz). Die Dekodierung kommt gut mit Signalen ab etwa 6 dB über dem Rauschen in 500 Hz zurecht; darunter, oder bei starkem QSB und unregelmäßiger Handtastung, kann sie Zeichen verlieren oder falsch lesen: Ein Rufzeichen mit «?» in der Bandmap ist vielleicht falsch (es steht nicht in MASTER.SCP, aber ein ähnliches schon).

**SSB-Stimmen.** Bei geöffnetem Panadapter erkennt das Programm in Contests mit SSB am Spektrum, wo jemand spricht, ohne die Stimme mitzuhören, und setzt auf dieser Frequenz **SSB?** auf die Bandmap. Erreicht die belegte Breite 1500 Hz, wird die Frequenz der SSB zugeordnet: die Markierung wird zu **SSB**, mit der Breite daneben, und im Spektrum ist der belegte Abschnitt zu sehen. Ein Klick (oder Ctrl+Auf/Ab) bringt das Funkgerät dorthin, ohne etwas in das Feld zu schreiben. Die Markierung sagt nicht, wer es ist: Sie erscheint auch auf der Frequenz einer bereits gearbeiteten Station, weil es eine andere sein kann. Sie verschwindet 20 Sekunden nach der letzten Stimme und kommt wieder, wenn erneut jemand spricht. Abschalten unter **Filter › Auf dem Panadapter erkannte Stimmen markieren (SSB?)**; die Sekunden ändert man unter **Einstellungen › Netzwerk… › Band map**. Nötig sind Signale etwa 6–10 dB über dem Rauschen und ein mindestens 12 kHz breites Spektrum; die Frequenz stimmt auf etwa 100–200 Hz. Es funktioniert auch vom Panadapter des VHF-Moduls aus.

**RTTY-Skimmer.** Mit denselben vier Quellen findet er in Contests mit RTTY die Tonpaare mit 170 Hz Shift und dekodiert bis zu 8 Stationen gleichzeitig mit 45,45 Bd. Die Rufzeichen kommen nach denselben Regeln wie beim CW-Skimmer in die Bandmap, mit dem Kommentar «RTTY». Die Frequenz des Spots ist die des **Mark**-Tons: Mit einem Klick geht das Funkgerät an die richtige Stelle, sowohl in FSK als auch in AFSK auf LSB. Ein- und ausgeschaltet wird er separat mit dem Kästchen **Skimmer RTTY** (RTTY-Skimmer), in der Leiste des Panadapters oder in den Einstellungen.

**Spektrum des Funkgeräts mit Kenwood und Yaesu.** Mit der Quelle «Spettro della radio» (Spektrum des Funkgeräts) zeigt der Panadapter das Scope des Funkgeräts auch bei diesen Modellen. CAT funktioniert weiter wie bisher.

- **Kenwood TS-890S und TS-990S im Netzwerk**: Die LAN-Verbindung genügt. Das ist der schnellste Weg.
- **Kenwood TS-890S und TS-990S über USB**: Man braucht den gemeinsamen Port (interne Brücke) und 115200 Baud, im Funkgerät und in den Einstellungen. Der TS-890S sendet etwa eine Zeile pro Sekunde: Zum Beobachten des Bandes reicht das, für den Skimmer nicht. Am Funkgerät muss das Spektrum eingeschaltet sein; beim TS-890S EXPAND ausschalten.
- **Yaesu FT-710**: Das Spektrum kommt über dasselbe USB-Kabel, es werden aber die Bibliotheken **D2XX** und **LibFT4222** von FTDI benötigt. Man lädt sie von der FTDI-Website herunter (sie sind nicht in YA-CONTEST enthalten) und trägt den Ordner unter **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: FTDI-Bibliotheken) ein. Im Funkgerät **SCU-LAN10** auf ON stellen (OPERATION SETTING › GENERAL), das Gerät aus- und wieder einschalten, dann das USB-Kabel abziehen und wieder anstecken. Es kommen etwa 11 Zeilen pro Sekunde an.
- **Yaesu FTDX10 und FTDX101**: Über das USB-Kabel kommt kein Spektrum heraus. Nötig ist ein Adapter an der rückseitigen ACC-Buchse, wie der aus dem Projekt Yaesu_ACC_Spectrum von MM5AGM. Seinen Port unter **Yaesu: porta dell'adattatore** (Yaesu: Port des Adapters) wählen: Er ist ein anderer als der CAT-Port. Es kommen 25 Zeilen pro Sekunde an; beim FTDX101 sieht man den Empfänger Main.
- **Yaesu FTX-1 und FT-991**, **Kenwood TS-590**: Sie senden kein Spektrum an den PC. Die Netzwerkbox SCU-LAN10 wird nicht unterstützt.

> ⚠ Achtung: Diese Quellen wurden mit simulierten Funkgeräten und, für Yaesu, mit Aufzeichnungen von echten Geräten getestet, noch nicht mit einem angeschlossenen Funkgerät. Prüfen Sie, ob ein Signal bekannter Frequenz an der richtigen Stelle erscheint.

**CW-Skimmer aus dem Scope (Beta).** Für Funkgeräte, die das Spektrum anzeigen, es aber nicht hörbar machen, wie das IC-7300. Ohne SDR liest er CW aus den Zeilen des Scopes: Icom mit Scope über USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom im Netzwerk, IP-TRX-CTRL oder die oben aufgeführten Funkgeräte von Kenwood und Yaesu. Die Quelle «Spettro della radio» (Spektrum des Funkgeräts) wählen: Der Skimmer schaltet sich von selbst ein, wenn das Spektrum breiter als 3 kHz ist, und wird mit dem Kästchen **Skimmer CW dallo scopio (beta)** (CW-Skimmer aus dem Scope) ausgeschaltet. Bei Icom über USB braucht man die «Porta condivisa» (gemeinsamer Port, interne Brücke), 115200 Baud und im Funkgerät **CI-V USB Port** auf «Unlink from [REMOTE]». Mit DeepCW liegt die höchste lesbare Geschwindigkeit bei etwa einem Wort pro Minute je Zeile pro Sekunde (mit 25 Zeilen etwa 25 Wörter pro Minute); mit dem klassischen Decoder, dem einzigen unter Windows 7, etwa die Hälfte. Neben dem Kästchen stehen die ankommenden Zeilen pro Sekunde und die höchste Geschwindigkeit.

**SDR am ZF-Ausgang des Funkgeräts.** Manche Funkgeräte haben einen IF-Ausgang für ein SDR: das Elecraft K3 auf 8215 kHz. Als Quelle SDRplay oder ExtIO wählen, **SDR sulla presa IF della radio** (SDR am IF-Ausgang des Funkgeräts) ankreuzen und die Frequenz in **IF della radio (kHz)** (IF des Funkgeräts (kHz)) eintragen. Das SDR bleibt auch bei QSY fest auf der IF stehen: Die echten Frequenzen berechnet das Programm. Ein Klick auf das Spektrum verstellt das Funkgerät um die richtige Differenz, und die Spots der Skimmer haben die echte Sendefrequenz der Stationen.

- **Verso dello spettro sulla IF** (Richtung des Spektrums auf der IF): Wird eine Station oberhalb der Funkgerätefrequenz unten angezeigt, die entgegengesetzte Richtung wählen;
- **Tara qui** (Hier kalibrieren): Das Funkgerät verschiebt die IF etwas mit der Betriebsart und dem Filter. Eine starke Station sauber abstimmen (in SSB und RTTY einen Träger, auf Schwebungsnull) und **Tara qui** in der Leiste des Panadapters drücken: Das Programm misst die Differenz und speichert sie für diese Betriebsart. Die Korrekturen lassen sich auch von Hand in den Einstellungen eintragen.

**12-kHz-IF der Icom-Geräte (Beta).** IC-7300, IC-7300MK2, IC-705 und IC-9700 können über das USB-Kabel statt des Audios eine IF auf 12 kHz ausgeben. Mit der Quelle «IF 12 kHz di una Icom sul cavo USB» (12-kHz-IF einer Icom am USB-Kabel) sieht und dekodiert man etwa 10 kHz rund um das Funkgerät. Dieser Ausgang liegt hinter dem Filter, das in CW schmal ist: Deshalb empfängt das Funkgerät in **AM** und geht bei jeder Nachricht zurück auf **CW**, danach wieder auf AM. Die Nachricht startet daher mit einer kleinen Verzögerung. CW hört man über den Kopfhörer des PCs, nicht am Funkgerät. Beim Verlassen von CW oder Schließen des Panadapters ist das Funkgerät wieder wie zuvor.

**Die IF geht mit der Betriebsart an und aus.** Beim Wechsel auf CW liest das Programm aus dem Funkgerät, ob der USB-Ausgang schon auf IF steht, und ändert ihn nur bei Bedarf. Beim Verlassen von CW stellt es ihn zurück auf Audio (AF) und prüft, ob das Funkgerät es getan hat. Zurück in CW geht die IF von selbst wieder an. Wurde das Programm unsauber beendet und das Funkgerät blieb in AM, stellt es beim nächsten Start wieder CW ein und meldet es. Mit **Icom IF 12 kHz: anche in RTTY (beta)** gilt das alles auch für RTTY.

**Wer dich im Split ruft.** Auf KW, in RUN und mit eingeschaltetem Split zeigt die Spalte **Elenco** des Panadapters, wer dich ruft: Rufzeichen, Frequenz und Stärke. Zuerst kommen Multiplikatoren und neue Stationen; bereits gearbeitete stehen grau am Ende. Mit einem Klick hörst du dort und das Rufzeichen kommt ins Feld; die Sendefrequenz bleibt. Der Skimmer muss eingeschaltet sein.

**Audio des Funkgeräts.** Zeigt nur die etwa 3 kHz des Filters. Es ist die Ausweichlösung, wenn alles andere fehlt; dort arbeitet der Audio-Skimmer (Kapitel 7).

**Fehlt die gewählte Quelle oder bleibt sie stehen**, wechselt der Panadapter von selbst zur Ausweichlösung. Kommt die Quelle zurück, meldet das Programm dies und hält den Panadapter an: **Riapri con…** (Neu öffnen mit…) in der Leiste drücken, wenn es Ihnen passt.

> ⚠ Achtung: Der IF-Ausgang und die 12-kHz-IF wurden nur mit simulierten Signalen und Funkgeräten erprobt. Beim ersten Versuch prüfen, ob eine Station mit bekannter Frequenz an der richtigen Stelle erscheint.

Beim Schließen des Fensters wird das SDR ausgeschaltet, sofern es nicht für CW gebraucht wird.

### IC-7610: I/Q über den USB-3-Anschluss für Panadapter und Skimmer

Das IC-7610 hat auf der Rückseite eine **USB-3**-Buchse, die das I/Q des Empfängers liefert: 1,92 Millionen Abtastwerte pro Sekunde, also etwa **±960 kHz** um die Frequenz des Funkgeräts. YA-CONTEST kann sie statt eines SDRplay als Quelle für den **Panadapter** und die **CW- und RTTY-Skimmer** nutzen: dasselbe Spektrum, Wasserfall, Spot-Beschriftungen, Klick = QSY, rechte Taste = Split, Zoom. Auf KW sieht man fast ein ganzes Band; auf UKW, mit dem Funkgerät auf der ZF eines Transverters, zeigt die Skala die wahren Frequenzen (144 MHz, nicht 28 MHz) dank des Transverters des Funkgeräts (**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio** (Einstellungen › Funkgerät, Keyer und Audio… › Transverter › Am Funkgerät)). Die Skimmer arbeiten mit dem IC-7610 über etwa ±200 kHz um die Frequenz des Funkgeräts (ihr I/Q wird auf 480 kS/s reduziert, um den PC nicht zu belasten). Der Diversity-CW-Kanal bleibt dem SDRplay vorbehalten.

**Was Sie brauchen.**

- Den **D3XX-Treiber von FTDI** (die USB-3-Buchse des IC-7610 ist ein FTDI-FT60x-Chip, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Der Benutzer installiert ihn von der FTDI-Website (Seite «D3XX drivers»): unter Windows FTD3XX.dll, unter Linux libftd3xx.so, unter macOS libftd3xx.dylib. **Er ist nicht in YA-CONTEST enthalten**, und das Programm lädt ihn nur, wenn er vorhanden ist; ohne ihn meldet der IC-7610-Panadapter, dass er fehlt, und der Rest des Programms funktioniert wie immer. Icom verteilt den Treiber auch in seinem I/Q-Paket für HDSDR (mit der installierten Version zu prüfen).
- Ein **gutes USB-3-Kabel**, **direkt** am PC angeschlossen, ohne Hub. Verschwindet das Gerät nach einer Weile, stecken Sie das Kabel neu ein oder schalten Sie das Funkgerät aus und wieder ein.
- Die CAT-Verbindung des Funkgeräts wie gewohnt (USB 2, LAN oder COM): die Mitte des Spektrums ist die per CAT gelesene Frequenz.
- Kein anderes Programm (HDSDR oder ähnliche) darf den I/Q-Anschluss gleichzeitig offen halten.

**Einstellungen** (**Impostazioni › Radio, keyer e audio… › Panadapter** (Einstellungen › Funkgerät, Keyer und Audio… › Panadapter)):

- **Sorgente I/Q** (I/Q-Quelle): **IC-7610 (USB 3 I/Q)** wählen;
- **IC-7610: libreria D3XX** (IC-7610: D3XX-Bibliothek): leer = die Bibliothek in den Standardpfaden suchen; sonst die Datei (z. B. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) oder der Ordner, der sie enthält. Daneben steht, ob die Bibliothek gefunden wurde;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: Mittenverschiebung (Hz)) und **IC-7610: spettro invertito** (IC-7610: invertiertes Spektrum): siehe unten.

Beim Öffnen des Panadapters öffnet YA-CONTEST die USB-3-Buchse, schaltet den I/Q-Ausgang des Funkgeräts ein (CI-V-Befehl 1A 0B 01) und schaltet ihn beim Schließen immer aus (1A 0B 00), auch beim Beenden des Programms. Ist das Funkgerät nicht da oder löst sich das Kabel, meldet der Panadapter das und versucht es alle 3 Sekunden von selbst erneut. Wechselt das Funkgerät die Frequenz, folgt die Mitte des Spektrums, und der Wasserfall verschiebt sich seitlich, statt neu zu beginnen.

**Beim ersten Test mit dem Funkgerät zu prüfen.** Zwei Dinge ließen sich ohne IC-7610 nicht testen:

1. **Wo die Mitte liegt.** YA-CONTEST nimmt als Mitte des I/Q die per CAT gelesene Frequenz des Funkgeräts (VFO MAIN). Stimmen Sie ein bekanntes Signal ab (eine Bake, einen Kalibrator-Träger, eine CW-Station auf Schwebungsnull) und prüfen Sie, ob die orange Linie des Funkgeräts auf das Signal fällt. Erscheint das Signal um einen festen Betrag verschoben, tragen Sie die Differenz in **spostamento del centro (Hz)** (Mittenverschiebung (Hz)) ein (positiv, wenn die Mitte des I/Q über der Frequenz des Funkgeräts liegt). Prüfen Sie auch, ob das I/Q dem Empfänger MAIN oder SUB folgt und der vom Funkgerät angezeigten Frequenz (etwa in CW oder mit RIT); folgt es dem SUB, halten Sie die Arbeitsfrequenz auf MAIN.
2. **Invertiertes Spektrum.** Erhöhen Sie die Frequenz des Funkgeräts um einige kHz: die Signale im Spektrum müssen nach links wandern. Oder stellen Sie das Funkgerät einige kHz unter ein bekanntes Signal: es muss rechts der orangen Linie erscheinen. Ist es umgekehrt, haken Sie **spettro invertito** (invertiertes Spektrum) an.

**Linux: Rechte auf dem USB-Gerät.** Ohne Rechte erscheint das IC-7610, lässt sich aber nicht öffnen (der Panadapter meldet es). Legen Sie als Administrator die Datei `/etc/udev/rules.d/60-ic7610.rules` mit einer Zeile an, die der Gruppe Ihres Benutzers Zugriff gibt, nicht allen (kein `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Danach `sudo udevadm control --reload-rules && sudo udevadm trigger`, prüfen Sie, dass Sie in der Gruppe sind (`groups`; falls nicht: `sudo usermod -aG plugdev $USER` und neu anmelden), und stecken Sie das Kabel neu ein. Statt `plugdev` können Sie eine eigene Gruppe verwenden, der nur Ihr Benutzer angehört.

> ℹ Hinweis: Das Protokoll der USB-3-Buchse (CI-V-Befehle auf Pipe 0x02, Antworten auf 0x82, 16-Bit-I/Q auf 0x84) ist das von ic7610ftdi von Christoph Berg DF7CB dokumentierte (MIT-Lizenz). Mit YA_FAKE_IC7610=1 in der Umgebung verwendet der IC-7610-Panadapter ein simuliertes Funkgerät, um die Oberfläche ohne Funkgerät auszuprobieren.

### Transverter

Unter **Impostazioni › Radio, keyer e audio… › Transverter** (Einstellungen › Funkgerät, Keyer und Audio… › Transverter):

- **Sulla radio** (Am Funkgerät): das Funkgerät arbeitet auf der Zwischenfrequenz (z. B. 28 MHz) und der Transverter setzt ins Band um (z. B. 144 MHz mit Oszillator auf 116 MHz). Das Programm zeigt, loggt und meldet an den Cluster die wahre Frequenz; wenn Sie die Frequenz wechseln (Bandmap, Rufzeichenfeld, Makros), erhält das Funkgerät die richtige Zwischenfrequenz.
- **SDR sulla IF della radio** (SDR auf der ZF des Funkgeräts) (standardmäßig an): das an der Zwischenfrequenz des Transverters des Funkgeräts angeschlossene SDR rechnet ebenso, HF − Oszillator: bei 144,350 MHz und Oszillator 116 MHz geht das SDR auf 28,350 MHz, nicht auf 144,350.
- **Sull'SDR** (Am SDR): ein SDR, das hinter einem eigenen Transverter empfängt (hat Vorrang vor dem Kästchen darüber).
- **Oscillatore sopra** (Oszillator oberhalb): für Transverter, bei denen die wahre Frequenz Oszillator minus ZF ist.

### Baken

Unter **Impostazioni › Radio, keyer e audio…** (Einstellungen › Funkgerät, Keyer und Audio…) sperrt das Kästchen **Beacon** (Bake) (standardmäßig an) das Senden in den Bakensegmenten: 144,400–144,500, 432,400–432,490 und 1296,800–1296,994 MHz (wahre Frequenz, auch mit Transverter). Man kann dort zuhören, um die Frequenz zu überprüfen; versucht man zu senden (Makros, CW, Sprache, TUNE), erscheint ein Hinweis und das Funkgerät geht nicht auf Sendung.

### PTT und Verzögerungen

| PTT | Wie |
|---|---|
| cat | CAT-Befehl an das Funkgerät |
| dtr / rts | Leitung des **Porta PTT** (PTT-Port); leer = der CW-Port, wenn CW an DTR/RTS liegt (z. B. DTR = CW, RTS = PTT), sonst der CAT-Port |
| vox | kein Befehl vom Programm |

| Verzögerung | Standard | Funktion |
|---|---|---|
| Ritardo PTT → CW (Verzögerung PTT → CW) | 50 ms | Wartezeit zwischen PTT und erstem CW-Zeichen (Funkgerät und Relais der Endstufe) |
| Ritardo PTT → RTTY (Verzögerung PTT → RTTY) | 150 ms | Mark-Ton (AFSK) oder PTT auf Mark gedrückt (FSK) vor dem ersten Zeichen |
| Ritardo PTT → voce (Verzögerung PTT → Sprache) | 100 ms | im Makrofenster; gezählt wird der Teil, den die PTT nicht schon abgewartet hat |
| Coda del PTT (PTT-Nachlauf) | 30 ms | die PTT bleibt nach dem Ende der Nachricht gedrückt |

### TUNE

Die Schaltfläche **TUNE** sendet einen Träger für die Sekunden aus **TUNE (secondi)** (TUNE (Sekunden)) (Standard 5, von 1 bis 60). Erneut TUNE oder Esc drücken, um zu stoppen.

| Betriebsart | Was gesendet wird |
|---|---|
| CW, SSB | das Funkgerät wechselt auf CW mit gedrückter Taste; mit dem Audio-Keyer ein Dauerton auf der CW-Tonhöhe, das Funkgerät bleibt in SSB |
| nur CW über CAT | Dauerträger in RTTY, auf Mark, mit PTT |
| RTTY | in AFSK nur der Mark-Ton; in FSK die PTT gedrückt mit der Leitung in Ruhe auf Mark |

Nach dem Abstimmen kehrt das Funkgerät in die vorherige Betriebsart zurück.

### Endstufen

Abschnitt **Amplificatore** (Endstufe) des Funkgerätefensters:

| Modell | Verbindung |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM Serie S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, oder Netzwerk |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400 oder Netzwerk |
| FlexRadio PowerGenius XL | Netzwerk |

Der Status erscheint in der unteren Leiste: OPER/STBY/TX, Band, Leistung, SWR, Temperatur und eine eventuelle Störung (mit ⚠, in Alarmfarbe). **Klick** auf den Status: OPER/STBY. **Ctrl+Klick**: Alarme zurücksetzen. Mit **Banda automatica** (Automatisches Band) folgt die Endstufe dem Band des Funkgeräts, nie während der Sendung.

> ⚠ Achtung: Die Endstufenprotokolle wurden mit Simulatoren getestet, die nach den offiziellen Dokumenten gebaut wurden, nicht an einer echten Endstufe. Details in `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Bänder des Verstärkers

Der Verstärker arbeitet nur auf den **zugelassenen** Bändern: denen, die das Modell abdeckt, abzüglich derer, die Sie unter **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Einstellungen › Funkgerät, Keyer und Audio… › Verstärker › Für die PA ausgeschlossene Bänder) ausschließen (zum Beispiel 6 m ohne Antenne, oder 60 m, wenn Sie die PA dort nicht wollen: beim Italab laufen die 60 m über das 40-m-Filter, und das ist Ihre Entscheidung).

| Modell | Abgedeckte Bänder |
|---|---|
| ACOM S-Serie, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, einschließlich 60 m |
| ACOM 2000A | 160–10 m, ohne 60 und 6 m |
| PowerGenius XL | 160–6 m, ohne 60 m |

Geht das Funkgerät auf ein nicht zugelassenes Band, gilt die Einstellung **Fuori dalle bande ammesse** (Außerhalb der zugelassenen Bänder):

- **STBY automatico** (Automatisches STBY) (Standard): die PA geht auf STBY und es wird ohne sie gesendet; kein Bandbefehl für dieses Band. Vor jeder Aussendung des Programms (CW, RTTY, Sprache, CW-Tastatur) wartet das Programm, bis die PA das STBY bestätigt: bestätigt sie es nicht innerhalb einer Sekunde, wird nicht gesendet.
- **Blocca la trasmissione del programma** (Senden des Programms sperren): kein PTT, bis Sie wieder auf einem zugelassenen Band sind.
- **Solo avviso** (Nur Hinweis).

Mit **Rimetti OPER** (OPER wiederherstellen) geht die PA bei der Rückkehr auf ein zugelassenes Band von selbst wieder auf OPER, aber nur, wenn das STBY vom Programm gesetzt wurde, ohne Alarme und nachdem die PA das richtige Band bestätigt hat. Niemals Band-, STBY- oder OPER-Befehle während des Sendens.

Die Bänder des Contests **sperren** den Verstärker **nie**: außerhalb des Contests wird auch für Diplome gearbeitet, einschließlich WARC und 60 m. Mit **Avvisa quando la banda non è del contest aperto** (Hinweis, wenn das Band nicht zum geöffneten Contest gehört) erscheint nur ein Hinweis.

> ⚠ Achtung: Das Programm kontrolliert nur die Aussendungen, die über es laufen. Fußschalter-PTT, VOX oder eine am Funkgerät angeschlossene Taste sowie Verstärker, die dem Funkgerät selbst folgen (CAT, BCD, Flex), entziehen sich der Kontrolle: das Programm kann die PA nur auf STBY setzen. Für eine sichere Sperre braucht es Hardware (zum Beispiel die INHIBIT-Leitung von KPA500 und KPA1500).

#### ACOM 2000A: Aufwärmen, Hochspannung und «antwortet nicht»

Beim Einschalten heizen die Röhren des 2000A **zweieinhalb Minuten** lang auf (ACOM-Handbuch, Abschn. 4.1; weniger, wenn er innerhalb einer Minute nach dem Ausschalten wieder eingeschaltet wird). In dieser Zeit bleibt der Verstärker in STBY, und es wird nur mit dem Funkgerät gesendet.

- In der unteren Leiste erscheint **RISCALDAMENTO 2:13** (AUFWÄRMEN 2:13) mit dem Countdown. Die Zählung beginnt mit der Meldung «Einschalten ausgeführt» des Verstärkers oder mit dem Einschaltimpuls, den das Programm gesendet hat.
- **OPER bleibt gesperrt**, bis der Verstärker die Hochspannung bestätigt: Meldung «HV ON», Wechsel auf OPERATE oder Messung der Hochspannung über 1000 V. Erreicht der Countdown null ohne Bestätigung, zeigt die Leiste **RISCALDAMENTO: attesa alta tensione** (AUFWÄRMEN: Warten auf Hochspannung), und OPER bleibt gesperrt. Ein Klick auf OPER zeigt den Grund.
- Verbindet sich das Programm mit einem bereits eingeschalteten 2000A, kommt die Hochspannung innerhalb von ein paar Sekunden aus den Messwerten (Paar «pl» in den Standardmesswerten). Bis dahin zeigt die Leiste **HV non confermata** (HV nicht bestätigt).
- Nach dem Ausschalten (Befehl oder Taste der Fernbedienung) erscheint **RAFFREDDAMENTO** (ABKÜHLEN) mit den verstrichenen Minuten: Die Lüfter laufen, bis sich der Verstärker von selbst abschaltet.

**Amplificatore non risponde: è acceso?** (Verstärker antwortet nicht: Ist er eingeschaltet?) Sendet der Verstärker (ACOM S oder 2000A) 5 Sekunden lang nichts, erscheint dieser Hinweis. Kann das Programm ihn einschalten (DTR/RTS-Leitungen, standardmäßig beide), hat der Hinweis die Schaltfläche **Accendi** (Einschalten): Sie sendet den Impuls auf die DTR/RTS-Leitungen des Ports (3 Sekunden beim 2000A, 1 bei den S). Das Protokoll des 2000A hat keinen Einschaltbefehl: Es braucht ein Kabel, das DTR/RTS auf den Einschalteingang führt. Solange der Verstärker schweigt, schaltet auch der **Klick auf den Status** der PA ihn ein, statt OPER/STBY umzuschalten. Nach einem befohlenen Ausschalten erscheint der Hinweis nicht, aber der Klick zum Einschalten bleibt.

**Fehlermeldungen des 2000A.** Der Verstärker sendet Fehler als Nummer (Exx) und Parameter. Weder das Protokoll noch das offizielle Handbuch sagen, welchem Text jede Nummer entspricht, daher zeigt die Leiste «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Fehler Exx (Parameter yy): Die Meldung steht im Display der ACOM-Fernbedienung). Der echte Text steht im Display. Unten die Meldungen der Tabelle 8-1 des Handbuchs ACOM 2000A (Juli 2020), übersetzt, mit der empfohlenen Abhilfe. Die Warnungen V1–V4 (Ansteuerung wegnehmen, Ansteuerung zu hoch, Benutzerdaten verloren, Batteriewarnung) haben bereits ihren Namen.

| Meldung im Display | Auf Deutsch | Was tun |
|---|---|---|
| ADC - OVERFLOW | A/D-Wandler übersteuert | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | Fehler der Antennensteuereinheit | Kabel zwischen der Buchse INTERFACE und der Antenneneinheit prüfen |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | Antennenrelais geschlossen (oder offen), obwohl es das nicht sein sollte | CTR |
| ARC FAULT | Überschlag (Lichtbogen) | erneut versuchen; Kabel, Umschalter, Antenne und Erde prüfen (lose Kontakte, Isolation) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | automatischer Schutz: Ansteuerung weggenommen | die Ansteuerung wurde nicht innerhalb von 10 s nach «REMOVE AND REDUCE DRIVE POWER» weggenommen |
| BAND SWITCH SYSTEM MALFUNCTION | Fehler des Bandschalters | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | Fehler oder zu niedrige Vorspannung | SP5; CTR |
| CAT CONNECTION FAULT | Fehler der CAT-Verbindung | CAT-Kabel und CAT-Einstellungen von Verstärker und Funkgerät prüfen |
| COVER INTERLOCK OPEN | Sicherheitsschalter des Deckels offen | Deckel prüfen; SP5 |
| DETECTED RF POWER AT WRONG TIME | HF zum falschen Zeitpunkt vorhanden | von einem nahen Sender eingekoppelte Leistung? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | Ansteuerfrequenz außerhalb des Bereichs | Frequenz des Funkgeräts prüfen; SP5 |
| DRIVE POWER TOO HIGH | Ansteuerung zu hoch | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | Schirmgitter- / Anodenstrom zu hoch | RPA |
| FREQUENCY VIOLATION | Frequenz nicht erlaubt | Freischaltung des Händlers für dieses Band nötig (Lizenz) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | Abluft der vorderen / hinteren Röhre zu heiß | Lufteinlässe (hinten) und Auslass (über den Röhren) frei; RPA |
| G1: EXCESSIVE GRID CURRENT | Steuergitterstrom zu hoch | RPA |
| G2: CURRENT TOO HIGH | Schirmgitterstrom zu hoch | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | Fehler der Schirmgitterschaltung | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | Schirmgitterspannung zu hoch / zu niedrig | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | Heizstrom / -spannung außerhalb der Grenzen | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | Heizung an, bevor die Wartezeit begann | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | Hochspannung zu hoch / zu niedrig | RETE |
| HV TOO LOW AT POWER ON | Hochspannung beim Einschalten zu niedrig | Anschluss des Transformators prüfen (ACOM-Handbuch, Abschn. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | Schirmgitter- / Steuergitter- / Anodenstrom vorhanden, obwohl er null sein sollte | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | Eingangsrelais geschlossen, obwohl es offen sein sollte | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | Fehler des LOAD- / TUNE-Kondensators | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | gespeicherte Daten verloren: Batterie prüfen | ACOM-Handbuch, Abschn. 8.2 |
| LOW BATTERY DATA IS IN DANGER | Batterie schwach, Daten in Gefahr | ACOM-Handbuch, Abschn. 8.2 |
| LOW AIRFLOW | Luftstrom zu gering | Lufteinlässe frei; RPA |
| LOW GAIN | Verstärkung zu gering | RPA; Kabel zwischen Ausgang des Funkgeräts und Eingang der PA prüfen |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | Konflikt des Mikroprozessors / Fehler des QSK | SP5 (beim QSK auch CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | Motorspannung zu hoch / zu niedrig | RETE (zu niedrig: auch den Transformator prüfen) |
| REFLECTED POWER TOO HIGH | rücklaufende Leistung zu hoch | Kabel, Umschalter, Antenne und Erde prüfen; Antenne auf minimales SWR abgleichen oder einen Tuner verwenden; eine andere Antenne versuchen; von einem nahen Sender eingekoppelte HF? |
| REMOVE AND REDUCE DRIVE POWER | Ansteuerung wegnehmen und verringern | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | HF an der Anode / am Gitter, obwohl sie null sein sollte | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | Schirmgitterspannung vor Ende der Wartezeit vorhanden | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | interne Versorgung außerhalb der Grenzen | RETE |

Abkürzungen: **SP5** = Verstärker 5 Minuten ausschalten und erneut versuchen; **RPA** = Ansteuerung des Funkgeräts verringern und AUTO TUNE ausführen; **RETE** = Netzspannung prüfen und ob sie zum Spannungswähler passt; **CTR** = Steuerkabel vom Funkgerät zum Eingang KEY-IN prüfen.


### Rotoren

Ein bis vier Rotoren, unter **Einstellungen › Antennenrotoren…**. Der in früheren Versionen eingerichtete Rotor wird automatisch zu Rotor 1. Ohne Rotoren bleibt das Hauptfenster, wie es war.

| Typ | Verbindung |
|---|---|
| YA-ROT auf diesem PC | UDP-Befehle auf Port 12000 und Rückmeldung der Position auf 12001 (in YA-ROT muss der «PstRotator»-Empfang aktiv sein) |
| YA-ROT-Server im Netzwerk | rotctld-Protokoll: Port 4533 für den ersten Rotor, 4534 für den zweiten… |
| Remote-Station (IP-TRX-CTRL) | Rotor 1–4 des Servers oder alle zusammen, über dieselbe Verbindung wie das Funkgerät (Server 0.6.5 oder neuer) |
| Hamlib | Hamlib-Modell des Rotors und Port |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | serieller Port |
| PstRotator | UDP-Befehle (Standard 127.0.0.1:12000) |
| N1MM-Format | UDP, Port 12040 |

**Für jeden Rotor**: Name, Farbe (Zeiger und Keule auf der Karte), **Bänder** (nichts angekreuzt = alle), Breite der Keule, bidirektionale Antenne, Korrektur der Anzeige, **Versatz** für das gemeinsame Drehen (180 = rückwärts montierte Antenne), Elevation (falls der Rotor sie hat). Die **Rampe** lässt den Rotor sanft anfahren und anhalten: 50 % der Geschwindigkeit, dann 75 %, dann 100 %, und vor dem Ziel umgekehrt, mit frei wählbaren Sekunden für jeden Abschnitt. Sie funktioniert mit dem Yaesu GS-232B und mit rotctld (YA-ROT server): Die anderen Steuergeräte haben keinen Geschwindigkeitsbefehl.

**Leiste.** Eine Zeile unter der Funkgeräteleiste: links der gesteuerte Rotor (**Alle** = die des benutzten Bandes), die Grad zur Eingabe von Hand (mit Elevation: `120/35`), **±°** (Schritte von 1, 2, 5 und 10 Grad in beide Richtungen: Klicks hintereinander addieren sich), **→ DX**, **LP** (langer Weg), **⟲** und **⟳** (freies Drehen) und **STOP**; dann für jeden Rotor ein Feld mit der Windrose, der Position, dem Ziel und, wenn es mehrere sind, den eigenen Schaltflächen **→ DX** und **STOP**. Ausgeschaltet wird sie im Reiter **Optionen**. Beim **freien Drehen** dreht die Antenne in diese Richtung, bis Sie STOP drücken, oder bis zum Endanschlag oder zum Rand eines gesperrten Sektors; nötig ist ein Rotor, der seine Position meldet. Ab 50 MHz erscheint neben STOP der Hinweis, wenn die eingegebene Station außerhalb des Strahls liegt, oder die vom VHF-Modul empfohlene Richtung: **Drehen** bringt die Antenne dorthin. Ist in den Optionen **Starker Wind** eingeschaltet (standardmäßig aus), liest das Programm jede Viertelstunde den Wind von Open-Meteo und schlägt oberhalb der Schwelle vor, die Antenne in Windrichtung zu stellen; von selbst bewegt es sie nicht.

| Taste | Funktion |
|---|---|
| Alt+L / Alt+Shift+L | dreht die Rotoren des Bandes zur Station im Rufzeichenfeld / langer Weg |
| Ctrl+Shift+B | **hält alle Rotoren an** |

**Gesperrte Sektoren.** Man schreibt sie in Grad, im Uhrzeigersinn und getrennt durch «;»: `300-20; 90-110`. Der Rotor fährt nicht hinein und wählt, wenn er direkt gesteuert wird, einen Weg, der nicht hindurchführt; gibt es keinen, bewegt er sich nicht und das Programm meldet es. Bei YA-ROT, PstRotator, dem N1MM-Format und dem Remote-Server wird nur das Ziel geprüft, weil sie den Weg selbst bestimmen.

**Sicherheit.** Wenn der Rotor einen Befehl hat, sich die Position aber 10 Sekunden lang nicht ändert, oder wenn er länger als 120 Sekunden dreht, hält das Programm ihn an und warnt (**Rotor blockiert** und **Längste Drehung**, 0 = Kontrolle aus). Dazu muss der Rotor seine Position melden.

Läuft der Rotor gar nicht an, kann der Befehl verloren gegangen sein: Das Programm wiederholt ihn zweimal, mit einer Meldung, bevor es den Rotor anhält. Die Gesamtzeit bis zum Stopp bleibt gleich.

> ⚠ Wichtig: STOP und die Kontrollen des Programms ersetzen nicht die Endanschläge des Rotors.

**Automatisches Drehen** (Reiter **Optionen**): wird getrennt für KW, für 50 und 70 MHz und ab 144 MHz gewählt, zwischen **nie**, **nur wenn außerhalb des Strahls** und **immer**. Auf KW ist es standardmäßig **nie**, und wer es vorher eingeschaltet hatte, findet es ab 50 MHz wieder. Ist der Locator der Station im Rufzeichenfeld bekannt (eingetippt, aus der Call History oder aus dem KST-Chat), dreht der Rotor nach 1,2 Sekunden ohne Eingabe in ihre Richtung; bei Abweichungen unter 3° bewegt er sich nicht. In Contests über den Mond dreht er nie von selbst: Dafür gibt es **Mond** in der Rotorleiste. Mit einem Klick folgt die Antenne dem Mond, im Azimut und, falls der Rotor sie hat, in der Elevation, und bewegt sich alle 2° (Schrittweite und Mindestelevation stehen in den Optionen); steht der Mond tief, wartet sie, bis er höher steigt. STOP oder jeder andere Befehl an den Rotor schaltet die Nachführung aus. Die Schaltfläche erscheint in Contests mit EME oder MOON im Namen, wie dem ARRL EME.

**Drehbereich und Overlap.** Der Drehbereich geht standardmäßig von 0 bis 360°. Manche Rotoren drehen über eine volle Umdrehung hinaus, bis 450° (z. B. Yaesu G-450/G-800/G-1000 mit dem GS-232, viele SPID): Liegt das **Ende des Drehbereichs** über 360, nimmt das Programm den **kürzesten Weg** von der aktuellen Position. Steht die Antenne auf 400° (also 40° im Overlap) und verlangen Sie 30°, fährt der Rotor auf 390°, statt 370° zurückzudrehen; von 350° nach 10° geht er über Nord und hält bei 370°. Gilt für GS-232, SPID, EasyComm und Hamlib (prüfen, ob das Modell mehr als 359° annimmt). **Endanschlag im Süden** ist für Rotoren, die über Nord drehen. YA-ROT, PstRotator und der Remote-Server verwalten den Drehbereich selbst.

### SO2R: OTRSP-Gerät

YA-CONTEST steuert SO2R-Umschalter mit dem Protokoll **OTRSP** (Open Two Radio Switching Protocol von K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI und ähnliche. Eingestellt wird es unter **Impostazioni › Radio, keyer e audio › SO2R** (Einstellungen › Funkgerät, Keyer und Audio › SO2R).

| Feld | Standard | Was es tut |
|---|---|---|
| Dispositivo (Gerät) | keines | OTRSP |
| Porta COM del dispositivo (COM-Port des Geräts) | | serieller Port (auch virtuell) des Umschalters |
| Velocità (Geschwindigkeit) | 9600 | 9600 8N1 laut Protokoll |
| Cuffie (Kopfhörer) | nur das Funkgerät mit dem Fokus | mono (RX1/RX2), stereo mit Funkgerät 1 links (RX1S/RX2S), stereo vertauscht (RX1R/RX2R) |
| Banda al dispositivo (Band an das Gerät) | aus | sendet bei jedem Bandwechsel BAND1 und AUX1 mit dem Yaesu-BCD-Code (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), für die als Banddecoder genutzten Hilfsausgänge |

Was das Programm tut:

- Beim Start fragt es Name und Firmware ab (**?NAME**, **?FW**) und zeigt sie in der Leiste; manche Geräte antworten nicht, die Befehle gehen trotzdem hinaus. Dann sendet es **TX1** und die Kopfhörerwahl für das Funkgerät mit dem Fokus.
- **Vor jeder Aussendung** des Programms (CW, RTTY, Sprache, TUNE) legt es den Sendefokus auf das sendende Funkgerät (TX1/TX2) und wartet 20 ms auf die Relais. **Nie während des Sendens**: Der Befehl wird abgelehnt.
- Die Kopfhörer folgen dem Funkgerät mit dem Fokus, in der gewählten Art. Kann das Gerät kein Stereo oder kein vertauschtes Stereo, nutzt es, was es kann (Regel des Protokolls).
- Verlangt das Gerät, das Senden abzubrechen (Ereignis **$AB**, zum Beispiel weil du während des PTT an seinem Bedienfeld das Funkgerät gewechselt hast), bricht das Programm es ab.
- PTT und CW können über die Leitungen RTS (PTT) und DTR (CW) desselben Ports laufen: Diesen Port für PTT (rts) und für CW (dtr) im Reiter **Trasmissione** (Senden) wählen.

**Manueller Test**: Die Schaltfläche **Prova manuale…** (Manueller Test…) öffnet ein Feld mit TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, dem Ausgang AUX1 und den Abfragen «?» (Ping), ?NAME, ?FW, ?TX und ?RX. Darunter steht das Protokoll dessen, was über den Port läuft. Es nutzt das bereits eingeschaltete Gerät oder öffnet den im Fenster gewählten Port.

> ⚠ Achtung: Derzeit steuert YA-CONTEST **nur ein Funkgerät**: Der Fokus liegt immer auf Funkgerät 1, und Funkgerät 2 lässt sich nur im manuellen Feld testen. Für vollständiges SO2R fehlen das zweite Funkgerät (CAT), die zweite Eingabezeile, die Tasten zum Wechseln von Fokus und Stereo (wie Ctrl+Alt bei DXLog) und das abwechselnde CQ auf beiden Funkgeräten. Das Protokoll wurde mit einem simulierten Gerät getestet, nicht mit einem echten Umschalter.

## 11. Cluster und Spots

Wählen Sie in **Impostazioni › Rete…** (Einstellungen › Netzwerk…), Abschnitt **Cluster / RBN / skimmer**, einen Knoten aus der Liste: 58 öffentliche Knoten mit CW/RTTY-Skimmer (Datei `data/clusters.csv`), zuerst die RBN-Server, dann die italienischen Knoten, die europäischen und der Rest der Welt. Neben dem Namen steht der Skimmer-Typ. Oder wählen Sie eine Ihrer beiden **indirizzi tuoi** (eigenen Adressen) (Host:Port). Mit **Connetti all'avvio** (Beim Start verbinden) verbindet sich das Programm mit Ihrem Rufzeichen; standardmäßig ist das aus.

| Aktivität | Empfohlener Knoten |
|---|---|
| CW-Contests | ein naher Knoten mit CW-Skimmer |
| RTTY-Contests | `telnet.reversebeacon.net:7000` oder ein Cluster mit aktiviertem RTTY (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

Im Contest umfasst der RBN-Strom Hunderte von Spots pro Minute: besser ein naher Knoten mit serverseitigen Filtern. Die Filterbefehle stehen in `docs/CLUSTER.md`.

### Die Bandmap

Der Bereich **Bandmap e cluster** (Bandmap und Cluster) zeigt die Spots des aktuellen Bands aus den letzten 30 Minuten (höchstens 200) auf ihrer Frequenz, auf einem senkrechten Lineal wie in QARTest:

- **Lineal links** mit den Frequenzen; **Klick auf das Lineal**: das Funkgerät geht auf diese Frequenz (der Tooltip unter der Maus zeigt, wohin);
- **orange Linie**: die Frequenz des Funkgeräts; die Bandmap folgt ihr;
- **Mausrad**: blättert durch das Band; **Ctrl + Mausrad** oder die Schaltflächen **+ / −** im Titel: Zoom (die Einstellung bleibt erhalten);
- nahe beieinander liegende Beschriftungen überlappen sich nicht: sie rücken eine Zeile nach unten, mit einem Strich, der auf die wahre Frequenz zeigt;
- in allen automatischen Anordnungen ist die Bandmap die erste Spalte links;
- **Ctrl+A**: blendet die Bandmap ein oder aus (in der großen Anordnung schließt sich die Spalte und das Log wird breiter);
- in **Impostazioni › Rete…** (Einstellungen › Netzwerk…), Abschnitt **Band map**: die **Reihenfolge** (Frequenzen von oben nach unten steigend oder fallend) und die **freien Bereiche**: Ist das Kästchen aktiviert, werden die Bereiche des Bands, die mindestens 500 Hz (CW, RTTY, digital) oder 3,5 kHz (SSB, AM, FM) von jedem Spot entfernt sind, in der gewählten Farbe eingefärbt (standardmäßig transparentes Grün, #3338B000); beide Werte werden dort geändert. Sie werden nur aus den empfangenen Spots berechnet: ein Bereich ohne Spots ist auf dem Band nicht unbedingt frei;

- Farben wie in N1MM: grün, wer mindestens zwei verschiedene Multiplikatoren wert ist, rot, wer einen wert ist, hellblau die neuen, grau und durchgestrichen die Doppel; blassgrau (nicht durchgestrichen) die Stationen, die Sie laut Ausschreibung nicht arbeiten dürfen (ARRL DX aus Italien: alle, die nicht W/VE sind). Sie bleiben sichtbar, zählen als belegte Frequenzen in den freien Lücken für CQ, und Ctrl+Auf/Ab überspringt sie; der Status wird bei jeder Änderung anhand des Logs neu berechnet, nach Band und nach Betriebsart; Multiplikatoren sind hervorgehoben: Rufzeichen auf vollem grünem oder rotem Grund.
- **der Kommentar des Spots zählt**: Das Programm liest darin die Werte des Austauschs, die der geöffnete Contest braucht, und entscheidet damit, ob der Spot ein Multiplikator ist. Es erkennt IOTA-Referenzen («IOTA EU-123», «EU123», «EU-123 Isle of X»), Locator («JN61FW»; bei zwei Locatoren in der Form «IO91<ES>JN70» gilt der zweite, der der gespotteten Station), CQ-Zonen («Z14», «zone 14», «CQZ 14») und ITU-Zonen («ITU 28»), die Codes der Listen des Contests (Provinzen, US-Staaten, VE-Provinzen, Sektionen…), wenn im Kommentar nur einer steht oder das Schlüsselwort dabei ist («PROV NA», «STATE IN», «DOK P03»). Häufige Wörter, die wie Codes aussehen (IN, OR, ME, NA, TO…), gelten nur nach dem Schlüsselwort. Was ein Spot gesagt hat, bleibt für die Station bekannt, auch wenn später ein Spot ohne Kommentar kommt (z. B. vom RBN); sagt der Kommentar nichts, gelten Log, Call History, Land (IOTA) und bekannte Locatoren;
- in IOTA-Contests steht neben dem Rufzeichen die gelesene Referenz; ist der Multiplikator in der Betriebsart des Spots schon gearbeitet, fehlt aber in der anderen auf demselben Band, erscheint **→SSB** (oder **→CW**), und beim Eintreffen des Spots eine kurze Meldung unten («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Das gilt für alle Contests, deren Multiplikatoren nach Betriebsart zählen;
- Spots auf Bändern außerhalb des Contests werden nicht übernommen; Spots in Betriebsarten außerhalb des Contests werden nicht angezeigt (die Betriebsart ist die vom Spot angegebene, sonst wird sie aus der Frequenz abgeleitet);
- **Klick** auf einen Spot: QSY, Rufzeichen ins Feld und Wechsel auf S&P, wie bei N1MM;
- **Ctrl+↑ / Ctrl+↓**: vorheriger oder nächster Spot auf dem Band, Doppel und von den Filtern ausgeblendete Spots werden übersprungen;
- **während des Sendens** (CW-, RTTY- oder Sprachnachricht, CW-Tastatur, PTT geschlossen oder das Funkgerät meldet TX) bewegen Klicks auf Spots und auf das Lineal, Ctrl+↑/↓, Klicks auf die Beschriftungen und auf das Spektrum des Panadapters und die vom VHF-Modul angeforderten QSYs **das Funkgerät nicht**: Es erscheint nur der Hinweis «In trasmissione: QSY bloccato» (Beim Senden: QSY gesperrt). So ändert ein unbedachter Klick nicht die Frequenz (und das Band der PA oder des Banddecoders), während HF hinausgeht.

**Filter.** Die Schaltfläche **Filtri** (Filter) im Titel der Bandmap öffnet ein Menü; die Auswahl bleibt von einem Start zum nächsten erhalten und gilt auch für die Beschriftungen des Panadapters (und des Panadapters im VHF-Modul) und für Ctrl+↑/↓:

- **Gearbeitete Stationen auf ihrer Frequenz zeigen**: In S&P gearbeitete Stationen bleiben auf der Bandmap dort, wo Sie sie gearbeitet haben, für die unter **Gearbeitete Stationen behalten für** gewählte Zeit (Standard 1 Stunde). Meldet ein Cluster-Spot sie anderswo, werden sie sofort verschoben. QSOs im Run werden nicht eingetragen: Dort ist die Frequenz Ihre eigene;
- **Auf dem Panadapter erkannte Stimmen markieren (SSB?)**: siehe Panadapter;
- **FT8- und FT4-Spots verwerfen**: standardmäßig ein, entfernt die Spots, die FT8-Skimmer mancher Cluster dutzendweise auf derselben Frequenz senden. Erkannt werden sie an Betriebsart, Kommentar oder Frequenz. Gilt nicht, wenn Sie in FT8 oder FT4 oder in einem reinen Digital-Contest arbeiten;
- **Nascondi i doppi** (Doppel ausblenden);
- **Nascondi i già collegati (banda e modo)** (Bereits gearbeitete ausblenden (Band und Betriebsart)): auch die Stationen, die laut Regeln erneut gearbeitet werden dürften;
- **Solo moltiplicatori** (Nur Multiplikatoren);
- **Punti minimi** (Mindestpunkte): nur Spots, die mindestens so viele Punkte wert wären (nicht arbeitbare Stationen verschwinden);
- die **Quellen**: Cluster-Spots, RBN und Skimmer des Clusters, Skimmer dieses PCs, ON4KST-Chat (nur Panadapter);
- **Mostra tutto** (Alles zeigen) hebt die Filter auf.
- **Hinweis, wenn ich gespottet werde**: eine Meldung, wenn Ihr Rufzeichen im Cluster erscheint, während Sie CQ rufen, besonders wenn Frequenz oder Rufzeichen falsch sind. Standardmäßig an. Wenn die Ausschreibung Ihrer Kategorie den Cluster verbietet, nutzen Sie ihn nicht.

Ist ein Filter aktiv, ist die Schaltfläche fett und zeigt, wie viele Spots sie ausblendet, z. B. «Filtri (12)». Die grauen, nicht arbeitbaren Stationen bleiben sichtbar, bis ein Filter sie entfernt. Ausgeblendete Spots **zählen trotzdem** als belegte Frequenzen bei den freien Lücken für CQ: Ein ausgeblendetes Doppel lässt keine freie Lücke erscheinen, wo jemand in der Luft ist.

Ohne Cluster zeigt der Bereich «Cluster non collegato: Impostazioni › Rete.» (Cluster nicht verbunden: Einstellungen › Netzwerk.).

**Einen Spot senden.** Das Makro `{SPOT}` (Standard CW F10) sendet `DX frequenza nominativo` (DX Frequenz Rufzeichen) für das Rufzeichen im Feld.

### Bandöffnungen (aus den Spots)

**Ansicht › Bandöffnungen (aus den Spots)…** zeigt für jedes KW-Band und jeden Kontinent, wie viele verschiedene Stationen in den letzten 10 Minuten von Ihrem Kontinent aus gehört wurden, und den Verlauf der letzten 3 Stunden. Ab 5 Stationen ist das Band hervorgehoben: es ist offen. Ein Klick auf das Band stellt das Funkgerät darauf. Der Cluster muss verbunden sein, am besten mit RBN.

### Wo man mich hört (RBN)

**Ansicht › Wo man mich hört (RBN)…** zeigt, welche Skimmer Ihr CQ hören: je Band und Kontinent, wie viele es in den letzten 15 Minuten sind, die mittlere Signalstärke (Median) und der Verlauf der letzten 3 Stunden. Darunter steht die Liste der Skimmer, der stärkste zuerst. Das hilft bei der Wahl von Band und Antenne oder bei der Frage, ob ein Frequenzwechsel lohnt. Skimmer hören nur CW und RTTY, und es braucht einen Cluster-Knoten, der die RBN-Spots sendet.

## 12. Multi-Operator

Mehrere Kopien von YA-CONTEST im Netzwerk teilen sich das Log, mit Sende-Interlock. Eingestellt wird das in **Impostazioni › Rete…** (Einstellungen › Netzwerk…), Abschnitt **Multi-operatore (più PC in rete)** (Multi-Operator (mehrere PCs im Netzwerk)).

1. Alle Stationen öffnen denselben Contest.
2. Auf einer Station: **Collega più postazioni** (Mehrere Stationen verbinden) ein, **Questa postazione** (Diese Station) = principale (Hauptstation).
3. Auf den anderen: secondaria (Nebenstation), mit der **Indirizzo della principale** (Adresse der Hauptstation) (z. B. 192.168.1.10).
4. **Nome della postazione** (Name der Station) auf jeder verschieden (z. B. RUN1, MULT; leer = Name des PCs).
5. Gleicher **Porta TCP** (TCP-Port) (Standard 12070) und gleiches **Parola segreta** (Geheimwort) auf allen.
6. **Trasmettitore** (Sender): 1 (Run) oder 2 (Mult / TX2).

Die QSOs jeder Station kommen im Log der anderen an; ebenso Änderungen und Löschungen. Ein bereits gefülltes Log startet mit der ersten Synchronisation. Verbindungsstatus und empfangene Chatnachrichten erscheinen in der unteren Leiste. Neben dem Log liegt die Datei `.multiop.json` mit dem Status der Freigabe. In Contesten mit laufender Nummer wird die Nummer **bei der Hauptstation reserviert**, wenn Sie den Austausch senden (in Fonie beim Wechsel vom Rufzeichen zum Austausch): Genau diese kommt ins Log, und zwei Operatoren senden nie dieselbe. Platzt das QSO, bleibt die Nummer eine Lücke in der Reihe. Antwortet die Hauptstation nicht, meldet ein Hinweis, dass der Zähler dieses PCs verwendet wird.

### Senderegeln

Mit **Regole di trasmissione** (Senderegeln) auf «Automatica (dal contest e dalla categoria)» (Automatisch (aus Contest und Kategorie)) ergeben sich die Regeln aus der Ausschreibung des geöffneten Contests und aus der Kategorie (Kapitel 4):

| Kategorie | Contest | Regeln |
|---|---|---|
| single-op | alle | Multi-Single (10 Minuten): ein Signal zur Zeit |
| MULTI-OP, LIMITED oder UNLIMITED | alle | ohne Grenzen (Multi-Multi): ein Signal pro Band |
| MULTI-OP, TWO | CQ WW, CQ WPX | Multi-Two des Contests: zwei Signale auf verschiedenen Bändern, 8 Bandwechsel pro Uhrzeitstunde und Sender |
| MULTI-OP, TWO | andere | generisches Multi-Two (8 Wechsel/Stunde pro TX) |
| MULTI-OP, ONE | CQ WW, CQ WPX, ARRL DX | Multi-Single mit Mult-Station auf einem anderen Band nur für neue Multiplikatoren, 10-Minuten-Regel |
| MULTI-OP, ONE | IARU HF, WAE, All Asian | ein Signal zur Zeit, 10 Minuten pro Band, keine Mult-Station |
| MULTI-OP, ONE | WW Digi | ein Signal zur Zeit, höchstens 8 Bandwechsel pro Stunde |
| MULTI-OP, ONE | andere | Multi-Single (10 Minuten) |

Das Fenster zeigt, welche Regel für den geöffneten Contest gilt. Die anderen Einträge der Liste erzwingen ein bestimmtes Regelwerk.

Vor jeder Sendung (Makro, Sprache, TUNE, CW-Tastatur) fragt die Station um Erlaubnis; erlauben die Regeln es nicht, startet die Sendung nicht, und die untere Leiste nennt den Grund. Die TX2-Station sendet nur, wenn das aktuelle Rufzeichen ein neuer Multiplikator ist, sofern die Regel es verlangt.

> ⚠ Achtung: Die Regeln für ARRL DX, WAE, All Asian und WW Digi sind im Code als anhand der aktuellen Ausschreibung zu prüfen markiert.

## 13. Netzwerk: Club Log, QRZ, QLog, Online-Score, WSJT-X

Alles in **Impostazioni › Rete…** (Einstellungen › Netzwerk…); mit OK starten die Verbindungen neu.

### Andere Programme (UDP)

**Messaggi UDP come N1MM** (UDP-Meldungen wie N1MM) (an 127.0.0.1:12060): RadioInfo und Spots, für Programme wie HamContestMap, Rotoren, Statistiken und **Banddecoder im Netzwerk**. Die QSOs gehen über die Sendewege hinaus. Mehrere Ziele werden durch ein Leerzeichen getrennt, z. B. `127.0.0.1:12060 192.168.1.255:12060` (das zweite ist der Broadcast des Heimnetzes).

**RadioInfo** geht **sofort** hinaus bei jedem Wechsel von Band, Betriebsart, Sendezustand (Beginn und Ende von TX), Split oder TX-Frequenz, Run/S&P, und wenn sich die Frequenz um mehr als die Schwelle **RadioInfo subito oltre (Hz)** (RadioInfo sofort ab (Hz)) bewegt (Standard 1000 Hz; kleine Verschiebungen summieren sich). Dichte Änderungen, etwa ein schnell gedrehter VFO, werden gesammelt: höchstens 5 Pakete pro Sekunde, und es geht immer der letzte Zustand hinaus. Ohne Änderungen geht es trotzdem alle 10 Sekunden hinaus, wie bei N1MM. Das Paket hat die Felder der N1MM-Dokumentation: `Freq` und `TXFreq` in **Zehnern von Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` und `FocusRadioNr` (derzeit 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (der diensthabende Operator), `FunctionKeyCaption` (die zuletzt benutzte F-Taste), `RadioName` und `IsConnected` (das über CAT verbundene Funkgerät).

**Banddecoder im Netzwerk.** Banddecoder, die das RadioInfo von N1MM lesen, wie der **StationLink 8** und der **GhostBD** von HRS (Ham Radio Server), schalten Antennen und Filter nach `Freq` und `RadioNr`: Zum Ziel die Adresse des Banddecoders (oder den Broadcast des Netzes) mit dem Port hinzufügen, auf dem er lauscht, meist 12060. Im StationLink ist die Skala «Hz per unit = 10». Mit dem sofortigen Senden schaltet der Banddecoder einen Augenblick nach dem Bandwechsel, nicht erst bis zu 10 Sekunden später.

**Vie d'invio dei QSO** (Sendewege der QSOs): jedes geloggte QSO geht auf allen eingeschalteten Wegen hinaus, beliebig vielen, jeder mit eigenem Format, eigener Adresse und eigenem Port (mehrere Ziele mit «;»):

| Format | Für | Hinweise |
|---|---|---|
| N1MM (XML) | HamConnect von HamAward (127.0.0.1:12060), N1MM und Programme, die es lesen | auch Korrekturen und Löschungen von QSOs |
| WSJT-X ADIF | Stationslogs, die QSOs von WSJT-X empfangen (z. B. Log4OM auf 2237), andere Log-Instanzen | wie die Meldung «Logged ADIF» von WSJT-X |
| ADIF | Logs, die ein QSO in ADIF per UDP annehmen | reiner ADIF-Text |

Das **nominativo di stazione** (Stationsrufzeichen) eines Wegs ersetzt auf diesem Weg Ihr eigenes: das dient für ein Award auf HamAward, das das Rufzeichen der Sonderstation verlangt. Standardmäßig gibt es zwei Wege: HamConnect/N1MM und das Stationslog auf 2237 (aus).

> ⚠ Achtung: Schicken Sie keinen Weg an denselben Port, auf dem YA-CONTEST von WSJT-X empfängt: zwei Programme auf demselben Rechner können nicht denselben Port abhören (außer mit Multicast). Eigene QSOs von YA-CONTEST, die zurückkommen, werden ohnehin ignoriert.

**WSJT-X / JTDX / MSHV / NBMODES** (standardmäßig aus, Port 2237): Die Dekodierungen erscheinen im Testo ricevuto (Empfangener Text), die von WSJT-X geloggten QSOs kommen automatisch ins Log («Registrato da …» (Geloggt von …)), mit dem dekodierten Locator, falls der Austausch ihn nicht enthält; dasselbe zweimal angekommene QSO wird verworfen. Die Betriebsart folgt WSJT-X. Ist der Port bereits von einem anderen Programm belegt (JTAlert, GridTracker, ein anderes Logprogramm), verwenden Sie die **Indirizzo multicast** (Multicast-Adresse) 224.0.0.1, dieselbe in WSJT-X (Settings › Reporting › UDP Server): So empfangen alle.

### Online-Score

Der Online-Score veröffentlicht Ihren angegebenen Punktestand während des Contests auf Echtzeit-Ranglisten. **Standardmäßig ist er aus**: YA-CONTEST sendet nichts, bis Sie ihn einschalten.

**Wie man ihn einschaltet.** Auf zwei Arten, nach Wahl:

- nur für einen Contest: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Einstellungen › Daten und Kategorie dieses Contests… › Punktzahl senden) oder **Impostazioni › Rete… › Questo contest** (Einstellungen › Netzwerk… › Dieser Contest);
- für alle Contests: **Impostazioni › Rete… › Tutti i contest** (Einstellungen › Netzwerk… › Alle Contests).

Neue Contests starten immer ausgeschaltet, außer Sie haben **Tutti i contest** (Alle Contests) gewählt.

**Was gesendet wird und an wen.** Alle **n Minuten** (Standard 5, von 2 bis 60) geht eine XML-Nachricht `<dynamicresults>` hinaus, im selben Format wie bei N1MM, Win-Test, DXLog und QARTest. Sie enthält:

- Rufzeichen, Operatoren (nur die Rufzeichen) und Club;
- die Contest-Kategorie: Operator, Unterstützung (ASSISTED oder NON-ASSISTED), Bänder, Leistung, Betriebsart, Sender, Station, Zeit und Overlay;
- CQ- und ITU-Zone, Sektion oder Provinz, DXCC-Präfix und Locator;
- für jedes Band QSOs, Punkte und Multiplikatoren; dann die Summen und den Punktestand.

Das Log wird nicht gesendet: keine gearbeiteten Rufzeichen, keine E-Mail, keine Adresse. Wählen Sie die Server:

| Server | Wie gesendet wird | Konto |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST an `https://contestonlinescore.com/post/`, XML in UTF-8, HTTP-Basic-Authentifizierung | Kostenloses Profil auf contestonlinescore.com/profile: **Nominativo COSB** (COSB-Rufzeichen) und **Password COSB** (COSB-Passwort). Das Hauptrufzeichen authentifiziert auch die anderen Rufzeichen des Profils. |
| **contestscope.com** (ContestScope) | Kein eigener Versand: ContestScope zeigt die bei COSB eingegangenen Punktestände | Das Häkchen schaltet COSB ein. Das ContestScope-Konto braucht man nur für die persönlichen Ansichten (MY RACE, Cockpit). |
| **contest.run** (Live Score von R4WW) | POST an `http://contest.run`, dasselbe XML | Optional. Ohne **utente** (Benutzer) und **password** (Passwort) ist der Versand anonym und während des Contests erscheint das Rufzeichen teilweise verdeckt. Mit einem registrierten Benutzer (kostenlos, muss mit dem Contest-Rufzeichen übereinstimmen) ist der Punktestand geschützt. Die dokumentierte Adresse ist nicht verschlüsselt. |
| **Altri server** (Andere Server) | Einer pro Zeile, dasselbe XML (z. B. `https://hamscore.com/postxml/`), mit gemeinsamem **Utente** (Benutzer) und **Password** (Passwort) | Je nach Server. |

Manche Contests heißen von Server zu Server unterschiedlich, und YA-CONTEST passt die Namen selbst an. Zum Beispiel wird der Contest delle Sezioni ARI zu ARI-SEZIONI. Der IARU R1 VHF wird zu VHF-REG-1 bei COSB und zu REG1-50, REG1-145 oder REG1-432-UP bei contest.run, je nach Band der Kategorie.

**Fehler und Wiederholungen.** Die Leiste zeigt nur dann einen Hinweis, wenn sich das Ergebnis ändert. Die Hinweise sind auf Italienisch: Rufzeichen oder Passwort nicht akzeptiert, Contest geschlossen oder nicht erkannt, Kategorie abgelehnt, Server nicht erreichbar. Ohne Netz oder bei vorübergehend gestörtem Server wird der Versand nach 1, 2, 4… Minuten wiederholt, nie öfter als im gewählten Intervall. Fehler, die sich nicht von selbst lösen, wie ein falsches Passwort oder ein geschlossener Contest, werden erst im nächsten Intervall erneut versucht. Nur der letzte Punktestand zählt: nicht gesendete Zwischenstände werden verworfen. **Ultimo invio** (Letzter Versand) zeigt das Ergebnis und **Invia ora** (Jetzt senden) sendet sofort, mit den bereits gespeicherten Einstellungen.

> ℹ Hinweis: Gegenüber früheren Versionen ist der Versand auf das von contestonlinescore.com dokumentierte Format umgestellt: rohes XML mit Rufzeichen und Passwort. Früher wurde ein Formularfeld ohne Authentifizierung gesendet. Wenn Sie **Invia il punteggio** (Punktzahl senden) eingeschaltet hatten, bleibt die Wahl erhalten und gilt für alle Contests. Beim ersten Start erinnert ein Hinweis daran, COSB-Rufzeichen und -Passwort einzugeben. Wenn Sie es nicht eingeschaltet hatten, bleibt es aus.

> ⚠ Achtung: Manche Regeln begrenzen, was eine NON-ASSISTED-Station während des Contests ansehen darf. ContestScope zum Beispiel blendet die Banddetails je nach angegebener Kategorie aus. Prüfen Sie die Regeln des Contests.

### Sicherung

**Cartella di copia (anche cloud)** (Sicherungsordner (auch Cloud)): zum Beispiel der OneDrive- oder Dropbox-Ordner. Das Log wird alle 10 QSOs und alle 10 Minuten kopiert.

### Club Log

Mit **Invia i QSO a Club Log** (QSOs an Club Log senden) geht jedes gerade geloggte QSO im Contest **DXpedition** an clublog.org; mit **Anche nei contest** (Auch in Contests) in allen Contests. Ohne Netzwerk bleiben die QSOs in der Warteschlange und gehen hinaus, sobald es zurück ist. Benötigt werden **E-mail**, **Password** (besser das «Application Password» von Club Log), **Nominativo del log** (Rufzeichen des Logs) (leer = das der Station) und der **Chiave API** (API-Schlüssel), den Club Log auf Anfrage über seinen Helpdesk vergibt.

**File › Invia tutto il log a Club Log** (Datei › Ganzes Log an Club Log senden) sendet das ganze Log in einer Datei: für den ersten Upload oder nach längerem Netzausfall.

### QRZ.com

**Cerca i nominativi su QRZ** (Rufzeichen bei QRZ suchen): Nach einer kurzen Tipppause erscheinen unter dem Feld Name, Ort, Locator, QSL-Manager und LoTW. Vollständige Daten mit dem XML-Abonnement von QRZ; ohne nur ein Teil. **Invia i QSO al logbook QRZ** (QSOs an das QRZ-Logbook senden) (DXpedition oder auch in Contests) mit dem **Chiave API del logbook** (API-Schlüssel des Logbooks), den man aus den Logbook-Einstellungen auf qrz.com kopiert.

> ℹ Hinweis: In Contests, die Rufzeichendatenbanken verbieten (WRTC), verwendet der Check Partial nur die bereits gearbeiteten Rufzeichen; N+1 und QRZ sind ausgeschaltet.

**LoTW und QRZ nach dem Contest.** **File › Invia i QSO a LoTW e QRZ…** (Datei › QSOs an LoTW und QRZ senden…) sendet die noch nicht übertragenen QSOs des geöffneten Logs an die beiden Plattformen. Das gilt für jeden Contest und für das Stationslog. Kreuzen Sie an, wohin gesendet werden soll, und drücken Sie **Invia** (Senden); unter jedem Eintrag erscheint das Ergebnis, und im Log bleibt vermerkt, was schon übertragen ist.

- **LoTW** läuft über **TQSL** der ARRL, das mit Ihrem Zertifikat installiert sein muss. Wählen Sie die **Station Location** (sie muss zum im Log verwendeten Rufzeichen gehören). Das Passwort des Zertifikats fragt, falls vorhanden, TQSL ab.
- **QRZ.com** verlangt den **Chiave API del logbook** (API-Schlüssel des Logbooks) aus den Logbook-Einstellungen auf qrz.com. Die QSOs werden einzeln übertragen, etwa zwei pro Sekunde: 1000 QSOs dauern rund zehn Minuten. **Ferma** (Anhalten) unterbricht; beim nächsten Mal geht es dort weiter, wo Sie aufgehört haben.

Doppel und QSOs mit «Non contare» (Nicht zählen) werden nicht gesendet. Ein nach dem Senden korrigiertes QSO gehört wieder zu den noch zu sendenden. **Invia di nuovo anche i QSO già inviati** (Auch bereits gesendete QSOs erneut senden) beginnt von vorn: QRZ und LoTW erkennen Dubletten.

### QLog

[QLog](https://github.com/foldynl/QLog) ist das Stationslogbuch von OK1MLG. Mit **Invia i QSO a QLog** (QSOs an QLog senden) (Impostazioni › Rete › QLog (Einstellungen › Netzwerk › QLog)) geht jedes eingetragene QSO auch in das Log von QLog, in allen Contests (Doppel nicht). **File › Invia tutto il log a QLog** (Datei › Ganzes Log an QLog senden) sendet das ganze Log und überspringt die QSOs, die QLog schon hat (gleiches Rufzeichen, Band, Betriebsart und Minute): Es lässt sich wiederholen, ohne Duplikate zu erzeugen. Es gibt zwei **Metodi** (Methoden):

- **Database (qlog.db)** (Datenbank): YA-CONTEST schreibt direkt in die Datei von QLog. **File qlog.db** (Datei qlog.db) leer = die Standarddatei: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Durchsuchen…) für eine andere Datei. Vor dem Schreiben prüft YA-CONTEST die Version des Log-Schemas (getestet bis 45) und die benötigten Spalten: Erkennt es sie nicht, schreibt es nicht und meldet es. Mit eingeschalteter **Copia di sicurezza** (Sicherungskopie) kopiert es vor dem ersten Schreiben jeder Sitzung qlog.db neben das Original (`qlog.db.yacontest-data-ora.bak`, die letzten 5 bleiben erhalten). **Prova** (Test) öffnet die Datei schreibgeschützt und zeigt ihr Schema.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST sendet jedes QSO so, wie WSJT-X es sendet, an die **Indirizzo UDP di QLog** (UDP-Adresse von QLog) (Standard 127.0.0.1:2237; in QLog: Einstellungen › WSJT-X). Das ist die sicherste Methode, solange QLog offen ist: QLog trägt das QSO selbst ein, mit seinem Stationsprofil. Empfängt auch YA-CONTEST von WSJT-X auf 2237, einen der beiden Ports ändern.

Was übertragen wird: Rufzeichen, Datum und Uhrzeit, Frequenz, Band, Betriebsart und Unterbetriebsart, Rapporte, gesendeter und empfangener Austausch (STX/SRX und STX_STRING/SRX_STRING), Locator und Entfernung, falls vorhanden, CONTEST_ID (Cabrillo-Name des Contests), Operator, Rufzeichen und Locator der Station, DXCC-Land, Kontinent, CQ- und ITU-Zonen (aus cty.dat), Leistung, Kommentar. ADIF-Felder ohne eigene Spalte in QLog (wie der vollständige Austausch von YA-CONTEST) kommen in das Feld «fields» von QLog und erscheinen wieder in dessen ADIF-Exporten.

> ⚠ Achtung: Mit der Methode Datenbank und offenem QLog stehen die QSOs sofort in der Datei, aber die Log-Tabelle von QLog aktualisiert sich nicht von selbst: QLog liest die Tabelle neu, wenn du Filter änderst oder suchst, wenn du in QLog ein QSO einträgst oder beim Neustart. YA-CONTEST schreibt nur neue Zeilen und berührt nie die von QLog: **Korrekturen und Löschungen in YA-CONTEST kommen nicht bei QLog an** (mit keiner der beiden Methoden); sie müssen in QLog wiederholt werden.

## 14. Exporte und Einsenden des Logs

Menü **File › Esporta** (Datei › Exportieren):

| Menüpunkt | Datei |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = Tag des ersten QSO), Cabrillo 3 mit Kopf und Kategorie des Contests, der beanspruchten Punktzahl und den QTCs |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | eine Datei pro Band (REG1TEST), nie verschiedene Bänder in derselben Datei: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, im gewählten Ordner; die Betriebsart jedes QSO in SSB/CW ergibt sich aus den beiden Rapporten (2 Ziffern = Fonie, 3 Ziffern = CW): 1 SSB, 2 CW, 3 gesendet SSB und empfangen CW, 4 gesendet CW und empfangen SSB. Für ein gemischtes QSO genügt es, den empfangenen Rapport zu korrigieren |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (QSL-Etiketten (CSV zum Drucken)…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Zusammenfassung der Punktzahl…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSOs, Punkte und Multiplikatoren pro Band, Doppel, QTC, ODX, Punktzahl |

Besonderheiten des Cabrillo, je nach Ausschreibung:

- LOCATION: Staat oder Sektion für USA und Kanada, «DX» für die anderen; für ARI Sezioni und 40/80 der ASC-Code (oder NM);
- RST im Austausch nur, wenn der Contest es vorsieht;
- empfangene laufende Nummer dreistellig («7» → «007»);
- IOTA-Referenzen in der Form mit Bindestrich (EU-031) in Contests mit IOTA-Feld;
- Senderspalte für WRTC und Multi-Two;
- CQ WW RTTY: «DX» für Stationen außerhalb von USA und Kanada; IOTA: CATEGORY-DXPEDITION.

**Importieren.** **File › Importa › Log Cabrillo o ADIF…** (Datei › Importieren › Cabrillo- oder ADIF-Log…) fügt die QSOs dem geöffneten Contest hinzu und überspringt bereits vorhandene (gleiches Rufzeichen, Band, Betriebsart und Uhrzeit). Bei WAE-Contesten werden aus dem Cabrillo-Log (auch aus dem von N1MM) auch die **QTCs** übernommen, empfangene und gesendete, ohne bereits vorhandene zu wiederholen. **File › Importa › Definizione di contest N1MM (.udc)…** (Datei › Importieren › N1MM-Contestdefinition (.udc)…) fügt einen Contest hinzu (gespeichert in `contest` im Profil): Prüfen Sie Punkte und Multiplikatoren, die UDC beschreibt nicht alle.

Das Log wird über die Website des Veranstalters oder per E-Mail eingesandt, mit der exportierten Cabrillo-Datei (oder EDI-Datei).

### EDI-Logs zum Einsenden vorbereiten

**File › Prepara i log EDI per l'invio…** (Datei › EDI-Logs zum Einsenden vorbereiten…) schreibt sofort eine EDI-Datei für jedes gearbeitete Band in `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (mit **Cambia cartella…** (Ordner ändern…) wählen Sie einen anderen), dazu den Bericht `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, und prüft sie so, wie es die Auswerte-Robots tun (IARU/ARI-Robot, VHFcc, UBN-Berichte). Oben die Zusammenfassung pro Band: QSOs, Doppel, Punkte, Punktzahl, ODX, Sektion und Kategorie. Darunter die Hinweise, Band für Band und Fehler zuerst: fehlende, ungültige oder 4-stellige Locatoren; Locator, der von dem in den Datenbanken (Call History, MasterVHF, CALL3, vhf.csv: beide werden angezeigt) oder von dem derselben Station auf einem anderen Band abweicht; Locator gleich Ihrem; Frequenz außerhalb des Bands der Datei; nicht markierte Doppel; QSOs außerhalb der Daten oder länger als die Contestdauer; RST und laufende Nummern fehlend, nicht numerisch, wiederholt oder mit Lücken; Betriebsartcode, der nicht zu den RST passt; ungültige Rufzeichen; unvollständiger Kopf (PCall, PWWLo, PSect, PBand, RName, E-Mail in RHBBS, Operatoren bei Multi-Operator, TName); Punkte, Summen und ODX neu berechnet; ungewöhnliche Entfernungen auf den Mikrowellen. In Europa wird der Locator während des Contests nicht gewechselt: ein mit einem anderen Locator gesendetes QSO oder Dateien verschiedener Bänder mit unterschiedlichem PWWLo sind Fehler. Ein Klick auf einen Hinweis wählt das QSO im Log aus (Doppelklick im Log, um es zu korrigieren); dann **Ricontrolla e riscrivi** (Erneut prüfen und neu schreiben). Ist die Sektion der Ausschreibung nicht gewählt, sagt es das Fenster, und **Dati e categoria…** (Daten und Kategorie…) lässt sie wählen. **Apri cartella** (Ordner öffnen) zeigt die Dateien, die bereit zum Hochladen auf die Website des Contests sind.

Die Prüfung meldet außerdem: nie gesehenes Rufzeichen, fast gleich wie ein bekanntes aus demselben Locator, abweichenden Locator gegenüber dem üblichen einer Station, Rufzeichen mit mehr als 14 Zeichen, Zeilen über 75 Zeichen, Umlaute und Akzente, doppelte oder falsch geordnete Einträge im Kopf.

### Statistik und Logprüfung

**Datei › Statistik und Logprüfung…** erstellt Webseiten zum Veröffentlichen: Punktzahl, QSOs pro Stunde und Band, Kontinente, Multiplikatoren, Länder und eine zoombare Karte mit DXCC-Ländern, Call Areas, Feldern und IOTA-Gruppen. Bei Contests mit Locator gibt es auch die Entfernungen und die weitesten QSOs. Die Seiten lassen sich auch ohne Internet öffnen und unverändert auf jeden Webspace kopieren.

**Der geöffnete Contest**: die Seite Ihres Logs.

**Ein Ordner mit Logs**: Cabrillo-, EDI- oder `.yalog`-Logs mehrerer Stationen, zum Beispiel die beim Veranstalter eingegangenen. Das Programm erkennt den Contest, berechnet die Punktzahlen neu und sucht jedes QSO im Log der Gegenstation. Die Ergebnisse sind:

| Ergebnis | Bedeutung |
|---|---|
| bestätigt | die beiden Logs stimmen überein |
| nicht prüfbar | die andere Station hat kein Log eingeschickt: das QSO zählt |
| Rufzeichen falsch | das QSO steht im Log einer Station mit fast gleichem Rufzeichen: gestrichen |
| Austausch falsch | der geschriebene Austausch ist nicht der gesendete: gestrichen |
| nicht im anderen Log | die andere Station hat ihr Log eingeschickt, aber das QSO fehlt: gestrichen |
| anderes Band | die beiden Stationen haben es auf verschiedenen Bändern geschrieben: gestrichen |
| abweichende Zeit | die beiden Zeiten liegen zu weit auseinander: das QSO zählt, mit einem Hinweis |
| nicht zulässig | außerhalb der Zeit, nicht vorgesehenes Band oder laut Ausschreibung nicht erlaubt: gestrichen |

Zulässige Zeitabweichung und Strafe wählt man im Fenster. Das RST wird nicht verglichen. Die QTC-Zeilen des WAE werden nicht kreuzverglichen. Die Rangliste ist eine Berechnung des Programms, nicht das offizielle Contestergebnis.

**Vergleich von 2–4 Logs desselben Contests**: eine Seite mit Punktzahl und QSOs Stunde für Stunde, QSOs und Multiplikatoren nach Band, Pausen und Stationen, die nur einer gearbeitet hat. Für jede Station sind die verpassten Multiplikatoren aufgeführt, mit Uhrzeit und Rufzeichen dessen, der sie gearbeitet hat. Auch Ihr eigenes Log aus verschiedenen Jahren ist möglich. Die Seite enthält die QSOs aller verglichenen Logs: Veröffentlichen Sie sie nur, wenn deren Ersteller einverstanden sind.

Unter der Karte jeder Station zeigt **Contest nacherleben** die Verbindungen in der Reihenfolge, in der sie zustande kamen; mit dem Schieberegler springt man zu einer bestimmten Uhrzeit.

In CW-Contests führt die Prüfung auch die am häufigsten falsch aufgenommenen Zeichen auf, zum Beispiel 5 als H geschrieben: jedem die eigenen in seinem privaten Bericht, die aller auf der Startseite.

Das Ergebnis landet in `Documenti/YA-CONTEST/statistiche`: der Ordner `sito` ist zum Veröffentlichen; der Ordner `rapporti-privati` enthält eine Datei pro Station mit ihren Fehlern und **darf nicht veröffentlicht werden**: jeder bekommt seine eigene. Auf den Seiten stehen keine Namen, E-Mail-Adressen, Anschriften oder genauen Locator der Station, nur das Feld (JN70).

Die IOTA-Gruppen erscheinen auf der Karte, wenn Sie die Liste heruntergeladen haben (**Einstellungen › Datenbanken**): ausgefüllt die auf dem gewählten Band gearbeiteten, nur mit Umriss die auf anderen Bändern gearbeiteten. Auf den Seiten landen nur die gearbeiteten Gruppen, nicht die Liste.

Dasselbe ohne Fenster, von der Kommandozeile:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

Der erste Befehl braucht nur `--statistiche`, der zweite zwei Logs; der Rest kann wegbleiben.

## 15. Einstellungen, ein Fenster nach dem anderen

### Stazione (Station)

| Feld | Funktion |
|---|---|
| Nominativo (Rufzeichen) | Ihr Rufzeichen |
| Locatore (6 caratteri) (Locator (6 Zeichen)) | für Entfernungen, Azimute und UKW-Contests |
| Zona CQ, Zona ITU (CQ-Zone, ITU-Zone) | bei jeder Änderung aus dem Rufzeichen (cty.dat) abgeleitet; nur ändern, wenn Sie aus einer anderen Zone funken |
| Sezione / stato (ARRL, RAC…) (Sektion / Staat) | Staat oder Sektion für USA und Kanada; alle anderen «DX», das automatisch eingetragen wird |
| Provincia (Provinz) | Kürzel der Provinz (z. B. NA): ARI DX, 40/80, italienische Contests |
| Codice ASC Sezione ARI (ASC-Code der ARI-Sektion) | z. B. C08: kommt ins Feld LOCATION für ARI Sezioni und 40/80; leer = Nichtmitglied (NM) |
| Club e numero socio (Club und Mitgliedsnummer) | für Club-Contests (z. B. INORC 123, MF 456); leer = laufende Nummer |
| Riferimento IOTA (IOTA-Referenz) | nur wenn Sie von einer Insel senden (z. B. EU-031) |
| Potenza (W) (Leistung (W)) | |
| Antenna (Antenne) | |

Mit OK wird der Contest neu geöffnet, und die Punkte werden neu berechnet.

### Radio, keyer e audio (Funkgerät, Keyer und Audio)

**Radio (CAT con Hamlib)** (Funkgerät (CAT mit Hamlib))

| Feld | Standard | Funktion |
|---|---|---|
| Collegamento (Verbindung) | nessuna radio (kein Funkgerät) | Kapitel 10 |
| Radio (Funkgerät) | | Modell aus der Hamlib-Liste |
| Porta COM del CAT (COM-Port des CAT) | | nur für COM/USB-Port |
| Indirizzo IP della radio (IP-Adresse des Funkgeräts) | | nur für LAN |
| Porta di rete (Netzwerkport) | 0 | 0 = Standard (Icom 50001, Kenwood 60000) |
| Utente della radio (Benutzer des Funkgeräts) | | Icom: Benutzer aus dem Netzwerkmenü des Funkgeräts; Kenwood: Administrator oder KNS-Benutzer |
| Password della radio (Passwort des Funkgeräts) | | |
| Audio dalla rete (Audio über das Netzwerk) | aus | Audioempfang und -senden über LAN |
| Account Kenwood (Kenwood-Konto) | amministratore (Administrator) | abgewählt = registrierter KNS-Benutzer (der TS-990S hat nur ein Konto) |
| Velocità (Geschwindigkeit) | 19200 | Baudrate des CAT-Ports |
| Porta condivisa (ponte interno) (Gemeinsamer Port (interne Brücke)) | ein | nötig, wenn CAT, PTT und Tastung auf demselben Port liegen |
| Indirizzo rigctld (rigctld-Adresse) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Hamlib-Ordner) | leer | leer = libhamlib im Programmordner und in den Standardpfaden |

**Trasmissione** (Senden)

| Feld | Standard | Funktion |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (Verzögerung PTT → CW (ms)) | 50 | 0–1000 |
| Ritardo PTT → RTTY (ms) (Verzögerung PTT → RTTY (ms)) | 150 | 0–2000 |
| Coda del PTT (ms) (PTT-Nachlauf (ms)) | 30 | 0–2000 |
| Porta PTT (DTR/RTS) (PTT-Port (DTR/RTS)) | leer | Kapitel 10 |
| Manipolazione CW (CW-Tastung) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (CW- / Winkeyer-Port) | leer | leer = Port des PTT, wenn PTT auf DTR/RTS eines anderen Ports liegt (Interface mit zwei Leitungen: DTR = CW, RTS = PTT), sonst Port des CAT |
| Velocità CW (WPM) (CW-Geschwindigkeit (WPM)) | 28 | 10–60; danach mit Bild↑/Bild↓ änderbar |
| Peso del CW (CW-Gewichtung) | 50 | 25–75 |
| Audio e PTT via TCI (Audio und PTT über TCI) | aus | SunSDR / ExpertSDR: Sprachnachrichten, AFSK und TUNE in RTTY über TCI, PTT eingeschlossen |
| Indirizzo TCI (host:porta) (TCI-Adresse (Host:Port)) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE (Sekunden)) | 5 | 1–60 |
| Numeri tagliati in CW (Abgekürzte Zahlen in CW) | solo 5NN (nur 5NN) | «solo 5NN», «5NN, 0 → T», «5NN, 0 → T, 9 → N» in der gesendeten laufenden Nummer (z. B. 001 → TT1) |
| Trasmissione RTTY (RTTY-Senden) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (FSK-Port) | leer | Kapitel 8 |
| Tono mark (Hz) (Mark-Ton (Hz)) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Filtri della radio** (Filter des Funkgeräts)

| Feld | Standard | Funktion |
|---|---|---|
| Filtro per ogni modo (Filter für jede Betriebsart) | ein | bei jedem Wechsel der Betriebsart übernimmt das Funkgerät das Filter dieser Betriebsart |
| CW, stretto / largo (Hz) (CW, schmal / breit (Hz)) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, schmal / breit (Hz)) | 250 / 500 | 200–3000, um die Töne herum |
| SSB, stretto / largo (Hz) (SSB, schmal / breit (Hz)) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (CW-Empfang)

| Feld | Standard | Funktion |
|---|---|---|
| Decodificatore CW (CW-Decoder) | ein | CW-Text aus dem Audioeingang |
| DeepCW | ein, wo vorhanden | ausgegraut, wenn Modell oder ONNX Runtime fehlen (Paket Windows 7) |
| Numeri abbreviati (Abgekürzte Zahlen) | ein | in der empfangenen laufenden Nummer N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (CW-Filter des Funkgeräts (Hz)) | 500 | Breite, die gilt, wenn das Funkgerät seine eigene nicht meldet: Der Decoder sucht dort, und der Wasserfall zeigt sie |
| Pitch CW (Hz) (CW-Tonhöhe (Hz)) | 600 | am Funkgerät eingestellte CW-Empfangstonhöhe |
| Nominativo dal decodificatore (Rufzeichen aus dem Decoder) | an | in S&P kommt das erkannte Rufzeichen von selbst ins leere Feld; in RUN wird es nur vorgeschlagen |
| Decodifica guidata da MASTER.SCP e call history (Durch MASTER.SCP und Call History geführte Dekodierung) | ein | Rufzeichen des Decoders und der Skimmer (CW und RTTY) mit MASTER.SCP, Call History, Log und Bandmap verglichen; unsichere mit «?», empfangener Text nie umgeschrieben |
| Skimmer audio (banda passante del ricevitore) (Audio-Skimmer (Durchlassbereich des Empfängers)) | an | decodiert alle CW-Signale im Filter des Funkgeräts gleichzeitig und setzt sie in die Bandmap (SKM) |
| Canali dello skimmer audio (Kanäle des Audio-Skimmers) | 8 | gleichzeitig decodierte Signale (1–16) |
| SNR minimo dello skimmer audio (dB) (Mindest-SNR des Audio-Skimmers (dB)) | 10 | 4–30; niedriger = mehr schwache Signale, aber mehr Fehler |

**Audio**: **Ingresso (dalla radio)** (Eingang (vom Funkgerät)) und **Uscita (verso la radio)** (Ausgang (zum Funkgerät)), standardmäßig die Standard-Soundkarten. Dann die **riduzione del rumore in SSB** (Rauschunterdrückung in SSB) (RNNoise, standardmäßig aus), der **Uscita per l'ascolto** (Ausgang zum Hören) (Kopfhörer oder Lautsprecher **des PCs**: Das bereinigte Audio ist nur dort zu hören, nicht am Funkgerät), die **Miscela** (Mischung) (70 %) und die **Riserva audio** (Audioreserve) (30 ms): Kapitel 9.

**Schermo** (Bildschirm): **Disegno software** (Software-Rendering) bei schwarzem Fenster, Flackern oder Hängern mit alten Grafiktreibern; wirkt ab dem nächsten Start.

**Amplificatore** (Endstufe): Modello (Modell), Porta COM dell'ampli (COM-Port der Endstufe), Velocità (Geschwindigkeit) (0 = Standard des Modells), Indirizzo IP (IP-Adresse) (Endstufe im Netzwerk; leer = COM-Port), Porta di rete (Netzwerkport) (0 = Standard), Banda automatica (Automatisches Band) (standardmäßig ein).

**SO2R (dispositivo OTRSP)** (SO2R (OTRSP-Gerät)): Dispositivo (Gerät, Standard keines), Porta COM del dispositivo (COM-Port des Geräts), Velocità (Geschwindigkeit) (9600), Cuffie (Kopfhörer, Standard nur das Funkgerät mit dem Fokus), Banda al dispositivo (Band an das Gerät) (aus) und die Schaltfläche **Prova manuale…** (Manueller Test…). Einzelheiten in Kapitel 10, «SO2R: OTRSP-Gerät».

**Antennenrotoren**: eigenes Fenster (**Einstellungen › Antennenrotoren…**), mit dem Reiter Optionen und vier Reitern Rotor (Kapitel 10).

### Rete (Netzwerk)

| Abschnitt | Felder |
|---|---|
| Cluster / RBN / skimmer | Cluster (Liste oder eigene Adresse), Indirizzo tuo n. 1 e n. 2 (Eigene Adresse Nr. 1 und Nr. 2), Connetti all'avvio (Beim Start verbinden) |
| Altri programmi (Andere Programme) | Messaggi UDP come N1MM (UDP-Meldungen wie N1MM), Destinazione (Ziel) und RadioInfo subito oltre (Hz) (RadioInfo sofort ab (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Porta UDP (UDP-Port), Indirizzo multicast (Multicast-Adresse) |
| Punteggio online (Online-Score) | Questo contest (Dieser Contest), Tutti i contest (Alle Contests), Ogni (minuti) (Alle (Minuten)), contestonlinescore.com mit Nominativo und Password COSB (COSB-Rufzeichen und -Passwort), contestscope.com, contest.run mit Utente (Benutzer) und Password, Altri server (Andere Server) mit Utente und Password, Ultimo invio (Letzter Versand) und Invia ora (Jetzt senden) |
| Backup (Sicherung) | Cartella di copia (Sicherungsordner) |
| Club Log | Invia i QSO (QSOs senden), Anche nei contest (Auch in Contests), E-mail, Password, Nominativo del log (Rufzeichen des Logs), Chiave API (API-Schlüssel) |
| QRZ.com | Cerca i nominativi (Rufzeichen suchen), Utente (Benutzer), Password, Invia i QSO al logbook (QSOs an das Logbook senden), Anche nei contest (Auch in Contests), Chiave API del logbook (API-Schlüssel des Logbooks) |
| QLog | Invia i QSO a QLog (QSOs an QLog senden), Metodo (Methode: Database oder UDP), File qlog.db und Sfoglia (Durchsuchen), Copia di sicurezza (Sicherungskopie), Schemi più recenti (Neuere Schemas), Indirizzo UDP di QLog (UDP-Adresse von QLog), Prova (Test) |
| Multi-operatore (Multi-Operator) | Collega più postazioni (Mehrere Stationen verbinden), Questa postazione (Diese Station), Nome (Name), Indirizzo della principale (Adresse der Hauptstation), Porta TCP (TCP-Port), Parola segreta (Geheimwort), Regole di trasmissione (Senderegeln), Trasmettitore (Sender) |

Die Bedeutung steht in den Kapiteln 11, 12 und 13.

### Macro e messaggi vocali (Makros und Sprachnachrichten)

Abschnitte **Macro CW** (CW-Makros) und **Macro RTTY** (RTTY-Makros) (je 12 Zeilen; im RTTY-Abschnitt auch **A capo automatico** (Automatischer Zeilenumbruch)) und **Fonia (SSB)** (Fonie (SSB)): Kapitel 6 und 9. Das Fenster öffnet sich auch mit Rechtsklick auf eine F-Schaltfläche.

### Die Menüs im Überblick

| Menü | Menüpunkte |
|---|---|
| File (Datei) | Neuer Contest, Log öffnen, Logordner öffnen; **Esporta** (Exportieren: Cabrillo, ADIF, EDI, CSV, QSL-Etiketten, Punkteübersicht); **Importa** (Importieren: Cabrillo- oder ADIF-Log, N1MM-Definition, N1MM-Makros); Ganzes Log an Club Log senden; Ganzes Log an QLog senden; EDI-Logs zur Einsendung vorbereiten; Regelprüfung; Beenden (Alt+E); Statistik und Logprüfung |
| Modifica (Bearbeiten) | Letzte Änderung am Log rückgängig (Ctrl+Shift+Z); Ausgewähltes oder letztes QSO bearbeiten (Ctrl+Shift+S); Ausgewähltes QSO löschen (Entf); Ausgewähltes QSO nicht zählen / wieder zählen (X-QSO); Notiz zum laufenden QSO (Alt+N) |
| Visualizza (Ansicht) | Multiplikatoren nach Band und Betriebsart (Ctrl+M); Betriebsstunden und Pausen (Ctrl+O); Rate-Verlauf (Ctrl+R); Punktestand (Alt+S); Bandmap ein/aus (Ctrl+A); Panadapter (SDRplay / IC-7610); Filter des Funkgeräts schmal / breit (Ctrl+Shift+F); Karte in UKW-Contests ja/nein; Logzeilen (alle, letzte 5, 10, 15, 20); Anordnung der Bereiche; Schriften und Größe; **Tema** (Thema: die sechs NBMODES-Themen sowie Arancione, Verde und Rosso); Bandöffnungen (aus den Spots); Wo man mich hört (RBN) |
| Impostazioni (Einstellungen) | Station; Daten und Kategorie dieses Contests; Funkgerät, Keyer und Audio; Netzwerk; Makros und Sprachnachrichten (mit der Schaltfläche für den Ordner `voce`); **Banche dati** (Datenbanken: cty.dat und MASTER.SCP herunterladen, Ordner `dati` öffnen, IOTA-Liste: Download-Seite und Ordner, Datenbanken neu laden) |
| Aiuto (Hilfe) | Handbuch (Shift+F1; Suche im Text Ctrl+F, nächste Fundstelle F3), Handbuch als PDF, Tastenkürzel (Alt+H); Geänderte Regeln, Regeln jetzt prüfen; Programmaktualisierungen (Jetzt prüfen, Jetzt installieren, automatische Prüfung, Installation beim Schließen, Testversionen); Diagnosedatei; Info und Danksagungen; Ausführliches Protokoll |

## 16. Tastenkürzel

| Taste | Funktion |
|---|---|
| Enter | ESM oder Loggen im CT-Stil (Kapitel 5); nach einem Klick ins Log zurück ins Rufzeichenfeld |
| Ctrl+Enter | loggt, auch wenn ein Feld die Prüfung nicht besteht |
| Leertaste, Tab | nächstes Feld (überspringt das bereits ausgefüllte RST) |
| Shift+Tab | vorheriges Feld |
| Einfg | sein Rufzeichen + Austausch (in Fonie F5 + F2) |
| + | CT-Stil: F3 (TU) und loggt |
| F1–F12 | CW/RTTY-Makros oder Sprachnachrichten |
| Esc | stoppt die Sendung (auch TUNE und die Warteschlange der Sprachnachrichten), egal wo der Fokus ist |
| Ctrl+F1 / Ctrl+F2 | Betriebsart vor / zurück unter denen des Contests (wie in QARTest) |
| Alt+F1 / Alt+F2 | Band vor / zurück unter denen des Contests |
| Alt+F9 / Alt+F10 | CW-Geschwindigkeit −2 / +2 WPM |
| Ctrl+T | Tune (nur in CW) |
| Ctrl+Pos1 / Ctrl+Ende | erstes / letztes QSO des Logs |
| Alt+E | beendet das Programm |
| Ctrl+A | blendet die Bandmap / den Cluster ein oder aus |
| Ctrl+O | Betriebsstunden und Pausen (Kapitel 5) |
| Ctrl+B / Ctrl+Shift+B | dreht die Rotoren des Bandes zur Station / hält alle Rotoren an |
| Ctrl+Shift+F | Filter des Funkgeräts schmal / breit in CW, RTTY und SSB (Kapitel 10) |
| Ctrl+Shift+N | Rauschunterdrückung in SSB (RNNoise) ein / aus; nur über die am PC angeschlossenen Kopfhörer zu hören (Kapitel 9) |
| Alt+F3 | Spot an den Cluster für das Rufzeichen im Feld (oder für das letzte QSO) |
| Ctrl+Alt+F3 (AltGr+F3) | Self-Spot: das eigene Rufzeichen auf der aktuellen Frequenz (prüfen, ob die Ausschreibung es erlaubt) |
| Alt+T | Befehl an den Cluster |
| Alt+N | Notiz zum laufenden QSO (bleibt im Log) |
| Ctrl+Shift+S | bearbeitet das ausgewählte oder das letzte QSO (gesendete laufende Nummer) |
| Alt+R / Alt+S / Alt+Z / Alt+M | holt den Bereich Punti (Punkte) nach vorn (Rate, Übersicht, Zonen, Multiplikatoren) |
| Ctrl+R | Fenster «Andamento del rate» (Rate-Verlauf) (QSOs pro Stunde, beste 60/10 Minuten, Hochrechnung, Ziel) |
| Ctrl+M | Fenster der Multiplikatoren nach Band und Betriebsart |
| Alt+W | löscht die Eingabezeile |
| Alt+U | RUN / S&P |
| Ctrl+Shift+Z | macht die letzte Änderung am Log rückgängig |
| Ctrl+Z | QTC-Sitzung (WAE-Contests): Empfang, dann Senden, dann geschlossen |
| Alt+Q | QTC-Fenster des WAE: Empfang oder Senden der Serie von außerhalb Europas |
| Shift+Alt+Q | fragt «QTC?» in CW oder RTTY |
| Ctrl+K, Alt+K | in CW die CW-Tastatur; in RTTY das Freitextfeld |
| Ctrl+↑ / Ctrl+↓ | vorheriger / nächster Spot, der kein Doppel und nicht durch die Filter ausgeblendet ist (wechselt auf S&P; nicht beim Senden) |
| Bild↑ / Bild↓ | CW-Geschwindigkeit ±2 WPM |
| Ctrl+Bild↑ / Ctrl+Bild↓ | RIT ±100 Hz |
| Alt+L | Rotor zur Station |
| Alt+Shift+L | Rotor, langer Weg |
| Entf (im Log) | löscht das ausgewählte QSO |
| Alt+H | Fenster der Tastenkürzel (auch **Aiuto › Tasti rapidi** (Hilfe › Tastenkürzel)) |

**Comandi nel campo nominativo** (Befehle im Rufzeichenfeld) (wie in QARTest: eintippen und mit Enter bestätigen):

| Befehl | Wirkung |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | wechselt die Betriebsart |
| BM | blendet die Bandmap ein oder aus (= Ctrl+A) |
| RPT / NORPT | automatischer CQ ein / aus: mit RPT ein, im RUN, startet F1 (oder Enter bei leerem Feld) den CQ, der sich nach einer Pause von 3 s ab Ende der Meldung von selbst wiederholt; er stoppt, sobald ein Rufzeichen geschrieben wird, mit Esc, mit einem anderen Makro, beim Wechsel auf S&P oder mit NORPT |
| RPTn | wie RPT mit einer Pause von n Sekunden (z. B. RPT5), die als Einstellung erhalten bleibt |
| CWABBREV oder CWA | abgekürzte Ziffern in der CW-Seriennummer, jeder Befehl geht einen Schritt weiter: keine → 0 = T → 0 = T und 9 = N |
| NOCWABBREV oder NOCWA | CW-Seriennummer mit Ziffern (599 bleibt 5NN) |
| LEADINGZERO oder LZ / NOLEADINGZERO oder NOLZ | CW-Seriennummer mit oder ohne führende Nullen (001 / 1) |
| IMPORTCAB | importiert ein Cabrillo- oder ADIF-Log |
| RUN / MULT | Multi-OP: dieser PC ist RUN (TX1) oder MULT (TX2) |
| OPON | wechselt den aktuellen Operator (wird in die QSOs eingetragen) |
| CLEARLOG | löscht alle QSOs des Logs, nachdem zur Bestätigung CANCELLA eingegeben wurde |
| SAVELOGX | Kopie des Logs ins Stammverzeichnis von Laufwerk X (nur Windows), z. B. SAVELOGE |
| eine Zahl | QSY: Frequenz in kHz (oder nur die kHz innerhalb des aktuellen Bands) |

| Maus | Wo | Funktion |
|---|---|---|
| Klick / Rechtsklick | Betriebsarttaste | nächste Betriebsart (auf KW auch RTTY) / alle Betriebsarten |
| Rechtsklick | F-Schaltfläche | öffnet das Makro dieser Taste |
| Klick | Band in der Leiste | QSY auf dieses Band |
| Klick / Ctrl+Klick | Status der Endstufe | OPER/STBY / Alarme zurücksetzen |
| Doppelklick | Logzeile | bearbeitet das QSO |
| Klick | Rufzeichen im Check partial | ins Rufzeichenfeld |
| Klick | Spot | QSY, Rufzeichen, S&P |
| Klick / Shift+Klick / Rechtsklick | Testo ricevuto (Empfangener Text) | Rufzeichen / Austausch / Buchstaben ↔ Ziffern |
| Rechtsklick | Empfangener Text in CW, oder abseits der Wörter in RTTY | Menü «Text löschen» |
| Rechtsklick | Bandmap | entfernt den Spot unter der Maus, die des Bandes oder alle |
| Klick auf − und +, Mausrad | CW-Geschwindigkeit neben TUNE | ±1 WPM |
| Klick, Mausrad | Wasserfälle | Kapitel 7 und 8 |

## 17. Ausschreibungen: monatliche Prüfung und enthaltene Contests

### Enthaltene Contests

Die Definitionen sind 303 JSON-Dateien in `data/contests/`; die vollständige Liste mit Cabrillo-Code, Betriebsarten und Status der Regeln steht in `docs/CONTEST.md`. Jede Definition stammt aus der offiziellen Ausschreibung; die mit «da verificare» (zu prüfen) markierten (etwa fünfzig) müssen vor dem Contest mit der Ausschreibung abgeglichen werden. Die Listen der zulässigen Werte (Provinzen, Staaten, Sektionen, Counties…) liegen in `data/lists/`; im selben Ordner können `.sec`-Dateien von N1MM und `.mlt`-Dateien von QARTest ergänzt werden.

### Monatliche Prüfung

Einmal im Monat, zwei Minuten nach dem Start und ohne zu stören, lädt das Programm die offiziellen Seiten der Ausschreibungen herunter (301 Contests haben die Adresse) und vergleicht sie mit dem letzten Mal. Die erste Prüfung hält nur den Ausgangszustand fest.

- **Aiuto › Controlla adesso i regolamenti** (Hilfe › Ausschreibungen jetzt prüfen): sofortige Prüfung (einige Minuten).
- **Aiuto › Regolamenti cambiati…** (Hilfe › Geänderte Ausschreibungen…): Datum der letzten Prüfung und die Contests, deren Seite sich geändert hat; Klick auf eine Zeile öffnet die offizielle Seite. Prüfen Sie die Ausschreibung erneut und, falls nötig, Punkte und Multiplikatoren.

Gibt es geänderte Ausschreibungen, meldet es eine Nachricht in der unteren Leiste.

## 18. Probleme und Diagnosedateien

### Fehler

Fehler werden in `errori.log` im Ordner `diagnosi` des Profils geschrieben (**Aiuto › Apri cartella della diagnosi** (Hilfe › Diagnoseordner öffnen)). Ab 2 MB wird die Datei zu `errori.log.1`, und eine neue wird angelegt.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Hilfe › Diagnosedatei erstellen (zum Senden an die Entwickler)…) speichert ein Zip am gewählten Ort, mit:

- `sistema.txt`: Version, System, Prozessoren, AVX2, Audio, DeepRTTY, DeepCW, Contest, QSOs, Datenbanken, Funkgerät;
- `errori.log` (und `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: die Einstellungen ohne Passwörter, Schlüssel, E-Mail-Adressen, Benutzer und Adressen.

Nichts wird automatisch gesendet: Das Zip schicken Sie selbst, wenn Sie möchten.

### Ausführliches Protokoll

**Aiuto › Registro dettagliato › Acceso** (Hilfe › Ausführliches Protokoll › Ein) schreibt in `dettaglio.log` (Ordner `diagnosi`), was das Programm tut, mit Zeiten und Fehlern. Es ist standardmäßig aus: Schalten Sie es ein, wiederholen Sie das Problem und erstellen Sie die Diagnosedatei. Im selben Menü wählen Sie die Themen (Funkgerät, Audio, Netzwerk, Panadapter, Contest) und löschen das Protokoll.

Das Thema **Alle Spots und die Bandmap** schreibt jede Cluster-Zeile, die verworfenen Spots mit Grund, die verschobenen Stationen, die SSB?-Markierungen und die Klicks. Das sind viele Zeilen: Wenn Sie sie nicht brauchen, schalten Sie es aus.

Die Zeiten sind in UTC, und gleiche, dicht aufeinanderfolgende Zeilen werden gezählt. Es bleiben höchstens 4 Dateien zu 5 MB. Passwörter, Schlüssel und E-Mail-Adressen werden entfernt und der Locator auf 6 Zeichen gekürzt; Rufzeichen und gesendete Nachrichten bleiben.

Öffnet sich das Programm nicht, starten Sie es mit `--verboso`: Es protokolliert alles vom ersten Augenblick an, nur für dieses eine Mal. Das VHF-Modul schreibt in `dettaglio-vhf.log`.

### Häufige Probleme

| Problem | Was tun |
|---|---|
| «Hamlib non trovata» (Hamlib nicht gefunden) | Windows: Hamlib ist im Paket; Linux: `libhamlib4` installieren; macOS: Hamlib aus Homebrew; oder den **Cartella di Hamlib** (Hamlib-Ordner) eintragen |
| «La porta del CAT è aperta da Hamlib» (Der CAT-Port ist von Hamlib geöffnet) | **Porta condivisa (ponte interno)** (Gemeinsamer Port (interne Brücke)) einschalten, um DTR/RTS auf demselben Port zu nutzen |
| der serielle Port öffnet sich unter Linux nicht | den Benutzer zur Gruppe `dialout` hinzufügen |
| RTTY in FSK sendet nicht | FSK-Port und -Leitung prüfen oder AFSK wählen |
| «WSJT-X non collegato» (WSJT-X nicht verbunden) | Port 2237 wird von einem anderen Programm benutzt: Multicast-Adresse 224.0.0.1 verwenden |
| CW-Decoder nicht verfügbar | der Audioeingang ist eventuell belegt: Das Programm versucht es 5-mal; den Audio-**Ingresso** (Eingang) prüfen |
| schwarzes Fenster, Flackern, Hänger | **Disegno software** (Software-Rendering) in Radio, keyer e audio; oder mit `--render=software` starten (oder `--render=wgl` für OpenGL) |
| der PC ist mit Decoder C langsam | der leichte Modus startet automatisch auf PCs ohne AVX2 mit 1–2 Prozessoren; die Variable `YA_DEEPRTTY=low` erzwingt ihn, `full` schaltet ihn ab |
| «Nessuna banca dati» (Keine Datenbank) | Master.dta, MASTER.SCP oder Call History in den Ordner `dati` kopieren oder MASTER.SCP über das Menü herunterladen |
| «Cluster non collegato» (Cluster nicht verbunden) | einen Knoten wählen und **Connetti all'avvio** (Beim Start verbinden) einschalten; das Rufzeichen muss in Stazione (Station) eingetragen sein |

### Tests ohne Funkgerät

Die Umgebungsvariablen `YA_RTTY_WAV` und `YA_CW_WAV` mit dem Pfad einer WAV-Datei dienen als Audio des Funkgeräts, in Echtzeit und in Schleife: Damit lassen sich die RTTY- und CW-Decoder ohne Funkgerät testen.

## 19. Lizenz und Danksagungen

YA-CONTEST ist freie Software: GNU General Public License v3.0 oder später (Datei `LICENSE`). Keine Gewährleistung. Autor: IC8TEM.

| Teil | Danksagungen |
|---|---|
| RTTY-Engine | IonoTTY von OK2ZAW (GPL-3) |
| Decoder C | DeepRTTY von e04, ausgeführt wie in IonoSpotter |
| CW-Decoder und -Wasserfall | CWKey von IZ0JNY (GPL-3), Mitentwicklung IC8TEM; Farbpalette aus IP-TRX-CTRL von IC8TEM |
| DeepCW | Netz von e04 (deepcw-engine, MIT), C#-Portierung von IZ0JNY, mit ONNX Runtime (MIT, Microsoft) |
| CAT und Rotoren | Hamlib (LGPL-2.1) |
| Rotoren und CALL3 | Ideen und Treiber aus YA-ROT von IC8TEM |
| Icom im Netzwerk | Portierung von wfview (GPL-3), seinerseits basierend auf kappanhang (HA2NON, ES1AKOS, W6EL) |
| Scope von Kenwood und Yaesu | Befehlshandbücher von Kenwood; Formate (nur die Daten) aus wfview und n1mm-scope-bridge von N0RC (GPL-3), Yaesu_ACC_Spectrum von MM5AGM (GPL-3), open890 und ts890-n1mm-spectrum von G4IVV (MIT) |
| Remote-Station IP-TRX-CTRL | Protokoll, Verschlüsselung, Kopplung, Codec und Icom-Scope übernommen aus IP-TRX-CTRL von IC8TEM (AGPL-3.0, vom Autor in YA-CONTEST unter GPL-3.0 wiederverwendet) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), nach libopus von Xiph.Org und anderen |
| Italab | aus PC Controller 1K von IC8TEM |
| Dank an | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Audio | miniaudio |
| Rauschunterdrückung in SSB | RNNoise 0.1.1 von Jean-Marc Valin, Xiph.Org und Mozilla (BSD-3-Clause, Datei `RNNOISE-BSD.txt`) |
| Länder | cty.dat von AD1C (country-files.com) |
| CQ- und ITU-Zonen | HB9HIL/hamradio-zones-geojson (MIT) |
| Karte der Statistik | Küsten und Grenzen von Natural Earth (gemeinfrei); Kartenstil und Call Areas aus YA-PROP von IC8TEM (GPL-3), Gebiete abgeleitet von der Website von Tim Makins EI8IC |
| Senden an QLog | Format der Datenbank und der UDP-Meldungen abgeleitet aus dem Code von QLog von OK1MLG (GPL-3) |
| Oberfläche | Avalonia (MIT); Schriften Inter und Roboto Mono (SIL Open Font License) |
| Ideen für RTTY | MMTTY (AFC, ATC, Wasserfall), 2Tone von G3YYD (Raised Cosine, Stummschalten eines Tons, Repeat Match) |
| Sprachnachrichten | wie WavPTT |
| VHF-Modul | ON4KST-Chat und Aircraft Scatter aus NBMODES-IC8TEM (GPL-3, IC8TEM); Format des ON4KST-Protokolls aus KST4Contest von DO5AMF (GPL-3); UDP-Format von AirScout von DL2ALF; Bänder aus dem Namen im Chat, Idee und Beispiele aus wtKST von DL2ALF und DL8AAU (GPL-3); Gelände Copernicus DEM (DLR, Airbus, EU/ESA) |
| Inspiration | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Contest-Regeln | aus den offiziellen Ausschreibungen der Veranstalter |

**Aiuto › Informazioni e crediti** (Hilfe › Info und Danksagungen) zeigt Version und Danksagungen im Programm.

## 20. VHF-Modul: ON4KST-Chat und Aircraft Scatter

Das VHF-Modul ist ein zweites Programm, **YA-CONTEST-VHF**, gedacht für einen zweiten Bildschirm bei VHF/UHF-Contesten. Es wird zusammen mit YA-CONTEST installiert (im Startmenü: «YA-CONTEST VHF»), startet aber nur, wenn YA-CONTEST bereits läuft: sonst erscheint ein Hinweis und es schließt sich. So bleibt das Hauptprogramm schlank.

> ℹ Hinweis: Die Verbindung zwischen den beiden Programmen ist lokal (127.0.0.1, Port 12071). Sie wird eingeschaltet unter **Impostazioni › Rete e cluster… › Collegamento modulo VHF** (Einstellungen › Netzwerk und Cluster… › Verbindung zum VHF-Modul) (standardmäßig an).

### Was es von YA-CONTEST übernimmt

- Ihr Rufzeichen und Ihren Locator, den Contest und seine Bänder;
- das Log: wen Sie schon gearbeitet haben und auf welchen Bändern;
- das Band des Funkgeräts;
- das Rufzeichen, das Sie gerade im Feld schreiben: ist es im Chat, wird es zur gewählten Station.

Aus dem Modul können Sie das gewählte Rufzeichen an YA-CONTEST schicken (**Metti nel campo** (Ins Feld setzen) oder Doppelklick auf den Benutzer) und den Rotor auf ihn drehen (**Gira il rotore** (Rotor drehen)); aus den Skeds auch Frequenz und Betriebsart (siehe **Sked** weiter unten).

### ON4KST-Chat

Nötig ist ein Konto auf on4kst.org (Rufzeichen und Passwort). Tragen Sie sie in den **Impostazioni…** (Einstellungen…) des Moduls ein; das Passwort wird im Klartext übertragen, verwenden Sie also eines nur für den Chat. Der Raum wird anhand des Bands automatisch gewählt (50/70 MHz, 144/432 MHz, Mikrowellen…) oder von Hand.

- Links die Nachrichten: orange die an Sie, gelb die der gewählten Station, grau Ihre eigenen.
- Rechts die Benutzer mit Locator, IARU-Entfernung in km, Azimut, nächstem Aircraft-Scatter-Fenster (✈) und bereits gearbeiteten Bändern. **Grün**, wer auf dem aktuellen Band noch zu arbeiten ist, **grau**, wer schon gearbeitet ist; kursiv, wer abwesend ist. **Nascondi già collegati** (Bereits gearbeitete ausblenden) nimmt sie aus der Liste. Viele schreiben die Bänder in den Namen («Ronny 2m-9cm», «23/13/6/3», «SWL»): Das Modul zeigt sie nach einem «+» und in **Hellblau** jene, die nur andere Bänder angeben. Über der Liste wählen Sie die Reihenfolge (Rufzeichen, Azimut, Entfernung), die größte Entfernung in km, **Nascondi assenti** (Abwesende ausblenden) und **Solo questa banda** (Nur dieses Band); wer keine Bänder angibt, bleibt immer in der Liste.
- **Enter** sendet die Nachricht; mit **Diretto alla stazione scelta** (An die gewählte Station) wird daraus ein «/cq RUFZEICHEN …» nur für sie.

> ⚠ Achtung: Das Modul schreibt nie von selbst in den Chat: jede Nachricht geht von Ihnen aus.

### Sked

Unter den Benutzern befindet sich der Bereich **Sked**. Das Modul liest die Nachrichten zwischen Ihnen und einer anderen Station (direkt oder öffentlich mit Ihrem Rufzeichen) und erkennt Sked-Vorschläge mit Frequenz und Uhrzeit, zum Beispiel «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Es versteht die Sked-Wörter (Vorschläge, Bestätigungen, «danke für das QSO», Absagen, «in 5 Minuten», «jetzt») auf Englisch, Italienisch, Deutsch (auch Schweizer, österreichisches und luxemburgisches), Französisch (auch belgisches), Niederländisch/Flämisch, Dänisch, Schwedisch, Norwegisch, Isländisch, Finnisch, Estnisch, Lettisch, Litauisch, Polnisch, Tschechisch, Slowakisch, Slowenisch, Kroatisch, Serbisch, Bosnisch, Montenegrinisch, Mazedonisch, Bulgarisch, Russisch, Ukrainisch, Belarussisch, Rumänisch, Ungarisch, Albanisch, Griechisch, Türkisch, Spanisch, Katalanisch, Galicisch, Baskisch, Portugiesisch, Maltesisch, Irisch, Walisisch, Georgisch und Armenisch (auch in lateinischen Buchstaben und ohne Akzente geschrieben). Für jedes Sked: UTC-Zeit, Rufzeichen, Locator (aus der Nachricht oder der Benutzerliste), Frequenz, Band, Betriebsart und Status.

| Status | Wann |
|---|---|
| proposto (vorgeschlagen) | eine der beiden Stationen hat Frequenz und Uhrzeit vorgeschlagen |
| confermato (bestätigt) | ein «ok», «cfm», «rr», «va bene»… ist angekommen (auch in derselben Nachricht wie der Vorschlag) |
| fatto (erledigt) | das QSO mit dieser Station auf diesem Band steht im Log von YA-CONTEST, oder im Chat kam «tnx qso» |
| scaduto (abgelaufen) | 15 Minuten nach der vereinbarten Zeit ohne QSO |

- Eine Minute vor der Zeit wird die Zeile **orange**, zur Zeit **violett** (zwei Minuten lang); über der Liste und in der Meldungszeile von YA-CONTEST erscheint ein Hinweis. Mit **Suono** (Ton) hört man auch den Warnton des Systems.
- **Vai** (Los) (oder Doppelklick auf die Zeile oder Enter): YA-CONTEST geht auf die Sked-Frequenz (die wahre: um den Transverter kümmert sich das Programm), stellt die Betriebsart ein, setzt Rufzeichen und Locator ins Feld und dreht, mit aktivem **Gira il rotore** (Rotor drehen) und konfiguriertem Rotor, die Antenne zur Station. **Shift+Klick** auf Vai (oder der Menüpunkt mit der rechten Taste) dreht über den langen Weg.
- **Nuovo…** (Neu…), **Modifica…** (Bearbeiten…) und **Elimina** (Löschen) (oder die Taste Entf) dienen für Skeds, die per Sprache, Telefon oder in einem anderen Chat vereinbart wurden. Mit der rechten Taste können Sie auch den Status ändern.
- Die Skeds werden pro Sitzung im Ordner `sked` des Profils gespeichert: öffnen Sie dasselbe Log wieder, finden Sie die Liste wieder.

> ℹ Hinweis: Die Erkennung ist vorsichtig: eine Nachricht ohne Frequenz in den Bändern des Contests oder ohne Uhrzeit oder Sked-Wort (sked, QRV, pse, try, ok…) erzeugt nichts. Fehlt ein Sked, fügen Sie es mit **Nuovo…** (Neu…) hinzu.

### Aircraft Scatter

Ist eine Station gewählt, sucht das Modul die Flugzeuge, die in den nächsten 15 Minuten über dem Funkhorizont beider Stationen nahe am Pfad vorbeifliegen (Korridor von 25 km). Für jedes zeigt es Beginn, Dauer, Flug, Flugfläche, Abstand vom Pfad und die Elevation von Ihnen und vom DX aus gesehen. Violett die jetzt offenen Fenster, rot die, die sich innerhalb von 3 Minuten öffnen. **Testo AS in chat** (AS-Text in den Chat) bereitet eine Nachricht mit dem nächsten Fenster vor, zum Durchlesen und Absenden.

**Zona forte** sagt, wie viele Sekunden das Flugzeug sehr nahe an der Linie zwischen den beiden Stationen fliegt, wo die Reflexion viel stärker ist: in der Mitte einer Strecke von 650 km sind das etwa 5 km je Seite auf 144 MHz und 1,7 km auf 432 MHz. **Riflessi laterali (beta)**, in den Einstellungen einzuschalten, hilft, wenn ein Berg die direkte Linie versperrt: es listet Flugzeuge abseits der Linie, die beide Stationen sehen. Beide müssen auf das Flugzeug richten, nicht auf die andere Station; ein Klick auf die Zeile dreht deine Antenne. Der Verlust hat zwei Schätzungen, eine optimistische und eine vorsichtige, weil Messungen noch fehlen. Berge werden nur mit dem Copernicus-Gelände berücksichtigt; bei aktivem AirScout erscheint die Liste nicht.

Die Quellen für die Flugzeuge, in dieser Reihenfolge versucht:

| Quelle | Was nötig ist |
|---|---|
| VRS-Server (Virtual Radar Server) | Adresse, Benutzer und Passwort; **Importa il file .feed di AirScout** (.feed-Datei von AirScout importieren) liest sie aus der Datei, die Sie schon mit AirScout verwenden |
| airplanes.live | ein API-Schlüssel (die Tarife sind heute kostenpflichtig) |
| adsb.fi | nichts: offene Daten, nur für den persönlichen Gebrauch |
| OpenSky | client_id und client_secret Ihres Kontos; die Abfragen verbrauchen Tagesguthaben |

Die Zugangsdaten bleiben in der Datei `modulo-vhf.json` Ihres Profils, auf diesem Computer: sie landen weder in Logs noch in Diagnosedateien.

### AirScout

Wenn Sie AirScout von DL2ALF verwenden, schalten Sie dessen Server in den Optionen von AirScout ein (UDP, Port 9872): das Modul fragt ihn nach dem Pfad zur gewählten Station und zeigt die nächsten Flugzeuge mit ihrem «Potenzial» (100 = jetzt nutzbar, 50 = kann es werden). **Mostra in AirScout** (In AirScout zeigen) öffnet den Pfad auf seiner Karte. Antwortet AirScout 30 Sekunden lang nicht, verwendet das Modul die interne Berechnung.

### Gelände (Copernicus)

Ohne AirScout kann das Modul auch die Sichtverbindung über das Gelände prüfen, Ihre und die des DX zum Flugzeug, mit dem digitalen Modell Copernicus (GLO-90, etwa 90 m; GLO-30 auf Wunsch). Die Kacheln werden nur heruntergeladen, wenn Sie **Scarica il terreno Copernicus** (Copernicus-Gelände herunterladen) einschalten, und nur entlang des Pfads; sie bleiben im Ordner `dem` des Profils. In den **Impostazioni…** (Einstellungen…) wählen Sie auch die Höhe Ihrer Antenne und den k-Faktor (standardmäßig 4/3).

> ℹ Hinweis: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### VHF-Werkzeuge: Tropo, Im Strahl, Mehrband, MS / EME

Unten, neben dem Reiter **Aircraft scatter**, gibt es fünf Hilfsreiter für den Contest. Die Einstellungen stehen am Ende von **Impostazioni…** (Einstellungen…) des Moduls, im Teil «Strumenti VHF» (VHF-Werkzeuge). Der erste, **Ausrichten**, sagt, wohin sich das Drehen der Antenne lohnt: Er addiert in jeder Richtung die Kilometer der noch zu arbeitenden Stationen (ON4KST-Chat, Cluster, Skeds der nächsten 10 Minuten und, mit geringem Gewicht, die Locator-Datenbanken) und stuft kürzlich abgehörte Richtungen herab. **Drehen** oder ein Klick auf die Rose bringt die Antenne dorthin. Die **Hörrunde** geht von einer Richtung zur nächsten, mit den eingegebenen Zeiten (Azimut/Sekunden, z. B. `325/60, 0/60`) oder mit den Werten **Aus besten Richtungen** bzw. **Aus den dichtesten Kleinfeldern**: Sie wartet, solange Sie senden oder ein Rufzeichen im Feld steht, und pausiert, wenn Sie die Antenne anders drehen. Neben jeder Etappe stehen die Stadt und die 6-stelligen Kleinfelder mit den meisten Stationen in dieser Richtung (z. B. «Roma JN61FU 23, JN61GV 23»), gezählt in der Datenbank des IARU-Robots (iaru.oevsv.at) im Umkreis von 750 km um Sie; die Entfernung ändern Sie unter **Kleinfelder bis km**. **Alle Kleinfelder** öffnet die vollständige Liste, Feld für Feld und für alle Länder: Ein Klick dreht die Antenne dorthin. Darunter liegen die Schritte von **±1, ±2, ±5 und ±10** Grad, das **freie Drehen** in beide Richtungen und **STOP**. Mit **Tropo-Vorhersage berücksichtigen** zählen Stationen jenseits von 200 km dort stärker, wo die Tropo offen ist. Gilt ab 144 MHz; auf 50 und 70 MHz mit eigenem Kästchen; auf KW ist es aus. Ohne Rotor bleibt es eine Erinnerung, von Hand zu drehen.

**Tropo** — Vorhersage der troposphärischen Ausbreitung für die nächsten 72 Stunden, berechnet mit der Engine von **LIVETROPOVHF** von IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): die Tropo-Index-Karten von William Hepburn (dxinfocentre.com) und von F5LEN (tropo.f5len.org) werden Farbe für Farbe gelesen und entlang des Großkreises von Ihrem Locator zu den wichtigsten Ländern abgetastet (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Nordafrika…). Im Feld neben **Aktualisieren** wählen Sie die Quelle: beide Karten oder nur eine, oder **eigene (GFS)**, die «Eigene» Vorhersage von LIVETROPOVHF, die das Modul aus den Profilen des GFS-Modells (NOAA) berechnet. Sie deckt etwa 1000 km um Ihr 4-stelliges Feld ab, alle 3 Stunden für 3 Tage, mit demselben Index von 0 bis 10, für 144 MHz. Sie lädt rund 1,5 MB in anderthalb Minuten herunter, nur wenn Sie sie wählen, bei jedem neuen Modelllauf (vier am Tag); antwortet NOAA nicht, wird Open-Meteo versucht. Dünne Ducts in Bodennähe können ihr entgehen.

- Die Tabelle hat eine Zeile pro Richtung (Azimut und Entfernung) und eine Spalte alle 6 Stunden; die Zahl ist der mittlere Index auf dem Pfad, mit den Farben der Legende von Hepburn. «Fino a» (Bis) ist die Entfernung, bis zu der der Mittelwert bei 3 oder darüber bleibt.
- Die Rose links zeigt dieselben Richtungen zu der in **Ora** (Uhrzeit) gewählten Zeit: der farbige Strahl reicht so weit, wie der Duct offen bleibt.
- Oben die beste vorhergesagte Öffnung, mit dem Azimut, auf den die Antenne zu drehen ist, und den zu versuchenden Bändern (Index 2–4: 144; 4–6: auch 432; 6–8: auch 1296; ab 8: Duct, auch Mikrowellen), beschränkt auf die Bänder des Contests.
- Klick auf eine Zeile (oder auf den Strahl): Details und **Gira il rotore** (Rotor drehen) in diese Richtung.
- Die Karten werden so heruntergeladen wie bei LIVETROPOVHF (dieselben Seiten, dieselben Dateien, alle 6 Stunden) und im Ordner `tropo` des Profils aufbewahrt: öffnet man das Modul innerhalb von 6 Stunden erneut, werden sie nicht noch einmal geladen. Wenn Sie den Ordner eines installierten **LIVETROPOVHF** angeben und dort aktuelle Karten liegen (Ordner `Dati`), verwendet das Modul diese, ohne etwas herunterzuladen; **Apri LIVETROPOVHF** (LIVETROPOVHF öffnen) startet das Programm für die vollständige Karte und die Spots in Echtzeit.

> ℹ Hinweis: Der Index ist eine Modellvorhersage: Bestätigen Sie immer mit Baken und mit den Spots des Clusters.

**Nel fascio** (Im Strahl) — wer sich gerade in der Antennenkeule befindet. Der Azimut kommt vom Rotor von YA-CONTEST (mit **Segui il rotore** (Dem Rotor folgen)); ohne Rotor wählen Sie ihn von Hand. Die Strahlbreite pro Band stellt man in **Impostazioni…** (Einstellungen…) ein (Standard 30° auf 144, 20° auf 432, 12° auf 1296).

- Quellen: Benutzer des ON4KST-Chats (fett), Cluster-Spots ab 50 MHz mit Locator (aus dem Kommentar oder aus den Datenbanken), Locator-Datenbanken (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, Call History, aus denselben Ordnern wie YA-CONTEST).
- In Grau die Stationen, die Sie auf dem aktuellen Band schon gearbeitet haben, in Orange mit ★ die neuen Mittelfelder; unten die Liste der neuen Mittelfelder in dieser Richtung. Sortierung nach Punkten (neue zuerst) oder nach Entfernung.
- Ein Klick auf eine Zeile setzt Rufzeichen und Locator in das Feld von YA-CONTEST.

**Multibanda** (Mehrband) — nach jedem QSO erscheinen die höheren Bänder des Contests mit dieser Station: schon gearbeitet oder noch offen, wo sie als aktiv erscheint (ON4KST-Chat gerade jetzt, EME/GHz-Datenbank, Logs früherer Contests im Log-Ordner) und die Punkte (IARU-km). Klick auf ein Band, um die Nachricht vorzubereiten (Standard «QSY 432.200?», änderbar). **Invia in chat e crea gli sked** (Im Chat senden und Skeds anlegen) schickt sie privat im ON4KST-Chat und fügt der Sked-Liste einen Eintrag für jedes offene Band hinzu (das erste in 3 Minuten, dann alle 3); **Solo sked** (Nur Skeds) schreibt nicht in den Chat. Die Bänder, die die Station in ihrem Chat-Namen angibt, sind mit «dichiarata in chat» (im Chat angegeben) markiert.

**MS / EME** — geben Sie den Locator der Gegenstation ein (oder wählen Sie eine Station im Chat).

- Links die nächsten Maxima der wichtigsten Meteorströme (Quadrantiden, Lyriden, Eta-Aquariiden, Tages-Arietiden und Zeta-Perseiden, Südliche Delta-Aquariiden, Perseiden, Draconiden, Orioniden, Leoniden, Geminiden, Ursiden), mit dem jedes Jahr aus der Sonnenlänge berechneten Datum und der ZHR aus dem Kalender der IMO (International Meteor Organization). Klick auf einen Strom, um ihn zu wählen.
- In der Mitte, Stunde für Stunde, die Position des Radianten vom Mittelpunkt der Verbindung aus gesehen und eine Schätzung der Ausbeute (die besten Stunden in Gelb): der Radiant muss über dem Horizont stehen, am besten in mittlerer Höhe und seitlich zum Pfad. Die Seite sagt, in welche Richtung die Antenne um einige Grad zu versetzen ist.
- Rechts der Mond (Azimut und Elevation bei Ihnen und bei der Gegenstation) und die EME-Fenster der nächsten 48 Stunden, also wann der Mond von beiden Stationen aus über der Mindestelevation steht (Standard 5°). Die Mondposition stammt aus LIVETROPOVHF (Genauigkeit etwa 0,3°). Oben stehen außerdem der Doppler Ihres Echos und der mit der Gegenstation sowie **Mond nachführen**, womit der Rotor von YA-CONTEST dem Mond folgt (Kapitel 10, «Rotoren»).

### Panadapter im VHF-Modul

Der Reiter **Panadapter** (unten, neben **Aircraft scatter**) zeigt denselben Panadapter wie YA-CONTEST — Spektrum, Wasserfall, Zoom, feste Skala, Farben, Cluster-Beschriftungen, ON4KST-Chat (in Violett) und Skimmer —, aber auf dem zweiten Bildschirm, zusammen mit dem Chat. **Stacca in una finestra** (In ein Fenster lösen) holt ihn in ein eigenes Fenster; schließt man es, kehrt er in den Reiter zurück.

- **Nur ein Programm zugleich nutzt das SDR.** **Apri il panadapter** (Panadapter öffnen) fordert das SDR von YA-CONTEST an: dort schließt sich der Panadapter (und der CW-Empfang vom SDR), und das SDR öffnet sich im Modul. Öffnen Sie den Panadapter in YA-CONTEST erneut, schließt das Modul seinen, und das SDR geht an das Hauptprogramm zurück; beim Schließen des Moduls wird das SDR frei. Um das SDR immer im Hauptprogramm zu behalten, entfernen Sie das Häkchen bei **Panadapter nel modulo VHF** (Panadapter im VHF-Modul) in **Impostazioni › Radio, keyer e audio… › Panadapter** (Einstellungen › Funkgerät, Keyer und Audio… › Panadapter): das Modul erhält ein Nein mit Begründung.
- **Quelle und Einstellungen** (SDRplay, IC-7610, TCI oder ExtIO, Verstärkungen, Transverter, ZF-Ausgang des Funkgeräts, Verschiebung und Invertierung des IC-7610, Kanäle und Schwelle des Skimmers) bleiben die von YA-CONTEST: das Modul erhält sie mit der Verbindung. Im Modul wählt man nur Wasserfallgeschwindigkeit, Mittelung, Farben, Skala, Spots und Skimmer.
- **Die Klicks führt YA-CONTEST aus**: Klick = QSY, Rechtsklick = Split (TX auf der angeklickten Frequenz; Rechtsklick auf die rote Linie = Split aus), Klick auf eine Beschriftung = QSY und Rufzeichen ins Feld wie in der Bandmap. Es gelten dieselben Regeln wie im Hauptprogramm: keine Aussendung in den Bakensegmenten, kein Befehl während des Sendens.
- **CW- und RTTY-Skimmer**: laufen im Modul auf den I/Q-Daten, die das Modul erhält, mit je einem eigenen Kästchen; die Rufzeichen gehen in die Bandmap von YA-CONTEST (SKM, Baken in Bernstein) und kommen als Beschriftungen auf den Panadapter zurück.

**IC-7610 über 50 MHz.** Der IC-7610 empfängt bis 60 MHz (KW und 6 m). Ab 4 m aufwärts (70, 144, 432 MHz…) braucht man den Transverter des Funkgeräts (**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio** (Einstellungen › Funkgerät, Keyer und Audio… › Transverter › Am Funkgerät)): die Skala zeigt dann die wahre Frequenz (ZF + Oszillator), und die Klicks gehen auf die ZF zurück. Fehlt der Transverter oder bringt sein Oszillator das Band nicht in den Empfangsbereich des Funkgeräts, erscheint anstelle der Skala die Warnung «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 über 50 MHz: Transverter nötig … für das Band …) mit der Schaltfläche **Apri le impostazioni…** (Einstellungen öffnen…) (sie öffnet den Reiter Transverter in YA-CONTEST); der Skimmer hält an, bis die Skala stimmt. Dieselbe Regel gilt im Panadapter von YA-CONTEST.
