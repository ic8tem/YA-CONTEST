# YA-CONTEST - Gebruikershandleiding

## 1. Wat is YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") is 'n logprogram vir HF- en VHF-kompetisies vir radioamateurs, geskryf deur IC8TEM. Dit loop op Windows (van Windows 7 SP1 tot Windows 11), Linux en macOS, in C# met .NET 8 en Avalonia. Dit is vrye sagteware: GNU General Public License v3.0 of later.

Die program het **net een venster**, wat by die skerm aanpas: van 'n skootrekenaar met 1024×768 tot 'n monitor van 1920×1080 en groter. In die venster is die logboek, die roepseinveld met die uitruiling, die makro's F1–F12, die check partial, die telling, die cluster, die kaart, die ontvangde RTTY- en CW-teks met die waterval, en die QTC-paneel in die WAE.

Wat dit doen, kortliks:

| Deel | Inhoud |
|---|---|
| Kompetisies | 435 kompetisiedefinisies in `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE met QTC, RTTY-kompetisies, VHF IARU en ARI, QSO party's…); UDC-definisies van N1MM kan ook ingevoer word |
| Telling | intyds: duplikate, vermenigvuldigers, status van die roepsein op elke band, afstande en azimut, rate, ODX |
| Invoer | Enter ESM soos N1MM of in CT/QARTest-styl, check partial (Master.dta, MASTER.SCP), N+1, call history, lokators, kontrole van die uitruiling voor dit gelog word |
| Radio | CAT met Hamlib (COM/USB-poort met interne brug, of rigctld), netwerkradio's van Icom en Kenwood TS-890/TS-990 met LAN-klank, PTT, TUNE |
| CW | WinKeyer, DTR/RTS-lyne, klanktoon of CW via CAT; CW-dekodeerder met horisontale waterval en DeepCW; CW-sleutelbord |
| RTTY | ontvangs met die IonoTTY-enjin (dekodeerder A, B en C = DeepRTTY), vertikale waterval soos MMTTY, AFC, ATC, demping van een toon, Repeat Match; uitsending in AFSK of FSK |
| SSB | WAV-stemboodskappe verwerk soos in WavPTT (volume, filter, kompressor), stem letter vir letter saamgestel, TCI |
| Randtoerusting | versterkers (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotors (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Netwerk | telnet-cluster met skimmer, UDP soos N1MM, WSJT-X/JTDX/MSHV, aanlyn telling, Club Log, QRZ.com, multi-operateur met interlock |
| Uitvoer | Cabrillo 3, ADIF, EDI (een lêer per band), CSV, QSL-etikette, opsomming; invoer van Cabrillo, ADIF en EDI |
| Veiligheid van die logboek | elke QSO word dadelik na skyf geskryf, ontdoen, rugsteun in 'n vouer |

**Vernaamste erkennings.** RTTY-enjin: IonoTTY van OK2ZAW (GPL-3). Dekodeerder C: DeepRTTY van e04. CW-dekodeerder: CWKey van IZ0JNY (GPL-3), saam met IC8TEM ontwikkel; DeepCW van e04 (MIT) met ONNX Runtime. CAT en rotors: Hamlib (LGPL). Rotorprotokolle en CALL3 uit YA-ROT van IC8TEM. Icom oor die netwerk: oorgedra van wfview. Lande: cty.dat van AD1C. Grense van die CQ- en ITU-sones: HB9HIL (MIT). Koppelvlak: Avalonia; lettertipes Inter en Roboto Mono. Inspirasie: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). Die volledige lys is in hoofstuk 19.

> ⚠ Waarskuwing: Die kompetisiereëls wat in die kompetisielys as «da verificare» (moet nagegaan word) gemerk is, moet voor die kompetisie met die amptelike reëls vergelyk word.

## 2. Installering en eerste begin

### Pakkette

.NET hoef nie geïnstalleer te word nie: elke pakket bevat reeds alles.

| Pakket | Stelsel | Opmerkings |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64-bis | Hamlib ingesluit, met DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64-bis | installeerder van dieselfde pakket |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32-bis | Hamlib ingesluit, met DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib ingesluit, met DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 en later, 32-bis | .NET 6, Hamlib ingesluit, **sonder DeepCW**. Die internetverbindings gebruik TLS 1.2: nie op Windows 7 getoets nie |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 en later | installeerder van dieselfde pakket. Die internetverbindings gebruik TLS 1.2: nie op Windows 7 getoets nie |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 en later, 64-bis | .NET 6, Hamlib ingesluit, **sonder DeepCW**. Die internetverbindings gebruik TLS 1.2: nie op Windows 7 getoets nie |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64-bis | Hamlib uit die pakket `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib uit die pakket `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib uit die pakket `libhamlib4`, **sonder DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **sonder DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib van Homebrew; toep nie onderteken nie |

Die pakkette is op die projek se *Releases*-blad op GitHub.

**Windows.** Met die zip: pak die vouer uit en begin `YA-CONTEST.exe`. Met die installeerder: volg die bladsye (Italiaans, Engels of Spaans); jy kan 'n ikoon op die lessenaar kies. Die installeerder vra administrateurregte, of om net vir jou te installeer.

**Windows-waarskuwing by die eerste installering.** YA-CONTEST vir Windows het nie die betaalde digitale handtekening nie. Die eerste keer kan Windows «Windows het jou rekenaar beskerm» wys, met «onbekende uitgewer». Laai die program net van die amptelike bladsy af, `https://github.com/ic8tem/YA-CONTEST/releases`. As jy dit daar gekry het, druk **Meer inligting** en dan **Voer tog uit**. Om seker te wees dat die lêer die gepubliseerde een is, maak die opdragvenster (Command Prompt) in die lêer se vouer oop en tik `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: die getal moet gelyk wees aan dié langs die lêernaam in `SHA256SUMS.txt`, op dieselfde bladsy. As dit verskil, moenie dit oopmaak nie en laai dit weer af.

**Linux.** Pak uit en begin `./YA-CONTEST`. Vir die radio is die pakket `libhamlib4` nodig; vir die seriële poorte moet jou gebruiker in die groep `dialout` wees.

**macOS.** Pak uit; die toep is nie onderteken nie, dus vra die stelsel die eerste keer dat dit oopgemaak word om bevestiging. Hamlib word met Homebrew geïnstalleer. `.dmg` → YA-CONTEST.app → `/Applications`.

### Datavouers

Instellings, logboeke en databasisse is nie in die programvouer nie, maar in die profielvouer:

| Stelsel | Profielvouer |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux en macOS | `~/.config/YA-CONTEST` |
| Draagbare weergawe | `profilo` binne die programvouer |

In die profielvouer:

| Lêer of vouer | Inhoud |
|---|---|
| `impostazioni.json` | al die instellings |
| `impostazioni.buona.json` | kopie van die instellings wat by die laaste suksesvolle begin gemaak is: word vanself gebruik as die lêer beskadig raak |
| `impostazioni.illeggibile-DATA.json` | die beskadigde lêer, opsy gesit |
| `edi-scritti.json` | dien om EDI-lêers wat met die hand verander is, te herken |
| `log` | die logboeke (`.yalog`) en die dag se gedekodeerde teks (`decodifica_AAAAMMGG.txt`) |
| `dati` | databasisse: Master.dta, MASTER.SCP, call history, CALL3, VHF-lêers |
| `voce` | opgeneemde letters en syfers vir die saamgestelde stem |
| `WAV` | die lêers van die stemboodskappe |
| `contest` | ingevoerde kompetisiedefinisies (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | afgelaaide cty.dat (het voorrang bo dié van die program) |
| `regolamenti.json` | uitslag van die laaste kontrole van die reëls |
| `eccezioni-nominativi.txt` | die lande wat jy self aan roepseine gegee het («… è di…» (… is van…), hoofstuk 5) |

**Draagbare weergawe.** In die pakket is die lêer `portable.txt.esempio`. Hernoem dit na `portable.txt`: van dan af is instellings en logboeke in die vouer `profilo` langs die program, byvoorbeeld op 'n USB-stokkie. Die installeerder kopieer nie `portable.txt` nie.

### Eerste begin

1. Die eerste keer op elke rekenaar maak **Bande di questa postazione** (Bande van hierdie posisie) oop: merk dié wat jy van hier af kan gebruik. Daarna, by 'n nuwe installasie, maak die **Verifica guidata** (Begeleide kontrole) oop: een stap op 'n slag kontroleer dit roepsein, radio, uitsending, klank en die res (hoofstuk 15). As jy dit afgeskakel het en die roepsein ontbreek, maak die venster **Stazione** (Stasie) oop: tik roepsein en lokator in.
2. **File › Nuovo contest…** (Lêer › Nuwe kompetisie…): kies die kompetisie (hoofstuk 4).
3. **Impostazioni › Radio, keyer e audio…** (Instellings › Radio, keyer en klank…): verbinding van die radio, PTT, CW, RTTY, klank.
4. **Impostazioni › Rete…** (Instellings › Netwerk…): cluster, UDP, aanlyn telling.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Instellings › Databasisse › Laai bygewerkte cty.dat en MASTER.SCP af).
6. Vir foon: **Impostazioni › Macro e messaggi vocali…** (Instellings › Makro's en stemboodskappe…).

### Die databasisse bywerk

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** laai `cty.dat` van country-files.com (AD1C) en `MASTER.SCP` van supercheckpartial.com af. Die lêers gaan in die profiel; die program lees hulle dadelik weer in, ook tydens die kompetisie: lande en punte word herbereken en die oop logboek bly soos dit is, met sy Ontdoen. 'n Boodskap in die balk onder sê wat bygewerk is. Die lande wat jy self reggestel het («… è di…» (… is van…)) bly behoue.

**Programopdaterings.** By elke begin (ná 15 sekondes) en daarna elke 6 uur kyk YA-CONTEST op GitHub of daar 'n nuwer weergawe is. By verstek doen dit alles self en **nooit tydens die kompetisie nie**: tydens die kompetisie soek dit niks nie en laai dit niks af nie, dit wag vir die einde (**Controlla adesso** (Kontroleer nou) werk altyd). Daarna laai dit die nuwe weergawe in die agtergrond af, kontroleer dat die lêer identies is aan die gepubliseerde een (SHA-256 soos deur GitHub verklaar), waarsku met 'n teks onderaan en installeer dit **wanneer jy die program toemaak**; die volgende keer maak dit reeds bygewerk oop. As die kompetisie van die oop logboek aan die gang is, of die laaste QSO minder as 'n uur gelede was, installeer dit niks nie en wag vir die volgende keer dat jy toemaak. Dieselfde geld as jy besig is om die rekenaar af te skakel. As 'n ander kopie van YA-CONTEST uit dieselfde vouer oop is, of die VHF-module wat jy self oopgemaak het, wag die opdatering vir die volgende keer dat jy toemaak: maak in daardie geval die module voor die program toe. 'n Module wat deur die program oopgemaak is, sluit vanself. Die logboek, die instellings en die draagbare profiel bly behoue. Dieselfde keuses is in **Impostazioni › Rete… › Aggiornamento automatico** (Instellings › Netwerk… › Outomatiese opdatering), met die soort installasie en die datum van die laaste kontrole. Hoe dit bygewerk word, hang af van hoe jy dit geïnstalleer het:

| Installasie | Hoe dit bygewerk word |
|---|---|
| Windows met die setup | By toemaak begin die nuwe setup stil (as jy vir alle gebruikers geïnstalleer het, vra Windows administrateurstoestemming). |
| Linux met die .deb-pakket | Met apt, soos die res van die stelsel: die pakket voeg self die getekende argief van YA-CONTEST by, dus kom dit met **Aggiornamenti software** (Sagteware-opdaterings) of met `sudo apt update && sudo apt upgrade`. Die stelsel se outomatiese opdaterings (unattended-upgrades) raak nie daaraan nie, sodat dit nie in die middel van 'n kompetisie verander nie. Boonop doen die program dit ook: dit laai die nuwe pakket af en installeer dit by toemaak; die stelsel vra jou vir die wagwoord. As apt dit reeds bygewerk het, vra dit niks nie. |
| Linux: `.rpm`, Arch, Slackware | Die program laai die nuwe pakket af en installeer dit by toemaak; die stelsel vra jou vir die wagwoord. |
| Draagbare vouer (Windows-zip, Linux-tar.gz, macOS-zip), `.AppImage`, `YA-CONTEST.app` | By toemaak neem die nuwe weergawe die plek van die oue in: jou eie lêers (profiel, portable.txt, logboeke) word nie aangeraak nie. As iets skeefloop, kom die vorige weergawe vanself terug. Met `.AppImage` en `YA-CONTEST.app` bly die oue langsaan, met 'n naam wat op `.vecchio` eindig, totdat die nuwe een oopgemaak het: as die nuwe een nie begin nie, skrap dit en haal `.vecchio` uit die naam. Die vouer moet skryfbaar wees; as dit nie is nie, maak die release-bladsy oop. |

**Hoe lank dit duur.** Die omruil van die lêers is gewoonlik 'n kwessie van sekondes; op 'n stadige of besige rekenaar kan dit 'n paar minute duur. As jy intussen op YA-CONTEST dubbelklik, maak dit nie dadelik oop nie: dit wag vir die einde en maak dan vanself oop, net een keer.

**As die opdatering onderbreek word** (krag, antivirus), met die vouer of met die Windows-setup, sit YA-CONTEST by die volgende begin die vorige weergawe terug, maak weer oop en sê dit vir jou. As dit egter nie oopmaak nie, is daar in sy vouer `RIPRISTINA-YA-CONTEST.cmd` (`ripristina-ya-contest.sh` op Linux en Mac): dubbelklik daarop en die vorige weergawe kom terug. Die lêer is net daar solank die nuwe weergawe nog nie behoorlik oopgemaak het nie. Met die setup sit Windows die vorige weergawe ook self terug, die eerste keer dat jy weer aanmeld; as jy vir alle gebruikers geïnstalleer het, kan dit jou vir administrateurstoestemming vra.

> ℹ Nota: as die Windows-pad 'n aksentteken het (byvoorbeeld die gebruiker «Nicolò»), het die outomatiese opdatering tot by 0.9.9 nie geïnstalleer nie: laai hierdie weergawe met die hand af, die volgendes kom vanself.

**Aiuto › Aggiornamenti del programma** (Hulp › Programopdaterings) bevat: **Controlla adesso** (Kontroleer nou); **Installa ora l'aggiornamento scaricato (e riapri)** (Installeer die afgelaaide opdatering nou (en maak weer oop)); **Torna alla versione precedente…** (Keer terug na die vorige weergawe…); **Controllo automatico all'avvio e ogni 6 ore** (Outomatiese kontrole by begin en elke 6 uur) ja/nee; **Scarica da solo e installa alla chiusura** (Laai self af en installeer by toemaak) ja/nee (met «nee» maak 'n venster oop wat vra: **Installa ora e riapri** (Installeer nou en maak weer oop), **Alla chiusura** (By toemaak), **Più tardi** (Later), **Salta questa versione** (Slaan hierdie weergawe oor)); **Anche le versioni di prova** (Ook toetsweergawes) ja/nee (met «nee» kom net die amptelike weergawes).

**Terug na die vorige weergawe.** As 'n nuwe weergawe jou nie pas nie, laai **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Hulp › Programopdaterings › Keer terug na die vorige weergawe…) die een af wat jy voorheen gehad het, kontroleer dit en sit dit terug; logboek en instellings bly behoue. Die verwerpte weergawe installeer nie weer vanself nie: die program wag vir die volgende een. Internet is nodig en 'n mens kan nie laer as 0.9.5 gaan nie. As jy logboeke met die nuwe weergawe oopgemaak het, maak eers 'n kopie daarvan. Met die Linux-pakkette laai die program die lêer af en gee jou die opdrag wat jy moet tik.

**Linux-pakkette.** Dit is die stelsel wat die wagwoord vra (polkit, opdrag `pkexec`), nie YA-CONTEST nie. As jy kanselleer, as die wagwoord verkeerd is of as die stelsel besig is, bly die vorige weergawe en die program sê dit een keer; daardie weergawe word nie weer vanself aangebied nie. In **Impostazioni › Rete… › Aggiornamento automatico** (Instellings › Netwerk… › Outomatiese opdatering) kry jy die rede en die opdrag om met die hand te gee; om weer te probeer: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Hulp › Programopdaterings › Kontroleer nou). As `pkexec` ontbreek, word die pakket afgelaai en installeer jy dit self met daardie opdrag. Waar pakkette nie so geïnstalleer kan word nie (byvoorbeeld Fedora Silverblue), maak die release-bladsy oop.

> ℹ Nota: Met `.rpm`, Arch en Slackware begin die outomatiese opdatering by die weergawe wat dit bevat: daardie een installeer jy met die hand, die volgendes kom vanself. Die installering van die Linux-pakkette vanuit die program is nog nie op regte stelsels getoets nie.

Om op Linux met apt te installeer (net een keer; daarna kom die opdaterings vanself):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Of laai `ya-contest_<versione>_amd64.deb` van die release-bladsy af en installeer dit met `sudo apt install ./ya-contest_<versione>_amd64.deb`: die argief word self bygevoeg, die eerste keer; as jy dit later verwyder, kom dit nie terug nie. Die opdragte is `ya-contest` en `ya-contest-vhf`, en die twee items is in die toepassingskieslys (Amateurradio). Om alles te verwyder: `sudo apt purge ya-contest`.

**Ingeslote databasisse.** Die pakket bevat reeds `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (VHF-lokators) en `vhfdb_eme_ghz.txt` (EME en GHz), in die program se `data/db`-vouer: check partial, N+1 en die lokators werk dadelik. `vhf.csv` en `MasterVHF.dta` kom uit die databasis van die Europese VHF-kompetisies van IARU Streek 1. 'n Lêer met dieselfde naam in die profiel se `dati`-vouer neem die plek van die ingeslote een in. By die eerste begin, en daarna elke 7 dae, laai die program self bygewerkte `cty.dat` en `MASTER.SCP` af (stil; net as daar iets nuuts is, verskyn 'n boodskap). Die VHF-lokators van die IARU-robot word nie vanself afgelaai nie, want die webwerf laat dit nie vir programme toe nie: die ingeslote kopie bly totdat jy 'n nuwe een in die `dati`-vouer sit. As check partial geen databasis vind nie, verskyn 'n waarskuwing met die oplossing in die paneel.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Instellings › Databasisse › Maak databasisvouer oop…) maak die vouer `dati` oop. Jy kan met die hand daarheen kopieer:

| Lêer | Gebruik |
|---|---|
| `*.dta` (Master.dta) | check partial; 'n naam met «VHF» geld as VHF-databasis |
| `*.scp` (MASTER.SCP) | check partial en N+1; RTTY-dekodeerder C gebruik dit om roepseine reg te stel |
| `*history*.txt` | call history: reeds bekende uitruiling van die roepsein. As die naam met die kode van die kompetisie begin (bv. `CQWWCW_history.txt`), geld dit net vir daardie kompetisie |
| `CALL3*` | lokators van die roepseine (VHF) |
| `*VHF*.csv` | lokators van die roepseine (VHF) |
| `*EME*.txt` | lokators van die EME-stasies |
| `groups.json`, `dxcc_matches_one_iota.json` | amptelike IOTA-lys: naam van die groep, kontrole van die verwysing, voorgestelde verwysing (sien hieronder) |

Die databasisse word met die begin in die agtergrond gelees; **Impostazioni › Banche dati › Ricarica le banche dati** (Instellings › Databasisse › Laai die databasisse weer) lees hulle weer sonder om te herbegin.

**IOTA-lys.** Die amptelike lêers van iota-world.org is vir persoonlike, nie-kommersiële gebruik, daarom is hulle nie in die pakket nie en die program laai hulle nie self af nie. Laai hulle self af van die **Downloads**-bladsy van iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…** (Instellings › Databasisse › IOTA-lys: Downloads-bladsy van iota-world.org…)): jy het `groups.json` en `dxcc_matches_one_iota.json` nodig. Sit hulle in die vouer `dati` (**Elenco IOTA: apri la cartella dove metterlo…** (IOTA-lys: maak die vouer oop waar dit moet gaan…)) en laai die databasisse weer. As hulle ontbreek, verskyn die waarskuwing met die oplossing een keer wanneer 'n kompetisie met die IOTA-veld oopgemaak word; die program werk tog, sonder groepname en sonder die kontrole van die verwysings.

## 3. Die hoofvenster

Van bo na onder:

| Gebied | Inhoud |
|---|---|
| Kieslysbalk | File, Modifica, Visualizza, Impostazioni, Aiuto (Lêer, Wysig, Aansig, Instellings, Hulp); regs die naam van die kompetisie, roepsein en UTC-horlosie; daarlangs, wanneer nodig, die huidige pouse, die tye op die band en die aftelling na die einde van die kompetisie (hoofstuk 5) |
| Radiostrook | frekwensie, modusknoppie, RUN/S&P, TUNE, status van die radio; regs die kompetisie se bande uit dié van hierdie posisie |
| Paneelgebied | logboek, ontvangde teks, QTC, check partial, punte, cluster, kaart |
| Invoerreël | roepsein, uitruilvelde, drie inligtingsreëls en, wanneer nodig, die waarskuwings en die QSO's «Da finire» (Om te voltooi); regs die makro's F1–F12 in 3 rye × 4 kolomme |
| Statusbalk | QSO's, punte, vermenigvuldigers, QTC, ODX, rate; telling; versterker; regs die uitgesaaide teks en die boodskappe |

### Radiostrook

- **Frekwensie** in kHz, van die radio gelees. Dit word rooi, met die woorde «CAT perso» (CAT weg), wanneer die radio nie meer antwoord nie (hoofstuk 10). Daarlangs kan «PTT non rilasciato: controlla la radio» (PTT nie losgelaat nie: kontroleer die radio) in rooi verskyn (hoofstuk 10). Met die IC-9700, as die SUB op die radio gekies is, verskyn op die reël daaronder **ascolto 432,200 ⇄** (luister 432,200 ⇄): logboek, nommers en rotor bly op die MAIN, en 'n klik ruil hulle om. Met die «?» aan die einde weet die program nog nie watter van die twee ontvangers van band verander het nie (hoofstuk 10).
- **Modusknoppie**. Klik: volgende modus uit dié van die kompetisie; op HF is RTTY ook in die ry wanneer die kompetisie dit nie toelaat nie ('n waarskuwing herinner jou dat die QSO's 0 punte tel). Regsklik: alle modusse (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). 'n Modus wat die reëls nie toelaat nie, word gemerk met «non previsto dal regolamento: QSO a 0 punti» (nie in die reëls nie: QSO's teen 0 punte): daardie QSO's gee geen vermenigvuldigers nie en die stasie kan weer in die regte modus gewerk word. 'n Modus wat net op die huidige band nie toegelaat word nie, het «solo un avviso» (slegs 'n waarskuwing) langsaan: die QSO word steeds gelog. FM en AM tel as SSB.
- **RUN / S&P**. Klik: wissel tussen die twee (ook Alt+U). In RUN is die knoppie geel. Op HF verander dit ook vanself: F1 skakel oor na RUN, en as jy die VFO van die CQ-frekwensie af wegdraai, gaan dit oor na S&P. **Ctrl+Q** keer terug na die frekwensie en die modus van die CQ, in RUN (hoofstuk 5).
- **TUNE**: draergolf om in te stem (hoofstuk 10). Terwyl ingestem word, verander die knoppie van kleur en tel die sekondes.
- **− 28 WPM +** (net in CW, langs TUNE): die CW-spoed met die muis, 1 WPM per klik of met die muiswiel; PgUp / PgDn met 2.
- **Stasiepaneel** (opsioneel): een reël onder die strook, net as daar 'n rotor (hoofstuk 10, «Rotors») of 'n afgeleë radio met IP-TRX-CTRL is.
- **Status van die radio**: naam van die radio en status van die verbinding, split, RIT, keyer en CW-spoed, azimut van die rotor, enige RTTY-foute.
- **Bande van die kompetisie** (regs, hoogstens 10), uit dié van hierdie posisie (hoofstuk 15). Die band in gebruik is uitgelig; vir die roepsein wat jy tik, is die ander bande gekleur: vermenigvuldiger, nuut, duplikaat (deurgehaal). Klik op 'n band: QSY na die laaste frekwensie wat op daardie band in die huidige modus gebruik is, anders na 'n tipiese frekwensie.

### Statusbalk

Links: `QSO`, `Punti` (punte), `Molt.` (vermenigvuldigers), `QTC`, `ODX` (VHF), `Rate` oor die laaste 10 QSO's; dan die telling in groot letters en die status van die versterker. As dit aan is, verskyn ook die geraasvermindering `NR 1,2 %` daar (gebruikte CPU; klik = aan/af). Met die terugspeel aan is daar ook **↺ 30 s** (hoofstuk 9). Regs: die teks van die laaste uitsending (`TX: …` of `▶ F1 …` in foon) en die boodskappe van die program, wat ná 8 sekondes verdwyn.

### Outomatiese uitleg

Met **Visualizza › Disposizione pannelli…** (Aansig › Paneeluitleg…) op «automatica» (outomaties, verstek) hang die uitleg af van die breedte van die venster, gedeel deur die grootte gekies in Caratteri e dimensione (Lettertipes en grootte):

| Breedte | Uitleg |
|---|---|
| minder as 1200 px (kompak) | links die bandmap; dan die logboek, daaronder die ontvangde teks in digitale modusse; regs oortjies: Check, QTC, Punti, Mappa (Check, QTC, Punte, Kaart) |
| 1200–1700 px (medium) | links die bandmap; logboek, vaste Check partial, oortjies (Mappa, QTC, Punti) |
| meer as 1700 px (breed) | links die bandmap; in die middel die logboek met ontvangde teks en QTC langs mekaar daaronder; regs Check bo en oortjies onder (in VHF-kompetisies met die kaart: groot kaart regs bo, Check en Punti in oortjies daaronder) |

In VHF-kompetisies is die kaart opsioneel: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Aansig › Kaart in VHF-kompetisies: ja/nee — verander) (verstek ja).

Tussen een kolom en die volgende is daar 'n skeier wat jy met die muis sleep om die kolomme wyer of smaller te maak (band map, logboek, check, punte/kaart); die gekose breedtes bly behoue, vir elke uitleg.

Die paneel **Testo ricevuto** (Ontvangde teks) verskyn net in digitale modusse (RTTY, PSK, FT8, FT4) en in CW met die dekodeerder aan. Die paneel **QTC** verskyn net in kompetisies met QTC's (WAE). In kompetisies met lokators is die kaart die lokatorkaart. Die lokatorkaart skuif jy deur dit met die muis te sleep; die muiswiel verander die zoem (die punt onder die muis bly stil); dubbelklik = weer gesentreer op jou lokator. 'n Klik op 'n kolletjie wys vir 15 sekondes die besonderhede van die QSO: roepsein, tyd, band, modus, gestuurde en ontvangde uitruiling, km, punte en bonus. In die titel van die kaart: **Etichette** (Etikette) (name van die vierkante, as daar plek is) en **Confini** (Grense) (kuslyne en landsgrense, ook op die sonekaarte); die keuses bly behoue. Die keuse **Stati USA** (VSA-state) wys die 50 state (Alaska en Hawaii in die blok onder): groen dié wat gewerk is (uit die ontvangde uitruiling), met die telling onder.

**Tellingstrook.** Onder die radiostrook, groot: QSO's, punte, vermenigvuldigers (as die kompetisie dit het), QTC's en rate. In die radiostrook, langs die status van die radio: in VHF-kompetisies die **ODX** (roepsein en km), met die telling regs in die strook; op HF die **telling**. In die logboek wys die laaste kolom die nuwe vermenigvuldigers en, in kompetisies met bonusse (IAC: nuwe vierkant), die bonus wat met daardie QSO verdien is (bv. «bonus +500 JN61»).

**Modus of band nie toegelaat nie.** As die reëls die modus waarin jy is nie op daardie band toelaat nie, verskyn onder die velde 'n omraamde reël met die rede, byvoorbeeld «⚠ 2 m FM: …». Dit is net 'n waarskuwing: die QSO word steeds gelog. Waar FM van 10 GHz af op toegelaat word, waarsku dit nie op daardie bande nie. Dit word in **Tasto Invio** (Enter-sleutel) afgeskakel (hoofstuk 15).

**Einde van die kompetisie.** In die laaste 15 minute lees jy langs die horlosie «Fine fra 12 min» (Einde oor 12 min), dan «GARA FINITA» (KOMPETISIE VERBY). QSO's wat daarna gemaak word, bly in die logboek met «(dopo la fine)» (ná die einde) en tel 0 punte. Dit gebeur net waar die datums en die duur van die kompetisie seker is; die begin word by die aktiwiteitsure reggestel (Ctrl+O). Dit word in **Tasto Invio** (Enter-sleutel) afgeskakel (hoofstuk 15).

**Logboekreëls.** Regsklik op 'n logry open die wysigvenster vir daardie QSO (OK stoor, Kanselleer laat dit soos dit was; die telling word in elk geval van voor af herbereken). Regsklik op die leë deel van die log open die kieslys om te kies hoeveel rye om te wys (almal, laaste 5, 10, 15, 20), met die items vir die gekose QSO; **Ctrl+regsklik** op 'n ry open dit vir daardie QSO. Dieselfde kan met **Visualizza › Righe del log: … — cambia** (Aansig › Logboekreëls: … — verander), wat beurtelings tussen die keuses wissel. Met 'n getal kry die logboek die hoogte van soveel reëls en die res van die ruimte gaan na die ontvangde teks en die waterval.

### Pasgemaakte uitleg in sones

Merk in **Visualizza › Disposizione pannelli…** die opsie **Personalizzata** (Pasgemaak) en kies 'n sone vir elke paneel:

| Sone | Posisie |
|---|---|
| Sinistra (Links) | kolom links |
| Centro (Middel) | boonste deel van die middel |
| Centro in basso (Middel onder) | onderste deel van die middel |
| Destra in alto (Regs bo) | kolom regs, bo |
| Destra in basso (Regs onder) | kolom regs, onder |
| Nascosto (Versteek) | die paneel is nie sigbaar nie |

| Paneel | Verstek-sone |
|---|---|
| Log (Logboek) | Centro |
| Testo RTTY/CW (RTTY/CW-teks) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (Punte) | Destra in basso |
| Cluster | Sinistra |
| Mappa (Kaart) | Destra in basso |

Meer panele in dieselfde sone word oortjies. 'n Leë sone verdwyn; sonder middel neem die laaste kolom die res van die ruimte. Die skeidslyne tussen die sones word met die muis gesleep en die afmetings bly van een begin tot die volgende behoue. **Ripristina le zone di serie** (Herstel verstek-sones) stel die tabel hierbo terug.

> ℹ Nota: As jy die QTC op «Nascosto» gestel het, bring Ctrl+Z in die WAE dit terug na sy verstek-sone.

### Lettertipes en grootte

**Visualizza › Caratteri e dimensione…** (Aansig › Lettertipes en grootte…):

| Veld | Wat dit doen |
|---|---|
| Interfaccia (Koppelvlak) | lettertipe van kieslyste, panele, knoppies en vensters. Verstek Inter (ingesluit, deurgehaalde nul); of 'n stelsellettertipe |
| Spaziatura fissa (Vaste breedte) | lettertipe van roepseine, uitruilvelde, logboek, ontvangde teks. Verstek Roboto Mono (ingesluit, deurgehaalde nul) |
| Dimensione (Grootte) | 80, 90, 100, 110, 125, 140, 160 %: vergroot of verklein die hele venster, teks ingesluit |
| Anteprima (Voorskou) | 'n toetsreël met die lettertipe met vaste breedte |

Die lettertipe van die koppelvlak geld ten volle vanaf die volgende begin; grootte en vaste breedte dadelik (sommige velde vanaf die volgende begin).

**Per venstergedeelte.** Onder die algemene velde is daar 'n tabel met een ry vir elke deel van die venster: Logboek, Bandmap en cluster, Check partial, Ontvangde teks (RTTY/CW), Punte, QTC, Kaart en Invoerreël (roepsein, uitruilvelde en die inligtingsreëls daaronder; nie die F1–F12-sleutels nie). Kies vir elkeen die **lettertipe** («come il resto» (soos die res) = die algemene een) en die **grootte** in punte, met verwysing na die hoofteks van die gedeelte (byvoorbeeld die roepseine van check partial of die roepseinveld); «auto» = verstekgrootte, tussen hakies aangedui. Die res van die gedeelte (titels, opskrifte, velde) groei of krimp eweredig, ook die roepseine wat in die bandmap geteken word en die skrif op die kaart. Die voorskou wys die keuse; **Ripristina** (Herstel) stel 'n ry terug na «come il resto / auto», **Ripristina tutte le sezioni** (Herstel alle gedeeltes) stel almal terug. Die keuses geld dadelik ná OK, sonder om weer te begin, en kom by die algemene Grootte (%).

**Tema** (kieslys Visualizza › Tema (Aansig › Tema)) kies een van die ses temas van NBMODES-IC8TEM: **Chiaro** (Lig), **Notte** (Nag), **Nero** (Swart), **Pastello azzurro** (Pastelblou), **Malva** (Malva) en **Scia meteorica** (Meteoorspoor) (Notte, Nero en Scia meteorica is donker), of, ná die skeidingslyn, een van die drie eie temas van YA-CONTEST, almal donker en bedoel vir lang sessies: **Arancione** (Oranje: warm bruin agtergrond, kontroles in oranje, waarskuwings in goudgeel), **Verde** (Groen: donkergroen konsole, vermenigvuldigers van die tweede reeks in lemmetjiegroen) en **Rosso** (Rooi: amper swart agtergrond met rooi aksente, min blou lig: geskik vir die nag). In die drie temas bly die statuskleure onderskeibaar: nuwe roepsein in ligblou (in Rosso in bleek goud), nuwe vermenigvuldiger in rooi, duplikaat in grys deurgehaal. Die kolletjie merk die tema in gebruik; die verandering geld dadelik, sonder om te herbegin, ook vir band map, kaarte en dialoogvensters, en bly gestoor. By verstek is die tema Notte; wie die ou donker tema gebruik het, kry Notte, wie die ligte gebruik het, kry Chiaro.

### Die panele

**Logboek.** Kolomme: UTC, Banda, Modo, Nominativo (Band, Modus, Roepsein; met «(dupe)» vir duplikate), Inviato (Gestuur), dan een ontvangde veld per kolom met die kompetisie se etikette, Pt (punte) en Molt. (nuwe vermenigvuldigers; «×2», «×3» as die QSO meer as een oplewer). In die kolom Banda merk «⚠» 'n QSO wat met CAT weg gemaak is; «(da completare)» (moet voltooi word) 'n QSO wat met 'n onvolledige uitruiling gestoor is; «(dopo la fine)» (ná die einde) 'n QSO wat ná die einde van die kompetisie gemaak is en 0 punte tel; «(loc. non confermato)» (lok. nie bevestig nie) 'n lokator wat die program voorgestel het en wat nooit gehoor is nie. Dubbelklik op 'n reël: wysig die QSO. Regsklik op 'n reël: dieselfde. Del: skrap die gekose QSO, ná 'n vraag. Vir die ander keuses, onder meer **Locatore confermato** (Lokator bevestig) en **… è di…** (… is van…; die regte land, hoofstuk 5), Ctrl+regsklik op die reël. Ná 'n klik op die logboek kan jy net tik: letters, syfers en Enter gaan terug na die roepseinveld.

**Check partial.** Vier groepe: roepseine uit MASTER.SCP/Master.dta wat bevat wat jy tik (die identiese in kleur), **N+1** (roepseine wat met een teken verskil, gesorteer volgens die tipiese fout van die modus), **Nel log** (In die logboek: laaste QSO's met soortgelyke roepseine; in grys dié op die huidige band), **Call history / locatore** (Call history / lokator). Klik op 'n roepsein: dit gaan na die roepseinveld.

**Vermenigvuldigers per band en per modus** (**Visualizza › Moltiplicatori per banda e per modo…** (Aansig › Vermenigvuldigers per band en per modus…) of **Ctrl+M**): 'n venster met 'n tabel vir elke soort vermenigvuldiger (land, sone, IOTA, provinsie…); vir elke gewerkte waarde 'n regmerkie in die kolomme van die bande en modusse (CW, SSB, DIG) waar jy dit reeds gewerk het, en onder die totale. Waar die vermenigvuldiger per band **én** per modus tel, staan die letters van die modusse in die blokkie van die band: **C** = CW, **S** = SSB, **R** = RTTY (**D** = digitaal, as die kompetisie meer as een toelaat); vol = gewerk, dof = ontbreek. As jy met die muis daaroor gaan, lees jy dit voluit. Die letters is ook in die ARI DX daar (C, S, R), waar die vermenigvuldiger egter net een keer per band tel. Dit werk homself by elke QSO by; die veld **Cerca** (Soek) filtreer (bv. DL, 14, EU-031). Onder elke tabel is daar 'n opsomming: hoeveel jy gewerk het uit hoeveel moontlikes en die lys van dié wat ontbreek, wanneer die versameling bekend is (provinsies, VSA-state, seksies en die ander lyste van die kompetisie; CQ-sones 1–40 en ITU-sones 1–90); by IOTA, met die amptelike lys gelaai, die telling per kontinent (EU, AF, AS, NA, OC, SA, AN). Vir vermenigvuldigers wat per band tel (byvoorbeeld die powiats van die SP DX RTTY, 380 afkortings) is daar ook een ry per band, «20 m: lavorati 12 su 380, mancano 368» (20 m: 12 uit 380 gewerk, 368 ontbreek): 'n klik maak dit oop met die lys van dié wat op daardie band ontbreek. In die kaart wys die keuse **Isole IOTA** (IOTA-eilande) die gewerkte groepe in oranje bo-oor al die groepe van die lys.

**Rate-verloop** (**Visualizza › Andamento del rate…** (Aansig › Rate-verloop…) of **Ctrl+R**): 'n venster wat homself ná elke QSO bywerk (en elke 30 sekondes, want die rate van die laaste minute verander ook sonder nuwe QSO's). Duplikate tel nie.

- Bo die rates in QSO's/uur: **laaste 10 QSO's** en **laaste 100 QSO's** (soos in die statusbalk: die QSO's gedeel deur die tyd van die oudste van hulle tot nou), **laaste 60 minute**, **laaste 10 minute**, en die **beste 60 minute** en **beste 10 minute** van die kompetisie met die tyd waarop hulle geëindig het.
- Die boonste grafiek: die QSO's van elke UTC-uur, verdeel volgens **band**, volgens **modus** of in **run / S&P** (keuse **Barre** (Stawe)). Vaste kleure wat ook onderskei kan word deur mense wat kleure nie goed sien nie; bo agt bande of modusse gaan die laastes na «altre» (ander). Beweeg jy die muis oor 'n uur, verskyn die besonderhede: QSO's, punte, nuwe vermenigvuldigers, die verdeling volgens band/modus, run en S&P, die kumulatiewe totale en, as daar een is, die vorige logboek op dieselfde uur.
- Die onderste grafiek, met dieselfde tydas: die kumulatiewe **QSO's**, **QSO-punte** of **telling** (keuse **Cumulato** (Kumulatief)). Die stippellyn loop voort tot die einde van die kompetisie teen die rate van die laaste 60 minute.
- **Confronta con** (Vergelyk met): 'n logboek van dieselfde kompetisie (gewoonlik dié van verlede jaar) uit die logboekgids, of **Altro file…** (Ander lêer…); dit word gestreep gewys, volgens ure vanaf die begin belyn, met die kumulatiewe QSO's of punte. **Togli** (Verwyder) versteek dit.
- Die tabelle **Per banda** (Per band) en **Per modo** (Per modus): QSO's, punte, nuwe vermenigvuldigers, aandeel in die totaal en QSO's van die laaste uur.
- **Proiezione a fine contest** (Projeksie tot die einde van die kompetisie): begin (die volle uur van die eerste QSO) en einde (uit die duur in die reëls, as die definisie dit aandui), gemiddelde en huidige rate, hoeveel QSO's aan die einde teen die huidige en teen die gemiddelde rate, en 'n geskatte telling met die huidige vermenigvuldigers (in werklikheid groei hulle nog: dit is 'n versigtige skatting).
- **Obiettivo** (Doelwit): tik 'n aantal QSO's of punte in; die venster sê hoeveel nog ontbreek en watter rate tot die einde nodig is, en vergelyk dit met die huidige. Die doelwit bly gestoor.

**Telling.** Tabel per band met QSO's, punte en 'n kolom vir elke soort vermenigvuldiger, dan die totale, die telling, die formule, (vanaf 50 MHz) die kolomme **Media pt** (Gem. pt) (punte per QSO, met die berekening van die reëls) en **Media km** (Gem. km) (werklike gemiddelde afstand, sonder vermenigvuldigers of bonuspunte), die duplikate, die rate oor die laaste 10 en 100 QSO's en die duur.

**Bandmap en cluster.** Die spots van die huidige band (by verstek uit die laaste 30 minute) op 'n klikbare frekwensieliniaal (hoofstuk 11).

**Kaart.** Drie aansigte, uit die paneel se aftrekkieslys: **Locatori (VHF)** (Lokators), **Zone CQ** (CQ-sones), **Zone ITU** (ITU-sones). Die beginaansig hang van die kompetisie af.

- Lokators: gewerkte blokke in groen, sirkels op 250, 500, 750 en 1000 km, 'n lyn vir elke QSO (die langste, die ODX, in geel), die sektor van die rotor, die gesoekte stasie as 'n klein pers vierkantjie, die ODX onder geskryf. Jou lokator moet in Stazione (Stasie) wees.
- Sones: wêreldkaart met die gewerkte sones in groen en die sone van die huidige roepsein in geel; onder «zone lavorate: n/40» (gewerkte sones: n/40, of n/90).

## 4. 'n Kompetisie oopmaak en Cabrillo-opskrif

### Nuwe kompetisie

**File › Nuovo contest…** (Lêer › Nuwe kompetisie…) maak die lys van kompetisies oop. Tik in die veld **Cerca** (Soek) 'n deel van die naam of van die Cabrillo-kode. Dit is 'n tabel, een reël per kompetisie: **Data** (Datum: die volgende keer dat dit plaasvind), **Contest** (Kompetisie), **Cabrillo / titolo EDI** (Cabrillo / EDI-titel: die naam wat in die logboeklêer geskryf word), **Modi** (Modusse), **Bande** (Bande), **Ore** (Ure). 'n Klik op 'n kolomtitel sorteer, nog 'n klik keer om; by verstek is die volgorde volgens datum, van vandag af vorentoe, en die keuse bly behoue. 'n Datum in gewone skrif is die gepubliseerde een; **≈** beteken dit is uit die kompetisie se reël bereken (bv. «tweede volle naweek van Maart») en moet nog bevestig word; in kursief is die kompetisies waarvan net die maand bekend is («giorno da fissare» (dag moet nog bepaal word)) en, heel onder, dié waarvan net 'n vorige aflewering bekend is. As jy die muis op 'n reël laat rus, verskyn die teks van die reëls. Regs kies jy die omvang (**Tutti** (Almal), **HF**, **VHF / UHF / SHF**) en die datums (**Tutte le date** (Alle datums), **Solo date accertate** (Net bevestigde datums), **Prossimi 30 giorni** (Volgende 30 dae)). Kompetisies wat vir stasies van 'n ander land voorbehou is, of waarin jy uit jou land geen punte kry nie, word **in grys** gewys met die rede langs die naam (bv. «in classifica solo stazioni in Germania» (net stasies in Duitsland in die rangorde), «da fuori W/VE non si fanno punti» (buite W/VE geen punte nie)); die land kom van die roepsein in **Stazione** (Stasie). Hulle bly kiesbaar.

Met die begin maak die program die laaste kompetisie en die laaste logboek weer oop. As 'n kompetisie sonder 'n aangeduide logboek oopgemaak word, is die lêer `CODICE_AAAA.yalog`. As daardie logboek nie gevind word nie (geheuestokkie, netwerkskyf of wolk nog nie gereed nie), stop dit en vra: **Riprova** (Probeer weer), **Scegli il log** (Kies die logboek) of **Comincia un log nuovo** (Begin 'n nuwe logboek). As jy 'n nuwe logboek begin, word die vorige een nie vergeet nie: wanneer dit weer verskyn, stel die program dit vir jou voor.

**Kompetisies in rondtes of op verskeie aande.** As by die begin die rondte van die oop logboek verby is en 'n ander een van dieselfde kompetisie aan die gang is, of binne 6 uur begin, maak die program self 'n nuwe logboek met dieselfde data oop en sê dit. Die vorige logboek bly ongeskonde: jy kry dit weer in **File › Apri log…** (Lêer › Maak logboek oop…). Dit gebeur nie met 'n logboek wat jy self in die laaste 24 uur oopgemaak het nie; in multi-operateur, of as die datums nie seker is nie, is daar net 'n waarskuwing. Dit word in **Dati e categoria** (Data en kategorie), item **Contest a tappe** (Kompetisies in rondtes), afgeskakel.

**Die basiese data voor jy begin.** Sodra die kompetisie met **Avanti** (Volgende) of 'n dubbelklik gekies is, maak die vorm oop met die data wat in die Cabrillo of die EDI kom: roepsein, lokator, sones, drywing, antenna, adres, dié wat hierdie kompetisie in die uitruiling gebruik (provinsie, afdeling, IOTA, lidnommer), bande en modusse, naam, e-pos, klub, operateurs, kategorie of EDI-afdeling. Die waardes wat jy laas in daardie kompetisie gebruik het, is reeds ingevul, of anders die algemene; **Rimetti i dati di Impostazioni › Stazione** (Herstel die data uit Instellings › Stasie) bring die algemene terug. As jy die roepsein verander (bv. EA8/IC8XYZ), word die sones herbereken. Die naam van die lêer wat geskep gaan word, staan onder die lokator. **Apri il contest** (Maak oop) skep die logboek; met **Annulla** (Kanselleer) bly die vorige een oop. Onmiddellik daarna maak **Controlla i messaggi** (Kontroleer die boodskappe) oop (hoofstuk 6).

**File › Apri log…** (Lêer › Maak logboek oop…) maak 'n bestaande `.yalog`-logboek oop: kompetisie, roepsein, lokator en kategorie word weer dié waarmee dit gemaak is, want hulle staan in die logboek geskryf.

Wanneer jy 'n kompetisie oopmaak:

- as die huidige modus nie een van dié van die kompetisie is nie, word oorgeskakel na die eerste modus van die kompetisie;
- as die band nie by die kompetisie hoort nie, word na 'n band van die kompetisie gegaan;
- die uitruilvelde en die kolomme van die logboek volg die reëls;
- opskrifdata en kategorie word weer dié wat vir daardie kompetisie gestoor is.

### Die logboeklêer

Die `.yalog`-logboek is 'n tekslêer waarby net bygevoeg word: elke invoer, wysiging, skrapping en QTC is 'n reël wat dadelik na skyf geskryf word. Die lêer se naam is `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, byvoorbeeld `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` (die «/» word «-»): twee logboeke van dieselfde kompetisie, een van die huis af en een draagbaar, kan aan die naam onderskei word. As jy die roepsein of lokator regstel terwyl die logboek oop is, verander die lêernaam ook (nie by multi-operateur nie). In die eerste reël staan die basiese data van die logboek. Logboeke wat met vorige weergawes gemaak is, behou hul naam en kry die data die eerste keer dat jy hulle oopmaak. As die rekenaar afgaan, gaan hoogstens die QSO wat aan die gang is verlore; 'n reël wat ná 'n ineenstorting half bly staan het, word met die herlees oorgeslaan. **File › Apri cartella dei log** (Lêer › Maak logboekvouer oop) maak die vouer oop.

**Dieselfde logboek twee keer oop.** As die logboek reeds in 'n ander kopie van YA-CONTEST oop is, op hierdie rekenaar of op 'n ander in die netwerk, maak dit hier **net-lees** oop, met 'n rooi strook bo: jy kan dit bekyk en uitvoer, maar nie log, regstel of skrap nie. So word die volgnommers nie herhaal nie. Om van hier af te skryf, maak die ander kopie toe en druk **Rileggi il log** (Lees die logboek weer) in die strook. Ook die instellings wat vanuit 'n net-lees-kopie verander word, word nie gestoor nie. Met twee kopieë oop op verskillende logboeke stoor elkeen net wat jy daar verander het.

**Logboek wat met 'n nuwer weergawe gemaak is.** Van 1.0 af staan in elke logboek met watter weergawe van YA-CONTEST dit gemaak is. As jy 'n logboek van 'n nuwer weergawe oopmaak, byvoorbeeld op 'n tweede rekenaar wat nie bygewerk is nie, maak die program eers 'n kopie daarvan langs die logboek, `…_versione-1-2-0.copia-data-ora.yalog`, en sê dit dan in 'n geel strook bo, met die pad van die kopie. Jy kan dadelik werk: die data wat hierdie weergawe nie ken nie, is nie sigbaar nie, maar as jy 'n QSO of 'n QTC regstel, bly dit in die logboek. Daar is net een kopie vir elke logboek en weergawe. As die kopie nie slaag nie, sê die strook hoekom, en die logboek maak tog oop. Die waarskuwing verskyn net wanneer die formaat van die logboek werklik verander het, nie by elke weergawe nie; dit word afgeskakel in **Impostazioni › Rete › Backup** (Instellings › Netwerk › Rugsteun), blokkie **Log di una versione più nuova** (Logboek van 'n nuwer weergawe), maar die kopie word in elk geval gemaak.

### Data en kategorie van hierdie kompetisie

**Impostazioni › Dati e categoria di questo contest…** (Instellings › Data en kategorie van hierdie kompetisie…) bevat die opskrif van die Cabrillo, van die EDI en van die aanlyn telling. Bo, **Stazione in questo contest** (Stasie in hierdie kompetisie): roepsein en lokator wat net in hierdie kompetisie gebruik word (by verstek die algemene uit **Impostazioni › Stazione** (Instellings › Stasie); byvoorbeeld 'n spesiale roepsein of 'n draagbare lokator). In die radiostrook, voor die frekwensie, verskyn die roepsein en lokator van die oop kompetisie. Dit is dieselfde data as in die vorm wat voor 'n nuwe kompetisie oopmaak, en dit **behoort aan die oop logboek**: as jy dit verander, raak dit nie die ander logboeke nie. Data wat dieselfde as die algemene is, volg **Impostazioni › Stazione** as jy dit daar verander.

As die watt die perk van die gekose kategorie oorskry, sê die venster dit: «⚠ 1000 W superano il limite della categoria LOW (100 W): correggi la categoria o i watt, se è un errore.» (1000 W oorskry die perk van die kategorie LOW (100 W): stel die kategorie of die watt reg as dit 'n fout is). Dit is net 'n waarskuwing. As jy drywing, sone of provinsie verander wanneer daar reeds QSO's is, sê 'n ander waarskuwing hoeveel nog die vorige uitruiling het: die logboek verander nie vanself nie.

| Veld | Wat dit doen |
|---|---|
| Nome, Email, Club (Naam, e-pos, klub) | opskrif van die logboek |
| Operatori (multi-op) (Operateurs) | roepseine van die operateurs |
| Operatore (Operateur) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (Bystand) | NON-ASSISTED, ASSISTED (as jy cluster, RBN of skimmer gebruik) |
| Banda (Band) | ALL of 'n enkele band (ook VHF/UHF/SHF, bv. 20M, 2M, 432) |
| Potenza (Drywing) | HIGH, LOW, QRP (die perke staan in die reëls) |
| Modo (Modus) | MIXED, CW, SSB, RTTY, DIGI, FM; in kompetisies met net een modus geld in elk geval dié van die kompetisie |
| Trasmettitori (Senders) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (Stasie) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (Tyd) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (net as die reëls dit voorsien) |
| Volgnommer | kan net gelees word: deurlopend, of op elke band van 001 af, volgens die kompetisie en die kategorie |
| Kategoriekontrole | **Prima dell'invio controlla i QSO fuori dalla categoria** (Kontroleer voor indiening die QSO's buite die kategorie): by verstek aan, geld vir alle kompetisies. Aan: die verklaarde telling in die Cabrillo is dié van jou kategorie; af: dié van die hele logboek (hoofstuk 14) |
| Herinnering aan indiening | **All'avvio ricordami i log ancora da mandare** (Herinner my by begin aan logboeke wat nog gestuur moet word): by verstek aan, geld vir alle kompetisies (hoofstuk 14) |
| Kompetisies in rondtes | **All'avvio apri un log nuovo se ne comincia un'altra** (Maak by begin 'n nuwe logboek oop as 'n volgende rondte begin): by verstek aan, geld vir alle kompetisies in rondtes of op verskeie aande |

Die kategorie dien ook by multi-operateur om die uitsaaireëls te kies (hoofstuk 12). Met die **CLASSIC**-overlay (CQ WW en CQ WPX) bereken die program self ook die Classic-telling, langs die gewone een (hoofstuk 5, *Bedryfsure en pouses*); sonder die woord CLASSIC in die kategorie bereken dit dit nie. Die Cabrillo dra die kategorie wat jy gekies het. In die IOTA bly die reeds gestoorde woord DXPEDITION staan.

**Stasielogboek.** **File › Log di stazione** (Lêer › Stasielogboek) maak die alledaagse logboek oop, buite kompetisies: een enkele lêer, `STATION_log.yalog`, wat nooit eindig nie. Dit het geen telling, vermenigvuldigers of duplikate nie. Jy voer roepsein, rapporte, naam, QTH en notas in; onder die velde staan «Mai collegato» (Nog nooit gewerk nie) of hoeveel keer en wanneer jy daardie stasie al gewerk het.

**File › Copia questo contest nel log di stazione** (Lêer › Kopieer hierdie kompetisie na die stasielogboek) voeg die QSO's van die oop kompetisie by en slaan dié oor wat reeds daar is.

## 5. QSO's invoer

### Die roepseinveld en die uitruiling

Tik die roepsein: alles word vanself hoofletters. Vanaf 3 karakters verskyn drie reëls onder die velde:

1. land, kontinent, CQ-sone, afstand in km en azimut;
2. **DOPPIO su questa banda** (DUPLIKAAT op hierdie band, grys), of **Nuovo moltiplicatore: …** (Nuwe vermenigvuldiger: …), of **Nuovo · n punti** (Nuut · n punte). Die roepnaam word ingekleur soos in N1MM: **groen** as dit minstens twee verskillende vermenigvuldigers werd is (bv. CQ-sone en land), **rooi** as dit een werd is, deurgehaal as dit 'n duplikaat is;
3. met QRZ.com aktief: naam, stad, lokator, QSL-bestuurder en LoTW (hoofstuk 13).

Die uitruilvelde verander volgens die kompetisie en, as die reëls dit voorsien, volgens die roepsein (bv. W/VE of DX). In die invoerreël kom ná die roepsein eers wat jy stuur: **RST tx** (kan verander word, byvoorbeeld in 'n gemengde CW/SSB-QSO) en in vetdruk die **nommer** en die ander gestuurde data as die kompetisie dit vereis; dan wat jy ontvang (**RST rx**, nommer, lokator, vermenigvuldiger). Die RST-veld word vanself met 599 ingevul (59 in foon) en volg die modusverandering: van CW na SSB word 599 59 en omgekeerd ('n rapport wat jy self geskryf het, anders as 59/599, bly staan). Die program stel die reeds bekende uitruiling voor, in hierdie volgorde: die **logboek van hierdie kompetisie** (die jongste QSO met die stasie), die **call history**, en vir die CQ- en ITU-sones **cty.dat**. As jy die sone regstel, bly joune staan. Van wie beweeg (/M, /MM, /AM, /R) word die posisie nie weer uit die logboek voorgestel nie. In die IARU HF stuur die stasies van die verenigings die afkorting (DARC, R1…): die veld aanvaar dit in plaas van die ITU-sone, en by DA0HQ en dergelikes word geen sone voorgestel nie. 'n Waarde wat die program voorstel (logboek, call history, sone, IOTA, lokator) is **grys en kursief** totdat jy dit met Spasie, Tab of Enter in die veld bevestig, of dit oorskryf: so onderskei jy wat jy gehoor het van wat die program verwag. Die registrasie word nie gekeer nie; as jy die roepsein verander, word 'n onbevestigde waarde bygewerk of verwyder.

**Tussen die velde beweeg.** Spasie of Tab: volgende veld, deur almal: roepsein, RST tx, RST rx, nommer, lokator. Shift+Tab: vorige veld. In die twee rapporte is die tweede syfer reeds gekies: met `2` word die 59 'n 52. As jy verkies om dadelik na die nommer te gaan, skakel in **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Instellings › Radio, keyer en klank… › Enter-sleutel) **Con Spazio: Salta i rapporti già scritti** (Met Spasie: Slaan rapporte oor wat reeds ingevul is) aan; Tab gaan altyd deur al die velde.

**Die rapport verander.** Van enige veld af gaan **Alt+V** na die ontvangde rapport en **Alt+Shift+V** na die gestuurde een, met die tweede syfer reeds gekies; Enter, Spasie of Tab bring jou terug na waar jy was. Aan die einde van die rapport kan jy **s** (scatter), **a** (aurora) of **m** (multipath) tik: `59s`.

**Van stasie verander.** As jy 'n ander stasie kies ('n spot, 'n roepsein in die ontvangde teks, in die check partial), word die reël skoongemaak en begin dit van voor af; as jy net die roepsein regstel, bly die reeds ingevulde uitruiling staan. 'n Volledige QSO wat nog nie gelog is nie, gaan nie met een klik verlore nie: die eerste keer verskyn «⚠ QSO con … completo ma non registrato» (QSO met … volledig maar nie gelog nie), en eers as jy dieselfde opdrag binne 5 sekondes herhaal, gaan jy weg.

**Verkorte syfers.** Met **Numeri abbreviati** (Verkorte syfers) aan (verstek, hoofstuk 15) kan jy in die volgnommer N = 9, T of O = 0, A = 1 tik: «1TN» word 109 terwyl jy tik. Die logboek stoor die syfers.

### Vrye invoer: die hele QSO op een reël

As jy verkies om alles op een reël te tik, soos in TACLog, skakel **Scrittura libera** (Vrye invoer) aan in **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Instellings › Radio, keyer en klank… › Enter-sleutel) (by verstek is dit af). In die roepseinveld tik jy die stukke in enige volgorde, met 'n spasie tussenin: `IK1ABC JN45OM 59R 014`. Daaronder lees jy waarheen elkeen gaan: in oranje die twyfelagtiges, in rooi dié wat nie verstaan is nie.

- **Spasie** skei die stukke; **Tab** sit hulle in die velde en gaan daarheen; **Enter** sit elke stuk in sy veld en die QSO gaan voort soos altyd.
- 'n Stuk wat nie verstaan is nie, bly in die reël en die QSO word nie gelog nie, nie eens met Ctrl+Enter nie. Om dit reg te stel, tik die stuk oor.
- As 'n stuk twyfelagtig is, is 'n tweede Enter nodig om te log.

| Jy tik | Dit beteken |
|---|---|
| `59R` | ontvangde rapport 59 |
| `59SR`, `59AR`, `59MR` | ontvangde rapport, via scatter, aurora of multipath |
| `59SS`, `59AS`, `59MS` | gestuurde rapport, via scatter, aurora of multipath |
| `59S` | ontvangde rapport, via scatter; onder 5 GHz is dit twyfelagtig, want dit kan «gestuur» beteken |
| `45` | die nommer; as dit die rapport is, tik `45R` |

### Enter: ESM of CT/QARTest-styl

Dit word gekies in **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Instellings › Radio, keyer en klank… › Enter-sleutel). By verstek is dit ESM.

Om dit aan en af te skakel terwyl jy werk, is daar die knoppie **ESM** langs RUN: groen = aan. Met ESM aan het die F-knoppies wat met die volgende Enter gestuur word 'n rand. Dit werk in CW, RTTY en spraak.

**Vanself van RUN na S&P** (net HF; word afgeskakel met **Run/S&P automatico** (Run/S&P outomaties), hoofstuk 15). F1 skakel oor na RUN en onthou die CQ-frekwensie, een per band. As jy die VFO met meer as 300 Hz in CW en RTTY draai, of met 1 kHz in foon, gaan dit oor na S&P; split tel nie. **Ctrl+Q**, of 'n klik op die merk **CQ** in die band map, keer terug na die frekwensie en die modus van die CQ, in RUN. As jy self verander, met die knoppie of met Alt+U, besluit jy totdat jy weer F1 druk. As die frekwensie verander, stop die outomatiese CQ.

**ESM (soos N1MM)**, in RUN:

| Situasie | Enter doen |
|---|---|
| roepseinveld leeg | F1 (CQ) |
| duplikaat-roepsein | soos die ander: wie weer roep, het jou dikwels nie in sy logboek nie. Met **Lavora i doppi in RUN** (Werk duplikate in RUN) af (hoofstuk 15): die sleutel met «QSO B4» (by verstek F7) |
| uitruiling onvolledig | F5 + F2 (sy roepsein en uitruiling) en fokus op die volgende veld |
| jy het daardie roepsein reeds geantwoord en die wyser is op die uitruiling, nog leeg | F8 (AGN): vra om herhaling |
| soos hierbo, maar in 'n kompetisie met lokator ontbreek net die lokator, of net die nommer | «LOC?», of die sleutel met «NR?» in die teks of in die etiket (by verstek F9): vra net wat ontbreek |
| uitruiling volledig | F3 (TU) en log die QSO |
| uitruiling volledig, maar jy het die roepsein ná die antwoord reggestel | F5 + F3 (regte roepsein en TU) en log die QSO |
| jy het 'n ander stasie bo-oor die vorige een getik | F5 + F2 aan die nuwe stasie; die uitruiling van die eerste word uitgevee |

In S&P:

| Situasie | Enter doen |
|---|---|
| roepseinveld leeg | niks |
| wyser op die roepsein | F4 (my roepsein), elke keer dat jy druk; die wyser bly daar |
| wyser in die uitruiling, nog onvolledig | F4 (my roepsein) |
| wyser in die uitruiling, volledig (ook as dit net voorgestel is) | F2 (uitruiling) en log |
| Ctrl+Enter met die uitruiling volledig | F2 (uitruiling) en log, van enige veld af |

Wanneer die stasie jou antwoord, gaan jy met Spasie of Tab na die uitruiling. Ná 'n antwoord gaan dit dus net verder as jy dit besluit, en 'n uitruiling wat die program voorstel, log niks vanself nie.

**VFO gedraai in S&P** (net HF). As jy wegskuif van 'n stasie wat getik maar nog nie geroep is nie, word die roepsein uit die veld verwyder, sodat jy nie 'n stasie op 'n ander een se frekwensie log nie. Dit bly in die band map, waar dit was, met 'n dowwe merk «non chiamata» (nie geroep nie). As jy reeds die uitruiling getik het, word niks aangeraak nie. Dit word afgeskakel met **Cambio di stazione in S&P** (Ander stasie in S&P) (hoofstuk 15).

**Wanneer die QSO in die logboek kom.** Die QSO word gelog wanneer die boodskap wat dit afsluit werklik uitgaan. As dit nie uitgaan nie (radio of poort ontkoppel, PTT nie gereed nie, uitsending nie toegelaat nie, Esc voordat dit begin), bly die velde vol en lees jy «⚠ … non registrato, il messaggio non è partito» (… nie gelog nie, die boodskap is nie uitgesaai nie): druk weer Enter, of **Ctrl+Enter** om dit tog te log. Met Esc terwyl die boodskap reeds in die lug is, is die QSO in die logboek, en die program sê dit. As daar niks is om uit te saai nie, word dit dadelik gelog.

In foon is F5 + F2 twee stemboodskappe na mekaar, met die PTT aan.

**LOC? en NR?** In foon, as die boodskap nie 'n WAV-lêer het nie of geen sleutel «NR?» heet nie, word niks uitgesaai nie en sê 'n waarskuwing dat jy dit per stem moet vra: «Manca il numero: chiedilo a voce» (Die nommer ontbreek: vra dit per stem). Sodat die program dit vra, kies 'n WAV-lêer en tik `NR?` in die etiket daarvan. In CW en RTTY gaan AGN uit as die boodskap «LOC?» leeg is of as geen sleutel «NR?» het nie. Om altyd AGN te hê, skakel **Manca un pezzo** ('n Stuk ontbreek) af (hoofstuk 15).

**CT/QARTest-styl**: Enter log die QSO wanneer die uitruiling volledig is; Ins = sy roepsein en uitruiling; + (ook dié van die syferpaneel) = F3 (TU) en log. As 'n veld ontbreek: «⚠ manca …: QSO non registrato» (… ontbreek: QSO nie gelog nie).

Die sleutel **Ins** stuur «sy roepsein + uitruiling» ook in ESM-modus.

**«NR?» nadat gelog is.** Met die roepseinveld leeg herhaal F2, Ins en die ander boodskappe met die volgnommer die uitruiling van die laaste QSO wat jy gelog het, met sy nommer (F1 en F3 nie). In foon wys die balk onder die nommer wat jy per stem moet herhaal: «Ripeto 123 a …» (Herhaal 123 vir …).

### Wagtende roepseine (Alt+A)

Jy is in RUN en twee roep jou gelyk: tik die eerste roepsein en druk **Alt+A** (of **Modifica › Metti in attesa il nominativo scritto** (Wysig › Sit die getikte roepsein in die waglys)). Die roepsein gaan na die reël «In attesa» (Waglys), die veld word vry en jy werk die ander een. Sodra die QSO gelog is, gaan die eerste wagtende een **vanself na die veld**: niks word uitgesaai nie, jy antwoord self met Enter. Dit geld in CW, SSB en RTTY; in CW en RTTY kan jy ook **Ctrl + klik** op die roepsein in die ontvangde teks doen.

- **Klik** op 'n wagtende roepsein: dadelik na die veld; **regsklik**: verwyder. Die kleure is dié van die band map.
- Stasies wat reeds gewerk is, kom met 'n waarskuwing in; met **Lavora i doppi in RUN** (Werk duplikate in RUN) af (hoofstuk 15) kom hulle nie in nie.
- As jy reeds daardie stasie se uitruiling getik het, bly die roepsein in die veld.
- Die reël word leeggemaak as jy van modus verander, as jy meer as 1 kHz skuif of as jy na S&P oorskakel.

**Een enkele boodskap.** In RTTY, met iemand in die waglys, stuur die Enter wat die QSO afsluit in plaas van F3 een enkele boodskap wat ook die volgende een roep: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. In CW gebeur dit net as jy **Nominativi in attesa in CW** (Wagtende roepseine in CW) aanskakel (hoofstuk 15): `DL1ABC TU NOW OK2XYZ 5NN 124`. In foon nooit.

**Halwe QSO's op VHF.** Van 50 MHz af op, as jy 'n stasie reeds geantwoord of iets ontvang het en die sein verdwyn, sit **Alt+A** dit onder die QSO's **Da finire** (Om te voltooi), onder die velde. In S&P gaan dit altyd daarheen. Die nommer word weer vry: as die stasie weer roep, kry dit 'n nuwe een.

- **Klik** op 'n roepsein: frekwensie, modus en wat jy reeds ontvang het, keer na hulle plek terug, ook die stukke wat die program nie verstaan het nie.
- **Regsklik**: **Gira l'antenna a …°** (Draai die antenna na …°), in die rigting van destyds, of **Togli dall'elenco** (Verwyder uit die lys). Die antenna draai net van hier af.
- Ses is sigbaar; die ander is in **altri … ▾** (nog … ▾).
- Die lys bly ook as jy die program toemaak. Die stasie gaan daaruit wanneer jy die QSO op daardie band log, ook met die reggestelde roepsein; as jy daardie inskrywing ontdoen, kom dit terug in die lys, solank die logboek oop bly. In 'n groep in die IAC sien elkeen sy eie.

### Kontroles voor dit gelog word

Voor dit gelog word, kontroleer die program die velde:

| Veld | Kontrole |
|---|---|
| Locatore (Lokator) | 6 karakters (of 8; 4 waar die reëls dit toelaat), geldig |
| Blok van 4 karakters | as die kompetisie die blok vra, geldig (bv. JN61); as dit 6 karakters vra, word die QSO net met Ctrl+Enter gelog en tel dit 0 punte totdat jy dit voltooi. Op 50 MHz is 4 genoeg vir wie buite Streek 1 is |
| Progressivo (Volgnommer) | net syfers, hoogstens 5 |
| Zona CQ (CQ-sone) | 1–40 |
| ITU-sone | 1–90 (in die IARU HF ook die afkorting van 'n vereniging) |
| Veld met lys | die waarde is in die lys van toegelate waardes (provinsies, state, seksies…) |

In die UBA-kompetisies (UBA DX, PSK63, Spring, ON Contest) blokkeer 'n **UBA-afdeling wat nie in die lys is nie** nie: die QSO word aangeteken soos geskryf en onder die velde verskyn «⚠ sezione … non in elenco — accettata come scritta» (afdeling … nie in lys nie — aanvaar soos geskryf); die QSO beland ook tussen die QSO's om na te gaan (File › Verifica del regolamento (Lêer › Reëlkontrole)). «XXX» (nie-lede) is in die lys: geen waarskuwing nie, maar in die UBA DX tel dit nie as vermenigvuldiger nie. Belgiese spesiale roepseine (OR, OS, OQ, OP0…) tel as 'n aparte voorvoegsel, bereken soos in die WPX (OR50UBA → OR50, OS0S → OS0).

Dieselfde geld vir state, provinsies en seksies in die ARRL-kompetisies (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day en in die QSO party's: 'n afkorting buite die lys word gelog soos dit getik is, met die waarskuwing, maar **gee nie die vermenigvuldiger nie** totdat jy dit regstel. Afkortings wat dieselfde plek aandui, tel as een: PQ en QC, PEI en PE, NWT en NT, en byna oral NL en NF.

As 'n veld nie reg is nie, word die QSO nie gelog nie: die boodskap sê wat verkeerd is en die fokus gaan na die veld. **Ctrl+Enter** log in elk geval.

As die **uitruiling onvolledig** is, maak Ctrl+Enter die venster «QSO incompleto» (Onvolledige QSO) oop: dit sê wat ontbreek en dat die QSO so 0 punte tel. **Salvalo lo stesso (S)** (Stoor dit tog (S)) sit dit in die logboek met «(da completare)» (moet voltooi word), **Non salvarlo (N)** (Moenie dit stoor nie (N)) laat dit vaar, Esc gaan terug na die velde. In **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Instellings › Radio, keyer en klank… › Onvolledige QSO) kan jy **Salva e consuma il numero** (Stoor en gebruik die nommer op) kies: dit word dadelik gestoor, sonder vrae. In nie een van die twee gevalle word daar uitgesaai nie. 'n QSO wat voltooi moet word, maak nie die goeie een wat later gemaak word 'n duplikaat nie; as jy dit voltooi, kry dit sy punte terug.

**Twyfelagtige roepsein.** As die roepsein nie in die databasisse is nie en daar 'n soortgelyke een is, verskyn onder die velde, sodra jy ophou tik (of die veld verlaat), «… non è nel database; forse …» (… is nie in die databasis nie; dalk …). Dit is net 'n waarskuwing: dit keer nie Enter nie.

**Onbekende land en draagbare stasies.** Onder die velde kan ook «paese sconosciuto: controlla il nominativo» (onbekende land: kontroleer die roepsein) verskyn, wanneer cty.dat dit nie herken nie, en «già collegato come IK1ABC alle 12:34» (reeds gewerk as IK1ABC om 12:34), wanneer die stasie reeds met of sonder /P, /QRP, /M of /A in die logboek is. Hulle word in **Tasto Invio** (Enter-sleutel) afgeskakel (hoofstuk 15).

Dan is daar die **sagte waarskuwings**, wat 'n tweede Enter vra:

- lokator anders as die een wat vir daardie roepsein bekend is (buite VHF-kompetisies; vir VHF sien hieronder);
- volgnommer baie hoër as dié wat in die laaste twee uur ontvang is (minstens 10 QSO's nodig);
- frekwensie buite elke band («… kHz è fuori da ogni banda: nel log andrebbe nei …» (… kHz is buite elke band: in die logboek sou dit onder … kom)).
- onmoontlike rapport (bv. 95);
- roepsein wat halfpad gebly het (bv. «IK8?»);

- IOTA: verwysing wat nie in die lys bestaan nie, van 'n ander DXCC-land as die roepsein s'n, of anders as dié wat vir daardie roepsein bekend is (uit die logboek, die call history, 'n cluster-spot of die land).

By die eerste Enter verskyn die waarskuwing (in geel, met «Invio di nuovo per registrare», Enter weer om te log); by die tweede Enter word die QSO gelog.

**VHF-kompetisies: lokator om te bevestig.** In kompetisies met lokatoruitruiling (van 50 MHz af op), as die ontvangde lokator nie klop met dié van die vorige QSO met dieselfde stasie in hierdie logboek, van die call history of van die databasisse (MasterVHF.dta, CALL3, EME/GHz, vhf.csv) nie, verskyn voor aantekening 'n klein vraag, byvoorbeeld «JN61FW atteso (call history): registro JN61FX?» (JN61FW verwag (call history): JN61FX aanteken?). **Enter** = Ja, die QSO word met die geskrewe lokator aangeteken; **Esc** = Nee, jy gaan terug na die lokatorveld om dit reg te stel. As die stasie in meer as een vierkant bekend is en die geskrewe lokator een daarvan is, vra dit niks. Ongewone afstande word nie tydens die verkeer aangedui nie, net in die reëlkontrole.

**Lokator en land.** As geen stasies van daardie land in daardie blok bekend is nie, verskyn onder die velde byvoorbeeld «JN41: qui non si conoscono stazioni DL» (JN41: geen stasies uit DL is hier bekend nie). Dit keer nie Enter nie; in kompetisies via die Maan is dit nie daar nie.

**Lokator nooit gehoor nie.** As jy log terwyl die lokator nog grys is, dus deur die program voorgestel, bly die QSO gemerk met «(loc. non confermato)» (lok. nie bevestig nie). Om dit te bevestig, gaan met Spasie, Tab of Enter deur die veld voordat jy log; daarna gebruik jy **Locatore confermato** (Lokator bevestig) (Ctrl+regsklik op die QSO) of verwyder jy die merk in **Modifica QSO** (Wysig QSO). Die merk bly in jou logboek: dit kom nie in die lêers vir indiening nie.

### IOTA: groep en vermenigvuldiger in die ander modus

In kompetisies met die IOTA-veld (RSGB IOTA):

- wanneer die veld 'n verwysing het, verskyn in die eerste reël onder die velde **verwysing · naam van die groep** (bv. «EU-017 · Eolie (Aeolian) Islands»); die IOTA-lys moet in die vouer `dati` wees (hoofstuk 2);
- sodra die roepsein ingetik is, vul die leë IOTA-veld homself in met die verwagte verwysing: eers dié uit die kompetisie se logboek, dan die call history, dan die laaste cluster-spot met die verwysing in die kommentaar, laastens die DXCC-land as dit met 'n enkele IOTA-groep ooreenstem (bv. G = EU-005). As jy dit verbeter, bly joune;
- in geel die waarskuwings: verwysing wat nie bestaan nie, van 'n ander DXCC-land, anders as die verwagte een;
- in kompetisies waar dieselfde vermenigvuldiger per band **en per modus** tel (IOTA: CW en SSB), as die verwysing in een modus gewerk is en nie in die ander nie, verskyn byvoorbeeld «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 in CW op 20 m gewerk, ontbreek in SSB): dit is die oomblik om 'n QSY na foon te vra, of om dit te onthou wanneer die stasie na SSB oorgaan.

### Opdragte in die roepseinveld

Tik en druk Enter:

| Tik | Wat gebeur |
|---|---|
| 'n frekwensie in kHz (bv. `14025.3`) | QSY na daardie frekwensie |
| 'n frekwensie onder 1000 (bv. `025.3`) | QSY binne dieselfde band: die huidige MHz bly behoue |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | verandering van modus |

### Duplikate, vermenigvuldigers en telling

Die telling word by elke QSO, wysiging of skrapping vanself herbereken. Duplikate bly in die logboek met «(dupe)» en tel nul.

**/MM-stasies in die CQ WW (CW, SSB en RTTY).** Maritieme mobiele stasies het geen land nie: hulle tel net as sone-vermenigvuldiger, nooit as land nie, sonder waarskuwings. Die sone is dié wat jy ontvang (die sone van die tuisroepsein word nie voorgestel nie en nie met cty.dat vergelyk nie); punte word volgens die kontinent van daardie sone getel (I2XYZ/MM in sone 15 is vir 'n Italianer 1 punt werd, nie nul soos dieselfde land nie). Sones wat oor twee kontinente strek (20, 28, 40) en 'n /MM sonder sone tel as 'n ander kontinent. In die WPX verander /MM nie die voorvoegsel nie. Die gestuurde volgnommer is die hoogste reeds gestuurde + 1, dus word dit ná 'n skrapping nie herhaal nie. Of dit deurlopend is of op elke band van 001 af begin, bepaal die kompetisiereëls (IARU R1 VHF/UHF/µW en byna alle VHF-kompetisies met km: per band; Field Day di Ferragosto: deurlopend). In sommige kompetisies hang dit van die **kategorie** af: in die CQ WPX multi-two en multi-multi, in die ARI DX en die Russian DX multi-multi, in die OK-OM DX multi-two en in die Trans-Tasman multi-multi begin dit op elke band weer by 001, in die ander kategorieë is dit deurlopend. Die keuse is te sien in **Impostazioni › Dati e categoria di questo contest** (Instellings › Data en kategorie van hierdie kompetisie), ry «Progressivo» (Volgnommer).

### Die logboek regstel

| Aksie | Hoe |
|---|---|
| 'n QSO wysig | dubbelklik op die reël, of **Modifica › Modifica QSO selezionato (o l'ultimo)** (Wysig › Wysig gekose QSO (of die laaste)) |
| 'n QSO skrap | Del op die reël, of **Modifica › Cancella QSO selezionato** (Wysig › Skrap gekose QSO); die program vra bevestiging |
| Die laaste wysiging ontdoen | **Ctrl+Shift+Z**, of **Modifica › Annulla ultima modifica al log** (Wysig › Ontdoen laaste wysiging aan logboek) |
| Die invoerreël skoonmaak | **Alt+W** |
| Die regte land aan 'n roepsein gee | Ctrl+regsklik op die QSO in die logboek, **… è di…** (… is van…) |

**Voor daar geskrap word** sê 'n venster watter QSO dit is en wat jy verloor (vermenigvuldigers en punte): **Cancella (C)** (Skrap (C)), **Non contare, X-QSO (N)** (Moenie tel nie, X-QSO (N)), **Annulla (A)** (Kanselleer (A)). Enter en Esc kanselleer. Die vraag word afgeskakel in **Modifica › Chiedi prima di cancellare** (Wysig › Vra voor daar geskrap word).

Die venster **Modifica QSO** (Wysig QSO):

| Veld | Wat dit doen |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (UTC-tyd) | tyd van die QSO |
| Frequenza (Frekwensie) | in kHz (14025.0) of in MHz (14.025); die band word uit die frekwensie herbereken |
| Modo (Modus) | modus van die QSO; van CW na SSB word die verstekrapporte 599 in 59 verander, en omgekeerd, ook in die gestuurde uitruiling |
| Nominativo (Roepsein) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Ontvang: RST, Ontvang: Lokator, …) | een veld vir elke item van die kompetisie se uitruiling (soos die aparte ADIF-velde: RST_RCVD, SRX, GRIDSQUARE…); as die QSO ekstra waardes het, verskyn **Ricevuto: altro** (Ontvang: ander) |
| RST inviato (Gestuurde RST) | as jy dit verander en nie aan die gestuurde uitruiling raak nie, word die uitruiling ook bygewerk (RST_SENT in die ADIF) |
| Progressivo inviato (Gestuurde volgnommer) | as jy die nommer verander en nie aan die gestuurde uitruiling raak nie, word die uitruiling ook bygewerk |
| Scambio inviato (Gestuurde uitruiling) | soos dit in die Cabrillo verskyn (bv. 599 015) |
| Trasmettitore (Sender) | net in kategorieë met twee seine: wie die QSO gemaak het, TX1 of TX2 (run of mult); dit is die laaste kolom van die Cabrillo |
| Registrato col CAT perso (Gelog met CAT weg) | net by daardie QSO's: verwyder die merk nadat jy band en frekwensie nagegaan het |
| Locatore non confermato (Lokator nie bevestig nie) | net by daardie QSO's: verwyder die merk as jy dit werklik gehoor het; as jy die lokator verander, gaan dit vanself weg |

Jy wysig 'n kopie: die QSO in die logboek verander eers met OK. As die tyd, die frekwensie of die volgnommer nie geldig is nie, bly die venster oop en sê dit wat verkeerd is; 'n onmoontlike waarde (sone 82, provinsie wat nie bestaan nie) kan met **Salva lo stesso** (Stoor tog) behou word. Ontdoen geld vir invoere, wysigings en skrappings wat gedoen is sedert die logboek oopgemaak is; 'n reeks QTC's wat saam gestoor is, word in een slag verwyder, en so ook 'n ingevoerde lêer. In multi-operateur ontdoen dit net wat jy op hierdie rekenaar gedoen het, en dit bereik ook die ander posisies. **Non contare (X-QSO)** (Moenie tel nie): die merkblokkie in die wysigingsvenster (regskliek op die ry), of die item in die menu Modifica, hou die QSO in die logboek met 0 punte en sonder vermenigvuldigers; die ry wys «(non conta)» (tel nie) en in die Cabrillo verskyn dit as `X-QSO:`, sodat die teenstasie nie as «nie in die log nie» gemerk word nie. Die stasie kan weer gewerk word. `X-QSO:`-reëls van 'n ingevoerde Cabrillo tel ook nie. In EDI-lêers verskyn dit as 'n `ERROR`-reël: 0 punte, die tyd en die nommer wat jy gestuur het, bly.

**Hierdie roepsein is van…** As cty.dat die verkeerde land aan 'n stasie gee ('n ekspedisie, 'n spesiale roepsein), regsklik op die spot en **… è di…** (… is van…), of Ctrl+regsklik op die QSO in die logboek: soek die land en tik, indien nodig, CQ- en ITU-sone in. Dit geld ook met /P, /M en /QRP, vir alle kompetisies; punte en vermenigvuldigers word dadelik herbereken. Met **Togli l'eccezione** (Verwyder die uitsondering) is dit weer soos in cty.dat.

### Aktiwiteitsure en pouses (Ctrl+O)

Baie reëls beperk die aktiwiteitsure van die enkeloperateur: CQ WPX 36 uit 48 uur, WAE 36 uit 48, ARRL 10 m 36 uit 48, Sweepstakes 24 uit 30 (alle stasies), ARRL RTTY Roundup 24 uit 30 met hoogstens twee pouses, NAQP 10 uit 12, IOTA 12 uit 24 in die 12-uur-kategorie, CQ WW en WPX «Classic» 24 uit 48, VHF «6 uur» in hoogstens twee periodes. CQ WW, ARRL DX en IARU HF het geen beperkings nie. **Visualizza › Ore di attività e pause** (Aansig › Aktiwiteitsure en pouses) (Ctrl+O) wys, vir die kategorie gekies in *Dati e categoria di questo contest* (Data en kategorie van hierdie kompetisie):

- die reëls: maksimum ure, minimum pouse, maksimum aantal pouses of periodes, die 10-minute-reël en bandwisselings per uur by multi, met die bron in die reëls (beperkings wat nog nie bevestig is nie, is as voorlopig gemerk);
- groot die gebruikte ure, dié wat oorbly (groen, oranje onder 30 minute, rooi wanneer hulle op is), die pouse aan die gang en hoeveel pouse jy nog moet neem om die einde te bereik;
- die tydlyn van die kompetisie: aktiwiteit in blou, geldige pouses in groen, te kort gapings (wat as aktiwiteit tel) in oranje, verklaarde pouses bo die balk, «nou» in rooi;
- die lys van tydperke sonder QSO's, met dié wat as pouse geld en dié wat nie;
- die wenke: hoe laat die ure opraak as jy sonder ophou werk, hoeveel pouses oorbly, die ure van die dag met die minste QSO's tot dusver (die beste om te stop).

**Hoe dit getel word.** Soos die log checkers doen, is elke minuut met ten minste een QSO (of een QTC in die WAE) aktiwiteit; 'n reeks minute sonder QSO's is slegs 'n geldige pouse as dit die minimum duur bereik, anders tel dit as aktiwiteit. Laat dus tussen twee QSO's een minuut meer as die minimum: vir 'n pouse van 60 minute, ná 'n QSO om 12:00 die volgende om 13:01 of later (12:00 → 13:00 laat slegs 59 vrye minute). Die tyd voor die eerste QSO en ná die laaste is pouse; in die Stew Perry tel ook daardie minute as aktiwiteit as die gaping korter as 30 minute is. In die ARRL RTTY Roundup geld slegs die twee langste pouses. As jy die beperking oorskry, sê die program vanaf watter tyd en hoeveel QSO's die gevaar loop om nie te tel nie (baie reëls tel slegs die eerste ure). Dit is net 'n waarskuwing, behalwe in die VHF-kategorieë van 6 uur (hieronder): jy kan aanhou aanteken en die ekstra QSO's bly in die logboek en in die telling (ook in die Sweepstakes, 24 uur uit 30): die log checker besluit.

**VHF-kategorieë van 6 uur** (Trofeo ARI 59 en 60, Marconi 59, IARU 6H en dergelikes). Die telling begin by die eerste QSO en word nie gekies nie: die eerste pouse wat lank genoeg is, geld, gemeet van een QSO tot die volgende. Hier bly QSO's wat ná die 6 uur gemaak is in die logboek, maar tel 0 punte. In die Marconi is die 6 uur aaneenlopend, pouses ingesluit. Waar die ure band vir band getel word (Trofeo ARI, Marconi, IARU 6H), tel die venster en die waarskuwings ook elke band afsonderlik: die venster wys die band in gebruik, of dié van die laaste QSO, en skryf watter een. In die reëlkontrole staan die band voor die reël, bv. «2 m: …».

**Classic-telling.** As die kategorie die CLASSIC-overlay het (CQ WW, CQ WPX), verskyn onder die telling «Classic (prime 24 h di attività)» (Classic (eerste 24 h aktiwiteit)) met die telling van net die eerste 24 uur aktiwiteit, getel soos hierbo met pouses van minstens 60 minute: die reëls sê dat as die logboek meer het, net die eerste 24 tel. As jy dit oorskry het, sê die ry vanaf watter tyd die QSO's nie vir die Classic tel nie; die gewone telling bly dié van die hele logboek. Dieselfde ry is in die opsomming en in die reëlkontrole.

**FT4 Field Day, 12-uur-kategorieë.** Kies 12-HOURS onder «Tyd»: die program tel self die 12 UTC-klokure met die meeste punte, ook as hulle nie opeenvolgend is nie; langs die telling staan byvoorbeeld «(12/20 h)».

**Verklaarde pouses.** «Inizio pausa» (Begin pouse) en «Fine pausa» (Einde pouse) merk die pouse wat jy nou neem; «Aggiungi pausa…» (Voeg pouse by…) skryf een met die hand in (`gg/mm hh:mm - gg/mm hh:mm`, of net `hh:mm - hh:mm`, met 'n nota ná die kommapunt). Die program sê of dit geldig is, te kort is of 'n QSO daarin het. Dit is altyd die minute sonder QSO's in die logboek wat tel: om die pouse te verklaar dien om dit te volg. Die begin van die kompetisie word uit die reëls en die eerste QSO afgelei; met «Cambia inizio…» (Verander begin…) kies jy dit self. In kompetisies in rondtes of op verskeie aande geld 'n begin wat met die hand ingevul is net vir sy eie rondte, dié van daardie dag met die naaste tyd: die ander bande en die ander aande hou hulle eie tye. **Toets-QSO's.** Op die begintyd, as die logboek min QSO's (hoogstens 30) uit die drie uur vantevore bevat, vra die program of jy hulle wil argiveer en weer by 001 wil begin; 'n volledige kopie van die logboek bly in die loglêergids, in 'n lêer `.prova-….yalog`. Die venster neem nie die fokus nie, dus kan jy aanhou tik. As die reëls nie die tyd aandui nie, verskyn die vraag eers nadat jy dit met «Cambia inizio…» gekies het.

**Huidige pouse.** In kompetisies met 'n perk op die ure verskyn ná 10 minute sonder QSO's langs die horlosie byvoorbeeld «Pausa 0:42, valida alle 04:01» (Pouse 0:42, geldig om 04:01); wanneer dit geld, word dit «già valida» (reeds geldig). As jy in die laaste 20 minute voordat dit geldig word weer begin, en jy daardie pouse nodig het, waarsku die program en word die opdrag nie uitgevoer nie: herhaal dit om voort te gaan, Esc om in die pouse te bly. As jy reeds roep, vra dit niks nie.

**Tye op die band.** As jou kategorie die 10-minuut-reël of 'n maksimum aantal wisselings per uur het, lees jy langs die horlosie «20 m: libero alle 14:13» (20 m: vry om 14:13) en «cambi 9/10» (wisselings 9/10): dit geld ook vir enkeloperateurs (byvoorbeeld in die EUHFC, waar die moduswisseling ook tel). In oranje is jy op die perk, in rooi is 'n QSO nou teen die reëls; as jy te vroeg skuif, sê 'n waarskuwing hoekom. Met net een rekenaar word die uitsending nie geblokkeer nie; met verskeie posisies in die netwerk wel, behalwe die mikrofoon (hoofstuk 12, **TX VIETATO** (TX VERBODE)).

Die twee tellings en hulle waarskuwings word in die venster van die aktiwiteitsure (Ctrl+O) afgeskakel.

**CQ Bande Basse Italia, 160 m.** Die reëls laat hoogstens 10 minute vanaf die eerste QSO op 160 toe, dan 10 minute pouse; ’n QSO op ’n ander band sluit die sessie. Langs die horlosie is die aftelling («160 m: tot 18:42» of «160 m: pouse tot 18:53»), met ’n waarskuwing 2 minute voor die einde. ’n QSO tydens die pouse kan aangeteken word, maar die program waarsku; dit sê dit ook as jy na 160 m oorgaan voordat die pouse verby is. Die ontvangde MDXC-nommer word in die derde veld geskryf: dit is 10 punte werd (20 vir IQ en IY).

Wanneer 30 en 10 minute aktiwiteit oorbly, en wanneer hulle op is, verskyn 'n waarskuwing in die onderste balk (dit word in dieselfde venster afgeskakel).

**Rekenaar wakker.** Tydens die kompetisie, met die logboek oop, gaan die rekenaar nie slaap nie en bly die skerm aan; ná die einde van die kompetisie, of wanneer die program toegemaak word, is alles weer soos voorheen. By verstek is dit aan en dit word in hierdie venster afgeskakel. Op Linux is `systemd-inhibit` nodig, op Mac `caffeinate`, wat gewoonlik reeds daar is; op Linux en Mac is dit nog nie getoets nie.

**Horlosie.** By die begin en daarna elke uur vra die program die tyd aan 'n NTP-bediener (pool.ntp.org, dan time.google.com) en waarsku as die rekenaar se horlosie meer as 2 sekondes verkeerd is, en sê met hoeveel: sinchroniseer die tyd in die bedryfstelsel, verkieslik voor die kompetisie, want die QSO-tye kom van die rekenaar. Die rekenaar se tyd word nie verander nie. Die kontrole word in die venster van die aktiwiteitsure afgeskakel, of dadelik herhaal; as daar geen netwerk is nie of UDP-poort 123 toe is, sê die program dit een keer: vergelyk die tyd met die hand.

### Reëlkontrole en QSO's om na te gaan

**File › Verifica del regolamento** (Lêer › Reëlkontrole) kontroleer die logboek voor die insending: kategorie, krag wat in die uitruil gestuur is bo die maksimum van die kategorie (ARRL DX van buite W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Gestuurde krag 1000 W, kategorie LOW (maks. 100 W))), QSO's wat nie toegelaat word nie of buite die segment, bedryfsure en pouses, Classic-telling indien verklaar, 10-minuut-reël en bandwisselings (per sender getel, en ook per modus waar die reëls dit sê), volgnommers wat nie styg nie, waarheen en wanneer die logboek gestuur moet word. Daaronder is die lys van **QSO da rivedere** (QSO's om na te gaan), een per ry met die rede:

- roepsein wat nie in MASTER.SCP is nie (vir /P, /MM en soortgelyke tel ook die tuisroepsein): «unico, non in MASTER.SCP» (uniek, nie in MASTER.SCP nie) as jy dit net een keer gewerk het, anders hoeveel keer;
- sonder gelaaide MASTER.SCP, alle unieke roepseine;
- CQ- of ITU-sone anders as die verwagte: uit die call history, of uit cty.dat in lande met net een sone (vir die VSA, Kanada, Asiatiese Rusland, Australië, Brasilië en die ander lande met meer sones net uit die call history). Die /MM-stasies van die CQ WW word nie vergelyk nie.
- VHF-kompetisies (nie dié via die Maan nie): afstand bo die geloofwaardige maksimum vir die band en die modus, «spesso un locatore copiato male» (dikwels 'n verkeerd afgeskryfde lokator). Maksimums in foon en CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 en 9 cm 1000, 6 en 3 cm 900, 24 GHz 600, millimetergolwe 400–200; met FT8/FT4 en meteor scatter (MSK144, JT6M, FSK441) 'n bietjie meer (2 m: 2500 en 2400 km). 6 m (Es, F2) word nie gekontroleer nie.
- ARRL 160 m: ARRL/RAC-afdeling wat nie met die gebied van die roepsein klop nie (bv. W1ABC wat STX stuur; KH6 = PAC, KL7 = AK, KP4 = PR of VI, VE3 = ONE/ONN/ONS/GH). Tydens die QSO verskyn dieselfde waarskuwing onder die velde («— accettata come scritta» (aanvaar soos geskryf)) en die QSO word aangeteken soos dit is: in die VSA mag jy buite jou eie gebied werk, die draagbare «W1ABC/5» tel vir gebied 5.
- waarde buite die lys aanvaar (bv. «sezione QQQ non in elenco» (afdeling QQQ nie in die lys nie), of 'n powiat van die SP DX RTTY wat nie in die amptelike lys is nie);
- QSO gelog met CAT weg: «controlla banda e frequenza» (kontroleer band en frekwensie);
- QSO wat in multi-operateur gemaak is terwyl die reël uitsending verbied het: «controlla i cambi di banda» (kontroleer die bandwisselings) (hoofstuk 12);
- modus wat nie in die kompetisie voorsien is nie: 0 punte;
- band, of modus op daardie band, wat die reëls nie toelaat nie;
- QSO's wat voltooi moet word, met wat ontbreek, en QSO's wat ná die einde van die kompetisie gemaak is;
- lokator nie bevestig nie, en lokator wat nie met die land klop nie;
- onmoontlike rapport en onvolledige roepsein;
- onbekende land, en dieselfde stasie met en sonder /P, /QRP, /M of /A gewerk;
- sone, provinsie, seksie, eiland of lokator wat verskil van wat dieselfde stasie in die ander QSO's gestuur het: «Sone 04, in die ander QSO's 05»;
- 'n roepsein wat net een keer gewerk is en byna dieselfde is as een wat meer kere gewerk is: «lyk soos K5ZD, 3 keer gewerk».

**ARRL 10 m, gemengde uitruil.** W/VE en XE (ook KH6 en KL7) stuur staat of provinsie, DX-stasies 'n volgnommer. As 'n DX-stasie 'n afkorting stuur of 'n W/VE/XE 'n getal, word die QSO aangeteken soos geskryf, met 'n waarskuwing onder die velde («… — accettato come scritto» (… — aanvaar soos geskryf)) wat nie blokkeer nie; die reëlkontrole sê hoeveel daar is. Die QSO is sy punte werd; 'n getal in plaas van die staat gee geen vermenigvuldiger nie, terwyl die vermenigvuldiger vir 'n DX-stasie in elk geval uit die roepsein kom.

**QTC's van die WAE.** Die reëlkontrole en die Cabrillo-kontroles sê ook of 'n QTC wat jy gestuur het, verskil van die QSO soos dit nou in die logboek is («mandato «0648 DL1ABC 12», nel log adesso «0648 DL1ABD 12»» (gestuur «0648 DL1ABC 12», nou in die logboek «0648 DL1ABD 12»)), of as daardie QSO nie meer daar is nie. In die lêer bly die QTC soos dit werklik gestuur is.

**Dubbelklik** op 'n ry maak **Modifica QSO** (Wysig QSO) oop; ná OK word die lys bygewerk. Korrekte roepseine bly soos hulle is: die lys dien om hulle weer na te gaan, dit verwyder niks.

In die WAE volg die lys van **QTC da rivedere** (QTC's om na te gaan), een ry per reeks: tyd buite die kompetisietydperk; roepsein van 'n ontvangde ry wat nie in MASTER.SCP is nie (indien gelaai); onvolledige reeks (minder rye as verklaar in «n/m») of ry sonder tyd, roepsein of nommer; nommering van jou eie reekse oorgeslaan, herhaal of agteruit, en reeks van dieselfde stasie twee keer ontvang; meer as 10 QTC's met dieselfde stasie; QSO aan die stasie self gerapporteer; QTC in die rigting wat nie toegelaat word nie (EU-EU, of DX-DX in CW/SSB).

## 6. Makro's F1–F12

Die sleutels F1–F12 (of die knoppies regs van die invoerreël) stuur die makro van die huidige modus: CW, RTTY (ook PSK en die ander digitale modusse) of die stemboodskap in SSB, FM en AM. Op die knoppie verskyn die makro se etiket.

**Regsklik op 'n knoppie**: 'n venstertjie maak oop met die boodskap van daardie sleutel, in die modus en die stel in gebruik; **Tutte le macro…** (Al die makro's…) maak die volledige venster oop.

**Ander boodskappe in S&P.** Elke sleutel kan sy eie boodskap vir S&P hê, in CW, RTTY en foon. Dit is opsioneel: as dit leeg is, geld in S&P dié van RUN, en by verstek is almal leeg. Om dit te skryf, skakel oor na S&P en regsklik op die knoppie: **Messaggio di RUN…** (RUN-boodskap…) maak dié van RUN oop, **Togli la versione S&P** (Verwyder die S&P-weergawe) keer terug na die gemeenskaplike boodskap. Knoppies met 'n S&P-boodskap is *kursief*. As F1 in S&P 'n boodskap sonder «CQ» het (byvoorbeeld `QRL?`), skakel dit nie oor na RUN nie. Die QTC-boodskappe is net een stel.

### Verstek-makro's

| Sleutel | CW | RTTY | SSB (etiket) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Uitruiling) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (My roepsein) |
| F5 | `!` | `!` | Suo call (Sy roepsein) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** is 'n boodskap sonder sleutel: ESM stuur dit wanneer net die lokator ontbreek. In CW en RTTY skryf jy dit in **Controlla i messaggi** (Kontroleer die boodskappe) (hieronder) of in die boodskapvenster, reël **ESM: manca il locatore** (ESM: lokator ontbreek); in foon is dit 'n WAV-lêer, wat jy daar kies.

### Kontroleer die boodskappe

Elke keer dat jy 'n nuwe kompetisie begin, maak ná die basiese data **Controlla i messaggi** (Kontroleer die boodskappe) oop. Daar is 'n oortjie vir elke modus van die kompetisie: links hoe elke boodskap geskryf is, regs hoe dit in die lug sal gaan, met 'n voorbeeldroepsein. Hier word niks uitgesaai nie.

- Die probleme is met ⚠ gemerk: CQ leeg of sonder jou roepsein, uitruiling leeg of afwesig, 'n opdrag tussen krulhakies wat nie herken word nie, 'n WAV-lêer wat nie meer daar is nie.
- In CW en RTTY stel jy die teks daar reg; in foon laat **▶** jou die lêer hoor, sonder PTT.
- In kompetisies met lokator is die laaste reël, **ESM**, die boodskap «LOC?».
- **Vanno bene, comincia** (Hulle is reg, begin) (ook Enter) stoor; **Tutte le macro…** (Al die makro's…) maak die volledige venster oop; **Chiudi senza cambiare** (Maak toe sonder om te verander) laat alles soos dit was.

### Veranderlikes

| Veranderlike | Word |
|---|---|
| `*` of `{MYCALL}` | jou roepsein |
| `!` of `{CALL}` | die roepsein in die veld |
| `#` of `{NR}` | die volgnommer wat gestuur moet word (3 syfers) |
| `{EXCH}` | die uitruiling wat volgens die kompetisie gestuur moet word; die rapport is dié van die veld **RST tx** |
| `{LOC}` | jou lokator |
| `{WIPE}` | saai nie uit nie: maak die invoerreël skoon |
| `{SPOT}` | saai nie uit nie: stuur 'n spot van die roepsein in die veld op die huidige frekwensie na die cluster |
| `{LOG}` | log die QSO ná die boodskap, in CW, RTTY en spraak. Met 'n onvolledige uitruiling saai dit nie uit nie en waarsku; met 'n leë roepseinveld stuur dit net die boodskap |
| `<` en `>` (net CW) | spoed +2 of −2 WPM vanaf daardie punt; aan die einde van die boodskap keer dit terug na dié wat met PgUp / PgDn gekies is, ook as jy dit intussen verander het |
| `{CR}` (net RTTY) | nuwe reël op daardie punt |

In CW word 599 altyd 5NN; in die volgnommer word nulle en neges verkort volgens **Numeri tagliati in CW** (Verkorte syfers in CW, hoofstuk 15). Sones en die ander velde bly altyd in syfers: in die CQ WW word «5NN 15» gestuur, selfs wanneer die volgnommer van die QSO dieselfde getal as die sone is. In die ARRL DX van buite W/VE word die krag presies gestuur soos jy dit in *Potenza (W)* (Krag (W)) van die stasiedata skryf («5NN 100», «5NN 1000»): geen outomatiese 1K of KW en geen verkorte getalle nie; as jy «KW» of «1TT» verkies, skryf dit in die makro's.

Die standaardmakro's het nie `{LOG}` nie: om dit te gebruik, skryf dit aan die einde van die groetboodskap, byvoorbeeld F3 = `TU * {LOG}`. Met ESM aan word die QSO in elk geval net een keer gelog.

### Outomatiese nuwe reël in RTTY

In die RTTY-afdeling van die makrovenster is **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Outomatiese nuwe reël — Nuwe reël voor en ná elke RTTY-makro (aanbeveel)), by verstek aan. Elke makro begin op 'n nuwe reël en eindig met 'n reëlbreuk, soos in MMTTY en in kompetisieprogramme: wie ontvang, sien elke oorgang op 'n eie reël. Afgeskakel word net die teks gestuur, gevolg deur 'n spasie.

### Makro's van N1MM invoer

**File › Importa › Macro N1MM (.mc)…** (Lêer › Voer in › N1MM-makro's (.mc)…) lees een of meer `.mc`-lêers. Die sleutels F1–F12 van die twee afdelings, RUN en S&P, word gebruik; S&P-sleutels wat dieselfde as dié van RUN is, word nie gekopieer nie. Die groep word so bepaal: lêer met WAV of met «SSB» in die naam → stemboodskappe; «Digi» of «RTTY» in die naam, of `{TX}` in die teks → RTTY; anders CW. Die veranderlikes van N1MM word omgeskakel (`{SENTRST}` → 599, `#` → `{NR}`); dié wat YA-CONTEST nie ken nie, word verwyder.

## 7. CW

### Uitsending

Die keyer word gekies in **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Instellings › Radio, keyer en klank › CW-sleuteling):

| Keuse | Hoe dit uitsaai |
|---|---|
| none | geen keyer |
| winkeyer | WinKeyer op die gekose poort; spoed, gewig en PTT-tye (van die band in gebruik) kom van YA-CONTEST |
| dtr / rts | DTR- of RTS-lyn van 'n seriële poort (ook dieselfde as dié van die CAT, met die interne brug) |
| audio | CW-toon na die klankinset van die radio, wat in USB/AM/FM bly; boodskappe wat ná mekaar gedruk word, kom in die tou |
| cat | die CW word deur die radio via CAT gegenereer, as Hamlib dit toelaat |

Met DTR/RTS word geen aparte PTT gebruik as die PTT dieselfde lyn as die keyer gebruik nie.

**Spoed.** PgUp / PgDn: ±2 WPM, dadelik ook op die keyer (van 10 tot 60 WPM). Die spoed bly gestoor. In die makro's verander `<` en `>` dit vir 'n stuk; as jy PgUp of PgDn tydens daardie stuk druk, bly die verskil.

**CW via CAT.** Die spoed van YA-CONTEST gaan ook na die radio se keyer, as dit die opdrag aanvaar; anders bly die spoed wat op die radio gestel is. **Yaesu**-radio's (bv. FTDX10, FT-891) stuur net heel woorde: wat jy op die CW-sleutelbord tik, gaan uit by die spasie of ná 'n kort pouse, en elke woord wag vir die einde van die vorige een. Icom, Kenwood en Elecraft aanvaar ook een letter op 'n slag. **CW-sleutelbord via CAT** (Instellings › Radio, keyer en klank) bied die keuse: outomaties, letter vir letter, in heel woorde. As iets nie werk nie, skakel **Gedetailleerde log** aan: die lêer `dettaglio.log` in die lêergids diagnosi sê wat uitgegaan het, wanneer en met watter fout.

**Gewig.** **Peso del CW** (CW-gewig): 50 = normaal (streep = 3 kolletjies), hoër = swaarder tekens, van 25 tot 75. Geld vir DTR/RTS, WinKeyer en audio.

**Esc** stop die uitsending dadelik, waar die fokus ook al is.

Die uitgesaaide teks verskyn in rooi in die paneel **Testo ricevuto** (Ontvangde teks), op 'n nuwe reël, **karakter vir karakter terwyl dit uitgaan** (met WinKeyer en met die keyer op DTR/RTS; met CW via CAT alles aan die begin), wanneer die paneel sigbaar is (CW met die dekodeerder aan). As jy met **Esc** onderbreek, sien jy tot waar dit gekom het.

### CW-sleutelbord (Ctrl+K of Alt+K)

Net in CW. **Ctrl+K** of **Alt+K** maak die venstertjie **Tastiera CW** (CW-sleutelbord) oop:

- met die oopmaak word die PTT aangeskakel (ná die kontrole van multi-operateur en versterker);
- elke karakter wat jy tik, gaan dadelik uit (met CW via CAT op Yaesu-radio's elke woord); uitvee roep nie terug wat reeds uitgesaai is nie;
- **Enter**, of weer **Ctrl+K** / **Alt+K**, maak die venstertjie toe ná die laaste karakter in die tou en laat die PTT los;
- **Esc** stop die uitsending dadelik en maak toe, ook terwyl daar vir die laaste woord gewag word;
- die gestuurde teks verskyn in rooi in die Testo ricevuto terwyl dit uitgaan.

In RTTY bring **Ctrl+K** / **Alt+K** eerder die wyser na die paneel vir vrye teks (sien die hoofstuk oor RTTY).

'n Gekonfigureerde CW-keyer is nodig; in 'n ander modus sê die program «Tastiera CW: passa prima in CW» (CW-sleutelbord: skakel eers oor na CW).

### Ontvangs: dekodeerder en waterval

Met **Decodificatore CW** (CW-dekodeerder) aan (verstek) wys die paneel **Testo ricevuto** in CW-modus die teks wat uit die klankinset van die radio gedekodeer is, met die **horisontale waterval** daarbo. Die dekodeerder kom van CWKey van IZ0JNY.

- Die dekodeerder sluit aan op die sein binne die CW-filter wat van die radio gelees word (as die radio dit nie deurgee nie, dié wat in **Filtro CW della radio** (CW-filter van die radio) ingevul is, verstek 500 Hz) rondom die **Pitch CW** (CW-toonhoogte, verstek 600 Hz) en volg dit.
- **DeepCW** (neurale netwerk van e04, oorgedra deur IZ0JNY) neem swak seine en seine met QSB baie beter op, met sowat 2 sekondes vertraging op die teks; spoed en aansluiting bly van die klassieke dekodeerder. Dit is nie in die pakket vir Windows 7 nie.
- Die statusreël van die paneel wys spoed (met «~» solank dit nie aangesluit is nie), gedekodeerde frekwensie, toonhoogte, SNR en of DeepCW aktief is.

**Die CW-waterval.** Die tyd loop van links na regs (die hede regs), die frekwensie is vertikaal. Die strook van die gedekodeerde sein is uitgelig en daaronder verskyn die gedekodeerde letters, in lyn met die tekens.

| Muis | Effek |
|---|---|
| klik op 'n spoor | met die radio gekoppel skuif die radio na die sein, wat op die toonhoogte (pitch) val (zero beat); sonder radio skuif die dekodeerder na daardie frekwensie |
| regsklik op 'n spoor | split: die sendfrekwensie gaan na die geklikte sein, ontvangs bly waar dit is; regsklik op die pitch-lyn = split af |
| rolwiel | sigbare sekondes (van 3 tot 20): minder sekondes = loop vinniger en die tekens is breër |
| Ctrl + rolwiel | intensiteit |
| Shift + rolwiel | wit van sterk seine: by 0 stop die skaal by groen |

Die aftrekkieslys in die titel van die paneel kies die sigbare sekondes: 3, 5, 8, 10, 15, 20 s (verstek 10); die keuse bly behoue.

Die gedekodeerde teks wys nie tye nie; met UTC-tye gaan dit na die lêer `log/decodifica_AAAAMMGG.txt`.

**Roepseine uit die dekodeerder.** Die program lees die gedekodeerde teks en haal die roepsein daaruit, selfs wanneer dit «deurmekaar» aankom, soos met regte seine gebeur: in «CQCQW3RJ W3R J W3RJ» haal dit die CQ wat voor vasgeplak is af, voeg die gebreekte stukke weer saam («W3R J» → W3RJ) en hou die vorm wat die meeste herhaal is. 'n Roepsein tel as dit twee keer aangekom het of ná CQ, TEST, DE of QRZ; die MASTER.SCP, die call history en die logboek bevestig dit ('n roepsein wat die databasisse nie ken nie, moet sowel herhaal wees as ná CQ kom). Wanneer dit herken word, word die roepsein **groen** in die ontvangde teks ('n klik op «CQCQW3RJ» sit W3RJ in die veld), onder die veld en bo-aan die check partial verskyn **«Dal decodificatore: W3RJ (CQ)»** (Uit die dekodeerder) (klik = in die veld) en in die band map ontstaan 'n **SKM**-spot op sy frekwensie. In **S&P**, as die roepseinveld leeg is, gaan die roepsein vanself daarheen (blokkie **Nominativo dal decodificatore** (Roepsein uit die dekodeerder), by verstek aan; nooit vir 'n duplikaat nie); in **RUN** word die veld nie aangeraak nie: een klik is genoeg. Ná 'n QSY van meer as 150 Hz begin dit van voor af.

**Klank-skimmer (deurlaatband van die ontvanger).** Met die blokkie aan (verstek) gaan dieselfde klank van die radio ook na 'n skimmer wat **al die CW binne die filter gelyktydig** dekodeer (van 200 tot 3200 Hz toon, tot 8 seine, die sterkstes eerste, selfs net 70 Hz uitmekaar), nie net dié op die pitch nie. Roepseine wat **CQ of TEST** roep (bv. «CQ IZ0JNY», «TEST IZ0JNY») of wat herhaal word, gaan in die band map as **SKM**-spots (ligblou ruit, «SKM nn wpm»), op die ware frekwensie: dial + (toon − pitch), omgekeer in CW-R. Op HF gaan wie 'n ander stasie antwoord nie daarin nie; dit word verander in **Filtri › Skimmer: anche chi è in QSO** (Filters › Skimmer: ook wie in QSO is) (hoofstuk 11). Om meer te sien help 'n breë filter (2,4–3 kHz): die verstekfilter in CW is 600 Hz, en jy maak dit breër met Ctrl+Shift+F of in die instellings (hoofstuk 10); terwyl daar uitgesaai word luister die skimmer nie en by elke QSY begin dit oor. Die statusreël van die paneel sê hoeveel kanale oop is en hoeveel spots dit gegee het. Dit hanteer skoon seine goed vanaf ongeveer 5 dB bo die ruis in 500 Hz (ongeveer 10 dB in sy kanaal van 31 Hz), selfs teen 38 WPM; met QRM, sterk QSB of onreëlmatige handsleuteling kan dit karakters verloor of verkeerd kry, daarom tel net wat herhaal word of ná CQ/TEST kom.

**Dekodering gelei deur MASTER.SCP en call history.** Met die merkblokkie wat by verstek aan is (Impostazioni › Radio, keyer e audio (Instellings › Radio, keyer en klank), geld vir CW en RTTY) word die roepseine van die dekodeerder en van die skimmers vergelyk met dié wat jy verwag om te hoor: MASTER.SCP/Master.dta, call history, roepseine reeds in die logboek en dié in die band map (laasgenoemde twee weeg swaarder). Die vergelyking hou rekening met die tipiese foute van die modus: in CW punte en strepe omgeruil, verlore of ekstra (E↔T, S↔H, H↔5), 'n vals E of T voor of agter, 'n karakter gesplits of twee saamgesmelt (W → AT), 'n onherkende karakter «*»; in RTTY die verlore letters/syfers-omskakeling (DLQABC → DL1ABC) en verkeerde bisse van die kode; in albei woorde wat deur die verlore spasie aanmekaar geplak is («DL1ABCTEST»). Meer kopieë van dieselfde roepsein met verskillende foute word bymekaargetel. Die reëls: 'n gelese roepsein wat reeds in 'n lys is, **word nie verander nie** tensy die bewyse baie sterker is; een met die regte vorm wat in geen lys is nie ('n **nuwe stasie**) bly soos dit is, met die **«?»**, en word net reggestel as die kandidaat reeds in die logboek of in die band map is; 'n teks wat nie 'n roepsein is nie («TDL1ABC», «W*WP») word net reggestel as die kandidaat duidelik die waarskynlikste is. Die **ontvangde teks word nooit herskryf nie**: in die paneel bly die gedekodeerde; die voorstel «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» (Uit die dekodeerder: DL1ABC (CQ · gelees TDL1ABC)) wys die gelese teks daarlangs; 'n **onsekere** roepsein verskyn met die **«?»** en dowwer, en in S&P gaan dit net self in die veld as dit verskeie kere dieselfde sonder regstellings aangekom het (nuwe stasie), nooit as dit 'n onsekere regstelling is nie; in die band map is 'n onsekere SKM-spot in kursief met «?» en «forse …» (miskien …, die waarskynlikste alternatief), 'n reggestelde dra «letto …» (gelees …) in die kommentaar. In RTTY word die roepseine wat ná CQ/TEST/DE/QRZ geroep of herhaal word (ook binne die { }-woorde van Repeat Match) uitgelig en soos in CW voorgestel, maar die veld word nie self gevul nie. In kompetisies wat databasisse verbied (bv. WRTC) word net die roepseine van die logboek gebruik. Metings op die toetsbank (`YaBench calls`, sintetiese klank met regte roepseine uit MASTER.SCP, een uit vyf uit die lys verwyder as nuwe stasie): korrekte roepseine in CW van 52 tot 55 % (58 % met die band map), in RTTY met DeepRTTY van 66 tot 68 % (73 % met die band map; by −12 dB van 24 tot 34 %, 48 % met die band map), geen korrekte roepsein in 'n verkeerde verander nie en geen nuwe stasie bederf nie; besonderhede in tools/bench/README.md.

## 8. RTTY

### Uitsending

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Instellings › Radio, keyer en klank › RTTY-uitsending):

| Keuse | Hoe dit uitsaai |
|---|---|
| afsk | klanktone (mark en space) na die radio, van die klankkaart, die LAN-klank of TCI |
| fsk-dtr | FSK op die DTR-lyn van 'n seriële poort |
| fsk-rts | FSK op die RTS-lyn |
| fsk-uart | FSK van 'n seriële poort teen 45,45 baud |

**Tono mark** (Mark-toon, verstek 2125 Hz; vir ouer radio's kan 1275 gebruik word) en **Shift** (verstek 170 Hz) geld vir AFSK-uitsending en vir ontvangs. Jy kan hulle ook in die RTTY-kolom verander (hier onder, «Ontvangs»). Hamlib gee nie die radio se mark-toon nie: in FSK vul jy hier dieselfde waarde in as in die radio se kieslys.

**FSK op DTR/RTS en gedeelde poort.** Die FSK-poort is die een wat in **Porta FSK** (FSK-poort) gekies is; as dit leeg is, dié van die PTT via lyn, anders dié van die CW op DTR/RTS (bv. 'n koppelvlak op COM2), anders dié van die CAT. So kan FSK, CW en PTT op dieselfde poort wees. As FSK gekies is maar die lyn of die poort nie beskikbaar is nie, **saai die program nie uit nie** en sê dit: met die radio in RTTY sou die AFSK-klank net die mark gee.

**Ritardo PTT → RTTY** (Vertraging PTT → RTTY, verstek 150 ms): voor die eerste karakter. In AFSK word die mark-toon uitgesaai, in FSK bly die PTT aan op die mark; wie ontvang, sluit aan en verloor nie die eerste letters nie. Op 'n band met die voorversterker op die mas sak die vertraging nie onder die gekose minimum nie (hoofstuk 10). In FSK saai die radio uit sodra die PTT sluit: daar is 'n sequencer nodig.

Die uitgesaaide teks verskyn in rooi in die paneel **Testo ricevuto** (Ontvangde teks), op 'n nuwe reël, **terwyl dit uitgaan**: in FSK karakter vir karakter soos die keyer dit stuur, in AFSK volgens die tydsberekening van die uitsending (PTT-vertragings, mark-toon, sowat 165 ms per karakter teen 45,45 baud). 'n AFSK-boodskap wat gedruk word terwyl 'n ander een in die lug is, wag sy beurt af. Met **Esc** stop alles, ook die boodskappe wat wag, en die eggo stop waar die uitsending gestop het. In die lêer `decodifica_AAAAMMGG.txt` is dit gemerk met `[TX]`.

### Vrye RTTY-teks

Onder die ontvangde teks is daar, net in RTTY, 'n paneel van 2–3 reëls om vrye teks te tik, soos die uitsaaivenster van MMTTY (net een op klein skerms):

| Sleutel | Wat dit doen |
|---|---|
| Enter, of die rooi knoppie **TX** in die paneel | saai die getikte teks uit (met 'n reëlbreuk voor en ná, as die merkblokkie by die RTTY-makro's aan is) en maak die paneel leeg |
| Shift+Enter | nuwe reël binne die paneel, sonder om uit te saai |
| Esc | maak die paneel leeg |
| Ctrl+K, Alt+K | bring in RTTY die wyser na die paneel |

**Stuur terwyl ek tik** (opsioneel, makrovenster, RTTY-afdeling): die PTT sluit by die eerste karakter en die letters gaan dadelik uit, sonder om vir Enter te wag. **Enter** (of **TX**) sluit af ná die laaste letter, **Esc** stop alles; ná 20 sekondes sonder tik eindig die uitsending vanself. Uitvee roep nie terug wat reeds uitgesaai is nie. In FSK gaan daar, wanneer jy nie tik nie, ruskarakters uit wat die ontvanger gesluit hou; in AFSK gaan die teks in groepe uit en is daar geen toon in die pouses nie.

### Ontvangs

In RTTY wys die paneel **Testo ricevuto** (Ontvangde teks) links die teks van die IonoTTY-enjin van OK2ZAW en regs 'n **kolom** met die spektrum en die **vertikale waterval**, die **instemkruis**, die RTTY-instellings en die kontroles vir die **instemming van die radio** (onder die kruis, of langsaan as die paneel laag is). Die statusreël is in die titel.

| Kontrole | Wat dit doen |
|---|---|
| statusreël | shift, middel van die toonpaar (met die AFC-afwyking), SNR, aangesluit / soek, omgekeer, toon uitgesluit |
| decoder: C (DeepRTTY) / A / B | watter dekodeerder gewys word; die keuse bly van een begin tot die volgende behoue (verstek C) |
| AFC | die dekodeerder volg die middel van die toonpaar binne ±60 Hz (af: ±20 Hz). By verstek aan |
| ATC | maak die twee tone gelyk: selektiewe fading ('n toon wat wegval) laat nie karakters verlore gaan nie. By verstek aan |
| { } | Repeat Match aan of af. By verstek aan |
| mark / shift | tone in Hz: tik dit in en bevestig met Enter, of gebruik die pyltjies op/af en die rolwiel (±5 Hz). Die dekodeerder, waterval, kruis en radio se filter volg hulle |
| filter (bv. 250 Hz) | breedte wat van die radio gelees word; klik = smal / breed |
| Altre… (Ander…) | maak Impostazioni › Radio, keyer e audio (Instellings › Radio, keyer en klank) oop |

AFC, ATC, { }, mark en shift geld dadelik en bly gestoor.

**Instemkruis.** Soos die XY scope van MMTTY: die mark teken 'n horisontale ellips (M), die space 'n vertikale een (S). As jy reg ingestem is, is die twee ellipse reguit en vorm hulle 'n kruis; as hulle skuins trek en korter word, is die sein nie reg ingestem nie; as een verdwyn, is die shift anders of ontbreek daardie toon. Die kruis gebruik die ingestelde tone, nie dié wat die AFC volg nie, sodat jy kan sien hoeveel dit nog uit is.

**Instemming van die radio.** Vir wie die radio op afstand gebruik en nie die instemknop byderhand het nie: **−** en **+** skuif die radio met 1 kHz, 100 Hz of 10 Hz (hou in om aan te hou skuif), die muiswiel oor die paneel met 10 Hz (met Shift 100 Hz); die RIT-reël skuif net die ontvangs met 10 Hz en 'n klik op «RIT» stel dit terug op nul. **Centra** (Sentreer) skuif die radio totdat die RTTY-sein wat gevolg word op die ingestelde tone val. In alle modusse werk die muiswiel ook op die frekwensie boaan: die syfer onder die muis verander. Tydens uitsending skuif die radio nie. As die paneel te klein is, verskyn die knoppies nie en bly net die muiswiel op die frekwensie oor.

### Die drie dekodeerders

| Dekodeerder | Wat dit is |
|---|---|
| A | IonoTTY-dekodeerder met die **raised cosine**-toonfilter (−6 dB = baud), soos 2Tone |
| B | IonoTTY-dekodeerder met die bewegende som, ATC en Bayesiaanse tydsberekening; hanteer flutter en fading beter |
| C | **DeepRTTY**, neurale netwerk van e04: verreweg die beste teen 45,45 Bd en 170 Hz |

Dekodeerder C werk net teen 45,45 Bd met 'n shift van 170 Hz. As dit nie loop nie (ander shift) of as 'n toon uitgesluit is, word A gewys wanneer C gekies is. As daar 'n MASTER.SCP is, gebruik dekodeerder C dit om roepseine reg te stel. Op rekenaars sonder AVX2 en met 1–2 verwerkers werk dekodeerder C in ligte modus (teks sowat 4 s vertraag).

Metings op die toetsbank (Desember 2026, karakterfoute): met wit geraas maak C geen foute tot −6 dB nie en 2 % foute by −9 dB, terwyl A en B 4–14 % verloor selfs met 'n sterk sein. Die enigste geval waar A beter as C vaar, is 'n CW-sein 60 Hz langs die sein. Die raised cosine verlaag die gemiddelde fout van A van 16,1 na 15,4 %; by B word dit slegter, daarom is dit net op A.

### Die RTTY-waterval

Frekwensie horisontaal. Bo die spektrum (10 dB per verdeling), daaronder die waterval met die nuutste reël bo. Die oranje lyne is mark (heel) en space (gestippel), met 'n strook van ±0,8 baud; die groen driehoekies wys waar die AFC die sein werklik volg (wanneer dit aangesluit is en die SNR minstens 6 dB is). Onder die muis wys twee gestippelde lyne waar mark en space met die klik sal beland, en die frekwensie in Hz. Regs onder: AFC, SNR, REV as die sein omgekeer is, breedte.

**Breedte.** Met klankkaart of LAN-klank is die venster **600 Hz rondom die toonpaar** (rolwiel: 600, 500, 350 Hz): die radio het reeds gefiltreer, die RTTY-filters is smal. Die SDR dien vandag in RTTY net vir die skimmer (hoofstuk 10), nie vir hierdie waterval nie.

| Muis | Effek |
|---|---|
| klik halfpad tussen die twee spore | instem: mark en space skuif rondom die geklikte punt |
| klik op 'n toon (mark of space) | **sluit dit uit** (demping soos in 2Tone), nuttig met QRM op een toon: daar word op die ander gedekodeer |
| klik weer op die uitgeslote toon, of in die middel van die toonpaar | die toon word weer gebruik: weer op albei |
| regsklik | HAM-tone: terug na die mark en die shift van die instellings |
| rolwiel | breedte (op = smaller) |
| Ctrl + rolwiel | helderheid |
| Shift + rolwiel | kontras |

Breedte, helderheid en kontras bly gestoor. Die uitgeslote toon verskyn grys versluier met «✕» op die etiket; die demping geld vir dekodeerders A en B.

### Repeat Match

Idee van 2Tone (G3YYD). In 'n kompetisie word roepseine en uitruilings herhaal («IC8TEM IC8TEM», «599 123 123»). Wanneer 'n woord terugkom, word die kopieë gekombineer: met A en B **bis vir bis** (LLR van die bisse), met C **karakter vir karakter** (vertroue van die netwerk). Die gekombineerde woord verskyn **tussen { }**, in ligblou, aan die einde van die gewysde woord, as dit verskil van dié wat net voor dit ontvang is. Woorde van minstens 3 karakters tel, gesoek onder die laaste 12.

### Klikbare teks, syfers en letters

| Muis op die teks | Effek |
|---|---|
| klik op 'n woord | na die roepseinveld |
| Ctrl + klik op 'n roepsein | in die wag: ná die huidige QSO (sien hieronder) |
| Shift + klik | die hele uitruil van die ry (sien hieronder); as daar geen uitruil in die ry is nie, die woord na 'n uitruilveld |
| klik op 'n getal, op 'n lokator van 6 karakters, of op 'n woord wat net uit die letters Q…P bestaan; met die roepsein reeds geskryf, ook op 'n afkorting sonder syfers (KR, MA) | die hele uitruil van die ry, soos Shift + klik |
| sleep | kies; die klik gebruik die keuse |
| regsklik op 'n woord | letters ↔ syfers (bv. «TOO» → «599», «QPQ» → «101»); weer: terug soos ontvang |

Woorde wat met regsklik omgeskakel is, verskyn in oranje.

**Teks uitvee.** In CW maak **regsklik** op die Ontvangde teks, en in RTTY regsklik weg van die woorde, die kieslys **Vee die teks uit** oop.

**Wagtende roepseine.** Terwyl jy 'n stasie werk, plaas **Ctrl + klik** op 'n ander roepsein dit in die waglys; in RTTY is die reël bo die vrye teks. Hoe dit werk, staan in hoofstuk 5, «Wagtende roepseine (Alt+A)».

**Uitruil van die hele ry.** 'n Klik op die uitruil vul al die velde in een slag, en neem herhaalde waardes net een keer: «599 123 123» → 599 en 123; «599 KR KR» → 599 en KR; «599 05 MA 05 MA» → 599, 05 en MA. Roepseine, TU, DE, BK en die ander dienswoorde word oorgeslaan. As die herhalings nie ooreenstem nie («599 123 128»), gaan die waarskynlikste waarde in die veld (dié in die lys, dan die mees herhaalde, dan die naaste aan die volgnommer wat reeds van dieselfde stasie ontvang is) en onder die velde verskyn **«scambio incerto: Nr 123/128 — controlla»** (onsekere uitruil: Nr 123/128 — kontroleer), totdat jy die velde verander. Dit geld in alle RTTY-kompetisies en in die ander digitale modusse.

**Verlore syfers (FIGS verlore).** In RTTY kan 'n getal as letters aankom: die tien letters van die boonste ry (Q W E R T Y U I O P) is die syfers 1…0. 'n Waarde wat na 'n numeriese veld gestuur word (RST, volgnommer, sone…), word vanself omgeskakel, maar net as die resultaat vir daardie veld aanneemlik is (RST 5x9, CQ-sone 1–40…). In alfabetiese velde en in die roepsein verander niks nie. Die waarde gaan na die eerste leë uitruilveld (of met 599/59), en die RST word oorgeslaan.

### QTC in die WAE in RTTY

Met die QTC-sessie oop (Ctrl+Z) in ontvangs vul die reëls van die ontvangde teks vanself die tabel in, met spasies (`0000 IC8TEM 999`) sowel as met koppeltekens (`0000-IC8TEM-999`) of skuinsstrepe; die opskrif `QTC 43/8` vul die reeks in.

'n Klein **neurale netwerk** wat op die rekenaar loop, sonder internet, soek die reëls: dit herken tyd, roepsein en nommer selfs wanneer 'n karakter beskadig is of daar ander teks rondom is. Die reëls waarvan dit seker is, word groen, die ander **geel**: kyk na die teks en bevestig dan met **OK** of vra **AGN**. As dieselfde reël twee keer verskillend aankom, bly dit geel totdat die twee kopieë ooreenstem.

> ⚠ Waarskuwing: Met baie ontvangsfoute kan selfs 'n groen reël verkeerd wees: 'n karakter wat in 'n ander moontlike een verander het (DL5JS → DL6JS), is nie uit die teks sigbaar nie. As jy twyfel, vra AGN. Die netwerk is opgelei met RTTY-teks wat op die rekenaar saamgestel is, nie met opnames van die lug af nie.

## 9. SSB, stemboodskappe en QTC

### Stemboodskappe soos WavPTT

In SSB, FM en AM speel die sleutels F1–F12 elk 'n WAV-lêer, met die PTT aan. 'n Sleutel wat tydens die uitsending gedruk word, gaan **in die tou**: 50 ms pouse en die PTT bly aan. **Esc** onderbreek en maak die tou leeg.

In **Impostazioni › Macro e messaggi vocali…** (Instellings › Makro's en stemboodskappe…), afdeling Fonia (Foon):

| Veld | Wat dit doen |
|---|---|
| Volume | logaritmies: 0 = stilte, 1 ≈ die lêer soos dit is (verstek), 50 ≈ ×32, 100 = ×1000; pieke bo die maksimum word beperk |
| Filtro (Filter) | geen, 300–2700 Hz (verstek), 500–2400 Hz, 500–2100 Hz: Butterworth-banddeurlaatfilter van die 4de orde, ná die kompressor |
| Compressore (Kompressor) | Spento (Af), 3 (verstek) … 13 dB: 2:1, die sterkste pieke daal met soveel dB, daarna ewe veel dB herwonne versterking |
| Ritardo PTT → voce (ms) (Vertraging PTT → stem) | wagtyd tussen die aanskakel van die PTT en die begin van die boodskap, 0–300 (verstek 100) |

Vir elke sleutel 'n reël **SSB F1…F12**:

| Element | Wat dit doen |
|---|---|
| Etichetta (Etiket) | die teks op die knoppie |
| Testo (Teks) | herinnering van wat die boodskap sê |
| File WAV (WAV-lêer) | die lêer; met **…** kies jy dit en dit word na die vouer `WAV` van die profiel gekopieer |
| ▶ | toetsluister op die verstek-klankkaart, sonder PTT, met die gekose volume, filter en kompressor |
| ■ | stop die luister |
| composta (saamgestel) | ná die lêer word die roepsein letter vir letter gesê |
| log | die sleutel log ook die QSO, soos `{LOG}`; geld ook sonder WAV-lêer, as jy die groet self sê |

**Saamgestelde stem.** Sit in die vouer `voce` van die profiel (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**, Instellings › Makro's en stemboodskappe… › Saamgestelde stem › Maak die vouer oop) een opname per letter en syfer: `a.wav` … `z.wav`, `0.wav` … `9.wav`, en `stroke.wav` vir die skuinsstreep «/». 'n Boodskap wat as «composta» gemerk is, sê die roepsein in die veld met hierdie opnames.

> ℹ Nota: Op Linux en macOS onderskei lêername tussen hoof- en kleinletters: gebruik kleinletters (`a.wav`).

**TCI.** Met **Audio e PTT via TCI** (Klank en PTT via TCI, hoofstuk 10) gaan die boodskappe via TCI na die SunSDR/ExpertSDR-radio, PTT ingesluit, in plaas van van die klankkaart.

Die F-knoppie wys regs onder `▶ Fn etiket` tydens die uitsending. As die lêer ontbreek, sê die program dit.

### QSO-opnemer

In **Instellings › Radio, keyer en klank… › Klank** stoor die **QSO-opnemer** 'n stukkie klank vir elke QSO: by verstek van 10 sekondes voor tot 15 sekondes nadat dit gelog is. Dit is af totdat jy dit aanskakel. Dit neem die klank van die invoer wat in dieselfde afdeling gekies is, of uit die netwerk vir netwerkradio's.

Die WAV-lêers is in 'n vouer langs die logboek, ongeveer 0,4 MB per QSO. Bo die maksimum spasie (by verstek 2 GB per logboek) word die oudstes uitgevee. Om weer te luister: Ctrl+regsklik op die QSO in die logboek, **▶ Luister weer na hierdie QSO**. Die klank gaan na die rekenaar se koptelefoon, nooit na die radio nie, en stop as jy uitsaai; as dit nie begin nie, kies die **Uscita per l'ascolto** (Luisteruitset) (hieronder).

### Terugspeel van die laaste 30 sekondes

Het jy die roepsein of die nommer nie verstaan nie? Met **Riascolto degli ultimi 30 secondi** (Terugspeel van die laaste 30 sekondes) aan, in **Impostazioni › Radio, keyer e audio… › Audio** (Instellings › Radio, keyer en klank… › Klank) (by verstek is dit af), laat **Alt+Y** jou weer hoor wat jy pas ontvang het; druk jy dit weer, hou dit op. **Alt+Shift+Y** stoor dit in 'n lêer. Dieselfde met die merk **↺ 30 s** in die balk onder: klik om weer te luister, regsklik om te stoor.

- Die klank bly net in die geheue totdat jy dit stoor. Die lêers, `ascolto_…wav` met datum, tyd, roepsein, band en modus, gaan na die klankvouer langs die logboek en word nie vanself uitgevee nie.
- Jou eie uitsendings is nie daarin nie. As jy uitsaai, stop die terugspeel.
- Jy hoor dit deur die **Uscita per l'ascolto** (Luisteruitset), dit wil sê deur die rekenaar se koptelefoon: kies dit in dieselfde afdeling **Audio** (Klank). Die terugspeel begin nie as hierdie uitset en die **Uscita (verso la radio)** (Uitset (na die radio)) albei op «predefinito» (verstek) is, as hulle dieselfde kaart is of dieselfde naam het, of as die gekose kaart nie meer daar is nie. Die boodskap «Riascolto fermo: …» (Terugspeel gestop: …) sê die rede. Dit geld ook vir opgeneemde QSO's.
- Met die 12 kHz-IF kom daar geen klank van die kaart af om terug te speel nie.

### Geraasvermindering by ontvangs (RNNoise)

> **BELANGRIK — jy luister van die PC af, nie van die radio nie.** Die skoongemaakte klank kom **net uit die koptelefoon of luidsprekers wat aan die PC gekoppel is** (die uitset gekies in **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Instellings › Radio, keyer en klank › Klank › Luisteruitset)). Die luidspreker en koptelefoonaansluiting **van die radio** gee steeds die oorspronklike klank, met al die geraas: die program kan dit nie verander nie. Draai die radio se volume af (of skuif die koptelefoon na die PC), anders hoor jy die twee klanke saam, 'n paar tiene millisekondes uit fase. By die eerste aanskakeling herinner die program jou met 'n waarskuwing.

In SSB, AM en FM kan die program die ontvangsklank skoonmaak met **RNNoise**, 'n klein neurale netwerk om geraas uit spraak te verwyder (Xiph.Org, BSD-lisensie). Dit is 'n toetsfunksie, **by verstek af**.

Die pad is: klank van die radio (dieselfde **Ingresso (dalla radio)** (Inset (van die radio)) as die dekodeerders, of die netwerkklank van die radio met **Audio dalla rete** (Klank uit die netwerk)) → 48 kHz → RNNoise in stukke van 10 ms → menging met die oorspronklike → **Uscita per l'ascolto** (Luisteruitset) van die PC.

| Merkblokkie (Impostazioni › Radio, keyer e audio › Audio) | Verstek | Wat dit doen |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Geraasvermindering in SSB (RNNoise neurale netwerk)) | af | skakel die skoongemaakte luister op die PC-koptelefoon aan |
| Uscita per l'ascolto (cuffie del PC) (Luisteruitset (rekenaar se koptelefoon)) | verstek | die klankkaart of koptelefoon van die PC; **nie** die klankkaart wat aan die radio gekoppel is nie (dié is vir uitsending). Vir die terugspeel moet dit gekies word, nie op verstek gelaat word nie |
| Miscela (% di audio ripulito) (Menging (% skoongemaakte klank)) | 70 | 100 = net skoongemaakte klank; 70 = 70 % skoongemaak en 30 % oorspronklik; 0 = net oorspronklik |
| Riserva audio (ms) (Klankreserwe (ms)) | 30 | marge tussen inset en uitset: hoër = minder gate maar meer vertraging (met die radio se netwerkklank minstens 60) |

**Ctrl+Shift+N** (of 'n klik op `NR` in die onderste balk, of **Visualizza › Riduzione del rumore in SSB** (Aansig › Geraasvermindering in SSB)) skakel dit aan en af.

**Net in foon.** In CW, RTTY en die digitale modusse gaan die klank deur **soos dit is**: die netwerk sien vaste tone as geraas en verwyder hulle (in die toetse van 0 tot −50 dB na gelang van die vlak, dus onvoorspelbaar). Die PC-koptelefoon speel in elk geval steeds.

> ℹ Nota: Die insetklankkaart bly ook vir die CW- en RTTY-dekodeerders oop: Windows en macOS laat dit altyd toe; op Linux is PulseAudio of PipeWire nodig (of die ALSA-toestel «default» met dsnoop), anders kan een van die twee dit nie oopmaak nie en die program meld dit.

**Wat om te verwag** (metings met sintetiese spraak gefiltreer op 300–2700 Hz en ruis in dieselfde band):

| Sein/geraas | Menging 70 % | Menging 100 % |
|---|---|---|
| 20 dB | ruis tussen woorde −9 dB, spraak onveranderd | ruis −16 dB, spraak onveranderd, enkele artefakte |
| 10 dB | ruis −10 dB, spraak −2 dB, verstaanbaarheid onveranderd | ruis −26 dB, spraak −2 dB, verstaanbaarheid effens laer |
| 5 dB | ruis −10 dB, spraak −4 dB | spraak −6 dB: stukke van woorde gaan verlore |
| 0 dB | geen voordeel nie | verwyder ook die spraak (−14 dB) |

In die praktyk: met **sterk en medium** seine is luister baie rustiger (die ruis tussen die woorde verdwyn); met seine **op die grens** verlaag die menging of skakel dit af, want die netwerk kan ook swak spraak verwyder. Daarom is die verstekmenging 70 %.

**Vertraging en CPU.** Ongeveer 60–70 ms van inset tot koptelefoon (10 ms klankkaart, 20 ms van die netwerk, die reserwe, 10 ms uitset). RNNoise gebruik ongeveer 1–2 % van een kern (0,12 ms per 10 ms klank op 'n Xeon van 2,3 GHz) en minder as 1 MB geheue. In die onderste balk wys `NR 1,2 %` die gebruikte CPU; as jy met die muis daaroor beweeg, sien jy vertraging, piek, spraakwaarskynlikheid en klankgate (ook in die diagnoselêer by 'n fout).

**Waarom die model van 2018.** Die nuutste RNNoise-model (2025) verwyder SSB-spraak wanneer die lae onder 250–300 Hz afgesny is, soos elke SSB-filter doen (−20 dB selfs op skoon spraak); dié van 2018 (RNNoise 0.1.1) laat dit ongeskonde. Besonderhede in `native/rnnoise/README.md`.

### QTC (WAE)

In WAE-kompetisies maak jy die **QTC-sessie** met **Ctrl+Z** oop; solank dit toe is, is die paneel daarvan nie sigbaar nie. Elke Ctrl+Z gaan na die volgende toestand: **ontvangs**, **uitsending**, toe. Rigtings wat die reëls nie toelaat nie, word oorgeslaan: in CW en SSB het 'n Europeër net ontvangs, en iemand buite Europa net uitsending. Met die muis is daar die twee knoppies **Ricevi QTC** (Ontvang QTC) en **Trasmetti QTC** (Stuur QTC) langs die velde, net in WAE-kompetisies; die een wat aan is, is groen, en nog 'n klik maak die sessie toe.

Die stasie waarvan jy ontvang, of waarheen jy stuur, is dié in die veld **Nominativo** (Roepsein) links onder.

**Die reeks.** `QTC 43/8` beteken: reeks nommer 43, met 8 QTC's. Die eerste nommer tel die reekse van 1 af en word deur die sender gegee; dit het niks met die volgnommers van die QSO's te doen nie. By uitsending vul die program dit in, by ontvangs tik jy dit (of die program lees dit uit die RTTY-teks).

**Die kleure.** Elke blokkie is rooi as die gegewe ontbreek, geel as dit nie klop nie of nagegaan moet word, en **groen wanneer die gegewe geloofwaardig is**: tyd tussen 0000 en 2359, 'n geloofwaardige roepsein, 'n nommer van 1 tot 4 syfers. Groen beteken «op 'n moontlike manier geskryf», nie «reg ontvang» nie: 'n 5 wat as 'n 6 gehoor is, bly groen. By ontvangs bly 'n roepsein wat nie in MASTER.SCP of in die logboek is nie, geel; as dit reg is, word die reël tog gestoor.

**Ontvangs**

| Knoppie | Wat dit doen |
|---|---|
| Pronto (Gereed) | sê dat jy kan ontvang (`QRV`) |
| Intest. AGN (Opskrif AGN) | vra weer die opskrif, dit wil sê reeksnommer en aantal QTC's |
| AGN 1 … AGN 10 | vra daardie reël weer; wanneer dit weer kom, neem dit die plek van die vorige in |
| AGN mancanti (Ontbrekendes AGN) | vra al die ontbrekende of geel reëls saam; met die nommers links kies jy self watter |
| Tutto AGN (Alles AGN) | vra die hele reeks weer |
| Roger | bevestig dat die reël ontvang is; in CW en SSB gaan dit vanself uit met Enter op die nommer |
| OK | in RTTY: die geel reël is reg soos dit is |
| Salva (Stoor) | plaas die QTC's in die logboek en maak toe |

In **CW** en **SSB** tik jy die gedikteerde reël en druk **Enter** op die nommer: die roger gaan uit (in CW net die `R`) en die wyser gaan na die volgende reël. In SSB sê jy die roger met die stem, of 'n WAV-lêer wat jy met 'n regsklik op die knoppie kies, sê dit. In **RTTY** vul die reëls hulself uit die ontvangde teks in (sien die RTTY-hoofstuk).

**Uitsending.** By die oopmaak is die reëls reeds gereed, met die oudste QSO's wat nog nie oorgedra is nie: hoogstens 10 per stasie, nooit die QSO's van die stasie self nie. 'n QSO wat reeds as QTC gestuur is, word nie weer gestuur nie, ook nie as jy later die roepsein, die tyd of die nommer daarvan regstel nie; in logboeke wat met ou weergawes gemaak is en in ingevoerde logboeke kan 'n regstelling dit weer laat verskyn onder dié wat gestuur moet word: gaan dit daar na.

| Knoppie | Wat dit doen |
|---|---|
| Pronto? (Gereed?) | vra of die ander stasie gereed is (`QRV QTC?`, in RTTY `R U QRV BK`) |
| Manda intest. (Stuur opskrif) | stuur of herhaal die opskrif |
| Manda 1 … Manda 10 (Stuur 1 … Stuur 10) | stuur of herhaal daardie reël; ✓ = reeds gestuur |
| Manda tutto (Stuur alles) | net RTTY: opskrif, al die reëls en die versoek om bevestiging |
| Manda scelte (Stuur gekoses) | herhaal die reëls wat met die nommers links gekies is |
| Prepara dal log (Berei voor uit logboek) | stel die reeks opnuut saam |
| Salva (Stoor) | plaas die QTC's in die logboek |

In CW en SSB gaan dit reël vir reël: Enter stuur die reël en gaan na die volgende, jy wag vir die roger. In SSB lees jy met die stem; as jy die WAV-lêers van die letters en syfers het, doen die program dit.

In RTTY gaan elke QTC **op sy eie reël** uit:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Die ontvangde QTC's stoor.** Wanneer jy «Salva» (Stoor) druk, die paneel toemaak of na 'n ander stasie oorgaan, kyk die program na die reeks:

- as dit **volledig en leesbaar** is (soveel reëls as wat die opskrif sê, niks in geel nie), word dit vanself gelog;
- as **iets ontbreek**, vra dit byvoorbeeld «Ricevute 5 righe su 10 da W1AW: salvarle o cancellarle?» (5 reëls van 10 van W1AW ontvang: moet hulle gestoor of geskrap word?), met die redes: **Salva** (Stoor) hou die volledige reëls, **Cancella** (Skrap) gooi hulle weg, **Continua a copiare** (Gaan voort met ontvang) (ook Enter en Esc) keer terug na die reeks.

Die reëls behoort altyd aan die stasie wat hulle stuur: as jy sy roepsein regstel, volg hulle dit; as jy 'n ander stasie tik, word daardie reëls eers afgehandel. As die program toegaan terwyl die reeks oop is, gaan die reëls nie verlore nie: wanneer jy dit weer oopmaak, lees jy «… righe QTC di … non ancora salvate: Ctrl+Z per riprenderle» (… QTC-reëls van … nog nie gestoor nie: Ctrl+Z om hulle te herstel).

Die QTC's kom in die logboek, en die telling styg, eers wanneer hulle gestoor is: 1 punt per QTC, vir albei. By uitsending kontroleer «Salva» (Stoor) roepsein, reeks, tye, nommers en die perk van 10 per stasie. 'n Rigting wat die reëls nie toelaat nie, word aangedui, maar nie verbied nie. In die Cabrillo verskyn hulle as `QTC:`-reëls.

Die tekste vir roger, AGN, gereed en afsluiting verander jy met 'n regsklik op die betrokke knoppie.

**QTC's in die logboek.** Elke QTC het sy eie reël in die logboek, in tydsvolgorde en in 'n ander kleur: in die kolom Modo (Modus) staan «RQTC» (ontvang) of «SQTC» (gestuur), soos in N1MM, in Nominativo (Roepsein) die stasie met wie jy dit uitgeruil het, in die uitruilkolomme die reeks, die tyd, die roepsein en die nommer, en heel agter «QTC ricevuto» (QTC ontvang) of «QTC mandato» (QTC gestuur). Dubbelklik of regsklik om dit reg te maak, Del om dit te skrap (dit vra bevestiging); Ctrl+Shift+Z maak dit ongedaan, en verwyder 'n reeks wat saam gestoor is in een slag.

**QTC-venster (Alt+Q).** Maak 'n aparte venster oop vir die roepsein in die veld of, as dit leeg is, vir die laaste QSO. As Europeër maak dit oop in **Ricezione** (Ontvangs): die reeks het reeds die aantal moontlike rye (bv. «/10», of «/3» as jy reeds 7 ontvang het) en die wyser op die reeksnommer, wat die sender gee; rye bo die limiet van 10 QTC's per stasie is afgeskakel. In CW en SSB tik jy die gedikteerde rye (Enter op die nommer = volgende ry); in RTTY klik op die rye van die ontvangde teks of plak hulle in die veld «Riga» (Ry). **Ctrl+Enter** teken die reeks aan; wanneer jy die venster toemaak, geld dieselfde reëls as vir die paneel. Van buite Europa (of wanneer jy «Invio» (Stuur) kies) berei die venster die volgende reeks voor uit die **tou** van QSO's wat nog nie oorgedra is nie: hoogstens 10, nooit die QSO's van die stasie self nie, binne die QTC's wat met haar oorbly, met die reeksnommer wat op die laaste gestuurde volg; **Trasmetti serie** (Stuur reeks) stuur dit (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Merk as oorgedra) teken dit aan en berei die volgende voor.

**Herinnering.** Ná 'n QSO met 'n stasie wat jou nog QTC's kan gee, verskyn «QTC? 3 ancora possibili con W1AW» (QTC? nog 3 moontlik met W1AW); **Shift+Alt+Q** stuur «QTC?» in CW of RTTY (in foon vra jy met die stem). As jy 'n roepsein tik, sê die ry onder die velde «QTC: 7 ricevuti, 3 ancora possibili» (QTC: 7 ontvang, nog 3 moontlik).

**Rigting van die QTC's.** CW en SSB: net van nie-Europeërs na Europeërs. RTTY: die DARC-reëls (§12) sê «Only QTC traffic must be performed between different continents», dit wil sê tussen stasies van verskillende kontinente; vir 'n Europeër is dit dieselfde as «net met die res van die wêreld». 'n Europeër kan hulle dus in RTTY met die hele wêreld buite Europa uitruil, maar die reëls laat ook byvoorbeeld Japan–Verenigde State toe: die program volg die reëls.

**Gewig van die vermenigvuldigers.** In die WAE is 'n nuwe land ×4 werd op 80 m, ×3 op 40 m en ×2 op 20, 15 en 10 m: die ry onder die velde en die band map wys dit («+4 molt.» (+4 verm.)). Vir Europeërs tel W, VE, VK, ZL, ZS, JA, BY, PY en Asiatiese Rusland per roepgebied: 'n draagbare K1ABC/6 tel vir die gebied ná die skuinsstreep (W6).

## 10. Radio, PTT, TUNE, netwerkradio's, versterkers, rotors

Alles word ingestel in **Impostazioni › Radio, keyer e audio…** (Instellings › Radio, keyer en klank…); met OK begin die verbinding dadelik weer. Elke veld word in hoofstuk 15 beskryf.

### Verbinding van die radio

| Verbinding | Gebruik |
|---|---|
| nessuna radio (geen radio) | frekwensie en modus word met die hand verander |
| porta COM / USB (Hamlib) (COM/USB-poort) | Hamlib binne YA-CONTEST. Met **Porta condivisa** (Gedeelde poort) maak YA-CONTEST die poort oop en Hamlib gaan deur 'n interne brug: CAT, PTT, CW en FSK kan op dieselfde poort wees (bv. IC-7300) |
| Icom in rete LAN (Icom oor LAN-netwerk) | protokol van RS-BA1, soos wfview: YA-CONTEST doen die UDP-aanmelding en Hamlib praat CI-V deur die plaaslike brug |
| Kenwood TS-890 / TS-990 in rete LAN (oor LAN-netwerk) | KNS: YA-CONTEST doen die aanmelding en Hamlib praat CAT deur die plaaslike brug |
| rigctld esterno (eksterne rigctld) | die daemon van Hamlib, op die ingetikte adres (verstek 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (afgeleë bediener) | die stasie se radio deur 'n IP-TRX-CTRL-bediener langs die radio: CAT, PTT, CW en klank geënkripteer oor die netwerk (sien «Afgeleë stasie met IP-TRX-CTRL») |

Die lys van radio's kom uit die gelaaide Hamlib-biblioteek (anders uit `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache bo, dan die ander handelsmerke. Tik die eerste letters om te soek. Die getal tussen hakies is die Hamlib-model.

As die radio nie antwoord nie, of die USB-kabel ontkoppel raak, probeer die program vanself weer: wanneer dit terugkom, hoef jy nie die instellings weer oop te maak nie. Die gelese frekwensie gaan na die strook; die modus van die radio verander die modus van die program (in 'n kompetisie met net FT8/FT4, of met WSJT-X aktief, geld DATA/USB as FT8/FT4). Die program onthou die laaste frekwensie op elke band en modus. As die radio 'n frekwensie weier ('n band wat dit nie het nie, perk oorskry), keer die skerm en die logboek terug na die ware een.

**DATA beteken.** Baie radio's gebruik die DATA-modus (USB-D, LSB-D) sowel vir RTTY as vir die stemboodskappe van die rekenaar af. In **Impostazioni › Radio, keyer e audio…** (Instellings › Radio, keyer en klank…) kies jy wat dit vir die logboek beteken: **secondo il contest** (volgens die kompetisie) (by verstek), **RTTY** of **SSB**. «Secondo il contest» is SSB in kompetisies met foon en sonder RTTY of digitale modusse, RTTY in die ander. Met SSB bly die radio in DATA.

**CAT weg.** As die radio nie meer antwoord nie, word die frekwensie rooi met die woorde «CAT perso» (CAT weg) en gaan die logboek voort met die laaste gelese een. By die eerste QSO vra 'n venster «Su che banda era il QSO con …?» (Op watter band was die QSO met …?): ← → verander die band, ↑ ↓ die modus, Enter bevestig, Esc laat dit soos dit is; daarna vra dit nie weer voordat die CAT terug is nie. QSO's wat so gemaak word, het «⚠» in die kolom Banda en kom by dié wat nagegaan moet word (hoofstuk 5). Wanneer die CAT terugkom, pas die skerm weer by die radio aan. Dit word afgeskakel met **Se il CAT cade** (As die CAT wegval) (hoofstuk 15).

**IC-9700: MAIN en SUB.** Die program werk met die MAIN, van waar uitgesaai word. Wanneer jy op die paneel van die radio van band verander, en by die koppeling, kan **ascolto 432,200 ?** (luister 432,200 ?) verskyn: dit is nog nie bekend of jy die SUB gekies het en of dit die MAIN is wat van band verander het nie.

- **Dit gaan dit self na** voordat dit uitsaai, 'n nommer gee of log: dit gaan 'n oomblik na die MAIN en keer terug na die SUB.
- As die MAIN op 'n ander band is, gaan die boodskap nie uit nie en word die QSO nie gelog nie. Logboek, nommer en rotor gaan na daardie band oor: kyk na die nommer en herhaal.
- As die radio reeds uitsaai, of nie antwoord nie, word daar nie uitgesaai en nie gelog nie: los die PTT en herhaal.
- **'n Klik op «ascolto»** (luister) besluit dit dadelik: van daar af is die MAIN op die frekwensie waarna jy luister.

> ⚠ Waarskuwing: Met die PTT met die hand kan die program nie vooraf kontroleer nie. Ná 'n bandwisseling op die paneel, klik op **ascolto** (luister) en saai dan uit: tot dan bly versterker en rotor op die vorige band.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (tot ±9900 Hz), gewys in die status van die radio.

**Eie filter vir elke modus.** Wanneer die modus verander, vanuit die program of op die radio, stuur YA-CONTEST die filterbreedte van daardie modus na die radio: by verstek 600 Hz in CW, 250 Hz in RTTY, 2400 Hz in SSB. **Ctrl+Shift+F** (of 'n klik op «Filtro … Hz» in die onderste balk) skakel van smal na breed en terug; as jy die filter op die radio verander, bly jou keuse geld totdat die modus verander. Elke radio het sy eie breedtes: as dit 'n smaller een kies as wat gevra is, probeer die program die volgende een. Tydens uitsending word die filter nie aangeraak nie; in AM en FM bly dit die radio s'n. Dit werk met Hamlib (kabel en netwerk), rigctld en IP-TRX-CTRL, as die radio dit toelaat.

**RTTY-filter en tone.** In FSK (radio in RTTY-modus) sentreer die radio self die filter op sy eie mark. In AFSK is die radio in LSB-datamodus en is sy filter op 1500 Hz gesentreer: met mark 2125 sou 'n filter van 250 Hz die tone afsny, daarom vra die program die breedte waarbinne hulle pas (1700 Hz). Om werklik 250 Hz in AFSK te hê, gebruik mark **1415** met shift 170: die tone val dan in die middel van die filter.

### Netwerkradio's met LAN-klank

Vir Icom en Kenwood oor die netwerk tik jy die radio se IP-adres, poort (0 = standaard: Icom 50001, Kenwood 60000), gebruiker en wagwoord in. Met **Audio dalla rete** (Klank oor die netwerk) gaan die ontvangs (CW, RTTY, waterval) en die uitsending van AFSK, stemboodskappe en TUNE via LAN, sonder klankkaart. Icom: klankstroom van die radio (poort 50003). Kenwood: VoIP KNS (UDP-poort 60001; in die kieslys van die radio moet die modulasiebron op LAN wees).

> ⚠ Waarskuwing: Die netwerkklank moet nog getoets word: die formate is van wfview en open890 geneem. By die Kenwood weier die radio die verbinding as 'n ander program (ARCP-890) aan die radio gekoppel is.

**Soos in IP-TRX-CTRL.** Die direkte verbinding met radio's op die netwerk gebruik 'n paar oplossings uit IP-TRX-CTRL (van IC8TEM):
- Icom: die versoek vir die strome bevat altyd die radio se volledige identifiseerder (16 grepe), soos IP-TRX-CTRL en MSHV-IC8TEM: die IC-7300MK2 het dit nodig;
- Icom: klank word nooit teen 24 kHz versoek nie (die radio's aanvaar daardie kombinasie maar stuur dan geen klank nie): 16 of 48 kHz word gebruik;
- Icom: die **radio se scope** (CI-V-opdrag 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) kom oor die netwerk se CI-V-stroom en word die panadapter: in **Impostazioni › Radio › Panadapter › Sorgente** (Instellings › Radio › Panadapter › Bron) kies «Spettro della radio» (Radio se spektrum). Die scope-reëls bereik nie Hamlib nie. As die radio ophou om dit te stuur (veranderinge in die scope-instellings), skakel die program dit ná 5 sekondes weer aan;
- Kenwood TS-890S: die klank na die radio begin verswak (0,09, 'n meting van open890rc wat IP-TRX-CTRL oorgeneem het), omdat die radio volle skaal lank voor volle PCM bereik. Kontroleer die ALC die eerste keer.

### Afgeleë stasie met IP-TRX-CTRL

Met **IP-TRX-CTRL** ('n program van IC8TEM) dien 'n rekenaar langs die radio as **bediener**: dit beheer die radio (Hamlib, Icom of Kenwood op die netwerk, TCI) en stuur sy klank. Met die verbinding **IP-TRX-CTRL (server remoto)** (afgeleë bediener) neem YA-CONTEST die plek in van die grafiese kliënt van IP-TRX-CTRL: dit praat sy protokol direk, dus **is geen virtuele seriële poorte nodig nie** en geen programme tussenin nie. Die logger is op die operateur se rekenaar, die radio by die huis of by die klub.

**Wat deurgaan.**
- **CAT**: frekwensie, modus, split (VFO B). Die afgeleë radio se frekwensie is die program se normale frekwensie: bandmap, logboek, cluster, UDP-RadioInfo na die banddekodeerders volg die afgeleë radio.
- **PTT**: vanuit die program (makro's, stemboodskappe, TUNE, PTT met die hand); YA-CONTEST hernu dit elke 250 ms en die bediener los dit self ná 1 sekonde sonder hernuwing (verbinding tydens uitsending verloor). Die rekenaar se PTT-metode (DTR/RTS, VOX) tel nie hier nie: die PTT gaan altyd deur die bediener.
- **CW**: makro's en getikte teks gaan uit as teks, teen die spoed van YA-CONTEST. Die bediener stuur dit met die metode wat dáár gekies is (radio se keyer via CAT of sleutel op DTR/RTS): YA-CONTEST hoef dit nie te weet nie. In die onderste balk (wenk van «Remoto…») en in die instellings staan hoe die bediener werk, byvoorbeeld «PTT CAT · CW via CAT».
- **Koptelefoonklank**: die ontvangs kom saamgepers aan (Opus, 16 kbit/s, 8 kHz) en gaan na die CW- en RTTY-dekodeerders, na die waterval en na die **koptelefoon wat aan die rekenaar gekoppel is** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC (Instellings › Radio › IP-TRX-CTRL › Rekenaar se koptelefoon)). Met geraasvermindering aan (Ctrl+Shift+N) gaan dit in SSB, AM en FM deur RNNoise.
- **Mikrofoon en boodskappe**: in SSB, AM en FM gaan die rekenaar se mikrofoon tydens PTT na die radio; stemboodskappe (WAV), AFSK en TUNE gaan deur die netwerkklank en het voorrang bo die mikrofoon.
- **Panadapter** (breëbandstroom, opsioneel): die radio se spektrum, as die bediener dit verskaf (op die bediener: Instellings › Panadapter). Bron van die panadapter: «Spettro della radio» (Radio se spektrum).

> ⚠ Belangrik: Die afgeleë radio se klank is slegs hoorbaar deur die koptelefoon of luidsprekers wat **aan die rekenaar gekoppel is**. Die radio is ver weg: sy koptelefoonaansluiting en sy luidspreker is by die stasie.

**Bediening van die afgeleë radio.** In die paneel onder die radiostrook is daar, solank die bediener gekoppel is:
- **ATU**: die radio se antennatuner, ingeskakel of uitgeskakel (bediener 0.6.3 of later; af as die radio dit nie aanmeld nie);
- **FIL**: die filterbreedte wat die radio werklik gebruik; klik om dit te verander;
- **Ontsluit SWR**: verskyn wanneer die bediener die uitsending weens hoë SWR gestop het. Kontroleer die antenna en ontsluit dan.

As die antennatuner beskikbaar is, begin die knoppie **TUNE** die instemming van die afgeleë radio. Met bediener **0.6.3** kan die instemming die uitsending 'n paar minute lank blokkeer: werk die bediener by na 0.6.4. Die rotors van die afgeleë stasie is in die paragraaf «Rotors» (bediener 0.6.5 of later).

**Geen QSY tydens uitsending nie.** Terwyl uitgesaai word (PTT van die program of radio in uitsending volgens die bediener) kan frekwensie, modus en split nie verander word nie: die program sê dit met 'n waarskuwing. Die bediener weier dit ook (IP-TRX-CTRL se opsie «geen frekwensieveranderinge tydens uitsending nie»).

**Berei die bediener voor (een keer).**
1. Installeer IP-TRX-CTRL op die radio se rekenaar (weergawe 0.3.6 of later; getoets met 0.5.4) en stel dit op as **bediener** met radio en klank.
2. In **Impostazioni › PORTE APERTE SUL ROUTER** (Instellings › OOP POORTE OP DIE ROETEERDER) kies twee vaste poorte, **Controllo** (Beheer, TCP) en **Audio** (Klank, TCP en UDP), en druk **Usa queste porte** (Gebruik hierdie poorte). Sonder vaste poorte kies die bediener by elke begin nuwes en YA-CONTEST sou dit nie ken nie.
3. Van buite die huis: stuur die twee poorte op die stasie se roeteerder aan na die bediener-rekenaar (of gebruik 'n VPN). Op die plaaslike netwerk is niks nodig nie.

**Koppel YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Instellings › Radio, keyer en klank › Verbinding): «IP-TRX-CTRL (server remoto)».
2. Oortjie **IP-TRX-CTRL**: adres van die bediener (IP, naam of VPN-adres), beheerpoort en klankpoort.
3. **Abbinamento** (Paring), slegs een keer: open «Abbina un nuovo client» (Paar 'n nuwe kliënt) op die bediener en tik in YA-CONTEST die **10-syfernommer** (geldig vir 10 minute), dan **Abbina** (Paar). Alternatiewelik die bediener se **vaste 12-syferkode**, as dit aktief is (kliënte wat so gepaar is, begin gewoonlik in **slegs luister**: hulle word op die bediener geaktiveer). Vergelyk die vingerafdruk wat gewys word (bv. «BA7E 5C3B AB82 5F24») met dié van die bediener, dan **OK**.
4. Kies die rekenaar se koptelefoon en mikrofoon en die **Flusso a banda larga** (Breëbandstroom).

Die outomatiese soektog na die bediener via MQTT-makelaars, die poortsiklus en die UPnP van die grafiese kliënt van IP-TRX-CTRL is nie in YA-CONTEST nie: adres en poorte word met die hand ingetik.

**Breëbandstroom: Automatico / Sempre / Mai (Outomaties / Altyd / Nooit).** Opdragte en koptelefoonklank gaan altyd deur; die panadapter (en effens beter klank na die radio, Opus 24 in plaas van 16 kbit/s) slegs as die lyn dit kan hanteer.
- **Automatico** (Outomaties, aanbeveel): elke 2 sekondes meet die program vertraging (ping), jitter en verlies van die klank en hoeveel van die verwagte klank aankom. As vir twee metings agtereenvolgens die verlies 3 % oorskry, die jitter 40 ms, die vertraging 400 ms, of minder as 85 % van die klank aankom, word die breëband **opgeskort**: slegs opdragte en koptelefoonklank bly oor. Dit kom terug ná 10 sekondes goeie lyn (verlies onder 1 %, jitter onder 20 ms, vertraging onder 250 ms); elke nuwe opskorting verdubbel die wagtyd (tot 2 minute), sodat die panadapter nie kom en gaan nie. Dit is dieselfde drempels as IP-TRX-CTRL 0.6.0.
- **Sempre** (Altyd): die panadapter gaan deur selfs met 'n swak lyn (dit kan bandwydte van die klank wegneem).
- **Mai** (Nooit): slegs opdragte en koptelefoonklank (stadige mobiele lyne, betaal per gebruik).

In die **onderste balk** verskyn «Remoto: banda larga» (Afgeleë: breëband) of «Remoto: solo comandi e audio» (Afgeleë: slegs opdragte en klank, uitgelig), met die metings in die wenk; in die panadapter, totdat die spektrum aankom, die rede («banda larga sospesa, collegamento instabile» (breëband opgeskort, onstabiele verbinding)).

**Ander kliënte.** 'n IP-TRX-CTRL-bediener laat een operateur op 'n slag uitsaai. As iemand reeds daar is, ontvang YA-CONTEST «server occupato» (bediener besig) en probeer self elke 30 sekondes weer, of gaan in **slegs luister** (klank en radio, geen uitsending nie). As die plaaslike operateur by die radio uitsaai, blokkeer die bediener afgeleë uitsending vir 'n paar minute en sê dit.

**Sekuriteit.**
- Alle verkeer (opdragte, klank, spektrum) is geënkripteer met **AES-256-GCM**; elke sessie het nuwe sleutels (ECDH P-256-uitruiling gewaarmerk met die paringsleutel: iemand wat die sleutel steel, kan nie vroeër opgeneemde sessies ontsyfer nie).
- Die **paringsleutel** is in die instellings van YA-CONTEST (impostazioni.json en sy kopieë `.buona` en `.illeggibile`) soos die wagwoorde van die radio's en dienste: gee daardie lêers nie aan ander nie. Om toegang te verwyder: op die bediener «togli l'accesso» (verwyder toegang) vir daardie kliënt, in YA-CONTEST «Dimentica» (Vergeet).
- Nommers en sleutels gaan nooit in die logs nie: in `diagnosi/remoto.log` is daar slegs toestande en metings van die lyn.
- Die bediener se **vaste kode** is gerieflik maar minder veilig as die tydelike nommer: gee dit slegs aan vertroude mense. Die bediener skort paring op ná te veel verkeerde kodes.
- Die bediener se poorte wat op die internet oop is, aanvaar slegs gepaarde kliënte; met 'n VPN hoef hulle nie oopgemaak te word nie.
- Die bediener besluit altyd oor CW en PTT: maksimum uitsaaityd, SWR-beskerming (uitsending geblokkeer met hoë SWR, ontsluiting vanaf die bediener), plaaslike operateur met voorrang.

### SDRplay in CW-ontvangs en diversity

Soos in NBMODES-IC8TEM kan 'n SDRplay-ontvanger (RSP1A, RSPdx, RSPduo…) die radio by CW-ontvangs bystaan. Die SDRplay-API is nodig, wat van die SDRplay-webwerf geïnstalleer word: dit is nie by YA-CONTEST ingesluit nie. Dit word aangeskakel in **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Instellings › Radio, keyer en klank… › SDRplay in CW-ontvangs), met die CW-dekodeerder aan.

- Die SDR volg die frekwensie van die radio vanself. Sy middel lê 25 kHz langs die sein, sodat die steuring in die middel dit nie bedek nie.
- **LO lock** (by verstek aan, soos die LO LOCK-knoppie van SDRuno): die middel (LO) van die SDR bly staan en net die kanaal skuif; dit hersentreer slegs wanneer die frekwensie die ontvangde band verlaat. Af: dit hersentreer ook wanneer die sein naby die middel kom.
- Uit die IQ word die CW-kanaal verkry, met die filter so breed soos dié van die radio en op dieselfde toon (pitch).
- **Diversity** aan: radio en SDR werk saam. Die program meet voortdurend die vertraging tussen die twee (klankkaart teenoor USB) en vergoed daarvoor; elke 10 ms luister die dekodeerder na die ontvanger met die beter sein, en skakel binne minder as 'n vyfde van 'n sekonde oor wanneer een van die twee wegdyn. In die CW-reël sien jy wie ontvang, die sein-tot-geraas-verhouding van albei en die vertraging.
- Diversity af: die dekodeerder luister net na die SDR.

> ℹ Nota: Diversity werk met die klank van die radio vanaf die klankkaart. Met netwerkradio's (LAN-klank) kan die SDR alleen gebruik word.

**TCI en ExtIO.** Daar is vier I/Q-bronne vir die panadapter en die skimmers: SDRplay, IC-7610 (hieronder), TCI en ExtIO. Kies die bron in **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Instellings › Radio, keyer en klank… › Panadapter › I/Q-bron).

- **TCI (SunSDR en versoenbares)**: die I/Q kom oor die netwerk van ExpertSDR af, sonder ander programme. Aktiveer TCI in ExpertSDR, gaan **Indirizzo TCI** (TCI-adres) na en kies dan **TCI: ricevitore** (TCI: ontvanger; 0 = die eerste) en **TCI: larghezza dell'I/Q** (TCI: I/Q-breedte; 48, 96, 192 of 384 kHz). Die middel van die spektrum is dié van ExpertSDR; YA-CONTEST skuif dit net as die radio se frekwensie buite die ontvangde band val. As die verbinding wegval, probeer die program self weer.
- **ExtIO (DLL van Winrad/HDSDR, slegs Windows)**: tik in **ExtIO: DLL del ricevitore** (ExtIO: ontvanger se DLL) die pad na die DLL wat die vervaardiger verskaf, 32-bis of 64-bis. Die DLL is nie by YA-CONTEST ingesluit nie en loop in 'n aparte program: as dit vashaak, gaan die logboek voort. **ExtIO: finestra della DLL** (ExtIO: DLL-venster) wys die DLL se kontroles (wins, antenna, monstertempo); die instellings word vir die volgende keer onthou.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Aansig › Panadapter (SDRplay / IC-7610)…) maak 'n aparte venster oop (dit kan na 'n ander skerm geskuif word) met die spektrum (bo) en die waterval (onder) van die hele band wat die SDR ontvang (192 kHz by verstek), ook buite CW: as die SDR nog nie aan is nie, word dit vir die panadapter aangeskakel. Die venster maak net oop wanneer jy dit kies: as die gekose bron ontbreek, gebruik dit die radio se spektrum of, as dit nie daar is nie, die radio se klank.

- die skaal bo is in die ware frekwensie, ook met transverters (dié van die radio of van die SDR);
- die **oranje lyn** is die frekwensie van die radio; onder die muis gee 'n stippellyn die frekwensie van daardie punt;
- **klik** op 'n sein: die radio gaan na daardie frekwensie (met die radio se transverter, na die regte IF);
- **zoem**: die wydtekieslys (**alles**, 100, 50, 20, 10, 5 of **3 kHz**) maak die spektrum smaller rondom die radio se frekwensie; ook met **+ / −** of **Ctrl + muiswiel**. Onder ongeveer 30 kHz, met 'n SDR of met die I/Q van die IC-7610, word die spektrum fyner herbereken en twee CW-stasies wat 50 Hz uitmekaar is, word apart gesien; met 'n spektrum wat klaar van die radio ontvang word, word slegs die tekening vergroot. Die aansig volg die radio en die gekose wydte bly;
- **muiswiel**: dinamiese omvang van die skaal (van 20 tot 100 dB); **Shift + muiswiel**: basisvlak;
- met **LO lock** aan bly die venster stil terwyl die radio binne die ontvangde band beweeg; dit skuif net wanneer die frekwensie by die rande uitgaan.

**Split vanaf die panadapter.** **Regsklik** op 'n punt van die spektrum: die radio stuur op daardie frekwensie en bly ontvang waar hy is (split met VFO B, via Hamlib of rigctld). Die stuurfrekwensie is die **rooi stippellyn** (met «TX» en die frekwensie onder en in die boonste balk). Om split af te skakel: **regsklik op die rooi lyn** of die knoppie **Split off**. As uitsending in die bakensegmente geblokkeer is (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Instellings › Radio, keyer en klank… › Transverter › Bakens)), word split in daardie segmente met 'n waarskuwing geweier; in split kontroleer die bakenblok die stuurfrekwensie, nie die ontvangsfrekwensie nie. Geen split tydens uitsending nie.

**Spots op die spektrum.** Die cluster-spots verskyn bo die spektrum op hul frekwensie, soos in die band map: roepsein in kleur volgens status (vermenigvuldiger, duplikaat deurgehaal, nuut), etikette oor verskeie reëls versprei sodat hulle nie oorvleuel nie (dié wat geen plek kry nie, bly 'n strepie op die frekwensie). **Klik op die roepsein** = QSY, roepsein in die veld en S&P, soos in die band map; die muis bo die etiket sê wie dit gespot het en die kommentaar. Die veld **Spot** in die balk versteek hulle.

**VHF-kompetisies: ON4KST-klets en cluster.** Met die module **YA-CONTEST-VHF** oop en aan die ON4KST-klets gekoppel, bereik boodskappe met 'n frekwensie in die kompetisieband («QRV 144.300», «cq 144,050 cw», «144300», ook die afkorting «.370», wat in die huidige band geld) die panadapter: die stasie verskyn op die spektrum met 'n **pers** etiket en 'n raam. In VHF-kompetisies (bande vanaf 50 MHz) is daar regs 'n **kolom** met die ON4KST-boodskappe met frekwensie (gemerk KST) en die cluster-spots van die band, die nuutste bo; 'n klik op 'n reël = QSY en roepsein in die veld. Die veld **Elenco** (Lys) wys of versteek dit. As jy nie wil hê dat die kletsteks stasies skuif nie, skakel **Herken frekwensies wat in boodskappe aangekondig word** in die instellings van die VHF-module af.

**Spoed, gemiddeld en kleure.** In die balk van die panadapter, en in **Impostazioni › Radio, keyer e audio… › Panadapter** (Instellings › Radio, keyer en klank… › Panadapter):

- **righe/s** (reëls/s): spoed van die waterval (van 2 tot 40 reëls per sekonde);
- **media** (gemiddeld): gemiddeld van die spektrum oor ongeveer N reëls (1 = geen): 'n rustiger lyn maak swak seine beter sigbaar;
- **colori** (kleure) van die waterval: **blu notte** (nagblou) (verstek) en **NBMODES default**, dieselfde as NBMODES-IC8TEM, dan klassiek, vuur, grys, fosfor, reënboog; die spektrumlyn is groen soos in NBMODES-IC8TEM.
- **scala fissa** (vaste skaal) (pas nie vanself aan nie): die **basisvlak** (dB) is die donkerste kleur van die waterval en die bodem van die spektrum, die **dinamiese omvang** (dB) strek van die basisvlak tot die ligste kleur. **base − / base +** (of **Shift + muiswiel**) skuif die basisvlak, die **muiswiel** verander die dinamiese omvang; **base = rumore** (basis = ruis) stel die basisvlak een keer net onder die huidige ruis, daarna bly dit vas. Die veld **Auto** (by verstek af) laat die basisvlak die ruis volg. Vlak en dinamiese omvang word gestoor.

By die oopmaak vul die waterval van bo af: onder is die laagste kleur van die palet totdat die geskiedenis onder aankom. Met die blokkie **Altyd sigbaar** maak die panadapter vanself saam met die program op dieselfde plek oop en bly bo die hoofvenster. **Aansig › Logboek bo en spektrum onder** rangskik die twee vensters bo mekaar oor die hele skerm ('n skerm van minstens 1000 punte hoog is nodig).

**CW-skimmer.** Op HF en op VHF, in kompetisies met CW en met al vier I/Q-bronne, solank die SDR ontvang (panadapter oop of CW-ontvangs vanaf die SDR), dekodeer YA-CONTEST self die CW van die hele ontvangde band: dit vind die smal draers bo die ruis (die sterkstes eerste, by verstek tot 24 tegelyk), dekodeer elkeen met die klassieke dekodeerder en haal die roepseine daaruit. **Op VHF hoef die stasie nie CQ te roep nie:** roepseine wat binne 'n verbinding gelees word, word ook gewys, selfs al hoor jy net een van die twee omdat die antenna elders heen wys. So kan jy die antenna draai en een van hulle probeer werk. Op HF kom wie 'n ander stasie antwoord nie in die band map nie. Die keuse is in **Filtri › Skimmer: anche chi è in QSO** (Filters › Skimmer: ook wie in QSO is) (hoofstuk 11). Wie roep, het 'n **vol** ruit en die woord «CQ»; wie in 'n verbinding is, het 'n **leë** ruit en «in QSO» (in QSO) (dit is nie altyd bekend wie van die twee uitsaai nie: «IK1ABC 599012» word deur IK1ABC se teenstasie gesê). Elke roepsein word **geverifieer**: as dit bekend is (MASTER.SCP, lokatordatabasisse, logboek, band map, ON4KST-klets), kom dit dadelik in; as dit onbekend is, kom dit net in as dit twee keer gelees is of CQ roep, en dit dra die «?» totdat dit ná meer as 'n minuut weer gehoor word. Verkeerde kopieë van 'n reeds geverifieerde stasie op dieselfde frekwensie word weggegooi. Die lokator wat direk daarna gestuur word, gaan langsaan (SKM JN45). Skimmer-spots het 'n **ligblou ruit** (vol of leeg) voor die roepsein en «SKM» met die spoed regs; in die panadapter het die etiket 'n gestippelde raam en in die sykolom die afkorting SKM. Die frekwensie is die werklike een van die draer (met transverters). Roepseine wat op **/B** eindig, is **bakens**, en so ook alle dekoderings in die bakensegmente (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): in **amber**, kursief, met die woord «beacon»; hulle is nie nuut nie en ook nie vermenigvuldigers nie, Ctrl+Op/Af slaan hulle oor en die klik bring net die radio om na hulle te luister, sonder roepsein in die veld. Dieselfde geld vir die bakens wat van die cluster af kom: hulle word aan /B, aan die segment of aan die woord «beacon» in die opmerking herken. As dit af is, **skakel dit vanself aan** wanneer CW-seine op die spektrum gesien word (**Outomatiese CW-skimmer** in die instellings); as jy dit met die hand afskakel, bly dit af tot die volgende begin. Die blokkie **Skimmer CW** in die balk van die panadapter skakel dit aan of af (langsaan: oop kanale en gevonde roepseine); in **Impostazioni › Radio, keyer e audio… › Panadapter** (Instellings › Radio, keyer en klank… › Panadapter) is daar ook die aantal **kanale** en die **minimum SNR** (by verstek 10 dB, gemeet in die kanaal van ongeveer 100 Hz). Die dekodering hanteer seine van ongeveer 6 dB bo die ruis in 500 Hz goed; daaronder, of met sterk QSB en onreëlmatige handsleutel, kan dit karakters verloor of verkeerd lees: 'n roepsein met «?» in die band map is dalk verkeerd (dit is nie in MASTER.SCP nie, maar 'n soortgelyke een wel).

**Stemme in SSB.** Met die panadapter oop, in kompetisies met SSB, herken die program uit die spektrum waar iemand praat, sonder om na die stem te luister, en sit **SSB?** op die band map by daardie frekwensie. As die sein 1500 Hz breed word, word die frekwensie aan SSB toegeken: die merk word **SSB**, met die wydte langsaan, en op die spektrum sien jy die besette stuk. ’n Klik (of Ctrl+Op/Af) bring die radio daarheen, sonder om iets in die veld te skryf. Die merk sê nie wie dit is nie. Binne 500 Hz van ’n stasie wat reeds in S&P gewerk is en minder as ’n halfuur gelede gesien is, word dit grys, «forse IK2ABC» (dalk IK2ABC): Ctrl+Op/Af slaan dit oor, ’n klik gaan tog daarheen, want dit kan ’n ander een wees. Die grys word in die kieslys **Filters** afgeskakel. Dit vervaag 20 sekondes ná die laaste stem en kom terug as iemand weer praat. Dit word afgeskakel by **Filters › Merk stemme wat op die panadapter gesien word (SSB?)**; die sekondes word verander by **Instellings › Netwerk… › Band map**. Seine van ongeveer 6–10 dB bo die geraas en ’n spektrum van minstens 12 kHz breed is nodig; die frekwensie is reg binne ongeveer 100–200 Hz. Dit werk ook vanaf die panadapter van die VHF-module.

**RTTY-skimmer.** Met dieselfde vier bronne, in kompetisies met RTTY, vind dit die toonpare met 170 Hz skuif en dekodeer tot 8 stasies tegelyk teen 45,45 Bd. Die roepseine gaan na die band map volgens dieselfde reëls as dié van die CW-skimmer, met die opmerking «RTTY». Die frekwensie van die spot is dié van die **mark**: met een klik gaan die radio na die regte plek, in FSK sowel as in AFSK op LSB. Dit word apart aan- en afgeskakel met die blokkie **Skimmer RTTY**, in die balk van die panadapter of in die instellings.

**Die radio se spektrum met Kenwood en Yaesu.** Met die bron «Spettro della radio» (Radio se spektrum) wys die panadapter die radio se scope ook met hierdie modelle. CAT werk steeds soos voorheen.

- **Kenwood TS-890S en TS-990S oor die netwerk**: die LAN-verbinding is genoeg. Dit is die vinnigste pad.
- **Kenwood TS-890S en TS-990S oor USB**: jy het die gedeelde poort (interne brug) en 115200 baud nodig, in die radio en in die instellings. Die TS-890S stuur omtrent een lyn per sekonde: dit is goed genoeg om die band dop te hou, nie vir die skimmer nie. Die spektrum moet op die radio aan wees; skakel EXPAND op die TS-890S af.
- **Yaesu FT-710**: die spektrum kom deur dieselfde USB-kabel uit, maar FTDI se biblioteke **D2XX** en **LibFT4222** is nodig. Jy laai hulle van FTDI se webwerf af (hulle is nie by YA-CONTEST ingesluit nie) en tik die gids in by **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: FTDI-biblioteke). Stel **SCU-LAN10** in die radio op ON (OPERATION SETTING › GENERAL), skakel die radio af en weer aan, en trek dan die USB-kabel uit en prop dit weer in. Omtrent 11 lyne per sekonde kom in.
- **Yaesu FTDX10 en FTDX101**: die spektrum kom nie op die USB-kabel uit nie. 'n Adapter op die agterste ACC-sok is nodig, soos dié van MM5AGM se projek Yaesu_ACC_Spectrum. Kies sy poort in **Yaesu: porta dell'adattatore** (Yaesu: adapter se poort): dit verskil van die CAT-poort. 25 lyne per sekonde kom in; van die FTDX101 sien jy die ontvanger Main.
- **Yaesu FTX-1 en FT-991**, **Kenwood TS-590**: hulle stuur nie die spektrum na die rekenaar nie. Die netwerkkassie SCU-LAN10 word nie ondersteun nie.

> ⚠ Waarskuwing: hierdie bronne is met gesimuleerde radio's getoets en, vir Yaesu, met opnames van regte radio's, nog nie met 'n gekoppelde radio nie. Kontroleer dat 'n sein met 'n bekende frekwensie op die regte plek val.

**CW-skimmer vanaf die scope (beta).** Vir radio's wat die spektrum wys maar dit nie laat hoor nie, soos die IC-7300. Sonder 'n SDR lees dit die CW uit die lyne van die scope: Icom met die scope oor USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom oor die netwerk, IP-TRX-CTRL of die Kenwood- en Yaesu-radio's hierbo gelys. Kies die bron «Spettro della radio» (Radio se spektrum): die skimmer skakel homself aan wanneer die spektrum wyer as 3 kHz is, en word afgeskakel met die blokkie **Skimmer CW dallo scopio (beta)** (CW-skimmer vanaf die scope (beta)). Met die Icoms oor USB het jy die gedeelde poort (interne brug) en 115200 baud nodig, en in die radio moet **CI-V USB Port** op «Unlink from [REMOTE]» staan. Met DeepCW is die hoogste leesbare spoed omtrent een woord per minuut vir elke lyn per sekonde (met 25 lyne omtrent 25 woorde per minuut); met die klassieke dekodeerder, die enigste op Windows 7, omtrent die helfte. Langs die blokkie staan hoeveel lyne per sekonde inkom en die hoogste spoed.

**SDR op die radio se IF-uitgang.** Sommige radio's het 'n IF-uitgang vir 'n SDR: die Elecraft K3 op 8215 kHz. Kies SDRplay of ExtIO as bron, merk **SDR sulla presa IF della radio** (SDR op die radio se IF-uitgang) en tik die frekwensie in by **IF della radio (kHz)** (Radio se IF (kHz)). Die SDR bly op die IF staan, selfs wanneer jy QSY: die program bereken self die werklike frekwensies. 'n Klik op die spektrum skuif die radio met die regte verskil, en die skimmers se spots het die stasies se werklike uitsaaifrekwensie.

- **Verso dello spettro sulla IF** (Rigting van die spektrum op die IF): as 'n stasie hoër as die radio onder vertoon word, kies die teenoorgestelde rigting;
- **Tara qui** (Kalibreer hier): die radio skuif die IF effens met die modus en die filter. Stem noukeurig in op 'n sterk stasie (in SSB en RTTY 'n draer, op nulklop) en druk **Tara qui** in die balk van die panadapter: die program meet die verskil en stoor dit vir daardie modus. Die regstellings kan ook met die hand in die instellings ingetik word.

**12 kHz-IF van die Icoms (beta).** Die IC-7300, IC-7300MK2, IC-705 en IC-9700 kan op die USB-kabel 'n IF op 12 kHz in plaas van die klank stuur. Met die bron «IF 12 kHz di una Icom sul cavo USB» (12 kHz-IF van 'n Icom op die USB-kabel) sien en dekodeer jy omtrent 10 kHz rondom die radio. Hierdie uitset kom ná die filter, wat in CW smal is: daarom ontvang die radio in **AM** en gaan by elke boodskap terug na **CW**, en dan weer na AM. Die boodskap begin dus met 'n klein vertraging. Die CW word op die PC se oorfone geluister, nie op die radio nie. Wanneer jy CW verlaat of die panadapter toemaak, is die radio weer soos dit was.

**Die IF skakel aan en af met die modus.** Wanneer jy na CW gaan, lees die program in die radio of die USB-uitset reeds op IF is en verander dit net as dit nodig is. Wanneer jy CW verlaat, stel dit dit terug na oudio (AF) en kontroleer of die radio dit gedoen het. Terug in CW skakel die IF vanself weer aan. As die program sleg toegemaak het en die radio in AM gebly het, stel dit dit by die volgende begin terug na CW en sê so. Met **Icom IF 12 kHz: anche in RTTY (beta)** geld dit alles ook vir RTTY.

**Wie jou in split roep.** Op HF, in RUN en met split aan, wys die kolom **Elenco** van die panadapter wie jou roep: roepsein, frekwensie en sterkte. Eers die vermenigvuldigers en nuwes; dié wat reeds gewerk is, staan grys onderaan. Met 'n klik luister jy daar en die roepsein gaan in die veld; uitsending bly waar dit is. Die skimmer moet aan wees.

**Die radio se klank.** Dit wys net die filter se omtrent 3 kHz. Dit is die terugvalopsie wanneer al die ander ontbreek; daar werk die klankskimmer (hoofstuk 7).

**As die gekose bron ontbreek of ophou**, skakel die panadapter vanself na die terugvalopsie oor. Wanneer die bron terugkom, laat weet die program jou en stop die panadapter: druk **Riapri con…** (Heropen met…) in die balk wanneer dit jou pas.

> ⚠ Waarskuwing: die IF-uitgang en die 12 kHz-IF is net met gesimuleerde seine en radio's getoets. Gaan by die eerste proef na dat 'n stasie met 'n bekende frekwensie op die regte plek val.

As die venster gesluit word, skakel die SDR af, tensy dit vir CW nodig is.

### IC-7610: I/Q vanaf die USB 3-poort vir panadapter en skimmer

Die IC-7610 het agter 'n **USB 3**-aansluiting wat die I/Q van die ontvanger stuur: 1,92 miljoen monsters per sekonde, dit is ongeveer **±960 kHz** rondom die frekwensie van die radio. YA-CONTEST kan dit in plaas van 'n SDRplay gebruik as bron vir die **panadapter** en die **CW- en RTTY-skimmers**: dieselfde spektrum, waterval, spot-etikette, klik = QSY, regsklik = split, zoom. Op HF sien jy amper 'n hele band; op VHF, met die radio op die IF van 'n transverter, wys die skaal die ware frekwensies (144 MHz, nie 28 MHz nie) danksy die transverter van die radio (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Instellings › Radio, keyer en klank… › Transverter › Tabel per band…)). Met die IC-7610 werk die skimmers oor ongeveer ±200 kHz rondom die frekwensie van die radio (hulle I/Q word tot 480 kS/s verminder om die rekenaar nie te belas nie). Die CW-kanaal in diversity bly slegs vir die SDRplay.

**Wat nodig is.**

- Die **D3XX-drywer van FTDI** (die USB 3-aansluiting van die IC-7610 is 'n FTDI FT60x-skyfie, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Die gebruiker installeer dit van die FTDI-webwerf (bladsy «D3XX drivers»): op Windows FTD3XX.dll, op Linux libftd3xx.so, op macOS libftd3xx.dylib. **Dit is nie by YA-CONTEST ingesluit nie** en die program laai dit net as dit daar is; daarsonder sê die IC-7610-panadapter dat dit ontbreek en die res van die program werk soos altyd. Icom versprei die drywer ook in sy I/Q-pakket vir HDSDR (moet met die geïnstalleerde weergawe nagegaan word).
- 'n **Goeie USB 3-kabel** wat **direk** aan die rekenaar gekoppel is, sonder hub. As die toestel ná 'n ruk verdwyn, koppel die kabel weer of skakel die radio af en weer aan.
- Die CAT van die radio soos altyd gekoppel (USB 2, LAN of COM): die middel van die spektrum is die frekwensie wat via CAT gelees word.
- Geen ander program (HDSDR of soortgelyk) mag terselfdertyd die I/Q-poort oop hou nie.

**Instellings** (**Impostazioni › Radio, keyer e audio… › Panadapter** (Instellings › Radio, keyer en klank… › Panadapter)):

- **Sorgente I/Q** (I/Q-bron): kies **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: D3XX-biblioteek): leeg = soek die biblioteek in die standaardpaaie; anders die lêer (bv. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) of die vouer wat dit bevat. Langsaan staan of die biblioteek gevind is;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: verskuiwing van die middel (Hz)) en **IC-7610: spettro invertito** (IC-7610: omgekeerde spektrum): sien hieronder.

Wanneer die panadapter oopmaak, maak YA-CONTEST die USB 3-aansluiting oop, skakel die I/Q-uitset van die radio aan (CI-V-opdrag 1A 0B 01) en skakel dit altyd af by die sluiting (1A 0B 00), ook wanneer die program verlaat word. As die radio nie daar is nie of die kabel losraak, skryf die panadapter dit en probeer self elke 3 sekondes weer. Wanneer die radio frekwensie verander, volg die middel van die spektrum dit en die waterval skuif sywaarts in plaas daarvan om van voor af te begin.

**Om by die eerste toets met die radio na te gaan.** Twee dinge kon nie sonder 'n IC-7610 getoets word nie:

1. **Waar die middel is.** YA-CONTEST beskou die frekwensie van die radio wat via CAT gelees word (VFO MAIN) as die middel van die I/Q. Stem af op 'n bekende sein ('n baken, 'n draer van die kalibreerder, 'n CW-stasie op nul-slag) en kyk of die oranje lyn van die radio op die sein val. As die sein met 'n vaste hoeveelheid verskuif lyk, skryf die verskil in **spostamento del centro (Hz)** (verskuiwing van die middel (Hz)) (positief as die middel van die I/Q bo die frekwensie van die radio is). Kyk ook of die I/Q die MAIN- of die SUB-ontvanger volg en die frekwensie wat die radio wys (byvoorbeeld in CW of met die RIT); as dit die SUB volg, hou die werkfrekwensie op die MAIN.
2. **Omgekeerde spektrum.** Verhoog die frekwensie van die radio met 'n paar kHz: die seine op die spektrum moet na links skuif. Of stel die radio 'n paar kHz onder 'n bekende sein: dit moet regs van die oranje lyn verskyn. As dit andersom is, merk **spettro invertito** (omgekeerde spektrum).

**Linux: toestemmings op die USB-toestel.** Sonder toestemmings verskyn die IC-7610 maar dit maak nie oop nie (die panadapter sê so). Skep as administrateur die lêer `/etc/udev/rules.d/60-ic7610.rules` met 'n reël wat toegang aan die groep van jou gebruiker gee, nie aan almal nie (geen `0666` nie):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Dan `sudo udevadm control --reload-rules && sudo udevadm trigger`, kontroleer dat jy in die groep is (`groups`; indien nie: `sudo usermod -aG plugdev $USER` en meld weer aan) en koppel die kabel weer. In plaas van `plugdev` kan jy 'n eie groep gebruik waaraan net jou gebruiker behoort.

> ℹ Nota: Die protokol van die USB 3-aansluiting (CI-V-opdragte op pyp 0x02, antwoorde op 0x82, 16-bis I/Q op 0x84) is dié wat deur ic7610ftdi van Christoph Berg DF7CB gedokumenteer is (MIT-lisensie). Met YA_FAKE_IC7610=1 in die omgewing gebruik die IC-7610-panadapter 'n gesimuleerde radio, om die koppelvlak sonder radio te probeer.

### Transverter

In **Impostazioni › Radio, keyer e audio… › Transverter** (Instellings › Radio, keyer en klank… › Transverter):

- **Tabella per banda…** (Tabel per band…): sê op watter bande die radio met die transverter werk, en met watter ossillator (hieronder). Die radio werk op die tussenfrekwensie (bv. 28 MHz) en die transverter bring dit na die band (bv. 144 MHz met 'n ossillator op 116 MHz). Die program wys, log en stuur die ware frekwensie na die cluster; wanneer jy frekwensie verander (bandmap, roepseinveld, makro's) ontvang die radio die regte tussenfrekwensie.
- **SDR sulla IF della radio** (SDR op die IF van die radio) (by verstek aan): die SDR wat aan die tussenfrekwensie van die radio se transverter gekoppel is, doen dieselfde aftrekking, RF − ossillator: met 144,350 MHz en 'n ossillator op 116 MHz gaan die SDR na 28,350 MHz, nie na 144,350 nie.
- **Sull'SDR** (Op die SDR): 'n SDR wat agter sy eie transverter ontvang (het voorrang bo die blokkie hierbo).
- **Oscillatore sopra** (Ossillator bo): vir transverters waar die ware frekwensie ossillator min IF is. In die tabel per band is dit die blokkie **sopra** (bo).

### Tabel per band: transverter, versterker en PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Instellings › Radio, keyer en klank… › Transverter › Tabel per band…) het een ry vir elke band. Wanneer jy van band verander, geld die regte ry vanself. 'n Band waaraan jy nie raak nie, werk soos altyd: radio direk, versterker en algemene PTT-tye.

| Kolom | Wat dit doen |
|---|---|
| Radio | direk, of met die transverter |
| Oscillatore (MHz) (Ossillator (MHz)) | die ossillator van daardie band se transverter (bv. 116 vir 144 MHz vanaf 28 MHz) |
| sopra (bo) | die ossillator is bo: die ware frekwensie is ossillator min IF |
| ampli (versterker) | nie gemerk nie = op daardie band werk die versterker nie |
| W max (W maks) | maksimum drywing uit die radio: 'n herinnering wanneer jy op die band aankom, vanaf die program of die paneel van die radio, en by die koppeling. Die program stel dit nie |
| ritardo PTT (ms), coda PTT (ms) (PTT-vertraging (ms), PTT-nasleep (ms)) | leeg = die algemene |
| preampl. sul palo (voorverst. op die mas) | die PTT bly voor die sein minstens so lank gesluit as die **Ritardo minimo col preamplificatore** (Minimum vertraging met die voorversterker) |

Die **Ritardo minimo col preamplificatore** (Minimum vertraging met die voorversterker) is bo in dieselfde venster: 200 ms by verstek, van 50 tot 1000. Dit geld vir CW, stem, RTTY en digitale modusse. As die radio met daardie ossillator na 'n onmoontlike frekwensie sou moes gaan, sê die program dit, saai nie uit nie en verander niks: frekwensie, modus en roepsein bly soos voorheen. Dit geld ook vir spots, skeds en die QSO's «Da finire» (Om te voltooi).

**Twee bande met dieselfde tussenfrekwensie** (byvoorbeeld 432 met ossillator 404 en 1296 met 1268, albei vanaf 28 MHz): van die een na die ander bly die radio staan, maar versterker en SO2R-toestel volg die ware band. As die versterker na STBY moet gaan, verander antennas en transverters wat deur die SO2R-toestel beheer word eers ná die bevestiging. As die bevestiging nie kom nie, lees jy «L'amplificatore non conferma lo STBY: antenne e transverter (SO2R) restano sulla banda di prima. Non trasmettere» (Die versterker bevestig nie STBY nie: antennas en transverter (SO2R) bly op die vorige band. Moenie uitsaai nie).

### Bakens

In **Impostazioni › Radio, keyer e audio…** (Instellings › Radio, keyer en klank…) blokkeer die blokkie **Beacon** (Baken) (by verstek aan) uitsending in die bakensegmente: 144,400–144,500, 432,400–432,490 en 1296,800–1296,994 MHz (ware frekwensie, ook met die transverter). Jy kan daarheen gaan luister om die frekwensie te toets; as jy probeer uitsaai (makro's, CW, stem, TUNE) verskyn 'n waarskuwing en die radio gaan nie oor na uitsending nie.

### PTT en vertragings

| PTT | Hoe |
|---|---|
| cat | CAT-opdrag aan die radio |
| dtr / rts | lyn van die **Porta PTT** (PTT-poort); leeg = die CW-poort as die CW op DTR/RTS is (bv. DTR = CW, RTS = PTT), anders die CAT-poort |
| vox | geen opdrag van die program nie |

| Vertraging | Verstek | Wat dit doen |
|---|---|---|
| Ritardo PTT → CW (Vertraging PTT → CW) | 50 ms | wagtyd tussen PTT en eerste CW-teken (radio en aflos van die versterker) |
| Ritardo PTT → RTTY (Vertraging PTT → RTTY) | 150 ms | mark-toon (AFSK) of PTT aan op die mark (FSK) voor die eerste karakter |
| Ritardo PTT → voce (Vertraging PTT → stem) | 100 ms | in die makrovenster; net die deel waarvoor die PTT nog nie gewag het nie, tel |
| Coda del PTT (PTT-nasleep) | 30 ms | die PTT bly aan ná die einde van die boodskap |

Vertraging en nasleep kan band vir band verander word in die **Tabella per banda…** (Tabel per band…); waar die voorversterker op die mas is, sak die vertraging nie onder die gekose minimum nie.

**PTT nie losgelaat nie.** Radiofrekwensie in die USB-kabel, of die CAT wat wegval terwyl jy uitsaai, kan die radio in uitsending laat. As die program vra om na ontvangs terug te gaan en geen bevestiging kry nie, verskyn langs die frekwensie in rooi **«PTT non rilasciato: controlla la radio»** (PTT nie losgelaat nie: kontroleer die radio) en word die opdrag elke sekonde herhaal solank die radio antwoord; **Esc** probeer dadelik weer. Die teks verdwyn vanself. As dit dikwels gebeur, sit ferriete op die kabels.

**Maksimum uitsendtyd** (by verstek 120 sekondes, hoofstuk 15): as 'n boodskap of die PTT wat die program beheer langer in die lug bly, stop die uitsending, outomatiese CQ ingesluit; 'n waarskuwing kom 10 sekondes vooraf. Die telling begin oor by elke boodskap en by elke karakter wat regstreeks getik word. Die mikrofoon en die radio se eie sleutel word nie aangeraak nie.

**Waghond.** Saam met die program begin 'n tweede YA-CONTEST-proses, sonder 'n venster. As die program omval of met geweld toegemaak word terwyl dit uitsaai, bring die waghond die radio dadelik terug na ontvangs; as die program vashaak, doen hy dit ná 5 sekondes. Tydens ontvangs doen hy niks nie, en hy sluit saam met die program. Met 'n seriële poort en 'n program wat heeltemal vasgehaak het, kan hy eers ingryp nadat jy die program vanuit Taakbestuurder toegemaak het. Met IP-TRX-CTRL sorg die bediener daarvoor.

> ⚠ Waarskuwing: Hierdie beskermings is nie met regte radio's getoets nie, en kan niks doen as die radio nie meer na die rekenaar luister nie: hou die skakelaar van die radio of van die versterker byderhand.

### TUNE

Die knoppie **TUNE** saai 'n draergolf uit vir die sekondes van **TUNE (secondi)** (TUNE (sekondes), verstek 5, van 1 tot 60). Druk weer TUNE, of Esc, om te stop. Tydens 'n boodskap begin TUNE nie; 'n CW-makro op DTR/RTS wat tydens die TUNE gedruk word, begin aan die einde daarvan.

| Modus | Wat uitgesaai word |
|---|---|
| CW, SSB | die radio skakel oor na CW met die sleutel af; met die klank-keyer 'n aanhoudende toon op die CW-toonhoogte, die radio bly in SSB |
| net CW via CAT | vaste draergolf in RTTY, op die mark, met die PTT |
| RTTY | in AFSK net die mark-toon; in FSK die PTT aan met die lyn in rus op die mark |

Ná die instem keer die radio terug na die vorige modus.

### Versterkers

Afdeling **Amplificatore** (Versterker) van die radiovenster:

| Model | Verbinding |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM serie S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, of netwerk |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, of netwerk |
| FlexRadio PowerGenius XL | netwerk |

Die status verskyn in die balk onder: OPER/STBY/TX, band, drywing, SWR, temperatuur en 'n moontlike fout (met ⚠, in alarmkleur). **Klik** op die status: OPER/STBY. **Ctrl+klik**: herstel van die alarms. Met **Banda automatica** (Outomatiese band) volg die versterker die band van die radio, nooit tydens die uitsending nie. Met 'n SPE Expert maak **regsklik** sy paneel oop.

**Pannello SPE Expert** (SPE Expert-paneel; Impostazioni › Pannello SPE Expert…, d.w.s. Instellings › SPE Expert-paneel…): OPER, STBY, TUNE, antenna, inset, drywing L/M/H, skermlig, afskakeling, en die meters: drywing, SWR van die antenna en voor die ATU, spanning, stroom, temperature. Tydens uitsending werk net STBY en die lig; TUNE net in STBY. As die versterker nie die uitwerking van 'n knoppie wys nie, sê die program dit en herhaal dit nie: kyk op die vertoonskerm. Met die Taurus 1.0K is daar net OPER/STBY, lig en meters. Dit word verwyder met **Pannello SPE Expert** (SPE Expert-paneel) in die afdeling Amplificatore (Versterker).

**Accendi…** (Skakel aan…) skakel die Expert vanaf die rekenaar aan, net met die USB-kabel, ná 'n bevestiging. Nie oor die netwerk nie, nie met RS-232 nie, nie met die Expert 1K-FA of die Taurus 1.0K nie.

> ⚠ Waarskuwing: Die aanskakeling vanaf die rekenaar is nog nooit op 'n regte versterker getoets nie.

> ⚠ Waarskuwing: Die protokolle van die versterkers is getoets met simulators wat op die amptelike dokumente gebou is, nie op 'n regte versterker nie. Besonderhede in `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Bande van die versterker

Die versterker werk slegs op die **toegelate** bande: dié wat die model dek, min dié wat jy uitsluit in **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Instellings › Radio, keyer en klank… › Versterker › Bande uitgesluit vir die versterker) (byvoorbeeld 6 m sonder antenna, of 60 m as jy nie die versterker daar wil hê nie: op die Italab gaan 60 m deur die 40 m-filter en dit is jou keuse). Ook 'n band sonder die merkie **ampli** (versterker) in die **Tabella per banda…** (Tabel per band…) is uitgesluit.

| Model | Bande gedek |
|---|---|
| ACOM S-reeks, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, 60 m ingesluit |
| ACOM 2000A | 160–10 m, sonder 60 en 6 m |
| PowerGenius XL | 160–6 m, sonder 60 m |

Wanneer die radio na 'n band gaan wat nie toegelaat is nie, volgens **Fuori dalle bande ammesse** (Buite die toegelate bande):

- **STBY automatico** (Outomatiese STBY) (verstek): die versterker gaan na STBY en daar word sonder hom uitgesaai; geen bandopdrag na daardie band nie. Voor elke uitsending van die program (CW, RTTY, stem, CW-sleutelbord) wag die program totdat die versterker die STBY bevestig: as hy dit nie binne een sekonde bevestig nie, saai dit nie uit nie. Ook op 'n toegelate band wag dit tot een sekonde lank dat die versterker die band bevestig: as hy dit nie bevestig nie, sit die program hom in STBY en saai net met die radio uit.
- **Blocca la trasmissione del programma** (Blokkeer die program se uitsending): geen PTT totdat jy terug is op 'n toegelate band nie.
- **Solo avviso** (Slegs waarskuwing).

Met **Rimetti OPER** (Herstel OPER) gaan die versterker vanself terug na OPER wanneer jy na 'n toegelate band terugkeer, maar slegs as die STBY deur die program gestel is, sonder alarms en nadat die versterker die regte band bevestig het. Nooit band-, STBY- of OPER-opdragte terwyl uitgesaai word nie. 'n Bandwisseling of 'n STBY wat tydens uitsending gevra word, gaan uit sodra die radio weer ontvang.

Die kompetisiebande **blokkeer** die versterker **nooit** nie: buite die kompetisie werk jy ook vir sertifikate, WARC en 60 m ingesluit. Met **Avvisa quando la banda non è del contest aperto** (Waarsku wanneer die band nie van die oop kompetisie is nie) verskyn slegs 'n waarskuwing.

> ⚠ Waarskuwing: Die program beheer slegs die uitsendings wat deur hom gaan. Voetskakelaar-PTT, VOX of 'n sleutel aan die radio gekoppel, en versterkers wat die radio self volg (CAT, BCD, Flex), ontsnap die beheer: die program kan die versterker slegs op STBY stel. Ná 'n bandwisseling, wag totdat jy STBY lees voordat jy die PTT druk. Vir 'n veilige blokkering is hardeware nodig (byvoorbeeld die INHIBIT-lyn van die KPA500 en die KPA1500).

#### ACOM 2000A: opwarming, hoogspanning en «antwoord nie»

By aanskakeling warm die buise van die 2000A vir **2 en 'n half minuut** op (ACOM-handleiding, afd. 4.1; minder as jy dit binne 'n minuut ná afskakeling weer aanskakel). Gedurende hierdie tyd bly die versterker in STBY en word slegs met die radio uitgesaai.

- In die onderste balk verskyn **RISCALDAMENTO 2:13** (OPWARMING 2:13) met die aftelling. Die telling begin by die versterker se boodskap «aanskakeling voltooi», of by die aanskakelpuls wat die program gestuur het.
- **OPER bly geblokkeer** totdat die versterker die hoogspanning bevestig: boodskap «HV ON», oorgang na OPERATE, of 'n meting van die hoogspanning bo 1000 V. As die telling nul bereik sonder bevestiging, wys die balk **RISCALDAMENTO: attesa alta tensione** (OPWARMING: wag vir hoogspanning) en OPER bly geblokkeer. 'n Klik op OPER wys die rede.
- As die program aan 'n 2000A koppel wat reeds aan is, kom die hoogspanning binne 'n paar sekondes uit die metings (die paar «pl» in die standaardmetings). Totdat dit aankom, wys die balk **HV non confermata** (HV nie bevestig nie).
- Ná afskakeling (opdrag of knoppie van die afstandbeheer) verskyn **RAFFREDDAMENTO** (AFKOELING) met die minute wat verloop het: die waaiers draai totdat die versterker self afskakel.

**Amplificatore non risponde: è acceso?** (Versterker antwoord nie: is dit aan?) As die versterker (ACOM S of 2000A) vir 5 sekondes niks stuur nie, verskyn hierdie waarskuwing. As die program dit kan aanskakel (DTR/RTS-lyne, by verstek albei), het die waarskuwing die knoppie **Accendi** (Skakel aan): dit stuur die puls op die poort se DTR/RTS-lyne (3 sekondes vir die 2000A, 1 vir die S). Die 2000A se protokol het geen aanskakelopdrag nie: 'n kabel wat DTR/RTS na die aanskakelinset bring, is nodig. Solank die versterker stil is, skakel 'n **klik op die status** van die versterker dit ook aan in plaas van OPER/STBY te wissel. Ná 'n beveelde afskakeling verskyn die waarskuwing nie, maar die klik om aan te skakel bly.

**Foutboodskappe van die 2000A.** Die versterker stuur foute as 'n nommer (Exx) en 'n parameter. Nóg die protokol nóg die amptelike handleiding sê met watter teks elke nommer ooreenstem, dus wys die balk «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Fout Exx (parameter yy): die boodskap is op die skerm van die ACOM-afstandbeheer). Die ware teks is op die skerm. Hieronder die boodskappe van tabel 8-1 van die ACOM 2000A-handleiding (Julie 2020), vertaal, met die aanbevole oplossing. Die waarskuwings V1–V4 (verwyder aandrywing, aandrywing te hoog, gebruikersdata verlore, batterywaarskuwing) het reeds hul naam.

| Boodskap op die skerm | In Afrikaans | Wat om te doen |
|---|---|---|
| ADC - OVERFLOW | A/D-omsetter buite skaal | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | fout in die antennabeheereenheid | kontroleer die kabel tussen die INTERFACE-aansluiting en die antenna-eenheid |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | antennarelê gesluit (of oop) wanneer dit nie behoort te wees nie | CTR |
| ARC FAULT | ontlading (boog) | probeer weer; kontroleer kabel, skakelaar, antenna en grond (los kontakte, isolasie) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | outomatiese beskerming: aandrywing verwyder | die aandrywing is nie binne 10 s ná «REMOVE AND REDUCE DRIVE POWER» verwyder nie |
| BAND SWITCH SYSTEM MALFUNCTION | fout in die bandskakelaar | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | fout of voorspanning te laag | SP5; CTR |
| CAT CONNECTION FAULT | fout in die CAT-verbinding | kontroleer die CAT-kabel en die CAT-instellings van versterker en radio |
| COVER INTERLOCK OPEN | veiligheidskakelaar van die deksel oop | kontroleer die deksel; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF teenwoordig op die verkeerde tyd | drywing geïnduseer deur 'n nabye sender? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | aandryffrekwensie buite bereik | kontroleer die radio se frekwensie; SP5 |
| DRIVE POWER TOO HIGH | aandrywing te hoog | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | oormatige skermrooster- / anodestroom | RPA |
| FREQUENCY VIOLATION | frekwensie nie toegelaat nie | die handelaar se aktivering vir daardie band is nodig (lisensie) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | uitlaatlug van die voorste / agterste buis te warm | luginlate (agter) en uitlaat (bo die buise) oop; RPA |
| G1: EXCESSIVE GRID CURRENT | oormatige beheerroosterstroom | RPA |
| G2: CURRENT TOO HIGH | skermroosterstroom te hoog | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | fout in die skermroosterkring | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | skermroosterspanning te hoog / laag | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | gloeidraadstroom / -spanning buite perke | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | gloeidrade aan voordat die wagtyd begin het | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | hoogspanning te hoog / laag | RETE |
| HV TOO LOW AT POWER ON | hoogspanning te laag by aanskakeling | kontroleer die transformator se aansluiting (ACOM-handleiding, afd. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | skermrooster- / beheerrooster- / anodestroom teenwoordig wanneer dit nul moet wees | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | insetrelê gesluit wanneer dit oop moet wees | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | fout in die LOAD- / TUNE-kapasitor | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | gestoorde data verlore: kontroleer die battery | ACOM-handleiding, afd. 8.2 |
| LOW BATTERY DATA IS IN DANGER | battery pap, data in gevaar | ACOM-handleiding, afd. 8.2 |
| LOW AIRFLOW | onvoldoende lugvloei | luginlate oop; RPA |
| LOW GAIN | lae wins | RPA; kontroleer die kabel tussen die radio se uitset en die versterker se inset |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | konflik in die mikroverwerker / fout in die QSK | SP5 (vir die QSK ook CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | motorspanning te hoog / laag | RETE (te laag: kontroleer ook die transformator) |
| REFLECTED POWER TOO HIGH | weerkaatste drywing te hoog | kontroleer kabel, skakelaar, antenna en grond; stel die antenna vir minimum SWR of gebruik 'n tuner; probeer 'n ander antenna; RF geïnduseer deur 'n nabye sender? |
| REMOVE AND REDUCE DRIVE POWER | verwyder en verminder die aandrywing | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF op die anode / rooster wanneer dit nul moet wees | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | skermspanning teenwoordig voor die einde van die wagtyd | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | interne voeding buite perke | RETE |

Afkortings: **SP5** = skakel die versterker vir 5 minute af en probeer weer; **RPA** = verminder die radio se aandrywing en doen AUTO TUNE; **RETE** = kontroleer die netspanning en dat dit met die spanningskeuseskakelaar ooreenstem; **CTR** = kontroleer die beheerkabel van die radio na die KEY-IN-inset.


### Rotors

Een tot vier rotors, in **Instellings › Antennarotors…**. Die rotor wat in vorige weergawes opgestel is, word vanself rotor 1. Sonder rotors bly die hoofvenster soos dit was.

| Tipe | Verbinding |
|---|---|
| YA-ROT op hierdie rekenaar | UDP-opdragte op poort 12000 en teruggestuurde posisie op 12001 (in YA-ROT moet die «PstRotator»-luister aktief wees) |
| YA-ROT-bediener op die netwerk | rotctld-protokol: poort 4533 vir die eerste rotor, 4534 vir die tweede… |
| Afgeleë stasie (IP-TRX-CTRL) | rotor 1–4 van die bediener, of almal saam, op dieselfde verbinding as die radio (bediener 0.6.5 of later) |
| Hamlib | Hamlib-model van die rotor en poort |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | seriële poort |
| PstRotator | UDP-opdragte (verstek 127.0.0.1:12000) |
| N1MM-formaat | UDP, poort 12040 |

**Vir elke rotor**: naam, kleur (wyser en lob op die kaart), **bande wat bedien word** (geen merkie = almal), breedte van die lob, tweerigtingantenna, korreksie van die lesing, **afwyking** vir wanneer hulle saam gedraai word (180 = antenna agterstevoor gemonteer), elevasie (as die rotor dit het). Die **spoedhelling** laat die rotor sag begin en stop: 50% van die spoed, dan 75%, dan 100%, en die omgekeerde voor aankoms, met die sekondes van elke deel na keuse. Dit werk met die Yaesu GS-232B en met rotctld (YA-ROT server): die ander beheerders het geen spoedopdrag nie. Die lob dien vir die kaart, vir die waarskuwing «buite die bundel» en vir die outomatiese draai; van 50 MHz af op, met die VHF-module oop, geld die breedte per band wat in die module ingevul is.

**Paneel.** Een reël onder die radiostrook: links die rotor wat beheer word (**Almal** = dié van die band in gebruik; as jy van band verander, keer dit terug na Almal en geen antenna beweeg nie), die grade om met die hand in te tik (met elevasie: `120/35`), **±°** (treë van 1, 2, 5 en 10 grade in albei rigtings: opeenvolgende klikke word bymekaargetel), **→ DX**, **LP** (lang pad), **⟲** en **⟳** (vry draai) en **STOP**; dan 'n blok per rotor met die kompasroos, die posisie, die bestemming en, as daar meer as een is, sy eie **→ DX** en **STOP**. As geen rotor die band in gebruik bedien nie, sê die paneel dit. Dit word op die oortjie **Opsies** afgeskakel. Met die **vry draai** draai die antenna in daardie rigting tot jy STOP druk, of tot die eindpunt of die rand van 'n verbode sektor; 'n rotor wat sy posisie aangee, is nodig. Van 50 MHz af op verskyn langs STOP die waarskuwing wanneer die getikte stasie buite die bundel is, of die rigting wat die VHF-module aanbeveel: **Draai** bring die antenna daarheen. As **Sterk wind** in die opsies aan is (by verstek is dit af), lees die program elke kwartier die wind van Open-Meteo en stel bo die drempel voor om die antenna in lyn met die wind te draai; dit beweeg dit nie vanself nie. As die luistertoer van die VHF-module stop omdat jy die antenna op 'n ander manier gedraai het, verskyn **Toer gepouseer** met **Hervat** en **Terug na …°**: die antenna beweeg net met die klik.

| Sleutel | Wat dit doen |
|---|---|
| Alt+L / Alt+Shift+L | draai die rotors van die band na die stasie in die roepseinveld / lang pad |
| Ctrl+Shift+B | **stop alle rotors** |

Ná 'n **STOP** sê die program «fermo» (gestop) net wanneer dit sien dat die antenna stilstaan. As die STOP nie aankom nie, herhaal dit die opdrag twee minute lank en sê dit vir jou; as die antenna ná drie STOP's nog draai, sny die beheerder se krag af. EasyComm I het nie 'n STOP-opdrag nie.

**Verbode sektore.** Word een per reël geskryf, in grade en kloksgewys, met 'n naam as jy wil: `120-150 tetto del vicino`. 'n Tweede reeks grade op dieselfde reël, of 'n naam met twee getalle daarin wat deur 'n koppelteken verbind is (`casa 12-14`), word geweier. Die vorige manier, sonder name en met die kommapunt (`300-20; 90-110`), is steeds goed. Hulle is in rooi op die kompasrose en op die kaart te sien (word op die oortjie **Opsies** afgeskakel), en die luistertoer slaan die haltes oor wat daarin val. Die rotor gaan nie daarheen nie en kies, as dit direk beheer word, 'n pad wat nie daardeur gaan nie; as daar nie een is nie, beweeg dit nie en die program sê watter sektor dit verhinder. Met YA-ROT, PstRotator, die N1MM-formaat en die afgeleë bediener word net die bestemming gekontroleer, want hulle besluit self oor die pad.

**Veiligheid.** As die rotor 'n opdrag kry maar die posisie 10 sekondes lank nie verander nie, of as dit langer as 120 sekondes draai, stop die program dit en waarsku (**Rotor vasgeval** en **Langste draai**, 0 = kontrole af). Dit vereis 'n rotor wat sy posisie meld.

Ná 'n veiligheidstop beweeg outomatiese draai, Maan en luistertoer daardie rotor nie meer voordat jy dit die eerste keer self met die hand gedraai het nie; die STOP is nie genoeg nie. Die program herinner jou daaraan: «Rotore …: fermato per sicurezza. Prova prima a girarlo a mano» (Rotor …: vir veiligheid gestop. Probeer dit eers met die hand draai).

As die rotor glad nie begin draai nie, kon die opdrag verlore gegaan het: die program herhaal dit twee keer, met 'n waarskuwing, voordat dit die rotor stop. Die totale tyd voor die stop bly dieselfde.

> ⚠ Belangrik: Die STOP en die kontroles van die program vervang nie die rotor se eindskakelaars nie.

**Outomatiese draai** (oortjie **Opsies**): dit word afsonderlik vir HF, vir 50 en 70 MHz en van 144 MHz af op gekies, tussen **nooit**, **slegs buite die bundel** en **altyd**. Op HF is die verstek **nooit**, en wie dit voorheen aangeskakel het, kry dit van 50 MHz af op. As die lokator van die stasie in die roepseinveld bekend is (getik, uit die call history of uit die KST-klets), draai die rotor ná 1,2 sekondes sonder tik na dit; dit beweeg nie vir verskille onder 3° nie. Terwyl jy CQ roep (RUN), draai dit nooit vanself nie, op geen band nie: «buite die bundel» verskyn met **Draai** (op HF net as die outomatiese draai vir daardie band aan is). Terwyl jy uitsaai, ook met die PTT met die hand gedruk, begin dit nie. Ná 'n STOP of 'n opdrag met die hand (grade, **→ DX**, vry draai) begin die antenna nie weer vanself vir daardie stasie nie, nie eens as jy die roepsein regstel nie: die paneel skryf «… è a 45°: fuori dal fascio» (… is by 45°: buite die bundel) met **Draai**, en die outomatiese draai gaan by die volgende stasie voort. Dit begin ook nie vir 'n stasie wat uit die QSO's «Da finire» (Om te voltooi) teruggehaal is nie. Van 50 MHz af op, sonder lokator, bly die rigting onbekend. In kompetisies via die Maan draai dit nooit vanself nie: daar is **Maan** in die rotorpaneel. Met een klik volg die antenna die Maan, in azimut en, as die rotor dit het, in elevasie, en skuif elke 2° (die stap en die minimum elevasie is in die opsies); as die Maan laag is, wag dit tot sy styg. STOP, of enige ander opdrag aan die rotor, skakel die volging af. Die knoppie verskyn in kompetisies met EME of MOON in die naam, soos die ARRL EME.

**Draaibereik en overlap.** Die begin en einde van die draaibereik is by verstek 0 tot 360°. Sommige rotors draai verder as 'n volle sirkel, tot 450° (bv. Yaesu G-450/G-800/G-1000 met die GS-232, baie SPID's): met die **Einde van die draaibereik** bo 360 neem die program die **kortste pad** vanaf die huidige posisie. As die antenna op 400° is (dit is 40° in die overlap) en jy vra 30°, gaan die rotor na 390° in plaas van 370° terug te draai; van 350° na 10° gaan dit oor noord en stop op 370°. Dit geld vir GS-232, SPID, EasyComm en Hamlib (kontroleer dat die model meer as 359° aanvaar). **Draai deur noord (eindpunt in die suide)** is vir rotors wat oor noord gaan; hulle overlap is in die suide en word by **Overlap in die suide** ingevul (SPID, EasyComm en Hamlib; die GS-232 nie). Die begeleide kontrole vra eindpunte, overlap en sektore vir elke rotor, en het **Toets: draai 10°**, wat net met die klik begin. YA-ROT, PstRotator en die afgeleë bediener hanteer die draaibereik self.

### SO2R: OTRSP-toestel

YA-CONTEST beheer SO2R-skakelaars met die **OTRSP**-protokol (Open Two Radio Switching Protocol van K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI en soortgelyke. Dit word ingestel in **Impostazioni › Radio, keyer e audio › SO2R** (Instellings › Radio, keyer en klank › SO2R).

| Blokkie | Verstek | Wat dit doen |
|---|---|---|
| Dispositivo (Toestel) | geen | OTRSP |
| Porta COM del dispositivo (Toestel se COM-poort) | | seriële poort (ook virtueel) van die skakelaar |
| Velocità (Spoed) | 9600 | 9600 8N1 volgens die protokol |
| Cuffie (Koptelefoon) | slegs die radio met die fokus | mono (RX1/RX2), stereo met radio 1 links (RX1S/RX2S), omgekeerde stereo (RX1R/RX2R) |
| Banda al dispositivo (Band na die toestel) | af | stuur by elke bandverandering BAND1 en AUX1 met die Yaesu-BCD-kode (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), vir die hulpuitsette wat as banddekodeerder gebruik word |

Wat die program doen:

- By die begin vra dit naam en firmware (**?NAME**, **?FW**) en wys dit in die balk; sommige toestelle antwoord nie, en die opdragte word in elk geval gestuur. Dan stuur dit **TX1** en die koptelefoonkeuse vir die radio met die fokus.
- **Voor elke uitsending** van die program (CW, RTTY, stem, TUNE) bring dit die uitsaaifokus na die radio wat uitsaai (TX1/TX2) en wag 20 ms vir die relês. **Nooit tydens uitsending nie**: die opdrag word geweier.
- Die koptelefoon volg die radio met die fokus, in die gekose modus. As die toestel nie stereo, of die omgekeerde, kan doen nie, gebruik dit wat dit kan doen (reël van die protokol).
- As die toestel vra om die uitsending te onderbreek (gebeurtenis **$AB**, byvoorbeeld omdat jy tydens die PTT van radio verwissel het op sy paneel), onderbreek die program dit.
- PTT en CW kan deur die RTS- (PTT) en DTR-lyne (CW) van dieselfde poort gaan: kies daardie poort vir die PTT (rts) en vir die CW (dtr) in die oortjie **Trasmissione** (Uitsending).

**Handtoets**: die knoppie **Prova manuale…** (Handtoets…) open 'n paneel met TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, die AUX1-uitset en die navrae «?» (ping), ?NAME, ?FW, ?TX en ?RX. Daaronder is die log van wat oor die poort gaan. Dit gebruik die toestel wat reeds aan is, of open die poort wat in die venster gekies is.

> ⚠ Waarskuwing: Vandag beheer YA-CONTEST **slegs een radio**: die fokus is altyd op radio 1, en radio 2 kan slegs vanaf die handpaneel getoets word. Vir volledige SO2R ontbreek die tweede radio (CAT), die tweede invoerreël, die sleutels om fokus en stereo te verwissel (soos DXLog se Ctrl+Alt) en afwisselende CQ tussen die twee radio's. Die protokol is met 'n gesimuleerde toestel getoets, nie met 'n regte skakelaar nie.

## 11. Cluster en spots

Kies in **Impostazioni › Rete…** (Instellings › Netwerk…), afdeling **Cluster / RBN / skimmer**, 'n nodus uit die lys: 58 openbare nodusse met CW/RTTY-skimmer (lêer `data/clusters.csv`), eers die RBN-bedieners, dan die Italiaanse nodusse, die Europese en die res van die wêreld. Langs die naam staan die soort skimmer. Of kies een van jou twee **indirizzi tuoi** (eie adresse, host:poort). Met **Connetti all'avvio** (Koppel by begin) koppel die program met jou roepsein; by verstek is dit af. As die cluster 15 minute lank niks meer stuur nie, koppel die program vanself weer en sê dit in die balk onder.

| Aktiwiteit | Aanbevole nodus |
|---|---|
| CW-kompetisie | 'n nabye nodus met CW-skimmer |
| RTTY-kompetisie | `telnet.reversebeacon.net:7000`, of 'n cluster met RTTY geaktiveer (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

Tydens 'n kompetisie is die RBN-stroom honderde spots per minuut: liewer 'n nabye nodus met filters aan die bedienerkant. Die filteropdragte is in `docs/CLUSTER.md`.

### Die bandmap

Die paneel **Bandmap e cluster** (Bandmap en cluster) wys die spots van die huidige band op hul frekwensie, sonder perk op die aantal ('n spot verdwyn net wanneer dit verval, by verstek ná 30 minute), op 'n vertikale liniaal soos in QARTest:

- **liniaal links** met die frekwensies; **klik op die liniaal**: die radio gaan na daardie frekwensie (die wenk onder die muis sê waarheen);
- **oranje lyn**: die frekwensie van die radio; die bandmap volg dit;
- **merk «CQ»** met 'n streeplyn (net HF): waar jy besig was om te roep; 'n klik keer daarheen terug in RUN, soos Ctrl+Q;
- **dowwe merk «non chiamata»** (nie geroep nie): 'n stasie wat in S&P getik en gelos is voordat dit geroep is (hoofstuk 5). Dit gaan nie na die cluster nie;
- **muiswiel**: blaai deur die band; **Ctrl + muiswiel** of die knoppies **+ / −** in die titel: zoem (die keuse bly behou);
- etikette naby mekaar oorvleuel nie: hulle skuif een reël af, met 'n strepie wat na die ware frekwensie wys;
- in alle outomatiese uitlegte is die bandmap die eerste kolom links;
- **Ctrl+A**: wys of versteek die bandmap (in die groot uitleg sluit die kolom en word die logboek breër);
- in **Impostazioni › Rete…** (Instellings › Netwerk…), afdeling **Band map**: die **volgorde** (frekwensies stygend of dalend van bo na onder) en die **vrye ruimtes**: as die blokkie aangevink is, word die dele van die band wat minstens 500 Hz (CW, RTTY, digitaal) of 3,5 kHz (SSB, AM, FM) van enige spot af is in die gekose kleur ingekleur (verstek deursigtige groen, #3338B000); albei waardes word daar verander. Hulle word slegs uit die ontvangde spots bereken: 'n ruimte sonder spots is nie noodwendig vry in die lug nie. Op VHF en UHF word die bakensegmente uitgelaat, asook wat verby die band lê (146 MHz op 2 m) en, in foon, die lae stuk van CW en EME (onder 144,150). Van 50 MHz af op, in foon, hang die afstand af van die sterkte wat op die spektrum gesien word: 3 kHz van swak stemme, tot 10 kHz van baie sterk stemme. As die outomatiese CQ naby die roepfrekwensie (bv. 144,300) begin, verskyn 'n waarskuwing, maar die CQ begin tog. In dieselfde afdeling kies jy **hoe lank die spots bly**, van 5 tot 240 minute: een duur vir dié wat deur mense geskryf is (cluster en klets) en een vir die outomatiese (RBN en skimmer), by verstek 30 en 30. Dieselfde duur geld vir die panadapter. As die band map met die RBN te vol is, maak die tweede een korter;

- kleure soos in N1MM: in groen wie minstens twee verskillende vermenigvuldigers werd is, in rooi wie een werd is, in ligblou die nuwes, in grys deurgehaal die duplikate; in dowwe grys (nie deurgehaal nie) die stasies wat die reëls jou nie toelaat om te werk nie (ARRL DX uit Italië: wie nie W/VE is nie). Hulle bly sigbaar, tel as besette frekwensies in die vrye gapings vir CQ en Ctrl+Op/Af slaan hulle oor; die status word by elke verandering teen die logboek herbereken, per band en per modus; Vermenigvuldigers staan uit: roepsein op 'n soliede groen of rooi agtergrond.
- **die kommentaar van die spot tel**: die program lees daarin die waardes van die uitruil wat die oop kompetisie nodig het en gebruik hulle om te sê of die spot 'n vermenigvuldiger is. Dit herken IOTA-verwysings («IOTA EU-123», «EU123», «EU-123 Isle of X»), lokators («JN61FW»; met twee lokators in die vorm «IO91<ES>JN70» tel die tweede, dié van die gespotte stasie), CQ-sones («Z14», «zone 14», «CQZ 14») en ITU-sones («ITU 28»), die kodes van die kompetisie se lyste (provinsies, VSA-state, VE-provinsies, seksies…) wanneer daar net een in die kommentaar is of die sleutelwoord daar is («PROV NA», «STATE IN», «DOK P03»). Gewone woorde wat soos kodes lyk (IN, OR, ME, NA, TO…) tel net ná die sleutelwoord. Wat 'n spot gesê het, bly vir die stasie bekend selfs wanneer 'n latere spot sonder kommentaar aankom (bv. van die RBN); as die kommentaar niks sê nie, geld die logboek, die call history, die land (IOTA) en die bekende lokators;
- in IOTA-kompetisies staan die gelese verwysing langs die roepsein; as die vermenigvuldiger reeds in die modus van die spot gewerk is maar in die ander modus op dieselfde band ontbreek, verskyn **→SSB** (of **→CW**), en wanneer die spot aankom 'n kort boodskap onder («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Dit geld vir alle kompetisies waarvan die vermenigvuldigers per modus tel;
- spots van bande buite die kompetisie kom nie in nie; spots van modusse buite die kompetisie word nie gewys nie (die modus is dié wat deur die spot verklaar word, anders word dit uit die frekwensie afgelei);
- **net een plek**: van 'n stasie bly net die laaste spot per band en modus; as twee spots binne 1 kHz van mekaar is, geld die noukeurigste frekwensie. Onsekere spots («forse …» (dalk …)) het nie die vol agtergrond van die vermenigvuldigers nie;
- **klik** op 'n spot: QSY, roepsein in die veld en oorgang na S&P, soos N1MM. Die radio neem ook die **modus van die spot**, as die spot dit sê, as die kompetisie net een modus het, of as die frekwensie in 'n duidelike deel van die band is (20 m: CW tot 14070, SSB van 14112 af; 144, 432 en 1296 MHz: CW onder ,150, SSB van daar af op), en net as die kompetisie dit voorsien; in onsekere dele verander die modus nie;
- **split en RIT** skakel af wanneer jy na 'n spot gaan, 'n frekwensie tik of van band verander; as jy die VFO draai, bly hulle. As die opmerking sê waar die stasie luister («UP 2», «DN 1», «QSX 14205»), wys die spot dit, en **'n tweede klik op dieselfde spot skakel split aan** op daardie frekwensie. «UP» sonder getal is 1 kHz in CW en digitaal, 5 kHz in foon;
- **Ctrl+↑ / Ctrl+↓**: vorige of volgende spot op die band, met die duplikate, die spots «forse …» (dalk …) en dié wat deur die filters versteek is oorgeslaan;
- **regsklik** op 'n spot: verwyder dit, of **… è di…** (… is van…) om die regte land aan die stasie te gee (hoofstuk 5);
- **tydens uitsending** (CW-, RTTY- of stemboodskap, CW-sleutelbord, PTT gesluit, of die radio wat sê dat dit in TX is, ook met die PTT van die mikrofoon of die voetskakelaar) skuif kliks op spots en op die liniaal, Ctrl+↑/↓, kliks op die etikette en op die panadapter se spektrum en QSY's wat die VHF-module vra, **nie die radio nie**: slegs die waarskuwing «In trasmissione: QSY bloccato» (Besig om te stuur: QSY geblokkeer) verskyn. So verander 'n onoplettende klik nie die frekwensie (en die band van die versterker of die banddekodeerder) terwyl RF uitgaan nie. Die luistertoer en die outomatiese draai stop ook. As die radio altyd as in uitsending gewys word, skakel **Trasmissione letta dalla radio** (Uitsending van die radio gelees) af (hoofstuk 15).

**Filters.** Die knoppie **Filtri** (Filters) in die titel van die bandmap open 'n kieslys; die keuses bly behou van een begin tot die volgende en geld ook vir die etikette van die panadapter (en van die panadapter in die VHF-module) en vir Ctrl+↑/↓:

- **Wys gewerkte stasies op hul frekwensie**: stasies wat in S&P gewerk is, bly op die band map waar jy hulle gewerk het, vir die tyd wat in **Hou gewerkte stasies vir** gekies is (verstek 1 uur). As ’n cluster-spot hulle elders plaas, skuif hulle dadelik. QSO's in Run word nie gemerk nie: daar is die frekwensie joune;
- **Merk stemme wat op die panadapter gesien word (SSB?)**: sien die panadapter;
- **Voci dove c'è un collegato: in grigio («forse…») e saltate con Ctrl+Su/Giù** (Stemme waar 'n gewerkte stasie is: in grys («dalk…») en oorgeslaan met Ctrl+Op/Af): by verstek aan;
- **Verwerp FT8- en FT4-spots**: by verstek aan, verwyder die spots wat FT8-skimmers van sommige clusters by die dosyne op dieselfde frekwensie stuur. Hulle word aan die modus, die kommentaar of die frekwensie herken. Geld nie as jy in FT8 of FT4 of in ’n suiwer digitale kompetisie werk nie;
- **Nascondi i doppi** (Versteek duplikate);
- **Nascondi i già collegati (banda e modo)** (Versteek reeds gewerkte (band en modus)): ook die stasies wat die reëls sou toelaat om weer te werk;
- **Solo moltiplicatori** (Slegs vermenigvuldigers);
- **Nascondi oltre 800 km (dai 50 MHz in su)** (Versteek verder as 800 km (van 50 MHz af op)): by verstek af; die km word in **Impostazioni › Rete…** (Instellings › Netwerk…) verander. Wie se lokator nie bekend is nie, bly, en so ook wie in die klets aan jou geskryf het of 'n sked met jou het;
- **Un posto solo per stazione, banda e modo; salta gli spot «forse…»** (Net een plek per stasie, band en modus; slaan die «dalk…»-spots oor): by verstek aan;
- **Andando su uno spot metti la radio nel suo modo (CW, SSB, RTTY)** (As jy na 'n spot gaan, sit die radio in sy modus (CW, SSB, RTTY)): by verstek aan;
- **Cambiando stazione spegni split e RIT, e proponi lo split degli spot «UP»** (As jy van stasie verander, skakel split en RIT af, en stel split voor vir «UP»-spots): by verstek aan;
- **Skimmer: anche chi è in QSO** (Skimmer: ook wie in QSO is): of die stasies wat hierdie rekenaar se skimmer 'n ander een hoor antwoord, sonder om CQ te roep, ook gewys word. Dit word apart gekies **op HF** (by verstek af) en **van 50 MHz af op** (by verstek aan);
- **Punti minimi** (Minimum punte): slegs die spots wat minstens soveel punte werd sou wees (stasies wat nie gewerk kan word nie, verdwyn);
- die **bronne**: cluster-spots, RBN en skimmers van die cluster, skimmer van hierdie rekenaar, ON4KST-klets (slegs panadapter);
- **Mostra tutto** (Wys alles) verwyder die filters.
- **Waarsku wanneer ek gespot word**: 'n waarskuwing wanneer jou roepsein in die cluster verskyn terwyl jy CQ roep, veral as die frekwensie of roepsein verkeerd is. By verstek aan. As die reëls van jou kategorie die cluster verbied, moenie dit gebruik nie.

Met 'n filter aan is die knoppie vetgedruk en sê dit hoeveel spots dit versteek, bv. «Filtri (12)». Die grys stasies wat nie gewerk kan word nie, bly sigbaar totdat 'n filter hulle verwyder. Versteekte spots **tel steeds** as besette frekwensies in die vrye ruimtes vir CQ: 'n versteekte duplikaat laat nie 'n vrye ruimte verskyn waar iemand in die lug is nie.

Sonder cluster sê die paneel «Cluster non collegato: Impostazioni › Rete.» (Cluster nie gekoppel nie: Instellings › Netwerk.).

**'n Spot stuur.** Die makro `{SPOT}` (by verstek CW F10) stuur `DX frequenza nominativo` vir die roepsein in die veld. **Alt+F3** doen dieselfde; met die veld leeg stuur dit die laaste QSO wat hier gemaak is, met **sy eie** frekwensie, as dit minder as 10 minute oud is. **Ctrl+Alt+F3** spot jouself: in kompetisies waar die program weet dat dit verbode is, vra dit eers bevestiging (**Manda lo stesso** (Stuur tog) of **Annulla (Esc)** (Kanselleer (Esc))); in die ander moet jy self die reëls nagaan.

### Bandopenings (uit die spots)

**Aansig › Bandopenings (uit die spots)…** wys vir elke HF-band van hierdie posisie en kontinent hoeveel verskillende stasies in die laaste 10 minute vanaf jou kontinent gehoor is, en die verloop van die laaste 3 uur. Met minstens 5 stasies word die band uitgelig: dit is oop. 'n Klik op die band stel die radio daarheen. Die cluster moet gekoppel wees, verkieslik met die RBN.

### Waar word ek gehoor (RBN)

**Aansig › Waar word ek gehoor (RBN)…** wys watter skimmers jou CQ hoor: vir elke band van hierdie posisie en kontinent hoeveel daar in die afgelope 15 minute is, die mediaan seinsterkte en die verloop oor die laaste 3 uur. Daaronder is die lys van skimmers, die sterkste eerste. Dit help om band en antenna te kies, of om te sien of dit die moeite werd is om van frekwensie te verander. Skimmers hoor net CW en RTTY, en 'n cluster-nodus wat die RBN-spots stuur, is nodig.

## 12. Multi-operateur

Verskeie kopieë van YA-CONTEST op 'n netwerk deel die logboek, met uitsaai-interlock. Dit word ingestel in **Impostazioni › Rete…** (Instellings › Netwerk…), afdeling **Multi-operatore (più PC in rete)** (Multi-operateur (verskeie rekenaars op netwerk)).

1. Alle posisies maak dieselfde kompetisie oop.
2. Op een posisie: **Collega più postazioni** (Koppel verskeie posisies) aan, **Questa postazione** (Hierdie posisie) = principale (hoofposisie).
3. Op die ander: secondaria (sekondêr), met die **Indirizzo della principale** (Adres van die hoofposisie, bv. 192.168.1.10).
4. **Nome della postazione** (Naam van die posisie) verskillend op elkeen (bv. RUN1, MULT; leeg = naam van die rekenaar). As twee rekenaars dieselfde naam het, word die tweede geweier met 'n boodskap wat sê dat jy dit moet verander.
5. Dieselfde **Porta TCP** (TCP-poort, verstek 12070). Die **Parola segreta** (Geheime woord) word deur die hoofposisie self geskep: op die ander hoef dit nie ingetik te word nie.
6. **Trasmettitore** (Sender): 1 (run) of 2 (mult / TX2).

**'n Rekenaar laat inkom.** Die eerste keer vra 'n sekondêre posisie om in te kom: bo, op albei rekenaars, verskyn dieselfde kode van 6 syfers. As dit ooreenstem, druk jy op die hoofposisie **Accetta** (Aanvaar). Die rekenaar ontvang die woord en bly onder die **PC di fiducia** (Vertroude rekenaars) (**Impostazioni › Rete…** (Instellings › Netwerk…)): daarna kom dit vanself in. Ná 'n **Rifiuta** (Weier) hou daardie rekenaar nie aan vra nie: **Chiedi di nuovo** (Vra weer) probeer weer.

As 'n vertroude rekenaar met 'n ander sleutel aanmeld, stop die netwerk en vra: kies **È lo stesso PC** (Dit is dieselfde rekenaar) net as jy dit herinstalleer het of 'n ouer weergawe daarop gesit het. **Togli** (Verwyder), op die hoofposisie, haal 'n rekenaar uit en verander die woord; die ander ontvang die nuwe een vanself.

'n Rekenaar met 'n ouer weergawe weet nie hoe om te vra nie: werk dit by, of kopieer die woord met die hand daarheen (**Mostra** (Wys) of **Copia** (Kopieer) op die hoofposisie). Werk al die rekenaars saam by, nooit terwyl die kompetisie aan die gang is nie.

Die QSO's en die QTC's van elke posisie kom in die logboek van die ander; wysigings en skrappings ook. 'n Logboek wat reeds vol is, begin met die eerste sinchronisasie. Die status van die verbinding verskyn in die balk onder. Langs die logboek is die lêer `.multiop.json` met die status van die deling. In kompetisies met 'n volgnommer word die nommer **by die hoofposisie bespreek** wanneer jy die uitruiling uitsaai (in foon wanneer jy van die roepsein na die uitruiling gaan): dit is die nommer wat in die logboek kom en, solank die netwerk werk, stuur twee operateurs nooit dieselfde een nie. As die QSO misluk, bly die nommer 'n gaping in die reeks. As die hoofposisie nie antwoord nie, sê 'n waarskuwing dat daardie rekenaar se eie teller gebruik word.

**Ander logboek.** As die logboek van 'n sekondêre posisie 'n ander roepsein het (selfs as dit leeg is), of QSO's wat meer as 3 uur van dié van die netwerk af is, word geen QSO uitgeruil voordat jy kies nie: **Log nuovo vuoto** (Nuwe leë logboek) (word gevul met die QSO's van die netwerk; die huidige een bly in die argief), **Unisci** (Voeg saam) (die twee logboeke word een, vir almal) of **Annulla** (Kanselleer) (die posisie bly ontkoppel; **Collega** (Koppel), in die strook bo, probeer weer). 'n Toetslogboek wat kort voor die kompetisie gemaak is, kan dieselfde lyk: gaan dit self na.

**Tyd van die rekenaars.** As die horlosie van 'n posisie en dié van die hoofposisie met meer as 2 sekondes verskil, verskyn 'n waarskuwing. Die horlosies word nie verander nie: sinchroniseer hulle in die bedryfstelsel.

**CLEARLOG en skrappings.** In die netwerk is daar net een logboek. **CLEARLOG** kan net op die hoofposisie gegee word en maak almal se logboek leeg, nadat 'n kopie daarvan gemaak is (hoofstuk 16). Ook 'n QSO wat met Del geskrap word, verdwyn by almal: as 'n ander posisie dit gemaak het, sê die vraag watter een.

### Posisies in die netwerk en boodskappe (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (Aansig › Posisies in die netwerk en boodskappe…) (**Alt+J** of **Alt+I**, wat dit ook toemaak) maak 'n venster oop wat sê wat elke posisie doen: operateur, band, frekwensie, modus, RUN of S&P, QSO's gemaak, laaste QSO en die bande wat dit kan gebruik (kolom **Sue bande** (Eie bande)). Jou eie ry is uitgelig; die geel kolletjie is by wie uitsaai. As 'n ander posisie bande gekies het wat ook joune is, sê 'n strook bo dit: **Va bene così** (Dis reg so) verwyder dit. Dit blokkeer niks nie.

- **Boodskappe.** Tik onder en druk **Enter**: die wyser gaan terug na die roepsein. **Alt+G** bring jou dadelik daar om te skryf. By **A:** (Aan:) kies jy **tutti** (almal) of net een posisie, ook met 'n klik op sy ry. Die sterretjie merk die boodskappe wat net aan jou geskryf is.
- **Passa nominativo** (Gee roepsein aan) stuur die roepsein in die veld, die frekwensie en die modus na die gekose posisie. Wie dit ontvang, kry die knoppie **Vai a …** (Gaan na …) en die spot in sy band map.
- Wanneer 'n boodskap aankom, verskyn die venster vanself en bly die wyser in die roepsein. As jy **Compare da sola quando arriva un messaggio** (Verskyn vanself wanneer 'n boodskap aankom) afskakel, lees jy die boodskap met die venster toe in die balk onder.

Die boodskappe bly solank die program oop is.

### As die hoofposisie gaan staan

As die hoofposisie antwoord maar nie die rekenaar laat inkom nie, sê die strook «Non collegato» (Nie gekoppel nie) en die rede: geheime woord, horlosie, naam reeds gebruik, ander kompetisie. In daardie geval verskyn **Diventa principale** (Word hoofposisie) nie: daar sou twee wees.

Ná 5 sekondes sonder antwoord verskyn op die sekondêre posisies bo die strook «Rete caduta dalle …» (Netwerk af sedert …). Elkeen hou aan log op sy eie rekenaar.

1. Op **net een rekenaar** druk jy **Diventa principale** (Word hoofposisie) en bevestig: van daar af gee dié een die volgnommers en die toestemming om uit te saai.
2. Die ander posisies van dieselfde plaaslike netwerk koppel vanself daaraan en die QSO's word saamgevoeg, sonder dubbele inskrywings. Met 'n VPN, of as die firewall die aankondigings blokkeer (UDP, dieselfde nommer as die TCP-poort), verander jy die **Indirizzo della principale** (Adres van die hoofposisie) met die hand in **Impostazioni › Rete…** (Instellings › Netwerk…).
3. Wanneer die ou hoofposisie terugkom, vra dit wat om te doen: **Diventa secondaria** (Word sekondêr) of **Resta principale** (Bly hoofposisie).

Volgnommers wat deur twee posisies gestuur is terwyl die netwerk af was, word aangedui (**Vedi** (Wys) wys die lys), nooit verander nie: die teenstasies het dié genoteer. Die strook van die netwerk wat af is, word in **Impostazioni › Rete… › Rete caduta** (Instellings › Netwerk… › Netwerk af) afgeskakel.

### Uitsaaireëls

Met **Regole di trasmissione** (Uitsaaireëls) op «Automatica (dal contest e dalla categoria)» (Outomaties (uit die kompetisie en die kategorie)) kom die reëls uit die reëls van die oop kompetisie en uit die kategorie (hoofstuk 4):

| Kategorie | Kompetisie | Reëls |
|---|---|---|
| single-op | almal | een sein op 'n slag; bandwisselings net as die kategorie hulle beperk (bv. EUHFC: 10 band- en moduswisselings per uur) |
| MULTI-OP, LIMITED of UNLIMITED | almal | een sein per band |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | twee seine op verskillende bande, hoogstens 8 bandwisselings per uur per sender |
| MULTI-OP, TWO | ARRL DX | soos hierbo, met 6 wisselings per uur |
| MULTI-OP, TWO | IARU HF | twee seine op verskillende bande |
| MULTI-OP, ONE | CQ WW CW en SSB, All Asian, ARI DX, Russian DX, SAC | run plus mult-stasie op 'n ander band, net nuwe vermenigvuldigers; 10 minute per band |
| MULTI-OP, ONE | CQ WW RTTY | run plus mult-stasie op 'n ander band, net nuwe vermenigvuldigers; hoogstens 8 bandwisselings per uur per sender |
| MULTI-OP | WAE | run plus mult-stasies op ander bande, net nuwe vermenigvuldigers; 10 minute per band net vir die run |
| MULTI-OP, ONE | CQ WPX, ARRL DX | een sein op 'n slag, hoogstens 10 bandwisselings per uur |
| MULTI-OP, ONE | IARU HF | een sein op 'n slag, 10 minute per band |
| MULTI-OP, ONE | WW Digi | een sein op 'n slag, hoogstens 8 bandwisselings per uur |
| MULTI-OP, ONE | ARRL 10 m | een sein op 'n slag |

Die ander kompetisies volg hulle eie definisie. Die venster sê watter reël vir die oop kompetisie geld. Die ander items in die lys dwing 'n bepaalde stel reëls af.

Voor elke uitsending (makro, stem, TUNE, CW-sleutelbord) vra die posisie toestemming; as die reëls dit nie toelaat nie, begin die uitsending nie en sê die balk onder hoekom. Die mult-stasie saai net uit as die huidige roepsein 'n nuwe vermenigvuldiger is, waar die reël dit vereis.

**TX VERBODE.** Wanneer die reël nie toelaat dat jy uitsaai nie, flikker bo die logboek 'n rooi blok met die geel woorde **TX VIETATO** (TX VERBODE), die rede en hoe lank dit nog duur: «20 m libera alle 18:32 · mancano 4:10» (20 m vry om 18:32 · nog 4:10), «cambi finiti: libera alle …» (wisselings opgebruik: vry om …), «stazione mult: solo nuovi moltiplicatori» (mult-stasie: net nuwe vermenigvuldigers), «è la banda della run» (dit is die run se band), of watter posisie besig is om uit te saai. CW, RTTY, digitale modusse, stemboodskappe en TUNE is geblokkeer, ook as die netwerk wegval; **die mikrofoon nie**: in foon besluit jy self. 'n QSO wat gemaak word terwyl die reël dit verbied, bly in die logboek en kom by dié wat nagegaan moet word (hoofstuk 5). Die blok word in **Impostazioni › Rete… › TX VIETATO** (Instellings › Netwerk… › TX VERBODE) afgeskakel; die blokkering bly.

**Een operateur, twee rekenaars en twee radio's.** Die boodskap van 'n QSO stop die CQ van die ander radio, ook die outomatiese een; om dit weer te begin, druk F1. As die ander besig is om die boodskap van 'n QSO te stuur, wag joune en gaan dit vanself uit wanneer dié klaar is, hoogstens 30 sekondes lank; **Esc** verwyder dit. Hier laat die sein van die ander radio nie **TX VIETATO** (TX VERBODE) verskyn nie.

**Meer operateurs op dieselfde band.** Die QSO wen teen die CQ. As 'n ander posisie in 'n QSO is, stop jou outomatiese CQ, sê die uitsendingsreël vir wie gewag word («CQ: aspetto, POSTO2 è in QSO con DL1ABC» (CQ: wag, POSTO2 is in QSO met DL1ABC)) en gaan dit daarna vanself voort. Die ander een se QSO geld solank die roepsein in sy veld is, en vir 45 sekondes ná sy laaste uitsending. F1 wat met die hand gedruk word, sonder outomatiese CQ, gaan dadelik uit. Dit word afgeskakel in **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Instellings › Netwerk… › Outomatiese CQ en ander se QSO's).

**Wie die QSO gemaak het.** Tik **RUN** of **MULT** in die roepseinveld om te sê of hierdie rekenaar sender 1 of 2 is. Ook met net een rekenaar geld hulle vir die QSO's wat volg, as die kategorie twee seine het. Die nommer gaan in die laaste kolom van die Cabrillo en word in **Modifica QSO** (Wysig QSO) reggestel.

> ⚠ Waarskuwing: Die reëls kom uit die kompetisiedefinisies en kompetisiereëls verander van jaar tot jaar: gaan hulle voor die kompetisie na. Multi-operateur is net met gesimuleerde toetse beproef, nie met twee regte rekenaars in 'n netwerk nie: doen 'n toets voor die kompetisie.

### IAC in 'n groep: verskeie operateurs, elk met sy eie roepsein

In die IAC word elke roepsein net deur sy houer gebruik. 'n Groep kan met een logboek werk, vanaf dieselfde rekenaar of vanaf verskeie rekenaars in 'n netwerk: elke operateur het sy eie duplikate, sy eie bonusse, sy eie punte en sy eie EDI-lêers. Met die roepsein van 'n afdeling (IQ) bly die logboek een geheel, met die operateurs in die operateursveld.

**Die operateurs.** In **Impostazioni › Operatori, ognuno col suo nominativo…** (Instellings › Operateurs, elk met sy eie roepsein…) druk jy **Aggiungi un operatore** (Voeg 'n operateur by) en tik roepsein, lokator, watt, naam, e-pos, PClub (die kode van die ARI-afdeling, 3 karakters) en, indien nodig, die subkategorie in. Lokator en watt wat leeg is, is dié van die eienaar van die logboek. Heel bo staan die reëls wat jy moet ken voordat jy begin. As jy 'n roepsein regstel, ook dié van die eienaar, verander dit in die QSO's wat reeds gemaak is en in die inskrywings wat nog voltooi moet word, hier en op die ander gekoppelde posisies; wie daar met daardie roepsein werk, kry die regte een. 'n Nuwe logboek word deur die eienaar begin.

**Van operateur verander.** Klik op die roepsein langs **Operatore:** (Operateur:), onder die velde, en kies wie nou werk; of tik **OPON** en Enter. Van daar af is roepsein, lokator en drywing syne in die boodskappe, in die QSO's en in die telling. In die logboek sê die kolom **Operatore** (Operateur) wie se QSO elkeen is. Wanneer jy die logboek weer oopmaak, begin dit by wie laas gewerk het.

**Verskeie rekenaars in 'n netwerk.** Elke QSO bly van wie dit gemaak het. Maar **die data van die operateurs gaan nie oor die netwerk nie**: roepsein, lokator en die res moet op elke rekenaar ingetik word. Net die regstelling van 'n roepsein gaan deur, na die rekenaars wat op daardie oomblik gekoppel is: op 'n rekenaar wat ontkoppel was, stel dit ook daar reg. As 'n QSO aankom van 'n operateur wat nie daar is nie, verskyn in die reël **Operatore** (Operateur) **⚠ NOMINATIVO: da completare** (⚠ ROEPSEIN: moet voltooi word): klik, gaan roepsein en lokator na, en dan **OK**. Sy QSO's tel nie vir die ander nie; solank die lokator leeg is, word die km vanaf dié van die eienaar getel. As daar «?» in plaas van die roepsein staan, tik wie daardie QSO's gemaak het.

**Kopieer uit die vorige logboek.** Berei 'n lys voor, **log geen QSO's nie**: die reëls vereis dat elke operateur werklik sy eie maak.

- Die lys wys die stasies wat die vorige operateur, of 'n ander een wat jy kies, op daardie band en in daardie rondte gewerk het.
- 'n Klik op 'n stasie, of **Alt+D** vir die eerste, sit die roepsein en die lokator in die velde, om te bevestig. Die frekwensie verander nie en niks word uitgesaai nie.
- Roep die stasie en maak die QSO: dit kom met Enter in die logboek, met sy eie rapport en sy eie tyd. Daarna verdwyn die stasie uit die lys.

**Een EDI per operateur en per band.** **File › Prepara i log EDI per l'invio…** (Lêer › Berei EDI-logboeke vir indiening voor…) skryf almal tegelyk; met **File di:** (Lêers van:) kies jy wie se kontrole jy wil sien. Elkeen stuur sy eie. Die subkategorie (NEWBIE, PORTATILE) gaan in die notas van die lêer. As jy die EDI-, Cabrillo- of ADIF-lêer invoer van 'n operateur wat nie in die logboek is nie, kom hy met sy QSO's in die groep; die opsomming voor die invoer sê dit. Gaan daarna sy data by die operateurs na.

**Wat uitgaan, en met watter roepsein.** 'n QSO gaan net uit met die roepsein van wie dit gemaak het. Waar die diens net een roepsein hou, bly die ander QSO's uit en sê 'n waarskuwing hoeveel dit is.

| Uitvoer | QSO's wat uitgaan | Roepsein |
|---|---|---|
| LoTW, en QRZ vanaf die stuurvenster | dié van wie nou werk; vir die ander, verander van operateur en herhaal | wie werk, met sy eie Station Location en sy eie QRZ-sleutel |
| QRZ, terwyl jy werk | dié van die eienaar | eienaar |
| Club Log | dié van net een operateur | dié wat in **Nominativo del log** (Roepsein van die logboek) ingevul is; as dit leeg is, die eienaar |
| QLog, ADIF, CSV, QSL-etikette | almal | elkeen sy eie |
| UDP-stuurroetes | almal; as die roete 'n **nominativo di stazione** (stasieroepsein) het, net syne | elkeen sy eie |
| Cabrillo en opsomming | dié van wie nou werk | wie werk |
| EDI | almal, een lêer per operateur en per band | elkeen sy eie |
| Aanlyn telling | die telling van wie nou werk | wie werk |
| Kopie in die stasielogboek | dié van daardie logboek se roepsein | dié van die stasielogboek |

> ℹ Nota: 'n Waarskuwing verskyn as jou roepsein /QRP, /P of /M het, of as jy in 'n groep in CW of digitaal is: die reëls verbied dit, die program blokkeer nie. Nooit twee operateurs wat gelyktydig uitsaai nie. Die reël **Operatore** (Operateur) word afgeskakel met **Operatori in gruppo** (Operateurs in 'n groep) (hoofstuk 15).

## 13. Netwerk: Club Log, QRZ, QLog, aanlyn telling, WSJT-X

Alles in **Impostazioni › Rete…** (Instellings › Netwerk…); met OK begin die verbindings weer.

### Ander programme (UDP)

**Messaggi UDP come N1MM** (UDP-boodskappe soos N1MM) (na 127.0.0.1:12060): RadioInfo en spots, vir programme soos HamContestMap, rotors, statistieke en **banddekodeerders op die netwerk**. Die QSO's gaan uit via die stuurroetes. Verskeie bestemmings word met 'n spasie geskei, bv. `127.0.0.1:12060 192.168.1.255:12060` (die tweede is die uitsaai-adres (broadcast) van die tuisnetwerk).

**RadioInfo** word **dadelik** gestuur by elke verandering van band, modus, uitsending (begin en einde van TX), split of TX-frekwensie, Run/S&P, en wanneer die frekwensie meer as die drempel **RadioInfo subito oltre (Hz)** (RadioInfo dadelik bo (Hz)) skuif (verstek 1000 Hz; klein skuiwe word bymekaargetel). Digte veranderinge, soos 'n vinnig gedraaide VFO, word versamel: hoogstens 5 pakkies per sekonde, en die laaste toestand word altyd gestuur. Sonder veranderinge word dit in elk geval elke 10 sekondes gestuur, soos N1MM. Die pakkie het die velde van die N1MM-dokumentasie: `Freq` en `TXFreq` in **tiene van Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` en `FocusRadioNr` (vandag 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (die operateur aan diens), `FunctionKeyCaption` (die laaste F-sleutel wat gebruik is), `RadioName` en `IsConnected` (die radio wat via CAT gekoppel is).

**Banddekodeerders op die netwerk.** Banddekodeerders wat N1MM se RadioInfo lees, soos die **StationLink 8** en die **GhostBD** van HRS (Ham Radio Server), skakel antennas en filters volgens `Freq` en `RadioNr`: voeg by die bestemming die adres van die banddekodeerder (of die netwerk se uitsaai-adres) met die poort waarop dit luister, gewoonlik 12060. In die StationLink is die skaal «Hz per unit = 10». Met die dadelike versending skakel die banddekodeerder 'n oomblik ná die bandverandering, nie tot 10 sekondes later nie.

**Vie d'invio dei QSO** (Stuurroetes vir QSO's): elke gelogde QSO gaan uit op al die roetes wat aan is, soveel as wat jy wil, elk met sy eie formaat, adres en poort (meer bestemmings met «;»):

| Formaat | Vir | Notas |
|---|---|---|
| N1MM (XML) | HamConnect van HamAward (127.0.0.1:12060), N1MM en programme wat dit lees | ook regstellings en skrappings van QSO's |
| WSJT-X ADIF | stasielogboeke wat QSO's van WSJT-X ontvang (bv. Log4OM op 2237), ander logboek-instansies | soos die «Logged ADIF»-boodskap van WSJT-X |
| ADIF | logboeke wat 'n QSO in ADIF via UDP aanvaar | suiwer ADIF-teks |

Die **nominativo di stazione** (stasieroepsein) van 'n roete vervang joune op daardie roete: dit dien vir 'n Award op HamAward, wat die roepsein van die spesiale stasie wil hê. In 'n groep in die IAC stuur die roete egter net die QSO's van daardie roepsein (hoofstuk 12). By verstek is daar twee roetes: HamConnect/N1MM en die stasielogboek op 2237 (af).

> ⚠ Waarskuwing: Moenie 'n roete na dieselfde poort stuur waarop YA-CONTEST van WSJT-X ontvang nie: twee programme op dieselfde masjien kan nie na dieselfde poort luister nie (behalwe met multicast). YA-CONTEST se eie QSO's wat terugkom, word in elk geval geïgnoreer.

**WSJT-X / JTDX / MSHV / NBMODES** (by verstek af, poort 2237): die dekoderings verskyn in die Testo ricevuto (Ontvangde teks), die QSO's wat deur WSJT-X gelog word, kom vanself in die logboek («Registrato da …», Gelog deur …), met die gedekodeerde lokator as die uitruiling dit nie bevat nie; dieselfde QSO wat twee keer aankom, word weggegooi. Die modus volg WSJT-X net as die radio in DATA is of as daar geen CAT is nie; in CW, SSB en FM bly dit dié van die radio. In kompetisies sonder foon volg dit WSJT-X ook in SSB. Sonder CAT sê WSJT-X wat die band is: 28,074 MHz is 10 meter, of 144 MHz as daardie transverter in die **Tabella per banda…** (Tabel per band…) is en die kompetisie net VHF is. As die kompetisie daardie modus nie toelaat nie, kom die QSO nie in die logboek nie: dit bly in dié van WSJT-X, en 'n boodskap sê dit. As die poort reeds deur 'n ander program gebruik word (JTAlert, GridTracker, 'n ander logprogram), gebruik die **Indirizzo multicast** (Multicast-adres) 224.0.0.1, dieselfde in WSJT-X (Settings › Reporting › UDP Server): so ontvang almal. Net die programme wat op hierdie rekenaar loop, tel; as jou WSJT-X op 'n ander rekenaar is, skakel **Da un altro PC** (Van 'n ander rekenaar) aan.

### Aanlyn telling

Die aanlyn telling publiseer jou verklaarde telling op intydse telborde terwyl die kompetisie aan die gang is. **By verstek is dit af**: YA-CONTEST stuur niks totdat jy dit aanskakel nie.

**Hoe om dit aan te skakel.** Op twee maniere, na keuse:

- vir een kompetisie alleen: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Instellings › Data en kategorie van hierdie kompetisie… › Stuur telling), of **Impostazioni › Rete… › Questo contest** (Instellings › Netwerk… › Hierdie kompetisie);
- vir alle kompetisies: **Impostazioni › Rete… › Tutti i contest** (Instellings › Netwerk… › Alle kompetisies).

Nuwe kompetisies begin altyd afgeskakel, tensy jy **Tutti i contest** (Alle kompetisies) gekies het.

**Wat gestuur word en aan wie.** Elke **n minute** (by verstek 5, van 2 tot 60) gaan 'n XML-boodskap `<dynamicresults>` uit, dieselfde formaat as N1MM, Win-Test, DXLog en QARTest. Dit bevat:

- roepsein, operateurs (slegs die roepseine) en klub;
- die kategorie van die kompetisie: operateur, hulp (ASSISTED of NON-ASSISTED), bande, drywing, modus, senders, stasie, tyd en overlay;
- CQ- en ITU-sone, seksie of provinsie, DXCC-voorvoegsel en lokator;
- vir elke band QSO's, punte en vermenigvuldigers; dan die totale en die telling.

Die logboek word nie gestuur nie: geen gewerkte roepseine, geen e-pos, geen adres. Kies die bedieners:

| Bediener | Hoe dit gestuur word | Rekening |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST na `https://contestonlinescore.com/post/`, XML in UTF-8, HTTP Basic-verifikasie | Gratis profiel op contestonlinescore.com/profile: **Nominativo COSB** (COSB-roepsein) en **Password COSB** (COSB-wagwoord). Die hoofroepsein verifieer ook die ander roepseine van die profiel. |
| **contestscope.com** (ContestScope) | Geen aparte versending nie: ContestScope wys die tellings wat by COSB aangekom het | Om dit te merk skakel COSB aan. Die ContestScope-rekening is slegs nodig vir die persoonlike aansigte (MY RACE, Cockpit). |
| **contest.run** (R4WW se Live Score) | POST na `http://contest.run`, dieselfde XML | Opsioneel. Sonder **utente** (gebruiker) en **password** (wagwoord) is die versending anoniem en tydens die kompetisie verskyn die roepsein gedeeltelik versteek. Met 'n geregistreerde gebruiker (gratis, moet met die kompetisie-roepsein ooreenstem) is die telling beskerm. Die gedokumenteerde adres is nie geënkripteer nie. |
| **Altri server** (Ander bedieners) | Een per reël, dieselfde XML (bv. `https://hamscore.com/postxml/`), met gemeenskaplike **Utente** (Gebruiker) en **Password** (Wagwoord) | Hang van die bediener af. |

Sommige kompetisies het verskillende name van een bediener na 'n ander, en YA-CONTEST pas hulle self aan. Byvoorbeeld word die Contest delle Sezioni ARI ARI-SEZIONI. Die IARU R1 VHF word VHF-REG-1 op COSB en REG1-50, REG1-145 of REG1-432-UP op contest.run, volgens die band van die kategorie.

**Foute en herhaalde pogings.** Die balk wys slegs 'n waarskuwing wanneer die uitslag verander. Die waarskuwings is in Italiaans: roepsein of wagwoord nie aanvaar nie, kompetisie gesluit of nie herken nie, kategorie geweier, bediener nie bereikbaar nie. Sonder netwerk, of met die bediener tydelik buite werking, word die versending ná 1, 2, 4… minute weer probeer, nooit meer gereeld as die gekose interval nie. Foute wat nie vanself opgelos word nie, soos 'n verkeerde wagwoord of 'n geslote kompetisie, word eers by die volgende interval weer probeer. Slegs die laaste telling tel: tussentydse tellings wat nie gestuur is nie, word weggegooi. **Ultimo invio** (Laaste versending) wys die uitslag en **Invia ora** (Stuur nou) stuur dadelik, met die instellings wat reeds gestoor is.

**Wanneer dit gestuur word.** Die telling word vanself gestuur tydens die kompetisie en tot 6 uur ná die einde. As jy die logboek later weer oopmaak om dit reg te stel, word niks meer gestuur nie; **Invia ora** (Stuur nou) stuur dit in elk geval, een keer. As die program nie die datums van die kompetisie ken nie, word dit altyd gestuur.

> ℹ Nota: In vergelyking met vorige weergawes het die versending oorgegaan na die formaat wat contestonlinescore.com dokumenteer: rou XML met roepsein en wagwoord. Voorheen is 'n vormveld sonder verifikasie gestuur. As jy **Invia il punteggio** (Stuur telling) aangeskakel gehad het, bly die keuse en geld dit vir alle kompetisies. By die eerste begin herinner 'n waarskuwing jou om die COSB-roepsein en -wagwoord in te voer. As jy dit nie aangeskakel gehad het nie, bly dit af.

> ⚠ Waarskuwing: Sommige reëls beperk wat 'n NON-ASSISTED-stasie tydens die kompetisie mag bekyk. ContestScope versteek byvoorbeeld die bandbesonderhede volgens die verklaarde kategorie. Kontroleer die reëls van die kompetisie.

### Rugsteun

**Cartella di copia (anche cloud)** (Kopievouer (ook wolk)): byvoorbeeld die vouer van OneDrive of Dropbox, of 'n geheuestokkie. Tik dit in of kies dit met **Sfoglia…** (Blaai…). Die logboek word elke 10 QSO's en elke 10 minute in 'n nuwe lêer gekopieer, `… .copia-data-ora.yalog`; die laaste 5 kopieë van elke logboek bly.

As die vouer ontbreek, stel 'n geel strook bo dit voor wanneer jy 'n nuwe kompetisie oopmaak: **Scegli la cartella…** (Kies die vouer…), **Non chiedermelo più** (Moenie my weer vra nie) of **Chiudi** (Maak toe) (blokkie **Senza cartella** (Sonder vouer)). As die kopie nie meer slaag nie, byvoorbeeld omdat die geheuestokkie uitgetrek is, sê die strook dit met die rede totdat dit weer werk; die oop logboek word nie aangeraak nie.

### Club Log

Met **Invia i QSO a Club Log** (Stuur QSO's na Club Log) gaan elke pas gelogde QSO na clublog.org in die kompetisie **DXpedition**; met **Anche nei contest** (Ook in kompetisies) in alle kompetisies. Sonder netwerk bly die QSO's in die tou en gaan hulle wanneer dit terugkom. As Club Log 'n QSO weier, sê die balk onder watter een en waarom, en die ander gaan steeds uit. Nodig is **E-mail** (E-pos), **Password** (Wagwoord; liefs die «Application Password» van Club Log), **Nominativo del log** (Roepsein van die logboek; leeg = dié van die oop kompetisie) en die **Chiave API** (API-sleutel), wat Club Log op versoek by sy hulptoonbank verskaf.

**File › Invia tutto il log a Club Log** (Lêer › Stuur hele logboek na Club Log) stuur die hele logboek in een lêer: vir die eerste oplaai of ná 'n lang afwesigheid van netwerk. In 'n groep in die IAC gaan net die QSO's van een roepsein uit (hoofstuk 12).

### QRZ.com

**Cerca i nominativi su QRZ** (Soek roepseine op QRZ): ná 'n kort tikpouse verskyn naam, stad, lokator, QSL-bestuurder en LoTW onder die veld. Volledige data met die XML-intekening van QRZ; daarsonder net 'n deel. **Invia i QSO al logbook QRZ** (Stuur QSO's na die QRZ-logboek; DXpedition, of ook in kompetisies) met die **Chiave API del logbook** (API-sleutel van die logboek), wat uit die instellings van die logboek op qrz.com gekopieer word. In 'n groep in die IAC gaan net die eienaar se QSO's vanself uit (hoofstuk 12).

> ℹ Nota: In kompetisies wat databasisse van roepseine verbied (WRTC), gebruik die check partial net die reeds gewerkte roepseine, en N+1 en QRZ is af.

**LoTW en QRZ ná die kompetisie.** **File › Invia i QSO a LoTW e QRZ…** (Lêer › Stuur QSO's na LoTW en QRZ…) stuur die QSO's van die oop logboek wat jy nog nie gestuur het nie, na albei platforms. Dit geld vir elke kompetisie en vir die stasielogboek. Merk waarheen om te stuur en druk **Invia** (Stuur); onder elke item verskyn die uitslag, en in die logboek bly gemerk wat reeds weg is. In 'n groep in die IAC gaan net die QSO's van die operateur aan diens uit (hoofstuk 12).

- **LoTW** werk deur die ARRL se **TQSL**, wat met jou sertifikaat geïnstalleer moet wees. Kies die **Station Location** (dit moet by die roepsein hoort wat in die logboek gebruik word). As die sertifikaat 'n wagwoord het, vra TQSL daarvoor.
- **QRZ.com** benodig die **Chiave API del logbook** (API-sleutel van die logboek), in die instellings van die logboek op qrz.com. Die QSO's gaan een vir een uit, ongeveer twee per sekonde: 1000 QSO's neem ongeveer tien minute. **Ferma** (Stop) onderbreek dit; die volgende keer gaan dit voort van waar jy was.

Duplikate en QSO's met «Non contare» (Moenie tel nie) word nie gestuur nie. 'n QSO wat ná die stuur reggestel is, kom terug by dié wat gestuur moet word. **Invia di nuovo anche i QSO già inviati** (Stuur ook die reeds gestuurde QSO's weer) begin van voor af: QRZ en LoTW herken die dubbele inskrywings.

### QLog

[QLog](https://github.com/foldynl/QLog) is die stasielogboek van OK1MLG. Met **Invia i QSO a QLog** (Stuur QSO's na QLog) (Impostazioni › Rete › QLog (Instellings › Netwerk › QLog)) gaan elke aangetekende QSO ook in QLog se logboek, in alle kompetisies (duplikate nie). **File › Invia tutto il log a QLog** (Lêer › Stuur hele logboek na QLog) stuur die hele logboek en slaan die QSO's oor wat QLog reeds het (dieselfde roepsein, band, modus en minuut): dit kan herhaal word sonder om duplikate te skep. Daar is twee **Metodi** (Metodes):

- **Database (qlog.db)** (Databasis): YA-CONTEST skryf direk in QLog se lêer. **File qlog.db** (Lêer qlog.db) leeg = die verstek een: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Blaai…) vir 'n ander lêer. Voor dit skryf, kontroleer YA-CONTEST die weergawe van die logboek se skema (getoets tot 45) en die kolomme wat nodig is: as dit hulle nie herken nie, skryf dit nie en sê dit. Met **Copia di sicurezza** (Rugsteunkopie) aan, kopieer dit voor die eerste skryf van elke sessie qlog.db langs die oorspronklike (`qlog.db.yacontest-data-ora.bak`, die laaste 5 word gehou). **Prova** (Toets) open die lêer slegs vir lees en wys sy skema.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST stuur elke QSO soos WSJT-X dit stuur na die **Indirizzo UDP di QLog** (QLog se UDP-adres) (verstek 127.0.0.1:2237; in QLog: Instellings › WSJT-X). Dit is die veiligste metode terwyl QLog oop is: QLog teken die QSO self aan, met sy stasieprofiel. As YA-CONTEST ook van WSJT-X op 2237 ontvang, verander een van die twee poorte.

Wat deurgaan: roepsein, datum en tyd, frekwensie, band, modus en submodus, verslae, gestuurde en ontvangde uitruil (STX/SRX en STX_STRING/SRX_STRING), lokator en afstand as daar is, CONTEST_ID (Cabrillo-naam van die kompetisie), operateur, roepsein en lokator van die stasie, DXCC-land, kontinent, CQ- en ITU-sones (uit cty.dat), drywing, kommentaar. ADIF-velde sonder 'n kolom in QLog (soos die volledige uitruil van YA-CONTEST) gaan in QLog se veld «fields» en kom weer uit in sy ADIF-uitvoere.

> ⚠ Waarskuwing: Met die Databasis-metode en QLog oop is die QSO's dadelik in die lêer, maar QLog se logboektabel verfris nie vanself nie: QLog lees die tabel weer wanneer jy die filter verander of soek, wanneer jy 'n QSO in QLog aanteken of by herbegin. YA-CONTEST skryf slegs nuwe rye en raak nooit QLog s'n nie: **regstellings en uitvees wat in YA-CONTEST gedoen is, bereik nie QLog nie** (met geeneen van die twee metodes nie); dit moet in QLog herhaal word.

## 14. Uitvoer en indien van die logboek

Kieslys **File › Esporta** (Lêer › Voer uit):

| Item | Lêer |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = dag van die eerste QSO), Cabrillo 3 met die opskrif en die kategorie van die kompetisie, die verklaarde telling en die QTC's. Dieselfde venster as **Prepara il Cabrillo per l'invio** (Berei die Cabrillo vir indiening voor) maak oop |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | een lêer per band (REG1TEST), nooit verskillende bande in dieselfde lêer nie: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, in die vouer wat jy kies; as die reëls 'n eie naam vereis, word dié gebruik (Romagna: `NOMINATIVO_432F.edi`); die modus van elke QSO in SSB/CW word uit die twee rapporte afgelei (2 syfers = foon, 3 syfers = CW): 1 SSB, 2 CW, 3 gestuur SSB en ontvang CW, 4 gestuur CW en ontvang SSB. Vir 'n gemengde QSO is dit genoeg om die ontvangde rapport reg te stel. Rapporte wat op s, a of m eindig (59s, 55a) bly soos jy hulle geskryf het en verander nie die modus nie |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (QSL-etikette (CSV vir druk)…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Opsomming van telling…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO's, punte en vermenigvuldigers per band, duplikate, QTC, ODX, telling |

Besonderhede van die Cabrillo, volgens die reëls:

- LOCATION: staat of seksie vir die VSA en Kanada, «DX» vir die ander; vir ARI Sezioni en 40/80 die ASC-kode (of NM);
- RST in die uitruiling net as die kompetisie dit voorsien;
- ontvangde volgnommer met 3 syfers («7» → «007»);
- IOTA-verwysings in die vorm met koppelteken (EU-031) in kompetisies met 'n IOTA-veld;
- senderkolom vir WRTC, vir die multi-two en vir die multi-single wat die mult-stasie toelaat;
- CQ WW RTTY: «DX» vir die stasies buite die VSA en Kanada; IOTA: CATEGORY-DXPEDITION.

**Invoer.** **File › Importa › Log Cabrillo, ADIF o EDI…** (Lêer › Voer in › Cabrillo-, ADIF- of EDI-logboek…) wys eers 'n opsomming van al die gekose lêers: roepsein, datums, nuwe QSO's en dié wat reeds in die logboek is, en die waarskuwings (ander kompetisie, ander roepsein, buite die tye). Met **Importa** (Voer in) maak die program 'n kopie van die logboek langs die oorspronklike en voeg die QSO's by, en slaan dié wat reeds teenwoordig is oor (dieselfde roepsein, band, modus en minuut; as daar in die lêer twee in dieselfde minuut is en in die logboek net een, kom die ander een by). In die WAE-kompetisies kom ook die **QTC's** uit die Cabrillo (ook dié van N1MM) by, ontvang en gestuur, sonder om dié wat reeds daar is te herhaal. **File › Importa › Definizione di contest N1MM (.udc)…** (Lêer › Voer in › N1MM-kompetisiedefinisie (.udc)…) voeg 'n kompetisie by (gestoor in `contest` in die profiel): kontroleer punte en vermenigvuldigers, die UDC beskryf hulle nie almal nie. **Modifica › Annulla ultima modifica al log** (Wysig › Ontdoen laaste wysiging aan logboek) verwyder alles saam, QTC's ingesluit, ook by die ander posisies.

**'n EDI-lêer invoer.** In die opsomming is 'n QSO reeds in die logboek as dit dieselfde stasie en band binne 10 minute het (waar die modus vir die duplikate tel, is CW en foon twee QSO's). Die `ERROR`-reëls bly uit.

Die logboek word by die organiseerder ingedien via sy webwerf of per e-pos, met die uitgevoerde Cabrillo- (of EDI-)lêer.

### Die Cabrillo vir indiening voorberei

**File › Prepara il Cabrillo per l'invio…** (Lêer › Berei die Cabrillo vir indiening voor…) gaan die logboek weer na en berei die lêer voor, in een enkele venster:

- die gekose **kategorie** en die ander moontlikes, met QSO's, punte, vermenigvuldigers en telling van elkeen en hoeveel QSO's sou uitval; **Passa a questa** (Kies hierdie een) verander dit;
- die **verklaarde telling**: dié van jou kategorie, nie van die hele logboek nie (as jy byvoorbeeld in 20 m is, tel die 20 m);
- **waarheen dit gestuur word** en die sperdatum, uit die reëls bereken: gaan dit op die kompetisie se webwerf na;
- die **bevindings**: ontbrekende data (naam, e-pos, operateurs), onvolledige uitruilings, sones op 00, QSO's buite die tye, bande of modusse wat nie voorsien is nie, en wat die reëlkontrole vind. Dubbelklik op 'n reël: stel die QSO reg.

**Salva il Cabrillo…** (Stoor die Cabrillo…) skryf die lêer; dit kan gestoor word ook as daar nog bevindings is. **Ricontrolla** (Kontroleer weer) doen die berekening oor. **Log inviato** (Logboek gestuur) merk in die logboek dat jy dit gestuur het, en word verwyder deur dit weer te druk; dit is ook in die venster van die EDI-logboeke.

**File › Quale categoria?…** (Lêer › Watter kategorie?…) wys net die vergelyking tussen die kategorieë, ook tydens die kompetisie. Die kontrole word daar of in **Dati e categoria** (Data en kategorie) afgeskakel: dan is die verklaarde telling dié van die hele logboek.

**Logboeke wat nog gestuur moet word.** By die begin herinner 'n venster aan die logboeke van kompetisies wat verby is en nog nie as gestuur gemerk is nie, met die sperdatum en die tyd wat oorbly (tot 7 dae daarna): **Apri il log** (Maak die logboek oop), **Log inviato** (Logboek gestuur) of **Ricordamelo la prossima volta** (Herinner my volgende keer). Dit word in dieselfde venster of in **Dati e categoria** (Data en kategorie) afgeskakel.

### Die EDI-logboeke vir indiening voorberei

**File › Prepara i log EDI per l'invio…** (Lêer › Berei EDI-logboeke vir indiening voor…) skryf dadelik een EDI-lêer vir elke gewerkte band in `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (in die draagbare weergawe in `profilo/EDI`; met **Cambia cartella…** (Verander vouer…) kies jy 'n ander een), plus die verslag `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, en kontroleer hulle soos die nasienrobotte doen (IARU/ARI-robot, VHFcc, UBN-verslae). Bo die opsomming per band: QSO's, duplikate, punte, telling, ODX, afdeling en kategorie. Daaronder die bevindings, band vir band en eers die foute: ontbrekende, ongeldige of 4-karakter-lokators; lokator wat verskil van dié in die databasisse (call history, MasterVHF, CALL3, vhf.csv: albei word gewys) of van dié wat dieselfde stasie op 'n ander band gegee het; lokator gelyk aan joune; frekwensie buite die band van die lêer; ongemerkte duplikate; QSO's buite die datums of langer as die duur van die kompetisie; RST en volgnommers wat ontbreek, nie numeries is nie, herhaal word of gapings het; moduskode wat nie met die RST's klop nie; ongeldige roepseine; onvolledige opskrif (PCall, PWWLo, PSect, PBand, RName, e-pos in RHBBS, operateurs vir multi-operateur, TName); punte, totale en ODX herbereken; ongewone afstande op die mikrogolwe. In Europa word die lokator nie tydens die kompetisie verander nie: 'n QSO wat met 'n ander lokator gestuur is, of lêers van verskillende bande met verskillende PWWLo, is foute. 'n Klik op 'n bevinding kies die QSO in die logboek (dubbelklik op die logboek om dit reg te stel); dan **Ricontrolla e riscrivi** (Kontroleer weer en herskryf). As die afdeling van die reëls nie gekies is nie, sê die venster so en **Dati e categoria…** (Data en kategorie…) laat jou dit kies. **Apri cartella** (Maak vouer oop) wys die lêers wat gereed is om na die kompetisie se webwerf op te laai. As jy 'n EDI-lêer met die hand verander het, herskryf die program dit nie vanself nie: dit vra **Tieni il mio** (Hou myne) of **Riscrivi** (Herskryf). 'n Lêer wat behou is, bly soos dit is, selfs as jy later die logboek regmaak; **Ricontrolla e riscrivi** (Kontroleer weer en herskryf) vra weer.

**Waarheen dit gestuur word.** Bo staan die adres waarheen die logboeke gestuur moet word, die sperdatum en die notas van die reëls, met **Apri** (Maak oop) om na die webwerf of die e-pos te gaan. Die program stuur niks vanself nie. As die bande op verskillende dae verval, sê die kolom **Entro il** (Sperdatum), langs elke band, sy eie datum; bo en in die herinnering by die begin staan die naaste een. In 'n groep in die IAC is daar een lêer vir elke operateur en vir elke band (hoofstuk 12).

**Afdeling en data van die stasie.** Die afdeling word band vir band in die tabel gekies. **Stazione per banda…** (Stasie per band…) hou drywing, antenna, hoogte en radio van elke band, en geld vir alle kompetisies; 'n leë veld neem die stasie se enkele waarde. As die operateurs wat in die lêer staan nie dié is wat die QSO's gemaak het nie, sê 'n reël dit en **Usa chi ha fatto i QSO** (Gebruik wie die QSO's gemaak het) stel hulle reg; **Elenco della stazione** (Stasie se lys) keer terug na die vorige een. Keuses wat band vir band gemaak is, geld net vir daardie logboek; as jy afdeling of operateurs in **Dati e categoria** (Data en kategorie) verander, geld die nuwes op alle bande.

**QSO's teen 0 punte.** Die QSO's «Non contare» (Moenie tel nie) verskyn as 'n `ERROR`-reël. Dié wat ná die einde gemaak is, verby die 6 uur van die kategorie, sonder lokator of met 'n lokator van 4 karakters waar 6 nodig is, bly met 0 punte in die lêer, buite die totale.

Die kontrole meld ook: 'n nog nooit gesiene roepsein wat byna dieselfde is as 'n bekende een uit dieselfde lokator, 'n lokator wat verskil van 'n stasie se gewone een, roepseine van meer as 14 karakters, reëls van meer as 75 karakters, letters met aksente, herhaalde of verkeerd geordende inskrywings in die opskrif.

### Statistiek en logboekkontrole

**Lêer › Statistiek en logboekkontrole…** skep webbladsye om te publiseer: telling, QSO's per uur en per band, kontinente, vermenigvuldigers, lande en 'n zoembare kaart met DXCC-lande, call areas, blokke en IOTA-groepe. In kompetisies met lokator is daar ook die afstande en die verste QSO's. Die bladsye maak ook sonder internet oop en kan net so na enige webruimte gekopieer word.

**Die oop kompetisie**: die bladsy van jou logboek.

**'n Vouer met logboeke**: die Cabrillo-, EDI- of `.yalog`-logboeke van verskeie stasies, byvoorbeeld dié wat 'n organiseerder ontvang het. Die program herken die kompetisie, herbereken die tellings en soek elke QSO in die logboek van die teenstasie. Die uitslae is:

| Uitslag | Betekenis |
|---|---|
| bevestig | die twee logboeke stem ooreen |
| nie verifieerbaar nie | die ander stasie het nie 'n logboek gestuur nie: die QSO tel |
| verkeerde roepsein | die QSO is in die logboek van 'n stasie met byna dieselfde roepsein: geskrap |
| verkeerde uitruiling | die geskrewe uitruiling is nie dié wat gestuur is nie: geskrap |
| nie in die ander logboek nie | die ander stasie het sy logboek gestuur, maar die QSO is nie daar nie: geskrap |
| ander band | die twee stasies het dit op verskillende bande geskryf: geskrap |
| ander tyd | die twee tye is te ver uitmekaar: die QSO tel, met 'n waarskuwing |
| nie toegelaat nie | buite die tyd, band nie deel nie of nie deur die reëls toegelaat nie: geskrap |

Die toegelate tydsverskil en straf word in die venster gekies. Die RST word nie vergelyk nie. Die QTC-reëls van die WAE word nie gekruiskontroleer nie. Die ranglys is 'n berekening van die program, nie die amptelike uitslag van die kompetisie nie.

**Vergelyking van 2–4 logboeke van dieselfde kompetisie**: 'n bladsy met telling en QSO's uur vir uur, QSO's en vermenigvuldigers per band, pouses en stasies wat net een gewerk het. Vir elke stasie word die gemiste vermenigvuldigers gelys, met die tyd en die roepsein van wie hulle gewerk het. Jou eie logboek van verskillende jare werk ook. Die bladsy bevat die QSO's van al die vergelykte logboeke: publiseer dit net as die mense wat hulle gemaak het, instem.

Onder elke stasie se kaart wys **Speel die kompetisie terug** die verbindings in die volgorde waarin hulle gekom het; met die skuifknop gaan jy na 'n bepaalde tyd.

In CW-kompetisies lys die kontrole ook die karakters wat die meeste verkeerd ontvang is, byvoorbeeld 5 as H geskryf: elkeen s'n in die private verslag, almal s'n op die beginbladsy.

Die resultaat kom in `Documenti/YA-CONTEST/statistiche`: die vouer `sito` is om te publiseer; die vouer `rapporti-privati` het 'n lêer per stasie met sy foute en **moet nie gepubliseer word nie**: elkeen kry sy eie. Op die bladsye is daar geen name, e-posadresse, adresse of presiese lokators van die stasie nie, net die blok (JN70).

Die IOTA-groepe verskyn op die kaart as jy die lys afgelaai het (**Instellings › Databasisse**): gevul dié wat op die gekose band gewerk is, met net 'n buitelyn dié wat op ander bande gewerk is. Net die gewerkte groepe kom op die bladsye, nie die lys nie.

Dieselfde sonder vensters, vanaf die opdragreël:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

Die eerste opdrag benodig net `--statistiche`, die tweede twee logboeke; die res kan weggelaat word.

## 15. Instellings, een venster op 'n slag

### Bande van hierdie posisie

Maak die eerste keer op elke rekenaar vanself oop, nooit tydens 'n kompetisie nie, en word weer oopgemaak by **Impostazioni › Bande di questa postazione…** (Instellings › Bande van hierdie posisie…) (ook uit die kieslys **Aiuto** (Hulp)). Merk die bande wat jy van hier af kan gebruik: die ander verdwyn uit knoppies, spotwaarskuwings en tabelle, maar word nie geblokkeer nie.

- As die radio na 'n band gaan wat nie gekies is nie, volg die program dit, log en sê dit een keer, met **Aggiungila** (Voeg dit by) of **Nascondi** (Versteek).
- QSO's wat reeds in die logboek is, is altyd sigbaar en tel altyd.
- As jy die venster toemaak sonder om te antwoord, bly al die bande.
- Om altyd alles te sien, skakel **Impostazioni › Nascondi le bande che questa postazione non usa** (Instellings › Versteek die bande wat hierdie posisie nie gebruik nie) af.

### Begeleide kontrole

By 'n nuwe installasie maak dit vanself oop by die eerste begin; wie opdateer, sien eerder, net een keer, 'n kort gids met slegs die **nuwe opsies**. Dit maak nie tydens 'n kompetisie oop nie. Jy maak dit weer oop wanneer jy wil by **Aiuto › Verifica guidata delle impostazioni…** (Hulp › Begeleide kontrole van die instellings…), en die kort een by **Aiuto › Opzioni nuove di questa versione…** (Hulp › Nuwe opsies van hierdie weergawe…). Net die stappe wat vir jou bande en jou toerusting nodig is, word gewys; **Mostra tutto** (Wys alles) wys al 16:

| Stap | Wat dit nagaan |
|---|---|
| Lingua (Taal) | taal van kieslyste en vensters |
| Stazione (Stasie) | roepsein en lokator |
| Bande di questa postazione (Bande van hierdie posisie) | die bande wat jy van hierdie rekenaar af gebruik, en of die VHF-module vanself oopmaak |
| Radio | CAT-verbinding, met die toets «leggi frequenza e modo» (lees frekwensie en modus) (lees net) |
| Trasmissione (Uitsending) | PTT, CW en RTTY, met 'n toets in die lug |
| Audio (Klank) | klankkaart van die radio, met die meting van die vlak (net luister) |
| Messaggi F1–F6 (Boodskappe F1–F6) | die eerste ses boodskappe |
| Avvisi in gara (Waarskuwings tydens die kompetisie) | modus of band nie toegelaat nie, einde van die kompetisie, reeds gewerkte stemme in grys |
| Contest VHF (VHF-kompetisies) | lokators, halwe QSO's, ruimte vir die CQ, en die begeleide opstelling van die VHF-module |
| Cluster e rete (Cluster en netwerk) | cluster, aanlyn telling en die ander dienste |
| Rotore e amplificatore (Rotor en versterker) | net as jy hulle van die rekenaar af beheer: bande van elke rotor, eindpunte, verbode sektore en die toets van 10° |
| Banche dati e ora (Databasisse en tyd) | cty.dat, MASTER.SCP en die rekenaar se horlosie |
| Copia di sicurezza (Rugsteunkopie) | die vouer vir die kopieë van die logboek |
| Aggiornamenti (Opdaterings) | of hulle vanself gesoek en geïnstalleer word |
| Funzioni facoltative (Opsionele funksies) | vrye invoer, Spasie wat die rapporte oorslaan, terugspeel van die laaste 30 sekondes, ver spots versteek: almal by verstek af |
| Riepilogo (Opsomming) | wat nog nagegaan moet word |

Langs elke stap staan ✓ (in orde), **!** (moet nagegaan word) of **–** (nie gebruik nie). **Avanti** (Volgende) (ook Enter) en **Indietro** (Terug) beweeg tussen die stappe; **Salta questo passo** (Slaan hierdie stap oor) gaan verder en die opsomming herinner jou daaraan; **Finisci dopo** (Voltooi later) (of Esc) maak toe, en by die volgende begin gaan dit van daar af voort; **Non mostrarla più** (Moenie dit weer wys nie) skakel dit af. Die keuses is dié van die vensters van hierdie hoofstuk: die gids maak dieselfde vensters oop. By die eerste begin word dit ook afgeskakel by **Impostazioni › Verifica guidata al primo avvio** (Instellings › Begeleide kontrole by die eerste begin). In die kort gids onthou **Finisci dopo** die stap, maar dit maak nie weer vanself oop nie: jy kry dit in **Aiuto** (Hulp). Dit word afgeskakel by **Impostazioni › Opzioni nuove dopo un aggiornamento** (Instellings › Nuwe opsies ná 'n opdatering).

> ⚠ Waarskuwing: In die stap **Trasmissione** (Uitsending) saai die knoppie TUNE werklik uit, vir die gekose sekondes. Koppel eers 'n kunslas, of stel die drywing op die minimum op 'n vry frekwensie van jou antenna se band. Dit begin net met 'n klik of met die spasiebalk, nooit met Enter nie; Esc stop dit. In die stap **Rotore e amplificatore** (Rotor en versterker) beweeg die knoppie **Prova: gira di 10°** (Toets: draai 10°) die antenna werklik, net met 'n klik; **STOP** stop dit.

### Stazione (Stasie)

| Veld | Wat dit doen |
|---|---|
| Nominativo (Roepsein) | jou roepsein |
| Locatore (6 caratteri) (Lokator (6 karakters)) | vir afstande, azimut en VHF-kompetisies |
| Zona CQ, Zona ITU (CQ-sone, ITU-sone) | by elke verandering uit die roepsein (cty.dat) afgelei; verander dit net as jy uit 'n ander sone werk |
| Sezione / stato (ARRL, RAC…) (Seksie / staat) | staat of seksie vir die VSA en Kanada; al die ander «DX», wat vanself ingevul word |
| Provincia (Provinsie) | afkorting van die provinsie (bv. NA): ARI DX, 40/80, Italiaanse kompetisies |
| Codice ASC Sezione ARI (ASC-kode van ARI-seksie) | bv. C08: gaan in die veld LOCATION vir ARI Sezioni en 40/80; leeg = nie lid nie (NM) |
| Club e numero socio (Klub en lidnommer) | vir klubkompetisies (bv. INORC 123, MF 456); leeg = volgnommer |
| Riferimento IOTA (IOTA-verwysing) | net as jy van 'n eiland af uitsaai (bv. EU-031) |
| Potenza (W) (Drywing) | |
| Antenna (Antenna) | |

Met OK word die kompetisie weer oopgemaak en die punte herbereken.

### Radio, keyer e audio (Radio, keyer en klank)

**Radio (CAT con Hamlib)** (Radio (CAT met Hamlib))

| Veld | Verstek | Wat dit doen |
|---|---|---|
| Collegamento (Verbinding) | nessuna radio | hoofstuk 10 |
| Radio | | model uit die lys van Hamlib |
| Porta COM del CAT (COM-poort van die CAT) | | net vir COM/USB-poort |
| Indirizzo IP della radio (IP-adres van die radio) | | net vir die LAN-netwerk |
| Porta di rete (Netwerkpoort) | 0 | 0 = standaard (Icom 50001, Kenwood 60000) |
| Utente della radio (Gebruiker van die radio) | | Icom: gebruiker uit die Netwerk-kieslys van die radio; Kenwood: administrateur of KNS-gebruiker |
| Password della radio (Wagwoord van die radio) | | |
| Audio dalla rete (Klank oor die netwerk) | af | klankontvangs en -uitsending via LAN |
| Account Kenwood (Kenwood-rekening) | amministratore (administrateur) | nie gemerk nie = geregistreerde KNS-gebruiker (die TS-990S het net een rekening) |
| Velocità (Spoed) | 19200 | baud van die CAT-poort |
| Porta condivisa (ponte interno) (Gedeelde poort (interne brug)) | aan | nodig wanneer CAT, PTT en sleuteling op dieselfde poort is |
| Indirizzo rigctld (rigctld-adres) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Hamlib-vouer) | leeg | leeg = libhamlib in die programvouer en in die standaardpaaie |
| DATA significa (DATA beteken) | volgens die kompetisie | wat die radio se DATA-modus beteken: volgens die kompetisie, RTTY of SSB (hoofstuk 10) |
| Se il CAT cade (As die CAT wegval) | aan | frekwensie in rooi, bevestiging van die band by die eerste QSO en QSO's gemerk om na te gaan (hoofstuk 10) |

**Tasto Invio** (Enter-sleutel) (hoofstuk 5)

| Veld | Verstek | Wat dit doen |
|---|---|---|
| Con Invio (Met Enter) | ESM | ESM soos N1MM, of CT/QARTest-styl |
| Scrittura libera (Vrye invoer) | af | die hele QSO in die roepseinveld, in enige volgorde (hoofstuk 5) |
| Con Spazio (Met Spasie) | af | Spasie slaan rapporte oor wat reeds ingevul is (59, 599); Tab gaan altyd deur al die velde |
| Run/S&P automatico (Run/S&P outomaties) | aan | F1 skakel oor na RUN, as jy die VFO van die CQ af wegdraai, gaan dit oor na S&P; net op HF |
| Cambio di stazione in S&P (Ander stasie in S&P) | aan | as jy die VFO draai, word 'n roepsein wat nog nie geroep is nie uit die veld verwyder; net op HF, verder as 300 Hz in CW en RTTY en 1 kHz in foon |
| Paese sconosciuto (Onbekende land) | aan | waarsku as cty.dat nie die roepsein ken nie |
| Con e senza /P (Met en sonder /P) | aan | waarsku as die stasie reeds met of sonder /P, /QRP, /M, /A in die logboek is |
| Manca un pezzo ('n Stuk ontbreek) | aan | met ESM in RUN, in kompetisies met lokator, vra Enter net wat ontbreek: LOC? of NR? |
| Doppi in RUN (Duplikate in RUN) | aan | met ESM werk Enter ook die duplikate; af: dit stuur die sleutel met «QSO B4» (by verstek F7) |
| Modo o banda non ammessi (Modus of band nie toegelaat nie) | aan | waarskuwing onder die velde, volgens die band in gebruik; die QSO word steeds gelog |
| Fine della gara (Einde van die kompetisie) | aan | aftelling in die laaste 15 minute; QSO's wat daarna gemaak word, tel 0 |
| QSO a metà in VHF (Halwe QSO's op VHF) | aan | van 50 MHz af op sit Alt+A hulle in die lys «Da finire» (Om te voltooi) |
| Operatori in gruppo (Operateurs in 'n groep) | aan | in die IAC, die reël «Operatore» (Operateur) onder die velde en die stasies om oor te doen (hoofstuk 12) |
| Locatore mai sentito (Lokator nooit gehoor nie) | aan | merk die QSO's met 'n lokator wat voorgestel en nie bevestig is nie |
| Locatore e paese (Lokator en land) | aan | waarsku as geen stasies van daardie land in daardie blok bekend is nie; nie in kompetisies via die Maan nie |
| Nominativi in attesa in CW (Wagtende roepseine in CW) | af | in RUN, met 'n roepsein in die waglys, sluit Enter die QSO af en roep dit die volgende een in een enkele boodskap |
| QSO incompleto (Onvolledige QSO) | waarsku dat die QSO nie geldig is nie | met Ctrl+Enter: vra, of stoor en gebruik die nommer op |

**Trasmissione** (Uitsending)

| Veld | Verstek | Wat dit doen |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (Vertraging PTT → CW) | 50 | 0–1000; word per band in die Tabella per banda (Tabel per band) verander |
| Ritardo PTT → RTTY (ms) (Vertraging PTT → RTTY) | 150 | 0–2000 |
| Coda del PTT (ms) (PTT-nasleep) | 30 | 0–2000; word per band in die Tabella per banda (Tabel per band) verander |
| Trasmissione letta dalla radio (Uitsending van die radio gelees) | aan | vra die radio of dit besig is om uit te saai, ook met die PTT van die mikrofoon of die voetskakelaar; skakel dit af as die radio altyd as in uitsending gewys word |
| IC-9700: MAIN e SUB (IC-9700: MAIN en SUB) | aan | logboek, nommers en rotor bly op die MAIN (hoofstuk 10); af: hulle volg die ontvanger wat op die radio gekies is |
| Tempo massimo di trasmissione (s) (Maksimum uitsendtyd (s)) | 120 | 0–3600; stop boodskappe en PTT van die program wat in die lug gebly het. 0 = geen perk nie, onder 15 geld 15 (hoofstuk 10) |
| Porta PTT (DTR/RTS) (PTT-poort) | leeg | hoofstuk 10 |
| Manipolazione CW (CW-sleuteling) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (CW-/Winkeyer-poort) | leeg | leeg = PTT-poort as die PTT op DTR/RTS van 'n ander poort is (koppelvlak met twee lyne: DTR = CW, RTS = PTT), anders CAT-poort |
| Velocità CW (WPM) (CW-spoed) | 28 | 10–60; daarna te verander met PgUp/PgDn |
| Peso del CW (CW-gewig) | 50 | 25–75 |
| Audio e PTT via TCI (Klank en PTT via TCI) | af | SunSDR / ExpertSDR: stemboodskappe, AFSK en TUNE in RTTY via TCI, PTT ingesluit |
| Indirizzo TCI (host:porta) (TCI-adres (host:poort)) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE (sekondes)) | 5 | 1–60 |
| Numeri tagliati in CW (Verkorte syfers in CW) | solo 5NN (net 5NN) | «solo 5NN», «5NN, 0 → T», «5NN, 0 → T, 9 → N» in die gestuurde volgnommer (bv. 001 → TT1) |
| Trasmissione RTTY (RTTY-uitsending) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (FSK-poort) | leeg | hoofstuk 8 |
| Tono mark (Hz) (Mark-toon) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter**: Beacon (Bakens) (by verstek aan), die knoppie **Tabella per banda…** (Tabel per band…) (transverter, versterker, PTT-tye en voorversterker van elke band), SDR sulla IF della radio (SDR op die IF van die radio) en die SDR se transverter: hoofstuk 10.

**Filtri della radio** (Filters van die radio)

| Veld | Verstek | Wat dit doen |
|---|---|---|
| Filtro per ogni modo (Filter vir elke modus) | aan | by elke modusverandering kry die radio die filter van daardie modus |
| CW, stretto / largo (Hz) (CW, smal / breed) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, smal / breed) | 250 / 500 | 200–3000, rondom die tone |
| SSB, stretto / largo (Hz) (SSB, smal / breed) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (CW-ontvangs)

| Veld | Verstek | Wat dit doen |
|---|---|---|
| Decodificatore CW (CW-dekodeerder) | aan | CW-teks uit die klankinset |
| DeepCW | aan waar beskikbaar | grys as die model of ONNX Runtime ontbreek (Windows 7-pakket) |
| Numeri abbreviati (Verkorte syfers) | aan | in die ontvangde volgnommer N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (CW-filter van die radio) | 500 | breedte wat gebruik word wanneer die radio nie sy eie deurgee nie: die dekodeerder soek daar en die waterval wys dit |
| Pitch CW (Hz) (CW-toonhoogte) | 600 | CW-toon by ontvangs, op die radio ingestel |
| Nominativo dal decodificatore (Roepsein uit die dekodeerder) | aan | in S&P gaan die herkende roepsein vanself in die leë veld; in RUN word dit net voorgestel |
| Decodifica guidata da MASTER.SCP e call history (Dekodering gelei deur MASTER.SCP en call history) | aan | roepseine van die dekodeerder en skimmers (CW en RTTY) vergelyk met MASTER.SCP, call history, logboek en band map; onsekeres met «?», ontvangde teks nooit herskryf nie |
| Skimmer audio (banda passante del ricevitore) (Klank-skimmer (deurlaatband van die ontvanger)) | aan | dekodeer al die CW binne die radio se filter gelyktydig en sit hulle in die band map (SKM) |
| Canali dello skimmer audio (Kanale van die klank-skimmer) | 8 | seine wat gelyktydig gedekodeer word (1–16) |
| SNR minimo dello skimmer audio (dB) (Minimum SNR van die klank-skimmer (dB)) | 10 | 4–30; laer = meer swak seine maar meer foute |

**Audio** (Klank): **Ingresso (dalla radio)** (Inset (van die radio)) en **Uscita (verso la radio)** (Uitset (na die radio)), by verstek die verstek-klankkaarte. Dan die **riduzione del rumore in SSB** (geraasvermindering in SSB) (RNNoise, by verstek af), die **Uscita per l'ascolto** (Luisteruitset) (die koptelefoon of luidsprekers **van die PC**: die skoongemaakte klank word net daar gehoor, nie van die radio nie; vir die terugspeel moet dit gekies word), die **Miscela** (Menging) (70 %) en die **Riserva audio** (Klankreserwe) (30 ms), die **Riascolto degli ultimi 30 secondi** (Terugspeel van die laaste 30 sekondes) (by verstek af) en die **Registratore dei QSO** (QSO-opnemer): hoofstuk 9.

**Schermo** (Skerm): **Disegno software** (Sagteware-weergawe) vir swart venster, flikkering of vasval met ou videodrywers; geld vanaf die volgende begin.

**Amplificatore** (Versterker): Modello (Model), Porta COM dell'ampli (COM-poort van die versterker), Velocità (Spoed; 0 = standaard van die model), Indirizzo IP (IP-adres; versterker op netwerk; leeg = COM-poort), Porta di rete (Netwerkpoort; 0 = standaard), Banda automatica (Outomatiese band, by verstek aan), Pannello SPE Expert (SPE Expert-paneel, by verstek aan).

**SO2R (dispositivo OTRSP)** (SO2R (OTRSP-toestel)): Dispositivo (Toestel, verstek geen), Porta COM del dispositivo (Toestel se COM-poort), Velocità (Spoed) (9600), Cuffie (Koptelefoon, verstek slegs die radio met die fokus), Banda al dispositivo (Band na die toestel) (af) en die knoppie **Prova manuale…** (Handtoets…). Besonderhede in hoofstuk 10, «SO2R: OTRSP-toestel».

**Antennarotors**: aparte venster (**Instellings › Antennarotors…**), met die oortjie Opsies (outomatiese draai, waarskuwing buite die bundel, verbode sektore in rooi) en vier oortjies Rotor (hoofstuk 10).

### Rete (Netwerk)

| Afdeling | Velde |
|---|---|
| Cluster / RBN / skimmer | Cluster (lys of eie adres), Indirizzo tuo n. 1 e n. 2 (Eie adres nr. 1 en nr. 2), Connetti all'avvio (Koppel by begin) |
| Band map | volgorde, vry gapings met kleur en afstande; Tieni gli spot scritti da persone (Hou spots wat deur mense geskryf is) (30 minute) en Tieni gli spot automatici (Hou outomatiese spots) (30 minute), van 5 tot 240; afstand van die CQ van 50 MHz af op, vanaf 'n swak stem (3000 Hz) en vanaf 'n baie sterk een (10000 Hz); Frequenza di chiamata (Roepfrekwensie) (waarskuwing, aan); Distanza per «Nascondi oltre… km» (Afstand vir «Versteek verder as… km») (800) (hoofstuk 11) |
| Altri programmi (Ander programme) | Messaggi UDP come N1MM (UDP-boodskappe soos N1MM), Destinazione (Bestemming) e RadioInfo subito oltre (Hz) (RadioInfo dadelik bo (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (Van 'n ander rekenaar) (af), Porta UDP (UDP-poort), Indirizzo multicast (Multicast-adres) |
| Punteggio online (Aanlyn telling) | Questo contest (Hierdie kompetisie), Tutti i contest (Alle kompetisies), Ogni (minuti) (Elke (minute)), contestonlinescore.com met Nominativo en Password COSB (COSB-roepsein en -wagwoord), contestscope.com, contest.run met Utente (Gebruiker) en Password, Altri server (Ander bedieners) met Utente en Password, Ultimo invio (Laaste versending) en Invia ora (Stuur nou) |
| Aggiornamento automatico (Outomatiese opdatering) | Cerca da solo le versioni nuove (Soek self na nuwe weergawes); Versione nuova (Nuwe weergawe) (laai dit af en installeer dit wanneer ek die program toemaak); Questa installazione (Hierdie installasie): soort, laaste kontrole en moontlike opdrag met die hand (hoofstuk 2) |
| Backup (Rugsteun) | Cartella di copia (Kopievouer); Senza cartella (Sonder vouer) (stel dit voor wanneer ek 'n nuwe kompetisie oopmaak); Log di una versione più nuova (Logboek van 'n nuwer weergawe) (waarskuwing, aan) |
| Club Log | Invia i QSO (Stuur QSO's), Anche nei contest (Ook in kompetisies), E-mail (E-pos), Password (Wagwoord), Nominativo del log (Roepsein van die logboek), Chiave API (API-sleutel) |
| QRZ.com | Cerca i nominativi (Soek roepseine), Utente (Gebruiker), Password (Wagwoord), Invia i QSO al logbook (Stuur QSO's na die logboek), Anche nei contest, Chiave API del logbook (API-sleutel van die logboek) |
| QLog | Invia i QSO a QLog (Stuur QSO's na QLog), Metodo (Metode: Database of UDP), File qlog.db en Sfoglia (Blaai), Copia di sicurezza (Rugsteunkopie), Schemi più recenti (Nuwer skemas), Indirizzo UDP di QLog (QLog se UDP-adres), Prova (Toets) |
| Multi-operatore (Multi-operateur) | Collega più postazioni (Koppel verskeie posisies), Questa postazione (Hierdie posisie), Nome (Naam), Indirizzo della principale (Adres van die hoofposisie), Porta TCP (TCP-poort), Parola segreta (Geheime woord), PC di fiducia (Vertroude rekenaars), Regole di trasmissione (Uitsaaireëls), Trasmettitore (Sender); Rete caduta (Netwerk af) (strook bo, aan); TX VIETATO (TX VERBODE) (rooi blok bo die logboek, aan); CQ automatico e QSO degli altri (Outomatiese CQ en ander se QSO's) (aan) |

Die betekenis is in hoofstukke 11, 12 en 13.

### Macro e messaggi vocali (Makro's en stemboodskappe)

Afdelings **Macro CW** (CW-makro's) en **Macro RTTY** (RTTY-makro's) (12 reëls elk; in die RTTY-afdeling ook **A capo automatico**, Outomatiese nuwe reël) en **Fonia (SSB)** (Foon (SSB)), elkeen ook **in S&P** (opsioneel: leeg = dieselfde boodskap as in RUN): hoofstukke 6 en 9. Met regsklik op 'n F-knoppie verander jy net een boodskap.

### Die kieslyste in kort

| Kieslys | Items |
|---|---|
| File (Lêer) | Nuwe kompetisie, Maak logboek oop, Stasielogboek, Maak logboekvouer oop; **Esporta** (Voer uit: Cabrillo, ADIF, EDI, CSV, QSL-etikette, opsomming van die telling); **Importa** (Voer in: Cabrillo-, ADIF- of EDI-logboek, N1MM-definisie, N1MM-makro's); Stuur QSO's na LoTW en QRZ; Kopieer hierdie kompetisie na die stasielogboek; Stuur hele logboek na Club Log; Stuur hele logboek na QLog; Berei die EDI-logboeke vir indiening voor; Berei die Cabrillo vir indiening voor; Watter kategorie?; Reëlkontrole; Verlaat (Alt+E); Statistiek en logboekkontrole |
| Modifica (Wysig) | Ontdoen laaste wysiging aan logboek (Ctrl+Shift+Z); Wysig gekose QSO of die laaste (Ctrl+Shift+S); Skrap gekose QSO (Del); Moenie die gekose QSO tel nie / tel dit weer (X-QSO); Vra voor daar geskrap word ja/nee; Sit die getikte roepsein in die waglys (Alt+A); Nota vir die huidige QSO (Alt+N); Verander die ontvangde rapport (Alt+V); Verander die gestuurde rapport (Alt+Shift+V) |
| Visualizza (Aansig) | Vermenigvuldigers per band en per modus (Ctrl+M); Aktiwiteitsure en pouses (Ctrl+O); Rate-verloop (Ctrl+R); Posisies in die netwerk en boodskappe (Alt+J); Skryf 'n boodskap aan die posisies (Alt+G); Telling (Alt+S); Band map wys/versteek (Ctrl+A); Panadapter (SDRplay / IC-7610); Logboek bo en spektrum onder; Maak die VHF-module oop; Geraasvermindering in SSB (Ctrl+Shift+N); Radio se filter smal / breed (Ctrl+Shift+F); Kaart in VHF-kompetisies ja/nee; Logboekreëls (almal, laaste 5, 10, 15, 20); Paneeluitleg; Lettertipes en grootte; **Tema** (Tema: die ses temas van NBMODES plus Arancione, Verde en Rosso); Bandopenings (uit die spots); Waar word ek gehoor (RBN) |
| Impostazioni (Instellings) | Stasie; Data en kategorie van hierdie kompetisie; Operateurs, elk met sy eie roepsein; Begeleide kontrole by die eerste begin ja/nee; Nuwe opsies ná 'n opdatering ja/nee; Bande van hierdie posisie; Versteek die bande wat hierdie posisie nie gebruik nie ja/nee; VHF-module vanself in VHF-kompetisies ja/nee; Radio, keyer en klank; Antennarotors; Netwerk; Makro's en stemboodskappe (met die knoppie vir die vouer `voce`); **Banche dati** (Databasisse: laai cty.dat en MASTER.SCP af, maak die vouer `dati` oop, IOTA-lys: aflaaibladsy en vouer, laai die databasisse weer) |
| Aiuto (Hulp) | Gebruikershandleiding (Shift+F1; soek in die teks Ctrl+F, volgende treffer F3), PDF-handleiding, Kortpadsleutels (Alt+H); Begeleide kontrole van die instellings; Nuwe opsies van hierdie weergawe; Bande van hierdie posisie; Gewysigde reëls, Kontroleer nou die reëls; Programopdaterings (Kontroleer nou, Installeer nou, Keer terug na die vorige weergawe, outomatiese kontrole, installasie by toemaak, toetsweergawes); diagnoselêer; Inligting en erkennings; Gedetailleerde log |

## 16. Kortpadsleutels

| Sleutel | Wat dit doen |
|---|---|
| Enter | ESM of log in CT-styl (hoofstuk 5); ná 'n klik op die logboek terug na die roepseinveld |
| Ctrl+Enter | log selfs as 'n veld nie die kontrole slaag nie; met 'n onvolledige uitruiling vra dit (hoofstuk 5) |
| Spasie, Tab | volgende veld, rapporte ingesluit; met die vrye invoer skei Spasie in die roepsein die stukke |
| Shift+Tab | vorige veld |
| Alt+V / Alt+Shift+V | gaan na die ontvangde / gestuurde rapport, met die tweede syfer reeds gekies |
| Ins | sy roepsein + uitruiling (in foon F5 + F2); met die veld leeg herhaal dit die uitruiling van die laaste QSO |
| + (ook van die syferpaneel) | CT-styl: F3 (TU) en log |
| F1–F12 | CW-/RTTY-makro's of stemboodskappe |
| Esc | stop die uitsending (ook TUNE en die tou van stemboodskappe), waar die fokus ook al is |
| Ctrl+F1 / Ctrl+F2 | volgende / vorige modus onder dié van die kompetisie (soos QARTest) |
| Alt+F1 / Alt+F2 | volgende / vorige band onder dié van die kompetisie en van hierdie posisie |
| Alt+F9 / Alt+F10 | CW-spoed −2 / +2 WPM |
| Ctrl+T | tune (slegs in CW) |
| Ctrl+Home / Ctrl+End | eerste / laaste QSO van die logboek |
| Alt+E | gaan uit die program; tydens die kompetisie, tydens uitsending of met 'n QSO wat half ingetik is, vra dit eers (**Chiudi** (Maak toe) C, **Resta** (Bly) R) |
| Ctrl+A | wys of versteek die bandmap / cluster |
| Ctrl+O | aktiwiteitsure en pouses (hoofstuk 5) |
| Ctrl+B / Ctrl+Shift+B | draai die rotors van die band na die stasie / stop alle rotors |
| Ctrl+Shift+F | radio se filter smal / breed in CW, RTTY en SSB (hoofstuk 10) |
| Ctrl+Shift+N | geraasvermindering in SSB (RNNoise) aan / af; net hoorbaar deur die koptelefoon wat aan die PC gekoppel is (hoofstuk 9) |
| Alt+F3 | spot na die cluster van die roepsein in die veld; met die veld leeg, van die laaste QSO met sy eie frekwensie, as dit minder as 10 minute oud is |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: jou eie roepsein op die huidige frekwensie (vra bevestiging waar die program weet dat dit verbode is; in die ander kompetisies moet jy dit self nagaan) |
| Alt+T | opdrag aan die cluster |
| Alt+N | nota vir die huidige QSO (bly in die logboek) |
| Ctrl+Shift+S | wysig die gekose QSO of die laaste een (gestuurde volgnommer) |
| Alt+R / Alt+S / Alt+Z / Alt+M | bring die paneel Punti (Punte) in sig (rate, opsomming, sones, vermenigvuldigers) |
| Ctrl+R | venster «Andamento del rate» (Rate-verloop) (QSO's per uur, beste 60/10 minute, projeksie, doelwit) |
| Ctrl+M | venster van die vermenigvuldigers per band en per modus |
| Alt+W | maak die invoerreël skoon |
| Alt+U | RUN / S&P |
| Ctrl+Q | keer terug na die frekwensie en die modus van die CQ, in RUN |
| Alt+A | sit in RUN die getikte roepsein in die waglys en maak die veld vry; van 50 MHz af op, as jy hom reeds geantwoord het, sit dit hom onder die QSO's om te voltooi |
| Alt+D | in 'n groep in die IAC, met **Copia dal log precedente** (Kopieer uit die vorige logboek) oop: die eerste stasie om oor te doen gaan na die velde (hoofstuk 12) |
| Alt+O / Alt+P / Alt+X | met 'n waarskuwing van die VHF-module op die skerm, op die eerste reël: Vai (Gaan), Rispondi (Antwoord), Sposta (Skuif), Riprova (Probeer weer) of Scrivi in chat (Skryf in klets) / wag 5 minute (net skeds) / maak toe |
| Alt+Y / Alt+Shift+Y | speel die laaste 30 sekondes wat ontvang is terug / stoor dit in 'n lêer (hoofstuk 9) |
| Alt+J, Alt+I | multi-operateur: posisies in die netwerk en boodskappe, maak oop en toe (hoofstuk 12) |
| Alt+G | multi-operateur: skryf 'n boodskap aan al die posisies of aan net een |
| Ctrl+Shift+Z | ontdoen die laaste wysiging aan die logboek |
| Ctrl+Z | QTC-sessie (WAE-kompetisies): ontvangs, dan uitsending, dan toe |
| Alt+Q | QTC-venster van die WAE: ontvangs, of stuur van die reeks van buite Europa |
| Shift+Alt+Q | vra «QTC?» in CW of RTTY |
| Ctrl+K, Alt+K | in CW die CW-sleutelbord; in RTTY die paneel vir vrye teks |
| Ctrl+↑ / Ctrl+↓ | vorige / volgende spot wat nie 'n duplikaat is nie, nie onseker is nie en nie deur die filters versteek is nie (skakel oor na S&P; nie tydens uitsending nie) |
| PgUp / PgDn | CW-spoed ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotor na die stasie |
| Alt+Shift+L | rotor, lang pad |
| Del (op die logboek) | skrap die gekose QSO, ná bevestiging |
| Alt+H | venster met kortpadsleutels (ook **Aiuto › Tasti rapidi**, Hulp › Kortpadsleutels) |

**Comandi nel campo nominativo** (Opdragte in die roepnaamveld) (soos in QARTest: tik hulle in en bevestig met Enter):

| Opdrag | Uitwerking |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | verander die modus |
| BM | wys of versteek die bandmap (= Ctrl+A) |
| RPT / NORPT | outomatiese CQ aan / af: met RPT aan, in RUN, begin F1 (of Enter met die veld leeg) die CQ, wat homself herhaal ná 'n pouse van 3 s vanaf die einde van die boodskap; dit stop sodra jy 'n roepsein tik, as jy van frekwensie verander, met Esc, met 'n ander makro, deur na S&P oor te skakel, as die boodskap nie uitgaan nie of met NORPT |
| RPTn | soos RPT met 'n pouse van n sekondes (bv. RPT5), wat as instelling bly |
| CWABBREV of CWA | afgekorte syfers in die CW-volgnommer, elke opdrag gaan na die volgende stap: geen → 0 = T → 0 = T en 9 = N |
| NOCWABBREV of NOCWA | CW-volgnommer met syfers (599 bly 5NN) |
| LEADINGZERO of LZ / NOLEADINGZERO of NOLZ | CW-volgnommer met of sonder voorloopnulle (001 / 1) |
| IMPORTCAB | voer 'n Cabrillo-, ADIF- of EDI-logboek in |
| RUN / MULT | hierdie rekenaar is RUN (TX1) of MULT (TX2); met net een rekenaar geld dit vir die QSO's wat volg, as die kategorie twee seine het |
| OPON | verander die huidige operateur (gaan in die QSO's, ook in dié van WSJT-X); wanneer jy 'n ander logboek oopmaak, keer dit terug na dié van die stasie. In die IAC kies dit die operateur van die groep, wat sy eie roepsein saambring |
| CLEARLOG | vee alle QSO's en QTC's in die logboek uit, nadat jy CANCELLA getik het om te bevestig. Eers maak dit 'n kopie daarvan langs die logboek (die laaste 5 bly): as die kopie nie slaag nie, word niks uitgevee nie. In multi-operateur net op die hoofposisie |
| SAVELOGX | kopie van die logboek in die wortel van skyf X (slegs Windows), bv. SAVELOGE; as dit nie slaag nie, word dit gesê |
| 'n getal | QSY: frekwensie in kHz (of net die kHz binne die huidige band) |

| Muis | Waar | Wat dit doen |
|---|---|---|
| klik / regsklik | modusknoppie | volgende modus (op HF ook RTTY) / alle modusse |
| regsklik | F-knoppie | maak die makro van daardie sleutel oop, in die stel in gebruik (RUN of S&P) |
| klik | band in die strook | QSY na daardie band |
| klik / Ctrl+klik | status van die versterker | OPER/STBY / herstel van die alarms |
| regsklik | status van die versterker (SPE Expert) | paneel van die Expert |
| dubbelklik | logboekreël | wysig die QSO |
| klik / regsklik | stasie onder die QSO's «Da finire» (Om te voltooi) | herstel frekwensie, modus en velde / draai die antenna of verwyder dit |
| klik / regsklik | «↺ 30 s» in die balk onder | speel die laaste 30 sekondes terug / stoor dit in 'n lêer |
| klik | roepsein in die Check partial | na die roepseinveld |
| klik | spot | QSY, modus van die spot, roepsein, S&P; 'n tweede klik op 'n spot «UP 2» skakel split aan |
| klik | merk «CQ» in die band map | keer terug na die CQ, soos Ctrl+Q |
| klik / Shift+klik / regsklik | Testo ricevuto (Ontvangde teks) | roepsein / uitruiling / letters ↔ syfers |
| Ctrl+klik | roepsein in die Testo ricevuto (Ontvangde teks) (CW en RTTY) | in die waglys (hoofstuk 5) |
| regsklik | Ontvangde teks in CW, of weg van die woorde in RTTY | kieslys «Vee die teks uit» |
| regsklik | bandmap | verwyder die spot onder die muis, dié van die band of almal; «… è di…» (… is van…) |
| regsklik | logboekreël | wysig die QSO |
| Ctrl+regsklik | logboekreël | kieslys van daardie QSO: wysig, moenie tel nie, skrap, «… è di…» (… is van…), luister weer; en sigbare reëls |
| regsklik | leë deel van die logboek | sigbare reëls; vir die gekose QSO: wysig, moenie tel nie, skrap, «… è di…» (… is van…), luister weer |
| klik op − en +, muiswiel | CW-spoed langs TUNE | ±1 WPM |
| klik, rolwiel | watervalle | hoofstukke 7 en 8 |

## 17. Reëls: maandelikse kontrole en ingeslote kompetisies

### Ingeslote kompetisies

Die definisies is 435 JSON-lêers in `data/contests/`; die volledige lys, met Cabrillo-kode, modusse en status van die reëls, is in `docs/CONTEST.md`. Elke definisie kom uit die amptelike reëls; dié wat as «da verificare» (moet nagegaan word, so sowat vyftig) gemerk is, moet voor die kompetisie met die reëls vergelyk word. Die lyste van toegelate waardes (provinsies, state, seksies, distrikte…) is in `data/lists/`; in dieselfde vouer kan die `.sec`-lêers van N1MM en `.mlt`-lêers van QARTest bygevoeg word.

### Maandelikse kontrole

Een keer per maand, twee minute ná die begin en sonder om te steur, laai die program die amptelike bladsye van die reëls af (301 kompetisies het 'n adres) en vergelyk hulle met die vorige keer. Die eerste kontrole teken net die beginsituasie aan.

- **Aiuto › Controlla adesso i regolamenti** (Hulp › Kontroleer die reëls nou): kontrole dadelik ('n paar minute).
- **Aiuto › Regolamenti cambiati…** (Hulp › Veranderde reëls…): datum van die laaste kontrole en die kompetisies waarvan die bladsy verander het; 'n klik op 'n reël maak die amptelike bladsy oop. Gaan die reëls weer na en, indien nodig, punte en vermenigvuldigers.

As daar veranderde reëls is, sê 'n boodskap in die balk onder dit.

## 18. Probleme en diagnoselêers

### Foute

'n Onverwagte fout maak nie die program toe nie: die uitsending stop, die waarskuwing **Errore imprevisto** (Onverwagte fout) verskyn met die rede en jy gaan voort.

Die foute word geskryf in `errori.log` in die vouer `diagnosi` van die profiel (**Aiuto › Apri cartella della diagnosi**, Hulp › Maak diagnosevouer oop). Bo 2 MB word die lêer `errori.log.1` en 'n nuwe een word oopgemaak.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Hulp › Skep diagnoselêer (om na die ontwikkelaar te stuur)…) stoor 'n zip waar jy kies, met:

- `sistema.txt`: weergawe, stelsel, verwerkers, AVX2, klank, DeepRTTY, DeepCW, kompetisie, QSO's, databasisse, radio;
- `errori.log` (en `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: die instellings sonder wagwoorde, sleutels, e-posadresse, gebruikers en adresse.

Niks word vanself gestuur nie: die zip stuur jy self as jy wil.

### Gedetailleerde log

**Aiuto › Registro dettagliato › Acceso** (Hulp › Gedetailleerde log › Aan) skryf in `dettaglio.log` (vouer `diagnosi`) wat die program doen, met tye en foute. By verstek is dit af: skakel dit aan, herhaal die probleem en skep die diagnoselêer. In dieselfde kieslys kies jy die onderwerpe (radio, oudio, netwerk, panadapter, kontes) en vee jy die log uit.

Die onderwerp **Alle spots en die band map** skryf elke cluster-reël, die verworpe spots met die rede, die geskuifde stasies, die SSB?-merke en die klikke. Dit is baie reëls: as jy dit nie nodig het nie, skakel dit af.

Tye is in UTC, en gelyke reëls kort ná mekaar word getel. Hoogstens 4 lêers van 5 MB bly oor. Wagwoorde, sleutels en e-posse word verwyder en die lokator word tot 6 karakters verkort; roepseine en gestuurde boodskappe bly.

As die program nie oopmaak nie, begin dit met `--verboso`: dit teken alles van die eerste oomblik af aan, net vir daardie keer. Die VHF-module skryf in `dettaglio-vhf.log`.

### Algemene probleme

| Probleem | Wat om te doen |
|---|---|
| «il PTT non è pronto» (die PTT is nie gereed nie) | die PTT-poort is nie daar nie of die radio antwoord nie: kontroleer die kabel en **PTT** in Impostazioni › Radio (Instellings › Radio). By die volgende boodskap probeer die program weer |
| «Hamlib non trovata» (Hamlib nie gevind nie) | Windows: Hamlib is in die pakket; Linux: installeer `libhamlib4`; macOS: Hamlib van Homebrew; of vul die **Cartella di Hamlib** (Hamlib-vouer) in |
| «La porta del CAT è aperta da Hamlib» (Die CAT-poort is deur Hamlib oopgemaak) | skakel **Porta condivisa (ponte interno)** (Gedeelde poort (interne brug)) aan om DTR/RTS op dieselfde poort te gebruik |
| «CAT perso» (CAT weg), frekwensie in rooi | die radio antwoord nie: gaan kabel, kragtoevoer en poort na. Die logboek gaan voort; bevestig die band by die eerste QSO (hoofstuk 10) |
| «PTT non rilasciato: controlla la radio» (PTT nie losgelaat nie: kontroleer die radio) | kyk of die radio nog uitsaai en skakel dit, indien nodig, af; Esc probeer weer. Dikwels is dit radiofrekwensie in die USB-kabel (hoofstuk 10) |
| die seriële poort gaan nie oop op Linux nie | voeg die gebruiker by die groep `dialout` |
| RTTY in FSK saai nie uit nie | kontroleer FSK-poort en -lyn, of kies AFSK |
| «WSJT-X non collegato» (WSJT-X nie gekoppel nie) | poort 2237 word deur 'n ander program gebruik: gebruik die multicast-adres 224.0.0.1 |
| CW-dekodeerder nie beskikbaar nie | die klankinset kan beset wees: die program probeer 5 keer weer; kontroleer die klank-**Ingresso** (Inset) |
| swart venster, flikkering, vasval | **Disegno software** (Sagteware-weergawe) in Radio, keyer e audio; of begin met `--render=software` (of `--render=wgl` vir OpenGL) |
| die rekenaar is stadig met dekodeerder C | die ligte modus begin vanself op rekenaars sonder AVX2 met 1–2 verwerkers; die veranderlike `YA_DEEPRTTY=low` dwing dit af, `full` skakel dit af |
| «Nessuna banca dati» (Geen databasis) | kopieer Master.dta, MASTER.SCP of call history na die vouer `dati`, of laai MASTER.SCP van die kieslys af |
| «Cluster non collegato» (Cluster nie gekoppel nie) | kies 'n nodus en skakel **Connetti all'avvio** (Koppel by begin) aan; die roepsein moet in Stazione (Stasie) wees |

### Toetse sonder radio

Die omgewingsveranderlikes `YA_RTTY_WAV` en `YA_CW_WAV`, met die pad na 'n WAV-lêer, dien as klank van die radio, intyds en herhaaldelik: hulle dien om die RTTY- en CW-dekodeerders sonder radio te toets.

## 19. Lisensie en erkennings

YA-CONTEST is vrye sagteware: GNU General Public License v3.0 of later (lêer `LICENSE`). Geen waarborg nie. Outeur: IC8TEM.

| Deel | Erkennings |
|---|---|
| RTTY-enjin | IonoTTY van OK2ZAW (GPL-3) |
| Dekodeerder C | DeepRTTY van e04, uitgevoer soos in IonoSpotter |
| CW-dekodeerder en -waterval | CWKey van IZ0JNY (GPL-3), saam met IC8TEM ontwikkel; kleurpalet uit IP-TRX-CTRL van IC8TEM |
| DeepCW | netwerk van e04 (deepcw-engine, MIT), oorgedra na C# deur IZ0JNY, met ONNX Runtime (MIT, Microsoft) |
| CAT en rotors | Hamlib (LGPL-2.1) |
| Rotors en CALL3 | idees en drywers uit YA-ROT van IC8TEM |
| Icom oor die netwerk | oorgedra van wfview (GPL-3), self gebaseer op kappanhang (HA2NON, ES1AKOS, W6EL) |
| Kenwood- en Yaesu-scope | Kenwood se opdraghandleidings; formate (net die data) van wfview en n1mm-scope-bridge deur N0RC (GPL-3), Yaesu_ACC_Spectrum deur MM5AGM (GPL-3), open890 en ts890-n1mm-spectrum deur G4IVV (MIT) |
| Afgeleë stasie IP-TRX-CTRL | protokol, enkripsie, paring, kodek en Icom-scope oorgeneem uit IP-TRX-CTRL van IC8TEM (AGPL-3.0, deur die outeur in YA-CONTEST onder GPL-3.0 hergebruik) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), volgens libopus van Xiph.Org en ander |
| Italab | uit PC Controller 1K van IC8TEM |
| Dank aan | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Klank | miniaudio |
| Geraasvermindering in SSB | RNNoise 0.1.1 deur Jean-Marc Valin, Xiph.Org en Mozilla (BSD-3-Clause, lêer `RNNOISE-BSD.txt`) |
| Lande | cty.dat van AD1C (country-files.com) |
| CQ- en ITU-sones | HB9HIL/hamradio-zones-geojson (MIT) |
| Kaart van die statistiek | kuslyne en grense van Natural Earth (openbare domein); kaartstyl en call areas uit YA-PROP deur IC8TEM (GPL-3), gebiede afgelei van Tim Makins se webwerf EI8IC |
| Stuur na QLog | formaat van die databasis en van die UDP-boodskappe afgelei uit die kode van QLog van OK1MLG (GPL-3) |
| Koppelvlak | Avalonia (MIT); lettertipes Inter en Roboto Mono (SIL Open Font License) |
| Idees vir RTTY | MMTTY (AFC, ATC, waterval), 2Tone van G3YYD (raised cosine, demping van een toon, Repeat Match) |
| Stemboodskappe | soos WavPTT |
| VHF-module | ON4KST-klets en aircraft scatter uit NBMODES-IC8TEM (GPL-3, IC8TEM); formaat van die ON4KST-protokol uit KST4Contest van DO5AMF (GPL-3); UDP-formaat van AirScout van DL2ALF; bande uit die naam in die klets, idee en voorbeelde uit wtKST van DL2ALF en DL8AAU (GPL-3); terrein Copernicus DEM (DLR, Airbus, EU/ESA) |
| Inspirasie | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Kompetisiereëls | uit die amptelike reëls van die organiseerders |

**Aiuto › Informazioni e crediti** (Hulp › Inligting en erkennings) wys weergawe en erkennings binne die program.

## 20. VHF-module: ON4KST-klets en aircraft scatter

Die VHF-module is 'n tweede program, **YA-CONTEST-VHF**, bedoel vir 'n tweede skerm tydens VHF/UHF-kompetisies. Dit word saam met YA-CONTEST geïnstalleer (in die Start-kieslys: «YA-CONTEST VHF») maar begin slegs as YA-CONTEST reeds loop: anders verskyn 'n waarskuwing en dit sluit. Net een op 'n slag kan oop wees: as jy dit weer oopmaak, sê 'n waarskuwing dat daar reeds een is. So bly die hoofprogram lig. In VHF-kompetisies wat een van hierdie posisie se bande gebruik, maak dit vanself oop, sonder om die sleutelbord oor te neem, en sluit dit saam met die program. In kompetisies wat ook HF-bande het, maak dit eers oop wanneer die radio na een van daardie bande van 50 MHz af op gaan. As jy dit self toemaak, kom dit nie terug voordat jy van kompetisie verander nie. Dit word ook oopgemaak by **Visualizza › Apri il modulo VHF** (Aansig › Maak die VHF-module oop); dit word afgeskakel by **Impostazioni › Modulo VHF da solo nei contest VHF** (Instellings › VHF-module vanself in VHF-kompetisies).

> ℹ Nota: Die verbinding tussen die twee programme is plaaslik (127.0.0.1, poort 12071). Dit word aangeskakel in **Impostazioni › Rete… › Collegamento modulo VHF** (Instellings › Netwerk… › Verbinding met VHF-module) (by verstek aan).

### Wat dit van YA-CONTEST neem

- jou roepnaam en jou lokaliseerder, die kompetisie en sy bande;
- die logboek: wie jy reeds gewerk het en op watter bande;
- die band van die radio;
- die roepnaam wat jy in die veld tik: as dit in die klets is, word dit die gekose stasie.

Vanuit die module kan jy die gekose roepsein na YA-CONTEST stuur (**Metti nel campo** (Sit in die veld), of dubbelklik op die gebruiker) en die rotor na hom laat draai (**Gira il rotore** (Draai die rotor)); vanuit die skeds ook die frekwensie en die modus (sien **Sked** hieronder). Die lokator kom in as voorgestel, om te bevestig. As daar in die velde 'n volledige QSO is wat nie gelog is nie, waarsku die eerste opdrag en word die tweede uitgevoer; tydens uitsending word die opdrag nie uitgevoer nie.

### Begeleide opstelling van die VHF-module

**Procedura guidata** (Begeleide opstelling), langs **Impostazioni…** (Instellings…), stel die module een bladsy op 'n slag op: verbinding, klets, waarskuwings, vliegtuie, antenna, luistertoer, terrein en tropo, panadapter, opsionele funksies. Dit wys net die bladsye wat nuttig is vir die bande van die kompetisie en vir die gekoppelde toerusting; **Mostra tutto** (Wys alles) wys hulle almal.

- **Avanti** (Volgende) bevestig en stoor die bladsy; **Salta** (Slaan oor) laat dit soos dit was.
- **Finisci dopo** (Voltooi later) (of Esc) gaan uit en hou wat jy bevestig het; **Annulla** (Kanselleer) herstel alles soos dit was.
- **Prova la chat** (Toets die klets) en **Prova le fonti** (Toets die bronne) begin net met die klik.
- Die eerste keer stel 'n reël bo dit voor, nooit tydens 'n kompetisie nie: **Comincia** (Begin) maak dit oop, **Togli questa riga** (Verwyder hierdie reël) verwyder dit vir altyd.

### ON4KST-klets

Jy het 'n rekening op on4kst.org nodig (roepsein en wagwoord). Tik hulle in die **Procedura guidata** (Begeleide opstelling) of in die module se **Impostazioni…** (Instellings…); die wagwoord word in duidelike teks gestuur, gebruik dus een slegs vir die klets. Die kamer word outomaties volgens die band gekies (50/70 MHz, 144/432 MHz, mikrogolwe…) of met die hand, en staan altyd in die statusbalk. As jy van band verander en 'n ander een nodig is, verskyn **Passa a …** (Skakel oor na …): dit verander net as jy dit druk.

- Links die boodskappe: in oranje dié vir jou, in geel dié van die gekose stasie, in grys joune.
- Regs die gebruikers met lokaliseerder, IARU-afstand in km, asimut, volgende aircraft scatter-venster (✈) en bande reeds gewerk. In **groen** wie nog op die huidige band gewerk moet word, in **grys** wie reeds gewerk is; in kursief wie afwesig is. **Nascondi già collegati** (Versteek reeds gewerk) haal hulle uit die lys. Baie mense skryf die bande in hul naam («Ronny 2m-9cm», «23/13/6/3», «SWL»): die module wys hulle ná 'n «+», en wys in **ligblou** wie net ander bande aandui. Bo die lys kies jy die volgorde (roepnaam, asimut, afstand), die maksimum afstand in km, **Nascondi assenti** (Versteek afwesiges) en **Solo questa banda** (Net hierdie band); wie geen bande aandui nie, bly altyd in die lys.
- **Enter** stuur die boodskap; met **Diretto a …** (Direk aan …) aan word dit 'n «/cq NOMINATIVO …» net vir die stasie wat daarlangs staan. Daardie roepsein verander jy deur 'n stasie te kies; terwyl jy tik, verander dit nie vanself nie, ook nie as jy in YA-CONTEST 'n ander roepsein in die veld sit nie.
- Die **knoppies van die klaar boodskappe** (Sked ora (Sked nou), Ti chiamo (Ek roep jou), Aspetta (Wag), Grazie (Dankie)…) skryf die teks in die reël: jy lees dit deur en stuur dit self. Hulle word in **Impostazioni…** (Instellings…) verander, een per reël, «scritta | testo» (etiket | teks), hoogstens 12; in die teks geld `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` en `{TIME+10}`. Leë lys = geen knoppies nie.
- Tydens 'n kompetisie, as die data van die QSO in die boodskap is (rapport met nommer of lokator), sê 'n waarskuwing dit, want baie reëls verbied dit om dit in die klets oor te dra; om dit te stuur, is 'n tweede Enter nodig.
- As jy die ou boodskappe lees, skuif die lys nie: **↓ N nuovi** (↓ N nuut) bring jou na onder.
- Wanneer iemand aan jou skryf, of die klets wegval, verskyn 'n geel strook ook in YA-CONTEST: **Rispondi** (Antwoord) (Alt+O) berei die antwoord voor. As daar reeds 'n boodskap vir 'n ander stasie in die blokkie is, bly dit daar en sê die module dit: stuur dit of vee dit uit, en antwoord dan.

> ⚠ Waarskuwing: Die module skryf nooit vanself in die klets nie: elke boodskap kom van jou.

### Sked

Onder die gebruikers is die paneel **Sked**. Die module lees die boodskappe tussen jou en 'n ander stasie (direk, of publiek met jou roepsein) en herken sked-voorstelle met frekwensie en tyd, byvoorbeeld «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Dit verstaan die sked-woorde (voorstelle, bevestigings, «dankie vir die QSO», kansellasies, «oor 5 minute», «nou») in Engels, Italiaans, Duits (ook Switserse, Oostenrykse en Luxemburgse), Frans (ook Belgiese), Nederlands/Vlaams, Deens, Sweeds, Noors, Yslands, Fins, Estnies, Letties, Litaus, Pools, Tsjeggies, Slowaaks, Sloweens, Kroaties, Serwies, Bosnies, Montenegryns, Masedonies, Bulgaars, Russies, Oekraïens, Belarussies, Roemeens, Hongaars, Albanees, Grieks, Turks, Spaans, Katalaans, Galisies, Baskies, Portugees, Maltees, Iers, Wallies, Georgies en Armeens (ook in Latynse letters en sonder aksente geskryf). Vir elke sked: UTC-tyd, roepsein, lokator (uit die boodskap of uit die gebruikerslys), frekwensie, band, modus en status.

| Status | Wanneer |
|---|---|
| proposto (voorgestel) | een van die twee stasies het frekwensie en tyd voorgestel |
| confermato (bevestig) | 'n «ok», «cfm», «rr», «va bene»… het aangekom (ook in dieselfde boodskap as die voorstel) |
| fatto (gedoen) | die QSO met daardie stasie op daardie band is in die YA-CONTEST-logboek, of «tnx qso» het in die klets aangekom |
| scaduto (verval) | 15 minute het sedert die vasgestelde tyd sonder QSO verbygegaan |
| annullato (gekanselleer) | een van die twee het in die klets opgegee |

- Drie minute vooraf (word in **Impostazioni…** (Instellings…) verander) en op die tyd verskyn 'n geel strook, hier en in YA-CONTEST, wat bly totdat jy antwoord: **Vai** (Gaan) (Alt+O), **Aspetta** (Wag) 2, 5 (Alt+P) of 10 minute, of ✕ (Alt+X). Die ry van die sked word **oranje**, en op die tyd **pers** vir twee minute. Met **Suono** (Klank) hoor jy ook die stelsel se waarskuwingsklank.
- Bevestigde skeds en die voorstelle van ander waarsku, nie jou eie uitnodigings sonder antwoord nie: dié bly in geel en word 5 minute ná die tyd verwyder.
- 'n Waarskuwing verskyn ook as twee skeds minder as 5 minute uitmekaar is, of as die QSO ná 5 minute nie daar is nie: **Sposta …** (Skuif …) en **Riprova…** (Probeer weer…) berei die boodskap voor, jy stuur dit self.
- **Vai** (Gaan) (of dubbelklik op die ry, of Enter): YA-CONTEST gaan na die frekwensie van die sked (die ware een: die program sorg vir die transverter), stel die modus, sit roepsein en lokator in die veld en, met **Gira il rotore** (Draai die rotor) aktief en 'n rotor opgestel, draai die antenna na die stasie. **Shift+klik** op Vai (of die kieslysitem met regsklik) draai via die lang pad. Tydens uitsending doen **Vai** niks nie en bly die waarskuwing.
- **Nuovo…** (Nuut…), **Modifica…** (Wysig…) en **Elimina** (Skrap) (of die Del-sleutel) is vir skeds wat per stem, per telefoon of in 'n ander klets gemaak is. Met regsklik kan jy ook die status verander.
- Skeds word per sessie gestoor, in die vouer `sked` van die profiel: as jy dieselfde logboek weer oopmaak, vind jy die lys weer.

> ℹ Nota: Die herkenning is versigtig: 'n boodskap sonder 'n frekwensie binne die bande van die kompetisie, of sonder 'n tyd of 'n sked-woord (sked, QRV, pse, try, ok…), skep niks nie. As 'n sked ontbreek, voeg dit by met **Nuovo…** (Nuut…).

### Aircraft scatter

Wanneer 'n stasie gekies is, soek die module die vliegtuie wat in die volgende 15 minute bo die radiohorison van albei verbygaan, naby die pad (gang van 25 km). Vir elkeen wys dit die begin, die duur, die vlug, die vlugvlak, die afstand van die pad en die elevasie soos van jou en van die DX gesien. In pers die vensters wat nou oop is, in rooi dié wat binne 3 minute oopgaan. **Testo AS in chat** (AS-teks in die klets) berei 'n boodskap voor met die tyd van die sterkste refleksie tussen 2 en 15 minute, om na te lees en te stuur; die reël **Da proporre** (Om voor te stel) sê watter vliegtuig en hoe laat.

**Waarskuwing van die refleksie.** Een minuut voor die sterkste refleksie na die gekose stasie verskyn 'n waarskuwing, sonder klank: **Scrivi in chat…** (Skryf in klets…) (Alt+O) berei die boodskap voor. Antenna en radio beweeg nie. Dit word afgeskakel in **Impostazioni…** (Instellings…), afdeling **Avvisi** (Waarskuwings).

**Zona forte** sê vir hoeveel sekondes die vliegtuig baie naby aan die lyn tussen die twee stasies vlieg, waar die refleksie baie sterker is: halfpad op 'n pad van 650 km is dit omtrent 5 km aan elke kant op 144 MHz en 1,7 km op 432 MHz. **Riflessi laterali (beta)**, wat jy in die instellings aanskakel, help wanneer 'n berg die direkte lyn toemaak: dit lys vliegtuie langs die lyn wat albei stasies sien. Julle moet albei op die vliegtuig rig, nie op die ander stasie nie; 'n klik op die ry draai jou antenna. Die verlies het twee skattings, 'n optimistiese en 'n versigtige een, omdat metings nog ontbreek. Berge tel net met die Copernicus-terrein; met AirScout aktief verskyn die lys nie.

**Rain scatter en FM.** Op die mikrogolwe, wanneer die sein van die reën weerkaats, kom die stem in SSB dikwels onduidelik deur: in FM verstaan jy dit gewoonlik beter. Die reëls van IARU Streek 1 laat CW, SSB en FM toe; ander kompetisies beperk FM tot sekere bande, en die program waarsku net waar dit nie toegelaat word nie (in die Contest Romagna geld dit van 10 GHz af op). Die rapport van 'n weerkaatste sein kan met «s» afgesluit word, byvoorbeeld 59s; met «a» as dit via aurora kom.

Die bronne van die vliegtuie, in hierdie volgorde probeer:

| Bron | Wat nodig is |
|---|---|
| VRS-bediener (Virtual Radar Server) | adres, gebruiker en wagwoord; **Importa il file .feed di AirScout** (Voer die AirScout .feed-lêer in) lees hulle uit die lêer wat jy reeds met AirScout gebruik |
| airplanes.live | 'n API-sleutel (die planne kos vandag geld) |
| adsb.fi | niks nie: oop data, slegs vir persoonlike gebruik |
| OpenSky | client_id en client_secret van jou rekening; die versoeke gebruik daaglikse krediete |

Die geloofsbriewe bly in die lêer `modulo-vhf.json` van jou profiel, op hierdie rekenaar: hulle beland nie in logs of in diagnoselêers nie.

### AirScout

As jy AirScout van DL2ALF gebruik, skakel sy bediener in die opsies van AirScout aan (UDP, poort 9872): die module vra hom die pad na die gekose stasie en wys die naaste vliegtuie met hul «potensiaal» (100 = nou bruikbaar, 50 = kan dit word). **Mostra in AirScout** (Wys in AirScout) maak die pad op sy kaart oop. As AirScout vir 30 sekondes nie antwoord nie, gebruik die module die interne berekening.

### Terrein (Copernicus)

Sonder AirScout kan die module ook die siglyn oor die terrein nagaan, joune en dié van die DX na die vliegtuig, met die digitale Copernicus-model (GLO-90, ongeveer 90 m; GLO-30 op versoek). Die teëls word slegs afgelaai as jy **Scarica il terreno Copernicus** (Laai die Copernicus-terrein af) aanskakel, en slegs langs die pad; hulle bly in die gids `dem` van die profiel. In die geheue neem die terrein hoogstens 300 MB op. In **Impostazioni…** (Instellings…), by die item **Terreno sul disco** (Terrein op die skyf), lees jy hoeveel spasie dit opneem, en met **Svuota** (Maak leeg) skrap jy dit (die eerste klik vra bevestiging); die gebiede wat nodig is, word weer afgelaai. Die hoogte van jou antenna vul jy in die **Procedura guidata** (Begeleide opstelling) in of in **Impostazioni…** (Instellings…), waar ook die k-faktor is (4/3 by verstek).

> ℹ Nota: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### VHF-gereedskap: Tropo, In die bundel, Multiband, MS / EME

Onder, langs die oortjie **Aircraft scatter**, is daar vyf hulpoortjies vir die kompetisie. Die instellings is onderaan die module se **Impostazioni…** (Instellings…), in die deel «Strumenti VHF» (VHF-gereedskap). Die eerste, **Rigtinghulp**, sê waarheen dit die moeite werd is om die antenna te draai: dit tel die kilometers van die stasies wat nog gewerk moet word in elke rigting op (ON4KST-klets, cluster, skeds van die volgende 10 minute en, met min gewig, die lokatordatabasisse) en laat rigtings waarna onlangs geluister is, sak. **Draai**, of 'n klik op die kompasroos, bring die antenna daarheen. Die **Luistertoer** gaan van een rigting na die volgende met die tye wat jy tik (azimut/sekondes, bv. `325/60, 0/60`), met dié wat **Uit die beste rigtings** of **Uit die besigste subblokke** geneem word: dit wag terwyl jy uitsaai of daar 'n roepsein in die veld is, en pouseer as jy die antenna op 'n ander manier draai. Die haltes in verbode sektore word oorgeslaan. Terwyl jy CQ roep, beweeg die antenna nie vanself nie, ook nie in die pouses nie, en die toer gaan een minuut ná die laaste CQ voort. Met **Draai ook terwyl ek CQ roep, elke N CQ** (by verstek af, N = 3) doen dit N CQ's per rigting, luister dit die hele pouse ná die laaste een deur en draai dan; die outomatiese CQ wag totdat die antenna aangekom het, hoogstens 'n minuut en 'n half. As jy self F1 druk, gaan die CQ dadelik uit. Langs elke halte staan die stad en die subblokke van 6 karakters met die meeste stasies in daardie rigting (bv. «Roma JN61FU 23, JN61GV 23»), getel in die databasis van die IARU-robot (iaru.oevsv.at) binne 750 km van jou; die afstand word verander by **Subblokke binne km**. **Al die subblokke** maak die volledige lys oop, blok vir blok en vir alle lande: een klik draai die antenna daarheen. Daaronder is die treë van **±1, ±2, ±5 en ±10** grade, die **vry draai** in albei rigtings en **STOP**. Met **Tel die tropo-voorspelling mee** weeg stasies verder as 200 km swaarder waar die tropo oop is. Geld van 144 MHz af op; op 50 en 70 MHz met sy eie blokkie; op HF is dit af. Sonder rotor bly dit 'n herinnering om met die hand te draai.

**Tropo** — voorspelling van troposferiese voortplanting vir die volgende 72 uur, bereken met die enjin van **LIVETROPOVHF** van IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): die tropo-indekskaarte van William Hepburn (dxinfocentre.com) en van F5LEN (tropo.f5len.org) word kleur vir kleur gelees en langs die grootsirkel van jou lokator na die vernaamste lande gemonster (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Noord-Afrika…). In die keuseblokkie langs **Verfris** word die bron gekies: die twee kaarte of net een, of **eie (GFS)**, die verstekbron: die «eie» voorspelling van LIVETROPOVHF wat die module uit die profiele van die GFS-model (NOAA) bereken. Dit dek ongeveer 1000 km rondom jou blok van 4 karakters, elke 3 uur vir 3 dae, met dieselfde indeks van 0 tot 10, vir 144 MHz. Dit laai ongeveer 1,5 MB in 'n minuut en 'n half af, as die aflaai aangeskakel is, by elke nuwe lopie van die model (vier per dag); as NOAA nie antwoord nie, probeer dit Open-Meteo. Dun kanale (ducts) naby die grond kan dit ontglip.

- Die tabel het een ry per rigting (asimut en afstand) en een kolom elke 6 uur; die getal is die gemiddelde indeks oor die pad, met die kleure van Hepburn se legende. «Fino a» (Tot) is die afstand tot waar die gemiddelde op 3 of hoër bly.
- Die roos links wys dieselfde rigtings op die tyd gekies in **Ora** (Tyd): die gekleurde straal reik so ver as die kanaal oop bly.
- Bo die beste voorspelde opening, met die asimut waarheen die antenna gedraai moet word en die bande om te probeer (indeks 2–4: 144; 4–6: ook 432; 6–8: ook 1296; vanaf 8: kanaal, ook die mikrogolwe), beperk tot die bande van die kompetisie.
- Klik op 'n ry (of op die straal): besonderhede en **Gira il rotore** (Draai die rotor) na daardie rigting.
- Die kaarte word afgelaai soos LIVETROPOVHF dit doen (dieselfde bladsye, dieselfde lêers, elke 6 uur) en in die gids `tropo` van die profiel bewaar: as jy die module binne 6 uur weer oopmaak, word hulle nie weer afgelaai nie. As die verbinding halfpad wegval, bly die vorige kaarte vir die ure wat ontbreek en word daar ná 'n uur weer probeer. As jy die gids van 'n geïnstalleerde **LIVETROPOVHF** aandui en daar is onlangse kaarte (gids `Dati`), gebruik die module dié sonder om iets af te laai; **Apri LIVETROPOVHF** (Maak LIVETROPOVHF oop) begin die program vir die volledige kaart en die intydse spots.

**Mappa tropo** (Tropo-kaart), die knoppie bo in die module, maak 'n venster oop met die voorspelling wat YA-CONTEST uit die data van die GFS-weermodel bereken. Die kleure gaan van swak tot baie sterk: met die pyle kyk jy na die volgende 24 uur, met die knoppies bo verander jy die band. Die venster neem nie die sleutelbord van die QSO-veld af nie en jy sit dit waar jy wil.

Sodra dit oopmaak, soek die module vanself na kanale (ducts), dit wil sê die luglae wat die sein ver dra. Groen lyn na 'n land: waarskynlike kanaal; oranje: moontlik; pers stippellyn: te min data; dun grys: geen kanaal nie. 'n Groen of oranje stippellyn beteken dat die kanaal later kom, op die ure wat onder die land staan. Met 'n klik op 'n land lees jy onder tussen watter hoogtes die kanaal is, of jou antenna daarin is, op watter ure (UTC) en op watter bande. **Gira a…** (Draai na…) draai die antenna; vanself beweeg dit nooit nie.

Die eerste keer neem dit ongeveer twee minute om die data af te laai, wat jy kan kanselleer; daarna hoogstens een keer elke 6 uur. In **Impostazioni…** (Instellings…), in die deel «Strumenti VHF» (VHF-gereedskap), skakel jy die knoppie, die outomatiese soektog of die aflaai af, en vul jy die terreinhoogte in: as dit leeg is, geld dié van die terrein wat reeds afgelaai is of, as dit ontbreek, dié van die model, wat naby kuslyne en berge ver van die werklikheid kan wees. Die roosterselle is ongeveer 100 km groot: die voorspelling sê waar om te probeer, dit waarborg nie die verbinding nie.

> ℹ Nota: Die indeks is 'n modelvoorspelling: bevestig altyd met die bakens en met die cluster-spots.

**Nel fascio** (In die bundel) — wie nou binne die antenna se lob is. Die asimut kom van die YA-CONTEST-rotor (met **Segui il rotore** (Volg die rotor)); sonder rotor kies jy dit met die hand. Die bundelwydte per band word in **Impostazioni…** (Instellings…) gestel (by verstek 30° op 144, 20° op 432, 12° op 1296). Solank die module oop is, geld dit ook vir YA-CONTEST se waarskuwing «buite die bundel».

- Bronne: gebruikers van die ON4KST-klets (in vetdruk), cluster-spots vanaf 50 MHz en hoër met lokator (uit die kommentaar of uit die databasisse), lokator-databasisse (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, uit dieselfde gidse as YA-CONTEST).
- In grys dié wat jy reeds op die huidige band gewerk het, in oranje met ★ die nuwe vierkante; onderaan die lys van nuwe vierkante in daardie rigting. Sortering volgens punte (nuwes eerste) of volgens afstand.
- 'n Klik op 'n ry plaas roepsein en lokator in die YA-CONTEST-veld.

**Multibanda** (Multiband) — ná elke QSO verskyn die hoër bande van die kompetisie met daardie stasie: reeds gedoen of nog te doen, waar dit as aktief verskyn (ON4KST-klets nou, EME/GHz-databasis, logboeke van vorige kompetisies in die logboekgids) en die punte (IARU-km). Klik op 'n band om die boodskap voor te berei (by verstek «QSY 432.200?», wysigbaar). **Invia in chat e crea gli sked** (Stuur in die klets en skep die skeds) stuur dit privaat in die ON4KST-klets en voeg by die Sked-lys een inskrywing vir elke band wat nog te doen is (die eerste oor 3 minute, dan elke 3); **Solo sked** (Slegs skeds) skryf nie in die klets nie. Die bande wat die stasie in sy kletsnaam aandui, word met «dichiarata in chat» (in die klets aangedui) gemerk.

**MS / EME** — tik die lokator van die ander stasie in (of kies 'n stasie in die klets).

- Links die volgende pieke van die vernaamste meteoorswerms (Kwadrantiede, Liriede, Eta Akwariede, daaglikse Ariëtiede en Zeta Perseïede, Suidelike Delta Akwariede, Perseïede, Drakoniede, Orioniede, Leoniede, Geminiede, Ursiede), met die datum elke jaar uit die sonlengte bereken en die ZHR uit die kalender van die IMO (International Meteor Organization). Klik op 'n swerm om dit te kies.
- In die middel, uur vir uur, die posisie van die radiant gesien vanaf die middelpunt van die verbinding en 'n skatting van die opbrengs (die beste ure in geel): die radiant moet bo die horison wees, beter op middelhoogte en aan die kant van die pad. Die kant sê na watter kant die antenna 'n paar grade geskuif moet word.
- Regs die Maan (asimut en elevasie by jou en by die ander stasie) en die EME-vensters van die volgende 48 uur, dit wil sê wanneer die Maan bo die minimum elevasie (by verstek 5°) vanaf albei stasies is. Bo is ook die Doppler van jou eggo en dié met die ander stasie, en **Volg die Maan**, wat die rotor van YA-CONTEST die Maan laat volg (hoofstuk 10, «Rotors»).

### Panadapter in die VHF-module

Die oortjie **Panadapter** (onder, langs **Aircraft scatter**) wys dieselfde panadapter as YA-CONTEST — spektrum, waterval, zoem, vaste skaal, kleure, cluster-etikette, ON4KST-klets (in pers) en skimmer — maar op die tweede skerm, saam met die klets. **Stacca in una finestra** (Maak los in 'n venster) skuif dit na 'n aparte venster; as jy dit toemaak, keer dit terug na die oortjie.

- **Slegs een program op 'n slag gebruik die SDR.** **Apri il panadapter** (Maak die panadapter oop) vra die SDR van YA-CONTEST: daar sluit die panadapter (en die CW-ontvangs vanaf die SDR) en die SDR maak in die module oop. As jy die panadapter in YA-CONTEST weer oopmaak, sluit die module syne en die SDR gaan terug na die hoofprogram; as die module gesluit word, raak die SDR vry. Om die SDR altyd in die hoofprogram te hou, verwyder die regmerkie by **Panadapter nel modulo VHF** (Panadapter in die VHF-module) in **Impostazioni › Radio, keyer e audio… › Panadapter** (Instellings › Radio, keyer en klank… › Panadapter): die module kry 'n nee met die rede.
- **Bron en instellings** (SDRplay, IC-7610, TCI of ExtIO, winste, transverter, die radio se IF-uitgang, verskuiwing en omkering van die IC-7610, kanale en drempel van die skimmer) bly dié van YA-CONTEST: die module ontvang hulle met die skakel. Vanuit die module kies jy slegs watervalspoed, gemiddelde, kleure, skaal, spots en skimmer.
- **Die klieke word deur YA-CONTEST uitgevoer**: klik = QSY, regsklik = split (TX op die geklikte frekwensie; regsklik op die rooi lyn = split af), klik op 'n etiket = QSY en roepsein in die veld soos in die bandmap. Dieselfde reëls as in die hoofprogram geld: geen uitsending in die bakensegmente nie, geen opdrag tydens uitsending nie.
- **CW- en RTTY-skimmer**: loop in die module op die I/Q wat die module ontvang, elk met sy eie blokkie; die roepseine gaan na die YA-CONTEST-bandmap (SKM, bakens in amber) en kom as etikette terug op die panadapter.

**IC-7610 bo 50 MHz.** Die IC-7610 ontvang tot 60 MHz (HF en 6 m). Vanaf 4 m en hoër (70, 144, 432 MHz…) is die radio se transverter nodig (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Instellings › Radio, keyer en klank… › Transverter › Tabel per band…)): die skaal wys dan die ware frekwensie (MF + ossillator) en die klieke gaan terug na die MF. As die transverter ontbreek, of sy ossillator die band nie binne die radio se dekking bring nie, verskyn in plaas van die skaal die waarskuwing «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 bo 50 MHz: die transverter is nodig … vir die band …) met die knoppie **Apri le impostazioni…** (Maak die instellings oop…) (dit maak die oortjie Transverter in YA-CONTEST oop); die skimmer stop totdat die skaal waar is. Dieselfde reël geld in die YA-CONTEST-panadapter.
