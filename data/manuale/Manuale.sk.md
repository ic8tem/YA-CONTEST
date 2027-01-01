# YA-CONTEST - Používateľská príručka

## 1. Čo je YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") je program na vedenie denníka v rádioamatérskych pretekoch na KV a VKV, ktorého autorom je IC8TEM. Beží vo Windows (od Windows 7 SP1 po Windows 11), Linuxe a macOS, je napísaný v C# s .NET 8 a Avalonia. Je to slobodný softvér: GNU General Public License v3.0 alebo novšia.

Program má **jediné okno**, ktoré sa prispôsobí obrazovke: od notebooku 1024×768 po monitor 1920×1080 a väčší. V okne je denník, pole značky so súťažným kódom, makrá F1–F12, check partial, bodovanie, cluster, mapa, prijatý text RTTY a CW s vodopádom a panel QTC vo WAE.

Čo robí, v skratke:

| Časť | Čo obsahuje |
|---|---|
| Preteky | 303 definícií pretekov v `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE s QTC, preteky RTTY, VKV IARU a ARI, QSO party…); importujú sa aj definície UDC z N1MM |
| Bodovanie | v reálnom čase: duplicitné spojenia, násobiče, stav značky na každom pásme, vzdialenosti a azimuty, rate, ODX |
| Zadávanie | Enter v režime ESM ako v N1MM alebo v štýle CT/QARTest, check partial (Master.dta, MASTER.SCP), N+1, call history, lokátory, kontrola súťažného kódu pred uložením |
| Transceiver | CAT cez Hamlib (port COM/USB s interným mostíkom alebo rigctld), sieťové transceivery Icom a Kenwood TS-890/TS-990 so zvukom cez LAN, PTT, TUNE |
| CW | WinKeyer, linky DTR/RTS, zvukový tón alebo CW cez CAT; dekodér CW s vodorovným vodopádom a DeepCW; CW klávesnica |
| RTTY | príjem jadrom IonoTTY (dekodéry A, B a C = DeepRTTY), zvislý vodopád ako v MMTTY, AFC, ATC, potlačenie jedného tónu, Repeat Match; vysielanie AFSK alebo FSK |
| SSB | hlasové správy WAV spracované ako vo WavPTT (hlasitosť, filter, kompresor), hlas skladaný písmeno po písmene, TCI |
| Periférie | zosilňovače (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotátory (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Sieť | telnetový cluster so skimmermi, UDP ako v N1MM, WSJT-X/JTDX/MSHV, online skóre, Club Log, QRZ.com, prevádzka viacerých operátorov s blokovaním vysielania (interlock) |
| Export | Cabrillo 3, ADIF, EDI (jeden súbor na pásmo), CSV, štítky QSL, súhrn; import Cabrillo a ADIF |
| Bezpečnosť denníka | každé spojenie sa okamžite zapíše na disk, späť, záložná kópia do priečinka |

**Hlavné poďakovania.** Jadro RTTY: IonoTTY od OK2ZAW (GPL-3). Dekodér C: DeepRTTY od e04. Dekodér CW: CWKey od IZ0JNY (GPL-3), spoluvývoj IC8TEM; DeepCW od e04 (MIT) s ONNX Runtime. CAT a rotátory: Hamlib (LGPL). Protokoly rotátorov a CALL3 z YA-ROT od IC8TEM. Sieťové Icomy: prevzaté z wfview. Krajiny: cty.dat od AD1C. Hranice zón CQ a ITU: HB9HIL (MIT). Rozhranie: Avalonia; písma Inter a Roboto Mono. Inšpirácia: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). Úplný zoznam je v kapitole 19.

> ⚠ Upozornenie: Pravidlá pretekov označené v zozname pretekov «da verificare» (na overenie) treba pred pretekmi porovnať s oficiálnymi propozíciami.

## 2. Inštalácia a prvé spustenie

### Balíky

.NET netreba inštalovať: každý balík už obsahuje všetko potrebné.

| Balík | Systém | Poznámky |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bit | Hamlib priložený, s DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bit | inštalátor toho istého balíka |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bit | Hamlib priložený, s DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib priložený, s DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 a novšie, 32 bit | .NET 6, Hamlib priložený, **bez DeepCW** |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 a novšie | inštalátor toho istého balíka |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 a novšie, 64 bit | .NET 6, Hamlib priložený, **bez DeepCW** |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bit | Hamlib z balíka `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib z balíka `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib z balíka `libhamlib4`, **bez DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **bez DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib z Homebrew; aplikácia nie je podpísaná |

Balíky sú na stránke *Releases* projektu na GitHube.

**Windows.** So zipom: rozbaľte priečinok a spustite `YA-CONTEST.exe`. S inštalátorom: prejdite stránkami (taliansky, anglicky alebo španielsky); môžete zvoliť ikonu na ploche. Inštalátor žiada oprávnenia správcu, alebo inštaláciu len pre vás.

**Linux.** Rozbaľte a spustite `./YA-CONTEST`. Pre transceiver je potrebný balík `libhamlib4`; pre sériové porty musí byť váš používateľ v skupine `dialout`.

**macOS.** Rozbaľte; aplikácia nie je podpísaná, preto systém pri prvom otvorení žiada potvrdenie. Hamlib sa inštaluje cez Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Priečinky s údajmi

Nastavenia, denníky a databázy nie sú v priečinku programu, ale v priečinku profilu:

| Systém | Priečinok profilu |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux a macOS | `~/.config/YA-CONTEST` |
| Prenosná verzia | `profilo` vnútri priečinka programu |

V priečinku profilu:

| Súbor alebo priečinok | Obsah |
|---|---|
| `impostazioni.json` | všetky nastavenia |
| `log` | denníky (`.yalog`) a dekódovaný text daného dňa (`decodifica_AAAAMMGG.txt`) |
| `dati` | databázy: Master.dta, MASTER.SCP, call history, CALL3, súbory VKV |
| `voce` | nahraté písmená a číslice pre skladaný hlas |
| `WAV` | súbory hlasových správ |
| `contest` | importované definície pretekov (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | stiahnutý cty.dat (má prednosť pred súborom programu) |
| `regolamenti.json` | výsledok poslednej kontroly propozícií |

**Prenosná verzia.** V balíku je súbor `portable.txt.esempio`. Premenujte ho na `portable.txt`: odvtedy sú nastavenia a denníky v priečinku `profilo` vedľa programu, napríklad na USB kľúči. Inštalátor `portable.txt` nekopíruje.

### Prvé spustenie

1. Ak ešte nie je nastavená značka, samo sa otvorí okno **Stazione** (Stanica): zadajte značku a lokátor (kapitola 15).
2. **File › Nuovo contest…** (Súbor › Nové preteky…): zvoľte preteky (kapitola 4).
3. **Impostazioni › Radio, keyer e audio…** (Nastavenia › Transceiver, kľúčovač a zvuk…): pripojenie transceivera, PTT, CW, RTTY, zvuk.
4. **Impostazioni › Rete…** (Nastavenia › Sieť…): cluster, UDP, online skóre.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Nastavenia › Databázy › Stiahnuť aktuálne cty.dat a MASTER.SCP).
6. Pre fóniu: **Impostazioni › Macro e messaggi vocali…** (Nastavenia › Makrá a hlasové správy…).

### Aktualizácia databáz

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Nastavenia › Databázy › Stiahnuť aktuálne cty.dat a MASTER.SCP) stiahne `cty.dat` z country-files.com (AD1C) a `MASTER.SCP` zo supercheckpartial.com. Súbory sa uložia do profilu; program ich hneď znova načíta a znova otvorí preteky, takže sa krajiny aj body prepočítajú. Správa v spodnej lište povie, čo bolo aktualizované.

**Aktualizácie programu.** Pri každom spustení (po 15 sekundách) a potom každých 6 hodín YA-CONTEST zisťuje na GitHube, či existuje novšia verzia. Predvolene robí všetko sám a **nikdy počas pretekov**: novú verziu stiahne na pozadí, overí, že súbor je zhodný so zverejneným (SHA-256 deklarovaný GitHubom), upozorní nápisom dole a nainštaluje ju **pri zatvorení programu**; nabudúce sa otvorí už aktualizovaný. Denník, nastavenia a prenosný profil zostanú. Spôsob aktualizácie závisí od toho, ako ste program nainštalovali:

| Inštalácia | Ako sa aktualizuje |
|---|---|
| Windows s inštalátorom | Pri zatvorení sa nový inštalátor spustí potichu (ak ste inštalovali pre všetkých používateľov, Windows požiada o povolenie správcu). |
| Linux s balíkom .deb | Cez apt, ako zvyšok systému: balík sám pridá podpísaný archív YA-CONTEST, takže aktualizácia príde cez **Aktualizácie softvéru** alebo príkazom `sudo apt update && sudo apt upgrade`; ak má systém automatické aktualizácie (unattended-upgrades), nainštaluje sa aj sama. Program tu len upozorňuje. |
| Linux: `.rpm`, Arch, Slackware | Nainštalované z balíka rpm, Arch alebo Slackware: stiahnite nový zo stránky vydania a nainštalujte ho cez starý. |
| Prenosný priečinok (zip pre Windows, tar.gz pre Linux, zip pre macOS), `.AppImage`, `YA-CONTEST.app` | Pri zatvorení sa nový balík skopíruje cez priečinok: vaše súbory (profil, portable.txt) sa nemenia. Priečinok musí byť zapisovateľný; ak nie je, otvorí sa stránka vydania. |

**Aiuto › Aggiornamenti del programma** (Pomocník › Aktualizácie programu) obsahuje: **Controlla adesso** (Skontrolovať teraz); **Installa ora l'aggiornamento scaricato (e riapri)** (Nainštalovať stiahnutú aktualizáciu teraz a znova otvoriť); **Controllo automatico all'avvio e ogni 6 ore** (Automatická kontrola pri spustení a každých 6 hodín) áno/nie; **Scarica da solo e installa alla chiusura** (Sťahovať samo a inštalovať pri zatvorení) áno/nie (pri «nie» sa otvorí okno s otázkou: **Installa ora e riapri** (Nainštalovať teraz a znova otvoriť), **Alla chiusura** (Pri zatvorení), **Più tardi** (Neskôr), **Salta questa versione** (Preskočiť túto verziu)); **Anche le versioni di prova** (Aj skúšobné verzie) áno/nie (pri «nie» prichádzajú len oficiálne verzie).

Inštalácia v Linuxe cez apt (iba raz; potom aktualizácie prichádzajú samy):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Alebo si stiahnite `ya-contest_<versione>_amd64.deb` zo stránky vydania a nainštalujte ho príkazom `sudo apt install ./ya-contest_<versione>_amd64.deb`: archív sa pridá sám. Príkazy sú `ya-contest` a `ya-contest-vhf` a obe položky sú v ponuke aplikácií (Rádioamatéri). Ak chcete odstrániť všetko: `sudo apt purge ya-contest`.

**Priložené databázy.** Balík už obsahuje `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (lokátory VKV) a `vhfdb_eme_ghz.txt` (EME a GHz) v priečinku programu `data/db`: check partial, N+1 a lokátory fungujú hneď. Súbor s rovnakým názvom v priečinku profilu `dati` nahradí ten priložený. Pri prvom spustení a potom každých 7 dní program sám stiahne aktuálne `cty.dat` a `MASTER.SCP` (potichu; správa sa objaví, len ak je niečo nové). Lokátory VKV z robota IARU sa samy nesťahujú, pretože web to programom nedovoľuje: zostáva priložená kópia, kým nevložíte novú do priečinka `dati`. Ak check partial nenájde žiadnu databázu, v paneli sa objaví upozornenie s nápravou.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Nastavenia › Databázy › Otvoriť priečinok databáz…) otvorí priečinok `dati`. Môžete doň ručne skopírovať:

| Súbor | Použitie |
|---|---|
| `*.dta` (Master.dta) | check partial; súbor s «VHF» v názve platí ako databáza VKV |
| `*.scp` (MASTER.SCP) | check partial a N+1; dekodér C v RTTY ho používa na opravu značiek |
| `*history*.txt` | call history: už známy súťažný kód značky. Ak názov začína kódom pretekov (napr. `CQWWCW_history.txt`), platí len pre tieto preteky |
| `CALL3*` | lokátory značiek (VKV) |
| `*VHF*.csv` | lokátory značiek (VKV) |
| `*EME*.txt` | lokátory staníc EME |
| `groups.json`, `dxcc_matches_one_iota.json` | oficiálny zoznam IOTA: názov skupiny, kontrola referencie, navrhnutá referencia (pozri nižšie) |

Databázy sa načítavajú pri spustení, na pozadí; **Impostazioni › Banche dati › Ricarica le banche dati** (Nastavenia › Databázy › Znova načítať databázy) ich znova načíta bez reštartu.

**Zoznam IOTA.** Oficiálne súbory z iota-world.org sú na osobné nekomerčné použitie, preto nie sú v balíku a program ich sám nesťahuje. Stiahnite si ich sami zo stránky **Downloads** na iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…**): potrebné sú `groups.json` a `dxcc_matches_one_iota.json`. Vložte ich do priečinka `dati` (**Elenco IOTA: apri la cartella dove metterlo…**, Zoznam IOTA: otvoriť priečinok, kam ho vložiť) a znova načítajte databázy. Ak chýbajú, pri otvorení pretekov s poľom IOTA sa raz zobrazí upozornenie s riešením; program funguje aj tak, len bez názvov skupín a bez kontroly referencií.

## 3. Hlavné okno

Zhora nadol:

| Oblasť | Čo obsahuje |
|---|---|
| Lišta ponúk | File, Modifica, Impostazioni, Aiuto (Súbor, Úpravy, Nastavenia, Pomocník); vpravo názov pretekov, značka a hodiny UTC |
| Pás transceivera | frekvencia, tlačidlo druhu prevádzky, RUN/S&P, TUNE, stav transceivera; vpravo pásma pretekov |
| Oblasť panelov | denník, prijatý text, QTC, check partial, body, cluster, mapa |
| Riadok zadávania | značka, polia súťažného kódu, tri informačné riadky; vpravo makrá F1–F12 v 3 riadkoch × 4 stĺpcoch |
| Stavový riadok | spojenia, body, násobiče, QTC, ODX, rate; skóre; zosilňovač; vpravo odvysielaný text a správy |

### Pás transceivera

- **Frekvencia** v kHz, načítaná z transceivera.
- **Tlačidlo druhu prevádzky**. Kliknutie: ďalší druh prevádzky z tých, ktoré preteky pripúšťajú; na KV sa prechádza aj cez RTTY, keď ho preteky nepripúšťajú (upozornenie pripomenie, že také spojenia sú za 0 bodov). Pravé tlačidlo: všetky druhy prevádzky (CW, SSB, RTTY, PSK, FT8, FT4, FM). Druh prevádzky, ktorý propozície nepripúšťajú, je označený «non previsto dal regolamento: QSO a 0 punti» (propozície nepripúšťajú: spojenie za 0 bodov).
- **RUN / S&P**. Kliknutie: prepína medzi nimi (aj Alt+U). V RUN je tlačidlo žlté.
- **TUNE**: nosná na ladenie (kapitola 10). Počas ladenia tlačidlo mení farbu a počíta sekundy.
- **− 28 WPM +** (len v CW, vedľa TUNE): rýchlosť CW myšou, 1 WPM na kliknutie alebo kolieskom; PgUp / PgDn o 2.
- **Panel stanice** (voliteľný): jeden riadok pod pásom, len ak je k dispozícii rotátor (kapitola 10, «Rotátory») alebo vzdialený transceiver s IP-TRX-CTRL.
- **Stav transceivera**: názov transceivera a stav spojenia, split, RIT, kľúčovač a rýchlosť CW, azimut rotátora, prípadné chyby RTTY.
- **Pásma pretekov** (vpravo, najviac 10). Aktuálne pásmo je zvýraznené; pre písanú značku sú ostatné pásma zafarbené: násobič, nové, duplicitné (prečiarknuté). Kliknutie na pásmo: QSY na poslednú frekvenciu použitú na tom pásme aktuálnym druhom prevádzky, inak na typickú frekvenciu.

### Stavový riadok

Vľavo: `QSO`, `Punti` (body), `Molt.` (násobiče), `QTC`, `ODX` (VKV), `Rate` z posledných 10 spojení; potom veľké skóre, stav zosilňovača a, ak je zapnuté, potlačenie šumu `NR 1,2 %` (využitie CPU; kliknutie = zapne/vypne). Vpravo: text posledného vysielania (`TX: …` alebo `▶ F1 …` vo fónii) a správy programu, ktoré po 8 sekundách zmiznú.

### Automatické rozloženie

Ak je v **Visualizza › Disposizione pannelli…** (Zobraziť › Rozloženie panelov…) zvolené «automatica» (automatické, predvolené), rozloženie závisí od šírky okna delenej veľkosťou zvolenou v Caratteri e dimensione (Písma a veľkosť):

| Šírka | Rozloženie |
|---|---|
| menej ako 1200 px (kompaktné) | vľavo mapa pásma; potom denník, pod ním prijatý text v digitálnych druhoch prevádzky; vpravo karty: Check, QTC, Punti, Mappa (body, mapa) |
| 1200–1700 px (stredné) | vľavo mapa pásma; denník, pevný Check partial, karty (Mappa, QTC, Punti) |
| nad 1700 px (široké) | vľavo mapa pásma; v strede denník, pod ním vedľa seba prijatý text a QTC; vpravo Check hore a karty dole (vo VKV pretekoch s mapou: veľká mapa vpravo hore, Check a Punti v kartách pod ňou) |

Vo VKV pretekoch je mapa voliteľná: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Zobraziť › Mapa vo VKV pretekoch: áno/nie — zmeniť) (predvolene áno).

Medzi stĺpcami je deliaca čiara, ktorou ťahaním myšou stĺpce rozšírite alebo zúžite (band map, denník, check, body/mapa); zvolené šírky zostanú, pre každé rozloženie.

Panel **Testo ricevuto** (Prijatý text) sa zobrazí len v digitálnych druhoch prevádzky (RTTY, PSK, FT8, FT4) a v CW so zapnutým dekodérom. Panel **QTC** sa zobrazí len v pretekoch s QTC (WAE). V pretekoch s lokátormi je mapa mapou lokátorov. Mapu lokátorov posuniete ťahaním myšou; koliesko mení priblíženie (bod pod myšou zostáva na mieste); dvojklik = znova vycentrované na váš lokátor. Klik na bodku zobrazí na 15 sekúnd podrobnosti spojenia: značku, čas, pásmo, druh prevádzky, odoslaný a prijatý súťažný kód, km, body a bonus. V titulku mapy: **Etichette** (Popisy) (názvy štvorcov, keď je miesto) a **Confini** (Hranice) (pobrežia a štátne hranice, aj na mapách zón); voľby zostanú. Voľba **Stati USA** (Štáty USA) zobrazí 50 štátov (Aljaška a Havaj v rámčeku dole): zelené tie nadviazané (podľa prijatého súťažného kódu), s počtom dole.

**Pás skóre.** Pod pásom transceivera, veľkým písmom: spojenia, body, násobiče (ak ich preteky majú), QTC a rate. V páse transceivera vedľa stavu transceivera: v pretekoch VKV **ODX** (značka a km), so skóre vpravo v páse; na KV **skóre**. V denníku posledný stĺpec ukazuje nové násobiče a v pretekoch s bonusmi (IAC: nový štvorec) bonus získaný týmto spojením (napr. «bonus +500 JN61»).

**Riadky denníka.** Kliknutie pravým tlačidlom na riadok logu otvorí okno na úpravu toho QSO (OK uloží, Zrušiť ponechá bez zmeny; skóre sa v každom prípade prepočíta od začiatku). Kliknutie pravým tlačidlom na prázdnu časť logu otvorí ponuku, koľko riadkov zobraziť (všetky, posledných 5, 10, 15, 20). **Visualizza › Righe del log: … — cambia** (Zobraziť › Riadky denníka: … — zmeniť) postupne prepína: všetky, posledných 5, 10, 15, 20. S číslom zaberie denník výšku týchto riadkov a zvyšok miesta pripadne prijatému textu a vodopádu.

### Vlastné rozloženie do oblastí

V **Visualizza › Disposizione pannelli…** (Zobraziť › Rozloženie panelov…) zaškrtnite **Personalizzata** (Vlastné) a pre každý panel zvoľte oblasť:

| Oblasť | Umiestnenie |
|---|---|
| Sinistra (vľavo) | ľavý stĺpec |
| Centro (stred) | horná časť stredu |
| Centro in basso (stred dole) | dolná časť stredu |
| Destra in alto (vpravo hore) | pravý stĺpec, hore |
| Destra in basso (vpravo dole) | pravý stĺpec, dole |
| Nascosto (skrytý) | panel nie je vidieť |

| Panel | Predvolená oblasť |
|---|---|
| Log (denník) | Centro |
| Testo RTTY/CW (text RTTY/CW) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (body) | Destra in basso |
| Cluster | Sinistra |
| Mappa (mapa) | Destra in basso |

Viac panelov v tej istej oblasti sa stane kartami. Prázdna oblasť zmizne; bez stredu zaberie zvyšok miesta posledný stĺpec. Oddeľovače medzi oblasťami sa preťahujú myšou a rozmery sa zachovajú medzi spusteniami. **Ripristina le zone di serie** (Obnoviť predvolené oblasti) vráti tabuľku vyššie.

> ℹ Poznámka: Ak ste QTC nastavili na «Nascosto», vo WAE ho Ctrl+Z vráti do jeho predvolenej oblasti.

### Písma a veľkosť

**Visualizza › Caratteri e dimensione…** (Zobraziť › Písma a veľkosť…):

| Pole | Čo robí |
|---|---|
| Interfaccia (rozhranie) | písmo ponúk, panelov, tlačidiel a okien. Predvolené Inter (priložené, prečiarknutá nula); alebo systémové písmo |
| Spaziatura fissa (neproporcionálne) | písmo značiek, polí súťažného kódu, denníka, prijatého textu. Predvolené Roboto Mono (priložené, prečiarknutá nula) |
| Dimensione (veľkosť) | 80, 90, 100, 110, 125, 140, 160 %: zväčší alebo zmenší celé okno vrátane textu |
| Anteprima (náhľad) | skúšobný riadok neproporcionálnym písmom |

Písmo rozhrania platí naplno od ďalšieho spustenia; veľkosť a neproporcionálne písmo hneď (niektoré polia od ďalšieho spustenia).

**Podľa častí okna.** Pod všeobecnými poľami je tabuľka s jedným riadkom pre každú časť okna: Denník, Bandmap a cluster, Check partial, Prijatý text (RTTY/CW), Body, QTC, Mapa a Riadok zadávania (značka, polia súťažného kódu a informačné riadky pod nimi; klávesy F1–F12 nie). Pre každú zvoľte **písmo** («come il resto» (ako zvyšok) = všeobecné) a **veľkosť** v bodoch, vzťahujúcu sa na hlavný text časti (napríklad značky v check partial alebo pole značky); «auto» = predvolená veľkosť, uvedená v zátvorke. Zvyšok časti (titulky, hlavičky, polia) sa úmerne zväčší alebo zmenší, vrátane značiek kreslených v bandmap a popisov mapy. Náhľad ukazuje voľbu; **Ripristina** (Obnoviť) vráti riadok na «come il resto / auto», **Ripristina tutte le sezioni** (Obnoviť všetky časti) vráti všetky. Voľby platia hneď po OK, bez reštartu, a pripočítavajú sa k všeobecnej Veľkosti (%).

**Tema** (ponuka Visualizza › Tema, Zobraziť › Motív) vyberá jeden zo šiestich motívov NBMODES-IC8TEM: **Chiaro** (Svetlý), **Notte** (Noc), **Nero** (Čierny), **Pastello azzurro** (Pastelový modrý), **Malva** (Slezová) a **Scia meteorica** (Meteorická stopa) (Notte, Nero a Scia meteorica sú tmavé), alebo, za deliacou čiarou, jeden z troch vlastných motívov YA-CONTEST, všetky tmavé a určené na dlhé relácie: **Arancione** (Oranžový: teplé hnedé pozadie, ovládacie prvky oranžové, upozornenia zlatožlté), **Verde** (Zelený: tmavozelená konzola, násobiče druhej série limetkovo zelené) a **Rosso** (Červený: takmer čierne pozadie s červenými akcentmi, málo modrého svetla: vhodný na noc). V troch motívoch zostávajú farby stavu odlíšené: nová značka svetlomodrá (v Rosso bledozlatá), nový násobič červený, duplicita sivá prečiarknutá. Bodka označuje použitý motív; zmena platí hneď, bez reštartu, aj pre band map, mapy a dialógové okná, a zostane uložená. Predvolený motív je Notte; kto používal starý tmavý motív, nájde Notte, kto svetlý, nájde Chiaro.

### Panely

**Log (denník).** Stĺpce: UTC, Banda (pásmo), Modo (druh prevádzky), Nominativo (značka, s «(dupe)» pri duplicitných), Inviato (odoslané), potom jeden stĺpec pre každé prijaté pole s popismi pretekov, Pt (body) a Molt. (nové násobiče; «×2», «×3», ak spojenie prináša viac ako jeden). Dvojklik na riadok: úprava spojenia. Delete: zmaže vybrané spojenie. Po kliknutí do denníka stačí písať: písmená, číslice a Enter sa vrátia do poľa značky.

**Check partial.** Štyri skupiny: značky z MASTER.SCP/Master.dta, ktoré obsahujú to, čo píšete (zhodná farebne), **N+1** (značky líšiace sa jedným znakom, zoradené podľa typickej chyby daného druhu prevádzky), **Nel log** (v denníku: posledné spojenia s podobnými značkami; sivo tie na aktuálnom pásme), **Call history / locatore** (call history / lokátor). Kliknutie na značku: presunie sa do poľa značky.

**Násobiče podľa pásma a druhu prevádzky** (**Visualizza › Moltiplicatori per banda e per modo…** (Zobraziť › Násobiče podľa pásma a druhu prevádzky…) alebo **Ctrl+M**): okno s tabuľkou pre každý typ násobiča (krajina, zóna, IOTA, provincia…); pri každej nadviazanej hodnote začiarknutie v stĺpcoch pásiem a druhov prevádzky (CW, SSB, DIG), kde ste ju už nadviazali, a dole súčty. Aktualizuje sa samo pri každom spojení; pole **Cerca** (Hľadať) filtruje (napr. DL, 14, EU-031). Pod každou tabuľkou je prehľad: koľko ste nadviazali z koľkých možných a zoznam chýbajúcich, ak je množina známa (provincie, štáty USA, sekcie a ďalšie zoznamy pretekov; zóny CQ 1–40 a ITU 1–90); pri IOTA, s načítaným oficiálnym zoznamom, počet podľa kontinentov (EU, AF, AS, NA, OC, SA, AN). Pre násobiče, ktoré sa počítajú podľa pásma (napríklad powiaty v SP DX RTTY, 380 skratiek), je aj riadok pre každé pásmo, «20 m: lavorati 12 su 380, mancano 368» (nadviazané 12 z 380, chýba 368): kliknutie ho otvorí so zoznamom tých, ktoré na danom pásme chýbajú. Na mape voľba **Isole IOTA** (Ostrovy IOTA) zobrazí nadviazané skupiny naoranžovo na pozadí všetkých skupín zoznamu.

**Andamento del rate** (Priebeh rate) (**Visualizza › Andamento del rate…** (Zobraziť › Priebeh rate…) alebo **Ctrl+R**): okno, ktoré sa samo aktualizuje po každom QSO (a každých 30 sekúnd, lebo rate posledných minút sa mení aj bez nových QSO). Duplicity sa nepočítajú.

- Hore rate v QSO/hod: **ultimi 10 QSO** (posledných 10 QSO) a **ultimi 100 QSO** (posledných 100 QSO) (ako v stavovom riadku: počet QSO delený časom od najstaršieho z nich po teraz), **ultimi 60 minuti** (posledných 60 minút), **ultimi 10 minuti** (posledných 10 minút), a **migliori 60 minuti** (najlepších 60 minút) a **migliori 10 minuti** (najlepších 10 minút) pretekov s časom, keď skončili.
- Horný graf: QSO za každú hodinu UTC, rozdelené podľa **pásma**, podľa **druhu prevádzky** alebo na **run / S&P** (voľba **Barre** (Stĺpce)). Farby sú pevné a rozlíšiteľné aj pre toho, kto zle vidí farby; nad osem pásiem alebo druhov idú posledné do «ostatných». Keď prejdete myšou nad hodinou, zobrazí sa podrobnosť: QSO, body, nové násobiče, rozdelenie podľa pásma/druhu, run a S&P, kumulatívne súčty a, ak existuje, predchádzajúci denník v tú istú hodinu.
- Graf pod ním, s rovnakou časovou osou: kumulatívne **QSO**, **body za QSO** alebo **skóre** (voľba **Cumulato** (Kumulatívne)). Bodkovaná čiara pokračuje do konca pretekov s rate posledných 60 minút.
- **Confronta con** (Porovnať s): denník tých istých pretekov (zvyčajne z minulého roka) z priečinka denníkov alebo **Altro file…** (Iný súbor…); zobrazí sa čiarkovane, zarovnaný podľa hodín od začiatku, s kumulatívnymi QSO alebo bodmi. **Togli** (Odstrániť) ho skryje.
- Tabuľky **Per banda** (Podľa pásma) a **Per modo** (Podľa druhu prevádzky): QSO, body, nové násobiče, podiel na celku a QSO za poslednú hodinu.
- **Proiezione a fine contest** (Odhad na konci pretekov): začiatok (celá hodina prvého QSO) a koniec (z trvania podľa pravidiel, ak ho definícia uvádza), priemerný a aktuálny rate, koľko QSO bude na konci pri aktuálnom a pri priemernom rate, a odhadované skóre s terajšími násobičmi (v skutočnosti ešte rastú: je to opatrný odhad).
- **Obiettivo** (Cieľ): zadajte počet QSO alebo bodov; okno povie, koľko chýba a aký rate treba do konca, v porovnaní s aktuálnym. Cieľ zostane uložený.

**Punteggio (bodovanie).** Tabuľka po pásmach so spojeniami, bodmi a stĺpcom pre každý typ násobiča, potom súčty, skóre, vzorec, (od 50 MHz vyššie) stĺpce **Media pt** (Priemer b.) (body na spojenie, podľa výpočtu v propozíciách) a **Media km** (Priemer km) (skutočný priemer vzdialenosti, bez násobičov a bonusových bodov), duplicitné spojenia, rate z posledných 10 a 100 spojení a trvanie.

**Bandmap e cluster (mapa pásma a cluster).** Spoty z aktuálneho pásma za posledných 30 minút, na klikateľnom frekvenčnom pravítku (kapitola 11).

**Mappa (mapa).** Tri pohľady z rozbaľovacej ponuky panelu: **Locatori (VHF)** (lokátory, VKV), **Zone CQ** (zóny CQ), **Zone ITU** (zóny ITU). Východiskový pohľad závisí od pretekov.

- Lokátory: nadviazané štvorce nazeleno, kružnice 250, 500, 750 a 1000 km, čiara pre každé spojenie (najdlhšia, ODX, nažlto), výsek rotátora, hľadaná stanica ako fialový štvorček, ODX vypísané dole. Potrebný je váš lokátor v Stazione.
- Zóny: mapa sveta s nadviazanými zónami nazeleno a zónou aktuálnej značky nažlto; dole «zone lavorate: n/40» (nadviazané zóny: n/40, alebo n/90).

## 4. Otvorenie pretekov a hlavička Cabrillo

### Nové preteky

