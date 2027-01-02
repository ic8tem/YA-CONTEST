# YA-CONTEST - Bruksanvisning

## 1. Vad är YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") är en loggare för HF- och VHF-contester för radioamatörer, skriven av IC8TEM. Den körs på Windows (från Windows 7 SP1 till Windows 11), Linux och macOS, i C# med .NET 8 och Avalonia. Det är fri programvara: GNU General Public License v3.0 eller senare.

Programmet har **ett enda fönster**, som anpassar sig till skärmen: från en bärbar dator med 1024×768 till en bildskärm på 1920×1080 och större. I fönstret finns loggen, anropssignalfältet med utväxlingen, makrona F1–F12, check partial, poängen, klustret, kartan, den mottagna RTTY- och CW-texten med vattenfallet, och QTC-panelen i WAE.

Vad den gör, i korthet:

| Del | Innehåll |
|---|---|
| Contester | 435 contestdefinitioner i `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE med QTC, RTTY-contester, VHF IARU och ARI, QSO-partyn…); även UDC-definitioner från N1MM kan importeras |
| Poäng | i realtid: dubbletter, multiplikatorer, anropssignalens status på varje band, avstånd och azimut, rate, ODX |
| Inmatning | Enter ESM som N1MM eller i CT/QARTest-stil, check partial (Master.dta, MASTER.SCP), N+1, call history, lokatorer, kontroll av utväxlingen innan loggning |
| Radio | CAT med Hamlib (COM/USB-port med intern brygga, eller rigctld), nätverksradio från Icom och Kenwood TS-890/TS-990 med LAN-ljud, PTT, TUNE |
| CW | WinKeyer, DTR/RTS-ledningar, ljudton eller CW via CAT; CW-avkodare med horisontellt vattenfall och DeepCW; CW-tangentbord |
| RTTY | mottagning med IonoTTY-motorn (avkodare A, B och C = DeepRTTY), vertikalt vattenfall som MMTTY, AFC, ATC, mute av en ton, Repeat Match; sändning i AFSK eller FSK |
| SSB | WAV-röstmeddelanden bearbetade som i WavPTT (volym, filter, kompressor), röst sammansatt bokstav för bokstav, TCI |
| Kringutrustning | slutsteg (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotorer (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Nätverk | telnet-kluster med skimmer, UDP som N1MM, WSJT-X/JTDX/MSHV, onlinepoäng, Club Log, QRZ.com, multioperatör med interlock |
| Export | Cabrillo 3, ADIF, EDI (en fil per band), CSV, QSL-etiketter, sammanfattning; import av Cabrillo, ADIF och EDI |
| Loggens säkerhet | varje QSO skrivs direkt till disk, ångra, säkerhetskopia i en mapp |

**Viktigaste tack.** RTTY-motor: IonoTTY av OK2ZAW (GPL-3). Avkodare C: DeepRTTY av e04. CW-avkodare: CWKey av IZ0JNY (GPL-3), utvecklad tillsammans med IC8TEM; DeepCW av e04 (MIT) med ONNX Runtime. CAT och rotorer: Hamlib (LGPL). Rotorprotokoll och CALL3 från YA-ROT av IC8TEM. Icom via nätverk: portering från wfview. Länder: cty.dat av AD1C. Gränser för CQ- och ITU-zoner: HB9HIL (MIT). Gränssnitt: Avalonia; typsnitten Inter och Roboto Mono. Inspiration: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). Den fullständiga listan finns i kapitel 19.

> ⚠ Varning: Contestregler som i contestlistan är märkta «da verificare» (ska kontrolleras) måste jämföras med det officiella regelverket före tävlingen.

## 2. Installation och första start

### Paket

.NET behöver inte installeras: varje paket innehåller redan allt.

| Paket | System | Anmärkningar |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bitar | Hamlib ingår, med DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bitar | installationsprogram för samma paket |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bitar | Hamlib ingår, med DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib ingår, med DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 och senare, 32 bitar | .NET 6, Hamlib ingår, **utan DeepCW**. Internetanslutningarna använder TLS 1.2: inte provat på Windows 7 |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 och senare | installationsprogram för samma paket. Internetanslutningarna använder TLS 1.2: inte provat på Windows 7 |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 och senare, 64 bitar | .NET 6, Hamlib ingår, **utan DeepCW**. Internetanslutningarna använder TLS 1.2: inte provat på Windows 7 |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bitar | Hamlib från paketet `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib från paketet `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib från paketet `libhamlib4`, **utan DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **utan DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib från Homebrew; appen är inte signerad |

Paketen finns på projektets sida *Releases* på GitHub.

**Windows.** Med zip-filen: packa upp mappen och starta `YA-CONTEST.exe`. Med installationsprogrammet: följ sidorna (italienska, engelska eller spanska); du kan välja en ikon på skrivbordet. Installationsprogrammet ber om administratörsbehörighet, eller om att installera bara för dig.

**Varning från Windows vid första installationen.** YA-CONTEST för Windows saknar betald digital signatur. Första gången kan Windows visa «Windows skyddade datorn» med «okänd utgivare». Hämta programmet bara från den officiella sidan, `https://github.com/ic8tem/YA-CONTEST/releases`. Om du har hämtat det därifrån trycker du på **Mer information** och sedan på **Kör ändå**. För att vara säker på att filen är den som publicerats öppnar du Kommandotolken i filens mapp och skriver `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: numret ska vara samma som det bredvid filens namn i `SHA256SUMS.txt`, på samma sida. Om det är ett annat ska du inte öppna filen utan hämta den på nytt.

**Linux.** Packa upp och starta `./YA-CONTEST`. För radion behövs paketet `libhamlib4`; för serieportarna måste din användare vara med i gruppen `dialout`.

**macOS.** Packa upp; appen är inte signerad, så systemet ber om bekräftelse första gången den öppnas. Hamlib installeras med Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Datamappar

Inställningar, loggar och databaser ligger inte i programmappen utan i profilmappen:

| System | Profilmapp |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux och macOS | `~/.config/YA-CONTEST` |
| Portabel version | `profilo` inne i programmappen |

I profilmappen:

| Fil eller mapp | Innehåll |
|---|---|
| `impostazioni.json` | alla inställningar |
| `impostazioni.buona.json` | kopia av inställningarna som gjorts vid den senaste lyckade starten: den används av sig själv om filen skadas |
| `impostazioni.illeggibile-DATA.json` | den skadade filen, lagd undan |
| `edi-scritti.json` | används för att känna igen EDI-filer som ändrats för hand |
| `log` | loggarna (`.yalog`) och dagens avkodade text (`decodifica_AAAAMMGG.txt`) |
| `dati` | databaser: Master.dta, MASTER.SCP, call history, CALL3, VHF-filer |
| `voce` | inspelade bokstäver och siffror för den sammansatta rösten |
| `WAV` | filerna med röstmeddelanden |
| `contest` | importerade contestdefinitioner (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | nedladdad cty.dat (har företräde framför programmets egen) |
| `regolamenti.json` | resultatet av den senaste kontrollen av regelverken |
| `eccezioni-nominativi.txt` | de länder du själv har gett anropssignalerna («… är från…», kapitel 5) |

**Portabel version.** I paketet finns filen `portable.txt.esempio`. Byt namn på den till `portable.txt`: från och med då ligger inställningar och loggar i mappen `profilo` bredvid programmet, till exempel på ett USB-minne. Installationsprogrammet kopierar inte `portable.txt`.

### Första start

1. Första gången på varje dator öppnas **Bande di questa postazione** (Band för denna plats): markera dem du kan använda härifrån. Sedan, i en ny installation, öppnas **Verifica guidata** (Guidad kontroll): ett steg i taget kontrolleras anropssignal, radio, sändning, ljud och resten (kapitel 15). Om du har stängt av den och anropssignalen saknas öppnas fönstret **Stazione** (Station): skriv anropssignal och lokator.
2. **File › Nuovo contest…** (Arkiv › Ny contest…): välj contest (kapitel 4).
3. **Impostazioni › Radio, keyer e audio…** (Inställningar › Radio, keyer och ljud…): anslutning av radion, PTT, CW, RTTY, ljud.
4. **Impostazioni › Rete…** (Inställningar › Nätverk…): kluster, UDP, onlinepoäng.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Inställningar › Databaser › Hämta uppdaterade cty.dat och MASTER.SCP).
6. För telefoni: **Impostazioni › Macro e messaggi vocali…** (Inställningar › Makron och röstmeddelanden…).

### Uppdatera databaserna

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** hämtar `cty.dat` från country-files.com (AD1C) och `MASTER.SCP` från supercheckpartial.com. Filerna hamnar i profilen; programmet läser in dem direkt, även under tävlingen: länder och poäng räknas om och den öppna loggen förblir som den är, med sin Ångra-funktion. Ett meddelande i fältet längst ned talar om vad som har uppdaterats. De länder du själv har rättat («… är från…») behålls.

**Programuppdateringar.** Vid varje start (efter 15 sekunder) och sedan var 6:e timme kontrollerar YA-CONTEST på GitHub om det finns en nyare version. Som standard sköter det allt självt och **aldrig under contesten**: under tävlingen söker och hämtar det ingenting utan väntar till slutet (**Controlla adesso** (Kontrollera nu) fungerar alltid). Sedan hämtas den nya versionen i bakgrunden, det kontrolleras att filen är identisk med den publicerade (SHA-256 som GitHub anger), en text längst ner meddelar det och den installeras **när du stänger programmet**; nästa gång öppnas det redan uppdaterat. Om den öppna loggens contest pågår, eller om det senaste QSO:t är mindre än en timme gammalt, installeras ingenting utan programmet väntar till nästa stängning. Detsamma gäller om du håller på att stänga av datorn. Om en annan kopia av YA-CONTEST är öppen från samma mapp, eller VHF-modulen om du själv har öppnat den, väntar uppdateringen till nästa stängning: stäng i så fall modulen före programmet. Den som programmet har öppnat stängs av sig själv. Loggen, inställningarna och den portabla profilen behålls. Samma val finns i **Impostazioni › Rete… › Aggiornamento automatico** (Inställningar › Nätverk… › Automatisk uppdatering), med installationens typ och datum för den senaste kontrollen. Hur uppdateringen sker beror på hur du installerade det:

| Installation | Hur det uppdateras |
|---|---|
| Windows med installationsprogrammet | Vid stängning startar det nya installationsprogrammet tyst (om du installerade för alla användare ber Windows om administratörsbehörighet). |
| Linux med .deb-paketet | Med apt, som resten av systemet: paketet lägger självt till YA-CONTEST:s signerade arkiv, så uppdateringen kommer via **Programuppdateringar** eller med `sudo apt update && sudo apt upgrade`. Systemets automatiska uppdateringar (unattended-upgrades) rör den inte, så att programmet inte byts mitt under en tävling. Dessutom gör programmet det: det hämtar det nya paketet och installerar det vid stängning; systemet frågar efter lösenordet. Om apt redan har uppdaterat det frågas ingenting. |
| Linux: `.rpm`, Arch, Slackware | Programmet hämtar det nya paketet och installerar det vid stängning; systemet frågar efter lösenordet. |
| Portabel mapp (zip för Windows, tar.gz för Linux, zip för macOS), `.AppImage`, `YA-CONTEST.app` | Vid stängning tar den nya versionen den gamlas plats: dina filer (profilen, portable.txt, loggar) rörs inte. Om något går fel kommer den tidigare versionen tillbaka av sig själv. Med `.AppImage` och `YA-CONTEST.app` ligger den gamla kvar bredvid, med ett namn som slutar på `.vecchio`, tills den nya har öppnats: om den nya inte startar, ta bort den och stryk `.vecchio` ur namnet. Mappen måste vara skrivbar; om den inte är det öppnas releasesidan. |

**Hur lång tid det tar.** Att byta ut filerna är oftast en fråga om sekunder; på en långsam eller hårt belastad dator kan det ta ett par minuter. Om du under tiden dubbelklickar på YA-CONTEST öppnas det inte genast: det väntar tills bytet är klart och öppnas av sig självt, bara en gång.

**Om uppdateringen avbryts** (strömmen, antivirus), med mappen eller med installationsprogrammet för Windows, lägger YA-CONTEST vid nästa start tillbaka den tidigare versionen, öppnas igen och talar om det för dig. Om det i stället inte går att öppna hittar du `RIPRISTINA-YA-CONTEST.cmd` i dess mapp (`ripristina-ya-contest.sh` i Linux och Mac): dubbelklicka på den så är den tidigare versionen tillbaka. Filen finns bara tills den nya versionen har öppnats utan problem. Med installationsprogrammet lägger Windows också självt tillbaka den tidigare versionen, första gången du loggar in igen; om du hade installerat för alla användare kan Windows be dig om administratörsbehörighet.

> ℹ Obs: om Windows-sökvägen innehåller en accent (till exempel användaren «Nicolò») installerades den automatiska uppdateringen inte till och med 0.9.9: hämta den här versionen för hand, de följande kommer av sig själva.

**Aiuto › Aggiornamenti del programma** (Hjälp › Programuppdateringar) innehåller: **Controlla adesso** (Kontrollera nu); **Installa ora l'aggiornamento scaricato (e riapri)** (Installera den hämtade uppdateringen nu och öppna igen); **Torna alla versione precedente…** (Gå tillbaka till föregående version…); **Controllo automatico all'avvio e ogni 6 ore** (Automatisk kontroll vid start och var 6:e timme) ja/nej; **Scarica da solo e installa alla chiusura** (Hämta automatiskt och installera vid stängning) ja/nej (med «nej» öppnas ett fönster som frågar: **Installa ora e riapri** (Installera nu och öppna igen), **Alla chiusura** (Vid stängning), **Più tardi** (Senare), **Salta questa versione** (Hoppa över den här versionen)); **Anche le versioni di prova** (Även testversioner) ja/nej (med «nej» kommer bara de officiella versionerna).

**Gå tillbaka till föregående version.** Om en ny version inte passar dig hämtar **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Hjälp › Programuppdateringar › Gå tillbaka till föregående version…) den du hade tidigare, kontrollerar den och lägger tillbaka den; loggar och inställningar behålls. Versionen du valt bort installeras inte längre av sig själv: programmet väntar på nästa. Det krävs internet och det går inte att komma längre ned än 0.9.5. Om du har öppnat loggar med den nya versionen, gör först en kopia av dem. Med Linux-paketen hämtar programmet filen och ger dig kommandot att skriva.

**Linux-paket.** Det är systemet (polkit, kommandot `pkexec`) som frågar efter lösenordet, inte YA-CONTEST. Om du avbryter, om lösenordet är fel eller om systemet är upptaget behålls den tidigare versionen och programmet säger det en gång; den versionen föreslås inte på nytt av sig själv. I **Impostazioni › Rete… › Aggiornamento automatico** (Inställningar › Nätverk… › Automatisk uppdatering) finns orsaken och kommandot att ge för hand; för att försöka igen: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Hjälp › Programuppdateringar › Kontrollera nu). Om `pkexec` saknas hämtas paketet och du installerar det själv med det kommandot. Där paket inte kan installeras på det sättet (till exempel Fedora Silverblue) öppnas releasesidan.

> ℹ Obs: Med `.rpm`, Arch och Slackware fungerar den automatiska uppdateringen från och med den version som innehåller den: den installerar du för hand, de följande kommer av sig själva. Installationen av Linux-paket från programmet har ännu inte provats på riktiga system.

Installera på Linux med apt (en enda gång; sedan kommer uppdateringarna av sig själva):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Eller hämta `ya-contest_<versione>_amd64.deb` från releasesidan och installera den med `sudo apt install ./ya-contest_<versione>_amd64.deb`: arkivet läggs till av sig självt, första gången; om du sedan tar bort det kommer det inte tillbaka. Kommandona är `ya-contest` och `ya-contest-vhf`, och de två posterna finns i programmenyn (Amatörradio). För att ta bort allt: `sudo apt purge ya-contest`.

**Medföljande databaser.** Paketet innehåller redan `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (VHF-lokatorer) och `vhfdb_eme_ghz.txt` (EME och GHz) i programmets mapp `data/db`: check partial, N+1 och lokatorerna fungerar direkt. `vhf.csv` och `MasterVHF.dta` kommer från databasen för de europeiska VHF-contesterna i IARU Region 1. En fil med samma namn i profilens mapp `dati` ersätter den medföljande. Vid första starten, och sedan var 7:e dag, hämtar programmet själv uppdaterade `cty.dat` och `MASTER.SCP` (tyst; bara om det finns något nytt visas ett meddelande). VHF-lokatorerna från IARU-roboten hämtas inte automatiskt, eftersom webbplatsen inte tillåter det för program: den medföljande kopian ligger kvar tills du lägger en ny i mappen `dati`. Om check partial inte hittar någon databas visas en varning med åtgärden i panelen.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Inställningar › Databaser › Öppna databasmappen…) öppnar mappen `dati`. Du kan kopiera dit manuellt:

| Fil | Användning |
|---|---|
| `*.dta` (Master.dta) | check partial; ett namn med «VHF» räknas som VHF-databas |
| `*.scp` (MASTER.SCP) | check partial och N+1; RTTY-avkodare C använder den för att rätta anropssignaler |
| `*history*.txt` | call history: anropssignalens redan kända utväxling. Om namnet börjar med contestens kod (t.ex. `CQWWCW_history.txt`) gäller den bara för den contesten |
| `CALL3*` | anropssignalernas lokatorer (VHF) |
| `*VHF*.csv` | anropssignalernas lokatorer (VHF) |
| `*EME*.txt` | EME-stationernas lokatorer |
| `groups.json`, `dxcc_matches_one_iota.json` | officiell IOTA-lista: gruppens namn, kontroll av referensen, föreslagen referens (se nedan) |

Databaserna läses in vid start, i bakgrunden; **Impostazioni › Banche dati › Ricarica le banche dati** (Inställningar › Databaser › Läs in databaserna igen) läser in dem igen utan omstart.

**IOTA-listan.** De officiella filerna från iota-world.org är för personligt icke-kommersiellt bruk, därför finns de inte i paketet och programmet hämtar dem inte själv. Hämta dem själv från sidan **Downloads** på iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…**): det behövs `groups.json` och `dxcc_matches_one_iota.json`. Lägg dem i mappen `dati` (**Elenco IOTA: apri la cartella dove metterlo…**, IOTA-lista: öppna mappen där den ska ligga) och läs in databaserna igen. Saknas de visas en gång, när en contest med IOTA-fält öppnas, en varning med åtgärden; programmet fungerar ändå, utan gruppnamn och utan kontroll av referenserna.

## 3. Huvudfönstret

Uppifrån och ned:

| Område | Innehåll |
|---|---|
| Menyrad | File, Modifica, Visualizza, Impostazioni, Aiuto (Arkiv, Redigera, Visa, Inställningar, Hjälp); till höger contestens namn, anropssignal och UTC-klocka; bredvid, när de behövs, den pågående pausen, tiderna på bandet och nedräkningen till tävlingens slut (kapitel 5) |
| Radioremsa | frekvens, trafiksättsknapp, RUN/S&P, TUNE, radions status; till höger de av contestens band som hör till denna plats |
| Panelområde | logg, mottagen text, QTC, check partial, poäng, kluster, karta |
| Inmatningsrad | anropssignal, utväxlingsfält, tre informationsrader och, när de behövs, varningarna och de QSO som är «Att slutföra»; till höger makrona F1–F12 i 3 rader × 4 kolumner |
| Statusfält | QSO, poäng, multiplikatorer, QTC, ODX, rate; poängsumma; slutsteg; till höger den sända texten och meddelandena |

### Radioremsa

- **Frekvens** i kHz, avläst från radion. Den blir röd, med texten «CAT borta», när radion inte längre svarar (kapitel 10). Bredvid kan «PTT inte släppt: kontrollera radion» visas i rött (kapitel 10). Med IC-9700 visas, om SUB är valt på radion, **ascolto 432,200 ⇄** (lyssning) på raden under: logg, nummer och rotor stannar på MAIN, och ett klick byter plats på dem. Med «?» på slutet vet programmet ännu inte vilken av de två mottagarna som har bytt band (kapitel 10).
- **Trafiksättsknapp**. Klick: nästa trafiksätt bland contestens; på HF kommer även RTTY med när contesten inte omfattar det (ett meddelande påminner om att QSO:na ger 0 poäng). Högerklick: alla trafiksätt (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). Ett trafiksätt som regelverket inte tillåter märks med «non previsto dal regolamento: QSO a 0 punti» (inte tillåtet enligt regelverket: QSO ger 0 poäng): de QSO:na ger inga multiplikatorer och stationen kan köras igen i rätt trafiksätt. Ett trafiksätt som inte är tillåtet bara på det aktuella bandet har «solo un avviso» (bara en varning) bredvid sig: QSO:t loggas ändå. FM och AM räknas som SSB.
- **RUN / S&P**. Klick: växlar mellan de två (även Alt+U). I RUN är knappen gul. På HF ändras det också av sig självt: F1 går till RUN, och när du vrider VFO:n bort från CQ-frekvensen blir det S&P. **Ctrl+Q** går tillbaka till CQ:ts frekvens och trafiksätt, i RUN (kapitel 5).
- **TUNE**: bärvåg för avstämning (kapitel 10). Under avstämningen byter knappen färg och räknar sekunderna.
- **− 28 WPM +** (bara i CW, bredvid TUNE): CW-hastigheten med musen, 1 WPM per klick eller med mushjulet; PgUp / PgDn med 2.
- **Stationspanel** (valfri): en rad under remsan, bara om det finns en rotor (kapitel 10, «Rotorer») eller en fjärradio med IP-TRX-CTRL.
- **Radions status**: radions namn och anslutningens status, split, RIT, keyer och CW-hastighet, rotorns azimut, eventuella RTTY-fel.
- **Contestens band** (till höger, högst 10), bland dem som hör till denna plats (kapitel 15). Det aktuella bandet är markerat; för den anropssignal du skriver är de andra banden färgade: multiplikator, ny, dubblett (överstruken). Klick på ett band: QSY till den senast använda frekvensen på det bandet i aktuellt trafiksätt, annars till en typisk frekvens.

### Statusfält

Till vänster: `QSO`, `Punti` (poäng), `Molt.` (multiplikatorer), `QTC`, `ODX` (VHF), `Rate` över de senaste 10 QSO:na; sedan poängsumman i stor stil, slutstegets status och, om den är på, brusreduceringen `NR 1,2 %` (använd CPU; klick = på/av). Med uppspelningen påslagen finns också **↺ 30 s** (kapitel 9). Till höger: texten från den senaste sändningen (`TX: …` eller `▶ F1 …` i telefoni) och programmets meddelanden, som försvinner efter 8 sekunder.

### Automatisk layout

Med **Visualizza › Disposizione pannelli…** (Visa › Panellayout…) inställt på «automatica» (automatisk, standard) beror layouten på fönstrets bredd, delad med storleken vald i Caratteri e dimensione (Typsnitt och storlek):

| Bredd | Layout |
|---|---|
| under 1200 px (kompakt) | till vänster bandmappen; sedan loggen, under den den mottagna texten i digitala trafiksätt; till höger flikar: Check, QTC, Punti, Mappa (Check, QTC, Poäng, Karta) |
| 1200–1700 px (medel) | till vänster bandmappen; logg, fast Check partial, flikar (Mappa, QTC, Punti) |
| över 1700 px (bred) | till vänster bandmappen; i mitten loggen med mottagen text och QTC sida vid sida under; till höger Check överst och flikar nederst (i VHF-contester med kartan: stor karta överst till höger, Check och Punti i flikar under) |

I VHF-contester är kartan valfri: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Visa › Karta i VHF-contester: ja/nej — ändra) (standard ja).

Mellan kolumnerna finns en avdelare som man drar med musen för att göra kolumnerna bredare eller smalare (band map, logg, check, poäng/karta); de valda bredderna behålls, för varje layout.

Panelen **Testo ricevuto** (Mottagen text) visas bara i digitala trafiksätt (RTTY, PSK, FT8, FT4) och i CW med avkodaren påslagen. Panelen **QTC** visas bara i contester med QTC (WAE). I contester med lokatorer är kartan lokatorkartan. Lokatorkartan flyttas genom att dra den med musen; mushjulet ändrar zoomen (punkten under musen står still); dubbelklick = centrerad på din lokator igen. Ett klick på en prick visar i 15 sekunder detaljerna om QSO:t: anropssignal, tid, band, mode, skickad och mottagen utväxling, km, poäng och bonus. I kartans titel: **Etichette** (Etiketter) (rutornas namn, när det finns plats) och **Confini** (Gränser) (kuster och landsgränser, även på zonkartorna); valen behålls. Valet **Stati USA** (USA-stater) visar de 50 delstaterna (Alaska och Hawaii i rutan längst ner): gröna är de körda (enligt den mottagna utväxlingen), med antalet längst ner.

**Poängrad.** Under radioraden, i stor stil: QSO, poäng, multiplikatorer (om contesten har sådana), QTC och rate. I radioraden, bredvid radions status: i VHF-contester **ODX** (anropssignal och km), med poängsumman till höger i raden; på HF **poängsumman**. I loggen visar sista kolumnen de nya multiplikatorerna och, i contester med bonus (IAC: ny ruta), bonusen som togs med det QSO:t (t.ex. «bonus +500 JN61»).

**Trafiksätt eller band som inte är tillåtet.** Om regelverket inte vill ha det trafiksätt du använder på det bandet visas en inramad rad under fälten med orsaken, till exempel «⚠ 2 m FM: …». Det är bara en varning: QSO:t loggas ändå. Där FM är tillåtet från 10 GHz och uppåt varnas det inte på de banden. Det stängs av i **Tasto Invio** (Enter-tangenten, kapitel 15).

**Tävlingens slut.** Under de sista 15 minuterna står det «Slut om 12 min» bredvid klockan, sedan «TÄVLINGEN SLUT». QSO som görs efteråt stannar i loggen med «(efter slutet)» och ger 0 poäng. Det händer bara där contestens datum och längd är säkra; starten rättas i de aktiva timmarna (Ctrl+O). Det stängs av i **Tasto Invio** (Enter-tangenten, kapitel 15).

**Loggrader.** Högerklick på en loggrad öppnar redigeringsfönstret för det QSO:t (OK sparar, Avbryt lämnar det som det var; poängen räknas om från början i båda fallen). Högerklick på den tomma delen av loggen öppnar en meny där du väljer hur många rader som syns (alla, senaste 5, 10, 15, 20), med alternativen för det markerade QSO:t; **Ctrl+högerklick** på en rad öppnar den för det QSO:t. Samma sak från **Visualizza › Righe del log: … — cambia** (Visa › Loggrader: … — ändra), som växlar i tur och ordning mellan valen. Med ett tal får loggen höjden av så många rader och resten av utrymmet går till den mottagna texten och vattenfallet.

### Anpassad layout i zoner

I **Visualizza › Disposizione pannelli…** kryssar du i **Personalizzata** (Anpassad) och väljer en zon för varje panel:

| Zon | Placering |
|---|---|
| Sinistra (Vänster) | kolumn till vänster |
| Centro (Mitten) | övre delen av mitten |
| Centro in basso (Mitten nederst) | nedre delen av mitten |
| Destra in alto (Höger överst) | kolumn till höger, överst |
| Destra in basso (Höger nederst) | kolumn till höger, nederst |
| Nascosto (Dold) | panelen syns inte |

| Panel | Standardzon |
|---|---|
| Log | Centro |
| Testo RTTY/CW (RTTY/CW-text) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (Poäng) | Destra in basso |
| Cluster (Kluster) | Sinistra |
| Mappa (Karta) | Destra in basso |

Flera paneler i samma zon blir flikar. En tom zon försvinner; utan mitten tar den sista kolumnen resten av utrymmet. Avdelarna mellan zonerna dras med musen och måtten sparas från start till start. **Ripristina le zone di serie** (Återställ standardzonerna) återställer tabellen ovan.

> ℹ Obs: Om du har satt QTC till «Nascosto» flyttar Ctrl+Z i WAE tillbaka den till dess standardzon.

### Typsnitt och storlek

**Visualizza › Caratteri e dimensione…** (Visa › Typsnitt och storlek…):

| Fält | Vad det gör |
|---|---|
| Interfaccia (Gränssnitt) | typsnitt för menyer, paneler, knappar och fönster. Standard Inter (medföljer, överstruken nolla); eller ett systemtypsnitt |
| Spaziatura fissa (Fast teckenbredd) | typsnitt för anropssignaler, utväxlingsfält, logg, mottagen text. Standard Roboto Mono (medföljer, överstruken nolla) |
| Dimensione (Storlek) | 80, 90, 100, 110, 125, 140, 160 %: förstorar eller förminskar hela fönstret, text inräknad |
| Anteprima (Förhandsvisning) | en provrad med typsnittet med fast teckenbredd |

Gränssnittets typsnitt gäller fullt ut från nästa start; storlek och fast teckenbredd direkt (vissa fält från nästa start).

**Per del av fönstret.** Under de allmänna rutorna finns en tabell med en rad för varje del av fönstret: Logg, Bandmap och cluster, Check partial, Mottagen text (RTTY/CW), Poäng, QTC, Karta och Inmatningsrad (anropssignal, utväxlingsfält och informationsraderna under; inte tangenterna F1–F12). För varje del väljer du **typsnitt** («come il resto» (som resten) = det allmänna) och **storlek** i punkter, räknat på delens huvudtext (till exempel anropssignalerna i check partial eller anropssignalfältet); «auto» = standardstorlek, angiven inom parentes. Resten av delen (titlar, rubriker, fält) växer eller krymper i proportion, även anropssignalerna som ritas i bandmap och kartans texter. Förhandsvisningen visar valet; **Ripristina** (Återställ) återställer en rad till «come il resto / auto», **Ripristina tutte le sezioni** (Återställ alla delar) återställer alla. Valen gäller direkt efter OK, utan omstart, och läggs till den allmänna Storleken (%).

**Tema** (menyn Visualizza › Tema, Visa › Tema) väljer ett av NBMODES-IC8TEM:s sex teman: **Chiaro** (Ljust), **Notte** (Natt), **Nero** (Svart), **Pastello azzurro** (Pastellblått), **Malva** (Malva) och **Scia meteorica** (Meteorspår) (Notte, Nero och Scia meteorica är mörka), eller, efter skiljelinjen, ett av YA-CONTEST:s tre egna teman, alla mörka och tänkta för långa pass: **Arancione** (Orange: varm brun bakgrund, kontroller i orange, varningar i guldgult), **Verde** (Grönt: mörkgrön konsol, multiplikatorer i andra serien i limegrönt) och **Rosso** (Rött: nästan svart bakgrund med röda accenter, lite blått ljus: lämpligt för natten). I de tre temana förblir statusfärgerna åtskilda: ny anropssignal i ljusblått (i Rosso i blekt guld), ny multiplikator i rött, dubblett i grått och överstruken. Pricken markerar temat som används; bytet gäller direkt, utan omstart, även för band map, kartor och dialogrutor, och sparas. Som standard är temat Notte; den som använde det gamla mörka temat får Notte, den som använde det ljusa får Chiaro.

### Panelerna

**Logg.** Kolumner: UTC, Banda, Modo, Nominativo (Band, Trafiksätt, Anropssignal; med «(dupe)» för dubbletter), Inviato (Sänt), sedan ett mottaget fält per kolumn med contestens etiketter, Pt (poäng) och Molt. (nya multiplikatorer; «×2», «×3» om QSO:t ger mer än en). I kolumnen Banda markerar «⚠» ett QSO som gjorts utan CAT; «(att komplettera)» ett QSO som sparats med ofullständig utväxling; «(efter slutet)» ett QSO som gjorts efter tävlingens slut och ger 0 poäng; «(lok. inte bekräftad)» en lokator som programmet har föreslagit och som aldrig har hörts. Dubbelklick på en rad: redigera QSO:t. Högerklick på en rad: samma sak. Del: tar bort det markerade QSO:t, efter en fråga. För övriga val, bland annat **Locatore confermato** (Lokator bekräftad) och **… è di…** (… är från…: rätt land, kapitel 5), Ctrl+högerklick på raden. Efter ett klick i loggen räcker det att skriva: bokstäver, siffror och Enter går tillbaka till anropssignalfältet.

**Check partial.** Fyra grupper: anropssignaler från MASTER.SCP/Master.dta som innehåller det du skriver (den identiska i färg), **N+1** (anropssignaler som skiljer sig med ett tecken, sorterade efter trafiksättets typiska fel), **Nel log** (I loggen: senaste QSO med liknande anropssignaler; i grått de på aktuellt band), **Call history / locatore** (Call history / lokator). Klick på en anropssignal: den hamnar i anropssignalfältet.

**Multiplikatorer per band och per mode** (**Visualizza › Moltiplicatori per banda e per modo…** (Visa › Multiplikatorer per band och per mode…) eller **Ctrl+M**): ett fönster med en tabell för varje typ av multiplikator (land, zon, IOTA, provins…); för varje körd värde en bock i kolumnerna för de band och moder (CW, SSB, DIG) där du redan har kört det, och längst ner summorna. Där multiplikatorn räknas per band **och** per mode står modernas bokstäver i bandets ruta: **C** = CW, **S** = SSB, **R** = RTTY (**D** = digitala, om contesten tillåter fler än en); fylld = klar, svag = saknas. Håll musen över så visas det i klartext. Bokstäverna finns även i ARI DX (C, S, R), där multiplikatorn dock bara räknas en gång per band. Det uppdateras av sig självt vid varje QSO; rutan **Cerca** (Sök) filtrerar (t.ex. DL, 14, EU-031). Under varje tabell finns en sammanfattning: hur många du har kört av hur många möjliga och listan över dem som saknas, när mängden är känd (provinser, amerikanska delstater, sektioner och contestens övriga listor; CQ-zoner 1–40 och ITU-zoner 1–90); i IOTA, med den officiella listan inläst, antalet per kontinent (EU, AF, AS, NA, OC, SA, AN). För multiplikatorer som räknas per band (till exempel powiat i SP DX RTTY, 380 förkortningar) finns också en rad per band, «20 m: lavorati 12 su 380, mancano 368» (körda 12 av 380, 368 saknas): ett klick öppnar den med listan över dem som saknas på det bandet. På kartan visar valet **Isole IOTA** (IOTA-öar) de körda grupperna i orange ovanpå alla grupper i listan.

**Andamento del rate** (Rateförlopp) (**Visualizza › Andamento del rate…** (Visa › Rateförlopp…) eller **Ctrl+R**): ett fönster som uppdateras av sig självt efter varje QSO (och var 30:e sekund, eftersom raten för de senaste minuterna ändras även utan nya QSO). Dubbletter räknas inte.

- Överst raterna i QSO/timme: **ultimi 10 QSO** (senaste 10 QSO) och **ultimi 100 QSO** (senaste 100 QSO) (som i statusfältet: antalet QSO delat med tiden från det äldsta av dem till nu), **ultimi 60 minuti** (senaste 60 minuterna), **ultimi 10 minuti** (senaste 10 minuterna), samt **migliori 60 minuti** (bästa 60 minuterna) och **migliori 10 minuti** (bästa 10 minuterna) i contesten med tiden då de slutade.
- Det övre diagrammet: QSO för varje UTC-timme, uppdelade per **band**, per **mode** eller i **run / S&P** (valet **Barre** (Staplar)). Fasta färger som går att skilja åt även för den som ser färger dåligt; över åtta band eller moder hamnar de sista i «övriga». När du för musen över en timme visas detaljerna: QSO, poäng, nya multiplikatorer, uppdelningen per band/mode, run och S&P, de ackumulerade värdena och, om den finns, den tidigare loggen vid samma timme.
- Diagrammet under, med samma tidsaxel: ackumulerade **QSO**, **QSO-poäng** eller **poäng** (valet **Cumulato** (Ackumulerat)). Den prickade linjen fortsätter till contestens slut med raten för de senaste 60 minuterna.
- **Confronta con** (Jämför med): en logg från samma contest (oftast förra årets) från loggmappen, eller **Altro file…** (Annan fil…); den visas streckad, inriktad efter timmar från starten, med ackumulerade QSO eller poäng. **Togli** (Ta bort) döljer den.
- Tabellerna **Per banda** (Per band) och **Per modo** (Per mode): QSO, poäng, nya multiplikatorer, andel av totalen och QSO under den senaste timmen.
- **Proiezione a fine contest** (Prognos vid contestens slut): start (hela timmen för första QSO) och slut (från regelverkets längd, om definitionen anger den), genomsnittlig och aktuell rate, hur många QSO vid slutet med aktuell och med genomsnittlig rate, och en uppskattad poäng med nuvarande multiplikatorer (i verkligheten växer de fortfarande: det är en försiktig uppskattning).
- **Obiettivo** (Mål): skriv ett antal QSO eller poäng; fönstret säger hur många som fattas och vilken rate som krävs till slutet, jämfört med den aktuella. Målet sparas.

**Poäng.** Tabell per band med QSO, poäng och en kolumn för varje typ av multiplikator, sedan summorna, poängsumman, formeln, (från 50 MHz och uppåt) kolumnerna **Media pt** (Snitt poäng) (poäng per QSO, med regelverkets beräkning) och **Media km** (Snitt km) (verkligt medelvärde av avståndet, utan multiplikatorer eller bonuspoäng), dubbletterna, raten över de senaste 10 och 100 QSO:na och tiden.

**Bandmap och kluster.** Spottar på aktuellt band (som standard från de senaste 30 minuterna), på en klickbar frekvenslinjal (kapitel 11).

**Karta.** Tre vyer, från panelens rullgardinsmeny: **Locatori (VHF)** (Lokatorer), **Zone CQ** (CQ-zoner), **Zone ITU** (ITU-zoner). Startvyn beror på contesten.

- Lokatorer: körda rutor i grönt, cirklar på 250, 500, 750 och 1000 km, en linje för varje QSO (den längsta, ODX, i gult), rotorns sektor, den sökta stationen som en liten lila fyrkant, ODX utskrivet nederst. Din lokator måste finnas i Stazione (Station).
- Zoner: världskarta med de körda zonerna i grönt och zonen för den aktuella anropssignalen i gult; nederst «zone lavorate: n/40» (körda zoner: n/40, eller n/90).

## 4. Öppna en contest och Cabrillo-huvud

### Ny contest

**File › Nuovo contest…** (Arkiv › Ny contest…) öppnar listan över contester. Skriv en del av namnet eller Cabrillo-koden i fältet **Cerca** (Sök). Det är en tabell med en rad per contest: **Data** (Datum: nästa gång den körs), **Contest**, **Cabrillo / titolo EDI** (Cabrillo / EDI-titel: namnet som står i loggfilen), **Modi** (Trafiksätt), **Bande** (Band), **Ore** (Timmar). Ett klick på en kolumnrubrik sorterar, ett till klick vänder ordningen; som standard är ordningen efter datum, från i dag och framåt, och ditt val behålls. Ett datum med vanlig stil är det publicerade; **≈** betyder beräknat från contestens regel (t.ex. «andra hela helgen i mars») och ska bekräftas; kursivt står de contester där bara månaden är känd («giorno da fissare» – dag ej fastställd) och, längst ner, de där man bara känner till en tidigare upplaga. Håller du musen stilla över en rad visas regelverkets text. Till höger väljer man omfång (**Tutti** (Alla), **HF**, **VHF / UHF / SHF**) och datum (**Tutte le date** (Alla datum), **Solo date accertate** (Bara bekräftade datum), **Prossimi 30 giorni** (Närmaste 30 dagarna)). Contester som är reserverade för stationer i ett annat land, eller där man inte får poäng från ditt land, visas **i grått** med orsaken bredvid namnet (t.ex. «in classifica solo stazioni in Germania» – i resultatlistan bara stationer i Tyskland, «da fuori W/VE non si fanno punti» – utanför W/VE får man inga poäng); landet tas från anropssignalen i **Stazione** (Station). De går fortfarande att välja.

Vid start öppnar programmet den senaste contesten och den senaste loggen igen. Om en contest öppnas utan angiven logg blir filen `CODICE_AAAA.yalog`. Om den loggen inte hittas (USB-minne, nätverksdisk eller moln som inte är klara än) stannar programmet och frågar: **Riprova** (Försök igen), **Scegli il log** (Välj logg) eller **Comincia un log nuovo** (Börja en ny logg). Om du börjar en ny logg glöms den tidigare inte bort: när den dyker upp igen föreslår programmet den.

**Contester i etapper eller på flera kvällar.** Om den öppna loggens etapp är slut vid start och en annan etapp av samma contest pågår, eller börjar inom 6 timmar, öppnar programmet självt en ny logg med samma uppgifter och talar om det. Den tidigare loggen är orörd: du hittar den i **File › Apri log…** (Arkiv › Öppna logg…). Det händer inte med en logg som du själv har öppnat under de senaste 24 timmarna; i multioperatör, eller om datumen inte är säkra, kommer bara ett meddelande. Det stängs av i **Dati e categoria** (Uppgifter och klass), punkten **Contest a tappe** (Contest i etapper).

**Grunduppgifterna innan du börjar.** När contesten är vald med **Avanti** (Nästa) eller dubbelklick öppnas formuläret med de uppgifter som ska in i Cabrillo eller EDI: anropssignal, lokator, zoner, effekt, antenn, adress, de som denna contest använder i utväxlingen (provins, sektion, IOTA, medlemsnummer), band och trafiksätt, namn, e-post, klubb, operatörer, klass eller EDI-sektion. Värdena du senast använde i den contesten är redan ifyllda, eller annars de allmänna; **Rimetti i dati di Impostazioni › Stazione** (Återställ uppgifterna från Inställningar › Station) går tillbaka till de senare. Ändrar du anropssignalen (t.ex. EA8/IC8XYZ) räknas zonerna om. Namnet på filen som kommer att skapas står under lokatorn. **Apri il contest** (Öppna contesten) skapar loggen; med **Annulla** (Avbryt) förblir den föregående öppen. Direkt efteråt öppnas **Controlla i messaggi** (Kontrollera meddelandena, kapitel 6).

**File › Apri log…** (Arkiv › Öppna logg…) öppnar en befintlig `.yalog`-logg: contest, anropssignal, lokator och klass blir åter de som den gjordes med, eftersom de står i loggen.

När du öppnar en contest:

- om det aktuella trafiksättet inte finns bland contestens byts det till contestens första trafiksätt;
- om bandet inte hör till contesten byts det till ett av contestens band;
- utväxlingsfälten och loggens kolumner följer regelverket;
- huvuddata och klass blir åter de som sparats för den contesten.

### Loggfilen

`.yalog`-loggen är en textfil som bara läggs till: varje inmatning, ändring, borttagning och QTC är en rad som skrivs direkt till disk. Den heter `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog` (contest, anropssignal, lokator, datum, tid), till exempel `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` («/» blir «-»): två loggar från samma contest, en hemifrån och en portabelt, går att skilja på namnet. Rättar du anropssignal eller lokator medan loggen är öppen ändras även filnamnet (inte vid multioperatör). På första raden står loggens grunduppgifter. Loggar gjorda med tidigare versioner behåller sitt namn och får uppgifterna första gången du öppnar dem. Om datorn stängs av förlorar du högst det pågående QSO:t; en rad som blivit halvfärdig efter en krasch hoppas över vid omläsning. **File › Apri cartella dei log** (Arkiv › Öppna loggmappen) öppnar mappen.

**Samma logg öppen två gånger.** Om loggen redan är öppen i en annan kopia av YA-CONTEST, på den här datorn eller på en annan i nätverket, öppnas den här **skrivskyddad**, med en röd remsa högst upp: du kan titta på den och exportera den, men inte logga, rätta eller ta bort. Så upprepas inga löpnummer. För att skriva härifrån stänger du den andra kopian och trycker på **Rileggi il log** (Läs om loggen) i remsan. Inställningar som ändras från en skrivskyddad kopia sparas inte heller. Med två kopior öppna på olika loggar sparar var och en bara det du har ändrat där.

**Logg gjord med en nyare version.** Från 1.0 står det i varje logg vilken version av YA-CONTEST den är gjord med. Om du öppnar en logg från en nyare version, till exempel på en andra dator som inte är uppdaterad, gör programmet först en kopia bredvid loggen, `…_versione-1-2-0.copia-data-ora.yalog`, och säger det sedan i en gul remsa högst upp med kopians sökväg. Du kan köra direkt: uppgifter som den här versionen inte känner till syns inte, men de stannar i loggen även när du rättar ett QSO eller ett QTC. Det blir bara en kopia för varje logg och version. Om kopian misslyckas säger remsan varför, och loggen öppnas ändå. Meddelandet visas bara när loggens format verkligen har ändrats, inte vid varje version; det tas bort i **Impostazioni › Rete › Backup** (Inställningar › Nätverk › Säkerhetskopia), rutan **Log di una versione più nuova** (Loggar från en nyare version), men kopian görs i alla fall.

### Uppgifter och klass för denna contest

**Impostazioni › Dati e categoria di questo contest…** (Inställningar › Uppgifter och klass för denna contest…) innehåller huvudet för Cabrillo, EDI och onlinepoäng. Överst, **Stazione in questo contest** (Station i denna contest): anropssignal och lokator som bara används i denna contest (som standard de allmänna från **Impostazioni › Stazione** (Inställningar › Station); till exempel en specialsignal eller en portabel lokator). I radioraden, före frekvensen, visas anropssignal och lokator för den öppna contesten. Det är samma uppgifter som i formuläret som öppnas före en ny contest, och de **hör till den öppna loggen**: att ändra dem påverkar inte de andra loggarna. De som är lika med de allmänna följer **Impostazioni › Stazione** om du ändrar dem där.

Om effekten överskrider gränsen för den valda klassen säger fönstret det: «⚠ 1000 W överskrider gränsen för klassen LOW (100 W): rätta klassen eller effekten om det är fel.» Det är bara en varning. Om du ändrar effekt, zon eller provins när det redan finns QSO säger en annan varning hur många som fortfarande har den tidigare utväxlingen: loggen ändras inte av sig själv.

| Fält | Vad det gör |
|---|---|
| Nome, Email, Club (Namn, e-post, klubb) | loggens huvud |
| Operatori (multi-op) (Operatörer) | operatörernas anropssignaler |
| Operatore (Operatör) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (Assistans) | NON-ASSISTED, ASSISTED (om du använder kluster, RBN eller skimmer) |
| Banda (Band) | ALL eller ett enda band (även VHF/UHF/SHF, t.ex. 20M, 2M, 432) |
| Potenza (Effekt) | HIGH, LOW, QRP (gränserna står i regelverket) |
| Modo (Trafiksätt) | MIXED, CW, SSB, RTTY, DIGI, FM; i contester med ett enda trafiksätt gäller ändå contestens |
| Trasmettitori (Sändare) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (Station) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (Tid) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (bara om regelverket har dem) |
| Progressivo (Löpnummer) | går bara att läsa: löpande, eller från 001 på varje band, beroende på contest och klass |
| Controllo della categoria (Klasskontroll) | **Prima dell'invio controlla i QSO fuori dalla categoria** (Kontrollera QSO utanför klassen före insändningen): på som standard, gäller alla contester. Påslaget är den uppgivna poängen i Cabrillo den för din klass; avstängt den för hela loggen (kapitel 14) |
| Promemoria d'invio (Påminnelse om insändning) | **All'avvio ricordami i log ancora da mandare** (Påminn mig vid start om loggar som ska skickas in): på som standard, gäller alla contester (kapitel 14) |
| Contest a tappe (Contest i etapper) | **All'avvio apri un log nuovo se ne comincia un'altra** (Öppna en ny logg vid start om en ny etapp börjar): på som standard, gäller alla contester i etapper eller på flera kvällar |

Klassen används också vid multioperatör för att välja sändningsreglerna (kapitel 12). Med overlayn **CLASSIC** (CQ WW och CQ WPX) räknar programmet själv även ut Classic-poängen, bredvid den vanliga (kapitel 5, *Aktiva timmar och pauser*); utan ordet CLASSIC i klassen räknas den inte. Cabrillo innehåller den klass du valt. I IOTA behålls ordet DXPEDITION om det redan är sparat.

**Stationslogg.** **File › Log di stazione** (Arkiv › Stationslogg) öppnar vardagsloggen, utanför contesterna: en enda fil, `STATION_log.yalog`, som aldrig tar slut. Den har varken poäng, multiplikatorer eller dubbletter. Du matar in anropssignal, rapporter, namn, QTH och anteckningar; under fälten står det «Mai collegato» (Aldrig kört) eller hur många gånger och när du redan har kört den stationen.

**File › Copia questo contest nel log di stazione** (Arkiv › Kopiera denna contest till stationsloggen) lägger till den öppna contestens QSO och hoppar över dem som redan finns där.

## 5. Mata in QSO

### Anropssignalfältet och utväxlingen

Skriv anropssignalen: allt blir automatiskt versaler. Från 3 tecken visas tre rader under fälten:

1. land, kontinent, CQ-zon, avstånd i km och azimut;
2. **DOPPIO su questa banda** (DUBBLETT på detta band, grått), eller **Nuovo moltiplicatore: …** (Ny multiplikator: …), eller **Nuovo · n punti** (Ny · n poäng). Anropssignalen färgas som i N1MM: **grönt** om den är värd minst två olika multiplikatorer (t.ex. CQ-zon och land), **rött** om den är värd en, överstruken om den är en dubblett;
3. med QRZ.com aktivt: namn, ort, lokator, QSL-manager och LoTW (kapitel 13).

Utväxlingsfälten ändras efter contesten och, om regelverket föreskriver det, efter anropssignalen (t.ex. W/VE eller DX). I inmatningsraden kommer efter anropssignalen först det du skickar: **RST tx** (kan ändras, till exempel i ett blandat CW/SSB-QSO) och i fetstil **numret** och övriga skickade uppgifter när contesten kräver dem; sedan det du tar emot (**RST rx**, nummer, lokator, multiplikator). RST-fältet fylls i automatiskt med 599 (59 i telefoni) och följer bytet av mode: när man går från CW till SSB blir 599 till 59 och tvärtom (en rapport du själv har skrivit, annan än 59/599, ligger kvar). Programmet föreslår den redan kända utväxlingen, i den här ordningen: **loggen för denna contest** (det senaste QSO:t med stationen), **call history**, och för CQ- och ITU-zonerna **cty.dat**. Om du rättar zonen behålls din. För den som rör sig (/M, /MM, /AM, /R) föreslås inte positionen på nytt från loggen. I IARU HF skickar föreningarnas stationer sin förkortning (DARC, R1…): fältet godtar den i stället för ITU-zonen, och för DA0HQ och liknande föreslås ingen zon. Ett värde som programmet föreslår (logg, call history, zon, IOTA, lokator) är **grått och kursivt** tills du bekräftar det med blanksteg, Tab eller Enter i fältet eller skriver om det: så skiljer du det du hört från det programmet väntar sig. Loggningen stoppas inte; om du ändrar anropssignalen uppdateras eller tas ett obekräftat värde bort.

**Flytta mellan fälten.** Mellanslag eller Tab: nästa fält, genom alla: anropssignal, RST tx, RST rx, nummer, lokator. Shift+Tab: föregående fält. I de två rapporterna är den andra siffran redan markerad: med `2` blir 59 till 52. Om du hellre går direkt till numret slår du i **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Inställningar › Radio, keyer och ljud… › Enter-tangenten) på **Con Spazio: Salta i rapporti già scritti** (Med mellanslag: Hoppa över redan ifyllda rapporter); Tab går alltid genom alla fält.

**Ändra rapporten.** Från vilket fält som helst går **Alt+V** till den mottagna rapporten och **Alt+Shift+V** till den sända, med den andra siffran redan markerad; Enter, mellanslag eller Tab tar dig tillbaka dit du var. Sist i rapporten kan du skriva **s** (scatter), **a** (aurora) eller **m** (multipath): `59s`.

**Byta station.** Om du väljer en annan station (en spot, en anropssignal i den mottagna texten eller i check partial) rensas raden och börjar om; om du bara rättar anropssignalen behålls den redan skrivna utväxlingen. Ett komplett QSO som ännu inte är loggat går inte förlorat med ett klick: första gången visas «⚠ QSO med … komplett men inte loggat», och bara om du upprepar samma kommando inom 5 sekunder går du vidare.

**Förkortade siffror.** Med **Numeri abbreviati** (Förkortade siffror) påslaget (standard, kapitel 15) kan du i löpnumret skriva N = 9, T eller O = 0, A = 1: «1TN» blir 109 medan du skriver. Loggen sparar siffrorna.

### Fri inmatning: hela QSO:t på en rad

Om du föredrar att skriva allt på en rad, som i TACLog, slår du på **Scrittura libera** (Fri inmatning) i **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Inställningar › Radio, keyer och ljud… › Enter-tangenten; av som standard). I anropssignalfältet skriver du delarna i valfri ordning, åtskilda av ett mellanslag: `IK1ABC JN45OM 59R 014`. Under står det var varje del hamnar: i orange de tveksamma, i rött de som inte förstods.

- **Mellanslag** skiljer delarna åt; **Tab** lägger dem i fälten och går dit; **Enter** lägger varje del i sitt fält och QSO:t fortsätter som vanligt.
- En del som inte förstods stannar på raden och QSO:t loggas inte, inte ens med Ctrl+Enter. För att rätta skriver du om delen.
- Om en del är tveksam krävs ett andra Enter för att logga.

| Skriv | Betyder |
|---|---|
| `59R` | mottagen rapport 59 |
| `59SR`, `59AR`, `59MR` | mottagen rapport, via scatter, aurora eller multipath |
| `59SS`, `59AS`, `59MS` | sänd rapport, via scatter, aurora eller multipath |
| `59S` | mottagen rapport, via scatter; under 5 GHz är den tveksam, eftersom den kan betyda «sänd» |
| `45` | numret; om det är rapporten skriver du `45R` |

### Enter: ESM eller CT/QARTest-stil

Det väljs i **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Inställningar › Radio, keyer och ljud… › Enter-tangenten). Standard är ESM.

För att slå på och av det medan du kör finns knappen **ESM** bredvid RUN: grön = på. Med ESM på har de F-knappar som sänds vid nästa Enter en ram. Det fungerar i CW, RTTY och telefoni.

**Från RUN till S&P av sig självt** (bara HF; stängs av med **Run/S&P automatico** (Automatisk Run/S&P), kapitel 15). F1 går till RUN och minns CQ-frekvensen, en per band. Om du vrider VFO:n mer än 300 Hz i CW och RTTY, eller 1 kHz i telefoni, blir det S&P; split räknas inte. **Ctrl+Q**, eller ett klick på märket **CQ** i band map, går tillbaka till CQ:ts frekvens och trafiksätt, i RUN. Om du byter själv, med knappen eller med Alt+U, bestämmer du tills du trycker på F1 igen. Om frekvensen ändras stoppas det automatiska CQ:t.

**ESM (som N1MM)**, i RUN:

| Situation | Enter gör |
|---|---|
| anropssignalfältet tomt | F1 (CQ) |
| dubblett | som de andra: ofta har den som ropar igen dig inte i sin logg. Med **Lavora i doppi in RUN** (Kör dubbletter i RUN) avstängt (kapitel 15): tangenten med «QSO B4» (som standard F7) |
| ofullständig utväxling | F5 + F2 (hans anropssignal och utväxling) och fokus på nästa fält |
| du har redan svarat den anropssignalen och markören står på den ännu tomma utväxlingen | F8 (AGN): ber om repetition |
| som ovan, men i en contest med lokator saknas bara lokatorn, eller bara numret | «LOC?», eller tangenten som har «NR?» i texten eller på etiketten (som standard F9): frågar bara efter det som saknas |
| fullständig utväxling | F3 (TU) och loggar QSO:t |
| komplett utväxling, men du har rättat anropssignalen efter svaret | F5 + F3 (rätt anropssignal och TU) och loggar QSO:t |
| du har skrivit en annan station ovanpå den tidigare | F5 + F2 till den nya stationen; den förstas utväxling raderas |

I S&P:

| Situation | Enter gör |
|---|---|
| anropssignalfältet tomt | ingenting |
| markören på anropssignalen | F4 (min anropssignal), varje gång du trycker; markören stannar där |
| markören i utväxlingen, ännu ofullständig | F4 (min anropssignal) |
| markören i utväxlingen, fullständig (även om den bara är föreslagen) | F2 (utväxling) och loggar |
| Ctrl+Enter med fullständig utväxling | F2 (utväxling) och loggar, från vilket fält som helst |

När stationen svarar dig går du till utväxlingen med mellanslag eller Tab. Efter ett svar går det alltså vidare bara om du själv bestämmer det, och en utväxling som programmet har föreslagit loggar ingenting på egen hand.

**VFO:n vriden i S&P** (bara HF). Om du flyttar dig från en station som är skriven men ännu inte anropad tas anropssignalen bort ur fältet, så att du inte loggar en station på en annans frekvens. Den blir kvar i band map, där den var, med den svaga markeringen «inte anropad». Om du redan har skrivit utväxlingen rörs ingenting. Det stängs av med **Cambio di stazione in S&P** (Byte av station i S&P, kapitel 15).

**När QSO:t hamnar i loggen.** QSO:t loggas när meddelandet som avslutar det verkligen går iväg. Om det inte går iväg (radion eller porten frånkopplad, PTT inte klar, sändning inte tillåten, Esc innan den börjar) förblir fälten ifyllda och du läser «⚠ … inte loggat, meddelandet gick inte iväg»: tryck på Enter igen, eller på **Ctrl+Enter** för att logga ändå. Med Esc när meddelandet redan är i luften finns QSO:t i loggen, och programmet säger det. Om det inte finns något att sända loggas det direkt.

I telefoni är F5 + F2 två röstmeddelanden efter varandra, med PTT nedtryckt.

**LOC? och NR?** Om meddelandet i telefoni saknar WAV-fil, eller om ingen tangent heter «NR?», sänds ingenting och ett meddelande säger åt dig att fråga med rösten: «Numret saknas: fråga med rösten». För att programmet ska fråga väljer du en WAV-fil och skriver `NR?` på dess etikett. I CW och RTTY sänds AGN om meddelandet «LOC?» är tomt eller om ingen tangent har «NR?». För att alltid få AGN stänger du av **Manca un pezzo** (En del saknas, kapitel 15).

**CT/QARTest-stil**: Enter loggar QSO:t när utväxlingen är fullständig; Ins = hans anropssignal och utväxling; + (även på det numeriska tangentbordet) = F3 (TU) och logga. Om ett fält saknas: «⚠ … saknas: QSO:t loggades inte».

Tangenten **Ins** sänder «hans anropssignal + utväxling» även i ESM-läge.

**«NR?» efter loggningen.** Med tomt anropssignalfält upprepar F2, Ins och de andra meddelandena med löpnummer utväxlingen från det senaste QSO du har loggat, med dess nummer (inte F1 och F3). I telefoni visar fältet längst ned numret som ska upprepas med rösten: «Upprepar 123 till …».

### Väntande anropssignaler (Alt+A)

Du är i RUN och två ropar på dig: skriv den första anropssignalen och tryck på **Alt+A** (eller **Modifica › Metti in attesa il nominativo scritto** (Redigera › Sätt den skrivna anropssignalen i vänteläge)). Anropssignalen hamnar på raden «Väntar», fältet blir fritt och du kör den andra. När QSO:t är loggat går den första väntande **av sig själv till fältet**: ingenting sänds, du svarar själv med Enter. Det gäller i CW, SSB och RTTY; i CW och RTTY går det också med **Ctrl + klick** på anropssignalen i den mottagna texten.

- **Klick** på en väntande anropssignal: till fältet nu; **högerklick**: tas bort. Färgerna är desamma som i band map.
- Redan körda stationer tas med, med ett meddelande; med **Lavora i doppi in RUN** (Kör dubbletter i RUN) avstängt (kapitel 15) tas de inte med.
- Om du redan har skrivit den stationens utväxling stannar anropssignalen i fältet.
- Raden töms om du byter trafiksätt, om du flyttar dig mer än 1 kHz eller om du går till S&P.

**Ett enda meddelande.** I RTTY, när någon väntar, skickar det Enter som avslutar QSO:t i stället för F3 ett enda meddelande som också anropar nästa: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. I CW händer det bara om du slår på **Nominativi in attesa in CW** (Väntande anropssignaler i CW, kapitel 15): `DL1ABC TU NOW OK2XYZ 5NN 124`. I telefoni aldrig.

**Halvfärdiga QSO på VHF.** Från 50 MHz och uppåt: om du redan har svarat en station eller uppfattat något och signalen försvinner lägger **Alt+A** den bland de QSO som är **Da finire** (Att slutföra), under fälten. I S&P hamnar den alltid där. Numret blir ledigt igen: om stationen ropar på nytt får den ett nytt.

- **Klick** på en anropssignal: frekvens, trafiksätt och det du hade uppfattat kommer tillbaka på sin plats, även de delar som programmet inte hade förstått.
- **Högerklick**: **Gira l'antenna a …°** (Vrid antennen till …°), i den dåvarande riktningen, eller **Togli dall'elenco** (Ta bort ur listan). Antennen vrids bara härifrån.
- Sex av dem visas; övriga finns i **altri … ▾** (… till ▾).
- Listan finns kvar även om du stänger programmet. Stationen försvinner ur den när du loggar QSO:t på det bandet, även med rättad anropssignal; om du ångrar den loggningen kommer den tillbaka i listan, så länge loggen är öppen. I grupp i IAC ser var och en sina egna.

### Kontroller innan loggning

Innan loggning kontrollerar programmet fälten:

| Fält | Kontroll |
|---|---|
| Locatore (Lokator) | 6 tecken (eller 8; 4 där regelverket tillåter det), giltig |
| Ruta med 4 tecken | om contesten vill ha rutan, giltig (t.ex. JN61); om den vill ha 6 tecken loggas QSO:t bara med Ctrl+Enter och ger 0 poäng tills du kompletterar det. På 50 MHz räcker 4 för den som är utanför Region 1 |
| Progressivo (Löpnummer) | bara siffror, högst 5 |
| Zona CQ (CQ-zon) | 1–40 |
| ITU-zon | 1–90 (i IARU HF även en förenings förkortning) |
| Fält med lista | värdet finns i listan över tillåtna värden (provinser, delstater, sektioner…) |

I UBA-contesterna (UBA DX, PSK63, Spring, ON Contest) blockerar en **UBA-sektion som inte finns i listan** inte: QSO:t registreras som det är skrivet och under fälten visas «⚠ sezione … non in elenco — accettata come scritta» (sektion … finns inte i listan – godtagen som skriven); QSO:t hamnar också bland QSO:na att granska (File › Verifica del regolamento). «XXX» (icke-medlemmar) finns i listan: ingen varning, men i UBA DX räknas den inte som multiplikator. Belgiska specialsignaler (OR, OS, OQ, OP0…) räknas som eget prefix, beräknat som i WPX (OR50UBA → OR50, OS0S → OS0).

Detsamma gäller för delstater, provinser och sektioner i ARRL-contesterna (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day och i QSO-partyn: en förkortning utanför listan loggas som den är skriven, med varningen, men **ger ingen multiplikator** förrän du rättar den. Förkortningar som anger samma plats räknas som en enda: PQ och QC, PEI och PE, NWT och NT, och nästan överallt NL och NF.

Om ett fält inte stämmer loggas inte QSO:t: meddelandet säger vad som är fel och fokus går till fältet. **Ctrl+Enter** loggar ändå.

Om **utväxlingen är ofullständig** öppnas med Ctrl+Enter fönstret «QSO incompleto» (Ofullständigt QSO): det säger vad som saknas och att QSO:t så ger 0 poäng. **Salvalo lo stesso (S)** (Spara det ändå (S)) lägger det i loggen med «(att komplettera)», **Non salvarlo (N)** (Spara det inte (N)) låter det vara, Esc går tillbaka till fälten. I **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Inställningar › Radio, keyer och ljud… › Ofullständigt QSO) kan du välja **Salva e consuma il numero** (Spara och förbruka numret): det sparas direkt, utan frågor. I inget av fallen sänds något. Ett QSO att komplettera gör inte det giltiga som görs efteråt till dubblett; när du kompletterar det får det tillbaka sina poäng.

**Tveksam anropssignal.** Om anropssignalen inte finns i databaserna och det finns en liknande visas «… finns inte i databasen; kanske …» under fälten så snart du slutar skriva (eller lämnar fältet). Det är bara en varning: den stoppar inte Enter.

**Okänt land och portabla.** Under fälten kan också «okänt land: kontrollera anropssignalen» visas, när cty.dat inte känner igen den, och «redan körd som IK1ABC kl. 12:34», när stationen redan finns i loggen med eller utan /P, /QRP, /M eller /A. De stängs av i **Tasto Invio** (Enter-tangenten, kapitel 15).

Sedan finns de **mjuka varningarna**, som kräver ett andra Enter:

- lokator som skiljer sig från den kända för den anropssignalen (utanför VHF-contester; för VHF se nedan);
- löpnummer mycket högre än de mottagna under de senaste två timmarna (minst 10 QSO behövs);
- frekvens utanför alla band («… kHz ligger utanför alla band: i loggen skulle det hamna på …»).
- omöjlig rapport (t.ex. 95);
- anropssignal som blivit halvfärdig (t.ex. «IK8?»);

- IOTA: referens som inte finns i listan, som hör till ett annat DXCC-land än anropssignalen, eller som skiljer sig från den som gäller för anropssignalen (från loggen, call history, en klusterspot eller landet).

Vid första Enter visas varningen (i gult, med «Invio di nuovo per registrare», Enter igen för att logga); vid andra Enter loggas QSO:t.

**VHF-contester: lokator att bekräfta.** I contester med utväxling av lokator (från 50 MHz och uppåt) visas, om den mottagna lokatorn inte stämmer med den från föregående QSO med samma station i den här loggen, från call history eller från databaserna (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), en liten fråga före registreringen, till exempel «JN61FW atteso (call history): registro JN61FX?» (JN61FW väntad (call history): registrera JN61FX?). **Enter** = Ja, QSO:t registreras med den skrivna lokatorn; **Esc** = Nej, du går tillbaka till lokatorfältet för att rätta den. Om stationen är känd i flera rutor och den skrivna lokatorn är en av dem frågas ingenting. Ovanliga avstånd flaggas inte under trafiken, bara i regelkontrollen.

**Lokator och land.** Om det i den rutan inte finns några kända stationer från det landet visas till exempel «JN41: här finns inga kända stationer med prefixet DL» under fälten. Det stoppar inte Enter; i contester via månen visas det inte.

**Lokator som aldrig hörts.** Om du loggar med lokatorn ännu i grått, alltså föreslagen av programmet, förblir QSO:t märkt «(lok. inte bekräftad)». För att bekräfta den går du genom fältet med mellanslag, Tab eller Enter innan du loggar; efteråt använder du **Locatore confermato** (Lokator bekräftad; Ctrl+högerklick på QSO:t) eller tar bort markeringen i **Modifica QSO** (Redigera QSO). Markeringen stannar i din logg: den följer inte med i filerna som ska skickas in.

### IOTA: grupp och multiplikator i det andra moden

I contester med IOTA-fält (RSGB IOTA):

- när fältet har en referens visas på första raden under fälten **riferimento · nome del gruppo** (referens · gruppens namn) (t.ex. «EU-017 · Eolie (Aeolian) Islands»); IOTA-listan behövs i mappen `dati` (kapitel 2);
- när anropssignalen är skriven fylls det tomma IOTA-fältet i av sig självt med den förväntade referensen: först den från contestloggen, sedan call history, sedan den senaste klusterspoten med referensen i kommentaren, till sist DXCC-landet om det motsvarar en enda IOTA-grupp (t.ex. G = EU-005). Om du rättar den gäller din;
- i gult varningarna: referens som inte finns, som hör till ett annat DXCC-land, som skiljer sig från den förväntade;
- i contester där samma multiplikator räknas per band **och per mode** (IOTA: CW och SSB) visas, om referensen är körd i ett mode men inte i det andra, till exempel «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 körd i CW på 20 m, saknas i SSB): det är dags att be om QSY till telefoni, eller att komma ihåg det när stationen går över till SSB.

### Kommandon i anropssignalfältet

Skriv och tryck Enter:

| Skriv | Vad som händer |
|---|---|
| en frekvens i kHz (t.ex. `14025.3`) | QSY till den frekvensen |
| en frekvens under 1000 (t.ex. `025.3`) | QSY inom samma band: aktuella MHz behålls |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | byte av trafiksätt |

### Dubbletter, multiplikatorer och poäng

Poängen räknas om automatiskt vid varje QSO, ändring eller borttagning. Dubbletter blir kvar i loggen med «(dupe)» och ger noll.

**/MM-stationer i CQ WW (CW, SSB och RTTY).** Maritima mobilstationer har inget land: de räknas bara som zonmultiplikator, aldrig som land, utan varningar. Zonen är den du tar emot (zonen för hemmasignalen föreslås inte och jämförs inte med cty.dat); poängen räknas från zonens kontinent (I2XYZ/MM i zon 15 ger 1 poäng för en italienare, inte noll som samma land). Zoner som ligger på två kontinenter (20, 28, 40) och en /MM utan zon räknas som annan kontinent. I WPX ändrar /MM inte prefixet. Det sända löpnumret är det högsta redan sända + 1, så efter en borttagning upprepas det inte. Om det är löpande eller börjar på 001 på varje band avgör contestens regler (IARU R1 VHF/UHF/µW och nästan alla VHF-contester med km: per band; Field Day di Ferragosto: löpande). I vissa contester beror det på **klassen**: i CQ WPX multi-two och multi-multi, i ARI DX och Russian DX multi-multi, i OK-OM DX multi-two och i Trans-Tasman multi-multi börjar det om från 001 på varje band, i övriga klasser är det löpande. Valet syns i **Impostazioni › Dati e categoria di questo contest** (Inställningar › Uppgifter och klass för denna contest), raden «Progressivo» (löpnummer).

### Rätta loggen

| Åtgärd | Hur |
|---|---|
| Redigera ett QSO | dubbelklick på raden, eller **Modifica › Modifica QSO selezionato (o l'ultimo)** (Redigera › Redigera markerat QSO (eller det senaste)) |
| Ta bort ett QSO | Del på raden, eller **Modifica › Cancella QSO selezionato** (Redigera › Ta bort markerat QSO); programmet ber om bekräftelse |
| Ångra den senaste ändringen | **Ctrl+Shift+Z**, eller **Modifica › Annulla ultima modifica al log** (Redigera › Ångra senaste ändringen i loggen) |
| Rensa inmatningsraden | **Alt+W** |
| Ge en anropssignal rätt land | Ctrl+högerklick på QSO:t i loggen, **… è di…** (… är från…) |

**Före borttagningen** säger ett fönster vilket QSO det gäller och vad du förlorar (multiplikatorer och poäng): **Cancella (C)** (Ta bort (C)), **Non contare, X-QSO (N)** (Räkna inte, X-QSO (N)), **Annulla (A)** (Avbryt (A)). Enter och Esc avbryter. Frågan stängs av i **Modifica › Chiedi prima di cancellare** (Redigera › Fråga före borttagning).

Fönstret **Modifica QSO** (Redigera QSO):

| Fält | Vad det gör |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (UTC-tid) | QSO:ts tidpunkt |
| Frequenza (Frekvens) | i kHz (14025.0) eller i MHz (14.025); bandet räknas om utifrån frekvensen |
| Modo (Trafiksätt) | QSO:ts trafiksätt; när du går från CW till SSB blir standardrapporterna 599 till 59, och tvärtom, även i den sända utväxlingen |
| Nominativo (Anropssignal) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Mottaget: RST, Mottaget: Lokator, …) | en ruta för varje del av contestens utväxling (som ADIF:s separata fält: RST_RCVD, SRX, GRIDSQUARE…); har QSO:t fler värden visas **Ricevuto: altro** (Mottaget: övrigt) |
| RST inviato (Skickad RST) | ändrar du den utan att röra den skickade utväxlingen uppdateras även utväxlingen (RST_SENT i ADIF) |
| Progressivo inviato (Sänt löpnummer) | om du ändrar numret och inte rör den sända utväxlingen uppdateras även utväxlingen |
| Scambio inviato (Sänd utväxling) | som den visas i Cabrillo (t.ex. 599 015) |
| Trasmettitore (Sändare) | bara i klasser med två signaler: vem som gjorde QSO:t, TX1 eller TX2 (run eller mult); det är den sista kolumnen i Cabrillo |
| Registrato col CAT perso (Loggat utan CAT) | bara i sådana QSO: ta bort markeringen när du har kontrollerat band och frekvens |
| Locatore non confermato (Lokator inte bekräftad) | bara i sådana QSO: ta bort markeringen om du verkligen har hört den; ändrar du lokatorn försvinner den av sig själv |

Du redigerar en kopia: QSO:t i loggen ändras först med OK. Om tiden, frekvensen eller löpnumret inte är giltiga förblir fönstret öppet och säger vad som är fel; en omöjlig uppgift (zon 82, en provins som inte finns) kan behållas med **Salva lo stesso** (Spara ändå). Ångra gäller för inmatningar, ändringar och borttagningar som gjorts sedan loggen öppnades; en QTC-serie som sparats tillsammans tas bort på en gång, och likaså en import. I multioperatör ångras bara det du har gjort på den här datorn, och det når även de andra platserna. **Non contare (X-QSO)** (Räkna inte): kryssrutan i redigeringsfönstret (högerklick på raden), eller posten i menyn Modifica, behåller QSO:t i loggen med 0 poäng och utan multiplikatorer; raden visar «(non conta)» och i Cabrillo skrivs det som `X-QSO:`, så att motstationen inte blir «inte i loggen». Stationen kan köras igen. `X-QSO:`-rader från en importerad Cabrillo räknas inte heller. I EDI-filer skrivs det som en `ERROR`-rad: 0 poäng, tiden och numret du skickade finns kvar.

**Den här anropssignalen är från…** Om cty.dat ger en station fel land (en expedition, en specialsignal) högerklickar du på spotten och väljer **… è di…** (… är från…), eller Ctrl+högerklickar på QSO:t i loggen: sök landet och skriv CQ- och ITU-zon om de behövs. Det gäller även med /P, /M och /QRP, för alla contester; poäng och multiplikatorer räknas om direkt. Med **Togli l'eccezione** (Ta bort undantaget) blir det åter som i cty.dat.

### Aktiva timmar och pauser (Ctrl+O)

Många regelverk begränsar en enskild operatörs aktiva timmar: CQ WPX 36 timmar av 48, WAE 36 av 48, ARRL 10 m 36 av 48, Sweepstakes 24 av 30 (alla stationer), ARRL RTTY Roundup 24 av 30 med högst två pauser, NAQP 10 av 12, IOTA 12 av 24 i 12-timmarsklassen, CQ WW och WPX «Classic» 24 av 48, VHF «6 timmar» i högst två perioder. CQ WW, ARRL DX och IARU HF har inga gränser. **Visualizza › Ore di attività e pause** (Visa › Aktiva timmar och pauser) (Ctrl+O) visar, för den klass som valts i *Dati e categoria di questo contest* (Uppgifter och klass för denna contest):

- reglerna: max antal timmar, minsta paus, högsta antal pauser eller perioder, 10-minutersregeln och bandbyten per timme för multi, med källan i regelverket (gränser som ännu inte bekräftats markeras som preliminära);
- i stort de använda timmarna, de som återstår (grönt, orange under 30 minuter, rött när de är slut), pågående paus och hur mycket paus du fortfarande måste ta för att nå slutet;
- contestens tidslinje: aktivitet i blått, giltiga pauser i grönt, för korta luckor (som räknas som aktivitet) i orange, deklarerade pauser ovanför stapeln, «nu» i rött;
- listan över avsnitt utan QSO, med de som gäller som paus och de som inte gör det;
- råden: när timmarna tar slut om du kör utan uppehåll, hur många pauser som återstår, de timmar på dygnet med minst QSO hittills (de bästa att stanna på).

**Hur det räknas.** Som loggkontrollerna gör är varje minut med minst ett QSO (eller ett QTC i WAE) aktivitet; en serie minuter utan QSO är en giltig paus bara om den når minimilängden, annars räknas den som aktivitet. Lämna därför en minut mer än minimum mellan två QSO: för en paus på 60 minuter, efter ett QSO kl. 12:00 nästa kl. 13:01 eller senare (12:00 → 13:00 lämnar bara 59 fria minuter). Tiden före första QSO och efter det sista är paus; i Stew Perry räknas även de minuterna som aktivitet om luckan är kortare än 30 minuter. I ARRL RTTY Roundup gäller bara de två längsta pauserna. Om du överskrider gränsen säger programmet från vilken tid och hur många QSO som riskerar att inte räknas (många regelverk räknar bara de första timmarna). Det är bara en varning, utom i VHF-klasserna på 6 timmar (här nedanför): du kan fortsätta registrera och de extra QSO:na stannar kvar i loggen och i poängen (även i Sweepstakes, 24 timmar av 30): log checkern avgör.

**VHF-klasser på 6 timmar** (Trofeo ARI 59 och 60, Marconi 59, IARU 6H och liknande). Räkningen börjar med första QSO:t och går inte att välja: den första tillräckligt långa pausen gäller, mätt från ett QSO till nästa. Här stannar QSO som görs efter de 6 timmarna i loggen men ger 0 poäng. I Marconi är de 6 timmarna i följd, pauser inräknade. Där timmarna räknas band för band (Trofeo ARI, Marconi, IARU 6H) räknar även fönstret och varningarna varje band för sig: fönstret visar det aktuella bandet, eller bandet för det senaste QSO:t, och skriver vilket. I regelkontrollen står bandet först på raden, t.ex. «2 m: …».

**Classic-poäng.** Om klassen innehåller overlayn CLASSIC (CQ WW, CQ WPX) visas under poängen «Classic (prime 24 h di attività)» (Classic, första 24 h aktivitet) med poängen för bara de första 24 timmarnas aktivitet, räknade som ovan med pauser på minst 60 minuter: reglerna säger att om loggen har fler räknas bara de första 24. Om du har gått över dem anger raden från vilken tid QSO:na inte räknas för Classic; den vanliga poängen är fortfarande hela loggens. Samma rad finns i sammanfattningen och i regelkontrollen.

**FT4 Field Day, 12-timmarsklasser.** Välj 12-HOURS under «Tid»: programmet räknar själv de 12 UTC-klocktimmar som har flest poäng, även om de inte följer på varandra; bredvid poängen står till exempel «(12/20 h)».

**Deklarerade pauser.** «Inizio pausa» (Paus börjar) och «Fine pausa» (Paus slutar) markerar pausen du tar; «Aggiungi pausa…» (Lägg till paus…) skriver in en för hand (`gg/mm hh:mm - gg/mm hh:mm`, eller bara `hh:mm - hh:mm`, med en anteckning efter semikolonet). Programmet säger om den är giltig, för kort eller om det finns ett QSO i den. Det är alltid loggens minuter utan QSO som räknas: att deklarera pausen hjälper dig att följa den. Contestens start tas från regelverket och första QSO; med «Cambia inizio…» (Ändra start…) väljer du den själv. I contester i omgångar eller på flera kvällar gäller en start skriven för hand bara för sin omgång, den samma dag som har närmast tid: övriga band och övriga kvällar behåller sina tider. **Prov-QSO.** Om det vid starttiden finns få QSO i loggen (högst 30) från de tre föregående timmarna frågar programmet om de ska arkiveras och du ska börja om från 001; en fullständig kopia av loggen blir kvar i loggmappen, i en fil `.prova-….yalog`. Fönstret tar inte fokus, så du kan fortsätta skriva. Om regelverket inte anger tiden visas frågan först när du har valt den med «Cambia inizio…».

**Pågående paus.** I contester med en timgräns visas efter 10 minuter utan QSO till exempel «Paus 0:42, giltig kl. 04:01» bredvid klockan; när den räknas blir det «redan giltig». Om du börjar igen under de sista 20 minuterna innan den räknas, och du behöver den pausen, varnar programmet och kommandot utförs inte: upprepa det för att börja igen, Esc för att stanna i pausen. Om du redan håller på att ropa frågas ingenting.

**Tider på bandet.** Om din klass har 10-minutersregeln eller ett högsta antal byten per timme läser du «20 m: fritt kl. 14:13» och «byten 9/10» bredvid klockan: det gäller även singeloperatörer (till exempel i EUHFC, där även byte av trafiksätt räknas). I orange är du vid gränsen, i rött skulle ett QSO nu bryta mot reglerna; om du flyttar dig för tidigt säger ett meddelande varför. Med en enda dator spärras inte sändningen; med flera platser i nätverket gör den det, utom mikrofonen (kapitel 12, **TX VIETATO** (TX FÖRBJUDET)).

De två räkningarna och deras varningar stängs av i fönstret för aktiva timmar (Ctrl+O).

**CQ Bande Basse Italia, 160 m.** Reglerna tillåter högst 10 minuter från första QSO på 160, därefter 10 minuters paus; ett QSO på ett annat band avslutar passet. Bredvid klockan finns nedräkningen («160 m: till 18:42» eller «160 m: paus till 18:53»), med en varning 2 minuter före slutet. Ett QSO under pausen kan loggas, men programmet varnar; det säger det också om du går till 160 m innan pausen är slut. Det mottagna MDXC-numret skrivs i tredje fältet: det ger 10 poäng (20 för IQ och IY).

När 30 och 10 minuters aktivitet återstår, och när de är slut, visas en varning i fältet nederst (stängs av i samma fönster).

**Datorn hålls vaken.** Under tävlingen, med loggen öppen, går datorn inte i viloläge och skärmen förblir tänd; när tävlingen är slut, eller programmet stängs, blir allt som förut. Det är på som standard och stängs av i det här fönstret. I Linux krävs `systemd-inhibit`, på Mac `caffeinate`, som oftast redan finns; på Linux och Mac är det ännu inte provat.

**Klocka.** Vid start och sedan varje timme frågar programmet en NTP-server om tiden (pool.ntp.org, sedan time.google.com) och varnar om datorns klocka går fel med mer än 2 sekunder, och säger hur mycket: synkronisera tiden i operativsystemet, helst före contesten, eftersom QSO-tiderna kommer från datorn. Datorns tid ändras inte. Kontrollen stängs av, eller görs om direkt, i fönstret för aktiva timmar; om nätverket saknas eller UDP-port 123 är stängd säger programmet det en gång: jämför tiden för hand.

### Regelkontroll och QSO att granska

**File › Verifica del regolamento** (Arkiv › Regelkontroll) kontrollerar loggen före inskick: klass, effekt sänd i utväxlingen över klassens maximum (ARRL DX utanför W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)»), otillåtna QSO eller utanför segmentet, aktiva timmar och pauser, Classic-poäng om den är angiven, 10-minutersregeln och bandbyten (räknade per sändare, och även per trafiksätt där regelverket säger det), löpnummer som inte ökar, vart och när loggen ska skickas. Därunder finns listan **QSO da rivedere** (QSO att granska), ett per rad med orsaken:

- anropssignal som inte finns i MASTER.SCP (för /P, /MM och liknande gäller även hemmasignalen): «unico, non in MASTER.SCP» (unik, inte i MASTER.SCP) om du bara kört den en gång, annars hur många gånger;
- utan inläst MASTER.SCP, alla unika anropssignaler;
- CQ- eller ITU-zon som skiljer sig från den förväntade: från call history, eller från cty.dat i länder med bara en zon (för USA, Kanada, asiatiska Ryssland, Australien, Brasilien och de andra länderna med flera zoner bara från call history). /MM i CQ WW jämförs inte.
- VHF-contester (inte de via månen): avstånd över det rimliga maximum för bandet och moden, «spesso un locatore copiato male» (ofta en felaktigt uppfattad lokator). Maximum i telefoni och CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 och 9 cm 1000, 6 och 3 cm 900, 24 GHz 600, millimetervåg 400–200; med FT8/FT4 och meteor scatter (MSK144, JT6M, FSK441) lite mer (2 m: 2500 och 2400 km). 6 m (Es, F2) kontrolleras inte.
- ARRL 160 m: ARRL/RAC-sektion som inte stämmer med anropssignalens område (t.ex. W1ABC som ger STX; KH6 = PAC, KL7 = AK, KP4 = PR eller VI, VE3 = ONE/ONN/ONS/GH). Under QSO:t visas samma varning under fälten («— accettata come scritta», godtagen som skriven) och QSO:t registreras som det är: i USA får man köra utanför sitt eget område, portabla «W1ABC/5» gäller för område 5.
- värde godtaget utanför listan (t.ex. «sezione QQQ non in elenco», eller en powiat i SP DX RTTY som inte finns i den officiella listan);
- QSO loggat utan CAT: «kontrollera band och frekvens»;
- QSO gjort i multioperatör medan regeln förbjöd sändning: «kontrollera bandbytena» (kapitel 12);
- trafiksätt som contesten inte omfattar: 0 poäng;
- band, eller trafiksätt på det bandet, som regelverket inte tillåter;
- QSO att komplettera, med det som saknas, och QSO gjorda efter tävlingens slut;
- lokator som inte är bekräftad, och lokator som inte stämmer med landet;
- omöjlig rapport och ofullständig anropssignal;
- okänt land, och samma station körd med och utan /P, /QRP, /M eller /A;
- zon, provins, sektion, ö eller lokator som skiljer sig från vad samma station har sänt i övriga QSO: «Zon 04, i övriga QSO 05»;
- en anropssignal körd bara en gång och nästan lika med en som körts flera gånger: «liknar K5ZD, körd 3 gånger».

**ARRL 10 m, blandad utväxling.** W/VE och XE (även KH6 och KL7) sänder stat eller provins, DX-stationer ett löpnummer. Om en DX sänder en förkortning eller en W/VE/XE sänder ett nummer registreras QSO:t som skrivet, med en varning under fälten («… — accettato come scritto», godtaget som skrivet) som inte blockerar; regelkontrollen anger hur många de är. QSO:t ger sina poäng; ett nummer i stället för staten ger ingen multiplikator, medan multiplikatorn för en DX ändå kommer från anropssignalen.

**QTC i WAE.** Regelkontrollen och kontrollerna av Cabrillo säger också om ett QTC du har skickat skiljer sig från QSO:t som det nu står i loggen («sänt «0648 DL1ABC 12», i loggen nu «0648 DL1ABD 12»»), eller om det QSO:t inte finns kvar. I filen står QTC:t kvar som det verkligen skickades.

**Dubbelklick** på en rad öppnar **Modifica QSO** (Redigera QSO); efter OK uppdateras listan. Korrekta anropssignaler förblir som de är: listan är till för att kontrollera dem igen, den tar inte bort något.

I WAE följer listan **QTC da rivedere** (QTC att granska), en rad per serie: tid utanför contestperioden; anropssignal i en mottagen rad som inte finns i MASTER.SCP (om inläst); ofullständig serie (färre rader än angivet i «n/m») eller rad utan tid, anropssignal eller nummer; numreringen av egna serier överhoppad, upprepad eller bakåt, och serie från samma station mottagen två gånger; fler än 10 QTC med samma station; QSO rapporterat till stationen själv; QTC i otillåten riktning (EU-EU, eller DX-DX i CW/SSB).

## 6. Makron F1–F12

Tangenterna F1–F12 (eller knapparna till höger om inmatningsraden) sänder makrot för aktuellt trafiksätt: CW, RTTY (även PSK och de andra digitala trafiksätten) eller röstmeddelandet i SSB, FM och AM. På knappen visas makrots etikett.

**Högerklick på en knapp**: ett litet fönster öppnas med den tangentens meddelande, i det trafiksätt och den uppsättning som används; **Tutte le macro…** (Alla makron…) öppnar det fullständiga fönstret.

**Andra meddelanden i S&P.** Varje tangent kan ha ett eget meddelande för S&P, i CW, RTTY och telefoni. Det är valfritt: är det tomt gäller RUN-meddelandet även i S&P, och som standard är alla tomma. För att skriva det går du till S&P och högerklickar på knappen: **Messaggio di RUN…** (Meddelande för RUN…) öppnar det för RUN, **Togli la versione S&P** (Ta bort S&P-versionen) går tillbaka till det gemensamma meddelandet. Knappar med ett S&P-meddelande är *kursiva*. Om F1 i S&P har ett meddelande utan «CQ» (till exempel `QRL?`) går den inte till RUN. Meddelandena för QTC är en enda uppsättning.

### Standardmakron

| Tangent | CW | RTTY | SSB (etikett) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Utväxling) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (Min call) |
| F5 | `!` | `!` | Suo call (Hans call) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** är ett meddelande utan tangent: ESM skickar det när bara lokatorn saknas. I CW och RTTY skrivs det i **Controlla i messaggi** (Kontrollera meddelandena, här nedanför) eller i meddelandefönstret, raden **ESM: manca il locatore** (ESM: lokatorn saknas); i telefoni är det en WAV-fil, som väljs där.

### Kontrollera meddelandena

Varje gång du börjar en ny contest öppnas **Controlla i messaggi** (Kontrollera meddelandena) efter grunduppgifterna. Det finns en flik för varje trafiksätt i contesten: till vänster hur varje meddelande är skrivet, till höger hur det kommer att låta i luften, med en anropssignal som exempel. Här sänds ingenting.

- Problemen är märkta med ⚠: CQ tomt eller utan din anropssignal, utväxling tom eller saknas, kommando inom klammerparenteser som inte känns igen, WAV-fil som inte finns kvar.
- I CW och RTTY rättar du texten där; i telefoni spelar **▶** upp filen, utan PTT.
- I contester med lokator är den sista raden, **ESM**, meddelandet «LOC?».
- **Vanno bene, comincia** (De är bra, börja; även Enter) sparar; **Tutte le macro…** (Alla makron…) öppnar det fullständiga fönstret; **Chiudi senza cambiare** (Stäng utan att ändra) lämnar allt som det var.

### Variabler

| Variabel | Blir |
|---|---|
| `*` eller `{MYCALL}` | din anropssignal |
| `!` eller `{CALL}` | anropssignalen i fältet |
| `#` eller `{NR}` | löpnumret som ska sändas (3 siffror) |
| `{EXCH}` | utväxlingen som ska sändas enligt contesten; rapporten är den i rutan **RST tx** |
| `{LOC}` | din lokator |
| `{WIPE}` | sänder inte: rensar inmatningsraden |
| `{SPOT}` | sänder inte: skickar en spot av anropssignalen i fältet på aktuell frekvens till klustret |
| `{LOG}` | loggar QSO:t efter meddelandet, i CW, RTTY och telefoni. Med ofullständig utväxling sänds inget och du varnas; med tomt anropssignalfält sänds bara meddelandet |
| `<` och `>` (bara CW) | hastighet +2 eller −2 WPM från den punkten; i slutet av meddelandet återgår den till den som valts med PgUp / PgDn, även om du har ändrat den under tiden |
| `{CR}` (bara RTTY) | radbrytning på den punkten |

I CW blir 599 alltid 5NN; i löpnumret förkortas nollor och nior enligt **Numeri tagliati in CW** (Förkortade siffror i CW, kapitel 15). Zoner och andra fält förblir alltid i siffror: i CQ WW sänds «5NN 15», även när QSO:ts löpnummer är samma tal som zonen. I ARRL DX utanför W/VE sänds effekten exakt som du skriver den i *Potenza (W)* (effekt (W)) i stationsuppgifterna («5NN 100», «5NN 1000»): inga automatiska 1K eller KW och inga förkortade siffror; om du föredrar «KW» eller «1TT», skriv dem i makrona.

Standardmakrona har inte `{LOG}`: för att använda det, skriv det sist i hälsningsmeddelandet, till exempel F3 = `TU * {LOG}`. Med ESM på loggas QSO:t ändå bara en gång.

### Automatisk radbrytning i RTTY

I RTTY-avsnittet i makrofönstret finns **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Automatisk radbrytning — Radbrytning före och efter varje RTTY-makro (rekommenderas)), påslaget som standard. Varje makro börjar på en ny rad och slutar med en radbrytning, som i MMTTY och i contestprogram: den som tar emot ser varje sändning på en egen rad. Avslaget sänds bara texten följd av ett mellanslag.

### Importera makron från N1MM

**File › Importa › Macro N1MM (.mc)…** (Arkiv › Importera › N1MM-makron (.mc)…) läser en eller flera `.mc`-filer. Tangenterna F1–F12 från de två avsnitten, RUN och S&P, används; S&P-tangenter som är lika med dem för RUN kopieras inte. Gruppen bestäms så här: fil med WAV eller med «SSB» i namnet → röstmeddelanden; «Digi» eller «RTTY» i namnet, eller `{TX}` i texten → RTTY; annars CW. N1MM:s variabler konverteras (`{SENTRST}` → 599, `#` → `{NR}`); de som YA-CONTEST inte känner till tas bort.

## 7. CW

### Sändning

Keyern väljs i **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Inställningar › Radio, keyer och ljud › CW-nyckling):

| Val | Hur det sänds |
|---|---|
| none | ingen keyer |
| winkeyer | WinKeyer på vald port; hastighet, vikt och PTT-tider (för det aktuella bandet) kommer från YA-CONTEST |
| dtr / rts | DTR- eller RTS-ledningen på en serieport (även samma som CAT, med den interna bryggan) |
| audio | CW-ton till radions ljudingång, som stannar i USB/AM/FM; meddelanden som trycks efter varandra ställs i kö |
| cat | CW:n genereras av radion via CAT, om Hamlib tillåter det |

Med DTR/RTS används ingen separat PTT om PTT använder samma ledning som keyern.

**Hastighet.** PgUp / PgDn: ±2 WPM, direkt även på keyern (från 10 till 60 WPM). Hastigheten sparas. I makrona ändrar `<` och `>` den för en sträcka; om du trycker på PgUp eller PgDn under den sträckan behålls skillnaden.

**CW via CAT.** YA-CONTEST:s hastighet går även till radions keyer, om den godtar kommandot; annars gäller den som är inställd på radion. **Yaesu**-radior (t.ex. FTDX10, FT-891) sänder bara hela ord: det du skriver på CW-tangentbordet går iväg vid mellanslaget eller efter en kort paus, och varje ord väntar tills det föregående är klart. Icom, Kenwood och Elecraft tar även en bokstav i taget. **CW-tangentbord via CAT** (Inställningar › Radio, keyer och ljud) väljer: automatiskt, bokstav för bokstav, hela ord. Om något inte fungerar, slå på **Detaljerad loggfil**: filen `dettaglio.log` i diagnosmappen visar vad som sänts, när och med vilket fel.

**Vikt.** **Peso del CW** (CW-vikt): 50 = normal (streck = 3 punkter), högre = tyngre tecken, från 25 till 75. Gäller för DTR/RTS, WinKeyer och audio.

**Esc** stoppar sändningen direkt, var fokus än är.

Den sända texten visas i rött i panelen **Testo ricevuto** (Mottagen text), på en ny rad, **tecken för tecken medan den sänds** (med WinKeyer och med keyern på DTR/RTS; med CW via CAT allt vid start), när panelen är synlig (CW med avkodaren påslagen). Om du avbryter med **Esc** ser du hur långt den kom.

### CW-tangentbord (Ctrl+K eller Alt+K)

Bara i CW. **Ctrl+K** eller **Alt+K** öppnar det lilla fönstret **Tastiera CW** (CW-tangentbord):

- när det öppnas slås PTT till (efter kontroll av multioperatör och slutsteg);
- varje tecken du skriver sänds direkt (med CW via CAT på Yaesu varje ord); att radera tar inte tillbaka det som redan sänts;
- **Enter**, eller **Ctrl+K** / **Alt+K** igen, stänger fönstret efter det sista tecknet i kön och släpper PTT;
- **Esc** stoppar sändningen direkt och stänger, även medan det sista ordet inväntas;
- den sända texten visas i rött i Testo ricevuto medan den sänds.

I RTTY flyttar **Ctrl+K** / **Alt+K** i stället markören till panelen för fri text (se kapitlet om RTTY).

En konfigurerad CW-keyer krävs; i ett annat trafiksätt säger programmet «Tastiera CW: passa prima in CW» (CW-tangentbord: byt först till CW).

### Mottagning: avkodare och vattenfall

Med **Decodificatore CW** (CW-avkodare) påslagen (standard) visar panelen **Testo ricevuto** i CW den text som avkodats från radions ljudingång, med det **horisontella vattenfallet** ovanför. Avkodaren kommer från CWKey av IZ0JNY.

- Avkodaren låser på signalen inom det CW-filter som läses från radion (om radion inte uppger det används värdet i **Filtro CW della radio** (Radions CW-filter), standard 500 Hz) runt **Pitch CW** (CW-pitch, standard 600 Hz) och följer den.
- **DeepCW** (neuralt nätverk av e04, porterat av IZ0JNY) tar svaga signaler och signaler med QSB mycket bättre, med cirka 2 sekunders fördröjning på texten; hastighet och låsning kommer fortfarande från den klassiska avkodaren. Det finns inte i paketet för Windows 7.
- Panelens statusrad visar hastighet (med «~» så länge den inte är låst), avkodad frekvens, pitch, SNR och om DeepCW är aktivt.

**CW-vattenfallet.** Tiden går från vänster till höger (nuet till höger), frekvensen är vertikal. Bandet med den avkodade signalen är markerat och under det visas de avkodade bokstäverna, i linje med tecknen.

| Mus | Effekt |
|---|---|
| klick på ett spår | med radion ansluten flyttar sig radion till signalen, som hamnar på pitch (nollsvävning); utan radio flyttar avkodaren till den frekvensen |
| högerklick på ett spår | split: sändfrekvensen går till den klickade signalen, mottagningen stannar där den är; högerklick på pitch-linjen = split av |
| scrollhjul | synliga sekunder (från 3 till 20): färre sekunder = rullar snabbare och tecknen blir bredare |
| Ctrl + scrollhjul | intensitet |
| Shift + scrollhjul | vitt för starka signaler: vid 0 stannar skalan vid grönt |

Rullgardinsmenyn i panelens rubrik väljer synliga sekunder: 3, 5, 8, 10, 15, 20 s (standard 10); valet sparas.

Den avkodade texten visar inga tider; med UTC-tider sparas den i filen `log/decodifica_AAAAMMGG.txt`.

**Anropssignaler från avkodaren.** Programmet läser den avkodade texten och tar fram anropssignalen även när den kommer «ihopklistrad», som det blir med verkliga signaler: i «CQCQW3RJ W3R J W3RJ» skiljer det av CQ som sitter fast framför, sätter ihop de avbrutna bitarna («W3R J» → W3RJ) och behåller den form som upprepas flest gånger. En anropssignal gäller om den har kommit två gånger eller efter CQ, TEST, DE eller QRZ; MASTER.SCP, call history och loggen bekräftar den (en som databaserna inte känner till måste både upprepas och komma efter CQ). När den känns igen blir anropssignalen **grön** i den mottagna texten (klick på «CQCQW3RJ» sätter W3RJ i fältet), under fältet och överst i check partial visas **«Dal decodificatore: W3RJ (CQ)»** (Från avkodaren; klick = i fältet) och i band map skapas en spot **SKM** på dess frekvens. I **S&P** hamnar anropssignalen själv i fältet om det är tomt (rutan **Nominativo dal decodificatore** (Anropssignal från avkodaren), på som standard; aldrig för en dubblett); i **RUN** rörs fältet inte: ett klick räcker. Efter ett QSY på mer än 150 Hz börjar det om från början.

**Ljudskimmer (mottagarens passband).** Med rutan påslagen (standard) går samma ljud från radion också till en skimmer som avkodar **alla CW-signaler inom filtret samtidigt** (tonhöjd 200 till 3200 Hz, upp till 8 signaler, de starkaste först, åtskilda med så lite som 70 Hz), inte bara den på pitchen. Anropssignaler som ropar **CQ eller TEST** (t.ex. «CQ IZ0JNY», «TEST IZ0JNY») eller som upprepas hamnar i band map som spottar **SKM** (ljusblå romb, «SKM nn wpm»), på den verkliga frekvensen: dial + (ton − pitch), omvänt i CW-R. På HF kommer den som svarar en annan station inte med; det ändras i **Filtri › Skimmer: anche chi è in QSO** (Filter › Skimmer: även de som är i QSO, kapitel 11). För att se fler lönar det sig med brett filter (2,4–3 kHz): det egna filtret för CW är som standard 600 Hz och kan breddas med Ctrl+Shift+F eller i inställningarna (kapitel 10); under sändning lyssnar skimmern inte och vid varje QSY börjar den om. Panelens statusrad visar hur många kanaler som är öppna och hur många spottar den har gett. Den klarar rena signaler från cirka 5 dB över bruset i 500 Hz väl (cirka 10 dB i sin kanal på 31 Hz), även vid 38 WPM; med QRM, kraftig QSB eller ojämn handnyckling kan den tappa eller läsa fel tecken, därför gäller bara det som upprepas eller följer efter CQ/TEST.

**Avkodning styrd av MASTER.SCP och call history.** Med rutan påslagen som standard (Impostazioni › Radio, keyer e audio, gäller för CW och RTTY) jämförs anropssignalerna från avkodaren och skimmrarna med dem man väntar sig att höra: MASTER.SCP/Master.dta, call history, anropssignaler redan i loggen och de i band map (de två sista väger tyngre). Jämförelsen tar hänsyn till modens typiska fel: i CW punkter och streck som förväxlats, försvunnit eller tillkommit (E↔T, S↔H, H↔5), ett falskt E eller T före eller efter, ett tecken som delats eller två som slagits ihop (W → AT), ett okänt tecken «*»; i RTTY ett förlorat bokstav/siffer-skifte (DLQABC → DL1ABC) och fel bitar i koden; i båda ord som klistrats ihop av ett förlorat mellanslag («DL1ABCTEST»). Flera kopior av samma anropssignal med olika fel adderas. Reglerna: en läst anropssignal som redan finns i en lista **ändras inte** utan mycket starkare belägg; en som har rätt form men inte finns i någon lista (en **ny station**) förblir som den är, med **«?»**, och rättas bara om kandidaten redan finns i loggen eller i band map; en text som inte är en anropssignal («TDL1ABC», «W*WP») rättas bara om kandidaten tydligt är den mest sannolika. **Den mottagna texten skrivs aldrig om**: i rutan står den avkodade kvar; förslaget «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» visar den lästa texten bredvid; en **osäker** anropssignal visas med **«?»** och blekare, och i S&P hamnar den själv i fältet bara om den kommit likadan flera gånger utan rättelser (ny station), aldrig om det är en osäker rättelse; i band map visas en osäker SKM-spot i kursiv med «?» och «forse …» (kanske …, det mest sannolika alternativet), en rättad har «letto …» (läst …) i kommentaren. I RTTY markeras anropssignaler som anropats efter CQ/TEST/DE/QRZ eller upprepats (även inom Repeat Match-orden { }) och föreslås som i CW, men fältet fylls inte i av sig självt. I contester som förbjuder databaser (t.ex. WRTC) används bara anropssignalerna i loggen. Mätningar i testbänken (`YaBench calls`, syntetiskt ljud med riktiga anropssignaler från MASTER.SCP, var femte borttagen ur listan som ny station): rätt anropssignaler i CW från 52 till 55 % (58 % med band map), i RTTY med DeepRTTY från 66 till 68 % (73 % med band map; vid −12 dB från 24 till 34 %, 48 % med band map), ingen rätt anropssignal ändrad till en felaktig och ingen ny station förstörd; detaljer i tools/bench/README.md.

## 8. RTTY

### Sändning

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Inställningar › Radio, keyer och ljud › RTTY-sändning):

| Val | Hur det sänds |
|---|---|
| afsk | ljudtoner (mark och space) till radion, från ljudkortet, LAN-ljudet eller TCI |
| fsk-dtr | FSK på DTR-ledningen på en serieport |
| fsk-rts | FSK på RTS-ledningen |
| fsk-uart | FSK från en serieport med 45,45 baud |

**Tono mark** (Mark-ton, standard 2125 Hz; för äldre radioapparater kan 1275 användas) och **Shift** (standard 170 Hz) gäller för AFSK-sändning och för mottagning. De kan också ändras i RTTY-kolumnen (nedan, «Mottagning»). Hamlib uppger inte radions mark-ton: i FSK skriver du här samma värde som i radions meny.

**FSK på DTR/RTS och delad port.** FSK-porten är den som valts i **Porta FSK** (FSK-port); om den är tom, PTT-porten via ledning, annars CW-porten på DTR/RTS (t.ex. ett interface på COM2), annars CAT-porten. Så kan FSK, CW och PTT ligga på samma port. Om FSK är valt men ledningen eller porten inte är tillgänglig **sänder programmet inte** och säger det: med radion i RTTY skulle AFSK-ljudet bara ge mark.

**Ritardo PTT → RTTY** (Fördröjning PTT → RTTY, standard 150 ms): före det första tecknet. I AFSK sänds mark-tonen, i FSK hålls PTT nedtryckt på mark; den som tar emot låser och missar inte de första bokstäverna. På ett band med mastförförstärkare går fördröjningen inte under det valda minimumet (kapitel 10). I FSK sänder radion så fort PTT sluts: där behövs en sequencer.

Den sända texten visas i rött i panelen **Testo ricevuto** (Mottagen text), på en ny rad, **medan den sänds**: i FSK tecken för tecken som keyern skickar det, i AFSK enligt sändningens tider (PTT-fördröjningar, mark-ton, cirka 165 ms per tecken vid 45,45 baud). Ett AFSK-meddelande som utlöses medan ett annat är i luften väntar på sin tur. Med **Esc** stoppas allt, även väntande meddelanden, och ekot stannar där sändningen stannade. I filen `decodifica_AAAAMMGG.txt` är det märkt `[TX]`.

### Fri RTTY-text

Under den mottagna texten finns, bara i RTTY, en panel på 2–3 rader för att skriva fri text, som sändfönstret i MMTTY (bara en på små skärmar):

| Tangent | Vad den gör |
|---|---|
| Enter, eller den röda knappen **TX** i panelen | sänder den skrivna texten (med radbrytning före och efter, om kryssrutan för RTTY-makron är påslagen) och tömmer panelen |
| Shift+Enter | radbrytning i panelen, utan att sända |
| Esc | tömmer panelen |
| Ctrl+K, Alt+K | flyttar i RTTY markören till panelen |

**Sänd medan jag skriver** (valfritt, makrofönstret, avsnittet RTTY): PTT sluts vid första tecknet och bokstäverna sänds direkt, utan att vänta på Enter. **Enter** (eller **TX**) stänger efter den sista, **Esc** stoppar allt; efter 20 sekunder utan skrivande avslutas sändningen av sig själv. Att radera tar inte tillbaka det som redan sänts. I FSK sänds vilotecken när du inte skriver, så att den som tar emot förblir låst; i AFSK sänds texten i grupper och i pauserna finns ingen ton.

### Mottagning

I RTTY visar panelen **Testo ricevuto** (Mottagen text) texten från IonoTTY-motorn av OK2ZAW till vänster och till höger en **kolumn** med spektrumet och det **vertikala vattenfallet**, **avstämningskrysset**, RTTY-inställningarna och knapparna för **avstämning av radion** (under krysset, eller bredvid om panelen är låg). Statusraden finns i rubriken.

| Kontroll | Vad den gör |
|---|---|
| statusrad | shift, mitten av tonparet (med AFC-avvikelsen), SNR, låst / söker, inverterad, ton utesluten |
| decoder: C (DeepRTTY) / A / B | vilken avkodare som visas; valet sparas från start till start (standard C) |
| AFC | avkodaren följer mitten av tonparet inom ±60 Hz (avslagen: ±20 Hz). Standard påslagen |
| ATC | jämnar ut de två tonerna: selektiv fading (en ton som försvinner) gör inte att tecken går förlorade. Standard påslagen |
| { } | Repeat Match på eller av. Standard på |
| mark / shift | toner i Hz: skriv in dem och bekräfta med Enter, eller använd uppåt-/nedåtpil och mushjulet (±5 Hz). Avkodare, vattenfall, kryss och radions filter följer dem |
| filter (t.ex. 250 Hz) | bredd läst från radion; klick = smalt / brett |
| Altre… (Fler…) | öppnar Impostazioni › Radio, keyer e audio (Inställningar › Radio, keyer och ljud) |

AFC, ATC, { }, mark och shift gäller direkt och sparas.

**Avstämningskryss.** Som XY scope i MMTTY: mark ritar en vågrät ellips (M), space en lodrät (S). Vid rätt avstämning står de två ellipserna rakt och bildar ett kors; om de lutar och blir kortare är signalen inte rätt avstämd; om den ena försvinner är shiften en annan eller så saknas den tonen. Krysset använder de inställda tonerna, inte dem som AFC följer, så att man ser hur mycket som fattas.

**Avstämning av radion.** För den som använder radion på distans och inte har avstämningsratten framför sig: **−** och **+** flyttar radion 1 kHz, 100 Hz eller 10 Hz (håll knappen nedtryckt för att fortsätta), mushjulet över panelen 10 Hz (med Shift 100 Hz); raden RIT flyttar bara mottagningen 10 Hz och ett klick på «RIT» nollställer den. **Centra** (Centrera) flyttar radion tills den låsta RTTY-signalen hamnar på de inställda tonerna. I alla trafiksätt fungerar mushjulet även på frekvensen högst upp: det är siffran under musen som ändras. Under sändning flyttas inte radion. Om panelen är för liten visas inte knapparna, men mushjulet på frekvensen finns kvar.

### De tre avkodarna

| Avkodare | Vad den är |
|---|---|
| A | IonoTTY-avkodare med tonfiltret **raised cosine** (−6 dB = baud), som 2Tone |
| B | IonoTTY-avkodare med glidande summa, ATC och Bayesiansk timing; klarar flutter och fading bättre |
| C | **DeepRTTY**, neuralt nätverk av e04: överlägset bäst vid 45,45 Bd och 170 Hz |

Avkodare C arbetar bara vid 45,45 Bd med 170 Hz shift. Om den inte körs (annan shift) eller om en ton är utesluten visas A när C är vald. Om det finns en MASTER.SCP använder avkodare C den för att rätta anropssignaler. På datorer utan AVX2 och med 1–2 processorer arbetar avkodare C i lätt läge (texten cirka 4 s fördröjd).

Mätningar i testbänken (december 2026, teckenfel): med vitt brus gör C inga fel ned till −6 dB och 2 % fel vid −9 dB, medan A och B tappar 4–14 % även med stark signal. Det enda fall där A slår C är en CW-signal 60 Hz bredvid signalen. Raised cosine sänker A:s genomsnittliga fel från 16,1 till 15,4 %; på B blir det sämre, därför finns det bara på A.

### RTTY-vattenfallet

Frekvensen horisontellt. Överst spektrumet (10 dB per ruta), under det vattenfallet med den nyaste raden överst. De orange linjerna är mark (heldragen) och space (streckad), med ett band på ±0,8 baud; de gröna trianglarna visar var AFC faktiskt följer signalen (när den är låst och SNR är minst 6 dB). Under musen visar två streckade linjer var mark och space hamnar vid klick, och frekvensen i Hz. Nere till höger: AFC, SNR, REV om signalen är inverterad, bredd.

**Bredd.** Med ljudkort eller LAN-ljud är fönstret **600 Hz runt tonparet** (scrollhjul: 600, 500, 350 Hz): radion har redan filtrerat, RTTY-filtren är smala. SDR:en används i dag i RTTY bara för skimmern (kapitel 10), inte för det här vattenfallet.

| Mus | Effekt |
|---|---|
| klick mitt emellan de två spåren | avstämning: mark och space flyttas runt den klickade punkten |
| klick på en ton (mark eller space) | **utesluter** den (mute som i 2Tone), användbart vid QRM på en ton: avkodningen sker på den andra |
| klick igen på den uteslutna tonen, eller i mitten av tonparet | tonen tas tillbaka: åter på båda |
| högerklick | HAM-toner: tillbaka till mark och shift enligt inställningarna |
| scrollhjul | bredd (uppåt = smalare) |
| Ctrl + scrollhjul | ljusstyrka |
| Shift + scrollhjul | kontrast |

Bredd, ljusstyrka och kontrast sparas. Den uteslutna tonen visas gråtonad med «✕» på etiketten; mute gäller för avkodarna A och B.

### Repeat Match

Idé från 2Tone (G3YYD). I en contest upprepas anropssignaler och utväxlingar («IC8TEM IC8TEM», «599 123 123»). När ett ord återkommer kombineras kopiorna: med A och B **bit för bit** (bitarnas LLR), med C **tecken för tecken** (nätverkets konfidens). Det kombinerade ordet visas **mellan { }**, i ljusblått, i slutet av det visade ordet, om det skiljer sig från dem som just mottagits. Ord på minst 3 tecken räknas, sökta bland de senaste 12.

### Klickbar text, siffror och bokstäver

| Mus på texten | Effekt |
|---|---|
| klick på ett ord | till anropssignalfältet |
| Ctrl + klick på en anropssignal | på vänt: körs efter pågående QSO (se nedan) |
| Shift + klick | hela radens utväxling (se nedan); om raden saknar utväxling, ordet till ett utväxlingsfält |
| klick på ett tal, en 6-teckens lokator eller ett ord som bara består av bokstäverna Q…P; med anropssignalen redan skriven även på en förkortning utan siffror (KR, MA) | hela radens utväxling, som Shift + klick |
| dra | markerar; klicket använder markeringen |
| högerklick på ett ord | bokstäver ↔ siffror (t.ex. «TOO» → «599», «QPQ» → «101»); igen: tillbaka som mottaget |

Ord som konverterats med högerklick visas i orange.

**Rensa texten.** I CW öppnar **högerklick** på den mottagna texten, och i RTTY högerklick utanför orden, menyn **Rensa texten**.

**Väntande anropssignaler.** Medan du kör en station sätter **Ctrl + klick** på en annan anropssignal den på vänt; i RTTY ligger raden ovanför fritexten. Hur det fungerar står i kapitel 5, «Väntande anropssignaler (Alt+A)».

**Hela radens utväxling.** Ett klick på utväxlingen fyller i alla fält på en gång och tar upprepade värden bara en gång: «599 123 123» → 599 och 123; «599 KR KR» → 599 och KR; «599 05 MA 05 MA» → 599, 05 och MA. Anropssignaler, TU, DE, BK och andra tjänsteord hoppas över. Om upprepningarna inte stämmer («599 123 128») hamnar det mest sannolika värdet i fältet (det som finns i listan, sedan det mest upprepade, sedan det närmast löpnumret som redan tagits emot från samma station) och under fälten visas **«scambio incerto: Nr 123/128 — controlla»** (osäker utväxling – kontrollera) tills du ändrar fälten. Gäller i alla RTTY-contester och i de andra digitala moderna.

**Förlorade siffror (FIGS förlorat).** I RTTY kan ett tal komma fram som bokstäver: de tio bokstäverna på den översta raden (Q W E R T Y U I O P) är siffrorna 1…0. Ett värde som skickas till ett numeriskt fält (RST, löpnummer, zon…) konverteras automatiskt, men bara om resultatet är rimligt för det fältet (RST 5x9, CQ-zon 1–40…). I alfabetiska fält och i anropssignalen ändras ingenting. Värdet hamnar i det första tomma utväxlingsfältet (eller med 599/59), och RST hoppas över.

### QTC i WAE i RTTY

Med en QTC-session öppen (Ctrl+Z) i mottagning fyller raderna i den mottagna texten själva i tabellen, både med mellanslag (`0000 IC8TEM 999`), med bindestreck (`0000-IC8TEM-999`) och med snedstreck; huvudet `QTC 43/8` fyller i serien.

Raderna hittas av ett litet **neuralt nätverk** som körs i datorn, utan internet: det känner igen tid, anropssignal och nummer även när ett tecken är förvanskat eller det finns annan text runt omkring. Raderna det är säkert på blir gröna, de andra **gula**: titta på texten och bekräfta sedan med **OK** eller begär **AGN**. Kommer samma rad två gånger med skillnader förblir den gul tills de två kopiorna stämmer överens.

> ⚠ Varning: Med många mottagningsfel kan även en grön rad vara fel: ett tecken som ändrats till ett annat möjligt (DL5JS → DL6JS) syns inte i texten. Begär AGN om du är osäker. Nätverket är tränat på RTTY-text skapad i dator, inte på inspelningar från etern.

## 9. SSB, röstmeddelanden och QTC

### Röstmeddelanden som WavPTT

I SSB, FM och AM spelar tangenterna F1–F12 upp var sin WAV-fil, med PTT nedtryckt. En tangent som trycks under sändning läggs **i kö**: 50 ms paus och PTT förblir nedtryckt. **Esc** avbryter och tömmer kön.

I **Impostazioni › Macro e messaggi vocali…** (Inställningar › Makron och röstmeddelanden…), avsnittet Fonia (Telefoni):

| Fält | Vad det gör |
|---|---|
| Volume (Volym) | logaritmisk: 0 = tystnad, 1 ≈ filen som den är (standard), 50 ≈ ×32, 100 = ×1000; toppar över maximum begränsas |
| Filtro (Filter) | inget, 300–2700 Hz (standard), 500–2400 Hz, 500–2100 Hz: Butterworth-bandpassfilter av 4:e ordningen, efter kompressorn |
| Compressore (Kompressor) | Spento (Av), 3 (standard) … 13 dB: 2:1, de starkaste topparna sänks med så många dB, sedan lika många dB återförstärkning |
| Ritardo PTT → voce (ms) (Fördröjning PTT → röst) | väntetid mellan att PTT slås till och meddelandets början, 0–300 (standard 100) |

För varje tangent en rad **SSB F1…F12**:

| Element | Vad det gör |
|---|---|
| Etichetta (Etikett) | texten på knappen |
| Testo (Text) | påminnelse om vad meddelandet säger |
| File WAV (WAV-fil) | filen; med **…** väljer du den och den kopieras till profilens mapp `WAV` |
| ▶ | provlyssning på standardljudkortet, utan PTT, med vald volym, filter och kompressor |
| ■ | stoppar lyssningen |
| composta (sammansatt) | efter filen sägs anropssignalen bokstav för bokstav |
| logga | tangenten loggar också QSO:t, som `{LOG}`; gäller även utan WAV-fil, om du säger hälsningen själv |

**Sammansatt röst.** Lägg i profilens mapp `voce` (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**, Inställningar › Makron och röstmeddelanden… › Sammansatt röst › Öppna mappen) en inspelning per bokstav och siffra: `a.wav` … `z.wav`, `0.wav` … `9.wav`, och `stroke.wav` för snedstrecket «/». Ett meddelande märkt «composta» säger anropssignalen i fältet med dessa inspelningar.

> ℹ Obs: På Linux och macOS skiljer filnamn mellan versaler och gemener: använd gemener (`a.wav`).

**TCI.** Med **Audio e PTT via TCI** (Ljud och PTT via TCI, kapitel 10) går meddelandena till SunSDR/ExpertSDR-radion via TCI, PTT inräknad, i stället för från ljudkortet.

F-knappen visar nere till höger `▶ Fn etikett` under sändning. Om filen saknas säger programmet det.

### QSO-inspelare

I **Inställningar › Radio, keyer och ljud… › Ljud** sparar **QSO-inspelare** en bit ljud för varje QSO: som standard från 10 sekunder före till 15 sekunder efter loggningen. Den är avstängd tills du slår på den. Den tar ljudet från ingången som valts i samma avsnitt, eller från nätverket för nätverksradior.

WAV-filerna ligger i en mapp bredvid loggen, cirka 0,4 MB per QSO. Över det största utrymmet (som standard 2 GB per logg) raderas de äldsta. För att lyssna igen: Ctrl+högerklick på QSO:t i loggen, **▶ Lyssna på detta QSO igen**. Uppspelningen går till datorns hörlurar, aldrig till radion, och stoppar om du sänder; om den inte startar väljer du **Uscita per l'ascolto** (Utgång för avlyssning, här nedanför).

### Uppspelning av de senaste 30 sekunderna

Uppfattade du inte anropssignalen eller numret? Med **Riascolto degli ultimi 30 secondi** (Uppspelning av de senaste 30 sekunderna) påslaget, i **Impostazioni › Radio, keyer e audio… › Audio** (Inställningar › Radio, keyer och ljud… › Ljud; av som standard), låter **Alt+Y** dig höra det du just tog emot en gång till; tryck igen så slutar det. **Alt+Shift+Y** sparar det i en fil. Samma sak från märket **↺ 30 s** i fältet längst ned: klick för att lyssna igen, högerklick för att spara.

- Ljudet finns bara i minnet tills du sparar det. Filerna, `ascolto_…wav` med datum, tid, anropssignal, band och trafiksätt, hamnar i ljudmappen bredvid loggen och raderas inte av sig själva.
- Dina egna sändningar finns inte med. Om du sänder stoppas uppspelningen.
- Den hörs från **Uscita per l'ascolto** (Utgång för avlyssning), alltså datorns hörlurar: välj den i samma avsnitt **Audio** (Ljud). Uppspelningen startar inte om den här utgången och **Uscita (verso la radio)** (Utgång (till radion)) båda står på «standard», om de är samma kort eller har samma namn, eller om det valda kortet inte finns kvar. Meddelandet «Uppspelningen stoppad: …» anger orsaken. Det gäller även för inspelade QSO.
- Med MF på 12 kHz kommer inget ljud från kortet att lyssna på igen.

### Brusreducering vid mottagning (RNNoise)

> **VIKTIGT – lyssna från datorn, inte från radion.** Det rensade ljudet kommer **bara ut i hörlurarna eller högtalarna som är anslutna till datorn** (utgången som valts i **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Inställningar › Radio, keyer och ljud › Ljud › Utgång för avlyssning)). Högtalaren och hörlursuttaget **på radion** ger fortfarande originalljudet med allt brus: programmet kan inte ändra det. Sänk volymen på radion (eller flytta hörlurarna till datorn), annars hör du båda ljuden samtidigt, förskjutna med några tiotals millisekunder. Första gången funktionen slås på påminner programmet om detta med en varning.

I SSB, AM och FM kan programmet rensa mottagningsljudet med **RNNoise**, ett litet neuralt nätverk som tar bort brus från röst (Xiph.Org, BSD-licens). Det är en testfunktion, **avstängd som standard**.

Vägen är: ljud från radion (samma **Ingresso (dalla radio)** (ingång från radion) som avkodarna, eller radions nätverksljud med **Audio dalla rete** (ljud från nätverket)) → 48 kHz → RNNoise i bitar om 10 ms → blandning med originalet → datorns **Uscita per l'ascolto** (utgång för avlyssning).

| Ruta (Impostazioni › Radio, keyer e audio › Audio) | Standard | Vad den gör |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (brusreducering i SSB, neuralt nätverk RNNoise) | av | slår på rensad avlyssning i datorns hörlurar |
| Uscita per l'ascolto (cuffie del PC) (utgång för avlyssning, datorns hörlurar) | standard | datorns ljudkort eller hörlurar; **inte** ljudkortet som är anslutet till radion (det används för sändning). För uppspelningen måste den väljas, inte lämnas på standard |
| Miscela (% di audio ripulito) (blandning, % rensat ljud) | 70 | 100 = bara rensat ljud; 70 = 70 % rensat och 30 % original; 0 = bara original |
| Riserva audio (ms) (ljudbuffert (ms)) | 30 | marginal mellan ingång och utgång: högre = färre avbrott men mer fördröjning (med radions nätverksljud minst 60) |

**Ctrl+Shift+N** (eller ett klick på `NR` i nedre fältet, eller **Visualizza › Riduzione del rumore in SSB** (Visa › Brusreducering i SSB)) slår på och av den.

**Bara i telefoni.** I CW, RTTY och de digitala moderna passerar ljudet **oförändrat**: nätverket tar fasta toner för brus och tar bort dem (i proven från 0 till −50 dB beroende på nivån, alltså oförutsägbart). Datorns hörlurar fortsätter ändå att spela.

> ℹ Obs: Ingångskortet hålls öppet även av CW- och RTTY-avkodarna: Windows och macOS tillåter det alltid; på Linux krävs PulseAudio eller PipeWire (eller ALSA-enheten «default» med dsnoop), annars kan en av de två inte öppna det och programmet meddelar det.

**Vad man kan vänta sig** (mätningar med syntetisk röst filtrerad 300–2700 Hz och brus i samma band):

| Signal/brus | Blandning 70 % | Blandning 100 % |
|---|---|---|
| 20 dB | brus mellan orden −9 dB, rösten oförändrad | brus −16 dB, rösten oförändrad, vissa artefakter |
| 10 dB | brus −10 dB, röst −2 dB, förståelighet oförändrad | brus −26 dB, röst −2 dB, förståelighet något lägre |
| 5 dB | brus −10 dB, röst −4 dB | röst −6 dB: delar av ord försvinner |
| 0 dB | ingen fördel | tar bort även rösten (−14 dB) |

I praktiken: med **starka och medelstarka** signaler blir lyssnandet mycket vilsammare (bruset mellan orden försvinner); med signaler **på gränsen** sänk blandningen eller stäng av funktionen, eftersom nätverket kan ta bort även en svag röst. Därför är standardblandningen 70 %.

**Fördröjning och CPU.** Cirka 60–70 ms från ingång till hörlurar (10 ms ljudkort, 20 ms nätverket, bufferten, 10 ms utgång). RNNoise använder cirka 1–2 % av en kärna (0,12 ms per 10 ms ljud på en Xeon på 2,3 GHz) och mindre än 1 MB minne. I nedre fältet visar `NR 1,2 %` använd CPU; när man håller musen över syns fördröjning, topp, röstsannolikhet och ljudavbrott (även i diagnosfilen vid fel).

**Varför modellen från 2018.** Den senaste RNNoise-modellen (2025) tar bort SSB-röst när basen under 250–300 Hz är bortskuren, som varje SSB-filter gör (−20 dB även på ren röst); den från 2018 (RNNoise 0.1.1) lämnar den intakt. Detaljer i `native/rnnoise/README.md`.

### QTC (WAE)

I WAE-contester öppnas **QTC-sessionen** med **Ctrl+Z**; så länge den är stängd syns inte dess panel. Varje Ctrl+Z går till nästa läge: **mottagning**, **sändning**, stängd. Riktningar som reglerna inte tillåter hoppas över: i CW och SSB har en europé bara mottagning, den som är utanför Europa bara sändning. För musen finns de två knapparna **Ricevi QTC** (Ta emot QTC) och **Trasmetti QTC** (Sänd QTC) bredvid fälten, bara i WAE-contester; den aktiva är grön, ett till klick stänger sessionen.

Stationen du tar emot från, eller sänder till, är den i fältet **Nominativo** (Anropssignal) längst ner till vänster.

**Serien.** `QTC 43/8` betyder: serie nummer 43, med 8 QTC. Det första talet räknar serierna från 1 och uppåt och ges av den som sänder; det har inget att göra med löpnumren för QSO. Vid sändning sätter programmet det, vid mottagning skriver du det (eller så läser programmet det ur RTTY-texten).

**Färgerna.** Varje ruta är röd om något saknas, gul om det inte stämmer eller behöver kontrolleras, **grön när uppgiften är rimlig**: tid mellan 0000 och 2359, rimlig anropssignal, nummer med 1 till 4 siffror. Grönt betyder «skrivet på ett möjligt sätt», inte «rätt uppfattat»: en 5:a som uppfattats som 6 förblir grön. Vid mottagning förblir en anropssignal som varken finns i MASTER.SCP eller i loggen gul; är den rätt sparas raden ändå.

**Ta emot**

| Knapp | Vad den gör |
|---|---|
| Pronto (Klar) | meddelar att du är redo att ta emot (`QRV`) |
| Intest. AGN (Huvud AGN) | begär huvudet igen, alltså serie och antal QTC |
| AGN 1 … AGN 10 | begär den raden igen; när den kommer ersätter den den förra |
| AGN mancanti (AGN saknade) | begär alla saknade eller gula rader på en gång; med numren till vänster väljer du själv vilka |
| Tutto AGN (Allt AGN) | begär hela serien igen |
| Roger | bekräftar raden; i CW och SSB går det i väg av sig självt med Enter på numret |
| OK | i RTTY: den gula raden är bra som den är |
| Salva (Spara) | lägger in QTC:na i loggen och stänger |

I **CW** och **SSB** skriver du den dikterade raden och trycker **Enter** på numret: roger går ut (i CW bara `R`) och markören flyttas till nästa rad. I SSB säger du roger själv, eller låter en WAV-fil göra det, vald med högerklick på knappen. I **RTTY** fylls raderna i av sig själva från den mottagna texten (se RTTY-kapitlet).

**Sända.** När sessionen öppnas är raderna redan klara, med de äldsta QSO som ännu inte skickats: högst 10 per station, aldrig QSO med stationen själv. Ett QSO som redan skickats som QTC skickas inte igen, även om du sedan rättar dess anropssignal, tid eller nummer; i loggar gjorda med gamla versioner och i importerade loggar kan en rättelse göra att det kommer tillbaka bland dem som ska skickas: kontrollera där.

| Knapp | Vad den gör |
|---|---|
| Pronto? (Klar?) | frågar om motstationen är klar (`QRV QTC?`, i RTTY `R U QRV BK`) |
| Manda intest. (Sänd huvud) | sänder eller upprepar huvudet |
| Manda 1 … Manda 10 (Sänd 1 … Sänd 10) | sänder eller upprepar den raden; ✓ = redan sänd |
| Manda tutto (Sänd allt) | bara RTTY: huvudet, alla rader och begäran om bekräftelse |
| Manda scelte (Sänd valda) | upprepar raderna som valts med numren till vänster |
| Prepara dal log (Förbered från loggen) | sätter ihop serien på nytt |
| Salva (Spara) | lägger in QTC:na i loggen |

I CW och SSB tar man en rad i taget: Enter sänder raden och går till nästa, och du väntar på roger. I SSB läser du upp själv; har du WAV-filerna med bokstäver och siffror gör programmet det.

I RTTY sänds varje QTC **på en egen rad**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Spara mottagna QTC.** När du trycker på «Salva» (Spara), stänger panelen eller går till en annan station tittar programmet på serien:

- om den är **fullständig och läsbar** (lika många rader som huvudet anger, inget i gult) loggas den av sig själv;
- om **något saknas** frågar det, till exempel «5 rader mottagna av 10 från W1AW: spara dem eller ta bort dem?», med orsakerna: **Salva** (Spara) behåller de fullständiga raderna, **Cancella** (Ta bort) kastar dem, **Continua a copiare** (Fortsätt ta emot; även Enter och Esc) går tillbaka till serien.

Raderna hör alltid till stationen som skickar dem: om du rättar dess anropssignal följer de med, om du skriver en annan station tas de om hand först. Om programmet stängs med en öppen serie går raderna inte förlorade: när du öppnar det igen läser du «… QTC-rader från … inte sparade än: Ctrl+Z för att ta fram dem igen».

QTC:na kommer in i loggen, och poängen ökar, först när de är sparade: 1 poäng per QTC, till båda. Vid sändning kontrollerar «Salva» anropssignal, serie, tider, nummer och gränsen på 10 per station. En riktning som regelverket inte tillåter påpekas men förbjuds inte. I Cabrillo skrivs de som `QTC:`-rader.

Texterna för roger, AGN, klar och avslutning ändras med högerklick på respektive knapp.

**QTC i loggen.** Varje QTC har en egen rad i loggen, i tidsordning och i en annan färg: i kolumnen Modo (Trafiksätt) står «RQTC» (mottaget) eller «SQTC» (sänt), som i N1MM, i Nominativo (Anropssignal) stationen du utväxlade det med, i kolumnerna för utväxlingen serien, tiden, anropssignalen och numret, och längst bak «QTC ricevuto» (QTC mottaget) eller «QTC mandato» (QTC sänt). Dubbelklicka eller högerklicka för att rätta det, Del för att ta bort det (med bekräftelse); Ctrl+Shift+Z ångrar, och tar på en gång bort en serie som sparats tillsammans.

**QTC-fönstret (Alt+Q).** Öppnar ett separat fönster för anropssignalen i fältet eller, om det är tomt, för det senaste QSO:t. Som europé öppnas det i **Ricezione** (mottagning): serien har redan antalet möjliga rader (t.ex. «/10», eller «/3» om du redan tagit emot 7) och markören på serienumret, som avsändaren anger; rader över gränsen på 10 QTC per station är avstängda. I CW och SSB skriver du de dikterade raderna (Enter på numret = nästa rad); i RTTY klickar du på raderna i den mottagna texten eller klistrar in dem i fältet «Riga» (rad). **Ctrl+Enter** registrerar serien; när fönstret stängs gäller samma regler som för panelen. Utanför Europa (eller när du väljer «Invio» – sändning) förbereder fönstret nästa serie ur **kön** av QSO som ännu inte skickats: högst 10, aldrig QSO med stationen själv, inom de QTC som återstår med den, med serienumret efter det senast skickade; **Trasmetti serie** (sänd serien) skickar den (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (markera som skickade) registrerar den och förbereder nästa.

**Påminnelse.** Efter ett QSO med en station som fortfarande kan ge dig QTC visas «QTC? 3 ancora possibili con W1AW» (ytterligare 3 möjliga med W1AW); **Shift+Alt+Q** sänder «QTC?» i CW eller RTTY (i telefoni frågar man med rösten). När du skriver en anropssignal anger raden under fälten «QTC: 7 ricevuti, 3 ancora possibili» (7 mottagna, ytterligare 3 möjliga).

**QTC-riktning.** CW och SSB: bara från utomeuropeiska till europeiska stationer. RTTY: DARC:s regler (§12) säger «Only QTC traffic must be performed between different continents», alltså mellan stationer på olika kontinenter; för en europé är det samma sak som «bara med resten av världen». En europé kan alltså i RTTY utväxla dem med hela världen utanför Europa, men reglerna tillåter till exempel också Japan–USA: programmet följer reglerna.

**Multiplikatorvikt.** I WAE är ett nytt land värt ×4 på 80 m, ×3 på 40 m och ×2 på 20, 15 och 10 m: raden under fälten och band map visar det («+4 molt.»). För européer räknas W, VE, VK, ZL, ZS, JA, BY, PY och asiatiska Ryssland per anropsområde: en portabel K1ABC/6 räknas för området efter snedstrecket (W6).

## 10. Radio, PTT, TUNE, nätverksradio, slutsteg, rotorer

Allt ställs in i **Impostazioni › Radio, keyer e audio…** (Inställningar › Radio, keyer och ljud…); med OK startar anslutningen om direkt. Varje fält beskrivs i kapitel 15.

### Anslutning av radion

| Anslutning | Användning |
|---|---|
| nessuna radio (ingen radio) | frekvens och trafiksätt ändras manuellt |
| porta COM / USB (Hamlib) (COM/USB-port) | Hamlib inuti YA-CONTEST. Med **Porta condivisa** (Delad port) öppnar YA-CONTEST porten och Hamlib går via en intern brygga: CAT, PTT, CW och FSK kan ligga på samma port (t.ex. IC-7300) |
| Icom in rete LAN (Icom via LAN) | RS-BA1-protokollet, som wfview: YA-CONTEST gör UDP-inloggningen och Hamlib talar CI-V via den lokala bryggan |
| Kenwood TS-890 / TS-990 in rete LAN (via LAN) | KNS: YA-CONTEST gör inloggningen och Hamlib talar CAT via den lokala bryggan |
| rigctld esterno (extern rigctld) | Hamlibs tjänst (daemon), på den angivna adressen (standard 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (fjärrserver) | stationens radio via en IP-TRX-CTRL-server bredvid radion: CAT, PTT, CW och ljud krypterade i nätverket (se «Fjärrstation med IP-TRX-CTRL») |

Listan över radioapparater kommer från det inlästa Hamlib-biblioteket (annars från `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache överst, sedan övriga märken. Skriv de första bokstäverna för att söka. Talet inom parentes är Hamlib-modellen.

Om radion inte svarar, eller om USB-kabeln lossnar, försöker programmet igen av sig självt: när radion är tillbaka behöver du inte öppna inställningarna igen. Den avlästa frekvensen visas i remsan; radions trafiksätt ändrar programmets trafiksätt (i en contest med bara FT8/FT4, eller med WSJT-X aktivt, räknas DATA/USB som FT8/FT4). Programmet minns den senaste frekvensen på varje band och trafiksätt. Om radion avvisar en frekvens (ett band den inte har, en gräns som överskrids) återgår skärmen och loggen till den verkliga.

**DATA betyder.** Många radior använder läget DATA (USB-D, LSB-D) både för RTTY och för röstmeddelanden från datorn. I **Impostazioni › Radio, keyer e audio…** (Inställningar › Radio, keyer och ljud…) väljer du vad det ska betyda för loggen: **secondo il contest** (enligt contesten; standard), **RTTY** eller **SSB**. «Enligt contesten» betyder SSB i contester med telefoni och utan vare sig RTTY eller digitala trafiksätt, RTTY i de övriga. Med SSB stannar radion i DATA.

**CAT borta.** Om radion inte längre svarar blir frekvensen röd med texten «CAT borta» och loggen fortsätter med den senast avlästa. Vid första QSO:t frågar ett fönster «På vilket band var QSO:t med …?»: ← → ändrar bandet, ↑ ↓ trafiksättet, Enter bekräftar, Esc lämnar det som det är; sedan frågar det inte mer förrän CAT kommer tillbaka. QSO som görs så har «⚠» i kolumnen Banda (Band) och hamnar bland dem som ska granskas (kapitel 5). När CAT kommer tillbaka följer skärmen radion igen. Det stängs av med **Se il CAT cade** (Om CAT faller bort, kapitel 15).

**IC-9700: MAIN och SUB.** Programmet arbetar med MAIN, som är den som sänder. När du byter band från radions panel, och vid anslutningen, kan **ascolto 432,200 ?** (lyssning) visas: det är ännu inte känt om du har valt SUB eller om det är MAIN som har bytt band.

- **Programmet kontrollerar det självt** innan det sänder, ger ett nummer eller loggar: det går ett ögonblick till MAIN och tillbaka till SUB.
- Om MAIN är på ett annat band går meddelandet inte iväg och QSO:t loggas inte. Logg, nummer och rotor går över till det bandet: titta på numret och upprepa.
- Om radion redan sänder, eller inte svarar, sänds ingenting och ingenting loggas: släpp PTT och upprepa.
- **Ett klick på «ascolto»** (lyssning) avgör det direkt: därefter är MAIN på den frekvens du lyssnar på.

> ⚠ Varning: Med PTT för hand kan programmet inte kontrollera i förväg. Efter ett bandbyte från panelen klickar du på **ascolto** (lyssning) och sänder sedan: till dess är slutsteg och rotor kvar på det tidigare bandet.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (upp till ±9900 Hz), visas i radions status.

**Eget filter för varje trafiksätt.** När trafiksättet ändras, från programmet eller på radion, skickar YA-CONTEST filterbredden för det trafiksättet till radion: som standard 600 Hz i CW, 250 Hz i RTTY, 2400 Hz i SSB. **Ctrl+Shift+F** (eller ett klick på «Filtro … Hz» (Filter … Hz) i fältet längst ned) växlar mellan smalt och brett; om du ändrar filtret på radion behålls ditt val till nästa byte av trafiksätt. Varje radio har sina egna bredder: väljer den en som är smalare än den begärda provar programmet nästa större. Under sändning rörs inte filtret; i AM och FM behålls radions eget. Det fungerar med Hamlib (kabel och nätverk), rigctld och IP-TRX-CTRL, om radion tillåter det.

**RTTY-filter och toner.** I FSK (radion i trafiksättet RTTY) centrerar radion själv filtret på sin egen mark. I AFSK står radion i LSB-data och dess filter är centrerat på 1500 Hz: med mark 2125 skulle ett filter på 250 Hz skära bort tonerna, så programmet begär den bredd som rymmer dem (1700 Hz). För att verkligen få 250 Hz i AFSK använder du mark **1415** med shift 170: då hamnar tonerna mitt i filtret.

### Nätverksradio med LAN-ljud

För Icom och Kenwood via nätverk anger du radions IP-adress, port (0 = standard: Icom 50001, Kenwood 60000), användare och lösenord. Med **Audio dalla rete** (Ljud från nätverket) går mottagningen (CW, RTTY, vattenfall) och sändningen av AFSK, röstmeddelanden och TUNE via LAN, utan ljudkort. Icom: radions ljudström (port 50003). Kenwood: VoIP KNS (UDP-port 60001; i radions meny ska modulationskällan stå på LAN).

> ⚠ Varning: Nätverksljudet är ännu inte provat: formaten är hämtade från wfview och open890. Med Kenwood vägrar radion anslutningen om ett annat program (ARCP-890) är anslutet till radion.

**Som i IP-TRX-CTRL.** Den direkta anslutningen till nätverksradior använder några lösningar från IP-TRX-CTRL (av IC8TEM):
- Icom: i begäran om strömmar skickas alltid radions fullständiga identitet (16 byte), som i IP-TRX-CTRL och MSHV-IC8TEM: det behövs för IC-7300MK2;
- Icom: ljud begärs aldrig med 24 kHz (radiorna godtar den kombinationen men skickar sedan inget ljud): 16 eller 48 kHz används;
- Icom: **radions spektrumskop** (CI-V-kommando 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) kommer via nätverkets CI-V-ström och blir panadaptern: i **Impostazioni › Radio › Panadapter › Sorgente** (Inställningar › Radio › Panadapter › Källa) väljer du «Spettro della radio» (Radions spektrum). Skopets rader når inte Hamlib. Om radion slutar skicka dem (ändringar i skopets inställningar) slår programmet på dem igen efter 5 sekunder;
- Kenwood TS-890S: ljudet till radion skickas dämpat (0,09, mätning från open890rc som IP-TRX-CTRL tagit över), eftersom radion når fullt utslag långt före full PCM. Kontrollera ALC första gången.

### Fjärrstation med IP-TRX-CTRL

Med **IP-TRX-CTRL** (program av IC8TEM) fungerar en dator bredvid radion som **server**: den styr radion (Hamlib, Icom eller Kenwood via nätverk, TCI) och skickar dess ljud. Med anslutningen **IP-TRX-CTRL (server remoto)** (fjärrserver) tar YA-CONTEST platsen för IP-TRX-CTRL:s grafiska klient: det talar direkt dess protokoll, så **inga virtuella serieportar behövs** och inga program däremellan. Loggern finns på operatörens dator, radion hemma eller på klubben.

**Vad som går över.**
- **CAT**: frekvens, mode, split (VFO B). Fjärrradions frekvens är programmets vanliga frekvens: band map, logg, kluster och RadioInfo UDP till banddekodrar följer fjärrradion.
- **PTT**: från programmet (makron, röstmeddelanden, TUNE, manuell PTT); YA-CONTEST förnyar den var 250:e ms och servern släpper den själv efter 1 sekund utan förnyelse (förbindelsen bröts under sändning). Datorns PTT-metod (DTR/RTS, VOX) spelar ingen roll här: PTT går alltid via servern.
- **CW**: makron och inskriven text skickas som text, med YA-CONTEST:s hastighet. Servern sänder den med metoden som valts där (radions keyer via CAT eller nyckling på DTR/RTS): YA-CONTEST behöver inte veta det. I statusraden (tipset vid «Remoto…») och i inställningarna syns hur servern arbetar, till exempel «PTT CAT · CW via CAT».
- **Ljud i hörlurarna**: mottagningen kommer komprimerad (Opus, 16 kbit/s, 8 kHz) och går till CW- och RTTY-avkodarna, vattenfallet och **hörlurarna som är anslutna till datorn** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC — Inställningar › Radio › IP-TRX-CTRL › Datorns hörlurar). Med brusreduceringen på (Ctrl+Shift+N) går det genom RNNoise i SSB, AM och FM.
- **Mikrofon och meddelanden**: i SSB, AM och FM går datorns mikrofon till radion under PTT; röstmeddelanden (WAV), AFSK och TUNE går via nätverksljudet och har företräde framför mikrofonen.
- **Panadapter** (bredbandsström, valfri): radions spektrum, om servern tillhandahåller det (på servern: Impostazioni › Panadapter). Panadapterns källa: «Spettro della radio» (Radions spektrum).

> ⚠ Viktigt: Fjärrradions ljud hörs bara i hörlurar eller högtalare **anslutna till datorn**. Radion är långt borta: dess hörlursuttag och högtalare finns på stationen.

**Fjärradions reglage.** I panelen under radioremsan finns, så länge servern är ansluten:
- **ATU**: radions antenntuner, inkopplad eller bortkopplad (server 0.6.3 eller senare; nedtonad om radion inte anger någon);
- **FIL**: filterbredden som radion verkligen har; klicka för att ändra den;
- **Häv SWR-spärr**: visas när servern har stoppat sändningen på grund av högt SWR. Kontrollera antennen och häv sedan spärren.

Om tunern är tillgänglig startar knappen **TUNE** avstämningen på fjärradion. Med server **0.6.3** kan avstämningen spärra sändningen i några minuter: uppdatera servern till 0.6.4. Fjärrstationens rotorer beskrivs i avsnittet «Rotorer» (server 0.6.5 eller senare).

**Ingen QSY under sändning.** Medan man sänder (programmets PTT eller radion sänder enligt servern) ändras inte frekvens, mode och split: programmet säger det med en varning. Servern vägrar också (IP-TRX-CTRL:s alternativ «inga frekvensbyten under sändning»).

**Förbered servern (en gång).**
1. Installera IP-TRX-CTRL på radions dator (version 0.3.6 eller senare; 0.5.4 provad) och ställ in det som **server** med radio och ljud.
2. I **Impostazioni › PORTE APERTE SUL ROUTER** (Inställningar › Öppna portar i routern) väljer du två fasta portar, **Controllo** (Styrning, TCP) och **Audio** (Ljud, TCP och UDP), och trycker på **Usa queste porte** (Använd dessa portar). Utan fasta portar väljer servern nya vid varje start och YA-CONTEST skulle inte känna till dem.
3. Utifrån: vidarebefordra de två portarna i stationens router till serverdatorn (eller använd en VPN). I det lokala nätet behövs inget.

**Anslut YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Inställningar › Radio, keyer och ljud › Anslutning): «IP-TRX-CTRL (server remoto)».
2. Fliken **IP-TRX-CTRL**: serverns adress (IP, namn eller VPN-adress), styrport och ljudport.
3. **Abbinamento** (Parkoppling), bara en gång: öppna «Abbina un nuovo client» (Parkoppla en ny klient) på servern och skriv in **det 10-siffriga numret** i YA-CONTEST (gäller 10 minuter), sedan **Abbina** (Parkoppla). Alternativt serverns **fasta 12-siffriga kod**, om den är aktiv (klienter som parkopplats så startar oftast i **endast lyssning**: de aktiveras på servern). Jämför det visade fingeravtrycket (t.ex. «BA7E 5C3B AB82 5F24») med serverns, sedan **OK**.
4. Välj datorns hörlurar och mikrofon och **Flusso a banda larga** (Bredbandsström).

Den automatiska sökningen efter servern via MQTT-mäklare, portcykeln och UPnP i IP-TRX-CTRL:s grafiska klient finns inte i YA-CONTEST: adress och portar skrivs in för hand.

**Flusso a banda larga: Automatico / Sempre / Mai.** (Bredbandsström: Automatiskt / Alltid / Aldrig) Kommandon och ljud i hörlurarna går alltid fram; panadaptern (och lite bättre ljud till radion, Opus 24 i stället för 16 kbit/s) bara om förbindelsen klarar det.
- **Automatico** (Automatiskt, rekommenderas): varannan sekund mäter programmet fördröjning (ping), jitter och ljudförlust samt hur stor del av det väntade ljudet som kommer fram. Om förlusten två mätningar i rad överstiger 3 %, jittret 40 ms, fördröjningen 400 ms eller mindre än 85 % av ljudet kommer fram, **pausas** bredbandet: bara kommandon och ljud i hörlurarna finns kvar. Det kommer tillbaka efter 10 sekunder med god förbindelse (förlust under 1 %, jitter under 20 ms, fördröjning under 250 ms); varje ny paus fördubblar väntetiden (upp till 2 minuter), så att panadaptern inte kommer och går. Det är samma gränser som i IP-TRX-CTRL 0.6.0.
- **Sempre** (Alltid): panadaptern går även med dålig förbindelse (kan ta bandbredd från ljudet).
- **Mai** (Aldrig): bara kommandon och ljud i hörlurarna (långsamma mobila förbindelser, betalda per datamängd).

I **statusraden** visas «Remoto: banda larga» (bredband) eller «Remoto: solo comandi e audio» (bara kommandon och ljud, markerat), med mätvärdena i tipset; i panadaptern, tills spektrumet kommer, orsaken («banda larga sospesa, collegamento instabile»: bredband pausat, instabil förbindelse).

**Andra klienter.** En IP-TRX-CTRL-server låter en operatör i taget sända. Om någon redan är där får YA-CONTEST «server occupato» (servern upptagen) och försöker själv igen var 30:e sekund, eller går in i **endast lyssning** (ljud och radio, ingen sändning). Om den lokala operatören sänder vid radion spärrar servern fjärrsändning några minuter och säger det.

**Säkerhet.**
- All trafik (kommandon, ljud, spektrum) krypteras med **AES-256-GCM**; varje session får nya nycklar (ECDH P-256-utbyte autentiserat med parkopplingsnyckeln: den som stal nyckeln kunde inte dekryptera tidigare inspelade sessioner).
- **Parkopplingsnyckeln** ligger i YA-CONTEST:s inställningar (impostazioni.json och dess kopior `.buona` och `.illeggibile`) liksom lösenorden till radior och tjänster: ge inte de filerna till andra. För att ta bort åtkomsten: på servern «togli l'accesso» (ta bort åtkomsten) för den klienten, i YA-CONTEST «Dimentica» (Glöm).
- Nummer och nycklar hamnar aldrig i loggfilerna: i `diagnosi/remoto.log` finns bara tillstånd och mätvärden för förbindelsen.
- Serverns **fasta kod** är bekväm men mindre säker än det tillfälliga numret: ge den bara till personer du litar på. Servern stänger av parkoppling efter för många felaktiga koder.
- Serverns portar som är öppna mot internet tar bara emot parkopplade klienter; med en VPN behöver de inte öppnas.
- CW och PTT bestäms alltid av servern: längsta sändningstid, SWR-skydd (sändning spärrad vid högt SWR, upplåsning från servern), lokal operatör har företräde.

### SDRplay vid CW-mottagning och diversity

Som i NBMODES-IC8TEM kan en SDRplay-mottagare (RSP1A, RSPdx, RSPduo…) stödja radion vid CW-mottagning. Det krävs SDRplays API, som installeras från SDRplays webbplats: det ingår inte i YA-CONTEST. Det slås på i **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Inställningar › Radio, keyer och ljud… › SDRplay vid CW-mottagning), med CW-avkodaren påslagen.

- SDR:en följer radions frekvens av sig själv. Dess mitt ligger 25 kHz vid sidan av signalen, så att störningen i mitten inte täcker den.
- **LO lock** (på som standard, som knappen LO LOCK i SDRuno): SDR:ens mitt (LO) står still och bara kanalen flyttas; den centreras om bara när frekvensen lämnar det mottagna bandet. Av: den centreras om även när signalen närmar sig mitten.
- Ur IQ-datan tas CW-kanalen fram, med filtret lika brett som radions och på samma ton (pitch).
- **Diversity** på: radio och SDR arbetar tillsammans. Programmet mäter hela tiden fördröjningen mellan de två (ljudkort mot USB) och kompenserar för den; var 10:e ms lyssnar avkodaren på mottagaren med bäst signal, och växlar på under en femtedels sekund när en av de två får fading. På CW-raden syns vem som tar emot, signal/brus-förhållandet för båda och fördröjningen.
- Diversity av: avkodaren lyssnar bara på SDR:en.

> ℹ Obs: Diversity arbetar med radions ljud från ljudkortet. Med nätverksradioer (LAN-ljud) kan SDR:en användas ensam.

**TCI och ExtIO.** Det finns fyra I/Q-källor för panadaptern och skimrarna: SDRplay, IC-7610 (se nedan), TCI och ExtIO. De väljs i **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Inställningar › Radio, keyer och ljud… › Panadapter › I/Q-källa).

- **TCI (SunSDR och kompatibla)**: I/Q kommer från ExpertSDR via nätverket, utan andra program. Aktivera TCI i ExpertSDR, kontrollera **Indirizzo TCI** (TCI-adress) och välj sedan **TCI: ricevitore** (TCI: mottagare; 0 = den första) och **TCI: larghezza dell'I/Q** (TCI: I/Q-bandbredd; 48, 96, 192 eller 384 kHz). Spektrumets mitt är den som är inställd i ExpertSDR; YA-CONTEST flyttar den bara om radions frekvens hamnar utanför det mottagna bandet. Om anslutningen bryts försöker programmet igen av sig självt.
- **ExtIO (DLL:er för Winrad/HDSDR, endast Windows)**: skriv sökvägen till tillverkarens DLL, 32 eller 64 bitar, i **ExtIO: DLL del ricevitore** (ExtIO: mottagarens DLL). DLL:en ingår inte i YA-CONTEST och körs i ett separat program: om den hänger sig fortsätter loggen. **ExtIO: finestra della DLL** (ExtIO: DLL:ens fönster) visar dess reglage (förstärkning, antenn, samplingsfrekvens); inställningarna sparas till nästa gång.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Visa › Panadapter (SDRplay / IC-7610)…) öppnar ett eget fönster (det kan flyttas till en annan skärm) med spektrumet (överst) och vattenfallet (nederst) för hela bandet som SDR:en tar emot (192 kHz som standard), även utanför CW: om SDR:en inte redan är på slås den på för panadaptern. Fönstret öppnas bara när du väljer det: om den valda källan saknas används radions spektrum eller, om det inte finns, dess ljud.

- skalan överst är i den verkliga frekvensen, även med transvertrar (radions eller SDR:ens);
- den **orange linjen** är radions frekvens; under musen visar en streckad linje frekvensen i punkten;
- **klick** på en signal: radion går till den frekvensen (med radions transverter, till rätt MF);
- **zoom**: breddmenyn (**allt**, 100, 50, 20, 10, 5 eller **3 kHz**) drar ihop spektrumet kring radions frekvens; även med **+ / −** eller **Ctrl + mushjul**. Under cirka 30 kHz, med en SDR eller med I/Q från IC-7610, räknas spektrumet om finare och två CW-stationer med 50 Hz mellanrum syns åtskilda; med ett spektrum som radion redan har tagit fram förstoras bara bilden. Vyn följer radion och den valda bredden ligger kvar;
- **mushjul**: skalans dynamik (från 20 till 100 dB); **Shift + mushjul**: basnivå;
- med **LO lock** på står fönstret stilla medan radion flyttar sig inom det mottagna bandet; det flyttas bara när frekvensen lämnar kanterna.

**Split från panadaptern.** **Högerklick** på en punkt i spektrumet: radion sänder på den frekvensen och står kvar på mottagning där den är (split med VFO B, via Hamlib eller rigctld). Sändfrekvensen är den **röda streckade linjen** (med «TX» och frekvensen längst ner och i den övre raden). För att slå av split: **högerklick på den röda linjen** eller knappen **Split off**. Om sändning i fyrsegmenten är spärrad (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Inställningar › Radio, keyer och ljud… › Transverter › Fyrar)) avvisas split i de segmenten med en varning; i split kontrollerar fyrspärren sändfrekvensen, inte mottagningsfrekvensen. Ingen split under sändning.

**Spottar på spektrumet.** Clusterspottarna visas ovanför spektrumet på sin frekvens, som i band map: anropssignal i färg efter status (multiplikator, dubblett överstruken, ny), etiketter fördelade på flera rader så att de inte överlappar (de som inte får plats blir ett streck på frekvensen). **Klick på anropssignalen** = QSY, anropssignal i fältet och S&P, som i band map; musen över etiketten visar vem som spottade och kommentaren. Rutan **Spot** i raden döljer dem.

**VHF-contester: ON4KST-chatt och cluster.** Med modulen **YA-CONTEST-VHF** öppen och ansluten till ON4KST-chatten når meddelanden med en frekvens i contestbandet («QRV 144.300», «cq 144,050 cw», «144300», även förkortningen «.370», som gäller i aktuellt band) fram till panadaptern: stationen visas på spektrumet med **lila** etikett och en ram. I VHF-contester (band från 50 MHz och uppåt) finns till höger en **kolumn** med ON4KST-meddelandena med frekvens (märkta KST) och bandets clusterspottar, de senaste överst; ett klick på en rad = QSY och anropssignal i fältet. Rutan **Elenco** (Lista) visar eller döljer den. Om du inte vill att chattexten ska flytta stationer, stäng av **Känn igen frekvenser som anges i meddelanden** i VHF-modulens inställningar.

**Hastighet, medelvärde och färger.** I panadapterns rad, och i **Impostazioni › Radio, keyer e audio… › Panadapter** (Inställningar › Radio, keyer och ljud… › Panadapter):

- **righe/s** (rader/s): vattenfallets hastighet (från 2 till 40 rader per sekund);
- **media** (medelvärde): spektrumet medelvärdesbildas över ungefär N rader (1 = inget): en lugnare linje gör svaga signaler lättare att se;
- vattenfallets **colori** (färger): **blu notte** (nattblå) (standard) och **NBMODES default**, samma som i NBMODES-IC8TEM, sedan klassisk, eld, grå, fosfor, regnbåge; spektrumlinjen är grön som i NBMODES-IC8TEM.
- **scala fissa** (fast skala) (anpassar sig inte själv): **basnivån** (dB) är vattenfallets mörkaste färg och spektrumets botten, **dynamiken** (dB) går från basnivån till den ljusaste färgen. **base − / base +** (eller **Shift + mushjul**) flyttar basnivån, **mushjulet** ändrar dynamiken; **base = rumore** (bas = brus) lägger en gång basnivån strax under det nuvarande bruset, sedan ligger den fast. Rutan **Auto** (av som standard) låter basnivån följa bruset. Nivå och dynamik sparas.

Vid öppning fylls vattenfallet uppifrån: nedanför finns palettens lägsta färg tills historiken når botten. Med rutan **Alltid synlig** öppnas panadaptern igen av sig själv med programmet, på samma plats, och ligger över huvudfönstret. **Visa › Logg överst och spektrum nederst** placerar de två fönstren ovanför varandra över hela skärmen (det krävs en skärm som är minst 1000 punkter hög).

**CW-skimmer.** På HF och VHF, i contester som har CW och med alla fyra I/Q-källorna, avkodar YA-CONTEST, så länge SDR:en tar emot (panadapter öppen eller CW-mottagning från SDR:en), själv CW i hela det mottagna bandet: den hittar de smala bärvågorna över bruset (de starkaste först, som standard upp till 24 samtidigt), avkodar var och en med den klassiska avkodaren och tar fram anropssignalerna. **På VHF behöver ingen ropa CQ:** även anropssignaler som lästs inne i en förbindelse rapporteras, också om du med antennen vriden åt ett annat håll bara hör den ena av de två. Då kan du vrida antennen och försöka köra en av dem. På HF kommer den som svarar en annan station inte med i band map. Valet finns i **Filtri › Skimmer: anche chi è in QSO** (Filter › Skimmer: även de som är i QSO, kapitel 11). Den som ropar har en **fylld** romb och texten «CQ»; den som är i förbindelse har en **ihålig** romb och «in QSO» (i QSO) (man vet inte alltid vem av de två som sänder: «IK1ABC 599012» sägs av motstationen till IK1ABC). Varje anropssignal **verifieras**: är den känd (MASTER.SCP, lokatordatabaser, logg, band map, ON4KST-chatten) kommer den med direkt; är den okänd kommer den med bara om den har lästs två gånger eller ropar CQ, och den har «?» tills den hörs igen efter mer än en minut. Felaktiga kopior av en redan verifierad station på samma frekvens kastas bort. Lokatorn som sänds direkt efter hamnar bredvid (SKM JN45). Skimmerspottar har en **ljusblå romb** (fylld eller ihålig) före anropssignalen och «SKM» med hastigheten till höger; i panadaptern har etiketten en streckad ram och i sidokolumnen förkortningen SKM. Frekvensen är bärvågens verkliga (med transvertrar). Anropssignaler som slutar på **/B** är **fyrar**, och det är även alla avkodningar i fyrsegmenten (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): i **bärnsten**, kursivt, med ordet «beacon»; de är varken nya eller multiplikatorer, Ctrl+Upp/Ned hoppar över dem och klicket tar bara radion dit för att lyssna, utan anropssignal i fältet. Detsamma gäller fyrar som kommer från klustret: de känns igen på /B, på segmentet eller på ordet «beacon» i kommentaren. Om den är avstängd **slås den på av sig själv** när CW-signaler syns i spektrumet (**CW-skimmer automatiskt** i inställningarna); stänger du av den för hand förblir den avstängd till nästa start. Rutan **Skimmer CW** (CW-skimmer) i panadapterns rad slår på eller av den (bredvid: öppna kanaler och hittade anropssignaler); i **Impostazioni › Radio, keyer e audio… › Panadapter** (Inställningar › Radio, keyer och ljud… › Panadapter) finns också antalet **kanaler** och **minsta SNR** (10 dB som standard, mätt i kanalen på ungefär 100 Hz). Avkodningen klarar bra signaler från ungefär 6 dB över bruset i 500 Hz; därunder, eller med kraftig QSB och oregelbunden handnyckling, kan den tappa tecken eller läsa fel: en anropssignal med «?» i band map är kanske fel (den finns inte i MASTER.SCP men en liknande gör det).

**Röster på SSB.** Med panadaptern öppen, i contester med SSB, känner programmet av i spektrumet var någon talar, utan att lyssna på rösten, och sätter **SSB?** på band mapen vid den frekvensen. När det upptagna området når 1500 Hz tilldelas frekvensen SSB: markeringen blir **SSB**, med bredden bredvid, och i spektrumet syns den upptagna delen. Ett klick (eller Ctrl+↑/↓) ställer radion där, utan att skriva något i fältet. Markeringen säger inte vem det är. Inom 500 Hz från en station som redan körts i S&P och setts för mindre än en halvtimme sedan blir den grå, «kanske IK2ABC»: Ctrl+↑/↓ hoppar över den, ett klick går dit ändå, eftersom det kan vara en annan. Det grå stängs av i menyn **Filtri** (Filter). Den försvinner 20 sekunder efter senaste rösten och kommer tillbaka om någon talar igen. Den stängs av med **Filter › Markera röster som syns på panadaptern (SSB?)**; sekunderna ändras i **Inställningar › Nätverk… › Band map**. Det krävs signaler cirka 6–10 dB över bruset och ett spektrum som är minst 12 kHz brett; frekvensen stämmer inom cirka 100–200 Hz. Fungerar även från VHF-modulens panadapter.

**RTTY-skimmer.** Med samma fyra källor hittar den, i contester som har RTTY, tonpar med 170 Hz skift och avkodar upp till 8 stationer samtidigt med 45,45 Bd. Anropssignalerna går till band map enligt samma regler som för CW-skimmern och med kommentaren «RTTY». Spottens frekvens är **mark**-tonens: med ett klick går radion till rätt ställe både i FSK och i AFSK på LSB. Den slås på och av separat med rutan **Skimmer RTTY** (RTTY-skimmer), i panadapterns rad eller i inställningarna.

**Radions spektrum med Kenwood och Yaesu.** Med källan «Spettro della radio» (Radions spektrum) visar panadaptern radions spektrumskop även för dessa modeller. CAT fungerar som förut.

- **Kenwood TS-890S och TS-990S via nätverket**: det räcker med LAN-anslutningen. Det är den snabbaste vägen.
- **Kenwood TS-890S och TS-990S via USB**: det krävs delad port (intern brygga) och 115200 baud, både i radion och i inställningarna. TS-890S skickar ungefär en rad per sekund: det duger för att titta på bandet, inte för skimmern. Spektrumet måste vara påslaget på radion; stäng av EXPAND på TS-890S.
- **Yaesu FT-710**: spektrumet kommer ut genom samma USB-kabel, men FTDI:s bibliotek **D2XX** och **LibFT4222** behövs. Du laddar ner dem från FTDI:s webbplats (de ingår inte i YA-CONTEST) och anger mappen i **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: FTDI-bibliotek). Ställ **SCU-LAN10** på ON i radion (OPERATION SETTING › GENERAL), stäng av den, slå på den igen och dra sedan ur och sätt i USB-kabeln. Det kommer ungefär 11 rader per sekund.
- **Yaesu FTDX10 och FTDX101**: spektrumet kommer inte ut genom USB-kabeln. Det behövs en adapter på det bakre ACC-uttaget, till exempel den från projektet Yaesu_ACC_Spectrum av MM5AGM. Välj dess port i **Yaesu: porta dell'adattatore** (Yaesu: adapterns port): den är en annan än CAT-porten. Det kommer 25 rader per sekund; på FTDX101 visas mottagaren Main.
- **Yaesu FTX-1 och FT-991**, **Kenwood TS-590**: de skickar inte spektrumet till datorn. Nätverksboxen SCU-LAN10 stöds inte.

> ⚠ Varning: dessa källor har testats med simulerade radior och, för Yaesu, med inspelningar från riktiga radior, ännu inte med en ansluten radio. Kontrollera att en signal med känd frekvens hamnar på rätt plats.

**CW-skimmer från spektrumskopet (beta).** För radior som visar spektrumet men inte låter dig lyssna på det, som IC-7300. Utan SDR läser den CW från skopets rader: Icom med skopet via USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom via nätverket, IP-TRX-CTRL eller de Kenwood- och Yaesu-radior som anges ovan. Välj källan «Spettro della radio» (Radions spektrum): skimmern slås på av sig själv när spektrumet är bredare än 3 kHz, och slås av med rutan **Skimmer CW dallo scopio (beta)** (CW-skimmer från spektrumskopet). Med Icom via USB krävs «Porta condivisa» (delad port, intern brygga), 115200 baud och i radion **CI-V USB Port** på «Unlink from [REMOTE]». Med DeepCW är den högsta läsbara hastigheten ungefär ett ord per minut för varje rad per sekund (med 25 rader ungefär 25 ord per minut); med den klassiska avkodaren, den enda på Windows 7, ungefär hälften. Bredvid rutan visas hur många rader per sekund som kommer in och den högsta hastigheten.

**SDR på radions IF-utgång.** Vissa radior har en IF-utgång för en SDR: Elecraft K3 på 8215 kHz. Välj SDRplay eller ExtIO som källa, kryssa i **SDR sulla presa IF della radio** (SDR på radions IF-utgång) och skriv frekvensen i **IF della radio (kHz)** (radions IF, kHz). SDR:en står kvar på IF även när du gör QSY: det är programmet som räknar ut de verkliga frekvenserna. Ett klick i spektrumet flyttar radion med rätt skillnad, och skimrarnas spottar har stationernas verkliga sändningsfrekvens.

- **Verso dello spettro sulla IF** (Spektrumets riktning på IF): om en station högre upp än radion syns nedanför, välj motsatt riktning;
- **Tara qui** (Kalibrera här): radion flyttar IF lite beroende på trafiksätt och filter. Ställ in en stark station noga (i SSB och RTTY en bärvåg, på nollsvävning) och tryck på **Tara qui** i panadapterns rad: programmet mäter skillnaden och sparar den för det trafiksättet. Korrektionerna kan också skrivas in för hand i inställningarna.

**Icoms IF på 12 kHz (beta).** IC-7300, IC-7300MK2, IC-705 och IC-9700 kan skicka en IF på 12 kHz över USB-kabeln i stället för ljudet. Med källan «IF 12 kHz di una Icom sul cavo USB» (IF 12 kHz från en Icom på USB-kabeln) syns och avkodas ungefär 10 kHz runt radions frekvens. Den här utgången ligger efter filtret, som är smalt i CW: därför tar radion emot i **AM** och går tillbaka till **CW** vid varje meddelande, sedan åter till AM. Meddelandet startar därför med en liten fördröjning. CW lyssnar man på i datorns hörlurar, inte från radion. När du lämnar CW eller stänger panadaptern återgår radion till hur den var.

**IF slås på och av med trafiksättet.** När du går till CW läser programmet i radion om USB-utgången redan står på IF och ändrar den bara om det behövs. När du lämnar CW ställer det tillbaka den till ljud (AF) och kontrollerar att radion har gjort det. Tillbaka i CW slås IF på igen av sig själv. Om programmet stängdes fel och radion blev kvar i AM ställer det tillbaka den till CW vid nästa start och talar om det. Med **Icom IF 12 kHz: anche in RTTY (beta)** gäller allt detta även RTTY.

**Vem som ropar dig i split.** På HF, i RUN och med split på, visar kolumnen **Elenco** i panadaptern vem som ropar dig: signal, frekvens och styrka. Först multiplar och nya; redan körda står i grått längst ner. Med ett klick lyssnar du där och signalen hamnar i fältet; sändningen ligger kvar. Skimmern måste vara på.

**Radions ljud.** Visar bara filtrets cirka 3 kHz. Det är reservlösningen när allt annat saknas; där arbetar ljudskimmern (kapitel 7).

**Om den valda källan saknas eller stannar** går panadaptern själv över till reservlösningen. När källan kommer tillbaka meddelar programmet det och stoppar panadaptern: tryck på **Riapri con…** (Öppna igen med…) i raden när det passar dig.

> ⚠ Varning: IF-utgången och IF på 12 kHz har bara provats med simulerade signaler och radior. Vid första provet, kontrollera att en station med känd frekvens hamnar på rätt plats.

När fönstret stängs slås SDR:en av, om den inte behövs för CW.

### IC-7610: I/Q från USB 3-porten för panadapter och skimmer

IC-7610 har på baksidan ett **USB 3**-uttag som skickar mottagarens I/Q: 1,92 miljoner sampel per sekund, alltså cirka **±960 kHz** runt radions frekvens. YA-CONTEST kan använda det i stället för en SDRplay som källa för **panadaptern** och **CW- och RTTY-skimrarna**: samma spektrum, vattenfall, spotetiketter, klick = QSY, högerklick = split, zoom. På HF syns nästan ett helt band; på VHF, med radion på en transverters MF, visar skalan de verkliga frekvenserna (144 MHz, inte 28 MHz) tack vare radions transverterinställning (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…**, Inställningar › Radio, keyer och ljud… › Transverter › Tabell per band…). Med IC-7610 arbetar skimrarna inom cirka ±200 kHz runt radions frekvens (deras I/Q reduceras till 480 kS/s för att inte belasta datorn). CW-kanalen i diversity förblir bara SDRplay:s.

**Vad som behövs.**

- **FTDI:s D3XX-drivrutin** (IC-7610:s USB 3-uttag är ett FTDI FT60x-chip, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Användaren installerar den från FTDI:s webbplats (sidan «D3XX drivers»): på Windows FTD3XX.dll, på Linux libftd3xx.so, på macOS libftd3xx.dylib. **Den ingår inte i YA-CONTEST** och programmet laddar den bara om den finns; utan den säger IC-7610-panadaptern att den saknas och resten av programmet fungerar som vanligt. Icom distribuerar drivrutinen även i sitt I/Q-paket för HDSDR (att kontrollera med den installerade versionen).
- En **bra USB 3-kabel** ansluten **direkt** till datorn, utan hubb. Om enheten försvinner efter en stund, anslut kabeln igen eller stäng av och slå på radion.
- Radions CAT ansluten som vanligt (USB 2, LAN eller COM): spektrumets mitt är frekvensen som läses via CAT.
- Inget annat program (HDSDR eller liknande) får hålla I/Q-porten öppen samtidigt.

**Inställningar** (**Impostazioni › Radio, keyer e audio… › Panadapter**):

- **Sorgente I/Q** (I/Q-källa): välj **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: D3XX-bibliotek): tomt = sök biblioteket i standardsökvägarna; annars filen (t.ex. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) eller mappen som innehåller den. Bredvid står det om biblioteket har hittats;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: förskjutning av mitten) och **IC-7610: spettro invertito** (IC-7610: inverterat spektrum): se nedan.

När panadaptern öppnas öppnar YA-CONTEST USB 3-uttaget, slår på radions I/Q-utgång (CI-V-kommando 1A 0B 01) och stänger alltid av den när den stängs (1A 0B 00), även när programmet avslutas. Om radion inte finns eller kabeln lossnar skriver panadaptern det och försöker själv igen var 3:e sekund. När radion byter frekvens följer spektrumets mitt med och vattenfallet glider åt sidan i stället för att börja om.

**Att kontrollera vid första provet med radion.** Två saker har inte kunnat provas utan en IC-7610:

1. **Var mitten ligger.** YA-CONTEST räknar radions frekvens läst via CAT (VFO MAIN) som I/Q:ns mitt. Ställ in en känd signal (en fyr, en kalibratorbärvåg, en CW-station på nollsvävning) och se om radions orange linje hamnar på signalen. Om signalen syns förskjuten med ett fast belopp, skriv skillnaden i **spostamento del centro (Hz)** (positiv om I/Q:ns mitt ligger över radions frekvens). Kontrollera också om I/Q följer mottagaren MAIN eller SUB och frekvensen som radion visar (till exempel i CW eller med RIT); om den följer SUB, håll arbetsfrekvensen på MAIN.
2. **Inverterat spektrum.** Höj radions frekvens några kHz: signalerna på spektrumet ska flytta sig åt vänster. Eller ställ radion några kHz under en känd signal: den ska synas till höger om den orange linjen. Om det är tvärtom, kryssa i **spettro invertito**.

**Linux: behörighet till USB-enheten.** Utan behörighet syns IC-7610 men öppnas inte (panadaptern säger det). Skapa som administratör filen `/etc/udev/rules.d/60-ic7610.rules` med en rad som ger åtkomst till din användares grupp, inte till alla (inget `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Kör sedan `sudo udevadm control --reload-rules && sudo udevadm trigger`, kontrollera att du är med i gruppen (`groups`; om inte: `sudo usermod -aG plugdev $USER` och logga in igen) och anslut kabeln igen. I stället för `plugdev` kan du använda en egen grupp som bara din användare tillhör.

> ℹ Obs: Protokollet för USB 3-uttaget (CI-V-kommandon på rör 0x02, svar på 0x82, 16-bitars I/Q på 0x84) är det som dokumenterats av ic7610ftdi av Christoph Berg DF7CB (MIT-licens). Med YA_FAKE_IC7610=1 i miljön använder IC-7610-panadaptern en simulerad radio, för att prova gränssnittet utan radio.

### Transverter

I **Impostazioni › Radio, keyer e audio… › Transverter** (Inställningar › Radio, keyer och ljud… › Transverter):

- **Tabella per banda…** (Tabell per band…): anger på vilka band radion arbetar med transverter, och med vilken oscillator (här nedanför). Radion arbetar på mellanfrekvensen (t.ex. 28 MHz) och transvertern för upp till bandet (t.ex. 144 MHz med oscillator på 116 MHz). Programmet visar, loggar och skickar den verkliga frekvensen till klustret; när du byter frekvens (bandmap, anropsfält, makron) får radion rätt mellanfrekvens.
- **SDR sulla IF della radio** (SDR på radions MF) (på som standard): den SDR som är ansluten till mellanfrekvensen på radions transverter gör samma subtraktion, RF − oscillator: med 144,350 MHz och oscillator på 116 MHz går SDR:en till 28,350 MHz, inte till 144,350.
- **Sull'SDR** (På SDR:en): en SDR som tar emot bakom en egen transverter (har företräde framför rutan ovan).
- **Oscillatore sopra** (Oscillator över): för transvertrar där den verkliga frekvensen är oscillator minus MF. I tabellen per band är det rutan **sopra** (över).

### Tabell per band: transverter, slutsteg och PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Inställningar › Radio, keyer och ljud… › Transverter › Tabell per band…) har en rad för varje band. När du byter band gäller rätt rad av sig självt. Ett band du inte rör fungerar som vanligt: radion direkt, slutsteg och allmänna PTT-tider.

| Kolumn | Vad den gör |
|---|---|
| Radio | direkt, eller med transverter |
| Oscillatore (MHz) (Oscillator (MHz)) | oscillatorn i det bandets transverter (t.ex. 116 för 144 MHz från 28 MHz) |
| sopra (över) | oscillatorn ligger över: den verkliga frekvensen är oscillator minus MF |
| ampli (slutsteg) | urkryssad = på det bandet arbetar slutsteget inte |
| W max | maxeffekt från radion: en påminnelse när du kommer till bandet, från programmet eller från radions panel, och vid anslutningen. Programmet ställer inte in den |
| ritardo PTT (ms), coda PTT (ms) (PTT-fördröjning (ms), PTT-efterhäng (ms)) | tomma = de allmänna |
| preampl. sul palo (mastförförst.) | PTT är sluten minst under **Ritardo minimo col preamplificatore** (Minsta fördröjning med förförstärkaren) före signalen |

**Ritardo minimo col preamplificatore** (Minsta fördröjning med förförstärkaren) finns högst upp i samma fönster: 200 ms som standard, från 50 till 1000. Den gäller för CW, röst, RTTY och digitala trafiksätt. Om radion med den oscillatorn skulle behöva gå till en omöjlig frekvens säger programmet det, sänder inte och ändrar ingenting: frekvens, trafiksätt och anropssignal förblir som de var. Det gäller även för spottar, sked och QSO «Att slutföra».

**Två band med samma mellanfrekvens** (till exempel 432 med oscillator 404 och 1296 med 1268, båda från 28 MHz): när du går från det ena till det andra står radion still, men slutsteg och SO2R-enhet följer det verkliga bandet. Om slutsteget ska gå till STBY växlar antennerna och transvertrarna som styrs av SO2R-enheten först efter bekräftelsen. Om bekräftelsen inte kommer läser du «Slutsteget bekräftar inte STBY: antenner och transvertrar (SO2R) är kvar på det tidigare bandet. Sänd inte».

### Fyrar (beacons)

I **Impostazioni › Radio, keyer e audio…** (Inställningar › Radio, keyer och ljud…) spärrar rutan **Beacon** (Fyr) (på som standard) sändning i fyrsegmenten: 144,400–144,500, 432,400–432,490 och 1296,800–1296,994 MHz (verklig frekvens, även med transvertern). Man kan gå dit och lyssna för att kontrollera frekvensen; försöker man sända (makron, CW, tal, TUNE) visas en varning och radion går inte över till sändning.

### PTT och fördröjningar

| PTT | Hur |
|---|---|
| cat | CAT-kommando till radion |
| dtr / rts | ledning på **Porta PTT** (PTT-port); tom = CW-porten om CW ligger på DTR/RTS (t.ex. DTR = CW, RTS = PTT), annars CAT-porten |
| vox | inget kommando från programmet |

| Fördröjning | Standard | Vad den gör |
|---|---|---|
| Ritardo PTT → CW (Fördröjning PTT → CW) | 50 ms | väntetid mellan PTT och första CW-tecknet (radio och slutstegets relä) |
| Ritardo PTT → RTTY (Fördröjning PTT → RTTY) | 150 ms | mark-ton (AFSK) eller PTT nedtryckt på mark (FSK) före det första tecknet |
| Ritardo PTT → voce (Fördröjning PTT → röst) | 100 ms | i makrofönstret; bara den del som PTT inte redan har väntat räknas |
| Coda del PTT (PTT-efterhäng) | 30 ms | PTT förblir nedtryckt efter meddelandets slut |

Fördröjning och efterhäng kan ändras band för band i **Tabella per banda…** (Tabell per band…); där det finns en mastförförstärkare går fördröjningen inte under det valda minimumet.

**PTT inte släppt.** Högfrekvens i USB-kabeln, eller CAT som faller bort medan du sänder, kan lämna radion i sändning. Om programmet begär att gå tillbaka till mottagning och inte får bekräftelse visas **«PTT inte släppt: kontrollera radion»** i rött bredvid frekvensen och kommandot upprepas varje sekund tills radion svarar; **Esc** försöker igen direkt. Texten försvinner av sig själv. Om det händer ofta, sätt ferriter på kablarna.

**Längsta sändningstid** (som standard 120 sekunder, kapitel 15): om ett meddelande eller PTT som styrs av programmet ligger kvar i luften längre stoppas sändningen, även automatiskt CQ; en varning kommer 10 sekunder innan. Räkningen börjar om vid varje meddelande och vid varje tecken som skrivs direkt. Mikrofonen och radions nyckel rörs inte.

**Övervakare.** Tillsammans med programmet startar en andra YA-CONTEST-process, utan fönster. Om programmet kraschar eller tvingas att stängas medan det sänder ställer övervakaren genast tillbaka radion till mottagning; om programmet hänger sig gör den det efter 5 sekunder. Vid mottagning gör den ingenting, och den stängs tillsammans med programmet. Med en serieport och programmet helt låst kan den ingripa först när du har stängt programmet från Aktivitetshanteraren. Med IP-TRX-CTRL sköter servern det.

> ⚠ Varning: De här skydden har inte provats med riktiga radior, och de kan inte göra något om radion inte längre lyssnar på datorn: ha radions eller slutstegets strömbrytare inom räckhåll.

### TUNE

Knappen **TUNE** sänder en bärvåg under det antal sekunder som anges i **TUNE (secondi)** (TUNE (sekunder), standard 5, från 1 till 60). Tryck på TUNE igen, eller Esc, för att stoppa. Under ett meddelande startar inte TUNE; ett CW-makro på DTR/RTS som trycks under TUNE startar när TUNE är slut.

| Trafiksätt | Vad som sänds |
|---|---|
| CW, SSB | radion går över till CW med nyckeln nedtryckt; med ljudkeyern en kontinuerlig ton på CW-pitchen, radion stannar i SSB |
| bara CW via CAT | fast bärvåg i RTTY, på mark, med PTT |
| RTTY | i AFSK bara mark-tonen; i FSK PTT nedtryckt med ledningen i vila på mark |

Efter avstämningen återgår radion till det tidigare trafiksättet.

### Slutsteg

Avsnittet **Amplificatore** (Slutsteg) i radiofönstret:

| Modell | Anslutning |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM serie S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, eller nätverk |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, eller nätverk |
| FlexRadio PowerGenius XL | nätverk |

Statusen visas i fältet längst ned: OPER/STBY/TX, band, effekt, SVF, temperatur och ett eventuellt fel (med ⚠, i larmfärg). **Klick** på statusen: OPER/STBY. **Ctrl+klick**: återställning av larmen. Med **Banda automatica** (Automatiskt band) följer slutsteget radions band, aldrig under sändning. Med en SPE Expert öppnar **högerklick** dess panel.

**Pannello SPE Expert** (SPE Expert-panel; Impostazioni › Pannello SPE Expert… (Inställningar › SPE Expert-panel…)): OPER, STBY, TUNE, antenn, ingång, effekt L/M/H, displaybelysning, avstängning, och mätarna: effekt, SWR vid antennen och före ATU, spänning, ström, temperaturer. Under sändning fungerar bara STBY och belysningen; TUNE bara i STBY. Om slutsteget inte visar effekten av en knapptryckning säger programmet det och upprepar den inte: titta på displayen. Med Taurus 1.0K finns bara OPER/STBY, belysning och mätare. Panelen tas bort med **Pannello SPE Expert** (SPE Expert-panel) i avsnittet Amplificatore (Slutsteg).

**Accendi…** (Slå på…) slår på Expert från datorn enbart med USB-kabeln, efter en bekräftelse. Inte via nätverk, inte med RS-232, inte med Expert 1K-FA och inte med Taurus 1.0K.

> ⚠ Varning: Påslagning från datorn har aldrig provats på ett riktigt slutsteg.

> ⚠ Varning: Slutstegens protokoll har provats med simulatorer byggda utifrån de officiella dokumenten, inte på ett riktigt slutsteg. Detaljer i `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Förstärkarens band

Förstärkaren arbetar bara på de **tillåtna** banden: de som modellen täcker, minus de som du utesluter i **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Inställningar › Radio, keyer och ljud… › Förstärkare › Band uteslutna för slutsteget) (till exempel 6 m utan antenn, eller 60 m om du inte vill ha slutsteget där: på Italab går 60 m genom 40 m-filtret och det är ditt val). Även ett band utan bock i **ampli** (slutsteg) i **Tabella per banda…** (Tabell per band…) är uteslutet.

| Modell | Täckta band |
|---|---|
| ACOM S-serien, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, inklusive 60 m |
| ACOM 2000A | 160–10 m, utan 60 och 6 m |
| PowerGenius XL | 160–6 m, utan 60 m |

När radion går till ett band som inte är tillåtet gäller **Fuori dalle bande ammesse** (Utanför de tillåtna banden):

- **STBY automatico** (Automatisk STBY) (standard): slutsteget går till STBY och man sänder utan det; inget bandkommando mot det bandet. Före varje sändning från programmet (CW, RTTY, tal, CW-tangentbord) väntar programmet på att slutsteget bekräftar STBY: bekräftar det inte inom en sekund, sänder programmet inte. Även på ett tillåtet band väntar det upp till en sekund på att slutsteget bekräftar bandet: bekräftar det inte, ställer programmet det i STBY och sänder med enbart radion.
- **Blocca la trasmissione del programma** (Spärra programmets sändning): ingen PTT förrän du är tillbaka på ett tillåtet band.
- **Solo avviso** (Bara varning).

Med **Rimetti OPER** (Återställ OPER) går slutsteget själv tillbaka till OPER när du återvänder till ett tillåtet band, men bara om STBY sattes av programmet, utan larm och efter att slutsteget bekräftat rätt band. Aldrig band-, STBY- eller OPER-kommandon under sändning. Ett bandbyte eller ett STBY som begärs under sändning utförs så snart radion är tillbaka i mottagning.

Contestens band **spärrar aldrig** förstärkaren: utanför contesten kör man även för diplom, inklusive WARC och 60 m. Med **Avvisa quando la banda non è del contest aperto** (Varna när bandet inte hör till den öppna contesten) visas bara en varning.

> ⚠ Varning: Programmet kontrollerar bara de sändningar som går genom det. Fotomkopplar-PTT, VOX eller en nyckel ansluten till radion, och förstärkare som själva följer radion (CAT, BCD, Flex), undgår kontrollen: programmet kan bara sätta slutsteget i STBY. Vänta efter ett bandbyte tills du läser STBY innan du trycker på PTT. En säker spärr kräver hårdvara (till exempel INHIBIT-ledningen på KPA500 och KPA1500).

#### ACOM 2000A: uppvärmning, högspänning och «non risponde» (svarar inte)

Vid start värms 2000A:s rör i **2,5 minuter** (ACOM-manualen, avsn. 4.1; kortare om du startar om inom en minut efter avstängning). Under den tiden står slutsteget i STBY och man sänder bara med radion.

- I statusraden visas **RISCALDAMENTO 2:13** (uppvärmning) med nedräkning. Nedräkningen startar vid slutstegets meddelande «accensione eseguita» (påslagning utförd) eller vid startpulsen som programmet skickat.
- **OPER förblir spärrat** tills slutsteget bekräftar högspänningen: meddelandet «HV ON», övergång till OPERATE eller uppmätt högspänning över 1000 V. Om nedräkningen når noll utan bekräftelse visar raden **RISCALDAMENTO: attesa alta tensione** (uppvärmning: väntar på högspänning) och OPER förblir spärrat. Ett klick på OPER visar orsaken.
- Om programmet ansluter till en 2000A som redan är på kommer högspänningen inom ett par sekunder från mätvärdena (paret «pl» i standardmätvärdena). Tills den kommer visar raden **HV non confermata** (HV ej bekräftad).
- Efter avstängning (kommando eller fjärrkontrollens knapp) visas **RAFFREDDAMENTO** (nedkylning) med förflutna minuter: fläktarna går tills slutsteget stänger av sig själv.

**Amplificatore non risponde: è acceso?** (Slutsteget svarar inte: är det på?) Om slutsteget (ACOM S eller 2000A) inte skickar något på 5 sekunder visas den här varningen. Om programmet kan slå på det (DTR/RTS-ledningar, som standard båda) har varningen knappen **Accendi** (Slå på): den skickar pulsen på portens DTR/RTS-ledningar (3 sekunder för 2000A, 1 för S-serien). 2000A:s protokoll har inget påslagningskommando: det krävs kabeln som för DTR/RTS till påslagningsingången. Så länge slutsteget är tyst slår även **ett klick på statusen** för slutsteget på det i stället för OPER/STBY. Efter en kommenderad avstängning visas inte varningen, men klicket för att slå på finns kvar.

**Felmeddelanden från 2000A.** Slutsteget skickar felen som nummer (Exx) och parameter. Varken protokollet eller den officiella manualen säger vilken text varje nummer motsvarar, så raden visar «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Fel Exx, parameter yy: meddelandet står på ACOM-fjärrkontrollens display). Den riktiga texten står på displayen. Nedan meddelandena i tabell 8-1 i ACOM 2000A-manualen (juli 2020), översatta, med rekommenderad åtgärd. Varningarna V1–V4 (ta bort drivningen, för hög drivning, användardata förlorade, batterivarning) har redan sina namn.

| Meddelande på displayen | På svenska | Vad du gör |
|---|---|---|
| ADC - OVERFLOW | A/D-omvandlare utanför skalan | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | fel på antennstyrenheten | kontrollera kabeln mellan INTERFACE-uttaget och antennenheten |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | antennrelä slutet (eller öppet) när det inte borde vara | CTR |
| ARC FAULT | överslag (ljusbåge) | försök igen; kontrollera kabel, omkopplare, antenn och jord (lösa kontakter, isolering) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | automatiskt skydd: drivning borttagen | drivningen togs inte bort inom 10 s efter «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | fel på bandomkopplaren | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | fel eller för låg förspänning | SP5; CTR |
| CAT CONNECTION FAULT | fel på CAT-förbindelsen | kontrollera CAT-kabeln och CAT-inställningarna i slutsteg och radio |
| COVER INTERLOCK OPEN | lockets säkerhetsbrytare öppen | kontrollera locket; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF vid fel tidpunkt | effekt inducerad av en sändare i närheten? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | drivfrekvens utanför området | kontrollera radions frekvens; SP5 |
| DRIVE POWER TOO HIGH | för hög drivning | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | för hög skärmgaller- / anodström | RPA |
| FREQUENCY VIOLATION | otillåten frekvens | återförsäljarens upplåsning krävs för det bandet (licens) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | för varm utluft från främre / bakre röret | luftintag (baktill) och utlopp (ovanför rören) fria; RPA |
| G1: EXCESSIVE GRID CURRENT | för hög styrgallerström | RPA |
| G2: CURRENT TOO HIGH | för hög skärmgallerström | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | fel i skärmgallerkretsen | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | skärmgallerspänning för hög / låg | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | glödström / glödspänning utanför gränserna | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | glödtråden på innan väntetiden började | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | högspänning för hög / låg | RETE |
| HV TOO LOW AT POWER ON | för låg högspänning vid start | kontrollera transformatorns inkoppling (ACOM-manualen, avsn. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | skärmgaller- / styrgaller- / anodström finns fast den borde vara noll | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | ingångsrelä slutet fast det borde vara öppet | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | fel på LOAD- / TUNE-kondensatorn | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | lagrade data förlorade: kontrollera batteriet | ACOM-manualen, avsn. 8.2 |
| LOW BATTERY DATA IS IN DANGER | svagt batteri, data i fara | ACOM-manualen, avsn. 8.2 |
| LOW AIRFLOW | otillräckligt luftflöde | luftintagen fria; RPA |
| LOW GAIN | låg förstärkning | RPA; kontrollera kabeln mellan radions utgång och slutstegets ingång |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | mikroprocessorkonflikt / QSK-fel | SP5 (för QSK även CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | motorspänning för hög / låg | RETE (för låg: kontrollera även transformatorn) |
| REFLECTED POWER TOO HIGH | för hög reflekterad effekt | kontrollera kabel, omkopplare, antenn och jord; justera antennen för lägsta SWR eller använd en tuner; prova en annan antenn; RF inducerad av en sändare i närheten? |
| REMOVE AND REDUCE DRIVE POWER | ta bort och minska drivningen | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF på anoden / i gallret fast det borde vara noll | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | skärmspänning på innan väntetiden är slut | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | intern matning utanför gränserna | RETE |

Förkortningar: **SP5** = stäng av slutsteget i 5 minuter och försök igen; **RPA** = minska radions drivning och gör AUTO TUNE; **RETE** = kontrollera nätspänningen och att den stämmer med spänningsväljaren; **CTR** = kontrollera styrkabeln från radion till ingången KEY-IN.


### Rotorer

En till fyra rotorer, i **Inställningar › Antennrotorer…**. Rotorn som var konfigurerad i tidigare versioner blir automatiskt rotor 1. Utan rotorer förblir huvudfönstret som det var.

| Typ | Anslutning |
|---|---|
| YA-ROT på den här datorn | UDP-kommandon på port 12000 och återrapporterat läge på 12001 (i YA-ROT måste lyssningen «PstRotator» vara aktiv) |
| YA-ROT-server i nätverk | rotctld-protokoll: port 4533 för första rotorn, 4534 för andra… |
| Fjärrstation (IP-TRX-CTRL) | serverns rotor 1–4, eller alla tillsammans, via samma anslutning som radion (server 0.6.5 eller senare) |
| Hamlib | rotorns Hamlib-modell och port |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | serieport |
| PstRotator | UDP-kommandon (standard 127.0.0.1:12000) |
| N1MM-format | UDP, port 12040 |

**För varje rotor**: namn, färg (visare och lob på kartan), **band den täcker** (inget markerat = alla), lobens bredd, dubbelriktad antenn, korrigering av avläsningen, **förskjutning** för när de vrids tillsammans (180 = antenn monterad bakvänd), elevation (om rotorn har det). **Rampen** får rotorn att starta och stanna mjukt: 50 % av hastigheten, sedan 75 %, sedan 100 %, och tvärtom före målet, med valfritt antal sekunder för varje del. Den fungerar med Yaesu GS-232B och med rotctld (YA-ROT server): övriga styrenheter saknar hastighetskommando. Loben används för kartan, för varningen «utanför loben» och för den automatiska vridningen; från 50 MHz och uppåt, med VHF-modulen öppen, gäller bredden per band som står i modulen.

**Panel.** En rad under radioremsan: till vänster den styrda rotorn (**Alla** = de för bandet som används; när du byter band återgår det till Alla och ingen antenn rör sig), graderna att skriva för hand (med elevationen: `120/35`), **±°** (steg på 1, 2, 5 och 10 grader åt båda hållen: klick i följd läggs ihop), **→ DX**, **LP** (långa vägen), **⟲** och **⟳** (fri vridning) och **STOP**; sedan en ruta per rotor med kompassrosen, läget, målet och, om de är fler än en, egna **→ DX** och **STOP**. Om ingen rotor täcker det aktuella bandet säger panelen det. Stängs av på fliken **Alternativ**. Med **fri vridning** vrids antennen åt det hållet tills du trycker på STOP, eller till ändläget eller kanten av en förbjuden sektor; det krävs en rotor som anger sitt läge. Från 50 MHz och uppåt visas bredvid STOP en varning när den skrivna stationen är utanför loben, eller den riktning som VHF-modulen föreslår: **Vrid** för antennen dit. Med **Stark vind** påslaget i alternativen (som standard av) läser programmet vinden från Open-Meteo varje kvart och föreslår, över gränsen, att antennen ställs i vindriktningen; det flyttar den inte av sig självt. Om VHF-modulens lyssningsrunda stannar för att du har vridit antennen på annat sätt visas **Rundan pausad** med **Återuppta** och **Tillbaka till …°**: antennen rör sig bara vid klick.

| Tangent | Vad den gör |
|---|---|
| Alt+L / Alt+Shift+L | vrider bandets rotorer mot stationen i anropssignalfältet / långa vägen |
| Ctrl+Shift+B | **stoppar alla rotorer** |

Efter ett **STOP** säger programmet «fermo» (stoppad) först när det ser att antennen står stilla. Om STOP inte kommer fram upprepar programmet det i två minuter och talar om det för dig; om antennen fortfarande vrider sig efter tre STOP, bryt strömmen till styrenheten. EasyComm I har inget STOP-kommando.

**Förbjudna sektorer.** De skrivs en per rad, i grader och medurs, med ett namn om du vill: `120-150 tetto del vicino` (grannens tak). Ett andra intervall på samma rad, eller ett namn som innehåller två tal förenade med bindestreck (`casa 12-14`), avvisas. Det tidigare sättet, utan namn och med semikolon (`300-20; 90-110`), fungerar fortfarande. De visas i rött på kompassrosorna och på kartan (det tas bort på fliken **Alternativ**), och lyssningsrundan hoppar över de etapper som hamnar i dem. Rotorn går inte dit och väljer, om den styrs direkt, en väg som inte går genom dem; finns det ingen rör den sig inte och programmet säger vilken sektor som hindrar den. Med YA-ROT, PstRotator, N1MM-formatet och fjärrservern kontrolleras bara målet, eftersom de själva bestämmer vägen.

**Säkerhet.** Om rotorn har fått ett kommando men läget inte ändras på 10 sekunder, eller om den vrider sig i mer än 120 sekunder, stoppar programmet den och varnar (**Rotorn blockerad** och **Längsta vridning**, 0 = kontroll av). Det kräver en rotor som rapporterar sitt läge.

Efter ett säkerhetsstopp flyttar automatisk vridning, Månen och lyssningsrundan inte längre den rotorn förrän du själv har vridit den för hand en första gång; STOP räcker inte. Programmet påminner om det: «Rotor …: stoppad av säkerhetsskäl. Prova först att vrida den för hand».

Om rotorn inte startar alls kan kommandot ha gått förlorat: programmet upprepar det två gånger, med en varning, innan den stoppas. Den totala tiden före stoppet är densamma.

> ⚠ Viktigt: STOP och programmets kontroller ersätter inte rotorns ändlägesbrytare.

**Automatisk vridning** (fliken **Alternativ**): väljs separat för HF, för 50 och 70 MHz och från 144 MHz och uppåt, mellan **aldrig**, **bara om utanför loben** och **alltid**. På HF är standard **aldrig**, och den som hade slagit på den tidigare har den kvar från 50 MHz och uppåt. När lokatorn för stationen i anropssignalfältet är känd (inskriven, från call history eller från KST-chatten) vrider sig rotorn mot den efter 1,2 sekunder utan skrivande; den rör sig inte för skillnader under 3°. Medan du ropar CQ (RUN) vrids den aldrig av sig själv, på något band: «utanför loben» visas med **Vrid** (på HF bara om den automatiska vridningen är påslagen för det bandet). Medan du sänder, även med PTT nedtryckt för hand, startar den inte. Efter ett STOP eller ett kommando för hand (grader, **→ DX**, fri vridning) startar antennen inte igen av sig själv för den stationen, inte ens om du rättar dess anropssignal: panelen skriver «… ligger på 45°: utanför loben» med **Vrid**, och den automatiska vridningen fortsätter med nästa station. Den startar inte heller för en station som hämtas tillbaka från QSO «Att slutföra». Från 50 MHz och uppåt förblir riktningen okänd utan lokator. I contester via månen vrids den aldrig av sig själv: där finns **Månen** i rotorpanelen. Med ett klick följer antennen månen, i azimut och, om rotorn har det, i elevation, och flyttar sig var 2° (steget och lägsta elevation finns i alternativen); om månen står lågt väntar den på att den ska gå högre. STOP, eller vilket annat rotorkommando som helst, stänger av följningen. Knappen visas i contester med EME eller MOON i namnet, som ARRL EME.

**Vridområde och överlapp.** Vridområdets början och slut är som standard 0 och 360°. Vissa rotorer vrider sig mer än ett helt varv, upp till 450° (t.ex. Yaesu G-450/G-800/G-1000 med GS-232, många SPID): med **Vridområdets slut** över 360 tar programmet **den kortaste vägen** från aktuellt läge. Om antennen står på 400° (alltså 40° i överlappet) och du ber om 30°, går rotorn till 390° i stället för att vrida tillbaka 370°; från 350° mot 10° passerar den norr och stannar på 370°. Gäller GS-232, SPID, EasyComm och Hamlib (kontrollera att modellen godtar mer än 359°). **Genom norr (ändstopp i söder)** är för rotorer som passerar norr; deras överlapp ligger i söder och skrivs i **Överlapp i söder** (SPID, EasyComm och Hamlib; inte GS-232). Den guidade kontrollen frågar efter ändlägen, överlapp och sektorer för varje rotor, och har **Test: vrid 10°**, som bara startar vid klick. YA-ROT, PstRotator och fjärrservern hanterar vridområdet själva.

### SO2R: OTRSP-enhet

YA-CONTEST styr SO2R-omkopplare med protokollet **OTRSP** (Open Two Radio Switching Protocol av K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI och liknande. Det ställs in i **Impostazioni › Radio, keyer e audio › SO2R** (Inställningar › Radio, keyer och ljud › SO2R).

| Ruta | Standard | Vad den gör |
|---|---|---|
| Dispositivo (Enhet) | ingen | OTRSP |
| Porta COM del dispositivo (Enhetens COM-port) | | omkopplarens serieport (även virtuell) |
| Velocità (Hastighet) | 9600 | 9600 8N1 enligt protokollet |
| Cuffie (Hörlurar) | bara radion med fokus | mono (RX1/RX2), stereo med radio 1 till vänster (RX1S/RX2S), omvänd stereo (RX1R/RX2R) |
| Banda al dispositivo (Band till enheten) | av | vid varje bandbyte skickas BAND1 och AUX1 med Yaesus BCD-kod (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), för hjälputgångar som används som banddekoder |

Vad programmet gör:

- Vid start frågar det efter namn och firmware (**?NAME**, **?FW**) och visar dem i raden; vissa enheter svarar inte, och kommandona skickas ändå. Sedan skickas **TX1** och hörlursvalet för radion med fokus.
- **Före varje sändning** från programmet (CW, RTTY, röst, TUNE) flyttas sändningsfokus till radion som sänder (TX1/TX2) och programmet väntar 20 ms på reläerna. **Aldrig under sändning**: kommandot avvisas.
- Hörlurarna följer radion med fokus, på valt sätt. Om enheten inte klarar stereo, eller omvänd stereo, används det den klarar (protokollets regel).
- Om enheten begär att sändningen avbryts (händelsen **$AB**, till exempel för att du bytte radio på dess panel under PTT) avbryter programmet den.
- PTT och CW kan gå via RTS- (PTT) och DTR-ledningarna (CW) på samma port: välj den porten för PTT (rts) och för CW (dtr) på fliken **Trasmissione** (Sändning).

**Prova manuale** (Manuellt test): knappen **Prova manuale…** (Manuellt test…) öppnar en panel med TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, utgången AUX1 och frågorna «?» (ping), ?NAME, ?FW, ?TX och ?RX. Under den finns en logg över det som går på porten. Den använder enheten som redan är igång, eller öppnar porten som valts i fönstret.

> ⚠ Varning: I dag styr YA-CONTEST **bara en radio**: fokus ligger alltid på radio 1, och radio 2 provas bara från den manuella panelen. För fullständig SO2R saknas andra radion (CAT), andra inmatningsraden, tangenterna för att byta fokus och stereo (som Ctrl+Alt i DXLog) och växlande CQ mellan de två radiorna. Protokollet har provats med en simulerad enhet, inte med en riktig omkopplare.

## 11. Kluster och spottar

I **Impostazioni › Rete…** (Inställningar › Nätverk…), avsnittet **Cluster / RBN / skimmer** (Kluster / RBN / skimmer), väljer du en nod ur listan: 58 öppna noder med CW/RTTY-skimmer (filen `data/clusters.csv`), först RBN-servrarna, sedan de italienska noderna, de europeiska och resten av världen. Bredvid namnet står skimmertypen. Eller välj en av dina två **indirizzi tuoi** (egna adresser, host:port). Med **Connetti all'avvio** (Anslut vid start) ansluter programmet med din anropssignal; som standard är det avslaget. Om klustret inte skickar något på 15 minuter ansluter programmet igen av sig självt och säger det i fältet längst ned.

| Aktivitet | Rekommenderad nod |
|---|---|
| CW-contest | en närliggande nod med CW-skimmer |
| RTTY-contest | `telnet.reversebeacon.net:7000`, eller ett kluster med RTTY aktiverat (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

Under en contest är RBN-flödet hundratals spottar i minuten: hellre en närliggande nod med filter på serversidan. Filterkommandona finns i `docs/CLUSTER.md`.

### Bandmap

Panelen **Bandmap e cluster** (Bandmap och kluster) visar spottar på aktuellt band på sin frekvens, utan gräns för antalet (en spot försvinner bara när den går ut, som standard efter 30 minuter), på en lodrät linjal som i QARTest:

- **linjal till vänster** med frekvenserna; **klick på linjalen**: radion går till den frekvensen (verktygstipset under musen visar vart);
- **orange linje**: radions frekvens; bandmappen följer den;
- **märket «CQ»** med en streckad linje (bara HF): där du ropade; ett klick går tillbaka dit i RUN, som Ctrl+Q;
- **den svaga markeringen «inte anropad»**: en station som skrevs i S&P och lämnades innan du anropade den (kapitel 5). Den går inte till klustret;
- **mushjul**: bläddrar genom bandet; **Ctrl + mushjul** eller knapparna **+ / −** i rubriken: zoom (valet sparas);
- etiketter nära varandra överlappar inte: de flyttas en rad ned, med ett streck som pekar på den verkliga frekvensen;
- i alla automatiska layouter är bandmappen den första kolumnen till vänster;
- **Ctrl+A**: visar eller döljer bandmappen (i den stora layouten stängs kolumnen och loggen blir bredare);
- i **Impostazioni › Rete…** (Inställningar › Nätverk…), avsnittet **Band map**: **ordningen** (frekvenser stigande eller fallande uppifrån och ned) och de **lediga områdena**: om rutan är markerad färgas de delar av bandet som ligger minst 500 Hz (CW, RTTY, digitala) eller 3,5 kHz (SSB, AM, FM) från varje spot med den valda färgen (som standard genomskinligt grönt, #3338B000); båda värdena ändras där. De beräknas bara utifrån de mottagna spottarna: ett område utan spottar är inte nödvändigtvis ledigt i luften. På VHF och UHF utesluts fyrsegmenten, det som ligger utanför bandet (146 MHz på 2 m) och, i telefoni, den låga delen för CW och EME (under 144,150). Från 50 MHz och uppåt, i telefoni, beror avståndet på styrkan som syns i spektrumet: 3 kHz från svaga röster, upp till 10 kHz från mycket starka. Om det automatiska CQ:t startar nära anropsfrekvensen (t.ex. 144,300) visas en varning, men CQ:t startar ändå. I samma avsnitt väljer du **hur länge spottarna ligger kvar**, från 5 till 240 minuter: en tid för dem som skrivits av människor (kluster och chatt) och en för de automatiska (RBN och skimmer), som standard 30 och 30. Samma tid gäller för panadaptern. Om band map blir för full med RBN, sänk den andra;

- färger som i N1MM: i grönt de som är värda minst två olika multiplikatorer, i rött de som är värda en, i ljusblått de nya, i grått överstrukna dubbletterna; i ljust grått (inte överstrukna) de stationer som reglerna inte låter dig köra (ARRL DX från Italien: de som inte är W/VE). De förblir synliga, räknas som upptagna frekvenser i luckorna för CQ och Ctrl+Upp/Ned hoppar över dem; statusen räknas om mot loggen vid varje ändring, per band och per mode; Multiplikatorer framhävs: anropssignal på helt grön eller röd bakgrund.
- **spotens kommentar räknas**: programmet läser där de värden ur utväxlingen som den öppna contesten behöver och använder dem för att avgöra om spoten är en multiplikator. Det känner igen IOTA-referenser («IOTA EU-123», «EU123», «EU-123 Isle of X»), lokatorer («JN61FW»; med två lokatorer i formen «IO91<ES>JN70» gäller den andra, den spottade stationens), CQ-zoner («Z14», «zone 14», «CQZ 14») och ITU-zoner («ITU 28»), koder ur contestens listor (provinser, amerikanska delstater, VE-provinser, sektioner…) när kommentaren bara innehåller en eller har nyckelordet («PROV NA», «STATE IN», «DOK P03»). Vanliga ord som liknar koder (IN, OR, ME, NA, TO…) gäller bara efter nyckelordet. Det en spot har sagt förblir känt för stationen även när en senare spot kommer utan kommentar (t.ex. från RBN); säger kommentaren ingenting gäller loggen, call history, landet (IOTA) och kända lokatorer;
- i IOTA-contester står den lästa referensen bredvid anropssignalen; om multiplikatorn redan är körd i spotens mode men saknas i det andra moden på samma band visas **→SSB** (eller **→CW**), och när spoten kommer ett kort meddelande längst ned («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Gäller alla contester vars multiplikatorer räknas per mode;
- spottar på band utanför contesten tas inte med; spottar i trafiksätt utanför contesten visas inte (trafiksättet är det som anges i spotten, annars härleds det från frekvensen);
- **en enda plats**: av en station finns bara den senaste spotten per band och trafiksätt kvar; om två spottar ligger inom 1 kHz gäller den mest exakta frekvensen. Osäkra spottar («kanske …») har inte multiplikatorernas fyllda bakgrund;
- **klick** på en spot: QSY, anropssignal i fältet och byte till S&P, som N1MM. Radion tar också **spottens trafiksätt**, om spotten anger det, om contesten bara har ett trafiksätt, eller om frekvensen ligger i en tydlig del av bandet (20 m: CW upp till 14070, SSB från 14112; 144, 432 och 1296 MHz: CW under ,150, SSB därifrån och uppåt), och bara om contesten omfattar det; i de osäkra delarna ändras inte trafiksättet;
- **split och RIT** stängs av när du går till en spot, skriver en frekvens eller byter band; när du vrider VFO:n blir de kvar. Om kommentaren säger var stationen lyssnar («UP 2», «DN 1», «QSX 14205») visar spotten det, och **ett andra klick på samma spot slår på split** på den frekvensen. «UP» utan tal betyder 1 kHz i CW och digitala trafiksätt, 5 kHz i telefoni;
- **Ctrl+↑ / Ctrl+↓**: föregående eller nästa spot på bandet; dubbletter, spottar «kanske …» och de som döljs av filtren hoppas över;
- **högerklick** på en spot: ta bort den, eller **… è di…** (… är från…) för att ge stationen rätt land (kapitel 5);
- **under sändning** (CW-, RTTY- eller röstmeddelande, CW-tangentbord, sluten PTT, eller radion som säger att den är i TX, även med mikrofonens PTT eller pedalen) **flyttar inte radion** vid klick på spottar och på linjalen, Ctrl+↑/↓, klick på etiketterna och spektrumet i panadaptern eller QSY som VHF-modulen begär: bara varningen «In trasmissione: QSY bloccato» (sändning pågår: QSY spärrad) visas. Så byter ett tankspritt klick inte frekvens (och slutstegets eller banddekoderns band) medan RF går ut. Även lyssningsrundan och den automatiska vridningen stannar. Om radion alltid ser ut att sända stänger du av **Trasmissione letta dalla radio** (Sändning avläst från radion, kapitel 15).

**Filter.** Knappen **Filtri** (Filter) i band mapens rubrik öppnar en meny; valen sparas mellan starter och gäller också etiketterna i panadaptern (och VHF-modulens panadapter) och Ctrl+↑/↓:

- **Visa körda stationer på deras frekvens**: stationer körda i S&P ligger kvar på band mapen där du körde dem, under den tid som valts i **Behåll körda stationer i** (som standard 1 timme). Om en spott från klustret visar dem någon annanstans flyttas de direkt. QSO i Run markeras inte: där är frekvensen din;
- **Markera röster som syns på panadaptern (SSB?)**: se panadaptern;
- **Röster där en körd station finns: i grått («kanske…») och hoppas över med Ctrl+Upp/Ned**: på som standard;
- **Förkasta FT8- och FT4-spottar**: på som standard, tar bort de spottar som FT8-skimrar i vissa kluster skickar i tiotal på samma frekvens. De känns igen på trafiksättet, kommentaren eller frekvensen. Gäller inte om du kör FT8 eller FT4 eller en helt digital contest;
- **Nascondi i doppi** (Dölj dubbletter);
- **Nascondi i già collegati (banda e modo)** (Dölj redan körda, band och mode): även stationer som reglerna skulle tillåta att köras igen;
- **Solo moltiplicatori** (Bara multiplikatorer);
- **Dölj bortom 800 km (från 50 MHz och uppåt)**: av som standard; antalet km ändras i **Inställningar › Nätverk…**. Den som saknar känd lokator blir kvar, och likaså den som har skrivit till dig i chatten eller har ett sked med dig;
- **En enda plats per station, band och trafiksätt; hoppar över spottar «kanske…»**: på som standard;
- **Ställ radion i spottens trafiksätt när du går till den (CW, SSB, RTTY)**: på som standard;
- **Stäng av split och RIT när du byter station, och föreslå split för spottar med «UP»**: på som standard;
- **Skimmer: även de som är i QSO**: om även de stationer ska visas som den här datorns skimmer hör svara en annan, utan att ropa CQ. Det väljs separat **på HF** (av som standard) och **från 50 MHz och uppåt** (på som standard);
- **Punti minimi** (Minsta poäng): bara spottar som skulle ge minst så många poäng (stationer som inte kan köras försvinner);
- **källorna**: klusterspottar, RBN och klustrets skimmer, den här datorns skimmer, ON4KST-chatt (bara panadapter);
- **Mostra tutto** (Visa allt) tar bort filtren.
- **Varna när jag blir spottad**: en varning när din anropssignal syns i klustret medan du ropar CQ, särskilt om frekvensen eller anropssignalen är fel. Som standard på. Om reglerna för din klass förbjuder klustret, använd det inte.

Med ett filter på är knappen fet och säger hur många spottar den döljer, t.ex. «Filtri (12)». Grå stationer som inte kan köras förblir synliga tills ett filter tar bort dem. Dolda spottar **räknas ändå** som upptagna frekvenser i de lediga luckorna för CQ: en dold dubblett får inte en ledig lucka att dyka upp där någon finns i luften.

Utan kluster säger panelen «Cluster non collegato: Impostazioni › Rete.» (Kluster inte anslutet: Inställningar › Nätverk.).

**Skicka en spot.** Makrot `{SPOT}` (standard CW F10) skickar `DX frequenza nominativo` (DX frekvens anropssignal) för anropssignalen i fältet. **Alt+F3** gör samma sak; med tomt fält skickas det senaste QSO:t som gjorts här, med **sin egen** frekvens, om det är mindre än 10 minuter gammalt. **Ctrl+Alt+F3** spottar dig själv: i contester där programmet vet att det är förbjudet ber det först om bekräftelse (**Manda lo stesso** (Skicka ändå) eller **Annulla (Esc)** (Avbryt (Esc))); i de övriga kontrollerar du själv regelverket.

### Bandöppningar (från spottar)

**Visa › Bandöppningar (från spottar)…** visar för varje HF-band på denna plats och varje kontinent hur många olika stationer som hörts från din kontinent under de senaste 10 minuterna och utvecklingen de senaste 3 timmarna. Med minst 5 stationer markeras bandet: det är öppet. Ett klick på bandet ställer radion där. Klustret måste vara anslutet, helst med RBN.

### Var jag hörs (RBN)

**Visa › Var jag hörs (RBN)…** visar vilka skimmers som hör ditt CQ: för varje band på denna plats och varje kontinent hur många de är de senaste 15 minuterna, medianstyrkan och förloppet de senaste 3 timmarna. Nedanför finns listan över skimmers, starkast först. Den hjälper dig att välja band och antenn, eller att se om det lönar sig att byta frekvens. Skimmers hör bara CW och RTTY, och det behövs en klusternod som skickar RBN-spottar.

## 12. Multioperatör

Flera exemplar av YA-CONTEST i ett nätverk delar loggen, med sändningsinterlock. Det ställs in i **Impostazioni › Rete…** (Inställningar › Nätverk…), avsnittet **Multi-operatore (più PC in rete)** (Multioperatör (flera datorer i nätverk)).

1. Alla stationsplatser öppnar samma contest.
2. På en plats: **Collega più postazioni** (Koppla ihop flera platser) påslaget, **Questa postazione** (Denna plats) = principale (huvudplats).
3. På de andra: secondaria (sekundär), med **Indirizzo della principale** (Huvudplatsens adress, t.ex. 192.168.1.10).
4. **Nome della postazione** (Platsens namn) olika på varje (t.ex. RUN1, MULT; tomt = datorns namn). Om två datorer har samma namn nekas den andra, med ett meddelande som säger åt dig att ändra det.
5. Samma **Porta TCP** (TCP-port, standard 12070). **Parola segreta** (Hemligt ord) skapas av huvudplatsen själv: på de andra ska det inte skrivas in.
6. **Trasmettitore** (Sändare): 1 (run) eller 2 (mult / TX2).

**Släppa in en dator.** Första gången ber en sekundär plats om att få gå med: högst upp, på båda datorerna, visas samma 6-siffriga kod. Om den stämmer trycker du på **Accetta** (Godkänn) på huvudplatsen. Datorn får ordet och finns kvar bland **PC di fiducia** (Betrodda datorer; **Impostazioni › Rete…** (Inställningar › Nätverk…)): därefter går den med av sig själv. Efter ett **Rifiuta** (Neka) insisterar den datorn inte: **Chiedi di nuovo** (Fråga igen) gör ett nytt försök.

Om en betrodd dator visar en annan nyckel stannar nätverket och frågar: välj **È lo stesso PC** (Det är samma dator) bara om du har installerat om den eller lagt in en äldre version på den. **Togli** (Ta bort), på huvudplatsen, tar ut en dator och byter ordet; de andra får det nya av sig själva.

En dator med en äldre version kan inte fråga: uppdatera den, eller kopiera ordet till den för hand (**Mostra** (Visa) eller **Copia** (Kopiera) på huvudplatsen). Uppdatera alla datorer samtidigt, aldrig medan en tävling pågår.

Varje plats QSO och QTC hamnar i de andras logg; ändringar och borttagningar också. En logg som redan är fylld börjar med den första synkroniseringen. Anslutningens status visas i fältet längst ned. Bredvid loggen ligger filen `.multiop.json` med delningens status. I tester med löpnummer **reserveras numret hos huvudplatsen** när du sänder utväxlingen (i telefoni när du går från anropssignalen till utväxlingen): det är det numret som hamnar i loggen och, så länge nätverket fungerar, skickar två operatörer aldrig samma. Om QSO:t inte blir av lämnar numret en lucka i serien. Om huvudplatsen inte svarar säger en varning att den datorns egen räknare används.

**Annan logg.** Om loggen på en sekundär plats har en annan anropssignal (även om den är tom), eller QSO som ligger mer än 3 timmar från nätverkets, utväxlas inga QSO förrän du väljer: **Log nuovo vuoto** (Ny tom logg; fylls med nätverkets QSO, den nuvarande blir kvar i arkivet), **Unisci** (Slå ihop; de två loggarna blir en, för alla) eller **Annulla** (Avbryt; platsen förblir frånkopplad; **Collega** (Anslut), i remsan högst upp, försöker igen). En provlogg som gjorts strax före tävlingen kan se likadan ut: kontrollera själv.

**Datorernas tid.** Om klockan på en plats och klockan på huvudplatsen skiljer sig med mer än 2 sekunder visas en varning. Klockorna ändras inte: synkronisera dem i operativsystemet.

**CLEARLOG och borttagningar.** I nätverket finns bara en logg. **CLEARLOG** kan bara ges från huvudplatsen och tömmer loggen för alla, efter att en kopia har gjorts (kapitel 16). Även ett QSO som tas bort med Del försvinner hos alla: om en annan plats har gjort det säger frågan vilken.

### Platser i nätverket och meddelanden (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (Visa › Platser i nätverket och meddelanden…; **Alt+J** eller **Alt+I**, som också stänger det) öppnar ett fönster som visar vad varje plats gör: operatör, band, frekvens, trafiksätt, RUN eller S&P, antal QSO, senaste QSO och de band den kan använda (kolumnen **Sue bande** (Dess band)). Din rad är markerad; den gula pricken visar vem som sänder. Om en annan plats har valt band som också är dina säger en remsa högst upp det: **Va bene così** (Det är bra så) tar bort den. Den spärrar ingenting.

- **Meddelanden.** Skriv längst ned och tryck på **Enter**: markören går tillbaka till anropssignalen. **Alt+G** tar dig direkt till skrivraden. I **A:** (Till:) väljer du **tutti** (alla) eller bara en plats, också med ett klick på dess rad. Asterisken markerar meddelanden som skrivits bara till dig.
- **Passa nominativo** (Lämna över anropssignal) skickar anropssignalen i fältet, frekvensen och trafiksättet till den valda platsen. Den som tar emot får knappen **Vai a …** (Gå till …) och spotten i sin band map.
- När ett meddelande kommer visas fönstret av sig självt och markören stannar i anropssignalen. Om du avmarkerar **Compare da sola quando arriva un messaggio** (Visas automatiskt när ett meddelande kommer) läses meddelandet i fältet längst ned när fönstret är stängt.

Meddelandena finns kvar så länge programmet är öppet.

### Om huvudplatsen stannar

Om huvudplatsen svarar men inte släpper in datorn säger remsan «Non collegato» (Inte ansluten) och orsaken: hemligt ord, klocka, namnet används redan, annan contest. I så fall visas inte **Diventa principale** (Bli huvudplats): det skulle bli två.

Efter 5 sekunder utan svar visas remsan «Nätverket nere sedan …» högst upp på de sekundära platserna. Var och en fortsätter att logga på sin dator.

1. På **en enda dator** trycker du på **Diventa principale** (Bli huvudplats) och bekräftar: från och med då är det den som ger löpnummer och sändningstillstånd.
2. De andra platserna i samma lokala nätverk ansluter dit av sig själva och QSO:na slås ihop, utan dubbletter. Med VPN, eller om brandväggen spärrar annonseringarna (UDP, samma nummer som TCP-porten), ändrar du **Indirizzo della principale** (Huvudplatsens adress) för hand i **Impostazioni › Rete…** (Inställningar › Nätverk…).
3. När den gamla huvudplatsen kommer tillbaka frågar den vad den ska göra: **Diventa secondaria** (Bli sekundär) eller **Resta principale** (Förbli huvudplats).

Löpnummer som två platser har skickat medan nätverket var nere påpekas (**Vedi** (Visa) visar listan), men ändras aldrig: motstationerna har skrivit upp just dem. Remsan om att nätverket är nere stängs av i **Impostazioni › Rete… › Rete caduta** (Inställningar › Nätverk… › Nätverket nere).

### Sändningsregler

Med **Regole di trasmissione** (Sändningsregler) inställt på «Automatica (dal contest e dalla categoria)» (Automatisk (från contesten och klassen)) kommer reglerna från den öppna contestens regelverk och från klassen (kapitel 4):

| Klass | Contest | Regler |
|---|---|---|
| single-op | alla | en signal i taget; bandbyten bara om klassen begränsar dem (t.ex. EUHFC: 10 byten av band och trafiksätt per timme) |
| MULTI-OP, LIMITED eller UNLIMITED | alla | en signal per band |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | två signaler på olika band, högst 8 bandbyten per timme per sändare |
| MULTI-OP, TWO | ARRL DX | som ovan, med 6 byten per timme |
| MULTI-OP, TWO | IARU HF | två signaler på olika band |
| MULTI-OP, ONE | CQ WW CW och SSB, All Asian, ARI DX, Russian DX, SAC | run plus mult-station på ett annat band, bara nya multiplikatorer; 10 minuter per band |
| MULTI-OP, ONE | CQ WW RTTY | run plus mult-station på ett annat band, bara nya multiplikatorer; högst 8 bandbyten per timme per sändare |
| MULTI-OP | WAE | run plus mult-stationer på andra band, bara nya multiplikatorer; 10 minuter per band bara för run |
| MULTI-OP, ONE | CQ WPX, ARRL DX | en signal i taget, högst 10 bandbyten per timme |
| MULTI-OP, ONE | IARU HF | en signal i taget, 10 minuter per band |
| MULTI-OP, ONE | WW Digi | en signal i taget, högst 8 bandbyten per timme |
| MULTI-OP, ONE | ARRL 10 m | en signal i taget |

Övriga contester följer sin definition. Fönstret talar om vilken regel som gäller för den öppna contesten. De övriga alternativen i listan tvingar fram ett visst regelverk.

Före varje sändning (makro, röst, TUNE, CW-tangentbord) begär platsen tillstånd; om reglerna inte tillåter det startar inte sändningen och fältet längst ned säger varför. Mult-stationen sänder bara om den aktuella anropssignalen är en ny multiplikator, där regeln kräver det.

**TX VIETATO** (TX FÖRBJUDET). När regeln inte låter dig sända blinkar en röd ruta ovanför loggen med den gula texten **TX FÖRBJUDET**, orsaken och hur lång tid som återstår: «20 m fritt kl. 18:32 · 4:10 kvar», «bytena är slut: fritt kl. …», «mult-station: bara nya multiplikatorer», «det är run-stationens band», eller vilken plats som sänder. CW, RTTY, digitala trafiksätt, röstmeddelanden och TUNE är spärrade, även om nätverket går ned; **inte mikrofonen**: i telefoni bestämmer du. Ett QSO som görs medan regeln förbjöd det stannar i loggen och hamnar bland dem som ska granskas (kapitel 5). Rutan stängs av i **Impostazioni › Rete… › TX VIETATO** (Inställningar › Nätverk… › TX FÖRBJUDET); spärren är kvar.

**En operatör, två datorer och två radior.** Ett QSO-meddelande stoppar den andra radions CQ, även det automatiska; för att starta det igen trycker du på F1. Om den andra håller på att skicka ett QSO-meddelande väntar ditt och går iväg av sig självt när det är klart, i högst 30 sekunder; **Esc** tar bort det. Här gör den andra radions signal inte att **TX VIETATO** (TX FÖRBJUDET) visas.

**Flera operatörer på samma band.** QSO:t går före CQ:t. Om en annan plats är i QSO stannar ditt automatiska CQ, sändningsraden säger vem det väntar på («CQ: väntar, POSTO2 är i QSO med DL1ABC») och sedan fortsätter det av sig självt. Den andras QSO räknas så länge den har anropssignalen i fältet, och i 45 sekunder efter dess senaste sändning. F1 för hand, utan automatiskt CQ, går iväg direkt. Det stängs av i **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Inställningar › Nätverk… › Automatisk CQ och de andras QSO).

**Vem som gjorde QSO:t.** Skriv **RUN** eller **MULT** i anropssignalfältet för att ange om den här datorn är sändare 1 eller 2. Även med en enda dator gäller de för de QSO som följer, om klassen har två signaler. Numret hamnar i den sista kolumnen i Cabrillo och rättas i **Modifica QSO** (Redigera QSO).

> ⚠ Varning: Reglerna kommer från contesternas definitioner och regelverken ändras från år till år: kontrollera dem före tävlingen. Multioperatör har bara provats i simulerade prov, inte med två riktiga datorer i nätverk: gör ett prov före contesten.

### IAC i grupp: flera operatörer, var och en med sin anropssignal

I IAC används varje anropssignal bara av sin innehavare. En grupp kan köra med en enda logg, från samma dator eller från flera datorer i nätverk: varje operatör har sina egna dubbletter, sina bonusar, sina poäng och sina EDI-filer. Med en sektionssignal (IQ) förblir loggen en enda, med operatörerna i operatörsfältet.

**Operatörerna.** I **Impostazioni › Operatori, ognuno col suo nominativo…** (Inställningar › Operatörer, var och en med sin anropssignal…) trycker du på **Aggiungi un operatore** (Lägg till en operatör) och skriver anropssignal, lokator, watt, namn, e-post, PClub (ARI-sektionens kod, 3 tecken) och, om det behövs, underklassen. Tom lokator och tomma watt är samma som för loggens innehavare. Högst upp står reglerna som man bör känna till innan man börjar. Om du rättar en anropssignal, även innehavarens, ändras den i de QSO som redan är gjorda och i posterna att slutföra, här och på de andra anslutna platserna; den som kör där med den anropssignalen får den rätta. En ny logg påbörjas av innehavaren.

**Byta operatör.** Klicka på anropssignalen bredvid **Operatore:** (Operatör:), under fälten, och välj vem som kör nu; eller skriv **OPON** och Enter. Från och med då är anropssignal, lokator och effekt operatörens egna i meddelandena, i QSO:na och i poängen. I loggen visar kolumnen **Operatore** (Operatör) vems varje QSO är. När loggen öppnas igen fortsätter den med den som körde.

**Flera datorer i nätverk.** Varje QSO förblir den operatörs som gjorde det. Men **operatörernas uppgifter skickas inte över nätverket**: anropssignal, lokator och resten måste skrivas in på varje dator. Bara rättelsen av en anropssignal skickas, till de datorer som är anslutna just då: på en dator som var frånkopplad rättar du den där också. Om det kommer ett QSO från en operatör som inte finns där visas **⚠ ANROPSSIGNAL: att komplettera** på raden **Operatore** (Operatör): klicka, kontrollera anropssignal och lokator, sedan **OK**. Den operatörens QSO räknas inte för de andra; så länge lokatorn är tom räknas kilometrarna från innehavarens. Om det står «?» i stället för anropssignalen skriver du vem som gjorde de QSO:na.

**Kopiera från föregående logg.** Förbereder en lista, **loggar inga QSO**: regelverket kräver att varje operatör verkligen gör sitt eget.

- Listan visar de stationer som den tidigare operatören, eller en annan som du väljer, har kört på det bandet och i den omgången.
- Ett klick på en station, eller **Alt+D** för den första, sätter anropssignalen och lokatorn i fälten, att bekräfta. Frekvensen ändras inte och ingenting sänds.
- Anropa stationen och gör QSO:t: det hamnar i loggen med Enter, med sin egen rapport och sin egen tid. Sedan försvinner stationen ur listan.

**En EDI per operatör och per band.** **File › Prepara i log EDI per l'invio…** (Arkiv › Förbered EDI-loggar för insändning…) skriver alla på en gång; med **File di:** (Filer för:) väljer du vems kontroll du vill se. Var och en skickar in sina egna. Underklassen (NEWBIE, PORTATILE) hamnar i filens anmärkningar. Om du importerar en EDI-, Cabrillo- eller ADIF-fil från en operatör som inte finns i loggen kommer operatören med i gruppen med sina QSO; sammanfattningen före importen säger det. Kontrollera sedan operatörens uppgifter bland operatörerna.

**Vad som skickas ut, och med vilken anropssignal.** Ett QSO skickas bara ut med anropssignalen för den som gjorde det. Där tjänsten bara har en anropssignal lämnas de andra QSO:na utanför och ett meddelande säger hur många de är.

| Utgång | QSO som skickas | Anropssignal |
|---|---|---|
| LoTW, och QRZ från sändningsfönstret | de som gjorts av den som kör nu; för de andra byter du operatör och upprepar | den som kör, med sin Station Location och sin QRZ-nyckel |
| QRZ, medan du kör | innehavarens | innehavaren |
| Club Log | bara en operatörs | den som står i **Nominativo del log** (Loggens anropssignal); om det är tomt, innehavaren |
| QLog, ADIF, CSV, QSL-etiketter | alla | var och en sin |
| Sändningsvägar för UDP | alla; om vägen har ett **nominativo di stazione** (stationsanropssignal), bara dess egna | var och en sin |
| Cabrillo och sammanfattning | de som gjorts av den som kör nu | den som kör |
| EDI | alla, en fil per operatör och per band | var och en sin |
| Onlinepoäng | poängen för den som kör nu | den som kör |
| Kopia till stationsloggen | de med den loggens anropssignal | stationsloggens |

> ℹ Obs: En varning visas om din anropssignal har /QRP, /P eller /M, eller om du i grupp är i CW eller i ett digitalt trafiksätt: regelverket förbjuder det, programmet spärrar inte. Aldrig två operatörer i sändning samtidigt. Raden **Operatore** (Operatör) stängs av med **Operatori in gruppo** (Operatörer i grupp, kapitel 15).

## 13. Nätverk: Club Log, QRZ, QLog, onlinepoäng, WSJT-X

Allt i **Impostazioni › Rete…** (Inställningar › Nätverk…); med OK startar anslutningarna om.

### Andra program (UDP)

**Messaggi UDP come N1MM** (UDP-meddelanden som N1MM) (till 127.0.0.1:12060): RadioInfo och spottar, för program som HamContestMap, rotorer, statistik och **banddekodrar i nätverket**. QSO:erna skickas via sändningsvägarna. Flera mål skiljs åt med mellanslag, t.ex. `127.0.0.1:12060 192.168.1.255:12060` (det andra är hemnätets broadcast).

**RadioInfo** skickas **direkt** vid varje byte av band, mode, sändning (början och slut på TX), split eller TX-frekvens, Run/S&P, och när frekvensen flyttas mer än tröskeln **RadioInfo subito oltre (Hz)** (RadioInfo direkt över, Hz) (standard 1000 Hz; små förflyttningar summeras). Täta ändringar, som en snabbt vriden VFO, samlas ihop: högst 5 paket per sekund, och det senaste tillståndet skickas alltid. Utan ändringar skickas det ändå var 10:e sekund, som i N1MM. Paketet har fälten från N1MM:s dokumentation: `Freq` och `TXFreq` i **tiotal Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` och `FocusRadioNr` (i dag 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (operatören som kör), `FunctionKeyCaption` (senast använda F-tangent), `RadioName` och `IsConnected` (radion ansluten via CAT).

**Banddekodrar i nätverket.** Banddekodrar som läser N1MM:s RadioInfo, som **StationLink 8** och **GhostBD** från HRS (Ham Radio Server), växlar antenner och filter utifrån `Freq` och `RadioNr`: lägg till banddekoderns adress (eller nätets broadcast) med porten den lyssnar på, oftast 12060, i målet. I StationLink är skalan «Hz per unit = 10». Med direktsändningen växlar banddekodern strax efter bandbytet, inte upp till 10 sekunder senare.

**Vie d'invio dei QSO** (Sändningsvägar för QSO:er): varje loggat QSO skickas ut på alla påslagna vägar, så många man vill, var och en med eget format, adress och port (flera mottagare med «;»):

| Format | För | Anmärkningar |
|---|---|---|
| N1MM (XML) | HamConnect från HamAward (127.0.0.1:12060), N1MM och program som läser det | även rättelser och raderingar av QSO:er |
| WSJT-X ADIF | stationsloggar som tar emot QSO:er från WSJT-X (t.ex. Log4OM på 2237), andra logginstanser | som meddelandet «Logged ADIF» från WSJT-X |
| ADIF | loggar som tar emot ett QSO i ADIF via UDP | ren ADIF-text |

En vägs **nominativo di stazione** (stationsanropssignal) ersätter din egen på den vägen: den används för ett Award på HamAward, som vill ha specialstationens anropssignal. I grupp i IAC skickar vägen däremot bara QSO med den anropssignalen (kapitel 12). Som standard finns två vägar: HamConnect/N1MM och stationsloggen på 2237 (av).

> ⚠ Varning: Skicka inte en väg till samma port som YA-CONTEST tar emot från WSJT-X på: två program på samma maskin kan inte lyssna på samma port (utom med multicast). YA-CONTEST:s egna QSO:er som kommer tillbaka ignoreras i alla fall.

**WSJT-X / JTDX / MSHV / NBMODES** (standard avslaget, port 2237): avkodningarna visas i Testo ricevuto (Mottagen text), QSO som loggats av WSJT-X hamnar automatiskt i loggen («Registrato da …», Loggat av …), med den avkodade lokatorn om utväxlingen inte innehåller den; samma QSO som kommer två gånger kasseras. Trafiksättet följer WSJT-X bara om radion är i DATA eller om CAT saknas; i CW, SSB och FM förblir det radions. I contester utan telefoni följer det WSJT-X även i SSB. Utan CAT är det WSJT-X som anger bandet: 28,074 MHz är 10 meter, eller 144 MHz om den transvertern finns i **Tabella per banda…** (Tabell per band…) och contesten bara är VHF. Om contesten inte tillåter det trafiksättet hamnar QSO:t inte i loggen: det stannar i WSJT-X:s, och ett meddelande säger det. Om porten redan används av ett annat program (JTAlert, GridTracker, en annan loggare), använd **Indirizzo multicast** (Multicastadress) 224.0.0.1, samma i WSJT-X (Settings › Reporting › UDP Server): så tar alla emot. Bara programmen som körs på den här datorn räknas; om din WSJT-X finns på en annan dator slår du på **Da un altro PC** (Från en annan dator).

### Onlinepoäng

Onlinepoäng publicerar din deklarerade poäng på resultattavlor i realtid medan contesten pågår. **Som standard är det avstängt**: YA-CONTEST skickar ingenting förrän du slår på det.

**Så slår du på det.** På två sätt, valfritt:

- för en enda contest: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Inställningar › Uppgifter och klass för denna contest… › Skicka poäng), eller **Impostazioni › Rete… › Questo contest** (Inställningar › Nätverk… › Denna contest);
- för alla contester: **Impostazioni › Rete… › Tutti i contest** (Inställningar › Nätverk… › Alla contester).

Nya contester startar alltid avstängda, om du inte har valt **Tutti i contest** (Alla contester).

**Vad som skickas och till vem.** Var **n:e minut** (standard 5, från 2 till 60) skickas ett XML-meddelande `<dynamicresults>`, samma format som N1MM, Win-Test, DXLog och QARTest. Det innehåller:

- anropssignal, operatörer (bara anropssignalerna) och klubb;
- contestklassen: operatör, assistans (ASSISTED eller NON-ASSISTED), band, effekt, mode, sändare, station, tid och overlay;
- CQ- och ITU-zon, sektion eller provins, DXCC-prefix och lokator;
- för varje band QSO, poäng och multiplikatorer; sedan totalerna och poängen.

Loggen skickas inte: inga körda anropssignaler, ingen e-post, ingen adress. Välj servrarna:

| Server | Hur det skickas | Konto |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST till `https://contestonlinescore.com/post/`, XML i UTF-8, HTTP Basic-autentisering | Gratis profil på contestonlinescore.com/profile: **Nominativo COSB** (Anropssignal COSB) och **Password COSB** (Lösenord COSB). Huvudanropssignalen autentiserar även profilens andra anropssignaler. |
| **contestscope.com** (ContestScope) | Ingen separat sändning: ContestScope visar poängen som kommit till COSB | Att bocka i den slår på COSB. ContestScope-kontot behövs bara för de personliga vyerna (MY RACE, Cockpit). |
| **contest.run** (Live Score från R4WW) | POST till `http://contest.run`, samma XML | Valfritt. Utan **utente** (användare) och **password** (lösenord) är sändningen anonym och under contesten visas anropssignalen delvis dold. Med en registrerad användare (gratis, måste stämma med anropssignalen i contesten) är poängen skyddad. Den dokumenterade adressen är inte krypterad. |
| **Altri server** (Andra servrar) | En per rad, samma XML (t.ex. `https://hamscore.com/postxml/`), med gemensamma **Utente** (Användare) och **Password** (Lösenord) | Beroende på servern. |

Vissa contester har olika namn på olika servrar, och YA-CONTEST anpassar dem själv. Till exempel blir Contest delle Sezioni ARI ARI-SEZIONI. IARU R1 VHF blir VHF-REG-1 på COSB och REG1-50, REG1-145 eller REG1-432-UP på contest.run, beroende på klassens band.

**Fel och nya försök.** Fältet visar en varning bara när resultatet ändras. Varningarna är på italienska: anropssignal eller lösenord inte godkända, contesten stängd eller inte igenkänd, klassen avvisad, servern inte nåbar. Utan nätverk, eller om servern tillfälligt är nere, görs nya försök efter 1, 2, 4… minuter, aldrig oftare än det valda intervallet. Fel som inte löser sig själva, som ett felaktigt lösenord eller en stängd contest, provas igen först vid nästa intervall. Bara den senaste poängen räknas: mellanliggande som inte skickats kastas. **Ultimo invio** (Senaste sändning) visar resultatet och **Invia ora** (Skicka nu) skickar direkt, med de redan sparade inställningarna.

**När den skickas.** Poängen skickas av sig själv under tävlingen och upp till 6 timmar efter slutet. Om du öppnar loggen senare för att rätta den skickas ingenting mer; **Invia ora** (Skicka nu) skickar den ändå, en gång. Om programmet inte känner till contestens datum skickas den alltid.

> ℹ Obs: Jämfört med tidigare versioner har sändningen gått över till det format som contestonlinescore.com dokumenterar: rå XML med anropssignal och lösenord. Tidigare skickades ett formulärfält utan autentisering. Om du hade slagit på **Invia il punteggio** (Skicka poäng) behålls valet och gäller för alla contester. Vid första starten påminner en varning om att ange anropssignal och lösenord för COSB. Om du inte hade slagit på det förblir det avstängt.

> ⚠ Varning: Vissa regelverk begränsar vad en NON-ASSISTED-station får titta på under contesten. ContestScope döljer till exempel banddetaljer beroende på den deklarerade klassen. Kontrollera contestens regler.

### Säkerhetskopia

**Cartella di copia (anche cloud)** (Kopieringsmapp (även moln)): till exempel mappen för OneDrive eller Dropbox, eller ett USB-minne. Skriv in den eller välj den med **Sfoglia…** (Bläddra…). Loggen kopieras var 10:e QSO och var 10:e minut till en ny fil, `… .copia-data-ora.yalog`; de senaste 5 kopiorna av varje logg finns kvar.

Om mappen saknas föreslår en gul remsa högst upp den när du öppnar en ny contest: **Scegli la cartella…** (Välj mappen…), **Non chiedermelo più** (Fråga mig inte igen) eller **Chiudi** (Stäng) (rutan **Senza cartella** (Utan mapp)). Om kopian slutar fungera, till exempel för att USB-minnet har lossnat, säger remsan det med orsaken tills den fungerar igen; den öppna loggen är orörd.

### Club Log

Med **Invia i QSO a Club Log** (Skicka QSO till Club Log) går varje nyss loggat QSO till clublog.org i contesten **DXpedition**; med **Anche nei contest** (Även i contester) i alla contester. Utan nätverk stannar QSO:na i kön och skickas när nätverket kommer tillbaka. Om Club Log nekar ett QSO säger fältet längst ned vilket och varför, och de andra fortsätter att skickas. Det krävs **E-mail** (E-post), **Password** (Lösenord; helst Club Logs «Application Password»), **Nominativo del log** (Loggens anropssignal; tomt = den öppna contestens) och **Chiave API** (API-nyckel), som Club Log lämnar ut på begäran via sin helpdesk.

**File › Invia tutto il log a Club Log** (Arkiv › Skicka hela loggen till Club Log) skickar hela loggen i en fil: för den första uppladdningen eller efter ett långt avbrott i nätverket. I grupp i IAC skickas bara QSO med en anropssignal (kapitel 12).

### QRZ.com

**Cerca i nominativi su QRZ** (Slå upp anropssignaler på QRZ): efter en kort paus i skrivandet visas namn, ort, lokator, QSL-manager och LoTW under fältet. Fullständiga uppgifter med QRZ:s XML-abonnemang; utan det bara en del. **Invia i QSO al logbook QRZ** (Skicka QSO till QRZ-loggboken; DXpedition, eller även i contester) med **Chiave API del logbook** (Loggbokens API-nyckel), som kopieras från loggbokens inställningar på qrz.com. I grupp i IAC skickas bara innehavarens QSO av sig själva (kapitel 12).

> ℹ Obs: I contester som förbjuder databaser med anropssignaler (WRTC) använder check partial bara redan körda anropssignaler, och N+1 och QRZ är avslagna.

**LoTW och QRZ efter contesten.** **File › Invia i QSO a LoTW e QRZ…** (Arkiv › Skicka QSO till LoTW och QRZ…) skickar de QSO i den öppna loggen som du ännu inte skickat till de två plattformarna. Det gäller för alla contester och för stationsloggen. Kryssa för vart du vill skicka och tryck på **Invia** (Skicka); under varje post visas resultatet, och i loggen antecknas vad som redan har skickats. I grupp i IAC skickas bara QSO för den operatör som kör (kapitel 12).

- **LoTW** går via ARRL:s **TQSL**, som måste vara installerat med ditt certifikat. Välj **Station Location** (den måste gälla anropssignalen som använts i loggen). Certifikatets lösenord, om det finns ett, frågar TQSL efter.
- **QRZ.com** kräver **Chiave API del logbook** (Loggbokens API-nyckel), som finns i loggbokens inställningar på qrz.com. QSO skickas ett i taget, ungefär två i sekunden: 1000 QSO tar runt tio minuter. **Ferma** (Stoppa) avbryter; nästa gång fortsätter det där du var.

Dubbletter och QSO med «Non contare» (Räkna inte) skickas inte. Ett QSO som rättats efter att det skickats hamnar åter bland dem som ska skickas. **Invia di nuovo anche i QSO già inviati** (Skicka även redan skickade QSO igen) börjar om från början: QRZ och LoTW känner igen dubbletter.

### QLog

[QLog](https://github.com/foldynl/QLog) är OK1MLG:s stationsloggbok. Med **Invia i QSO a QLog** (Skicka QSO till QLog) (Impostazioni › Rete › QLog — Inställningar › Nätverk › QLog) hamnar varje loggat QSO också i QLog:s logg, i alla contester (inte dubbletter). **File › Invia tutto il log a QLog** (Arkiv › Skicka hela loggen till QLog) skickar hela loggen och hoppar över QSO som QLog redan har (samma anropssignal, band, mode och minut): det kan upprepas utan att skapa dubbletter. Det finns två **metoder**:

- **Database (qlog.db)** (Databas): YA-CONTEST skriver direkt i QLog:s fil. Tom **File qlog.db** (Fil qlog.db) = standardfilen: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Bläddra…) för en annan fil. Innan YA-CONTEST skriver kontrollerar det loggens schemaversion (provad upp till 45) och de kolumner som behövs: känner det inte igen dem skriver det inte och säger det. Med **Copia di sicurezza** (Säkerhetskopia) på kopieras qlog.db före första skrivningen i varje session till en fil bredvid originalet (`qlog.db.yacontest-data-ora.bak`, de 5 senaste sparas). **Prova** (Testa) öppnar filen skrivskyddad och visar dess schema.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST skickar varje QSO så som WSJT-X gör till **Indirizzo UDP di QLog** (QLog:s UDP-adress) (standard 127.0.0.1:2237; i QLog: Inställningar › WSJT-X). Det är den säkraste metoden medan QLog är öppet: QLog loggar QSO:t själv, med sin stationsprofil. Om även YA-CONTEST tar emot från WSJT-X på 2237, byt en av de två portarna.

Vad som går över: anropssignal, datum och tid, frekvens, band, mode och submode, rapporter, skickad och mottagen utväxling (STX/SRX och STX_STRING/SRX_STRING), lokator och avstånd om de finns, CONTEST_ID (contestens Cabrillo-namn), operatör, stationens anropssignal och lokator, DXCC-land, kontinent, CQ- och ITU-zoner (från cty.dat), effekt, kommentar. ADIF-fält utan kolumn i QLog (som YA-CONTEST:s fullständiga utväxling) hamnar i QLog:s fält «fields» och kommer ut igen i dess ADIF-exporter.

> ⚠ Varning: Med metoden Database och QLog öppet finns QSO:erna direkt i filen, men QLog:s loggtabell uppdateras inte av sig själv: QLog läser om tabellen när du byter filter eller söker, när du loggar ett QSO i QLog eller vid omstart. YA-CONTEST skriver bara nya rader och rör aldrig QLog:s rader: **rättelser och raderingar som görs i YA-CONTEST når inte QLog** (med ingen av metoderna); de måste göras om i QLog.

## 14. Export och insändning av loggen

Menyn **File › Esporta** (Arkiv › Exportera):

| Alternativ | Fil |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = dagen för det första QSO:t), Cabrillo 3 med contestens huvud och klass, den uppgivna poängen och QTC:na. Samma fönster som för **Prepara il Cabrillo per l'invio** (Förbered Cabrillo för insändning) öppnas |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | en fil per band (REG1TEST), aldrig olika band i samma fil: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, i den mapp du väljer; om regelverket vill ha ett eget namn används det (Romagna: `NOMINATIVO_432F.edi`); varje QSO:s mode i SSB/CW härleds ur de två rapporterna (2 siffror = telefoni, 3 siffror = CW): 1 SSB, 2 CW, 3 sänt SSB och mottaget CW, 4 sänt CW och mottaget SSB. För ett blandat QSO räcker det att rätta den mottagna rapporten. Rapporter som slutar på s, a eller m (59s, 55a) står kvar som du skrev dem och ändrar inte moden |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (QSL-etiketter (CSV för utskrift)…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Poängsammanfattning…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO, poäng och multiplikatorer per band, dubbletter, QTC, ODX, poängsumma |

Särdrag i Cabrillo, enligt regelverken:

- LOCATION: delstat eller sektion för USA och Kanada, «DX» för övriga; för ARI Sezioni och 40/80 ASC-koden (eller NM);
- RST i utväxlingen bara om contesten föreskriver det;
- mottaget löpnummer med 3 siffror («7» → «007»);
- IOTA-referenser i formen med bindestreck (EU-031) i contester med IOTA-fält;
- sändarkolumn för WRTC, för multi-two och för de multi-single som tillåter mult-station;
- CQ WW RTTY: «DX» för stationer utanför USA och Kanada; IOTA: CATEGORY-DXPEDITION.

**Import.** **File › Importa › Log Cabrillo, ADIF o EDI…** (Arkiv › Importera › Cabrillo-, ADIF- eller EDI-logg…) visar först en sammanfattning av alla valda filer: anropssignal, datum, nya QSO och de som redan finns i loggen, samt varningarna (annan contest, annan anropssignal, utanför tiden). Med **Importa** (Importera) gör programmet en kopia av loggen bredvid originalet, lägger till QSO:na och hoppar över dem som redan finns (samma anropssignal, band, trafiksätt och minut; om filen har två i samma minut och loggen bara ett kommer det andra med). I WAE-contester följer även **QTC:na** med från Cabrillo-loggen (även från N1MM:s), både mottagna och sända, utan att de som redan finns upprepas. **File › Importa › Definizione di contest N1MM (.udc)…** (Arkiv › Importera › N1MM-contestdefinition (.udc)…) lägger till en contest (sparad i `contest` i profilen): kontrollera poäng och multiplikatorer, UDC beskriver inte alla. **Modifica › Annulla ultima modifica al log** (Redigera › Ångra senaste ändringen i loggen) tar bort allt på en gång, även QTC, också på de andra platserna.

**Importera en EDI-fil.** I sammanfattningen finns ett QSO redan i loggen om det har samma station och band inom 10 minuter (där trafiksättet räknas för dubbletter är CW och telefoni två QSO). `ERROR`-rader lämnas utanför.

Loggen skickas till arrangören via arrangörens webbplats eller per e-post, med den exporterade Cabrillo- (eller EDI-)filen.

### Förbereda Cabrillo för insändning

**File › Prepara il Cabrillo per l'invio…** (Arkiv › Förbered Cabrillo för insändning…) kontrollerar loggen igen och förbereder filen, i ett enda fönster:

- den valda **klassen** och de andra möjliga, med QSO, poäng, multiplikatorer och poängsumma för var och en och hur många QSO som skulle hamna utanför; **Passa a questa** (Byt till denna) ändrar den;
- den **uppgivna poängen**: den för din klass, inte för hela loggen (om du till exempel är i 20 m räknas 20 m);
- **vart den skickas** och sista dagen, beräknad ur regelverket: kontrollera den på contestens webbplats;
- **anmärkningarna**: uppgifter som saknas (namn, e-post, operatörer), ofullständiga utväxlingar, zoner med 00, QSO utanför tiden, band eller trafiksätt som inte omfattas, och det som regelkontrollen hittar. Dubbelklicka på en rad: rätta QSO:t.

**Salva il Cabrillo…** (Spara Cabrillo…) skriver filen; det går att spara även om det finns anmärkningar kvar. **Ricontrolla** (Kontrollera igen) gör om räkningen. **Log inviato** (Logg skickad) markerar i loggen att du har skickat in den, och tas bort om du trycker igen; knappen finns även i fönstret för EDI-loggarna.

**File › Quale categoria?…** (Arkiv › Vilken klass?…) visar bara jämförelsen mellan klasserna, även under tävlingen. Kontrollen stängs av där eller i **Dati e categoria** (Uppgifter och klass): då är den uppgivna poängen den för hela loggen.

**Loggar som ska skickas in.** Vid start påminner ett fönster om avslutade tävlingsloggar som ännu inte är märkta som skickade, med sista dagen och tiden som återstår (upp till 7 dagar efteråt): **Apri il log** (Öppna loggen), **Log inviato** (Logg skickad) eller **Ricordamelo la prossima volta** (Påminn mig nästa gång). Det stängs av i samma fönster eller i **Dati e categoria** (Uppgifter och klass).

### Förbereda EDI-loggarna för insändning

**File › Prepara i log EDI per l'invio…** (Arkiv › Förbered EDI-loggar för insändning…) skriver direkt en EDI-fil för varje kört band i `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (i den portabla versionen i `profilo/EDI`; med **Cambia cartella…** (Byt mapp…) väljer du en annan), plus rapporten `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, och kontrollerar dem som rättningsrobotarna gör (IARU/ARI-robot, VHFcc, UBN-rapporter). Överst sammanfattningen per band: QSO, dubbletter, poäng, poängsumma, ODX, sektion och klass. Därunder anmärkningarna, band för band och felen först: saknade, ogiltiga eller 4-teckens lokatorer; lokator som skiljer sig från den i databaserna (call history, MasterVHF, CALL3, vhf.csv: båda visas) eller från den som samma station gett på ett annat band; lokator lika med din; frekvens utanför filens band; omarkerade dubbletter; QSO utanför datumen eller längre än contestens längd; RST och löpnummer som saknas, inte är numeriska, upprepas eller har luckor; modekod som inte stämmer med RST; ogiltiga anropssignaler; ofullständigt huvud (PCall, PWWLo, PSect, PBand, RName, e-post i RHBBS, operatörer vid multioperatör, TName); poäng, summor och ODX omräknade; ovanliga avstånd på mikrovågorna. I Europa byts inte lokatorn under contesten: ett QSO skickat med en annan lokator, eller filer för olika band med olika PWWLo, är fel. Ett klick på en anmärkning markerar QSO:t i loggen (dubbelklicka i loggen för att rätta det); sedan **Ricontrolla e riscrivi** (Kontrollera igen och skriv om). Om regelverkets sektion inte valts säger fönstret det och **Dati e categoria…** (Uppgifter och klass…) låter dig välja den. **Apri cartella** (Öppna mapp) visar filerna som är klara att ladda upp på contestens webbplats. Om du har ändrat en EDI-fil för hand skriver programmet inte om den på egen hand: det frågar **Tieni il mio** (Behåll min) eller **Riscrivi** (Skriv om). En fil som behålls förblir som den är även om du rättar loggen senare; **Ricontrolla e riscrivi** (Kontrollera igen och skriv om) frågar på nytt.

**Vart loggen skickas.** Högst upp finns adressen som loggarna ska skickas till, sista dagen och anmärkningarna ur regelverket, med **Apri** (Öppna) för att gå till webbplatsen eller e-posten. Programmet skickar ingenting av sig självt. Om banden har olika sista dag visar kolumnen **Entro il** (Senast den), bredvid varje band, dess datum; högst upp och i påminnelsen vid start står det närmaste. I grupp i IAC finns en fil för varje operatör och för varje band (kapitel 12).

**Sektion och stationsuppgifter.** Sektionen väljs band för band i tabellen. **Stazione per banda…** (Station per band…) håller effekt, antenn, höjd och radio för varje band, och gäller för alla contester; en tom ruta tar stationens gemensamma uppgift. Om operatörerna som står i filen inte är de som gjort QSO:na säger en rad det och **Usa chi ha fatto i QSO** (Använd dem som gjort QSO:na) rättar till det; **Elenco della stazione** (Stationens lista) går tillbaka till den tidigare. Val som görs band för band gäller bara för den loggen; om du ändrar sektion eller operatörer i **Dati e categoria** (Uppgifter och klass) gäller de nya på alla band.

**QSO med 0 poäng.** QSO med «Non contare» (Räkna inte) skrivs som en `ERROR`-rad. De som gjorts efter slutet, utöver klassens 6 timmar, utan lokator eller med 4-teckens lokator där det krävs 6 stannar i filen med 0 poäng, utanför summorna.

Kontrollen påpekar även: aldrig sedd anropssignal nästan lika med en känd från samma lokator, lokator som skiljer sig från en stations vanliga, anropssignaler längre än 14 tecken, rader längre än 75 tecken, accentbokstäver, upprepade eller felordnade poster i huvudet.

### Statistik och loggkontroll

**Fil › Statistik och loggkontroll…** skapar webbsidor att publicera: poäng, QSO per timme och per band, kontinenter, multiplikatorer, länder och en zoombar karta med DXCC-länder, call areas, rutor och IOTA-grupper. I contester med lokator finns även avstånden och de längsta QSO:na. Sidorna kan öppnas även utan internet och kopieras som de är till valfritt webbutrymme.

**Den öppna contesten**: sidan för din logg.

**En mapp med loggar**: Cabrillo-, EDI- eller `.yalog`-loggar från flera stationer, till exempel dem en arrangör har fått in. Programmet känner igen contesten, räknar om poängen och söker varje QSO i motstationens logg. Utfallen är:

| Utfall | Betydelse |
|---|---|
| bekräftat | de två loggarna stämmer överens |
| kan inte verifieras | den andra stationen har inte skickat in logg: QSO:t gäller |
| fel anropssignal | QSO:t finns i loggen hos en station med nästan samma anropssignal: struket |
| fel utväxling | den skrivna utväxlingen är inte den sända: struket |
| saknas i andra loggen | den andra stationen har skickat in logg, men QSO:t finns inte där: struket |
| annat band | de två stationerna har skrivit det på olika band: struket |
| annan tid | de två tiderna ligger för långt isär: QSO:t gäller, med en varning |
| inte tillåtet | utanför tiden, band som inte ingår eller inte tillåtet enligt reglerna: struket |

Tillåten tidsskillnad och straff väljs i fönstret. RST jämförs inte. WAE:s QTC-rader korskontrolleras inte. Resultatlistan är programmets beräkning, inte contestens officiella resultat.

**Jämförelse av 2–4 loggar från samma contest**: en sida med poäng och QSO timme för timme, QSO och multiplikatorer per band, pauser och stationer som bara en har kört. För varje station listas de missade multiplikatorerna, med tid och anropssignal på den som körde dem. Det går också bra med din egen logg från olika år. Sidan innehåller QSO från alla jämförda loggar: publicera den bara om de som gjort dem går med på det.

Under varje stations karta visar **Spela upp contesten** förbindelserna i den ordning de kom; med reglaget går man till en viss tidpunkt.

I CW-contester listar kontrollen även de tecken som oftast kopierats fel, till exempel 5 skrivet som H: var och en får sina egna i den privata rapporten, allas visas på startsidan.

Resultatet hamnar i `Documenti/YA-CONTEST/statistiche`: mappen `sito` ska publiceras; mappen `rapporti-privati` har en fil per station med dess fel och **ska inte publiceras**: var och en får sin egen. På sidorna finns inga namn, e-postadresser, postadresser eller stationens exakta lokator, bara rutan (JN70).

IOTA-grupperna visas på kartan om du har hämtat listan (**Inställningar › Databaser**): fyllda de som körts på valt band, med bara kontur de som körts på andra band. Till sidorna går bara de körda grupperna, inte listan.

Samma sak utan fönster, från kommandoraden:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

Det första kommandot behöver bara `--statistiche`, det andra två loggar; resten kan utelämnas.

## 15. Inställningar, ett fönster i taget

### Band för denna plats

Öppnas av sig själv första gången på varje dator, aldrig under en contest, och öppnas igen från **Impostazioni › Bande di questa postazione…** (Inställningar › Band för denna plats…; även från menyn **Aiuto** (Hjälp)). Markera de band du kan använda härifrån: de övriga försvinner från knappar, spotmeddelanden och tabeller, men de spärras inte.

- Om radion går till ett band som inte är valt följer programmet den, loggar och säger det en gång, med **Aggiungila** (Lägg till det) eller **Nascondi** (Dölj).
- QSO som redan finns i loggen syns och räknas alltid.
- Om du stänger fönstret utan att svara finns alla band kvar.
- För att alltid se allt stänger du av **Impostazioni › Nascondi le bande che questa postazione non usa** (Inställningar › Dölj banden som denna plats inte använder).

### Guidad kontroll

I en ny installation öppnas den av sig själv vid första starten; den som uppdaterar ser i stället, bara en gång, en kort guide med bara de **nya alternativen**. Den öppnas inte under en contest. Den öppnas igen när du vill från **Aiuto › Verifica guidata delle impostazioni…** (Hjälp › Guidad kontroll av inställningarna…), och den korta från **Aiuto › Opzioni nuove di questa versione…** (Hjälp › Nya alternativ i denna version…). Bara de steg som behövs för dina band och din utrustning visas; **Mostra tutto** (Visa allt) visar alla 16:

| Steg | Vad det kontrollerar |
|---|---|
| Lingua (Språk) | menyernas och fönstrens språk |
| Stazione (Station) | anropssignal och lokator |
| Bande di questa postazione (Band för denna plats) | banden du använder från den här datorn, och om VHF-modulen öppnas av sig själv |
| Radio | CAT-anslutning, med testet «leggi frequenza e modo» (läs frekvens och trafiksätt; det bara läser) |
| Trasmissione (Sändning) | PTT, CW och RTTY, med ett prov i luften |
| Audio (Ljud) | radions ljudkort, med mätning av nivån (bara lyssning) |
| Messaggi F1–F6 (Meddelanden F1–F6) | de första sex meddelandena |
| Avvisi in gara (Varningar under tävlingen) | trafiksätt eller band som inte är tillåtet, tävlingens slut, redan körda röster i grått |
| Contest VHF (VHF-contester) | lokatorer, halvfärdiga QSO, plats för CQ:t och VHF-modulens guide |
| Cluster e rete (Kluster och nätverk) | kluster, onlinepoäng och övriga tjänster |
| Rotore e amplificatore (Rotor och slutsteg) | bara om du styr dem från datorn: varje rotors band, ändlägen, förbjudna sektorer och testet på 10° |
| Banche dati e ora (Databaser och tid) | cty.dat, MASTER.SCP och datorns klocka |
| Copia di sicurezza (Säkerhetskopia) | mappen för loggens kopior |
| Aggiornamenti (Uppdateringar) | om de ska sökas och installeras av sig själva |
| Funzioni facoltative (Valfria funktioner) | fri inmatning, mellanslag som hoppar över rapporterna, uppspelning av de senaste 30 sekunderna, dolda avlägsna spottar: alla av som standard |
| Riepilogo (Sammanfattning) | vad som återstår att kontrollera |

Bredvid varje steg står ✓ (i ordning), **!** (att kontrollera) eller **–** (används inte). **Avanti** (Nästa; även Enter) och **Indietro** (Tillbaka) flyttar mellan stegen; **Salta questo passo** (Hoppa över detta steg) går vidare och sammanfattningen påminner dig om det; **Finisci dopo** (Gör klart senare; eller Esc) stänger, och vid nästa start fortsätter den därifrån; **Non mostrarla più** (Visa den inte igen) stänger av den. Valen är desamma som i fönstren i det här kapitlet: guiden öppnar samma fönster. Vid första starten stängs den också av från **Impostazioni › Verifica guidata al primo avvio** (Inställningar › Guidad kontroll vid första start). I den korta guiden minns **Finisci dopo** (Gör klart senare) steget, men den öppnas inte igen av sig själv: du hittar den i **Aiuto** (Hjälp). Den stängs av från **Impostazioni › Opzioni nuove dopo un aggiornamento** (Inställningar › Nya alternativ efter en uppdatering).

> ⚠ Varning: I steget **Trasmissione** (Sändning) sänder knappen TUNE på riktigt, under de valda sekunderna. Anslut först en konstlast, eller ställ effekten på minimum på en ledig frekvens i din antenns band. Den startar bara med ett klick eller med mellanslagstangenten, aldrig med Enter; Esc stoppar den. I steget **Rotore e amplificatore** (Rotor och slutsteg) rör knappen **Prova: gira di 10°** (Test: vrid 10°) antennen på riktigt, bara med ett klick; **STOP** stoppar den.

### Stazione (Station)

| Fält | Vad det gör |
|---|---|
| Nominativo (Anropssignal) | din anropssignal |
| Locatore (6 caratteri) (Lokator (6 tecken)) | för avstånd, azimut och VHF-contester |
| Zona CQ, Zona ITU (CQ-zon, ITU-zon) | härleds ur anropssignalen (cty.dat) vid varje ändring; ändra dem bara om du kör från en annan zon |
| Sezione / stato (ARRL, RAC…) (Sektion / delstat) | delstat eller sektion för USA och Kanada; alla andra «DX», som fylls i automatiskt |
| Provincia (Provins) | provinsens förkortning (t.ex. NA): ARI DX, 40/80, italienska contester |
| Codice ASC Sezione ARI (ASC-kod för ARI-sektion) | t.ex. C08: hamnar i fältet LOCATION för ARI Sezioni och 40/80; tomt = inte medlem (NM) |
| Club e numero socio (Klubb och medlemsnummer) | för klubbcontester (t.ex. INORC 123, MF 456); tomt = löpnummer |
| Riferimento IOTA (IOTA-referens) | bara om du sänder från en ö (t.ex. EU-031) |
| Potenza (W) (Effekt) | |
| Antenna (Antenn) | |

Med OK öppnas contesten igen och poängen räknas om.

### Radio, keyer e audio (Radio, keyer och ljud)

**Radio (CAT con Hamlib)** (Radio (CAT med Hamlib))

| Fält | Standard | Vad det gör |
|---|---|---|
| Collegamento (Anslutning) | nessuna radio | kapitel 10 |
| Radio | | modell ur Hamlibs lista |
| Porta COM del CAT (CAT:ens COM-port) | | bara för COM/USB-port |
| Indirizzo IP della radio (Radions IP-adress) | | bara för LAN |
| Porta di rete (Nätverksport) | 0 | 0 = standard (Icom 50001, Kenwood 60000) |
| Utente della radio (Radions användare) | | Icom: användare från radions Nätverk-meny; Kenwood: administratör eller KNS-användare |
| Password della radio (Radions lösenord) | | |
| Audio dalla rete (Ljud från nätverket) | av | ljudmottagning och -sändning via LAN |
| Account Kenwood (Kenwood-konto) | amministratore (administratör) | urkryssat = registrerad KNS-användare (TS-990S har bara ett konto) |
| Velocità (Hastighet) | 19200 | CAT-portens baud |
| Porta condivisa (ponte interno) (Delad port (intern brygga)) | på | behövs när CAT, PTT och nyckling ligger på samma port |
| Indirizzo rigctld (rigctld-adress) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Hamlib-mapp) | tom | tom = libhamlib i programmappen och i standardsökvägarna |
| DATA significa (DATA betyder) | enligt contesten | vad radions läge DATA ska betyda: enligt contesten, RTTY eller SSB (kapitel 10) |
| Se il CAT cade (Om CAT faller bort) | på | frekvensen i rött, bekräftelse av bandet vid första QSO:t och QSO märkta för granskning (kapitel 10) |

**Tasto Invio** (Enter-tangenten) (kapitel 5)

| Ruta | Standard | Vad den gör |
|---|---|---|
| Con Invio (Med Enter) | ESM | ESM som N1MM, eller CT/QARTest-stil |
| Scrittura libera (Fri inmatning) | av | hela QSO:t i anropssignalfältet, i valfri ordning (kapitel 5) |
| Con Spazio (Med mellanslag) | av | mellanslag hoppar över redan ifyllda rapporter (59, 599); Tab går alltid genom alla fält |
| Run/S&P automatico (Automatisk Run/S&P) | på | F1 går till RUN, vrider du VFO:n bort från CQ:t blir det S&P; bara på HF |
| Cambio di stazione in S&P (Byte av station i S&P) | på | när du vrider VFO:n tas den ännu inte anropade signalen bort ur fältet; bara på HF, över 300 Hz i CW och RTTY och 1 kHz i telefoni |
| Paese sconosciuto (Okänt land) | på | varnar om cty.dat inte känner till anropssignalen |
| Con e senza /P (Med och utan /P) | på | varnar om stationen redan finns i loggen med eller utan /P, /QRP, /M, /A |
| Manca un pezzo (En del saknas) | på | med ESM i RUN, i contester med lokator, frågar Enter bara efter det som saknas: LOC? eller NR? |
| Doppi in RUN (Dubbletter i RUN) | på | med ESM kör Enter även dubbletter; avstängt skickar det tangenten med «QSO B4» (som standard F7) |
| Modo o banda non ammessi (Trafiksätt eller band inte tillåtet) | på | varning under fälten, utifrån det aktuella bandet; QSO:t loggas ändå |
| Fine della gara (Tävlingens slut) | på | nedräkning under de sista 15 minuterna; QSO som görs efteråt ger 0 |
| QSO a metà in VHF (Halvfärdiga QSO på VHF) | på | från 50 MHz och uppåt lägger Alt+A dem i listan «Att slutföra» |
| Operatori in gruppo (Operatörer i grupp) | på | i IAC, raden «Operatore» (Operatör) under fälten och stationerna som ska köras igen (kapitel 12) |
| Locatore mai sentito (Lokator aldrig hörd) | på | markerar QSO med föreslagen och inte bekräftad lokator |
| Locatore e paese (Lokator och land) | på | varnar om det inte finns kända stationer från det landet i den rutan; inte i contester via månen |
| Nominativi in attesa in CW (Väntande anropssignaler i CW) | av | i RUN, med en väntande anropssignal, avslutar Enter QSO:t och anropar nästa i ett enda meddelande |
| QSO incompleto (Ofullständigt QSO) | varnar om att QSO:t inte är giltigt | med Ctrl+Enter: frågar, eller sparar och förbrukar numret |

**Trasmissione** (Sändning)

| Fält | Standard | Vad det gör |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (Fördröjning PTT → CW) | 50 | 0–1000; ändras per band i Tabella per banda (Tabell per band) |
| Ritardo PTT → RTTY (ms) (Fördröjning PTT → RTTY) | 150 | 0–2000 |
| Coda del PTT (ms) (PTT-efterhäng) | 30 | 0–2000; ändras per band i Tabella per banda (Tabell per band) |
| Trasmissione letta dalla radio (Sändning avläst från radion) | på | frågar radion om den sänder, även med mikrofonens PTT eller pedalen; stäng av den om radion alltid ser ut att sända |
| IC-9700: MAIN e SUB (IC-9700: MAIN och SUB) | på | logg, nummer och rotor stannar på MAIN (kapitel 10); avstängt följer de mottagaren som är vald på radion |
| Tempo massimo di trasmissione (s) (Längsta sändningstid) | 120 | 0–3600; stoppar meddelanden och programmets PTT som blivit kvar i luften. 0 = ingen gräns, under 15 gäller 15 (kapitel 10) |
| Porta PTT (DTR/RTS) (PTT-port) | tom | kapitel 10 |
| Manipolazione CW (CW-nyckling) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (CW-/Winkeyer-port) | tom | tom = PTT-porten om PTT ligger på DTR/RTS på en annan port (gränssnitt med två linjer: DTR = CW, RTS = PTT), annars CAT-porten |
| Velocità CW (WPM) (CW-hastighet) | 28 | 10–60; ändras sedan med PgUp/PgDn |
| Peso del CW (CW-vikt) | 50 | 25–75 |
| Audio e PTT via TCI (Ljud och PTT via TCI) | av | SunSDR / ExpertSDR: röstmeddelanden, AFSK och TUNE i RTTY via TCI, PTT inräknad |
| Indirizzo TCI (host:porta) (TCI-adress (host:port)) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE (sekunder)) | 5 | 1–60 |
| Numeri tagliati in CW (Förkortade siffror i CW) | solo 5NN (bara 5NN) | «solo 5NN», «5NN, 0 → T», «5NN, 0 → T, 9 → N» i det sända löpnumret (t.ex. 001 → TT1) |
| Trasmissione RTTY (RTTY-sändning) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (FSK-port) | tom | kapitel 8 |
| Tono mark (Hz) (Mark-ton) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter**: Beacon (Fyrar; på som standard), knappen **Tabella per banda…** (Tabell per band…; transverter, slutsteg, PTT-tider och förförstärkare för varje band), SDR på radions MF och SDR:ens transverter: kapitel 10.

**Filtri della radio** (Radions filter)

| Fält | Standard | Vad det gör |
|---|---|---|
| Filtro per ogni modo (Filter för varje trafiksätt) | på | vid varje byte av trafiksätt får radion filtret för det trafiksättet |
| CW, stretto / largo (Hz) (CW, smalt / brett) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, smalt / brett) | 250 / 500 | 200–3000, runt tonerna |
| SSB, stretto / largo (Hz) (SSB, smalt / brett) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (CW-mottagning)

| Fält | Standard | Vad det gör |
|---|---|---|
| Decodificatore CW (CW-avkodare) | på | CW-text från ljudingången |
| DeepCW | på där det finns | gråtonat om modellen eller ONNX Runtime saknas (Windows 7-paketet) |
| Numeri abbreviati (Förkortade siffror) | på | i det mottagna löpnumret N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (Radions CW-filter) | 500 | bredd som används när radion inte uppger sin egen: avkodaren söker där och vattenfallet visar den |
| Pitch CW (Hz) (CW-pitch) | 600 | CW-ton vid mottagning, inställd på radion |
| Nominativo dal decodificatore (Anropssignal från avkodaren) | på | i S&P hamnar den igenkända anropssignalen själv i det tomma fältet; i RUN föreslås den bara |
| Decodifica guidata da MASTER.SCP e call history (avkodning styrd av MASTER.SCP och call history) | på | anropssignaler från avkodaren och skimmrarna (CW och RTTY) jämförs med MASTER.SCP, call history, loggen och band map; osäkra med «?», mottagen text skrivs aldrig om |
| Skimmer audio (banda passante del ricevitore) (Ljudskimmer, mottagarens passband) | på | avkodar alla CW-signaler inom radions filter samtidigt och lägger dem i band map (SKM) |
| Canali dello skimmer audio (Ljudskimmerns kanaler) | 8 | signaler som avkodas samtidigt (1–16) |
| SNR minimo dello skimmer audio (dB) (Ljudskimmerns minsta SNR) | 10 | 4–30; lägre = fler svaga signaler men fler fel |

**Audio** (Ljud): **Ingresso (dalla radio)** (Ingång (från radion)) och **Uscita (verso la radio)** (Utgång (till radion)), som standard systemets standardljudkort. Sedan **brusreducering i SSB** (RNNoise, av som standard), **Uscita per l'ascolto** (utgång för avlyssning: hörlurarna eller högtalarna **på datorn**; det rensade ljudet hörs bara där, inte från radion; för uppspelningen måste den väljas), **Miscela** (blandning, 70 %), **Riserva audio** (ljudbuffert, 30 ms), **Riascolto degli ultimi 30 secondi** (Uppspelning av de senaste 30 sekunderna; av som standard) och **Registratore dei QSO** (QSO-inspelare): kapitel 9.

**Schermo** (Skärm): **Disegno software** (Mjukvarurendering) vid svart fönster, flimmer eller frysningar med gamla grafikdrivrutiner; gäller från nästa start.

**Amplificatore** (Slutsteg): Modello (Modell), Porta COM dell'ampli (Slutstegets COM-port), Velocità (Hastighet; 0 = modellens standard), Indirizzo IP (IP-adress; slutsteg i nätverk; tomt = COM-port), Porta di rete (Nätverksport; 0 = standard), Banda automatica (Automatiskt band, standard på), Pannello SPE Expert (SPE Expert-panel, standard på).

**SO2R (dispositivo OTRSP)** (SO2R, OTRSP-enhet): Dispositivo (Enhet; standard ingen), Porta COM del dispositivo (Enhetens COM-port), Velocità (Hastighet; 9600), Cuffie (Hörlurar; standard bara radion med fokus), Banda al dispositivo (Band till enheten; av) och knappen **Prova manuale…** (Manuellt test…). Detaljer i kapitel 10, «SO2R: OTRSP-enhet».

**Antennrotorer**: eget fönster (**Inställningar › Antennrotorer…**), med fliken Alternativ (automatisk vridning, varning utanför loben, förbjudna sektorer i rött) och fyra Rotor-flikar (kapitel 10).

### Rete (Nätverk)

| Avsnitt | Fält |
|---|---|
| Cluster / RBN / skimmer (Kluster / RBN / skimmer) | Cluster (Kluster; lista eller egen adress), Indirizzo tuo n. 1 e n. 2 (Egen adress nr 1 och nr 2), Connetti all'avvio (Anslut vid start) |
| Band map | ordning, lediga luckor med färg och avstånd; Tieni gli spot scritti da persone (Behåll spottar skrivna av människor, 30 minuter) och Tieni gli spot automatici (Behåll automatiska spottar, 30 minuter), från 5 till 240; CQ:ts avstånd från 50 MHz och uppåt, från en svag röst (3000 Hz) och från en mycket stark (10000 Hz); Frequenza di chiamata (Anropsfrekvens; varning, på); Distanza per «Nascondi oltre… km» (Avstånd för «Dölj bortom… km», 800) (kapitel 11) |
| Altri programmi (Andra program) | Messaggi UDP come N1MM (UDP-meddelanden som N1MM), Destinazione (Destination) och RadioInfo subito oltre (Hz) (RadioInfo direkt över, Hz); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (Från en annan dator; av), Porta UDP (UDP-port), Indirizzo multicast (Multicastadress) |
| Punteggio online (Onlinepoäng) | Questo contest (Denna contest), Tutti i contest (Alla contester), Ogni (minuti) (Var (minuter)), contestonlinescore.com med Nominativo och Password COSB (Anropssignal och Lösenord COSB), contestscope.com, contest.run med Utente och Password (Användare och Lösenord), Altri server (Andra servrar) med Utente och Password, Ultimo invio (Senaste sändning) och Invia ora (Skicka nu) |
| Aggiornamento automatico (Automatisk uppdatering) | Cerca da solo le versioni nuove (Sök automatiskt efter nya versioner); Versione nuova (Ny version: hämta den och installera den när jag stänger programmet); Questa installazione (Denna installation): typ, senaste kontroll och eventuellt kommando för hand (kapitel 2) |
| Backup (Säkerhetskopia) | Cartella di copia (Kopieringsmapp); Senza cartella (Utan mapp: föreslå den när jag öppnar en ny contest); Log di una versione più nuova (Loggar från en nyare version; varning, på) |
| Club Log | Invia i QSO (Skicka QSO), Anche nei contest (Även i contester), E-mail (E-post), Password (Lösenord), Nominativo del log (Loggens anropssignal), Chiave API (API-nyckel) |
| QRZ.com | Cerca i nominativi (Slå upp anropssignaler), Utente (Användare), Password (Lösenord), Invia i QSO al logbook (Skicka QSO till loggboken), Anche nei contest, Chiave API del logbook (Loggbokens API-nyckel) |
| QLog | Invia i QSO a QLog (Skicka QSO till QLog), Metodo (Metod: Database eller UDP), File qlog.db (Fil qlog.db) och Sfoglia (Bläddra), Copia di sicurezza (Säkerhetskopia), Schemi più recenti (Nyare scheman), Indirizzo UDP di QLog (QLog:s UDP-adress), Prova (Testa) |
| Multi-operatore (Multioperatör) | Collega più postazioni (Koppla ihop flera platser), Questa postazione (Denna plats), Nome (Namn), Indirizzo della principale (Huvudplatsens adress), Porta TCP (TCP-port), Parola segreta (Hemligt ord), PC di fiducia (Betrodda datorer), Regole di trasmissione (Sändningsregler), Trasmettitore (Sändare); Rete caduta (Nätverket nere: remsa högst upp, på); TX VIETATO (TX FÖRBJUDET: röd ruta ovanför loggen, på); CQ automatico e QSO degli altri (Automatisk CQ och de andras QSO; på) |

Betydelsen finns i kapitel 11, 12 och 13.

### Macro e messaggi vocali (Makron och röstmeddelanden)

Avsnitten **Macro CW** (CW-makron) och **Macro RTTY** (RTTY-makron) (12 rader vardera; i RTTY-avsnittet även **A capo automatico**, Automatisk radbrytning) och **Fonia (SSB)** (Telefoni (SSB)), vart och ett även **in S&P** (i S&P; valfritt: tomt = samma meddelande som för RUN): kapitel 6 och 9. Med högerklick på en F-knapp ändrar du bara ett meddelande.

### Menyerna i korthet

| Meny | Alternativ |
|---|---|
| File (Arkiv) | Ny contest, Öppna logg, Stationslogg, Öppna loggmappen; **Esporta** (Exportera: Cabrillo, ADIF, EDI, CSV, QSL-etiketter, sammanfattning); **Importa** (Importera: Cabrillo-, ADIF- eller EDI-logg, N1MM-definition, N1MM-makron); Skicka QSO till LoTW och QRZ; Kopiera denna contest till stationsloggen; Skicka hela loggen till Club Log; Skicka hela loggen till QLog; Förbered EDI-loggar för insändning; Förbered Cabrillo för insändning; Vilken klass?; Regelkontroll; Avsluta (Alt+E); Statistik och loggkontroll |
| Modifica (Redigera) | Ångra senaste ändringen i loggen (Ctrl+Maiusc+Z); Redigera markerat eller senaste QSO (Ctrl+Maiusc+S); Ta bort markerat QSO (Canc); Räkna inte / räkna markerat QSO igen (X-QSO); Fråga före borttagning ja/nej; Sätt den skrivna anropssignalen i vänteläge (Alt+A); Anteckning för pågående QSO (Alt+N); Ändra mottagen rapport (Alt+V); Ändra sänd rapport (Alt+Maiusc+V) |
| Visualizza (Visa) | Multiplikatorer per band och per mode (Ctrl+M); Aktiva timmar och pauser (Ctrl+O); Rateförlopp (Ctrl+R); Platser i nätverket och meddelanden (Alt+J); Skriv ett meddelande till platserna (Alt+G); Poäng (Alt+S); Visa/dölj band map (Ctrl+A); Panadapter (SDRplay / IC-7610); Logg överst och spektrum nederst; Öppna VHF-modulen; Brusreducering i SSB (Ctrl+Shift+N); Radions filter smalt / brett (Ctrl+Shift+F); Karta i VHF-contester ja/nej; Loggrader (alla, senaste 5, 10, 15, 20); Panellayout; Typsnitt och storlek; **Tema** (NBMODES sex teman plus Arancione, Verde och Rosso); Bandöppningar (från spottar); Var jag hörs (RBN) |
| Impostazioni (Inställningar) | Station; Uppgifter och klass för denna contest; Operatörer, var och en med sin anropssignal; Guidad kontroll vid första start ja/nej; Nya alternativ efter en uppdatering ja/nej; Band för denna plats; Dölj banden som denna plats inte använder ja/nej; VHF-modulen automatiskt i VHF-contester ja/nej; Radio, keyer och ljud; Antennrotorer; Nätverk; Makron och röstmeddelanden (med knappen för mappen `voce`); **Banche dati** (Databaser: hämta cty.dat och MASTER.SCP, öppna mappen `dati`, IOTA-lista: nedladdningssidan och mappen, läs in databaserna igen) |
| Aiuto (Hjälp) | Användarhandbok (Maiusc+F1; sökning i texten Ctrl+F, nästa träff F3), Handbok i PDF, Kortkommandon (Alt+H); Guidad kontroll av inställningarna; Nya alternativ i denna version; Band för denna plats; Ändrade regler, Kontrollera reglerna nu; Programuppdateringar (Kontrollera nu, Installera nu, Gå tillbaka till föregående version, automatisk kontroll, installation vid stängning, testversioner); diagnosfil; Om och tack; Detaljerad loggfil |

## 16. Kortkommandon

| Tangent | Vad den gör |
|---|---|
| Enter | ESM eller loggning i CT-stil (kapitel 5); efter ett klick i loggen tillbaka till anropssignalfältet |
| Ctrl+Enter | loggar även om ett fält inte klarar kontrollen; med ofullständig utväxling frågar det (kapitel 5) |
| Mellanslag, Tab | nästa fält, rapporterna inräknade; med fri inmatning skiljer mellanslag delarna åt i anropssignalfältet |
| Shift+Tab | föregående fält |
| Alt+V / Alt+Shift+V | går till mottagen / sänd rapport, med den andra siffran redan markerad |
| Ins | hans anropssignal + utväxling (i telefoni F5 + F2); med tomt fält upprepas utväxlingen från det senaste QSO:t |
| + (även på det numeriska tangentbordet) | CT-stil: F3 (TU) och logga |
| F1–F12 | CW-/RTTY-makron eller röstmeddelanden |
| Esc | stoppar sändningen (även TUNE och kön av röstmeddelanden), var fokus än är |
| Ctrl+F1 / Ctrl+F2 | nästa / föregående trafiksätt bland contestens (som QARTest) |
| Alt+F1 / Alt+F2 | nästa / föregående band bland contestens och platsens |
| Alt+F9 / Alt+F10 | CW-hastighet −2 / +2 WPM |
| Ctrl+T | tune (bara i CW) |
| Ctrl+Home / Ctrl+End | första / sista QSO i loggen |
| Alt+E | avslutar programmet; under tävling, under sändning eller med ett halvskrivet QSO frågar det först (**Chiudi** (Stäng) C, **Resta** (Stanna kvar) R) |
| Ctrl+A | visar eller döljer bandmap / kluster |
| Ctrl+O | aktiva timmar och pauser (kapitel 5) |
| Ctrl+B / Ctrl+Shift+B | vrider bandets rotorer mot stationen / stoppar alla rotorer |
| Ctrl+Shift+F | radions filter smalt / brett i CW, RTTY och SSB (kapitel 10) |
| Ctrl+Shift+N | brusreducering i SSB (RNNoise) på / av; hörs bara i hörlurarna som är anslutna till datorn (kapitel 9) |
| Alt+F3 | spot till klustret för anropssignalen i fältet; med tomt fält för det senaste QSO:t med dess frekvens, om det är mindre än 10 minuter gammalt |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: den egna anropssignalen på aktuell frekvens (ber om bekräftelse där programmet vet att det är förbjudet; i övriga contester kontrollerar du själv) |
| Alt+T | kommando till klustret |
| Alt+N | anteckning för pågående QSO (stannar i loggen) |
| Ctrl+Shift+S | redigerar valt QSO eller det senaste (skickat löpnummer) |
| Alt+R / Alt+S / Alt+Z / Alt+M | tar fram panelen Punti (Poäng) (rate, sammanfattning, zoner, multiplikatorer) |
| Ctrl+R | fönstret «Andamento del rate» (Rateförlopp) (QSO per timme, bästa 60/10 minuterna, prognos, mål) |
| Ctrl+M | fönstret med multiplikatorer per band och per mode |
| Alt+W | rensar inmatningsraden |
| Alt+U | RUN / S&P |
| Ctrl+Q | går tillbaka till CQ:ts frekvens och trafiksätt, i RUN |
| Alt+A | i RUN sätts den skrivna anropssignalen i vänteläge och fältet blir fritt; från 50 MHz och uppåt läggs den bland QSO att slutföra om du redan har svarat |
| Alt+D | i grupp i IAC, med **Copia dal log precedente** (Kopiera från föregående logg) öppet: den första stationen som ska köras igen går till fälten (kapitel 12) |
| Alt+O / Alt+P / Alt+X | med ett meddelande från VHF-modulen på skärmen, på första raden: Gå, Svara, Flytta, Försök igen eller Skriv i chatten / vänta 5 minuter (bara sked) / stäng |
| Alt+Y / Alt+Shift+Y | lyssnar igen på de senaste 30 mottagna sekunderna / sparar dem i en fil (kapitel 9) |
| Alt+J, Alt+I | multioperatör: platser i nätverket och meddelanden, öppnar och stänger (kapitel 12) |
| Alt+G | multioperatör: skriver ett meddelande till alla platser eller bara till en |
| Ctrl+Shift+Z | ångrar den senaste ändringen i loggen |
| Ctrl+Z | QTC-session (WAE-contester): mottagning, sedan sändning, sedan stängd |
| Alt+Q | WAE:s QTC-fönster: mottagning, eller sändning av serien utanför Europa |
| Shift+Alt+Q | frågar «QTC?» i CW eller RTTY |
| Ctrl+K, Alt+K | i CW CW-tangentbordet; i RTTY panelen för fri text |
| Ctrl+↑ / Ctrl+↓ | föregående / nästa spot som inte är dubblett, inte är osäker och inte döljs av filtren (byter till S&P; inte under sändning) |
| PgUp / PgDn | CW-hastighet ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotorn mot stationen |
| Alt+Shift+L | rotorn, long path |
| Del (i loggen) | tar bort det markerade QSO:t, efter bekräftelse |
| Alt+H | fönster med kortkommandon (även **Aiuto › Tasti rapidi**, Hjälp › Kortkommandon) |

**Comandi nel campo nominativo** (Kommandon i anropsfältet) (som i QARTest: skriv dem och bekräfta med Enter):

| Kommando | Verkan |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | byter trafiksätt |
| BM | visar eller döljer bandmappen (= Ctrl+A) |
| RPT / NORPT | automatiskt CQ på / av: med RPT på, i RUN, startar F1 (eller Enter med tomt fält) CQ:t, som upprepas av sig självt efter en paus på 3 s från meddelandets slut; det stoppar så fort du skriver en anropssignal, om du byter frekvens, med Esc, med ett annat makro, vid byte till S&P, om meddelandet inte går iväg eller med NORPT |
| RPTn | som RPT med en paus på n sekunder (t.ex. RPT5), som sparas som inställning |
| CWABBREV eller CWA | förkortade siffror i CW-löpnumret, varje kommando går till nästa steg: inga → 0 = T → 0 = T och 9 = N |
| NOCWABBREV eller NOCWA | CW-löpnummer med siffror (599 förblir 5NN) |
| LEADINGZERO eller LZ / NOLEADINGZERO eller NOLZ | CW-löpnummer med eller utan inledande nollor (001 / 1) |
| IMPORTCAB | importerar en Cabrillo-, ADIF- eller EDI-logg |
| RUN / MULT | den här datorn är RUN (TX1) eller MULT (TX2); med en enda dator gäller det för de QSO som följer, om klassen har två signaler |
| OPON | byter aktuell operatör (hamnar i QSO:na, även i dem från WSJT-X); när en annan logg öppnas återgår det till stationens. I IAC väljer det gruppens operatör, som tar med sig sin anropssignal |
| CLEARLOG | raderar alla QSO och QTC i loggen, efter att du skrivit CANCELLA som bekräftelse. Först görs en kopia bredvid loggen (de senaste 5 finns kvar): om kopian misslyckas raderas ingenting. I multioperatör bara från huvudplatsen |
| SAVELOGX | kopia av loggen i roten av enhet X (bara Windows), t.ex. SAVELOGE; om det misslyckas säger det till |
| ett tal | QSY: frekvens i kHz (eller bara kHz inom aktuellt band) |

| Mus | Var | Vad den gör |
|---|---|---|
| klick / högerklick | trafiksättsknapp | nästa trafiksätt (på HF även RTTY) / alla trafiksätt |
| högerklick | F-knapp | öppnar makrot för den tangenten, i den uppsättning som används (RUN eller S&P) |
| klick | band i remsan | QSY till det bandet |
| klick / Ctrl+klick | slutstegets status | OPER/STBY / återställning av larmen |
| högerklick | slutstegets status (SPE Expert) | Experts panel |
| dubbelklick | loggrad | redigerar QSO:t |
| klick / högerklick | station bland QSO «Att slutföra» | återställer frekvens, trafiksätt och fält / vrider antennen eller tar bort den |
| klick / högerklick | «↺ 30 s» i fältet längst ned | lyssnar igen på de senaste 30 sekunderna / sparar dem i en fil |
| klick | anropssignal i Check partial | till anropssignalfältet |
| klick | spot | QSY, spottens trafiksätt, anropssignal, S&P; ett andra klick på en spot «UP 2» slår på split |
| klick | märket «CQ» i band map | går tillbaka till CQ:t, som Ctrl+Q |
| klick / Shift+klick / högerklick | Testo ricevuto (Mottagen text) | anropssignal / utväxling / bokstäver ↔ siffror |
| Ctrl+klick | anropssignal i Testo ricevuto (Mottagen text; CW och RTTY) | på vänt (kapitel 5) |
| högerklick | mottagen text i CW, eller utanför orden i RTTY | menyn «Rensa texten» |
| högerklick | bandmap | tar bort spotten under musen, bandets spottar eller alla; «… è di…» (… är från…) |
| högerklick | loggrad | redigerar QSO:t |
| Ctrl+högerklick | loggrad | meny för det QSO:t: redigera, räkna inte, ta bort, «… è di…» (… är från…), lyssna igen; och antal synliga rader |
| högerklick | tom del av loggen | antal synliga rader; för det markerade QSO:t: redigera, räkna inte, ta bort, «… è di…» (… är från…), lyssna igen |
| klick på − och +, mushjul | CW-hastighet bredvid TUNE | ±1 WPM |
| klick, scrollhjul | vattenfall | kapitel 7 och 8 |

## 17. Regelverk: månatlig kontroll och medföljande contester

### Medföljande contester

Definitionerna är 435 JSON-filer i `data/contests/`; den fullständiga listan, med Cabrillo-kod, trafiksätt och reglernas status, finns i `docs/CONTEST.md`. Varje definition kommer från det officiella regelverket; de som är märkta «da verificare» (ska kontrolleras, ett femtiotal) måste jämföras med regelverket före tävlingen. Listorna över tillåtna värden (provinser, delstater, sektioner, countyn…) finns i `data/lists/`; i samma mapp kan man lägga till N1MM:s `.sec`-filer och QARTests `.mlt`-filer.

### Månatlig kontroll

En gång i månaden, två minuter efter start och utan att störa, hämtar programmet regelverkens officiella sidor (301 contester har en adress) och jämför dem med förra gången. Den första kontrollen registrerar bara utgångsläget.

- **Aiuto › Controlla adesso i regolamenti** (Hjälp › Kontrollera regelverken nu): kontroll direkt (några minuter).
- **Aiuto › Regolamenti cambiati…** (Hjälp › Ändrade regelverk…): datum för den senaste kontrollen och de contester vars sida har ändrats; klick på en rad öppnar den officiella sidan. Kontrollera regelverket igen och vid behov poäng och multiplikatorer.

Om det finns ändrade regelverk säger ett meddelande i fältet längst ned det.

## 18. Problem och diagnosfiler

### Fel

Ett oväntat fel stänger inte programmet: sändningen stoppas, varningen **Errore imprevisto** (Oväntat fel) visas med orsaken och man fortsätter.

Felen skrivs i `errori.log` i profilens mapp `diagnosi` (**Aiuto › Apri cartella della diagnosi**, Hjälp › Öppna diagnosmappen). Över 2 MB blir filen `errori.log.1` och en ny öppnas.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Hjälp › Skapa diagnosfil (att skicka till utvecklaren)…) sparar en zip-fil där du väljer, med:

- `sistema.txt`: version, system, processorer, AVX2, ljud, DeepRTTY, DeepCW, contest, QSO, databaser, radio;
- `errori.log` (och `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: inställningarna utan lösenord, nycklar, e-postadresser, användare och adresser.

Inget skickas automatiskt: zip-filen skickar du själv om du vill.

### Detaljerad loggfil

**Aiuto › Registro dettagliato › Acceso** (Hjälp › Detaljerad loggfil › På) skriver i `dettaglio.log` (mappen `diagnosi`) vad programmet gör, med tider och fel. Den är av från början: slå på den, upprepa problemet och skapa diagnosfilen. I samma meny väljer du ämnena (radio, ljud, nätverk, panadapter, contest) och raderar loggfilen.

Ämnet **Alla spottar och band mapen** skriver varje rad från klustret, förkastade spottar med orsak, flyttade stationer, SSB?-markeringar och klick. Det blir många rader: stäng av det om de inte behövs.

Tiderna är i UTC och lika rader tätt efter varandra räknas. Högst 4 filer på 5 MB sparas. Lösenord, nycklar och e-postadresser tas bort och lokatorn kortas till 6 tecken; anropssignaler och sända meddelanden finns kvar.

Om programmet inte öppnas, starta det med `--verboso`: det registrerar allt från första ögonblicket, bara den gången. VHF-modulen skriver i `dettaglio-vhf.log`.

### Vanliga problem

| Problem | Vad du gör |
|---|---|
| «il PTT non è pronto» (PTT är inte klar) | PTT-porten finns inte eller radion svarar inte: kontrollera kabeln och **PTT** i Impostazioni › Radio (Inställningar › Radio). Vid nästa meddelande försöker programmet igen |
| «Hamlib non trovata» (Hamlib hittades inte) | Windows: Hamlib ingår i paketet; Linux: installera `libhamlib4`; macOS: Hamlib från Homebrew; eller ange **Cartella di Hamlib** (Hamlib-mapp) |
| «La porta del CAT è aperta da Hamlib» (CAT-porten är öppnad av Hamlib) | slå på **Porta condivisa (ponte interno)** (Delad port (intern brygga)) för att använda DTR/RTS på samma port |
| «CAT borta», frekvensen i rött | radion svarar inte: kontrollera kabel, strömförsörjning och port. Loggen fortsätter; bekräfta bandet vid första QSO:t (kapitel 10) |
| «PTT inte släppt: kontrollera radion» | se efter om radion fortfarande sänder och stäng av den om det behövs; Esc försöker igen. Ofta är det högfrekvens i USB-kabeln (kapitel 10) |
| serieporten går inte att öppna i Linux | lägg till användaren i gruppen `dialout` |
| RTTY i FSK sänder inte | kontrollera FSK-port och -ledning, eller välj AFSK |
| «WSJT-X non collegato» (WSJT-X inte anslutet) | port 2237 används av ett annat program: använd multicastadressen 224.0.0.1 |
| CW-avkodaren inte tillgänglig | ljudingången kan vara upptagen: programmet försöker 5 gånger; kontrollera ljud-**Ingresso** (Ingång) |
| svart fönster, flimmer, frysningar | **Disegno software** (Mjukvarurendering) i Radio, keyer e audio; eller starta med `--render=software` (eller `--render=wgl` för OpenGL) |
| datorn är långsam med avkodare C | det lätta läget startar automatiskt på datorer utan AVX2 med 1–2 processorer; variabeln `YA_DEEPRTTY=low` tvingar fram det, `full` stänger av det |
| «Nessuna banca dati» (Ingen databas) | kopiera Master.dta, MASTER.SCP eller call history till mappen `dati`, eller hämta MASTER.SCP från menyn |
| «Cluster non collegato» (Kluster inte anslutet) | välj en nod och slå på **Connetti all'avvio** (Anslut vid start); anropssignalen måste finnas i Stazione (Station) |

### Prov utan radio

Miljövariablerna `YA_RTTY_WAV` och `YA_CW_WAV`, med sökvägen till en WAV-fil, fungerar som radions ljud, i realtid och upprepat: de används för att prova RTTY- och CW-avkodarna utan radio.

## 19. Licens och tack

YA-CONTEST är fri programvara: GNU General Public License v3.0 eller senare (filen `LICENSE`). Ingen garanti. Upphovsman: IC8TEM.

| Del | Tack |
|---|---|
| RTTY-motor | IonoTTY av OK2ZAW (GPL-3) |
| Avkodare C | DeepRTTY av e04, körd som i IonoSpotter |
| CW-avkodare och -vattenfall | CWKey av IZ0JNY (GPL-3), utvecklad tillsammans med IC8TEM; färgpalett från IP-TRX-CTRL av IC8TEM |
| DeepCW | nätverk av e04 (deepcw-engine, MIT), porterat till C# av IZ0JNY, med ONNX Runtime (MIT, Microsoft) |
| CAT och rotorer | Hamlib (LGPL-2.1) |
| Rotorer och CALL3 | idéer och drivrutiner från YA-ROT av IC8TEM |
| Icom via nätverk | portering från wfview (GPL-3), som i sin tur bygger på kappanhang (HA2NON, ES1AKOS, W6EL) |
| Spektrumskop för Kenwood och Yaesu | Kenwoods kommandomanualer; format (endast data) från wfview och n1mm-scope-bridge av N0RC (GPL-3), Yaesu_ACC_Spectrum av MM5AGM (GPL-3), open890 och ts890-n1mm-spectrum av G4IVV (MIT) |
| Fjärrstation IP-TRX-CTRL | protokoll, kryptering, parkoppling, codec och Icom-spektrumskop hämtade från IP-TRX-CTRL av IC8TEM (AGPL-3.0, återanvänt av upphovspersonen i YA-CONTEST under GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), från libopus av Xiph.Org med flera |
| Italab | från PC Controller 1K av IC8TEM |
| Tack till | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Ljud | miniaudio |
| Brusreducering i SSB | RNNoise 0.1.1 av Jean-Marc Valin, Xiph.Org och Mozilla (BSD-3-Clause, filen `RNNOISE-BSD.txt`) |
| Länder | cty.dat av AD1C (country-files.com) |
| CQ- och ITU-zoner | HB9HIL/hamradio-zones-geojson (MIT) |
| Statistikens karta | kuster och gränser från Natural Earth (public domain); kartstil och call areas från YA-PROP av IC8TEM (GPL-3), områden härledda från Tim Makins webbplats EI8IC |
| Sändning till QLog | databasformatet och UDP-meddelandena hämtade ur koden till QLog av OK1MLG (GPL-3) |
| Gränssnitt | Avalonia (MIT); typsnitten Inter och Roboto Mono (SIL Open Font License) |
| Idéer för RTTY | MMTTY (AFC, ATC, vattenfall), 2Tone av G3YYD (raised cosine, mute av en ton, Repeat Match) |
| Röstmeddelanden | som WavPTT |
| VHF-modul | ON4KST-chatt och aircraft scatter från NBMODES-IC8TEM (GPL-3, IC8TEM); ON4KST-protokollets format från KST4Contest av DO5AMF (GPL-3); AirScouts UDP-format av DL2ALF; band från namnet i chatten, idé och exempel från wtKST av DL2ALF och DL8AAU (GPL-3); terräng Copernicus DEM (DLR, Airbus, EU/ESA) |
| Inspiration | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Contestregler | från arrangörernas officiella regelverk |

**Aiuto › Informazioni e crediti** (Hjälp › Om och tack) visar version och tack inne i programmet.

## 20. VHF-modul: ON4KST-chatt och aircraft scatter

VHF-modulen är ett andra program, **YA-CONTEST-VHF**, tänkt för en andra skärm under VHF/UHF-contester. Den installeras tillsammans med YA-CONTEST (i Start-menyn: «YA-CONTEST VHF») men startar bara om YA-CONTEST redan körs: annars visas en varning och den stängs. Bara en kan vara öppen åt gången: om du öppnar den igen talar ett meddelande om att den redan finns. Så förblir huvudprogrammet lätt. I VHF-contester som använder något av den här platsens band öppnas den av sig själv, utan att ta över tangentbordet, och stängs tillsammans med programmet. I contester som också har HF-band öppnas den bara när radion går till ett av de banden från 50 MHz och uppåt. Om du själv stänger den kommer den inte tillbaka förrän du byter contest. Den öppnas också från **Visualizza › Apri il modulo VHF** (Visa › Öppna VHF-modulen); den stängs av från **Impostazioni › Modulo VHF da solo nei contest VHF** (Inställningar › VHF-modulen automatiskt i VHF-contester).

> ℹ Obs: Förbindelsen mellan de två programmen är lokal (127.0.0.1, port 12071). Den slås på i **Impostazioni › Rete… › Collegamento modulo VHF** (Inställningar › Nätverk… › Anslutning till VHF-modul) (på som standard).

### Vad den hämtar från YA-CONTEST

- din anropssignal och din lokator, contesten och dess band;
- loggen: vilka du redan har kört och på vilka band;
- radions band;
- anropssignalen du skriver i fältet: om den finns i chatten blir den den valda stationen.

Från modulen kan du skicka den valda anropssignalen till YA-CONTEST (**Metti nel campo** (Sätt i fältet), eller dubbelklicka på användaren) och vrida rotorn mot stationen (**Gira il rotore** (Vrid rotorn)); från sked även frekvens och mode (se **Sked** längre ned). Lokatorn kommer in som föreslagen, att bekräfta. Om det finns ett komplett men inte loggat QSO i fälten varnar det första kommandot och det andra går igenom; under sändning utförs kommandot inte.

### VHF-modulens guide

**Procedura guidata** (Guide), bredvid **Impostazioni…** (Inställningar…), ställer in modulen en sida i taget: anslutning, chatt, varningar, flygplan, antenn, lyssningsrunda, terräng och tropo, panadapter, valfria funktioner. Den visar bara sidorna som behövs för contestens band och den anslutna utrustningen; **Mostra tutto** (Visa allt) visar alla.

- **Avanti** (Nästa) bekräftar och sparar sidan; **Salta** (Hoppa över) lämnar den som den var.
- **Finisci dopo** (Gör klart senare; eller Esc) avslutar och behåller det du har bekräftat; **Annulla** (Avbryt) återställer allt som det var.
- **Prova la chat** (Testa chatten) och **Prova le fonti** (Testa källorna) startar bara med ett klick.
- Första gången föreslår en rad högst upp den, aldrig under en contest: **Comincia** (Börja) öppnar den, **Togli questa riga** (Ta bort denna rad) tar bort raden för alltid.

### ON4KST-chatt

Du behöver ett konto på on4kst.org (anropssignal och lösenord). Skriv in dem i **Procedura guidata** (Guide) eller i modulens **Impostazioni…** (Inställningar…); lösenordet skickas i klartext, så använd ett som bara är för chatten. Rummet väljs automatiskt utifrån bandet (50/70 MHz, 144/432 MHz, mikrovågor…) eller för hand, och står alltid i statusraden. Om du byter band och det behövs ett annat visas **Passa a …** (Byt till …): det byts bara om du trycker på det.

- Till vänster meddelandena: i orange de till dig, i gult de från den valda stationen, i grått dina egna.
- Till höger användarna med lokator, IARU-avstånd i km, azimut, nästa aircraft scatter-fönster (✈) och redan körda band. I **grönt** de som återstår på aktuellt band, i **grått** de som redan är körda; kursivt de som är borta. **Nascondi già collegati** (Dölj redan körda) tar bort dem från listan. Många skriver banden i namnet («Ronny 2m-9cm», «23/13/6/3», «SWL»): modulen visar dem efter ett «+», och med **ljusblått** dem som bara anger andra band. Ovanför listan väljer du ordningen (anropssignal, azimut, avstånd), största avstånd i km, **Nascondi assenti** (Dölj frånvarande) och **Solo questa banda** (Bara detta band); den som inte anger band finns alltid kvar i listan.
- **Enter** skickar meddelandet; med **Diretto a …** (Direkt till …) påslaget blir det ett «/cq ANROPSSIGNAL …» bara till stationen som står där bredvid. Den anropssignalen ändrar du själv genom att välja en station; medan du skriver ändras den inte av sig själv, inte ens om du sätter en annan anropssignal i fältet i YA-CONTEST.
- **Knapparna för färdiga meddelanden** (Sked nu, Jag anropar, Vänta, Tack…) skriver texten på raden: du läser igenom den och skickar den själv. De ändras i **Impostazioni…** (Inställningar…), en per rad, «etikett | text», högst 12; i texten gäller `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` och `{TIME+10}`. Tom lista = inga knappar.
- Under contest: om meddelandet innehåller QSO-uppgifterna (rapport med nummer eller lokator) säger en varning det, eftersom många regelverk förbjuder att de skickas i chatten; för att skicka det krävs ett andra Enter.
- Om du läser gamla meddelanden flyttas inte listan: **↓ N nuovi** (↓ N nya) går längst ned.
- När någon skriver till dig, eller chatten går ned, visas en gul remsa även i YA-CONTEST: **Rispondi** (Svara; Alt+O) förbereder svaret. Om det redan finns ett meddelande till en annan station i rutan blir det kvar, och modulen säger det: skicka det eller ta bort det, svara sedan.

> ⚠ Varning: Modulen skriver aldrig i chatten på egen hand: varje meddelande skickas av dig.

### Sked

Under användarna finns panelen **Sked**. Modulen läser meddelandena mellan dig och en annan station (direkta, eller offentliga med din anropssignal) och känner igen sked-förslag med frekvens och tid, till exempel «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Den förstår sked-orden (förslag, bekräftelser, «tack för QSO:t», återkallelser, «om 5 minuter», «nu») på engelska, italienska, tyska (även schweizisk, österrikisk och luxemburgsk), franska (även belgisk), nederländska/flamländska, danska, svenska, norska, isländska, finska, estniska, lettiska, litauiska, polska, tjeckiska, slovakiska, slovenska, kroatiska, serbiska, bosniska, montenegrinska, makedonska, bulgariska, ryska, ukrainska, belarusiska, rumänska, ungerska, albanska, grekiska, turkiska, spanska, katalanska, galiciska, baskiska, portugisiska, maltesiska, iriska, walesiska, georgiska och armeniska (även skrivna med latinska bokstäver och utan accenter). För varje sked: UTC-tid, anropssignal, lokator (från meddelandet eller användarlistan), frekvens, band, mode och status.

| Status | När |
|---|---|
| proposto (föreslaget) | en av de två stationerna har föreslagit frekvens och tid |
| confermato (bekräftat) | ett «ok», «cfm», «rr», «va bene»… har kommit (även i samma meddelande som förslaget) |
| fatto (klart) | QSO:t med den stationen på det bandet finns i YA-CONTEST:s logg, eller «tnx qso» har kommit i chatten |
| scaduto (utgånget) | 15 minuter har gått sedan den bestämda tiden utan QSO |
| annullato (avbrutet) | en av de två har avstått i chatten |

- Tre minuter före (ändras i **Impostazioni…** (Inställningar…)) och vid tiden visas en gul remsa, här och i YA-CONTEST, som ligger kvar tills du svarar: **Vai** (Gå; Alt+O), **Aspetta** (Vänta) 2, 5 (Alt+P) eller 10 minuter, eller ✕ (Alt+X). Skedets rad blir **orange**, och vid tiden **violett** i två minuter. Med **Suono** (Ljud) hörs också systemets varningsljud.
- Bekräftade sked och de andras förslag ger en varning, inte dina inbjudningar utan svar: de förblir gula och tas bort 5 minuter efter tiden.
- En varning visas också om två sked ligger mindre än 5 minuter från varandra, eller om QSO:t saknas efter 5 minuter: **Sposta …** (Flytta …) och **Riprova…** (Försök igen…) förbereder meddelandet, du skickar det själv.
- **Vai** (Gå; eller dubbelklick på raden, eller Enter): YA-CONTEST går till skedets frekvens (den verkliga: transvertern sköter programmet), ställer in mode, anropssignal och lokator i fältet och, med **Gira il rotore** (Vrid rotorn) aktivt och en rotor konfigurerad, vrider antennen mot stationen. **Maiusc+klick** på Vai (eller menyalternativet med högerklick) vrider via long path. Under sändning gör **Vai** ingenting och varningen ligger kvar.
- **Nuovo…** (Nytt…), **Modifica…** (Redigera…) och **Elimina** (Ta bort; eller tangenten Canc) är till för sked som gjorts upp muntligt, per telefon eller i en annan chatt. Med högerklick kan du också ändra status.
- Sked sparas per session, i profilens mapp `sked`: när du öppnar samma logg igen finns listan kvar.

> ℹ Obs: Igenkänningen är försiktig: ett meddelande utan frekvens inom contestens band, eller utan en tid eller ett sked-ord (sked, QRV, pse, try, ok…), skapar ingenting. Om ett sked saknas, lägg till det med **Nuovo…** (Nytt…).

### Aircraft scatter

När en station är vald letar modulen efter de flygplan som under de närmaste 15 minuterna passerar över radiohorisonten för er båda, nära vägen (korridor på 25 km). För varje plan visas start, längd, flight, flygnivå, avstånd från vägen och elevationen sedd från dig och från DX:en. I lila de fönster som är öppna nu, i rött de som öppnas inom 3 minuter. **Testo AS in chat** (AS-text i chatten) förbereder ett meddelande med tiden för den starkaste reflexionen mellan 2 och 15 minuter framåt, att läsa igenom och skicka; raden **Da proporre** (Att föreslå) säger vilket flygplan och vilken tid.

**Varning för reflexion.** En minut före den starkaste reflexionen mot den valda stationen visas ett meddelande, utan ljud: **Scrivi in chat…** (Skriv i chatten…; Alt+O) förbereder meddelandet. Antenn och radio rör sig inte. Det stängs av i **Impostazioni…** (Inställningar…), avsnittet **Avvisi** (Varningar).

**Zona forte** säger under hur många sekunder flygplanet passerar mycket nära linjen mellan de två stationerna, där reflexionen är mycket starkare: mitt på en sträcka på 650 km är det ungefär 5 km åt varje sida på 144 MHz och 1,7 km på 432 MHz. **Riflessi laterali (beta)**, som slås på i inställningarna, hjälper när ett berg stänger den direkta linjen: den visar flygplan vid sidan av linjen som båda stationerna ser. Ni måste båda rikta mot flygplanet, inte mot den andra stationen; ett klick på raden vrider din antenn. Förlusten har två uppskattningar, en optimistisk och en försiktig, eftersom mätningar ännu saknas. Berg räknas bara med Copernicus-terrängen; med AirScout aktivt visas inte listan.

**Rain scatter och FM.** På mikrovåg, när signalen studsar mot regnet, kommer rösten i SSB ofta fram grötig: i FM går den oftast lättare att uppfatta. IARU Region 1:s regelverk tillåter CW, SSB och FM; andra contester begränsar FM till vissa band, och programmet varnar bara där det inte är tillåtet (i Contest Romagna gäller det från 10 GHz och uppåt). Rapporten för en reflekterad signal kan avslutas med «s», till exempel 59s; med «a» om den kommer via aurora.

Källorna för flygplanen, provade i denna ordning:

| Källa | Vad som behövs |
|---|---|
| VRS-server (Virtual Radar Server) | adress, användare och lösenord; **Importa il file .feed di AirScout** (Importera AirScouts .feed-fil) läser dem från filen du redan använder med AirScout |
| airplanes.live | en API-nyckel (abonnemangen är i dag betalda) |
| adsb.fi | ingenting: öppna data, bara för personligt bruk |
| OpenSky | client_id och client_secret för ditt konto; förfrågningarna förbrukar dagliga krediter |

Inloggningsuppgifterna stannar i filen `modulo-vhf.json` i din profil, på den här datorn: de hamnar varken i loggar eller i diagnosfiler.

### AirScout

Om du använder AirScout av DL2ALF, slå på dess server i AirScouts inställningar (UDP, port 9872): modulen frågar den om vägen till den valda stationen och visar de närmaste flygplanen med deras «potential» (100 = användbart nu, 50 = kan bli det). **Mostra in AirScout** (Visa i AirScout) öppnar vägen på dess karta. Om AirScout inte svarar på 30 sekunder använder modulen den interna beräkningen.

### Terräng (Copernicus)

Utan AirScout kan modulen också kontrollera fri sikt över terrängen, din och DX:ens mot flygplanet, med den digitala modellen Copernicus (GLO-90, cirka 90 m; GLO-30 på begäran). Rutorna laddas bara ned om du slår på **Scarica il terreno Copernicus** (Ladda ned Copernicus-terräng), och bara längs vägen; de stannar i mappen `dem` i profilen. I minnet tar terrängen högst 300 MB. I **Impostazioni…** (Inställningar…), under **Terreno sul disco** (Terräng på disken), ser du hur mycket plats den tar och med **Svuota** (Töm) tar du bort den (det första klicket ber om bekräftelse); de områden som behövs laddas ned igen. Höjden på din antenn skrivs i **Procedura guidata** (Guide) eller i **Impostazioni…** (Inställningar…), där även k-faktorn finns (4/3 som standard).

> ℹ Obs: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### VHF-verktyg: Tropo, Nel fascio, Multibanda, MS / EME

Nederst, bredvid fliken **Aircraft scatter**, finns fem hjälpflikar för contesten. Inställningarna finns längst ned i modulens **Impostazioni…** (Inställningar…), i delen «Strumenti VHF» (VHF-verktyg). Den första, **Riktning**, visar vart det lönar sig att vrida antennen: den summerar kilometrarna till stationerna som ännu inte körts i varje riktning (ON4KST-chatten, clustret, skeden de närmaste 10 minuterna och, med liten vikt, lokatordatabaserna) och flyttar ned nyligen avlyssnade riktningar. **Vrid**, eller ett klick på rosen, för antennen dit. **Lyssningsrunda** går från en riktning till nästa med de tider du skriver (azimut/sekunder, t.ex. `325/60, 0/60`), med dem som tas **Från bästa riktningarna** eller **Från de tätast befolkade smårutorna**: den väntar medan du sänder eller det finns en anropssignal i fältet, och pausas om du vrider antennen på annat sätt. Etapper i förbjudna sektorer hoppas över. Medan du ropar CQ rör sig antennen inte av sig själv, inte ens i pauserna, och rundan fortsätter en minut efter det senaste CQ:t. Med **Vrid även medan jag ropar CQ, efter N CQ** (av som standard, N = 3) gör den N CQ per riktning, lyssnar hela pausen efter det sista och vrider sedan; det automatiska CQ:t väntar tills antennen har kommit fram, högst en och en halv minut. Om du själv trycker på F1 går CQ:t iväg direkt. Bredvid varje etapp står staden och de smårutor med 6 tecken som har flest stationer i den riktningen (t.ex. «Roma JN61FU 23, JN61GV 23»), räknade i IARU-robotens databas (iaru.oevsv.at) inom 750 km från dig; avståndet ändras i **Smårutor inom km**. **Alla smårutor** öppnar hela listan, ruta för ruta och för alla länder: ett klick vrider antennen dit. Under finns stegen på **±1, ±2, ±5 och ±10** grader, **fri vridning** åt båda hållen och **STOP**. Med **Räkna med tropoprognosen** väger stationer bortom 200 km tyngre där tropon är öppen. Gäller från 144 MHz och uppåt; på 50 och 70 MHz med sin kryssruta; på HF är den avstängd. Utan rotor blir den en påminnelse att vrida för hand.

**Tropo** — prognos för troposfärisk utbredning för de kommande 72 timmarna, beräknad med motorn i **LIVETROPOVHF** av IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): tropoindexkartorna från William Hepburn (dxinfocentre.com) och F5LEN (tropo.f5len.org) läses färg för färg och samplas längs storcirkeln från din lokator mot de viktigaste länderna (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Nordafrika…). I rutan bredvid **Uppdatera** väljer du källan: de två kartorna eller bara en av dem, eller **egen (GFS)**, som är standard: LIVETROPOVHF:s «egna» prognos som modulen beräknar ur profilerna i GFS-modellen (NOAA). Den täcker cirka 1000 km runt din ruta med 4 tecken, var tredje timme i 3 dagar, med samma index från 0 till 10, för 144 MHz. Den hämtar cirka 1,5 MB på en och en halv minut, om hämtningen är på, vid varje ny modellkörning (fyra om dagen); om NOAA inte svarar provar den med Open-Meteo. Tunna dukter nära marken kan undgå den.

- Tabellen har en rad per riktning (azimut och avstånd) och en kolumn var 6:e timme; talet är medelindex längs vägen, i färgerna från Hepburns teckenförklaring. «Fino a» (Upp till) är avståndet dit medelvärdet håller sig från 3 och uppåt.
- Rosen till vänster visar samma riktningar vid den tid som valts i **Ora** (Tid): den färgade strålen når så långt som ducten förblir öppen.
- Överst den bästa förutsedda öppningen, med azimuten att vrida antennen mot och banden att prova (index 2–4: 144; 4–6: även 432; 6–8: även 1296; från 8: duct, även mikrovågsbanden), begränsat till contestens band.
- Klick på en rad (eller på strålen): detaljer och **Gira il rotore** (Vrid rotorn) mot den riktningen.
- Kartorna laddas ned som LIVETROPOVHF gör (samma sidor, samma filer, var 6:e timme) och sparas i profilens mapp `tropo`: öppnar du modulen igen inom 6 timmar laddas de inte ned på nytt. Om linjen bryts halvvägs ligger de tidigare kartorna kvar för de timmar som saknas, och ett nytt försök görs efter en timme. Om du anger mappen för ett installerat **LIVETROPOVHF** och det finns färska kartor där (mappen `Dati`), använder modulen dem utan att ladda ned något; **Apri LIVETROPOVHF** (Öppna LIVETROPOVHF) startar programmet för den fullständiga kartan och spottar i realtid.

**Mappa tropo** (Tropokarta), knappen högst upp i modulen, öppnar ett fönster med prognosen som YA-CONTEST beräknar ur data från vädermodellen GFS. Färgerna går från svagt till mycket starkt: med pilarna ser du de närmaste 24 timmarna, med knapparna högst upp byter du band. Fönstret tar inte tangentbordet från QSO-fältet, och du kan placera det var du vill.

Så snart det öppnas söker modulen själv efter dukter, det vill säga de luftskikt som bär signalen långt. Grön linje mot ett land: trolig dukt; orange: möjlig; streckad violett: otillräckliga data; tunn grå: ingen dukt. En streckad grön eller orange linje betyder att dukten kommer senare, vid de timmar som står under landet. Med ett klick på ett land läser du längst ned mellan vilka höjder dukten ligger, om din antenn är inne i den, vilka timmar (UTC) och på vilka band. **Gira a…** (Vrid till…) vrider antennen; av sig själv rör den sig aldrig.

Första gången tar det cirka två minuter att hämta data, och det kan du avbryta; därefter högst en gång var 6:e timme. I **Impostazioni…** (Inställningar…), i delen «Strumenti VHF» (VHF-verktyg), stänger du av knappen, den automatiska sökningen eller hämtningen, och skriver in markens höjd: är den tom gäller höjden från den redan hämtade terrängen eller, om den saknas, modellens, som nära kuster och berg kan ligga långt från den verkliga. Modellrutorna är cirka 100 km: prognosen säger var det är värt att försöka, den garanterar inte förbindelsen.

> ℹ Obs: Indexet är en modellprognos: bekräfta alltid med fyrar och med klusterspottar.

**Nel fascio** (I loben) — vem som just nu är i antennens lob. Azimuten kommer från YA-CONTEST:s rotor (med **Segui il rotore** (Följ rotorn)); utan rotor väljer du den för hand. Lobbredden per band ställs in i **Impostazioni…** (Inställningar…) (som standard 30° på 144, 20° på 432, 12° på 1296). Så länge modulen är öppen gäller den även för YA-CONTEST:s varning «utanför loben».

- Källor: användare i ON4KST-chatten (i fetstil), klusterspottar från 50 MHz och uppåt med lokator (från kommentaren eller databaserna), lokatordatabaser (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, från samma mappar som YA-CONTEST).
- I grått de du redan har kört på aktuellt band, i orange med ★ nya rutor; nederst listan över nya rutor i den riktningen. Sortering efter poäng (nya först) eller efter avstånd.
- Ett klick på en rad lägger anropssignal och lokator i fältet i YA-CONTEST.

**Multibanda** (Flerband) — efter varje QSO visas contestens högre band med den stationen: redan körda eller kvar att köra, var den syns aktiv (ON4KST-chatten nu, EME/GHz-databasen, loggar från tidigare contester i loggmappen) och poängen (km IARU). Klicka på ett band för att förbereda meddelandet (som standard «QSY 432.200?», kan ändras). **Invia in chat e crea gli sked** (Skicka i chatten och skapa sked) skickar det privat i ON4KST-chatten och lägger till en post i Sked-listan för varje band som är kvar (den första om 3 minuter, sedan var 3:e); **Solo sked** (Bara sked) skriver inte i chatten. Banden som stationen anger i sitt namn i chatten är märkta «dichiarata in chat» (angivet i chatten).

**MS / EME** — skriv motstationens lokator (eller välj en station i chatten).

- Till vänster de närmaste maximumen för de viktigaste meteorskurarna (Kvadrantiderna, Lyriderna, Eta Akvariderna, dagliga Arietiderna och Zeta Perseiderna, Södra Delta Akvariderna, Perseiderna, Drakoniderna, Orioniderna, Leoniderna, Geminiderna, Ursiderna), med datum som beräknas varje år från solens longitud och ZHR från IMO:s kalender (International Meteor Organization). Klicka på en skur för att välja den.
- I mitten, timme för timme, radiantens position sedd från förbindelsens mittpunkt och en uppskattning av utbytet (i gult de bästa timmarna): radianten ska vara över horisonten, helst på medelhöjd och från sidan i förhållande till vägen. Sidan säger åt vilket håll antennen ska flyttas några grader.
- Till höger månen (azimut och elevation från dig och från motstationen) och EME-fönstren för de kommande 48 timmarna, alltså när månen är över minsta elevation (som standard 5°) från båda stationerna. Månens position kommer från LIVETROPOVHF (precision ungefär 0,3°). Överst visas även Dopplern för ditt eget eko och den med motstationen, samt **Följ månen**, som låter YA-CONTESTs rotor följa den (kapitel 10, «Rotorer»).

### Panadapter i VHF-modulen

Fliken **Panadapter** (nederst, bredvid **Aircraft scatter**) visar samma panadapter som YA-CONTEST — spektrum, vattenfall, zoom, fast skala, färger, klusteretiketter, ON4KST-chatt (i violett) och skimmer — men på den andra skärmen, tillsammans med chatten. **Stacca in una finestra** (Lossa till ett fönster) flyttar den till ett eget fönster; när det stängs återvänder den till fliken.

- **Bara ett program åt gången använder SDR:en.** **Apri il panadapter** (Öppna panadaptern) ber YA-CONTEST om SDR:en: där stängs panadaptern (och CW-mottagningen från SDR:en) och SDR:en öppnas i modulen. Om du öppnar panadaptern igen i YA-CONTEST stänger modulen sin och SDR:en går tillbaka till huvudprogrammet; när modulen stängs blir SDR:en ledig. För att alltid behålla SDR:en i huvudprogrammet avmarkerar du **Panadapter nel modulo VHF** (Panadapter i VHF-modulen) i **Impostazioni › Radio, keyer e audio… › Panadapter** (Inställningar › Radio, keyer och ljud… › Panadapter): modulen får ett nej med orsaken.
- **Källa och inställningar** (SDRplay, IC-7610, TCI eller ExtIO, förstärkningar, transverter, radions IF-utgång, förskjutning och invertering för IC-7610, skimmerns kanaler och tröskel) förblir de från YA-CONTEST: modulen får dem med anslutningen. I modulen väljs bara vattenfallets hastighet, medelvärdesbildning, färger, skala, spottar och skimmer.
- **Klicken utförs av YA-CONTEST**: klick = QSY, höger knapp = split (TX på den klickade frekvensen; höger knapp på den röda linjen = split av), klick på en etikett = QSY och anropssignal i fältet som i band map. Samma regler som i huvudprogrammet gäller: ingen sändning i fyrsegmenten, inga kommandon under sändning.
- **CW- och RTTY-skimmer**: körs i modulen på den I/Q som modulen tar emot, med var sin ruta; anropssignalerna går till band map i YA-CONTEST (SKM, fyrar i bärnsten) och kommer tillbaka till panadaptern som etiketter.

**IC-7610 över 50 MHz.** IC-7610 tar emot upp till 60 MHz (HF och 6 m). Från 4 m och uppåt (70, 144, 432 MHz…) behövs radions transverter (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Inställningar › Radio, keyer och ljud… › Transverter › Tabell per band…)): skalan visar då den verkliga frekvensen (MF + oscillator) och klicken går tillbaka till MF. Om transvertern saknas, eller dess oscillator inte för in bandet i radions täckning, visas i stället för skalan varningen «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 över 50 MHz: transverter behövs… för bandet …) med knappen **Apri le impostazioni…** (Öppna inställningarna…) (öppnar fliken Transverter i YA-CONTEST); skimmern stannar tills skalan är verklig. Samma regel gäller i panadaptern i YA-CONTEST.
