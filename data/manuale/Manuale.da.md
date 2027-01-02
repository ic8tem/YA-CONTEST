# YA-CONTEST - Brugermanual

## 1. Hvad er YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") er en logger til HF- og VHF-contests for radioamatører, skrevet af IC8TEM. Den kører på Windows (fra Windows 7 SP1 til Windows 11), Linux og macOS, i C# med .NET 8 og Avalonia. Det er fri software: GNU General Public License v3.0 eller senere.

Programmet har **ét enkelt vindue**, som tilpasser sig skærmen: fra en bærbar med 1024×768 til en skærm på 1920×1080 og større. I vinduet finder du loggen, kaldesignalfeltet med udvekslingen, makroerne F1–F12, check partial, pointtallet, clusteret, kortet, den modtagne RTTY- og CW-tekst med vandfaldet og QTC-panelet i WAE.

Hvad den gør, kort fortalt:

| Del | Indhold |
|---|---|
| Contests | 435 contestdefinitioner i `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE med QTC, RTTY-contests, VHF IARU og ARI, QSO-parties…); UDC-definitioner fra N1MM kan også importeres |
| Pointtal | i realtid: dobbelte forbindelser, multiplikatorer, kaldesignalets status på hvert bånd, afstande og azimut, rate, ODX |
| Indtastning | Enter ESM som N1MM eller i CT/QARTest-stil, check partial (Master.dta, MASTER.SCP), N+1, call history, lokatorer, kontrol af udvekslingen før logning |
| Radio | CAT med Hamlib (COM/USB-port med intern bro, eller rigctld), netværksradioer fra Icom og Kenwood TS-890/TS-990 med LAN-lyd, PTT, TUNE |
| CW | WinKeyer, DTR/RTS-linjer, lydtone eller CW via CAT; CW-dekoder med vandret vandfald og DeepCW; CW-tastatur |
| RTTY | modtagelse med IonoTTY-motoren (dekoder A, B og C = DeepRTTY), lodret vandfald som MMTTY, AFC, ATC, mute af én tone, Repeat Match; sending i AFSK eller FSK |
| SSB | WAV-talebeskeder behandlet som i WavPTT (lydstyrke, filter, kompressor), tale sammensat bogstav for bogstav, TCI |
| Tilbehør | forstærkere (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotorer (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Netværk | telnet-cluster med skimmer, UDP som N1MM, WSJT-X/JTDX/MSHV, online pointtal, Club Log, QRZ.com, multi-operatør med interlock |
| Eksport | Cabrillo 3, ADIF, EDI (én fil pr. bånd), CSV, QSL-etiketter, oversigt; import af Cabrillo, ADIF og EDI |
| Logsikkerhed | hver QSO skrives straks til disken, fortryd, sikkerhedskopi i en mappe |

**Vigtigste krediteringer.** RTTY-motor: IonoTTY af OK2ZAW (GPL-3). Dekoder C: DeepRTTY af e04. CW-dekoder: CWKey af IZ0JNY (GPL-3), udviklet sammen med IC8TEM; DeepCW af e04 (MIT) med ONNX Runtime. CAT og rotorer: Hamlib (LGPL). Rotorprotokoller og CALL3 fra YA-ROT af IC8TEM. Icom via netværk: portering fra wfview. Lande: cty.dat af AD1C. Grænser for CQ- og ITU-zoner: HB9HIL (MIT). Brugerflade: Avalonia; skrifttyper Inter og Roboto Mono. Inspiration: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). Den komplette liste findes i kapitel 19.

> ⚠ Advarsel: De contestregler, der i contestlisten er markeret «da verificare» (skal kontrolleres), skal sammenlignes med det officielle reglement før konkurrencen.

## 2. Installation og første start

### Pakker

Det er ikke nødvendigt at installere .NET: hver pakke indeholder allerede alt.

| Pakke | System | Bemærkninger |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bit | Hamlib medfølger, med DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bit | installationsprogram for samme pakke |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bit | Hamlib medfølger, med DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib medfølger, med DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 og senere, 32 bit | .NET 6, Hamlib medfølger, **uden DeepCW**. Internetforbindelserne bruger TLS 1.2: ikke afprøvet på Windows 7 |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 og senere | installationsprogram for samme pakke. Internetforbindelserne bruger TLS 1.2: ikke afprøvet på Windows 7 |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 og senere, 64 bit | .NET 6, Hamlib medfølger, **uden DeepCW**. Internetforbindelserne bruger TLS 1.2: ikke afprøvet på Windows 7 |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bit | Hamlib fra pakken `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib fra pakken `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib fra pakken `libhamlib4`, **uden DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **uden DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib fra Homebrew; appen er ikke signeret |

Pakkerne ligger på projektets side *Releases* på GitHub.

**Windows.** Med zip-filen: pak mappen ud og start `YA-CONTEST.exe`. Med installationsprogrammet: følg siderne (italiensk, engelsk eller spansk); du kan vælge et ikon på skrivebordet. Installationsprogrammet beder om administratorrettigheder eller om at installere kun for dig.

**Advarsel fra Windows ved den første installation.** YA-CONTEST til Windows har ikke den betalte digitale signatur. Første gang kan Windows vise «Windows beskyttede din pc» med «Ukendt udgiver». Hent kun programmet fra den officielle side, `https://github.com/ic8tem/YA-CONTEST/releases`. Har du hentet det derfra, så tryk på **Flere oplysninger** og derefter på **Kør alligevel**. For at være sikker på, at filen er den offentliggjorte, skal du åbne Kommandoprompt i filens mappe og skrive `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: tallet skal være det samme som det, der står ved siden af filens navn i `SHA256SUMS.txt`, på den samme side. Er det forskelligt, så åbn ikke filen, og hent den igen.

**Linux.** Pak ud og start `./YA-CONTEST`. Til radioen kræves pakken `libhamlib4`; til de serielle porte skal din bruger være med i gruppen `dialout`.

**macOS.** Pak ud; appen er ikke signeret, så systemet beder om bekræftelse første gang den åbnes. Hamlib installeres med Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Datamapper

Indstillinger, logs og databaser ligger ikke i programmappen, men i profilmappen:

| System | Profilmappe |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux og macOS | `~/.config/YA-CONTEST` |
| Bærbar version | `profilo` inde i programmappen |

I profilmappen:

| Fil eller mappe | Indhold |
|---|---|
| `impostazioni.json` | alle indstillinger |
| `impostazioni.buona.json` | kopi af indstillingerne, lavet ved den seneste vellykkede start: den bruges automatisk, hvis filen bliver beskadiget |
| `impostazioni.illeggibile-DATA.json` | den beskadigede fil, lagt til side |
| `edi-scritti.json` | bruges til at genkende de EDI-filer, der er ændret i hånden |
| `log` | logfilerne (`.yalog`) og dagens dekodede tekst (`decodifica_AAAAMMGG.txt`) |
| `dati` | databaser: Master.dta, MASTER.SCP, call history, CALL3, VHF-filer |
| `voce` | indspillede bogstaver og cifre til den sammensatte tale |
| `WAV` | filerne med talebeskeder |
| `contest` | importerede contestdefinitioner (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | downloadet cty.dat (har forrang for programmets egen) |
| `regolamenti.json` | resultat af den seneste kontrol af reglementerne |
| `eccezioni-nominativi.txt` | de lande, du selv har givet kaldesignalerne («… è di…» (… er fra…), kapitel 5) |

**Bærbar version.** I pakken ligger filen `portable.txt.esempio`. Omdøb den til `portable.txt`: fra da af ligger indstillinger og logs i mappen `profilo` ved siden af programmet, for eksempel på en USB-nøgle. Installationsprogrammet kopierer ikke `portable.txt`.

### Første start

1. Første gang på hver pc åbnes **Bande di questa postazione** (Denne stations bånd): markér dem, du kan bruge herfra. Derefter åbnes ved en ny installation **Verifica guidata** (Guidet gennemgang): ét trin ad gangen kontrollerer den kaldesignal, radio, sending, lyd og resten (kapitel 15). Har du slået den fra, og mangler kaldesignalet, åbnes vinduet **Stazione** (Station): skriv kaldesignal og lokator.
2. **File › Nuovo contest…** (Fil › Ny contest…): vælg contesten (kapitel 4).
3. **Impostazioni › Radio, keyer e audio…** (Indstillinger › Radio, keyer og lyd…): tilslutning af radioen, PTT, CW, RTTY, lyd.
4. **Impostazioni › Rete…** (Indstillinger › Netværk…): cluster, UDP, online pointtal.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Indstillinger › Databaser › Hent opdateret cty.dat og MASTER.SCP).
6. Til telefoni: **Impostazioni › Macro e messaggi vocali…** (Indstillinger › Makroer og talebeskeder…).

### Opdatering af databaserne

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** henter `cty.dat` fra country-files.com (AD1C) og `MASTER.SCP` fra supercheckpartial.com. Filerne lægges i profilen; programmet indlæser dem straks igen, også under contesten: lande og point genberegnes, og den åbne log bliver, som den er, med sin Fortryd. En meddelelse i bjælken nederst fortæller, hvad der er blevet opdateret. De lande, du selv har rettet («… è di…» (… er fra…)), bevares.

**Programopdateringer.** Ved hver start (efter 15 sekunder) og derefter hver 6. time ser YA-CONTEST efter på GitHub, om der findes en nyere version. Som standard klarer det alt selv og **aldrig under contesten**: under contesten søger og henter det intet, men venter, til den er slut (**Controlla adesso** (Søg nu) virker altid). Derefter henter det den nye version i baggrunden, kontrollerer, at filen er identisk med den offentliggjorte (SHA-256 oplyst af GitHub), giver besked med en tekst forneden og installerer den, **når du lukker programmet**; næste gang åbner det allerede opdateret. Er contesten i den åbne log i gang, eller er den seneste QSO under en time gammel, installerer det intet og venter til næste lukning. Det samme gælder, hvis du er ved at slukke pc'en. Er der åbnet en anden kopi af YA-CONTEST fra den samme mappe, eller VHF-modulet åbnet af dig, venter opdateringen til næste lukning: luk i så fald modulet før programmet. Det modul, programmet selv har åbnet, lukker af sig selv. Loggen, indstillingerne og den bærbare profil bevares. De samme valg findes i **Impostazioni › Rete… › Aggiornamento automatico** (Indstillinger › Netværk… › Automatisk opdatering), med installationstypen og datoen for den seneste kontrol. Hvordan det opdateres, afhænger af, hvordan du har installeret det:

| Installation | Sådan opdateres det |
|---|---|
| Windows med setup | Ved lukning kører den nye setup lydløst (hvis du havde installeret for alle brugere, beder Windows om administratortilladelse). |
| Linux med .deb-pakken | Med apt, som resten af systemet: pakken tilføjer selv det signerede arkiv for YA-CONTEST, så opdateringen kommer med **Aggiornamenti software** (Softwareopdatering) eller med `sudo apt update && sudo apt upgrade`. Systemets automatiske opdateringer (unattended-upgrades) rører den ikke, så den skifter ikke midt i contesten. Desuden gør programmet det: det henter den nye pakke og installerer den ved lukning; systemet beder dig om adgangskoden. Har apt allerede opdateret det, spørger det ikke om noget. |
| Linux: `.rpm`, Arch, Slackware | Programmet henter den nye pakke og installerer den ved lukning; systemet beder dig om adgangskoden. |
| Bærbar mappe (Windows-zip, Linux-tar.gz, macOS-zip), `.AppImage`, `YA-CONTEST.app` | Ved lukning tager den nye version den gamles plads: dine egne filer (profil, portable.txt, log) røres ikke. Går noget galt, kommer den tidligere version tilbage af sig selv. Med `.AppImage` og `YA-CONTEST.app` bliver den gamle liggende ved siden af, med et navn, der ender på `.vecchio`, indtil den nye har været åbnet: starter den nye ikke, så slet den, og fjern `.vecchio` fra navnet. Mappen skal være skrivbar; er den ikke det, åbnes release-siden. |

**Hvor længe det varer.** Udskiftningen af filerne tager som regel nogle sekunder; på en langsom eller belastet pc kan den tage et par minutter. Dobbeltklikker du imens på YA-CONTEST, åbner det ikke med det samme: det venter, til udskiftningen er færdig, og åbner så af sig selv, kun én gang.

**Hvis opdateringen afbrydes** (strømsvigt, antivirus), med mappen eller med Windows-installationsprogrammet, lægger YA-CONTEST ved næste start den tidligere version tilbage, åbner igen og fortæller dig det. Åbner det derimod ikke, finder du i dets mappe `RIPRISTINA-YA-CONTEST.cmd` (`ripristina-ya-contest.sh` på Linux og Mac): dobbeltklik på den, og den tidligere version kommer tilbage. Filen er der kun, indtil den nye version er åbnet, som den skal. Med installationsprogrammet lægger Windows også selv den tidligere version tilbage, første gang du logger på igen; havde du installeret for alle brugere, kan Windows bede dig om administratortilladelse.

> ℹ Bemærk: hvis stien i Windows indeholder et bogstav med accent (for eksempel brugeren «Nicolò»), blev den automatiske opdatering ikke installeret til og med 0.9.9: hent denne version manuelt, de næste kommer af sig selv.

**Aiuto › Aggiornamenti del programma** (Hjælp › Programopdateringer) indeholder: **Controlla adesso** (Søg nu); **Installa ora l'aggiornamento scaricato (e riapri)** (Installer den hentede opdatering nu (og genåbn)); **Torna alla versione precedente…** (Tilbage til den forrige version…); **Controllo automatico all'avvio e ogni 6 ore** (Automatisk søgning ved start og hver 6. time) ja/nej; **Scarica da solo e installa alla chiusura** (Hent automatisk og installer ved lukning) ja/nej (med «nej» åbnes et vindue, der spørger: **Installa ora e riapri** (Installer nu og genåbn), **Alla chiusura** (Ved lukning), **Più tardi** (Senere), **Salta questa versione** (Spring denne version over)); **Anche le versioni di prova** (Også testversioner) ja/nej (med «nej» kommer kun de officielle versioner).

**Tilbage til den forrige version.** Passer en ny version dig ikke, henter **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Hjælp › Programopdateringer › Tilbage til den forrige version…) den, du havde før, kontrollerer den og lægger den tilbage; log og indstillinger bevares. Den fravalgte version installeres ikke længere af sig selv: programmet venter på den næste. Det kræver internet, og der gås ikke under 0.9.5. Har du åbnet logs med den nye version, så lav først en kopi af dem. Med Linux-pakkerne henter programmet filen og giver dig den kommando, du skal skrive.

**Linux-pakker.** Det er systemet, der beder om adgangskoden (polkit, kommandoen `pkexec`), ikke YA-CONTEST. Annullerer du, er adgangskoden forkert, eller er systemet optaget, bliver den tidligere version liggende, og programmet siger det én gang; den version foreslås ikke igen af sig selv. I **Impostazioni › Rete… › Aggiornamento automatico** (Indstillinger › Netværk… › Automatisk opdatering) finder du årsagen og den kommando, du kan køre manuelt; for at prøve igen: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Hjælp › Programopdateringer › Søg nu). Mangler `pkexec`, hentes pakken, og du installerer den selv med den kommando. Hvor pakker ikke kan installeres på denne måde (for eksempel Fedora Silverblue), åbnes release-siden.

> ℹ Bemærk: Med `.rpm`, Arch og Slackware begynder den automatiske opdatering med den version, der indeholder den: den installerer du manuelt, de næste kommer af sig selv. Installation af Linux-pakkerne fra programmet er endnu ikke afprøvet på rigtige systemer.

Sådan installeres på Linux med apt (kun én gang; derefter kommer opdateringerne af sig selv):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Eller hent `ya-contest_<versione>_amd64.deb` fra release-siden og installer den med `sudo apt install ./ya-contest_<versione>_amd64.deb`: arkivet tilføjes af sig selv første gang; fjerner du det senere, kommer det ikke igen. Kommandoerne er `ya-contest` og `ya-contest-vhf`, og de to punkter ligger i programmenuen (Amatørradio). For at fjerne det hele: `sudo apt purge ya-contest`.

**Medfølgende databaser.** Pakken indeholder allerede `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (VHF-locatorer) og `vhfdb_eme_ghz.txt` (EME og GHz) i programmets mappe `data/db`: check partial, N+1 og locatorer virker med det samme. `vhf.csv` og `MasterVHF.dta` stammer fra databasen over de europæiske VHF-contests i IARU Region 1. En fil med samme navn i profilens mappe `dati` træder i stedet for den medfølgende. Ved første start, og derefter hver 7. dag, henter programmet selv opdaterede `cty.dat` og `MASTER.SCP` (i stilhed; kun hvis der er noget nyt, vises en meddelelse). VHF-locatorerne fra IARU-robotten hentes ikke automatisk, fordi siden ikke tillader det for programmer: den medfølgende kopi bliver, indtil du lægger en ny i mappen `dati`. Hvis check partial ikke finder nogen database, vises en advarsel med løsningen i panelet.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Indstillinger › Databaser › Åbn databasemappen…) åbner mappen `dati`. Du kan kopiere følgende dertil manuelt:

| Fil | Anvendelse |
|---|---|
| `*.dta` (Master.dta) | check partial; et navn med «VHF» gælder som VHF-database |
| `*.scp` (MASTER.SCP) | check partial og N+1; RTTY-dekoder C bruger den til at rette kaldesignaler |
| `*history*.txt` | call history: kaldesignalets allerede kendte udveksling. Hvis navnet begynder med contestens kode (f.eks. `CQWWCW_history.txt`), gælder den kun for den contest |
| `CALL3*` | kaldesignalernes lokatorer (VHF) |
| `*VHF*.csv` | kaldesignalernes lokatorer (VHF) |
| `*EME*.txt` | EME-stationernes lokatorer |
| `groups.json`, `dxcc_matches_one_iota.json` | officiel IOTA-liste: gruppenavn, kontrol af referencen, foreslået reference (se nedenfor) |

Databaserne læses ved opstart, i baggrunden; **Impostazioni › Banche dati › Ricarica le banche dati** (Indstillinger › Databaser › Genindlæs databaserne) læser dem igen uden genstart.

**IOTA-liste.** De officielle filer fra iota-world.org er til personlig, ikke-kommerciel brug, så de er ikke med i pakken, og programmet henter dem ikke selv. Hent dem selv fra siden **Downloads** på iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…** (Indstillinger › Databaser › IOTA-liste: Downloads-siden på iota-world.org…)): du skal bruge `groups.json` og `dxcc_matches_one_iota.json`. Læg dem i mappen `dati` (**Elenco IOTA: apri la cartella dove metterlo…** (IOTA-liste: åbn mappen, hvor den skal ligge…)) og genindlæs databaserne. Mangler de, vises advarslen med løsningen én gang, når du åbner en contest med IOTA-feltet; programmet virker alligevel, uden gruppenavne og uden kontrol af referencerne.

## 3. Hovedvinduet

Oppefra og ned:

| Område | Indhold |
|---|---|
| Menulinje | File, Modifica, Visualizza, Impostazioni, Aiuto (Fil, Rediger, Vis, Indstillinger, Hjælp); til højre contestens navn, kaldesignal og UTC-ur; ved siden af, når der er brug for det, den igangværende pause, tiderne på båndet og nedtællingen til contestens slutning (kapitel 5) |
| Radiostribe | frekvens, modeknap, RUN/S&P, TUNE, radioens status; til højre contestens bånd blandt dem, denne station bruger |
| Panelområde | log, modtaget tekst, QTC, check partial, point, cluster, kort |
| Indtastningslinje | kaldesignal, udvekslingsfelter, tre informationslinjer og, når der er brug for det, advarslerne og QSO'erne «Da finire» (Uafsluttede); til højre makroerne F1–F12 i 3 rækker × 4 kolonner |
| Statuslinje | QSO'er, point, multiplikatorer, QTC, ODX, rate; pointtal; forstærker; til højre den sendte tekst og meddelelserne |

### Radiostribe

- **Frekvens** i kHz, læst fra radioen. Den bliver rød, med teksten «CAT perso» (CAT mistet), når radioen ikke længere svarer (kapitel 10). Ved siden af kan der med rødt stå «PTT non rilasciato: controlla la radio» (PTT ikke sluppet: kontrollér radioen) (kapitel 10). Med IC-9700 vises, hvis SUB er valgt på radioen, på linjen nedenunder **ascolto 432,200 ⇄** (lytning 432,200 ⇄): log, numre og rotor bliver på MAIN, og et klik bytter dem om. Med «?» til sidst ved programmet endnu ikke, hvilken af de to modtagere der har skiftet bånd (kapitel 10).
- **Modeknap**. Klik: næste mode blandt contestens modes; på HF kommer man også forbi RTTY, når contesten ikke omfatter det (en meddelelse minder om, at QSO'erne giver 0 point). Højreklik: alle modes (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). En mode, som reglementet ikke tillader, markeres med «non previsto dal regolamento: QSO a 0 punti» (ikke tilladt ifølge reglementet: QSO til 0 point): de QSO'er giver ingen multiplikatorer, og stationen kan køres igen i den rigtige mode. Er en mode kun på det aktuelle bånd ikke tilladt, står der «solo un avviso» (kun en advarsel) ved siden af: QSO'en logges alligevel. FM og AM tæller som SSB.
- **RUN / S&P**. Klik: skifter mellem de to (også Alt+U). I RUN er knappen gul. På HF skifter den også af sig selv: F1 går i RUN, og drejes VFO'en væk fra CQ-frekvensen, skiftes til S&P. **Ctrl+Q** går tilbage til CQ'ens frekvens og mode, i RUN (kapitel 5).
- **TUNE**: bærebølge til afstemning (kapitel 10). Under afstemningen skifter knappen farve og tæller sekunderne.
- **− 28 WPM +** (kun i CW, ved siden af TUNE): CW-hastigheden med musen, 1 WPM pr. klik eller med musehjulet; PgUp / PgDn med 2.
- **Stationspanel** (valgfrit): en linje under striben, kun hvis der er en rotor (kapitel 10, «Rotorer») eller en fjernradio med IP-TRX-CTRL.
- **Radioens status**: radioens navn og forbindelsens status, split, RIT, keyer og CW-hastighed, rotorens azimut, eventuelle RTTY-fejl.
- **Contestens bånd** (til højre, højst 10), blandt dem denne station bruger (kapitel 15). Det aktive bånd er fremhævet; for det kaldesignal, du er ved at skrive, er de andre bånd farvede: multiplikator, ny, dobbelt (overstreget). Klik på et bånd: QSY til den senest brugte frekvens på det bånd i den aktuelle mode, ellers til en typisk frekvens.

### Statuslinje

Til venstre: `QSO`, `Punti` (point), `Molt.` (multiplikatorer), `QTC`, `ODX` (VHF), `Rate` over de sidste 10 QSO'er; derefter pointtallet med store tal og forstærkerens status. Når den er slået til, vises også støjreduktionen `NR 1,2 %` dér (brugt CPU; klik = til/fra). Med genlytningen slået til er der også **↺ 30 s** (kapitel 9). Til højre: teksten fra den seneste udsendelse (`TX: …` eller `▶ F1 …` i telefoni) og programmets meddelelser, som forsvinder efter 8 sekunder.

### Automatisk layout

Med **Visualizza › Disposizione pannelli…** (Vis › Panellayout…) sat til «automatica» (automatisk, standard) afhænger layoutet af vinduets bredde, divideret med den størrelse, der er valgt i Caratteri e dimensione (Skrifttyper og størrelse):

| Bredde | Layout |
|---|---|
| under 1200 px (kompakt) | til venstre bandmappet; så loggen, under den den modtagne tekst i digitale modes; til højre faneblade: Check, QTC, Punti, Mappa (Check, QTC, Point, Kort) |
| 1200–1700 px (mellem) | til venstre bandmappet; log, fast Check partial, faneblade (Mappa, QTC, Punti) |
| over 1700 px (bred) | til venstre bandmappet; i midten loggen med modtaget tekst og QTC side om side nedenunder; til højre Check øverst og faneblade nederst (i VHF-contests med kortet: stort kort øverst til højre, Check og Punti i faneblade nedenunder) |

I VHF-contests er kortet valgfrit: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Vis › Kort i VHF-contests: ja/nej — skift) (standard ja).

Mellem kolonnerne er der en skillelinje, som man trækker med musen for at gøre kolonnerne bredere eller smallere (band map, log, check, point/kort); de valgte bredder bevares, for hvert layout.

Panelet **Testo ricevuto** (Modtaget tekst) vises kun i digitale modes (RTTY, PSK, FT8, FT4) og i CW med dekoderen tændt. Panelet **QTC** vises kun i contests med QTC'er (WAE). I contests med lokatorer er kortet lokatorkortet. Locatorkortet flyttes ved at trække det med musen; musehjulet ændrer zoom (punktet under musen bliver stående); dobbeltklik = centreret på din locator igen. Et klik på en prik viser i 15 sekunder detaljerne om QSO'en: kaldesignal, tid, bånd, mode, sendt og modtaget udveksling, km, point og bonus. I kortets titel: **Etichette** (Etiketter) (navne på felterne, når der er plads) og **Confini** (Grænser) (kyster og landegrænser, også på zonekortene); valgene bevares. Valget **Stati USA** (USA-stater) viser de 50 stater (Alaska og Hawaii i boksen nederst): grønne er de kørte (ud fra den modtagne udveksling), med optællingen nederst.

**Pointbjælke.** Under radiobjælken, med store tal: QSO'er, point, multiplikatorer (hvis contesten har dem), QTC'er og rate. I radiobjælken, ved siden af radioens status: i VHF-contests **ODX** (kaldesignal og km), med pointtallet til højre i bjælken; på HF **pointtallet**. I loggen viser den sidste kolonne de nye multiplikatorer og, i contests med bonus (IAC: nyt felt), den bonus, der blev opnået med den QSO (f.eks. «bonus +500 JN61»).

**Mode eller bånd ikke tilladt.** Vil reglementet ikke have den mode, du er i, på det bånd, vises der under felterne en indrammet linje med årsagen, for eksempel «⚠ 2 m FM: …». Det er kun en advarsel: QSO'en logges alligevel. Hvor FM er tilladt fra 10 GHz og op, advares der ikke på de bånd. Slås fra i **Tasto Invio** (Enter-tasten) (kapitel 15).

**Contestens slutning.** I de sidste 15 minutter står der ved siden af uret «Fine fra 12 min» (Slut om 12 min) og derefter «GARA FINITA» (CONTESTEN ER SLUT). QSO'er kørt derefter bliver i loggen med «(dopo la fine)» (efter slutningen) og giver 0 point. Det sker kun, hvor contestens datoer og varighed er sikre; starten rettes i aktivitetstimerne (Ctrl+O). Slås fra i **Tasto Invio** (Enter-tasten) (kapitel 15).

**Loglinjer.** Højreklik på en logrække åbner redigeringsvinduet for den QSO (OK gemmer, Annuller lader den være som før; pointene genberegnes fra bunden under alle omstændigheder). Højreklik på den tomme del af loggen åbner menuen, hvor du vælger hvor mange rækker der vises (alle, sidste 5, 10, 15, 20), med punkterne for den valgte QSO; **Ctrl+højreklik** på en række åbner den for den QSO. **Visualizza › Righe del log: … — cambia** (Vis › Loglinjer: … — skift) skifter på skift mellem de samme valg. Med et tal får loggen højden af det antal linjer, og resten af pladsen går til den modtagne tekst og vandfaldet.

### Brugerdefineret layout i zoner

I **Visualizza › Disposizione pannelli…** sætter du flueben ved **Personalizzata** (Brugerdefineret) og vælger en zone for hvert panel:

| Zone | Placering |
|---|---|
| Sinistra (Venstre) | kolonne til venstre |
| Centro (Midte) | øverste del af midten |
| Centro in basso (Midte nederst) | nederste del af midten |
| Destra in alto (Højre øverst) | kolonne til højre, øverst |
| Destra in basso (Højre nederst) | kolonne til højre, nederst |
| Nascosto (Skjult) | panelet vises ikke |

| Panel | Standardzone |
|---|---|
| Log | Centro |
| Testo RTTY/CW (RTTY/CW-tekst) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (Point) | Destra in basso |
| Cluster | Sinistra |
| Mappa (Kort) | Destra in basso |

Flere paneler i samme zone bliver til faneblade. En tom zone forsvinder; uden midte tager den sidste kolonne resten af pladsen. Skillelinjerne mellem zonerne trækkes med musen, og målene huskes fra start til start. **Ripristina le zone di serie** (Gendan standardzoner) genskaber tabellen ovenfor.

> ℹ Bemærk: Hvis du har sat QTC til «Nascosto», bringer Ctrl+Z i WAE det tilbage til dets standardzone.

### Skrifttyper og størrelse

**Visualizza › Caratteri e dimensione…** (Vis › Skrifttyper og størrelse…):

| Felt | Hvad det gør |
|---|---|
| Interfaccia (Brugerflade) | skrifttype for menuer, paneler, knapper og vinduer. Standard Inter (medfølger, overstreget nul); eller en systemskrifttype |
| Spaziatura fissa (Fast bredde) | skrifttype for kaldesignaler, udvekslingsfelter, log, modtaget tekst. Standard Roboto Mono (medfølger, overstreget nul) |
| Dimensione (Størrelse) | 80, 90, 100, 110, 125, 140, 160 %: forstørrer eller formindsker hele vinduet, inklusive tekst |
| Anteprima (Eksempel) | en prøvelinje med skrifttypen med fast bredde |

Brugerfladens skrifttype gælder fuldt ud fra næste start; størrelse og fast bredde straks (nogle felter fra næste start).

**Pr. del af vinduet.** Under de generelle felter er der en tabel med én række for hver del af vinduet: Log, Bandmap og cluster, Check partial, Modtaget tekst (RTTY/CW), Point, QTC, Kort og Indtastningslinje (kaldesignal, udvekslingsfelter og informationslinjerne under; ikke tasterne F1–F12). For hver vælger du **skrifttype** («come il resto» (som resten) = den generelle) og **størrelse** i punkter, regnet for hovedteksten i delen (for eksempel kaldesignalerne i check partial eller kaldesignalfeltet); «auto» = standardstørrelse, skrevet i parentes. Resten af delen (titler, overskrifter, felter) vokser eller skrumper i forhold, også kaldesignalerne tegnet i bandmap og kortets tekster. Eksemplet viser valget; **Ripristina** (Nulstil) sætter en række tilbage til «come il resto / auto», **Ripristina tutte le sezioni** (Nulstil alle dele) sætter dem alle tilbage. Valgene gælder straks efter OK, uden genstart, og lægges oven i den generelle Størrelse (%).

**Tema** (Tema) (menuen Visualizza › Tema (Vis › Tema)) vælger et af de seks temaer fra NBMODES-IC8TEM: **Chiaro** (Lyst), **Notte** (Nat), **Nero** (Sort), **Pastello azzurro** (Pastelblå), **Malva** (Lilla) og **Scia meteorica** (Meteorspor) (Notte, Nero og Scia meteorica er mørke), eller, efter skillelinjen, et af YA-CONTESTs tre egne temaer, alle mørke og tænkt til lange sessioner: **Arancione** (Orange: varm brun baggrund, kontroller i orange, advarsler i guldgul), **Verde** (Grøn: mørkegrøn konsol, multiplikatorer i anden serie i limegrøn) og **Rosso** (Rød: næsten sort baggrund med røde accenter, lidt blåt lys: egnet til natten). I de tre temaer forbliver statusfarverne adskilte: nyt kaldesignal i lyseblå (i Rosso i bleg guld), ny multiplikator i rød, dublet i grå gennemstreget. Prikken markerer det aktive tema; skiftet gælder straks, uden genstart, også for bandmap, kort og dialogvinduer, og bliver gemt. Standard er Notte; den, der brugte det gamle mørke tema, får Notte, den, der brugte det lyse, får Chiaro.

### Panelerne

**Log.** Kolonner: UTC, Banda, Modo, Nominativo (Bånd, Mode, Kaldesignal; med «(dupe)» for dobbelte), Inviato (Sendt), derefter ét modtaget felt pr. kolonne med contestens etiketter, Pt (point) og Molt. (nye multiplikatorer; «×2», «×3» hvis QSO'en giver mere end én). I kolonnen Banda markerer «⚠» en QSO kørt uden CAT; «(da completare)» (skal fuldføres) en QSO gemt med ufuldstændig udveksling; «(dopo la fine)» (efter slutningen) en QSO kørt efter contestens slutning, som giver 0 point; «(loc. non confermato)» (lok. ikke bekræftet) en lokator, som programmet har foreslået, og som aldrig er hørt. Dobbeltklik på en linje: redigér QSO'en. Højreklik på en linje: det samme. Del: sletter den valgte QSO efter et spørgsmål. Til de andre valg, blandt andet **Locatore confermato** (Lokator bekræftet) og **… è di…** (… er fra…; det rigtige land, kapitel 5), bruges Ctrl+højreklik på linjen. Efter et klik i loggen kan du bare skrive: bogstaver, cifre og Enter går tilbage til kaldesignalfeltet.

**Check partial.** Fire grupper: kaldesignaler fra MASTER.SCP/Master.dta, der indeholder det, du skriver (det identiske i farve), **N+1** (kaldesignaler, der afviger med ét tegn, sorteret efter den typiske fejl for moden), **Nel log** (I loggen: seneste QSO'er med lignende kaldesignaler; i gråt dem på det aktuelle bånd), **Call history / locatore** (Call history / lokator). Klik på et kaldesignal: det sættes ind i kaldesignalfeltet.

**Multiplikatorer pr. bånd og pr. mode** (**Visualizza › Moltiplicatori per banda e per modo…** (Vis › Multiplikatorer pr. bånd og pr. mode…) eller **Ctrl+M**): et vindue med en tabel for hver type multiplikator (land, zone, IOTA, provins…); for hver kørt værdi et flueben i kolonnerne for de bånd og modes (CW, SSB, DIG), hvor du allerede har kørt den, og nederst totalerne. Hvor multiplikatoren tæller pr. bånd **og** pr. mode, står modenes bogstaver i båndets celle: **C** = CW, **S** = SSB, **R** = RTTY (**D** = digitale, hvis contesten tillader mere end én); kraftigt = kørt, svagt = mangler. Holder du musen over, kan du læse det hele skrevet ud. Bogstaverne er der også i ARI DX (C, S, R), hvor multiplikatoren dog kun tæller én gang pr. bånd. Det opdaterer sig selv ved hver QSO; feltet **Cerca** (Søg) filtrerer (f.eks. DL, 14, EU-031). Under hver tabel er der en oversigt: hvor mange du har kørt ud af hvor mange mulige, og listen over dem, der mangler, når mængden er kendt (provinser, USA-stater, sektioner og contestens andre lister; CQ-zoner 1–40 og ITU-zoner 1–90); i IOTA, med den officielle liste indlæst, optællingen pr. kontinent (EU, AF, AS, NA, OC, SA, AN). For multiplikatorer, der tæller pr. bånd (for eksempel powiat'erne i SP DX RTTY, 380 forkortelser), er der også en række pr. bånd, «20 m: lavorati 12 su 380, mancano 368» (20 m: kørt 12 af 380, mangler 368): et klik åbner den med listen over dem, der mangler på det bånd. På kortet viser valget **Isole IOTA** (IOTA-øer) de kørte grupper i orange oven på alle listens grupper.

**Rate-forløb** (**Visualizza › Andamento del rate…** (Vis › Rate-forløb…) eller **Ctrl+R**): et vindue, der opdaterer sig selv efter hver QSO (og hvert 30. sekund, fordi raten for de seneste minutter ændrer sig, også uden nye QSO'er). Dubletter tæller ikke.

- Øverst raterne i QSO'er/time: **seneste 10 QSO'er** og **seneste 100 QSO'er** (som i statuslinjen: QSO'erne divideret med tiden fra den ældste af dem til nu), **seneste 60 minutter**, **seneste 10 minutter** og contestens **bedste 60 minutter** og **bedste 10 minutter** med det tidspunkt, hvor de sluttede.
- Den øverste graf: QSO'erne for hver UTC-time, opdelt efter **bånd**, efter **mode** eller i **run / S&P** (valget **Barre** (Søjler)). Faste farver, som også kan skelnes af folk, der ikke ser farver godt; ud over otte bånd eller modes havner de sidste under «altre» (andre). Når musen holdes over en time, vises detaljerne: QSO'er, point, nye multiplikatorer, opdelingen efter bånd/mode, run og S&P, de akkumulerede tal og, hvis der er en, den tidligere log på samme time.
- Den nederste graf, med samme tidsakse: de akkumulerede **QSO'er**, **QSO-point** eller **pointtal** (valget **Cumulato** (Akkumuleret)). Den prikkede linje fortsætter til contestens slutning med raten for de seneste 60 minutter.
- **Confronta con** (Sammenlign med): en log fra samme contest (som regel sidste års) fra logmappen eller **Altro file…** (Anden fil…); den vises stiplet, justeret efter timer fra starten, med de akkumulerede QSO'er eller point. **Togli** (Fjern) skjuler den.
- Tabellerne **Per banda** (Pr. bånd) og **Per modo** (Pr. mode): QSO'er, point, nye multiplikatorer, andel af totalen og QSO'er i den seneste time.
- **Proiezione a fine contest** (Fremskrivning til contestens slutning): start (den hele time for første QSO) og slutning (ud fra varigheden i reglerne, hvis definitionen angiver den), gennemsnitlig og aktuel rate, hvor mange QSO'er ved slutningen med aktuel og gennemsnitlig rate, og et anslået pointtal med de nuværende multiplikatorer (i virkeligheden vokser de stadig: det er et forsigtigt skøn).
- **Obiettivo** (Mål): skriv et antal QSO'er eller point; vinduet fortæller, hvor mange der mangler, og hvilken rate der skal til indtil slutningen, sammenlignet med den aktuelle. Målet bliver gemt.

**Pointtal.** Tabel pr. bånd med QSO'er, point og en kolonne for hver type multiplikator, derefter totalerne, pointtallet, formlen, (fra 50 MHz og op) kolonnerne **Media pt** (Gns. point) (point pr. QSO, med reglementets beregning) og **Media km** (Gns. km) (reelt gennemsnit af afstanden, uden multiplikatorer eller bonuspoint), de dobbelte, raten over de sidste 10 og 100 QSO'er og varigheden.

**Bandmap og cluster.** Spots på det aktuelle bånd (som standard fra de sidste 30 minutter) på en klikbar frekvenslineal (kapitel 11).

**Kort.** Tre visninger, fra panelets rullemenu: **Locatori (VHF)** (Lokatorer), **Zone CQ** (CQ-zoner), **Zone ITU** (ITU-zoner). Startvisningen afhænger af contesten.

- Lokatorer: kørte felter i grønt, cirkler på 250, 500, 750 og 1000 km, en linje for hver QSO (den længste, ODX, i gult), rotorens sektor, den søgte station som en lille lilla firkant, ODX skrevet nederst. Din lokator skal stå i Stazione (Station).
- Zoner: verdenskort med de kørte zoner i grønt og zonen for det aktuelle kaldesignal i gult; nederst «zone lavorate: n/40» (kørte zoner: n/40, eller n/90).

## 4. Åbning af en contest og Cabrillo-header

### Ny contest

**File › Nuovo contest…** (Fil › Ny contest…) åbner listen over contests. Skriv en del af navnet eller Cabrillo-koden i feltet **Cerca** (Søg). Det er en tabel med én linje pr. contest: **Data** (Dato: næste gang den afholdes), **Contest**, **Cabrillo / titolo EDI** (Cabrillo / EDI-titel: navnet, der står i logfilen), **Modi** (Modes), **Bande** (Bånd), **Ore** (Timer). Et klik på en kolonnetitel sorterer, endnu et klik vender rækkefølgen; som standard er rækkefølgen efter dato, fra i dag og frem, og dit valg bevares. En dato med normal skrift er den offentliggjorte; **≈** betyder beregnet ud fra contestens regel (f.eks. «anden hele weekend i marts») og skal bekræftes; med kursiv står de contests, hvor kun måneden kendes («giorno da fissare» (dag ikke fastsat)), og nederst dem, hvor man kun kender en tidligere udgave. Holder du musen stille over en linje, vises reglementets tekst. Til højre vælger man området (**Tutti** (Alle), **HF**, **VHF / UHF / SHF**) og datoerne (**Tutte le date** (Alle datoer), **Solo date accertate** (Kun bekræftede datoer), **Prossimi 30 giorni** (Næste 30 dage)). Contests, der er forbeholdt stationer fra et andet land, eller hvor man ikke får point fra dit land, vises **med gråt** med årsagen ved siden af navnet (f.eks. «in classifica solo stazioni in Germania» (kun stationer i Tyskland i resultatlisten), «da fuori W/VE non si fanno punti» (uden for W/VE giver det ingen point)); landet kommer fra kaldesignalet i **Stazione** (Station). De kan stadig vælges.

Ved start genåbner programmet den seneste contest og den seneste log. Hvis en contest åbnes uden angivet log, er filen `CODICE_AAAA.yalog`. Kan den log ikke findes (USB-nøgle, netværksdrev eller sky, der ikke er klar endnu), stopper programmet og spørger: **Riprova** (Prøv igen), **Scegli il log** (Vælg loggen) eller **Comincia un log nuovo** (Begynd en ny log). Begynder du en ny log, glemmes den forrige ikke: når den dukker op igen, foreslår programmet dig den.

**Contests i afdelinger eller på faste aftener.** Er afdelingen i den åbne log slut ved start, og er en anden afdeling af den samme contest i gang, eller begynder den inden for 6 timer, åbner programmet selv en ny log med de samme data og siger det. Den forrige log forbliver urørt: du finder den i **File › Apri log…** (Fil › Åbn log…). Det sker ikke med en log, du selv har åbnet inden for de sidste 24 timer; i multi-operatør, eller hvis datoerne ikke er sikre, kommer der kun en advarsel. Slås fra i **Dati e categoria** (Data og kategori), punktet **Contest a tappe** (Contests i afdelinger).

**Grunddata, før du begynder.** Når contesten er valgt med **Avanti** (Næste) eller dobbeltklik, åbnes skemaet med de data, der skal i Cabrillo- eller EDI-filen: kaldesignal, locator, zoner, effekt, antenne, adresse, dem denne contest bruger i udvekslingen (provins, sektion, IOTA, medlemsnummer), bånd og modes, navn, e-mail, klub, operatører, kategori eller EDI-sektion. De værdier, du sidst brugte i den contest, er allerede udfyldt, eller ellers de generelle; **Rimetti i dati di Impostazioni › Stazione** (Gendan data fra Indstillinger › Station) går tilbage til de sidstnævnte. Ændrer du kaldesignalet (f.eks. EA8/IC8XYZ), beregnes zonerne igen. Navnet på den fil, der bliver oprettet, står under locatoren. **Apri il contest** (Åbn contesten) opretter loggen; med **Annulla** (Annuller) forbliver den forrige åben. Lige derefter åbnes **Controlla i messaggi** (Kontrollér beskederne) (kapitel 6).

**File › Apri log…** (Fil › Åbn log…) åbner en eksisterende `.yalog`-log: contest, kaldesignal, locator og kategori bliver igen dem, den er lavet med, for de står i loggen.

Når du åbner en contest:

- hvis den aktuelle mode ikke er blandt contestens, skiftes der til contestens første mode;
- hvis båndet ikke hører til contesten, skiftes der til et af contestens bånd;
- udvekslingsfelterne og loggens kolonner følger reglementet;
- headerdata og kategori bliver igen dem, der er gemt for den contest.

### Logfilen

`.yalog`-loggen er en tekstfil, der kun tilføjes til: hver indtastning, ændring, sletning og QTC er en linje, der straks skrives til disken. Den hedder `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog` (contest, kaldesignal, locator, dato, tidspunkt), for eksempel `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` («/» bliver til «-»): to logs fra samme contest, en hjemmefra og en portabel, kan kendes fra hinanden på navnet. Retter du kaldesignal eller locator, mens loggen er åben, ændres filnavnet også (ikke ved multi-operatør). I første linje står loggens grunddata. Logs lavet med tidligere versioner beholder deres navn og får dataene, første gang du åbner dem. Hvis pc'en slukker, mister du højst den igangværende QSO; en linje, der er halvt skrevet efter et nedbrud, springes over ved genindlæsning. **File › Apri cartella dei log** (Fil › Åbn logmappen) åbner mappen.

**Den samme log åbnet to gange.** Er loggen allerede åben i en anden kopi af YA-CONTEST, på denne pc eller på en anden på netværket, åbnes den her **skrivebeskyttet**, med en rød stribe øverst: du kan se den og eksportere den, men ikke logge, rette eller slette. Sådan gentages løbenumrene ikke. For at skrive herfra skal du lukke den anden kopi og trykke på **Rileggi il log** (Genindlæs loggen) i striben. Indstillinger, der ændres fra en skrivebeskyttet kopi, gemmes heller ikke. Er to kopier åbne med hver sin log, gemmer hver af dem kun det, du har ændret dér.

**Log lavet med en nyere version.** Fra 1.0 står det i hver log, hvilken version af YA-CONTEST den er lavet med. Åbner du en log fra en nyere version, for eksempel på en ekstra pc, der ikke er opdateret, laver programmet først en kopi af den ved siden af loggen, `…_versione-1-2-0.copia-data-ora.yalog`, og siger det derefter i en gul stribe øverst med stien til kopien. Du kan arbejde videre med det samme: de data, denne version ikke kender, vises ikke, men retter du en QSO eller en QTC, bliver de i loggen. Der laves kun én kopi for hver log og version. Mislykkes kopien, fortæller striben hvorfor, og loggen åbnes alligevel. Advarslen vises kun, når loggens format virkelig er ændret, ikke ved hver version; den slås fra i **Impostazioni › Rete › Backup** (Indstillinger › Netværk › Sikkerhedskopi), feltet **Log di una versione più nuova** (Log fra en nyere version), men kopien laves under alle omstændigheder.

### Data og kategori for denne contest

**Impostazioni › Dati e categoria di questo contest…** (Indstillinger › Data og kategori for denne contest…) indeholder headeren til Cabrillo, EDI og online pointtal. Øverst, **Stazione in questo contest** (Station i denne contest): kaldesignal og locator, der kun bruges i denne contest (som standard de generelle fra **Impostazioni › Stazione** (Indstillinger › Station); for eksempel et specialkaldesignal eller en portabel locator). I radiobjælken, før frekvensen, vises kaldesignal og locator for den åbne contest. Det er de samme data som i skemaet, der åbnes før en ny contest, og de **hører til den åbne log**: at ændre dem rører ikke de andre logs. De data, der er ens med de generelle, følger **Impostazioni › Stazione**, hvis du ændrer dem dér.

Overskrider antallet af watt grænsen for den valgte kategori, siger vinduet det: «⚠ 1000 W superano il limite della categoria LOW (100 W): correggi la categoria o i watt, se è un errore.» (1000 W overskrider grænsen for kategorien LOW (100 W): ret kategorien eller watt, hvis det er en fejl). Det er kun en advarsel. Ændrer du effekt, zone eller provins, når der allerede er QSO'er, fortæller en anden advarsel, hvor mange der stadig har den tidligere udveksling: loggen ændrer sig ikke af sig selv.

| Felt | Hvad det gør |
|---|---|
| Nome, Email, Club (Navn, e-mail, klub) | loggens header |
| Operatori (multi-op) (Operatører) | operatørernes kaldesignaler |
| Operatore (Operatør) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (Assistance) | NON-ASSISTED, ASSISTED (hvis du bruger cluster, RBN eller skimmer) |
| Banda (Bånd) | ALL eller ét enkelt bånd (også VHF/UHF/SHF, f.eks. 20M, 2M, 432) |
| Potenza (Effekt) | HIGH, LOW, QRP (grænserne står i reglementet) |
| Modo (Mode) | MIXED, CW, SSB, RTTY, DIGI, FM; i contests med kun én mode gælder under alle omstændigheder contestens |
| Trasmettitori (Sendere) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (Station) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (Tid) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (kun hvis reglementet har dem) |
| Progressivo (Løbenummer) | kan kun læses: fortløbende, eller fra 001 på hvert bånd, alt efter contesten og kategorien |
| Controllo della categoria (Kategorikontrol) | **Prima dell'invio controlla i QSO fuori dalla categoria** (Kontrollér QSO'erne uden for kategorien før indsendelsen): slået til som standard, gælder for alle contests. Slået til er det angivne pointtal i Cabrillo det for din kategori; slået fra er det hele loggens (kapitel 14) |
| Promemoria d'invio (Påmindelse om indsendelse) | **All'avvio ricordami i log ancora da mandare** (Mind mig ved start om logs, der endnu ikke er sendt): slået til som standard, gælder for alle contests (kapitel 14) |
| Contest a tappe (Contests i afdelinger) | **All'avvio apri un log nuovo se ne comincia un'altra** (Åbn en ny log ved start, hvis en ny afdeling begynder): slået til som standard, gælder for alle contests i afdelinger eller på faste aftener |

Kategorien bruges også ved multi-operatør til at vælge sendereglerne (kapitel 12). Med overlayet **CLASSIC** (CQ WW og CQ WPX) beregner programmet også selv Classic-pointtallet ved siden af det normale (kapitel 5, *Aktivitetstimer og pauser*); uden ordet CLASSIC i kategorien beregnes det ikke. Cabrillo-filen indeholder den kategori, du har valgt. I IOTA bevares ordet DXPEDITION, hvis det allerede er gemt.

**Stationslog.** **File › Log di stazione** (Fil › Stationslog) åbner loggen til hverdag, uden for contests: én enkelt fil, `STATION_log.yalog`, der aldrig slutter. Den har hverken pointtal, multiplikatorer eller dobbelte. Du indtaster kaldesignal, rapporter, navn, QTH og noter; under felterne står der «Mai collegato» (Aldrig kørt) eller hvor mange gange og hvornår du allerede har kørt den station.

**File › Copia questo contest nel log di stazione** (Fil › Kopiér denne contest til stationsloggen) tilføjer QSO'erne fra den åbne contest og springer dem over, der allerede er der.

## 5. Indtastning af QSO'er

### Kaldesignalfeltet og udvekslingen

Skriv kaldesignalet: alt sættes automatisk med store bogstaver. Fra 3 tegn vises tre linjer under felterne:

1. land, kontinent, CQ-zone, afstand i km og azimut;
2. **DOPPIO su questa banda** (DOBBELT på dette bånd, gråt), eller **Nuovo moltiplicatore: …** (Ny multiplikator: …), eller **Nuovo · n punti** (Ny · n point). Kaldesignalet farves som i N1MM: **grønt**, hvis det er mindst to forskellige multiplikatorer værd (f.eks. CQ-zone og land), **rødt**, hvis det er én værd, overstreget, hvis det er dobbelt;
3. med QRZ.com aktiveret: navn, by, lokator, QSL-manager og LoTW (kapitel 13).

Udvekslingsfelterne skifter efter contesten og, hvis reglementet foreskriver det, efter kaldesignalet (f.eks. W/VE eller DX). I indtastningslinjen kommer efter kaldesignalet først det, du sender: **RST tx** (kan ændres, for eksempel i en blandet CW/SSB-QSO) og med fed **nummeret** og de andre sendte data, når contesten kræver dem; derefter det, du modtager (**RST rx**, nummer, locator, multiplikator). RST-feltet udfyldes automatisk med 599 (59 i telefoni) og følger skift af mode: ved skift fra CW til SSB bliver 599 til 59 og omvendt (en rapport, du selv har skrevet, og som ikke er 59/599, bliver stående). Programmet foreslår den allerede kendte udveksling i denne rækkefølge: **loggen fra denne contest** (den seneste QSO med stationen), **call history** og, for CQ- og ITU-zonerne, **cty.dat**. Hvis du retter zonen, bevares din. For stationer i bevægelse (/M, /MM, /AM, /R) foreslås positionen ikke igen fra loggen. I IARU HF sender foreningernes stationer deres forkortelse (DARC, R1…): feltet accepterer den i stedet for ITU-zonen, og for DA0HQ og lignende foreslås ingen zone. En værdi, som programmet foreslår (log, call history, zone, IOTA, lokator), er **grå og kursiv**, indtil du bekræfter den med mellemrum, Tab eller Enter i feltet eller skriver den om: sådan skelner du det, du har hørt, fra det, programmet forventer. Logningen standser ikke; hvis du ændrer kaldesignalet, opdateres eller fjernes en ubekræftet værdi.

**Flyt mellem felterne.** Mellemrum eller Tab: næste felt, gennem dem alle: kaldesignal, RST tx, RST rx, nummer, lokator. Shift+Tab: forrige felt. I de to rapporter er andet ciffer allerede markeret: med `2` bliver 59 til 52. Vil du hellere gå direkte til nummeret, så slå **Con Spazio: Salta i rapporti già scritti** (Med Mellemrum: Spring rapporter over, der allerede er udfyldt) til i **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Indstillinger › Radio, keyer og lyd… › Enter-tasten); Tab går altid gennem alle felter.

**Ændre rapporten.** Fra ethvert felt går **Alt+V** til den modtagne rapport og **Alt+Shift+V** til den sendte, med andet ciffer allerede markeret; Enter, Mellemrum eller Tab bringer dig tilbage, hvor du var. Sidst i rapporten kan du skrive **s** (scatter), **a** (aurora) eller **m** (multipath): `59s`.

**Skifte station.** Vælger du en anden station (et spot, et kaldesignal i den modtagne tekst eller i check partial), ryddes linjen, og der begyndes forfra; retter du bare kaldesignalet, bliver den allerede skrevne udveksling stående. En komplet QSO, der endnu ikke er logget, går ikke tabt ved et klik: første gang vises «⚠ QSO con … completo ma non registrato» (⚠ QSO'en med … er komplet, men ikke logget), og kun hvis du gentager den samme kommando inden for 5 sekunder, går du videre.

**Forkortede tal.** Med **Numeri abbreviati** (Forkortede tal) slået til (standard, kapitel 15) kan du i løbenummeret skrive N = 9, T eller O = 0, A = 1: «1TN» bliver til 109, mens du skriver. Loggen gemmer cifrene.

### Fri indtastning: hele QSO'en på én linje

Vil du hellere skrive det hele på én linje, som i TACLog, så slå **Scrittura libera** (Fri indtastning) til i **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Indstillinger › Radio, keyer og lyd… › Enter-tasten) (slået fra som standard). I kaldesignalfeltet skriver du delene i vilkårlig rækkefølge, adskilt af et mellemrum: `IK1ABC JN45OM 59R 014`. Nedenunder ser du, hvor hver del havner: med orange de tvivlsomme, med rødt dem, der ikke er forstået.

- **Mellemrum** adskiller delene; **Tab** sætter dem i felterne og går derhen; **Enter** sætter hver del i sit felt, og QSO'en fortsætter som altid.
- En del, der ikke er forstået, bliver på linjen, og QSO'en logges ikke, heller ikke med Ctrl+Enter. Skriv delen om for at rette den.
- Er en del tvivlsom, kræves der et Enter til for at logge.

| Skriv | Betyder |
|---|---|
| `59R` | modtaget rapport 59 |
| `59SR`, `59AR`, `59MR` | modtaget rapport, via scatter, aurora eller multipath |
| `59SS`, `59AS`, `59MS` | sendt rapport, via scatter, aurora eller multipath |
| `59S` | modtaget rapport, via scatter; under 5 GHz er det tvivlsomt, fordi det kan betyde «sendt» |
| `45` | nummeret; er det rapporten, så skriv `45R` |

### Enter: ESM eller CT/QARTest-stil

Det vælges i **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Indstillinger › Radio, keyer og lyd… › Enter-tasten). Standard er ESM.

Til at slå det til og fra, mens du kører, er der knappen **ESM** ved siden af RUN: grøn = til. Med ESM slået til har de F-knapper, der sendes ved næste Enter, en ramme. Det virker i CW, RTTY og tale.

**Fra RUN til S&P af sig selv** (kun HF; slås fra med **Run/S&P automatico** (Automatisk Run/S&P), kapitel 15). F1 går i RUN og husker CQ-frekvensen, én for hvert bånd. Drejer du VFO'en mere end 300 Hz i CW og RTTY eller 1 kHz i telefoni, skiftes der til S&P; split tæller ikke. **Ctrl+Q**, eller et klik på mærket **CQ** i band map, går tilbage til CQ'ens frekvens og mode, i RUN. Skifter du selv, med knappen eller med Alt+U, bestemmer du, indtil du trykker på F1 igen. Ændres frekvensen, stopper den automatiske CQ.

**ESM (som N1MM)**, i RUN:

| Situation | Enter gør |
|---|---|
| kaldesignalfelt tomt | F1 (CQ) |
| dobbelt kaldesignal | som de andre: ofte har den, der kalder igen, dig ikke i sin log. Med **Lavora i doppi in RUN** (Kør dobbelte i RUN) slået fra (kapitel 15): tasten med «QSO B4» (som standard F7) |
| udveksling ufuldstændig | F5 + F2 (hans kaldesignal og udveksling) og fokus på næste felt |
| du har allerede svaret det kaldesignal, og markøren står på den endnu tomme udveksling | F8 (AGN): beder om gentagelse |
| som ovenfor, men i en contest med lokator mangler kun lokatoren eller kun nummeret | «LOC?», eller tasten med «NR?» i teksten eller etiketten (som standard F9): beder kun om det, der mangler |
| udveksling fuldstændig | F3 (TU) og logger QSO'en |
| udvekslingen er komplet, men du har rettet kaldesignalet efter svaret | F5 + F3 (rigtigt kaldesignal og TU) og logger QSO'en |
| du har skrevet en anden station oven i den forrige | F5 + F2 til den nye station; udvekslingen fra den første slettes |

I S&P:

| Situation | Enter gør |
|---|---|
| kaldesignalfelt tomt | intet |
| markøren på kaldesignalet | F4 (mit kaldesignal), hver gang du trykker; markøren bliver stående |
| markøren i udvekslingen, endnu ufuldstændig | F4 (mit kaldesignal) |
| markøren i udvekslingen, fuldstændig (også kun foreslået) | F2 (udveksling) og logger |
| Ctrl+Enter med fuldstændig udveksling | F2 (udveksling) og logger, fra ethvert felt |

Når stationen svarer dig, går du til udvekslingen med Mellemrum eller Tab. Efter et svar går det altså kun videre, hvis du selv bestemmer det, og en udveksling, som programmet har foreslået, logger intet af sig selv.

**VFO'en drejet i S&P** (kun HF). Flytter du dig fra en station, der er skrevet, men endnu ikke kaldt, fjernes kaldesignalet fra feltet, så du ikke logger en station på en andens frekvens. Den bliver i band map, hvor den var, med et svagt mærke «non chiamata» (ikke kaldt). Har du allerede skrevet udvekslingen, røres intet. Slås fra med **Cambio di stazione in S&P** (Skift af station i S&P) (kapitel 15).

**Hvornår QSO'en kommer i loggen.** QSO'en logges, når den besked, der afslutter den, faktisk bliver sendt. Sendes den ikke (radioen eller porten ikke forbundet, PTT ikke klar, sending ikke tilladt, Esc før den begynder), forbliver felterne udfyldt, og der står «⚠ … non registrato, il messaggio non è partito» (⚠ … ikke logget, beskeden blev ikke sendt): tryk på Enter igen, eller på **Ctrl+Enter** for at logge alligevel. Med Esc, når beskeden allerede er i luften, er QSO'en i loggen, og programmet siger det. Er der intet at sende, logges der med det samme.

I telefoni er F5 + F2 to talebeskeder efter hinanden, med PTT aktiveret.

**LOC? og NR?** I telefoni sendes der intet, hvis beskeden ikke har en WAV-fil, eller hvis ingen tast hedder «NR?», og en advarsel fortæller dig, at du skal bede om det mundtligt: «Manca il numero: chiedilo a voce» (Mangler nummeret: bed om det mundtligt). Skal programmet bede om det, så vælg en WAV-fil, og skriv `NR?` i dens etiket. I CW og RTTY sendes AGN, hvis beskeden «LOC?» er tom, eller hvis ingen tast har «NR?». Vil du altid have AGN, så slå **Manca un pezzo** (En del mangler) fra (kapitel 15).

**CT/QARTest-stil**: Enter logger QSO'en, når udvekslingen er fuldstændig; Ins = hans kaldesignal og udveksling; + (også på det numeriske tastatur) = F3 (TU) og log. Mangler der et felt: «⚠ manca …: QSO non registrato» (⚠ … mangler: QSO'en er ikke logget).

Tasten **Ins** sender «hans kaldesignal + udveksling» også i ESM-mode.

**«NR?» efter logningen.** Med tomt kaldesignalfelt gentager F2, Ins og de andre beskeder med løbenummer udvekslingen fra den seneste QSO, du har logget, med dens nummer (F1 og F3 gør ikke). I telefoni viser bjælken nederst det nummer, du skal gentage mundtligt: «Ripeto 123 a …» (Gentager 123 til …).

### Kaldesignaler på vent (Alt+A)

Du er i RUN, og to kalder dig: skriv det første kaldesignal, og tryk på **Alt+A** (eller **Modifica › Metti in attesa il nominativo scritto** (Rediger › Sæt det skrevne kaldesignal på vent)). Kaldesignalet går til linjen «In attesa» (På vent), feltet bliver ledigt, og du kører den anden. Når QSO'en er logget, går det første på vent **af sig selv i feltet**: der sendes intet, du svarer selv med Enter. Gælder i CW, SSB og RTTY; i CW og RTTY kan du også bruge **Ctrl + klik** på kaldesignalet i den modtagne tekst.

- **Klik** på et kaldesignal på vent: i feltet med det samme; **højreklik**: fjernes. Farverne er bandmappens.
- Allerede kørte stationer kommer med, med en advarsel; med **Lavora i doppi in RUN** (Kør dobbelte i RUN) slået fra (kapitel 15) kommer de ikke med.
- Har du allerede skrevet udvekslingen for den station, bliver kaldesignalet i feltet.
- Linjen tømmes, hvis du skifter mode, flytter dig mere end 1 kHz eller skifter til S&P.

**Én samlet besked.** I RTTY, med nogen på vent, sender det Enter, der afslutter QSO'en, i stedet for F3 én samlet besked, som også kalder den næste: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. I CW sker det kun, hvis du slår **Nominativi in attesa in CW** (Kaldesignaler på vent i CW) til (kapitel 15): `DL1ABC TU NOW OK2XYZ 5NN 124`. I telefoni aldrig.

**Halve QSO'er på VHF.** Har du fra 50 MHz og op allerede svaret en station eller modtaget noget, og signalet forsvinder, lægger **Alt+A** den blandt QSO'erne **Da finire** (Uafsluttede), under felterne. I S&P går den altid dertil. Nummeret bliver ledigt igen: kalder stationen igen, får den et nyt.

- **Klik** på et kaldesignal: frekvens, mode og det, du havde modtaget, kommer på plads igen, også de dele, programmet ikke havde forstået.
- **Højreklik**: **Gira l'antenna a …°** (Drej antennen til …°), i retningen fra dengang, eller **Togli dall'elenco** (Fjern fra listen). Antennen drejer kun herfra.
- Der vises seks; de andre er under **altri … ▾** (… andre ▾).
- Listen bliver der, også hvis du lukker programmet. Stationen forsvinder fra den, når du logger QSO'en på det bånd, også med rettet kaldesignal; fortryder du den logning, kommer den tilbage på listen, så længe loggen er åben. I gruppe i IAC ser hver kun sine egne.

### Kontrol før logning

Før logning kontrollerer programmet felterne:

| Felt | Kontrol |
|---|---|
| Locatore (Lokator) | 6 tegn (eller 8; 4 hvor reglementet tillader det), gyldig |
| Felt på 4 tegn | hvis contesten vil have feltet, gyldigt (f.eks. JN61); vil den have 6 tegn, logges QSO'en kun med Ctrl+Enter og giver 0 point, indtil du fuldfører den. På 50 MHz er 4 nok for stationer uden for Region 1 |
| Progressivo (Løbenummer) | kun cifre, højst 5 |
| Zona CQ (CQ-zone) | 1–40 |
| Zona ITU (ITU-zone) | 1–90 (i IARU HF også en forenings forkortelse) |
| Felt med liste | værdien findes i listen over tilladte værdier (provinser, stater, sektioner…) |

I UBA-contests (UBA DX, PSK63, Spring, ON Contest) blokerer en **UBA-sektion, der ikke er på listen**, ikke: QSO'en logges som skrevet, og under felterne vises «⚠ sezione … non in elenco — accettata come scritta» (sektion … ikke på listen — accepteret som skrevet); QSO'en kommer også med blandt de QSO'er, der skal gennemses (File › Verifica del regolamento (Filer › Kontrol af reglerne)). «XXX» (ikke-medlemmer) er på listen: ingen advarsel, men i UBA DX tæller den ikke som multiplikator. Belgiske specialkaldesignaler (OR, OS, OQ, OP0…) tæller som et selvstændigt præfiks, beregnet som i WPX (OR50UBA → OR50, OS0S → OS0).

Det samme gælder for stater, provinser og sektioner i ARRL-contests (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day og i QSO-parties: en forkortelse uden for listen logges som skrevet, med advarslen, men **giver ikke multiplikatoren**, før du retter den. Forkortelser for det samme sted tæller som én: PQ og QC, PEI og PE, NWT og NT, og næsten overalt NL og NF.

Hvis et felt ikke er i orden, logges QSO'en ikke: meddelelsen fortæller, hvad der er galt, og fokus går til feltet. **Ctrl+Enter** logger alligevel.

Er **udvekslingen ufuldstændig**, åbner Ctrl+Enter vinduet «QSO incompleto» (Ufuldstændig QSO): det fortæller, hvad der mangler, og at QSO'en sådan giver 0 point. **Salvalo lo stesso (S)** (Gem den alligevel (S)) lægger den i loggen med «(da completare)» (skal fuldføres), **Non salvarlo (N)** (Gem den ikke (N)) lader den falde, Esc går tilbage til felterne. I **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Indstillinger › Radio, keyer og lyd… › Ufuldstændig QSO) kan du vælge **Salva e consuma il numero** (Gem, og brug nummeret): så gemmes der straks uden spørgsmål. I ingen af tilfældene sendes der. En QSO, der skal fuldføres, gør ikke den gode, der køres bagefter, til en dobbelt; når du fuldfører den, får den sine point igen.

**Tvivlsomt kaldesignal.** Findes kaldesignalet ikke i databaserne, men et lignende gør, vises der under felterne, så snart du holder op med at skrive (eller forlader feltet), «… non è nel database; forse …» (… er ikke i databasen; måske …). Det er kun en advarsel: den stopper ikke Enter.

**Ukendt land og portable stationer.** Under felterne kan der også stå «paese sconosciuto: controlla il nominativo» (ukendt land: kontrollér kaldesignalet), når cty.dat ikke genkender det, og «già collegato come IK1ABC alle 12:34» (allerede kørt som IK1ABC kl. 12:34), når stationen allerede er i loggen med eller uden /P, /QRP, /M eller /A. De slås fra i **Tasto Invio** (Enter-tasten) (kapitel 15).

Derefter er der de **bløde advarsler**, som kræver et Enter til:

- lokator forskellig fra den, der er kendt for det kaldesignal (uden for VHF-contests; for VHF se nedenfor);
- løbenummer meget højere end dem, der er modtaget de sidste to timer (der skal mindst 10 QSO'er til);
- frekvens uden for alle bånd («… kHz è fuori da ogni banda: nel log andrebbe nei …» (… kHz ligger uden for alle bånd: i loggen ville den komme under …)).
- umulig rapport (f.eks. 95);
- kaldesignal, der kun er halvt skrevet (f.eks. «IK8?»);

- IOTA: reference, der ikke findes på listen, hører til et andet DXCC-land end kaldesignalet eller afviger fra den, der er kendt for kaldesignalet (fra loggen, call history, et cluster-spot eller landet).

Ved første Enter vises advarslen (i gult, med «Invio di nuovo per registrare», Enter igen for at logge); ved andet Enter logges QSO'en.

**VHF-contests: lokator skal bekræftes.** I contests med udveksling af lokator (fra 50 MHz og op), hvis den modtagne lokator ikke stemmer med den fra den forrige QSO med samme station i denne log, fra call history eller fra databaserne (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), vises der før logning et lille spørgsmål, for eksempel «JN61FW atteso (call history): registro JN61FX?» (JN61FW forventet (call history): log JN61FX?). **Enter** = Ja, QSO'en logges med den skrevne lokator; **Esc** = Nej, du går tilbage til lokatorfeltet for at rette den. Er stationen kendt i flere felter, og den skrevne lokator er en af dem, spørges der ikke. Usædvanlige afstande meldes ikke under trafikken, kun i kontrollen af reglerne.

**Lokator og land.** Kendes der i det felt ingen stationer fra det land, vises der under felterne for eksempel «JN41: qui non si conoscono stazioni DL» (JN41: her kendes ingen stationer fra DL). Den stopper ikke Enter; i contests via Månen er den der ikke.

**Lokator aldrig hørt.** Logger du med lokatoren stadig i gråt, altså foreslået af programmet, bliver QSO'en markeret «(loc. non confermato)» (lok. ikke bekræftet). For at bekræfte den går du gennem feltet med Mellemrum, Tab eller Enter, før du logger; bagefter bruger du **Locatore confermato** (Lokator bekræftet) (Ctrl+højreklik på QSO'en) eller fjerner mærket i **Modifica QSO** (Rediger QSO). Mærket bliver i din log: det kommer ikke med i de filer, der indsendes.

### IOTA: gruppe og multiplikator i den anden mode

I contests med IOTA-feltet (RSGB IOTA):

- når feltet har en reference, viser første linje under felterne **reference · gruppenavn** (f.eks. «EU-017 · Eolie (Aeolian) Islands»); IOTA-listen skal ligge i mappen `dati` (kapitel 2);
- når kaldesignalet er skrevet, udfyldes det tomme IOTA-felt selv med den forventede reference: først den fra contestens log, så call history, så det seneste cluster-spot med referencen i kommentaren, til sidst DXCC-landet, hvis det svarer til én enkelt IOTA-gruppe (f.eks. G = EU-005). Retter du den, bliver din stående;
- advarsler med gult: reference findes ikke, hører til et andet DXCC-land, afviger fra den forventede;
- i contests, hvor samme multiplikator tæller pr. bånd **og pr. mode** (IOTA: CW og SSB), vises der, hvis referencen er kørt i den ene mode og ikke i den anden, for eksempel «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 kørt i CW på 20 m, mangler i SSB): så er det tid til at bede om QSY til fone eller huske det, når stationen går over på SSB.

### Kommandoer i kaldesignalfeltet

Skriv og tryk Enter:

| Skriv | Hvad sker der |
|---|---|
| en frekvens i kHz (f.eks. `14025.3`) | QSY til den frekvens |
| en frekvens under 1000 (f.eks. `025.3`) | QSY inden for samme bånd: de aktuelle MHz bevares |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | skift af mode |

### Dobbelte, multiplikatorer og pointtal

Pointtallet genberegnes automatisk ved hver QSO, ændring eller sletning. Dobbelte forbindelser bliver i loggen med «(dupe)» og tæller nul.

**/MM-stationer i CQ WW (CW, SSB og RTTY).** Maritime mobile har intet land: de tæller kun som zonemultiplikator, aldrig som land, uden advarsler. Zonen er den, du modtager (zonen for hjemmekaldesignalet foreslås ikke og sammenlignes ikke med cty.dat); point tælles efter kontinentet for den zone (I2XYZ/MM i zone 15 giver 1 point for en italiener, ikke nul som samme land). Zoner, der ligger på to kontinenter (20, 28, 40), og en /MM uden zone tæller som andet kontinent. I WPX ændrer /MM ikke præfikset. Det sendte løbenummer er det højeste allerede sendte + 1, så efter en sletning gentages det ikke. Om det er fortløbende eller fra 001 på hvert bånd, afgøres af contestens regler (IARU R1 VHF/UHF/µW og næsten alle VHF-contests med km: pr. bånd; Field Day di Ferragosto: fortløbende). I nogle contests afhænger det af **kategorien**: i CQ WPX multi-two og multi-multi, i ARI DX og Russian DX multi-multi, i OK-OM DX multi-two og i Trans-Tasman multi-multi begynder det forfra fra 001 på hvert bånd, i de andre kategorier er det fortløbende. Valget kan ses i **Impostazioni › Dati e categoria di questo contest** (Indstillinger › Data og kategori for denne contest), rækken «Progressivo» (Løbenummer).

### Rettelser i loggen

| Handling | Sådan |
|---|---|
| Redigere en QSO | dobbeltklik på linjen, eller **Modifica › Modifica QSO selezionato (o l'ultimo)** (Rediger › Rediger valgt QSO (eller den sidste)) |
| Slette en QSO | Del på linjen, eller **Modifica › Cancella QSO selezionato** (Rediger › Slet valgt QSO); programmet beder om bekræftelse |
| Fortryde den seneste ændring | **Ctrl+Shift+Z**, eller **Modifica › Annulla ultima modifica al log** (Rediger › Fortryd seneste ændring i loggen) |
| Rydde indtastningslinjen | **Alt+W** |
| Give et kaldesignal det rigtige land | Ctrl+højreklik på QSO'en i loggen, **… è di…** (… er fra…) |

**Før der slettes**, fortæller et vindue, hvilken QSO det er, og hvad du mister (multiplikatorer og point): **Cancella (C)** (Slet (C)), **Non contare, X-QSO (N)** (Tæl ikke, X-QSO (N)), **Annulla (A)** (Annuller (A)). Enter og Esc annullerer. Spørgsmålet slås fra i **Modifica › Chiedi prima di cancellare** (Rediger › Spørg før sletning).

Vinduet **Modifica QSO** (Rediger QSO):

| Felt | Hvad det gør |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (UTC-tid) | tidspunkt for QSO'en |
| Frequenza (Frekvens) | i kHz (14025.0) eller i MHz (14.025); båndet genberegnes ud fra frekvensen |
| Modo (Mode) | QSO'ens mode; ved skift fra CW til SSB bliver standardrapporterne 599 til 59 og omvendt, også i den sendte udveksling |
| Nominativo (Kaldesignal) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Modtaget: RST, Modtaget: Locator, …) | et felt for hvert element i contestens udveksling (som de separate ADIF-felter: RST_RCVD, SRX, GRIDSQUARE…); har QSO'en ekstra værdier, vises **Ricevuto: altro** (Modtaget: andet) |
| RST inviato (Sendt RST) | ændrer du den uden at røre den sendte udveksling, opdateres udvekslingen også (RST_SENT i ADIF) |
| Progressivo inviato (Sendt løbenummer) | hvis du ændrer nummeret og ikke rører den sendte udveksling, opdateres udvekslingen også |
| Scambio inviato (Sendt udveksling) | som den vises i Cabrillo (f.eks. 599 015) |
| Trasmettitore (Sender) | kun i kategorier med to signaler: hvem der kørte QSO'en, TX1 eller TX2 (run eller mult); det er den sidste kolonne i Cabrillo |
| Registrato col CAT perso (Logget uden CAT) | kun i de QSO'er: fjern mærket, når du har kontrolleret bånd og frekvens |
| Locatore non confermato (Lokator ikke bekræftet) | kun i de QSO'er: fjern mærket, hvis du virkelig har hørt den; ændrer du lokatoren, forsvinder det af sig selv |

Du redigerer en kopi: QSO'en i loggen ændres først med OK. Er tiden, frekvensen eller løbenummeret ugyldigt, forbliver vinduet åbent og siger, hvad der er galt; en umulig oplysning (zone 82, en provins, der ikke findes) kan beholdes med **Salva lo stesso** (Gem alligevel). Fortryd gælder for indtastninger, ændringer og sletninger foretaget, siden loggen blev åbnet; en QTC-serie, der er gemt samlet, fjernes på én gang, og det gør en import også. I multi-operatør fortryder du kun det, du har gjort på denne pc, og det når også de andre stationer. **Non contare (X-QSO)** (Tæl ikke): afkrydsningsfeltet i redigeringsvinduet (højreklik på rækken) eller punktet i menuen Modifica beholder QSO'en i loggen med 0 point og uden multiplikatorer; rækken viser «(non conta)», og i Cabrillo skrives den som `X-QSO:`, så modstationen ikke bliver «ikke i loggen». Stationen kan køres igen. `X-QSO:`-linjer fra en importeret Cabrillo tæller heller ikke. I EDI-filer skrives den som en `ERROR`-linje: 0 point, tiden og det nummer, du har sendt, bevares.

**Dette kaldesignal er fra…** Giver cty.dat en station det forkerte land (en ekspedition, et specialkaldesignal), så højreklik på spottet og vælg **… è di…** (… er fra…), eller brug Ctrl+højreklik på QSO'en i loggen: søg efter landet, og skriv CQ- og ITU-zone, hvis det er nødvendigt. Det gælder også med /P, /M og /QRP, for alle contests; point og multiplikatorer genberegnes med det samme. Med **Togli l'eccezione** (Fjern undtagelsen) bliver det igen som i cty.dat.

### Aktivitetstimer og pauser (Ctrl+O)

Mange regler begrænser enkeltoperatørens aktivitetstimer: CQ WPX 36 timer ud af 48, WAE 36 ud af 48, ARRL 10 m 36 ud af 48, Sweepstakes 24 ud af 30 (alle stationer), ARRL RTTY Roundup 24 ud af 30 med højst to pauser, NAQP 10 ud af 12, IOTA 12 ud af 24 i 12-timers-kategorien, CQ WW og WPX «Classic» 24 ud af 48, VHF «6 timer» i højst to perioder. CQ WW, ARRL DX og IARU HF har ingen grænser. **Visualizza › Ore di attività e pause** (Vis › Aktivitetstimer og pauser) (Ctrl+O) viser, for den kategori der er valgt i *Dati e categoria di questo contest* (Data og kategori for denne contest):

- reglerne: maksimale timer, mindste pause, største antal pauser eller perioder, 10-minutters-reglen og båndskift pr. time i multi, med kilden i reglerne (grænser, der endnu ikke er bekræftet, er markeret som foreløbige);
- med store tal de brugte timer, dem der er tilbage (grøn, orange under 30 minutter, rød når de er brugt op), den igangværende pause og hvor meget pause du stadig skal holde for at nå slutningen;
- contestens tidslinje: aktivitet i blå, gyldige pauser i grøn, for korte huller (som tæller som aktivitet) i orange, anmeldte pauser over bjælken, «nu» i rød;
- listen over strækninger uden QSO, med dem der gælder som pause og dem der ikke gør;
- rådene: hvornår timerne slipper op, hvis du kører uden at stoppe, hvor mange pauser der er tilbage, de tidspunkter på døgnet med færrest QSO'er indtil nu (de bedste at holde pause i).

**Sådan tælles der.** Som logcheckerne gør, er hvert minut med mindst én QSO (eller én QTC i WAE) aktivitet; en række minutter uden QSO er kun en gyldig pause, hvis den når minimumslængden, ellers tæller den som aktivitet. Lad derfor ét minut mere end minimum gå mellem to QSO'er: for en pause på 60 minutter, efter en QSO kl. 12:00 den næste kl. 13:01 eller senere (12:00 → 13:00 giver kun 59 frie minutter). Tiden før første QSO og efter den sidste er pause; i Stew Perry tæller også de minutter som aktivitet, hvis hullet er kortere end 30 minutter. I ARRL RTTY Roundup gælder kun de to længste pauser. Hvis du overskrider grænsen, fortæller programmet fra hvilket tidspunkt og hvor mange QSO'er der risikerer ikke at tælle (mange regler tæller kun de første timer). Det er kun en advarsel, undtagen i VHF-kategorierne på 6 timer (herunder): du kan fortsætte med at logge, og de ekstra QSO'er bliver i loggen og i pointtallet (også i Sweepstakes, 24 timer ud af 30): det er log checkeren, der afgør det.

**VHF-kategorier på 6 timer** (Trofeo ARI 59 og 60, Marconi 59, IARU 6H og lignende). Tiden begynder med den første QSO og kan ikke vælges: den første pause, der er lang nok, gælder, målt fra en QSO til den næste. Her bliver QSO'er kørt efter de 6 timer i loggen, men giver 0 point. I Marconi er de 6 timer i træk, pauserne medregnet. Hvor timerne tælles bånd for bånd (Trofeo ARI, Marconi, IARU 6H), tæller også vinduet og advarslerne hvert bånd for sig: vinduet viser det aktuelle bånd, eller båndet for den seneste QSO, og skriver hvilket. I kontrollen af reglerne står båndet forrest på linjen, f.eks. «2 m: …».

**Classic-pointtal.** Hvis kategorien har overlayet CLASSIC (CQ WW, CQ WPX), vises under pointtallet «Classic (prime 24 h di attività)» (Classic (første 24 timers aktivitet)) med pointtallet for kun de første 24 timers aktivitet, talt som ovenfor med pauser på mindst 60 minutter: reglerne siger, at hvis loggen har flere, tæller kun de første 24. Har du overskredet dem, siger rækken, fra hvilket klokkeslæt QSO'erne ikke tæller til Classic; det normale pointtal er stadig hele loggens. Samme række findes i oversigten og i kontrollen af reglerne.

**FT4 Field Day, 12-timers kategorier.** Vælg 12-HOURS under «Tid»: programmet tæller selv de 12 UTC-klokketimer med flest point, også når de ikke følger efter hinanden; ved siden af pointtallet står for eksempel «(12/20 h)».

**Anmeldte pauser.** «Inizio pausa» (Start pause) og «Fine pausa» (Slut pause) markerer den pause, du er i gang med; «Aggiungi pausa…» (Tilføj pause…) skriver en ind manuelt (`gg/mm hh:mm - gg/mm hh:mm`, eller bare `hh:mm - hh:mm`, med en note efter semikolonet). Programmet fortæller, om den er gyldig, for kort, eller om der er en QSO inde i den. Det er altid loggens minutter uden QSO, der tæller: at anmelde pausen tjener til at følge den. Contestens start udledes af reglerne og første QSO; med «Cambia inizio…» (Skift start…) vælger du den selv. I contests i runder eller på faste aftener gælder en start, du selv har skrevet, kun for sin egen runde, den på den dag med det nærmeste klokkeslæt: de andre bånd og de andre aftener beholder deres tider. **Prøve-QSO'er.** Hvis der ved starttidspunktet er få QSO'er i loggen (højst 30) fra de tre foregående timer, spørger programmet, om de skal arkiveres, så du begynder igen fra 001; en fuld kopi af loggen bliver i logmappen i en fil `.prova-….yalog`. Vinduet tager ikke fokus, så du kan skrive videre. Hvis reglerne ikke angiver tidspunktet, kommer spørgsmålet først, når du har valgt det med «Cambia inizio…».

**Igangværende pause.** I contests med en timegrænse vises der efter 10 minutter uden QSO ved siden af uret for eksempel «Pausa 0:42, valida alle 04:01» (Pause 0:42, gyldig kl. 04:01); når den gælder, bliver det til «già valida» (allerede gyldig). Genoptager du i de sidste 20 minutter, før den gælder, og har du brug for den pause, advarer programmet, og kommandoen udføres ikke: gentag den for at genoptage, Esc for at blive på pause. Er du allerede i gang med at kalde, spørger det ikke om noget.

**Tider på båndet.** Har din kategori 10-minutters-reglen eller et højeste antal skift pr. time, står der ved siden af uret «20 m: libero alle 14:13» (20 m: frit kl. 14:13) og «cambi 9/10» (skift 9/10): det gælder også for enkeltoperatører (for eksempel i EUHFC, hvor også skift af mode tæller). Med orange er du ved grænsen, med rødt er en QSO nu imod reglerne; flytter du dig for tidligt, fortæller en advarsel hvorfor. Med én pc blokeres sendingen ikke; med flere stationer på netværket gør den, undtagen mikrofonen (kapitel 12, **TX VIETATO** (TX FORBUDT)).

Begge tællinger og deres advarsler slås fra i vinduet for aktivitetstimer (Ctrl+O).

**CQ Bande Basse Italia, 160 m.** Reglerne tillader højst 10 minutter fra første QSO på 160, derefter 10 minutters pause; en QSO på et andet bånd afslutter sessionen. Ved siden af uret står nedtællingen («160 m: indtil 18:42» eller «160 m: pause indtil 18:53»), med en advarsel 2 minutter før slutningen. En QSO under pausen kan logges, men programmet advarer; det siger det også, hvis du går til 160 m, før pausen er slut. Det modtagne MDXC-nummer skrives i det tredje felt: det giver 10 point (20 for IQ og IY).

Når der er 30 og 10 minutters aktivitet tilbage, og når de er brugt op, vises en advarsel i den nederste bjælke (den slås fra i samme vindue).

**Pc'en holdes vågen.** Under contesten, med loggen åben, går pc'en ikke i dvale, og skærmen forbliver tændt; når contesten er slut, eller programmet er lukket, bliver alt som før. Det er slået til som standard og slås fra i dette vindue. På Linux kræves `systemd-inhibit`, på Mac `caffeinate`, som normalt allerede er der; på Linux og Mac er det endnu ikke afprøvet.

**Ur.** Ved start og derefter hver time spørger programmet en NTP-server om tiden (pool.ntp.org, derefter time.google.com) og advarer, hvis pc'ens ur går mere end 2 sekunder forkert, og siger hvor meget: synkronisér tiden i styresystemet, helst før contesten, fordi QSO-tiderne kommer fra pc'en. Pc'ens tid ændres ikke. Kontrollen slås fra, eller gentages med det samme, i vinduet for aktivitetstimer; er der intet netværk, eller er UDP-port 123 lukket, siger programmet det én gang: sammenlign selv tiden.

### Kontrol af reglerne og QSO'er, der skal gennemses

**File › Verifica del regolamento** (Filer › Kontrol af reglerne) kontrollerer loggen før indsendelse: kategori, effekt sendt i udvekslingen over kategoriens maksimum (ARRL DX uden for W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Sendt effekt 1000 W, kategori LOW (maks. 100 W))), QSO'er, der ikke er tilladt eller uden for segmentet, aktivitetstimer og pauser, Classic-pointtal hvis angivet, 10-minutters-reglen og båndskift (talt pr. sender, og også pr. mode hvor reglementet siger det), løbenumre, der ikke stiger, hvor og hvornår loggen skal sendes. Nedenunder er listen over **QSO da rivedere** (QSO'er, der skal gennemses), én pr. række med årsagen:

- kaldesignal, der ikke er i MASTER.SCP (for /P, /MM og lignende gælder også hjemmekaldesignalet): «unico, non in MASTER.SCP» (unik, ikke i MASTER.SCP), hvis du kun har kørt det én gang, ellers hvor mange gange;
- uden indlæst MASTER.SCP alle unikke kaldesignaler;
- CQ- eller ITU-zone forskellig fra den forventede: fra call history, eller fra cty.dat i lande med én zone (for USA, Canada, asiatisk Rusland, Australien, Brasilien og de andre lande med flere zoner kun fra call history). /MM-stationerne i CQ WW sammenlignes ikke.
- VHF-contests (ikke dem via Månen): afstand over det sandsynlige maksimum for båndet og moden, «spesso un locatore copiato male» (ofte en forkert noteret lokator). Maksimum i telefoni og CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 og 9 cm 1000, 6 og 3 cm 900, 24 GHz 600, millimeterbølger 400–200; med FT8/FT4 og meteor scatter (MSK144, JT6M, FSK441) lidt mere (2 m: 2500 og 2400 km). 6 m (Es, F2) kontrolleres ikke.
- ARRL 160 m: ARRL/RAC-sektion, der ikke passer med kaldesignalets område (f.eks. W1ABC, der sender STX; KH6 = PAC, KL7 = AK, KP4 = PR eller VI, VE3 = ONE/ONN/ONS/GH). Under QSO'en vises samme advarsel under felterne («— accettata come scritta» (accepteret som skrevet)), og QSO'en logges, som den er: i USA må man køre uden for sit eget område, den bærbare «W1ABC/5» gælder for område 5.
- værdi accepteret uden for listen (f.eks. «sezione QQQ non in elenco» (sektion QQQ ikke på listen), eller en powiat i SP DX RTTY, der ikke er på den officielle liste);
- QSO logget uden CAT: «controlla banda e frequenza» (kontrollér bånd og frekvens);
- QSO kørt i multi-operatør, mens reglen forbød at sende: «controlla i cambi di banda» (kontrollér båndskiftene) (kapitel 12);
- mode, der ikke er med i contesten: 0 point;
- bånd, eller mode på det bånd, som reglementet ikke tillader;
- QSO'er, der skal fuldføres, med det, der mangler, og QSO'er kørt efter contestens slutning;
- lokator ikke bekræftet, og lokator, der ikke passer med landet;
- umulig rapport og ufuldstændigt kaldesignal;
- ukendt land, og samme station kørt med og uden /P, /QRP, /M eller /A;
- zone, provins, sektion, ø eller locator, der afviger fra det, samme station har sendt i de andre QSO'er: «Zone 04, i de andre QSO'er 05»;
- et kaldesignal kørt kun én gang og næsten magen til et, der er kørt flere gange: «ligner K5ZD, kørt 3 gange».

**ARRL 10 m, blandet udveksling.** W/VE og XE (også KH6 og KL7) sender stat eller provins, DX-stationer et løbenummer. Sender en DX-station en forkortelse, eller en W/VE/XE et tal, logges QSO'en som skrevet, med en advarsel under felterne («… — accettato come scritto» (… — accepteret som skrevet)), der ikke blokerer; kontrollen af reglerne siger, hvor mange der er. QSO'en giver sine point; et tal i stedet for staten giver ingen multiplikator, mens multiplikatoren for en DX-station alligevel kommer fra kaldesignalet.

**QTC i WAE.** Kontrollen af reglerne og kontrollen af Cabrillo siger også, om en QTC, du har sendt, er forskellig fra QSO'en, som den er i loggen nu («mandato «0648 DL1ABC 12», nel log adesso «0648 DL1ABD 12»» (sendt … , i loggen nu …)), eller om den QSO ikke længere er der. I filen bliver QTC'en stående, som den faktisk blev sendt.

**Dobbeltklik** på en række åbner **Modifica QSO** (Rediger QSO); efter OK opdateres listen. Rigtige kaldesignaler bliver, som de er: listen bruges til at kontrollere dem igen, den fjerner ingenting.

I WAE følger listen over **QTC da rivedere** (QTC'er, der skal gennemses), én række pr. serie: tidspunkt uden for contestperioden; kaldesignal i en modtaget række, der ikke er i MASTER.SCP (hvis indlæst); ufuldstændig serie (færre rækker end angivet i «n/m») eller række uden tidspunkt, kaldesignal eller nummer; nummerering af dine egne serier sprunget over, gentaget eller baglæns, og serie fra samme station modtaget to gange; mere end 10 QTC'er med samme station; QSO rapporteret til stationen selv; QTC i den ikke-tilladte retning (EU-EU, eller DX-DX i CW/SSB).

## 6. Makroer F1–F12

Tasterne F1–F12 (eller knapperne til højre for indtastningslinjen) sender makroen for den aktuelle mode: CW, RTTY (også PSK og de andre digitale modes) eller talebeskeden i SSB, FM og AM. På knappen vises makroens etiket.

**Højreklik på en knap**: et lille vindue åbnes med beskeden for den tast, i den aktuelle mode og det aktuelle sæt; **Tutte le macro…** (Alle makroer…) åbner det fulde vindue.

**Forskellige beskeder i S&P.** Hver tast kan have sin egen besked til S&P, i CW, RTTY og telefoni. Den er valgfri: er den tom, gælder RUN-beskeden i S&P, og som standard er de alle tomme. For at skrive den går du i S&P og højreklikker på knappen: **Messaggio di RUN…** (RUN-besked…) åbner den til RUN, **Togli la versione S&P** (Fjern S&P-versionen) går tilbage til den fælles besked. Knapperne med en S&P-besked er i *kursiv*. Har F1 i S&P en besked uden «CQ» (for eksempel `QRL?`), går den ikke i RUN. QTC-beskederne er ét enkelt sæt.

### Standardmakroer

| Tast | CW | RTTY | SSB (etiket) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Udveksling) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (Mit call) |
| F5 | `!` | `!` | Suo call (Hans call) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** er en besked uden tast: ESM sender den, når kun lokatoren mangler. I CW og RTTY skrives den i **Controlla i messaggi** (Kontrollér beskederne) (herunder) eller i beskedvinduet, rækken **ESM: manca il locatore** (ESM: lokatoren mangler); i telefoni er den en WAV-fil, som vælges dér.

### Kontrollér beskederne

Hver gang du begynder på en ny contest, åbnes **Controlla i messaggi** (Kontrollér beskederne) efter grunddataene. Der er en fane for hver af contestens modes: til venstre, hvordan hver besked er skrevet, til højre, hvordan den kommer i luften, med et kaldesignal som eksempel. Her sendes der intet.

- Problemerne er markeret med ⚠: CQ tom eller uden dit kaldesignal, udveksling tom eller manglende, ukendt kommando i krøllede parenteser, WAV-fil, der ikke findes længere.
- I CW og RTTY retter du teksten dér; i telefoni afspiller **▶** filen, uden PTT.
- I contests med lokator er den sidste række, **ESM**, beskeden «LOC?».
- **Vanno bene, comincia** (De er i orden, begynd) (også Enter) gemmer; **Tutte le macro…** (Alle makroer…) åbner det fulde vindue; **Chiudi senza cambiare** (Luk uden at ændre) lader alt være, som det var.

### Variabler

| Variabel | Bliver til |
|---|---|
| `*` eller `{MYCALL}` | dit kaldesignal |
| `!` eller `{CALL}` | kaldesignalet i feltet |
| `#` eller `{NR}` | løbenummeret, der skal sendes (3 cifre) |
| `{EXCH}` | udvekslingen, der skal sendes ifølge contesten; rapporten er den i feltet **RST tx** |
| `{LOC}` | din lokator |
| `{WIPE}` | sender ikke: rydder indtastningslinjen |
| `{SPOT}` | sender ikke: sender et spot af kaldesignalet i feltet på den aktuelle frekvens til clusteret |
| `{LOG}` | logger QSO'en efter beskeden, i CW, RTTY og tale. Med ufuldstændig udveksling sender den ikke og advarer; med tomt kaldesignalfelt sender den kun beskeden |
| `<` og `>` (kun CW) | hastighed +2 eller −2 WPM fra det punkt; ved beskedens slutning vendes tilbage til den, der er valgt med PgUp / PgDn, også hvis du har ændret den i mellemtiden |
| `{CR}` (kun RTTY) | linjeskift på det punkt |

I CW bliver 599 altid til 5NN; i løbenummeret forkortes nuller og nitaller efter **Numeri tagliati in CW** (Forkortede tal i CW, kapitel 15). Zoner og de andre felter forbliver altid i cifre: i CQ WW sendes «5NN 15», også når QSO'ens løbenummer er samme tal som zonen. I ARRL DX uden for W/VE sendes effekten nøjagtigt, som du skriver den i *Potenza (W)* (Effekt (W)) i stationsdataene («5NN 100», «5NN 1000»): ingen automatisk 1K eller KW og ingen forkortede tal; foretrækker du «KW» eller «1TT», så skriv dem i makroerne.

Standardmakroerne har ikke `{LOG}`: vil du bruge det, så skriv det sidst i hilsenbeskeden, for eksempel F3 = `TU * {LOG}`. Med ESM slået til logges QSO'en alligevel kun én gang.

### Automatisk linjeskift i RTTY

I RTTY-sektionen af makrovinduet findes **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Automatisk linjeskift — Linjeskift før og efter hver RTTY-makro (anbefales)), slået til som standard. Hver makro starter på en ny linje og slutter med et linjeskift, som i MMTTY og i contestprogrammer: modtageren ser hver overgang på sin egen linje. Slået fra sendes kun teksten efterfulgt af et mellemrum.

### Import af makroer fra N1MM

**File › Importa › Macro N1MM (.mc)…** (Fil › Importér › N1MM-makroer (.mc)…) læser en eller flere `.mc`-filer. Tasterne F1–F12 fra de to sektioner, RUN og S&P, bruges; S&P-taster, der er magen til dem i RUN, kopieres ikke. Gruppen bestemmes således: fil med WAV eller med «SSB» i navnet → talebeskeder; «Digi» eller «RTTY» i navnet, eller `{TX}` i teksten → RTTY; ellers CW. N1MM's variabler konverteres (`{SENTRST}` → 599, `#` → `{NR}`); dem, som YA-CONTEST ikke kender, fjernes.

## 7. CW

### Sending

Keyeren vælges i **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Indstillinger › Radio, keyer og lyd › CW-nøgling):

| Valg | Sådan sendes der |
|---|---|
| none | ingen keyer |
| winkeyer | WinKeyer på den valgte port; hastighed, vægt og PTT-tider (for det aktuelle bånd) kommer fra YA-CONTEST |
| dtr / rts | DTR- eller RTS-linje på en seriel port (også den samme som CAT, med den interne bro) |
| audio | CW-tone til radioens lydindgang, som bliver i USB/AM/FM; beskeder, der trykkes frem lige efter hinanden, sættes i kø |
| cat | CW'en genereres af radioen via CAT, hvis Hamlib tillader det |

Med DTR/RTS bruges der ikke separat PTT, hvis PTT bruger samme linje som keyeren.

**Hastighed.** PgUp / PgDn: ±2 WPM, straks også på keyeren (fra 10 til 60 WPM). Hastigheden gemmes. I makroerne ændrer `<` og `>` den for et stykke; trykker du på PgUp eller PgDn under det stykke, bevares forskellen.

**CW via CAT.** YA-CONTESTs hastighed sendes også til radioens keyer, hvis den accepterer kommandoen; ellers gælder den, der er indstillet på radioen. **Yaesu**-radioer (f.eks. FTDX10, FT-891) sender kun hele ord: det, du skriver på CW-tastaturet, sendes ved mellemrummet eller efter en kort pause, og hvert ord venter, til det forrige er færdigt. Icom, Kenwood og Elecraft tager også ét bogstav ad gangen. **CW-tastatur via CAT** (Indstillinger › Radio, keyer og lyd) vælger: automatisk, bogstav for bogstav, hele ord. Hvis noget ikke virker, så slå **Detaljeret logfil** til: filen `dettaglio.log` i diagnosemappen viser, hvad der er sendt, hvornår og med hvilken fejl.

**Vægt.** **Peso del CW** (CW-vægt): 50 = normal (streg = 3 prikker), højere = tungere tegn, fra 25 til 75. Gælder for DTR/RTS, WinKeyer og audio.

**Esc** stopper sendingen straks, uanset hvor fokus er.

Den sendte tekst vises med rødt i panelet **Testo ricevuto** (Modtaget tekst), på en ny linje, **tegn for tegn, mens den sendes** (med WinKeyer og med keyeren på DTR/RTS; med CW via CAT det hele ved start), når panelet er synligt (CW med dekoderen tændt). Hvis du afbryder med **Esc**, kan du se, hvor langt den nåede.

### CW-tastatur (Ctrl+K eller Alt+K)

Kun i CW. **Ctrl+K** eller **Alt+K** åbner det lille vindue **Tastiera CW** (CW-tastatur):

- ved åbning aktiveres PTT (efter kontrol af multi-operatør og forstærker);
- hvert tegn, du skriver, sendes straks (med CW via CAT på Yaesu hvert ord); sletning kalder ikke det allerede sendte tilbage;
- **Enter**, eller igen **Ctrl+K** / **Alt+K**, lukker vinduet efter det sidste tegn i køen og slipper PTT;
- **Esc** stopper sendingen straks og lukker, også mens der ventes på det sidste ord;
- den sendte tekst vises med rødt i Testo ricevuto, mens den sendes.

I RTTY flytter **Ctrl+K** / **Alt+K** i stedet markøren til panelet med fri tekst (se kapitlet om RTTY).

Der kræves en konfigureret CW-keyer; i en anden mode siger programmet «Tastiera CW: passa prima in CW» (CW-tastatur: skift først til CW).

### Modtagelse: dekoder og vandfald

Med **Decodificatore CW** (CW-dekoder) slået til (standard) viser panelet **Testo ricevuto** i CW-mode den tekst, der er dekodet fra radioens lydindgang, med det **vandrette vandfald** ovenover. Dekoderen stammer fra CWKey af IZ0JNY.

- Dekoderen låser på signalet inden for det CW-filter, der læses fra radioen (hvis radioen ikke oplyser det, bruges værdien i **Filtro CW della radio** (Radioens CW-filter), standard 500 Hz), omkring **Pitch CW** (CW-pitch, standard 600 Hz) og følger det.
- **DeepCW** (neuralt netværk af e04, porteret af IZ0JNY) kopierer svage signaler og signaler med QSB meget bedre, med ca. 2 sekunders forsinkelse på teksten; hastighed og låsning forbliver den klassiske dekoders. Den findes ikke i pakken til Windows 7.
- Panelets statuslinje viser hastighed (med «~», så længe den ikke er låst), dekodet frekvens, pitch, SNR og om DeepCW er aktiv.

**CW-vandfaldet.** Tiden løber fra venstre mod højre (nutiden til højre), frekvensen er lodret. Båndet med det dekodede signal er fremhævet, og nedenunder vises de dekodede bogstaver, justeret efter tegnene.

| Mus | Virkning |
|---|---|
| klik på et spor | med radioen tilsluttet flytter radioen sig til signalet, som lander på pitch (zero beat); uden radio flytter dekoderen til den frekvens |
| højreklik på et spor | split: sendefrekvensen går til det klikkede signal, modtagelsen bliver, hvor den er; højreklik på pitch-linjen = split slået fra |
| scrollhjul | synlige sekunder (fra 3 til 20): færre sekunder = ruller hurtigere og tegnene er bredere |
| Ctrl + scrollhjul | intensitet |
| Shift + scrollhjul | hvidt for stærke signaler: ved 0 stopper skalaen ved grønt |

Rullemenuen i panelets titel vælger de synlige sekunder: 3, 5, 8, 10, 15, 20 s (standard 10); valget huskes.

Den dekodede tekst viser ikke klokkeslæt; med UTC-tider gemmes den i filen `log/decodifica_AAAAMMGG.txt`.

**Kaldesignaler fra dekoderen.** Programmet læser den dekodede tekst og finder kaldesignalet, også når det kommer «klistret sammen», som det sker med rigtige signaler: i «CQCQW3RJ W3R J W3RJ» skiller det det foranstående CQ fra, samler brudte stykker («W3R J» → W3RJ) og beholder den form, der gentages oftest. Et kaldesignal gælder, hvis det er kommet to gange eller efter CQ, TEST, DE eller QRZ; MASTER.SCP, call history og loggen bekræfter det (et, som databaserne ikke kender, skal både være gentaget og komme efter CQ). Når det genkendes, bliver kaldesignalet **grønt** i den modtagne tekst (klik på «CQCQW3RJ» sætter W3RJ i feltet), under feltet og øverst i check partial vises **«Dal decodificatore: W3RJ (CQ)»** (Fra dekoderen) (klik = i feltet), og i bandmappet opstår et **SKM**-spot på dets frekvens. I **S&P** kommer kaldesignalet selv i feltet, hvis det er tomt (afkrydsningsfeltet **Nominativo dal decodificatore** (Kaldesignal fra dekoderen), slået til som standard; aldrig for en dobbelt); i **RUN** røres feltet ikke: ét klik er nok. Efter en QSY på mere end 150 Hz starter det forfra.

**Lyd-skimmer (modtagerens pasbånd).** Med feltet slået til (standard) går den samme lyd fra radioen også til en skimmer, der dekoder **alle CW-signaler i filteret på én gang** (fra 200 til 3200 Hz tone, op til 8 signaler, de stærkeste først, selv kun 70 Hz fra hinanden), ikke kun det på pitch. Kaldesignaler, der kalder **CQ eller TEST** (f.eks. «CQ IZ0JNY», «TEST IZ0JNY») eller gentages, kommer i bandmappet som **SKM**-spots (lyseblå rombe, «SKM nn wpm») på den sande frekvens: dial + (tone − pitch), omvendt i CW-R. På HF kommer den, der svarer en anden station, ikke med; det ændres i **Filtri › Skimmer: anche chi è in QSO** (Filtre › Skimmer: også dem, der er i QSO) (kapitel 11). For at se flere hjælper et bredt filter (2,4–3 kHz): det særskilte filter til CW er som standard 600 Hz og kan gøres bredere med Ctrl+Shift+F eller i indstillingerne (kapitel 10); mens der sendes, lytter skimmeren ikke, og ved hver QSY starter den forfra. Panelets statuslinje viser, hvor mange kanaler der er åbne, og hvor mange spots den har givet. Den klarer rene signaler godt fra ca. 5 dB over støjen i 500 Hz (ca. 10 dB i sin 31 Hz-kanal), også ved 38 WPM; med QRM, kraftig QSB eller uregelmæssig håndnøgling kan den miste eller fejllæse tegn, derfor gælder kun det, der gentages eller følger efter CQ/TEST.

**Dekodning styret af MASTER.SCP og call history.** Med afkrydsningsfeltet slået til som standard (Impostazioni › Radio, keyer e audio (Indstillinger › Radio, keyer og lyd), gælder for CW og RTTY) sammenlignes kaldesignalerne fra dekoderen og skimmerne med dem, man forventer at høre: MASTER.SCP/Master.dta, call history, kaldesignaler allerede i loggen og dem i band map (de to sidste vejer mest). Sammenligningen tager højde for modens typiske fejl: i CW prikker og streger byttet om, tabt eller ekstra (E↔T, S↔H, H↔5), et falsk E eller T foran eller bagved, et tegn delt i to eller to slået sammen (W → AT), et ikke genkendt tegn «*»; i RTTY det tabte bogstav/tal-skift (DLQABC → DL1ABC) og forkerte bits i koden; i begge ord klistret sammen af det tabte mellemrum («DL1ABCTEST»). Flere kopier af samme kaldesignal med forskellige fejl lægges sammen. Reglerne: et læst kaldesignal, der allerede er på en liste, **ændres ikke**, medmindre beviserne er langt stærkere; et med den rigtige form, men som ikke er på nogen liste (en **ny station**), forbliver som det er, med **«?»**, og rettes kun, hvis kandidaten allerede er i loggen eller i band map; en tekst, der ikke er et kaldesignal («TDL1ABC», «W*WP»), rettes kun, hvis kandidaten klart er den mest sandsynlige. Den **modtagne tekst omskrives aldrig**: i vinduet står den dekodede; forslaget «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» (Fra dekoderen: DL1ABC (CQ · læst TDL1ABC)) viser den læste tekst ved siden af; et **usikkert** kaldesignal vises med **«?»** og svagere, og i S&P går det kun af sig selv i feltet, hvis det er kommet ens flere gange uden rettelser (ny station), aldrig hvis det er en usikker rettelse; i band map står et usikkert SKM-spot i kursiv med «?» og «forse …» (måske …, det mest sandsynlige alternativ), et rettet har «letto …» (læst …) i kommentaren. I RTTY fremhæves kaldesignaler, der kaldes efter CQ/TEST/DE/QRZ eller gentages (også inde i { }-ordene fra Repeat Match), og foreslås som i CW, men feltet udfyldes ikke af sig selv. I contests, der forbyder databaser (f.eks. WRTC), bruges kun loggens kaldesignaler. Målinger på testbænken (`YaBench calls`, syntetisk lyd med rigtige kaldesignaler fra MASTER.SCP, hvert femte fjernet fra listen som ny station): rigtige kaldesignaler i CW fra 52 til 55 % (58 % med band map), i RTTY med DeepRTTY fra 66 til 68 % (73 % med band map; ved −12 dB fra 24 til 34 %, 48 % med band map), intet rigtigt kaldesignal ændret til et forkert og ingen ny station ødelagt; detaljer i tools/bench/README.md.

## 8. RTTY

### Sending

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Indstillinger › Radio, keyer og lyd › RTTY-sending):

| Valg | Sådan sendes der |
|---|---|
| afsk | lydtoner (mark og space) til radioen, fra lydkortet, LAN-lyden eller TCI |
| fsk-dtr | FSK på DTR-linjen på en seriel port |
| fsk-rts | FSK på RTS-linjen |
| fsk-uart | FSK fra en seriel port ved 45,45 baud |

**Tono mark** (Mark-tone, standard 2125 Hz; til ældre radioer kan 1275 bruges) og **Shift** (standard 170 Hz) gælder for AFSK-sending og for modtagelse. De kan også ændres i RTTY-kolonnen (nedenfor, «Modtagelse»). Hamlib oplyser ikke radioens mark-tone: i FSK skal du her skrive den samme værdi som i radioens menu.

**FSK på DTR/RTS og delt port.** FSK-porten er den, der er valgt i **Porta FSK** (FSK-port); hvis den er tom, PTT-porten via linje, ellers CW-porten på DTR/RTS (f.eks. et interface på COM2), ellers CAT-porten. Så kan FSK, CW og PTT dele samme port. Hvis FSK er valgt, men linjen eller porten ikke er tilgængelig, **sender programmet ikke** og siger det: med radioen i RTTY ville AFSK-lyden kun give mark.

**Ritardo PTT → RTTY** (Forsinkelse PTT → RTTY, standard 150 ms): før det første tegn. I AFSK sendes mark-tonen, i FSK forbliver PTT aktiveret på mark; modtageren låser og mister ikke de første bogstaver. På et bånd med forforstærker i masten går forsinkelsen ikke under det valgte minimum (kapitel 10). I FSK sender radioen, så snart PTT sluttes: dér er en sequencer nødvendig.

Den sendte tekst vises med rødt i panelet **Testo ricevuto** (Modtaget tekst), på en ny linje, **mens den sendes**: i FSK tegn for tegn, som keyeren sender det, i AFSK efter sendingens timing (PTT-forsinkelser, mark-tone, ca. 165 ms pr. tegn ved 45,45 baud). En AFSK-besked, du trykker på, mens en anden er i luften, venter på sin tur. Med **Esc** stopper alt, også ventende beskeder, og ekkoet stopper, hvor sendingen stoppede. I filen `decodifica_AAAAMMGG.txt` er det markeret `[TX]`.

### Fri RTTY-tekst

Under den modtagne tekst findes, kun i RTTY, et panel på 2–3 linjer til at skrive fri tekst, som sendevinduet i MMTTY (kun én på små skærme):

| Tast | Hvad den gør |
|---|---|
| Enter, eller den røde knap **TX** i panelet | sender den skrevne tekst (med linjeskift før og efter, hvis afkrydsningsfeltet for RTTY-makroerne er slået til) og tømmer panelet |
| Shift+Enter | linjeskift i panelet, uden at sende |
| Esc | tømmer panelet |
| Ctrl+K, Alt+K | flytter i RTTY markøren til panelet |

**Send, mens jeg skriver** (valgfrit, makrovinduet, afsnittet RTTY): PTT sluttes ved det første tegn, og bogstaverne sendes straks uden at vente på Enter. **Enter** (eller **TX**) lukker efter det sidste, **Esc** stopper alt; efter 20 sekunder uden indtastning afsluttes sendingen af sig selv. Sletning kalder ikke det allerede sendte tilbage. I FSK sendes der, når du ikke skriver, hviletegn, som holder modtageren låst; i AFSK sendes teksten i grupper, og i pauserne er der ingen tone.

### Modtagelse

I RTTY viser panelet **Testo ricevuto** (Modtaget tekst) til venstre teksten fra IonoTTY-motoren af OK2ZAW og til højre en **kolonne** med spektret og det **lodrette vandfald**, **afstemningskrydset**, RTTY-indstillingerne og knapperne til **afstemning af radioen** (under krydset eller ved siden af, hvis panelet er lavt). Statuslinjen står i titlen.

| Kontrol | Hvad den gør |
|---|---|
| statuslinje | shift, midten af toneparret (med AFC-afvigelsen), SNR, låst / søger, inverteret, tone udelukket |
| decoder: C (DeepRTTY) / A / B | hvilken dekoder der vises; valget huskes fra start til start (standard C) |
| AFC | dekoderen følger midten af toneparret inden for ±60 Hz (slået fra: ±20 Hz). Standard slået til |
| ATC | udjævner de to toner: selektiv fading (en tone, der forsvinder) får ikke tegn til at gå tabt. Standard slået til |
| { } | Repeat Match til eller fra. Standard slået til |
| mark / shift | toner i Hz: skriv dem og bekræft med Enter, eller brug pil op/ned og musehjulet (±5 Hz). Dekoder, vandfald, kryds og radioens filter følger dem |
| filter (f.eks. 250 Hz) | bredde læst fra radioen; klik = smalt / bredt |
| Altre… (Flere…) | åbner Impostazioni › Radio, keyer e audio (Indstillinger › Radio, keyer og lyd) |

AFC, ATC, { }, mark og shift virker straks og gemmes.

**Afstemningskryds.** Som XY scope i MMTTY: mark tegner en vandret ellipse (M), space en lodret (S). Ved korrekt afstemning står de to ellipser lige og danner et kryds; hvis de hælder og bliver kortere, er signalet ikke afstemt; hvis den ene forsvinder, er shiftet et andet, eller den tone mangler. Krydset bruger de indstillede toner, ikke dem, som AFC følger, så man kan se, hvor meget der mangler.

**Afstemning af radioen.** Til dem, der bruger radioen på afstand og ikke har afstemningsknappen foran sig: **−** og **+** flytter radioen 1 kHz, 100 Hz eller 10 Hz (hold knappen nede for at fortsætte), musehjulet over panelet 10 Hz (med Shift 100 Hz); rækken RIT flytter kun modtagelsen 10 Hz, og et klik på «RIT» nulstiller den. **Centra** (Centrér) flytter radioen, indtil det låste RTTY-signal falder på de indstillede toner. I alle modes virker musehjulet også på frekvensen øverst: det er cifferet under musen, der ændres. Under sending flyttes radioen ikke. Hvis panelet er for lille, vises knapperne ikke, og så er der stadig musehjulet på frekvensen.

### De tre dekodere

| Dekoder | Hvad den er |
|---|---|
| A | IonoTTY-dekoder med **raised cosine**-tonefilteret (−6 dB = baud), som 2Tone |
| B | IonoTTY-dekoder med glidende sum, ATC og Bayesiansk timing; klarer bedre flutter og fading |
| C | **DeepRTTY**, neuralt netværk af e04: langt den bedste ved 45,45 Bd og 170 Hz |

Dekoder C arbejder kun ved 45,45 Bd med 170 Hz shift. Hvis den ikke kører (anden shift), eller hvis en tone er udelukket, vises A, når C er valgt. Hvis der findes en MASTER.SCP, bruger dekoder C den til at rette kaldesignaler. På pc'er uden AVX2 og med 1–2 processorer arbejder dekoder C i let tilstand (teksten ca. 4 s forsinket).

Målinger på testbænken (december 2026, tegnfejl): med hvid støj laver C ingen fejl ned til −6 dB og 2 % fejl ved −9 dB, mens A og B mister 4–14 %, selv med stærkt signal. Det eneste tilfælde, hvor A slår C, er et CW-signal 60 Hz ved siden af signalet. Raised cosine sænker den gennemsnitlige fejl for A fra 16,1 til 15,4 %; for B bliver den værre, derfor findes den kun i A.

### RTTY-vandfaldet

Frekvens vandret. Øverst spektret (10 dB pr. inddeling), nedenunder vandfaldet med den nyeste linje øverst. De orange linjer er mark (fuldt optrukket) og space (stiplet), med et bånd på ±0,8 baud; de grønne trekanter viser, hvor AFC faktisk følger signalet (når den er låst og SNR er mindst 6 dB). Under musen viser to stiplede linjer, hvor mark og space vil havne ved klik, og frekvensen i Hz. Nederst til højre: AFC, SNR, REV hvis signalet er inverteret, bredde.

**Bredde.** Med lydkort eller LAN-lyd er vinduet **600 Hz omkring toneparret** (scrollhjul: 600, 500, 350 Hz): radioen har allerede filtreret, RTTY-filtrene er smalle. SDR'en bruges i RTTY i dag kun til skimmeren (kapitel 10), ikke til dette vandfald.

| Mus | Virkning |
|---|---|
| klik midt mellem de to spor | afstemning: mark og space flyttes omkring det klikkede punkt |
| klik på en tone (mark eller space) | **udelukker** den (mute som i 2Tone), nyttigt ved QRM på én tone: der dekodes på den anden |
| klik igen på den udelukkede tone, eller i midten af toneparret | tonen tages i brug igen: igen på begge |
| højreklik | HAM-toner: tilbage til mark og shift fra indstillingerne |
| scrollhjul | bredde (op = smallere) |
| Ctrl + scrollhjul | lysstyrke |
| Shift + scrollhjul | kontrast |

Bredde, lysstyrke og kontrast gemmes. Den udelukkede tone vises gråtonet med «✕» på etiketten; mute gælder for dekoderne A og B.

### Repeat Match

Idé fra 2Tone (G3YYD). I en contest gentages kaldesignaler og udvekslinger («IC8TEM IC8TEM», «599 123 123»). Når et ord kommer igen, kombineres kopierne: med A og B **bit for bit** (bittenes LLR), med C **tegn for tegn** (netværkets konfidens). Det kombinerede ord vises **mellem { }**, med lyseblåt, i slutningen af det viste ord, hvis det afviger fra dem, der lige er modtaget. Ord på mindst 3 tegn tæller, søgt blandt de sidste 12.

### Klikbar tekst, cifre og bogstaver

| Mus på teksten | Virkning |
|---|---|
| klik på et ord | til kaldesignalfeltet |
| Ctrl + klik på et kaldesignal | på venteliste: køres efter den igangværende QSO (se nedenfor) |
| Shift + klik | hele rækkens udveksling (se nedenfor); er der ingen udveksling i rækken, ordet til et udvekslingsfelt |
| klik på et tal, på en lokator på 6 tegn, eller på et ord kun af bogstaverne Q…P; med kaldesignalet allerede skrevet også på en forkortelse uden cifre (KR, MA) | hele rækkens udveksling, som Shift + klik |
| træk | markerer; klikket bruger markeringen |
| højreklik på et ord | bogstaver ↔ cifre (f.eks. «TOO» → «599», «QPQ» → «101»); igen: tilbage som modtaget |

Ord, der er konverteret med højreklik, vises med orange.

**Rydning af teksten.** I CW åbner **højreklik** på den modtagne tekst, og i RTTY højreklik væk fra ordene, menuen **Ryd teksten**.

**Kaldesignaler på vent.** Mens du kører en station, sætter **Ctrl + klik** på et andet kaldesignal det på vent; i RTTY er linjen over den frie tekst. Hvordan det virker, står i kapitel 5, «Kaldesignaler på vent (Alt+A)».

**Udveksling fra hele rækken.** Et klik på udvekslingen udfylder alle felter på én gang og tager gentagne værdier kun én gang: «599 123 123» → 599 og 123; «599 KR KR» → 599 og KR; «599 05 MA 05 MA» → 599, 05 og MA. Kaldesignaler, TU, DE, BK og de andre serviceord springes over. Stemmer gentagelserne ikke overens («599 123 128»), sættes den mest sandsynlige værdi i feltet (den fra listen, derefter den mest gentagne, derefter den nærmeste til det nummer, der allerede er modtaget fra samme station), og under felterne vises **«scambio incerto: Nr 123/128 — controlla»** (usikker udveksling: Nr 123/128 — kontroller), indtil du ændrer felterne. Det gælder i alle RTTY-contests og i de andre digitale modes.

**Tabte cifre (FIGS tabt).** I RTTY kan et tal ankomme som bogstaver: de ti bogstaver i den øverste række (Q W E R T Y U I O P) er cifrene 1…0. En værdi, der sendes til et numerisk felt (RST, løbenummer, zone…), konverteres automatisk, men kun hvis resultatet er plausibelt for det felt (RST 5x9, CQ-zone 1–40…). I alfabetiske felter og i kaldesignalet ændres intet. Værdien går til det første tomme udvekslingsfelt (eller med 599/59), idet RST springes over.

### QTC i WAE i RTTY

Med en QTC-session åben (Ctrl+Z) i modtagelse udfylder linjerne i den modtagne tekst selv tabellen, både med mellemrum (`0000 IC8TEM 999`), med bindestreger (`0000-IC8TEM-999`) og med skråstreger; headeren `QTC 43/8` udfylder serien.

Linjerne findes af et lille **neuralt netværk**, der kører på pc'en uden internet: det genkender tidspunkt, kaldesignal og nummer, også når et tegn er ødelagt, eller der er anden tekst omkring. De linjer, det er sikkert på, bliver grønne, de andre **gule**: se på teksten, og bekræft så med **OK**, eller bed om **AGN**. Kommer den samme linje to gange med forskelle, forbliver den gul, indtil de to kopier stemmer overens.

> ⚠ Advarsel: Med mange modtagefejl kan også en grøn linje være forkert: et tegn, der er ændret til et andet muligt (DL5JS → DL6JS), kan ikke ses på teksten. Er du i tvivl, så bed om AGN. Netværket er trænet på computerfremstillet RTTY-tekst, ikke på optagelser fra luften.

## 9. SSB, talebeskeder og QTC

### Talebeskeder som WavPTT

I SSB, FM og AM afspiller tasterne F1–F12 hver en WAV-fil, med PTT aktiveret. En tast, der trykkes under sending, sættes **i kø**: 50 ms pause, og PTT forbliver aktiveret. **Esc** afbryder og tømmer køen.

I **Impostazioni › Macro e messaggi vocali…** (Indstillinger › Makroer og talebeskeder…), sektionen Fonia (Telefoni):

| Felt | Hvad det gør |
|---|---|
| Volume (Lydstyrke) | logaritmisk: 0 = stilhed, 1 ≈ filen som den er (standard), 50 ≈ ×32, 100 = ×1000; spidser over maksimum begrænses |
| Filtro (Filter) | intet, 300–2700 Hz (standard), 500–2400 Hz, 500–2100 Hz: Butterworth-båndpasfilter af 4. orden, efter kompressoren |
| Compressore (Kompressor) | Spento (Fra), 3 (standard) … 13 dB: 2:1, de stærkeste spidser sænkes med så mange dB, derefter lige så mange dB forstærkning tilbage |
| Ritardo PTT → voce (ms) (Forsinkelse PTT → tale) | ventetid mellem aktivering af PTT og beskedens start, 0–300 (standard 100) |

For hver tast en linje **SSB F1…F12**:

| Element | Hvad det gør |
|---|---|
| Etichetta (Etiket) | teksten på knappen |
| Testo (Tekst) | huskeseddel om, hvad beskeden siger |
| File WAV (WAV-fil) | filen; med **…** vælger du den, og den kopieres til profilens mappe `WAV` |
| ▶ | prøveafspilning på standardlydkortet, uden PTT, med valgt lydstyrke, filter og kompressor |
| ■ | stopper afspilningen |
| composta (sammensat) | efter filen siges kaldesignalet bogstav for bogstav |
| log | tasten logger også QSO'en, ligesom `{LOG}`; gælder også uden WAV-fil, hvis du selv siger hilsenen |

**Sammensat tale.** Læg i profilens mappe `voce` (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**, Indstillinger › Makroer og talebeskeder… › Sammensat tale › Åbn mappen) en optagelse pr. bogstav og ciffer: `a.wav` … `z.wav`, `0.wav` … `9.wav`, og `stroke.wav` for skråstregen «/». En besked markeret «composta» siger kaldesignalet i feltet med disse optagelser.

> ℹ Bemærk: På Linux og macOS skelner filnavne mellem store og små bogstaver: brug små bogstaver (`a.wav`).

**TCI.** Med **Audio e PTT via TCI** (Lyd og PTT via TCI, kapitel 10) går beskederne til SunSDR/ExpertSDR-radioen via TCI, inklusive PTT, i stedet for fra lydkortet.

F-knappen viser nederst til højre `▶ Fn etiket` under sending. Hvis filen mangler, siger programmet det.

### QSO-optager

I **Indstillinger › Radio, keyer og lyd… › Lyd** gemmer **QSO-optager** et stykke lyd for hver QSO: som standard fra 10 sekunder før til 15 sekunder efter logningen. Den er slået fra, indtil du slår den til. Den tager lyden fra den indgang, der er valgt i samme sektion, eller fra netværket ved netværksradioer.

WAV-filerne ligger i en mappe ved siden af loggen, ca. 0,4 MB pr. QSO. Over den maksimale plads (som standard 2 GB pr. log) slettes de ældste. For at lytte igen: Ctrl+højreklik på QSO'en i loggen, **▶ Lyt til denne QSO igen**. Afspilningen går til pc'ens hovedtelefoner, aldrig til radioen, og stopper, hvis du sender; starter den ikke, så vælg **Uscita per l'ascolto** (Lytteudgang) (herunder).

### Genlytning af de seneste 30 sekunder

Fik du ikke fat i kaldesignalet eller nummeret? Med **Riascolto degli ultimi 30 secondi** (Genlytning af de seneste 30 sekunder) slået til i **Impostazioni › Radio, keyer e audio… › Audio** (Indstillinger › Radio, keyer og lyd… › Lyd) (slået fra som standard) lader **Alt+Y** dig høre det, du lige har modtaget, igen; trykker du en gang til, stopper det. **Alt+Shift+Y** gemmer det i en fil. Det samme fra mærket **↺ 30 s** i bjælken nederst: klik for at lytte igen, højreklik for at gemme.

- Lyden ligger kun i hukommelsen, indtil du gemmer den. Filerne, `ascolto_…wav` med dato, tid, kaldesignal, bånd og mode, lægges i lydmappen ved siden af loggen og slettes ikke af sig selv.
- Dine egne sendinger er ikke med. Sender du, stopper genlytningen.
- Den høres fra **Uscita per l'ascolto** (Lytteudgang), altså i pc'ens hovedtelefoner: vælg den i den samme sektion **Audio** (Lyd). Genlytningen starter ikke, hvis denne udgang og **Uscita (verso la radio)** (Udgang (til radioen)) begge står på «predefinito» (standard), hvis de er det samme lydkort eller har samme navn, eller hvis det valgte lydkort ikke findes længere. Meddelelsen «Riascolto fermo: …» (Genlytning stoppet: …) fortæller årsagen. Det gælder også for de optagede QSO'er.
- Med MF på 12 kHz kommer der ingen lyd fra lydkortet, som kan høres igen.

### Støjreduktion ved modtagelse (RNNoise)

> **VIGTIGT — du lytter fra pc'en, ikke fra radioen.** Den rensede lyd kommer **kun ud af hovedtelefonerne eller højttalerne, der er tilsluttet pc'en** (udgangen valgt i **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Indstillinger › Radio, keyer og lyd › Lyd › Lytteudgang)). Højttaleren og hovedtelefonstikket **på radioen** giver fortsat den oprindelige lyd med al støjen: det kan programmet ikke ændre. Skru ned for radioens lydstyrke (eller flyt hovedtelefonerne til pc'en), ellers hører du de to lyde samtidig, forskudt nogle titals millisekunder. Første gang den slås til, minder programmet om det med en advarsel.

I SSB, AM og FM kan programmet rense modtagelyden med **RNNoise**, et lille neuralt netværk, der fjerner støj fra tale (Xiph.Org, BSD-licens). Det er en testfunktion, **slået fra som standard**.

Vejen er: lyd fra radioen (samme **Ingresso (dalla radio)** (Indgang (fra radioen)) som dekoderne, eller radioens netværkslyd med **Audio dalla rete** (Lyd fra netværket)) → 48 kHz → RNNoise i bidder på 10 ms → blanding med originalen → pc'ens **Uscita per l'ascolto** (Lytteudgang).

| Afkrydsningsfelt (Impostazioni › Radio, keyer e audio › Audio) | Standard | Hvad det gør |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Støjreduktion i SSB (neuralt netværk RNNoise)) | fra | slår renset lytning i pc'ens hovedtelefoner til |
| Uscita per l'ascolto (cuffie del PC) (Lytteudgang (pc'ens hovedtelefoner)) | standard | pc'ens lydkort eller hovedtelefoner; **ikke** lydkortet, der er forbundet til radioen (det bruges til at sende). Til genlytning skal den vælges, ikke blive stående på standard |
| Miscela (% di audio ripulito) (Blanding (% renset lyd)) | 70 | 100 = kun renset lyd; 70 = 70 % renset og 30 % original; 0 = kun original |
| Riserva audio (ms) (Lydreserve (ms)) | 30 | margen mellem indgang og udgang: højere = færre huller, men mere forsinkelse (med radioens netværkslyd mindst 60) |

**Ctrl+Shift+N** (eller et klik på `NR` i bundlinjen, eller **Visualizza › Riduzione del rumore in SSB** (Vis › Støjreduktion i SSB)) slår den til og fra.

**Kun i telefoni.** I CW, RTTY og de digitale modes går lyden igennem **uændret**: netværket opfatter faste toner som støj og fjerner dem (i forsøgene fra 0 til −50 dB afhængigt af niveauet, altså uforudsigeligt). Pc'ens hovedtelefoner spiller dog videre.

> ℹ Bemærk: Indgangslydkortet holdes også åbent af CW- og RTTY-dekoderne: Windows og macOS tillader det altid; på Linux kræves PulseAudio eller PipeWire (eller ALSA-enheden «default» med dsnoop), ellers kan den ene af de to ikke åbne det, og programmet melder det.

**Hvad man kan forvente** (målinger med syntetisk tale filtreret 300–2700 Hz og sus i samme bånd):

| Signal/støj | Blanding 70 % | Blanding 100 % |
|---|---|---|
| 20 dB | sus mellem ordene −9 dB, tale uændret | sus −16 dB, tale uændret, nogle artefakter |
| 10 dB | sus −10 dB, tale −2 dB, forståelighed uændret | sus −26 dB, tale −2 dB, forståelighed lidt lavere |
| 5 dB | sus −10 dB, tale −4 dB | tale −6 dB: dele af ord går tabt |
| 0 dB | ingen fordel | fjerner også talen (−14 dB) |

I praksis: med **stærke og mellemstærke** signaler er lytningen meget mere afslappende (suset mellem ordene forsvinder); med signaler **på grænsen** skal du sænke blandingen eller slå den fra, fordi netværket også kan fjerne svag tale. Derfor er standardblandingen 70 %.

**Forsinkelse og CPU.** Omkring 60–70 ms fra indgang til hovedtelefoner (10 ms lydkort, 20 ms netværk, reserven, 10 ms udgang). RNNoise bruger cirka 1–2 % af én kerne (0,12 ms pr. 10 ms lyd på en Xeon på 2,3 GHz) og under 1 MB hukommelse. I bundlinjen viser `NR 1,2 %` den brugte CPU; holder du musen over, ses forsinkelse, top, talesandsynlighed og huller i lyden (også i diagnosefilen ved fejl).

**Hvorfor modellen fra 2018.** Den nyeste RNNoise-model (2025) fjerner SSB-tale, når bassen under 250–300 Hz er skåret væk, som ethvert SSB-filter gør (−20 dB selv på ren tale); den fra 2018 (RNNoise 0.1.1) lader den være intakt. Detaljer i `native/rnnoise/README.md`.

### QTC (WAE)

I WAE-contests åbnes **QTC-sessionen** med **Ctrl+Z**; så længe den er lukket, ses dens panel ikke. Hvert Ctrl+Z går videre til næste tilstand: **modtagelse**, **afsendelse**, lukket. Retninger, som reglerne ikke tillader, springes over: i CW og SSB har en europæer kun modtagelse, og stationer uden for Europa har kun afsendelse. Til musen er der de to knapper **Ricevi QTC** (Modtag QTC) og **Trasmetti QTC** (Send QTC) ved siden af felterne, kun i WAE-contests; den aktive er grøn, og endnu et klik lukker sessionen.

Stationen, du modtager fra eller sender til, er den i feltet **Nominativo** (Kaldesignal) nederst til venstre.

**Serien.** `QTC 43/8` betyder: serie nummer 43 med 8 QTC'er. Det første tal tæller serierne fra 1 og opefter og gives af afsenderen; det har intet at gøre med QSO'ernes løbenumre. Ved afsendelse sætter programmet det, ved modtagelse skriver du det (eller programmet læser det i RTTY-teksten).

**Farverne.** Hvert felt er rødt, hvis noget mangler, gult, hvis det ikke passer eller skal kontrolleres, og **grønt, når oplysningen er plausibel**: tidspunkt mellem 0000 og 2359, plausibelt kaldesignal, nummer på 1 til 4 cifre. Grønt betyder «skrevet på en mulig måde», ikke «taget rigtigt ned»: et 5-tal, der er opfattet som 6, forbliver grønt. Ved modtagelse forbliver et kaldesignal, der hverken er i MASTER.SCP eller i loggen, gult; er det rigtigt, gemmes linjen alligevel.

**Modtagelse**

| Knap | Hvad den gør |
|---|---|
| Pronto (Klar) | melder, at du er klar til at modtage (`QRV`) |
| Intest. AGN (Header AGN) | beder om headeren igen, altså serie og antal QTC'er |
| AGN 1 … AGN 10 | beder om den linje igen; når den kommer, erstatter den den forrige |
| AGN mancanti (AGN manglende) | beder om alle manglende eller gule linjer på én gang; med numrene til venstre vælger du selv hvilke |
| Tutto AGN (Alt AGN) | beder om hele serien igen |
| Roger | bekræfter linjen; i CW og SSB sendes det af sig selv med Enter på nummeret |
| OK | i RTTY: den gule linje er god nok, som den er |
| Salva (Gem) | lægger QTC'erne i loggen og lukker |

I **CW** og **SSB** skriver du den dikterede linje og trykker **Enter** på nummeret: roger sendes (i CW kun `R`), og markøren går til næste linje. I SSB siger du selv roger, eller en WAV-fil, som du vælger med højreklik på knappen, siger det. I **RTTY** udfyldes linjerne af sig selv fra den modtagne tekst (se RTTY-kapitlet).

**Afsendelse.** Når sessionen åbnes, er linjerne allerede klar med de ældste QSO'er, der endnu ikke er givet videre: højst 10 pr. station, aldrig QSO'erne med stationen selv. En QSO, der allerede er sendt som QTC, sendes ikke igen, selv om du senere retter kaldesignalet, tidspunktet eller nummeret i den; i logs lavet med gamle versioner og i importerede logs kan en rettelse få den til at komme tilbage blandt dem, der skal sendes: kontrollér dér.

| Knap | Hvad den gør |
|---|---|
| Pronto? (Klar?) | spørger, om modstationen er klar (`QRV QTC?`, i RTTY `R U QRV BK`) |
| Manda intest. (Send header) | sender eller gentager headeren |
| Manda 1 … Manda 10 (Send 1 … Send 10) | sender eller gentager den linje; ✓ = allerede sendt |
| Manda tutto (Send alt) | kun RTTY: header, alle linjerne og anmodningen om bekræftelse |
| Manda scelte (Send valgte) | gentager de linjer, der er valgt med numrene til venstre |
| Prepara dal log (Forbered fra log) | sammensætter serien på ny |
| Salva (Gem) | lægger QTC'erne i loggen |

I CW og SSB tager man én linje ad gangen: Enter sender linjen og går til den næste, og du venter på roger. I SSB læser du op; har du WAV-filerne med bogstaver og cifre, gør programmet det.

I RTTY sendes hver QTC **på sin egen linje**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Gemme modtagne QTC'er.** Når du trykker på «Salva» (Gem), lukker panelet eller går til en anden station, ser programmet på serien:

- er den **komplet og læselig** (lige så mange linjer, som headeren siger, intet med gult), logges den af sig selv;
- **mangler der noget**, spørger det, for eksempel «Ricevute 5 righe su 10 da W1AW: salvarle o cancellarle?» (Modtaget 5 linjer af 10 fra W1AW: gem eller slet dem?), med årsagerne: **Salva** (Gem) beholder de komplette linjer, **Cancella** (Slet) kasserer dem, **Continua a copiare** (Modtag videre) (også Enter og Esc) går tilbage til serien.

Linjerne hører altid til den station, der sender dem: retter du dens kaldesignal, følger de med, og skriver du en anden station, bliver de bragt i orden først. Lukker programmet med en åben serie, går linjerne ikke tabt: når det åbnes igen, står der «… righe QTC di … non ancora salvate: Ctrl+Z per riprenderle» (… QTC-linjer fra … endnu ikke gemt: Ctrl+Z for at tage dem op igen).

QTC'erne kommer først i loggen, og pointtallet stiger først, når de er gemt: 1 point pr. QTC, til begge. Ved afsendelse kontrollerer «Salva» (Gem) kaldesignal, serie, tidspunkter, numre og grænsen på 10 pr. station. En retning, som reglementet ikke tillader, meldes, men forbydes ikke. I Cabrillo kommer de ud som `QTC:`-linjer.

Teksterne for roger, AGN, klar og afslutning ændres med højreklik på den tilhørende knap.

**QTC'er i loggen.** Hver QTC har sin egen linje i loggen, i tidsrækkefølge og i en anden farve: i kolonnen Modo (Mode) står «RQTC» (modtaget) eller «SQTC» (sendt), som i N1MM, i Nominativo (Kaldesignal) stationen, du har udvekslet den med, i udvekslingens kolonner serien, tidspunktet, kaldesignalet og nummeret, og til sidst «QTC ricevuto» (QTC modtaget) eller «QTC mandato» (QTC sendt). Dobbeltklik eller højreklik for at rette den, Del for at slette den (beder om bekræftelse); Ctrl+Shift+Z fortryder og fjerner på én gang en serie, der er gemt samlet.

**QTC-vindue (Alt+Q).** Åbner et separat vindue for kaldesignalet i feltet eller, hvis det er tomt, for den seneste QSO. Som europæer åbner det i **Ricezione** (Modtagelse): serien har allerede antallet af mulige rækker (f.eks. «/10», eller «/3», hvis du allerede har modtaget 7) og markøren på seriens nummer, som afsenderen giver; rækker over grænsen på 10 QTC'er pr. station er slået fra. I CW og SSB skriver du de dikterede rækker (Enter på nummeret = næste række); i RTTY klikker du på rækkerne i den modtagne tekst eller indsætter dem i feltet «Riga» (Række). **Ctrl+Enter** logger serien; når vinduet lukkes, gælder de samme regler som for panelet. Uden for Europa (eller når du vælger «Invio» (Afsendelse)) forbereder vinduet den næste serie fra **køen** af QSO'er, der endnu ikke er givet videre: højst 10, aldrig stationens egne QSO'er, inden for de QTC'er, der er tilbage med den, med det serienummer, der følger efter det sidst sendte; **Trasmetti serie** (Send serie) sender den (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Marker som givet videre) logger den og forbereder den næste.

**Påmindelse.** Efter en QSO med en station, der stadig kan give dig QTC'er, vises «QTC? 3 ancora possibili con W1AW» (QTC? 3 mere mulige med W1AW); **Shift+Alt+Q** sender «QTC?» i CW eller RTTY (i telefoni spørger man med stemmen). Når du skriver et kaldesignal, siger rækken under felterne «QTC: 7 ricevuti, 3 ancora possibili» (QTC: 7 modtaget, 3 mere mulige).

**QTC-retning.** CW og SSB: kun fra ikke-europæere til europæere. RTTY: DARC-reglerne (§12) siger «Only QTC traffic must be performed between different continents», altså mellem stationer på forskellige kontinenter; for en europæer er det det samme som «kun med resten af verden». En europæer kan altså i RTTY udveksle dem med hele verden uden for Europa, men reglerne tillader for eksempel også Japan–USA: programmet følger reglerne.

**Multiplikatorernes vægt.** I WAE er et nyt land ×4 værd på 80 m, ×3 på 40 m og ×2 på 20, 15 og 10 m: rækken under felterne og band map viser det («+4 molt.» (+4 mult.)). For europæere tæller W, VE, VK, ZL, ZS, JA, BY, PY og asiatisk Rusland pr. kaldeområde: en bærbar K1ABC/6 gælder for området efter skråstregen (W6).

## 10. Radio, PTT, TUNE, netværksradioer, forstærkere, rotorer

Alt indstilles i **Impostazioni › Radio, keyer e audio…** (Indstillinger › Radio, keyer og lyd…); med OK genstartes forbindelsen straks. Hvert felt er beskrevet i kapitel 15.

### Tilslutning af radioen

| Tilslutning | Anvendelse |
|---|---|
| nessuna radio (ingen radio) | frekvens og mode ændres manuelt |
| porta COM / USB (Hamlib) (COM/USB-port) | Hamlib inde i YA-CONTEST. Med **Porta condivisa** (Delt port) åbner YA-CONTEST porten, og Hamlib går gennem en intern bro: CAT, PTT, CW og FSK kan dele samme port (f.eks. IC-7300) |
| Icom in rete LAN (Icom via LAN-netværk) | RS-BA1-protokollen, som wfview: YA-CONTEST foretager UDP-login, og Hamlib taler CI-V via den lokale bro |
| Kenwood TS-890 / TS-990 in rete LAN (via LAN-netværk) | KNS: YA-CONTEST foretager login, og Hamlib taler CAT via den lokale bro |
| rigctld esterno (ekstern rigctld) | Hamlibs dæmon, på den angivne adresse (standard 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (fjernserver) | stationens radio gennem en IP-TRX-CTRL-server ved siden af radioen: CAT, PTT, CW og lyd krypteret over netværket (se «Fjernstation med IP-TRX-CTRL») |

Listen over radioer kommer fra det indlæste Hamlib-bibliotek (ellers fra `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache øverst, derefter de øvrige mærker. Skriv de første bogstaver for at søge. Tallet i parentes er Hamlib-modellen.

Hvis radioen ikke svarer, eller USB-kablet går løs, prøver programmet selv igen: når radioen er tilbage, behøver du ikke åbne indstillingerne igen. Den aflæste frekvens vises i striben; radioens mode ændrer programmets mode (i en contest kun med FT8/FT4, eller med WSJT-X aktiv, gælder DATA/USB som FT8/FT4). Programmet husker den seneste frekvens på hvert bånd og hver mode. Afviser radioen en frekvens (et bånd, den ikke har, en overskredet grænse), går skærmen og loggen tilbage til den rigtige.

**DATA betyder.** Mange radioer bruger DATA-moden (USB-D, LSB-D) både til RTTY og til talebeskeder fra pc'en. I **Impostazioni › Radio, keyer e audio…** (Indstillinger › Radio, keyer og lyd…) vælger du, hvad den betyder for loggen: **secondo il contest** (alt efter contesten) (som standard), **RTTY** eller **SSB**. «Secondo il contest» betyder SSB i contests med telefoni og uden RTTY eller digitale modes, RTTY i de andre. Med SSB bliver radioen i DATA.

**CAT mistet.** Svarer radioen ikke længere, bliver frekvensen rød med teksten «CAT perso» (CAT mistet), og loggen fortsætter med den sidst læste. Ved den første QSO spørger et vindue «Su che banda era il QSO con …?» (Hvilket bånd var QSO'en med … på?): ← → skifter bånd, ↑ ↓ mode, Enter bekræfter, Esc lader det være, som det er; derefter spørger det ikke igen, før CAT er tilbage. QSO'er kørt på denne måde har «⚠» i kolonnen Banda (Bånd) og kommer blandt dem, der skal gennemses (kapitel 5). Når CAT er tilbage, følger skærmen igen radioen. Slås fra med **Se il CAT cade** (Hvis CAT falder ud) (kapitel 15).

**IC-9700: MAIN og SUB.** Programmet arbejder med MAIN, som der sendes fra. Når du skifter bånd på radioens betjeningspanel, og når forbindelsen oprettes, kan der stå **ascolto 432,200 ?** (lytning 432,200 ?): det vides endnu ikke, om du har valgt SUB, eller om det er MAIN, der har skiftet bånd.

- **Programmet kontrollerer det selv**, før det sender, giver et nummer eller logger: det går et øjeblik til MAIN og tilbage til SUB.
- Er MAIN på et andet bånd, sendes beskeden ikke, og QSO'en logges ikke. Log, nummer og rotor går over på det bånd: se på nummeret, og gentag.
- Er radioen allerede ved at sende, eller svarer den ikke, sendes og logges der ikke: slip PTT, og gentag.
- **Et klik på «ascolto»** (lytning) afgør det med det samme: fra da af er MAIN på den frekvens, du lytter på.

> ⚠ Advarsel: Med manuel PTT kan programmet ikke kontrollere det først. Efter et båndskift på betjeningspanelet skal du klikke på **ascolto** (lytning) og derefter sende: indtil da bliver forstærker og rotor på det forrige bånd.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (op til ±9900 Hz), vist i radioens status.

**Særskilt filter til hver mode.** Når mode skifter, fra programmet eller på radioen, sender YA-CONTEST filterbredden for den pågældende mode til radioen: som standard 600 Hz i CW, 250 Hz i RTTY, 2400 Hz i SSB. **Ctrl+Shift+F** (eller et klik på «Filtro … Hz» (Filter … Hz) i bjælken nederst) skifter mellem smalt og bredt; hvis du ændrer filteret på radioen, bevares dit valg indtil næste skift af mode. Hver radio har sine egne bredder: vælger den en, der er smallere end ønsket, prøver programmet den næste større. Under sending røres filteret ikke; i AM og FM beholdes radioens eget. Det virker med Hamlib (kabel og netværk), rigctld og IP-TRX-CTRL, hvis radioen tillader det.

**RTTY-filter og toner.** I FSK (radioen i mode RTTY) centrerer radioen selv filteret på sin egen mark. I AFSK står radioen i LSB-data, og dens filter er centreret på 1500 Hz: med mark 2125 ville et filter på 250 Hz skære tonerne af, så programmet beder om den bredde, der rummer dem (1700 Hz). For virkelig at få 250 Hz i AFSK skal du bruge mark **1415** med shift 170: så falder tonerne midt i filteret.

### Netværksradioer med LAN-lyd

For Icom og Kenwood via netværk skriver du radioens IP-adresse, port (0 = standard: Icom 50001, Kenwood 60000), bruger og adgangskode. Med **Audio dalla rete** (Lyd fra netværket) går modtagelsen (CW, RTTY, vandfald) og sendingen af AFSK, talebeskeder og TUNE via LAN, uden lydkort. Icom: radioens lydstrøm (port 50003). Kenwood: VoIP KNS (UDP-port 60001; i radioens menu skal modulationskilden stå på LAN).

> ⚠ Advarsel: Netværkslyden er endnu ikke afprøvet: formaterne er taget fra wfview og open890. Med Kenwood afviser radioen forbindelsen, hvis et andet program (ARCP-890) er forbundet til radioen.

**Som i IP-TRX-CTRL.** Den direkte forbindelse til radioer på netværket bruger nogle løsninger fra IP-TRX-CTRL (af IC8TEM):
- Icom: anmodningen om streams indeholder altid radioens fulde identifikator (16 byte), som i IP-TRX-CTRL og MSHV-IC8TEM: IC-7300MK2 kræver det;
- Icom: lyd anmodes aldrig om ved 24 kHz (radioerne accepterer den kombination, men sender så ingen lyd): der bruges 16 eller 48 kHz;
- Icom: **radioens scope** (CI-V-kommando 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) kommer via netværkets CI-V-stream og bliver til panadapteren: i **Impostazioni › Radio › Panadapter › Sorgente** (Indstillinger › Radio › Panadapter › Kilde) vælg «Spettro della radio» (Radioens spektrum). Scope-linjerne når ikke Hamlib. Hvis radioen holder op med at sende dem (ændringer i scope-indstillingerne), tænder programmet dem igen efter 5 sekunder;
- Kenwood TS-890S: lyden til radioen starter dæmpet (0,09, en måling fra open890rc overtaget af IP-TRX-CTRL), fordi radioen når fuldt udslag længe før fuld PCM. Kontrollér ALC første gang.

### Fjernstation med IP-TRX-CTRL

Med **IP-TRX-CTRL** (et program af IC8TEM) fungerer en pc ved siden af radioen som **server**: den styrer radioen (Hamlib, Icom eller Kenwood på netværket, TCI) og sender dens lyd. Med forbindelsen **IP-TRX-CTRL (server remoto)** (fjernserver) overtager YA-CONTEST pladsen for den grafiske klient i IP-TRX-CTRL: den taler direkte dens protokol, så **der kræves ingen virtuelle serielle porte** og ingen programmer imellem. Loggeren kører på operatørens pc, radioen står derhjemme eller i klubben.

**Hvad der går igennem.**
- **CAT**: frekvens, mode, split (VFO B). Fjernradioens frekvens er programmets normale frekvens: band map, log, cluster, UDP-RadioInfo til båndafkodere følger fjernradioen.
- **PTT**: fra programmet (makroer, talebeskeder, TUNE, manuel PTT); YA-CONTEST fornyer den hvert 250. ms, og serveren slipper den selv efter 1 sekund uden fornyelse (forbindelsen faldet ud under sending). Pc'ens PTT-metode (DTR/RTS, VOX) tæller ikke her: PTT går altid gennem serveren.
- **CW**: makroer og indtastet tekst sendes som tekst med YA-CONTESTs hastighed. Serveren sender den med den metode, der er valgt dér (radioens keyer via CAT eller nøgle på DTR/RTS): YA-CONTEST behøver ikke vide det. I den nederste bjælke (værktøjstip for «Remoto…») og i indstillingerne står, hvordan serveren arbejder, for eksempel «PTT CAT · CW via CAT».
- **Lyd i hovedtelefoner**: modtagelsen kommer komprimeret (Opus, 16 kbit/s, 8 kHz) og går til CW- og RTTY-afkoderne, til vandfaldet og til **hovedtelefonerne tilsluttet pc'en** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC (Indstillinger › Radio › IP-TRX-CTRL › Pc'ens hovedtelefoner)). Med støjreduktion slået til (Ctrl+Shift+N) går den gennem RNNoise i SSB, AM og FM.
- **Mikrofon og beskeder**: i SSB, AM og FM går pc'ens mikrofon til radioen under PTT; talebeskeder (WAV), AFSK og TUNE går gennem netværkslyden og har forrang for mikrofonen.
- **Panadapter** (bredbåndsstream, valgfri): radioens spektrum, hvis serveren leverer det (på serveren: Indstillinger › Panadapter). Panadapterens kilde: «Spettro della radio» (Radioens spektrum).

> ⚠ Vigtigt: Fjernradioens lyd kan kun høres i hovedtelefoner eller højttalere **tilsluttet pc'en**. Radioen er langt væk: dens hovedtelefonstik og højttaler er på stationen.

**Fjernradioens betjening.** I panelet under radioens stribe findes, så længe serveren er forbundet:
- **ATU**: radioens antennetuner, koblet til eller fra (server 0.6.3 eller nyere; nedtonet, hvis radioen ikke melder en);
- **FIL**: den filterbredde, radioen faktisk har; klik for at ændre den;
- **Ophæv SWR-spærring**: vises, når serveren har stoppet sendingen på grund af højt SWR. Kontrollér antennen, og ophæv derefter spærringen.

Hvis tuneren er tilgængelig, starter knappen **TUNE** afstemningen på fjernradioen. Med server **0.6.3** kan afstemningen blokere sendingen i nogle minutter: opdatér serveren til 0.6.4. Fjernstationens rotorer er beskrevet i afsnittet «Rotorer» (server 0.6.5 eller nyere).

**Ingen QSY under sending.** Mens der sendes (programmets PTT eller radioen i sending ifølge serveren), kan frekvens, mode og split ikke ændres: programmet siger det med en advarsel. Serveren afviser det også (IP-TRX-CTRL-indstillingen «ingen frekvensskift under sending»).

**Forbered serveren (én gang).**
1. Installér IP-TRX-CTRL på radioens pc (version 0.3.6 eller nyere; testet med 0.5.4), og opsæt den som **server** med radio og lyd.
2. I **Impostazioni › PORTE APERTE SUL ROUTER** (Indstillinger › ÅBNE PORTE PÅ ROUTEREN) vælg to faste porte, **Controllo** (Styring, TCP) og **Audio** (TCP og UDP), og tryk på **Usa queste porte** (Brug disse porte). Uden faste porte vælger serveren nye ved hver start, og YA-CONTEST ville ikke kende dem.
3. Udefra: viderestil de to porte på stationens router til server-pc'en (eller brug et VPN). På det lokale netværk kræves intet.

**Forbind YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Indstillinger › Radio, keyer og lyd › Forbindelse): «IP-TRX-CTRL (server remoto)».
2. Fanen **IP-TRX-CTRL**: serverens adresse (IP, navn eller VPN-adresse), styringsport og lydport.
3. **Abbinamento** (Parring), kun én gang: åbn «Abbina un nuovo client» (Par en ny klient) på serveren, og skriv i YA-CONTEST det **10-cifrede nummer** (gyldigt i 10 minutter), derefter **Abbina** (Par). Alternativt serverens **faste 12-cifrede kode**, hvis den er aktiv (klienter parret på den måde starter som regel i **kun lytning**: de aktiveres på serveren). Sammenlign det viste fingeraftryk (f.eks. «BA7E 5C3B AB82 5F24») med serverens, derefter **OK**.
4. Vælg pc'ens hovedtelefoner og mikrofon og **Flusso a banda larga** (Bredbåndsstream).

Den automatiske søgning efter serveren via MQTT-brokere, portcyklussen og UPnP i den grafiske klient til IP-TRX-CTRL findes ikke i YA-CONTEST: adresse og porte skrives ind manuelt.

**Bredbåndsstream: Automatico / Sempre / Mai (Automatisk / Altid / Aldrig).** Kommandoer og lyd i hovedtelefoner går altid igennem; panadapteren (og en lidt bedre lyd til radioen, Opus 24 i stedet for 16 kbit/s) kun hvis linjen kan klare det.
- **Automatico** (Automatisk, anbefalet): hvert 2. sekund måler programmet forsinkelse (ping), jitter og tab af lyd, og hvor meget af den forventede lyd der kommer frem. Hvis tabet ved to målinger i træk overstiger 3 %, jitter 40 ms, forsinkelsen 400 ms, eller der kommer mindre end 85 % af lyden frem, bliver bredbåndet **sat på pause**: kun kommandoer og lyd i hovedtelefoner er tilbage. Det vender tilbage efter 10 sekunder med god linje (tab under 1 %, jitter under 20 ms, forsinkelse under 250 ms); hver ny pause fordobler ventetiden (op til 2 minutter), så panadapteren ikke kommer og går. Det er de samme grænser som i IP-TRX-CTRL 0.6.0.
- **Sempre** (Altid): panadapteren går igennem selv med dårlig linje (den kan tage båndbredde fra lyden).
- **Mai** (Aldrig): kun kommandoer og lyd i hovedtelefoner (langsomme mobillinjer, med betaling pr. forbrug).

I den **nederste bjælke** vises «Remoto: banda larga» (Fjern: bredbånd) eller «Remoto: solo comandi e audio» (Fjern: kun kommandoer og lyd, fremhævet) med målingerne i værktøjstippet; i panadapteren vises årsagen, indtil spektret kommer («banda larga sospesa, collegamento instabile» (bredbånd sat på pause, ustabil forbindelse)).

**Andre klienter.** En IP-TRX-CTRL-server lader én operatør ad gangen sende. Hvis der allerede er nogen, modtager YA-CONTEST «server occupato» (server optaget) og prøver selv igen hvert 30. sekund, eller går over i **kun lytning** (lyd og radio, ingen sending). Hvis den lokale operatør sender ved radioen, blokerer serveren fjernsending i nogle minutter og siger det.

**Sikkerhed.**
- Al trafik (kommandoer, lyd, spektrum) er krypteret med **AES-256-GCM**; hver session har nye nøgler (ECDH P-256-udveksling godkendt med parringsnøglen: den, der stjal nøglen, kunne ikke dekryptere tidligere optagede sessioner).
- **Parringsnøglen** ligger i YA-CONTESTs indstillinger (impostazioni.json og dens kopier `.buona` og `.illeggibile`) ligesom adgangskoderne til radioer og tjenester: giv ikke de filer til andre. For at fjerne adgangen: på serveren «togli l'accesso» (fjern adgangen) for den klient, i YA-CONTEST «Dimentica» (Glem).
- Numre og nøgler kommer aldrig i logfilerne: i `diagnosi/remoto.log` er der kun tilstande og målinger af linjen.
- Serverens **faste kode** er praktisk, men mindre sikker end det midlertidige nummer: giv den kun til personer, du stoler på. Serveren sætter parring på pause efter for mange forkerte koder.
- Serverens porte, der er åbne mod internettet, accepterer kun parrede klienter; med et VPN behøver de ikke åbnes.
- CW og PTT bestemmes altid af serveren: maksimal sendetid, SWR-beskyttelse (sending blokeret ved høj SWR, frigivelse fra serveren), lokal operatør med forrang.

### SDRplay til CW-modtagelse og diversity

Som i NBMODES-IC8TEM kan en SDRplay-modtager (RSP1A, RSPdx, RSPduo…) støtte radioen ved CW-modtagelse. Det kræver SDRplay-API'et, som installeres fra SDRplays hjemmeside: det følger ikke med YA-CONTEST. Det slås til i **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Indstillinger › Radio, keyer og lyd… › SDRplay til CW-modtagelse), med CW-dekoderen tændt.

- SDR'en følger selv radioens frekvens. Dens midte ligger 25 kHz ved siden af signalet, så støjen i midten ikke dækker det.
- **LO lock** (som standard slået til, som knappen LO LOCK i SDRuno): SDR'ens midte (LO) står stille, og kun kanalen flytter sig; den centreres kun igen, når frekvensen forlader det modtagne bånd. Slået fra: den centreres også igen, når signalet nærmer sig midten.
- Fra IQ-dataene udledes CW-kanalen, med filteret lige så bredt som radioens og på samme tone (pitch).
- **Diversity** slået til: radio og SDR arbejder sammen. Programmet måler hele tiden forsinkelsen mellem de to (lydkort over for USB) og udligner den; hvert 10. ms lytter dekoderen til modtageren med det bedste signal og skifter på under en femtedel sekund, når en af de to får fading. I CW-linjen ses, hvem der modtager, signal/støj-forholdet for begge og forsinkelsen.
- Diversity slået fra: dekoderen lytter kun til SDR'en.

> ℹ Bemærk: Diversity arbejder med radioens lyd fra lydkortet. Med netværksradioer (LAN-lyd) kan SDR'en bruges alene.

**TCI og ExtIO.** Der er fire I/Q-kilder til panadapteren og skimmerne: SDRplay, IC-7610 (se nedenfor), TCI og ExtIO. De vælges i **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Indstillinger › Radio, keyer og lyd… › Panadapter › I/Q-kilde).

- **TCI (SunSDR og kompatible)**: I/Q kommer fra ExpertSDR over netværket, uden andre programmer. Slå TCI til i ExpertSDR, kontrollér **Indirizzo TCI** (TCI-adresse), og vælg så **TCI: ricevitore** (TCI: modtager; 0 = den første) og **TCI: larghezza dell'I/Q** (TCI: I/Q-båndbredde; 48, 96, 192 eller 384 kHz). Spektrets midte er den, der er sat i ExpertSDR; YA-CONTEST flytter den kun, hvis radioens frekvens kommer uden for det modtagne bånd. Hvis forbindelsen falder ud, prøver programmet selv igen.
- **ExtIO (DLL'er til Winrad/HDSDR, kun Windows)**: skriv stien til producentens DLL, 32 eller 64 bit, i **ExtIO: DLL del ricevitore** (ExtIO: modtagerens DLL). DLL'en følger ikke med YA-CONTEST og kører i et separat program: hvis den går i stå, fortsætter loggen. **ExtIO: finestra della DLL** (ExtIO: DLL'ens vindue) viser dens betjening (forstærkning, antenne, samplingsfrekvens); dens indstillinger huskes til næste gang.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Vis › Panadapter (SDRplay / IC-7610)…) åbner et separat vindue (det kan flyttes til en anden skærm) med spektret (øverst) og vandfaldet (nederst) for hele det bånd, som SDR'en modtager (192 kHz som standard), også uden for CW: hvis SDR'en ikke allerede er tændt, tændes den for panadapteren. Vinduet åbner kun, når du vælger det: mangler den valgte kilde, bruger det radioens spektrum, og findes det ikke, radioens lyd.

- skalaen øverst er i den rigtige frekvens, også med transvertere (radioens eller SDR'ens);
- den **orange linje** er radioens frekvens; under musen viser en stiplet linje frekvensen for punktet;
- **klik** på et signal: radioen går til den frekvens (med radioens transverter til den rigtige MF);
- **zoom**: breddemenuen (**alt**, 100, 50, 20, 10, 5 eller **3 kHz**) snævrer spektret ind omkring radioens frekvens; også med **+ / −** eller **Ctrl + musehjul**. Under cirka 30 kHz, med en SDR eller med I/Q fra IC-7610, genberegnes spektret finere, og to CW-stationer med 50 Hz imellem ses adskilt; med et spektrum, som radioen allerede har dannet, forstørres kun tegningen. Visningen følger radioen, og den valgte bredde bliver stående;
- **musehjul**: skalaens dynamik (fra 20 til 100 dB); **Shift + musehjul**: basisniveau;
- med **LO lock** slået til står vinduet stille, mens radioen flytter sig inden for det modtagne bånd; det flytter sig først, når frekvensen forlader kanterne.

**Split fra panadapteren.** **Højreklik** på et punkt i spektret: radioen sender på den frekvens og bliver på modtagelse, hvor den er (split med VFO B, via Hamlib eller rigctld). Sendefrekvensen er den **røde stiplede linje** (med «TX» og frekvensen nederst og i den øverste bjælke). For at slå split fra: **højreklik på den røde linje** eller knappen **Split off**. Hvis sending i fyrsegmenterne er blokeret (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Indstillinger › Radio, keyer og lyd… › Transverter › Fyr)), afvises split i de segmenter med en advarsel; i split kontrollerer fyrblokeringen sendefrekvensen, ikke modtagefrekvensen. Ingen split under sending.

**Spots på spektret.** Clusterspots vises over spektret på deres frekvens, som i band map: kaldesignal i farve efter status (multiplikator, dobbelt overstreget, ny), etiketter fordelt på flere linjer, så de ikke overlapper (de, der ikke finder plads, bliver en streg på frekvensen). **Klik på kaldesignalet** = QSY, kaldesignal i feltet og S&P, som i band map; musen over etiketten fortæller, hvem der har spottet, og kommentaren. Feltet **Spot** i bjælken skjuler dem.

**VHF-contests: ON4KST-chat og cluster.** Med modulet **YA-CONTEST-VHF** åbent og forbundet til ON4KST-chatten når beskeder med en frekvens i contestbåndet («QRV 144.300», «cq 144,050 cw», «144300», også forkortelsen «.370», der gælder i det aktuelle bånd) frem til panadapteren: stationen vises på spektret med en **lilla** etiket og en ramme. I VHF-contests (bånd fra 50 MHz og op) er der til højre en **kolonne** med ON4KST-beskederne med frekvens (mærket KST) og båndets clusterspots, de nyeste øverst; et klik på en linje = QSY og kaldesignal i feltet. Feltet **Elenco** (Liste) viser eller skjuler den. Hvis chatteksten ikke skal flytte stationer, så slå **Genkend frekvenser annonceret i beskeder** fra i VHF-modulets indstillinger.

**Hastighed, middelværdi og farver.** I panadapterens bjælke og i **Impostazioni › Radio, keyer e audio… › Panadapter** (Indstillinger › Radio, keyer og lyd… › Panadapter):

- **righe/s** (linjer/s): vandfaldets hastighed (fra 2 til 40 linjer i sekundet);
- **media** (middelværdi): spektret midles over ca. N linjer (1 = ingen): en roligere linje gør svage signaler lettere at se;
- vandfaldets **colori** (farver): **blu notte** (natblå) (standard) og **NBMODES default**, de samme som i NBMODES-IC8TEM, derefter klassisk, ild, grå, fosfor, regnbue; spektrumlinjen er grøn som i NBMODES-IC8TEM.
- **scala fissa** (fast skala) (tilpasser sig ikke selv): **basisniveauet** (dB) er vandfaldets mørkeste farve og bunden af spektret, **dynamikken** (dB) går fra basisniveauet til den lyseste farve. **base − / base +** (eller **Shift + musehjul**) flytter basisniveauet, **musehjulet** ændrer dynamikken; **base = rumore** (basis = støj) sætter én gang basisniveauet lige under den aktuelle støj, derefter står det fast. Feltet **Auto** (fra som standard) lader basisniveauet følge støjen. Niveau og dynamik gemmes.

Ved åbning fyldes vandfaldet oppefra: nedenunder er paletten laveste farve, indtil historikken når bunden. Med feltet **Altid synlig** åbnes panadapteren igen af sig selv med programmet, samme sted, og bliver liggende over hovedvinduet. **Vis › Log øverst og spektrum nederst** placerer de to vinduer over hinanden på hele skærmen (det kræver en skærm, der er mindst 1000 punkter høj).

**CW-skimmer.** På HF og VHF, i contests med CW og med alle fire I/Q-kilder, afkoder YA-CONTEST, så længe SDR'en modtager (panadapter åben eller CW-modtagelse fra SDR'en), selv CW i hele det modtagne bånd: den finder de smalle bærebølger over støjen (de stærkeste først, som standard op til 24 ad gangen), afkoder hver med den klassiske dekoder og udtrækker kaldesignalerne. **På VHF behøver der ikke blive kaldt CQ:** også kaldesignaler, der er læst inde i en forbindelse, meldes, selv om du med antennen drejet et andet sted hen kun hører den ene af de to. Så kan du dreje antennen og prøve at køre en af dem. På HF kommer den, der svarer en anden station, ikke med i band map. Valget findes i **Filtri › Skimmer: anche chi è in QSO** (Filtre › Skimmer: også dem, der er i QSO) (kapitel 11). En station, der kalder, har en **udfyldt** rombe og teksten «CQ»; en station, der er i forbindelse, har en **hul** rombe og «in QSO» (i QSO) (man ved ikke altid, hvem af de to der sender: «IK1ABC 599012» siges af IK1ABC's modstation). Hvert kaldesignal bliver **verificeret**: er det kendt (MASTER.SCP, locatordatabaser, log, band map, ON4KST-chat), kommer det med straks; er det ukendt, kommer det kun med, hvis det er læst to gange eller kalder CQ, og det bærer «?», indtil det høres igen efter mere end et minut. Forkerte kopier af en allerede verificeret station på samme frekvens kasseres. Den locator, der sendes lige efter, kommer ved siden af (SKM JN45). Skimmerspots har en **lyseblå rombe** (udfyldt eller hul) foran kaldesignalet og «SKM» med hastigheden til højre; i panadapteren har etiketten en stiplet ramme og i sidekolonnen forkortelsen SKM. Frekvensen er bærebølgens rigtige (med transvertere). Kaldesignaler, der ender på **/B**, er **fyr**, og det er alle afkodninger i fyrsegmenterne også (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): i **rav**, i kursiv, med ordet «beacon»; de er hverken nye eller multiplikatorer, Ctrl+Op/Ned springer dem over, og klikket bringer kun radioen derhen for at lytte, uden kaldesignal i feltet. Det samme gælder for fyr, der kommer fra clusteret: de genkendes på /B, på segmentet eller på ordet «beacon» i kommentaren. Er den slukket, **tændes den af sig selv**, når der ses CW-signaler i spektret (**CW-skimmer automatisk** i indstillingerne); slukker du den i hånden, forbliver den slukket til næste opstart. Feltet **Skimmer CW** (CW-skimmer) i panadapterens bjælke slår den til eller fra (ved siden af: åbne kanaler og fundne kaldesignaler); i **Impostazioni › Radio, keyer e audio… › Panadapter** (Indstillinger › Radio, keyer og lyd… › Panadapter) er der også antallet af **kanaler** og **mindste SNR** (10 dB som standard, målt i kanalen på ca. 100 Hz). Afkodningen klarer signaler fra ca. 6 dB over støjen i 500 Hz godt; derunder, eller med kraftig QSB og uregelmæssig håndnøgling, kan den miste tegn eller læse dem forkert: et kaldesignal med «?» i band map er måske forkert (det står ikke i MASTER.SCP, men et lignende gør).

**Stemmer i SSB.** Med panadapteren åben, i contests med SSB, genkender programmet ud fra spektret, hvor nogen taler, uden at lytte til stemmen, og sætter **SSB?** i band map'en på den frekvens. Når det optagede område når op på 1500 Hz, tildeles frekvensen SSB: mærket bliver **SSB**, med bredden ved siden af, og i spektret ses det optagede stykke. Et klik (eller Ctrl+Op/Ned) stiller radioen dertil uden at skrive noget i feltet. Mærket siger ikke, hvem det er. Inden for 500 Hz af en station, der allerede er kørt i S&P og set for mindre end en halv time siden, bliver det gråt, «forse IK2ABC» (måske IK2ABC): Ctrl+Op/Ned springer det over, et klik går alligevel dertil, fordi det kan være en anden. Det grå slås fra i menuen **Filtri** (Filtre). Mærket forsvinder 20 sekunder efter sidste stemme og kommer igen, hvis nogen taler igen. Det slås fra under **Filtre › Markér stemmer set på panadapteren (SSB?)**; sekunderne ændres under **Indstillinger › Netværk… › Band map**. Der kræves signaler omkring 6–10 dB over støjen og et spektrum på mindst 12 kHz; frekvensen passer inden for ca. 100–200 Hz. Det virker også fra VHF-modulets panadapter.

**RTTY-skimmer.** Med de samme fire kilder finder den i contests med RTTY tonepar med 170 Hz skift og afkoder op til 8 stationer ad gangen ved 45,45 Bd. Kaldesignalerne kommer i band map efter de samme regler som for CW-skimmeren og med kommentaren «RTTY». Spottets frekvens er **mark**-tonens: med et klik går radioen til det rigtige sted både i FSK og i AFSK på LSB. Den slås til og fra for sig selv med feltet **Skimmer RTTY** (RTTY-skimmer), i panadapterens bjælke eller i indstillingerne.

**Radioens spektrum med Kenwood og Yaesu.** Med kilden «Spettro della radio» (Radioens spektrum) viser panadapteren radioens scope også for disse modeller. CAT virker som før.

- **Kenwood TS-890S og TS-990S over netværket**: LAN-forbindelsen er nok. Det er den hurtigste vej.
- **Kenwood TS-890S og TS-990S via USB**: der kræves delt port (intern bro) og 115200 baud, både i radioen og i indstillingerne. TS-890S sender omkring én linje i sekundet: det er fint til at se på båndet, men ikke til skimmeren. Spektret skal være slået til på radioen; på TS-890S skal du slå EXPAND fra.
- **Yaesu FT-710**: spektret kommer ud gennem det samme USB-kabel, men du skal bruge bibliotekerne **D2XX** og **LibFT4222** fra FTDI. Hent dem på FTDI's websted (de følger ikke med YA-CONTEST), og skriv mappen i **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: FTDI-biblioteker). Sæt **SCU-LAN10** til ON i radioen (OPERATION SETTING › GENERAL), sluk og tænd den igen, og tag derefter USB-kablet ud og sæt det i igen. Der kommer omkring 11 linjer i sekundet.
- **Yaesu FTDX10 og FTDX101**: spektret kommer ikke ud på USB-kablet. Der kræves en adapter på ACC-stikket bagpå, for eksempel den fra projektet Yaesu_ACC_Spectrum af MM5AGM. Vælg dens port i **Yaesu: porta dell'adattatore** (Yaesu: adapterens port): det er en anden end CAT-porten. Der kommer 25 linjer i sekundet; på FTDX101 vises modtageren Main.
- **Yaesu FTX-1 og FT-991**, **Kenwood TS-590**: de sender ikke spektret til pc'en. Netværksboksen SCU-LAN10 understøttes ikke.

> ⚠ Advarsel: disse kilder er afprøvet med simulerede radioer og, for Yaesu, med optagelser fra rigtige radioer, men endnu ikke med en tilsluttet radio. Kontrollér, at et signal med kendt frekvens ligger det rigtige sted.

**CW-skimmer fra scopet (beta).** Til radioer, der viser spektret, men ikke lader dig lytte til det, som IC-7300. Uden SDR læser den CW ud fra scopets linjer: Icom med scope via USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom over netværket, IP-TRX-CTRL eller de Kenwood- og Yaesu-radioer, der er nævnt ovenfor. Vælg kilden «Spettro della radio» (Radioens spektrum): skimmeren tænder af sig selv, når spektret er bredere end 3 kHz, og slås fra med feltet **Skimmer CW dallo scopio (beta)** (CW-skimmer fra scopet). Med Icom via USB kræves «Porta condivisa» (delt port, intern bro), 115200 baud og i radioen **CI-V USB Port** på «Unlink from [REMOTE]». Med DeepCW er den højeste læsbare hastighed ca. ét ord i minuttet for hver linje i sekundet (med 25 linjer ca. 25 ord i minuttet); med den klassiske dekoder, den eneste på Windows 7, ca. det halve. Ved siden af feltet står, hvor mange linjer i sekundet der kommer ind, og den højeste hastighed.

**SDR på radioens MF-udgang.** Nogle radioer har en IF-udgang til en SDR: Elecraft K3 på 8215 kHz. Vælg SDRplay eller ExtIO som kilde, sæt kryds i **SDR sulla presa IF della radio** (SDR på radioens IF-udgang), og skriv frekvensen i **IF della radio (kHz)** (Radioens IF (kHz)). SDR'en bliver stående på IF, også når du laver QSY: det er programmet, der beregner de rigtige frekvenser. Et klik på spektret flytter radioen med den rigtige forskel, og skimmernes spots har stationernes rigtige sendefrekvens.

- **Verso dello spettro sulla IF** (Spektrets retning på IF): hvis en station højere oppe end radioen vises nedenfor, så vælg den modsatte retning;
- **Tara qui** (Kalibrér her): radioen flytter IF en smule med modulationsarten og filteret. Stil præcist ind på en kraftig station (i SSB og RTTY en bærebølge, i nulstød), og tryk **Tara qui** i panadapterens bjælke: programmet måler forskellen og gemmer den for den modulationsart. Korrektionerne kan også skrives ind i hånden i indstillingerne.

**Icoms 12 kHz-IF (beta).** IC-7300, IC-7300MK2, IC-705 og IC-9700 kan sende en IF på 12 kHz ud over USB-kablet i stedet for lyden. Med kilden «IF 12 kHz di una Icom sul cavo USB» (12 kHz-IF fra en Icom på USB-kablet) ser og afkoder man ca. 10 kHz omkring radioen. Denne udgang ligger efter filteret, som er smalt i CW: derfor modtager radioen i **AM** og går tilbage til **CW** ved hver meddelelse, derefter til AM igen. Meddelelsen starter derfor med en lille forsinkelse. CW høres i pc'ens hovedtelefoner, ikke fra radioen. Når du forlader CW eller lukker panadapteren, bliver radioen som før.

**IF tændes og slukkes med mode.** Når du går til CW, læser programmet i radioen, om USB-udgangen allerede står på IF, og ændrer den kun, hvis det er nødvendigt. Når du forlader CW, sætter det den tilbage til lyd (AF) og kontrollerer, at radioen har gjort det. Tilbage i CW tændes IF igen af sig selv. Hvis programmet var lukket forkert, og radioen blev i AM, sætter det den tilbage i CW ved næste start og siger det. Med **Icom IF 12 kHz: anche in RTTY (beta)** gælder alt dette også for RTTY.

**Hvem der kalder dig i split.** På HF, i RUN og med split slået til, viser kolonnen **Elenco** i panadapteren, hvem der kalder dig: kaldesignal, frekvens og styrke. Først multiplikatorer og nye; dem, der allerede er kørt, står i gråt nederst. Med et klik lytter du der, og kaldesignalet går i feltet; senderen bliver, hvor den er. Skimmeren skal være tændt.

**Radioens lyd.** Viser kun filterets ca. 3 kHz. Det er nødløsningen, når alt andet mangler; der arbejder lydskimmeren (kapitel 7).

**Hvis den valgte kilde mangler eller stopper**, skifter panadapteren selv til nødløsningen. Når kilden kommer tilbage, giver programmet besked og stopper panadapteren: tryk **Riapri con…** (Genåbn med…) i bjælken, når det passer dig.

> ⚠ Advarsel: IF-udgangen og 12 kHz-IF er kun afprøvet med simulerede signaler og radioer. Kontrollér ved første forsøg, at en station med kendt frekvens falder på det rigtige sted.

Når vinduet lukkes, slukkes SDR'en, hvis den ikke bruges til CW.

### IC-7610: I/Q fra USB 3-porten til panadapter og skimmer

IC-7610 har bagpå et **USB 3**-stik, der sender modtagerens I/Q: 1,92 millioner samples i sekundet, dvs. ca. **±960 kHz** omkring radioens frekvens. YA-CONTEST kan bruge det i stedet for en SDRplay som kilde til **panadapteren** og **CW- og RTTY-skimmerne**: samme spektrum, vandfald, spot-etiketter, klik = QSY, højre knap = split, zoom. På HF ser man næsten et helt bånd; på VHF, med radioen på en transverters MF, viser skalaen de sande frekvenser (144 MHz, ikke 28 MHz) takket være radioens transverter (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Indstillinger › Radio, keyer og lyd… › Transverter › Tabel pr. bånd…)). Med IC-7610 arbejder skimmerne over ca. ±200 kHz omkring radioens frekvens (deres I/Q reduceres til 480 kS/s for ikke at belaste pc'en). Diversity-CW-kanalen er stadig kun SDRplay.

**Det skal du bruge.**

- **D3XX-driveren fra FTDI** (IC-7610's USB 3-stik er en FTDI FT60x-chip, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Brugeren installerer den fra FTDI's websted (siden «D3XX drivers»): på Windows FTD3XX.dll, på Linux libftd3xx.so, på macOS libftd3xx.dylib. **Den er ikke med i YA-CONTEST**, og programmet indlæser den kun, hvis den findes; uden den siger IC-7610-panadapteren, at den mangler, og resten af programmet virker som altid. Icom distribuerer også driveren i sin I/Q-pakke til HDSDR (skal kontrolleres med den installerede version).
- Et **godt USB 3-kabel** tilsluttet **direkte** til pc'en, uden hub. Forsvinder enheden efter et stykke tid, så tilslut kablet igen eller sluk og tænd radioen.
- Radioens CAT tilsluttet som altid (USB 2, LAN eller COM): spektrets midte er den frekvens, der læses via CAT.
- Intet andet program (HDSDR eller lignende) må holde I/Q-porten åben samtidig.

**Indstillinger** (**Impostazioni › Radio, keyer e audio… › Panadapter** (Indstillinger › Radio, keyer og lyd… › Panadapter)):

- **Sorgente I/Q** (I/Q-kilde): vælg **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: D3XX-bibliotek): tomt = søg efter biblioteket i standardstierne; ellers filen (f.eks. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) eller mappen, der indeholder den. Ved siden af står, om biblioteket er fundet;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: forskydning af midten (Hz)) og **IC-7610: spettro invertito** (IC-7610: inverteret spektrum): se nedenfor.

Når panadapteren åbnes, åbner YA-CONTEST USB 3-stikket, tænder radioens I/Q-udgang (CI-V-kommando 1A 0B 01) og slukker den altid ved lukning (1A 0B 00), også når programmet afsluttes. Er radioen der ikke, eller falder kablet ud, skriver panadapteren det og prøver selv igen hvert 3. sekund. Når radioen skifter frekvens, følger spektrets midte med, og vandfaldet glider til siden i stedet for at starte forfra.

**Skal kontrolleres ved første test med radioen.** To ting kunne ikke afprøves uden en IC-7610:

1. **Hvor midten ligger.** YA-CONTEST regner radioens frekvens læst via CAT (VFO MAIN) som midten af I/Q. Stil ind på et kendt signal (en fyr, en kalibratorbærebølge, en CW-station på nulstød) og se, om radioens orange linje falder på signalet. Ser signalet ud til at være forskudt med en fast størrelse, så skriv forskellen i **spostamento del centro (Hz)** (forskydning af midten (Hz)) (positiv, hvis I/Q's midte ligger over radioens frekvens). Kontrollér også, om I/Q følger modtageren MAIN eller SUB og den frekvens, radioen viser (for eksempel i CW eller med RIT); følger den SUB, så hold arbejdsfrekvensen på MAIN.
2. **Inverteret spektrum.** Hæv radioens frekvens nogle kHz: signalerne i spektret skal flytte sig mod venstre. Eller stil radioen nogle kHz under et kendt signal: det skal dukke op til højre for den orange linje. Er det omvendt, så sæt flueben ved **spettro invertito** (inverteret spektrum).

**Linux: rettigheder til USB-enheden.** Uden rettigheder vises IC-7610, men den kan ikke åbnes (panadapteren siger det). Opret som administrator filen `/etc/udev/rules.d/60-ic7610.rules` med en linje, der giver adgang til din brugers gruppe, ikke til alle (ingen `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Derefter `sudo udevadm control --reload-rules && sudo udevadm trigger`, kontrollér, at du er med i gruppen (`groups`; hvis ikke: `sudo usermod -aG plugdev $USER` og log ind igen), og tilslut kablet igen. I stedet for `plugdev` kan du bruge en særlig gruppe, som kun din bruger er med i.

> ℹ Bemærk: USB 3-stikkets protokol (CI-V-kommandoer på pipe 0x02, svar på 0x82, 16-bit I/Q på 0x84) er den, der er dokumenteret af ic7610ftdi af Christoph Berg DF7CB (MIT-licens). Med YA_FAKE_IC7610=1 i miljøet bruger IC-7610-panadapteren en simuleret radio, så brugerfladen kan prøves uden radio.

### Transverter

I **Impostazioni › Radio, keyer e audio… › Transverter** (Indstillinger › Radio, keyer og lyd… › Transverter):

- **Tabella per banda…** (Tabel pr. bånd…): angiver, på hvilke bånd radioen arbejder med transverter, og med hvilken oscillator (herunder). Radioen arbejder på mellemfrekvensen (f.eks. 28 MHz), og transverteren bringer op i båndet (f.eks. 144 MHz med oscillator på 116 MHz). Programmet viser, logger og sender den rigtige frekvens til clusteret; når du skifter frekvens (bandmap, kaldesignalfelt, makroer), får radioen den rigtige mellemfrekvens.
- **SDR sulla IF della radio** (SDR på radioens MF) (som standard slået til): den SDR, der er tilsluttet mellemfrekvensen på radioens transverter, laver samme subtraktion, RF − oscillator: med 144,350 MHz og oscillator på 116 MHz går SDR'en til 28,350 MHz, ikke til 144,350.
- **Sull'SDR** (På SDR'en): en SDR, der modtager bag sin egen transverter (har forrang for feltet ovenfor).
- **Oscillatore sopra** (Oscillator over): til transvertere, hvor den rigtige frekvens er oscillator minus MF. I tabellen pr. bånd er det feltet **sopra** (over).

### Tabel pr. bånd: transverter, forstærker og PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Indstillinger › Radio, keyer og lyd… › Transverter › Tabel pr. bånd…) har en række for hvert bånd. Skifter du bånd, gælder den rigtige række af sig selv. Et bånd, du ikke rører, virker som altid: direkte radio, generel forstærker og generelle PTT-tider.

| Kolonne | Hvad den gør |
|---|---|
| Radio | diretta (direkte), eller med transverter |
| Oscillatore (MHz) (Oscillator (MHz)) | transverterens oscillator for det bånd (f.eks. 116 for 144 MHz fra 28 MHz) |
| sopra (over) | oscillatoren ligger over: den rigtige frekvens er oscillator minus MF |
| ampli (PA) | uden flueben = på det bånd arbejder forstærkeren ikke |
| W max (W maks.) | højeste effekt fra radioen: en påmindelse, når du kommer til båndet, fra programmet eller fra radioens betjeningspanel, og når forbindelsen oprettes. Programmet regulerer den ikke |
| ritardo PTT (ms), coda PTT (ms) (PTT-forsinkelse (ms), PTT-efterløb (ms)) | tomme = de generelle |
| preampl. sul palo (masteforstærker) | PTT forbliver sluttet før signalet mindst så længe som **Ritardo minimo col preamplificatore** (Mindste forsinkelse med forforstærker) |

**Ritardo minimo col preamplificatore** (Mindste forsinkelse med forforstærker) står øverst i det samme vindue: 200 ms som standard, fra 50 til 1000. Den gælder for CW, tale, RTTY og digitale modes. Skulle radioen med den oscillator gå til en umulig frekvens, siger programmet det, sender ikke og ændrer intet: frekvens, mode og kaldesignal forbliver de tidligere. Det gælder også for spots, skeds og QSO'erne «Da finire» (Uafsluttede).

**To bånd med samme mellemfrekvens** (for eksempel 432 med oscillator 404 og 1296 med 1268, begge fra 28 MHz): når du skifter mellem dem, bliver radioen, hvor den er, men forstærkeren og SO2R-enheden følger det rigtige bånd. Skal forstærkeren i STBY, skifter antenner og transvertere, der styres af SO2R-enheden, først efter bekræftelsen. Kommer bekræftelsen ikke, står der «L'amplificatore non conferma lo STBY: antenne e transverter (SO2R) restano sulla banda di prima. Non trasmettere» (Forstærkeren bekræfter ikke STBY: antenner og transverter (SO2R) bliver på det forrige bånd. Send ikke).

### Fyr (beacons)

I **Impostazioni › Radio, keyer e audio…** (Indstillinger › Radio, keyer og lyd…) blokerer feltet **Beacon** (Fyr) (som standard slået til) for sendning i fyrsegmenterne: 144,400–144,500, 432,400–432,490 og 1296,800–1296,994 MHz (rigtig frekvens, også med transverteren). Man kan gå derhen og lytte for at kontrollere frekvensen; prøver man at sende (makroer, CW, tale, TUNE), vises en advarsel, og radioen går ikke på sendning.

### PTT og forsinkelser

| PTT | Sådan |
|---|---|
| cat | CAT-kommando til radioen |
| dtr / rts | linje på **Porta PTT** (PTT-port); tom = CW-porten, hvis CW er på DTR/RTS (f.eks. DTR = CW, RTS = PTT), ellers CAT-porten |
| vox | ingen kommando fra programmet |

| Forsinkelse | Standard | Hvad den gør |
|---|---|---|
| Ritardo PTT → CW (Forsinkelse PTT → CW) | 50 ms | ventetid mellem PTT og første CW-tegn (radio og forstærkerens relæ) |
| Ritardo PTT → RTTY (Forsinkelse PTT → RTTY) | 150 ms | mark-tone (AFSK) eller PTT aktiveret på mark (FSK) før det første tegn |
| Ritardo PTT → voce (Forsinkelse PTT → tale) | 100 ms | i makrovinduet; kun den del, som PTT ikke allerede har ventet, tælles |
| Coda del PTT (PTT-efterløb) | 30 ms | PTT forbliver aktiveret efter beskedens slutning |

Forsinkelse og efterløb kan ændres bånd for bånd i **Tabella per banda…** (Tabel pr. bånd…); hvor der er forforstærker i masten, går forsinkelsen ikke under det valgte minimum.

**PTT ikke sluppet.** Højfrekvens i USB-kablet, eller CAT, der falder ud, mens du sender, kan efterlade radioen i sending. Beder programmet om at gå tilbage til modtagelse uden at få bekræftelse, vises der med rødt ved siden af frekvensen **«PTT non rilasciato: controlla la radio»** (PTT ikke sluppet: kontrollér radioen), og kommandoen gentages hvert sekund, indtil radioen svarer; **Esc** prøver igen med det samme. Teksten forsvinder af sig selv. Sker det ofte, så sæt ferritter på kablerne.

**Længste sendetid** (som standard 120 sekunder, kapitel 15): bliver en besked eller PTT styret af programmet i luften længere, stopper sendingen, også den automatiske CQ; en advarsel kommer 10 sekunder før. Tællingen begynder forfra ved hver besked og hvert tegn, der skrives direkte. Mikrofonen og radioens egen nøgle påvirkes ikke.

**Vagthund.** Sammen med programmet starter en anden YA-CONTEST-proces uden vindue. Går programmet ned, eller bliver det tvangslukket, mens det sender, sætter vagthunden straks radioen tilbage til modtagelse; hænger programmet, gør den det efter 5 sekunder. Under modtagelse gør den intet, og den lukker sammen med programmet. Med en seriel port og et program, der er helt låst, kan den først gribe ind, når du har lukket programmet fra Jobliste. Med IP-TRX-CTRL sørger serveren for det.

> ⚠ Advarsel: Disse beskyttelser er ikke afprøvet med rigtige radioer, og de kan intet gøre, hvis radioen ikke længere lytter til pc'en: hav afbryderen til radioen eller forstærkeren inden for rækkevidde.

### TUNE

Knappen **TUNE** sender en bærebølge i det antal sekunder, der er angivet i **TUNE (secondi)** (TUNE (sekunder), standard 5, fra 1 til 60). Tryk TUNE igen, eller Esc, for at stoppe. Under en besked starter TUNE ikke; en CW-makro på DTR/RTS, der trykkes frem under TUNE, sendes, når TUNE er slut.

| Mode | Hvad der sendes |
|---|---|
| CW, SSB | radioen skifter til CW med nøglen nede; med audio-keyeren en kontinuerlig tone på CW-pitch, radioen bliver i SSB |
| kun CW via CAT | fast bærebølge i RTTY, på mark, med PTT |
| RTTY | i AFSK kun mark-tonen; i FSK PTT aktiveret med linjen i hvile på mark |

Efter afstemningen vender radioen tilbage til den tidligere mode.

### Forstærkere

Sektionen **Amplificatore** (Forstærker) i radiovinduet:

| Model | Tilslutning |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM serie S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, eller netværk |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, eller netværk |
| FlexRadio PowerGenius XL | netværk |

Status vises i bjælken nederst: OPER/STBY/TX, bånd, effekt, SWR, temperatur og en eventuel fejl (med ⚠, i alarmfarve). **Klik** på status: OPER/STBY. **Ctrl+klik**: nulstilling af alarmer. Med **Banda automatica** (Automatisk bånd) følger forstærkeren radioens bånd, aldrig under sending. Med en SPE Expert åbner **højreklik** dens panel.

**Pannello SPE Expert** (SPE Expert-panel) (Impostazioni › Pannello SPE Expert… (Indstillinger › SPE Expert-panel…)): OPER, STBY, TUNE, antenne, indgang, effekt L/M/H, lys i displayet, slukning, og målerne: effekt, antenne-SWR og SWR før ATU'en, spænding, strøm, temperaturer. Under sending virker kun STBY og lyset; TUNE kun i STBY. Viser forstærkeren ikke virkningen af en tast, siger programmet det og gentager den ikke: se på displayet. Med Taurus 1.0K er der kun OPER/STBY, lys og målere. Panelet fjernes med **Pannello SPE Expert** (SPE Expert-panel) i sektionen Amplificatore (Forstærker).

**Accendi…** (Tænd…) tænder Expert fra pc'en, kun med USB-kablet og efter en bekræftelse. Ikke via netværk, ikke med RS-232, ikke med Expert 1K-FA og heller ikke med Taurus 1.0K.

> ⚠ Advarsel: Tænding fra pc'en er aldrig blevet afprøvet på en rigtig forstærker.

> ⚠ Advarsel: Forstærkernes protokoller er afprøvet med simulatorer bygget ud fra de officielle dokumenter, ikke på en rigtig forstærker. Detaljer i `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Forstærkerens bånd

Forstærkeren arbejder kun på de **tilladte** bånd: dem, modellen dækker, minus dem, du udelukker i **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Indstillinger › Radio, keyer og lyd… › Forstærker › Bånd udelukket for PA'en) (for eksempel 6 m uden antenne, eller 60 m hvis du ikke vil have PA'en der: på Italab går 60 m gennem 40 m-filteret, og det er dit valg). Også et bånd uden flueben ved **ampli** (PA) i **Tabella per banda…** (Tabel pr. bånd…) er udelukket.

| Model | Dækkede bånd |
|---|---|
| ACOM S-serien, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, inklusive 60 m |
| ACOM 2000A | 160–10 m, uden 60 og 6 m |
| PowerGenius XL | 160–6 m, uden 60 m |

Når radioen går til et bånd, der ikke er tilladt, sker der efter **Fuori dalle bande ammesse** (Uden for de tilladte bånd):

- **STBY automatico** (Automatisk STBY) (standard): PA'en går i STBY, og der sendes uden den; ingen båndkommando mod det bånd. Før hver udsendelse fra programmet (CW, RTTY, tale, CW-tastatur) venter programmet på, at PA'en bekræfter STBY: bekræfter den ikke inden for et sekund, sendes der ikke. Også på et tilladt bånd venter det op til et sekund på, at PA'en bekræfter båndet: bekræfter den det ikke, sætter programmet den i STBY og sender kun med radioen.
- **Blocca la trasmissione del programma** (Bloker programmets sendning): ingen PTT, før du er tilbage på et tilladt bånd.
- **Solo avviso** (Kun advarsel).

Med **Rimetti OPER** (Gendan OPER) går PA'en selv tilbage til OPER, når du vender tilbage til et tilladt bånd, men kun hvis STBY blev sat af programmet, uden alarmer og efter at PA'en har bekræftet det rigtige bånd. Aldrig bånd-, STBY- eller OPER-kommandoer under sendning. Et båndskift eller en STBY, der bestilles under sending, udføres, så snart der er modtagelse igen.

Contestens bånd **blokerer aldrig** forstærkeren: uden for contesten køres der også til diplomer, inklusive WARC og 60 m. Med **Avvisa quando la banda non è del contest aperto** (Advar, når båndet ikke hører til den åbne contest) vises kun en advarsel.

> ⚠ Advarsel: Programmet kontrollerer kun de udsendelser, der går gennem det. Fodkontakt-PTT, VOX eller en nøgle tilsluttet radioen, og forstærkere, der selv følger radioen (CAT, BCD, Flex), slipper uden om kontrollen: programmet kan kun sætte PA'en i STBY. Vent efter et båndskift, til der står STBY, før du trykker på PTT. En sikker blokering kræver hardware (for eksempel INHIBIT-linjen på KPA500 og KPA1500).

#### ACOM 2000A: opvarmning, højspænding og «svarer ikke»

Ved tænding varmer 2000A's rør op i **2½ minut** (ACOM-manualen, afsnit 4.1; mindre hvis du tænder igen inden for et minut efter slukning). I den tid bliver forstærkeren i STBY, og der sendes kun med radioen.

- I den nederste bjælke vises **RISCALDAMENTO 2:13** (OPVARMNING 2:13) med nedtællingen. Tællingen starter fra forstærkerens besked «tænding udført», eller fra den tændingsimpuls, programmet har sendt.
- **OPER forbliver blokeret**, indtil forstærkeren bekræfter højspændingen: beskeden «HV ON», skift til OPERATE eller en måling af højspændingen over 1000 V. Hvis nedtællingen når nul uden bekræftelse, viser bjælken **RISCALDAMENTO: attesa alta tensione** (OPVARMNING: venter på højspænding), og OPER forbliver blokeret. Et klik på OPER viser årsagen.
- Hvis programmet forbinder til en 2000A, der allerede er tændt, kommer højspændingen inden for et par sekunder fra målingerne (parret «pl» i standardmålingerne). Indtil den kommer, viser bjælken **HV non confermata** (HV ikke bekræftet).
- Efter slukning (kommando eller knap på fjernbetjeningen) vises **RAFFREDDAMENTO** (AFKØLING) med de forløbne minutter: blæserne kører, indtil forstærkeren slukker af sig selv.

**Amplificatore non risponde: è acceso?** (Forstærkeren svarer ikke: er den tændt?) Hvis forstærkeren (ACOM S eller 2000A) ikke sender noget i 5 sekunder, vises denne advarsel. Hvis programmet kan tænde den (DTR/RTS-linjer, som standard begge), har advarslen knappen **Accendi** (Tænd): den sender impulsen på portens DTR/RTS-linjer (3 sekunder for 2000A, 1 for S). 2000A's protokol har ingen tændingskommando: der kræves et kabel, der fører DTR/RTS til tændingsindgangen. Så længe forstærkeren er tavs, tænder også et **klik på status** for forstærkeren den i stedet for at skifte OPER/STBY. Efter en kommanderet slukning vises advarslen ikke, men klikket for at tænde bliver.

**Fejlmeddelelser fra 2000A.** Forstærkeren sender fejl som et nummer (Exx) og en parameter. Hverken protokollen eller den officielle manual siger, hvilken tekst hvert nummer svarer til, så bjælken viser «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Fejl Exx (parameter yy): meddelelsen står på ACOM-fjernbetjeningens display). Den rigtige tekst står på displayet. Herunder meddelelserne fra tabel 8-1 i manualen til ACOM 2000A (juli 2020), oversat, med den anbefalede afhjælpning. Advarslerne V1–V4 (fjern styringen, styring for høj, brugerdata tabt, batteriadvarsel) har allerede deres navn.

| Meddelelse på displayet | På dansk | Hvad gør man |
|---|---|---|
| ADC - OVERFLOW | A/D-konverter uden for skala | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | fejl i antennestyreenheden | kontrollér kablet mellem INTERFACE-stikket og antenneenheden |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | antennerelæ sluttet (eller åbent), når det ikke burde være | CTR |
| ARC FAULT | overslag (lysbue) | prøv igen; kontrollér kabel, omskifter, antenne og jord (løse kontakter, isolation) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | automatisk beskyttelse: styring fjernet | styringen blev ikke fjernet inden for 10 s efter «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | fejl i båndomskifteren | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | fejl eller for lav forspænding | SP5; CTR |
| CAT CONNECTION FAULT | fejl i CAT-forbindelsen | kontrollér CAT-kablet og CAT-indstillingerne på forstærker og radio |
| COVER INTERLOCK OPEN | dækslets sikkerhedskontakt åben | kontrollér dækslet; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF til stede på det forkerte tidspunkt | effekt induceret af en nærliggende sender? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | styrefrekvens uden for området | kontrollér radioens frekvens; SP5 |
| DRIVE POWER TOO HIGH | styring for høj | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | for høj skærmgitter- / anodestrøm | RPA |
| FREQUENCY VIOLATION | frekvens ikke tilladt | forhandlerens frigivelse til det bånd kræves (licens) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | afgangsluft fra forreste / bageste rør for varm | luftindtag (bagpå) og udgang (over rørene) frie; RPA |
| G1: EXCESSIVE GRID CURRENT | for høj styregitterstrøm | RPA |
| G2: CURRENT TOO HIGH | skærmgitterstrøm for høj | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | fejl i skærmgitterkredsløbet | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | skærmgitterspænding for høj / lav | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | glødestrøm / -spænding uden for grænserne | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | glødetråde tændt før ventetiden begyndte | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | højspænding for høj / lav | RETE |
| HV TOO LOW AT POWER ON | højspænding for lav ved tænding | kontrollér transformatorens tilslutning (ACOM-manualen, afsnit 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | skærmgitter- / styregitter- / anodestrøm til stede, når den burde være nul | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | indgangsrelæ sluttet, når det burde være åbent | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | fejl i LOAD- / TUNE-kondensatoren | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | gemte data tabt: kontrollér batteriet | ACOM-manualen, afsnit 8.2 |
| LOW BATTERY DATA IS IN DANGER | lavt batteri, data i fare | ACOM-manualen, afsnit 8.2 |
| LOW AIRFLOW | utilstrækkelig luftstrøm | frie luftindtag; RPA |
| LOW GAIN | lav forstærkning | RPA; kontrollér kablet mellem radioens udgang og forstærkerens indgang |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | konflikt i mikroprocessoren / fejl i QSK | SP5 (for QSK også CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | motorspænding for høj / lav | RETE (for lav: kontrollér også transformatoren) |
| REFLECTED POWER TOO HIGH | reflekteret effekt for høj | kontrollér kabel, omskifter, antenne og jord; justér antennen til mindste SWR eller brug en tuner; prøv en anden antenne; RF induceret af en nærliggende sender? |
| REMOVE AND REDUCE DRIVE POWER | fjern og reducér styringen | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF på anoden / gitteret, når den burde være nul | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | skærmspænding til stede før ventetidens udløb | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | intern forsyning uden for grænserne | RETE |

Forkortelser: **SP5** = sluk forstærkeren i 5 minutter og prøv igen; **RPA** = reducér radioens styring og kør AUTO TUNE; **RETE** = kontrollér netspændingen, og at den passer til spændingsvælgeren; **CTR** = kontrollér styrekablet fra radioen til KEY-IN-indgangen.


### Rotorer

En til fire rotorer, i **Indstillinger › Antennerotorer…**. Den rotor, der var konfigureret i tidligere versioner, bliver automatisk til rotor 1. Uden rotorer forbliver hovedvinduet, som det var.

| Type | Tilslutning |
|---|---|
| YA-ROT på denne pc | UDP-kommandoer på port 12000 og tilbagemeldt position på 12001 (i YA-ROT skal lytning «PstRotator» være slået til) |
| YA-ROT-server på netværk | rotctld-protokol: port 4533 til den første rotor, 4534 til den anden… |
| Fjernstation (IP-TRX-CTRL) | serverens rotor 1–4, eller alle samlet, på samme forbindelse som radioen (server 0.6.5 eller nyere) |
| Hamlib | rotorens Hamlib-model og port |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | seriel port |
| PstRotator | UDP-kommandoer (standard 127.0.0.1:12000) |
| N1MM-format | UDP, port 12040 |

**For hver rotor**: navn, farve (viser og lobe på kortet), **dækkede bånd** (intet afkrydset = alle), lobens bredde, bidirektionel antenne, korrektion af aflæsningen, **forskydning** til når de drejes samlet (180 = antenne monteret bagvendt), elevation (hvis rotoren har det). **Rampen** får rotoren til at starte og stoppe blødt: 50 % af hastigheden, så 75 %, så 100 %, og omvendt før målet, med et valgfrit antal sekunder for hvert stykke. Den virker med Yaesu GS-232B og med rotctld (YA-ROT server): de øvrige styreenheder har ingen hastighedskommando. Loben bruges til kortet, til advarslen «fuori dal fascio» (uden for strålen) og til den automatiske drejning; fra 50 MHz og op, med VHF-modulet åbent, gælder den bredde pr. bånd, der er skrevet i modulet.

**Panel.** En linje under radioens stribe: til venstre den styrede rotor (**Alle** = dem for det aktuelle bånd; ved båndskift går den tilbage til Alle, og ingen antenne bevæger sig), graderne til manuel indtastning (med elevationen: `120/35`), **±°** (trin på 1, 2, 5 og 10 grader begge veje: klik i træk lægges sammen), **→ DX**, **LP** (lang vej), **⟲** og **⟳** (fri drejning) og **STOP**; derefter en rude pr. rotor med kompasrosen, positionen, målet og, hvis der er flere end én, dens egne **→ DX** og **STOP**. Dækker ingen rotor det aktuelle bånd, siger panelet det. Slås fra på fanen **Valgmuligheder**. Med **fri drejning** drejer antennen den vej, til du trykker STOP, eller til endestoppet eller kanten af en forbudt sektor; det kræver en rotor, der melder sin position. Fra 50 MHz og op vises ved siden af STOP en advarsel, når den skrevne station er uden for strålen, eller den retning, VHF-modulet foreslår: **Drej** fører antennen derhen. Med **Kraftig vind** slået til i valgmulighederne (slået fra som standard) læser programmet vinden fra Open-Meteo hvert kvarter og foreslår over grænsen at stille antennen i vindretningen; det flytter den ikke af sig selv. Stopper VHF-modulets lytterunde, fordi du har drejet antennen på anden vis, vises **Giro in pausa** (Runden er på pause) med **Riprendi** (Genoptag) og **Torna a …°** (Tilbage til …°): antennen bevæger sig kun ved et klik.

| Tast | Hvad den gør |
|---|---|
| Alt+L / Alt+Shift+L | drejer båndets rotorer mod stationen i kaldesignalfeltet / lang vej |
| Ctrl+Shift+B | **stopper alle rotorer** |

Efter et **STOP** siger programmet først «fermo» (står stille), når det ser, at antennen står stille. Kommer STOP ikke frem, gentager det kommandoen i to minutter og fortæller dig det; drejer antennen stadig efter tre STOP, så afbryd strømmen til styreenheden. EasyComm I har ingen STOP-kommando.

**Forbudte sektorer.** De skrives én pr. linje, i grader og med uret, med et navn, hvis du vil: `120-150 tetto del vicino`. Et interval mere på samme linje, eller et navn med to tal forbundet af en bindestreg (`casa 12-14`), afvises. Den tidligere måde, uden navne og med semikolon (`300-20; 90-110`), dur stadig. De ses med rødt på kompasroserne og på kortet (det fjernes på fanen **Valgmuligheder**), og lytterunden springer de etaper over, der ligger i dem. Rotoren kører ikke derhen, og hvis den styres direkte, vælger den en vej, der ikke går gennem dem; findes der ingen, bevæger den sig ikke, og programmet siger, hvilken sektor der forhindrer det. Med YA-ROT, PstRotator, N1MM-formatet og fjernserveren kontrolleres kun målet, fordi de selv bestemmer vejen.

**Sikkerhed.** Hvis rotoren er kommanderet, men positionen ikke ændrer sig i 10 sekunder, eller den drejer i mere end 120 sekunder, stopper programmet den og advarer (**Rotor blokeret** og **Længste drejning**, 0 = kontrol slået fra). Det kræver en rotor, der oplyser sin position.

Efter et sikkerhedsstop bevæger automatisk drejning, Månen og lytterunden ikke længere den rotor, før du første gang drejer den i hånden; STOP er ikke nok. Programmet minder om det: «Rotore …: fermato per sicurezza. Prova prima a girarlo a mano» (Rotor …: stoppet af sikkerhedshensyn. Prøv først at dreje den i hånden).

Hvis rotoren slet ikke starter, kan kommandoen være gået tabt: programmet gentager den to gange, med en advarsel, før den stoppes. Den samlede tid før stop er den samme.

> ⚠ Vigtigt: STOP og programmets kontroller erstatter ikke rotorens endestop.

**Automatisk drejning** (fanen **Valgmuligheder**): vælges særskilt for HF, for 50 og 70 MHz og fra 144 MHz og op, mellem **aldrig**, **kun hvis uden for strålen** og **altid**. På HF er standard **aldrig**, og den, der havde slået den til før, har den stadig fra 50 MHz og op. Når locatoren for stationen i kaldesignalfeltet er kendt (skrevet, fra call history eller fra KST-chatten), drejer rotoren efter 1,2 sekunder uden indtastning mod den; den flytter sig ikke for forskelle under 3°. Mens du kalder CQ (RUN), drejer den aldrig af sig selv på noget bånd: «fuori dal fascio» (uden for strålen) vises med **Drej** (på HF kun, hvis den automatiske drejning er slået til for det bånd). Mens du sender, også med PTT trykket i hånden, starter den ikke. Efter et STOP eller en manuel kommando (grader, **→ DX**, fri drejning) starter antennen ikke igen af sig selv for den station, heller ikke hvis du retter dens kaldesignal: panelet skriver «… è a 45°: fuori dal fascio» (… er på 45°: uden for strålen) med **Drej**, og den automatiske drejning genoptages med den næste station. Den starter heller ikke for en station, der er hentet fra QSO'erne «Da finire» (Uafsluttede). Fra 50 MHz og op er retningen ukendt uden lokator. I contester via Månen drejer den aldrig af sig selv: dér findes **Månen** i rotorpanelet. Med et klik følger antennen Månen, i azimut og, hvis rotoren har det, i elevation, og flytter sig for hver 2° (trinnet og minimumselevationen findes i valgmulighederne); hvis Månen står lavt, venter den på, at den kommer højere op. STOP eller en hvilken som helst anden rotorkommando slår følgningen fra. Knappen vises i contester med EME eller MOON i navnet, som ARRL EME.

**Drejeområde og overlap.** Drejeområdets start og slutning er som standard 0 og 360°. Nogle rotorer drejer ud over en hel omgang, op til 450° (f.eks. Yaesu G-450/G-800/G-1000 med GS-232, mange SPID): med **Drejeområdets slutning** over 360 tager programmet den **korteste vej** fra den aktuelle position. Hvis antennen står på 400° (altså 40° i overlappet), og du beder om 30°, kører rotoren til 390° i stedet for at dreje 370° tilbage; fra 350° mod 10° går den over nord og stopper på 370°. Gælder for GS-232, SPID, EasyComm og Hamlib (kontrollér, at modellen accepterer mere end 359°). **Nord passante (fine corsa a Sud)** (Passerer nord (endestop mod syd)) er til rotorer, der passerer nord; deres overlap ligger mod syd og skrives i **Overlap a Sud** (Overlap mod syd) (SPID, EasyComm og Hamlib; ikke GS-232). Den guidede gennemgang spørger om endestop, overlap og sektorer for hver rotor og har **Prova: gira di 10°** (Test: drej 10°), som kun starter ved et klik. YA-ROT, PstRotator og fjernserveren håndterer selv drejeområdet.

### SO2R: OTRSP-enhed

YA-CONTEST styrer SO2R-omskiftere med protokollen **OTRSP** (Open Two Radio Switching Protocol af K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI og lignende. Det indstilles i **Impostazioni › Radio, keyer e audio › SO2R** (Indstillinger › Radio, keyer og lyd › SO2R).

| Felt | Standard | Hvad det gør |
|---|---|---|
| Dispositivo (Enhed) | ingen | OTRSP |
| Porta COM del dispositivo (Enhedens COM-port) | | omskifterens serielle port (også virtuel) |
| Velocità (Hastighed) | 9600 | 9600 8N1 ifølge protokollen |
| Cuffie (Hovedtelefoner) | kun radioen med fokus | mono (RX1/RX2), stereo med radio 1 til venstre (RX1S/RX2S), omvendt stereo (RX1R/RX2R) |
| Banda al dispositivo (Bånd til enheden) | slået fra | ved hvert båndskift sendes BAND1 og AUX1 med Yaesus BCD-kode (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), til hjælpeudgangene brugt som båndafkoder |

Hvad programmet gør:

- Ved start spørger det om navn og firmware (**?NAME**, **?FW**) og viser dem i bjælken; nogle enheder svarer ikke, og kommandoerne sendes alligevel. Derefter sender det **TX1** og valget af hovedtelefoner for radioen med fokus.
- **Før hver sending** fra programmet (CW, RTTY, tale, TUNE) flytter det sendefokus til den radio, der sender (TX1/TX2), og venter 20 ms på relæerne. **Aldrig under sending**: kommandoen afvises.
- Hovedtelefonerne følger radioen med fokus i den valgte tilstand. Hvis enheden ikke kan stereo eller omvendt stereo, bruger den, hvad den kan (protokollens regel).
- Hvis enheden beder om at afbryde sendingen (hændelsen **$AB**, for eksempel fordi du har skiftet radio fra dens panel under PTT), afbryder programmet den.
- PTT og CW kan gå gennem linjerne RTS (PTT) og DTR (CW) på samme port: vælg den port til PTT (rts) og til CW (dtr) i fanen **Trasmissione** (Sending).

**Manuel test**: knappen **Prova manuale…** (Manuel test…) åbner et panel med TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, udgangen AUX1 og forespørgslerne «?» (ping), ?NAME, ?FW, ?TX og ?RX. Nedenunder er loggen over det, der går over porten. Den bruger enheden, der allerede er tændt, eller åbner den port, der er valgt i vinduet.

> ⚠ Advarsel: I dag styrer YA-CONTEST **kun én radio**: fokus er altid på radio 1, og radio 2 kan kun afprøves fra det manuelle panel. Til fuld SO2R mangler den anden radio (CAT), den anden indtastningslinje, tasterne til at bytte fokus og stereo (som Ctrl+Alt i DXLog) og skiftevis CQ på de to radioer. Protokollen er testet med en simuleret enhed, ikke med en rigtig omskifter.

## 11. Cluster og spots

I **Impostazioni › Rete…** (Indstillinger › Netværk…), sektionen **Cluster / RBN / skimmer**, vælger du en node fra listen: 58 offentlige noder med CW/RTTY-skimmer (filen `data/clusters.csv`), først RBN-serverne, derefter de italienske noder, de europæiske og resten af verden. Ved siden af navnet står skimmertypen. Eller vælg en af dine to **indirizzi tuoi** (egne adresser, host:port). Med **Connetti all'avvio** (Forbind ved start) forbinder programmet med dit kaldesignal; som standard er det slået fra. Sender clusteret ikke noget i 15 minutter, forbinder programmet selv igen og siger det i bjælken nederst.

| Aktivitet | Anbefalet node |
|---|---|
| CW-contest | en nærliggende node med CW-skimmer |
| RTTY-contest | `telnet.reversebeacon.net:7000`, eller et cluster med RTTY aktiveret (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

Under en contest er RBN-strømmen på hundredvis af spots i minuttet: brug hellere en nærliggende node med filtre på serversiden. Filterkommandoerne står i `docs/CLUSTER.md`.

### Bandmap

Panelet **Bandmap e cluster** (Bandmap og cluster) viser spots på det aktuelle bånd på deres frekvens, uden grænse for antallet (et spot forsvinder først, når det udløber, som standard efter 30 minutter), på en lodret lineal som i QARTest:

- **lineal til venstre** med frekvenserne; **klik på linealen**: radioen går til den frekvens (værktøjstippet under musen viser hvorhen);
- **orange linje**: radioens frekvens; bandmappet følger den;
- **mærket «CQ»** med en stiplet linje (kun HF): dér, hvor du kaldte; et klik går tilbage dertil i RUN, som Ctrl+Q;
- **det svage mærke «non chiamata»** (ikke kaldt): en station, der er skrevet i S&P og forladt, før du kaldte den (kapitel 5). Den sendes ikke til clusteret;
- **musehjul**: ruller gennem båndet; **Ctrl + musehjul** eller knapperne **+ / −** i titlen: zoom (valget huskes);
- etiketter tæt på hinanden overlapper ikke: de rykker en linje ned, med en streg der peger på den rigtige frekvens;
- i alle automatiske layouts er bandmappet den første kolonne til venstre;
- **Ctrl+A**: viser eller skjuler bandmappet (i det store layout lukkes kolonnen og loggen bliver bredere);
- i **Impostazioni › Rete…** (Indstillinger › Netværk…), afsnittet **Band map**: **rækkefølgen** (stigende eller faldende frekvenser oppefra og ned) og de **frie områder**: hvis feltet er markeret, farves de dele af båndet, der ligger mindst 500 Hz (CW, RTTY, digitale) eller 3,5 kHz (SSB, AM, FM) fra ethvert spot, med den valgte farve (som standard gennemsigtig grøn, #3338B000); begge værdier ændres der. De beregnes kun ud fra de modtagne spots: et område uden spots er ikke nødvendigvis frit i luften. På VHF og UHF holdes fyrsegmenterne udenfor, ligesom det, der ligger ud over båndet (146 MHz på 2 m), og i telefoni den nederste del til CW og EME (under 144,150). Fra 50 MHz og op afhænger afstanden i telefoni af den styrke, der ses i spektret: 3 kHz fra svage stemmer, op til 10 kHz fra de meget kraftige. Startes den automatiske CQ tæt på kaldefrekvensen (f.eks. 144,300), vises en advarsel, men CQ'en sendes alligevel. I det samme afsnit vælger du, **hvor længe spots bliver**, fra 5 til 240 minutter: én varighed for dem, der er skrevet af personer (cluster og chat), og én for de automatiske (RBN og skimmere), som standard 30 og 30. Den samme varighed gælder for panadapteren. Er band map for fuldt med RBN, så sænk den anden;

- farver som i N1MM: med grønt dem, der er mindst to forskellige multiplikatorer værd, med rødt dem, der er én værd, med lyseblåt de nye, med gråt overstreget de dobbelte; med mat gråt (ikke overstreget) de stationer, reglerne ikke lader dig køre (ARRL DX fra Italien: dem, der ikke er W/VE). De forbliver synlige, tæller som optagne frekvenser i de ledige huller til CQ, og Ctrl+Op/Ned springer dem over; status genberegnes ud fra loggen ved hver ændring, pr. bånd og pr. mode; Multiplikatorer fremhæves: kaldesignal på helt grøn eller rød baggrund.
- **spottets kommentar tæller**: programmet læser de værdier fra udvekslingen, som den åbne contest har brug for, og bruger dem til at afgøre, om spottet er en multiplikator. Det genkender IOTA-referencer («IOTA EU-123», «EU123», «EU-123 Isle of X»), locatorer («JN61FW»; med to locatorer på formen «IO91<ES>JN70» gælder den anden, den spottede stations), CQ-zoner («Z14», «zone 14», «CQZ 14») og ITU-zoner («ITU 28»), koderne fra contestens lister (provinser, USA-stater, VE-provinser, sektioner…), når der kun er én i kommentaren, eller nøgleordet står der («PROV NA», «STATE IN», «DOK P03»). Almindelige ord, der ligner koder (IN, OR, ME, NA, TO…), gælder kun efter nøgleordet. Det, et spot har sagt, forbliver kendt for stationen, også når der senere kommer et spot uden kommentar (f.eks. fra RBN); siger kommentaren intet, gælder loggen, call history, landet (IOTA) og de kendte locatorer;
- i IOTA-contests står den læste reference ved siden af kaldesignalet; er multiplikatoren allerede kørt i spottets mode, men mangler i den anden mode på samme bånd, vises **→SSB** (eller **→CW**), og når spottet kommer, en kort besked nederst («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Det gælder alle contests, hvis multiplikatorer tæller pr. mode;
- spots på bånd uden for contesten kommer ikke med; spots i modes uden for contesten vises ikke (moden er den, der er angivet i spottet, ellers udledes den af frekvensen);
- **kun én plads**: af en station bliver kun det seneste spot pr. bånd og mode; ligger to spots inden for 1 kHz, gælder den mest præcise frekvens. Usikre spots («forse …» (måske …)) har ikke multiplikatorernes fyldte baggrund;
- **klik** på et spot: QSY, kaldesignal i feltet og skift til S&P, som N1MM. Radioen får også **spottets mode**, hvis spottet angiver den, hvis contesten kun har én mode, eller hvis frekvensen ligger i et entydigt stykke af båndet (20 m: CW op til 14070, SSB fra 14112; 144, 432 og 1296 MHz: CW under ,150, SSB derfra og op), og kun hvis contesten omfatter den; i de usikre stykker ændres moden ikke;
- **split og RIT** slås fra, når du går til et spot, skriver en frekvens eller skifter bånd; drejer du VFO'en, bliver de. Siger kommentaren, hvor stationen lytter («UP 2», «DN 1», «QSX 14205»), viser spottet det, og **endnu et klik på det samme spot slår split til** på den frekvens. «UP» uden tal betyder 1 kHz i CW og digitale modes, 5 kHz i telefoni;
- **Ctrl+↑ / Ctrl+↓**: forrige eller næste spot på båndet, idet dobbelte, spots «forse …» (måske …) og spots skjult af filtrene springes over;
- **højreklik** på et spot: fjerne det, eller **… è di…** (… er fra…) for at give stationen det rigtige land (kapitel 5);
- **under sending** (CW-, RTTY- eller talebesked, CW-tastatur, PTT sluttet, eller radioen siger, at den er i TX, også med mikrofonens PTT eller pedalen) flytter klik på spots og på linealen, Ctrl+↑/↓, klik på etiketterne og på panadapterens spektrum og QSY'er bedt om af VHF-modulet **ikke radioen**: kun advarslen «In trasmissione: QSY bloccato» (Under sending: QSY blokeret) vises. Så ændrer et uopmærksomt klik ikke frekvensen (og forstærkerens eller båndafkoderens bånd), mens der går RF ud. Også lytterunden og den automatiske drejning stopper. Ser radioen altid ud til at sende, så slå **Trasmissione letta dalla radio** (Sending læst fra radioen) fra (kapitel 15).

**Filtre.** Knappen **Filtri** (Filtre) i band map'ens titel åbner en menu; valgene huskes fra start til start og gælder også for panadapterens etiketter (og for panadapteren i VHF-modulet) og for Ctrl+↑/↓:

- **Vis kørte stationer på deres frekvens**: stationer kørt i S&P bliver i band map'en, hvor du kørte dem, i den tid, der er valgt under **Behold kørte stationer i** (som standard 1 time). Hvis et cluster-spot placerer dem et andet sted, flyttes de straks. QSO'er kørt i Run markeres ikke: der er frekvensen din egen;
- **Markér stemmer set på panadapteren (SSB?)**: se panadapteren;
- **Voci dove c'è un collegato: in grigio («forse…») e saltate con Ctrl+Su/Giù** (Stemmer, hvor der er en kørt station: i gråt («måske…») og sprunget over med Ctrl+Op/Ned): slået til som standard;
- **Kassér FT8- og FT4-spots**: slået til som standard, fjerner de spots, som FT8-skimmere i nogle clustere sender i snesevis på samme frekvens. De genkendes på mode, kommentar eller frekvens. Gælder ikke, hvis du kører FT8 eller FT4 eller en rent digital contest;
- **Nascondi i doppi** (Skjul dobbelte);
- **Nascondi i già collegati (banda e modo)** (Skjul allerede kørte (bånd og mode)): også stationer, som reglerne ville tillade at køre igen;
- **Solo moltiplicatori** (Kun multiplikatorer);
- **Nascondi oltre 800 km (dai 50 MHz in su)** (Skjul over 800 km (fra 50 MHz og op)): slået fra som standard; antallet af km ændres i **Impostazioni › Rete…** (Indstillinger › Netværk…). Stationer uden kendt lokator bliver vist, og det gør de, der har skrevet til dig i chatten eller har en sked med dig, også;
- **Un posto solo per stazione, banda e modo; salta gli spot «forse…»** (Kun én plads pr. station, bånd og mode; spring spots «måske…» over): slået til som standard;
- **Andando su uno spot metti la radio nel suo modo (CW, SSB, RTTY)** (Når du går til et spot, sættes radioen i dets mode (CW, SSB, RTTY)): slået til som standard;
- **Cambiando stazione spegni split e RIT, e proponi lo split degli spot «UP»** (Slå split og RIT fra, når du skifter station, og foreslå split for «UP»-spots): slået til som standard;
- **Skimmer: anche chi è in QSO** (Skimmer: også dem, der er i QSO): om også de stationer skal vises, som skimmeren på denne pc hører svare en anden uden at kalde CQ. Det vælges hver for sig **på HF** (slået fra som standard) og **fra 50 MHz og op** (slået til som standard);
- **Punti minimi** (Mindste point): kun spots, der ville være mindst så mange point værd (stationer, der ikke kan køres, forsvinder);
- **kilderne**: cluster-spots, RBN og clusterets skimmere, denne pc's skimmer, ON4KST-chat (kun panadapter);
- **Mostra tutto** (Vis alt) fjerner filtrene.
- **Advar, når jeg bliver spottet**: en advarsel, når dit kaldesignal dukker op i clusteret, mens du kalder CQ, især hvis frekvensen eller kaldesignalet er forkert. Slået til som standard. Hvis reglerne for din klasse forbyder cluster, så brug det ikke.

Med et filter slået til er knappen fed og siger, hvor mange spots den skjuler, f.eks. «Filtri (12)». De grå stationer, der ikke kan køres, forbliver synlige, indtil et filter fjerner dem. Skjulte spots **tæller stadig** som optagne frekvenser i de ledige huller til CQ: en skjult dobbelt får ikke et ledigt hul til at dukke op, hvor der er nogen i luften.

Uden cluster siger panelet «Cluster non collegato: Impostazioni › Rete.» (Cluster ikke forbundet: Indstillinger › Netværk.).

**Sende et spot.** Makroen `{SPOT}` (som standard CW F10) sender `DX frequenza nominativo` for kaldesignalet i feltet. **Alt+F3** gør det samme; med tomt felt sender den den seneste QSO kørt her, med **dens egen** frekvens, hvis den er under 10 minutter gammel. **Ctrl+Alt+F3** spotter dig selv: i contests, hvor programmet ved, at det er forbudt, beder det først om bekræftelse (**Manda lo stesso** (Send alligevel) eller **Annulla (Esc)** (Annuller (Esc))); i de andre kontrollerer du selv reglementet.

### Båndåbninger (fra spots)

**Vis › Båndåbninger (fra spots)…** viser for hvert af denne stations HF-bånd og hvert kontinent, hvor mange forskellige stationer der er hørt fra dit kontinent i de sidste 10 minutter, og udviklingen i de sidste 3 timer. Med mindst 5 stationer fremhæves båndet: det er åbent. Et klik på båndet stiller radioen dertil. Clusteret skal være forbundet, helst med RBN.

### Hvor jeg høres (RBN)

**Vis › Hvor jeg høres (RBN)…** viser, hvilke skimmere der hører dit CQ: for hvert af denne stations bånd og hvert kontinent hvor mange der er de seneste 15 minutter, medianstyrken og udviklingen de seneste 3 timer. Nedenunder står listen over skimmerne, den stærkeste først. Den hjælper med at vælge bånd og antenne eller med at se, om det kan betale sig at skifte frekvens. Skimmere hører kun CW og RTTY, og der skal bruges en cluster-node, der sender RBN-spots.

## 12. Multi-operatør

Flere kopier af YA-CONTEST på et netværk deler loggen, med sende-interlock. Det indstilles i **Impostazioni › Rete…** (Indstillinger › Netværk…), sektionen **Multi-operatore (più PC in rete)** (Multi-operatør (flere pc'er på netværk)).

1. Alle stationer åbner samme contest.
2. På én station: **Collega più postazioni** (Forbind flere stationer) slået til, **Questa postazione** (Denne station) = principale (primær).
3. På de andre: secondaria (sekundær), med **Indirizzo della principale** (Den primæres adresse, f.eks. 192.168.1.10).
4. **Nome della postazione** (Stationens navn) forskelligt på hver (f.eks. RUN1, MULT; tomt = pc'ens navn). Har to pc'er samme navn, afvises den anden med en meddelelse om, at navnet skal ændres.
5. Samme **Porta TCP** (TCP-port, standard 12070). **Parola segreta** (Hemmeligt ord) laver den primære selv: på de andre skal det ikke skrives.
6. **Trasmettitore** (Sender): 1 (run) eller 2 (mult / TX2).

**Lad en pc komme med.** Første gang beder en sekundær station om at komme med: øverst, på begge pc'er, vises den samme kode på 6 cifre. Stemmer den, trykker du på **Accetta** (Acceptér) på den primære. Pc'en modtager ordet og bliver stående blandt **PC di fiducia** (Betroede pc'er) (**Impostazioni › Rete…** (Indstillinger › Netværk…)): derefter kommer den selv på. Efter et **Rifiuta** (Afvis) bliver den pc ikke ved: **Chiedi di nuovo** (Spørg igen) prøver igen.

Viser en betroet pc sig med en anden nøgle, stopper netværket og spørger: tryk kun på **È lo stesso PC** (Det er den samme pc), hvis du har geninstalleret den eller lagt en ældre version på den. **Togli** (Fjern) på den primære fjerner en pc fra netværket og ændrer ordet; de andre får selv det nye.

En pc med en ældre version kan ikke bede om at komme med: opdater den, eller kopiér ordet til den i hånden (**Mostra** (Vis) eller **Copia** (Kopiér) på den primære). Opdater alle pc'erne samtidig, aldrig mens contesten er i gang.

Hver stations QSO'er og QTC'er kommer ind i de andres log; ændringer og sletninger også. En log, der allerede er fyldt, starter med den første synkronisering. Forbindelsens status vises i bjælken nederst. Ved siden af loggen ligger filen `.multiop.json` med delingens status. I tester med løbenummer **reserveres nummeret hos den primære station**, når du sender udvekslingen (på fone når du går fra kaldesignalet til udvekslingen): det er det nummer, der kommer i loggen, og så længe netværket virker, sender to operatører aldrig det samme. Hvis QSO'en ikke lykkes, bliver nummeret et hul i rækken. Hvis den primære station ikke svarer, fortæller en advarsel, at den pågældende pc's egen tæller bruges.

**En anden log.** Har loggen på en sekundær station et andet kaldesignal (også hvis den er tom), eller QSO'er mere end 3 timer fra netværkets, udveksles ingen QSO'er, før du vælger: **Log nuovo vuoto** (Ny tom log) (fyldes med netværkets QSO'er; den nuværende bliver i arkivet), **Unisci** (Flet) (de to logs bliver til én, for alle) eller **Annulla** (Annuller) (stationen forbliver afbrudt; **Collega** (Forbind) i striben øverst prøver igen). En prøvelog lavet kort før contesten kan se ens ud: kontrollér selv.

**Pc'ernes ur.** Afviger uret på en station mere end 2 sekunder fra den primæres, vises en advarsel. Urene ændres ikke: synkronisér dem i styresystemet.

**CLEARLOG og sletninger.** På netværket er der kun én log. **CLEARLOG** kan kun gives fra den primære station og tømmer loggen på dem alle, efter at der er lavet en kopi (kapitel 16). Også en QSO slettet med Del forsvinder hos alle: er den kørt af en anden station, siger spørgsmålet hvilken.

### Stationer på netværket og beskeder (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (Vis › Stationer på netværket og beskeder…) (**Alt+J** eller **Alt+I**, som også lukker det) åbner et vindue, der viser, hvad hver station laver: operatør, bånd, frekvens, mode, RUN eller S&P, antal QSO'er, seneste QSO og de bånd, den kan bruge (kolonnen **Sue bande** (Dens bånd)). Din egen række er fremhævet; den gule prik er ved den, der sender. Har en anden station valgt bånd, som også er dine, siger en stribe øverst det: **Va bene così** (Det er i orden) fjerner den. Den blokerer intet.

- **Beskeder.** Skriv nederst, og tryk på **Enter**: markøren går tilbage til kaldesignalet. **Alt+G** går direkte til at skrive. I **A:** (Til:) vælger du **tutti** (alle) eller en enkelt station, også med et klik på dens række. Stjernen markerer de beskeder, der kun er skrevet til dig.
- **Passa nominativo** (Send kaldesignal videre) sender kaldesignalet i feltet, frekvensen og moden til den valgte station. Modtageren får knappen **Vai a …** (Gå til …) og spottet i sin band map.
- Når der kommer en besked, vises vinduet af sig selv, og markøren bliver i kaldesignalet. Fjerner du **Compare da sola quando arriva un messaggio** (Vises af sig selv, når der kommer en besked), læses beskeden i bjælken nederst, når vinduet er lukket.

Beskederne bliver der, så længe programmet er åbent.

### Hvis den primære station stopper

Svarer den primære, men lader den ikke pc'en komme med, viser striben «Non collegato» (Ikke forbundet) og årsagen: hemmeligt ord, ur, navn allerede i brug, anden contest. I så fald vises **Diventa principale** (Bliv primær) ikke: der ville blive to af dem.

Efter 5 sekunder uden svar vises på de sekundære stationer striben «Rete caduta dalle …» (Netværket har været nede siden kl. …) øverst. Alle fortsætter med at logge på hver sin pc.

1. På **kun én pc** trykker du på **Diventa principale** (Bliv primær) og bekræfter: fra da af er det den, der uddeler løbenumre og tilladelser til at sende.
2. De andre stationer på det samme lokalnetværk forbinder sig selv dertil, og QSO'erne flettes uden dubletter. Med et VPN, eller hvis firewallen blokerer annonceringerne (UDP, samme nummer som TCP-porten), ændrer du selv **Indirizzo della principale** (Den primæres adresse) i **Impostazioni › Rete…** (Indstillinger › Netværk…).
3. Når den gamle primære station vender tilbage, spørger den, hvad der skal gøres: **Diventa secondaria** (Bliv sekundær) eller **Resta principale** (Forbliv primær).

Løbenumre, der er sendt af to stationer, mens netværket var nede, markeres (**Vedi** (Vis) viser listen), men ændres aldrig: det er dem, modstationerne har noteret. Striben om netværket slås fra i **Impostazioni › Rete… › Rete caduta** (Indstillinger › Netværk… › Netværk nede).

### Senderegler

Med **Regole di trasmissione** (Senderegler) sat til «Automatica (dal contest e dalla categoria)» (Automatisk (ud fra contesten og kategorien)) kommer reglerne fra den åbne contests reglement og fra kategorien (kapitel 4):

| Kategori | Contest | Regler |
|---|---|---|
| single-op | alle | ét signal ad gangen; båndskift er kun begrænset, hvis kategorien begrænser dem (f.eks. EUHFC: 10 skift af bånd og mode pr. time) |
| MULTI-OP, LIMITED eller UNLIMITED | alle | ét signal pr. bånd |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | to signaler på forskellige bånd, højst 8 båndskift pr. time pr. sender |
| MULTI-OP, TWO | ARRL DX | som ovenfor, med 6 skift pr. time |
| MULTI-OP, TWO | IARU HF | to signaler på forskellige bånd |
| MULTI-OP, ONE | CQ WW CW og SSB, All Asian, ARI DX, Russian DX, SAC | run plus mult-station på et andet bånd, kun nye multiplikatorer; 10 minutter pr. bånd |
| MULTI-OP, ONE | CQ WW RTTY | run plus mult-station på et andet bånd, kun nye multiplikatorer; højst 8 båndskift pr. time pr. sender |
| MULTI-OP | WAE | run plus mult-stationer på andre bånd, kun nye multiplikatorer; 10 minutter pr. bånd kun for run |
| MULTI-OP, ONE | CQ WPX, ARRL DX | ét signal ad gangen, højst 10 båndskift pr. time |
| MULTI-OP, ONE | IARU HF | ét signal ad gangen, 10 minutter pr. bånd |
| MULTI-OP, ONE | WW Digi | ét signal ad gangen, højst 8 båndskift pr. time |
| MULTI-OP, ONE | ARRL 10 m | ét signal ad gangen |

De andre contests følger deres definition. Vinduet viser, hvilken regel der gælder for den åbne contest. De øvrige punkter i listen gennemtvinger et bestemt reglement.

Før hver sending (makro, tale, TUNE, CW-tastatur) beder stationen om tilladelse; hvis reglerne ikke tillader det, starter sendingen ikke, og bjælken nederst siger hvorfor. Mult-stationen sender kun, hvis det aktuelle kaldesignal er en ny multiplikator, hvor reglen kræver det.

**TX VIETATO** (TX FORBUDT). Når reglen ikke lader dig sende, blinker der over loggen en rød ramme med den gule tekst **TX VIETATO**, årsagen og den resterende tid: «20 m libera alle 18:32 · mancano 4:10» (20 m frit kl. 18:32 · endnu 4:10), «cambi finiti: libera alle …» (skiftene er brugt op: frit kl. …), «stazione mult: solo nuovi moltiplicatori» (mult-station: kun nye multiplikatorer), «è la banda della run» (det er run-stationens bånd), eller hvilken station der sender. CW, RTTY, digitale modes, talebeskeder og TUNE er blokeret, også hvis netværket falder ud; **mikrofonen ikke**: i telefoni bestemmer du selv. En QSO kørt, mens reglen forbød det, bliver i loggen og kommer blandt dem, der skal gennemses (kapitel 5). Rammen slås fra i **Impostazioni › Rete… › TX VIETATO** (Indstillinger › Netværk… › TX FORBUDT); blokeringen bliver.

**Én operatør, to pc'er og to radioer.** Beskeden i en QSO stopper den anden radios CQ, også den automatiske; tryk på F1 for at genoptage den. Er den anden ved at sende beskeden i en QSO, venter din og starter selv, når den er færdig, højst i 30 sekunder; **Esc** fjerner den. Her får den anden radios signal ikke **TX VIETATO** (TX FORBUDT) til at vises.

**Flere operatører på samme bånd.** QSO'en går forud for CQ. Er en anden station i QSO, stopper din automatiske CQ, sendelinjen viser, hvem der ventes på («CQ: aspetto, POSTO2 è in QSO con DL1ABC» (CQ: venter, POSTO2 er i QSO med DL1ABC)), og derefter fortsætter den af sig selv. Den andens QSO gælder, så længe der står et kaldesignal i dens felt, og i 45 sekunder efter dens seneste sending. F1 trykket i hånden, uden automatisk CQ, sendes med det samme. Slås fra i **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Indstillinger › Netværk… › Automatisk CQ og andres QSO'er).

**Hvem der kørte QSO'en.** Skriv **RUN** eller **MULT** i kaldesignalfeltet for at angive, om denne pc er sender 1 eller 2. Også med kun én pc gælder det for de følgende QSO'er, hvis kategorien har to signaler. Nummeret står i den sidste kolonne i Cabrillo og rettes i **Modifica QSO** (Rediger QSO).

> ⚠ Advarsel: Reglerne kommer fra contestdefinitionerne, og reglementerne ændres fra år til år: kontrollér dem før contesten. Multi-operatør er kun afprøvet med simulerede tests, ikke med to rigtige pc'er på netværk: lav en prøve før contesten.

### IAC i gruppe: flere operatører, hver med sit kaldesignal

I IAC må hvert kaldesignal kun bruges af sin egen indehaver. En gruppe kan køre med én fælles log, fra samme pc eller fra flere pc'er på netværk: hver operatør har egne dobbelte, egne bonusser, egne point og egne EDI-filer. Med et sektionskaldesignal (IQ) er loggen fælles, med operatørerne i feltet operatører.

**Operatørerne.** I **Impostazioni › Operatori, ognuno col suo nominativo…** (Indstillinger › Operatører, hver med sit kaldesignal…) trykker du på **Aggiungi un operatore** (Tilføj en operatør) og skriver kaldesignal, lokator, watt, navn, e-mail, PClub (ARI-sektionens kode, 3 tegn) og om nødvendigt underkategorien. Tom lokator og tomme watt er som for loggens ejer. Øverst står de regler, du skal kende, før I begynder. Retter du et kaldesignal, også ejerens, ændres det i de QSO'er, der allerede er kørt, og i de uafsluttede, her og på de andre forbundne stationer; den, der dér er operatør med det kaldesignal, får det rigtige. En ny log begynder med ejeren.

**Skifte operatør.** Klik på kaldesignalet ved siden af **Operatore:** (Operatør:), under felterne, og vælg, hvem der kører nu; eller skriv **OPON** og Enter. Fra da af er kaldesignal, lokator og effekt vedkommendes egne i beskederne, i QSO'erne og i pointtallet. I loggen viser kolonnen **Operatore** (Operatør), hvem hver QSO tilhører. Når loggen åbnes igen, begyndes der med den, der kørte sidst.

**Flere pc'er på netværk.** Hver QSO tilhører fortsat den, der har kørt den. Men **operatørernes data sendes ikke over netværket**: kaldesignal, lokator og resten skal skrives på hver pc. Kun rettelsen af et kaldesignal sendes, til de pc'er, der er forbundet i det øjeblik: på en pc, der ikke var forbundet, skal du også rette det dér. Kommer der en QSO fra en operatør, som ikke findes dér, vises der på linjen **Operatore** (Operatør) **⚠ NOMINATIVO: da completare** (⚠ KALDESIGNAL: skal udfyldes): klik, kontrollér kaldesignal og lokator, og tryk så **OK**. Vedkommendes QSO'er tæller ikke for de andre; så længe lokatoren er tom, regnes kilometerne fra ejerens. Står der «?» i stedet for kaldesignalet, så skriv, hvem der kørte de QSO'er.

**Kopiér fra den forrige log.** Laver en liste, **logger ingen QSO'er**: reglementet kræver, at hver operatør virkelig kører sin egen.

- Listen viser de stationer, den forrige operatør, eller en anden du vælger, har kørt på det bånd og i den runde.
- Et klik på en station, eller **Alt+D** for den første, sætter kaldesignalet og lokatoren i felterne, til bekræftelse. Frekvensen ændres ikke, og der sendes intet.
- Kald stationen, og kør QSO'en: den kommer i loggen med Enter, med sin egen rapport og sin egen tid. Derefter forsvinder stationen fra listen.

**Én EDI pr. operatør og pr. bånd.** **File › Prepara i log EDI per l'invio…** (Fil › Klargør EDI-logs til indsendelse…) skriver dem alle på én gang; med **File di:** (Filer fra:) vælger du, hvis kontrol du vil se. Alle sender selv deres egne. Underkategorien (NEWBIE, PORTATILE) skrives i filens noter. Importerer du en EDI-, Cabrillo- eller ADIF-fil fra en operatør, som ikke findes i loggen, kommer vedkommende med i gruppen med sine QSO'er; oversigten før importen siger det. Kontrollér derefter vedkommendes data blandt operatørerne.

**Hvad der sendes, og med hvilket kaldesignal.** En QSO sendes kun med kaldesignalet på den, der har kørt den. Hvor tjenesten kun tager ét kaldesignal, udelades de andre QSO'er, og en advarsel siger, hvor mange de er.

| Udgang | QSO'er, der sendes | Kaldesignal |
|---|---|---|
| LoTW, og QRZ fra afsendelsesvinduet | dem fra den, der kører nu; for de andre skifter du operatør og gentager | den, der kører, med sin egen Station Location og sin egen QRZ-nøgle |
| QRZ, mens du kører | ejerens | ejeren |
| Club Log | kun én operatørs | det, der er skrevet i **Nominativo del log** (Loggens kaldesignal); er det tomt, ejeren |
| QLog, ADIF, CSV, QSL-etiketter | alle | hver sit |
| UDP-veje | alle; har vejen et **nominativo di stazione** (stationskaldesignal), kun de QSO'er, der hører til det | hver sit |
| Cabrillo og oversigt | dem fra den, der kører nu | den, der kører |
| EDI | alle, én fil pr. operatør og pr. bånd | hver sit |
| Online pointtal | pointtallet for den, der kører nu | den, der kører |
| Kopi til stationsloggen | dem med den logs kaldesignal | stationsloggens |

> ℹ Bemærk: Der vises en advarsel, hvis dit kaldesignal har /QRP, /P eller /M, eller hvis du i gruppe er i CW eller i en digital mode: reglementet forbyder det, programmet blokerer ikke. Aldrig to operatører, der sender samtidig. Linjen **Operatore** (Operatør) slås fra med **Operatori in gruppo** (Operatører i gruppe) (kapitel 15).

## 13. Netværk: Club Log, QRZ, QLog, online pointtal, WSJT-X

Alt i **Impostazioni › Rete…** (Indstillinger › Netværk…); med OK genstartes forbindelserne.

### Andre programmer (UDP)

**Messaggi UDP come N1MM** (UDP-beskeder som N1MM) (til 127.0.0.1:12060): RadioInfo og spots, til programmer som HamContestMap, rotorer, statistik og **båndafkodere på netværket**. QSO'erne sendes via afsendelsesvejene. Flere destinationer adskilles med et mellemrum, f.eks. `127.0.0.1:12060 192.168.1.255:12060` (den anden er broadcast på hjemmenetværket).

**RadioInfo** sendes **straks** ved hvert skift af bånd, mode, sending (start og slut på TX), split eller TX-frekvens, Run/S&P, og når frekvensen flytter sig mere end tærsklen **RadioInfo subito oltre (Hz)** (RadioInfo straks over (Hz)) (standard 1000 Hz; små flytninger lægges sammen). Tætte ændringer, som en VFO drejet hurtigt, samles: højst 5 pakker i sekundet, og den sidste tilstand sendes altid. Uden ændringer sendes den alligevel hvert 10. sekund, som N1MM. Pakken har felterne fra N1MM's dokumentation: `Freq` og `TXFreq` i **tiere af Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` og `FocusRadioNr` (i dag 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (den vagthavende operatør), `FunctionKeyCaption` (den sidst brugte F-tast), `RadioName` og `IsConnected` (radioen forbundet via CAT).

**Båndafkodere på netværket.** Båndafkodere, der læser N1MM's RadioInfo, som **StationLink 8** og **GhostBD** fra HRS (Ham Radio Server), skifter antenner og filtre ud fra `Freq` og `RadioNr`: tilføj båndafkoderens adresse (eller netværkets broadcast) til destinationen med den port, den lytter på, som regel 12060. I StationLink er skalaen «Hz per unit = 10». Med straks-afsendelse skifter båndafkoderen et øjeblik efter båndskiftet, ikke op til 10 sekunder senere.

**Vie d'invio dei QSO** (Afsendelsesveje for QSO'er): hver logget QSO sendes ud på alle tændte veje, så mange man vil, hver med sit eget format, adresse og port (flere modtagere med «;»):

| Format | Til | Bemærkninger |
|---|---|---|
| N1MM (XML) | HamConnect fra HamAward (127.0.0.1:12060), N1MM og programmer, der læser det | også rettelser og sletninger af QSO'er |
| WSJT-X ADIF | stationslogs, der modtager QSO'er fra WSJT-X (f.eks. Log4OM på 2237), andre log-instanser | som WSJT-X's besked «Logged ADIF» |
| ADIF | logs, der tager imod en QSO i ADIF via UDP | ren ADIF-tekst |

En vejs **nominativo di stazione** (stationskaldesignal) erstatter dit eget på den vej: det bruges til en Award på HamAward, som vil have specialstationens kaldesignal. I gruppe i IAC sender vejen derimod kun QSO'erne med det kaldesignal (kapitel 12). Som standard er der to veje: HamConnect/N1MM og stationsloggen på 2237 (slukket).

> ⚠ Advarsel: Send ikke en vej til den samme port, som YA-CONTEST modtager fra WSJT-X på: to programmer på samme maskine kan ikke lytte på samme port (undtagen med multicast). YA-CONTEST's egne QSO'er, der kommer tilbage, ignoreres under alle omstændigheder.

**WSJT-X / JTDX / MSHV / NBMODES** (standard slået fra, port 2237): dekodningerne vises i Testo ricevuto (Modtaget tekst), QSO'er logget af WSJT-X kommer automatisk ind i loggen («Registrato da …», Logget af …), med den dekodede lokator, hvis udvekslingen ikke indeholder den; samme QSO, der ankommer to gange, kasseres. Moden følger kun WSJT-X, hvis radioen er i DATA, eller hvis der ikke er CAT; i CW, SSB og FM bliver radioens stående. I contests uden telefoni følges den også i SSB. Uden CAT er det WSJT-X, der angiver båndet: 28,074 MHz er 10 meter, eller 144 MHz, hvis den transverter står i **Tabella per banda…** (Tabel pr. bånd…), og contesten kun er VHF. Tillader contesten ikke den mode, kommer QSO'en ikke i loggen: den bliver i WSJT-X's log, og en meddelelse siger det. Hvis porten allerede bruges af et andet program (JTAlert, GridTracker, en anden logger), så brug **Indirizzo multicast** (Multicast-adresse) 224.0.0.1, den samme i WSJT-X (Settings › Reporting › UDP Server): så modtager alle. Kun de programmer, der kører på denne pc, tæller med; er din WSJT-X på en anden computer, så slå **Da un altro PC** (Fra en anden pc) til.

### Online pointtal

Online pointtal offentliggør dit anmeldte pointtal på resultattavler i realtid, mens contesten er i gang. **Som standard er det slået fra**: YA-CONTEST sender ingenting, før du slår det til.

**Sådan slås det til.** På to måder, efter eget valg:

- for én contest: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Indstillinger › Data og kategori for denne contest… › Send pointtal) eller **Impostazioni › Rete… › Questo contest** (Indstillinger › Netværk… › Denne contest);
- for alle contests: **Impostazioni › Rete… › Tutti i contest** (Indstillinger › Netværk… › Alle contests).

Nye contests starter altid slået fra, medmindre du har valgt **Tutti i contest** (Alle contests).

**Hvad der sendes og til hvem.** Hvert **n. minut** (standard 5, fra 2 til 60) sendes en XML-besked `<dynamicresults>`, i samme format som N1MM, Win-Test, DXLog og QARTest. Den indeholder:

- kaldesignal, operatører (kun kaldesignalerne) og klub;
- contestkategorien: operatør, assistance (ASSISTED eller NON-ASSISTED), bånd, effekt, mode, sendere, station, tid og overlay;
- CQ- og ITU-zone, sektion eller provins, DXCC-præfiks og locator;
- for hvert bånd QSO'er, point og multiplikatorer; derefter totalerne og pointtallet.

Loggen sendes ikke: ingen kørte kaldesignaler, ingen e-mail, ingen adresse. Vælg serverne:

| Server | Hvordan der sendes | Konto |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST til `https://contestonlinescore.com/post/`, XML i UTF-8, HTTP Basic-godkendelse | Gratis profil på contestonlinescore.com/profile: **Nominativo COSB** (COSB-kaldesignal) og **Password COSB** (COSB-adgangskode). Hovedkaldesignalet godkender også profilens andre kaldesignaler. |
| **contestscope.com** (ContestScope) | Ingen separat afsendelse: ContestScope viser de pointtal, der er nået frem til COSB | Et flueben slår COSB til. ContestScope-kontoen skal kun bruges til de personlige visninger (MY RACE, Cockpit). |
| **contest.run** (R4WW's Live Score) | POST til `http://contest.run`, samme XML | Valgfri. Uden **utente** (bruger) og **password** (adgangskode) er afsendelsen anonym, og under contesten vises kaldesignalet delvis skjult. Med en registreret bruger (gratis, skal svare til contestens kaldesignal) er pointtallet beskyttet. Den dokumenterede adresse er ikke krypteret. |
| **Altri server** (Andre servere) | Én pr. linje, samme XML (f.eks. `https://hamscore.com/postxml/`), med fælles **Utente** (Bruger) og **Password** (Adgangskode) | Afhænger af serveren. |

Nogle contests har forskellige navne fra server til server, og YA-CONTEST tilpasser dem selv. For eksempel bliver Contest delle Sezioni ARI til ARI-SEZIONI. IARU R1 VHF bliver til VHF-REG-1 på COSB og REG1-50, REG1-145 eller REG1-432-UP på contest.run, alt efter kategoriens bånd.

**Fejl og nye forsøg.** Bjælken viser kun en advarsel, når resultatet ændrer sig. Advarslerne er på italiensk: kaldesignal eller adgangskode ikke accepteret, contest lukket eller ikke genkendt, kategori afvist, server ikke tilgængelig. Uden netværk, eller hvis serveren midlertidigt er ude af drift, forsøges afsendelsen igen efter 1, 2, 4… minutter, aldrig oftere end det valgte interval. Fejl, der ikke løser sig selv, som en forkert adgangskode eller en lukket contest, forsøges først igen ved næste interval. Kun det seneste pointtal tæller: mellemliggende, der ikke er sendt, kasseres. **Ultimo invio** (Seneste afsendelse) viser resultatet, og **Invia ora** (Send nu) sender med det samme, med de allerede gemte indstillinger.

**Hvornår der sendes.** Pointtallet sendes af sig selv under contesten og indtil 6 timer efter slutningen. Åbner du loggen senere for at rette den, sendes der ikke mere; **Invia ora** (Send nu) sender det alligevel, én gang. Kender programmet ikke contestens datoer, sendes der altid.

> ℹ Bemærk: I forhold til tidligere versioner er afsendelsen gået over til det format, som contestonlinescore.com dokumenterer: rå XML med kaldesignal og adgangskode. Før sendtes et formularfelt uden godkendelse. Hvis du havde slået **Invia il punteggio** (Send pointtal) til, bevares valget og gælder for alle contests. Ved første start minder en advarsel om at indtaste COSB-kaldesignal og -adgangskode. Hvis du ikke havde slået det til, forbliver det slået fra.

> ⚠ Advarsel: Nogle regler begrænser, hvad en NON-ASSISTED-station må kigge på under contesten. ContestScope skjuler for eksempel båndoplysningerne efter den anmeldte kategori. Tjek contestens regler.

### Backup

**Cartella di copia (anche cloud)** (Kopimappe (også sky)): for eksempel mappen til OneDrive eller Dropbox, eller en USB-nøgle. Skriv den, eller vælg den med **Sfoglia…** (Gennemse…). Loggen kopieres for hver 10 QSO'er og hvert 10. minut til en ny fil, `… .copia-data-ora.yalog`; de seneste 5 kopier af hver log bevares.

Mangler mappen, foreslår en gul stribe øverst den, når du åbner en ny contest: **Scegli la cartella…** (Vælg mappen…), **Non chiedermelo più** (Spørg mig ikke igen) eller **Chiudi** (Luk) (feltet **Senza cartella** (Uden mappe)). Holder kopien op med at lykkes, for eksempel fordi USB-nøglen er taget ud, siger striben det med årsagen, indtil den virker igen; den åbne log er ikke berørt.

### Club Log

Med **Invia i QSO a Club Log** (Send QSO'er til Club Log) går hver netop logget QSO til clublog.org i **DXpedition**-contesten; med **Anche nei contest** (Også i contests) i alle contests. Uden netværk bliver QSO'erne i køen og sendes, når netværket er tilbage. Afviser Club Log en QSO, siger bjælken nederst hvilken og hvorfor, og de andre sendes fortsat. Der kræves **E-mail**, **Password** (Adgangskode; helst Club Logs «Application Password»), **Nominativo del log** (Loggens kaldesignal; tomt = den åbne contests) og **Chiave API** (API-nøgle), som Club Log udleverer efter anmodning til sin helpdesk.

**File › Invia tutto il log a Club Log** (Fil › Send hele loggen til Club Log) sender hele loggen i én fil: til første upload eller efter et langt fravær af netværk. I gruppe i IAC sendes kun QSO'erne for ét kaldesignal (kapitel 12).

### QRZ.com

**Cerca i nominativi su QRZ** (Slå kaldesignaler op på QRZ): efter en kort skrivepause vises navn, by, lokator, QSL-manager og LoTW under feltet. Fulde data med QRZ's XML-abonnement; uden kun en del. **Invia i QSO al logbook QRZ** (Send QSO'er til QRZ-logbogen; DXpedition, eller også i contests) med **Chiave API del logbook** (Logbogens API-nøgle), som kopieres fra logbogens indstillinger på qrz.com. I gruppe i IAC sendes kun ejerens QSO'er af sig selv (kapitel 12).

> ℹ Bemærk: I contests, der forbyder kaldesignaldatabaser (WRTC), bruger check partial kun allerede kørte kaldesignaler, og N+1 og QRZ er slået fra.

**LoTW og QRZ efter contesten.** **File › Invia i QSO a LoTW e QRZ…** (Fil › Send QSO'er til LoTW og QRZ…) sender de QSO'er fra den åbne log, du endnu ikke har sendt, til de to platforme. Det gælder for alle contests og for stationsloggen. Sæt hak ved, hvor der skal sendes til, og tryk på **Invia** (Send); resultatet vises under hvert punkt, og i loggen er det noteret, hvad der allerede er sendt. I gruppe i IAC sendes kun QSO'erne fra den operatør, der kører nu (kapitel 12).

- **LoTW** går gennem ARRL's **TQSL**, som skal være installeret med dit certifikat. Vælg **Station Location** (den skal høre til det kaldesignal, der er brugt i loggen). Certifikatets adgangskode, hvis der er en, spørger TQSL om.
- **QRZ.com** kræver **Chiave API del logbook** (Logbogens API-nøgle), som findes i logbogens indstillinger på qrz.com. QSO'erne sendes én ad gangen, cirka to i sekundet: 1000 QSO'er tager omkring ti minutter. **Ferma** (Stop) afbryder; næste gang fortsættes der, hvor du slap.

Dobbelte og QSO'er med «Non contare» (Tæl ikke) sendes ikke. En QSO, der er rettet efter afsendelsen, kommer tilbage blandt dem, der skal sendes. **Invia di nuovo anche i QSO già inviati** (Send også allerede sendte QSO'er igen) begynder forfra: QRZ og LoTW genkender dubletter.

### QLog

[QLog](https://github.com/foldynl/QLog) er OK1MLG's stationslogbog. Med **Invia i QSO a QLog** (Send QSO'er til QLog) (Impostazioni › Rete › QLog (Indstillinger › Netværk › QLog)) går hver registreret QSO også i QLogs log, i alle contests (dobbelte ikke). **File › Invia tutto il log a QLog** (Fil › Send hele loggen til QLog) sender hele loggen og springer de QSO'er over, som QLog allerede har (samme kaldesignal, bånd, mode og minut): det kan gentages uden at skabe dubletter. Der er to **Metodi** (Metoder):

- **Database (qlog.db)**: YA-CONTEST skriver direkte i QLogs fil. **File qlog.db** (Filen qlog.db) tom = standardfilen: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Gennemse…) for en anden fil. Før skrivning kontrollerer YA-CONTEST versionen af loggens skema (testet op til 45) og de kolonner, der er brug for: hvis den ikke genkender dem, skriver den ikke og siger det. Med **Copia di sicurezza** (Sikkerhedskopi) slået til kopierer den før første skrivning i hver session qlog.db ved siden af originalen (`qlog.db.yacontest-data-ora.bak`, de sidste 5 gemmes). **Prova** (Test) åbner filen skrivebeskyttet og viser dens skema.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST sender hver QSO, som WSJT-X gør, til **Indirizzo UDP di QLog** (QLogs UDP-adresse) (standard 127.0.0.1:2237; i QLog: Indstillinger › WSJT-X). Det er den sikreste metode, mens QLog er åben: QLog registrerer selv QSO'en med sin stationsprofil. Hvis YA-CONTEST også modtager fra WSJT-X på 2237, så skift en af de to porte.

Hvad der går igennem: kaldesignal, dato og tid, frekvens, bånd, mode og submode, rapporter, sendt og modtaget udveksling (STX/SRX og STX_STRING/SRX_STRING), lokator og afstand hvis de findes, CONTEST_ID (contestens Cabrillo-navn), operatør, stationens kaldesignal og lokator, DXCC-land, kontinent, CQ- og ITU-zoner (fra cty.dat), effekt, kommentar. ADIF-felter uden en kolonne i QLog (som YA-CONTESTs fulde udveksling) går i QLogs felt «fields» og kommer ud igen i dens ADIF-eksporter.

> ⚠ Advarsel: Med metoden Database og QLog åben er QSO'erne i filen med det samme, men QLogs logtabel opdaterer sig ikke selv: QLog genindlæser tabellen, når du skifter filter eller søger, når du registrerer en QSO i QLog eller ved genstart. YA-CONTEST skriver kun nye rækker og rører aldrig QLogs egne: **rettelser og sletninger foretaget i YA-CONTEST når ikke frem til QLog** (med ingen af de to metoder); de skal gentages i QLog.

## 14. Eksport og indsendelse af loggen

Menuen **File › Esporta** (Fil › Eksportér):

| Punkt | Fil |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = dagen for den første QSO), Cabrillo 3 med contestens header og kategori, det angivne pointtal og QTC'erne. Det samme vindue åbnes som med **Prepara il Cabrillo per l'invio** (Klargør Cabrillo til indsendelse) |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | én fil pr. bånd (REG1TEST), aldrig forskellige bånd i samme fil: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, i den mappe du vælger; kræver reglementet et bestemt navn, bruges det (Romagna: `NOMINATIVO_432F.edi`); mode for hver QSO i SSB/CW udledes af de to rapporter (2 cifre = telefoni, 3 cifre = CW): 1 SSB, 2 CW, 3 sendt SSB og modtaget CW, 4 sendt CW og modtaget SSB. For en blandet QSO er det nok at rette den modtagne rapport. Rapporter, der ender på s, a eller m (59s, 55a), bliver, som du har skrevet dem, og ændrer ikke moden |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (QSL-etiketter (CSV til udskrivning)…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Pointoversigt…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO'er, point og multiplikatorer pr. bånd, dobbelte, QTC, ODX, pointtal |

Særlige forhold i Cabrillo, ifølge reglementerne:

- LOCATION: stat eller sektion for USA og Canada, «DX» for de øvrige; for ARI Sezioni og 40/80 ASC-koden (eller NM);
- RST i udvekslingen kun hvis contesten foreskriver det;
- modtaget løbenummer med 3 cifre («7» → «007»);
- IOTA-referencer i formen med bindestreg (EU-031) i contests med IOTA-felt;
- senderkolonne for WRTC, for multi-two og for de multi-single, der tillader mult-stationen;
- CQ WW RTTY: «DX» for stationer uden for USA og Canada; IOTA: CATEGORY-DXPEDITION.

**Import.** **File › Importa › Log Cabrillo, ADIF o EDI…** (Fil › Importér › Cabrillo-, ADIF- eller EDI-log…) viser først en oversigt over alle de valgte filer: kaldesignal, datoer, nye QSO'er og dem, der allerede er i loggen, samt advarslerne (anden contest, andet kaldesignal, uden for tiden). Med **Importa** (Importér) laver programmet en kopi af loggen ved siden af originalen og tilføjer QSO'erne, idet det springer dem over, der allerede findes (samme kaldesignal, bånd, mode og minut; er der to i samme minut i filen og kun én i loggen, kommer den anden med). I WAE-contester kommer også **QTC'erne** med fra Cabrillo-loggen (også fra N1MM's), både modtagne og sendte, uden at gentage dem, der allerede findes. **File › Importa › Definizione di contest N1MM (.udc)…** (Fil › Importér › N1MM-contestdefinition (.udc)…) tilføjer en contest (gemt i `contest` i profilen): kontrollér point og multiplikatorer, UDC beskriver ikke dem alle. **Modifica › Annulla ultima modifica al log** (Rediger › Fortryd seneste ændring i loggen) fjerner det hele på én gang, inklusive QTC'erne, også på de andre stationer.

**Importere en EDI-fil.** I oversigten er en QSO allerede i loggen, hvis den har samme station og bånd inden for 10 minutter (hvor moden tæller for dobbelte, er CW og telefoni to QSO'er). `ERROR`-linjerne udelades.

Loggen indsendes til arrangøren via arrangørens hjemmeside eller pr. e-mail, med den eksporterede Cabrillo- (eller EDI-)fil.

### Klargøre Cabrillo til indsendelse

**File › Prepara il Cabrillo per l'invio…** (Fil › Klargør Cabrillo til indsendelse…) kontrollerer loggen igen og klargør filen i ét vindue:

- den valgte **kategori** og de andre mulige, med QSO'er, point, multiplikatorer og pointtal for hver, og hvor mange QSO'er der ville falde udenfor; **Passa a questa** (Skift til denne) skifter den;
- det **angivne pointtal**: det for din kategori, ikke for hele loggen (er du for eksempel på 20 m, tæller de 20 m);
- **hvor den sendes hen**, og fristen, beregnet ud fra reglementet: kontrollér den på contestens websted;
- **bemærkningerne**: manglende data (navn, e-mail, operatører), ufuldstændige udvekslinger, zoner med 00, QSO'er uden for tiden, bånd eller modes, der ikke er med, og det, som kontrollen af reglerne finder. Dobbeltklik på en linje: ret QSO'en.

**Salva il Cabrillo…** (Gem Cabrillo-filen…) skriver filen; den kan gemmes, selv om der stadig er bemærkninger. **Ricontrolla** (Kontrollér igen) regner om. **Log inviato** (Log sendt) markerer i loggen, at du har sendt den, og fjernes ved at trykke igen; den findes også i vinduet til EDI-logs.

**File › Quale categoria?…** (Fil › Hvilken kategori?…) viser kun sammenligningen mellem kategorierne, også under contesten. Kontrollen slås fra dér eller i **Dati e categoria** (Data og kategori): så er det angivne pointtal hele loggens.

**Logs, der endnu ikke er sendt.** Ved start minder et vindue om contestlogs, der er færdige og endnu ikke markeret som sendt, med fristen og den resterende tid (indtil 7 dage efter): **Apri il log** (Åbn loggen), **Log inviato** (Log sendt) eller **Ricordamelo la prossima volta** (Mind mig om det næste gang). Slås fra i det samme vindue eller i **Dati e categoria** (Data og kategori).

### Klargøre EDI-logs til indsendelse

**File › Prepara i log EDI per l'invio…** (Fil › Klargør EDI-logs til indsendelse…) skriver straks en EDI-fil for hvert kørt bånd i `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (i den bærbare version i `profilo/EDI`; med **Cambia cartella…** (Skift mappe…) vælger du en anden), plus rapporten `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, og kontrollerer dem, som rettelsesrobotterne gør (IARU/ARI-robot, VHFcc, UBN-rapporter). Øverst oversigten pr. bånd: QSO'er, dobbelte, point, pointtal, ODX, sektion og kategori. Nedenunder bemærkningerne, bånd for bånd og fejlene først: manglende, ugyldige eller 4-tegns locatorer; locator forskellig fra den i databaserne (call history, MasterVHF, CALL3, vhf.csv: begge vises) eller fra den, samme station har givet på et andet bånd; locator lig med din; frekvens uden for filens bånd; ikke-markerede dobbelte; QSO'er uden for datoerne eller længere end contestens varighed; RST og løbenumre manglende, ikke-numeriske, gentagne eller med huller; modekode, der ikke passer med RST'erne; ugyldige kaldesignaler; ufuldstændig header (PCall, PWWLo, PSect, PBand, RName, e-mail i RHBBS, operatører ved multi-operatør, TName); point, totaler og ODX genberegnet; usædvanlige afstande på mikrobølgerne. I Europa skiftes locatoren ikke under contesten: en QSO sendt med en anden locator, eller filer for forskellige bånd med forskellig PWWLo, er fejl. Et klik på en bemærkning markerer QSO'en i loggen (dobbeltklik i loggen for at rette den); derefter **Ricontrolla e riscrivi** (Kontrollér igen og skriv om). Er reglementets sektion ikke valgt, siger vinduet det, og **Dati e categoria…** (Data og kategori…) lader dig vælge den. **Apri cartella** (Åbn mappe) viser filerne, der er klar til at blive uploadet til contestens hjemmeside. Har du ændret en EDI-fil i hånden, skriver programmet den ikke om af sig selv: det spørger **Tieni il mio** (Behold min) eller **Riscrivi** (Skriv om). En fil, du beholder, bliver, som den er, også hvis du senere retter loggen; **Ricontrolla e riscrivi** (Kontrollér igen og skriv om) spørger igen.

**Hvor den sendes hen.** Øverst står den adresse, loggene skal sendes til, fristen og reglementets noter, med **Apri** (Åbn) for at gå til webstedet eller mailen. Programmet sender intet af sig selv. Har båndene frister på forskellige dage, viser kolonnen **Entro il** (Senest den) ved siden af hvert bånd dets dato; øverst og i påmindelsen ved start står den nærmeste. I gruppe i IAC er der én fil for hver operatør og for hvert bånd (kapitel 12).

**Sektion og stationens data.** Sektionen vælges bånd for bånd i tabellen. **Stazione per banda…** (Station pr. bånd…) indeholder effekt, antenne, højde og radio for hvert bånd og gælder for alle contests; et tomt felt tager stationens fælles værdi. Er de operatører, der står i filen, ikke dem, der har kørt QSO'erne, siger en linje det, og **Usa chi ha fatto i QSO** (Brug dem, der kørte QSO'erne) bringer det i orden; **Elenco della stazione** (Stationens liste) går tilbage til den tidligere. Valg foretaget bånd for bånd gælder kun for den log; skifter du sektion eller operatører i **Dati e categoria** (Data og kategori), gælder de nye på alle bånd.

**QSO'er med 0 point.** QSO'er markeret «Non contare» (Tæl ikke) skrives som en `ERROR`-linje. De, der er kørt efter slutningen, efter kategoriens 6 timer, uden lokator eller med en lokator på 4 tegn, hvor der kræves 6, bliver i filen med 0 point, uden for totalerne.

Kontrollen melder også: aldrig set kaldesignal næsten magen til et kendt fra samme locator, locator, der afviger fra en stations sædvanlige, kaldesignaler på mere end 14 tegn, linjer over 75 tegn, bogstaver med accent, gentagne eller forkert ordnede poster i headeren.

### Statistik og logkontrol

**Fil › Statistik og logkontrol…** laver websider til offentliggørelse: pointtal, QSO'er pr. time og pr. bånd, kontinenter, multiplikatorer, lande og et zoombart kort med DXCC-lande, call areas, felter og IOTA-grupper. I contests med locator er afstandene og de længste QSO'er også med. Siderne kan åbnes også uden internet og kopieres, som de er, til et hvilket som helst webområde.

**Den åbne contest**: siden for din log.

**En mappe med logs**: Cabrillo-, EDI- eller `.yalog`-logs fra flere stationer, for eksempel dem, en arrangør har modtaget. Programmet genkender contesten, genberegner pointtallene og søger hver QSO i modstationens log. Udfaldene er:

| Udfald | Betydning |
|---|---|
| bekræftet | de to logs stemmer overens |
| kan ikke verificeres | den anden station har ikke indsendt log: QSO'en tæller |
| forkert kaldesignal | QSO'en står i loggen hos en station med næsten samme kaldesignal: strøget |
| forkert udveksling | den skrevne udveksling er ikke den sendte: strøget |
| ikke i den anden log | den anden station har indsendt log, men QSO'en er der ikke: strøget |
| andet bånd | de to stationer har skrevet den på forskellige bånd: strøget |
| afvigende tid | de to tidspunkter ligger for langt fra hinanden: QSO'en tæller, med en advarsel |
| ikke tilladt | uden for tiden, bånd, der ikke indgår, eller ikke tilladt efter reglerne: strøget |

Tilladt tidsforskel og straf vælges i vinduet. RST sammenlignes ikke. QTC-linjerne i WAE krydskontrolleres ikke. Resultatlisten er programmets beregning, ikke contestens officielle resultat.

**Sammenligning af 2–4 logs fra samme contest**: en side med pointtal og QSO'er time for time, QSO'er og multiplikatorer pr. bånd, pauser og stationer, kun én har kørt. For hver station vises de missede multiplikatorer med tid og kaldesignal på den, der kørte dem. Din egen log fra forskellige år kan også bruges. Siden indeholder QSO'erne fra alle de sammenlignede logs: offentliggør den kun, hvis dem, der har lavet dem, er indforstået.

Under hver stations kort viser **Afspil contesten** forbindelserne i den rækkefølge, de kom; med skyderen går man til et bestemt tidspunkt.

I CW-contests viser kontrollen også de tegn, der oftest er modtaget forkert, for eksempel 5 skrevet som H: hver især får sine egne i den private rapport, alles vises på startsiden.

Resultatet havner i `Documenti/YA-CONTEST/statistiche`: mappen `sito` skal offentliggøres; mappen `rapporti-privati` har en fil pr. station med dens fejl og **må ikke offentliggøres**: hver får sin egen. På siderne er der ingen navne, e-mailadresser, adresser eller præcise locatorer for stationen, kun feltet (JN70).

IOTA-grupperne vises på kortet, hvis du har hentet listen (**Indstillinger › Databaser**): udfyldte dem, der er kørt på det valgte bånd, kun med omrids dem, der er kørt på andre bånd. På siderne havner kun de kørte grupper, ikke listen.

Det samme uden vinduer, fra kommandolinjen:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

Den første kommando behøver kun `--statistiche`, den anden to logs; resten kan udelades.

## 15. Indstillinger, ét vindue ad gangen

### Denne stations bånd

Åbnes af sig selv første gang på hver pc, aldrig under en contest, og kan åbnes igen fra **Impostazioni › Bande di questa postazione…** (Indstillinger › Denne stations bånd…) (også fra menuen **Aiuto** (Hjælp)). Markér de bånd, du kan bruge herfra: de andre forsvinder fra knapper, spot-advarsler og tabeller, men blokeres ikke.

- Går radioen til et bånd, der ikke er valgt, følger programmet med, logger og siger det én gang, med **Aggiungila** (Tilføj det) eller **Nascondi** (Skjul).
- QSO'er, der allerede er i loggen, vises og tæller altid.
- Lukker du vinduet uden at svare, bliver alle bånd.
- Vil du altid se alt, så slå **Impostazioni › Nascondi le bande che questa postazione non usa** (Indstillinger › Skjul de bånd, denne station ikke bruger) fra.

### Guidet gennemgang

Ved en ny installation åbnes den af sig selv ved første start; den, der opdaterer, ser i stedet én enkelt gang en kort guide med kun de **nye muligheder**. Den åbnes ikke under en contest. Den kan altid åbnes igen fra **Aiuto › Verifica guidata delle impostazioni…** (Hjælp › Guidet gennemgang af indstillingerne…), og den korte fra **Aiuto › Opzioni nuove di questa versione…** (Hjælp › Nye muligheder i denne version…). Kun de trin, der er relevante for dine bånd og dit udstyr, vises; **Mostra tutto** (Vis alt) viser alle 16:

| Trin | Hvad det kontrollerer |
|---|---|
| Lingua (Sprog) | sprog i menuer og vinduer |
| Stazione (Station) | kaldesignal og lokator |
| Bande di questa postazione (Denne stations bånd) | de bånd, du bruger fra denne pc, og om VHF-modulet åbnes af sig selv |
| Radio | CAT-forbindelse, med testen «leggi frequenza e modo» (læs frekvens og mode) (læser kun) |
| Trasmissione (Sending) | PTT, CW og RTTY, med en test i luften |
| Audio (Lyd) | radioens lydkort, med måling af niveauet (kun lytning) |
| Messaggi F1–F6 (Beskeder F1–F6) | de første seks beskeder |
| Avvisi in gara (Advarsler under contesten) | mode eller bånd ikke tilladt, contestens slutning, allerede kørte stemmer i gråt |
| Contest VHF (VHF-contests) | lokatorer, halve QSO'er, plads til CQ og VHF-modulets opsætningsguide |
| Cluster e rete (Cluster og netværk) | cluster, online pointtal og de andre tjenester |
| Rotore e amplificatore (Rotor og forstærker) | kun hvis du styrer dem fra pc'en: hver rotors bånd, endestop, forbudte sektorer og testen på 10° |
| Banche dati e ora (Databaser og tid) | cty.dat, MASTER.SCP og pc'ens ur |
| Copia di sicurezza (Sikkerhedskopi) | mappen til kopier af loggen |
| Aggiornamenti (Opdateringer) | om programmet selv skal søge efter dem og installere dem |
| Funzioni facoltative (Valgfrie funktioner) | fri indtastning, Mellemrum, der springer rapporterne over, genlytning af de seneste 30 sekunder, skjulte fjerne spots: alle slået fra som standard |
| Riepilogo (Oversigt) | hvad der er tilbage at kontrollere |

Ved siden af hvert trin står ✓ (i orden), **!** (skal kontrolleres) eller **–** (bruges ikke). **Avanti** (Næste) (også Enter) og **Indietro** (Tilbage) skifter trin; **Salta questo passo** (Spring dette trin over) går videre, og oversigten minder dig om det; **Finisci dopo** (Gør færdig senere) (eller Esc) lukker, og ved næste start fortsættes derfra; **Non mostrarla più** (Vis den ikke igen) slår den fra. Valgene er de samme som i dette kapitels vinduer: guiden åbner de samme vinduer. Ved første start kan den også slås fra i **Impostazioni › Verifica guidata al primo avvio** (Indstillinger › Guidet gennemgang ved første start). I den korte guide husker **Finisci dopo** (Gør færdig senere) trinnet, men den åbnes ikke igen af sig selv: du finder den i **Aiuto** (Hjælp). Den slås fra i **Impostazioni › Opzioni nuove dopo un aggiornamento** (Indstillinger › Nye muligheder efter en opdatering).

> ⚠ Advarsel: I trinnet **Trasmissione** (Sending) sender knappen TUNE virkelig, i det valgte antal sekunder. Tilslut først en kunstantenne, eller sæt effekten til minimum på en ledig frekvens i det bånd, din antenne er til. Den starter kun med et klik eller med mellemrumstasten, aldrig med Enter; Esc stopper den. I trinnet **Rotore e amplificatore** (Rotor og forstærker) bevæger knappen **Prova: gira di 10°** (Test: drej 10°) virkelig antennen, kun ved et klik; **STOP** standser den.

### Stazione (Station)

| Felt | Hvad det gør |
|---|---|
| Nominativo (Kaldesignal) | dit kaldesignal |
| Locatore (6 caratteri) (Lokator (6 tegn)) | til afstande, azimut og VHF-contests |
| Zona CQ, Zona ITU (CQ-zone, ITU-zone) | udledt af kaldesignalet (cty.dat) ved hver ændring; ændr dem kun, hvis du kører fra en anden zone |
| Sezione / stato (ARRL, RAC…) (Sektion / stat) | stat eller sektion for USA og Canada; alle andre «DX», som udfyldes automatisk |
| Provincia (Provins) | provinsens forkortelse (f.eks. NA): ARI DX, 40/80, italienske contests |
| Codice ASC Sezione ARI (ASC-kode for ARI-sektion) | f.eks. C08: sættes i LOCATION-feltet for ARI Sezioni og 40/80; tomt = ikke medlem (NM) |
| Club e numero socio (Klub og medlemsnummer) | til klubcontests (f.eks. INORC 123, MF 456); tomt = løbenummer |
| Riferimento IOTA (IOTA-reference) | kun hvis du sender fra en ø (f.eks. EU-031) |
| Potenza (W) (Effekt) | |
| Antenna (Antenne) | |

Med OK genåbnes contesten, og pointene genberegnes.

### Radio, keyer e audio (Radio, keyer og lyd)

**Radio (CAT con Hamlib)** (Radio (CAT med Hamlib))

| Felt | Standard | Hvad det gør |
|---|---|---|
| Collegamento (Tilslutning) | nessuna radio | kapitel 10 |
| Radio | | model fra Hamlibs liste |
| Porta COM del CAT (CAT-COM-port) | | kun for COM/USB-port |
| Indirizzo IP della radio (Radioens IP-adresse) | | kun for LAN-netværk |
| Porta di rete (Netværksport) | 0 | 0 = standard (Icom 50001, Kenwood 60000) |
| Utente della radio (Radioens bruger) | | Icom: bruger fra radioens Netværk-menu; Kenwood: administrator eller KNS-bruger |
| Password della radio (Radioens adgangskode) | | |
| Audio dalla rete (Lyd fra netværket) | fra | lydmodtagelse og -sending via LAN |
| Account Kenwood | amministratore (administrator) | fravalgt = registreret KNS-bruger (TS-990S har kun én konto) |
| Velocità (Hastighed) | 19200 | baud for CAT-porten |
| Porta condivisa (ponte interno) (Delt port (intern bro)) | til | nødvendig, når CAT, PTT og nøgling deler samme port |
| Indirizzo rigctld (rigctld-adresse) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Hamlib-mappe) | tom | tom = libhamlib i programmappen og i standardstierne |
| DATA significa (DATA betyder) | alt efter contesten | hvad radioens DATA-mode betyder: alt efter contesten, RTTY eller SSB (kapitel 10) |
| Se il CAT cade (Hvis CAT falder ud) | til | frekvensen i rødt, bekræftelse af båndet ved første QSO, og QSO'er markeret til gennemsyn (kapitel 10) |

**Tasto Invio** (Enter-tasten) (kapitel 5)

| Felt | Standard | Hvad det gør |
|---|---|---|
| Con Invio (Med Enter) | ESM | ESM som N1MM eller CT/QARTest-stil |
| Scrittura libera (Fri indtastning) | fra | hele QSO'en i kaldesignalfeltet, i vilkårlig rækkefølge (kapitel 5) |
| Con Spazio (Med Mellemrum) | fra | Mellemrum springer rapporter over, der allerede er udfyldt (59, 599); Tab går altid gennem alle felter |
| Run/S&P automatico (Automatisk Run/S&P) | til | F1 går i RUN, og drejes VFO'en væk fra CQ-frekvensen, skiftes til S&P; kun på HF |
| Cambio di stazione in S&P (Skift af station i S&P) | til | når VFO'en drejes, fjernes et endnu ikke kaldt kaldesignal fra feltet; kun på HF, over 300 Hz i CW og RTTY og 1 kHz i telefoni |
| Paese sconosciuto (Ukendt land) | til | advarer, hvis cty.dat ikke kender kaldesignalet |
| Con e senza /P (Med og uden /P) | til | advarer, hvis stationen allerede er i loggen med eller uden /P, /QRP, /M, /A |
| Manca un pezzo (En del mangler) | til | med ESM i RUN, i contests med lokator, beder Enter kun om det, der mangler: LOC? eller NR? |
| Doppi in RUN (Dobbelte i RUN) | til | med ESM kører Enter også dobbelte; slået fra sender den tasten med «QSO B4» (som standard F7) |
| Modo o banda non ammessi (Mode eller bånd ikke tilladt) | til | advarsel under felterne ud fra det aktuelle bånd; QSO'en logges alligevel |
| Fine della gara (Contestens slutning) | til | nedtælling i de sidste 15 minutter; QSO'er kørt derefter giver 0 |
| QSO a metà in VHF (Halve QSO'er på VHF) | til | fra 50 MHz og op lægger Alt+A dem på listen «Da finire» (Uafsluttede) |
| Operatori in gruppo (Operatører i gruppe) | til | i IAC, linjen «Operatore» (Operatør) under felterne og de stationer, der skal køres igen (kapitel 12) |
| Locatore mai sentito (Lokator aldrig hørt) | til | markerer QSO'er med foreslået og ikke bekræftet lokator |
| Locatore e paese (Lokator og land) | til | advarer, hvis der i det felt ikke kendes stationer fra det land; ikke i contests via Månen |
| Nominativi in attesa in CW (Kaldesignaler på vent i CW) | fra | i RUN, med et kaldesignal på vent, afslutter Enter QSO'en og kalder den næste i én samlet besked |
| QSO incompleto (Ufuldstændig QSO) | advarer om, at QSO'en ikke er gyldig | med Ctrl+Enter: spørger, eller gemmer og bruger nummeret |

**Trasmissione** (Sending)

| Felt | Standard | Hvad det gør |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (Forsinkelse PTT → CW) | 50 | 0–1000; ændres pr. bånd i Tabel pr. bånd |
| Ritardo PTT → RTTY (ms) (Forsinkelse PTT → RTTY) | 150 | 0–2000 |
| Coda del PTT (ms) (PTT-efterløb) | 30 | 0–2000; ændres pr. bånd i Tabel pr. bånd |
| Trasmissione letta dalla radio (Sending læst fra radioen) | til | spørger radioen, om den sender, også med mikrofonens PTT eller pedalen; slå den fra, hvis radioen altid ser ud til at sende |
| IC-9700: MAIN e SUB (IC-9700: MAIN og SUB) | til | log, numre og rotor bliver på MAIN (kapitel 10); slået fra følger de den modtager, der er valgt på radioen |
| Tempo massimo di trasmissione (s) (Længste sendetid (s)) | 120 | 0–3600; stopper programmets beskeder og PTT, hvis de bliver hængende i luften. 0 = ingen grænse, under 15 gælder 15 (kapitel 10) |
| Porta PTT (DTR/RTS) (PTT-port) | tom | kapitel 10 |
| Manipolazione CW (CW-nøgling) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (CW-/Winkeyer-port) | tom | tom = PTT-porten, hvis PTT er på DTR/RTS på en anden port (interface med to linjer: DTR = CW, RTS = PTT), ellers CAT-porten |
| Velocità CW (WPM) (CW-hastighed) | 28 | 10–60; derefter ændres den med PgUp/PgDn |
| Peso del CW (CW-vægt) | 50 | 25–75 |
| Audio e PTT via TCI (Lyd og PTT via TCI) | fra | SunSDR / ExpertSDR: talebeskeder, AFSK og TUNE i RTTY via TCI, inklusive PTT |
| Indirizzo TCI (host:porta) (TCI-adresse (host:port)) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE (sekunder)) | 5 | 1–60 |
| Numeri tagliati in CW (Forkortede tal i CW) | solo 5NN (kun 5NN) | «solo 5NN», «5NN, 0 → T», «5NN, 0 → T, 9 → N» i det sendte løbenummer (f.eks. 001 → TT1) |
| Trasmissione RTTY (RTTY-sending) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (FSK-port) | tom | kapitel 8 |
| Tono mark (Hz) (Mark-tone) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter**: Beacon (slået til som standard), knappen **Tabella per banda…** (Tabel pr. bånd…) (transverter, forstærker, PTT-tider og forforstærker for hvert bånd), SDR på radioens MF og SDR'ens transverter: kapitel 10.

**Filtri della radio** (Radioens filtre)

| Felt | Standard | Hvad det gør |
|---|---|---|
| Filtro per ogni modo (Filter til hver mode) | til | ved hvert skift af mode får radioen filteret til den pågældende mode |
| CW, stretto / largo (Hz) (CW, smalt / bredt) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, smalt / bredt) | 250 / 500 | 200–3000, omkring tonerne |
| SSB, stretto / largo (Hz) (SSB, smalt / bredt) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (CW-modtagelse)

| Felt | Standard | Hvad det gør |
|---|---|---|
| Decodificatore CW (CW-dekoder) | til | CW-tekst fra lydindgangen |
| DeepCW | til, hvor den findes | gråtonet, hvis modellen eller ONNX Runtime mangler (Windows 7-pakken) |
| Numeri abbreviati (Forkortede tal) | til | i det modtagne løbenummer N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (Radioens CW-filter) | 500 | bredde, der bruges, når radioen ikke oplyser sin egen: dekoderen søger der, og vandfaldet viser den |
| Pitch CW (Hz) (CW-pitch) | 600 | CW-tone ved modtagelse, indstillet på radioen |
| Nominativo dal decodificatore (Kaldesignal fra dekoderen) | til | i S&P kommer det genkendte kaldesignal selv i det tomme felt; i RUN foreslås det kun |
| Decodifica guidata da MASTER.SCP e call history (Dekodning styret af MASTER.SCP og call history) | til | kaldesignaler fra dekoderen og skimmerne (CW og RTTY) sammenlignet med MASTER.SCP, call history, log og band map; usikre med «?», modtaget tekst omskrives aldrig |
| Skimmer audio (banda passante del ricevitore) (Lyd-skimmer (modtagerens pasbånd)) | til | dekoder alle CW-signaler i radioens filter på én gang og sætter dem i bandmappet (SKM) |
| Canali dello skimmer audio (Lyd-skimmerens kanaler) | 8 | signaler dekodet samtidig (1–16) |
| SNR minimo dello skimmer audio (dB) (Lyd-skimmerens mindste SNR (dB)) | 10 | 4–30; lavere = flere svage signaler, men flere fejl |

**Audio** (Lyd): **Ingresso (dalla radio)** (Indgang (fra radioen)) og **Uscita (verso la radio)** (Udgang (til radioen)), som standard systemets standardlydkort. Derefter **riduzione del rumore in SSB** (støjreduktion i SSB) (RNNoise, slået fra som standard), **Uscita per l'ascolto** (Lytteudgang) (hovedtelefonerne eller højttalerne **på pc'en**: den rensede lyd høres kun dér, ikke fra radioen; til genlytning skal den vælges), **Miscela** (Blanding) (70 %) og **Riserva audio** (Lydreserve) (30 ms), **Riascolto degli ultimi 30 secondi** (Genlytning af de seneste 30 sekunder) (slået fra som standard) og **Registratore dei QSO** (QSO-optager): kapitel 9.

**Schermo** (Skærm): **Disegno software** (Softwaretegning) ved sort vindue, flimmer eller frysninger med gamle grafikdrivere; gælder fra næste start.

**Amplificatore** (Forstærker): Modello (Model), Porta COM dell'ampli (Forstærkerens COM-port), Velocità (Hastighed; 0 = modellens standard), Indirizzo IP (IP-adresse; forstærker på netværk; tom = COM-port), Porta di rete (Netværksport; 0 = standard), Banda automatica (Automatisk bånd, standard til), Pannello SPE Expert (SPE Expert-panel, standard til).

**SO2R (dispositivo OTRSP)** (SO2R (OTRSP-enhed)): Dispositivo (Enhed, standard ingen), Porta COM del dispositivo (Enhedens COM-port), Velocità (Hastighed) (9600), Cuffie (Hovedtelefoner, standard kun radioen med fokus), Banda al dispositivo (Bånd til enheden) (slået fra) og knappen **Prova manuale…** (Manuel test…). Detaljer i kapitel 10, «SO2R: OTRSP-enhed».

**Antennerotorer**: separat vindue (**Indstillinger › Antennerotorer…**) med fanen Valgmuligheder (automatisk drejning, advarsel uden for strålen, forbudte sektorer i rødt) og fire Rotor-faner (kapitel 10).

### Rete (Netværk)

| Sektion | Felter |
|---|---|
| Cluster / RBN / skimmer | Cluster (liste eller egen adresse), Indirizzo tuo n. 1 e n. 2 (Egen adresse nr. 1 og nr. 2), Connetti all'avvio (Forbind ved start) |
| Band map | rækkefølge, ledige huller med farve og afstande; Tieni gli spot scritti da persone (Behold spots skrevet af personer) (30 minutter) og Tieni gli spot automatici (Behold automatiske spots) (30 minutter), fra 5 til 240; CQ-afstand fra 50 MHz og op, til en svag stemme (3000 Hz) og til en meget kraftig (10000 Hz); Frequenza di chiamata (Kaldefrekvens) (advarsel, til); Distanza per «Nascondi oltre… km» (Afstand for «Skjul over… km») (800) (kapitel 11) |
| Altri programmi (Andre programmer) | Messaggi UDP come N1MM (UDP-beskeder som N1MM), Destinazione (Destination) e RadioInfo subito oltre (Hz) (RadioInfo straks over (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (Fra en anden pc) (slået fra), Porta UDP (UDP-port), Indirizzo multicast (Multicast-adresse) |
| Punteggio online (Online pointtal) | Questo contest (Denne contest), Tutti i contest (Alle contests), Ogni (minuti) (Hvert (minutter)), contestonlinescore.com med Nominativo og Password COSB (COSB-kaldesignal og -adgangskode), contestscope.com, contest.run med Utente (Bruger) og Password, Altri server (Andre servere) med Utente og Password, Ultimo invio (Seneste afsendelse) og Invia ora (Send nu) |
| Aggiornamento automatico (Automatisk opdatering) | Cerca da solo le versioni nuove (Søg selv efter nye versioner); Versione nuova (Ny version) (hent og installér den, når jeg lukker programmet); Questa installazione (Denne installation): type, seneste kontrol og eventuelt manuel kommando (kapitel 2) |
| Backup | Cartella di copia (Kopimappe); Senza cartella (Uden mappe) (foreslå den, når jeg åbner en ny contest); Log di una versione più nuova (Log fra en nyere version) (advarsel, til) |
| Club Log | Invia i QSO (Send QSO'er), Anche nei contest (Også i contests), E-mail, Password (Adgangskode), Nominativo del log (Loggens kaldesignal), Chiave API (API-nøgle) |
| QRZ.com | Cerca i nominativi (Slå kaldesignaler op), Utente (Bruger), Password (Adgangskode), Invia i QSO al logbook (Send QSO'er til logbogen), Anche nei contest, Chiave API del logbook (Logbogens API-nøgle) |
| QLog | Invia i QSO a QLog (Send QSO'er til QLog), Metodo (Metode: Database eller UDP), File qlog.db og Sfoglia (Gennemse), Copia di sicurezza (Sikkerhedskopi), Schemi più recenti (Nyere skemaer), Indirizzo UDP di QLog (QLogs UDP-adresse), Prova (Test) |
| Multi-operatore (Multi-operatør) | Collega più postazioni (Forbind flere stationer), Questa postazione (Denne station), Nome (Navn), Indirizzo della principale (Den primæres adresse), Porta TCP (TCP-port), Parola segreta (Hemmeligt ord), PC di fiducia (Betroede pc'er), Regole di trasmissione (Senderegler), Trasmettitore (Sender); Rete caduta (Netværk nede) (stribe øverst, til); TX VIETATO (TX FORBUDT) (rød ramme over loggen, til); CQ automatico e QSO degli altri (Automatisk CQ og andres QSO'er) (til) |

Betydningen står i kapitel 11, 12 og 13.

### Macro e messaggi vocali (Makroer og talebeskeder)

Sektionerne **Macro CW** (CW-makroer) og **Macro RTTY** (RTTY-makroer) (12 linjer hver; i RTTY-sektionen også **A capo automatico**, Automatisk linjeskift) og **Fonia (SSB)** (Telefoni (SSB)), hver også **i S&P** (valgfri: tom = samme besked som i RUN): kapitel 6 og 9. Med højreklik på en F-knap ændres kun én besked.

### Menuerne i korte træk

| Menu | Punkter |
|---|---|
| File (Fil) | Ny contest, Åbn log, Stationslog, Åbn logmappen; **Esporta** (Eksportér: Cabrillo, ADIF, EDI, CSV, QSL-etiketter, pointoversigt); **Importa** (Importér: Cabrillo-, ADIF- eller EDI-log, N1MM-definition, N1MM-makroer); Send QSO'er til LoTW og QRZ; Kopiér denne contest til stationsloggen; Send hele loggen til Club Log; Send hele loggen til QLog; Klargør EDI-logs til indsendelse; Klargør Cabrillo til indsendelse; Hvilken kategori?; Regelkontrol; Afslut (Alt+E); Statistik og logkontrol |
| Modifica (Rediger) | Fortryd sidste ændring af loggen (Ctrl+Shift+Z); Rediger valgt eller sidste QSO (Ctrl+Shift+S); Slet valgt QSO (Del); Tæl ikke valgt QSO / tæl det igen (X-QSO); Spørg før sletning ja/nej; Sæt det skrevne kaldesignal på vent (Alt+A); Note til igangværende QSO (Alt+N); Ret modtaget rapport (Alt+V); Ret sendt rapport (Alt+Shift+V) |
| Visualizza (Vis) | Multiplikatorer pr. bånd og mode (Ctrl+M); Aktivitetstimer og pauser (Ctrl+O); Rate-forløb (Ctrl+R); Stationer på netværket og beskeder (Alt+J); Skriv en besked til stationerne (Alt+G); Point (Alt+S); Bandmap vis/skjul (Ctrl+A); Panadapter (SDRplay / IC-7610); Log øverst og spektrum nederst; Åbn VHF-modulet; Støjreduktion i SSB (Ctrl+Shift+N); Radioens filter smalt / bredt (Ctrl+Shift+F); Kort i VHF-contests ja/nej; Loglinjer (alle, seneste 5, 10, 15, 20); Panelernes placering; Skrifttyper og størrelse; **Tema** (Tema: de seks NBMODES-temaer plus Arancione, Verde og Rosso); Båndåbninger (fra spots); Hvor jeg høres (RBN) |
| Impostazioni (Indstillinger) | Station; Data og kategori for denne contest; Operatører, hver med sit kaldesignal; Guidet gennemgang ved første start ja/nej; Nye muligheder efter en opdatering ja/nej; Denne stations bånd; Skjul de bånd, denne station ikke bruger ja/nej; Åbn VHF-modulet automatisk i VHF-contests ja/nej; Radio, keyer og lyd; Antennerotorer; Netværk; Makroer og talebeskeder (med knappen til mappen `voce`); **Banche dati** (Databaser: hent cty.dat og MASTER.SCP, åbn mappen `dati`, IOTA-liste: downloadside og mappe, genindlæs databaserne) |
| Aiuto (Hjælp) | Brugervejledning (Shift+F1; søgning i teksten Ctrl+F, næste forekomst F3), Vejledning som PDF, Genvejstaster (Alt+H); Guidet gennemgang af indstillingerne; Nye muligheder i denne version; Denne stations bånd; Ændrede regler, Kontrollér reglerne nu; Programopdateringer (Søg nu, Installer nu, Tilbage til den forrige version, automatisk søgning, installation ved lukning, testversioner); diagnosefil; Om og tak; Detaljeret logfil |

## 16. Genvejstaster

| Tast | Hvad den gør |
|---|---|
| Enter | ESM eller logning i CT-stil (kapitel 5); efter et klik i loggen tilbage til kaldesignalfeltet |
| Ctrl+Enter | logger, selv om et felt ikke består kontrollen; ved ufuldstændig udveksling spørger den (kapitel 5) |
| Mellemrum, Tab | næste felt, også rapporterne; med fri indtastning adskiller Mellemrum delene i kaldesignalfeltet |
| Shift+Tab | forrige felt |
| Alt+V / Alt+Shift+V | går til den modtagne / sendte rapport, med andet ciffer allerede markeret |
| Ins | hans kaldesignal + udveksling (i telefoni F5 + F2); med tomt felt gentages udvekslingen fra den seneste QSO |
| + (også på det numeriske tastatur) | CT-stil: F3 (TU) og log |
| F1–F12 | CW-/RTTY-makroer eller talebeskeder |
| Esc | stopper sendingen (også TUNE og køen af talebeskeder), uanset hvor fokus er |
| Ctrl+F1 / Ctrl+F2 | næste / forrige mode blandt contestens (som QARTest) |
| Alt+F1 / Alt+F2 | næste / forrige bånd blandt contestens og denne stations |
| Alt+F9 / Alt+F10 | CW-hastighed −2 / +2 WPM |
| Ctrl+T | tune (kun i CW) |
| Ctrl+Home / Ctrl+End | første / sidste QSO i loggen |
| Alt+E | afslutter programmet; under contesten, under sending eller med en halvt indtastet QSO spørger det først (**Chiudi** (Luk) C, **Resta** (Bliv) R) |
| Ctrl+A | viser eller skjuler bandmap / cluster |
| Ctrl+O | aktivitetstimer og pauser (kapitel 5) |
| Ctrl+B / Ctrl+Shift+B | drejer båndets rotorer mod stationen / stopper alle rotorer |
| Ctrl+Shift+F | radioens filter smalt / bredt i CW, RTTY og SSB (kapitel 10) |
| Ctrl+Shift+N | støjreduktion i SSB (RNNoise) til / fra; høres kun i hovedtelefonerne, der er tilsluttet pc'en (kapitel 9) |
| Alt+F3 | spot til clusteret af kaldesignalet i feltet; med tomt felt af den seneste QSO med dens egen frekvens, hvis den er under 10 minutter gammel |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: eget kaldesignal på den aktuelle frekvens (beder om bekræftelse, hvor programmet ved, at det er forbudt; i de andre contests kontrollerer du selv) |
| Alt+T | kommando til clusteret |
| Alt+N | note til den igangværende QSO (bliver i loggen) |
| Ctrl+Shift+S | redigerer den valgte QSO eller den seneste (sendt løbenummer) |
| Alt+R / Alt+S / Alt+Z / Alt+M | viser panelet Punti (Point) (rate, oversigt, zoner, multiplikatorer) |
| Ctrl+R | vinduet «Andamento del rate» (Rate-forløb) (QSO'er pr. time, bedste 60/10 minutter, fremskrivning, mål) |
| Ctrl+M | vinduet med multiplikatorer pr. bånd og pr. mode |
| Alt+W | rydder indtastningslinjen |
| Alt+U | RUN / S&P |
| Ctrl+Q | tilbage til CQ'ens frekvens og mode, i RUN |
| Alt+A | i RUN sættes det skrevne kaldesignal på vent, og feltet bliver ledigt; fra 50 MHz og op, hvis du allerede har svaret, går det til de uafsluttede QSO'er |
| Alt+D | i gruppe i IAC, med **Copia dal log precedente** (Kopiér fra den forrige log) åben: den første station, der skal køres igen, sættes i felterne (kapitel 12) |
| Alt+O / Alt+P / Alt+X | med et varsel fra VHF-modulet på skærmen, på første linje: Gå, Svar, Flyt, Prøv igen eller Skriv i chatten / vent 5 minutter (kun skeds) / luk |
| Alt+Y / Alt+Shift+Y | lytter igen til de seneste 30 modtagne sekunder / gemmer dem i en fil (kapitel 9) |
| Alt+J, Alt+I | multi-operatør: stationer på netværket og beskeder, åbner og lukker (kapitel 12) |
| Alt+G | multi-operatør: skriver en besked til alle stationer eller kun til én |
| Ctrl+Shift+Z | fortryder den seneste ændring i loggen |
| Ctrl+Z | QTC-session (WAE-contests): modtagelse, så afsendelse, så lukket |
| Alt+Q | QTC-vindue i WAE: modtagelse, eller afsendelse af serien uden for Europa |
| Shift+Alt+Q | spørger «QTC?» i CW eller RTTY |
| Ctrl+K, Alt+K | i CW CW-tastaturet; i RTTY panelet med fri tekst |
| Ctrl+↑ / Ctrl+↓ | forrige / næste spot, der ikke er dobbelt, ikke usikkert og ikke skjult af filtrene (skifter til S&P; ikke under sending) |
| PgUp / PgDn | CW-hastighed ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotor mod stationen |
| Alt+Shift+L | rotor, long path |
| Del (i loggen) | sletter den valgte QSO efter bekræftelse |
| Alt+H | vindue med genvejstaster (også **Aiuto › Tasti rapidi**, Hjælp › Genvejstaster) |

**Comandi nel campo nominativo** (Kommandoer i kaldesignalfeltet) (som i QARTest: skriv dem og bekræft med Enter):

| Kommando | Virkning |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | skifter mode |
| BM | viser eller skjuler bandmappet (= Ctrl+A) |
| RPT / NORPT | automatisk CQ til / fra: med RPT slået til, i RUN, starter F1 (eller Enter med tomt felt) CQ'en, som gentages af sig selv efter en pause på 3 s fra beskedens slutning; den stopper, så snart du skriver et kaldesignal, hvis du ændrer frekvens, med Esc, med en anden makro, ved skift til S&P, hvis beskeden ikke sendes, eller med NORPT |
| RPTn | som RPT med en pause på n sekunder (f.eks. RPT5), som gemmes som indstilling |
| CWABBREV eller CWA | forkortede cifre i CW-løbenummeret, hver kommando går et trin videre: ingen → 0 = T → 0 = T og 9 = N |
| NOCWABBREV eller NOCWA | CW-løbenummer med cifre (599 forbliver 5NN) |
| LEADINGZERO eller LZ / NOLEADINGZERO eller NOLZ | CW-løbenummer med eller uden foranstillede nuller (001 / 1) |
| IMPORTCAB | importerer en Cabrillo-, ADIF- eller EDI-log |
| RUN / MULT | denne pc er RUN (TX1) eller MULT (TX2); med kun én pc gælder det for de følgende QSO'er, hvis kategorien har to signaler |
| OPON | skifter den aktuelle operatør (kommer med i QSO'erne, også i dem fra WSJT-X); åbner du en anden log, bliver det igen stationens. I IAC vælger den gruppens operatør, som har sit eget kaldesignal med |
| CLEARLOG | sletter alle QSO'er og QTC'er i loggen, efter at du har skrevet CANCELLA som bekræftelse. Først laves der en kopi ved siden af loggen (de seneste 5 bevares): mislykkes kopien, slettes intet. I multi-operatør kun fra den primære station |
| SAVELOGX | kopi af loggen i roden af drev X (kun Windows), f.eks. SAVELOGE; mislykkes den, siger programmet det |
| et tal | QSY: frekvens i kHz (eller kun kHz inden for det aktuelle bånd) |

| Mus | Hvor | Hvad den gør |
|---|---|---|
| klik / højreklik | modeknap | næste mode (på HF også RTTY) / alle modes |
| højreklik | F-knap | åbner makroen for den tast, i det aktuelle sæt (RUN eller S&P) |
| klik | bånd i striben | QSY til det bånd |
| klik / Ctrl+klik | forstærkerens status | OPER/STBY / nulstilling af alarmer |
| højreklik | forstærkerens status (SPE Expert) | Expert-panelet |
| dobbeltklik | loglinje | redigerer QSO'en |
| klik / højreklik | station blandt QSO'erne «Da finire» (Uafsluttede) | gendanner frekvens, mode og felter / drejer antennen eller fjerner den |
| klik / højreklik | «↺ 30 s» i bjælken nederst | lytter igen til de seneste 30 sekunder / gemmer dem i en fil |
| klik | kaldesignal i Check partial | til kaldesignalfeltet |
| klik | spot | QSY, spottets mode, kaldesignal, S&P; endnu et klik på et «UP 2»-spot slår split til |
| klik | mærket «CQ» i band map | tilbage til CQ, som Ctrl+Q |
| klik / Shift+klik / højreklik | Testo ricevuto (Modtaget tekst) | kaldesignal / udveksling / bogstaver ↔ cifre |
| Ctrl+klik | kaldesignal i Testo ricevuto (Modtaget tekst) (CW og RTTY) | på vent (kapitel 5) |
| højreklik | modtaget tekst i CW, eller væk fra ordene i RTTY | menuen «Ryd teksten» |
| højreklik | bandmap | fjerner spottet under musen, båndets spots eller alle; «… è di…» (… er fra…) |
| højreklik | loglinje | redigerer QSO'en |
| Ctrl+højreklik | loglinje | menu for den QSO: rediger, tæl ikke, slet, «… è di…» (… er fra…), lyt igen; og antal viste linjer |
| højreklik | tom plads i loggen | antal viste linjer; for den valgte QSO: rediger, tæl ikke, slet, «… è di…» (… er fra…), lyt igen |
| klik på − og +, musehjul | CW-hastighed ved siden af TUNE | ±1 WPM |
| klik, scrollhjul | vandfald | kapitel 7 og 8 |

## 17. Reglementer: månedlig kontrol og medfølgende contests

### Medfølgende contests

Definitionerne er 435 JSON-filer i `data/contests/`; den komplette liste, med Cabrillo-kode, modes og reglernes status, står i `docs/CONTEST.md`. Hver definition stammer fra det officielle reglement; dem, der er markeret «da verificare» (skal kontrolleres, omkring halvtreds), skal sammenlignes med reglementet før konkurrencen. Listerne over tilladte værdier (provinser, stater, sektioner, counties…) ligger i `data/lists/`; i samme mappe kan du tilføje N1MM's `.sec`-filer og QARTests `.mlt`-filer.

### Månedlig kontrol

Én gang om måneden, to minutter efter start og uden at forstyrre, henter programmet reglementernes officielle sider (301 contests har en adresse) og sammenligner dem med sidste gang. Den første kontrol registrerer kun udgangssituationen.

- **Aiuto › Controlla adesso i regolamenti** (Hjælp › Kontrollér reglementerne nu): kontrol med det samme (nogle minutter).
- **Aiuto › Regolamenti cambiati…** (Hjælp › Ændrede reglementer…): dato for seneste kontrol og de contests, hvis side er ændret; klik på en linje åbner den officielle side. Kontrollér reglementet igen og om nødvendigt point og multiplikatorer.

Hvis der er ændrede reglementer, siger en meddelelse i bjælken nederst det.

## 18. Problemer og diagnosefiler

### Fejl

En uventet fejl lukker ikke programmet: sendingen stopper, advarslen **Errore imprevisto** (Uventet fejl) vises med årsagen, og du kan fortsætte.

Fejl skrives til `errori.log` i profilens mappe `diagnosi` (**Aiuto › Apri cartella della diagnosi**, Hjælp › Åbn diagnosemappen). Over 2 MB bliver filen til `errori.log.1`, og en ny åbnes.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Hjælp › Opret diagnosefil (til at sende til udvikleren)…) gemmer en zip-fil, hvor du vælger, med:

- `sistema.txt`: version, system, processorer, AVX2, lyd, DeepRTTY, DeepCW, contest, QSO'er, databaser, radio;
- `errori.log` (og `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: indstillingerne uden adgangskoder, nøgler, e-mails, brugere og adresser.

Intet sendes automatisk: zip-filen sender du selv, hvis du vil.

### Detaljeret logfil

**Aiuto › Registro dettagliato › Acceso** (Hjælp › Detaljeret logfil › Slået til) skriver i `dettaglio.log` (mappen `diagnosi`), hvad programmet gør, med tider og fejl. Den er slået fra som standard: slå den til, gentag problemet, og opret diagnosefilen. I samme menu vælger du emnerne (radio, lyd, netværk, panadapter, contest) og sletter logfilen.

Emnet **Alle spots og band map'en** skriver hver cluster-linje, de kasserede spots med årsag, de flyttede stationer, SSB?-mærkerne og klikkene. Det er mange linjer: hvis du ikke har brug for dem, så slå det fra.

Tiderne er i UTC, og ens linjer lige efter hinanden tælles. Der gemmes højst 4 filer på 5 MB. Adgangskoder, nøgler og e-mails fjernes, og lokatoren forkortes til 6 tegn; kaldesignaler og sendte meddelelser bliver.

Hvis programmet ikke åbner, så start det med `--verboso`: det registrerer alt fra første øjeblik, kun den ene gang. VHF-modulet skriver i `dettaglio-vhf.log`.

### Hyppige problemer

| Problem | Hvad skal man gøre |
|---|---|
| «il PTT non è pronto» (PTT er ikke klar) | PTT-porten findes ikke, eller radioen svarer ikke: kontrollér kablet og **PTT** i Impostazioni › Radio (Indstillinger › Radio). Ved næste besked prøver programmet igen |
| «Hamlib non trovata» (Hamlib ikke fundet) | Windows: Hamlib er med i pakken; Linux: installér `libhamlib4`; macOS: Hamlib fra Homebrew; eller udfyld **Cartella di Hamlib** (Hamlib-mappe) |
| «La porta del CAT è aperta da Hamlib» (CAT-porten er åbnet af Hamlib) | slå **Porta condivisa (ponte interno)** (Delt port (intern bro)) til for at bruge DTR/RTS på samme port |
| «CAT perso» (CAT mistet), frekvensen i rødt | radioen svarer ikke: kontrollér kabel, strømforsyning og port. Loggen fortsætter; bekræft båndet ved første QSO (kapitel 10) |
| «PTT non rilasciato: controlla la radio» (PTT ikke sluppet: kontrollér radioen) | se, om radioen stadig sender, og sluk den om nødvendigt; Esc prøver igen. Ofte er det højfrekvens i USB-kablet (kapitel 10) |
| den serielle port kan ikke åbnes på Linux | tilføj brugeren til gruppen `dialout` |
| RTTY i FSK sender ikke | kontrollér FSK-port og -linje, eller vælg AFSK |
| «WSJT-X non collegato» (WSJT-X ikke forbundet) | port 2237 bruges af et andet program: brug multicast-adressen 224.0.0.1 |
| CW-dekoder ikke tilgængelig | lydindgangen kan være optaget: programmet prøver igen 5 gange; kontrollér lyd-**Ingresso** (Indgang) |
| sort vindue, flimmer, frysninger | **Disegno software** (Softwaretegning) i Radio, keyer e audio; eller start med `--render=software` (eller `--render=wgl` for OpenGL) |
| pc'en er langsom med dekoder C | den lette tilstand starter automatisk på pc'er uden AVX2 med 1–2 processorer; variablen `YA_DEEPRTTY=low` gennemtvinger den, `full` fjerner den |
| «Nessuna banca dati» (Ingen database) | kopiér Master.dta, MASTER.SCP eller call history til mappen `dati`, eller hent MASTER.SCP fra menuen |
| «Cluster non collegato» (Cluster ikke forbundet) | vælg en node og slå **Connetti all'avvio** (Forbind ved start) til; kaldesignalet skal stå i Stazione (Station) |

### Test uden radio

Miljøvariablerne `YA_RTTY_WAV` og `YA_CW_WAV`, med stien til en WAV-fil, fungerer som radioens lyd, i realtid og gentaget: de bruges til at afprøve RTTY- og CW-dekoderne uden radio.

## 19. Licens og krediteringer

YA-CONTEST er fri software: GNU General Public License v3.0 eller senere (filen `LICENSE`). Ingen garanti. Forfatter: IC8TEM.

| Del | Krediteringer |
|---|---|
| RTTY-motor | IonoTTY af OK2ZAW (GPL-3) |
| Dekoder C | DeepRTTY af e04, kørt som i IonoSpotter |
| CW-dekoder og -vandfald | CWKey af IZ0JNY (GPL-3), udviklet sammen med IC8TEM; farvepalet fra IP-TRX-CTRL af IC8TEM |
| DeepCW | netværk af e04 (deepcw-engine, MIT), porteret til C# af IZ0JNY, med ONNX Runtime (MIT, Microsoft) |
| CAT og rotorer | Hamlib (LGPL-2.1) |
| Rotorer og CALL3 | idéer og drivere fra YA-ROT af IC8TEM |
| Icom via netværk | portering fra wfview (GPL-3), som selv bygger på kappanhang (HA2NON, ES1AKOS, W6EL) |
| Scope til Kenwood og Yaesu | Kenwoods kommandomanualer; formater (kun data) fra wfview og n1mm-scope-bridge af N0RC (GPL-3), Yaesu_ACC_Spectrum af MM5AGM (GPL-3), open890 og ts890-n1mm-spectrum af G4IVV (MIT) |
| Fjernstation IP-TRX-CTRL | protokol, kryptering, parring, codec og Icom-scope overtaget fra IP-TRX-CTRL af IC8TEM (AGPL-3.0, genbrugt af forfatteren i YA-CONTEST under GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), efter libopus fra Xiph.Org og andre |
| Italab | fra PC Controller 1K af IC8TEM |
| Tak til | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Lyd | miniaudio |
| Støjreduktion i SSB | RNNoise 0.1.1 af Jean-Marc Valin, Xiph.Org og Mozilla (BSD-3-Clause, fil `RNNOISE-BSD.txt`) |
| Lande | cty.dat af AD1C (country-files.com) |
| CQ- og ITU-zoner | HB9HIL/hamradio-zones-geojson (MIT) |
| Statistikkens kort | kyster og grænser fra Natural Earth (public domain); kortstil og call areas fra YA-PROP af IC8TEM (GPL-3), områder udledt fra Tim Makins' websted EI8IC |
| Afsendelse til QLog | database- og UDP-beskedformat udledt af koden til QLog af OK1MLG (GPL-3) |
| Brugerflade | Avalonia (MIT); skrifttyper Inter og Roboto Mono (SIL Open Font License) |
| Idéer til RTTY | MMTTY (AFC, ATC, vandfald), 2Tone af G3YYD (raised cosine, mute af én tone, Repeat Match) |
| Talebeskeder | som WavPTT |
| VHF-modul | ON4KST-chat og aircraft scatter fra NBMODES-IC8TEM (GPL-3, IC8TEM); ON4KST-protokollens format fra KST4Contest af DO5AMF (GPL-3); AirScouts UDP-format af DL2ALF; bånd fra navnet i chatten, idé og eksempler fra wtKST af DL2ALF og DL8AAU (GPL-3); terræn Copernicus DEM (DLR, Airbus, EU/ESA) |
| Inspiration | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Contestregler | fra arrangørernes officielle reglementer |

**Aiuto › Informazioni e crediti** (Hjælp › Om og krediteringer) viser version og krediteringer i programmet.

## 20. VHF-modul: ON4KST-chat og aircraft scatter

VHF-modulet er et andet program, **YA-CONTEST-VHF**, beregnet til en ekstra skærm under VHF/UHF-contests. Det installeres sammen med YA-CONTEST (i Start-menuen: «YA-CONTEST VHF»), men starter kun, hvis YA-CONTEST allerede kører: ellers vises en advarsel, og det lukker. Der kan kun være ét åbent ad gangen: åbner du det igen, fortæller en advarsel, at det allerede er der. Sådan forbliver hovedprogrammet let. I VHF-contests, der bruger et af denne stations bånd, åbnes det af sig selv uden at tage tastaturet og lukkes sammen med programmet. I contests, der også har HF-bånd, åbnes det først, når radioen går til et af de bånd fra 50 MHz og op. Lukker du det selv, kommer det ikke igen, før du skifter contest. Det kan også åbnes fra **Visualizza › Apri il modulo VHF** (Vis › Åbn VHF-modulet); det slås fra i **Impostazioni › Modulo VHF da solo nei contest VHF** (Indstillinger › Åbn VHF-modulet automatisk i VHF-contests).

> ℹ Bemærk: Forbindelsen mellem de to programmer er lokal (127.0.0.1, port 12071). Den slås til i **Impostazioni › Rete… › Collegamento modulo VHF** (Indstillinger › Netværk… › Forbindelse til VHF-modul) (som standard slået til).

### Hvad det tager fra YA-CONTEST

- dit kaldesignal og din locator, contesten og dens bånd;
- loggen: hvem du allerede har kørt, og på hvilke bånd;
- radioens bånd;
- det kaldesignal, du skriver i feltet: hvis det er i chatten, bliver det den valgte station.

Fra modulet kan du sende det valgte kaldesignal til YA-CONTEST (**Metti nel campo** (Sæt i feltet), eller dobbeltklik på brugeren) og dreje rotoren mod stationen (**Gira il rotore** (Drej rotoren)); fra skeds også frekvens og mode (se **Sked** længere nede). Lokatoren kommer ind som foreslået og skal bekræftes. Står der en komplet, ikke logget QSO i felterne, advarer den første kommando, og den anden udføres; under sending udføres kommandoen ikke.

### VHF-modulets opsætningsguide

**Procedura guidata** (Opsætningsguide), ved siden af **Impostazioni…** (Indstillinger…), indstiller modulet én side ad gangen: forbindelse, chat, varsler, fly, antenne, lytterunde, terræn og tropo, panadapter, valgfrie funktioner. Den viser kun de sider, der er relevante for contestens bånd og det tilsluttede udstyr; **Mostra tutto** (Vis alt) viser dem alle.

- **Avanti** (Næste) bekræfter og gemmer siden; **Salta** (Spring over) lader den være, som den var.
- **Finisci dopo** (Gør færdig senere) (eller Esc) går ud og beholder det, du har bekræftet; **Annulla** (Annuller) sætter alt tilbage, som det var.
- **Prova la chat** (Test chatten) og **Prova le fonti** (Test kilderne) starter kun ved et klik.
- Første gang foreslår en linje øverst den, aldrig under en contest: **Comincia** (Begynd) åbner den, **Togli questa riga** (Fjern denne linje) fjerner linjen for altid.

### ON4KST-chat

Du skal have en konto på on4kst.org (kaldesignal og adgangskode). Skriv dem i **Procedura guidata** (Opsætningsguide) eller i modulets **Impostazioni…** (Indstillinger…); adgangskoden sendes i klartekst, så brug en, der kun er til chatten. Rummet vælges automatisk ud fra båndet (50/70 MHz, 144/432 MHz, mikrobølger…) eller manuelt og står altid i statuslinjen. Skifter du bånd, og kræves der et andet rum, vises **Passa a …** (Skift til …): der skiftes kun, hvis du trykker på den.

- Til venstre beskederne: med orange dem til dig, med gult dem fra den valgte station, med gråt dine egne.
- Til højre brugerne med locator, IARU-afstand i km, azimut, næste aircraft scatter-vindue (✈) og bånd, der allerede er kørt. Med **grønt** dem, der mangler på det aktuelle bånd, med **gråt** dem, der allerede er kørt; i kursiv dem, der er fraværende. **Nascondi già collegati** (Skjul allerede kørte) fjerner dem fra listen. Mange skriver båndene i navnet («Ronny 2m-9cm», «23/13/6/3», «SWL»): modulet viser dem efter et «+», og med **lyseblåt** dem, der kun angiver andre bånd. Over listen vælger du rækkefølgen (kaldesignal, azimut, afstand), den største afstand i km, **Nascondi assenti** (Skjul fraværende) og **Solo questa banda** (Kun dette bånd); den, der ikke angiver bånd, bliver altid på listen.
- **Enter** sender beskeden; med **Diretto a …** (Direkte til …) slået til bliver den til en «/cq KALDESIGNAL …» kun til den station, der står ved siden af. Det kaldesignal ændrer du selv ved at vælge en station; mens du skriver, skifter det ikke af sig selv, heller ikke hvis du sætter et andet kaldesignal i feltet i YA-CONTEST.
- **Knapperne til færdige beskeder** (Sked nu, Jeg kalder, Vent, Tak…) skriver teksten på linjen: du læser den igennem og sender den selv. De ændres i **Impostazioni…** (Indstillinger…), én pr. linje, «etiket | tekst», højst 12; i teksten gælder `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` og `{TIME+10}`. Tom liste = ingen knapper.
- Under en contest siger en advarsel det, hvis beskeden indeholder QSO'ens data (rapport med nummer eller lokator), fordi mange reglementer forbyder at sende dem i chatten; der kræves et Enter til for at sende den.
- Er du ved at læse gamle beskeder, flytter listen sig ikke: **↓ N nuovi** (↓ N nye) går til bunden.
- Når nogen skriver til dig, eller chatten falder ud, vises der en gul stribe, også i YA-CONTEST: **Rispondi** (Svar) (Alt+O) gør svaret klar. Står der allerede en besked til en anden station i feltet, bliver den der, og modulet siger det: send eller slet den, og svar så.

> ⚠ Advarsel: Modulet skriver aldrig selv i chatten: hver besked sendes af dig.

### Sked

Under brugerne er panelet **Sked**. Modulet læser beskederne mellem dig og en anden station (direkte eller offentlige med dit kaldesignal) og genkender sked-forslag med frekvens og tidspunkt, for eksempel «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Det forstår sked-ordene (forslag, bekræftelser, «tak for QSO», afbud, «om 5 minutter», «nu») på engelsk, italiensk, tysk (også schweizisk, østrigsk og luxembourgsk), fransk (også belgisk), nederlandsk/flamsk, dansk, svensk, norsk, islandsk, finsk, estisk, lettisk, litauisk, polsk, tjekkisk, slovakisk, slovensk, kroatisk, serbisk, bosnisk, montenegrinsk, makedonsk, bulgarsk, russisk, ukrainsk, hviderussisk, rumænsk, ungarsk, albansk, græsk, tyrkisk, spansk, catalansk, galicisk, baskisk, portugisisk, maltesisk, irsk, walisisk, georgisk og armensk (også skrevet med latinske bogstaver og uden accenter). For hvert sked: UTC-tid, kaldesignal, locator (fra beskeden eller brugerlisten), frekvens, bånd, mode og status.

| Status | Hvornår |
|---|---|
| proposto (foreslået) | en af de to stationer har foreslået frekvens og tidspunkt |
| confermato (bekræftet) | der er kommet et «ok», «cfm», «rr», «va bene»… (også i samme besked som forslaget) |
| fatto (udført) | QSO'en med stationen på det bånd er i YA-CONTEST's log, eller der er kommet «tnx qso» i chatten |
| scaduto (udløbet) | der er gået 15 minutter fra det aftalte tidspunkt uden QSO |
| annullato (annulleret) | en af de to har meldt afbud i chatten |

- Tre minutter før (ændres i **Impostazioni…** (Indstillinger…)) og på tidspunktet vises der en gul stribe, her og i YA-CONTEST, som bliver, til du svarer: **Vai** (Gå) (Alt+O), **Aspetta** (Vent) 2, 5 (Alt+P) eller 10 minutter, eller ✕ (Alt+X). Skeddets linje bliver **orange** og på tidspunktet **violet** i to minutter. Med **Suono** (Lyd) høres også systemets advarselslyd.
- Der varsles om bekræftede skeds og de andres forslag, ikke om dine egne ubesvarede invitationer: de bliver stående med gult og fjernes 5 minutter efter tidspunktet.
- Et varsel vises også, hvis to skeds ligger med under 5 minutters mellemrum, eller hvis QSO'en ikke er der efter 5 minutter: **Sposta …** (Flyt …) og **Riprova…** (Prøv igen…) gør beskeden klar, du sender den selv.
- **Vai** (Gå) (eller dobbeltklik på linjen eller Enter): YA-CONTEST går til skeddets frekvens (den sande: programmet tager sig af transverteren), sætter mode, kaldesignal og locator i feltet og drejer, med **Gira il rotore** (Drej rotoren) aktiv og en rotor konfigureret, antennen mod stationen. **Shift+klik** på Vai (eller menupunktet med højre knap) drejer ad den lange vej. Under sending gør **Vai** (Gå) intet, og varslet bliver.
- **Nuovo…** (Ny…), **Modifica…** (Rediger…) og **Elimina** (Slet) (eller tasten Del) bruges til skeds aftalt mundtligt, pr. telefon eller i en anden chat. Med højre knap kan du også ændre status.
- Skeds gemmes pr. session i profilens mappe `sked`: åbner du samme log igen, finder du listen igen.

> ℹ Bemærk: Genkendelsen er forsigtig: en besked uden frekvens inden for contestens bånd eller uden tidspunkt eller et sked-ord (sked, QRV, pse, try, ok…) skaber ingenting. Mangler et sked, så tilføj det med **Nuovo…** (Ny…).

### Aircraft scatter

Når en station er valgt, søger modulet efter de fly, der inden for de næste 15 minutter passerer over radiohorisonten for jer begge, nær ruten (korridor på 25 km). For hvert fly vises start, varighed, flight, flyveniveau, afstand fra ruten og elevationen set fra dig og fra DX'en. Med lilla de vinduer, der er åbne nu, med rødt dem, der åbner inden for 3 minutter. **Testo AS in chat** (AS-tekst i chatten) forbereder en besked med tidspunktet for den kraftigste refleksion mellem 2 og 15 minutter frem, som du læser igennem og sender; linjen **Da proporre** (Forslag) siger hvilket fly og hvornår.

**Varsel om refleksionen.** Et minut før den kraftigste refleksion mod den valgte station vises der et varsel uden lyd: **Scrivi in chat…** (Skriv i chatten…) (Alt+O) gør beskeden klar. Antennen og radioen flytter sig ikke. Slås fra i **Impostazioni…** (Indstillinger…), sektionen **Avvisi** (Advarsler).

**Zona forte** siger, i hvor mange sekunder flyet passerer meget tæt på linjen mellem de to stationer, hvor refleksionen er meget stærkere: midt på en strækning på 650 km er det ca. 5 km til hver side på 144 MHz og 1,7 km på 432 MHz. **Riflessi laterali (beta)**, der tændes i indstillingerne, hjælper, når et bjerg lukker den direkte linje: den viser fly uden for linjen, som begge stationer ser. I skal begge pege mod flyet, ikke mod den anden station; et klik på rækken drejer din antenne. Tabet har to skøn, et optimistisk og et forsigtigt, fordi der endnu mangler målinger. Bjerge tæller kun med Copernicus-terrænet; med AirScout aktiv vises listen ikke.

**Rain scatter og FM.** På mikrobølger, når signalet kastes tilbage af regnen, lyder talen i SSB ofte grødet: i FM forstår man den normalt bedre. IARU Region 1's reglement tillader CW, SSB og FM; andre contests begrænser FM til nogle bånd, og programmet advarer kun, hvor den ikke er tilladt (i Contest Romagna gælder den fra 10 GHz og op). Rapporten for et reflekteret signal kan afsluttes med «s», for eksempel 59s; med «a», hvis det kommer via aurora.

Kilderne til flyene, prøvet i denne rækkefølge:

| Kilde | Hvad der kræves |
|---|---|
| VRS-server (Virtual Radar Server) | adresse, bruger og adgangskode; **Importa il file .feed di AirScout** (Importér AirScouts .feed-fil) læser dem fra den fil, du allerede bruger med AirScout |
| airplanes.live | en API-nøgle (abonnementerne er i dag betalte) |
| adsb.fi | intet: åbne data, kun til personlig brug |
| OpenSky | client_id og client_secret fra din konto; forespørgslerne bruger daglige kreditter |

Loginoplysningerne bliver i filen `modulo-vhf.json` i din profil, på denne computer: de havner hverken i logs eller i diagnosefiler.

### AirScout

Hvis du bruger AirScout af DL2ALF, så slå dens server til i AirScouts indstillinger (UDP, port 9872): modulet spørger den om ruten til den valgte station og viser de nærmeste fly med deres «potentiale» (100 = brugbart nu, 50 = kan blive det). **Mostra in AirScout** (Vis i AirScout) åbner ruten på dens kort. Svarer AirScout ikke i 30 sekunder, bruger modulet den interne beregning.

### Terræn (Copernicus)

Uden AirScout kan modulet også kontrollere den optiske sigtelinje over terrænet, din og DX'ens mod flyet, med den digitale model Copernicus (GLO-90, ca. 90 m; GLO-30 efter ønske). Fliserne hentes kun, hvis du slår **Scarica il terreno Copernicus** (Hent Copernicus-terræn) til, og kun langs ruten; de bliver i mappen `dem` i profilen. I hukommelsen fylder terrænet højst 300 MB. I **Impostazioni…** (Indstillinger…), ved punktet **Terreno sul disco** (Terræn på disken), kan du se, hvor meget plads det optager, og med **Svuota** (Ryd) sletter du det (det første klik beder om bekræftelse); de nødvendige områder hentes igen. Højden på din antenne skrives i **Procedura guidata** (Opsætningsguide) eller i **Impostazioni…** (Indstillinger…), hvor også k-faktoren findes (4/3 som standard).

> ℹ Bemærk: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### VHF-værktøjer: Tropo, I strålen, Multibånd, MS / EME

Nederst, ved siden af fanen **Aircraft scatter**, er der fem hjælpefaner til contesten. Indstillingerne findes nederst i modulets **Impostazioni…** (Indstillinger…), i delen «Strumenti VHF» (VHF-værktøjer). Den første, **Retning**, viser, hvor det bedst kan betale sig at dreje antennen: den lægger kilometerne til de endnu ikke kørte stationer sammen i hver retning (ON4KST-chat, cluster, skeds i de næste 10 minutter og, med lille vægt, locatordatabaserne) og rykker nyligt aflyttede retninger ned. **Drej**, eller et klik på rosen, fører antennen derhen. **Lytterunde** går fra den ene retning til den næste med de tider, du skriver (azimut/sekunder, f.eks. `325/60, 0/60`), med dem, der hentes **Fra bedste retninger** eller **Fra de tættest befolkede småfelter**: den venter, mens du sender, eller der står et kaldesignal i feltet, og sættes på pause, hvis du drejer antennen på anden vis. Etaper i de forbudte sektorer springes over. Mens du kalder CQ, bevæger antennen sig ikke af sig selv, heller ikke i pauserne, og runden fortsætter et minut efter den sidste CQ. Med **Gira anche mentre chiamo CQ, ogni N CQ** (Drej også, mens jeg kalder CQ, for hver N CQ) (slået fra som standard, N = 3) sender den N CQ pr. retning, lytter i hele pausen efter den sidste og drejer derefter; den automatiske CQ venter, til antennen er nået frem, højst halvandet minut. Trykker du selv på F1, sendes CQ'en med det samme. Ved siden af hver etape står byen og de småfelter på 6 tegn med flest stationer i den retning (f.eks. «Roma JN61FU 23, JN61GV 23»), talt i IARU-robottens database (iaru.oevsv.at) inden for 750 km fra dig; afstanden ændres i **Småfelter inden for km**. **Alle småfelter** åbner den fulde liste, felt for felt og for alle lande: et klik drejer antennen derhen. Nedenunder findes trinnene på **±1, ±2, ±5 og ±10** grader, **fri drejning** begge veje og **STOP**. Med **Medregn tropoprognosen** vejer stationer længere væk end 200 km tungere, hvor tropoen er åben. Gælder fra 144 MHz og op; på 50 og 70 MHz med sit eget afkrydsningsfelt; på HF er den slukket. Uden rotor er den en påmindelse om at dreje i hånden.

**Tropo** — prognose for troposfærisk udbredelse for de næste 72 timer, beregnet med motoren fra **LIVETROPOVHF** af IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): tropo-indekskortene fra William Hepburn (dxinfocentre.com) og fra F5LEN (tropo.f5len.org) aflæses farve for farve og samples langs storcirklen fra din locator mod de vigtigste lande (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Nordafrika…). I feltet ved siden af **Opdater** vælges kilden: de to kort eller kun det ene, eller **egen (GFS)**, som er standard: LIVETROPOVHF's «egen» prognose, som modulet beregner ud fra GFS-modellens profiler (NOAA). Den dækker cirka 1000 km omkring dit felt på 4 tegn, hver 3. time i 3 dage, med samme indeks fra 0 til 10, for 144 MHz. Den henter cirka 1,5 MB på halvandet minut, hvis hentningen er slået til, ved hver ny modelkørsel (fire om dagen); svarer NOAA ikke, prøver den med Open-Meteo. Tynde ducts tæt ved jorden kan undslippe den.

- Tabellen har én række pr. retning (azimut og afstand) og én kolonne for hver 6. time; tallet er det gennemsnitlige indeks på strækningen, med farverne fra Hepburns signaturforklaring. «Fino a» (Op til) er den afstand, hvortil gennemsnittet holder sig på 3 eller derover.
- Rosen til venstre viser de samme retninger på det tidspunkt, der er valgt i **Ora** (Tid): den farvede stråle når så langt, som ducten forbliver åben.
- Øverst den bedste forventede åbning, med den azimut antennen skal drejes til og de bånd, der skal prøves (indeks 2–4: 144; 4–6: også 432; 6–8: også 1296; fra 8: duct, også mikrobølger), begrænset til contestens bånd.
- Klik på en række (eller på strålen): detaljer og **Gira il rotore** (Drej rotoren) mod den retning.
- Kortene hentes, som LIVETROPOVHF gør (samme sider, samme filer, hver 6. time), og gemmes i profilens mappe `tropo`: genåbnes modulet inden for 6 timer, hentes de ikke igen. Falder forbindelsen ud midtvejs, beholdes de tidligere kort for de manglende timer, og der prøves igen efter en time. Hvis du angiver mappen for en installeret **LIVETROPOVHF**, og der ligger nye kort (mappen `Dati`), bruger modulet dem uden at hente noget; **Apri LIVETROPOVHF** (Åbn LIVETROPOVHF) starter programmet med det fulde kort og spots i realtid.

**Mappa tropo** (Tropokort), knappen øverst i modulet, åbner et vindue med den prognose, YA-CONTEST beregner ud fra data fra vejrmodellen GFS. Farverne går fra svagt til meget stærkt: med pilene ser du de næste 24 timer, med knapperne øverst skifter du bånd. Vinduet tager ikke tastaturet fra QSO-feltet, og du kan placere det, hvor du vil.

Så snart vinduet åbnes, søger modulet selv efter ducts, dvs. de luftlag, der fører signalet langt væk. Grøn linje mod et land: sandsynlig duct; orange: mulig; violet stiplet: utilstrækkelige data; tynd grå: ingen duct. En grøn eller orange stiplet linje betyder, at ducten kommer senere, på de tidspunkter, der står under landet. Med et klik på et land kan du nederst læse, mellem hvilke højder ducten ligger, om din antenne er inde i den, på hvilke tidspunkter (UTC) og på hvilke bånd. **Gira a…** (Drej til…) drejer antennen; af sig selv bevæger den sig aldrig.

Første gang tager det cirka to minutter at hente dataene, og det kan du annullere; derefter højst én gang hver 6. time. I **Impostazioni…** (Indstillinger…), i delen «Strumenti VHF» (VHF-værktøjer), slår du knappen, den automatiske søgning eller hentningen fra og skriver terrænhøjden: er den tom, bruges højden fra det terræn, der allerede er hentet, eller, hvis det mangler, modellens, som nær kyster og bjerge kan ligge langt fra den virkelige. Gittercellerne er på ca. 100 km: prognosen siger, hvor det er værd at prøve, den garanterer ikke forbindelsen.

> ℹ Bemærk: Indekset er en modelprognose: bekræft altid med fyrene og med clusterens spots.

**Nel fascio** (I strålen) — hvem der lige nu er inden for antennens lobe. Azimutten kommer fra YA-CONTESTs rotor (med **Segui il rotore** (Følg rotoren)); uden rotor vælger du den manuelt. Strålebredden pr. bånd indstilles i **Impostazioni…** (Indstillinger…) (standard 30° på 144, 20° på 432, 12° på 1296). Så længe modulet er åbent, gælder den også for YA-CONTESTs advarsel «fuori dal fascio» (uden for strålen).

- Kilder: brugere i ON4KST-chatten (med fed), clusterspots fra 50 MHz og op med locator (fra kommentaren eller fra databaserne), locatordatabaser (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, fra de samme mapper som YA-CONTEST).
- I grå dem, du allerede har kørt på det aktuelle bånd, i orange med ★ de nye felter; nederst listen over nye felter i den retning. Sortering efter point (nye først) eller efter afstand.
- Et klik på en række sætter kaldesignal og locator i YA-CONTESTs felt.

**Multibanda** (Multibånd) — efter hver QSO vises contestens højere bånd med den station: allerede kørt eller mangler, hvor den ses som aktiv (ON4KST-chatten lige nu, EME/GHz-databasen, logs fra tidligere contests i logmappen) og pointene (IARU-km). Klik på et bånd for at forberede beskeden (standard «QSY 432.200?», kan ændres). **Invia in chat e crea gli sked** (Send i chatten og opret skeds) sender den privat i ON4KST-chatten og tilføjer en post til Sked-listen for hvert manglende bånd (den første om 3 minutter, derefter hvert 3.); **Solo sked** (Kun skeds) skriver ikke i chatten. De bånd, som stationen angiver i sit navn i chatten, er mærket «dichiarata in chat» (angivet i chatten).

**MS / EME** — skriv modstationens locator (eller vælg en station i chatten).

- Til venstre de næste maksima for de vigtigste meteorsværme (Kvadrantiderne, Lyriderne, Eta Aquariiderne, dagslys-Arietiderne og Zeta Perseiderne, de sydlige Delta Aquariider, Perseiderne, Draconiderne, Orioniderne, Leoniderne, Geminiderne, Ursiderne), med datoen beregnet hvert år ud fra solens længde og ZHR fra IMO's kalender (International Meteor Organization). Klik på en sværm for at vælge den.
- I midten, time for time, radiantens position set fra forbindelsens midtpunkt og et skøn over udbyttet (de bedste timer i gult): radianten skal være over horisonten, helst i middel højde og til siden for strækningen. Siden fortæller, hvilken vej antennen skal flyttes et par grader.
- Til højre Månen (azimut og elevation fra dig og fra modstationen) og EME-vinduerne for de næste 48 timer, altså når Månen er over minimumselevationen (standard 5°) fra begge stationer. Månens position kommer fra LIVETROPOVHF (nøjagtighed omkring 0,3°). Øverst vises også Doppler for dit eget ekko og den med modstationen samt **Følg Månen**, som får YA-CONTEST's rotor til at følge den (kapitel 10, «Rotorer»).

### Panadapter i VHF-modulet

Fanen **Panadapter** (nederst, ved siden af **Aircraft scatter**) viser den samme panadapter som YA-CONTEST — spektrum, vandfald, zoom, fast skala, farver, clusteretiketter, ON4KST-chat (i lilla) og skimmer — men på den anden skærm, sammen med chatten. **Stacca in una finestra** (Løsriv i et vindue) flytter den til et separat vindue; lukkes det, vender den tilbage til fanen.

- **Kun ét program ad gangen bruger SDR'en.** **Apri il panadapter** (Åbn panadapteren) beder YA-CONTEST om SDR'en: dér lukker panadapteren (og CW-modtagelsen fra SDR'en), og SDR'en åbnes i modulet. Hvis du genåbner panadapteren i YA-CONTEST, lukker modulet sin, og SDR'en går tilbage til hovedprogrammet; lukkes modulet, bliver SDR'en fri. For altid at beholde SDR'en i hovedprogrammet fjerner du fluebenet ved **Panadapter nel modulo VHF** (Panadapter i VHF-modulet) i **Impostazioni › Radio, keyer e audio… › Panadapter** (Indstillinger › Radio, keyer og lyd… › Panadapter): modulet får et nej med begrundelsen.
- **Kilde og indstillinger** (SDRplay, IC-7610, TCI eller ExtIO, forstærkninger, transverter, radioens MF-udgang, IC-7610's forskydning og invertering, skimmerens kanaler og tærskel) forbliver YA-CONTESTs: modulet modtager dem med forbindelsen. I modulet vælger man kun vandfaldets hastighed, middelværdi, farver, skala, spots og skimmer.
- **Klikkene udføres af YA-CONTEST**: klik = QSY, højreklik = split (TX på den klikkede frekvens; højreklik på den røde linje = split slået fra), klik på en etiket = QSY og kaldesignal i feltet som i bandmappet. De samme regler som i hovedprogrammet gælder: ingen udsendelse i fyrsegmenterne, ingen kommando under udsendelse.
- **CW- og RTTY-skimmer**: kører i modulet på den I/Q, modulet modtager, med hver sit felt; kaldesignalerne går ind i YA-CONTESTs bandmap (SKM, fyr i rav) og kommer tilbage på panadapteren som etiketter.

**IC-7610 over 50 MHz.** IC-7610 modtager op til 60 MHz (HF og 6 m). Fra 4 m og op (70, 144, 432 MHz…) kræves radioens transverter (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Indstillinger › Radio, keyer og lyd… › Transverter › Tabel pr. bånd…)): skalaen viser så den sande frekvens (MF + oscillator), og klikkene går tilbage til MF'en. Mangler transverteren, eller bringer dens oscillator ikke båndet inden for radioens dækning, vises i stedet for skalaen advarslen «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 over 50 MHz: transverteren kræves … til båndet …) med knappen **Apri le impostazioni…** (Åbn indstillingerne…) (den åbner fanen Transverter i YA-CONTEST); skimmeren stopper, indtil skalaen er sand. Den samme regel gælder i YA-CONTESTs panadapter.