**File › Nuovo contest…** (Súbor › Nové preteky…) otvorí zoznam pretekov. Do poľa **Cerca** (Hľadať) napíšte časť názvu alebo kódu Cabrillo. Je to tabuľka, jeden riadok na preteky: **Data** (Dátum: kedy sa preteky konajú najbližšie), **Contest** (Preteky), **Cabrillo / titolo EDI** (Cabrillo / názov EDI: názov zapísaný v súbore denníka), **Modi** (Druhy prevádzky), **Bande** (Pásma), **Ore** (Hodiny). Klik na titulok stĺpca triedi, ďalší klik poradie obráti; predvolené je triedenie podľa dátumu, od dneška ďalej, a zvolené triedenie zostane. Dátum písaný normálnym písmom je zverejnený; **≈** znamená vypočítaný z pravidla pretekov (napr. «secondo weekend completo di marzo» – druhý celý víkend v marci), treba ho overiť; kurzívou sú preteky, pri ktorých je známy len mesiac («giorno da fissare» – deň sa určí), a celkom dole tie, pri ktorých je známy len už uskutočnený ročník. Keď myš zastavíte na riadku, zobrazí sa text propozícií. Vpravo sa volí rozsah (**Tutti** (Všetky), **HF**, **VHF / UHF / SHF**) a dátumy (**Tutte le date** (Všetky dátumy), **Solo date accertate** (Len overené dátumy), **Prossimi 30 giorni** (Najbližších 30 dní)). Preteky vyhradené staniciam inej krajiny alebo také, v ktorých sa z vašej krajiny nezískavajú body, sú zobrazené **sivo** s dôvodom vedľa názvu (napr. «in classifica solo stazioni in Germania» – do poradia len stanice v Nemecku, «da fuori W/VE non si fanno punti» – mimo W/VE sa body nezískavajú); krajina sa určuje zo značky v **Stazione** (Stanica). Stále sa dajú vybrať.

Pri spustení program znova otvorí posledné preteky a posledný denník. Ak sa preteky otvoria bez určeného denníka, súbor je `CODICE_AAAA.yalog`.

**Základné údaje, skôr než začnete.** Po výbere pretekov tlačidlom **Avanti** (Ďalej) alebo dvojklikom sa otvorí formulár s údajmi, ktoré pôjdu do Cabrillo alebo EDI: značka, lokátor, zóny, výkon, anténa, adresa, údaje, ktoré tieto preteky dávajú do výmeny (provincia, sekcia, IOTA, členské číslo), pásma a druhy prevádzky, meno, e-mail, klub, operátori, kategória alebo sekcia EDI. Predvyplnené sú hodnoty, ktoré ste v týchto pretekoch použili naposledy, inak tie všeobecné; **Rimetti i dati di Impostazioni › Stazione** (Vrátiť údaje z Nastavenia › Stanica) obnoví tie všeobecné. Pri zmene značky (napr. EA8/IC8XYZ) sa zóny prepočítajú. Názov súboru, ktorý sa vytvorí, vidno pod lokátorom. **Apri il contest** (Otvoriť preteky) vytvorí denník; po **Annulla** (Zrušiť) zostane otvorený ten predchádzajúci.

**File › Apri log…** (Súbor › Otvoriť denník…) otvorí existujúci denník `.yalog`: preteky, značka, lokátor a kategória sa vrátia na tie, s ktorými vznikol, pretože sú zapísané v denníku.

Pri otvorení pretekov:

- ak aktuálny druh prevádzky nepatrí do pretekov, prepne sa na prvý druh prevádzky pretekov;
- ak pásmo nepatrí do pretekov, prepne sa na pásmo pretekov;
- polia súťažného kódu a stĺpce denníka sa riadia propozíciami;
- údaje hlavičky a kategória sa vrátia na hodnoty uložené pre tieto preteky.

### Súbor denníka

Denník `.yalog` je textový súbor, do ktorého sa iba pripisuje: každé zadanie, úprava, zmazanie a QTC je riadok okamžite zapísaný na disk. Volá sa `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, napríklad `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` («/» sa zmení na «-»): dva denníky tých istých pretekov, jeden z domu a druhý z prechodného QTH, sa rozoznajú podľa názvu. Ak pri otvorenom denníku opravíte značku alebo lokátor, zmení sa aj názov súboru (nie pri prevádzke viacerých operátorov). V prvom riadku sú základné údaje denníka. Denníky z predchádzajúcich verzií si ponechajú svoj názov a údaje dostanú pri prvom otvorení. Ak sa počítač vypne, stratí sa najviac rozpracované spojenie; riadok, ktorý po havárii zostal napoly, sa pri opätovnom čítaní preskočí. **File › Apri cartella dei log** (Súbor › Otvoriť priečinok denníkov) otvorí priečinok.

### Údaje a kategória týchto pretekov

**Impostazioni › Dati e categoria di questo contest…** (Nastavenia › Údaje a kategória týchto pretekov…) obsahuje hlavičku Cabrillo, EDI a online skóre. Hore **Stazione in questo contest** (Stanica v týchto pretekoch): značka a lokátor použité len v týchto pretekoch (predvolené sú všeobecné z **Impostazioni › Stazione** (Nastavenia › Stanica); napríklad príležitostná značka alebo lokátor pri prevádzke z prechodného QTH). V páse transceivera sa pred kmitočtom zobrazí značka a lokátor otvorených pretekov. Sú to tie isté údaje ako vo formulári, ktorý sa otvára pred novými pretekmi, a **patria k otvorenému denníku**: ich zmena sa ostatných denníkov nedotkne. Údaje zhodné so všeobecnými sa riadia podľa **Impostazioni › Stazione**, keď ich tam zmeníte.

| Pole | Čo robí |
|---|---|
| Nome, Email, Club (meno, e-mail, klub) | hlavička denníka |
| Operatori (multi-op) (operátori) | značky operátorov |
| Operatore (operátor) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (asistencia) | NON-ASSISTED, ASSISTED (ak používate cluster, RBN alebo skimmer) |
| Banda (pásmo) | ALL alebo jediné pásmo (aj VHF/UHF/SHF, napr. 20M, 2M, 432) |
| Potenza (výkon) | HIGH, LOW, QRP (limity sú v propozíciách) |
| Modo (druh prevádzky) | MIXED, CW, SSB, RTTY, DIGI, FM; v pretekoch jediného druhu prevádzky aj tak platí druh prevádzky pretekov |
| Trasmettitori (vysielače) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (stanica) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (čas) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (len ak ich propozície pripúšťajú) |

Kategória slúži aj pri prevádzke viacerých operátorov na voľbu pravidiel vysielania (kapitola 12). S overlayom **CLASSIC** (CQ WW a CQ WPX) program sám vypočíta aj skóre Classic vedľa bežného (kapitola 5, *Hodiny činnosti a prestávky*); bez slova CLASSIC v kategórii ho nepočíta. Cabrillo obsahuje kategóriu, ktorú ste zvolili. V IOTA už uložené slovo DXPEDITION zostáva.

**Staničný denník.** **File › Log di stazione** (Súbor › Staničný denník) otvorí denník na každodennú prevádzku mimo pretekov: jediný súbor `STATION_log.yalog`, ktorý sa nikdy nekončí. Nemá skóre, násobiče ani duplicitné spojenia. Zadáva sa značka, reporty, meno, QTH a poznámky; pod poľami vidno «Mai collegato» (Zatiaľ bez spojenia) alebo koľkokrát a kedy ste už s danou stanicou pracovali.

**File › Copia questo contest nel log di stazione** (Súbor › Skopírovať tieto preteky do staničného denníka) pridá spojenia z otvorených pretekov a vynechá tie, ktoré tam už sú.

## 5. Zadávanie spojení

### Pole značky a súťažný kód

Napíšte značku: všetko sa samo prevedie na veľké písmená. Od 3 znakov sa pod poľami zobrazia tri riadky:

1. krajina, kontinent, zóna CQ, vzdialenosť v km a azimut;
2. **DOPPIO su questa banda** (duplicitné na tomto pásme, sivo), alebo **Nuovo moltiplicatore: …** (nový násobič), alebo **Nuovo · n punti** (nové · n bodov). Značka sa zafarbí ako v N1MM: **nazeleno**, ak má hodnotu aspoň dvoch rôznych násobičov (napr. zóna CQ a krajina), **načerveno**, ak má hodnotu jedného, prečiarknutá, ak je duplicitná;
3. so zapnutým QRZ.com meno, mesto, lokátor, QSL manažér a LoTW (kapitola 13).

Polia súťažného kódu sa menia podľa pretekov a, ak to propozície určujú, podľa značky (napr. W/VE alebo DX). V riadku zadávania je za značkou najprv to, čo odosielate: **RST tx** (dá sa zmeniť, napríklad v zmiešanom spojení CW/SSB) a tučne **číslo** a ďalšie odosielané údaje, ak ich preteky vyžadujú; potom to, čo prijímate (**RST rx**, číslo, lokátor, násobič). Pole RST sa samo vyplní hodnotou 599 (59 vo fónii) a sleduje zmenu druhu prevádzky: pri prechode z CW na SSB sa 599 zmení na 59 a naopak (report, ktorý ste napísali sami a ktorý nie je 59/599, zostane). Polia zóny CQ a ITU sa vyplnia z cty.dat; ak zónu opravíte, zostane vaša. Call history vyplní prázdne polia už známym súťažným kódom. Hodnota navrhnutá programom (call history, zóna, IOTA, lokátor) je **sivá a kurzívou**, kým ju v poli nepotvrdíte medzerníkom, klávesom Tab alebo Enter, alebo ju neprepíšete: tak odlíšite, čo ste počuli, od toho, čo program očakáva. Zápis sa nezastaví; ak zmeníte značku, nepotvrdená hodnota sa aktualizuje alebo odstráni.

**Presun medzi poľami.** Medzerník alebo Tab: ďalšie pole; smerom dopredu sa už vyplnené pole RST preskočí. Shift+Tab: predchádzajúce pole.

**Skrátené čísla.** So zapnutým **Numeri abbreviati** (Skrátené čísla; predvolene zapnuté, kapitola 15) môžete v poradovom čísle písať N = 9, T alebo O = 0, A = 1: «1TN» sa počas písania zmení na 109. Do denníka sa zapíšu číslice.

### Enter: ESM alebo štýl CT/QARTest

Volí sa v **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Nastavenia › Transceiver, kľúčovač a zvuk… › Kláves Enter). Predvolený je ESM.

Na zapnutie a vypnutie počas prevádzky slúži tlačidlo **ESM** vedľa RUN: zelená = zapnuté. So zapnutým ESM majú rámik tlačidlá F, ktoré sa vyšlú pri ďalšom Enteri. Funguje v CW, RTTY aj fónii.

**ESM (ako v N1MM)**, v RUN:

| Situácia | Enter vykoná |
|---|---|
| pole značky prázdne | F1 (CQ) |
| značka je duplicitná | F6 (QSO B4) |
| neúplný súťažný kód | F5 + F2 (jeho značka a súťažný kód) a fokus na ďalšie pole |
| tej značke ste už odpovedali a kurzor je na kóde, zatiaľ prázdnom | F8 (AGN): žiada o zopakovanie |
| úplný súťažný kód | F3 (TU) a uloží spojenie |
| kód úplný, ale značku ste po odpovedi opravili | F5 + F3 (správna značka a TU) a uloží spojenie |

V S&P:

| Situácia | Enter vykoná |
|---|---|
| pole značky prázdne | nič |
| neúplný súťažný kód | F4 (moja značka) a fokus na ďalšie pole |
| úplný súťažný kód | F2 (súťažný kód) a uloží |

Vo fónii sú F5 + F2 dve hlasové správy po sebe, so zapnutým PTT.

**Štýl CT/QARTest**: Enter uloží spojenie, keď je súťažný kód úplný; Ins = jeho značka a súťažný kód; + = F3 (TU) a uloží.

Kláves **Ins** odošle «jeho značka + súťažný kód» aj v režime ESM.

### Kontroly pred uložením

Pred uložením program kontroluje polia:

| Pole | Kontrola |
|---|---|
| Lokátor | 6 znakov (alebo 8; 4 tam, kde to propozície pripúšťajú), platný |
| Štvorec so 4 znakmi | platný (napr. JN61) |
| Poradové číslo | len číslice, najviac 5 |
| Zóna CQ | 1–40 |
| Zóna ITU | 1–90 |
| Pole so zoznamom | hodnota je v zozname prípustných (provincie, štáty, sekcie…) |

V pretekoch UBA (UBA DX, PSK63, Spring, ON Contest) **sekcia UBA, ktorá nie je v zozname**, neblokuje: spojenie sa zapíše tak, ako je napísané, a pod poľami sa zobrazí «⚠ sezione … non in elenco — accettata come scritta» (sekcia … nie je v zozname – prijatá tak, ako je napísaná); spojenie sa dostane aj medzi spojenia na kontrolu (File › Verifica del regolamento). «XXX» (nečlenovia) je v zozname: žiadne upozornenie, ale v UBA DX sa nepočíta ako násobič. Belgické špeciálne značky (OR, OS, OQ, OP0…) sa počítajú ako samostatný prefix, vypočítaný ako vo WPX (OR50UBA → OR50, OS0S → OS0).

Ak pole nevyhovuje, spojenie sa neuloží: správa povie, čo je zle, a fokus prejde na dané pole. **Ctrl+Enter** uloží aj tak.

Ďalej sú tu **mäkké upozornenia**, najčastejšie chyby pri vyhodnocovaní denníkov:

- značka chýba v databázach, ale sú tam podobné («forse …», «možno …»);
- lokátor iný ako známy pre danú značku (mimo VKV pretekov; pre VKV pozri nižšie);
- poradové číslo oveľa vyššie ako prijaté za posledné dve hodiny (treba aspoň 10 spojení).

- IOTA: referencia, ktorá v zozname neexistuje, patrí inej krajine DXCC ako značka, alebo sa líši od tej, ktorá pre danú značku vyplýva (z denníka, z call history, zo spotu clustra alebo z krajiny).

Pri prvom Enter sa zobrazí upozornenie (nažlto, s «Invio di nuovo per registrare» — znova Enter na uloženie); pri druhom Enter sa spojenie uloží.

**VKV preteky: potvrdenie lokátora.** V pretekoch s výmenou lokátora (od 50 MHz vyššie), ak prijatý lokátor nesedí s lokátorom z predchádzajúceho spojenia s tou istou stanicou v tomto denníku, z call history alebo z databáz (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), pred zápisom sa zobrazí krátka otázka, napríklad «JN61FW atteso (call history): registro JN61FX?» (očakávaný JN61FW (call history): zapísať JN61FX?). **Enter** = Áno, spojenie sa zapíše s napísaným lokátorom; **Esc** = Nie, vrátite sa do poľa lokátora a opravíte ho. Ak je stanica známa vo viacerých štvorcoch a napísaný lokátor je jeden z nich, nepýta sa nič. Nezvyčajné vzdialenosti sa počas prevádzky nehlásia, len pri kontrole propozícií.

### IOTA: skupina a násobič v druhom druhu prevádzky

V pretekoch s poľom IOTA (RSGB IOTA):

- keď je v poli referencia, v prvom riadku pod poľami sa zobrazí **riferimento · nome del gruppo** (referencia · názov skupiny) (napr. «EU-017 · Eolie (Aeolian) Islands»); je potrebný zoznam IOTA v priečinku `dati` (kapitola 2);
- po napísaní značky sa prázdne pole IOTA samo vyplní očakávanou referenciou: najprv z denníka pretekov, potom z call history, potom z posledného spotu clustra s referenciou v komentári, nakoniec z krajiny DXCC, ak zodpovedá jedinej skupine IOTA (napr. G = EU-005). Ak ju opravíte, zostane vaša;
- nažlto upozornenia: neexistujúca referencia, inej krajiny DXCC, odlišná od očakávanej;
- v pretekoch, kde ten istý násobič platí podľa pásma **aj podľa druhu prevádzky** (IOTA: CW a SSB), ak je referencia nadviazaná jedným druhom a druhým nie, zobrazí sa napríklad «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 nadviazaná v CW na 20 m, chýba v SSB): je čas požiadať o QSY na fóniu alebo si to pripomenúť, keď stanica prejde na SSB.

### Príkazy v poli značky

Napíšte a stlačte Enter:

| Napíšete | Stane sa |
|---|---|
| frekvencia v kHz (napr. `14025.3`) | QSY na túto frekvenciu |
| frekvencia pod 1000 (napr. `025.3`) | QSY v rámci toho istého pásma: aktuálne MHz zostanú |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | zmena druhu prevádzky |

### Duplicitné spojenia, násobiče a body

Skóre sa samo prepočíta pri každom spojení, úprave alebo zmazaní. Duplicitné spojenia zostanú v denníku s «(dupe)» a majú nulovú hodnotu.

**Stanice /MM v CQ WW (CW, SSB a RTTY).** Námorné pohyblivé stanice nemajú krajinu: platia len ako násobič zóny, nikdy ako krajina, bez upozornení. Zóna je tá, ktorú prijmete (neponúka sa zóna domácej značky a neporovnáva sa s cty.dat); body sa počítajú podľa kontinentu tejto zóny (I2XYZ/MM v zóne 15 má pre Taliana hodnotu 1 bod, nie nulu ako rovnaká krajina). Zóny na rozhraní dvoch kontinentov (20, 28, 40) a /MM bez zóny platia ako iný kontinent. Vo WPX /MM nemení prefix. Odosielané poradové číslo je najvyššie už odoslané + 1, takže sa po zmazaní neopakuje. Či je priebežné, alebo od 001 na každom pásme, určujú propozície pretekov (IARU R1 VHF/UHF/µW a takmer všetky VKV preteky na km: pre každé pásmo; Field Day di Ferragosto: priebežné): voľba je uvedená v **Impostazioni › Dati e categoria di questo contest** (Nastavenia › Údaje a kategória týchto pretekov), riadok «Progressivo» (poradové číslo).

### Oprava denníka

| Akcia | Ako |
|---|---|
| Upraviť spojenie | dvojklik na riadok, alebo **Modifica › Modifica QSO selezionato (o l'ultimo)** (Úpravy › Upraviť vybrané spojenie (alebo posledné)) |
| Zmazať spojenie | Delete na riadku, alebo **Modifica › Cancella QSO selezionato** (Úpravy › Zmazať vybrané spojenie) |
| Vrátiť poslednú zmenu | **Ctrl+Shift+Z**, alebo **Modifica › Annulla ultima modifica al log** (Úpravy › Vrátiť poslednú zmenu denníka) |
| Vymazať riadok zadávania | **Alt+W** |

Okno **Modifica QSO** (Úprava spojenia):

| Pole | Čo robí |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (čas UTC) | čas spojenia |
| Frequenza (kHz) (frekvencia, kHz) | pásmo sa prepočíta z frekvencie |
| Modo (druh prevádzky) | druh prevádzky spojenia |
| Nominativo (značka) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Prijaté: RST, Prijaté: Lokátor, …) | jedno pole pre každú položku súťažného kódu pretekov (ako samostatné polia ADIF: RST_RCVD, SRX, GRIDSQUARE…); ak má spojenie hodnoty navyše, objaví sa **Ricevuto: altro** (Prijaté: ostatné) |
| RST inviato (Odoslané RST) | ak ho zmeníte a nesiahnete na odoslaný súťažný kód, aktualizuje sa aj súťažný kód (RST_SENT v ADIF) |
| Progressivo inviato (odoslané poradové číslo) | ak zmeníte číslo a nesiahnete na odoslaný súťažný kód, aktualizuje sa aj súťažný kód |
| Scambio inviato (odoslaný súťažný kód) | ako sa zobrazí v Cabrillo (napr. 599 015) |

Upravuje sa kópia: spojenie v denníku sa zmení až po OK. Funkcia späť platí pre zadania, úpravy a zmazania vykonané od otvorenia denníka. **Non contare (X-QSO)** (Nepočítať): zaškrtávacie políčko v okne úprav (pravé tlačidlo na riadku) alebo položka v ponuke Modifica ponechá spojenie v denníku s 0 bodmi a bez násobičov; riadok ukazuje «(non conta)» a v Cabrille vyjde ako `X-QSO:`, takže protistanica nie je hodnotená ako «nie je v denníku». So stanicou možno nadviazať spojenie znova. Nepočítajú sa ani riadky `X-QSO:` z importovaného Cabrilla. V súboroch EDI, ktoré X-QSO nepoznajú, má spojenie 0 bodov.

### Hodiny činnosti a prestávky (Ctrl+O)

Mnohé pravidlá obmedzujú hodiny činnosti jedného operátora: CQ WPX 36 hodín zo 48, WAE 36 zo 48, ARRL 10 m 36 zo 48, Sweepstakes 24 z 30 (všetky stanice), ARRL RTTY Roundup 24 z 30 s najviac dvoma prestávkami, NAQP 10 z 12, IOTA 12 z 24 v kategórii 12 hodín, CQ WW a WPX «Classic» 24 zo 48, VKV «6 hodín» v najviac dvoch obdobiach. CQ WW, ARRL DX a IARU HF obmedzenia nemajú. **Visualizza › Ore di attività e pause** (Zobraziť › Hodiny činnosti a prestávky) (Ctrl+O) ukazuje pre kategóriu zvolenú v *Dati e categoria di questo contest* (Údaje a kategória týchto pretekov):

- pravidlá: maximum hodín, minimálna prestávka, najvyšší počet prestávok alebo období, pravidlo 10 minút a zmeny pásma za hodinu pri multi, so zdrojom v pravidlách (ešte nepotvrdené limity sú označené ako predbežné);
- veľkým písmom využité hodiny, zostávajúce (zelenou, oranžovou pod 30 minút, červenou, keď sa minuli), prebiehajúcu prestávku a koľko prestávky ešte musíte urobiť do konca;
- časovú os pretekov: činnosť modrou, platné prestávky zelenou, príliš krátke medzery (ktoré sa počítajú ako činnosť) oranžovou, ohlásené prestávky nad pruhom, «teraz» červenou;
- zoznam úsekov bez QSO, s tými, ktoré platia ako prestávka, a tými, ktoré nie;
- rady: o koľkej sa hodiny minú, ak budete vysielať bez prestávky, koľko prestávok zostáva, hodiny dňa s doteraz najmenším počtom QSO (najlepšie na zastavenie).

**Ako sa počítajú.** Ako pri kontrole denníkov je každá minúta s aspoň jedným QSO (alebo QTC vo WAE) činnosť; séria minút bez QSO je platná prestávka, len ak dosiahne minimálnu dĺžku, inak sa počíta ako činnosť. Medzi dvoma QSO preto nechajte o minútu viac než minimum: pre prestávku 60 minút po QSO o 12:00 ďalšie o 13:01 alebo neskôr (12:00 → 13:00 necháva len 59 voľných minút). Čas pred prvým QSO a po poslednom je prestávka; v Stew Perry sa aj tieto minúty počítajú ako činnosť, ak je medzera kratšia než 30 minút. V ARRL RTTY Roundup platia len dve najdlhšie prestávky. Ak limit prekročíte, program povie, od ktorej hodiny a koľko QSO riskuje, že sa nezapočíta (mnohé pravidlá počítajú len prvé hodiny). Je to len upozornenie: môžete ďalej zapisovať a spojenia navyše zostanú v denníku aj v skóre (aj v Sweepstakes, 24 hodín z 30): rozhodne log checker.

**Skóre Classic.** Ak je v kategórii overlay CLASSIC (CQ WW, CQ WPX), pod skóre sa zobrazí «Classic (prime 24 h di attività)» (Classic, prvých 24 h činnosti) so skóre len z prvých 24 hodín činnosti, počítaných ako vyššie s prestávkami aspoň 60 minút: propozície hovoria, že ak má denník viac, počíta sa len prvých 24. Ak ste ich prekročili, riadok uvádza, od akého času sa spojenia do Classic nepočítajú; bežné skóre zostáva z celého denníka. Ten istý riadok je v súhrne aj v kontrole propozícií.

**FT4 Field Day, dvanásťhodinové kategórie.** V poli «Čas» zvoľte 12-HOURS: program sám započíta 12 hodín UTC s najväčším počtom bodov, aj keď nejdú po sebe; vedľa skóre je potom napríklad «(12/20 h)».

**Ohlásené prestávky.** «Inizio pausa» (Začiatok prestávky) a «Fine pausa» (Koniec prestávky) označujú prestávku, ktorú práve robíte; «Aggiungi pausa…» (Pridať prestávku…) ju zapíše ručne (`gg/mm hh:mm - gg/mm hh:mm`, alebo len `hh:mm - hh:mm`, s poznámkou za bodkočiarkou). Program povie, či je platná, či je príliš krátka alebo či je v nej QSO. Vždy sa počítajú minúty bez QSO v denníku: ohlásenie prestávky slúži na jej sledovanie. Začiatok pretekov sa odvodí z pravidiel a z prvého QSO; pomocou «Cambia inizio…» (Zmeniť začiatok…) ho zvolíte sami. **Skúšobné spojenia.** V čase začiatku, ak je v denníku málo spojení (najviac 30) z predchádzajúcich troch hodín, sa program spýta, či ich archivovať a začať znova od 001; úplná kópia denníka zostane v priečinku denníkov v súbore `.prova-….yalog`. Okno nepreberá fokus, takže môžete ďalej písať. Ak pravidlá čas neuvádzajú, otázka sa objaví až po jeho zvolení pomocou «Cambia inizio…».

**CQ Bande Basse Italia, 160 m.** Propozície dovoľujú najviac 10 minút od prvého QSO na 160, potom 10 minút prestávku; QSO na inom pásme ukončí reláciu. Vedľa hodín je odpočítavanie («160 m: do 18:42» alebo «160 m: prestávka do 18:53») s upozornením 2 minúty pred koncom. QSO počas prestávky sa dá zapísať, ale program upozorní. Prijaté číslo MDXC sa píše do tretieho poľa: má hodnotu 10 bodov (20 za IQ a IY).

Keď zostáva 30 a 10 minút činnosti, a keď sa minú, objaví sa upozornenie v spodnom pruhu (vypína sa v tom istom okne).

**Hodiny.** Pri štarte sa program spýta na čas servera NTP (pool.ntp.org, potom time.google.com) a upozorní, ak sa hodiny PC mýlia o viac než 2 sekundy, a povie o koľko: treba ich opraviť vo Windows pred pretekmi, lebo časy QSO pochádzajú z PC. Čas PC sa nemení. Kontrola sa vypína, alebo sa hneď zopakuje, v okne hodín činnosti; ak nie je sieť alebo je port UDP 123 zatvorený, nestane sa nič.

### Kontrola propozícií a spojenia na kontrolu

**File › Verifica del regolamento** (Súbor › Kontrola propozícií) skontroluje denník pred odoslaním: kategóriu, výkon odoslaný v súťažnom kóde nad maximum kategórie (ARRL DX mimo W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)»), nepovolené spojenia alebo mimo segmentu, hodiny činnosti a prestávky, skóre Classic, ak je deklarované, pravidlo 10 minút a zmeny pásma pri multi, poradové čísla, ktoré nerastú, kam a kedy poslať denník. Pod tým je zoznam **QSO da rivedere** (spojenia na kontrolu), jedno na riadok s dôvodom:

- značka, ktorá nie je v MASTER.SCP (pri /P, /MM a podobných platí aj domáca značka): «unico, non in MASTER.SCP» (jediné, nie je v MASTER.SCP), ak ste s ňou mali len jedno spojenie, inak koľkokrát;
- bez načítaného MASTER.SCP všetky jedinečné značky;
- zóna CQ alebo ITU iná ako očakávaná: z call history alebo z cty.dat v krajinách s jedinou zónou (pre USA, Kanadu, ázijské Rusko, Austráliu, Brazíliu a ďalšie krajiny s viacerými zónami len z call history). Stanice /MM v CQ WW sa neporovnávajú.
- VKV preteky: vzdialenosť nad hodnovarné maximum pre pásmo a druh prevádzky, «spesso un locatore copiato male» (často zle prijatý lokátor). Maximá vo fónii a CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 a 9 cm 1000, 6 a 3 cm 900, 24 GHz 600, milimetrové vlny 400–200; s FT8/FT4 a meteor scatter (MSK144, JT6M, FSK441) o niečo viac (2 m: 2500 a 2400 km). Pásmo 6 m (Es, F2) sa nekontroluje.
- ARRL 160 m: sekcia ARRL/RAC, ktorá nesedí s oblasťou značky (napr. W1ABC, ktorý dáva STX; KH6 = PAC, KL7 = AK, KP4 = PR alebo VI, VE3 = ONE/ONN/ONS/GH). Počas spojenia sa rovnaké upozornenie zobrazí pod poľami («— accettata come scritta», prijatá tak, ako je napísaná) a spojenie sa zapíše tak, ako je: v USA sa dá vysielať aj mimo vlastnej oblasti, prenosná «W1ABC/5» platí pre oblasť 5.
- hodnota prijatá mimo zoznamu (napr. «sezione QQQ non in elenco» v pretekoch UBA alebo powiat v SP DX RTTY, ktorý nie je v oficiálnom zozname).
- zóna, okres, sekcia, ostrov alebo lokátor iné než tie, ktoré tá istá stanica odovzdala v ostatných spojeniach: «Zóna 04, v ostatných spojeniach 05»;
- značka urobená len raz a takmer rovnaká ako značka nadviazaná viackrát: «podobná K5ZD, nadviazané 3-krát».

**ARRL 10 m, zmiešaný súťažný kód.** W/VE a XE (aj KH6 a KL7) dávajú štát alebo provinciu, DX stanice poradové číslo. Ak DX stanica dá skratku alebo W/VE/XE dá číslo, spojenie sa zapíše tak, ako je napísané, s upozornením pod poľami («… — accettato come scritto», prijaté tak, ako je napísané), ktoré neblokuje; kontrola propozícií uvedie, koľko ich je. Spojenie má svoje body; číslo namiesto štátu nedáva násobič, kým pri DX stanici násobič aj tak vyplýva zo značky.

**Dvojklik** na riadok otvorí **Modifica QSO** (Úprava spojenia); po OK sa zoznam aktualizuje. Správne značky zostanú tak, ako sú: zoznam slúži na ich opätovnú kontrolu, nič neodstraňuje.

Vo WAE nasleduje zoznam **QTC da rivedere** (QTC na kontrolu), jeden riadok na sériu: čas mimo obdobia pretekov; značka v prijatom riadku, ktorá nie je v MASTER.SCP (ak je načítaný); neúplná séria (menej riadkov, ako je uvedené v «n/m») alebo riadok bez času, značky či čísla; číslovanie vlastných sérií preskočené, opakované alebo dozadu a séria od tej istej stanice prijatá dvakrát; viac ako 10 QTC s tou istou stanicou; spojenie odovzdané samotnej stanici; QTC v nepovolenom smere (EU-EU alebo DX-DX v CW/SSB).

## 6. Makrá F1–F12

Klávesy F1–F12 (alebo tlačidlá vpravo od riadku zadávania) odošlú makro aktuálneho druhu prevádzky: CW, RTTY (aj PSK a ostatné digitálne druhy) alebo hlasovú správu v SSB, FM a AM. Na tlačidle je popis makra.

**Pravé tlačidlo myši na tlačidle**: otvorí sa **Macro e messaggi vocali** (Makrá a hlasové správy) priamo na poli tohto klávesu a tohto druhu prevádzky.

### Predvolené makrá

| Kláves | CW | RTTY | SSB (popis) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (súťažný kód) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (moja značka) |
| F5 | `!` | `!` | Suo call (jeho značka) |
| F6 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F7 | `?` | `AGN?` | ? |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

### Premenné

| Premenná | Nahradí sa |
|---|---|
| `*` alebo `{MYCALL}` | vašou značkou |
| `!` alebo `{CALL}` | značkou z poľa |
| `#` alebo `{NR}` | poradovým číslom na odoslanie (3 číslice) |
| `{EXCH}` | súťažným kódom na odoslanie podľa pretekov |
| `{LOC}` | vaším lokátorom |
| `{WIPE}` | nevysiela: vymaže riadok zadávania |
| `{SPOT}` | nevysiela: pošle do clustera spot značky z poľa na aktuálnej frekvencii |
| `{LOG}` | po správe zapíše spojenie, v CW, RTTY aj fónii. Pri neúplnom kóde nevysiela a upozorní; s prázdnym poľom značky len pošle správu |
| `<` a `>` (len CW) | rýchlosť +2 alebo −2 WPM od tohto miesta; na konci správy sa vráti pôvodná |
| `{CR}` (len RTTY) | nový riadok na tomto mieste |

V CW sa 599 vždy zmení na 5NN; v poradovom čísle sa nuly a deviatky skracujú podľa **Numeri tagliati in CW** (Skrátené čísla v CW, kapitola 15). Zóny a ostatné polia zostávajú vždy v číslach: v CQ WW sa odošle «5NN 15», aj keď je poradové číslo spojenia rovnaké ako číslo zóny. V ARRL DX mimo W/VE sa výkon odošle presne tak, ako ho napíšete v *Potenza (W)* (výkon (W)) v údajoch stanice («5NN 100», «5NN 1000»): žiadne automatické 1K ani KW a žiadne skracované čísla; ak uprednostňujete «KW» alebo «1TT», napíšte ich do makier.

