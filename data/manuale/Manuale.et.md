# YA-CONTEST - Kasutusjuhend

## 1. Mis on YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") on raadioamatööride HF- ja VHF-võistluste logiprogramm (logger), mille on kirjutanud IC8TEM. See töötab Windowsis (Windows 7 SP1-st kuni Windows 11-ni), Linuxis ja macOS-is ning on kirjutatud C#-is .NET 8 ja Avaloniaga. See on vaba tarkvara: GNU General Public License v3.0 või uuem.

Programmil on **üks aken**, mis kohandub ekraaniga: 1024×768 sülearvutist kuni 1920×1080 ja suurema monitorini. Aknas on logi, kutsungi väli koos kontrollnumbriga, makrod F1–F12, check partial, tulemus, klaster, kaart, RTTY ja CW vastuvõetud tekst koos koskvaatega (waterfall) ning WAE QTC-paneel.

Mida see lühidalt teeb:

| Osa | Mis seal on |
|---|---|
| Võistlused | 435 võistluse kirjeldust kaustas `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE koos QTC-ga, RTTY-võistlused, VHF IARU ja ARI, QSO party…); importida saab ka N1MM-i UDC-kirjeldusi |
| Tulemus | reaalajas: kordused, kordajad, kutsungi olek igal sagedusalal, kaugused ja asimuut, tempo (rate), ODX |
| Sisestus | ESM Enter nagu N1MM-is või CT/QARTesti stiil, check partial (Master.dta, MASTER.SCP), N+1, call history, lokaatorid, kontrollnumbri kontroll enne salvestamist |
| Transiiver | CAT Hamlibiga (COM/USB-port sisemise sillaga või rigctld), võrgutransiiverid Icom ja Kenwood TS-890/TS-990 LAN-heliga, PTT, TUNE |
| CW | WinKeyer, DTR/RTS-liinid, helitoon või CW üle CAT-i; CW-dekooder horisontaalse koskvaatega ja DeepCW; CW-klaviatuur |
| RTTY | vastuvõtt IonoTTY mootoriga (dekoodrid A, B ja C = DeepRTTY), vertikaalne koskvaade nagu MMTTY-s, AFC, ATC, ühe tooni mute, Repeat Match; saatmine AFSK või FSK |
| SSB | WAV-häälsõnumid, töödeldud nagu WavPTT-s (helitugevus, filter, kompressor), tähthaaval kokku pandud hääl, TCI |
| Välisseadmed | võimendid (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotaatorid (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Võrk | telneti klaster skimmeritega, UDP nagu N1MM-is, WSJT-X/JTDX/MSHV, veebitulemus, Club Log, QRZ.com, mitu operaatorit koos interlockiga |
| Eksport | Cabrillo 3, ADIF, EDI (üks fail sagedusala kohta), CSV, QSL-sildid, kokkuvõte; Cabrillo, ADIF ja EDI import |
| Logi turvalisus | iga QSO kirjutatakse kohe kettale, tagasivõtmine, varukoopia kausta |

**Peamised tänuavaldused.** RTTY mootor: OK2ZAW IonoTTY (GPL-3). Dekooder C: e04 DeepRTTY. CW-dekooder: IZ0JNY CWKey (GPL-3), kaasarendaja IC8TEM; e04 DeepCW (MIT) koos ONNX Runtime'iga. CAT ja rotaatorid: Hamlib (LGPL). Rotaatorite protokollid ja CALL3 IC8TEM-i YA-ROT-ist. Icom üle võrgu: üle võetud wfview'st. Riigid: AD1C cty.dat. CQ- ja ITU-tsoonide piirid: HB9HIL (MIT). Kasutajaliides: Avalonia; fondid Inter ja Roboto Mono. Inspiratsioon: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). Täielik loetelu on 19. peatükis.

> ⚠ Tähelepanu: Võistluste nimekirjas märgiga «da verificare» (kontrollimisel) tähistatud võistluste reegleid tuleb enne võistlust võrrelda ametliku juhendiga.

## 2. Paigaldamine ja esimene käivitamine

### Paketid

.NET-i pole vaja paigaldada: igas paketis on juba kõik olemas.

| Pakett | Süsteem | Märkused |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64-bitine | Hamlib kaasas, koos DeepCW-ga |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64-bitine | sama paketi paigaldusprogramm |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32-bitine | Hamlib kaasas, koos DeepCW-ga |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib kaasas, koos DeepCW-ga |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 ja uuemad, 32-bitine | .NET 6, Hamlib kaasas, **ilma DeepCW-ta**. Internetiühendused kasutavad TLS 1.2: Windows 7-s proovimata |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 ja uuemad | sama paketi paigaldusprogramm. Internetiühendused kasutavad TLS 1.2: Windows 7-s proovimata |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 ja uuemad, 64-bitine | .NET 6, Hamlib kaasas, **ilma DeepCW-ta**. Internetiühendused kasutavad TLS 1.2: Windows 7-s proovimata |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64-bitine | Hamlib paketist `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib paketist `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib paketist `libhamlib4`, **ilma DeepCW-ta** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **ilma DeepCW-ta** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib Homebrew'st; rakendus pole allkirjastatud |

Paketid asuvad projekti GitHubi lehel *Releases*.

**Windows.** Zip-failiga: pakkige kaust lahti ja käivitage `YA-CONTEST.exe`. Paigaldusprogrammiga: järgige lehti (itaalia, inglise või hispaania keeles); saate valida töölaua ikooni. Paigaldusprogramm küsib administraatori õigusi või paigaldab ainult teile.

**Windowsi hoiatus esimesel paigaldamisel.** YA-CONTESTi Windowsi versioonil pole tasulist digiallkirja. Esimesel korral võib Windows näidata teadet «Windows kaitses teie arvutit» koos märkega «tundmatu väljaandja». Laadige programm alla ainult ametlikult lehelt `https://github.com/ic8tem/YA-CONTEST/releases`. Kui saite selle sealt, vajutage **Lisateave** ja seejärel **Käivita ikkagi**. Et olla kindel, et fail on sama, mis avaldati, avage faili kaustas käsuviip ja kirjutage `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: number peab olema sama mis samal lehel olevas failis `SHA256SUMS.txt` faili nime kõrval. Kui see erineb, ärge faili avage ja laadige see uuesti alla.

**Linux.** Pakkige lahti ja käivitage `./YA-CONTEST`. Transiiveri jaoks on vaja paketti `libhamlib4`; jadaportide jaoks peab teie kasutaja kuuluma gruppi `dialout`.

**macOS.** Pakkige lahti; rakendus pole allkirjastatud, seetõttu küsib süsteem esimesel avamisel kinnitust. Hamlib paigaldatakse Homebrew'ga. `.dmg` → YA-CONTEST.app → `/Applications`.

### Andmekaustad

Seaded, logid ja andmebaasid ei asu programmi kaustas, vaid profiili kaustas:

| Süsteem | Profiili kaust |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux ja macOS | `~/.config/YA-CONTEST` |
| Kaasaskantav versioon | `profilo` programmi kaustas |

Profiili kaustas:

| Fail või kaust | Sisu |
|---|---|
| `impostazioni.json` | kõik seaded |
| `impostazioni.buona.json` | viimasel õnnestunud käivitusel tehtud seadete koopia: seda kasutatakse ise, kui fail rikneb |
| `impostazioni.illeggibile-DATA.json` | rikutud fail, kõrvale pandud |
| `edi-scritti.json` | selle abil tuntakse ära käsitsi muudetud EDI-failid |
| `log` | logid (`.yalog`) ja päeva dekodeeritud tekst (`decodifica_AAAAMMGG.txt`) |
| `dati` | andmebaasid: Master.dta, MASTER.SCP, call history, CALL3, VHF-failid |
| `voce` | salvestatud tähed ja numbrid kokkupandud hääle jaoks |
| `WAV` | häälsõnumite failid |
| `contest` | imporditud võistluste kirjeldused (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | allalaaditud cty.dat (on programmi omast eelistatud) |
| `regolamenti.json` | juhendite viimase kontrolli tulemus |
| `eccezioni-nominativi.txt` | riigid, mille olete kutsungitele ise määranud («… è di…» (… on riigist…), 5. peatükk) |

**Kaasaskantav versioon.** Paketis on fail `portable.txt.esempio`. Nimetage see ümber failiks `portable.txt`: sellest hetkest asuvad seaded ja logid programmi kõrval kaustas `profilo`, näiteks USB-mälupulgal. Paigaldusprogramm faili `portable.txt` ei kopeeri.

### Esimene käivitamine

1. Esimesel korral avaneb igas arvutis **Bande di questa postazione** (Selle töökoha sagedusalad): märkige need, mida saate siit kasutada. Seejärel avaneb uue paigalduse korral **Verifica guidata** (Juhendatud kontroll): see kontrollib samm-sammult kutsungit, transiiverit, saatmist, heli ja muud (15. peatükk). Kui olete selle välja lülitanud ja kutsung puudub, avaneb aken **Stazione** (Jaam): kirjutage kutsung ja lokaator.
2. **File › Nuovo contest…** (Fail › Uus võistlus…): valige võistlus (4. peatükk).
3. **Impostazioni › Radio, keyer e audio…** (Seaded › Transiiver, manipulaator ja heli…): transiiveri ühendus, PTT, CW, RTTY, heli.
4. **Impostazioni › Rete…** (Seaded › Võrk…): klaster, UDP, veebitulemus.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Seaded › Andmebaasid › Laadi alla uuendatud cty.dat ja MASTER.SCP).
6. Kõne (fone) jaoks: **Impostazioni › Macro e messaggi vocali…** (Seaded › Makrod ja häälsõnumid…).

### Andmebaaside uuendamine

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** laadib `cty.dat` alla saidilt country-files.com (AD1C) ja `MASTER.SCP` saidilt supercheckpartial.com. Failid lähevad profiili; programm loeb need kohe uuesti sisse, ka võistluse ajal: riigid ja punktid arvutatakse ümber ning avatud logi jääb nii, nagu on, koos oma tagasivõtmisega. Alumise riba teade ütleb, mida uuendati. Riigid, mille olete ise parandanud («… è di…» (… on riigist…)), jäävad alles.

**Programmi uuendused.** Igal käivitamisel (15 sekundi pärast) ja seejärel iga 6 tunni järel kontrollib YA-CONTEST GitHubist, kas on uuem versioon. Vaikimisi teeb see kõik ise ja **mitte kunagi võistluse ajal**: võistluse ajal ei otsi ega laadi see midagi alla, vaid ootab lõppu (**Controlla adesso** (Kontrolli kohe) töötab alati). Seejärel laadib see uue versiooni taustal alla, kontrollib, et fail on avaldatuga identne (GitHubi teatatud SHA-256), annab sellest teada kirjaga all ja paigaldab selle **programmi sulgemisel**; järgmisel korral avaneb see juba uuendatuna. Kui avatud logi võistlus käib või viimasest QSO-st on möödas vähem kui tund, ei paigalda see midagi ja ootab järgmist sulgemist. Sama kehtib siis, kui lülitate arvutit välja. Kui samast kaustast on avatud veel üks YA-CONTESTi koopia või teie avatud VHF moodul, ootab uuendus järgmist sulgemist: sel juhul sulgege moodul enne programmi. Programmi enda avatud moodul sulgub ise. Logi, seaded ja kaasaskantav profiil jäävad alles. Samad valikud on jaotises **Impostazioni › Rete… › Aggiornamento automatico** (Seaded › Võrk… › Automaatne uuendamine), koos paigalduse tüübi ja viimase kontrolli kuupäevaga. Uuendamise viis sõltub sellest, kuidas te programmi paigaldasite:

| Paigaldus | Kuidas uueneb |
|---|---|
| Windows paigaldusfailiga | Sulgemisel käivitub uus paigaldusfail vaikselt (kui paigaldasite kõigile kasutajatele, küsib Windows administraatori luba). |
| Linux .deb-paketiga | apt-iga nagu ülejäänud süsteem: pakett lisab ise YA-CONTESTi allkirjastatud hoidla, nii et uuendus tuleb **Aggiornamenti software** (Tarkvarauuendused) kaudu või käsuga `sudo apt update && sudo apt upgrade`. Süsteemi automaatsed uuendused (unattended-upgrades) seda ei puuduta, nii et see ei muutu keset võistlust. Lisaks teeb seda programm: laadib uue paketi alla ja paigaldab selle sulgemisel; süsteem küsib parooli. Kui apt on selle juba uuendanud, ei küsi see midagi. |
| Linux: `.rpm`, Arch, Slackware | Programm laadib uue paketi alla ja paigaldab selle sulgemisel; süsteem küsib parooli. |
| Kaasaskantav kaust (Windowsi zip, Linuxi tar.gz, macOS-i zip), `.AppImage`, `YA-CONTEST.app` | Sulgemisel asendab uus versioon vana: teie enda faile (profiil, portable.txt, logid) ei puudutata. Kui midagi läheb valesti, taastub ise eelmine versioon. `.AppImage` ja `YA-CONTEST.app` puhul jääb vana versioon kõrvale, nimega, mille lõpus on `.vecchio`, kuni uus on avanenud: kui uus ei käivitu, kustutage see ja eemaldage vana nimest `.vecchio`. Kaust peab olema kirjutatav; kui ei ole, avaneb väljalaske leht. |

**Kui kaua see kestab.** Failide vahetamine on tavaliselt sekundite küsimus; aeglases või koormatud arvutis võib see kesta paar minutit. Kui teete vahepeal YA-CONTESTil topeltklõpsu, ei avane see kohe: see ootab lõppu ja avaneb ise, ainult üks kord.

**Kui uuendamine katkeb** (voolukatkestus, viirusetõrje), olgu kausta või Windowsi paigaldusprogrammi puhul, taastab YA-CONTEST esimesel käivitamisel eelmise versiooni, avaneb uuesti ja teatab sellest. Kui see aga ei avane, leiate programmi kaustast faili `RIPRISTINA-YA-CONTEST.cmd` (Linuxis ja Macis `ripristina-ya-contest.sh`): tehke sellel topeltklõps ja eelmine versioon tuleb tagasi. Fail on olemas ainult seni, kuni uus versioon on korralikult avanenud. Paigaldusprogrammi puhul taastab Windows eelmise versiooni ka ise, kui järgmine kord sisse logite; kui paigaldasite kõigile kasutajatele, võib see küsida administraatori luba.

> ℹ Märkus: kui Windowsi failitees on rõhumärgiga täht (näiteks kasutaja «Nicolò»), siis kuni versioonini 0.9.9 automaatne uuendus ei paigaldunud: laadige see versioon alla käsitsi, järgmised tulevad ise.

**Aiuto › Aggiornamenti del programma** (Abi › Programmi uuendused) sisaldab: **Controlla adesso** (Kontrolli kohe); **Installa ora l'aggiornamento scaricato (e riapri)** (Paigalda allalaaditud uuendus kohe (ja ava uuesti)); **Torna alla versione precedente…** (Naase eelmisele versioonile…); **Controllo automatico all'avvio e ogni 6 ore** (Automaatne kontroll käivitamisel ja iga 6 tunni järel) jah/ei; **Scarica da solo e installa alla chiusura** (Laadi ise alla ja paigalda sulgemisel) jah/ei (valikuga «ei» avaneb aken, mis küsib: **Installa ora e riapri** (Paigalda kohe ja ava uuesti), **Alla chiusura** (Sulgemisel), **Più tardi** (Hiljem), **Salta questa versione** (Jäta see versioon vahele)); **Anche le versioni di prova** (Ka testversioonid) jah/ei (valikuga «ei» tulevad ainult ametlikud versioonid).

**Eelmisele versioonile naasmine.** Kui uus versioon teile ei sobi, laadib **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Abi › Programmi uuendused › Naase eelmisele versioonile…) alla selle, mis teil enne oli, kontrollib seda ja paneb selle tagasi; logi ja seaded jäävad alles. Kõrvale jäetud versioon ise enam ei paigaldu: programm ootab järgmist. Vaja on internetti ja versioonist 0.9.5 allapoole ei minda. Kui olete uue versiooniga logisid avanud, tehke neist enne koopia. Linuxi pakettide korral laadib programm faili alla ja annab käsu, mille peate kirjutama.

**Linuxi paketid.** Parooli küsib süsteem (polkit, käsk `pkexec`), mitte YA-CONTEST. Kui loobute, kui parool on vale või kui süsteem on hõivatud, jääb eelmine versioon alles ja programm teatab sellest üks kord; seda versiooni ise uuesti ei pakuta. Jaotisest **Impostazioni › Rete… › Aggiornamento automatico** (Seaded › Võrk… › Automaatne uuendamine) leiate põhjuse ja käsitsi antava käsu; uuesti proovimiseks: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Abi › Programmi uuendused › Kontrolli kohe). Kui `pkexec` puudub, laaditakse pakett alla ja paigaldate selle ise selle käsuga. Kus pakette nii paigaldada ei saa (näiteks Fedora Silverblue), avaneb väljalaske leht.

> ℹ Märkus: `.rpm`-i, Archi ja Slackware'i puhul töötab automaatne uuendamine alates versioonist, mis seda sisaldab: selle paigaldate käsitsi, järgmised tulevad ise. Linuxi pakettide paigaldamist programmist pole veel päris süsteemides proovitud.

Paigaldamiseks Linuxis apt-iga (ainult üks kord; edaspidi tulevad uuendused ise):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Või laadige väljalaske lehelt alla `ya-contest_<versione>_amd64.deb` ja paigaldage see käsuga `sudo apt install ./ya-contest_<versione>_amd64.deb`: hoidla lisatakse esimesel korral ise; kui te selle hiljem eemaldate, ei tule see tagasi. Käsud on `ya-contest` ja `ya-contest-vhf` ning kaks kirjet on rakenduste menüüs (Raadioamatöörid). Kõige eemaldamiseks: `sudo apt purge ya-contest`.

**Kaasasolevad andmebaasid.** Pakett sisaldab juba faile `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (UKV lokaatorid) ja `vhfdb_eme_ghz.txt` (EME ja GHz) programmi kaustas `data/db`: check partial, N+1 ja lokaatorid töötavad kohe. `vhf.csv` ja `MasterVHF.dta` pärinevad IARU 1. piirkonna Euroopa VHF-võistluste andmebaasist. Sama nimega fail profiili kaustas `dati` asendab kaasasoleva. Esimesel käivitamisel ja seejärel iga 7 päeva järel laadib programm ise alla uuendatud `cty.dat` ja `MASTER.SCP` (vaikselt; teade ilmub ainult siis, kui on midagi uut). IARU roboti UKV lokaatoreid ei laadita ise alla, sest sait ei luba seda programmidele: alles jääb kaasasolev koopia, kuni panete uue kausta `dati`. Kui check partial ei leia ühtki andmebaasi, ilmub paneelile hoiatus koos lahendusega.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Seaded › Andmebaasid › Ava andmebaaside kaust…) avab kausta `dati`. Sinna saate käsitsi kopeerida:

| Fail | Kasutus |
|---|---|
| `*.dta` (Master.dta) | check partial; fail, mille nimes on «VHF», loetakse VHF-andmebaasiks |
| `*.scp` (MASTER.SCP) | check partial ja N+1; RTTY dekooder C kasutab seda kutsungite parandamiseks |
| `*history*.txt` | call history: kutsungi juba teadaolev kontrollnumber. Kui nimi algab võistluse koodiga (nt `CQWWCW_history.txt`), kehtib see ainult selle võistluse jaoks |
| `CALL3*` | kutsungite lokaatorid (VHF) |
| `*VHF*.csv` | kutsungite lokaatorid (VHF) |
| `*EME*.txt` | EME-jaamade lokaatorid |
| `groups.json`, `dxcc_matches_one_iota.json` | ametlik IOTA nimekiri: grupi nimi, viite kontroll, pakutav viide (vt allpool) |

Andmebaasid loetakse käivitamisel taustal; **Impostazioni › Banche dati › Ricarica le banche dati** (Seaded › Andmebaasid › Laadi andmebaasid uuesti) loeb need uuesti ilma taaskäivituseta.

**IOTA nimekiri.** Saidi iota-world.org ametlikud failid on mõeldud isiklikuks mitteäriliseks kasutamiseks, seega ei ole need paketis ja programm ei laadi neid ise alla. Laadige need ise alla iota-world.org lehelt **Downloads** (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…** (Seaded › Andmebaasid › IOTA nimekiri: iota-world.org Downloads leht…)): vaja on faile `groups.json` ja `dxcc_matches_one_iota.json`. Pange need kausta `dati` (**Elenco IOTA: apri la cartella dove metterlo…** (IOTA nimekiri: ava kaust, kuhu see panna…)) ja laadige andmebaasid uuesti. Kui need puuduvad, kuvatakse IOTA väljaga võistluse avamisel üks kord hoiatus koos lahendusega; programm töötab ikkagi, ainult ilma gruppide nimede ja viidete kontrollita.

## 3. Peaaken

Ülevalt alla:

| Ala | Mis seal on |
|---|---|
| Menüüriba | File, Modifica, Visualizza, Impostazioni, Aiuto (Fail, Muuda, Vaade, Seaded, Abi); paremal võistluse nimi, kutsung ja UTC-kell; selle kõrval vajaduse korral käimasolev paus, sagedusala ajad ja mahaloendus võistluse lõpuni (5. peatükk) |
| Transiiveri riba | sagedus, režiiminupp, RUN/S&P, TUNE, transiiveri olek; paremal need võistluse sagedusalad, mis on selle töökoha omade hulgas |
| Paneelide ala | logi, vastuvõetud tekst, QTC, check partial, punktid, klaster, kaart |
| Sisestusrida | kutsung, kontrollnumbri väljad, kolm inforida ning vajaduse korral hoiatused ja QSO-d «Da finire» (Pooleli); paremal makrod F1–F12 3 reas × 4 veerus |
| Olekuriba | QSO, punktid, kordajad, QTC, ODX, tempo; tulemus; võimendi; paremal saadetud tekst ja teated |

### Transiiveri riba

- **Sagedus** kHz-des, loetud transiiverist. Kui transiiver enam ei vasta, muutub see punaseks koos kirjaga «CAT perso» (CAT katkes) (10. peatükk). Selle kõrvale võib ilmuda punane «PTT non rilasciato: controlla la radio» (PTT pole vabastatud: kontrollige transiiverit) (10. peatükk). IC-9700 puhul, kui transiiveril on valitud SUB, ilmub alumisele reale **ascolto 432,200 ⇄** (kuulamine 432,200 ⇄): logi, numbrid ja rotaator jäävad MAIN-ile ning klõps vahetab need. Kui lõpus on «?», ei tea programm veel, kumb vastuvõtjatest sagedusala vahetas (10. peatükk).
- **Režiiminupp**. Klõps: järgmine režiim võistluse režiimide hulgast; HF-is läbitakse ka RTTY, kui võistlus seda ette ei näe (hoiatus tuletab meelde, et QSO-d annavad 0 punkti). Paremklõps: kõik režiimid (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). Režiim, mida juhend ei näe ette, on märgitud «non previsto dal regolamento: QSO a 0 punti» (juhendis ette nägemata: QSO 0 punkti): need QSO-d kordajaid ei anna ja jaama saab õiges režiimis uuesti töötada. Režiimil, mis pole lubatud ainult kasutataval sagedusalal, on kõrval kiri «solo un avviso» (ainult hoiatus): QSO salvestatakse ikkagi. FM ja AM loevad SSB-na.
- **RUN / S&P**. Klõps: lülitab ühelt teisele (ka Alt+U). RUN-režiimis on nupp kollane. HF-is vahetub see ka ise: F1 lülitab RUN-i ja kui keerate VFO CQ sageduselt ära, minnakse S&P-le. **Ctrl+Q** viib tagasi CQ sagedusele ja režiimile, RUN-is (5. peatükk).
- **TUNE**: kandesagedus häälestamiseks (10. peatükk). Häälestamise ajal muudab nupp värvi ja loeb sekundeid.
- **− 28 WPM +** (ainult CW-s, TUNE'i kõrval): CW kiirus hiirega, 1 WPM klõpsu kohta või hiirerattaga; PgUp / PgDn 2 võrra.
- **Jaama paneel** (valikuline): rida riba all, ainult kui on rotaator (10. peatükk, «Rotaatorid») või kaugtransiiver IP-TRX-CTRL-iga.
- **Transiiveri olek**: transiiveri nimi ja ühenduse olek, split, RIT, manipulaator ja CW-kiirus, rotaatori asimuut, võimalikud RTTY vead.
- **Võistluse sagedusalad** (paremal, kuni 10), selle töökoha omade hulgast (15. peatükk). Kasutusel olev sagedusala on esile tõstetud; kirjutatava kutsungi jaoks on teised sagedusalad värvitud: kordaja, uus, kordus (läbikriipsutatud). Klõps sagedusalal: QSY sellel sagedusalal praeguses režiimis viimati kasutatud sagedusele, muidu tüüpilisele sagedusele.

### Olekuriba

Vasakul: `QSO`, `Punti` (punktid), `Molt.` (kordajad), `QTC`, `ODX` (VHF), `Rate` (tempo) viimase 10 QSO põhjal; seejärel suurelt tulemus ja võimendi olek. Kui see on sees, on seal ka mürasummutus `NR 1,2 %` (kasutatud CPU; klõps = sisse/välja). Kui taasesitus on sees, on seal ka **↺ 30 s** (9. peatükk). Paremal: viimase saate tekst (`TX: …` või kõnes `▶ F1 …`) ja programmi teated, mis kaovad 8 sekundi pärast.

### Automaatne paigutus

Kui **Visualizza › Disposizione pannelli…** (Vaade › Paneelide paigutus…) on «automatica» (automaatne, vaikimisi), sõltub paigutus akna laiusest, mis on jagatud jaotises Caratteri e dimensione (Fondid ja suurus) valitud suurusega:

| Laius | Paigutus |
|---|---|
| alla 1200 px (kompaktne) | vasakul bandmap; siis logi, digirežiimides selle all vastuvõetud tekst; paremal sakid: Check, QTC, Punti, Mappa (Check, QTC, Punktid, Kaart) |
| 1200–1700 px (keskmine) | vasakul bandmap; logi, fikseeritud Check partial, sakid (Mappa, QTC, Punti) |
| üle 1700 px (lai) | vasakul bandmap; keskel logi, selle all kõrvuti vastuvõetud tekst ja QTC; paremal üleval Check ja all sakid (VHF-võistlustel kaardiga: suur kaart paremal üleval, Check ja Punti selle all sakkides) |

VHF-võistlustel on kaart valikuline: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Vaade › Kaart VHF-võistlustel: jah/ei — muuda) (vaikimisi jah).

Veergude vahel on eraldaja, mida hiirega lohistades saab veerge laiemaks või kitsamaks teha (band map, logi, check, punktid/kaart); valitud laiused jäävad alles, iga paigutuse jaoks.

Paneel **Testo ricevuto** (Vastuvõetud tekst) ilmub ainult digirežiimides (RTTY, PSK, FT8, FT4) ja CW-s sisselülitatud dekoodriga. Paneel **QTC** ilmub ainult QTC-ga võistlustel (WAE). Lokaatoritega võistlustel on kaart lokaatorite kaart. Lokaatorikaarti liigutatakse hiirega lohistades; hiireratas muudab suurendust (hiire all olev punkt jääb paigale); topeltklõps = taas teie lokaatori keskele. Klõps täpil näitab 15 sekundit QSO üksikasju: kutsung, aeg, sagedusala, režiim, saadetud ja vastuvõetud kontrollnumber, km, punktid ja boonus. Kaardi pealkirjas: **Etichette** (Sildid) (ruutude nimed, kui ruumi on) ja **Confini** (Piirid) (rannajooned ja riigipiirid, ka tsoonikaartidel); valikud jäävad alles. Valik **Stati USA** (USA osariigid) näitab 50 osariiki (Alaska ja Hawaii all kastis): rohelised on töötatud (vastuvõetud kontrollnumbri järgi), all loendur.

**Tulemuseriba.** Raadioriba all, suurelt: QSO-d, punktid, kordajad (kui võistlusel neid on), QTC-d ja tempo. Raadioribal raadio oleku kõrval: UKV-võistlustel **ODX** (kutsung ja km), tulemus riba paremas servas; KL-il **tulemus**. Logis näitab viimane veerg uusi kordajaid ja boonustega võistlustel (IAC: uus ruut) selle QSO-ga saadud boonust (nt «bonus +500 JN61»).

**Lubamatu režiim või sagedusala.** Kui juhend ei luba sellel sagedusalal režiimi, milles olete, ilmub väljade alla raamiga rida põhjusega, näiteks «⚠ 2 m FM: …». See on ainult hoiatus: QSO salvestatakse ikkagi. Kus FM on lubatud alates 10 GHz, seal nendel sagedusaladel ei hoiatata. Lülitatakse välja jaotises **Tasto Invio** (Enter-klahv) (15. peatükk).

**Võistluse lõpp.** Viimase 15 minuti jooksul on kella kõrval kiri «Fine fra 12 min» (Lõpuni 12 min), seejärel «GARA FINITA» (VÕISTLUS LÄBI). Hiljem peetud QSO-d jäävad logisse märkega «(dopo la fine)» (pärast lõppu) ja annavad 0 punkti. Nii on ainult seal, kus võistluse kuupäevad ja kestus on kindlad; algust saab parandada tegevustundide aknas (Ctrl+O). Lülitatakse välja jaotises **Tasto Invio** (Enter-klahv) (15. peatükk).

**Logi read.** Paremklõps logi real avab selle QSO muutmise akna (OK salvestab, Loobu jätab nii nagu oli; punktid arvutatakse igal juhul algusest uuesti). Paremklõps logi tühjal osal avab menüü, kus valida, mitu rida näha (kõik, viimased 5, 10, 15, 20), koos valitud QSO käskudega; **Ctrl+paremklõps** real avab selle just selle QSO jaoks. **Visualizza › Righe del log: … — cambia** (Vaade › Logi read: … — muuda) lülitab järjest: kõik, viimased 5, 10, 15, 20. Arvu korral võtab logi nende ridade kõrguse ja ülejäänud ruum läheb vastuvõetud tekstile ja koskvaatele.

### Kohandatud tsoonipaigutus

Aknas **Visualizza › Disposizione pannelli…** märkige **Personalizzata** (Kohandatud) ja valige igale paneelile tsoon:

| Tsoon | Asukoht |
|---|---|
| Sinistra (Vasak) | vasak veerg |
| Centro (Keskel) | keskosa ülemine pool |
| Centro in basso (Keskel all) | keskosa alumine pool |
| Destra in alto (Paremal üleval) | parem veerg, üleval |
| Destra in basso (Paremal all) | parem veerg, all |
| Nascosto (Peidetud) | paneel pole nähtav |

| Paneel | Vaikimisi tsoon |
|---|---|
| Log | Centro |
| Testo RTTY/CW (RTTY/CW tekst) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (Punktid) | Destra in basso |
| Cluster | Sinistra |
| Mappa (Kaart) | Destra in basso |

Mitu paneeli samas tsoonis muutuvad sakkideks. Tühi tsoon kaob; kui keskosa pole, võtab viimane veerg ülejäänud ruumi. Tsoonide vahelisi eraldajaid saab hiirega lohistada ja mõõdud säilivad käivituste vahel. **Ripristina le zone di serie** (Taasta vaikimisi tsoonid) taastab ülaltoodud tabeli.

> ℹ Märkus: Kui olete QTC pannud olekusse «Nascosto», toob Ctrl+Z WAE-s selle tagasi vaikimisi tsooni.

### Fondid ja suurus

**Visualizza › Caratteri e dimensione…** (Vaade › Fondid ja suurus…):

| Väli | Mida teeb |
|---|---|
| Interfaccia (Kasutajaliides) | menüüde, paneelide, nuppude ja akende font. Vaikimisi Inter (kaasas, läbikriipsutatud null); või süsteemi font |
| Spaziatura fissa (Fikseeritud laius) | kutsungite, kontrollnumbri väljade, logi ja vastuvõetud teksti font. Vaikimisi Roboto Mono (kaasas, läbikriipsutatud null) |
| Dimensione (Suurus) | 80, 90, 100, 110, 125, 140, 160 %: suurendab või vähendab kogu akent koos tekstiga |
| Anteprima (Eelvaade) | proovirida fikseeritud laiusega fondis |

Kasutajaliidese font rakendub täielikult järgmisel käivitamisel; suurus ja fikseeritud laiusega font kohe (mõned väljad järgmisel käivitamisel).

**Akna osade kaupa.** Üldiste väljade all on tabel, kus akna igal osal on oma rida: Logi, Bandmap ja cluster, Check partial, Vastuvõetud tekst (RTTY/CW), Punktid, QTC, Kaart ja Sisestusrida (kutsung, kontrollnumbri väljad ja nende all olevad inforead; klahvid F1–F12 mitte). Igaühe jaoks valige **font** («come il resto» (nagu ülejäänu) = üldine) ja **suurus** punktides, mis käib osa põhiteksti kohta (näiteks check partiali kutsungid või kutsungiväli); «auto» = vaikesuurus, sulgudes kirjas. Ülejäänud osa (pealkirjad, päised, väljad) kasvab või kahaneb proportsionaalselt, kaasa arvatud bandmapis joonistatud kutsungid ja kaardi kirjad. Eelvaade näitab valikut; **Ripristina** (Lähtesta) viib rea tagasi väärtusele «come il resto / auto», **Ripristina tutte le sezioni** (Lähtesta kõik osad) viib tagasi kõik. Valikud kehtivad kohe pärast OK-d, ilma taaskäivituseta, ja liituvad üldise Suurusega (%).

**Tema** (menüü Visualizza › Tema (Vaade › Teema)) valib ühe NBMODES-IC8TEM-i kuuest teemast: **Chiaro** (Hele), **Notte** (Öö), **Nero** (Must), **Pastello azzurro** (Pastelne sinine), **Malva** (Malva) ja **Scia meteorica** (Meteoorijälg) (Notte, Nero ja Scia meteorica on tumedad), või, pärast eraldusjoont, üks YA-CONTEST-i kolmest omaenda teemast, kõik tumedad ja mõeldud pikkadeks seanssideks: **Arancione** (Oranž: soe pruun taust, juhtelemendid oranžid, hoiatused kuldkollased), **Verde** (Roheline: tumeroheline konsool, teise seeria kordajad laimirohelised) ja **Rosso** (Punane: peaaegu must taust punaste aktsentidega, vähe sinist valgust: sobib ööks). Kolmes teemas jäävad olekuvärvid eristatavaks: uus kutsung helesinine (Rossos kahvatu kuldne), uus kordaja punane, duplikaat hall ja läbi kriipsutatud. Täpp märgib kasutusel olevat teemat; muudatus kehtib kohe, ilma taaskäivituseta, ka band mapi, kaartide ja dialoogiakende puhul, ning jääb salvestatuks. Vaikimisi on teema Notte; kes kasutas vana tumedat teemat, leiab Notte, kes heledat, leiab Chiaro.

### Paneelid

**Log** (Logi). Veerud: UTC, Banda, Modo, Nominativo (Sagedusala, Režiim, Kutsung; kordustel «(dupe)»), Inviato (Saadetud), seejärel üks vastuvõetud väli veeru kohta võistluse siltidega, Pt (punktid) ja Molt. (uued kordajad; «×2», «×3», kui QSO annab neid rohkem kui ühe). Veerus Banda märgib «⚠» QSO-d, mis peeti katkenud CAT-iga; «(da completare)» (täiendada) QSO-d, mis salvestati puuduliku kontrollnumbriga; «(dopo la fine)» (pärast lõppu) QSO-d, mis peeti pärast võistluse lõppu ja annab 0 punkti; «(loc. non confermato)» (lok. kinnitamata) programmi pakutud lokaatorit, mida pole kuuldud. Topeltklõps real: QSO muutmine. Paremklõps real: sama. Del: kustutab valitud QSO pärast küsimust. Muud valikud, nende hulgas **Locatore confermato** (Lokaator kinnitatud) ja **… è di…** (… on riigist…; õige riik, 5. peatükk), avab Ctrl+paremklõps real. Pärast logil klõpsamist piisab kirjutamisest: tähed, numbrid ja Enter lähevad tagasi kutsungi välja.

**Check partial.** Neli rühma: MASTER.SCP/Master.dta kutsungid, mis sisaldavad kirjutatut (täpne vaste värviga), **N+1** (kutsungid, mis erinevad ühe märgi võrra, järjestatud režiimile tüüpilise vea järgi), **Nel log** (Logis; viimased sarnaste kutsungitega QSO-d; praeguse sagedusala omad hallid), **Call history / locatore** (Call history / lokaator). Klõps kutsungil: see läheb kutsungi välja.

**Kordajad sagedusalade ja režiimide kaupa** (**Visualizza › Moltiplicatori per banda e per modo…** (Vaade › Kordajad sagedusalade ja režiimide kaupa…) või **Ctrl+M**): aken, kus igal kordajatüübil (riik, tsoon, IOTA, provints…) on oma tabel; iga töötatud väärtuse juures linnuke nende sagedusalade ja režiimide (CW, SSB, DIG) veerus, kus olete selle juba töötanud, ja all kogusummad. Kus kordaja loeb sagedusala **ja** režiimi kaupa, on sagedusala lahtris režiimide tähed: **C** = CW, **S** = SSB, **R** = RTTY (**D** = digirežiimid, kui võistlus lubab neid mitut); täidetud = tehtud, tuhm = puudub. Hiirega üle liikudes saab selle lugeda täies pikkuses. Tähed on ka ARI DX-is (C, S, R), kus kordaja loeb siiski ainult üks kord sagedusala kohta. See uueneb iga QSO järel ise; kast **Cerca** (Otsi) filtreerib (nt DL, 14, EU-031). Iga tabeli all on kokkuvõte: mitu olete töötanud mitmest võimalikust ja puuduvate loend, kui hulk on teada (provintsid, USA osariigid, sektsioonid ja võistluse muud loendid; CQ tsoonid 1–40 ja ITU tsoonid 1–90); IOTA puhul, kui ametlik nimekiri on laaditud, arv mandrite kaupa (EU, AF, AS, NA, OC, SA, AN). Sagedusalade kaupa loetavate kordajate puhul (näiteks SP DX RTTY powiat'id, 380 lühendit) on ka rida iga sagedusala kohta, «20 m: lavorati 12 su 380, mancano 368» (20 m: töötatud 12 / 380, puudu 368): klõps avab selle koos sellel sagedusalal puuduvate loendiga. Kaardil näitab valik **Isole IOTA** (IOTA saared) töötatud gruppe oranžilt kõigi nimekirja gruppide peal.

**Rate'i kulg** (**Visualizza › Andamento del rate…** (Vaade › Rate'i kulg…) või **Ctrl+R**): aken, mis uueneb ise pärast iga QSO-d (ja iga 30 sekundi järel, sest viimaste minutite rate muutub ka ilma uute QSO-deta). Duplikaadid ei loe.

- Üleval rate'id QSO-des tunnis: **viimased 10 QSO-d** ja **viimased 100 QSO-d** (nagu olekuribal: QSO-d jagatud ajaga nende vanimast kuni praeguseni), **viimased 60 minutit**, **viimased 10 minutit** ning võistluse **parimad 60 minutit** ja **parimad 10 minutit** koos kellaajaga, mil need lõppesid.
- Ülemine graafik: iga UTC tunni QSO-d, jaotatuna **sagedusala**, **režiimi** või **run / S&P** järgi (valik **Barre** (Tulbad)). Fikseeritud värvid, mida eristavad ka need, kes värve hästi ei näe; üle kaheksa sagedusala või režiimi lähevad viimased «altre» (muud) alla. Kui viite hiire tunni kohale, ilmuvad üksikasjad: QSO-d, punktid, uued kordajad, jaotus sagedusala/režiimi järgi, run ja S&P, kumulatiivsed väärtused ja, kui on, eelmine logi samal tunnil.
- Alumine graafik sama ajateljega: kumulatiivsed **QSO-d**, **QSO-de punktid** või **tulemus** (valik **Cumulato** (Kumulatiivne)). Punktiirjoon jätkub võistluse lõpuni viimase 60 minuti rate'iga.
- **Confronta con** (Võrdle): sama võistluse logi (tavaliselt eelmise aasta oma) logide kaustast või **Altro file…** (Muu fail…); see kuvatakse katkendjoonena, joondatuna tundide järgi algusest, koos kumulatiivsete QSO-de või punktidega. **Togli** (Eemalda) peidab selle.
- Tabelid **Per banda** (Sagedusala kaupa) ja **Per modo** (Režiimi kaupa): QSO-d, punktid, uued kordajad, osa kogusummast ja viimase tunni QSO-d.
- **Proiezione a fine contest** (Prognoos võistluse lõpuks): algus (esimese QSO täistund) ja lõpp (reeglite kestusest, kui määratlus seda annab), keskmine ja praegune rate, mitu QSO-d võistluse lõpus praeguse ja keskmise rate'iga ning hinnanguline tulemus praeguste kordajatega (tegelikult need veel kasvavad: see on ettevaatlik hinnang).
- **Obiettivo** (Eesmärk): kirjutage QSO-de või punktide arv; aken ütleb, mitu puudub ja milline rate on lõpuni vaja, võrreldes seda praegusega. Eesmärk jääb salvestatuks.

**Punteggio** (Tulemus). Tabel sagedusalade kaupa QSO-de, punktide ja iga kordajatüübi veeruga, seejärel kogusummad, tulemus, valem, (alates 50 MHz) veerud **Media pt** (Keskm. p) (punktid QSO kohta, juhendi arvutuse järgi) ja **Media km** (Keskm. km) (tegelik keskmine kaugus, ilma kordajate ja boonuspunktideta), kordused, tempo viimase 10 ja 100 QSO põhjal ning kestus.

**Bandmap e cluster** (Bandmap ja klaster). Praeguse sagedusala spotid (vaikimisi viimase 30 minuti omad) klõpsataval sagedusjoonlaual (11. peatükk).

**Mappa** (Kaart). Kolm vaadet, paneeli rippmenüüst: **Locatori (VHF)** (Lokaatorid), **Zone CQ** (CQ-tsoonid), **Zone ITU** (ITU-tsoonid). Algvaade sõltub võistlusest.

- Lokaatorid: töötatud ruudud rohelised, ringid 250, 500, 750 ja 1000 km kaugusel, joon iga QSO kohta (pikim, ODX, kollane), rotaatori sektor, otsitav jaam lilla ruudukesena, all kirjutatud ODX. Vaja on teie lokaatorit aknas Stazione (Jaam).
- Tsoonid: maailmakaart, kus töötatud tsoonid on rohelised ja jooksva kutsungi tsoon kollane; all «zone lavorate: n/40» (töötatud tsoonid; või n/90).

## 4. Võistluse avamine ja Cabrillo päis

### Uus võistlus

**File › Nuovo contest…** (Fail › Uus võistlus…) avab võistluste nimekirja. Kasti **Cerca** (Otsi) kirjutage osa nimest või Cabrillo koodist. See on tabel, üks rida võistluse kohta: **Data** (Kuupäev: järgmine toimumiskord), **Contest** (Võistlus), **Cabrillo / titolo EDI** (Cabrillo / EDI nimetus: nimi, mis kirjutatakse logifaili), **Modi** (Režiimid), **Bande** (Sagedusalad), **Ore** (Tunnid). Klõps veeru pealkirjal sorteerib, teine klõps pöörab järjestuse ümber; vaikimisi on järjestus kuupäeva järgi, tänasest edasi, ja valik jääb alles. Tavalises kirjas kuupäev on avaldatud kuupäev; **≈** tähendab, et see on arvutatud võistluse reegli järgi (nt «märtsi teine täispikk nädalavahetus») ja vajab kinnitamist; kaldkirjas on võistlused, mille kohta on teada ainult kuu («giorno da fissare» (päev määramata)), ja lõpus need, mille kohta on teada ainult juba möödunud toimumiskord. Kui hiir real peatada, ilmub juhendi tekst. Paremal valitakse ulatus (**Tutti** (Kõik), **HF**, **VHF / UHF / SHF**) ja kuupäevad (**Tutte le date** (Kõik kuupäevad), **Solo date accertate** (Ainult kinnitatud kuupäevad), **Prossimi 30 giorni** (Järgmised 30 päeva)). Võistlused, mis on reserveeritud teise riigi jaamadele või kus teie riigist punkte ei saa, on **hallid** ja põhjus on nime kõrval (nt «in classifica solo stazioni in Germania» (arvestuses ainult Saksamaa jaamad), «da fuori W/VE non si fanno punti» (väljaspool W/VE punkte ei saa)); riik tuleb kutsungist jaotises **Stazione** (Jaam). Neid saab endiselt valida.

Käivitamisel avab programm uuesti viimase võistluse ja viimase logi. Kui võistlus avatakse ilma määratud logita, on fail `CODICE_AAAA.yalog`. Kui seda logi ei leita (mälupulk, võrguketas või pilv pole veel valmis), jääb programm ootele ja küsib: **Riprova** (Proovi uuesti), **Scegli il log** (Vali logi) või **Comincia un log nuovo** (Alusta uut logi). Kui alustate uut logi, eelmist ei unustata: kui see jälle ilmub, pakub programm seda teile.

**Etappide või õhtutena peetavad võistlused.** Kui käivitamisel on avatud logi etapp lõppenud ja sama võistluse järgmine etapp käib või algab 6 tunni jooksul, avab programm ise uue logi samade andmetega ja teatab sellest. Eelmine logi jääb puutumata: leiate selle menüüst **File › Apri log…** (Fail › Ava logi…). Seda ei juhtu logiga, mille avasite ise viimase 24 tunni jooksul; mitme operaatori korral või kui kuupäevad pole kindlad, tuleb ainult hoiatus. Lülitatakse välja aknas **Dati e categoria** (Andmed ja kategooria), kirje **Contest a tappe** (Etappidega võistlused).

**Põhiandmed enne alustamist.** Kui võistlus on valitud nupuga **Avanti** (Edasi) või topeltklõpsuga, avaneb vorm andmetega, mis lähevad Cabrillosse või EDI-sse: kutsung, lokaator, tsoonid, võimsus, antenn, aadress, need andmed, mida see võistlus kontrollnumbris kasutab (provints, sektsioon, IOTA, liikmenumber), sagedusalad ja režiimid, nimi, e-post, klubi, operaatorid, kategooria või EDI sektsioon. Väljadel on juba selles võistluses viimati kasutatud väärtused või siis üldised; **Rimetti i dati di Impostazioni › Stazione** (Taasta andmed jaotisest Seaded › Jaam) toob tagasi üldised. Kutsungi muutmisel (nt EA8/IC8XYZ) arvutatakse tsoonid uuesti. Loodava faili nimi on näha lokaatori all. **Apri il contest** (Ava võistlus) loob logi; nupuga **Annulla** (Loobu) jääb avatuks eelmine. Kohe seejärel avaneb **Controlla i messaggi** (Kontrollige sõnumid üle) (6. peatükk).

**File › Apri log…** (Fail › Ava logi…) avab olemasoleva `.yalog`-logi: võistlus, kutsung, lokaator ja kategooria on jälle need, millega logi tehti, sest need on logisse kirjutatud.

Võistluse avamisel:

- kui praegune režiim pole võistluse režiimide hulgas, minnakse üle võistluse esimesele režiimile;
- kui sagedusala ei kuulu võistlusse, minnakse üle mõnele võistluse sagedusalale;
- kontrollnumbri väljad ja logi veerud järgivad juhendit;
- päise andmed ja kategooria taastatakse sellele võistlusele salvestatud väärtustele.

### Logifail

Logi `.yalog` on tekstifail, millele ainult lisatakse: iga sisestus, muudatus, kustutamine ja QTC on rida, mis kirjutatakse kohe kettale. Faili nimi on `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, näiteks `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` («/» asemel on «-»): sama võistluse kaks logi, üks kodust ja teine portatiivselt, on nime järgi eristatavad. Kui parandate avatud logis kutsungit või lokaatorit, muutub ka faili nimi (mitte mitme operaatori režiimis). Esimesel real on logi põhiandmed. Varasemate versioonidega tehtud logid säilitavad oma nime ja saavad andmed siis, kui need esimest korda avate. Kui arvuti välja lülitub, läheb kaotsi kõige rohkem pooleli olev QSO; pärast krahhi pooleli jäänud rida jäetakse uuesti lugemisel vahele. **File › Apri cartella dei log** (Fail › Ava logide kaust) avab kausta.

**Sama logi kaks korda avatud.** Kui logi on juba avatud teises YA-CONTESTi koopias, selles arvutis või mõnes teises võrgu arvutis, avaneb see siin **ainult lugemiseks**, punase ribaga üleval: saate seda vaadata ja eksportida, kuid mitte salvestada, parandada ega kustutada. Nii järjekorranumbrid ei kordu. Siit kirjutamiseks sulgege teine koopia ja vajutage ribal **Rileggi il log** (Loe logi uuesti). Ka ainult lugemiseks avatud koopias muudetud seadeid ei salvestata. Kui kaks koopiat on avatud eri logidega, salvestab kumbki ainult selle, mida te seal muutsite.

**Uuema versiooniga tehtud logi.** Alates versioonist 1.0 on igasse logisse kirjutatud, millise YA-CONTESTi versiooniga see tehti. Kui avate uuema versiooni logi, näiteks teises, uuendamata arvutis, teeb programm sellest enne logi kõrvale koopia `…_versione-1-2-0.copia-data-ora.yalog` ja teatab sellest siis üleval kollasel ribal koos koopia asukohaga. Võite kohe tööle hakata: andmeid, mida see versioon ei tunne, ei näidata, kuid QSO või QTC parandamisel jäävad need logisse alles. Iga logi ja versiooni kohta tehakse ainult üks koopia. Kui koopia ei õnnestu, ütleb riba põhjuse ja logi avaneb ikkagi. Hoiatus ilmub ainult siis, kui logi vorming on tõesti muutunud, mitte iga versiooniga; selle saab ära võtta jaotises **Impostazioni › Rete › Backup** (Seaded › Võrk › Varukoopia), kast **Log di una versione più nuova** (Uuema versiooni logi), kuid koopia tehakse igal juhul.

### Selle võistluse andmed ja kategooria

**Impostazioni › Dati e categoria di questo contest…** (Seaded › Selle võistluse andmed ja kategooria…) sisaldab Cabrillo, EDI ja veebitulemuse päist. Üleval on **Stazione in questo contest** (Jaam selles võistluses): kutsung ja lokaator, mida kasutatakse ainult selles võistluses (vaikimisi üldised **Impostazioni › Stazione** (Seaded › Jaam) alt; näiteks erikutsung või portatiivne lokaator). Raadioribal on sageduse ees avatud võistluse kutsung ja lokaator. Need on samad andmed mis vormil, mis avaneb enne uut võistlust, ja need **kuuluvad avatud logi juurde**: nende muutmine teisi logisid ei puuduta. Üldistega kattuvad andmed järgivad jaotist **Impostazioni › Stazione**, kui te seda muudate.

Kui vatte on rohkem kui valitud kategooria piir lubab, ütleb aken seda: «⚠ 1000 W superano il limite della categoria LOW (100 W): correggi la categoria o i watt, se è un errore.» (1000 W ületab kategooria LOW piiri (100 W): parandage kategooria või vatid, kui see on viga.) See on ainult hoiatus. Kui muudate võimsust, tsooni või provintsi siis, kui QSO-sid on juba peetud, ütleb teine hoiatus, mitmel neist on veel endine kontrollnumber: logi ise ei muutu.

| Väli | Mida teeb |
|---|---|
| Nome, Email, Club (Nimi, E-post, Klubi) | logi päis |
| Operatori (multi-op) (Operaatorid) | operaatorite kutsungid |
| Operatore (Operaator) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (Abi) | NON-ASSISTED, ASSISTED (kui kasutate klastrit, RBN-i või skimmerit) |
| Banda (Sagedusala) | ALL või üks sagedusala (ka VHF/UHF/SHF, nt 20M, 2M, 432) |
| Potenza (Võimsus) | HIGH, LOW, QRP (piirid on juhendis) |
| Modo (Režiim) | MIXED, CW, SSB, RTTY, DIGI, FM; ühe režiimiga võistlustel kehtib igal juhul võistluse režiim |
| Trasmettitori (Saatjad) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (Jaam) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (Aeg) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (ainult kui juhend neid ette näeb) |
| Progressivo (Järjekorranumber) | ainult loetav: läbiv või igal sagedusalal 001-st, vastavalt võistlusele ja kategooriale |
| Controllo della categoria (Kategooria kontroll) | **Prima dell'invio controlla i QSO fuori dalla categoria** (Kontrolli enne saatmist kategooriast välja jäävaid QSO-sid): vaikimisi sees, kehtib kõigile võistlustele. Kui see on sees, on Cabrillos deklareeritud tulemus teie kategooria oma; kui väljas, siis kogu logi oma (14. peatükk) |
| Promemoria d'invio (Saatmise meeldetuletus) | **All'avvio ricordami i log ancora da mandare** (Tuleta käivitamisel meelde logid, mis on veel saatmata): vaikimisi sees, kehtib kõigile võistlustele (14. peatükk) |
| Contest a tappe (Etappidega võistlused) | **All'avvio apri un log nuovo se ne comincia un'altra** (Ava käivitamisel uus logi, kui algab järgmine etapp): vaikimisi sees, kehtib kõigile etappide või õhtutena peetavatele võistlustele |

Kategooriat kasutatakse ka mitme operaatori režiimis saatmisreeglite valimiseks (12. peatükk). Overlay'ga **CLASSIC** (CQ WW ja CQ WPX) arvutab programm ise ka Classic-tulemuse tavalise kõrvale (5. peatükk, *Tegevustunnid ja pausid*); ilma sõnata CLASSIC kategoorias seda ei arvutata. Cabrillo sisaldab teie valitud kategooriat. IOTA-l juba salvestatud sõna DXPEDITION jääb alles.

**Jaama logi.** **File › Log di stazione** (Fail › Jaama logi) avab igapäevase logi väljaspool võistlusi: üksainus fail `STATION_log.yalog`, mis kunagi ei lõpe. Sellel pole tulemust, kordajaid ega kordusi. Sisestatakse kutsung, raportid, nimi, QTH ja märkused; väljade all on kirjas «Mai collegato» (Pole kunagi töötatud) või mitu korda ja millal olete selle jaamaga juba töötanud.

**File › Copia questo contest nel log di stazione** (Fail › Kopeeri see võistlus jaama logisse) lisab avatud võistluse QSO-d, jättes vahele need, mis seal juba on.

## 5. QSO-de sisestamine

### Kutsungi väli ja kontrollnumber

Kirjutage kutsung: kõik muutub ise suurtähtedeks. Alates 3 märgist ilmub väljade alla kolm rida:

1. riik, kontinent, CQ-tsoon, kaugus km-des ja asimuut;
2. **DOPPIO su questa banda** (KORDUS sellel sagedusalal; hall), või **Nuovo moltiplicatore: …** (Uus kordaja), või **Nuovo · n punti** (Uus · n punkti). Kutsung värvitakse nagu N1MM-is: **roheline**, kui see annab vähemalt kaks eri kordajat (nt CQ-tsoon ja maa), **punane**, kui see annab ühe, läbikriipsutatud, kui see on kordus;
3. kui QRZ.com on sees, nimi, linn, lokaator, QSL manager ja LoTW (13. peatükk).

Kontrollnumbri väljad muutuvad sõltuvalt võistlusest ja, kui juhend nii ette näeb, sõltuvalt kutsungist (nt W/VE või DX). Sisestusreal on kutsungi järel kõigepealt see, mida saadate: **RST tx** (saab muuta, näiteks segatud CW/SSB QSO-s) ning paksus kirjas **number** ja muud saadetavad andmed, kui võistlus neid nõuab; seejärel see, mida vastu võtate (**RST rx**, number, lokaator, kordaja). RST-väli täidetakse ise väärtusega 599 (kõnes 59) ja järgib režiimi vahetust: CW-lt SSB-le minnes saab 599-st 59 ja vastupidi (teie enda kirjutatud raport, mis pole 59/599, jääb alles). Programm pakub juba teadaolevat kontrollnumbrit selles järjekorras: **selle võistluse logi** (viimane QSO selle jaamaga), **call history** ning CQ- ja ITU-tsoonide jaoks **cty.dat**. Kui tsooni parandate, jääb teie väärtus. Liikuvate jaamade (/M, /MM, /AM, /R) asukohta logist uuesti ei pakuta. IARU HF-is saadavad ühingute jaamad lühendit (DARC, R1…): väli võtab selle ITU-tsooni asemel vastu ning DA0HQ-le ja teistele sarnastele tsooni ei pakuta. Programmi pakutud väärtus (logi, call history, tsoon, IOTA, lokaator) on **hall ja kursiivis**, kuni kinnitate selle väljal tühiku, Tabi või Enteriga või kirjutate üle: nii eristate kuuldut sellest, mida programm ootab. Logimine ei peatu; kui muudate kutsungit, siis kinnitamata väärtus uuendatakse või eemaldatakse.

**Väljade vahel liikumine.** Tühik või Tab: järgmine väli, läbides kõik: kutsung, RST tx, RST rx, number, lokaator. Shift+Tab: eelmine väli. Mõlemas raportis on juba valitud teine number: klahviga `2` saab 59-st 52. Kui eelistate minna kohe numbri juurde, lülitage jaotises **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Seaded › Transiiver, manipulaator ja heli… › Enter-klahv) sisse **Con Spazio: Salta i rapporti già scritti** (Tühikuga: Jäta juba kirjutatud raportid vahele); Tab läbib alati kõik väljad.

**Raporti muutmine.** Igalt väljalt viib **Alt+V** vastuvõetud raportile ja **Alt+Shift+V** saadetud raportile, teine number juba valitud; Enter, tühik või Tab viivad tagasi sinna, kus olite. Raporti lõppu võite kirjutada **s** (scatter), **a** (aurora) või **m** (multipath): `59s`.

**Jaama vahetamine.** Kui valite teise jaama (spoti, kutsungi vastuvõetud tekstist või check partialist), tühjendatakse rida ja alustatakse otsast; kui ainult parandate kutsungit, jääb juba kirjutatud kontrollnumber alles. Täielik, kuid veel salvestamata QSO ei lähe ühe klõpsuga kaotsi: esimesel korral ilmub «⚠ QSO con … completo ma non registrato» (QSO jaamaga … on täielik, kuid salvestamata) ja edasi minnakse alles siis, kui kordate sama käsku 5 sekundi jooksul.

**Lühendatud numbrid.** Kui **Numeri abbreviati** (Lühendatud numbrid) on sees (vaikimisi, 15. peatükk), võite järjekorranumbrisse kirjutada N = 9, T või O = 0, A = 1: «1TN» muutub kirjutamise ajal 109-ks. Logi salvestab numbrid.

### Vaba sisestus: kogu QSO ühel real

Kui eelistate kirjutada kõik ühele reale nagu TACLogis, lülitage jaotises **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Seaded › Transiiver, manipulaator ja heli… › Enter-klahv) sisse **Scrittura libera** (Vaba sisestus; vaikimisi väljas). Kirjutage kutsungi väljale osad mis tahes järjekorras, tühikuga eraldatult: `IK1ABC JN45OM 59R 014`. All on näha, kuhu iga osa läheb: oranžilt kahtlased, punaselt need, millest aru ei saadud.

- **Tühik** eraldab osad; **Tab** paneb need väljadele ja liigub sinna; **Enter** paneb iga osa oma väljale ja QSO jätkub nagu alati.
- Osa, millest aru ei saadud, jääb reale ja QSO-d ei salvestata, isegi mitte Ctrl+Enteriga. Parandamiseks kirjutage see osa uuesti.
- Kui mõni osa on kahtlane, on salvestamiseks vaja teist Enterit.

| Kirjutate | Tähendab |
|---|---|
| `59R` | vastuvõetud raport 59 |
| `59SR`, `59AR`, `59MR` | vastuvõetud raport scatteri, aurora või multipathi kaudu |
| `59SS`, `59AS`, `59MS` | saadetud raport scatteri, aurora või multipathi kaudu |
| `59S` | vastuvõetud raport scatteri kaudu; alla 5 GHz on see kahtlane, sest võib tähendada «saadetud» |
| `45` | number; kui see on raport, kirjutage `45R` |

### Enter: ESM või CT/QARTesti stiil

See valitakse jaotises **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Seaded › Transiiver, manipulaator ja heli… › Enter-klahv). Vaikimisi on ESM.

Selle sisse- ja väljalülitamiseks töö ajal on RUN-i kõrval nupp **ESM**: roheline = sees. Sisselülitatud ESM-iga on raam neil F-nuppudel, mis lähevad teele järgmise Enteriga. Töötab CW-s, RTTY-s ja kõnes.

**Automaatselt RUN-ist S&P-le** (ainult HF; lülitatakse välja valikuga **Run/S&P automatico** (Automaatne Run/S&P), 15. peatükk). F1 lülitab RUN-i ja jätab meelde CQ sageduse, ühe iga sagedusala kohta. Kui keerate VFO-d üle 300 Hz CW-s ja RTTY-s või üle 1 kHz kõnes, minnakse S&P-le; splitti ei arvestata. **Ctrl+Q** või klõps band mapi märgil **CQ** viib tagasi CQ sagedusele ja režiimile, RUN-is. Kui vahetate ise, nupuga või Alt+U-ga, otsustate teie, kuni vajutate uuesti F1. Kui sagedus muutub, automaatne CQ peatub.

**ESM (nagu N1MM-is)**, RUN-režiimis:

| Olukord | Enter teeb |
|---|---|
| kutsungi väli tühi | F1 (CQ) |
| korduv kutsung | nagu teistegi puhul: sageli pole teid uuesti kutsuja logis. Kui **Lavora i doppi in RUN** (Tööta RUN-is ka kordusi) on väljas (15. peatükk): klahv, millel on «QSO B4» (vaikimisi F7) |
| kontrollnumber puudulik | F5 + F2 (tema kutsung ja kontrollnumber) ja fookus järgmisele väljale |
| olete sellele kutsungile juba vastanud ja kursor on veel tühjal kontrollnumbril | F8 (AGN): palub korrata |
| nagu eespool, kuid lokaatoriga võistlusel puudub ainult lokaator või ainult number | «LOC?» või klahv, mille tekstis või sildil on «NR?» (vaikimisi F9): küsib ainult seda, mis puudub |
| kontrollnumber täielik | F3 (TU) ja salvestab QSO |
| kontrollnumber täielik, kuid parandasite kutsungit pärast vastust | F5 + F3 (õige kutsung ja TU) ja salvestab QSO |
| kirjutasite eelmise jaama peale teise jaama | F5 + F2 uuele jaamale; esimese kontrollnumber kustutatakse |

S&P-režiimis:

| Olukord | Enter teeb |
|---|---|
| kutsungi väli tühi | mitte midagi |
| kursor kutsungil | F4 (minu kutsung) iga kord, kui vajutate; kursor jääb sinna |
| kursor kontrollnumbril, mis on veel puudulik | F4 (minu kutsung) |
| kursor kontrollnumbril, mis on täielik (ka siis, kui ainult pakutud) | F2 (kontrollnumber) ja salvestab |
| Ctrl+Enter täieliku kontrollnumbriga | F2 (kontrollnumber) ja salvestab, igalt väljalt |

Kui jaam teile vastab, minge tühiku või Tabiga kontrollnumbrile. Pärast vastust minnakse seega edasi ainult teie otsusel ja programmi pakutud kontrollnumber ei salvesta ise midagi.

**VFO keeramine S&P-s** (ainult HF). Kui liigute ära jaamalt, mille kutsung on kirjutatud, kuid keda te pole veel kutsunud, eemaldatakse kutsung väljalt, et te ei salvestaks üht jaama teise sagedusele. See jääb band mapile sinna, kus oli, tuhmi märgiga «non chiamata» (kutsumata). Kui olete kontrollnumbri juba kirjutanud, ei puudutata midagi. Lülitatakse välja valikuga **Cambio di stazione in S&P** (Jaama vahetus S&P-s) (15. peatükk).

**Millal QSO logisse läheb.** QSO salvestatakse siis, kui seda lõpetav sõnum tõesti välja läheb. Kui see välja ei lähe (transiiver või port pole ühendatud, PTT pole valmis, saatmine pole lubatud, Esc enne algust), jäävad väljad täidetuks ja näete teadet «⚠ … non registrato, il messaggio non è partito» (… salvestamata, sõnumit ei saadetud): vajutage uuesti Enter või **Ctrl+Enter**, et igal juhul salvestada. Kui vajutate Esc, kui sõnum on juba eetris, on QSO logis ja programm teatab sellest. Kui saata pole midagi, salvestatakse kohe.

Kõnes on F5 + F2 kaks häälsõnumit üksteise järel, PTT sees.

**LOC? ja NR?** Kõnes, kui sõnumil pole WAV-faili või ükski klahv ei kanna nime «NR?», ei saadeta midagi ja hoiatus ütleb, et peate seda ise häälega küsima: «Manca il numero: chiedilo a voce» (Number puudub: küsige seda häälega). Et programm seda küsiks, valige WAV-fail ja kirjutage selle sildile `NR?`. CW-s ja RTTY-s saadetakse AGN, kui sõnum «LOC?» on tühi või kui ühelgi klahvil pole «NR?». Et saata alati AGN, lülitage välja **Manca un pezzo** (Mõni osa puudub) (15. peatükk).

**CT/QARTesti stiil**: Enter salvestab QSO, kui kontrollnumber on täielik; Ins = tema kutsung ja kontrollnumber; + (ka numbriklahvistikul) = F3 (TU) ja salvesta. Kui mõni väli puudub: «⚠ manca …: QSO non registrato» (puudub …: QSO salvestamata).

Klahv **Ins** saadab «tema kutsung + kontrollnumber» ka ESM-režiimis.

**«NR?» pärast salvestamist.** Kui kutsungi väli on tühi, kordavad F2, Ins ja teised järjekorranumbriga sõnumid viimati salvestatud QSO kontrollnumbrit koos selle numbriga (F1 ja F3 mitte). Kõnes näitab alumine riba numbrit, mida häälega korrata: «Ripeto 123 a …» (Kordan 123 jaamale …).

### Ootel kutsungid (Alt+A)

Olete RUN-is ja teid kutsub kaks jaama: kirjutage esimene kutsung ja vajutage **Alt+A** (või **Modifica › Metti in attesa il nominativo scritto** (Muuda › Pane kirjutatud kutsung ootele)). Kutsung läheb reale «In attesa» (Ootel), väli vabaneb ja töötate teisega. Kui QSO on salvestatud, läheb esimene ootel kutsung **ise väljale**: midagi ei saadeta, vastate ise Enteriga. Kehtib CW-s, SSB-s ja RTTY-s; CW-s ja RTTY-s saab teha ka **Ctrl + klõps** kutsungil vastuvõetud tekstis.

- **Klõps** ootel kutsungil: kohe väljale; **paremklõps**: eemaldatakse. Värvid on samad mis band mapil.
- Juba töötatud jaamad lisatakse hoiatusega; kui **Lavora i doppi in RUN** (Tööta RUN-is ka kordusi) on väljas (15. peatükk), siis neid ei lisata.
- Kui olete selle jaama kontrollnumbri juba kirjutanud, jääb kutsung väljale.
- Rida tühjeneb, kui muudate režiimi, liigute üle 1 kHz või lähete S&P-le.

**Üks ühine sõnum.** RTTY-s, kui keegi on ootel, saadab QSO-d lõpetav Enter F3 asemel ühe sõnumi, mis kutsub ka järgmist: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. CW-s juhtub see ainult siis, kui lülitate sisse **Nominativi in attesa in CW** (Ootel kutsungid CW-s) (15. peatükk): `DL1ABC TU NOW OK2XYZ 5NN 124`. Kõnes mitte kunagi.

**Pooleli QSO-d VHF-il.** Alates 50 MHz, kui olete jaamale juba vastanud või midagi vastu võtnud ja signaal kaob, paneb **Alt+A** selle väljade alla QSO-de **Da finire** (Pooleli) hulka. S&P-s läheb see sinna alati. Number vabaneb jälle: kui jaam uuesti kutsub, saab ta uue.

- **Klõps** kutsungil: sagedus, režiim ja see, mida olite vastu võtnud, lähevad oma kohale tagasi, ka need osad, millest programm aru ei saanud.
- **Paremklõps**: **Gira l'antenna a …°** (Pööra antenn suunda …°), tollasesse suunda, või **Togli dall'elenco** (Eemalda loendist). Antenn pöördub ainult siit.
- Näha on kuus; ülejäänud on valikus **altri … ▾** (veel … ▾).
- Loend jääb alles ka siis, kui sulgete programmi. Jaam kaob sealt, kui salvestate QSO sellel sagedusalal, ka siis, kui kutsungit parandati; kui võtate selle salvestuse tagasi, tuleb jaam loendisse tagasi, kuni logi on avatud. IAC-is rühmas näeb igaüks enda omi.

### Kontrollid enne salvestamist

Enne salvestamist kontrollib programm välju:

| Väli | Kontroll |
|---|---|
| Lokaator | 6 märki (või 8; 4, kus juhend lubab), kehtiv |
| 4-märgiline ruut | kui võistlus nõuab ruutu, siis kehtiv (nt JN61); kui nõutakse 6 märki, salvestatakse QSO ainult Ctrl+Enteriga ja see annab 0 punkti, kuni te selle täiendate. 50 MHz-l piisab väljaspool 1. regiooni asuvatele jaamadele 4 märgist |
| Järjekorranumber | ainult numbrid, kuni 5 |
| CQ-tsoon | 1–40 |
| ITU-tsoon | 1–90 (IARU HF-is ka ühingu lühend) |
| Loendiga väli | väärtus on lubatud loendis (provintsid, osariigid, sektsioonid…) |

UBA võistlustel (UBA DX, PSK63, Spring, ON Contest) ei blokeeri **UBA sektsioon, mida nimekirjas ei ole**: QSO salvestatakse nii, nagu kirjutatud, ja väljade all ilmub «⚠ sezione … non in elenco — accettata come scritta» (sektsioon … pole nimekirjas — aktsepteeritud nagu kirjutatud); QSO satub ka ülevaatamist vajavate QSO-de hulka (File › Verifica del regolamento (Fail › Reeglite kontroll)). «XXX» (mitteliikmed) on nimekirjas: hoiatust pole, kuid UBA DX-is ei loeta seda kordajaks. Belgia erikutsungid (OR, OS, OQ, OP0…) loetakse eraldi prefiksiks, arvutatuna nagu WPX-is (OR50UBA → OR50, OS0S → OS0).

Sama kehtib osariikide, provintside ja sektsioonide kohta ARRL-i võistlustel (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160-s, CQ WW RTTY-s, NAQP-s, North American Sprintis, RAC-is, Russian DX-is, Winter Field Day'l ja QSO party'del: loendis puuduv lühend salvestatakse nii, nagu kirjutatud, koos hoiatusega, kuid **ei anna kordajat**, kuni te selle parandate. Sama kohta tähistavad lühendid loevad üheks: PQ ja QC, PEI ja PE, NWT ja NT ning peaaegu kõikjal NL ja NF.

Kui väli ei sobi, QSO-d ei salvestata: teade ütleb, mis on valesti, ja fookus läheb sellele väljale. **Ctrl+Enter** salvestab siiski.

Kui **kontrollnumber on puudulik**, avab Ctrl+Enter akna «QSO incompleto» (Puudulik QSO): see ütleb, mis puudub ja et nii annab QSO 0 punkti. **Salvalo lo stesso (S)** (Salvesta ikkagi) paneb selle logisse märkega «(da completare)» (täiendada), **Non salvarlo (N)** (Ära salvesta) jätab selle kõrvale, Esc viib väljadele tagasi. Jaotises **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Seaded › Transiiver, manipulaator ja heli… › Puudulik QSO) saate valida **Salva e consuma il numero** (Salvesta ja kasuta number ära): salvestatakse kohe, küsimata. Kummalgi juhul ei saadeta midagi. Täiendamist vajav QSO ei muuda hiljem tehtud korralikku QSO-d korduseks; täiendamisel saab see punktid tagasi.

**Kahtlane kutsung.** Kui kutsungit andmebaasides pole, kuid mõni sarnane on, ilmub kohe, kui lõpetate kirjutamise (või lahkute väljalt), väljade alla «… non è nel database; forse …» (… pole andmebaasis; võib-olla …). See on ainult hoiatus: Enterit see ei peata.

**Tundmatu riik ja portatiivsed jaamad.** Väljade alla võib ilmuda ka «paese sconosciuto: controlla il nominativo» (tundmatu riik: kontrollige kutsungit), kui cty.dat seda ära ei tunne, ja «già collegato come IK1ABC alle 12:34» (juba töötatud kui IK1ABC kell 12:34), kui jaam on juba logis koos /P, /QRP, /M või /A-ga või ilma. Need lülitatakse välja jaotises **Tasto Invio** (Enter-klahv) (15. peatükk).

Seejärel tulevad **pehmed hoiatused**, mis nõuavad teist Enterit:

- lokaator erineb selle kutsungi jaoks teadaolevast (väljaspool VHF-võistlusi; VHF kohta vt allpool);
- järjekorranumber palju suurem kui viimase kahe tunni jooksul vastu võetud (vaja on vähemalt 10 QSO-d);
- sagedus väljaspool kõiki sagedusalasid («… kHz è fuori da ogni banda: nel log andrebbe nei …» (… kHz on väljaspool kõiki sagedusalasid: logis läheks see sagedusalale …)).
- võimatu raport (nt 95);
- pooleli jäänud kutsung (nt «IK8?»);

- IOTA: viide, mida nimekirjas ei ole, mis kuulub kutsungist erinevale DXCC maale või erineb sellest, mis on selle kutsungi kohta teada (logist, call historyst, klastri spotist või maast).

Esimese Enteri järel ilmub hoiatus (kollasena, tekstiga «Invio di nuovo per registrare», salvestamiseks vajutage uuesti Enter); teise Enteri järel QSO salvestatakse.

**VHF-võistlused: lokaatori kinnitamine.** Lokaatorivahetusega võistlustel (alates 50 MHz), kui vastuvõetud lokaator ei klapi sama jaamaga selles logis tehtud eelmise QSO, call history või andmebaaside (MasterVHF.dta, CALL3, EME/GHz, vhf.csv) omaga, ilmub enne salvestamist väike küsimus, näiteks «JN61FW atteso (call history): registro JN61FX?» (oodati JN61FW (call history): kas salvestada JN61FX?). **Enter** = Jah, QSO salvestatakse kirjutatud lokaatoriga; **Esc** = Ei, naasete lokaatori väljale seda parandama. Kui jaam on tuntud mitmes ruudus ja kirjutatud lokaator on üks neist, ei küsita midagi. Ebatavalisi kaugusi side ajal ei märgita, ainult reeglite kontrollis.

**Lokaator ja riik.** Kui selles ruudus pole selle riigi jaamu teada, ilmub väljade alla näiteks «JN41: qui non si conoscono stazioni DL» (JN41: siin pole teada ühtegi jaama prefiksiga DL). Enterit see ei peata; Kuu kaudu peetavatel võistlustel seda pole.

**Lokaator, mida pole kuuldud.** Kui salvestate siis, kui lokaator on veel hall, seega programmi pakutud, jääb QSO-le märge «(loc. non confermato)» (lok. kinnitamata). Kinnitamiseks läbige väli enne salvestamist tühiku, Tabi või Enteriga; hiljem kasutage **Locatore confermato** (Lokaator kinnitatud; Ctrl+paremklõps QSO-l) või eemaldage märge aknas **Modifica QSO** (QSO muutmine). Märge jääb teie logisse: saadetavatesse failidesse see ei lähe.

### IOTA: grupp ja kordaja teises režiimis

IOTA väljaga võistlustel (RSGB IOTA):

- kui väljal on viide, kuvatakse väljade all esimesel real **viide · grupi nimi** (nt «EU-017 · Eolie (Aeolian) Islands»); IOTA nimekiri peab olema kaustas `dati` (2. peatükk);
- kui kutsung on sisestatud, täitub tühi IOTA väli ise oodatava viitega: kõigepealt võistluse logist, siis call historyst, siis viimasest klastri spotist, mille kommentaaris on viide, lõpuks DXCC maast, kui see vastab ainult ühele IOTA grupile (nt G = EU-005). Kui te seda parandate, jääb teie oma;
- kollaselt hoiatused: olematu viide, teise DXCC maa viide, oodatavast erinev viide;
- võistlustel, kus sama kordaja loeb sagedusala **ja režiimi** kaupa (IOTA: CW ja SSB), kui viide on töötatud ühes režiimis ja teises mitte, kuvatakse näiteks «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 töötatud CW-s 20 m-l, puudub SSB-s): see on hetk paluda QSY-d kõnele või seda meeles pidada, kui jaam SSB-le läheb.

### Käsud kutsungi väljal

Kirjutage ja vajutage Enter:

| Kirjutate | Mis juhtub |
|---|---|
| sagedus kHz-des (nt `14025.3`) | QSY sellele sagedusele |
| sagedus alla 1000 (nt `025.3`) | QSY samal sagedusalal: praegused MHz säilivad |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | režiimi muutmine |

### Kordused, kordajad ja tulemus

Tulemus arvutatakse ise ümber iga QSO, muudatuse või kustutamise järel. Kordused jäävad logisse märkega «(dupe)» ja on väärt null.

**/MM-jaamad CQ WW-s (CW, SSB ja RTTY).** Mereliikuvatel jaamadel pole riiki: nad loevad ainult tsooni kordajana, mitte kunagi riigina, ilma hoiatusteta. Tsoon on see, mille vastu võtate (kodukutsungi tsooni ei pakuta ega võrrelda cty.dat-iga); punktid arvestatakse selle tsooni mandri järgi (I2XYZ/MM tsoonis 15 annab itaallasele 1 punkti, mitte nulli nagu sama riik). Kahe mandri piiril olevad tsoonid (20, 28, 40) ja tsoonita /MM loetakse teiseks mandriks. WPX-is /MM prefiksit ei muuda. Saadetav järjekorranumber on suurim juba saadetud + 1, seega pärast kustutamist see ei kordu. Kas see on läbiv või igal sagedusalal 001-st, otsustavad võistluse reeglid (IARU R1 VHF/UHF/µW ja peaaegu kõik km-põhised VHF-võistlused: sagedusala kaupa; Field Day di Ferragosto: läbiv). Mõnel võistlusel sõltub see **kategooriast**: CQ WPX-is multi-two ja multi-multi, ARI DX-is ja Russian DX-is multi-multi, OK-OM DX-is multi-two ning Trans-Tasmanis multi-multi puhul algab see igal sagedusalal 001-st, teistes kategooriates on see läbiv. Valikut näeb jaotises **Impostazioni › Dati e categoria di questo contest** (Seaded › Selle võistluse andmed ja kategooria), rida «Progressivo» (Järjekorranumber).

### Logi parandamine

| Toiming | Kuidas |
|---|---|
| QSO muutmine | topeltklõps real või **Modifica › Modifica QSO selezionato (o l'ultimo)** (Muuda › Muuda valitud QSO-d (või viimast)) |
| QSO kustutamine | Del real või **Modifica › Cancella QSO selezionato** (Muuda › Kustuta valitud QSO); programm küsib kinnitust |
| Viimase muudatuse tagasivõtmine | **Ctrl+Shift+Z** või **Modifica › Annulla ultima modifica al log** (Muuda › Võta logi viimane muudatus tagasi) |
| Sisestusrea tühjendamine | **Alt+W** |
| Kutsungile õige riigi määramine | Ctrl+paremklõps logi QSO-l, **… è di…** (… on riigist…) |

**Enne kustutamist** ütleb aken, mis QSO see on ja mida te kaotate (kordajad ja punktid): **Cancella (C)** (Kustuta), **Non contare, X-QSO (N)** (Ära arvesta, X-QSO), **Annulla (A)** (Loobu). Enter ja Esc tühistavad. Küsimus lülitatakse välja valikuga **Modifica › Chiedi prima di cancellare** (Muuda › Küsi enne kustutamist).

Aken **Modifica QSO** (QSO muutmine):

| Väli | Mida teeb |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (UTC-aeg) | QSO aeg |
| Frequenza (Sagedus) | kHz-des (14025.0) või MHz-des (14.025); sagedusala arvutatakse sageduse järgi ümber |
| Modo (Režiim) | QSO režiim; CW-lt SSB-le minnes saavad vaikimisi raportitest 599 raportid 59 ja vastupidi, ka saadetud kontrollnumbris |
| Nominativo (Kutsung) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Vastu võetud: RST, Vastu võetud: Lokaator, …) | üks väli iga võistluse kontrollnumbri osa jaoks (nagu ADIF-i eraldi väljad: RST_RCVD, SRX, GRIDSQUARE…); kui QSO-l on lisaväärtusi, ilmub **Ricevuto: altro** (Vastu võetud: muu) |
| RST inviato (Saadetud RST) | kui seda muudate ja saadetud kontrollnumbrit ei puuduta, uueneb ka kontrollnumber (RST_SENT ADIF-is) |
| Progressivo inviato (Saadetud järjekorranumber) | kui muudate numbrit ja ei puutu saadetud kontrollnumbrit, uuendatakse ka kontrollnumbrit |
| Scambio inviato (Saadetud kontrollnumber) | nii, nagu see on Cabrillos (nt 599 015) |
| Trasmettitore (Saatja) | ainult kahe signaaliga kategooriates: kes QSO pidas, TX1 või TX2 (run või mult); see on Cabrillo viimane veerg |
| Registrato col CAT perso (Salvestatud ilma CAT-ita) | ainult nendel QSO-del: eemaldage märge, kui olete sagedusala ja sagedust kontrollinud |
| Locatore non confermato (Kinnitamata lokaator) | ainult nendel QSO-del: eemaldage märge, kui te seda tõesti kuulsite; lokaatori muutmisel kaob see ise |

Muudetakse koopiat: logis olev QSO muutub alles OK-ga. Kui kellaaeg, sagedus või järjekorranumber ei kehti, jääb aken avatuks ja ütleb, mis on valesti; võimatu väärtuse (tsoon 82, olematu provints) saab alles jätta nupuga **Salva lo stesso** (Salvesta ikkagi). Tagasivõtmine kehtib sisestuste, muudatuste ja kustutamiste kohta, mis on tehtud alates logi avamisest; koos salvestatud QTC-de seeria võetakse tagasi ühe korraga, samuti import. Mitme operaatori korral võetakse tagasi ainult see, mida tegite selles arvutis, ja see jõuab ka teistesse töökohtadesse. **Non contare (X-QSO)** (Ära arvesta): märkeruut muutmisaknas (paremklõps real) või menüü Modifica käsk jätab QSO logisse 0 punktiga ja ilma kordajateta; rida näitab «(non conta)» ja Cabrillos on see `X-QSO:`, nii et korrespondent ei jää staatusega «pole logis». Jaamaga saab uuesti ühendust pidada. Ka imporditud Cabrillo `X-QSO:` ridu ei arvestata. EDI-failides on see rida `ERROR`: 0 punkti, alles jäävad kellaaeg ja teie saadetud number.

**See kutsung on riigist…** Kui cty.dat annab jaamale vale riigi (ekspeditsioon, erikutsung), tehke paremklõps spotil ja valige **… è di…** (… on riigist…) või Ctrl+paremklõps logi QSO-l: otsige riik ja kirjutage vajaduse korral CQ- ja ITU-tsoon. Kehtib ka /P, /M ja /QRP-ga, kõigil võistlustel; punktid ja kordajad arvutatakse kohe ümber. Valik **Togli l'eccezione** (Eemalda erand) taastab cty.dat-i andmed.

### Tegevustunnid ja pausid (Ctrl+O)

Paljud reeglid piiravad üksikoperaatori tegevustunde: CQ WPX 36 tundi 48-st, WAE 36 48-st, ARRL 10 m 36 48-st, Sweepstakes 24 30-st (kõik jaamad), ARRL RTTY Roundup 24 30-st kõige rohkem kahe pausiga, NAQP 10 12-st, IOTA 12 24-st 12 tunni kategoorias, CQ WW ja WPX «Classic» 24 48-st, VHF «6 tundi» kõige rohkem kahes perioodis. CQ WW-l, ARRL DX-il ja IARU HF-il piiranguid pole. **Visualizza › Ore di attività e pause** (Vaade › Tegevustunnid ja pausid) (Ctrl+O) näitab kategooria jaoks, mis on valitud aknas *Dati e categoria di questo contest* (Selle võistluse andmed ja kategooria):

- reeglid: maksimaalsed tunnid, minimaalne paus, pauside või perioodide suurim arv, 10 minuti reegel ja sagedusala vahetused tunnis multi-kategooriates, koos allikaga reeglites (veel kinnitamata piirangud on märgitud ajutisteks);
- suurelt kasutatud tunnid, allesjäänud tunnid (roheline, alla 30 minuti oranž, punane kui need on otsas), käimasolev paus ja kui palju pausi peate veel tegema, et lõpuni jõuda;
- võistluse ajatelg: tegevus sinine, kehtivad pausid rohelised, liiga lühikesed vahed (mis loevad tegevuseks) oranžid, deklareeritud pausid riba kohal, «praegu» punane;
- QSO-deta lõikude loend, nendega, mis lähevad pausina arvesse, ja nendega, mis mitte;
- nõuanded: mis kell tunnid otsa saavad, kui töötate peatumata, mitu pausi on jäänud, päeva tunnid seni kõige vähemate QSO-dega (parimad peatumiseks).

**Kuidas loetakse.** Nagu log checkerid teevad, on iga minut vähemalt ühe QSO-ga (või ühe QTC-ga WAE-s) tegevus; minutite jada ilma QSO-ta on kehtiv paus ainult siis, kui see ulatub minimaalse kestuseni, muidu loeb see tegevuseks. Jätke seega kahe QSO vahele minut rohkem kui miinimum: 60-minutilise pausi jaoks pärast QSO-d kell 12:00 järgmine kell 13:01 või hiljem (12:00 → 13:00 jätab ainult 59 vaba minutit). Aeg enne esimest QSO-d ja pärast viimast on paus; Stew Perrys loevad ka need minutid tegevuseks, kui vahe on lühem kui 30 minutit. ARRL RTTY Roundupis kehtivad ainult kaks pikimat pausi. Kui ületate piiri, ütleb programm, mis kellast alates ja mitu QSO-d võivad arvesse minemata jääda (paljud reeglid loevad ainult esimesi tunde). See on ainult hoiatus, välja arvatud 6-tunnistes VHF-kategooriates (vt allpool): võite edasi salvestada ja lisa-QSO-d jäävad logisse ja tulemusse (ka Sweepstakes'is, 24 tundi 30-st): otsustab log checker.

**6-tunnised VHF-kategooriad** (Trofeo ARI 59 ja 60, Marconi 59, IARU 6H ja muud sarnased). Arvestus algab esimesest QSO-st ja seda ei saa valida: kehtib esimene piisavalt pikk paus, mõõdetuna ühest QSO-st teiseni. Siin jäävad pärast 6 tundi peetud QSO-d logisse, kuid annavad 0 punkti. Marconis on 6 tundi järjest, pausid kaasa arvatud. Kus tunde loetakse iga sagedusala kohta eraldi (Trofeo ARI, Marconi, IARU 6H), arvestavad ka aken ja hoiatused iga sagedusala eraldi: aken näitab kasutatavat sagedusala või viimase QSO oma ja kirjutab, milline see on. Reeglite kontrollis on sagedusala rea ees, nt «2 m: …».

**Classic-tulemus.** Kui kategoorias on overlay CLASSIC (CQ WW, CQ WPX), ilmub tulemuse alla «Classic (prime 24 h di attività)» (Classic (esimesed 24 h tegevust)) ainult esimese 24 tegevustunni tulemusega, arvestatuna nagu eespool vähemalt 60-minutiliste pausidega: reeglite järgi loetakse siis, kui logis on rohkem, ainult esimesed 24. Kui olete need ületanud, ütleb rida, mis kellaajast alates QSO-d Classicu jaoks ei loe; tavaline tulemus jääb kogu logi omaks. Sama rida on kokkuvõttes ja reeglite kontrollis.

**FT4 Field Day, 12 tunni kategooriad.** Vali väljal «Aeg» 12-HOURS: programm arvestab ise 12 UTC kellatundi, mis andsid kõige rohkem punkte, ka siis, kui need pole järjestikused; tulemuse kõrval on näiteks «(12/20 h)».

**Deklareeritud pausid.** «Inizio pausa» (Pausi algus) ja «Fine pausa» (Pausi lõpp) märgivad pausi, mida parajasti teete; «Aggiungi pausa…» (Lisa paus…) kirjutab pausi käsitsi (`gg/mm hh:mm - gg/mm hh:mm`, ka lihtsalt `hh:mm - hh:mm`, märkusega semikooloni järel). Programm ütleb, kas see kehtib, kas see on liiga lühike või kas selle sees on QSO. Alati loevad logi QSO-deta minutid: pausi deklareerimine aitab seda jälgida. Võistluse algus tuletatakse reeglitest ja esimesest QSO-st; nupuga «Cambia inizio…» (Muuda algust…) valite selle ise. Voorude või õhtutena peetavatel võistlustel kehtib käsitsi kirjutatud algus ainult oma voorule, selle päeva kõige lähema kellaajaga voorule: teised sagedusalad ja teised õhtud säilitavad oma aja. **Proovi-QSO-d.** Kui algusajal on logis vähe QSO-sid (kuni 30), mis on tehtud eelneva kolme tunni jooksul, küsib programm, kas need arhiveerida ja alustada uuesti numbrist 001; logi täielik koopia jääb logide kausta faili `.prova-….yalog`. Aken ei võta fookust, nii et võite edasi kirjutada. Kui reeglites pole kellaaega, ilmub küsimus alles pärast selle valimist nupuga «Cambia inizio…».

**Käimasolev paus.** Tunnipiiranguga võistlustel ilmub pärast 10 minutit ilma QSO-ta kella kõrvale näiteks «Pausa 0:42, valida alle 04:01» (Paus 0:42, kehtib alates 04:01); kui see kehtib, saab sellest «già valida» (juba kehtiv). Kui jätkate viimase 20 minuti jooksul enne selle kehtima hakkamist ja te vajate seda pausi, siis programm hoiatab ja käsku ei täideta: korrake seda, et jätkata, või vajutage Esc, et pausile jääda. Kui te juba kutsute, ei küsita midagi.

**Sagedusala ajad.** Kui teie kategoorias on 10 minuti reegel või vahetuste ülempiir tunnis, on kella kõrval kiri «20 m: libero alle 14:13» (20 m: vaba kell 14:13) ja «cambi 9/10» (vahetusi 9/10): see kehtib ka üksikoperaatoritele (näiteks EUHFC-s, kus loeb ka režiimi vahetus). Oranž tähendab, et olete piiril, punane, et praegu peetud QSO on reeglitevastane; kui liigute liiga vara, ütleb hoiatus põhjuse. Ühe arvutiga saatmist ei blokeerita; mitme võrgus oleva töökohaga küll, välja arvatud mikrofon (12. peatükk, **TX VIETATO** (TX KEELATUD)).

Mõlemad näidud ja nende hoiatused lülitatakse välja tegevustundide aknas (Ctrl+O).

**CQ Bande Basse Italia, 160 m.** Reeglid lubavad 160 m-l kõige rohkem 10 minutit esimesest QSO-st, seejärel 10 minutit pausi; QSO teisel sagedusalal lõpetab seansi. Kella kõrval on mahaloendus («160 m: kuni 18:42» või «160 m: paus kuni 18:53») koos hoiatusega 2 minutit enne lõppu. Pausi ajal tehtud QSO saab logida, kuid programm hoiatab; ta ütleb seda ka siis, kui lähete 160 m-le enne pausi lõppu. Vastuvõetud MDXC number kirjutatakse kolmandale väljale: see annab 10 punkti (IQ ja IY puhul 20).

Kui tegevust on jäänud 30 ja 10 minutit ning kui see on otsas, ilmub alumisele ribale hoiatus (see lülitatakse välja samas aknas).

**Arvuti püsib ärkvel.** Võistluse ajal, kui logi on avatud, ei lähe arvuti unerežiimi ja ekraan jääb sisse; võistluse lõpus või programmi sulgemisel on kõik jälle nagu enne. Vaikimisi on see sees ja lülitatakse välja selles aknas. Linuxis on vaja `systemd-inhibit`, Macis `caffeinate`, mis on tavaliselt juba olemas; Linuxis ja Macis pole seda veel proovitud.

**Kell.** Käivitamisel ja seejärel iga tunni järel küsib programm NTP-serverilt aega (pool.ntp.org, siis time.google.com) ja hoiatab, kui arvuti kell eksib rohkem kui 2 sekundit, öeldes, kui palju: sünkroonige aeg operatsioonisüsteemis, soovitatavalt enne võistlust, sest QSO-de ajad tulevad arvutist. Arvuti aega ei muudeta. Kontrolli saab tegevustundide aknas välja lülitada või kohe korrata; kui võrku pole või UDP-port 123 on suletud, teatab programm sellest üks kord: võrrelge aega käsitsi.

### Reeglite kontroll ja ülevaatamist vajavad QSO-d

**File › Verifica del regolamento** (Fail › Reeglite kontroll) kontrollib logi enne saatmist: kategooria, kontrollnumbris saadetud võimsus üle kategooria maksimumi (ARRL DX väljastpoolt W/VE-d: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Saadetud võimsus 1000 W, kategooria LOW (max 100 W))), lubamatud või segmendist väljas QSO-d, tegevustunnid ja pausid, Classic-tulemus, kui see on deklareeritud, 10 minuti reegel ja sagedusala vahetused (loetud saatja kohta ja, kus juhend nii ütleb, ka režiimi kohta), järjekorranumbrid, mis ei kasva, kuhu ja millal logi saata. Allpool on **QSO da rivedere** (ülevaatamist vajavad QSO-d) loend, üks real koos põhjusega:

- kutsung, mida pole MASTER.SCP-s (/P, /MM jms puhul loeb ka kodukutsung): «unico, non in MASTER.SCP» (unikaalne, pole MASTER.SCP-s), kui töötasite sellega ainult ühe korra, muidu mitu korda;
- laadimata MASTER.SCP korral kõik unikaalsed kutsungid;
- CQ või ITU tsoon erineb oodatust: call history järgi või cty.dat-i järgi ühe tsooniga riikides (USA, Kanada, Aasia Venemaa, Austraalia, Brasiilia ja teiste mitme tsooniga riikide puhul ainult call history järgi). CQ WW /MM-jaamu ei võrrelda.
- VHF-võistlused (mitte Kuu kaudu peetavad): kaugus üle sagedusala ja režiimi usutava maksimumi, «spesso un locatore copiato male» (sageli valesti üles kirjutatud lokaator). Maksimumid kõnes ja CW-s: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 ja 9 cm 1000, 6 ja 3 cm 900, 24 GHz 600, millimeeterlained 400–200; FT8/FT4 ja meteor scatteriga (MSK144, JT6M, FSK441) veidi rohkem (2 m: 2500 ja 2400 km). 6 m (Es, F2) ei kontrollita.
- ARRL 160 m: ARRL/RAC sektsioon, mis ei klapi kutsungi piirkonnaga (nt W1ABC, kes annab STX; KH6 = PAC, KL7 = AK, KP4 = PR või VI, VE3 = ONE/ONN/ONS/GH). QSO ajal ilmub sama hoiatus väljade alla («— accettata come scritta» (aktsepteeritud nagu kirjutatud)) ja QSO salvestatakse nii, nagu on: USA-s võib töötada väljaspool oma piirkonda, portatiivne «W1ABC/5» loeb piirkonna 5 alla.
- nimekirjaväliselt aktsepteeritud väärtus (nt «sezione QQQ non in elenco» (sektsioon QQQ pole nimekirjas) või SP DX RTTY powiat, mida ametlikus nimekirjas pole);
- katkenud CAT-iga salvestatud QSO: «controlla banda e frequenza» (kontrollige sagedusala ja sagedust);
- QSO, mis peeti mitme operaatori režiimis ajal, mil reegel keelas saatmise: «controlla i cambi di banda» (kontrollige sagedusala vahetusi) (12. peatükk);
- režiim, mida võistlus ette ei näe: 0 punkti;
- sagedusala või režiim sellel sagedusalal, mida juhend ei luba;
- täiendamist vajavad QSO-d koos sellega, mis puudub, ja pärast võistluse lõppu peetud QSO-d;
- kinnitamata lokaator ja lokaator, mis ei klapi riigiga;
- võimatu raport ja puudulik kutsung;
- tundmatu riik ning sama jaam, kellega on peetud sidet nii koos /P, /QRP, /M või /A-ga kui ka ilma;
- tsoon, provints, sektsioon, saar või lokaator, mis erineb sellest, mida sama jaam saatis teistes QSO-des: «Tsoon 04, teistes QSO-des 05»;
- ainult kord töötatud kutsung, mis on peaaegu sama mis mitu korda töötatud: «sarnane kutsungiga K5ZD, töötatud 3 korda».

**ARRL 10 m, segatud kontrollnumber.** W/VE ja XE (ka KH6 ja KL7) annavad osariigi või provintsi, DX-jaamad järjekorranumbri. Kui DX-jaam annab lühendi või W/VE/XE numbri, salvestatakse QSO nii, nagu kirjutatud, väljade all oleva mitteblokeeriva hoiatusega («… — accettato come scritto» (… — aktsepteeritud nagu kirjutatud)); reeglite kontroll ütleb, mitu neid on. QSO annab oma punktid; number osariigi asemel kordajat ei anna, DX-jaama puhul tuleb kordaja aga niikuinii kutsungist.

**WAE QTC-d.** Kontroll ja Cabrillo kontrollid teatavad ka siis, kui teie saadetud QTC erineb QSO-st sellisel kujul, nagu see praegu logis on («mandato «0648 DL1ABC 12», nel log adesso «0648 DL1ABD 12»» (saadetud «0648 DL1ABC 12», logis praegu «0648 DL1ABD 12»)), või kui seda QSO-d enam pole. Failis jääb QTC selliseks, nagu see tegelikult saadeti.

**Topeltklõps** real avab **Modifica QSO** (QSO muutmine); pärast OK uueneb loend. Õiged kutsungid jäävad nagu on: loend on nende ülekontrollimiseks, see ei eemalda midagi.

WAE-s järgneb **QTC da rivedere** (ülevaatamist vajavad QTC-d) loend, üks rida seeria kohta: kellaaeg väljaspool võistluse aega; vastuvõetud rea kutsung, mida pole MASTER.SCP-s (kui laaditud); mittetäielik seeria (vähem ridu kui «n/m»-is deklareeritud) või rida ilma kellaaja, kutsungi või numbrita; oma seeriate numeratsioon vahele jäetud, korduv või tagurpidi, ja sama jaama seeria kaks korda vastu võetud; üle 10 QTC sama jaamaga; QSO teatatud jaamale endale; QTC lubamatus suunas (EU-EU või DX-DX CW/SSB-s).

## 6. Makrod F1–F12

Klahvid F1–F12 (või sisestusrea paremal olevad nupud) saadavad praeguse režiimi makro: CW, RTTY (ka PSK ja muud digirežiimid) või häälsõnumi SSB-s, FM-is ja AM-is. Nupul on makro silt.

**Paremklõps nupul**: avaneb väike aken selle klahvi sõnumiga kasutatavas režiimis ja seerias; **Tutte le macro…** (Kõik makrod…) avab täisakna.

**Teistsugused sõnumid S&P-s.** Igal klahvil võib olla S&P jaoks oma sõnum, CW-s, RTTY-s ja kõnes. See on valikuline: kui see on tühi, kehtib S&P-s RUN-i oma, ja vaikimisi on kõik tühjad. Selle kirjutamiseks minge S&P-le ja tehke nupul paremklõps: **Messaggio di RUN…** (RUN-i sõnum…) avab RUN-i oma, **Togli la versione S&P** (Eemalda S&P versioon) toob tagasi ühise sõnumi. S&P sõnumiga nupud on *kursiivis*. Kui F1-l on S&P-s sõnum ilma «CQ»-ta (näiteks `QRL?`), ei lülita see RUN-i. QTC-sõnumeid on ainult üks seeria.

### Vaikimisi makrod

| Klahv | CW | RTTY | SSB (silt) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Kontrollnumber) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (Minu kutsung) |
| F5 | `!` | `!` | Suo call (Tema kutsung) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** on sõnum ilma klahvita: ESM saadab selle, kui puudub ainult lokaator. CW-s ja RTTY-s kirjutatakse see aknas **Controlla i messaggi** (Kontrollige sõnumid üle; allpool) või sõnumite aknas, rida **ESM: manca il locatore** (ESM: lokaator puudub); kõnes on see WAV-fail, mis valitakse sealsamas.

### Sõnumite ülekontrollimine

Iga kord, kui alustate uut võistlust, avaneb pärast põhiandmeid **Controlla i messaggi** (Kontrollige sõnumid üle). Võistluse igal režiimil on oma sakk: vasakul on iga sõnum nii, nagu see on kirjutatud, paremal nii, nagu see eetrisse läheb, näidiskutsungiga. Siin ei saadeta midagi.

- Probleemid on märgitud ⚠-ga: tühi või teie kutsungita CQ, tühi või puuduv kontrollnumber, tundmatu käsk looksulgudes, WAV-fail, mida enam pole.
- CW-s ja RTTY-s parandage tekst sealsamas; kõnes mängib **▶** faili ette, ilma PTT-ta.
- Lokaatoriga võistlustel on viimane rida, **ESM**, sõnum «LOC?».
- **Vanno bene, comincia** (Sobivad, alusta; ka Enter) salvestab; **Tutte le macro…** (Kõik makrod…) avab täisakna; **Chiudi senza cambiare** (Sulge muutmata) jätab kõik nii, nagu oli.

### Muutujad

| Muutuja | Asendub |
|---|---|
| `*` või `{MYCALL}` | teie kutsungiga |
| `!` või `{CALL}` | väljal oleva kutsungiga |
| `#` või `{NR}` | saadetava järjekorranumbriga (3 numbrit) |
| `{EXCH}` | võistluse järgi saadetav kontrollnumber; raport on see, mis on väljal **RST tx** |
| `{LOC}` | teie lokaatoriga |
| `{WIPE}` | ei saada: tühjendab sisestusrea |
| `{SPOT}` | ei saada: saadab klastrisse väljal oleva kutsungi spoti praegusel sagedusel |
| `{LOG}` | salvestab pärast sõnumit QSO, CW-s, RTTY-s ja kõnes. Puuduliku kontrollnumbriga ei saada ja hoiatab; tühja kutsungiväljaga saadab ainult sõnumi |
| `<` ja `>` (ainult CW) | kiirus +2 või −2 WPM sellest kohast; sõnumi lõpus taastub klahvidega PgUp / PgDn valitud kiirus, ka siis, kui te seda vahepeal muutsite |
| `{CR}` (ainult RTTY) | reavahetus selles kohas |

CW-s muutub 599 alati 5NN-iks; järjekorranumbris lühendatakse nulle ja üheksaid vastavalt seadele **Numeri tagliati in CW** (Lühendatud numbrid CW-s; 15. peatükk). Tsoonid ja muud väljad jäävad alati numbritesse: CQ WW-s saadetakse «5NN 15» ka siis, kui QSO järjekorranumber on sama arv kui tsoon. ARRL DX-is väljastpoolt W/VE-d saadetakse võimsus täpselt nii, nagu kirjutate selle jaama andmete väljale *Potenza (W)* (Võimsus (W)) («5NN 100», «5NN 1000»): mingit automaatset 1K-d või KW-d ega lühendatud numbreid; kui eelistate «KW» või «1TT», kirjutage need makrodesse.

Vaikemakrodes `{LOG}` puudub: selle kasutamiseks kirjutage see tervitussõnumi lõppu, näiteks F3 = `TU * {LOG}`. Sisselülitatud ESM-iga salvestatakse QSO ikkagi ainult üks kord.

### Automaatne reavahetus RTTY-s

Makroakna RTTY jaotises on **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Automaatne reavahetus — reavahetus enne ja pärast iga RTTY makrot, soovitatav), vaikimisi sees. Iga makro algab uuelt realt ja lõpeb reavahetusega, nagu MMTTY-s ja võistlusprogrammides: vastuvõtja näeb iga saadet eraldi real. Väljalülitatuna saadetakse ainult tekst, millele järgneb tühik.

### N1MM-i makrode importimine

**File › Importa › Macro N1MM (.mc)…** (Fail › Impordi › N1MM-i makrod (.mc)…) loeb ühte või mitut `.mc` faili. Kasutatakse mõlema jaotise, RUN ja S&P, klahve F1–F12; RUN-i omadega samasuguseid S&P klahve ei kopeerita. Rühm tuletatakse nii: fail, mille nimes on WAV või «SSB» → häälsõnumid; nimes «Digi» või «RTTY» või tekstis `{TX}` → RTTY; muidu CW. N1MM-i muutujad teisendatakse (`{SENTRST}` → 599, `#` → `{NR}`); need, mida YA-CONTEST ei tunne, eemaldatakse.

## 7. CW

### Saatmine

Manipulaator valitakse jaotises **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Seaded › Transiiver, manipulaator ja heli › CW manipuleerimine):

| Valik | Kuidas saadab |
|---|---|
| none | manipulaatorit pole |
| winkeyer | WinKeyer valitud pordis; kiirus, kaal ja PTT ajad (kasutatava sagedusala omad) tulevad YA-CONTEST-ist |
| dtr / rts | jadapordi DTR- või RTS-liin (ka sama port mis CAT-il, sisemise sillaga) |
| audio | CW-toon transiiveri helisisendisse, transiiver jääb USB/AM/FM-režiimi; üksteise järel vajutatud sõnumid lähevad järjekorda |
| cat | CW-d genereerib transiiver üle CAT-i, kui Hamlib seda võimaldab |

DTR/RTS-i korral, kui PTT kasutab sama liini kui manipulaator, eraldi PTT-d ei kasutata.

**Kiirus.** PgUp / PgDn: ±2 WPM, kohe ka manipulaatoris (10 kuni 60 WPM). Kiirus salvestatakse. Makrodes muudavad `<` ja `>` seda teksti osa jaoks; kui vajutate selle osa ajal PgUp või PgDn, jääb vahe alles.

**CW CAT-i kaudu.** YA-CONTEST-i kiirus läheb ka transiiveri manipulaatorile, kui see käsu vastu võtab; muidu kehtib transiiveril seatud kiirus. **Yaesu** transiiverid (nt FTDX10, FT-891) saadavad ainult terveid sõnu: CW-klaviatuuril kirjutatu läheb välja tühiku juures või pärast lühikest pausi ning iga sõna ootab eelmise lõppu. Icom, Kenwood ja Elecraft võtavad vastu ka ühe tähe korraga. **CW-klaviatuur CAT-i kaudu** (Seaded › Transiiver, manipulaator ja heli) valib: automaatne, täht-tähelt, tervete sõnadena. Kui midagi ei tööta, lülitage sisse **Üksikasjalik logifail**: fail `dettaglio.log` diagnostikakaustas näitab, mis välja läks, millal ja millise veaga.

**Kaal.** **Peso del CW** (CW kaal): 50 = tavaline (kriips = 3 punkti), suurem = raskemad märgid, 25 kuni 75. Kehtib DTR/RTS, WinKeyeri ja audio korral.

**Esc** peatab saatmise kohe, ükskõik kus fookus on.

Saadetud tekst ilmub punasena paneelil **Testo ricevuto** (Vastuvõetud tekst), uuel real, **märkhaaval väljumise ajal** (WinKeyeri ja DTR/RTS-manipulaatoriga; CW-ga üle CAT-i kõik kohe alguses), kui paneel on nähtav (CW sisselülitatud dekoodriga). Kui katkestate **Esc**-iga, näete, kuhu maani jõuti.

### CW-klaviatuur (Ctrl+K või Alt+K)

Ainult CW-s. **Ctrl+K** või **Alt+K** avab väikese akna **Tastiera CW** (CW-klaviatuur):

- avamisel lülitatakse PTT sisse (pärast mitme operaatori ja võimendi kontrolli);
- iga kirjutatud märk saadetakse kohe (Yaesu puhul CW-s CAT-i kaudu iga sõna); kustutamine ei võta juba saadetut tagasi;
- **Enter** või uuesti **Ctrl+K** / **Alt+K** sulgeb akna pärast järjekorras viimast märki ja lülitab PTT välja;
- **Esc** peatab saatmise kohe ja sulgeb, ka viimase sõna ootamise ajal;
- saadetud tekst ilmub punasena paneelile Testo ricevuto väljumise ajal.

RTTY-s viivad **Ctrl+K** / **Alt+K** hoopis kursori vaba teksti paneelile (vt RTTY peatükki).

Vaja on seadistatud CW-manipulaatorit; muus režiimis ütleb programm «Tastiera CW: passa prima in CW» (CW-klaviatuur: lülitage esmalt CW-le).

### Vastuvõtt: dekooder ja koskvaade

Kui **Decodificatore CW** (CW-dekooder) on sees (vaikimisi), näitab CW-režiimis paneel **Testo ricevuto** (Vastuvõetud tekst) transiiveri helisisendist dekodeeritud teksti, selle kohal **horisontaalne koskvaade**. Dekooder pärineb IZ0JNY CWKey'st.

- Dekooder lukustub signaalile transiiverist loetud CW-filtri piires (kui transiiver seda ei teata, siis väljale **Filtro CW della radio** (Transiiveri CW-filter) kirjutatud laiuse piires, vaikimisi 500 Hz) ümber **Pitch CW** (vaikimisi 600 Hz) ja jälgib seda.
- **DeepCW** (e04 närvivõrk, üle võtnud IZ0JNY) võtab nõrku ja QSB-ga signaale vastu palju paremini, tekst hilineb umbes 2 sekundit; kiirus ja lukustumine jäävad klassikalisele dekoodrile. Windows 7 paketis seda pole.
- Paneeli olekurida näitab kiirust («~»-ga, kuni pole lukustunud), dekodeeritavat sagedust, pitch'i, SNR-i ja seda, kas DeepCW on aktiivne.

**CW koskvaade.** Aeg liigub vasakult paremale (olevik paremal), sagedus on vertikaalteljel. Dekodeeritava signaali riba on esile tõstetud ja selle all on dekodeeritud tähed, joondatud märkidega.

| Hiir | Toime |
|---|---|
| klõps jäljel | ühendatud raadioga liigub raadio signaalile, mis jääb pitch'ile (nullvõnge); raadiota liigub dekooder sellele sagedusele |
| paremklõps jäljel | split: saatesagedus läheb klõpsatud signaalile, vastuvõtt jääb paigale; paremklõps pitch'i joonel = split välja |
| ratas | nähtavad sekundid (3 kuni 20): vähem sekundeid = kerib kiiremini ja märgid on laiemad |
| Ctrl + ratas | intensiivsus |
| Shift + ratas | tugevate signaalide valgesus: 0 juures lõpeb skaala rohelisega |

Paneeli pealkirja rippmenüü valib nähtavad sekundid: 3, 5, 8, 10, 15, 20 s (vaikimisi 10); valik säilib.

Dekodeeritud tekst ei näita kellaaegu; koos UTC-ajaga läheb see faili `log/decodifica_AAAAMMGG.txt`.

**Kutsungid dekoodrist.** Programm loeb dekodeeritud teksti ja eraldab sellest kutsungi ka siis, kui see saabub «kokkukleepununa», nagu päris signaalidega juhtub: «CQCQW3RJ W3R J W3RJ» puhul eemaldab see ette kleepunud CQ, ühendab katkenud tükid («W3R J» → W3RJ) ja jätab kõige rohkem korratud kuju. Kutsung kehtib, kui see saabus kaks korda või pärast CQ, TEST, DE või QRZ; MASTER.SCP, call history ja logi kinnitavad seda (kutsung, mida andmebaasid ei tunne, peab olema nii korratud kui ka pärast CQ-d). Kui kutsung tuvastatakse, muutub see vastuvõetud tekstis **roheliseks** (klõps «CQCQW3RJ»-l paneb W3RJ väljale), välja all ja check partiali ülaosas kuvatakse **«Dal decodificatore: W3RJ (CQ)»** (Dekoodrist) (klõps = väljale) ja band mapis tekib selle sagedusel **SKM** spot. **S&P**-s, kui kutsungi väli on tühi, läheb kutsung sinna ise (kast **Nominativo dal decodificatore** (Kutsung dekoodrist), vaikimisi sees; kunagi mitte korduse puhul); **RUN**-is välja ei puudutata: piisab ühest klõpsust. Pärast üle 150 Hz QSY-d alustatakse otsast peale.

**Heli-skimmer (vastuvõtja pääsuriba).** Kui kast on sees (vaikimisi), läheb sama transiiveri heli ka skimmerisse, mis dekodeerib **korraga kõik CW-signaalid filtri sees** (tooni 200 kuni 3200 Hz, kuni 8 signaali, tugevamad esimesena, kas või ainult 70 Hz kaugusel), mitte ainult pitchil olevat. Kutsungid, mis kutsuvad **CQ või TEST** (nt «CQ IZ0JNY», «TEST IZ0JNY») või korduvad, lähevad band mapi **SKM** spottidena (helesinine romb, «SKM nn wpm») tegelikule sagedusele: dial + (toon − pitch), CW-R-is vastupidi. HF-is ei lähe sinna see, kes vastab teisele jaamale; seda muudetakse valikuga **Filtri › Skimmer: anche chi è in QSO** (Filtrid › Skimmer: ka need, kes on QSO-s) (11. peatükk). Et rohkem näha, aitab lai filter (2,4–3 kHz): CW vaikimisi filter on 600 Hz, laiemaks saab selle teha klahvidega Ctrl+Shift+F või seadetes (10. peatükk); saatmise ajal skimmer ei kuula ja iga QSY järel alustab uuesti. Paneeli olekurida ütleb, mitu kanalit on avatud ja mitu spotti see on andnud. Puhtaid signaale käsitleb see hästi alates umbes 5 dB üle müra 500 Hz-s (umbes 10 dB tema 31 Hz kanalis), ka 38 WPM juures; QRM-i, tugeva QSB või ebaühtlase käsimanipuleerimise korral võib see märke kaotada või valesti saada, seepärast kehtib ainult see, mis kordub või järgneb CQ/TEST-ile.

**MASTER.SCP ja call history juhitud dekodeerimine.** Vaikimisi sisselülitatud märkeruuduga (Impostazioni › Radio, keyer e audio (Seaded › Transiiver, manipulaator ja heli), kehtib CW ja RTTY kohta) võrreldakse dekoodri ja skimmerite kutsungeid nendega, mida oodatakse kuulda: MASTER.SCP/Master.dta, call history, juba logis olevad kutsungid ja band mapis olevad (kahel viimasel on suurem kaal). Võrdlus arvestab režiimi tüüpilisi vigu: CW-s ära vahetatud, kadunud või liigsed punktid ja kriipsud (E↔T, S↔H, H↔5), ees või taga üleliigne E või T, poolitatud märk või kaks kokkusulanud märki (W → AT), tundmatu märk «*»; RTTY-s kadunud tähtede/numbrite ümberlülitus (DLQABC → DL1ABC) ja koodi valed bitid; mõlemas kadunud tühiku tõttu kokku kleepunud sõnad («DL1ABCTEST»). Sama kutsungi mitu koopiat erinevate vigadega liidetakse. Reeglid: loetud kutsungit, mis on juba mõnes nimekirjas, **ei muudeta**, kui tõendid pole palju tugevamad; õige kujuga, kuid üheski nimekirjas puuduv kutsung (**uus jaam**) jääb nagu on, **«?»**-ga, ja seda parandatakse ainult siis, kui kandidaat on juba logis või band mapis; teksti, mis pole kutsung («TDL1ABC», «W*WP»), parandatakse ainult siis, kui kandidaat on selgelt kõige tõenäolisem. **Vastuvõetud teksti ei kirjutata kunagi ümber**: aknas jääb dekodeeritud tekst; ettepanek «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» (Dekoodrist: DL1ABC (CQ · loetud TDL1ABC)) näitab loetud teksti kõrval; **ebakindel** kutsung ilmub **«?»**-ga ja kahvatumalt ning S&P-s läheb see ise väljale ainult siis, kui see on mitu korda ühesugusena ilma parandusteta saabunud (uus jaam), mitte kunagi ebakindla paranduse korral; band mapis on ebakindel SKM-spot kaldkirjas «?» ja «forse …»-ga (võib-olla …, kõige tõenäolisem alternatiiv), parandatud spotil on kommentaaris «letto …» (loetud …). RTTY-s tõstetakse pärast CQ/TEST/DE/QRZ kutsutud või korratud kutsungid (ka Repeat Matchi { } sõnades) esile ja pakutakse nagu CW-s, kuid väli ise ei täitu. Võistlustel, mis keelavad andmebaasid (nt WRTC), kasutatakse ainult logi kutsungeid. Mõõtmised katsestendil (`YaBench calls`, sünteetiline heli päris kutsungitega MASTER.SCP-st, iga viies nimekirjast uue jaamana eemaldatud): õiged kutsungid CW-s 52-lt 55 %-le (band mapiga 58 %), RTTY-s DeepRTTY-ga 66-lt 68 %-le (band mapiga 73 %; −12 dB juures 24-lt 34 %-le, band mapiga 48 %), ühtegi õiget kutsungit valeks ei muudetud ja ühtegi uut jaama ei rikutud; üksikasjad failis tools/bench/README.md.

## 8. RTTY

### Saatmine

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Seaded › Transiiver, manipulaator ja heli › RTTY saatmine):

| Valik | Kuidas saadab |
|---|---|
| afsk | helitoonid (mark ja space) transiiverisse helikaardilt, LAN-helist või TCI-st |
| fsk-dtr | FSK jadapordi DTR-liinil |
| fsk-rts | FSK RTS-liinil |
| fsk-uart | FSK jadapordist kiirusel 45,45 baudi |

**Tono mark** (Mark-toon; vaikimisi 2125 Hz; vanade transiiverite puhul võib kasutada 1275) ja **Shift** (vaikimisi 170 Hz) kehtivad AFSK-saatmisel ja vastuvõtul. Neid saab muuta ka RTTY veerust (allpool, «Vastuvõtt»). Hamlib ei anna transiiveri mark-tooni: FSK puhul kirjutage siia sama väärtus, mis on transiiveri menüüs.

**FSK DTR/RTS-il ja jagatud port.** FSK-port on see, mis on valitud väljal **Porta FSK** (FSK-port); kui see on tühi, siis liini-PTT port, muidu DTR/RTS-i CW port (nt liides COM2-l), muidu CAT-port. Nii saavad FSK, CW ja PTT olla samas pordis. Kui FSK on valitud, kuid liin või port pole saadaval, programm **ei saada** ja annab sellest teada: kui transiiver on RTTY-režiimis, annaks AFSK-heli ainult mark'i.

**Ritardo PTT → RTTY** (PTT → RTTY viide; vaikimisi 150 ms): enne esimest märki. AFSK-s saadetakse mark-toon, FSK-s jääb PTT sisse mark'il; vastuvõtja lukustub ega kaota esimesi tähti. Sagedusalal, kus on eelvõimendi mastis, ei lähe viide alla valitud miinimumi (10. peatükk). FSK-s kiirgab transiiver kohe PTT sulgemisel: seal on vaja sekventserit.

Saadetud tekst ilmub punasena paneelil **Testo ricevuto** (Vastuvõetud tekst), uuel real, **väljumise ajal**: FSK-s märkhaaval, nagu manipulaator seda saadab, AFSK-s saate ajastust järgides (PTT viited, mark-toon, umbes 165 ms märgi kohta kiirusel 45,45 baudi). AFSK-sõnum, mis käivitatakse siis, kui teine on eetris, ootab oma järjekorda. **Esc**-iga peatub kõik, kaasa arvatud ootel sõnumid, ja kaja peatub seal, kus peatus saatmine. Failis `decodifica_AAAAMMGG.txt` on see märgitud `[TX]`.

### RTTY vaba tekst

Vastuvõetud teksti all on ainult RTTY-s 2–3-realine paneel vaba teksti kirjutamiseks, nagu MMTTY saateaken (väikestel ekraanidel ainult üks):

| Klahv | Mida teeb |
|---|---|
| Enter või punane nupp **TX** paneelil | saadab kirjutatud teksti (reavahetusega enne ja pärast, kui RTTY makrode kast on sees) ja tühjendab paneeli |
| Shift+Enter | reavahetus paneelis ilma saatmata |
| Esc | tühjendab paneeli |
| Ctrl+K, Alt+K | RTTY-s viivad kursori paneelile |

**Saada kirjutamise ajal** (valikuline, makrode aken, RTTY jaotis): PTT sulgub esimese märgi juures ja tähed lähevad kohe välja, Enterit ootamata. **Enter** (või **TX**) sulgeb pärast viimast, **Esc** peatab kõik; kui 20 sekundit midagi ei kirjutata, lõpeb saade ise. Kustutamine ei võta juba saadetut tagasi. FSK-s saadetakse siis, kui te ei kirjuta, puhkemärke, mis hoiavad vastuvõtja lukustatuna; AFSK-s läheb tekst välja rühmadena ja pauside ajal tooni pole.

### Vastuvõtt

RTTY-s näitab paneel **Testo ricevuto** (Vastuvõetud tekst) vasakul OK2ZAW IonoTTY mootori teksti ja paremal **veergu**, kus on spekter ja **vertikaalne koskvaade**, **häälestusrist**, RTTY seaded ja **transiiveri häälestamise** nupud (risti all või selle kõrval, kui paneel on madal). Olekurida on pealkirjas.

| Juhtelement | Mida teeb |
|---|---|
| olekurida | shift, paari keskpunkt (AFC nihkega), SNR, lukustunud / otsib, pööratud, välja jäetud toon |
| decoder: C (DeepRTTY) / A / B | milline dekooder kuvatakse; valik säilib käivituste vahel (vaikimisi C) |
| AFC | dekooder jälgib paari keskpunkti ±60 Hz piires (väljas: ±20 Hz). Vaikimisi sees |
| ATC | ühtlustab kahte tooni: selektiivne fading (kaduv toon) ei põhjusta märkide kadu. Vaikimisi sees |
| { } | Repeat Match sees või väljas. Vaikimisi sees |
| mark / shift | toonid Hz-des: kirjutage väärtus ja kinnitage Enteriga või kasutage üles/alla nooli ja ratast (±5 Hz). Dekooder, koskvaade, rist ja transiiveri filter järgivad neid |
| filter (nt 250 Hz) | transiiverist loetud laius; klõps = kitsas / lai |
| Altre… (Muud…) | avab Impostazioni › Radio, keyer e audio (Seaded › Transiiver, manipulaator ja heli) |

AFC, ATC, { }, mark ja shift rakenduvad kohe ja salvestatakse.

**Häälestusrist.** Nagu MMTTY XY scope: mark joonistab horisontaalse ellipsi (M), space vertikaalse (S). Õige häälestuse korral on mõlemad ellipsid sirged ja moodustavad risti; kui need kalduvad ja lühenevad, on signaal häälestusest väljas; kui üks kaob, on shift teistsugune või see toon puudub. Rist kasutab seatud toone, mitte neid, mida AFC jälgib, nii et on näha, kui palju on puudu.

**Transiiveri häälestamine.** Neile, kes kasutavad transiiverit kaugjuhtimisega ja kellel pole häälestusnuppu käepärast: **−** ja **+** nihutavad transiiveri sagedust 1 kHz, 100 Hz või 10 Hz võrra (all hoides nihe jätkub), hiireratas paneeli kohal 10 Hz võrra (koos Shiftiga 100 Hz); RIT-i rida nihutab ainult vastuvõttu 10 Hz võrra ja klõps kirjal «RIT» nullib selle. **Centra** (Tsentreeri) nihutab transiiverit, kuni jälgitav RTTY-signaal langeb seatud toonidele. Kõigis režiimides töötab ratas ka üleval oleval sagedusel: muutub hiire all olev number. Saatmise ajal transiiveri sagedus ei muutu. Kui paneel on liiga väike, nuppe ei näidata ja alles jääb ratas sageduse kohal.

### Kolm dekoodrit

| Dekooder | Mis see on |
|---|---|
| A | IonoTTY dekooder **raised cosine** toonifiltriga (−6 dB = baudid), nagu 2Tone'is |
| B | IonoTTY dekooder libiseva summa, ATC ja Bayesi ajastusega; talub paremini flutterit ja fadingut |
| C | **DeepRTTY**, e04 närvivõrk: kiirusel 45,45 Bd ja 170 Hz ülekaalukalt parim |

Dekooder C töötab ainult kiirusel 45,45 Bd ja 170 Hz shiftiga. Kui see ei tööta (teine shift) või üks toon on välja jäetud, kuvatakse C valiku korral A. Kui MASTER.SCP on olemas, kasutab dekooder C seda kutsungite parandamiseks. Ilma AVX2-ta ja 1–2 protsessoriga arvutites töötab dekooder C kergrežiimis (tekst hilineb umbes 4 s).

Katsestendi mõõtmised (detsember 2026, märgivead): valge müraga ei eksi C kuni −6 dB-ni ja eksib 2 % juures −9 dB, samas kui A ja B kaotavad 4–14 % isegi tugeva signaaliga. Ainus juhtum, kus A ületab C-d, on 60 Hz CW signaali kõrval. Raised cosine vähendab A keskmist viga 16,1-lt 15,4 %-le; B-l see halvendab, seetõttu on see ainult A-s.

### RTTY koskvaade

Sagedus horisontaalteljel. Üleval spekter (10 dB jaotise kohta), selle all koskvaade, uusim rida üleval. Oranžid jooned on mark (pidev) ja space (katkendlik), ±0,8 baudise ribaga; rohelised kolmnurgad näitavad, kus AFC signaali tegelikult jälgib (kui on lukustunud ja SNR on vähemalt 6 dB). Hiire all näitavad kaks katkendlikku joont, kuhu klõpsuga mark ja space lähevad, ning sagedust Hz-des. All paremal: AFC, SNR, REV, kui signaal on pööratud, laius.

**Laius.** Helikaardi või LAN-heliga on aken **600 Hz ümber paari** (ratas: 600, 500, 350 Hz): transiiver on juba filtreerinud, RTTY-filtrid on kitsad. SDR teenib praegu RTTY-s ainult skimmerit (10. peatükk), mitte seda koskvaadet.

| Hiir | Toime |
|---|---|
| klõps kahe jälje vahel keskel | häälestus: mark ja space liiguvad ümber klõpsatud punkti |
| klõps toonil (mark või space) | **jätab** selle **välja** (mute nagu 2Tone'is), kasulik, kui ühel toonil on QRM: dekodeeritakse teiselt |
| uus klõps väljajäetud toonil või paari keskel | toon taastatakse: jälle mõlemalt |
| paremklõps | HAM-toonid: tagasi seadete mark'i ja shiftile |
| ratas | laius (üles = kitsam) |
| Ctrl + ratas | heledus |
| Shift + ratas | kontrast |

Laius, heledus ja kontrast salvestatakse. Väljajäetud toon on halli kattega ja sildil on «✕»; mute kehtib dekoodritele A ja B.

### Repeat Match

2Tone'i (G3YYD) idee. Võistlusel korduvad kutsungid ja kontrollnumbrid («IC8TEM IC8TEM», «599 123 123»). Kui sõna kordub, liidetakse koopiad: A ja B puhul **bitthaaval** (bittide LLR), C puhul **märkhaaval** (võrgu usaldusväärsus). Liidetud sõna ilmub **{ } vahel**, helesinisena, kuvatud sõna lõppu, kui see erineb vahetult enne saadutest. Arvesse lähevad vähemalt 3-märgilised sõnad, mida otsitakse viimase 12 hulgast.

### Klõpsatav tekst, numbrid ja tähed

| Hiir tekstil | Toime |
|---|---|
| klõps sõnal | kutsungi väljale |
| Ctrl + klõps kutsungil | ootele: pärast käimasolevat QSO-d (vt allpool) |
| Shift + klõps | kogu rea kontrollnumber (vt allpool); kui real kontrollnumbrit pole, sõna kontrollnumbri väljale |
| klõps numbril, 6-märgilisel lokaatoril või sõnal, mis koosneb ainult tähtedest Q…P; juba kirjutatud kutsungi korral ka numbriteta lühendil (KR, MA) | kogu rea kontrollnumber, nagu Shift + klõps |
| lohistamine | valib; klõps kasutab valikut |
| paremklõps sõnal | tähed ↔ numbrid (nt «TOO» → «599», «QPQ» → «101»); uuesti – taastub saadud kujul |

Paremklõpsuga teisendatud sõnad on oranžid.

**Teksti kustutamine.** CW-s avab **paremklõps** vastuvõetud tekstil ja RTTY-s paremklõps sõnadest eemal menüü **Kustuta tekst**.

**Ootel kutsungid.** Samal ajal kui töötate ühe jaamaga, paneb **Ctrl + klõps** teisel kutsungil selle ootele; RTTY-s on rida vaba teksti kohal. Kuidas see töötab, on kirjas 5. peatükis, «Ootel kutsungid (Alt+A)».

**Kogu rea kontrollnumber.** Klõps kontrollnumbril täidab kõik väljad korraga, võttes korduvad väärtused ainult ühe korra: «599 123 123» → 599 ja 123; «599 KR KR» → 599 ja KR; «599 05 MA 05 MA» → 599, 05 ja MA. Kutsungid, TU, DE, BK ja muud teenindussõnad jäetakse vahele. Kui kordused ei klapi («599 123 128»), läheb väljale kõige tõenäolisem väärtus (nimekirjas olev, siis kõige rohkem korratud, siis sama jaamalt juba vastu võetud numbrile kõige lähem) ja väljade all ilmub **«scambio incerto: Nr 123/128 — controlla»** (ebakindel kontrollnumber: Nr 123/128 — kontrollige), kuni väljad muudate. Kehtib kõigil RTTY-võistlustel ja muudes digirežiimides.

**Kaotatud numbrid (kaotatud FIGS).** RTTY-s võib number saabuda tähtedena: ülemise rea kümme tähte (Q W E R T Y U I O P) on numbrid 1…0. Numbrilisele väljale (RST, järjekorranumber, tsoon…) saadetud väärtus teisendatakse ise, kuid ainult siis, kui tulemus on selle välja jaoks usutav (RST 5x9, CQ-tsoon 1–40…). Tähtväljadel ja kutsungis ei muutu midagi. Väärtus läheb kontrollnumbri esimesele tühjale väljale (või väljale väärtusega 599/59), jättes RST vahele.

### WAE QTC-d RTTY-s

Kui QTC-seanss on avatud (Ctrl+Z) vastuvõtul, täidavad vastuvõetud teksti read tabeli ise, nii tühikutega (`0000 IC8TEM 999`) kui ka sidekriipsudega (`0000-IC8TEM-999`) või kaldkriipsudega; päis `QTC 43/8` täidab seeria.

Ridu otsib väike **närvivõrk**, mis töötab arvutis ilma internetita: see tunneb ära kellaaja, kutsungi ja numbri ka siis, kui mõni märk on rikutud või ümber on muud teksti. Read, milles võrk on kindel, muutuvad roheliseks, teised **kollaseks**: vaadake teksti, seejärel kinnitage nupuga **OK** või küsige **AGN**. Kui sama rida tuleb kaks korda erinevalt, jääb see kollaseks, kuni kaks koopiat kokku langevad.

> ⚠ Tähelepanu: Paljude vastuvõtuvigade korral võib ka roheline rida olla vale: ühe märgi muutumist teiseks võimalikuks (DL5JS → DL6JS) pole tekstist näha. Kahtluse korral küsige AGN. Võrk on treenitud arvutis koostatud RTTY tekstiga, mitte eetrist tehtud salvestistega.

## 9. SSB, häälsõnumid ja QTC

### Häälsõnumid nagu WavPTT-s

SSB-s, FM-is ja AM-is mängib iga klahv F1–F12 ühe WAV-faili, PTT sees. Saatmise ajal vajutatud klahv läheb **järjekorda**: 50 ms paus ja PTT jääb sisse. **Esc** katkestab ja tühjendab järjekorra.

Aknas **Impostazioni › Macro e messaggi vocali…** (Seaded › Makrod ja häälsõnumid…), jaotises Fonia (Kõne):

| Väli | Mida teeb |
|---|---|
| Volume (Helitugevus) | logaritmiline: 0 = vaikus, 1 ≈ fail nii, nagu see on (vaikimisi), 50 ≈ ×32, 100 = ×1000; maksimumi ületavad tipud piiratakse |
| Filtro (Filter) | puudub, 300–2700 Hz (vaikimisi), 500–2400 Hz, 500–2100 Hz: 4. järku Butterworthi ribafilter pärast kompressorit |
| Compressore (Kompressor) | Spento (Väljas), 3 (vaikimisi) … 13 dB: 2:1, tugevaimad tipud langevad nii mitu dB, seejärel sama palju dB taastust |
| Ritardo PTT → voce (ms) (PTT → hääle viide) | ooteaeg PTT sisselülitamise ja sõnumi alguse vahel, 0–300 (vaikimisi 100) |

Iga klahvi jaoks on rida **SSB F1…F12**:

| Element | Mida teeb |
|---|---|
| Etichetta (Silt) | tekst nupul |
| Testo (Tekst) | meeldetuletus, mida sõnum ütleb |
| File WAV (WAV-fail) | fail; **…** abil valite selle ja see kopeeritakse profiili kausta `WAV` |
| ▶ | prooviks kuulamine vaikimisi helikaardil, ilma PTT-ta, valitud helitugevuse, filtri ja kompressoriga |
| ■ | peatab kuulamise |
| composta (kokku pandud) | pärast faili öeldakse kutsung tähthaaval |
| salvestab | nupp salvestab ka QSO, nagu `{LOG}`; kehtib ka ilma WAV-failita, kui ütlete tervituse ise |

**Kokkupandud hääl.** Profiili kausta `voce` (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**, Seaded › Makrod ja häälsõnumid… › Kokkupandud hääl › Ava kaust) pange iga tähe ja numbri kohta üks salvestis: `a.wav` … `z.wav`, `0.wav` … `9.wav` ning `stroke.wav` kaldkriipsu «/» jaoks. Sõnum, mis on märgitud «composta», ütleb nende salvestistega väljal oleva kutsungi.

> ℹ Märkus: Linuxis ja macOS-is eristavad failinimed suur- ja väiketähti: kasutage väiketähti (`a.wav`).

**TCI.** Valikuga **Audio e PTT via TCI** (Heli ja PTT üle TCI; 10. peatükk) lähevad sõnumid helikaardi asemel SunSDR/ExpertSDR transiiverisse üle TCI, koos PTT-ga.

Saatmise ajal näitab F-nupp all paremal `▶ Fn etichetta` (silt). Kui fail puudub, annab programm sellest teada.

### QSO salvesti

Jaotises **Seaded › Transiiver, manipulaator ja heli… › Heli** salvestab **QSO salvesti** iga QSO kohta helilõigu: vaikimisi 10 sekundit enne kuni 15 sekundit pärast logisse salvestamist. Kuni te seda sisse ei lülita, on see väljas. Heli võetakse samas jaotises valitud sisendist, võrgutransiiverite puhul võrgust.

WAV-failid on logi kõrval olevas kaustas, umbes 0,4 MB QSO kohta. Suurima mahu ületamisel (vaikimisi 2 GB logi kohta) kustutatakse vanimad. Uuesti kuulamine: Ctrl+paremklõps QSO-l logis, **▶ Kuula see QSO uuesti**. Taasesitus läheb arvuti kõrvaklappidesse, mitte kunagi transiiverisse, ja peatub, kui saadate; kui see ei käivitu, valige **Uscita per l'ascolto** (Kuulamise väljund) (allpool).

### Viimase 30 sekundi taasesitus

Te ei saanud kutsungist või numbrist aru? Kui jaotises **Impostazioni › Radio, keyer e audio… › Audio** (Seaded › Transiiver, manipulaator ja heli… › Heli) on sees **Riascolto degli ultimi 30 secondi** (Viimase 30 sekundi taasesitus; vaikimisi väljas), laseb **Alt+Y** teil äsja vastuvõetut uuesti kuulda; uuesti vajutades see lõpeb. **Alt+Shift+Y** salvestab selle faili. Sama teeb märk **↺ 30 s** alumisel ribal: klõps kuulamiseks, paremklõps salvestamiseks.

- Heli on ainult mälus, kuni te selle salvestate. Failid `ascolto_…wav` koos kuupäeva, kellaaja, kutsungi, sagedusala ja režiimiga lähevad logi kõrval olevasse helikausta ja ise need ei kustu.
- Teie enda saateid seal pole. Kui saadate, siis taasesitus peatub.
- Seda kuuleb väljundist **Uscita per l'ascolto** (Kuulamise väljund), st arvuti kõrvaklappidest: valige see samas jaotises **Audio** (Heli). Taasesitus ei käivitu, kui see väljund ja **Uscita (verso la radio)** (Väljund (transiiverisse)) on mõlemad valikul «predefinito» (vaikimisi), kui need on sama helikaart või sama nimega või kui valitud helikaarti enam pole. Teade «Riascolto fermo: …» (Taasesitus seisab: …) ütleb põhjuse. Sama kehtib salvestatud QSO-de kohta.
- 12 kHz IF-i puhul ei tule helikaardilt heli, mida uuesti kuulata.

### Mürasummutus vastuvõtul (RNNoise)

> **OLULINE — kuulatakse arvutist, mitte raadiost.** Puhastatud heli tuleb **ainult arvutiga ühendatud kõrvaklappidest või kõlaritest** (väljund, mis on valitud jaotises **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Seaded › Transiiver, manipulaator ja heli › Heli › Kuulamise väljund)). **Raadio** kõlar ja kõrvaklapipesa annavad edasi algset heli koos kogu müraga: programm ei saa seda muuta. Keerake raadio helitugevus maha (või ühendage kõrvaklapid arvutiga), muidu kuulete kahte heli koos, mõnekümne millisekundi võrra nihkes. Esimesel sisselülitamisel tuletab programm seda hoiatusega meelde.

SSB-s, AM-is ja FM-is saab programm vastuvõtu heli puhastada **RNNoise**'iga, väikese närvivõrguga, mis eemaldab kõnest müra (Xiph.Org, BSD-litsents). See on katsefunktsioon, **vaikimisi väljas**.

Tee on: heli raadiost (sama **Ingresso (dalla radio)** (Sisend (raadiost)) mis dekoodritel või raadio võrguheli valikuga **Audio dalla rete** (Heli võrgust)) → 48 kHz → RNNoise 10 ms tükkidena → segamine originaaliga → arvuti **Uscita per l'ascolto** (Kuulamise väljund).

| Märkeruut (Impostazioni › Radio, keyer e audio › Audio) | Vaikimisi | Mida teeb |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (SSB mürasummutus (närvivõrk RNNoise)) | väljas | lülitab sisse puhastatud kuulamise arvuti kõrvaklappides |
| Uscita per l'ascolto (cuffie del PC) (Kuulamise väljund (arvuti kõrvaklapid)) | vaikimisi | arvuti helikaart või kõrvaklapid; **mitte** raadioga ühendatud helikaart (see on saatmiseks). Taasesituse jaoks tuleb see valida, mitte jätta vaikimisi peale |
| Miscela (% di audio ripulito) (Segu (% puhastatud heli)) | 70 | 100 = ainult puhastatud heli; 70 = 70 % puhastatud ja 30 % algset; 0 = ainult algne |
| Riserva audio (ms) (Helivaru (ms)) | 30 | varu sisendi ja väljundi vahel: suurem = vähem katkestusi, aga rohkem viivitust (raadio võrguheliga vähemalt 60) |

**Ctrl+Shift+N** (või klõps `NR`-il alumisel ribal või **Visualizza › Riduzione del rumore in SSB** (Vaade › SSB mürasummutus)) lülitab selle sisse ja välja.

**Ainult kõnes.** CW-s, RTTY-s ja digirežiimides läheb heli läbi **muutmata**: võrk peab püsivaid toone müraks ja eemaldab need (katsetes 0 kuni −50 dB olenevalt tasemest, seega ettearvamatult). Arvuti kõrvaklapid mängivad siiski edasi.

> ℹ Märkus: Sisendhelikaart jääb avatuks ka CW ja RTTY dekoodritele: Windows ja macOS lubavad seda alati; Linuxis on vaja PulseAudiot või PipeWire'i (või ALSA seadet «default» koos dsnoopiga), muidu ei suuda üks kahest seda avada ja programm annab sellest teada.

**Mida oodata** (mõõtmised sünteetilise kõnega, filtreeritud 300–2700 Hz, ja sama riba kahinaga):

| Signaal/müra | Segu 70 % | Segu 100 % |
|---|---|---|
| 20 dB | kahin sõnade vahel −9 dB, kõne muutmata | kahin −16 dB, kõne muutmata, mõned artefaktid |
| 10 dB | kahin −10 dB, kõne −2 dB, arusaadavus muutmata | kahin −26 dB, kõne −2 dB, arusaadavus veidi madalam |
| 5 dB | kahin −10 dB, kõne −4 dB | kõne −6 dB: sõnaosad kaovad |
| 0 dB | eelist pole | eemaldab ka kõne (−14 dB) |

Praktikas: **tugevate ja keskmiste** signaalidega on kuulamine palju vähem väsitav (kahin sõnade vahel kaob); **piiripealsete** signaalidega vähendage segu või lülitage välja, sest võrk võib eemaldada ka nõrga kõne. Seepärast on vaikimisi segu 70 %.

**Viivitus ja CPU.** Umbes 60–70 ms sisendist kõrvaklappideni (10 ms helikaarti, 20 ms võrku, varu, 10 ms väljundit). RNNoise kasutab umbes 1–2 % ühest tuumast (0,12 ms iga 10 ms heli kohta 2,3 GHz Xeonil) ja alla 1 MB mälu. Alumisel ribal näitab `NR 1,2 %` kasutatud CPU-d; hiirega üle liikudes näeb viivitust, tippu, kõne tõenäosust ja helikatkestusi (vea korral ka diagnostikafailis).

**Miks 2018. aasta mudel.** RNNoise'i uusim mudel (2025) eemaldab SSB-kõne, kui madalad sagedused alla 250–300 Hz on ära lõigatud, nagu iga SSB-filter teeb (−20 dB ka puhta kõne puhul); 2018. aasta mudel (RNNoise 0.1.1) jätab selle puutumata. Üksikasjad failis `native/rnnoise/README.md`.

### QTC (WAE)

WAE-võistlustel avatakse **QTC-seanss** klahvidega **Ctrl+Z**; kuni see on suletud, pole selle paneeli näha. Iga Ctrl+Z viib järgmisse olekusse: **vastuvõtt**, **saatmine**, suletud. Suunad, mida juhend ei luba, jäetakse vahele: CW-s ja SSB-s on eurooplasel ainult vastuvõtt, väljaspool Euroopat asujal ainult saatmine. Hiirega saab kasutada kahte nuppu väljade kõrval, **Ricevi QTC** (Võta QTC-d vastu) ja **Trasmetti QTC** (Saada QTC-d), ainult WAE-võistlustel; sisselülitatud nupp on roheline, teine klõps sulgeb seansi.

Jaam, kellelt QTC-sid vastu võtate või kellele neid saadate, on see, mis on all vasakul väljal **Nominativo** (Kutsung).

**Seeria.** `QTC 43/8` tähendab: seeria number 43, milles on 8 QTC-d. Esimene number loendab seeriaid alates 1-st ja selle annab saatja; sellel pole midagi pistmist QSO-de järjekorranumbritega. Saatmisel paneb selle programm, vastuvõtul kirjutate selle ise (või loeb programm selle RTTY tekstist).

**Värvid.** Iga lahter on punane, kui andmed puuduvad, kollane, kui need ei klapi või vajavad kontrollimist, ja **roheline, kui andmed on usutavad**: kellaaeg vahemikus 0000 kuni 2359, usutav kutsung, 1–4-kohaline number. Roheline tähendab «kirjutatud võimalikul kujul», mitte «õigesti vastu võetud»: 6-na kuuldud 5 jääb roheliseks. Vastuvõtul jääb kutsung, mida pole ei MASTER.SCP-s ega logis, kollaseks; kui see on õige, salvestatakse rida ikkagi.

**Vastuvõtt**

| Nupp | Mida teeb |
|---|---|
| Pronto (Valmis) | ütleb, et olete vastuvõtuks valmis (`QRV`) |
| Intest. AGN (Päis AGN) | küsib uuesti päist, st seeria numbrit ja QTC-de arvu |
| AGN 1 … AGN 10 | küsib seda rida uuesti; kui see uuesti tuleb, asendab see eelmise |
| AGN mancanti (Puuduvad AGN) | küsib korraga kõiki puuduvaid või kollaseid ridu; vasakul olevate numbritega valite ise, milliseid |
| Tutto AGN (Kõik AGN) | küsib uuesti kogu seeriat |
| Roger | kinnitab rea vastuvõttu; CW-s ja SSB-s läheb see ise teele, kui vajutate numbril Enter |
| OK | RTTY-s: kollane rida sobib nii, nagu on |
| Salva (Salvesta) | paneb QTC-d logisse ja sulgeb |

**CW**-s ja **SSB**-s kirjutage dikteeritud rida ja vajutage numbril **Enter**: saadetakse roger (CW-s ainult `R`) ja kursor läheb järgmisele reale. SSB-s öeldakse roger häälega või ütleb selle WAV-fail, mis valitakse nupul paremklõpsuga. **RTTY**-s täituvad read vastuvõetud tekstist ise (vt RTTY peatükki).

**Saatmine.** Avamisel on read juba valmis, kõige vanemate veel edastamata QSO-dega: kõige rohkem 10 jaama kohta, mitte kunagi selle jaama enda QSO-d. Juba QTC-na saadetud QSO-d uuesti ei saadeta, isegi kui parandate hiljem selle kutsungit, kellaaega või numbrit; vanade versioonidega tehtud ja imporditud logides võib parandus viia selle tagasi saadetavate hulka: seal kontrollige.

| Nupp | Mida teeb |
|---|---|
| Pronto? (Valmis?) | küsib, kas teine pool on valmis (`QRV QTC?`, RTTY-s `R U QRV BK`) |
| Manda intest. (Saada päis) | saadab päise või kordab seda |
| Manda 1 … Manda 10 (Saada 1 … Saada 10) | saadab selle rea või kordab seda; ✓ = juba saadetud |
| Manda tutto (Saada kõik) | ainult RTTY: päis, kõik read ja kinnituse küsimine |
| Manda scelte (Saada valitud) | kordab vasakul olevate numbritega valitud ridu |
| Prepara dal log (Valmista logist ette) | koostab seeria uuesti |
| Salva (Salvesta) | paneb QTC-d logisse |

CW-s ja SSB-s minnakse üks rida korraga: Enter saadab rea ja läheb järgmisele, teie ootate rogerit. SSB-s loete ise ette; kui teil on tähtede ja numbrite WAV-failid, teeb seda programm.

RTTY-s väljub iga QTC **omaette real**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Vastuvõetud QTC-de salvestamine.** Kui vajutate «Salva» (Salvesta), sulgete paneeli või lähete teise jaama juurde, vaatab programm seeriat:

- kui see on **täielik ja loetav** (nii palju ridu, kui päis ütleb, midagi kollast pole), salvestatakse see ise;
- kui **midagi puudub**, siis küsib, näiteks «Ricevute 5 righe su 10 da W1AW: salvarle o cancellarle?» (Jaamalt W1AW vastu võetud 5 rida 10-st: kas salvestada või kustutada?), koos põhjustega: **Salva** (Salvesta) jätab täielikud read alles, **Cancella** (Kustuta) viskab need ära, **Continua a copiare** (Jätka vastuvõttu; ka Enter ja Esc) viib tagasi seeria juurde.

Read kuuluvad alati jaamale, kes need saadab: kui parandate selle kutsungit, lähevad read kaasa; kui kirjutate teise jaama, tuleb enne need korda saada. Kui programm sulgub avatud seeriaga, ei lähe read kaotsi: uuesti avamisel näete teadet «… righe QTC di … non ancora salvate: Ctrl+Z per riprenderle» (… QTC-rida jaamalt … on veel salvestamata: Ctrl+Z toob need tagasi).

QTC-d jõuavad logisse ja tulemus kasvab alles siis, kui need on salvestatud: 1 punkt QTC kohta, mõlemale. Saatmisel kontrollib «Salva» (Salvesta) kutsungit, seeriat, kellaaegu, numbreid ja piiri 10 jaama kohta. Suunast, mida juhend ei luba, antakse teada, kuid seda ei keelata. Cabrillos on need ridadena `QTC:`.

Rogeri, AGN-i, valmisoleku ja lõpetamise tekste saab muuta paremklõpsuga vastaval nupul.

**QTC-d logis.** Igal QTC-l on logis oma rida, ajalises järjekorras ja teist värvi: veerus Modo (Režiim) on «RQTC» (vastu võetud) või «SQTC» (saadetud), nagu N1MM-is, veerus Nominativo (Kutsung) jaam, kellega selle vahetasite, kontrollnumbri veergudes seeria, kellaaeg, kutsung ja number, rea lõpus «QTC ricevuto» (QTC vastu võetud) või «QTC mandato» (QTC saadetud). Topeltklõps või paremklõps selle parandamiseks, Del kustutamiseks (küsib kinnitust); Ctrl+Shift+Z võtab muudatuse tagasi ja eemaldab koos salvestatud seeria ühe korraga.

**QTC-aken (Alt+Q).** Avab eraldi akna väljal oleva kutsungi jaoks või, kui väli on tühi, viimase QSO jaoks. Eurooplasele avaneb see režiimis **Ricezione** (Vastuvõtt): seerial on juba võimalike ridade arv (nt «/10» või «/3», kui olete juba 7 vastu võtnud) ja kursor seeria numbril, mille annab saatja; read üle 10 QTC piiri jaama kohta on välja lülitatud. CW-s ja SSB-s kirjutage dikteeritud read (Enter numbril = järgmine rida); RTTY-s klõpsake vastuvõetud teksti ridadel või kleepige need väljale «Riga» (Rida). **Ctrl+Enter** salvestab seeria; akna sulgemisel kehtivad samad reeglid mis paneelil. Väljastpoolt Euroopat (või kui valite «Invio» (Saatmine)) valmistab aken järgmise seeria ette veel edastamata QSO-de **järjekorrast**: kõige rohkem 10, mitte kunagi jaama enda QSO-sid, selle jaamaga järelejäänud QTC-de piires, viimasele saadetule järgneva seerianumbriga; **Trasmetti serie** (Saada seeria) saadab selle (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Märgi edastatuks) salvestab selle ja valmistab ette järgmise.

**Meeldetuletus.** Pärast QSO-d jaamaga, kes saab teile veel QTC-sid anda, ilmub «QTC? 3 ancora possibili con W1AW» (QTC? veel 3 võimalikku W1AW-ga); **Shift+Alt+Q** saadab «QTC?» CW-s või RTTY-s (kõnes küsitakse häälega). Kutsungi kirjutamisel ütleb väljade all olev rida «QTC: 7 ricevuti, 3 ancora possibili» (QTC: 7 vastu võetud, veel 3 võimalikku).

**QTC-de suund.** CW ja SSB: ainult mitte-eurooplastelt eurooplastele. RTTY: DARC-i reeglid (§12) ütlevad «Only QTC traffic must be performed between different continents», st eri mandrite jaamade vahel; eurooplase jaoks on see sama mis «ainult ülejäänud maailmaga». Eurooplane võib neid RTTY-s seega vahetada kogu maailmaga väljaspool Euroopat, kuid juhend lubab ka näiteks suunda Jaapan–Ameerika Ühendriigid: programm järgib juhendit.

**Kordajate kaal.** WAE-s annab uus riik 80 m-l ×4, 40 m-l ×3 ning 20, 15 ja 10 m-l ×2: väljade all olev rida ja band map näitavad seda («+4 molt.» (+4 kord.)). Eurooplaste jaoks loetakse W, VE, VK, ZL, ZS, JA, BY, PY ja Aasia Venemaa kutsungipiirkondade kaupa: portatiivne K1ABC/6 loeb kaldkriipsu järel oleva piirkonna alla (W6).

## 10. Transiiver, PTT, TUNE, võrgutransiiverid, võimendid, rotaatorid

Kõik seadistatakse aknas **Impostazioni › Radio, keyer e audio…** (Seaded › Transiiver, manipulaator ja heli…); OK-ga käivitub ühendus kohe uuesti. Iga välja on kirjeldatud 15. peatükis.

### Transiiveri ühendus

| Ühendus | Kasutus |
|---|---|
| nessuna radio (transiiverit pole) | sagedust ja režiimi muudetakse käsitsi |
| porta COM / USB (Hamlib) (COM / USB-port) | Hamlib YA-CONTEST-i sees. Valikuga **Porta condivisa** (Jagatud port) avab YA-CONTEST pordi ja Hamlib töötab sisemise silla kaudu: CAT, PTT, CW ja FSK võivad olla samas pordis (nt IC-7300) |
| Icom in rete LAN (Icom LAN-võrgus) | RS-BA1 protokoll nagu wfview's: YA-CONTEST logib sisse UDP kaudu ja Hamlib räägib CI-V-d kohaliku silla kaudu |
| Kenwood TS-890 / TS-990 in rete LAN (LAN-võrgus) | KNS: YA-CONTEST logib sisse ja Hamlib räägib CAT-i kohaliku silla kaudu |
| rigctld esterno (väline rigctld) | Hamlibi deemon kirjutatud aadressil (vaikimisi 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (kaugserver) | jaama transiiver läbi transiiveri kõrval oleva IP-TRX-CTRL-serveri: CAT, PTT, CW ja heli krüpteeritult üle võrgu (vt «Kaugjaam IP-TRX-CTRL-iga») |

Transiiverite loend tuleb laaditud Hamlibi teegist (muidu failist `data/hamlib_rigs.csv`): eespool Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache, seejärel muud tootjad. Otsimiseks kirjutage esimesed tähed. Sulgudes olev number on Hamlibi mudel.

Kui transiiver ei vasta või USB-kaabel tuleb lahti, proovib programm ise uuesti: kui ühendus taastub, pole vaja seadeid uuesti avada. Loetud sagedus läheb ribale; transiiveri režiim muudab programmi režiimi (ainult FT8/FT4 võistlusel või sisselülitatud WSJT-X-iga loetakse DATA/USB FT8/FT4-ks). Programm mäletab viimast sagedust igal sagedusalal ja režiimis. Kui transiiver keeldub sagedusest (sagedusala, mida tal pole, piir ületatud), lähevad ekraan ja logi tagasi tegelikule.

**DATA tähendab.** Paljud transiiverid kasutavad DATA-režiimi (USB-D, LSB-D) nii RTTY kui ka arvutist saadetavate häälsõnumite jaoks. Jaotises **Impostazioni › Radio, keyer e audio…** (Seaded › Transiiver, manipulaator ja heli…) valige, mida see logi jaoks tähendab: **secondo il contest** (võistluse järgi; vaikimisi), **RTTY** või **SSB**. «Secondo il contest» tähendab SSB-d kõnevõistlustel, kus pole RTTY-d ega digirežiime, ja RTTY-d teistel. SSB puhul jääb transiiver DATA-sse.

**CAT katkes.** Kui transiiver enam ei vasta, muutub sagedus punaseks koos kirjaga «CAT perso» (CAT katkes) ja logi jätkab viimati loetud sagedusega. Esimese QSO juures küsib aken «Su che banda era il QSO con …?» (Millisel sagedusalal oli QSO jaamaga …?): ← → muudab sagedusala, ↑ ↓ režiimi, Enter kinnitab, Esc jätab nii nagu on; seejärel enam ei küsita, kuni CAT tagasi tuleb. Nii peetud QSO-del on veerus Banda (Sagedusala) «⚠» ja need lähevad ülevaatamist vajavate hulka (5. peatükk). Kui CAT tagasi tuleb, läheb ekraan jälle transiiveriga kokku. Lülitatakse välja valikuga **Se il CAT cade** (Kui CAT katkeb) (15. peatükk).

**IC-9700: MAIN ja SUB.** Programm töötab MAIN-iga, kust saadetakse. Kui muudate sagedusala transiiveri esipaneelilt, samuti ühendumisel, võib ilmuda **ascolto 432,200 ?** (kuulamine 432,200 ?): veel pole teada, kas valisite SUB-i või vahetas sagedusala MAIN.

- **Programm kontrollib seda ise** enne saatmist, numbri andmist või salvestamist: läheb hetkeks MAIN-ile ja tuleb SUB-ile tagasi.
- Kui MAIN on teisel sagedusalal, siis sõnum välja ei lähe ja QSO-d ei salvestata. Logi, number ja rotaator lähevad sellele sagedusalale: vaadake numbrit ja korrake.
- Kui transiiver juba saadab või ei vasta, siis ei saadeta ega salvestata: vabastage PTT ja korrake.
- **Klõps kirjal «ascolto»** (kuulamine) otsustab selle kohe: sealtpeale on MAIN sagedusel, mida kuulate.

> ⚠ Tähelepanu: Käsitsi antud PTT puhul ei saa programm enne kontrollida. Pärast sagedusala muutmist esipaneelilt klõpsake kirjal **ascolto** (kuulamine) ja alles siis saatke: seni jäävad võimendi ja rotaator eelmisele sagedusalale.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (kuni ±9900 Hz), näidatakse transiiveri olekus.

**Oma filter igale režiimile.** Kui režiim muutub, kas programmist või transiiverist, saadab YA-CONTEST transiiverile selle režiimi filtri laiuse: vaikimisi 600 Hz CW-s, 250 Hz RTTY-s, 2400 Hz SSB-s. **Ctrl+Shift+F** (või klõps kirjal «Filtro … Hz» alumisel ribal) lülitab kitsalt laiale ja tagasi; kui muudate filtrit transiiverist, jääb teie valik kehtima kuni režiimi vahetamiseni. Igal transiiveril on oma laiused: kui see valib küsitust kitsama, proovib programm järgmist. Saatmise ajal filtrit ei puudutata; AM-is ja FM-is jääb transiiveri oma. Töötab Hamlibiga (kaabel ja võrk), rigctld-ga ja IP-TRX-CTRL-iga, kui transiiver seda võimaldab.

**RTTY filter ja toonid.** FSK-s (transiiver RTTY-režiimis) seab filtri keskele transiiver ise oma marki järgi. AFSK-s on transiiver LSB andmerežiimis ja selle filtri keskpunkt on 1500 Hz: kui mark on 2125, lõikaks 250 Hz filter toonid ära, seepärast küsib programm laiust, kuhu need sisse mahuvad (1700 Hz). Et AFSK-s tõesti 250 Hz kasutada, valige mark **1415** ja shift 170: toonid langevad filtri keskele.

### Võrgutransiiverid LAN-heliga

Võrgus olevate Icomi ja Kenwoodi jaoks kirjutage transiiveri IP-aadress, port (0 = standardne: Icom 50001, Kenwood 60000), kasutaja ja parool. Valikuga **Audio dalla rete** (Heli võrgust) käivad vastuvõtt (CW, RTTY, koskvaade) ning AFSK, häälsõnumite ja TUNE saatmine üle LAN-i, ilma helikaardita. Icom: transiiveri helivoog (port 50003). Kenwood: KNS VoIP (UDP-port 60001; transiiveri menüüs tuleb modulatsiooni allikaks määrata LAN).

> ⚠ Tähelepanu: Heli üle võrgu on veel katsetamisel: vormingud on võetud wfview'st ja open890-st. Kenwoodi puhul, kui transiiveriga on ühendatud teine programm (ARCP-890), keeldub transiiver ühendusest.

**Nagu IP-TRX-CTRL-is.** Otseühendus võrgus olevate transiiveritega kasutab mõnda IP-TRX-CTRL-i (autor IC8TEM) lahendust:
- Icom: voogude päringus on alati transiiveri täielik identifikaator (16 baiti), nagu IP-TRX-CTRL-is ja MSHV-IC8TEM-is: IC-7300MK2 vajab seda;
- Icom: heli ei küsita kunagi 24 kHz-ga (transiiverid aktsepteerivad seda kombinatsiooni, aga ei saada siis heli): kasutatakse 16 või 48 kHz;
- Icom: **transiiveri skoop** (CI-V käsk 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) tuleb võrgu CI-V voos ja muutub panadapteriks: **Impostazioni › Radio › Panadapter › Sorgente** (Seaded › Transiiver › Panadapter › Allikas) all vali «Spettro della radio» (Transiiveri spekter). Skoobi read Hamlibini ei jõua. Kui transiiver lõpetab nende saatmise (muudatused skoobi seadetes), lülitab programm need 5 sekundi pärast uuesti sisse;
- Kenwood TS-890S: heli transiiverisse algab sumbutatult (0,09, open890rc mõõtmine, mille IP-TRX-CTRL üle võttis), sest transiiver jõuab täisskaalani palju enne täis-PCM-i. Kontrolli esimesel korral ALC-d.

### Kaugjaam IP-TRX-CTRL-iga

**IP-TRX-CTRL**-iga (IC8TEM-i programm) töötab transiiveri kõrval olev arvuti **serverina**: see juhib transiiverit (Hamlib, võrgus olev Icom või Kenwood, TCI) ja saadab selle heli. Ühendusega **IP-TRX-CTRL (server remoto)** (kaugserver) asendab YA-CONTEST IP-TRX-CTRL-i graafilist klienti: see räägib otse selle protokolli, seega **pole vaja virtuaalseid jadaporte** ega vahepealseid programme. Logija on operaatori arvutis, transiiver kodus või klubis.

**Mis läbi läheb.**
- **CAT**: sagedus, režiim, split (VFO B). Kaugtransiiveri sagedus on programmi tavaline sagedus: band map, logi, klaster, UDP RadioInfo sagedusala dekoodritele järgivad kaugtransiiverit.
- **PTT**: programmist (makrod, häälsõnumid, TUNE, käsitsi PTT); YA-CONTEST uuendab seda iga 250 ms järel ja server vabastab selle ise 1 sekundi pärast ilma uuenduseta (ühendus katkes saate ajal). Arvuti PTT-meetod (DTR/RTS, VOX) siin ei loe: PTT käib alati läbi serveri.
- **CW**: makrod ja trükitud tekst lähevad välja tekstina, YA-CONTEST-i kiirusega. Server saadab selle seal valitud meetodiga (transiiveri manipulaator CAT-i kaudu või võti DTR/RTS-il): YA-CONTEST ei pea seda teadma. Alumisel ribal («Remoto…» vihjes) ja seadetes on näha, kuidas server töötab, näiteks «PTT CAT · CW via CAT».
- **Heli kõrvaklappides**: vastuvõtt saabub tihendatult (Opus, 16 kbit/s, 8 kHz) ja läheb CW- ja RTTY-dekoodritele, kosele ja **arvutiga ühendatud kõrvaklappidesse** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC (Seaded › Transiiver › IP-TRX-CTRL › Arvuti kõrvaklapid)). Sisselülitatud mürasummutusega (Ctrl+Shift+N) läbib see SSB-s, AM-is ja FM-is RNNoise'i.
- **Mikrofon ja sõnumid**: SSB-s, AM-is ja FM-is läheb PTT ajal arvuti mikrofon transiiverisse; häälsõnumid (WAV), AFSK ja TUNE lähevad võrguheli kaudu ning neil on mikrofoni ees eelis.
- **Panadapter** (lairibavoog, valikuline): transiiveri spekter, kui server seda pakub (serveris: Seaded › Panadapter). Panadapteri allikas: «Spettro della radio» (Transiiveri spekter).

> ⚠ Tähtis: Kaugtransiiveri heli kuuleb ainult kõrvaklappidest või kõlaritest, mis on **arvutiga ühendatud**. Transiiver on kaugel: selle kõrvaklappide pesa ja kõlar on jaamas.

**Kaugtransiiveri juhtimine.** Transiiveri riba all oleval paneelil on, kuni server on ühendatud:
- **ATU**: transiiveri antennituuner, sisse lülitatud või möödaviigul (server 0.6.3 või uuem; tuhm, kui transiiver sellest ei teata);
- **FIL**: filtri laius, mis transiiveril tegelikult on; muutmiseks klõpsake;
- **Vabasta SWR-lukustus**: ilmub, kui server on saate kõrge SWR-i tõttu peatanud. Kontrollige antenni ja seejärel vabastage lukustus.

Kui tuuner on saadaval, käivitab nupp **TUNE** kaugtransiiveri häälestamise. Serveriga **0.6.3** võib häälestamine saatmise mõneks minutiks blokeerida: uuendage server versioonile 0.6.4. Kaugjaama rotaatoreid kirjeldab jaotis «Rotaatorid» (server 0.6.5 või uuem).

**Saate ajal QSY-d pole.** Saate ajal (programmi PTT või transiiver serveri järgi saates) ei saa sagedust, režiimi ega splitti muuta: programm ütleb seda hoiatusega. Ka server keeldub (IP-TRX-CTRL-i valik «saate ajal sagedust ei muudeta»).

**Serveri ettevalmistamine (üks kord).**
1. Paigalda transiiveri arvutisse IP-TRX-CTRL (versioon 0.3.6 või uuem; proovitud 0.5.4-ga) ja seadista see **serveriks** koos transiiveri ja heliga.
2. **Impostazioni › PORTE APERTE SUL ROUTER** (Seaded › RUUTERIS AVATUD PORDID) all vali kaks fikseeritud porti, **Controllo** (Juhtimine, TCP) ja **Audio** (Heli, TCP ja UDP), ning vajuta **Usa queste porte** (Kasuta neid porte). Ilma fikseeritud portideta valib server igal käivitusel uued ja YA-CONTEST ei teaks neid.
3. Väljastpoolt kodu: suuna jaama ruuteris kaks porti serveri arvutisse (või kasuta VPN-i). Kohtvõrgus pole midagi vaja.

**YA-CONTEST-i ühendamine.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Seaded › Transiiver, manipulaator ja heli › Ühendus): «IP-TRX-CTRL (server remoto)».
2. Kaart **IP-TRX-CTRL**: serveri aadress (IP, nimi või VPN-aadress), juhtimisport ja heliport.
3. **Abbinamento** (Sidumine), ainult üks kord: ava serveris «Abbina un nuovo client» (Seo uus klient) ja kirjuta YA-CONTEST-i **10-kohaline number** (kehtib 10 minutit), siis **Abbina** (Seo). Teise võimalusena serveri **fikseeritud 12-kohaline kood**, kui see on sisse lülitatud (nii seotud kliendid alustavad tavaliselt režiimis **ainult kuulamine**: need lubatakse serveris). Võrdle näidatud sõrmejälge (nt «BA7E 5C3B AB82 5F24») serveri omaga, siis **OK**.
4. Vali arvuti kõrvaklapid ja mikrofon ning **Flusso a banda larga** (Lairibavoog).

Serveri automaatset otsimist MQTT-maaklerite kaudu, portide tsüklit ja IP-TRX-CTRL-i graafilise kliendi UPnP-d YA-CONTEST-is pole: aadress ja pordid kirjutatakse käsitsi.

**Lairibavoog: Automatico / Sempre / Mai (Automaatne / Alati / Mitte kunagi).** Käsud ja heli kõrvaklappides lähevad alati läbi; panadapter (ja veidi parem heli transiiverisse, Opus 24 16 kbit/s asemel) ainult siis, kui liin peab vastu.
- **Automatico** (Automaatne, soovitatav): iga 2 sekundi järel mõõdab programm viivitust (ping), värinat ja helikadu ning kui suur osa oodatud helist kohale jõuab. Kui kahel järjestikusel mõõtmisel ületab kadu 3 %, värin 40 ms, viivitus 400 ms või jõuab kohale alla 85 % helist, **peatatakse** lairiba: jäävad ainult käsud ja heli kõrvaklappides. See naaseb pärast 10 sekundit head liini (kadu alla 1 %, värin alla 20 ms, viivitus alla 250 ms); iga uus peatamine kahekordistab ooteaja (kuni 2 minutit), et panadapter ei tuleks ega läheks pidevalt. Need on samad läved nagu IP-TRX-CTRL 0.6.0-s.
- **Sempre** (Alati): panadapter läheb läbi ka halva liini korral (võib helilt ribalaiust võtta).
- **Mai** (Mitte kunagi): ainult käsud ja heli kõrvaklappides (aeglased, mahupõhised mobiililiinid).

**Alumisel ribal** kuvatakse «Remoto: banda larga» (Kaug: lairiba) või «Remoto: solo comandi e audio» (Kaug: ainult käsud ja heli, esile tõstetud), mõõtmised vihjes; panadapteris kuni spektri saabumiseni põhjus («banda larga sospesa, collegamento instabile» (lairiba peatatud, ühendus ebastabiilne)).

**Teised kliendid.** IP-TRX-CTRL-server laseb korraga saata ühel operaatoril. Kui keegi on juba seal, saab YA-CONTEST «server occupato» (server hõivatud) ja proovib ise iga 30 sekundi järel uuesti või läheb režiimi **ainult kuulamine** (heli ja transiiver, saatmiseta). Kui transiiveri juures saadab kohalik operaator, blokeerib server kaugsaate mõneks minutiks ja ütleb seda.

**Turvalisus.**
- Kogu liiklus (käsud, heli, spekter) on krüpteeritud **AES-256-GCM**-iga; igal seansil on uued võtmed (ECDH P-256 vahetus, autenditud sidumisvõtmega: kes võtme varastaks, ei saaks varem salvestatud seansse dekrüpteerida).
- **Sidumisvõti** on YA-CONTEST-i seadetes (impostazioni.json ja selle koopiad `.buona` ja `.illeggibile`) nagu transiiverite ja teenuste paroolid: ära anna neid faile teistele. Juurdepääsu eemaldamiseks: serveris «togli l'accesso» (eemalda juurdepääs) sellele kliendile, YA-CONTEST-is «Dimentica» (Unusta).
- Numbrid ja võtmed ei lähe kunagi logidesse: `diagnosi/remoto.log` sisaldab ainult liini olekuid ja mõõtmisi.
- Serveri **fikseeritud kood** on mugav, aga vähem turvaline kui ajutine number: anna seda ainult usaldusväärsetele inimestele. Server peatab sidumise pärast liiga paljusid valesid koode.
- Serveri internetti avatud pordid võtavad vastu ainult seotud kliente; VPN-iga pole vaja neid avada.
- CW ja PTT üle otsustab alati server: maksimaalne saateaeg, SWR-kaitse (kõrge SWR-i korral saade blokeeritud, vabastamine serverist), kohaliku operaatori eesõigus.

### SDRplay CW vastuvõtul ja diversity

Nagu NBMODES-IC8TEM-is, võib SDRplay vastuvõtja (RSP1A, RSPdx, RSPduo…) transiiverit CW vastuvõtul toetada. Vaja on SDRplay API-t, mis paigaldatakse SDRplay veebilehelt: see ei kuulu YA-CONTESTi koosseisu. See lülitatakse sisse kohas **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Seaded › Transiiver, manipulaator ja heli… › SDRplay CW vastuvõtul), kui CW dekooder on sees.

- SDR järgib transiiveri sagedust ise. Selle kese on signaalist 25 kHz kõrval, et keskel olev häire seda ei kataks.
- **LO lock** (vaikimisi sees, nagu SDRuno nupp LO LOCK): SDR-i kese (LO) jääb paigale ja liigub ainult kanal; uuesti tsentreeritakse ainult siis, kui sagedus väljub vastuvõetavast ribast. Väljas: uuesti tsentreeritakse ka siis, kui signaal läheneb keskele.
- IQ-andmetest saadakse CW kanal, filtriga sama laiaga kui transiiveril ja samal toonil (pitch).
- **Diversity** sees: transiiver ja SDR töötavad koos. Programm mõõdab pidevalt nende kahe vahelist viivitust (helikaart USB vastu) ja kompenseerib selle; iga 10 ms järel kuulab dekooder parema signaaliga vastuvõtjat ja vahetab vähem kui viiendiku sekundiga, kui üks kahest hääbub (fading). CW real on näha, kumb võtab vastu, mõlema signaali-müra suhe ja viivitus.
- Diversity väljas: dekooder kuulab ainult SDR-i.

> ℹ Märkus: Diversity töötab transiiveri heliga helikaardilt. Võrgus olevate transiiveritega (LAN-heli) saab kasutada SDR-i üksi.

**TCI ja ExtIO.** Panadapteril ja skimmeritel on neli I/Q allikat: SDRplay, IC-7610 (allpool), TCI ja ExtIO. Allikas valitakse aknas **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Seaded › Transiiver, manipulaator ja heli… › Panadapter › I/Q allikas).

- **TCI (SunSDR ja ühilduvad)**: I/Q tuleb ExpertSDR-ist võrgu kaudu, ilma muude programmideta. Lülita ExpertSDR-is TCI sisse, kontrolli välja **Indirizzo TCI** (TCI aadress) ning vali **TCI: ricevitore** (TCI: vastuvõtja; 0 = esimene) ja **TCI: larghezza dell'I/Q** (TCI: I/Q laius; 48, 96, 192 või 384 kHz). Spektri kese on sama mis ExpertSDR-is; YA-CONTEST nihutab seda ainult siis, kui transiiveri sagedus läheb vastuvõetavast ribast välja. Kui ühendus katkeb, proovib programm ise uuesti.
- **ExtIO (Winradi/HDSDR-i DLL, ainult Windows)**: kirjuta väljale **ExtIO: DLL del ricevitore** (ExtIO: vastuvõtja DLL) tootja antud 32- või 64-bitise DLL-i asukoht. DLL ei ole YA-CONTEST-iga kaasas ja töötab eraldi programmis: kui see hangub, töötab logi edasi. **ExtIO: finestra della DLL** (ExtIO: DLL-i aken) näitab selle juhtnuppe (võimendus, antenn, diskreetimissagedus); seaded jäetakse järgmiseks korraks meelde.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Vaade › Panadapter (SDRplay / IC-7610)…) avab eraldi akna (seda saab teisele ekraanile liigutada) kogu SDR-i vastuvõetava riba spektri (üleval) ja koseriba (all) kuvaga (vaikimisi 192 kHz), ka väljaspool CW-d: kui SDR ei ole veel sees, lülitatakse see panadapteri jaoks sisse. Aken avaneb ainult siis, kui sa selle valid: kui valitud allikas puudub, kasutab see transiiveri spektrit või, kui seda pole, transiiveri heli.

- ülal olev skaala on tegelikus sageduses, ka transverteritega (transiiveri või SDR-i omaga);
- **oranž joon** on transiiveri sagedus; hiire all näitab punktiirjoon selle punkti sagedust;
- **klõps** signaalil: transiiver läheb sellele sagedusele (transiiveri transverteriga õigele vahesagedusele);
- **suum**: laiuse menüü (**kõik**, 100, 50, 20, 10, 5 või **3 kHz**) koondab spektri transiiveri sageduse ümber; ka **+ / −** või **Ctrl + hiireratas**. Umbes alla 30 kHz arvutatakse SDR-i või IC-7610 I/Q korral spekter uuesti peenemalt ja kaks 50 Hz vahega CW-jaama paistavad eraldi; kui spekter tuleb transiiverist valmis kujul, suurendatakse ainult joonist. Vaade järgib transiiverit ja valitud laius jääb püsima;
- **hiireratas**: skaala dünaamika (20 kuni 100 dB); **Shift + hiireratas**: baastase;
- kui **LO lock** on sees, jääb aken paigale, kuni transiiver liigub vastuvõetava riba sees; see nihkub ainult siis, kui sagedus väljub servadest.

**Split panadapterist.** **Paremklõps** spektri punktil: raadio saadab sellel sagedusel ja jääb vastuvõtule sinna, kus on (split VFO B-ga, Hamlibi või rigctld kaudu). Saatesagedus on **punane punktiirjoon** (all ja ülemisel ribal «TX» ja sagedus). Spliti väljalülitamiseks: **paremklõps punasel joonel** või nupp **Split off**. Kui saatmine majakate lõikudes on blokeeritud (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Seaded › Transiiver, manipulaator ja heli… › Transverter › Majakad)), lükatakse split neis lõikudes hoiatusega tagasi; splitis kontrollib majakablokeering saatesagedust, mitte vastuvõtusagedust. Saatmise ajal splitti ei tehta.

**Spotid spektril.** Clusteri spotid ilmuvad spektri kohale oma sagedusele, nagu band mapis: kutsung oleku järgi värvitud (kordaja, kordus läbi kriipsutatud, uus), sildid mitmele reale jaotatud, et need ei kattuks (mis ruumi ei leia, jäävad sagedusele kriipsuna). **Klõps kutsungil** = QSY, kutsung välja ja S&P, nagu band mapis; hiir sildi kohal näitab, kes spotis, ja kommentaari. Riba kast **Spot** peidab need.

**UKV-võistlused: ON4KST vestlus ja cluster.** Kui moodul **YA-CONTEST-VHF** on avatud ja ühendatud ON4KST vestlusega, jõuavad võistluse sagedusala sagedust sisaldavad sõnumid («QRV 144.300», «cq 144,050 cw», «144300», ka lühend «.370», mis kehtib praegusel sagedusalal) panadapterisse: jaam ilmub spektrile **lilla** sildi ja raamiga. UKV-võistlustel (sagedusalad alates 50 MHz) on paremal **veerg** sagedusega ON4KST sõnumite (märgitud KST) ja sagedusala clusteri spotidega, uusimad üleval; klõps real = QSY ja kutsung välja. Kast **Elenco** (Loend) näitab või peidab selle. Kui te ei soovi, et vestluse tekst jaamu liigutaks, lülitage VHF-mooduli seadetes välja **Tuvasta sõnumites teatatud sagedused**.

**Kiirus, keskmistamine ja värvid.** Panadapteri ribal ja **Impostazioni › Radio, keyer e audio… › Panadapter** (Seaded › Transiiver, manipulaator ja heli… › Panadapter) all:

- **righe/s** (rida/s): koseriba kiirus (2 kuni 40 rida sekundis);
- **media** (keskmine): spektri keskmistamine umbes N rea peale (1 = puudub): rahulikum joon näitab nõrku signaale paremini;
- koseriba **colori** (värvid): **blu notte** (öösinine) (vaikimisi) ja **NBMODES default**, samad mis NBMODES-IC8TEM-is, seejärel klassikaline, tuli, hallid, fosfor, vikerkaar; spektrijoon on roheline nagu NBMODES-IC8TEM-is.
- **scala fissa** (fikseeritud skaala) (ei kohandu ise): **baastase** (dB) on koseriba tumedaim värv ja spektri põhi, **dünaamika** (dB) ulatub baastasemest heledaima värvini. **base − / base +** (või **Shift + hiireratas**) nihutavad baastaset, **hiireratas** muudab dünaamikat; **base = rumore** (baas = müra) seab baastaseme üks kord praegusest mürast veidi allapoole, seejärel jääb see paigale. Kast **Auto** (vaikimisi väljas) paneb baastaseme mürale järgnema. Tase ja dünaamika jäävad salvestatuks.

Avamisel täitub koseriba ülalt: allpool on paleti madalaim värv, kuni ajalugu jõuab alla. Märkeruuduga **Alati nähtav** avaneb panadapter koos programmiga ise uuesti samas kohas ja jääb põhiakna kohale. **Vaade › Logi üleval ja spekter all** paigutab kaks akent teineteise kohale kogu ekraanil (vaja on vähemalt 1000 punkti kõrgust ekraani).

**CW skimmer.** Nii KL-il kui ka UKV-l, võistlustel, kus on CW, ja kõigi nelja I/Q allikaga, kuni SDR võtab vastu (panadapter avatud või CW vastuvõtt SDR-ist), dekodeerib YA-CONTEST ise kogu vastuvõetava sagedusala CW-d: leiab mürast kõrgemal olevad kitsad kandjad (tugevaimad esimesena, vaikimisi kuni 24 korraga), dekodeerib igaühe klassikalise dekoodriga ja eraldab neist kutsungid. **UKV-l pole CQ kutsumine vajalik:** näidatakse ka side sees loetud kutsungeid, isegi kui mujale suunatud antenniga kuulete ainult üht pooltest. Nii saate antenni pöörata ja proovida ühega neist sidet pidada. KL-il ei lähe band mapi see, kes vastab teisele jaamale. Valik on **Filtri › Skimmer: anche chi è in QSO** (Filtrid › Skimmer: ka need, kes on QSO-s) (11. peatükk). Kutsujal on **täidetud** romb ja tekst «CQ»; sidet pidaval jaamal on **tühi** romb ja «in QSO» (QSO-s) (alati pole teada, kumb kahest parasjagu saadab: «IK1ABC 599012» ütleb IK1ABC korrespondent). Iga kutsungit **kontrollitakse**: kui see on tuntud (MASTER.SCP, lokaatorite andmebaasid, logi, band map, ON4KST vestlus), lisatakse see kohe; kui see on tundmatu, lisatakse see ainult siis, kui seda on loetud kaks korda või kui see kutsub CQ-d, ja sellel on «?», kuni seda kuuldakse uuesti rohkem kui minut hiljem. Juba kontrollitud jaama vigased koopiad samal sagedusel jäetakse kõrvale. Kohe järel saadetud lokaator läheb kõrvale (SKM JN45). Skimmeri spotidel on kutsungi ees **helesinine romb** (täidetud või tühi) ja paremal «SKM» koos kiirusega; panadapteris on sildil punktiirraam ja külgveerus tähis SKM. Sagedus on kandja tegelik sagedus (transverteritega). Kutsungid, mis lõpevad **/B**-ga, on **majakad**, ja seda on ka kõik dekodeeringud majakate lõikudes (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): **merevaigukarva**, kaldkirjas, sõnaga «beacon»; need pole uued ega kordajad, Ctrl+Üles/Alla jätab need vahele ja klõps viib ainult raadio neid kuulama, ilma kutsungita väljal. Sama kehtib klastrist tulevate majakate kohta: need tuntakse ära /B, lõigu või kommentaaris oleva sõna «beacon» järgi. Kui see on välja lülitatud, **lülitub see ise sisse**, kui spektris on näha CW signaale (seadetes **CW skimmer automaatselt**); kui lülitate selle käsitsi välja, jääb see välja järgmise käivitamiseni. Panadapteri riba kast **Skimmer CW** lülitab selle sisse või välja (kõrval: avatud kanalid ja leitud kutsungid); **Impostazioni › Radio, keyer e audio… › Panadapter** (Seaded › Transiiver, manipulaator ja heli… › Panadapter) all on ka **kanalite** arv ja **minimaalne SNR** (vaikimisi 10 dB, mõõdetud umbes 100 Hz kanalis). Dekodeerimine tuleb hästi toime signaalidega alates umbes 6 dB üle müra 500 Hz ribas; sellest allpool või tugeva QSB ja ebaühtlase käsitsi manipuleerimise korral võib see märke kaotada või valesti lugeda: «?»-ga kutsung band mapis võib olla vale (seda pole MASTER.SCP-s, kuid sarnane on).

**SSB hääled.** Kui panadapter on avatud, tuvastab programm SSB-ga võistlustel spektri järgi, kus keegi räägib, häält kuulamata, ja paneb band mapile sellele sagedusele **SSB?**. Kui hõivatud ala ulatub 1500 Hz-ni, määratakse sagedus SSB-le: märgist saab **SSB**, laius kõrval, ja spektris on näha hõivatud lõik. Klõps (või Ctrl+Üles/Alla) viib transiiveri sinna, väljale midagi kirjutamata. Märk ei ütle, kes see on. Kui see on kuni 500 Hz kaugusel S&P-s töötatud jaamast, mida nähti vähem kui pool tundi tagasi, muutub see halliks, «forse IK2ABC» (võib-olla IK2ABC): Ctrl+Üles/Alla jätab selle vahele, klõps viib sinna ikkagi, sest seal võib olla keegi teine. Halli saab välja lülitada menüüst **Filtrid**. Märk kaob 20 sekundit pärast viimast häält ja ilmub tagasi, kui keegi jälle räägib. Selle saab välja lülitada valikust **Filtrid › Märgi panadapteril nähtud hääled (SSB?)**; sekundeid saab muuta jaotises **Seaded › Võrk… › Band map**. Vaja on umbes 6–10 dB üle müra olevaid signaale ja vähemalt 12 kHz laiust spektrit; sagedus on õige umbes 100–200 Hz täpsusega. Töötab ka VHF-mooduli panadapterist.

**RTTY skimmer.** Samade nelja allikaga leiab see võistlustel, kus on RTTY, 170 Hz vahega toonipaarid ja dekodeerib korraga kuni 8 jaama kiirusel 45,45 Bd. Kutsungid lähevad band mapi samade reeglite järgi nagu CW skimmeril, märkusega «RTTY». Spoti sagedus on **mark**-tooni sagedus: ühe klõpsuga läheb transiiver õigesse kohta nii FSK-s kui ka AFSK-s LSB-l. Seda saab eraldi sisse ja välja lülitada kastiga **Skimmer RTTY** panadapteri ribal või seadetes.

**Transiiveri spekter Kenwoodi ja Yaesuga.** Allikaga «Spettro della radio» (Transiiveri spekter) näitab panadapter transiiveri skoopi ka nende mudelite puhul. CAT töötab edasi nagu varem.

- **Kenwood TS-890S ja TS-990S võrgus**: piisab LAN-ühendusest. See on kiireim tee.
- **Kenwood TS-890S ja TS-990S USB kaudu**: vaja on jagatud porti (sisemine sild) ja kiirust 115200 boodi nii transiiveris kui ka seadetes. TS-890S saadab umbes ühe rea sekundis: sellest piisab sageduspiirkonna jälgimiseks, mitte skimmeri jaoks. Spekter peab transiiveris olema sisse lülitatud; TS-890S-il lülita EXPAND välja.
- **Yaesu FT-710**: spekter tuleb sama USB-kaabli kaudu, kuid vaja on FTDI teeke **D2XX** ja **LibFT4222**. Laadi need alla FTDI veebilehelt (need ei ole YA-CONTEST-iga kaasas) ja kirjuta kaust väljale **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: FTDI teegid). Sea transiiveris **SCU-LAN10** väärtusele ON (OPERATION SETTING › GENERAL), lülita transiiver välja ja uuesti sisse, seejärel eemalda USB-kaabel ja ühenda see uuesti. Saabub umbes 11 rida sekundis.
- **Yaesu FTDX10 ja FTDX101**: USB-kaabli kaudu spekter välja ei tule. Vaja on adapterit tagumisse ACC-pesasse, näiteks MM5AGM projekti Yaesu_ACC_Spectrum adapterit. Vali selle port väljal **Yaesu: porta dell'adattatore** (Yaesu: adapteri port): see erineb CAT-i pordist. Saabub 25 rida sekundis; FTDX101 puhul on näha vastuvõtja Main.
- **Yaesu FTX-1 ja FT-991**, **Kenwood TS-590**: need ei saada spektrit arvutisse. Võrguboksi SCU-LAN10 ei toetata.

> ⚠ Tähelepanu: neid allikaid on proovitud simuleeritud transiiveritega ja Yaesu puhul päris transiiverite salvestistega, kuid veel mitte ühendatud transiiveriga. Kontrolli, et teadaoleva sagedusega signaal satuks õigesse kohta.

**CW skimmer skoobist (beeta).** Transiiveritele, mis näitavad spektrit, kuid ei lase seda kuulata, näiteks IC-7300. Ilma SDR-ita loeb see CW-d skoobi ridadest: Icom, mille skoop tuleb USB kaudu (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom võrgu kaudu, IP-TRX-CTRL või ülal loetletud Kenwoodi ja Yaesu transiiverid. Vali allikaks «Spettro della radio» (Transiiveri spekter): skimmer lülitub ise sisse, kui spekter on laiem kui 3 kHz, ja välja saab selle lülitada kastiga **Skimmer CW dallo scopio (beta)** (CW skimmer skoobist (beeta)). USB kaudu ühendatud Icomi puhul on vaja jagatud porti (sisemine sild), kiirust 115200 boodi ja transiiveris seadet **CI-V USB Port** väärtusega «Unlink from [REMOTE]». DeepCW-ga on suurim loetav kiirus umbes üks sõna minutis iga rea kohta sekundis (25 reaga umbes 25 sõna minutis); klassikalise dekoodriga, mis on Windows 7-s ainus, umbes pool sellest. Kasti kõrval on näha saabuvate ridade arv sekundis ja suurim kiirus.

**SDR sulla presa IF della radio** (SDR transiiveri IF-pesas). Mõnel transiiveril on IF-väljund SDR-i jaoks: Elecraft K3-l 8215 kHz. Vali allikaks SDRplay või ExtIO, märgi **SDR sulla presa IF della radio** ja kirjuta sagedus väljale **IF della radio (kHz)** (Transiiveri IF, kHz). SDR jääb IF-ile paigale ka siis, kui teed QSY: tegelikud sagedused arvutab programm. Klõps spektril nihutab transiiverit õige vahe võrra ja skimmerite spotid näitavad jaamade tegelikku saatesagedust.

- **Verso dello spettro sulla IF** (Spektri suund IF-il): kui transiiverist kõrgemal olev jaam paistab allpool, vali vastupidine suund;
- **Tara qui** (Kalibreeri siin): transiiver nihutab IF-i veidi olenevalt töörežiimist ja filtrist. Häälesta täpselt tugevale jaamale (SSB-s ja RTTY-s kandevsagedusele, nulllöögile) ja vajuta panadapteri ribal **Tara qui**: programm mõõdab vahe ja salvestab selle selle režiimi jaoks. Parandused saab ka seadetes käsitsi kirjutada.

**Icomi 12 kHz IF (beeta).** IC-7300, IC-7300MK2, IC-705 ja IC-9700 saavad heli asemel saata USB-kaabli kaudu 12 kHz IF-i. Allikaga «IF 12 kHz di una Icom sul cavo USB» (Icomi 12 kHz IF USB-kaablil) näeb ja dekodeerib umbes 10 kHz transiiveri ümbruses. See väljund tuleb pärast filtrit, mis on CW-s kitsas: seepärast võtab transiiver vastu **AM**-is ja läheb iga sõnumi ajaks tagasi **CW**-sse, seejärel jälle AM-i. Sõnum läheb seetõttu teele väikese viivitusega. CW-d kuulatakse arvuti kõrvaklappidest, mitte transiiverist. CW-st väljumisel või panadapteri sulgemisel läheb transiiver tagasi endisesse seisu.

**IF lülitub sisse ja välja koos režiimiga.** CW-sse minnes loeb programm raadiost, kas USB-väljund on juba IF-il, ja muudab seda ainult vajadusel. CW-st lahkudes paneb ta selle tagasi helile (AF) ja kontrollib, et raadio seda tegi. CW-sse naastes lülitub IF ise uuesti sisse. Kui programm sulgus halvasti ja raadio jäi AM-i, paneb ta selle järgmisel käivitusel tagasi CW-sse ja teatab sellest. Valikuga **Icom IF 12 kHz: anche in RTTY (beta)** kehtib see kõik ka RTTY kohta.

**Kes sind splitis kutsub.** HF-il, RUN-is ja sisselülitatud splitiga näitab panadapteri veerg **Elenco**, kes sind kutsub: kutsung, sagedus ja tugevus. Kõigepealt kordajad ja uued; juba tehtud on hallid, lõpus. Klõpsuga kuulad seal ja kutsung läheb väljale; saade jääb paigale. Skimmer peab olema sees.

**Transiiveri heli.** Näitab ainult filtri umbes 3 kHz laiust riba. See on varuvariant, kui kõik muu puudub; seal töötab heliskimmer (7. peatükk).

**Kui valitud allikas puudub või peatub**, läheb panadapter ise üle varuvariandile. Kui allikas tagasi tuleb, annab programm teada ja peatab panadapteri: vajuta ribal **Riapri con…** (Ava uuesti allikaga…), kui sulle sobib.

> ⚠ Tähelepanu: IF-pesa ja 12 kHz IF-i on proovitud ainult simuleeritud signaalide ja transiiveritega. Esimesel katsel kontrolli, et teadaoleva sagedusega jaam satuks õigesse kohta.

Akna sulgemisel lülitub SDR välja, kui seda CW jaoks vaja ei ole.

### IC-7610: I/Q USB 3 pordist panadapteri ja skimmeri jaoks

IC-7610-l on tagaküljel **USB 3** pesa, mis saadab vastuvõtja I/Q-d: 1,92 miljonit valimit sekundis, st umbes **±960 kHz** transiiveri sageduse ümber. YA-CONTEST saab seda SDRplay asemel kasutada **panadapteri** ning **CW ja RTTY skimmerite** allikana: sama spekter, koskvaade, spottide sildid, klõps = QSY, parem nupp = split, suum. KL-il on näha peaaegu terve sagedusala; UKV-l, kui transiiver on transverteri vahesagedusel, näitab skaala tegelikke sagedusi (144 MHz, mitte 28 MHz) tänu transiiveri transverterile (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Seaded › Transiiver, manipulaator ja heli… › Transverter › Sagedusalade tabel…)). Skimmerid töötavad IC-7610-ga umbes ±200 kHz ulatuses transiiveri sageduse ümber (nende I/Q vähendatakse 480 kS/s-ni, et arvutit mitte koormata). Diversity CW kanal jääb ainult SDRplay jaoks.

**Mida on vaja.**

- **FTDI D3XX draiver** (IC-7610 USB 3 pesa on FTDI FT60x kiip, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Kasutaja paigaldab selle FTDI saidilt (leht «D3XX drivers»): Windowsis FTD3XX.dll, Linuxis libftd3xx.so, macOS-is libftd3xx.dylib. **See ei ole YA-CONTESTi osa** ja programm laadib selle ainult siis, kui see on olemas; ilma selleta ütleb IC-7610 panadapter, et see puudub, ja ülejäänud programm töötab nagu alati. Icom levitab draiverit ka oma HDSDR-i I/Q paketis (tuleb kontrollida paigaldatud versiooniga).
- **Hea USB 3 kaabel**, mis on ühendatud **otse** arvutiga, ilma jaoturita. Kui seade mõne aja pärast kaob, ühendage kaabel uuesti või lülitage transiiver välja ja uuesti sisse.
- Transiiveri CAT ühendatud nagu tavaliselt (USB 2, LAN või COM): spektri keskpunkt on CAT-i kaudu loetud sagedus.
- Ükski teine programm (HDSDR vms) ei tohi samal ajal I/Q porti avatuna hoida.

**Seaded** (**Impostazioni › Radio, keyer e audio… › Panadapter** (Seaded › Transiiver, manipulaator ja heli… › Panadapter)):

- **Sorgente I/Q** (I/Q allikas): vali **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: D3XX teek): tühi = otsi teeki standardsetest asukohtadest; muidu fail (nt `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) või seda sisaldav kaust. Kõrval on kirjas, kas teek leiti;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: keskpunkti nihe (Hz)) ja **IC-7610: spettro invertito** (IC-7610: ümberpööratud spekter): vt allpool.

Panadapteri avamisel avab YA-CONTEST USB 3 pesa, lülitab sisse transiiveri I/Q väljundi (CI-V käsk 1A 0B 01) ja lülitab selle sulgemisel alati välja (1A 0B 00), ka programmist väljumisel. Kui transiiverit ei ole või kaabel tuleb lahti, kirjutab panadapter seda ja proovib ise iga 3 sekundi järel uuesti. Kui transiiver muudab sagedust, järgib spektri keskpunkt seda ja koskvaade nihkub külgsuunas, selle asemel et otsast alata.

**Kontrollida esimesel proovil transiiveriga.** Kahte asja ei saanud ilma IC-7610-ta proovida:

1. **Kus on keskpunkt.** YA-CONTEST peab I/Q keskpunktiks CAT-i kaudu loetud transiiveri sagedust (VFO MAIN). Häälestage tuntud signaalile (majakas, kalibraatori kandja, nullvõnkel CW-jaam) ja vaadake, kas transiiveri oranž joon langeb signaalile. Kui signaal paistab nihkunud kindla väärtuse võrra, kirjutage vahe väljale **spostamento del centro (Hz)** (keskpunkti nihe (Hz)) (positiivne, kui I/Q keskpunkt on transiiveri sagedusest kõrgemal). Kontrollige ka, kas I/Q järgib vastuvõtjat MAIN või SUB ja transiiveri näidatud sagedust (näiteks CW-s või RIT-iga); kui see järgib SUB-i, hoidke töösagedust MAIN-il.
2. **Ümberpööratud spekter.** Tõstke transiiveri sagedust mõne kHz võrra: spektril olevad signaalid peavad liikuma vasakule. Või seadke transiiver mõni kHz tuntud signaalist allapoole: see peab ilmuma oranžist joonest paremale. Kui on vastupidi, märkige **spettro invertito** (ümberpööratud spekter).

**Linux: USB-seadme õigused.** Ilma õigusteta IC-7610 ilmub, kuid ei avane (panadapter ütleb seda). Looge administraatorina fail `/etc/udev/rules.d/60-ic7610.rules` reaga, mis annab juurdepääsu teie kasutaja grupile, mitte kõigile (mitte `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Seejärel `sudo udevadm control --reload-rules && sudo udevadm trigger`, kontrollige, et olete grupis (`groups`; kui ei ole: `sudo usermod -aG plugdev $USER` ja uus sisselogimine) ning ühendage kaabel uuesti. `plugdev` asemel võite kasutada eraldi gruppi, kuhu kuulub ainult teie kasutaja.

> ℹ Märkus: USB 3 pesa protokoll (CI-V käsud torul 0x02, vastused torul 0x82, 16-bitine I/Q torul 0x84) on see, mille on dokumenteerinud Christoph Bergi DF7CB ic7610ftdi (MIT litsents). Kui keskkonnas on YA_FAKE_IC7610=1, kasutab IC-7610 panadapter simuleeritud transiiverit, et liidest ilma transiiverita proovida.

### Transverter

Kohas **Impostazioni › Radio, keyer e audio… › Transverter** (Seaded › Transiiver, manipulaator ja heli… › Transverter):

- **Tabella per banda…** (Sagedusalade tabel…): ütleb, millistel sagedusaladel töötab transiiver transverteriga ja millise ostsillaatoriga (allpool). Transiiver töötab vahesagedusel (nt 28 MHz) ja transverter viib sagedusalale (nt 144 MHz ostsillaatoriga 116 MHz). Programm näitab, logib ja saadab klastrisse tegeliku sageduse; kui muudate sagedust (bandmap, kutsungiväli, makrod), saab transiiver õige vahesageduse.
- **SDR sulla IF della radio** (SDR transiiveri vahesagedusel) (vaikimisi sees): transiiveri transverteri vahesagedusele ühendatud SDR teeb sama lahutamise, RF − ostsillaator: 144,350 MHz ja ostsillaatori 116 MHz korral läheb SDR sagedusele 28,350 MHz, mitte 144,350.
- **Sull'SDR** (SDR-il): SDR, mis võtab vastu oma transverteri taga (on ülaltoodud kasti ees eelisjärjekorras).
- **Oscillatore sopra** (Ostsillaator üleval): transverteritele, mille puhul tegelik sagedus on ostsillaator miinus vahesagedus. Sagedusalade tabelis on see märkeruut **sopra** (üleval).

### Sagedusalade tabel: transverter, võimendi ja PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Seaded › Transiiver, manipulaator ja heli… › Transverter › Sagedusalade tabel…) sisaldab iga sagedusala kohta ühte rida. Sagedusala vahetamisel hakkab õige rida ise kehtima. Sagedusala, mida te ei muuda, töötab nagu alati: transiiver otse, võimendi ja üldised PTT ajad.

| Veerg | Mida teeb |
|---|---|
| Radio (Transiiver) | otse või transverteriga |
| Oscillatore (MHz) (Ostsillaator) | selle sagedusala transverteri ostsillaator (nt 116, et saada 144 MHz 28 MHz-st) |
| sopra (üleval) | ostsillaator on üleval: tegelik sagedus on ostsillaator miinus vahesagedus |
| ampli (võim.) | märkimata = sellel sagedusalal võimendi ei tööta |
| W max (max W) | transiiveri suurim võimsus: meeldetuletus, kui jõuate sagedusalale programmist või transiiveri esipaneelilt, ja ühendumisel. Programm seda ei reguleeri |
| ritardo PTT (ms), coda PTT (ms) (PTT viide, PTT saba) | tühi = üldised |
| preampl. sul palo (eelvõim. mastis) | PTT on enne signaali suletud vähemalt aja **Ritardo minimo col preamplificatore** (Vähim viide eelvõimendiga) |

**Ritardo minimo col preamplificatore** (Vähim viide eelvõimendiga) on samas aknas üleval: vaikimisi 200 ms, 50 kuni 1000. Kehtib CW, hääle, RTTY ja digirežiimide kohta. Kui transiiver peaks selle ostsillaatoriga minema võimatule sagedusele, ütleb programm seda, ei saada ega muuda midagi: sagedus, režiim ja kutsung jäävad endiseks. Sama kehtib spottide, skedide ja «Da finire» (Pooleli) QSO-de kohta.

**Kaks sagedusala sama vahesagedusega** (näiteks 432 ostsillaatoriga 404 ja 1296 ostsillaatoriga 1268, mõlemad 28 MHz-st): ühelt teisele minnes jääb transiiver paigale, kuid võimendi ja SO2R-seade järgivad tegelikku sagedusala. Kui võimendi peab minema STBY-sse, vahetuvad SO2R-seadme juhitavad antennid ja transverterid alles pärast kinnitust. Kui kinnitust ei tule, näete teadet «L'amplificatore non conferma lo STBY: antenne e transverter (SO2R) restano sulla banda di prima. Non trasmettere» (Võimendi ei kinnita STBY-d: antennid ja transverterid (SO2R) jäävad eelmisele sagedusalale. Ärge saatke).

### Majakad (beacons)

Kohas **Impostazioni › Radio, keyer e audio…** (Seaded › Transiiver, manipulaator ja heli…) blokeerib kast **Beacon** (Majakas) (vaikimisi sees) saatmise majakate lõikudes: 144,400–144,500, 432,400–432,490 ja 1296,800–1296,994 MHz (tegelik sagedus, ka transverteriga). Sinna võib minna kuulama, et sagedust kontrollida; kui proovite saata (makrod, CW, hääl, TUNE), ilmub hoiatus ja transiiver ei lähe saatele.

### PTT ja viited

| PTT | Kuidas |
|---|---|
| cat | CAT-käsk transiiverile |
| dtr / rts | **Porta PTT** (PTT-port) liin; tühi = CW port, kui CW on DTR/RTS-il (nt DTR = CW, RTS = PTT), muidu CAT-port |
| vox | programm ei saada käsku |

| Viide | Vaikimisi | Mida teeb |
|---|---|---|
| Ritardo PTT → CW (PTT → CW viide) | 50 ms | ooteaeg PTT ja esimese CW-märgi vahel (transiiver ja võimendi relee) |
| Ritardo PTT → RTTY (PTT → RTTY viide) | 150 ms | mark-toon (AFSK) või PTT sees mark'il (FSK) enne esimest märki |
| Ritardo PTT → voce (PTT → hääle viide) | 100 ms | makroaknas; arvestatakse osa, mida PTT pole juba oodanud |
| Coda del PTT (PTT saba) | 30 ms | PTT jääb pärast sõnumi lõppu sisse |

Viidet ja saba saab iga sagedusala jaoks muuta kohas **Tabella per banda…** (Sagedusalade tabel…); kus on eelvõimendi mastis, ei lähe viide alla valitud miinimumi.

**PTT pole vabastatud.** Raadiosagedus USB-kaablis või saatmise ajal katkev CAT võib jätta transiiveri saatma. Kui programm palub vastuvõtule tagasi minna ja kinnitust ei saa, ilmub sageduse kõrvale punaselt **«PTT non rilasciato: controlla la radio»** (PTT pole vabastatud: kontrollige transiiverit) ja käsku korratakse iga sekund, kuni transiiver vastab; **Esc** proovib kohe uuesti. Kiri kaob ise. Kui seda juhtub sageli, pange kaablitele ferriidid.

**Tempo massimo di trasmissione** (Saate maksimaalne aeg; vaikimisi 120 sekundit, 15. peatükk): kui sõnum või programmi juhitav PTT jääb kauemaks eetrisse, saatmine peatub, kaasa arvatud automaatne CQ; hoiatus tuleb 10 sekundit varem. Arvestus algab uuesti iga sõnumiga ja iga otse eetrisse kirjutatud märgiga. Mikrofoni ja transiiveri võtit see ei puuduta.

**Valvur.** Koos programmiga käivitub teine YA-CONTESTi protsess, ilma aknata. Kui programm jookseb saate ajal kokku või suletakse sunniviisiliselt, viib valvur transiiveri kohe tagasi vastuvõtule; kui programm hangub, teeb ta seda 5 sekundi pärast. Vastuvõtu ajal ei tee ta midagi ja sulgub koos programmiga. Jadapordi puhul ja siis, kui programm on täielikult hangunud, saab ta tegutseda alles pärast seda, kui sulgete programmi Tegumihalduris. IP-TRX-CTRL-i puhul hoolitseb selle eest server.

> ⚠ Tähelepanu: Neid kaitseid pole päris transiiveritega proovitud ja need ei saa midagi teha, kui transiiver arvutit enam ei kuula: hoidke transiiveri või võimendi lüliti käepärast.

### TUNE

Nupp **TUNE** saadab kandesagedust nii mitu sekundit, kui on määratud väljal **TUNE (secondi)** (TUNE, sekundid; vaikimisi 5, 1 kuni 60). Peatamiseks vajutage uuesti TUNE või Esc. Sõnumi ajal TUNE ei käivitu; TUNE ajal vajutatud DTR/RTS-i CW-makro läheb välja selle lõpus.

| Režiim | Mida saadab |
|---|---|
| CW, SSB | transiiver lülitub CW-le alla vajutatud võtmega; audio-manipulaatoriga pidev toon CW pitch'il, transiiver jääb SSB-le |
| ainult CW üle CAT-i | püsiv kandesagedus RTTY-s, mark'il, PTT-ga |
| RTTY | AFSK-s ainult mark-toon; FSK-s PTT sees ja liin puhkeolekus mark'il |

Häälestuse lõpus naaseb transiiver eelmisesse režiimi.

### Võimendid

Transiiveri akna jaotis **Amplificatore** (Võimendi):

| Mudel | Ühendus |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM S-seeria (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200 või võrk |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400 või võrk |
| FlexRadio PowerGenius XL | võrk |

Olek kuvatakse alumisel ribal: OPER/STBY/TX, sagedusala, võimsus, SWR, temperatuur ja võimalik rike (⚠-ga, häirevärviga). **Klõps** olekul: OPER/STBY. **Ctrl+klõps**: häirete lähtestamine. Valikuga **Banda automatica** (Automaatne sagedusala) järgib võimendi transiiveri sagedusala, kuid mitte kunagi saatmise ajal. SPE Experti puhul avab **paremklõps** selle paneeli.

**Pannello SPE Expert** (SPE Experti paneel) (Impostazioni › Pannello SPE Expert… (Seaded › SPE Experti paneel…)): OPER, STBY, TUNE, antenn, sisend, võimsus L/M/H, ekraanivalgus, väljalülitamine ja mõõdikud: võimsus, antenni SWR ja SWR enne ATU-d, pinge, vool, temperatuurid. Saate ajal töötavad ainult STBY ja valgus; TUNE ainult STBY-s. Kui võimendi nupuvajutuse mõju ei näita, ütleb programm seda ega korda vajutust: vaadake ekraani. Taurus 1.0K puhul on ainult OPER/STBY, valgus ja mõõdikud. Paneeli saab eemaldada valikuga **Pannello SPE Expert** (SPE Experti paneel) jaotises Amplificatore (Võimendi).

**Accendi…** (Lülita sisse…) lülitab Experti arvutist sisse ainult USB-kaabliga, pärast kinnitust. Mitte võrgu kaudu, mitte RS-232-ga, mitte Expert 1K-FA ega Taurus 1.0K puhul.

> ⚠ Tähelepanu: Arvutist sisselülitamist pole kunagi päris võimendiga proovitud.

> ⚠ Tähelepanu: Võimendite protokolle on katsetatud ametlike dokumentide põhjal ehitatud simulaatoritega, mitte päris võimendiga. Üksikasjad failides `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Võimendi sagedusalad

Võimendi töötab ainult **lubatud** sagedusaladel: nendel, mida mudel katab, välja arvatud need, mille välistate kohas **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Seaded › Transiiver, manipulaator ja heli… › Võimendi › Võimendi jaoks välistatud sagedusalad) (näiteks 6 m ilma antennita või 60 m, kui te ei soovi seal võimendit: Italabil läheb 60 m läbi 40 m filtri ja see on teie valik). Välistatud on ka sagedusala, millel kohas **Tabella per banda…** (Sagedusalade tabel…) puudub linnuke **ampli** (võim.).

| Mudel | Kaetud sagedusalad |
|---|---|
| ACOM S-seeria, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, k.a 60 m |
| ACOM 2000A | 160–10 m, ilma 60 ja 6 m-ta |
| PowerGenius XL | 160–6 m, ilma 60 m-ta |

Kui transiiver läheb sagedusalale, mis pole lubatud, toimitakse vastavalt valikule **Fuori dalle bande ammesse** (Väljaspool lubatud sagedusalasid):

- **STBY automatico** (Automaatne STBY) (vaikimisi): võimendi läheb STBY-sse ja saadetakse ilma selleta; sellele sagedusalale sagedusala käsku ei saadeta. Enne programmi iga saadet (CW, RTTY, hääl, CW klaviatuur) ootab programm, kuni võimendi STBY kinnitab: kui see ei kinnita ühe sekundi jooksul, saadet ei toimu. Ka lubatud sagedusalal ootab programm kuni ühe sekundi, et võimendi sagedusala kinnitaks: kui see ei kinnita, paneb programm võimendi STBY-sse ja saadab ainult transiiveriga.
- **Blocca la trasmissione del programma** (Blokeeri programmi saade): PTT puudub, kuni olete tagasi lubatud sagedusalal.
- **Solo avviso** (Ainult hoiatus).

Valikuga **Rimetti OPER** (Taasta OPER) läheb võimendi lubatud sagedusalale naastes ise tagasi OPER-isse, kuid ainult siis, kui STBY pani programm, alarmideta ja pärast seda, kui võimendi on õige sagedusala kinnitanud. Saate ajal ei saadeta kunagi sagedusala, STBY ega OPER käske. Saate ajal küsitud sagedusala vahetus või STBY läheb välja kohe, kui minnakse tagasi vastuvõtule.

Võistluse sagedusalad ei **blokeeri** võimendit **kunagi**: väljaspool võistlust töötatakse ka diplomite jaoks, k.a WARC ja 60 m. Valikuga **Avvisa quando la banda non è del contest aperto** (Hoiata, kui sagedusala ei kuulu avatud võistlusse) ilmub ainult hoiatus.

> ⚠ Tähelepanu: Programm kontrollib ainult neid saateid, mis lähevad läbi tema. Jalglüliti PTT, VOX või transiiveriga ühendatud võti ning võimendid, mis järgivad transiiverit ise (CAT, BCD, Flex), jäävad kontrolli alt välja: programm saab võimendi panna ainult STBY-sse. Pärast sagedusala vahetust oodake, kuni näete STBY-d, enne kui PTT alla vajutate. Kindlaks blokeerimiseks on vaja riistvara (näiteks KPA500 ja KPA1500 INHIBIT-liini).

#### ACOM 2000A: soojenemine, kõrgepinge ja «ei vasta»

Sisselülitamisel soojenevad 2000A lambid **2 ja pool minutit** (ACOM-i juhend, p 4.1; vähem, kui lülitad selle uuesti sisse minuti jooksul pärast väljalülitamist). Selle aja jooksul jääb võimendi STBY-sse ja saadetakse ainult transiiveriga.

- Alumisel ribal kuvatakse **RISCALDAMENTO 2:13** (SOOJENEMINE 2:13) koos pöördloendusega. Loendus algab võimendi teatest «sisselülitamine tehtud» või programmi saadetud sisselülitusimpulsist.
- **OPER jääb blokeerituks**, kuni võimendi kinnitab kõrgepinge: teade «HV ON», üleminek OPERATE-le või kõrgepinge mõõtmine üle 1000 V. Kui loendus jõuab nullini ilma kinnituseta, näitab riba **RISCALDAMENTO: attesa alta tensione** (SOOJENEMINE: kõrgepinge ootel) ja OPER jääb blokeerituks. Klõps OPER-il näitab põhjust.
- Kui programm ühendub juba sisselülitatud 2000A-ga, saabub kõrgepinge paari sekundi jooksul mõõtmistest (paar «pl» standardmõõtmistes). Kuni see saabub, näitab riba **HV non confermata** (HV kinnitamata).
- Pärast väljalülitamist (käsk või kaugjuhtimispuldi nupp) kuvatakse **RAFFREDDAMENTO** (JAHTUMINE) möödunud minutitega: ventilaatorid töötavad, kuni võimendi end ise välja lülitab.

**Amplificatore non risponde: è acceso?** (Võimendi ei vasta: kas see on sees?) Kui võimendi (ACOM S või 2000A) ei saada 5 sekundit midagi, ilmub see hoiatus. Kui programm oskab selle sisse lülitada (DTR/RTS-liinid, vaikimisi mõlemad), on hoiatusel nupp **Accendi** (Lülita sisse): see saadab impulsi pordi DTR/RTS-liinidele (2000A puhul 3 sekundit, S-ide puhul 1). 2000A protokollil pole sisselülituskäsku: vaja on kaablit, mis viib DTR/RTS sisselülitussisendisse. Kuni võimendi vaikib, lülitab ka **klõps olekul** võimendi sisse, selle asemel et OPER/STBY vahetada. Pärast käsuga väljalülitamist hoiatust ei ilmu, kuid sisselülitamise klõps jääb.

**2000A veateated.** Võimendi saadab vead numbri (Exx) ja parameetrina. Ei protokoll ega ametlik juhend ütle, millisele tekstile iga number vastab, seega näitab riba «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Viga Exx (parameeter yy): teade on ACOM-i kaugjuhtimispuldi ekraanil). Tegelik tekst on ekraanil. Allpool ACOM 2000A juhendi (juuli 2020) tabeli 8-1 teated, tõlgitud, koos soovitatud abinõuga. Hoiatustel V1–V4 (eemalda ergutus, ergutus liiga suur, kasutajaandmed kadunud, patarei hoiatus) on juba oma nimi.

| Teade ekraanil | Eesti keeles | Mida teha |
|---|---|---|
| ADC - OVERFLOW | A/D-muundur skaalast väljas | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | antenni juhtploki rike | kontrolli kaablit INTERFACE pesa ja antenniploki vahel |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | antennirelee suletud (või avatud), kui ei peaks olema | CTR |
| ARC FAULT | lahendus (kaar) | proovi uuesti; kontrolli kaablit, lülitit, antenni ja maandust (lahtised kontaktid, isolatsioon) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | automaatkaitse: ergutus eemaldatud | ergutust ei eemaldatud 10 s jooksul pärast «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | sagedusala lüliti rike | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | eelpinge rike või liiga madal eelpinge | SP5; CTR |
| CAT CONNECTION FAULT | CAT-ühenduse rike | kontrolli CAT-kaablit ning võimendi ja transiiveri CAT-seadeid |
| COVER INTERLOCK OPEN | kaane ohutuslüliti avatud | kontrolli kaant; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF valel ajal | lähedal asuva saatja indutseeritud võimsus? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | ergutussagedus vahemikust väljas | kontrolli transiiveri sagedust; SP5 |
| DRIVE POWER TOO HIGH | ergutus liiga suur | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | liigne varjevõre- / anoodivool | RPA |
| FREQUENCY VIOLATION | sagedus pole lubatud | vaja on edasimüüja lubamist selle sagedusala jaoks (litsents) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | eesmise / tagumise lambi väljuv õhk liiga kuum | õhu sisselasked (taga) ja väljalase (lampide kohal) vabad; RPA |
| G1: EXCESSIVE GRID CURRENT | liigne juhtvõre vool | RPA |
| G2: CURRENT TOO HIGH | varjevõre vool liiga suur | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | varjevõre ahela rike | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | varjevõre pinge liiga kõrge / madal | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | hõõgniidi vool / pinge piiridest väljas | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | hõõgniidid sees enne ooteaja algust | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | kõrgepinge liiga kõrge / madal | RETE |
| HV TOO LOW AT POWER ON | kõrgepinge sisselülitamisel liiga madal | kontrolli trafo ühendust (ACOM-i juhend, p 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | varjevõre- / juhtvõre- / anoodivool olemas, kui peaks olema null | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | sisendrelee suletud, kui peaks olema avatud | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | LOAD / TUNE kondensaatori rike | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | salvestatud andmed kadunud: kontrolli patareid | ACOM-i juhend, p 8.2 |
| LOW BATTERY DATA IS IN DANGER | patarei tühjenemas, andmed ohus | ACOM-i juhend, p 8.2 |
| LOW AIRFLOW | ebapiisav õhuvool | õhu sisselasked vabad; RPA |
| LOW GAIN | madal võimendus | RPA; kontrolli kaablit transiiveri väljundi ja võimendi sisendi vahel |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | mikroprotsessori konflikt / QSK rike | SP5 (QSK puhul ka CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | mootorite pinge liiga kõrge / madal | RETE (liiga madal: kontrolli ka trafot) |
| REFLECTED POWER TOO HIGH | peegeldunud võimsus liiga suur | kontrolli kaablit, lülitit, antenni ja maandust; häälesta antenn minimaalsele SWR-ile või kasuta tuunerit; proovi teist antenni; lähedal asuva saatja indutseeritud RF? |
| REMOVE AND REDUCE DRIVE POWER | eemalda ja vähenda ergutust | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF anoodil / võrel, kui peaks olema null | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | varjevõre pinge olemas enne ooteaja lõppu | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | sisemine toide piiridest väljas | RETE |

Lühendid: **SP5** = lülita võimendi 5 minutiks välja ja proovi uuesti; **RPA** = vähenda transiiveri ergutust ja tee AUTO TUNE; **RETE** = kontrolli võrgupinget ja et see vastaks pingevalijale; **CTR** = kontrolli juhtkaablit transiiverist KEY-IN sisendisse.


### Rotaatorid

Üks kuni neli rotaatorit, menüüs **Seaded › Antennirotaatorid…**. Varasemates versioonides seadistatud rotaatorist saab ise rotaator 1. Ilma rotaatoriteta jääb põhiaken selliseks, nagu see oli.

| Tüüp | Ühendus |
|---|---|
| YA-ROT selles arvutis | UDP-käsud pordile 12000 ja tagasi saadetud asend pordil 12001 (YA-ROT-is peab olema sisse lülitatud «PstRotator» kuulamine) |
| YA-ROT-i server võrgus | rotctld-protokoll: port 4533 esimesele rotaatorile, 4534 teisele… |
| Kaugjaam (IP-TRX-CTRL) | serveri rotaator 1–4 või kõik koos, transiiveriga sama ühenduse kaudu (server 0.6.5 või uuem) |
| Hamlib | rotaatori Hamlibi mudel ja port |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | jadaport |
| PstRotator | UDP-käsud (vaikimisi 127.0.0.1:12000) |
| N1MM-i vorming | UDP, port 12040 |

**Iga rotaatori kohta**: nimi, värv (osuti ja kiirgusleht kaardil), **teenindatavad sagedusalad** (ühtegi märget pole = kõik), kiirguslehe laius, kahesuunaline antenn, näidu parandus, **nihe** koos pööramise jaoks (180 = tagurpidi paigaldatud antenn), kõrgusnurk (kui rotaatoril see on). **Ramp** paneb rotaatori sujuvalt käivituma ja peatuma: 50% kiirusest, siis 75%, siis 100%, ja enne kohale jõudmist vastupidi, iga lõigu sekundid on valitavad. See töötab Yaesu GS-232B-ga ja rotctld-ga (YA-ROT server): teistel kontrolleritel kiirusekäsk puudub. Kiirguslehte kasutatakse kaardil, hoiatuses «fuori dal fascio» (kiirest väljas) ja automaatsel pööramisel; alates 50 MHz, kui VHF moodul on avatud, kehtib moodulisse iga sagedusala kohta kirjutatud laius.

**Paneel.** Rida transiiveri riba all: vasakul juhitav rotaator (**Kõik** = kasutatava sagedusala rotaatorid; sagedusala vahetamisel minnakse tagasi valikule Kõik ja ükski antenn ei liigu), käsitsi sisestatavad kraadid (koos kõrgusnurgaga: `120/35`), **±°** (sammud 1, 2, 5 ja 10 kraadi mõlemas suunas: järjestikused klõpsud liituvad), **→ DX**, **LP** (pikk tee), **⟲** ja **⟳** (vaba pööramine) ja **STOP**; seejärel iga rotaatori kohta kast tuuleroosi, asendi ja sihtkohaga ning, kui neid on rohkem kui üks, oma **→ DX** ja **STOP**. Kui ükski rotaator kasutatavat sagedusala ei teeninda, ütleb paneel seda. Paneeli saab välja lülitada vahekaardil **Valikud**. **Vaba pööramise** korral pöörleb antenn selles suunas, kuni vajutate STOP, või kuni lõpp-piirini või keelatud sektori servani; vaja on rotaatorit, mis teatab oma asendi. Alates 50 MHz ilmub STOP-i kõrvale hoiatus, kui kirjutatud jaam on kiirest väljas, või VHF-mooduli soovitatud suund: **Pööra** viib antenni sinna. Kui valikutes on sisse lülitatud **Tugev tuul** (vaikimisi väljas), loeb programm iga veerand tunni järel Open-Meteost tuult ja pakub üle läve antenni seadmist piki tuult; ise ta antenni ei liiguta. Kui VHF-mooduli kuulamisring peatub, sest pöörasite antenni muul viisil, ilmub **Ring pausil** nuppudega **Jätka** ja **Tagasi …°**: antenn liigub ainult klõpsuga.

| Klahv | Mida teeb |
|---|---|
| Alt+L / Alt+Shift+L | pöörab sagedusala rotaatorid kutsunguväljal oleva jaama poole / pikk tee |
| Ctrl+Shift+B | **peatab kõik rotaatorid** |

Pärast **STOP**-i ütleb programm «fermo» (seisab) alles siis, kui näeb, et antenn seisab. Kui STOP kohale ei jõua, kordab programm seda kaks minutit ja teatab sellest; kui antenn pöörleb ka pärast kolme STOP-i, lülitage kontrolleri toide välja. EasyComm I-l pole STOP-käsku.

**Keelatud sektorid.** Need kirjutatakse ükshaaval eraldi reale, kraadides ja päripäeva, soovi korral nimega: `120-150 tetto del vicino`. Teine vahemik samal real või nimi, milles on kaks sidekriipsuga ühendatud arvu (`casa 12-14`), lükatakse tagasi. Endine viis, ilma nimedeta ja semikooloniga (`300-20; 90-110`), sobib endiselt. Need on roosidel ja kaardil näha punasena (saab eemaldada vahekaardil **Valikud**) ning kuulamisring jätab neisse jäävad etapid vahele. Rotaator ei lähe sinna ja valib otse juhituna tee, mis neid ei läbi; kui sellist pole, siis see ei liigu ja programm ütleb, milline sektor seda takistab. YA-ROT-i, PstRotatori, N1MM-i vormingu ja kaugserveri puhul kontrollitakse ainult sihtkohta, sest tee valivad nemad.

**Ohutus.** Kui rotaator on saanud käsu, kuid asend 10 sekundi jooksul ei muutu, või kui see pöörleb üle 120 sekundi, peatab programm selle ja hoiatab (**Rotaator kinni jäänud** ja **Pikim pööre**, 0 = kontroll väljas). Selleks peab rotaator oma asendit teatama.

Pärast ohutuspeatust ei liiguta automaatne pööramine, Kuu järgimine ja kuulamisring seda rotaatorit enam enne, kui pöörate seda esimest korda ise käsitsi; STOP-ist ei piisa. Programm tuletab seda meelde: «Rotore …: fermato per sicurezza. Prova prima a girarlo a mano» (Rotaator …: ohutuse huvides peatatud. Proovige seda enne käsitsi pöörata).

Kui rootor ei hakka üldse liikuma, võis käsk kaduma minna: programm kordab seda hoiatusega kaks korda, enne kui rootori peatab. Koguaeg peatamiseni jääb samaks.

> ⚠ Tähtis: STOP ja programmi kontrollid ei asenda rotaatori lõpplüliteid.

**Automaatne pööramine** (vahekaart **Valikud**): valitakse eraldi KL-i, 50 ja 70 MHz ning alates 144 MHz jaoks valikute **mitte kunagi**, **ainult kui kiirest väljas** ja **alati** vahel. KL-il on vaikimisi **mitte kunagi** ja kes oli selle varem sisse lülitanud, sellel on see alates 50 MHz alles. Kui kutsungiväljal oleva jaama lokaator on teada (kirjutatud, call historyst või KST vestlusest), pöörab rotaator pärast 1,2 sekundit ilma kirjutamiseta selle poole; alla 3° erinevuse korral see ei liigu. CQ kutsumise ajal (RUN) ei pöördu see kunagi ise, ühelgi sagedusalal: ilmub «fuori dal fascio» (kiirest väljas) koos nupuga **Pööra** (KL-il ainult siis, kui selle sagedusala jaoks on automaatne pööramine sees). Saatmise ajal, ka käsitsi vajutatud PTT-ga, see ei käivitu. Pärast STOP-i või käsitsi antud käsku (kraadid, **→ DX**, vaba pööramine) ei hakka antenn selle jaama jaoks ise uuesti liikuma, isegi kui parandate selle kutsungit: paneel kirjutab «… è a 45°: fuori dal fascio» (… on suunas 45°: kiirest väljas) koos nupuga **Pööra** ja automaatne pööramine jätkub järgmise jaamaga. See ei käivitu ka jaama puhul, mis on võetud tagasi «Da finire» (Pooleli) QSO-de hulgast. Alates 50 MHz jääb suund ilma lokaatorita teadmata. Kuu kaudu peetavates võistlustes antenn ise kunagi ei pöördu: seal on rotaatorite paneelil **Kuu**. Ühe klõpsuga järgib antenn Kuud asimuudis ja, kui rotaatoril see on, kõrguses, nihkudes iga 2° järel (samm ja minimaalne kõrgus on valikutes); kui Kuu on madalal, ootab see, kuni Kuu tõuseb. STOP või mis tahes muu rotaatorikäsk lülitab järgimise välja. Nupp ilmub võistlustes, mille nimes on EME või MOON, näiteks ARRL EME.

**Pöördeulatus ja ülekate.** Pöördeulatuse algus ja lõpp on vaikimisi 0 ja 360°. Mõned rotaatorid pöörlevad üle täispöörde, kuni 450° (nt Yaesu G-450/G-800/G-1000 koos GS-232-ga, paljud SPID-id): kui **Pöördeulatuse lõpp** on üle 360, valib programm praegusest asendist **lühima tee**. Kui antenn on 400° peal (st 40° ülekattes) ja küsite 30°, läheb rotaator 390°-le, selle asemel et pöörata 370° tagasi; 350°-st 10° suunas läheb see üle põhja ja peatub 370° juures. Kehtib GS-232, SPID-i, EasyCommi ja Hamlibi puhul (kontrollige, et mudel aktsepteeriks üle 359°). **Läbib põhja (lõppasend lõunas)** on rotaatoritele, mis läbivad põhja; nende ülekate on lõunas ja kirjutatakse väljale **Ülekate lõunas** (SPID, EasyComm ja Hamlib; GS-232 mitte). Juhendatud kontroll küsib iga rotaatori lõppasendit, ülekatet ja sektoreid ning seal on **Proov: pööra 10°**, mis käivitub ainult klõpsuga. YA-ROT, PstRotator ja kaugserver haldavad pöördeulatust ise.

### SO2R: OTRSP-seade

YA-CONTEST juhib SO2R-lüliteid protokolliga **OTRSP** (K1XM-i Open Two Radio Switching Protocol): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI jms. Seda seadistatakse **Impostazioni › Radio, keyer e audio › SO2R** (Seaded › Transiiver, manipulaator ja heli › SO2R) all.

| Väli | Vaikimisi | Mida teeb |
|---|---|---|
| Dispositivo (Seade) | puudub | OTRSP |
| Porta COM del dispositivo (Seadme COM-port) | | lüliti jadaport (ka virtuaalne) |
| Velocità (Kiirus) | 9600 | 9600 8N1 protokolli järgi |
| Cuffie (Kõrvaklapid) | ainult fookusega transiiver | mono (RX1/RX2), stereo, transiiver 1 vasakul (RX1S/RX2S), pööratud stereo (RX1R/RX2R) |
| Banda al dispositivo (Sagedusala seadmele) | väljas | saadab iga sagedusala vahetuse korral BAND1 ja AUX1 Yaesu BCD-koodiga (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), sagedusala dekoodrina kasutatavate abiväljundite jaoks |

Mida programm teeb:

- Käivitamisel küsib see nime ja püsivara (**?NAME**, **?FW**) ja näitab neid ribal; mõned seadmed ei vasta ja käsud lähevad ikkagi välja. Seejärel saadab see **TX1** ja kõrvaklappide valiku fookusega transiiveri jaoks.
- **Enne iga programmi saadet** (CW, RTTY, hääl, TUNE) viib see saatefookuse saatvale transiiverile (TX1/TX2) ja ootab releede jaoks 20 ms. **Mitte kunagi saate ajal**: käsk lükatakse tagasi.
- Kõrvaklapid järgivad fookusega transiiverit valitud viisil. Kui seade ei oska stereot või pööratud stereot, kasutab see seda, mida oskab (protokolli reegel).
- Kui seade palub saate katkestada (sündmus **$AB**, näiteks kuna vahetasid PTT ajal selle paneelilt transiiverit), katkestab programm selle.
- PTT ja CW võivad käia sama pordi liinide RTS (PTT) ja DTR (CW) kaudu: vali see port PTT (rts) ja CW (dtr) jaoks kaardil **Trasmissione** (Saade).

**Käsitsi proov**: nupp **Prova manuale…** (Käsitsi proov…) avab paneeli nuppudega TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, väljundiga AUX1 ja päringutega «?» (ping), ?NAME, ?FW, ?TX ja ?RX. All on logi sellest, mis pordist läbi käib. See kasutab juba sisselülitatud seadet või avab aknas valitud pordi.

> ⚠ Tähelepanu: Praegu juhib YA-CONTEST **ainult ühte transiiverit**: fookus on alati transiiveril 1 ja transiiverit 2 saab proovida ainult käsitsi paneelilt. Täieliku SO2R jaoks puuduvad teine transiiver (CAT), teine sisestusrida, klahvid fookuse ja stereo vahetamiseks (nagu DXLogi Ctrl+Alt) ning vahelduv CQ kahel transiiveril. Protokolli on proovitud simuleeritud seadmega, mitte päris lülitiga.

## 11. Klaster ja spotid

Aknas **Impostazioni › Rete…** (Seaded › Võrk…), jaotises **Cluster / RBN / skimmer** valige loendist sõlm: 58 avalikku CW/RTTY-skimmeriga sõlme (fail `data/clusters.csv`), kõigepealt RBN-serverid, siis Itaalia sõlmed, Euroopa sõlmed ja ülejäänud maailm. Nime kõrval on skimmeri tüüp. Või valige üks kahest **indirizzi tuoi** (oma aadressist; host:port). Valikuga **Connetti all'avvio** (Ühenda käivitamisel) ühendub programm teie kutsungiga; vaikimisi on see väljas. Kui klaster pole 15 minutit midagi saatnud, ühendub programm ise uuesti ja teatab sellest alumisel ribal.

| Tegevus | Soovitatav sõlm |
|---|---|
| CW-võistlus | lähedal asuv CW-skimmeriga sõlm |
| RTTY-võistlus | `telnet.reversebeacon.net:7000` või RTTY-ga klaster (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

Võistluse ajal on RBN-voog sadu spotte minutis: parem on lähedal asuv sõlm serveripoolsete filtritega. Filtrite käsud on failis `docs/CLUSTER.md`.

### Bandmap

Paneel **Bandmap e cluster** (Bandmap ja klaster) näitab praeguse sagedusala spotte nende sagedusel, ilma arvupiiranguta (spot kaob ainult siis, kui see aegub, vaikimisi 30 minuti pärast), vertikaalsel joonlaual nagu QARTestis:

- **joonlaud vasakul** sagedustega; **klõps joonlaual**: transiiver läheb sellele sagedusele (hiire all olev vihje ütleb, kuhu);
- **oranž joon**: transiiveri sagedus; bandmap järgib seda;
- **märk «CQ»** katkendjoonega (ainult HF): kus te kutsusite; klõps viib sinna tagasi RUN-i, nagu Ctrl+Q;
- **tuhm märk «non chiamata»** (kutsumata): S&P-s kirjutatud jaam, mille jätsite enne kutsumist maha (5. peatükk). Klastrisse see ei lähe;
- **hiireratas**: kerib sagedusala; **Ctrl + hiireratas** või nupud **+ / −** pealkirjas: suum (valik jääb meelde);
- lähestikku olevad sildid ei kattu: need liiguvad rea võrra alla, kriipsuga, mis osutab tegelikule sagedusele;
- kõigis automaatsetes paigutustes on bandmap esimene veerg vasakul;
- **Ctrl+A**: näitab või peidab bandmapi (suures paigutuses veerg sulgub ja logi laieneb);
- **Impostazioni › Rete…** (Seaded › Võrk…), jaotis **Band map**: **järjestus** (sagedused ülalt alla kasvavalt või kahanevalt) ja **vabad alad**: kui kast on märgitud, värvitakse sagedusala need osad, mis on igast spotist vähemalt 500 Hz (CW, RTTY, digitaalsed) või 3,5 kHz (SSB, AM, FM) kaugusel, valitud värviga (vaikimisi läbipaistev roheline, #3338B000); mõlemat väärtust muudetakse seal. Need arvutatakse ainult saadud spottide põhjal: ilma spottideta ala ei ole eetris tingimata vaba. VHF-il ja UHF-il jäävad välja majakate lõigud, sagedusalast kaugemale jääv osa (2 m-l üle 146 MHz) ja kõnes CW ja EME alumine osa (alla 144,150). Alates 50 MHz sõltub kaugus kõnes spektris nähtud tugevusest: 3 kHz nõrkadest häältest, kuni 10 kHz väga tugevatest. Kui automaatne CQ algab kutsesageduse lähedal (nt 144,300), ilmub hoiatus, kuid CQ läheb ikkagi välja. Samas jaotises valite, **kui kaua spotid alles jäävad**, 5 kuni 240 minutit: üks kestus inimeste kirjutatud spottidele (klaster ja vestlus) ja teine automaatsetele (RBN ja skimmer), vaikimisi 30 ja 30. Sama kestus kehtib panadapteri kohta. Kui band map on RBN-iga liiga täis, vähendage teist;

- värvid nagu N1MM-is: roheliselt need, kes annavad vähemalt kaks eri kordajat, punaselt need, kes annavad ühe, helesiniselt uued, hallilt ja läbikriipsutatult kordused; tuhmhallilt (läbi kriipsutamata) jaamad, kellega reeglid ei luba teil sidet pidada (ARRL DX Itaaliast: kõik, kes pole W/VE). Need jäävad nähtavaks, loetakse CQ jaoks vabades vahedes hõivatud sagedusteks ja Ctrl+Üles/Alla jätab need vahele; olek arvutatakse logi põhjal iga muudatuse järel ümber, sagedusala ja režiimi kaupa; Kordajad on esile tõstetud: kutsung täisrohelisel või -punasel taustal.
- **spoti kommentaar loeb**: programm loeb sellest avatud võistluse jaoks vajalikud vahetuse väärtused ja kasutab neid, et öelda, kas spot on kordaja. See tunneb ära IOTA viited («IOTA EU-123», «EU123», «EU-123 Isle of X»), lokaatorid («JN61FW»; kahe lokaatoriga kujul «IO91<ES>JN70» kehtib teine, spotitud jaama oma), CQ tsoonid («Z14», «zone 14», «CQZ 14») ja ITU tsoonid («ITU 28»), võistluse loendite koodid (provintsid, USA osariigid, VE provintsid, sektsioonid…), kui kommentaaris on ainult üks või on olemas märksõna («PROV NA», «STATE IN», «DOK P03»). Tavalised sõnad, mis sarnanevad koodidega (IN, OR, ME, NA, TO…), kehtivad ainult märksõna järel. Mida spot ütles, jääb jaama kohta teada ka siis, kui hiljem saabub kommentaarita spot (nt RBN-ist); kui kommentaar midagi ei ütle, kehtivad logi, call history, maa (IOTA) ja teadaolevad lokaatorid;
- IOTA võistlustel on kutsungi kõrval loetud viide; kui kordaja on spoti režiimis juba töötatud, kuid samal sagedusalal teises režiimis puudub, kuvatakse **→SSB** (või **→CW**) ja spoti saabumisel lühike sõnum all («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). See kehtib kõigil võistlustel, mille kordajad loevad režiimi kaupa;
- võistluseväliste sagedusalade spotte vastu ei võeta; võistluseväliste režiimide spotte ei kuvata (režiim on spotis märgitu, muidu tuletatakse sagedusest);
- **ainult üks koht**: jaamast jääb sagedusala ja režiimi kohta ainult viimane spot; kui kaks spotti on kuni 1 kHz kaugusel, kehtib täpsem sagedus. Ebakindlatel spottidel («forse …» (võib-olla …)) pole kordajate täidetud tausta;
- **klõps** spotil: QSY, kutsung väljale ja üleminek S&P-le, nagu N1MM-is. Transiiver võtab ka **spoti režiimi**, kui spot seda ütleb, kui võistlusel on ainult üks režiim või kui sagedus on sagedusala selges lõigus (20 m: CW kuni 14070, SSB alates 14112; 144, 432 ja 1296 MHz: CW alla ,150, SSB sealt ülespoole), ja ainult siis, kui võistlus seda ette näeb; ebaselgetes lõikudes režiim ei muutu;
- **split ja RIT** lülituvad välja, kui lähete spotile, kirjutate sageduse või vahetate sagedusala; VFO keeramisel jäävad need alles. Kui kommentaar ütleb, kus jaam kuulab («UP 2», «DN 1», «QSX 14205»), näitab spot seda ja **teine klõps samal spotil lülitab sisse spliti** sellele sagedusele. «UP» ilma arvuta tähendab CW-s ja digirežiimides 1 kHz, kõnes 5 kHz;
- **Ctrl+↑ / Ctrl+↓**: eelmine või järgmine spot sagedusalal, kordusi, «forse …» (võib-olla …) spotte ja filtritega peidetud spotte vahele jättes;
- **paremklõps** spotil: selle eemaldamine või **… è di…** (… on riigist…), et anda jaamale õige riik (5. peatükk);
- **saate ajal** (CW-, RTTY- või häälsõnum, CW-klaviatuur, suletud PTT või transiiver, mis ütleb, et on TX-is, ka mikrofoni PTT või pedaaliga) klõps spotidel ja joonlaual, Ctrl+↑/↓, klõps panadapteri siltidel ja spektril ning VHF-mooduli küsitud QSY-d **transiiverit ei liiguta**: ilmub ainult hoiatus «In trasmissione: QSY bloccato» (Saate ajal: QSY blokeeritud). Nii ei muuda hajameelne klõps sagedust (ega võimendi või sagedusala dekoodri sagedusala), kui RF välja läheb. Peatuvad ka kuulamisring ja automaatne pööramine. Kui transiiver näib kogu aeg saatvat, lülitage välja **Trasmissione letta dalla radio** (Transiiverist loetud saade) (15. peatükk).

**Filtrid.** Band mapi pealkirjas olev nupp **Filtri** (Filtrid) avab menüü; valikud säilivad ühest käivitusest teiseni ja kehtivad ka panadapteri (ja VHF-mooduli panadapteri) siltidele ning Ctrl+↑/↓-le:

- **Näita töötatud jaamu nende sagedusel**: S&P režiimis töötatud jaamad jäävad band mapile sinna, kus neid töötasite, valikus **Hoia töötatud jaamu** määratud ajaks (vaikimisi 1 tund). Kui klastri spot näitab neid mujal, liiguvad nad kohe. Run režiimis tehtud QSO-sid ei märgita: seal on sagedus teie oma;
- **Märgi panadapteril nähtud hääled (SSB?)**: vt panadapter;
- **Hääled, kus on töötatud jaam: hallina («võib-olla…») ja Ctrl+↑/↓ jätab need vahele**: vaikimisi sees;
- **Eira FT8 ja FT4 spotte**: vaikimisi sees, eemaldab spotid, mida mõne klastri FT8 skimmerid saadavad kümnete kaupa samal sagedusel. Need tuntakse ära režiimi, kommentaari või sageduse järgi. Ei kehti, kui töötate FT8 või FT4 režiimis või ainult digivõistlusel;
- **Nascondi i doppi** (Peida kordused);
- **Nascondi i già collegati (banda e modo)** (Peida juba töötatud (sagedusala ja režiim)): ka jaamad, mida reeglid lubaksid uuesti töötada;
- **Solo moltiplicatori** (Ainult kordajad);
- **Peida kaugemad kui 800 km (alates 50 MHz)**: vaikimisi väljas; km-id muudetakse kohas **Impostazioni › Rete…** (Seaded › Võrk…). Kelle lokaatorit ei teata, jääb alles, samuti see, kes teile vestluses kirjutas või kellel on teiega sked;
- **Üks koht jaama, sagedusala ja režiimi kohta; jäta spotid «võib-olla…» vahele**: vaikimisi sees;
- **Spotile minnes lülita transiiver selle režiimi (CW, SSB, RTTY)**: vaikimisi sees;
- **Jaama vahetamisel lülita split ja RIT välja ning paku «UP» spottidele splitti**: vaikimisi sees;
- **Skimmer: ka need, kes on QSO-s**: kas näidata ka jaamu, mida selle arvuti skimmer kuuleb teisele vastamas, ilma CQ-d kutsumata. Valitakse eraldi **HF-il** (vaikimisi väljas) ja **alates 50 MHz** (vaikimisi sees);
- **Punti minimi** (Minimaalsed punktid): ainult spotid, mis oleksid väärt vähemalt nii palju punkte (töötamatud jaamad kaovad);
- **allikad**: klastri spotid, RBN ja klastri skimmerid, selle arvuti skimmer, ON4KST vestlus (ainult panadapter);
- **Mostra tutto** (Näita kõike) eemaldab filtrid.
- **Hoiata, kui mind spotitakse**: hoiatus, kui teie kutsung ilmub klastrisse ajal, mil kutsute CQ-d, eriti kui sagedus või kutsung on vale. Vaikimisi sees. Kui teie kategooria juhend keelab klastri, ärge seda kasutage.

Sisselülitatud filtriga on nupp paksus kirjas ja ütleb, mitu spotti see peidab, nt «Filtri (12)». Hallid töötamatud jaamad jäävad nähtavaks, kuni filter need eemaldab. Peidetud spotid **loevad ikkagi** hõivatud sagedustena CQ vabade kohtade juures: peidetud kordus ei tekita vaba kohta sinna, kus eetris on keegi.

Ilma klastrita ütleb paneel «Cluster non collegato: Impostazioni › Rete.» (Klaster pole ühendatud: Seaded › Võrk.).

**Spoti saatmine.** Makro `{SPOT}` (vaikimisi CW F10) saadab `DX frequenza nominativo` väljal oleva kutsungi kohta. **Alt+F3** teeb sama; kui väli on tühi, saadab see siin viimati peetud QSO **selle** sagedusega, kui see on vähem kui 10 minutit vana. **Ctrl+Alt+F3** teeb spoti teist endast: võistlustel, kus see on programmi teada keelatud, küsib see enne kinnitust (**Manda lo stesso** (Saada ikkagi) või **Annulla (Esc)** (Loobu)); teistel kontrollige juhendit ise.

### Sagedusalade avanemised (spottide põhjal)

**Vaade › Sagedusalade avanemised (spottide põhjal)…** näitab selle töökoha iga HF-sagedusala ja mandri kohta, mitut eri jaama on teie mandril viimase 10 minuti jooksul kuuldud, ning viimase 3 tunni käiku. Vähemalt 5 jaama korral on sagedusala esile tõstetud: see on avatud. Klõps sagedusalal häälestab transiiveri sinna. Vaja on ühendatud klastrit, soovitatavalt RBN-iga.

### Kus mind kuuldakse (RBN)

**Vaade › Kus mind kuuldakse (RBN)…** näitab, millised skimmerid kuulevad teie CQ-d: selle töökoha iga sagedusala ja mandri kohta, mitu neid oli viimase 15 minuti jooksul, signaalitugevuse mediaani ja viimase 3 tunni käiku. All on skimmerite loend, alates tugevaimast. See aitab valida sagedusala ja antenni või otsustada, kas tasub sagedust vahetada. Skimmerid kuulevad ainult CW-d ja RTTY-d ning vaja on klastri sõlme, mis saadab RBN-spotte.

## 12. Mitu operaatorit

Mitu YA-CONTEST-i koopiat võrgus jagavad logi, koos saatmise interlockiga. Seadistatakse aknas **Impostazioni › Rete…** (Seaded › Võrk…), jaotises **Multi-operatore (più PC in rete)** (Mitu operaatorit, mitu arvutit võrgus).

1. Kõik töökohad avavad sama võistluse.
2. Ühel töökohal: **Collega più postazioni** (Ühenda mitu töökohta) sees, **Questa postazione** (See töökoht) = principale (peamine).
3. Teistel: secondaria (teisene), koos **Indirizzo della principale** (Peamise töökoha aadress; nt 192.168.1.10).
4. **Nome della postazione** (Töökoha nimi) igal erinev (nt RUN1, MULT; tühi = arvuti nimi). Kui kahel arvutil on sama nimi, lükatakse teine tagasi teatega, mis palub seda muuta.
5. Kõigil sama **Porta TCP** (TCP-port; vaikimisi 12070). **Parola segreta** (Salasõna) loob peamine töökoht ise: teistesse pole seda vaja kirjutada.
6. **Trasmettitore** (Saatja): 1 (run) või 2 (mult / TX2).

**Arvuti lubamine võrku.** Esimesel korral küsib teisene töökoht luba liituda: mõlemas arvutis ilmub üleval sama 6-kohaline kood. Kui see klapib, vajutage peamises töökohas **Accetta** (Luba). Arvuti saab salasõna ja jääb **PC di fiducia** (Usaldatud arvutid) hulka (**Impostazioni › Rete…** (Seaded › Võrk…)): järgmistel kordadel liitub see ise. Pärast nuppu **Rifiuta** (Keeldu) see arvuti peale ei käi: **Chiedi di nuovo** (Küsi uuesti) proovib uuesti.

Kui usaldatud arvuti esitab teistsuguse võtme, peatub võrk ja küsib, mida teha: nuppu **È lo stesso PC** (See on sama arvuti) vajutage ainult siis, kui olete selle uuesti paigaldanud või sinna vanema versiooni pannud. **Togli** (Eemalda) peamises töökohas eemaldab arvuti võrgust ja muudab salasõna; teised saavad uue ise.

Vanema versiooniga arvuti ei oska luba küsida: uuendage seda või kopeerige salasõna sinna käsitsi (**Mostra** (Näita) või **Copia** (Kopeeri) peamises töökohas). Uuendage kõik arvutid korraga, mitte kunagi võistluse ajal.

Iga töökoha QSO-d ja QTC-d jõuavad teiste logidesse; samuti muudatused ja kustutamised. Juba täidetud logi alustab esimesest sünkroonimisest. Ühenduse olekut näitab alumine riba. Logi kõrval on fail `.multiop.json` jagamise olekuga. Järjekorranumbriga võistlustel **reserveeritakse number peamisest töökohast**, kui saadate kontrollnumbri (foonis siis, kui liigute kutsungilt kontrollnumbrile): just see läheb logisse ja seni, kuni võrk töötab, ei saada kaks operaatorit kunagi sama numbrit. Kui QSO jääb pooleli, jääb number reas vahele. Kui peamine töökoht ei vasta, teatab hoiatus, et kasutatakse selle arvuti loendurit.

**Erinev logi.** Kui teisese töökoha logis on teine kutsung (ka siis, kui logi on tühi) või QSO-d, mis erinevad võrgu omadest rohkem kui 3 tundi, ei vahetata ühtegi QSO-d enne, kui valite: **Log nuovo vuoto** (Uus tühi logi; see täitub võrgu QSO-dega, praegune jääb arhiivi), **Unisci** (Liida; kahest logist saab üks, kõigi jaoks) või **Annulla** (Loobu; töökoht jääb ühendamata; **Collega** (Ühenda) ülemisel ribal proovib uuesti). Veidi enne võistlust tehtud proovilogi võib tunduda samasugune: kontrollige ise.

**Arvutite kellaaeg.** Kui töökoha kell ja peamise töökoha kell erinevad rohkem kui 2 sekundit, ilmub hoiatus. Kelli ei muudeta: sünkroonige need operatsioonisüsteemis.

**CLEARLOG ja kustutamised.** Võrgus on logi ainult üks. Käsku **CLEARLOG** saab anda ainult peamisest töökohast ja see tühjendab kõigi logi pärast koopia tegemist (16. peatükk). Ka Del-klahviga kustutatud QSO kaob kõigilt: kui selle pidas teine töökoht, ütleb küsimus, milline.

### Võrgus olevad töökohad ja sõnumid (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (Vaade › Võrgus olevad töökohad ja sõnumid…) (**Alt+J** või **Alt+I**, mis selle ka sulgevad) avab akna, mis ütleb, mida iga töökoht teeb: operaator, sagedusala, sagedus, režiim, RUN või S&P, peetud QSO-d, viimane QSO ja sagedusalad, mida see saab kasutada (veerg **Sue bande** (Tema sagedusalad)). Teie rida on esile tõstetud; kollane täpp on sellel, kes saadab. Kui mõni teine töökoht on valinud sagedusalasid, mis on ka teie omad, ütleb seda üleval riba: **Va bene così** (Sobib nii) eemaldab selle. See ei blokeeri midagi.

- **Sõnumid.** Kirjutage all olevale reale ja vajutage **Enter**: kursor läheb tagasi kutsungile. **Alt+G** viib kohe kirjutama. Väljal **A:** (Kellele) valige **tutti** (Kõik) või ainult üks töökoht, ka klõpsuga selle real. Tärn märgib sõnumeid, mis on kirjutatud ainult teile.
- **Passa nominativo** (Anna kutsung edasi) saadab valitud töökohale väljal oleva kutsungi, sageduse ja režiimi. Saaja leiab nupu **Vai a …** (Mine: …) ja spoti oma band mapilt.
- Kui saabub sõnum, ilmub aken ise ja kursor jääb kutsungile. Kui eemaldate valiku **Compare da sola quando arriva un messaggio** (Ilmub ise, kui saabub sõnum), on suletud akna korral sõnum näha alumisel ribal.

Sõnumid jäävad alles, kuni programm on avatud.

### Kui peamine töökoht seisma jääb

Kui peamine töökoht vastab, kuid ei lase arvutit sisse, ütleb riba «Non collegato» (Pole ühendatud) ja põhjuse: salasõna, kell, nimi juba kasutusel, teine võistlus. Sel juhul nuppu **Diventa principale** (Muutu peamiseks) ei ilmu: muidu oleks neid kaks.

Pärast 5 sekundit ilma vastuseta ilmub teisestel töökohtadel üles riba «Rete caduta dalle …» (Võrk katkes kell …). Igaüks jätkab salvestamist oma arvutis.

1. Vajutage **ainult ühes arvutis** **Diventa principale** (Muutu peamiseks) ja kinnitage: sealtpeale annab järjekorranumbrid ja saatmisload see.
2. Sama kohtvõrgu teised töökohad ühenduvad sinna ise ja QSO-d liidetakse, ilma topeltkirjeteta. VPN-i korral või kui tulemüür blokeerib teadaanded (UDP, sama number mis TCP-pordil), muutke käsitsi välja **Indirizzo della principale** (Peamise töökoha aadress) kohas **Impostazioni › Rete…** (Seaded › Võrk…).
3. Kui vana peamine töökoht tagasi tuleb, küsib see, mida teha: **Diventa secondaria** (Muutu teiseseks) või **Resta principale** (Jää peamiseks).

Järjekorranumbritest, mille kaks töökohta saatis võrgu katkestuse ajal, antakse teada (**Vedi** (Vaata) näitab loendit), kuid neid ei muudeta kunagi: korrespondendid on vastu võtnud just need. Võrgukatkestuse riba lülitatakse välja kohas **Impostazioni › Rete… › Rete caduta** (Seaded › Võrk… › Võrk katkes).

### Saatmisreeglid

Kui **Regole di trasmissione** (Saatmisreeglid) on «Automatica (dal contest e dalla categoria)» (Automaatne, võistluse ja kategooria järgi), tulevad reeglid avatud võistluse juhendist ja kategooriast (4. peatükk):

| Kategooria | Võistlus | Reeglid |
|---|---|---|
| single-op | kõik | korraga üks signaal; sagedusala vahetused on piiratud ainult siis, kui kategooria neid piirab (nt EUHFC: 10 sagedusala ja režiimi vahetust tunnis) |
| MULTI-OP, LIMITED või UNLIMITED | kõik | üks signaal sagedusala kohta |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | kaks signaali eri sagedusaladel, kõige rohkem 8 sagedusala vahetust tunnis saatja kohta |
| MULTI-OP, TWO | ARRL DX | nagu eespool, 6 vahetusega tunnis |
| MULTI-OP, TWO | IARU HF | kaks signaali eri sagedusaladel |
| MULTI-OP, ONE | CQ WW CW ja SSB, All Asian, ARI DX, Russian DX, SAC | run ja lisaks mult-jaam teisel sagedusalal, ainult uued kordajad; 10 minutit sagedusala kohta |
| MULTI-OP, ONE | CQ WW RTTY | run ja lisaks mult-jaam teisel sagedusalal, ainult uued kordajad; kõige rohkem 8 sagedusala vahetust tunnis saatja kohta |
| MULTI-OP | WAE | run ja lisaks mult-jaamad teistel sagedusaladel, ainult uued kordajad; 10 minutit sagedusala kohta ainult run-jaamale |
| MULTI-OP, ONE | CQ WPX, ARRL DX | korraga üks signaal, kõige rohkem 10 sagedusala vahetust tunnis |
| MULTI-OP, ONE | IARU HF | korraga üks signaal, 10 minutit sagedusala kohta |
| MULTI-OP, ONE | WW Digi | korraga üks signaal, kuni 8 sagedusala vahetust tunnis |
| MULTI-OP, ONE | ARRL 10 m | korraga üks signaal |

Teised võistlused järgivad oma kirjeldust. Aken ütleb, milline reegel avatud võistlusel kehtib. Loendi teised valikud kehtestavad kindla juhendi.

Enne iga saadet (makro, hääl, TUNE, CW-klaviatuur) küsib töökoht luba; kui reeglid ei luba, saade ei alga ja alumine riba ütleb põhjuse. Mult-jaam saadab ainult siis, kui jooksev kutsung on uus kordaja, kus reegel seda nõuab.

**TX KEELATUD.** Kui reegel ei luba saata, vilgub logi kohal punane kast kollase kirjaga **TX VIETATO** (TX KEELATUD), põhjuse ja järelejäänud ajaga: «20 m libera alle 18:32 · mancano 4:10» (20 m vaba kell 18:32 · jäänud 4:10), «cambi finiti: libera alle …» (vahetused otsas: vaba kell …), «stazione mult: solo nuovi moltiplicatori» (mult-jaam: ainult uued kordajad), «è la banda della run» (see on run-jaama sagedusala) või milline töökoht parasjagu saadab. CW, RTTY, digirežiimid, häälsõnumid ja TUNE on blokeeritud, ka siis, kui võrk katkeb; **mikrofon mitte**: kõnes otsustate ise. QSO, mis peeti ajal, kui reegel seda keelas, jääb logisse ja läheb ülevaatamist vajavate hulka (5. peatükk). Kast lülitatakse välja kohas **Impostazioni › Rete… › TX VIETATO** (Seaded › Võrk… › TX KEELATUD); blokeering jääb.

**Üks operaator, kaks arvutit ja kaks transiiverit.** QSO sõnum peatab teise transiiveri CQ, ka automaatse; selle jätkamiseks vajutage F1. Kui teine saadab parasjagu QSO sõnumit, ootab teie oma ja läheb ise välja, kui see lõpeb, kõige rohkem 30 sekundit; **Esc** eemaldab selle. Siin ei too teise transiiveri signaal esile kirja **TX VIETATO** (TX KEELATUD).

**Mitu operaatorit samal sagedusalal.** QSO on CQ-st tähtsam. Kui teine töökoht peab QSO-d, peatub teie automaatne CQ, saaterida ütleb, keda oodatakse («CQ: aspetto, POSTO2 è in QSO con DL1ABC» (CQ: ootan, POSTO2 peab QSO-d jaamaga DL1ABC)), ja seejärel jätkub see ise. Teise töökoha QSO kehtib seni, kuni kutsung on väljal, ja 45 sekundit pärast tema viimast saadet. Käsitsi vajutatud F1, ilma automaatse CQ-ta, läheb kohe välja. Lülitatakse välja kohas **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Seaded › Võrk… › Automaatne CQ ja teiste QSO-d).

**Kes QSO pidas.** Kirjutage kutsungi väljale **RUN** või **MULT**, et öelda, kas see arvuti on saatja 1 või 2. Ka ühe arvutiga kehtivad need järgmiste QSO-de kohta, kui kategoorias on kaks signaali. Number läheb Cabrillo viimasesse veergu ja seda saab parandada aknas **Modifica QSO** (QSO muutmine).

> ⚠ Tähelepanu: Reeglid tulevad võistluste kirjeldustest ja juhendid muutuvad aastast aastasse: kontrollige neid enne võistlust. Mitme operaatori režiimi on proovitud ainult simuleeritud katsetega, mitte kahe päris arvutiga võrgus: tehke enne võistlust proov.

### IAC rühmas: mitu operaatorit, igaüks oma kutsungiga

IAC-is kasutab iga kutsungit ainult selle omanik. Rühm võib töötada ühe logiga, samast arvutist või mitmest võrgus olevast arvutist: igal operaatoril on oma kordused, oma boonused, oma punktid ja oma EDI-failid. Sektsiooni kutsungiga (IQ) jääb logi ühtseks ja operaatorid on operaatorite väljal.

**Operaatorid.** Aknas **Impostazioni › Operatori, ognuno col suo nominativo…** (Seaded › Operaatorid, igaüks oma kutsungiga…) vajutage **Aggiungi un operatore** (Lisa operaator) ja kirjutage kutsung, lokaator, vatid, nimi, e-post, PClub (ARI sektsiooni kood, 3 märki) ja vajaduse korral alamkategooria. Tühjad lokaator ja vatid on samad mis logi omanikul. Üleval on reeglid, mida enne alustamist teada. Kui parandate kutsungit, ka omaniku oma, muutub see juba peetud QSO-des ja pooleli kirjetes, siin ja teistes ühendatud töökohtades; kes seal selle kutsungiga parajasti töötab, saab õige. Uut logi alustab omanik.

**Operaatori vahetamine.** Klõpsake väljade all kirja **Operatore:** (Operaator) kõrval oleval kutsungil ja valige, kes nüüd töötab; või kirjutage **OPON** ja vajutage Enter. Sealtpeale on kutsung, lokaator ja võimsus sõnumites, QSO-des ja tulemuses tema omad. Logis ütleb veerg **Operatore** (Operaator), kelle oma iga QSO on. Logi uuesti avamisel jätkatakse sellega, kes viimati töötas.

**Mitu arvutit võrgus.** Iga QSO jääb sellele, kes selle pidas. Kuid **operaatorite andmed võrgu kaudu ei liigu**: kutsung, lokaator ja muu tuleb kirjutada igas arvutis. Liigub ainult kutsungi parandus, nendesse arvutitesse, mis on sel hetkel ühendatud: kui mõni arvuti oli ühendamata, parandage see ka seal. Kui saabub QSO operaatorilt, keda seal pole, ilmub reale **Operatore** (Operaator) **⚠ NOMINATIVO: da completare** (KUTSUNG: täiendada): klõpsake, kontrollige kutsungit ja lokaatorit, seejärel **OK**. Tema QSO-d teistele ei loe; kuni lokaator on tühi, arvestatakse km-id omaniku lokaatorist. Kui kutsungi asemel on «?», kirjutage, kes need QSO-d pidas.

**Eelmisest logist kopeerimine.** Koostab loendi, **QSO-sid ei salvesta**: juhend nõuab, et iga operaator peaks oma QSO tõesti ise.

- Loend näitab jaamu, kellega eelmine operaator või mõni teine teie valitud operaator sellel sagedusalal ja selles voorus sidet pidas.
- Klõps jaamal või **Alt+D** esimese jaoks paneb väljadele kutsungi ja lokaatori, mis tuleb kinnitada. Sagedus ei muutu ja midagi ei saadeta.
- Kutsuge jaama ja pidage QSO: see läheb logisse Enteriga, oma raporti ja oma kellaajaga. Seejärel kaob jaam loendist.

**Üks EDI iga operaatori ja sagedusala kohta.** **File › Prepara i log EDI per l'invio…** (Fail › Valmista EDI-logid saatmiseks ette…) kirjutab need kõik korraga; väljal **File di:** (Kelle failid) valite, kelle kontrolli vaadata. Igaüks saadab enda omad. Alamkategooria (NEWBIE, PORTATILE) läheb faili märkustesse. Kui impordite EDI-, Cabrillo- või ADIF-faili operaatorilt, keda logis pole, lisatakse ta koos oma QSO-dega rühma; impordieelne kokkuvõte ütleb seda. Seejärel kontrollige tema andmeid operaatorite aknas.

**Mis välja läheb ja millise kutsungiga.** QSO läheb välja ainult selle kutsungiga, kes selle pidas. Kus teenus lubab ainult üht kutsungit, jäävad teised QSO-d välja ja hoiatus ütleb, mitu neid on.

| Väljund | Saadetavad QSO-d | Kutsung |
|---|---|---|
| LoTW ja saatmisaknast QRZ | praeguse operaatori omad; teiste jaoks vahetage operaatorit ja korrake | praegune operaator, oma Station Locationi ja oma QRZ võtmega |
| QRZ, töötamise ajal | omaniku omad | omanik |
| Club Log | ainult ühe operaatori omad | see, mis on väljal **Nominativo del log** (Logi kutsung); kui see on tühi, siis omanik |
| QLog, ADIF, CSV, QSL-sildid | kõik | igaüks oma |
| UDP saatmisteed | kõik; kui teel on **nominativo di stazione** (jaama kutsung), siis ainult selle omad | igaüks oma |
| Cabrillo ja kokkuvõte | praeguse operaatori omad | praegune operaator |
| EDI | kõik, üks fail iga operaatori ja sagedusala kohta | igaüks oma |
| Veebitulemus | praeguse operaatori tulemus | praegune operaator |
| Koopia jaama logisse | selle logi kutsungi omad | jaama logi oma |

> ℹ Märkus: Hoiatus ilmub, kui teie kutsungis on /QRP, /P või /M või kui olete rühmas CW-s või digirežiimis: juhend keelab need, programm ei blokeeri. Kaks operaatorit ei tohi kunagi korraga saata. Rida **Operatore** (Operaator) lülitatakse välja valikuga **Operatori in gruppo** (Operaatorid rühmas) (15. peatükk).

## 13. Võrk: Club Log, QRZ, QLog, veebitulemus, WSJT-X

Kõik aknas **Impostazioni › Rete…** (Seaded › Võrk…); OK-ga käivituvad ühendused uuesti.

### Muud programmid (UDP)

**Messaggi UDP come N1MM** (UDP-sõnumid nagu N1MM) (aadressile 127.0.0.1:12060): RadioInfo ja spotid, programmidele nagu HamContestMap, rotaatorid, statistika ja **võrgu sagedusala dekoodrid**. QSO-d lähevad välja saateteede kaudu. Mitu sihtkohta eraldatakse tühikuga, nt `127.0.0.1:12060 192.168.1.255:12060` (teine on koduvõrgu broadcast).

**RadioInfo** läheb välja **kohe** iga sagedusala, režiimi, saate (TX-i algus ja lõpp), spliti või TX-sageduse, Run/S&P muutuse korral ning siis, kui sagedus nihkub rohkem kui lävi **RadioInfo subito oltre (Hz)** (RadioInfo kohe üle (Hz)) (vaikimisi 1000 Hz; väikesed nihked liidetakse). Tihedad muutused, nagu kiiresti keeratud VFO, kogutakse kokku: kuni 5 paketti sekundis ja alati läheb välja viimane olek. Muutusteta läheb see ikkagi välja iga 10 sekundi järel, nagu N1MM. Paketis on N1MM-i dokumentatsiooni väljad: `Freq` ja `TXFreq` **kümnetes Hz-des** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` ja `FocusRadioNr` (praegu 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (valves olev operaator), `FunctionKeyCaption` (viimati kasutatud F-klahv), `RadioName` ja `IsConnected` (CAT-i kaudu ühendatud transiiver).

**Võrgu sagedusala dekoodrid.** Sagedusala dekoodrid, mis loevad N1MM-i RadioInfot, nagu HRS-i (Ham Radio Server) **StationLink 8** ja **GhostBD**, lülitavad antenne ja filtreid `Freq` ja `RadioNr` järgi: lisa sihtkohale dekoodri aadress (või võrgu broadcast) koos pordiga, mida see kuulab, tavaliselt 12060. StationLinkis on skaala «Hz per unit = 10». Kohese saatmisega lülitab dekooder hetk pärast sagedusala vahetust, mitte kuni 10 sekundit hiljem.

**Vie d'invio dei QSO** (QSO-de saateteed): iga logitud QSO läheb välja kõigil sisselülitatud teedel, nii paljudel kui soovite, igaühel oma vorming, aadress ja port (mitu sihtkohta eraldatakse «;»):

| Vorming | Kellele | Märkused |
|---|---|---|
| N1MM (XML) | HamAwardi HamConnect (127.0.0.1:12060), N1MM ja seda lugevad programmid | ka QSO-de parandused ja kustutamised |
| WSJT-X ADIF | jaamalogid, mis võtavad QSO-sid vastu WSJT-X-ist (nt Log4OM pordil 2237), teised logi eksemplarid | nagu WSJT-X-i sõnum «Logged ADIF» |
| ADIF | logid, mis võtavad UDP kaudu vastu QSO ADIF-vormingus | puhas ADIF-tekst |

Tee **nominativo di stazione** (jaama kutsung) asendab sellel teel teie oma: see on mõeldud HamAwardi Awardi jaoks, mis soovib erijaama kutsungit. IAC-is rühmas saadab tee aga ainult selle kutsungi QSO-d (12. peatükk). Vaikimisi on kaks teed: HamConnect/N1MM ja jaamalogi pordil 2237 (väljas).

> ⚠ Tähelepanu: Ärge saatke teed samale pordile, millel YA-CONTEST võtab vastu WSJT-X-ilt: kaks programmi samas masinas ei saa kuulata sama porti (välja arvatud multicastiga). YA-CONTESTi enda tagasi tulevaid QSO-sid eiratakse igal juhul.

**WSJT-X / JTDX / MSHV / NBMODES** (vaikimisi väljas, port 2237): dekodeeringud ilmuvad paneelile Testo ricevuto (Vastuvõetud tekst), WSJT-X-i salvestatud QSO-d lähevad ise logisse («Registrato da …», Salvestanud …), dekodeeritud lokaatoriga, kui kontrollnumber seda ei sisalda; kaks korda saabunud sama QSO jäetakse kõrvale. Režiim järgib WSJT-X-i ainult siis, kui transiiver on DATA-s või kui CAT-i pole; CW-s, SSB-s ja FM-is jääb transiiveri oma. Kõneta võistlustel järgib see seda ka SSB-s. Ilma CAT-ita ütleb sagedusala WSJT-X: 28,074 MHz on 10 meetrit või 144 MHz, kui kohas **Tabella per banda…** (Sagedusalade tabel…) on see transverter ja võistlus on ainult VHF. Kui võistlus seda režiimi ei luba, siis QSO logisse ei lähe: see jääb WSJT-X-i logisse ja teade ütleb seda. Kui porti kasutab juba teine programm (JTAlert, GridTracker, teine logiprogramm), kasutage **Indirizzo multicast** (Multicast-aadress) 224.0.0.1, sama ka WSJT-X-is (Settings › Reporting › UDP Server): nii saavad kõik. Arvestatakse ainult programme, mis töötavad selles arvutis; kui teie WSJT-X on mõnes teises arvutis, lülitage sisse **Da un altro PC** (Teisest arvutist).

### Veebitulemus

Veebitulemus avaldab teie deklareeritud tulemuse reaalajas tulemustabelites, kuni võistlus käib. **Vaikimisi on see välja lülitatud**: YA-CONTEST ei saada midagi, kuni te selle sisse lülitate.

**Kuidas sisse lülitada.** Kahel viisil, valiku järgi:

- ainult ühe võistluse jaoks: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Seaded › Selle võistluse andmed ja kategooria… › Saada tulemus) või **Impostazioni › Rete… › Questo contest** (Seaded › Võrk… › See võistlus);
- kõigi võistluste jaoks: **Impostazioni › Rete… › Tutti i contest** (Seaded › Võrk… › Kõik võistlused).

Uued võistlused algavad alati väljalülitatuna, kui te pole valinud **Tutti i contest** (Kõik võistlused).

**Mida saadetakse ja kellele.** Iga **n minuti** järel (vaikimisi 5, 2 kuni 60) läheb välja XML-sõnum `<dynamicresults>`, samas vormingus nagu N1MM, Win-Test, DXLog ja QARTest. See sisaldab:

- kutsungit, operaatoreid (ainult kutsungid) ja klubi;
- võistluse kategooriat: operaator, abi (ASSISTED või NON-ASSISTED), sagedusalad, võimsus, režiim, saatjad, jaam, aeg ja overlay;
- CQ ja ITU tsooni, sektsiooni või provintsi, DXCC prefiksit ja lokaatorit;
- iga sagedusala QSO-sid, punkte ja kordajaid; seejärel kogusummasid ja tulemust.

Logi ei saadeta: ühtegi töötatud kutsungit, e-posti ega aadressi. Valige serverid:

| Server | Kuidas saadetakse | Konto |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST aadressile `https://contestonlinescore.com/post/`, XML UTF-8-s, HTTP Basic autentimine | Tasuta profiil aadressil contestonlinescore.com/profile: **Nominativo COSB** (COSB kutsung) ja **Password COSB** (COSB parool). Põhikutsung autendib ka profiili teisi kutsungeid. |
| **contestscope.com** (ContestScope) | Eraldi saatmist pole: ContestScope näitab COSB-sse jõudnud tulemusi | Märkimine lülitab COSB sisse. ContestScope'i kontot on vaja ainult isiklike vaadete jaoks (MY RACE, Cockpit). |
| **contest.run** (R4WW Live Score) | POST aadressile `http://contest.run`, sama XML | Valikuline. Ilma **utente** (kasutaja) ja **password** (parool) väljadeta on saatmine anonüümne ja võistluse ajal on kutsung osaliselt peidetud. Registreeritud kasutajaga (tasuta, peab ühtima võistluse kutsungiga) on tulemus kaitstud. Dokumenteeritud aadress pole krüpteeritud. |
| **Altri server** (Muud serverid) | Üks rea kohta, sama XML (nt `https://hamscore.com/postxml/`), ühise **Utente** (Kasutaja) ja **Password** (Parool) väljaga | Sõltub serverist. |

Mõnel võistlusel on serveriti erinevad nimed ja YA-CONTEST kohandab need ise. Näiteks Contest delle Sezioni ARI muutub ARI-SEZIONI-ks. IARU R1 VHF muutub COSB-s VHF-REG-1-ks ja contest.run-is REG1-50-ks, REG1-145-ks või REG1-432-UP-ks, sõltuvalt kategooria sagedusalast.

**Vead ja kordused.** Riba näitab hoiatust ainult siis, kui tulemus muutub. Hoiatused on itaalia keeles: kutsungit või parooli ei aktsepteeritud, võistlus suletud või tundmatu, kategooria tagasi lükatud, server pole kättesaadav. Ilma võrguta või kui server on ajutiselt rivist väljas, korratakse saatmist 1, 2, 4… minuti pärast, kuid mitte kunagi sagedamini kui valitud intervall. Vigu, mis ise ei lahene, näiteks vale parool või suletud võistlus, proovitakse uuesti alles järgmisel intervallil. Loeb ainult viimane tulemus: saatmata vahetulemused visatakse ära. **Ultimo invio** (Viimane saatmine) näitab tulemust ja **Invia ora** (Saada kohe) saadab kohe, juba salvestatud seadetega.

**Millal saadetakse.** Tulemus saadetakse ise võistluse ajal ja kuni 6 tundi pärast lõppu. Kui avate logi hiljem parandamiseks uuesti, ei saadeta enam midagi; **Invia ora** (Saada kohe) saadab selle siiski, ühe korra. Kui programm võistluse kuupäevi ei tea, saadetakse alati.

> ℹ Märkus: Võrreldes varasemate versioonidega on saatmine üle läinud contestonlinescore.com-i dokumenteeritud vormingule: toores XML kutsungi ja parooliga. Varem saadeti vormiväli ilma autentimiseta. Kui teil oli **Invia il punteggio** (Saada tulemus) sisse lülitatud, jääb valik alles ja kehtib kõigile võistlustele. Esimesel käivitamisel tuletab hoiatus meelde sisestada COSB kutsung ja parool. Kui teil see sisse lülitatud polnud, jääb see välja lülitatuks.

> ⚠ Tähelepanu: Mõned reeglid piiravad, mida NON-ASSISTED jaam võib võistluse ajal vaadata. ContestScope näiteks peidab sagedusalade üksikasjad vastavalt deklareeritud kategooriale. Kontrollige võistluse reegleid.

### Varukoopia

**Cartella di copia (anche cloud)** (Koopiakaust, ka pilves): näiteks OneDrive'i või Dropboxi kaust või mälupulk. Kirjutage see või valige nupuga **Sfoglia…** (Sirvi…). Logi kopeeritakse iga 10 QSO ja iga 10 minuti järel uude faili `… .copia-data-ora.yalog`; alles jäävad iga logi viimased 5 koopiat.

Kui kausta pole, pakub uue võistluse avamisel seda üleval kollane riba: **Scegli la cartella…** (Vali kaust…), **Non chiedermelo più** (Ära enam küsi) või **Chiudi** (Sulge) (märkeruut **Senza cartella** (Ilma kaustata)). Kui kopeerimine enam ei õnnestu, näiteks seetõttu, et mälupulk tuli lahti, teatab riba sellest koos põhjusega, kuni see jälle töötab; avatud logi jääb puutumata.

### Club Log

Valikuga **Invia i QSO a Club Log** (Saada QSO-d Club Logi) läheb iga äsja salvestatud QSO saidile clublog.org võistlusel **DXpedition**; valikuga **Anche nei contest** (Ka võistlustel) kõigil võistlustel. Ilma võrguta jäävad QSO-d järjekorda ja saadetakse, kui võrk taastub. Kui Club Log mõne QSO tagasi lükkab, ütleb alumine riba, millise ja miks, ning teiste saatmine jätkub. Vaja on **E-mail**, **Password** (Parool; parem Club Logi «Application Password»), **Nominativo del log** (Logi kutsung; tühi = avatud võistluse oma) ja **Chiave API** (API-võti), mille Club Log annab taotluse peale oma kasutajatoe kaudu.

**File › Invia tutto il log a Club Log** (Fail › Saada kogu logi Club Logi) saadab kogu logi ühes failis: esmakordseks saatmiseks või pärast pikka võrgukatkestust. IAC-is rühmas saadetakse ainult ühe kutsungi QSO-d (12. peatükk).

### QRZ.com

**Cerca i nominativi su QRZ** (Otsi kutsungeid QRZ-ist): pärast lühikest kirjutamispausi ilmuvad välja alla nimi, linn, lokaator, QSL manager ja LoTW. Täielikud andmed QRZ XML-tellimusega; ilma selleta ainult osa. **Invia i QSO al logbook QRZ** (Saada QSO-d QRZ logbooki; DXpedition või ka võistlustel) koos **Chiave API del logbook** (Logbooki API-võti), mis kopeeritakse logbooki seadetest saidil qrz.com. IAC-is rühmas saadetakse ise ainult omaniku QSO-d (12. peatükk).

> ℹ Märkus: Võistlustel, mis keelavad kutsungite andmebaasid (WRTC), kasutab check partial ainult juba töötatud kutsungeid ning N+1 ja QRZ on välja lülitatud.

**LoTW ja QRZ pärast võistlust.** **File › Invia i QSO a LoTW e QRZ…** (Fail › Saada QSO-d LoTW-sse ja QRZ-i…) saadab mõlemale platvormile avatud logi QSO-d, mida te pole veel saatnud. See kehtib iga võistluse ja jaama logi kohta. Märkige, kuhu saata, ja vajutage **Invia** (Saada); iga kirje alla ilmub tulemus ja logisse jääb märge selle kohta, mis on juba saadetud. IAC-is rühmas saadetakse ainult praeguse operaatori QSO-d (12. peatükk).

- **LoTW** käib läbi ARRL-i programmi **TQSL**, mis peab olema koos teie sertifikaadiga paigaldatud. Valige **Station Location** (see peab kuuluma logis kasutatud kutsungile). Sertifikaadi parooli, kui see on olemas, küsib TQSL.
- **QRZ.com** nõuab välja **Chiave API del logbook** (Logbooki API-võti), mille leiate logbooki seadetest saidil qrz.com. QSO-d saadetakse ükshaaval, umbes kaks sekundis: 1000 QSO-d võtab umbes kümme minutit. **Ferma** (Peata) katkestab saatmise; järgmisel korral jätkatakse sealt, kus pooleli jäi.

Kordusi ja QSO-sid märkega «Non contare» (Ära arvesta) ei saadeta. Pärast saatmist parandatud QSO läheb tagasi saadetavate hulka. **Invia di nuovo anche i QSO già inviati** (Saada uuesti ka juba saadetud QSO-d) alustab otsast peale: QRZ ja LoTW tunnevad topeltkirjed ära.

### QLog

[QLog](https://github.com/foldynl/QLog) on OK1MLG jaamalogi. Valikuga **Invia i QSO a QLog** (Saada QSO-d QLogi) (Impostazioni › Rete › QLog (Seaded › Võrk › QLog)) läheb iga logitud QSO ka QLogi logisse, kõigis võistlustes (kordused mitte). **File › Invia tutto il log a QLog** (Fail › Saada kogu logi QLogi) saadab kogu logi ja jätab vahele QSO-d, mis QLogil juba on (sama kutsung, sagedusala, režiim ja minut): seda saab korrata ilma duplikaate tekitamata. On kaks **Metodi** (Meetodit):

- **Database (qlog.db)** (Andmebaas): YA-CONTEST kirjutab otse QLogi faili. **File qlog.db** (Fail qlog.db) tühi = vaikimisi fail: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Sirvi…) teise faili jaoks. Enne kirjutamist kontrollib YA-CONTEST logi skeemi versiooni (proovitud kuni 45) ja vajalikke veerge: kui ta neid ei tunne, ei kirjuta ta ja ütleb seda. Sisselülitatud **Copia di sicurezza** (Varukoopia) korral kopeerib see enne iga seansi esimest kirjutamist qlog.db originaali kõrvale (`qlog.db.yacontest-data-ora.bak`, alles hoitakse viimased 5). **Prova** (Proovi) avab faili ainult lugemiseks ja näitab selle skeemi.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST saadab iga QSO nii, nagu WSJT-X seda saadab, aadressile **Indirizzo UDP di QLog** (QLogi UDP-aadress) (vaikimisi 127.0.0.1:2237; QLogis: Seaded › WSJT-X). See on kõige turvalisem meetod, kui QLog on avatud: QLog logib QSO ise, oma jaamaprofiiliga. Kui ka YA-CONTEST võtab WSJT-X-ilt vastu pordil 2237, muuda üht kahest pordist.

Mis läbi läheb: kutsung, kuupäev ja kellaaeg, sagedus, sagedusala, režiim ja alamrežiim, raportid, saadetud ja vastuvõetud vahetus (STX/SRX ja STX_STRING/SRX_STRING), lokaator ja kaugus, kui on, CONTEST_ID (võistluse Cabrillo nimi), operaator, jaama kutsung ja lokaator, DXCC riik, kontinent, CQ ja ITU tsoonid (cty.dat-ist), võimsus, kommentaar. ADIF-väljad, millel QLogis veergu pole (nagu YA-CONTEST-i täielik vahetus), lähevad QLogi välja «fields» ja tulevad uuesti välja tema ADIF-ekspordis.

> ⚠ Tähelepanu: Andmebaasi meetodiga ja avatud QLogiga on QSO-d failis kohe, aga QLogi logitabel ei värskendu ise: QLog loeb tabeli uuesti, kui muudad filtrit või otsid, kui logid QLogis QSO või taaskäivitamisel. YA-CONTEST kirjutab ainult uusi ridu ega puutu kunagi QLogi omi: **YA-CONTEST-is tehtud parandused ja kustutamised QLogi ei jõua** (kummagi meetodiga); need tuleb QLogis korrata.

## 14. Eksport ja logi saatmine

Menüü **File › Esporta** (Fail › Ekspordi):

| Valik | Fail |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = esimese QSO päev), Cabrillo 3 võistluse päise ja kategooriaga, deklareeritud tulemuse ja QTC-dega. Avaneb sama aken, mis käsuga **Prepara il Cabrillo per l'invio** (Valmista Cabrillo saatmiseks ette) |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | üks fail sagedusala kohta (REG1TEST), mitte kunagi eri sagedusalasid samas failis: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, teie valitud kaustas; kui juhend nõuab oma nime, kasutatakse seda (Romagna: `NOMINATIVO_432F.edi`); iga SSB/CW QSO režiim tuletatakse kahest raportist (2 numbrit = kõne, 3 numbrit = CW): 1 SSB, 2 CW, 3 saadetud SSB ja vastu võetud CW, 4 saadetud CW ja vastu võetud SSB. Segatud QSO puhul piisab vastuvõetud raporti parandamisest. Raportid, mille lõpus on s, a või m (59s, 55a), jäävad nii, nagu te need kirjutasite, ega muuda režiimi |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (QSL-sildid, CSV printimiseks) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Tulemuse kokkuvõte…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO-d, punktid ja kordajad sagedusalade kaupa, kordused, QTC, ODX, tulemus |

Cabrillo eripärad juhendite järgi:

- LOCATION: USA ja Kanada jaoks osariik või sektsioon, teistele «DX»; ARI Sezioni ja 40/80 jaoks ASC-kood (või NM);
- RST kontrollnumbris ainult siis, kui võistlus seda ette näeb;
- vastuvõetud järjekorranumber 3 numbriga («7» → «007»);
- IOTA viited sidekriipsuga kujul (EU-031) IOTA-väljaga võistlustel;
- saatja veerg WRTC, multi-two ja nende multi-single'i kategooriate jaoks, mis lubavad mult-jaama;
- CQ WW RTTY: «DX» jaamadele väljaspool USA-d ja Kanadat; IOTA: CATEGORY-DXPEDITION.

**Importimine.** **File › Importa › Log Cabrillo, ADIF o EDI…** (Fail › Impordi › Cabrillo, ADIF või EDI logi…) näitab enne kõigi valitud failide kokkuvõtet: kutsung, kuupäevad, uued ja juba logis olevad QSO-d ning hoiatused (teine võistlus, teine kutsung, väljaspool võistlusaega). Nupuga **Importa** (Impordi) teeb programm logist koopia algse faili kõrvale ja lisab QSO-d, jättes vahele juba olemasolevad (sama kutsung, sagedusala, režiim ja minut; kui failis on samas minutis kaks ja logis ainult üks, siis teine lisatakse). WAE võistlustel tulevad Cabrillo failist (ka N1MM-i omast) kaasa ka **QTC-d**, nii vastuvõetud kui ka saadetud, juba olemasolevaid kordamata. **File › Importa › Definizione di contest N1MM (.udc)…** (Fail › Impordi › N1MM-i võistluse kirjeldus (.udc)…) lisab võistluse (salvestatakse profiilis kausta `contest`): kontrollige punkte ja kordajaid, UDC ei kirjelda kõiki. **Modifica › Annulla ultima modifica al log** (Muuda › Võta logi viimane muudatus tagasi) eemaldab kõik korraga, ka QTC-d, ka teistes töökohtades.

**EDI-faili importimine.** Kokkuvõttes loetakse QSO juba logis olevaks, kui sellel on sama jaam ja sagedusala 10 minuti piires (kus režiim loeb korduste puhul, on CW ja kõne kaks QSO-d). Read `ERROR` jäävad välja.

Logi saatmine korraldajale toimub tema veebilehe kaudu või e-postiga, eksporditud Cabrillo (või EDI) failiga.

### Cabrillo ettevalmistamine saatmiseks

**File › Prepara il Cabrillo per l'invio…** (Fail › Valmista Cabrillo saatmiseks ette…) kontrollib logi uuesti ja valmistab faili ette, kõik ühes aknas:

- valitud **kategooria** ja teised võimalikud, igaühe QSO-de, punktide, kordajate ja tulemusega ning sellega, mitu QSO-d jääks välja; **Passa a questa** (Vali see) vahetab selle;
- **deklareeritud tulemus**: teie kategooria oma, mitte kogu logi oma (kui olete näiteks 20 m kategoorias, loeb 20 m);
- **kuhu saata** ja tähtaeg, arvutatud juhendi järgi: kontrollige seda võistluse veebisaidil;
- **teated**: puuduvad andmed (nimi, e-post, operaatorid), puudulikud kontrollnumbrid, tsoonid 00, QSO-d väljaspool aega, ette nägemata sagedusalad või režiimid ning see, mida leiab reeglite kontroll. Topeltklõps real: QSO parandamine.

**Salva il Cabrillo…** (Salvesta Cabrillo…) kirjutab faili; salvestada saab ka siis, kui teateid on alles. **Ricontrolla** (Kontrolli uuesti) teeb arvestuse uuesti. **Log inviato** (Logi saadetud) märgib logis, et olete selle saatnud, ja märge eemaldatakse uuesti vajutades; see on ka EDI-logide aknas.

**File › Quale categoria?…** (Fail › Milline kategooria?…) näitab ainult kategooriate võrdlust, ka võistluse ajal. Kontroll lülitatakse välja sealsamas või aknas **Dati e categoria** (Andmed ja kategooria): siis on deklareeritud tulemus kogu logi oma.

**Veel saatmata logid.** Käivitamisel tuletab aken meelde lõppenud võistluste logid, mida pole veel saadetuks märgitud, koos tähtaja ja järelejäänud ajaga (kuni 7 päeva pärast seda): **Apri il log** (Ava logi), **Log inviato** (Logi saadetud) või **Ricordamelo la prossima volta** (Tuleta mulle järgmine kord meelde). Lülitatakse välja samas aknas või aknas **Dati e categoria** (Andmed ja kategooria).

### EDI-logide ettevalmistamine saatmiseks

**File › Prepara i log EDI per l'invio…** (Fail › Valmista EDI-logid saatmiseks ette…) kirjutab kohe iga töötatud sagedusala kohta ühe EDI-faili kausta `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (kaasaskantavas versioonis kausta `profilo/EDI`; nupuga **Cambia cartella…** (Muuda kausta…) valite teise), lisaks aruande `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, ja kontrollib neid nii, nagu teevad kontrollrobotid (IARU/ARI robot, VHFcc, UBN aruanded). Üleval kokkuvõte sagedusalade kaupa: QSO-d, kordused, punktid, tulemus, ODX, sektsioon ja kategooria. Selle all märkused, sagedusala kaupa ja esmalt vead: puuduvad, vigased või 4-märgilised lokaatorid; lokaator, mis erineb andmebaasides olevast (call history, MasterVHF, CALL3, vhf.csv: näidatakse mõlemat) või sama jaama poolt teisel sagedusalal antust; teie omaga sama lokaator; sagedus väljaspool faili sagedusala; märkimata kordused; QSO-d väljaspool kuupäevi või võistluse kestusest pikemad; puuduvad, mittenumbrilised, korduvad või lünkadega RST-d ja järjekorranumbrid; režiimikood, mis ei klapi RST-dega; vigased kutsungid; puudulik päis (PCall, PWWLo, PSect, PBand, RName, e-post RHBBS-is, operaatorid mitme operaatori korral, TName); ümberarvutatud punktid, summad ja ODX; ebatavalised kaugused mikrolainetel. Euroopas võistluse ajal lokaatorit ei vahetata: teise lokaatoriga saadetud QSO või eri sagedusalade erineva PWWLo-ga failid on vead. Klõps märkusel valib QSO logis (topeltklõps logis selle parandamiseks); seejärel **Ricontrolla e riscrivi** (Kontrolli uuesti ja kirjuta üle). Kui juhendi sektsiooni pole valitud, ütleb aken seda ja **Dati e categoria…** (Andmed ja kategooria…) laseb selle valida. **Apri cartella** (Ava kaust) näitab faile, mis on valmis võistluse veebisaidile üleslaadimiseks. Kui olete EDI-faili käsitsi muutnud, ei kirjuta programm seda ise üle: see küsib **Tieni il mio** (Jäta minu oma) või **Riscrivi** (Kirjuta üle). Alles jäetud fail jääb nii, nagu on, isegi kui te hiljem logi parandate; **Ricontrolla e riscrivi** (Kontrolli uuesti ja kirjuta üle) küsib uuesti.

**Kuhu saata.** Üleval on aadress, kuhu logid saata, tähtaeg ja juhendi märkused, koos nupuga **Apri** (Ava), mis viib veebisaidile või e-posti juurde. Programm ise midagi ei saada. Kui sagedusaladel on eri päevadel tähtaeg, ütleb veerg **Entro il** (Tähtaeg) iga sagedusala kõrval selle kuupäeva; üleval ja käivitamisel ilmuvas meeldetuletuses on kõige lähem. IAC-is rühmas on iga operaatori ja iga sagedusala kohta üks fail (12. peatükk).

**Sektsioon ja jaama andmed.** Sektsioon valitakse tabelis iga sagedusala jaoks eraldi. **Stazione per banda…** (Jaam sagedusalade kaupa…) hoiab iga sagedusala võimsust, antenni, kõrgust ja transiiverit ning kehtib kõigile võistlustele; tühi lahter võtab jaama üldise andme. Kui faili kirjutatud operaatorid pole need, kes QSO-d pidasid, ütleb seda üks rida ja **Usa chi ha fatto i QSO** (Kasuta QSO-de pidajaid) parandab need; **Elenco della stazione** (Jaama loend) toob tagasi endise. Sagedusalade kaupa tehtud valikud kehtivad ainult selle logi jaoks; kui muudate sektsiooni või operaatoreid aknas **Dati e categoria** (Andmed ja kategooria), kehtivad uued kõigil sagedusaladel.

**0 punktiga QSO-d.** QSO-d märkega «Non contare» (Ära arvesta) lähevad välja reana `ERROR`. Need, mis peeti pärast lõppu või pärast kategooria 6 tundi, ilma lokaatorita või 4-märgilise lokaatoriga seal, kus vaja on 6 märki, jäävad faili 0 punktiga, summadest välja.

Kontroll annab teada ka: kunagi nägemata kutsungist, mis on peaaegu sama mis samast lokaatorist tuntud, jaama tavapärasest erinevast lokaatorist, üle 14 märgi pikkustest kutsungitest, üle 75 märgi pikkustest ridadest, täpitähtedest, korduvatest või vales järjekorras päisekirjetest.

### Statistika ja logide kontroll

**Fail › Statistika ja logide kontroll…** loob avaldamiseks veebilehed: tulemus, QSO-d tunnis ja sagedusalade kaupa, mandrid, kordajad, riigid ja suurendatav kaart DXCC riikide, call area'de, ruutude ja IOTA rühmadega. Lokaatoriga võistlustel on ka kaugused ja kaugeimad QSO-d. Lehed avanevad ka ilma internetita ja neid saab muutmata kujul kopeerida mis tahes veebiserverisse.

**Avatud võistlus**: teie logi leht.

**Logide kaust**: mitme jaama Cabrillo-, EDI- või `.yalog`-logid, näiteks need, mille võistluse korraldaja on saanud. Programm tuvastab võistluse, arvutab tulemused uuesti ja otsib iga QSO-d korrespondendi logist. Võimalikud tulemid:

| Tulem | Tähendus |
|---|---|
| kinnitatud | kaks logi klapivad |
| pole kontrollitav | teine jaam logi ei saatnud: QSO kehtib |
| vale kutsung | QSO on peaaegu sama kutsungiga jaama logis: tühistatud |
| vale kontrollnumber | kirja pandud kontrollnumber pole see, mis saadeti: tühistatud |
| teises logis puudub | teine jaam saatis logi, kuid QSO-d seal pole: tühistatud |
| erinev sagedusala | kaks jaama märkisid selle eri sagedusaladele: tühistatud |
| erinev aeg | kaks aega erinevad liiga palju: QSO kehtib, hoiatusega |
| pole lubatud | väljaspool aega, ette nägemata sagedusala või juhendiga keelatud: tühistatud |

Lubatud ajaerinevus ja karistus valitakse aknas. RST-d ei võrrelda. WAE QTC-ridu ei ristkontrollita. Paremusjärjestus on programmi arvutus, mitte võistluse ametlik tulemus.

**Sama võistluse 2–4 logi võrdlus**: leht, kus on tulemus ja QSO-d tundide kaupa, QSO-d ja kordajad sagedusalade kaupa, pausid ning ainult ühe poolt töötatud jaamad. Iga jaama kohta loetletakse vahele jäänud kordajad koos kellaaja ja nende töötajate kutsungiga. Sobivad ka teie eri aastate logid. Leht sisaldab kõigi võrreldud logide QSO-sid: avaldage see ainult nende koostajate nõusolekul.

Iga jaama kaardi all näitab **Vaata võistlust uuesti** sidesid nende toimumise järjekorras; liuguriga saab liikuda kindlale kellaajale.

CW-võistlustel loetleb kontroll ka kõige sagedamini valesti vastu võetud märgid, näiteks 5 kirja pandud kui H: igaüks saab enda omad privaatses aruandes, kõigi omad on avalehel.

Tulemus läheb kausta `Documenti/YA-CONTEST/statistiche`: kaust `sito` on avaldamiseks; kaustas `rapporti-privati` on iga jaama kohta fail tema vigadega ja seda **ei tohi avaldada**: igaühele saadetakse tema oma. Lehtedel pole nimesid, e-posti, aadresse ega jaama täpseid lokaatoreid, ainult ruut (JN70).

IOTA rühmad ilmuvad kaardile, kui olete nimekirja alla laadinud (**Seaded › Andmebaasid**): valitud sagedusalal töötatud on täidetud, teistel sagedusaladel töötatud ainult kontuuriga. Lehtedele jõuavad ainult töötatud rühmad, mitte nimekiri.

Sama ilma akendeta, käsurealt:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

Esimene käsk vajab ainult `--statistiche`, teine kahte logi; ülejäänu võib ära jätta.

## 15. Seaded, üks aken korraga

### Selle töökoha sagedusalad

Avaneb igas arvutis esimesel korral ise, mitte kunagi võistluse ajal, ja seda saab uuesti avada käsuga **Impostazioni › Bande di questa postazione…** (Seaded › Selle töökoha sagedusalad…) (ka menüüst **Aiuto** (Abi)). Märkige sagedusalad, mida saate siit kasutada: teised kaovad nuppudelt, spotihoiatustest ja tabelitest, kuid neid ei blokeerita.

- Kui transiiver läheb valimata sagedusalale, järgib programm seda, salvestab ja teatab sellest üks kord, nuppudega **Aggiungila** (Lisa see) või **Nascondi** (Peida).
- Juba logis olevad QSO-d on alati näha ja loevad.
- Kui sulgete akna vastamata, jäävad kõik sagedusalad alles.
- Et näha alati kõike, lülitage välja **Impostazioni › Nascondi le bande che questa postazione non usa** (Seaded › Peida sagedusalad, mida see töökoht ei kasuta).

### Juhendatud kontroll

Uue paigalduse korral avaneb see esimesel käivitamisel ise; uuendaja näeb selle asemel üks kord lühikest viisardit, kus on ainult **uued valikud**. Võistluse ajal see ei avane. Saate selle igal ajal uuesti avada käsuga **Aiuto › Verifica guidata delle impostazioni…** (Abi › Seadete juhendatud kontroll…) ja lühikese käsuga **Aiuto › Opzioni nuove di questa versione…** (Abi › Selle versiooni uued valikud…). Näha on ainult sammud, mida teie sagedusalad ja seadmed vajavad; **Mostra tutto** (Näita kõike) näitab kõiki 16:

| Samm | Mida kontrollib |
|---|---|
| Lingua (Keel) | menüüde ja akende keel |
| Stazione (Jaam) | kutsung ja lokaator |
| Bande di questa postazione (Selle töökoha sagedusalad) | sagedusalad, mida sellest arvutist kasutate, ja kas VHF moodul avaneb ise |
| Radio (Transiiver) | CAT-ühendus koos prooviga «leggi frequenza e modo» (loe sagedus ja režiim; ainult loeb) |
| Trasmissione (Saade) | PTT, CW ja RTTY, prooviga eetris |
| Audio (Heli) | transiiveri helikaart koos taseme mõõtmisega (ainult kuulamine) |
| Messaggi F1–F6 (Sõnumid F1–F6) | esimesed kuus sõnumit |
| Avvisi in gara (Hoiatused võistlusel) | lubamatu režiim või sagedusala, võistluse lõpp, juba töötatud hääled hallina |
| Contest VHF (VHF-võistlused) | lokaatorid, pooleli QSO-d, ruum CQ jaoks ja VHF-mooduli seadistusviisard |
| Cluster e rete (Klaster ja võrk) | klaster, veebitulemus ja muud teenused |
| Rotore e amplificatore (Rotaator ja võimendi) | ainult siis, kui juhite neid arvutist: iga rotaatori sagedusalad, lõppasend, keelatud sektorid ja 10° proov |
| Banche dati e ora (Andmebaasid ja kellaaeg) | cty.dat, MASTER.SCP ja arvuti kell |
| Copia di sicurezza (Varukoopia) | logi koopiate kaust |
| Aggiornamenti (Uuendused) | kas neid ise otsida ja paigaldada |
| Funzioni facoltative (Valikulised funktsioonid) | vaba sisestus, tühik, mis jätab raportid vahele, viimase 30 sekundi taasesitus, kaugete spottide peitmine: kõik vaikimisi väljas |
| Riepilogo (Kokkuvõte) | mis jääb veel kontrollida |

Iga sammu kõrval on ✓ (korras), **!** (kontrollida) või **–** (ei kasutata). **Avanti** (Edasi; ka Enter) ja **Indietro** (Tagasi) liiguvad; **Salta questo passo** (Jäta see samm vahele) läheb edasi ja kokkuvõte tuletab seda meelde; **Finisci dopo** (Lõpeta hiljem; või Esc) sulgeb ja järgmisel käivitamisel jätkatakse sealt; **Non mostrarla più** (Ära enam näita) lülitab selle välja. Valikud on samad mis selle peatüki akendes: viisard avab samu aknaid. Esimesel käivitamisel näitamise saab välja lülitada ka valikuga **Impostazioni › Verifica guidata al primo avvio** (Seaded › Seadete juhendatud kontroll esimesel käivitamisel). Lühikeses viisardis jätab **Finisci dopo** (Lõpeta hiljem) sammu meelde, kuid ise see uuesti ei avane: leiate selle menüüst **Aiuto** (Abi). See lülitatakse välja valikuga **Impostazioni › Opzioni nuove dopo un aggiornamento** (Seaded › Uued valikud pärast uuendamist).

> ⚠ Tähelepanu: Sammul **Trasmissione** (Saade) saadab nupp TUNE päriselt, valitud sekundite jooksul. Ühendage enne koormusekvivalent või seadke võimsus miinimumile oma antenni sagedusala vabal sagedusel. See käivitub ainult klõpsuga või tühikuklahviga, mitte kunagi Enteriga; Esc peatab selle. Sammul **Rotore e amplificatore** (Rotaator ja võimendi) liigutab nupp **Prova: gira di 10°** (Proov: pööra 10°) antenni päriselt, ainult klõpsuga; **STOP** peatab selle.

### Stazione (Jaam)

| Väli | Mida teeb |
|---|---|
| Nominativo (Kutsung) | teie kutsung |
| Locatore (6 caratteri) (Lokaator, 6 märki) | kauguste, asimuudi ja VHF-võistluste jaoks |
| Zona CQ, Zona ITU (CQ-tsoon, ITU-tsoon) | tuletatakse kutsungist (cty.dat) iga muutmise järel; muutke neid ainult siis, kui töötate teisest tsoonist |
| Sezione / stato (ARRL, RAC…) (Sektsioon / osariik) | USA ja Kanada jaoks osariik või sektsioon; kõigile teistele «DX», mis täidetakse ise |
| Provincia (Provints) | Itaalia provintsi lühend (nt NA): ARI DX, 40/80, Itaalia võistlused |
| Codice ASC Sezione ARI (ARI sektsiooni ASC-kood) | nt C08: läheb LOCATION-väljale ARI Sezioni ja 40/80 puhul; tühi = mitteliige (NM) |
| Club e numero socio (Klubi ja liikmenumber) | klubivõistluste jaoks (nt INORC 123, MF 456); tühi = järjekorranumber |
| Riferimento IOTA (IOTA viide) | ainult siis, kui saadate saarelt (nt EU-031) |
| Potenza (W) (Võimsus) | |
| Antenna (Antenn) | |

OK-ga avatakse võistlus uuesti ja punktid arvutatakse ümber.

### Radio, keyer e audio (Transiiver, manipulaator ja heli)

**Radio (CAT con Hamlib)** (Transiiver, CAT Hamlibiga)

| Väli | Vaikimisi | Mida teeb |
|---|---|---|
| Collegamento (Ühendus) | nessuna radio (transiiverit pole) | 10. peatükk |
| Radio (Transiiver) | | mudel Hamlibi loendist |
| Porta COM del CAT (CAT-i COM-port) | | ainult COM/USB-pordi jaoks |
| Indirizzo IP della radio (Transiiveri IP-aadress) | | ainult LAN-võrgu jaoks |
| Porta di rete (Võrguport) | 0 | 0 = standardne (Icom 50001, Kenwood 60000) |
| Utente della radio (Transiiveri kasutaja) | | Icom: kasutaja transiiveri menüüst Võrk; Kenwood: administraator või KNS-kasutaja |
| Password della radio (Transiiveri parool) | | |
| Audio dalla rete (Heli võrgust) | väljas | heli vastuvõtt ja saatmine üle LAN-i |
| Account Kenwood (Kenwoodi konto) | administraator | märkimata = registreeritud KNS-kasutaja (TS-990S-il on ainult üks konto) |
| Velocità (Kiirus) | 19200 | CAT-pordi baudikiirus |
| Porta condivisa (ponte interno) (Jagatud port, sisemine sild) | sees | vajalik, kui CAT, PTT ja manipuleerimine on samas pordis |
| Indirizzo rigctld (rigctld aadress) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Hamlibi kaust) | tühi | tühi = libhamlib programmi kaustas ja standardsetes asukohtades |
| DATA significa (DATA tähendab) | võistluse järgi | mida tähendab transiiveri DATA-režiim: võistluse järgi, RTTY või SSB (10. peatükk) |
| Se il CAT cade (Kui CAT katkeb) | sees | sagedus punaselt, sagedusala kinnitamine esimese QSO juures ja QSO-d ülevaatamiseks märgitud (10. peatükk) |

**Tasto Invio** (Enter-klahv) (5. peatükk)

| Märkeruut | Vaikimisi | Mida teeb |
|---|---|---|
| Con Invio (Enteriga) | ESM | ESM nagu N1MM-is või CT/QARTesti stiil |
| Scrittura libera (Vaba sisestus) | väljas | kogu QSO kutsungi väljal, mis tahes järjekorras (5. peatükk) |
| Con Spazio (Tühikuga) | väljas | tühik jätab juba kirjutatud raportid (59, 599) vahele; Tab läbib alati kõik väljad |
| Run/S&P automatico (Automaatne Run/S&P) | sees | F1 lülitab RUN-i, VFO CQ-lt ära keeramisel minnakse S&P-le; ainult HF-is |
| Cambio di stazione in S&P (Jaama vahetus S&P-s) | sees | VFO keeramisel eemaldatakse veel kutsumata jaama kutsung väljalt; ainult HF-is, üle 300 Hz CW-s ja RTTY-s ning üle 1 kHz kõnes |
| Paese sconosciuto (Tundmatu riik) | sees | hoiatab, kui cty.dat kutsungit ei tunne |
| Con e senza /P (/P-ga ja ilma) | sees | hoiatab, kui jaam on juba logis koos /P, /QRP, /M või /A-ga või ilma |
| Manca un pezzo (Mõni osa puudub) | sees | ESM-iga RUN-is, lokaatoriga võistlustel, küsib Enter ainult seda, mis puudub: LOC? või NR? |
| Doppi in RUN (Kordused RUN-is) | sees | ESM-iga töötab Enter ka kordusi; kui väljas, saadab klahvi, millel on «QSO B4» (vaikimisi F7) |
| Modo o banda non ammessi (Lubamatu režiim või sagedusala) | sees | hoiatus väljade all kasutatava sagedusala järgi; QSO salvestatakse ikkagi |
| Fine della gara (Võistluse lõpp) | sees | loendus viimase 15 minuti jooksul; hiljem peetud QSO-d annavad 0 |
| QSO a metà in VHF (Pooleli QSO-d VHF-il) | sees | alates 50 MHz paneb Alt+A need loendisse «Da finire» (Pooleli) |
| Operatori in gruppo (Operaatorid rühmas) | sees | IAC-is rida «Operatore» (Operaator) väljade all ja uuesti töötatavad jaamad (12. peatükk) |
| Locatore mai sentito (Lokaator, mida pole kuuldud) | sees | märgib QSO-d, mille lokaator on pakutud ja kinnitamata |
| Locatore e paese (Lokaator ja riik) | sees | hoiatab, kui selles ruudus pole selle riigi jaamu teada; mitte Kuu kaudu peetavatel võistlustel |
| Nominativi in attesa in CW (Ootel kutsungid CW-s) | väljas | RUN-is, kui kutsung on ootel, lõpetab Enter QSO ja kutsub järgmist ühe sõnumiga |
| QSO incompleto (Puudulik QSO) | hoiatab, et QSO ei kehti | Ctrl+Enteriga: küsib või salvestab ja kasutab numbri ära |

**Trasmissione** (Saatmine)

| Väli | Vaikimisi | Mida teeb |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (PTT → CW viide) | 50 | 0–1000; sagedusala kaupa muudetakse Sagedusalade tabelis |
| Ritardo PTT → RTTY (ms) (PTT → RTTY viide) | 150 | 0–2000 |
| Coda del PTT (ms) (PTT saba) | 30 | 0–2000; sagedusala kaupa muudetakse Sagedusalade tabelis |
| Trasmissione letta dalla radio (Transiiverist loetud saade) | sees | küsib transiiverilt, kas see saadab, ka mikrofoni PTT või pedaaliga; lülitage see välja, kui transiiver näib kogu aeg saatvat |
| IC-9700: MAIN e SUB (IC-9700: MAIN ja SUB) | sees | logi, numbrid ja rotaator jäävad MAIN-ile (10. peatükk); kui väljas, järgivad need transiiveril valitud vastuvõtjat |
| Tempo massimo di trasmissione (s) (Saate maksimaalne aeg) | 120 | 0–3600; peatab programmi sõnumid ja PTT, mis on eetrisse jäänud. 0 = piirangut pole, alla 15 tähendab 15 (10. peatükk) |
| Porta PTT (DTR/RTS) (PTT-port) | tühi | 10. peatükk |
| Manipolazione CW (CW manipuleerimine) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (CW / Winkeyeri port) | tühi | tühi = PTT port, kui PTT on teise pordi DTR/RTS-il (kahe liiniga liides: DTR = CW, RTS = PTT), muidu CAT-port |
| Velocità CW (WPM) (CW kiirus) | 28 | 10–60; hiljem muudetakse PgUp/PgDn-ga |
| Peso del CW (CW kaal) | 50 | 25–75 |
| Audio e PTT via TCI (Heli ja PTT üle TCI) | väljas | SunSDR / ExpertSDR: häälsõnumid, AFSK ja TUNE RTTY-s üle TCI, koos PTT-ga |
| Indirizzo TCI (host:porta) (TCI-aadress, host:port) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE, sekundid) | 5 | 1–60 |
| Numeri tagliati in CW (Lühendatud numbrid CW-s) | solo 5NN | «solo 5NN» (ainult 5NN), «5NN, 0 → T», «5NN, 0 → T, 9 → N» saadetavas järjekorranumbris (nt 001 → TT1) |
| Trasmissione RTTY (RTTY saatmine) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (FSK-port) | tühi | 8. peatükk |
| Tono mark (Hz) (Mark-toon) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter**: Beacon (Majakas; vaikimisi sees), nupp **Tabella per banda…** (Sagedusalade tabel…; iga sagedusala transverter, võimendi, PTT ajad ja eelvõimendi), SDR transiiveri vahesagedusel ja SDR-i transverter: 10. peatükk.

**Filtri della radio** (Transiiveri filtrid)

| Väli | Vaikimisi | Mida teeb |
|---|---|---|
| Filtro per ogni modo (Filter igale režiimile) | sees | iga režiimivahetusega võtab transiiver selle režiimi filtri |
| CW, stretto / largo (Hz) (CW, kitsas / lai) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, kitsas / lai) | 250 / 500 | 200–3000, toonide ümber |
| SSB, stretto / largo (Hz) (SSB, kitsas / lai) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (CW vastuvõtt)

| Väli | Vaikimisi | Mida teeb |
|---|---|---|
| Decodificatore CW (CW-dekooder) | sees | CW-tekst helisisendist |
| DeepCW | sees, kus olemas | hall, kui mudelit või ONNX Runtime'i pole (Windows 7 pakett) |
| Numeri abbreviati (Lühendatud numbrid) | sees | vastuvõetud järjekorranumbris N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (Transiiveri CW-filter) | 500 | laius, mida kasutatakse, kui transiiver oma laiust ei teata: dekooder otsib seal ja koskvaade näitab seda |
| Pitch CW (Hz) | 600 | transiiveris seatud vastuvõtu CW-toon |
| Nominativo dal decodificatore (Kutsung dekoodrist) | sees | S&P-s läheb tuvastatud kutsung ise tühjale väljale; RUN-is ainult pakutakse |
| Decodifica guidata da MASTER.SCP e call history (MASTER.SCP ja call history juhitud dekodeerimine) | sees | dekoodri ja skimmerite kutsungid (CW ja RTTY) võrreldakse MASTER.SCP, call history, logi ja band mapiga; ebakindlad «?»-ga, vastuvõetud teksti ei kirjutata kunagi ümber |
| Skimmer audio (banda passante del ricevitore) (Heli-skimmer (vastuvõtja pääsuriba)) | sees | dekodeerib korraga kõik CW-signaalid transiiveri filtri sees ja paneb need band mapi (SKM) |
| Canali dello skimmer audio (Heli-skimmeri kanalid) | 8 | korraga dekodeeritavad signaalid (1–16) |
| SNR minimo dello skimmer audio (dB) (Heli-skimmeri minimaalne SNR (dB)) | 10 | 4–30; madalam = rohkem nõrku signaale, kuid rohkem vigu |

**Audio** (Heli): **Ingresso (dalla radio)** (Sisend, transiiverist) ja **Uscita (verso la radio)** (Väljund, transiiverisse), vaikimisi süsteemi vaikimisi helikaardid. Seejärel **riduzione del rumore in SSB** (SSB mürasummutus) (RNNoise, vaikimisi väljas), **Uscita per l'ascolto** (Kuulamise väljund) (**arvuti** kõrvaklapid või kõlarid: puhastatud heli on kuulda ainult seal, mitte raadiost; taasesituse jaoks tuleb see valida), **Miscela** (Segu) (70 %) ja **Riserva audio** (Helivaru) (30 ms), **Riascolto degli ultimi 30 secondi** (Viimase 30 sekundi taasesitus) (vaikimisi väljas) ja **Registratore dei QSO** (QSO salvesti): 9. peatükk.

**Schermo** (Ekraan): **Disegno software** (Tarkvaraline joonistamine), kui vanade videodraiveritega on aken must, vilgub või hangub; rakendub järgmisel käivitamisel.

**Amplificatore** (Võimendi): Modello (Mudel), Porta COM dell'ampli (Võimendi COM-port), Velocità (Kiirus; 0 = mudeli standard), Indirizzo IP (IP-aadress; võrguvõimendi; tühi = COM-port), Porta di rete (Võrguport; 0 = standardne), Banda automatica (Automaatne sagedusala; vaikimisi sees), Pannello SPE Expert (SPE Experti paneel; vaikimisi sees).

**SO2R (dispositivo OTRSP)** (SO2R (OTRSP-seade)): Dispositivo (Seade; vaikimisi puudub), Porta COM del dispositivo (Seadme COM-port), Velocità (Kiirus; 9600), Cuffie (Kõrvaklapid; vaikimisi ainult fookusega transiiver), Banda al dispositivo (Sagedusala seadmele; väljas) ja nupp **Prova manuale…** (Käsitsi proov…). Üksikasjad peatükis 10, «SO2R: OTRSP-seade».

**Antennirotaatorid**: eraldi aken (**Seaded › Antennirotaatorid…**) vahekaardiga Valikud (automaatne pööramine, hoiatus «kiirest väljas», keelatud sektorid punaselt) ja nelja vahekaardiga Rotaator (10. peatükk).

### Rete (Võrk)

| Jaotis | Väljad |
|---|---|
| Cluster / RBN / skimmer | Cluster (loend või oma aadress), Indirizzo tuo n. 1 e n. 2 (Teie aadress nr 1 ja nr 2), Connetti all'avvio (Ühenda käivitamisel) |
| Band map | järjestus, vabad alad koos värvi ja kaugustega; Tieni gli spot scritti da persone (Hoia inimeste kirjutatud spotte; 30 minutit) ja Tieni gli spot automatici (Hoia automaatseid spotte; 30 minutit), 5 kuni 240; CQ kaugus alates 50 MHz, nõrgast häälest (3000 Hz) ja väga tugevast häälest (10000 Hz); Frequenza di chiamata (Kutsesagedus; hoiatus, sees); Distanza per «Nascondi oltre… km» (Kaugus valiku «Peida kaugemad kui… km» jaoks; 800) (11. peatükk) |
| Altri programmi (Muud programmid) | Messaggi UDP come N1MM, Destinazione e RadioInfo subito oltre (Hz) (UDP-sõnumid nagu N1MM, Sihtkoht ja RadioInfo kohe üle (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (Teisest arvutist; väljas), Porta UDP (UDP-port), Indirizzo multicast (Multicast-aadress) |
| Punteggio online (Veebitulemus) | Questo contest (See võistlus), Tutti i contest (Kõik võistlused), Ogni (minuti) (Iga, minutid), contestonlinescore.com koos Nominativo ja Password COSB (COSB kutsung ja parool), contestscope.com, contest.run koos Utente (Kasutaja) ja Password, Altri server (Muud serverid) koos Utente ja Password, Ultimo invio (Viimane saatmine) ja Invia ora (Saada kohe) |
| Aggiornamento automatico (Automaatne uuendamine) | Cerca da solo le versioni nuove (Otsi uusi versioone ise); Versione nuova (Uus versioon: laadi alla ja paigalda, kui programmi sulgen); Questa installazione (See paigaldus): tüüp, viimane kontroll ja võimalik käsitsi antav käsk (2. peatükk) |
| Backup (Varukoopia) | Cartella di copia (Koopiakaust); Senza cartella (Ilma kaustata: paku seda, kui avan uue võistluse); Log di una versione più nuova (Uuema versiooni logi; hoiatus, sees) |
| Club Log | Invia i QSO (Saada QSO-d), Anche nei contest (Ka võistlustel), E-mail, Password (Parool), Nominativo del log (Logi kutsung), Chiave API (API-võti) |
| QRZ.com | Cerca i nominativi (Otsi kutsungeid), Utente (Kasutaja), Password (Parool), Invia i QSO al logbook (Saada QSO-d logbooki), Anche nei contest (Ka võistlustel), Chiave API del logbook (Logbooki API-võti) |
| QLog | Invia i QSO a QLog (Saada QSO-d QLogi), Metodo (Meetod: Database või UDP), File qlog.db e Sfoglia (Fail qlog.db ja Sirvi), Copia di sicurezza (Varukoopia), Schemi più recenti (Uuemad skeemid), Indirizzo UDP di QLog (QLogi UDP-aadress), Prova (Proovi) |
| Multi-operatore (Mitu operaatorit) | Collega più postazioni (Ühenda mitu töökohta), Questa postazione (See töökoht), Nome (Nimi), Indirizzo della principale (Peamise töökoha aadress), Porta TCP (TCP-port), Parola segreta (Salasõna), PC di fiducia (Usaldatud arvutid), Regole di trasmissione (Saatmisreeglid), Trasmettitore (Saatja); Rete caduta (Võrk katkes; riba üleval, sees); TX VIETATO (TX KEELATUD; punane kast logi kohal, sees); CQ automatico e QSO degli altri (Automaatne CQ ja teiste QSO-d; sees) |

Tähendus on selgitatud peatükkides 11, 12 ja 13.

### Macro e messaggi vocali (Makrod ja häälsõnumid)

Jaotised **Macro CW** (CW-makrod) ja **Macro RTTY** (RTTY-makrod; kummaski 12 rida; RTTY jaotises ka **A capo automatico**, Automaatne reavahetus) ning **Fonia (SSB)** (Kõne), igaüks ka **in S&P** (S&P-s; valikuline: tühi = sama sõnum mis RUN-is): peatükid 6 ja 9. Paremklõpsuga F-nupul muudetakse ainult üht sõnumit.

### Menüüd lühidalt

| Menüü | Valikud |
|---|---|
| File (Fail) | Uus võistlus, Ava logi, Jaama logi, Ava logide kaust; **Esporta** (Ekspordi: Cabrillo, ADIF, EDI, CSV, QSL-sildid, tulemuse kokkuvõte); **Importa** (Impordi: Cabrillo, ADIF või EDI logi, N1MM-i kirjeldus, N1MM-i makrod); Saada QSO-d LoTW-sse ja QRZ-i; Kopeeri see võistlus jaama logisse; Saada kogu logi Club Logi; Saada kogu logi QLogi; Valmista EDI-logid saatmiseks ette; Valmista Cabrillo saatmiseks ette; Milline kategooria?; Reeglite kontroll; Välju (Alt+E); Statistika ja logide kontroll |
| Modifica (Muuda) | Võta logi viimane muudatus tagasi (Ctrl+Shift+Z); Muuda valitud või viimast QSO-d (Ctrl+Shift+S); Kustuta valitud QSO (Del); Ära arvesta valitud QSO-d / arvesta uuesti (X-QSO); Küsi enne kustutamist jah/ei; Pane kirjutatud kutsung ootele (Alt+A); Märkus jooksva QSO kohta (Alt+N); Muuda vastuvõetud raportit (Alt+V); Muuda saadetud raportit (Alt+Shift+V) |
| Visualizza (Vaade) | Kordajad sagedusala ja režiimi kaupa (Ctrl+M); Tegevustunnid ja pausid (Ctrl+O); Rate'i kulg (Ctrl+R); Võrgus olevad töökohad ja sõnumid (Alt+J); Kirjuta töökohtadele sõnum (Alt+G); Tulemus (Alt+S); Band map näita/peida (Ctrl+A); Panadapter (SDRplay / IC-7610); Logi üleval ja spekter all; Ava VHF moodul; SSB mürasummutus (Ctrl+Shift+N); Transiiveri filter kitsas / lai (Ctrl+Shift+F); Kaart UKV-võistlustel jah/ei; Logi read (kõik, viimased 5, 10, 15, 20); Paneelide paigutus; Fondid ja suurus; **Tema** (Teema: NBMODES-i kuus teemat pluss Arancione, Verde ja Rosso); Sagedusalade avanemised (spottide põhjal); Kus mind kuuldakse (RBN) |
| Impostazioni (Seaded) | Jaam; Selle võistluse andmed ja kategooria; Operaatorid, igaüks oma kutsungiga; Seadete juhendatud kontroll esimesel käivitamisel jah/ei; Uued valikud pärast uuendamist jah/ei; Selle töökoha sagedusalad; Peida sagedusalad, mida see töökoht ei kasuta jah/ei; VHF moodul avaneb VHF-võistlustel ise jah/ei; Transiiver, manipulaator ja heli; Antennirotaatorid; Võrk; Makrod ja häälsõnumid (nupuga kausta `voce` jaoks); **Banche dati** (Andmebaasid: laadi alla cty.dat ja MASTER.SCP, ava kaust `dati`, IOTA nimekiri: allalaadimisleht ja kaust, laadi andmebaasid uuesti) |
| Aiuto (Abi) | Kasutusjuhend (Shift+F1; otsing tekstist Ctrl+F, järgmine vaste F3), PDF-juhend, Kiirklahvid (Alt+H); Seadete juhendatud kontroll; Selle versiooni uued valikud; Selle töökoha sagedusalad; Muudetud reeglid, Kontrolli reegleid kohe; Programmi uuendused (Kontrolli kohe, Paigalda kohe, Naase eelmisele versioonile, automaatne kontroll, paigaldus sulgemisel, testversioonid); diagnostikafail; Teave ja tänuavaldused; Üksikasjalik logifail |

## 16. Kiirklahvid

| Klahv | Mida teeb |
|---|---|
| Enter | ESM või CT-stiilis salvestamine (5. peatükk); pärast logil klõpsamist naaseb kutsungi väljale |
| Ctrl+Enter | salvestab ka siis, kui väli kontrolli ei läbi; puuduliku kontrollnumbri korral küsib (5. peatükk) |
| Tühik, Tab | järgmine väli, raportid kaasa arvatud; vaba sisestuse korral eraldab tühik kutsungi väljal osad |
| Shift+Tab | eelmine väli |
| Alt+V / Alt+Shift+V | viib vastuvõetud / saadetud raportile, teine number juba valitud |
| Ins | tema kutsung + kontrollnumber (kõnes F5 + F2); tühja välja korral kordab viimase QSO kontrollnumbrit |
| + (ka numbriklahvistikul) | CT-stiil: F3 (TU) ja salvesta |
| F1–F12 | CW/RTTY makrod või häälsõnumid |
| Esc | peatab saatmise (ka TUNE ja häälsõnumite järjekorra), ükskõik kus fookus on |
| Ctrl+F1 / Ctrl+F2 | järgmine / eelmine režiim võistluse omade seast (nagu QARTest) |
| Alt+F1 / Alt+F2 | järgmine / eelmine sagedusala võistluse ja selle töökoha omade seast |
| Alt+F9 / Alt+F10 | CW kiirus −2 / +2 WPM |
| Ctrl+T | tune (ainult CW-s) |
| Ctrl+Home / Ctrl+End | logi esimene / viimane QSO |
| Alt+E | väljub programmist; võistluse ajal, saate ajal või poolelioleva QSO korral küsib enne (**Chiudi** (Sulge) C, **Resta** (Jää) R) |
| Ctrl+A | näitab või peidab bandmapi / klastri |
| Ctrl+O | tegevustunnid ja pausid (peatükk 5) |
| Ctrl+B / Ctrl+Shift+B | pöörab sagedusala rotaatorid jaama poole / peatab kõik rotaatorid |
| Ctrl+Shift+F | transiiveri filter kitsas / lai CW-s, RTTY-s ja SSB-s (10. peatükk) |
| Ctrl+Shift+N | SSB mürasummutus (RNNoise) sisse / välja; kuulda ainult arvutiga ühendatud kõrvaklappidest (9. peatükk) |
| Alt+F3 | spot klastrisse väljal oleva kutsungi kohta; tühja välja korral viimase QSO kohta selle sagedusega, kui see on vähem kui 10 minutit vana |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: oma kutsung praegusel sagedusel (küsib kinnitust seal, kus see on programmi teada keelatud; teistel võistlustel kontrollige ise) |
| Alt+T | käsk klastrile |
| Alt+N | märkus käimasoleva QSO kohta (jääb logisse) |
| Ctrl+Shift+S | muudab valitud või viimast QSO-d (saadetud järjekorranumber) |
| Alt+R / Alt+S / Alt+Z / Alt+M | toob nähtavale paneeli Punti (Punktid) (rate, kokkuvõte, tsoonid, kordajad) |
| Ctrl+R | aken «Andamento del rate» (Rate'i kulg) (QSO-d tunnis, parimad 60/10 minutit, prognoos, eesmärk) |
| Ctrl+M | kordajate aken sagedusalade ja režiimide kaupa |
| Alt+W | tühjendab sisestusrea |
| Alt+U | RUN / S&P |
| Ctrl+Q | viib tagasi CQ sagedusele ja režiimile, RUN-is |
| Alt+A | RUN-is paneb kirjutatud kutsungi ootele ja vabastab välja; alates 50 MHz, kui olete sellele juba vastanud, paneb selle pooleli QSO-de hulka |
| Alt+D | IAC-is rühmas, kui **Copia dal log precedente** (Kopeeri eelmisest logist) on avatud: esimene uuesti töötatav jaam läheb väljadele (12. peatükk) |
| Alt+O / Alt+P / Alt+X | kui VHF-mooduli hoiatus on ekraanil, esimesel real: Mine, Vasta, Nihuta, Proovi uuesti või Kirjuta vestlusesse / oota 5 minutit (ainult sked) / sulge |
| Alt+Y / Alt+Shift+Y | mängib viimased 30 vastuvõetud sekundit uuesti ette / salvestab need faili (9. peatükk) |
| Alt+J, Alt+I | mitu operaatorit: võrgus olevad töökohad ja sõnumid, avab ja sulgeb (12. peatükk) |
| Alt+G | mitu operaatorit: kirjutab sõnumi kõigile töökohtadele või ainult ühele |
| Ctrl+Shift+Z | võtab logi viimase muudatuse tagasi |
| Ctrl+Z | QTC-seanss (WAE-võistlused): vastuvõtt, siis saatmine, siis suletud |
| Alt+Q | WAE QTC-aken: vastuvõtt või seeria saatmine väljastpoolt Euroopat |
| Shift+Alt+Q | küsib «QTC?» CW-s või RTTY-s |
| Ctrl+K, Alt+K | CW-s CW-klaviatuur; RTTY-s vaba teksti paneel |
| Ctrl+↑ / Ctrl+↓ | eelmine / järgmine spot, mis pole kordus, ebakindel ega filtritega peidetud (lülitub S&P-le; mitte saate ajal) |
| PgUp / PgDn | CW kiirus ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotaator jaama suunas |
| Alt+Shift+L | rotaator, pikk tee |
| Del (logis) | kustutab valitud QSO pärast kinnitust |
| Alt+H | kiirklahvide aken (ka **Aiuto › Tasti rapidi**, Abi › Kiirklahvid) |

**Comandi nel campo nominativo** (Käsud kutsungiväljal) (nagu QARTestis: kirjutatakse ja kinnitatakse Enteriga):

| Käsk | Toime |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | vahetab režiimi |
| BM | näitab või peidab bandmapi (= Ctrl+A) |
| RPT / NORPT | automaatne CQ sees / väljas: kui RPT on sees, RUN-režiimis käivitab F1 (või Enter tühja väljaga) CQ, mis kordub ise pärast 3 s pausi sõnumi lõpust; see peatub kohe, kui kirjutatakse kutsung, kui muudate sagedust, Esc-ga, teise makroga, S&P-le üleminekul, kui sõnum välja ei lähe või NORPT-ga |
| RPTn | nagu RPT n-sekundilise pausiga (nt RPT5), mis jääb seadeks |
| CWABBREV või CWA | lühendatud numbrid CW järjekorranumbris, iga käsk viib järgmisele sammule: ei midagi → 0 = T → 0 = T ja 9 = N |
| NOCWABBREV või NOCWA | CW järjekorranumber numbritega (599 jääb 5NN-ks) |
| LEADINGZERO või LZ / NOLEADINGZERO või NOLZ | CW järjekorranumber eesnullidega või ilma (001 / 1) |
| IMPORTCAB | impordib Cabrillo, ADIF või EDI logi |
| RUN / MULT | see arvuti on RUN (TX1) või MULT (TX2); ühe arvutiga kehtib järgmiste QSO-de kohta, kui kategoorias on kaks signaali |
| OPON | vahetab praeguse operaatori (läheb QSO-desse, ka WSJT-X-i omadesse); teise logi avamisel minnakse tagasi jaama omale. IAC-is valib rühma operaatori, kellega tuleb kaasa tema kutsung |
| CLEARLOG | kustutab logist kõik QSO-d ja QTC-d pärast seda, kui olete kinnituseks kirjutanud CANCELLA. Enne teeb logi kõrvale koopia (alles jäävad viimased 5): kui koopia ei õnnestu, ei kustuta midagi. Mitme operaatori korral ainult peamisest töökohast |
| SAVELOGX | logi koopia ketta X juurkausta (ainult Windows), nt SAVELOGE; kui see ei õnnestu, annab teada |
| arv | QSY: sagedus kHz-des (või ainult kHz praeguse sagedusala piires) |

| Hiir | Kus | Mida teeb |
|---|---|---|
| klõps / paremklõps | režiiminupp | järgmine režiim (HF-is ka RTTY) / kõik režiimid |
| paremklõps | F-nupp | avab selle klahvi makro kasutatavas seerias (RUN või S&P) |
| klõps | sagedusala ribal | QSY sellele sagedusalale |
| klõps / Ctrl+klõps | võimendi olek | OPER/STBY / häirete lähtestamine |
| paremklõps | võimendi olek (SPE Expert) | Experti paneel |
| topeltklõps | logi rida | muudab QSO-d |
| klõps / paremklõps | jaam «Da finire» (Pooleli) QSO-de hulgas | taastab sageduse, režiimi ja väljad / pöörab antenni või eemaldab jaama |
| klõps / paremklõps | «↺ 30 s» alumisel ribal | mängib viimased 30 sekundit uuesti ette / salvestab need faili |
| klõps | kutsung Check partial paneelil | kutsungi väljale |
| klõps | spot | QSY, spoti režiim, kutsung, S&P; teine klõps spotil «UP 2» lülitab sisse spliti |
| klõps | märk «CQ» band mapil | viib tagasi CQ-le, nagu Ctrl+Q |
| klõps / Shift+klõps / paremklõps | Testo ricevuto (Vastuvõetud tekst) | kutsung / kontrollnumber / tähed ↔ numbrid |
| Ctrl+klõps | kutsung paneelil Testo ricevuto (Vastuvõetud tekst) (CW ja RTTY) | ootele (5. peatükk) |
| paremklõps | vastuvõetud tekst CW-s või sõnadest eemal RTTY-s | menüü «Kustuta tekst» |
| paremklõps | bandmap | eemaldab hiire all oleva spoti, sagedusala spotid või kõik; «… è di…» (… on riigist…) |
| paremklõps | logi rida | muudab QSO-d |
| Ctrl+paremklõps | logi rida | selle QSO menüü: muuda, ära arvesta, kustuta, «… è di…» (… on riigist…), kuula uuesti; ja nähtavate ridade arv |
| paremklõps | logi tühi osa | nähtavate ridade arv; valitud QSO jaoks: muuda, ära arvesta, kustuta, «… è di…» (… on riigist…), kuula uuesti |
| klõps − ja + peal, hiireratas | CW kiirus TUNE'i kõrval | ±1 WPM |
| klõps, ratas | koskvaated | peatükid 7 ja 8 |

## 17. Juhendid: igakuine kontroll ja kaasatud võistlused

### Kaasatud võistlused

Kirjeldused on 435 JSON-faili kaustas `data/contests/`; täielik loend koos Cabrillo koodi, režiimide ja reeglite olekuga on failis `docs/CONTEST.md`. Iga kirjeldus põhineb ametlikul juhendil; «da verificare» (kontrollimisel; umbes viiskümmend) märgituid tuleb enne võistlust juhendiga võrrelda. Lubatud väärtuste loendid (provintsid, osariigid, sektsioonid, maakonnad…) on kaustas `data/lists/`; samasse kausta saab lisada N1MM-i `.sec` ja QARTesti `.mlt` faile.

### Igakuine kontroll

Kord kuus, kaks minutit pärast käivitamist ja segamata, laadib programm alla juhendite ametlikud lehed (301 võistlusel on aadress) ja võrdleb neid eelmise korraga. Esimene kontroll salvestab ainult lähteolukorra.

- **Aiuto › Controlla adesso i regolamenti** (Abi › Kontrolli juhendeid kohe): kontroll kohe (mõni minut).
- **Aiuto › Regolamenti cambiati…** (Abi › Muutunud juhendid…): viimase kontrolli kuupäev ja võistlused, mille leht on muutunud; klõps real avab ametliku lehe. Kontrollige juhend uuesti üle ja vajaduse korral ka punktid ja kordajad.

Kui on muutunud juhendeid, ütleb seda alumise riba teade.

## 18. Probleemid ja diagnostikafailid

### Vead

Ootamatu viga ei sulge programmi: saade peatub, ilmub hoiatus **Errore imprevisto** (Ootamatu viga) koos põhjusega ja töö jätkub.

Vead kirjutatakse faili `errori.log` profiili kaustas `diagnosi` (**Aiuto › Apri cartella della diagnosi**, Abi › Ava diagnostika kaust). Üle 2 MB muutub fail failiks `errori.log.1` ja avatakse uus.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Abi › Loo diagnostikafail, arendajale saatmiseks…) salvestab teie valitud kohta zip-faili, milles on:

- `sistema.txt`: versioon, süsteem, protsessorid, AVX2, heli, DeepRTTY, DeepCW, võistlus, QSO-d, andmebaasid, transiiver;
- `errori.log` (ja `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: seaded ilma paroolide, võtmete, e-posti aadresside, kasutajate ja aadressideta.

Midagi ei saadeta ise: zip-faili saadate teie, kui soovite.

### Üksikasjalik logifail

**Aiuto › Registro dettagliato › Acceso** (Abi › Üksikasjalik logifail › Sees) kirjutab faili `dettaglio.log` (kaust `diagnosi`), mida programm teeb, koos aegade ja vigadega. Vaikimisi on see väljas: lülita sisse, korda probleemi ja loo diagnostikafail. Samas menüüs valid teemad (raadio, heli, võrk, panadapter, võistlus) ja kustutad logifaili.

Teema **Kõik spotid ja band map** kirjutab üles iga klastri rea, eiratud spotid koos põhjusega, liigutatud jaamad, SSB? märgid ja klõpsud. Ridu on palju: kui neid pole vaja, lülitage see välja.

Ajad on UTC-s ja lähestikku olevad ühesugused read loetakse kokku. Alles jääb kuni 4 faili, igaüks 5 MB. Paroolid, võtmed ja e-posti aadressid eemaldatakse ning lokaator lühendatakse 6 märgini; kutsungid ja saadetud sõnumid jäävad alles.

Kui programm ei avane, käivita see võtmega `--verboso`: see salvestab kõik esimesest hetkest, ainult selleks korraks. VHF-moodul kirjutab faili `dettaglio-vhf.log`.

### Sagedased probleemid

| Probleem | Mida teha |
|---|---|
| «il PTT non è pronto» (PTT pole valmis) | PTT porti pole või transiiver ei vasta: kontrollige kaablit ja välja **PTT** jaotises Impostazioni › Radio (Seaded › Transiiver). Järgmise sõnumi ajal proovib programm uuesti |
| «Hamlib non trovata» (Hamlibi ei leitud) | Windows: Hamlib on paketis; Linux: paigaldage `libhamlib4`; macOS: Hamlib Homebrew'st; või kirjutage **Cartella di Hamlib** (Hamlibi kaust) |
| «La porta del CAT è aperta da Hamlib» (CAT-pordi on avanud Hamlib) | lülitage sisse **Porta condivisa (ponte interno)** (Jagatud port, sisemine sild), et kasutada DTR/RTS-i samas pordis |
| «CAT perso» (CAT katkes), sagedus punane | transiiver ei vasta: kontrollige kaablit, toidet ja porti. Logi jätkub; kinnitage sagedusala esimese QSO juures (10. peatükk) |
| «PTT non rilasciato: controlla la radio» (PTT pole vabastatud: kontrollige transiiverit) | vaadake, kas transiiver ikka veel saadab, ja lülitage see vajaduse korral välja; Esc proovib uuesti. Sageli on põhjuseks raadiosagedus USB-kaablis (10. peatükk) |
| jadaport ei avane Linuxis | lisage kasutaja gruppi `dialout` |
| RTTY FSK-s ei saada | kontrollige FSK-porti ja -liini või valige AFSK |
| «WSJT-X non collegato» (WSJT-X pole ühendatud) | porti 2237 kasutab teine programm: kasutage multicast-aadressi 224.0.0.1 |
| CW-dekooder pole saadaval | helisisend võib olla hõivatud: programm proovib 5 korda; kontrollige heli **Ingresso** (Sisend) |
| must aken, vilkumine, hangumine | **Disegno software** (Tarkvaraline joonistamine) aknas Radio, keyer e audio; või käivitage võtmega `--render=software` (või `--render=wgl` OpenGL-i jaoks) |
| arvuti on dekoodriga C aeglane | kergrežiim käivitub ise ilma AVX2-ta ja 1–2 protsessoriga arvutites; muutuja `YA_DEEPRTTY=low` sunnib selle peale, `full` lülitab välja |
| «Nessuna banca dati» (Andmebaasi pole) | kopeerige Master.dta, MASTER.SCP või call history kausta `dati` või laadige MASTER.SCP alla menüüst |
| «Cluster non collegato» (Klaster pole ühendatud) | valige sõlm ja lülitage sisse **Connetti all'avvio** (Ühenda käivitamisel); aknas Stazione on vaja kutsungit |

### Katsetused ilma transiiverita

Keskkonnamuutujad `YA_RTTY_WAV` ja `YA_CW_WAV`, mis sisaldavad WAV-faili teed, asendavad transiiveri heli reaalajas ja korduvalt: need on mõeldud RTTY- ja CW-dekoodrite katsetamiseks ilma transiiverita.

## 19. Litsents ja tänuavaldused

YA-CONTEST on vaba tarkvara: GNU General Public License v3.0 või uuem (fail `LICENSE`). Garantii puudub. Autor: IC8TEM.

| Osa | Tänuavaldused |
|---|---|
| RTTY mootor | OK2ZAW IonoTTY (GPL-3) |
| Dekooder C | e04 DeepRTTY, käitatud nagu IonoSpotteris |
| CW-dekooder ja koskvaade | IZ0JNY CWKey (GPL-3), kaasarendaja IC8TEM; värvipalett IC8TEM-i IP-TRX-CTRL-ist |
| DeepCW | e04 võrk (deepcw-engine, MIT), C#-i üle võtnud IZ0JNY, koos ONNX Runtime'iga (MIT, Microsoft) |
| CAT ja rotaatorid | Hamlib (LGPL-2.1) |
| Rotaatorid ja CALL3 | ideed ja draiverid IC8TEM-i YA-ROT-ist |
| Icom üle võrgu | üle võetud wfview'st (GPL-3), mis omakorda põhineb kappanhangil (HA2NON, ES1AKOS, W6EL) |
| Kenwoodi ja Yaesu skoop | Kenwoodi käsujuhendid; vormingud (ainult andmed) projektidest wfview ja N0RC n1mm-scope-bridge (GPL-3), MM5AGM Yaesu_ACC_Spectrum (GPL-3), open890 ja G4IVV ts890-n1mm-spectrum (MIT) |
| Kaugjaam IP-TRX-CTRL | protokoll, krüpteerimine, sidumine, koodek ja Icomi skoop võetud IC8TEM-i IP-TRX-CTRL-ist (AGPL-3.0, autor kasutas uuesti YA-CONTEST-is GPL-3.0 all) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), Xiph.Org-i ja teiste libopus'i põhjal |
| Italab | IC8TEM-i PC Controller 1K-st |
| Tänu | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Heli | miniaudio |
| SSB mürasummutus | RNNoise 0.1.1, autorid Jean-Marc Valin, Xiph.Org ja Mozilla (BSD-3-Clause, fail `RNNOISE-BSD.txt`) |
| Riigid | AD1C cty.dat (country-files.com) |
| CQ- ja ITU-tsoonid | HB9HIL/hamradio-zones-geojson (MIT) |
| Statistika kaart | Natural Earthi rannajooned ja piirid (avalik omand); kaardi stiil ja call area IC8TEM-i YA-PROP-ist (GPL-3), alad tuletatud Tim Makinsi EI8IC veebilehelt |
| Saatmine QLogi | andmebaasi ja UDP-sõnumite vorming tuletatud OK1MLG QLogi koodist (GPL-3) |
| Kasutajaliides | Avalonia (MIT); fondid Inter ja Roboto Mono (SIL Open Font License) |
| RTTY ideed | MMTTY (AFC, ATC, koskvaade), G3YYD 2Tone (raised cosine, ühe tooni mute, Repeat Match) |
| Häälsõnumid | nagu WavPTT |
| VHF moodul | ON4KST vestlus ja aircraft scatter NBMODES-IC8TEM-ist (GPL-3, IC8TEM); ON4KST protokolli vorming DO5AMF-i KST4Contestist (GPL-3); DL2ALF-i AirScouti UDP-vorming; sagedusalad vestluse nimest, idee ja näited DL2ALF-i ja DL8AAU wtKST-st (GPL-3); maastik Copernicus DEM (DLR, Airbus, EL/ESA) |
| Inspiratsioon | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Võistluste reeglid | korraldajate ametlikest juhenditest |

**Aiuto › Informazioni e crediti** (Abi › Teave ja tänuavaldused) näitab programmis versiooni ja tänuavaldusi.

## 20. VHF moodul: ON4KST vestlus ja aircraft scatter

VHF moodul on teine programm, **YA-CONTEST-VHF**, mõeldud teisele ekraanile VHF/UHF võistluste ajal. See paigaldatakse koos YA-CONTESTiga (Start-menüüs: «YA-CONTEST VHF»), kuid käivitub ainult siis, kui YA-CONTEST juba töötab: muidu ilmub hoiatus ja see sulgub. Korraga avaneb ainult üks: kui avate selle uuesti, ütleb hoiatus, et see on juba avatud. Nii jääb põhiprogramm kergeks. VHF-võistlustel, kus kasutatakse mõnda selle töökoha sagedusala, avaneb see ise, klaviatuuri üle võtmata, ja sulgub koos programmiga. Võistlustel, kus on ka HF-sagedusalasid, avaneb see ainult siis, kui transiiver läheb mõnele neist sagedusaladest alates 50 MHz. Kui sulgete selle ise, ei tule see tagasi enne, kui vahetate võistlust. Seda saab avada ka käsuga **Visualizza › Apri il modulo VHF** (Vaade › Ava VHF moodul); välja lülitatakse valikuga **Impostazioni › Modulo VHF da solo nei contest VHF** (Seaded › VHF moodul avaneb VHF-võistlustel ise).

> ℹ Märkus: Kahe programmi vaheline ühendus on kohalik (127.0.0.1, port 12071). See lülitatakse sisse kohas **Impostazioni › Rete… › Collegamento modulo VHF** (Seaded › Võrk… › VHF mooduli ühendus) (vaikimisi sees).

### Mida see YA-CONTESTilt võtab

- teie kutsungi ja lokaatori, võistluse ja selle sagedusalad;
- logi: kellega olete juba side pidanud ja millistel sagedusaladel;
- transiiveri sagedusala;
- kutsungi, mida väljale kirjutate: kui see on vestluses, saab sellest valitud jaam.

Moodulist saate valitud kutsungi saata YA-CONTESTile (**Metti nel campo** (Pane väljale) või topeltklõps kasutajal) ja pöörata rotaatori tema poole (**Gira il rotore** (Pööra rotaatorit)); skedidest ka sageduse ja režiimi (vt allpool **Sked**). Lokaator pannakse väljale pakutuna ja see tuleb kinnitada. Kui väljadel on täielik salvestamata QSO, annab esimene käsk hoiatuse ja teine täidetakse; saatmise ajal käsku ei täideta.

### VHF-mooduli seadistusviisard

**Procedura guidata** (Seadistusviisard), nupu **Impostazioni…** (Seaded…) kõrval, seadistab mooduli üks leht korraga: ühendus, vestlus, hoiatused, lennukid, antenn, kuulamisring, maastik ja tropo, panadapter, valikulised funktsioonid. See näitab ainult lehti, mida vajavad võistluse sagedusalad ja ühendatud seadmed; **Mostra tutto** (Näita kõike) näitab neid kõiki.

- **Avanti** (Edasi) kinnitab ja salvestab lehe; **Salta** (Jäta vahele) jätab selle nii, nagu oli.
- **Finisci dopo** (Lõpeta hiljem; või Esc) väljub ja jätab alles selle, mille olete kinnitanud; **Annulla** (Loobu) taastab kõik nii, nagu oli.
- **Prova la chat** (Proovi vestlust) ja **Prova le fonti** (Proovi allikaid) käivituvad ainult klõpsuga.
- Esimesel korral pakub seda üleval üks rida, mitte kunagi võistluse ajal: **Comincia** (Alusta) avab selle, **Togli questa riga** (Eemalda see rida) eemaldab rea jäädavalt.

### ON4KST vestlus

Vaja on kontot saidil on4kst.org (kutsung ja parool). Kirjutage need aknas **Procedura guidata** (Seadistusviisard) või mooduli **Impostazioni…** (Seaded…) alla; parool liigub krüpteerimata, seega kasutage parooli ainult vestluse jaoks. Tuba valitakse sagedusala järgi automaatselt (50/70 MHz, 144/432 MHz, mikrolained…) või käsitsi ja see on alati olekuribal kirjas. Kui muudate sagedusala ja vaja on teist tuba, ilmub **Passa a …** (Mine tuppa …): vahetatakse ainult siis, kui seda vajutate.

- Vasakul sõnumid: oranžid teile saadetud, kollased valitud jaama omad, hallid teie omad.
- Paremal kasutajad lokaatori, IARU kauguse (km), asimuudi, järgmise aircraft scatter akna (✈) ja juba töötatud sagedusaladega. **Roheliselt** need, kellega praegusel sagedusalal tuleb veel side pidada, **hallilt** need, kellega on juba side peetud; kaldkirjas eemalolijad. **Nascondi già collegati** (Peida juba töötatud) eemaldab need loendist. Paljud kirjutavad sagedusalad nimesse («Ronny 2m-9cm», «23/13/6/3», «SWL»): moodul näitab neid märgi «+» järel ja **helesinisena** neid, kes teatavad ainult teisi alasid. Loendi kohal valite järjestuse (kutsung, asimuut, kaugus), suurima kauguse km-tes, **Nascondi assenti** (Peida eemalolijad) ja **Solo questa banda** (Ainult see ala); kes alasid ei teata, jääb alati loendisse.
- **Enter** saadab sõnumi; kui **Diretto a …** (Otse jaamale …) on sees, saab sellest «/cq KUTSUNG …» ainult kõrvale kirjutatud jaamale. Seda kutsungit muudate ise, valides jaama; kirjutamise ajal see ise ei muutu, isegi kui panete YA-CONTESTis väljale teise kutsungi.
- **Valmissõnumite nupud** (Sked kohe, Kutsun teid, Oodake, Aitäh…) kirjutavad teksti reale: loete selle üle ja saadate ise. Neid muudetakse aknas **Impostazioni…** (Seaded…), üks rea kohta, «scritta | testo» (kiri | tekst), kõige rohkem 12; tekstis kehtivad `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` ja `{TIME+10}`. Tühi loend = nuppe pole.
- Võistluse ajal, kui sõnumis on QSO andmed (raport koos numbri või lokaatoriga), ütleb seda hoiatus, sest paljud juhendid keelavad neid vestluses edastada; saatmiseks on vaja teist Enterit.
- Kui loete vanu sõnumeid, loend ei liigu: **↓ N nuovi** (↓ N uut) viib lõppu.
- Kui keegi teile kirjutab või vestlus katkeb, ilmub kollane riba ka YA-CONTESTis: **Rispondi** (Vasta; Alt+O) valmistab vastuse ette. Kui kastis on juba sõnum teisele jaamale, jääb see sinna ja moodul teatab sellest: saatke või kustutage see, siis vastake.

> ⚠ Tähelepanu: Moodul ei kirjuta kunagi ise vestlusesse: iga sõnum tuleb teilt.

### Sked

Kasutajate all on paneel **Sked**. Moodul loeb sõnumeid teie ja teise jaama vahel (otse või avalikke teie kutsungiga) ja tunneb ära sageduse ja kellaajaga skedi ettepanekud, näiteks «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». See mõistab skedi sõnu (ettepanekud, kinnitused, «aitäh QSO eest», loobumised, «5 minuti pärast», «kohe») inglise, itaalia, saksa (ka Šveitsi, Austria ja Luksemburgi), prantsuse (ka Belgia), hollandi/flaami, taani, rootsi, norra, islandi, soome, eesti, läti, leedu, poola, tšehhi, slovaki, sloveeni, horvaadi, serbia, bosnia, montenegro, makedoonia, bulgaaria, vene, ukraina, valgevene, rumeenia, ungari, albaania, kreeka, türgi, hispaania, katalaani, galeegi, baski, portugali, malta, iiri, kõmri, gruusia ja armeenia keeles (ka ladina tähtedega ja ilma diakriitikuta kirjutatuna). Iga skedi kohta: UTC aeg, kutsung, lokaator (sõnumist või kasutajate loendist), sagedus, sagedusala, režiim ja olek.

| Olek | Millal |
|---|---|
| proposto (pakutud) | üks kahest jaamast on pakkunud sageduse ja aja |
| confermato (kinnitatud) | saabus «ok», «cfm», «rr», «va bene»… (ka samas sõnumis kui ettepanek) |
| fatto (tehtud) | QSO selle jaamaga sellel sagedusalal on YA-CONTESTi logis või vestlusse saabus «tnx qso» |
| scaduto (aegunud) | kokkulepitud ajast on möödunud 15 minutit ilma QSO-ta |
| annullato (katkestatud) | üks kahest on vestluses loobunud |

- Kolm minutit varem (muudetakse aknas **Impostazioni…** (Seaded…)) ja õigel ajal ilmub kollane riba, siin ja YA-CONTESTis, ning jääb alles, kuni vastate: **Vai** (Mine; Alt+O), **Aspetta** (Oota) 2, 5 (Alt+P) või 10 minutit või ✕ (Alt+X). Skedi rida muutub **oranžiks** ja õigel ajal kaheks minutiks **lillaks**. Valikuga **Suono** (Heli) kõlab ka süsteemi hoiatusheli.
- Hoiatatakse kinnitatud skedidest ja teiste ettepanekutest, mitte teie vastuseta kutsetest: need jäävad kollaseks ja eemaldatakse 5 minutit pärast aega.
- Hoiatus ilmub ka siis, kui kahe skedi vahe on alla 5 minuti või kui 5 minuti pärast QSO-d pole: **Sposta …** (Nihuta …) ja **Riprova…** (Proovi uuesti…) valmistavad sõnumi ette, saadate selle ise.
- **Vai** (Mine) (või topeltklõps real või Enter): YA-CONTEST läheb skedi sagedusele (tegelikule: transverteri eest hoolitseb programm), seab režiimi, paneb kutsungi ja lokaatori väljale ning, kui **Gira il rotore** (Pööra rotaatorit) on sees ja rotaator seadistatud, pöörab antenni jaama poole. **Shift+klõps** nupul Vai (või parema nupu menüü valik) pöörab pikka teed pidi. Saatmise ajal ei tee **Vai** (Mine) midagi ja hoiatus jääb alles.
- **Nuovo…** (Uus…), **Modifica…** (Muuda…) ja **Elimina** (Kustuta) (või klahv Del) on mõeldud häälega, telefoni teel või teises vestluses kokku lepitud skedidele. Parema nupuga saab ka olekut muuta.
- Skedid salvestatakse seansi kaupa profiili kausta `sked`: sama logi uuesti avades leiate loendi taas.

> ℹ Märkus: Tuvastamine on ettevaatlik: sõnum, milles ei ole võistluse sagedusalade sisest sagedust või aega või skedi sõna (sked, QRV, pse, try, ok…), ei loo midagi. Kui sked puudub, lisage see nupuga **Nuovo…** (Uus…).

### Aircraft scatter

Kui jaam on valitud, otsib moodul lennukeid, mis järgmise 15 minuti jooksul mõlema raadiohorisondi kohal tee lähedalt mööduvad (25 km koridor). Igaühe kohta näitab see algust, kestust, lendu, lennutasandit, kaugust teest ja kõrgusnurka teie ja DX-i poolt vaadatuna. Lillad on praegu avatud aknad, punased need, mis avanevad 3 minuti jooksul. **Testo AS in chat** (AS-tekst vestlusesse) valmistab ette sõnumi 2 kuni 15 minuti pärast toimuva kõige tugevama peegelduse ajaga, mida üle lugeda ja saata; rida **Da proporre** (Pakkuda) ütleb, milline lennuk ja mis kell.

**Peegelduse hoiatus.** Üks minut enne kõige tugevamat peegeldust valitud jaama suunas ilmub hoiatus, ilma helita: **Scrivi in chat…** (Kirjuta vestlusesse…; Alt+O) valmistab sõnumi ette. Antenn ja transiiver ei liigu. Lülitatakse välja aknas **Impostazioni…** (Seaded…), jaotis **Avvisi** (Hoiatused).

**Zona forte** ütleb, mitu sekundit lendab lennuk väga lähedal kahe jaama vahelisele joonele, kus peegeldus on palju tugevam: 650 km tee keskel on see umbes 5 km kummalegi poole 144 MHz-il ja 1,7 km 432 MHz-il. **Riflessi laterali (beta)**, mis lülitatakse sisse seadetes, aitab siis, kui mägi sulgeb otsejoone: see loetleb joonest kõrval lennukid, mida näevad mõlemad jaamad. Mõlemad peate suunama lennukile, mitte teisele jaamale; klõps real pöörab sinu antenni. Kaol on kaks hinnangut, optimistlik ja ettevaatlik, sest mõõtmisi veel pole. Mägesid arvestatakse ainult Copernicuse maastikuga; kui AirScout on aktiivne, loendit ei näidata.

**Rain scatter ja FM.** Mikrolainetel, kui signaal peegeldub vihmalt, on SSB hääl sageli segane: FM-is on sellest tavaliselt paremini aru saada. IARU 1. regiooni juhend lubab CW-d, SSB-d ja FM-i; teised võistlused piiravad FM-i mõne sagedusalaga ning programm hoiatab ainult seal, kus see pole lubatud (Contest Romagnas kehtib see alates 10 GHz). Peegeldunud signaali raporti võib lõpetada tähega «s», näiteks 59s; tähega «a», kui see tuleb aurora kaudu.

Lennukite allikad, proovitakse selles järjekorras:

| Allikas | Mida on vaja |
|---|---|
| VRS server (Virtual Radar Server) | aadress, kasutaja ja parool; **Importa il file .feed di AirScout** (Impordi AirScouti .feed-fail) loeb need failist, mida juba AirScoutiga kasutate |
| airplanes.live | API võti (paketid on praegu tasulised) |
| adsb.fi | mitte midagi: avaandmed, ainult isiklikuks kasutuseks |
| OpenSky | teie konto client_id ja client_secret; päringud kulutavad päevaseid krediite |

Mandaadid jäävad teie profiili faili `modulo-vhf.json`, selles arvutis: need ei satu logidesse ega diagnostikafailidesse.

### AirScout

Kui kasutate DL2ALF-i AirScouti, lülitage selle server AirScouti seadetes sisse (UDP, port 9872): moodul küsib sealt teed valitud jaamani ja näitab lähimaid lennukeid koos nende «potentsiaaliga» (100 = praegu kasulik, 50 = võib selleks saada). **Mostra in AirScout** (Näita AirScoutis) avab tee selle kaardil. Kui AirScout 30 sekundi jooksul ei vasta, kasutab moodul sisemist arvutust.

### Maastik (Copernicus)

Ilma AirScoutita saab moodul kontrollida ka otsenähtavust üle maastiku, teie ja DX-i oma lennukini, digitaalse mudeliga Copernicus (GLO-90, umbes 90 m; GLO-30 soovi korral). Ruudud laaditakse alla ainult siis, kui lülitate sisse **Scarica il terreno Copernicus** (Laadi alla Copernicuse maastik), ja ainult tee ulatuses; need jäävad profiili kausta `dem`. Mälus võtab maastik kõige rohkem 300 MB. Mooduli **Impostazioni…** (Seaded…) all, kirjel **Terreno sul disco** (Maastik kettal), näete, kui palju ruumi see võtab, ja nupuga **Svuota** (Tühjenda) kustutate selle (esimene klõps küsib kinnitust); vajalikud alad laaditakse uuesti alla. Oma antenni kõrgus kirjutatakse aknas **Procedura guidata** (Seadistusviisard) või mooduli **Impostazioni…** (Seaded…) all, kus on ka k-tegur (vaikimisi 4/3).

> ℹ Märkus: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### VHF tööriistad: Tropo, Kiire sees, Mitu sagedusala, MS / EME

All, sakki **Aircraft scatter** kõrval, on viis võistlust abistavat sakki. Nende seaded on mooduli **Impostazioni…** (Seaded…) lõpus, osas «Strumenti VHF» (VHF tööriistad). Esimene, **Suunamine**, ütleb, kuhu tasub antenn pöörata: see liidab igas suunas veel töötamata jaamade kilomeetrid (ON4KST vestlus, cluster, järgmise 10 minuti skedid ja väikese kaaluga lokaatorite andmebaasid) ning langetab hiljuti kuulatud suunad. **Pööra** või klõps roosil viib antenni sinna. **Kuulamisring** liigub ühest suunast teise teie kirjutatud aegadega (asimuut/sekundid, nt `325/60, 0/60`), aegadega, mis on võetud **Parimatest suundadest** või **Kõige tihedamatest väikeruutudest**: see ootab, kui saadate või väljal on kutsung, ja jääb pausile, kui pöörate antenni muul viisil. Keelatud sektorites olevad etapid jäetakse vahele. CQ kutsumise ajal antenn ise ei liigu, isegi mitte pausides, ja ring jätkub minut pärast viimast CQ-d. Valikuga **Pööra ka siis, kui kutsun CQ-d, iga N CQ järel** (vaikimisi väljas, N = 3) teeb see igas suunas N CQ-d, kuulab pärast viimast terve pausi ja siis pöörab; automaatne CQ ootab, kuni antenn on kohale jõudnud, kõige rohkem poolteist minutit. Kui vajutate F1 ise, läheb CQ kohe välja. Iga etapi kõrval on linn ja selle suuna kõige rohkemate jaamadega 6-märgilised väikeruudud (nt «Roma JN61FU 23, JN61GV 23»), loetud IARU roboti andmebaasist (iaru.oevsv.at) 750 km raadiuses teist; kaugust saab muuta väljal **Väikeruudud kuni km**. **Kõik väikeruudud** avab täieliku loendi ruutude kaupa ja kõigi riikide kohta: klõps pöörab antenni sinna. Allpool on sammud **±1, ±2, ±5 ja ±10** kraadi, **vaba pööramine** mõlemas suunas ja **STOP**. Valikuga **Arvesta tropoprognoosi** kaaluvad üle 200 km kaugusel olevad jaamad rohkem seal, kus tropo on avatud. Kehtib alates 144 MHz; 50 ja 70 MHz-l oma linnukesega; KL-il on see välja lülitatud. Ilma rotaatorita jääb see meeldetuletuseks pöörata käsitsi.

**Tropo** — troposfäärilise levi prognoos järgmiseks 72 tunniks, arvutatud IC8TEM-i **LIVETROPOVHF**-i mootoriga (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): William Hepburni (dxinfocentre.com) ja F5LEN-i (tropo.f5len.org) tropoindeksi kaarte loetakse värvi kaupa ja neist võetakse proove piki suurringjoont teie lokaatorist peamiste riikide suunas (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Põhja-Aafrika…). Väljal **Värskenda** kõrval valitakse allikas: kaks kaarti või ainult üks neist või **oma (GFS)**, mis on vaikimisi: LIVETROPOVHF-i «oma» prognoos, mille moodul arvutab GFS-mudeli (NOAA) profiilidest. See katab umbes 1000 km teie 4-märgilise ruudu ümber, iga 3 tunni järel 3 päeva kohta, sama indeksiga 0 kuni 10, 144 MHz jaoks. See laadib umbes pooleteise minutiga alla umbes 1,5 MB, kui allalaadimine on sees, igal uuel mudeli arvutuskorral (neli korda päevas); kui NOAA ei vasta, proovib see Open-Meteot. Maapinnalähedased õhukesed lainejuhid võivad sellel märkamata jääda.

- Tabelis on üks rida iga suuna kohta (asimuut ja kaugus) ja üks veerg iga 6 tunni kohta; arv on teekonna keskmine indeks, Hepburni legendi värvides. «Fino a» (Kuni) on kaugus, milleni keskmine püsib 3 või kõrgemal.
- Roos vasakul näitab samu suundi väljal **Ora** (Kellaaeg) valitud ajal: värviline kiir ulatub nii kaugele, kui kanal (duct) avatuks jääb.
- Üleval parim prognoositud avanemine, koos asimuudiga, kuhu antenn pöörata, ja proovitavate sagedusaladega (indeks 2–4: 144; 4–6: ka 432; 6–8: ka 1296; alates 8: kanal, ka mikrolained), piiratud võistluse sagedusaladega.
- Klõps real (või kiirel): üksikasjad ja **Gira il rotore** (Pööra rootorit) selles suunas.
- Kaardid laaditakse alla nii nagu LIVETROPOVHF seda teeb (samad lehed, samad failid, iga 6 tunni järel) ja hoitakse profiili kaustas `tropo`: kui avate mooduli 6 tunni jooksul uuesti, neid uuesti alla ei laadita. Kui ühendus poole peal katkeb, jäävad puuduvate tundide jaoks alles eelmised kaardid ja tunni aja pärast proovitakse uuesti. Kui määrate paigaldatud **LIVETROPOVHF**-i kausta ja seal on värsked kaardid (kaust `Dati`), kasutab moodul neid midagi alla laadimata; **Apri LIVETROPOVHF** (Ava LIVETROPOVHF) käivitab programmi täieliku kaardi ja reaalajas spottide jaoks.

**Mappa tropo** (Tropo kaart), nupp mooduli ülaosas, avab akna prognoosiga, mille YA-CONTEST arvutab ilmamudeli GFS andmetest. Värvid ulatuvad nõrgast väga tugevani: nooltega vaatate järgmist 24 tundi, ülemiste nuppudega vahetate sagedusala. Aken ei võta klaviatuuri QSO väljalt ära ja selle võite panna, kuhu soovite.

Kohe pärast avamist otsib moodul ise lainejuhte ehk õhukihte, mis viivad signaali kaugele. Roheline joon riigi suunas: tõenäoline lainejuht; oranž: võimalik; lilla katkendjoon: pole piisavalt andmeid; õhuke hall: lainejuhti pole. Roheline või oranž katkendjoon tähendab, et lainejuht tekib hiljem, riigi alla kirjutatud tundidel. Kui klõpsate riigil, näete all, milliste kõrguste vahel lainejuht on, kas teie antenn on selle sees, mis tundidel (UTC) ja millistel sagedusaladel. **Gira a…** (Pööra suunda…) pöörab antenni; ise ei liigu see kunagi.

Esimesel korral kulub andmete allalaadimiseks umbes kaks minutit ja selle saate katkestada; hiljem kõige rohkem üks kord iga 6 tunni järel. Mooduli **Impostazioni…** (Seaded…) all, osas «Strumenti VHF» (VHF tööriistad), lülitate välja nupu, automaatse otsimise või allalaadimise ja kirjutate maapinna kõrguse: kui see on tühi, kehtib juba alla laaditud maastiku kõrgus või selle puudumisel mudeli oma, mis võib rannikute ja mägede lähedal tegelikust kaugel olla. Ruudustiku ruudud on umbes 100 km: prognoos ütleb, kus proovida, kuid ei taga sidet.

> ℹ Märkus: Indeks on mudelprognoos: kinnitage alati majakate ja klastri spottidega.

**Nel fascio** (Kiire sees) — kes on praegu antenni kiirgusloobi sees. Asimuut tuleb YA-CONTEST-i rootorist (valikuga **Segui il rotore** (Järgi rootorit)); ilma rootorita valite selle käsitsi. Kiire laius sagedusala kohta seatakse **Impostazioni…** (Seaded…) all (vaikimisi 30° 144-l, 20° 432-l, 12° 1296-l). Kuni moodul on avatud, kehtib see ka YA-CONTESTi hoiatuse «fuori dal fascio» (kiirest väljas) kohta.

- Allikad: ON4KST vestluse kasutajad (paksus kirjas), klastri spotid alates 50 MHz-st lokaatoriga (kommentaarist või andmebaasidest), lokaatorite andmebaasid (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, YA-CONTEST-iga samadest kaustadest).
- Hallilt need, kellega olete praegusel sagedusalal juba töötanud, oranžilt ★-ga uued ruudud; all selle suuna uute ruutude loend. Järjestus punktide (uued enne) või kauguse järgi.
- Klõps real paneb kutsungi ja lokaatori YA-CONTEST-i välja.

**Multibanda** (Mitu sagedusala) — pärast iga QSO-d ilmuvad võistluse kõrgemad sagedusalad selle jaamaga: juba tehtud või tegemata, kus see paistab aktiivsena (ON4KST vestlus praegu, EME/GHz andmebaas, varasemate võistluste logid logide kaustas) ja punktid (IARU km). Klõpsake sagedusalal, et sõnum ette valmistada (vaikimisi «QSY 432.200?», muudetav). **Invia in chat e crea gli sked** (Saada vestlusesse ja loo skedid) saadab selle privaatselt ON4KST vestlusesse ja lisab Sked-loendisse kirje iga tegemata sagedusala kohta (esimene 3 minuti pärast, seejärel iga 3 järel); **Solo sked** (Ainult skedid) vestlusesse ei kirjuta. Sagedusalad, mille jaam oma vestlusnimes teatab, on märgitud «dichiarata in chat» (vestluses teatatud).

**MS / EME** — kirjutage vastasjaama lokaator (või valige jaam vestlusest).

- Vasakul peamiste meteoorivoolude järgmised maksimumid (kvadrantiidid, lüriidid, eeta-akvariidid, päevased arietiidid ja dzeeta-perseiidid, lõunapoolsed delta-akvariidid, perseiidid, drakoniidid, orioniidid, leoniidid, geminiidid, ursiidid), kuupäevaga, mis arvutatakse igal aastal päikese pikkusest, ja ZHR-iga IMO (International Meteor Organization) kalendrist. Klõpsake voolul, et see valida.
- Keskel, tund-tunnilt, radiandi asukoht ühenduse keskpunktist vaadatuna ja saagise hinnang (parimad tunnid kollaselt): radiant peab olema horisondi kohal, parem keskmisel kõrgusel ja teekonna suhtes küljel. Külg ütleb, kummale poole antenni mõne kraadi võrra nihutada.
- Paremal Kuu (asimuut ja kõrgus teie ja vastasjaama juures) ning järgmise 48 tunni EME aknad ehk ajad, mil Kuu on mõlemast jaamast minimaalsest kõrgusest (vaikimisi 5°) kõrgemal. Kuu asukoht tuleb LIVETROPOVHF-ist (täpsus umbes 0,3°). Üleval on ka teie enda kaja Doppler ja Doppler vastasjaamaga ning **Järgi Kuud**, mis paneb YA-CONTESTi rotaatori Kuud järgima (10. peatükk, «Rotaatorid»).

### Panadapter VHF moodulis

Sakk **Panadapter** (all, **Aircraft scatter** kõrval) näitab sama panadapterit kui YA-CONTEST — spekter, kosk, suum, fikseeritud skaala, värvid, klastri sildid, ON4KST vestlus (lillaga) ja skimmer —, kuid teisel ekraanil koos vestlusega. **Stacca in una finestra** (Eralda aknasse) viib selle eraldi aknasse; akna sulgemisel naaseb see sakki.

- **SDR-i kasutab korraga ainult üks programm.** **Apri il panadapter** (Ava panadapter) küsib SDR-i YA-CONTEST-ilt: seal panadapter (ja CW vastuvõtt SDR-ist) suletakse ja SDR avaneb moodulis. Kui avate panadapteri YA-CONTEST-is uuesti, sulgeb moodul enda oma ja SDR läheb tagasi põhiprogrammile; mooduli sulgemisel vabaneb SDR. Et SDR jääks alati põhiprogrammi, eemaldage linnuke valikult **Panadapter nel modulo VHF** (Panadapter VHF moodulis) menüüs **Impostazioni › Radio, keyer e audio… › Panadapter** (Seaded › Transiiver, manipulaator ja heli… › Panadapter): moodul saab eitava vastuse koos põhjusega.
- **Allikas ja seaded** (SDRplay, IC-7610, TCI või ExtIO, võimendused, transverter, transiiveri IF-pesa, IC-7610 nihe ja inversioon, skimmeri kanalid ja lävi) jäävad YA-CONTEST-i omadeks: moodul saab need ühendusega kaasa. Moodulis valitakse ainult kose kiirus, keskmistamine, värvid, skaala, spotid ja skimmer.
- **Klõpsud täidab YA-CONTEST**: klõps = QSY, paremklõps = split (TX klõpsatud sagedusel; paremklõps punasel joonel = split välja), klõps sildil = QSY ja kutsung välja nagu band mapis. Kehtivad samad reeglid nagu põhiprogrammis: majakate lõikudes saatmist ei toimu, saatmise ajal käske ei anta.
- **CW ja RTTY skimmer**: töötavad moodulis I/Q andmetel, mida moodul saab, kummalgi oma kast; kutsungid lähevad YA-CONTEST-i band mapi (SKM, majakad merevaigukollased) ja tulevad panadapterile siltidena tagasi.

**IC-7610 üle 50 MHz.** IC-7610 võtab vastu kuni 60 MHz (HF ja 6 m). Alates 4 m-st (70, 144, 432 MHz…) on vaja raadio transverterit (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Seaded › Transiiver, manipulaator ja heli… › Transverter › Sagedusalade tabel…)): skaala näitab siis tegelikku sagedust (vahesagedus + ostsillaator) ja klõpsud lähevad tagasi vahesagedusele. Kui transverter puudub või selle ostsillaator ei too sagedusala raadio ulatusse, ilmub skaala asemel hoiatus «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 üle 50 MHz: on vaja transverterit … sagedusala jaoks …) koos nupuga **Apri le impostazioni…** (Ava seaded…) (see avab YA-CONTEST-is saki Transverter); skimmer peatub, kuni skaala on õige. Sama reegel kehtib YA-CONTEST-i panadapteris.
