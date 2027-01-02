# YA-CONTEST - Brukerhåndbok

## 1. Hva er YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") er en logger for HF- og VHF-tester for radioamatører, skrevet av IC8TEM. Den kjører på Windows (fra Windows 7 SP1 til Windows 11), Linux og macOS, i C# med .NET 8 og Avalonia. Det er fri programvare: GNU General Public License v3.0 eller senere.

Programmet har **ett eneste vindu**, som tilpasser seg skjermen: fra en bærbar med 1024×768 til en skjerm på 1920×1080 og større. I vinduet finner du loggen, kallesignalfeltet med utvekslingen, makroene F1–F12, check partial, poengsummen, clusteret, kartet, den mottatte RTTY- og CW-teksten med fossefallet, og QTC-panelet i WAE.

Hva den gjør, kort fortalt:

| Del | Innhold |
|---|---|
| Tester | 435 testdefinisjoner i `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE med QTC, RTTY-tester, VHF IARU og ARI, QSO-parties…); UDC-definisjoner fra N1MM kan også importeres |
| Poeng | i sanntid: dubletter, multiplikatorer, kallesignalets status på hvert bånd, avstander og asimut, rate, ODX |
| Innlegging | Enter ESM som N1MM eller i CT/QARTest-stil, check partial (Master.dta, MASTER.SCP), N+1, call history, lokatorer, kontroll av utvekslingen før logging |
| Radio | CAT med Hamlib (COM/USB-port med intern bro, eller rigctld), nettverksradioer fra Icom og Kenwood TS-890/TS-990 med LAN-lyd, PTT, TUNE |
| CW | WinKeyer, DTR/RTS-linjer, lydtone eller CW via CAT; CW-dekoder med vannrett fossefall og DeepCW; CW-tastatur |
| RTTY | mottak med IonoTTY-motoren (dekoder A, B og C = DeepRTTY), loddrett fossefall som MMTTY, AFC, ATC, demping av én tone, Repeat Match; sending i AFSK eller FSK |
| SSB | WAV-talemeldinger behandlet som i WavPTT (volum, filter, kompressor), tale satt sammen bokstav for bokstav, TCI |
| Tilleggsutstyr | forsterkere (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotorer (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Nettverk | telnet-cluster med skimmer, UDP som N1MM, WSJT-X/JTDX/MSHV, nettbasert poengsum, Club Log, QRZ.com, multi-operatør med interlock |
| Eksport | Cabrillo 3, ADIF, EDI (én fil per bånd), CSV, QSL-etiketter, sammendrag; import av Cabrillo, ADIF og EDI |
| Loggsikkerhet | hver QSO skrives straks til disk, angre, sikkerhetskopi i en mappe |

**Viktigste bidragsytere.** RTTY-motor: IonoTTY av OK2ZAW (GPL-3). Dekoder C: DeepRTTY av e04. CW-dekoder: CWKey av IZ0JNY (GPL-3), utviklet sammen med IC8TEM; DeepCW av e04 (MIT) med ONNX Runtime. CAT og rotorer: Hamlib (LGPL). Rotorprotokoller og CALL3 fra YA-ROT av IC8TEM. Icom via nettverk: portering fra wfview. Land: cty.dat av AD1C. Grenser for CQ- og ITU-soner: HB9HIL (MIT). Grensesnitt: Avalonia; skrifttypene Inter og Roboto Mono. Inspirasjon: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). Den fullstendige listen står i kapittel 19.

> ⚠ Advarsel: Testreglene som i testlisten er merket «da verificare» (må kontrolleres), må sammenlignes med de offisielle reglene før testen.

## 2. Installasjon og første oppstart

### Pakker

Det er ikke nødvendig å installere .NET: hver pakke inneholder allerede alt.

| Pakke | System | Merknader |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bit | Hamlib inkludert, med DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bit | installasjonsprogram for samme pakke |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bit | Hamlib inkludert, med DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib inkludert, med DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 og senere, 32 bit | .NET 6, Hamlib inkludert, **uten DeepCW**. Internettforbindelsene bruker TLS 1.2: ikke prøvd på Windows 7 |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 og senere | installasjonsprogram for samme pakke. Internettforbindelsene bruker TLS 1.2: ikke prøvd på Windows 7 |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 og senere, 64 bit | .NET 6, Hamlib inkludert, **uten DeepCW**. Internettforbindelsene bruker TLS 1.2: ikke prøvd på Windows 7 |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bit | Hamlib fra pakken `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib fra pakken `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib fra pakken `libhamlib4`, **uten DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **uten DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib fra Homebrew; appen er ikke signert |

Pakkene ligger på prosjektets side *Releases* på GitHub.

**Windows.** Med zip-filen: pakk ut mappen og start `YA-CONTEST.exe`. Med installasjonsprogrammet: følg sidene (italiensk, engelsk eller spansk); du kan velge et ikon på skrivebordet. Installasjonsprogrammet ber om administratorrettigheter, eller om å installere bare for deg.

**Windows-advarsel ved første installasjon.** YA-CONTEST for Windows har ikke den betalte digitale signaturen. Første gang kan Windows vise «Windows beskyttet PC-en din» med «ukjent utgiver». Last ned programmet bare fra den offisielle siden, `https://github.com/ic8tem/YA-CONTEST/releases`. Har du hentet det derfra, trykker du **Mer informasjon** og deretter **Kjør likevel**. For å være sikker på at filen er den som er publisert, åpner du ledeteksten i mappen der filen ligger, og skriver `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: tallet må være likt det som står ved siden av filnavnet i `SHA256SUMS.txt`, på samme side. Er det forskjellig, skal du ikke åpne filen, men laste den ned på nytt.

**Linux.** Pakk ut og start `./YA-CONTEST`. For radioen trengs pakken `libhamlib4`; for serieportene må brukeren din være med i gruppen `dialout`.

**macOS.** Pakk ut; appen er ikke signert, så systemet ber om bekreftelse første gang den åpnes. Hamlib installeres med Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Datamapper

Innstillinger, logger og databaser ligger ikke i programmappen, men i profilmappen:

| System | Profilmappe |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux og macOS | `~/.config/YA-CONTEST` |
| Bærbar versjon | `profilo` inne i programmappen |

I profilmappen:

| Fil eller mappe | Innhold |
|---|---|
| `impostazioni.json` | alle innstillinger |
| `impostazioni.buona.json` | kopi av innstillingene laget ved siste vellykkede oppstart: den brukes av seg selv hvis filen blir ødelagt |
| `impostazioni.illeggibile-DATA.json` | den ødelagte filen, lagt til side |
| `edi-scritti.json` | brukes til å gjenkjenne EDI-filer som er endret for hånd |
| `log` | loggene (`.yalog`) og dagens dekodede tekst (`decodifica_AAAAMMGG.txt`) |
| `dati` | databaser: Master.dta, MASTER.SCP, call history, CALL3, VHF-filer |
| `voce` | innspilte bokstaver og sifre for den sammensatte talen |
| `WAV` | filene med talemeldinger |
| `contest` | importerte testdefinisjoner (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | nedlastet cty.dat (har forrang foran programmets egen) |
| `regolamenti.json` | resultatet av siste kontroll av reglene |
| `eccezioni-nominativi.txt` | landene du selv har gitt kallesignaler («… è di…» (… er fra…), kapittel 5) |

**Bærbar versjon.** I pakken ligger filen `portable.txt.esempio`. Gi den nytt navn til `portable.txt`: fra da av ligger innstillinger og logger i mappen `profilo` ved siden av programmet, for eksempel på en minnepinne. Installasjonsprogrammet kopierer ikke `portable.txt`.

### Første oppstart

1. Første gang på hver PC åpnes **Bande di questa postazione** (Båndene på denne plassen): merk av dem du kan bruke herfra. Deretter åpnes **Verifica guidata** (Veiledet kontroll) ved en ny installasjon: ett trinn om gangen kontrollerer den kallesignal, radio, sending, lyd og resten (kapittel 15). Har du slått den av og kallesignalet mangler, åpnes vinduet **Stazione** (Stasjon): skriv kallesignal og lokator.
2. **File › Nuovo contest…** (Fil › Ny test…): velg testen (kapittel 4).
3. **Impostazioni › Radio, keyer e audio…** (Innstillinger › Radio, keyer og lyd…): tilkobling av radioen, PTT, CW, RTTY, lyd.
4. **Impostazioni › Rete…** (Innstillinger › Nettverk…): cluster, UDP, nettbasert poengsum.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Innstillinger › Databaser › Last ned oppdatert cty.dat og MASTER.SCP).
6. For telefoni: **Impostazioni › Macro e messaggi vocali…** (Innstillinger › Makroer og talemeldinger…).

### Oppdatere databasene

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** laster ned `cty.dat` fra country-files.com (AD1C) og `MASTER.SCP` fra supercheckpartial.com. Filene legges i profilen; programmet leser dem inn igjen med en gang, også under testen: land og poeng beregnes på nytt, og den åpne loggen blir som den er, med sin Angre. En melding i linjen nederst forteller hva som er oppdatert. Landene du selv har rettet («… è di…» (… er fra…)), beholdes.

**Programoppdateringer.** Ved hver oppstart (etter 15 sekunder) og deretter hver 6. time sjekker YA-CONTEST på GitHub om det finnes en nyere versjon. Som standard gjør det alt selv og **aldri under testen**: mens testen pågår, søker det ikke og laster ikke ned noe, det venter til den er slutt (**Controlla adesso** (Sjekk nå) virker alltid). Deretter laster det ned den nye versjonen i bakgrunnen, kontrollerer at filen er identisk med den publiserte (SHA-256 oppgitt av GitHub), varsler med en tekst nederst og installerer den **når du lukker programmet**; neste gang åpnes det allerede oppdatert. Hvis testen i den åpne loggen pågår, eller siste QSO er mindre enn en time gammel, installerer det ingenting og venter til neste lukking. Det samme gjelder hvis du holder på å slå av PC-en. Hvis en annen kopi av YA-CONTEST er åpen fra samme mappe, eller VHF-modulen som du selv har åpnet, venter oppdateringen til neste lukking: lukk i så fall modulen før programmet. Den som programmet har åpnet, lukkes av seg selv. Loggen, innstillingene og den portable profilen beholdes. De samme valgene finnes i **Impostazioni › Rete… › Aggiornamento automatico** (Innstillinger › Nettverk… › Automatisk oppdatering), med installasjonstypen og datoen for siste sjekk. Hvordan det oppdateres, avhenger av hvordan du installerte det:

| Installasjon | Hvordan det oppdateres |
|---|---|
| Windows med setup | Ved lukking starter den nye setupen stille (hvis du installerte for alle brukere, ber Windows om administratortillatelse). |
| Linux med .deb-pakke | Med apt, som resten av systemet: pakken legger selv til det signerte arkivet til YA-CONTEST, så oppdateringen kommer via **Programvareoppdatering** eller med `sudo apt update && sudo apt upgrade`. Systemets automatiske oppdateringer (unattended-upgrades) rører den ikke, slik at den ikke skiftes ut midt i en test. I tillegg gjør programmet det: det laster ned den nye pakken og installerer den ved lukking; systemet ber deg om passordet. Hvis apt allerede har oppdatert, spørres det ikke om noe. |
| Linux: `.rpm`, Arch, Slackware | Programmet laster ned den nye pakken og installerer den ved lukking; systemet ber deg om passordet. |
| Portabel mappe (zip for Windows, tar.gz for Linux, zip for macOS), `.AppImage`, `YA-CONTEST.app` | Ved lukking tar den nye versjonen plassen til den gamle: dine egne filer (profil, portable.txt, logger) røres ikke. Hvis noe går galt, kommer den forrige versjonen tilbake av seg selv. Med `.AppImage` og `YA-CONTEST.app` blir den gamle liggende ved siden av, med et navn som slutter på `.vecchio`, til den nye har åpnet seg: hvis den nye ikke starter, sletter du den og fjerner `.vecchio` fra navnet. Mappen må være skrivbar; hvis ikke åpnes release-siden. |

**Hvor lang tid det tar.** Utskiftingen av filene er vanligvis gjort på noen sekunder; på en treg eller travel PC kan den ta et par minutter. Dobbeltklikker du på YA-CONTEST i mellomtiden, åpnes det ikke med en gang: det venter til utskiftingen er ferdig og åpnes av seg selv, bare én gang.

**Hvis oppdateringen blir avbrutt** (strømbrudd, antivirus), med mappen eller med Windows-setupen, setter YA-CONTEST den forrige versjonen tilbake ved første oppstart, åpnes på nytt og sier ifra. Hvis programmet derimot ikke åpnes, finner du `RIPRISTINA-YA-CONTEST.cmd` i mappen (`ripristina-ya-contest.sh` på Linux og Mac): dobbeltklikk på den, så er den forrige versjonen tilbake. Filen finnes bare til den nye versjonen har åpnet seg som den skal. Med setupen setter Windows også selv den forrige versjonen tilbake, første gang du logger inn igjen; hvis du hadde installert for alle brukere, kan Windows be om administratortillatelse.

> ℹ Merk: hvis banen i Windows har en aksent (for eksempel brukeren «Nicolò»), ble ikke den automatiske oppdateringen installert til og med 0.9.9: last ned denne versjonen for hånd, de neste kommer av seg selv.

**Aiuto › Aggiornamenti del programma** (Hjelp › Programoppdateringer) har: **Controlla adesso** (Sjekk nå); **Installa ora l'aggiornamento scaricato (e riapri)** (Installer den nedlastede oppdateringen nå (og åpne igjen)); **Torna alla versione precedente…** (Gå tilbake til forrige versjon…); **Controllo automatico all'avvio e ogni 6 ore** (Automatisk sjekk ved oppstart og hver 6. time) ja/nei; **Scarica da solo e installa alla chiusura** (Last ned selv og installer ved lukking) ja/nei (med «nei» åpnes et vindu som spør: **Installa ora e riapri** (Installer nå og åpne igjen), **Alla chiusura** (Ved lukking), **Più tardi** (Senere), **Salta questa versione** (Hopp over denne versjonen)); **Anche le versioni di prova** (Også testversjoner) ja/nei (med «nei» kommer bare de offisielle versjonene).

**Gå tilbake til forrige versjon.** Hvis en ny versjon ikke passer deg, laster **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Hjelp › Programoppdateringer › Gå tilbake til forrige versjon…) ned den du hadde før, kontrollerer den og setter den tilbake; logg og innstillinger beholdes. Den forkastede versjonen installeres ikke av seg selv igjen: programmet venter på den neste. Det kreves internett, og du kan ikke gå lavere enn 0.9.5. Hvis du har åpnet logger med den nye versjonen, ta en kopi av dem først. Med Linux-pakkene laster programmet ned filen og gir deg kommandoen du skal skrive.

**Linux-pakker.** Det er systemet som ber om passordet (polkit, kommandoen `pkexec`), ikke YA-CONTEST. Hvis du avbryter, hvis passordet er feil eller systemet er opptatt, blir den forrige versjonen værende, og programmet sier det én gang; den versjonen foreslås ikke på nytt av seg selv. I **Impostazioni › Rete… › Aggiornamento automatico** (Innstillinger › Nettverk… › Automatisk oppdatering) finner du årsaken og kommandoen du kan gi for hånd; for å prøve igjen: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Hjelp › Programoppdateringer › Sjekk nå). Hvis `pkexec` mangler, lastes pakken ned, og du installerer den selv med den kommandoen. Der pakkene ikke kan installeres på denne måten (for eksempel Fedora Silverblue), åpnes release-siden.

> ℹ Merk: Med `.rpm`, Arch og Slackware begynner den automatiske oppdateringen med den versjonen som inneholder den: den installerer du for hånd, de neste kommer av seg selv. Installasjon av Linux-pakkene fra programmet er ennå ikke prøvd på virkelige systemer.

Slik installerer du på Linux med apt (bare én gang; deretter kommer oppdateringene av seg selv):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Eller last ned `ya-contest_<versione>_amd64.deb` fra release-siden og installer den med `sudo apt install ./ya-contest_<versione>_amd64.deb`: arkivet legges til av seg selv, den første gangen; fjerner du det senere, kommer det ikke tilbake. Kommandoene er `ya-contest` og `ya-contest-vhf`, og de to oppføringene ligger i programmenyen (Radioamatører). For å fjerne alt: `sudo apt purge ya-contest`.

**Medfølgende databaser.** Pakken inneholder allerede `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (VHF-lokatorer) og `vhfdb_eme_ghz.txt` (EME og GHz) i programmets mappe `data/db`: check partial, N+1 og lokatorene virker med en gang. `vhf.csv` og `MasterVHF.dta` kommer fra databasen for de europeiske VHF-testene i IARU Region 1. En fil med samme navn i profilens mappe `dati` erstatter den medfølgende. Ved første oppstart, og deretter hver 7. dag, laster programmet selv ned oppdaterte `cty.dat` og `MASTER.SCP` (i stillhet; bare hvis det er noe nytt, vises en melding). VHF-lokatorene fra IARU-roboten lastes ikke ned automatisk, fordi nettstedet ikke tillater det for programmer: den medfølgende kopien blir værende til du legger en ny i mappen `dati`. Hvis check partial ikke finner noen database, vises en advarsel med løsningen i panelet.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Innstillinger › Databaser › Åpne databasemappen…) åpner mappen `dati`. Du kan kopiere dit manuelt:

| Fil | Bruk |
|---|---|
| `*.dta` (Master.dta) | check partial; et navn med «VHF» gjelder som VHF-database |
| `*.scp` (MASTER.SCP) | check partial og N+1; RTTY-dekoder C bruker den til å rette kallesignaler |
| `*history*.txt` | call history: kallesignalets allerede kjente utveksling. Hvis navnet begynner med testens kode (f.eks. `CQWWCW_history.txt`), gjelder den bare for den testen |
| `CALL3*` | kallesignalenes lokatorer (VHF) |
| `*VHF*.csv` | kallesignalenes lokatorer (VHF) |
| `*EME*.txt` | EME-stasjonenes lokatorer |
| `groups.json`, `dxcc_matches_one_iota.json` | offisiell IOTA-liste: gruppens navn, kontroll av referansen, foreslått referanse (se nedenfor) |

Databasene leses inn ved oppstart, i bakgrunnen; **Impostazioni › Banche dati › Ricarica le banche dati** (Innstillinger › Databaser › Last databasene på nytt) leser dem inn igjen uten omstart.

**IOTA-liste.** De offisielle filene fra iota-world.org er for personlig, ikke-kommersiell bruk, så de er ikke med i pakken, og programmet laster dem ikke ned selv. Last dem ned selv fra siden **Downloads** på iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…** (Innstillinger › Databaser › IOTA-liste: Downloads-siden på iota-world.org…)): du trenger `groups.json` og `dxcc_matches_one_iota.json`. Legg dem i mappen `dati` (**Elenco IOTA: apri la cartella dove metterlo…** (IOTA-liste: åpne mappen den skal i…)) og last databasene på nytt. Mangler de, vises advarselen med løsningen én gang når du åpner en test med IOTA-feltet; programmet virker likevel, uten gruppenavn og uten kontroll av referansene.

## 3. Hovedvinduet

Ovenfra og ned:

| Område | Innhold |
|---|---|
| Menylinje | File, Modifica, Visualizza, Impostazioni, Aiuto (Fil, Rediger, Vis, Innstillinger, Hjelp); til høyre testens navn, kallesignal og UTC-klokke; ved siden av, når det trengs, pågående pause, tidene på båndet og nedtellingen til testens slutt (kapittel 5) |
| Radiostripe | frekvens, modusknapp, RUN/S&P, TUNE, radioens status; til høyre testens bånd blant dem på denne plassen |
| Panelområde | logg, mottatt tekst, QTC, check partial, poeng, cluster, kart |
| Innleggingslinje | kallesignal, utvekslingsfelt, tre informasjonslinjer og, når det trengs, advarslene og «Da finire»-QSO-ene (Uferdige); til høyre makroene F1–F12 i 3 rader × 4 kolonner |
| Statuslinje | QSO-er, poeng, multiplikatorer, QTC, ODX, rate; poengsum; forsterker; til høyre den sendte teksten og meldingene |

### Radiostripe

- **Frekvens** i kHz, lest fra radioen. Den blir rød, med teksten «CAT perso» (CAT falt ut), når radioen ikke svarer lenger (kapittel 10). Ved siden av kan det stå i rødt «PTT non rilasciato: controlla la radio» (PTT ikke sluppet: kontroller radioen) (kapittel 10). Med IC-9700, hvis SUB er valgt på radioen, vises **ascolto 432,200 ⇄** (lytter) på linjen under: logg, numre og rotor blir værende på MAIN, og et klikk bytter dem om. Med «?» til slutt vet programmet ennå ikke hvilken av de to mottakerne som har byttet bånd (kapittel 10).
- **Modusknapp**. Klikk: neste modus blant testens moduser; på HF er også RTTY med når testen ikke omfatter det (en melding minner om at QSO-ene gir 0 poeng). Høyreklikk: alle moduser (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). En modus som reglene ikke tillater, merkes med «non previsto dal regolamento: QSO a 0 punti» (ikke tillatt etter reglene: QSO gir 0 poeng): de QSO-ene gir ingen multiplikatorer, og stasjonen kan kjøres på nytt i riktig modus. En modus som bare ikke er tillatt på båndet i bruk, har «solo un avviso» (bare en advarsel) ved siden av: QSO-en logges likevel. FM og AM gjelder som SSB.
- **RUN / S&P**. Klikk: veksler mellom de to (også Alt+U). I RUN er knappen gul. På HF skifter den også av seg selv: F1 setter i RUN, og når du dreier VFO-en bort fra CQ-frekvensen, går den over til S&P. **Ctrl+Q** går tilbake til CQ-frekvensen og CQ-modusen, i RUN (kapittel 5).
- **TUNE**: bærebølge for avstemming (kapittel 10). Under avstemmingen skifter knappen farge og teller sekundene.
- **− 28 WPM +** (bare i CW, ved siden av TUNE): CW-hastigheten med musen, 1 WPM per klikk eller med musehjulet; PgUp / PgDn med 2.
- **Stasjonspanel** (valgfritt): en linje under stripen, bare hvis det finnes en rotor (kapittel 10, «Rotorer») eller en fjernradio med IP-TRX-CTRL.
- **Radioens status**: radioens navn og tilkoblingens status, split, RIT, keyer og CW-hastighet, rotorens asimut, eventuelle RTTY-feil.
- **Testens bånd** (til høyre, høyst 10), blant dem på denne plassen (kapittel 15). Båndet i bruk er uthevet; for kallesignalet du skriver, er de andre båndene farget: multiplikator, ny, dublett (gjennomstreket). Klikk på et bånd: QSY til sist brukte frekvens på det båndet i gjeldende modus, ellers til en typisk frekvens.

### Statuslinje

Til venstre: `QSO`, `Punti` (poeng), `Molt.` (multiplikatorer), `QTC`, `ODX` (VHF), `Rate` over de siste 10 QSO-ene; deretter poengsummen med store tall, forsterkerens status og, hvis den er på, støyreduksjonen `NR 1,2 %` (brukt CPU; klikk = på/av). Når avspillingen er slått på, finnes også **↺ 30 s** (kapittel 9). Til høyre: teksten fra siste sending (`TX: …` eller `▶ F1 …` i telefoni) og programmets meldinger, som forsvinner etter 8 sekunder.

### Automatisk oppsett

Med **Visualizza › Disposizione pannelli…** (Vis › Paneloppsett…) satt til «automatica» (automatisk, standard) avhenger oppsettet av vinduets bredde, delt på størrelsen valgt i Caratteri e dimensione (Skrifttyper og størrelse):

| Bredde | Oppsett |
|---|---|
| under 1200 px (kompakt) | til venstre bandmappet; så loggen, under den den mottatte teksten i digitale moduser; til høyre faner: Check, QTC, Punti, Mappa (Check, QTC, Poeng, Kart) |
| 1200–1700 px (middels) | til venstre bandmappet; logg, fast Check partial, faner (Mappa, QTC, Punti) |
| over 1700 px (bred) | til venstre bandmappet; i midten loggen med mottatt tekst og QTC side om side under; til høyre Check øverst og faner nederst (i VHF-tester med kartet: stort kart øverst til høyre, Check og Punti i faner under) |

I VHF-tester er kartet valgfritt: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Vis › Kart i VHF-tester: ja/nei — endre) (standard ja).

Mellom kolonnene er det en skillelinje du drar med musen for å gjøre kolonnene bredere eller smalere (band map, logg, check, poeng/kart); de valgte breddene beholdes, for hver layout.

Panelet **Testo ricevuto** (Mottatt tekst) vises bare i digitale moduser (RTTY, PSK, FT8, FT4) og i CW med dekoderen slått på. Panelet **QTC** vises bare i tester med QTC (WAE). I tester med lokatorer er kartet lokatorkartet. Lokatorkartet flyttes ved å dra det med musen; musehjulet endrer zoom (punktet under musen står stille); dobbeltklikk = sentrert på din lokator igjen. Et klikk på en prikk viser i 15 sekunder detaljene om QSO-en: kallesignal, tid, bånd, modus, sendt og mottatt utveksling, km, poeng og bonus. I kartets tittel: **Etichette** (Etiketter) (navn på rutene, når det er plass) og **Confini** (Grenser) (kystlinjer og landegrenser, også på sonekartene); valgene beholdes. Valget **Stati USA** (USA-stater) viser de 50 statene (Alaska og Hawaii i boksen nederst): grønne er de som er kjørt (ut fra mottatt utveksling), med tellingen nederst.

**Poenglinje.** Under radiolinjen, med store tall: QSO-er, poeng, multiplikatorer (hvis testen har dem), QTC-er og rate. I radiolinjen, ved siden av radioens status: i VHF-tester **ODX** (kallesignal og km), med poengsummen til høyre i linjen; på HF **poengsummen**. I loggen viser den siste kolonnen de nye multiplikatorene og, i tester med bonus (IAC: ny rute), bonusen som ble oppnådd med den QSO-en (f.eks. «bonus +500 JN61»).

**Modus eller bånd ikke tillatt.** Hvis reglene ikke vil ha modusen du bruker på det båndet, vises en innrammet linje med årsaken under feltene, for eksempel «⚠ 2 m FM: …». Det er bare en advarsel: QSO-en logges likevel. Der FM er tillatt fra 10 GHz og opp, kommer det ingen advarsel på de båndene. Slås av i **Tasto Invio** (Enter-tasten) (kapittel 15).

**Testens slutt.** De siste 15 minuttene står det «Fine fra 12 min» (Slutt om 12 min) ved siden av klokken, deretter «GARA FINITA» (TESTEN ER SLUTT). QSO-er kjørt etterpå blir stående i loggen med «(dopo la fine)» (etter slutten) og gir 0 poeng. Det skjer bare der testens dato og varighet er sikre; starten rettes i aktivitetstimene (Ctrl+O). Slås av i **Tasto Invio** (Enter-tasten) (kapittel 15).

**Logglinjer.** Høyreklikk på en loggrad åpner redigeringsvinduet for den QSO-en (OK lagrer, Avbryt lar den være som før; poengsummen beregnes på nytt fra bunnen i alle tilfeller). Høyreklikk på den tomme delen av loggen åpner en meny der du velger hvor mange rader som vises (alle, siste 5, 10, 15, 20), med valgene for den markerte QSO-en; **Ctrl+høyreklikk** på en rad åpner den for den QSO-en. Det samme gjør **Visualizza › Righe del log: … — cambia** (Vis › Logglinjer: … — endre), som veksler etter tur mellom valgene. Med et tall får loggen høyden av så mange linjer, og resten av plassen går til den mottatte teksten og fossefallet.

### Tilpasset oppsett i soner

I **Visualizza › Disposizione pannelli…** krysser du av for **Personalizzata** (Tilpasset) og velger en sone for hvert panel:

| Sone | Plassering |
|---|---|
| Sinistra (Venstre) | kolonne til venstre |
| Centro (Midten) | øvre del av midten |
| Centro in basso (Midten nederst) | nedre del av midten |
| Destra in alto (Høyre øverst) | kolonne til høyre, øverst |
| Destra in basso (Høyre nederst) | kolonne til høyre, nederst |
| Nascosto (Skjult) | panelet vises ikke |

| Panel | Standardsone |
|---|---|
| Log (Logg) | Centro |
| Testo RTTY/CW (RTTY/CW-tekst) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (Poeng) | Destra in basso |
| Cluster | Sinistra |
| Mappa (Kart) | Destra in basso |

Flere paneler i samme sone blir faner. En tom sone forsvinner; uten midte tar den siste kolonnen resten av plassen. Skillelinjene mellom sonene dras med musen, og målene huskes fra oppstart til oppstart. **Ripristina le zone di serie** (Gjenopprett standardsoner) setter tilbake tabellen ovenfor.

> ℹ Merk: Hvis du har satt QTC til «Nascosto», flytter Ctrl+Z i WAE den tilbake til standardsonen.

### Skrifttyper og størrelse

**Visualizza › Caratteri e dimensione…** (Vis › Skrifttyper og størrelse…):

| Felt | Hva det gjør |
|---|---|
| Interfaccia (Grensesnitt) | skrifttype for menyer, paneler, knapper og vinduer. Standard Inter (inkludert, gjennomstreket null); eller en systemskrifttype |
| Spaziatura fissa (Fast tegnbredde) | skrifttype for kallesignaler, utvekslingsfelt, logg, mottatt tekst. Standard Roboto Mono (inkludert, gjennomstreket null) |
| Dimensione (Størrelse) | 80, 90, 100, 110, 125, 140, 160 %: forstørrer eller forminsker hele vinduet, tekst inkludert |
| Anteprima (Forhåndsvisning) | en prøvelinje med skrifttypen med fast tegnbredde |

Grensesnittets skrifttype gjelder fullt ut fra neste oppstart; størrelse og fast tegnbredde med en gang (noen felt fra neste oppstart).

**Per del av vinduet.** Under de generelle feltene er det en tabell med én rad for hver del av vinduet: Logg, Bandmap og cluster, Check partial, Mottatt tekst (RTTY/CW), Poeng, QTC, Kart og Inntastingslinje (kallesignal, utvekslingsfelt og informasjonslinjene under; ikke tastene F1–F12). For hver velger du **skrifttype** («come il resto» (som resten) = den generelle) og **størrelse** i punkter, regnet for hovedteksten i delen (for eksempel kallesignalene i check partial eller kallesignalfeltet); «auto» = standardstørrelse, skrevet i parentes. Resten av delen (titler, overskrifter, felt) vokser eller krymper forholdsmessig, også kallesignalene som tegnes i bandmap og tekstene på kartet. Forhåndsvisningen viser valget; **Ripristina** (Tilbakestill) setter en rad tilbake til «come il resto / auto», **Ripristina tutte le sezioni** (Tilbakestill alle deler) setter alle tilbake. Valgene gjelder straks etter OK, uten omstart, og kommer i tillegg til den generelle Størrelse (%).

**Tema** (Tema) (menyen Visualizza › Tema (Vis › Tema)) velger ett av de seks temaene fra NBMODES-IC8TEM: **Chiaro** (Lyst), **Notte** (Natt), **Nero** (Svart), **Pastello azzurro** (Pastellblått), **Malva** (Lilla) og **Scia meteorica** (Meteorspor) (Notte, Nero og Scia meteorica er mørke), eller, etter skillelinjen, ett av de tre egne temaene til YA-CONTEST, alle mørke og laget for lange økter: **Arancione** (Oransje: varm brun bakgrunn, kontroller i oransje, varsler i gullgult), **Verde** (Grønn: mørkegrønn konsoll, multiplikatorer i andre serie i limegrønt) og **Rosso** (Rød: nesten svart bakgrunn med røde aksenter, lite blått lys: egnet for natten). I de tre temaene forblir statusfargene tydelige: nytt kallesignal i lyseblått (i Rosso i blekt gull), ny multiplikator i rødt, dublett i grått gjennomstreket. Prikken markerer temaet som er i bruk; byttet gjelder med en gang, uten omstart, også for band map, kart og dialogvinduer, og forblir lagret. Som standard er temaet Notte; den som brukte det gamle mørke temaet, får Notte, den som brukte det lyse, får Chiaro.

### Panelene

**Logg.** Kolonner: UTC, Banda, Modo, Nominativo (Bånd, Modus, Kallesignal; med «(dupe)» for dubletter), Inviato (Sendt), deretter ett mottatt felt per kolonne med testens etiketter, Pt (poeng) og Molt. (nye multiplikatorer; «×2», «×3» hvis QSO-en gir mer enn én). I kolonnen Banda markerer «⚠» en QSO kjørt mens CAT var falt ut; «(da completare)» (må fullføres) en QSO lagret med ufullstendig utveksling; «(dopo la fine)» (etter slutten) en QSO kjørt etter at testen var over, som gir 0 poeng; «(loc. non confermato)» (lok. ikke bekreftet) en lokator som programmet har foreslått og som aldri er hørt. Dobbeltklikk på en linje: rediger QSO-en. Høyreklikk på en linje: det samme. Del: sletter valgt QSO, etter et spørsmål. For de andre valgene, blant dem **Locatore confermato** (Lokator bekreftet) og **… è di…** (… er fra…: riktig land, kapittel 5), Ctrl+høyreklikk på linjen. Etter et klikk i loggen er det bare å skrive: bokstaver, sifre og Enter går tilbake til kallesignalfeltet.

**Check partial.** Fire grupper: kallesignaler fra MASTER.SCP/Master.dta som inneholder det du skriver (det identiske i farge), **N+1** (kallesignaler som skiller seg med ett tegn, sortert etter den typiske feilen for modusen), **Nel log** (I loggen: siste QSO-er med lignende kallesignaler; i grått de på gjeldende bånd), **Call history / locatore** (Call history / lokator). Klikk på et kallesignal: det settes inn i kallesignalfeltet.

**Multiplikatorer per bånd og per modus** (**Visualizza › Moltiplicatori per banda e per modo…** (Vis › Multiplikatorer per bånd og per modus…) eller **Ctrl+M**): et vindu med en tabell for hver type multiplikator (land, sone, IOTA, provins…); for hver kjørt verdi en hake i kolonnene for de bånd og moduser (CW, SSB, DIG) der du allerede har kjørt den, og nederst totalene. Der multiplikatoren teller per bånd **og** per modus, står modusenes bokstaver i båndets rute: **C** = CW, **S** = SSB, **R** = RTTY (**D** = digitale, hvis testen tillater mer enn én); tydelig = kjørt, svak = mangler. Holder du musen over, står det fullt ut. Bokstavene finnes også i ARI DX (C, S, R), der multiplikatoren likevel bare teller én gang per bånd. Det oppdaterer seg selv ved hver QSO; feltet **Cerca** (Søk) filtrerer (f.eks. DL, 14, EU-031). Under hver tabell står en oppsummering: hvor mange du har kjørt av hvor mange mulige, og listen over dem som mangler, når mengden er kjent (provinser, amerikanske delstater, seksjoner og testens andre lister; CQ-soner 1–40 og ITU-soner 1–90); i IOTA, med den offisielle listen lastet inn, antallet per kontinent (EU, AF, AS, NA, OC, SA, AN). For multiplikatorer som teller per bånd (for eksempel powiatene i SP DX RTTY, 380 forkortelser) finnes det også en linje per bånd, «20 m: lavorati 12 su 380, mancano 368» (20 m: 12 kjørt av 380, 368 mangler): et klikk åpner den med listen over dem som mangler på det båndet. På kartet viser valget **Isole IOTA** (IOTA-øyer) de kjørte gruppene i oransje over alle gruppene i listen.

**Rateforløp** (**Visualizza › Andamento del rate…** (Vis › Rateforløp…) eller **Ctrl+R**): et vindu som oppdaterer seg selv etter hver QSO (og hvert 30. sekund, fordi raten for de siste minuttene endrer seg også uten nye QSO-er). Dubletter teller ikke.

- Øverst ratene i QSO/time: **ultimi 10 QSO** (siste 10 QSO-er) og **ultimi 100 QSO** (siste 100 QSO-er) (som i statuslinjen: QSO-ene delt på tiden fra den eldste av dem til nå), **ultimi 60 minuti** (siste 60 minutter), **ultimi 10 minuti** (siste 10 minutter), og de **migliori 60 minuti** (beste 60 minutter) og **migliori 10 minuti** (beste 10 minutter) i testen med klokkeslettet da de sluttet.
- Den øverste grafen: QSO-ene i hver UTC-time, delt per **banda** (bånd), per **modo** (modus) eller i **run / S&P** (valget **Barre** (Søyler)). Faste farger som også kan skilles av den som ser farger dårlig; over åtte bånd eller moduser havner de siste i «altre» (andre). Når du holder musen over en time, vises detaljene: QSO-er, poeng, nye multiplikatorer, fordelingen per bånd/modus, run og S&P, de kumulative tallene og, om den finnes, den forrige loggen på samme time.
- Den nederste grafen, med samme tidsakse: kumulative **QSO** (QSO-er), **punti dei QSO** (QSO-poeng) eller **punteggio** (poengsum) (valget **Cumulato** (Kumulativ)). Den prikkede linjen fortsetter til slutten av testen med raten fra de siste 60 minuttene.
- **Confronta con** (Sammenlign med): en logg fra samme test (vanligvis fjorårets) fra loggmappen, eller **Altro file…** (Annen fil…); den vises stiplet, justert etter timer fra start, med kumulative QSO-er eller poeng. **Togli** (Fjern) skjuler den.
- Tabellene **Per banda** (Per bånd) og **Per modo** (Per modus): QSO-er, poeng, nye multiplikatorer, andel av totalen og QSO-er den siste timen.
- **Proiezione a fine contest** (Prognose for slutten av testen): start (hel time for første QSO) og slutt (fra varigheten i reglene, hvis definisjonen oppgir den), gjennomsnittlig og nåværende rate, hvor mange QSO-er ved slutten med nåværende og med gjennomsnittlig rate, og en anslått poengsum med multiplikatorene du har nå (i virkeligheten øker de fortsatt: det er et forsiktig anslag).
- **Obiettivo** (Mål): skriv et antall QSO-er eller poeng; vinduet sier hvor mange som mangler og hvilken rate som trengs til slutten, sammenlignet med den nåværende. Målet forblir lagret.

**Poengsum.** Tabell per bånd med QSO-er, poeng og en kolonne for hver type multiplikator, deretter totalene, poengsummen, formelen, (fra 50 MHz og opp) kolonnene **Media pt** (Snitt poeng) (poeng per QSO, med reglenes beregning) og **Media km** (Snitt km) (reelt gjennomsnitt av avstanden, uten multiplikatorer eller bonuspoeng), dublettene, raten over de siste 10 og 100 QSO-ene og varigheten.

**Bandmap og cluster.** Spotter på gjeldende bånd (som standard fra de siste 30 minuttene) på en klikkbar frekvenslinjal (kapittel 11).

**Kart.** Tre visninger, fra panelets nedtrekksmeny: **Locatori (VHF)** (Lokatorer), **Zone CQ** (CQ-soner), **Zone ITU** (ITU-soner). Startvisningen avhenger av testen.

- Lokatorer: kjørte ruter i grønt, sirkler på 250, 500, 750 og 1000 km, en linje for hver QSO (den lengste, ODX, i gult), rotorens sektor, den søkte stasjonen som en liten lilla firkant, ODX skrevet nederst. Lokatoren din må stå i Stazione (Stasjon).
- Soner: verdenskart med de kjørte sonene i grønt og sonen til gjeldende kallesignal i gult; nederst «zone lavorate: n/40» (kjørte soner: n/40, eller n/90).

## 4. Åpne en test og Cabrillo-hode

### Ny test

**File › Nuovo contest…** (Fil › Ny test…) åpner listen over tester. Skriv en del av navnet eller Cabrillo-koden i feltet **Cerca** (Søk). Det er en tabell med én linje per test: **Data** (Dato: neste gang den arrangeres), **Contest** (Test), **Cabrillo / titolo EDI** (Cabrillo / EDI-tittel: navnet som står i loggfilen), **Modi** (Moduser), **Bande** (Bånd), **Ore** (Timer). Et klikk på en kolonnetittel sorterer, et nytt klikk snur rekkefølgen; som standard er rekkefølgen etter dato, fra i dag og framover, og valget ditt beholdes. En dato med vanlig skrift er den som er offentliggjort; **≈** betyr beregnet ut fra testens regel (f.eks. «andre hele helg i mars») og må bekreftes; i kursiv står testene der bare måneden er kjent («giorno da fissare» (dag ikke fastsatt)), og nederst de der man bare kjenner en tidligere utgave. Holder du musen i ro over en linje, vises teksten i reglene. Til høyre velger du området (**Tutti** (Alle), **HF**, **VHF / UHF / SHF**) og datoene (**Tutte le date** (Alle datoer), **Solo date accertate** (Bare bekreftede datoer), **Prossimi 30 giorni** (Neste 30 dager)). Tester som er forbeholdt stasjoner i et annet land, eller der du ikke får poeng fra ditt land, vises **i grått** med årsaken ved siden av navnet (f.eks. «in classifica solo stazioni in Germania» (bare stasjoner i Tyskland på resultatlisten), «da fuori W/VE non si fanno punti» (utenfra W/VE får man ingen poeng)); landet kommer fra kallesignalet i **Stazione** (Stasjon). De kan fortsatt velges.

Ved oppstart åpner programmet siste test og siste logg på nytt. Hvis en test åpnes uten angitt logg, blir filen `CODICE_AAAA.yalog`. Hvis den loggen ikke finnes (minnepinne, nettverksdisk eller sky som ikke er klar ennå), stopper programmet og spør: **Riprova** (Prøv igjen), **Scegli il log** (Velg loggen) eller **Comincia un log nuovo** (Begynn på en ny logg). Begynner du på en ny logg, blir ikke den forrige glemt: når den dukker opp igjen, foreslår programmet den for deg.

**Tester med etapper eller kvelder.** Hvis etappen i den åpne loggen er over ved oppstart, og en annen i samme test pågår eller begynner innen 6 timer, åpner programmet selv en ny logg med de samme dataene og sier ifra. Den forrige loggen er urørt: du finner den i **File › Apri log…** (Fil › Åpne logg…). Det skjer ikke med en logg du selv har åpnet de siste 24 timene; i multi-operatør, eller hvis datoene ikke er sikre, kommer det bare en advarsel. Slås av i **Dati e categoria** (Data og klasse), punktet **Contest a tappe** (Tester med etapper).

**Grunndataene før du begynner.** Når testen er valgt med **Avanti** (Neste) eller dobbeltklikk, åpnes skjemaet med dataene som skal inn i Cabrillo- eller EDI-filen: kallesignal, lokator, soner, effekt, antenne, adresse, de som denne testen bruker i utvekslingen (provins, seksjon, IOTA, medlemsnummer), bånd og moduser, navn, e-post, klubb, operatører, klasse eller EDI-seksjon. Verdiene du sist brukte i den testen, er allerede fylt inn, eller ellers de generelle; **Rimetti i dati di Impostazioni › Stazione** (Gjenopprett dataene fra Innstillinger › Stasjon) går tilbake til de sistnevnte. Endrer du kallesignalet (f.eks. EA8/IC8XYZ), beregnes sonene på nytt. Navnet på filen som blir opprettet, står under lokatoren. **Apri il contest** (Åpne testen) oppretter loggen; med **Annulla** (Avbryt) forblir den forrige åpen. Rett etterpå åpnes **Controlla i messaggi** (Kontroller meldingene) (kapittel 6).

**File › Apri log…** (Fil › Åpne logg…) åpner en eksisterende `.yalog`-logg: test, kallesignal, lokator og klasse blir igjen de som den ble laget med, for de står i loggen.

Når du åpner en test:

- hvis gjeldende modus ikke er blant testens, byttes det til testens første modus;
- hvis båndet ikke hører til testen, byttes det til et av testens bånd;
- utvekslingsfeltene og loggens kolonner følger reglene;
- hodedata og klasse blir igjen de som er lagret for den testen.

### Loggfilen

`.yalog`-loggen er en tekstfil som det bare legges til i: hver innlegging, endring, sletting og QTC er en linje som skrives straks til disk. Den heter `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog` (test, kallesignal, lokator, dato, tid), for eksempel `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` («/» blir til «-»): to logger fra samme test, én hjemmefra og én portabel, kan skilles på navnet. Retter du kallesignal eller lokator mens loggen er åpen, endres også filnavnet (ikke ved multi-operatør). I første linje står loggens grunndata. Logger laget med tidligere versjoner beholder navnet sitt og får dataene første gang du åpner dem. Hvis PC-en slår seg av, mister du høyst QSO-en som pågår; en linje som er halvferdig etter et krasj, hoppes over ved ny innlesing. **File › Apri cartella dei log** (Fil › Åpne loggmappen) åpner mappen.

**Samme logg åpnet to ganger.** Hvis loggen allerede er åpen i en annen kopi av YA-CONTEST, på denne PC-en eller på en annen i nettverket, åpnes den her **skrivebeskyttet**, med en rød stripe øverst: du kan se på den og eksportere den, men ikke logge, rette eller slette. Slik gjentas ikke løpenumrene. For å skrive herfra lukker du den andre kopien og trykker **Rileggi il log** (Les loggen på nytt) i stripen. Innstillinger som endres fra en skrivebeskyttet kopi, lagres heller ikke. Med to kopier åpne på forskjellige logger lagrer hver av dem bare det du har endret der.

**Logg laget med en nyere versjon.** Fra og med 1.0 står det i hver logg hvilken versjon av YA-CONTEST den er laget med. Hvis du åpner en logg fra en nyere versjon, for eksempel på en annen PC som ikke er oppdatert, lager programmet først en kopi ved siden av loggen, `…_versione-1-2-0.copia-data-ora.yalog`, og sier deretter ifra i en gul stripe øverst med banen til kopien. Du kan arbeide med en gang: dataene som denne versjonen ikke kjenner, vises ikke, men når du retter en QSO eller en QTC, blir de stående i loggen. Det lages bare én kopi for hver logg og versjon. Hvis kopien mislykkes, sier stripen hvorfor, og loggen åpnes likevel. Varselet vises bare når loggformatet virkelig er endret, ikke ved hver versjon; det fjernes i **Impostazioni › Rete › Backup** (Innstillinger › Nettverk › Sikkerhetskopi), feltet **Log di una versione più nuova** (Logg fra en nyere versjon), men kopien lages uansett.

### Data og klasse for denne testen

**Impostazioni › Dati e categoria di questo contest…** (Innstillinger › Data og klasse for denne testen…) inneholder hodet for Cabrillo, EDI og nettbasert poengsum. Øverst, **Stazione in questo contest** (Stasjon i denne testen): kallesignal og lokator som bare brukes i denne testen (som standard de generelle fra **Impostazioni › Stazione** (Innstillinger › Stasjon); for eksempel et spesialkallesignal eller en portabel lokator). I radiolinjen, foran frekvensen, vises kallesignal og lokator for den åpne testen. Det er de samme dataene som i skjemaet som åpnes før en ny test, og de **hører til den åpne loggen**: å endre dem berører ikke de andre loggene. De som er like de generelle, følger **Impostazioni › Stazione** hvis du endrer dem der.

Hvis effekten er over grensen for den valgte klassen, sier vinduet det: «⚠ 1000 W superano il limite della categoria LOW (100 W): correggi la categoria o i watt, se è un errore.» (1000 W overskrider grensen for klassen LOW (100 W): rett klassen eller effekten hvis det er en feil.) Det er bare en advarsel. Hvis du endrer effekt, sone eller provins når det allerede finnes QSO-er, sier en annen advarsel hvor mange som fortsatt har den forrige utvekslingen: loggen endres ikke av seg selv.

| Felt | Hva det gjør |
|---|---|
| Nome, Email, Club (Navn, e-post, klubb) | loggens hode |
| Operatori (multi-op) (Operatører) | operatørenes kallesignaler |
| Operatore (Operatør) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (Assistanse) | NON-ASSISTED, ASSISTED (hvis du bruker cluster, RBN eller skimmer) |
| Banda (Bånd) | ALL eller ett enkelt bånd (også VHF/UHF/SHF, f.eks. 20M, 2M, 432) |
| Potenza (Effekt) | HIGH, LOW, QRP (grensene står i reglene) |
| Modo (Modus) | MIXED, CW, SSB, RTTY, DIGI, FM; i tester med bare én modus gjelder uansett testens |
| Trasmettitori (Sendere) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (Stasjon) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (Tid) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (bare hvis reglene har dem) |
| Progressivo (Løpenummer) | kan bare leses: felles, eller fra 001 på hvert bånd, etter testen og klassen |
| Controllo della categoria (Klassekontroll) | **Prima dell'invio controlla i QSO fuori dalla categoria** (Kontroller QSO-ene utenfor klassen før innsending): på som standard, gjelder for alle tester. Når den er på, er den oppgitte poengsummen i Cabrillo den for din klasse; når den er av, den for hele loggen (kapittel 14) |
| Promemoria d'invio (Påminnelse om innsending) | **All'avvio ricordami i log ancora da mandare** (Minn meg ved oppstart på logger som ennå ikke er sendt inn): på som standard, gjelder for alle tester (kapittel 14) |
| Contest a tappe (Tester med etapper) | **All'avvio apri un log nuovo se ne comincia un'altra** (Åpne en ny logg ved oppstart hvis en ny etappe begynner): på som standard, gjelder for alle tester med etapper eller kvelder |

Klassen brukes også ved multi-operatør til å velge sendereglene (kapittel 12). Med overlay **CLASSIC** (CQ WW og CQ WPX) beregner programmet også selv Classic-poengsummen, ved siden av den vanlige (kapittel 5, *Ore di attività e pause* (Aktivitetstimer og pauser)); uten ordet CLASSIC i klassen beregnes den ikke. Cabrillo-filen har klassen du har valgt. I IOTA beholdes ordet DXPEDITION hvis det allerede er lagret.

**Stasjonslogg.** **File › Log di stazione** (Fil › Stasjonslogg) åpner loggen til hverdags, utenom testene: én enkelt fil, `STATION_log.yalog`, som aldri tar slutt. Den har verken poengsum, multiplikatorer eller dubletter. Du legger inn kallesignal, rapporter, navn, QTH og notater; under feltene står det «Mai collegato» (Aldri kjørt) eller hvor mange ganger og når du allerede har kjørt den stasjonen.

**File › Copia questo contest nel log di stazione** (Fil › Kopier denne testen til stasjonsloggen) legger til QSO-ene fra den åpne testen og hopper over dem som allerede er der.

## 5. Legge inn QSO-er

### Kallesignalfeltet og utvekslingen

Skriv kallesignalet: alt blir automatisk store bokstaver. Fra 3 tegn vises tre linjer under feltene:

1. land, kontinent, CQ-sone, avstand i km og asimut;
2. **DOPPIO su questa banda** (DUBLETT på dette båndet, grått), eller **Nuovo moltiplicatore: …** (Ny multiplikator: …), eller **Nuovo · n punti** (Ny · n poeng). Kallesignalet farges som i N1MM: **grønt** hvis det er verdt minst to forskjellige multiplikatorer (f.eks. CQ-sone og land), **rødt** hvis det er verdt én, gjennomstreket hvis det er en dublett;
3. med QRZ.com aktivert: navn, sted, lokator, QSL-manager og LoTW (kapittel 13).

Utvekslingsfeltene endres etter testen og, hvis reglene sier det, etter kallesignalet (f.eks. W/VE eller DX). I inntastingslinjen kommer etter kallesignalet først det du sender: **RST tx** (kan endres, for eksempel i en blandet CW/SSB-QSO) og i fet skrift **nummeret** og de andre sendte dataene når testen krever dem; deretter det du mottar (**RST rx**, nummer, lokator, multiplikator). RST-feltet fylles ut automatisk med 599 (59 i telefoni) og følger skifte av modus: ved overgang fra CW til SSB blir 599 til 59 og omvendt (en rapport du selv har skrevet, som ikke er 59/599, blir stående). Programmet foreslår den allerede kjente utvekslingen i denne rekkefølgen: **loggen for denne testen** (den nyeste QSO-en med stasjonen), **call history** og, for CQ- og ITU-sonene, **cty.dat**. Hvis du retter sonen, beholdes din. For stasjoner som flytter seg (/M, /MM, /AM, /R), foreslås ikke posisjonen på nytt fra loggen. I IARU HF sender forbundenes stasjoner forkortelsen sin (DARC, R1…): feltet godtar den i stedet for ITU-sonen, og for DA0HQ og lignende foreslås ingen sone. En verdi som programmet foreslår (logg, call history, sone, IOTA, lokator), er **grå og kursiv** til du bekrefter den med mellomrom, Tab eller Enter i feltet, eller skriver den på nytt: slik skiller du det du hørte, fra det programmet venter. Loggingen stopper ikke; hvis du endrer kallesignalet, blir en ubekreftet verdi oppdatert eller fjernet.

**Flytte mellom feltene.** Mellomrom eller Tab: neste felt, gjennom alle: kallesignal, RST tx, RST rx, nummer, lokator. Shift+Tab: forrige felt. I de to rapportene er det andre sifferet allerede markert: med `2` blir 59 til 52. Vil du heller gå rett til nummeret, slår du på **Con Spazio: Salta i rapporti già scritti** (Med Mellomrom: Hopp over rapporter som allerede er skrevet) i **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Innstillinger › Radio, keyer og lyd… › Enter-tasten); Tab går alltid gjennom alle feltene.

**Endre rapporten.** Fra et hvilket som helst felt går **Alt+V** til den mottatte rapporten og **Alt+Shift+V** til den sendte, med det andre sifferet allerede markert; Enter, Mellomrom eller Tab fører deg tilbake dit du var. Bakerst i rapporten kan du skrive **s** (scatter), **a** (aurora) eller **m** (multipath): `59s`.

**Bytte stasjon.** Hvis du velger en annen stasjon (en spot, et kallesignal i den mottatte teksten eller i check partial), tømmes linjen og begynner på nytt; hvis du bare retter kallesignalet, blir utvekslingen som alt er skrevet, stående. En komplett QSO som ennå ikke er logget, går ikke tapt med et klikk: første gang vises «⚠ QSO con … completo ma non registrato» (QSO-en med … er komplett, men ikke logget), og du går videre bare hvis du gjentar den samme kommandoen innen 5 sekunder.

**Forkortede tall.** Med **Numeri abbreviati** (Forkortede tall) slått på (standard, kapittel 15) kan du i løpenummeret skrive N = 9, T eller O = 0, A = 1: «1TN» blir 109 mens du skriver. Loggen lagrer sifrene.

### Fri skriving: hele QSO-en på én linje

Hvis du helst vil skrive alt på én linje, som i TACLog, slår du på **Scrittura libera** (Fri skriving) i **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Innstillinger › Radio, keyer og lyd… › Enter-tasten) (av som standard). I kallesignalfeltet skriver du delene i hvilken som helst rekkefølge, atskilt med mellomrom: `IK1ABC JN45OM 59R 014`. Under ser du hvor hver av dem havner: de tvilsomme i oransje, de som ikke er forstått, i rødt.

- **Mellomrom** skiller delene; **Tab** legger dem i feltene og går dit; **Enter** legger hver del i sitt felt, og QSO-en fortsetter som vanlig.
- En del som ikke er forstått, blir stående på linjen, og QSO-en logges ikke, heller ikke med Ctrl+Enter. Skriv delen på nytt for å rette den.
- Hvis en del er tvilsom, trengs det et nytt trykk på Enter for å logge.

| Skriv | Betyr |
|---|---|
| `59R` | mottatt rapport 59 |
| `59SR`, `59AR`, `59MR` | mottatt rapport, via scatter, aurora eller multipath |
| `59SS`, `59AS`, `59MS` | sendt rapport, via scatter, aurora eller multipath |
| `59S` | mottatt rapport, via scatter; under 5 GHz er den tvilsom, for den kan bety «sendt» |
| `45` | nummeret; er det rapporten, skriver du `45R` |

### Enter: ESM eller CT/QARTest-stil

Det velges i **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Innstillinger › Radio, keyer og lyd… › Enter-tasten). Standard er ESM.

For å slå det av og på mens du kjører finnes knappen **ESM** ved siden av RUN: grønn = på. Med ESM på har F-knappene som sendes ved neste Enter en ramme. Det virker i CW, RTTY og tale.

**Fra RUN til S&P av seg selv** (bare HF; slås av med **Run/S&P automatico** (Automatisk Run/S&P), kapittel 15). F1 setter i RUN og husker CQ-frekvensen, én per bånd. Hvis du dreier VFO-en mer enn 300 Hz i CW og RTTY, eller 1 kHz i telefoni, går den over til S&P; split teller ikke. **Ctrl+Q**, eller et klikk på merket **CQ** i band map, går tilbake til CQ-frekvensen og CQ-modusen, i RUN. Hvis du skifter selv, med knappen eller med Alt+U, bestemmer du til du trykker F1 igjen. Hvis frekvensen endres, stopper den automatiske CQ-en.

**ESM (som N1MM)**, i RUN:

| Situasjon | Enter gjør |
|---|---|
| kallesignalfeltet tomt | F1 (CQ) |
| dublett | som de andre: ofte har den som kaller igjen, deg ikke i loggen sin. Med **Lavora i doppi in RUN** (Kjør dubletter i RUN) av (kapittel 15): tasten med «QSO B4» (som standard F7) |
| utveksling ufullstendig | F5 + F2 (hans kallesignal og utveksling) og fokus på neste felt |
| du har allerede svart det kallesignalet og markøren står på den fortsatt tomme utvekslingen | F8 (AGN): ber om gjentakelse |
| som over, men i en test med lokator mangler bare lokatoren, eller bare nummeret | «LOC?», eller tasten som har «NR?» i teksten eller etiketten (som standard F9): spør bare om det som mangler |
| utveksling fullstendig | F3 (TU) og logger QSO-en |
| komplett utveksling, men du har rettet kallesignalet etter svaret | F5 + F3 (riktig kallesignal og TU) og logger QSO-en |
| du har skrevet en annen stasjon over den forrige | F5 + F2 til den nye stasjonen; utvekslingen til den første slettes |

I S&P:

| Situasjon | Enter gjør |
|---|---|
| kallesignalfeltet tomt | ingenting |
| markøren på kallesignalet | F4 (mitt kallesignal), hver gang du trykker; markøren blir stående der |
| markøren i utvekslingen, fortsatt ufullstendig | F4 (mitt kallesignal) |
| markøren i utvekslingen, fullstendig (også bare foreslått) | F2 (utveksling) og logger |
| Ctrl+Enter med fullstendig utveksling | F2 (utveksling) og logger, fra et hvilket som helst felt |

Når stasjonen svarer deg, går du til utvekslingen med Mellomrom eller Tab. Etter et svar går det altså videre bare hvis du bestemmer det, og en utveksling som programmet har foreslått, logger ingenting av seg selv.

**VFO dreid i S&P** (bare HF). Hvis du flytter deg fra en stasjon som er skrevet, men ennå ikke kalt opp, fjernes kallesignalet fra feltet, så du ikke logger en stasjon på frekvensen til en annen. Den blir stående i band map, der den var, med et svakt merke «non chiamata» (ikke kalt opp). Hvis du allerede har skrevet utvekslingen, røres ingenting. Slås av med **Cambio di stazione in S&P** (Stasjonsskifte i S&P) (kapittel 15).

**Når QSO-en går i loggen.** QSO-en logges når meldingen som avslutter den, virkelig sendes. Hvis den ikke sendes (radio eller port frakoblet, PTT ikke klar, sending ikke tillatt, Esc før den begynner), forblir feltene utfylt, og det står «⚠ … non registrato, il messaggio non è partito» (… ikke logget, meldingen ble ikke sendt): trykk Enter igjen, eller **Ctrl+Enter** for å logge likevel. Med Esc når meldingen alt er på lufta, er QSO-en i loggen, og programmet sier det. Hvis det ikke er noe å sende, logges den med en gang.

I telefoni er F5 + F2 to talemeldinger etter hverandre, med PTT inne.

**LOC? og NR?** I telefoni, hvis meldingen ikke har noen WAV-fil eller ingen tast heter «NR?», sendes ingenting, og et varsel sier at du skal spørre med stemmen: «Manca il numero: chiedilo a voce» (Nummeret mangler: spør om det med stemmen). Vil du at programmet skal spørre, velger du en WAV-fil og skriver `NR?` i etiketten. I CW og RTTY sendes AGN hvis meldingen «LOC?» er tom eller ingen tast har «NR?». Vil du alltid ha AGN, slår du av **Manca un pezzo** (Noe mangler) (kapittel 15).

**CT/QARTest-stil**: Enter logger QSO-en når utvekslingen er fullstendig; Ins = hans kallesignal og utveksling; + (også den på talltastaturet) = F3 (TU) og logg. Hvis et felt mangler: «⚠ manca …: QSO non registrato» (… mangler: QSO ikke logget).

Tasten **Ins** sender «hans kallesignal + utveksling» også i ESM-modus.

**«NR?» etter logging.** Når kallesignalfeltet er tomt, gjentar F2, Ins og de andre meldingene med løpenummer utvekslingen fra den siste QSO-en du logget, med nummeret dens (ikke F1 og F3). I telefoni viser linjen nederst nummeret du skal gjenta med stemmen: «Ripeto 123 a …» (Gjentar 123 til …).

### Kallesignaler på vent (Alt+A)

Du er i RUN, og to kaller deg: skriv det første kallesignalet og trykk **Alt+A** (eller **Modifica › Metti in attesa il nominativo scritto** (Rediger › Sett det skrevne kallesignalet på vent)). Kallesignalet går til linjen «In attesa» (På vent), feltet blir ledig, og du kjører den andre. Når QSO-en er logget, går det første på vent **av seg selv til feltet**: ingenting sendes, du svarer selv med Enter. Det gjelder i CW, SSB og RTTY; i CW og RTTY kan du også bruke **Ctrl + klikk** på kallesignalet i den mottatte teksten.

- **Klikk** på et kallesignal på vent: til feltet med en gang; **høyreklikk**: fjernes. Fargene er de samme som i band map.
- Stasjoner som alt er kjørt, kommer med sammen med en advarsel; med **Lavora i doppi in RUN** (Kjør dubletter i RUN) av (kapittel 15) kommer de ikke med.
- Hvis du allerede har skrevet utvekslingen til den stasjonen, blir kallesignalet stående i feltet.
- Linjen tømmes hvis du bytter modus, hvis du flytter deg mer enn 1 kHz, eller hvis du går over til S&P.

**Én enkelt melding.** I RTTY, med noen på vent, sender Enter som avslutter QSO-en, én melding i stedet for F3, som også kaller opp den neste: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. I CW skjer det bare hvis du slår på **Nominativi in attesa in CW** (Kallesignaler på vent i CW) (kapittel 15): `DL1ABC TU NOW OK2XYZ 5NN 124`. I telefoni aldri.

**Halvferdige QSO-er på VHF.** Fra 50 MHz og opp, hvis du allerede har svart en stasjon eller tatt ned noe og signalet forsvinner, legger **Alt+A** den blant **Da finire**-QSO-ene (Uferdige), under feltene. I S&P går den alltid dit. Nummeret blir ledig igjen: hvis stasjonen kaller på nytt, får den et nytt.

- **Klikk** på et kallesignal: frekvens, modus og det du hadde tatt ned, kommer tilbake på plass, også delene som programmet ikke hadde forstått.
- **Høyreklikk**: **Gira l'antenna a …°** (Drei antennen til …°), i retningen fra den gangen, eller **Togli dall'elenco** (Fjern fra listen). Antennen dreier bare herfra.
- Seks av dem vises; resten ligger i **altri … ▾** (… til ▾).
- Listen beholdes også hvis du lukker programmet. Stasjonen går ut av den når du logger QSO-en på det båndet, også med rettet kallesignal; angrer du den loggingen, kommer den tilbake i listen, så lenge loggen er åpen. I gruppe i IAC ser hver operatør sine egne.

### Kontroller før logging

Før logging kontrollerer programmet feltene:

| Felt | Kontroll |
|---|---|
| Locatore (Lokator) | 6 tegn (eller 8; 4 der reglene tillater det), gyldig |
| Rute på 4 tegn | hvis testen krever ruten, gyldig (f.eks. JN61); krever den 6 tegn, logges QSO-en bare med Ctrl+Enter og gir 0 poeng til du fullfører den. På 50 MHz holder det med 4 for stasjoner utenfor Region 1 |
| Progressivo (Løpenummer) | bare sifre, høyst 5 |
| Zona CQ (CQ-sone) | 1–40 |
| Zona ITU (ITU-sone) | 1–90 (i IARU HF også forkortelsen for et forbund) |
| Felt med liste | verdien finnes i listen over tillatte verdier (provinser, stater, seksjoner…) |

I UBA-testene (UBA DX, PSK63, Spring, ON Contest) blokkerer ikke en **UBA-seksjon som ikke står i listen**: QSO-en logges slik den er skrevet, og under feltene vises «⚠ sezione … non in elenco — accettata come scritta» (seksjon … ikke i listen — godtatt som skrevet); QSO-en havner også blant QSO-ene som bør kontrolleres (File › Verifica del regolamento (Fil › Regelkontroll)). «XXX» (ikke-medlemmer) står i listen: ingen advarsel, men i UBA DX teller det ikke som multiplikator. Belgiske spesialkallesignaler (OR, OS, OQ, OP0…) teller som eget prefiks, beregnet som i WPX (OR50UBA → OR50, OS0S → OS0).

Det samme gjelder for stater, provinser og seksjoner i testene ARRL (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day og i QSO-partiene: en forkortelse utenfor listen logges slik den er skrevet, med advarselen, men **gir ikke multiplikator** før du retter den. Forkortelser som betegner samme sted, teller som én: PQ og QC, PEI og PE, NWT og NT, og nesten overalt NL og NF.

Hvis et felt ikke er i orden, logges ikke QSO-en: meldingen sier hva som er galt, og fokus går til feltet. **Ctrl+Enter** logger likevel.

Hvis **utvekslingen er ufullstendig**, åpner Ctrl+Enter vinduet «QSO incompleto» (Ufullstendig QSO): det sier hva som mangler, og at QSO-en slik gir 0 poeng. **Salvalo lo stesso (S)** (Lagre den likevel (S)) legger den i loggen med «(da completare)» (må fullføres), **Non salvarlo (N)** (Ikke lagre den (N)) lar den falle, Esc går tilbake til feltene. I **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Innstillinger › Radio, keyer og lyd… › Ufullstendig QSO) kan du velge **Salva e consuma il numero** (Lagre og bruk opp nummeret): da lagres den med en gang, uten spørsmål. Ingenting sendes i noen av de to tilfellene. En QSO som må fullføres, gjør ikke den gode QSO-en du kjører senere, til dublett; når du fullfører den, får den poengene igjen.

**Tvilsomt kallesignal.** Hvis kallesignalet ikke finnes i databasene, og det finnes et som ligner, vises «… non è nel database; forse …» (… finnes ikke i databasen; kanskje …) under feltene så snart du slutter å skrive (eller går ut av feltet). Det er bare en advarsel: den stopper ikke Enter.

**Ukjent land og portable.** Under feltene kan det også stå «paese sconosciuto: controlla il nominativo» (ukjent land: kontroller kallesignalet), når cty.dat ikke kjenner det igjen, og «già collegato come IK1ABC alle 12:34» (allerede kjørt som IK1ABC kl. 12:34), når stasjonen allerede står i loggen med eller uten /P, /QRP, /M eller /A. De slås av i **Tasto Invio** (Enter-tasten) (kapittel 15).

Deretter kommer de **myke advarslene**, som krever et nytt trykk på Enter:

- lokatoren avviker fra den kjente for det kallesignalet (utenom VHF-tester; for VHF se nedenfor);
- løpenummer mye høyere enn dem som er mottatt de siste to timene (krever minst 10 QSO-er);
- frekvens utenfor alle bånd («… kHz è fuori da ogni banda: nel log andrebbe nei …» (… kHz er utenfor alle bånd: i loggen ville den havne på …)).
- umulig rapport (f.eks. 95);
- halvferdig kallesignal (f.eks. «IK8?»);

- IOTA: referanse som ikke finnes i listen, som hører til et annet DXCC-land enn kallesignalet, eller som avviker fra den som er kjent for kallesignalet (fra loggen, call history, en klusterspot eller landet).

Ved første Enter vises advarselen (i gult, med «Invio di nuovo per registrare», Enter igjen for å logge); ved andre Enter logges QSO-en.

**VHF-tester: lokator som må bekreftes.** I tester med utveksling av lokator (fra 50 MHz og opp), hvis den mottatte lokatoren ikke stemmer med den fra forrige QSO med samme stasjon i denne loggen, fra call history eller fra databasene (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), vises et kort spørsmål før logging, for eksempel «JN61FW atteso (call history): registro JN61FX?» (JN61FW ventet (call history): logge JN61FX?). **Enter** = Ja, QSO-en logges med lokatoren som er skrevet; **Esc** = Nei, tilbake til lokatorfeltet for å rette den. Hvis stasjonen er kjent i flere ruter og den skrevne lokatoren er en av dem, spørres det ikke. Uvanlige avstander meldes ikke under trafikken, bare i regelkontrollen.

**Lokator og land.** Hvis det ikke er kjent noen stasjoner fra det landet i den ruten, vises for eksempel «JN41: qui non si conoscono stazioni DL» (JN41: her er det ikke kjent noen stasjoner fra DL) under feltene. Den stopper ikke Enter; i tester via Månen finnes den ikke.

**Lokator aldri hørt.** Hvis du logger med lokatoren fortsatt i grått, altså foreslått av programmet, blir QSO-en merket «(loc. non confermato)» (lok. ikke bekreftet). For å bekrefte den går du gjennom feltet med Mellomrom, Tab eller Enter før du logger; etterpå bruker du **Locatore confermato** (Lokator bekreftet) (Ctrl+høyreklikk på QSO-en) eller fjerner merket i **Modifica QSO** (Rediger QSO). Merket blir i loggen din: det kommer ikke med i filene som skal sendes inn.

### IOTA: gruppe og multiplikator i den andre modusen

I tester med IOTA-feltet (RSGB IOTA):

- når feltet har en referanse, vises **referanse · gruppenavn** på første linje under feltene (f.eks. «EU-017 · Eolie (Aeolian) Islands»); IOTA-listen må ligge i mappen `dati` (kapittel 2);
- når kallesignalet er skrevet, fylles det tomme IOTA-feltet ut av seg selv med den forventede referansen: først den fra testloggen, så call history, så den siste klusterspotten med referansen i kommentaren, til slutt DXCC-landet hvis det svarer til én enkelt IOTA-gruppe (f.eks. G = EU-005). Retter du den, blir din stående;
- i gult advarslene: referanse som ikke finnes, som hører til et annet DXCC-land, som avviker fra den forventede;
- i tester der samme multiplikator teller per bånd **og per modus** (IOTA: CW og SSB) vises for eksempel «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 kjørt i CW på 20 m, mangler i SSB) hvis referansen er kjørt i den ene modusen og ikke i den andre: da er det tid for å be om QSY til telefoni, eller å huske det når stasjonen går over til SSB.

### Kommandoer i kallesignalfeltet

Skriv og trykk Enter:

| Skriv | Hva som skjer |
|---|---|
| en frekvens i kHz (f.eks. `14025.3`) | QSY til den frekvensen |
| en frekvens under 1000 (f.eks. `025.3`) | QSY innenfor samme bånd: gjeldende MHz beholdes |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | bytte av modus |

### Dubletter, multiplikatorer og poengsum

Poengsummen beregnes automatisk på nytt ved hver QSO, endring eller sletting. Dubletter blir stående i loggen med «(dupe)» og teller null.

**/MM-stasjoner i CQ WW (CW, SSB og RTTY).** Maritime mobile har ikke noe land: de teller bare som sonemultiplikator, aldri som land, uten advarsler. Sonen er den du mottar (sonen til hjemmekallesignalet foreslås ikke og sammenlignes ikke med cty.dat); poengene telles ut fra kontinentet til den sonen (I2XYZ/MM i sone 15 er verdt 1 poeng for en italiener, ikke null som samme land). Soner som ligger over to kontinenter (20, 28, 40) og en /MM uten sone teller som annet kontinent. I WPX endrer ikke /MM prefikset. Det sendte løpenummeret er det høyeste allerede sendte + 1, så etter en sletting gjentas det ikke. Om det er felles eller starter på 001 på hvert bånd, bestemmer testens regler (IARU R1 VHF/UHF/µW og nesten alle VHF-tester med km: per bånd; Field Day di Ferragosto: felles). I noen tester avhenger det av **klassen**: i CQ WPX multi-two og multi-multi, i ARI DX og Russian DX multi-multi, i OK-OM DX multi-two og i Trans-Tasman multi-multi begynner det på 001 på hvert bånd, i de andre klassene er det felles. Valget står i **Impostazioni › Dati e categoria di questo contest** (Innstillinger › Data og klasse for denne testen), linjen «Progressivo» (Løpenummer).

### Rette loggen

| Handling | Slik |
|---|---|
| Redigere en QSO | dobbeltklikk på linjen, eller **Modifica › Modifica QSO selezionato (o l'ultimo)** (Rediger › Rediger valgt QSO (eller den siste)) |
| Slette en QSO | Del på linjen, eller **Modifica › Cancella QSO selezionato** (Rediger › Slett valgt QSO); programmet ber om bekreftelse |
| Angre siste endring | **Ctrl+Shift+Z**, eller **Modifica › Annulla ultima modifica al log** (Rediger › Angre siste endring i loggen) |
| Tømme innleggingslinjen | **Alt+W** |
| Gi et kallesignal riktig land | Ctrl+høyreklikk på QSO-en i loggen, **… è di…** (… er fra…) |

**Før du sletter** sier et vindu hvilken QSO det gjelder og hva du mister (multiplikatorer og poeng): **Cancella (C)** (Slett (C)), **Non contare, X-QSO (N)** (Ikke tell, X-QSO (N)), **Annulla (A)** (Avbryt (A)). Enter og Esc avbryter. Spørsmålet slås av i **Modifica › Chiedi prima di cancellare** (Rediger › Spør før sletting).

Vinduet **Modifica QSO** (Rediger QSO):

| Felt | Hva det gjør |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (UTC-tid) | tidspunkt for QSO-en |
| Frequenza (Frekvens) | i kHz (14025.0) eller i MHz (14.025); båndet beregnes på nytt fra frekvensen |
| Modo (Modus) | QSO-ens modus; ved overgang fra CW til SSB blir standardrapportene 599 til 59, og omvendt, også i den sendte utvekslingen |
| Nominativo (Kallesignal) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Mottatt: RST, Mottatt: Lokator, …) | ett felt for hvert element i testens utveksling (som de separate ADIF-feltene: RST_RCVD, SRX, GRIDSQUARE…); har QSO-en ekstra verdier, vises **Ricevuto: altro** (Mottatt: annet) |
| RST inviato (Sendt RST) | endrer du den uten å røre den sendte utvekslingen, oppdateres også utvekslingen (RST_SENT i ADIF) |
| Progressivo inviato (Sendt løpenummer) | hvis du endrer nummeret og ikke rører den sendte utvekslingen, oppdateres også utvekslingen |
| Scambio inviato (Sendt utveksling) | slik den vises i Cabrillo (f.eks. 599 015) |
| Trasmettitore (Sender) | bare i klassene med to signaler: hvem som kjørte QSO-en, TX1 eller TX2 (run eller mult); det er den siste kolonnen i Cabrillo |
| Registrato col CAT perso (Logget uten CAT) | bare i de QSO-ene: fjern merket etter at du har kontrollert bånd og frekvens |
| Locatore non confermato (Lokator ikke bekreftet) | bare i de QSO-ene: fjern merket hvis du virkelig har hørt den; endrer du lokatoren, fjernes det av seg selv |

Du redigerer en kopi: QSO-en i loggen endres først med OK. Hvis klokkeslettet, frekvensen eller løpenummeret ikke er gyldig, forblir vinduet åpent og sier hva som er galt; en umulig verdi (sone 82, en provins som ikke finnes) kan beholdes med **Salva lo stesso** (Lagre likevel). Angre gjelder for innlegginger, endringer og slettinger gjort siden loggen ble åpnet; en serie QTC-er som er lagret sammen, fjernes i én operasjon, og det samme gjelder en import. I multi-operatør angrer den bare det du har gjort på denne PC-en, og det når også de andre plassene. **Non contare (X-QSO)** (Ikke tell): avkryssingsboksen i redigeringsvinduet (høyreklikk på raden), eller punktet i menyen Modifica, beholder QSO-en i loggen med 0 poeng og uten multiplikatorer; raden viser «(non conta)», og i Cabrillo skrives den som `X-QSO:`, slik at motstasjonen ikke blir «ikke i loggen». Stasjonen kan kjøres på nytt. `X-QSO:`-linjer fra en importert Cabrillo teller heller ikke. I EDI-filer skrives den som en `ERROR`-linje: 0 poeng, men tiden og nummeret du sendte, blir stående.

**Dette kallesignalet er fra…** Hvis cty.dat gir en stasjon feil land (en ekspedisjon, et spesialkallesignal), høyreklikker du på spotten og velger **… è di…** (… er fra…), eller Ctrl+høyreklikker på QSO-en i loggen: søk etter landet og skriv CQ- og ITU-sone hvis det trengs. Det gjelder også med /P, /M og /QRP, for alle tester; poeng og multiplikatorer beregnes på nytt med en gang. Med **Togli l'eccezione** (Fjern unntaket) blir det igjen som i cty.dat.

### Aktivitetstimer og pauser (Ctrl+O)

Mange regler begrenser aktivitetstimene for enkeltoperatøren: CQ WPX 36 timer av 48, WAE 36 av 48, ARRL 10 m 36 av 48, Sweepstakes 24 av 30 (alle stasjoner), ARRL RTTY Roundup 24 av 30 med høyst to pauser, NAQP 10 av 12, IOTA 12 av 24 i 12-timersklassen, CQ WW og WPX «Classic» 24 av 48, VHF «6 timer» i høyst to perioder. CQ WW, ARRL DX og IARU HF har ingen begrensninger. **Visualizza › Ore di attività e pause** (Vis › Aktivitetstimer og pauser) (Ctrl+O) viser, for klassen valgt i *Dati e categoria di questo contest* (Data og klasse for denne testen):

- reglene: maksimale timer, minste pause, maksimalt antall pauser eller perioder, 10-minuttersregelen og båndbytter per time for multi, med kilden i reglene (grenser som ennå ikke er bekreftet, er merket som foreløpige);
- med store tall de brukte timene, de som gjenstår (grønt, oransje under 30 minutter, rødt når de er brukt opp), pausen som pågår og hvor mye pause du fortsatt må ta for å nå slutten;
- tidslinjen for testen: aktivitet i blått, gyldige pauser i grønt, for korte hull (som teller som aktivitet) i oransje, oppgitte pauser over linjen, «nå» i rødt;
- listen over strekkene uten QSO, med hvilke som gjelder som pause og hvilke som ikke gjør det;
- rådene: når timene tar slutt hvis du kjører uten stopp, hvor mange pauser som gjenstår, timene på døgnet med færrest QSO-er hittil (de beste til å stoppe).

**Hvordan de telles.** Slik loggsjekkerne gjør, er hvert minutt med minst én QSO (eller en QTC i WAE) aktivitet; en rekke minutter uten QSO er bare en gyldig pause hvis den når minstevarigheten, ellers teller den som aktivitet. La derfor ett minutt mer enn minimum gå mellom to QSO-er: for en pause på 60 minutter, etter en QSO kl. 12:00 den neste kl. 13:01 eller senere (12:00 → 13:00 gir bare 59 ledige minutter). Tiden før første QSO og etter den siste er pause; i Stew Perry teller også disse minuttene som aktivitet hvis hullet er kortere enn 30 minutter. I ARRL RTTY Roundup gjelder bare de to lengste pausene. Hvis du går over grensen, sier programmet fra hvilket klokkeslett og hvor mange QSO-er som risikerer ikke å telle (mange regler teller bare de første timene). Det er bare en advarsel, unntatt i VHF-klassene på 6 timer (nedenfor): du kan fortsette å logge, og de ekstra QSO-ene blir stående i loggen og i poengsummen (også i Sweepstakes, 24 timer av 30): loggsjekkeren avgjør.

**VHF-klasser på 6 timer** (Trofeo ARI 59 og 60, Marconi 59, IARU 6H og lignende). Tellingen begynner med den første QSO-en og kan ikke velges: den første pausen som er lang nok, gjelder, målt fra én QSO til den neste. Her blir QSO-er kjørt etter de 6 timene stående i loggen, men gir 0 poeng. I Marconi er de 6 timene sammenhengende, pauser medregnet. Der timene telles bånd for bånd (Trofeo ARI, Marconi, IARU 6H), teller også vinduet og advarslene hvert bånd for seg: vinduet viser båndet i bruk, eller båndet til den siste QSO-en, og skriver hvilket. I regelkontrollen står båndet foran linjen, f.eks. «2 m: …».

**Classic-poengsum.** Hvis klassen har overlay CLASSIC (CQ WW, CQ WPX), vises «Classic (prime 24 h di attività)» (Classic (de første 24 timene med aktivitet)) under poengsummen, med poengsummen for bare de første 24 timene med aktivitet, telt som ovenfor med pauser på minst 60 minutter: reglene sier at hvis loggen har flere, teller bare de første 24. Hvis du har gått over, sier linjen fra hvilket klokkeslett QSO-ene ikke teller for Classic; den vanlige poengsummen er fortsatt for hele loggen. Den samme linjen står i sammendraget og i regelkontrollen.

**FT4 Field Day, 12-timersklasser.** Velg 12-HOURS under «Tid»: programmet teller selv de 12 UTC-klokketimene med flest poeng, også når de ikke følger etter hverandre; ved siden av poengsummen står for eksempel «(12/20 h)».

**Oppgitte pauser.** «Inizio pausa» (Start pause) og «Fine pausa» (Slutt pause) markerer pausen du tar nå; «Aggiungi pausa…» (Legg til pause…) legger inn en for hånd (`gg/mm hh:mm - gg/mm hh:mm`, også bare `hh:mm - hh:mm`, med en merknad etter semikolonet). Programmet sier om den er gyldig, for kort, eller om det finnes en QSO inni den. Det er alltid minuttene uten QSO i loggen som teller: å oppgi pausen er for å følge den. Starten på testen utledes fra reglene og første QSO; med «Cambia inizio…» (Endre start…) velger du den selv. I tester med runder eller kvelder gjelder en start skrevet for hånd bare for sin egen runde, den på den dagen med nærmeste klokkeslett: de andre båndene og de andre kveldene beholder tidene sine. **Prøve-QSO-er.** Hvis det ved starttidspunktet er få QSO-er i loggen (høyst 30) fra de tre foregående timene, spør programmet om de skal arkiveres slik at du begynner på nytt fra 001; en full kopi av loggen blir liggende i loggmappen i en fil `.prova-….yalog`. Vinduet tar ikke fokus, så du kan skrive videre. Hvis reglene ikke oppgir tidspunktet, kommer spørsmålet først etter at du har valgt det med «Cambia inizio…».

**Pågående pause.** I tester med timegrense vises det etter 10 minutter uten QSO ved siden av klokken for eksempel «Pausa 0:42, valida alle 04:01» (Pause 0:42, gyldig kl. 04:01); når den gjelder, blir det til «già valida» (allerede gyldig). Hvis du begynner igjen i de siste 20 minuttene før den blir gyldig, og du trenger den pausen, sier programmet ifra, og kommandoen utføres ikke: gjenta den for å fortsette, Esc for å bli i pausen. Hvis du allerede holder på å kalle, spør det ikke om noe.

**Tidene på båndet.** Hvis klassen din har 10-minuttersregelen eller et maksimalt antall skifter per time, står det ved siden av klokken «20 m: libero alle 14:13» (20 m: ledig kl. 14:13) og «cambi 9/10» (skifter 9/10): det gjelder også enkeltoperatører (for eksempel i EUHFC, der også skifte av modus teller). I oransje er du på grensen, i rødt er en QSO nå i strid med reglene; hvis du skifter for tidlig, sier et varsel hvorfor. Med bare én PC blokkeres ikke sendingen; med flere plasser i nettverk gjør den det, unntatt mikrofonen (kapittel 12, **TX VIETATO** (TX forbudt)).

De to tellerne og advarslene deres slås av i vinduet for aktivitetstimer (Ctrl+O).

**CQ Bande Basse Italia, 160 m.** Reglene tillater maks. 10 minutter fra første QSO på 160, deretter 10 minutters pause; en QSO på et annet bånd avslutter økten. Ved siden av klokken står nedtellingen («160 m: til 18:42» eller «160 m: pause til 18:53»), med et varsel 2 minutter før slutt. En QSO i pausen kan loggføres, men programmet varsler; det sier også ifra hvis du går til 160 m før pausen er over. Mottatt MDXC-nummer skrives i det tredje feltet: det gir 10 poeng (20 for IQ og IY).

Når det gjenstår 30 og 10 minutter aktivitet, og når de er brukt opp, vises et varsel i linjen nederst (kan slås av i samme vindu).

**PC-en holdes våken.** Under testen, med loggen åpen, går ikke PC-en i hvilemodus, og skjermen forblir på; når testen er over, eller programmet er lukket, blir alt som før. Det er på som standard og slås av i dette vinduet. På Linux trengs `systemd-inhibit`, på Mac `caffeinate`, som vanligvis allerede finnes; på Linux og Mac er det ennå ikke prøvd.

**Klokke.** Ved oppstart og deretter hver time spør programmet en NTP-server om tiden (pool.ntp.org, deretter time.google.com) og varsler hvis PC-klokken går feil med mer enn 2 sekunder, og med hvor mye: synkroniser klokken i operativsystemet, helst før testen, fordi QSO-tidene kommer fra PC-en. PC-tiden endres ikke. Kontrollen slås av, eller kjøres på nytt med en gang, i vinduet for aktivitetstimer; uten nettverk eller med UDP-port 123 stengt sier programmet det én gang: sammenlign tiden for hånd.

### Regelkontroll og QSO-er som bør kontrolleres

**File › Verifica del regolamento** (Fil › Regelkontroll) kontrollerer loggen før innsending: klasse, effekt sendt i utvekslingen over klassens maksimum (ARRL DX utenfra W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Sendt effekt 1000 W, klasse LOW (maks 100 W))), QSO-er som ikke er tillatt eller er utenfor segmentet, aktivitetstimer og pauser, Classic-poengsum hvis oppgitt, 10-minuttersregelen og båndskifter (telt per sender, og også per modus der reglene sier det), løpenumre som ikke øker, hvor og når loggen skal sendes. Under står listen over **QSO da rivedere** (QSO-er som bør kontrolleres), én per linje med årsaken:

- kallesignal som ikke står i MASTER.SCP (for /P, /MM og lignende gjelder også hjemmekallesignalet): «unico, non in MASTER.SCP» (unikt, ikke i MASTER.SCP) hvis du har kjørt det bare én gang, ellers hvor mange ganger;
- uten MASTER.SCP lastet inn, alle unike kallesignaler;
- CQ- eller ITU-sone som avviker fra den ventede: fra call history, eller fra cty.dat i land med bare én sone (for USA, Canada, asiatisk Russland, Australia, Brasil og de andre landene med flere soner bare fra call history). /MM i CQ WW sammenlignes ikke.
- VHF-tester (ikke de via Månen): avstand over det sannsynlige maksimum for bånd og modus, «spesso un locatore copiato male» (ofte en feilavskrevet lokator). Maksimum i telefoni og CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 og 9 cm 1000, 6 og 3 cm 900, 24 GHz 600, millimeterbølger 400–200; med FT8/FT4 og meteorscatter (MSK144, JT6M, FSK441) litt mer (2 m: 2500 og 2400 km). 6 m (Es, F2) kontrolleres ikke.
- ARRL 160 m: ARRL/RAC-seksjon som ikke stemmer med kallesignalets område (f.eks. W1ABC som sender STX; KH6 = PAC, KL7 = AK, KP4 = PR eller VI, VE3 = ONE/ONN/ONS/GH). Under QSO-en vises den samme advarselen under feltene («— accettata come scritta» (godtatt som skrevet)), og QSO-en logges som den er: i USA kan man operere utenfor sitt eget område, portabel «W1ABC/5» gjelder for område 5.
- verdi godtatt utenfor listen (f.eks. «sezione QQQ non in elenco» (seksjon QQQ ikke i listen), eller en powiat i SP DX RTTY som ikke står i den offisielle listen);
- QSO logget mens CAT var falt ut: «controlla banda e frequenza» (kontroller bånd og frekvens);
- QSO kjørt i multi-operatør mens reglene forbød å sende: «controlla i cambi di banda» (kontroller båndskiftene) (kapittel 12);
- modus som testen ikke omfatter: 0 poeng;
- bånd, eller modus på det båndet, som reglene ikke tillater;
- QSO-er som må fullføres, med det som mangler, og QSO-er kjørt etter testens slutt;
- lokator som ikke er bekreftet, og lokator som ikke stemmer med landet;
- umulig rapport og ufullstendig kallesignal;
- ukjent land, og samme stasjon kjørt med og uten /P, /QRP, /M eller /A;
- sone, provins, seksjon, øy eller lokator som avviker fra det samme stasjon har sendt i de andre QSO-ene: «Sone 04, i de andre QSO-ene 05»;
- et kallesignal kjørt bare én gang og nesten likt et som er kjørt flere ganger: «ligner K5ZD, kjørt 3 ganger».

**ARRL 10 m, blandet utveksling.** W/VE og XE (også KH6 og KL7) sender delstat eller provins, DX sender løpenummer. Hvis en DX sender en forkortelse eller en W/VE/XE sender et tall, logges QSO-en som skrevet, med en advarsel under feltene («… — accettato come scritto» (godtatt som skrevet)) som ikke blokkerer; regelkontrollen sier hvor mange det er. QSO-en gir sine poeng; et tall i stedet for delstat gir ikke multiplikator, mens for en DX kommer multiplikatoren uansett fra kallesignalet.

**QTC i WAE.** Regelkontrollen og kontrollene av Cabrillo sier også om en QTC du har sendt, er forskjellig fra QSO-en slik den nå står i loggen («mandato «0648 DL1ABC 12», nel log adesso «0648 DL1ABD 12»» (sendt «0648 DL1ABC 12», i loggen nå «0648 DL1ABD 12»)), eller om den QSO-en ikke finnes lenger. I filen blir QTC-en stående slik den virkelig ble sendt.

**Dobbeltklikk** på en linje åpner **Modifica QSO** (Rediger QSO); etter OK oppdateres listen. De riktige kallesignalene blir som de er: listen er til for å kontrollere dem på nytt, den fjerner ingenting.

I WAE følger listen over **QTC da rivedere** (QTC-er som bør kontrolleres), én linje per serie: tid utenfor testperioden; kallesignal i en mottatt linje som ikke står i MASTER.SCP (hvis lastet inn); ufullstendig serie (færre linjer enn oppgitt i «n/m») eller linje uten tid, kallesignal eller nummer; nummerering av egne serier som hopper over, gjentas eller går bakover, og serie fra samme stasjon mottatt to ganger; mer enn 10 QTC-er med samme stasjon; QSO rapportert til stasjonen selv; QTC i en retning som ikke er tillatt (EU-EU, eller DX-DX i CW/SSB).

## 6. Makroer F1–F12

Tastene F1–F12 (eller knappene til høyre for innleggingslinjen) sender makroen for gjeldende modus: CW, RTTY (også PSK og de andre digitale modusene) eller talemeldingen i SSB, FM og AM. På knappen vises makroens etikett.

**Høyreklikk på en knapp**: et lite vindu åpnes med meldingen for den tasten, i modusen og serien i bruk; **Tutte le macro…** (Alle makroer…) åpner hele vinduet.

**Egne meldinger i S&P.** Hver tast kan ha sin egen melding for S&P, i CW, RTTY og telefoni. Det er valgfritt: er den tom, gjelder RUN-meldingen også i S&P, og som standard er alle tomme. For å skrive den går du over til S&P og høyreklikker på knappen: **Messaggio di RUN…** (RUN-melding…) åpner den for RUN, **Togli la versione S&P** (Fjern S&P-versjonen) går tilbake til den felles meldingen. Knapper med en S&P-melding står i *kursiv*. Hvis F1 i S&P har en melding uten «CQ» (for eksempel `QRL?`), setter den ikke i RUN. QTC-meldingene finnes i bare én serie.

### Standardmakroer

| Tast | CW | RTTY | SSB (etikett) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Utveksling) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (Mitt call) |
| F5 | `!` | `!` | Suo call (Hans call) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** er en melding uten tast: ESM sender den når bare lokatoren mangler. I CW og RTTY skrives den i **Controlla i messaggi** (Kontroller meldingene) (nedenfor) eller i meldingsvinduet, linjen **ESM: manca il locatore** (ESM: lokatoren mangler); i telefoni er det en WAV-fil, som velges der.

### Kontroller meldingene

Hver gang du begynner en ny test, åpnes **Controlla i messaggi** (Kontroller meldingene) etter grunndataene. Det er en fane for hver av testens moduser: til venstre hvordan hver melding er skrevet, til høyre hvordan den vil lyde på lufta, med et eksempelkallesignal. Her sendes ingenting.

- Problemene er merket med ⚠: CQ som er tom eller mangler kallesignalet ditt, tom eller manglende utveksling, kommando i krøllparentes som ikke gjenkjennes, WAV-fil som ikke finnes lenger.
- I CW og RTTY retter du teksten der; i telefoni spiller **▶** av filen, uten PTT.
- I tester med lokator er den siste linjen, **ESM**, meldingen «LOC?».
- **Vanno bene, comincia** (De er bra, begynn) (også Enter) lagrer; **Tutte le macro…** (Alle makroer…) åpner hele vinduet; **Chiudi senza cambiare** (Lukk uten å endre) lar alt være som det var.

### Variabler

| Variabel | Blir |
|---|---|
| `*` eller `{MYCALL}` | ditt kallesignal |
| `!` eller `{CALL}` | kallesignalet i feltet |
| `#` eller `{NR}` | løpenummeret som skal sendes (3 sifre) |
| `{EXCH}` | utvekslingen som skal sendes etter testen; rapporten er den i feltet **RST tx** |
| `{LOC}` | din lokator |
| `{WIPE}` | sender ikke: tømmer innleggingslinjen |
| `{SPOT}` | sender ikke: sender en spot av kallesignalet i feltet på gjeldende frekvens til clusteret |
| `{LOG}` | logger QSO-en etter meldingen, i CW, RTTY og tale. Med ufullstendig utveksling sender den ikke og varsler; med tomt kallesignalfelt sender den bare meldingen |
| `<` og `>` (bare CW) | hastighet +2 eller −2 WPM fra det punktet; ved slutten av meldingen går den tilbake til den du har valgt med PgUp / PgDn, også hvis du har endret den i mellomtiden |
| `{CR}` (bare RTTY) | linjeskift på det punktet |

I CW blir 599 alltid 5NN; i løpenummeret forkortes nuller og niere etter **Numeri tagliati in CW** (Forkortede tall i CW, kapittel 15). Soner og andre felt forblir alltid i sifre: i CQ WW sendes «5NN 15», også når QSO-ens løpenummer er det samme tallet som sonen. I ARRL DX utenfra W/VE sendes effekten nøyaktig slik du skriver den i *Potenza (W)* (Effekt (W)) i stasjonsdataene («5NN 100», «5NN 1000»): ingen automatisk 1K eller KW og ingen forkortede tall; foretrekker du «KW» eller «1TT», skriv dem i makroene.

Standardmakroene har ikke `{LOG}`: skal du bruke det, skriv det sist i hilsenmeldingen, for eksempel F3 = `TU * {LOG}`. Med ESM på logges QSO-en likevel bare én gang.

### Automatisk linjeskift i RTTY

I RTTY-delen av makrovinduet finnes **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Automatisk linjeskift — Linjeskift før og etter hver RTTY-makro (anbefalt)), slått på som standard. Hver makro begynner på en ny linje og slutter med et linjeskift, som i MMTTY og i testprogrammer: mottakeren ser hver overgang på en egen linje. Slått av sendes bare teksten fulgt av et mellomrom.

### Importere makroer fra N1MM

**File › Importa › Macro N1MM (.mc)…** (Fil › Importer › N1MM-makroer (.mc)…) leser én eller flere `.mc`-filer. Tastene F1–F12 fra begge deler, RUN og S&P, brukes; S&P-taster som er like RUN-tastene, kopieres ikke. Gruppen bestemmes slik: fil med WAV eller med «SSB» i navnet → talemeldinger; «Digi» eller «RTTY» i navnet, eller `{TX}` i teksten → RTTY; ellers CW. N1MMs variabler konverteres (`{SENTRST}` → 599, `#` → `{NR}`); de som YA-CONTEST ikke kjenner, fjernes.

## 7. CW

### Sending

Keyeren velges i **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Innstillinger › Radio, keyer og lyd › CW-nøkling):

| Valg | Slik sendes det |
|---|---|
| none | ingen keyer |
| winkeyer | WinKeyer på valgt port; hastighet, vekt og PTT-tider (for båndet i bruk) kommer fra YA-CONTEST |
| dtr / rts | DTR- eller RTS-linjen på en serieport (også den samme som CAT, med den interne broen) |
| audio | CW-tone til radioens lydinngang, som blir i USB/AM/FM; meldinger som trykkes etter hverandre, settes i kø |
| cat | CW-en genereres av radioen via CAT, hvis Hamlib tillater det |

Med DTR/RTS brukes ikke separat PTT hvis PTT bruker samme linje som keyeren.

**Hastighet.** PgUp / PgDn: ±2 WPM, med en gang også på keyeren (fra 10 til 60 WPM). Hastigheten lagres. I makroene endrer `<` og `>` den for en strekning; trykker du PgUp eller PgDn under den strekningen, blir forskjellen stående.

**CW via CAT.** YA-CONTESTs hastighet går også til radioens keyer, hvis den godtar kommandoen; ellers gjelder den som er innstilt på radioen. **Yaesu**-radioer (f.eks. FTDX10, FT-891) sender bare hele ord: det du skriver på CW-tastaturet, sendes ved mellomrommet eller etter en kort pause, og hvert ord venter til det forrige er ferdig. Icom, Kenwood og Elecraft tar også én bokstav om gangen. **CW-tastatur via CAT** (Innstillinger › Radio, keyer og lyd) velger: automatisk, bokstav for bokstav, hele ord. Hvis noe ikke virker, slå på **Detaljert loggfil**: filen `dettaglio.log` i diagnosemappen viser hva som er sendt, når og med hvilken feil.

**Vekt.** **Peso del CW** (CW-vekt): 50 = normal (strek = 3 prikker), høyere = tyngre tegn, fra 25 til 75. Gjelder for DTR/RTS, WinKeyer og audio.

**Esc** stopper sendingen med en gang, uansett hvor fokus er.

Den sendte teksten vises i rødt i panelet **Testo ricevuto** (Mottatt tekst), på en ny linje, **tegn for tegn mens den sendes** (med WinKeyer og med keyeren på DTR/RTS; med CW via CAT alt ved start), når panelet er synlig (CW med dekoderen slått på). Hvis du avbryter med **Esc**, ser du hvor langt den kom.

### CW-tastatur (Ctrl+K eller Alt+K)

Bare i CW. **Ctrl+K** eller **Alt+K** åpner det lille vinduet **Tastiera CW** (CW-tastatur):

- ved åpning slås PTT på (etter kontroll av multi-operatør og forsterker);
- hvert tegn du skriver, sendes med en gang (med CW via CAT på Yaesu hvert ord); sletting henter ikke tilbake det som allerede er sendt;
- **Enter**, eller **Ctrl+K** / **Alt+K** igjen, lukker vinduet etter siste tegn i køen og slipper PTT;
- **Esc** stopper sendingen med en gang og lukker, også mens det ventes på det siste ordet;
- den sendte teksten vises i rødt i Testo ricevuto mens den sendes.

I RTTY flytter **Ctrl+K** / **Alt+K** i stedet markøren til panelet for fri tekst (se kapitlet om RTTY).

Det kreves en konfigurert CW-keyer; i en annen modus sier programmet «Tastiera CW: passa prima in CW» (CW-tastatur: bytt først til CW).

### Mottak: dekoder og fossefall

Med **Decodificatore CW** (CW-dekoder) slått på (standard) viser panelet **Testo ricevuto** i CW-modus teksten som er dekodet fra radioens lydinngang, med det **vannrette fossefallet** over. Dekoderen kommer fra CWKey av IZ0JNY.

- Dekoderen låser seg på signalet innenfor CW-filteret som leses fra radioen (hvis radioen ikke oppgir det, brukes verdien i **Filtro CW della radio** (Radioens CW-filter), standard 500 Hz) rundt **Pitch CW** (CW-pitch, standard 600 Hz) og følger det.
- **DeepCW** (nevralt nettverk av e04, portert av IZ0JNY) kopierer svake signaler og signaler med QSB mye bedre, med omtrent 2 sekunders forsinkelse på teksten; hastighet og låsing kommer fortsatt fra den klassiske dekoderen. Den finnes ikke i pakken for Windows 7.
- Panelets statuslinje viser hastighet (med «~» så lenge den ikke er låst), dekodet frekvens, pitch, SNR og om DeepCW er aktiv.

**CW-fossefallet.** Tiden går fra venstre mot høyre (nåtiden til høyre), frekvensen er loddrett. Båndet med det dekodede signalet er uthevet, og under vises de dekodede bokstavene, på linje med tegnene.

| Mus | Virkning |
|---|---|
| klikk på et spor | med radioen tilkoblet flytter radioen seg til signalet, som havner på pitch (null svevning); uten radio flytter dekoderen seg til den frekvensen |
| høyreklikk på et spor | split: sendefrekvensen går til det klikkede signalet, mottaket blir der det er; høyreklikk på pitch-linjen = split av |
| rullehjul | synlige sekunder (fra 3 til 20): færre sekunder = ruller raskere og tegnene blir bredere |
| Ctrl + rullehjul | intensitet |
| Shift + rullehjul | hvitt for sterke signaler: ved 0 stopper skalaen ved grønt |

Nedtrekksmenyen i panelets tittel velger synlige sekunder: 3, 5, 8, 10, 15, 20 s (standard 10); valget huskes.

Den dekodede teksten viser ikke klokkeslett; med UTC-tider lagres den i filen `log/decodifica_AAAAMMGG.txt`.

**Kallesignaler fra dekoderen.** Programmet leser den dekodede teksten og henter ut kallesignalet også når det kommer «sammenklistret», slik det skjer med virkelige signaler: i «CQCQW3RJ W3R J W3RJ» skiller det ut CQ som henger fast foran, setter sammen de oppdelte bitene («W3R J» → W3RJ) og beholder formen som gjentas oftest. Et kallesignal gjelder hvis det har kommet to ganger eller etter CQ, TEST, DE eller QRZ; MASTER.SCP, call history og loggen bekrefter det (ett som databasene ikke kjenner, må både være gjentatt og komme etter CQ). Når det gjenkjennes, blir kallesignalet **grønt** i den mottatte teksten (klikk på «CQCQW3RJ» setter W3RJ i feltet), under feltet og øverst i check partial vises **«Dal decodificatore: W3RJ (CQ)»** (Fra dekoderen) (klikk = i feltet), og i band map oppstår en **SKM**-spot på frekvensen. I **S&P** går kallesignalet av seg selv inn i feltet hvis det er tomt (feltet **Nominativo dal decodificatore** (Kallesignal fra dekoderen), på som standard; aldri for en dublett); i **RUN** røres ikke feltet: ett klikk er nok. Etter en QSY på mer enn 150 Hz begynner det forfra.

**Lydskimmer (mottakerens passbånd).** Med feltet på (standard) går den samme lyden fra radioen også til en skimmer som dekoder **all CW innenfor filteret samtidig** (fra 200 til 3200 Hz tone, opptil 8 signaler, de sterkeste først, også bare 70 Hz fra hverandre), ikke bare den på pitchen. Kallesignaler som roper **CQ eller TEST** (f.eks. «CQ IZ0JNY», «TEST IZ0JNY») eller som gjentas, havner i band map som **SKM**-spotter (lyseblå rombe, «SKM nn wpm»), på den virkelige frekvensen: dial + (tone − pitch), snudd i CW-R. På HF kommer stasjoner som svarer en annen stasjon, ikke med; det endres i **Filtri › Skimmer: anche chi è in QSO** (Filtre › Skimmere: også de som er i QSO) (kapittel 11). For å se flere lønner det seg med bredt filter (2,4–3 kHz): det egne filteret for CW er som standard 600 Hz og kan gjøres bredere med Ctrl+Shift+F eller i innstillingene (kapittel 10); mens du sender, lytter ikke skimmeren, og ved hver QSY starter den på nytt. Statuslinjen i panelet viser hvor mange kanaler som er åpne og hvor mange spotter den har gitt. Den takler rene signaler godt fra ca. 5 dB over støyen i 500 Hz (ca. 10 dB i sin egen kanal på 31 Hz), også i 38 WPM; med QRM, kraftig QSB eller ujevn håndnøkling kan den miste eller feillese tegn, derfor gjelder bare det som gjentas eller følger etter CQ/TEST.

**Styrt dekoding med MASTER.SCP og call history.** Med feltet på (standard; Impostazioni › Radio, keyer e audio (Innstillinger › Radio, keyer og lyd), gjelder for CW og RTTY) sammenlignes kallesignalene fra dekoderen og skimmerne med dem man venter å høre: MASTER.SCP/Master.dta, call history, kallesignaler som allerede er i loggen, og dem i band map (de to siste veier tyngre). Sammenligningen tar hensyn til modusens typiske feil: i CW prikker og streker som byttes om, mistes eller kommer i tillegg (E↔T, S↔H, H↔5), en falsk E eller T foran eller bak, et tegn som deles eller to som smelter sammen (W → AT), et tegn som ikke gjenkjennes «*»; i RTTY tapt bytte mellom bokstaver og tall (DLQABC → DL1ABC) og feil bits i koden; i begge ord som henger sammen fordi mellomrommet er tapt («DL1ABCTEST»). Flere kopier av samme kallesignal med ulike feil legges sammen. Reglene: et lest kallesignal som allerede står i en liste, **endres ikke** uten mye sterkere bevis; et som har riktig form men ikke står i noen liste (en **ny stasjon**), blir som det er, med **«?»**, og rettes bare hvis kandidaten allerede er i loggen eller i band map; en tekst som ikke er et kallesignal («TDL1ABC», «W*WP»), rettes bare hvis kandidaten klart er den mest sannsynlige. **Den mottatte teksten skrives aldri om**: i panelet blir den dekodede teksten stående; forslaget «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» (Fra dekoderen: DL1ABC (CQ · lest TDL1ABC)) viser den leste teksten ved siden av; et **usikkert** kallesignal vises med **«?»** og svakere, og går i S&P av seg selv inn i feltet bare hvis det har kommet likt flere ganger uten rettelser (ny stasjon), aldri hvis det er en usikker rettelse; i band map vises en usikker SKM-spot i kursiv med «?» og «forse …» (kanskje …, det mest sannsynlige alternativet), en rettet spot viser «letto …» (lest …) i kommentaren. I RTTY blir kallesignaler som ropes etter CQ/TEST/DE/QRZ eller gjentas (også inni { }-ordene i Repeat Match), uthevet og foreslått som i CW, men feltet fylles ikke av seg selv. I tester som forbyr databaser (f.eks. WRTC) brukes bare kallesignalene i loggen. Målinger på testbenken (`YaBench calls`, syntetisk lyd med ekte kallesignaler fra MASTER.SCP, ett av fem tatt ut av listen som ny stasjon): riktige kallesignaler i CW fra 52 til 55 % (58 % med band map), i RTTY med DeepRTTY fra 66 til 68 % (73 % med band map; ved −12 dB fra 24 til 34 %, 48 % med band map), ingen riktige kallesignaler endret til feil og ingen nye stasjoner ødelagt; detaljer i tools/bench/README.md.

## 8. RTTY

### Sending

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Innstillinger › Radio, keyer og lyd › RTTY-sending):

| Valg | Slik sendes det |
|---|---|
| afsk | lydtoner (mark og space) til radioen, fra lydkortet, LAN-lyden eller TCI |
| fsk-dtr | FSK på DTR-linjen på en serieport |
| fsk-rts | FSK på RTS-linjen |
| fsk-uart | FSK fra en serieport på 45,45 baud |

**Tono mark** (Mark-tone, standard 2125 Hz; for eldre radioer kan 1275 brukes) og **Shift** (standard 170 Hz) gjelder for AFSK-sending og for mottak. De kan også endres i RTTY-kolonnen (nedenfor, «Mottak»). Hamlib oppgir ikke radioens mark-tone: i FSK skriver du her samme verdi som i radioens meny.

**FSK på DTR/RTS og delt port.** FSK-porten er den som er valgt i **Porta FSK** (FSK-port); hvis den er tom, PTT-porten via linje, ellers CW-porten på DTR/RTS (f.eks. et grensesnitt på COM2), ellers CAT-porten. Slik kan FSK, CW og PTT ligge på samme port. Hvis FSK er valgt, men linjen eller porten ikke er tilgjengelig, **sender ikke programmet** og sier fra: med radioen i RTTY ville AFSK-lyden bare gitt mark.

**Ritardo PTT → RTTY** (Forsinkelse PTT → RTTY, standard 150 ms): før første tegn. I AFSK sendes mark-tonen, i FSK holdes PTT inne på mark; mottakeren låser seg og mister ikke de første bokstavene. På et bånd med forforsterker i masten går ikke forsinkelsen under det valgte minimum (kapittel 10). I FSK sender radioen ut så snart PTT lukkes: der trengs en sequencer.

Den sendte teksten vises i rødt i panelet **Testo ricevuto** (Mottatt tekst), på en ny linje, **mens den sendes**: i FSK tegn for tegn slik keyeren sender det, i AFSK etter sendingens tider (PTT-forsinkelser, mark-tone, omtrent 165 ms per tegn på 45,45 baud). En AFSK-melding som startes mens en annen er på lufta, venter på tur. Med **Esc** stopper alt, også meldinger som venter, og ekkoet stopper der sendingen stoppet. I filen `decodifica_AAAAMMGG.txt` er det merket `[TX]`.

### Fri RTTY-tekst

Under den mottatte teksten finnes, bare i RTTY, et panel på 2–3 linjer for å skrive fri tekst, som sendevinduet i MMTTY (bare én på små skjermer):

| Tast | Hva den gjør |
|---|---|
| Enter, eller den røde knappen **TX** i panelet | sender den skrevne teksten (med linjeskift før og etter, hvis avkrysningsboksen for RTTY-makroene er slått på) og tømmer panelet |
| Shift+Enter | linjeskift i panelet, uten å sende |
| Esc | tømmer panelet |
| Ctrl+K, Alt+K | flytter i RTTY markøren til panelet |

**Send mens jeg skriver** (valgfritt, makrovinduet, delen RTTY): PTT sluttes ved første tegn, og bokstavene sendes med en gang, uten å vente på Enter. **Enter** (eller **TX**) lukker etter den siste, **Esc** stopper alt; etter 20 sekunder uten skriving avsluttes sendingen av seg selv. Sletting henter ikke tilbake det som allerede er sendt. I FSK sendes det hviletegn når du ikke skriver, slik at mottakeren holder seg låst; i AFSK sendes teksten i grupper, og i pausene er det ingen tone.

### Mottak

I RTTY viser panelet **Testo ricevuto** (Mottatt tekst) teksten fra IonoTTY-motoren av OK2ZAW til venstre, og til høyre en **kolonne** med spekteret og det **loddrette fossefallet**, **avstemmingskrysset**, RTTY-innstillingene og knappene for **avstemming av radioen** (under krysset, eller ved siden av hvis panelet er lavt). Statuslinjen står i tittelen.

| Kontroll | Hva den gjør |
|---|---|
| statuslinje | shift, midten av toneparet (med AFC-avviket), SNR, låst / søker, invertert, tone utelukket |
| decoder: C (DeepRTTY) / A / B | hvilken dekoder som vises; valget huskes fra oppstart til oppstart (standard C) |
| AFC | dekoderen følger midten av toneparet innenfor ±60 Hz (av: ±20 Hz). Standard på |
| ATC | utjevner de to tonene: selektiv fading (en tone som forsvinner) gjør ikke at tegn går tapt. Standard på |
| { } | Repeat Match på eller av. Standard på |
| mark / shift | toner i Hz: skriv dem inn og bekreft med Enter, eller bruk pil opp/ned og musehjulet (±5 Hz). Dekoder, fossefall, kryss og radioens filter følger dem |
| filter (f.eks. 250 Hz) | bredde lest fra radioen; klikk = smalt / bredt |
| Altre… (Flere…) | åpner Impostazioni › Radio, keyer e audio (Innstillinger › Radio, keyer og lyd) |

AFC, ATC, { }, mark og shift virker med en gang og lagres.

**Avstemmingskryss.** Som XY scope i MMTTY: mark tegner en vannrett ellipse (M), space en loddrett (S). Ved riktig avstemming står de to ellipsene rett og danner et kryss; hvis de heller og blir kortere, er signalet ikke riktig avstemt; hvis den ene forsvinner, er shiftet et annet eller den tonen mangler. Krysset bruker de innstilte tonene, ikke dem AFC følger, så du ser hvor mye som mangler.

**Avstemming av radioen.** For deg som bruker radioen på avstand og ikke har avstemmingsknotten foran deg: **−** og **+** flytter radioen 1 kHz, 100 Hz eller 10 Hz (hold knappen inne for å fortsette), musehjulet over panelet 10 Hz (med Shift 100 Hz); raden RIT flytter bare mottakingen 10 Hz, og et klikk på «RIT» nullstiller den. **Centra** (Sentrer) flytter radioen til det låste RTTY-signalet faller på de innstilte tonene. I alle moduser virker musehjulet også på frekvensen øverst: det er sifferet under musen som endres. Under sending flyttes ikke radioen. Hvis panelet er for lite, vises ikke knappene, og da har du fortsatt musehjulet på frekvensen.

### De tre dekoderne

| Dekoder | Hva den er |
|---|---|
| A | IonoTTY-dekoder med tonefilteret **raised cosine** (−6 dB = baud), som 2Tone |
| B | IonoTTY-dekoder med glidende sum, ATC og Bayesiansk timing; tåler flutter og fading bedre |
| C | **DeepRTTY**, nevralt nettverk av e04: klart best på 45,45 Bd og 170 Hz |

Dekoder C virker bare på 45,45 Bd med 170 Hz shift. Hvis den ikke kjører (annen shift), eller hvis en tone er utelukket, vises A når C er valgt. Hvis det finnes en MASTER.SCP, bruker dekoder C den til å rette kallesignaler. På PC-er uten AVX2 og med 1–2 prosessorer arbeider dekoder C i lett modus (teksten omtrent 4 s forsinket).

Målinger på testbenken (desember 2026, tegnfeil): med hvit støy gjør C ingen feil ned til −6 dB og 2 % feil ved −9 dB, mens A og B mister 4–14 % selv med sterkt signal. Det eneste tilfellet der A slår C, er et CW-signal 60 Hz ved siden av signalet. Raised cosine senker den gjennomsnittlige feilen for A fra 16,1 til 15,4 %; for B blir det verre, derfor finnes det bare i A.

### RTTY-fossefallet

Frekvens vannrett. Øverst spekteret (10 dB per rute), under det fossefallet med den nyeste linjen øverst. De oransje linjene er mark (heltrukket) og space (stiplet), med et bånd på ±0,8 baud; de grønne trekantene viser hvor AFC faktisk følger signalet (når den er låst og SNR er minst 6 dB). Under musen viser to stiplede linjer hvor mark og space havner ved klikk, og frekvensen i Hz. Nede til høyre: AFC, SNR, REV hvis signalet er invertert, bredde.

**Bredde.** Med lydkort eller LAN-lyd er vinduet **600 Hz rundt toneparet** (rullehjul: 600, 500, 350 Hz): radioen har allerede filtrert, RTTY-filtrene er smale. I RTTY brukes SDR-en i dag bare til skimmeren (kapittel 10), ikke til dette fossefallet.

| Mus | Virkning |
|---|---|
| klikk midt mellom de to sporene | avstemming: mark og space flyttes rundt det klikkede punktet |
| klikk på en tone (mark eller space) | **utelukker** den (demping som i 2Tone), nyttig ved QRM på én tone: det dekodes på den andre |
| klikk igjen på den utelukkede tonen, eller i midten av toneparet | tonen tas i bruk igjen: igjen på begge |
| høyreklikk | HAM-toner: tilbake til mark og shift fra innstillingene |
| rullehjul | bredde (opp = smalere) |
| Ctrl + rullehjul | lysstyrke |
| Shift + rullehjul | kontrast |

Bredde, lysstyrke og kontrast lagres. Den utelukkede tonen vises grålagt med «✕» på etiketten; dempingen gjelder for dekoderne A og B.

### Repeat Match

Idé fra 2Tone (G3YYD). I en test gjentas kallesignaler og utvekslinger («IC8TEM IC8TEM», «599 123 123»). Når et ord kommer igjen, kombineres kopiene: med A og B **bit for bit** (bitenes LLR), med C **tegn for tegn** (nettverkets konfidens). Det kombinerte ordet vises **mellom { }**, i lyseblått, på slutten av det viste ordet, hvis det avviker fra dem som nettopp er mottatt. Ord på minst 3 tegn teller, søkt blant de siste 12.

### Klikkbar tekst, sifre og bokstaver

| Mus på teksten | Virkning |
|---|---|
| klikk på et ord | til kallesignalfeltet |
| Ctrl + klikk på et kallesignal | på vent: kjøres etter pågående QSO (se nedenfor) |
| Shift + klikk | hele utvekslingen i linjen (se nedenfor); hvis linjen ikke har noen utveksling, ordet til et utvekslingsfelt |
| klikk på et tall, på en lokator på 6 tegn, eller på et ord som bare består av bokstavene Q…P; med kallesignalet allerede skrevet, også på en forkortelse uten sifre (KR, MA) | hele utvekslingen i linjen, som Shift + klikk |
| dra | merker; klikket bruker merkingen |
| høyreklikk på et ord | bokstaver ↔ sifre (f.eks. «TOO» → «599», «QPQ» → «101»); igjen: tilbake som mottatt |

Ord som er konvertert med høyreklikk, vises i oransje.

**Tømme teksten.** I CW åpner **høyreklikk** på den mottatte teksten, og i RTTY høyreklikk utenfor ordene, menyen **Tøm teksten**.

**Kallesignaler på vent.** Mens du kjører en stasjon, setter **Ctrl + klikk** på et annet kallesignal det på vent; i RTTY står linjen over friteksten. Hvordan det virker, står i kapittel 5, «Kallesignaler på vent (Alt+A)».

**Utveksling fra hele linjen.** Et klikk på utvekslingen fyller alle feltene på en gang, og gjentatte verdier tas bare én gang: «599 123 123» → 599 og 123; «599 KR KR» → 599 og KR; «599 05 MA 05 MA» → 599, 05 og MA. Kallesignaler, TU, DE, BK og de andre tjenesteordene hoppes over. Hvis gjentakelsene ikke stemmer («599 123 128»), går den mest sannsynlige verdien inn i feltet (den som står i listen, deretter den som gjentas oftest, deretter den som ligger nærmest løpenummeret som allerede er mottatt fra samme stasjon), og under feltene vises **«scambio incerto: Nr 123/128 — controlla»** (usikker utveksling: Nr 123/128 — kontroller), til du endrer feltene. Gjelder i alle RTTY-tester og i de andre digitale modusene.

**Tapte sifre (FIGS tapt).** I RTTY kan et tall komme fram som bokstaver: de ti bokstavene på øverste rad (Q W E R T Y U I O P) er sifrene 1…0. En verdi som sendes til et numerisk felt (RST, løpenummer, sone…), konverteres automatisk, men bare hvis resultatet er rimelig for det feltet (RST 5x9, CQ-sone 1–40…). I alfabetiske felt og i kallesignalet endres ingenting. Verdien havner i det første tomme utvekslingsfeltet (eller med 599/59), og RST hoppes over.

### QTC i WAE i RTTY

Med en QTC-økt åpen (Ctrl+Z) i mottak fyller linjene i den mottatte teksten selv ut tabellen, både med mellomrom (`0000 IC8TEM 999`), med bindestreker (`0000-IC8TEM-999`) og med skråstreker; hodet `QTC 43/8` fyller ut serien.

Linjene finnes av et lite **nevralt nettverk** som kjører på PC-en, uten Internett: det kjenner igjen tid, kallesignal og nummer også når et tegn er ødelagt eller det er annen tekst rundt. Linjene det er sikkert på, blir grønne, de andre **gule**: se på teksten, og bekreft så med **OK** eller be om **AGN**. Kommer den samme linjen to ganger med forskjeller, forblir den gul til de to kopiene stemmer overens.

> ⚠ Advarsel: Med mange mottaksfeil kan også en grønn linje være feil: et tegn som er endret til et annet mulig (DL5JS → DL6JS), synes ikke i teksten. Er du i tvil, be om AGN. Nettverket er trent på RTTY-tekst laget på datamaskin, ikke på opptak fra lufta.

## 9. SSB, talemeldinger og QTC

### Talemeldinger som WavPTT

I SSB, FM og AM spiller tastene F1–F12 av hver sin WAV-fil, med PTT inne. En tast som trykkes under sending, settes **i kø**: 50 ms pause, og PTT blir holdt inne. **Esc** avbryter og tømmer køen.

I **Impostazioni › Macro e messaggi vocali…** (Innstillinger › Makroer og talemeldinger…), delen Fonia (Telefoni):

| Felt | Hva det gjør |
|---|---|
| Volume (Volum) | logaritmisk: 0 = stillhet, 1 ≈ filen slik den er (standard), 50 ≈ ×32, 100 = ×1000; topper over maksimum begrenses |
| Filtro (Filter) | ingen, 300–2700 Hz (standard), 500–2400 Hz, 500–2100 Hz: Butterworth-båndpassfilter av 4. orden, etter kompressoren |
| Compressore (Kompressor) | Spento (Av), 3 (standard) … 13 dB: 2:1, de sterkeste toppene senkes med så mange dB, deretter like mange dB gjenvunnet forsterkning |
| Ritardo PTT → voce (ms) (Forsinkelse PTT → tale) | ventetid mellom at PTT slås på og meldingens start, 0–300 (standard 100) |

For hver tast en linje **SSB F1…F12**:

| Element | Hva det gjør |
|---|---|
| Etichetta (Etikett) | teksten på knappen |
| Testo (Tekst) | huskelapp om hva meldingen sier |
| File WAV (WAV-fil) | filen; med **…** velger du den, og den kopieres til profilens mappe `WAV` |
| ▶ | prøvelytting på standard lydkort, uten PTT, med valgt volum, filter og kompressor |
| ■ | stopper lyttingen |
| composta (sammensatt) | etter filen sies kallesignalet bokstav for bokstav |
| logg | tasten logger også QSO-en, som `{LOG}`; gjelder også uten WAV-fil, hvis du sier hilsenen selv |

**Sammensatt tale.** Legg i profilens mappe `voce` (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**, Innstillinger › Makroer og talemeldinger… › Sammensatt tale › Åpne mappen) ett opptak per bokstav og siffer: `a.wav` … `z.wav`, `0.wav` … `9.wav`, og `stroke.wav` for skråstreken «/». En melding merket «composta» sier kallesignalet i feltet med disse opptakene.

> ℹ Merk: På Linux og macOS skiller filnavn mellom store og små bokstaver: bruk små bokstaver (`a.wav`).

**TCI.** Med **Audio e PTT via TCI** (Lyd og PTT via TCI, kapittel 10) går meldingene til SunSDR/ExpertSDR-radioen via TCI, PTT inkludert, i stedet for fra lydkortet.

F-knappen viser nede til høyre `▶ Fn etikett` under sending. Hvis filen mangler, sier programmet fra.

### QSO-opptaker

I **Innstillinger › Radio, keyer og lyd… › Lyd** lagrer **QSO-opptaker** et stykke lyd for hver QSO: som standard fra 10 sekunder før til 15 sekunder etter loggingen. Den er av til du slår den på. Den tar lyden fra inngangen valgt i samme del, eller fra nettverket for nettverksradioer.

WAV-filene ligger i en mappe ved siden av loggen, omtrent 0,4 MB per QSO. Over maksimal plass (som standard 2 GB per logg) slettes de eldste. For å lytte igjen: Ctrl+høyreklikk på QSO-en i loggen, **▶ Lytt til denne QSO-en igjen**. Avspillingen går til PC-ens hodetelefoner, aldri til radioen, og stopper hvis du sender; hvis den ikke starter, velger du **Uscita per l'ascolto** (Utgang for lytting) (nedenfor).

### Avspilling av de siste 30 sekundene

Fikk du ikke med deg kallesignalet eller nummeret? Med **Riascolto degli ultimi 30 secondi** (Avspilling av de siste 30 sekundene) slått på i **Impostazioni › Radio, keyer e audio… › Audio** (Innstillinger › Radio, keyer og lyd… › Lyd) (av som standard) lar **Alt+Y** deg høre på nytt det du nettopp mottok; trykker du igjen, stopper det. **Alt+Shift+Y** lagrer det i en fil. Det samme gjør merket **↺ 30 s** i linjen nederst: klikk for å lytte igjen, høyreklikk for å lagre.

- Lyden ligger bare i minnet til du lagrer den. Filene, `ascolto_…wav` med dato, tid, kallesignal, bånd og modus, går til lydmappen ved siden av loggen og slettes ikke av seg selv.
- Dine egne sendinger er ikke med. Hvis du sender, stopper avspillingen.
- Den høres fra **Uscita per l'ascolto** (Utgang for lytting), altså i PC-ens hodetelefoner: velg den i den samme delen **Audio** (Lyd). Avspillingen starter ikke hvis denne utgangen og **Uscita (verso la radio)** (Utgang (til radioen)) begge står på «predefinito» (standard), hvis de er det samme lydkortet eller har samme navn, eller hvis det valgte lydkortet ikke finnes lenger. Meldingen «Riascolto fermo: …» (Avspillingen er stoppet: …) sier hvorfor. Det gjelder også for opptakene av QSO-ene.
- Med IF på 12 kHz kommer det ingen lyd fra lydkortet som kan spilles av.

### Støyreduksjon ved mottak (RNNoise)

> **VIKTIG — du lytter via PC-en, ikke via radioen.** Den rensede lyden kommer **bare fra hodetelefonene eller høyttalerne som er koblet til PC-en** (utgangen valgt i **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Innstillinger › Radio, keyer og lyd › Lyd › Utgang for lytting)). Høyttaleren og hodetelefonkontakten **på radioen** gir fortsatt den opprinnelige lyden, med all støyen: programmet kan ikke endre det. Skru ned volumet på radioen (eller flytt hodetelefonene til PC-en), ellers hører du begge lydene samtidig, forskjøvet med noen titalls millisekunder. Første gang du slår den på, minner programmet om dette med et varsel.

I SSB, AM og FM kan programmet rense mottakslyden med **RNNoise**, et lite nevralt nettverk som fjerner støy fra tale (Xiph.Org, BSD-lisens). Det er en testfunksjon, **av som standard**.

Veien er: lyden fra radioen (den samme **Ingresso (dalla radio)** (Inngang (fra radioen)) som dekoderne, eller radioens nettverkslyd med **Audio dalla rete** (Lyd fra nettverket)) → 48 kHz → RNNoise i biter på 10 ms → blanding med originalen → PC-ens **Uscita per l'ascolto** (Utgang for lytting).

| Felt (Impostazioni › Radio, keyer e audio › Audio) | Standard | Hva det gjør |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Støyreduksjon i SSB (nevralt nettverk RNNoise)) | av | slår på renset lytting i PC-ens hodetelefoner |
| Uscita per l'ascolto (cuffie del PC) (Utgang for lytting (PC-ens hodetelefoner)) | standard | PC-ens lydkort eller hodetelefoner; **ikke** lydkortet som er koblet til radioen (det brukes til sending). For avspillingen må den velges, ikke stå på standard |
| Miscela (% di audio ripulito) (Blanding (% renset lyd)) | 70 | 100 = bare renset lyd; 70 = 70 % renset og 30 % original; 0 = bare original |
| Riserva audio (ms) (Lydbuffer (ms)) | 30 | margin mellom inngang og utgang: høyere = færre hull, men mer forsinkelse (med radioens nettverkslyd minst 60) |

**Ctrl+Shift+N** (eller et klikk på `NR` i linjen nederst, eller **Visualizza › Riduzione del rumore in SSB** (Vis › Støyreduksjon i SSB)) slår den på og av.

**Bare i telefoni.** I CW, RTTY og de digitale modusene går lyden **uendret** gjennom: nettverket tar faste toner for støy og fjerner dem (i testene fra 0 til −50 dB avhengig av nivået, altså uforutsigbart). PC-ens hodetelefoner fortsetter uansett å spille.

> ℹ Merk: Inngangskortet forblir åpent også for CW- og RTTY-dekoderne: Windows og macOS tillater det alltid; på Linux trengs PulseAudio eller PipeWire (eller ALSA-enheten «default» med dsnoop), ellers klarer en av dem ikke å åpne det, og programmet sier fra.

**Hva du kan vente** (målinger med syntetisk tale filtrert 300–2700 Hz og sus i samme bånd):

| Signal/støy | Blanding 70 % | Blanding 100 % |
|---|---|---|
| 20 dB | sus mellom ordene −9 dB, tale uendret | sus −16 dB, tale uendret, noen artefakter |
| 10 dB | sus −10 dB, tale −2 dB, forståelighet uendret | sus −26 dB, tale −2 dB, forståelighet litt lavere |
| 5 dB | sus −10 dB, tale −4 dB | tale −6 dB: deler av ord går tapt |
| 0 dB | ingen fordel | fjerner også talen (−14 dB) |

I praksis: med **sterke og middels** signaler er lyttingen mye mer avslappende (suset mellom ordene forsvinner); med signaler **på grensen** senker du blandingen eller slår den av, fordi nettverket kan fjerne også svak tale. Derfor er standardblandingen 70 %.

**Forsinkelse og CPU.** Omtrent 60–70 ms fra inngang til hodetelefoner (10 ms lydkort, 20 ms nettverket, bufferen, 10 ms utgang). RNNoise bruker omtrent 1–2 % av én kjerne (0,12 ms per 10 ms lyd på en Xeon på 2,3 GHz) og mindre enn 1 MB minne. I linjen nederst viser `NR 1,2 %` brukt CPU; holder du musen over, ser du forsinkelse, topp, sannsynlighet for tale og hull i lyden (også i diagnosefilen ved feil).

**Hvorfor modellen fra 2018.** Den nyeste modellen av RNNoise (2025) fjerner SSB-tale når bassen under 250–300 Hz er kuttet, slik ethvert SSB-filter gjør (−20 dB også på ren tale); den fra 2018 (RNNoise 0.1.1) lar den være intakt. Detaljer i `native/rnnoise/README.md`.

### QTC (WAE)

I WAE-tester åpnes **QTC-økten** med **Ctrl+Z**; så lenge den er lukket, vises ikke panelet. Hvert Ctrl+Z går videre til neste tilstand: **mottak**, **sending**, lukket. Retninger som reglene ikke tillater, hoppes over: i CW og SSB har en europeer bare mottak, og stasjoner utenfor Europa bare sending. For musen finnes de to knappene **Ricevi QTC** (Motta QTC) og **Trasmetti QTC** (Send QTC) ved siden av feltene, bare i WAE-tester; den aktive er grønn, og et nytt klikk lukker økten.

Stasjonen du mottar fra, eller sender til, er den i feltet **Nominativo** (Kallesignal) nederst til venstre.

**Serien.** `QTC 43/8` betyr: serie nummer 43, med 8 QTC-er. Det første tallet teller seriene fra 1 og oppover og gis av den som sender; det har ingenting med løpenumrene til QSO-ene å gjøre. Ved sending setter programmet det, ved mottak skriver du det (eller programmet leser det fra RTTY-teksten).

**Fargene.** Hvert felt er rødt hvis noe mangler, gult hvis det ikke stemmer eller må kontrolleres, og **grønt når opplysningen er plausibel**: tid mellom 0000 og 2359, plausibelt kallesignal, nummer på 1 til 4 sifre. Grønt betyr «skrevet på en mulig måte», ikke «tatt riktig ned»: et femtall som er oppfattet som 6, forblir grønt. Ved mottak forblir et kallesignal som verken er i MASTER.SCP eller i loggen, gult; er det riktig, lagres linjen likevel.

**Mottak**

| Knapp | Hva den gjør |
|---|---|
| Pronto (Klar) | sier at du er klar til å motta (`QRV`) |
| Intest. AGN (Hode AGN) | ber om hodet på nytt, altså serie og antall QTC-er |
| AGN 1 … AGN 10 | ber om den linjen på nytt; når den kommer, erstatter den den forrige |
| AGN mancanti (AGN manglende) | ber om alle manglende eller gule linjer samtidig; med numrene til venstre velger du selv hvilke |
| Tutto AGN (Alt AGN) | ber om hele serien på nytt |
| Roger | bekrefter linjen; i CW og SSB går det av seg selv med Enter på nummeret |
| OK | i RTTY: den gule linjen er bra som den er |
| Salva (Lagre) | legger QTC-ene i loggen og lukker |

I **CW** og **SSB** skriver du linjen som dikteres, og trykker **Enter** på nummeret: roger sendes (i CW bare `R`), og markøren går til neste linje. I SSB sier du roger selv, eller lar en WAV-fil som du velger med høyreklikk på knappen, si det. I **RTTY** fylles linjene ut av seg selv fra den mottatte teksten (se RTTY-kapittelet).

**Sending.** Når økten åpnes, er linjene allerede klare med de eldste QSO-ene som ennå ikke er overført: høyst 10 per stasjon, aldri QSO-ene med stasjonen selv. En QSO som allerede er sendt som QTC, sendes ikke på nytt, selv om du senere retter kallesignalet, tiden eller nummeret; i logger laget med gamle versjoner og i importerte logger kan en rettelse få den tilbake blant dem som skal sendes: kontroller der.

| Knapp | Hva den gjør |
|---|---|
| Pronto? (Klar?) | spør om motstasjonen er klar (`QRV QTC?`, i RTTY `R U QRV BK`) |
| Manda intest. (Send hode) | sender eller gjentar hodet |
| Manda 1 … Manda 10 (Send 1 … Send 10) | sender eller gjentar den linjen; ✓ = allerede sendt |
| Manda tutto (Send alt) | bare RTTY: hodet, alle linjene og forespørselen om bekreftelse |
| Manda scelte (Send valgte) | gjentar linjene som er valgt med numrene til venstre |
| Prepara dal log (Forbered fra loggen) | setter sammen serien på nytt |
| Salva (Lagre) | legger QTC-ene i loggen |

I CW og SSB tar man én linje om gangen: Enter sender linjen og går til den neste, og du venter på roger. I SSB leser du opp selv; har du WAV-filene med bokstaver og sifre, gjør programmet det.

I RTTY sendes hver QTC **på sin egen linje**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Lagre mottatte QTC-er.** Når du trykker «Salva» (Lagre), lukker panelet eller går til en annen stasjon, ser programmet på serien:

- hvis den er **fullstendig og leselig** (like mange linjer som hodet sier, ingenting i gult), logges den av seg selv;
- hvis **noe mangler**, spør det, for eksempel «Ricevute 5 righe su 10 da W1AW: salvarle o cancellarle?» (5 linjer av 10 mottatt fra W1AW: lagre eller slette dem?), med årsakene: **Salva** (Lagre) beholder de fullstendige linjene, **Cancella** (Slett) kaster dem, **Continua a copiare** (Fortsett å ta inn) (også Enter og Esc) går tilbake til serien.

Linjene hører alltid til stasjonen som sender dem: retter du kallesignalet til stasjonen, følger de med; skriver du en annen stasjon, må de først gjøres ferdige. Hvis programmet lukkes mens serien er åpen, går ikke linjene tapt: når du åpner igjen, står det «… righe QTC di … non ancora salvate: Ctrl+Z per riprenderle» (… QTC-linjer fra … er ikke lagret ennå: Ctrl+Z for å fortsette med dem).

QTC-ene kommer i loggen, og poengsummen øker, først når de er lagret: 1 poeng per QTC, til begge. Ved sending kontrollerer «Salva» kallesignal, serie, tider, numre og grensen på 10 per stasjon. En retning som reglene ikke tillater, meldes, men forbys ikke. I Cabrillo kommer de ut som `QTC:`-linjer.

Tekstene for roger, AGN, klar og avslutning endres med høyreklikk på den tilhørende knappen.

**QTC-er i loggen.** Hver QTC har sin egen linje i loggen, i tidsrekkefølge og i en annen farge: i kolonnen Modo (Modus) står «RQTC» (mottatt) eller «SQTC» (sendt), som i N1MM, i Nominativo (Kallesignal) stasjonen du utvekslet den med, i utvekslingskolonnene serien, tiden, kallesignalet og nummeret, og til slutt «QTC ricevuto» (QTC mottatt) eller «QTC mandato» (QTC sendt). Dobbeltklikk eller høyreklikk for å rette den, Del for å slette den (ber om bekreftelse); Ctrl+Shift+Z angrer, og fjerner i én operasjon en serie som er lagret sammen.

**QTC-vindu (Alt+Q).** Åpner et eget vindu for kallesignalet i feltet eller, hvis det er tomt, for siste QSO. Som europeer åpnes det i **Ricezione** (Mottak): serien har allerede antall mulige linjer (f.eks. «/10», eller «/3» hvis du allerede har mottatt 7), og markøren står på serienummeret, som avsenderen oppgir; linjer over grensen på 10 QTC per stasjon er deaktivert. I CW og SSB skriver du linjene som dikteres (Enter på nummeret = neste linje); i RTTY klikker du på linjene i den mottatte teksten eller limer dem inn i feltet «Riga» (Linje). **Ctrl+Enter** logger serien; når vinduet lukkes, gjelder de samme reglene som for panelet. Utenfor Europa (eller når du velger «Invio» (Sending)) forbereder vinduet neste serie fra **køen** av QSO-er som ennå ikke er overført: høyst 10, aldri stasjonens egne QSO-er, innenfor de QTC-ene som gjenstår med den, med serienummeret etter det sist sendte; **Trasmetti serie** (Send serie) sender den (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Merk som overført) logger den og forbereder den neste.

**Påminnelse.** Etter en QSO med en stasjon som fortsatt kan gi deg QTC-er, vises «QTC? 3 ancora possibili con W1AW» (QTC? 3 til mulig med W1AW); **Shift+Alt+Q** sender «QTC?» i CW eller RTTY (i telefoni spør du muntlig). Når du skriver et kallesignal, sier linjen under feltene «QTC: 7 ricevuti, 3 ancora possibili» (QTC: 7 mottatt, 3 til mulig).

**Retning for QTC.** CW og SSB: bare fra ikke-europeere til europeere. RTTY: DARC-reglene (§12) sier «Only QTC traffic must be performed between different continents», altså mellom stasjoner på forskjellige kontinenter; for en europeer er det det samme som «bare med resten av verden». En europeer kan altså i RTTY utveksle dem med hele verden utenfor Europa, men reglene tillater for eksempel også Japan–USA: programmet følger reglene.

**Vekt på multiplikatorene.** I WAE er et nytt land verdt ×4 på 80 m, ×3 på 40 m og ×2 på 20, 15 og 10 m: linjen under feltene og band map viser det («+4 molt.»). For europeere teller W, VE, VK, ZL, ZS, JA, BY, PY og asiatisk Russland per kalleområde: en portabel K1ABC/6 gjelder for området etter skråstreken (W6).

## 10. Radio, PTT, TUNE, nettverksradioer, forsterkere, rotorer

Alt stilles inn i **Impostazioni › Radio, keyer e audio…** (Innstillinger › Radio, keyer og lyd…); med OK starter tilkoblingen på nytt med en gang. Hvert felt er beskrevet i kapittel 15.

### Tilkobling av radioen

| Tilkobling | Bruk |
|---|---|
| nessuna radio (ingen radio) | frekvens og modus endres manuelt |
| porta COM / USB (Hamlib) (COM/USB-port) | Hamlib inne i YA-CONTEST. Med **Porta condivisa** (Delt port) åpner YA-CONTEST porten, og Hamlib går via en intern bro: CAT, PTT, CW og FSK kan ligge på samme port (f.eks. IC-7300) |
| Icom in rete LAN (Icom via LAN) | RS-BA1-protokollen, som wfview: YA-CONTEST gjør UDP-innloggingen, og Hamlib snakker CI-V via den lokale broen |
| Kenwood TS-890 / TS-990 in rete LAN (via LAN) | KNS: YA-CONTEST gjør innloggingen, og Hamlib snakker CAT via den lokale broen |
| rigctld esterno (ekstern rigctld) | Hamlibs tjeneste (daemon), på den angitte adressen (standard 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (ekstern server) | stasjonens radio via en IP-TRX-CTRL-server ved siden av radioen: CAT, PTT, CW og lyd kryptert over nettverket (se «Fjernstasjon med IP-TRX-CTRL») |

Listen over radioer kommer fra det innleste Hamlib-biblioteket (ellers fra `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache øverst, deretter de andre merkene. Skriv de første bokstavene for å søke. Tallet i parentes er Hamlib-modellen.

Hvis radioen ikke svarer, eller USB-kabelen faller ut, prøver programmet igjen av seg selv: når radioen er tilbake, trenger du ikke å åpne innstillingene igjen. Den leste frekvensen vises i stripen; radioens modus endrer programmets modus (i en test med bare FT8/FT4, eller med WSJT-X aktiv, gjelder DATA/USB som FT8/FT4). Programmet husker siste frekvens på hvert bånd og hver modus. Hvis radioen avviser en frekvens (et bånd den ikke har, en overskredet grense), går skjermen og loggen tilbake til den virkelige.

**DATA betyr.** Mange radioer bruker DATA-modusen (USB-D, LSB-D) både til RTTY og til talemeldinger fra PC-en. I **Impostazioni › Radio, keyer e audio…** (Innstillinger › Radio, keyer og lyd…) velger du hva det skal bety for loggen: **secondo il contest** (etter testen, standard), **RTTY** eller **SSB**. «Secondo il contest» betyr SSB i tester med telefoni og uten RTTY eller digitale moduser, RTTY i de andre. Med SSB blir radioen stående i DATA.

**CAT falt ut.** Hvis radioen ikke svarer lenger, blir frekvensen rød med teksten «CAT perso» (CAT falt ut), og loggen fortsetter med den sist leste. Ved den første QSO-en spør et vindu «Su che banda era il QSO con …?» (Hvilket bånd var QSO-en med … på?): ← → endrer båndet, ↑ ↓ modusen, Enter bekrefter, Esc lar det være som det er; deretter spør det ikke mer før CAT er tilbake. QSO-er kjørt slik har «⚠» i kolonnen Banda (Bånd) og havner blant dem som bør kontrolleres (kapittel 5). Når CAT er tilbake, retter skjermen seg etter radioen igjen. Slås av med **Se il CAT cade** (Hvis CAT faller ut) (kapittel 15).

**IC-9700: MAIN og SUB.** Programmet arbeider med MAIN, der det sendes fra. Når du bytter bånd fra radioens panel, og ved tilkobling, kan **ascolto 432,200 ?** (lytter) vises: det er ennå ikke kjent om du har valgt SUB, eller om det er MAIN som har byttet bånd.

- **Programmet kontrollerer det selv** før det sender, gir et nummer eller logger: det går et øyeblikk til MAIN og tilbake til SUB.
- Hvis MAIN er på et annet bånd, sendes ikke meldingen, og QSO-en logges ikke. Logg, nummer og rotor går over til det båndet: se på nummeret og gjenta.
- Hvis radioen allerede sender, eller ikke svarer, sendes ingenting og logges ingenting: slipp PTT og gjenta.
- **Et klikk på «ascolto»** (lytter) avgjør det med en gang: fra da av er MAIN på frekvensen du lytter på.

> ⚠ Advarsel: Med manuell PTT kan ikke programmet kontrollere på forhånd. Etter et båndskifte fra panelet klikker du på **ascolto** (lytter) og sender deretter: inntil da blir forsterker og rotor stående på det forrige båndet.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (opptil ±9900 Hz), vist i radioens status.

**Eget filter for hver modus.** Når modusen skifter, fra programmet eller på radioen, sender YA-CONTEST filterbredden for den modusen til radioen: som standard 600 Hz i CW, 250 Hz i RTTY, 2400 Hz i SSB. **Ctrl+Shift+F** (eller et klikk på «Filtro … Hz» (Filter … Hz) i linjen nederst) veksler mellom smalt og bredt; hvis du endrer filteret på radioen, beholdes valget ditt til neste modusskifte. Hver radio har sine egne bredder: velger den en som er smalere enn ønsket, prøver programmet den neste større. Under sending røres ikke filteret; i AM og FM beholdes radioens eget. Det virker med Hamlib (kabel og nettverk), rigctld og IP-TRX-CTRL, hvis radioen tillater det.

**RTTY-filter og toner.** I FSK (radioen i modus RTTY) sentrerer radioen selv filteret på sin egen mark. I AFSK står radioen i LSB-data, og filteret er sentrert på 1500 Hz: med mark 2125 ville et filter på 250 Hz kutte tonene, så programmet ber om bredden som rommer dem (1700 Hz). For virkelig å få 250 Hz i AFSK bruker du mark **1415** med shift 170: da faller tonene midt i filteret.

### Nettverksradioer med LAN-lyd

For Icom og Kenwood via nettverk skriver du radioens IP-adresse, port (0 = standard: Icom 50001, Kenwood 60000), bruker og passord. Med **Audio dalla rete** (Lyd fra nettverket) går mottaket (CW, RTTY, fossefall) og sendingen av AFSK, talemeldinger og TUNE via LAN, uten lydkort. Icom: radioens lydstrøm (port 50003). Kenwood: VoIP KNS (UDP-port 60001; i radioens meny må modulasjonskilden stå på LAN).

> ⚠ Advarsel: Nettverkslyden er ennå ikke utprøvd: formatene er hentet fra wfview og open890. Med Kenwood avviser radioen tilkoblingen hvis et annet program (ARCP-890) er koblet til radioen.

**Som i IP-TRX-CTRL.** Den direkte tilkoblingen til nettverksradioer bruker noen løsninger fra IP-TRX-CTRL (av IC8TEM):
- Icom: forespørselen om strømmene har alltid radioens fulle identifikator (16 byte), som i IP-TRX-CTRL og MSHV-IC8TEM: det trengs for IC-7300MK2;
- Icom: lyden blir aldri bedt om på 24 kHz (radioene godtar den kombinasjonen, men sender så ingen lyd): det brukes 16 eller 48 kHz;
- Icom: **radioens scope** (CI-V-kommando 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) kommer på CI-V-strømmen fra nettverket og blir panadapteren: i **Impostazioni › Radio › Panadapter › Sorgente** (Innstillinger › Radio › Panadapter › Kilde) velger du «Spettro della radio» (Radioens spektrum). Scope-linjene når ikke Hamlib. Hvis radioen slutter å sende dem (endringer i scope-innstillingene), slår programmet dem på igjen etter 5 sekunder;
- Kenwood TS-890S: lyden til radioen starter dempet (0,09, måling fra open890rc overtatt av IP-TRX-CTRL), fordi radioen når fullt utslag lenge før full PCM. Sjekk ALC første gang.

### Fjernstasjon med IP-TRX-CTRL

Med **IP-TRX-CTRL** (program av IC8TEM) er en PC ved siden av radioen **server**: den styrer radioen (Hamlib, Icom eller Kenwood over nettverk, TCI) og sender lyden. Med tilkoblingen **IP-TRX-CTRL (server remoto)** (ekstern server) tar YA-CONTEST plassen til den grafiske klienten i IP-TRX-CTRL: den snakker protokollen direkte, så **det trengs ingen virtuelle serieporter** og ingen programmer imellom. Loggeren er på operatørens PC, radioen hjemme eller i klubben.

**Hva som går over.**
- **CAT**: frekvens, modus, split (VFO B). Fjernradioens frekvens er programmets vanlige frekvens: band map, logg, cluster og RadioInfo UDP til banddekoderne følger fjernradioen.
- **PTT**: fra programmet (makroer, talemeldinger, TUNE, manuell PTT); YA-CONTEST fornyer den hvert 250 ms, og serveren slipper den selv etter 1 sekund uten fornyelse (forbindelsen falt under sending). PC-ens PTT-metode (DTR/RTS, VOX) teller ikke her: PTT går alltid via serveren.
- **CW**: makroer og skrevet tekst går som tekst, med YA-CONTESTs hastighet. Serveren sender den med metoden som er valgt der (radioens keyer via CAT eller nøkling på DTR/RTS): YA-CONTEST trenger ikke vite det. I den nederste linjen (verktøytips for «Remoto…») og i innstillingene står det hvordan serveren arbeider, for eksempel «PTT CAT · CW via CAT».
- **Lyd i hodetelefonene**: mottaket kommer komprimert (Opus, 16 kbit/s, 8 kHz) og går til CW- og RTTY-dekoderne, fossen og **hodetelefonene koblet til PC-en** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC (Innstillinger › Radio › IP-TRX-CTRL › PC-ens hodetelefoner)). Med støyreduksjon på (Ctrl+Shift+N) går den gjennom RNNoise i SSB, AM og FM.
- **Mikrofon og meldinger**: i SSB, AM og FM går PC-ens mikrofon til radioen under PTT; talemeldinger (WAV), AFSK og TUNE går via nettverkslyden og har forrang foran mikrofonen.
- **Panadapter** (bredbåndsstrøm, valgfri): radioens spektrum, hvis serveren leverer det (på serveren: Innstillinger › Panadapter). Kilde for panadapteren: «Spettro della radio» (Radioens spektrum).

> ℹ Viktig: Lyden fra fjernradioen høres bare i hodetelefoner eller høyttalere **koblet til PC-en**. Radioen er langt borte: hodetelefonkontakten og høyttaleren dens er på stasjonen.

**Betjening av fjernradioen.** I panelet under radiostripen finnes, så lenge serveren er tilkoblet:
- **ATU**: radioens antennetuner, koblet inn eller ut (server 0.6.3 eller nyere; nedtonet hvis radioen ikke melder noen);
- **FIL**: filterbredden radioen faktisk har; klikk for å endre den;
- **Opphev SWR-sperre**: vises når serveren har stoppet sendingen på grunn av høyt SWR. Sjekk antennen, og opphev deretter sperren.

Hvis tuneren er tilgjengelig, starter knappen **TUNE** avstemmingen på fjernradioen. Med server **0.6.3** kan avstemmingen blokkere sendingen i noen minutter: oppdater serveren til 0.6.4. Fjernstasjonens rotorer er beskrevet i avsnittet «Rotorer» (server 0.6.5 eller nyere).

**Ingen QSY under sending.** Mens det sendes (programmets PTT eller radio i sending ifølge serveren) endres ikke frekvens, modus og split: programmet sier ifra med en melding. Serveren nekter det også (valget «ingen frekvensendringer under sending» i IP-TRX-CTRL).

**Klargjøre serveren (én gang).**
1. Installer IP-TRX-CTRL på radioens PC (versjon 0.3.6 eller nyere; testet med 0.5.4) og sett det opp som **server** med radio og lyd.
2. I **Impostazioni › PORTE APERTE SUL ROUTER** (Innstillinger › ÅPNE PORTER PÅ RUTEREN) velger du to faste porter, **Controllo** (Kontroll, TCP) og **Audio** (Lyd, TCP og UDP), og trykker **Usa queste porte** (Bruk disse portene). Uten faste porter velger serveren nye ved hver oppstart, og YA-CONTEST ville ikke kjent dem.
3. Utenfra: videresend de to portene på stasjonens ruter til serverens PC (eller bruk VPN). På lokalnettet trengs ingenting.

**Koble til YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Innstillinger › Radio, keyer og lyd › Tilkobling): «IP-TRX-CTRL (server remoto)».
2. Fanen **IP-TRX-CTRL**: serverens adresse (IP, navn eller VPN-adresse), kontrollport og lydport.
3. **Abbinamento** (Paring), bare én gang: åpne «Abbina un nuovo client» (Par en ny klient) på serveren og skriv **tallet på 10 sifre** (gyldig i 10 minutter) i YA-CONTEST, deretter **Abbina** (Par). Alternativt serverens **faste kode på 12 sifre**, hvis den er på (klienter paret slik starter vanligvis i **bare lytting**: de aktiveres på serveren). Sammenlign fingeravtrykket som vises (f.eks. «BA7E 5C3B AB82 5F24») med serverens, deretter **OK**.
4. Velg PC-ens hodetelefoner og mikrofon og **Flusso a banda larga** (Bredbåndsstrøm).

Automatisk oppdagelse av serveren via MQTT-meglere, portsyklusen og UPnP fra den grafiske klienten i IP-TRX-CTRL finnes ikke i YA-CONTEST: adresse og porter skrives inn for hånd.

**Bredbåndsstrøm: Automatico / Sempre / Mai (Automatisk / Alltid / Aldri).** Kommandoer og lyd i hodetelefonene går alltid; panadapteren (og litt bedre lyd til radioen, Opus 24 i stedet for 16 kbit/s) bare hvis linjen tåler det.
- **Automatico** (Automatisk, anbefalt): hvert 2. sekund måler programmet forsinkelse (ping), jitter og tap av lyd og hvor mye av forventet lyd som kommer fram. Hvis tapet i to målinger på rad overstiger 3 %, jitteren 40 ms, forsinkelsen 400 ms eller mindre enn 85 % av lyden kommer fram, blir bredbåndet **satt på pause**: bare kommandoer og lyd i hodetelefonene blir igjen. Det kommer tilbake etter 10 sekunder med god linje (tap under 1 %, jitter under 20 ms, forsinkelse under 250 ms); hver nye pause dobler ventetiden (opptil 2 minutter), så panadapteren ikke går av og på. Dette er de samme tersklene som i IP-TRX-CTRL 0.6.0.
- **Sempre** (Alltid): panadapteren går også på dårlig linje (kan ta båndbredde fra lyden).
- **Mai** (Aldri): bare kommandoer og lyd i hodetelefonene (trege mobilforbindelser, betaling etter forbruk).

I **den nederste linjen** vises «Remoto: banda larga» (Fjern: bredbånd) eller «Remoto: solo comandi e audio» (Fjern: bare kommandoer og lyd, uthevet), med målingene i verktøytipset; i panadapteren, så lenge spekteret ikke kommer, årsaken («banda larga sospesa, collegamento instabile», bredbånd satt på pause, ustabil forbindelse).

**Andre klienter.** En IP-TRX-CTRL-server lar én operatør sende om gangen. Hvis noen allerede er der, får YA-CONTEST «server opptatt» og prøver selv igjen hvert 30. sekund, eller går over til **bare lytting** (lyd og radio, ingen sending). Hvis den lokale operatøren sender på radioen, blokkerer serveren fjernsending i noen minutter og sier ifra.

**Sikkerhet.**
- All trafikk (kommandoer, lyd, spektrum) er kryptert med **AES-256-GCM**; hver økt har nye nøkler (ECDH P-256-utveksling autentisert med paringsnøkkelen: den som stjal nøkkelen kunne ikke dekryptere økter tatt opp tidligere).
- **Paringsnøkkelen** ligger i YA-CONTESTs innstillinger (impostazioni.json og kopiene `.buona` og `.illeggibile`), som passordene til radioer og tjenester: ikke gi de filene til andre. Fjerne tilgangen: på serveren «fjern tilgangen» for den klienten, i YA-CONTEST «Dimentica» (Glem).
- Tall og nøkler havner aldri i loggfilene: i `diagnosi/remoto.log` står bare tilstander og målinger av linjen.
- Serverens **faste kode** er praktisk, men mindre sikker enn det midlertidige tallet: gi den bare til folk du stoler på. Serveren stanser paring etter for mange feil koder.
- Serverens porter som er åpne mot internett, godtar bare parede klienter; med VPN trenger de ikke åpnes.
- CW og PTT bestemmes alltid av serveren: maksimal sendetid, SWR-beskyttelse (sending blokkert ved høy SWR, opplåsing på serveren), lokal operatør har forrang.

### SDRplay i CW-mottak og diversity

Som i NBMODES-IC8TEM kan en SDRplay-mottaker (RSP1A, RSPdx, RSPduo…) støtte radioen i CW-mottak. Det krever SDRplay-API-et, som installeres fra nettstedet til SDRplay: det følger ikke med YA-CONTEST. Det slås på i **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Innstillinger › Radio, keyer og lyd… › SDRplay i CW-mottak), med CW-dekoderen på.

- SDR-en følger radioens frekvens av seg selv. Midten dens ligger 25 kHz ved siden av signalet, så støyen i midten ikke dekker det.
- **LO lock** (på som standard, som knappen LO LOCK i SDRuno): midten (LO) til SDR-en står stille og bare kanalen flytter seg; den sentreres på nytt bare når frekvensen går ut av det mottatte båndet. Av: den sentreres også på nytt når signalet nærmer seg midten.
- Fra IQ-dataene hentes CW-kanalen, med filteret like bredt som radioens og på samme tone (pitch).
- **Diversity** på: radio og SDR arbeider sammen. Programmet måler hele tiden forsinkelsen mellom de to (lydkort mot USB) og kompenserer for den; hvert 10. ms lytter dekoderen til mottakeren med best signal, og bytter på under en femtedels sekund når en av de to får fading. I CW-linjen ser du hvem som mottar, signal/støy-forholdet for begge og forsinkelsen.
- Diversity av: dekoderen lytter bare til SDR-en.

> ℹ Merk: Diversity arbeider med radioens lyd fra lydkortet. Med nettverksradioer (LAN-lyd) kan SDR-en brukes alene.

**TCI og ExtIO.** Det er fire I/Q-kilder for panadapteren og skimmerne: SDRplay, IC-7610 (se nedenfor), TCI og ExtIO. De velges i **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Innstillinger › Radio, keyer og lyd… › Panadapter › I/Q-kilde).

- **TCI (SunSDR og kompatible)**: I/Q-en kommer fra ExpertSDR over nettverket, uten andre programmer. Slå på TCI i ExpertSDR, kontroller **Indirizzo TCI** (TCI-adresse), og velg så **TCI: ricevitore** (TCI: mottaker; 0 = den første) og **TCI: larghezza dell'I/Q** (TCI: I/Q-båndbredde; 48, 96, 192 eller 384 kHz). Midten av spekteret er den som er satt i ExpertSDR; YA-CONTEST flytter den bare hvis radioens frekvens havner utenfor det mottatte båndet. Hvis forbindelsen faller ut, prøver programmet på nytt av seg selv.
- **ExtIO (DLL-er for Winrad/HDSDR, bare Windows)**: skriv inn banen til DLL-en fra produsenten, 32 eller 64 bit, i **ExtIO: DLL del ricevitore** (ExtIO: mottakerens DLL). DLL-en følger ikke med YA-CONTEST og kjører i et eget program: hvis den henger seg, fortsetter loggen. **ExtIO: finestra della DLL** (ExtIO: DLL-ens vindu) viser kontrollene dens (forsterkning, antenne, samplingsfrekvens); innstillingene huskes til neste gang.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Vis › Panadapter (SDRplay / IC-7610)…) åpner et eget vindu (det kan flyttes til en annen skjerm) med spekteret (øverst) og fossen (nederst) for hele båndet som SDR-en mottar (192 kHz som standard), også utenfor CW: hvis SDR-en ikke allerede er på, slås den på for panadapteren. Vinduet åpnes bare når du velger det: mangler den valgte kilden, bruker det radioens spektrum, eller, hvis det heller ikke finnes, radioens lyd.

- skalaen øverst er i den virkelige frekvensen, også med transvertere (radioens eller SDR-ens);
- den **oransje linjen** er radioens frekvens; under musen viser en stiplet linje frekvensen i punktet;
- **klikk** på et signal: radioen går til den frekvensen (med radioens transverter, til riktig MF);
- **zoom**: breddemenyen (**alt**, 100, 50, 20, 10, 5 eller **3 kHz**) snevrer inn spekteret rundt radioens frekvens; også med **+ / −** eller **Ctrl + musehjul**. Under ca. 30 kHz, med en SDR eller med I/Q fra IC-7610, beregnes spekteret på nytt med finere oppløsning, og to CW-stasjoner med 50 Hz avstand vises atskilt; med et spektrum som radioen allerede har laget, forstørres bare tegningen. Visningen følger radioen, og den valgte bredden blir stående;
- **musehjul**: skalaens dynamikk (fra 20 til 100 dB); **Shift + musehjul**: grunnivå;
- med **LO lock** på står vinduet stille mens radioen flytter seg innenfor det mottatte båndet; det flytter seg bare når frekvensen går ut over kantene.

**Split fra panadapteren.** **Høyreklikk** på et punkt i spekteret: radioen sender på den frekvensen og blir stående på mottak der den er (split med VFO B, via Hamlib eller rigctld). Sendefrekvensen er den **røde stiplede linjen** (med «TX» og frekvensen nederst og i den øverste linjen). For å slå av split: **høyreklikk på den røde linjen** eller knappen **Split off**. Hvis sending i fyrsegmentene er blokkert (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Innstillinger › Radio, keyer og lyd… › Transverter › Fyr)), avvises split i de segmentene med en advarsel; i split kontrollerer fyrblokkeringen sendefrekvensen, ikke mottaksfrekvensen. Ingen split under sending.

**Spotter på spekteret.** Clusterspotter vises over spekteret på sin frekvens, som i band map: kallesignal i farge etter status (multiplikator, dublett overstreket, ny), etiketter fordelt på flere linjer så de ikke overlapper (de som ikke finner plass, blir en strek på frekvensen). **Klikk på kallesignalet** = QSY, kallesignal i feltet og S&P, som i band map; musen over etiketten forteller hvem som spottet og kommentaren. Feltet **Spot** i linjen skjuler dem.

**VHF-tester: ON4KST-chat og cluster.** Med modulen **YA-CONTEST-VHF** åpen og koblet til ON4KST-chatten når meldinger med en frekvens i testbåndet («QRV 144.300», «cq 144,050 cw», «144300», også forkortelsen «.370», som gjelder i gjeldende bånd) frem til panadapteren: stasjonen vises på spekteret med **lilla** etikett og en ramme. I VHF-tester (bånd fra 50 MHz og opp) er det til høyre en **kolonne** med ON4KST-meldingene med frekvens (merket KST) og båndets clusterspotter, de nyeste øverst; et klikk på en linje = QSY og kallesignal i feltet. Feltet **Elenco** (Liste) viser eller skjuler den. Hvis du ikke vil at chatteksten skal flytte stasjoner, slår du av **Gjenkjenn frekvenser som oppgis i meldingene** i innstillingene for VHF-modulen.

**Hastighet, gjennomsnitt og farger.** I panadapterens linje, og i **Impostazioni › Radio, keyer e audio… › Panadapter** (Innstillinger › Radio, keyer og lyd… › Panadapter):

- **righe/s** (linjer/s): fossens hastighet (fra 2 til 40 linjer i sekundet);
- **media** (gjennomsnitt): spekteret midles over ca. N linjer (1 = ingen): en roligere linje gjør svake signaler lettere å se;
- fossens **colori** (farger): **blu notte** (nattblå) (standard) og **NBMODES default**, de samme som i NBMODES-IC8TEM, deretter klassisk, ild, grå, fosfor, regnbue; spektrumlinjen er grønn som i NBMODES-IC8TEM.
- **scala fissa** (fast skala) (tilpasser seg ikke selv): **grunnivået** (dB) er fossens mørkeste farge og bunnen av spekteret, **dynamikken** (dB) går fra grunnivået til den lyseste fargen. **base − / base +** (eller **Shift + musehjul**) flytter grunnivået, **musehjulet** endrer dynamikken; **base = rumore** (grunnivå = støy) setter én gang grunnivået like under den nåværende støyen, deretter står det fast. Feltet **Auto** (av som standard) lar grunnivået følge støyen. Nivå og dynamikk lagres.

Ved åpning fylles fossen ovenfra: under er palettens laveste farge til historikken når bunnen. Med avkryssingen **Alltid synlig** åpnes panadapteren igjen av seg selv sammen med programmet, på samme sted, og ligger over hovedvinduet. **Vis › Logg øverst og spekter nederst** legger de to vinduene over hverandre over hele skjermen (det kreves en skjerm som er minst 1000 punkter høy).

**CW-skimmer.** På HF og VHF, i tester som har CW og med alle fire I/Q-kildene, dekoder YA-CONTEST, så lenge SDR-en mottar (panadapter åpen eller CW-mottak fra SDR-en), selv CW i hele det mottatte båndet: den finner de smale bærebølgene over støyen (de sterkeste først, som standard opptil 24 samtidig), dekoder hver med den klassiske dekoderen og henter ut kallesignalene. **På VHF trenger ingen å rope CQ:** også kallesignaler som er lest inne i en forbindelse, meldes, selv om du med antennen dreid en annen vei bare hører den ene av de to. Da kan du dreie antennen og prøve å kjøre en av dem. På HF kommer stasjoner som svarer en annen stasjon, ikke med i band map. Valget ligger i **Filtri › Skimmer: anche chi è in QSO** (Filtre › Skimmere: også de som er i QSO) (kapittel 11). En stasjon som roper, har en **fylt** rombe og teksten «CQ»; en stasjon som er i forbindelse, har en **hul** rombe og «in QSO» (i QSO) (man vet ikke alltid hvem av de to som sender: «IK1ABC 599012» sies av motstasjonen til IK1ABC). Hvert kallesignal blir **verifisert**: er det kjent (MASTER.SCP, lokatordatabaser, logg, band map, ON4KST-chat), kommer det med straks; er det ukjent, kommer det med bare hvis det er lest to ganger eller roper CQ, og det har «?» til det høres igjen etter mer enn ett minutt. Feilleste kopier av en allerede verifisert stasjon på samme frekvens forkastes. Lokatoren som sendes rett etter, kommer ved siden av (SKM JN45). Skimmerspotter har en **lyseblå rombe** (fylt eller hul) foran kallesignalet og «SKM» med hastigheten til høyre; i panadapteren har etiketten en stiplet ramme og i sidekolonnen forkortelsen SKM. Frekvensen er bærebølgens virkelige (med transvertere). Kallesignaler som slutter på **/B**, er **fyr**, og det er også alle dekodinger i fyrsegmentene (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): i **rav**, i kursiv, med ordet «beacon»; de er verken nye eller multiplikatorer, Ctrl+Opp/Ned hopper over dem og klikket fører bare radioen dit for å lytte, uten kallesignal i feltet. Det samme gjelder fyr som kommer fra clusteret: de kjennes igjen på /B, på segmentet eller på ordet «beacon» i kommentaren. Er den av, **slås den på av seg selv** når CW-signaler vises i spekteret (**CW-skimmer automatisk** i innstillingene); slår du den av for hånd, forblir den av til neste oppstart. Feltet **Skimmer CW** (CW-skimmer) i panadapterens linje slår den på eller av (ved siden av: åpne kanaler og funne kallesignaler); i **Impostazioni › Radio, keyer e audio… › Panadapter** (Innstillinger › Radio, keyer og lyd… › Panadapter) finnes også antall **kanaler** og **minste SNR** (10 dB som standard, målt i kanalen på ca. 100 Hz). Dekodingen takler godt signaler fra ca. 6 dB over støyen i 500 Hz; under det, eller med kraftig QSB og ujevn håndnøkling, kan den miste tegn eller lese dem feil: et kallesignal med «?» i band map er kanskje feil (det står ikke i MASTER.SCP, men et lignende gjør det).

**Stemmer i SSB.** Med panadapteren åpen, i tester som har SSB, finner programmet ut fra spekteret hvor noen snakker, uten å lytte til stemmen, og setter **SSB?** i band map på den frekvensen. Når det opptatte området kommer opp i 1500 Hz, tildeles frekvensen SSB: merket blir **SSB**, med bredden ved siden av, og i spekteret vises den opptatte delen. Et klikk (eller Ctrl+↑/↓) stiller radioen dit, uten å skrive noe i feltet. Merket sier ikke hvem det er. Innenfor 500 Hz fra en stasjon som allerede er kjørt i S&P og sett for under en halvtime siden, blir det grått, «forse IK2ABC» (kanskje IK2ABC): Ctrl+↑/↓ hopper over det, men et klikk går dit likevel, fordi det kan være en annen. Det grå slås av fra menyen **Filtre**. Det forsvinner 20 sekunder etter siste stemme og kommer tilbake hvis noen snakker igjen. Det slås av med **Filtre › Merk stemmer sett på panadapteren (SSB?)**; sekundene endres i **Innstillinger › Nettverk… › Band map**. Det kreves signaler ca. 6–10 dB over støyen og et spektrum på minst 12 kHz bredde; frekvensen stemmer innenfor ca. 100–200 Hz. Virker også fra panadapteren i VHF-modulen.

**RTTY-skimmer.** Med de samme fire kildene finner den, i tester som har RTTY, tonepar med 170 Hz skift og dekoder opptil 8 stasjoner samtidig på 45,45 Bd. Kallesignalene går til band map etter de samme reglene som for CW-skimmeren og med kommentaren «RTTY». Frekvensen til spotten er **mark**-tonens: med ett klikk går radioen til riktig sted både i FSK og i AFSK på LSB. Den slås på og av for seg selv med feltet **Skimmer RTTY** (RTTY-skimmer), i panadapterens linje eller i innstillingene.

**Radioens spektrum med Kenwood og Yaesu.** Med kilden «Spettro della radio» (Radioens spektrum) viser panadapteren radioens scope også for disse modellene. CAT virker som før.

- **Kenwood TS-890S og TS-990S over nettverket**: det holder med LAN-tilkoblingen. Det er den raskeste veien.
- **Kenwood TS-890S og TS-990S over USB**: det trengs delt port (intern bro) og 115200 baud, både i radioen og i innstillingene. TS-890S sender omtrent én linje per sekund: det er greit for å se på båndet, ikke for skimmeren. Spekteret må være slått på i radioen; på TS-890S slår du av EXPAND.
- **Yaesu FT-710**: spekteret kommer ut gjennom den samme USB-kabelen, men du trenger bibliotekene **D2XX** og **LibFT4222** fra FTDI. Du laster dem ned fra FTDIs nettsted (de følger ikke med YA-CONTEST) og skriver inn mappen i **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: FTDI-biblioteker). Sett **SCU-LAN10** til ON i radioen (OPERATION SETTING › GENERAL), slå den av og på igjen, og trekk deretter ut og sett inn USB-kabelen på nytt. Det kommer omtrent 11 linjer per sekund.
- **Yaesu FTDX10 og FTDX101**: spekteret kommer ikke ut på USB-kabelen. Det trengs en adapter på ACC-kontakten bak, for eksempel den fra prosjektet Yaesu_ACC_Spectrum av MM5AGM. Velg porten til adapteren i **Yaesu: porta dell'adattatore** (Yaesu: adapterens port): den er en annen enn CAT-porten. Det kommer 25 linjer per sekund; på FTDX101 vises mottakeren Main.
- **Yaesu FTX-1 og FT-991**, **Kenwood TS-590**: de sender ikke spekteret til PC-en. Nettverksboksen SCU-LAN10 støttes ikke.

> ⚠ Advarsel: disse kildene er testet med simulerte radioer og, for Yaesu, med opptak fra ekte radioer, ennå ikke med en tilkoblet radio. Kontroller at et signal med kjent frekvens havner på riktig sted.

**CW-skimmer fra scopet (beta).** For radioer som viser spekteret, men ikke lar deg lytte til det, som IC-7300. Uten SDR leser den CW fra linjene i scopet: Icom med scope over USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom over nettverket, IP-TRX-CTRL eller Kenwood- og Yaesu-radioene som er nevnt ovenfor. Velg kilden «Spettro della radio» (Radioens spektrum): skimmeren slår seg på av seg selv når spekteret er bredere enn 3 kHz, og slås av med feltet **Skimmer CW dallo scopio (beta)** (CW-skimmer fra scopet). Med Icom over USB trengs «Porta condivisa» (delt port, intern bro), 115200 baud og i radioen **CI-V USB Port** på «Unlink from [REMOTE]». Med DeepCW er den høyeste lesbare hastigheten omtrent ett ord per minutt for hver linje per sekund (med 25 linjer omtrent 25 ord per minutt); med den klassiske dekoderen, den eneste på Windows 7, omtrent halvparten. Ved siden av feltet står antall linjer per sekund som kommer inn, og den høyeste hastigheten.

**SDR på radioens IF-uttak.** Noen radioer har en IF-utgang for en SDR: Elecraft K3 på 8215 kHz. Velg SDRplay eller ExtIO som kilde, kryss av for **SDR sulla presa IF della radio** (SDR på radioens IF-uttak) og skriv frekvensen i **IF della radio (kHz)** (radioens IF). SDR-en blir stående på IF-en også når du gjør QSY: det er programmet som regner ut de virkelige frekvensene. Et klikk i spekteret flytter radioen med riktig differanse, og skimmerspottene har stasjonenes virkelige sendefrekvens.

- **Verso dello spettro sulla IF** (spekterets retning på IF-en): hvis en stasjon høyere opp enn radioen vises under, velger du motsatt retning;
- **Tara qui** (kalibrer her): radioens IF flytter seg litt med modusen og filteret. Still nøyaktig inn en sterk stasjon (i SSB og RTTY en bærebølge, på zero beat) og trykk **Tara qui** i panadapterens linje: programmet måler avviket og lagrer det for den modusen. Korreksjonene kan også skrives inn for hånd i innstillingene.

**Icoms 12 kHz IF (beta).** IC-7300, IC-7300MK2, IC-705 og IC-9700 kan sende en IF på 12 kHz over USB-kabelen i stedet for lyden. Med kilden «IF 12 kHz di una Icom sul cavo USB» (12 kHz IF fra en Icom over USB-kabelen) kan du se og dekode omtrent 10 kHz rundt radioen. Denne utgangen kommer etter filteret, som er smalt i CW: derfor mottar radioen i **AM** og går tilbake til **CW** for hver melding, og så til AM igjen. Meldingen starter derfor med en liten forsinkelse. CW-en lyttes til i PC-ens hodetelefoner, ikke i radioen. Når du går ut av CW eller lukker panadapteren, settes radioen tilbake slik den var.

**IF slås på og av med modusen.** Når du går til CW, leser programmet i radioen om USB-utgangen allerede står på IF, og endrer den bare hvis det trengs. Når du forlater CW, setter det den tilbake til lyd (AF) og sjekker at radioen har gjort det. Tilbake i CW slås IF på igjen av seg selv. Hvis programmet ble lukket feil og radioen ble stående i AM, setter det den tilbake i CW ved neste oppstart og sier fra. Med **Icom IF 12 kHz: anche in RTTY (beta)** gjelder alt dette også for RTTY.

**Hvem som kaller deg i split.** På HF, i RUN og med split på, viser kolonnen **Elenco** i panadapteren hvem som kaller deg: kallesignal, frekvens og styrke. Først multiplikatorer og nye; de som allerede er kjørt, står i grått nederst. Med et klikk lytter du der, og kallesignalet går i feltet; senderen blir der den er. Skimmeren må være på.

**Radioens lyd.** Viser bare de omtrent 3 kHz i filteret. Det er reserveløsningen når alt annet mangler; der arbeider lydskimmeren (kapittel 7).

**Hvis den valgte kilden mangler eller stopper**, går panadapteren selv over til reserveløsningen. Når kilden kommer tilbake, varsler programmet og stopper panadapteren: trykk **Riapri con…** (Åpne på nytt med…) i linjen når det passer deg.

> ⚠ Advarsel: IF-uttaket og 12 kHz-IF-en er bare prøvd med simulerte signaler og radioer. Ved første forsøk må du kontrollere at en stasjon med kjent frekvens havner på riktig sted.

Når vinduet lukkes, slås SDR-en av hvis den ikke trengs til CW.

### IC-7610: I/Q fra USB 3-porten til panadapter og skimmer

IC-7610 har på baksiden en **USB 3**-kontakt som sender mottakerens I/Q: 1,92 millioner sampler per sekund, altså ca. **±960 kHz** rundt radioens frekvens. YA-CONTEST kan bruke den i stedet for en SDRplay som kilde for **panadapteren** og **CW- og RTTY-skimmerne**: samme spekter, foss, spotetiketter, klikk = QSY, høyreklikk = split, zoom. På HF ser du nesten et helt bånd; på VHF, med radioen på MF-en til en transverter, viser skalaen de virkelige frekvensene (144 MHz, ikke 28 MHz) takket være radioens transverter (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Innstillinger › Radio, keyer og lyd… › Transverter › Tabell per bånd…)). Med IC-7610 arbeider skimmerne over ca. ±200 kHz rundt radioens frekvens (I/Q-en deres reduseres til 480 kS/s for ikke å belaste PC-en). CW-kanalen i diversity gjelder fortsatt bare SDRplay.

**Dette trengs.**

- **D3XX-driveren fra FTDI** (USB 3-kontakten på IC-7610 er en FTDI FT60x-brikke, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Brukeren installerer den fra FTDIs nettsted (siden «D3XX drivers»): på Windows FTD3XX.dll, på Linux libftd3xx.so, på macOS libftd3xx.dylib. **Den følger ikke med YA-CONTEST**, og programmet laster den bare hvis den finnes; uten den sier IC-7610-panadapteren at den mangler, og resten av programmet virker som vanlig. Icom distribuerer driveren også i sin I/Q-pakke for HDSDR (må kontrolleres med den installerte versjonen).
- En **god USB 3-kabel** koblet **direkte** til PC-en, uten hub. Hvis enheten forsvinner etter en stund, kobler du til kabelen på nytt eller slår radioen av og på.
- Radioens CAT tilkoblet som vanlig (USB 2, LAN eller COM): midten av spekteret er frekvensen som leses via CAT.
- Ingen andre programmer (HDSDR eller lignende) må holde I/Q-porten åpen samtidig.

**Innstillinger** (**Impostazioni › Radio, keyer e audio… › Panadapter** (Innstillinger › Radio, keyer og lyd… › Panadapter)):

- **Sorgente I/Q** (I/Q-kilde): velg **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: D3XX-bibliotek): tomt = biblioteket søkes i standardstiene; ellers filen (f.eks. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) eller mappen som inneholder den. Ved siden av står det om biblioteket er funnet;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: forskyvning av midten (Hz)) og **IC-7610: spettro invertito** (IC-7610: invertert spekter): se nedenfor.

Når panadapteren åpnes, åpner YA-CONTEST USB 3-kontakten, slår på radioens I/Q-utgang (CI-V-kommando 1A 0B 01) og slår den alltid av ved lukking (1A 0B 00), også når du avslutter programmet. Hvis radioen ikke er der eller kabelen løsner, skriver panadapteren det og prøver på nytt av seg selv hvert 3. sekund. Når radioen skifter frekvens, følger midten av spekteret etter, og fossen glir til siden i stedet for å begynne på nytt.

**Må kontrolleres ved første test med radioen.** To ting kunne ikke prøves uten en IC-7610:

1. **Hvor midten er.** YA-CONTEST regner radioens frekvens lest via CAT (VFO MAIN) som midten av I/Q-en. Still inn et kjent signal (et fyr, en bærebølge fra kalibratoren, en CW-stasjon på nullsvevning) og se om radioens oransje linje faller på signalet. Hvis signalet vises forskjøvet med en fast verdi, skriver du forskjellen i **spostamento del centro (Hz)** (forskyvning av midten (Hz)) (positiv hvis midten av I/Q-en ligger over radioens frekvens). Kontroller også om I/Q-en følger MAIN- eller SUB-mottakeren og frekvensen radioen viser (for eksempel i CW eller med RIT); følger den SUB, holder du arbeidsfrekvensen på MAIN.
2. **Invertert spekter.** Øk radioens frekvens med noen kHz: signalene på spekteret skal flytte seg mot venstre. Eller sett radioen noen kHz under et kjent signal: det skal vises til høyre for den oransje linjen. Er det motsatt, krysser du av for **spettro invertito** (invertert spekter).

**Linux: tillatelser på USB-enheten.** Uten tillatelser vises IC-7610, men den åpnes ikke (panadapteren sier fra). Opprett som administrator filen `/etc/udev/rules.d/60-ic7610.rules` med en linje som gir tilgang til gruppen til brukeren din, ikke til alle (ingen `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Deretter `sudo udevadm control --reload-rules && sudo udevadm trigger`, kontroller at du er med i gruppen (`groups`; hvis ikke: `sudo usermod -aG plugdev $USER` og logg inn på nytt) og koble til kabelen på nytt. I stedet for `plugdev` kan du bruke en egen gruppe som bare brukeren din er medlem av.

> ℹ Merk: Protokollen for USB 3-kontakten (CI-V-kommandoer på rør 0x02, svar på 0x82, 16-biters I/Q på 0x84) er den som er dokumentert av ic7610ftdi av Christoph Berg DF7CB (MIT-lisens). Med YA_FAKE_IC7610=1 i miljøet bruker IC-7610-panadapteren en simulert radio, slik at grensesnittet kan prøves uten radio.

### Transverter

I **Impostazioni › Radio, keyer e audio… › Transverter** (Innstillinger › Radio, keyer og lyd… › Transverter):

- **Tabella per banda…** (Tabell per bånd…): sier på hvilke bånd radioen arbeider med transverter, og med hvilken oscillator (nedenfor). Radioen arbeider på mellomfrekvensen (f.eks. 28 MHz) og transverteren bringer opp i båndet (f.eks. 144 MHz med oscillator på 116 MHz). Programmet viser, logger og sender den virkelige frekvensen til clusteret; når du bytter frekvens (bandmap, kallesignalfelt, makroer), får radioen riktig mellomfrekvens.
- **SDR sulla IF della radio** (SDR på radioens MF) (på som standard): SDR-en som er koblet til mellomfrekvensen på radioens transverter, gjør samme subtraksjon, RF − oscillator: med 144,350 MHz og oscillator på 116 MHz går SDR-en til 28,350 MHz, ikke til 144,350.
- **Sull'SDR** (På SDR-en): en SDR som mottar bak sin egen transverter (går foran boksen over).
- **Oscillatore sopra** (Oscillator over): for transvertere der den virkelige frekvensen er oscillator minus MF. I tabellen per bånd er det feltet **sopra** (over).

### Tabell per bånd: transverter, forsterker og PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Innstillinger › Radio, keyer og lyd… › Transverter › Tabell per bånd…) har én linje for hvert bånd. Når du bytter bånd, gjelder riktig linje av seg selv. Et bånd du ikke rører, virker som alltid: radioen direkte, generell forsterker og generelle PTT-tider.

| Kolonne | Hva den gjør |
|---|---|
| Radio | direkte, eller med transverter |
| Oscillatore (MHz) (Oscillator) | transverterens oscillator for det båndet (f.eks. 116 for 144 MHz fra 28 MHz) |
| sopra (over) | oscillatoren ligger over: den virkelige frekvensen er oscillator minus MF |
| ampli (forst.) | fjernet = på det båndet arbeider ikke forsterkeren |
| W max (W maks) | maksimal effekt fra radioen: en påminnelse når du kommer til båndet, fra programmet eller fra radioens panel, og ved tilkobling. Programmet regulerer den ikke |
| ritardo PTT (ms), coda PTT (ms) (PTT-forsinkelse, PTT-etterheng) | tomme = de generelle |
| preampl. sul palo (forforst. i masten) | PTT er lukket minst så lenge som **Ritardo minimo col preamplificatore** (Minste forsinkelse med forforsterker) før signalet |

**Ritardo minimo col preamplificatore** (Minste forsinkelse med forforsterker) står øverst i det samme vinduet: 200 ms som standard, fra 50 til 1000. Den gjelder for CW, tale, RTTY og digitale moduser. Hvis radioen med den oscillatoren måtte gå til en umulig frekvens, sier programmet ifra, sender ikke og endrer ingenting: frekvens, modus og kallesignal blir som før. Det gjelder også for spotter, skeder og «Da finire»-QSO-er (Uferdige).

**To bånd med samme mellomfrekvens** (for eksempel 432 med oscillator 404 og 1296 med 1268, begge fra 28 MHz): når du går fra det ene til det andre, står radioen stille, men forsterkeren og SO2R-enheten følger det virkelige båndet. Hvis forsterkeren må gå i STBY, skifter antenner og transvertere som styres av SO2R-enheten, først etter bekreftelsen. Kommer ikke bekreftelsen, står det «L'amplificatore non conferma lo STBY: antenne e transverter (SO2R) restano sulla banda di prima. Non trasmettere» (Forsterkeren bekrefter ikke STBY: antenner og transverter (SO2R) blir stående på det forrige båndet. Ikke send).

### Fyr (beacons)

I **Impostazioni › Radio, keyer e audio…** (Innstillinger › Radio, keyer og lyd…) blokkerer boksen **Beacon** (Fyr) (på som standard) sending i fyrsegmentene: 144,400–144,500, 432,400–432,490 og 1296,800–1296,994 MHz (virkelig frekvens, også med transverteren). Du kan gå dit og lytte for å kontrollere frekvensen; prøver du å sende (makroer, CW, tale, TUNE), vises en advarsel og radioen går ikke på sending.

### PTT og forsinkelser

| PTT | Slik |
|---|---|
| cat | CAT-kommando til radioen |
| dtr / rts | linje på **Porta PTT** (PTT-port); tom = CW-porten hvis CW er på DTR/RTS (f.eks. DTR = CW, RTS = PTT), ellers CAT-porten |
| vox | ingen kommando fra programmet |

| Forsinkelse | Standard | Hva den gjør |
|---|---|---|
| Ritardo PTT → CW (Forsinkelse PTT → CW) | 50 ms | ventetid mellom PTT og første CW-tegn (radio og forsterkerens relé) |
| Ritardo PTT → RTTY (Forsinkelse PTT → RTTY) | 150 ms | mark-tone (AFSK) eller PTT inne på mark (FSK) før første tegn |
| Ritardo PTT → voce (Forsinkelse PTT → tale) | 100 ms | i makrovinduet; bare den delen som PTT ikke allerede har ventet, telles |
| Coda del PTT (PTT-etterheng) | 30 ms | PTT holdes inne etter at meldingen er slutt |

Forsinkelse og etterheng kan endres bånd for bånd i **Tabella per banda…** (Tabell per bånd…); der det er forforsterker i masten, går ikke forsinkelsen under det valgte minimum.

**PTT ikke sluppet.** Høyfrekvens i USB-kabelen, eller et CAT som faller ut mens du sender, kan etterlate radioen i sending. Hvis programmet ber om å gå tilbake til mottak og ikke får bekreftelse, vises det i rødt ved siden av frekvensen **«PTT non rilasciato: controlla la radio»** (PTT ikke sluppet: kontroller radioen), og kommandoen gjentas hvert sekund til radioen svarer; **Esc** prøver igjen med en gang. Teksten forsvinner av seg selv. Skjer det ofte, setter du ferritter på kablene.

**Maksimal sendetid** (120 sekunder som standard, kapittel 15): hvis en melding eller PTT styrt av programmet blir værende på lufta lenger, stoppes sendingen, også automatisk CQ; et varsel kommer 10 sekunder før. Tellingen starter på nytt ved hver melding og ved hvert tegn som skrives direkte. Mikrofonen og radioens egen tast røres ikke.

**Vokter.** Sammen med programmet starter en annen YA-CONTEST-prosess, uten vindu. Hvis programmet krasjer eller blir tvangslukket mens det sender, setter vokteren radioen straks tilbake til mottak; hvis programmet henger, gjør den det etter 5 sekunder. Under mottak gjør den ingenting, og den lukkes sammen med programmet. Med en seriell port og et program som har låst seg helt, kan den først gripe inn etter at du har lukket programmet fra Oppgavebehandling. Med IP-TRX-CTRL tar serveren seg av det.

> ⚠ Advarsel: Disse beskyttelsene er ikke prøvd med virkelige radioer, og de kan ikke gjøre noe hvis radioen ikke lenger hører på PC-en: ha bryteren til radioen eller forsterkeren innen rekkevidde.

### TUNE

Knappen **TUNE** sender en bærebølge i antall sekunder angitt i **TUNE (secondi)** (TUNE (sekunder), standard 5, fra 1 til 60). Trykk TUNE igjen, eller Esc, for å stoppe. Under en melding starter ikke TUNE; en CW-makro på DTR/RTS som trykkes under TUNE, sendes når TUNE er ferdig.

| Modus | Hva som sendes |
|---|---|
| CW, SSB | radioen går over i CW med nøkkelen nede; med lyd-keyeren en kontinuerlig tone på CW-pitchen, radioen blir i SSB |
| bare CW via CAT | fast bærebølge i RTTY, på mark, med PTT |
| RTTY | i AFSK bare mark-tonen; i FSK PTT inne med linjen i hvile på mark |

Etter avstemmingen går radioen tilbake til forrige modus.

### Forsterkere

Delen **Amplificatore** (Forsterker) i radiovinduet:

| Modell | Tilkobling |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM serie S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, eller nettverk |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, eller nettverk |
| FlexRadio PowerGenius XL | nettverk |

Statusen vises i linjen nederst: OPER/STBY/TX, bånd, effekt, SWR, temperatur og en eventuell feil (med ⚠, i alarmfarge). **Klikk** på statusen: OPER/STBY. **Ctrl+klikk**: tilbakestilling av alarmene. Med **Banda automatica** (Automatisk bånd) følger forsterkeren radioens bånd, aldri under sending. Med en SPE Expert åpner **høyreklikk** panelet for den.

**Pannello SPE Expert** (SPE Expert-panel) (Impostazioni › Pannello SPE Expert… (Innstillinger › SPE Expert-panel…)): OPER, STBY, TUNE, antenne, inngang, effekt L/M/H, displaylys, avslag, og instrumentene: effekt, antenne-SWR og SWR før ATU, spenning, strøm, temperaturer. Under sending virker bare STBY og lyset; TUNE bare i STBY. Hvis forsterkeren ikke viser virkningen av et tastetrykk, sier programmet det og gjentar det ikke: se på displayet. Med Taurus 1.0K finnes bare OPER/STBY, lys og instrumenter. Panelet fjernes med **Pannello SPE Expert** (SPE Expert-panel) i delen Amplificatore (Forsterker).

**Accendi…** (Slå på…) slår på Expert fra PC-en, bare med USB-kabelen, etter en bekreftelse. Ikke over nettverk, ikke med RS-232, ikke med Expert 1K-FA og heller ikke med Taurus 1.0K.

> ⚠ Advarsel: Påslag fra PC-en er aldri prøvd på en ekte forsterker.

> ⚠ Advarsel: Forsterkernes protokoller er prøvd med simulatorer bygd ut fra de offisielle dokumentene, ikke på en ekte forsterker. Detaljer i `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Forsterkerens bånd

Forsterkeren arbeider bare på de **tillatte** båndene: de modellen dekker, minus de du utelukker i **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Innstillinger › Radio, keyer og lyd… › Forsterker › Bånd utelukket for forsterkeren) (for eksempel 6 m uten antenne, eller 60 m hvis du ikke vil ha PA-en der: på Italab går 60 m gjennom 40 m-filteret, og det er ditt valg). Også et bånd uten avkrysning for **ampli** (forst.) i **Tabella per banda…** (Tabell per bånd…) er utelukket.

| Modell | Dekkede bånd |
|---|---|
| ACOM S-serien, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, inkludert 60 m |
| ACOM 2000A | 160–10 m, uten 60 og 6 m |
| PowerGenius XL | 160–6 m, uten 60 m |

Når radioen går til et bånd som ikke er tillatt, skjer følgende etter **Fuori dalle bande ammesse** (Utenfor de tillatte båndene):

- **STBY automatico** (Automatisk STBY) (standard): PA-en går i STBY og man sender uten den; ingen båndkommando mot det båndet. Før hver sending fra programmet (CW, RTTY, tale, CW-tastatur) venter programmet på at PA-en bekrefter STBY: bekrefter den ikke innen ett sekund, sendes det ikke. Også på et tillatt bånd venter det opptil ett sekund på at PA-en bekrefter båndet: bekrefter den det ikke, setter programmet den i STBY og sender bare med radioen.
- **Blocca la trasmissione del programma** (Blokker programmets sending): ingen PTT før du er tilbake på et tillatt bånd.
- **Solo avviso** (Bare advarsel).

Med **Rimetti OPER** (Gjenopprett OPER) går PA-en selv tilbake til OPER når du kommer tilbake til et tillatt bånd, men bare hvis STBY ble satt av programmet, uten alarmer og etter at PA-en har bekreftet riktig bånd. Aldri bånd-, STBY- eller OPER-kommandoer under sending. Et båndskifte eller en STBY som det bes om under sending, utføres så snart du er tilbake i mottak.

Contestens bånd **blokkerer aldri** forsterkeren: utenfor contesten kjører man også for diplomer, inkludert WARC og 60 m. Med **Avvisa quando la banda non è del contest aperto** (Advar når båndet ikke hører til den åpne contesten) vises bare en advarsel.

> ⚠ Advarsel: Programmet kontrollerer bare sendingene som går gjennom det. Fotbryter-PTT, VOX eller en nøkkel koblet til radioen, og forsterkere som følger radioen selv (CAT, BCD, Flex), slipper unna kontrollen: programmet kan bare sette PA-en i STBY. Etter et båndskifte venter du til det står STBY før du trykker PTT. En sikker blokkering krever maskinvare (for eksempel INHIBIT-linjen på KPA500 og KPA1500).

#### ACOM 2000A: oppvarming, høyspenning og «svarer ikke»

Ved påslag varmes rørene i 2000A opp i **2,5 minutter** (ACOM-manualen, avsn. 4.1; kortere hvis du slår den på igjen innen ett minutt etter avslag). I denne tiden blir forsterkeren stående i STBY, og det sendes bare med radioen.

- I den nederste linjen vises **RISCALDAMENTO 2:13** (oppvarming) med nedtelling. Nedtellingen starter fra forsterkerens melding «påslag utført», eller fra påslagspulsen programmet sender.
- **OPER forblir sperret** til forsterkeren bekrefter høyspenningen: meldingen «HV ON», overgang til OPERATE, eller målt høyspenning over 1000 V. Hvis nedtellingen når null uten bekreftelse, viser linjen **RISCALDAMENTO: attesa alta tensione** (oppvarming: venter på høyspenning), og OPER forblir sperret. Klikk på OPER viser årsaken.
- Hvis programmet kobler seg til en 2000A som allerede er på, kommer høyspenningen i løpet av et par sekunder fra målingene (paret «pl» i seriemålingene). Inntil den kommer, viser linjen **HV non confermata** (HV ikke bekreftet).
- Etter avslag (kommando eller knapp på fjernkontrollen) vises **RAFFREDDAMENTO** (avkjøling) med minuttene som har gått: viftene går til forsterkeren slår seg av selv.

**Amplificatore non risponde: è acceso?** (Forsterkeren svarer ikke: er den på?) Hvis forsterkeren (ACOM S eller 2000A) ikke sender noe på 5 sekunder, vises dette varselet. Hvis programmet kan slå den på (DTR/RTS-linjer, som standard begge), har varselet knappen **Accendi** (Slå på): den sender pulsen på portens DTR/RTS-linjer (3 sekunder for 2000A, 1 for S). Protokollen til 2000A har ingen påslagskommando: det trengs en kabel som fører DTR/RTS til påslagsinngangen. Så lenge forsterkeren er stille, slår også et **klikk på statusen** til forsterkeren den på i stedet for å gjøre OPER/STBY. Etter et kommandert avslag vises ikke varselet, men klikket for å slå på virker fortsatt.

**Feilmeldinger fra 2000A.** Forsterkeren sender feil som nummer (Exx) og parameter. Verken protokollen eller den offisielle manualen sier hvilken tekst hvert nummer svarer til, derfor viser linjen «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Feil Exx (parameter yy): meldingen står på displayet på ACOM-fjernkontrollen). Den virkelige teksten står på displayet. Nedenfor meldingene fra tabell 8-1 i manualen for ACOM 2000A (juli 2020), oversatt, med anbefalt tiltak. Varslene V1–V4 (fjern utstyringen, for høy utstyring, brukerdata tapt, batterivarsel) har allerede sitt eget navn.

| Melding på displayet | På norsk | Hva du gjør |
|---|---|---|
| ADC - OVERFLOW | A/D-omformer over fullt utslag | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | feil i antennestyringsenheten | sjekk kabelen mellom INTERFACE-kontakten og antenneenheten |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | antennereleet lukket (eller åpent) når det ikke skulle være det | CTR |
| ARC FAULT | overslag (lysbue) | prøv igjen; sjekk kabel, omkobler, antenne og jord (løse kontakter, isolasjon) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | automatisk beskyttelse: utstyring fjernet | utstyringen ble ikke fjernet innen 10 s etter «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | feil i båndomkobleren | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | feil eller for lav forspenning | SP5; CTR |
| CAT CONNECTION FAULT | feil i CAT-forbindelsen | sjekk CAT-kabelen og CAT-innstillingene i forsterker og radio |
| COVER INTERLOCK OPEN | sikkerhetsbryteren for dekselet åpen | sjekk dekselet; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF til stede på feil tidspunkt | effekt indusert fra en sender i nærheten? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | utstyringsfrekvens utenfor området | sjekk radioens frekvens; SP5 |
| DRIVE POWER TOO HIGH | for høy utstyring | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | for høy skjermgitterstrøm / anodestrøm | RPA |
| FREQUENCY VIOLATION | frekvens ikke tillatt | forhandleren må åpne for det båndet (lisens) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | for varm utblåsningsluft fra fremre / bakre rør | luftinntak (bak) og utløp (over rørene) frie; RPA |
| G1: EXCESSIVE GRID CURRENT | for høy styregitterstrøm | RPA |
| G2: CURRENT TOO HIGH | for høy skjermgitterstrøm | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | feil i skjermgitterkretsen | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | for høy / lav skjermgitterspenning | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | glødestrøm / glødespenning utenfor grensene | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | glødetrådene på før ventetiden startet | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | for høy / lav høyspenning | RETE |
| HV TOO LOW AT POWER ON | for lav høyspenning ved påslag | sjekk tilkoblingen av transformatoren (ACOM-manualen, avsn. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | skjermgitter- / styregitter- / anodestrøm til stede når den skulle være null | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | inngangsreleet lukket når det skulle være åpent | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | feil i LOAD- / TUNE-kondensatoren | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | lagrede data tapt: sjekk batteriet | ACOM-manualen, avsn. 8.2 |
| LOW BATTERY DATA IS IN DANGER | lavt batteri, data i fare | ACOM-manualen, avsn. 8.2 |
| LOW AIRFLOW | for lite luftstrøm | frie luftinntak; RPA |
| LOW GAIN | lav forsterkning | RPA; sjekk kabelen mellom radioens utgang og forsterkerens inngang |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | konflikt i mikroprosessoren / feil i QSK | SP5 (for QSK også CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | for høy / lav motorspenning | RETE (for lav: sjekk også transformatoren) |
| REFLECTED POWER TOO HIGH | for høy reflektert effekt | sjekk kabel, omkobler, antenne og jord; juster antennen for minst SWR eller bruk en tuner; prøv en annen antenne; RF indusert fra en sender i nærheten? |
| REMOVE AND REDUCE DRIVE POWER | fjern og reduser utstyringen | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF på anoden / på gitteret når det skulle være null | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | skjermspenning til stede før ventetiden er over | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | intern strømforsyning utenfor grensene | RETE |

Forkortelser: **SP5** = slå av forsterkeren i 5 minutter og prøv igjen; **RPA** = reduser radioens utstyring og kjør AUTO TUNE; **RETE** = sjekk nettspenningen og at den stemmer med spenningsvelgeren; **CTR** = sjekk styrekabelen fra radioen til KEY-IN-inngangen.


### Rotorer

Én til fire rotorer, i **Innstillinger › Antennerotorer…**. Rotoren som var konfigurert i tidligere versjoner, blir automatisk rotor 1. Uten rotorer forblir hovedvinduet som det var.

| Type | Tilkobling |
|---|---|
| YA-ROT på denne PC-en | UDP-kommandoer på port 12000 og tilbakemeldt posisjon på 12001 (i YA-ROT må lytting «PstRotator» være slått på) |
| YA-ROT-server i nettverk | rotctld-protokoll: port 4533 for den første rotoren, 4534 for den andre… |
| Fjernstasjon (IP-TRX-CTRL) | serverens rotor 1–4, eller alle samlet, over samme tilkobling som radioen (server 0.6.5 eller nyere) |
| Hamlib | rotorens Hamlib-modell og port |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | serieport |
| PstRotator | UDP-kommandoer (standard 127.0.0.1:12000) |
| N1MM-format | UDP, port 12040 |

**For hver rotor**: navn, farge (viser og lobe på kartet), **bånd den dekker** (ingen avkrysning = alle), lobens bredde, toveis antenne, korreksjon av avlesningen, **forskyvning** for når de dreies samlet (180 = antenne montert bakvendt), elevasjon (hvis rotoren har det). **Rampen** får rotoren til å starte og stoppe mykt: 50 % av hastigheten, så 75 %, så 100 %, og omvendt før målet, med valgfritt antall sekunder for hver del. Den virker med Yaesu GS-232B og med rotctld (YA-ROT server): andre styreenheter har ingen hastighetskommando. Loben brukes til kartet, til varselet «fuori dal fascio» (utenfor strålen) og til den automatiske dreiingen; fra 50 MHz og opp, med VHF-modulen åpen, gjelder bredden per bånd som er skrevet i modulen.

**Panel.** En linje under radiostripen: til venstre den styrte rotoren (**Alle** = de for båndet i bruk; når du bytter bånd, går den tilbake til Alle, og ingen antenne beveger seg), gradene som skrives inn manuelt (med elevasjonen: `120/35`), **±°** (trinn på 1, 2, 5 og 10 grader begge veier: klikk etter hverandre legges sammen), **→ DX**, **LP** (lang vei), **⟲** og **⟳** (fri dreiing) og **STOP**; deretter en rute per rotor med kompassrosen, posisjonen, målet og, hvis det er flere enn én, egne **→ DX** og **STOP**. Hvis ingen rotor dekker båndet i bruk, sier panelet det. Slås av i fanen **Alternativer**. Med **fri dreiing** dreier antennen den veien til du trykker STOP, eller til endestoppet eller kanten av en forbudt sektor; det kreves en rotor som oppgir posisjonen sin. Fra 50 MHz og opp vises det ved siden av STOP et varsel når den skrevne stasjonen er utenfor strålen, eller retningen VHF-modulen foreslår: **Drei** fører antennen dit. Med **Sterk vind** slått på i alternativene (av som standard) leser programmet vinden fra Open-Meteo hvert kvarter og foreslår, over grensen, å stille antennen i vindretningen; det flytter den ikke av seg selv. Hvis VHF-modulens lytterunde stopper fordi du har dreid antennen på en annen måte, vises **Runden på pause** med **Fortsett** og **Tilbake til …°**: antennen beveger seg bare med klikket.

| Tast | Hva den gjør |
|---|---|
| Alt+L / Alt+Shift+L | dreier båndets rotorer mot stasjonen i kallesignalfeltet / lang vei |
| Ctrl+Shift+B | **stopper alle rotorer** |

Etter en **STOP** sier programmet «fermo» (stoppet) bare når det ser at antennen står stille. Hvis STOP ikke kommer fram, gjentar programmet den i to minutter og sier ifra; hvis antennen fortsatt dreier etter tre STOP, kutt strømmen til styreenheten. EasyComm I har ingen STOP-kommando.

**Forbudte sektorer.** De skrives én per linje, i grader og med klokken, med et navn hvis du vil: `120-150 tetto del vicino`. Et annet intervall på samme linje, eller et navn som inneholder to tall forbundet med bindestrek (`casa 12-14`), blir avvist. Den gamle måten, uten navn og med semikolon (`300-20; 90-110`), går fortsatt bra. De vises i rødt på rosene og på kartet (fjernes i fanen **Alternativer**), og lytterunden hopper over etappene som faller innenfor dem. Rotoren går ikke dit, og hvis den styres direkte, velger den en vei som ikke går gjennom dem; finnes det ingen, beveger den seg ikke, og programmet sier hvilken sektor som hindrer det. Med YA-ROT, PstRotator, N1MM-formatet og den eksterne serveren kontrolleres bare målet, fordi de selv bestemmer veien.

**Sikkerhet.** Hvis rotoren er kommandert, men posisjonen ikke endrer seg på 10 sekunder, eller den dreier i mer enn 120 sekunder, stopper programmet den og varsler (**Rotor blokkert** og **Lengste dreining**, 0 = kontroll av). Det krever en rotor som melder posisjonen sin.

Etter en sikkerhetsstopp beveger ikke automatisk dreiing, Månen og lytterunden den rotoren mer før du selv har dreid den manuelt første gang; STOP er ikke nok. Programmet minner om det: «Rotore …: fermato per sicurezza. Prova prima a girarlo a mano» (Rotor …: stoppet av sikkerhetsgrunner. Prøv først å dreie den manuelt).

Hvis rotoren ikke starter i det hele tatt, kan kommandoen ha gått tapt: programmet gjentar den to ganger, med et varsel, før den stoppes. Den totale tiden før stopp er den samme.

> ℹ Viktig: STOP og programmets kontroller erstatter ikke rotorens endebrytere.

**Automatisk dreiing** (fanen **Alternativer**): velges separat for HF, for 50 og 70 MHz og fra 144 MHz og opp, mellom **aldri**, **bare hvis utenfor strålen** og **alltid**. På HF er standard **aldri**, og den som hadde slått den på før, har den fortsatt fra 50 MHz og opp. Når lokatoren til stasjonen i kallesignalfeltet er kjent (skrevet, fra call history eller fra KST-chatten), dreier rotoren mot den etter 1,2 sekunder uten skriving; den beveger seg ikke for forskjeller under 3°. Mens du kaller CQ (RUN), dreier den aldri av seg selv, uansett bånd: «fuori dal fascio» (utenfor strålen) vises med **Drei** (på HF bare hvis den automatiske dreiingen er slått på for det båndet). Mens du sender, også med PTT trykket manuelt, starter den ikke. Etter en STOP eller en manuell kommando (grader, **→ DX**, fri dreiing) begynner ikke antennen å dreie av seg selv igjen for den stasjonen, heller ikke hvis du retter kallesignalet: panelet skriver «… è a 45°: fuori dal fascio» (… er på 45°: utenfor strålen) med **Drei**, og den automatiske dreiingen fortsetter med neste stasjon. Den starter heller ikke for en stasjon hentet fram fra «Da finire»-QSO-ene (Uferdige). Fra 50 MHz og opp, uten lokator, forblir retningen ukjent. I tester via Månen dreier den aldri av seg selv: der finnes **Månen** i rotorpanelet. Med ett klikk følger antennen Månen, i asimut og, hvis rotoren har det, i elevasjon, og flytter seg for hver 2° (trinnet og minste elevasjon ligger i alternativene); hvis Månen står lavt, venter den til den kommer høyere. STOP, eller en hvilken som helst annen rotorkommando, slår av følgingen. Knappen vises i tester med EME eller MOON i navnet, som ARRL EME.

**Dreieområde og overlapp.** Start og slutt på dreieområdet er som standard 0 og 360°. Noen rotorer dreier forbi en full runde, opptil 450° (f.eks. Yaesu G-450/G-800/G-1000 med GS-232, mange SPID): med **Slutt på dreieområdet** over 360 tar programmet **korteste vei** fra nåværende posisjon. Står antennen på 400° (altså 40° i overlappen) og du ber om 30°, går rotoren til 390° i stedet for å gå 370° tilbake; fra 350° mot 10° går den via nord og stopper på 370°. Gjelder GS-232, SPID, EasyComm og Hamlib (sjekk at modellen godtar mer enn 359°). **Nord-passerende (endestopp i sør)** er for rotorer som passerer nord; overlappen deres ligger i sør og skrives i **Overlapp i sør** (SPID, EasyComm og Hamlib; ikke GS-232). Den veiledede kontrollen spør om endestopp, overlapp og sektorer for hver rotor, og har **Test: drei 10°**, som bare starter med klikket. YA-ROT, PstRotator og den eksterne serveren håndterer dreieområdet selv.

### SO2R: OTRSP-enhet

YA-CONTEST styrer SO2R-omkoblere med protokollen **OTRSP** (Open Two Radio Switching Protocol fra K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI og lignende. Settes opp i **Impostazioni › Radio, keyer e audio › SO2R** (Innstillinger › Radio, keyer og lyd › SO2R).

| Felt | Standard | Hva det gjør |
|---|---|---|
| Dispositivo (Enhet) | ingen | OTRSP |
| Porta COM del dispositivo (Enhetens COM-port) | | omkoblerens serieport (også virtuell) |
| Velocità (Hastighet) | 9600 | 9600 8N1 ifølge protokollen |
| Cuffie (Hodetelefoner) | bare radioen med fokus | mono (RX1/RX2), stereo med radio 1 til venstre (RX1S/RX2S), omvendt stereo (RX1R/RX2R) |
| Banda al dispositivo (Bånd til enheten) | av | ved hvert båndskifte sendes BAND1 og AUX1 med Yaesu BCD-koden (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), for hjelpeutgangene brukt som banddekoder |

Hva programmet gjør:

- Ved oppstart spør det om navn og fastvare (**?NAME**, **?FW**) og viser dem i linjen; noen enheter svarer ikke, og kommandoene sendes likevel. Deretter sender det **TX1** og hodetelefonvalget for radioen med fokus.
- **Før hver sending** fra programmet (CW, RTTY, tale, TUNE) flytter det sendefokuset til radioen som sender (TX1/TX2) og venter 20 ms på releene. **Aldri under sending**: kommandoen avvises.
- Hodetelefonene følger radioen med fokus, på valgt måte. Hvis enheten ikke kan stereo, eller omvendt, bruker den det den kan (protokollens regel).
- Hvis enheten ber om å avbryte sendingen (hendelsen **$AB**, for eksempel fordi du byttet radio fra panelet dens under PTT), avbryter programmet den.
- PTT og CW kan gå via RTS- (PTT) og DTR-linjen (CW) på samme port: velg den porten for PTT (rts) og for CW (dtr) i fanen **Trasmissione** (Sending).

**Prova manuale** (Manuell test): knappen **Prova manuale…** åpner et panel med TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, utgangen AUX1 og spørringene «?» (ping), ?NAME, ?FW, ?TX og ?RX. Under står loggen over det som går over porten. Det bruker enheten som allerede er på, eller åpner porten valgt i vinduet.

> ⚠ Advarsel: I dag styrer YA-CONTEST **bare én radio**: fokuset er alltid på radio 1, og radio 2 kan bare prøves fra det manuelle panelet. For full SO2R mangler radio nr. 2 (CAT), den andre inntastingslinjen, tastene for å bytte fokus og stereo (som Ctrl+Alt i DXLog) og vekslende CQ mellom de to radioene. Protokollen er testet med en simulert enhet, ikke med en ekte omkobler.

## 11. Cluster og spotter

I **Impostazioni › Rete…** (Innstillinger › Nettverk…), delen **Cluster / RBN / skimmer**, velger du en node fra listen: 58 offentlige noder med CW/RTTY-skimmer (filen `data/clusters.csv`), først RBN-serverne, deretter de italienske nodene, de europeiske og resten av verden. Ved siden av navnet står skimmertypen. Eller velg en av dine to **indirizzi tuoi** (egne adresser, host:port). Med **Connetti all'avvio** (Koble til ved oppstart) kobler programmet seg til med kallesignalet ditt; som standard er det slått av. Hvis clusteret ikke sender noe på 15 minutter, kobler programmet seg til igjen av seg selv og sier det i linjen nederst.

| Aktivitet | Anbefalt node |
|---|---|
| CW-test | en node i nærheten med CW-skimmer |
| RTTY-test | `telnet.reversebeacon.net:7000`, eller et cluster med RTTY aktivert (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

Under en test er RBN-strømmen på hundrevis av spotter i minuttet: bruk heller en node i nærheten med filtre på serversiden. Filterkommandoene står i `docs/CLUSTER.md`.

### Bandmap

Panelet **Bandmap e cluster** (Bandmap og cluster) viser spotter på gjeldende bånd på frekvensen deres, uten grense for antallet (en spot forsvinner bare når den utløper, som standard etter 30 minutter), på en loddrett linjal som i QARTest:

- **linjal til venstre** med frekvensene; **klikk på linjalen**: radioen går til den frekvensen (verktøytipset under musen viser hvor);
- **oransje linje**: radioens frekvens; bandmappet følger den;
- **merket «CQ»** med en stiplet linje (bare HF): der du kalte CQ; et klikk går tilbake dit i RUN, som Ctrl+Q;
- **svakt merke «non chiamata»** (ikke kalt opp): en stasjon som er skrevet i S&P og forlatt før du kalte den opp (kapittel 5). Den går ikke til clusteret;
- **musehjul**: blar gjennom båndet; **Ctrl + musehjul** eller knappene **+ / −** i tittelen: zoom (valget huskes);
- etiketter nær hverandre overlapper ikke: de flytter seg en linje ned, med en strek som peker på den virkelige frekvensen;
- i alle automatiske layouter er bandmappet den første kolonnen til venstre;
- **Ctrl+A**: viser eller skjuler bandmappet (i den store layouten lukkes kolonnen og loggen blir bredere);
- i **Impostazioni › Rete…** (Innstillinger › Nettverk…), delen **Band map**: **rekkefølgen** (stigende eller synkende frekvenser ovenfra og ned) og de **ledige områdene**: hvis boksen er krysset av, farges de delene av båndet som ligger minst 500 Hz (CW, RTTY, digitale) eller 3,5 kHz (SSB, AM, FM) fra enhver spot med den valgte fargen (som standard gjennomsiktig grønn, #3338B000); begge verdiene endres der. De beregnes bare ut fra spottene som er mottatt: et område uten spotter er ikke nødvendigvis ledig på lufta. På VHF og UHF regnes ikke fyrsegmentene med, heller ikke det som ligger utenfor båndet (146 MHz på 2 m) og, i telefoni, den nedre delen med CW og EME (under 144,150). Fra 50 MHz og opp, i telefoni, avhenger avstanden av styrken som vises i spekteret: 3 kHz fra svake stemmer, opptil 10 kHz fra svært sterke. Hvis den automatiske CQ-en starter nær anropsfrekvensen (f.eks. 144,300), vises en advarsel, men CQ-en starter likevel. I den samme delen velger du **hvor lenge spottene blir stående**, fra 5 til 240 minutter: én varighet for dem som er skrevet av mennesker (cluster og chat), og én for de automatiske (RBN og skimmere), som standard 30 og 30. Den samme varigheten gjelder for panadapteren. Blir band map for full med RBN, setter du den andre ned;

- farger som i N1MM: i grønt de som er verdt minst to forskjellige multiplikatorer, i rødt de som er verdt én, i lyseblått de nye, i grått gjennomstreket dublettene; i matt grått (ikke gjennomstreket) stasjonene reglene ikke lar deg kjøre (ARRL DX fra Italia: de som ikke er W/VE). De forblir synlige, teller som opptatte frekvenser i de ledige områdene for CQ, og Ctrl+Opp/Ned hopper over dem; statusen beregnes på nytt mot loggen ved hver endring, per bånd og per modus; Multiplikatorer er uthevet: kallesignal på hel grønn eller rød bakgrunn.
- **kommentaren i spotten teller**: programmet leser ut verdiene i utvekslingen som den åpne testen trenger, og bruker dem til å avgjøre om spotten er en multiplikator. Det gjenkjenner IOTA-referanser («IOTA EU-123», «EU123», «EU-123 Isle of X»), lokatorer («JN61FW»; med to lokatorer i formen «IO91<ES>JN70» gjelder den andre, den spottede stasjonens), CQ-soner («Z14», «zone 14», «CQZ 14») og ITU-soner («ITU 28»), kodene i testens lister (provinser, amerikanske delstater, VE-provinser, seksjoner…) når det bare er én i kommentaren eller nøkkelordet står der («PROV NA», «STATE IN», «DOK P03»). Vanlige ord som ligner koder (IN, OR, ME, NA, TO…) gjelder bare etter nøkkelordet. Det en spot har sagt, forblir kjent for stasjonen også når det kommer en senere spot uten kommentar (f.eks. fra RBN); sier kommentaren ingenting, gjelder loggen, call history, landet (IOTA) og de kjente lokatorene;
- i IOTA-tester står den leste referansen ved siden av kallesignalet; er multiplikatoren allerede kjørt i spottens modus, men mangler i den andre modusen på samme bånd, vises **→SSB** (eller **→CW**), og når spotten kommer, en kort melding nederst («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Dette gjelder alle tester der multiplikatorene teller per modus;
- spotter på bånd utenfor testen tas ikke med; spotter i moduser utenfor testen vises ikke (modusen er den som er oppgitt i spotten, ellers utledes den fra frekvensen);
- **bare én plass**: av en stasjon blir bare den siste spotten per bånd og modus stående; ligger to spotter innenfor 1 kHz, gjelder den mest nøyaktige frekvensen. Usikre spotter («forse …» (kanskje …)) har ikke multiplikatorenes fylte bakgrunn;
- **klikk** på en spot: QSY, kallesignal i feltet og overgang til S&P, som N1MM. Radioen tar også **spottens modus**, hvis spotten oppgir den, hvis testen har bare én modus, eller hvis frekvensen ligger i en tydelig del av båndet (20 m: CW opp til 14070, SSB fra 14112; 144, 432 og 1296 MHz: CW under ,150, SSB derfra og opp), og bare hvis testen omfatter den; i de usikre delene endres ikke modusen;
- **split og RIT** slås av når du går til en spot, skriver en frekvens eller bytter bånd; dreier du VFO-en, blir de stående. Hvis kommentaren sier hvor stasjonen lytter («UP 2», «DN 1», «QSX 14205»), viser spotten det, og **et nytt klikk på den samme spotten slår på split** på den frekvensen. «UP» uten tall betyr 1 kHz i CW og digitale moduser, 5 kHz i telefoni;
- **Ctrl+↑ / Ctrl+↓**: forrige eller neste spot på båndet; dubletter, «forse …»-spotter (kanskje …) og spotter skjult av filtrene hoppes over;
- **høyreklikk** på en spot: fjern den, eller **… è di…** (… er fra…) for å gi stasjonen riktig land (kapittel 5);
- **under sending** (CW-, RTTY- eller talemelding, CW-tastatur, PTT lukket, eller radioen som sier den er i TX, også med mikrofonens PTT eller pedalen) gjelder: klikk på spotter og linjal, Ctrl+↑/↓, klikk på etiketter og spekteret i panadapteren og QSY bedt om av VHF-modulen **flytter ikke radioen**: bare varselet «In trasmissione: QSY bloccato» (Sender: QSY sperret) vises. Slik endrer ikke et uoppmerksomt klikk frekvensen (og forsterkerens eller banddekoderens bånd) mens det går ut RF. Også lytterunden og den automatiske dreiingen stopper. Hvis radioen alltid ser ut til å sende, slår du av **Trasmissione letta dalla radio** (Sending lest fra radioen) (kapittel 15).

**Filtre.** Knappen **Filtri** (Filtre) i tittelen på band map åpner en meny; valgene huskes fra start til start og gjelder også etikettene i panadapteren (og panadapteren i VHF-modulen) og Ctrl+↑/↓:

- **Vis kjørte stasjoner på frekvensen deres**: stasjoner kjørt i S&P blir stående i band map der du kjørte dem, så lenge som valgt i **Behold kjørte stasjoner i** (standard 1 time). Hvis en spot fra cluster plasserer dem et annet sted, flyttes de straks. QSO-er kjørt i Run merkes ikke: der er frekvensen din;
- **Merk stemmer sett på panadapteren (SSB?)**: se panadapteren;
- **Stemmer der det er en kjørt stasjon: i grått («kanskje…») og hoppes over med Ctrl+Opp/Ned**: på som standard;
- **Forkast FT8- og FT4-spotter**: på som standard, fjerner spottene som FT8-skimmere i noen cluster sender i titalls på samme frekvens. De gjenkjennes på modus, kommentar eller frekvens. Gjelder ikke hvis du kjører FT8 eller FT4 eller en rent digital test;
- **Nascondi i doppi** (Skjul dubletter);
- **Nascondi i già collegati (banda e modo)** (Skjul allerede kjørte (bånd og modus)): også stasjoner som reglene ville latt deg kjøre igjen;
- **Solo moltiplicatori** (Bare multiplikatorer);
- **Skjul lenger unna enn 800 km (fra 50 MHz og opp)**: av som standard; avstanden i km endres i **Innstillinger › Nettverk…**. Stasjoner uten kjent lokator blir stående, og det gjør også de som har skrevet til deg i chatten eller har en sked med deg;
- **Bare én plass per stasjon, bånd og modus; hopper over spotter med «kanskje…»**: på som standard;
- **Når du går til en spott, settes radioen i spottens modus (CW, SSB, RTTY)**: på som standard;
- **Ved stasjonsskifte slås split og RIT av, og split foreslås for spotter med «UP»**: på som standard;
- **Skimmere: også de som er i QSO**: om også stasjonene som skimmeren på denne PC-en hører svare en annen stasjon uten å kalle CQ, skal vises. Det velges for seg **på HF** (av som standard) og **fra 50 MHz og opp** (på som standard);
- **Punti minimi** (Minimum poeng): bare spotter som ville vært verdt minst så mange poeng (stasjoner som ikke kan kjøres, forsvinner);
- **kildene**: spotter fra cluster, RBN og skimmer i cluster, skimmer på denne PC-en, ON4KST-chat (bare panadapter);
- **Mostra tutto** (Vis alt) fjerner filtrene.
- **Varsle når jeg blir spottet**: et varsel når kallesignalet ditt dukker opp i clusteret mens du roper CQ, særlig hvis frekvensen eller kallesignalet er feil. Som standard på. Hvis reglene for klassen din forbyr cluster, ikke bruk det.

Med et filter på er knappen i fet skrift og viser hvor mange spotter den skjuler, f.eks. «Filtri (12)». Grå stasjoner som ikke kan kjøres, forblir synlige til et filter fjerner dem. Skjulte spotter **teller likevel** som opptatte frekvenser i de ledige plassene for CQ: en skjult dublett får ikke en ledig plass til å dukke opp der noen er på lufta.

Uten cluster sier panelet «Cluster non collegato: Impostazioni › Rete.» (Cluster ikke tilkoblet: Innstillinger › Nettverk.).

**Sende en spot.** Makroen `{SPOT}` (som standard CW F10) sender `DX frequenza nominativo` (DX frekvens kallesignal) for kallesignalet i feltet. **Alt+F3** gjør det samme; med tomt felt sender den den siste QSO-en som er kjørt her, med **dens egen** frekvens, hvis den er under 10 minutter gammel. **Ctrl+Alt+F3** melder deg selv: i tester der programmet vet at det er forbudt, ber det først om bekreftelse (**Manda lo stesso** (Send likevel) eller **Annulla (Esc)** (Avbryt (Esc))); i de andre kontrollerer du reglene selv.

### Båndåpninger (fra spotter)

**Vis › Båndåpninger (fra spotter)…** viser for hvert HF-bånd på denne plassen og hvert kontinent hvor mange ulike stasjoner som er hørt fra ditt kontinent de siste 10 minuttene, og utviklingen de siste 3 timene. Med minst 5 stasjoner utheves båndet: det er åpent. Et klikk på båndet setter radioen dit. Clusteret må være tilkoblet, helst med RBN.

### Hvor jeg høres (RBN)

**Vis › Hvor jeg høres (RBN)…** viser hvilke skimmere som hører CQ-en din: for hvert bånd på denne plassen og hvert kontinent hvor mange det er de siste 15 minuttene, medianstyrken og utviklingen de siste 3 timene. Under står listen over skimmerne, sterkeste først. Den hjelper deg å velge bånd og antenne, eller å se om det lønner seg å bytte frekvens. Skimmere hører bare CW og RTTY, og det trengs en cluster-node som sender RBN-spotter.

## 12. Multi-operatør

Flere kopier av YA-CONTEST i et nettverk deler loggen, med sendings-interlock. Det stilles inn i **Impostazioni › Rete…** (Innstillinger › Nettverk…), delen **Multi-operatore (più PC in rete)** (Multi-operatør (flere PC-er i nettverk)).

1. Alle plassene åpner samme test.
2. På én plass: **Collega più postazioni** (Koble sammen flere plasser) slått på, **Questa postazione** (Denne plassen) = principale (hovedplass).
3. På de andre: secondaria (sekundær), med **Indirizzo della principale** (Hovedplassens adresse, f.eks. 192.168.1.10).
4. **Nome della postazione** (Plassens navn) forskjellig på hver (f.eks. RUN1, MULT; tomt = PC-ens navn). Hvis to PC-er har samme navn, blir den andre avvist med en melding som sier at navnet må endres.
5. Samme **Porta TCP** (TCP-port, standard 12070). **Parola segreta** (Hemmelig ord) lages av hovedplassen selv: på de andre skal det ikke skrives inn.
6. **Trasmettitore** (Sender): 1 (run) eller 2 (mult / TX2).

**Slippe inn en PC.** Første gang ber en sekundær plass om å bli med: øverst, på begge PC-ene, vises den samme koden på 6 sifre. Stemmer den, trykker du **Accetta** (Godta) på hovedplassen. PC-en får ordet og blir stående blant **PC di fiducia** (Klarerte PC-er) (**Impostazioni › Rete…** (Innstillinger › Nettverk…)): de neste gangene kommer den inn av seg selv. Etter **Rifiuta** (Avvis) maser ikke den PC-en: **Chiedi di nuovo** (Spør på nytt) prøver igjen.

Hvis en klarert PC melder seg med en annen nøkkel, stopper nettverket og spør: trykk **È lo stesso PC** (Det er samme PC) bare hvis du har installert den på nytt eller lagt inn en eldre versjon. **Togli** (Fjern), på hovedplassen, tar en PC ut og endrer ordet; de andre får det nye av seg selv.

En PC med en eldre versjon kan ikke spørre: oppdater den, eller kopier ordet dit for hånd (**Mostra** (Vis) eller **Copia** (Kopier) på hovedplassen). Oppdater alle PC-ene samtidig, aldri mens en test pågår.

QSO-ene og QTC-ene fra hver plass kommer inn i de andres logg; endringer og slettinger også. En logg som allerede er fylt, starter med den første synkroniseringen. Tilkoblingens status vises i linjen nederst. Ved siden av loggen ligger filen `.multiop.json` med delingens status. I tester med løpenummer blir nummeret **reservert hos hovedplassen** når du sender utvekslingen (i telefoni når du går fra kallesignalet til utvekslingen): det er dette som havner i loggen, og så lenge nettverket virker, sender to operatører aldri det samme. Hvis QSO-en ikke fullføres, blir nummeret et hull i rekken. Hvis hovedplassen ikke svarer, sier et varsel at telleren på den aktuelle PC-en brukes.

**Forskjellig logg.** Hvis loggen på en sekundær plass har et annet kallesignal (også når den er tom), eller QSO-er mer enn 3 timer unna dem i nettverket, utveksles ingen QSO-er før du velger: **Log nuovo vuoto** (Ny tom logg: den fylles med QSO-ene i nettverket; den nåværende blir liggende i arkivet), **Unisci** (Slå sammen: de to loggene blir til én, for alle) eller **Annulla** (Avbryt: plassen forblir frakoblet; **Collega** (Koble til), i stripen øverst, prøver igjen). En prøvelogg laget kort tid før testen kan se lik ut: kontroller selv.

**PC-enes klokke.** Hvis klokken på en plass og klokken på hovedplassen skiller seg med mer enn 2 sekunder, vises en advarsel. Klokkene endres ikke: synkroniser dem i operativsystemet.

**CLEARLOG og slettinger.** I nettverk er det bare én logg. **CLEARLOG** kan bare gis fra hovedplassen og tømmer loggen på alle plassene, etter at det er laget en kopi av den (kapittel 16). Også en QSO slettet med Del forsvinner fra alle: er den logget på en annen plass, sier spørsmålet hvilken.

### Plasser i nettverket og meldinger (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (Vis › Plasser i nettverket og meldinger…) (**Alt+J** eller **Alt+I**, som også lukker det) åpner et vindu som viser hva hver plass gjør: operatør, bånd, frekvens, modus, RUN eller S&P, antall QSO-er, siste QSO og båndene den kan bruke (kolonnen **Sue bande** (Plassens bånd)). Din egen linje er uthevet; den gule prikken er hos den som sender. Hvis en annen plass har valgt bånd som også er dine, sier en stripe øverst det: **Va bene così** (Det er greit) fjerner den. Den blokkerer ingenting.

- **Meldinger.** Skriv nederst og trykk **Enter**: markøren går tilbake til kallesignalet. **Alt+G** tar deg rett til skrivefeltet. I **A:** (Til) velger du **tutti** (alle) eller én enkelt plass, også med et klikk på linjen dens. Stjernen markerer meldinger som bare er skrevet til deg.
- **Passa nominativo** (Gi videre kallesignal) sender kallesignalet i feltet, frekvensen og modusen til den valgte plassen. Mottakeren får knappen **Vai a …** (Gå til …) og spotten i sin egen band map.
- Når det kommer en melding, vises vinduet av seg selv, og markøren blir stående i kallesignalet. Hvis du slår av **Compare da sola quando arriva un messaggio** (Vises av seg selv når det kommer en melding), står meldingen i linjen nederst når vinduet er lukket.

Meldingene beholdes så lenge programmet er åpent.

### Hvis hovedplassen stopper

Hvis hovedplassen svarer, men ikke slipper PC-en inn, står det «Non collegato» (Ikke tilkoblet) og årsaken i stripen: hemmelig ord, klokke, navn som allerede er i bruk, en annen test. Da vises ikke **Diventa principale** (Bli hovedplass): det ville blitt to av dem.

Etter 5 sekunder uten svar vises stripen «Rete caduta dalle …» (Nettverket nede siden kl. …) øverst på de sekundære plassene. Alle fortsetter å logge på sin egen PC.

1. På **bare én PC** trykker du **Diventa principale** (Bli hovedplass) og bekrefter: fra da av er det den som gir løpenumre og sendetillatelser.
2. De andre plassene i det samme lokalnettet kobler seg til den av seg selv, og QSO-ene slås sammen uten duplikater. Med VPN, eller hvis brannmuren blokkerer kunngjøringene (UDP, samme nummer som TCP-porten), endrer du **Indirizzo della principale** (Hovedplassens adresse) for hånd i **Impostazioni › Rete…** (Innstillinger › Nettverk…).
3. Når den gamle hovedplassen er tilbake, spør den hva den skal gjøre: **Diventa secondaria** (Bli sekundær) eller **Resta principale** (Forbli hovedplass).

Løpenumre sendt fra to plasser mens nettverket var nede, blir meldt (**Vedi** (Vis) viser listen), men aldri endret: det er dem motstasjonene har tatt ned. Stripen om at nettverket er nede, slås av i **Impostazioni › Rete… › Rete caduta** (Innstillinger › Nettverk… › Nettverket nede).

### Senderegler

Med **Regole di trasmissione** (Senderegler) satt til «Automatica (dal contest e dalla categoria)» (Automatisk (fra testen og klassen)) kommer reglene fra den åpne testens regler og fra klassen (kapittel 4):

| Klasse | Test | Regler |
|---|---|---|
| single-op | alle | ett signal om gangen; båndskifter bare begrenset hvis klassen gjør det (f.eks. EUHFC: 10 skifter av bånd og modus per time) |
| MULTI-OP, LIMITED eller UNLIMITED | alle | ett signal per bånd |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | to signaler på forskjellige bånd, høyst 8 båndskifter per time per sender |
| MULTI-OP, TWO | ARRL DX | som over, med 6 skifter per time |
| MULTI-OP, TWO | IARU HF | to signaler på forskjellige bånd |
| MULTI-OP, ONE | CQ WW CW og SSB, All Asian, ARI DX, Russian DX, SAC | run pluss mult-stasjon på et annet bånd, bare nye multiplikatorer; 10 minutter per bånd |
| MULTI-OP, ONE | CQ WW RTTY | run pluss mult-stasjon på et annet bånd, bare nye multiplikatorer; høyst 8 båndskifter per time per sender |
| MULTI-OP | WAE | run pluss mult-stasjoner på andre bånd, bare nye multiplikatorer; 10 minutter per bånd bare for run-stasjonen |
| MULTI-OP, ONE | CQ WPX, ARRL DX | ett signal om gangen, høyst 10 båndskifter per time |
| MULTI-OP, ONE | IARU HF | ett signal om gangen, 10 minutter per bånd |
| MULTI-OP, ONE | WW Digi | ett signal om gangen, høyst 8 båndskifter per time |
| MULTI-OP, ONE | ARRL 10 m | ett signal om gangen |

De andre testene følger sin egen definisjon. Vinduet sier hvilken regel som gjelder for den åpne testen. De andre valgene i listen tvinger fram et bestemt regelverk.

Før hver sending (makro, tale, TUNE, CW-tastatur) ber plassen om tillatelse; hvis reglene ikke tillater det, starter ikke sendingen, og linjen nederst sier hvorfor. Mult-stasjonen sender bare hvis gjeldende kallesignal er en ny multiplikator, der regelen krever det.

**TX forbudt.** Når regelen ikke lar deg sende, blinker et rødt felt over loggen med den gule teksten **TX VIETATO** (TX forbudt), årsaken og hvor lenge det er igjen: «20 m libera alle 18:32 · mancano 4:10» (20 m ledig kl. 18:32 · 4:10 igjen), «cambi finiti: libera alle …» (skiftene er brukt opp: ledig kl. …), «stazione mult: solo nuovi moltiplicatori» (mult-stasjon: bare nye multiplikatorer), «è la banda della run» (det er run-stasjonens bånd), eller hvilken plass som sender. CW, RTTY, digitale moduser, talemeldinger og TUNE er blokkert, også hvis nettverket faller ut; **mikrofonen er det ikke**: i telefoni bestemmer du selv. En QSO kjørt mens regelen forbød det, blir stående i loggen og havner blant dem som bør kontrolleres (kapittel 5). Feltet slås av i **Impostazioni › Rete… › TX VIETATO** (Innstillinger › Nettverk… › TX forbudt); blokkeringen består.

**Én operatør, to PC-er og to radioer.** Meldingen i en QSO stopper CQ-en på den andre radioen, også den automatiske; trykk F1 for å ta den opp igjen. Hvis den andre holder på å sende meldingen i en QSO, venter din og starter av seg selv når den er ferdig, høyst i 30 sekunder; **Esc** fjerner den. Her fører ikke signalet fra den andre radioen til at **TX VIETATO** (TX forbudt) vises.

**Flere operatører på samme bånd.** QSO-en går foran CQ-en. Hvis en annen plass er i QSO, stopper din automatiske CQ, sendelinjen sier hvem det ventes på («CQ: aspetto, POSTO2 è in QSO con DL1ABC» (CQ: venter, POSTO2 er i QSO med DL1ABC)), og deretter fortsetter den av seg selv. Den andres QSO gjelder så lenge plassen har kallesignalet i feltet, og i 45 sekunder etter dens siste sending. F1 trykket for hånd, uten automatisk CQ, starter med en gang. Slås av i **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Innstillinger › Nettverk… › Automatisk CQ og de andres QSO-er).

**Hvem som kjørte QSO-en.** Skriv **RUN** eller **MULT** i kallesignalfeltet for å si om denne PC-en er sender 1 eller 2. Også med bare én PC gjelder de for QSO-ene som følger, hvis klassen har to signaler. Nummeret går i den siste kolonnen i Cabrillo og rettes i **Modifica QSO** (Rediger QSO).

> ⚠ Advarsel: Reglene kommer fra testdefinisjonene, og regelverkene endres fra år til år: kontroller dem før testen. Multi-operatør er bare prøvd med simuleringer, ikke med to virkelige PC-er i nettverk: gjør en prøve før testen.

### IAC i gruppe: flere operatører, hver med sitt eget kallesignal

I IAC brukes hvert kallesignal bare av innehaveren. En gruppe kan kjøre med én enkelt logg, fra samme PC eller fra flere PC-er i nettverk: hver operatør har sine egne dubletter, bonuser, poeng og EDI-filer. Med et seksjonskallesignal (IQ) forblir loggen felles, med operatørene i operatørfeltet.

**Operatørene.** I **Impostazioni › Operatori, ognuno col suo nominativo…** (Innstillinger › Operatører, hver med sitt eget kallesignal…) trykker du **Aggiungi un operatore** (Legg til en operatør) og skriver kallesignal, lokator, watt, navn, e-post, PClub (koden for ARI-seksjonen, 3 tegn) og, hvis det trengs, underklassen. Står lokator og watt tomme, gjelder de til loggens innehaver. Øverst står reglene du bør kjenne før du begynner. Retter du et kallesignal, også innehaverens, endres det i QSO-ene som allerede er kjørt, og i de uferdige oppføringene, her og på de andre tilkoblede plassene; den som kjører der med det kallesignalet, får det riktige. En ny logg begynnes av innehaveren.

**Bytte operatør.** Klikk på kallesignalet ved siden av **Operatore:** (Operatør:), under feltene, og velg hvem som kjører nå; eller skriv **OPON** og Enter. Fra da av er kallesignal, lokator og effekt operatørens egne i meldingene, i QSO-ene og i poengsummen. I loggen sier kolonnen **Operatore** (Operatør) hvem hver QSO tilhører. Når loggen åpnes igjen, fortsetter den med den som kjørte sist.

**Flere PC-er i nettverk.** Hver QSO tilhører fortsatt den som kjørte den. Men **operatørenes data går ikke over nettverket**: kallesignal, lokator og resten må skrives på hver PC. Bare rettelsen av et kallesignal sendes videre, til PC-ene som er tilkoblet i det øyeblikket: på en PC som var frakoblet, retter du det også der. Hvis det kommer en QSO fra en operatør som ikke finnes der, vises **⚠ NOMINATIVO: da completare** (⚠ KALLESIGNAL: må fullføres) på linjen **Operatore** (Operatør): klikk, kontroller kallesignal og lokator, og trykk **OK**. Operatørens QSO-er teller ikke for de andre; så lenge lokatoren er tom, regnes km fra innehaverens. Står det «?» i stedet for kallesignalet, skriver du hvem som har kjørt de QSO-ene.

**Kopier fra forrige logg.** Lager en liste, **logger ingen QSO-er**: reglene krever at hver operatør virkelig kjører sine egne.

- Listen viser stasjonene som den forrige operatøren, eller en annen du velger, har kjørt på det båndet og i den runden.
- Et klikk på en stasjon, eller **Alt+D** for den første, setter kallesignalet og lokatoren i feltene, til bekreftelse. Frekvensen endres ikke, og ingenting sendes.
- Kall opp stasjonen og kjør QSO-en: den går i loggen med Enter, med sin egen rapport og sin egen tid. Deretter forsvinner stasjonen fra listen.

**Én EDI per operatør og per bånd.** **File › Prepara i log EDI per l'invio…** (Fil › Klargjør EDI-logger for innsending…) skriver alle på én gang; med **File di:** (Filer for:) velger du hvem du vil se kontrollen for. Hver operatør sender inn sine egne. Underklassen (NEWBIE, PORTATILE) går i filens merknader. Hvis du importerer EDI-, Cabrillo- eller ADIF-filen til en operatør som ikke finnes i loggen, kommer vedkommende med i gruppen med QSO-ene sine; sammendraget før importen sier det. Kontroller deretter dataene blant operatørene.

**Hva som går ut, og med hvilket kallesignal.** En QSO går bare ut med kallesignalet til den som kjørte den. Der tjenesten bare holder ett kallesignal, utelates de andre QSO-ene, og et varsel sier hvor mange det er.

| Utgang | QSO-er som sendes | Kallesignal |
|---|---|---|
| LoTW, og QRZ fra sendevinduet | de til den som kjører nå; for de andre bytter du operatør og gjentar | den som kjører, med sin egen Station Location og sin egen QRZ-nøkkel |
| QRZ, mens du kjører | innehaverens | innehaveren |
| Club Log | de til én enkelt operatør | det som er skrevet i **Nominativo del log** (Loggens kallesignal); er det tomt, innehaveren |
| QLog, ADIF, CSV, QSL-etiketter | alle | hver sitt eget |
| UDP-sendeveier | alle; har veien et **nominativo di stazione** (stasjonskallesignal), bare dets egne | hver sitt eget |
| Cabrillo og sammendrag | de til den som kjører nå | den som kjører |
| EDI | alle, én fil per operatør og per bånd | hver sitt eget |
| Nettbasert poengsum | poengsummen til den som kjører nå | den som kjører |
| Kopi til stasjonsloggen | de med kallesignalet til den loggen | stasjonsloggens |

> ℹ Merk: En advarsel vises hvis kallesignalet ditt har /QRP, /P eller /M, eller hvis du i gruppe er i CW eller digitalt: reglene forbyr det, programmet blokkerer ikke. Aldri to operatører i sending samtidig. Linjen **Operatore** (Operatør) slås av med **Operatori in gruppo** (Operatører i gruppe) (kapittel 15).

## 13. Nettverk: Club Log, QRZ, QLog, nettbasert poengsum, WSJT-X

Alt i **Impostazioni › Rete…** (Innstillinger › Nettverk…); med OK starter tilkoblingene på nytt.

### Andre programmer (UDP)

**Messaggi UDP come N1MM** (UDP-meldinger som N1MM) (til 127.0.0.1:12060): RadioInfo og spotter, for programmer som HamContestMap, rotorer, statistikk og **nettverksbanddekodere**. QSO-ene sendes via sendeveiene. Flere mål skilles med mellomrom, f.eks. `127.0.0.1:12060 192.168.1.255:12060` (det andre er kringkastingen på hjemmenettet).

**RadioInfo** sendes **straks** ved hvert skifte av bånd, modus, sending (start og slutt på TX), split eller TX-frekvens, Run/S&P, og når frekvensen flytter seg mer enn terskelen **RadioInfo subito oltre (Hz)** (RadioInfo straks over (Hz); standard 1000 Hz; små flyttinger summeres). Raske endringer, som en VFO som dreies fort, samles: høyst 5 pakker i sekundet, og siste tilstand sendes alltid. Uten endringer sendes den likevel hvert 10. sekund, som i N1MM. Pakken har feltene fra N1MM-dokumentasjonen: `Freq` og `TXFreq` i **tiere av Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` og `FocusRadioNr` (i dag 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (operatøren på vakt), `FunctionKeyCaption` (siste F-tast brukt), `RadioName` og `IsConnected` (radioen tilkoblet via CAT).

**Nettverksbanddekodere.** Banddekodere som leser N1MMs RadioInfo, som **StationLink 8** og **GhostBD** fra HRS (Ham Radio Server), kobler antenner og filtre ut fra `Freq` og `RadioNr`: legg til banddekoderens adresse (eller nettverkets kringkastingsadresse) i målet, med porten den lytter på, vanligvis 12060. I StationLink er skalaen «Hz per unit = 10». Med straks-sending kobler banddekoderen like etter båndskiftet, ikke først opptil 10 sekunder senere.

**Vie d'invio dei QSO** (Sendeveier for QSO-er): hver loggført QSO sendes ut på alle påslåtte veier, så mange man vil, hver med sitt eget format, adresse og port (flere mottakere med «;»):

| Format | For | Merknader |
|---|---|---|
| N1MM (XML) | HamConnect fra HamAward (127.0.0.1:12060), N1MM og programmer som leser det | også rettelser og slettinger av QSO-er |
| WSJT-X ADIF | stasjonslogger som mottar QSO-er fra WSJT-X (f.eks. Log4OM på 2237), andre logginstanser | som meldingen «Logged ADIF» fra WSJT-X |
| ADIF | logger som tar imot en QSO i ADIF via UDP | ren ADIF-tekst |

**nominativo di stazione** (stasjonskallesignal) for en vei erstatter ditt eget på den veien: det brukes for en Award på HamAward, som vil ha spesialstasjonens kallesignal. I gruppe i IAC sender veien derimot bare QSO-ene med det kallesignalet (kapittel 12). Som standard finnes to veier: HamConnect/N1MM og stasjonsloggen på 2237 (av).

> ⚠ Advarsel: Ikke send en vei til samme port som YA-CONTEST mottar fra WSJT-X på: to programmer på samme maskin kan ikke lytte på samme port (unntatt med multicast). YA-CONTESTs egne QSO-er som kommer tilbake, ignoreres uansett.

**WSJT-X / JTDX / MSHV / NBMODES** (standard av, port 2237): dekodingene vises i Testo ricevuto (Mottatt tekst), QSO-er logget av WSJT-X kommer automatisk inn i loggen («Registrato da …», Logget av …), med den dekodede lokatoren hvis utvekslingen ikke inneholder den; samme QSO som kommer to ganger, forkastes. Modusen følger WSJT-X bare hvis radioen står i DATA, eller hvis det ikke er noe CAT; i CW, SSB og FM gjelder fortsatt radioens. I tester uten telefoni følger den WSJT-X også i SSB. Uten CAT er det WSJT-X som oppgir båndet: 28,074 MHz er 10 meter, eller 144 MHz hvis den transverteren finnes i **Tabella per banda…** (Tabell per bånd…) og testen bare er VHF. Hvis testen ikke tillater den modusen, går ikke QSO-en i loggen: den blir i loggen til WSJT-X, og en melding sier det. Hvis porten allerede brukes av et annet program (JTAlert, GridTracker, en annen logger), bruk **Indirizzo multicast** (Multicastadresse) 224.0.0.1, den samme i WSJT-X (Settings › Reporting › UDP Server): da mottar alle. Bare programmer som kjører på denne PC-en, teller; hvis din WSJT-X er på en annen datamaskin, slår du på **Da un altro PC** (Fra en annen PC).

### Nettbasert poengsum

Nettbasert poengsum publiserer den oppgitte poengsummen din på resultattavler i sanntid mens testen pågår. **Som standard er den av**: YA-CONTEST sender ingenting før du slår den på selv.

**Slik slår du den på.** På to måter, etter eget valg:

- for én test: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Innstillinger › Data og klasse for denne testen… › Send poengsum), eller **Impostazioni › Rete… › Questo contest** (Innstillinger › Nettverk… › Denne testen);
- for alle tester: **Impostazioni › Rete… › Tutti i contest** (Innstillinger › Nettverk… › Alle tester).

Nye tester starter alltid avslått, med mindre du har valgt **Tutti i contest** (Alle tester).

**Hva som sendes og til hvem.** Hvert **n. minutt** (standard 5, fra 2 til 60) sendes en XML-melding `<dynamicresults>`, samme format som N1MM, Win-Test, DXLog og QARTest. Den inneholder:

- kallesignal, operatører (bare kallesignalene) og klubb;
- klassen i testen: operatør, assistanse (ASSISTED eller NON-ASSISTED), bånd, effekt, modus, sendere, stasjon, tid og overlay;
- CQ- og ITU-sone, seksjon eller provins, DXCC-prefiks og lokator;
- per bånd QSO-er, poeng og multiplikatorer; deretter totalene og poengsummen.

Loggen sendes ikke: ingen kontaktede kallesignaler, ingen e-post, ingen adresse. Velg serverne:

| Server | Hvordan det sendes | Konto |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST til `https://contestonlinescore.com/post/`, XML i UTF-8, HTTP Basic-autentisering | Gratis profil på contestonlinescore.com/profile: **Nominativo COSB** (COSB-kallesignal) og **Password COSB** (COSB-passord). Hovedkallesignalet autentiserer også de andre kallesignalene i profilen. |
| **contestscope.com** (ContestScope) | Ingen egen sending: ContestScope viser poengsummene som kommer til COSB | Avkrysning slår på COSB. ContestScope-kontoen trengs bare for de personlige visningene (MY RACE, Cockpit). |
| **contest.run** (Live Score fra R4WW) | POST til `http://contest.run`, samme XML | Valgfritt. Uten **utente** (bruker) og **password** (passord) er sendingen anonym, og under testen vises kallesignalet delvis skjult. Med en registrert bruker (gratis, må være lik kallesignalet i testen) er poengsummen beskyttet. Den dokumenterte adressen er ikke kryptert. |
| **Altri server** (Andre servere) | Én per linje, samme XML (f.eks. `https://hamscore.com/postxml/`), med felles **Utente** (Bruker) og **Password** (Passord) | Avhenger av serveren. |

Noen tester har forskjellige navn fra server til server, og YA-CONTEST tilpasser dem selv. For eksempel blir ARI-seksjonstesten ARI-SEZIONI. IARU R1 VHF blir VHF-REG-1 på COSB og REG1-50, REG1-145 eller REG1-432-UP på contest.run, avhengig av båndet i klassen.

**Feil og nye forsøk.** Linjen viser et varsel bare når utfallet endrer seg. Varslene er på italiensk: kallesignal eller passord ikke godtatt, testen stengt eller ikke gjenkjent, klasse avvist, server ikke tilgjengelig. Uten nettverk, eller med serveren midlertidig ute av drift, prøves sendingen igjen etter 1, 2, 4 … minutter, aldri oftere enn det valgte intervallet. Feil som ikke løser seg selv, som et feil passord eller en stengt test, prøves igjen først ved neste intervall. Bare den siste poengsummen teller: mellomliggende som ikke ble sendt, forkastes. **Ultimo invio** (Siste sending) viser utfallet, og **Invia ora** (Send nå) sender med en gang, med innstillingene som allerede er lagret.

**Når den sendes.** Poengsummen sendes av seg selv under testen og i inntil 6 timer etter slutten. Hvis du åpner loggen igjen senere for å rette den, sendes ingenting mer; **Invia ora** (Send nå) sender den likevel, én gang. Hvis programmet ikke kjenner testens datoer, sendes den alltid.

> ℹ Merk: Sammenlignet med tidligere versjoner har sendingen gått over til formatet som contestonlinescore.com dokumenterer: rå XML med kallesignal og passord. Før ble et skjemafelt sendt uten autentisering. Hvis du hadde slått på **Invia il punteggio** (Send poengsum), blir valget stående og gjelder for alle tester. Ved første oppstart minner et varsel deg om å legge inn COSB-kallesignal og -passord. Hvis den var av, forblir den av.

> ⚠ Advarsel: Noen regler begrenser hva en NON-ASSISTED stasjon kan se på under testen. ContestScope skjuler for eksempel bånddetaljene etter den oppgitte klassen. Sjekk reglene for testen.

### Sikkerhetskopi

**Cartella di copia (anche cloud)** (Kopimappe (også sky)): for eksempel mappen til OneDrive eller Dropbox, eller en minnepinne. Skriv den inn eller velg den med **Sfoglia…** (Bla gjennom…). Loggen kopieres for hver 10. QSO og hvert 10. minutt til en ny fil, `… .copia-data-ora.yalog`; de siste 5 kopiene av hver logg beholdes.

Hvis mappen mangler, foreslår en gul stripe øverst den når du åpner en ny test: **Scegli la cartella…** (Velg mappe…), **Non chiedermelo più** (Ikke spør meg igjen) eller **Chiudi** (Lukk) (feltet **Senza cartella** (Uten mappe)). Hvis kopieringen slutter å virke, for eksempel fordi minnepinnen er tatt ut, sier stripen det med årsaken til den virker igjen; den åpne loggen røres ikke.

### Club Log

Med **Invia i QSO a Club Log** (Send QSO-er til Club Log) går hver nettopp loggede QSO til clublog.org i testen **DXpedition**; med **Anche nei contest** (Også i tester) i alle tester. Uten nettverk blir QSO-ene stående i køen og sendes når nettverket er tilbake. Hvis Club Log avviser en QSO, sier linjen nederst hvilken og hvorfor, og de andre sendes fortsatt. Det kreves **E-mail** (E-post), **Password** (Passord; helst Club Logs «Application Password»), **Nominativo del log** (Loggens kallesignal; tomt = det for den åpne testen) og **Chiave API** (API-nøkkel), som Club Log gir ut på forespørsel til sin helpdesk.

**File › Invia tutto il log a Club Log** (Fil › Send hele loggen til Club Log) sender hele loggen i én fil: for første opplasting eller etter et langt fravær av nettverk. I gruppe i IAC sendes bare QSO-ene for ett kallesignal (kapittel 12).

### QRZ.com

**Cerca i nominativi su QRZ** (Slå opp kallesignaler på QRZ): etter en kort skrivepause vises navn, sted, lokator, QSL-manager og LoTW under feltet. Fullstendige data med QRZs XML-abonnement; uten bare en del. **Invia i QSO al logbook QRZ** (Send QSO-er til QRZ-loggboken; DXpedition, eller også i tester) med **Chiave API del logbook** (Loggbokens API-nøkkel), som kopieres fra loggbokens innstillinger på qrz.com. I gruppe i IAC sendes bare innehaverens QSO-er av seg selv (kapittel 12).

> ℹ Merk: I tester som forbyr kallesignaldatabaser (WRTC), bruker check partial bare allerede kjørte kallesignaler, og N+1 og QRZ er slått av.

**LoTW og QRZ etter testen.** **File › Invia i QSO a LoTW e QRZ…** (Fil › Send QSO-er til LoTW og QRZ…) sender QSO-ene i den åpne loggen som du ennå ikke har sendt, til de to plattformene. Det gjelder for alle tester og for stasjonsloggen. Kryss av for hvor det skal sendes, og trykk **Invia** (Send); resultatet vises under hvert punkt, og i loggen er det notert hva som allerede er sendt. I gruppe i IAC sendes bare QSO-ene til operatøren som kjører nå (kapittel 12).

- **LoTW** går via **TQSL** fra ARRL, som må være installert med sertifikatet ditt. Velg **Station Location** (den må gjelde kallesignalet som er brukt i loggen). Passordet til sertifikatet, hvis det finnes, spør TQSL om.
- **QRZ.com** krever **Chiave API del logbook** (Loggbokens API-nøkkel), som finnes i loggbokens innstillinger på qrz.com. QSO-ene sendes én om gangen, omtrent to i sekundet: 1000 QSO-er tar rundt ti minutter. **Ferma** (Stopp) avbryter; neste gang fortsetter det der du slapp.

Dubletter og QSO-er med «Non contare» (Ikke tell) sendes ikke. En QSO som er rettet etter sending, kommer tilbake blant dem som skal sendes. **Invia di nuovo anche i QSO già inviati** (Send også allerede sendte QSO-er på nytt) begynner forfra: QRZ og LoTW kjenner igjen duplikater.

### QLog

[QLog](https://github.com/foldynl/QLog) er stasjonsloggboken til OK1MLG. Med **Invia i QSO a QLog** (Send QSO-er til QLog; Impostazioni › Rete › QLog) går hver registrerte QSO også til QLogs logg, i alle tester (dubletter ikke). **File › Invia tutto il log a QLog** (Fil › Send hele loggen til QLog) sender hele loggen og hopper over QSO-er QLog allerede har (samme kallesignal, bånd, modus og minutt): det kan gjentas uten å lage dubletter. Det finnes to **Metodi** (Metoder):

- **Database (qlog.db)**: YA-CONTEST skriver direkte i QLogs fil. **File qlog.db** (Fil qlog.db) tom = standardfilen: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Bla gjennom…) for en annen fil. Før skriving sjekker YA-CONTEST loggens skjemaversjon (testet til og med 45) og kolonnene som trengs: kjenner den dem ikke igjen, skriver den ikke og sier ifra. Med **Copia di sicurezza** (Sikkerhetskopi) på kopieres qlog.db ved siden av originalen før første skriving i hver økt (`qlog.db.yacontest-data-ora.bak`, de siste 5 beholdes). **Prova** (Test) åpner filen skrivebeskyttet og viser skjemaet.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST sender hver QSO slik WSJT-X gjør, til **Indirizzo UDP di QLog** (QLogs UDP-adresse; standard 127.0.0.1:2237; i QLog: Innstillinger › WSJT-X). Det er den sikreste metoden mens QLog er åpent: QLog registrerer QSO-en selv, med sin egen stasjonsprofil. Hvis YA-CONTEST også tar imot fra WSJT-X på 2237, endre en av de to portene.

Hva som går over: kallesignal, dato og tid, frekvens, bånd, modus og undermodus, rapporter, sendt og mottatt utveksling (STX/SRX og STX_STRING/SRX_STRING), lokator og avstand hvis de finnes, CONTEST_ID (testens Cabrillo-navn), operatør, stasjonens kallesignal og lokator, DXCC-land, kontinent, CQ- og ITU-soner (fra cty.dat), effekt, kommentar. ADIF-felt uten kolonne i QLog (som YA-CONTESTs fullstendige utveksling) havner i QLogs felt «fields» og kommer ut igjen i ADIF-eksportene.

> ⚠ Advarsel: Med metoden Database og QLog åpent ligger QSO-ene i filen med en gang, men loggtabellen i QLog oppdaterer seg ikke selv: QLog leser tabellen på nytt når du endrer filter eller søker, når du registrerer en QSO i QLog eller ved omstart. YA-CONTEST skriver bare nye rader og rører aldri QLogs egne: **rettelser og slettinger gjort i YA-CONTEST når ikke QLog** (med ingen av metodene); de må gjentas i QLog.

## 14. Eksport og innsending av loggen

Menyen **File › Esporta** (Fil › Eksporter):

| Valg | Fil |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = dagen for den første QSO-en), Cabrillo 3 med testens hode og klasse, oppgitt poengsum og QTC-ene. Det samme vinduet som for **Prepara il Cabrillo per l'invio** (Klargjør Cabrillo for innsending) åpnes |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | én fil per bånd (REG1TEST), aldri forskjellige bånd i samme fil: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, i mappen du velger; krever reglene et eget navn, brukes det (Romagna: `NOMINATIVO_432F.edi`); modusen for hver QSO i SSB/CW utledes av de to rapportene (2 sifre = telefoni, 3 sifre = CW): 1 SSB, 2 CW, 3 sendt SSB og mottatt CW, 4 sendt CW og mottatt SSB. For en blandet QSO er det nok å rette den mottatte rapporten. Rapporter som slutter på s, a eller m (59s, 55a), blir stående slik du har skrevet dem, og endrer ikke modusen |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (QSL-etiketter (CSV for utskrift)…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Poengsammendrag…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO-er, poeng og multiplikatorer per bånd, dubletter, QTC, ODX, poengsum |

Særtrekk ved Cabrillo, i henhold til reglene:

- LOCATION: stat eller seksjon for USA og Canada, «DX» for de andre; for ARI Sezioni og 40/80 ASC-koden (eller NM);
- RST i utvekslingen bare hvis testen krever det;
- mottatt løpenummer med 3 sifre («7» → «007»);
- IOTA-referanser i formen med bindestrek (EU-031) i tester med IOTA-felt;
- senderkolonne for WRTC, for multi-two og for multi-single der mult-stasjonen er tillatt;
- CQ WW RTTY: «DX» for stasjoner utenfor USA og Canada; IOTA: CATEGORY-DXPEDITION.

**Import.** **File › Importa › Log Cabrillo, ADIF o EDI…** (Fil › Importer › Cabrillo-, ADIF- eller EDI-logg…) viser først et sammendrag av alle de valgte filene: kallesignal, datoer, QSO-er som er nye og som allerede er i loggen, og advarslene (annen test, annet kallesignal, utenfor testtiden). Med **Importa** (Importer) lager programmet en kopi av loggen ved siden av originalen og legger til QSO-ene, men hopper over dem som allerede finnes (samme kallesignal, bånd, modus og minutt; har filen to i samme minutt og loggen bare én, kommer den andre med). I WAE-tester kommer også **QTC-ene** med fra Cabrillo-loggen (også fra den til N1MM), både mottatte og sendte, uten å gjenta dem som allerede finnes. **File › Importa › Definizione di contest N1MM (.udc)…** (Fil › Importer › N1MM-testdefinisjon (.udc)…) legger til en test (lagret i `contest` i profilen): kontroller poeng og multiplikatorer, UDC beskriver ikke alle. **Modifica › Annulla ultima modifica al log** (Rediger › Angre siste endring i loggen) fjerner alt på én gang, også QTC-ene, og også på de andre plassene.

**Importere en EDI-fil.** I sammendraget regnes en QSO som allerede i loggen hvis den har samme stasjon og bånd innen 10 minutter (der modusen teller for dubletter, er CW og telefoni to QSO-er). `ERROR`-linjene utelates.

Loggen sendes til arrangøren via arrangørens nettsted eller per e-post, med den eksporterte Cabrillo- (eller EDI-)filen.

### Klargjøre Cabrillo for innsending

**File › Prepara il Cabrillo per l'invio…** (Fil › Klargjør Cabrillo for innsending…) kontrollerer loggen på nytt og klargjør filen, i ett enkelt vindu:

- den valgte **klassen** og de andre mulige, med QSO-er, poeng, multiplikatorer og poengsum for hver og hvor mange QSO-er som ville falle utenfor; **Passa a questa** (Bytt til denne) endrer den;
- den **oppgitte poengsummen**: den for din klasse, ikke for hele loggen (er du for eksempel i 20 m, teller 20 m);
- **hvor den sendes** og fristen, beregnet ut fra reglene: kontroller den på testens nettsted;
- **merknadene**: manglende data (navn, e-post, operatører), ufullstendige utvekslinger, soner med 00, QSO-er utenfor tiden, bånd eller moduser som ikke er med i reglene, og det regelkontrollen finner. Dobbeltklikk på en linje: rett QSO-en.

**Salva il Cabrillo…** (Lagre Cabrillo…) skriver filen; den kan lagres også om det gjenstår merknader. **Ricontrolla** (Kontroller på nytt) gjør beregningen om igjen. **Log inviato** (Logg sendt inn) noterer i loggen at du har sendt den, og fjernes ved å trykke igjen; den finnes også i vinduet for EDI-loggene.

**File › Quale categoria?…** (Fil › Hvilken klasse?…) viser bare sammenligningen mellom klassene, også under testen. Kontrollen slås av der eller i **Dati e categoria** (Data og klasse): da er den oppgitte poengsummen den for hele loggen.

**Logger som ennå ikke er sendt inn.** Ved oppstart minner et vindu om testlogger som er ferdige og ennå ikke merket som sendt, med fristen og tiden som gjenstår (til 7 dager etter): **Apri il log** (Åpne loggen), **Log inviato** (Logg sendt inn) eller **Ricordamelo la prossima volta** (Minn meg på det neste gang). Slås av i det samme vinduet eller i **Dati e categoria** (Data og klasse).

### Klargjøre EDI-loggene for innsending

**File › Prepara i log EDI per l'invio…** (Fil › Klargjør EDI-logger for innsending…) skriver straks en EDI-fil for hvert kjørt bånd i `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (i den bærbare versjonen i `profilo/EDI`; med **Cambia cartella…** (Bytt mappe…) velger du en annen), pluss rapporten `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, og kontrollerer dem slik rettingsrobotene gjør (IARU/ARI-robot, VHFcc, UBN-rapporter). Øverst sammendraget per bånd: QSO-er, dubletter, poeng, poengsum, ODX, seksjon og klasse. Under merknadene, bånd for bånd og feilene først: manglende, ugyldige eller 4-tegns lokatorer; lokator som avviker fra den i databasene (call history, MasterVHF, CALL3, vhf.csv: begge vises) eller fra den samme stasjon har gitt på et annet bånd; lokator lik din; frekvens utenfor filens bånd; umerkede dubletter; QSO-er utenfor datoene eller lengre enn testens varighet; RST og løpenumre som mangler, ikke er numeriske, er gjentatt eller har hull; moduskode som ikke stemmer med RST-ene; ugyldige kallesignaler; ufullstendig hode (PCall, PWWLo, PSect, PBand, RName, e-post i RHBBS, operatører for multi-operatør, TName); poeng, totaler og ODX beregnet på nytt; uvanlige avstander på mikrobølgene. I Europa endres ikke lokatoren under testen: en QSO sendt med en annen lokator, eller filer for forskjellige bånd med forskjellig PWWLo, er feil. Et klikk på en merknad velger QSO-en i loggen (dobbeltklikk i loggen for å rette den); deretter **Ricontrolla e riscrivi** (Kontroller på nytt og skriv om). Er seksjonen i reglene ikke valgt, sier vinduet fra, og **Dati e categoria…** (Data og klasse…) lar deg velge den. **Apri cartella** (Åpne mappe) viser filene som er klare til å lastes opp på testens nettsted. Har du endret en EDI-fil for hånd, skriver ikke programmet den om av seg selv: det spør **Tieni il mio** (Behold min) eller **Riscrivi** (Skriv om). En fil du beholder, blir som den er også hvis du retter loggen senere; **Ricontrolla e riscrivi** (Kontroller på nytt og skriv om) spør igjen.

**Hvor de sendes.** Øverst står adressen loggene skal sendes til, fristen og merknadene fra reglene, med **Apri** (Åpne) for å gå til nettstedet eller e-posten. Programmet sender ingenting av seg selv. Hvis båndene har frist på forskjellige dager, viser kolonnen **Entro il** (Innen), ved siden av hvert bånd, datoen for det båndet; øverst og i påminnelsen ved oppstart står den nærmeste. I gruppe i IAC finnes det én fil for hver operatør og hvert bånd (kapittel 12).

**Seksjon og stasjonsdata.** Seksjonen velges bånd for bånd i tabellen. **Stazione per banda…** (Stasjon per bånd…) tar vare på effekt, antenne, høyde og radio for hvert bånd, og gjelder for alle tester; et tomt felt bruker stasjonens felles verdi. Hvis operatørene som er skrevet i filen, ikke er de som kjørte QSO-ene, sier en linje det, og **Usa chi ha fatto i QSO** (Bruk dem som kjørte QSO-ene) ordner det; **Elenco della stazione** (Stasjonens liste) går tilbake til den forrige. Valg gjort bånd for bånd gjelder bare for den loggen; endrer du seksjon eller operatører i **Dati e categoria** (Data og klasse), gjelder de nye på alle bånd.

**QSO-er til 0 poeng.** QSO-er merket «Non contare» (Ikke tell) skrives som en `ERROR`-linje. De som er kjørt etter slutten, ut over klassens 6 timer, uten lokator eller med lokator på 4 tegn der det kreves 6, blir stående i filen med 0 poeng, utenfor totalene.

Kontrollen melder også: aldri sett kallesignal nesten likt et kjent fra samme lokator, lokator som avviker fra det vanlige for en stasjon, kallesignaler på mer enn 14 tegn, linjer over 75 tegn, bokstaver med aksent, gjentatte eller feilordnede oppføringer i hodet.

### Statistikk og loggkontroll

**Fil › Statistikk og loggkontroll…** lager nettsider til publisering: poengsum, QSO-er per time og per bånd, kontinenter, multiplikatorer, land og et zoombart kart med DXCC-land, call areas, ruter og IOTA-grupper. I tester med lokator er også avstandene og de lengste QSO-ene med. Sidene kan åpnes også uten Internett og kopieres som de er til et hvilket som helst webområde.

**Den åpne testen**: siden for din logg.

**En mappe med logger**: Cabrillo-, EDI- eller `.yalog`-logger fra flere stasjoner, for eksempel dem en arrangør har mottatt. Programmet gjenkjenner testen, regner om poengsummene og søker hver QSO i motstasjonens logg. Utfallene er:

| Utfall | Betydning |
|---|---|
| bekreftet | de to loggene stemmer overens |
| kan ikke verifiseres | den andre stasjonen har ikke sendt inn logg: QSO-en teller |
| feil kallesignal | QSO-en står i loggen til en stasjon med nesten likt kallesignal: strøket |
| feil utveksling | den skrevne utvekslingen er ikke den sendte: strøket |
| ikke i den andre loggen | den andre stasjonen har sendt inn logg, men QSO-en står ikke der: strøket |
| annet bånd | de to stasjonene har skrevet den på ulike bånd: strøket |
| avvikende tid | de to tidene ligger for langt fra hverandre: QSO-en teller, med et varsel |
| ikke tillatt | utenfor tiden, bånd som ikke inngår eller ikke tillatt etter reglene: strøket |

Tillatt tidsforskjell og straff velges i vinduet. RST sammenlignes ikke. QTC-linjene i WAE krysskontrolleres ikke. Resultatlisten er programmets beregning, ikke testens offisielle resultat.

**Sammenligning av 2–4 logger fra samme test**: en side med poengsum og QSO-er time for time, QSO-er og multiplikatorer per bånd, pauser og stasjoner som bare én har kjørt. For hver stasjon listes de tapte multiplikatorene, med tid og kallesignalet til den som kjørte dem. Din egen logg fra forskjellige år går også fint. Siden inneholder QSO-ene fra alle de sammenlignede loggene: publiser den bare hvis de som laget dem, samtykker.

Under kartet til hver stasjon viser **Spill av testen** forbindelsene i den rekkefølgen de kom; med glidebryteren går du til et bestemt tidspunkt.

I CW-tester viser kontrollen også tegnene som oftest er mottatt feil, for eksempel 5 skrevet som H: hver enkelt får sine egne i den private rapporten, alles vises på startsiden.

Resultatet havner i `Documenti/YA-CONTEST/statistiche`: mappen `sito` skal publiseres; mappen `rapporti-privati` har en fil per stasjon med feilene og **skal ikke publiseres**: hver får sin egen. På sidene er det ingen navn, e-postadresser, adresser eller nøyaktige lokatorer for stasjonen, bare ruten (JN70).

IOTA-gruppene vises på kartet hvis du har lastet ned listen (**Innstillinger › Databaser**): fylte de som er kjørt på valgt bånd, med bare omriss de som er kjørt på andre bånd. På sidene havner bare de kjørte gruppene, ikke listen.

Det samme uten vinduer, fra kommandolinjen:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

Den første kommandoen trenger bare `--statistiche`, den andre to logger; resten kan utelates.

## 15. Innstillinger, ett vindu om gangen

### Båndene på denne plassen

Åpnes av seg selv første gang på hver PC, aldri under en test, og åpnes igjen fra **Impostazioni › Bande di questa postazione…** (Innstillinger › Båndene på denne plassen…) (også fra menyen **Aiuto** (Hjelp)). Merk av båndene du kan bruke herfra: de andre forsvinner fra knapper, spotvarsler og tabeller, men blokkeres ikke.

- Hvis radioen går til et bånd som ikke er valgt, følger programmet den, logger og sier det én gang, med **Aggiungila** (Legg til) eller **Nascondi** (Skjul).
- QSO-er som allerede er i loggen, vises og teller alltid.
- Hvis du lukker vinduet uten å svare, beholdes alle båndene.
- Vil du alltid se alt, slår du av **Impostazioni › Nascondi le bande che questa postazione non usa** (Innstillinger › Skjul båndene denne plassen ikke bruker).

### Veiledet kontroll

Ved en ny installasjon åpnes den av seg selv ved første oppstart; den som oppdaterer, ser i stedet, bare én gang, en kort veiledning med bare de **nye valgene**. Den åpnes ikke under en test. Du kan åpne den igjen når du vil fra **Aiuto › Verifica guidata delle impostazioni…** (Hjelp › Veiledet kontroll av innstillingene…), og den korte fra **Aiuto › Opzioni nuove di questa versione…** (Hjelp › Nye valg i denne versjonen…). Bare trinnene som trengs for dine bånd og ditt utstyr, vises; **Mostra tutto** (Vis alt) viser alle 16:

| Trinn | Hva det kontrollerer |
|---|---|
| Lingua (Språk) | språk i menyer og vinduer |
| Stazione (Stasjon) | kallesignal og lokator |
| Bande di questa postazione (Båndene på denne plassen) | båndene du bruker fra denne PC-en, og om VHF-modulen åpnes av seg selv |
| Radio | CAT-tilkobling, med testen «leggi frequenza e modo» (les frekvens og modus) (bare lesing) |
| Trasmissione (Sending) | PTT, CW og RTTY, med en prøve på lufta |
| Audio (Lyd) | radioens lydkort, med måling av nivået (bare lytting) |
| Messaggi F1–F6 (Meldingene F1–F6) | de seks første meldingene |
| Avvisi in gara (Varsler under testen) | modus eller bånd ikke tillatt, testens slutt, allerede kjørte stemmer i grått |
| Contest VHF (VHF-tester) | lokatorer, halvferdige QSO-er, plass til CQ, og veiviseren for VHF-modulen |
| Cluster e rete (Cluster og nettverk) | cluster, nettbasert poengsum og de andre tjenestene |
| Rotore e amplificatore (Rotor og forsterker) | bare hvis du styrer dem fra PC-en: båndene for hver rotor, endestopp, forbudte sektorer og testen på 10° |
| Banche dati e ora (Databaser og klokke) | cty.dat, MASTER.SCP og PC-klokken |
| Copia di sicurezza (Sikkerhetskopi) | mappen for loggkopiene |
| Aggiornamenti (Oppdateringer) | om de skal søkes etter og installeres automatisk |
| Funzioni facoltative (Valgfrie funksjoner) | fri skriving, Mellomrom som hopper over rapportene, avspilling av de siste 30 sekundene, fjerne spotter skjult: alle av som standard |
| Riepilogo (Oppsummering) | hva som gjenstår å kontrollere |

Ved siden av hvert trinn står ✓ (i orden), **!** (må kontrolleres) eller **–** (ikke brukt). **Avanti** (Neste) (også Enter) og **Indietro** (Tilbake) flytter deg; **Salta questo passo** (Hopp over dette trinnet) går videre, og oppsummeringen minner deg om det; **Finisci dopo** (Fullfør senere) (eller Esc) lukker, og ved neste oppstart fortsetter du derfra; **Non mostrarla più** (Ikke vis den igjen) slår den av. Valgene er de samme som i vinduene i dette kapittelet: veiledningen åpner de samme vinduene. Kontrollen ved første oppstart slås også av fra **Impostazioni › Verifica guidata al primo avvio** (Innstillinger › Veiledet kontroll ved første oppstart). I den korte veiledningen husker **Finisci dopo** (Fullfør senere) trinnet, men den åpnes ikke igjen av seg selv: du finner den i **Aiuto** (Hjelp). Den slås av fra **Impostazioni › Opzioni nuove dopo un aggiornamento** (Innstillinger › Nye valg etter en oppdatering).

> ⚠ Advarsel: I trinnet **Trasmissione** (Sending) sender TUNE-knappen virkelig, i det valgte antallet sekunder. Koble først til en kunstlast, eller sett effekten til minimum på en ledig frekvens i båndet til antennen din. Den starter bare med et klikk eller med mellomromstasten, aldri med Enter; Esc stopper den. I trinnet **Rotore e amplificatore** (Rotor og forsterker) beveger knappen **Prova: gira di 10°** (Test: drei 10°) virkelig antennen, bare med et klikk; **STOP** stopper den.

### Stazione (Stasjon)

| Felt | Hva det gjør |
|---|---|
| Nominativo (Kallesignal) | ditt kallesignal |
| Locatore (6 caratteri) (Lokator (6 tegn)) | for avstander, asimut og VHF-tester |
| Zona CQ, Zona ITU (CQ-sone, ITU-sone) | utledet av kallesignalet (cty.dat) ved hver endring; endre dem bare hvis du kjører fra en annen sone |
| Sezione / stato (ARRL, RAC…) (Seksjon / stat) | stat eller seksjon for USA og Canada; alle andre «DX», som fylles ut automatisk |
| Provincia (Provins) | provinsens forkortelse (f.eks. NA): ARI DX, 40/80, italienske tester |
| Codice ASC Sezione ARI (ASC-kode for ARI-seksjon) | f.eks. C08: settes i feltet LOCATION for ARI Sezioni og 40/80; tomt = ikke medlem (NM) |
| Club e numero socio (Klubb og medlemsnummer) | for klubbtester (f.eks. INORC 123, MF 456); tomt = løpenummer |
| Riferimento IOTA (IOTA-referanse) | bare hvis du sender fra en øy (f.eks. EU-031) |
| Potenza (W) (Effekt) | |
| Antenna (Antenne) | |

Med OK åpnes testen på nytt, og poengene beregnes på nytt.

### Radio, keyer e audio (Radio, keyer og lyd)

**Radio (CAT con Hamlib)** (Radio (CAT med Hamlib))

| Felt | Standard | Hva det gjør |
|---|---|---|
| Collegamento (Tilkobling) | nessuna radio | kapittel 10 |
| Radio | | modell fra Hamlibs liste |
| Porta COM del CAT (CAT-ens COM-port) | | bare for COM/USB-port |
| Indirizzo IP della radio (Radioens IP-adresse) | | bare for LAN |
| Porta di rete (Nettverksport) | 0 | 0 = standard (Icom 50001, Kenwood 60000) |
| Utente della radio (Radioens bruker) | | Icom: bruker fra radioens Nettverk-meny; Kenwood: administrator eller KNS-bruker |
| Password della radio (Radioens passord) | | |
| Audio dalla rete (Lyd fra nettverket) | av | lydmottak og -sending via LAN |
| Account Kenwood (Kenwood-konto) | amministratore (administrator) | avkrysning fjernet = registrert KNS-bruker (TS-990S har bare én konto) |
| Velocità (Hastighet) | 19200 | CAT-portens baud |
| Porta condivisa (ponte interno) (Delt port (intern bro)) | på | nødvendig når CAT, PTT og nøkling ligger på samme port |
| Indirizzo rigctld (rigctld-adresse) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Hamlib-mappe) | tom | tom = libhamlib i programmappen og i standardstiene |
| DATA significa (DATA betyr) | secondo il contest (etter testen) | hva radioens DATA-modus betyr: etter testen, RTTY eller SSB (kapittel 10) |
| Se il CAT cade (Hvis CAT faller ut) | på | frekvens i rødt, bekreftelse av båndet ved første QSO og QSO-er merket for kontroll (kapittel 10) |

**Tasto Invio** (Enter-tasten) (kapittel 5)

| Felt | Standard | Hva det gjør |
|---|---|---|
| Con Invio (Med Enter) | ESM | ESM som N1MM, eller CT/QARTest-stil |
| Scrittura libera (Fri skriving) | av | hele QSO-en i kallesignalfeltet, i hvilken som helst rekkefølge (kapittel 5) |
| Con Spazio (Med Mellomrom) | av | Mellomrom hopper over rapporter som allerede er skrevet (59, 599); Tab går alltid gjennom alle feltene |
| Run/S&P automatico (Automatisk Run/S&P) | på | F1 setter i RUN, og når VFO-en dreies bort fra CQ-en, går den over til S&P; bare på HF |
| Cambio di stazione in S&P (Stasjonsskifte i S&P) | på | når VFO-en dreies, fjernes kallesignalet som ennå ikke er kalt opp, fra feltet; bare på HF, over 300 Hz i CW og RTTY og 1 kHz i telefoni |
| Paese sconosciuto (Ukjent land) | på | advarer hvis cty.dat ikke kjenner kallesignalet |
| Con e senza /P (Med og uten /P) | på | advarer hvis stasjonen allerede er i loggen med eller uten /P, /QRP, /M, /A |
| Manca un pezzo (Noe mangler) | på | med ESM i RUN, i tester med lokator, spør Enter bare om det som mangler: LOC? eller NR? |
| Doppi in RUN (Dubletter i RUN) | på | med ESM kjører Enter også dublettene; når det er av, sender den tasten med «QSO B4» (som standard F7) |
| Modo o banda non ammessi (Modus eller bånd ikke tillatt) | på | advarsel under feltene, ut fra båndet i bruk; QSO-en logges likevel |
| Fine della gara (Testens slutt) | på | nedtelling de siste 15 minuttene; QSO-er kjørt etterpå gir 0 |
| QSO a metà in VHF (Halvferdige QSO-er på VHF) | på | fra 50 MHz og opp legger Alt+A dem i listen «Da finire» (Uferdige) |
| Operatori in gruppo (Operatører i gruppe) | på | i IAC, linjen «Operatore» (Operatør) under feltene og stasjonene som skal kjøres på nytt (kapittel 12) |
| Locatore mai sentito (Lokator aldri hørt) | på | merker QSO-er med lokator som er foreslått og ikke bekreftet |
| Locatore e paese (Lokator og land) | på | advarer hvis det ikke er kjent noen stasjoner fra det landet i den ruten; ikke i tester via Månen |
| Nominativi in attesa in CW (Kallesignaler på vent i CW) | av | i RUN, med et kallesignal på vent, avslutter Enter QSO-en og kaller opp neste i én melding |
| QSO incompleto (Ufullstendig QSO) | advarer om at QSO-en ikke er gyldig | med Ctrl+Enter: spør, eller lagrer og bruker opp nummeret |

**Trasmissione** (Sending)

| Felt | Standard | Hva det gjør |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (Forsinkelse PTT → CW) | 50 | 0–1000; endres per bånd i Tabell per bånd |
| Ritardo PTT → RTTY (ms) (Forsinkelse PTT → RTTY) | 150 | 0–2000 |
| Coda del PTT (ms) (PTT-etterheng) | 30 | 0–2000; endres per bånd i Tabell per bånd |
| Trasmissione letta dalla radio (Sending lest fra radioen) | på | spør radioen om den sender, også med mikrofonens PTT eller pedalen; slå den av hvis radioen alltid ser ut til å sende |
| IC-9700: MAIN e SUB (IC-9700: MAIN og SUB) | på | logg, numre og rotor blir værende på MAIN (kapittel 10); når det er av, følger de mottakeren som er valgt på radioen |
| Tempo massimo di trasmissione (s) (Maksimal sendetid) | 120 | 0–3600; stopper programmets meldinger og PTT som er blitt værende på lufta. 0 = ingen grense, under 15 gjelder 15 (kapittel 10) |
| Porta PTT (DTR/RTS) (PTT-port) | tom | kapittel 10 |
| Manipolazione CW (CW-nøkling) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (CW-/Winkeyer-port) | tom | tom = PTT-porten hvis PTT er på DTR/RTS på en annen port (grensesnitt med to linjer: DTR = CW, RTS = PTT), ellers CAT-porten |
| Velocità CW (WPM) (CW-hastighet) | 28 | 10–60; endres deretter med PgUp/PgDn |
| Peso del CW (CW-vekt) | 50 | 25–75 |
| Audio e PTT via TCI (Lyd og PTT via TCI) | av | SunSDR / ExpertSDR: talemeldinger, AFSK og TUNE i RTTY via TCI, PTT inkludert |
| Indirizzo TCI (host:porta) (TCI-adresse (host:port)) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE (sekunder)) | 5 | 1–60 |
| Numeri tagliati in CW (Forkortede tall i CW) | solo 5NN (bare 5NN) | «solo 5NN», «5NN, 0 → T», «5NN, 0 → T, 9 → N» i det sendte løpenummeret (f.eks. 001 → TT1) |
| Trasmissione RTTY (RTTY-sending) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (FSK-port) | tom | kapittel 8 |
| Tono mark (Hz) (Mark-tone) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter**: Beacon (Fyr; på som standard), knappen **Tabella per banda…** (Tabell per bånd…) (transverter, forsterker, PTT-tider og forforsterker for hvert bånd), SDR på radioens MF og SDR-ens transverter: kapittel 10.

**Filtri della radio** (Radioens filtre)

| Felt | Standard | Hva det gjør |
|---|---|---|
| Filtro per ogni modo (Filter for hver modus) | på | ved hvert modusskifte får radioen filteret for den modusen |
| CW, stretto / largo (Hz) (CW, smalt / bredt) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, smalt / bredt) | 250 / 500 | 200–3000, rundt tonene |
| SSB, stretto / largo (Hz) (SSB, smalt / bredt) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (CW-mottak)

| Felt | Standard | Hva det gjør |
|---|---|---|
| Decodificatore CW (CW-dekoder) | på | CW-tekst fra lydinngangen |
| DeepCW | på der den finnes | grålagt hvis modellen eller ONNX Runtime mangler (Windows 7-pakken) |
| Numeri abbreviati (Forkortede tall) | på | i det mottatte løpenummeret N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (Radioens CW-filter) | 500 | bredde som brukes når radioen ikke oppgir sin egen: dekoderen søker der, og fossefallet viser den |
| Pitch CW (Hz) (CW-pitch) | 600 | CW-tone ved mottak, innstilt på radioen |
| Nominativo dal decodificatore (Kallesignal fra dekoderen) | på | i S&P går det gjenkjente kallesignalet av seg selv inn i det tomme feltet; i RUN blir det bare foreslått |
| Decodifica guidata da MASTER.SCP e call history (Styrt dekoding med MASTER.SCP og call history) | på | kallesignaler fra dekoderen og skimmerne (CW og RTTY) sammenlignet med MASTER.SCP, call history, logg og band map; usikre med «?», mottatt tekst skrives aldri om |
| Skimmer audio (banda passante del ricevitore) (Lydskimmer, mottakerens passbånd) | på | dekoder all CW innenfor radioens filter samtidig og legger dem i band map (SKM) |
| Canali dello skimmer audio (Lydskimmerens kanaler) | 8 | signaler som dekodes samtidig (1–16) |
| SNR minimo dello skimmer audio (dB) (Lydskimmerens minste SNR, dB) | 10 | 4–30; lavere = flere svake signaler, men flere feil |

**Audio** (Lyd): **Ingresso (dalla radio)** (Inngang (fra radioen)) og **Uscita (verso la radio)** (Utgang (til radioen)), som standard systemets standard lydkort. Deretter **riduzione del rumore in SSB** (støyreduksjon i SSB; RNNoise, av som standard), **Uscita per l'ascolto** (Utgang for lytting: hodetelefonene eller høyttalerne **på PC-en**; den rensede lyden høres bare der, ikke fra radioen; for avspillingen må den velges), **Miscela** (Blanding, 70 %) og **Riserva audio** (Lydbuffer, 30 ms), **Riascolto degli ultimi 30 secondi** (Avspilling av de siste 30 sekundene, av som standard) og **Registratore dei QSO** (QSO-opptaker): kapittel 9.

**Schermo** (Skjerm): **Disegno software** (Programvaretegning) ved svart vindu, flimring eller heng med gamle skjermdrivere; gjelder fra neste oppstart.

**Amplificatore** (Forsterker): Modello (Modell), Porta COM dell'ampli (Forsterkerens COM-port), Velocità (Hastighet; 0 = modellens standard), Indirizzo IP (IP-adresse; forsterker i nettverk; tom = COM-port), Porta di rete (Nettverksport; 0 = standard), Banda automatica (Automatisk bånd, standard på), Pannello SPE Expert (SPE Expert-panel, standard på).

**SO2R (dispositivo OTRSP)** (SO2R, OTRSP-enhet): Dispositivo (Enhet; standard ingen), Porta COM del dispositivo (Enhetens COM-port), Velocità (Hastighet; 9600), Cuffie (Hodetelefoner; standard bare radioen med fokus), Banda al dispositivo (Bånd til enheten; av) og knappen **Prova manuale…** (Manuell test…). Detaljer i kapittel 10, «SO2R: OTRSP-enhet».

**Antennerotorer**: eget vindu (**Innstillinger › Antennerotorer…**), med fanen Alternativer (automatisk dreiing, varsel utenfor strålen, forbudte sektorer i rødt) og fire Rotor-faner (kapittel 10).

### Rete (Nettverk)

| Del | Felt |
|---|---|
| Cluster / RBN / skimmer | Cluster (liste eller egen adresse), Indirizzo tuo n. 1 e n. 2 (Egen adresse nr. 1 og nr. 2), Connetti all'avvio (Koble til ved oppstart) |
| Band map | rekkefølge, ledige områder med farge og avstander; Tieni gli spot scritti da persone (Behold spotter skrevet av mennesker, 30 minutter) og Tieni gli spot automatici (Behold automatiske spotter, 30 minutter), fra 5 til 240; CQ-avstand fra 50 MHz og opp, fra en svak stemme (3000 Hz) og fra en svært sterk (10000 Hz); Frequenza di chiamata (Anropsfrekvens; advarsel, på); Distanza per «Nascondi oltre… km» (Avstand for «Skjul lenger unna enn… km», 800) (kapittel 11) |
| Altri programmi (Andre programmer) | Messaggi UDP come N1MM (UDP-meldinger som N1MM), Destinazione (Mål) e RadioInfo subito oltre (Hz) (RadioInfo straks over (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (Fra en annen PC, av), Porta UDP (UDP-port), Indirizzo multicast (Multicastadresse) |
| Punteggio online (Nettbasert poengsum) | Questo contest (Denne testen), Tutti i contest (Alle tester), Ogni (minuti) (Hvert (minutter)), contestonlinescore.com med Nominativo e Password COSB (COSB-kallesignal og -passord), contestscope.com, contest.run med Utente e Password (Bruker og Passord), Altri server (Andre servere) med Utente e Password, Ultimo invio (Siste sending) og Invia ora (Send nå) |
| Aggiornamento automatico (Automatisk oppdatering) | Cerca da solo le versioni nuove (Se automatisk etter nye versjoner); Versione nuova (Ny versjon: last ned og installer når jeg lukker programmet); Questa installazione (Denne installasjonen): type, siste sjekk og eventuell kommando for hånd (kapittel 2) |
| Backup (Sikkerhetskopi) | Cartella di copia (Kopimappe); Senza cartella (Uten mappe: foreslå den når jeg åpner en ny test); Log di una versione più nuova (Logg fra en nyere versjon: varsel, på) |
| Club Log | Invia i QSO (Send QSO-er), Anche nei contest (Også i tester), E-mail (E-post), Password (Passord), Nominativo del log (Loggens kallesignal), Chiave API (API-nøkkel) |
| QRZ.com | Cerca i nominativi (Slå opp kallesignaler), Utente (Bruker), Password (Passord), Invia i QSO al logbook (Send QSO-er til loggboken), Anche nei contest, Chiave API del logbook (Loggbokens API-nøkkel) |
| QLog | Invia i QSO a QLog (Send QSO-er til QLog), Metodo (Metode: Database eller UDP), File qlog.db (Fil qlog.db) og Sfoglia (Bla gjennom), Copia di sicurezza (Sikkerhetskopi), Schemi più recenti (Nyere skjemaer), Indirizzo UDP di QLog (QLogs UDP-adresse), Prova (Test) |
| Multi-operatore (Multi-operatør) | Collega più postazioni (Koble sammen flere plasser), Questa postazione (Denne plassen), Nome (Navn), Indirizzo della principale (Hovedplassens adresse), Porta TCP (TCP-port), Parola segreta (Hemmelig ord), PC di fiducia (Klarerte PC-er), Regole di trasmissione (Senderegler), Trasmettitore (Sender); Rete caduta (Nettverket nede: stripe øverst, på); TX VIETATO (TX forbudt: rødt felt over loggen, på); CQ automatico e QSO degli altri (Automatisk CQ og de andres QSO-er, på) |

Betydningen står i kapittel 11, 12 og 13.

### Macro e messaggi vocali (Makroer og talemeldinger)

Delene **Macro CW** (CW-makroer) og **Macro RTTY** (RTTY-makroer) (12 linjer hver; i RTTY-delen også **A capo automatico**, Automatisk linjeskift) og **Fonia (SSB)** (Telefoni (SSB)), hver også **in S&P** (i S&P; valgfritt: tom = samme melding som i RUN): kapittel 6 og 9. Med høyreklikk på en F-knapp endrer du bare én melding.

### Menyene i korte trekk

| Meny | Valg |
|---|---|
| File (Fil) | Ny test, Åpne logg, Stasjonslogg, Åpne loggmappen; **Esporta** (Eksporter: Cabrillo, ADIF, EDI, CSV, QSL-etiketter, poengsammendrag); **Importa** (Importer: Cabrillo-, ADIF- eller EDI-logg, N1MM-definisjon, N1MM-makroer); Send QSO-er til LoTW og QRZ; Kopier denne testen til stasjonsloggen; Send hele loggen til Club Log; Send hele loggen til QLog; Klargjør EDI-logger for innsending; Klargjør Cabrillo for innsending; Hvilken klasse?; Regelkontroll; Avslutt (Alt+E); Statistikk og loggkontroll |
| Modifica (Rediger) | Angre siste endring i loggen (Ctrl+Shift+Z); Rediger valgt eller siste QSO (Ctrl+Shift+S); Slett valgt QSO (Del); Ikke tell / tell valgt QSO igjen (X-QSO); Spør før sletting ja/nei; Sett det skrevne kallesignalet på vent (Alt+A); Notat til pågående QSO (Alt+N); Endre mottatt rapport (Alt+V); Endre sendt rapport (Alt+Shift+V) |
| Visualizza (Vis) | Multiplikatorer per bånd og per modus (Ctrl+M); Aktivitetstimer og pauser (Ctrl+O); Rateforløp (Ctrl+R); Plasser i nettverket og meldinger (Alt+J); Skriv en melding til plassene (Alt+G); Poengsum (Alt+S); Vis/skjul band map (Ctrl+A); Panadapter (SDRplay / IC-7610); Logg øverst og spekter nederst; Åpne VHF-modulen; Støyreduksjon i SSB (Ctrl+Shift+N); Radioens filter smalt / bredt (Ctrl+Shift+F); Kart i VHF-tester ja/nei; Logglinjer (alle, siste 5, 10, 15, 20); Paneloppsett; Skrifttyper og størrelse; **Tema** (Tema: de seks temaene fra NBMODES pluss Arancione, Verde og Rosso); Båndåpninger (fra spotter); Hvor jeg høres (RBN) |
| Impostazioni (Innstillinger) | Stasjon; Data og klasse for denne testen; Operatører, hver med sitt eget kallesignal; Veiledet kontroll ved første oppstart ja/nei; Nye valg etter en oppdatering ja/nei; Båndene på denne plassen; Skjul båndene denne plassen ikke bruker ja/nei; VHF-modulen automatisk i VHF-tester ja/nei; Radio, keyer og lyd; Antennerotorer; Nettverk; Makroer og talemeldinger (med knappen for mappen `voce`); **Banche dati** (Databaser: last ned cty.dat og MASTER.SCP, åpne mappen `dati`, IOTA-liste: nedlastingsside og mappe, last databasene på nytt) |
| Aiuto (Hjelp) | Brukerhåndbok (Shift+F1; søk i teksten Ctrl+F, neste treff F3), Håndbok i PDF, Hurtigtaster (Alt+H); Veiledet kontroll av innstillingene; Nye valg i denne versjonen; Båndene på denne plassen; Endrede regler, Sjekk reglene nå; Programoppdateringer (Sjekk nå, Installer nå, Gå tilbake til forrige versjon, automatisk sjekk, installasjon ved lukking, testversjoner); diagnosefil; Om og takk; Detaljert loggfil |

## 16. Hurtigtaster

| Tast | Hva den gjør |
|---|---|
| Enter | ESM eller logging i CT-stil (kapittel 5); etter et klikk i loggen tilbake til kallesignalfeltet |
| Ctrl+Enter | logger selv om et felt ikke består kontrollen; med ufullstendig utveksling spør det (kapittel 5) |
| Mellomrom, Tab | neste felt, rapportene medregnet; med fri skriving skiller Mellomrom delene i kallesignalfeltet |
| Shift+Tab | forrige felt |
| Alt+V / Alt+Shift+V | går til mottatt / sendt rapport, med det andre sifferet allerede markert |
| Ins | hans kallesignal + utveksling (i telefoni F5 + F2); med tomt felt gjentas utvekslingen fra siste QSO |
| + (også på talltastaturet) | CT-stil: F3 (TU) og logg |
| F1–F12 | CW-/RTTY-makroer eller talemeldinger |
| Esc | stopper sendingen (også TUNE og køen av talemeldinger), uansett hvor fokus er |
| Ctrl+F1 / Ctrl+F2 | neste / forrige modus blant contestens (som QARTest) |
| Alt+F1 / Alt+F2 | neste / forrige bånd blant testens og denne plassens |
| Alt+F9 / Alt+F10 | CW-hastighet −2 / +2 WPM |
| Ctrl+T | tune (bare i CW) |
| Ctrl+Home / Ctrl+End | første / siste QSO i loggen |
| Alt+E | avslutter programmet; under en test, under sending eller med en halvskrevet QSO spør det først (**Chiudi** (Lukk) C, **Resta** (Bli) R) |
| Ctrl+A | viser eller skjuler bandmap / cluster |
| Ctrl+O | aktivitetstimer og pauser (kapittel 5) |
| Ctrl+B / Ctrl+Shift+B | dreier båndets rotorer mot stasjonen / stopper alle rotorer |
| Ctrl+Shift+F | radioens filter smalt / bredt i CW, RTTY og SSB (kapittel 10) |
| Ctrl+Shift+N | støyreduksjon i SSB (RNNoise) på / av; høres bare i hodetelefonene som er koblet til PC-en (kapittel 9) |
| Alt+F3 | spot til clusteret for kallesignalet i feltet; med tomt felt, for siste QSO med dens frekvens, hvis den er under 10 minutter gammel |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: eget kallesignal på gjeldende frekvens (ber om bekreftelse der programmet vet at det er forbudt; i de andre testene kontrollerer du selv) |
| Alt+T | kommando til clusteret |
| Alt+N | notat for pågående QSO (blir i loggen) |
| Ctrl+Shift+S | redigerer valgt QSO eller den siste (sendt løpenummer) |
| Alt+R / Alt+S / Alt+Z / Alt+M | henter fram panelet Punti (Poeng) (rate, sammendrag, soner, multiplikatorer) |
| Ctrl+R | vinduet «Andamento del rate» (Rateforløp: QSO-er per time, beste 60/10 minutter, prognose, mål) |
| Ctrl+M | vinduet med multiplikatorer per bånd og per modus |
| Alt+W | tømmer innleggingslinjen |
| Alt+U | RUN / S&P |
| Ctrl+Q | går tilbake til CQ-frekvensen og CQ-modusen, i RUN |
| Alt+A | i RUN settes det skrevne kallesignalet på vent og feltet blir ledig; fra 50 MHz og opp, hvis du allerede har svart stasjonen, legges den blant de uferdige QSO-ene |
| Alt+D | i gruppe i IAC, med **Copia dal log precedente** (Kopier fra forrige logg) åpen: den første stasjonen som skal kjøres på nytt, går til feltene (kapittel 12) |
| Alt+O / Alt+P / Alt+X | med et varsel fra VHF-modulen på skjermen, på første linje: Gå, Svar, Flytt, Prøv igjen eller Skriv i chatten / vent 5 minutter (bare sked) / lukk |
| Alt+Y / Alt+Shift+Y | spiller av de siste 30 sekundene som er mottatt / lagrer dem i en fil (kapittel 9) |
| Alt+J, Alt+I | multi-operatør: plasser i nettverket og meldinger, åpner og lukker (kapittel 12) |
| Alt+G | multi-operatør: skriver en melding til alle plassene eller til bare én |
| Ctrl+Shift+Z | angrer siste endring i loggen |
| Ctrl+Z | QTC-økt (WAE-tester): mottak, så sending, så lukket |
| Alt+Q | QTC-vinduet i WAE: mottak, eller sending av serien utenfor Europa |
| Shift+Alt+Q | ber om «QTC?» i CW eller RTTY |
| Ctrl+K, Alt+K | i CW CW-tastaturet; i RTTY panelet for fri tekst |
| Ctrl+↑ / Ctrl+↓ | forrige / neste spot som ikke er dublett, usikker eller skjult av filtrene (bytter til S&P; ikke under sending) |
| PgUp / PgDn | CW-hastighet ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotoren mot stasjonen |
| Alt+Shift+L | rotoren, long path |
| Del (i loggen) | sletter valgt QSO, etter bekreftelse |
| Alt+H | vindu med hurtigtaster (også **Aiuto › Tasti rapidi**, Hjelp › Hurtigtaster) |

**Comandi nel campo nominativo** (Kommandoer i kallesignalfeltet) (som i QARTest: skriv dem og bekreft med Enter):

| Kommando | Virkning |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | bytter modus |
| BM | viser eller skjuler bandmappet (= Ctrl+A) |
| RPT / NORPT | automatisk CQ på / av: med RPT på, i RUN, starter F1 (eller Enter med tomt felt) CQ-en, som gjentas av seg selv etter en pause på 3 s fra slutten av meldingen; den stopper så snart du skriver et kallesignal, hvis du skifter frekvens, med Esc, med en annen makro, ved bytte til S&P, hvis meldingen ikke sendes, eller med NORPT |
| RPTn | som RPT med en pause på n sekunder (f.eks. RPT5), som blir lagret som innstilling |
| CWABBREV eller CWA | forkortede sifre i CW-løpenummeret, hver kommando går til neste trinn: ingen → 0 = T → 0 = T og 9 = N |
| NOCWABBREV eller NOCWA | CW-løpenummer med sifre (599 forblir 5NN) |
| LEADINGZERO eller LZ / NOLEADINGZERO eller NOLZ | CW-løpenummer med eller uten innledende nuller (001 / 1) |
| IMPORTCAB | importerer en Cabrillo-, ADIF- eller EDI-logg |
| RUN / MULT | denne PC-en er RUN (TX1) eller MULT (TX2); med bare én PC gjelder det for QSO-ene som følger, hvis klassen har to signaler |
| OPON | bytter gjeldende operatør (går inn i QSO-ene, også i dem fra WSJT-X); når du åpner en annen logg, går den tilbake til stasjonens. I IAC velger den operatøren i gruppen, som har med seg sitt eget kallesignal |
| CLEARLOG | sletter alle QSO-er og QTC-er i loggen, etter at du har skrevet CANCELLA for å bekrefte. Først lages en kopi ved siden av loggen (de siste 5 beholdes): mislykkes kopien, slettes ingenting. I multi-operatør bare fra hovedplassen |
| SAVELOGX | kopi av loggen i roten av stasjon X (bare Windows), f.eks. SAVELOGE; hvis det mislykkes, sier det ifra |
| et tall | QSY: frekvens i kHz (eller bare kHz innenfor gjeldende bånd) |

| Mus | Hvor | Hva den gjør |
|---|---|---|
| klikk / høyreklikk | modusknapp | neste modus (på HF også RTTY) / alle moduser |
| høyreklikk | F-knapp | åpner makroen for den tasten, i serien i bruk (RUN eller S&P) |
| klikk | bånd i stripen | QSY til det båndet |
| klikk / Ctrl+klikk | forsterkerens status | OPER/STBY / tilbakestilling av alarmene |
| høyreklikk | forsterkerens status (SPE Expert) | panelet for Expert |
| dobbeltklikk | logglinje | redigerer QSO-en |
| klikk / høyreklikk | stasjon blant «Da finire»-QSO-ene (Uferdige) | setter frekvens, modus og felt tilbake / dreier antennen eller fjerner stasjonen |
| klikk / høyreklikk | «↺ 30 s» i linjen nederst | spiller av de siste 30 sekundene / lagrer dem i en fil |
| klikk | kallesignal i Check partial | til kallesignalfeltet |
| klikk | spot | QSY, spottens modus, kallesignal, S&P; et nytt klikk på en «UP 2»-spot slår på split |
| klikk | merket «CQ» i band map | går tilbake til CQ-en, som Ctrl+Q |
| klikk / Shift+klikk / høyreklikk | Testo ricevuto (Mottatt tekst) | kallesignal / utveksling / bokstaver ↔ sifre |
| Ctrl+klikk | kallesignal i Testo ricevuto (Mottatt tekst) (CW og RTTY) | på vent (kapittel 5) |
| høyreklikk | mottatt tekst i CW, eller utenfor ordene i RTTY | menyen «Tøm teksten» |
| høyreklikk | bandmap | fjerner spotten under musen, båndets spotter eller alle; «… è di…» (… er fra…) |
| høyreklikk | logglinje | redigerer QSO-en |
| Ctrl+høyreklikk | logglinje | meny for den QSO-en: rediger, ikke tell, slett, «… è di…» (… er fra…), lytt igjen; og synlige linjer |
| høyreklikk | tom plass i loggen | synlige linjer; for den valgte QSO-en: rediger, ikke tell, slett, «… è di…» (… er fra…), lytt igjen |
| klikk på − og +, musehjul | CW-hastighet ved siden av TUNE | ±1 WPM |
| klikk, rullehjul | fossefall | kapittel 7 og 8 |

## 17. Regler: månedlig kontroll og inkluderte tester

### Inkluderte tester

Definisjonene er 435 JSON-filer i `data/contests/`; den fullstendige listen, med Cabrillo-kode, moduser og reglenes status, står i `docs/CONTEST.md`. Hver definisjon kommer fra de offisielle reglene; de som er merket «da verificare» (må kontrolleres, rundt femti), må sammenlignes med reglene før testen. Listene over tillatte verdier (provinser, stater, seksjoner, counties…) ligger i `data/lists/`; i samme mappe kan du legge til N1MMs `.sec`-filer og QARTests `.mlt`-filer.

### Månedlig kontroll

Én gang i måneden, to minutter etter oppstart og uten å forstyrre, laster programmet ned de offisielle sidene med reglene (301 tester har en adresse) og sammenligner dem med forrige gang. Den første kontrollen registrerer bare utgangssituasjonen.

- **Aiuto › Controlla adesso i regolamenti** (Hjelp › Kontroller reglene nå): kontroll med en gang (noen minutter).
- **Aiuto › Regolamenti cambiati…** (Hjelp › Endrede regler…): dato for siste kontroll og testene der siden er endret; klikk på en linje åpner den offisielle siden. Kontroller reglene på nytt og om nødvendig poeng og multiplikatorer.

Hvis noen regler er endret, sier en melding i linjen nederst fra.

## 18. Problemer og diagnosefiler

### Feil

En uventet feil lukker ikke programmet: sendingen stopper, varselet **Errore imprevisto** (Uventet feil) vises med årsaken, og du fortsetter.

Feil skrives til `errori.log` i profilens mappe `diagnosi` (**Aiuto › Apri cartella della diagnosi**, Hjelp › Åpne diagnosemappen). Over 2 MB blir filen til `errori.log.1`, og en ny åpnes.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Hjelp › Lag diagnosefil (til å sende til utvikleren)…) lagrer en zip-fil der du velger, med:

- `sistema.txt`: versjon, system, prosessorer, AVX2, lyd, DeepRTTY, DeepCW, test, QSO-er, databaser, radio;
- `errori.log` (og `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: innstillingene uten passord, nøkler, e-postadresser, brukere og adresser.

Ingenting sendes automatisk: zip-filen sender du selv hvis du vil.

### Detaljert loggfil

**Aiuto › Registro dettagliato › Acceso** (Hjelp › Detaljert loggfil › På) skriver i `dettaglio.log` (mappen `diagnosi`) hva programmet gjør, med tider og feil. Den er av som standard: slå den på, gjenta problemet og lag diagnosefilen. I samme meny velger du emnene (radio, lyd, nettverk, panadapter, contest) og sletter loggfilen.

Emnet **Alle spotter og band map** skriver hver linje fra cluster, forkastede spotter med årsak, flyttede stasjoner, SSB?-merker og klikk. Det blir mange linjer: slå det av hvis du ikke trenger dem.

Tidene er i UTC, og like linjer tett etter hverandre telles. Høyst 4 filer på 5 MB beholdes. Passord, nøkler og e-postadresser fjernes, og lokatoren kortes til 6 tegn; kallesignaler og sendte meldinger blir værende.

Hvis programmet ikke åpnes, start det med `--verboso`: det registrerer alt fra første øyeblikk, bare den ene gangen. VHF-modulen skriver i `dettaglio-vhf.log`.

### Vanlige problemer

| Problem | Hva du gjør |
|---|---|
| «il PTT non è pronto» (PTT er ikke klar) | PTT-porten finnes ikke, eller radioen svarer ikke: kontroller kabelen og **PTT** i Impostazioni › Radio (Innstillinger › Radio). Ved neste melding prøver programmet igjen |
| «Hamlib non trovata» (Hamlib ikke funnet) | Windows: Hamlib er med i pakken; Linux: installer `libhamlib4`; macOS: Hamlib fra Homebrew; eller fyll ut **Cartella di Hamlib** (Hamlib-mappe) |
| «La porta del CAT è aperta da Hamlib» (CAT-porten er åpnet av Hamlib) | slå på **Porta condivisa (ponte interno)** (Delt port (intern bro)) for å bruke DTR/RTS på samme port |
| «CAT perso» (CAT falt ut), frekvens i rødt | radioen svarer ikke: kontroller kabel, strømforsyning og port. Loggen fortsetter; bekreft båndet ved første QSO (kapittel 10) |
| «PTT non rilasciato: controlla la radio» (PTT ikke sluppet: kontroller radioen) | se om radioen fortsatt sender, og slå den av hvis det trengs; Esc prøver igjen. Ofte er det høyfrekvens i USB-kabelen (kapittel 10) |
| serieporten åpnes ikke på Linux | legg brukeren til i gruppen `dialout` |
| RTTY i FSK sender ikke | kontroller FSK-port og -linje, eller velg AFSK |
| «WSJT-X non collegato» (WSJT-X ikke tilkoblet) | port 2237 brukes av et annet program: bruk multicastadressen 224.0.0.1 |
| CW-dekoderen ikke tilgjengelig | lydinngangen kan være opptatt: programmet prøver 5 ganger; kontroller lyd-**Ingresso** (Inngang) |
| svart vindu, flimring, heng | **Disegno software** (Programvaretegning) i Radio, keyer e audio; eller start med `--render=software` (eller `--render=wgl` for OpenGL) |
| PC-en er treg med dekoder C | lett modus starter automatisk på PC-er uten AVX2 med 1–2 prosessorer; variabelen `YA_DEEPRTTY=low` tvinger den fram, `full` slår den av |
| «Nessuna banca dati» (Ingen database) | kopier Master.dta, MASTER.SCP eller call history til mappen `dati`, eller last ned MASTER.SCP fra menyen |
| «Cluster non collegato» (Cluster ikke tilkoblet) | velg en node og slå på **Connetti all'avvio** (Koble til ved oppstart); kallesignalet må stå i Stazione (Stasjon) |

### Prøving uten radio

Miljøvariablene `YA_RTTY_WAV` og `YA_CW_WAV`, med stien til en WAV-fil, fungerer som radioens lyd, i sanntid og gjentatt: de brukes til å prøve RTTY- og CW-dekoderne uten radio.

## 19. Lisens og bidragsytere

YA-CONTEST er fri programvare: GNU General Public License v3.0 eller senere (filen `LICENSE`). Ingen garanti. Forfatter: IC8TEM.

| Del | Bidragsytere |
|---|---|
| RTTY-motor | IonoTTY av OK2ZAW (GPL-3) |
| Dekoder C | DeepRTTY av e04, kjørt som i IonoSpotter |
| CW-dekoder og -fossefall | CWKey av IZ0JNY (GPL-3), utviklet sammen med IC8TEM; fargepalett fra IP-TRX-CTRL av IC8TEM |
| DeepCW | nettverk av e04 (deepcw-engine, MIT), portert til C# av IZ0JNY, med ONNX Runtime (MIT, Microsoft) |
| CAT og rotorer | Hamlib (LGPL-2.1) |
| Rotorer og CALL3 | ideer og drivere fra YA-ROT av IC8TEM |
| Icom via nettverk | portering fra wfview (GPL-3), som selv bygger på kappanhang (HA2NON, ES1AKOS, W6EL) |
| Scope for Kenwood og Yaesu | Kenwoods kommandohåndbøker; formater (bare dataene) fra wfview og n1mm-scope-bridge av N0RC (GPL-3), Yaesu_ACC_Spectrum av MM5AGM (GPL-3), open890 og ts890-n1mm-spectrum av G4IVV (MIT) |
| Fjernstasjon IP-TRX-CTRL | protokoll, kryptering, paring, kodek og Icom-scope hentet fra IP-TRX-CTRL av IC8TEM (AGPL-3.0, gjenbrukt av forfatteren i YA-CONTEST under GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), etter libopus fra Xiph.Org m.fl. |
| Italab | fra PC Controller 1K av IC8TEM |
| Takk til | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Lyd | miniaudio |
| Støyreduksjon i SSB | RNNoise 0.1.1 av Jean-Marc Valin, Xiph.Org og Mozilla (BSD-3-Clause, filen `RNNOISE-BSD.txt`) |
| Land | cty.dat av AD1C (country-files.com) |
| CQ- og ITU-soner | HB9HIL/hamradio-zones-geojson (MIT) |
| Statistikkens kart | kyster og grenser fra Natural Earth (offentlig eiendom); kartstil og call areas fra YA-PROP av IC8TEM (GPL-3), områder utledet fra Tim Makins' nettsted EI8IC |
| Sending til QLog | formatet for databasen og UDP-meldingene utledet fra koden til QLog av OK1MLG (GPL-3) |
| Grensesnitt | Avalonia (MIT); skrifttypene Inter og Roboto Mono (SIL Open Font License) |
| Ideer for RTTY | MMTTY (AFC, ATC, fossefall), 2Tone av G3YYD (raised cosine, demping av én tone, Repeat Match) |
| Talemeldinger | som WavPTT |
| VHF-modul | ON4KST-chat og aircraft scatter fra NBMODES-IC8TEM (GPL-3, IC8TEM); formatet til ON4KST-protokollen fra KST4Contest av DO5AMF (GPL-3); UDP-formatet til AirScout av DL2ALF; bånd fra navnet i chatten, idé og eksempler fra wtKST av DL2ALF og DL8AAU (GPL-3); terreng Copernicus DEM (DLR, Airbus, EU/ESA) |
| Inspirasjon | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Testregler | fra arrangørenes offisielle regler |

**Aiuto › Informazioni e crediti** (Hjelp › Om og bidragsytere) viser versjon og bidragsytere inne i programmet.

## 20. VHF-modul: ON4KST-chat og aircraft scatter

VHF-modulen er et annet program, **YA-CONTEST-VHF**, ment for en ekstra skjerm under VHF/UHF-contester. Den installeres sammen med YA-CONTEST (i Start-menyen: «YA-CONTEST VHF»), men starter bare hvis YA-CONTEST allerede kjører: ellers vises en advarsel og den lukkes. Bare én kan være åpen om gangen: åpner du den på nytt, sier et varsel at den allerede er der. Slik forblir hovedprogrammet lett. I VHF-tester som bruker et av båndene på denne plassen, åpnes den av seg selv, uten å ta tastaturet, og lukkes sammen med programmet. I tester som også har HF-bånd, åpnes den først når radioen går til et av de båndene fra 50 MHz og opp. Lukker du den selv, kommer den ikke tilbake før du bytter test. Den åpnes også fra **Visualizza › Apri il modulo VHF** (Vis › Åpne VHF-modulen); den automatiske åpningen slås av i **Impostazioni › Modulo VHF da solo nei contest VHF** (Innstillinger › VHF-modulen automatisk i VHF-tester).

> ℹ Merk: Forbindelsen mellom de to programmene er lokal (127.0.0.1, port 12071). Den slås på i **Impostazioni › Rete… › Collegamento modulo VHF** (Innstillinger › Nettverk… › Tilkobling til VHF-modul) (på som standard).

### Hva den henter fra YA-CONTEST

- kallesignalet ditt og lokatoren din, contesten og båndene dens;
- loggen: hvem du allerede har kjørt, og på hvilke bånd;
- radioens bånd;
- kallesignalet du skriver i feltet: hvis det er i chatten, blir det den valgte stasjonen.

Fra modulen kan du sende det valgte kallesignalet til YA-CONTEST (**Metti nel campo** (Sett i feltet), eller dobbeltklikk på brukeren) og dreie rotoren mot stasjonen (**Gira il rotore** (Drei rotoren)); fra skedene også frekvensen og modusen (se **Sked** nedenfor). Lokatoren settes inn som foreslått og må bekreftes. Står det en komplett QSO i feltene som ikke er logget, varsler den første kommandoen, og den andre utføres; under sending utføres ikke kommandoen.

### Veiviser for VHF-modulen

**Procedura guidata** (Veiviser), ved siden av **Impostazioni…** (Innstillinger…), stiller inn modulen én side om gangen: tilkobling, chat, varsler, fly, antenne, lytterunde, terreng og tropo, panadapter, valgfrie funksjoner. Den viser bare sidene som er nyttige for testens bånd og det tilkoblede utstyret; **Mostra tutto** (Vis alt) viser alle.

- **Avanti** (Neste) bekrefter og lagrer siden; **Salta** (Hopp over) lar den være som den var.
- **Finisci dopo** (Fullfør senere) (eller Esc) avslutter og beholder det du har bekreftet; **Annulla** (Avbryt) setter alt tilbake som det var.
- **Prova la chat** (Test chatten) og **Prova le fonti** (Test kildene) starter bare med klikket.
- Første gang foreslår en linje øverst veiviseren, aldri under en test: **Comincia** (Begynn) åpner den, **Togli questa riga** (Fjern denne linjen) fjerner linjen for godt.

### ON4KST-chat

Du trenger en konto på on4kst.org (kallesignal og passord). Skriv dem inn i **Procedura guidata** (Veiviser) eller i modulens **Impostazioni…** (Innstillinger…); passordet sendes i klartekst, så bruk et som bare er for chatten. Rommet velges automatisk ut fra båndet (50/70 MHz, 144/432 MHz, mikrobølger…) eller manuelt, og står alltid skrevet i statuslinjen. Hvis du bytter bånd og det trengs et annet, vises **Passa a …** (Bytt til …): rommet byttes bare hvis du trykker på den.

- Til venstre meldingene: i oransje de til deg, i gult de fra den valgte stasjonen, i grått dine egne.
- Til høyre brukerne med lokator, IARU-avstand i km, asimut, neste aircraft scatter-vindu (✈) og bånd som allerede er kjørt. I **grønt** de som gjenstår på gjeldende bånd, i **grått** de som allerede er kjørt; i kursiv de som er borte. **Nascondi già collegati** (Skjul allerede kjørte) fjerner dem fra listen. Mange skriver båndene i navnet («Ronny 2m-9cm», «23/13/6/3», «SWL»): modulen viser dem etter et «+», og med **lyseblått** dem som bare oppgir andre bånd. Over listen velger du rekkefølgen (kallesignal, asimut, avstand), største avstand i km, **Nascondi assenti** (Skjul fraværende) og **Solo questa banda** (Bare dette båndet); den som ikke oppgir bånd, blir alltid stående i listen.
- **Enter** sender meldingen; med **Diretto a …** (Direkte til …) slått på blir den en «/cq NOMINATIVO …» bare for stasjonen som er skrevet ved siden av. Det kallesignalet endrer du ved å velge en stasjon; mens du skriver, endres det ikke av seg selv, heller ikke hvis du setter et annet kallesignal i feltet i YA-CONTEST.
- **Knappene med ferdige meldinger** (Sked ora, Ti chiamo, Aspetta, Grazie… (Sked nå, Jeg kaller deg, Vent, Takk…)) skriver teksten i linjen: du leser den over og sender den selv. De endres i **Impostazioni…** (Innstillinger…), én per linje, «scritta | testo» (knappetekst | melding), høyst 12; i teksten kan du bruke `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` og `{TIME+10}`. Tom liste = ingen knapper.
- Under en test, hvis meldingen inneholder QSO-dataene (rapport med nummer eller lokator), sier et varsel det, fordi mange regler forbyr å gi dem videre i chatten; for å sende den trengs et nytt trykk på Enter.
- Hvis du leser gamle meldinger, flytter ikke listen seg: **↓ N nuovi** (↓ N nye) går til bunnen.
- Når noen skriver til deg, eller chatten faller ut, vises en gul stripe også i YA-CONTEST: **Rispondi** (Svar) (Alt+O) klargjør svaret. Står det allerede en melding til en annen stasjon i feltet, blir den stående, og modulen sier det: send eller slett den, og svar deretter.

> ⚠ Advarsel: Modulen skriver aldri i chatten på egen hånd: hver melding sendes av deg.

### Sked

Under brukerne finnes panelet **Sked**. Modulen leser meldingene mellom deg og en annen stasjon (direkte, eller offentlige med ditt kallesignal) og gjenkjenner sked-forslag med frekvens og tid, for eksempel «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Den forstår ordene som brukes i sked (forslag, bekreftelser, «takk for QSO», avlysninger, «om 5 minutter», «nå») på engelsk, italiensk, tysk (også sveitsisk, østerriksk og luxembourgsk), fransk (også belgisk), nederlandsk/flamsk, dansk, svensk, norsk, islandsk, finsk, estisk, latvisk, litauisk, polsk, tsjekkisk, slovakisk, slovensk, kroatisk, serbisk, bosnisk, montenegrinsk, makedonsk, bulgarsk, russisk, ukrainsk, hviterussisk, rumensk, ungarsk, albansk, gresk, tyrkisk, spansk, katalansk, galisisk, baskisk, portugisisk, maltesisk, irsk, walisisk, georgisk og armensk (også skrevet med latinske bokstaver og uten aksenter). For hver sked: UTC-tid, kallesignal, lokator (fra meldingen eller fra brukerlisten), frekvens, bånd, modus og status.

| Status | Når |
|---|---|
| proposto (foreslått) | en av de to stasjonene har foreslått frekvens og tid |
| confermato (bekreftet) | det har kommet et «ok», «cfm», «rr», «va bene»… (også i samme melding som forslaget) |
| fatto (utført) | QSO-en med den stasjonen på det båndet står i YA-CONTEST-loggen, eller det har kommet «tnx qso» i chatten |
| scaduto (utløpt) | det har gått 15 minutter fra avtalt tid uten QSO |
| annullato (avbrutt) | en av de to har trukket seg i chatten |

- Tre minutter før (endres i **Impostazioni…** (Innstillinger…)) og på tidspunktet vises en gul stripe, her og i YA-CONTEST, som blir stående til du svarer: **Vai** (Gå) (Alt+O), **Aspetta** (Vent) 2, 5 (Alt+P) eller 10 minutter, eller ✕ (Alt+X). Linjen for skeden blir **oransje**, og på tidspunktet **lilla** i to minutter. Med **Suono** (Lyd) hører du også systemets varsellyd.
- Det varsles for bekreftede skeder og for forslag fra andre, ikke for dine egne ubesvarte invitasjoner: de forblir gule og fjernes 5 minutter etter tiden.
- Et varsel vises også hvis to skeder ligger mindre enn 5 minutter fra hverandre, eller hvis QSO-en ikke er der etter 5 minutter: **Sposta …** (Flytt …) og **Riprova…** (Prøv igjen…) klargjør meldingen, du sender den selv.
- **Vai** (Gå) (eller dobbeltklikk på linjen, eller Enter): YA-CONTEST går til sked-frekvensen (den virkelige: programmet tar seg av transverteren), setter modusen, kallesignalet og lokatoren i feltet og dreier, med **Gira il rotore** (Drei rotoren) aktivert og en rotor konfigurert, antennen mot stasjonen. **Shift+klikk** på Vai (eller menyvalget med høyre museknapp) dreier via den lange veien. Under sending gjør **Vai** (Gå) ingenting, og varselet blir stående.
- **Nuovo…** (Ny…), **Modifica…** (Rediger…) og **Elimina** (Slett) (eller Del-tasten) brukes for sked avtalt muntlig, på telefon eller i en annen chat. Med høyre museknapp kan du også endre status.
- Skedene lagres per økt, i mappen `sked` i profilen: åpner du den samme loggen igjen, finner du listen igjen.

> ℹ Merk: Gjenkjenningen er forsiktig: en melding uten frekvens innenfor testens bånd, eller uten tid eller et sked-ord (sked, QRV, pse, try, ok…), lager ingenting. Mangler en sked, legger du den til med **Nuovo…** (Ny…).

### Aircraft scatter

Når en stasjon er valgt, leter modulen etter flyene som i løpet av de neste 15 minuttene passerer over radiohorisonten til dere begge, nær ruten (korridor på 25 km). For hvert fly vises start, varighet, flyvning, flygenivå, avstand fra ruten og elevasjonen sett fra deg og fra DX-en. I lilla vinduene som er åpne nå, i rødt de som åpner innen 3 minutter. **Testo AS in chat** (AS-tekst i chatten) forbereder en melding med tidspunktet for den sterkeste refleksjonen mellom 2 og 15 minutter fram i tid, som du leser gjennom og sender; linjen **Da proporre** (Kan foreslås) sier hvilket fly og når.

**Varsel om refleksjon.** Ett minutt før den sterkeste refleksjonen mot den valgte stasjonen vises et varsel, uten lyd: **Scrivi in chat…** (Skriv i chatten…) (Alt+O) klargjør meldingen. Antenne og radio beveger seg ikke. Slås av i **Impostazioni…** (Innstillinger…), delen **Avvisi** (Advarsler).

**Zona forte** sier i hvor mange sekunder flyet passerer svært nær linjen mellom de to stasjonene, der refleksjonen er mye sterkere: midt på en strekning på 650 km er det omtrent 5 km til hver side på 144 MHz og 1,7 km på 432 MHz. **Riflessi laterali (beta)**, som slås på i innstillingene, hjelper når et fjell stenger den direkte linjen: den viser fly utenfor linjen som begge stasjonene ser. Dere må begge peke mot flyet, ikke mot den andre stasjonen; et klikk på raden dreier antennen din. Tapet har to anslag, et optimistisk og et forsiktig, fordi målinger fortsatt mangler. Fjell teller bare med Copernicus-terrenget; med AirScout aktiv vises ikke listen.

**Rain scatter og FM.** På mikrobølgene, når signalet reflekteres av regnet, blir stemmen i SSB ofte utydelig: i FM er den vanligvis lettere å forstå. Reglene for IARU Region 1 tillater CW, SSB og FM; andre tester begrenser FM til noen bånd, og programmet advarer bare der den ikke er tillatt (i Contest Romagna er den tillatt fra 10 GHz og opp). Rapporten for et reflektert signal kan avsluttes med «s», for eksempel 59s; med «a» hvis det kommer via aurora.

Kildene for flyene, prøvd i denne rekkefølgen:

| Kilde | Hva som trengs |
|---|---|
| VRS-server (Virtual Radar Server) | adresse, bruker og passord; **Importa il file .feed di AirScout** (Importer AirScouts .feed-fil) leser dem fra filen du allerede bruker med AirScout |
| airplanes.live | en API-nøkkel (abonnementene koster i dag penger) |
| adsb.fi | ingenting: åpne data, bare for personlig bruk |
| OpenSky | client_id og client_secret for kontoen din; forespørslene bruker daglige kreditter |

Påloggingsopplysningene blir i filen `modulo-vhf.json` i profilen din, på denne datamaskinen: de havner verken i logger eller i diagnosefiler.

### AirScout

Hvis du bruker AirScout av DL2ALF, slår du på serveren i AirScouts innstillinger (UDP, port 9872): modulen spør den om ruten til den valgte stasjonen og viser de nærmeste flyene med deres «potensial» (100 = nyttig nå, 50 = kan bli det). **Mostra in AirScout** (Vis i AirScout) åpner ruten i kartet dens. Svarer ikke AirScout på 30 sekunder, bruker modulen den interne beregningen.

### Terreng (Copernicus)

Uten AirScout kan modulen også kontrollere optisk sikt over terrenget, din og DX-ens mot flyet, med den digitale modellen Copernicus (GLO-90, ca. 90 m; GLO-30 på forespørsel). Flisene lastes bare ned hvis du slår på **Scarica il terreno Copernicus** (Last ned Copernicus-terreng), og bare langs ruten; de blir i mappen `dem` i profilen. I minnet tar terrenget høyst 300 MB. I **Impostazioni…** (Innstillinger…), ved **Terreno sul disco** (Terreng på disken), leser du hvor mye plass det tar, og med **Svuota** (Tøm) sletter du det (det første klikket ber om bekreftelse); områdene som trengs, lastes ned igjen. Høyden på antennen din skrives i **Procedura guidata** (Veiviser) eller i **Impostazioni…** (Innstillinger…), der du også finner k-faktoren (4/3 som standard).

> ℹ Merk: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### VHF-verktøy: Tropo, I loben, Multibånd, MS / EME

Nederst, ved siden av fanen **Aircraft scatter**, er det fem faner med hjelp til testen. Innstillingene ligger nederst i **Impostazioni…** (Innstillinger…) for modulen, i delen «Strumenti VHF» (VHF-verktøy). Den første, **Retning**, viser hvor det lønner seg å dreie antennen: den summerer kilometerne til stasjonene som ennå ikke er kjørt i hver retning (ON4KST-chat, cluster, skeder de neste 10 minuttene og, med liten vekt, lokatordatabasene) og flytter nylig avlyttede retninger nedover. **Drei**, eller et klikk på rosen, fører antennen dit. **Lytterunde** går fra én retning til den neste med tidene du skriver (asimut/sekunder, f.eks. `325/60, 0/60`), med dem som hentes **Fra beste retninger** eller **Fra de tettest befolkede smårutene**: den venter mens du sender eller det står et kallesignal i feltet, og settes på pause hvis du dreier antennen på annen måte. Etapper i forbudte sektorer hoppes over. Mens du kaller CQ, beveger ikke antennen seg av seg selv, heller ikke i pausene, og runden fortsetter ett minutt etter siste CQ. Med **Drei også mens jeg kaller CQ, for hver N CQ** (av som standard, N = 3) sender den N CQ per retning, lytter gjennom hele pausen etter den siste og dreier deretter; den automatiske CQ-en venter til antennen er framme, høyst halvannet minutt. Trykker du F1 selv, starter CQ-en med en gang. Ved siden av hver etappe står byen og smårutene med 6 tegn med flest stasjoner i den retningen (f.eks. «Roma JN61FU 23, JN61GV 23»), talt i databasen til IARU-roboten (iaru.oevsv.at) innen 750 km fra deg; avstanden endres i **Småruter innen km**. **Alle smårutene** åpner den fullstendige listen, rute for rute og for alle land: et klikk dreier antennen dit. Under ligger trinnene på **±1, ±2, ±5 og ±10** grader, **fri dreiing** begge veier og **STOP**. Med **Ta med tropoprognosen** teller stasjoner lenger enn 200 km mer der tropoen er åpen. Gjelder fra 144 MHz og opp; på 50 og 70 MHz med egen avkryssing; på HF er den av. Uten rotor er den en påminnelse om å dreie for hånd.

**Tropo** — prognose for troposfærisk utbredelse de neste 72 timene, beregnet med motoren i **LIVETROPOVHF** fra IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): kartene over tropoindeksen fra William Hepburn (dxinfocentre.com) og fra F5LEN (tropo.f5len.org) leses farge for farge og samples langs storsirkelen fra din lokator mot de viktigste landene (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Nord-Afrika …). I feltet ved siden av **Oppdater** velger du kilden: de to kartene eller bare ett av dem, eller **egen (GFS)**, som er standard: den «egne» prognosen til LIVETROPOVHF, som modulen beregner fra profilene i GFS-modellen (NOAA). Den dekker ca. 1000 km rundt ruten din med 4 tegn, hver 3. time i 3 døgn, med samme indeks fra 0 til 10, for 144 MHz. Den laster ned ca. 1,5 MB på halvannet minutt, hvis nedlasting er på, ved hver nye modellkjøring (fire om dagen); hvis NOAA ikke svarer, prøver den med Open-Meteo. Tynne kanaler nær bakken kan unnslippe den.

- Tabellen har en rad per retning (asimut og avstand) og en kolonne for hver 6. time; tallet er gjennomsnittsindeksen langs banen, med fargene fra Hepburns tegnforklaring. «Fino a» (Inntil) er avstanden så langt gjennomsnittet holder seg på 3 eller mer.
- Rosen til venstre viser de samme retningene på timen valgt i **Ora** (Time): den fargede strålen når så langt kanalen holder seg åpen.
- Øverst den beste ventede åpningen, med asimuten du skal dreie antennen til og båndene du kan prøve (indeks 2–4: 144; 4–6: også 432; 6–8: også 1296; fra 8: duct, også mikrobølgene), begrenset til båndene i testen.
- Klikk på en rad (eller på strålen): detaljer og **Gira il rotore** (Drei rotoren) mot den retningen.
- Kartene lastes ned slik LIVETROPOVHF gjør (samme sider, samme filer, hver 6. time) og tas vare på i mappen `tropo` i profilen: åpner du modulen igjen innen 6 timer, lastes de ikke ned på nytt. Hvis linjen faller ut midtveis, beholdes de forrige kartene for timene som mangler, og det prøves igjen etter en time. Hvis du oppgir mappen til et installert **LIVETROPOVHF** og der finnes nye kart (mappen `Dati`), bruker modulen dem uten å laste ned noe; **Apri LIVETROPOVHF** (Åpne LIVETROPOVHF) starter programmet for hele kartet og spottene i sanntid.

**Mappa tropo** (Tropokart), knappen øverst i modulen, åpner et vindu med prognosen som YA-CONTEST beregner fra dataene i værmodellen GFS. Fargene går fra svakt til svært sterkt: med pilene ser du på de neste 24 timene, med knappene øverst bytter du bånd. Vinduet tar ikke tastaturet fra QSO-feltet, og du plasserer det hvor du vil.

Så snart det åpnes, leter modulen selv etter kanaler, det vil si luftlagene som fører signalet langt. Grønn linje mot et land: sannsynlig kanal; oransje: mulig; stiplet lilla: ikke nok data; tynn grå: ingen kanal. En stiplet grønn eller oransje linje betyr at kanalen kommer senere, på timene som står under landet. Med et klikk på et land leser du nederst mellom hvilke høyder kanalen ligger, om antennen din er inne i den, på hvilke timer (UTC) og på hvilke bånd. **Gira a…** (Drei til…) dreier antennen; av seg selv beveger den seg aldri.

Første gang tar det omtrent to minutter å laste ned dataene, og du kan avbryte det; deretter høyst én gang hver 6. time. I **Impostazioni…** (Innstillinger…), i delen «Strumenti VHF» (VHF-verktøy), slår du av knappen, det automatiske søket eller nedlastingen, og skriver inn bakkehøyden: er den tom, gjelder høyden fra terrenget som allerede er lastet ned, eller, hvis det mangler, modellens, som nær kyster og fjell kan være langt fra den virkelige. Rutene er på ca. 100 km: prognosen sier hvor du bør prøve, men garanterer ikke forbindelsen.

> ℹ Merk: Indeksen er en modellprognose: bekreft alltid med fyrene og med spottene fra clusteret.

**I loben** — hvem som er innenfor antennens lobe akkurat nå. Asimuten kommer fra rotoren i YA-CONTEST (med **Segui il rotore** (Følg rotoren)); uten rotor velger du den for hånd. Strålebredden per bånd stilles i **Impostazioni…** (Innstillinger…) (standard 30° på 144, 20° på 432, 12° på 1296). Så lenge modulen er åpen, gjelder den også for varselet «fuori dal fascio» (utenfor strålen) i YA-CONTEST.

- Kilder: brukere i ON4KST-chatten (i fet skrift), clusterspotter fra 50 MHz og oppover med lokator (fra kommentaren eller fra databasene), lokatordatabaser (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, fra de samme mappene som YA-CONTEST).
- I grått de du allerede har kontaktet på gjeldende bånd, i oransje med ★ de nye rutene; nederst listen over nye ruter i den retningen. Sortering etter poeng (de nye først) eller etter avstand.
- Et klikk på en rad setter kallesignal og lokator i feltet i YA-CONTEST.

**Multibånd** — etter hver QSO vises de høyere båndene i testen med den stasjonen: allerede gjort eller ikke gjort, hvor den er aktiv (ON4KST-chatten nå, EME/GHz-databasen, logger fra tidligere tester i loggmappen) og poengene (IARU-km). Klikk på et bånd for å forberede meldingen (standard «QSY 432.200?», kan endres). **Invia in chat e crea gli sked** (Send i chatten og lag skedene) sender den privat i ON4KST-chatten og legger til en oppføring i Sked-listen for hvert bånd som gjenstår (den første om 3 minutter, deretter hvert 3.); **Solo sked** (Bare sked) skriver ikke i chatten. Båndene som stasjonen oppgir i navnet sitt i chatten, er merket «dichiarata in chat» (oppgitt i chatten).

**MS / EME** — skriv lokatoren til motstasjonen (eller velg en stasjon i chatten).

- Til venstre de neste maksimumene for de viktigste meteorsvermene (Kvadrantidene, Lyridene, Eta Akvaridene, dagtids-Arietidene og Zeta Perseidene, Sørlige Delta Akvaridene, Perseidene, Drakonidene, Orionidene, Leonidene, Geminidene, Ursidene), med datoen beregnet hvert år fra solens lengde og ZHR fra kalenderen til IMO (International Meteor Organization). Klikk på en sverm for å velge den.
- I midten, time for time, posisjonen til radianten sett fra midtpunktet av forbindelsen og et anslag over utbyttet (i gult de beste timene): radianten må være over horisonten, helst i middels høyde og til siden for banen. Siden sier hvilken vei antennen skal flyttes noen grader.
- Til høyre Månen (asimut og elevasjon fra deg og fra motstasjonen) og EME-vinduene de neste 48 timene, altså når Månen er over minste elevasjon (standard 5°) fra begge stasjonene. Månens posisjon kommer fra LIVETROPOVHF (nøyaktighet ca. 0,3°). Øverst vises også Doppler for ditt eget ekko og den med motstasjonen, samt **Følg Månen**, som lar rotoren til YA-CONTEST følge den (kapittel 10, «Rotorer»).

### Panadapter i VHF-modulen

Fanen **Panadapter** (nederst, ved siden av **Aircraft scatter**) viser den samme panadapteren som YA-CONTEST — spektrum, fossefall, zoom, fast skala, farger, etiketter fra cluster, ON4KST-chat (i fiolett) og skimmer — men på den andre skjermen, sammen med chatten. **Stacca in una finestra** (Løsne i et vindu) flytter den til et eget vindu; når du lukker det, går den tilbake til fanen.

- **Bare ett program om gangen bruker SDR-en.** **Apri il panadapter** (Åpne panadapteren) ber YA-CONTEST om SDR-en: der lukkes panadapteren (og CW-mottaket fra SDR-en), og SDR-en åpnes i modulen. Hvis du åpner panadapteren i YA-CONTEST igjen, lukker modulen sin, og SDR-en går tilbake til hovedprogrammet; når modulen lukkes, blir SDR-en ledig. For alltid å beholde SDR-en i hovedprogrammet fjerner du haken ved **Panadapter nel modulo VHF** (Panadapter i VHF-modulen) i **Impostazioni › Radio, keyer e audio… › Panadapter** (Innstillinger › Radio, keyer og lyd… › Panadapter): modulen får et nei med begrunnelse.
- **Kilde og innstillinger** (SDRplay, IC-7610, TCI eller ExtIO, forsterkning, transverter, radioens IF-uttak, forskyvning og invertering for IC-7610, kanaler og terskel for skimmeren) forblir de fra YA-CONTEST: modulen får dem med tilkoblingen. Fra modulen velges bare fossefallets hastighet, midling, farger, skala, spotter og skimmer.
- **Klikkene utføres av YA-CONTEST**: klikk = QSY, høyreklikk = split (TX på den klikkede frekvensen; høyreklikk på den røde linjen = split av), klikk på en etikett = QSY og kallesignal i feltet som i band map. De samme reglene som i hovedprogrammet gjelder: ingen sending i fyrsegmentene, ingen kommandoer under sending.
- **CW- og RTTY-skimmer**: kjører i modulen på I/Q-en som modulen mottar, med hvert sitt felt; kallesignalene går til band map i YA-CONTEST (SKM, fyr i rav) og kommer tilbake til panadapteren som etiketter.

**IC-7610 over 50 MHz.** IC-7610 tar imot opptil 60 MHz (HF og 6 m). Fra 4 m og oppover (70, 144, 432 MHz …) trengs radioens transverter (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Innstillinger › Radio, keyer og lyd… › Transverter › Tabell per bånd…)): skalaen viser da den virkelige frekvensen (MF + oscillator), og klikkene går tilbake til MF. Hvis transverteren mangler, eller oscillatoren ikke bringer båndet innenfor radioens dekning, vises i stedet for skalaen varselet «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 over 50 MHz: transverter trengs for båndet …) med knappen **Apri le impostazioni…** (Åpne innstillingene…) (åpner fanen Transverter i YA-CONTEST); skimmeren stopper så lenge skalaen ikke er riktig. Samme regel gjelder i panadapteren i YA-CONTEST.