Predvolené makrá `{LOG}` neobsahujú: ak ho chcete používať, napíšte ho na koniec správy s pozdravom, napríklad F3 = `TU * {LOG}`. So zapnutým ESM sa spojenie aj tak zapíše len raz.

### Automatický nový riadok v RTTY

V sekcii RTTY okna makier je **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Automatický nový riadok — nový riadok pred a po každom makre RTTY, odporúčané), predvolene zapnuté. Každé makro začne na novom riadku a skončí novým riadkom, ako v MMTTY a v pretekárskych programoch: prijímajúci vidí každú reláciu na samostatnom riadku. Ak je vypnuté, vysiela sa len text nasledovaný medzerou.

### Import makier z N1MM

**File › Importa › Macro N1MM (.mc)…** (Súbor › Importovať › Makrá N1MM (.mc)…) načíta jeden alebo viac súborov `.mc`. Použijú sa klávesy F1–F12 prvej sekcie (RUN); nasledujúce makrá S&P sa nenačítavajú. Skupina sa určí takto: súbor s WAV alebo so «SSB» v názve → hlasové správy; «Digi» alebo «RTTY» v názve, alebo `{TX}` v texte → RTTY; inak CW. Premenné N1MM sa prevedú (`{SENTRST}` → 599, `#` → `{NR}`); tie, ktoré YA-CONTEST nepozná, sa odstránia.

## 7. CW

### Vysielanie

Kľúčovač sa volí v **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Nastavenia › Transceiver, kľúčovač a zvuk › Kľúčovanie CW):

| Voľba | Ako vysiela |
|---|---|
| none | žiadny kľúčovač |
| winkeyer | WinKeyer na zvolenom porte; rýchlosť, váha a časy PTT prichádzajú z YA-CONTEST |
| dtr / rts | linka DTR alebo RTS sériového portu (aj toho istého ako CAT, cez interný mostík) |
| audio | tón CW do zvukového vstupu transceivera, ktorý zostáva v USB/AM/FM |
| cat | CW generuje transceiver cez CAT, ak to Hamlib umožňuje |

Pri DTR/RTS, ak PTT používa tú istú linku ako kľúčovač, samostatné PTT sa nepoužíva.

**Rýchlosť.** PgUp / PgDn: ±2 WPM, hneď aj na kľúčovači (od 10 do 60 WPM). Rýchlosť zostane uložená. V makrách ju `<` a `>` menia pre úsek textu.

**CW cez CAT.** Rýchlosť z YA-CONTEST ide aj do kľúčovača transceivera, ak príkaz prijíma; inak zostane tá nastavená na transceiveri. Transceivery **Yaesu** (napr. FTDX10, FT-891) vysielajú len celé slová: čo napíšete na CW klávesnici, odíde po medzere alebo po krátkej pauze a každé slovo čaká na koniec predchádzajúceho. Icom, Kenwood a Elecraft prijímajú aj jednotlivé písmená. **CW klávesnica cez CAT** (Nastavenia › Transceiver, kľúčovač a zvuk) ponúka voľby: automaticky, písmeno po písmene, po celých slovách. Ak niečo nefunguje, zapnite **Podrobný záznam**: súbor `dettaglio.log` v priečinku diagnostiky hovorí, čo odišlo, kedy a s akou chybou.

**Váha.** **Peso del CW** (Váha CW): 50 = normálna (čiarka = 3 bodky), vyššia = ťažšie značky, od 25 do 75. Platí pre DTR/RTS, WinKeyer a audio.

**Esc** okamžite zastaví vysielanie, nech je fokus kdekoľvek.

Odvysielaný text sa zobrazí načerveno v paneli **Testo ricevuto** (Prijatý text), na novom riadku, **znak po znaku tak, ako odchádza** (s WinKeyerom a s kľúčovačom na DTR/RTS; pri CW cez CAT celý hneď pri štarte), ak je panel viditeľný (CW so zapnutým dekodérom). Ak prerušíte klávesom **Esc**, vidíte, kam až vysielanie došlo.

### CW klávesnica (Ctrl+K alebo Alt+K)

Len v CW. **Ctrl+K** alebo **Alt+K** otvorí okienko **Tastiera CW** (CW klávesnica):

- pri otvorení sa zapne PTT (po kontrole prevádzky viacerých operátorov a zosilňovača);
- každý napísaný znak sa hneď odvysiela (pri CW cez CAT na Yaesu každé slovo); mazanie nevráti už odvysielané;
- **Enter**, alebo znova **Ctrl+K** / **Alt+K**, zatvorí okienko po poslednom znaku vo fronte a vypne PTT;
- **Esc** okamžite zastaví vysielanie a zatvorí okienko, aj keď sa čaká na posledné slovo;
- odoslaný text sa zobrazuje načerveno v Testo ricevuto, tak ako odchádza.

V RTTY naopak **Ctrl+K** / **Alt+K** presunie kurzor do poľa voľného textu (pozri kapitolu RTTY).

Potrebný je nakonfigurovaný CW kľúčovač; v inom druhu prevádzky program hlási «Tastiera CW: passa prima in CW» (CW klávesnica: najprv prepnite na CW).

### Príjem: dekodér a vodopád

So zapnutým **Decodificatore CW** (Dekodér CW; predvolene zapnutý) v druhu prevádzky CW panel **Testo ricevuto** (Prijatý text) ukazuje text dekódovaný zo zvukového vstupu z transceivera a nad ním **vodorovný vodopád**. Dekodér pochádza z CWKey od IZ0JNY.

- Dekodér zachytí signál vnútri CW filtra načítaného z transceivera (ak ho transceiver neoznamuje, platí šírka zapísaná v poli **Filtro CW della radio**, CW filter transceivera, predvolene 500 Hz) okolo **Pitch CW** (Výška tónu CW; predvolene 600 Hz) a sleduje ho.
- **DeepCW** (neurónová sieť od e04, prevod IZ0JNY) omnoho lepšie zachytí slabé signály a signály s QSB, s oneskorením textu asi 2 sekundy; rýchlosť a zachytenie zostávajú na klasickom dekodéri. V balíku pre Windows 7 nie je.
- Stavový riadok panelu ukazuje rýchlosť (s «~», kým nie je zachytený), dekódovanú frekvenciu, výšku tónu, SNR a či je DeepCW aktívny.

**Vodopád CW.** Čas plynie zľava doprava (prítomnosť vpravo), frekvencia je zvislo. Pás dekódovaného signálu je zvýraznený a pod ním sa objavujú dekódované písmená, zarovnané so značkami.

| Myš | Účinok |
|---|---|
| kliknutie na stopu | s pripojenou stanicou sa stanica preladí na signál, ktorý padne na pitch (nulové zázneje); bez stanice sa dekodér preladí na túto frekvenciu |
| kliknutie pravým tlačidlom na stopu | split: vysielacia frekvencia ide na kliknutý signál, príjem zostáva, kde je; pravé tlačidlo na čiare pitch = split vypnutý |
| koliesko | viditeľné sekundy (od 3 do 20): menej sekúnd = rýchlejší posun a širšie značky |
| Ctrl + koliesko | intenzita |
| Shift + koliesko | biela pri silných signáloch: pri 0 končí stupnica na zelenej |

Rozbaľovacia ponuka v záhlaví panelu volí viditeľné sekundy: 3, 5, 8, 10, 15, 20 s (predvolene 10); voľba zostane uložená.

Dekódovaný text nezobrazuje časy; s časmi UTC sa zapisuje do súboru `log/decodifica_AAAAMMGG.txt`.

**Značky z dekodéra.** Program číta dekódovaný text a vyberie z neho značku aj vtedy, keď príde «zlepená», ako sa to stáva pri skutočných signáloch: v «CQCQW3RJ W3R J W3RJ» oddelí CQ prilepené vpredu, spojí rozdelené kúsky («W3R J» → W3RJ) a ponechá tvar opakovaný najviackrát. Značka platí, ak prišla dvakrát alebo po CQ, TEST, DE či QRZ; MASTER.SCP, call history a denník ju potvrdzujú (značka, ktorú databázy nepoznajú, musí byť zopakovaná aj po CQ). Keď ju rozpozná, značka sa v prijatom texte zafarbí **nazeleno** (klik na «CQCQW3RJ» vloží W3RJ do poľa), pod poľom a navrchu check partial sa zobrazí **«Dal decodificatore: W3RJ (CQ)»** (Z dekodéra; klik = do poľa) a v band map vznikne spot **SKM** na jej frekvencii. V **S&P**, ak je pole značky prázdne, značka sa tam vloží sama (políčko **Nominativo dal decodificatore** (Značka z dekodéra), predvolene zapnuté; nikdy pre duplicitné spojenie); v **RUN** sa pole nemení: stačí klik. Po QSY o viac ako 150 Hz sa začína odznova.

**Zvukový skimmer (priepustné pásmo prijímača).** Keď je políčko zapnuté (predvolene), ten istý zvuk z transceivera ide aj do skimmera, ktorý dekóduje **naraz všetky CW vnútri filtra** (tón od 200 do 3200 Hz, až 8 signálov, najsilnejšie ako prvé, oddelené aj len o 70 Hz), nielen ten na pitchi. Značky, ktoré volajú **CQ alebo TEST** (napr. «CQ IZ0JNY», «TEST IZ0JNY») alebo sa opakujú, idú do band map ako spoty **SKM** (svetlomodrý kosoštvorec, «SKM nn wpm»), na skutočnej frekvencii: dial + (tón − pitch), obrátene v CW-R. Aby ste ich videli viac, oplatí sa široký filter (2,4–3 kHz): predvolený samostatný filter pre CW má 600 Hz, rozšíri sa cez Ctrl+Shift+F alebo v nastaveniach (kapitola 10); počas vysielania skimmer nepočúva a po každom QSY začína znova. Stavový riadok panela ukazuje, koľko kanálov je otvorených a koľko spotov dal. Dobre zvláda čisté signály od asi 5 dB nad šumom v 500 Hz (asi 10 dB v jeho kanáli 31 Hz), aj pri 38 WPM; pri QRM, silnom QSB alebo nepravidelnom ručnom kľúčovaní môže znaky stratiť alebo pomýliť, preto platí len to, čo sa opakuje alebo nasleduje po CQ/TEST.

**Dekódovanie riadené podľa MASTER.SCP a call history.** S políčkom predvolene zapnutým (Impostazioni › Radio, keyer e audio, platí pre CW a RTTY) sa značky z dekodéra a zo skimmerov porovnávajú s tými, ktoré sa očakáva, že budete počuť: MASTER.SCP/Master.dta, call history, značky už v denníku a značky v band map (posledné dve majú väčšiu váhu). Porovnanie zohľadňuje typické chyby druhu prevádzky: v CW zamenené, stratené alebo nadbytočné bodky a čiarky (E↔T, S↔H, H↔5), falošné E alebo T pred alebo za, roztrhnutý znak alebo dva zlúčené (W → AT), nerozpoznaný znak «*»; v RTTY stratené prepnutie písmená/číslice (DLQABC → DL1ABC) a chybné bity kódu; v oboch slová zlepené pre stratenú medzeru («DL1ABCTEST»). Viac kópií tej istej značky s rôznymi chybami sa sčítava. Pravidlá: prečítaná značka, ktorá už je v niektorom zozname, sa **nemení**, iba pri oveľa silnejších dôkazoch; značka správneho tvaru, ktorá nie je v žiadnom zozname (**nová stanica**), zostane tak, ako je, s **«?»**, a opraví sa len vtedy, ak je kandidát už v denníku alebo v band map; text, ktorý nie je značkou («TDL1ABC», «W*WP»), sa opraví len vtedy, ak je kandidát jasne najpravdepodobnejší. **Prijatý text sa nikdy neprepisuje**: v okne zostane dekódovaný; návrh «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» ukazuje vedľa prečítaný text; **neistá** značka sa zobrazí s **«?»** a bledšie a v S&P ide sama do poľa len vtedy, ak prišla rovnaká viackrát bez opráv (nová stanica), nikdy ak ide o neistú opravu; v band map je neistý spot SKM kurzívou s «?» a «forse …» (možno …, najpravdepodobnejšia alternatíva), opravený má v komentári «letto …» (prečítané …). V RTTY sa značky volané po CQ/TEST/DE/QRZ alebo opakované (aj v slovách { } Repeat Match) zvýraznia a navrhnú ako v CW, ale pole sa samo nevyplní. V pretekoch, ktoré zakazujú databázy (napr. WRTC), sa používajú len značky z denníka. Merania na skúšobnom stole (`YaBench calls`, syntetický zvuk so skutočnými značkami z MASTER.SCP, každá piata odstránená zo zoznamu ako nová stanica): správne značky v CW z 52 na 55 % (58 % s band map), v RTTY s DeepRTTY zo 66 na 68 % (73 % s band map; pri −12 dB z 24 na 34 %, 48 % s band map), žiadna správna značka zmenená na nesprávnu a žiadna nová stanica pokazená; podrobnosti v tools/bench/README.md.

## 8. RTTY

### Vysielanie

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Nastavenia › Transceiver, kľúčovač a zvuk › Vysielanie RTTY):

| Voľba | Ako vysiela |
|---|---|
| afsk | zvukové tóny (mark a space) do transceivera, zo zvukovej karty, zo zvuku cez LAN alebo cez TCI |
| fsk-dtr | FSK na linke DTR sériového portu |
| fsk-rts | FSK na linke RTS |
| fsk-uart | FSK zo sériového portu rýchlosťou 45,45 Bd |

**Tono mark** (Tón mark; predvolene 2125 Hz; pri starších transceiveroch možno použiť 1275) a **Shift** (predvolene 170 Hz) platia pre vysielanie AFSK aj pre príjem. Menia sa aj v stĺpci RTTY (nižšie, «Príjem»). Hamlib tón mark transceivera neposkytuje: pri FSK sem zapíšte rovnakú hodnotu, aká je v menu transceivera.

**FSK na DTR/RTS a zdieľaný port.** Port FSK je ten zvolený v **Porta FSK** (Port FSK); ak je prázdny, port PTT na linke, inak port CW na DTR/RTS (napr. rozhranie na COM2), inak port CAT. FSK, CW a PTT tak môžu byť na tom istom porte. Ak je zvolené FSK, ale linka alebo port nie sú k dispozícii, program **nevysiela** a oznámi to: s transceiverom v RTTY by zvuk AFSK dal len mark.

**Ritardo PTT → RTTY** (Oneskorenie PTT → RTTY; predvolene 150 ms): pred prvým znakom. V AFSK sa vysiela tón mark, v FSK zostáva PTT zapnuté na mark; prijímajúci sa zachytí a nestratí prvé písmená.

Odvysielaný text sa zobrazí načerveno v paneli **Testo ricevuto** (Prijatý text), na novom riadku, **tak, ako odchádza**: v FSK znak po znaku tak, ako ho posiela kľúčovač, v AFSK podľa časovania vysielania (oneskorenia PTT, tón mark, asi 165 ms na znak pri 45,45 Bd). Po **Esc** sa ozvena zastaví tam, kde sa zastavilo vysielanie. V súbore `decodifica_AAAAMMGG.txt` je označená `[TX]`.

### Voľný text RTTY

Pod prijatým textom, len v RTTY, je pole s 2–3 riadkami na písanie voľného textu, ako vysielacie okno MMTTY (na malých obrazovkách len jeden):

| Kláves | Čo robí |
|---|---|
| Enter alebo červené tlačidlo **TX** v poli | odvysiela napísaný text (s novým riadkom pred a po, ak je zapnuté príslušné políčko makier RTTY) a vyprázdni pole |
| Shift+Enter | nový riadok vnútri poľa, bez vysielania |
| Esc | vyprázdni pole |
| Ctrl+K, Alt+K | v RTTY presunú kurzor do poľa |

**Vysielať počas písania** (voliteľné, okno makier, časť RTTY): PTT sa zapne pri prvom znaku a písmená odchádzajú hneď, bez čakania na Enter. **Enter** (alebo **TX**) ukončí po poslednom, **Esc** zastaví všetko; po 20 sekundách bez písania sa vysielanie ukončí samo. Mazanie nevráti už odvysielané. V FSK, keď nepíšete, odchádzajú pokojové znaky, ktoré udržiavajú protistanicu zachytenú; v AFSK odchádza text po skupinách a v pauzách nie je žiadny tón.

### Príjem

V RTTY panel **Testo ricevuto** (Prijatý text) ukazuje vľavo text jadra IonoTTY od OK2ZAW a vpravo **stĺpec** so spektrom a **zvislým vodopádom**, **ladiacim krížom**, nastaveniami RTTY a ovládaním **ladenia transceivera** (pod krížom, alebo vedľa neho, keď je panel nízky). Stavový riadok je v záhlaví.

| Prvok | Čo robí |
|---|---|
| stavový riadok | shift, stred dvojice (s odchýlkou AFC), SNR, zachytené / hľadanie, invertované, potlačený tón |
| decoder: C (DeepRTTY) / A / B | ktorý dekodér sa zobrazuje; voľba zostáva medzi spusteniami (predvolene C) |
| AFC | dekodér sleduje stred dvojice v rozsahu ±60 Hz (vypnuté: ±20 Hz). Predvolene zapnuté |
| ATC | vyrovnáva oba tóny: selektívny únik (miznutie jedného tónu) nespôsobí stratu znakov. Predvolene zapnuté |
| { } | Repeat Match zapnutý alebo vypnutý. Predvolene zapnutý |
| mark / shift | tóny v Hz: zapíšu sa a potvrdia klávesom Enter, alebo sa menia šípkami hore/dole a kolieskom (±5 Hz). Dekodér, vodopád, kríž aj filter transceivera sa im prispôsobia |
| filter (napr. 250 Hz) | šírka načítaná z transceivera; kliknutie = úzky / široký |
| Altre… (Ďalšie…) | otvorí Impostazioni › Radio, keyer e audio (Nastavenia › Transceiver, kľúčovač a zvuk) |

AFC, ATC, { }, mark a shift platia hneď a zostávajú uložené.

**Ladiaci kríž.** Ako XY scope v MMTTY: mark kreslí vodorovnú elipsu (M), space zvislú (S). Pri správnom naladení sú obe elipsy rovné a tvoria kríž; keď sa nakláňajú a skracujú, signál je rozladený; keď jedna zmizne, shift je iný alebo daný tón chýba. Kríž používa nastavené tóny, nie tie, ktoré sleduje AFC, takže vidno, koľko ešte chýba do správneho naladenia.

**Ladenie transceivera.** Pre toho, kto používa transceiver na diaľku a nemá ladiaci gombík pred sebou: **−** a **+** preladia transceiver o 1 kHz, 100 Hz alebo 10 Hz (pri podržaní ladia ďalej), koliesko myši nad panelom o 10 Hz (so Shiftom o 100 Hz); riadok RIT posúva len príjem po 10 Hz a kliknutie na «RIT» ho vynuluje. **Centra** (vycentrovať) prelaďuje transceiver, kým zachytený signál RTTY nepadne na nastavené tóny. Vo všetkých druhoch prevádzky funguje koliesko aj na frekvencii hore: mení sa číslica pod myšou. Počas vysielania sa transceiver neprelaďuje. Ak je panel príliš malý, tlačidlá sa nezobrazia a zostáva koliesko na frekvencii.

### Tri dekodéry

| Dekodér | Čo to je |
|---|---|
| A | dekodér IonoTTY s filtrom tónov **raised cosine** (−6 dB = modulačná rýchlosť), ako 2Tone |
| B | dekodér IonoTTY s kĺzavým súčtom, ATC a bayesovským časovaním; lepšie znáša flutter a úniky |
| C | **DeepRTTY**, neurónová sieť od e04: zďaleka najlepší pri 45,45 Bd a 170 Hz |

Dekodér C pracuje len pri 45,45 Bd so shiftom 170 Hz. Ak nebeží (iný shift) alebo je jeden tón potlačený, pri zvolenom C sa zobrazí A. Ak je k dispozícii MASTER.SCP, dekodér C ho používa na opravu značiek. Na počítačoch bez AVX2 a s 1–2 procesormi pracuje dekodér C v odľahčenom režime (text s oneskorením asi 4 s).

Merania na skúšobnom stende (december 2026, chyby v znakoch): v bielom šume C nechybuje až do −6 dB a pri −9 dB chybuje v 2 %, zatiaľ čo A a B strácajú 4–14 % aj pri silnom signáli. Jediný prípad, keď A porazí C, je CW 60 Hz vedľa signálu. Raised cosine znižuje priemernú chybu A zo 16,1 na 15,4 %; pri B ju zhoršuje, preto je len pri A.

### Vodopád RTTY

Frekvencia vodorovne. Hore spektrum (10 dB na dielik), pod ním vodopád s najnovším riadkom hore. Oranžové čiary sú mark (plná) a space (čiarkovaná), s pásom ±0,8 Bd; zelené trojuholníky ukazujú, kde AFC skutočne sleduje signál (keď je zachytený a SNR je aspoň 6 dB). Pod myšou ukazujú dve čiarkované čiary, kam sa po kliknutí presunú mark a space, a frekvenciu v Hz. Vpravo dole: AFC, SNR, REV pri invertovanom signáli, šírka.

**Šírka.** So zvukovou kartou alebo zvukom cez LAN je okno **600 Hz okolo dvojice** (koliesko: 600, 500, 350 Hz): transceiver už signál odfiltroval, filtre RTTY sú úzke. Celé pásmo 0–3000 Hz bude potrebné s SDR, ktoré zatiaľ nie je zdrojom príjmu.

| Myš | Účinok |
|---|---|
| kliknutie do stredu medzi dve stopy | ladenie: mark a space sa posunú okolo bodu kliknutia |
| kliknutie na tón (mark alebo space) | **potlačí** ho (mute v štýle 2Tone), užitočné pri QRM na jednom tóne: dekóduje sa z druhého |
| nové kliknutie na potlačený tón alebo do stredu dvojice | tón sa obnoví: opäť z oboch |
| kliknutie pravým tlačidlom | tóny HAM: návrat k mark a shiftu z nastavení |
| koliesko | šírka (nahor = užšie) |
| Ctrl + koliesko | jas |
| Shift + koliesko | kontrast |

Šírka, jas a kontrast zostávajú uložené. Potlačený tón je zosivený s «✕» na popise; potlačenie platí pre dekodéry A a B.

### Repeat Match

Nápad z 2Tone (G3YYD). V pretekoch sa značky a súťažné kódy opakujú («IC8TEM IC8TEM», «599 123 123»). Keď sa slovo vráti, kópie sa skombinujú: pri A a B **bit po bite** (LLR bitov), pri C **znak po znaku** (istota siete). Skombinované slovo sa objaví **v { }**, svetlomodro, na konci zobrazeného slova, ak sa líši od slov prijatých tesne predtým. Platia slová s aspoň 3 znakmi, hľadané medzi poslednými 12.

### Klikateľný text, číslice a písmená

| Myš na texte | Účinok |
|---|---|
| kliknutie na slovo | do poľa značky |
| Ctrl + klik na značku | čaká: spraví sa po prebiehajúcom QSO (pozri nižšie) |
| Shift + kliknutie | celý súťažný kód riadku (pozri nižšie); ak v riadku nie je súťažný kód, slovo do poľa súťažného kódu |
| kliknutie na číslo, na 6-znakový lokátor alebo na slovo zložené len z písmen Q…P; s už napísanou značkou aj na skratku bez číslic (KR, MA) | celý súťažný kód riadku, ako Shift + kliknutie |
| ťahanie | vyberá; kliknutie použije výber |
| pravé tlačidlo na slove | písmená ↔ číslice (napr. «TOO» → «599», «QPQ» → «101»); znova — návrat k prijatej podobe |

Slová prevedené pravým tlačidlom sa zobrazujú naoranžovo.

**Vymazanie textu.** V CW **pravé tlačidlo** na Prijatom texte a v RTTY pravé tlačidlo mimo slov otvorí ponuku **Vymazať text**.

**Čakajúce značky.** Keď robíte jednu stanicu, **Ctrl + klik** na inú značku ju zaradí medzi čakajúce, do riadka nad voľným textom, vo farbách bandmapy. V RUN po zapísaní QSO prejde ďalšia sama do poľa; s Enter (ESM) sa namiesto F3 vyšle jediná správa: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. Klik na čakajúcu značku: hneď do poľa; pravé tlačidlo: odobrať. Už spravené stanice sa nezaradia; pri zmene módu alebo frekvencie o viac ako 1 kHz sa riadok vyprázdni.

**Súťažný kód celého riadku.** Kliknutie na súťažný kód vyplní všetky polia naraz, pričom opakované hodnoty vezme len raz: «599 123 123» → 599 a 123; «599 KR KR» → 599 a KR; «599 05 MA 05 MA» → 599, 05 a MA. Značky, TU, DE, BK a ďalšie služobné slová sa preskočia. Ak sa opakovania nezhodujú («599 123 128»), do poľa ide najpravdepodobnejšia hodnota (tá zo zoznamu, potom najčastejšie opakovaná, potom najbližšia k poradovému číslu už prijatému od tej istej stanice) a pod poľami sa zobrazí **«scambio incerto: Nr 123/128 — controlla»** (neistý súťažný kód – skontrolujte), kým polia nezmeníte. Platí vo všetkých RTTY pretekoch a v ostatných digitálnych druhoch prevádzky.

**Stratené číslice (stratený FIGS).** V RTTY môže číslo doraziť ako písmená: desať písmen hornej rady (Q W E R T Y U I O P) sú číslice 1…0. Hodnota poslaná do číselného poľa (RST, poradové číslo, zóna…) sa prevedie sama, ale len ak je výsledok pre dané pole vierohodný (RST 5x9, zóna CQ 1–40…). V písmenových poliach a v značke sa nič nemení. Hodnota ide do prvého prázdneho poľa súťažného kódu (alebo s 599/59), RST sa preskočí.

### QTC vo WAE v RTTY

Pri otvorenej relácii QTC (Ctrl+Z) v príjme riadky prijatého textu samy vypĺňajú tabuľku, či už s medzerami (`0000 IC8TEM 999`), s pomlčkami (`0000-IC8TEM-999`) alebo s lomkami; hlavička `QTC 43/8` vyplní sériu.

Riadky vyhľadáva malá **neurónová sieť**, ktorá beží v PC bez internetu: rozpozná čas, značku a číslo, aj keď je niektorý znak poškodený alebo je okolo iný text. Riadky, ktorými si je istá, sa sfarbia nazeleno, ostatné **nažlto**: pozrite si text a potom potvrďte tlačidlom **OK**, alebo požiadajte o **AGN**. Ak ten istý riadok príde dvakrát rozdielne, zostane žltý, kým sa dve kópie nezhodnú.

> ⚠ Upozornenie: Pri mnohých chybách príjmu môže byť chybný aj zelený riadok: znak zamenený za iný možný (DL5JS → DL6JS) sa z textu nedá spoznať. V prípade pochybností požiadajte o AGN. Sieť je natrénovaná na texte RTTY vytvorenom počítačom, nie na nahrávkach z éteru.

## 9. SSB, hlasové správy a QTC

### Hlasové správy ako vo WavPTT

V SSB, FM a AM prehrávajú klávesy F1–F12 každý jeden súbor WAV, so zapnutým PTT. Kláves stlačený počas vysielania ide **do frontu**: 50 ms pauza a PTT zostáva zapnuté. **Esc** preruší a vyprázdni front.

V **Impostazioni › Macro e messaggi vocali…** (Nastavenia › Makrá a hlasové správy…), sekcia Fonia (Fónia):

| Pole | Čo robí |
|---|---|
| Volume (hlasitosť) | logaritmická: 0 = ticho, 1 ≈ súbor bez zmeny (predvolené), 50 ≈ ×32, 100 = ×1000; špičky nad maximum sa obmedzia |
| Filtro (filter) | žiadny, 300–2700 Hz (predvolené), 500–2400 Hz, 500–2100 Hz: pásmová priepusť Butterworth 4. rádu, za kompresorom |
| Compressore (kompresor) | Spento (vypnutý), 3 (predvolené) … 13 dB: 2:1, najsilnejšie špičky klesnú o toľko dB, potom rovnaký počet dB zosilnenia |
| Ritardo PTT → voce (ms) (oneskorenie PTT → hlas, ms) | čakanie medzi zapnutím PTT a začiatkom správy, 0–300 (predvolene 100) |

Pre každý kláves riadok **SSB F1…F12**:

| Prvok | Čo robí |
|---|---|
| Etichetta (popis) | text na tlačidle |
| Testo (text) | pripomienka, čo správa hovorí |
| File WAV (súbor WAV) | súbor; tlačidlom **…** ho vyberiete a skopíruje sa do priečinka `WAV` profilu |
| ▶ | skúšobné počúvanie na predvolenej zvukovej karte, bez PTT, so zvolenou hlasitosťou, filtrom a kompresorom |
| ■ | zastaví počúvanie |
| composta (skladaný) | po súbore značka vyslovená písmeno po písmene |
| zapíše | tlačidlo tiež zapíše spojenie, ako `{LOG}`; platí aj bez súboru WAV, ak pozdrav hovoríte hlasom |

**Skladaný hlas.** Do priečinka `voce` profilu (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**, Nastavenia › Makrá a hlasové správy… › Skladaný hlas › Otvoriť priečinok) vložte jednu nahrávku pre každé písmeno a číslicu: `a.wav` … `z.wav`, `0.wav` … `9.wav` a `stroke.wav` pre lomku «/». Správa označená «composta» vysloví značku z poľa pomocou týchto nahrávok.

> ℹ Poznámka: V Linuxe a macOS rozlišujú názvy súborov veľké a malé písmená: používajte malé (`a.wav`).

**TCI.** S **Audio e PTT via TCI** (Zvuk a PTT cez TCI, kapitola 10) idú správy do transceivera SunSDR/ExpertSDR cez TCI, vrátane PTT, namiesto zo zvukovej karty.

Tlačidlo F počas vysielania zobrazuje vpravo dole `▶ Fn etichetta`. Ak súbor chýba, program to oznámi.

### Záznamník spojení

V **Nastavenia › Transceiver, kľúčovač a zvuk… › Zvuk** ukladá **Záznamník spojení** kúsok zvuku pre každé spojenie: predvolene od 10 sekúnd pred do 15 sekúnd po zápise do denníka. Kým ho nezapnete, je vypnutý. Zvuk berie zo vstupu zvoleného v tej istej časti, pri sieťových transceiveroch zo siete.

Súbory WAV sú v priečinku vedľa denníka, asi 0,4 MB na spojenie. Nad najväčší priestor (predvolene 2 GB na denník) sa mažú najstaršie. Prehratie: pravé tlačidlo na spojení v denníku, **▶ Prehrať toto spojenie**. Prehráva sa do slúchadiel PC, nikdy do transceivera, a zastaví sa, keď vysielate.

### Potlačenie šumu pri príjme (RNNoise)

> **DÔLEŽITÉ – počúva sa z PC, nie z rádia.** Vyčistený zvuk ide **len do slúchadiel alebo reproduktorov pripojených k PC** (výstup zvolený v **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Nastavenia › Transceiver, kľúčovač a zvuk › Zvuk › Výstup na počúvanie)). Reproduktor a konektor slúchadiel **rádia** naďalej dávajú pôvodný zvuk so všetkým šumom: program ho nemôže zmeniť. Stlmte hlasitosť rádia (alebo prepojte slúchadlá do PC), inak budete počuť oba zvuky naraz, posunuté o niekoľko desiatok milisekúnd. Pri prvom zapnutí to program pripomenie upozornením.

V SSB, AM a FM môže program čistiť prijímaný zvuk pomocou **RNNoise**, malej neurónovej siete na odstránenie šumu z hlasu (Xiph.Org, licencia BSD). Je to skúšobná funkcia, **predvolene vypnutá**.

Cesta signálu: zvuk z rádia (rovnaký **Ingresso (dalla radio)** (vstup z rádia) ako pre dekodéry, alebo sieťový zvuk rádia cez **Audio dalla rete** (zvuk zo siete)) → 48 kHz → RNNoise po úsekoch 10 ms → zmiešanie s pôvodným → **Uscita per l'ascolto** (výstup na počúvanie) PC.

