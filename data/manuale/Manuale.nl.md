# YA-CONTEST - Gebruikershandleiding

## 1. Wat is YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") is een logger voor HF- en VHF-amateurradiocontests, geschreven door IC8TEM. Het draait op Windows (van Windows 7 SP1 tot Windows 11), Linux en macOS, in C# met .NET 8 en Avalonia. Het is vrije software: GNU General Public License v3.0 of later.

Het programma heeft **één enkel venster**, dat zich aan het scherm aanpast: van een laptop met 1024×768 tot een monitor van 1920×1080 en groter. In het venster staan het log, het roepnaamveld met de uitwisseling, de macro's F1–F12, de check partial, de score, het cluster, de kaart, de ontvangen RTTY- en CW-tekst met de waterval, en het QTC-paneel bij de WAE.

Wat het doet, in het kort:

| Onderdeel | Wat erin zit |
|---|---|
| Contests | 435 contestdefinities in `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE met QTC, RTTY-contests, VHF IARU en ARI, QSO party's…); ook UDC-definities van N1MM kunnen worden geïmporteerd |
| Score | in real time: dubbele verbindingen, multipliers, status van de roepnaam op elke band, afstanden en azimut, rate, ODX |
| Invoer | Enter ESM zoals N1MM of in CT/QARTest-stijl, check partial (Master.dta, MASTER.SCP), N+1, call history, locators, controle van de uitwisseling vóór het loggen |
| Radio | CAT met Hamlib (COM/USB-poort met interne brug, of rigctld), netwerkradio's van Icom en Kenwood TS-890/TS-990 met LAN-audio, PTT, TUNE |
| CW | WinKeyer, DTR/RTS-lijnen, audiotoon of CW via CAT; CW-decoder met horizontale waterval en DeepCW; CW-toetsenbord |
| RTTY | ontvangst met de IonoTTY-engine (decoder A, B en C = DeepRTTY), verticale waterval zoals MMTTY, AFC, ATC, mute van één toon, Repeat Match; zenden in AFSK of FSK |
| SSB | WAV-spraakberichten bewerkt zoals in WavPTT (volume, filter, compressor), letter voor letter samengestelde spraak, TCI |
| Randapparatuur | eindtrappen (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotors (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Netwerk | telnet-cluster met skimmer, UDP zoals N1MM, WSJT-X/JTDX/MSHV, online score, Club Log, QRZ.com, multi-operator met interlock |
| Export | Cabrillo 3, ADIF, EDI (één bestand per band), CSV, QSL-labels, samenvatting; import van Cabrillo, ADIF en EDI |
| Veiligheid van het log | elke QSO wordt direct naar schijf geschreven, ongedaan maken, reservekopie in een map |

**Belangrijkste credits.** RTTY-engine: IonoTTY van OK2ZAW (GPL-3). Decoder C: DeepRTTY van e04. CW-decoder: CWKey van IZ0JNY (GPL-3), mede ontwikkeld door IC8TEM; DeepCW van e04 (MIT) met ONNX Runtime. CAT en rotors: Hamlib (LGPL). Rotorprotocollen en CALL3 uit YA-ROT van IC8TEM. Icom via netwerk: port van wfview. Landen: cty.dat van AD1C. Grenzen van de CQ- en ITU-zones: HB9HIL (MIT). Interface: Avalonia; lettertypen Inter en Roboto Mono. Inspiratie: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). De volledige lijst staat in hoofdstuk 19.

> ⚠ Let op: De contestregels die in de contestlijst als «da verificare» (te controleren) zijn gemarkeerd, moeten vóór de wedstrijd met het officiële reglement worden vergeleken.

## 2. Installatie en eerste start

### Pakketten

.NET hoeft niet te worden geïnstalleerd: elk pakket bevat al alles.

| Pakket | Systeem | Opmerkingen |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bit | Hamlib inbegrepen, met DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bit | installer van hetzelfde pakket |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bit | Hamlib inbegrepen, met DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib inbegrepen, met DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 en later, 32 bit | .NET 6, Hamlib inbegrepen, **zonder DeepCW**. De internetverbindingen gebruiken TLS 1.2: niet getest op Windows 7 |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 en later | installer van hetzelfde pakket. De internetverbindingen gebruiken TLS 1.2: niet getest op Windows 7 |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 en later, 64 bit | .NET 6, Hamlib inbegrepen, **zonder DeepCW**. De internetverbindingen gebruiken TLS 1.2: niet getest op Windows 7 |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bit | Hamlib uit het pakket `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib uit het pakket `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib uit het pakket `libhamlib4`, **zonder DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **zonder DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib via Homebrew; app niet ondertekend |

De pakketten staan op de pagina *Releases* van het project op GitHub.

**Windows.** Met de zip: pak de map uit en start `YA-CONTEST.exe`. Met de installer: volg de pagina's (Italiaans, Engels of Spaans); je kunt kiezen voor een pictogram op het bureaublad. De installer vraagt om beheerdersrechten, of om alleen voor jou te installeren.

**Waarschuwing van Windows bij de eerste installatie.** YA-CONTEST voor Windows heeft geen betaalde digitale handtekening. De eerste keer kan Windows «Uw pc is beveiligd door Windows» tonen met «Onbekende uitgever». Download het programma alleen van de officiële pagina, `https://github.com/ic8tem/YA-CONTEST/releases`. Als je het daarvandaan hebt, klik dan op **Meer informatie** en daarna op **Toch uitvoeren**. Om er zeker van te zijn dat het bestand het gepubliceerde is, open je de opdrachtprompt in de map van het bestand en typ je `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: het getal moet gelijk zijn aan dat naast de bestandsnaam in `SHA256SUMS.txt`, op dezelfde pagina. Is het anders, open het bestand dan niet en download het opnieuw.

**Linux.** Uitpakken en `./YA-CONTEST` starten. Voor de radio is het pakket `libhamlib4` nodig; voor de seriële poorten moet je gebruiker in de groep `dialout` zitten.

**macOS.** Uitpakken; de app is niet ondertekend, dus het systeem vraagt bij de eerste keer openen om bevestiging. Hamlib installeer je met Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Gegevensmappen

Instellingen, logs en databases staan niet in de programmamap, maar in de profielmap:

| Systeem | Profielmap |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux en macOS | `~/.config/YA-CONTEST` |
| Draagbare versie | `profilo` in de programmamap |

In de profielmap:

| Bestand of map | Inhoud |
|---|---|
| `impostazioni.json` | alle instellingen |
| `impostazioni.buona.json` | kopie van de instellingen, gemaakt bij de laatste geslaagde start: wordt vanzelf gebruikt als het bestand beschadigd raakt |
| `impostazioni.illeggibile-DATA.json` | het beschadigde bestand, apart gezet |
| `edi-scritti.json` | dient om de EDI-bestanden te herkennen die met de hand zijn gewijzigd |
| `log` | de logs (`.yalog`) en de gedecodeerde tekst van de dag (`decodifica_AAAAMMGG.txt`) |
| `dati` | databases: Master.dta, MASTER.SCP, call history, CALL3, VHF-bestanden |
| `voce` | opgenomen letters en cijfers voor de samengestelde spraak |
| `WAV` | de bestanden van de spraakberichten |
| `contest` | geïmporteerde contestdefinities (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | gedownloade cty.dat (heeft voorrang op die van het programma) |
| `regolamenti.json` | resultaat van de laatste controle van de reglementen |
| `eccezioni-nominativi.txt` | de landen die jij zelf aan roepnamen hebt gegeven («… is van…», hoofdstuk 5) |

**Draagbare versie.** In het pakket zit het bestand `portable.txt.esempio`. Hernoem het naar `portable.txt`: vanaf dat moment staan instellingen en logs in de map `profilo` naast het programma, bijvoorbeeld op een USB-stick. De installer kopieert `portable.txt` niet.

### Eerste start

1. De eerste keer opent op elke pc **Bande di questa postazione** (Banden van deze positie): vink aan welke je vanaf hier kunt gebruiken. Daarna opent bij een nieuwe installatie de **Verifica guidata** (Begeleide controle): stap voor stap controleert die roepnaam, radio, zenden, audio en de rest (hoofdstuk 15). Als je die hebt uitgezet en de roepnaam ontbreekt, opent het venster **Stazione** (Station): vul roepnaam en locator in.
2. **File › Nuovo contest…** (Bestand › Nieuwe contest…): kies de contest (hoofdstuk 4).
3. **Impostazioni › Radio, keyer e audio…** (Instellingen › Radio, keyer en audio…): aansluiting van de radio, PTT, CW, RTTY, audio.
4. **Impostazioni › Rete…** (Instellingen › Netwerk…): cluster, UDP, online score.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Instellingen › Databases › Bijgewerkte cty.dat en MASTER.SCP downloaden).
6. Voor telefonie: **Impostazioni › Macro e messaggi vocali…** (Instellingen › Macro's en spraakberichten…).

### De databases bijwerken

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** downloadt `cty.dat` van country-files.com (AD1C) en `MASTER.SCP` van supercheckpartial.com. De bestanden komen in het profiel; het programma leest ze meteen opnieuw in, ook tijdens de contest: landen en punten worden opnieuw berekend en het geopende log blijft zoals het is, met zijn functie voor ongedaan maken. Een bericht in de balk onderaan meldt wat is bijgewerkt. De landen die je zelf hebt gecorrigeerd («… is van…») blijven staan.

**Programma-updates.** Bij elke start (na 15 seconden) en daarna elke 6 uur kijkt YA-CONTEST op GitHub of er een nieuwere versie is. Standaard doet het alles zelf en **nooit tijdens de contest**: tijdens de contest zoekt en downloadt het niets, het wacht tot de contest voorbij is (**Controlla adesso** (Nu controleren) werkt altijd). Daarna downloadt het de nieuwe versie op de achtergrond, controleert of het bestand identiek is aan het gepubliceerde (SHA-256 opgegeven door GitHub), meldt het met een tekst onderaan en installeert het **wanneer je het programma sluit**; de volgende keer opent het al bijgewerkt. Als de contest van het geopende log bezig is, of de laatste QSO minder dan een uur geleden is, installeert het niets en wacht het tot de volgende keer dat je afsluit. Hetzelfde geldt als je de pc aan het uitzetten bent. Als vanuit dezelfde map nog een ander exemplaar van YA-CONTEST open is, of de VHF-module die je zelf hebt geopend, wacht de update tot de volgende keer: sluit in dat geval de module vóór het programma. Een module die door het programma is geopend, sluit vanzelf. Het log, de instellingen en het draagbare profiel blijven bewaard. Dezelfde keuzes staan in **Impostazioni › Rete… › Aggiornamento automatico** (Instellingen › Netwerk… › Automatisch bijwerken), met het type installatie en de datum van de laatste controle. Hoe het wordt bijgewerkt, hangt af van hoe je het hebt geïnstalleerd:

| Installatie | Hoe het wordt bijgewerkt |
|---|---|
| Windows met de setup | Bij het sluiten start de nieuwe setup stil (als je voor alle gebruikers had geïnstalleerd, vraagt Windows om beheerderstoestemming). |
| Linux met het .deb-pakket | Met apt, zoals de rest van het systeem: het pakket voegt zelf het ondertekende archief van YA-CONTEST toe, dus de update komt via **Software-updates** of met `sudo apt update && sudo apt upgrade`. De automatische updates van het systeem (unattended-upgrades) laten het ongemoeid, zodat het niet midden in een contest verandert. Bovendien doet het programma het zelf: het downloadt het nieuwe pakket en installeert het bij het sluiten; het systeem vraagt je om het wachtwoord. Als apt het al heeft bijgewerkt, vraagt het niets. |
| Linux: `.rpm`, Arch, Slackware | Het programma downloadt het nieuwe pakket en installeert het bij het sluiten; het systeem vraagt je om het wachtwoord. |
| Draagbare map (zip voor Windows, tar.gz voor Linux, zip voor macOS), `.AppImage`, `YA-CONTEST.app` | Bij het sluiten neemt de nieuwe versie de plaats van de oude in: je eigen bestanden (profiel, portable.txt, logs) worden niet aangeraakt. Als er iets misgaat, komt de vorige versie vanzelf terug. Bij `.AppImage` en `YA-CONTEST.app` blijft de oude ernaast staan, met een naam die eindigt op `.vecchio`, tot de nieuwe is geopend: als de nieuwe niet start, verwijder die dan en haal `.vecchio` uit de naam. De map moet beschrijfbaar zijn; zo niet, dan opent de releasepagina. |

**Hoe lang het duurt.** Het verwisselen van de bestanden is meestal een kwestie van seconden; op een trage of zwaar belaste pc kan het een paar minuten duren. Als je intussen op YA-CONTEST dubbelklikt, opent het niet meteen: het wacht tot het klaar is en opent dan vanzelf, één keer.

**Als het bijwerken wordt onderbroken** (stroomuitval, antivirus), met de map of met de setup van Windows, zet YA-CONTEST bij de eerstvolgende start de vorige versie terug, start opnieuw en meldt het je. Als het helemaal niet opent, vind je in de map `RIPRISTINA-YA-CONTEST.cmd` (`ripristina-ya-contest.sh` op Linux en Mac): dubbelklik erop en de vorige versie komt terug. Dat bestand is er alleen zolang de nieuwe versie nog niet goed is geopend. Bij de setup zet Windows de vorige versie ook zelf terug, de eerste keer dat je je weer aanmeldt; als je voor alle gebruikers had geïnstalleerd, kan het je om toestemming als beheerder vragen.

> ℹ Opmerking: als het Windows-pad een accent bevat (bijvoorbeeld de gebruiker «Nicolò»), werd de automatische update tot en met 0.9.9 niet geïnstalleerd: download deze versie met de hand, de volgende komen vanzelf.

**Aiuto › Aggiornamenti del programma** (Help › Programma-updates) bevat: **Controlla adesso** (Nu controleren); **Installa ora l'aggiornamento scaricato (e riapri)** (De gedownloade update nu installeren (en heropenen)); **Torna alla versione precedente…** (Terug naar de vorige versie…); **Controllo automatico all'avvio e ogni 6 ore** (Automatische controle bij het starten en elke 6 uur) ja/nee; **Scarica da solo e installa alla chiusura** (Zelf downloaden en installeren bij het sluiten) ja/nee (met «nee» opent een venster dat vraagt: **Installa ora e riapri** (Nu installeren en heropenen), **Alla chiusura** (Bij het sluiten), **Più tardi** (Later), **Salta questa versione** (Deze versie overslaan)); **Anche le versioni di prova** (Ook testversies) ja/nee (met «nee» komen alleen de officiële versies).

**Terug naar de vorige versie.** Als een nieuwe versie je niet bevalt, downloadt **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Help › Programma-updates › Terug naar de vorige versie…) de versie die je eerder had, controleert die en zet haar terug; log en instellingen blijven bewaard. De afgekeurde versie wordt niet meer vanzelf geïnstalleerd: het programma wacht op de volgende. Je hebt internet nodig en verder terug dan 0.9.5 gaat niet. Als je met de nieuwe versie logs hebt geopend, maak er dan eerst een kopie van. Bij de Linux-pakketten downloadt het programma het bestand en geeft het je het commando dat je moet typen.

**Linux-pakketten.** Het systeem vraagt om het wachtwoord (polkit, commando `pkexec`), niet YA-CONTEST. Als je annuleert, als het wachtwoord fout is of als het systeem bezet is, blijft de vorige versie staan en meldt het programma dat één keer; die versie wordt niet vanzelf opnieuw aangeboden. In **Impostazioni › Rete… › Aggiornamento automatico** (Instellingen › Netwerk… › Automatisch bijwerken) vind je de reden en het commando om het met de hand te doen; opnieuw proberen: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Help › Programma-updates › Nu controleren). Als `pkexec` ontbreekt, wordt het pakket gedownload en installeer je het zelf met dat commando. Waar pakketten niet op die manier kunnen worden geïnstalleerd (bijvoorbeeld Fedora Silverblue), opent de releasepagina.

> ℹ Opmerking: Bij `.rpm`, Arch en Slackware begint het automatisch bijwerken bij de versie die het bevat: die installeer je met de hand, de volgende komen vanzelf. Het installeren van de Linux-pakketten vanuit het programma is nog niet op echte systemen getest.

Installeren op Linux met apt (eenmalig; daarna komen de updates vanzelf):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Of download `ya-contest_<versione>_amd64.deb` van de releasepagina en installeer het met `sudo apt install ./ya-contest_<versione>_amd64.deb`: het archief wordt de eerste keer vanzelf toegevoegd; als je het daarna verwijdert, komt het niet terug. De commando's zijn `ya-contest` en `ya-contest-vhf`, en de twee items staan in het toepassingenmenu (Radioamateurs). Alles verwijderen: `sudo apt purge ya-contest`.

**Meegeleverde databases.** Het pakket bevat al `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (VHF-locators) en `vhfdb_eme_ghz.txt` (EME en GHz), in de map `data/db` van het programma: check partial, N+1 en de locators werken meteen. `vhf.csv` en `MasterVHF.dta` komen uit de database van de Europese VHF-contests van IARU Regio 1. Een bestand met dezelfde naam in de map `dati` van het profiel neemt de plaats in van het meegeleverde. Bij de eerste start, en daarna elke 7 dagen, downloadt het programma zelf bijgewerkte `cty.dat` en `MASTER.SCP` (stil; alleen als er iets nieuws is verschijnt een melding). De VHF-locators van de IARU-robot worden niet vanzelf gedownload, omdat de site dat programma's niet toestaat: de meegeleverde kopie blijft tot je een nieuwe in de map `dati` zet. Als check partial geen enkele database vindt, verschijnt in het venster een waarschuwing met de oplossing.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Instellingen › Databases › Map met databases openen…) opent de map `dati`. Je kunt er met de hand naartoe kopiëren:

| Bestand | Gebruik |
|---|---|
| `*.dta` (Master.dta) | check partial; een naam met «VHF» geldt als VHF-database |
| `*.scp` (MASTER.SCP) | check partial en N+1; de RTTY-decoder C gebruikt het om roepnamen te corrigeren |
| `*history*.txt` | call history: al bekende uitwisseling van de roepnaam. Als de naam begint met de code van de contest (bv. `CQWWCW_history.txt`), geldt het alleen voor die contest |
| `CALL3*` | locators van de roepnamen (VHF) |
| `*VHF*.csv` | locators van de roepnamen (VHF) |
| `*EME*.txt` | locators van de EME-stations |
| `groups.json`, `dxcc_matches_one_iota.json` | officiële IOTA-lijst: naam van de groep, controle van de referentie, voorgestelde referentie (zie hieronder) |

De databases worden bij het opstarten op de achtergrond ingelezen; **Impostazioni › Banche dati › Ricarica le banche dati** (Instellingen › Databases › Databases opnieuw laden) leest ze opnieuw in zonder herstart.

**IOTA-lijst.** De officiële bestanden van iota-world.org zijn voor persoonlijk, niet-commercieel gebruik; daarom zitten ze niet in het pakket en downloadt het programma ze niet zelf. Download ze zelf van de pagina **Downloads** van iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…** (Instellingen › Databases › IOTA-lijst: pagina Downloads van iota-world.org…)): je hebt `groups.json` en `dxcc_matches_one_iota.json` nodig. Zet ze in de map `dati` (**Elenco IOTA: apri la cartella dove metterlo…** (IOTA-lijst: open de map waar het moet komen…)) en laad de databases opnieuw. Als ze ontbreken, verschijnt bij het openen van een contest met het IOTA-veld één keer de waarschuwing met de oplossing; het programma werkt toch, zonder namen van de groepen en zonder controle van de referenties.

## 3. Het hoofdvenster

Van boven naar beneden:

| Zone | Inhoud |
|---|---|
| Menubalk | File, Modifica, Visualizza, Impostazioni, Aiuto (Bestand, Bewerken, Beeld, Instellingen, Help); rechts de naam van de contest, roepnaam en UTC-klok; daarnaast, wanneer nodig, de lopende pauze, de tijden op de band en de aftelling naar het einde van de contest (hoofdstuk 5) |
| Radiostrook | frequentie, modusknop, RUN/S&P, TUNE, status van de radio; rechts de banden van de contest, voor zover deze positie ze gebruikt |
| Panelengebied | log, ontvangen tekst, QTC, check partial, punten, cluster, kaart |
| Invoerregel | roepnaam, uitwisselingsvelden, drie informatieregels en, wanneer nodig, de waarschuwingen en de QSO's «Da finire» (Af te maken); rechts de macro's F1–F12 in 3 rijen × 4 kolommen |
| Statusbalk | QSO's, punten, multipliers, QTC, ODX, rate; score; eindtrap; rechts de verzonden tekst en de berichten |

### Radiostrook

- **Frequentie** in kHz, uitgelezen van de radio. Ze wordt rood, met de tekst «CAT weggevallen», wanneer de radio niet meer antwoordt (hoofdstuk 10). Ernaast kan in het rood «PTT niet losgelaten: controleer de radio» verschijnen (hoofdstuk 10). Als bij de IC-9700 op de radio de SUB is gekozen, verschijnt op de regel eronder **luistert op 432,200 ⇄**: log, nummers en rotor blijven op de MAIN, en een klik wisselt ze om. Staat er een «?» achter, dan weet het programma nog niet welke van de twee ontvangers van band is veranderd (hoofdstuk 10).
- **Modusknop**. Klik: volgende modus uit die van de contest; op HF komt ook RTTY langs als de contest die modus niet kent (een melding herinnert eraan dat de QSO's 0 punten waard zijn). Rechtermuisknop: alle modi (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). Een modus die het reglement niet toestaat, wordt gemarkeerd met «non previsto dal regolamento: QSO a 0 punti» (niet voorzien in het reglement: QSO's voor 0 punten): die QSO's geven geen multipliers en het station kan in de juiste modus opnieuw worden gewerkt. Bij een modus die alleen op de gebruikte band niet is toegestaan, staat «alleen een waarschuwing»: de QSO wordt toch gelogd. FM en AM gelden als SSB.
- **RUN / S&P**. Klik: wisselt tussen de twee (ook Alt+U). In RUN is de knop geel. Op HF wisselt hij ook vanzelf: F1 zet hem op RUN, en als je de VFO van de CQ-frequentie wegdraait, ga je naar S&P. **Ctrl+Q** keert terug naar de frequentie en de modus van de CQ, in RUN (hoofdstuk 5).
- **TUNE**: draaggolf om af te stemmen (hoofdstuk 10). Tijdens het afstemmen verandert de knop van kleur en telt hij de seconden.
- **− 28 WPM +** (alleen in CW, naast TUNE): de CW-snelheid met de muis, 1 WPM per klik of met het muiswiel; PgUp / PgDn met 2.
- **Stationspaneel** (optioneel): een regel onder de strook, alleen als er een rotor is (hoofdstuk 10, «Rotors») of een externe radio met IP-TRX-CTRL.
- **Status van de radio**: naam van de radio en status van de verbinding, split, RIT, keyer en CW-snelheid, azimut van de rotor, eventuele RTTY-fouten.
- **Banden van de contest** (rechts, maximaal 10), voor zover deze positie ze gebruikt (hoofdstuk 15). De gebruikte band is gemarkeerd; voor de roepnaam die je aan het typen bent, zijn de andere banden gekleurd: multiplier, nieuw, dubbel (doorgestreept). Klik op een band: QSY naar de laatst gebruikte frequentie op die band in de huidige modus, anders naar een typische frequentie.

### Statusbalk

Links: `QSO`, `Punti` (punten), `Molt.` (multipliers), `QTC`, `ODX` (VHF), `Rate` over de laatste 10 QSO's; dan de score in groot, de status van de eindtrap en, als die aan staat, de ruisonderdrukking `NR 1,2 %` (gebruikte CPU; klik = aan/uit). Als terugluisteren aan staat, is er ook **↺ 30 s** (hoofdstuk 9). Rechts: de tekst van de laatste uitzending (`TX: …` of `▶ F1 …` in telefonie) en de berichten van het programma, die na 8 seconden verdwijnen.

### Automatische indeling

Met **Visualizza › Disposizione pannelli…** (Beeld › Indeling van de panelen…) op «automatica» (automatisch, standaard) hangt de indeling af van de breedte van het venster, gedeeld door de grootte gekozen in Caratteri e dimensione (Lettertypen en grootte):

| Breedte | Indeling |
|---|---|
| minder dan 1200 px (compact) | links de bandmap; dan het log, eronder de ontvangen tekst in digitale modi; rechts tabbladen: Check, QTC, Punti, Mappa (Check, QTC, Punten, Kaart) |
| 1200–1700 px (middel) | links de bandmap; log, vaste Check partial, tabbladen (Mappa, QTC, Punti) |
| meer dan 1700 px (breed) | links de bandmap; in het midden het log met daaronder ontvangen tekst en QTC naast elkaar; rechts Check bovenaan en tabbladen onderaan (in VHF-contests met de kaart: grote kaart rechtsboven, Check en Punti in tabbladen eronder) |

In VHF-contests is de kaart optioneel: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Beeld › Kaart in VHF-contests: ja/nee — wijzigen) (standaard ja).

Tussen de kolommen zit een scheiding die je met de muis versleept om de kolommen breder of smaller te maken (band map, log, check, punten/kaart); de gekozen breedtes blijven bewaard, voor elke indeling.

Het paneel **Testo ricevuto** (Ontvangen tekst) verschijnt alleen in digitale modi (RTTY, PSK, FT8, FT4) en in CW met de decoder aan. Het paneel **QTC** verschijnt alleen in contests met QTC's (WAE). In contests met locators is de kaart de locatorkaart. De locatorkaart verschuif je door ze met de muis te slepen; het muiswiel verandert de zoom (het punt onder de muis blijft staan); dubbelklik = weer gecentreerd op je locator. Een klik op een stip toont 15 seconden lang de details van de QSO: roepnaam, tijd, band, mode, verzonden en ontvangen uitwisseling, km, punten en bonus. In de titel van de kaart: **Etichette** (Labels) (namen van de vakken, als er ruimte is) en **Confini** (Grenzen) (kusten en landsgrenzen, ook op de zonekaarten); de keuzes blijven bewaard. De keuze **Stati USA** (VS-staten) toont de 50 staten (Alaska en Hawaii in het kader onderaan): groen de gewerkte (uit de ontvangen uitwisseling), met de telling onderaan.

**Scorebalk.** Onder de radiobalk, groot: QSO's, punten, multipliers (als de contest die heeft), QTC's en rate. In de radiobalk, naast de status van de radio: in VHF-contests de **ODX** (roepnaam en km), met de score rechts in de balk; op HF de **score**. In het log toont de laatste kolom de nieuwe multipliers en, in contests met bonus (IAC: nieuw vak), de bonus die met die QSO is behaald (bv. «bonus +500 JN61»).

**Mode of band niet toegestaan.** Als het reglement de mode waarin je staat op die band niet wil, verschijnt onder de velden een omkaderde regel met de reden, bijvoorbeeld «⚠ 2 m FM: …». Het is alleen een waarschuwing: de QSO wordt toch gelogd. Waar FM vanaf 10 GHz is toegestaan, waarschuwt het programma op die banden niet. Uitzetten doe je in **Tasto Invio** (Enter-toets, hoofdstuk 15).

**Einde van de contest.** In de laatste 15 minuten lees je naast de klok «Einde over 12 min», daarna «CONTEST AFGELOPEN». QSO's die erna worden gemaakt, blijven in het log met «(na het einde)» en zijn 0 punten waard. Dat gebeurt alleen waar datum en duur van de contest zeker zijn; het begin corrigeer je in de activiteitsuren (Ctrl+O). Uitzetten doe je in **Tasto Invio** (Enter-toets, hoofdstuk 15).

**Logregels.** Rechtsklikken op een logregel opent het bewerkingsvenster van die QSO (OK slaat op, Annuleren laat alles zoals het was; de score wordt in elk geval opnieuw berekend). Rechtsklikken op het lege deel van het log opent een menu om te kiezen hoeveel rijen zichtbaar zijn (alle, laatste 5, 10, 15, 20), met de items voor de geselecteerde QSO; **Ctrl+rechtsklik** op een regel opent het voor die QSO. **Visualizza › Righe del log: … — cambia** (Beeld › Logregels: … — wijzigen) wisselt beurtelings tussen dezelfde keuzes. Met een getal krijgt het log de hoogte van dat aantal regels en gaat de rest van de ruimte naar de ontvangen tekst en de waterval.

### Aangepaste indeling in zones

Vink in **Visualizza › Disposizione pannelli…** de optie **Personalizzata** (Aangepast) aan en kies een zone voor elk paneel:

| Zone | Positie |
|---|---|
| Sinistra (Links) | kolom links |
| Centro (Midden) | bovenste deel van het midden |
| Centro in basso (Midden onder) | onderste deel van het midden |
| Destra in alto (Rechts boven) | kolom rechts, boven |
| Destra in basso (Rechts onder) | kolom rechts, onder |
| Nascosto (Verborgen) | het paneel is niet zichtbaar |

| Paneel | Standaardzone |
|---|---|
| Log | Centro |
| Testo RTTY/CW (RTTY/CW-tekst) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (Punten) | Destra in basso |
| Cluster | Sinistra |
| Mappa (Kaart) | Destra in basso |

Meerdere panelen in dezelfde zone worden tabbladen. Een lege zone verdwijnt; zonder midden neemt de laatste kolom de rest van de ruimte. De scheidingslijnen tussen de zones versleep je met de muis en de afmetingen blijven bewaard van de ene start tot de volgende. **Ripristina le zone di serie** (Standaardzones herstellen) zet de tabel hierboven terug.

> ℹ Opmerking: Als je de QTC op «Nascosto» hebt gezet, brengt Ctrl+Z in de WAE hem terug naar zijn standaardzone.

### Lettertypen en grootte

**Visualizza › Caratteri e dimensione…** (Beeld › Lettertypen en grootte…):

| Veld | Wat het doet |
|---|---|
| Interfaccia (Interface) | lettertype van menu's, panelen, knoppen en vensters. Standaard Inter (meegeleverd, doorgestreepte nul); of een systeemlettertype |
| Spaziatura fissa (Vaste breedte) | lettertype van roepnamen, uitwisselingsvelden, log, ontvangen tekst. Standaard Roboto Mono (meegeleverd, doorgestreepte nul) |
| Dimensione (Grootte) | 80, 90, 100, 110, 125, 140, 160 %: vergroot of verkleint het hele venster, tekst inbegrepen |
| Anteprima (Voorbeeld) | een testregel met het lettertype met vaste breedte |

Het lettertype van de interface geldt volledig vanaf de volgende start; grootte en vaste breedte direct (sommige velden vanaf de volgende start).

**Per deel van het venster.** Onder de algemene vakken staat een tabel met een rij voor elk deel van het venster: Log, Bandmap en cluster, Check partial, Ontvangen tekst (RTTY/CW), Punten, QTC, Kaart en Invoerregel (roepnaam, uitwisselingsvelden en de informatieregels eronder; de toetsen F1–F12 niet). Kies voor elk het **lettertype** («come il resto» (zoals de rest) = het algemene) en de **grootte** in punten, betrokken op de hoofdtekst van het deel (bijvoorbeeld de roepnamen van check partial of het roepnaamveld); «auto» = standaardgrootte, tussen haakjes vermeld. De rest van het deel (titels, kopteksten, velden) groeit of krimpt naar verhouding mee, ook de in de bandmap getekende roepnamen en de teksten van de kaart. Het voorbeeld toont de keuze; **Ripristina** (Herstellen) zet een rij terug op «come il resto / auto», **Ripristina tutte le sezioni** (Alle delen herstellen) zet ze allemaal terug. De keuzes gelden direct na OK, zonder herstart, en komen bovenop de algemene Grootte (%).

**Tema** (Thema) (menu Visualizza › Tema (Beeld › Thema)) kiest een van de zes thema's van NBMODES-IC8TEM: **Chiaro** (Licht), **Notte** (Nacht), **Nero** (Zwart), **Pastello azzurro** (Pastelblauw), **Malva** (Mauve) en **Scia meteorica** (Meteorspoor) (Notte, Nero en Scia meteorica zijn donker), of, na de scheidingslijn, een van de drie eigen thema's van YA-CONTEST, alle donker en bedoeld voor lange sessies: **Arancione** (Oranje: warme bruine achtergrond, bedieningselementen in oranje, waarschuwingen in goudgeel), **Verde** (Groen: donkergroene console, multipliers van de tweede reeks in limoengroen) en **Rosso** (Rood: bijna zwarte achtergrond met rode accenten, weinig blauw licht: geschikt voor de nacht). In de drie thema's blijven de statuskleuren onderscheiden: nieuwe roepnaam in lichtblauw (in Rosso in bleek goud), nieuwe multiplier in rood, dubbel in grijs doorgestreept. Het bolletje markeert het gebruikte thema; de wissel geldt meteen, zonder herstart, ook voor band map, kaarten en dialoogvensters, en blijft opgeslagen. Standaard is het thema Notte; wie het oude donkere thema gebruikte, krijgt Notte, wie het lichte gebruikte, krijgt Chiaro.

### De panelen

**Log.** Kolommen: UTC, Banda, Modo, Nominativo (Band, Modus, Roepnaam; met «(dupe)» voor dubbele verbindingen), Inviato (Verzonden), dan één ontvangen veld per kolom met de labels van de contest, Pt (punten) en Molt. (nieuwe multipliers; «×2», «×3» als de QSO er meer dan één oplevert). In de kolom Banda markeert «⚠» een QSO die is gemaakt terwijl de CAT was weggevallen; «(aan te vullen)» een QSO die met onvolledige uitwisseling is opgeslagen; «(na het einde)» een QSO na afloop van de contest, die 0 punten waard is; «(loc. niet bevestigd)» een locator die het programma heeft voorgesteld en die nooit is gehoord. Dubbelklik op een regel: QSO bewerken. Rechtsklik op een regel: hetzelfde. Del: verwijdert de geselecteerde QSO, na een vraag. Voor de andere keuzes, waaronder **Locatore confermato** (Locator bevestigd) en **… è di…** (… is van…: het juiste land, hoofdstuk 5), Ctrl+rechtsklik op de regel. Na een klik in het log kun je gewoon typen: letters, cijfers en Enter gaan terug naar het roepnaamveld.

**Check partial.** Vier groepen: roepnamen uit MASTER.SCP/Master.dta die bevatten wat je typt (de identieke in kleur), **N+1** (roepnamen die één teken verschillen, gesorteerd naar de typische fout van de modus), **Nel log** (In het log: laatste QSO's met gelijkende roepnamen; in grijs die op de huidige band), **Call history / locatore** (Call history / locator). Klik op een roepnaam: hij gaat naar het roepnaamveld.

**Multipliers per band en per mode** (**Visualizza › Moltiplicatori per banda e per modo…** (Beeld › Multipliers per band en per mode…) of **Ctrl+M**): een venster met een tabel voor elk type multiplier (land, zone, IOTA, provincie…); voor elke gewerkte waarde een vinkje in de kolommen van de banden en modes (CW, SSB, DIG) waarin je hem al hebt gewerkt, en onderaan de totalen. Waar de multiplier per band **en** per mode telt, staan in het vak van de band de letters van de modes: **C** = CW, **S** = SSB, **R** = RTTY (**D** = digitaal, als de contest er meer dan één toelaat); vol = gewerkt, zwak = ontbreekt. Ga er met de muis overheen om het voluit te lezen. De letters staan er ook bij de ARI DX (C, S, R), waar de multiplier echter maar één keer per band telt. Het wordt bij elke QSO vanzelf bijgewerkt; het vak **Cerca** (Zoeken) filtert (bv. DL, 14, EU-031). Onder elke tabel staat een overzicht: hoeveel je er hebt gewerkt van hoeveel mogelijke en de lijst van de ontbrekende, wanneer de verzameling bekend is (provincies, Amerikaanse staten, secties en de andere lijsten van de contest; CQ-zones 1–40 en ITU-zones 1–90); bij IOTA, met de officiële lijst geladen, de telling per continent (EU, AF, AS, NA, OC, SA, AN). Voor multipliers die per band tellen (bijvoorbeeld de powiats van de SP DX RTTY, 380 afkortingen) is er ook een regel per band, «20 m: lavorati 12 su 380, mancano 368» (20 m: 12 van 380 gewerkt, 368 ontbreken): een klik opent hem met de lijst van de ontbrekende op die band. Op de kaart toont de keuze **Isole IOTA** (IOTA-eilanden) de gewerkte groepen in oranje over alle groepen van de lijst.

**Verloop van de rate** (**Visualizza › Andamento del rate…** (Beeld › Verloop van de rate…) of **Ctrl+R**): een venster dat zichzelf bijwerkt na elke QSO (en elke 30 seconden, want de rate van de laatste minuten verandert ook zonder nieuwe QSO's). Dubbele tellen niet mee.

- Bovenaan de rates in QSO/uur: **ultimi 10 QSO** (laatste 10 QSO's) en **ultimi 100 QSO** (laatste 100 QSO's) (zoals in de statusbalk: de QSO's gedeeld door de tijd van de oudste ervan tot nu), **ultimi 60 minuti** (laatste 60 minuten), **ultimi 10 minuti** (laatste 10 minuten), en de **migliori 60 minuti** (beste 60 minuten) en **migliori 10 minuti** (beste 10 minuten) van de contest met het tijdstip waarop ze eindigden.
- De bovenste grafiek: de QSO's van elk UTC-uur, verdeeld per **banda** (band), per **modo** (mode) of in **run / S&P** (keuze **Barre** (Staven)). Vaste kleuren, ook te onderscheiden door wie kleuren slecht ziet; boven acht banden of modes gaan de laatste naar «altre» (overige). Met de muis over een uur verschijnt het detail: QSO's, punten, nieuwe multipliers, de verdeling per band/mode, run en S&P, de cumulatieven en, indien aanwezig, het vorige log op hetzelfde uur.
- De onderste grafiek, met dezelfde tijdas: de cumulatieve **QSO** (QSO's), **punti dei QSO** (QSO-punten) of **punteggio** (score) (keuze **Cumulato** (Cumulatief)). De stippellijn loopt door tot het einde van de contest met de rate van de laatste 60 minuten.
- **Confronta con** (Vergelijken met): een log van dezelfde contest (meestal dat van vorig jaar) uit de logmap, of **Altro file…** (Ander bestand…); het verschijnt gestippeld, uitgelijnd op uren vanaf de start, met de cumulatieve QSO's of punten. **Togli** (Weghalen) verbergt het.
- De tabellen **Per banda** (Per band) en **Per modo** (Per mode): QSO's, punten, nieuwe multipliers, aandeel in het totaal en QSO's van het laatste uur.
- **Proiezione a fine contest** (Projectie tot einde contest): start (het hele uur van de eerste QSO) en einde (uit de duur in het reglement, als de definitie die aangeeft), gemiddelde en huidige rate, hoeveel QSO's aan het einde met de huidige en met de gemiddelde rate, en een geschatte score met de multipliers van nu (in werkelijkheid groeien die nog: het is een voorzichtige schatting).
- **Obiettivo** (Doel): schrijf een aantal QSO's of punten; het venster zegt hoeveel er nog ontbreken en welke rate tot het einde nodig is, vergeleken met de huidige. Het doel blijft opgeslagen.

**Score.** Tabel per band met QSO's, punten en een kolom voor elk type multiplier, dan de totalen, de score, de formule, (vanaf 50 MHz) de kolommen **Media pt** (Gem. pnt) (punten per QSO, met de berekening van het reglement) en **Media km** (Gem. km) (echt gemiddelde van de afstand, zonder multipliers of bonuspunten), de dubbele verbindingen, de rate over de laatste 10 en 100 QSO's en de duur.

**Bandmap en cluster.** De spots van de huidige band (standaard uit de laatste 30 minuten), op een klikbare frequentieliniaal (hoofdstuk 11).

**Kaart.** Drie weergaven, via het keuzemenu van het paneel: **Locatori (VHF)** (Locators), **Zone CQ** (CQ-zones), **Zone ITU** (ITU-zones). De beginweergave hangt af van de contest.

- Locators: gewerkte vakken in groen, cirkels op 250, 500, 750 en 1000 km, een lijn voor elke QSO (de langste, de ODX, in geel), de sector van de rotor, het gezochte station als paars vierkantje, de ODX onderaan vermeld. Je locator moet in Stazione (Station) staan.
- Zones: wereldkaart met de gewerkte zones in groen en de zone van de huidige roepnaam in geel; onderaan «zone lavorate: n/40» (gewerkte zones: n/40, of n/90).

## 4. Een contest openen en Cabrillo-header

### Nieuwe contest

**File › Nuovo contest…** (Bestand › Nieuwe contest…) opent de lijst met contests. Typ in het veld **Cerca** (Zoeken) een deel van de naam of van de Cabrillo-code. Het is een tabel met één regel per contest: **Data** (Datum: de eerstvolgende keer dat hij wordt gehouden), **Contest**, **Cabrillo / titolo EDI** (Cabrillo / EDI-titel: de naam die in het logbestand staat), **Modi** (Modes), **Bande** (Banden), **Ore** (Uren). Een klik op een kolomtitel sorteert, nog een klik keert om; standaard is de volgorde op datum, vanaf vandaag, en je keuze blijft bewaard. Een gewoon geschreven datum is de gepubliceerde; **≈** betekent berekend uit de regel van de contest (bv. «tweede volledige weekend van maart») en nog te bevestigen; cursief staan de contests waarvan alleen de maand bekend is («giorno da fissare» (dag nog te bepalen)) en, onderaan, die waarvan alleen een voorbije editie bekend is. Als je de muis op een regel stilhoudt, verschijnt de tekst van het reglement. Rechts kies je het bereik (**Tutti** (Alle), **HF**, **VHF / UHF / SHF**) en de data (**Tutte le date** (Alle data), **Solo date accertate** (Alleen bevestigde data), **Prossimi 30 giorni** (Komende 30 dagen)). Contests die voorbehouden zijn aan stations uit een ander land, of waarin je vanuit je land geen punten maakt, staan **in het grijs** met de reden naast de naam (bv. «in classifica solo stazioni in Germania» (in de uitslag alleen stations in Duitsland), «da fuori W/VE non si fanno punti» (van buiten W/VE geen punten)); het land komt van de roepnaam in **Stazione** (Station). Ze blijven selecteerbaar.

Bij het opstarten heropent het programma de laatste contest en het laatste log. Als een contest wordt geopend zonder opgegeven log, is het bestand `CODICE_AAAA.yalog`. Als dat log niet te vinden is (usb-stick, netwerkschijf of cloud nog niet klaar), stopt het en vraagt het: **Riprova** (Opnieuw proberen), **Scegli il log** (Log kiezen) of **Comincia un log nuovo** (Nieuw log beginnen). Als je een nieuw log begint, wordt het vorige niet vergeten: zodra het weer opduikt, stelt het programma het je voor.

**Contests in etappes of avonden.** Als bij het starten de etappe van het geopende log voorbij is en een andere etappe van dezelfde contest bezig is, of binnen 6 uur begint, opent het programma zelf een nieuw log met dezelfde gegevens en meldt dat. Het vorige log blijft onaangeroerd: je vindt het terug via **File › Apri log…** (Bestand › Log openen…). Het gebeurt niet met een log dat je in de laatste 24 uur zelf hebt geopend; bij multi-operator, of als de data niet zeker zijn, komt er alleen een melding. Uitzetten doe je in **Dati e categoria** (Gegevens en categorie), bij **Contest a tappe** (Contest in etappes).

**De basisgegevens voor je begint.** Als je de contest hebt gekozen met **Avanti** (Volgende) of met een dubbelklik, opent het invulvenster met de gegevens die in de Cabrillo of de EDI komen: roepnaam, locator, zones, vermogen, antenne, adres, de gegevens die deze contest in de uitwisseling gebruikt (provincie, sectie, IOTA, lidnummer), banden en modes, naam, e-mail, club, operators, categorie of EDI-sectie. De waarden die je de vorige keer in die contest gebruikte staan er al in, of anders de algemene; **Rimetti i dati di Impostazioni › Stazione** (Gegevens van Instellingen › Station terugzetten) keert terug naar die laatste. Als je de roepnaam wijzigt (bv. EA8/IC8XYZ), worden de zones opnieuw berekend. De naam van het bestand dat wordt aangemaakt, staat onder de locator. **Apri il contest** (Contest openen) maakt het log aan; met **Annulla** (Annuleren) blijft het vorige open. Meteen daarna opent **Controlla i messaggi** (Controleer de berichten, hoofdstuk 6).

**File › Apri log…** (Bestand › Log openen…) opent een bestaand `.yalog`-log: contest, roepnaam, locator en categorie worden weer die waarmee het is gemaakt, want ze staan in het log.

Wanneer je een contest opent:

- als de huidige modus niet bij de modi van de contest hoort, wordt overgeschakeld naar de eerste modus van de contest;
- als de band niet bij de contest hoort, wordt naar een band van de contest gegaan;
- de uitwisselingsvelden en de kolommen van het log volgen het reglement;
- headergegevens en categorie worden weer de gegevens die voor die contest zijn opgeslagen.

### Het logbestand

Het `.yalog`-log is een tekstbestand waaraan alleen wordt toegevoegd: elke invoer, wijziging, verwijdering en QTC is een regel die direct naar schijf wordt geschreven. Het heet `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog` (contest, roepnaam, locator, datum, tijd), bijvoorbeeld `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` (de «/» wordt «-»): twee logs van dezelfde contest, één van thuis en één portable, zijn aan de naam te onderscheiden. Als je roepnaam of locator corrigeert terwijl het log open is, verandert ook de bestandsnaam (niet bij multi-operator). In de eerste regel staan de basisgegevens van het log. Logs die met eerdere versies zijn gemaakt, houden hun naam en krijgen de gegevens de eerste keer dat je ze opent. Als de pc uitvalt, gaat hooguit de lopende QSO verloren; een regel die na een crash half is gebleven, wordt bij het herlezen overgeslagen. **File › Apri cartella dei log** (Bestand › Logmap openen) opent de map.

**Hetzelfde log twee keer geopend.** Als het log al open is in een ander exemplaar van YA-CONTEST, op deze pc of op een andere in het netwerk, wordt het hier **alleen-lezen** geopend, met een rode strook bovenaan: je kunt het bekijken en exporteren, maar niet loggen, corrigeren of verwijderen. Zo worden volgnummers niet herhaald. Om vanaf hier te schrijven, sluit je het andere exemplaar en klik je in de strook op **Rileggi il log** (Log opnieuw lezen). Ook instellingen die je in een alleen-lezen exemplaar wijzigt, worden niet opgeslagen. Met twee exemplaren open op verschillende logs slaat elk alleen op wat je daar hebt gewijzigd.

**Log gemaakt met een nieuwere versie.** Vanaf 1.0 staat in elk log met welke versie van YA-CONTEST het is gemaakt. Als je een log van een nieuwere versie opent, bijvoorbeeld op een tweede pc die niet is bijgewerkt, maakt het programma er eerst een kopie van naast het log, `…_versione-1-2-0.copia-data-ora.yalog`, en meldt dat daarna in een gele strook bovenaan met het pad van de kopie. Je kunt meteen aan de slag: gegevens die deze versie niet kent, zie je niet, maar als je een QSO of een QTC corrigeert, blijven ze in het log. Per log en versie is er maar één kopie. Als het kopiëren mislukt, zegt de strook waarom, en het log opent toch. De waarschuwing verschijnt alleen als het formaat van het log echt is veranderd, niet bij elke versie; je zet haar uit in **Impostazioni › Rete › Backup** (Instellingen › Netwerk › Back-up), vak **Log di una versione più nuova** (Log van een nieuwere versie), maar de kopie wordt in elk geval gemaakt.

### Gegevens en categorie van deze contest

**Impostazioni › Dati e categoria di questo contest…** (Instellingen › Gegevens en categorie van deze contest…) bevat de header van de Cabrillo, van de EDI en van de online score. Bovenaan, **Stazione in questo contest** (Station in deze contest): roepnaam en locator die alleen in deze contest worden gebruikt (standaard de algemene uit **Impostazioni › Stazione** (Instellingen › Station); bijvoorbeeld een speciale roepnaam of een portable locator). In de radiobalk, vóór de frequentie, verschijnen roepnaam en locator van de geopende contest. Het zijn dezelfde gegevens als in het invulvenster dat vóór een nieuwe contest opent, en ze **horen bij het geopende log**: als je ze wijzigt, blijven de andere logs ongemoeid. Gegevens die gelijk zijn aan de algemene volgen **Impostazioni › Stazione** als je die wijzigt.

Als het aantal watt boven de limiet van de gekozen categorie ligt, zegt het venster dat: «⚠ 1000 W is meer dan de limiet van categorie LOW (100 W): verbeter de categorie of de watts als het een fout is.» Het is alleen een waarschuwing. Als je vermogen, zone of provincie wijzigt terwijl er al QSO's zijn, zegt een andere melding hoeveel er nog de vorige uitwisseling hebben: het log verandert niet vanzelf.

| Veld | Wat het doet |
|---|---|
| Nome, Email, Club (Naam, e-mail, club) | header van het log |
| Operatori (multi-op) (Operators) | roepnamen van de operators |
| Operatore (Operator) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (Assistentie) | NON-ASSISTED, ASSISTED (als je cluster, RBN of skimmer gebruikt) |
| Banda (Band) | ALL of één enkele band (ook VHF/UHF/SHF, bv. 20M, 2M, 432) |
| Potenza (Vermogen) | HIGH, LOW, QRP (de grenzen staan in het reglement) |
| Modo (Modus) | MIXED, CW, SSB, RTTY, DIGI, FM; in contests met één modus geldt hoe dan ook die van de contest |
| Trasmettitori (Zenders) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (Station) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (Tijd) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (alleen als het reglement ze voorziet) |
| Progressivo (Volgnummer) | alleen te lezen: één reeks, of vanaf 001 op elke band, afhankelijk van de contest en de categorie |
| Controllo della categoria (Categoriecontrole) | **Prima dell'invio controlla i QSO fuori dalla categoria** (Controleer vóór de inzending de QSO's buiten de categorie): standaard aan, geldt voor alle contests. Aan: de opgegeven score in de Cabrillo is die van jouw categorie; uit: die van het hele log (hoofdstuk 14) |
| Promemoria d'invio (Inzendherinnering) | **All'avvio ricordami i log ancora da mandare** (Herinner me bij het starten aan logs die nog verstuurd moeten worden): standaard aan, geldt voor alle contests (hoofdstuk 14) |
| Contest a tappe (Contest in etappes) | **All'avvio apri un log nuovo se ne comincia un'altra** (Bij het starten een nieuw log openen als er een volgende begint): standaard aan, geldt voor alle contests in etappes of avonden |

De categorie dient ook bij multi-operator om de zendregels te kiezen (hoofdstuk 12). Met de overlay **CLASSIC** (CQ WW en CQ WPX) berekent het programma ook zelf de Classic-score, naast de normale (hoofdstuk 5, *Ore di attività e pause* (Activiteitsuren en pauzes)); zonder het woord CLASSIC in de categorie berekent het die niet. De Cabrillo bevat de categorie die je hebt gekozen. In de IOTA blijft het al opgeslagen woord DXPEDITION staan.

**Stationslog.** **File › Log di stazione** (Bestand › Stationslog) opent het log voor alledag, buiten de contests: één enkel bestand, `STATION_log.yalog`, dat nooit eindigt. Het heeft geen score, multipliers of dubbele verbindingen. Je voert roepnaam, rapporten, naam, QTH en notities in; onder de velden staat «Mai collegato» (Nooit gewerkt) of hoe vaak en wanneer je dat station al hebt gewerkt.

**File › Copia questo contest nel log di stazione** (Bestand › Deze contest naar het stationslog kopiëren) voegt de QSO's van de geopende contest toe en slaat over wat er al in staat.

## 5. QSO's invoeren

### Het roepnaamveld en de uitwisseling

Typ de roepnaam: alles wordt automatisch in hoofdletters gezet. Vanaf 3 tekens verschijnen onder de velden drie regels:

1. land, continent, CQ-zone, afstand in km en azimut;
2. **DOPPIO su questa banda** (DUBBEL op deze band, grijs), of **Nuovo moltiplicatore: …** (Nieuwe multiplier: …), of **Nuovo · n punti** (Nieuw · n punten). De roepnaam krijgt een kleur zoals in N1MM: **groen** als hij minstens twee verschillende multipliers waard is (bv. CQ-zone en land), **rood** als hij er één waard is, doorgestreept als hij dubbel is;
3. met QRZ.com actief: naam, plaats, locator, QSL-manager en LoTW (hoofdstuk 13).

De uitwisselingsvelden veranderen naargelang de contest en, als het reglement dat voorziet, naargelang de roepnaam (bv. W/VE of DX). In de invoerregel staat na de roepnaam eerst wat je verzendt: **RST tx** (aan te passen, bijvoorbeeld in een gemengde CW/SSB-QSO) en vet het **nummer** en de andere verzonden gegevens als de contest die voorschrijft; daarna wat je ontvangt (**RST rx**, nummer, locator, multiplier). Het RST-veld wordt automatisch ingevuld met 599 (59 in telefonie) en volgt de wisseling van mode: van CW naar SSB wordt 599 59 en omgekeerd (een rapport dat je zelf hebt geschreven, anders dan 59/599, blijft staan). Het programma stelt de al bekende uitwisseling voor, in deze volgorde: het **log van deze contest** (de recentste QSO met het station), de **call history**, en voor de CQ- en ITU-zones **cty.dat**. Als je de zone corrigeert, blijft de jouwe staan. Van wie onderweg is (/M, /MM, /AM, /R) wordt de positie niet opnieuw uit het log voorgesteld. In de IARU HF sturen de verenigingsstations de afkorting (DARC, R1…): het veld accepteert die in plaats van de ITU-zone, en voor DA0HQ en dergelijke wordt geen zone voorgesteld. Een waarde die het programma voorstelt (log, call history, zone, IOTA, locator) is **grijs en cursief** totdat je haar met spatie, Tab of Enter in het veld bevestigt of opnieuw typt: zo onderscheid je wat je gehoord hebt van wat het programma verwacht. Het loggen wordt niet tegengehouden; als je de roepnaam wijzigt, wordt een niet-bevestigde waarde bijgewerkt of verwijderd.

**Tussen de velden bewegen.** Spatie of Tab: volgend veld, langs alle velden: roepnaam, RST tx, RST rx, nummer, locator. Shift+Tab: vorig veld. In de twee rapporten is het tweede cijfer al geselecteerd: met `2` wordt 59 52. Als je liever meteen naar het nummer gaat, zet dan in **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Instellingen › Radio, keyer en audio… › Enter-toets) **Con Spazio: Salta i rapporti già scritti** (Met Spatie: Al ingevulde rapporten overslaan) aan; Tab gaat altijd langs alle velden.

**Het rapport wijzigen.** Vanuit elk veld gaat **Alt+V** naar het ontvangen rapport en **Alt+Shift+V** naar het verzonden rapport, met het tweede cijfer al geselecteerd; Enter, spatie of Tab brengen je terug waar je was. Aan het eind van het rapport kun je **s** (scatter), **a** (aurora) of **m** (multipath) typen: `59s`.

**Van station wisselen.** Als je een ander station kiest (een spot, een roepnaam in de ontvangen tekst, in de check partial), wordt de regel leeggemaakt en begint alles opnieuw; als je alleen de roepnaam corrigeert, blijft de al ingevoerde uitwisseling staan. Een volledige QSO die nog niet is gelogd, gaat niet verloren door één klik: de eerste keer verschijnt «⚠ QSO met … compleet maar niet gelogd», en pas als je hetzelfde commando binnen 5 seconden herhaalt, ga je weg.

**Afgekorte cijfers.** Met **Numeri abbreviati** (Afgekorte cijfers) aan (standaard, hoofdstuk 15) kun je in het volgnummer N = 9, T of O = 0, A = 1 typen: «1TN» wordt 109 terwijl je typt. Het log registreert de cijfers.

### Vrij invoeren: de hele QSO op één regel

Als je liever alles op één regel typt, zoals in TACLog, zet dan **Scrittura libera** (Vrij invoeren) aan in **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Instellingen › Radio, keyer en audio… › Enter-toets); standaard staat het uit. In het roepnaamveld typ je de stukken in willekeurige volgorde, gescheiden door een spatie: `IK1ABC JN45OM 59R 014`. Eronder lees je waar elk stuk naartoe gaat: in oranje de twijfelachtige, in rood de niet begrepen stukken.

- **Spatie** scheidt de stukken; **Tab** zet ze in de velden en gaat erheen; **Enter** zet elk stuk in zijn veld en de QSO gaat verder zoals altijd.
- Een niet begrepen stuk blijft op de regel staan en de QSO wordt niet gelogd, ook niet met Ctrl+Enter. Om het te corrigeren typ je het stuk opnieuw.
- Als een stuk twijfelachtig is, is voor het loggen een tweede Enter nodig.

| Je typt | Betekenis |
|---|---|
| `59R` | ontvangen rapport 59 |
| `59SR`, `59AR`, `59MR` | ontvangen rapport, via scatter, aurora of multipath |
| `59SS`, `59AS`, `59MS` | verzonden rapport, via scatter, aurora of multipath |
| `59S` | ontvangen rapport, via scatter; onder 5 GHz is het twijfelachtig, want het kan ook «verzonden» betekenen |
| `45` | het nummer; is het het rapport, typ dan `45R` |

### Enter: ESM of CT/QARTest-stijl

Je kiest het in **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Instellingen › Radio, keyer en audio… › Enter-toets). Standaard is het ESM.

Om het tijdens het werken aan en uit te zetten is er de knop **ESM** naast RUN: groen = aan. Met ESM aan hebben de F-knoppen die bij de volgende Enter worden gezonden een rand. Het werkt in CW, RTTY en fonie.

**Vanzelf van RUN naar S&P** (alleen HF; uit te zetten met **Run/S&P automatico** (Run/S&P automatisch), hoofdstuk 15). F1 zet je in RUN en onthoudt de CQ-frequentie, één per band. Als je de VFO meer dan 300 Hz verdraait in CW en RTTY, of 1 kHz in telefonie, ga je naar S&P; de split telt niet mee. **Ctrl+Q**, of een klik op het teken **CQ** in de bandmap, keert terug naar de frequentie en de mode van de CQ, in RUN. Als je zelf wisselt, met de knop of met Alt+U, beslis jij tot je weer op F1 drukt. Als de frequentie verandert, stopt de automatische CQ.

**ESM (zoals N1MM)**, in RUN:

| Situatie | Enter doet |
|---|---|
| roepnaamveld leeg | F1 (CQ) |
| dubbele roepnaam | zoals de andere: vaak heeft wie opnieuw roept jou niet in zijn log. Met **Lavora i doppi in RUN** (Dubbele werken in RUN) uit (hoofdstuk 15): de toets met «QSO B4» (standaard F7) |
| uitwisseling onvolledig | F5 + F2 (zijn roepnaam en uitwisseling) en focus op het volgende veld |
| je hebt die roepnaam al beantwoord en de cursor staat op de nog lege uitwisseling | F8 (AGN): vraagt om herhaling |
| zoals hierboven, maar in een contest met locator ontbreekt alleen de locator, of alleen het nummer | «LOC?», of de toets die «NR?» in de tekst of het label heeft (standaard F9): vraagt alleen wat ontbreekt |
| uitwisseling volledig | F3 (TU) en logt de QSO |
| uitwisseling compleet, maar je hebt de roepnaam na het antwoord gecorrigeerd | F5 + F3 (juiste roepnaam en TU) en logt de QSO |
| je hebt een ander station over het vorige heen getypt | F5 + F2 naar het nieuwe station; de uitwisseling van het eerste wordt gewist |

In S&P:

| Situatie | Enter doet |
|---|---|
| roepnaamveld leeg | niets |
| cursor op de roepnaam | F4 (mijn roepnaam), elke keer dat je drukt; de cursor blijft daar staan |
| cursor in de uitwisseling, nog onvolledig | F4 (mijn roepnaam) |
| cursor in de uitwisseling, volledig (ook als die alleen is voorgesteld) | F2 (uitwisseling) en logt |
| Ctrl+Enter met volledige uitwisseling | F2 (uitwisseling) en logt, vanuit elk veld |

Als het station je antwoordt, ga je met spatie of Tab naar de uitwisseling. Na een antwoord ga je dus alleen verder als jij dat beslist, en een uitwisseling die het programma voorstelt, logt niets vanzelf.

**VFO verdraaid in S&P** (alleen HF). Als je wegdraait van een station dat je hebt ingevoerd maar nog niet hebt aangeroepen, wordt de roepnaam uit het veld gehaald, zodat je geen station logt op de frequentie van een ander. Het blijft in de bandmap staan waar het was, met een zwak teken «niet aangeroepen». Als je de uitwisseling al hebt ingevoerd, wordt er niets aangeraakt. Uitzetten doe je met **Cambio di stazione in S&P** (Van station wisselen in S&P, hoofdstuk 15).

**Wanneer de QSO in het log komt.** De QSO wordt gelogd zodra het bericht dat hem afsluit echt uitgaat. Gaat het niet uit (radio of poort niet verbonden, PTT niet klaar, zenden niet toegestaan, Esc voordat het begint), dan blijven de velden gevuld en lees je «⚠ … niet gelogd, het bericht is niet uitgegaan»: druk nog eens op Enter, of op **Ctrl+Enter** om toch te loggen. Bij Esc terwijl het bericht al in de lucht is, staat de QSO in het log, en het programma zegt dat. Als er niets te zenden is, wordt er meteen gelogd.

In telefonie zijn F5 + F2 twee spraakberichten na elkaar, met de PTT ingedrukt.

**LOC? en NR?** In telefonie wordt er, als het bericht geen WAV-bestand heeft of geen enkele toets «NR?» heet, niets gezonden en zegt een melding dat je er zelf om moet vragen: «Nummer ontbreekt: vraag er zelf om». Wil je dat het programma het vraagt, kies dan een WAV-bestand en zet `NR?` in het label ervan. In CW en RTTY gaat AGN uit als het bericht «LOC?» leeg is of als geen enkele toets «NR?» heeft. Wil je altijd AGN, zet dan **Manca un pezzo** (Er ontbreekt iets, hoofdstuk 15) uit.

**CT/QARTest-stijl**: Enter logt de QSO wanneer de uitwisseling volledig is; Ins = zijn roepnaam en uitwisseling; + (ook die van het numerieke toetsenblok) = F3 (TU) en loggen. Als er een veld ontbreekt: «⚠ … ontbreekt: QSO niet gelogd».

De toets **Ins** stuurt «zijn roepnaam + uitwisseling» ook in ESM-modus.

**«NR?» na het loggen.** Met een leeg roepnaamveld herhalen F2, Ins en de andere berichten met het volgnummer de uitwisseling van de laatste QSO die je hebt gelogd, met het nummer daarvan (F1 en F3 niet). In telefonie toont de balk onderaan het nummer dat je zelf moet herhalen: «Ik herhaal 123 voor …».

### Roepnamen in de wacht (Alt+A)

Je staat in RUN en twee stations roepen je: typ de eerste roepnaam en druk op **Alt+A** (of **Modifica › Metti in attesa il nominativo scritto** (Bewerken › Ingevoerde roepnaam in de wacht zetten)). De roepnaam gaat naar de regel «In attesa» (In de wacht), het veld komt vrij en je werkt de andere. Als die QSO is gelogd, gaat de eerste in de wacht **vanzelf naar het veld**: er wordt niets gezonden, jij antwoordt met Enter. Het werkt in CW, SSB en RTTY; in CW en RTTY kan het ook met **Ctrl + klik** op de roepnaam in de ontvangen tekst.

- **Klik** op een roepnaam in de wacht: meteen naar het veld; **rechtsklik**: weg. De kleuren zijn die van de bandmap.
- Al gewerkte stations komen erin met een waarschuwing; met **Lavora i doppi in RUN** (Dubbele werken in RUN) uit (hoofdstuk 15) komen ze er niet in.
- Als je de uitwisseling van dat station al hebt ingevoerd, blijft de roepnaam in het veld.
- De regel wordt geleegd als je van mode wisselt, als je meer dan 1 kHz opschuift of als je naar S&P gaat.

**Eén enkel bericht.** In RTTY zendt de Enter die de QSO afsluit, als er iemand in de wacht staat, in plaats van F3 één bericht dat ook de volgende aanroept: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. In CW gebeurt dat alleen als je **Nominativi in attesa in CW** (Roepnamen in de wacht in CW, hoofdstuk 15) aanzet: `DL1ABC TU NOW OK2XYZ 5NN 124`. In telefonie nooit.

**Halve QSO's op VHF.** Vanaf 50 MHz zet **Alt+A** een station bij de QSO's **Da finire** (Af te maken), onder de velden, als je het al hebt geantwoord of iets hebt opgenomen en het signaal verdwijnt. In S&P gaat het daar altijd heen. Het nummer komt weer vrij: als het station opnieuw roept, krijgt het een nieuw nummer.

- **Klik** op een roepnaam: frequentie, mode en wat je had opgenomen komen terug op hun plaats, ook de stukken die het programma niet had begrepen.
- **Rechtsklik**: **Gira l'antenna a …°** (Antenne naar …° draaien), in de richting van toen, of **Togli dall'elenco** (Uit de lijst verwijderen). De antenne draait alleen vanaf hier.
- Er zijn er zes zichtbaar; de andere staan in **altri … ▾** (nog … ▾).
- De lijst blijft bewaard, ook als je het programma sluit. Het station gaat eruit wanneer je de QSO op die band logt, ook met een gecorrigeerde roepnaam; als je dat loggen ongedaan maakt, komt het terug in de lijst, zolang het log open blijft. In een groep in de IAC ziet ieder zijn eigen stations.

### Controles vóór het loggen

Vóór het loggen controleert het programma de velden:

| Veld | Controle |
|---|---|
| Locatore (Locator) | 6 tekens (of 8; 4 waar het reglement dat toestaat), geldig |
| Vak van 4 tekens | als de contest het vak wil, geldig (bv. JN61); wil de contest 6 tekens, dan wordt de QSO alleen met Ctrl+Enter gelogd en is hij 0 punten waard tot je hem aanvult. Op 50 MHz zijn voor wie buiten Regio 1 zit 4 tekens genoeg |
| Progressivo (Volgnummer) | alleen cijfers, maximaal 5 |
| Zona CQ (CQ-zone) | 1–40 |
| ITU-zone | 1–90 (in de IARU HF ook de afkorting van een vereniging) |
| Veld met lijst | de waarde staat in de toegestane lijst (provincies, staten, secties…) |

In de UBA-contests (UBA DX, PSK63, Spring, ON Contest) blokkeert een **UBA-sectie die niet in de lijst staat** niet: de QSO wordt gelogd zoals geschreven en onder de velden verschijnt «⚠ sezione … non in elenco — accettata come scritta» (sectie … niet in de lijst — geaccepteerd zoals geschreven); de QSO komt ook bij de te controleren QSO's (File › Verifica del regolamento (Bestand › Reglementscontrole)). «XXX» (niet-leden) staat in de lijst: geen waarschuwing, maar in de UBA DX telt het niet als multiplier. De Belgische speciale roepnamen (OR, OS, OQ, OP0…) tellen als apart prefix, berekend zoals in de WPX (OR50UBA → OR50, OS0S → OS0).

Hetzelfde geldt voor staten, provincies en secties in de contests van de ARRL (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day en in de QSO party's: een afkorting buiten de lijst wordt gelogd zoals geschreven, met de waarschuwing, maar **geeft geen multiplier** zolang je haar niet corrigeert. Afkortingen die dezelfde plaats aanduiden, tellen als één: PQ en QC, PEI en PE, NWT en NT, en bijna overal NL en NF.

Als een veld niet klopt, wordt de QSO niet gelogd: het bericht zegt wat er mis is en de focus gaat naar het veld. **Ctrl+Enter** logt toch.

Als de **uitwisseling onvolledig** is, opent Ctrl+Enter het venster «QSO incompleto» (Onvolledige QSO): het zegt wat er ontbreekt en dat de QSO zo 0 punten waard is. **Salvalo lo stesso (S)** (Toch opslaan (S)) zet hem in het log met «(aan te vullen)», **Non salvarlo (N)** (Niet opslaan (N)) laat hem vallen, Esc gaat terug naar de velden. In **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Instellingen › Radio, keyer en audio… › Onvolledige QSO) kun je **Salva e consuma il numero** (Opslaan en het nummer verbruiken) kiezen: er wordt dan meteen opgeslagen, zonder vragen. In geen van beide gevallen wordt er gezonden. Een aan te vullen QSO maakt de goede QSO die je later maakt niet dubbel; als je hem aanvult, krijgt hij zijn punten terug.

**Twijfelachtige roepnaam.** Als de roepnaam niet in de databases staat en er wel een vergelijkbare is, verschijnt zodra je stopt met typen (of het veld verlaat) onder de velden «… staat niet in de database; misschien …». Het is alleen een waarschuwing: Enter wordt niet tegengehouden.

**Onbekend land en portabel.** Onder de velden kan ook «onbekend land: controleer de roepnaam» verschijnen, wanneer cty.dat hem niet herkent, en «al gewerkt als IK1ABC om 12:34», wanneer het station al in het log staat met of zonder /P, /QRP, /M of /A. Uitzetten doe je in **Tasto Invio** (Enter-toets, hoofdstuk 15).

Daarnaast zijn er de **zachte waarschuwingen**, die om een tweede Enter vragen:

- locator wijkt af van de bekende locator voor die roepnaam (buiten VHF-contests; voor VHF zie hieronder);
- volgnummer veel hoger dan de ontvangen nummers van de laatste twee uur (minstens 10 QSO's nodig);
- frequentie buiten alle banden («… kHz ligt buiten alle banden: in het log zou het bij … komen»).
- onmogelijk rapport (bv. 95);
- half ingevoerde roepnaam (bv. «IK8?»);

- IOTA: referentie die niet in de lijst staat, van een ander DXCC-land dan de roepnaam, of anders dan de referentie die voor die roepnaam bekend is (uit het log, de call history, een clusterspot of het land).

Bij de eerste Enter verschijnt de waarschuwing (in geel, met «Invio di nuovo per registrare», nogmaals Enter om te loggen); bij de tweede Enter wordt de QSO gelogd.

**VHF-contests: locator bevestigen.** In contests met uitwisseling van locator (vanaf 50 MHz), als de ontvangen locator niet klopt met die van de vorige QSO met hetzelfde station in dit log, van de call history of van de databases (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), verschijnt vóór het loggen een korte vraag, bijvoorbeeld «JN61FW atteso (call history): registro JN61FX?» (JN61FW verwacht (call history): JN61FX loggen?). **Enter** = Ja, de QSO wordt gelogd met de geschreven locator; **Esc** = Nee, terug naar het locatorveld om te corrigeren. Als het station in meerdere vakken bekend is en de geschreven locator daar één van is, vraagt het niets. Ongebruikelijke afstanden worden niet tijdens het verkeer gemeld, alleen bij de reglementscontrole.

**Locator en land.** Als er in dat vak geen stations uit dat land bekend zijn, verschijnt onder de velden bijvoorbeeld «JN41: hier zijn geen stations bekend uit DL». Enter wordt niet tegengehouden; in contests via de Maan is deze melding er niet.

**Locator nooit gehoord.** Als je logt terwijl de locator nog grijs is, dus door het programma voorgesteld, blijft de QSO gemarkeerd met «(loc. niet bevestigd)». Om hem te bevestigen ga je vóór het loggen met spatie, Tab of Enter door het veld; daarna gebruik je **Locatore confermato** (Locator bevestigd; Ctrl+rechtsklik op de QSO) of haal je het teken weg in **Modifica QSO** (QSO bewerken). Het teken blijft in je eigen log: het komt niet in de bestanden die je instuurt.

### IOTA: groep en multiplier in de andere mode

In contests met het IOTA-veld (RSGB IOTA):

- als het veld een referentie bevat, verschijnt op de eerste regel onder de velden **referentie · naam van de groep** (bv. «EU-017 · Eolie (Aeolian) Islands»); daarvoor moet de IOTA-lijst in de map `dati` staan (hoofdstuk 2);
- zodra de roepnaam is ingetypt, vult het lege IOTA-veld zich vanzelf met de verwachte referentie: eerst die uit het log van de contest, dan de call history, dan de laatste clusterspot met de referentie in het commentaar, ten slotte het DXCC-land als dat met één enkele IOTA-groep overeenkomt (bv. G = EU-005). Als je hem verbetert, blijft de jouwe staan;
- in geel de waarschuwingen: niet-bestaande referentie, van een ander DXCC-land, anders dan de verwachte;
- in contests waarin dezelfde multiplier per band **en per mode** telt (IOTA: CW en SSB) verschijnt, als de referentie in de ene mode gewerkt is en in de andere niet, bijvoorbeeld «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 gewerkt in CW op 20 m, ontbreekt in SSB): het moment om een QSY naar telefonie te vragen, of eraan te denken als het station naar SSB gaat.

### Opdrachten in het roepnaamveld

Typ en druk op Enter:

| Typ | Wat er gebeurt |
|---|---|
| een frequentie in kHz (bv. `14025.3`) | QSY naar die frequentie |
| een frequentie onder 1000 (bv. `025.3`) | QSY binnen dezelfde band: de huidige MHz blijven behouden |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | wisselen van modus |

### Dubbele verbindingen, multipliers en score

De score wordt bij elke QSO, wijziging of verwijdering automatisch herberekend. Dubbele verbindingen blijven in het log met «(dupe)» en tellen voor nul.

**/MM-stations in de CQ WW (CW, SSB en RTTY).** Maritiem mobiele stations hebben geen land: ze tellen alleen als zonemultiplier, nooit als land, zonder waarschuwingen. De zone is die je ontvangt (de zone van de thuisroepnaam wordt niet voorgesteld en niet vergeleken met cty.dat); de punten worden geteld vanaf het continent van die zone (I2XYZ/MM in zone 15 is 1 punt waard voor een Italiaan, niet nul zoals hetzelfde land). Zones die over twee continenten liggen (20, 28, 40) en een /MM zonder zone tellen als ander continent. In de WPX verandert /MM het prefix niet. Het verzonden volgnummer is het hoogste al verzonden nummer + 1, dus na een verwijdering wordt het niet herhaald. Of het uniek is of op elke band bij 001 begint, bepaalt het reglement van de contest (IARU R1 VHF/UHF/µW en bijna alle VHF-contests met km: per band; Field Day di Ferragosto: uniek). In sommige contests hangt het af van de **categorie**: in de CQ WPX multi-two en multi-multi, in de ARI DX en de Russian DX multi-multi, in de OK-OM DX multi-two en in de Trans-Tasman multi-multi begint het op elke band bij 001, in de andere categorieën is het uniek. De keuze staat in **Impostazioni › Dati e categoria di questo contest** (Instellingen › Gegevens en categorie van deze contest), regel «Progressivo» (Volgnummer).

### Het log corrigeren

| Actie | Hoe |
|---|---|
| Een QSO bewerken | dubbelklik op de regel, of **Modifica › Modifica QSO selezionato (o l'ultimo)** (Bewerken › Geselecteerde QSO (of de laatste) bewerken) |
| Een QSO verwijderen | Del op de regel, of **Modifica › Cancella QSO selezionato** (Bewerken › Geselecteerde QSO verwijderen); het programma vraagt om bevestiging |
| De laatste wijziging ongedaan maken | **Ctrl+Shift+Z**, of **Modifica › Annulla ultima modifica al log** (Bewerken › Laatste wijziging in het log ongedaan maken) |
| De invoerregel wissen | **Alt+W** |
| Een roepnaam het juiste land geven | Ctrl+rechtsklik op de QSO in het log, **… è di…** (… is van…) |

**Vóór het verwijderen** zegt een venster om welke QSO het gaat en wat je verliest (multipliers en punten): **Cancella (C)** (Verwijderen (C)), **Non contare, X-QSO (N)** (Niet tellen, X-QSO (N)), **Annulla (A)** (Annuleren (A)). Enter en Esc annuleren. De vraag zet je uit in **Modifica › Chiedi prima di cancellare** (Bewerken › Vragen vóór het verwijderen).

Het venster **Modifica QSO** (QSO bewerken):

| Veld | Wat het doet |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (UTC-tijd) | tijdstip van de QSO |
| Frequenza (Frequentie) | in kHz (14025.0) of in MHz (14.025); de band wordt uit de frequentie herberekend |
| Modo (Mode) | mode van de QSO; van CW naar SSB worden de standaardrapporten 599 59, en omgekeerd, ook in de verzonden uitwisseling |
| Nominativo (Roepnaam) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Ontvangen: RST, Ontvangen: Locator, …) | een vak voor elk onderdeel van de uitwisseling van de contest (zoals de aparte ADIF-velden: RST_RCVD, SRX, GRIDSQUARE…); heeft de QSO extra waarden, dan verschijnt **Ricevuto: altro** (Ontvangen: overig) |
| RST inviato (Verzonden RST) | als je die verandert en de verzonden uitwisseling niet aanraakt, wordt ook de uitwisseling bijgewerkt (RST_SENT in de ADIF) |
| Progressivo inviato (Verzonden volgnummer) | als je het nummer wijzigt en de verzonden uitwisseling niet aanraakt, wordt ook de uitwisseling bijgewerkt |
| Scambio inviato (Verzonden uitwisseling) | zoals het in de Cabrillo verschijnt (bv. 599 015) |
| Trasmettitore (Zender) | alleen in categorieën met twee signalen: wie de QSO heeft gemaakt, TX1 of TX2 (run of mult); het is de laatste kolom van de Cabrillo |
| Registrato col CAT perso (Gelogd zonder CAT) | alleen bij die QSO's: haal het teken weg nadat je band en frequentie hebt gecontroleerd |
| Locatore non confermato (Locator niet bevestigd) | alleen bij die QSO's: haal het teken weg als je hem echt hebt gehoord; als je de locator wijzigt, verdwijnt het vanzelf |

Je bewerkt een kopie: de QSO in het log verandert pas met OK. Als de tijd, de frequentie of het volgnummer niet geldig is, blijft het venster open en zegt het wat er mis is; een onmogelijk gegeven (zone 82, een provincie die niet bestaat) kun je houden met **Salva lo stesso** (Toch opslaan). Ongedaan maken geldt voor invoer, wijzigingen en verwijderingen die zijn gedaan sinds het log is geopend; een serie QTC's die samen is opgeslagen, haal je in één keer weg, en een import ook. Bij multi-operator maakt het alleen ongedaan wat je op deze pc hebt gedaan, en dat komt ook bij de andere posities aan. **Non contare (X-QSO)** (Niet tellen): het selectievakje in het bewerkingsvenster (rechtsklik op de rij), of het item in het menu Modifica, houdt de QSO in het log met 0 punten en zonder multipliers; de rij toont «(non conta)» en in de Cabrillo komt hij eruit als `X-QSO:`, zodat het tegenstation niet «niet in het log» wordt. Het station kan opnieuw gewerkt worden. Ook `X-QSO:`-regels van een geïmporteerde Cabrillo tellen niet. In EDI-bestanden komt hij eruit als regel `ERROR`: 0 punten, de tijd en het nummer dat je hebt verzonden blijven staan.

**Deze roepnaam is van…** Als cty.dat een station het verkeerde land geeft (een expeditie, een speciale roepnaam), rechtsklik dan op de spot en kies **… è di…** (… is van…), of Ctrl+rechtsklik op de QSO in het log: zoek het land en vul, als dat nodig is, CQ- en ITU-zone in. Het geldt ook met /P, /M en /QRP, voor alle contests; punten en multipliers worden meteen opnieuw berekend. Met **Togli l'eccezione** (Uitzondering verwijderen) is alles weer zoals in cty.dat.

### Activiteitsuren en pauzes (Ctrl+O)

Veel reglementen beperken de activiteitsuren van de single operator: CQ WPX 36 uur van 48, WAE 36 van 48, ARRL 10 m 36 van 48, Sweepstakes 24 van 30 (alle stations), ARRL RTTY Roundup 24 van 30 met hoogstens twee pauzes, NAQP 10 van 12, IOTA 12 van 24 in de categorie 12 uur, CQ WW en WPX «Classic» 24 van 48, VHF «6 uur» in hoogstens twee periodes. CQ WW, ARRL DX en IARU HF hebben geen limieten. **Visualizza › Ore di attività e pause** (Beeld › Activiteitsuren en pauzes) (Ctrl+O) toont, voor de categorie gekozen in *Dati e categoria di questo contest* (Gegevens en categorie van deze contest):

- de regels: maximale uren, minimale pauze, maximaal aantal pauzes of periodes, 10-minutenregel en bandwissels per uur bij multi's, met de bron in het reglement (nog niet bevestigde limieten zijn als voorlopig gemarkeerd);
- groot de gebruikte uren, de resterende (groen, oranje onder 30 minuten, rood als ze op zijn), de lopende pauze en hoeveel pauze je nog moet nemen om het einde te halen;
- de tijdlijn van de contest: activiteit in blauw, geldige pauzes in groen, te korte gaten (die als activiteit tellen) in oranje, opgegeven pauzes boven de balk, «nu» in rood;
- de lijst van de stukken zonder QSO, met welke als pauze gelden en welke niet;
- de tips: hoe laat de uren op zijn als je zonder stoppen werkt, hoeveel pauzes er nog zijn, de uren van de dag met tot nu toe de minste QSO's (de beste om te stoppen).

**Hoe ze geteld worden.** Zoals de logcheckers doen, is elke minuut met minstens één QSO (of een QTC in de WAE) activiteit; een reeks minuten zonder QSO is alleen een geldige pauze als ze de minimale duur haalt, anders telt ze als activiteit. Laat dus tussen twee QSO's één minuut meer dan het minimum: voor een pauze van 60 minuten, na een QSO om 12:00 de volgende om 13:01 of later (12:00 → 13:00 laat maar 59 vrije minuten). De tijd voor de eerste QSO en na de laatste is pauze; in de Stew Perry tellen ook die minuten als activiteit als het gat korter is dan 30 minuten. In de ARRL RTTY Roundup gelden alleen de twee langste pauzes. Als je de limiet overschrijdt, zegt het programma vanaf welk tijdstip en hoeveel QSO's het risico lopen niet te tellen (veel reglementen tellen alleen de eerste uren). Het is alleen een waarschuwing, behalve in de 6-uurscategorieën op VHF (hieronder): je kunt blijven loggen en de extra QSO's blijven in het log en in de score (ook in de Sweepstakes, 24 uur van 30): de logchecker beslist.

**6-uurscategorieën op VHF** (Trofeo ARI 59 en 60, Marconi 59, IARU 6H en dergelijke). De telling begint bij de eerste QSO en is niet te kiezen: de eerste pauze die lang genoeg is telt, gemeten van de ene QSO tot de andere. Hier blijven QSO's die na de 6 uur zijn gemaakt in het log, maar ze zijn 0 punten waard. In de Marconi lopen de 6 uur aan één stuk door, pauzes inbegrepen. Waar de uren per band worden geteld (Trofeo ARI, Marconi, IARU 6H), tellen ook het venster en de waarschuwingen elke band apart: het venster toont de gebruikte band, of die van de laatste QSO, en schrijft erbij welke. In de reglementscontrole staat de band vóór de regel, bv. «2 m: …».

**Classic-score.** Als de categorie de overlay CLASSIC bevat (CQ WW, CQ WPX), verschijnt onder de score «Classic (prime 24 h di attività)» (Classic (eerste 24 uur activiteit)) met de score van alleen de eerste 24 uur activiteit, geteld zoals hierboven met pauzes van minstens 60 minuten: het reglement zegt dat, als het log er meer heeft, alleen de eerste 24 tellen. Als je ze hebt overschreden, zegt de regel vanaf welk tijdstip de QSO's niet tellen voor de Classic; de normale score blijft die van het hele log. Dezelfde regel staat in het overzicht en in de reglementscontrole.

**FT4 Field Day, 12-uurscategorieën.** Kies bij «Tijd» 12-HOURS: het programma telt zelf de 12 UTC-klokuren met de meeste punten, ook als ze niet op elkaar volgen; naast de score lees je bijvoorbeeld «(12/20 h)».

**Opgegeven pauzes.** «Inizio pausa» (Begin pauze) en «Fine pausa» (Einde pauze) markeren de pauze die je nu neemt; «Aggiungi pausa…» (Pauze toevoegen…) voert er een met de hand in (`gg/mm hh:mm - gg/mm hh:mm`, ook alleen `hh:mm - hh:mm`, met een opmerking na de puntkomma). Het programma zegt of ze geldig is, te kort, of dat er een QSO in valt. Altijd tellen de minuten zonder QSO in het log: een pauze opgeven dient om haar te volgen. De start van de contest volgt uit het reglement en de eerste QSO; met «Cambia inizio…» (Start wijzigen…) kies je hem zelf. In contests met rondes of avonden geldt een met de hand ingevoerde start alleen voor zijn eigen ronde, die van die dag met de dichtstbijzijnde tijd: de andere banden en de andere avonden houden hun eigen tijden. **Test-QSO's.** Als er op het begintijdstip weinig QSO's in het log staan (hoogstens 30) uit de drie uur ervoor, vraagt het programma of je ze wilt archiveren en weer bij 001 wilt beginnen; een volledige kopie van het log blijft in de logmap, in een bestand `.prova-….yalog`. Het venster neemt de focus niet over, dus je kunt doortypen. Als het reglement geen tijd noemt, verschijnt de vraag pas nadat je die met «Cambia inizio…» hebt gekozen.

**Lopende pauze.** In contests met een urenlimiet verschijnt na 10 minuten zonder QSO naast de klok bijvoorbeeld «Pauze 0:42, geldig om 04:01»; zodra ze geldt, wordt dat «al geldig». Als je in de laatste 20 minuten voordat ze geldt weer begint, en je hebt die pauze nodig, waarschuwt het programma en wordt het commando niet uitgevoerd: herhaal het om weer te beginnen, Esc om in pauze te blijven. Als je al aan het roepen bent, vraagt het niets.

**Tijden op de band.** Als jouw categorie de 10-minutenregel of een maximum aan wissels per uur heeft, lees je naast de klok «20 m: vrij om 14:13» en «wissels 9/10»: dat geldt ook voor single-operators (bijvoorbeeld in de EUHFC, waar ook het wisselen van mode telt). In oranje zit je op de limiet, in rood is een QSO nu tegen de regels; als je te vroeg wisselt, zegt een waarschuwing waarom. Met één pc wordt het zenden niet geblokkeerd; met meerdere posities in het netwerk wel, behalve de microfoon (hoofdstuk 12, **TX VERBODEN**).

De twee tellingen en hun waarschuwingen zet je uit in het venster van de activiteitsuren (Ctrl+O).

**CQ Bande Basse Italia, 160 m.** Het reglement staat hoogstens 10 minuten toe vanaf het eerste QSO op 160, daarna 10 minuten pauze; een QSO op een andere band sluit de sessie. Naast de klok staat de aftelling («160 m: tot 18:42» of «160 m: pauze tot 18:53»), met een waarschuwing 2 minuten voor het einde. Een QSO tijdens de pauze kan worden gelogd, maar het programma waarschuwt; het zegt het ook als je naar 160 m gaat voordat de pauze voorbij is. Het ontvangen MDXC-nummer komt in het derde veld: het telt voor 10 punten (20 voor IQ en IY).

Als er nog 30 en 10 minuten activiteit over zijn, en als ze op zijn, verschijnt een melding in de balk onderaan (uit te zetten in hetzelfde venster).

**Pc wakker.** Tijdens de contest, met het log open, gaat de pc niet in de slaapstand en blijft het scherm aan; na afloop van de contest, of als het programma is gesloten, is alles weer zoals voorheen. Standaard staat dit aan en je zet het uit in dit venster. Op Linux is `systemd-inhibit` nodig, op Mac `caffeinate`, die meestal al aanwezig zijn; op Linux en Mac is het nog niet getest.

**Klok.** Bij het starten en daarna elk uur vraagt het programma de tijd aan een NTP-server (pool.ntp.org, daarna time.google.com) en waarschuwt als de pc-klok meer dan 2 seconden afwijkt, met hoeveel: synchroniseer de tijd in het besturingssysteem, liefst voor de contest, want de QSO-tijden komen van de pc. De pc-tijd wordt niet gewijzigd. De controle zet je uit, of voer je meteen opnieuw uit, in het venster van de activiteitsuren; zonder netwerk of met UDP-poort 123 dicht zegt het programma dat één keer: vergelijk de tijd met de hand.

### Reglementscontrole en te controleren QSO's

**File › Verifica del regolamento** (Bestand › Reglementscontrole) controleert het log vóór het insturen: categorie, in de uitwisseling verzonden vermogen boven het maximum van de categorie (ARRL DX van buiten W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Verzonden vermogen 1000 W, categorie LOW (max 100 W))), niet-toegestane QSO's of buiten het segment, activiteitsuren en pauzes, Classic-score indien opgegeven, 10-minutenregel en bandwissels (geteld per zender, en ook per mode waar het reglement dat zegt), volgnummers die niet oplopen, waar en wanneer het log in te sturen. Daaronder staat de lijst van **QSO da rivedere** (te controleren QSO's), één per regel met de reden:

- roepnaam die niet in MASTER.SCP staat (voor /P, /MM en dergelijke geldt ook de thuisroepnaam): «unico, non in MASTER.SCP» (uniek, niet in MASTER.SCP) als je hem maar één keer hebt gewerkt, anders hoe vaak;
- zonder geladen MASTER.SCP, alle unieke roepnamen;
- CQ- of ITU-zone anders dan verwacht: uit de call history, of uit cty.dat in landen met maar één zone (voor de VS, Canada, Aziatisch Rusland, Australië, Brazilië en de andere landen met meerdere zones alleen uit de call history). De /MM's van de CQ WW worden niet vergeleken.
- VHF-contests (niet die via de Maan): afstand boven het plausibele maximum voor band en mode, «spesso un locatore copiato male» (vaak een verkeerd overgenomen locator). Maxima in telefonie en CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 en 9 cm 1000, 6 en 3 cm 900, 24 GHz 600, millimetergolven 400–200; met FT8/FT4 en meteor scatter (MSK144, JT6M, FSK441) iets meer (2 m: 2500 en 2400 km). De 6 m (Es, F2) wordt niet gecontroleerd.
- ARRL 160 m: ARRL/RAC-sectie die niet klopt met het gebied van de roepnaam (bv. W1ABC die STX geeft; KH6 = PAC, KL7 = AK, KP4 = PR of VI, VE3 = ONE/ONN/ONS/GH). Tijdens de QSO verschijnt dezelfde waarschuwing onder de velden («— accettata come scritta» (geaccepteerd zoals geschreven)) en de QSO wordt gelogd zoals hij is: in de VS mag je buiten je eigen gebied werken, de portable «W1ABC/5» geldt voor gebied 5.
- waarde geaccepteerd buiten de lijst (bv. «sezione QQQ non in elenco» (sectie QQQ niet in de lijst), of een powiat van de SP DX RTTY die niet in de officiële lijst staat);
- QSO gelogd terwijl de CAT was weggevallen: «controleer band en frequentie»;
- QSO in multi-operator gemaakt terwijl de regel het zenden verbood: «controleer de bandwissels» (hoofdstuk 12);
- mode die de contest niet voorziet: 0 punten;
- band, of mode op die band, die het reglement niet toestaat;
- aan te vullen QSO's, met wat er ontbreekt, en QSO's gemaakt na het einde van de contest;
- niet-bevestigde locator, en locator die niet bij het land past;
- onmogelijk rapport en onvolledige roepnaam;
- onbekend land, en hetzelfde station gewerkt met en zonder /P, /QRP, /M of /A;
- zone, provincie, sectie, eiland of locator anders dan wat hetzelfde station in de andere QSO's heeft gezonden: «Zone 04, in de andere QSO's 05»;
- een maar één keer gewerkte roepnaam die bijna gelijk is aan een vaker gewerkte: «lijkt op K5ZD, 3 keer gewerkt».

**ARRL 10 m, gemengde uitwisseling.** W/VE en XE (ook KH6 en KL7) geven staat of provincie, de DX een volgnummer. Als een DX een afkorting geeft of een W/VE/XE een nummer, wordt de QSO gelogd zoals geschreven, met een waarschuwing onder de velden («… — accettato come scritto» (geaccepteerd zoals geschreven)) die niet blokkeert; de reglementscontrole zegt hoeveel het er zijn. De QSO is zijn punten waard; een nummer in plaats van de staat geeft geen multiplier, terwijl voor een DX de multiplier toch van de roepnaam komt.

**QTC's van de WAE.** De controle en de Cabrillo-controles zeggen ook of een QTC die je hebt gezonden afwijkt van de QSO zoals die nu in het log staat («gezonden «0648 DL1ABC 12», nu in het log «0648 DL1ABD 12»»), of dat die QSO er niet meer is. In het bestand blijft de QTC staan zoals hij echt is gezonden.

**Dubbelklik** op een regel opent **Modifica QSO** (QSO bewerken); na OK wordt de lijst bijgewerkt. De juiste roepnamen blijven zoals ze zijn: de lijst dient om ze opnieuw te controleren, er wordt niets verwijderd.

In de WAE volgt de lijst van **QTC da rivedere** (te controleren QTC's), één regel per serie: tijd buiten de contestperiode; roepnaam van een ontvangen regel die niet in MASTER.SCP staat (indien geladen); onvolledige serie (minder regels dan opgegeven in «n/m») of regel zonder tijd, roepnaam of nummer; nummering van de eigen series overgeslagen, herhaald of achteruit, en serie van hetzelfde station twee keer ontvangen; meer dan 10 QTC's met hetzelfde station; QSO gerapporteerd aan het station zelf; QTC in een niet toegestane richting (EU-EU, of DX-DX in CW/SSB).

## 6. Macro's F1–F12

De toetsen F1–F12 (of de knoppen rechts van de invoerregel) sturen de macro van de huidige modus: CW, RTTY (ook PSK en de andere digitale modi) of het spraakbericht in SSB, FM en AM. Op de knop staat het label van de macro.

**Rechtermuisknop op een knop**: er opent een klein venster met het bericht van die toets, in de modus en de serie die in gebruik zijn; **Tutte le macro…** (Alle macro's…) opent het volledige venster.

**Andere berichten in S&P.** Elke toets kan een eigen bericht voor S&P hebben, in CW, RTTY en telefonie. Het is optioneel: is het leeg, dan geldt in S&P dat van RUN, en standaard zijn ze allemaal leeg. Om het te schrijven ga je naar S&P en rechtsklik je op de knop: **Messaggio di RUN…** (RUN-bericht…) opent dat van RUN, **Togli la versione S&P** (S&P-versie verwijderen) keert terug naar het gemeenschappelijke bericht. Knoppen met een S&P-bericht zijn *cursief*. Als F1 in S&P een bericht zonder «CQ» heeft (bijvoorbeeld `QRL?`), zet hij je niet in RUN. Voor de QTC-berichten is er maar één serie.

### Standaardmacro's

| Toets | CW | RTTY | SSB (label) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Uitwisseling) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (Mijn call) |
| F5 | `!` | `!` | Suo call (Zijn call) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** is een bericht zonder toets: ESM zendt het wanneer alleen de locator ontbreekt. In CW en RTTY schrijf je het in **Controlla i messaggi** (Controleer de berichten, hieronder) of in het venster met de berichten, regel **ESM: manca il locatore** (ESM: locator ontbreekt); in telefonie is het een WAV-bestand, dat je daar kiest.

### Controleer de berichten

Elke keer dat je een nieuwe contest begint, opent na de basisgegevens **Controlla i messaggi** (Controleer de berichten). Er is een tabblad voor elke mode van de contest: links hoe elk bericht is geschreven, rechts hoe het de lucht in gaat, met een voorbeeldroepnaam. Hier wordt niets gezonden.

- Problemen zijn gemarkeerd met ⚠: CQ leeg of zonder je roepnaam, uitwisseling leeg of ontbrekend, niet herkend commando tussen accolades, WAV-bestand dat er niet meer is.
- In CW en RTTY corrigeer je de tekst daar; in telefonie laat **▶** het bestand horen, zonder PTT.
- In contests met locator is de laatste regel, **ESM**, het bericht «LOC?».
- **Vanno bene, comincia** (In orde, beginnen; ook Enter) slaat op; **Tutte le macro…** (Alle macro's…) opent het volledige venster; **Chiudi senza cambiare** (Sluiten zonder te wijzigen) laat alles zoals het was.

### Variabelen

| Variabele | Wordt |
|---|---|
| `*` of `{MYCALL}` | je eigen roepnaam |
| `!` of `{CALL}` | de roepnaam in het veld |
| `#` of `{NR}` | het te verzenden volgnummer (3 cijfers) |
| `{EXCH}` | de te verzenden uitwisseling volgens de contest; het rapport is dat van het vak **RST tx** |
| `{LOC}` | je eigen locator |
| `{WIPE}` | zendt niet: wist de invoerregel |
| `{SPOT}` | zendt niet: stuurt een spot van de roepnaam in het veld op de huidige frequentie naar het cluster |
| `{LOG}` | logt de QSO na het bericht, in CW, RTTY en fonie. Bij een onvolledige uitwisseling zendt het niet en waarschuwt het; met een leeg roepnaamveld zendt het alleen het bericht |
| `<` en `>` (alleen CW) | snelheid +2 of −2 WPM vanaf dat punt; aan het eind van het bericht keert de met PgUp / PgDn gekozen snelheid terug, ook als je die intussen hebt gewijzigd |
| `{CR}` (alleen RTTY) | nieuwe regel op dat punt |

In CW wordt 599 altijd 5NN; in het volgnummer worden nullen en negens afgekort volgens **Numeri tagliati in CW** (Afgekorte cijfers in CW, hoofdstuk 15). Zones en de andere velden blijven altijd in cijfers: in de CQ WW wordt «5NN 15» verzonden, ook als het volgnummer van de QSO hetzelfde getal is als de zone. In de ARRL DX van buiten W/VE wordt het vermogen precies verzonden zoals je het schrijft in *Potenza (W)* (Vermogen (W)) van de stationsgegevens («5NN 100», «5NN 1000»): geen automatische 1K of KW en geen afgekorte cijfers; als je «KW» of «1TT» verkiest, schrijf ze in de macro's.

De standaardmacro's hebben geen `{LOG}`: wil je het gebruiken, zet het dan aan het eind van het groetbericht, bijvoorbeeld F3 = `TU * {LOG}`. Met ESM aan wordt de QSO toch maar één keer gelogd.

### Automatische nieuwe regel in RTTY

In de RTTY-sectie van het macrovenster staat **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Automatische nieuwe regel — Nieuwe regel vóór en na elke RTTY-macro (aanbevolen)), standaard aan. Elke macro begint op een nieuwe regel en eindigt met een regelovergang, zoals in MMTTY en in contestprogramma's: wie ontvangt, ziet elke overgang op een eigen regel. Uitgeschakeld wordt alleen de tekst verzonden, gevolgd door een spatie.

### Macro's van N1MM importeren

**File › Importa › Macro N1MM (.mc)…** (Bestand › Importeren › N1MM-macro's (.mc)…) leest een of meer `.mc`-bestanden. De toetsen F1–F12 van de twee secties, RUN en S&P, worden gebruikt; S&P-toetsen die gelijk zijn aan die van RUN worden niet gekopieerd. De groep wordt zo bepaald: bestand met WAV of met «SSB» in de naam → spraakberichten; «Digi» of «RTTY» in de naam, of `{TX}` in de tekst → RTTY; anders CW. De variabelen van N1MM worden omgezet (`{SENTRST}` → 599, `#` → `{NR}`); de variabelen die YA-CONTEST niet kent, worden verwijderd.

## 7. CW

### Zenden

De keyer kies je in **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Instellingen › Radio, keyer en audio › CW-seinen):

| Keuze | Hoe er wordt gezonden |
|---|---|
| none | geen keyer |
| winkeyer | WinKeyer op de gekozen poort; snelheid, gewicht en PTT-tijden (van de gebruikte band) komen van YA-CONTEST |
| dtr / rts | DTR- of RTS-lijn van een seriële poort (ook dezelfde als die van de CAT, met de interne brug) |
| audio | CW-toon naar de audio-ingang van de radio, die in USB/AM/FM blijft; berichten die je na elkaar indrukt, komen in de wachtrij |
| cat | de CW wordt door de radio via CAT gegenereerd, als Hamlib dat toestaat |

Met DTR/RTS wordt geen aparte PTT gebruikt als de PTT dezelfde lijn gebruikt als de keyer.

**Snelheid.** PgUp / PgDn: ±2 WPM, direct ook op de keyer (van 10 tot 60 WPM). De snelheid blijft opgeslagen. In de macro's veranderen `<` en `>` haar voor een stuk; als je tijdens dat stuk op PgUp of PgDn drukt, blijft het verschil behouden.

**CW via CAT.** De snelheid van YA-CONTEST gaat ook naar de keyer van de radio, als die het commando accepteert; anders blijft de op de radio ingestelde snelheid gelden. **Yaesu**-radio's (bv. FTDX10, FT-891) zenden alleen hele woorden: wat je op het CW-toetsenbord typt, vertrekt bij de spatie of na een korte pauze, en elk woord wacht tot het vorige klaar is. Icom, Kenwood en Elecraft accepteren ook één letter tegelijk. **CW-toetsenbord via CAT** (Instellingen › Radio, keyer en audio) bepaalt de keuze: automatisch, letter voor letter, per heel woord. Werkt er iets niet, zet dan **Gedetailleerd logboek** aan: het bestand `dettaglio.log` in de diagnosemap vermeldt wat er is verzonden, wanneer en met welke fout.

**Gewicht.** **Peso del CW** (CW-gewicht): 50 = normaal (streep = 3 punten), hoger = zwaardere tekens, van 25 tot 75. Geldt voor DTR/RTS, WinKeyer en audio.

**Esc** stopt de uitzending direct, waar de focus ook staat.

De verzonden tekst verschijnt in rood in het paneel **Testo ricevuto** (Ontvangen tekst), op een nieuwe regel, **teken voor teken terwijl hij wordt uitgezonden** (met WinKeyer en met de keyer op DTR/RTS; met CW via CAT alles bij het begin), wanneer het paneel zichtbaar is (CW met de decoder aan). Als je onderbreekt met **Esc**, zie je tot waar hij gekomen is.

### CW-toetsenbord (Ctrl+K of Alt+K)

Alleen in CW. **Ctrl+K** of **Alt+K** opent het venstertje **Tastiera CW** (CW-toetsenbord):

- bij het openen wordt de PTT ingeschakeld (na de controle van multi-operator en eindtrap);
- elk teken dat je typt, gaat direct weg (bij CW via CAT op Yaesu-radio's elk woord); wissen haalt niet terug wat al is verzonden;
- **Enter**, of nogmaals **Ctrl+K** / **Alt+K**, sluit het venstertje na het laatste teken in de wachtrij en laat de PTT los;
- **Esc** stopt de uitzending direct en sluit, ook terwijl op het laatste woord wordt gewacht;
- de verzonden tekst verschijnt in rood in Testo ricevuto, terwijl hij wordt uitgezonden.

In RTTY brengen **Ctrl+K** / **Alt+K** de cursor daarentegen naar het paneel voor vrije tekst (zie het hoofdstuk RTTY).

Er is een geconfigureerde CW-keyer nodig; in een andere modus zegt het programma «Tastiera CW: passa prima in CW» (CW-toetsenbord: schakel eerst naar CW).

### Ontvangst: decoder en waterval

Met **Decodificatore CW** (CW-decoder) aan (standaard) toont het paneel **Testo ricevuto** in CW-modus de tekst die is gedecodeerd uit de audio-ingang van de radio, met daarboven de **horizontale waterval**. De decoder komt van CWKey van IZ0JNY.

- De decoder pakt het signaal binnen het CW-filter dat uit de radio wordt gelezen (als de radio het niet doorgeeft, de waarde in **Filtro CW della radio** (CW-filter van de radio), standaard 500 Hz) rond de **Pitch CW** (CW-pitch, standaard 600 Hz) en volgt het.
- **DeepCW** (neuraal netwerk van e04, port door IZ0JNY) neemt zwakke signalen en signalen met QSB veel beter op, met ongeveer 2 seconden vertraging op de tekst; snelheid en vergrendeling blijven van de klassieke decoder. Het zit niet in het pakket voor Windows 7.
- De statusregel van het paneel toont snelheid (met «~» zolang hij niet vergrendeld is), gedecodeerde frequentie, pitch, SNR en of DeepCW actief is.

**De CW-waterval.** De tijd loopt van links naar rechts (het heden rechts), de frequentie staat verticaal. De band van het gedecodeerde signaal is gemarkeerd en eronder verschijnen de gedecodeerde letters, uitgelijnd op de tekens.

| Muis | Effect |
|---|---|
| klik op een spoor | met de radio aangesloten verschuift de radio naar het signaal, dat op de pitch valt (zero beat); zonder radio verplaatst de decoder zich naar die frequentie |
| rechtsklik op een spoor | split: de zendfrequentie gaat naar het aangeklikte signaal, de ontvangst blijft waar hij is; rechtsklik op de pitch-lijn = split uit |
| scrollwiel | zichtbare seconden (van 3 tot 20): minder seconden = loopt sneller en de tekens zijn breder |
| Ctrl + scrollwiel | intensiteit |
| Shift + scrollwiel | wit van sterke signalen: bij 0 stopt de schaal bij groen |

Het keuzemenu in de titel van het paneel kiest de zichtbare seconden: 3, 5, 8, 10, 15, 20 s (standaard 10); de keuze blijft bewaard.

De gedecodeerde tekst toont geen tijden; met UTC-tijden gaat hij naar het bestand `log/decodifica_AAAAMMGG.txt`.

**Roepnamen uit de decoder.** Het programma leest de gedecodeerde tekst en haalt er de roepnaam uit, ook als die «aan elkaar geplakt» binnenkomt, zoals bij echte signalen gebeurt: in «CQCQW3RJ W3R J W3RJ» haalt het de vastgeplakte CQ ervoor weg, voegt het de gebroken stukken weer samen («W3R J» → W3RJ) en houdt het de vorm aan die het vaakst herhaald is. Een roepnaam telt als hij twee keer is binnengekomen of na CQ, TEST, DE of QRZ; MASTER.SCP, de call history en het log bevestigen hem (een roepnaam die de databases niet kennen moet zowel herhaald zijn als na CQ komen). Als hij herkend is, wordt de roepnaam **groen** in de ontvangen tekst (klikken op «CQCQW3RJ» zet W3RJ in het veld), onder het veld en bovenaan de check partial verschijnt **«Dal decodificatore: W3RJ (CQ)»** (Uit de decoder) (klik = in het veld) en in de band map ontstaat een **SKM**-spot op zijn frequentie. In **S&P** gaat de roepnaam vanzelf in het veld als dat leeg is (vak **Nominativo dal decodificatore** (Roepnaam uit de decoder), standaard aan; nooit voor een dubbele); in **RUN** wordt het veld niet aangeraakt: één klik volstaat. Na een QSY van meer dan 150 Hz begint het opnieuw.

**Audioskimmer (doorlaatband van de ontvanger).** Met het vak aan (standaard) gaat dezelfde audio van de radio ook naar een skimmer die **alle CW binnen het filter tegelijk** decodeert (van 200 tot 3200 Hz toonhoogte, tot 8 signalen, de sterkste eerst, ook als ze maar 70 Hz uit elkaar liggen), niet alleen die op de pitch. Roepnamen die **CQ of TEST** roepen (bv. «CQ IZ0JNY», «TEST IZ0JNY») of zich herhalen, gaan als **SKM**-spots in de band map (lichtblauwe ruit, «SKM nn wpm»), op de echte frequentie: dial + (toon − pitch), omgekeerd in CW-R. Op HF komt wie een ander station antwoordt er niet in; dat wijzig je in **Filtri › Skimmer: anche chi è in QSO** (Filters › Skimmer: ook wie in QSO is, hoofdstuk 11). Om er meer te zien helpt een breed filter (2,4–3 kHz): het eigen filter voor CW is standaard 600 Hz en is breder te zetten met Ctrl+Shift+F of in de instellingen (hoofdstuk 10); tijdens het zenden luistert de skimmer niet en bij elke QSY begint hij opnieuw. De statusregel van het paneel toont hoeveel kanalen open zijn en hoeveel spots hij heeft gegeven. Hij kan goed overweg met schone signalen vanaf ongeveer 5 dB boven de ruis in 500 Hz (ongeveer 10 dB in zijn kanaal van 31 Hz), ook op 38 WPM; met QRM, sterke QSB of onregelmatig handseinen kan hij tekens verliezen of verkeerd lezen, daarom telt alleen wat zich herhaalt of na CQ/TEST komt.

**Begeleide decodering met MASTER.SCP en call history.** Met het vak aan (standaard; Impostazioni › Radio, keyer e audio (Instellingen › Radio, keyer en audio), geldt voor CW en RTTY) worden de roepnamen van de decoder en van de skimmers vergeleken met die je verwacht te horen: MASTER.SCP/Master.dta, call history, roepnamen die al in het log staan en die in de band map (deze laatste twee wegen zwaarder). De vergelijking houdt rekening met de typische fouten van de mode: in CW verwisselde, verloren of extra punten en strepen (E↔T, S↔H, H↔5), een losse E of T ervoor of erachter, een gesplitst teken of twee samengesmolten (W → AT), een niet herkend teken «*»; in RTTY de verloren letter/cijfer-omschakeling (DLQABC → DL1ABC) en verkeerde bits van de code; in beide de door een verloren spatie aan elkaar geplakte woorden («DL1ABCTEST»). Meerdere kopieën van dezelfde roepnaam met verschillende fouten worden opgeteld. De regels: een gelezen roepnaam die al in een lijst staat **wordt niet veranderd** tenzij met veel sterker bewijs; een die de juiste vorm heeft maar in geen enkele lijst staat (een **nieuw station**) blijft zoals hij is, met het **«?»**, en wordt alleen gecorrigeerd als de kandidaat al in het log of in de band map staat; een tekst die geen roepnaam is («TDL1ABC», «W*WP») wordt alleen gecorrigeerd als de kandidaat duidelijk de waarschijnlijkste is. De **ontvangen tekst wordt nooit herschreven**: in het paneel blijft de gedecodeerde tekst staan; het voorstel «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» (Uit de decoder: DL1ABC (CQ · gelezen TDL1ABC)) toont de gelezen tekst ernaast; een **onzekere** roepnaam verschijnt met het **«?»** en vager, en gaat in S&P alleen vanzelf in het veld als hij meerdere keren gelijk is binnengekomen zonder correcties (nieuw station), nooit als het een onzekere correctie is; in de band map staat een onzeker SKM-spot cursief met «?» en «forse …» (misschien …, het waarschijnlijkste alternatief), een gecorrigeerd spot vermeldt «letto …» (gelezen …) in het commentaar. In RTTY worden roepnamen die na CQ/TEST/DE/QRZ worden geroepen of herhaald (ook binnen de woorden { } van Repeat Match) gemarkeerd en voorgesteld zoals in CW, maar het veld wordt niet vanzelf ingevuld. In contests die databases verbieden (bv. WRTC) worden alleen de roepnamen uit het log gebruikt. Metingen op de testbank (`YaBench calls`, synthetische audio met echte roepnamen uit MASTER.SCP, één op vijf uit de lijst gehaald als nieuw station): juiste roepnamen in CW van 52 naar 55 % (58 % met de band map), in RTTY met DeepRTTY van 66 naar 68 % (73 % met de band map; bij −12 dB van 24 naar 34 %, 48 % met de band map), geen enkele juiste roepnaam in een verkeerde veranderd en geen enkel nieuw station bedorven; details in tools/bench/README.md.

## 8. RTTY

### Zenden

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Instellingen › Radio, keyer en audio › RTTY-zenden):

| Keuze | Hoe er wordt gezonden |
|---|---|
| afsk | audiotonen (mark en space) naar de radio, via de geluidskaart, de LAN-audio of TCI |
| fsk-dtr | FSK op de DTR-lijn van een seriële poort |
| fsk-rts | FSK op de RTS-lijn |
| fsk-uart | FSK vanaf een seriële poort op 45,45 baud |

**Tono mark** (Mark-toon, standaard 2125 Hz; voor oudere radio's kan 1275 worden gebruikt) en **Shift** (standaard 170 Hz) gelden voor AFSK-zenden en voor de ontvangst. Ze zijn ook te wijzigen in de RTTY-kolom (hieronder, «Ontvangst»). Hamlib geeft de mark-toon van de radio niet door: vul bij FSK hier dezelfde waarde in als in het menu van de radio.

**FSK op DTR/RTS en gedeelde poort.** De FSK-poort is de poort gekozen in **Porta FSK** (FSK-poort); als die leeg is, die van de PTT via lijn, anders die van de CW op DTR/RTS (bv. een interface op COM2), anders die van de CAT. Zo kunnen FSK, CW en PTT op dezelfde poort zitten. Als FSK is gekozen maar de lijn of de poort niet beschikbaar is, **zendt het programma niet** en meldt het dat: met de radio in RTTY zou de AFSK-audio alleen de mark geven.

**Ritardo PTT → RTTY** (Vertraging PTT → RTTY, standaard 150 ms): vóór het eerste teken. In AFSK wordt de mark-toon gezonden, in FSK blijft de PTT ingeschakeld op de mark; wie ontvangt, vergrendelt en mist de eerste letters niet. Op een band met mastvoorversterker komt de vertraging niet onder het gekozen minimum (hoofdstuk 10). In FSK zendt de radio zodra de PTT sluit: daar is een sequencer nodig.

De verzonden tekst verschijnt in rood in het paneel **Testo ricevuto** (Ontvangen tekst), op een nieuwe regel, **terwijl hij wordt uitgezonden**: in FSK teken voor teken zoals de keyer het stuurt, in AFSK volgens de timing van de uitzending (PTT-vertragingen, mark-toon, ongeveer 165 ms per teken op 45,45 baud). Een AFSK-bericht dat je start terwijl er een ander in de lucht is, wacht op zijn beurt. Met **Esc** stopt alles, ook de wachtende berichten, en stopt de echo waar de uitzending is gestopt. In het bestand `decodifica_AAAAMMGG.txt` is het gemarkeerd met `[TX]`.

### Vrije RTTY-tekst

Onder de ontvangen tekst staat, alleen in RTTY, een paneel van 2–3 regels om vrije tekst te typen, zoals het zendvenster van MMTTY (slechts één op kleine schermen):

| Toets | Wat het doet |
|---|---|
| Enter, of de rode knop **TX** in het paneel | zendt de getypte tekst (met regelovergang ervoor en erna, als het vakje bij de RTTY-macro's aan staat) en maakt het paneel leeg |
| Shift+Enter | nieuwe regel binnen het paneel, zonder te zenden |
| Esc | maakt het paneel leeg |
| Ctrl+K, Alt+K | brengen in RTTY de cursor naar het paneel |

**Zenden tijdens het typen** (optioneel, macrovenster, onderdeel RTTY): de PTT sluit bij het eerste teken en de letters gaan meteen weg, zonder op Enter te wachten. **Enter** (of **TX**) sluit na de laatste, **Esc** stopt alles; na 20 seconden zonder typen wordt de uitzending vanzelf afgesloten. Wissen haalt niet terug wat al is verzonden. In FSK worden, als je niet typt, rusttekens gezonden die de ontvanger vergrendeld houden; in AFSK gaat de tekst in groepen weg en is er in de pauzes geen toon.

### Ontvangst

In RTTY toont het paneel **Testo ricevuto** (Ontvangen tekst) links de tekst van de IonoTTY-engine van OK2ZAW en rechts een **kolom** met het spectrum en de **verticale waterval**, het **afstemkruis**, de RTTY-instellingen en de bediening voor de **afstemming van de radio** (onder het kruis, of ernaast als het paneel laag is). De statusregel staat in de titel.

| Bediening | Wat het doet |
|---|---|
| statusregel | shift, midden van het toonpaar (met de AFC-afwijking), SNR, vergrendeld / aan het zoeken, omgekeerd, toon uitgeschakeld |
| decoder: C (DeepRTTY) / A / B | welke decoder wordt getoond; de keuze blijft bewaard van de ene start tot de volgende (standaard C) |
| AFC | de decoder volgt het midden van het toonpaar binnen ±60 Hz (uit: ±20 Hz). Standaard aan |
| ATC | egaliseert de twee tonen: selectieve fading (één toon die wegvalt) doet geen tekens verliezen. Standaard aan |
| { } | Repeat Match aan of uit. Standaard aan |
| mark / shift | tonen in Hz: intypen en bevestigen met Enter, of pijltjes omhoog/omlaag en muiswiel (±5 Hz). Decoder, waterval, kruis en filter van de radio volgen ze |
| filter (bv. 250 Hz) | breedte gelezen uit de radio; klik = smal / breed |
| Altre… (Meer…) | opent Impostazioni › Radio, keyer e audio (Instellingen › Radio, keyer en audio) |

AFC, ATC, { }, mark en shift werken direct en blijven opgeslagen.

**Afstemkruis.** Zoals de XY scope van MMTTY: de mark tekent een horizontale ellips (M), de space een verticale (S). Bij juiste afstemming staan de twee ellipsen recht en vormen ze een kruis; als ze scheef gaan staan en korter worden, is het signaal niet goed afgestemd; als er één verdwijnt, is de shift anders of ontbreekt die toon. Het kruis gebruikt de ingestelde tonen, niet die welke de AFC volgt, zodat je ziet hoeveel je ernaast zit.

**Afstemming van de radio.** Voor wie de radio op afstand gebruikt en de afstemknop niet voor zich heeft: **−** en **+** verschuiven de radio met 1 kHz, 100 Hz of 10 Hz (ingedrukt houden om door te gaan), het muiswiel boven het paneel met 10 Hz (met Shift 100 Hz); de regel RIT verschuift alleen de ontvangst met 10 Hz en een klik op «RIT» zet die op nul. **Centra** (Centreren) verschuift de radio tot het vergrendelde RTTY-signaal op de ingestelde tonen valt. In alle modi werkt het muiswiel ook op de frequentie bovenaan: het cijfer onder de muis verandert. Tijdens het zenden wordt de radio niet verschoven. Als het paneel te klein is, verschijnen de knoppen niet en blijft het muiswiel op de frequentie over.

### De drie decoders

| Decoder | Wat het is |
|---|---|
| A | IonoTTY-decoder met het **raised cosine**-toonfilter (−6 dB = baud), zoals 2Tone |
| B | IonoTTY-decoder met de lopende som, ATC en Bayesiaanse timing; kan beter tegen flutter en fading |
| C | **DeepRTTY**, neuraal netwerk van e04: verreweg de beste op 45,45 Bd en 170 Hz |

Decoder C werkt alleen op 45,45 Bd met 170 Hz shift. Als hij niet draait (andere shift) of als een toon is uitgeschakeld, wordt bij keuze C decoder A getoond. Als er een MASTER.SCP is, gebruikt decoder C die om roepnamen te corrigeren. Op pc's zonder AVX2 en met 1–2 processors werkt decoder C in lichte modus (tekst ongeveer 4 s vertraagd).

Metingen op de testbank (december 2026, tekenfouten): met witte ruis maakt C geen fouten tot −6 dB en 2 % fouten bij −9 dB, terwijl A en B 4–14 % verliezen, zelfs met een sterk signaal. Het enige geval waarin A beter is dan C, is een CW-signaal op 60 Hz naast het signaal. De raised cosine verlaagt de gemiddelde fout van A van 16,1 naar 15,4 %; bij B wordt het slechter, daarom zit het alleen in A.

### De RTTY-waterval

Frequentie horizontaal. Bovenaan het spectrum (10 dB per hokje), daaronder de waterval met de nieuwste regel bovenaan. De oranje lijnen zijn mark (doorgetrokken) en space (gestreept), met een band van ±0,8 baud; de groene driehoekjes tonen waar de AFC het signaal werkelijk volgt (wanneer hij vergrendeld is en de SNR minstens 6 dB is). Onder de muis tonen twee gestreepte lijnen waar mark en space bij een klik terechtkomen, en de frequentie in Hz. Rechtsonder: AFC, SNR, REV als het signaal omgekeerd is, breedte.

**Breedte.** Met geluidskaart of LAN-audio is het venster **600 Hz rond het toonpaar** (scrollwiel: 600, 500, 350 Hz): de radio heeft al gefilterd, de RTTY-filters zijn smal. De SDR dient in RTTY nu alleen voor de skimmer (hoofdstuk 10), niet voor deze waterval.

| Muis | Effect |
|---|---|
| klik halverwege de twee sporen | afstemming: mark en space verschuiven rond het aangeklikte punt |
| klik op een toon (mark of space) | **schakelt hem uit** (mute zoals in 2Tone), handig bij QRM op één toon: er wordt op de andere gedecodeerd |
| nogmaals klikken op de uitgeschakelde toon, of in het midden van het toonpaar | de toon wordt weer gebruikt: opnieuw op beide |
| rechtsklik | HAM-tonen: terug naar de mark en de shift uit de instellingen |
| scrollwiel | breedte (omhoog = smaller) |
| Ctrl + scrollwiel | helderheid |
| Shift + scrollwiel | contrast |

Breedte, helderheid en contrast blijven opgeslagen. De uitgeschakelde toon verschijnt grijs gesluierd met «✕» op het label; de mute geldt voor de decoders A en B.

### Repeat Match

Idee uit 2Tone (G3YYD). In een contest worden roepnamen en uitwisselingen herhaald («IC8TEM IC8TEM», «599 123 123»). Wanneer een woord terugkomt, worden de kopieën gecombineerd: bij A en B **bit voor bit** (LLR van de bits), bij C **teken voor teken** (betrouwbaarheid van het netwerk). Het gecombineerde woord verschijnt **tussen { }**, in lichtblauw, aan het eind van het getoonde woord, als het verschilt van de woorden die net daarvoor zijn ontvangen. Woorden van minstens 3 tekens tellen mee, gezocht onder de laatste 12.

### Klikbare tekst, cijfers en letters

| Muis op de tekst | Effect |
|---|---|
| klik op een woord | naar het roepnaamveld |
| Ctrl + klik op een roepnaam | in de wacht: na het lopende QSO (zie hieronder) |
| Shift + klik | de hele uitwisseling van de regel (zie hieronder); als er in de regel geen uitwisseling staat, het woord naar een uitwisselingsveld |
| klik op een getal, op een locator van 6 tekens, of op een woord dat alleen uit de letters Q…P bestaat; met de roepnaam al ingevuld, ook op een afkorting zonder cijfers (KR, MA) | de hele uitwisseling van de regel, zoals Shift + klik |
| slepen | selecteert; de klik gebruikt de selectie |
| rechtsklik op een woord | letters ↔ cijfers (bv. «TOO» → «599», «QPQ» → «101»); nogmaals: terug zoals ontvangen |

Woorden die met de rechtermuisknop zijn omgezet, verschijnen in oranje.

**Tekst wissen.** In CW opent de **rechtermuisknop** op de ontvangen tekst, en in RTTY de rechtermuisknop naast de woorden, het menu **Tekst wissen**.

**Roepnamen in de wacht.** Terwijl je een station werkt, zet **Ctrl + klik** op de roepnaam van een ander die in de wacht; in RTTY staat de regel boven de vrije tekst. Hoe het werkt, staat in hoofdstuk 5, «Roepnamen in de wacht (Alt+A)».

**Uitwisseling van de hele regel.** Een klik op de uitwisseling vult alle velden in één keer, waarbij herhaalde waarden maar één keer worden genomen: «599 123 123» → 599 en 123; «599 KR KR» → 599 en KR; «599 05 MA 05 MA» → 599, 05 en MA. Roepnamen, TU, DE, BK en de andere dienstwoorden worden overgeslagen. Als de herhalingen niet overeenkomen («599 123 128»), gaat de waarschijnlijkste waarde in het veld (die in de lijst, dan de vaakst herhaalde, dan die het dichtst bij het al van hetzelfde station ontvangen volgnummer) en onder de velden verschijnt **«scambio incerto: Nr 123/128 — controlla»** (onzekere uitwisseling: Nr 123/128 — controleer), tot je de velden wijzigt. Dit geldt in alle RTTY-contests en in de andere digitale modi.

**Verloren cijfers (FIGS verloren).** In RTTY kan een getal als letters binnenkomen: de tien letters van de bovenste rij (Q W E R T Y U I O P) zijn de cijfers 1…0. Een waarde die naar een numeriek veld wordt gestuurd (RST, volgnummer, zone…), wordt automatisch omgezet, maar alleen als het resultaat plausibel is voor dat veld (RST 5x9, CQ-zone 1–40…). In alfabetische velden en in de roepnaam verandert er niets. De waarde gaat naar het eerste lege uitwisselingsveld (of met 599/59), waarbij de RST wordt overgeslagen.

### QTC in de WAE in RTTY

Met een open QTC-sessie (Ctrl+Z) in ontvangst vullen de regels van de ontvangen tekst vanzelf de tabel, met spaties (`0000 IC8TEM 999`), met streepjes (`0000-IC8TEM-999`) of met schuine strepen; de header `QTC 43/8` vult de serie in.

De regels worden gezocht door een klein **neuraal netwerk** dat op de pc draait, zonder internet: het herkent tijd, roepnaam en nummer ook als een teken verminkt is of er andere tekst omheen staat. De regels waar het zeker van is worden groen, de andere **geel**: bekijk de tekst en bevestig dan met **OK** of vraag **AGN**. Als dezelfde regel twee keer verschillend binnenkomt, blijft hij geel tot de twee kopieën overeenstemmen.

> ⚠ Let op: Bij veel ontvangstfouten kan ook een groene regel fout zijn: een teken dat in een ander mogelijk teken is veranderd (DL5JS → DL6JS) zie je niet aan de tekst. Vraag bij twijfel AGN. Het netwerk is getraind op RTTY-tekst die met de computer is gemaakt, niet op opnamen van de band.

## 9. SSB, spraakberichten en QTC

### Spraakberichten zoals WavPTT

In SSB, FM en AM spelen de toetsen F1–F12 elk een WAV-bestand af, met de PTT ingeschakeld. Een toets die tijdens het zenden wordt ingedrukt, gaat **in de wachtrij**: 50 ms pauze en de PTT blijft ingeschakeld. **Esc** onderbreekt en maakt de wachtrij leeg.

In **Impostazioni › Macro e messaggi vocali…** (Instellingen › Macro's en spraakberichten…), sectie Fonia (Telefonie):

| Veld | Wat het doet |
|---|---|
| Volume | logaritmisch: 0 = stilte, 1 ≈ het bestand zoals het is (standaard), 50 ≈ ×32, 100 = ×1000; pieken boven het maximum worden begrensd |
| Filtro (Filter) | geen, 300–2700 Hz (standaard), 500–2400 Hz, 500–2100 Hz: Butterworth-banddoorlaatfilter van de 4e orde, na de compressor |
| Compressore (Compressor) | Spento (Uit), 3 (standaard) … 13 dB: 2:1, de sterkste pieken dalen met zoveel dB, daarna evenveel dB versterkingsherstel |
| Ritardo PTT → voce (ms) (Vertraging PTT → spraak) | wachttijd tussen het inschakelen van de PTT en het begin van het bericht, 0–300 (standaard 100) |

Voor elke toets een regel **SSB F1…F12**:

| Element | Wat het doet |
|---|---|
| Etichetta (Label) | de tekst op de knop |
| Testo (Tekst) | geheugensteun voor wat het bericht zegt |
| File WAV (WAV-bestand) | het bestand; met **…** kies je het en het wordt gekopieerd naar de map `WAV` van het profiel |
| ▶ | proefbeluistering op de standaardgeluidskaart, zonder PTT, met het gekozen volume, filter en compressor |
| ■ | stopt de beluistering |
| composta (samengesteld) | na het bestand de roepnaam letter voor letter uitgesproken |
| loggen | de toets logt ook de QSO, net als `{LOG}`; werkt ook zonder WAV-bestand, als je de groet zelf inspreekt |

**Samengestelde spraak.** Zet in de map `voce` van het profiel (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**, Instellingen › Macro's en spraakberichten… › Samengestelde spraak › De map openen) een opname per letter en cijfer: `a.wav` … `z.wav`, `0.wav` … `9.wav`, en `stroke.wav` voor de schuine streep «/». Een bericht dat als «composta» is gemarkeerd, zegt de roepnaam in het veld met deze opnames.

> ℹ Opmerking: Op Linux en macOS maken bestandsnamen onderscheid tussen hoofd- en kleine letters: gebruik kleine letters (`a.wav`).

**TCI.** Met **Audio e PTT via TCI** (Audio en PTT via TCI, hoofdstuk 10) gaan de berichten via TCI naar de SunSDR/ExpertSDR-radio, PTT inbegrepen, in plaats van via de geluidskaart.

De F-knop toont rechtsonder `▶ Fn label` tijdens het zenden. Als het bestand ontbreekt, meldt het programma dat.

### QSO-recorder

In **Instellingen › Radio, keyer en audio… › Audio** slaat de **QSO-recorder** voor elke QSO een stukje audio op: standaard van 10 seconden vóór tot 15 seconden na het loggen. Hij staat uit tot je hem aanzet. Hij neemt de audio van de in dezelfde sectie gekozen ingang, of uit het netwerk bij netwerkradio's.

De WAV-bestanden staan in een map naast het log, ongeveer 0,4 MB per QSO. Boven de maximale ruimte (standaard 2 GB per log) worden de oudste gewist. Terugluisteren: Ctrl+rechtsklik op de QSO in het log, **▶ Deze QSO terugluisteren**. Het geluid gaat naar de hoofdtelefoon van de pc, nooit naar de radio, en stopt als je zendt; start het niet, kies dan de **Uscita per l'ascolto** (Uitgang om te luisteren, hieronder).

### De laatste 30 seconden terugluisteren

Heb je de roepnaam of het nummer niet verstaan? Met **Riascolto degli ultimi 30 secondi** (Laatste 30 seconden terugluisteren) aan, in **Impostazioni › Radio, keyer e audio… › Audio** (Instellingen › Radio, keyer en audio… › Audio; standaard uit), laat **Alt+Y** je opnieuw horen wat je net hebt ontvangen; nog een keer drukken stopt het. **Alt+Shift+Y** slaat het op in een bestand. Hetzelfde kan met het teken **↺ 30 s** in de balk onderaan: klik om terug te luisteren, rechtsklik om op te slaan.

- De audio blijft alleen in het geheugen tot je haar opslaat. De bestanden, `ascolto_…wav` met datum, tijd, roepnaam, band en mode, gaan naar de audiomap naast het log en worden niet vanzelf gewist.
- Je eigen uitzendingen zitten er niet in. Als je zendt, stopt het terugluisteren.
- Je hoort het via de **Uscita per l'ascolto** (Uitgang om te luisteren), dus via de hoofdtelefoon van de pc: kies die in dezelfde sectie **Audio**. Het terugluisteren start niet als deze uitgang en de **Uscita (verso la radio)** (Uitgang (naar de radio)) allebei op «standaard» staan, als ze dezelfde geluidskaart zijn of dezelfde naam hebben, of als de gekozen geluidskaart er niet meer is. Het bericht «Terugluisteren gestopt: …» noemt de reden. Dit geldt ook voor opgenomen QSO's.
- Met de 12 kHz-IF komt er van de geluidskaart geen audio om terug te luisteren.

### Ruisonderdrukking bij ontvangst (RNNoise)

> **BELANGRIJK — je luistert via de pc, niet via de radio.** De opgeschoonde audio komt **alleen uit de koptelefoon of de luidsprekers die op de pc zijn aangesloten** (de uitgang gekozen in **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Instellingen › Radio, keyer en audio › Audio › Uitgang om te luisteren)). De luidspreker en de koptelefoonaansluiting **van de radio** blijven de originele audio geven, met alle ruis: het programma kan dat niet veranderen. Zet het volume van de radio lager (of zet de koptelefoon op de pc), anders hoor je beide audio's tegelijk, enkele tientallen milliseconden verschoven. Bij de eerste keer aanzetten herinnert het programma je eraan met een melding.

In SSB, AM en FM kan het programma de ontvangstaudio opschonen met **RNNoise**, een klein neuraal netwerk om ruis uit spraak te halen (Xiph.Org, BSD-licentie). Het is een testfunctie, **standaard uit**.

Het pad is: audio van de radio (dezelfde **Ingresso (dalla radio)** (Ingang (van de radio)) als de decoders, of de netwerkaudio van de radio met **Audio dalla rete** (Audio uit het netwerk)) → 48 kHz → RNNoise in stukken van 10 ms → menging met het origineel → **Uscita per l'ascolto** (Uitgang om te luisteren) van de pc.

| Vak (Impostazioni › Radio, keyer e audio › Audio) | Standaard | Wat het doet |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Ruisonderdrukking in SSB (neuraal netwerk RNNoise)) | uit | zet het opgeschoonde luisteren op de koptelefoon van de pc aan |
| Uscita per l'ascolto (cuffie del PC) (Uitgang om te luisteren (koptelefoon van de pc)) | standaard | de geluidskaart of koptelefoon van de pc; **niet** de geluidskaart die op de radio is aangesloten (die dient om te zenden). Voor het terugluisteren moet je hem kiezen, niet op standaard laten staan |
| Miscela (% di audio ripulito) (Menging (% opgeschoonde audio)) | 70 | 100 = alleen opgeschoonde audio; 70 = 70 % opgeschoond en 30 % origineel; 0 = alleen origineel |
| Riserva audio (ms) (Audiobuffer (ms)) | 30 | marge tussen ingang en uitgang: hoger = minder gaten maar meer vertraging (met de netwerkaudio van de radio minstens 60) |

**Ctrl+Shift+N** (of een klik op `NR` in de balk onderaan, of **Visualizza › Riduzione del rumore in SSB** (Beeld › Ruisonderdrukking in SSB)) zet het aan en uit.

**Alleen in telefonie.** In CW, RTTY en de digitale modi gaat de audio **ongewijzigd** door: het netwerk ziet vaste tonen voor ruis aan en haalt ze weg (in de tests van 0 tot −50 dB afhankelijk van het niveau, dus onvoorspelbaar). De koptelefoon van de pc blijft hoe dan ook geluid geven.

> ℹ Opmerking: De ingangskaart blijft ook open voor de CW- en RTTY-decoders: Windows en macOS staan dat altijd toe; op Linux is PulseAudio of PipeWire nodig (of het ALSA-apparaat «default» met dsnoop), anders kan een van de twee hem niet openen en meldt het programma dat.

**Wat je kunt verwachten** (metingen met synthetische spraak gefilterd op 300–2700 Hz en ruis van dezelfde band):

| Signaal/ruis | Menging 70 % | Menging 100 % |
|---|---|---|
| 20 dB | ruis tussen de woorden −9 dB, spraak ongewijzigd | ruis −16 dB, spraak ongewijzigd, enkele artefacten |
| 10 dB | ruis −10 dB, spraak −2 dB, verstaanbaarheid ongewijzigd | ruis −26 dB, spraak −2 dB, verstaanbaarheid iets lager |
| 5 dB | ruis −10 dB, spraak −4 dB | spraak −6 dB: stukken van woorden gaan verloren |
| 0 dB | geen voordeel | haalt ook de spraak weg (−14 dB) |

In de praktijk: met **sterke en middelmatige** signalen is het luisteren veel rustiger (de ruis tussen de woorden verdwijnt); met signalen **op de grens** verlaag je de menging of zet je het uit, want het netwerk kan ook zwakke spraak weghalen. Daarom is de standaardmenging 70 %.

**Vertraging en CPU.** Ongeveer 60–70 ms van ingang tot koptelefoon (10 ms geluidskaart, 20 ms netwerk, de buffer, 10 ms uitgang). RNNoise gebruikt ongeveer 1–2 % van een core (0,12 ms per 10 ms audio op een Xeon van 2,3 GHz) en minder dan 1 MB geheugen. In de balk onderaan toont `NR 1,2 %` de gebruikte CPU; met de muis erover zie je vertraging, piek, spraakwaarschijnlijkheid en audiogaten (ook in het diagnosebestand bij een fout).

**Waarom het model van 2018.** Het nieuwste model van RNNoise (2025) haalt SSB-spraak weg wanneer de lage tonen onder 250–300 Hz zijn afgesneden, zoals elk SSB-filter doet (−20 dB ook bij schone spraak); dat van 2018 (RNNoise 0.1.1) laat haar intact. Details in `native/rnnoise/README.md`.

### QTC (WAE)

In WAE-contests open je de **QTC-sessie** met **Ctrl+Z**; zolang ze gesloten is, is het paneel niet te zien. Elke Ctrl+Z gaat naar de volgende toestand: **ontvangen**, **zenden**, gesloten. Richtingen die het reglement niet toestaat, worden overgeslagen: in CW en SSB heeft een Europeaan alleen ontvangen, wie buiten Europa zit alleen zenden. Met de muis zijn er de twee knoppen **Ricevi QTC** (QTC ontvangen) en **Trasmetti QTC** (QTC zenden) naast de velden, alleen in WAE-contests; de actieve is groen, nog een klik sluit de sessie.

Het station waarvan je ontvangt, of waaraan je zendt, is dat in het veld **Nominativo** (Roepnaam) linksonder.

**De serie.** `QTC 43/8` betekent: serie nummer 43, met 8 QTC's. Het eerste getal telt de series vanaf 1 en wordt gegeven door wie zendt; het heeft niets te maken met de volgnummers van de QSO's. Bij het zenden vult het programma het in, bij ontvangst typ je het zelf (of leest het programma het uit de RTTY-tekst).

**De kleuren.** Elk vakje is rood als er iets ontbreekt, geel als het niet klopt of nagekeken moet worden, **groen als het gegeven plausibel is**: tijd tussen 0000 en 2359, plausibele roepnaam, nummer van 1 tot 4 cijfers. Groen betekent «zo geschreven is het mogelijk», niet «goed opgenomen»: een 5 die voor een 6 is aangezien, blijft groen. Bij ontvangst blijft een roepnaam die niet in MASTER.SCP en niet in het log staat geel; als hij juist is, wordt de regel toch opgeslagen.

**Ontvangen**

| Knop | Wat het doet |
|---|---|
| Pronto (Klaar) | meldt dat je kunt ontvangen (`QRV`) |
| Intest. AGN (Header AGN) | vraagt de header opnieuw, dus serie en aantal QTC's |
| AGN 1 … AGN 10 | vraagt die regel opnieuw; als hij terugkomt, vervangt hij de vorige |
| AGN mancanti (AGN ontbrekende) | vraagt alle ontbrekende of gele regels tegelijk; met de nummers links kies je zelf welke |
| Tutto AGN (Alles AGN) | vraagt de hele serie opnieuw |
| Roger | bevestigt de regel; in CW en SSB gaat het vanzelf met Enter op het nummer |
| OK | in RTTY: de gele regel is goed zo |
| Salva (Opslaan) | zet de QTC's in het log en sluit |

In **CW** en **SSB** typ je de gedicteerde regel en druk je op **Enter** op het nummer: de roger gaat uit (in CW alleen `R`) en de cursor gaat naar de volgende regel. In SSB zeg je de roger zelf, of laat je dat doen door een WAV-bestand dat je kiest met de rechtermuisknop op de knop. In **RTTY** vullen de regels zich vanzelf uit de ontvangen tekst (zie het hoofdstuk RTTY).

**Zenden.** Bij het openen staan de regels al klaar, met de oudste QSO's die nog niet zijn doorgegeven: hoogstens 10 per station, nooit de QSO's met het station zelf. Een QSO die al als QTC is gezonden, wordt niet opnieuw gezonden, ook niet als je later de roepnaam, de tijd of het nummer corrigeert; in logs van oude versies en in geïmporteerde logs kan een correctie hem weer tussen de te zenden QSO's zetten: controleer het daar.

| Knop | Wat het doet |
|---|---|
| Pronto? (Klaar?) | vraagt of het tegenstation klaar is (`QRV QTC?`, in RTTY `R U QRV BK`) |
| Manda intest. (Header zenden) | zendt of herhaalt de header |
| Manda 1 … Manda 10 (Zend 1 … Zend 10) | zendt of herhaalt die regel; ✓ = al gezonden |
| Manda tutto (Alles zenden) | alleen RTTY: header, alle regels en het verzoek om bevestiging |
| Manda scelte (Gekozen zenden) | herhaalt de regels die met de nummers links zijn gekozen |
| Prepara dal log (Voorbereiden uit log) | stelt de serie opnieuw samen |
| Salva (Opslaan) | zet de QTC's in het log |

In CW en SSB gaat het regel voor regel: Enter zendt de regel en gaat naar de volgende, jij wacht op de roger. In SSB lees je zelf voor; als je de WAV-bestanden van de letters en cijfers hebt, doet het programma het.

In RTTY gaat elke QTC **op een eigen regel** uit:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Ontvangen QTC's opslaan.** Als je op «Salva» (Opslaan) klikt, het paneel sluit of naar een ander station gaat, bekijkt het programma de serie:

- is ze **volledig en leesbaar** (evenveel regels als de header aangeeft, niets in het geel), dan wordt ze vanzelf gelogd;
- **ontbreekt er iets**, dan vraagt het bijvoorbeeld «5 regels van de 10 ontvangen van W1AW: opslaan of wissen?», met de redenen: **Salva** (Opslaan) houdt de volledige regels, **Cancella** (Wissen) gooit ze weg, **Continua a copiare** (Verder ontvangen; ook Enter en Esc) keert terug naar de serie.

De regels horen altijd bij het station dat ze zendt: als je zijn roepnaam corrigeert, gaan ze mee; als je een ander station invoert, worden eerst deze regels afgehandeld. Als het programma sluit terwijl er een serie open staat, gaan de regels niet verloren: bij het opnieuw openen lees je «… QTC-regels van … nog niet opgeslagen: Ctrl+Z om ermee verder te gaan».

De QTC's komen pas in het log, en de score stijgt pas, als ze zijn opgeslagen: 1 punt per QTC, voor allebei. Bij het zenden controleert «Salva» (Opslaan) roepnaam, serie, tijden, nummers en de limiet van 10 per station. Een richting die het reglement niet toestaat, wordt gemeld maar niet verboden. In de Cabrillo verschijnen ze als `QTC:`-regels.

De teksten voor roger, AGN, klaar en afsluiting wijzig je met de rechtermuisknop op de bijbehorende knop.

**QTC's in het log.** Elke QTC heeft een eigen regel in het log, op volgorde van tijd en in een andere kleur: in de kolom Modo (Modus) staat «RQTC» (ontvangen) of «SQTC» (gezonden), zoals in N1MM, in Nominativo (Roepnaam) het station waarmee je hem hebt uitgewisseld, in de kolommen van de uitwisseling de serie, de tijd, de roepnaam en het nummer, en achteraan «QTC ricevuto» (QTC ontvangen) of «QTC mandato» (QTC gezonden). Dubbelklik of klik met de rechtermuisknop om hem te corrigeren, Del om hem te verwijderen (vraagt om bevestiging); Ctrl+Shift+Z maakt dit ongedaan, en haalt een serie die samen is opgeslagen in één keer weg.

**QTC-venster (Alt+Q).** Opent een apart venster voor de roepnaam in het veld of, als dat leeg is, voor de laatste QSO. Als Europeaan opent het in **Ricezione** (Ontvangen): de serie heeft al het aantal mogelijke regels (bv. «/10», of «/3» als je er al 7 hebt ontvangen) en de cursor staat op het nummer van de serie, dat de verzender geeft; regels boven de limiet van 10 QTC's per station zijn uitgeschakeld. In CW en SSB typ je de gedicteerde regels (Enter op het nummer = volgende regel); in RTTY klik je op de regels van de ontvangen tekst of plak je ze in het veld «Riga» (Regel). **Ctrl+Enter** logt de serie; bij het sluiten van het venster gelden dezelfde regels als bij het paneel. Van buiten Europa (of als je «Invio» (Verzenden) kiest) bereidt het venster de volgende serie voor uit de **wachtrij** van nog niet doorgegeven QSO's: hoogstens 10, nooit de QSO's van het station zelf, binnen de QTC's die met hem nog over zijn, met het serienummer dat volgt op het laatst verzonden; **Trasmetti serie** (Serie zenden) zendt hem (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Als doorgegeven markeren) logt hem en bereidt de volgende voor.

**Herinnering.** Na een QSO met een station dat je nog QTC's kan geven verschijnt «QTC? 3 ancora possibili con W1AW» (QTC? nog 3 mogelijk met W1AW); **Shift+Alt+Q** zendt «QTC?» in CW of RTTY (in telefonie vraag je het met de stem). Bij het typen van een roepnaam zegt de regel onder de velden «QTC: 7 ricevuti, 3 ancora possibili» (QTC: 7 ontvangen, nog 3 mogelijk).

**Richting van de QTC's.** CW en SSB: alleen van niet-Europeanen naar Europeanen. RTTY: het DARC-reglement (§12) zegt «Only QTC traffic must be performed between different continents», dus tussen stations van verschillende continenten; voor een Europeaan is dat hetzelfde als «alleen met de rest van de wereld». Een Europeaan kan ze in RTTY dus uitwisselen met de hele wereld buiten Europa, maar het reglement staat bijvoorbeeld ook Japan–Verenigde Staten toe: het programma volgt het reglement.

**Gewicht van de multipliers.** In de WAE is een nieuw land ×4 waard op 80 m, ×3 op 40 m en ×2 op 20, 15 en 10 m: de regel onder de velden en de band map tonen het («+4 molt.»). Voor Europeanen tellen W, VE, VK, ZL, ZS, JA, BY, PY en Aziatisch Rusland per call-gebied: een portable K1ABC/6 telt voor het gebied na de schuine streep (W6).

## 10. Radio, PTT, TUNE, netwerkradio's, eindtrappen, rotors

Alles wordt ingesteld in **Impostazioni › Radio, keyer e audio…** (Instellingen › Radio, keyer en audio…); met OK start de verbinding direct opnieuw. Elk veld wordt beschreven in hoofdstuk 15.

### Aansluiting van de radio

| Aansluiting | Gebruik |
|---|---|
| nessuna radio (geen radio) | frequentie en modus worden met de hand gewijzigd |
| porta COM / USB (Hamlib) (COM/USB-poort) | Hamlib binnen YA-CONTEST. Met **Porta condivisa** (Gedeelde poort) opent YA-CONTEST de poort en loopt Hamlib via een interne brug: CAT, PTT, CW en FSK kunnen op dezelfde poort zitten (bv. IC-7300) |
| Icom in rete LAN (Icom via LAN-netwerk) | protocol van RS-BA1, zoals wfview: YA-CONTEST doet de UDP-login en Hamlib spreekt CI-V via de lokale brug |
| Kenwood TS-890 / TS-990 in rete LAN (via LAN-netwerk) | KNS: YA-CONTEST doet de login en Hamlib spreekt CAT via de lokale brug |
| rigctld esterno (externe rigctld) | de daemon van Hamlib, op het opgegeven adres (standaard 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (externe server) | de radio van het station via een IP-TRX-CTRL-server naast de radio: CAT, PTT, CW en audio versleuteld over het netwerk (zie «Remote station met IP-TRX-CTRL») |

De lijst met radio's komt uit de geladen Hamlib-bibliotheek (anders uit `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache bovenaan, dan de andere merken. Typ de eerste letters om te zoeken. Het getal tussen haakjes is het Hamlib-model.

Als de radio niet antwoordt, of de USB-kabel losraakt, probeert het programma het automatisch opnieuw: als hij terugkomt, hoef je de instellingen niet opnieuw te openen. De uitgelezen frequentie gaat naar de strook; de modus van de radio verandert de modus van het programma (in een contest met alleen FT8/FT4, of met WSJT-X actief, geldt DATA/USB als FT8/FT4). Het programma onthoudt de laatste frequentie op elke band en modus. Als de radio een frequentie weigert (een band die hij niet heeft, limiet overschreden), keren scherm en log terug naar de echte frequentie.

**DATA betekent.** Veel radio's gebruiken de mode DATA (USB-D, LSB-D) zowel voor RTTY als voor spraakberichten vanaf de pc. In **Impostazioni › Radio, keyer e audio…** (Instellingen › Radio, keyer en audio…) kies je wat het voor het log betekent: **secondo il contest** (volgens de contest; standaard), **RTTY** of **SSB**. «Volgens de contest» betekent SSB in contests met telefonie en zonder RTTY of digitale modes, RTTY in de andere. Met SSB blijft de radio in DATA.

**CAT weggevallen.** Als de radio niet meer antwoordt, wordt de frequentie rood met de tekst «CAT weggevallen» en gaat het log verder met de laatst uitgelezen frequentie. Bij de eerste QSO vraagt een venster «Op welke band was de QSO met …?»: ← → wijzigt de band, ↑ ↓ de mode, Enter bevestigt, Esc laat het zoals het is; daarna vraagt het niets meer tot de CAT terug is. Zo gemaakte QSO's hebben «⚠» in de kolom Banda (Band) en komen bij de te controleren QSO's (hoofdstuk 5). Als de CAT terugkomt, volgt het scherm weer de radio. Uitzetten doe je met **Se il CAT cade** (Als de CAT wegvalt, hoofdstuk 15).

**IC-9700: MAIN en SUB.** Het programma werkt met de MAIN, waarop wordt gezonden. Als je op het paneel van de radio van band wisselt, en bij het verbinden, kan **luistert op 432,200 ?** verschijnen: het is nog niet bekend of je de SUB hebt gekozen of dat de MAIN van band is veranderd.

- **Het controleert dat zelf** voordat het zendt, een nummer geeft of logt: het gaat even naar de MAIN en weer terug naar de SUB.
- Als de MAIN op een andere band staat, gaat het bericht niet uit en wordt de QSO niet gelogd. Log, nummer en rotor gaan naar die band: kijk naar het nummer en doe het opnieuw.
- Als de radio al zendt, of niet antwoordt, wordt er niet gezonden en niet gelogd: laat de PTT los en doe het opnieuw.
- **Een klik op «luistert op»** beslist het meteen: vanaf dat moment staat de MAIN op de frequentie waarop je luistert.

> ⚠ Let op: Bij een met de hand bediende PTT kan het programma niet vooraf controleren. Klik na een bandwissel op het paneel op **luistert op** en zend daarna pas: tot dan blijven versterker en rotor op de vorige band staan.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (tot ±9900 Hz), getoond in de status van de radio.

**Eigen filter voor elke modus.** Als de modus verandert, vanuit het programma of op de radio, stuurt YA-CONTEST de filterbreedte van die modus naar de radio: standaard 600 Hz in CW, 250 Hz in RTTY, 2400 Hz in SSB. **Ctrl+Shift+F** (of een klik op «Filtro … Hz» (Filter … Hz) in de balk onderaan) schakelt van smal naar breed en omgekeerd; als je het filter op de radio verandert, blijft jouw keuze staan tot de volgende moduswissel. Elke radio heeft zijn eigen breedtes: kiest hij een smallere dan gevraagd, dan probeert het programma de eerstvolgende grotere. Tijdens het zenden blijft het filter ongemoeid; in AM en FM blijft dat van de radio staan. Het werkt met Hamlib (kabel en netwerk), rigctld en IP-TRX-CTRL, als de radio het toelaat.

**RTTY-filter en tonen.** Bij FSK (radio in de modus RTTY) centreert de radio het filter zelf op zijn eigen mark. Bij AFSK staat de radio in LSB-data en ligt het midden van zijn filter op 1500 Hz: met mark 2125 zou een filter van 250 Hz de tonen afsnijden, daarom vraagt het programma de breedte waar ze binnen vallen (1700 Hz). Wil je bij AFSK echt 250 Hz hebben, gebruik dan mark **1415** met shift 170: de tonen vallen dan in het midden van het filter.

### Netwerkradio's met LAN-audio

Voor Icom en Kenwood via het netwerk vul je IP-adres, poort (0 = standaard: Icom 50001, Kenwood 60000), gebruiker en wachtwoord van de radio in. Met **Audio dalla rete** (Audio via het netwerk) gaan de ontvangst (CW, RTTY, waterval) en het zenden van AFSK, spraakberichten en TUNE via LAN, zonder geluidskaart. Icom: audiostroom van de radio (poort 50003). Kenwood: VoIP KNS (UDP-poort 60001; in het menu van de radio moet de modulatiebron op LAN staan).

> ⚠ Let op: De netwerkaudio moet nog worden getest: de formaten zijn overgenomen van wfview en open890. Bij de Kenwood weigert de radio de verbinding als een ander programma (ARCP-890) met de radio verbonden is.

**Zoals in IP-TRX-CTRL.** De directe verbinding met netwerkradio's gebruikt enkele oplossingen uit IP-TRX-CTRL (van IC8TEM):
- Icom: in het verzoek om de streams gaat altijd de volledige identificatie van de radio mee (16 bytes), zoals in IP-TRX-CTRL en MSHV-IC8TEM: nodig voor de IC-7300MK2;
- Icom: audio wordt nooit op 24 kHz gevraagd (de radio's accepteren die combinatie, maar sturen daarna geen audio): er wordt 16 of 48 kHz gebruikt;
- Icom: de **scope van de radio** (CI-V-commando 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) komt binnen via de CI-V-netwerkstream en wordt de panadapter: kies in **Impostazioni › Radio › Panadapter › Sorgente** (Instellingen › Radio › Panadapter › Bron) «Spettro della radio» (Spectrum van de radio). De scopegegevens gaan niet naar Hamlib. Als de radio ze niet meer stuurt (wijzigingen in de scope-instellingen), zet het programma ze na 5 seconden weer aan;
- Kenwood TS-890S: de audio naar de radio begint verzwakt (0,09, meting van open890rc overgenomen door IP-TRX-CTRL), omdat de radio al lang voor volle PCM het einde van de schaal bereikt. Controleer de ALC de eerste keer.

### Remote station met IP-TRX-CTRL

Met **IP-TRX-CTRL** (programma van IC8TEM) is een pc naast de radio de **server**: die bestuurt de radio (Hamlib, Icom of Kenwood via het netwerk, TCI) en stuurt de audio door. Met de verbinding **IP-TRX-CTRL (server remoto)** (externe server) neemt YA-CONTEST de plaats in van de grafische client van IP-TRX-CTRL: het spreekt direct het protocol, dus **er zijn geen virtuele seriële poorten nodig** en geen programma's ertussen. De logger staat op de pc van de operator, de radio thuis of op de club.

**Wat er doorgaat.**
- **CAT**: frequentie, mode, split (VFO B). De frequentie van de remote radio is de normale frequentie van het programma: band map, log, cluster en RadioInfo UDP naar de banddecoders volgen de remote radio.
- **PTT**: vanuit het programma (macro's, spraakberichten, TUNE, handmatige PTT); YA-CONTEST vernieuwt hem elke 250 ms en de server laat hem zelf los na 1 seconde zonder vernieuwing (verbinding weggevallen tijdens het zenden). De PTT-methode van de pc (DTR/RTS, VOX) telt hier niet: de PTT gaat altijd via de server.
- **CW**: macro's en getypte tekst gaan als tekst weg, met de snelheid van YA-CONTEST. De server zendt die met de daar gekozen methode (keyer van de radio via CAT of seinen op DTR/RTS): YA-CONTEST hoeft dat niet te weten. In de onderste balk (tooltip van «Remoto…») en in de instellingen staat hoe de server werkt, bijvoorbeeld «PTT CAT · CW via CAT».
- **Audio in de hoofdtelefoon**: de ontvangst komt gecomprimeerd binnen (Opus, 16 kbit/s, 8 kHz) en gaat naar de CW- en RTTY-decoders, de waterval en de **hoofdtelefoon aan de pc** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC (Instellingen › Radio › IP-TRX-CTRL › Hoofdtelefoon van de pc)). Met de ruisonderdrukking aan (Ctrl+Shift+N) gaat ze door RNNoise in SSB, AM en FM.
- **Microfoon en berichten**: in SSB, AM en FM gaat tijdens de PTT de microfoon van de pc naar de radio; spraakberichten (WAV), AFSK en TUNE gaan via de netwerkaudio en hebben voorrang op de microfoon.
- **Panadapter** (breedbandstream, optioneel): het spectrum van de radio, als de server het levert (op de server: Instellingen › Panadapter). Bron van de panadapter: «Spettro della radio» (Spectrum van de radio).

> ℹ Belangrijk: De audio van de remote radio is alleen te horen via de hoofdtelefoon of luidsprekers **aangesloten op de pc**. De radio staat ver weg: zijn hoofdtelefoonaansluiting en luidspreker zijn op het station.

**Bediening van de externe radio.** In het paneel onder de radiostrook staan, zolang de server verbonden is:
- **ATU**: antennetuner van de radio, in- of uitgeschakeld (server 0.6.3 of nieuwer; grijs als de radio er geen meldt);
- **FIL**: de filterbreedte die de radio echt heeft; klik om die te wijzigen;
- **SWR ontgrendelen**: verschijnt als de server het zenden heeft gestopt wegens hoge SWR. Controleer de antenne en ontgrendel daarna.

Als de tuner beschikbaar is, start de knop **TUNE** het afstemmen van de externe radio. Met server **0.6.3** kan het afstemmen het zenden enkele minuten blokkeren: werk de server bij naar 0.6.4. De rotors van het externe station staan in de paragraaf «Rotors» (server 0.6.5 of nieuwer).

**Geen QSY tijdens het zenden.** Tijdens het zenden (PTT van het programma of radio in zenden volgens de server) veranderen frequentie, mode en split niet: het programma meldt dat. Ook de server weigert het (optie «geen frequentiewijzigingen tijdens het zenden» van IP-TRX-CTRL).

**De server voorbereiden (eenmalig).**
1. Installeer op de pc van de radio IP-TRX-CTRL (versie 0.3.6 of later; getest met 0.5.4) en stel het in als **server** met radio en audio.
2. Kies in **Impostazioni › PORTE APERTE SUL ROUTER** (Instellingen › POORTEN OPEN OP DE ROUTER) twee vaste poorten, **Controllo** (Besturing, TCP) en **Audio** (TCP en UDP), en druk op **Usa queste porte** (Deze poorten gebruiken). Zonder vaste poorten kiest de server bij elke start nieuwe en zou YA-CONTEST ze niet kennen.
3. Van buitenshuis: stuur de twee poorten op de router van het station door naar de pc van de server (of gebruik een VPN). In het lokale netwerk is niets nodig.

**YA-CONTEST verbinden.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Instellingen › Radio, keyer en audio › Verbinding): «IP-TRX-CTRL (server remoto)».
2. Tabblad **IP-TRX-CTRL**: adres van de server (IP, naam of VPN-adres), besturingspoort en audiopoort.
3. **Abbinamento** (Koppelen), eenmalig: open op de server «Abbina un nuovo client» (Nieuwe client koppelen) en typ in YA-CONTEST het **getal van 10 cijfers** (10 minuten geldig), dan **Abbina** (Koppelen). Als alternatief de **vaste code van 12 cijfers** van de server, als die aan staat (zo gekoppelde clients starten meestal in **alleen luisteren**: ze worden op de server vrijgegeven). Vergelijk de getoonde vingerafdruk (bv. «BA7E 5C3B AB82 5F24») met die van de server, dan **OK**.
4. Kies de hoofdtelefoon en microfoon van de pc en de **Flusso a banda larga** (Breedbandstream).

Het automatisch vinden van de server via MQTT-brokers, de poortcyclus en UPnP van de grafische client van IP-TRX-CTRL zitten niet in YA-CONTEST: adres en poorten typ je zelf in.

**Breedbandstream: Automatico / Sempre / Mai (Automatisch / Altijd / Nooit).** Commando's en audio in de hoofdtelefoon gaan altijd door; de panadapter (en iets betere audio naar de radio, Opus 24 in plaats van 16 kbit/s) alleen als de lijn het aankan.
- **Automatico** (Automatisch, aanbevolen): elke 2 seconden meet het programma vertraging (ping), jitter en verlies van de audio en welk deel van de verwachte audio aankomt. Als bij twee metingen op rij het verlies boven 3 % ligt, de jitter boven 40 ms, de vertraging boven 400 ms of minder dan 85 % van de audio aankomt, wordt de breedband **gepauzeerd**: alleen commando's en audio in de hoofdtelefoon blijven. Hij komt terug na 10 seconden goede lijn (verlies onder 1 %, jitter onder 20 ms, vertraging onder 250 ms); elke nieuwe pauze verdubbelt de wachttijd (tot 2 minuten), zodat de panadapter niet aan en uit blijft gaan. Het zijn dezelfde drempels als in IP-TRX-CTRL 0.6.0.
- **Sempre** (Altijd): de panadapter gaat ook bij een slechte lijn door (kan bandbreedte van de audio afnemen).
- **Mai** (Nooit): alleen commando's en audio in de hoofdtelefoon (trage mobiele verbindingen, betalen per verbruik).

In de **onderste balk** verschijnt «Remoto: banda larga» (Remote: breedband) of «Remoto: solo comandi e audio» (Remote: alleen commando's en audio, gemarkeerd), met de metingen in de tooltip; in de panadapter, zolang er geen spectrum binnenkomt, de reden («banda larga sospesa, collegamento instabile», breedband gepauzeerd, verbinding instabiel).

**Andere clients.** Een IP-TRX-CTRL-server laat één operator tegelijk zenden. Is er al iemand, dan krijgt YA-CONTEST «server bezet» en probeert het zelf elke 30 seconden opnieuw, of gaat het naar **alleen luisteren** (audio en radio, niet zenden). Als de lokale operator op de radio zendt, blokkeert de server het remote zenden een paar minuten en meldt dat.

**Beveiliging.**
- Al het verkeer (commando's, audio, spectrum) is versleuteld met **AES-256-GCM**; elke sessie heeft nieuwe sleutels (ECDH P-256-uitwisseling, geauthenticeerd met de koppelsleutel: wie de sleutel steelt, kan eerder opgenomen sessies niet ontsleutelen).
- De **koppelsleutel** staat in de instellingen van YA-CONTEST (impostazioni.json en de kopieën `.buona` en `.illeggibile` ervan), net als de wachtwoorden van radio's en diensten: geef die bestanden niet aan anderen. Toegang intrekken: op de server «toegang intrekken» voor die client, in YA-CONTEST «Dimentica» (Vergeten).
- Getallen en sleutels komen nooit in de logbestanden: in `diagnosi/remoto.log` staan alleen toestanden en metingen van de lijn.
- De **vaste code** van de server is handig maar minder veilig dan het tijdelijke getal: geef hem alleen aan vertrouwde personen. De server schort het koppelen op na te veel foute codes.
- De poorten van de server die open staan op internet accepteren alleen gekoppelde clients; met een VPN hoeven ze niet open.
- CW en PTT beslist altijd de server: maximale zendtijd, SWR-beveiliging (zenden geblokkeerd bij hoge SWR, vrijgave op de server), lokale operator met voorrang.

### SDRplay bij CW-ontvangst en diversity

Net als in NBMODES-IC8TEM kan een SDRplay-ontvanger (RSP1A, RSPdx, RSPduo…) de radio bijstaan bij de CW-ontvangst. Daarvoor is de API van SDRplay nodig, die je installeert vanaf de website van SDRplay: hij zit niet in YA-CONTEST. Hij wordt ingeschakeld in **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Instellingen › Radio, keyer en audio… › SDRplay bij CW-ontvangst), met de CW-decoder aan.

- De SDR volgt de frequentie van de radio vanzelf. Zijn midden ligt 25 kHz naast het signaal, zodat de storing in het midden het niet bedekt.
- **LO lock** (standaard aan, zoals de knop LO LOCK van SDRuno): het midden (LO) van de SDR blijft staan en alleen het kanaal verschuift; hij centreert alleen opnieuw als de frequentie buiten de ontvangen band komt. Uit: hij centreert ook opnieuw als het signaal het midden nadert.
- Uit de IQ wordt het CW-kanaal gehaald, met het filter even breed als dat van de radio en op dezelfde toon (pitch).
- **Diversity** aan: radio en SDR werken samen. Het programma meet voortdurend de vertraging tussen beide (geluidskaart tegenover USB) en compenseert die; elke 10 ms luistert de decoder naar de ontvanger met het beste signaal, en wisselt binnen een vijfde seconde als een van beide in fading gaat. In de CW-regel zie je wie er ontvangt, de signaal-ruisverhouding van beide en de vertraging.
- Diversity uit: de decoder luistert alleen naar de SDR.

> ℹ Opmerking: Diversity werkt met de audio van de radio via de geluidskaart. Met radio's in het netwerk (LAN-audio) kun je de SDR alleen gebruiken.

**TCI en ExtIO.** Er zijn vier I/Q-bronnen voor de panadapter en de skimmers: SDRplay, IC-7610 (zie hieronder), TCI en ExtIO. Je kiest ze in **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Instellingen › Radio, keyer en audio… › Panadapter › I/Q-bron).

- **TCI (SunSDR en compatibele)**: de I/Q komt via het netwerk van ExpertSDR, zonder andere programma's. Schakel TCI in ExpertSDR in, controleer **Indirizzo TCI** (TCI-adres) en kies dan **TCI: ricevitore** (TCI: ontvanger; 0 = de eerste) en **TCI: larghezza dell'I/Q** (TCI: I/Q-bandbreedte; 48, 96, 192 of 384 kHz). Het midden van het spectrum is dat van ExpertSDR; YA-CONTEST verschuift het alleen als de frequentie van de radio buiten de ontvangen band komt. Als de verbinding wegvalt, probeert het programma het vanzelf opnieuw.
- **ExtIO (DLL's van Winrad/HDSDR, alleen Windows)**: vul in **ExtIO: DLL del ricevitore** (ExtIO: DLL van de ontvanger) het pad in van de DLL die de fabrikant levert, 32 of 64 bits. De DLL is niet bij YA-CONTEST inbegrepen en draait in een apart programma: als hij vastloopt, gaat het log gewoon door. **ExtIO: finestra della DLL** (ExtIO: venster van de DLL) toont de bediening ervan (versterking, antenne, samplefrequentie); de instellingen worden onthouden voor de volgende keer.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Beeld › Panadapter (SDRplay / IC-7610)…) opent een apart venster (het kan naar een ander scherm worden verplaatst) met het spectrum (boven) en de waterval (onder) van de hele band die de SDR ontvangt (standaard 192 kHz), ook buiten CW: als de SDR nog niet aan staat, gaat hij aan voor de panadapter. Het venster gaat alleen open wanneer je ervoor kiest: ontbreekt de gekozen bron, dan gebruikt het het spectrum van de radio of, als dat er niet is, de audio van de radio.

- de schaal bovenaan staat in de echte frequentie, ook met transverters (van de radio of van de SDR);
- de **oranje lijn** is de frequentie van de radio; onder de muis geeft een gestippelde lijn de frequentie van dat punt;
- **klik** op een signaal: de radio gaat naar die frequentie (met de transverter van de radio, naar de juiste MF);
- **zoom**: het breedtemenu (**alles**, 100, 50, 20, 10, 5 of **3 kHz**) versmalt het spectrum rond de frequentie van de radio; ook met **+ / −** of **Ctrl + muiswiel**. Onder ongeveer 30 kHz wordt het spectrum, met een SDR of met de I/Q van de IC-7610, fijner herberekend en zijn twee CW-stations op 50 Hz afstand apart te zien; bij een spectrum dat de radio al heeft berekend wordt alleen de tekening vergroot. De weergave volgt de radio en de gekozen breedte blijft behouden;
- **muiswiel**: dynamiek van de schaal (van 20 tot 100 dB); **Shift + muiswiel**: basisniveau;
- met **LO lock** aan blijft het venster staan terwijl de radio binnen de ontvangen band beweegt; het verschuift pas als de frequentie buiten de randen komt.

**Split vanuit de panadapter.** **Rechtsklik** op een punt van het spectrum: de radio zendt op die frequentie en blijft ontvangen waar hij is (split met VFO B, via Hamlib of rigctld). De zendfrequentie is de **rode stippellijn** (met «TX» en de frequentie onderaan en in de bovenste balk). Split uitzetten: **rechtsklik op de rode lijn** of de knop **Split off**. Als zenden in de bakensegmenten geblokkeerd is (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Instellingen › Radio, keyer en audio… › Transverter › Bakens)), wordt split in die segmenten met een waarschuwing geweigerd; in split controleert de bakenblokkering de zendfrequentie, niet de ontvangstfrequentie. Geen split tijdens het zenden.

**Spots op het spectrum.** De clusterspots verschijnen boven het spectrum op hun frequentie, zoals in de band map: roepnaam in kleur volgens de status (multiplier, dubbel doorgestreept, nieuw), labels over meerdere regels verdeeld zodat ze niet overlappen (die geen plaats vinden blijven een streepje op de frequentie). **Klik op de roepnaam** = QSY, roepnaam in het veld en S&P, zoals in de band map; de muis boven het label vertelt wie hem gespot heeft en het commentaar. Het vak **Spot** in de balk verbergt ze.

**VHF-contests: ON4KST-chat en cluster.** Met de module **YA-CONTEST-VHF** open en verbonden met de ON4KST-chat komen berichten met een frequentie in de contestband («QRV 144.300», «cq 144,050 cw», «144300», ook de afkorting «.370», die in de huidige band geldt) bij de panadapter: het station verschijnt op het spectrum met een **paars** label en een kader. In VHF-contests (banden vanaf 50 MHz) staat rechts een **kolom** met de ON4KST-berichten met frequentie (gemarkeerd KST) en de clusterspots van de band, de nieuwste bovenaan; een klik op een regel = QSY en roepnaam in het veld. Het vak **Elenco** (Lijst) toont of verbergt hem. Als je niet wilt dat de chattekst stations verplaatst, zet dan in de instellingen van de VHF-module **In berichten genoemde frequenties herkennen** uit.

**Snelheid, middeling en kleuren.** In de balk van de panadapter, en in **Impostazioni › Radio, keyer e audio… › Panadapter** (Instellingen › Radio, keyer en audio… › Panadapter):

- **righe/s** (regels/s): snelheid van de waterval (van 2 tot 40 regels per seconde);
- **media** (middeling): middeling van het spectrum over ongeveer N regels (1 = geen): een rustiger lijn maakt zwakke signalen beter zichtbaar;
- **colori** (kleuren) van de waterval: **blu notte** (nachtblauw) (standaard) en **NBMODES default**, dezelfde als in NBMODES-IC8TEM, daarna klassiek, vuur, grijs, fosfor, regenboog; de spectrumlijn is groen zoals in NBMODES-IC8TEM.
- **scala fissa** (vaste schaal) (past zich niet vanzelf aan): het **basisniveau** (dB) is de donkerste kleur van de waterval en de bodem van het spectrum, de **dynamiek** (dB) loopt van het basisniveau tot de lichtste kleur. **base − / base +** (of **Shift + muiswiel**) verschuiven het basisniveau, het **muiswiel** verandert de dynamiek; **base = rumore** (basis = ruis) zet het basisniveau één keer net onder de huidige ruis, daarna blijft het vast. Het vak **Auto** (standaard uit) laat het basisniveau de ruis volgen. Niveau en dynamiek worden bewaard.

Bij het openen vult de waterval zich van boven: daaronder staat de laagste kleur van het palet tot de geschiedenis onderaan aankomt. Met het vakje **Altijd zichtbaar** gaat de panadapter met het programma vanzelf weer open, op dezelfde plek, en blijft hij boven het hoofdvenster. **Beeld › Log boven en spectrum onder** zet de twee vensters boven elkaar over het hele scherm (hiervoor is een scherm van minstens 1000 punten hoog nodig).

**CW-skimmer.** Op HF en VHF, in contests met CW en met alle vier de I/Q-bronnen, decodeert YA-CONTEST, zolang de SDR ontvangt (panadapter open of CW-ontvangst via de SDR), zelf de CW van de hele ontvangen band: hij vindt de smalle draaggolven boven de ruis (de sterkste eerst, standaard tot 24 tegelijk), decodeert elke draaggolf met de klassieke decoder en haalt er de roepnamen uit. **Op VHF hoeft er geen CQ geroepen te worden:** ook roepnamen die binnen een verbinding zijn gelezen worden gemeld, zelfs als je er met de antenne een andere kant op maar één van de twee hoort. Zo kun je de antenne draaien en proberen er één te werken. Op HF komt wie een ander station antwoordt niet in de band map. De keuze staat in **Filtri › Skimmer: anche chi è in QSO** (Filters › Skimmer: ook wie in QSO is, hoofdstuk 11). Wie roept, heeft een **gevulde** ruit en de tekst «CQ»; wie in verbinding is, heeft een **open** ruit en «in QSO» (het is niet altijd bekend wie van de twee zendt: «IK1ABC 599012» wordt gezegd door het tegenstation van IK1ABC). Elke roepnaam wordt **geverifieerd**: is hij bekend (MASTER.SCP, locatorbestanden, log, band map, ON4KST-chat), dan komt hij er meteen in; is hij onbekend, dan komt hij er alleen in als hij twee keer is gelezen of CQ roept, en hij houdt de «?» tot hij na meer dan een minuut opnieuw wordt gehoord. Foute kopieën van een al geverifieerd station op dezelfde frequentie worden weggegooid. De locator die direct daarna wordt gezonden komt ernaast (SKM JN45). De skimmerspots hebben een **lichtblauwe ruit** (gevuld of open) vóór de roepnaam en «SKM» met de snelheid rechts; in de panadapter heeft het label een gestippeld kader en in de zijkolom de afkorting SKM. De frequentie is de echte van de draaggolf (met transverters). Roepnamen die op **/B** eindigen zijn **bakens**, en dat zijn ook alle decoderingen in de bakensegmenten (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): in **amber**, cursief, met het woord «beacon»; ze zijn nieuw noch multiplier, Ctrl+Omhoog/Omlaag slaat ze over en de klik brengt alleen de radio erheen om te luisteren, zonder roepnaam in het veld. Hetzelfde geldt voor bakens die van het cluster komen: die worden herkend aan /B, aan het segment of aan het woord «beacon» in het commentaar. Staat hij uit, dan **gaat hij vanzelf aan** wanneer op het spectrum CW-signalen te zien zijn (**CW-skimmer vanzelf** in de instellingen); zet u hem met de hand uit, dan blijft hij uit tot de volgende start. Het vak **Skimmer CW** (CW-skimmer) in de balk van de panadapter zet hem aan of uit (ernaast: open kanalen en gevonden roepnamen); in **Impostazioni › Radio, keyer e audio… › Panadapter** (Instellingen › Radio, keyer en audio… › Panadapter) staan ook het aantal **kanalen** en de **minimale SNR** (standaard 10 dB, gemeten in het kanaal van ongeveer 100 Hz). De decodering kan goed overweg met signalen vanaf ongeveer 6 dB boven de ruis in 500 Hz; daaronder, of met sterke QSB en onregelmatig handseinen, kan hij tekens verliezen of verkeerd lezen: een roepnaam met «?» in de band map is misschien fout (hij staat niet in MASTER.SCP, maar een vergelijkbare wel).

**Stemmen in SSB.** Met de panadapter open herkent het programma, in contests met SSB, aan het spectrum waar iemand praat, zonder naar de stem te luisteren, en zet **SSB?** op de band map op die frequentie. Bereikt de bezette breedte 1500 Hz, dan wordt de frequentie aan SSB toegekend: het merkteken wordt **SSB**, met de breedte ernaast, en op het spectrum is het bezette stuk te zien. Een klik (of Ctrl+↑/↓) zet de radio daarheen, zonder iets in het veld te schrijven. Het merkteken zegt niet wie het is. Binnen 500 Hz van een station dat je in S&P al hebt gewerkt en dat minder dan een half uur geleden is gezien, wordt het grijs, «misschien IK2ABC»: Ctrl+↑/↓ slaat het over, een klik gaat er toch heen, omdat het een ander kan zijn. Het grijs zet je uit in het menu **Filters**. Het verdwijnt 20 seconden na de laatste stem en komt terug als iemand weer praat. Uitzetten kan met **Filters › Op de panadapter geziene stemmen markeren (SSB?)**; de seconden wijzig je in **Instellingen › Netwerk… › Band map**. Nodig zijn signalen van ongeveer 6–10 dB boven de ruis en een spectrum van minstens 12 kHz breed; de frequentie klopt tot op ongeveer 100–200 Hz. Werkt ook vanaf de panadapter van de VHF-module.

**RTTY-skimmer.** Met dezelfde vier bronnen vindt hij, in contests met RTTY, de toonparen met 170 Hz shift en decodeert hij tot 8 stations tegelijk op 45,45 Bd. De roepnamen gaan naar de band map volgens dezelfde regels als bij de CW-skimmer, met de opmerking «RTTY». De frequentie van de spot is die van de **mark**: met één klik gaat de radio naar de juiste plek, zowel in FSK als in AFSK op LSB. Je zet hem apart aan en uit met het vak **Skimmer RTTY** (RTTY-skimmer), in de balk van de panadapter of in de instellingen.

**Spectrum van de radio met Kenwood en Yaesu.** Met de bron «Spettro della radio» (Spectrum van de radio) toont de panadapter de scope van de radio ook bij deze modellen. De CAT blijft werken zoals voorheen.

- **Kenwood TS-890S en TS-990S via het netwerk**: de LAN-verbinding is genoeg. Dat is de snelste weg.
- **Kenwood TS-890S en TS-990S via USB**: je hebt de gedeelde poort (interne brug) en 115200 baud nodig, in de radio en in de instellingen. De TS-890S stuurt ongeveer één lijn per seconde: goed om de band te bekijken, niet voor de skimmer. Op de radio moet het spectrum aanstaan; zet op de TS-890S EXPAND uit.
- **Yaesu FT-710**: het spectrum komt uit dezelfde USB-kabel, maar je hebt de bibliotheken **D2XX** en **LibFT4222** van FTDI nodig. Download ze van de FTDI-website (ze zijn niet bij YA-CONTEST inbegrepen) en vul de map in bij **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: FTDI-bibliotheken). Zet in de radio **SCU-LAN10** op ON (OPERATION SETTING › GENERAL), zet de radio uit en weer aan, en haal daarna de USB-kabel los en sluit hem opnieuw aan. Er komen ongeveer 11 lijnen per seconde binnen.
- **Yaesu FTDX10 en FTDX101**: via de USB-kabel komt het spectrum er niet uit. Je hebt een adapter nodig op de ACC-aansluiting aan de achterkant, zoals die van het project Yaesu_ACC_Spectrum van MM5AGM. Kies de poort ervan in **Yaesu: porta dell'adattatore** (Yaesu: poort van de adapter): dat is een andere dan die van de CAT. Er komen 25 lijnen per seconde binnen; bij de FTDX101 zie je de ontvanger Main.
- **Yaesu FTX-1 en FT-991**, **Kenwood TS-590**: die sturen het spectrum niet naar de pc. De netwerkbox SCU-LAN10 wordt niet ondersteund.

> ⚠ Let op: deze bronnen zijn getest met gesimuleerde radio's en, voor Yaesu, met opnamen van echte radio's, nog niet met een aangesloten radio. Controleer of een signaal met bekende frequentie op de juiste plaats valt.

**CW-skimmer via de scope (bèta).** Voor radio's die het spectrum tonen maar je er niet naar laten luisteren, zoals de IC-7300. Zonder SDR leest hij de CW uit de scopelijnen: Icom met de scope via USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom via het netwerk, IP-TRX-CTRL of de hierboven genoemde Kenwood- en Yaesu-radio's. Kies de bron «Spettro della radio» (Spectrum van de radio): de skimmer gaat vanzelf aan als het spectrum breder is dan 3 kHz, en zet je uit met het vak **Skimmer CW dallo scopio (beta)** (CW-skimmer via de scope). Met Icom via USB heb je de «Porta condivisa» (gedeelde poort, interne brug) nodig, 115200 baud en in de radio **CI-V USB Port** op «Unlink from [REMOTE]». Met DeepCW is de hoogste leesbare snelheid ongeveer één woord per minuut voor elke lijn per seconde (met 25 lijnen ongeveer 25 woorden per minuut); met de klassieke decoder, de enige op Windows 7, ongeveer de helft. Naast het vak staan het aantal lijnen per seconde dat binnenkomt en de hoogste snelheid.

**SDR op de IF-uitgang van de radio.** Sommige radio's hebben een IF-uitgang voor een SDR: de Elecraft K3 op 8215 kHz. Kies als bron SDRplay of ExtIO, vink **SDR sulla presa IF della radio** (SDR op de IF-uitgang van de radio) aan en vul de frequentie in bij **IF della radio (kHz)** (IF van de radio). De SDR blijft op de IF staan, ook als je QSY doet: het programma berekent de werkelijke frequenties. Een klik op het spectrum verplaatst de radio met het juiste verschil, en de spots van de skimmers hebben de werkelijke zendfrequentie van de stations.

- **Verso dello spettro sulla IF** (richting van het spectrum op de IF): als een station dat hoger zit dan de radio eronder verschijnt, kies dan de tegenovergestelde richting;
- **Tara qui** (hier kalibreren): de IF van de radio verschuift een beetje met de modus en het filter. Stem precies af op een sterk station (in SSB en RTTY een draaggolf, op zero beat) en druk op **Tara qui** in de balk van de panadapter: het programma meet het verschil en bewaart het voor die modus. De correcties kun je ook met de hand invullen in de instellingen.

**12 kHz-IF van Icom (bèta).** IC-7300, IC-7300MK2, IC-705 en IC-9700 kunnen over de USB-kabel in plaats van audio een IF op 12 kHz sturen. Met de bron «IF 12 kHz di una Icom sul cavo USB» (12 kHz-IF van een Icom over de USB-kabel) zie en decodeer je ongeveer 10 kHz rond de radio. Deze uitgang zit na het filter, dat in CW smal is: daarom ontvangt de radio in **AM** en gaat hij bij elk bericht terug naar **CW**, en daarna weer naar AM. Het bericht begint daardoor met een kleine vertraging. De CW beluister je via de hoofdtelefoon van de pc, niet via de radio. Als je CW verlaat of de panadapter sluit, wordt de radio teruggezet zoals hij was.

**De IF gaat aan en uit met de mode.** Als je naar CW gaat, leest het programma in de radio of de USB-uitgang al op IF staat en wijzigt die alleen als het nodig is. Als je CW verlaat, zet het die terug op audio (AF) en controleert het of de radio dat heeft gedaan. Terug in CW gaat de IF vanzelf weer aan. Was het programma slecht afgesloten en bleef de radio in AM, dan zet het die bij de volgende start terug in CW en meldt het dat. Met **Icom IF 12 kHz: anche in RTTY (beta)** geldt dit alles ook voor RTTY.

**Wie je roept in split.** Op HF, in RUN en met split aan, toont de kolom **Elenco** van de panadapter wie je roept: roepnaam, frequentie en sterkte. Eerst de multipliers en nieuwe stations; al gewerkte staan grijs onderaan. Met een klik luister je daar en komt de roepnaam in het veld; zenden blijft waar het is. De skimmer moet aan staan.

**Audio van de radio.** Toont alleen de ongeveer 3 kHz van het filter. Het is de terugvaloptie als al het andere ontbreekt; daar werkt de audioskimmer (hoofdstuk 7).

**Als de gekozen bron ontbreekt of stopt**, schakelt de panadapter vanzelf over op de terugvaloptie. Als de bron terugkomt, waarschuwt het programma en stopt het de panadapter: druk op **Riapri con…** (Opnieuw openen met…) in de balk wanneer het je uitkomt.

> ⚠ Let op: de IF-uitgang en de 12 kHz-IF zijn alleen getest met gesimuleerde signalen en radio's. Controleer bij de eerste proef of een station met een bekende frequentie op de juiste plaats verschijnt.

Bij het sluiten van het venster gaat de SDR uit, als hij niet nodig is voor CW.

### IC-7610: I/Q via de USB 3-poort voor panadapter en skimmer

De IC-7610 heeft aan de achterkant een **USB 3**-aansluiting die de I/Q van de ontvanger levert: 1,92 miljoen samples per seconde, dat wil zeggen ongeveer **±960 kHz** rond de frequentie van de radio. YA-CONTEST kan die gebruiken in plaats van een SDRplay als bron van de **panadapter** en de **CW- en RTTY-skimmers**: hetzelfde spectrum, dezelfde waterval, spotlabels, klik = QSY, rechtermuisknop = split, zoom. Op HF zie je bijna een hele band; op VHF, met de radio op de MF van een transverter, toont de schaal de echte frequenties (144 MHz, niet 28 MHz) dankzij de transverter van de radio (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Instellingen › Radio, keyer en audio… › Transverter › Tabel per band…)). De skimmers werken met de IC-7610 over ongeveer ±200 kHz rond de frequentie van de radio (hun I/Q wordt teruggebracht tot 480 kS/s om de pc niet te belasten). Het CW-kanaal in diversity blijft alleen voor de SDRplay.

**Wat je nodig hebt.**

- De **D3XX-driver van FTDI** (de USB 3-aansluiting van de IC-7610 is een FTDI FT60x-chip, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). De gebruiker installeert hem zelf vanaf de site van FTDI (pagina «D3XX drivers»): op Windows FTD3XX.dll, op Linux libftd3xx.so, op macOS libftd3xx.dylib. **Hij zit niet in YA-CONTEST** en het programma laadt hem alleen als hij aanwezig is; zonder driver meldt de IC-7610-panadapter dat hij ontbreekt en werkt de rest van het programma zoals altijd. Icom verspreidt de driver ook in zijn I/Q-pakket voor HDSDR (te controleren met de geïnstalleerde versie).
- Een **goede USB 3-kabel**, **rechtstreeks** op de pc aangesloten, zonder hub. Als het apparaat na een tijdje verdwijnt, sluit dan de kabel opnieuw aan of zet de radio uit en weer aan.
- De CAT van de radio zoals altijd aangesloten (USB 2, LAN of COM): het midden van het spectrum is de frequentie die via CAT wordt gelezen.
- Geen ander programma (HDSDR of vergelijkbaar) mag tegelijkertijd de I/Q-poort open houden.

**Instellingen** (**Impostazioni › Radio, keyer e audio… › Panadapter** (Instellingen › Radio, keyer en audio… › Panadapter)):

- **Sorgente I/Q** (I/Q-bron): kies **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: D3XX-bibliotheek): leeg = zoek de bibliotheek in de standaardpaden; anders het bestand (bv. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) of de map waarin hij staat. Ernaast staat of de bibliotheek gevonden is;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: verschuiving van het midden (Hz)) en **IC-7610: spettro invertito** (IC-7610: omgekeerd spectrum): zie hieronder.

Bij het openen van de panadapter opent YA-CONTEST de USB 3-aansluiting, zet de I/Q-uitgang van de radio aan (CI-V-commando 1A 0B 01) en zet hem bij het sluiten altijd uit (1A 0B 00), ook bij het afsluiten van het programma. Als de radio er niet is of de kabel losraakt, meldt de panadapter dat en probeert hij het elke 3 seconden zelf opnieuw. Als de radio van frequentie verandert, volgt het midden van het spectrum mee en schuift de waterval opzij in plaats van opnieuw te beginnen.

**Te controleren bij de eerste test met de radio.** Twee dingen konden niet worden getest zonder een IC-7610:

1. **Waar het midden ligt.** YA-CONTEST neemt als midden van de I/Q de frequentie van de radio die via CAT wordt gelezen (VFO MAIN). Stem af op een bekend signaal (een baken, een draaggolf van de calibrator, een CW-station op zero beat) en kijk of de oranje lijn van de radio op het signaal valt. Als het signaal over een vaste afstand verschoven lijkt, vul het verschil in bij **spostamento del centro (Hz)** (verschuiving van het midden (Hz)) (positief als het midden van de I/Q boven de frequentie van de radio ligt). Controleer ook of de I/Q de MAIN- of de SUB-ontvanger volgt en de frequentie die de radio toont (bijvoorbeeld in CW of met de RIT); als hij de SUB volgt, houd de werkfrequentie dan op de MAIN.
2. **Omgekeerd spectrum.** Verhoog de frequentie van de radio met een paar kHz: de signalen op het spectrum moeten naar links schuiven. Of zet de radio een paar kHz onder een bekend signaal: het moet rechts van de oranje lijn verschijnen. Is het andersom, vink dan **spettro invertito** (omgekeerd spectrum) aan.

**Linux: rechten op het USB-apparaat.** Zonder rechten verschijnt de IC-7610 wel, maar gaat hij niet open (de panadapter meldt het). Maak als beheerder het bestand `/etc/udev/rules.d/60-ic7610.rules` aan met een regel die toegang geeft aan de groep van je gebruiker, niet aan iedereen (geen `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Daarna `sudo udevadm control --reload-rules && sudo udevadm trigger`, controleer of je in de groep zit (`groups`; zo niet: `sudo usermod -aG plugdev $USER` en opnieuw aanmelden) en sluit de kabel opnieuw aan. In plaats van `plugdev` kun je een aparte groep gebruiken waartoe alleen je eigen gebruiker behoort.

> ℹ Opmerking: Het protocol van de USB 3-aansluiting (CI-V-commando's op pipe 0x02, antwoorden op 0x82, 16-bits I/Q op 0x84) is het protocol dat is gedocumenteerd door ic7610ftdi van Christoph Berg DF7CB (MIT-licentie). Met YA_FAKE_IC7610=1 in de omgeving gebruikt de IC-7610-panadapter een gesimuleerde radio, om de interface zonder radio te proberen.

### Transverter

In **Impostazioni › Radio, keyer e audio… › Transverter** (Instellingen › Radio, keyer en audio… › Transverter):

- **Tabella per banda…** (Tabel per band…): zegt op welke banden de radio met de transverter werkt, en met welke oscillator (hieronder). De radio werkt op de middenfrequentie (bv. 28 MHz) en de transverter brengt het naar de band (bv. 144 MHz met oscillator op 116 MHz). Het programma toont, logt en stuurt naar het cluster de echte frequentie; als je van frequentie wisselt (bandmap, roepnaamveld, macro's) krijgt de radio de juiste middenfrequentie.
- **SDR sulla IF della radio** (SDR op de MF van de radio) (standaard aan): de SDR die op de middenfrequentie van de transverter van de radio is aangesloten doet dezelfde aftrekking, RF − oscillator: met 144,350 MHz en oscillator 116 MHz gaat de SDR naar 28,350 MHz, niet naar 144,350.
- **Sull'SDR** (Op de SDR): een SDR die achter een eigen transverter ontvangt (gaat voor op het vakje hierboven).
- **Oscillatore sopra** (Oscillator boven): voor transverters waarbij de echte frequentie oscillator min MF is. In de tabel per band is dat het vak **sopra** (boven).

### Tabel per band: transverter, versterker en PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Instellingen › Radio, keyer en audio… › Transverter › Tabel per band…) heeft een rij voor elke band. Als je van band wisselt, geldt vanzelf de juiste rij. Een band waar je niets invult, werkt zoals altijd: radio direct, algemene versterker en PTT-tijden.

| Kolom | Wat het doet |
|---|---|
| Radio | direct, of met de transverter |
| Oscillatore (MHz) (Oscillator) | de oscillator van de transverter van die band (bv. 116 voor 144 MHz vanaf 28 MHz) |
| sopra (boven) | de oscillator ligt erboven: de echte frequentie is oscillator min MF |
| ampli (versterker) | uitgevinkt = op die band werkt de versterker niet |
| W max | maximaal vermogen uit de radio: een geheugensteun wanneer je op de band komt, vanuit het programma of op het paneel van de radio, en bij het verbinden. Het programma regelt het niet |
| ritardo PTT (ms), coda PTT (ms) (PTT-vertraging, PTT-naloop) | leeg = de algemene |
| preampl. sul palo (mastvoorverst.) | de PTT blijft vóór het signaal minstens zo lang gesloten als de **Ritardo minimo col preamplificatore** (Minimale vertraging met voorversterker) |

De **Ritardo minimo col preamplificatore** (Minimale vertraging met voorversterker) staat bovenaan in hetzelfde venster: standaard 200 ms, van 50 tot 1000. Hij geldt voor CW, spraak, RTTY en digitaal. Als de radio met die oscillator naar een onmogelijke frequentie zou moeten, zegt het programma dat, zendt het niet en verandert het niets: frequentie, mode en roepnaam blijven die van daarvoor. Dit geldt ook voor spots, skeds en QSO's «Da finire» (Af te maken).

**Twee banden met dezelfde middenfrequentie** (bijvoorbeeld 432 met oscillator 404 en 1296 met 1268, allebei vanaf 28 MHz): als je van de ene naar de andere gaat, blijft de radio staan, maar versterker en SO2R-apparaat volgen de echte band. Als de versterker naar STBY moet, wisselen de antennes en transverters die het SO2R-apparaat aanstuurt pas na de bevestiging. Komt de bevestiging niet, dan lees je «De versterker bevestigt STBY niet: antennes en transverter (SO2R) blijven op de vorige band. Niet zenden».

### Bakens

In **Impostazioni › Radio, keyer e audio…** (Instellingen › Radio, keyer en audio…) blokkeert het vakje **Beacon** (Baken) (standaard aan) het zenden in de bakensegmenten: 144,400–144,500, 432,400–432,490 en 1296,800–1296,994 MHz (echte frequentie, ook met de transverter). Je kunt er gaan luisteren om de frequentie te controleren; als je probeert te zenden (macro's, CW, spraak, TUNE) verschijnt er een waarschuwing en gaat de radio niet in zenden.

### PTT en vertragingen

| PTT | Hoe |
|---|---|
| cat | CAT-commando naar de radio |
| dtr / rts | lijn van de **Porta PTT** (PTT-poort); leeg = de CW-poort als de CW op DTR/RTS staat (bv. DTR = CW, RTS = PTT), anders de CAT-poort |
| vox | geen commando van het programma |

| Vertraging | Standaard | Wat het doet |
|---|---|---|
| Ritardo PTT → CW (Vertraging PTT → CW) | 50 ms | wachttijd tussen PTT en eerste CW-teken (radio en relais van de eindtrap) |
| Ritardo PTT → RTTY (Vertraging PTT → RTTY) | 150 ms | mark-toon (AFSK) of PTT ingeschakeld op de mark (FSK) vóór het eerste teken |
| Ritardo PTT → voce (Vertraging PTT → spraak) | 100 ms | in het macrovenster; alleen het deel waarop de PTT nog niet heeft gewacht, telt |
| Coda del PTT (PTT-naloop) | 30 ms | de PTT blijft ingeschakeld na het einde van het bericht |

Vertraging en naloop kun je per band wijzigen in de **Tabella per banda…** (Tabel per band…); waar een mastvoorversterker is, komt de vertraging niet onder het gekozen minimum.

**PTT niet losgelaten.** HF-instraling op de USB-kabel, of een CAT die wegvalt terwijl je zendt, kan de radio op zenden laten staan. Als het programma vraagt om terug te gaan naar ontvangst en geen bevestiging krijgt, verschijnt naast de frequentie in het rood **«PTT niet losgelaten: controleer de radio»** en wordt het commando elke seconde herhaald tot de radio antwoordt; **Esc** probeert het meteen opnieuw. De tekst verdwijnt vanzelf. Gebeurt het vaak, zet dan ferrieten op de kabels.

**Maximale zendtijd** (standaard 120 seconden, hoofdstuk 15): als een bericht of de door het programma bediende PTT langer in de lucht blijft, stopt het zenden, ook de automatische CQ; 10 seconden van tevoren komt er een waarschuwing. De telling begint opnieuw bij elk bericht en bij elk rechtstreeks getypt teken. De microfoon en de seinsleutel van de radio worden niet aangeraakt.

**Bewaker.** Samen met het programma start een tweede YA-CONTEST-proces, zonder venster. Als het programma crasht of geforceerd wordt afgesloten tijdens het zenden, zet de bewaker de radio meteen terug op ontvangst; als het programma blijft hangen, doet hij dat na 5 seconden. Tijdens ontvangst doet hij niets, en hij sluit samen met het programma. Met een seriële poort en een volledig vastgelopen programma kan hij pas ingrijpen nadat je het via Taakbeheer hebt afgesloten. Bij IP-TRX-CTRL zorgt de server daarvoor.

> ⚠ Let op: Deze beveiligingen zijn niet met echte radio's getest, en ze kunnen niets doen als de radio niet meer naar de pc luistert: houd de schakelaar van de radio of de versterker binnen handbereik.

### TUNE

De knop **TUNE** zendt een draaggolf gedurende het aantal seconden van **TUNE (secondi)** (TUNE (seconden), standaard 5, van 1 tot 60). Druk nogmaals op TUNE, of op Esc, om te stoppen. Tijdens een bericht start TUNE niet; een CW-macro via DTR/RTS die je tijdens TUNE indrukt, gaat uit zodra TUNE klaar is.

| Modus | Wat er wordt gezonden |
|---|---|
| CW, SSB | de radio gaat naar CW met de seinsleutel ingedrukt; met de audiokeyer een continue toon op de CW-pitch, de radio blijft in SSB |
| alleen CW via CAT | vaste draaggolf in RTTY, op de mark, met de PTT |
| RTTY | in AFSK alleen de mark-toon; in FSK de PTT ingeschakeld met de lijn in rust op de mark |

Na het afstemmen keert de radio terug naar de vorige modus.

### Eindtrappen

Sectie **Amplificatore** (Eindtrap) van het radiovenster:

| Model | Aansluiting |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM serie S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, of netwerk |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, of netwerk |
| FlexRadio PowerGenius XL | netwerk |

De status verschijnt in de balk onderaan: OPER/STBY/TX, band, vermogen, SWR, temperatuur en een eventuele storing (met ⚠, in alarmkleur). **Klik** op de status: OPER/STBY. **Ctrl+klik**: reset van de alarmen. Met **Banda automatica** (Automatische band) volgt de eindtrap de band van de radio, nooit tijdens het zenden. Bij een SPE Expert opent de **rechtermuisknop** zijn paneel.

**Pannello SPE Expert** (SPE Expert-paneel; Impostazioni › Pannello SPE Expert… (Instellingen › SPE Expert-paneel…)): OPER, STBY, TUNE, antenne, ingang, vermogen L/M/H, displayverlichting, uitzetten, en de meters: vermogen, SWR van de antenne en vóór de ATU, spanning, stroom, temperaturen. Tijdens het zenden werken alleen STBY en de verlichting; TUNE alleen in STBY. Als de eindtrap het effect van een toets niet laat zien, zegt het programma dat en herhaalt het de toets niet: kijk op het display. Bij de Taurus 1.0K zijn er alleen OPER/STBY, verlichting en meters. Je haalt het paneel weg met **Pannello SPE Expert** (SPE Expert-paneel) in de sectie Amplificatore (Versterker).

**Accendi…** (Aanzetten…) zet de Expert vanaf de pc aan, alleen met de USB-kabel en na een bevestiging. Niet via het netwerk, niet met RS-232, niet met de Expert 1K-FA en ook niet met de Taurus 1.0K.

> ⚠ Let op: Aanzetten vanaf de pc is nooit op een echte versterker getest.

> ⚠ Let op: De protocollen van de eindtrappen zijn getest met simulators die zijn gebouwd op basis van de officiële documenten, niet met een echte eindtrap. Details in `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Banden van de versterker

De versterker werkt alleen op de **toegestane** banden: die het model dekt, min die je uitsluit in **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Instellingen › Radio, keyer en audio… › Versterker › Uitgesloten banden voor de PA) (bijvoorbeeld 6 m zonder antenne, of 60 m als je de PA daar niet wilt: bij de Italab gaat 60 m via het 40 m-filter en dat is jouw keuze). Ook een band zonder vinkje bij **ampli** (versterker) in de **Tabella per banda…** (Tabel per band…) is uitgesloten.

| Model | Gedekte banden |
|---|---|
| ACOM S-serie, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, inclusief 60 m |
| ACOM 2000A | 160–10 m, zonder 60 en 6 m |
| PowerGenius XL | 160–6 m, zonder 60 m |

Als de radio naar een niet-toegestane band gaat, volgens **Fuori dalle bande ammesse** (Buiten de toegestane banden):

- **STBY automatico** (Automatisch STBY) (standaard): de PA gaat in STBY en je zendt zonder; geen bandcommando naar die band. Vóór elke uitzending van het programma (CW, RTTY, spraak, CW-toetsenbord) wacht het programma tot de PA het STBY bevestigt: bevestigt hij het niet binnen een seconde, dan zendt het niet. Ook op een toegestane band wacht het tot een seconde tot de PA de band bevestigt: bevestigt hij die niet, dan zet het programma hem in STBY en zendt het met alleen de radio.
- **Blocca la trasmissione del programma** (Zenden van het programma blokkeren): geen PTT tot je terug bent op een toegestane band.
- **Solo avviso** (Alleen waarschuwing).

Met **Rimetti OPER** (OPER herstellen) gaat de PA vanzelf terug naar OPER bij terugkeer op een toegestane band, maar alleen als het STBY door het programma was gezet, zonder alarmen en nadat de PA de juiste band heeft bevestigd. Nooit band-, STBY- of OPER-commando's tijdens het zenden. Een bandwissel of een STBY waarom tijdens het zenden wordt gevraagd, gaat uit zodra er weer wordt ontvangen.

De banden van de contest **blokkeren** de versterker **nooit**: buiten de contest werk je ook voor diploma's, inclusief WARC en 60 m. Met **Avvisa quando la banda non è del contest aperto** (Waarschuwen als de band niet bij de geopende contest hoort) verschijnt alleen een waarschuwing.

> ⚠ Let op: Het programma controleert alleen de uitzendingen die via het programma gaan. PTT met voetschakelaar, VOX of een seinsleutel aan de radio, en versterkers die de radio zelf volgen (CAT, BCD, Flex), ontsnappen aan die controle: het programma kan de PA alleen in STBY zetten. Wacht na een bandwissel tot je STBY leest voordat je de PTT indrukt. Voor een veilige blokkering is hardware nodig (bijvoorbeeld de INHIBIT-lijn van de KPA500 en de KPA1500).

#### ACOM 2000A: opwarmen, hoogspanning en «reageert niet»

Bij het aanzetten warmen de buizen van de 2000A **2,5 minuut** op (ACOM-handleiding, par. 4.1; korter als je hem binnen een minuut na het uitzetten weer aanzet). In die tijd blijft de versterker in STBY en wordt alleen met de radio gezonden.

- In de onderste balk verschijnt **RISCALDAMENTO 2:13** (opwarmen) met het aftellen. Het aftellen begint bij het bericht «inschakelen uitgevoerd» van de versterker, of bij de inschakelpuls die het programma stuurt.
- **OPER blijft geblokkeerd** tot de versterker de hoogspanning bevestigt: bericht «HV ON», overgang naar OPERATE, of gemeten hoogspanning boven 1000 V. Als het aftellen op nul komt zonder bevestiging, toont de balk **RISCALDAMENTO: attesa alta tensione** (opwarmen: wacht op hoogspanning) en blijft OPER geblokkeerd. Een klik op OPER toont de reden.
- Als het programma verbindt met een 2000A die al aan staat, komt de hoogspanning binnen een paar seconden uit de metingen (paar «pl» in de seriële metingen). Tot die tijd toont de balk **HV non confermata** (HV niet bevestigd).
- Na het uitzetten (commando of knop van de afstandsbediening) verschijnt **RAFFREDDAMENTO** (afkoelen) met de verstreken minuten: de ventilatoren draaien tot de versterker zichzelf uitzet.

**Amplificatore non risponde: è acceso?** (Versterker reageert niet: staat hij aan?) Als de versterker (ACOM S of 2000A) 5 seconden niets stuurt, verschijnt deze melding. Als het programma hem kan aanzetten (DTR/RTS-lijnen, standaard allebei), heeft de melding de knop **Accendi** (Aanzetten): die stuurt de puls op de DTR/RTS-lijnen van de poort (3 seconden voor de 2000A, 1 voor de S). Het protocol van de 2000A heeft geen inschakelcommando: er is een kabel nodig die DTR/RTS naar de inschakelingang brengt. Zolang de versterker zwijgt, zet ook een **klik op de status** van de versterker hem aan in plaats van OPER/STBY te doen. Na een uitzetten op commando verschijnt de melding niet, maar de klik om aan te zetten blijft.

**Foutmeldingen van de 2000A.** De versterker stuurt fouten als nummer (Exx) en parameter. Noch het protocol noch de officiële handleiding zegt bij welke tekst elk nummer hoort, daarom toont de balk «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Fout Exx (parameter yy): de melding staat op het display van de ACOM-afstandsbediening). De echte tekst staat op het display. Hieronder de meldingen uit tabel 8-1 van de handleiding van de ACOM 2000A (juli 2020), vertaald, met de aanbevolen oplossing. De waarschuwingen V1–V4 (sturing weghalen, sturing te hoog, gebruikersgegevens verloren, batterijwaarschuwing) hebben al hun eigen naam.

| Melding op het display | In het Nederlands | Wat te doen |
|---|---|---|
| ADC - OVERFLOW | A/D-omzetter buiten bereik | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | storing in de antennebesturingseenheid | controleer de kabel tussen de INTERFACE-aansluiting en de antenne-eenheid |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | antennerelais gesloten (of open) terwijl dat niet zou moeten | CTR |
| ARC FAULT | ontlading (vonk) | probeer opnieuw; controleer kabel, schakelaar, antenne en aarde (losse contacten, isolatie) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | automatische beveiliging: sturing weggehaald | de sturing is niet binnen 10 s na «REMOVE AND REDUCE DRIVE POWER» weggehaald |
| BAND SWITCH SYSTEM MALFUNCTION | storing in de bandschakelaar | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | storing of te lage biasspanning | SP5; CTR |
| CAT CONNECTION FAULT | storing in de CAT-verbinding | controleer de CAT-kabel en de CAT-instellingen van versterker en radio |
| COVER INTERLOCK OPEN | veiligheidsschakelaar van de kap open | controleer de kap; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF aanwezig op het verkeerde moment | vermogen ingestraald door een zender in de buurt? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | stuurfrequentie buiten bereik | controleer de frequentie van de radio; SP5 |
| DRIVE POWER TOO HIGH | sturing te hoog | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | schermroosterstroom / anodestroom te hoog | RPA |
| FREQUENCY VIOLATION | frequentie niet toegestaan | vrijgave door de dealer voor die band nodig (licentie) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | uitgaande lucht van de voorste / achterste buis te heet | luchtinlaten (achter) en uitlaat (boven de buizen) vrij; RPA |
| G1: EXCESSIVE GRID CURRENT | stuurroosterstroom te hoog | RPA |
| G2: CURRENT TOO HIGH | schermroosterstroom te hoog | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | storing in het schermroostercircuit | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | schermroosterspanning te hoog / te laag | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | gloeistroom / gloeispanning buiten de grenzen | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | gloeidraden aan voor het begin van de wachttijd | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | hoogspanning te hoog / te laag | RETE |
| HV TOO LOW AT POWER ON | hoogspanning te laag bij inschakelen | controleer de aansluiting van de transformator (ACOM-handleiding, par. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | schermrooster- / stuurrooster- / anodestroom aanwezig terwijl die nul zou moeten zijn | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | ingangsrelais gesloten terwijl het open zou moeten zijn | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | storing in de LOAD- / TUNE-condensator | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | opgeslagen gegevens verloren: controleer de batterij | ACOM-handleiding, par. 8.2 |
| LOW BATTERY DATA IS IN DANGER | batterij bijna leeg, gegevens in gevaar | ACOM-handleiding, par. 8.2 |
| LOW AIRFLOW | onvoldoende luchtstroom | luchtinlaten vrij; RPA |
| LOW GAIN | lage versterking | RPA; controleer de kabel tussen de uitgang van de radio en de ingang van de versterker |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | conflict in de microprocessor / storing in de QSK | SP5 (bij de QSK ook CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | motorspanning te hoog / te laag | RETE (te laag: controleer ook de transformator) |
| REFLECTED POWER TOO HIGH | gereflecteerd vermogen te hoog | controleer kabel, schakelaar, antenne en aarde; stel de antenne af op minimale SWR of gebruik een tuner; probeer een andere antenne; RF ingestraald door een zender in de buurt? |
| REMOVE AND REDUCE DRIVE POWER | sturing weghalen en verlagen | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF op de anode / op het rooster terwijl die nul zou moeten zijn | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | schermspanning aanwezig voor het einde van de wachttijd | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | interne voeding buiten de grenzen | RETE |

Afkortingen: **SP5** = zet de versterker 5 minuten uit en probeer opnieuw; **RPA** = verlaag de sturing van de radio en doe AUTO TUNE; **RETE** = controleer de netspanning en of die overeenkomt met de spanningskiezer; **CTR** = controleer de bedieningskabel van de radio naar de KEY-IN-ingang.


### Rotors

Eén tot vier rotors, in **Instellingen › Antennerotors…**. De rotor die in eerdere versies was ingesteld, wordt vanzelf rotor 1. Zonder rotors blijft het hoofdvenster zoals het was.

| Type | Aansluiting |
|---|---|
| YA-ROT op deze pc | UDP-commando's op poort 12000 en teruggemelde positie op 12001 (in YA-ROT moet het luisteren «PstRotator» aan staan) |
| YA-ROT-server via netwerk | rotctld-protocol: poort 4533 voor de eerste rotor, 4534 voor de tweede… |
| Extern station (IP-TRX-CTRL) | rotor 1–4 van de server, of alle samen, via dezelfde verbinding als de radio (server 0.6.5 of nieuwer) |
| Hamlib | Hamlib-model van de rotor en poort |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | seriële poort |
| PstRotator | UDP-commando's (standaard 127.0.0.1:12000) |
| N1MM-formaat | UDP, poort 12040 |

**Per rotor**: naam, kleur (wijzer en lob op de kaart), **bediende banden** (niets aangevinkt = alle), breedte van de lob, bidirectionele antenne, correctie van de aflezing, **verschuiving** voor als ze samen draaien (180 = achterstevoren gemonteerde antenne), elevatie (als de rotor die heeft). De **aanloop** laat de rotor rustig starten en stoppen: 50% van de snelheid, dan 75%, dan 100%, en het omgekeerde voor aankomst, met de seconden van elk stuk naar keuze. Werkt met de Yaesu GS-232B en met rotctld (YA-ROT server): de andere besturingen hebben geen snelheidscommando. De lob dient voor de kaart, voor de waarschuwing «buiten de bundel» en voor het automatisch draaien; vanaf 50 MHz geldt, met de VHF-module open, de breedte per band die in de module is ingevuld.

**Paneel.** Een regel onder de radiostrook: links de aangestuurde rotor (**Alle** = die van de gebruikte band; bij een bandwissel gaat het terug naar Alle en beweegt er geen antenne), de graden om met de hand in te typen (met elevatie: `120/35`), **±°** (stappen van 1, 2, 5 en 10 graden in beide richtingen: klikken na elkaar tellen op), **→ DX**, **LP** (lange weg), **⟲** en **⟳** (vrij draaien) en **STOP**; daarna per rotor een vak met de windroos, de positie, het doel en, als er meer dan één is, een eigen **→ DX** en **STOP**. Als geen enkele rotor de gebruikte band bedient, zegt het paneel dat. Uit te zetten op het tabblad **Opties**. Bij **vrij draaien** draait de antenne die kant op tot u op STOP drukt, of tot de eindaanslag of de rand van een verboden sector; hiervoor is een rotor nodig die zijn positie meldt. Vanaf 50 MHz verschijnt naast STOP de waarschuwing wanneer het ingevoerde station buiten de bundel ligt, of de door de VHF-module geadviseerde richting: **Draaien** brengt de antenne daarheen. Met **Harde wind** aangezet in de opties (standaard uit) leest het programma elk kwartier de wind van Open-Meteo en stelt het boven de drempel voor de antenne in de windrichting te zetten; het beweegt haar niet zelf. Als de luisterronde van de VHF-module stopt omdat je de antenne op een andere manier hebt gedraaid, verschijnt **Ronde gepauzeerd** met **Hervatten** en **Terug naar …°**: de antenne beweegt alleen na een klik.

| Toets | Wat het doet |
|---|---|
| Alt+L / Alt+Shift+L | draait de rotors van de band naar het station in het roepnaamveld / lange weg |
| Ctrl+Shift+B | **stopt alle rotors** |

Na een **STOP** zegt het programma pas «gestopt» als het ziet dat de antenne stilstaat. Als de STOP niet aankomt, herhaalt het hem twee minuten lang en meldt het je dat; als de antenne na drie keer STOP nog draait, haal dan de spanning van de controller. EasyComm I heeft geen STOP-commando.

**Verboden sectoren.** Je schrijft ze één per regel, in graden en met de klok mee, met een naam als je wilt: `120-150 tetto del vicino`. Een tweede interval op dezelfde regel, of een naam met daarin twee getallen die door een streepje zijn verbonden (`casa 12-14`), wordt geweigerd. De oude manier, zonder namen en met de puntkomma (`300-20; 90-110`), werkt nog steeds. Ze zijn in het rood te zien op de windrozen en op de kaart (te verbergen op het tabblad **Opties**), en de luisterronde slaat de etappes over die erin vallen. De rotor gaat er niet naartoe en kiest, als hij direct wordt aangestuurd, een weg die er niet doorheen loopt; is die er niet, dan beweegt hij niet en zegt het programma welke sector het verhindert. Bij YA-ROT, PstRotator, het N1MM-formaat en de externe server wordt alleen het doel gecontroleerd, omdat die zelf de weg bepalen.

**Veiligheid.** Als de rotor wordt aangestuurd maar de positie 10 seconden niet verandert, of als hij langer dan 120 seconden draait, stopt het programma hem en geeft het een melding (**Rotor geblokkeerd** en **Langste draai**, 0 = controle uit). Hiervoor is een rotor nodig die zijn positie meldt.

Na een veiligheidsstop bewegen automatisch draaien, Maan en luisterronde die rotor niet meer totdat je hem zelf een eerste keer met de hand draait; STOP is niet genoeg. Het programma herinnert je eraan: «Rotor …: voor de zekerheid gestopt. Probeer hem eerst met de hand te draaien».

Als de rotor helemaal niet start, kan het commando verloren zijn gegaan: het programma herhaalt het twee keer, met een melding, voordat het de rotor stopt. De totale tijd tot de stop blijft gelijk.

> ℹ Belangrijk: STOP en de controles van het programma vervangen de eindschakelaars van de rotor niet.

**Automatisch draaien** (tabblad **Opties**): wordt apart gekozen voor HF, voor 50 en 70 MHz en vanaf 144 MHz, uit **nooit**, **alleen als buiten de bundel** en **altijd**. Op HF is het standaard **nooit**, en wie het eerder aan had, vindt het vanaf 50 MHz terug. Als de locator van het station in het roepnaamveld bekend is (getypt, uit de call history of uit de KST-chat), draait de rotor na 1,2 seconde zonder typen naar dat station; bij verschillen onder 3° beweegt hij niet. Terwijl je CQ roept (RUN) draait hij nooit vanzelf, op geen enkele band: dan verschijnt «buiten de bundel» met **Draaien** (op HF alleen als het automatisch draaien voor die band aan staat). Terwijl je zendt, ook met de PTT met de hand ingedrukt, start hij niet. Na een STOP of een commando met de hand (graden, **→ DX**, vrij draaien) gaat de antenne voor dat station niet vanzelf weer draaien, ook niet als je de roepnaam corrigeert: het paneel schrijft «… staat op 45°: buiten de bundel» met **Draaien**, en het automatisch draaien gaat verder bij het volgende station. Het start ook niet voor een station dat je terughaalt uit de QSO's «Af te maken». Vanaf 50 MHz blijft de richting zonder locator onbekend. In contests via de Maan draait hij nooit vanzelf: daar is er **Maan**, in het rotorpaneel. Met één klik volgt de antenne de Maan, in azimut en, als de rotor die heeft, in elevatie, en verplaatst zich om de 2° (de stap en de minimale elevatie staan in de opties); staat de Maan laag, dan wacht ze tot die hoger komt. STOP, of elk ander commando aan de rotor, schakelt het volgen uit. De knop verschijnt in contests met EME of MOON in de naam, zoals de ARRL EME.

**Draaibereik en overlap.** Begin en einde van het draaibereik lopen standaard van 0 tot 360°. Sommige rotors draaien verder dan een volle slag, tot 450° (bv. Yaesu G-450/G-800/G-1000 met de GS-232, veel SPID): met **Einde van het draaibereik** boven 360 neemt het programma de **kortste weg** vanaf de huidige positie. Staat de antenne op 400° (dus 40° in de overlap) en vraag je 30°, dan gaat de rotor naar 390° in plaats van 370° terug te draaien; van 350° naar 10° gaat hij via het noorden en stopt op 370°. Geldt voor GS-232, SPID, EasyComm en Hamlib (controleer of het model meer dan 359° accepteert). **Doorgang via het noorden (eindaanslag in het zuiden)** is voor rotors die door het noorden draaien; hun overlap ligt in het zuiden en vul je in bij **Overlap in het zuiden** (SPID, EasyComm en Hamlib; de GS-232 niet). De begeleide controle vraagt voor elke rotor naar eindaanslag, overlap en sectoren, en heeft **Test: 10° draaien**, dat alleen na een klik start. YA-ROT, PstRotator en de externe server regelen het draaibereik zelf.

### SO2R: OTRSP-apparaat

YA-CONTEST bestuurt SO2R-schakelaars met het protocol **OTRSP** (Open Two Radio Switching Protocol van K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI en dergelijke. In te stellen in **Impostazioni › Radio, keyer e audio › SO2R** (Instellingen › Radio, keyer en audio › SO2R).

| Veld | Standaard | Wat het doet |
|---|---|---|
| Dispositivo (Apparaat) | geen | OTRSP |
| Porta COM del dispositivo (COM-poort van het apparaat) | | seriële poort (ook virtueel) van de schakelaar |
| Velocità (Snelheid) | 9600 | 9600 8N1 volgens het protocol |
| Cuffie (Hoofdtelefoon) | alleen de radio met de focus | mono (RX1/RX2), stereo met radio 1 links (RX1S/RX2S), omgekeerd stereo (RX1R/RX2R) |
| Banda al dispositivo (Band naar het apparaat) | uit | stuurt bij elke bandwissel BAND1 en AUX1 met de Yaesu-BCD-code (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), voor de hulpuitgangen die als banddecoder worden gebruikt |

Wat het programma doet:

- Bij het starten vraagt het naam en firmware (**?NAME**, **?FW**) en toont ze in de balk; sommige apparaten antwoorden niet, en de commando's gaan toch weg. Daarna stuurt het **TX1** en de hoofdtelefoonkeuze voor de radio met de focus.
- **Voor elke uitzending** van het programma (CW, RTTY, spraak, TUNE) zet het de zendfocus op de radio die zendt (TX1/TX2) en wacht 20 ms voor de relais. **Nooit tijdens het zenden**: het commando wordt geweigerd.
- De hoofdtelefoon volgt de radio met de focus, in de gekozen manier. Kan het apparaat geen stereo of omgekeerd stereo, dan gebruikt het wat het wel kan (regel van het protocol).
- Vraagt het apparaat om het zenden te onderbreken (gebeurtenis **$AB**, bijvoorbeeld omdat je op zijn paneel van radio wisselde tijdens de PTT), dan onderbreekt het programma het.
- PTT en CW kunnen via de RTS- (PTT) en DTR-lijn (CW) van dezelfde poort: kies die poort voor de PTT (rts) en voor CW (dtr) op het tabblad **Trasmissione** (Zenden).

**Prova manuale** (Handmatige test): de knop **Prova manuale…** opent een paneel met TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, de uitgang AUX1 en de queries «?» (ping), ?NAME, ?FW, ?TX en ?RX. Daaronder staat het logboek van wat er over de poort gaat. Het gebruikt het al ingeschakelde apparaat, of opent de in het venster gekozen poort.

> ⚠ Let op: Vandaag bestuurt YA-CONTEST **maar één radio**: de focus ligt altijd op radio 1, en radio 2 is alleen vanuit het handmatige paneel te testen. Voor volledig SO2R ontbreken de tweede radio (CAT), de tweede invoerregel, de toetsen om focus en stereo te wisselen (zoals Ctrl+Alt in DXLog) en de afwisselende CQ op de twee radio's. Het protocol is getest met een gesimuleerd apparaat, niet met een echte schakelaar.

## 11. Cluster en spots

Kies in **Impostazioni › Rete…** (Instellingen › Netwerk…), sectie **Cluster / RBN / skimmer**, een node uit de lijst: 58 openbare nodes met CW/RTTY-skimmer (bestand `data/clusters.csv`), eerst de RBN-servers, dan de Italiaanse nodes, de Europese en de rest van de wereld. Naast de naam staat het type skimmer. Of kies een van je twee **indirizzi tuoi** (eigen adressen, host:poort). Met **Connetti all'avvio** (Verbinden bij opstarten) maakt het programma verbinding met je roepnaam; standaard staat dit uit. Als het cluster 15 minuten lang niets meer stuurt, maakt het programma vanzelf opnieuw verbinding en meldt het dat in de balk onderaan.

| Activiteit | Aanbevolen node |
|---|---|
| CW-contest | een nabije node met CW-skimmer |
| RTTY-contest | `telnet.reversebeacon.net:7000`, of een cluster met RTTY ingeschakeld (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

Tijdens een contest is de RBN-stroom honderden spots per minuut: beter een nabije node met filters aan de serverkant. De filtercommando's staan in `docs/CLUSTER.md`.

### De bandmap

Het paneel **Bandmap e cluster** (Bandmap en cluster) toont de spots van de huidige band op hun frequentie, zonder limiet aan het aantal (een spot verdwijnt pas als hij verloopt, standaard na 30 minuten), op een verticale liniaal zoals in QARTest:

- **liniaal links** met de frequenties; **klik op de liniaal**: de radio gaat naar die frequentie (de tooltip onder de muis zegt waarheen);
- **oranje lijn**: de frequentie van de radio; de bandmap volgt haar;
- **teken «CQ»** met een stippellijn (alleen HF): waar je aan het roepen was; een klik brengt je er terug in RUN, zoals Ctrl+Q;
- **zwak teken «niet aangeroepen»**: een station dat je in S&P hebt ingevoerd en verlaten voordat je het aanriep (hoofdstuk 5). Het gaat niet naar het cluster;
- **muiswiel**: scrolt door de band; **Ctrl + muiswiel** of de knoppen **+ / −** in de titel: zoom (de keuze blijft bewaard);
- labels dicht bij elkaar overlappen niet: ze schuiven een regel omlaag, met een streepje dat naar de echte frequentie wijst;
- in alle automatische indelingen is de bandmap de eerste kolom links;
- **Ctrl+A**: toont of verbergt de bandmap (in de grote indeling sluit de kolom en wordt het log breder);
- in **Impostazioni › Rete…** (Instellingen › Netwerk…), sectie **Band map**: de **volgorde** (frequenties van boven naar beneden oplopend of aflopend) en de **vrije ruimtes**: als het vakje aangevinkt is, krijgen de delen van de band die minstens 500 Hz (CW, RTTY, digitaal) of 3,5 kHz (SSB, AM, FM) van elke spot verwijderd zijn de gekozen kleur (standaard transparant groen, #3338B000); beide waarden worden daar gewijzigd. Ze worden alleen berekend uit de ontvangen spots: een ruimte zonder spots is niet per se vrij in de lucht. Op VHF en UHF blijven de bakensegmenten erbuiten, wat voorbij de band ligt (146 MHz op 2 m) en, in telefonie, het lage stuk voor CW en EME (onder 144,150). Vanaf 50 MHz hangt de afstand in telefonie af van de sterkte die op het spectrum te zien is: 3 kHz van zwakke stemmen, tot 10 kHz van zeer sterke. Als de automatische CQ vlak bij de aanroepfrequentie start (bv. 144,300), verschijnt een waarschuwing, maar de CQ gaat toch uit. In dezelfde sectie kies je **hoe lang de spots blijven staan**, van 5 tot 240 minuten: één duur voor spots die door mensen zijn geschreven (cluster en chat) en één voor automatische (RBN en skimmer), standaard 30 en 30. Dezelfde duur geldt voor de panadapter. Als de band map met het RBN te vol is, verlaag dan de tweede;

- kleuren zoals in N1MM: in groen wie minstens twee verschillende multipliers waard is, in rood wie er één waard is, in lichtblauw de nieuwe, in grijs doorgestreept de dubbele; in dof grijs (niet doorgestreept) de stations die je volgens het reglement niet mag werken (ARRL DX vanuit Italië: wie geen W/VE is). Ze blijven zichtbaar, tellen als bezette frequenties in de vrije ruimtes voor de CQ en Ctrl+Omhoog/Omlaag slaat ze over; de status wordt bij elke wijziging opnieuw berekend op basis van het log, per band en per mode; Multipliers vallen op: roepnaam op een effen groene of rode achtergrond.
- **het commentaar van de spot telt**: het programma leest er de waarden van de uitwisseling uit die de geopende contest nodig heeft en gebruikt ze om te bepalen of de spot een multiplier is. Het herkent IOTA-referenties («IOTA EU-123», «EU123», «EU-123 Isle of X»), locators («JN61FW»; met twee locators in de vorm «IO91<ES>JN70» telt de tweede, die van het gespotte station), CQ-zones («Z14», «zone 14», «CQZ 14») en ITU-zones («ITU 28»), de codes uit de lijsten van de contest (provincies, Amerikaanse staten, VE-provincies, secties…) als er maar één in het commentaar staat of als het sleutelwoord erbij staat («PROV NA», «STATE IN», «DOK P03»). Gewone woorden die op codes lijken (IN, OR, ME, NA, TO…) tellen alleen na het sleutelwoord. Wat een spot heeft gemeld, blijft bekend voor het station, ook als er later een spot zonder commentaar binnenkomt (bv. van het RBN); als het commentaar niets zegt, gelden het log, de call history, het land (IOTA) en de bekende locators;
- in IOTA-contests staat naast de roepnaam de gelezen referentie; als de multiplier al gewerkt is in de mode van de spot maar op dezelfde band in de andere mode ontbreekt, verschijnt **→SSB** (of **→CW**), en bij het binnenkomen van de spot een kort bericht onderaan («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Dit geldt voor alle contests waarvan de multipliers per mode tellen;
- spots van banden buiten de contest komen er niet in; spots van modi buiten de contest worden niet getoond (de modus is die welke in de spot is opgegeven, anders wordt hij afgeleid uit de frequentie);
- **één plek**: van een station blijft per band en mode alleen de laatste spot over; als twee spots binnen 1 kHz liggen, geldt de nauwkeurigste frequentie. Onzekere spots («misschien …») hebben niet de gevulde achtergrond van de multipliers;
- **klik** op een spot: QSY, roepnaam in het veld en overschakelen naar S&P, zoals N1MM. De radio neemt ook de **mode van de spot** over, als de spot die noemt, als de contest maar één mode heeft, of als de frequentie in een duidelijk stuk van de band ligt (20 m: CW tot 14070, SSB vanaf 14112; 144, 432 en 1296 MHz: CW onder ,150, SSB daarboven), en alleen als de contest die voorziet; in onzekere stukken verandert de mode niet;
- **split en RIT** gaan uit als je naar een spot gaat, een frequentie typt of van band wisselt; als je aan de VFO draait, blijven ze aan. Als het commentaar zegt waar het station luistert («UP 2», «DN 1», «QSX 14205»), toont de spot dat, en **een tweede klik op dezelfde spot zet de split aan** op die frequentie. «UP» zonder getal betekent 1 kHz in CW en digitaal, 5 kHz in telefonie;
- **Ctrl+↑ / Ctrl+↓**: vorige of volgende spot op de band, waarbij dubbele, spots met «misschien …» en door de filters verborgen spots worden overgeslagen;
- **rechtsklik** op een spot: hem verwijderen, of **… è di…** (… is van…) om het station het juiste land te geven (hoofdstuk 5);
- **tijdens het zenden** (CW-, RTTY- of spraakbericht, CW-toetsenbord, PTT dicht, of de radio die meldt in TX te staan, ook met de PTT van de microfoon of het voetpedaal) geldt: klikken op spots en de liniaal, Ctrl+↑/↓, klikken op de labels en het spectrum van de panadapter en de QSY's gevraagd door de VHF-module **verplaatsen de radio niet**: alleen de melding «In trasmissione: QSY bloccato» (Zenden: QSY geblokkeerd) verschijnt. Zo verandert een verstrooide klik de frequentie (en de band van de versterker of de banddecoder) niet terwijl er RF uitgaat. Ook de luisterronde en het automatisch draaien stoppen dan. Als de radio steeds lijkt te zenden, zet dan **Trasmissione letta dalla radio** (Zenden uitgelezen van de radio, hoofdstuk 15) uit.

**Filters.** De knop **Filtri** (Filters) in de titel van de band map opent een menu; de keuzes blijven bewaard van start tot start en gelden ook voor de labels van de panadapter (en de panadapter van de VHF-module) en voor Ctrl+↑/↓:

- **Gewerkte stations op hun frequentie tonen**: in S&P gewerkte stations blijven op de band map staan waar je ze hebt gewerkt, zolang als gekozen bij **Gewerkte stations bewaren gedurende** (standaard 1 uur). Als een clusterspot ze elders plaatst, verhuizen ze meteen. In Run gemaakte QSO's worden niet gemarkeerd: daar is de frequentie van jou;
- **Op de panadapter geziene stemmen markeren (SSB?)**: zie de panadapter;
- **Voci dove c'è un collegato: in grigio («forse…») e saltate con Ctrl+Su/Giù** (Stemmen waar een gewerkt station zit: in grijs («misschien…») en overgeslagen met Ctrl+Omhoog/Omlaag): standaard aan;
- **FT8- en FT4-spots weggooien**: standaard aan, verwijdert de spots die FT8-skimmers van sommige clusters bij tientallen op dezelfde frequentie sturen. Ze worden herkend aan de mode, het commentaar of de frequentie. Geldt niet als je in FT8 of FT4 werkt of in een uitsluitend digitale contest;
- **Nascondi i doppi** (Dubbele verbergen);
- **Nascondi i già collegati (banda e modo)** (Al gewerkte verbergen (band en mode)): ook stations die het reglement opnieuw zou laten werken;
- **Solo moltiplicatori** (Alleen multipliers);
- **Nascondi oltre 800 km (dai 50 MHz in su)** (Verbergen voorbij 800 km (vanaf 50 MHz)): standaard uit; de km wijzig je in **Impostazioni › Rete…** (Instellingen › Netwerk…). Wie geen bekende locator heeft, blijft staan, net als wie je in de chat heeft geschreven of een sked met je heeft;
- **Un posto solo per stazione, banda e modo; salta gli spot «forse…»** (Eén plek per station, band en mode; slaat de spots «misschien…» over): standaard aan;
- **Andando su uno spot metti la radio nel suo modo (CW, SSB, RTTY)** (Bij het gaan naar een spot de radio in de mode ervan zetten (CW, SSB, RTTY)): standaard aan;
- **Cambiando stazione spegni split e RIT, e proponi lo split degli spot «UP»** (Bij het wisselen van station split en RIT uitzetten, en bij «UP»-spots split voorstellen): standaard aan;
- **Skimmer: anche chi è in QSO** (Skimmer: ook wie in QSO is): of ook de stations worden getoond die de skimmer van deze pc een ander hoort antwoorden, zonder CQ te roepen. Je kiest het apart **op HF** (standaard uit) en **vanaf 50 MHz** (standaard aan);
- **Punti minimi** (Minimale punten): alleen spots die minstens zoveel punten waard zouden zijn (niet-werkbare stations verdwijnen);
- de **bronnen**: clusterspots, RBN en skimmer van de cluster, skimmer van deze pc, ON4KST-chat (alleen panadapter);
- **Mostra tutto** (Alles tonen) haalt de filters weg.
- **Waarschuwen als ik gespot word**: een waarschuwing wanneer je roepnaam in het cluster verschijnt terwijl je CQ roept, vooral als de frequentie of de roepnaam fout is. Standaard aan. Als het reglement van je categorie het cluster verbiedt, gebruik het dan niet.

Met een filter aan staat de knop vet en zegt hoeveel spots hij verbergt, bv. «Filtri (12)». Grijze niet-werkbare stations blijven zichtbaar tot een filter ze weghaalt. Verborgen spots **tellen toch** als bezette frequenties in de vrije plekken voor CQ: een verborgen dubbele laat geen vrije plek verschijnen waar in de lucht iemand zit.

Zonder cluster zegt het paneel «Cluster non collegato: Impostazioni › Rete.» (Cluster niet verbonden: Instellingen › Netwerk.).

**Een spot versturen.** De macro `{SPOT}` (standaard CW F10) stuurt `DX frequenza nominativo` voor de roepnaam in het veld. **Alt+F3** doet hetzelfde; met een leeg veld stuurt het de laatste QSO die hier is gemaakt, met **zijn eigen** frequentie, als die minder dan 10 minuten oud is. **Ctrl+Alt+F3** spot jezelf: in contests waarvan het programma weet dat het verboden is, vraagt het eerst om bevestiging (**Manda lo stesso** (Toch versturen) of **Annulla (Esc)** (Annuleren (Esc))); in de andere controleer je zelf het reglement.

### Bandopeningen (uit de spots)

**Beeld › Bandopeningen (uit de spots)…** toont voor elke HF-band van deze positie en elk continent hoeveel verschillende stations in de laatste 10 minuten vanaf jouw continent zijn gehoord, en het verloop van de laatste 3 uur. Vanaf 5 stations is de band gemarkeerd: hij is open. Een klik op de band zet de radio daarop. Het cluster moet verbonden zijn, liefst met het RBN.

### Waar word ik gehoord (RBN)

**Beeld › Waar word ik gehoord (RBN)…** toont welke skimmers je CQ horen: voor elke band van deze positie en elk continent hoeveel het er de afgelopen 15 minuten waren, de mediane signaalsterkte en het verloop van de laatste 3 uur. Daaronder staat de lijst van skimmers, de sterkste eerst. Handig om band en antenne te kiezen, of om te zien of het loont van frequentie te veranderen. Skimmers horen alleen CW en RTTY, en er is een clusternode nodig die de RBN-spots doorstuurt.

## 12. Multi-operator

Meerdere exemplaren van YA-CONTEST in een netwerk delen het log, met een zend-interlock. Dit stel je in via **Impostazioni › Rete…** (Instellingen › Netwerk…), sectie **Multi-operatore (più PC in rete)** (Multi-operator (meerdere pc's in netwerk)).

1. Alle posities openen dezelfde contest.
2. Op één positie: **Collega più postazioni** (Meerdere posities koppelen) aan, **Questa postazione** (Deze positie) = principale (hoofdpositie).
3. Op de andere: secondaria (secundair), met het **Indirizzo della principale** (Adres van de hoofdpositie, bv. 192.168.1.10).
4. **Nome della postazione** (Naam van de positie) verschillend op elke positie (bv. RUN1, MULT; leeg = naam van de pc). Als twee pc's dezelfde naam hebben, wordt de tweede geweigerd met een bericht dat je de naam moet wijzigen.
5. Dezelfde **Porta TCP** (TCP-poort, standaard 12070). Het **Parola segreta** (Geheim woord) maakt de hoofdpositie zelf aan: op de andere hoef je het niet in te vullen.
6. **Trasmettitore** (Zender): 1 (run) of 2 (mult / TX2).

**Een pc toelaten.** De eerste keer vraagt een nevenpositie om toegang: bovenaan, op beide pc's, verschijnt dezelfde code van 6 cijfers. Als die overeenkomt, klik je op de hoofdpositie op **Accetta** (Accepteren). De pc krijgt het woord en blijft bij de **PC di fiducia** (Vertrouwde pc's; **Impostazioni › Rete…** (Instellingen › Netwerk…)): de volgende keren komt hij er vanzelf in. Na een **Rifiuta** (Weigeren) dringt die pc niet aan: **Chiedi di nuovo** (Opnieuw vragen) probeert het nog eens.

Als een vertrouwde pc zich met een andere sleutel meldt, stopt het netwerk en vraagt het wat te doen: kies **È lo stesso PC** (Het is dezelfde pc) alleen als je hem opnieuw hebt geïnstalleerd of er een oudere versie op hebt gezet. **Togli** (Weghalen), op de hoofdpositie, zet een pc eruit en wijzigt het woord; de andere krijgen het nieuwe vanzelf.

Een pc met een oudere versie kan niet om toegang vragen: werk hem bij, of neem het woord er met de hand op over (**Mostra** (Tonen) of **Copia** (Kopiëren) op de hoofdpositie). Werk alle pc's tegelijk bij, nooit tijdens een lopende contest.

De QSO's en QTC's van elke positie komen in het log van de andere; wijzigingen en verwijderingen ook. Een log dat al gevuld is, begint met de eerste synchronisatie. De status van de verbinding verschijnt in de balk onderaan. Naast het log staat het bestand `.multiop.json` met de status van het delen. In contesten met een volgnummer wordt het nummer **bij het hoofdstation gereserveerd** wanneer je de uitwisseling uitzendt (in fonie wanneer je van de roepnaam naar de uitwisseling gaat): dat nummer komt in het log, en zolang het netwerk werkt, sturen twee operators nooit hetzelfde. Als de QSO niet lukt, blijft het nummer een gat in de reeks. Als het hoofdstation niet antwoordt, meldt een waarschuwing dat de teller van die pc wordt gebruikt.

**Ander log.** Als het log van een nevenpositie een andere roepnaam heeft (ook als het leeg is), of QSO's die meer dan 3 uur van die van het netwerk af liggen, wordt er geen enkele QSO uitgewisseld tot je kiest: **Log nuovo vuoto** (Nieuw leeg log; het vult zich met de QSO's van het netwerk, het huidige blijft in het archief), **Unisci** (Samenvoegen; de twee logs worden er één, voor iedereen) of **Annulla** (Annuleren; de positie blijft losgekoppeld; **Collega** (Verbinden), in de strook bovenaan, probeert het opnieuw). Een testlog dat kort voor de contest is gemaakt, kan hetzelfde lijken: controleer het zelf.

**Tijd van de pc's.** Als de klok van een positie en die van de hoofdpositie meer dan 2 seconden verschillen, verschijnt een waarschuwing. De klokken worden niet gewijzigd: synchroniseer ze in het besturingssysteem.

**CLEARLOG en verwijderingen.** In het netwerk is er maar één log. **CLEARLOG** kun je alleen vanaf de hoofdpositie geven en het maakt het log van alle posities leeg, nadat er een kopie van is gemaakt (hoofdstuk 16). Ook een met Del verwijderde QSO verdwijnt bij iedereen: als een andere positie hem heeft gemaakt, zegt de vraag welke.

### Posities in het netwerk en berichten (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (Beeld › Posities in het netwerk en berichten…; **Alt+J** of **Alt+I**, die het ook sluiten) opent een venster dat laat zien wat elke positie doet: operator, band, frequentie, mode, RUN of S&P, gemaakte QSO's, laatste QSO en de banden die ze kan gebruiken (kolom **Sue bande** (Zijn banden)). Je eigen regel is gemarkeerd; de gele stip hoort bij wie zendt. Als een andere positie banden heeft gekozen die ook van jou zijn, zegt een strook bovenaan dat: **Va bene così** (Zo is het goed) haalt die weg. Er wordt niets geblokkeerd.

- **Berichten.** Typ onderaan en druk op **Enter**: de cursor gaat terug naar de roepnaam. **Alt+G** brengt je meteen naar het schrijven. Bij **A:** (Aan:) kies je **tutti** (alle) of één positie, ook met een klik op haar regel. Het sterretje markeert berichten die alleen aan jou zijn geschreven.
- **Passa nominativo** (Roepnaam doorgeven) stuurt de roepnaam in het veld, de frequentie en de mode naar de gekozen positie. Wie dat ontvangt, vindt de knop **Vai a …** (Ga naar …) en de spot in zijn bandmap.
- Als er een bericht binnenkomt, verschijnt het venster vanzelf en blijft de cursor in de roepnaam. Als je **Compare da sola quando arriva un messaggio** (Verschijnt vanzelf als er een bericht binnenkomt) uitvinkt, lees je het bericht bij gesloten venster in de balk onderaan.

De berichten blijven staan zolang het programma open is.

### Als de hoofdpositie uitvalt

Als de hoofdpositie antwoordt maar de pc niet toelaat, staat in de strook «Niet verbonden» met de reden: geheim woord, klok, naam al in gebruik, andere contest. In dat geval verschijnt **Diventa principale** (Hoofdpositie worden) niet: dan zouden er twee zijn.

Na 5 seconden zonder antwoord verschijnt op de nevenposities bovenaan de strook «Netwerk weggevallen sinds …». Iedereen logt verder op zijn eigen pc.

1. Klik op **één enkele pc** op **Diventa principale** (Hoofdpositie worden) en bevestig: vanaf dat moment geeft die de volgnummers en de toestemming om te zenden.
2. De andere posities in hetzelfde lokale netwerk verbinden daar vanzelf mee en de QSO's worden samengevoegd, zonder dubbele. Met een VPN, of als de firewall de aankondigingen blokkeert (UDP, hetzelfde nummer als de TCP-poort), wijzig je met de hand het **Indirizzo della principale** (Adres van de hoofdpositie) in **Impostazioni › Rete…** (Instellingen › Netwerk…).
3. Als de oude hoofdpositie terugkomt, vraagt ze wat ze moet doen: **Diventa secondaria** (Secundair worden) of **Resta principale** (Hoofdpositie blijven).

Volgnummers die door twee posities zijn verzonden terwijl het netwerk weg was, worden gemeld (**Vedi** (Bekijken) toont de lijst), nooit gewijzigd: de tegenstations hebben díe opgenomen. De strook voor het weggevallen netwerk zet je uit in **Impostazioni › Rete… › Rete caduta** (Instellingen › Netwerk… › Netwerk weggevallen).

### Zendregels

Met **Regole di trasmissione** (Zendregels) op «Automatica (dal contest e dalla categoria)» (Automatisch (uit de contest en de categorie)) komen de regels uit het reglement van de geopende contest en uit de categorie (hoofdstuk 4):

| Categorie | Contest | Regels |
|---|---|---|
| single-op | alle | één signaal tegelijk; bandwissels alleen als de categorie ze beperkt (bv. EUHFC: 10 wissels van band en mode per uur) |
| MULTI-OP, LIMITED of UNLIMITED | alle | één signaal per band |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | twee signalen op verschillende banden, hoogstens 8 bandwisselingen per uur per zender |
| MULTI-OP, TWO | ARRL DX | zoals hierboven, met 6 wisselingen per uur |
| MULTI-OP, TWO | IARU HF | twee signalen op verschillende banden |
| MULTI-OP, ONE | CQ WW CW en SSB, All Asian, ARI DX, Russian DX, SAC | run plus mult-station op een andere band, alleen nieuwe multipliers; 10 minuten per band |
| MULTI-OP, ONE | CQ WW RTTY | run plus mult-station op een andere band, alleen nieuwe multipliers; hoogstens 8 bandwisselingen per uur per zender |
| MULTI-OP | WAE | run plus mult-stations op andere banden, alleen nieuwe multipliers; 10 minuten per band alleen voor de run |
| MULTI-OP, ONE | CQ WPX, ARRL DX | één signaal tegelijk, hoogstens 10 bandwisselingen per uur |
| MULTI-OP, ONE | IARU HF | één signaal tegelijk, 10 minuten per band |
| MULTI-OP, ONE | WW Digi | één signaal tegelijk, maximaal 8 bandwisselingen per uur |
| MULTI-OP, ONE | ARRL 10 m | één signaal tegelijk |

De andere contests volgen hun eigen definitie. Het venster zegt welke regel geldt voor de geopende contest. De andere items in de lijst leggen een reglement op.

Vóór elke uitzending (macro, spraak, TUNE, CW-toetsenbord) vraagt de positie toestemming; als de regels het niet toestaan, start de uitzending niet en zegt de balk onderaan waarom. Het mult-station zendt alleen als de huidige roepnaam een nieuwe multiplier is, waar de regel dat vereist.

**TX VERBODEN.** Als de regel je niet laat zenden, knippert boven het log een rood vak met de gele tekst **TX VERBODEN**, de reden en hoelang het nog duurt: «20 m vrij om 18:32 · nog 4:10», «wissels op: vrij om …», «mult-station: alleen nieuwe multipliers», «dat is de band van de run», of welke positie aan het zenden is. CW, RTTY, digitaal, spraakberichten en TUNE zijn geblokkeerd, ook als het netwerk wegvalt; **de microfoon niet**: in telefonie beslis je zelf. Een QSO die is gemaakt terwijl de regel het verbood, blijft in het log en komt bij de te controleren QSO's (hoofdstuk 5). Het vak zet je uit in **Impostazioni › Rete… › TX VIETATO** (Instellingen › Netwerk… › TX VERBODEN); de blokkering blijft.

**Eén operator, twee pc's en twee radio's.** Het bericht van een QSO stopt de CQ van de andere radio, ook de automatische; om die te hervatten druk je op F1. Als de andere bezig is met het bericht van een QSO, wacht het jouwe, hoogstens 30 seconden, en gaat het vanzelf uit wanneer dat klaar is; **Esc** haalt het weg. Hier laat het signaal van de andere radio **TX VERBODEN** niet verschijnen.

**Meerdere operators op dezelfde band.** De QSO gaat vóór de CQ. Als een andere positie in QSO is, stopt je automatische CQ, zegt de regel met de uitzending op wie er wordt gewacht («CQ: ik wacht, POSTO2 is in QSO met DL1ABC») en gaat hij daarna vanzelf verder. De QSO van de ander telt zolang die de roepnaam in het veld heeft, en tot 45 seconden na zijn laatste uitzending. Een F1 die je zelf indrukt, zonder automatische CQ, gaat meteen uit. Uitzetten doe je in **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Instellingen › Netwerk… › Automatisch CQ en QSO's van anderen).

**Wie de QSO heeft gemaakt.** Typ **RUN** of **MULT** in het roepnaamveld om te zeggen of deze pc zender 1 of 2 is. Ook met één pc gelden ze voor de QSO's die volgen, als de categorie twee signalen heeft. Het nummer komt in de laatste kolom van de Cabrillo en corrigeer je in **Modifica QSO** (QSO bewerken).

> ⚠ Let op: De regels komen uit de contestdefinities en reglementen veranderen van jaar tot jaar: controleer ze vóór de contest. Multi-operator is alleen met gesimuleerde tests beproefd, niet met twee echte pc's in een netwerk: doe een test vóór de contest.

### IAC in een groep: meerdere operators, ieder met zijn eigen roepnaam

In de IAC wordt elke roepnaam alleen door de houder ervan gebruikt. Een groep kan met één log werken, vanaf dezelfde pc of vanaf meerdere pc's in een netwerk: elke operator heeft zijn eigen dubbele, zijn eigen bonussen, zijn eigen punten en zijn eigen EDI-bestanden. Met een roepnaam van een sectie (IQ) blijft het één log, met de operators in het veld voor operators.

**De operators.** In **Impostazioni › Operatori, ognuno col suo nominativo…** (Instellingen › Operators, ieder met zijn eigen roepnaam…) klik je op **Aggiungi un operatore** (Operator toevoegen) en vul je roepnaam, locator, watt, naam, e-mail, PClub (de code van de ARI-sectie, 3 tekens) en, als dat nodig is, de subcategorie in. Een lege locator en lege watts zijn die van de houder van het log. Bovenaan staan de regels die je moet kennen voordat je begint. Als je een roepnaam corrigeert, ook die van de houder, verandert die in de al gemaakte QSO's en in de items die nog af te maken zijn, hier en op de andere verbonden posities; wie daar met die roepnaam aan het werk is, krijgt de juiste. Een nieuw log wordt begonnen door de houder.

**Van operator wisselen.** Klik op de roepnaam naast **Operatore:** (Operator:), onder de velden, en kies wie er nu werkt; of typ **OPON** en Enter. Vanaf dat moment zijn roepnaam, locator en vermogen de zijne in de berichten, in de QSO's en in de score. In het log zegt de kolom **Operatore** (Operator) van wie elke QSO is. Als je het log opnieuw opent, ga je verder met wie er aan het werk was.

**Meerdere pc's in een netwerk.** Elke QSO blijft van wie hem heeft gemaakt. Maar **de gegevens van de operators gaan niet over het netwerk**: roepnaam, locator en de rest moet je op elke pc invullen. Alleen de correctie van een roepnaam gaat wel over, naar de pc's die op dat moment verbonden zijn: op een pc die niet verbonden was, corrigeer je hem daar ook. Als er een QSO binnenkomt van een operator die daar niet bestaat, verschijnt in de regel **Operatore** (Operator) **⚠ NOMINATIVO: da completare** (⚠ ROEPNAAM: aan te vullen): klik erop, controleer roepnaam en locator, en dan **OK**. Zijn QSO's tellen niet voor de anderen; zolang de locator leeg is, worden de km geteld vanaf die van de houder. Als er in plaats van de roepnaam een «?» staat, vul dan in wie die QSO's heeft gemaakt.

**Overnemen uit vorig log.** Dit maakt een lijst, **het logt geen QSO's**: het reglement wil dat elke operator zijn eigen QSO echt maakt.

- De lijst toont de stations die de vorige operator, of een andere die je kiest, op die band en in die ronde heeft gewerkt.
- Een klik op een station, of **Alt+D** voor het eerste, zet de roepnaam en de locator in de velden, nog te bevestigen. De frequentie verandert niet en er wordt niets gezonden.
- Roep het station aan en maak de QSO: hij komt in het log met Enter, met zijn eigen rapport en zijn eigen tijd. Daarna verdwijnt het station uit de lijst.

**Eén EDI per operator en per band.** **File › Prepara i log EDI per l'invio…** (Bestand › EDI-logs voorbereiden voor inzending…) schrijft ze allemaal tegelijk; met **File di:** (Bestanden van:) kies je van wie je de controle bekijkt. Ieder stuurt de zijne in. De subcategorie (NEWBIE, PORTATILE) komt in de notities van het bestand. Als je het EDI-, Cabrillo- of ADIF-bestand importeert van een operator die niet in het log staat, komt hij met zijn QSO's in de groep; het overzicht vóór het importeren zegt dat. Controleer daarna zijn gegevens bij de operators.

**Wat er naar buiten gaat, en met welke roepnaam.** Een QSO gaat alleen naar buiten met de roepnaam van wie hem heeft gemaakt. Waar de dienst maar één roepnaam bijhoudt, blijven de andere QSO's erbuiten en zegt een melding hoeveel het er zijn.

| Uitvoer | QSO's die vertrekken | Roepnaam |
|---|---|---|
| LoTW, en QRZ vanuit het verzendvenster | die van wie er nu werkt; wissel voor de anderen van operator en herhaal het | wie er werkt, met zijn eigen Station Location en zijn eigen QRZ-sleutel |
| QRZ, terwijl je werkt | die van de houder | houder |
| Club Log | die van één operator | die in **Nominativo del log** (Roepnaam van het log); is dat leeg, de houder |
| QLog, ADIF, CSV, QSL-etiketten | alle | ieder de zijne |
| UDP-verzendroutes | alle; als de route een **nominativo di stazione** (stationsroepnaam) heeft, alleen de QSO's van die roepnaam | ieder de zijne |
| Cabrillo en scoreoverzicht | die van wie er nu werkt | wie er werkt |
| EDI | alle, één bestand per operator en per band | ieder de zijne |
| Online score | de score van wie er nu werkt | wie er werkt |
| Kopie naar het stationslog | die van de roepnaam van dat log | die van het stationslog |

> ℹ Opmerking: Er verschijnt een waarschuwing als je roepnaam /QRP, /P of /M heeft, of als je in een groep in CW of digitaal zit: het reglement verbiedt dat, het programma blokkeert het niet. Nooit twee operators tegelijk in de lucht. De regel **Operatore** (Operator) zet je uit met **Operatori in gruppo** (Operators in een groep, hoofdstuk 15).

## 13. Netwerk: Club Log, QRZ, QLog, online score, WSJT-X

Alles in **Impostazioni › Rete…** (Instellingen › Netwerk…); met OK starten de verbindingen opnieuw.

### Andere programma's (UDP)

**Messaggi UDP come N1MM** (UDP-berichten zoals N1MM) (naar 127.0.0.1:12060): RadioInfo en spots, voor programma's als HamContestMap, rotors, statistieken en **netwerk-banddecoders**. De QSO's gaan via de verzendroutes. Meerdere bestemmingen scheid je met een spatie, bv. `127.0.0.1:12060 192.168.1.255:12060` (de tweede is de broadcast van het thuisnetwerk).

**RadioInfo** gaat **meteen** weg bij elke wissel van band, mode, zenden (begin en einde TX), split of TX-frequentie, Run/S&P, en als de frequentie meer verschuift dan de drempel **RadioInfo subito oltre (Hz)** (RadioInfo meteen boven (Hz); standaard 1000 Hz; kleine verschuivingen tellen op). Snelle wijzigingen, zoals een snel gedraaide VFO, worden gebundeld: hoogstens 5 pakketten per seconde, en de laatste toestand gaat altijd weg. Zonder wijzigingen gaat er toch elke 10 seconden een weg, zoals in N1MM. Het pakket heeft de velden uit de documentatie van N1MM: `Freq` en `TXFreq` in **tientallen Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` en `FocusRadioNr` (nu 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (de dienstdoende operator), `FunctionKeyCaption` (de laatst gebruikte F-toets), `RadioName` en `IsConnected` (de via CAT verbonden radio).

**Netwerk-banddecoders.** Banddecoders die de RadioInfo van N1MM lezen, zoals de **StationLink 8** en de **GhostBD** van HRS (Ham Radio Server), schakelen antennes en filters op basis van `Freq` en `RadioNr`: voeg aan de bestemming het adres van de banddecoder toe (of de broadcast van het netwerk) met de poort waarop hij luistert, meestal 12060. In StationLink is de schaal «Hz per unit = 10». Met het directe verzenden schakelt de banddecoder vlak na de bandwissel, niet pas tot 10 seconden later.

**Vie d'invio dei QSO** (Verzendroutes van de QSO's): elk gelogd QSO gaat over alle ingeschakelde routes, zoveel als je wilt, elk met eigen formaat, adres en poort (meerdere bestemmingen met «;»):

| Formaat | Voor | Opmerkingen |
|---|---|---|
| N1MM (XML) | HamConnect van HamAward (127.0.0.1:12060), N1MM en programma's die het lezen | ook correcties en verwijderingen van QSO's |
| WSJT-X ADIF | stationslogs die QSO's van WSJT-X ontvangen (bv. Log4OM op 2237), andere log-instanties | zoals het bericht «Logged ADIF» van WSJT-X |
| ADIF | logs die een QSO in ADIF via UDP accepteren | pure ADIF-tekst |

De **nominativo di stazione** (stationsroepnaam) van een route vervangt de jouwe op die route: dat dient voor een Award op HamAward, dat de roepnaam van het speciale station wil. In een groep in de IAC verstuurt de route daarentegen alleen de QSO's van die roepnaam (hoofdstuk 12). Standaard zijn er twee routes: HamConnect/N1MM en het stationslog op 2237 (uit).

> ⚠ Let op: Stuur een route niet naar dezelfde poort waarop YA-CONTEST van WSJT-X ontvangt: twee programma's op dezelfde machine kunnen niet naar dezelfde poort luisteren (behalve met multicast). Eigen QSO's van YA-CONTEST die terugkomen worden hoe dan ook genegeerd.

**WSJT-X / JTDX / MSHV / NBMODES** (standaard uit, poort 2237): de decoderingen verschijnen in Testo ricevuto (Ontvangen tekst), de QSO's die door WSJT-X worden gelogd, komen automatisch in het log («Registrato da …», Gelogd door …), met de gedecodeerde locator als de uitwisseling die niet bevat; dezelfde QSO die twee keer binnenkomt, wordt weggegooid. De modus volgt WSJT-X alleen als de radio in DATA staat of als er geen CAT is; in CW, SSB en FM blijft het die van de radio. In contests zonder telefonie volgt hij WSJT-X ook in SSB. Zonder CAT bepaalt WSJT-X de band: 28,074 MHz is de 10 meter, of 144 MHz als die transverter in de **Tabella per banda…** (Tabel per band…) staat en de contest alleen VHF is. Als de contest die modus niet toelaat, komt de QSO niet in het log: hij blijft in dat van WSJT-X, en een bericht zegt dat. Als de poort al door een ander programma wordt gebruikt (JTAlert, GridTracker, een andere logger), gebruik dan het **Indirizzo multicast** (Multicastadres) 224.0.0.1, hetzelfde in WSJT-X (Settings › Reporting › UDP Server): zo ontvangen ze allemaal. Alleen de programma's die op deze pc draaien, tellen; als jouw WSJT-X op een andere computer staat, zet dan **Da un altro PC** (Van een andere pc) aan.

### Online score

De online score publiceert je opgegeven score op realtime scoreborden terwijl de contest bezig is. **Standaard staat hij uit**: YA-CONTEST verstuurt niets tot je hem zelf aanzet.

**Hoe zet je hem aan.** Op twee manieren, naar keuze:

- voor één contest: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Instellingen › Gegevens en categorie van deze contest… › Score versturen), of **Impostazioni › Rete… › Questo contest** (Instellingen › Netwerk… › Deze contest);
- voor alle contests: **Impostazioni › Rete… › Tutti i contest** (Instellingen › Netwerk… › Alle contests).

Nieuwe contests starten altijd uitgeschakeld, tenzij je **Tutti i contest** (Alle contests) hebt gekozen.

**Wat wordt verstuurd en naar wie.** Elke **n minuten** (standaard 5, van 2 tot 60) vertrekt een XML-bericht `<dynamicresults>`, hetzelfde formaat als N1MM, Win-Test, DXLog en QARTest. Het bevat:

- roepnaam, operators (alleen de roepnamen) en club;
- de categorie van de contest: operator, assistentie (ASSISTED of NON-ASSISTED), banden, vermogen, mode, zenders, station, tijd en overlay;
- CQ- en ITU-zone, sectie of provincie, DXCC-prefix en locator;
- per band QSO's, punten en multipliers; daarna de totalen en de score.

Het log wordt niet verstuurd: geen gewerkte roepnamen, geen e-mail, geen adres. Kies de servers:

| Server | Hoe wordt verstuurd | Account |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST naar `https://contestonlinescore.com/post/`, XML in UTF-8, HTTP Basic-authenticatie | Gratis profiel op contestonlinescore.com/profile: **Nominativo COSB** (COSB-roepnaam) en **Password COSB** (COSB-wachtwoord). De hoofdroepnaam authenticeert ook de andere roepnamen van het profiel. |
| **contestscope.com** (ContestScope) | Geen aparte verzending: ContestScope toont de scores die bij COSB binnenkomen | Aanvinken zet COSB aan. Het ContestScope-account is alleen nodig voor de persoonlijke weergaven (MY RACE, Cockpit). |
| **contest.run** (Live Score van R4WW) | POST naar `http://contest.run`, dezelfde XML | Optioneel. Zonder **utente** (gebruiker) en **password** (wachtwoord) is de verzending anoniem en is de roepnaam tijdens de contest deels verborgen. Met een geregistreerde gebruiker (gratis, moet gelijk zijn aan de roepnaam van de contest) is de score beschermd. Het gedocumenteerde adres is niet versleuteld. |
| **Altri server** (Andere servers) | Eén per regel, dezelfde XML (bv. `https://hamscore.com/postxml/`), met gemeenschappelijke **Utente** (Gebruiker) en **Password** (Wachtwoord) | Afhankelijk van de server. |

Sommige contests hebben van server tot server verschillende namen, en YA-CONTEST past ze zelf aan. Zo wordt de ARI Sectiecontest ARI-SEZIONI. De IARU R1 VHF wordt VHF-REG-1 op COSB en REG1-50, REG1-145 of REG1-432-UP op contest.run, afhankelijk van de band van de categorie.

**Fouten en nieuwe pogingen.** De balk toont alleen een melding als de uitkomst verandert. De meldingen zijn in het Italiaans: roepnaam of wachtwoord niet geaccepteerd, contest gesloten of niet herkend, categorie geweigerd, server niet bereikbaar. Zonder netwerk, of met de server tijdelijk buiten gebruik, wordt opnieuw geprobeerd na 1, 2, 4… minuten, nooit vaker dan het gekozen interval. Fouten die niet vanzelf verdwijnen, zoals een verkeerd wachtwoord of een gesloten contest, worden pas bij het volgende interval opnieuw geprobeerd. Alleen de laatste score telt: niet verstuurde tussenscores worden weggegooid. **Ultimo invio** (Laatste verzending) toont de uitkomst en **Invia ora** (Nu versturen) verstuurt meteen, met de al opgeslagen instellingen.

**Wanneer het wordt verstuurd.** De score gaat tijdens de contest en tot 6 uur na het einde vanzelf weg. Als je het log later opnieuw opent om het te corrigeren, wordt er niets meer verstuurd; **Invia ora** (Nu versturen) stuurt hem toch, één keer. Als het programma de data van de contest niet kent, wordt hij altijd verstuurd.

> ℹ Opmerking: Ten opzichte van eerdere versies is de verzending overgegaan op het formaat dat contestonlinescore.com documenteert: ruwe XML met roepnaam en wachtwoord. Eerder werd een formulierveld zonder authenticatie verstuurd. Als je **Invia il punteggio** (Score versturen) aan had staan, blijft die keuze en geldt ze voor alle contests. Bij de eerste start herinnert een melding eraan de COSB-roepnaam en het wachtwoord in te voeren. Als hij uit stond, blijft hij uit.

> ⚠ Let op: Sommige reglementen beperken wat een NON-ASSISTED station tijdens de contest mag bekijken. ContestScope bijvoorbeeld verbergt de banddetails volgens de opgegeven categorie. Controleer het reglement van de contest.

### Back-up

**Cartella di copia (anche cloud)** (Kopieermap (ook cloud)): bijvoorbeeld de map van OneDrive of Dropbox, of een USB-stick. Typ haar in of kies haar met **Sfoglia…** (Bladeren…). Het log wordt elke 10 QSO's en elke 10 minuten gekopieerd naar een nieuw bestand, `… .copia-data-ora.yalog`; van elk log blijven de laatste 5 kopieën bewaard.

Als de map ontbreekt, stelt een gele strook bovenaan haar voor wanneer je een nieuwe contest opent: **Scegli la cartella…** (Map kiezen…), **Non chiedermelo più** (Niet meer vragen) of **Chiudi** (Sluiten) (vak **Senza cartella** (Zonder map)). Als het kopiëren niet meer lukt, bijvoorbeeld omdat de USB-stick is losgeraakt, zegt de strook dat met de reden tot het weer werkt; het geopende log wordt niet aangeraakt.

### Club Log

Met **Invia i QSO a Club Log** (QSO's naar Club Log versturen) gaat elke zojuist gelogde QSO naar clublog.org in de **DXpedition**-contest; met **Anche nei contest** (Ook in contests) in alle contests. Zonder netwerk blijven de QSO's in de wachtrij en gaan ze weg zodra het netwerk terug is. Als Club Log een QSO weigert, zegt de balk onderaan welke en waarom, en de andere worden gewoon verder verstuurd. Nodig zijn **E-mail**, **Password** (Wachtwoord; bij voorkeur het «Application Password» van Club Log), **Nominativo del log** (Roepnaam van het log; leeg = die van de geopende contest) en de **Chiave API** (API-sleutel), die Club Log op aanvraag via zijn helpdesk verstrekt.

**File › Invia tutto il log a Club Log** (Bestand › Hele log naar Club Log versturen) stuurt het hele log in één bestand: voor de eerste verzending of na een lange periode zonder netwerk. In een groep in de IAC gaan alleen de QSO's van één roepnaam weg (hoofdstuk 12).

### QRZ.com

**Cerca i nominativi su QRZ** (Roepnamen opzoeken op QRZ): na een korte typpauze verschijnen onder het veld naam, plaats, locator, QSL-manager en LoTW. Volledige gegevens met het XML-abonnement van QRZ; zonder alleen een deel. **Invia i QSO al logbook QRZ** (QSO's naar het QRZ-logbook versturen; DXpedition, of ook in contests) met de **Chiave API del logbook** (API-sleutel van het logbook), die je kopieert uit de instellingen van het logbook op qrz.com. In een groep in de IAC gaan alleen de QSO's van de houder vanzelf weg (hoofdstuk 12).

> ℹ Opmerking: In contests die databases met roepnamen verbieden (WRTC), gebruikt de check partial alleen de al gewerkte roepnamen en staan N+1 en QRZ uit.

**LoTW en QRZ na de contest.** **File › Invia i QSO a LoTW e QRZ…** (Bestand › QSO's naar LoTW en QRZ versturen…) stuurt de QSO's van het geopende log die je nog niet hebt verstuurd naar de twee platforms. Dit geldt voor elke contest en voor het stationslog. Vink aan waarheen je wilt versturen en druk op **Invia** (Versturen); onder elk onderdeel verschijnt het resultaat, en in het log blijft staan wat al verstuurd is. In een groep in de IAC gaan alleen de QSO's weg van de operator die nu aan de beurt is (hoofdstuk 12).

- **LoTW** loopt via **TQSL** van de ARRL, dat met je certificaat geïnstalleerd moet zijn. Kies de **Station Location** (die moet horen bij de roepnaam die in het log is gebruikt). Het wachtwoord van het certificaat, als dat er is, vraagt TQSL.
- **QRZ.com** vraagt de **Chiave API del logbook** (API-sleutel van het logbook), te vinden in de instellingen van het logbook op qrz.com. De QSO's gaan één voor één, ongeveer twee per seconde: 1000 QSO's duren zo'n tien minuten. **Ferma** (Stoppen) onderbreekt; de volgende keer ga je verder waar je gebleven was.

Dubbele verbindingen en QSO's met «Non contare» (Niet tellen) worden niet verstuurd. Een QSO die na het versturen is gecorrigeerd, komt weer bij de te versturen QSO's. **Invia di nuovo anche i QSO già inviati** (Ook al verstuurde QSO's opnieuw versturen) begint van voren af aan: QRZ en LoTW herkennen dubbele.

### QLog

[QLog](https://github.com/foldynl/QLog) is het stationslogboek van OK1MLG. Met **Invia i QSO a QLog** (QSO's naar QLog sturen; Impostazioni › Rete › QLog) gaat elk vastgelegd QSO ook naar het log van QLog, in alle contests (dubbele niet). **File › Invia tutto il log a QLog** (Bestand › Hele log naar QLog sturen) stuurt het hele log en slaat QSO's over die QLog al heeft (zelfde roepnaam, band, mode en minuut): het kan herhaald worden zonder dubbelingen. Er zijn twee **Metodi** (Methoden):

- **Database (qlog.db)**: YA-CONTEST schrijft direct in het bestand van QLog. **File qlog.db** (Bestand qlog.db) leeg = het standaardbestand: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Bladeren…) voor een ander bestand. Voor het schrijven controleert YA-CONTEST de schemaversie van het log (getest tot 45) en de benodigde kolommen: herkent het die niet, dan schrijft het niet en meldt dat. Met **Copia di sicurezza** (Reservekopie) aan kopieert het voor de eerste schrijfactie van elke sessie qlog.db naast het origineel (`qlog.db.yacontest-data-ora.bak`, de laatste 5 worden bewaard). **Prova** (Testen) opent het bestand alleen-lezen en toont het schema.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST stuurt elk QSO zoals WSJT-X dat doet naar het **Indirizzo UDP di QLog** (UDP-adres van QLog; standaard 127.0.0.1:2237; in QLog: Instellingen › WSJT-X). Dit is de veiligste methode terwijl QLog open is: QLog legt het QSO zelf vast, met zijn eigen stationsprofiel. Als YA-CONTEST ook van WSJT-X op 2237 ontvangt, wijzig dan een van de twee poorten.

Wat er doorgaat: roepnaam, datum en tijd, frequentie, band, mode en submode, rapporten, verzonden en ontvangen exchange (STX/SRX en STX_STRING/SRX_STRING), locator en afstand als die er zijn, CONTEST_ID (Cabrillo-naam van de contest), operator, roepnaam en locator van het station, DXCC-land, continent, CQ- en ITU-zones (uit cty.dat), vermogen, opmerking. ADIF-velden zonder kolom in QLog (zoals de volledige exchange van YA-CONTEST) gaan in het veld «fields» van QLog en komen terug in zijn ADIF-exports.

> ⚠ Let op: Met de methode Database en QLog open staan de QSO's meteen in het bestand, maar de logtabel van QLog ververst zich niet vanzelf: QLog leest de tabel opnieuw als je het filter wijzigt of zoekt, als je een QSO in QLog vastlegt of bij het herstarten. YA-CONTEST schrijft alleen nieuwe rijen en raakt die van QLog nooit aan: **correcties en verwijderingen in YA-CONTEST komen niet in QLog** (met geen van beide methoden); ze moeten in QLog herhaald worden.

## 14. Export en insturen van het log

Menu **File › Esporta** (Bestand › Exporteren):

| Item | Bestand |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = dag van de eerste QSO), Cabrillo 3 met de header en de categorie van de contest, de opgegeven score en de QTC's. Hetzelfde venster opent als bij **Prepara il Cabrillo per l'invio** (Cabrillo voorbereiden voor inzending) |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | één bestand per band (REG1TEST), nooit verschillende banden in hetzelfde bestand: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, in de map die je kiest; als het reglement een eigen naam wil, wordt die gebruikt (Romagna: `NOMINATIVO_432F.edi`); de mode van elke QSO in SSB/CW wordt afgeleid uit de twee rapporten (2 cijfers = telefonie, 3 cijfers = CW): 1 SSB, 2 CW, 3 verzonden SSB en ontvangen CW, 4 verzonden CW en ontvangen SSB. Voor een gemengde QSO volstaat het om het ontvangen rapport te corrigeren. Rapporten die eindigen op s, a of m (59s, 55a) blijven zoals je ze hebt geschreven en veranderen de mode niet |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (QSL-labels (CSV om af te drukken)…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Samenvatting score…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO's, punten en multipliers per band, dubbele verbindingen, QTC, ODX, score |

Bijzonderheden van de Cabrillo, volgens de reglementen:

- LOCATION: staat of sectie voor de VS en Canada, «DX» voor de anderen; voor ARI Sezioni en 40/80 de ASC-code (of NM);
- RST in de uitwisseling alleen als de contest dat voorziet;
- ontvangen volgnummer met 3 cijfers («7» → «007»);
- IOTA-referenties in de vorm met streepje (EU-031) in contests met een IOTA-veld;
- zenderkolom voor WRTC, voor de multi-two en voor de multi-single die een mult-station toestaan;
- CQ WW RTTY: «DX» voor stations buiten de VS en Canada; IOTA: CATEGORY-DXPEDITION.

**Importeren.** **File › Importa › Log Cabrillo, ADIF o EDI…** (Bestand › Importeren › Cabrillo-, ADIF- of EDI-log…) toont eerst een overzicht van alle gekozen bestanden: roepnaam, data, nieuwe QSO's en QSO's die al in het log staan, en de waarschuwingen (andere contest, andere roepnaam, buiten de contesttijd). Met **Importa** (Importeren) maakt het programma een kopie van het log naast het origineel en voegt het de QSO's toe, waarbij al aanwezige QSO's worden overgeslagen (zelfde roepnaam, band, modus en minuut; als er in het bestand twee in dezelfde minuut staan en in het log maar één, komt de andere erbij). Bij WAE-contesten worden uit het Cabrillo-log (ook dat van N1MM) ook de **QTC's** overgenomen, ontvangen en gezonden, zonder de al aanwezige te herhalen. **File › Importa › Definizione di contest N1MM (.udc)…** (Bestand › Importeren › N1MM-contestdefinitie (.udc)…) voegt een contest toe (opgeslagen in `contest` in het profiel): controleer punten en multipliers, de UDC beschrijft ze niet allemaal. **Modifica › Annulla ultima modifica al log** (Bewerken › Laatste wijziging in het log ongedaan maken) haalt alles tegelijk weer weg, ook de QTC's, en ook op de andere posities.

**Een EDI-bestand importeren.** In het overzicht geldt een QSO als al in het log aanwezig als hij hetzelfde station en dezelfde band heeft binnen 10 minuten (waar de mode meetelt voor dubbele, zijn CW en telefonie twee QSO's). De regels `ERROR` blijven erbuiten.

Het log stuur je naar de organisator via diens website of per e-mail, met het geëxporteerde Cabrillo- (of EDI-)bestand.

### De Cabrillo voorbereiden voor inzending

**File › Prepara il Cabrillo per l'invio…** (Bestand › Cabrillo voorbereiden voor inzending…) controleert het log opnieuw en maakt het bestand klaar, in één venster:

- de gekozen **categorie** en de andere mogelijke, met voor elke categorie QSO's, punten, multipliers en score en hoeveel QSO's erbuiten zouden blijven; **Passa a questa** (Hiernaar overstappen) wijzigt de categorie;
- de **opgegeven score**: die van jouw categorie, niet van het hele log (als je bijvoorbeeld in 20 m zit, telt 20 m);
- **waarheen je hem verstuurt** en de deadline, berekend uit het reglement: controleer die op de website van de contest;
- de **meldingen**: ontbrekende gegevens (naam, e-mail, operators), onvolledige uitwisselingen, zones met 00, QSO's buiten de tijden, niet voorziene banden of modes, en wat de reglementscontrole vindt. Dubbelklik op een regel: je corrigeert de QSO.

**Salva il Cabrillo…** (Cabrillo opslaan…) schrijft het bestand; je kunt ook opslaan als er nog meldingen zijn. **Ricontrolla** (Opnieuw controleren) doet de telling over. **Log inviato** (Log verstuurd) noteert in het log dat je het hebt ingestuurd, en gaat weer weg als je er opnieuw op klikt; het zit ook in het venster van de EDI-logs.

**File › Quale categoria?…** (Bestand › Welke categorie?…) toont alleen de vergelijking tussen de categorieën, ook tijdens de contest. De controle zet je daar uit of in **Dati e categoria** (Gegevens en categorie): dan is de opgegeven score die van het hele log.

**Nog te versturen logs.** Bij het starten herinnert een venster je aan de logs van afgelopen contests die nog niet als verstuurd zijn gemarkeerd, met de deadline en de tijd die nog rest (tot 7 dagen erna): **Apri il log** (Log openen), **Log inviato** (Log verstuurd) of **Ricordamelo la prossima volta** (Herinner me de volgende keer). Uitzetten doe je in hetzelfde venster of in **Dati e categoria** (Gegevens en categorie).

### De EDI-logs voorbereiden voor inzending

**File › Prepara i log EDI per l'invio…** (Bestand › EDI-logs voorbereiden voor inzending…) schrijft meteen een EDI-bestand voor elke gewerkte band in `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (in de draagbare versie in `profilo/EDI`; met **Cambia cartella…** (Map wijzigen…) kies je een andere), plus het rapport `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, en controleert ze zoals de controlerobots doen (IARU/ARI-robot, VHFcc, UBN-rapporten). Bovenaan het overzicht per band: QSO's, dubbele, punten, score, ODX, sectie en categorie. Daaronder de meldingen, band per band en eerst de fouten: ontbrekende, ongeldige of 4-tekens locators; locator anders dan die in de databases (call history, MasterVHF, CALL3, vhf.csv: beide worden getoond) of dan die door hetzelfde station op een andere band is gegeven; locator gelijk aan de jouwe; frequentie buiten de band van het bestand; niet gemarkeerde dubbele; QSO's buiten de data of langer dan de duur van de contest; RST en volgnummers ontbrekend, niet numeriek, herhaald of met gaten; modecode die niet klopt met de RST's; ongeldige roepnamen; onvolledige header (PCall, PWWLo, PSect, PBand, RName, e-mail in RHBBS, operators bij multi-operator, TName); punten, totalen en ODX herberekend; ongebruikelijke afstanden op de microgolven. In Europa verandert de locator niet tijdens de contest: een QSO verzonden met een andere locator, of bestanden van verschillende banden met verschillende PWWLo, zijn fouten. Een klik op een melding selecteert de QSO in het log (dubbelklik in het log om hem te corrigeren); daarna **Ricontrolla e riscrivi** (Opnieuw controleren en herschrijven). Als de sectie van het reglement niet gekozen is, zegt het venster dat en laat **Dati e categoria…** (Gegevens en categorie…) haar kiezen. **Apri cartella** (Map openen) toont de bestanden die klaar zijn om naar de website van de contest te uploaden. Als je een EDI-bestand met de hand hebt gewijzigd, herschrijft het programma het niet vanzelf: het vraagt **Tieni il mio** (Mijn versie houden) of **Riscrivi** (Herschrijven). Een bestand dat je houdt, blijft zoals het is, ook als je daarna het log corrigeert; **Ricontrolla e riscrivi** (Opnieuw controleren en herschrijven) vraagt het opnieuw.

**Waarheen versturen.** Bovenaan staan het adres waar je de logs naartoe stuurt, de deadline en de opmerkingen uit het reglement, met **Apri** (Openen) om naar de website of de mail te gaan. Het programma verstuurt niets vanzelf. Als de banden op verschillende dagen verlopen, noemt de kolom **Entro il** (Uiterlijk), naast elke band, de eigen datum; bovenaan en in de herinnering bij het starten staat de eerstvolgende. In een groep in de IAC is er een bestand voor elke operator en voor elke band (hoofdstuk 12).

**Sectie en stationsgegevens.** De sectie kies je per band in de tabel. **Stazione per banda…** (Station per band…) bewaart vermogen, antenne, hoogte en radio van elke band, en geldt voor alle contests; een leeg vak neemt het algemene gegeven van het station over. Als de operators in het bestand niet degenen zijn die de QSO's hebben gemaakt, zegt een regel dat en zet **Usa chi ha fatto i QSO** (Operators uit QSO's gebruiken) het recht; **Elenco della stazione** (Lijst van het station) keert terug naar de vorige. De keuzes per band gelden alleen voor dat log; als je sectie of operators wijzigt in **Dati e categoria** (Gegevens en categorie), gelden de nieuwe op alle banden.

**QSO's voor 0 punten.** QSO's met «Niet tellen» komen eruit als regel `ERROR`. QSO's die zijn gemaakt na het einde, buiten de 6 uur van de categorie, zonder locator of met een locator van 4 tekens waar er 6 nodig zijn, blijven in het bestand met 0 punten, buiten de totalen.

De controle meldt ook: een nooit eerder gezien roepnaam die bijna gelijk is aan een bekende uit dezelfde locator, een locator die afwijkt van de gebruikelijke van een station, roepnamen van meer dan 14 tekens, regels van meer dan 75 tekens, letters met accenten, dubbele of verkeerd geordende regels in de header.

### Statistieken en logcontrole

**Bestand › Statistieken en logcontrole…** maakt webpagina's om te publiceren: score, QSO's per uur en per band, continenten, multipliers, landen en een zoombare kaart met DXCC-landen, call areas, vakken en IOTA-groepen. Bij contests met locator zijn er ook de afstanden en de verste QSO's. De pagina's gaan ook zonder internet open en kunnen zo naar elke webruimte worden gekopieerd.

**De geopende contest**: de pagina van jouw log.

**Een map met logs**: de Cabrillo-, EDI- of `.yalog`-logs van meerdere stations, bijvoorbeeld de logs die de organisator van een wedstrijd heeft ontvangen. Het programma herkent de contest, herberekent de scores en zoekt elke QSO in het log van het tegenstation. De uitkomsten zijn:

| Uitkomst | Betekenis |
|---|---|
| bevestigd | de twee logs komen overeen |
| niet te controleren | het andere station heeft geen log ingestuurd: de QSO telt |
| foute roepnaam | de QSO staat in het log van een station met een bijna gelijke roepnaam: geschrapt |
| foute uitwisseling | de genoteerde uitwisseling is niet de gezonden: geschrapt |
| niet in het andere log | het andere station heeft zijn log ingestuurd, maar de QSO staat er niet in: geschrapt |
| andere band | de twee stations hebben haar op verschillende banden genoteerd: geschrapt |
| andere tijd | de twee tijden liggen te ver uit elkaar: de QSO telt, met een waarschuwing |
| niet toegestaan | buiten de tijd, niet voorziene band of niet toegestaan volgens het reglement: geschrapt |

Het toegestane tijdsverschil en de straf kies je in het venster. De RST wordt niet vergeleken. De QTC-regels van de WAE worden niet gekruist. De ranglijst is een berekening van het programma, niet de officiële uitslag van de contest.

**Vergelijking van 2–4 logs van dezelfde contest**: een pagina met score en QSO's uur per uur, QSO's en multipliers per band, pauzes en stations die door maar één zijn gewerkt. Voor elk station staan de gemiste multipliers vermeld, met de tijd en de roepnaam van wie ze werkte. Je eigen log van verschillende jaren kan ook. De pagina bevat de QSO's van alle vergeleken logs: publiceer haar alleen als de makers ervan akkoord gaan.

Onder de kaart van elk station toont **Contest terugspelen** de verbindingen in de volgorde waarin ze binnenkwamen; met de schuifregelaar ga je naar een bepaald tijdstip.

Bij CW-contests noemt de controle ook de tekens die het vaakst verkeerd zijn opgenomen, bijvoorbeeld 5 geschreven als H: ieder de eigen tekens in het privérapport, die van allemaal op de beginpagina.

Het resultaat komt in `Documenti/YA-CONTEST/statistiche`: de map `sito` is om te publiceren; de map `rapporti-privati` heeft een bestand per station met zijn fouten en **mag niet gepubliceerd worden**: ieder krijgt het zijne. Op de pagina's staan geen namen, e-mailadressen, adressen of precieze locators van het station, alleen het vak (JN70).

De IOTA-groepen verschijnen op de kaart als je de lijst hebt gedownload (**Instellingen › Databases**): gevuld die op de gekozen band zijn gewerkt, met alleen een omtrek die op andere banden. Op de pagina's komen alleen de gewerkte groepen, niet de lijst.

Hetzelfde zonder vensters, vanaf de opdrachtregel:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

Het eerste commando heeft alleen `--statistiche` nodig, het tweede twee logs; de rest kan worden weggelaten.

## 15. Instellingen, venster voor venster

### Banden van deze positie

Dit venster opent de eerste keer vanzelf op elke pc, nooit tijdens een contest, en je opent het opnieuw via **Impostazioni › Bande di questa postazione…** (Instellingen › Banden van deze positie…; ook in het menu **Aiuto** (Help)). Vink de banden aan die je vanaf hier kunt gebruiken: de andere verdwijnen uit knoppen, spotmeldingen en tabellen, maar worden niet geblokkeerd.

- Als de radio naar een niet-gekozen band gaat, volgt het programma hem, logt het en zegt het dat één keer, met **Aggiungila** (Toevoegen) of **Nascondi** (Verbergen).
- QSO's die al in het log staan, zijn altijd zichtbaar en tellen altijd mee.
- Als je het venster sluit zonder te antwoorden, blijven alle banden staan.
- Om altijd alles te zien zet je **Impostazioni › Nascondi le bande che questa postazione non usa** (Instellingen › Banden verbergen die deze positie niet gebruikt) uit.

### Begeleide controle

Bij een nieuwe installatie opent ze vanzelf bij de eerste start; wie bijwerkt, ziet in plaats daarvan één keer een korte gids met alleen de **nieuwe opties**. Ze opent niet tijdens een contest. Je opent haar opnieuw wanneer je wilt via **Aiuto › Verifica guidata delle impostazioni…** (Help › Begeleide controle van de instellingen…), en de korte via **Aiuto › Opzioni nuove di questa versione…** (Help › Nieuwe opties van deze versie…). Je ziet alleen de stappen die nodig zijn voor jouw banden en jouw apparatuur; **Mostra tutto** (Alles tonen) toont alle 16:

| Stap | Wat ze controleert |
|---|---|
| Lingua (Taal) | taal van menu's en vensters |
| Stazione (Station) | roepnaam en locator |
| Bande di questa postazione (Banden van deze positie) | de banden die je vanaf deze pc gebruikt, en of de VHF-module vanzelf opent |
| Radio | CAT-verbinding, met de test «frequentie en mode lezen» (leest alleen) |
| Trasmissione (Zenden) | PTT, CW en RTTY, met een test in de lucht |
| Audio | geluidskaart van de radio, met de meting van het niveau (alleen luisteren) |
| Messaggi F1–F6 (Berichten F1–F6) | de eerste zes berichten |
| Avvisi in gara (Waarschuwingen in de contest) | mode of band niet toegestaan, einde van de contest, al gewerkte stemmen in grijs |
| Contest VHF (VHF-contests) | locators, halve QSO's, ruimte voor de CQ, en de wizard van de VHF-module |
| Cluster e rete (Cluster en netwerk) | cluster, online score en de andere diensten |
| Rotore e amplificatore (Rotor en versterker) | alleen als je ze vanaf de pc bedient: banden van elke rotor, eindaanslag, verboden sectoren en de test van 10° |
| Banche dati e ora (Databases en tijd) | cty.dat, MASTER.SCP en de klok van de pc |
| Copia di sicurezza (Reservekopie) | de map met de kopieën van het log |
| Aggiornamenti (Updates) | of ze vanzelf worden gezocht en geïnstalleerd |
| Funzioni facoltative (Optionele functies) | vrij invoeren, spatie die de rapporten overslaat, de laatste 30 seconden terugluisteren, verre spots verborgen: allemaal standaard uit |
| Riepilogo (Overzicht) | wat er nog te controleren is |

Naast elke stap staat ✓ (in orde), **!** (te controleren) of **–** (niet gebruikt). Met **Avanti** (Volgende; ook Enter) en **Indietro** (Terug) ga je heen en weer; **Salta questo passo** (Deze stap overslaan) gaat verder en het overzicht herinnert je eraan; **Finisci dopo** (Later afmaken; of Esc) sluit, en bij de volgende start ga je daar verder; **Non mostrarla più** (Niet meer tonen) zet haar uit. De keuzes zijn die van de vensters in dit hoofdstuk: de gids opent dezelfde vensters. De controle bij de eerste start zet je ook uit via **Impostazioni › Verifica guidata al primo avvio** (Instellingen › Begeleide controle bij de eerste start). In de korte gids onthoudt **Finisci dopo** (Later afmaken) de stap, maar hij opent niet vanzelf opnieuw: je vindt hem terug in **Aiuto** (Help). Uitzetten doe je via **Impostazioni › Opzioni nuove dopo un aggiornamento** (Instellingen › Nieuwe opties na een update).

> ⚠ Let op: In de stap **Trasmissione** (Zenden) zendt de knop TUNE echt, gedurende het gekozen aantal seconden. Sluit eerst een dummyload aan, of zet het vermogen op het minimum op een vrije frequentie in de band van je antenne. Hij start alleen met een klik of met de spatiebalk, nooit met Enter; Esc stopt hem. In de stap **Rotore e amplificatore** (Rotor en versterker) laat de knop **Prova: gira di 10°** (Test: 10° draaien) de antenne echt draaien, alleen met een klik; **STOP** stopt haar.

### Stazione (Station)

| Veld | Wat het doet |
|---|---|
| Nominativo (Roepnaam) | je eigen roepnaam |
| Locatore (6 caratteri) (Locator (6 tekens)) | voor afstanden, azimut en VHF-contests |
| Zona CQ, Zona ITU (CQ-zone, ITU-zone) | bij elke wijziging afgeleid uit de roepnaam (cty.dat); wijzig ze alleen als je vanuit een andere zone werkt |
| Sezione / stato (ARRL, RAC…) (Sectie / staat) | staat of sectie voor de VS en Canada; alle anderen «DX», wat automatisch wordt ingevuld |
| Provincia (Provincie) | afkorting van de provincie (bv. NA): ARI DX, 40/80, Italiaanse contests |
| Codice ASC Sezione ARI (ASC-code ARI-sectie) | bv. C08: gaat in het LOCATION-veld voor ARI Sezioni en 40/80; leeg = geen lid (NM) |
| Club e numero socio (Club en lidnummer) | voor clubcontests (bv. INORC 123, MF 456); leeg = volgnummer |
| Riferimento IOTA (IOTA-referentie) | alleen als je vanaf een eiland zendt (bv. EU-031) |
| Potenza (W) (Vermogen) | |
| Antenna (Antenne) | |

Met OK wordt de contest heropend en worden de punten herberekend.

### Radio, keyer e audio (Radio, keyer en audio)

**Radio (CAT con Hamlib)** (Radio (CAT met Hamlib))

| Veld | Standaard | Wat het doet |
|---|---|---|
| Collegamento (Aansluiting) | nessuna radio | hoofdstuk 10 |
| Radio | | model uit de lijst van Hamlib |
| Porta COM del CAT (COM-poort van de CAT) | | alleen voor COM/USB-poort |
| Indirizzo IP della radio (IP-adres van de radio) | | alleen voor het LAN-netwerk |
| Porta di rete (Netwerkpoort) | 0 | 0 = standaard (Icom 50001, Kenwood 60000) |
| Utente della radio (Gebruiker van de radio) | | Icom: gebruiker uit het Netwerk-menu van de radio; Kenwood: beheerder of KNS-gebruiker |
| Password della radio (Wachtwoord van de radio) | | |
| Audio dalla rete (Audio via het netwerk) | uit | audio-ontvangst en -zenden via LAN |
| Account Kenwood | amministratore (beheerder) | uitgevinkt = geregistreerde KNS-gebruiker (de TS-990S heeft maar één account) |
| Velocità (Snelheid) | 19200 | baud van de CAT-poort |
| Porta condivisa (ponte interno) (Gedeelde poort (interne brug)) | aan | nodig wanneer CAT, PTT en keying op dezelfde poort zitten |
| Indirizzo rigctld (rigctld-adres) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Hamlib-map) | leeg | leeg = libhamlib in de programmamap en in de standaardpaden |
| DATA significa (DATA betekent) | secondo il contest (volgens de contest) | wat de mode DATA van de radio betekent: volgens de contest, RTTY of SSB (hoofdstuk 10) |
| Se il CAT cade (Als de CAT wegvalt) | aan | frequentie in het rood, bevestiging van de band bij de eerste QSO en QSO's gemarkeerd als te controleren (hoofdstuk 10) |

**Tasto Invio** (Enter-toets, hoofdstuk 5)

| Vak | Standaard | Wat het doet |
|---|---|---|
| Con Invio (Met Enter) | ESM | ESM zoals N1MM, of CT/QARTest-stijl |
| Scrittura libera (Vrij invoeren) | uit | de hele QSO in het roepnaamveld, in willekeurige volgorde (hoofdstuk 5) |
| Con Spazio (Met Spatie) | uit | spatie slaat de al ingevulde rapporten over (59, 599); Tab gaat altijd langs alle velden |
| Run/S&P automatico (Run/S&P automatisch) | aan | F1 zet je in RUN, met de VFO wegdraaien van de CQ gaat naar S&P; alleen op HF |
| Cambio di stazione in S&P (Van station wisselen in S&P) | aan | als je aan de VFO draait, wordt de nog niet aangeroepen roepnaam uit het veld gehaald; alleen op HF, boven 300 Hz in CW en RTTY en 1 kHz in telefonie |
| Paese sconosciuto (Onbekend land) | aan | waarschuwt als cty.dat de roepnaam niet kent |
| Con e senza /P (Met en zonder /P) | aan | waarschuwt als het station al in het log staat met of zonder /P, /QRP, /M, /A |
| Manca un pezzo (Er ontbreekt iets) | aan | met ESM in RUN, in contests met locator, vraagt Enter alleen wat ontbreekt: LOC? of NR? |
| Doppi in RUN (Dubbele in RUN) | aan | met ESM werkt Enter ook de dubbele; uit: zendt de toets met «QSO B4» (standaard F7) |
| Modo o banda non ammessi (Mode of band niet toegestaan) | aan | waarschuwing onder de velden, kijkend naar de gebruikte band; de QSO wordt toch gelogd |
| Fine della gara (Einde van de contest) | aan | aftelling in de laatste 15 minuten; QSO's die erna worden gemaakt, zijn 0 waard |
| QSO a metà in VHF (Halve QSO's op VHF) | aan | vanaf 50 MHz zet Alt+A ze in de lijst «Da finire» (Af te maken) |
| Operatori in gruppo (Operators in een groep) | aan | in de IAC, de regel «Operatore» (Operator) onder de velden en de stations die opnieuw gewerkt moeten worden (hoofdstuk 12) |
| Locatore mai sentito (Locator nooit gehoord) | aan | markeert QSO's met een voorgestelde, niet bevestigde locator |
| Locatore e paese (Locator en land) | aan | waarschuwt als er in dat vak geen stations uit dat land bekend zijn; niet in contests via de Maan |
| Nominativi in attesa in CW (Roepnamen in de wacht in CW) | uit | in RUN, met een roepnaam in de wacht, sluit Enter de QSO af en roept de volgende aan in één bericht |
| QSO incompleto (Onvolledige QSO) | waarschuwt dat de QSO niet geldig is | met Ctrl+Enter: vraagt het, of slaat op en verbruikt het nummer |

**Trasmissione** (Zenden)

| Veld | Standaard | Wat het doet |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (Vertraging PTT → CW) | 50 | 0–1000; per band te wijzigen in de Tabel per band |
| Ritardo PTT → RTTY (ms) (Vertraging PTT → RTTY) | 150 | 0–2000 |
| Coda del PTT (ms) (PTT-naloop) | 30 | 0–2000; per band te wijzigen in de Tabel per band |
| Trasmissione letta dalla radio (Zenden uitgelezen van de radio) | aan | vraagt de radio of hij aan het zenden is, ook met de PTT van de microfoon of het voetpedaal; zet het uit als de radio steeds lijkt te zenden |
| IC-9700: MAIN e SUB (IC-9700: MAIN en SUB) | aan | log, nummers en rotor blijven op de MAIN (hoofdstuk 10); uit: ze volgen de op de radio gekozen ontvanger |
| Tempo massimo di trasmissione (s) (Maximale zendtijd (s)) | 120 | 0–3600; stopt berichten en PTT van het programma die in de lucht blijven hangen. 0 = geen limiet, onder 15 geldt 15 (hoofdstuk 10) |
| Porta PTT (DTR/RTS) (PTT-poort) | leeg | hoofdstuk 10 |
| Manipolazione CW (CW-seinen) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (CW-/Winkeyer-poort) | leeg | leeg = PTT-poort als de PTT op DTR/RTS van een andere poort zit (interface met twee lijnen: DTR = CW, RTS = PTT), anders CAT-poort |
| Velocità CW (WPM) (CW-snelheid) | 28 | 10–60; daarna te wijzigen met PgUp/PgDn |
| Peso del CW (CW-gewicht) | 50 | 25–75 |
| Audio e PTT via TCI (Audio en PTT via TCI) | uit | SunSDR / ExpertSDR: spraakberichten, AFSK en TUNE in RTTY via TCI, PTT inbegrepen |
| Indirizzo TCI (host:porta) (TCI-adres (host:poort)) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE (seconden)) | 5 | 1–60 |
| Numeri tagliati in CW (Afgekorte cijfers in CW) | solo 5NN (alleen 5NN) | «solo 5NN», «5NN, 0 → T», «5NN, 0 → T, 9 → N» in het verzonden volgnummer (bv. 001 → TT1) |
| Trasmissione RTTY (RTTY-zenden) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (FSK-poort) | leeg | hoofdstuk 8 |
| Tono mark (Hz) (Mark-toon) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter**: Beacon (Bakens; standaard aan), de knop **Tabella per banda…** (Tabel per band…: transverter, versterker, PTT-tijden en voorversterker van elke band), SDR op de MF van de radio en de transverter van de SDR: hoofdstuk 10.

**Filtri della radio** (Filters van de radio)

| Veld | Standaard | Wat het doet |
|---|---|---|
| Filtro per ogni modo (Filter voor elke modus) | aan | bij elke moduswissel neemt de radio het filter van die modus |
| CW, stretto / largo (Hz) (CW, smal / breed) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, smal / breed) | 250 / 500 | 200–3000, rond de tonen |
| SSB, stretto / largo (Hz) (SSB, smal / breed) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (CW-ontvangst)

| Veld | Standaard | Wat het doet |
|---|---|---|
| Decodificatore CW (CW-decoder) | aan | CW-tekst uit de audio-ingang |
| DeepCW | aan waar beschikbaar | grijs als het model of ONNX Runtime ontbreekt (Windows 7-pakket) |
| Numeri abbreviati (Afgekorte cijfers) | aan | in het ontvangen volgnummer N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (CW-filter van de radio) | 500 | breedte die geldt als de radio de zijne niet doorgeeft: de decoder zoekt daar en de waterval toont haar |
| Pitch CW (Hz) (CW-pitch) | 600 | CW-toon bij ontvangst, ingesteld op de radio |
| Nominativo dal decodificatore (Roepnaam uit de decoder) | aan | in S&P gaat de herkende roepnaam vanzelf in het lege veld; in RUN wordt hij alleen voorgesteld |
| Decodifica guidata da MASTER.SCP e call history (Begeleide decodering met MASTER.SCP en call history) | aan | roepnamen van de decoder en de skimmers (CW en RTTY) vergeleken met MASTER.SCP, call history, log en band map; onzekere met «?», ontvangen tekst nooit herschreven |
| Skimmer audio (banda passante del ricevitore) (Audioskimmer, doorlaatband van de ontvanger) | aan | decodeert alle CW binnen het filter van de radio tegelijk en zet ze in de band map (SKM) |
| Canali dello skimmer audio (Kanalen van de audioskimmer) | 8 | tegelijk gedecodeerde signalen (1–16) |
| SNR minimo dello skimmer audio (dB) (Minimale SNR van de audioskimmer, dB) | 10 | 4–30; lager = meer zwakke signalen maar meer fouten |

**Audio**: **Ingresso (dalla radio)** (Ingang (van de radio)) en **Uscita (verso la radio)** (Uitgang (naar de radio)), standaard de standaardgeluidskaarten. Dan de **riduzione del rumore in SSB** (ruisonderdrukking in SSB; RNNoise, standaard uit), de **Uscita per l'ascolto** (Uitgang om te luisteren: de koptelefoon of luidsprekers **van de pc**: de opgeschoonde audio is alleen daar te horen, niet via de radio; voor het terugluisteren moet je hem kiezen), de **Miscela** (Menging, 70 %) en de **Riserva audio** (Audiobuffer, 30 ms), de **Riascolto degli ultimi 30 secondi** (Laatste 30 seconden terugluisteren, standaard uit) en de **Registratore dei QSO** (QSO-recorder): hoofdstuk 9.

**Schermo** (Scherm): **Disegno software** (Softwarematig tekenen) bij zwart venster, flikkeren of vastlopers met oude videodrivers; geldt vanaf de volgende start.

**Amplificatore** (Eindtrap): Modello (Model), Porta COM dell'ampli (COM-poort van de eindtrap), Velocità (Snelheid; 0 = standaard van het model), Indirizzo IP (IP-adres; eindtrap via netwerk; leeg = COM-poort), Porta di rete (Netwerkpoort; 0 = standaard), Banda automatica (Automatische band, standaard aan), Pannello SPE Expert (SPE Expert-paneel, standaard aan).

**SO2R (dispositivo OTRSP)** (SO2R, OTRSP-apparaat): Dispositivo (Apparaat; standaard geen), Porta COM del dispositivo (COM-poort van het apparaat), Velocità (Snelheid; 9600), Cuffie (Hoofdtelefoon; standaard alleen de radio met de focus), Banda al dispositivo (Band naar het apparaat; uit) en de knop **Prova manuale…** (Handmatige test…). Details in hoofdstuk 10, «SO2R: OTRSP-apparaat».

**Antennerotors**: apart venster (**Instellingen › Antennerotors…**), met het tabblad Opties (automatisch draaien, waarschuwing buiten de bundel, verboden sectoren in rood) en vier tabbladen Rotor (hoofdstuk 10).

### Rete (Netwerk)

| Sectie | Velden |
|---|---|
| Cluster / RBN / skimmer | Cluster (lijst of eigen adres), Indirizzo tuo n. 1 e n. 2 (Eigen adres nr. 1 en nr. 2), Connetti all'avvio (Verbinden bij opstarten) |
| Band map | volgorde, vrije ruimtes met kleur en afstanden; Tieni gli spot scritti da persone (Door mensen geschreven spots bewaren; 30 minuten) en Tieni gli spot automatici (Automatische spots bewaren; 30 minuten), van 5 tot 240; afstand van de CQ vanaf 50 MHz, van een zwakke stem (3000 Hz) en van een zeer sterke (10000 Hz); Frequenza di chiamata (Aanroepfrequentie; waarschuwing, aan); Distanza per «Nascondi oltre… km» (Afstand voor «Verbergen voorbij… km»; 800) (hoofdstuk 11) |
| Altri programmi (Andere programma's) | Messaggi UDP come N1MM (UDP-berichten zoals N1MM), Destinazione (Bestemming) e RadioInfo subito oltre (Hz) (RadioInfo meteen boven (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (Van een andere pc; uit), Porta UDP (UDP-poort), Indirizzo multicast (Multicastadres) |
| Punteggio online (Online score) | Questo contest (Deze contest), Tutti i contest (Alle contests), Ogni (minuti) (Elke (minuten)), contestonlinescore.com met Nominativo e Password COSB (COSB-roepnaam en -wachtwoord), contestscope.com, contest.run met Utente e Password (Gebruiker en Wachtwoord), Altri server (Andere servers) met Utente e Password, Ultimo invio (Laatste verzending) en Invia ora (Nu versturen) |
| Aggiornamento automatico (Automatisch bijwerken) | Cerca da solo le versioni nuove (Zelf naar nieuwe versies zoeken); Versione nuova (Nieuwe versie; downloaden en installeren als ik het programma sluit); Questa installazione (Deze installatie): type, laatste controle en eventueel het commando om het met de hand te doen (hoofdstuk 2) |
| Backup (Back-up) | Cartella di copia (Kopieermap); Senza cartella (Zonder map; voorstellen als ik een nieuwe contest open); Log di una versione più nuova (Log van een nieuwere versie; waarschuwing, aan) |
| Club Log | Invia i QSO (QSO's versturen), Anche nei contest (Ook in contests), E-mail, Password (Wachtwoord), Nominativo del log (Roepnaam van het log), Chiave API (API-sleutel) |
| QRZ.com | Cerca i nominativi (Roepnamen opzoeken), Utente (Gebruiker), Password (Wachtwoord), Invia i QSO al logbook (QSO's naar het logbook versturen), Anche nei contest, Chiave API del logbook (API-sleutel van het logbook) |
| QLog | Invia i QSO a QLog (QSO's naar QLog sturen), Metodo (Methode: Database of UDP), File qlog.db (Bestand qlog.db) en Sfoglia (Bladeren), Copia di sicurezza (Reservekopie), Schemi più recenti (Nieuwere schema's), Indirizzo UDP di QLog (UDP-adres van QLog), Prova (Testen) |
| Multi-operatore (Multi-operator) | Collega più postazioni (Meerdere posities koppelen), Questa postazione (Deze positie), Nome (Naam), Indirizzo della principale (Adres van de hoofdpositie), Porta TCP (TCP-poort), Parola segreta (Geheim woord), PC di fiducia (Vertrouwde pc's), Regole di trasmissione (Zendregels), Trasmettitore (Zender); Rete caduta (Netwerk weggevallen; strook bovenaan, aan); TX VIETATO (TX VERBODEN; rood vak boven het log, aan); CQ automatico e QSO degli altri (Automatisch CQ en QSO's van anderen; aan) |

De betekenis staat in de hoofdstukken 11, 12 en 13.

### Macro e messaggi vocali (Macro's en spraakberichten)

Secties **Macro CW** (CW-macro's) en **Macro RTTY** (RTTY-macro's) (12 regels elk; in de RTTY-sectie ook **A capo automatico**, Automatische nieuwe regel) en **Fonia (SSB)** (Telefonie (SSB)), elk ook **in S&P** (optioneel: leeg = hetzelfde bericht als RUN): hoofdstukken 6 en 9. Met de rechtermuisknop op een F-knop wijzig je één enkel bericht.

### De menu's in het kort

| Menu | Items |
|---|---|
| File (Bestand) | Nieuwe contest, Log openen, Stationslog, Logmap openen; **Esporta** (Exporteren: Cabrillo, ADIF, EDI, CSV, QSL-etiketten, scoreoverzicht); **Importa** (Importeren: Cabrillo-, ADIF- of EDI-log, N1MM-definitie, N1MM-macro's); QSO's naar LoTW en QRZ versturen; Deze contest naar het stationslog kopiëren; Hele log naar Club Log versturen; Hele log naar QLog versturen; EDI-logs voorbereiden voor inzending; Cabrillo voorbereiden voor inzending; Welke categorie?; Reglementscontrole; Afsluiten (Alt+E); Statistieken en logcontrole |
| Modifica (Bewerken) | Laatste wijziging in het log ongedaan maken (Ctrl+Shift+Z); Geselecteerde of laatste QSO bewerken (Ctrl+Shift+S); Geselecteerde QSO verwijderen (Del); Geselecteerde QSO niet tellen / weer tellen (X-QSO); Vragen vóór het verwijderen ja/nee; Ingevoerde roepnaam in de wacht zetten (Alt+A); Notitie bij de huidige QSO (Alt+N); Ontvangen rapport wijzigen (Alt+V); Verzonden rapport wijzigen (Alt+Shift+V) |
| Visualizza (Beeld) | Multipliers per band en per mode (Ctrl+M); Activiteitsuren en pauzes (Ctrl+O); Verloop van de rate (Ctrl+R); Posities in het netwerk en berichten (Alt+J); Bericht aan de posities schrijven (Alt+G); Score (Alt+S); Band map tonen/verbergen (Ctrl+A); Panadapter (SDRplay / IC-7610); Log boven en spectrum onder; VHF-module openen; Ruisonderdrukking in SSB (Ctrl+Shift+N); Filter van de radio smal / breed (Ctrl+Shift+F); Kaart in VHF-contests ja/nee; Logregels (alle, laatste 5, 10, 15, 20); Indeling van de panelen; Lettertypen en grootte; **Tema** (Thema: de zes thema's van NBMODES plus Arancione, Verde en Rosso); Bandopeningen (uit de spots); Waar word ik gehoord (RBN) |
| Impostazioni (Instellingen) | Station; Gegevens en categorie van deze contest; Operators, ieder met zijn eigen roepnaam; Begeleide controle bij de eerste start ja/nee; Nieuwe opties na een update ja/nee; Banden van deze positie; Banden verbergen die deze positie niet gebruikt ja/nee; VHF-module vanzelf openen in VHF-contests ja/nee; Radio, keyer en audio; Antennerotors; Netwerk; Macro's en spraakberichten (met de knop voor de map `voce`); **Banche dati** (Databases: cty.dat en MASTER.SCP downloaden, de map `dati` openen, IOTA-lijst: downloadpagina en map, databases opnieuw laden) |
| Aiuto (Help) | Handleiding (Shift+F1; zoeken in de tekst Ctrl+F, volgende resultaat F3), Handleiding als PDF, Sneltoetsen (Alt+H); Begeleide controle van de instellingen; Nieuwe opties van deze versie; Banden van deze positie; Gewijzigde reglementen, Reglementen nu controleren; Programma-updates (Nu controleren, Nu installeren, Terug naar de vorige versie, automatische controle, installatie bij het sluiten, testversies); diagnosebestand; Info en credits; Gedetailleerd logboek |

## 16. Sneltoetsen

| Toets | Wat het doet |
|---|---|
| Enter | ESM of loggen in CT-stijl (hoofdstuk 5); na een klik in het log terug naar het roepnaamveld |
| Ctrl+Enter | logt ook als een veld de controle niet doorstaat; bij onvolledige uitwisseling vraagt het eerst (hoofdstuk 5) |
| Spatie, Tab | volgend veld, ook de rapporten; bij vrij invoeren scheidt spatie in het roepnaamveld de stukken |
| Shift+Tab | vorig veld |
| Alt+V / Alt+Shift+V | gaat naar het ontvangen / verzonden rapport, met het tweede cijfer al geselecteerd |
| Ins | zijn roepnaam + uitwisseling (in telefonie F5 + F2); met een leeg veld herhaalt het de uitwisseling van de laatste QSO |
| + (ook van het numerieke toetsenblok) | CT-stijl: F3 (TU) en loggen |
| F1–F12 | CW-/RTTY-macro's of spraakberichten |
| Esc | stopt het zenden (ook TUNE en de wachtrij van spraakberichten), waar de focus ook staat |
| Ctrl+F1 / Ctrl+F2 | volgende / vorige mode van de contest (zoals QARTest) |
| Alt+F1 / Alt+F2 | volgende / vorige band van de contest en van deze positie |
| Alt+F9 / Alt+F10 | CW-snelheid −2 / +2 WPM |
| Ctrl+T | tune (alleen in CW) |
| Ctrl+Home / Ctrl+End | eerste / laatste QSO van het log |
| Alt+E | sluit het programma af; tijdens de contest, tijdens het zenden of met een half ingevulde QSO vraagt het eerst om bevestiging (**Chiudi** (Sluiten) C, **Resta** (Blijven) R) |
| Ctrl+A | toont of verbergt de bandmap / cluster |
| Ctrl+O | activiteitsuren en pauzes (hoofdstuk 5) |
| Ctrl+B / Ctrl+Shift+B | draait de rotors van de band naar het station / stopt alle rotors |
| Ctrl+Shift+F | filter van de radio smal / breed in CW, RTTY en SSB (hoofdstuk 10) |
| Ctrl+Shift+N | ruisonderdrukking in SSB (RNNoise) aan / uit; alleen te horen via de koptelefoon die op de pc is aangesloten (hoofdstuk 9) |
| Alt+F3 | spot naar het cluster van de roepnaam in het veld; met een leeg veld van de laatste QSO met zijn eigen frequentie, als die minder dan 10 minuten oud is |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: de eigen roepnaam op de huidige frequentie (vraagt om bevestiging waar het programma weet dat het verboden is; controleer het in de andere contests zelf) |
| Alt+T | commando naar het cluster |
| Alt+N | notitie bij het lopende QSO (blijft in het log) |
| Ctrl+Shift+S | bewerkt het geselecteerde of het laatste QSO (verzonden volgnummer) |
| Alt+R / Alt+S / Alt+Z / Alt+M | brengt het paneel Punti (Punten) in beeld (rate, overzicht, zones, multipliers) |
| Ctrl+R | venster «Andamento del rate» (Verloop van de rate: QSO's per uur, beste 60/10 minuten, projectie, doel) |
| Ctrl+M | venster van de multipliers per band en per mode |
| Alt+W | wist de invoerregel |
| Alt+U | RUN / S&P |
| Ctrl+Q | keert terug naar de frequentie en de mode van de CQ, in RUN |
| Alt+A | in RUN zet het de ingevoerde roepnaam in de wacht en maakt het veld vrij; vanaf 50 MHz, als je hem al hebt geantwoord, zet het hem bij de af te maken QSO's |
| Alt+D | in een groep in de IAC, met **Copia dal log precedente** (Overnemen uit vorig log) open: het eerste station dat opnieuw gewerkt moet worden, gaat naar de velden (hoofdstuk 12) |
| Alt+O / Alt+P / Alt+X | met een melding van de VHF-module in beeld, op de eerste regel: Ga, Antwoorden, Verzetten, Opnieuw of In chat schrijven / 5 minuten wachten (alleen skeds) / sluiten |
| Alt+Y / Alt+Shift+Y | luistert de laatste 30 ontvangen seconden terug / slaat ze op in een bestand (hoofdstuk 9) |
| Alt+J, Alt+I | multi-operator: posities in het netwerk en berichten, opent en sluit (hoofdstuk 12) |
| Alt+G | multi-operator: schrijft een bericht aan alle posities of aan één ervan |
| Ctrl+Shift+Z | maakt de laatste wijziging in het log ongedaan |
| Ctrl+Z | QTC-sessie (WAE-contests): ontvangen, dan zenden, dan gesloten |
| Alt+Q | QTC-venster van de WAE: ontvangst, of verzenden van de serie van buiten Europa |
| Shift+Alt+Q | vraagt «QTC?» in CW of RTTY |
| Ctrl+K, Alt+K | in CW het CW-toetsenbord; in RTTY het paneel voor vrije tekst |
| Ctrl+↑ / Ctrl+↓ | vorige / volgende niet-dubbele, niet-onzekere en niet door filters verborgen spot (schakelt naar S&P; niet tijdens het zenden) |
| PgUp / PgDn | CW-snelheid ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotor naar het station |
| Alt+Shift+L | rotor, lange weg |
| Del (in het log) | verwijdert de geselecteerde QSO, na bevestiging |
| Alt+H | venster met sneltoetsen (ook **Aiuto › Tasti rapidi**, Help › Sneltoetsen) |

**Comandi nel campo nominativo** (Commando's in het roepnaamveld) (zoals in QARTest: intypen en bevestigen met Enter):

| Commando | Effect |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | wisselt van mode |
| BM | toont of verbergt de bandmap (= Ctrl+A) |
| RPT / NORPT | automatische CQ aan / uit: met RPT aan, in RUN, start F1 (of Enter met leeg veld) de CQ, die zichzelf herhaalt na een pauze van 3 s vanaf het einde van het bericht; hij stopt zodra je een roepnaam typt, als je van frequentie wisselt, met Esc, met een andere macro, bij overgang naar S&P, als het bericht niet uitgaat of met NORPT |
| RPTn | zoals RPT met een pauze van n seconden (bv. RPT5), die als instelling bewaard blijft |
| CWABBREV of CWA | afgekorte cijfers in het CW-volgnummer, elk commando gaat naar de volgende stap: geen → 0 = T → 0 = T en 9 = N |
| NOCWABBREV of NOCWA | CW-volgnummer met cijfers (599 blijft 5NN) |
| LEADINGZERO of LZ / NOLEADINGZERO of NOLZ | CW-volgnummer met of zonder voorloopnullen (001 / 1) |
| IMPORTCAB | importeert een Cabrillo-, ADIF- of EDI-log |
| RUN / MULT | deze pc is RUN (TX1) of MULT (TX2); met één pc geldt het voor de QSO's die volgen, als de categorie twee signalen heeft |
| OPON | wisselt de huidige operator (komt in de QSO's, ook in die van WSJT-X); als je een ander log opent, wordt het weer die van het station. In de IAC kiest het de operator van de groep, die zijn eigen roepnaam meebrengt |
| CLEARLOG | wist alle QSO's en QTC's van het log, nadat je CANCELLA hebt getypt ter bevestiging. Eerst maakt het een kopie naast het log (de laatste 5 blijven bewaard): als het kopiëren mislukt, wist het niets. Bij multi-operator alleen vanaf de hoofdpositie |
| SAVELOGX | kopie van het log in de hoofdmap van station X (alleen Windows), bv. SAVELOGE; als het niet lukt, zegt het dat |
| een getal | QSY: frequentie in kHz (of alleen de kHz binnen de huidige band) |

| Muis | Waar | Wat het doet |
|---|---|---|
| klik / rechtsklik | modusknop | volgende modus (op HF ook RTTY) / alle modi |
| rechtsklik | F-knop | opent de macro van die toets, in de serie die in gebruik is (RUN of S&P) |
| klik | band in de strook | QSY naar die band |
| klik / Ctrl+klik | status van de eindtrap | OPER/STBY / reset van de alarmen |
| rechtsklik | status van de eindtrap (SPE Expert) | paneel van de Expert |
| dubbelklik | logregel | bewerkt de QSO |
| klik / rechtsklik | station bij de QSO's «Da finire» (Af te maken) | zet frequentie, mode en velden terug / draait de antenne of verwijdert het |
| klik / rechtsklik | «↺ 30 s» in de balk onderaan | luistert de laatste 30 seconden terug / slaat ze op in een bestand |
| klik | roepnaam in Check partial | naar het roepnaamveld |
| klik | spot | QSY, mode van de spot, roepnaam, S&P; een tweede klik op een spot «UP 2» zet de split aan |
| klik | teken «CQ» in de bandmap | keert terug naar de CQ, zoals Ctrl+Q |
| klik / Shift+klik / rechtsklik | Testo ricevuto (Ontvangen tekst) | roepnaam / uitwisseling / letters ↔ cijfers |
| Ctrl+klik | roepnaam in Testo ricevuto (Ontvangen tekst; CW en RTTY) | in de wacht (hoofdstuk 5) |
| rechtsklik | ontvangen tekst in CW, of naast de woorden in RTTY | menu «Tekst wissen» |
| rechtsklik | bandmap | verwijdert de spot onder de muis, die van de band of alle; «… is van…» |
| rechtsklik | logregel | bewerkt de QSO |
| Ctrl+rechtsklik | logregel | menu van die QSO: bewerken, niet tellen, verwijderen, «… is van…», terugluisteren; en zichtbare regels |
| rechtsklik | leeg deel van het log | zichtbare regels; voor de geselecteerde QSO: bewerken, niet tellen, verwijderen, «… is van…», terugluisteren |
| klik op − en +, muiswiel | CW-snelheid naast TUNE | ±1 WPM |
| klik, scrollwiel | watervallen | hoofdstukken 7 en 8 |

## 17. Reglementen: maandelijkse controle en meegeleverde contests

### Meegeleverde contests

De definities zijn 435 JSON-bestanden in `data/contests/`; de volledige lijst, met Cabrillo-code, modi en status van de regels, staat in `docs/CONTEST.md`. Elke definitie komt uit het officiële reglement; die gemarkeerd als «da verificare» (te controleren, een stuk of vijftig) moeten vóór de wedstrijd met het reglement worden vergeleken. De lijsten met toegestane waarden (provincies, staten, secties, county's…) staan in `data/lists/`; in dezelfde map kun je de `.sec`-bestanden van N1MM en `.mlt`-bestanden van QARTest toevoegen.

### Maandelijkse controle

Eenmaal per maand, twee minuten na het opstarten en zonder te storen, downloadt het programma de officiële pagina's van de reglementen (301 contests hebben een adres) en vergelijkt ze met de vorige keer. De eerste controle legt alleen de beginsituatie vast.

- **Aiuto › Controlla adesso i regolamenti** (Help › Reglementen nu controleren): directe controle (enkele minuten).
- **Aiuto › Regolamenti cambiati…** (Help › Gewijzigde reglementen…): datum van de laatste controle en de contests waarvan de pagina is gewijzigd; een klik op een regel opent de officiële pagina. Controleer het reglement opnieuw en, indien nodig, punten en multipliers.

Als er gewijzigde reglementen zijn, meldt een bericht in de balk onderaan dat.

## 18. Problemen en diagnosebestanden

### Fouten

Een onverwachte fout sluit het programma niet af: het zenden stopt, de melding **Errore imprevisto** (Onverwachte fout) verschijnt met de reden, en je gaat verder.

De fouten worden geschreven naar `errori.log` in de map `diagnosi` van het profiel (**Aiuto › Apri cartella della diagnosi**, Help › Diagnosemap openen). Boven 2 MB wordt het bestand `errori.log.1` en wordt een nieuw bestand geopend.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Help › Diagnosebestand maken (om naar de ontwikkelaar te sturen)…) slaat een zip op waar je wilt, met:

- `sistema.txt`: versie, systeem, processors, AVX2, audio, DeepRTTY, DeepCW, contest, QSO's, databases, radio;
- `errori.log` (en `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: de instellingen zonder wachtwoorden, sleutels, e-mailadressen, gebruikers en adressen.

Er wordt niets automatisch verstuurd: de zip stuur je zelf op als je dat wilt.

### Gedetailleerd logboek

**Aiuto › Registro dettagliato › Acceso** (Help › Gedetailleerd logboek › Aan) schrijft in `dettaglio.log` (map `diagnosi`) wat het programma doet, met tijden en fouten. Het staat standaard uit: zet het aan, herhaal het probleem en maak het diagnosebestand. In hetzelfde menu kies je de onderwerpen (radio, audio, netwerk, panadapter, contest) en wis je het logboek.

Het onderwerp **Alle spots en de band map** schrijft elke regel van de cluster, de weggegooide spots met reden, de verplaatste stations, de SSB?-merktekens en de klikken. Dat zijn veel regels: zet het uit als je ze niet nodig hebt.

De tijden zijn in UTC en gelijke regels kort na elkaar worden geteld. Er blijven hoogstens 4 bestanden van 5 MB over. Wachtwoorden, sleutels en e-mailadressen worden verwijderd en de locator wordt ingekort tot 6 tekens; roepnamen en uitgezonden berichten blijven staan.

Opent het programma niet, start het dan met `--verboso`: het legt alles vast vanaf het eerste moment, alleen voor die keer. De VHF-module schrijft in `dettaglio-vhf.log`.

### Veelvoorkomende problemen

| Probleem | Wat te doen |
|---|---|
| «il PTT non è pronto» (de PTT is niet klaar) | de poort van de PTT is er niet of de radio antwoordt niet: controleer de kabel en **PTT** in Impostazioni › Radio (Instellingen › Radio). Bij het volgende bericht probeert het programma het opnieuw |
| «Hamlib non trovata» (Hamlib niet gevonden) | Windows: Hamlib zit in het pakket; Linux: installeer `libhamlib4`; macOS: Hamlib via Homebrew; of vul de **Cartella di Hamlib** (Hamlib-map) in |
| «La porta del CAT è aperta da Hamlib» (De CAT-poort is geopend door Hamlib) | zet **Porta condivisa (ponte interno)** (Gedeelde poort (interne brug)) aan om DTR/RTS op dezelfde poort te gebruiken |
| «CAT weggevallen», frequentie in het rood | de radio antwoordt niet: controleer kabel, voeding en poort. Het log gaat verder; bevestig de band bij de eerste QSO (hoofdstuk 10) |
| «PTT niet losgelaten: controleer de radio» | kijk of de radio nog aan het zenden is en zet hem zo nodig uit; Esc probeert het opnieuw. Vaak is het HF-instraling op de USB-kabel (hoofdstuk 10) |
| de seriële poort gaat niet open op Linux | voeg de gebruiker toe aan de groep `dialout` |
| RTTY in FSK zendt niet | controleer FSK-poort en -lijn, of kies AFSK |
| «WSJT-X non collegato» (WSJT-X niet verbonden) | poort 2237 wordt door een ander programma gebruikt: gebruik het multicastadres 224.0.0.1 |
| CW-decoder niet beschikbaar | de audio-ingang kan bezet zijn: het programma probeert het 5 keer opnieuw; controleer de audio-**Ingresso** (Ingang) |
| zwart venster, flikkeren, vastlopers | **Disegno software** (Softwarematig tekenen) in Radio, keyer e audio; of start met `--render=software` (of `--render=wgl` voor OpenGL) |
| de pc is traag met decoder C | de lichte modus start automatisch op pc's zonder AVX2 met 1–2 processors; de variabele `YA_DEEPRTTY=low` dwingt hem af, `full` schakelt hem uit |
| «Nessuna banca dati» (Geen database) | kopieer Master.dta, MASTER.SCP of call history naar de map `dati`, of download MASTER.SCP via het menu |
| «Cluster non collegato» (Cluster niet verbonden) | kies een node en zet **Connetti all'avvio** (Verbinden bij opstarten) aan; je roepnaam moet in Stazione (Station) staan |

### Testen zonder radio

De omgevingsvariabelen `YA_RTTY_WAV` en `YA_CW_WAV`, met het pad naar een WAV-bestand, dienen als audio van de radio, in real time en herhaald: ze zijn bedoeld om de RTTY- en CW-decoders zonder radio te testen.

## 19. Licentie en credits

YA-CONTEST is vrije software: GNU General Public License v3.0 of later (bestand `LICENSE`). Geen enkele garantie. Auteur: IC8TEM.

| Onderdeel | Credits |
|---|---|
| RTTY-engine | IonoTTY van OK2ZAW (GPL-3) |
| Decoder C | DeepRTTY van e04, uitgevoerd zoals in IonoSpotter |
| CW-decoder en -waterval | CWKey van IZ0JNY (GPL-3), mede ontwikkeld door IC8TEM; kleurenpalet uit IP-TRX-CTRL van IC8TEM |
| DeepCW | netwerk van e04 (deepcw-engine, MIT), port naar C# door IZ0JNY, met ONNX Runtime (MIT, Microsoft) |
| CAT en rotors | Hamlib (LGPL-2.1) |
| Rotors en CALL3 | ideeën en drivers uit YA-ROT van IC8TEM |
| Icom via netwerk | port van wfview (GPL-3), zelf gebaseerd op kappanhang (HA2NON, ES1AKOS, W6EL) |
| Scope van Kenwood en Yaesu | commandohandleidingen van Kenwood; formaten (alleen de gegevens) uit wfview en n1mm-scope-bridge van N0RC (GPL-3), Yaesu_ACC_Spectrum van MM5AGM (GPL-3), open890 en ts890-n1mm-spectrum van G4IVV (MIT) |
| Remote station IP-TRX-CTRL | protocol, versleuteling, koppelen, codec en Icom-scope overgenomen uit IP-TRX-CTRL van IC8TEM (AGPL-3.0, door de auteur in YA-CONTEST hergebruikt onder GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), naar libopus van Xiph.Org en anderen |
| Italab | uit PC Controller 1K van IC8TEM |
| Dank aan | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Audio | miniaudio |
| Ruisonderdrukking in SSB | RNNoise 0.1.1 van Jean-Marc Valin, Xiph.Org en Mozilla (BSD-3-Clause, bestand `RNNOISE-BSD.txt`) |
| Landen | cty.dat van AD1C (country-files.com) |
| CQ- en ITU-zones | HB9HIL/hamradio-zones-geojson (MIT) |
| Kaart van de statistieken | kusten en grenzen van Natural Earth (publiek domein); kaartstijl en call areas uit YA-PROP van IC8TEM (GPL-3), gebieden afgeleid van de website van Tim Makins EI8IC |
| Verzenden naar QLog | formaat van de database en van de UDP-berichten afgeleid uit de code van QLog van OK1MLG (GPL-3) |
| Interface | Avalonia (MIT); lettertypen Inter en Roboto Mono (SIL Open Font License) |
| Ideeën voor RTTY | MMTTY (AFC, ATC, waterval), 2Tone van G3YYD (raised cosine, mute van één toon, Repeat Match) |
| Spraakberichten | zoals WavPTT |
| VHF-module | ON4KST-chat en aircraft scatter uit NBMODES-IC8TEM (GPL-3, IC8TEM); formaat van het ON4KST-protocol uit KST4Contest van DO5AMF (GPL-3); UDP-formaat van AirScout van DL2ALF; banden uit de naam in de chat, idee en voorbeelden uit wtKST van DL2ALF en DL8AAU (GPL-3); terrein Copernicus DEM (DLR, Airbus, EU/ESA) |
| Inspiratie | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Contestregels | uit de officiële reglementen van de organisatoren |

**Aiuto › Informazioni e crediti** (Help › Info en credits) toont versie en credits in het programma.

## 20. VHF-module: ON4KST-chat en aircraft scatter

De VHF-module is een tweede programma, **YA-CONTEST-VHF**, bedoeld voor een tweede scherm tijdens VHF/UHF-contests. Hij wordt samen met YA-CONTEST geïnstalleerd (in het Startmenu: «YA-CONTEST VHF») maar start alleen als YA-CONTEST al draait: anders volgt een waarschuwing en sluit hij. Er kan er maar één tegelijk open zijn: als je hem nog eens opent, zegt een melding dat hij er al is. Zo blijft het hoofdprogramma licht. In VHF-contests die een van de banden van deze positie gebruiken, opent hij vanzelf, zonder het toetsenbord over te nemen, en hij sluit samen met het programma. In contests die ook HF-banden hebben, opent hij pas als de radio naar een van die banden vanaf 50 MHz gaat. Als je hem zelf sluit, komt hij niet terug tot je van contest wisselt. Je opent hem ook via **Visualizza › Apri il modulo VHF** (Beeld › VHF-module openen); het vanzelf openen zet je uit via **Impostazioni › Modulo VHF da solo nei contest VHF** (Instellingen › VHF-module vanzelf openen in VHF-contests).

> ℹ Opmerking: De verbinding tussen de twee programma's is lokaal (127.0.0.1, poort 12071). Ze wordt ingeschakeld in **Impostazioni › Rete… › Collegamento modulo VHF** (Instellingen › Netwerk… › Verbinding VHF-module) (standaard aan).

### Wat hij van YA-CONTEST overneemt

- je roepnaam en je locator, de contest en zijn banden;
- het log: wie je al gewerkt hebt en op welke banden;
- de band van de radio;
- de roepnaam die je in het veld typt: staat hij in de chat, dan wordt hij het gekozen station.

Vanuit de module kun je de gekozen roepnaam naar YA-CONTEST sturen (**Metti nel campo** (In het veld zetten), of dubbelklik op de gebruiker) en de rotor naar hem laten draaien (**Gira il rotore** (Rotor draaien)); bij skeds ook de frequentie en de mode (zie **Sked** hieronder). De locator komt binnen als voorgesteld, nog te bevestigen. Als er in de velden een volledige, niet gelogde QSO staat, waarschuwt het eerste commando en wordt het tweede uitgevoerd; tijdens het zenden wordt het commando niet uitgevoerd.

### Wizard van de VHF-module

**Procedura guidata** (Wizard), naast **Impostazioni…** (Instellingen…), stelt de module pagina voor pagina in: verbinding, chat, waarschuwingen, vliegtuigen, antenne, luisterronde, terrein en tropo, panadapter, optionele functies. Hij toont alleen de pagina's die nuttig zijn voor de banden van de contest en de aangesloten apparatuur; **Mostra tutto** (Alles tonen) toont ze allemaal.

- **Avanti** (Volgende) bevestigt de pagina en slaat haar op; **Salta** (Overslaan) laat haar zoals ze was.
- **Finisci dopo** (Later afmaken; of Esc) sluit af en houdt wat je hebt bevestigd; **Annulla** (Annuleren) zet alles terug zoals het was.
- **Prova la chat** (Chat testen) en **Prova le fonti** (Bronnen testen) starten alleen na een klik.
- De eerste keer stelt een regel bovenaan hem voor, nooit tijdens een contest: **Comincia** (Beginnen) opent hem, **Togli questa riga** (Deze regel verwijderen) haalt de regel voorgoed weg.

### ON4KST-chat

Je hebt een account op on4kst.org nodig (roepnaam en wachtwoord). Vul ze in bij de **Procedura guidata** (Wizard) of bij de **Impostazioni…** (Instellingen…) van de module; het wachtwoord gaat onversleuteld over de lijn, gebruik er dus een alleen voor de chat. De kamer wordt vanzelf gekozen op basis van de band (50/70 MHz, 144/432 MHz, microgolven…) of met de hand, en staat altijd in de statusbalk. Als je van band wisselt en er een andere nodig is, verschijnt **Passa a …** (Naar …): er wordt alleen gewisseld als je erop klikt.

- Links de berichten: in oranje die voor jou, in geel die van het gekozen station, in grijs die van jezelf.
- Rechts de gebruikers met locator, IARU-afstand in km, azimut, volgend aircraft-scattervenster (✈) en al gewerkte banden. In **groen** wie op de huidige band nog gewerkt moet worden, in **grijs** wie al gewerkt is; cursief wie afwezig is. **Nascondi già collegati** (Al gewerkte verbergen) haalt ze uit de lijst. Velen schrijven de banden in hun naam («Ronny 2m-9cm», «23/13/6/3», «SWL»): de module toont ze na een «+», en toont in **lichtblauw** wie alleen andere banden opgeeft. Boven de lijst kies je de volgorde (roepnaam, azimut, afstand), de maximale afstand in km, **Nascondi assenti** (Afwezigen verbergen) en **Solo questa banda** (Alleen deze band); wie geen banden opgeeft, blijft altijd in de lijst.
- **Enter** verstuurt het bericht; met **Diretto a …** (Rechtstreeks aan …) aan wordt het een «/cq ROEPNAAM …» alleen voor het station dat ernaast staat. Die roepnaam wijzig je zelf door een station te kiezen; terwijl je typt verandert hij niet vanzelf, ook niet als je in YA-CONTEST een andere roepnaam in het veld zet.
- De **knoppen met kant-en-klare berichten** (Sked nu, Ik roep je, Wacht, Bedankt…) zetten de tekst op de regel: je leest hem na en verstuurt hem zelf. Je wijzigt ze in **Impostazioni…** (Instellingen…), één per regel, «opschrift | tekst», hoogstens 12; in de tekst kun je `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` en `{TIME+10}` gebruiken. Lege lijst = geen knoppen.
- In een contest zegt een waarschuwing het als in het bericht de gegevens van de QSO staan (rapport met nummer of locator), omdat veel reglementen verbieden die via de chat door te geven; om het te versturen is een tweede Enter nodig.
- Als je oude berichten aan het lezen bent, verschuift de lijst niet: **↓ N nuovi** (↓ N nieuwe) brengt je naar het einde.
- Als iemand je schrijft, of de chat wegvalt, verschijnt er ook in YA-CONTEST een gele strook: **Rispondi** (Antwoorden; Alt+O) zet het antwoord klaar. Staat er in het vak al een bericht voor een ander station, dan blijft dat staan en zegt de module het: verstuur of wis het, en antwoord dan.

> ⚠ Let op: De module schrijft nooit uit zichzelf in de chat: elk bericht komt van jou.

### Sked

Onder de gebruikers staat het paneel **Sked**. De module leest de berichten tussen jou en een ander station (direct, of openbaar met jouw roepnaam) en herkent skedvoorstellen met frequentie en tijd, bijvoorbeeld «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Ze begrijpt de woorden van skeds (voorstellen, bevestigingen, «bedankt voor de QSO», afzeggingen, «over 5 minuten», «nu») in het Engels, Italiaans, Duits (ook Zwitsers, Oostenrijks en Luxemburgs), Frans (ook Belgisch), Nederlands/Vlaams, Deens, Zweeds, Noors, IJslands, Fins, Ests, Lets, Litouws, Pools, Tsjechisch, Slowaaks, Sloveens, Kroatisch, Servisch, Bosnisch, Montenegrijns, Macedonisch, Bulgaars, Russisch, Oekraïens, Wit-Russisch, Roemeens, Hongaars, Albanees, Grieks, Turks, Spaans, Catalaans, Galicisch, Baskisch, Portugees, Maltees, Iers, Welsh, Georgisch en Armeens (ook in Latijnse letters en zonder accenten geschreven). Voor elke sked: UTC-tijd, roepnaam, locator (uit het bericht of uit de gebruikerslijst), frequentie, band, mode en status.

| Status | Wanneer |
|---|---|
| proposto (voorgesteld) | een van de twee stations heeft frequentie en tijd voorgesteld |
| confermato (bevestigd) | er is een «ok», «cfm», «rr», «va bene»… binnengekomen (ook in hetzelfde bericht als het voorstel) |
| fatto (gedaan) | de QSO met dat station op die band staat in het log van YA-CONTEST, of in de chat is «tnx qso» binnengekomen |
| scaduto (verlopen) | er zijn 15 minuten verstreken na de afgesproken tijd zonder QSO |
| annullato (geannuleerd) | een van de twee heeft in de chat afgezien van de sked |

- Drie minuten ervoor (te wijzigen in **Impostazioni…** (Instellingen…)) en op de tijd zelf verschijnt een gele strook, hier en in YA-CONTEST, die blijft staan tot je reageert: **Vai** (Ga; Alt+O), **Aspetta** (Wacht) 2, 5 (Alt+P) of 10 minuten, of ✕ (Alt+X). De regel van de sked wordt **oranje**, en op de tijd twee minuten lang **paars**. Met **Suono** (Geluid) hoor je ook het waarschuwingsgeluid van het systeem.
- De melding komt bij bevestigde skeds en bij voorstellen van anderen, niet bij je eigen uitnodigingen zonder antwoord: die blijven geel en verdwijnen 5 minuten na de tijd.
- Er verschijnt ook een melding als twee skeds minder dan 5 minuten uit elkaar liggen, of als de QSO er na 5 minuten niet is: **Sposta …** (… verzetten) en **Riprova…** (Opnieuw…) zetten het bericht klaar, jij verstuurt het.
- **Vai** (Ga) (of dubbelklik op de regel, of Enter): YA-CONTEST gaat naar de frequentie van de sked (de echte: het programma houdt rekening met de transverter), zet de mode, de roepnaam en de locator in het veld en draait, met **Gira il rotore** (Rotor draaien) aan en een geconfigureerde rotor, de antenne naar het station. **Shift+klik** op Vai (of het menu-item met de rechtermuisknop) draait via het lange pad. Tijdens het zenden doet **Vai** niets en blijft de melding staan.
- **Nuovo…** (Nieuw…), **Modifica…** (Bewerken…) en **Elimina** (Verwijderen) (of de Del-toets) zijn voor skeds die mondeling, per telefoon of in een andere chat zijn afgesproken. Met de rechtermuisknop kun je ook de status wijzigen.
- Skeds worden per sessie opgeslagen, in de map `sked` van het profiel: als je hetzelfde log opnieuw opent, vind je de lijst terug.

> ℹ Opmerking: De herkenning is voorzichtig: een bericht zonder frequentie binnen de banden van de contest, of zonder tijd of skedwoord (sked, QRV, pse, try, ok…), maakt niets aan. Als er een sked ontbreekt, voeg hem dan toe met **Nuovo…** (Nieuw…).

### Aircraft scatter

Na het kiezen van een station zoekt de module de vliegtuigen die in de komende 15 minuten boven de radiohorizon van beide stations langs het pad vliegen (corridor van 25 km). Voor elk toont hij begin, duur, vlucht, vliegniveau, afstand tot het pad en de elevatie gezien vanaf jou en vanaf de DX. In paars de vensters die nu open zijn, in rood die binnen 3 minuten opengaan. **Testo AS in chat** (AS-tekst in de chat) maakt een bericht klaar met de tijd van de sterkste reflectie tussen 2 en 15 minuten, om na te lezen en te versturen; de regel **Da proporre** (Voor te stellen) zegt welk vliegtuig en hoe laat.

**Melding van de reflectie.** Eén minuut voor de sterkste reflectie richting het gekozen station verschijnt een melding, zonder geluid: **Scrivi in chat…** (In chat schrijven…; Alt+O) zet het bericht klaar. Antenne en radio bewegen niet. Uitzetten doe je in **Impostazioni…** (Instellingen…), sectie **Avvisi** (Waarschuwingen).

**Zona forte** zegt hoeveel seconden het vliegtuig heel dicht bij de lijn tussen de twee stations vliegt, waar de reflectie veel sterker is: halverwege een traject van 650 km is dat ongeveer 5 km aan elke kant op 144 MHz en 1,7 km op 432 MHz. **Riflessi laterali (beta)**, aan te zetten in de instellingen, helpt als een berg de directe lijn afsluit: het toont vliegtuigen naast de lijn die beide stations zien. Jullie moeten allebei op het vliegtuig richten, niet op het andere station; een klik op de regel draait je antenne. Het verlies heeft twee schattingen, een optimistische en een voorzichtige, omdat metingen nog ontbreken. Bergen tellen alleen mee met het Copernicus-terrein; met AirScout actief verschijnt de lijst niet.

**Rain scatter en FM.** Op de microgolven, wanneer het signaal via regen weerkaatst, komt spraak in SSB vaak vervormd binnen: in FM is die meestal beter te verstaan. Het reglement van IARU Regio 1 staat CW, SSB en FM toe; andere contests beperken FM tot bepaalde banden, en het programma waarschuwt alleen waar FM niet is toegestaan (in de Contest Romagna mag het vanaf 10 GHz). Het rapport van een gereflecteerd signaal kun je afsluiten met «s», bijvoorbeeld 59s; met «a» als het via aurora binnenkomt.

De bronnen van de vliegtuigen, in deze volgorde geprobeerd:

| Bron | Wat nodig is |
|---|---|
| VRS-server (Virtual Radar Server) | adres, gebruiker en wachtwoord; **Importa il file .feed di AirScout** (.feed-bestand van AirScout importeren) leest ze uit het bestand dat je al met AirScout gebruikt |
| airplanes.live | een API-sleutel (de abonnementen zijn tegenwoordig betaald) |
| adsb.fi | niets: open data, alleen voor persoonlijk gebruik |
| OpenSky | client_id en client_secret van je account; de verzoeken verbruiken dagelijkse credits |

De inloggegevens blijven in het bestand `modulo-vhf.json` van je profiel, op deze computer: ze komen niet in logs of in diagnosebestanden terecht.

### AirScout

Als je AirScout van DL2ALF gebruikt, schakel dan de server ervan in bij de opties van AirScout (UDP, poort 9872): de module vraagt het pad naar het gekozen station op en toont de dichtstbijzijnde vliegtuigen met hun «potentieel» (100 = nu bruikbaar, 50 = kan het worden). **Mostra in AirScout** (Tonen in AirScout) opent het pad op de kaart ervan. Als AirScout 30 seconden niet antwoordt, gebruikt de module de interne berekening.

### Terrein (Copernicus)

Zonder AirScout kan de module ook het optische zicht over het terrein controleren, dat van jou en van de DX naar het vliegtuig, met het digitale model Copernicus (GLO-90, ongeveer 90 m; GLO-30 op verzoek). De tegels worden alleen gedownload als je **Scarica il terreno Copernicus** (Copernicus-terrein downloaden) inschakelt, en alleen langs het pad; ze blijven in de map `dem` van het profiel. In het geheugen neemt het terrein hoogstens 300 MB in. In **Impostazioni…** (Instellingen…), bij **Terreno sul disco** (Terrein op schijf), lees je hoeveel ruimte het inneemt en verwijder je het met **Svuota** (Legen; de eerste klik vraagt om bevestiging); de benodigde gebieden worden opnieuw gedownload. De hoogte van je antenne vul je in bij de **Procedura guidata** (Wizard) of bij de **Impostazioni…** (Instellingen…), waar ook de k-factor staat (standaard 4/3).

> ℹ Opmerking: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### VHF-hulpmiddelen: Tropo, In de bundel, Multiband, MS / EME

Onderaan, naast het tabblad **Aircraft scatter**, staan vijf tabbladen met hulp voor de contest. De instellingen staan onderaan in **Impostazioni…** (Instellingen…) van de module, in het deel «Strumenti VHF» (VHF-hulpmiddelen). Het eerste, **Richten**, zegt waarheen het loont de antenne te draaien: het telt in elke richting de kilometers van de nog te werken stations op (ON4KST-chat, cluster, skeds van de komende 10 minuten en, met weinig gewicht, de locatordatabases) en laat pas beluisterde richtingen zakken. **Draaien**, of een klik op de roos, brengt de antenne daarheen. De **Luisterronde** gaat van de ene richting naar de andere met de tijden die u typt (azimut/seconden, bv. `325/60, 0/60`), met die overgenomen **Van beste richtingen** of **Van de drukste subvakken**: ze wacht zolang u zendt of er een roepnaam in het veld staat, en pauzeert als u de antenne op een andere manier draait. Etappes in verboden sectoren worden overgeslagen. Terwijl u CQ roept, beweegt de antenne niet vanzelf, ook niet in de pauzes, en de ronde gaat een minuut na de laatste CQ verder. Met **Ook draaien terwijl ik CQ roep, om de N CQ's** (standaard uit, N = 3) roept het programma N keer CQ per richting, luistert het de hele pauze na de laatste en draait het dan; de automatische CQ wacht tot de antenne er is, hoogstens anderhalve minuut. Als u zelf op F1 drukt, gaat de CQ meteen uit. Naast elke etappe staan de stad en de subvakken van 6 tekens met de meeste stations in die richting (bv. «Roma JN61FU 23, JN61GV 23»), geteld in de database van de IARU-robot (iaru.oevsv.at) binnen 750 km van u; de afstand wijzigt u in **Subvakken binnen km**. **Alle subvakken** opent de volledige lijst, vak voor vak en voor alle landen: een klik draait de antenne daarheen. Daaronder staan de stappen van **±1, ±2, ±5 en ±10** graden, **vrij draaien** in beide richtingen en **STOP**. Met **Rekening houden met de tropo-verwachting** tellen stations verder dan 200 km zwaarder mee waar de tropo open is. Geldt vanaf 144 MHz; op 50 en 70 MHz met een eigen vakje; op HF staat het uit. Zonder rotor blijft het een geheugensteun om met de hand te draaien.

**Tropo** — voorspelling van de troposferische propagatie voor de komende 72 uur, berekend met de engine van **LIVETROPOVHF** van IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): de kaarten van de tropo-index van William Hepburn (dxinfocentre.com) en van F5LEN (tropo.f5len.org) worden kleur voor kleur gelezen en bemonsterd langs de grootcirkel van jouw locator naar de belangrijkste landen (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Noord-Afrika…). In het vakje naast **Vernieuwen** kies je de bron: de twee kaarten of slechts één, of **eigen (GFS)**, de standaardkeuze: de «Eigen» verwachting van LIVETROPOVHF die de module berekent uit de profielen van het GFS-model (NOAA). Ze dekt ongeveer 1000 km rond je vak van 4 tekens, om de 3 uur voor 3 dagen, met dezelfde index van 0 tot 10, voor 144 MHz. Ze downloadt ongeveer 1,5 MB in anderhalve minuut, als het downloaden aanstaat, bij elke nieuwe modelrun (vier per dag); als NOAA niet reageert, probeert ze Open-Meteo. Dunne ducts vlak bij de grond kunnen haar ontgaan.

- De tabel heeft een rij per richting (azimut en afstand) en een kolom per 6 uur; het getal is de gemiddelde index over het pad, met de kleuren van de legenda van Hepburn. «Fino a» (Tot) is de afstand tot waar het gemiddelde 3 of hoger blijft.
- De roos links toont dezelfde richtingen op het uur gekozen in **Ora** (Uur): de gekleurde straal reikt tot waar het kanaal open blijft.
- Bovenaan de beste verwachte opening, met de azimut waarnaar je de antenne draait en de banden om te proberen (index 2–4: 144; 4–6: ook 432; 6–8: ook 1296; vanaf 8: duct, ook de microgolven), beperkt tot de banden van de contest.
- Klik op een rij (of op de straal): details en **Gira il rotore** (Rotor draaien) naar die richting.
- De kaarten worden gedownload zoals LIVETROPOVHF doet (dezelfde pagina's, dezelfde bestanden, elke 6 uur) en bewaard in de map `tropo` van het profiel: als je de module binnen 6 uur opnieuw opent, worden ze niet opnieuw gedownload. Als de verbinding halverwege wegvalt, blijven voor de ontbrekende uren de vorige kaarten staan en wordt het na een uur opnieuw geprobeerd. Als je de map van een geïnstalleerd **LIVETROPOVHF** opgeeft en daar recente kaarten staan (map `Dati`), gebruikt de module die zonder iets te downloaden; **Apri LIVETROPOVHF** (LIVETROPOVHF openen) start het programma voor de volledige kaart en de spots in realtime.

**Mappa tropo** (Tropokaart), de knop bovenaan in de module, opent een venster met de verwachting die YA-CONTEST berekent uit de gegevens van het weermodel GFS. De kleuren lopen van zwak tot zeer sterk: met de pijlen bekijk je de komende 24 uur, met de knoppen bovenaan wissel je van band. Het venster neemt het toetsenbord niet weg van het QSO-veld en je zet het neer waar je wilt.

Zodra de kaart opent, zoekt de module vanzelf naar ducts, dat wil zeggen de luchtlagen die het signaal ver dragen. Groene lijn naar een land: waarschijnlijke duct; oranje: mogelijke duct; paarse stippellijn: onvoldoende gegevens; dunne grijze lijn: geen duct. Een groene of oranje stippellijn betekent dat de duct later komt, op de uren die onder het land staan. Met een klik op een land lees je onderaan tussen welke hoogten de duct ligt, of je antenne erin zit, op welke uren (UTC) en op welke banden. **Gira a…** (Draaien naar…) draait de antenne; vanzelf beweegt ze nooit.

De eerste keer duurt het downloaden van de gegevens ongeveer twee minuten, en je kunt het annuleren; daarna hoogstens één keer per 6 uur. In **Impostazioni…** (Instellingen…), in het deel «Strumenti VHF» (VHF-hulpmiddelen), zet je de knop, het automatisch zoeken of het downloaden uit, en vul je de terreinhoogte in: als die leeg is, geldt die van het al gedownloade terrein of, als dat ontbreekt, die van het model, die bij kusten en bergen ver van de werkelijkheid kan liggen. De cellen zijn ongeveer 100 km groot: de verwachting zegt waar je het kunt proberen, ze garandeert de verbinding niet.

> ℹ Opmerking: De index is een modelvoorspelling: bevestig altijd met de bakens en met de spots van het cluster.

**In de bundel** — wie er nu binnen de lob van de antenne zit. De azimut komt van de rotor van YA-CONTEST (met **Segui il rotore** (Rotor volgen)); zonder rotor kies je hem met de hand. De bundelbreedte per band stel je in bij **Impostazioni…** (Instellingen…) (standaard 30° op 144, 20° op 432, 12° op 1296). Zolang de module open is, geldt ze ook voor de waarschuwing «buiten de bundel» van YA-CONTEST.

- Bronnen: gebruikers van de ON4KST-chat (vet), clusterspots vanaf 50 MHz met locator (uit het commentaar of uit de databases), locatordatabases (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, uit dezelfde mappen als YA-CONTEST).
- In grijs wie je al gewerkt hebt op de huidige band, in oranje met ★ de nieuwe vakken; onderaan de lijst van nieuwe vakken in die richting. Volgorde op punten (eerst de nieuwe) of op afstand.
- Een klik op een rij zet roepnaam en locator in het veld van YA-CONTEST.

**Multiband** — na elke QSO verschijnen de hogere banden van de contest met dat station: al gedaan of nog te doen, waar het actief blijkt (ON4KST-chat nu, EME/GHz-database, logs van eerdere contests in de logmap) en de punten (IARU-km). Klik op een band om het bericht voor te bereiden (standaard «QSY 432.200?», aanpasbaar). **Invia in chat e crea gli sked** (In chat versturen en skeds maken) stuurt het privé in de ON4KST-chat en voegt aan de Sked-lijst een item toe voor elke nog te doen band (de eerste over 3 minuten, daarna elke 3); **Solo sked** (Alleen sked) schrijft niet in de chat. De banden die het station in zijn chatnaam opgeeft, zijn gemarkeerd met «dichiarata in chat» (opgegeven in de chat).

**MS / EME** — schrijf de locator van het tegenstation (of kies een station in de chat).

- Links de volgende maxima van de belangrijkste meteorenzwermen (Quadrantiden, Lyriden, Eta Aquariden, Arietiden en Zeta Perseiden overdag, Zuidelijke Delta Aquariden, Perseiden, Draconiden, Orioniden, Leoniden, Geminiden, Ursiden), met de datum elk jaar berekend uit de zonnelengte en de ZHR uit de kalender van de IMO (International Meteor Organization). Klik op een zwerm om hem te kiezen.
- In het midden, uur per uur, de positie van de radiant gezien vanaf het middelpunt van de verbinding en een schatting van de opbrengst (in geel de beste uren): de radiant moet boven de horizon staan, liefst op middelhoogte en opzij van het pad. De kant zegt naar welke kant je de antenne een paar graden verplaatst.
- Rechts de Maan (azimut en elevatie bij jou en bij het tegenstation) en de EME-vensters van de komende 48 uur, dat wil zeggen wanneer de Maan boven de minimale elevatie (standaard 5°) staat bij beide stations. De positie van de Maan komt van LIVETROPOVHF (nauwkeurigheid van ongeveer 0,3°). Bovenaan staan ook de Doppler van uw eigen echo en die met het tegenstation, en **Maan volgen**, waarmee de rotor van YA-CONTEST de Maan volgt (hoofdstuk 10, «Rotors»).

### Panadapter in de VHF-module

Het tabblad **Panadapter** (onderaan, naast **Aircraft scatter**) toont dezelfde panadapter als YA-CONTEST — spectrum, waterval, zoom, vaste schaal, kleuren, labels van cluster, ON4KST-chat (in paars) en skimmer — maar op het tweede scherm, samen met de chat. **Stacca in una finestra** (Losmaken in een venster) zet hem in een apart venster; als je dat sluit, keert hij terug in het tabblad.

- **Eén programma tegelijk gebruikt de SDR.** **Apri il panadapter** (Panadapter openen) vraagt de SDR aan YA-CONTEST: daar sluit de panadapter (en de CW-ontvangst van de SDR) en de SDR opent in de module. Als je de panadapter in YA-CONTEST opnieuw opent, sluit de module de zijne en gaat de SDR terug naar het hoofdprogramma; als je de module sluit, komt de SDR vrij. Om de SDR altijd in het hoofdprogramma te houden, haal je het vinkje weg bij **Panadapter nel modulo VHF** (Panadapter in de VHF-module) in **Impostazioni › Radio, keyer e audio… › Panadapter** (Instellingen › Radio, keyer en audio… › Panadapter): de module krijgt een nee met de reden.
- **Bron en instellingen** (SDRplay, IC-7610, TCI of ExtIO, versterkingen, transverter, IF-uitgang van de radio, verschuiving en inversie van de IC-7610, kanalen en drempel van de skimmer) blijven die van YA-CONTEST: de module krijgt ze via de verbinding. Vanuit de module kies je alleen snelheid van de waterval, middeling, kleuren, schaal, spots en skimmer.
- **De klikken voert YA-CONTEST uit**: klik = QSY, rechtermuisknop = split (TX op de aangeklikte frequentie; rechtermuisknop op de rode lijn = split uit), klik op een label = QSY en roepnaam in het veld zoals in de band map. Dezelfde regels als in het hoofdprogramma gelden: geen zenden in de bakensegmenten, geen opdrachten tijdens het zenden.
- **CW- en RTTY-skimmers**: draaien in de module op de I/Q die de module ontvangt, elk met een eigen vak; de roepnamen gaan naar de band map van YA-CONTEST (SKM, bakens in amber) en komen als labels terug op de panadapter.

**IC-7610 boven 50 MHz.** De IC-7610 ontvangt tot 60 MHz (HF en 6 m). Vanaf 4 m (70, 144, 432 MHz…) is de transverter van de radio nodig (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Instellingen › Radio, keyer en audio… › Transverter › Tabel per band…)): de schaal toont dan de echte frequentie (IF + oscillator) en de klikken gaan terug naar de IF. Als de transverter ontbreekt, of zijn oscillator de band niet binnen het bereik van de radio brengt, verschijnt in plaats van de schaal de melding «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 boven 50 MHz: transverter nodig voor de band …) met de knop **Apri le impostazioni…** (Instellingen openen…) (opent het tabblad Transverter in YA-CONTEST); de skimmer stopt zolang de schaal niet echt is. Dezelfde regel geldt in de panadapter van YA-CONTEST.
