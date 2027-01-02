# YA-CONTEST - Uporabniški priročnik

## 1. Kaj je YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") je program za vodenje dnevnika v radioamaterskih tekmovanjih na KV in UKV, avtor je IC8TEM. Teče v Windows (od Windows 7 SP1 do Windows 11), Linuxu in macOS, napisan je v C# z .NET 8 in Avalonia. Je prosta programska oprema: GNU General Public License v3.0 ali novejša.

Program ima **eno samo okno**, ki se prilagodi zaslonu: od prenosnika 1024×768 do monitorja 1920×1080 in večjega. V oknu so dnevnik, polje klicnega znaka z izmenjavo, makri F1–F12, check partial, točkovanje, cluster, zemljevid, sprejeto besedilo RTTY in CW s slapom ter plošča QTC v WAE.

Kaj počne, na kratko:

| Del | Kaj vsebuje |
|---|---|
| Tekmovanja | 435 definicij tekmovanj v `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE s QTC, tekmovanja RTTY, UKV IARU in ARI, QSO party…); uvoziti je mogoče tudi definicije UDC iz N1MM |
| Točkovanje | v realnem času: dvojniki, množitelji, stanje klicnega znaka na vsakem pasu, razdalje in azimuti, rate, ODX |
| Vnos | Enter v načinu ESM kot v N1MM ali v slogu CT/QARTest, check partial (Master.dta, MASTER.SCP), N+1, call history, lokatorji, preverjanje izmenjave pred vpisom |
| Radio | CAT prek Hamlib (vrata COM/USB z notranjim mostom ali rigctld), omrežne radijske postaje Icom in Kenwood TS-890/TS-990 z zvokom prek LAN, PTT, TUNE |
| CW | WinKeyer, linije DTR/RTS, zvočni ton ali CW prek CAT; dekoder CW z vodoravnim slapom in DeepCW; CW tipkovnica |
| RTTY | sprejem z jedrom IonoTTY (dekoderji A, B in C = DeepRTTY), navpični slap kot v MMTTY, AFC, ATC, utišanje enega tona, Repeat Match; oddaja AFSK ali FSK |
| SSB | glasovna sporočila WAV, obdelana kot v WavPTT (glasnost, filter, kompresor), glas, sestavljen črko za črko, TCI |
| Periferija | ojačevalniki (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotatorji (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Omrežje | telnet cluster s skimmerji, UDP kot v N1MM, WSJT-X/JTDX/MSHV, spletni rezultat, Club Log, QRZ.com, delo več operaterjev z zaporo oddaje (interlock) |
| Izvoz | Cabrillo 3, ADIF, EDI (ena datoteka na pas), CSV, nalepke QSL, povzetek; uvoz Cabrillo, ADIF in EDI |
| Varnost dnevnika | vsaka zveza se takoj zapiše na disk, razveljavitev, varnostna kopija v mapo |

**Glavne zahvale.** Jedro RTTY: IonoTTY avtorja OK2ZAW (GPL-3). Dekoder C: DeepRTTY avtorja e04. Dekoder CW: CWKey avtorja IZ0JNY (GPL-3), soavtor razvoja IC8TEM; DeepCW avtorja e04 (MIT) z ONNX Runtime. CAT in rotatorji: Hamlib (LGPL). Protokoli rotatorjev in CALL3 iz YA-ROT avtorja IC8TEM. Omrežni Icomi: prenos iz wfview. Države: cty.dat avtorja AD1C. Meje con CQ in ITU: HB9HIL (MIT). Vmesnik: Avalonia; pisavi Inter in Roboto Mono. Navdih: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). Celoten seznam je v poglavju 19.

> ⚠ Pozor: Pravila tekmovanj, ki so na seznamu tekmovanj označena z «da verificare» (za preverjanje), je treba pred tekmovanjem primerjati z uradnimi propozicijami.

## 2. Namestitev in prvi zagon

### Paketi

.NET ni treba namestiti: vsak paket že vsebuje vse potrebno.

| Paket | Sistem | Opombe |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bit | Hamlib priložen, z DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bit | namestitveni program istega paketa |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bit | Hamlib priložen, z DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib priložen, z DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 in novejši, 32 bit | .NET 6, Hamlib priložen, **brez DeepCW**. Internetne povezave uporabljajo TLS 1.2: ni preizkušeno v Windows 7 |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 in novejši | namestitveni program istega paketa. Internetne povezave uporabljajo TLS 1.2: ni preizkušeno v Windows 7 |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 in novejši, 64 bit | .NET 6, Hamlib priložen, **brez DeepCW**. Internetne povezave uporabljajo TLS 1.2: ni preizkušeno v Windows 7 |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bit | Hamlib iz paketa `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib iz paketa `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib iz paketa `libhamlib4`, **brez DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **brez DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib iz Homebrew; aplikacija ni podpisana |

Paketi so na strani *Releases* projekta na GitHubu.

**Windows.** Z zipom: razpakirajte mapo in zaženite `YA-CONTEST.exe`. Z namestitvenim programom: sledite stranem (italijansko, angleško ali špansko); izberete lahko ikono na namizju. Namestitveni program zahteva skrbniške pravice ali pa namestitev samo za vas.

**Opozorilo sistema Windows ob prvi namestitvi.** YA-CONTEST za Windows nima plačljivega digitalnega podpisa. Prvič lahko Windows prikaže «PC protetto da Windows» (Windows je zaščitil vaš računalnik) z «autore sconosciuto» (neznan založnik). Program prenesite samo z uradne strani `https://github.com/ic8tem/YA-CONTEST/releases`. Če ste ga prenesli od tam, pritisnite **Ulteriori informazioni** (Več informacij) in nato **Esegui comunque** (Vseeno zaženi). Če želite biti prepričani, da je datoteka res tista, ki je bila objavljena, odprite Ukazni poziv v mapi z datoteko in vpišite `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: številka mora biti enaka tisti ob imenu datoteke v `SHA256SUMS.txt` na isti strani. Če je drugačna, datoteke ne odpirajte in jo prenesite znova.

**Linux.** Razpakirajte in zaženite `./YA-CONTEST`. Za radio potrebujete paket `libhamlib4`; za serijska vrata mora biti vaš uporabnik v skupini `dialout`.

**macOS.** Razpakirajte; aplikacija ni podpisana, zato sistem ob prvem odpiranju zahteva potrditev. Hamlib se namesti prek Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Mape s podatki

Nastavitve, dnevniki in podatkovne zbirke niso v mapi programa, ampak v mapi profila:

| Sistem | Mapa profila |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux in macOS | `~/.config/YA-CONTEST` |
| Prenosna različica | `profilo` znotraj mape programa |

Znotraj mape profila:

| Datoteka ali mapa | Vsebina |
|---|---|
| `impostazioni.json` | vse nastavitve |
| `impostazioni.buona.json` | kopija nastavitev, narejena ob zadnjem uspešnem zagonu: uporabi se sama, če se datoteka poškoduje |
| `impostazioni.illeggibile-DATA.json` | poškodovana datoteka, dana na stran |
| `edi-scritti.json` | služi za prepoznavanje ročno spremenjenih datotek EDI |
| `log` | dnevniki (`.yalog`) in dekodirano besedilo dneva (`decodifica_AAAAMMGG.txt`) |
| `dati` | podatkovne zbirke: Master.dta, MASTER.SCP, call history, CALL3, datoteke UKV |
| `voce` | posnete črke in številke za sestavljeni glas |
| `WAV` | datoteke glasovnih sporočil |
| `contest` | uvožene definicije tekmovanj (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | prenesen cty.dat (ima prednost pred tistim iz programa) |
| `regolamenti.json` | izid zadnjega preverjanja pravilnikov |
| `eccezioni-nominativi.txt` | države, ki ste jih klicnim znakom določili sami («… è di…», … je iz…, poglavje 5) |

**Prenosna različica.** V paketu je datoteka `portable.txt.esempio`. Preimenujte jo v `portable.txt`: od tedaj so nastavitve in dnevniki v mapi `profilo` poleg programa, na primer na ključku USB. Namestitveni program `portable.txt` ne kopira.

### Prvi zagon

1. Prvič se na vsakem računalniku odpre **Bande di questa postazione** (Pasovi tega delovnega mesta): označite tiste, ki jih lahko uporabljate od tukaj. Nato se pri novi namestitvi odpre **Verifica guidata** (Vodeno preverjanje): korak za korakom preveri klicni znak, radio, oddajanje, zvok in ostalo (poglavje 15). Če ste ga izklopili in klicni znak manjka, se odpre okno **Stazione** (Postaja): vpišite klicni znak in lokator.
2. **File › Nuovo contest…** (Datoteka › Novo tekmovanje…): izberite tekmovanje (poglavje 4).
3. **Impostazioni › Radio, keyer e audio…** (Nastavitve › Radio, keyer in zvok…): povezava radia, PTT, CW, RTTY, zvok.
4. **Impostazioni › Rete…** (Nastavitve › Omrežje…): cluster, UDP, spletni rezultat.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Nastavitve › Podatkovne zbirke › Prenesi posodobljena cty.dat in MASTER.SCP).
6. Za fonijo: **Impostazioni › Macro e messaggi vocali…** (Nastavitve › Makri in glasovna sporočila…).

### Posodabljanje podatkovnih zbirk

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Nastavitve › Podatkovne zbirke › Prenesi posodobljena cty.dat in MASTER.SCP) prenese `cty.dat` s country-files.com (AD1C) in `MASTER.SCP` s supercheckpartial.com. Datoteki se shranita v profil; program ju takoj znova prebere, tudi med tekmovanjem: države in točke se preračunajo, odprti dnevnik pa ostane, kakršen je, s svojo razveljavitvijo vred. Sporočilo v spodnji vrstici pove, kaj je bilo posodobljeno. Države, ki ste jih popravili sami («… è di…», … je iz…), ostanejo.

**Posodobitve programa.** Ob vsakem zagonu (po 15 sekundah) in nato vsakih 6 ur YA-CONTEST na GitHubu preveri, ali obstaja novejša različica. Privzeto naredi vse sam in **nikoli med tekmovanjem**: med tekmovanjem ničesar ne išče in ne prenaša, počaka na konec (**Controlla adesso** (Preveri zdaj) deluje vedno). Nato novo različico prenese v ozadju, preveri, da je datoteka enaka objavljeni (SHA-256, ki ga navaja GitHub), opozori z napisom spodaj in jo namesti **ob zaprtju programa**; naslednjič se odpre že posodobljen. Če tekmovanje odprtega dnevnika še poteka ali je od zadnje zveze minilo manj kot eno uro, ne namesti ničesar in počaka na naslednje zaprtje. Enako velja, če računalnik ugašate. Če je iz iste mape odprta druga kopija YA-CONTEST ali modul VHF, ki ste ga odprli sami, posodobitev počaka na naslednje zaprtje: v tem primeru zaprite modul pred programom. Tisti, ki ga je odprl program, se zapre sam. Dnevnik, nastavitve in prenosni profil ostanejo. Iste izbire so v **Impostazioni › Rete… › Aggiornamento automatico** (Nastavitve › Omrežje… › Samodejna posodobitev), z vrsto namestitve in datumom zadnjega preverjanja. Način posodabljanja je odvisen od tega, kako ste program namestili:

| Namestitev | Kako se posodablja |
|---|---|
| Windows z namestitvenim programom | Ob zaprtju se novi namestitveni program tiho zažene (če ste namestili za vse uporabnike, Windows zahteva skrbniško dovoljenje). |
| Linux s paketom .deb | Prek apt, kot preostali sistem: paket sam doda podpisani arhiv YA-CONTEST, zato posodobitev pride prek **Posodobitve programske opreme** ali z ukazom `sudo apt update && sudo apt upgrade`. Samodejne posodobitve sistema (unattended-upgrades) se ga ne dotaknejo, zato se ne spremeni sredi tekmovanja. Poleg tega to naredi tudi program: prenese novi paket in ga ob zaprtju namesti; sistem vas vpraša za geslo. Če ga je apt že posodobil, ne vpraša ničesar. |
| Linux: `.rpm`, Arch, Slackware | Program prenese novi paket in ga ob zaprtju namesti; sistem vas vpraša za geslo. |
| Prenosna mapa (zip za Windows, tar.gz za Linux, zip za macOS), `.AppImage`, `YA-CONTEST.app` | Ob zaprtju nova različica zamenja staro: vaše datoteke (profil, portable.txt, dnevniki) ostanejo nedotaknjene. Če gre kaj narobe, se prejšnja različica vrne sama. Pri `.AppImage` in `YA-CONTEST.app` stara ostane poleg nove, z imenom, ki se konča na `.vecchio`, dokler se nova ne odpre: če se nova ne zažene, jo izbrišite in iz imena stare odstranite `.vecchio`. Mapa mora biti zapisljiva; če ni, se odpre stran izdaje. |

**Koliko časa traja.** Zamenjava datotek običajno traja nekaj sekund; na počasnem ali obremenjenem računalniku lahko traja nekaj minut. Če medtem dvokliknete YA-CONTEST, se ne odpre takoj: počaka na konec in se odpre sam, samo enkrat.

**Če se posodobitev prekine** (izpad elektrike, protivirusni program), pri mapi ali pri namestitvenem programu za Windows, YA-CONTEST ob prvem zagonu vrne prejšnjo različico, se znova odpre in vam to pove. Če pa se ne odpre, je v njegovi mapi `RIPRISTINA-YA-CONTEST.cmd` (`ripristina-ya-contest.sh` v Linuxu in Macu): dvokliknite ga in prejšnja različica se vrne. Datoteka obstaja samo, dokler se nova različica ne odpre pravilno. Pri namestitvenem programu Windows vrne prejšnjo različico tudi sam, ko se naslednjič prijavite; če ste program namestili za vse uporabnike, vas lahko vpraša za skrbniško dovoljenje.

> ℹ Opomba: če ima pot v Windows naglašeno črko (na primer uporabnik «Nicolò»), se samodejna posodobitev do različice 0.9.9 ni namestila: to različico prenesite ročno, naslednje pridejo same.

**Aiuto › Aggiornamenti del programma** (Pomoč › Posodobitve programa) vsebuje: **Controlla adesso** (Preveri zdaj); **Installa ora l'aggiornamento scaricato (e riapri)** (Namesti preneseno posodobitev zdaj in znova odpri); **Torna alla versione precedente…** (Vrni se na prejšnjo različico…); **Controllo automatico all'avvio e ogni 6 ore** (Samodejno preverjanje ob zagonu in vsakih 6 ur) da/ne; **Scarica da solo e installa alla chiusura** (Prenesi samodejno in namesti ob zaprtju) da/ne (pri «ne» se odpre okno z vprašanjem: **Installa ora e riapri** (Namesti zdaj in znova odpri), **Alla chiusura** (Ob zaprtju), **Più tardi** (Pozneje), **Salta questa versione** (Preskoči to različico)); **Anche le versioni di prova** (Tudi preizkusne različice) da/ne (pri «ne» prihajajo samo uradne različice).

**Vrnitev na prejšnjo različico.** Če vam nova različica ne ustreza, **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Pomoč › Posodobitve programa › Vrni se na prejšnjo različico…) prenese tisto, ki ste jo imeli prej, jo preveri in jo vrne; dnevnik in nastavitve ostanejo. Zavrnjena različica se ne namesti več sama: program počaka na naslednjo. Potreben je internet, pod 0.9.5 pa se ni mogoče vrniti. Če ste z novo različico odprli kakšen dnevnik, ga prej kopirajte. Pri paketih za Linux program prenese datoteko in vam da ukaz, ki ga vpišete.

**Paketi za Linux.** Geslo zahteva sistem (polkit, ukaz `pkexec`), ne YA-CONTEST. Če prekličete, če je geslo napačno ali če je sistem zaseden, ostane prejšnja različica in program to enkrat pove; ta različica se sama ne ponudi več. V **Impostazioni › Rete… › Aggiornamento automatico** (Nastavitve › Omrežje… › Samodejna posodobitev) najdete razlog in ukaz za ročno namestitev; za nov poskus: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Pomoč › Posodobitve programa › Preveri zdaj). Če `pkexec` manjka, se paket prenese, namestite pa ga sami s tem ukazom. Kjer paketov ni mogoče namestiti tako (na primer Fedora Silverblue), se odpre stran izdaje.

> ℹ Opomba: Pri `.rpm`, Arch in Slackware samodejno posodabljanje deluje od različice, ki ga vsebuje: to namestite ročno, naslednje pridejo same. Nameščanje paketov za Linux iz programa še ni bilo preizkušeno na pravih sistemih.

Namestitev v Linuxu prek apt (samo enkrat; nato posodobitve prihajajo same):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Lahko pa prenesete `ya-contest_<versione>_amd64.deb` s strani izdaje in ga namestite z ukazom `sudo apt install ./ya-contest_<versione>_amd64.deb`: arhiv se prvič doda sam; če ga pozneje odstranite, se ne vrne. Ukaza sta `ya-contest` in `ya-contest-vhf`, obe postavki pa sta v meniju aplikacij (Radioamaterji). Za odstranitev vsega: `sudo apt purge ya-contest`.

**Priložene podatkovne zbirke.** Paket že vsebuje `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (lokatorji UKV) in `vhfdb_eme_ghz.txt` (EME in GHz) v mapi programa `data/db`: check partial, N+1 in lokatorji delujejo takoj. `vhf.csv` in `MasterVHF.dta` izhajata iz podatkovne zbirke evropskih tekmovanj VHF 1. regije IARU. Datoteka z enakim imenom v mapi profila `dati` nadomesti priloženo. Ob prvem zagonu in nato vsakih 7 dni program sam prenese posodobljena `cty.dat` in `MASTER.SCP` (tiho; sporočilo se pojavi samo, če je kaj novega). Lokatorji UKV z robota IARU se ne prenašajo sami, ker spletno mesto tega programom ne dovoli: ostane priložena kopija, dokler v mapo `dati` ne vstavite nove. Če check partial ne najde nobene podatkovne zbirke, se na plošči pojavi opozorilo z rešitvijo.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Nastavitve › Podatkovne zbirke › Odpri mapo podatkovnih zbirk…) odpre mapo `dati`. Vanjo lahko ročno prekopirate:

| Datoteka | Uporaba |
|---|---|
| `*.dta` (Master.dta) | check partial; ime s «VHF» velja kot podatkovna zbirka UKV |
| `*.scp` (MASTER.SCP) | check partial in N+1; dekoder C v RTTY ga uporablja za popravljanje klicnih znakov |
| `*history*.txt` | call history: že znana izmenjava klicnega znaka. Če se ime začne s kodo tekmovanja (npr. `CQWWCW_history.txt`), velja samo za to tekmovanje |
| `CALL3*` | lokatorji klicnih znakov (UKV) |
| `*VHF*.csv` | lokatorji klicnih znakov (UKV) |
| `*EME*.txt` | lokatorji postaj EME |
| `groups.json`, `dxcc_matches_one_iota.json` | uradni seznam IOTA: ime skupine, preverjanje reference, predlagana referenca (glejte spodaj) |

Podatkovne zbirke se preberejo ob zagonu, v ozadju; **Impostazioni › Banche dati › Ricarica le banche dati** (Nastavitve › Podatkovne zbirke › Znova naloži podatkovne zbirke) jih znova prebere brez ponovnega zagona.

**Seznam IOTA.** Uradne datoteke z iota-world.org so namenjene osebni nekomercialni uporabi, zato niso v paketu in jih program ne prenaša sam. Prenesite jih sami s strani **Downloads** na iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…**): potrebni sta `groups.json` in `dxcc_matches_one_iota.json`. Vstavite ju v mapo `dati` (**Elenco IOTA: apri la cartella dove metterlo…**, Seznam IOTA: odpri mapo, kamor ga vstaviti) in znova naložite podatkovne zbirke. Če manjkata, se ob odpiranju tekmovanja s poljem IOTA enkrat prikaže opozorilo z rešitvijo; program deluje tudi tako, le brez imen skupin in brez preverjanja referenc.

## 3. Glavno okno

Od zgoraj navzdol:

| Območje | Kaj vsebuje |
|---|---|
| Menijska vrstica | File, Modifica, Visualizza, Impostazioni, Aiuto (Datoteka, Uredi, Pogled, Nastavitve, Pomoč); desno ime tekmovanja, klicni znak in ura UTC; zraven, kadar je potrebno, premor v teku, časi na pasu in odštevanje do konca tekmovanja (poglavje 5) |
| Trak radia | frekvenca, gumb načina dela, RUN/S&P, TUNE, stanje radia; desno pasovi tekmovanja izmed pasov tega delovnega mesta |
| Območje plošč | dnevnik, sprejeto besedilo, QTC, check partial, točke, cluster, zemljevid |
| Vnosna vrstica | klicni znak, polja izmenjave, tri vrstice informacij in, kadar je potrebno, opozorila in zveze «Da finire» (za dokončanje); desno makri F1–F12 v 3 vrsticah × 4 stolpcih |
| Statusna vrstica | zveze, točke, množitelji, QTC, ODX, rate; rezultat; ojačevalnik; desno oddano besedilo in sporočila |

### Trak radia

- **Frekvenca** v kHz, prebrana iz radia. Postane rdeča, z napisom «CAT perso» (CAT izgubljen), ko se radio ne odziva več (poglavje 10). Zraven se lahko v rdeči prikaže «PTT non rilasciato: controlla la radio» (PTT ni sproščen: preverite radio; poglavje 10). Če je pri IC-9700 na radiu izbran SUB, se v vrstici pod njo prikaže **ascolto 432,200 ⇄** (poslušanje): dnevnik, številke in rotator ostanejo na MAIN, klik pa ju zamenja. Z «?» na koncu program še ne ve, kateri od obeh sprejemnikov je zamenjal pas (poglavje 10).
- **Gumb načina dela**. Klik: naslednji način dela med tistimi, ki jih tekmovanje dovoljuje; na HF je vmes tudi RTTY, če ga tekmovanje ne predvideva (opozorilo spomni, da so zveze vredne 0 točk). Desni gumb: vsi načini dela (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). Način dela, ki ga pravilnik ne dovoljuje, je označen z «non previsto dal regolamento: QSO a 0 punti» (pravilnik ga ne predvideva: zveza za 0 točk): te zveze ne dajo množiteljev, s postajo pa lahko znova naredite zvezo v pravem načinu dela. Način dela, ki ni dovoljen samo na trenutnem pasu, ima ob sebi napis «solo un avviso» (samo opozorilo): zveza se vseeno vpiše. FM in AM veljata kot SSB.
- **RUN / S&P**. Klik: preklaplja med njima (tudi Alt+U). V RUN je gumb rumen. Na HF se preklopi tudi sam: F1 preklopi v RUN, ko z VFO odidete s frekvence CQ, pa se preklopi v S&P. **Ctrl+Q** vrne na frekvenco in način dela CQ, v RUN (poglavje 5).
- **TUNE**: nosilec za uglaševanje (poglavje 10). Med uglaševanjem gumb spremeni barvo in šteje sekunde.
- **− 28 WPM +** (samo v CW, ob TUNE): hitrost CW z miško, 1 WPM na klik ali s kolescem; PgUp / PgDn za 2.
- **Plošča postaje** (neobvezna): ena vrstica pod trakom, samo če obstaja rotator (poglavje 10, «Rotatorji») ali oddaljeni radio z IP-TRX-CTRL.
- **Stanje radia**: ime radia in stanje povezave, split, RIT, keyer in hitrost CW, azimut rotatorja, morebitne napake RTTY.
- **Pasovi tekmovanja** (desno, največ 10), izmed pasov tega delovnega mesta (poglavje 15). Trenutni pas je poudarjen; za vpisani klicni znak so drugi pasovi obarvani: množitelj, nov, dvojnik (prečrtan). Klik na pas: QSY na zadnjo frekvenco, uporabljeno na tem pasu s trenutnim načinom dela, sicer na značilno frekvenco.

### Statusna vrstica

Levo: `QSO`, `Punti` (točke), `Molt.` (množitelji), `QTC`, `ODX` (UKV), `Rate` zadnjih 10 zvez; nato velik rezultat, stanje ojačevalnika in, če je vklopljeno, dušenje šuma `NR 1,2 %` (poraba CPE; klik = vklop/izklop). Z vklopljenim predvajanjem zadnjih sekund je tu tudi **↺ 30 s** (poglavje 9). Desno: besedilo zadnje oddaje (`TX: …` ali `▶ F1 …` v foniji) in sporočila programa, ki po 8 sekundah izginejo.

### Samodejna razporeditev

Če je v **Visualizza › Disposizione pannelli…** (Pogled › Razporeditev plošč…) izbrano «automatica» (samodejna, privzeto), je razporeditev odvisna od širine okna, deljene z velikostjo, izbrano v Caratteri e dimensione (Pisave in velikost):

| Širina | Razporeditev |
|---|---|
| manj kot 1200 px (kompaktna) | levo zemljevid pasu; nato dnevnik, pod njim sprejeto besedilo v digitalnih načinih dela; desno zavihki: Check, QTC, Punti, Mappa (točke, zemljevid) |
| 1200–1700 px (srednja) | levo zemljevid pasu; dnevnik, stalni Check partial, zavihki (Mappa, QTC, Punti) |
| nad 1700 px (široka) | levo zemljevid pasu; v sredini dnevnik, pod njim drug ob drugem sprejeto besedilo in QTC; desno Check zgoraj in zavihki spodaj (v UKV tekmovanjih z zemljevidom: velik zemljevid desno zgoraj, Check in Punti v zavihkih pod njim) |

V UKV tekmovanjih je zemljevid izbiren: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Pogled › Zemljevid v UKV tekmovanjih: da/ne — spremeni) (privzeto da).

Med stolpci je ločilna črta, s katero stolpce z vlečenjem miške razširite ali zožite (band map, dnevnik, check, točke/zemljevid); izbrane širine ostanejo, za vsako razporeditev posebej.

Plošča **Testo ricevuto** (Sprejeto besedilo) se prikaže samo v digitalnih načinih dela (RTTY, PSK, FT8, FT4) in v CW z vklopljenim dekoderjem. Plošča **QTC** se prikaže samo v tekmovanjih s QTC (WAE). V tekmovanjih z lokatorji je zemljevid zemljevid lokatorjev. Zemljevid lokatorjev premikate z vlečenjem miške; kolešček spreminja povečavo (točka pod miško ostane na mestu); dvoklik = znova središčen na vaš lokator. Klik na piko za 15 sekund prikaže podrobnosti zveze: klicni znak, čas, pas, način dela, poslano in prejeto izmenjavo, km, točke in bonus. V naslovni vrstici zemljevida: **Etichette** (Oznake) (imena kvadratov, ko je prostor) in **Confini** (Meje) (obale in državne meje, tudi na zemljevidih con); izbire ostanejo. Možnost **Stati USA** (Zvezne države ZDA) prikaže 50 zveznih držav (Aljaska in Havaji v okvirčku spodaj): zeleno tiste, s katerimi je bila vzpostavljena zveza (po prejeti izmenjavi), s številom spodaj.

**Trak rezultata.** Pod trakom radia, z veliko pisavo: zveze, točke, množitelji (če jih tekmovanje ima), QTC in rate. V traku radia poleg stanja radia: v UKV tekmovanjih **ODX** (klicni znak in km), z rezultatom desno v traku; na KV **rezultat**. V dnevniku zadnji stolpec prikazuje nove množitelje, v tekmovanjih z bonusi (IAC: nov kvadrat) pa bonus, pridobljen s to zvezo (npr. «bonus +500 JN61»).

**Nedovoljen način dela ali pas.** Če pravilnik na tem pasu ne dovoljuje načina dela, v katerem ste, se pod polji prikaže obrobljena vrstica z razlogom, na primer «⚠ 2 m FM: …». To je samo opozorilo: zveza se vseeno vpiše. Kjer je FM dovoljen od 10 GHz navzgor, na teh pasovih ne opozarja. Izklopi se v **Tasto Invio** (Tipka Enter; poglavje 15).

**Konec tekmovanja.** V zadnjih 15 minutah ob uri piše «Fine fra 12 min» (Konec čez 12 min), nato «GARA FINITA» (TEKMOVANJE KONČANO). Pozneje narejene zveze ostanejo v dnevniku z oznako «(dopo la fine)» (po koncu) in so vredne 0 točk. To velja samo tam, kjer so datumi in trajanje tekmovanja zanesljivi; začetek se popravi v urah delovanja (Ctrl+O). Izklopi se v **Tasto Invio** (Tipka Enter; poglavje 15).

**Vrstice dnevnika.** Klik z desnim gumbom na vrstico dnevnika odpre okno za urejanje te zveze (OK shrani, Prekliči pusti nespremenjeno; rezultat se v vsakem primeru preračuna od začetka). Klik z desnim gumbom na prazen del dnevnika odpre meni, koliko vrstic prikazati (vse, zadnjih 5, 10, 15, 20), s postavkami za izbrano zvezo; **Ctrl+desni klik** na vrstico ga odpre za to zvezo. **Visualizza › Righe del log: … — cambia** (Pogled › Vrstice dnevnika: … — spremeni) zaporedoma preklaplja: vse, zadnjih 5, 10, 15, 20. S številom zavzame dnevnik višino teh vrstic, preostali prostor pa pripade sprejetemu besedilu in slapu.

### Lastna razporeditev po območjih

V **Visualizza › Disposizione pannelli…** (Pogled › Razporeditev plošč…) označite **Personalizzata** (Lastna) in za vsako ploščo izberite območje:

| Območje | Položaj |
|---|---|
| Sinistra (levo) | levi stolpec |
| Centro (sredina) | zgornji del sredine |
| Centro in basso (sredina spodaj) | spodnji del sredine |
| Destra in alto (desno zgoraj) | desni stolpec, zgoraj |
| Destra in basso (desno spodaj) | desni stolpec, spodaj |
| Nascosto (skrito) | plošča ni vidna |

| Plošča | Privzeto območje |
|---|---|
| Log (dnevnik) | Centro |
| Testo RTTY/CW (besedilo RTTY/CW) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (točke) | Destra in basso |
| Cluster | Sinistra |
| Mappa (zemljevid) | Destra in basso |

Več plošč v istem območju postane zavihkov. Prazno območje izgine; brez sredine zadnji stolpec zavzame preostali prostor. Ločilnike med območji vlečete z miško, velikosti pa se ohranijo med zagoni. **Ripristina le zone di serie** (Obnovi privzeta območja) vrne zgornjo tabelo.

> ℹ Opomba: Če ste QTC nastavili na «Nascosto», ga v WAE Ctrl+Z vrne v njegovo privzeto območje.

### Pisave in velikost

**Visualizza › Caratteri e dimensione…** (Pogled › Pisave in velikost…):

| Polje | Kaj naredi |
|---|---|
| Interfaccia (vmesnik) | pisava menijev, plošč, gumbov in oken. Privzeto Inter (priložena, prečrtana ničla); ali sistemska pisava |
| Spaziatura fissa (nespremenljiva širina) | pisava klicnih znakov, polj izmenjave, dnevnika, sprejetega besedila. Privzeto Roboto Mono (priložena, prečrtana ničla) |
| Dimensione (velikost) | 80, 90, 100, 110, 125, 140, 160 %: poveča ali pomanjša celotno okno, vključno z besedilom |
| Anteprima (predogled) | preizkusna vrstica v pisavi z nespremenljivo širino |

Pisava vmesnika v celoti velja od naslednjega zagona; velikost in pisava z nespremenljivo širino takoj (nekatera polja od naslednjega zagona).

**Po delih okna.** Pod splošnimi polji je tabela z eno vrstico za vsak del okna: Dnevnik, Bandmap in cluster, Check partial, Sprejeto besedilo (RTTY/CW), Točke, QTC, Zemljevid in Vnosna vrstica (klicni znak, polja izmenjave in informacijske vrstice pod njimi; tipke F1–F12 ne). Za vsakega izberite **pisavo** («come il resto» (kot ostalo) = splošna) in **velikost** v točkah, ki se nanaša na glavno besedilo dela (na primer klicne znake v check partial ali polje klicnega znaka); «auto» = privzeta velikost, navedena v oklepaju. Preostanek dela (naslovi, glave, polja) se sorazmerno poveča ali pomanjša, vključno s klicnimi znaki, narisanimi v bandmap, in oznakami zemljevida. Predogled prikazuje izbiro; **Ripristina** (Obnovi) vrne vrstico na «come il resto / auto», **Ripristina tutte le sezioni** (Obnovi vse dele) vrne vse. Izbire veljajo takoj po OK, brez ponovnega zagona, in se prištejejo splošni Velikosti (%).

**Tema** (meni Visualizza › Tema, Pogled › Tema) izbere eno od šestih tem NBMODES-IC8TEM: **Chiaro** (Svetla), **Notte** (Noč), **Nero** (Črna), **Pastello azzurro** (Pastelno modra), **Malva** (Slezova) in **Scia meteorica** (Meteorska sled) (Notte, Nero in Scia meteorica so temne), ali, za ločilno črto, eno od treh lastnih tem YA-CONTEST, vse temne in namenjene dolgim sejam: **Arancione** (Oranžna: toplo rjavo ozadje, kontrolniki oranžni, opozorila zlatorumena), **Verde** (Zelena: temnozelena konzola, množitelji druge serije limetno zeleni) in **Rosso** (Rdeča: skoraj črno ozadje z rdečimi poudarki, malo modre svetlobe: primerna za noč). V treh temah ostanejo barve stanja razločne: nov klicni znak svetlomoder (v Rosso bledo zlat), nov množitelj rdeč, dvojnik siv prečrtan. Pika označuje uporabljeno temo; sprememba velja takoj, brez ponovnega zagona, tudi za band map, zemljevide in pogovorna okna, in ostane shranjena. Privzeta tema je Notte; kdor je uporabljal staro temno temo, najde Notte, kdor svetlo, najde Chiaro.

### Plošče

**Log (dnevnik).** Stolpci: UTC, Banda (pas), Modo (način dela), Nominativo (klicni znak, z «(dupe)» pri dvojnikih), Inviato (poslano), nato po en stolpec za vsako prejeto polje z oznakami tekmovanja, Pt (točke) in Molt. (novi množitelji; «×2», «×3», če zveza prinese več kot enega). V stolpcu Banda «⚠» označuje zvezo, narejeno ob izgubljenem CAT; «(da completare)» (za dopolnitev) zvezo, shranjeno z nepopolno izmenjavo; «(dopo la fine)» (po koncu) zvezo po koncu tekmovanja, ki je vredna 0 točk; «(loc. non confermato)» (lok. ni potrjen) lokator, ki ga je predlagal program in ga niste nikoli slišali. Dvoklik na vrstico: urejanje zveze. Desni klik na vrstico: enako. Delete: izbriše izbrano zvezo, po vprašanju. Za ostale možnosti, med njimi **Locatore confermato** (Lokator potrjen) in **… è di…** (… je iz…, prava država, poglavje 5), Ctrl+desni klik na vrstico. Po kliku v dnevnik zadostuje tipkati: črke, številke in Enter se vrnejo v polje klicnega znaka.

**Check partial.** Štiri skupine: klicni znaki iz MASTER.SCP/Master.dta, ki vsebujejo, kar tipkate (ujemanje obarvano), **N+1** (klicni znaki, ki se razlikujejo za en znak, razvrščeni po značilni napaki v tem načinu dela), **Nel log** (v dnevniku: zadnje zveze s podobnimi klicnimi znaki; sivo tiste na trenutnem pasu), **Call history / locatore** (call history / lokator). Klik na klicni znak: prenese ga v polje klicnega znaka.

**Množitelji po pasovih in načinih dela** (**Visualizza › Moltiplicatori per banda e per modo…** (Pogled › Množitelji po pasovih in načinih dela…) ali **Ctrl+M**): okno s tabelo za vsako vrsto množitelja (država, cona, IOTA, provinca…); pri vsaki doseženi vrednosti kljukica v stolpcih pasov in načinov dela (CW, SSB, DIG), kjer ste jo že dosegli, spodaj pa vsote. Kjer množitelj velja po pasu **in** po načinu dela, so v polju pasu črke načinov dela: **C** = CW, **S** = SSB, **R** = RTTY (**D** = digitalni, če jih tekmovanje dovoljuje več); polna = narejeno, bleda = manjka. Ko se z miško ustavite na njej, se izpiše celotno besedilo. Črke so tudi v ARI DX (C, S, R), kjer pa množitelj velja samo enkrat na pas. Posodablja se samo ob vsaki zvezi; polje **Cerca** (Išči) filtrira (npr. DL, 14, EU-031). Pod vsako tabelo je pregled: koliko ste jih dosegli od koliko možnih in seznam manjkajočih, če je množica znana (province, zvezne države ZDA, sekcije in drugi seznami tekmovanj; cone CQ 1–40 in ITU 1–90); pri IOTA, z naloženim uradnim seznamom, število po celinah (EU, AF, AS, NA, OC, SA, AN). Za množitelje, ki se štejejo po pasovih (na primer powiati v SP DX RTTY, 380 kratic), je tudi vrstica za vsak pas, «20 m: lavorati 12 su 380, mancano 368» (doseženih 12 od 380, manjka 368): klik jo odpre s seznamom tistih, ki na tem pasu manjkajo. Na zemljevidu možnost **Isole IOTA** (Otoki IOTA) prikaže dosežene skupine oranžno na ozadju vseh skupin seznama.

**Andamento del rate** (Potek rate) (**Visualizza › Andamento del rate…** (Pogled › Potek rate…) ali **Ctrl+R**): okno, ki se samo posodobi po vsaki zvezi (in vsakih 30 sekund, ker se rate zadnjih minut spreminja tudi brez novih zvez). Dvojniki se ne štejejo.

- Zgoraj rate v QSO/h: **ultimi 10 QSO** (zadnjih 10 zvez) in **ultimi 100 QSO** (zadnjih 100 zvez) (kot v statusni vrstici: število zvez, deljeno s časom od najstarejše med njimi do zdaj), **ultimi 60 minuti** (zadnjih 60 minut), **ultimi 10 minuti** (zadnjih 10 minut) ter **migliori 60 minuti** (najboljših 60 minut) in **migliori 10 minuti** (najboljših 10 minut) tekmovanja s časom, ko so se končale.
- Zgornji graf: zveze v vsaki uri UTC, razdeljene po **pasu**, po **načinu dela** ali na **run / S&P** (možnost **Barre** (Stolpci)). Barve so stalne in razločne tudi za tiste, ki slabo razlikujejo barve; nad osem pasov ali načinov gredo zadnji med «ostale». Ko z miško preidete čez uro, se prikaže podrobnost: zveze, točke, novi množitelji, razdelitev po pasu/načinu, run in S&P, kumulativne vsote in, če obstaja, prejšnji dnevnik ob isti uri.
- Graf pod njim, z enako časovno osjo: kumulativne **zveze**, **točke na zvezo** ali **rezultat** (možnost **Cumulato** (Kumulativno)). Pikčasta črta se nadaljuje do konca tekmovanja z rate zadnjih 60 minut.
- **Confronta con** (Primerjaj z): dnevnik istega tekmovanja (običajno iz lanskega leta) iz mape dnevnikov ali **Altro file…** (Druga datoteka…); prikaže se črtkano, poravnan po urah od začetka, s kumulativnimi zvezami ali točkami. **Togli** (Odstrani) ga skrije.
- Tabeli **Per banda** (Po pasu) in **Per modo** (Po načinu dela): zveze, točke, novi množitelji, delež celote in zveze v zadnji uri.
- **Proiezione a fine contest** (Napoved ob koncu tekmovanja): začetek (polna ura prve zveze) in konec (iz trajanja po pravilih, če ga definicija navaja), povprečni in trenutni rate, koliko zvez bo na koncu pri trenutnem in pri povprečnem rate ter ocenjeni rezultat z zdajšnjimi množitelji (v resnici še rastejo: gre za previdno oceno).
- **Obiettivo** (Cilj): vpišite število zvez ali točk; okno pove, koliko manjka in kakšen rate je potreben do konca, v primerjavi s trenutnim. Cilj ostane shranjen.

**Punteggio (točkovanje).** Tabela po pasovih z zvezami, točkami in stolpcem za vsako vrsto množitelja, nato vsote, rezultat, formula, (od 50 MHz navzgor) stolpca **Media pt** (Povprečje t.) (točke na zvezo, po izračunu v pravilniku) in **Media km** (Povprečje km) (dejansko povprečje razdalje, brez množiteljev in bonus točk), dvojniki, rate zadnjih 10 in 100 zvez ter trajanje.

**Bandmap e cluster (zemljevid pasu in cluster).** Spoti s trenutnega pasu (privzeto v zadnjih 30 minutah) na frekvenčnem ravnilu, na katerega lahko kliknete (poglavje 11).

**Mappa (zemljevid).** Trije pogledi iz spustnega menija plošče: **Locatori (VHF)** (lokatorji, UKV), **Zone CQ** (cone CQ), **Zone ITU** (cone ITU). Začetni pogled je odvisen od tekmovanja.

- Lokatorji: doseženi kvadrati zeleno, krožnice 250, 500, 750 in 1000 km, črta za vsako zvezo (najdaljša, ODX, rumeno), izsek rotatorja, iskana postaja kot vijoličast kvadratek, ODX izpisan spodaj. Potreben je vaš lokator v Stazione.
- Cone: zemljevid sveta z doseženimi conami zeleno in cono trenutnega klicnega znaka rumeno; spodaj «zone lavorate: n/40» (dosežene cone: n/40 ali n/90).

## 4. Odpiranje tekmovanja in glava Cabrillo

### Novo tekmovanje

**File › Nuovo contest…** (Datoteka › Novo tekmovanje…) odpre seznam tekmovanj. V polje **Cerca** (Išči) vpišite del imena ali kode Cabrillo. Seznam je tabela z eno vrstico na tekmovanje: **Data** (Datum: naslednji termin), **Contest** (Tekmovanje), **Cabrillo / titolo EDI** (Cabrillo / naslov EDI: ime, zapisano v datoteki dnevnika), **Modi** (Načini dela), **Bande** (Pasovi), **Ore** (Ure). Klik na naslov stolpca razvrsti, ponovni klik obrne vrstni red; privzeto je razvrščeno po datumu, od danes naprej, izbira pa ostane. Datum v navadni pisavi je objavljeni datum; **≈** pomeni, da je izračunan po pravilu tekmovanja (npr. «drugi polni konec tedna v marcu») in ga je treba še potrditi; ležeče so tekmovanja, za katera je znan samo mesec («giorno da fissare» – dan še ni določen), in na dnu tista, za katera je znana samo že pretekla izvedba. Če se z miško ustavite na vrstici, se prikaže besedilo pravilnika. Desno izberete pas (**Tutti** (Vsa), **HF**, **VHF / UHF / SHF**) in datume (**Tutte le date** (Vsi datumi), **Solo date accertate** (Samo potrjeni datumi), **Prossimi 30 giorni** (Naslednjih 30 dni)). Tekmovanja, namenjena postajam druge države ali taka, v katerih se iz vaše države ne dobijo točke, so prikazana **sivo** z razlogom poleg imena (npr. «in classifica solo stazioni in Germania» – na lestvici samo postaje v Nemčiji, «da fuori W/VE non si fanno punti» – zunaj W/VE se točke ne dobijo); država se določi iz klicnega znaka v **Stazione** (Postaja). Še vedno jih je mogoče izbrati.

Ob zagonu program znova odpre zadnje tekmovanje in zadnji dnevnik. Če se tekmovanje odpre brez določenega dnevnika, je datoteka `CODICE_AAAA.yalog`. Če tega dnevnika ni mogoče najti (ključek USB, omrežni disk ali oblak še niso pripravljeni), se ustavi in vpraša: **Riprova** (Poskusi znova), **Scegli il log** (Izberi dnevnik) ali **Comincia un log nuovo** (Začni nov dnevnik). Če začnete nov dnevnik, se prejšnji ne pozabi: ko se spet pojavi, vam ga program ponudi.

**Tekmovanja v etapah ali po večerih.** Če je ob zagonu etapa odprtega dnevnika že končana, druga etapa istega tekmovanja pa že poteka ali se začne v 6 urah, program sam odpre nov dnevnik z istimi podatki in to sporoči. Prejšnji dnevnik ostane nedotaknjen: najdete ga v **File › Apri log…** (Datoteka › Odpri dnevnik…). To se ne zgodi pri dnevniku, ki ste ga v zadnjih 24 urah odprli sami; pri več operaterjih ali če datumi niso zanesljivi, se prikaže samo opozorilo. Izklopi se v **Dati e categoria** (Podatki in kategorija), postavka **Contest a tappe** (Tekmovanja v etapah).

**Osnovni podatki pred začetkom.** Ko tekmovanje izberete z **Avanti** (Naprej) ali z dvoklikom, se odpre obrazec s podatki, ki bodo zapisani v Cabrillo ali EDI: klicni znak, lokator, cone, moč, antena, naslov, podatki, ki jih to tekmovanje uporablja v izmenjavi (provinca, sekcija, IOTA, članska številka), pasovi in načini dela, ime, e-pošta, klub, operaterji, kategorija ali sekcija EDI. Vpisane so že vrednosti, ki ste jih v tem tekmovanju nazadnje uporabili, sicer pa splošne; **Rimetti i dati di Impostazioni › Stazione** (Povrni podatke iz Nastavitve › Postaja) vrne slednje. Če spremenite klicni znak (npr. EA8/IC8XYZ), se cone preračunajo. Ime datoteke, ki bo ustvarjena, je izpisano pod lokatorjem. **Apri il contest** (Odpri tekmovanje) ustvari dnevnik; z **Annulla** (Prekliči) ostane odprt prejšnji. Takoj zatem se odpre **Controlla i messaggi** (Preveri sporočila; poglavje 6).

**File › Apri log…** (Datoteka › Odpri dnevnik…) odpre obstoječ dnevnik `.yalog`: tekmovanje, klicni znak, lokator in kategorija so spet tisti, s katerimi je bil narejen, ker so zapisani v dnevniku.

Ob odprtju tekmovanja:

- če trenutni način dela ne spada v tekmovanje, se preklopi na prvi način dela tekmovanja;
- če pas ne spada v tekmovanje, se preklopi na pas tekmovanja;
- polja izmenjave in stolpci dnevnika sledijo pravilniku;
- podatki glave in kategorija se vrnejo na vrednosti, shranjene za to tekmovanje.

### Datoteka dnevnika

Dnevnik `.yalog` je besedilna datoteka, v katero se samo dopisuje: vsak vnos, sprememba, izbris in QTC je vrstica, ki se takoj zapiše na disk. Imenuje se `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog` (tekmovanje, klicni znak, lokator, datum, ura), na primer `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` («/» postane «-»): dva dnevnika istega tekmovanja, eden od doma in eden s premične lokacije, se ločita po imenu. Če pri odprtem dnevniku popravite klicni znak ali lokator, se spremeni tudi ime datoteke (ne pri delu več operaterjev). V prvi vrstici so osnovni podatki dnevnika. Dnevniki, narejeni s prejšnjimi različicami, obdržijo svoje ime in dobijo podatke, ko jih prvič odprete. Če se računalnik ugasne, se izgubi največ zveza, ki je v delu; vrstica, ki po sesutju ostane napol zapisana, se pri ponovnem branju preskoči. **File › Apri cartella dei log** (Datoteka › Odpri mapo dnevnikov) odpre mapo.

**Isti dnevnik odprt dvakrat.** Če je dnevnik že odprt v drugi kopiji YA-CONTEST, na tem računalniku ali na drugem v omrežju, se tukaj odpre **samo za branje**, z rdečim trakom zgoraj: lahko ga pregledujete in izvozite, ne morete pa vpisovati, popravljati ali brisati. Tako se zaporedne številke ne ponavljajo. Če želite pisati od tukaj, zaprite drugo kopijo in na traku pritisnite **Rileggi il log** (Znova preberi dnevnik). Tudi nastavitve, spremenjene v kopiji samo za branje, se ne shranijo. Če sta odprti dve kopiji z različnima dnevnikoma, vsaka shrani samo tisto, kar ste spremenili v njej.

**Dnevnik, narejen z novejšo različico.** Od različice 1.0 je v vsakem dnevniku zapisano, s katero različico YA-CONTEST je bil narejen. Če odprete dnevnik novejše različice, na primer na drugem računalniku, ki ni posodobljen, program najprej naredi kopijo ob dnevniku, `…_versione-1-2-0.copia-data-ora.yalog`, nato to sporoči na rumenem traku zgoraj s potjo do kopije. Delati lahko začnete takoj: podatki, ki jih ta različica ne pozna, niso vidni, ko popravite zvezo ali QTC, pa ostanejo v dnevniku. Za vsak dnevnik in različico je kopija ena sama. Če kopija ne uspe, trak pove zakaj, dnevnik pa se vseeno odpre. Opozorilo se prikaže samo, kadar se je oblika dnevnika res spremenila, ne ob vsaki različici; izklopi se v **Impostazioni › Rete › Backup** (Nastavitve › Omrežje › Varnostna kopija), polje **Log di una versione più nuova** (Dnevnik novejše različice), kopija pa se vseeno naredi.

### Podatki in kategorija tega tekmovanja

**Impostazioni › Dati e categoria di questo contest…** (Nastavitve › Podatki in kategorija tega tekmovanja…) vsebuje glavo Cabrillo, EDI in spletni rezultat. Zgoraj **Stazione in questo contest** (Postaja v tem tekmovanju): klicni znak in lokator, uporabljena samo v tem tekmovanju (privzeto sta splošna iz **Impostazioni › Stazione** (Nastavitve › Postaja); na primer priložnostni klicni znak ali lokator pri delu s premične lokacije). V traku radia se pred frekvenco prikažeta klicni znak in lokator odprtega tekmovanja. To so isti podatki kot v obrazcu, ki se odpre pred novim tekmovanjem, in **pripadajo odprtemu dnevniku**: njihova sprememba ne vpliva na druge dnevnike. Tisti, ki so enaki splošnim, sledijo **Impostazioni › Stazione**, če jih spremenite tam.

Če vati presegajo omejitev izbrane kategorije, okno to pove: «⚠ 1000 W superano il limite della categoria LOW (100 W): correggi la categoria o i watt, se è un errore.» (1000 W presega omejitev kategorije LOW (100 W): če je napaka, popravite kategorijo ali vate.) To je samo opozorilo. Če spremenite moč, cono ali provinco, ko so zveze že vpisane, drugo opozorilo pove, koliko jih ima še prejšnjo izmenjavo: dnevnik se sam ne spremeni.

| Polje | Kaj naredi |
|---|---|
| Nome, Email, Club (ime, e-pošta, klub) | glava dnevnika |
| Operatori (multi-op) (operaterji) | klicni znaki operaterjev |
| Operatore (operater) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (pomoč) | NON-ASSISTED, ASSISTED (če uporabljate cluster, RBN ali skimmer) |
| Banda (pas) | ALL ali en sam pas (tudi VHF/UHF/SHF, npr. 20M, 2M, 432) |
| Potenza (moč) | HIGH, LOW, QRP (omejitve so v pravilniku) |
| Modo (način dela) | MIXED, CW, SSB, RTTY, DIGI, FM; v tekmovanjih z enim samim načinom dela vseeno velja način dela tekmovanja |
| Trasmettitori (oddajniki) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (postaja) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (čas) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (samo če jih pravilnik dovoljuje) |
| Progressivo (zaporedna številka) | samo za branje: tekoča ali od 001 na vsakem pasu, glede na tekmovanje in kategorijo |
| Controllo della categoria (preverjanje kategorije) | **Prima dell'invio controlla i QSO fuori dalla categoria** (Pred pošiljanjem preveri zveze zunaj kategorije): privzeto vklopljeno, velja za vsa tekmovanja. Če je vklopljeno, je prijavljeni rezultat v Cabrillu rezultat vaše kategorije; če je izklopljeno, rezultat celotnega dnevnika (poglavje 14) |
| Promemoria d'invio (opomnik za pošiljanje) | **All'avvio ricordami i log ancora da mandare** (Ob zagonu me spomni na dnevnike, ki jih je še treba poslati): privzeto vklopljeno, velja za vsa tekmovanja (poglavje 14) |
| Contest a tappe (tekmovanja v etapah) | **All'avvio apri un log nuovo se ne comincia un'altra** (Ob zagonu odpri nov dnevnik, če se začenja nova etapa): privzeto vklopljeno, velja za vsa tekmovanja v etapah ali po večerih |

Kategorija pri delu več operaterjev služi tudi za izbiro pravil oddajanja (poglavje 12). Z overlayem **CLASSIC** (CQ WW in CQ WPX) program sam izračuna tudi rezultat Classic poleg običajnega (poglavje 5, *Ure delovanja in premori*); brez besede CLASSIC v kategoriji ga ne računa. Cabrillo vsebuje kategorijo, ki ste jo izbrali. V IOTA že shranjena beseda DXPEDITION ostane.

**Dnevnik postaje.** **File › Log di stazione** (Datoteka › Dnevnik postaje) odpre vsakdanji dnevnik zunaj tekmovanj: ena sama datoteka, `STATION_log.yalog`, ki se nikoli ne konča. Nima rezultata, množiteljev ne podvojenih zvez. Vpisujejo se klicni znak, raporti, ime, QTH in opombe; pod polji piše «Mai collegato» (Še nikoli delana) ali pa kolikokrat in kdaj ste to postajo že delali.

**File › Copia questo contest nel log di stazione** (Datoteka › Kopiraj to tekmovanje v dnevnik postaje) doda zveze odprtega tekmovanja in preskoči tiste, ki so tam že vpisane.

## 5. Vnos zvez

### Polje klicnega znaka in izmenjava

Vpišite klicni znak: vse se samo pretvori v velike črke. Od 3 znakov naprej se pod polji prikažejo tri vrstice:

1. država, celina, cona CQ, razdalja v km in azimut;
2. **DOPPIO su questa banda** (dvojnik na tem pasu, sivo) ali **Nuovo moltiplicatore: …** (nov množitelj) ali **Nuovo · n punti** (nov · n točk). Klicni znak se obarva kot v N1MM: **zeleno**, če je vreden vsaj dva različna množitelja (npr. cono CQ in državo), **rdeče**, če je vreden enega, prečrtan, če je dvojnik;
3. z vklopljenim QRZ.com ime, kraj, lokator, QSL manager in LoTW (poglavje 13).

Polja izmenjave se spreminjajo glede na tekmovanje in, če pravilnik tako določa, glede na klicni znak (npr. W/VE ali DX). V vnosni vrstici je za klicnim znakom najprej tisto, kar pošiljate: **RST tx** (mogoče ga je spremeniti, na primer v mešani zvezi CW/SSB) in krepko **številka** ter drugi poslani podatki, če jih tekmovanje zahteva; nato tisto, kar prejemate (**RST rx**, številka, lokator, množitelj). Polje RST se samo izpolni z 599 (59 v foniji) in sledi spremembi načina dela: pri prehodu s CW na SSB se 599 spremeni v 59 in obratno (raport, ki ste ga vpisali sami in ni 59/599, ostane). Program predlaga že znano izmenjavo v tem vrstnem redu: **dnevnik tega tekmovanja** (najnovejša zveza s postajo), **call history**, za coni CQ in ITU pa **cty.dat**. Če cono popravite, ostane vaša. Pri tistih, ki se premikajo (/M, /MM, /AM, /R), se lokacija iz dnevnika ne predlaga znova. V IARU HF postaje združenj pošiljajo kratico (DARC, R1…): polje jo sprejme namesto cone ITU, za DA0HQ in podobne pa se ne predlaga nobena cona. Vrednost, ki jo predlaga program (dnevnik, call history, cona, IOTA, lokator), je **siva in ležeča**, dokler je v polju ne potrdite s preslednico, Tab ali Enter ali je ne vpišete znova: tako ločite, kar ste slišali, od tega, kar program pričakuje. Vpisovanje se ne ustavi; če spremenite klicni znak, se nepotrjena vrednost posodobi ali odstrani.

**Premikanje med polji.** Preslednica ali Tab: naslednje polje, skozi vsa po vrsti: klicni znak, RST tx, RST rx, številka, lokator. Shift+Tab: prejšnje polje. V obeh raportih je druga števka že izbrana: z `2` se 59 spremeni v 52. Če želite raje takoj na številko, v **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Nastavitve › Radio, keyer in zvok… › Tipka Enter) vklopite **Con Spazio: Salta i rapporti già scritti** (S preslednico: Preskoči že vpisane raporte); Tab gre vedno skozi vsa polja.

**Spreminjanje raporta.** Iz katerega koli polja gre **Alt+V** na prejeti raport in **Alt+Shift+V** na poslanega, z že izbrano drugo števko; Enter, preslednica ali Tab vas vrnejo tja, kjer ste bili. Na konec raporta lahko vpišete **s** (scatter), **a** (aurora) ali **m** (multipath): `59s`.

**Menjava postaje.** Če izberete drugo postajo (spot, klicni znak v sprejetem besedilu ali v check partial), se vrstica počisti in začne znova; če samo popravljate klicni znak, že vpisana izmenjava ostane. Popolna zveza, ki še ni vpisana, se z enim klikom ne izgubi: prvič se prikaže «⚠ QSO con … completo ma non registrato» (zveza z … je popolna, a ni vpisana) in šele če isti ukaz ponovite v 5 sekundah, se premakne naprej.

**Skrajšane številke.** Z vklopljenimi **Numeri abbreviati** (Skrajšane številke; privzeto vklopljeno, poglavje 15) lahko v zaporedni številki vpisujete N = 9, T ali O = 0, A = 1: «1TN» se med tipkanjem spremeni v 109. V dnevnik se zapišejo številke.

### Prosto vpisovanje: vsa zveza v eni vrstici

Če raje vse vpišete v eno vrstico, kot v TACLog, vklopite **Scrittura libera** (Prosto vpisovanje) v **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Nastavitve › Radio, keyer in zvok… › Tipka Enter; privzeto je izklopljeno). V polje klicnega znaka vpišite dele v poljubnem vrstnem redu, ločene s presledkom: `IK1ABC JN45OM 59R 014`. Spodaj piše, kam gre vsak del: v oranžni dvomljivi, v rdeči nerazumljeni.

- **Preslednica** loči dele; **Tab** jih vstavi v polja in se premakne vanje; **Enter** vstavi vsak del v njegovo polje in zveza se nadaljuje kot vedno.
- Nerazumljen del ostane v vrstici in zveza se ne vpiše, niti s Ctrl+Enter. Popravite ga tako, da ga vpišete znova.
- Če je kak del dvomljiv, je za vpis potreben drugi Enter.

| Vpišete | Pomeni |
|---|---|
| `59R` | prejeti raport 59 |
| `59SR`, `59AR`, `59MR` | prejeti raport prek scatterja, aurore ali multipatha |
| `59SS`, `59AS`, `59MS` | poslani raport prek scatterja, aurore ali multipatha |
| `59S` | prejeti raport prek scatterja; pod 5 GHz je dvomljiv, ker lahko pomeni «poslan» |
| `45` | številka; če je raport, vpišite `45R` |

### Enter: ESM ali slog CT/QARTest

Izbere se v **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Nastavitve › Radio, keyer in zvok… › Tipka Enter). Privzeto je ESM.

Za vklop in izklop med delom je ob RUN gumb **ESM**: zeleno = vklopljen. Pri vklopljenem ESM so obrobljeni gumbi F, ki se bodo oddali ob naslednjem Enter. Deluje v CW, RTTY in foniji.

**Samodejno iz RUN v S&P** (samo HF; izklopi se z **Run/S&P automatico** (Samodejni Run/S&P), poglavje 15). F1 preklopi v RUN in si zapomni frekvenco CQ, po eno na pas. Če VFO zavrtite za več kot 300 Hz v CW in RTTY ali za 1 kHz v foniji, se preklopi v S&P; split ne šteje. **Ctrl+Q** ali klik na oznako **CQ** v band map vrne na frekvenco in način dela CQ, v RUN. Če preklopite sami, z gumbom ali z Alt+U, odločate vi, dokler znova ne pritisnete F1. Če se frekvenca spremeni, se samodejni CQ ustavi.

**ESM (kot v N1MM)**, v RUN:

| Položaj | Enter naredi |
|---|---|
| polje klicnega znaka prazno | F1 (CQ) |
| klicni znak je dvojnik | kot pri drugih: pogosto vas tisti, ki kliče znova, nima v svojem dnevniku. Z izklopljenim **Lavora i doppi in RUN** (Delaj dvojnike v RUN; poglavje 15): tipka z «QSO B4» (privzeto F7) |
| nepopolna izmenjava | F5 + F2 (njegov klicni znak in izmenjava) in fokus na naslednje polje |
| na ta klicni znak ste že odgovorili in kazalec je na še prazni izmenjavi | F8 (AGN): prosi za ponovitev |
| kot zgoraj, vendar v tekmovanju z lokatorjem manjka samo lokator ali samo številka | «LOC?» ali tipka, ki ima «NR?» v besedilu ali oznaki (privzeto F9): vpraša samo za tisto, kar manjka |
| popolna izmenjava | F3 (TU) in shrani zvezo |
| izmenjava popolna, a ste klicni znak po odgovoru popravili | F5 + F3 (pravi klicni znak in TU) in shrani zvezo |
| čez prejšnjo postajo ste vpisali drugo | F5 + F2 novi postaji; izmenjava prve se izbriše |

V S&P:

| Položaj | Enter naredi |
|---|---|
| polje klicnega znaka prazno | nič |
| kazalec na klicnem znaku | F4 (moj klicni znak) ob vsakem pritisku; kazalec ostane tam |
| kazalec v izmenjavi, ki je še nepopolna | F4 (moj klicni znak) |
| kazalec v izmenjavi, ki je popolna (tudi samo predlagana) | F2 (izmenjava) in shrani |
| Ctrl+Enter s popolno izmenjavo | F2 (izmenjava) in shrani, iz katerega koli polja |

Ko vam postaja odgovori, pojdite v izmenjavo s preslednico ali Tab. Po odgovoru se torej nadaljuje samo, če se tako odločite vi, izmenjava, ki jo predlaga program, pa sama ne vpiše ničesar.

**Zavrten VFO v S&P** (samo HF). Če se odmaknete od postaje, ki ste jo vpisali, a je še niste poklicali, se klicni znak odstrani iz polja, da ne vpišete postaje na frekvenci druge. V band map ostane, kjer je bila, z bledo oznako «non chiamata» (neklicana). Če ste izmenjavo že vpisali, se ne spremeni nič. Izklopi se s **Cambio di stazione in S&P** (Menjava postaje v S&P; poglavje 15).

**Kdaj gre zveza v dnevnik.** Zveza se vpiše, ko se sporočilo, ki jo zaključi, res začne oddajati. Če se ne odda (radio ali vrata niso povezani, PTT ni pripravljen, oddajanje ni dovoljeno, Esc pred začetkom), polja ostanejo polna in izpiše se «⚠ … non registrato, il messaggio non è partito» (… ni vpisan, sporočilo ni bilo oddano): znova pritisnite Enter ali **Ctrl+Enter**, da jo vseeno vpišete. Z Esc, ko je sporočilo že v etru, je zveza v dnevniku in program to pove. Če ni ničesar za oddajo, se vpiše takoj.

V foniji sta F5 + F2 dve glasovni sporočili zaporedoma, z vklopljenim PTT.

**LOC? in NR?** Če v foniji sporočilo nima datoteke WAV ali nobena tipka nima imena «NR?», se ne odda nič in opozorilo vam pove, da vprašajte z glasom: «Manca il numero: chiedilo a voce» (Manjka številka: vprašajte z glasom). Če želite, da vpraša program, izberite datoteko WAV in v njeno oznako vpišite `NR?`. V CW in RTTY se odda AGN, če je sporočilo «LOC?» prazno ali če nobena tipka nima «NR?». Če želite vedno AGN, izklopite **Manca un pezzo** (Manjka en del; poglavje 15).

**Slog CT/QARTest**: Enter shrani zvezo, ko je izmenjava popolna; Ins = njegov klicni znak in izmenjava; + (tudi na številski tipkovnici) = F3 (TU) in shrani. Če kakšno polje manjka: «⚠ manca …: QSO non registrato» (manjka …: zveza ni vpisana).

Tipka **Ins** pošlje «njegov klicni znak + izmenjava» tudi v načinu ESM.

**«NR?» po vpisu zveze.** S praznim poljem klicnega znaka F2, Ins in druga sporočila z zaporedno številko ponovijo izmenjavo zadnje vpisane zveze z njeno številko (F1 in F3 ne). V foniji spodnja vrstica pokaže številko, ki jo morate ponoviti z glasom: «Ripeto 123 a …» (Ponavljam 123 postaji …).

### Klicni znaki na čakanju (Alt+A)

Ste v RUN in kličeta vas dva: vpišite prvi klicni znak in pritisnite **Alt+A** (ali **Modifica › Metti in attesa il nominativo scritto** (Uredi › Daj vpisani klicni znak na čakanje)). Klicni znak gre v vrstico «In attesa» (Na čakanju), polje se sprosti in delate drugega. Ko je zveza vpisana, gre prvi na čakanju **sam v polje**: nič se ne odda, odgovorite vi z Enter. Velja v CW, SSB in RTTY; v CW in RTTY lahko uporabite tudi **Ctrl + klik** na klicni znak v sprejetem besedilu.

- **Klik** na klicni znak na čakanju: takoj v polje; **desni klik**: odstrani. Barve so kot v band map.
- Že narejene postaje se dodajo z opozorilom; z izklopljenim **Lavora i doppi in RUN** (Delaj dvojnike v RUN; poglavje 15) se ne dodajo.
- Če ste izmenjavo te postaje že vpisali, klicni znak ostane v polju.
- Vrstica se izprazni, če zamenjate način dela, če se premaknete za več kot 1 kHz ali če preklopite v S&P.

**Eno samo sporočilo.** Če v RTTY nekdo čaka, Enter, ki zaključi zvezo, namesto F3 pošlje eno samo sporočilo, ki pokliče tudi naslednjega: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. V CW se to zgodi samo, če vklopite **Nominativi in attesa in CW** (Klicni znaki na čakanju v CW; poglavje 15): `DL1ABC TU NOW OK2XYZ 5NN 124`. V foniji nikoli.

**Nedokončane zveze na VHF.** Od 50 MHz navzgor: če ste postaji že odgovorili ali kaj sprejeli, nato pa signal izgine, jo **Alt+A** uvrsti med zveze **Da finire** (Za dokončanje) pod polji. V S&P gre vedno tja. Številka se sprosti: če postaja spet pokliče, dobi novo.

- **Klik** na klicni znak: frekvenca, način dela in vse, kar ste sprejeli, se vrnejo na svoje mesto, tudi deli, ki jih program ni razumel.
- **Desni klik**: **Gira l'antenna a …°** (Zavrti anteno na …°), v takratno smer, ali **Togli dall'elenco** (Odstrani s seznama). Antena se vrti samo od tukaj.
- Vidnih jih je šest; drugi so v **altri … ▾** (še … ▾).
- Seznam ostane, tudi če program zaprete. Postaja izgine z njega, ko vpišete zvezo na tem pasu, tudi s popravljenim klicnim znakom; če ta vpis razveljavite, se vrne na seznam, dokler dnevnik ostane odprt. V skupini v IAC vsak vidi svoje.

### Preverjanja pred vpisom

Pred vpisom program preveri polja:

| Polje | Preverjanje |
|---|---|
| Lokator | 6 znakov (ali 8; 4 tam, kjer pravilnik to dovoljuje), veljaven |
| Kvadrat s 4 znaki | če tekmovanje zahteva kvadrat, veljaven (npr. JN61); če zahteva 6 znakov, se zveza vpiše samo s Ctrl+Enter in je vredna 0 točk, dokler ga ne dopolnite. Na 50 MHz za postaje zunaj Regije 1 zadoščajo 4 |
| Zaporedna številka | samo števke, največ 5 |
| Cona CQ | 1–40 |
| Cona ITU | 1–90 (v IARU HF tudi kratica združenja) |
| Polje s seznamom | vrednost je na seznamu dovoljenih (province, zvezne države, sekcije…) |

V tekmovanjih UBA (UBA DX, PSK63, Spring, ON Contest) **sekcija UBA, ki je ni na seznamu**, ne blokira: zveza se vpiše tako, kot je napisana, pod polji pa se prikaže «⚠ sezione … non in elenco — accettata come scritta» (sekcija … ni na seznamu – sprejeta, kot je napisana); zveza pride tudi med zveze za preverjanje (File › Verifica del regolamento). «XXX» (nečlani) je na seznamu: brez opozorila, vendar se v UBA DX ne šteje kot množitelj. Belgijski posebni klicni znaki (OR, OS, OQ, OP0…) se štejejo kot samostojna predpona, izračunana kot v WPX (OR50UBA → OR50, OS0S → OS0).

Enako velja za zvezne države, province in sekcije v tekmovanjih ARRL (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day in v QSO party: kratica, ki je ni na seznamu, se vpiše tako, kot je napisana, z opozorilom, vendar **ne da množitelja**, dokler je ne popravite. Kratice, ki označujejo isti kraj, štejejo kot ena: PQ in QC, PEI in PE, NWT in NT ter skoraj povsod NL in NF.

Če polje ne ustreza, se zveza ne shrani: sporočilo pove, kaj je narobe, in fokus gre na to polje. **Ctrl+Enter** jo vseeno shrani.

Če je **izmenjava nepopolna**, se s Ctrl+Enter odpre okno «QSO incompleto» (Nepopolna zveza): pove, kaj manjka in da je taka zveza vredna 0 točk. **Salvalo lo stesso (S)** (Vseeno shrani) jo vpiše v dnevnik z «(da completare)» (za dopolnitev), **Non salvarlo (N)** (Ne shrani) jo opusti, Esc vrne v polja. V **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Nastavitve › Radio, keyer in zvok… › Nepopolna zveza) lahko izberete **Salva e consuma il numero** (Shrani in porabi številko): shrani se takoj, brez vprašanj. V nobenem od obeh primerov se ne oddaja. Zveza za dopolnitev ne naredi dvojnika iz dobre zveze, narejene pozneje; ko jo dopolnite, dobi točke nazaj.

**Dvomljiv klicni znak.** Če klicnega znaka ni v podatkovnih zbirkah, je pa tam podoben, se takoj, ko nehate tipkati (ali zapustite polje), pod polji prikaže «… non è nel database; forse …» (… ni v podatkovni zbirki; morda …). To je samo opozorilo: tipke Enter ne ustavi.

**Neznana država in prenosne postaje.** Pod polji se lahko prikaže tudi «paese sconosciuto: controlla il nominativo» (neznana država: preverite klicni znak), kadar ga cty.dat ne prepozna, in «già collegato come IK1ABC alle 12:34» (že narejen kot IK1ABC ob 12:34), kadar je postaja že v dnevniku z /P, /QRP, /M ali /A ali brez njih. Izklopita se v **Tasto Invio** (Tipka Enter; poglavje 15).

Poleg tega so tu **mehka opozorila**, ki zahtevajo drugi Enter:

- lokator drugačen od znanega za ta klicni znak (zunaj UKV tekmovanj; za UKV glejte spodaj);
- zaporedna številka precej višja od prejetih v zadnjih dveh urah (potrebnih je vsaj 10 zvez);
- frekvenca zunaj vseh pasov («… kHz è fuori da ogni banda: nel log andrebbe nei …», … kHz je zunaj vseh pasov: v dnevniku bi bilo zapisano kot …).
- nemogoč raport (npr. 95);
- nedokončan klicni znak (npr. «IK8?»);

- IOTA: referenca, ki je na seznamu ni, pripada drugi državi DXCC kot klicni znak ali se razlikuje od tiste, ki izhaja za ta klicni znak (iz dnevnika, iz call history, iz spota clustra ali iz države).

Ob prvem Enter se prikaže opozorilo (rumeno, z «Invio di nuovo per registrare» — znova Enter za vpis); ob drugem Enter se zveza shrani.

**UKV tekmovanja: potrditev lokatorja.** V tekmovanjih z izmenjavo lokatorja (od 50 MHz navzgor), če se prejeti lokator ne ujema z lokatorjem iz prejšnje zveze z isto postajo v tem dnevniku, iz call history ali iz podatkovnih zbirk (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), se pred vpisom prikaže kratko vprašanje, na primer «JN61FW atteso (call history): registro JN61FX?» (pričakovan JN61FW (call history): vpišem JN61FX?). **Enter** = Da, zveza se vpiše z vpisanim lokatorjem; **Esc** = Ne, vrnete se v polje lokatorja in ga popravite. Če je postaja znana v več kvadratih in je vpisani lokator eden od njih, ne vpraša ničesar. Nenavadne razdalje se med delom ne javljajo, samo pri preverjanju pravilnika.

**Lokator in država.** Če v tistem kvadratu ni znanih postaj iz te države, se pod polji prikaže na primer «JN41: qui non si conoscono stazioni DL» (tukaj ni znanih postaj DL). Tipke Enter ne ustavi; v tekmovanjih prek Lune ga ni.

**Lokator, ki ga niste slišali.** Če zvezo vpišete, ko je lokator še siv, torej ga je predlagal program, ostane označena z «(loc. non confermato)» (lok. ni potrjen). Potrdite ga tako, da pred vpisom greste skozi polje s preslednico, Tab ali Enter; pozneje uporabite **Locatore confermato** (Lokator potrjen; Ctrl+desni klik na zvezo) ali odstranite oznako v **Modifica QSO** (Urejanje zveze). Oznaka ostane v vašem dnevniku: v datoteke za pošiljanje ne gre.

### IOTA: skupina in množitelj v drugem načinu dela

V tekmovanjih s poljem IOTA (RSGB IOTA):

- ko je v polju referenca, se v prvi vrstici pod polji prikaže **riferimento · nome del gruppo** (referenca · ime skupine) (npr. «EU-017 · Eolie (Aeolian) Islands»); potreben je seznam IOTA v mapi `dati` (poglavje 2);
- po vpisu klicnega znaka se prazno polje IOTA samo izpolni s pričakovano referenco: najprej iz dnevnika tekmovanja, nato iz call history, nato iz zadnjega spota clustra z referenco v komentarju, na koncu iz države DXCC, če ustreza eni sami skupini IOTA (npr. G = EU-005). Če jo popravite, ostane vaša;
- rumena opozorila: neobstoječa referenca, druge države DXCC, drugačna od pričakovane;
- v tekmovanjih, kjer isti množitelj velja po pasu **in tudi po načinu dela** (IOTA: CW in SSB), se, če je referenca dosežena v enem načinu in v drugem ne, prikaže na primer «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 dosežena v CW na 20 m, manjka v SSB): čas je, da prosite za QSY na fonijo ali da se spomnite, ko postaja preide na SSB.

### Ukazi v polju klicnega znaka

Vpišite in pritisnite Enter:

| Vpišete | Zgodi se |
|---|---|
| frekvenca v kHz (npr. `14025.3`) | QSY na to frekvenco |
| frekvenca pod 1000 (npr. `025.3`) | QSY znotraj istega pasu: trenutni MHz ostanejo |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | sprememba načina dela |

### Dvojniki, množitelji in točke

Rezultat se samo preračuna ob vsaki zvezi, spremembi ali izbrisu. Dvojniki ostanejo v dnevniku z «(dupe)» in so vredni nič.

**Postaje /MM v CQ WW (CW, SSB in RTTY).** Pomorske premične postaje nimajo države: veljajo samo kot množitelj cone, nikoli kot država, brez opozoril. Cona je tista, ki jo prejmete (ne ponudi se cona domačega klicnega znaka in se ne primerja s cty.dat); točke se računajo po celini te cone (I2XYZ/MM v coni 15 je za Italijana vreden 1 točko, ne nič kot ista država). Cone na meji dveh celin (20, 28, 40) in /MM brez cone veljajo kot druga celina. V WPX /MM ne spremeni predpone. Poslana zaporedna številka je najvišja že poslana + 1, zato se po izbrisu ne ponovi. Ali je tekoča ali od 001 na vsakem pasu, določa pravilnik tekmovanja (IARU R1 VHF/UHF/µW in skoraj vsa UKV tekmovanja na km: za vsak pas; Field Day di Ferragosto: tekoča). V nekaterih tekmovanjih je to odvisno od **kategorije**: v CQ WPX multi-two in multi-multi, v ARI DX in Russian DX multi-multi, v OK-OM DX multi-two in v Trans-Tasman multi-multi se začne od 001 na vsakem pasu, v drugih kategorijah je tekoča. Izbira je navedena v **Impostazioni › Dati e categoria di questo contest** (Nastavitve › Podatki in kategorija tega tekmovanja), vrstica «Progressivo» (zaporedna številka).

### Popravljanje dnevnika

| Dejanje | Kako |
|---|---|
| Uredi zvezo | dvoklik na vrstico ali **Modifica › Modifica QSO selezionato (o l'ultimo)** (Uredi › Uredi izbrano zvezo (ali zadnjo)) |
| Izbriši zvezo | Delete na vrstici ali **Modifica › Cancella QSO selezionato** (Uredi › Izbriši izbrano zvezo); program vpraša za potrditev |
| Razveljavi zadnjo spremembo | **Ctrl+Shift+Z** ali **Modifica › Annulla ultima modifica al log** (Uredi › Razveljavi zadnjo spremembo dnevnika) |
| Počisti vnosno vrstico | **Alt+W** |
| Določi klicnemu znaku pravo državo | Ctrl+desni klik na zvezo v dnevniku, **… è di…** (… je iz…) |

**Pred brisanjem** okno pove, katera zveza je to in kaj izgubite (množitelje in točke): **Cancella (C)** (Izbriši), **Non contare, X-QSO (N)** (Ne štej), **Annulla (A)** (Prekliči). Enter in Esc prekličeta. Vprašanje se izklopi v **Modifica › Chiedi prima di cancellare** (Uredi › Vprašaj pred brisanjem).

Okno **Modifica QSO** (Urejanje zveze):

| Polje | Kaj naredi |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (čas UTC) | čas zveze |
| Frequenza (frekvenca) | v kHz (14025.0) ali v MHz (14.025); pas se preračuna iz frekvence |
| Modo (način dela) | način dela zveze; pri prehodu s CW na SSB se privzeti raporti 599 spremenijo v 59 in obratno, tudi v poslani izmenjavi |
| Nominativo (klicni znak) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Prejeto: RST, Prejeto: Lokator, …) | po eno polje za vsako postavko izmenjave tekmovanja (kot ločena polja ADIF: RST_RCVD, SRX, GRIDSQUARE…); če ima zveza dodatne vrednosti, se pojavi **Ricevuto: altro** (Prejeto: drugo) |
| RST inviato (Poslani RST) | če ga spremenite in se ne dotaknete poslane izmenjave, se posodobi tudi izmenjava (RST_SENT v ADIF) |
| Progressivo inviato (poslana zaporedna številka) | če spremenite številko in se ne dotaknete poslane izmenjave, se posodobi tudi izmenjava |
| Scambio inviato (poslana izmenjava) | kot se prikaže v Cabrillo (npr. 599 015) |
| Trasmettitore (oddajnik) | samo v kategorijah z dvema signaloma: kdo je naredil zvezo, TX1 ali TX2 (run ali mult); to je zadnji stolpec v Cabrillu |
| Registrato col CAT perso (vpisano ob izgubljenem CAT) | samo pri teh zvezah: odstranite oznako, ko preverite pas in frekvenco |
| Locatore non confermato (nepotrjen lokator) | samo pri teh zvezah: odstranite oznako, če ste ga res slišali; ko lokator spremenite, se odstrani sama |

Ureja se kopija: zveza v dnevniku se spremeni šele po OK. Če ura, frekvenca ali zaporedna številka niso veljavne, okno ostane odprto in pove, kaj ni v redu; nemogoč podatek (cona 82, provinca, ki ne obstaja) lahko obdržite s **Salva lo stesso** (Vseeno shrani). Razveljavitev velja za vnose, spremembe in izbrise, opravljene od odprtja dnevnika; skupaj shranjena serija QTC se odstrani naenkrat, prav tako uvoz. Pri več operaterjih razveljavi samo tisto, kar ste naredili na tem računalniku, in se prenese tudi na druga delovna mesta. **Non contare (X-QSO)** (Ne štej): potrditveno polje v oknu za urejanje (desni klik na vrstico) ali ukaz v meniju Modifica obdrži zvezo v dnevniku z 0 točkami in brez množiteljev; vrstica kaže «(non conta)», v Cabrillu pa se zapiše kot `X-QSO:`, zato korespondent ni označen kot «ni v dnevniku». S postajo lahko znova vzpostavite zvezo. Tudi vrstice `X-QSO:` uvoženega Cabrilla ne štejejo. V datotekah EDI se zapiše kot vrstica `ERROR`: 0 točk, ostaneta ura in številka, ki ste jo poslali.

**Ta klicni znak je iz…** Če cty.dat postaji določi napačno državo (ekspedicija, posebni klicni znak), desni klik na spot in **… è di…** (… je iz…) ali Ctrl+desni klik na zvezo v dnevniku: poiščite državo in po potrebi vpišite coni CQ in ITU. Velja tudi z /P, /M in /QRP, za vsa tekmovanja; točke in množitelji se takoj preračunajo. S **Togli l'eccezione** (Odstrani izjemo) je spet kot v cty.dat.

### Ure delovanja in premori (Ctrl+O)

Mnoga pravila omejujejo ure delovanja enega operaterja: CQ WPX 36 ur od 48, WAE 36 od 48, ARRL 10 m 36 od 48, Sweepstakes 24 od 30 (vse postaje), ARRL RTTY Roundup 24 od 30 z največ dvema premoroma, NAQP 10 od 12, IOTA 12 od 24 v kategoriji 12 ur, CQ WW in WPX «Classic» 24 od 48, UKV «6 ur» v največ dveh obdobjih. CQ WW, ARRL DX in IARU HF omejitev nimajo. **Visualizza › Ore di attività e pause** (Pogled › Ure delovanja in premori) (Ctrl+O) prikazuje za kategorijo, izbrano v *Dati e categoria di questo contest* (Podatki in kategorija tega tekmovanja):

- pravila: največ ur, najkrajši premor, največje število premorov ali obdobij, pravilo 10 minut in menjave pasu na uro pri multi, z virom v pravilih (še nepotrjene omejitve so označene kot začasne);
- z veliko pisavo porabljene ure, preostale (zeleno, oranžno pod 30 minut, rdeče, ko so porabljene), premor, ki poteka, in koliko premora morate še narediti do konca;
- časovno os tekmovanja: delovanje modro, veljavni premori zeleno, prekratke vrzeli (ki se štejejo kot delovanje) oranžno, napovedani premori nad trakom, «zdaj» rdeče;
- seznam odsekov brez zvez, s tistimi, ki veljajo kot premor, in tistimi, ki ne;
- nasveti: ob kateri uri se ure porabijo, če boste oddajali brez premora, koliko premorov ostane, ure dneva z doslej najmanj zvezami (najprimernejše za postanek).

**Kako se štejejo.** Kot pri preverjanju dnevnikov je vsaka minuta z vsaj eno zvezo (ali QTC v WAE) delovanje; niz minut brez zvez je veljaven premor samo, če doseže najkrajše trajanje, sicer se šteje kot delovanje. Med dvema zvezama zato pustite minuto več od najmanjše: za premor 60 minut po zvezi ob 12:00 naslednjo ob 13:01 ali pozneje (12:00 → 13:00 pusti samo 59 prostih minut). Čas pred prvo zvezo in po zadnji je premor; v Stew Perry se tudi te minute štejejo kot delovanje, če je vrzel krajša od 30 minut. V ARRL RTTY Roundup veljata samo dva najdaljša premora. Če omejitev prekoračite, program pove, od katere ure in koliko zvez tvega, da ne bodo upoštevane (mnoga pravila štejejo samo prve ure). Gre le za opozorilo, razen v 6-urnih VHF kategorijah (tu spodaj): lahko nadaljujete z vpisovanjem, dodatne zveze pa ostanejo v dnevniku in v rezultatu (tudi v Sweepstakes, 24 ur od 30): odloči log checker.

**6-urne VHF kategorije** (Trofeo ARI 59 in 60, Marconi 59, IARU 6H in podobne). Čas teče od prve zveze in se ne izbira: velja prvi dovolj dolg premor, merjen od ene zveze do druge. Tukaj zveze, narejene po 6 urah, ostanejo v dnevniku, a so vredne 0 točk. V Marconi je 6 ur zaporednih, skupaj s premori. Kjer se ure štejejo za vsak pas posebej (Trofeo ARI, Marconi, IARU 6H), tudi okno in opozorila štejejo vsak pas zase: okno prikazuje trenutni pas ali pas zadnje zveze in napiše, kateri je. Pri preverjanju pravilnika je pas pred vrstico, npr. «2 m: …».

**Rezultat Classic.** Če je v kategoriji overlay CLASSIC (CQ WW, CQ WPX), se pod rezultatom prikaže «Classic (prime 24 h di attività)» (Classic, prvih 24 h delovanja) z rezultatom samo iz prvih 24 ur delovanja, štetih kot zgoraj s premori najmanj 60 minut: pravilnik pravi, da se, če ima dnevnik več, štejejo samo prvih 24. Če ste jih prekoračili, vrstica navede, od katerega časa se zveze v Classic ne štejejo; običajni rezultat ostane iz celotnega dnevnika. Ista vrstica je v povzetku in v preverjanju pravilnika.

**FT4 Field Day, 12-urne kategorije.** V polju «Čas» izberi 12-HOURS: program sam šteje 12 ur UTC z največ točkami, tudi če niso zaporedne; ob rezultatu piše na primer «(12/20 h)».

**Napovedani premori.** «Inizio pausa» (Začetek premora) in «Fine pausa» (Konec premora) označita premor, ki ga pravkar delate; «Aggiungi pausa…» (Dodaj premor…) ga vpiše ročno (`gg/mm hh:mm - gg/mm hh:mm` ali samo `hh:mm - hh:mm`, z opombo za podpičjem). Program pove, ali je veljaven, ali je prekratek ali je v njem zveza. Vedno se štejejo minute brez zvez v dnevniku: napoved premora služi za njegovo spremljanje. Začetek tekmovanja se izpelje iz pravil in iz prve zveze; z «Cambia inizio…» (Spremeni začetek…) ga izberete sami. V tekmovanjih v krogih ali po večerih ročno vpisani začetek velja samo za svoj krog, tistega na ta dan z najbližjo uro: drugi pasovi in drugi večeri obdržijo svoj urnik. **Poskusne zveze.** Ob uri začetka, če je v dnevniku malo zvez (največ 30) iz prejšnjih treh ur, program vpraša, ali naj jih arhivira in začne znova od 001; popolna kopija dnevnika ostane v mapi dnevnikov, v datoteki `.prova-….yalog`. Okno ne prevzame fokusa, zato lahko pišete naprej. Če pravila ne navajajo ure, se vprašanje pojavi šele, ko jo izberete z «Cambia inizio…».

**Premor v teku.** V tekmovanjih z omejitvijo ur se po 10 minutah brez zvez ob uri prikaže na primer «Pausa 0:42, valida alle 04:01» (Premor 0:42, veljaven ob 04:01); ko velja, postane «già valida» (že veljaven). Če spet začnete v zadnjih 20 minutah pred veljavnostjo in ta premor potrebujete, program opozori in ukaz se ne izvede: ponovite ga za nadaljevanje, Esc za ostanek v premoru. Če že kličete, ne vpraša ničesar.

**Časi na pasu.** Če ima vaša kategorija pravilo 10 minut ali največje število menjav na uro, ob uri piše «20 m: libero alle 14:13» (prosto ob 14:13) in «cambi 9/10» (menjave 9/10): velja tudi za posamezne operaterje (na primer v EUHFC, kjer šteje tudi menjava načina dela). V oranžni ste na meji, v rdeči bi bila zveza zdaj v nasprotju s pravili; če se premaknete prezgodaj, opozorilo pove zakaj. Z enim samim računalnikom se oddajanje ne blokira; z več delovnimi mesti v omrežju pa, razen mikrofona (poglavje 12, **TX VIETATO** (TX PREPOVEDAN)).

Oba števca in njuni opozorili se izklopijo v oknu ur delovanja (Ctrl+O).

**CQ Bande Basse Italia, 160 m.** Pravila dovoljujejo največ 10 minut od prve zveze na 160, nato 10 minut premora; zveza na drugem pasu zaključi sejo. Ob uri je odštevalnik (»160 m: do 18:42« ali »160 m: premor do 18:53«), z opozorilom 2 minuti pred koncem. Zvezo med premorom je mogoče vpisati, vendar program opozori; to pove tudi, če preidete na 160 m, preden je premor končan. Prejeta številka MDXC se vpiše v tretje polje: šteje 10 točk (20 za IQ in IY).

Ko ostane 30 in 10 minut delovanja ter ko se porabijo, se v spodnjem traku pojavi opozorilo (izklopi se v istem oknu).

**Računalnik ostane buden.** Med tekmovanjem, z odprtim dnevnikom, računalnik ne preide v mirovanje in zaslon ostane prižgan; po koncu tekmovanja ali ob zaprtju programa je vse spet kot prej. Privzeto je vklopljeno in se izklopi v tem oknu. V Linuxu je potreben `systemd-inhibit`, v Macu `caffeinate`, ki sta navadno že nameščena; v Linuxu in Macu še ni bilo preizkušeno.

**Ura.** Ob zagonu in nato vsako uro program vpraša za čas strežnik NTP (pool.ntp.org, nato time.google.com) in opozori, če ura računalnika odstopa za več kot 2 sekundi, ter pove za koliko: uskladite uro v operacijskem sistemu, najbolje pred tekmovanjem, ker časi zvez prihajajo iz računalnika. Čas računalnika se ne spremeni. Preverjanje se izklopi ali takoj ponovi v oknu ur delovanja; če ni omrežja ali so vrata UDP 123 zaprta, program to enkrat pove: uro primerjajte ročno.

### Preverjanje pravilnika in zveze za preverjanje

**File › Verifica del regolamento** (Datoteka › Preverjanje pravilnika) preveri dnevnik pred pošiljanjem: kategorijo, moč, poslano v izmenjavi, nad največjo za kategorijo (ARRL DX zunaj W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)»), nedovoljene zveze ali zunaj segmenta, ure delovanja in premore, rezultat Classic, če je prijavljen, pravilo 10 minut in menjave pasu (štete po oddajnikih in, kjer pravilnik tako določa, tudi po načinih dela), zaporedne številke, ki ne naraščajo, kam in kdaj poslati dnevnik. Pod tem je seznam **QSO da rivedere** (zveze za preverjanje), ena na vrstico z razlogom:

- klicni znak, ki ga ni v MASTER.SCP (pri /P, /MM in podobnih velja tudi domači klicni znak): «unico, non in MASTER.SCP» (edini, ni v MASTER.SCP), če ste z njim imeli samo eno zvezo, sicer kolikokrat;
- brez naloženega MASTER.SCP vsi edinstveni klicni znaki;
- cona CQ ali ITU drugačna od pričakovane: iz call history ali iz cty.dat v državah z eno samo cono (za ZDA, Kanado, azijsko Rusijo, Avstralijo, Brazilijo in druge države z več conami samo iz call history). Postaje /MM v CQ WW se ne primerjajo.
- UKV tekmovanja (razen tistih prek Lune): razdalja nad verjetnim maksimumom za pas in način dela, «spesso un locatore copiato male» (pogosto napačno sprejet lokator). Maksimumi v foniji in CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 in 9 cm 1000, 6 in 3 cm 900, 24 GHz 600, milimetrski valovi 400–200; s FT8/FT4 in meteor scatter (MSK144, JT6M, FSK441) nekoliko več (2 m: 2500 in 2400 km). Pas 6 m (Es, F2) se ne preverja.
- ARRL 160 m: sekcija ARRL/RAC, ki se ne ujema z območjem klicnega znaka (npr. W1ABC, ki daje STX; KH6 = PAC, KL7 = AK, KP4 = PR ali VI, VE3 = ONE/ONN/ONS/GH). Med zvezo se enako opozorilo prikaže pod polji («— accettata come scritta», sprejeta, kot je napisana) in zveza se vpiše, kot je: v ZDA se lahko oddaja tudi zunaj lastnega območja, prenosni «W1ABC/5» velja za območje 5.
- vrednost, prejeta zunaj seznama (npr. «sezione QQQ non in elenco», sekcija QQQ ni na seznamu, ali powiat v SP DX RTTY, ki ga ni na uradnem seznamu);
- zveza, vpisana ob izgubljenem CAT: «controlla banda e frequenza» (preverite pas in frekvenco);
- zveza, narejena pri več operaterjih, ko je pravilo prepovedovalo oddajanje: «controlla i cambi di banda» (preverite menjave pasu; poglavje 12);
- način dela, ki ga tekmovanje ne predvideva: 0 točk;
- pas ali način dela na tem pasu, ki ga pravilnik ne dovoljuje;
- zveze za dopolnitev, z navedbo, kaj manjka, in zveze, narejene po koncu tekmovanja;
- nepotrjen lokator in lokator, ki se ne ujema z državo;
- nemogoč raport in nepopoln klicni znak;
- neznana država in ista postaja, narejena z /P, /QRP, /M ali /A in brez njih;
- cona, provinca, sekcija, otok ali lokator, drugačen od tistega, ki ga je ista postaja poslala v drugih zvezah: »Cona 04, v drugih zvezah 05«;
- klicni znak, narejen samo enkrat in skoraj enak tistemu, ki je narejen večkrat: »podoben K5ZD, narejen 3-krat«.

**ARRL 10 m, mešana izmenjava.** W/VE in XE (tudi KH6 in KL7) dajejo zvezno državo ali provinco, DX postaje zaporedno številko. Če DX postaja da kratico ali W/VE/XE da številko, se zveza vpiše, kot je napisana, z opozorilom pod polji («… — accettato come scritto», sprejeto, kot je napisano), ki ne blokira; preverjanje pravilnika navede, koliko jih je. Zveza ima svoje točke; številka namesto zvezne države ne da množitelja, medtem ko pri DX postaji množitelj vseeno izhaja iz klicnega znaka.

**QTC v WAE.** Preverjanje pravilnika in preverjanja Cabrilla povedo tudi, če se QTC, ki ste ga poslali, razlikuje od zveze, kakršna je zdaj v dnevniku («mandato «0648 DL1ABC 12», nel log adesso «0648 DL1ABD 12»», poslano … , v dnevniku zdaj …), ali če te zveze ni več. V datoteki ostane QTC tak, kot je bil res poslan.

**Dvoklik** na vrstico odpre **Modifica QSO** (Urejanje zveze); po OK se seznam posodobi. Pravilni klicni znaki ostanejo, kot so: seznam služi za njihovo ponovno preverjanje, ničesar ne odstrani.

V WAE sledi seznam **QTC da rivedere** (QTC za preverjanje), ena vrstica na serijo: čas zunaj obdobja tekmovanja; klicni znak v prejeti vrstici, ki ga ni v MASTER.SCP (če je naložen); nepopolna serija (manj vrstic, kot je navedeno v «n/m») ali vrstica brez časa, klicnega znaka ali številke; številčenje lastnih serij preskočeno, ponovljeno ali nazaj in serija od iste postaje prejeta dvakrat; več kot 10 QTC z isto postajo; zveza, predana sami postaji; QTC v nedovoljeni smeri (EU-EU ali DX-DX v CW/SSB).

## 6. Makri F1–F12

Tipke F1–F12 (ali gumbi desno od vnosne vrstice) pošljejo makro trenutnega načina dela: CW, RTTY (tudi PSK in drugi digitalni načini) ali glasovno sporočilo v SSB, FM in AM. Na gumbu je oznaka makra.

**Desni gumb miške na gumbu**: odpre se okence s sporočilom te tipke, v trenutnem načinu dela in nizu; **Tutte le macro…** (Vsi makri…) odpre celotno okno.

**Različna sporočila v S&P.** Vsaka tipka ima lahko svoje sporočilo za S&P, v CW, RTTY in foniji. To ni obvezno: če je prazno, v S&P velja tisto iz RUN, privzeto pa so vsa prazna. Vpišete ga tako, da preklopite v S&P in z desnim gumbom kliknete gumb: **Messaggio di RUN…** (Sporočilo za RUN…) odpre sporočilo za RUN, **Togli la versione S&P** (Odstrani različico S&P) vrne skupno sporočilo. Gumbi s sporočilom za S&P so v *ležeči* pisavi. Če ima F1 v S&P sporočilo brez «CQ» (na primer `QRL?`), ne preklopi v RUN. Sporočila za QTC so en sam niz.

### Privzeti makri

| Tipka | CW | RTTY | SSB (oznaka) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (izmenjava) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (moj klicni znak) |
| F5 | `!` | `!` | Suo call (njegov klicni znak) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** je sporočilo brez tipke: ESM ga pošlje, kadar manjka samo lokator. V CW in RTTY se vpiše v **Controlla i messaggi** (Preveri sporočila; tu spodaj) ali v oknu sporočil, vrstica **ESM: manca il locatore** (ESM: manjka lokator); v foniji je to datoteka WAV, ki se izbere tam.

### Preverjanje sporočil

Vsakič, ko začnete novo tekmovanje, se po osnovnih podatkih odpre **Controlla i messaggi** (Preveri sporočila). Za vsak način dela tekmovanja je en zavihek: levo je, kako je sporočilo napisano, desno, kako bo šlo v eter, s primerom klicnega znaka. Tukaj se ne oddaja nič.

- Težave so označene z ⚠: prazen CQ ali CQ brez vašega klicnega znaka, prazna ali manjkajoča izmenjava, neprepoznan ukaz v zavitih oklepajih, datoteka WAV, ki je ni več.
- V CW in RTTY popravite besedilo tam; v foniji **▶** predvaja datoteko, brez PTT.
- V tekmovanjih z lokatorjem je zadnja vrstica, **ESM**, sporočilo «LOC?».
- **Vanno bene, comincia** (V redu so, začni; tudi Enter) shrani; **Tutte le macro…** (Vsi makri…) odpre celotno okno; **Chiudi senza cambiare** (Zapri brez sprememb) pusti vse, kot je bilo.

### Spremenljivke

| Spremenljivka | Nadomesti se z |
|---|---|
| `*` ali `{MYCALL}` | vašim klicnim znakom |
| `!` ali `{CALL}` | klicnim znakom iz polja |
| `#` ali `{NR}` | zaporedno številko za pošiljanje (3 števke) |
| `{EXCH}` | izmenjavo za pošiljanje glede na tekmovanje; raport je tisti iz polja **RST tx** |
| `{LOC}` | vašim lokatorjem |
| `{WIPE}` | ne oddaja: počisti vnosno vrstico |
| `{SPOT}` | ne oddaja: v cluster pošlje spot klicnega znaka iz polja na trenutni frekvenci |
| `{LOG}` | po sporočilu vpiše zvezo, v CW, RTTY in foniji. Pri nepopolni izmenjavi ne oddaja in opozori; pri praznem polju klicnega znaka samo pošlje sporočilo |
| `<` in `>` (samo CW) | hitrost +2 ali −2 WPM od tega mesta; na koncu sporočila se vrne tista, izbrana s PgUp / PgDn, tudi če ste jo medtem spremenili |
| `{CR}` (samo RTTY) | nova vrstica na tem mestu |

V CW se 599 vedno spremeni v 5NN; v zaporedni številki se ničle in devetice krajšajo glede na **Numeri tagliati in CW** (Skrajšane številke v CW, poglavje 15). Cone in druga polja ostanejo vedno v številkah: v CQ WW se pošlje «5NN 15», tudi če je zaporedna številka zveze enaka številki cone. V ARRL DX zunaj W/VE se moč pošlje točno tako, kot jo vpišete v *Potenza (W)* (moč (W)) v podatkih postaje («5NN 100», «5NN 1000»): brez samodejnega 1K ali KW in brez skrajšanih številk; če imate raje «KW» ali «1TT», ju vpišite v makre.

Privzeti makri nimajo `{LOG}`: če ga želite uporabljati, ga dopišite na konec sporočila s pozdravom, na primer F3 = `TU * {LOG}`. Pri vklopljenem ESM se zveza vseeno vpiše samo enkrat.

### Samodejna nova vrstica v RTTY

V razdelku RTTY okna makrov je **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Samodejna nova vrstica — nova vrstica pred vsakim makrom RTTY in po njem, priporočeno), privzeto vklopljeno. Vsak makro se začne v novi vrstici in konča z novo vrstico, kot v MMTTY in v tekmovalnih programih: prejemnik vidi vsako oddajo v svoji vrstici. Če je izklopljeno, se odda samo besedilo, ki mu sledi presledek.

### Uvoz makrov iz N1MM

**File › Importa › Macro N1MM (.mc)…** (Datoteka › Uvozi › Makri N1MM (.mc)…) prebere eno ali več datotek `.mc`. Uporabijo se tipke F1–F12 obeh razdelkov, RUN in S&P; tipke S&P, ki so enake tistim v RUN, se ne kopirajo. Skupina se določi takole: datoteka z WAV ali s «SSB» v imenu → glasovna sporočila; «Digi» ali «RTTY» v imenu ali `{TX}` v besedilu → RTTY; sicer CW. Spremenljivke N1MM se pretvorijo (`{SENTRST}` → 599, `#` → `{NR}`); tiste, ki jih YA-CONTEST ne pozna, se odstranijo.

## 7. CW

### Oddaja

Keyer se izbere v **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Nastavitve › Radio, keyer in zvok › Tipkanje CW):

| Izbira | Kako oddaja |
|---|---|
| none | brez keyerja |
| winkeyer | WinKeyer na izbranih vratih; hitrost, teža in časi PTT (trenutnega pasu) prihajajo iz YA-CONTEST |
| dtr / rts | linija DTR ali RTS serijskih vrat (tudi istih kot CAT, prek notranjega mostu) |
| audio | ton CW v zvočni vhod radia, ki ostane v USB/AM/FM; sporočila, pritisnjena eno za drugim, se postavijo v vrsto |
| cat | CW ustvari radio prek CAT, če Hamlib to omogoča |

Pri DTR/RTS, če PTT uporablja isto linijo kot keyer, ločen PTT ni uporabljen.

**Hitrost.** PgUp / PgDn: ±2 WPM, takoj tudi na keyerju (od 10 do 60 WPM). Hitrost ostane shranjena. V makrih jo `<` in `>` spreminjata za del besedila; če med tem delom pritisnete PgUp ali PgDn, razlika ostane.

**CW prek CAT.** Hitrost iz YA-CONTEST gre tudi v keyer radia, če ta sprejme ukaz; sicer ostane tista, ki je nastavljena na radiu. Radii **Yaesu** (npr. FTDX10, FT-891) oddajajo samo cele besede: kar natipkate na CW tipkovnici, gre ven ob presledku ali po kratkem premoru, vsaka beseda pa počaka na konec prejšnje. Icom, Kenwood in Elecraft sprejmejo tudi posamezne črke. **CW tipkovnica prek CAT** (Nastavitve › Radio, keyer in zvok) ponuja izbiro: samodejno, črka za črko, po celih besedah. Če kaj ne deluje, vklopite **Podrobni dnevnik**: datoteka `dettaglio.log` v diagnostični mapi pove, kaj je šlo ven, kdaj in s kakšno napako.

**Teža.** **Peso del CW** (Teža CW): 50 = normalna (črtica = 3 pike), višja = težji znaki, od 25 do 75. Velja za DTR/RTS, WinKeyer in audio.

**Esc** takoj ustavi oddajo, ne glede na to, kje je fokus.

Oddano besedilo se prikaže rdeče v plošči **Testo ricevuto** (Sprejeto besedilo), v novi vrstici, **znak za znakom, tako kot odhaja** (z WinKeyerjem in s keyerjem na DTR/RTS; pri CW prek CAT celotno takoj ob začetku), če je plošča vidna (CW z vklopljenim dekoderjem). Če prekinete s tipko **Esc**, vidite, do kod je oddaja prišla.

### CW tipkovnica (Ctrl+K ali Alt+K)

Samo v CW. **Ctrl+K** ali **Alt+K** odpre okence **Tastiera CW** (CW tipkovnica):

- ob odprtju se vklopi PTT (po preverjanju dela več operaterjev in ojačevalnika);
- vsak vpisani znak se takoj odda (pri CW prek CAT na radiih Yaesu vsaka beseda); brisanje ne prekliče že oddanega;
- **Enter** ali znova **Ctrl+K** / **Alt+K** zapre okence po zadnjem znaku v vrsti in izklopi PTT;
- **Esc** takoj ustavi oddajo in zapre okence, tudi med čakanjem na zadnjo besedo;
- poslano besedilo se prikazuje rdeče v Testo ricevuto, tako kot odhaja.

V RTTY pa **Ctrl+K** / **Alt+K** premakne kazalec v polje prostega besedila (glejte poglavje RTTY).

Potreben je nastavljen CW keyer; v drugem načinu dela program javi «Tastiera CW: passa prima in CW» (CW tipkovnica: najprej preklopite na CW).

### Sprejem: dekoder in slap

Z vklopljenim **Decodificatore CW** (Dekoder CW; privzeto vklopljen) v načinu dela CW plošča **Testo ricevuto** (Sprejeto besedilo) prikazuje besedilo, dekodirano iz zvočnega vhoda iz radia, nad njim pa **vodoravni slap**. Dekoder izhaja iz CWKey avtorja IZ0JNY.

- Dekoder zajame signal znotraj filtra CW, prebranega iz radia (če ga radio ne sporoči, velja vrednost v **Filtro CW della radio** (CW filter radia; privzeto 500 Hz)), okoli **Pitch CW** (Višina tona CW; privzeto 600 Hz) in mu sledi.
- **DeepCW** (nevronska mreža avtorja e04, prenos IZ0JNY) veliko bolje zajame šibke signale in signale s QSB, z zakasnitvijo besedila okoli 2 sekundi; hitrost in zajem ostaneta na klasičnem dekoderju. V paketu za Windows 7 ga ni.
- Statusna vrstica plošče prikazuje hitrost (z «~», dokler ni zajet), dekodirano frekvenco, višino tona, SNR in ali je DeepCW dejaven.

**Slap CW.** Čas teče od leve proti desni (sedanjost desno), frekvenca je navpično. Pas dekodiranega signala je poudarjen, pod njim pa se pojavljajo dekodirane črke, poravnane z znaki.

| Miška | Učinek |
|---|---|
| klik na sled | s povezanim radiem se radio preuglasi na signal, ki pade na pitch (ničelni utrip); brez radia se dekoder preuglasi na to frekvenco |
| klik z desnim gumbom na sled | split: oddajna frekvenca gre na kliknjeni signal, sprejem ostane, kjer je; desni gumb na črti pitch = split izklopljen |
| kolešček | vidne sekunde (od 3 do 20): manj sekund = hitrejši pomik in širši znaki |
| Ctrl + kolešček | intenziteta |
| Shift + kolešček | belina pri močnih signalih: pri 0 se lestvica konča pri zeleni |

Spustni meni v glavi plošče izbira vidne sekunde: 3, 5, 8, 10, 15, 20 s (privzeto 10); izbira ostane shranjena.

Dekodirano besedilo ne prikazuje časov; s časi UTC se zapisuje v datoteko `log/decodifica_AAAAMMGG.txt`.

**Klicni znaki iz dekoderja.** Program bere dekodirano besedilo in iz njega izlušči klicni znak tudi takrat, ko pride «zlepljen», kot se dogaja pri resničnih signalih: v «CQCQW3RJ W3R J W3RJ» loči spredaj prilepljeni CQ, združi razdeljene koščke («W3R J» → W3RJ) in obdrži obliko, ki se največkrat ponovi. Klicni znak velja, če je prišel dvakrat ali po CQ, TEST, DE ali QRZ; MASTER.SCP, call history in dnevnik ga potrjujejo (klicni znak, ki ga podatkovne zbirke ne poznajo, mora biti ponovljen tudi po CQ). Ko ga prepozna, se klicni znak v sprejetem besedilu obarva **zeleno** (klik na «CQCQW3RJ» vstavi W3RJ v polje), pod poljem in na vrhu check partial se prikaže **«Dal decodificatore: W3RJ (CQ)»** (Iz dekoderja; klik = v polje), v band map pa nastane spot **SKM** na njegovi frekvenci. V **S&P**, če je polje klicnega znaka prazno, se klicni znak vstavi sam (potrditveno polje **Nominativo dal decodificatore** (Klicni znak iz dekoderja), privzeto vklopljeno; nikoli za dvojnik); v **RUN** se polje ne spremeni: zadostuje klik. Po QSY za več kot 150 Hz se začne znova.

**Zvočni skimmer (prepustni pas sprejemnika).** Ko je potrditveno polje vklopljeno (privzeto), gre isti zvok iz radia tudi v skimmer, ki dekodira **hkrati vse CW znotraj filtra** (ton od 200 do 3200 Hz, do 8 signalov, najmočnejši najprej, ločeni tudi samo za 70 Hz), ne le tistega na pitchu. Klicni znaki, ki kličejo **CQ ali TEST** (npr. «CQ IZ0JNY», «TEST IZ0JNY») ali se ponavljajo, gredo v band map kot spoti **SKM** (svetlomodri romb, «SKM nn wpm»), na dejanski frekvenci: dial + (ton − pitch), obrnjeno v CW-R. Na HF tisti, ki odgovarja drugi postaji, ne gre tja; to se spremeni v **Filtri › Skimmer: anche chi è in QSO** (Filtri › Skimmer: tudi tisti v zvezi; poglavje 11). Da bi jih videli več, se splača širok filter (2,4–3 kHz): privzeti namenski filter za CW je 600 Hz, razširite ga s Ctrl+Shift+F ali v nastavitvah (poglavje 10); med oddajo skimmer ne posluša in po vsakem QSY začne znova. Statusna vrstica plošče prikazuje, koliko kanalov je odprtih in koliko spotov je dal. Dobro obvlada čiste signale od okoli 5 dB nad šumom v 500 Hz (okoli 10 dB v njegovem kanalu 31 Hz), tudi pri 38 WPM; pri QRM, močnem QSB ali nepravilnem ročnem tipkanju lahko znake izgubi ali zamenja, zato velja samo tisto, kar se ponavlja ali sledi CQ/TEST.

**Dekodiranje, vodeno z MASTER.SCP in call history.** S potrditvenim poljem, privzeto vklopljenim (Impostazioni › Radio, keyer e audio, velja za CW in RTTY), se klicni znaki iz dekoderja in iz skimmerjev primerjajo s tistimi, ki jih pričakujete slišati: MASTER.SCP/Master.dta, call history, klicni znaki že v dnevniku in klicni znaki v band map (zadnja dva imata večjo težo). Primerjava upošteva značilne napake načina dela: v CW zamenjane, izgubljene ali odvečne pike in črtice (E↔T, S↔H, H↔5), lažni E ali T spredaj ali zadaj, razdeljen znak ali dva združena (W → AT), neprepoznan znak «*»; v RTTY izgubljen preklop črke/številke (DLQABC → DL1ABC) in napačni biti kode; v obeh besede, zlepljene zaradi izgubljenega presledka («DL1ABCTEST»). Več kopij istega klicnega znaka z različnimi napakami se sešteva. Pravila: prebrani klicni znak, ki je že na katerem od seznamov, se **ne spremeni**, razen ob precej močnejših dokazih; klicni znak pravilne oblike, ki ga ni na nobenem seznamu (**nova postaja**), ostane, kot je, z **«?»**, in se popravi samo, če je kandidat že v dnevniku ali v band map; besedilo, ki ni klicni znak («TDL1ABC», «W*WP»), se popravi samo, če je kandidat jasno najverjetnejši. **Sprejeto besedilo se nikoli ne prepiše**: v oknu ostane dekodirano; predlog «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» prikazuje poleg prebrano besedilo; **negotov** klicni znak se prikaže z **«?»** in bledeje, v S&P pa gre sam v polje samo, če je prišel enak večkrat brez popravkov (nova postaja), nikoli, če gre za negotov popravek; v band map je negotov spot SKM v ležečem tisku z «?» in «forse …» (morda …, najverjetnejša druga možnost), popravljeni ima v komentarju «letto …» (prebrano …). V RTTY se klicni znaki, klicani po CQ/TEST/DE/QRZ ali ponovljeni (tudi v besedah { } Repeat Match), poudarijo in predlagajo kot v CW, polje pa se samo ne izpolni. V tekmovanjih, ki prepovedujejo podatkovne zbirke (npr. WRTC), se uporabljajo samo klicni znaki iz dnevnika. Meritve na preizkusni mizi (`YaBench calls`, sintetični zvok z resničnimi klicnimi znaki iz MASTER.SCP, vsak peti odstranjen s seznama kot nova postaja): pravilni klicni znaki v CW z 52 na 55 % (58 % z band map), v RTTY z DeepRTTY s 66 na 68 % (73 % z band map; pri −12 dB s 24 na 34 %, 48 % z band map), noben pravilen klicni znak spremenjen v napačnega in nobena nova postaja pokvarjena; podrobnosti v tools/bench/README.md.

## 8. RTTY

### Oddajanje

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Nastavitve › Radio, keyer in zvok › Oddajanje RTTY):

| Izbira | Kako oddaja |
|---|---|
| afsk | zvočni toni (mark in space) proti postaji, iz zvočne kartice, iz zvoka prek LAN ali prek TCI |
| fsk-dtr | FSK na liniji DTR serijskih vrat |
| fsk-rts | FSK na liniji RTS |
| fsk-uart | FSK iz serijskih vrat s hitrostjo 45,45 Bd |

**Tono mark** (Ton mark; privzeto 2125 Hz; pri starejših postajah lahko uporabite 1275) in **Shift** (privzeto 170 Hz) veljata za oddajanje AFSK in za sprejem. Spremenite ju lahko tudi v stolpcu RTTY (spodaj, «Sprejem»). Hamlib ne sporoča tona mark radia: pri FSK vpišite tukaj enako vrednost, kot je v meniju radia.

**FSK na DTR/RTS in skupna vrata.** Vrata FSK so tista, izbrana v **Porta FSK** (Vrata FSK); če je polje prazno, vrata PTT na liniji, sicer vrata CW na DTR/RTS (npr. vmesnik na COM2), sicer vrata CAT. Tako so lahko FSK, CW in PTT na istih vratih. Če je izbran FSK, linija ali vrata pa niso na voljo, program **ne oddaja** in to sporoči: s postajo v RTTY bi zvok AFSK dal samo mark.

**Ritardo PTT → RTTY** (Zakasnitev PTT → RTTY; privzeto 150 ms): pred prvim znakom. V AFSK se oddaja ton mark, v FSK ostane PTT vklopljen na mark; sprejemna postaja se ujame in ne izgubi prvih črk. Na pasu s predojačevalnikom na drogu zakasnitev ne gre pod izbrano najmanjšo vrednost (poglavje 10). V FSK radio oddaja takoj, ko se vklopi PTT: tam je potreben sequencer.

Oddano besedilo se prikaže z rdečo v podoknu **Testo ricevuto** (Sprejeto besedilo), v novi vrstici, **sproti, ko odhaja**: v FSK znak za znakom, kot ga pošilja tipkač, v AFSK po časovnem poteku oddaje (zakasnitve PTT, ton mark, približno 165 ms na znak pri 45,45 Bd). Sporočilo AFSK, sproženo, medtem ko je drugo v etru, počaka na svojo vrsto. Z **Esc** se ustavi vse, tudi čakajoča sporočila, odmev pa se ustavi tam, kjer se je ustavila oddaja. V datoteki `decodifica_AAAAMMGG.txt` je označeno z `[TX]`.

### Prosto besedilo RTTY

Pod sprejetim besedilom je, samo v RTTY, polje z 2–3 vrsticami za pisanje prostega besedila, kot oddajno okno programa MMTTY (na majhnih zaslonih samo ena):

| Tipka | Kaj naredi |
|---|---|
| Enter ali rdeči gumb **TX** v podoknu | odda napisano besedilo (z novo vrstico pred in za njim, če je vklopljeno ustrezno polje makrov RTTY) in izprazni polje |
| Shift+Enter | nova vrstica znotraj polja, brez oddajanja |
| Esc | izprazni polje |
| Ctrl+K, Alt+K | v RTTY premakneta kazalec v polje |

**Oddajaj med tipkanjem** (neobvezno, okno makrov, razdelek RTTY): PTT se vklopi ob prvem znaku in črke gredo ven takoj, brez čakanja na Enter. **Enter** (ali **TX**) konča po zadnji, **Esc** ustavi vse; po 20 sekundah brez tipkanja se oddaja konča sama. Brisanje ne prekliče že oddanega. V FSK gredo ven, ko ne tipkate, znaki mirovanja, ki sprejemno postajo ohranjajo sinhronizirano; v AFSK gre besedilo ven po skupinah in v premorih ni tona.

### Sprejem

V RTTY podokno **Testo ricevuto** (Sprejeto besedilo) na levi prikazuje besedilo jedra IonoTTY avtorja OK2ZAW, na desni pa **stolpec** s spektrom in **navpičnim slapom**, **križem za uglaševanje**, nastavitvami RTTY in gumbi za **uglaševanje radia** (pod križem ali ob njem, če je podokno nizko). Statusna vrstica je v naslovu.

| Element | Kaj naredi |
|---|---|
| statusna vrstica | shift, sredina para (z odmikom AFC), SNR, ujeto / iskanje, obrnjeno, izločen ton |
| decoder: C (DeepRTTY) / A / B | kateri dekoder je prikazan; izbira ostane med zagoni (privzeto C) |
| AFC | dekoder sledi sredini para v območju ±60 Hz (izklopljeno: ±20 Hz). Privzeto vklopljeno |
| ATC | izravna oba tona: selektivni feding (izginjanje enega tona) ne povzroči izgube znakov. Privzeto vklopljeno |
| { } | Repeat Match vklopljen ali izklopljen. Privzeto vklopljen |
| mark / shift | tona v Hz: vpišete ju in potrdite z Enter ali uporabite puščici gor/dol in kolesce (±5 Hz). Dekoder, slap, križ in filter radia jima sledijo |
| filter (npr. 250 Hz) | širina, prebrana iz radia; klik = ozek / širok |
| Altre… (Več) | odpre Impostazioni › Radio, keyer e audio (Nastavitve › Radio, tipkalo in zvok) |

AFC, ATC, { }, mark in shift veljajo takoj in ostanejo shranjeni.

**Križ za uglaševanje.** Kot XY scope v MMTTY: mark nariše vodoravno elipso (M), space navpično (S). Pri pravilni uglasitvi sta elipsi ravni in tvorita križ; če se nagneta in skrajšata, signal ni uglašen; če ena izgine, je shift drugačen ali pa ta ton manjka. Križ uporablja nastavljena tona, ne tistih, ki jima sledi AFC, zato se vidi, koliko manjka.

**Uglaševanje radia.** Za tiste, ki radio uporabljajo na daljavo in nimajo pred seboj gumba za uglaševanje: **−** in **+** premakneta radio za 1 kHz, 100 Hz ali 10 Hz (če ju držite, se premikanje nadaljuje), kolesce miške nad podoknom za 10 Hz (s Shift 100 Hz); vrstica RIT premakne samo sprejem za 10 Hz, klik na «RIT» pa ga ponastavi na nič. **Centra** (centriraj) premika radio, dokler zajeti signal RTTY ne pade na nastavljena tona. V vseh načinih dela kolesce deluje tudi na frekvenci zgoraj: spreminja se števka pod miško. Med oddajanjem se radio ne premika. Če je podokno premajhno, se gumbi ne prikažejo in ostane kolesce na frekvenci.

### Trije dekoderji

| Dekoder | Kaj je |
|---|---|
| A | dekoder IonoTTY s filtrom tonov **raised cosine** (−6 dB = modulacijska hitrost), kot 2Tone |
| B | dekoder IonoTTY z drsečo vsoto, ATC in bayesovskim časovnim usklajevanjem; bolje prenaša flutter in feding |
| C | **DeepRTTY**, nevronska mreža avtorja e04: daleč najboljši pri 45,45 Bd in 170 Hz |

Dekoder C deluje samo pri 45,45 Bd s shiftom 170 Hz. Če ne teče (drugačen shift) ali je en ton izločen, se pri izbranem C prikaže A. Če je na voljo MASTER.SCP, ga dekoder C uporablja za popravljanje klicnih znakov. Na računalnikih brez AVX2 in z 1–2 procesorjema dekoder C deluje v lahkem načinu (besedilo z zakasnitvijo približno 4 s).

Meritve na preskusni postavitvi (december 2026, napake v znakih): v belem šumu C ne greši do −6 dB in pri −9 dB greši v 2 %, medtem ko A in B izgubita 4–14 % tudi pri močnem signalu. Edini primer, ko A premaga C, je CW 60 Hz poleg signala. Raised cosine zniža povprečno napako A s 16,1 na 15,4 %; pri B jo poslabša, zato je samo pri A.

### Slap RTTY

Frekvenca vodoravno. Zgoraj spekter (10 dB na razdelek), pod njim slap z najnovejšo vrstico na vrhu. Oranžni črti sta mark (polna) in space (črtkana), s pasom ±0,8 Bd; zeleni trikotniki kažejo, kje AFC dejansko sledi signalu (ko je ujet in je SNR vsaj 6 dB). Pod miško dve črtkani črti kažeta, kam se s klikom premakneta mark in space, ter frekvenco v Hz. Spodaj desno: AFC, SNR, REV pri obrnjenem signalu, širina.

**Širina.** Z zvočno kartico ali zvokom prek LAN je okno **600 Hz okoli para** (kolesce: 600, 500, 350 Hz): postaja je signal že filtrirala, filtri RTTY so ozki. SDR v RTTY zaenkrat služi samo skimmerju (poglavje 10), ne temu slapu.

| Miška | Učinek |
|---|---|
| klik na sredino med sledema | uglaševanje: mark in space se premakneta okoli kliknjene točke |
| klik na ton (mark ali space) | ga **izloči** (mute v slogu 2Tone), uporabno pri QRM na enem tonu: dekodira se iz drugega |
| ponovni klik na izločeni ton ali na sredino para | ton se vrne: spet iz obeh |
| desni klik | toni HAM: vrnitev na mark in shift iz nastavitev |
| kolesce | širina (navzgor = ožje) |
| Ctrl + kolesce | svetlost |
| Shift + kolesce | kontrast |

Širina, svetlost in kontrast ostanejo shranjeni. Izločeni ton je zasenčen s sivo in ima «✕» na oznaki; izločanje velja za dekoderja A in B.

### Repeat Match

Zamisel iz programa 2Tone (G3YYD). V tekmovanju se klicni znaki in tekmovalne izmenjave ponavljajo («IC8TEM IC8TEM», «599 123 123»). Ko se beseda ponovi, se kopije združijo: pri A in B **bit za bitom** (LLR bitov), pri C **znak za znakom** (zanesljivost mreže). Združena beseda se prikaže **v { }**, svetlo modro, na koncu prikazane besede, če se razlikuje od besed, sprejetih tik pred tem. Upoštevajo se besede z vsaj 3 znaki, iskane med zadnjimi 12.

### Klikljivo besedilo, številke in črke

| Miška na besedilu | Učinek |
|---|---|
| klik na besedo | v polje klicnega znaka |
| Ctrl + klik na klicni znak | na čakanju: po zvezi, ki poteka (glej spodaj) |
| Shift + klik | celotna izmenjava vrstice (glejte spodaj); če v vrstici ni izmenjave, beseda v polje izmenjave |
| klik na število, na 6-mestni lokator ali na besedo samo iz črk Q…P; ko je klicni znak že vpisan, tudi na oznako brez številk (KR, MA) | celotna izmenjava vrstice, kot Shift + klik |
| vlečenje | izbere; klik uporabi izbor |
| desna tipka na besedi | črke ↔ številke (npr. «TOO» → «599», «QPQ» → «101»); ponovno — vrnitev na sprejeto obliko |

Besede, pretvorjene z desno tipko, so prikazane oranžno.

**Brisanje besedila.** V CW **desna tipka** na Sprejetem besedilu, v RTTY pa desna tipka stran od besed, odpre meni **Izbriši besedilo**.

**Klicni znaki na čakanju.** Medtem ko delate eno postajo, **Ctrl + klik** na klicni znak druge to postavi na čakanje; v RTTY je vrstica nad prostim besedilom. Kako deluje, je opisano v poglavju 5, «Klicni znaki na čakanju (Alt+A)».

**Izmenjava celotne vrstice.** Klik na izmenjavo izpolni vsa polja naenkrat, pri čemer ponovljene vrednosti vzame samo enkrat: «599 123 123» → 599 in 123; «599 KR KR» → 599 in KR; «599 05 MA 05 MA» → 599, 05 in MA. Klicni znaki, TU, DE, BK in druge službene besede se preskočijo. Če se ponovitve ne ujemajo («599 123 128»), gre v polje najverjetnejša vrednost (tista s seznama, nato najpogosteje ponovljena, nato najbližja zaporedni številki, ki je bila od iste postaje že sprejeta) in pod polji se prikaže **«scambio incerto: Nr 123/128 — controlla»** (negotova izmenjava – preverite), dokler polj ne spremenite. Velja v vseh tekmovanjih RTTY in v drugih digitalnih načinih.

**Izgubljene številke (izgubljen FIGS).** V RTTY lahko število prispe kot črke: deset črk zgornje vrste (Q W E R T Y U I O P) so številke 1…0. Vrednost, poslana v številsko polje (RST, zaporedna številka, cona…), se pretvori sama, a samo, če je rezultat za to polje verjeten (RST 5x9, cona CQ 1–40…). V črkovnih poljih in v klicnem znaku se nič ne spremeni. Vrednost gre v prvo prazno polje izmenjave (ali s 599/59), RST se preskoči.

### QTC v WAE v RTTY

Ko je seja QTC odprta (Ctrl+Z) v sprejemu, vrstice sprejetega besedila same izpolnijo tabelo, bodisi s presledki (`0000 IC8TEM 999`), z vezaji (`0000-IC8TEM-999`) ali s poševnicami; glava `QTC 43/8` izpolni serijo.

Vrstice išče majhna **nevronska mreža**, ki teče na računalniku, brez interneta: uro, klicni znak in številko prepozna tudi, kadar je kakšen znak popačen ali je okoli drugo besedilo. Vrstice, o katerih je prepričana, postanejo zelene, druge **rumene**: poglejte besedilo, nato potrdite z **OK** ali zahtevajte **AGN**. Če ista vrstica pride dvakrat različno, ostane rumena, dokler se kopiji ne ujemata.

> ⚠ Pozor: Pri veliko napakah v sprejemu je lahko napačna tudi zelena vrstica: znak, ki se je spremenil v drug možen znak (DL5JS → DL6JS), se iz besedila ne vidi. Če ste v dvomih, zahtevajte AGN. Mreža je naučena na računalniško ustvarjenem besedilu RTTY, ne na posnetkih z etra.

## 9. SSB, glasovna sporočila in QTC

### Glasovna sporočila kot v WavPTT

V SSB, FM in AM tipke F1–F12 predvajajo vsaka svojo datoteko WAV, z vklopljenim PTT. Tipka, pritisnjena med oddajanjem, gre **v čakalno vrsto**: 50 ms premora in PTT ostane vklopljen. **Esc** prekine in izprazni čakalno vrsto.

V **Impostazioni › Macro e messaggi vocali…** (Nastavitve › Makri in glasovna sporočila…), razdelek Fonia (Fonija):

| Polje | Kaj naredi |
|---|---|
| Volume (glasnost) | logaritemska: 0 = tišina, 1 ≈ datoteka nespremenjena (privzeto), 50 ≈ ×32, 100 = ×1000; vrhovi nad maksimumom se omejijo |
| Filtro (filter) | brez, 300–2700 Hz (privzeto), 500–2400 Hz, 500–2100 Hz: pasovni Butterworthov filter 4. reda, za kompresorjem |
| Compressore (kompresor) | Spento (izklopljen), 3 (privzeto) … 13 dB: 2:1, najmočnejši vrhovi se znižajo za toliko dB, nato enako število dB ojačanja |
| Ritardo PTT → voce (ms) (zakasnitev PTT → glas, ms) | čakanje med vklopom PTT in začetkom sporočila, 0–300 (privzeto 100) |

Za vsako tipko vrstica **SSB F1…F12**:

| Element | Kaj naredi |
|---|---|
| Etichetta (oznaka) | besedilo na gumbu |
| Testo (besedilo) | opomnik, kaj sporočilo pove |
| File WAV (datoteka WAV) | datoteka; z gumbom **…** jo izberete in se prekopira v mapo `WAV` profila |
| ▶ | poskusno poslušanje na privzeti zvočni kartici, brez PTT, z izbrano glasnostjo, filtrom in kompresorjem |
| ■ | ustavi poslušanje |
| composta (sestavljeno) | za datoteko klicni znak, izgovorjen črko za črko |
| vpiše | tipka vpiše tudi zvezo, kot `{LOG}`; velja tudi brez datoteke WAV, če pozdrav povete sami |

**Sestavljeni glas.** V mapo `voce` profila (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**, Nastavitve › Makri in glasovna sporočila… › Sestavljeni glas › Odpri mapo) shranite po en posnetek za vsako črko in številko: `a.wav` … `z.wav`, `0.wav` … `9.wav` ter `stroke.wav` za poševnico «/». Sporočilo, označeno s «composta», izgovori klicni znak iz polja s temi posnetki.

> ℹ Opomba: V Linuxu in macOS imena datotek razlikujejo velike in male črke: uporabljajte male (`a.wav`).

**TCI.** Z **Audio e PTT via TCI** (Zvok in PTT prek TCI, poglavje 10) gredo sporočila na postajo SunSDR/ExpertSDR prek TCI, skupaj s PTT, namesto iz zvočne kartice.

Gumb F med oddajanjem prikazuje spodaj desno `▶ Fn etichetta`. Če datoteka manjka, program to sporoči.

### Snemalnik zvez

V **Nastavitve › Radio, keyer in zvok… › Zvok** **Snemalnik zvez** shrani košček zvoka za vsako zvezo: privzeto od 10 sekund pred do 15 sekund po vpisu v dnevnik. Dokler ga ne vklopite, je izklopljen. Zvok jemlje z vhoda, izbranega v istem razdelku, pri omrežnih radiih pa iz omrežja.

Datoteke WAV so v mapi poleg dnevnika, približno 0,4 MB na zvezo. Nad največjim prostorom (privzeto 2 GB na dnevnik) se brišejo najstarejši. Ponovno poslušanje: Ctrl+desni klik na zvezo v dnevniku, **▶ Ponovno poslušaj to zvezo**. Predvajanje gre v slušalke računalnika, nikoli v radio, in se ustavi, če oddajate; če se ne začne, izberite **Uscita per l'ascolto** (Izhod za poslušanje; tu spodaj).

### Predvajanje zadnjih 30 sekund

Niste razumeli klicnega znaka ali številke? Z vklopljenim **Riascolto degli ultimi 30 secondi** (Predvajanje zadnjih 30 sekund) v **Impostazioni › Radio, keyer e audio… › Audio** (Nastavitve › Radio, keyer in zvok… › Zvok; privzeto je izklopljeno) vam **Alt+Y** znova predvaja to, kar ste pravkar sprejeli; ob ponovnem pritisku preneha. **Alt+Shift+Y** to shrani v datoteko. Enako z oznako **↺ 30 s** v spodnji vrstici: klik za poslušanje, desni klik za shranjevanje.

- Zvok ostane samo v pomnilniku, dokler ga ne shranite. Datoteke `ascolto_…wav` z datumom, uro, klicnim znakom, pasom in načinom dela gredo v zvočno mapo poleg dnevnika in se ne brišejo same.
- Vaših oddaj v posnetku ni. Če oddajate, se predvajanje ustavi.
- Sliši se iz **Uscita per l'ascolto** (Izhod za poslušanje), torej iz slušalk računalnika: izberite ga v istem razdelku **Audio** (Zvok). Predvajanje se ne začne, če sta ta izhod in **Uscita (verso la radio)** (Izhod, proti radiu) oba nastavljena na «predefinito» (privzeto), če sta ista kartica ali imata isto ime ali če izbrane kartice ni več. Sporočilo «Riascolto fermo: …» (Predvajanje ustavljeno: …) pove razlog. Velja tudi za posnete zveze.
- Pri IF 12 kHz z zvočne kartice ne prihaja zvok za predvajanje.

### Zmanjšanje šuma pri sprejemu (RNNoise)

> **POMEMBNO – posluša se iz PC, ne iz postaje.** Očiščeni zvok gre **samo v slušalke ali zvočnike, priključene na PC** (izhod, izbran v **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Nastavitve › Radio, keyer in zvok › Zvok › Izhod za poslušanje)). Zvočnik in priključek za slušalke **postaje** še naprej dajeta izvirni zvok z vsem šumom: program tega ne more spremeniti. Zmanjšajte glasnost postaje (ali priključite slušalke na PC), sicer boste slišali oba zvoka hkrati, zamaknjena za nekaj deset milisekund. Ob prvem vklopu program na to opozori.

V SSB, AM in FM lahko program očisti sprejeti zvok z **RNNoise**, majhno nevronsko mrežo za odstranjevanje šuma iz glasu (Xiph.Org, licenca BSD). To je preizkusna funkcija, **privzeto izklopljena**.

Pot signala: zvok iz postaje (isti **Ingresso (dalla radio)** (vhod iz postaje) kot za dekoderje ali omrežni zvok postaje z **Audio dalla rete** (zvok iz omrežja)) → 48 kHz → RNNoise v kosih po 10 ms → mešanje z izvirnikom → **Uscita per l'ascolto** (izhod za poslušanje) PC.

| Polje (Impostazioni › Radio, keyer e audio › Audio) | Privzeto | Kaj naredi |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (zmanjšanje šuma v SSB, nevronska mreža RNNoise) | izklopljeno | vklopi očiščeno poslušanje v slušalkah PC |
| Uscita per l'ascolto (cuffie del PC) (izhod za poslušanje, slušalke PC) | privzeto | zvočna kartica ali slušalke PC; **ne** zvočna kartica, priključena na postajo (ta služi za oddajanje). Za ponovno poslušanje jo je treba izbrati, ne pustiti privzete |
| Miscela (% di audio ripulito) (mešanica, % očiščenega zvoka) | 70 | 100 = samo očiščen zvok; 70 = 70 % očiščenega in 30 % izvirnega; 0 = samo izvirni |
| Riserva audio (ms) (zvočna rezerva, ms) | 30 | rezerva med vhodom in izhodom: višja = manj prekinitev, a večja zakasnitev (z omrežnim zvokom postaje vsaj 60) |

**Ctrl+Shift+N** (ali klik na `NR` v spodnji vrstici ali **Visualizza › Riduzione del rumore in SSB** (Pogled › Zmanjšanje šuma v SSB)) ga vklopi in izklopi.

**Samo v foniji.** V CW, RTTY in digitalnih načinih zvok gre skozi **nespremenjen**: mreža stalne tone zamenja za šum in jih odstrani (v preskusih od 0 do −50 dB glede na nivo, torej nepredvidljivo). Slušalke PC kljub temu še naprej igrajo.

> ℹ Opomba: Vhodna kartica ostane odprta tudi za dekoderja CW in RTTY: Windows in macOS to vedno omogočata; v Linuxu je potreben PulseAudio ali PipeWire (ali naprava ALSA «default» z dsnoop), sicer je eden od njiju ne more odpreti in program to sporoči.

**Kaj pričakovati** (meritve s sintetičnim glasom, filtriranim 300–2700 Hz, in šumom v istem pasu):

| Signal/šum | Mešanica 70 % | Mešanica 100 % |
|---|---|---|
| 20 dB | šum med besedami −9 dB, glas nespremenjen | šum −16 dB, glas nespremenjen, nekaj artefaktov |
| 10 dB | šum −10 dB, glas −2 dB, razumljivost nespremenjena | šum −26 dB, glas −2 dB, razumljivost nekoliko nižja |
| 5 dB | šum −10 dB, glas −4 dB | glas −6 dB: izgubljajo se deli besed |
| 0 dB | brez prednosti | odstrani tudi glas (−14 dB) |

V praksi: pri **močnih in srednjih** signalih je poslušanje veliko manj utrujajoče (šum med besedami izgine); pri signalih **na meji** zmanjšajte mešanico ali funkcijo izklopite, ker lahko mreža odstrani tudi šibek glas. Zato je privzeta mešanica 70 %.

**Zakasnitev in CPU.** Približno 60–70 ms od vhoda do slušalk (10 ms kartica, 20 ms mreža, rezerva, 10 ms izhod). RNNoise porabi približno 1–2 % enega jedra (0,12 ms na vsakih 10 ms zvoka na Xeonu 2,3 GHz) in manj kot 1 MB pomnilnika. V spodnji vrstici `NR 1,2 %` prikazuje porabo CPU; ko se z miško pomaknete nanj, se prikažejo zakasnitev, vrh, verjetnost glasu in prekinitve zvoka (tudi v diagnostični datoteki ob napaki).

**Zakaj model iz leta 2018.** Najnovejši model RNNoise (2025) odstrani glas SSB, ko so nizki toni pod 250–300 Hz odrezani, kot to stori vsak filter SSB (−20 dB tudi pri čistem glasu); model iz leta 2018 (RNNoise 0.1.1) ga pusti nedotaknjenega. Podrobnosti v `native/rnnoise/README.md`.

### QTC (WAE)

V tekmovanjih WAE se **seja QTC** odpre s **Ctrl+Z**; dokler je zaprta, njeno podokno ni vidno. Vsak Ctrl+Z preide v naslednje stanje: **sprejem**, **oddaja**, zaprta. Smeri, ki jih pravila ne dovoljujejo, se preskočijo: v CW in SSB ima evropska postaja samo sprejem, postaja zunaj Evrope samo oddajo. Za miško sta poleg polj dva gumba, **Ricevi QTC** (Sprejmi QTC) in **Trasmetti QTC** (Oddaj QTC), samo v tekmovanjih WAE; vklopljeni je zelen, ponovni klik sejo zapre.

Postaja, od katere sprejemate ali ki ji pošiljate, je tista v polju **Nominativo** (Klicni znak) spodaj levo.

**Serija.** `QTC 43/8` pomeni: serija številka 43 z 8 QTC. Prva številka šteje serije od 1 naprej in jo določi pošiljatelj; z zaporednimi številkami zvez nima nič. Pri oddaji jo vpiše program, pri sprejemu jo vpišete vi (ali pa jo program prebere iz besedila RTTY).

**Barve.** Vsako polje je rdeče, če podatek manjka, rumeno, če se ne ujema ali ga je treba preveriti, **zeleno, ko je podatek verjeten**: ura med 0000 in 2359, verjeten klicni znak, številka z 1 do 4 števkami. Zeleno pomeni «zapisano na možen način», ne «pravilno sprejeto»: 5, slišana kot 6, ostane zelena. Pri sprejemu klicni znak, ki ga ni ne v MASTER.SCP ne v dnevniku, ostane rumen; če je pravilen, se vrstica vseeno shrani.

**Sprejem**

| Gumb | Kaj naredi |
|---|---|
| Pronto (pripravljen) | sporoči, da lahko sprejemate (`QRV`) |
| Intest. AGN (glava AGN) | znova zahteva glavo, torej serijo in število QTC |
| AGN 1 … AGN 10 | znova zahteva to vrstico; ko prispe, nadomesti prejšnjo |
| AGN mancanti (AGN manjkajoče) | hkrati zahteva vse manjkajoče ali rumene vrstice; s številkami na levi sami izberete, katere |
| Tutto AGN (vse AGN) | znova zahteva celotno serijo |
| Roger | potrdi vrstico; v CW in SSB se odda samodejno z Enter na številki |
| OK | v RTTY: rumena vrstica je v redu taka, kot je |
| Salva (shrani) | vpiše QTC v dnevnik in zapre |

V **CW** in **SSB** vpišite narekovano vrstico in pritisnite **Enter** na številki: odda se roger (v CW samo `R`) in kazalec se premakne v naslednjo vrstico. V SSB roger izgovorite sami ali pa ga pove datoteka WAV, ki jo izberete z desnim klikom na gumb. V **RTTY** se vrstice same izpolnijo iz sprejetega besedila (glejte poglavje RTTY).

**Oddaja.** Ob odprtju so vrstice že pripravljene z najstarejšimi še ne predanimi zvezami: največ 10 na postajo, nikoli zveze s samo postajo. Zveza, ki je bila že poslana kot QTC, se ne pošlje znova, tudi če pozneje popravite njen klicni znak, uro ali številko; v dnevnikih, narejenih s starimi različicami, in v uvoženih jo lahko popravek vrne med tiste za pošiljanje: tam preverite.

| Gumb | Kaj naredi |
|---|---|
| Pronto? (pripravljen?) | vpraša, ali je druga postaja pripravljena (`QRV QTC?`, v RTTY `R U QRV BK`) |
| Manda intest. (pošlji glavo) | pošlje ali ponovi glavo |
| Manda 1 … Manda 10 (pošlji 1 … pošlji 10) | pošlje ali ponovi to vrstico; ✓ = že poslana |
| Manda tutto (pošlji vse) | samo RTTY: glava, vse vrstice in zahteva za potrditev |
| Manda scelte (pošlji izbrane) | ponovi vrstice, izbrane s številkami na levi |
| Prepara dal log (pripravi iz dnevnika) | znova sestavi serijo |
| Salva (shrani) | vpiše QTC v dnevnik |

V CW in SSB gre vrstica za vrstico: Enter pošlje vrstico in preide na naslednjo, vi počakate na roger. V SSB berete sami; če imate datoteke WAV s črkami in števkami, to naredi program.

V RTTY se vsak QTC odda **v svoji vrstici**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Shranjevanje prejetih QTC.** Ko pritisnete «Salva» (Shrani), zaprete ploščo ali preidete na drugo postajo, program pregleda serijo:

- če je **popolna in čitljiva** (toliko vrstic, kot jih navaja glava, nič v rumeni), se vpiše sama;
- če **kaj manjka**, vpraša, na primer «Ricevute 5 righe su 10 da W1AW: salvarle o cancellarle?» (prejetih 5 vrstic od 10 od W1AW: jih shranim ali izbrišem?), z razlogi: **Salva** (Shrani) obdrži popolne vrstice, **Cancella** (Izbriši) jih zavrže, **Continua a copiare** (Nadaljuj sprejem; tudi Enter in Esc) vrne k seriji.

Vrstice vedno pripadajo postaji, ki jih pošilja: če popravite njen klicni znak, mu sledijo, če vpišete drugo postajo, se najprej uredijo tiste. Če se program zapre z odprto serijo, se vrstice ne izgubijo: ob ponovnem odprtju piše «… righe QTC di … non ancora salvate: Ctrl+Z per riprenderle» (… vrstic QTC od … še ni shranjenih: Ctrl+Z za vrnitev).

QTC se vpišejo v dnevnik in rezultat naraste šele, ko so shranjeni: 1 točka na QTC, za obe postaji. Pri oddajanju «Salva» preveri klicni znak, serijo, ure, številke in omejitev 10 na postajo. Smer, ki je pravilnik ne dovoljuje, se označi, vendar se ne prepove. V datoteki Cabrillo so zapisani kot vrstice `QTC:`.

Besedila za roger, AGN, pripravljenost in zaključek spremenite z desnim klikom na ustrezni gumb.

**QTC v dnevniku.** Vsak QTC ima v dnevniku svojo vrstico, po časovnem zaporedju in v drugi barvi: v stolpcu Modo (način dela) je «RQTC» (sprejet) ali «SQTC» (poslan), kot v N1MM, v stolpcu Nominativo (klicni znak) postaja, s katero ste ga izmenjali, v stolpcih izmenjave serija, ura, klicni znak in številka, na koncu pa «QTC ricevuto» (sprejeti QTC) ali «QTC mandato» (poslani QTC). Z dvoklikom ali desnim klikom ga popravite, z Delete izbrišete (vpraša za potrditev); Ctrl+Shift+Z razveljavi spremembo in skupaj shranjeno serijo odstrani naenkrat.

**Okno QTC (Alt+Q).** Odpre ločeno okno za klicni znak v polju ali, če je prazno, za zadnjo zvezo. Za evropsko postajo se odpre v načinu **Ricezione** (sprejem): serija že ima število možnih vrstic (npr. «/10» ali «/3», če ste jih že sprejeli 7) in kazalec na številki serije, ki jo določi pošiljatelj; vrstice nad omejitvijo 10 QTC na postajo so onemogočene. V CW in SSB vpisujte narekovane vrstice (Enter na številki = naslednja vrstica); v RTTY kliknite na vrstice sprejetega besedila ali jih prilepite v polje «Riga» (vrstica). **Ctrl+Enter** shrani serijo; ob zaprtju okna veljajo ista pravila kot za ploščo. Zunaj Evrope (ali ko izberete «Invio» – pošiljanje) okno pripravi naslednjo serijo iz **čakalne vrste** še ne predanih zvez: največ 10, nikoli zvez s samo postajo, v okviru QTC, ki z njo še ostanejo, s številko serije, ki sledi zadnji poslani; **Trasmetti serie** (oddaj serijo) jo pošlje (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (označi kot predane) jo shrani in pripravi naslednjo.

**Opomnik.** Po zvezi s postajo, ki vam še lahko da QTC, se prikaže «QTC? 3 ancora possibili con W1AW» (še 3 možni z W1AW); **Shift+Alt+Q** pošlje «QTC?» v CW ali RTTY (v foniji se vpraša z glasom). Med vpisovanjem klicnega znaka vrstica pod polji navaja «QTC: 7 ricevuti, 3 ancora possibili» (7 sprejetih, še 3 možni).

**Smer QTC.** CW in SSB: samo od zunajevropskih postaj k evropskim. RTTY: pravila DARC (§12) pravijo «Only QTC traffic must be performed between different continents», torej med postajami različnih celin; za evropsko postajo je to isto kot «samo s preostalim svetom». Evropska postaja jih torej lahko v RTTY izmenjuje z vsem svetom zunaj Evrope, pravila pa dovoljujejo na primer tudi Japonska–Združene države: program sledi pravilom.

**Utež množiteljev.** V WAE nova država velja ×4 na 80 m, ×3 na 40 m in ×2 na 20, 15 in 10 m: vrstica pod polji in band map to prikazujeta («+4 molt.»). Za evropske postaje se W, VE, VK, ZL, ZS, JA, BY, PY in azijska Rusija štejejo po klicnih območjih: prenosna K1ABC/6 velja za območje za poševnico (W6).

## 10. Postaja, PTT, TUNE, omrežne postaje, ojačevalniki, rotatorji

Vse se nastavi v **Impostazioni › Radio, keyer e audio…** (Nastavitve › Radio, keyer in zvok…); po OK se povezava takoj znova vzpostavi. Vsako polje je opisano v poglavju 15.

### Povezava s postajo

| Povezava | Uporaba |
|---|---|
| nessuna radio (brez postaje) | frekvenca in način dela se spreminjata ročno |
| porta COM / USB (Hamlib) | Hamlib znotraj YA-CONTEST. S **Porta condivisa** (Skupna vrata) YA-CONTEST odpre vrata, Hamlib pa gre prek notranjega mostu: CAT, PTT, CW in FSK so lahko na istih vratih (npr. IC-7300) |
| Icom in rete LAN (Icom v omrežju LAN) | protokol RS-BA1, kot wfview: YA-CONTEST se prijavi prek UDP, Hamlib pa komunicira CI-V prek lokalnega mostu |
| Kenwood TS-890 / TS-990 in rete LAN (v omrežju LAN) | KNS: YA-CONTEST se prijavi, Hamlib pa komunicira CAT prek lokalnega mostu |
| rigctld esterno (zunanji rigctld) | demon Hamlib na vpisanem naslovu (privzeto 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (oddaljeni strežnik) | postaja prek strežnika IP-TRX-CTRL ob postaji: CAT, PTT, CW in zvok šifrirani v omrežju (glejte «Oddaljena postaja z IP-TRX-CTRL») |

Seznam postaj prihaja iz naložene knjižnice Hamlib (sicer iz `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache na vrhu, nato druge znamke. Za iskanje vpišite prve črke. Številka v oklepaju je model Hamlib.

Če postaja ne odgovori ali se kabel USB odklopi, program sam poskusi znova: ko se povezava vrne, nastavitev ni treba znova odpirati. Prebrana frekvenca gre v trak; način dela postaje spremeni način dela programa (v tekmovanju samo FT8/FT4 ali z aktivnim WSJT-X velja DATA/USB kot FT8/FT4). Program si zapomni zadnjo frekvenco na vsakem pasu in načinu dela. Če postaja frekvenco zavrne (pas, ki ga nima, presežena omejitev), se zaslon in dnevnik vrneta na dejansko.

**DATA pomeni.** Mnoge postaje uporabljajo način DATA (USB-D, LSB-D) tako za RTTY kot za glasovna sporočila iz računalnika. V **Impostazioni › Radio, keyer e audio…** (Nastavitve › Radio, keyer in zvok…) izberete, kaj pomeni za dnevnik: **secondo il contest** (glede na tekmovanje; privzeto), **RTTY** ali **SSB**. «Secondo il contest» pomeni SSB v tekmovanjih s fonijo ter brez RTTY in digitalnih načinov, v drugih RTTY. Pri SSB postaja ostane v DATA.

**CAT izgubljen.** Če se postaja ne odziva več, frekvenca postane rdeča z napisom «CAT perso», dnevnik pa nadaljuje z zadnjo prebrano. Ob prvi zvezi okno vpraša «Su che banda era il QSO con …?» (Na katerem pasu je bila zveza z …?): ← → spremeni pas, ↑ ↓ način dela, Enter potrdi, Esc pusti, kot je; potem ne vpraša več, dokler se CAT ne vrne. Tako narejene zveze imajo «⚠» v stolpcu Banda (pas) in gredo med zveze za preverjanje (poglavje 5). Ko se CAT vrne, se zaslon znova uskladi s postajo. Izklopi se s **Se il CAT cade** (Če se CAT prekine; poglavje 15).

**IC-9700: MAIN in SUB.** Program dela z MAIN, s katerega se oddaja. Ko pas zamenjate na plošči postaje in ob vzpostavitvi povezave, se lahko prikaže **ascolto 432,200 ?** (poslušanje): še ni znano, ali ste izbrali SUB ali pa je pas zamenjal MAIN.

- **Program to preveri sam**, preden odda, dodeli številko ali vpiše zvezo: za trenutek preide na MAIN in se vrne na SUB.
- Če je MAIN na drugem pasu, se sporočilo ne odda in zveza se ne vpiše. Dnevnik, številka in rotator preidejo na ta pas: poglejte številko in ponovite.
- Če postaja že oddaja ali ne odgovarja, se ne oddaja in ne vpiše: spustite PTT in ponovite.
- **Klik na «ascolto»** to odloči takoj: odtlej je MAIN na frekvenci, ki jo poslušate.

> ⚠ Pozor: Pri ročnem PTT program ne more preveriti vnaprej. Po menjavi pasu na plošči kliknite na **ascolto** (poslušanje) in šele nato oddajajte: do takrat ojačevalnik in rotator ostaneta na prejšnjem pasu.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (do ±9900 Hz), prikazan v stanju postaje.

**Namenski filter za vsak način dela.** Ko se način dela spremeni, v programu ali na radiu, YA-CONTEST pošlje radiu širino filtra za ta način: privzeto 600 Hz v CW, 250 Hz v RTTY, 2400 Hz v SSB. **Ctrl+Shift+F** (ali klik na «Filtro … Hz» v spodnji vrstici) preklopi med ozkim in širokim; če filter spremenite na radiu, vaša izbira velja do naslednje spremembe načina dela. Vsak radio ima svoje širine: če izbere ožjo od zahtevane, program poskusi naslednjo. Med oddajo se filter ne spreminja; v AM in FM ostane filter radia. Deluje s Hamlib (kabel in omrežje), rigctld in IP-TRX-CTRL, če radio to dovoljuje.

**Filter RTTY in tona.** Pri FSK (radio v načinu RTTY) filter centrira radio na svoj mark. Pri AFSK je radio v podatkovnem LSB in njegov filter je centriran na 1500 Hz: pri marku 2125 bi filter 250 Hz odrezal tona, zato program zahteva širino, ki ju zajame (1700 Hz). Za pravih 250 Hz pri AFSK uporabite mark **1415** s shiftom 170: tona sta na sredini filtra.

### Omrežne postaje z zvokom prek LAN

Pri omrežnih postajah Icom in Kenwood vpišite IP naslov, vrata (0 = standardna: Icom 50001, Kenwood 60000), uporabnika in geslo postaje. Z **Audio dalla rete** (Zvok iz omrežja) gredo sprejem (CW, RTTY, slap) ter oddajanje AFSK, glasovnih sporočil in TUNE prek LAN, brez zvočne kartice. Icom: zvočni tok postaje (vrata 50003). Kenwood: VoIP KNS (vrata UDP 60001; v meniju postaje mora biti vir modulacije nastavljen na LAN).

> ⚠ Pozor: Zvok prek omrežja je še treba preizkusiti: formati so prevzeti iz wfview in open890. Če je na Kenwood priključen drug program (ARCP-890), postaja povezavo zavrne.

**Kot v IP-TRX-CTRL.** Neposredna povezava z omrežnimi postajami uporablja nekaj rešitev iz IP-TRX-CTRL (avtorja IC8TEM):
- Icom: v zahtevi za tokove gre vedno celoten identifikator postaje (16 bajtov), kot v IP-TRX-CTRL in MSHV-IC8TEM: to potrebuje IC-7300MK2;
- Icom: zvok se nikoli ne zahteva pri 24 kHz (postaje to kombinacijo sprejmejo, potem pa zvoka ne pošiljajo): uporablja se 16 ali 48 kHz;
- Icom: **spektroskop postaje** (ukaz CI-V 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) prihaja po omrežnem toku CI-V in postane panadapter: v **Impostazioni › Radio › Panadapter › Sorgente** (Nastavitve › Postaja › Panadapter › Vir) izberite «Spettro della radio» (Spekter postaje). Vrstice spektroskopa ne pridejo do Hamliba. Če jih postaja neha pošiljati (spremembe v nastavitvah spektroskopa), jih program po 5 sekundah znova vklopi;
- Kenwood TS-890S: zvok proti postaji gre oslabljen (0,09, meritev iz open890rc, prevzeta v IP-TRX-CTRL), ker postaja doseže polni odklon precej pred polnim PCM. Prvič preverite ALC.

### Oddaljena postaja z IP-TRX-CTRL

Z **IP-TRX-CTRL** (program avtorja IC8TEM) PC ob postaji deluje kot **strežnik**: upravlja postajo (Hamlib, omrežni Icom ali Kenwood, TCI) in pošilja njen zvok. S povezavo **IP-TRX-CTRL (server remoto)** (oddaljeni strežnik) YA-CONTEST nadomesti grafičnega odjemalca IP-TRX-CTRL: govori neposredno njegov protokol, zato **niso potrebna navidezna serijska vrata** niti vmesni programi. Dnevnik je na PC operaterja, postaja doma ali v klubu.

**Kaj se prenaša.**
- **CAT**: frekvenca, način dela, split (VFO B). Frekvenca oddaljene postaje je običajna frekvenca programa: band map, dnevnik, cluster, RadioInfo UDP za pasovne dekoderje sledijo oddaljeni postaji.
- **PTT**: iz programa (makri, glasovna sporočila, TUNE, ročni PTT); YA-CONTEST ga obnavlja vsakih 250 ms, strežnik pa ga sam odpusti po 1 sekundi brez obnove (povezava je padla med oddajanjem). Način PTT na PC (DTR/RTS, VOX) tu ne velja: PTT gre vedno prek strežnika.
- **CW**: makri in natipkano besedilo gredo kot besedilo, s hitrostjo iz YA-CONTEST. Strežnik ga odda z načinom, izbranim tam (tipkač postaje prek CAT ali tipkanje na DTR/RTS): YA-CONTEST tega ne rabi vedeti. V spodnji vrstici (namig pri «Remoto…») in v nastavitvah piše, kako strežnik dela, na primer «PTT CAT · CW via CAT».
- **Zvok v slušalkah**: sprejem prihaja stisnjen (Opus, 16 kbit/s, 8 kHz) in gre v dekoderja CW in RTTY, v slap in v **slušalke, priključene na PC** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC — Nastavitve › Postaja › IP-TRX-CTRL › Slušalke PC). Z vklopljenim zmanjšanjem šuma (Ctrl+Shift+N) gre v SSB, AM in FM skozi RNNoise.
- **Mikrofon in sporočila**: v SSB, AM in FM gre med PTT mikrofon PC na postajo; glasovna sporočila (WAV), AFSK in TUNE gredo prek omrežnega zvoka in imajo prednost pred mikrofonom.
- **Panadapter** (širokopasovni tok, neobvezen): spekter postaje, če ga strežnik zagotavlja (na strežniku: Impostazioni › Panadapter). Vir panadapterja: «Spettro della radio» (Spekter postaje).

> ⚠ Pomembno: Zvok oddaljene postaje se sliši samo iz slušalk ali zvočnikov, **priključenih na PC**. Postaja je daleč: njen priključek za slušalke in njen zvočnik sta na postaji.

**Upravljanje oddaljenega radia.** Na plošči pod trakom radia so, dokler je strežnik povezan:
- **ATU**: antenski uglaševalnik radia, vklopljen ali izklopljen (strežnik 0.6.3 ali novejši; nedejavno, če ga radio ne javlja);
- **FIL**: širina filtra, ki jo radio res ima; kliknite za spremembo;
- **Odblokiraj SWR**: prikaže se, ko je strežnik ustavil oddajanje zaradi visokega SWR. Preverite anteno, nato odblokirajte.

Če je antenski uglaševalnik na voljo, gumb **TUNE** zažene uglaševanje oddaljenega radia. S strežnikom **0.6.3** lahko uglaševanje za nekaj minut blokira oddajanje: posodobite strežnik na 0.6.4. Rotatorji oddaljene postaje so v razdelku «Rotatorji» (strežnik 0.6.5 ali novejši).

**Brez QSY med oddajanjem.** Med oddajanjem (PTT programa ali postaja v oddaji po podatkih strežnika) se frekvenca, način dela in split ne spreminjajo: program to sporoči z opozorilom. Zavrne tudi strežnik (možnost IP-TRX-CTRL «brez sprememb frekvence med oddajanjem»).

**Priprava strežnika (enkrat).**
1. Na PC postaje namestite IP-TRX-CTRL (različica 0.3.6 ali novejša; preizkušena 0.5.4) in ga nastavite kot **strežnik** s postajo in zvokom.
2. V **Impostazioni › PORTE APERTE SUL ROUTER** (Nastavitve › Vrata, odprta na usmerjevalniku) izberite dvoje stalnih vrat, **Controllo** (Upravljanje, TCP) in **Audio** (Zvok, TCP in UDP), ter pritisnite **Usa queste porte** (Uporabi ta vrata). Brez stalnih vrat strežnik ob vsakem zagonu izbere nova in YA-CONTEST jih ne bi poznal.
3. Od zunaj: na usmerjevalniku postaje preusmerite obojna vrata na PC strežnika (ali uporabite VPN). V lokalnem omrežju ni treba ničesar.

**Povezava YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Nastavitve › Radio, keyer in zvok › Povezava): «IP-TRX-CTRL (server remoto)».
2. Zavihek **IP-TRX-CTRL**: naslov strežnika (IP, ime ali naslov VPN), krmilna vrata in zvočna vrata.
3. **Abbinamento** (Seznanjanje), samo enkrat: na strežniku odprite «Abbina un nuovo client» (Seznani novega odjemalca) in v YA-CONTEST vpišite **10-mestno število** (velja 10 minut), nato **Abbina** (Seznani). Lahko pa tudi **stalno 12-mestno kodo** strežnika, če je vklopljena (tako seznanjeni odjemalci običajno začnejo v načinu **samo poslušanje**: omogočijo se na strežniku). Primerjajte prikazani prstni odtis (npr. «BA7E 5C3B AB82 5F24») s tistim na strežniku, nato **OK**.
4. Izberite slušalke in mikrofon PC ter **Flusso a banda larga** (Širokopasovni tok).

Samodejnega iskanja strežnika prek posrednikov MQTT, kroženja vrat in UPnP grafičnega odjemalca IP-TRX-CTRL v YA-CONTEST ni: naslov in vrata se vpišejo ročno.

**Flusso a banda larga: Automatico / Sempre / Mai.** (Širokopasovni tok: Samodejno / Vedno / Nikoli) Ukazi in zvok v slušalkah gredo vedno; panadapter (in nekoliko boljši zvok proti postaji, Opus 24 namesto 16 kbit/s) samo, če povezava zmore.
- **Automatico** (Samodejno, priporočeno): vsaki 2 sekundi program izmeri zakasnitev (ping), jitter in izgubo zvoka ter koliko pričakovanega zvoka prispe. Če pri dveh zaporednih meritvah izguba preseže 3 %, jitter 40 ms, zakasnitev 400 ms ali prispe manj kot 85 % zvoka, se širokopasovni tok **začasno ustavi**: ostanejo samo ukazi in zvok v slušalkah. Vrne se po 10 sekundah dobre povezave (izguba pod 1 %, jitter pod 20 ms, zakasnitev pod 250 ms); vsaka nova ustavitev podvoji čakanje (do 2 minut), da panadapter ne utripa. To so isti pragovi kot v IP-TRX-CTRL 0.6.0.
- **Sempre** (Vedno): panadapter gre tudi pri slabi povezavi (lahko vzame pasovno širino zvoku).
- **Mai** (Nikoli): samo ukazi in zvok v slušalkah (počasne mobilne povezave, plačljive po prenosu).

V **spodnji vrstici** se prikaže «Remoto: banda larga» (širokopasovno) ali «Remoto: solo comandi e audio» (samo ukazi in zvok, poudarjeno), z meritvami v namigu; v panadapterju, dokler spekter ne prispe, razlog («banda larga sospesa, collegamento instabile»: širokopasovni tok ustavljen, nestabilna povezava).

**Drugi odjemalci.** Strežnik IP-TRX-CTRL pusti oddajati samo enemu operaterju naenkrat. Če je nekdo že povezan, YA-CONTEST prejme «server occupato» (strežnik zaseden) in sam poskusi znova vsakih 30 sekund ali preide v način **samo poslušanje** (zvok in postaja, brez oddajanja). Če na postaji oddaja lokalni operater, strežnik za nekaj minut blokira oddaljeno oddajanje in to sporoči.

**Varnost.**
- Ves promet (ukazi, zvok, spekter) je šifriran z **AES-256-GCM**; vsaka seja ima nove ključe (izmenjava ECDH P-256, overjena s ključem seznanjanja: kdor bi ključ ukradel, ne bi mogel dešifrirati prej posnetih sej).
- **Ključ seznanjanja** je v nastavitvah YA-CONTEST (impostazioni.json in njegovi kopiji `.buona` in `.illeggibile`), tako kot gesla postaj in storitev: teh datotek ne dajajte drugim. Odvzem dostopa: na strežniku «togli l'accesso» (odvzemi dostop) temu odjemalcu, v YA-CONTEST «Dimentica» (Pozabi).
- Števila in ključi nikoli ne pridejo v dnevniške zapise: v `diagnosi/remoto.log` so samo stanja in meritve povezave.
- **Stalna koda** strežnika je priročna, a manj varna od začasnega števila: dajte jo samo zaupanja vrednim ljudem. Strežnik po preveč napačnih kodah začasno ustavi seznanjanje.
- Vrata strežnika, odprta v internet, sprejemajo samo seznanjene odjemalce; z VPN jih ni treba odpirati.
- O CW in PTT vedno odloča strežnik: najdaljši čas oddajanja, zaščita SWR (oddajanje blokirano pri visokem SWR, odblokiranje na strežniku), prednost lokalnega operaterja.

### SDRplay pri sprejemu CW in diversity

Kot v NBMODES-IC8TEM lahko sprejemnik SDRplay (RSP1A, RSPdx, RSPduo…) dopolni postajo pri sprejemu CW. Potreben je API SDRplay, ki se namesti s spletne strani SDRplay: ni del YA-CONTEST. Vklopi se v **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Nastavitve › Radio, keyer in zvok… › SDRplay pri sprejemu CW), z vklopljenim dekoderjem CW.

- SDR sam sledi frekvenci postaje. Njegova sredina je 25 kHz ob strani signala, da ga motnja v sredini ne prekrije.
- **LO lock** (privzeto vklopljen, kot gumb LO LOCK v SDRuno): sredina (LO) SDR ostane na mestu in premika se samo kanal; znova se centrira samo, ko frekvenca zapusti sprejemani pas. Izklopljen: centrira se tudi, ko se signal približa sredini.
- Iz IQ se pridobi kanal CW, s filtrom enake širine kot pri postaji in na istem tonu (pitch).
- **Diversity** vklopljen: postaja in SDR delata skupaj. Program sproti meri zakasnitev med njima (zvočna kartica proti USB) in jo izravnava; vsakih 10 ms dekoder posluša sprejemnik z boljšim signalom in preklopi v manj kot petini sekunde, ko enega od njiju zajame feding. V vrstici CW se vidi, kateri sprejema, razmerje signal/šum obeh in zakasnitev.
- Diversity izklopljen: dekoder posluša samo SDR.

> ℹ Opomba: Diversity deluje z zvokom postaje iz zvočne kartice. Pri omrežnih postajah (zvok prek LAN) se lahko uporablja samo SDR.

**TCI in ExtIO.** Viri I/Q za panadapter in skimmerje so štirje: SDRplay, IC-7610 (spodaj), TCI in ExtIO. Izberejo se v **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Nastavitve › Radio, keyer in zvok… › Panadapter › Vir I/Q).

- **TCI (SunSDR in združljivi)**: I/Q prihaja iz ExpertSDR prek omrežja, brez drugih programov. V ExpertSDR omogočite TCI, preverite **Indirizzo TCI** (Naslov TCI), nato izberite **TCI: ricevitore** (TCI: sprejemnik; 0 = prvi) in **TCI: larghezza dell'I/Q** (TCI: širina I/Q; 48, 96, 192 ali 384 kHz). Sredina spektra je tista iz ExpertSDR; YA-CONTEST jo premakne samo, če frekvenca postaje pade iz sprejemanega pasu. Če se povezava prekine, program sam poskusi znova.
- **ExtIO (DLL za Winrad/HDSDR, samo Windows)**: v **ExtIO: DLL del ricevitore** (ExtIO: DLL sprejemnika) vpišite pot do 32- ali 64-bitne knjižnice DLL, ki jo da proizvajalec. DLL ni vključen v YA-CONTEST in teče v ločenem programu: če zamrzne, dnevnik deluje naprej. **ExtIO: finestra della DLL** (ExtIO: okno DLL) pokaže njegove kontrole (ojačanje, antena, frekvenca vzorčenja); njegove nastavitve se shranijo za naslednjič.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Pogled › Panadapter (SDRplay / IC-7610)…) odpre ločeno okno (lahko ga premaknete na drug zaslon) s spektrom (zgoraj) in slapom (spodaj) celotnega pasu, ki ga sprejema SDR (privzeto 192 kHz), tudi zunaj CW: če SDR še ne teče, se vklopi zaradi panadapterja. Okno se odpre samo, ko ga izberete: če izbranega vira ni, uporabi spekter postaje ali, če tudi tega ni, njen zvok.

- lestvica zgoraj je v dejanski frekvenci, tudi s transverterji (postaje ali SDR);
- **oranžna črta** je frekvenca postaje; pod miško črtkana črta pokaže frekvenco točke;
- **klik** na signal: postaja preide na to frekvenco (s transverterjem postaje na pravo medfrekvenco);
- **povečava**: meni širine (**vse**, 100, 50, 20, 10, 5 ali **3 kHz**) zoži spekter okoli frekvence radia; tudi z **+ / −** ali **Ctrl + kolesce**. Pod približno 30 kHz se z SDR ali z I/Q iz IC-7610 spekter znova izračuna z večjo ločljivostjo in dve postaji CW, oddaljeni 50 Hz, se vidita ločeno; pri spektru, ki ga že izdela radio, se poveča samo risba. Pogled sledi radiu in izbrana širina ostane;
- **kolesce**: dinamika lestvice (od 20 do 100 dB); **Shift + kolesce**: osnovni nivo;
- z vklopljenim **LO lock** okno miruje, medtem ko se postaja premika znotraj sprejemanega pasu; premakne se šele, ko frekvenca zapusti robove.

**Split iz panadapterja.** **Desna tipka** na točki spektra: postaja oddaja na tej frekvenci in sprejema tam, kjer je (split z VFO B, prek Hamlib ali rigctld). Frekvenca oddajanja je **rdeča črtkana črta** (z «TX» in frekvenco spodaj in v zgornji vrstici). Izklop splita: **desna tipka na rdeči črti** ali gumb **Split off**. Če je oddajanje v segmentih svetilnikov blokirano (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Nastavitve › Radio, keyer in zvok… › Transverter › Svetilniki)), se split v teh segmentih zavrne z opozorilom; pri splitu blokada svetilnikov preverja frekvenco oddajanja, ne sprejema. Med oddajanjem ni splita.

**Spoti na spektru.** Spoti iz clustra se prikažejo nad spektrom na svoji frekvenci, kot v band map: klicni znak v barvi glede na stanje (množitelj, dvojnik prečrtan, nov), oznake razporejene v več vrstic, da se ne prekrivajo (tiste, ki ne najdejo prostora, ostanejo črtica na frekvenci). **Klik na klicni znak** = QSY, klicni znak v polje in S&P, kot v band map; miška nad oznako pokaže, kdo jo je spotal, in komentar. Polje **Spot** v vrstici jih skrije.

**Tekmovanja UKV: klepet ON4KST in cluster.** Z odprtim modulom **YA-CONTEST-VHF**, povezanim s klepetom ON4KST, sporočila, ki vsebujejo frekvenco v pasu tekmovanja («QRV 144.300», «cq 144,050 cw», «144300», tudi okrajšava «.370», ki velja v trenutnem pasu), pridejo v panadapter: postaja se na spektru prikaže z **vijolično** oznako in okvirjem. V tekmovanjih UKV (pasovi od 50 MHz navzgor) je desno **stolpec** s sporočili ON4KST s frekvenco (označena KST) in spoti clustra iz pasu, najnovejši zgoraj; klik na vrstico = QSY in klicni znak v polje. Polje **Elenco** (Seznam) ga prikaže ali skrije. Če ne želite, da besedilo klepeta premika postaje, v nastavitvah modula VHF izklopite **Prepoznaj frekvence, objavljene v sporočilih**.

**Hitrost, povprečenje in barve.** V vrstici panadapterja in v **Impostazioni › Radio, keyer e audio… › Panadapter** (Nastavitve › Radio, keyer in zvok… › Panadapter):

- **righe/s** (vrstice/s): hitrost slapa (od 2 do 40 vrstic na sekundo);
- **media** (povprečje): povprečenje spektra čez približno N vrstic (1 = brez): mirnejša črta bolje pokaže šibke signale;
- **colori** (barve) slapa: **blu notte** (nočna modra) (privzeto) in **NBMODES default**, enaki kot v NBMODES-IC8TEM, nato klasična, ogenj, sive, fosfor, mavrica; črta spektra je zelena kot v NBMODES-IC8TEM.
- **scala fissa** (stalna lestvica) (se ne prilagaja sama): **osnovni nivo** (dB) je najtemnejša barva slapa in dno spektra, **dinamika** (dB) sega od osnovnega nivoja do najsvetlejše barve. **base − / base +** (ali **Shift + kolesce**) premikata osnovni nivo, **kolesce** spremeni dinamiko; **base = rumore** (osnova = šum) enkrat nastavi osnovni nivo tik pod trenutni šum, nato ostane stalen. Polje **Auto** (privzeto izklopljeno) pusti, da osnovni nivo sledi šumu. Nivo in dinamika ostaneta shranjena.

Ob odprtju se slap polni od zgoraj: spodaj je najnižja barva palete, dokler zgodovina ne pride do dna. S potrditvenim poljem **Vedno viden** se panadapter znova odpre sam skupaj s programom, na istem mestu, in ostane nad glavnim oknom. **Pogled › Dnevnik zgoraj in spekter spodaj** razporedi okni eno nad drugo čez ves zaslon (potreben je zaslon, visok vsaj 1000 točk).

**CW skimmer.** Na KV in UKV, v tekmovanjih, ki vključujejo CW, in z vsemi štirimi viri I/Q, dokler SDR sprejema (odprt panadapter ali sprejem CW iz SDR), YA-CONTEST sam dekodira CW v celotnem sprejemanem pasu: najde ozke nosilce nad šumom (najmočnejše najprej, privzeto do 24 hkrati), vsakega dekodira s klasičnim dekoderjem in iz njih pridobi klicne znake. **Na UKV ni treba, da kdo kliče CQ:** označijo se tudi klicni znaki, prebrani sredi zveze, čeprav z anteno, obrnjeno drugam, slišite samo eno od obeh postaj. Tako lahko obrnete anteno in poskusite eno od njiju narediti. Na KV tisti, ki odgovarja drugi postaji, ne gre v band map. Izbira je v **Filtri › Skimmer: anche chi è in QSO** (Filtri › Skimmer: tudi tisti v zvezi; poglavje 11). Kdor kliče, ima **poln** romb in napis «CQ»; kdor je v zvezi, ima **prazen** romb in «in QSO» (v zvezi) (ni vedno znano, katera od obeh postaj oddaja: «IK1ABC 599012» pove korespondent postaje IK1ABC). Vsak klicni znak se **preveri**: če je znan (MASTER.SCP, baze lokatorjev, dnevnik, band map, klepet ON4KST), se vpiše takoj; če je neznan, se vpiše samo, če je bil prebran dvakrat ali kliče CQ, in ima «?», dokler ga po več kot minuti ne slišimo znova. Napačne kopije že preverjene postaje na isti frekvenci se zavržejo. Lokator, oddan takoj za tem, se doda zraven (SKM JN45). Spoti skimmerja imajo pred klicnim znakom **svetlo moder romb** (poln ali prazen) in desno «SKM» s hitrostjo; v panadapterju ima oznaka črtkan okvir, v stranskem stolpcu pa oznako SKM. Frekvenca je dejanska frekvenca nosilca (s transverterji). Klicni znaki, ki se končajo z **/B**, so **svetilniki**, prav tako vsa dekodiranja v segmentih svetilnikov (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): v **jantarni** barvi, ležeče, z napisom «beacon»; niso niti novi niti množitelji, Ctrl+↑/↓ jih preskoči, klik pa samo nastavi postajo za poslušanje, brez klicnega znaka v polju. Enako velja za svetilnike, ki pridejo iz clustra: prepoznajo se po /B, po segmentu ali po besedi «beacon» v komentarju. Če je izklopljen, se **vklopi sam**, ko so v spektru vidni CW signali (**CW skimmer sam** v nastavitvah); če ga izklopite ročno, ostane izklopljen do naslednjega zagona. Polje **Skimmer CW** (CW skimmer) v vrstici panadapterja ga vklopi ali izklopi (zraven: odprti kanali in najdeni klicni znaki); v **Impostazioni › Radio, keyer e audio… › Panadapter** (Nastavitve › Radio, keyer in zvok… › Panadapter) sta tudi število **kanalov** in **najmanjši SNR** (privzeto 10 dB, merjen v kanalu širine približno 100 Hz). Dekodiranje dobro obvlada signale od približno 6 dB nad šumom v 500 Hz; pod tem ali pri močnem QSB in nepravilnem ročnem tipkanju lahko znake izgubi ali zgreši: klicni znak z «?» v band map je morda napačen (ni v MASTER.SCP, je pa tam podoben).

**Glasovi v SSB.** Z odprtim panadapterjem v tekmovanjih s SSB program iz spektra prepozna, kje nekdo govori, ne da bi poslušal glas, in na tej frekvenci na band map postavi **SSB?**. Če zasedeni del doseže 1500 Hz, je frekvenca dodeljena SSB: oznaka postane **SSB**, s širino zraven, in v spektru se vidi zasedeni odsek. Klik (ali Ctrl+↑/↓) preklopi radio tja, ne da bi kar koli vpisal v polje. Oznaka ne pove, kdo je. Do 500 Hz od postaje, ki ste jo že naredili v S&P in je bila opažena pred manj kot pol ure, postane siva, «forse IK2ABC» (morda IK2ABC): Ctrl+↑/↓ jo preskoči, klik pa vseeno gre tja, ker je lahko druga. Siva barva se izklopi v meniju **Filtri**. Izgine 20 sekund po zadnjem glasu in se vrne, če kdo spet spregovori. Izklopi se v **Filtri › Označi glasove, vidne na panadapterju (SSB?)**; sekunde se spremenijo v **Nastavitve › Omrežje… › Band map**. Potrebni so signali približno 6–10 dB nad šumom in vsaj 12 kHz širok spekter; frekvenca je točna na približno 100–200 Hz. Deluje tudi iz panadapterja modula VHF.

**RTTY skimmer.** Z istimi štirimi viri v tekmovanjih, ki vključujejo RTTY, najde pare tonov z razmikom 170 Hz in dekodira do 8 postaj hkrati pri 45,45 Bd. Klicni znaki gredo v band map po enakih pravilih kot pri CW skimmerju in s komentarjem «RTTY». Frekvenca spota je frekvenca tona **mark**: s klikom gre postaja na pravo mesto tako v FSK kot v AFSK na LSB. Vklopi in izklopi se posebej s poljem **Skimmer RTTY** (RTTY skimmer), v vrstici panadapterja ali v nastavitvah.

**Spektroskop postaje pri Kenwood in Yaesu.** Z virom «Spettro della radio» (Spekter postaje) panadapter prikazuje spektroskop postaje tudi pri teh modelih. CAT deluje naprej kot prej.

- **Kenwood TS-890S in TS-990S prek omrežja**: zadostuje povezava LAN. To je najhitrejša pot.
- **Kenwood TS-890S in TS-990S prek USB**: potrebujete porto condivisa (ponte interno) (skupna vrata, notranji most) in 115200 baudov, v postaji in v nastavitvah. TS-890S pošlje približno eno vrstico na sekundo: za opazovanje pasu zadostuje, za skimmer ne. Na postaji mora biti prikaz spektra vklopljen; na TS-890S izklopite EXPAND.
- **Yaesu FT-710**: spekter prihaja po istem kablu USB, potrebni pa sta knjižnici **D2XX** in **LibFT4222** podjetja FTDI. Prenesete ju s spletnega mesta FTDI (nista vključeni v YA-CONTEST), mapo pa vpišete v **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: knjižnice FTDI). V postaji nastavite **SCU-LAN10** na ON (OPERATION SETTING › GENERAL), postajo izklopite in znova vklopite, nato odklopite in znova priklopite kabel USB. Prihaja približno 11 vrstic na sekundo.
- **Yaesu FTDX10 in FTDX101**: po kablu USB spekter ne pride ven. Potreben je vmesnik na zadnjem priključku ACC, kakršen je iz projekta Yaesu_ACC_Spectrum avtorja MM5AGM. Njegova vrata izberite v **Yaesu: porta dell'adattatore** (Yaesu: vrata vmesnika): niso ista kot vrata CAT. Prihaja 25 vrstic na sekundo; pri FTDX101 se vidi sprejemnik Main.
- **Yaesu FTX-1 in FT-991**, **Kenwood TS-590**: spektra ne pošiljajo v PC. Omrežna enota SCU-LAN10 ni podprta.

> ⚠ Pozor: ti viri so bili preizkušeni s simuliranimi postajami in, pri Yaesu, s posnetki pravih postaj, še ne pa s priključeno postajo. Preverite, ali se signal znane frekvence pokaže na pravem mestu.

**CW skimmer iz spektroskopa (beta).** Za postaje, ki spekter prikazujejo, vendar ga ne omogočajo poslušati, kot je IC-7300. Brez SDR bere CW iz vrstic spektroskopa: Icom s spektroskopom prek USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom prek omrežja, IP-TRX-CTRL ali zgoraj navedene postaje Kenwood in Yaesu. Izberite vir «Spettro della radio» (Spekter postaje): skimmer se vklopi sam, ko je spekter širši od 3 kHz, izklopi pa se s poljem **Skimmer CW dallo scopio (beta)** (CW skimmer iz spektroskopa). Pri postajah Icom prek USB potrebujete «Porta condivisa» (skupna vrata, notranji most), 115200 baudov in v postaji **CI-V USB Port** na «Unlink from [REMOTE]». Z DeepCW je največja berljiva hitrost približno ena beseda na minuto za vsako vrstico na sekundo (pri 25 vrsticah približno 25 besed na minuto); s klasičnim dekoderjem, edinim v Windows 7, približno polovico. Ob polju sta prikazana število prejetih vrstic na sekundo in največja hitrost.

**SDR na IF izhodu postaje.** Nekatere postaje imajo IF izhod za SDR: Elecraft K3 na 8215 kHz. Kot vir izberite SDRplay ali ExtIO, označite **SDR sulla presa IF della radio** (SDR na IF izhodu postaje) in vpišite frekvenco v **IF della radio (kHz)** (IF postaje, kHz). SDR ostane na IF, tudi ko naredite QSY: prave frekvence izračuna program. Klik na spekter premakne postajo za pravo razliko, spoti skimmerjev pa imajo dejansko oddajno frekvenco postaj.

- **Verso dello spettro sulla IF** (Smer spektra na IF): če se postaja, ki je višje od vaše, vidi nižje, izberite nasprotno smer;
- **Tara qui** (Umeri tukaj): postaja IF nekoliko premakne glede na način dela in filter. Natančno uglasite močno postajo (v SSB in RTTY nosilec, na ničelni utrip) in pritisnite **Tara qui** v vrstici panadapterja: program izmeri razliko in jo shrani za ta način dela. Popravke lahko vpišete tudi ročno v nastavitvah.

**IF 12 kHz pri Icom (beta).** IC-7300, IC-7300MK2, IC-705 in IC-9700 lahko po kablu USB namesto zvoka pošiljajo IF na 12 kHz. Z virom «IF 12 kHz di una Icom sul cavo USB» (IF 12 kHz postaje Icom po kablu USB) se vidi in dekodira približno 10 kHz okoli frekvence postaje. Ta izhod je za filtrom, ki je v CW ozek: zato postaja sprejema v **AM** in se za vsako sporočilo vrne v **CW**, nato spet v AM. Sporočilo se zato začne z majhno zakasnitvijo. CW se posluša iz slušalk PC, ne iz postaje. Ko zapustite CW ali zaprete panadapter, se postaja vrne v prejšnje stanje.

**IF se vklopi in izklopi z načinom dela.** Ko preklopiš na CW, program iz radia prebere, ali je izhod USB že na IF, in ga spremeni le, če je treba. Ko zapustiš CW, ga vrne na zvok (AF) in preveri, da je radio to naredil. Ob vrnitvi v CW se IF vklopi sama. Če se je program nepravilno zaprl in je radio ostal v AM, ga ob naslednjem zagonu vrne v CW in to sporoči. Z možnostjo **Icom IF 12 kHz: anche in RTTY (beta)** vse to velja tudi za RTTY.

**Kdo te kliče v splitu.** Na HF, v RUN in z vklopljenim splitom stolpec **Elenco** v panadapterju pokaže, kdo te kliče: klicni znak, frekvenco in moč. Najprej množitelji in nove postaje; že narejene so sive, na koncu. S klikom poslušaš tam in klicni znak gre v polje; oddaja ostane, kjer je. Skimmer mora biti vklopljen.

**Zvok postaje.** Pokaže le približno 3 kHz filtra. To je zasilna rešitev, ko manjka vse drugo; tam dela zvočni skimmer (poglavje 7).

**Če izbrani vir manjka ali se ustavi**, panadapter sam preide na zasilno rešitev. Ko se vir vrne, program to sporoči in ustavi panadapter: ko vam ustreza, v vrstici pritisnite **Riapri con…** (Znova odpri z…).

> ⚠ Pozor: IF izhod in IF 12 kHz sta bila preizkušena samo s simuliranimi signali in postajami. Ob prvem preizkusu preverite, ali se postaja z znano frekvenco pokaže na pravem mestu.

Ob zaprtju okna se SDR izklopi, če ni potreben za CW.

### IC-7610: I/Q iz vrat USB 3 za panadapter in skimmer

IC-7610 ima zadaj priključek **USB 3**, ki pošilja I/Q sprejemnika: 1,92 milijona vzorcev na sekundo, torej približno **±960 kHz** okoli frekvence postaje. YA-CONTEST ga lahko uporabi namesto SDRplay kot vir za **panadapter** ter **skimmerja CW in RTTY**: enak spekter, slap, oznake spotov, klik = QSY, desna tipka = split, povečava. Na KV se vidi skoraj ves pas; na UKV, s postajo na medfrekvenci transverterja, lestvica kaže dejanske frekvence (144 MHz, ne 28 MHz) zahvaljujoč transverterju postaje (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…**, Nastavitve › Radio, keyer in zvok… › Transverter › Tabela po pasovih…). Skimmerja z IC-7610 delujeta v območju približno ±200 kHz okoli frekvence postaje (njun I/Q je zmanjšan na 480 kS/s, da ne obremenjuje PC). Kanal CW v diversity ostane samo za SDRplay.

**Kaj je potrebno.**

- **Gonilnik D3XX podjetja FTDI** (priključek USB 3 na IC-7610 je čip FTDI FT60x, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Namesti ga uporabnik s strani FTDI (stran «D3XX drivers»): v Windows FTD3XX.dll, v Linuxu libftd3xx.so, v macOS libftd3xx.dylib. **Ni del YA-CONTEST** in program ga naloži samo, če obstaja; brez njega panadapter IC-7610 sporoči, da manjka, preostali program pa deluje kot vedno. Icom gonilnik distribuira tudi v svojem paketu I/Q za HDSDR (treba preveriti z nameščeno različico).
- **Dober kabel USB 3**, priključen **neposredno** na PC, brez razdelilnika. Če naprava čez nekaj časa izgine, znova priključite kabel ali izklopite in vklopite postajo.
- CAT postaje priključen kot vedno (USB 2, LAN ali COM): sredina spektra je frekvenca, prebrana prek CAT.
- Noben drug program (HDSDR ali podoben) ne sme hkrati imeti odprtih vrat I/Q.

**Nastavitve** (**Impostazioni › Radio, keyer e audio… › Panadapter**):

- **Sorgente I/Q** (Vir I/Q): izberite **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: knjižnica D3XX): prazno = iskanje knjižnice v standardnih poteh; sicer datoteka (npr. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) ali mapa, ki jo vsebuje. Zraven piše, ali je bila knjižnica najdena;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: premik sredine) in **IC-7610: spettro invertito** (IC-7610: obrnjen spekter): glejte spodaj.

Ob odprtju panadapterja YA-CONTEST odpre priključek USB 3, vklopi izhod I/Q postaje (ukaz CI-V 1A 0B 01) in ga ob zaprtju vedno izklopi (1A 0B 00), tudi ob izhodu iz programa. Če postaje ni ali se kabel odklopi, panadapter to izpiše in sam poskusi znova vsake 3 sekunde. Ko postaja spremeni frekvenco, ji sredina spektra sledi in slap se premakne vstran, namesto da bi začel znova.

**Preveriti ob prvem preskusu s postajo.** Dveh stvari ni bilo mogoče preizkusiti brez IC-7610:

1. **Kje je sredina.** YA-CONTEST za sredino I/Q šteje frekvenco postaje, prebrano prek CAT (VFO MAIN). Naravnajte znan signal (svetilnik, nosilec kalibratorja, postajo v CW na ničelnem utripanju) in poglejte, ali oranžna črta postaje pade na signal. Če je signal zamaknjen za stalno vrednost, vpišite razliko v **spostamento del centro (Hz)** (pozitivno, če je sredina I/Q nad frekvenco postaje). Preverite tudi, ali I/Q sledi sprejemniku MAIN ali SUB in frekvenci, ki jo kaže postaja (na primer v CW ali z RIT); če sledi SUB, imejte delovno frekvenco na MAIN.
2. **Obrnjen spekter.** Zvišajte frekvenco postaje za nekaj kHz: signali na spektru se morajo premakniti v levo. Ali pa nastavite postajo nekaj kHz pod znan signal: prikazati se mora desno od oranžne črte. Če je obratno, označite **spettro invertito**.

**Linux: dovoljenja za napravo USB.** Brez dovoljenj se IC-7610 prikaže, a se ne odpre (panadapter to sporoči). Kot skrbnik ustvarite datoteko `/etc/udev/rules.d/60-ic7610.rules` z vrstico, ki da dostop skupini vašega uporabnika, ne vsem (brez `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Nato `sudo udevadm control --reload-rules && sudo udevadm trigger`, preverite, da ste v skupini (`groups`; če niste: `sudo usermod -aG plugdev $USER` in nova prijava) in znova priključite kabel. Namesto `plugdev` lahko uporabite posebno skupino, v kateri je samo vaš uporabnik.

> ℹ Opomba: Protokol priključka USB 3 (ukazi CI-V na kanalu 0x02, odgovori na 0x82, 16-bitni I/Q na 0x84) je tisti, ki ga je dokumentiral ic7610ftdi avtorja Christopha Berga DF7CB (licenca MIT). Z YA_FAKE_IC7610=1 v okolju panadapter IC-7610 uporablja simulirano postajo, da lahko vmesnik preizkusite brez postaje.

### Transverter

V **Impostazioni › Radio, keyer e audio… › Transverter** (Nastavitve › Radio, keyer in zvok… › Transverter):

- **Tabella per banda…** (Tabela po pasovih…): pove, na katerih pasovih postaja dela s transverterjem in s katerim oscilatorjem (tu spodaj). Postaja dela na medfrekvenci (npr. 28 MHz), transverter pa jo prestavi v pas (npr. 144 MHz z oscilatorjem 116 MHz). Program prikazuje, beleži in pošilja v cluster dejansko frekvenco; ko spremenite frekvenco (band map, polje klicnega znaka, makri), postaja prejme pravo medfrekvenco.
- **SDR sulla IF della radio** (SDR na medfrekvenci postaje) (privzeto vklopljeno): SDR, priključen na medfrekvenco transverterja postaje, naredi enako odštevanje, RF − oscilator: pri 144,350 MHz in oscilatorju 116 MHz gre SDR na 28,350 MHz, ne na 144,350.
- **Sull'SDR** (Na SDR): SDR, ki sprejema za lastnim transverterjem (ima prednost pred zgornjim poljem).
- **Oscillatore sopra** (Oscilator zgoraj): za transverterje, pri katerih je dejanska frekvenca oscilator minus medfrekvenca. V tabeli po pasovih je to polje **sopra** (zgoraj).

### Tabela po pasovih: transverter, ojačevalnik in PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Nastavitve › Radio, keyer in zvok… › Transverter › Tabela po pasovih…) ima vrstico za vsak pas. Ob menjavi pasu sama velja prava vrstica. Pas, ki se ga ne dotaknete, dela kot vedno: postaja neposredno, ojačevalnik in časi PTT po splošnih nastavitvah.

| Stolpec | Kaj naredi |
|---|---|
| Radio | neposredno ali s transverterjem |
| Oscillatore (MHz) (oscilator) | oscilator transverterja za ta pas (npr. 116 za 144 MHz iz 28 MHz) |
| sopra (zgoraj) | oscilator je zgoraj: dejanska frekvenca je oscilator minus medfrekvenca |
| ampli (ojač.) | neoznačeno = na tem pasu ojačevalnik ne dela |
| W max (W maks.) | največja moč iz postaje: opomnik, ko pridete na pas, iz programa ali s plošče postaje, in ob vzpostavitvi povezave. Program je ne nastavlja |
| ritardo PTT (ms), coda PTT (ms) (zakasnitev in podaljšek PTT) | prazno = splošni vrednosti |
| preampl. sul palo (predoj. na drogu) | PTT je pred signalom vklopljen vsaj toliko, kot določa **Ritardo minimo col preamplificatore** (Najmanjša zakasnitev s predojačevalnikom) |

**Ritardo minimo col preamplificatore** (Najmanjša zakasnitev s predojačevalnikom) je zgoraj v istem oknu: privzeto 200 ms, od 50 do 1000. Velja za CW, glas, RTTY in digitalne načine. Če bi morala postaja s tem oscilatorjem na nemogočo frekvenco, program to pove, ne oddaja in ne spremeni ničesar: frekvenca, način dela in klicni znak ostanejo prejšnji. Velja tudi za spote, skede in zveze «Da finire» (za dokončanje).

**Dva pasova z isto medfrekvenco** (na primer 432 z oscilatorjem 404 in 1296 z 1268, oba iz 28 MHz): pri prehodu z enega na drugega postaja miruje, ojačevalnik in naprava SO2R pa sledita dejanskemu pasu. Če mora ojačevalnik v STBY, se antene in transverterji, ki jih krmili naprava SO2R, preklopijo šele po potrditvi. Če potrditve ni, piše «L'amplificatore non conferma lo STBY: antenne e transverter (SO2R) restano sulla banda di prima. Non trasmettere» (Ojačevalnik ne potrdi STBY: antene in transverterji (SO2R) ostanejo na prejšnjem pasu. Ne oddajajte).

### Svetilniki

V **Impostazioni › Radio, keyer e audio…** (Nastavitve › Radio, keyer in zvok…) polje **Beacon** (Svetilnik) (privzeto vklopljeno) blokira oddajanje v segmentih svetilnikov: 144,400–144,500, 432,400–432,490 in 1296,800–1296,994 MHz (dejanska frekvenca, tudi s transverterjem). Tja lahko greste poslušat in preverit frekvenco; ob poskusu oddajanja (makri, CW, glas, TUNE) se prikaže opozorilo in postaja ne preide v oddajo.

### PTT in zakasnitve

| PTT | Kako |
|---|---|
| cat | ukaz CAT postaji |
| dtr / rts | linija vrat **Porta PTT** (Vrata PTT); prazno = vrata CW, če je CW na DTR/RTS (npr. DTR = CW, RTS = PTT), sicer vrata CAT |
| vox | brez ukaza iz programa |

| Zakasnitev | Privzeto | Kaj naredi |
|---|---|---|
| Ritardo PTT → CW (zakasnitev PTT → CW) | 50 ms | čakanje med PTT in prvim znakom CW (postaja in rele ojačevalnika) |
| Ritardo PTT → RTTY (zakasnitev PTT → RTTY) | 150 ms | ton mark (AFSK) ali PTT vklopljen na mark (FSK) pred prvim znakom |
| Ritardo PTT → voce (zakasnitev PTT → glas) | 100 ms | v oknu makrov; šteje se del, ki ga PTT še ni počakal |
| Coda del PTT (podaljšek PTT) | 30 ms | PTT ostane vklopljen po koncu sporočila |

Zakasnitev in podaljšek je mogoče spremeniti za vsak pas posebej v **Tabella per banda…** (Tabela po pasovih…); kjer je predojačevalnik na drogu, zakasnitev ne gre pod izbrano najmanjšo vrednost.

**PTT ni sproščen.** Visoka frekvenca v kablu USB ali CAT, ki se prekine med oddajanjem, lahko postajo pusti v oddajanju. Če program zahteva vrnitev na sprejem in ne dobi potrditve, se ob frekvenci v rdeči prikaže **«PTT non rilasciato: controlla la radio»** (PTT ni sproščen: preverite radio), ukaz pa se ponavlja vsako sekundo, dokler postaja ne odgovori; **Esc** takoj poskusi znova. Napis izgine sam. Če se to dogaja pogosto, na kable namestite ferite.

**Največji čas oddajanja** (privzeto 120 sekund, poglavje 15): če sporočilo ali PTT, ki ga krmili program, ostane v etru dlje, se oddajanje ustavi, tudi samodejni CQ; opozorilo pride 10 sekund prej. Čas začne teči znova z vsakim sporočilom in z vsakim neposredno vtipkanim znakom. Mikrofona in tipkala postaje se ne dotakne.

**Varuh.** Skupaj s programom se zažene drugi proces YA-CONTEST, brez okna. Če se program med oddajanjem sesuje ali je prisilno zaprt, varuh postajo takoj vrne v sprejem; če program obvisi, to naredi po 5 sekundah. Med sprejemom ne dela ničesar in se zapre skupaj s programom. Pri serijskih vratih in popolnoma obviselem programu lahko ukrepa šele, ko program zaprete v Upravitelju opravil. Pri IP-TRX-CTRL za to poskrbi strežnik.

> ⚠ Pozor: Te zaščite niso bile preizkušene s pravimi postajami in ne morejo ničesar, če postaja računalnika ne posluša več: stikalo postaje ali ojačevalnika imejte pri roki.

### TUNE

Gumb **TUNE** odda nosilec za toliko sekund, kot je nastavljeno v **TUNE (secondi)** (TUNE, sekunde; privzeto 5, od 1 do 60). Ponoven pritisk na TUNE ali Esc ustavi. Med sporočilom se TUNE ne začne; makro CW na DTR/RTS, pritisnjen med TUNE, se odda na koncu.

| Način dela | Kaj odda |
|---|---|
| CW, SSB | postaja preide v CW s pritisnjenim ključem; z zvočnim tipkačem neprekinjen ton z višino tona CW, postaja ostane v SSB |
| CW via CAT soltanto (samo CW prek CAT) | stalen nosilec v RTTY, na mark, s PTT |
| RTTY | v AFSK samo ton mark; v FSK vklopljen PTT z linijo v mirovanju na mark |

Po koncu uglaševanja se postaja vrne v prejšnji način dela.

### Ojačevalniki

Razdelek **Amplificatore** (Ojačevalnik) okna postaje:

| Model | Povezava |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM serija S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200 ali omrežje |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400 ali omrežje |
| FlexRadio PowerGenius XL | omrežje |

Stanje se prikaže v spodnji vrstici: OPER/STBY/TX, pas, moč, SWR, temperatura in morebitna okvara (z ⚠, v alarmni barvi). **Klik** na stanje: OPER/STBY. **Ctrl+klik**: ponastavitev alarmov. Z **Banda automatica** (Samodejni pas) ojačevalnik sledi pasu postaje, nikoli med oddajanjem. Pri SPE Expert **desni klik** odpre njegovo ploščo.

**Pannello SPE Expert** (Plošča SPE Expert; Impostazioni › Pannello SPE Expert…, Nastavitve › Plošča SPE Expert…): OPER, STBY, TUNE, antena, vhod, moč L/M/H, osvetlitev zaslona, izklop in merilniki: moč, SWR antene in SWR pred ATU, napetost, tok, temperature. Med oddajanjem delujeta samo STBY in osvetlitev; TUNE samo v STBY. Če ojačevalnik ne pokaže učinka tipke, program to pove in je ne ponovi: poglejte zaslon. Pri Taurusu 1.0K so samo OPER/STBY, osvetlitev in merilniki. Odstrani se s **Pannello SPE Expert** (Plošča SPE Expert) v razdelku Amplificatore (Ojačevalnik).

**Accendi…** (Vklopi…) vklopi Expert s PC samo prek kabla USB, po potrditvi. Ne prek omrežja, ne z RS-232, ne pri Expertu 1K-FA in ne pri Taurusu 1.0K.

> ⚠ Pozor: Vklop s PC ni bil nikoli preizkušen na pravem ojačevalniku.

> ⚠ Pozor: Protokoli ojačevalnikov so bili preizkušeni s simulatorji, izdelanimi po uradni dokumentaciji, ne na pravem ojačevalniku. Podrobnosti v `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Pasovi ojačevalnika

Ojačevalnik deluje samo na **dovoljenih** pasovih: tistih, ki jih model pokriva, razen tistih, ki jih izključite v **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Nastavitve › Radio, keyer in zvok… › Ojačevalnik › Pasovi, izključeni za ojačevalnik) (na primer 6 m brez antene ali 60 m, če tam ojačevalnika ne želite: pri Italabu gre 60 m skozi filter za 40 m in to je vaša izbira). Izključen je tudi pas brez kljukice **ampli** (ojač.) v **Tabella per banda…** (Tabela po pasovih…).

| Model | Pokriti pasovi |
|---|---|
| ACOM serija S, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, vključno s 60 m |
| ACOM 2000A | 160–10 m, brez 60 in 6 m |
| PowerGenius XL | 160–6 m, brez 60 m |

Ko postaja preide na nedovoljen pas, velja izbira **Fuori dalle bande ammesse** (Zunaj dovoljenih pasov):

- **STBY automatico** (Samodejni STBY) (privzeto): ojačevalnik preide v STBY in oddaja se brez njega; nobenega ukaza za pas proti temu pasu. Pred vsakim oddajanjem programa (CW, RTTY, glas, CW tipkovnica) program počaka, da ojačevalnik potrdi STBY: če ga ne potrdi v eni sekundi, ne odda. Tudi na dovoljenem pasu do ene sekunde čaka, da ojačevalnik potrdi pas: če ga ne potrdi, ga preklopi v STBY in oddaja samo s postajo.
- **Blocca la trasmissione del programma** (Blokiraj oddajanje programa): brez PTT, dokler se ne vrnete na dovoljen pas.
- **Solo avviso** (Samo opozorilo).

Z **Rimetti OPER** (Vrni OPER) se ojačevalnik ob vrnitvi na dovoljen pas sam vrne v OPER, a samo, če je STBY nastavil program, brez alarmov in potem, ko je ojačevalnik potrdil pravi pas. Nikoli ukazov za pas, STBY ali OPER med oddajanjem. Menjava pasu ali STBY, zahtevana med oddajanjem, se izvede takoj po vrnitvi v sprejem.

Pasovi tekmovanja ojačevalnika **nikoli ne blokirajo**: zunaj tekmovanja se dela tudi za diplome, vključno z WARC in 60 m. Z **Avvisa quando la banda non è del contest aperto** (Opozori, ko pas ne pripada odprtemu tekmovanju) se prikaže samo opozorilo.

> ⚠ Pozor: Program nadzoruje samo oddajanja, ki gredo skozenj. Nožni PTT, VOX ali ključ, priključen na postajo, ter ojačevalniki, ki sami sledijo postaji (CAT, BCD, Flex), nadzoru uidejo: program lahko ojačevalnik samo preklopi v STBY. Po menjavi pasu počakajte, da piše STBY, preden pritisnete PTT. Za zanesljivo blokado je potrebna strojna oprema (na primer linija INHIBIT pri KPA500 in KPA1500).

#### ACOM 2000A: ogrevanje, visoka napetost in «non risponde» (ne odgovarja)

Ob vklopu se elektronke 2000A ogrevajo **2 minuti in pol** (priročnik ACOM, razd. 4.1; manj, če ga znova vklopite v minuti po izklopu). V tem času ojačevalnik ostane v STBY in oddaja se samo s postajo.

- V spodnji vrstici se prikaže **RISCALDAMENTO 2:13** (ogrevanje) z odštevanjem. Odštevanje se začne s sporočilom ojačevalnika «accensione eseguita» (vklop izveden) ali z vklopnim impulzom, ki ga je poslal program.
- **OPER ostane blokiran**, dokler ojačevalnik ne potrdi visoke napetosti: sporočilo «HV ON», prehod v OPERATE ali meritev visoke napetosti nad 1000 V. Če odštevanje pride do nič brez potrditve, vrstica pokaže **RISCALDAMENTO: attesa alta tensione** (ogrevanje: čakanje na visoko napetost) in OPER ostane blokiran. Klik na OPER pokaže razlog.
- Če se program poveže z že vklopljenim 2000A, visoka napetost pride v nekaj sekundah iz meritev (par «pl» v privzetih meritvah). Dokler ne pride, vrstica kaže **HV non confermata** (HV ni potrjena).
- Po izklopu (z ukazom ali gumbom daljinskega upravljalnika) se prikaže **RAFFREDDAMENTO** (hlajenje) s pretečenimi minutami: ventilatorji se vrtijo, dokler se ojačevalnik sam ne izklopi.

**Amplificatore non risponde: è acceso?** (Ojačevalnik ne odgovarja: je vklopljen?) Če ojačevalnik (ACOM S ali 2000A) 5 sekund ne pošlje ničesar, se prikaže to opozorilo. Če ga program zna vklopiti (liniji DTR/RTS, privzeto obe), ima opozorilo gumb **Accendi** (Vklopi): pošlje impulz na liniji DTR/RTS vrat (3 sekunde za 2000A, 1 za serijo S). Protokol 2000A nima ukaza za vklop: potreben je kabel, ki pripelje DTR/RTS na vklopni vhod. Dokler ojačevalnik molči, ga tudi **klik na stanje** ojačevalnika vklopi, namesto da bi preklopil OPER/STBY. Po izklopu z ukazom se opozorilo ne prikaže, klik za vklop pa ostane.

**Sporočila o napakah 2000A.** Ojačevalnik pošilja napake kot številko (Exx) in parameter. Niti protokol niti uradni priročnik ne povesta, kateremu besedilu ustreza katera številka, zato vrstica kaže «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Napaka Exx, parameter yy: sporočilo je na zaslonu daljinskega upravljalnika ACOM). Pravo besedilo je na zaslonu. Spodaj so sporočila iz tabele 8-1 priročnika ACOM 2000A (julij 2020), prevedena, s priporočenim ukrepom. Opozorila V1–V4 (odstranite krmiljenje, krmiljenje previsoko, izgubljeni uporabniški podatki, opozorilo za baterijo) že imajo svoje ime.

| Sporočilo na zaslonu | Po slovensko | Kaj storiti |
|---|---|---|
| ADC - OVERFLOW | pretvornik A/D zunaj območja | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | okvara krmilne enote antene | preverite kabel med priključkom INTERFACE in antensko enoto |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | antenski rele sklenjen (ali razklenjen), ko ne bi smel biti | CTR |
| ARC FAULT | preboj (oblok) | poskusite znova; preverite kabel, preklopnik, anteno in ozemljitev (zrahljani kontakti, izolacija) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | samodejna zaščita: krmiljenje odstranjeno | krmiljenje ni bilo odstranjeno v 10 s po «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | okvara preklopnika pasov | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | okvara ali prenizka prednapetost | SP5; CTR |
| CAT CONNECTION FAULT | okvara povezave CAT | preverite kabel CAT in nastavitve CAT ojačevalnika in postaje |
| COVER INTERLOCK OPEN | varnostno stikalo pokrova razklenjeno | preverite pokrov; SP5 |
| DETECTED RF POWER AT WRONG TIME | VF ob napačnem trenutku | moč, inducirana iz bližnjega oddajnika? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | frekvenca krmiljenja zunaj območja | preverite frekvenco postaje; SP5 |
| DRIVE POWER TOO HIGH | krmiljenje previsoko | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | prevelik tok zaslonske mrežice / anode | RPA |
| FREQUENCY VIOLATION | nedovoljena frekvenca | potrebna je odobritev prodajalca za ta pas (licenca) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | izstopni zrak sprednje / zadnje elektronke prevroč | dovodi zraka (zadaj) in izstop (nad elektronkami) prosti; RPA |
| G1: EXCESSIVE GRID CURRENT | prevelik tok krmilne mrežice | RPA |
| G2: CURRENT TOO HIGH | previsok tok zaslonske mrežice | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | okvara vezja zaslonske mrežice | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | napetost zaslonske mrežice previsoka / prenizka | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | tok / napetost gretja zunaj mej | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | gretje vklopljeno pred začetkom čakalnega časa | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | visoka napetost previsoka / prenizka | RETE |
| HV TOO LOW AT POWER ON | visoka napetost prenizka ob vklopu | preverite vezavo transformatorja (priročnik ACOM, razd. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | tok zaslonske / krmilne mrežice / anode prisoten, čeprav bi moral biti nič | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | vhodni rele sklenjen, čeprav bi moral biti razklenjen | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | okvara kondenzatorja LOAD / TUNE | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | shranjeni podatki izgubljeni: preverite baterijo | priročnik ACOM, razd. 8.2 |
| LOW BATTERY DATA IS IN DANGER | prazna baterija, podatki ogroženi | priročnik ACOM, razd. 8.2 |
| LOW AIRFLOW | premajhen pretok zraka | dovodi zraka prosti; RPA |
| LOW GAIN | nizko ojačanje | RPA; preverite kabel med izhodom postaje in vhodom ojačevalnika |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | konflikt mikroprocesorja / okvara QSK | SP5 (pri QSK tudi CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | napetost motorjev previsoka / prenizka | RETE (prenizka: preverite tudi transformator) |
| REFLECTED POWER TOO HIGH | odbita moč previsoka | preverite kabel, preklopnik, anteno in ozemljitev; nastavite anteno na najmanjši SWR ali uporabite tuner; poskusite drugo anteno; VF, inducirana iz bližnjega oddajnika? |
| REMOVE AND REDUCE DRIVE POWER | odstranite in zmanjšajte krmiljenje | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | VF na anodi / na mrežici, čeprav bi morala biti nič | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | napetost zaslonske mrežice pred koncem čakanja | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | notranje napajanje zunaj mej | RETE |

Okrajšave: **SP5** = izklopite ojačevalnik za 5 minut in poskusite znova; **RPA** = zmanjšajte krmiljenje postaje in izvedite AUTO TUNE; **RETE** = preverite omrežno napetost in ali ustreza preklopniku napetosti; **CTR** = preverite krmilni kabel od postaje do vhoda KEY-IN.


### Rotatorji

Od enega do štirih rotatorjev, v **Nastavitve › Antenski rotatorji…**. Rotator, nastavljen v prejšnjih različicah, sam postane rotator 1. Brez rotatorjev glavno okno ostane tako, kot je bilo.

| Vrsta | Povezava |
|---|---|
| YA-ROT na tem PC | ukazi UDP na vratih 12000 in povratni položaj na 12001 (v YA-ROT mora biti vklopljeno poslušanje «PstRotator») |
| YA-ROT strežnik v omrežju | protokol rotctld: vrata 4533 za prvi rotator, 4534 za drugega… |
| Oddaljena postaja (IP-TRX-CTRL) | rotator 1–4 strežnika ali vsi skupaj, po isti povezavi kot radio (strežnik 0.6.5 ali novejši) |
| Hamlib | model rotatorja v Hamlib in vrata |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | serijska vrata |
| PstRotator | ukazi UDP (privzeto 127.0.0.1:12000) |
| Format N1MM | UDP, vrata 12040 |

**Za vsak rotator**: ime, barva (kazalec in snop na zemljevidu), **pokriti pasovi** (nič označeno = vsi), širina snopa, dvosmerna antena, popravek odčitka, **zamik** za skupno obračanje (180 = antena, nameščena obrnjeno nazaj), elevacija (če jo rotator ima). **Rampa** poskrbi za mehak zagon in ustavljanje rotatorja: 50 % hitrosti, nato 75 %, nato 100 %, pred prihodom pa obratno, s poljubnimi sekundami za vsak odsek. Deluje z Yaesu GS-232B in z rotctld (YA-ROT server): drugi krmilniki nimajo ukaza za hitrost. Snop se uporablja za zemljevid, za opozorilo «fuori dal fascio» (zunaj snopa) in za samodejno obračanje; od 50 MHz navzgor z odprtim modulom VHF velja širina po pasovih, vpisana v modulu.

**Plošča.** Ena vrstica pod trakom radia: levo krmiljeni rotator (**Vsa** = rotatorji uporabljenega pasu; ob menjavi pasu se vrne na Vsa in nobena antena se ne premakne), stopinje za ročni vnos (z elevacijo: `120/35`), **±°** (koraki po 1, 2, 5 in 10 stopinj v obe smeri: zaporedni kliki se seštevajo), **→ DX**, **LP** (dolga pot), **⟲** in **⟳** (prosto vrtenje) in **STOP**; nato okvir za vsak rotator z vetrovnico, položajem, ciljem in, če jih je več, z lastnima **→ DX** in **STOP**. Če noben rotator ne pokriva trenutnega pasu, plošča to pove. Izklopi se na zavihku **Možnosti**. S **prostim vrtenjem** se antena vrti v tisto smer, dokler ne pritisnete STOP, ali do konca hoda oziroma do roba prepovedanega sektorja; potreben je rotator, ki sporoča svoj položaj. Od 50 MHz navzgor se ob STOP prikaže opozorilo, kadar je vpisana postaja zunaj snopa, ali pa smer, ki jo svetuje modul VHF: **Zavrti** obrne anteno tja. Če je v možnostih vklopljen **Močan veter** (privzeto je izklopljen), program vsake četrt ure prebere veter iz Open-Meteo in nad pragom predlaga, da anteno postavite vzdolž vetra; sam je ne premakne. Če se obhod poslušanja modula VHF ustavi, ker ste anteno obrnili drugače, se prikaže **Giro in pausa** (Obhod na premoru) z **Riprendi** (Nadaljuj) in **Torna a …°** (Nazaj na …°): antena se premakne samo ob kliku.

| Tipka | Kaj naredi |
|---|---|
| Alt+L / Alt+Shift+L | zavrti rotatorje pasu proti postaji v polju klicnega znaka / dolga pot |
| Ctrl+Shift+B | **ustavi vse rotatorje** |

Po ukazu **STOP** program izpiše «fermo» (ustavljen) šele, ko vidi, da antena stoji. Če STOP ne prispe, ga ponavlja dve minuti in vam to pove; če se antena po treh ukazih STOP še vrti, odklopite napajanje krmilnika. EasyComm I nima ukaza STOP.

**Prepovedani sektorji.** Vpišejo se po eden na vrstico, v stopinjah in v smeri urnega kazalca, po želji z imenom: `120-150 tetto del vicino`. Drugi interval v isti vrstici ali ime, ki vsebuje dve številki, povezani z vezajem (`casa 12-14`), se zavrne. Prejšnji način, brez imen in s podpičjem (`300-20; 90-110`), je še vedno v redu. Na vetrovnicah in na zemljevidu so prikazani v rdeči (izklopijo se na zavihku **Možnosti**), obhod poslušanja pa preskoči postaje obhoda, ki padejo vanje. Rotator tja ne gre in, če je krmiljen neposredno, izbere pot, ki jih ne prečka; če je ni, se ne premakne in program pove, kateri sektor to preprečuje. Pri YA-ROT, PstRotator, formatu N1MM in oddaljenem strežniku se preverja samo cilj, ker o poti odločajo sami.

**Varnost.** Če je rotator dobil ukaz, položaj pa se 10 sekund ne spremeni, ali če se vrti več kot 120 sekund, ga program ustavi in opozori (**Blokiran rotator** in **Najdaljše vrtenje**, 0 = nadzor izklopljen). Potreben je rotator, ki sporoča svoj položaj.

Po varnostni ustavitvi samodejno obračanje, Luna in obhod poslušanja tega rotatorja ne premikajo več, dokler ga prvič ne zavrtite ročno; STOP ne zadošča. Program na to spomni: «Rotore …: fermato per sicurezza. Prova prima a girarlo a mano» (Rotator …: ustavljen zaradi varnosti. Najprej ga poskusite zavrteti ročno).

Če se rotator sploh ne zažene, se je ukaz morda izgubil: program ga z opozorilom dvakrat ponovi, preden rotator ustavi. Skupni čas do zaustavitve ostane enak.

> ⚠ Pomembno: STOP in nadzor programa ne nadomeščata končnih stikal rotatorja.

**Samodejno obračanje** (zavihek **Možnosti**): izbere se ločeno za HF, za 50 in 70 MHz ter od 144 MHz navzgor, med **nikoli**, **samo če je zunaj snopa** in **vedno**. Na HF je privzeto **nikoli**, kdor ga je imel prej vklopljenega, pa ga najde od 50 MHz navzgor. Ko je lokator postaje v polju klicnega znaka znan (vpisan, iz call history ali iz klepeta KST), se rotator po 1,2 sekunde brez tipkanja obrne proti njej; pri razlikah pod 3° se ne premakne. Medtem ko kličete CQ (RUN), se nikoli ne obrne sam, na nobenem pasu: prikaže se «fuori dal fascio» (zunaj snopa) z **Zavrti** (na HF samo, če je samodejno obračanje za ta pas vklopljeno). Med oddajanjem, tudi pri ročno pritisnjenem PTT, se ne začne. Po STOP ali ročnem ukazu (stopinje, **→ DX**, prosto vrtenje) se antena za to postajo ne zavrti več sama, niti če popravite njen klicni znak: plošča napiše «… è a 45°: fuori dal fascio» (… je na 45°: zunaj snopa) z **Zavrti**, samodejno obračanje pa se nadaljuje z naslednjo postajo. Ne začne se niti za postajo, povzeto iz zvez «Da finire» (za dokončanje). Od 50 MHz navzgor ostane smer brez lokatorja neznana. V tekmovanjih prek Lune se nikoli ne obrne sam: tam je na plošči rotatorjev gumb **Luna**. Z enim klikom antena sledi Luni po azimutu in, če ga rotator ima, po elevaciji ter se premakne vsaki 2° (korak in najmanjša elevacija sta v možnostih); če je Luna nizko, počaka, da se dvigne. STOP ali kateri koli drug ukaz rotatorju sledenje izklopi. Gumb se prikaže v tekmovanjih, ki imajo v imenu EME ali MOON, kot je ARRL EME.

**Hod in prekrivanje (overlap).** Začetek in konec hoda sta privzeto 0 in 360°. Nekateri rotatorji se vrtijo čez poln obrat, do 450° (npr. Yaesu G-450/G-800/G-1000 z GS-232, mnogi SPID): če je **Konec hoda** nad 360, program izbere **najkrajšo pot** od trenutnega položaja. Če je antena na 400° (torej 40° v prekrivanju) in zahtevate 30°, gre rotator na 390°, namesto da bi se vrnil za 370°; od 350° proti 10° gre čez sever in se ustavi na 370°. Velja za GS-232, SPID, EasyComm in Hamlib (preverite, ali model sprejema več kot 359°). **Nord passante (fine corsa a Sud)** (Prehod čez sever, omejilnik na jugu) je za rotatorje, ki gredo čez sever; njihovo prekrivanje je na jugu in se vpiše v **Overlap a Sud** (Prekrivanje na jugu; SPID, EasyComm in Hamlib; GS-232 ne). Vodeno preverjanje vpraša za konec hoda, prekrivanje in sektorje vsakega rotatorja ter ima **Prova: gira di 10°** (Preizkus: zavrti za 10°), ki se začne samo ob kliku. YA-ROT, PstRotator in oddaljeni strežnik hod upravljajo sami.

### SO2R: naprava OTRSP

YA-CONTEST upravlja preklopnike SO2R s protokolom **OTRSP** (Open Two Radio Switching Protocol avtorja K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI in podobni. Nastavi se v **Impostazioni › Radio, keyer e audio › SO2R** (Nastavitve › Radio, keyer in zvok › SO2R).

| Polje | Privzeto | Kaj naredi |
|---|---|---|
| Dispositivo (naprava) | brez | OTRSP |
| Porta COM del dispositivo (vrata COM naprave) | | serijska vrata (tudi navidezna) preklopnika |
| Velocità (hitrost) | 9600 | 9600 8N1 po protokolu |
| Cuffie (slušalke) | samo postaja s fokusom | mono (RX1/RX2), stereo s postajo 1 levo (RX1S/RX2S), obrnjen stereo (RX1R/RX2R) |
| Banda al dispositivo (pas napravi) | izklopljeno | ob vsaki spremembi pasu pošlje BAND1 in AUX1 s kodo BCD Yaesu (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), za pomožne izhode, uporabljene kot pasovni dekoder |

Kaj naredi program:

- Ob zagonu zahteva ime in strojno programsko opremo (**?NAME**, **?FW**) in ju pokaže v vrstici; nekatere naprave ne odgovorijo, ukazi pa se vseeno pošiljajo. Nato pošlje **TX1** in izbiro slušalk za postajo s fokusom.
- **Pred vsakim oddajanjem** programa (CW, RTTY, glas, TUNE) premakne fokus oddajanja na postajo, ki oddaja (TX1/TX2), in počaka 20 ms na releje. **Nikoli med oddajanjem**: ukaz se zavrne.
- Slušalke sledijo postaji s fokusom v izbranem načinu. Če naprava ne zna sterea ali obrnjenega sterea, uporabi, kar zna (pravilo protokola).
- Če naprava zahteva prekinitev oddajanja (dogodek **$AB**, na primer ker ste med PTT zamenjali postajo na njeni plošči), program oddajanje prekine.
- PTT in CW lahko gresta prek linij RTS (PTT) in DTR (CW) istih vrat: izberite ta vrata za PTT (rts) in za CW (dtr) na zavihku **Trasmissione** (Oddajanje).

**Prova manuale** (Ročni preskus): gumb **Prova manuale…** (Ročni preskus…) odpre ploščo s TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, izhodom AUX1 in poizvedbami «?» (ping), ?NAME, ?FW, ?TX in ?RX. Pod njo je zapis tega, kar gre po vratih. Uporabi že vklopljeno napravo ali odpre vrata, izbrana v oknu.

> ⚠ Pozor: Danes YA-CONTEST upravlja **samo eno postajo**: fokus je vedno na postaji 1, postajo 2 pa je mogoče preizkusiti samo z ročne plošče. Za popoln SO2R manjkajo druga postaja (CAT), druga vnosna vrstica, tipke za preklop fokusa in sterea (kot Ctrl+Alt v DXLog) ter izmenični CQ na obeh postajah. Protokol je bil preizkušen s simulirano napravo, ne s pravim preklopnikom.

## 11. Cluster in spoti

V **Impostazioni › Rete…** (Nastavitve › Omrežje…), razdelek **Cluster / RBN / skimmer**, izberite vozlišče s seznama: 58 javnih vozlišč s skimmerji CW/RTTY (datoteka `data/clusters.csv`), najprej strežniki RBN, nato italijanska vozlišča, evropska in preostali svet. Ob imenu je vrsta skimmerja. Ali pa izberite enega od dveh **indirizzi tuoi** (vaših naslovov, host:vrata). S **Connetti all'avvio** (Poveži ob zagonu) se program poveže z vašim klicnim znakom; privzeto izklopljeno. Če cluster 15 minut ne pošlje ničesar, se program sam znova poveže in to pove v spodnji vrstici.

| Dejavnost | Priporočeno vozlišče |
|---|---|
| Tekmovanja CW | bližnje vozlišče s skimmerjem CW |
| Tekmovanja RTTY | `telnet.reversebeacon.net:7000` ali cluster z omogočenim RTTY (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

V tekmovanju je tok RBN na stotine spotov na minuto: boljše je bližnje vozlišče s filtri na strani strežnika. Ukazi za filtre so v `docs/CLUSTER.md`.

### Band map

Podokno **Bandmap e cluster** (Band map in cluster) prikazuje spote trenutnega pasu na njihovi frekvenci, brez omejitve števila (spot izgine šele, ko poteče, privzeto po 30 minutah), na navpičnem ravnilu kot v QARTest:

- **ravnilo levo** s frekvencami; **klik na ravnilo**: postaja preide na to frekvenco (namig pod miško pove, kam);
- **oranžna črta**: frekvenca postaje; band map ji sledi;
- **oznaka «CQ»** s črtkano črto (samo HF): kjer ste klicali; klik vas vrne tja v RUN, kot Ctrl+Q;
- **bleda oznaka «non chiamata»** (neklicana): postaja, vpisana v S&P in zapuščena, preden ste jo poklicali (poglavje 5). V cluster ne gre;
- **kolesce**: premika pas; **Ctrl + kolesce** ali gumba **+ / −** v naslovu: povečava (izbira se ohrani);
- bližnje oznake se ne prekrivajo: premaknejo se za vrstico nižje, s črtico, ki kaže na dejansko frekvenco;
- v vseh samodejnih razporeditvah je band map prvi stolpec levo;
- **Ctrl+A**: prikaže ali skrije band map (v veliki razporeditvi se stolpec zapre in dnevnik se razširi);
- v **Impostazioni › Rete…** (Nastavitve › Omrežje…), razdelek **Band map**: **vrstni red** (frekvence od zgoraj navzdol naraščajoče ali padajoče) in **prosti prostori**: če je polje označeno, se deli pasu, oddaljeni od vsakega spota vsaj 500 Hz (CW, RTTY, digitalni) ali 3,5 kHz (SSB, AM, FM), obarvajo z izbrano barvo (privzeto prosojna zelena, #3338B000); obe vrednosti se spremenita tam. Izračunani so samo iz prejetih spotov: prostor brez spotov v etru ni nujno prost. Na VHF in UHF so izvzeti segmenti svetilnikov, vse, kar je čez rob pasu (146 MHz na 2 m), in v foniji spodnji del za CW in EME (pod 144,150). Od 50 MHz navzgor je v foniji razdalja odvisna od moči, vidne v spektru: 3 kHz od šibkih glasov, do 10 kHz od zelo močnih. Če se samodejni CQ začne blizu klicne frekvence (npr. 144,300), se prikaže opozorilo, CQ pa se vseeno odda. V istem razdelku izberete, **koliko časa ostanejo spoti**, od 5 do 240 minut: eno trajanje za tiste, ki so jih napisali ljudje (cluster in klepet), in eno za samodejne (RBN in skimmer), privzeto 30 in 30. Isto trajanje velja za panadapter. Če je band map z RBN prepolna, zmanjšajte drugo;

- barve kot v N1MM: zeleno postaje, vredne vsaj dveh različnih množiteljev, rdeče tiste, vredne enega, svetlo modro nove, sivo prečrtano dvojniki; bledo sivo (neprečrtano) postaje, s katerimi vam pravila ne dovolijo vzpostaviti zveze (ARRL DX iz Italije: kdor ni W/VE). Ostanejo vidne, štejejo kot zasedene frekvence v prostih prostorih za CQ in Ctrl+↑/↓ jih preskoči; stanje se ob vsaki spremembi znova izračuna iz dnevnika, po pasu in načinu dela; Množitelji so poudarjeni: klicni znak na polnem zelenem ali rdečem ozadju.
- **komentar spota šteje**: program iz njega prebere vrednosti izmenjave, ki jih potrebuje odprto tekmovanje, in z njimi ugotovi, ali je spot množitelj. Prepozna reference IOTA («IOTA EU-123», «EU123», «EU-123 Isle of X»), lokatorje («JN61FW»; pri dveh lokatorjih v obliki «IO91<ES>JN70» velja drugi, lokator spotane postaje), cone CQ («Z14», «zone 14», «CQZ 14») in ITU («ITU 28»), kode seznamov tekmovanja (pokrajine, zvezne države ZDA, province VE, sekcije…), ko je v komentarju samo ena ali je tam ključna beseda («PROV NA», «STATE IN», «DOK P03»). Pogoste besede, podobne kodam (IN, OR, ME, NA, TO…), veljajo samo za ključno besedo. Kar je povedal en spot, ostane za postajo znano tudi, ko pozneje pride spot brez komentarja (npr. iz RBN); če komentar ne pove ničesar, veljajo dnevnik, call history, država (IOTA) in znani lokatorji;
- v tekmovanjih IOTA je ob klicnem znaku prebrana referenca; če je množitelj že narejen v načinu dela spota, manjka pa v drugem načinu na istem pasu, se prikaže **→SSB** (ali **→CW**), ob prihodu spota pa kratko sporočilo spodaj («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Velja za vsa tekmovanja, katerih množitelji se štejejo po načinu dela;
- spoti s pasov zunaj tekmovanja se ne sprejmejo; spoti načinov dela zunaj tekmovanja se ne prikažejo (način dela je tisti, ki ga navaja spot, sicer se izpelje iz frekvence);
- **eno samo mesto**: od postaje ostane samo zadnji spot za pas in način dela; če sta dva spota znotraj 1 kHz, velja natančnejša frekvenca. Negotovi spoti («forse …», morda …) nimajo polnega ozadja množiteljev;
- **klik** na spot: QSY, klicni znak v polje in prehod v S&P, kot N1MM. Postaja prevzame tudi **način dela spota**, če ga spot navaja, če ima tekmovanje en sam način ali če je frekvenca v jasnem delu pasu (20 m: CW do 14070, SSB od 14112; 144, 432 in 1296 MHz: CW pod ,150, SSB od tam navzgor), in samo, če ga tekmovanje predvideva; v negotovih delih se način dela ne spremeni;
- **split in RIT** se izklopita, ko greste na spot, vpišete frekvenco ali zamenjate pas; pri vrtenju VFO ostaneta. Če komentar pove, kje postaja posluša («UP 2», «DN 1», «QSX 14205»), spot to pokaže in **drugi klik na isti spot vklopi split** na to frekvenco. «UP» brez številke pomeni 1 kHz v CW in digitalnih načinih, 5 kHz v foniji;
- **Ctrl+↑ / Ctrl+↓**: prejšnji ali naslednji spot na pasu; dvojniki, spoti «forse …» (morda …) in tisti, skriti s filtri, se preskočijo;
- **desni klik** na spot: odstranitev ali **… è di…** (… je iz…), da postaji določite pravo državo (poglavje 5);
- **med oddajanjem** (sporočilo CW, RTTY ali glasovno, CW tipkovnica, vklopljen PTT ali postaja, ki sporoča, da je v TX, tudi s PTT mikrofona ali pedalom) klik na spote in na ravnilo, Ctrl+↑/↓, klik na oznake in na spekter panadapterja ter QSY, ki ga zahteva modul VHF, **ne premaknejo postaje**: prikaže se samo opozorilo «In trasmissione: QSY bloccato» (oddajanje: QSY blokiran). Tako nepazljiv klik ne spremeni frekvence (in pasu ojačevalnika ali pasovnega dekoderja), medtem ko gre ven VF. Ustavita se tudi obhod poslušanja in samodejno obračanje. Če je postaja po podatkih programa vedno v oddajanju, izklopite **Trasmissione letta dalla radio** (Oddajanje, prebrano iz radia; poglavje 15).

**Filtri.** Gumb **Filtri** (Filtri) v naslovu band map odpre meni; izbire ostanejo od zagona do zagona in veljajo tudi za oznake panadapterja (in panadapterja modula VHF) ter za Ctrl+↑/↓:

- **Pokaži narejene postaje na njihovi frekvenci**: postaje, narejene v S&P, ostanejo na band map tam, kjer ste jih naredili, toliko časa, kot je izbrano v **Narejene postaje obdrži** (privzeto 1 ura). Če jih spot iz clustra kaže drugje, se takoj premaknejo. Zveze v Run se ne označijo: tam je frekvenca vaša;
- **Označi glasove, vidne na panadapterju (SSB?)**: glejte panadapter;
- **Voci dove c'è un collegato: in grigio («forse…») e saltate con Ctrl+Su/Giù** (Glasovi, kjer je že narejena postaja: v sivi («morda…») in preskočeni s Ctrl+↑/↓): privzeto vklopljeno;
- **Zavrzi spote FT8 in FT4**: privzeto vklopljeno, odstrani spote, ki jih skimmerji FT8 nekaterih clustrov na desetine pošiljajo na isti frekvenci. Prepoznajo se po načinu dela, komentarju ali frekvenci. Ne velja, če delate v FT8 ali FT4 ali v izključno digitalnem tekmovanju;
- **Nascondi i doppi** (Skrij dvojnike);
- **Nascondi i già collegati (banda e modo)** (Skrij že narejene, pas in način dela): tudi postaje, ki bi jih pravila dovolila narediti znova;
- **Solo moltiplicatori** (Samo množitelji);
- **Nascondi oltre 800 km (dai 50 MHz in su)** (Skrij nad 800 km, od 50 MHz navzgor): privzeto izklopljeno; kilometri se spremenijo v **Impostazioni › Rete…** (Nastavitve › Omrežje…). Postaja brez znanega lokatorja ostane, prav tako tista, ki vam je pisala v klepetu ali ima z vami sked;
- **Un posto solo per stazione, banda e modo; salta gli spot «forse…»** (Eno samo mesto za postajo, pas in način dela; preskoči spote «morda…»): privzeto vklopljeno;
- **Andando su uno spot metti la radio nel suo modo (CW, SSB, RTTY)** (Ob prehodu na spot preklopi radio v njegov način dela): privzeto vklopljeno;
- **Cambiando stazione spegni split e RIT, e proponi lo split degli spot «UP»** (Ob menjavi postaje izklopi split in RIT ter predlagaj split za spote «UP»): privzeto vklopljeno;
- **Skimmer: anche chi è in QSO** (Skimmer: tudi tisti v zvezi): ali naj se prikažejo tudi postaje, ki jih skimmer tega računalnika sliši odgovarjati drugi, ne da bi klicale CQ. Izbere se ločeno **na HF** (privzeto izklopljeno) in **od 50 MHz navzgor** (privzeto vklopljeno);
- **Punti minimi** (Najmanj točk): samo spoti, ki bi bili vredni vsaj toliko točk (postaje, s katerimi zveza ni mogoča, izginejo);
- **viri**: spoti iz clustra, RBN in skimmer clustra, skimmer tega PC, klepet ON4KST (samo panadapter);
- **Mostra tutto** (Prikaži vse) odstrani filtre.
- **Opozori, ko me spotajo**: opozorilo, ko se vaš klicni znak pojavi v clustru, medtem ko kličete CQ, zlasti če sta frekvenca ali klicni znak napačna. Privzeto vklopljeno. Če pravilnik vaše kategorije prepoveduje cluster, ga ne uporabljajte.

Z vklopljenim filtrom je gumb krepak in pove, koliko spotov skriva, npr. «Filtri (12)». Sive postaje, s katerimi zveza ni mogoča, ostanejo vidne, dokler jih filter ne odstrani. Skriti spoti **vseeno štejejo** kot zasedene frekvence v prostih prostorih za CQ: skrit dvojnik ne ustvari prostega prostora tam, kjer je v etru nekdo.

Brez clustra podokno sporoča «Cluster non collegato: Impostazioni › Rete.» (Cluster ni povezan: Nastavitve › Omrežje.).

**Pošiljanje spota.** Makro `{SPOT}` (privzeto CW F10) pošlje `DX frequenza nominativo` za klicni znak v polju. **Alt+F3** naredi enako; s praznim poljem pošlje zadnjo zvezo, narejeno tukaj, z **njeno** frekvenco, če je mlajša od 10 minut. **Ctrl+Alt+F3** objavi vas same: v tekmovanjih, za katera program ve, da je to prepovedano, najprej vpraša za potrditev (**Manda lo stesso** (Vseeno pošlji) ali **Annulla (Esc)** (Prekliči)); v drugih pravilnik preverite sami.

### Odprtja pasov (iz spotov)

**Pogled › Odprtja pasov (iz spotov)…** za vsak pas HF tega delovnega mesta in celino pokaže, koliko različnih postaj je bilo slišanih z vaše celine v zadnjih 10 minutah, in potek zadnjih 3 ur. Z vsaj 5 postajami je pas poudarjen: odprt je. Klik na pas tja nastavi radio. Potreben je povezan cluster, najbolje z RBN.

### Kje me slišijo (RBN)

**Pogled › Kje me slišijo (RBN)…** pokaže, kateri skimmerji slišijo vaš CQ: za vsak pas tega delovnega mesta in celino, koliko jih je bilo v zadnjih 15 minutah, mediano moči signala in potek zadnjih 3 ur. Spodaj je seznam skimmerjev, od najmočnejšega. Pomaga pri izbiri pasu in antene ali pri presoji, ali se splača spremeniti frekvenco. Skimmerji slišijo samo CW in RTTY, potrebno pa je vozlišče clustra, ki pošilja spote RBN.

## 12. Več operaterjev

Več kopij YA-CONTEST v omrežju si deli dnevnik, z zaporo oddajanja (interlock). Nastavi se v **Impostazioni › Rete…** (Nastavitve › Omrežje…), razdelek **Multi-operatore (più PC in rete)** (Več operaterjev, več računalnikov v omrežju).

1. Vsa delovna mesta odprejo isto tekmovanje.
2. Na enem delovnem mestu: **Collega più postazioni** (Poveži delovna mesta) vklopljeno, **Questa postazione** (To delovno mesto) = principale (glavno).
3. Na ostalih: secondaria (pomožno), z **Indirizzo della principale** (Naslov glavnega; npr. 192.168.1.10).
4. **Nome della postazione** (Ime delovnega mesta) na vsakem drugačno (npr. RUN1, MULT; prazno = ime računalnika). Če imata dva računalnika enako ime, se drugi zavrne s sporočilom, da ga je treba spremeniti.
5. Enaka **Porta TCP** (Vrata TCP; privzeto 12070). **Parola segreta** (Skrivno geslo) ustvari glavno delovno mesto samo: na drugih je ni treba vpisati.
6. **Trasmettitore** (Oddajnik): 1 (run) ali 2 (mult / TX2).

**Vstop PC v omrežje.** Prvič sekundarno delovno mesto zaprosi za vstop: zgoraj se na obeh PC prikaže ista 6-mestna koda. Če se ujema, na glavnem pritisnite **Accetta** (Sprejmi). PC prejme geslo in ostane med **PC di fiducia** (Zaupanja vredni PC; **Impostazioni › Rete…**, Nastavitve › Omrežje…): naslednjič vstopi sam. Po **Rifiuta** (Zavrni) ta PC ne vztraja: **Chiedi di nuovo** (Zaprosi znova) poskusi še enkrat.

Če se zaupanja vreden PC predstavi z drugačnim ključem, se omrežje ustavi in vpraša: **È lo stesso PC** (To je isti PC) izberite samo, če ste ga znova namestili ali nanj dali starejšo različico. **Togli** (Odstrani) na glavnem delovnem mestu izloči PC in spremeni geslo; drugi novega prejmejo sami.

PC s starejšo različico ne zna zaprositi: posodobite ga ali pa geslo vanj prepišite ročno (**Mostra** (Prikaži) ali **Copia** (Kopiraj) na glavnem). Posodobite vse PC hkrati, nikoli med tekmovanjem.

Zveze in QTC z vsakega delovnega mesta pridejo v dnevnik ostalih; prav tako popravki in brisanja. Že poln dnevnik se prenese ob prvi sinhronizaciji. Stanje povezave je prikazano v spodnji vrstici. Poleg dnevnika je datoteka `.multiop.json` s stanjem deljenja. V tekmovanjih z zaporedno številko se številka **rezervira pri glavni postaji**, ko oddajate izmenjavo (v foniji, ko s klicnega znaka preidete na izmenjavo): ta gre v dnevnik in, dokler omrežje deluje, dva operaterja nikoli ne pošljeta iste. Če zveza ne uspe, številka ostane vrzel v zaporedju. Če glavna postaja ne odgovori, opozorilo pove, da se uporablja števec tistega računalnika.

**Drugačen dnevnik.** Če ima dnevnik sekundarnega delovnega mesta drug klicni znak (tudi če je prazen) ali zveze, ki so več kot 3 ure oddaljene od zvez v omrežju, se ne izmenja nobena zveza, dokler ne izberete: **Log nuovo vuoto** (Nov prazen dnevnik; napolni se z zvezami iz omrežja, sedanji ostane v arhivu), **Unisci** (Združi; oba dnevnika postaneta eden, za vse) ali **Annulla** (Prekliči; delovno mesto ostane nepovezano; **Collega** (Poveži) na traku zgoraj poskusi znova). Poskusni dnevnik, narejen malo pred tekmovanjem, je lahko videti enak: preverite sami.

**Ura računalnikov.** Če se ura delovnega mesta in ura glavnega razlikujeta za več kot 2 sekundi, se prikaže opozorilo. Ure se ne spreminjajo: uskladite jih v operacijskem sistemu.

**CLEARLOG in brisanja.** V omrežju je dnevnik en sam. **CLEARLOG** je mogoče dati samo z glavnega delovnega mesta; izprazni dnevnik vseh, potem ko naredi njegovo kopijo (poglavje 16). Tudi zveza, izbrisana z Delete, izgine z vseh: če jo je naredilo drugo delovno mesto, vprašanje pove, katero.

### Delovna mesta v omrežju in sporočila (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (Pogled › Delovna mesta v omrežju in sporočila…) (**Alt+J** ali **Alt+I**, ki ga tudi zapreta) odpre okno, ki pove, kaj dela vsako delovno mesto: operater, pas, frekvenca, način dela, RUN ali S&P, narejene zveze, zadnja zveza in pasovi, ki jih lahko uporablja (stolpec **Sue bande** (Njegovi pasovi)). Vaša vrstica je poudarjena; rumena pika označuje, kdo oddaja. Če je drugo delovno mesto izbralo pasove, ki so tudi vaši, to pove trak zgoraj: **Va bene così** (V redu je tako) ga odstrani. Ne blokira ničesar.

- **Sporočila.** Pišite spodaj in pritisnite **Enter**: kazalec se vrne v klicni znak. **Alt+G** vas takoj postavi v pisanje. V **A:** (Za:) izberite **tutti** (vsi) ali eno samo delovno mesto, tudi s klikom na njegovo vrstico. Zvezdica označuje sporočila, napisana samo vam.
- **Passa nominativo** (Predaj klicni znak) izbranemu delovnemu mestu pošlje klicni znak v polju, frekvenco in način dela. Kdor ga prejme, najde gumb **Vai a …** (Pojdi na …) in spot v svoji band map.
- Ko pride sporočilo, se okno prikaže samo, kazalec pa ostane v klicnem znaku. Če odznačite **Compare da sola quando arriva un messaggio** (Prikaže se samo, ko pride sporočilo), se pri zaprtem oknu sporočilo prebere v spodnji vrstici.

Sporočila ostanejo, dokler je program odprt.

### Če se glavno delovno mesto ustavi

Če glavno delovno mesto odgovori, a PC ne spusti v omrežje, na traku piše «Non collegato» (Ni povezano) in razlog: skrivno geslo, ura, že uporabljeno ime, drugo tekmovanje. V tem primeru se **Diventa principale** (Postani glavno) ne prikaže: bili bi dve glavni.

Po 5 sekundah brez odgovora se na sekundarnih zgoraj prikaže trak «Rete caduta dalle …» (Omrežje ne deluje od …). Vsak nadaljuje z vpisovanjem na svojem računalniku.

1. Na **enem samem računalniku** pritisnite **Diventa principale** (Postani glavno) in potrdite: odtlej zaporedne številke in dovoljenja za oddajanje daje on.
2. Druga delovna mesta v istem lokalnem omrežju se povežejo nanj sama in zveze se združijo brez podvajanja. Pri VPN ali če požarni zid blokira objave (UDP, enaka številka kot vrata TCP), ročno spremenite **Indirizzo della principale** (Naslov glavnega) v **Impostazioni › Rete…** (Nastavitve › Omrežje…).
3. Ko se staro glavno delovno mesto vrne, vpraša, kaj naj naredi: **Diventa secondaria** (Postani sekundarno) ali **Resta principale** (Ostani glavno).

Zaporedne številke, ki sta jih med izpadom omrežja poslali dve delovni mesti, se označijo (**Vedi** (Pokaži) prikaže seznam), nikoli pa se ne spremenijo: korespondenti so sprejeli prav te. Trak ob izpadu omrežja se izklopi v **Impostazioni › Rete… › Rete caduta** (Nastavitve › Omrežje… › Omrežje ne deluje).

### Pravila oddajanja

Če je **Regole di trasmissione** (Pravila oddajanja) nastavljeno na «Automatica (dal contest e dalla categoria)» (samodejno, po tekmovanju in kategoriji), pravila izhajajo iz pravilnika odprtega tekmovanja in iz kategorije (poglavje 4):

| Kategorija | Tekmovanje | Pravila |
|---|---|---|
| single-op | vsa | en signal naenkrat; menjave pasu samo, če jih kategorija omejuje (npr. EUHFC: 10 menjav pasu in načina dela na uro) |
| MULTI-OP, LIMITED ali UNLIMITED | vsa | en signal na pas |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | dva signala na različnih pasovih, največ 8 menjav pasu na uro na oddajnik |
| MULTI-OP, TWO | ARRL DX | kot zgoraj, s 6 menjavami na uro |
| MULTI-OP, TWO | IARU HF | dva signala na različnih pasovih |
| MULTI-OP, ONE | CQ WW CW in SSB, All Asian, ARI DX, Russian DX, SAC | run in postaja za množitelje (mult) na drugem pasu, samo novi množitelji; 10 minut na pas |
| MULTI-OP, ONE | CQ WW RTTY | run in postaja za množitelje (mult) na drugem pasu, samo novi množitelji; največ 8 menjav pasu na uro na oddajnik |
| MULTI-OP | WAE | run in postaje za množitelje (mult) na drugih pasovih, samo novi množitelji; 10 minut na pas samo za run |
| MULTI-OP, ONE | CQ WPX, ARRL DX | en signal naenkrat, največ 10 menjav pasu na uro |
| MULTI-OP, ONE | IARU HF | en signal naenkrat, 10 minut na pas |
| MULTI-OP, ONE | WW Digi | en signal naenkrat, največ 8 menjav pasu na uro |
| MULTI-OP, ONE | ARRL 10 m | en signal naenkrat |

Druga tekmovanja sledijo svoji definiciji. Okno pokaže, katero pravilo velja za odprto tekmovanje. Ostale postavke seznama vsilijo določen pravilnik.

Pred vsakim oddajanjem (makro, glas, TUNE, CW tipkovnica) delovno mesto zaprosi za dovoljenje; če pravila tega ne dovolijo, se oddajanje ne začne in spodnja vrstica pove zakaj. Postaja za množitelje (mult) oddaja samo, če je trenutni klicni znak nov množitelj, kjer to pravilo zahteva.

**TX VIETATO (TX PREPOVEDAN).** Ko pravilo ne dovoli oddajanja, nad dnevnikom utripa rdeč okvir z rumenim napisom **TX VIETATO**, razlogom in preostalim časom: «20 m libera alle 18:32 · mancano 4:10» (20 m prosto ob 18:32 · še 4:10), «cambi finiti: libera alle …» (menjave porabljene: prosto ob …), «stazione mult: solo nuovi moltiplicatori» (postaja mult: samo novi množitelji), «è la banda della run» (to je pas postaje run), ali katero delovno mesto oddaja. CW, RTTY, digitalni načini, glasovna sporočila in TUNE so blokirani, tudi če omrežje odpove; **mikrofon pa ne**: v foniji odločate vi. Zveza, narejena, ko jo je pravilo prepovedovalo, ostane v dnevniku in gre med zveze za preverjanje (poglavje 5). Okvir se izklopi v **Impostazioni › Rete… › TX VIETATO** (Nastavitve › Omrežje… › TX PREPOVEDAN); blokada ostane.

**En operater, dva računalnika in dve postaji.** Sporočilo zveze ustavi CQ druge postaje, tudi samodejni; za nadaljevanje pritisnite F1. Če druga pošilja sporočilo zveze, vaše počaka in se odda samo, ko ta konča, največ 30 sekund; **Esc** ga odstrani. Tukaj signal druge postaje ne sproži **TX VIETATO** (TX PREPOVEDAN).

**Več operaterjev na istem pasu.** Zveza ima prednost pred CQ. Če ima drugo delovno mesto zvezo, se vaš samodejni CQ ustavi, vrstica oddajanja pove, koga se čaka («CQ: aspetto, POSTO2 è in QSO con DL1ABC», CQ: čakam, POSTO2 ima QSO z DL1ABC), nato pa sam nadaljuje. Zveza drugega velja, dokler ima klicni znak v polju, in še 45 sekund po njegovi zadnji oddaji. Ročno pritisnjen F1, brez samodejnega CQ, se odda takoj. Izklopi se v **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Nastavitve › Omrežje… › Samodejni CQ in zveze drugih).

**Kdo je naredil zvezo.** V polje klicnega znaka vpišite **RUN** ali **MULT**, da poveste, ali je ta računalnik oddajnik 1 ali 2. Tudi z enim samim računalnikom ukaza veljata za naslednje zveze, če ima kategorija dva signala. Številka gre v zadnji stolpec Cabrilla in se popravi v **Modifica QSO** (Urejanje zveze).

> ⚠ Pozor: Pravila izhajajo iz definicij tekmovanj, pravilniki pa se spreminjajo iz leta v leto: preverite jih pred tekmovanjem. Delo z več operaterji je bilo preizkušeno samo s simulacijami, ne z dvema pravima računalnikoma v omrežju: pred tekmovanjem naredite preizkus.

### IAC v skupini: več operaterjev, vsak s svojim klicnim znakom

V IAC vsak klicni znak uporablja samo njegov imetnik. Skupina lahko dela z enim samim dnevnikom, z istega računalnika ali z več računalnikov v omrežju: vsak operater ima svoje dvojnike, svoje bonuse, svoje točke in svoje datoteke EDI. S klicnim znakom sekcije (IQ) ostane dnevnik enoten, z operaterji v polju operaterjev.

**Operaterji.** V **Impostazioni › Operatori, ognuno col suo nominativo…** (Nastavitve › Operaterji, vsak s svojim klicnim znakom…) pritisnite **Aggiungi un operatore** (Dodaj operaterja) in vpišite klicni znak, lokator, vate, ime, e-pošto, PClub (koda sekcije ARI, 3 znaki) in po potrebi podkategorijo. Prazen lokator in prazni vati so enaki kot pri imetniku dnevnika. Na vrhu so pravila, ki jih je treba poznati pred začetkom. Če popravite klicni znak, tudi imetnikov, se spremeni v že narejenih zvezah in v zvezah za dokončanje, tukaj in na drugih povezanih delovnih mestih; kdor tam dela s tem klicnim znakom, dobi pravega. Nov dnevnik začne imetnik.

**Menjava operaterja.** Kliknite klicni znak ob **Operatore:** (Operater:) pod polji in izberite, kdo zdaj dela; ali vpišite **OPON** in Enter. Odtlej so klicni znak, lokator in moč njegovi v sporočilih, v zvezah in v rezultatu. V dnevniku stolpec **Operatore** (Operater) pove, čigava je vsaka zveza. Ko dnevnik znova odprete, se nadaljuje s tistim, ki je delal.

**Več računalnikov v omrežju.** Vsaka zveza ostane od tistega, ki jo je naredil. Toda **podatki operaterjev se ne prenašajo po omrežju**: klicni znak, lokator in ostalo je treba vpisati na vsakem računalniku. Prenese se samo popravek klicnega znaka, in to računalnikom, ki so v tistem trenutku povezani: na računalniku, ki ni bil povezan, ga popravite tudi tam. Če pride zveza operaterja, ki ga tam ni, se v vrstici **Operatore** (Operater) prikaže **⚠ NOMINATIVO: da completare** (KLICNI ZNAK: za dopolnitev): kliknite, preverite klicni znak in lokator, nato **OK**. Njegove zveze ne štejejo za druge; dokler je lokator prazen, se kilometri računajo od imetnikovega. Če je namesto klicnega znaka «?», vpišite, kdo je naredil te zveze.

**Kopiranje iz prejšnjega dnevnika.** Pripravi seznam, **ne vpisuje zvez**: pravilnik zahteva, da vsak operater svojo zvezo res naredi.

- Seznam prikazuje postaje, ki jih je na tem pasu in v tem krogu naredil prejšnji operater ali drug, ki ga izberete.
- Klik na postajo ali **Alt+D** za prvo vstavi v polja klicni znak in lokator, ki ju je treba potrditi. Frekvenca se ne spremeni in ne odda se nič.
- Pokličite postajo in naredite zvezo: v dnevnik gre z Enter, s svojim raportom in svojo uro. Nato postaja izgine s seznama.

**En EDI na operaterja in na pas.** **File › Prepara i log EDI per l'invio…** (Datoteka › Pripravi dnevnike EDI za pošiljanje…) jih zapiše vse skupaj; z **File di:** (Datoteke od:) izberete, čigavo preverjanje si ogledate. Vsak pošlje svoje. Podkategorija (NEWBIE, PORTATILE) gre v opombe datoteke. Če uvozite datoteko EDI, Cabrillo ali ADIF operaterja, ki ga v dnevniku ni, se ta s svojimi zvezami pridruži skupini; povzetek pred uvozom to pove. Nato preverite njegove podatke med operaterji.

**Kaj gre ven in s katerim klicnim znakom.** Zveza gre ven samo s klicnim znakom tistega, ki jo je naredil. Kjer storitev vodi en sam klicni znak, druge zveze ostanejo zunaj in opozorilo pove, koliko jih je.

| Izhod | Zveze, ki gredo ven | Klicni znak |
|---|---|---|
| LoTW in QRZ iz okna za pošiljanje | zveze tistega, ki zdaj dela; za druge zamenjajte operaterja in ponovite | kdor dela, s svojo Station Location in svojim ključem QRZ |
| QRZ med delom | imetnikove | imetnik |
| Club Log | zveze enega samega operaterja | tisti, ki je vpisan v **Nominativo del log** (Klicni znak dnevnika); če je prazno, imetnik |
| QLog, ADIF, CSV, nalepke QSL | vse | vsak svojega |
| Poti pošiljanja UDP | vse; če ima pot **nominativo di stazione** (klicni znak postaje), samo njegove | vsak svojega |
| Cabrillo in povzetek | zveze tistega, ki zdaj dela | kdor dela |
| EDI | vse, ena datoteka na operaterja in na pas | vsak svojega |
| Sprotni rezultat | rezultat tistega, ki zdaj dela | kdor dela |
| Kopija v dnevnik postaje | zveze klicnega znaka tega dnevnika | tisti iz dnevnika postaje |

> ℹ Opomba: Opozorilo se prikaže, če ima vaš klicni znak /QRP, /P ali /M ali če ste v skupini v CW ali v digitalnem načinu: pravilnik to prepoveduje, program ne blokira. Nikoli dva operaterja v oddajanju hkrati. Vrstica **Operatore** (Operater) se izklopi z **Operatori in gruppo** (Operaterji v skupini; poglavje 15).

## 13. Omrežje: Club Log, QRZ, QLog, sprotni rezultat, WSJT-X

Vse v **Impostazioni › Rete…** (Nastavitve › Omrežje…); ob OK se povezave znova vzpostavijo.

### Drugi programi (UDP)

**Messaggi UDP come N1MM** (Sporočila UDP kot N1MM) (na 127.0.0.1:12060): RadioInfo in spoti, za programe, kot so HamContestMap, rotatorji, statistike in **omrežni dekoderji pasov**. Zveze odhajajo po poteh pošiljanja. Več ciljev se loči s presledkom, npr. `127.0.0.1:12060 192.168.1.255:12060` (drugi je broadcast domačega omrežja).

**RadioInfo** se pošlje **takoj** ob vsaki menjavi pasu, načina dela, oddajanja (začetek in konec TX), splita ali frekvence TX, Run/S&P in ko se frekvenca premakne za več kot prag **RadioInfo subito oltre (Hz)** (RadioInfo takoj nad (Hz)) (privzeto 1000 Hz; majhni premiki se seštevajo). Goste spremembe, kot hitro vrtenje VFO, se združijo: največ 5 paketov na sekundo in vedno odide zadnje stanje. Brez sprememb se vseeno pošlje vsakih 10 sekund, kot pri N1MM. Paket ima polja po dokumentaciji N1MM: `Freq` in `TXFreq` v **desetinah Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` in `FocusRadioNr` (zdaj 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (dežurni operater), `FunctionKeyCaption` (nazadnje uporabljena tipka F), `RadioName` in `IsConnected` (radio, povezan prek CAT).

**Omrežni dekoderji pasov.** Dekoderji pasov, ki berejo RadioInfo iz N1MM, kot sta **StationLink 8** in **GhostBD** od HRS (Ham Radio Server), preklapljajo antene in filtre glede na `Freq` in `RadioNr`: cilju dodajte naslov dekoderja pasov (ali broadcast omrežja) z vrati, na katerih posluša, običajno 12060. V StationLinku je merilo «Hz per unit = 10». S takojšnjim pošiljanjem dekoder preklopi trenutek po menjavi pasu, ne šele čez 10 sekund.

**Vie d'invio dei QSO** (Poti pošiljanja zvez): vsaka zapisana zveza odide po vseh vklopljenih poteh, kolikor jih želite, vsaka s svojim formatom, naslovom in vrati (več ciljev ločenih z «;»):

| Format | Za | Opombe |
|---|---|---|
| N1MM (XML) | HamConnect od HamAward (127.0.0.1:12060), N1MM in programi, ki ga berejo | tudi popravki in brisanja zvez |
| WSJT-X ADIF | postajni dnevniki, ki sprejemajo zveze iz WSJT-X (npr. Log4OM na 2237), druge instance dnevnika | kot sporočilo «Logged ADIF» iz WSJT-X |
| ADIF | dnevniki, ki sprejmejo zvezo v ADIF prek UDP | čisto besedilo ADIF |

**nominativo di stazione** (klicni znak postaje) določene poti na tej poti nadomesti vašega: rabi za Award na HamAward, ki zahteva klicni znak posebne postaje. V skupini v IAC pa pot pošilja samo zveze tega klicnega znaka (poglavje 12). Privzeto sta dve poti: HamConnect/N1MM in postajni dnevnik na 2237 (izklopljena).

> ⚠ Pozor: Ne pošiljajte poti na ista vrata, na katerih YA-CONTEST sprejema iz WSJT-X: dva programa na istem računalniku ne moreta poslušati istih vrat (razen multicasta). Zveze YA-CONTEST, ki se vrnejo, se vseeno prezrejo.

**WSJT-X / JTDX / MSHV / NBMODES** (privzeto izklopljeno, vrata 2237): dekodiranja se prikažejo v Testo ricevuto (Prejeto besedilo), zveze, zapisane v WSJT-X, same pridejo v dnevnik («Registrato da …», «Zapisano iz …»), z dekodiranim lokatorjem, če ga izmenjava ne vsebuje; ista zveza, prejeta dvakrat, se zavrže. Način dela sledi WSJT-X samo, če je radio v DATA ali če ni CAT; v CW, SSB in FM ostane način radia. V tekmovanjih brez fonije mu sledi tudi v SSB. Brez CAT pas pove WSJT-X: 28,074 MHz je 10 metrov ali 144 MHz, če je v **Tabella per banda…** (Tabela po pasovih…) ta transverter in je tekmovanje samo VHF. Če tekmovanje tega načina dela ne dovoljuje, zveza ne gre v dnevnik: ostane v dnevniku WSJT-X in sporočilo to pove. Če vrata že uporablja drug program (JTAlert, GridTracker, drug dnevnik), uporabite **Indirizzo multicast** (Naslov multicast) 224.0.0.1, enak v WSJT-X (Settings › Reporting › UDP Server): tako sprejemajo vsi. Štejejo samo programi, ki tečejo na tem računalniku; če je vaš WSJT-X na drugem računalniku, vklopite **Da un altro PC** (Z drugega PC).

### Sprotni rezultat

Sprotni rezultat objavlja vaš prijavljeni rezultat na lestvicah v realnem času, medtem ko tekmovanje poteka. **Privzeto je izklopljen**: YA-CONTEST ne pošlje ničesar, dokler ga ne vklopite.

**Kako ga vklopite.** Na dva načina, po izbiri:

- samo za eno tekmovanje: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Nastavitve › Podatki in kategorija tega tekmovanja… › Pošiljaj rezultat), ali **Impostazioni › Rete… › Questo contest** (Nastavitve › Omrežje… › To tekmovanje);
- za vsa tekmovanja: **Impostazioni › Rete… › Tutti i contest** (Nastavitve › Omrežje… › Vsa tekmovanja).

Nova tekmovanja se vedno začnejo izklopljena, razen če ste izbrali **Tutti i contest** (Vsa tekmovanja).

**Kaj se pošilja in komu.** Vsakih **n minut** (privzeto 5, od 2 do 60) odide sporočilo XML `<dynamicresults>`, v enakem formatu kot pri N1MM, Win-Test, DXLog in QARTest. Vsebuje:

- klicni znak, operaterje (samo klicne znake) in klub;
- kategorijo tekmovanja: operater, pomoč (ASSISTED ali NON-ASSISTED), pasovi, moč, način dela, oddajniki, postaja, čas in overlay;
- cono CQ in ITU, sekcijo ali provinco, predpono DXCC in lokator;
- za vsak pas zveze, točke in množitelje; nato vsote in rezultat.

Dnevnik se ne pošilja: nobenih klicnih znakov korespondentov, nobenega e-naslova, nobenega naslova. Izberite strežnike:

| Strežnik | Kako se pošilja | Račun |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST na `https://contestonlinescore.com/post/`, XML v UTF-8, preverjanje HTTP Basic | Brezplačen profil na contestonlinescore.com/profile: **Nominativo COSB** (klicni znak COSB) in **Password COSB** (geslo COSB). Glavni klicni znak preveri tudi ostale klicne znake profila. |
| **contestscope.com** (ContestScope) | Brez ločenega pošiljanja: ContestScope prikazuje rezultate, ki so prispeli v COSB | Kljukica vklopi COSB. Račun ContestScope je potreben samo za osebne poglede (MY RACE, Cockpit). |
| **contest.run** (Live Score od R4WW) | POST na `http://contest.run`, enak XML | Neobvezno. Brez **utente** (uporabnik) in **password** (geslo) je pošiljanje anonimno in med tekmovanjem je klicni znak delno skrit. Z registriranim uporabnikom (brezplačno, mora se ujemati s klicnim znakom v tekmovanju) je rezultat zaščiten. Dokumentirani naslov ni šifriran. |
| **Altri server** (Drugi strežniki) | En na vrstico, enak XML (npr. `https://hamscore.com/postxml/`), s skupnim **Utente** (Uporabnik) in **Password** (Geslo) | Odvisno od strežnika. |

Nekatera tekmovanja imajo na različnih strežnikih različna imena in YA-CONTEST jih sam prilagodi. Na primer Contest delle Sezioni ARI postane ARI-SEZIONI. IARU R1 VHF postane VHF-REG-1 na COSB in REG1-50, REG1-145 ali REG1-432-UP na contest.run, glede na pas kategorije.

**Napake in ponovni poskusi.** Vrstica pokaže opozorilo samo, ko se izid spremeni. Opozorila so v italijanščini: klicni znak ali geslo nista sprejeta, tekmovanje zaprto ali neprepoznano, kategorija zavrnjena, strežnik nedosegljiv. Brez omrežja ali ko strežnik začasno ne deluje, se pošiljanje ponovi po 1, 2, 4… minutah, nikoli pogosteje od izbranega intervala. Napake, ki se ne odpravijo same, kot napačno geslo ali zaprto tekmovanje, se ponovijo šele ob naslednjem intervalu. Šteje samo zadnji rezultat: neposlani vmesni se zavržejo. **Ultimo invio** (Zadnje pošiljanje) pokaže izid in **Invia ora** (Pošlji zdaj) pošlje takoj, z že shranjenimi nastavitvami.

**Kdaj se pošilja.** Rezultat se pošilja sam med tekmovanjem in do 6 ur po koncu. Če dnevnik pozneje znova odprete, da bi ga popravili, se ne pošlje nič več; **Invia ora** (Pošlji zdaj) ga vseeno pošlje, enkrat. Če program ne pozna datumov tekmovanja, se pošilja vedno.

> ℹ Opomba: V primerjavi s prejšnjimi različicami je pošiljanje prešlo na format, ki ga dokumentira contestonlinescore.com: surov XML s klicnim znakom in geslom. Prej se je pošiljalo polje obrazca brez preverjanja. Če ste imeli vklopljeno **Invia il punteggio** (pošiljaj rezultat), izbira ostane in velja za vsa tekmovanja. Ob prvem zagonu vas opozorilo spomni, da vnesete klicni znak in geslo COSB. Če ga niste imeli vklopljenega, ostane izklopljeno.

> ⚠ Pozor: Nekateri pravilniki omejujejo, kaj sme postaja NON-ASSISTED gledati med tekmovanjem. ContestScope na primer skrije podrobnosti o pasovih glede na prijavljeno kategorijo. Preverite pravilnik tekmovanja.

### Varnostna kopija

**Cartella di copia (anche cloud)** (Mapa za kopijo, tudi v oblaku): na primer mapa OneDrive ali Dropbox ali ključek USB. Vpišite jo ali izberite s **Sfoglia…** (Prebrskaj…). Dnevnik se kopira vsakih 10 zvez in vsakih 10 minut v novo datoteko, `… .copia-data-ora.yalog`; ohrani se zadnjih 5 kopij vsakega dnevnika.

Če mape ni, jo ob odprtju novega tekmovanja predlaga rumen trak zgoraj: **Scegli la cartella…** (Izberi mapo…), **Non chiedermelo più** (Ne sprašuj me več) ali **Chiudi** (Zapri) (polje **Senza cartella** (Brez mape)). Če kopiranje preneha uspevati, na primer ker se je ključek USB odklopil, trak to pove z razlogom, dokler se spet ne začne; odprti dnevnik ostane nedotaknjen.

### Club Log

Z **Invia i QSO a Club Log** (Pošiljaj zveze v Club Log) gre vsaka pravkar zapisana zveza na clublog.org v tekmovanju **DXpedition**; z **Anche nei contest** (Tudi v tekmovanjih) v vseh tekmovanjih. Brez omrežja ostanejo zveze v čakalni vrsti in odidejo, ko se omrežje vrne. Če Club Log zvezo zavrne, spodnja vrstica pove, katero in zakaj, druge pa se pošiljajo naprej. Potrebni so **E-mail** (e-pošta), **Password** (Geslo; bolje «Application Password» Club Loga), **Nominativo del log** (Klicni znak dnevnika; prazno = klicni znak odprtega tekmovanja) in **Chiave API** (Ključ API), ki ga Club Log izda na zahtevo svoje podpore.

**File › Invia tutto il log a Club Log** (Datoteka › Pošlji ves dnevnik v Club Log) pošlje ves dnevnik v eni datoteki: za prvo pošiljanje ali po dolgem izpadu omrežja. V skupini v IAC gredo samo zveze enega klicnega znaka (poglavje 12).

### QRZ.com

**Cerca i nominativi su QRZ** (Iskanje klicnih znakov na QRZ): po kratkem premoru v tipkanju se pod poljem prikažejo ime, kraj, lokator, QSL manager in LoTW. Popolni podatki z naročnino XML na QRZ; brez nje samo del. **Invia i QSO al logbook QRZ** (Pošiljaj zveze v logbook QRZ; DXpedition, ali tudi v tekmovanjih) s **Chiave API del logbook** (Ključ API logbooka), ki ga skopirate iz nastavitev logbooka na qrz.com. V skupini v IAC se same pošiljajo samo imetnikove zveze (poglavje 12).

> ℹ Opomba: V tekmovanjih, ki prepovedujejo baze klicnih znakov (WRTC), check partial uporablja samo že narejene klicne znake, N+1 in QRZ sta izklopljena.

**LoTW in QRZ po koncu tekmovanja.** **File › Invia i QSO a LoTW e QRZ…** (Datoteka › Pošlji zveze v LoTW in QRZ…) na obe platformi pošlje zveze odprtega dnevnika, ki jih še niste poslali. Velja za vsako tekmovanje in za dnevnik postaje. Označite, kam želite poslati, in pritisnite **Invia** (Pošlji); pod vsako postavko se prikaže izid, v dnevniku pa ostane zabeleženo, kaj je že poslano. V skupini v IAC gredo samo zveze trenutnega operaterja (poglavje 12).

- **LoTW** deluje prek programa **TQSL** organizacije ARRL, ki mora biti nameščen z vašim certifikatom. Izberite **Station Location** (pripadati mora klicnemu znaku, uporabljenemu v dnevniku). Geslo certifikata, če obstaja, zahteva TQSL.
- **QRZ.com** zahteva **Chiave API del logbook** (Ključ API logbooka), ki je v nastavitvah logbooka na qrz.com. Zveze se pošiljajo ena za drugo, približno dve na sekundo: 1000 zvez traja kakih deset minut. **Ferma** (Ustavi) prekine; naslednjič se nadaljuje tam, kjer ste končali.

Podvojene zveze in zveze z oznako «Non contare» (Ne štej) se ne pošljejo. Zveza, popravljena po pošiljanju, je spet med tistimi, ki jih je treba poslati. **Invia di nuovo anche i QSO già inviati** (Znova pošlji tudi že poslane zveze) začne od začetka: QRZ in LoTW prepoznata dvojnike.

### QLog

[QLog](https://github.com/foldynl/QLog) je postajni dnevnik avtorja OK1MLG. Z **Invia i QSO a QLog** (Pošiljaj zveze v QLog) (Impostazioni › Rete › QLog (Nastavitve › Omrežje › QLog)) gre vsaka zapisana zveza tudi v dnevnik QLog, v vseh tekmovanjih (podvojene ne). **File › Invia tutto il log a QLog** (Datoteka › Pošlji ves dnevnik v QLog) pošlje celoten dnevnik in preskoči zveze, ki jih QLog že ima (enak klicni znak, pas, način dela in minuta): to lahko ponovite brez nastanka dvojnikov. Sta dve **Metodi** (Metodi):

- **Database (qlog.db)** (Podatkovna baza): YA-CONTEST piše neposredno v datoteko QLog. **File qlog.db** (Datoteka qlog.db) prazno = privzeta: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Prebrskaj…) za drugo datoteko. Pred pisanjem YA-CONTEST preveri različico sheme dnevnika (preizkušeno do 45) in potrebne stolpce: če jih ne prepozna, ne piše in to sporoči. Z vklopljeno **Copia di sicurezza** (Varnostna kopija) pred prvim pisanjem v vsaki seji skopira qlog.db poleg izvirnika (`qlog.db.yacontest-data-ora.bak`, hrani se zadnjih 5). **Prova** (Preizkus) odpre datoteko samo za branje in pokaže njeno shemo.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST pošlje vsako zvezo tako kot WSJT-X na **Indirizzo UDP di QLog** (Naslov UDP QLog) (privzeto 127.0.0.1:2237; v QLog: Nastavitve › WSJT-X). To je najvarnejša metoda, ko je QLog odprt: QLog sam zapiše zvezo, s svojim profilom postaje. Če tudi YA-CONTEST sprejema iz WSJT-X na 2237, spremenite ena od obeh vrat.

Kaj se prenese: klicni znak, datum in čas, frekvenca, pas, način dela in podnačin, raporti, poslana in prejeta izmenjava (STX/SRX in STX_STRING/SRX_STRING), lokator in razdalja, če sta, CONTEST_ID (ime tekmovanja v Cabrillu), operater, klicni znak in lokator postaje, država DXCC, kontinent, coni CQ in ITU (iz cty.dat), moč, komentar. Polja ADIF brez stolpca v QLog (kot celotna izmenjava YA-CONTEST) gredo v polje «fields» v QLog in se znova pojavijo v njegovih izvozih ADIF.

> ⚠ Pozor: Z metodo Podatkovna baza in odprtim QLog so zveze takoj v datoteki, toda tabela dnevnika v QLog se sama ne osveži: QLog znova prebere tabelo, ko spremenite filter ali iščete, ko zapišete zvezo v QLog ali ob ponovnem zagonu. YA-CONTEST piše samo nove vrstice in se nikoli ne dotakne vrstic QLog: **popravki in brisanja v YA-CONTEST ne pridejo v QLog** (z nobeno od obeh metod); treba jih je ponoviti v QLog.

## 14. Izvozi in pošiljanje dnevnika

Meni **File › Esporta** (Datoteka › Izvoz):

| Postavka | Datoteka |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = dan prve zveze), Cabrillo 3 z glavo in kategorijo tekmovanja, prijavljenim rezultatom in QTC. Odpre se isto okno kot pri **Prepara il Cabrillo per l'invio** (Pripravi Cabrillo za pošiljanje) |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | ena datoteka na pas (REG1TEST), nikoli različni pasovi v isti datoteki: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, v mapi, ki jo izberete; če pravilnik zahteva svoje ime, se uporabi tisto (Romagna: `NOMINATIVO_432F.edi`); način dela vsake zveze v SSB/CW se izpelje iz obeh raportov (2 števki = fonija, 3 števke = CW): 1 SSB, 2 CW, 3 oddano SSB in prejeto CW, 4 oddano CW in prejeto SSB. Pri mešani zvezi zadošča popraviti prejeti raport. Raporti, ki se končajo s s, a ali m (59s, 55a), ostanejo, kot ste jih vpisali, in ne spremenijo načina dela |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (nalepke QSL, CSV za tiskanje) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (povzetek rezultata) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: zveze, točke in množitelji po pasovih, podvojene, QTC, ODX, rezultat |

Posebnosti Cabrilla po pravilnikih:

- LOCATION: zvezna država ali sekcija za ZDA in Kanado, «DX» za ostale; za ARI Sezioni in 40/80 koda ASC (ali NM);
- RST v izmenjavi samo, če ga tekmovanje predvideva;
- prejeta zaporedna številka trimestna («7» → «007»);
- reference IOTA v obliki s pomišljajem (EU-031) v tekmovanjih s poljem IOTA;
- stolpec oddajnika za WRTC, za multi-two in za multi-single, ki dovoljujejo postajo za množitelje (mult);
- CQ WW RTTY: «DX» za postaje zunaj ZDA in Kanade; IOTA: CATEGORY-DXPEDITION.

**Uvoz.** **File › Importa › Log Cabrillo, ADIF o EDI…** (Datoteka › Uvoz › Dnevnik Cabrillo, ADIF ali EDI…) najprej prikaže povzetek vseh izbranih datotek: klicni znak, datumi, nove zveze in zveze, ki so že v dnevniku, ter opozorila (drugo tekmovanje, drug klicni znak, zunaj časa tekmovanja). Z **Importa** (Uvozi) program ob izvirniku naredi kopijo dnevnika in doda zveze, pri tem pa preskoči že obstoječe (enak klicni znak, pas, način dela in minuta; če sta v datoteki v isti minuti dve, v dnevniku pa samo ena, se druga vpiše). Pri tekmovanjih WAE se iz dnevnika Cabrillo (tudi iz tistega iz N1MM) uvozijo tudi **QTC**, sprejeti in poslani, brez ponavljanja tistih, ki so že v dnevniku. **File › Importa › Definizione di contest N1MM (.udc)…** (Datoteka › Uvoz › Definicija tekmovanja N1MM (.udc)…) doda tekmovanje (shranjeno v `contest` v profilu): preverite točke in množitelje, UDC jih ne opisuje vseh. **Modifica › Annulla ultima modifica al log** (Uredi › Razveljavi zadnjo spremembo dnevnika) odstrani vse skupaj, vključno s QTC, tudi na drugih delovnih mestih.

**Uvoz datoteke EDI.** V povzetku je zveza že v dnevniku, če ima isto postajo in pas znotraj 10 minut (kjer pri dvojnikih šteje način dela, sta CW in fonija dve zvezi). Vrstice `ERROR` ostanejo zunaj.

Dnevnik organizatorju pošljete prek njegove spletne strani ali po e-pošti, z izvoženo datoteko Cabrillo (ali EDI).

### Priprava Cabrilla za pošiljanje

**File › Prepara il Cabrillo per l'invio…** (Datoteka › Pripravi Cabrillo za pošiljanje…) znova preveri dnevnik in pripravi datoteko, vse v enem oknu:

- izbrana **kategorija** in druge možne, z zvezami, točkami, množitelji in rezultatom vsake ter s številom zvez, ki bi ostale zunaj; **Passa a questa** (Preklopi na to) jo spremeni;
- **prijavljeni rezultat**: rezultat vaše kategorije, ne celotnega dnevnika (če ste na primer v 20 m, šteje 20 m);
- **kam se pošlje** in rok, izračunan iz pravilnika: preverite ga na spletni strani tekmovanja;
- **opozorila**: manjkajoči podatki (ime, e-pošta, operaterji), nepopolne izmenjave, cone 00, zveze zunaj časa, nepredvideni pasovi ali načini dela in vse, kar najde preverjanje pravilnika. Dvoklik na vrstico: popravite zvezo.

**Salva il Cabrillo…** (Shrani Cabrillo…) zapiše datoteko; shranite jo lahko, tudi če ostanejo opozorila. **Ricontrolla** (Preveri znova) ponovi izračun. **Log inviato** (Dnevnik poslan) v dnevniku označi, da ste ga poslali, in se odstrani z vnovičnim pritiskom; je tudi v oknu dnevnikov EDI.

**File › Quale categoria?…** (Datoteka › Katera kategorija?…) prikaže samo primerjavo med kategorijami, tudi med tekmovanjem. Preverjanje se izklopi tam ali v **Dati e categoria** (Podatki in kategorija): tedaj je prijavljeni rezultat rezultat celotnega dnevnika.

**Dnevniki, ki jih je še treba poslati.** Ob zagonu okno spomni na končane tekmovalne dnevnike, ki še niso označeni kot poslani, z rokom in preostalim časom (do 7 dni po njem): **Apri il log** (Odpri dnevnik), **Log inviato** (Dnevnik poslan) ali **Ricordamelo la prossima volta** (Opomni me naslednjič). Izklopi se v istem oknu ali v **Dati e categoria** (Podatki in kategorija).

### Priprava dnevnikov EDI za pošiljanje

**File › Prepara i log EDI per l'invio…** (Datoteka › Pripravi dnevnike EDI za pošiljanje…) takoj zapiše po eno datoteko EDI za vsak delani pas v `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (v prenosni različici v `profilo/EDI`; s **Cambia cartella…** (Spremeni mapo…) izberete drugo), poleg tega poročilo `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, in jih preveri tako, kot to delajo roboti za vrednotenje (robot IARU/ARI, VHFcc, poročila UBN). Zgoraj povzetek po pasovih: zveze, podvojene, točke, rezultat, ODX, sekcija in kategorija. Spodaj opozorila, pas za pasom in najprej napake: manjkajoči, neveljavni ali 4-mestni lokatorji; lokator, drugačen od tistega v bazah podatkov (call history, MasterVHF, CALL3, vhf.csv: prikazana sta oba) ali od tistega, ki ga je ista postaja dala na drugem pasu; lokator enak vašemu; frekvenca zunaj pasu datoteke; neoznačene podvojene zveze; zveze zunaj datumov ali daljše od trajanja tekmovanja; RST in zaporedne številke manjkajoče, neštevilske, ponovljene ali z vrzelmi; koda načina dela, ki se ne ujema z RST; neveljavni klicni znaki; nepopolna glava (PCall, PWWLo, PSect, PBand, RName, e-pošta v RHBBS, operaterji pri več operaterjih, TName); preračunane točke, vsote in ODX; nenavadne razdalje na mikrovalovih. V Evropi se lokator med tekmovanjem ne spreminja: zveza, poslana z drugim lokatorjem, ali datoteke različnih pasov z različnim PWWLo so napake. Klik na opozorilo izbere zvezo v dnevniku (dvoklik na dnevnik za popravek); nato **Ricontrolla e riscrivi** (Ponovno preveri in prepiši). Če sekcija pravilnika ni izbrana, okno to sporoči in **Dati e categoria…** (Podatki in kategorija…) jo omogoči izbrati. **Apri cartella** (Odpri mapo) pokaže datoteke, pripravljene za nalaganje na spletno stran tekmovanja. Če ste datoteko EDI ročno spremenili, je program ne prepiše sam: ponudi **Tieni il mio** (Obdrži mojo) ali **Riscrivi** (Prepiši). Obdržana datoteka ostane, kakršna je, tudi če pozneje popravite dnevnik; **Ricontrolla e riscrivi** (Ponovno preveri in prepiši) vpraša znova.

**Kam se pošlje.** Zgoraj so naslov, na katerega se pošljejo dnevniki, rok in opombe iz pravilnika, z **Apri** (Odpri) za dostop do spletne strani ali pošte. Program sam ne pošlje ničesar. Če imajo pasovi različne roke, stolpec **Entro il** (Rok do) ob vsakem pasu navaja njegov datum; zgoraj in v opomniku ob zagonu je najbližji. V skupini v IAC je ena datoteka za vsakega operaterja in za vsak pas (poglavje 12).

**Sekcija in podatki postaje.** Sekcija se v tabeli izbere za vsak pas posebej. **Stazione per banda…** (Postaja po pasovih…) hrani moč, anteno, višino in radio za vsak pas in velja za vsa tekmovanja; prazno polje prevzame enotni podatek postaje. Če operaterji, zapisani v datoteki, niso tisti, ki so naredili zveze, to pove vrstica, **Usa chi ha fatto i QSO** (Uporabi tiste, ki so delali zveze) pa jih uredi; **Elenco della stazione** (Seznam postaje) vrne prejšnjega. Izbire po posameznih pasovih veljajo samo za ta dnevnik; če sekcijo ali operaterje spremenite v **Dati e categoria** (Podatki in kategorija), veljajo novi na vseh pasovih.

**Zveze za 0 točk.** Zveze «Non contare» (Ne štej) se zapišejo kot vrstica `ERROR`. Tiste, ki so narejene po koncu, čez 6 ur kategorije, brez lokatorja ali s 4-mestnim lokatorjem, kjer jih je potrebnih 6, ostanejo v datoteki z 0 točkami, zunaj vsot.

Preverjanje opozori tudi na: še nikoli viden klicni znak, skoraj enak znanemu iz istega lokatorja, lokator, drugačen od običajnega za postajo, klicne znake z več kot 14 znaki, vrstice z več kot 75 znaki, naglašene črke, ponovljene ali premešane postavke v glavi.

### Statistika in preverjanje dnevnikov

**Datoteka › Statistika in preverjanje dnevnikov…** ustvari spletne strani za objavo: rezultat, zveze na uro in po pasovih, celine, množitelje, države in zemljevid s povečavo z državami DXCC, call area, kvadrati in skupinami IOTA. V tekmovanjih z lokatorjem so tudi razdalje in najdaljše zveze. Strani se odprejo tudi brez interneta in jih lahko nespremenjene prekopirate na poljuben spletni prostor.

**Odprto tekmovanje**: stran vašega dnevnika.

**Mapa z dnevniki**: dnevniki Cabrillo, EDI ali `.yalog` več postaj, na primer tisti, ki jih prejme organizator tekmovanja. Program prepozna tekmovanje, ponovno izračuna rezultate in vsako zvezo poišče v dnevniku korespondenta. Možni izidi:

| Izid | Pomen |
|---|---|
| potrjeno | dnevnika se ujemata |
| ni mogoče preveriti | druga postaja dnevnika ni poslala: zveza velja |
| napačen klicni znak | zveza je v dnevniku postaje s skoraj enakim klicnim znakom: razveljavljena |
| napačna izmenjava | zapisana izmenjava ni tista, ki je bila oddana: razveljavljena |
| ni v drugem dnevniku | druga postaja je dnevnik poslala, a zveze ni v njem: razveljavljena |
| drug pas | postaji sta jo zapisali na različnih pasovih: razveljavljena |
| drug čas | časa se preveč razlikujeta: zveza velja, z opozorilom |
| ni dovoljeno | zunaj časa, nepredviden pas ali po pravilniku nedovoljeno: razveljavljena |

Dovoljena razlika v času in kazen se izbereta v oknu. RST se ne primerja. Vrstice QTC pri WAE se navzkrižno ne preverjajo. Razvrstitev je izračun programa, ne uradni rezultat tekmovanja.

**Primerjava 2–4 dnevnikov istega tekmovanja**: stran z rezultatom in QSO po urah, QSO in množitelji po pasovih, premori in postajami, ki jih je delal le eden od njih. Za vsako postajo našteje zamujene množitelje, z uro in klicnim znakom tistega, ki jih je naredil. Uporabni so tudi vaši dnevniki iz različnih let. Stran vsebuje zveze iz vseh primerjanih dnevnikov: objavite jo le s soglasjem njihovih avtorjev.

Pod zemljevidom vsake postaje **Predvajaj tekmovanje** prikaže zveze v vrstnem redu, kot so nastajale; z drsnikom skočite na točno uro.

V tekmovanjih CW preverjanje našteje tudi najpogosteje napačno sprejete znake, na primer 5 zapisan kot H: vsak dobi svoje v zasebnem poročilu, skupni pa so na začetni strani.

Rezultat gre v `Documenti/YA-CONTEST/statistiche`: mapa `sito` je za objavo; mapa `rapporti-privati` ima za vsako postajo datoteko z njenimi napakami in se **ne sme objaviti**: vsakemu se pošlje njegova. Na straneh ni imen, e-pošte, naslovov ne natančnih lokatorjev postaje, samo kvadrat (JN70).

Skupine IOTA se pojavijo na zemljevidu, če ste prenesli seznam (**Nastavitve › Podatkovne zbirke**): polne so narejene na izbranem pasu, samo z obrisom pa narejene na drugih pasovih. Na strani pridejo samo narejene skupine, ne celoten seznam.

Enako brez oken, iz ukazne vrstice:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

Prvi ukaz potrebuje samo `--statistiche`, drugi dva dnevnika; ostalo lahko izpustite.

## 15. Nastavitve, okno za oknom

### Pasovi tega delovnega mesta

Okno se na vsakem računalniku prvič odpre samo, nikoli med tekmovanjem, znova pa ga odprete v **Impostazioni › Bande di questa postazione…** (Nastavitve › Pasovi tega delovnega mesta…) (tudi v meniju **Aiuto** (Pomoč)). Označite pasove, ki jih lahko uporabljate od tukaj: drugi izginejo z gumbov, iz opozoril o spotih in iz tabel, vendar se ne blokirajo.

- Če gre radio na pas, ki ni izbran, mu program sledi, vpisuje in to enkrat pove, z **Aggiungila** (Dodaj ga) ali **Nascondi** (Skrij).
- Zveze, ki so že v dnevniku, so vedno vidne in vedno štejejo.
- Če okno zaprete brez odgovora, ostanejo vsi pasovi.
- Če želite vedno videti vse, izklopite **Impostazioni › Nascondi le bande che questa postazione non usa** (Nastavitve › Skrij pasove, ki jih to delovno mesto ne uporablja).

### Vodeno preverjanje

Pri novi namestitvi se ob prvem zagonu odpre samo; kdor posodobi, pa samo enkrat vidi kratek vodnik, ki vsebuje le **nove možnosti**. Med tekmovanjem se ne odpre. Kadar koli ga znova odprete v **Aiuto › Verifica guidata delle impostazioni…** (Pomoč › Vodeno preverjanje nastavitev…), kratkega pa v **Aiuto › Opzioni nuove di questa versione…** (Pomoč › Nove možnosti te različice…). Prikažejo se samo koraki, ki jih potrebujejo vaši pasovi in vaše naprave; **Mostra tutto** (Pokaži vse) prikaže vseh 16:

| Korak | Kaj preveri |
|---|---|
| Lingua (jezik) | jezik menijev in oken |
| Stazione (postaja) | klicni znak in lokator |
| Bande di questa postazione (pasovi tega delovnega mesta) | pasovi, ki jih uporabljate s tega računalnika, in ali se modul VHF odpre sam |
| Radio | povezava CAT, s preizkusom «leggi frequenza e modo» (preberi frekvenco in način dela; samo bere) |
| Trasmissione (oddajanje) | PTT, CW in RTTY, s preizkusom v etru |
| Audio (zvok) | zvočna kartica radia, z merjenjem ravni (samo poslušanje) |
| Messaggi F1–F6 (sporočila F1–F6) | prvih šest sporočil |
| Avvisi in gara (opozorila med tekmovanjem) | nedovoljen način dela ali pas, konec tekmovanja, glasovi že narejenih postaj v sivi |
| Contest VHF (tekmovanja VHF) | lokatorji, nedokončane zveze, prostor za CQ in čarovnik modula VHF |
| Cluster e rete (cluster in omrežje) | cluster, sprotni rezultat in druge storitve |
| Rotore e amplificatore (rotator in ojačevalnik) | samo če ju krmilite z računalnika: pasovi vsakega rotatorja, konec hoda, prepovedani sektorji in preizkus za 10° |
| Banche dati e ora (podatkovne zbirke in ura) | cty.dat, MASTER.SCP in ura računalnika |
| Copia di sicurezza (varnostna kopija) | mapa za kopije dnevnika |
| Aggiornamenti (posodobitve) | ali naj jih program sam išče in namesti |
| Funzioni facoltative (neobvezne funkcije) | prosto vpisovanje, preslednica, ki preskoči raporte, predvajanje zadnjih 30 sekund, skriti oddaljeni spoti: vse privzeto izklopljeno |
| Riepilogo (povzetek) | kaj je še treba preveriti |

Ob vsakem koraku je ✓ (v redu), **!** (za preverjanje) ali **–** (se ne uporablja). **Avanti** (Naprej; tudi Enter) in **Indietro** (Nazaj) premikata med koraki; **Salta questo passo** (Preskoči ta korak) gre naprej, povzetek pa vas nanj spomni; **Finisci dopo** (Dokončaj pozneje; ali Esc) zapre, ob naslednjem zagonu pa se nadaljuje od tam; **Non mostrarla più** (Ne prikazuj več) ga izklopi. Izbire so enake kot v oknih tega poglavja: vodnik odpira ista okna. Ob prvem zagonu se izklopi tudi v **Impostazioni › Verifica guidata al primo avvio** (Nastavitve › Vodeno preverjanje ob prvem zagonu). V kratkem vodniku si **Finisci dopo** korak zapomni, vendar se vodnik ne odpre več sam: najdete ga v **Aiuto** (Pomoč). Izklopi se v **Impostazioni › Opzioni nuove dopo un aggiornamento** (Nastavitve › Nove možnosti po posodobitvi).

> ⚠ Pozor: V koraku **Trasmissione** (Oddajanje) gumb TUNE res oddaja, toliko sekund, kot ste izbrali. Prej priključite umetno breme ali nastavite najmanjšo moč na prosti frekvenci pasu svoje antene. Začne se samo s klikom ali s preslednico, nikoli z Enter; Esc ga ustavi. V koraku **Rotore e amplificatore** (Rotator in ojačevalnik) gumb **Prova: gira di 10°** (Preizkus: zavrti za 10°) res premakne anteno, samo s klikom; **STOP** jo ustavi.

### Postaja (Stazione)

| Polje | Kaj naredi |
|---|---|
| Nominativo (klicni znak) | vaš klicni znak |
| Locatore (6 caratteri) (lokator, 6 znakov) | za razdalje, azimute in VHF tekmovanja |
| Zona CQ, Zona ITU (cona CQ, cona ITU) | izpeljani iz klicnega znaka (cty.dat) ob vsaki spremembi; spremenite ju samo, če delate iz druge cone |
| Sezione / stato (ARRL, RAC…) (sekcija / zvezna država) | zvezna država ali sekcija za ZDA in Kanado; vsi ostali «DX», ki se izpolni samo |
| Provincia (provinca) | kratica province (npr. NA): ARI DX, 40/80, italijanska tekmovanja |
| Codice ASC Sezione ARI (koda ASC sekcije ARI) | npr. C08: gre v polje LOCATION za ARI Sezioni in 40/80; prazno = nečlan (NM) |
| Club e numero socio (klub in članska številka) | za klubska tekmovanja (npr. INORC 123, MF 456); prazno = zaporedna številka |
| Riferimento IOTA (referenca IOTA) | samo če oddajate z otoka (npr. EU-031) |
| Potenza (W) (moč, W) | |
| Antenna (antena) | |

Ob OK se tekmovanje znova odpre in točke se preračunajo.

### Radio, keyer in zvok (Radio, keyer e audio)

**Radio (CAT con Hamlib)** (Radio, CAT s Hamlib)

| Polje | Privzeto | Kaj naredi |
|---|---|---|
| Collegamento (povezava) | nessuna radio | poglavje 10 |
| Radio | | model s seznama Hamlib |
| Porta COM del CAT (vrata COM za CAT) | | samo za vrata COM/USB |
| Indirizzo IP della radio (naslov IP radia) | | samo za omrežje LAN |
| Porta di rete (omrežna vrata) | 0 | 0 = standardna (Icom 50001, Kenwood 60000) |
| Utente della radio (uporabnik radia) | | Icom: uporabnik iz menija Omrežje na radiu; Kenwood: skrbnik ali uporabnik KNS |
| Password della radio (geslo radia) | | |
| Audio dalla rete (zvok iz omrežja) | izklopljeno | sprejem in oddaja zvoka prek LAN |
| Account Kenwood (račun Kenwood) | skrbnik | brez kljukice = registrirani uporabnik KNS (TS-990S ima samo en račun) |
| Velocità (hitrost) | 19200 | baud vrat CAT |
| Porta condivisa (ponte interno) (deljena vrata, notranji most) | vklopljeno | potrebno, ko so CAT, PTT in tipkanje na istih vratih |
| Indirizzo rigctld (naslov rigctld) | 127.0.0.1:4532 | |
| Cartella di Hamlib (mapa Hamlib) | prazno | prazno = libhamlib v mapi programa in na standardnih poteh |
| DATA significa (DATA pomeni) | glede na tekmovanje | kaj pomeni način DATA na radiu: glede na tekmovanje, RTTY ali SSB (poglavje 10) |
| Se il CAT cade (če se CAT prekine) | vklopljeno | frekvenca v rdeči, potrditev pasu ob prvi zvezi in zveze, označene za preverjanje (poglavje 10) |

**Tasto Invio** (Tipka Enter; poglavje 5)

| Polje | Privzeto | Kaj naredi |
|---|---|---|
| Con Invio (z Enter) | ESM | ESM kot N1MM ali slog CT/QARTest |
| Scrittura libera (prosto vpisovanje) | izklopljeno | vsa zveza v polju klicnega znaka, v poljubnem vrstnem redu (poglavje 5) |
| Con Spazio (s preslednico) | izklopljeno | preslednica preskoči že vpisane raporte (59, 599); Tab gre vedno skozi vsa polja |
| Run/S&P automatico (samodejni Run/S&P) | vklopljeno | F1 preklopi v RUN, ko z VFO odidete s CQ, se preklopi v S&P; samo na HF |
| Cambio di stazione in S&P (menjava postaje v S&P) | vklopljeno | pri vrtenju VFO se še neklicani klicni znak odstrani iz polja; samo na HF, nad 300 Hz v CW in RTTY ter 1 kHz v foniji |
| Paese sconosciuto (neznana država) | vklopljeno | opozori, če cty.dat klicnega znaka ne pozna |
| Con e senza /P (z /P in brez) | vklopljeno | opozori, če je postaja že v dnevniku z /P, /QRP, /M, /A ali brez njih |
| Manca un pezzo (manjka en del) | vklopljeno | z ESM v RUN v tekmovanjih z lokatorjem Enter vpraša samo za tisto, kar manjka: LOC? ali NR? |
| Doppi in RUN (dvojniki v RUN) | vklopljeno | z ESM Enter dela tudi dvojnike; izklopljeno: pošlje tipko z «QSO B4» (privzeto F7) |
| Modo o banda non ammessi (nedovoljen način ali pas) | vklopljeno | opozorilo pod polji glede na trenutni pas; zveza se vseeno vpiše |
| Fine della gara (konec tekmovanja) | vklopljeno | odštevanje v zadnjih 15 minutah; pozneje narejene zveze so vredne 0 |
| QSO a metà in VHF (nedokončane zveze na VHF) | vklopljeno | od 50 MHz navzgor jih Alt+A da na seznam «Da finire» (za dokončanje) |
| Operatori in gruppo (operaterji v skupini) | vklopljeno | v IAC vrstica «Operatore» (operater) pod polji in postaje, ki jih je treba narediti znova (poglavje 12) |
| Locatore mai sentito (lokator, ki ni bil slišan) | vklopljeno | označi zveze s predlaganim in nepotrjenim lokatorjem |
| Locatore e paese (lokator in država) | vklopljeno | opozori, če v tistem kvadratu ni znanih postaj iz te države; ne v tekmovanjih prek Lune |
| Nominativi in attesa in CW (klicni znaki na čakanju v CW) | izklopljeno | v RUN, s klicnim znakom na čakanju, Enter zaključi zvezo in pokliče naslednjega v enem samem sporočilu |
| QSO incompleto (nepopolna zveza) | opozori, da zveza ni veljavna | s Ctrl+Enter: vpraša ali pa shrani in porabi številko |

**Trasmissione** (Oddajanje)

| Polje | Privzeto | Kaj naredi |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (zakasnitev PTT → CW, ms) | 50 | 0–1000; za vsak pas se spremeni v Tabella per banda (tabela po pasovih) |
| Ritardo PTT → RTTY (ms) (zakasnitev PTT → RTTY, ms) | 150 | 0–2000 |
| Coda del PTT (ms) (zadrževanje PTT, ms) | 30 | 0–2000; za vsak pas se spremeni v Tabella per banda (tabela po pasovih) |
| Trasmissione letta dalla radio (oddajanje, prebrano iz radia) | vklopljeno | program vpraša radio, ali oddaja, tudi s PTT mikrofona ali pedalom; izklopite, če je radio po podatkih programa vedno v oddajanju |
| IC-9700: MAIN e SUB (MAIN in SUB) | vklopljeno | dnevnik, številke in rotator ostanejo na MAIN (poglavje 10); izklopljeno: sledijo sprejemniku, izbranemu na radiu |
| Tempo massimo di trasmissione (s) (največji čas oddajanja, s) | 120 | 0–3600; ustavi sporočila in PTT programa, ki so ostali v etru. 0 = brez omejitve, pod 15 velja 15 (poglavje 10) |
| Porta PTT (DTR/RTS) (vrata PTT) | prazno | poglavje 10 |
| Manipolazione CW (tipkanje CW) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (vrata CW / Winkeyer) | prazno | prazno = vrata PTT, če je PTT na DTR/RTS drugih vrat (vmesnik z dvema linijama: DTR = CW, RTS = PTT), sicer vrata CAT |
| Velocità CW (WPM) (hitrost CW) | 28 | 10–60; nato se spreminja s PgUp/PgDn |
| Peso del CW (teža CW) | 50 | 25–75 |
| Audio e PTT via TCI (zvok in PTT prek TCI) | izklopljeno | SunSDR / ExpertSDR: glasovna sporočila, AFSK in TUNE v RTTY prek TCI, vključno s PTT |
| Indirizzo TCI (host:porta) (naslov TCI) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE, sekunde) | 5 | 1–60 |
| Numeri tagliati in CW (skrajšane številke v CW) | solo 5NN | «solo 5NN» (samo 5NN), «5NN, 0 → T», «5NN, 0 → T, 9 → N» v poslani zaporedni številki (npr. 001 → TT1) |
| Trasmissione RTTY (oddajanje RTTY) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (vrata FSK) | prazno | poglavje 8 |
| Tono mark (Hz) (ton mark, Hz) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter**: Beacon (privzeto vklopljeno), gumb **Tabella per banda…** (Tabela po pasovih…; transverter, ojačevalnik, časi PTT in predojačevalnik za vsak pas), SDR na IF radia in transverter SDR: poglavje 10.

**Filtri della radio** (Filtri radia)

| Polje | Privzeto | Kaj naredi |
|---|---|---|
| Filtro per ogni modo (filter za vsak način dela) | vklopljeno | ob vsaki spremembi načina dela radio dobi filter tega načina |
| CW, stretto / largo (Hz) (CW, ozek / širok) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, ozek / širok) | 250 / 500 | 200–3000, okoli tonov |
| SSB, stretto / largo (Hz) (SSB, ozek / širok) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (Sprejem CW)

| Polje | Privzeto | Kaj naredi |
|---|---|---|
| Decodificatore CW (dekoder CW) | vklopljeno | besedilo CW iz zvočnega vhoda |
| DeepCW | vklopljeno, kjer je na voljo | sivo, če model ali ONNX Runtime manjka (paket za Windows 7) |
| Numeri abbreviati (skrajšane številke) | vklopljeno | v prejeti zaporedni številki N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (CW filter radia, Hz) | 500 | širina, ki velja, kadar radio svoje ne sporoči: dekoder išče tam in slap jo prikazuje |
| Pitch CW (Hz) (višina tona CW, Hz) | 600 | višina tona CW pri sprejemu, nastavljena na radiu |
| Nominativo dal decodificatore (klicni znak iz dekoderja) | vklopljeno | v S&P gre prepoznani klicni znak sam v prazno polje; v RUN je samo predlagan |
| Decodifica guidata da MASTER.SCP e call history (dekodiranje, vodeno z MASTER.SCP in call history) | vklopljeno | klicni znaki iz dekoderja in skimmerjev (CW in RTTY), primerjani z MASTER.SCP, call history, dnevnikom in band map; negotovi z «?», prejeto besedilo se nikoli ne prepiše |
| Skimmer audio (banda passante del ricevitore) (zvočni skimmer, prepustni pas sprejemnika) | vklopljeno | hkrati dekodira vse CW signale znotraj filtra radia in jih vstavi v band map (SKM) |
| Canali dello skimmer audio (kanali zvočnega skimmerja) | 8 | hkrati dekodirani signali (1–16) |
| SNR minimo dello skimmer audio (dB) (najmanjši SNR zvočnega skimmerja, dB) | 10 | 4–30; nižje = več šibkih signalov, a več napak |

**Audio** (Zvok): **Ingresso (dalla radio)** (Vhod, iz radia) in **Uscita (verso la radio)** (Izhod, proti radiu), privzeto privzete zvočne kartice. Nato **riduzione del rumore in SSB** (zmanjšanje šuma v SSB) (RNNoise, privzeto izklopljeno), **Uscita per l'ascolto** (Izhod za poslušanje) (slušalke ali zvočniki **računalnika**: očiščen zvok se sliši samo tam, ne iz radia; za ponovno poslušanje ga je treba izbrati), **Miscela** (Mešanica) (70 %) in **Riserva audio** (Zvočna rezerva) (30 ms), **Riascolto degli ultimi 30 secondi** (Predvajanje zadnjih 30 sekund) (privzeto izklopljeno) in **Registratore dei QSO** (Snemalnik zvez): poglavje 9.

**Schermo** (Zaslon): **Disegno software** (Programsko izrisovanje) pri črnem oknu, utripanju ali zamrznitvah s starimi grafičnimi gonilniki; velja od naslednjega zagona.

**Amplificatore** (Ojačevalnik): Modello (model), Porta COM dell'ampli (vrata COM ojačevalnika), Velocità (hitrost; 0 = standardna za model), Indirizzo IP (naslov IP; omrežni ojačevalnik; prazno = vrata COM), Porta di rete (omrežna vrata; 0 = standardna), Banda automatica (samodejni pas; privzeto vklopljeno), Pannello SPE Expert (plošča SPE Expert; privzeto vklopljena).

**SO2R (dispositivo OTRSP)** (SO2R (naprava OTRSP)): Dispositivo (naprava; privzeto nobena), Porta COM del dispositivo (vrata COM naprave), Velocità (hitrost; 9600), Cuffie (slušalke; privzeto samo radio s fokusom), Banda al dispositivo (pas napravi; izklopljeno) in gumb **Prova manuale…** (Ročni preizkus…). Podrobnosti v poglavju 10, «SO2R: naprava OTRSP».

**Antenski rotatorji**: ločeno okno (**Nastavitve › Antenski rotatorji…**) z zavihkom Možnosti (samodejno obračanje, opozorilo zunaj snopa, prepovedani sektorji v rdeči) in štirimi zavihki Rotator (poglavje 10).

### Omrežje (Rete)

| Razdelek | Polja |
|---|---|
| Cluster / RBN / skimmer | Cluster (seznam ali vaš naslov), Indirizzo tuo n. 1 e n. 2 (vaš naslov št. 1 in št. 2), Connetti all'avvio (poveži ob zagonu) |
| Band map | vrstni red, prosti prostori z barvo in razdaljami; Tieni gli spot scritti da persone (ohrani spote, ki so jih napisali ljudje; 30 minut) in Tieni gli spot automatici (ohrani samodejne spote; 30 minut), od 5 do 240; razdalja CQ od 50 MHz navzgor od šibkega glasu (3000 Hz) in od zelo močnega (10000 Hz); Frequenza di chiamata (klicna frekvenca; opozorilo, vklopljeno); Distanza per «Nascondi oltre… km» (razdalja za «Skrij nad… km»; 800) (poglavje 11) |
| Altri programmi (drugi programi) | Messaggi UDP come N1MM, Destinazione e RadioInfo subito oltre (Hz) (sporočila UDP kot N1MM, cilj in RadioInfo takoj nad (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (z drugega PC; izklopljeno), Porta UDP (vrata UDP), Indirizzo multicast (naslov multicast) |
| Punteggio online (sprotni rezultat) | Questo contest (to tekmovanje), Tutti i contest (vsa tekmovanja), Ogni (minuti) (vsakih, minut), contestonlinescore.com z Nominativo in Password COSB (klicni znak in geslo COSB), contestscope.com, contest.run z Utente (uporabnik) in Password, Altri server (drugi strežniki) z Utente in Password, Ultimo invio (zadnje pošiljanje) in Invia ora (pošlji zdaj) |
| Aggiornamento automatico (samodejna posodobitev) | Cerca da solo le versioni nuove (samodejno išči nove različice); Versione nuova (nova različica; prenesi jo in jo namesti, ko zaprem program); Questa installazione (ta namestitev): vrsta, zadnje preverjanje in morebitni ročni ukaz (poglavje 2) |
| Backup (varnostna kopija) | Cartella di copia (mapa za kopijo); Senza cartella (brez mape; predlagaj jo, ko odprem novo tekmovanje); Log di una versione più nuova (dnevnik novejše različice; opozorilo, vklopljeno) |
| Club Log | Invia i QSO (pošiljaj zveze), Anche nei contest (tudi v tekmovanjih), E-mail, Password (geslo), Nominativo del log (klicni znak dnevnika), Chiave API (ključ API) |
| QRZ.com | Cerca i nominativi (iskanje klicnih znakov), Utente (uporabnik), Password (geslo), Invia i QSO al logbook (pošiljaj zveze v logbook), Anche nei contest (tudi v tekmovanjih), Chiave API del logbook (ključ API logbooka) |
| QLog | Invia i QSO a QLog (pošiljaj zveze v QLog), Metodo (metoda: Database ali UDP), File qlog.db e Sfoglia (datoteka qlog.db in prebrskaj), Copia di sicurezza (varnostna kopija), Schemi più recenti (novejše sheme), Indirizzo UDP di QLog (naslov UDP QLog), Prova (preizkus) |
| Multi-operatore (več operaterjev) | Collega più postazioni (poveži delovna mesta), Questa postazione (to delovno mesto), Nome (ime), Indirizzo della principale (naslov glavnega), Porta TCP (vrata TCP), Parola segreta (skrivno geslo), PC di fiducia (zaupanja vredni PC), Regole di trasmissione (pravila oddajanja), Trasmettitore (oddajnik); Rete caduta (omrežje ne deluje; trak zgoraj, vklopljen); TX VIETATO (TX prepovedan; rdeč okvir nad dnevnikom, vklopljen); CQ automatico e QSO degli altri (samodejni CQ in zveze drugih; vklopljeno) |

Pomen polj je opisan v poglavjih 11, 12 in 13.

### Makri in glasovna sporočila (Macro e messaggi vocali)

Razdelka **Macro CW** (Makri CW) in **Macro RTTY** (Makri RTTY) (vsak po 12 vrstic; v razdelku RTTY tudi **A capo automatico**, samodejni prelom vrstice) in **Fonia (SSB)** (Fonija, SSB), vsak tudi **in S&P** (v S&P; neobvezno: prazno = isto sporočilo kot v RUN): poglavji 6 in 9. Z desnim klikom na gumb F se spremeni eno samo sporočilo.

### Meniji na kratko

| Meni | Postavke |
|---|---|
| File (Datoteka) | Novo tekmovanje, Odpri dnevnik, Dnevnik postaje, Odpri mapo dnevnikov; **Esporta** (Izvoz: Cabrillo, ADIF, EDI, CSV, nalepke QSL, povzetek rezultata); **Importa** (Uvoz: dnevnik Cabrillo, ADIF ali EDI, definicija N1MM, makri N1MM); Pošlji zveze v LoTW in QRZ; Kopiraj to tekmovanje v dnevnik postaje; Pošlji ves dnevnik v Club Log; Pošlji ves dnevnik v QLog; Pripravi dnevnike EDI za pošiljanje; Pripravi Cabrillo za pošiljanje; Katera kategorija?; Preverjanje po pravilniku; Izhod (Alt+E); Statistika in preverjanje dnevnikov |
| Modifica (Urejanje) | Razveljavi zadnjo spremembo dnevnika (Ctrl+Shift+Z); Uredi izbrano ali zadnjo zvezo (Ctrl+Shift+S); Izbriši izbrano zvezo (Del); Ne štej / znova štej izbrano zvezo (X-QSO); Vprašaj pred brisanjem da/ne; Daj vpisani klicni znak na čakanje (Alt+A); Opomba k trenutni zvezi (Alt+N); Spremeni prejeti raport (Alt+V); Spremeni poslani raport (Alt+Shift+V) |
| Visualizza (Pogled) | Množitelji po pasovih in načinih dela (Ctrl+M); Ure dela in premori (Ctrl+O); Potek rate (Ctrl+R); Delovna mesta v omrežju in sporočila (Alt+J); Napiši sporočilo delovnim mestom (Alt+G); Rezultat (Alt+S); Band map prikaži/skrij (Ctrl+A); Panadapter (SDRplay / IC-7610); Dnevnik zgoraj in spekter spodaj; Odpri modul VHF; Zmanjšanje šuma v SSB (Ctrl+Shift+N); Filter radia ozek / širok (Ctrl+Shift+F); Zemljevid v VHF tekmovanjih da/ne; Vrstice dnevnika (vse, zadnjih 5, 10, 15, 20); Razporeditev plošč; Pisave in velikost; **Tema** (Tema: šest tem NBMODES in še Arancione, Verde in Rosso); Odprtja pasov (iz spotov); Kje me slišijo (RBN) |
| Impostazioni (Nastavitve) | Postaja; Podatki in kategorija tega tekmovanja; Operaterji, vsak s svojim klicnim znakom; Vodeno preverjanje ob prvem zagonu da/ne; Nove možnosti po posodobitvi da/ne; Pasovi tega delovnega mesta; Skrij pasove, ki jih to delovno mesto ne uporablja da/ne; Modul VHF samodejno v tekmovanjih VHF da/ne; Radio, keyer in zvok; Antenski rotatorji; Omrežje; Makri in glasovna sporočila (z gumbom za mapo `voce`); **Banche dati** (Baze podatkov: prenesi cty.dat in MASTER.SCP, odpri mapo `dati`, seznam IOTA: stran za prenos in mapa, znova naloži baze podatkov) |
| Aiuto (Pomoč) | Uporabniški priročnik (Shift+F1; iskanje po besedilu Ctrl+F, naslednji zadetek F3), Priročnik v PDF, Bližnjice na tipkovnici (Alt+H); Vodeno preverjanje nastavitev; Nove možnosti te različice; Pasovi tega delovnega mesta; Spremenjeni pravilniki, Preveri pravilnike zdaj; Posodobitve programa (Preveri zdaj, Namesti zdaj, Vrni se na prejšnjo različico, samodejno preverjanje, namestitev ob zaprtju, preizkusne različice); diagnostična datoteka; O programu in zahvale; Podrobni dnevnik |

## 16. Bližnjice na tipkovnici

| Tipka | Kaj naredi |
|---|---|
| Enter | ESM ali zapis v slogu CT (poglavje 5); po kliku v dnevnik se vrne v polje klicnega znaka |
| Ctrl+Enter | zapiše, tudi če polje ne prestane preverjanja; pri nepopolni izmenjavi vpraša (poglavje 5) |
| Preslednica, Tab | naslednje polje, vključno z raporti; pri prostem vpisovanju preslednica v klicnem znaku loči dele |
| Shift+Tab | prejšnje polje |
| Alt+V / Alt+Shift+V | gre na prejeti / poslani raport, z že izbrano drugo števko |
| Ins | njegov klicni znak + izmenjava (v foniji F5 + F2); s praznim poljem ponovi izmenjavo zadnje zveze |
| + (tudi na številski tipkovnici) | slog CT: F3 (TU) in zapis |
| F1–F12 | makri CW/RTTY ali glasovna sporočila |
| Esc | ustavi oddajanje (tudi TUNE in vrsto glasovnih sporočil), kjerkoli je fokus |
| Ctrl+F1 / Ctrl+F2 | naslednji / prejšnji način dela med tistimi v tekmovanju (kot QARTest) |
| Alt+F1 / Alt+F2 | naslednji / prejšnji pas med tistimi v tekmovanju in tega delovnega mesta |
| Alt+F9 / Alt+F10 | hitrost CW −2 / +2 WPM |
| Ctrl+T | tune (samo v CW) |
| Ctrl+Home / Ctrl+End | prva / zadnja zveza v dnevniku |
| Alt+E | zapre program; med tekmovanjem, med oddajanjem ali z na pol vpisano zvezo prej vpraša (**Chiudi** (Zapri) C, **Resta** (Ostani) R) |
| Ctrl+A | prikaže ali skrije band map / cluster |
| Ctrl+O | ure dela in premori (poglavje 5) |
| Ctrl+B / Ctrl+Shift+B | zavrti rotatorje pasu proti postaji / ustavi vse rotatorje |
| Ctrl+Shift+F | filter radia ozek / širok v CW, RTTY in SSB (poglavje 10) |
| Ctrl+Shift+N | zmanjšanje šuma v SSB (RNNoise) vklopljeno / izklopljeno; sliši se samo v slušalkah, priključenih na računalnik (poglavje 9) |
| Alt+F3 | spot v cluster za klicni znak v polju; s praznim poljem za zadnjo zvezo z njeno frekvenco, če je mlajša od 10 minut |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: lastni klicni znak na trenutni frekvenci (vpraša za potrditev, kjer program ve, da je to prepovedano; v drugih tekmovanjih preverite sami) |
| Alt+T | ukaz za cluster |
| Alt+N | opomba k trenutni zvezi (ostane v dnevniku) |
| Ctrl+Shift+S | uredi izbrano ali zadnjo zvezo (poslana zaporedna številka) |
| Alt+R / Alt+S / Alt+Z / Alt+M | prikaže ploščo Punti (točke) (rate, povzetek, cone, množitelji) |
| Ctrl+R | okno «Andamento del rate» (Potek rate) (zveze na uro, najboljših 60/10 minut, projekcija, cilj) |
| Ctrl+M | okno množiteljev po pasovih in načinih dela |
| Alt+W | izbriše vrstico za vnos |
| Alt+U | RUN / S&P |
| Ctrl+Q | vrne na frekvenco in način dela CQ, v RUN |
| Alt+A | v RUN postavi vpisani klicni znak na čakanje in sprosti polje; od 50 MHz navzgor ga, če ste mu že odgovorili, uvrsti med zveze za dokončanje |
| Alt+D | v skupini v IAC, z odprtim **Copia dal log precedente** (Kopiraj iz prejšnjega dnevnika): prva postaja, ki jo je treba narediti znova, gre v polja (poglavje 12) |
| Alt+O / Alt+P / Alt+X | z opozorilom modula VHF na zaslonu, za prvo vrstico: Pojdi, Odgovori, Prestavi, Poskusi znova ali Piši v klepet / počakaj 5 minut (samo sked) / zapri |
| Alt+Y / Alt+Shift+Y | predvaja zadnjih 30 sprejetih sekund / jih shrani v datoteko (poglavje 9) |
| Alt+J, Alt+I | več operaterjev: delovna mesta v omrežju in sporočila, odpre in zapre (poglavje 12) |
| Alt+G | več operaterjev: napiše sporočilo vsem delovnim mestom ali samo enemu |
| Ctrl+Shift+Z | razveljavi zadnjo spremembo dnevnika |
| Ctrl+Z | seja QTC (tekmovanja WAE): sprejem, nato oddaja, nato zaprta |
| Alt+Q | okno QTC za WAE: sprejem ali pošiljanje serije od zunaj Evrope |
| Shift+Alt+Q | zaprosi za «QTC?» v CW ali RTTY |
| Ctrl+K, Alt+K | v CW CW tipkovnica; v RTTY polje prostega besedila |
| Ctrl+↑ / Ctrl+↓ | prejšnji / naslednji spot, ki ni podvojen, ni negotov in ni skrit s filtri (preklopi v S&P; ne med oddajanjem) |
| PgUp / PgDn | hitrost CW ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotator proti postaji |
| Alt+Shift+L | rotator, dolga pot |
| Delete (v dnevniku) | izbriše izbrano zvezo, po potrditvi |
| Alt+H | okno bližnjic na tipkovnici (tudi **Aiuto › Tasti rapidi**, Pomoč › Bližnjice na tipkovnici) |

**Comandi nel campo nominativo** (Ukazi v polju klicnega znaka) (kot v QARTestu: vpišejo se in potrdijo z Enter):

| Ukaz | Učinek |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | spremeni način dela |
| BM | prikaže ali skrije band map (= Ctrl+A) |
| RPT / NORPT | samodejni CQ vklopljen / izklopljen: z vklopljenim RPT v RUN F1 (ali Enter s praznim poljem) sproži CQ, ki se sam ponavlja po premoru 3 s od konca sporočila; ustavi se, ko vpišete klicni znak, če spremenite frekvenco, z Esc, z drugim makrom, s prehodom v S&P, če se sporočilo ne odda ali z NORPT |
| RPTn | kot RPT s premorom n sekund (npr. RPT5), ki ostane kot nastavitev |
| CWABBREV ali CWA | skrajšane številke v zaporedni številki CW, vsak ukaz preide na naslednji korak: nič → 0 = T → 0 = T in 9 = N |
| NOCWABBREV ali NOCWA | zaporedna številka CW s števkami (599 ostane 5NN) |
| LEADINGZERO ali LZ / NOLEADINGZERO ali NOLZ | zaporedna številka CW z vodilnimi ničlami ali brez njih (001 / 1) |
| IMPORTCAB | uvozi dnevnik Cabrillo, ADIF ali EDI |
| RUN / MULT | ta računalnik je RUN (TX1) ali MULT (TX2); z enim samim računalnikom velja za naslednje zveze, če ima kategorija dva signala |
| OPON | spremeni trenutnega operaterja (zapiše se v zveze, tudi v tiste iz WSJT-X); ko odprete drug dnevnik, je spet operater postaje. V IAC izbere operaterja skupine, ki prinese svoj klicni znak |
| CLEARLOG | izbriše vse zveze in QTC v dnevniku, potem ko za potrditev vpišete CANCELLA. Prej naredi kopijo ob dnevniku (ohrani se zadnjih 5): če kopija ne uspe, ne izbriše ničesar. Pri več operaterjih samo z glavnega delovnega mesta |
| SAVELOGX | kopija dnevnika v koren pogona X (samo Windows), npr. SAVELOGE; če ne uspe, to pove |
| število | QSY: frekvenca v kHz (ali samo kHz znotraj trenutnega pasu) |

| Miška | Kje | Kaj naredi |
|---|---|---|
| klik / desni klik | gumb načina dela | naslednji način dela (na HF tudi RTTY) / vsi načini dela |
| desni klik | gumb F | odpre makro te tipke, v trenutnem nizu (RUN ali S&P) |
| klik | pas v traku | QSY na ta pas |
| klik / Ctrl+klik | stanje ojačevalnika | OPER/STBY / ponastavitev alarmov |
| desni klik | stanje ojačevalnika (SPE Expert) | plošča Experta |
| dvoklik | vrstica dnevnika | urejanje zveze |
| klik / desni klik | postaja med zvezami «Da finire» (za dokončanje) | povrne frekvenco, način dela in polja / zavrti anteno ali jo odstrani |
| klik / desni klik | «↺ 30 s» v spodnji vrstici | predvaja zadnjih 30 sekund / jih shrani v datoteko |
| klik | klicni znak v Check partial | v polje klicnega znaka |
| klik | spot | QSY, način dela spota, klicni znak, S&P; drugi klik na spot «UP 2» vklopi split |
| klik | oznaka «CQ» v band map | vrne na CQ, kot Ctrl+Q |
| klik / Shift+klik / desni klik | Testo ricevuto (prejeto besedilo) | klicni znak / izmenjava / črke ↔ števke |
| Ctrl+klik | klicni znak v Testo ricevuto (prejeto besedilo; CW in RTTY) | na čakanje (poglavje 5) |
| desni klik | Sprejeto besedilo v CW ali stran od besed v RTTY | meni «Izbriši besedilo» |
| desni klik | band map | odstrani spot pod miško, spote na pasu ali vse; «… è di…» (… je iz…) |
| desni klik | vrstica dnevnika | uredi zvezo |
| Ctrl+desni klik | vrstica dnevnika | meni te zveze: uredi, ne štej, izbriši, «… è di…» (… je iz…), ponovno poslušaj; in vidne vrstice |
| desni klik | prazen del dnevnika | vidne vrstice; za izbrano zvezo: uredi, ne štej, izbriši, «… è di…» (… je iz…), ponovno poslušaj |
| klik na − in +, kolesce | hitrost CW ob TUNE | ±1 WPM |
| klik, kolesce | slapovi | poglavji 7 in 8 |

## 17. Pravilniki: mesečno preverjanje in vključena tekmovanja

### Vključena tekmovanja

Definicije so 435 datotek JSON v `data/contests/`; celoten seznam s kodo Cabrillo, načini dela in stanjem pravil je v `docs/CONTEST.md`. Vsaka definicija izhaja iz uradnega pravilnika; tiste, označene z «da verificare» (za preverjanje; okrog petdeset), je treba pred tekmovanjem primerjati s pravilnikom. Seznami dovoljenih vrednosti (province, zvezne države, sekcije, okrožja…) so v `data/lists/`; v isto mapo lahko dodate datoteke `.sec` iz N1MM in `.mlt` iz QARTest.

### Mesečno preverjanje

Enkrat na mesec, dve minuti po zagonu in brez motenja, program prenese uradne strani pravilnikov (301 tekmovanje ima naslov) in jih primerja s prejšnjim preverjanjem. Prvo preverjanje samo zabeleži začetno stanje.

- **Aiuto › Controlla adesso i regolamenti** (Pomoč › Preveri pravilnike zdaj): takojšnje preverjanje (nekaj minut).
- **Aiuto › Regolamenti cambiati…** (Pomoč › Spremenjeni pravilniki…): datum zadnjega preverjanja in tekmovanja, katerih stran se je spremenila; klik na vrstico odpre uradno stran. Znova preverite pravilnik in po potrebi točke in množitelje.

Če so kateri pravilniki spremenjeni, to pove sporočilo v spodnji vrstici.

## 18. Težave in diagnostične datoteke

### Napake

Nepričakovana napaka ne zapre programa: oddajanje se ustavi, prikaže se opozorilo **Errore imprevisto** (Nepričakovana napaka) z razlogom in delo se nadaljuje.

Napake se zapisujejo v `errori.log` v mapi `diagnosi` profila (**Aiuto › Apri cartella della diagnosi**, Pomoč › Odpri mapo diagnostike). Nad 2 MB se datoteka preimenuje v `errori.log.1` in odpre se nova.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Pomoč › Ustvari diagnostično datoteko (za razvijalca)…) shrani zip, kamor izberete, z:

- `sistema.txt`: različica, sistem, procesorji, AVX2, zvok, DeepRTTY, DeepCW, tekmovanje, zveze, baze podatkov, radio;
- `errori.log` (in `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: nastavitve brez gesel, ključev, e-naslovov, uporabnikov in naslovov.

Nič ne odide samo: zip pošljete sami, če želite.

### Podrobni dnevnik

**Aiuto › Registro dettagliato › Acceso** (Pomoč › Podrobni dnevnik › Vklopljeno) zapisuje v `dettaglio.log` (mapa `diagnosi`), kaj program počne, s časi in napakami. Privzeto je izklopljen: vklopite ga, ponovite težavo in ustvarite diagnostično datoteko. V istem meniju izberete teme (radio, zvok, omrežje, panadapter, tekmovanje) in izbrišete dnevnik.

Tema **Vsi spoti in band map** zapiše vsako vrstico iz clustra, zavržene spote z razlogom, premaknjene postaje, oznake SSB? in klike. Vrstic je veliko: če jih ne potrebujete, jo izklopite.

Časi so v UTC, enake zaporedne vrstice pa se štejejo. Ostanejo največ 4 datoteke po 5 MB. Gesla, ključi in e-naslovi se odstranijo, lokator se skrajša na 6 znakov; klicni znaki in oddana sporočila ostanejo.

Če se program ne odpre, ga zaženite z `--verboso`: zapisuje vse od prvega trenutka, samo tisti krat. Modul VHF zapisuje v `dettaglio-vhf.log`.

### Pogoste težave

| Težava | Kaj storiti |
|---|---|
| «il PTT non è pronto» (PTT ni pripravljen) | vrat za PTT ni ali pa radio ne odgovarja: preverite kabel in **PTT** v Impostazioni › Radio (Nastavitve › Radio). Ob naslednjem sporočilu program poskusi znova |
| «Hamlib non trovata» (Hamlib ni najden) | Windows: Hamlib je v paketu; Linux: namestite `libhamlib4`; macOS: Hamlib iz Homebrew; ali vpišite **Cartella di Hamlib** (Mapa Hamlib) |
| «La porta del CAT è aperta da Hamlib» (Vrata CAT je odprl Hamlib) | vklopite **Porta condivisa (ponte interno)** (Deljena vrata, notranji most), da uporabite DTR/RTS na istih vratih |
| «CAT perso» (CAT izgubljen), frekvenca v rdeči | radio se ne odziva: preverite kabel, napajanje in vrata. Dnevnik deluje naprej; ob prvi zvezi potrdite pas (poglavje 10) |
| «PTT non rilasciato: controlla la radio» (PTT ni sproščen: preverite radio) | poglejte, ali radio še oddaja, in ga po potrebi ugasnite; Esc poskusi znova. Pogosto je vzrok visoka frekvenca v kablu USB (poglavje 10) |
| serijska vrata se v Linuxu ne odprejo | dodajte uporabnika v skupino `dialout` |
| RTTY v FSK ne oddaja | preverite vrata in linijo FSK ali izberite AFSK |
| «WSJT-X non collegato» (WSJT-X ni povezan) | vrata 2237 uporablja drug program: uporabite naslov multicast 224.0.0.1 |
| dekoder CW ni na voljo | zvočni vhod je morda zaseden: program poskusi 5-krat; preverite zvočni **Ingresso** (Vhod) |
| črno okno, utripanje, zamrznitve | **Disegno software** (Programsko izrisovanje) v Radio, keyer in zvok; ali zaženite z `--render=software` (ali `--render=wgl` za OpenGL) |
| računalnik je počasen z dekoderjem C | lahki način se sam vklopi na računalnikih brez AVX2 z 1–2 procesorjema; spremenljivka `YA_DEEPRTTY=low` ga vsili, `full` ga izklopi |
| «Nessuna banca dati» (Ni baze podatkov) | skopirajte Master.dta, MASTER.SCP ali call history v mapo `dati` ali prenesite MASTER.SCP iz menija |
| «Cluster non collegato» (Cluster ni povezan) | izberite vozlišče in vklopite **Connetti all'avvio** (Poveži ob zagonu); v razdelku Postaja mora biti klicni znak |

### Preizkusi brez radia

Spremenljivki okolja `YA_RTTY_WAV` in `YA_CW_WAV`, s potjo do datoteke WAV, delujeta kot zvok radia, v realnem času in v zanki: rabita za preizkus dekoderjev RTTY in CW brez radia.

## 19. Licenca in zahvale

YA-CONTEST je prosto programje: GNU General Public License v3.0 ali novejša (datoteka `LICENSE`). Brez kakršnega koli jamstva. Avtor: IC8TEM.

| Del | Zahvale |
|---|---|
| Jedro RTTY | IonoTTY avtorja OK2ZAW (GPL-3) |
| Dekoder C | DeepRTTY avtorja e04, izveden kot v IonoSpotter |
| Dekoder in slap CW | CWKey avtorja IZ0JNY (GPL-3), soavtorski razvoj IC8TEM; paleta iz IP-TRX-CTRL avtorja IC8TEM |
| DeepCW | mreža avtorja e04 (deepcw-engine, MIT), prenos v C# IZ0JNY, z ONNX Runtime (MIT, Microsoft) |
| CAT in rotatorji | Hamlib (LGPL-2.1) |
| Rotatorji in CALL3 | zamisli in gonilniki iz YA-ROT avtorja IC8TEM |
| Omrežni Icomi | prenos iz wfview (GPL-3), ki temelji na kappanhang (HA2NON, ES1AKOS, W6EL) |
| Spektroskop Kenwood in Yaesu | priročniki ukazov Kenwood; formati (samo podatki) iz wfview in n1mm-scope-bridge avtorja N0RC (GPL-3), Yaesu_ACC_Spectrum avtorja MM5AGM (GPL-3), open890 in ts890-n1mm-spectrum avtorja G4IVV (MIT) |
| Oddaljena postaja IP-TRX-CTRL | protokol, šifriranje, seznanjanje, kodek in scope Icom, prevzeti iz IP-TRX-CTRL avtorja IC8TEM (AGPL-3.0, avtor jih je ponovno uporabil v YA-CONTEST pod GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), po libopus od Xiph.Org in drugih |
| Italab | iz PC Controller 1K avtorja IC8TEM |
| Zahvale | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Zvok | miniaudio |
| Zmanjšanje šuma v SSB | RNNoise 0.1.1 avtorjev Jean-Marc Valin, Xiph.Org in Mozilla (BSD-3-Clause, datoteka `RNNOISE-BSD.txt`) |
| Države | cty.dat avtorja AD1C (country-files.com) |
| Coni CQ in ITU | HB9HIL/hamradio-zones-geojson (MIT) |
| Zemljevid statistike | obale in meje Natural Earth (javna domena); slog zemljevida in call area iz YA-PROP avtorja IC8TEM (GPL-3), območja povzeta po spletni strani Tima Makinsa EI8IC |
| Pošiljanje v QLog | format podatkovne baze in sporočil UDP, izpeljan iz kode QLog avtorja OK1MLG (GPL-3) |
| Vmesnik | Avalonia (MIT); pisavi Inter in Roboto Mono (SIL Open Font License) |
| Zamisli za RTTY | MMTTY (AFC, ATC, slap), 2Tone avtorja G3YYD (raised cosine, utišanje enega tona, Repeat Match) |
| Glasovna sporočila | kot WavPTT |
| Modul VHF | klepet ON4KST in aircraft scatter iz NBMODES-IC8TEM (GPL-3, IC8TEM); format protokola ON4KST iz KST4Contest avtorja DO5AMF (GPL-3); format UDP programa AirScout avtorja DL2ALF; pasovi iz imena v klepetu, zamisel in primeri iz wtKST avtorjev DL2ALF in DL8AAU (GPL-3); teren Copernicus DEM (DLR, Airbus, EU/ESA) |
| Navdih | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Pravila tekmovanj | iz uradnih pravilnikov organizatorjev |

**Aiuto › Informazioni e crediti** (Pomoč › O programu in zahvale) prikaže različico in zahvale v programu.

## 20. Modul VHF: klepet ON4KST in aircraft scatter

Modul VHF je drugi program, **YA-CONTEST-VHF**, namenjen drugemu zaslonu med VHF/UHF tekmovanji. Namesti se skupaj z YA-CONTEST (v meniju Start: «YA-CONTEST VHF»), vendar se zažene samo, če YA-CONTEST že teče: sicer prikaže opozorilo in se zapre. Odpre se lahko samo eden naenkrat: če ga odprete še enkrat, vas opozorilo obvesti, da je že odprt. Tako glavni program ostane lahek. V VHF tekmovanjih, ki uporabljajo katerega od pasov tega delovnega mesta, se odpre sam, ne da bi prevzel tipkovnico, in se zapre skupaj s programom. V tekmovanjih, ki imajo tudi pasove HF, se odpre šele, ko gre radio na enega od teh pasov od 50 MHz navzgor. Če ga zaprete sami, se ne vrne, dokler ne zamenjate tekmovanja. Odpre se tudi z **Visualizza › Apri il modulo VHF** (Pogled › Odpri modul VHF); izklopi se v **Impostazioni › Modulo VHF da solo nei contest VHF** (Nastavitve › Modul VHF samodejno v tekmovanjih VHF).

> ℹ Opomba: Povezava med obema programoma je lokalna (127.0.0.1, vrata 12071). Vklopi se v **Impostazioni › Rete… › Collegamento modulo VHF** (Nastavitve › Omrežje… › Povezava modula VHF) (privzeto vklopljeno).

### Kaj prevzame iz YA-CONTEST

- vaš klicni znak in lokator, tekmovanje in njegove pasove;
- dnevnik: s kom ste že naredili zvezo in na katerih pasovih;
- pas radia;
- klicni znak, ki ga vpisujete v polje: če je v klepetu, postane izbrana postaja.

Iz modula lahko YA-CONTEST pošljete izbrani klicni znak (**Metti nel campo**, Vstavi v polje, ali dvoklik na uporabnika) in zavrtite rotator proti njemu (**Gira il rotore**, Zavrti rotator); iz skedov tudi frekvenco in način dela (glejte **Sked** spodaj). Lokator se vnese kot predlagan, za potrditev. Če je v poljih popolna nevpisana zveza, prvi ukaz opozori, drugi pa se izvede; med oddajanjem se ukaz ne izvede.

### Čarovnik modula VHF

**Procedura guidata** (Čarovnik), ob **Impostazioni…** (Nastavitve…), nastavi modul stran za stranjo: povezava, klepet, opozorila, letala, antena, obhod poslušanja, teren in tropo, panadapter, neobvezne funkcije. Pokaže samo strani, uporabne za pasove tekmovanja in povezane naprave; **Mostra tutto** (Pokaži vse) pokaže vse.

- **Avanti** (Naprej) potrdi in shrani stran; **Salta** (Preskoči) jo pusti, kot je bila.
- **Finisci dopo** (Dokončaj pozneje; ali Esc) zapre in obdrži, kar ste potrdili; **Annulla** (Prekliči) vrne vse, kot je bilo.
- **Prova la chat** (Preizkusi klepet) in **Prova le fonti** (Preizkusi vire) se začneta samo s klikom.
- Prvič ga predlaga vrstica zgoraj, nikoli med tekmovanjem: **Comincia** (Začni) ga odpre, **Togli questa riga** (Odstrani to vrstico) jo odstrani za vedno.

### Klepet ON4KST

Potreben je račun na on4kst.org (klicni znak in geslo). Vpišite ju v **Procedura guidata** (Čarovnik) ali v **Impostazioni…** (Nastavitve…) modula; geslo potuje nešifrirano, zato uporabite geslo samo za klepet. Soba se izbere sama glede na pas (50/70 MHz, 144/432 MHz, mikrovalovi…) ali ročno in je vedno izpisana v statusni vrstici. Če zamenjate pas in je potrebna druga, se prikaže **Passa a …** (Preklopi na …): zamenja se samo, če ga pritisnete.

- Levo sporočila: v oranžni tista za vas, v rumeni tista od izbrane postaje, v sivi vaša.
- Desno uporabniki z lokatorjem, razdaljo IARU v km, azimutom, naslednjim oknom aircraft scatter (✈) in že narejenimi pasovi. V **zeleni** tisti, s katerimi je treba narediti zvezo na trenutnem pasu, v **sivi** tisti, s katerimi ste jo že naredili; v ležečem tisti, ki so odsotni. **Nascondi già collegati** (Skrij že narejene) jih odstrani s seznama. Mnogi pišejo pasove v ime («Ronny 2m-9cm», «23/13/6/3», «SWL»): modul jih pokaže za znakom «+», s **svetlo modro** pa tiste, ki navajajo samo druge pasove. Nad seznamom izberete vrstni red (klicni znak, azimut, razdalja), največjo razdaljo v km, **Nascondi assenti** (Skrij odsotne) in **Solo questa banda** (Samo ta pas); kdor pasov ne navaja, vedno ostane na seznamu.
- **Invio** (Enter) pošlje sporočilo; z vklopljenim **Diretto a …** (Neposredno za …) postane «/cq NOMINATIVO …» samo za postajo, ki je zapisana ob njem. Ta klicni znak spremenite vi, ko izberete postajo; med pisanjem se ne spremeni sam, niti če v YA-CONTEST v polje vpišete drug klicni znak.
- **Gumbi s pripravljenimi sporočili** (Sked zdaj, Kličem vas, Počakajte, Hvala…) vpišejo besedilo v vrstico: preberete ga in pošljete vi. Spremenijo se v **Impostazioni…** (Nastavitve…), eden na vrstico, «scritta | testo» (oznaka | besedilo), največ 12; v besedilu veljajo `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` in `{TIME+10}`. Prazen seznam = brez gumbov.
- Če so med tekmovanjem v sporočilu podatki zveze (raport s številko ali lokatorjem), to pove opozorilo, ker mnogi pravilniki prepovedujejo njihovo pošiljanje prek klepeta; za pošiljanje je potreben drugi Enter.
- Če berete stara sporočila, se seznam ne premakne: **↓ N nuovi** (↓ N novih) skoči na konec.
- Ko vam kdo piše ali se klepet prekine, se rumen trak prikaže tudi v YA-CONTEST: **Rispondi** (Odgovori; Alt+O) pripravi odgovor. Če je v polju že sporočilo za drugo postajo, ostane tam in modul to pove: pošljite ga ali izbrišite, nato odgovorite.

> ⚠ Pozor: Modul nikoli sam ne piše v klepet: vsako sporočilo pošljete vi.

### Sked

Pod uporabniki je plošča **Sked**. Modul bere sporočila med vami in drugo postajo (neposredna ali javna z vašim klicnim znakom) in prepozna predloge skedov s frekvenco in uro, na primer «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Razume besede skedov (predlogi, potrditve, «hvala za zvezo», odpovedi, «čez 5 minut», «zdaj») v angleščini, italijanščini, nemščini (tudi švicarski, avstrijski in luksemburški), francoščini (tudi belgijski), nizozemščini/flamščini, danščini, švedščini, norveščini, islandščini, finščini, estonščini, latvijščini, litovščini, poljščini, češčini, slovaščini, slovenščini, hrvaščini, srbščini, bosanščini, črnogorščini, makedonščini, bolgarščini, ruščini, ukrajinščini, beloruščini, romunščini, madžarščini, albanščini, grščini, turščini, španščini, katalonščini, galicijščini, baskovščini, portugalščini, malteščini, irščini, valižanščini, gruzijščini in armenščini (tudi zapisane v latinici in brez naglasov). Za vsak sked: ura UTC, klicni znak, lokator (iz sporočila ali s seznama uporabnikov), frekvenca, pas, način dela in stanje.

| Stanje | Kdaj |
|---|---|
| predlagan | ena od obeh postaj je predlagala frekvenco in uro |
| potrjen | prispel je «ok», «cfm», «rr», «va bene»… (tudi v istem sporočilu kot predlog) |
| opravljen | zveza s to postajo na tem pasu je v dnevniku YA-CONTEST ali pa je v klepetu prispel «tnx qso» |
| potekel | od dogovorjene ure je minilo 15 minut brez zveze |
| preklican | ena od obeh postaj je v klepetu odpovedala |

- Tri minute prej (spremeni se v **Impostazioni…** (Nastavitve…)) in ob uri se tukaj in v YA-CONTEST prikaže rumen trak, ki ostane, dokler ne odgovorite: **Vai** (Pojdi; Alt+O), **Aspetta** (Počakaj) 2, 5 (Alt+P) ali 10 minut ali ✕ (Alt+X). Vrstica skeda postane **oranžna**, ob uri pa za dve minuti **vijolična**. S **Suono** (Zvok) se sliši tudi sistemski opozorilni zvok.
- Opozarjajo potrjeni skedi in predlogi drugih, ne pa vaša povabila brez odgovora: ta ostanejo v rumeni in se odstranijo 5 minut po dogovorjeni uri.
- Opozorilo se prikaže tudi, če sta dva skeda manj kot 5 minut narazen ali če po 5 minutah zveze ni: **Sposta …** (Prestavi …) in **Riprova…** (Poskusi znova…) pripravita sporočilo, pošljete ga vi.
- **Vai** (Pojdi; ali dvoklik na vrstico ali Enter): YA-CONTEST gre na frekvenco skeda (pravo: za transverter poskrbi program), nastavi način dela, klicni znak in lokator v polje ter z vklopljenim **Gira il rotore** (Zavrti rotator) in nastavljenim rotatorjem zavrti anteno proti postaji. **Shift+klik** na Vai (ali postavka menija z desnim klikom) zavrti po dolgi poti. Med oddajanjem **Vai** ne naredi ničesar in opozorilo ostane.
- **Nuovo…** (Nov…), **Modifica…** (Uredi…) in **Elimina** (Izbriši; ali tipka Delete) so za skede, dogovorjene ustno, po telefonu ali v drugem klepetu. Z desnim klikom lahko spremenite tudi stanje.
- Skedi se shranjujejo po sejah, v mapi `sked` profila: ko znova odprete isti dnevnik, je seznam spet tam.

> ℹ Opomba: Prepoznavanje je previdno: sporočilo brez frekvence znotraj pasov tekmovanja ali brez ure ali besede za sked (sked, QRV, pse, try, ok…) ne ustvari ničesar. Če kak sked manjka, ga dodajte z **Nuovo…** (Nov…).

### Aircraft scatter

Ko izberete postajo, modul poišče letala, ki v naslednjih 15 minutah preletijo nad radijskim obzorjem obeh, blizu poti (koridor 25 km). Za vsako prikaže začetek, trajanje, let, letalsko višino (flight level), oddaljenost od poti in elevacijo, gledano od vas in od DX. V vijolični okna, ki so odprta zdaj, v rdeči tista, ki se odprejo v 3 minutah. **Testo AS in chat** (Besedilo AS v klepet) pripravi sporočilo z uro najmočnejšega odboja med 2. in 15. minuto od zdaj, ki ga preberete in pošljete; vrstica **Da proporre** (Za predlog) pove, katero letalo in ob kateri uri.

**Opozorilo o odboju.** Minuto pred najmočnejšim odbojem proti izbrani postaji se prikaže opozorilo, brez zvoka: **Scrivi in chat…** (Piši v klepet…; Alt+O) pripravi sporočilo. Antena in radio se ne premakneta. Izklopi se v **Impostazioni…** (Nastavitve…), razdelek **Avvisi** (Opozorila).

**Zona forte** pove, koliko sekund letalo leti zelo blizu črte med postajama, kjer je odboj precej močnejši: na sredini poti 650 km je to približno 5 km na vsako stran na 144 MHz in 1,7 km na 432 MHz. **Riflessi laterali (beta)**, ki se vklopi v nastavitvah, pomaga, ko gora zapre neposredno črto: našteje letala zunaj črte, ki jih vidita obe postaji. Oba morata usmeriti anteno v letalo, ne v drugo postajo; klik na vrstico obrne tvojo anteno. Izguba ima dve oceni, optimistično in previdno, ker meritev še ni. Gore se upoštevajo le s terenom Copernicus; ko je AirScout dejaven, se seznam ne prikaže.

**Rain scatter in FM.** Na mikrovalovih, ko se signal odbije od dežja, glas v SSB pogosto pride popačen: v FM se navadno bolje razume. Pravilnik IARU Regije 1 dovoljuje CW, SSB in FM; druga tekmovanja omejujejo FM na nekatere pasove, program pa opozori samo tam, kjer ni dovoljen (v tekmovanju Romagna velja od 10 GHz navzgor). Raport odbitega signala lahko zaključite s «s», na primer 59s; z «a», če pride prek aurore.

Viri letal, preizkušeni v tem vrstnem redu:

| Vir | Kaj potrebujete |
|---|---|
| strežnik VRS (Virtual Radar Server) | naslov, uporabnik in geslo; **Importa il file .feed di AirScout** (Uvozi datoteko .feed iz AirScouta) jih prebere iz datoteke, ki jo že uporabljate z AirScoutom |
| airplanes.live | ključ API (danes so paketi plačljivi) |
| adsb.fi | nič: odprti podatki, samo za osebno uporabo |
| OpenSky | client_id in client_secret vašega računa; zahteve porabljajo dnevne kredite |

Poverilnice ostanejo v datoteki `modulo-vhf.json` vašega profila, na tem računalniku: ne pridejo v dnevnike ne v diagnostične datoteke.

### AirScout

Če uporabljate AirScout avtorja DL2ALF, vklopite njegov strežnik v nastavitvah AirScouta (UDP, vrata 9872): modul ga vpraša za pot do izbrane postaje in prikaže najbližja letala z njihovim «potencialom» (100 = uporabno zdaj, 50 = lahko postane uporabno). **Mostra in AirScout** (Prikaži v AirScoutu) odpre pot na njegovem zemljevidu. Če AirScout 30 sekund ne odgovori, modul uporabi notranji izračun.

### Teren (Copernicus)

Brez AirScouta lahko modul preveri tudi optično vidljivost nad terenom, vašo in od DX proti letalu, z digitalnim modelom Copernicus (GLO-90, približno 90 m; GLO-30 na zahtevo). Ploščice se prenesejo samo, če vklopite **Scarica il terreno Copernicus** (Prenesi teren Copernicus), in samo vzdolž poti; ostanejo v mapi `dem` profila. V pomnilniku teren zasede največ 300 MB. V **Impostazioni…** (Nastavitve…) pri postavki **Terreno sul disco** (Teren na disku) vidite, koliko prostora zaseda, in ga s **Svuota** (Izprazni) izbrišete (prvi klik zahteva potrditev); potrebna območja se prenesejo znova. Višina vaše antene se vpiše v **Procedura guidata** (Čarovnik) ali v **Impostazioni…** (Nastavitve…), kjer je tudi faktor k (privzeto 4/3).

> ℹ Opomba: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### Orodja VHF: Tropo, V snopu, Večobsežno, MS / EME

Spodaj, poleg zavihka **Aircraft scatter**, je pet zavihkov za pomoč pri tekmovanju. Nastavitve so na dnu **Impostazioni…** (Nastavitve…) modula, v delu «Strumenti VHF» (Orodja VHF). Prvi, **Usmerjanje**, pove, kam se splača obrniti anteno: sešteje kilometre postaj, ki jih je v vsaki smeri še treba delati (klepet ON4KST, cluster, sked naslednjih 10 minut in z majhno težo baze lokatorjev), nedavno poslušane smeri pa pomakne navzdol. **Zavrti** ali klik na rožo obrne anteno tja. **Obhod poslušanja** prehaja iz ene smeri v drugo s časi, ki jih vpišete (azimut/sekunde, npr. `325/60, 0/60`), s tistimi, vzetimi **Iz najboljših smeri** ali **Iz najbolj obljudenih kvadratkov**: čaka, medtem ko oddajate ali je v polju klicni znak, in gre v premor, če anteno obrnete drugače. Postaje obhoda v prepovedanih sektorjih se preskočijo. Medtem ko kličete CQ, se antena ne premika sama, niti v premorih, obhod pa se nadaljuje minuto po zadnjem CQ. Z **Gira anche mentre chiamo CQ, ogni N CQ** (Vrti tudi, ko kličem CQ, vsakih N CQ; privzeto izklopljeno, N = 3) naredi N CQ na smer, po zadnjem posluša ves premor, nato obrne; samodejni CQ počaka, da antena pride na položaj, največ minuto in pol. Če F1 pritisnete sami, se CQ odda takoj. Ob vsaki postaji obhoda so mesto in 6-znakovni kvadratki z največ postajami v tisti smeri (npr. «Roma JN61FU 23, JN61GV 23»), prešteti v bazi robota IARU (iaru.oevsv.at) do 750 km od vas; razdalja se spremeni v **Kvadratki znotraj km**. **Vsi kvadratki** odpre celoten seznam, kvadrat za kvadratom in za vse države: klik obrne anteno tja. Spodaj so koraki **±1, ±2, ±5 in ±10** stopinj, **prosto vrtenje** v obe smeri in **STOP**. Z **Upoštevaj napoved tropo** postaje dlje od 200 km štejejo več tam, kjer je tropo odprt. Velja od 144 MHz navzgor; na 50 in 70 MHz s svojo kljukico; na HF je izklopljeno. Brez rotatorja ostane opomnik za ročno obračanje.

**Tropo** — napoved troposferskega razširjanja za naslednjih 72 ur, izračunana z jedrom **LIVETROPOVHF** avtorja IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): zemljevidi tropo indeksa Williama Hepburna (dxinfocentre.com) in F5LEN (tropo.f5len.org) se berejo barvo za barvo in vzorčijo vzdolž velikega kroga od vašega lokatorja proti glavnim državam (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Severna Afrika…). V polju ob gumbu **Osveži** izberete vir: obe karti ali samo eno, ali pa **lastna (GFS)**, ki je privzeta: napoved »Propria« programa LIVETROPOVHF, ki jo modul izračuna iz profilov modela GFS (NOAA). Pokriva približno 1000 km okoli vašega 4-znakovnega kvadrata, vsake 3 ure za 3 dni, z istim indeksom od 0 do 10, za 144 MHz. Prenese približno 1,5 MB v minuti in pol, če je prenašanje vklopljeno, ob vsakem novem zagonu modela (štirikrat na dan); če se NOAA ne odziva, poskusi z Open-Meteo. Tanki kanali blizu tal ji lahko uidejo.

- Tabela ima eno vrstico na smer (azimut in razdalja) in en stolpec na vsakih 6 ur; število je povprečni indeks vzdolž poti, z barvami Hepburnove legende. «Fino a» (Do) je razdalja, do katere povprečje ostane 3 ali več.
- Roža na levi prikazuje iste smeri ob uri, izbrani v **Ora** (Ura): obarvani žarek seže, dokler je kanal odprt.
- Zgoraj najboljše napovedano odprtje, z azimutom, na katerega obrnete anteno, in pasovi, ki jih velja poskusiti (indeks 2–4: 144; 4–6: tudi 432; 6–8: tudi 1296; od 8: kanal, tudi mikrovalovi), omejeno na pasove tekmovanja.
- Klik na vrstico (ali na žarek): podrobnosti in **Gira il rotore** (Zavrti rotator) v to smer.
- Zemljevidi se prenašajo tako kot v LIVETROPOVHF (iste strani, iste datoteke, vsakih 6 ur) in se hranijo v mapi `tropo` profila: če modul znova odprete v 6 urah, se ne prenašajo znova. Če se povezava prekine na polovici, za manjkajoče ure ostanejo prejšnji zemljevidi in po eni uri sledi nov poskus. Če navedete mapo nameščenega **LIVETROPOVHF** in so tam novejši zemljevidi (mapa `Dati`), jih modul uporabi brez prenašanja; **Apri LIVETROPOVHF** (Odpri LIVETROPOVHF) zažene program za celoten zemljevid in spote v realnem času.

**Mappa tropo** (Karta tropo), gumb na vrhu modula, odpre okno z napovedjo, ki jo YA-CONTEST izračuna iz podatkov vremenskega modela GFS. Barve gredo od šibko do zelo močno: s puščicama pregledujete naslednjih 24 ur, z gumbi na vrhu zamenjate pas. Okno polju zveze ne odvzame tipkovnice in ga lahko postavite, kamor želite.

Takoj ko se odpre, modul sam poišče kanale, torej plasti zraka, ki signal ponesejo daleč. Zelena črta proti državi: verjeten kanal; oranžna: možen; vijolična črtkana: premalo podatkov; tanka siva: ni kanala. Črtkana zelena ali oranžna črta pomeni, da kanal pride pozneje, ob urah, napisanih pod državo. S klikom na državo spodaj preberete, med katerima višinama je kanal, ali je vaša antena v njem, ob katerih urah (UTC) in na katerih pasovih. **Gira a…** (Zavrti na…) zavrti anteno; sama se nikoli ne premakne.

Prvič prenos podatkov traja približno dve minuti in ga lahko prekličete; pozneje največ enkrat na 6 ur. V **Impostazioni…** (Nastavitve…), v delu «Strumenti VHF» (Orodja VHF), izklopite gumb, samodejno iskanje ali prenašanje in vpišete nadmorsko višino terena: če je polje prazno, velja višina iz že prenesenega terena ali, če ga ni, iz modela, ki je lahko blizu obal in gora daleč od resnične. Celice mreže merijo približno 100 km: napoved pove, kje poskusiti, zveze ne zagotavlja.

> ℹ Opomba: Indeks je modelska napoved: vedno ga potrdite z radijskimi svetilniki in s spoti v clustru.

**Nel fascio** (V snopu) — kdo je zdaj znotraj snopa antene. Azimut pride iz rotatorja YA-CONTEST (z **Segui il rotore**, Sledi rotatorju); brez rotatorja ga izberete ročno. Širina snopa po pasovih se nastavi v **Impostazioni…** (Nastavitve…) (privzeto 30° na 144, 20° na 432, 12° na 1296). Dokler je modul odprt, velja tudi za opozorilo «fuori dal fascio» (zunaj snopa) v YA-CONTEST.

- Viri: uporabniki klepeta ON4KST (krepko), spoti iz clustra od 50 MHz navzgor z lokatorjem (iz komentarja ali iz baz podatkov), baze podatkov lokatorjev (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, iz istih map kot YA-CONTEST).
- V sivi tisti, s katerimi ste že naredili zvezo na trenutnem pasu, v oranžni s ★ novi kvadrati; na dnu seznam novih kvadratov v tej smeri. Razvrščeno po točkah (najprej novi) ali po razdalji.
- Klik na vrstico vstavi klicni znak in lokator v polje YA-CONTEST.

**Multibanda** (Večobsežno) — po vsaki zvezi se prikažejo višji pasovi tekmovanja s to postajo: že narejeni ali še za narediti, kje je aktivna (zdaj v klepetu ON4KST, baza podatkov EME/GHz, dnevniki prejšnjih tekmovanj v mapi dnevnikov) in točke (km IARU). Klik na pas za pripravo sporočila (privzeto «QSY 432.200?», ki ga lahko spremenite). **Invia in chat e crea gli sked** (Pošlji v klepet in ustvari skede) ga pošlje zasebno v klepet ON4KST in na seznam Sked doda vnos za vsak še nenarejen pas (prvi čez 3 minute, nato vsake 3); **Solo sked** (Samo sked) ne piše v klepet. Pasovi, ki jih postaja navaja v imenu v klepetu, so označeni z «dichiarata in chat» (navedeno v klepetu).

**MS / EME** — vpišite lokator korespondenta (ali izberite postajo v klepetu).

- Levo naslednji maksimumi glavnih meteorskih rojev (Kvadrantidi, Liridi, Eta Akvaridi, dnevni Arietidi in Zeta Perzeidi, Južni Delta Akvaridi, Perzeidi, Drakonidi, Orionidi, Leonidi, Geminidi, Ursidi), z datumom, izračunanim vsako leto iz sončeve longitude, in ZHR iz koledarja IMO (International Meteor Organization). Klik na roj, da ga izberete.
- V sredini, uro za uro, položaj radianta, gledano iz srednje točke zveze, in ocena izkoristka (v rumeni najboljše ure): radiant mora biti nad obzorjem, najbolje na srednji višini in ob strani glede na pot. Stran pove, v katero smer premakniti anteno za nekaj stopinj.
- Desno Luna (azimut in elevacija od vas in od korespondenta) in okna EME v naslednjih 48 urah, torej ko je Luna nad najmanjšo elevacijo (privzeto 5°) z obeh postaj. Položaj Lune prihaja iz LIVETROPOVHF (natančnost približno 0,3°). Zgoraj sta tudi Doppler vašega odmeva in Doppler s korespondentom ter **Sledi Luni**, s katerim ji sledi rotator programa YA-CONTEST (poglavje 10, «Rotatorji»).

### Panadapter v modulu VHF

Zavihek **Panadapter** (spodaj, poleg **Aircraft scatter**) prikazuje isti panadapter kot YA-CONTEST — spekter, slap, povečava, fiksna skala, barve, oznake iz clustra, klepet ON4KST (v vijolični) in skimmer — vendar na drugem zaslonu, skupaj s klepetom. **Stacca in una finestra** (Odcepi v okno) ga premakne v ločeno okno; ko ga zaprete, se vrne v zavihek.

- **SDR hkrati uporablja samo en program.** **Apri il panadapter** (Odpri panadapter) zahteva SDR od YA-CONTEST: tam se panadapter (in sprejem CW iz SDR) zapre in SDR se odpre v modulu. Če panadapter znova odprete v YA-CONTEST, modul zapre svojega in SDR se vrne v glavni program; ob zaprtju modula je SDR spet prost. Če želite SDR vedno obdržati v glavnem programu, odstranite kljukico pri **Panadapter nel modulo VHF** (Panadapter v modulu VHF) v **Impostazioni › Radio, keyer e audio… › Panadapter** (Nastavitve › Radio, keyer in zvok… › Panadapter): modul dobi zavrnitev z razlogom.
- **Vir in nastavitve** (SDRplay, IC-7610, TCI ali ExtIO, ojačanja, transverter, IF izhod postaje, premik in inverzija pri IC-7610, kanali in prag skimmerja) ostanejo tiste iz YA-CONTEST: modul jih prejme prek povezave. V modulu se izberejo samo hitrost slapa, povprečenje, barve, skala, spoti in skimmer.
- **Klike izvede YA-CONTEST**: klik = QSY, desni klik = split (TX na kliknjeni frekvenci; desni klik na rdečo črto = split izklopljen), klik na oznako = QSY in klicni znak v polje kot v band map. Veljajo ista pravila kot v glavnem programu: brez oddajanja v segmentih svetilnikov, brez ukazov med oddajanjem.
- **Skimmerja CW in RTTY**: tečeta v modulu na I/Q, ki ga modul prejema, vsak s svojim poljem; klicni znaki gredo v band map YA-CONTEST (SKM, svetilniki v jantarni barvi) in se vrnejo na panadapter kot oznake.

**IC-7610 nad 50 MHz.** IC-7610 sprejema do 60 MHz (KV in 6 m). Od 4 m navzgor (70, 144, 432 MHz…) je potreben transverter radia (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…**, Nastavitve › Radio, keyer in zvok… › Transverter › Tabela po pasovih…): skala tedaj prikaže pravo frekvenco (MF + oscilator) in kliki se vrnejo na MF. Če transverter manjka ali njegov oscilator ne prenese pasu v pokritost radia, se namesto skale prikaže opozorilo «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 nad 50 MHz: za pas … je potreben transverter) z gumbom **Apri le impostazioni…** (Odpri nastavitve…; odpre zavihek Transverter v YA-CONTEST); skimmer se ustavi, dokler skala ni prava. Isto pravilo velja v panadapterju YA-CONTEST.