| Políčko (Impostazioni › Radio, keyer e audio › Audio) | Predvolene | Čo robí |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (potlačenie šumu v SSB, neurónová sieť RNNoise) | vypnuté | zapne vyčistené počúvanie v slúchadlách PC |
| Uscita per l'ascolto (cuffie del PC) (výstup na počúvanie, slúchadlá PC) | predvolený | zvuková karta alebo slúchadlá PC; **nie** zvuková karta pripojená k rádiu (tá slúži na vysielanie) |
| Miscela (% di audio ripulito) (zmes, % vyčisteného zvuku) | 70 | 100 = len vyčistený zvuk; 70 = 70 % vyčisteného a 30 % pôvodného; 0 = len pôvodný |
| Riserva audio (ms) (zvuková rezerva (ms)) | 30 | rezerva medzi vstupom a výstupom: vyššia = menej výpadkov, ale väčšie oneskorenie (so sieťovým zvukom rádia aspoň 60) |

**Ctrl+Shift+N** (alebo kliknutie na `NR` v dolnom paneli, alebo **Visualizza › Riduzione del rumore in SSB** (Zobraziť › Potlačenie šumu v SSB)) ho zapne a vypne.

**Len vo fónii.** V CW, RTTY a v digitálnych druhoch prevádzky zvuk prechádza **bez zmeny**: sieť považuje stále tóny za šum a odstraňuje ich (v skúškach od 0 do −50 dB podľa úrovne, teda nepredvídateľne). Slúchadlá PC aj tak hrajú ďalej.

> ℹ Poznámka: Vstupná karta zostáva otvorená aj pre dekodéry CW a RTTY: Windows a macOS to vždy umožňujú; v Linuxe je potrebný PulseAudio alebo PipeWire (alebo zariadenie ALSA «default» s dsnoop), inak ju jeden z nich nedokáže otvoriť a program to oznámi.

**Čo očakávať** (merania so syntetickým hlasom filtrovaným 300–2700 Hz a šumom v rovnakom pásme):

| Signál/šum | Zmes 70 % | Zmes 100 % |
|---|---|---|
| 20 dB | šum medzi slovami −9 dB, hlas nezmenený | šum −16 dB, hlas nezmenený, niekoľko artefaktov |
| 10 dB | šum −10 dB, hlas −2 dB, zrozumiteľnosť nezmenená | šum −26 dB, hlas −2 dB, zrozumiteľnosť o niečo nižšia |
| 5 dB | šum −10 dB, hlas −4 dB | hlas −6 dB: strácajú sa časti slov |
| 0 dB | žiadna výhoda | odstráni aj hlas (−14 dB) |

V praxi: pri **silných a stredných** signáloch je počúvanie oveľa pokojnejšie (šum medzi slovami zmizne); pri signáloch **na hranici** znížte zmes alebo funkciu vypnite, pretože sieť môže odstrániť aj slabý hlas. Preto je predvolená zmes 70 %.

**Oneskorenie a CPU.** Približne 60–70 ms od vstupu po slúchadlá (10 ms karta, 20 ms sieť, rezerva, 10 ms výstup). RNNoise využíva asi 1–2 % jedného jadra (0,12 ms na každých 10 ms zvuku na Xeone 2,3 GHz) a menej ako 1 MB pamäte. V dolnom paneli `NR 1,2 %` ukazuje využitie CPU; po prejdení myšou sa zobrazí oneskorenie, špička, pravdepodobnosť hlasu a výpadky zvuku (aj v diagnostickom súbore pri chybe).

**Prečo model z roku 2018.** Najnovší model RNNoise (2025) odstraňuje SSB hlas, keď sú basy pod 250–300 Hz orezané, ako to robí každý SSB filter (−20 dB aj pri čistom hlase); model z roku 2018 (RNNoise 0.1.1) ho nechá nedotknutý. Podrobnosti v `native/rnnoise/README.md`.

### QTC (WAE)

V pretekoch WAE sa **relácia QTC** otvára klávesmi **Ctrl+Z**; kým je zatvorená, jej panel nevidno. Každé Ctrl+Z prejde do ďalšieho stavu: **príjem**, **vysielanie**, zatvorená. Smery, ktoré propozície nedovoľujú, sa preskočia: v CW a SSB má Európan len príjem, stanica mimo Európy len vysielanie. Pre myš sú vedľa polí dve tlačidlá **Ricevi QTC** (Prijímať QTC) a **Trasmetti QTC** (Vysielať QTC), len v pretekoch WAE; zapnuté je zelené, ďalší klik reláciu zatvorí.

Stanica, od ktorej prijímate alebo ktorej posielate, je tá v poli **Nominativo** (Značka) vľavo dole.

**Séria.** `QTC 43/8` znamená: séria číslo 43 s 8 QTC. Prvé číslo počíta série od 1 nahor a určuje ho ten, kto vysiela; s poradovými číslami spojení nemá nič spoločné. Pri vysielaní ho doplní program, pri príjme ho zapíšete vy (alebo sa prečíta z textu RTTY).

**Farby.** Každé políčko je červené, keď údaj chýba, žlté, keď nesedí alebo ho treba skontrolovať, a **zelené, keď je údaj hodnoverný**: čas medzi 0000 a 2359, pravdepodobná značka, číslo s 1 až 4 číslicami. Zelená znamená «zapísané možným spôsobom», nie «prijaté správne»: 5 prijatá ako 6 zostane zelená. Pri príjme zostane značka, ktorá nie je v MASTER.SCP ani v denníku, žltá; ak je správna, riadok sa aj tak uloží.

**Príjem**

| Tlačidlo | Čo robí |
|---|---|
| Pronto (Pripravený) | oznámi, že môžete prijímať (`QRV`) |
| Intest. AGN (Hlavička AGN) | znova si vyžiada hlavičku, teda sériu a počet QTC |
| AGN 1 … AGN 10 | znova si vyžiada daný riadok; keď príde, nahradí ten predchádzajúci |
| AGN mancanti (AGN chýbajúcich) | vyžiada si naraz všetky chýbajúce alebo žlté riadky; číslami vľavo zvolíte, ktoré |
| Tutto AGN (Všetko AGN) | znova si vyžiada celú sériu |
| Roger | potvrdí riadok; v CW a SSB sa odošle samo po stlačení Enter na čísle |
| OK | v RTTY: žltý riadok je v poriadku |
| Salva (Uložiť) | zapíše QTC do denníka |

V **CW** a **SSB** napíšte diktovaný riadok a na čísle stlačte **Enter**: odošle sa roger (v CW len `R`) a kurzor prejde na ďalší riadok. V SSB sa roger hovorí hlasom, alebo ho povie súbor WAV zvolený pravým tlačidlom myši na tlačidle. V **RTTY** sa riadky vypĺňajú samy z prijatého textu (pozri kapitolu RTTY).

**Vysielanie.** Po otvorení sú riadky už pripravené, s najstaršími ešte neodovzdanými spojeniami: najviac 10 na stanicu, nikdy spojenia so stanicou samotnou.

| Tlačidlo | Čo robí |
|---|---|
| Pronto? (Pripravený?) | opýta sa, či je protistanica pripravená (`QRV QTC?`, v RTTY `R U QRV BK`) |
| Manda intest. (Poslať hlavičku) | pošle alebo zopakuje hlavičku |
| Manda 1 … Manda 10 (Poslať 1 … 10) | pošle alebo zopakuje daný riadok; ✓ = už odoslané |
| Manda tutto (Poslať všetko) | len RTTY: hlavička, všetky riadky a žiadosť o potvrdenie |
| Manda scelte (Poslať vybrané) | zopakuje riadky vybrané číslami vľavo |
| Prepara dal log (Pripraviť z denníka) | zostaví sériu znova |
| Salva (Uložiť) | zapíše QTC do denníka |

V CW a SSB sa postupuje po jednom riadku: Enter pošle riadok a prejde na ďalší, vy čakáte na roger. V SSB čítate hlasom; ak máte súbory WAV s písmenami a číslicami, urobí to program.

V RTTY sa každé QTC vysiela **na vlastnom riadku**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Uloženie.** QTC sa do denníka zapíšu a skóre stúpne až po stlačení «Salva» (Uložiť): 1 bod za QTC pre obe stanice. Predtým sa skontroluje značka, séria, časy, čísla, duplicity a limit 10 na stanicu. Ak je riadkov menej, než bolo ohlásené, program upozorní; ďalším stlačením «Salva» si ponecháte tie prijaté. V Cabrillo sú ako riadky `QTC:`.

Texty pre roger, AGN, pripravenosť a ukončenie sa menia pravým tlačidlom myši na príslušnom tlačidle.

**QTC v denníku.** Každé QTC má v denníku vlastný riadok, zoradený podľa času a v inej farbe: v stĺpci Modo je «RQTC» (prijaté) alebo «SQTC» (odoslané) ako v N1MM, v Nominativo stanica, s ktorou ste si ho vymenili, v stĺpcoch výmeny séria, čas, značka a číslo, na konci «QTC ricevuto» (prijaté QTC) alebo «QTC mandato» (odoslané QTC). Dvojklikom alebo pravým tlačidlom ho opravíte, klávesom Delete zmažete; Ctrl+Shift+Z vráti zmenu späť.

**Okno QTC (Alt+Q).** Otvorí samostatné okno pre značku v poli, alebo ak je prázdne, pre posledné spojenie. Pre Európana sa otvorí v režime **Ricezione** (príjem): séria už má počet možných riadkov (napr. «/10», alebo «/3», ak ste už prijali 7) a kurzor na čísle série, ktoré udáva odosielateľ; riadky nad limit 10 QTC na stanicu sú vypnuté. V CW a SSB píšte diktované riadky (Enter na čísle = ďalší riadok); v RTTY klikajte na riadky prijatého textu alebo ich vložte do poľa «Riga» (riadok). **Ctrl+Enter** zapíše sériu. Mimo Európy (alebo keď zvolíte «Invio» – odosielanie) okno pripraví ďalšiu sériu z **frontu** ešte neodovzdaných spojení: najviac 10, nikdy spojenia samotnej stanice, v rámci QTC, ktoré s ňou zostávajú, s číslom série nasledujúcim po poslednom odoslanom; **Trasmetti serie** (odvysielať sériu) ju odošle (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (označiť ako odovzdané) ju zapíše a pripraví ďalšiu.

**Pripomienka.** Po spojení so stanicou, ktorá vám ešte môže dať QTC, sa zobrazí «QTC? 3 ancora possibili con W1AW» (ešte 3 možné s W1AW); **Shift+Alt+Q** odošle «QTC?» v CW alebo RTTY (vo fónii sa pýta hlasom). Pri písaní značky riadok pod poľami uvádza «QTC: 7 ricevuti, 3 ancora possibili» (7 prijatých, ešte 3 možné).

**Smer QTC.** CW a SSB: len od mimoeurópskych staníc k európskym. RTTY: propozície DARC (§12) hovoria «Only QTC traffic must be performed between different continents», teda medzi stanicami rôznych kontinentov; pre Európana je to to isté ako «len so zvyškom sveta». Európan si ich teda v RTTY môže vymieňať s celým svetom mimo Európy, ale propozície dovoľujú napríklad aj Japonsko–Spojené štáty: program sa riadi propozíciami.

**Váha násobičov.** Vo WAE má nová krajina hodnotu ×4 na 80 m, ×3 na 40 m a ×2 na 20, 15 a 10 m: riadok pod poľami a band map to ukazujú («+4 molt.»). Pre Európanov sa W, VE, VK, ZL, ZS, JA, BY, PY a ázijské Rusko počítajú podľa volacích oblastí: prenosná K1ABC/6 platí za oblasť za lomkou (W6).

## 10. Transceiver, PTT, TUNE, sieťové transceivery, zosilňovače, rotátory

Všetko sa nastavuje v **Impostazioni › Radio, keyer e audio…** (Nastavenia › Transceiver, kľúčovač a zvuk…); po OK sa spojenie hneď znova nadviaže. Každé pole je opísané v kapitole 15.

### Pripojenie transceivera

| Pripojenie | Použitie |
|---|---|
| nessuna radio (žiadny transceiver) | frekvencia a druh prevádzky sa menia ručne |
| porta COM / USB (Hamlib) | Hamlib vnútri YA-CONTEST. S **Porta condivisa** (Zdieľaný port) YA-CONTEST otvorí port a Hamlib ide cez interný mostík: CAT, PTT, CW a FSK môžu byť na tom istom porte (napr. IC-7300) |
| Icom in rete LAN (Icom v sieti LAN) | protokol RS-BA1, ako wfview: YA-CONTEST sa prihlási cez UDP a Hamlib komunikuje CI-V cez lokálny mostík |
| Kenwood TS-890 / TS-990 in rete LAN (v sieti LAN) | KNS: YA-CONTEST sa prihlási a Hamlib komunikuje CAT cez lokálny mostík |
| rigctld esterno (externý rigctld) | démon Hamlib na zadanej adrese (predvolene 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (vzdialený server) | transceiver stanice cez server IP-TRX-CTRL vedľa transceivera: CAT, PTT, CW a zvuk šifrované v sieti (pozri «Vzdialená stanica s IP-TRX-CTRL») |

Zoznam transceiverov pochádza z načítanej knižnice Hamlib (inak z `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache hore, potom ostatné značky. Na hľadanie napíšte prvé písmená. Číslo v zátvorke je model Hamlib.

Ak transceiver neodpovedá, program to sám skúša znova. Načítaná frekvencia sa zobrazí v páse; druh prevádzky transceivera mení druh prevádzky programu (v pretekoch len FT8/FT4, alebo s aktívnym WSJT-X, platí DATA/USB ako FT8/FT4). Program si pamätá poslednú frekvenciu na každom pásme a druhu prevádzky.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (až ±9900 Hz), zobrazený v stave transceivera.

**Samostatný filter pre každý druh prevádzky.** Keď sa zmení druh prevádzky, z programu alebo na transceiveri, YA-CONTEST pošle transceiveru šírku filtra pre tento druh prevádzky: predvolene 600 Hz pre CW, 250 Hz pre RTTY, 2400 Hz pre SSB. **Ctrl+Shift+F** (alebo kliknutie na «Filtro … Hz» (Filter … Hz) v spodnej lište) prepína medzi úzkym a širokým filtrom; ak filter zmeníte na transceiveri, vaša voľba platí až do zmeny druhu prevádzky. Každý transceiver má svoje šírky: ak zvolí užšiu, než aká bola požadovaná, program skúsi nasledujúcu. Počas vysielania sa filter nemení; v AM a FM zostáva filter transceivera. Funguje s Hamlib (kábel aj sieť), rigctld a IP-TRX-CTRL, ak to transceiver umožňuje.

**Filter RTTY a tóny.** Pri FSK (transceiver v režime RTTY) si filter vycentruje sám transceiver na svoj mark. Pri AFSK je transceiver v dátovom režime LSB a jeho filter má stred na 1500 Hz: s mark 2125 by filter 250 Hz tóny odrezal, preto program požiada o šírku, do ktorej sa zmestia (1700 Hz). Ak chcete mať pri AFSK naozaj 250 Hz, použite mark **1415** so shiftom 170: tóny padnú do stredu filtra.

### Sieťové transceivery so zvukom cez LAN

Pri sieťových Icomoch a Kenwoodoch zadajte IP adresu, port (0 = štandardný: Icom 50001, Kenwood 60000), používateľa a heslo transceivera. S **Audio dalla rete** (Zvuk zo siete) ide príjem (CW, RTTY, vodopád) a vysielanie AFSK, hlasových správ a TUNE cez LAN, bez zvukovej karty. Icom: zvukový tok transceivera (port 50003). Kenwood: VoIP KNS (port UDP 60001; v ponuke transceivera musí byť zdroj modulácie nastavený na LAN).

> ⚠ Upozornenie: Zvuk cez sieť treba ešte vyskúšať: formáty sú prevzaté z wfview a open890. Ak je ku Kenwoodu pripojený iný program (ARCP-890), transceiver pripojenie odmietne.

**Ako v IP-TRX-CTRL.** Priame pripojenie k sieťovým transceiverom používa niekoľko riešení z IP-TRX-CTRL (od IC8TEM):
- Icom: v žiadosti o toky ide vždy úplný identifikátor transceivera (16 bajtov), ako v IP-TRX-CTRL a MSHV-IC8TEM: potrebuje to IC-7300MK2;
- Icom: zvuk sa nikdy nežiada pri 24 kHz (transceivery túto kombináciu prijmú, ale potom zvuk neposielajú): používa sa 16 alebo 48 kHz;
- Icom: **spektroskop transceivera** (príkaz CI-V 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) prichádza sieťovým tokom CI-V a stáva sa panadapterom: v **Impostazioni › Radio › Panadapter › Sorgente** (Nastavenia › Transceiver › Panadapter › Zdroj) zvoľte «Spettro della radio» (Spektrum transceivera). Riadky spektroskopu sa k Hamlibu nedostanú. Ak ich transceiver prestane posielať (zmeny v nastaveniach spektroskopu), program ich po 5 sekundách znova zapne;
- Kenwood TS-890S: zvuk do transceivera ide zoslabený (0,09, meranie z open890rc prevzaté do IP-TRX-CTRL), pretože transceiver dosiahne plnú výchylku oveľa skôr ako plné PCM. Prvýkrát skontrolujte ALC.

### Vzdialená stanica s IP-TRX-CTRL

S **IP-TRX-CTRL** (program od IC8TEM) robí PC vedľa transceivera **server**: ovláda transceiver (Hamlib, sieťový Icom alebo Kenwood, TCI) a posiela jeho zvuk. S pripojením **IP-TRX-CTRL (server remoto)** (vzdialený server) YA-CONTEST nahradí grafického klienta IP-TRX-CTRL: hovorí priamo jeho protokolom, takže **netreba virtuálne sériové porty** ani programy medzi nimi. Logger je na PC operátora, transceiver doma alebo v klube.

**Čo prechádza.**
- **CAT**: frekvencia, druh prevádzky, split (VFO B). Frekvencia vzdialeného transceivera je bežná frekvencia programu: band map, denník, cluster, RadioInfo UDP pre dekodéry pásiem sledujú vzdialený transceiver.
- **PTT**: z programu (makrá, hlasové správy, TUNE, ručné PTT); YA-CONTEST ho obnovuje každých 250 ms a server ho sám zruší po 1 sekunde bez obnovenia (spojenie spadlo počas vysielania). Spôsob PTT na PC (DTR/RTS, VOX) tu neplatí: PTT ide vždy cez server.
- **CW**: makrá a napísaný text idú ako text, s rýchlosťou z YA-CONTEST. Server ho vysiela spôsobom, ktorý je zvolený tam (kľúčovač transceivera cez CAT alebo kľúčovanie na DTR/RTS): YA-CONTEST to vedieť nemusí. V dolnej lište (tip pri «Remoto…») a v nastaveniach vidno, ako server pracuje, napríklad «PTT CAT · CW via CAT».
- **Zvuk v slúchadlách**: príjem prichádza komprimovaný (Opus, 16 kbit/s, 8 kHz) a ide do dekodérov CW a RTTY, do vodopádu a do **slúchadiel pripojených k PC** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC — Nastavenia › Transceiver › IP-TRX-CTRL › Slúchadlá PC). So zapnutým potlačením šumu (Ctrl+Shift+N) ide v SSB, AM a FM cez RNNoise.
- **Mikrofón a správy**: v SSB, AM a FM ide počas PTT mikrofón PC do transceivera; hlasové správy (WAV), AFSK a TUNE idú cez sieťový zvuk a majú prednosť pred mikrofónom.
- **Panadapter** (širokopásmový tok, voliteľný): spektrum transceivera, ak ho server poskytuje (na serveri: Impostazioni › Panadapter). Zdroj panadaptera: «Spettro della radio» (Spektrum transceivera).

> ⚠ Dôležité: Zvuk vzdialeného transceivera počuť len zo slúchadiel alebo reproduktorov **pripojených k PC**. Transceiver je ďaleko: jeho konektor slúchadiel a jeho reproduktor sú na stanici.

**Ovládanie vzdialeného transceivera.** V paneli pod pásom transceivera sú, kým je server pripojený:
- **ATU**: anténny tuner transceivera, zapnutý alebo vyradený (server 0.6.3 alebo novší; neaktívne, ak ho transceiver nehlási);
- **FIL**: šírka filtra, ktorú transceiver naozaj má; kliknutím ju zmeníte;
- **Odblokovať SWR**: objaví sa, keď server zastavil vysielanie pre vysoké SWR. Skontrolujte anténu, potom odblokujte.

Ak je anténny tuner k dispozícii, tlačidlo **TUNE** spustí ladenie vzdialeného transceivera. So serverom **0.6.3** môže ladenie na niekoľko minút zablokovať vysielanie: aktualizujte server na 0.6.4. Rotátory vzdialenej stanice sú v časti «Rotátory» (server 0.6.5 alebo novší).

**Žiadne QSY počas vysielania.** Kým sa vysiela (PTT programu alebo transceiver vo vysielaní podľa servera), frekvencia, druh prevádzky a split sa nemenia: program to oznámi upozornením. Odmietne to aj server (voľba IP-TRX-CTRL «žiadne zmeny frekvencie počas vysielania»).

**Príprava servera (raz).**
1. Na PC transceivera nainštalujte IP-TRX-CTRL (verzia 0.3.6 alebo novšia; vyskúšaná 0.5.4) a nastavte ho ako **server** s transceiverom a zvukom.
2. V **Impostazioni › PORTE APERTE SUL ROUTER** (Nastavenia › Porty otvorené na routeri) zvoľte dva pevné porty, **Controllo** (Ovládanie, TCP) a **Audio** (Zvuk, TCP a UDP), a stlačte **Usa queste porte** (Použiť tieto porty). Bez pevných portov si server pri každom spustení zvolí nové a YA-CONTEST by ich nepoznal.
3. Zvonka: presmerujte oba porty na routeri stanice na PC servera (alebo použite VPN). V lokálnej sieti netreba nič.

**Pripojenie YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Nastavenia › Transceiver, kľúčovač a zvuk › Pripojenie): «IP-TRX-CTRL (server remoto)».
2. Karta **IP-TRX-CTRL**: adresa servera (IP, meno alebo adresa VPN), riadiaci port a zvukový port.
3. **Abbinamento** (Párovanie), iba raz: na serveri otvorte «Abbina un nuovo client» (Spárovať nového klienta) a do YA-CONTEST napíšte **10-miestne číslo** (platí 10 minút), potom **Abbina** (Spárovať). Prípadne **pevný 12-miestny kód** servera, ak je zapnutý (klienti spárovaní takto zvyčajne začínajú v režime **len počúvanie**: povoľujú sa na serveri). Porovnajte zobrazený odtlačok (napr. «BA7E 5C3B AB82 5F24») s odtlačkom servera, potom **OK**.
4. Zvoľte slúchadlá a mikrofón PC a **Flusso a banda larga** (Širokopásmový tok).

Automatické vyhľadanie servera cez brokery MQTT, cyklus portov a UPnP grafického klienta IP-TRX-CTRL v YA-CONTEST nie sú: adresa a porty sa píšu ručne.

**Flusso a banda larga: Automatico / Sempre / Mai.** (Širokopásmový tok: Automaticky / Vždy / Nikdy) Príkazy a zvuk v slúchadlách prechádzajú vždy; panadapter (a o niečo lepší zvuk do transceivera, Opus 24 namiesto 16 kbit/s) len vtedy, ak linka vládze.
- **Automatico** (Automaticky, odporúčané): každé 2 sekundy program meria oneskorenie (ping), jitter a stratovosť zvuku a koľko z očakávaného zvuku prichádza. Ak pri dvoch meraniach po sebe strata prekročí 3 %, jitter 40 ms, oneskorenie 400 ms alebo príde menej ako 85 % zvuku, široké pásmo sa **pozastaví**: zostanú len príkazy a zvuk v slúchadlách. Vráti sa po 10 sekundách dobrej linky (strata pod 1 %, jitter pod 20 ms, oneskorenie pod 250 ms); každé nové pozastavenie zdvojnásobí čakanie (až do 2 minút), aby panadapter neblikal. Sú to rovnaké prahy ako v IP-TRX-CTRL 0.6.0.
- **Sempre** (Vždy): panadapter ide aj pri zlej linke (môže brať pásmo zvuku).
- **Mai** (Nikdy): len príkazy a zvuk v slúchadlách (pomalé mobilné linky, platené za dáta).

V **dolnej lište** sa zobrazí «Remoto: banda larga» (široké pásmo) alebo «Remoto: solo comandi e audio» (len príkazy a zvuk, zvýraznené), s meraniami v tipe; v panadapteri, kým nepríde spektrum, dôvod («banda larga sospesa, collegamento instabile»: široké pásmo pozastavené, nestabilné spojenie).

**Ďalší klienti.** Server IP-TRX-CTRL nechá vysielať naraz len jedného operátora. Ak už niekto je pripojený, YA-CONTEST dostane «server occupato» (server obsadený) a sám to skúša znova každých 30 sekúnd, alebo prejde do režimu **len počúvanie** (zvuk a transceiver, bez vysielania). Ak na transceiveri vysiela miestny operátor, server zablokuje vzdialené vysielanie na niekoľko minút a oznámi to.

**Bezpečnosť.**
- Všetka prevádzka (príkazy, zvuk, spektrum) je šifrovaná **AES-256-GCM**; každá relácia má nové kľúče (výmena ECDH P-256 overená kľúčom párovania: kto by kľúč ukradol, nemohol by dešifrovať skôr zaznamenané relácie).
- **Kľúč párovania** je v nastaveniach YA-CONTEST (impostazioni.json), rovnako ako heslá transceiverov a služieb: ten súbor nikomu nedávajte. Odobratie prístupu: na serveri «togli l'accesso» (odobrať prístup) danému klientovi, v YA-CONTEST «Dimentica» (Zabudnúť).
- Čísla a kľúče sa nikdy nedostanú do záznamov: v `diagnosi/remoto.log` sú len stavy a merania linky.
- **Pevný kód** servera je pohodlný, ale menej bezpečný ako dočasné číslo: dávajte ho len dôveryhodným ľuďom. Server po príliš mnohých chybných kódoch pozastaví párovanie.
- Porty servera otvorené do internetu prijímajú len spárovaných klientov; s VPN ich netreba otvárať.
- O CW a PTT rozhoduje vždy server: maximálny čas vysielania, ochrana PSV (vysielanie zablokované pri vysokom PSV, odblokovanie na serveri), prednosť miestneho operátora.

### SDRplay pri príjme CW a diversity

Rovnako ako v NBMODES-IC8TEM môže prijímač SDRplay (RSP1A, RSPdx, RSPduo…) doplniť transceiver pri príjme CW. Je potrebné API SDRplay, ktoré sa inštaluje z webu SDRplay: nie je súčasťou YA-CONTEST. Zapína sa v **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Nastavenia › Transceiver, kľúčovač a zvuk… › SDRplay pri príjme CW), so zapnutým dekodérom CW.

- SDR sleduje frekvenciu transceivera samo. Jeho stred leží 25 kHz vedľa signálu, aby ho rušenie v strede nezakrylo.
- **LO lock** (predvolene zapnuté, ako tlačidlo LO LOCK v SDRuno): stred (LO) SDR zostáva na mieste a posúva sa len kanál; znova sa vystredí len vtedy, keď frekvencia opustí prijímané pásmo. Vypnuté: vystredí sa aj vtedy, keď sa signál priblíži k stredu.
- Z IQ sa získa kanál CW, s filtrom rovnako širokým ako pri transceiveri a na rovnakom tóne (pitch).
- **Diversity** zapnutá: transceiver a SDR pracujú spolu. Program priebežne meria oneskorenie medzi nimi (zvuková karta proti USB) a vyrovnáva ho; každých 10 ms dekodér počúva prijímač s lepším signálom a prepne za menej ako pätinu sekundy, keď jeden z nich zasiahne únik. V riadku CW vidno, ktorý prijíma, odstup signálu od šumu pri oboch a oneskorenie.
- Diversity vypnutá: dekodér počúva len SDR.

> ℹ Poznámka: Diversity pracuje so zvukom transceivera zo zvukovej karty. Pri sieťových transceiveroch (zvuk cez LAN) sa dá použiť samotné SDR.

**TCI a ExtIO.** Zdroje I/Q pre panadapter a skimmery sú štyri: SDRplay, IC-7610 (pozri nižšie), TCI a ExtIO. Volia sa v **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Nastavenia › Transceiver, kľúčovač a zvuk… › Panadapter › Zdroj I/Q).

- **TCI (SunSDR a kompatibilné)**: I/Q prichádza z ExpertSDR cez sieť, bez ďalších programov. Povoľte TCI v ExpertSDR, skontrolujte **Indirizzo TCI** (Adresa TCI) a potom zvoľte **TCI: ricevitore** (TCI: prijímač; 0 = prvý) a **TCI: larghezza dell'I/Q** (TCI: šírka I/Q; 48, 96, 192 alebo 384 kHz). Stred spektra je ten z ExpertSDR; YA-CONTEST ho posunie, len keď sa frekvencia transceivera dostane mimo prijímaného pásma. Ak spojenie vypadne, program sa sám pokúsi pripojiť znova.
- **ExtIO (DLL pre Winrad/HDSDR, len Windows)**: do **ExtIO: DLL del ricevitore** (ExtIO: DLL prijímača) zadajte cestu ku knižnici DLL od výrobcu, 32-bitovej alebo 64-bitovej. DLL nie je súčasťou YA-CONTEST a beží v samostatnom programe: ak sa zasekne, denník funguje ďalej. **ExtIO: finestra della DLL** (ExtIO: okno DLL) zobrazí jej ovládanie (zisk, anténa, vzorkovacia frekvencia); jej nastavenia sa zapamätajú na ďalší raz.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Zobraziť › Panadapter (SDRplay / IC-7610)…) otvorí samostatné okno (dá sa presunúť na inú obrazovku) so spektrom (hore) a vodopádom (dole) celého pásma prijímaného SDR (predvolene 192 kHz), aj mimo CW: ak SDR ešte nebeží, zapne sa kvôli panadapteru. Okno sa otvorí, len keď si to zvolíte: ak zvolený zdroj chýba, použije spektrum transceivera, a ak nie je ani to, jeho zvuk.

- stupnica hore je v skutočnej frekvencii, aj s transvertormi (transceivera alebo SDR);
- **oranžová čiara** je frekvencia transceivera; pod myšou ukazuje prerušovaná čiara frekvenciu daného bodu;
- **klik** na signál: transceiver prejde na tú frekvenciu (s transvertorom transceivera na správnu medzifrekvenciu);
- **zoom**: ponuka šírky (**všetko**, 100, 50, 20, 10, 5 alebo **3 kHz**) zúži spektrum okolo frekvencie transceivera; aj tlačidlami **+ / −** alebo **Ctrl + koliesko**. Pod približne 30 kHz sa s SDR alebo s I/Q z IC-7610 spektrum prepočíta jemnejšie a dve stanice CW vzdialené 50 Hz vidno oddelene; pri spektre, ktoré už hotové dodáva transceiver, sa zväčší len obrázok. Pohľad sleduje transceiver a zvolená šírka zostáva;
- **koliesko myši**: dynamika stupnice (20 až 100 dB); **Shift + koliesko myši**: základná úroveň;
- so zapnutým **LO lock** okno stojí, kým sa transceiver pohybuje vnútri prijímaného pásma; posunie sa, až keď frekvencia opustí okraje.

**Split z panadaptera.** **Pravé tlačidlo** na bode spektra: transceiver vysiela na tomto kmitočte a prijíma tam, kde je (split s VFO B, cez Hamlib alebo rigctld). Kmitočet vysielania je **červená čiarkovaná čiara** (s «TX» a kmitočtom dole a v hornej lište). Vypnutie splitu: **pravé tlačidlo na červenej čiare** alebo tlačidlo **Split off**. Ak je vysielanie v segmentoch majákov zablokované (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Nastavenia › Transceiver, kľúčovač a zvuk… › Transvertor › Majáky)), split v týchto segmentoch sa odmietne s upozornením; pri splite blokovanie majákov kontroluje kmitočet vysielania, nie príjmu. Počas vysielania žiadny split.

**Spoty v spektre.** Spoty z clustera sa zobrazia nad spektrom na svojom kmitočte, ako v band map: značka farebne podľa stavu (násobič, duplicitná prečiarknutá, nová), popisy rozložené do viacerých riadkov, aby sa neprekrývali (tie, ktoré nenájdu miesto, zostanú čiarkou na kmitočte). **Klik na značku** = QSY, značka do poľa a S&P, ako v band map; myš nad popisom ukáže, kto spot poslal, a komentár. Pole **Spot** v lište ich skryje.

**Preteky VKV: chat ON4KST a cluster.** S otvoreným modulom **YA-CONTEST-VHF** pripojeným k chatu ON4KST prídu správy obsahujúce kmitočet v pásme pretekov («QRV 144.300», «cq 144,050 cw», «144300», aj skratka «.370», platná v aktuálnom pásme) do panadaptera: stanica sa v spektre objaví s **fialovým** popisom a rámčekom. V pretekoch VKV (pásma od 50 MHz vyššie) je vpravo **stĺpec** so správami ON4KST s kmitočtom (označené KST) a spotmi clustera z pásma, najnovšie hore; klik na riadok = QSY a značka do poľa. Pole **Elenco** (Zoznam) ho zobrazí alebo skryje. Ak nechcete, aby text z chatu presúval stanice, v nastaveniach modulu VHF vypnite **Rozpoznávať kmitočty ohlásené v správach**.

**Rýchlosť, priemerovanie a farby.** V lište panadaptera a v **Impostazioni › Radio, keyer e audio… › Panadapter** (Nastavenia › Transceiver, kľúčovač a zvuk… › Panadapter):

- **righe/s** (riadky/s): rýchlosť vodopádu (2 až 40 riadkov za sekundu);
- **media** (priemer): priemerovanie spektra cez zhruba N riadkov (1 = žiadne): pokojnejšia čiara lepšie ukáže slabé signály;
- **colori** (farby) vodopádu: **blu notte** (nočná modrá) (predvolené) a **NBMODES default**, rovnaké ako v NBMODES-IC8TEM, potom klasická, oheň, sivé, fosfor, dúha; čiara spektra je zelená ako v NBMODES-IC8TEM.
- **scala fissa** (pevná stupnica) (sama sa neprispôsobuje): **základná úroveň** (dB) je najtmavšia farba vodopádu a dno spektra, **dynamika** (dB) vedie od základnej úrovne k najsvetlejšej farbe. **base − / base +** (alebo **Shift + koliesko myši**) posúvajú základnú úroveň, **koliesko myši** mení dynamiku; **base = rumore** (základ = šum) raz nastaví základnú úroveň tesne pod aktuálny šum, potom zostane pevná. Pole **Auto** (predvolene vypnuté) nechá základnú úroveň sledovať šum. Úroveň a dynamika zostávajú uložené.

Po otvorení sa vodopád plní zhora: dole je najnižšia farba palety, kým história nedôjde až dole. So zaškrtávacím políčkom **Vždy viditeľný** sa panadapter sám znova otvorí s programom, na tom istom mieste, a zostane nad hlavným oknom. **Zobraziť › Denník hore a spektrum dole** usporiada obe okná nad seba na celú obrazovku (treba obrazovku vysokú aspoň 1000 bodov).

**CW skimmer.** Na KV aj VKV, v pretekoch, v ktorých je CW, a so všetkými štyrmi zdrojmi I/Q, kým SDR prijíma (otvorený panadapter alebo príjem CW z SDR), YA-CONTEST sám dekóduje CW v celom prijímanom pásme: nájde úzke nosné nad šumom (najsilnejšie prvé, predvolene až 24 naraz), každú dekóduje klasickým dekodérom a získa z nich značky. **Stanica nemusí volať CQ:** hlásia sa aj značky prečítané uprostred spojenia, aj keď s anténou otočenou inam počujete len jednu zo staníc. Môžete tak anténu otočiť a skúsiť niektorú z nich urobiť. Kto volá, má **plný** kosoštvorec a nápis «CQ»; kto má práve spojenie, má **prázdny** kosoštvorec a «in QSO» (v spojení) (nie vždy je jasné, ktorá z dvoch staníc vysiela: «IK1ABC 599012» hovorí protistanica IK1ABC). Každá značka sa **overuje**: ak je známa (MASTER.SCP, databázy lokátorov, denník, band map, chat ON4KST), zapíše sa hneď; ak je neznáma, zapíše sa len vtedy, keď bola prečítaná dvakrát alebo volá CQ, a má «?», kým ju nepočuť znova po viac ako minúte. Chybné kópie už overenej stanice na tom istom kmitočte sa zahadzujú. Lokátor vyslaný hneď potom sa pridá vedľa (SKM JN45). Spoty skimmera majú pred značkou **svetlomodrý kosoštvorec** (plný alebo prázdny) a vpravo «SKM» s rýchlosťou; v panadapteri má popis čiarkovaný rámček a v bočnom stĺpci skratku SKM. Kmitočet je skutočný kmitočet nosnej (s transvertormi). Značky končiace na **/B** sú **majáky**, rovnako ako všetky dekódovania v segmentoch majákov (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): **jantárovo**, kurzívou, s nápisom «beacon»; nie sú nové ani násobiče, Ctrl+Hore/Dole ich preskočí a klik len naladí transceiver na počúvanie, bez značky v poli. Ak je vypnutý, **zapne sa sám**, keď sú v spektre vidieť CW signály (**CW skimmer sám** v nastaveniach); ak ho vypnete ručne, zostane vypnutý do ďalšieho spustenia. Pole **Skimmer CW** v lište panadaptera ho zapne alebo vypne (vedľa: otvorené kanály a nájdené značky); v **Impostazioni › Radio, keyer e audio… › Panadapter** (Nastavenia › Transceiver, kľúčovač a zvuk… › Panadapter) je aj počet **kanálov** a **minimálny SNR** (predvolene 10 dB, merané v kanáli so šírkou asi 100 Hz). Dekódovanie dobre zvláda signály zhruba od 6 dB nad šumom v 500 Hz; pod tým, alebo pri silnom QSB a nepravidelnom ručnom kľúčovaní, môže znaky stratiť alebo pomýliť: značka s «?» v band map je možno chybná (nie je v MASTER.SCP, ale podobná áno).

**Hlasy v SSB.** S otvoreným panadapterom, v pretekoch so SSB, program zo spektra rozpozná, kde niekto hovorí, bez počúvania hlasu, a na tom kmitočte dá do band map **SSB?**. Ak obsadená šírka dosiahne 1500 Hz, kmitočet sa priradí SSB: značka sa zmení na **SSB**, so šírkou vedľa, a v spektre je vidieť obsadený úsek. Klik (alebo Ctrl+↑/↓) tam naladí transceiver a do poľa nič nenapíše. Značka nehovorí, kto to je: zobrazí sa aj na kmitočte už urobenej stanice, lebo to môže byť iná. Zmizne 20 sekúnd po poslednom hlase a vráti sa, ak niekto znova prehovorí. Vypína sa cez **Filtre › Označovať hlasy videné na panadapteri (SSB?)**; sekundy sa menia v **Nastavenia › Sieť… › Band map**. Treba signály asi 6–10 dB nad šumom a spektrum široké aspoň 12 kHz; kmitočet je správny s presnosťou asi 100–200 Hz. Funguje aj z panadaptera modulu VHF.

**RTTY skimmer.** S tými istými štyrmi zdrojmi hľadá v pretekoch, v ktorých je RTTY, dvojice tónov s odstupom 170 Hz a dekóduje až 8 staníc naraz rýchlosťou 45,45 Bd. Značky idú do band map podľa rovnakých pravidiel ako pri CW skimmeri, s komentárom «RTTY». Frekvencia spotu je frekvencia **mark**: jedným kliknutím sa transceiver naladí na správne miesto pri FSK aj pri AFSK na LSB. Zapína a vypína sa samostatne políčkom **Skimmer RTTY** v lište panadaptera alebo v nastaveniach.

**Spektrum transceivera pri Kenwood a Yaesu.** So zdrojom «Spettro della radio» (Spektrum transceivera) zobrazuje panadapter spektroskop transceivera aj pri týchto modeloch. CAT funguje ďalej ako predtým.

- **Kenwood TS-890S a TS-990S cez sieť**: stačí pripojenie LAN. Je to najrýchlejšia cesta.
- **Kenwood TS-890S a TS-990S cez USB**: je potrebná porta condivisa (ponte interno) (zdieľaný port, interný mostík) a 115200 baudov, v transceiveri aj v nastaveniach. TS-890S posiela asi jeden riadok za sekundu: na sledovanie pásma to stačí, pre skimmer nie. Na transceiveri musí byť zobrazenie spektra zapnuté; na TS-890S vypnite EXPAND.
- **Yaesu FT-710**: spektrum ide po tom istom kábli USB, ale sú potrebné knižnice **D2XX** a **LibFT4222** od FTDI. Stiahnete ich z webu FTDI (nie sú súčasťou YA-CONTEST) a priečinok zapíšete do **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: knižnice FTDI). V transceiveri nastavte **SCU-LAN10** na ON (OPERATION SETTING › GENERAL), vypnite ho a znova zapnite, potom odpojte a znova pripojte kábel USB. Prichádza asi 11 riadkov za sekundu.
- **Yaesu FTDX10 a FTDX101**: po kábli USB spektrum nevychádza. Je potrebný adaptér do zadného konektora ACC, ako je ten z projektu Yaesu_ACC_Spectrum od MM5AGM. Jeho port zvoľte v **Yaesu: porta dell'adattatore** (Yaesu: port adaptéra): je iný ako port CAT. Prichádza 25 riadkov za sekundu; pri FTDX101 vidno prijímač Main.
- **Yaesu FTX-1 a FT-991**, **Kenwood TS-590**: spektrum do PC neposielajú. Sieťová jednotka SCU-LAN10 nie je podporovaná.

> ⚠ Upozornenie: tieto zdroje boli vyskúšané so simulovanými transceivermi a pri Yaesu so záznamami zo skutočných transceiverov, zatiaľ nie s pripojeným transceiverom. Skontrolujte, či sa signál so známou frekvenciou zobrazí na správnom mieste.

**CW skimmer zo spektroskopu (beta).** Pre transceivery, ktoré spektrum zobrazujú, ale nedajú ho počúvať, ako IC-7300. Bez SDR číta CW z riadkov spektroskopu: Icom so spektroskopom cez USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom cez sieť, IP-TRX-CTRL alebo vyššie uvedené transceivery Kenwood a Yaesu. Zvoľte zdroj «Spettro della radio» (Spektrum transceivera): skimmer sa zapne sám, keď je spektrum širšie ako 3 kHz, a vypína sa políčkom **Skimmer CW dallo scopio (beta)** (CW skimmer zo spektroskopu). Pri transceiveroch Icom cez USB je potrebný «Porta condivisa (ponte interno)» (zdieľaný port, interný mostík), 115200 baudov a v transceiveri **CI-V USB Port** nastavený na «Unlink from [REMOTE]». S DeepCW je najvyššia čitateľná rýchlosť približne jedno slovo za minútu na každý riadok za sekundu (pri 25 riadkoch asi 25 slov za minútu); s klasickým dekodérom, jediným vo Windows 7, asi polovica. Vedľa políčka vidno, koľko riadkov za sekundu prichádza a aká je najvyššia rýchlosť.

**SDR na IF výstupe transceivera.** Niektoré transceivery majú IF výstup pre SDR: Elecraft K3 na 8215 kHz. Ako zdroj zvoľte SDRplay alebo ExtIO, zaškrtnite **SDR sulla presa IF della radio** (SDR na IF výstupe transceivera) a napíšte kmitočet do poľa **IF della radio (kHz)** (IF transceivera, kHz). SDR ostáva na IF, aj keď robíte QSY: skutočné kmitočty vypočítava program. Kliknutie na spektrum preladí transceiver o správny rozdiel a spoty skimmerov majú skutočný vysielací kmitočet staníc.

- **Verso dello spettro sulla IF** (Smer spektra na IF): ak sa stanica ležiaca vyššie ako transceiver zobrazuje nižšie, zvoľte opačný smer;
- **Tara qui** (Kalibrovať tu): transceiver trochu posúva IF podľa módu a filtra. Presne nalaďte silnú stanicu (v SSB a RTTY nosnú, na nulový záznej) a stlačte **Tara qui** v lište panadaptera: program odmeria rozdiel a uloží ho pre tento mód. Korekcie sa dajú zapísať aj ručne v nastaveniach.

**IF 12 kHz pri Icom (beta).** IC-7300, IC-7300MK2, IC-705 a IC-9700 môžu posielať po USB kábli namiesto zvuku IF na 12 kHz. So zdrojom «IF 12 kHz di una Icom sul cavo USB» (IF 12 kHz z Icomu cez USB kábel) vidno a dekóduje sa asi 10 kHz okolo kmitočtu transceivera. Tento výstup je za filtrom, ktorý je v CW úzky: preto transceiver prijíma v **AM** a pri každej správe sa vráti do **CW**, potom opäť do AM. Správa preto odíde s malým oneskorením. CW sa počúva zo slúchadiel PC, nie z transceivera. Po opustení CW alebo zatvorení panadaptera sa transceiver vráti do pôvodného stavu.

**IF sa zapína a vypína s druhom prevádzky.** Pri prechode na CW program prečíta z rádia, či je výstup USB už na IF, a zmení ho len v prípade potreby. Pri opustení CW ho vráti na zvuk (AF) a overí, že to rádio urobilo. Po návrate do CW sa IF zapne sama. Ak sa program ukončil chybne a rádio zostalo v AM, pri ďalšom spustení ho vráti do CW a oznámi to. S voľbou **Icom IF 12 kHz: anche in RTTY (beta)** to všetko platí aj pre RTTY.

**Kto vás volá v splite.** Na KV, v RUN a so zapnutým splitom ukazuje stĺpec **Elenco** v panadaptéri, kto vás volá: značku, frekvenciu a silu. Najprv násobiče a nové stanice; už urobené sú sivé na konci. Kliknutím počúvate tam a značka ide do poľa; vysielanie zostáva na mieste. Skimmer musí byť zapnutý.

**Zvuk transceivera.** Zobrazuje len asi 3 kHz filtra. Je to náhradné riešenie, keď chýba všetko ostatné; pracuje tam audio skimmer (kapitola 7).

**Ak zvolený zdroj chýba alebo sa zastaví**, panadapter sám prejde na náhradné riešenie. Keď sa zdroj vráti, program to oznámi a panadapter zastaví: keď sa vám to hodí, stlačte v lište **Riapri con…** (Znova otvoriť s…).

> ⚠ Upozornenie: IF výstup a IF 12 kHz boli vyskúšané len so simulovanými signálmi a transceivermi. Pri prvom pokuse skontrolujte, či sa stanica so známym kmitočtom zobrazí na správnom mieste.

Po zatvorení okna sa SDR vypne, ak nie je potrebné pre CW.

### IC-7610: I/Q z portu USB 3 pre panadapter a skimmer

IC-7610 má vzadu konektor **USB 3**, ktorý posiela I/Q prijímača: 1,92 milióna vzoriek za sekundu, teda asi **±960 kHz** okolo frekvencie transceivera. YA-CONTEST ho môže použiť namiesto SDRplay ako zdroj pre **panadapter** a **skimmery CW a RTTY**: rovnaké spektrum, vodopád, štítky spotov, klik = QSY, pravé tlačidlo = split, zoom. Na KV vidno takmer celé pásmo; na VKV, s transceiverom na medzifrekvencii transvertora, stupnica ukazuje skutočné frekvencie (144 MHz, nie 28 MHz) vďaka transvertoru transceivera (**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio**, Nastavenia › Transceiver, kľúčovač a zvuk… › Transvertor › Na transceiveri). Skimmery s IC-7610 pracujú v rozsahu asi ±200 kHz okolo frekvencie transceivera (ich I/Q je znížené na 480 kS/s, aby nezaťažovalo PC). CW kanál v diversity zostáva len pre SDRplay.

**Čo treba.**

- **Ovládač D3XX od FTDI** (konektor USB 3 na IC-7610 je čip FTDI FT60x, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Inštaluje ho používateľ zo stránky FTDI (stránka «D3XX drivers»): vo Windows FTD3XX.dll, v Linuxe libftd3xx.so, v macOS libftd3xx.dylib. **Nie je súčasťou YA-CONTEST** a program ho načíta len vtedy, ak existuje; bez neho panadapter IC-7610 oznámi, že chýba, a zvyšok programu funguje ako vždy. Icom distribuuje ovládač aj vo svojom balíku I/Q pre HDSDR (treba overiť s nainštalovanou verziou).
- **Dobrý kábel USB 3** pripojený **priamo** k PC, bez rozbočovača. Ak zariadenie po chvíli zmizne, znova pripojte kábel alebo vypnite a zapnite transceiver.
- CAT transceivera pripojený ako vždy (USB 2, LAN alebo COM): stred spektra je frekvencia načítaná cez CAT.
- Žiadny iný program (HDSDR a podobné) nesmie mať súčasne otvorený port I/Q.

**Nastavenia** (**Impostazioni › Radio, keyer e audio… › Panadapter**):

- **Sorgente I/Q** (Zdroj I/Q): zvoľte **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: knižnica D3XX): prázdne = hľadať knižnicu v štandardných cestách; inak súbor (napr. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) alebo priečinok, ktorý ju obsahuje. Vedľa je napísané, či sa knižnica našla;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: posun stredu) a **IC-7610: spettro invertito** (IC-7610: obrátené spektrum): pozri nižšie.

Pri otvorení panadaptera YA-CONTEST otvorí konektor USB 3, zapne výstup I/Q transceivera (príkaz CI-V 1A 0B 01) a pri zatvorení ho vždy vypne (1A 0B 00), aj pri ukončení programu. Ak transceiver nie je pripojený alebo sa kábel odpojí, panadapter to napíše a sám to skúša znova každé 3 sekundy. Keď transceiver zmení frekvenciu, stred spektra ju nasleduje a vodopád sa posunie do strany namiesto toho, aby začal odznova.

**Treba overiť pri prvej skúške s transceiverom.** Dve veci sa nedali vyskúšať bez IC-7610:

1. **Kde je stred.** YA-CONTEST považuje za stred I/Q frekvenciu transceivera načítanú cez CAT (VFO MAIN). Nalaďte známy signál (maják, nosnú kalibrátora, stanicu v CW na nulových záznejoch) a pozrite sa, či oranžová čiara transceivera padne na signál. Ak sa signál javí posunutý o pevnú hodnotu, zapíšte rozdiel do **spostamento del centro (Hz)** (kladný, ak je stred I/Q nad frekvenciou transceivera). Skontrolujte aj to, či I/Q sleduje prijímač MAIN alebo SUB a frekvenciu, ktorú ukazuje transceiver (napríklad v CW alebo s RIT); ak sleduje SUB, držte pracovnú frekvenciu na MAIN.
2. **Obrátené spektrum.** Zvýšte frekvenciu transceivera o niekoľko kHz: signály na spektre sa musia posunúť doľava. Alebo nastavte transceiver niekoľko kHz pod známy signál: musí sa objaviť vpravo od oranžovej čiary. Ak je to naopak, zaškrtnite **spettro invertito**.

**Linux: oprávnenia na zariadenie USB.** Bez oprávnení sa IC-7610 zobrazí, ale neotvorí sa (panadapter to oznámi). Ako správca vytvorte súbor `/etc/udev/rules.d/60-ic7610.rules` s riadkom, ktorý dáva prístup skupine vášho používateľa, nie všetkým (žiadne `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Potom `sudo udevadm control --reload-rules && sudo udevadm trigger`, skontrolujte, že ste v skupine (`groups`; ak nie: `sudo usermod -aG plugdev $USER` a nové prihlásenie) a znova pripojte kábel. Namiesto `plugdev` môžete použiť vlastnú skupinu, do ktorej patrí len váš používateľ.

> ℹ Poznámka: Protokol konektora USB 3 (príkazy CI-V na kanáli 0x02, odpovede na 0x82, 16-bitové I/Q na 0x84) je ten, ktorý zdokumentoval ic7610ftdi od Christopha Berga DF7CB (licencia MIT). S YA_FAKE_IC7610=1 v prostredí používa panadapter IC-7610 simulovaný transceiver, aby sa dalo rozhranie vyskúšať bez transceivera.

### Transvertor

V **Impostazioni › Radio, keyer e audio… › Transverter** (Nastavenia › Transceiver, kľúčovač a zvuk… › Transvertor):

- **Sulla radio** (Na transceiveri): transceiver pracuje na medzifrekvencii (napr. 28 MHz) a transvertor ju prevádza do pásma (napr. 144 MHz s oscilátorom 116 MHz). Program zobrazuje, zapisuje a posiela do clustera skutočnú frekvenciu; keď meníte frekvenciu (mapa pásma, pole značky, makrá), dostane transceiver správnu medzifrekvenciu.
- **SDR sulla IF della radio** (SDR na medzifrekvencii transceivera) (predvolene zapnuté): SDR pripojené na medzifrekvenciu transvertora transceivera robí rovnaké odčítanie, RF − oscilátor: pri 144,350 MHz a oscilátore 116 MHz ide SDR na 28,350 MHz, nie na 144,350.
- **Sull'SDR** (Na SDR): SDR, ktoré prijíma za vlastným transvertorom (má prednosť pred políčkom vyššie).
- **Oscillatore sopra** (Oscilátor hore): pre transvertory, pri ktorých je skutočná frekvencia oscilátor mínus medzifrekvencia.

### Majáky

V **Impostazioni › Radio, keyer e audio…** (Nastavenia › Transceiver, kľúčovač a zvuk…) políčko **Beacon** (Maják) (predvolene zapnuté) blokuje vysielanie v úsekoch majákov: 144,400–144,500, 432,400–432,490 a 1296,800–1296,994 MHz (skutočná frekvencia, aj s transvertorom). Dá sa tam ísť počúvať a overiť si frekvenciu; pri pokuse vysielať (makrá, CW, hlas, TUNE) sa objaví upozornenie a transceiver neprejde na vysielanie.

### PTT a oneskorenia

| PTT | Ako |
|---|---|
| cat | príkaz CAT transceiveru |
| dtr / rts | linka portu **Porta PTT** (Port PTT); prázdny = port CW, ak je CW na DTR/RTS (napr. DTR = CW, RTS = PTT), inak port CAT |
| vox | žiadny príkaz z programu |

| Oneskorenie | Predvolené | Čo robí |
|---|---|---|
| Ritardo PTT → CW (oneskorenie PTT → CW) | 50 ms | čakanie medzi PTT a prvou značkou CW (transceiver a relé zosilňovača) |
| Ritardo PTT → RTTY (oneskorenie PTT → RTTY) | 150 ms | tón mark (AFSK) alebo PTT zapnuté na mark (FSK) pred prvým znakom |
| Ritardo PTT → voce (oneskorenie PTT → hlas) | 100 ms | v okne makier; počíta sa tá časť, ktorú PTT ešte nečakalo |
| Coda del PTT (dobeh PTT) | 30 ms | PTT zostane zapnuté po skončení správy |

### TUNE

Tlačidlo **TUNE** vysiela nosnú po dobu **TUNE (secondi)** (TUNE, sekundy; predvolene 5, od 1 do 60). Opätovné stlačenie TUNE alebo Esc zastaví.

| Druh prevádzky | Čo vysiela |
|---|---|
| CW, SSB | transceiver prejde do CW so stlačeným kľúčom; s kľúčovačom audio súvislý tón s výškou CW tónu, transceiver zostane v SSB |
| len CW cez CAT | stála nosná v RTTY, na mark, s PTT |
| RTTY | v AFSK len tón mark; v FSK zapnuté PTT s linkou v kľude na mark |

Po skončení ladenia sa transceiver vráti do predchádzajúceho druhu prevádzky.

### Zosilňovače

Sekcia **Amplificatore** (Zosilňovač) okna transceivera:

| Model | Pripojenie |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM rad S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, alebo sieť |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, alebo sieť |
| FlexRadio PowerGenius XL | sieť |

Stav sa zobrazí v spodnej lište: OPER/STBY/TX, pásmo, výkon, PSV, teplota a prípadná porucha (s ⚠, v poplachovej farbe). **Kliknutie** na stav: OPER/STBY. **Ctrl+kliknutie**: reset poplachov. S **Banda automatica** (Automatické pásmo) zosilňovač sleduje pásmo transceivera, nikdy počas vysielania.

> ⚠ Upozornenie: Protokoly zosilňovačov boli vyskúšané so simulátormi postavenými podľa oficiálnej dokumentácie, nie na skutočnom zosilňovači. Podrobnosti v `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Pásma zosilňovača

Zosilňovač pracuje len na **povolených** pásmach: tých, ktoré model pokrýva, okrem tých, ktoré vylúčite v **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Nastavenia › Transceiver, kľúčovač a zvuk… › Zosilňovač › Pásma vylúčené pre PA) (napríklad 6 m bez antény alebo 60 m, ak tam PA nechcete: pri Italabe idú 60 m cez filter pre 40 m a je to vaša voľba).

| Model | Pokryté pásma |
|---|---|
| ACOM rad S, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, vrátane 60 m |
| ACOM 2000A | 160–10 m, bez 60 a 6 m |
| PowerGenius XL | 160–6 m, bez 60 m |

Keď transceiver prejde na nepovolené pásmo, platí voľba **Fuori dalle bande ammesse** (Mimo povolených pásiem):

- **STBY automatico** (Automatické STBY) (predvolené): PA prejde do STBY a vysiela sa bez neho; žiadny príkaz pásma pre to pásmo. Pred každým vysielaním programu (CW, RTTY, hlas, CW klávesnica) program čaká, kým PA STBY potvrdí: ak ho nepotvrdí do jednej sekundy, nevysiela.
- **Blocca la trasmissione del programma** (Blokovať vysielanie programu): žiadne PTT, kým sa nevrátite na povolené pásmo.
- **Solo avviso** (Len upozornenie).

S voľbou **Rimetti OPER** (Obnoviť OPER) sa PA po návrate na povolené pásmo sám vráti do OPER, ale len ak STBY nastavil program, bez alarmov a potom, čo PA potvrdil správne pásmo. Nikdy príkazy pásma, STBY ani OPER počas vysielania.

Pásma pretekov zosilňovač **nikdy neblokujú**: mimo pretekov sa pracuje aj pre diplomy, vrátane WARC a 60 m. S voľbou **Avvisa quando la banda non è del contest aperto** (Upozorniť, keď pásmo nepatrí otvoreným pretekom) sa objaví len upozornenie.

> ⚠ Upozornenie: Program kontroluje len vysielania, ktoré idú cez neho. PTT nožným spínačom, VOX alebo kľúč pripojený k transceiveru a zosilňovače, ktoré samy sledujú transceiver (CAT, BCD, Flex), kontrole unikajú: program môže PA len prepnúť do STBY. Na spoľahlivé blokovanie je potrebný hardvér (napríklad linka INHIBIT pri KPA500 a KPA1500).

#### ACOM 2000A: zahrievanie, vysoké napätie a «non risponde» (neodpovedá)

Po zapnutí sa elektrónky 2000A zahrievajú **2 a pol minúty** (príručka ACOM, ods. 4.1; menej, ak ho znova zapnete do minúty od vypnutia). Počas tejto doby zostáva zosilňovač v STBY a vysiela sa len transceiverom.

- V dolnej lište sa zobrazí **RISCALDAMENTO 2:13** (zahrievanie) s odpočítavaním. Odpočítavanie začne správou zosilňovača «accensione eseguita» (zapnutie vykonané) alebo zapínacím impulzom, ktorý poslal program.
- **OPER zostáva zablokované**, kým zosilňovač nepotvrdí vysoké napätie: správa «HV ON», prechod do OPERATE alebo meranie vysokého napätia nad 1000 V. Ak odpočítavanie dôjde k nule bez potvrdenia, lišta ukáže **RISCALDAMENTO: attesa alta tensione** (zahrievanie: čaká sa na vysoké napätie) a OPER zostane zablokované. Kliknutie na OPER ukáže dôvod.
- Ak sa program pripojí k už zapnutému 2000A, vysoké napätie príde za pár sekúnd z meraní (dvojica «pl» v predvolených meraniach). Kým nepríde, lišta ukazuje **HV non confermata** (HV nepotvrdené).
- Po vypnutí (príkazom alebo tlačidlom diaľkového ovládača) sa zobrazí **RAFFREDDAMENTO** (chladenie) s uplynutými minútami: ventilátory bežia, kým sa zosilňovač sám nevypne.

**Amplificatore non risponde: è acceso?** (Zosilňovač neodpovedá: je zapnutý?) Ak zosilňovač (ACOM S alebo 2000A) 5 sekúnd nič nepošle, zobrazí sa toto upozornenie. Ak ho program vie zapnúť (linky DTR/RTS, predvolene obe), upozornenie má tlačidlo **Accendi** (Zapnúť): pošle impulz na linky DTR/RTS portu (3 sekundy pre 2000A, 1 pre rad S). Protokol 2000A nemá príkaz na zapnutie: treba kábel, ktorý privedie DTR/RTS na zapínací vstup. Kým zosilňovač mlčí, aj **kliknutie na stav** zosilňovača ho zapne namiesto OPER/STBY. Po vypnutí príkazom sa upozornenie nezobrazí, ale kliknutie na zapnutie zostáva.

**Chybové správy 2000A.** Zosilňovač posiela chyby ako číslo (Exx) a parameter. Ani protokol, ani oficiálna príručka neuvádzajú, ktorému textu zodpovedá ktoré číslo, preto lišta ukazuje «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Chyba Exx, parameter yy: správa je na displeji diaľkového ovládača ACOM). Skutočný text je na displeji. Nižšie sú správy z tabuľky 8-1 príručky ACOM 2000A (júl 2020), preložené, s odporúčanou nápravou. Upozornenia V1–V4 (uberte budenie, budenie príliš vysoké, stratené používateľské údaje, upozornenie na batériu) už majú svoj názov.

| Správa na displeji | Po slovensky | Čo robiť |
|---|---|---|
| ADC - OVERFLOW | prevodník A/D mimo rozsahu | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | porucha riadiacej jednotky antény | skontrolujte kábel medzi konektorom INTERFACE a anténnou jednotkou |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | anténne relé zopnuté (alebo rozopnuté), keď by nemalo byť | CTR |
| ARC FAULT | výboj (oblúk) | skúste znova; skontrolujte kábel, prepínač, anténu a uzemnenie (uvoľnené kontakty, izolácia) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | automatická ochrana: budenie odobraté | budenie nebolo odobraté do 10 s po «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | porucha prepínača pásiem | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | porucha alebo príliš nízke predpätie | SP5; CTR |
| CAT CONNECTION FAULT | porucha spojenia CAT | skontrolujte kábel CAT a nastavenia CAT zosilňovača a transceivera |
| COVER INTERLOCK OPEN | bezpečnostný spínač krytu rozopnutý | skontrolujte kryt; SP5 |
| DETECTED RF POWER AT WRONG TIME | VF v nesprávnom okamihu | výkon indukovaný blízkym vysielačom? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | frekvencia budenia mimo rozsahu | skontrolujte frekvenciu transceivera; SP5 |
| DRIVE POWER TOO HIGH | budenie príliš vysoké | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | nadmerný prúd tieniacej mriežky / anódy | RPA |
| FREQUENCY VIOLATION | nepovolená frekvencia | treba povolenie od predajcu pre to pásmo (licencia) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | príliš teplý výstupný vzduch prednej / zadnej elektrónky | prívody vzduchu (vzadu) a výstup (nad elektrónkami) voľné; RPA |
| G1: EXCESSIVE GRID CURRENT | nadmerný prúd riadiacej mriežky | RPA |
| G2: CURRENT TOO HIGH | príliš vysoký prúd tieniacej mriežky | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | porucha obvodu tieniacej mriežky | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | napätie tieniacej mriežky príliš vysoké / nízke | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | prúd / napätie žeravenia mimo limitov | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | žeravenie zapnuté pred začiatkom čakacej doby | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | vysoké napätie príliš vysoké / nízke | RETE |
| HV TOO LOW AT POWER ON | vysoké napätie príliš nízke pri zapnutí | skontrolujte zapojenie transformátora (príručka ACOM, ods. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | prúd tieniacej / riadiacej mriežky / anódy prítomný, hoci by mal byť nulový | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | vstupné relé zopnuté, hoci by malo byť rozopnuté | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | porucha kondenzátora LOAD / TUNE | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | uložené údaje stratené: skontrolujte batériu | príručka ACOM, ods. 8.2 |
| LOW BATTERY DATA IS IN DANGER | slabá batéria, údaje v ohrození | príručka ACOM, ods. 8.2 |
| LOW AIRFLOW | nedostatočný prietok vzduchu | prívody vzduchu voľné; RPA |
| LOW GAIN | nízky zisk | RPA; skontrolujte kábel medzi výstupom transceivera a vstupom zosilňovača |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | konflikt mikroprocesora / porucha QSK | SP5 (pri QSK aj CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | napätie motorov príliš vysoké / nízke | RETE (príliš nízke: skontrolujte aj transformátor) |
| REFLECTED POWER TOO HIGH | odrazený výkon príliš vysoký | skontrolujte kábel, prepínač, anténu a uzemnenie; nalaďte anténu na minimálne PSV alebo použite tuner; skúste inú anténu; VF indukovaná blízkym vysielačom? |
| REMOVE AND REDUCE DRIVE POWER | uberte a znížte budenie | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | VF na anóde / na mriežke, hoci by mala byť nulová | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | napätie tieniacej mriežky pred koncom čakania | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | vnútorné napájanie mimo limitov | RETE |

Skratky: **SP5** = vypnite zosilňovač na 5 minút a skúste znova; **RPA** = znížte budenie transceivera a urobte AUTO TUNE; **RETE** = skontrolujte sieťové napätie a či zodpovedá prepínaču napätia; **CTR** = skontrolujte riadiaci kábel od transceivera k vstupu KEY-IN.


### Rotátory

Jeden až štyri rotátory, v **Nastavenia › Anténne rotátory…**. Rotátor nastavený v predchádzajúcich verziách sa sám stane rotátorom 1. Bez rotátorov zostáva hlavné okno také ako predtým.

| Typ | Pripojenie |
|---|---|
| YA-ROT na tomto PC | príkazy UDP na porte 12000 a spätne hlásená poloha na 12001 (v YA-ROT musí byť zapnuté počúvanie «PstRotator») |
| YA-ROT server v sieti | protokol rotctld: port 4533 pre prvý rotátor, 4534 pre druhý… |
| Vzdialená stanica (IP-TRX-CTRL) | rotátor 1–4 servera alebo všetky spolu, tým istým pripojením ako transceiver (server 0.6.5 alebo novší) |
| Hamlib | model rotátora v Hamlib a port |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | sériový port |
| PstRotator | príkazy UDP (predvolene 127.0.0.1:12000) |
| Formát N1MM | UDP, port 12040 |

**Pre každý rotátor**: názov, farba (ručička a zväzok na mape), **obsluhované pásma** (nič nezaškrtnuté = všetky), šírka zväzku, obojsmerná anténa, korekcia čítania, **posun** pre spoločné otáčanie (180 = anténa namontovaná opačne), elevácia (ak ju rotátor má). **Rampa** zabezpečí pomalý rozbeh a zastavenie rotátora: 50 % rýchlosti, potom 75 %, potom 100 % a pred cieľom opačne, s voliteľným počtom sekúnd pre každý úsek. Funguje s Yaesu GS-232B a s rotctld (YA-ROT server): ostatné ovládače nemajú príkaz na rýchlosť.

**Panel.** Jeden riadok pod pásom transceivera: vľavo ovládaný rotátor (**Všetky** = rotátory používaného pásma), stupne na ručné zadanie (s eleváciou: `120/35`), **±°** (kroky po 1, 2, 5 a 10 stupňov oboma smermi: kliknutia po sebe sa sčítavajú), **→ DX**, **LP** (dlhá cesta), **⟲** a **⟳** (voľné otáčanie) a **STOP**; potom pole pre každý rotátor s ružicou, polohou, cieľom a, ak ich je viac, s vlastnými **→ DX** a **STOP**. Vypína sa na karte **Možnosti**. Pri **voľnom otáčaní** sa anténa otáča daným smerom, kým nestlačíte STOP, alebo po koniec dráhy či okraj zakázaného sektora; treba rotátor, ktorý hlási svoju polohu. Od 50 MHz vyššie sa vedľa STOP objaví upozornenie, keď je napísaná stanica mimo zväzku, alebo smer odporúčaný modulom VHF: **Natočiť** tam natočí anténu. Ak je v možnostiach zapnutý **Silný vietor** (predvolene je vypnutý), program každú štvrťhodinu číta vietor z Open-Meteo a nad prahom navrhne natočiť anténu pozdĺž vetra; sám ňou nepohne.

| Kláves | Čo robí |
|---|---|
| Alt+L / Alt+Shift+L | natočí rotátory pásma k stanici v poli značky / dlhá cesta |
| Ctrl+Shift+B | **zastaví všetky rotátory** |

**Zakázané sektory.** Zapisujú sa v stupňoch, v smere hodinových ručičiek a oddelené «;»: `300-20; 90-110`. Rotátor do nich nejde, a ak je ovládaný priamo, zvolí cestu, ktorá cez ne neprechádza; ak taká nie je, nepohne sa a program to oznámi. S YA-ROT, PstRotator, formátom N1MM a vzdialeným serverom sa kontroluje len cieľ, pretože o ceste rozhodujú samy.

**Bezpečnosť.** Ak rotátor dostal povel, ale poloha sa 10 sekúnd nemení, alebo sa otáča dlhšie ako 120 sekúnd, program ho zastaví a upozorní (**Zablokovaný rotátor** a **Najdlhšie otáčanie**, 0 = kontrola vypnutá). Potrebný je rotátor, ktorý hlási svoju polohu.

Ak sa rotátor vôbec nerozbehne, príkaz sa mohol stratiť: program ho dvakrát zopakuje s upozornením a až potom rotátor zastaví. Celkový čas do zastavenia zostáva rovnaký.

> ⚠ Dôležité: STOP a kontroly programu nenahrádzajú koncové spínače rotátora.

**Automatické natáčanie** (karta **Možnosti**): volí sa osobitne pre KV, pre 50 a 70 MHz a od 144 MHz vyššie, z možností **nikdy**, **len ak je mimo zväzku** a **vždy**. Na KV je predvolene **nikdy** a kto ho mal predtým zapnuté, nájde ho od 50 MHz vyššie. Keď je lokátor stanice v poli značky známy (napísaný, z call history alebo z chatu KST), rotátor sa po 1,2 sekundy bez písania natočí jej smerom; pri rozdieloch pod 3° sa nehýbe. V pretekoch cez Mesiac sa nikdy neotáča sám: tam je na paneli rotátorov tlačidlo **Mesiac**. Jedným kliknutím anténa sleduje Mesiac v azimute a, ak ju rotátor má, v elevácii, pričom sa posúva každé 2° (krok a minimálna elevácia sú v možnostiach); ak je Mesiac nízko, počká, kým vystúpi. STOP alebo akýkoľvek iný príkaz rotátoru sledovanie vypne. Tlačidlo sa zobrazuje v pretekoch s EME alebo MOON v názve, ako ARRL EME.

**Rozsah a presah (overlap).** Začiatok a koniec rozsahu sú predvolene 0 a 360°. Niektoré rotátory sa otáčajú za plnú otáčku, až do 450° (napr. Yaesu G-450/G-800/G-1000 s GS-232, mnohé SPID): ak je **Koniec rozsahu** nad 360, program zvolí **najkratšiu cestu** z aktuálnej polohy. Ak je anténa na 400° (teda 40° v presahu) a žiadate 30°, rotátor ide na 390° namiesto návratu o 370°; z 350° na 10° prejde cez sever a zastaví na 370°. Platí pre GS-232, SPID, EasyComm a Hamlib (skontrolujte, či model prijíma viac ako 359°). **Doraz na juhu** je pre rotátory, ktoré prechádzajú severom. YA-ROT, PstRotator a vzdialený server si rozsah riadia samy.

### SO2R: zariadenie OTRSP

YA-CONTEST ovláda prepínače SO2R protokolom **OTRSP** (Open Two Radio Switching Protocol od K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI a podobné. Nastavuje sa v **Impostazioni › Radio, keyer e audio › SO2R** (Nastavenia › Transceiver, kľúčovač a zvuk › SO2R).

| Políčko | Predvolene | Čo robí |
|---|---|---|
| Dispositivo (zariadenie) | žiadne | OTRSP |
| Porta COM del dispositivo (port COM zariadenia) | | sériový port (aj virtuálny) prepínača |
| Velocità (rýchlosť) | 9600 | 9600 8N1 podľa protokolu |
| Cuffie (slúchadlá) | len transceiver s fokusom | mono (RX1/RX2), stereo s transceiverom 1 vľavo (RX1S/RX2S), obrátené stereo (RX1R/RX2R) |
| Banda al dispositivo (pásmo do zariadenia) | vypnuté | pri každej zmene pásma pošle BAND1 a AUX1 s kódom BCD Yaesu (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), pre pomocné výstupy použité ako dekodér pásiem |

Čo program robí:

- Pri spustení si vypýta meno a firmvér (**?NAME**, **?FW**) a ukáže ich v lište; niektoré zariadenia neodpovedajú a príkazy sa aj tak posielajú. Potom pošle **TX1** a voľbu slúchadiel pre transceiver s fokusom.
- **Pred každým vysielaním** programu (CW, RTTY, hlas, TUNE) presunie fokus vysielania na transceiver, ktorý vysiela (TX1/TX2), a počká 20 ms na relé. **Nikdy počas vysielania**: príkaz sa odmietne.
- Slúchadlá sledujú transceiver s fokusom vo zvolenom režime. Ak zariadenie nevie stereo alebo obrátené stereo, použije, čo vie (pravidlo protokolu).
- Ak zariadenie požiada o prerušenie vysielania (udalosť **$AB**, napríklad preto, že ste počas PTT zmenili transceiver na jeho paneli), program vysielanie preruší.
- PTT a CW môžu ísť linkami RTS (PTT) a DTR (CW) toho istého portu: zvoľte ten port pre PTT (rts) a pre CW (dtr) na karte **Trasmissione** (Vysielanie).

**Prova manuale** (Ručná skúška): tlačidlo **Prova manuale…** (Ručná skúška…) otvorí panel s TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, výstupom AUX1 a dotazmi «?» (ping), ?NAME, ?FW, ?TX a ?RX. Pod ním je záznam toho, čo ide po porte. Použije už zapnuté zariadenie, alebo otvorí port zvolený v okne.

> ⚠ Upozornenie: Dnes YA-CONTEST ovláda **len jeden transceiver**: fokus je vždy na transceiveri 1 a transceiver 2 sa dá vyskúšať len z ručného panela. Pre úplné SO2R chýba druhý transceiver (CAT), druhý riadok zadávania, klávesy na prepínanie fokusu a sterea (ako Ctrl+Alt v DXLogu) a striedavé CQ na oboch transceiveroch. Protokol bol vyskúšaný so simulovaným zariadením, nie so skutočným prepínačom.

## 11. Cluster a spoty

V **Impostazioni › Rete…** (Nastavenia › Sieť…), sekcia **Cluster / RBN / skimmer**, zvoľte uzol zo zoznamu: 58 verejných uzlov so skimmermi CW/RTTY (súbor `data/clusters.csv`), najprv servery RBN, potom talianske uzly, európske a zvyšok sveta. Vedľa názvu je typ skimmera. Alebo zvoľte jednu z dvoch **indirizzi tuoi** (vašich adries, host:port). S **Connetti all'avvio** (Pripojiť pri spustení) sa program pripojí s vašou značkou; predvolene vypnuté.

| Činnosť | Odporúčaný uzol |
|---|---|
| Preteky CW | blízky uzol so skimmerom CW |
| Preteky RTTY | `telnet.reversebeacon.net:7000`, alebo cluster s povoleným RTTY (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

V pretekoch je tok RBN stovky spotov za minútu: lepší je blízky uzol s filtrami na strane servera. Príkazy filtrov sú v `docs/CLUSTER.md`.

### Bandmapa

Panel **Bandmap e cluster** (Mapa pásma a cluster) ukazuje spoty z aktuálneho pásma za posledných 30 minút (najviac 200) na ich frekvencii, na zvislom pravítku ako v QARTeste:

- **pravítko vľavo** s frekvenciami; **klik na pravítko**: transceiver prejde na tú frekvenciu (tip pod myšou ukazuje kam);
- **oranžová čiara**: frekvencia transceivera; mapa pásma ju sleduje;
- **koliesko myši**: posúva pásmo; **Ctrl + koliesko** alebo tlačidlá **+ / −** v titulku: zoom (voľba sa pamätá);
- blízke popisy sa neprekrývajú: posunú sa o riadok nižšie, s čiarkou, ktorá ukazuje na skutočnú frekvenciu;
- vo všetkých automatických rozloženiach je mapa pásma prvým stĺpcom vľavo;
- **Ctrl+A**: zobrazí alebo skryje mapu pásma (vo veľkom rozložení sa stĺpec zatvorí a denník sa rozšíri);
- v **Impostazioni › Rete…** (Nastavenia › Sieť…), oddiel **Band map**: **poradie** (frekvencie vzostupne alebo zostupne zhora nadol) a **voľné miesta**: ak je políčko zaškrtnuté, časti pásma vzdialené od každého spotu aspoň 500 Hz (CW, RTTY, digitálne) alebo 3,5 kHz (SSB, AM, FM) sa zafarbia zvolenou farbou (predvolená priehľadná zelená, #3338B000); obe hodnoty sa menia tam. Počítajú sa len z prijatých spotov: miesto bez spotov nemusí byť na pásme naozaj voľné;

- farby ako v N1MM: nazeleno tí, ktorí majú hodnotu aspoň dvoch rôznych násobičov, načerveno tí, ktorí majú hodnotu jedného, svetlomodro nové, sivo a prečiarknuto duplicitné; bledosivo (neprečiarknuté) stanice, s ktorými vám propozície nedovoľujú nadviazať spojenie (ARRL DX z Talianska: tie, ktoré nie sú W/VE). Zostávajú viditeľné, počítajú sa ako obsadené frekvencie pri hľadaní voľných miest na CQ a Ctrl+Hore/Dole ich preskočí; stav sa prepočíta podľa denníka pri každej zmene, podľa pásma aj druhu prevádzky; Násobiče sú zvýraznené: značka na plnom zelenom alebo červenom pozadí.
- **komentár spotu sa počíta**: program z neho číta hodnoty výmeny, ktoré potrebujú otvorené preteky, a podľa nich určí, či je spot násobič. Rozpozná referencie IOTA («IOTA EU-123», «EU123», «EU-123 Isle of X»), lokátory («JN61FW»; pri dvoch lokátoroch v tvare «IO91<ES>JN70» platí druhý, lokátor spotovanej stanice), zóny CQ («Z14», «zone 14», «CQZ 14») a ITU («ITU 28»), kódy zoznamov pretekov (provincie, štáty USA, provincie VE, sekcie…), keď je v komentári len jeden alebo je tam kľúčové slovo («PROV NA», «STATE IN», «DOK P03»). Bežné slová podobné kódom (IN, OR, ME, NA, TO…) platia len po kľúčovom slove. Čo povedal jeden spot, zostáva pre stanicu známe aj vtedy, keď neskôr príde spot bez komentára (napr. z RBN); ak komentár nič nehovorí, platí denník, call history, krajina (IOTA) a známe lokátory;
- v pretekoch IOTA je vedľa značky prečítaná referencia; ak je násobič už nadviazaný v druhu prevádzky spotu, ale chýba v druhom druhu na tom istom pásme, zobrazí sa **→SSB** (alebo **→CW**) a pri príchode spotu krátka správa dole («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Platí pre všetky preteky, ktorých násobiče sa počítajú podľa druhu prevádzky;
- spoty z pásiem mimo pretekov sa neprijímajú; spoty druhov prevádzky mimo pretekov sa nezobrazujú (druh prevádzky je ten uvedený v spote, inak sa odvodí z frekvencie);
- **kliknutie** na spot: QSY, značka do poľa a prepnutie do S&P, ako v N1MM;
- **Ctrl+↑ / Ctrl+↓**: predchádzajúci alebo ďalší spot na pásme, duplicitné a spoty skryté filtrami sa preskočia;
- **počas vysielania** (správa CW, RTTY alebo hlasová, CW klávesnica, stlačené PTT alebo transceiver, ktorý hlási TX) kliknutie na spoty a na pravítko, Ctrl+↑/↓, kliknutie na štítky a na spektrum panadaptera a QSY žiadané modulom VHF **nepreladia transceiver**: zobrazí sa len upozornenie «In trasmissione: QSY bloccato» (vysiela sa: QSY zablokované). Nepozorné kliknutie tak nezmení frekvenciu (ani pásmo zosilňovača či dekodéra pásiem), kým ide VF.

**Filtre.** Tlačidlo **Filtri** (Filtre) v titulku band mapy otvorí ponuku; voľby zostávajú od spustenia po spustenie a platia aj pre štítky panadaptera (aj panadaptera modulu VHF) a pre Ctrl+↑/↓:

- **Zobrazovať urobené stanice na ich kmitočte**: stanice urobené v S&P zostávajú v band map tam, kde ste ich urobili, po čas zvolený v **Urobené stanice držať** (predvolene 1 hodina). Ak ich spot z clustera uvádza inde, hneď sa presunú. QSO urobené v Run sa neznačia: tam je kmitočet váš;
- **Označovať hlasy videné na panadapteri (SSB?)**: pozrite panadapter;
- **Zahadzovať spoty FT8 a FT4**: predvolene zapnuté, odstraňuje spoty, ktoré FT8 skimmery niektorých clusterov posielajú po desiatkach na tom istom kmitočte. Rozpoznajú sa podľa módu, komentára alebo kmitočtu. Neplatí, ak pracujete FT8 alebo FT4 alebo v čisto digitálnych pretekoch;
- **Nascondi i doppi** (Skryť duplicitné);
- **Nascondi i già collegati (banda e modo)** (Skryť už nadviazané, pásmo a druh prevádzky): aj stanice, ktoré by podmienky dovolili nadviazať znova;
- **Solo moltiplicatori** (Len násobiče);
- **Punti minimi** (Minimum bodov): len spoty, ktoré by mali hodnotu aspoň toľkých bodov (stanice, s ktorými sa nedá nadviazať spojenie, zmiznú);
- **zdroje**: spoty z clustera, RBN a skimmer z clustera, skimmer tohto PC, chat ON4KST (len panadapter);
- **Mostra tutto** (Zobraziť všetko) zruší filtre.
- **Upozorniť, keď ma niekto spotne**: upozornenie, keď sa vaša značka objaví v clusteri, zatiaľ čo voláte CQ, a najmä ak je frekvencia alebo značka nesprávna. Predvolene zapnuté. Ak propozície vašej kategórie cluster zakazujú, nepoužívajte ho.

So zapnutým filtrom je tlačidlo tučné a uvádza, koľko spotov skrýva, napr. «Filtri (12)». Sivé stanice, s ktorými sa nedá nadviazať spojenie, zostanú viditeľné, kým ich filter neodstráni. Skryté spoty sa **aj tak počítajú** ako obsadené frekvencie vo voľných miestach pre CQ: skrytý duplikát nevytvorí voľné miesto tam, kde je v éteri niekto.

Bez clustera panel hlási «Cluster non collegato: Impostazioni › Rete.» (Cluster nepripojený: Nastavenia › Sieť.).

**Odoslanie spotu.** Makro `{SPOT}` (predvolene CW F10) odošle `DX frequenza nominativo` pre značku v poli.

### Otvorenia pásiem (zo spotov)

**Zobraziť › Otvorenia pásiem (zo spotov)…** ukazuje pre každé KV pásmo a kontinent, koľko rôznych staníc bolo počuť z vášho kontinentu za posledných 10 minút, a priebeh za posledné 3 hodiny. S aspoň 5 stanicami je pásmo zvýraznené: je otvorené. Kliknutie na pásmo naň preladí transceiver. Treba pripojený cluster, najlepšie s RBN.

### Kde ma počuť (RBN)

**Zobraziť › Kde ma počuť (RBN)…** ukazuje, ktoré skimmery počujú vaše CQ: pre každé pásmo a kontinent, koľko ich bolo za posledných 15 minút, medián sily signálu a priebeh za posledné 3 hodiny. Nižšie je zoznam skimmerov od najsilnejšieho. Pomáha vybrať pásmo a anténu alebo posúdiť, či sa oplatí zmeniť kmitočet. Skimmery počujú len CW a RTTY a treba uzol clustera, ktorý posiela spoty RBN.

## 12. Prevádzka viacerých operátorov

Viac kópií YA-CONTEST v sieti zdieľa denník, s blokovaním vysielania (interlock). Nastavuje sa v **Impostazioni › Rete…** (Nastavenia › Sieť…), sekcia **Multi-operatore (più PC in rete)** (Viac operátorov, viac PC v sieti).

1. Všetky pracoviská otvoria tie isté preteky.
2. Na jednom pracovisku: **Collega più postazioni** (Prepojiť pracoviská) zapnuté, **Questa postazione** (Toto pracovisko) = principale (hlavné).
3. Na ostatných: secondaria (vedľajšie), s **Indirizzo della principale** (Adresa hlavného; napr. 192.168.1.10).
4. **Nome della postazione** (Názov pracoviska) na každom iný (napr. RUN1, MULT; prázdny = názov PC).
5. Rovnaký **Porta TCP** (Port TCP; predvolene 12070) a rovnaké **Parola segreta** (Tajné heslo) na všetkých.
6. **Trasmettitore** (Vysielač): 1 (run) alebo 2 (mult / TX2).

Spojenia z každého pracoviska prichádzajú do denníka ostatných; úpravy a zmazania tiež. Už zaplnený denník sa prenesie pri prvej synchronizácii. Stav prepojenia a prijaté správy chatu sa zobrazujú v spodnej lište. Vedľa denníka je súbor `.multiop.json` so stavom zdieľania. V pretekoch s poradovým číslom sa číslo **rezervuje na hlavnom stanovišti**, keď vysielate súťažný kód (vo fónii keď prejdete zo značky na kód): práve to sa zapíše do denníka a dvaja operátori nikdy nevyšlú rovnaké. Ak sa spojenie nedokončí, číslo zostane medzerou v rade. Ak hlavné stanovište neodpovedá, upozornenie oznámi, že sa používa počítadlo daného PC.

### Pravidlá vysielania

Ak sú **Regole di trasmissione** (Pravidlá vysielania) nastavené na «Automatica (dal contest e dalla categoria)» (automaticky, podľa pretekov a kategórie), pravidlá vychádzajú z propozícií otvorených pretekov a z kategórie (kapitola 4):

| Kategória | Preteky | Pravidlá |
|---|---|---|
| single-op | všetky | Multi-Single (10 minút): jeden signál naraz |
| MULTI-OP, LIMITED alebo UNLIMITED | všetky | bez obmedzení (multi-multi): jeden signál na pásmo |
| MULTI-OP, TWO | CQ WW, CQ WPX | Multi-Two pretekov: dva signály na rôznych pásmach, 8 zmien pásma za celú hodinu na vysielač |
| MULTI-OP, TWO | ostatné | všeobecné Multi-Two (8 zmien/hod. na TX) |
| MULTI-OP, ONE | CQ WW, CQ WPX, ARRL DX | Multi-Single so stanicou pre násobiče na inom pásme len pre nové násobiče, pravidlo 10 minút |
| MULTI-OP, ONE | IARU HF, WAE, All Asian | jeden signál naraz, 10 minút na pásmo, žiadna stanica pre násobiče |
| MULTI-OP, ONE | WW Digi | jeden signál naraz, najviac 8 zmien pásma za hodinu |
| MULTI-OP, ONE | ostatné | Multi-Single (10 minút) |

Okno ukazuje, ktoré pravidlo platí pre otvorené preteky. Ostatné položky zoznamu vynútia určité pravidlá.

Pred každým vysielaním (makro, hlas, TUNE, CW klávesnica) pracovisko žiada o povolenie; ak to pravidlá nedovolia, vysielanie nezačne a spodná lišta povie prečo. Pracovisko TX2 vysiela len vtedy, ak je aktuálna značka nový násobič, tam kde to pravidlo vyžaduje.

> ⚠ Upozornenie: Pravidlá ARRL DX, WAE, All Asian a WW Digi sú v kóde označené ako na overenie podľa aktuálnych propozícií.

## 13. Sieť: Club Log, QRZ, QLog, online skóre, WSJT-X

Všetko v **Impostazioni › Rete…** (Nastavenia › Sieť…); po OK sa spojenia znova nadviažu.

### Ostatné programy (UDP)

**Messaggi UDP come N1MM** (UDP správy ako N1MM) (na 127.0.0.1:12060): RadioInfo a spoty, pre programy ako HamContestMap, rotátory, štatistiky a **sieťové dekodéry pásiem**. QSO odchádzajú odosielacími cestami. Viac cieľov sa oddeľuje medzerou, napr. `127.0.0.1:12060 192.168.1.255:12060` (druhý je broadcast domácej siete).

**RadioInfo** odchádza **hneď** pri každej zmene pásma, druhu prevádzky, vysielania (začiatok a koniec TX), splitu alebo frekvencie TX, Run/S&P, a keď sa frekvencia posunie viac ako o prah **RadioInfo subito oltre (Hz)** (RadioInfo hneď nad, Hz) (predvolene 1000 Hz; malé posuny sa sčítavajú). Časté zmeny, ako rýchlo točené VFO, sa zhromaždia: najviac 5 paketov za sekundu a vždy odíde posledný stav. Bez zmien odchádza aj tak každých 10 sekúnd, ako v N1MM. Paket má polia z dokumentácie N1MM: `Freq` a `TXFreq` v **desiatkach Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` a `FocusRadioNr` (dnes 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (operátor v službe), `FunctionKeyCaption` (posledný použitý kláves F), `RadioName` a `IsConnected` (transceiver pripojený cez CAT).

**Sieťové dekodéry pásiem.** Dekodéry pásiem, ktoré čítajú RadioInfo z N1MM, ako **StationLink 8** a **GhostBD** od HRS (Ham Radio Server), prepínajú antény a filtre podľa `Freq` a `RadioNr`: pridajte k cieľu adresu dekodéra (alebo broadcast siete) s portom, na ktorom počúva, zvyčajne 12060. V StationLinku je mierka «Hz per unit = 10». S okamžitým odosielaním dekodér prepne hneď po zmene pásma, nie až o 10 sekúnd.

**Vie d'invio dei QSO** (Odosielacie cesty QSO): každé zapísané QSO odchádza po všetkých zapnutých cestách, koľkých chcete, každá s vlastným formátom, adresou a portom (viac cieľov oddelených «;»):

| Formát | Pre | Poznámky |
|---|---|---|
| N1MM (XML) | HamConnect od HamAward (127.0.0.1:12060), N1MM a programy, ktoré ho čítajú | aj opravy a mazania QSO |
| WSJT-X ADIF | staničné denníky, ktoré prijímajú QSO z WSJT-X (napr. Log4OM na 2237), ďalšie inštancie denníka | ako správa «Logged ADIF» z WSJT-X |
| ADIF | denníky, ktoré prijímajú QSO v ADIF cez UDP | čistý text ADIF |

**nominativo di stazione** (značka stanice) danej cesty nahradí na tej ceste vašu: slúži pre Award na HamAward, ktorý chce značku špeciálnej stanice. Predvolene sú dve cesty: HamConnect/N1MM a staničný denník na 2237 (vypnutá).

> ⚠ Upozornenie: Neposielajte cestu na rovnaký port, na ktorom YA-CONTEST prijíma z WSJT-X: dva programy na tom istom počítači nemôžu počúvať ten istý port (okrem multicastu). Vlastné QSO YA-CONTEST, ktoré sa vrátia, sa tak či tak ignorujú.

**WSJT-X / JTDX / MSHV / NBMODES** (predvolene vypnuté, port 2237): dekódovania sa objavujú v Testo ricevuto (Prijatý text), spojenia uložené vo WSJT-X sa samy zapíšu do denníka («Registrato da …», «Zapísané z …»), s dekódovaným lokátorom, ak ho súťažný kód neobsahuje; to isté spojenie prijaté dvakrát sa zahodí. Druh prevádzky sa riadi WSJT-X. Ak port už používa iný program (JTAlert, GridTracker, iný denník), použite **Indirizzo multicast** (Adresa multicast) 224.0.0.1, rovnakú vo WSJT-X (Settings › Reporting › UDP Server): tak prijímajú všetci.

### Online skóre

Online skóre zverejňuje vaše deklarované skóre na tabuliach v reálnom čase počas pretekov. **Predvolene je vypnuté**: YA-CONTEST neposiela nič, kým ho nezapnete.

**Ako ho zapnúť.** Dvoma spôsobmi, podľa výberu:

- len pre jedny preteky: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Nastavenia › Údaje a kategória týchto pretekov… › Odosielať skóre), alebo **Impostazioni › Rete… › Questo contest** (Nastavenia › Sieť… › Tieto preteky);
- pre všetky preteky: **Impostazioni › Rete… › Tutti i contest** (Nastavenia › Sieť… › Všetky preteky).

Nové preteky začínajú vždy vypnuté, pokiaľ ste nezvolili **Tutti i contest** (Všetky preteky).

**Čo sa posiela a komu.** Každých **n minút** (predvolene 5, od 2 do 60) odchádza správa XML `<dynamicresults>`, rovnaký formát ako v N1MM, Win-Test, DXLog a QARTest. Obsahuje:

- značku, operátorov (len značky) a klub;
- kategóriu pretekov: operátor, asistencia (ASSISTED alebo NON-ASSISTED), pásma, výkon, druh prevádzky, vysielače, stanica, čas a overlay;
- zónu CQ a ITU, sekciu alebo provinciu, prefix DXCC a lokátor;
- pre každé pásmo QSO, body a násobiče; potom súčty a skóre.

Denník sa neposiela: žiadne značky protistaníc, žiadny e-mail, žiadna adresa. Zvoľte servery:

| Server | Ako sa posiela | Účet |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST na `https://contestonlinescore.com/post/`, XML v UTF-8, overenie HTTP Basic | Bezplatný profil na contestonlinescore.com/profile: **Nominativo COSB** (Značka COSB) a **Password COSB** (Heslo COSB). Hlavná značka overí aj ostatné značky profilu. |
| **contestscope.com** (ContestScope) | Žiadne samostatné posielanie: ContestScope ukazuje skóre, ktoré prišlo na COSB | Jeho zaškrtnutie zapne COSB. Účet ContestScope slúži len na osobné zobrazenia (MY RACE, Cockpit). |
| **contest.run** (Live Score od R4WW) | POST na `http://contest.run`, rovnaké XML | Voliteľné. Bez **utente** (používateľ) a **password** (heslo) je posielanie anonymné a počas pretekov je značka čiastočne skrytá. S registrovaným používateľom (bezplatne, musí sa zhodovať so značkou v pretekoch) je skóre chránené. Zdokumentovaná adresa nie je šifrovaná. |
| **Altri server** (Ďalšie servery) | Jeden na riadok, rovnaké XML (napr. `https://hamscore.com/postxml/`), so spoločnými **Utente** (Používateľ) a **Password** (Heslo) | Podľa servera. |

Niektoré preteky majú na rôznych serveroch rôzne názvy a YA-CONTEST ich prispôsobí sám. Napríklad Contest delle Sezioni ARI sa zmení na ARI-SEZIONI. IARU R1 VHF sa zmení na VHF-REG-1 na COSB a na REG1-50, REG1-145 alebo REG1-432-UP na contest.run, podľa pásma kategórie.

**Chyby a opakovania.** Pruh ukáže upozornenie len vtedy, keď sa výsledok zmení. Upozornenia sú v taliančine: značka alebo heslo neprijaté, preteky uzavreté alebo nerozpoznané, kategória odmietnutá, server nedostupný. Bez siete, alebo keď je server dočasne mimo prevádzky, sa posielanie zopakuje po 1, 2, 4… minútach, nikdy častejšie než zvolený interval. Chyby, ktoré sa nevyriešia samy, napríklad zlé heslo alebo uzavreté preteky, sa skúšajú znova až v ďalšom intervale. Platí len posledné skóre: neodoslané medzivýsledky sa zahodia. **Ultimo invio** (Posledné odoslanie) ukazuje výsledok a **Invia ora** (Odoslať teraz) pošle hneď, s už uloženými nastaveniami.

> ℹ Poznámka: Oproti predchádzajúcim verziám prešlo posielanie na formát zdokumentovaný na contestonlinescore.com: surové XML so značkou a heslom. Predtým sa posielalo pole formulára bez overenia. Ak ste mali zapnuté **Invia il punteggio** (Odosielať skóre), voľba zostane a platí pre všetky preteky. Pri prvom štarte upozornenie pripomenie zadať značku a heslo COSB. Ak ste ho zapnuté nemali, zostane vypnuté.

> ⚠ Upozornenie: Niektoré pravidlá obmedzujú, na čo sa stanica NON-ASSISTED môže počas pretekov pozerať. ContestScope napríklad skrýva podrobnosti podľa pásiem podľa deklarovanej kategórie. Skontrolujte pravidlá pretekov.

### Záloha

**Cartella di copia (anche cloud)** (Priečinok kópie, aj cloudový): napríklad priečinok OneDrive alebo Dropbox. Denník sa kopíruje každých 10 spojení a každých 10 minút.

### Club Log

S **Invia i QSO a Club Log** (Odosielať spojenia do Club Log) ide každé práve uložené spojenie na clublog.org v pretekoch **DXpedition**; s **Anche nei contest** (Aj v pretekoch) vo všetkých pretekoch. Bez siete zostanú spojenia vo fronte a odídu, keď sa sieť vráti. Potrebné sú **E-mail**, **Password** (Heslo; lepšie «Application Password» Club Logu), **Nominativo del log** (Značka denníka; prázdne = značka stanice) a **Chiave API** (Kľúč API), ktorý Club Log vydá na žiadosť svojej podpory.

**File › Invia tutto il log a Club Log** (Súbor › Odoslať celý denník do Club Log) odošle celý denník v jednom súbore: pri prvom odoslaní alebo po dlhom výpadku siete.

### QRZ.com

**Cerca i nominativi su QRZ** (Hľadať značky na QRZ): po krátkej pauze v písaní sa pod poľom objaví meno, mesto, lokátor, QSL manažér a LoTW. Úplné údaje s predplatným XML na QRZ; bez neho len časť. **Invia i QSO al logbook QRZ** (Odosielať spojenia do logbooku QRZ; DXpedition, alebo aj v pretekoch) s **Chiave API del logbook** (Kľúč API logbooku), ktorý sa skopíruje z nastavení logbooku na qrz.com.

> ℹ Poznámka: V pretekoch, ktoré zakazujú databázy značiek (WRTC), check partial používa len už nadviazané značky, N+1 a QRZ sú vypnuté.

**LoTW a QRZ po pretekoch.** **File › Invia i QSO a LoTW e QRZ…** (Súbor › Odoslať spojenia na LoTW a QRZ…) pošle na obe služby tie spojenia z otvoreného denníka, ktoré ste ešte neodoslali. Platí pre každé preteky aj pre staničný denník. Zaškrtnite, kam odosielať, a stlačte **Invia** (Odoslať); pod každou položkou sa objaví výsledok a v denníku zostane poznačené, čo už odišlo.

- **LoTW** ide cez program **TQSL** od ARRL, ktorý musíte mať nainštalovaný so svojím certifikátom. Zvoľte **Station Location** (musí patriť k značke použitej v denníku). Heslo k certifikátu, ak je nastavené, si vyžiada TQSL.
- **QRZ.com** vyžaduje **Chiave API del logbook** (Kľúč API logbooku) z nastavení logbooku na qrz.com. Spojenia sa odosielajú po jednom, asi dve za sekundu: 1000 spojení trvá zhruba desať minút. **Ferma** (Zastaviť) odosielanie preruší; nabudúce sa pokračuje tam, kde ste skončili.

Duplicitné spojenia a spojenia označené «Non contare» (Nepočítať) sa neodosielajú. Spojenie opravené po odoslaní sa vráti medzi tie na odoslanie. **Invia di nuovo anche i QSO già inviati** (Znova odoslať aj už odoslané spojenia) začne od začiatku: QRZ a LoTW duplicity spoznajú.

### QLog

[QLog](https://github.com/foldynl/QLog) je staničný denník od OK1MLG. S **Invia i QSO a QLog** (Odosielať spojenia do QLog) (Impostazioni › Rete › QLog — Nastavenia › Sieť › QLog) ide každé zapísané QSO aj do denníka QLog, vo všetkých pretekoch (duplicitné nie). **File › Invia tutto il log a QLog** (Súbor › Odoslať celý denník do QLog) pošle celý denník a preskočí QSO, ktoré QLog už má (rovnaká značka, pásmo, druh prevádzky a minúta): dá sa to opakovať bez vytvárania duplikátov. Sú dva **spôsoby**:

- **Database (qlog.db)** (Databáza): YA-CONTEST zapisuje priamo do súboru QLog. Prázdny **File qlog.db** (Súbor qlog.db) = predvolený: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Prehľadávať…) pre iný súbor. Pred zápisom YA-CONTEST skontroluje verziu schémy denníka (vyskúšané do 45) a potrebné stĺpce: ak ich nerozpozná, nezapíše a oznámi to. So zapnutou **Copia di sicurezza** (Záložná kópia) pred prvým zápisom v každej relácii skopíruje qlog.db vedľa originálu (`qlog.db.yacontest-data-ora.bak`, uchováva sa posledných 5). **Prova** (Skúška) otvorí súbor len na čítanie a ukáže jeho schému.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST posiela každé QSO tak, ako ho posiela WSJT-X, na **Indirizzo UDP di QLog** (UDP adresa QLog) (predvolene 127.0.0.1:2237; v QLog: Nastavenia › WSJT-X). Je to najbezpečnejší spôsob, kým je QLog otvorený: QLog zapíše QSO sám, so svojím profilom stanice. Ak aj YA-CONTEST prijíma z WSJT-X na 2237, zmeňte jeden z dvoch portov.

Čo prechádza: značka, dátum a čas, frekvencia, pásmo, druh prevádzky a poddruh, reporty, odoslaná a prijatá výmena (STX/SRX a STX_STRING/SRX_STRING), lokátor a vzdialenosť, ak sú, CONTEST_ID (názov pretekov v Cabrillo), operátor, značka a lokátor stanice, krajina DXCC, kontinent, zóny CQ a ITU (z cty.dat), výkon, poznámka. Polia ADIF bez stĺpca v QLog (ako úplná výmena YA-CONTEST) idú do poľa QLog «fields» a znova vychádzajú v jeho exportoch ADIF.

> ⚠ Upozornenie: Pri spôsobe Database a otvorenom QLog sú QSO v súbore hneď, ale tabuľka denníka v QLog sa sama neobnoví: QLog tabuľku znova načíta, keď zmeníte filter alebo hľadáte, keď zapíšete QSO v QLog alebo po reštarte. YA-CONTEST zapisuje len nové riadky a nikdy sa nedotkne riadkov QLog: **opravy a mazania urobené v YA-CONTEST sa do QLog nedostanú** (ani jedným spôsobom); treba ich zopakovať v QLog.

## 14. Exporty a odoslanie denníka

Ponuka **File › Esporta** (Súbor › Exportovať):

| Položka | Súbor |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = deň prvého spojenia), Cabrillo 3 s hlavičkou a kategóriou pretekov, deklarovaným skóre a QTC |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | jeden súbor na pásmo (REG1TEST), nikdy rôzne pásma v tom istom súbore: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, vo zvolenom priečinku; druh prevádzky každého spojenia v SSB/CW sa odvodí z oboch reportov (2 číslice = fónia, 3 číslice = CW): 1 SSB, 2 CW, 3 vysielané SSB a prijaté CW, 4 vysielané CW a prijaté SSB. Pri zmiešanom spojení stačí opraviť prijatý report |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (štítky QSL, CSV na tlač) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (súhrn skóre) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: spojenia, body a násobiče po pásmach, duplicitné, QTC, ODX, skóre |

Zvláštnosti Cabrillo podľa propozícií:

- LOCATION: štát alebo sekcia pre USA a Kanadu, «DX» pre ostatných; pre ARI Sezioni a 40/80 kód ASC (alebo NM);
- RST v súťažnom kóde len vtedy, keď to preteky určujú;
- prijaté poradové číslo trojmiestne («7» → «007»);
- referencie IOTA v tvare s pomlčkou (EU-031) v pretekoch s poľom IOTA;
- stĺpec vysielača pre WRTC a multi-two;
- CQ WW RTTY: «DX» pre stanice mimo USA a Kanady; IOTA: CATEGORY-DXPEDITION.

**Import.** **File › Importa › Log Cabrillo o ADIF…** (Súbor › Importovať › Denník Cabrillo alebo ADIF…) pridá spojenia do otvorených pretekov, pričom preskočí už existujúce (rovnaká značka, pásmo, druh prevádzky a čas). V pretekoch WAE sa z Cabrilla (aj z N1MM) načítajú aj **QTC**, prijaté i odoslané, bez opakovania tých, ktoré už v denníku sú. **File › Importa › Definizione di contest N1MM (.udc)…** (Súbor › Importovať › Definícia pretekov N1MM (.udc)…) pridá preteky (uložené v `contest` v profile): skontrolujte body a násobiče, UDC ich neopisuje všetky.

Denník sa usporiadateľovi odosiela cez jeho web alebo e-mailom, s exportovaným súborom Cabrillo (alebo EDI).

### Príprava denníkov EDI na odoslanie

**File › Prepara i log EDI per l'invio…** (Súbor › Pripraviť denníky EDI na odoslanie…) hneď zapíše jeden súbor EDI pre každé nadviazané pásmo do `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (pomocou **Cambia cartella…** (Zmeniť priečinok…) zvolíte iný), k tomu správu `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, a skontroluje ich tak, ako to robia vyhodnocovacie roboty (robot IARU/ARI, VHFcc, správy UBN). Hore súhrn po pásmach: spojenia, duplicitné, body, skóre, ODX, sekcia a kategória. Pod ním upozornenia, pásmo po pásme a najprv chyby: chýbajúce, neplatné alebo štvorznakové lokátory; lokátor odlišný od lokátora v databázach (call history, MasterVHF, CALL3, vhf.csv: zobrazia sa oba) alebo od lokátora, ktorý tá istá stanica dala na inom pásme; lokátor zhodný s vaším; kmitočet mimo pásma súboru; neoznačené duplicitné spojenia; spojenia mimo dátumov alebo dlhšie ako trvanie pretekov; RST a poradové čísla chýbajúce, nečíselné, opakované alebo s medzerami; kód druhu prevádzky, ktorý nesúhlasí s RST; neplatné značky; neúplná hlavička (PCall, PWWLo, PSect, PBand, RName, e-mail v RHBBS, operátori pri viacerých operátoroch, TName); prepočítané body, súčty a ODX; nezvyčajné vzdialenosti na mikrovlnách. V Európe sa lokátor počas pretekov nemení: spojenie odoslané s iným lokátorom alebo súbory rôznych pásiem s rôznym PWWLo sú chyby. Klik na upozornenie vyberie spojenie v denníku (dvojklik na denník na opravu); potom **Ricontrolla e riscrivi** (Znova skontrolovať a prepísať). Ak nie je zvolená sekcia propozícií, okno to oznámi a **Dati e categoria…** (Údaje a kategória…) ju nechá zvoliť. **Apri cartella** (Otvoriť priečinok) ukáže súbory pripravené na nahratie na web pretekov.

Kontrola hlási aj: značku nikdy nevidenú a takmer rovnakú ako známu z rovnakého lokátora, lokátor iný než zvyčajný pri stanici, značky dlhšie ako 14 znakov, riadky nad 75 znakov, písmená s diakritikou, opakované alebo poprehadzované položky v hlavičke.

### Štatistiky a kontrola denníkov

**Súbor › Štatistiky a kontrola denníkov…** vytvorí webové stránky na zverejnenie: skóre, QSO za hodinu a po pásmach, kontinenty, násobiče, krajiny a zväčšiteľnú mapu s krajinami DXCC, call area, štvorcami a skupinami IOTA. V pretekoch s lokátorom sú aj vzdialenosti a najvzdialenejšie spojenia. Stránky sa otvoria aj bez internetu a dajú sa bez zmeny skopírovať na akýkoľvek web.

**Otvorené preteky**: stránka vášho denníka.

**Priečinok s denníkmi**: denníky Cabrillo, EDI alebo `.yalog` viacerých staníc, napríklad tie, ktoré dostal usporiadateľ pretekov. Program rozpozná preteky, prepočíta skóre a každé spojenie hľadá v denníku protistanice. Možné výsledky:

| Výsledok | Význam |
|---|---|
| potvrdené | oba denníky súhlasia |
| nedá sa overiť | druhá stanica denník neposlala: spojenie platí |
| chybná značka | spojenie je v denníku stanice s takmer rovnakou značkou: zrušené |
| chybný kód | zapísaný kód nie je ten, ktorý bol vyslaný: zrušené |
| nie je v druhom denníku | druhá stanica denník poslala, ale spojenie v ňom nie je: zrušené |
| iné pásmo | obe stanice ho zapísali na rôzne pásma: zrušené |
| iný čas | oba časy sa príliš líšia: spojenie platí, s upozornením |
| neprípustné | mimo času, neplatné pásmo alebo nedovolené propozíciami: zrušené |

Povolený rozdiel času a pokuta sa volia v okne. RST sa neporovnáva. Riadky QTC z WAE sa krížovo nekontrolujú. Poradie je výpočet programu, nie oficiálny výsledok pretekov.

**Porovnanie 2–4 denníkov z tých istých pretekov**: stránka so skóre a QSO hodinu po hodine, QSO a násobičmi podľa pásiem, prestávkami a stanicami, s ktorými pracoval len jeden z nich. Pri každej stanici vypíše zmeškané násobiče s časom a značkou toho, kto ich urobil. Hodia sa aj vaše denníky z rôznych rokov. Stránka obsahuje spojenia zo všetkých porovnávaných denníkov: zverejnite ju len so súhlasom ich autorov.

Pod mapou každej stanice ukazuje **Prehrať preteky** spojenia v poradí, ako pribúdali; posuvníkom sa prejde na presný čas.

V pretekoch CW kontrola vypisuje aj najčastejšie zle prijaté znaky, napríklad 5 zapísané ako H: každý má svoje v súkromnej správe, súhrnné sú na úvodnej stránke.

Výsledok sa uloží do `Documenti/YA-CONTEST/statistiche`: priečinok `sito` je na zverejnenie; priečinok `rapporti-privati` obsahuje pre každú stanicu súbor s jej chybami a **nesmie sa zverejniť**: každému sa posiela jeho súbor. Na stránkach nie sú mená, e-maily, adresy ani presné lokátory stanice, len štvorec (JN70).

Skupiny IOTA sa na mape objavia, ak ste stiahli zoznam (**Nastavenia › Databázy**): vyplnené sú nadviazané na zvolenom pásme, len s obrysom nadviazané na iných pásmach. Do stránok sa dostanú len nadviazané skupiny, nie celý zoznam.

To isté bez okien, z príkazového riadka:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

Prvý príkaz potrebuje len `--statistiche`, druhý dva denníky; zvyšok sa dá vynechať.

## 15. Nastavenia, okno po okne

### Stanica (Stazione)

| Pole | Čo robí |
|---|---|
| Nominativo (značka) | vaša značka |
| Locatore (6 caratteri) (lokátor, 6 znakov) | pre vzdialenosti, azimuty a VKV preteky |
| Zona CQ, Zona ITU (zóna CQ, zóna ITU) | odvodené zo značky (cty.dat) pri každej zmene; meňte ich len vtedy, ak vysielate z inej zóny |
| Sezione / stato (ARRL, RAC…) (sekcia / štát) | štát alebo sekcia pre USA a Kanadu; všetci ostatní «DX», vyplní sa samo |
| Provincia (provincia) | skratka provincie (napr. NA): ARI DX, 40/80, talianske preteky |
| Codice ASC Sezione ARI (kód ASC sekcie ARI) | napr. C08: ide do poľa LOCATION pre ARI Sezioni a 40/80; prázdne = nečlen (NM) |
| Club e numero socio (klub a členské číslo) | pre klubové preteky (napr. INORC 123, MF 456); prázdne = poradové číslo |
| Riferimento IOTA (referencia IOTA) | len ak vysielate z ostrova (napr. EU-031) |
| Potenza (W) (výkon, W) | |
| Antenna (anténa) | |

Po OK sa preteky znova otvoria a body sa prepočítajú.

### Transceiver, kľúčovač a zvuk (Radio, keyer e audio)

**Radio (CAT con Hamlib)** (Transceiver, CAT cez Hamlib)

| Pole | Predvolené | Čo robí |
|---|---|---|
| Collegamento (pripojenie) | nessuna radio | kapitola 10 |
| Radio (transceiver) | | model zo zoznamu Hamlib |
| Porta COM del CAT (port COM pre CAT) | | len pre port COM/USB |
| Indirizzo IP della radio (IP adresa transceivera) | | len pre sieť LAN |
| Porta di rete (sieťový port) | 0 | 0 = štandardný (Icom 50001, Kenwood 60000) |
| Utente della radio (používateľ transceivera) | | Icom: používateľ z ponuky Sieť transceivera; Kenwood: správca alebo používateľ KNS |
| Password della radio (heslo transceivera) | | |
| Audio dalla rete (zvuk zo siete) | vypnuté | príjem a vysielanie zvuku cez LAN |
| Account Kenwood (účet Kenwood) | správca | nezaškrtnuté = registrovaný používateľ KNS (TS-990S má len jeden účet) |
| Velocità (rýchlosť) | 19200 | modulačná rýchlosť portu CAT |
| Porta condivisa (ponte interno) (zdieľaný port, interný mostík) | zapnuté | nutné, keď sú CAT, PTT a kľúčovanie na tom istom porte |
| Indirizzo rigctld (adresa rigctld) | 127.0.0.1:4532 | |
| Cartella di Hamlib (priečinok Hamlib) | prázdne | prázdne = libhamlib v priečinku programu a v štandardných cestách |

**Trasmissione** (Vysielanie)

| Pole | Predvolené | Čo robí |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (oneskorenie PTT → CW, ms) | 50 | 0–1000 |
| Ritardo PTT → RTTY (ms) (oneskorenie PTT → RTTY, ms) | 150 | 0–2000 |
| Coda del PTT (ms) (dobeh PTT, ms) | 30 | 0–2000 |
| Porta PTT (DTR/RTS) (port PTT) | prázdne | kapitola 10 |
| Manipolazione CW (kľúčovanie CW) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (port CW / Winkeyer) | prázdne | prázdne = port PTT, ak je PTT na DTR/RTS iného portu (rozhranie s dvoma linkami: DTR = CW, RTS = PTT), inak port CAT |
| Velocità CW (WPM) (rýchlosť CW) | 28 | 10–60; potom sa mení klávesmi PgUp/PgDn |
| Peso del CW (váha CW) | 50 | 25–75 |
| Audio e PTT via TCI (zvuk a PTT cez TCI) | vypnuté | SunSDR / ExpertSDR: hlasové správy, AFSK a TUNE v RTTY cez TCI, vrátane PTT |
| Indirizzo TCI (host:porta) (adresa TCI) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE, sekundy) | 5 | 1–60 |
| Numeri tagliati in CW (skrátené čísla v CW) | solo 5NN | «solo 5NN» (len 5NN), «5NN, 0 → T», «5NN, 0 → T, 9 → N» v odosielanom poradovom čísle (napr. 001 → TT1) |
| Trasmissione RTTY (vysielanie RTTY) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (port FSK) | prázdne | kapitola 8 |
| Tono mark (Hz) (tón mark, Hz) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Filtri della radio** (Filtre transceivera)

| Pole | Predvolené | Čo robí |
|---|---|---|
| Filtro per ogni modo (filter pre každý druh prevádzky) | zapnuté | pri každej zmene druhu prevádzky sa na transceiveri nastaví filter pre tento druh prevádzky |
| CW, stretto / largo (Hz) (CW, úzky / široký, Hz) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, úzky / široký, Hz) | 250 / 500 | 200–3000, okolo tónov |
| SSB, stretto / largo (Hz) (SSB, úzky / široký, Hz) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (Príjem CW)

| Pole | Predvolené | Čo robí |
|---|---|---|
| Decodificatore CW (dekodér CW) | zapnuté | text CW zo zvukového vstupu |
| DeepCW | zapnuté, kde je k dispozícii | zosivené, ak chýba model alebo ONNX Runtime (balík Windows 7) |
| Numeri abbreviati (skrátené čísla) | zapnuté | v prijatom poradovom čísle N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (CW filter transceivera, Hz) | 500 | šírka použitá, keď transceiver svoju šírku neoznamuje: dekodér v nej hľadá a vodopád ju zobrazuje |
| Pitch CW (Hz) (výška tónu CW, Hz) | 600 | výška tónu CW pri príjme nastavená na transceiveri |
| Nominativo dal decodificatore (značka z dekodéra) | zapnuté | v S&P ide rozpoznaná značka sama do prázdneho poľa; v RUN sa len navrhne |
| Decodifica guidata da MASTER.SCP e call history (dekódovanie riadené podľa MASTER.SCP a call history) | zapnuté | značky z dekodéra a zo skimmerov (CW a RTTY) porovnané s MASTER.SCP, call history, denníkom a band map; neisté s «?», prijatý text sa nikdy neprepisuje |
| Skimmer audio (banda passante del ricevitore) (zvukový skimmer, priepustné pásmo prijímača) | zapnuté | dekóduje naraz všetky CW vnútri filtra transceivera a vloží ich do band map (SKM) |
| Canali dello skimmer audio (kanály zvukového skimmera) | 8 | signály dekódované naraz (1–16) |
| SNR minimo dello skimmer audio (dB) (minimálny SNR zvukového skimmera, dB) | 10 | 4–30; nižší = viac slabých signálov, ale viac chýb |

**Audio** (Zvuk): **Ingresso (dalla radio)** (Vstup, z transceivera) a **Uscita (verso la radio)** (Výstup, do transceivera), predvolene predvolené zvukové karty. Potom **potlačenie šumu v SSB** (RNNoise, predvolene vypnuté), **Uscita per l'ascolto** (výstup na počúvanie: slúchadlá alebo reproduktory **PC**; vyčistený zvuk je počuť len tam, nie z rádia), **Miscela** (zmes, 70 %) a **Riserva audio** (zvuková rezerva, 30 ms): kapitola 9.

**Schermo** (Obrazovka): **Disegno software** (Softvérové vykresľovanie) pri čiernom okne, blikaní alebo zamŕzaní so starými ovládačmi grafiky; platí od ďalšieho spustenia.

**Amplificatore** (Zosilňovač): Modello (model), Porta COM dell'ampli (port COM zosilňovača), Velocità (rýchlosť; 0 = štandardná pre model), Indirizzo IP (IP adresa; sieťový zosilňovač; prázdne = port COM), Porta di rete (sieťový port; 0 = štandardný), Banda automatica (automatické pásmo; predvolene zapnuté).

**SO2R (dispositivo OTRSP)** (SO2R, zariadenie OTRSP): Dispositivo (zariadenie; predvolene žiadne), Porta COM del dispositivo (port COM zariadenia), Velocità (rýchlosť; 9600), Cuffie (slúchadlá; predvolene len transceiver s fokusom), Banda al dispositivo (pásmo do zariadenia; vypnuté) a tlačidlo **Prova manuale…** (Ručná skúška…). Podrobnosti v kapitole 10, «SO2R: zariadenie OTRSP».

**Anténne rotátory**: samostatné okno (**Nastavenia › Anténne rotátory…**) s kartou Možnosti a štyrmi kartami Rotátor (kapitola 10).

### Sieť (Rete)

| Sekcia | Polia |
|---|---|
| Cluster / RBN / skimmer | Cluster (zoznam alebo vaša adresa), Indirizzo tuo n. 1 e n. 2 (vaša adresa č. 1 a č. 2), Connetti all'avvio (pripojiť pri spustení) |
| Altri programmi (ostatné programy) | Messaggi UDP come N1MM, Destinazione e RadioInfo subito oltre (Hz) (správy UDP ako v N1MM, cieľ a RadioInfo hneď nad, Hz); WSJT-X / JTDX / MSHV / NBMODES, Porta UDP (port UDP), Indirizzo multicast (adresa multicast) |
| Punteggio online (online skóre) | Questo contest (tieto preteky), Tutti i contest (všetky preteky), Ogni (minuti) (každých, minút), contestonlinescore.com s Nominativo a Password COSB (značka a heslo COSB), contestscope.com, contest.run s Utente a Password (používateľ a heslo), Altri server (ďalšie servery) s Utente a Password, Ultimo invio (posledné odoslanie) a Invia ora (odoslať teraz) |
| Backup (záloha) | Cartella di copia (priečinok kópie) |
| Club Log | Invia i QSO (odosielať spojenia), Anche nei contest (aj v pretekoch), E-mail, Password (heslo), Nominativo del log (značka denníka), Chiave API (kľúč API) |
| QRZ.com | Cerca i nominativi (hľadať značky), Utente (používateľ), Password (heslo), Invia i QSO al logbook (odosielať spojenia do logbooku), Anche nei contest (aj v pretekoch), Chiave API del logbook (kľúč API logbooku) |
| QLog | Invia i QSO a QLog (odosielať spojenia do QLog), Metodo (spôsob: Database alebo UDP), File qlog.db (súbor qlog.db) a Sfoglia (prehľadávať), Copia di sicurezza (záložná kópia), Schemi più recenti (novšie schémy), Indirizzo UDP di QLog (UDP adresa QLog), Prova (skúška) |
| Multi-operatore (viac operátorov) | Collega più postazioni (prepojiť pracoviská), Questa postazione (toto pracovisko), Nome (názov), Indirizzo della principale (adresa hlavného), Porta TCP (port TCP), Parola segreta (tajné heslo), Regole di trasmissione (pravidlá vysielania), Trasmettitore (vysielač) |

Význam polí je opísaný v kapitolách 11, 12 a 13.

### Makrá a hlasové správy (Macro e messaggi vocali)

Sekcie **Macro CW** (Makrá CW) a **Macro RTTY** (Makrá RTTY) (každá 12 riadkov; v sekcii RTTY aj **A capo automatico**, automatický nový riadok) a **Fonia (SSB)** (Fónia, SSB): kapitoly 6 a 9. Okno sa otvorí aj pravým tlačidlom myši na tlačidle F.

### Ponuky v skratke

| Ponuka | Položky |
|---|---|
| File (Súbor) | Nové preteky, Otvoriť denník, Otvoriť priečinok denníkov; **Esporta** (Exportovať: Cabrillo, ADIF, EDI, CSV, štítky QSL, prehľad); **Importa** (Importovať: denník Cabrillo alebo ADIF, definícia N1MM, makrá N1MM); Odoslať celý denník do Club Log; Odoslať celý denník do QLog; Pripraviť denníky EDI na odoslanie; Kontrola propozícií; Koniec (Alt+E); Štatistiky a kontrola denníkov |
| Modifica (Úpravy) | Vrátiť poslednú zmenu denníka (Ctrl+Maiusc+Z); Upraviť vybrané alebo posledné spojenie (Ctrl+Maiusc+S); Zmazať vybrané spojenie (Canc); Nepočítať / znova počítať vybrané spojenie (X-QSO); Poznámka k rozpracovanému spojeniu (Alt+N) |
| Visualizza (Zobraziť) | Násobiče podľa pásma a druhu prevádzky (Ctrl+M); Hodiny činnosti a prestávky (Ctrl+O); Priebeh rate (Ctrl+R); Skóre (Alt+S); Zobraziť/skryť band map (Ctrl+A); Panadapter (SDRplay / IC-7610); Filter transceivera úzky / široký (Ctrl+Shift+F); Mapa vo VKV pretekoch áno/nie; Riadky denníka (všetky, posledných 5, 10, 15, 20); Rozloženie panelov; Písma a veľkosť; **Tema** (Motív: šesť motívov NBMODES plus Arancione, Verde a Rosso); Otvorenia pásiem (zo spotov); Kde ma počuť (RBN) |
| Impostazioni (Nastavenia) | Stanica; Údaje a kategória týchto pretekov; Transceiver, kľúčovač a zvuk; Sieť; Makrá a hlasové správy (s tlačidlom pre priečinok `voce`); **Banche dati** (Databázy: stiahnuť cty.dat a MASTER.SCP, otvoriť priečinok `dati`, zoznam IOTA: stránka na stiahnutie a priečinok, znova načítať databázy) |
| Aiuto (Pomocník) | Používateľská príručka (Maiusc+F1; hľadanie v texte Ctrl+F, ďalší výskyt F3), Príručka v PDF, Klávesové skratky (Alt+H); Zmenené propozície, Skontrolovať propozície teraz; Aktualizácie programu (Skontrolovať teraz, Nainštalovať teraz, automatická kontrola, inštalácia pri zatvorení, skúšobné verzie); diagnostický súbor; Informácie a poďakovanie; Podrobný záznam |

## 16. Klávesové skratky

| Kláves | Čo robí |
|---|---|
| Enter | ESM alebo uloženie v štýle CT (kapitola 5); po kliknutí do denníka sa vráti do poľa značky |
| Ctrl+Enter | uloží, aj keď pole neprejde kontrolou |
| Medzerník, Tab | ďalšie pole (preskočí už vyplnené RST) |
| Shift+Tab | predchádzajúce pole |
| Ins | jeho značka + súťažný kód (vo fónii F5 + F2) |
| + | štýl CT: F3 (TU) a uloží |
| F1–F12 | makrá CW/RTTY alebo hlasové správy |
| Esc | zastaví vysielanie (aj TUNE a front hlasových správ), nech je fokus kdekoľvek |
| Ctrl+F1 / Ctrl+F2 | ďalší / predchádzajúci druh prevádzky z tých v pretekoch (ako QARTest) |
| Alt+F1 / Alt+F2 | ďalšie / predchádzajúce pásmo z tých v pretekoch |
| Alt+F9 / Alt+F10 | rýchlosť CW −2 / +2 WPM |
| Ctrl+T | tune (len v CW) |
| Ctrl+Home / Ctrl+End | prvé / posledné QSO v denníku |
| Alt+E | ukončí program |
| Ctrl+A | zobrazí alebo skryje mapu pásma / cluster |
| Ctrl+O | hodiny činnosti a prestávky (kapitola 5) |
| Ctrl+B / Ctrl+Shift+B | natočí rotátory pásma k stanici / zastaví všetky rotátory |
| Ctrl+Shift+F | filter transceivera úzky / široký v CW, RTTY a SSB (kapitola 10) |
| Ctrl+Shift+N | potlačenie šumu v SSB (RNNoise) zapnuté / vypnuté; počuť ho len v slúchadlách pripojených k PC (kapitola 9) |
| Alt+F3 | spot do clustera pre značku v poli (alebo pre posledné QSO) |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: vlastná značka na aktuálnej frekvencii (overte, či to podmienky dovoľujú) |
| Alt+T | príkaz pre cluster |
| Alt+N | poznámka k prebiehajúcemu QSO (zostane v denníku) |
| Ctrl+Shift+S | upraví vybrané alebo posledné QSO (odoslané poradové číslo) |
| Alt+R / Alt+S / Alt+Z / Alt+M | prenesie do popredia panel Punti (body) (rate, súhrn, zóny, násobiče) |
| Ctrl+R | okno «Andamento del rate» (Priebeh rate) (QSO za hodinu, najlepších 60/10 minút, odhad, cieľ) |
| Ctrl+M | okno násobičov podľa pásma a druhu prevádzky |
| Alt+W | vymaže riadok zadávania |
| Alt+U | RUN / S&P |
| Ctrl+Shift+Z | vráti poslednú zmenu denníka |
| Ctrl+Z | relácia QTC (preteky WAE): príjem, potom vysielanie, potom zatvorená |
| Alt+Q | okno QTC vo WAE: príjem, alebo odoslanie série mimo Európy |
| Shift+Alt+Q | požiada o «QTC?» v CW alebo RTTY |
| Ctrl+K, Alt+K | v CW CW klávesnica; v RTTY pole voľného textu |
| Ctrl+↑ / Ctrl+↓ | predchádzajúci / ďalší spot, ktorý nie je duplicitný ani skrytý filtrami (prepne do S&P; nie počas vysielania) |
| PgUp / PgDn | rýchlosť CW ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotátor na stanicu |
| Alt+Shift+L | rotátor, dlhá cesta |
| Delete (v denníku) | zmaže vybrané spojenie |
| Alt+H | okno klávesových skratiek (aj **Aiuto › Tasti rapidi**, Pomocník › Klávesové skratky) |

**Comandi nel campo nominativo** (Príkazy v poli značky) (ako v QARTeste: napíšu sa a potvrdia Enterom):

| Príkaz | Účinok |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | zmení druh prevádzky |
| BM | zobrazí alebo skryje mapu pásma (= Ctrl+A) |
| RPT / NORPT | automatické CQ zapnuté / vypnuté: so zapnutým RPT v režime RUN spustí F1 (alebo Enter s prázdnym poľom) CQ, ktoré sa samo opakuje po pauze 3 s od konca správy; zastaví sa, len čo napíšete značku, klávesom Esc, iným makrom, prechodom do S&P alebo príkazom NORPT |
| RPTn | ako RPT s pauzou n sekúnd (napr. RPT5), ktorá zostane ako nastavenie |
| CWABBREV alebo CWA | skrátené číslice v poradovom čísle CW, každý príkaz prejde na ďalší krok: žiadne → 0 = T → 0 = T a 9 = N |
| NOCWABBREV alebo NOCWA | poradové číslo CW číslicami (599 zostáva 5NN) |
| LEADINGZERO alebo LZ / NOLEADINGZERO alebo NOLZ | poradové číslo CW s úvodnými nulami alebo bez nich (001 / 1) |
| IMPORTCAB | importuje denník Cabrillo alebo ADIF |
| RUN / MULT | viac operátorov: tento počítač je RUN (TX1) alebo MULT (TX2) |
| OPON | zmení aktuálneho operátora (zapisuje sa do QSO) |
| CLEARLOG | zmaže všetky QSO denníka potom, čo na potvrdenie napíšete CANCELLA |
| SAVELOGX | kópia denníka do koreňa jednotky X (len Windows), napr. SAVELOGE |
| číslo | QSY: frekvencia v kHz (alebo len kHz v rámci aktuálneho pásma) |

| Myš | Kde | Čo robí |
|---|---|---|
| kliknutie / pravé tlačidlo | tlačidlo druhu prevádzky | ďalší druh prevádzky (na KV aj RTTY) / všetky druhy prevádzky |
| pravé tlačidlo | tlačidlo F | otvorí makro tohto klávesu |
| kliknutie | pásmo v páse | QSY na toto pásmo |
| kliknutie / Ctrl+kliknutie | stav zosilňovača | OPER/STBY / reset poplachov |
| dvojklik | riadok denníka | úprava spojenia |
| kliknutie | značka v Check partial | do poľa značky |
| kliknutie | spot | QSY, značka, S&P |
| kliknutie / Shift+kliknutie / pravé tlačidlo | Testo ricevuto (prijatý text) | značka / súťažný kód / písmená ↔ číslice |
| pravé tlačidlo | Prijatý text v CW alebo mimo slov v RTTY | ponuka «Vymazať text» |
| pravé tlačidlo | mapa pásma | odoberie spot pod myšou, spoty z pásma alebo všetky |
| kliknutie na − a +, koliesko | rýchlosť CW vedľa TUNE | ±1 WPM |
| kliknutie, koliesko | vodopády | kapitoly 7 a 8 |

## 17. Propozície: mesačná kontrola a priložené preteky

### Priložené preteky

Definície sú 303 súborov JSON v `data/contests/`; úplný zoznam s kódom Cabrillo, druhmi prevádzky a stavom pravidiel je v `docs/CONTEST.md`. Každá definícia vychádza z oficiálnych propozícií; tie označené «da verificare» (na overenie; asi päťdesiat) treba pred pretekmi porovnať s propozíciami. Zoznamy prípustných hodnôt (provincie, štáty, sekcie, grófstva…) sú v `data/lists/`; do toho istého priečinka možno pridať súbory `.sec` z N1MM a `.mlt` z QARTest.

### Mesačná kontrola

Raz za mesiac, dve minúty po spustení a bez rušenia, program stiahne oficiálne stránky propozícií (301 pretekov má adresu) a porovná ich s minulou kontrolou. Prvá kontrola len zaznamená východiskový stav.

- **Aiuto › Controlla adesso i regolamenti** (Pomocník › Skontrolovať propozície teraz): kontrola hneď (niekoľko minút).
- **Aiuto › Regolamenti cambiati…** (Pomocník › Zmenené propozície…): dátum poslednej kontroly a preteky, ktorých stránka sa zmenila; kliknutie na riadok otvorí oficiálnu stránku. Propozície znova skontrolujte a v prípade potreby aj body a násobiče.

Ak sú nejaké propozície zmenené, oznámi to správa v spodnej lište.

## 18. Problémy a diagnostické súbory

### Chyby

Chyby sa zapisujú do `errori.log` v priečinku `diagnosi` profilu (**Aiuto › Apri cartella della diagnosi**, Pomocník › Otvoriť priečinok diagnostiky). Nad 2 MB sa súbor zmení na `errori.log.1` a otvorí sa nový.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Pomocník › Vytvoriť diagnostický súbor pre vývojárov…) uloží zip na zvolené miesto, s obsahom:

- `sistema.txt`: verzia, systém, procesory, AVX2, zvuk, DeepRTTY, DeepCW, preteky, spojenia, databázy, transceiver;
- `errori.log` (a `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: nastavenia bez hesiel, kľúčov, e-mailov, používateľov a adries.

Nič sa neodosiela samo: zip pošlete sami, ak chcete.

### Podrobný záznam

**Aiuto › Registro dettagliato › Acceso** (Pomocník › Podrobný záznam › Zapnuté) zapisuje do `dettaglio.log` (priečinok `diagnosi`), čo program robí, s časmi a chybami. Predvolene je vypnutý: zapnite ho, zopakujte problém a vytvorte diagnostický súbor. V tej istej ponuke vyberiete témy (rádio, zvuk, sieť, panadaptér, preteky) a záznam vymažete.

Téma **Všetky spoty a band map** zapisuje každý riadok z clustera, zahodené spoty s dôvodom, presunuté stanice, značky SSB? a kliky. Riadkov je veľa: ak ich netreba, vypnite ju.

Časy sú v UTC a rovnaké riadky krátko po sebe sa počítajú. Zostávajú najviac 4 súbory po 5 MB. Heslá, kľúče a e-maily sa odstránia a lokátor sa skráti na 6 znakov; volacie značky a odvysielané správy zostávajú.

Ak sa program neotvorí, spustite ho s `--verboso`: zaznamenáva všetko od prvého okamihu, iba pri tomto spustení. Modul VHF zapisuje do `dettaglio-vhf.log`.

### Časté problémy

| Problém | Čo robiť |
|---|---|
| «Hamlib non trovata» (Hamlib sa nenašiel) | Windows: Hamlib je v balíku; Linux: nainštalujte `libhamlib4`; macOS: Hamlib z Homebrew; alebo zadajte **Cartella di Hamlib** (priečinok Hamlib) |
| «La porta del CAT è aperta da Hamlib» (port CAT je otvorený Hamlibom) | zapnite **Porta condivisa (ponte interno)** (zdieľaný port, interný mostík), aby ste mohli používať DTR/RTS na tom istom porte |
| sériový port sa v Linuxe neotvorí | pridajte používateľa do skupiny `dialout` |
| RTTY v FSK nevysiela | skontrolujte port a linku FSK, alebo zvoľte AFSK |
| «WSJT-X non collegato» (WSJT-X nepripojený) | port 2237 používa iný program: použite adresu multicast 224.0.0.1 |
| dekodér CW nie je k dispozícii | zvukový vstup môže byť obsadený: program to skúsi 5-krát; skontrolujte zvukový **Ingresso** (vstup) |
| čierne okno, blikanie, zamŕzanie | **Disegno software** (softvérové vykresľovanie) v Radio, keyer e audio; alebo spustite s `--render=software` (alebo `--render=wgl` pre OpenGL) |
| PC je s dekodérom C pomalé | odľahčený režim sa sám zapne na PC bez AVX2 s 1–2 procesormi; premenná `YA_DEEPRTTY=low` ho vynúti, `full` ho vypne |
| «Nessuna banca dati» (žiadna databáza) | skopírujte Master.dta, MASTER.SCP alebo call history do priečinka `dati`, alebo stiahnite MASTER.SCP z ponuky |
| «Cluster non collegato» (cluster nepripojený) | zvoľte uzol a zapnite **Connetti all'avvio** (pripojiť pri spustení); potrebná je značka v Stazione |

### Skúšky bez transceivera

Premenné prostredia `YA_RTTY_WAV` a `YA_CW_WAV` s cestou k súboru WAV nahradia zvuk z transceivera, v reálnom čase a v slučke: slúžia na skúšanie dekodérov RTTY a CW bez transceivera.

## 19. Licencia a poďakovania

YA-CONTEST je slobodný softvér: GNU General Public License v3.0 alebo novšia (súbor `LICENSE`). Bez akejkoľvek záruky. Autor: IC8TEM.

| Časť | Poďakovania |
|---|---|
| Jadro RTTY | IonoTTY od OK2ZAW (GPL-3) |
| Dekodér C | DeepRTTY od e04, spúšťaný ako v IonoSpotter |
| Dekodér a vodopád CW | CWKey od IZ0JNY (GPL-3), spoluvývoj IC8TEM; paleta z IP-TRX-CTRL od IC8TEM |
| DeepCW | sieť od e04 (deepcw-engine, MIT), prevod do C# IZ0JNY, s ONNX Runtime (MIT, Microsoft) |
| CAT a rotátory | Hamlib (LGPL-2.1) |
| Rotátory a CALL3 | nápady a ovládače z YA-ROT od IC8TEM |
| Sieťové Icomy | prevzaté z wfview (GPL-3), ktorý vychádza z kappanhang (HA2NON, ES1AKOS, W6EL) |
| Spektroskop Kenwood a Yaesu | príručky príkazov Kenwood; formáty (len údaje) z wfview a n1mm-scope-bridge od N0RC (GPL-3), Yaesu_ACC_Spectrum od MM5AGM (GPL-3), open890 a ts890-n1mm-spectrum od G4IVV (MIT) |
| Vzdialená stanica IP-TRX-CTRL | protokol, šifrovanie, párovanie, kodek a spektroskop Icom prevzaté z IP-TRX-CTRL od IC8TEM (AGPL-3.0, autor ho v YA-CONTEST znova použil pod GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), z libopus od Xiph.Org a ďalších |
| Italab | z PC Controller 1K od IC8TEM |
| Poďakovanie | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Zvuk | miniaudio |
| Potlačenie šumu v SSB | RNNoise 0.1.1 od Jean-Marc Valin, Xiph.Org a Mozilla (BSD-3-Clause, súbor `RNNOISE-BSD.txt`) |
| Krajiny | cty.dat od AD1C (country-files.com) |
| Zóny CQ a ITU | HB9HIL/hamradio-zones-geojson (MIT) |
| Mapa štatistík | pobrežia a hranice Natural Earth (voľné dielo); štýl mapy a call area z YA-PROP od IC8TEM (GPL-3), oblasti odvodené z webu Tima Makinsa EI8IC |
| Odosielanie do QLog | formát databázy a správ UDP odvodený z kódu QLog od OK1MLG (GPL-3) |
| Rozhranie | Avalonia (MIT); písma Inter a Roboto Mono (SIL Open Font License) |
| Nápady pre RTTY | MMTTY (AFC, ATC, vodopád), 2Tone od G3YYD (raised cosine, potlačenie jedného tónu, Repeat Match) |
| Hlasové správy | ako WavPTT |
| Modul VHF | chat ON4KST a aircraft scatter z NBMODES-IC8TEM (GPL-3, IC8TEM); formát protokolu ON4KST z KST4Contest od DO5AMF (GPL-3); formát UDP AirScoutu od DL2ALF; pásma z mena v chate, nápad a príklady z wtKST od DL2ALF a DL8AAU (GPL-3); terén Copernicus DEM (DLR, Airbus, EÚ/ESA) |
| Inšpirácia | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Pravidlá pretekov | z oficiálnych propozícií usporiadateľov |

**Aiuto › Informazioni e crediti** (Pomocník › O programe a poďakovania) zobrazí verziu a poďakovania priamo v programe.

## 20. Modul VHF: chat ON4KST a aircraft scatter

Modul VHF je druhý program, **YA-CONTEST-VHF**, určený pre druhú obrazovku počas pretekov VHF/UHF. Inštaluje sa spolu s YA-CONTEST (v ponuke Štart: «YA-CONTEST VHF»), ale spustí sa len vtedy, keď YA-CONTEST už beží: inak zobrazí upozornenie a zavrie sa. Hlavný program tak zostáva ľahký.

> ℹ Poznámka: Spojenie medzi oboma programami je miestne (127.0.0.1, port 12071). Zapína sa v **Impostazioni › Rete e cluster… › Collegamento modulo VHF** (Nastavenia › Sieť a cluster… › Spojenie s modulom VHF) (predvolene zapnuté).

### Čo preberá z YA-CONTEST

- vašu značku a lokátor, preteky a ich pásma;
- denník: s kým ste už nadviazali spojenie a na ktorých pásmach;
- pásmo transceivera;
- značku, ktorú píšete do poľa: ak je v chate, stane sa vybranou stanicou.

Z modulu môžete vybranú značku poslať do YA-CONTEST (**Metti nel campo** (Vložiť do poľa) alebo dvojklik na používateľa) a natočiť k nej rotátor (**Gira il rotore** (Natočiť rotátor)); zo skedov aj frekvenciu a druh prevádzky (pozri **Sked** nižšie).

### Chat ON4KST

Je potrebný účet na on4kst.org (značka a heslo). Zadajte ich v **Impostazioni…** (Nastavenia…) modulu; heslo sa prenáša nešifrovane, použite preto také, ktoré je len pre chat. Miestnosť sa vyberie sama podľa pásma (50/70 MHz, 144/432 MHz, mikrovlny…) alebo ručne.

- Vľavo správy: naoranžovo tie pre vás, nažlto tie od vybranej stanice, sivo vaše.
- Vpravo používatelia s lokátorom, vzdialenosťou IARU v km, azimutom, ďalším oknom aircraft scatter (✈) a pásmami, kde už je spojenie. **Nazeleno** tí, s ktorými treba na aktuálnom pásme ešte nadviazať spojenie, **sivo** tí, s ktorými už je; kurzívou neprítomní. **Nascondi già collegati** (Skryť už nadviazané) ich odstráni zo zoznamu. Mnohí píšu pásma do mena («Ronny 2m-9cm», «23/13/6/3», «SWL»): modul ich ukazuje za znakom «+» a **svetlomodrou** tých, ktorí uvádzajú len iné pásma. Nad zoznamom zvolíte poradie (značka, azimut, vzdialenosť), najväčšiu vzdialenosť v km, **Nascondi assenti** (Skryť neprítomných) a **Solo questa banda** (Len toto pásmo); kto pásma neuvádza, zostáva v zozname vždy.
- **Enter** odošle správu; s voľbou **Diretto alla stazione scelta** (Priamo vybranej stanici) sa z nej stane «/cq ZNAČKA …» len pre ňu.

> ⚠ Upozornenie: Modul nikdy nepíše do chatu sám: každá správa odchádza od vás.

### Sked

Pod používateľmi je panel **Sked**. Modul číta správy medzi vami a inou stanicou (priame alebo verejné s vašou značkou) a rozpozná návrhy skedov s frekvenciou a časom, napríklad «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Rozumie slovám skedov (návrhy, potvrdenia, «ďakujem za QSO», odmietnutia, «o 5 minút», «teraz») v angličtine, taliančine, nemčine (aj švajčiarskej, rakúskej a luxemburskej), francúzštine (aj belgickej), holandčine/flámčine, dánčine, švédčine, nórčine, islandčine, fínčine, estónčine, lotyštine, litovčine, poľštine, češtine, slovenčine, slovinčine, chorvátčine, srbčine, bosniančine, čiernohorčine, macedónčine, bulharčine, ruštine, ukrajinčine, bieloruštine, rumunčine, maďarčine, albánčine, gréčtine, turečtine, španielčine, katalánčine, galícijčine, baskičtine, portugalčine, maltčine, írčine, waleštine, gruzínčine a arménčine (aj písané latinkou a bez diakritiky). Pre každý sked: čas UTC, značka, lokátor (zo správy alebo zo zoznamu používateľov), frekvencia, pásmo, druh prevádzky a stav.

| Stav | Kedy |
|---|---|
| proposto (navrhnutý) | jedna z dvoch staníc navrhla frekvenciu a čas |
| confermato (potvrdený) | prišlo «ok», «cfm», «rr», «va bene»… (aj v tej istej správe ako návrh) |
| fatto (hotový) | spojenie s touto stanicou na tomto pásme je v denníku YA-CONTEST, alebo v chate prišlo «tnx qso» |
| scaduto (vypršaný) | od dohodnutého času uplynulo 15 minút bez spojenia |

- Minútu pred časom sa riadok zafarbí **naoranžovo**, v dohodnutý čas **nafialovo** (na dve minúty); nad zoznamom a v riadku správ YA-CONTEST sa zobrazí upozornenie. So **Suono** (Zvuk) zaznie aj systémový zvuk upozornenia.
- **Vai** (Prejsť; alebo dvojklik na riadok, alebo Enter): YA-CONTEST prejde na frekvenciu skedu (skutočnú: o transvertor sa postará program), nastaví druh prevádzky, značku a lokátor do poľa a pri zapnutom **Gira il rotore** (Natočiť rotátor) a nastavenom rotátore natočí anténu na stanicu. **Maiusc+klik** na Vai (alebo položka kontextovej ponuky) natočí po dlhej ceste.
- **Nuovo…** (Nový…), **Modifica…** (Upraviť…) a **Elimina** (Zmazať; alebo kláves Canc) slúžia pre skedy dohodnuté ústne, telefonicky alebo v inom chate. Pravým tlačidlom môžete zmeniť aj stav.
- Skedy sa ukladajú pre každú reláciu do priečinka `sked` v profile: po opätovnom otvorení toho istého denníka nájdete zoznam.

> ℹ Poznámka: Rozpoznávanie je opatrné: správa bez frekvencie v pásmach pretekov alebo bez času či slova skedu (sked, QRV, pse, try, ok…) nič nevytvorí. Ak sked chýba, pridajte ho cez **Nuovo…** (Nový…).

### Aircraft scatter

Po výbere stanice modul hľadá lietadlá, ktoré v najbližších 15 minútach preletia nad rádiovým horizontom oboch staníc v blízkosti trasy (koridor 25 km). Pri každom ukáže začiatok, trvanie, let, letovú hladinu, vzdialenosť od trasy a eleváciu z vášho pohľadu a z pohľadu DX. Fialovo okná otvorené práve teraz, načerveno tie, ktoré sa otvoria do 3 minút. **Testo AS in chat** (Text AS do chatu) pripraví správu s ďalším oknom, ktorú si prečítate a odošlete.

**Zona forte** hovorí, koľko sekúnd lietadlo letí veľmi blízko spojnice oboch staníc, kde je odraz oveľa silnejší: v polovici trasy 650 km je to asi 5 km na každú stranu na 144 MHz a 1,7 km na 432 MHz. **Riflessi laterali (beta)**, zapína sa v nastaveniach, pomáha, keď priamu líniu zatvára hora: vypíše lietadlá mimo línie, ktoré vidia obe stanice. Obaja musíte mieriť na lietadlo, nie na druhú stanicu; kliknutie na riadok otočí vašu anténu. Strata má dva odhady, optimistický a opatrný, pretože merania zatiaľ chýbajú. Hory sa počítajú len s terénom Copernicus; pri aktívnom AirScoute sa zoznam nezobrazí.

Zdroje lietadiel, skúšané v tomto poradí:

| Zdroj | Čo je potrebné |
|---|---|
| server VRS (Virtual Radar Server) | adresa, používateľ a heslo; **Importa il file .feed di AirScout** (Importovať súbor .feed z AirScoutu) ich načíta zo súboru, ktorý už používate s AirScoutom |
| airplanes.live | kľúč API (tarify sú dnes platené) |
| adsb.fi | nič: otvorené dáta, len na osobné použitie |
| OpenSky | client_id a client_secret vášho účtu; dopyty spotrebúvajú denné kredity |

Prihlasovacie údaje zostávajú v súbore `modulo-vhf.json` vášho profilu, na tomto počítači: nedostanú sa do denníkov ani do diagnostických súborov.

### AirScout

Ak používate AirScout od DL2ALF, zapnite jeho server v nastaveniach AirScoutu (UDP, port 9872): modul sa ho opýta na trasu k vybranej stanici a ukáže najbližšie lietadlá s ich «potenciálom» (100 = užitočné teraz, 50 = môže sa stať užitočným). **Mostra in AirScout** (Zobraziť v AirScoute) otvorí trasu v jeho mape. Ak AirScout neodpovie 30 sekúnd, modul použije vnútorný výpočet.

### Terén (Copernicus)

Bez AirScoutu vie modul overiť aj priamu viditeľnosť cez terén, vašu aj DX k lietadlu, pomocou digitálneho modelu Copernicus (GLO-90, asi 90 m; GLO-30 na požiadanie). Dlaždice sa sťahujú len vtedy, ak zapnete **Scarica il terreno Copernicus** (Stiahnuť terén Copernicus), a len pozdĺž trasy; zostávajú v priečinku `dem` profilu. V **Impostazioni…** (Nastavenia…) zvolíte aj výšku svojej antény a činiteľ k (predvolene 4/3).

> ℹ Poznámka: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### Nástroje VKV: Tropo, Nel fascio, Multibanda, MS / EME

Dole, vedľa záložky **Aircraft scatter**, je päť záložiek pomoci pri pretekoch. Ich nastavenia sú na konci **Impostazioni…** (Nastavenia…) modulu, v časti «Strumenti VHF» (Nástroje VKV). Prvá, **Smerovanie**, hovorí, kam sa oplatí natočiť anténu: sčíta kilometre staníc, ktoré treba v každom smere ešte nadviazať (chat ON4KST, cluster, skedy na najbližších 10 minút a s malou váhou databázy lokátorov), a nedávno počúvané smery posunie nižšie. **Natočiť** alebo klik na ružicu tam natočí anténu. **Obchôdzka počúvania** prechádza z jedného smeru na druhý s časmi, ktoré napíšete (azimut/sekundy, napr. `325/60, 0/60`, so smermi prevzatými **Z najlepších smerov** alebo **Z najobsadenejších štvorčekov**: čaká, kým vysielate alebo je v poli značka, a pozastaví sa, ak anténu natočíte iným spôsobom. Pri každej zastávke je mesto a 6-znakové štvorčeky s najväčším počtom staníc v tom smere (napr. «Roma JN61FU 23, JN61GV 23»), spočítané v databáze robota IARU (iaru.oevsv.at) do 750 km od vás; vzdialenosť sa mení v **Štvorčeky do km**. **Všetky štvorčeky** otvorí úplný zoznam, štvorec po štvorci a pre všetky krajiny: kliknutím tam natočíte anténu. Pod tým sú kroky po **±1, ±2, ±5 a ±10** stupňov, **voľné otáčanie** oboma smermi a **STOP**. So **Zohľadniť predpoveď tropo** majú stanice vzdialené nad 200 km väčšiu váhu tam, kde je tropo otvorené. Platí od 144 MHz vyššie; na 50 a 70 MHz s vlastným zaškrtávacím políčkom; na KV je vypnuté. Bez rotátora zostáva ako pripomienka na ručné natáčanie.

**Tropo** — predpoveď troposférického šírenia na najbližších 72 hodín, vypočítaná jadrom **LIVETROPOVHF** od IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): mapy tropo indexu Williama Hepburna (dxinfocentre.com) a F5LEN (tropo.f5len.org) sa čítajú farbu po farbe a vzorkujú sa pozdĺž hlavnej kružnice od vášho lokátora k hlavným krajinám (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, severná Afrika…). V políčku vedľa tlačidla **Obnoviť** sa volí zdroj: obe mapy alebo len jedna, prípadne **vlastná (GFS)**, predpoveď «Propria» z LIVETROPOVHF, ktorú modul počíta z profilov modelu GFS (NOAA). Pokrýva asi 1000 km okolo vášho 4-znakového štvorca, každé 3 hodiny na 3 dni, s rovnakým indexom od 0 do 10, pre 144 MHz. Stiahne asi 1,5 MB za minútu a pol, len ak ju zvolíte, pri každom novom behu modelu (štyri denne); ak NOAA neodpovedá, skúsi Open-Meteo. Tenké dukty blízko zeme jej môžu uniknúť.

- Tabuľka má jeden riadok na smer (azimut a vzdialenosť) a jeden stĺpec každých 6 hodín; číslo je priemerný index na trase, vo farbách Hepburnovej legendy. «Fino a» (Až do) je vzdialenosť, do ktorej priemer zostáva od 3 vyššie.
- Ružica vľavo ukazuje rovnaké smery v čase zvolenom v **Ora** (Čas): farebný lúč siaha tam, kam zostáva dukt otvorený.
- Hore najlepšie predpovedané otvorenie, s azimutom, kam natočiť anténu, a pásmami, ktoré vyskúšať (index 2–4: 144; 4–6: aj 432; 6–8: aj 1296; od 8: dukt, aj mikrovlny), obmedzené na pásma pretekov.
- Kliknutie na riadok (alebo na lúč): podrobnosti a **Gira il rotore** (Natočiť rotátor) tým smerom.
- Mapy sa sťahujú tak ako v LIVETROPOVHF (rovnaké stránky, rovnaké súbory, každých 6 hodín) a uchovávajú sa v priečinku `tropo` profilu: keď modul znova otvoríte do 6 hodín, znova sa nesťahujú. Ak uvediete priečinok nainštalovaného **LIVETROPOVHF** a sú v ňom čerstvé mapy (priečinok `Dati`), modul použije tie a nič nesťahuje; **Apri LIVETROPOVHF** (Otvoriť LIVETROPOVHF) spustí program pre úplnú mapu a spoty v reálnom čase.

> ℹ Poznámka: Index je modelová predpoveď: vždy ju potvrďte majákmi a spotmi z clustra.

**Nel fascio** (V zväzku) — kto je práve teraz v laloku antény. Azimut prichádza z rotátora YA-CONTEST (s **Segui il rotore** (Sledovať rotátor)); bez rotátora ho zvolíte ručne. Šírka zväzku podľa pásma sa nastavuje v **Impostazioni…** (Nastavenia…) (predvolene 30° na 144, 20° na 432, 12° na 1296).

- Zdroje: používatelia chatu ON4KST (tučne), spoty z clustra od 50 MHz vyššie s lokátorom (z komentára alebo z databáz), databázy lokátorov (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, z tých istých priečinkov ako YA-CONTEST).
- Sivou tí, s ktorými ste už na aktuálnom pásme pracovali, oranžovou s ★ nové štvorce; dole zoznam nových štvorcov v tom smere. Poradie podľa bodov (najprv nové) alebo podľa vzdialenosti.
- Kliknutie na riadok vloží značku a lokátor do poľa YA-CONTEST.

**Multibanda** (Viacpásmové) — po každom QSO sa zobrazia vyššie pásma pretekov s touto stanicou: už urobené alebo ešte nie, kde sa javí ako aktívna (chat ON4KST teraz, databáza EME/GHz, denníky predchádzajúcich pretekov v priečinku denníkov) a body (km IARU). Kliknutím na pásmo pripravíte správu (predvolene «QSY 432.200?», dá sa upraviť). **Invia in chat e crea gli sked** (Poslať do chatu a vytvoriť skedy) ju pošle súkromne v chate ON4KST a pridá do zoznamu Sked položku pre každé ešte neurobené pásmo (prvú o 3 minúty, potom každé 3); **Solo sked** (Len sked) do chatu nepíše. Pásma, ktoré stanica uvádza v mene v chate, sú označené «dichiarata in chat» (uvedené v chate).

**MS / EME** — zadajte lokátor protistanice (alebo zvoľte stanicu v chate).

- Vľavo najbližšie maximá hlavných meteorických rojov (Kvadrantidy, Lyridy, Éta Akvaridy, denné Arietidy a Zéta Perzeidy, Južné Delta Akvaridy, Perzeidy, Drakonidy, Orionidy, Leonidy, Geminidy, Ursidy), s dátumom vypočítaným každý rok zo slnečnej dĺžky a ZHR z kalendára IMO (International Meteor Organization). Kliknutím na roj ho zvolíte.
- V strede, hodinu po hodine, poloha radiantu videná zo stredného bodu spojenia a odhad výťažnosti (žltou najlepšie hodiny): radiant musí byť nad obzorom, najlepšie v strednej výške a bokom k trase. Strana hovorí, kam posunúť anténu o niekoľko stupňov.
- Vpravo Mesiac (azimut a elevácia od vás a od protistanice) a okná EME na najbližších 48 hodín, teda keď je Mesiac nad minimálnou eleváciou (predvolene 5°) z oboch staníc. Poloha Mesiaca pochádza z LIVETROPOVHF (presnosť asi 0,3°). Hore je aj Doppler vašej ozveny a Doppler s protistanicou, a tlačidlo **Sledovať Mesiac**, ktoré ho dá sledovať rotátoru v YA-CONTEST (kapitola 10, «Rotátory»).

### Panadapter v module VKV

Záložka **Panadapter** (dole, vedľa **Aircraft scatter**) ukazuje rovnaký panadapter ako YA-CONTEST — spektrum, vodopád, zoom, pevnú stupnicu, farby, štítky z clustra, chat ON4KST (fialovou) a skimmer — ale na druhej obrazovke, spolu s chatom. **Stacca in una finestra** (Odpojiť do okna) ho presunie do samostatného okna; po jeho zatvorení sa vráti do záložky.

- **SDR používa naraz len jeden program.** **Apri il panadapter** (Otvoriť panadapter) si vyžiada SDR od YA-CONTEST: tam sa panadapter (aj príjem CW zo SDR) zatvorí a SDR sa otvorí v module. Ak panadapter v YA-CONTEST znova otvoríte, modul zatvorí svoj a SDR sa vráti do hlavného programu; zatvorením modulu sa SDR uvoľní. Ak chcete SDR mať vždy v hlavnom programe, zrušte zaškrtnutie **Panadapter nel modulo VHF** (Panadapter v module VKV) v **Impostazioni › Radio, keyer e audio… › Panadapter** (Nastavenia › Rádio, kľúč a zvuk… › Panadapter): modul dostane odmietnutie s dôvodom.
- **Zdroj a nastavenia** (SDRplay, IC-7610, TCI alebo ExtIO, zisky, transvertor, IF výstup transceivera, posun a inverzia IC-7610, kanály a prah skimmera) zostávajú tie z YA-CONTEST: modul ich dostane pri pripojení. V module sa volí len rýchlosť vodopádu, priemerovanie, farby, stupnica, spoty a skimmer.
- **Kliknutia vykonáva YA-CONTEST**: kliknutie = QSY, pravé tlačidlo = split (TX na kliknutej frekvencii; pravé tlačidlo na červenej čiare = split vypnutý), kliknutie na štítok = QSY a značka v poli ako v band map. Platia rovnaké pravidlá ako v hlavnom programe: žiadne vysielanie v úsekoch majákov, žiadny príkaz počas vysielania.
- **Skimmery CW a RTTY**: bežia v module na I/Q, ktoré modul dostáva, každý má svoje políčko; značky idú do band map YA-CONTEST (SKM, majáky jantárovou) a vracajú sa na panadapter ako štítky.

**IC-7610 nad 50 MHz.** IC-7610 prijíma do 60 MHz (KV a 6 m). Od 4 m vyššie (70, 144, 432 MHz…) treba transvertor rádia (**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio** (Nastavenia › Rádio, kľúč a zvuk… › Transvertor › V rádiu)): stupnica potom ukazuje skutočnú frekvenciu (MF + oscilátor) a kliknutia sa vracajú na MF. Ak transvertor chýba, alebo jeho oscilátor neprenesie pásmo do rozsahu rádia, namiesto stupnice sa zobrazí upozornenie «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 nad 50 MHz: treba transvertor… pre pásmo …) s tlačidlom **Apri le impostazioni…** (Otvoriť nastavenia…) (otvorí záložku Transverter v YA-CONTEST); skimmer sa zastaví, kým stupnica nie je skutočná. Rovnaké pravidlo platí v panadapteri YA-CONTEST.
