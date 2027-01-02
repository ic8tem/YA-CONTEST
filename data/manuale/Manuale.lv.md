# YA-CONTEST - Lietošanas rokasgrāmata

## 1. Kas ir YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") ir radioamatieru HF un VHF sacensību žurnāla programma (logger), ko uzrakstījis IC8TEM. Tā darbojas Windows (no Windows 7 SP1 līdz Windows 11), Linux un macOS, ir rakstīta C# valodā ar .NET 8 un Avalonia. Tā ir brīva programmatūra: GNU General Public License v3.0 vai jaunāka.

Programmai ir **viens logs**, kas pielāgojas ekrānam: no 1024×768 klēpjdatora līdz 1920×1080 un lielākam monitoram. Logā ir žurnāls (log), izsaukuma signāla lauks ar kontrolnumuru, makro F1–F12, check partial, rezultāts, klasteris, karte, RTTY un CW uztvertais teksts ar tā ūdenskritumu (waterfall) un QTC panelis WAE sacensībām.

Ko tā dara, īsumā:

| Daļa | Kas tajā ir |
|---|---|
| Sacensības | 435 sacensību apraksti mapē `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE ar QTC, RTTY sacensības, VHF IARU un ARI, QSO party…); var importēt arī N1MM UDC aprakstus |
| Rezultāts | reāllaikā: atkārtotie sakari, reizinātāji, izsaukuma signāla statuss katrā diapazonā, attālumi un azimuts, temps (rate), ODX |
| Ievade | ESM Enter kā N1MM vai CT/QARTest stils, check partial (Master.dta, MASTER.SCP), N+1, call history, lokatori, kontrolnumura pārbaude pirms ierakstīšanas |
| Raiduztvērējs | CAT ar Hamlib (COM/USB ports ar iekšējo tiltu vai rigctld), tīkla raiduztvērēji Icom un Kenwood TS-890/TS-990 ar LAN audio, PTT, TUNE |
| CW | WinKeyer, DTR/RTS līnijas, audio tonis vai CW caur CAT; CW dekoders ar horizontālu ūdenskritumu un DeepCW; CW tastatūra |
| RTTY | uztveršana ar IonoTTY dzinēju (dekoderi A, B un C = DeepRTTY), vertikāls ūdenskritums kā MMTTY, AFC, ATC, viena toņa mute, Repeat Match; raidīšana AFSK vai FSK |
| SSB | WAV balss ziņojumi, apstrādāti kā WavPTT (skaļums, filtrs, kompresors), balss, salikta pa burtiem, TCI |
| Perifērija | pastiprinātāji (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotatori (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Tīkls | telnet klasteris ar skimeriem, UDP kā N1MM, WSJT-X/JTDX/MSHV, rezultāts tiešsaistē, Club Log, QRZ.com, vairāki operatori ar interlock |
| Eksports | Cabrillo 3, ADIF, EDI (viens fails katram diapazonam), CSV, QSL etiķetes, kopsavilkums; Cabrillo, ADIF un EDI imports |
| Žurnāla drošība | katrs QSO uzreiz tiek ierakstīts diskā, atsaukšana, rezerves kopija mapē |

**Galvenās pateicības.** RTTY dzinējs: OK2ZAW IonoTTY (GPL-3). Dekoders C: e04 DeepRTTY. CW dekoders: IZ0JNY CWKey (GPL-3), kopā izstrādājis IC8TEM; e04 DeepCW (MIT) ar ONNX Runtime. CAT un rotatori: Hamlib (LGPL). Rotatoru protokoli un CALL3 no IC8TEM YA-ROT. Icom tīklā: pārnests no wfview. Valstis: AD1C cty.dat. CQ un ITU zonu robežas: HB9HIL (MIT). Saskarne: Avalonia; fonti Inter un Roboto Mono. Iedvesma: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). Pilns saraksts ir 19. nodaļā.

> ⚠ Uzmanību: Sacensību noteikumi, kas sacensību sarakstā atzīmēti «da verificare» (jāpārbauda), pirms sacensībām jāsalīdzina ar oficiālo nolikumu.

## 2. Instalēšana un pirmā palaišana

### Pakotnes

.NET instalēt nav vajadzīgs: katrā pakotnē jau ir viss nepieciešamais.

| Pakotne | Sistēma | Piezīmes |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 biti | ar Hamlib, ar DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 biti | tās pašas pakotnes instalētājs |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 biti | ar Hamlib, ar DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | ar Hamlib, ar DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 un jaunākas, 32 biti | .NET 6, ar Hamlib, **bez DeepCW**. Interneta savienojumi izmanto TLS 1.2: ar Windows 7 nav pārbaudīts |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 un jaunākas | tās pašas pakotnes instalētājs. Interneta savienojumi izmanto TLS 1.2: ar Windows 7 nav pārbaudīts |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 un jaunākas, 64 biti | .NET 6, ar Hamlib, **bez DeepCW**. Interneta savienojumi izmanto TLS 1.2: ar Windows 7 nav pārbaudīts |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 biti | Hamlib no pakotnes `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib no pakotnes `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib no pakotnes `libhamlib4`, **bez DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **bez DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib no Homebrew; lietotne nav parakstīta |

Pakotnes atrodas projekta *Releases* lapā GitHub vietnē.

**Windows.** Ar zip: atarhivējiet mapi un palaidiet `YA-CONTEST.exe`. Ar instalētāju: sekojiet lapām (itāļu, angļu vai spāņu valodā); varat izvēlēties ikonu uz darbvirsmas. Instalētājs prasa administratora tiesības vai instalē tikai jums.

**Windows brīdinājums pirmajā instalēšanas reizē.** YA-CONTEST Windows versijai nav maksas ciparparaksta. Pirmajā reizē Windows var parādīt «PC protetto da Windows» (Windows aizsargāja jūsu datoru) ar «autore sconosciuto» (nezināms izdevējs). Lejupielādējiet programmu tikai no oficiālās lapas `https://github.com/ic8tem/YA-CONTEST/releases`. Ja esat to ņēmis no turienes, nospiediet **Ulteriori informazioni** (Papildinformācija) un pēc tam **Esegui comunque** (Tomēr palaist). Lai pārliecinātos, ka fails ir tieši publicētais, atveriet komandu uzvedni faila mapē un ierakstiet `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: skaitlim jāsakrīt ar to, kas tajā pašā lapā norādīts blakus faila nosaukumam failā `SHA256SUMS.txt`. Ja tas atšķiras, neatveriet failu un lejupielādējiet to vēlreiz.

**Linux.** Atarhivējiet un palaidiet `./YA-CONTEST`. Raiduztvērējam vajadzīga pakotne `libhamlib4`; seriālajiem portiem jūsu lietotājam jābūt grupā `dialout`.

**macOS.** Atarhivējiet; lietotne nav parakstīta, tāpēc sistēma pirmajā atvēršanas reizē prasa apstiprinājumu. Hamlib instalē ar Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Datu mapes

Iestatījumi, žurnāli un datubāzes neatrodas programmas mapē, bet profila mapē:

| Sistēma | Profila mape |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux un macOS | `~/.config/YA-CONTEST` |
| Pārnēsājamā versija | `profilo` programmas mapē |

Profila mapē:

| Fails vai mape | Saturs |
|---|---|
| `impostazioni.json` | visi iestatījumi |
| `impostazioni.buona.json` | iestatījumu kopija, kas izveidota pēdējā sekmīgajā palaišanā: ja fails tiek bojāts, to izmanto automātiski |
| `impostazioni.illeggibile-DATA.json` | bojātais fails, nolikts malā |
| `edi-scritti.json` | palīdz atpazīt ar roku mainītus EDI failus |
| `log` | žurnāli (`.yalog`) un dienas dekodētais teksts (`decodifica_AAAAMMGG.txt`) |
| `dati` | datubāzes: Master.dta, MASTER.SCP, call history, CALL3, VHF faili |
| `voce` | ierakstītie burti un cipari saliktajai balsij |
| `WAV` | balss ziņojumu faili |
| `contest` | importētie sacensību apraksti (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | lejupielādētais cty.dat (tam ir prioritāte pār programmas failu) |
| `regolamenti.json` | pēdējās nolikumu pārbaudes rezultāts |
| `eccezioni-nominativi.txt` | valstis, ko izsaukuma signāliem esat norādījis pats («… è di…» (… pieder…), 5. nodaļa) |

**Pārnēsājamā versija.** Pakotnē ir fails `portable.txt.esempio`. Pārdēvējiet to par `portable.txt`: no tā brīža iestatījumi un žurnāli atrodas mapē `profilo` blakus programmai, piemēram, USB zibatmiņā. Instalētājs failu `portable.txt` nekopē.

### Pirmā palaišana

1. Pirmajā reizē katrā datorā atveras **Bande di questa postazione** (Šīs darbvietas diapazoni): atzīmējiet tos, kurus varat izmantot no šejienes. Pēc tam jaunā instalācijā atveras **Verifica guidata** (Iestatījumu vednis): soli pa solim tas pārbauda izsaukuma signālu, raiduztvērēju, raidīšanu, audio un pārējo (15. nodaļa). Ja esat to izslēdzis un izsaukuma signāla nav, atveras logs **Stazione** (Stacija): ierakstiet izsaukuma signālu un lokatoru.
2. **File › Nuovo contest…** (Fails › Jaunas sacensības…): izvēlieties sacensības (4. nodaļa).
3. **Impostazioni › Radio, keyer e audio…** (Iestatījumi › Raiduztvērējs, manipulators un audio…): raiduztvērēja pieslēgšana, PTT, CW, RTTY, audio.
4. **Impostazioni › Rete…** (Iestatījumi › Tīkls…): klasteris, UDP, rezultāts tiešsaistē.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Iestatījumi › Datubāzes › Lejupielādēt atjauninātus cty.dat un MASTER.SCP).
6. Telefonijai: **Impostazioni › Macro e messaggi vocali…** (Iestatījumi › Makro un balss ziņojumi…).

### Datubāzu atjaunināšana

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** lejupielādē `cty.dat` no country-files.com (AD1C) un `MASTER.SCP` no supercheckpartial.com. Faili nonāk profilā; programma tos uzreiz nolasa no jauna, arī sacensību laikā: valstis un punkti tiek pārrēķināti, bet atvērtais žurnāls paliek, kāds ir, ar savu atsaukšanas iespēju. Ziņojums apakšējā joslā norāda, kas atjaunināts. Jūsu pašu izlabotās valstis («… è di…» (… pieder…)) paliek.

**Programmas atjauninājumi.** Katrā startēšanas reizē (pēc 15 sekundēm) un pēc tam ik pēc 6 stundām YA-CONTEST pārbauda GitHub, vai ir jaunāka versija. Pēc noklusējuma tā visu dara pati un **nekad sacensību laikā**: sacensībās tā neko nemeklē un nelejupielādē, bet gaida beigas (**Controlla adesso** (Pārbaudīt tagad) darbojas vienmēr). Pēc tam tā fonā lejupielādē jauno versiju, pārbauda, vai fails ir identisks publicētajam (GitHub norādītā SHA-256), paziņo ar uzrakstu apakšā un instalē to, **kad aizverat programmu**; nākamreiz tā atveras jau atjaunināta. Ja atvērtā žurnāla sacensības vēl notiek vai pēdējais QSO ir veikts pirms mazāk nekā stundas, tā neko neinstalē un gaida nākamo aizvēršanu. Tāpat arī tad, ja izslēdzat datoru. Ja no tās pašas mapes ir atvērta vēl viena YA-CONTEST kopija vai jūsu pašu atvērts VHF modulis, atjauninājums gaida nākamo aizvēršanu: tādā gadījumā aizveriet moduli pirms programmas. Programmas atvērtais modulis aizveras pats. Žurnāls, iestatījumi un pārnēsājamais profils saglabājas. Tās pašas izvēles ir sadaļā **Impostazioni › Rete… › Aggiornamento automatico** (Iestatījumi › Tīkls… › Automātiskā atjaunināšana) kopā ar instalācijas veidu un pēdējās pārbaudes datumu. Atjaunināšanas veids ir atkarīgs no tā, kā to instalējāt:

| Instalācija | Kā atjaunina |
|---|---|
| Windows ar instalētāju | Aizverot klusi palaižas jaunais instalētājs (ja instalējāt visiem lietotājiem, Windows prasa administratora atļauju). |
| Linux ar .deb pakotni | Ar apt, tāpat kā pārējo sistēmu: pakotne pati pievieno parakstīto YA-CONTEST krātuvi, tāpēc atjauninājums pienāk ar **Programmatūras atjauninājumiem** vai ar `sudo apt update && sudo apt upgrade`. Sistēmas automātiskie atjauninājumi (unattended-upgrades) to neaiztiek, tāpēc tā nemainās pašā sacensību vidū. Turklāt to dara arī programma: tā lejupielādē jauno pakotni un aizverot to instalē; sistēma jums prasa paroli. Ja apt to jau ir atjauninājis, tā neko neprasa. |
| Linux: `.rpm`, Arch, Slackware | Programma lejupielādē jauno pakotni un aizverot to instalē; sistēma jums prasa paroli. |
| Pārnēsājamā mape (Windows zip, Linux tar.gz, macOS zip), `.AppImage`, `YA-CONTEST.app` | Aizverot jaunā versija nomaina veco: jūsu faili (profils, portable.txt, žurnāli) netiek aizskarti. Ja kaut kas neizdodas, iepriekšējā versija atgriežas pati. Ar `.AppImage` un `YA-CONTEST.app` vecā versija paliek blakus ar nosaukumu, kas beidzas ar `.vecchio`, līdz jaunā ir atvērusies: ja jaunā nestartē, izdzēsiet to un noņemiet no nosaukuma `.vecchio`. Mapei jābūt rakstāmai; ja tā nav, atveras laidiena lapa. |

**Cik ilgi tas notiek.** Failu nomaiņa parasti aizņem dažas sekundes; lēnā vai noslogotā datorā tā var ilgt pāris minūtes. Ja pa to laiku veicat dubultklikšķi uz YA-CONTEST, tas neatveras uzreiz: tas sagaida beigas un atveras pats, tikai vienu reizi.

**Ja atjaunināšana tiek pārtraukta** (strāvas zudums, antivīruss), gan ar mapi, gan ar Windows instalētāju, nākamajā palaišanā YA-CONTEST atjauno iepriekšējo versiju, atveras no jauna un jums to paziņo. Ja tā tomēr neatveras, tās mapē ir `RIPRISTINA-YA-CONTEST.cmd` (Linux un Mac – `ripristina-ya-contest.sh`): veiciet uz tā dubultklikšķi, un atgriežas iepriekšējā versija. Šis fails pastāv tikai tik ilgi, kamēr jaunā versija nav sekmīgi atvērusies. Ja lietojāt instalētāju, Windows iepriekšējo versiju atjauno arī pats, kad nākamreiz piesakāties sistēmā; ja instalējāt visiem lietotājiem, tas var lūgt administratora atļauju.

> ℹ Piezīme: ja Windows ceļā ir burts ar akcentu (piemēram, lietotājs «Nicolò»), līdz 0.9.9 automātiskais atjauninājums neinstalējās: šo versiju lejupielādējiet paši, nākamās pienāk automātiski.

**Aiuto › Aggiornamenti del programma** (Palīdzība › Programmas atjauninājumi) satur: **Controlla adesso** (Pārbaudīt tagad); **Installa ora l'aggiornamento scaricato (e riapri)** (Instalēt lejupielādēto atjauninājumu tagad (un atvērt no jauna)); **Torna alla versione precedente…** (Atgriezties pie iepriekšējās versijas…); **Controllo automatico all'avvio e ogni 6 ore** (Automātiska pārbaude startējot un ik pēc 6 stundām) jā/nē; **Scarica da solo e installa alla chiusura** (Lejupielādēt pašai un instalēt aizverot) jā/nē (ar «nē» atveras logs, kas jautā: **Installa ora e riapri** (Instalēt tagad un atvērt no jauna), **Alla chiusura** (Aizverot), **Più tardi** (Vēlāk), **Salta questa versione** (Izlaist šo versiju)); **Anche le versioni di prova** (Arī testa versijas) jā/nē (ar «nē» pienāk tikai oficiālās versijas).

**Atgriešanās pie iepriekšējās versijas.** Ja jaunā versija jums neder, **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Palīdzība › Programmas atjauninājumi › Atgriezties pie iepriekšējās versijas…) lejupielādē to, kas jums bija iepriekš, pārbauda un atjauno to; žurnāli un iestatījumi paliek. Atmestā versija vairs netiek instalēta automātiski: programma gaida nākamo. Vajadzīgs internets, un zemāk par 0.9.5 atgriezties nevar. Ja ar jauno versiju esat atvēris žurnālus, vispirms izveidojiet to kopiju. Ar Linux pakotnēm programma lejupielādē failu un parāda ierakstāmo komandu.

**Linux pakotnes.** Paroli prasa sistēma (polkit, komanda `pkexec`), nevis YA-CONTEST. Ja atceļat, ja parole ir nepareiza vai sistēma ir aizņemta, paliek iepriekšējā versija, un programma to paziņo vienu reizi; šī versija vairs netiek piedāvāta automātiski. Sadaļā **Impostazioni › Rete… › Aggiornamento automatico** (Iestatījumi › Tīkls… › Automātiskā atjaunināšana) atradīsiet iemeslu un manuāli ierakstāmo komandu; lai mēģinātu vēlreiz: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Palīdzība › Programmas atjauninājumi › Pārbaudīt tagad). Ja `pkexec` nav, pakotne tiek lejupielādēta, un jūs to instalējat paši ar šo komandu. Kur pakotnes šādi nevar instalēt (piemēram, Fedora Silverblue), atveras laidiena lapa.

> ℹ Piezīme: Ar `.rpm`, Arch un Slackware automātiskā atjaunināšana sākas no versijas, kurā tā ir iekļauta: to instalējiet paši, nākamās pienāk automātiski. Linux pakotņu instalēšana no programmas vēl nav izmēģināta īstās sistēmās.

Lai instalētu Linux ar apt (tikai vienu reizi; pēc tam atjauninājumi pienāk paši):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Vai arī lejupielādējiet `ya-contest_<versione>_amd64.deb` no laidiena lapas un instalējiet ar `sudo apt install ./ya-contest_<versione>_amd64.deb`: krātuve pirmajā reizē tiek pievienota pati; ja to vēlāk noņemat, tā neatgriežas. Komandas ir `ya-contest` un `ya-contest-vhf`, un abi ieraksti ir lietotņu izvēlnē (Radioamatieri). Lai visu noņemtu: `sudo apt purge ya-contest`.

**Iekļautās datubāzes.** Pakotnē jau ir `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (UĪV lokatori) un `vhfdb_eme_ghz.txt` (EME un GHz) programmas mapē `data/db`: check partial, N+1 un lokatori darbojas uzreiz. `vhf.csv` un `MasterVHF.dta` nāk no IARU 1. reģiona Eiropas VHF sacensību datubāzes. Fails ar tādu pašu nosaukumu profila mapē `dati` aizstāj iekļauto. Pirmajā startēšanas reizē un pēc tam ik pēc 7 dienām programma pati lejupielādē atjauninātus `cty.dat` un `MASTER.SCP` (klusi; ziņojums parādās tikai tad, ja ir kas jauns). IARU robota UĪV lokatori paši netiek lejupielādēti, jo vietne to neļauj programmām: paliek iekļautā kopija, līdz ieliekat jaunu mapē `dati`. Ja check partial neatrod nevienu datubāzi, panelī parādās brīdinājums ar risinājumu.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Iestatījumi › Datubāzes › Atvērt datubāzu mapi…) atver mapi `dati`. Tajā varat manuāli iekopēt:

| Fails | Lietojums |
|---|---|
| `*.dta` (Master.dta) | check partial; fails, kura nosaukumā ir «VHF», tiek uzskatīts par VHF datubāzi |
| `*.scp` (MASTER.SCP) | check partial un N+1; RTTY dekoders C to izmanto izsaukuma signālu labošanai |
| `*history*.txt` | call history: izsaukuma signāla jau zināmais kontrolnumurs. Ja nosaukums sākas ar sacensību kodu (piem., `CQWWCW_history.txt`), tas der tikai šīm sacensībām |
| `CALL3*` | izsaukuma signālu lokatori (VHF) |
| `*VHF*.csv` | izsaukuma signālu lokatori (VHF) |
| `*EME*.txt` | EME staciju lokatori |
| `groups.json`, `dxcc_matches_one_iota.json` | oficiālais IOTA saraksts: grupas nosaukums, atsauces pārbaude, ieteiktā atsauce (sk. tālāk) |

Datubāzes tiek nolasītas palaišanas laikā, fonā; **Impostazioni › Banche dati › Ricarica le banche dati** (Iestatījumi › Datubāzes › Pārlādēt datubāzes) tās nolasa no jauna bez restartēšanas.

**IOTA saraksts.** Oficiālie iota-world.org faili ir paredzēti personiskai nekomerciālai lietošanai, tāpēc tie nav iekļauti pakotnē un programma tos pati nelejupielādē. Lejupielādējiet tos paši no iota-world.org lapas **Downloads** (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…** (Iestatījumi › Datubāzes › IOTA saraksts: iota-world.org lapa Downloads…)): vajadzīgi `groups.json` un `dxcc_matches_one_iota.json`. Ielieciet tos mapē `dati` (**Elenco IOTA: apri la cartella dove metterlo…** (IOTA saraksts: atvērt mapi, kur to likt…)) un pārlādējiet datubāzes. Ja to nav, atverot sacensības ar IOTA lauku, vienreiz parādās brīdinājums ar risinājumu; programma tik un tā darbojas, tikai bez grupu nosaukumiem un bez atsauču pārbaudes.

## 3. Galvenais logs

No augšas uz leju:

| Zona | Kas tajā ir |
|---|---|
| Izvēlņu josla | File, Modifica, Visualizza, Impostazioni, Aiuto (Fails, Rediģēt, Skats, Iestatījumi, Palīdzība); labajā pusē sacensību nosaukums, izsaukuma signāls un UTC pulkstenis; blakus, kad vajadzīgs, notiekošais pārtraukums, laiki diapazonā un atpakaļskaitīšana līdz sacensību beigām (5. nodaļa) |
| Raiduztvērēja josla | frekvence, režīma poga, RUN/S&P, TUNE, raiduztvērēja statuss; labajā pusē sacensību diapazoni no šīs darbvietas diapazoniem |
| Paneļu zona | žurnāls, uztvertais teksts, QTC, check partial, punkti, klasteris, karte |
| Ievades rinda | izsaukuma signāls, kontrolnumura lauki, trīs informācijas rindas un, kad vajadzīgs, brīdinājumi un QSO «Da finire» (Nepabeigtie); labajā pusē makro F1–F12 3 rindās × 4 kolonnās |
| Statusa josla | QSO, punkti, reizinātāji, QTC, ODX, temps; rezultāts; pastiprinātājs; labajā pusē raidītais teksts un ziņojumi |

### Raiduztvērēja josla

- **Frekvence** kHz, nolasīta no raiduztvērēja. Tā kļūst sarkana ar uzrakstu «CAT perso» (CAT zudis), kad raiduztvērējs vairs neatbild (10. nodaļa). Blakus sarkanā krāsā var parādīties «PTT non rilasciato: controlla la radio» (PTT nav atlaists: pārbaudiet raiduztvērēju) (10. nodaļa). Ar IC-9700, ja raiduztvērējā izvēlēts SUB, rindā zemāk parādās **ascolto 432,200 ⇄** (klausās 432,200 ⇄): žurnāls, numuri un rotators paliek uz MAIN, un klikšķis tos samaina. Ja beigās ir «?», programma vēl nezina, kurš no abiem uztvērējiem ir mainījis diapazonu (10. nodaļa).
- **Režīma poga**. Klikšķis: nākamais režīms no sacensību režīmiem; HF diapazonos tiek iekļauts arī RTTY, ja sacensības to neparedz (brīdinājums atgādina, ka par QSO ir 0 punktu). Labais klikšķis: visi režīmi (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). Režīms, ko nolikums neparedz, tiek atzīmēts «non previsto dal regolamento: QSO a 0 punti» (nolikumā nav paredzēts: QSO par 0 punktiem): šie QSO nedod reizinātājus, un ar staciju var strādāt vēlreiz pareizajā režīmā. Režīmam, kas nav atļauts tikai izmantotajā diapazonā, blakus rakstīts «solo un avviso» (tikai brīdinājums): QSO tik un tā tiek ierakstīts. FM un AM skaitās kā SSB.
- **RUN / S&P**. Klikšķis: pārslēdz no viena uz otru (arī Alt+U). RUN režīmā poga ir dzeltena. ĪV tas mainās arī pats: F1 ieslēdz RUN, un, griežot VFO prom no CQ frekvences, notiek pāreja uz S&P. **Ctrl+Q** atgriež CQ frekvenci un režīmu, RUN režīmā (5. nodaļa).
- **TUNE**: nesējs skaņošanai (10. nodaļa). Skaņošanas laikā poga maina krāsu un skaita sekundes.
- **− 28 WPM +** (tikai CW režīmā, blakus TUNE): CW ātrums ar peli, 1 WPM ar klikšķi vai ritenīti; PgUp / PgDn par 2.
- **Stacijas panelis** (neobligāts): rinda zem joslas, tikai ja ir rotators (10. nodaļa, «Rotatori») vai attālais raiduztvērējs ar IP-TRX-CTRL.
- **Raiduztvērēja statuss**: raiduztvērēja nosaukums un savienojuma statuss, split, RIT, manipulators un CW ātrums, rotatora azimuts, iespējamās RTTY kļūdas.
- **Sacensību diapazoni** (labajā pusē, ne vairāk kā 10), no šīs darbvietas diapazoniem (15. nodaļa). Izmantotais diapazons ir izcelts; rakstāmajam izsaukuma signālam pārējie diapazoni ir iekrāsoti: reizinātājs, jauns, atkārtots (pārsvītrots). Klikšķis uz diapazona: QSY uz pēdējo šajā diapazonā pašreizējā režīmā izmantoto frekvenci, citādi uz tipisku frekvenci.

### Statusa josla

Kreisajā pusē: `QSO`, `Punti` (punkti), `Molt.` (reizinātāji), `QTC`, `ODX` (VHF), `Rate` (temps) pēdējiem 10 QSO; tālāk ar lieliem cipariem rezultāts, pastiprinātāja statuss un, ja ieslēgta, trokšņu slāpēšana `NR 1,2 %` (izmantotais CPU; klikšķis = ieslēdz/izslēdz). Ja ieslēgta atkārtotā noklausīšanās, redzams arī **↺ 30 s** (9. nodaļa). Labajā pusē: pēdējās raidīšanas teksts (`TX: …` vai `▶ F1 …` telefonijā) un programmas ziņojumi, kas pazūd pēc 8 sekundēm.

### Automātisks izkārtojums

Ja **Visualizza › Disposizione pannelli…** (Skats › Paneļu izkārtojums…) ir iestatīts uz «automatica» (automātisks, noklusējums), izkārtojums ir atkarīgs no loga platuma, kas dalīts ar izmēru, kurš izvēlēts Caratteri e dimensione (Fonti un izmērs):

| Platums | Izkārtojums |
|---|---|
| mazāk par 1200 px (kompakts) | kreisajā pusē bandmap; tad žurnāls, digitālajos režīmos zem tā uztvertais teksts; labajā pusē cilnes: Check, QTC, Punti, Mappa (Check, QTC, Punkti, Karte) |
| 1200–1700 px (vidējs) | kreisajā pusē bandmap; žurnāls, fiksēts Check partial, cilnes (Mappa, QTC, Punti) |
| vairāk par 1700 px (plats) | kreisajā pusē bandmap; centrā žurnāls, zem tā blakus uztvertais teksts un QTC; labajā pusē augšā Check, apakšā cilnes (VHF sacensībās ar karti: liela karte augšā pa labi, Check un Punti cilnēs zem tās) |

VHF sacensībās karte nav obligāta: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Skats › Karte VHF sacensībās: jā/nē — mainīt) (pēc noklusējuma jā).

Starp kolonnām ir atdalītājs, ko velk ar peli, lai kolonnas (band map, žurnāls, check, punkti/karte) paplašinātu vai sašaurinātu; izvēlētie platumi saglabājas, katram izkārtojumam.

Panelis **Testo ricevuto** (Uztvertais teksts) parādās tikai digitālajos režīmos (RTTY, PSK, FT8, FT4) un CW režīmā ar ieslēgtu dekoderu. Panelis **QTC** parādās tikai sacensībās ar QTC (WAE). Sacensībās ar lokatoriem karte ir lokatoru karte. Lokatoru karti pārvieto, velkot to ar peli; ritenītis maina tālummaiņu (punkts zem peles paliek uz vietas); dubultklikšķis = atkal centrēta uz jūsu lokatoru. Klikšķis uz punkta 15 sekundes rāda QSO informāciju: izsaukuma signāls, laiks, diapazons, režīms, nosūtītais un saņemtais kontrolnumurs, km, punkti un bonuss. Kartes virsrakstā: **Etichette** (Uzraksti) (kvadrātu nosaukumi, kad ir vieta) un **Confini** (Robežas) (krasta līnijas un valstu robežas, arī zonu kartēs); izvēles saglabājas. Izvēle **Stati USA** (ASV štati) rāda 50 štatus (Aļaska un Havaji rāmī apakšā): zaļi nostrādātie (pēc saņemtā kontrolnumura), ar skaitu apakšā.

**Rezultāta josla.** Zem radio joslas, lieliem burtiem: QSO, punkti, reizinātāji (ja sacensībās tādi ir), QTC un temps. Radio joslā, blakus radio stāvoklim: UĪV sacensībās **ODX** (izsaukuma signāls un km), ar rezultātu joslas labajā pusē; ĪV – **rezultāts**. Žurnālā pēdējā kolonna rāda jaunos reizinātājus un, sacensībās ar bonusiem (IAC: jauns kvadrāts), ar šo QSO iegūto bonusu (piem., «bonus +500 JN61»).

**Neatļauts režīms vai diapazons.** Ja nolikums šajā diapazonā nepieļauj jūsu pašreizējo režīmu, zem laukiem parādās ierāmēta rinda ar iemeslu, piemēram, «⚠ 2 m FM: …». Tas ir tikai brīdinājums: QSO tik un tā tiek ierakstīts. Kur FM ir atļauta no 10 GHz un augstāk, šajos diapazonos brīdinājuma nav. To izslēdz sadaļā **Tasto Invio** (Enter taustiņš) (15. nodaļa).

**Sacensību beigas.** Pēdējās 15 minūtēs blakus pulkstenim redzams «Fine fra 12 min» (Beigas pēc 12 min), pēc tam «GARA FINITA» (SACENSĪBAS BEIGUŠĀS). Vēlāk veiktie QSO paliek žurnālā ar atzīmi «(dopo la fine)» (pēc beigām) un dod 0 punktu. Tas notiek tikai tur, kur sacensību datumi un ilgums ir droši zināmi; sākumu labo darbības stundu logā (Ctrl+O). To izslēdz sadaļā **Tasto Invio** (Enter taustiņš) (15. nodaļa).

**Žurnāla rindas.** Labais klikšķis uz žurnāla rindas atver šī QSO labošanas logu (Labi saglabā, Atcelt atstāj kā bija; punkti jebkurā gadījumā tiek pārrēķināti no sākuma). Labais klikšķis uz žurnāla tukšās daļas atver izvēlni, kur izvēlas, cik rindu rādīt (visas, pēdējās 5, 10, 15, 20), ar punktiem atlasītajam QSO; **Ctrl+labais klikšķis** uz rindas to atver šim QSO. **Visualizza › Righe del log: … — cambia** (Skats › Žurnāla rindas: … — mainīt) pēc kārtas pārslēdz tās pašas izvēles. Ar skaitli žurnāls aizņem šo rindu augstumu, bet atlikusī vieta tiek uztvertajam tekstam un ūdenskritumam.

### Pielāgots izkārtojums pa zonām

Logā **Visualizza › Disposizione pannelli…** atzīmējiet **Personalizzata** (Pielāgots) un katram panelim izvēlieties zonu:

| Zona | Novietojums |
|---|---|
| Sinistra (Pa kreisi) | kreisā kolonna |
| Centro (Centrs) | centra augšdaļa |
| Centro in basso (Centrs apakšā) | centra apakšdaļa |
| Destra in alto (Pa labi augšā) | labā kolonna, augšā |
| Destra in basso (Pa labi apakšā) | labā kolonna, apakšā |
| Nascosto (Paslēpts) | panelis nav redzams |

| Panelis | Noklusējuma zona |
|---|---|
| Log | Centro |
| Testo RTTY/CW (RTTY/CW teksts) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (Punkti) | Destra in basso |
| Cluster | Sinistra |
| Mappa (Karte) | Destra in basso |

Vairāki paneļi vienā zonā kļūst par cilnēm. Tukša zona pazūd; ja nav centra, pēdējā kolonna aizņem atlikušo vietu. Atdalītājus starp zonām var vilkt ar peli, un izmēri saglabājas starp palaišanas reizēm. **Ripristina le zone di serie** (Atjaunot noklusējuma zonas) atjauno augstāk redzamo tabulu.

> ℹ Piezīme: Ja QTC esat iestatījis uz «Nascosto», WAE sacensībās Ctrl+Z to atgriež noklusējuma zonā.

### Fonti un izmērs

**Visualizza › Caratteri e dimensione…** (Skats › Fonti un izmērs…):

| Lodziņš | Ko dara |
|---|---|
| Interfaccia (Saskarne) | izvēlņu, paneļu, pogu un logu fonts. Noklusējums Inter (iekļauts, pārsvītrota nulle); vai sistēmas fonts |
| Spaziatura fissa (Fiksēta platuma) | izsaukuma signālu, kontrolnumura lauku, žurnāla, uztvertā teksta fonts. Noklusējums Roboto Mono (iekļauts, pārsvītrota nulle) |
| Dimensione (Izmērs) | 80, 90, 100, 110, 125, 140, 160 %: palielina vai samazina visu logu, ieskaitot tekstu |
| Anteprima (Priekšskatījums) | izmēģinājuma rinda ar fiksēta platuma fontu |

Saskarnes fonts pilnībā stājas spēkā no nākamās palaišanas; izmērs un fiksēta platuma fonts – uzreiz (daži lauki no nākamās palaišanas).

**Pa loga daļām.** Zem vispārīgajiem laukiem ir tabula ar vienu rindu katrai loga daļai: Žurnāls, Bandmap un cluster, Check partial, Uztvertais teksts (RTTY/CW), Punkti, QTC, Karte un Ievades rinda (izsaukuma signāls, kontrolnumura lauki un informācijas rindas zem tiem; taustiņi F1–F12 – nē). Katrai izvēlieties **fontu** («come il resto» (kā pārējais) = vispārīgais) un **izmēru** punktos, kas attiecas uz daļas galveno tekstu (piemēram, check partial izsaukuma signāliem vai izsaukuma signāla laukam); «auto» = noklusējuma izmērs, norādīts iekavās. Pārējā daļa (virsraksti, galvenes, lauki) proporcionāli palielinās vai samazinās, ieskaitot bandmap zīmētos izsaukuma signālus un kartes uzrakstus. Priekšskatījums rāda izvēli; **Ripristina** (Atiestatīt) atgriež rindu uz «come il resto / auto», **Ripristina tutte le sezioni** (Atiestatīt visas daļas) atgriež visas. Izvēles darbojas uzreiz pēc OK, bez restartēšanas, un pieskaitās vispārīgajam Izmēram (%).

**Tema** (Tēma) (izvēlne Visualizza › Tema (Skats › Tēma)) izvēlas vienu no sešām NBMODES-IC8TEM tēmām: **Chiaro** (Gaiša), **Notte** (Nakts), **Nero** (Melna), **Pastello azzurro** (Pasteļzila), **Malva** (Gaiši violeta) un **Scia meteorica** (Meteora sliede) (Notte, Nero un Scia meteorica ir tumšas) vai, aiz atdalītājlīnijas, vienu no trim YA-CONTEST pašu tēmām, visas tumšas un domātas garām sesijām: **Arancione** (Oranža: silts brūns fons, vadīklas oranžā, brīdinājumi zeltaini dzeltenā), **Verde** (Zaļa: tumši zaļa konsole, otrās sērijas reizinātāji laima zaļā) un **Rosso** (Sarkana: gandrīz melns fons ar sarkaniem akcentiem, maz zilās gaismas: piemērota naktij). Visās trijās tēmās statusa krāsas paliek atšķiramas: jauns izsaukuma signāls gaiši zilā (Rosso tēmā bāli zeltainā), jauns reizinātājs sarkanā, dublikāts pelēkā pārsvītrots. Punkts atzīmē lietoto tēmu; maiņa stājas spēkā uzreiz, bez restartēšanas, arī band map, kartēm un dialoglogiem, un paliek saglabāta. Noklusējuma tēma ir Notte; kas lietoja veco tumšo tēmu, saņem Notte, kas lietoja gaišo – Chiaro.

### Paneļi

**Log** (Žurnāls). Kolonnas: UTC, Banda, Modo, Nominativo (Diapazons, Režīms, Izsaukuma signāls; atkārtotajiem ar «(dupe)»), Inviato (Nosūtīts), tālāk pa vienam uztvertajam laukam kolonnā ar sacensību etiķetēm, Pt (punkti) un Molt. (jauni reizinātāji; «×2», «×3», ja QSO dod vairāk nekā vienu). Kolonnā Banda «⚠» atzīmē QSO, kas veikts, kamēr CAT bija zudis; «(da completare)» (jāpapildina) – QSO, kas saglabāts ar nepilnīgu kontrolnumuru; «(dopo la fine)» (pēc beigām) – pēc sacensību beigām veiktu QSO, kas dod 0 punktu; «(loc. non confermato)» (lok. nav apstiprināts) – programmas piedāvātu, bet ēterā nedzirdētu lokatoru. Dubultklikšķis uz rindas: QSO rediģēšana. Labais klikšķis uz rindas: tas pats. Del: dzēš atlasīto QSO, pirms tam pajautājot. Pārējām izvēlēm, to skaitā **Locatore confermato** (Lokators apstiprināts) un **… è di…** (… pieder…; pareizā valsts, 5. nodaļa), – Ctrl+labais klikšķis uz rindas. Pēc klikšķa uz žurnāla pietiek rakstīt: burti, cipari un Enter atgriežas izsaukuma signāla laukā.

**Check partial.** Četras grupas: izsaukuma signāli no MASTER.SCP/Master.dta, kuros ir tas, ko rakstāt (identiskais – krāsains), **N+1** (izsaukuma signāli, kas atšķiras par vienu zīmi, sakārtoti pēc režīmam raksturīgās kļūdas), **Nel log** (Žurnālā; pēdējie QSO ar līdzīgiem izsaukuma signāliem; pašreizējā diapazonā esošie – pelēki), **Call history / locatore** (Call history / lokators). Klikšķis uz izsaukuma signāla: tas tiek ievietots izsaukuma signāla laukā.

**Reizinātāji pa diapazoniem un režīmiem** (**Visualizza › Moltiplicatori per banda e per modo…** (Skats › Reizinātāji pa diapazoniem un režīmiem…) vai **Ctrl+M**): logs ar tabulu katram reizinātāja veidam (valsts, zona, IOTA, province…); pie katras nostrādātās vērtības ķeksītis to diapazonu un režīmu (CW, SSB, DIG) kolonnās, kur jūs to jau esat nostrādājis, un apakšā kopsummas. Kur reizinātājs skaitās gan pa diapazoniem, **gan** pa režīmiem, diapazona šūnā ir režīmu burti: **C** = CW, **S** = SSB, **R** = RTTY (**D** = digitālie, ja sacensības pieļauj vairāk nekā vienu); piesātināts = ir, blāvs = trūkst. Uzvedot peli, redzams pilns teksts. Burti ir arī ARI DX (C, S, R), taču tur reizinātājs katrā diapazonā skaitās tikai vienu reizi. Tas atjaunojas pats pēc katra QSO; lauks **Cerca** (Meklēt) filtrē (piem., DL, 14, EU-031). Zem katras tabulas ir kopsavilkums: cik nostrādāts no cik iespējamiem un trūkstošo saraksts, ja kopa ir zināma (provinces, ASV štati, sekcijas un citi sacensību saraksti; CQ zonas 1–40 un ITU zonas 1–90); IOTA gadījumā, ja ielādēts oficiālais saraksts, skaits pa kontinentiem (EU, AF, AS, NA, OC, SA, AN). Reizinātājiem, kas skaitās pa diapazoniem (piemēram, SP DX RTTY powiati, 380 saīsinājumi), ir arī rinda katram diapazonam, «20 m: lavorati 12 su 380, mancano 368» (20 m: nostrādāti 12 no 380, trūkst 368): klikšķis to atver ar šajā diapazonā trūkstošo sarakstu. Kartē izvēle **Isole IOTA** (IOTA salas) oranžā krāsā rāda nostrādātās grupas virs visām saraksta grupām.

**Tempa gaita** (**Visualizza › Andamento del rate…** (Skats › Tempa gaita…) vai **Ctrl+R**): logs, kas pats atjaunojas pēc katra QSO (un ik pēc 30 sekundēm, jo pēdējo minūšu temps mainās arī bez jauniem QSO). Dublikāti netiek skaitīti.

- Augšā tempi QSO/st.: **ultimi 10 QSO** (pēdējie 10 QSO) un **ultimi 100 QSO** (pēdējie 100 QSO) (kā statusa joslā: QSO, dalīti ar laiku no vecākā no tiem līdz tagad), **ultimi 60 minuti** (pēdējās 60 minūtes), **ultimi 10 minuti** (pēdējās 10 minūtes), kā arī sacensību **migliori 60 minuti** (labākās 60 minūtes) un **migliori 10 minuti** (labākās 10 minūtes) ar laiku, kad tās beidzās.
- Augšējais grafiks: katras UTC stundas QSO, sadalīti pa **banda** (diapazoniem), pa **modo** (režīmiem) vai **run / S&P** (izvēle **Barre** (Stabiņi)). Fiksētas krāsas, ko var atšķirt arī tie, kas slikti redz krāsas; ja diapazonu vai režīmu ir vairāk nekā astoņi, pēdējie nonāk «altre» (citi). Uzbīdot peli uz stundas, parādās sīkāka informācija: QSO, punkti, jauni reizinātāji, sadalījums pa diapazoniem/režīmiem, run un S&P, uzkrātās vērtības un, ja ir, iepriekšējais žurnāls tajā pašā stundā.
- Apakšējais grafiks ar to pašu laika asi: uzkrātie **QSO**, **punti dei QSO** (QSO punkti) vai **punteggio** (rezultāts) (izvēle **Cumulato** (Uzkrāti)). Punktētā līnija turpinās līdz sacensību beigām ar pēdējo 60 minūšu tempu.
- **Confronta con** (Salīdzināt ar): tās pašas sacensības žurnāls (parasti iepriekšējā gada) no žurnālu mapes vai **Altro file…** (Cits fails…); tas redzams raustītā līnijā, izlīdzināts pa stundām no sākuma, ar uzkrātiem QSO vai punktiem. **Togli** (Noņemt) to paslēpj.
- Tabulas **Per banda** (Pa diapazoniem) un **Per modo** (Pa režīmiem): QSO, punkti, jauni reizinātāji, daļa no kopējā un pēdējās stundas QSO.
- **Proiezione a fine contest** (Prognoze sacensību beigām): sākums (pirmā QSO pilnā stunda) un beigas (no ilguma nolikumā, ja definīcija to norāda), vidējais un pašreizējais temps, cik QSO būs beigās ar pašreizējo un ar vidējo tempu, un aptuvens rezultāts ar pašreizējiem reizinātājiem (patiesībā tie vēl pieaugs: tas ir piesardzīgs novērtējums).
- **Obiettivo** (Mērķis): ierakstiet QSO vai punktu skaitu; logs pasaka, cik vēl trūkst un kāds temps vajadzīgs līdz beigām, salīdzinot to ar pašreizējo. Mērķis paliek saglabāts.

**Punteggio** (Rezultāts). Tabula pa diapazoniem ar QSO, punktiem un kolonnu katram reizinātāja veidam, tālāk kopsummas, rezultāts, formula, (no 50 MHz uz augšu) kolonnas **Media pt** (Vid. p.) (punkti par QSO, pēc nolikuma aprēķina) un **Media km** (Vid. km) (patiesais vidējais attālums, bez reizinātājiem un bonusa punktiem), atkārtotie, temps pēdējiem 10 un 100 QSO un ilgums.

**Bandmap e cluster** (Bandmap un klasteris). Pašreizējā diapazona spoti (pēc noklusējuma no pēdējām 30 minūtēm) uz klikšķināma frekvenču lineāla (11. nodaļa).

**Mappa** (Karte). Trīs skati, izvēlami paneļa nolaižamajā izvēlnē: **Locatori (VHF)** (Lokatori), **Zone CQ** (CQ zonas), **Zone ITU** (ITU zonas). Sākotnējais skats ir atkarīgs no sacensībām.

- Lokatori: nostrādātie kvadrāti zaļi, apļi 250, 500, 750 un 1000 km attālumā, līnija katram QSO (garākā, ODX, dzeltena), rotatora sektors, meklētā stacija kā violets kvadrātiņš, apakšā uzrakstīts ODX. Vajadzīgs jūsu lokators logā Stazione (Stacija).
- Zonas: pasaules karte ar nostrādātajām zonām zaļā krāsā un pašreizējā izsaukuma signāla zonu dzeltenā; apakšā «zone lavorate: n/40» (nostrādātās zonas; vai n/90).

## 4. Sacensību atvēršana un Cabrillo galvene

### Jaunas sacensības

**File › Nuovo contest…** (Fails › Jaunas sacensības…) atver sacensību sarakstu. Lodziņā **Cerca** (Meklēt) ierakstiet daļu no nosaukuma vai Cabrillo koda. Tā ir tabula, viena rinda katrām sacensībām: **Data** (Datums: nākamā norises reize), **Contest** (Sacensības), **Cabrillo / titolo EDI** (Cabrillo / EDI nosaukums: vārds, ko ieraksta žurnāla failā), **Modi** (Režīmi), **Bande** (Diapazoni), **Ore** (Stundas). Klikšķis uz kolonnas virsraksta kārto, vēl viens klikšķis apgriež secību; pēc noklusējuma secība ir pēc datuma, sākot no šodienas, un izvēle saglabājas. Parastā rakstā rakstīts datums ir publicētais; **≈** nozīmē, ka tas aprēķināts pēc sacensību noteikuma (piem., «marta otrā pilnā nedēļas nogale») un vēl jāapstiprina; slīprakstā ir sacensības, kurām zināms tikai mēnesis («giorno da fissare» (diena vēl jānosaka)), un beigās – tās, kurām zināma tikai jau pagājusi norises reize. Apturot peli uz rindas, parādās nolikuma teksts. Labajā pusē izvēlas tvērumu (**Tutti** (Visas), **HF**, **VHF / UHF / SHF**) un datumus (**Tutte le date** (Visi datumi), **Solo date accertate** (Tikai apstiprināti datumi), **Prossimi 30 giorni** (Nākamās 30 dienas)). Sacensības, kas paredzētas citas valsts stacijām vai kurās no jūsu valsts punktus negūst, redzamas **pelēkā krāsā** ar iemeslu blakus nosaukumam (piem., «in classifica solo stazioni in Germania» (vērtējumā tikai stacijas Vācijā), «da fuori W/VE non si fanno punti» (ārpus W/VE punktus negūst)); valsti nosaka pēc izsaukuma signāla laukā **Stazione** (Stacija). Tās joprojām var izvēlēties.

Palaišanas laikā programma atkārtoti atver pēdējās sacensības un pēdējo žurnālu. Ja sacensības tiek atvērtas bez norādīta žurnāla, fails ir `CODICE_AAAA.yalog`. Ja šo žurnālu nevar atrast (USB zibatmiņa, tīkla disks vai mākonis vēl nav gatavs), programma apstājas un jautā: **Riprova** (Mēģināt vēlreiz), **Scegli il log** (Izvēlēties žurnālu) vai **Comincia un log nuovo** (Sākt jaunu žurnālu). Ja sākat jaunu žurnālu, iepriekšējais netiek aizmirsts: kad tas atkal parādās, programma jums to piedāvā.

**Sacensības posmos vai vakaros.** Ja palaišanas brīdī atvērtā žurnāla posms ir beidzies un notiek cits to pašu sacensību posms vai tas sākas 6 stundu laikā, programma pati atver jaunu žurnālu ar tiem pašiem datiem un to paziņo. Iepriekšējais žurnāls paliek neskarts: to atradīsiet ar **File › Apri log…** (Fails › Atvērt žurnālu…). Tas nenotiek ar žurnālu, ko pats esat atvēris pēdējo 24 stundu laikā; vairāku operatoru režīmā vai ja datumi nav droši zināmi, ir tikai brīdinājums. To izslēdz logā **Dati e categoria** (Dati un kategorija), ieraksts **Contest a tappe** (Sacensības posmos).

**Pamatdati pirms sākuma.** Kad sacensības izvēlētas ar **Avanti** (Tālāk) vai dubultklikšķi, atveras veidlapa ar datiem, kas nonāks Cabrillo vai EDI: izsaukuma signāls, lokators, zonas, jauda, antena, adrese, dati, ko šīs sacensības izmanto kontrolnumurā (province, sekcija, IOTA, biedra numurs), diapazoni un režīmi, vārds, e-pasts, klubs, operatori, kategorija vai EDI sekcija. Laukos jau ir šajās sacensībās pēdējoreiz lietotās vērtības vai arī vispārīgās; **Rimetti i dati di Impostazioni › Stazione** (Atjaunot datus no Iestatījumi › Stacija) atgriež vispārīgās. Mainot izsaukuma signālu (piem., EA8/IC8XYZ), zonas tiek pārrēķinātas. Veidojamā faila nosaukums redzams zem lokatora. **Apri il contest** (Atvērt sacensības) izveido žurnālu; ar **Annulla** (Atcelt) atvērts paliek iepriekšējais. Tūlīt pēc tam atveras **Controlla i messaggi** (Pārbaudiet ziņojumus) (6. nodaļa).

**File › Apri log…** (Fails › Atvērt žurnālu…) atver esošu `.yalog` žurnālu: sacensības, izsaukuma signāls, lokators un kategorija atkal ir tie, ar kuriem tas veidots, jo tie ir ierakstīti žurnālā.

Atverot sacensības:

- ja pašreizējais režīms nav starp sacensību režīmiem, tiek pārslēgts uz sacensību pirmo režīmu;
- ja diapazons neietilpst sacensībās, tiek pārslēgts uz kādu sacensību diapazonu;
- kontrolnumura lauki un žurnāla kolonnas atbilst nolikumam;
- galvenes dati un kategorija atgriežas pie tiem, kas saglabāti šīm sacensībām.

### Žurnāla fails

Žurnāls `.yalog` ir teksta fails, kuram tikai pievieno: katrs ieraksts, labojums, dzēšana un QTC ir rinda, kas uzreiz tiek ierakstīta diskā. Tā nosaukums ir `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, piemēram, `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` («/» kļūst par «-»): divus vienu un to pašu sacensību žurnālus, vienu no mājām un otru no portatīvas stacijas, var atšķirt pēc nosaukuma. Ja atvērtā žurnālā izlabojat izsaukuma signālu vai lokatoru, mainās arī faila nosaukums (ne vairāku operatoru režīmā). Pirmajā rindā ir žurnāla pamatdati. Ar iepriekšējām versijām veidotie žurnāli saglabā savu nosaukumu un saņem datus, kad tos pirmoreiz atverat. Ja dators izslēdzas, tiek zaudēts ne vairāk kā notiekošais QSO; pēc avārijas pusē palikusi rinda nolasot tiek izlaista. **File › Apri cartella dei log** (Fails › Atvērt žurnālu mapi) atver mapi.

**Viens žurnāls atvērts divreiz.** Ja žurnāls jau ir atvērts citā YA-CONTEST kopijā, šajā datorā vai citā tīkla datorā, šeit tas atveras **tikai lasīšanai**, ar sarkanu joslu augšā: varat to skatīt un eksportēt, bet ne ierakstīt, labot vai dzēst. Tā kārtas numuri neatkārtojas. Lai rakstītu no šejienes, aizveriet otru kopiju un joslā nospiediet **Rileggi il log** (Nolasīt žurnālu vēlreiz). Netiek saglabāti arī iestatījumi, kas mainīti tikai lasīšanai atvērtā kopijā. Ja ir atvērtas divas kopijas ar dažādiem žurnāliem, katra saglabā tikai to, ko mainījāt tajā.

**Ar jaunāku versiju veidots žurnāls.** Kopš 1.0 katrā žurnālā ir ierakstīts, ar kuru YA-CONTEST versiju tas veidots. Ja atverat jaunākas versijas žurnālu, piemēram, otrā datorā, kas nav atjaunināts, programma vispirms blakus žurnālam izveido tā kopiju `…_versione-1-2-0.copia-data-ora.yalog` un pēc tam to paziņo dzeltenā joslā augšā, norādot kopijas ceļu. Strādāt varat uzreiz: dati, ko šī versija nepazīst, nav redzami, taču, labojot QSO vai QTC, tie žurnālā paliek. Katram žurnālam un versijai ir tikai viena kopija. Ja kopiju neizdodas izveidot, josla pasaka iemeslu, un žurnāls tik un tā atveras. Brīdinājums parādās tikai tad, kad žurnāla formāts tiešām ir mainījies, nevis katrā versijā; to noņem sadaļā **Impostazioni › Rete › Backup** (Iestatījumi › Tīkls › Rezerves kopija), rūtiņa **Log di una versione più nuova** (Jaunākas versijas žurnāls), bet kopija tik un tā tiek veidota.

### Šo sacensību dati un kategorija

**Impostazioni › Dati e categoria di questo contest…** (Iestatījumi › Šo sacensību dati un kategorija…) satur Cabrillo, EDI un tiešsaistes rezultāta galveni. Augšā – **Stazione in questo contest** (Stacija šajās sacensībās): izsaukuma signāls un lokators, ko izmanto tikai šajās sacensībās (pēc noklusējuma vispārīgie no **Impostazioni › Stazione** (Iestatījumi › Stacija); piemēram, īpašs izsaukuma signāls vai portatīvas stacijas lokators). Radio joslā pirms frekvences redzams atvērto sacensību izsaukuma signāls un lokators. Tie ir tie paši dati, kas veidlapā, kura atveras pirms jaunām sacensībām, un tie **pieder atvērtajam žurnālam**: to maiņa neskar citus žurnālus. Dati, kas sakrīt ar vispārīgajiem, seko **Impostazioni › Stazione**, ja to maināt.

Ja vati pārsniedz izvēlētās kategorijas robežu, logs to pasaka: «⚠ 1000 W superano il limite della categoria LOW (100 W): correggi la categoria o i watt, se è un errore.» (⚠ 1000 W pārsniedz kategorijas LOW robežu (100 W): izlabojiet kategoriju vai vatus, ja tā ir kļūda.) Tas ir tikai brīdinājums. Ja maināt jaudu, zonu vai provinci, kad QSO jau ir, cits brīdinājums pasaka, cik no tiem vēl ir ar iepriekšējo kontrolnumuru: žurnāls pats nemainās.

| Lodziņš | Ko dara |
|---|---|
| Nome, Email, Club (Vārds, E-pasts, Klubs) | žurnāla galvene |
| Operatori (multi-op) (Operatori) | operatoru izsaukuma signāli |
| Operatore (Operators) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (Palīdzība) | NON-ASSISTED, ASSISTED (ja izmantojat klasteri, RBN vai skimeri) |
| Banda (Diapazons) | ALL vai viens diapazons (arī VHF/UHF/SHF, piem., 20M, 2M, 432) |
| Potenza (Jauda) | HIGH, LOW, QRP (robežas ir nolikumā) |
| Modo (Režīms) | MIXED, CW, SSB, RTTY, DIGI, FM; viena režīma sacensībās jebkurā gadījumā der sacensību režīms |
| Trasmettitori (Raidītāji) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (Stacija) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (Laiks) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (tikai ja nolikums tos paredz) |
| Progressivo (Kārtas numurs) | tikai lasāms: vienots vai no 001 katrā diapazonā, atkarībā no sacensībām un kategorijas |
| Controllo della categoria (Kategorijas pārbaude) | **Prima dell'invio controlla i QSO fuori dalla categoria** (Pirms iesūtīšanas pārbaudīt QSO ārpus kategorijas): pēc noklusējuma ieslēgts, attiecas uz visām sacensībām. Ieslēgtā stāvoklī Cabrillo deklarētais rezultāts ir jūsu kategorijas rezultāts; izslēgtā – visa žurnāla rezultāts (14. nodaļa) |
| Promemoria d'invio (Iesūtīšanas atgādinājums) | **All'avvio ricordami i log ancora da mandare** (Palaišanas laikā atgādināt par vēl nenosūtītajiem žurnāliem): pēc noklusējuma ieslēgts, attiecas uz visām sacensībām (14. nodaļa) |
| Contest a tappe (Sacensības posmos) | **All'avvio apri un log nuovo se ne comincia un'altra** (Palaišanas laikā atvērt jaunu žurnālu, ja sākas nākamais posms): pēc noklusējuma ieslēgts, attiecas uz visām sacensībām, kas notiek posmos vai vakaros |

Kategorija tiek izmantota arī vairāku operatoru režīmā, lai izvēlētos raidīšanas noteikumus (12. nodaļa). Ar papildkategoriju **CLASSIC** (CQ WW un CQ WPX) programma pati aprēķina arī Classic rezultātu, blakus parastajam (5. nodaļa, *Ore di attività e pause* (Darbības stundas un pārtraukumi)); bez vārda CLASSIC kategorijā to neaprēķina. Cabrillo satur jūsu izvēlēto kategoriju. IOTA sacensībās jau saglabātais vārds DXPEDITION paliek.

**Stacijas žurnāls.** **File › Log di stazione** (Fails › Stacijas žurnāls) atver ikdienas žurnālu ārpus sacensībām: vienu failu `STATION_log.yalog`, kas nekad nebeidzas. Tam nav ne rezultāta, ne reizinātāju, ne atkārtoto. Ievada izsaukuma signālu, raportus, vārdu, QTH un piezīmes; zem laukiem redzams «Mai collegato» (Nekad nav strādāts) vai cik reižu un kad jau esat strādājis ar šo staciju.

**File › Copia questo contest nel log di stazione** (Fails › Kopēt šīs sacensības stacijas žurnālā) pievieno atvērto sacensību QSO, izlaižot tos, kas tur jau ir.

## 5. QSO ievadīšana

### Izsaukuma signāla lauks un kontrolnumurs

Ierakstiet izsaukuma signālu: viss automātiski pārvēršas lielajos burtos. No 3 rakstzīmēm zem laukiem parādās trīs rindas:

1. valsts, kontinents, CQ zona, attālums km un azimuts;
2. **DOPPIO su questa banda** (ATKĀRTOTS šajā diapazonā; pelēks), vai **Nuovo moltiplicatore: …** (Jauns reizinātājs), vai **Nuovo · n punti** (Jauns · n punkti). Izsaukuma signāls tiek iekrāsots kā N1MM: **zaļš**, ja tas ir vērts vismaz divus dažādus reizinātājus (piem., CQ zona un valsts), **sarkans**, ja vienu, pārsvītrots, ja tas ir atkārtots;
3. ja ieslēgts QRZ.com, vārds, pilsēta, lokators, QSL manager un LoTW (13. nodaļa).

Kontrolnumura lauki mainās atkarībā no sacensībām un, ja nolikums to paredz, atkarībā no izsaukuma signāla (piem., W/VE vai DX). Ievades rindā pēc izsaukuma signāla vispirms ir tas, ko sūtāt: **RST tx** (var mainīt, piemēram, jauktā CW/SSB QSO) un treknrakstā **numurs** un citi sūtītie dati, ja sacensības tos paredz; pēc tam tas, ko saņemat (**RST rx**, numurs, lokators, reizinātājs). RST lauks automātiski tiek aizpildīts ar 599 (telefonijā 59) un seko režīma maiņai: pārejot no CW uz SSB, 599 kļūst par 59 un otrādi (jūsu pašu ierakstīts raports, kas nav 59/599, paliek). Programma piedāvā jau zināmo kontrolnumuru šādā secībā: **šo sacensību žurnāls** (jaunākais QSO ar staciju), **call history** un CQ un ITU zonām **cty.dat**. Ja zonu izlabojat, paliek jūsu vērtība. Stacijām, kas pārvietojas (/M, /MM, /AM, /R), atrašanās vieta no žurnāla atkārtoti netiek piedāvāta. IARU HF sacensībās asociāciju stacijas sūta saīsinājumu (DARC, R1…): lauks to pieņem ITU zonas vietā, un DA0HQ un līdzīgām stacijām zona netiek piedāvāta. Programmas piedāvātā vērtība (žurnāls, call history, zona, IOTA, lokators) ir **pelēka un slīprakstā**, līdz to laukā apstiprināt ar atstarpi, Tab vai Enter vai ierakstāt no jauna: tā atšķirat dzirdēto no tā, ko programma sagaida. Ierakstīšana neapstājas; ja maināt izsaukumu, neapstiprināta vērtība tiek atjaunināta vai noņemta.

**Pārvietošanās starp laukiem.** Atstarpe vai Tab: nākamais lauks, ejot cauri visiem: izsaukuma signāls, RST tx, RST rx, numurs, lokators. Shift+Tab: iepriekšējais lauks. Abos raportos jau ir atlasīts otrais cipars: ar `2` 59 kļūst par 52. Ja labāk gribat uzreiz nonākt pie numura, sadaļā **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Iestatījumi › Raiduztvērējs, manipulators un audio… › Enter taustiņš) ieslēdziet **Con Spazio: Salta i rapporti già scritti** (Ar Atstarpi: izlaist jau ierakstītos raportus); Tab vienmēr iet cauri visiem laukiem.

**Raporta maiņa.** No jebkura lauka **Alt+V** pāriet uz saņemto raportu, bet **Alt+Shift+V** – uz nosūtīto, ar jau atlasītu otro ciparu; Enter, atstarpe vai Tab atgriež jūs turp, kur bijāt. Raporta beigās varat rakstīt **s** (scatter), **a** (aurora) vai **m** (multipath): `59s`.

**Stacijas maiņa.** Ja izvēlaties citu staciju (spotu, izsaukuma signālu uztvertajā tekstā vai check partial), rinda tiek notīrīta un sākas no jauna; ja tikai labojat izsaukuma signālu, jau ierakstītais kontrolnumurs paliek. Pilnīgs, bet vēl neierakstīts QSO ar vienu klikšķi nepazūd: pirmajā reizē parādās «⚠ QSO con … completo ma non registrato» (⚠ QSO ar … ir pilnīgs, bet nav ierakstīts), un tikai, atkārtojot to pašu komandu 5 sekunžu laikā, notiek pāreja prom.

**Saīsinātie skaitļi.** Ja ieslēgts **Numeri abbreviati** (Saīsinātie skaitļi; noklusējums, 15. nodaļa), kārtas numurā var rakstīt N = 9, T vai O = 0, A = 1: «1TN» rakstīšanas laikā kļūst par 109. Žurnālā tiek ierakstīti cipari.

### Brīvā ievade: viss QSO vienā rindā

Ja labāk gribat visu rakstīt vienā rindā, kā TACLog, ieslēdziet **Scrittura libera** (Brīvā ievade) sadaļā **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Iestatījumi › Raiduztvērējs, manipulators un audio… › Enter taustiņš) (pēc noklusējuma izslēgta). Izsaukuma signāla laukā rakstiet daļas jebkurā secībā, atdalot tās ar atstarpi: `IK1ABC JN45OM 59R 014`. Zemāk redzams, kur katra nonāks: oranžā krāsā šaubīgās, sarkanā – nesaprastās.

- **Atstarpe** atdala daļas; **Tab** ieliek tās laukos un pāriet uz tiem; **Enter** ieliek katru daļu savā laukā, un QSO turpinās kā vienmēr.
- Nesaprasta daļa paliek rindā, un QSO netiek ierakstīts pat ar Ctrl+Enter. Lai izlabotu, uzrakstiet šo daļu no jauna.
- Ja kāda daļa ir šaubīga, ierakstīšanai vajadzīgs otrs Enter.

| Rakstāt | Nozīmē |
|---|---|
| `59R` | saņemtais raports 59 |
| `59SR`, `59AR`, `59MR` | saņemtais raports, caur scatter, auroru vai multipath |
| `59SS`, `59AS`, `59MS` | nosūtītais raports, caur scatter, auroru vai multipath |
| `59S` | saņemtais raports, caur scatter; zem 5 GHz tas ir šaubīgs, jo var nozīmēt arī «nosūtītais» |
| `45` | numurs; ja tas ir raports, rakstiet `45R` |

### Enter: ESM vai CT/QARTest stils

To izvēlas **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Iestatījumi › Raiduztvērējs, manipulators un audio… › Enter taustiņš). Noklusējums ir ESM.

Lai to ieslēgtu un izslēgtu darba laikā, blakus RUN ir poga **ESM**: zaļa = ieslēgts. Kad ESM ir ieslēgts, F pogām, kas nostrādās ar nākamo Enter, ir apmale. Darbojas CW, RTTY un fonijā.

**No RUN uz S&P automātiski** (tikai ĪV; izslēdz ar **Run/S&P automatico** (Automātiskais Run/S&P), 15. nodaļa). F1 ieslēdz RUN un atceras CQ frekvenci, pa vienai katram diapazonam. Ja pagriežat VFO vairāk nekā par 300 Hz CW un RTTY vai par 1 kHz telefonijā, notiek pāreja uz S&P; split netiek ņemts vērā. **Ctrl+Q** vai klikšķis uz atzīmes **CQ** band map atgriež CQ frekvenci un režīmu, RUN režīmā. Ja pārslēdzat pats ar pogu vai Alt+U, noteicējs esat jūs, līdz atkal nospiežat F1. Ja frekvence mainās, automātiskais CQ apstājas.

**ESM (kā N1MM)**, RUN režīmā:

| Situācija | Enter veic |
|---|---|
| izsaukuma signāla lauks tukšs | F1 (CQ) |
| atkārtots izsaukuma signāls | kā pārējie: bieži tam, kurš sauc vēlreiz, jūsu nav žurnālā. Ja **Lavora i doppi in RUN** (Strādāt ar atkārtotajiem RUN režīmā) ir izslēgts (15. nodaļa): taustiņš ar «QSO B4» (pēc noklusējuma F7) |
| kontrolnumurs nepilnīgs | F5 + F2 (viņa izsaukuma signāls un kontrolnumurs) un fokuss uz nākamo lauku |
| šim izsaukuma signālam jau esat atbildējis un kursors ir vēl tukšajā kontrolnumurā | F8 (AGN): lūdz atkārtot |
| kā iepriekš, bet sacensībās ar lokatoru trūkst tikai lokatora vai tikai numura | «LOC?» vai taustiņš, kura tekstā vai etiķetē ir «NR?» (pēc noklusējuma F9): prasa tikai to, kā trūkst |
| kontrolnumurs pilnīgs | F3 (TU) un ieraksta QSO |
| kontrolnumurs pilnīgs, bet pēc atbildes izlabojāt izsaukuma signālu | F5 + F3 (pareizais signāls un TU) un ieraksta QSO |
| iepriekšējās stacijas vietā esat ierakstījis citu | F5 + F2 jaunajai stacijai; pirmās kontrolnumurs tiek izdzēsts |

S&P režīmā:

| Situācija | Enter veic |
|---|---|
| izsaukuma signāla lauks tukšs | neko |
| kursors izsaukuma signālā | F4 (mans izsaukuma signāls) katrā nospiešanas reizē; kursors paliek turpat |
| kursors kontrolnumurā, tas vēl nepilnīgs | F4 (mans izsaukuma signāls) |
| kursors kontrolnumurā, tas pilnīgs (arī tikai piedāvāts) | F2 (kontrolnumurs) un ieraksta |
| Ctrl+Enter ar pilnīgu kontrolnumuru | F2 (kontrolnumurs) un ieraksta, no jebkura lauka |

Kad stacija jums atbild, pārejiet uz kontrolnumuru ar atstarpi vai Tab. Tātad pēc atbildes tālāk tiek iets tikai tad, ja to izlemjat jūs, un programmas piedāvāts kontrolnumurs pats neko neieraksta.

**VFO pagriezts S&P režīmā** (tikai ĪV). Ja aizejat no ierakstītas, bet vēl nesauktas stacijas, izsaukuma signāls tiek izņemts no lauka, lai jūs neierakstītu staciju citas stacijas frekvencē. Tā paliek band map, kur bija, ar blāvu atzīmi «non chiamata» (nav saukta). Ja kontrolnumurs jau ir ierakstīts, nekas netiek aiztikts. To izslēdz ar **Cambio di stazione in S&P** (Stacijas maiņa S&P) (15. nodaļa).

**Kad QSO nonāk žurnālā.** QSO tiek ierakstīts tad, kad noslēdzošais ziņojums tiešām sāk iet ēterā. Ja tas nesākas (raiduztvērējs vai ports atvienots, PTT nav gatavs, raidīšana nav atļauta, Esc pirms sākuma), lauki paliek aizpildīti un redzams «⚠ … non registrato, il messaggio non è partito» (⚠ … nav ierakstīts, ziņojums netika raidīts): nospiediet Enter vēlreiz vai **Ctrl+Enter**, lai ierakstītu tik un tā. Ja Esc nospiež, kad ziņojums jau ir ēterā, QSO ir žurnālā, un programma to paziņo. Ja nav ko raidīt, ieraksta uzreiz.

Telefonijā F5 + F2 ir divi balss ziņojumi viens pēc otra, ar ieslēgtu PTT.

**LOC? un NR?** Telefonijā, ja ziņojumam nav WAV faila vai neviena taustiņa nosaukums nav «NR?», nekas netiek raidīts, un brīdinājums liek to pajautāt balsī: «Manca il numero: chiedilo a voce» (Trūkst numura; prasiet balsī). Lai to prasītu programma, izvēlieties WAV failu un tā etiķetē ierakstiet `NR?`. CW un RTTY režīmā tiek sūtīts AGN, ja ziņojums «LOC?» ir tukšs vai nevienam taustiņam nav «NR?». Lai vienmēr būtu AGN, izslēdziet **Manca un pezzo** (Trūkst vienas daļas) (15. nodaļa).

**CT/QARTest stils**: Enter ieraksta QSO, kad kontrolnumurs ir pilnīgs; Ins = viņa izsaukuma signāls un kontrolnumurs; + (arī ciparu tastatūras) = F3 (TU) un ierakstīt. Ja kāda lauka trūkst: «⚠ manca …: QSO non registrato» (⚠ trūkst: …. QSO nav ierakstīts).

Taustiņš **Ins** sūta «viņa izsaukuma signāls + kontrolnumurs» arī ESM režīmā.

**«NR?» pēc ierakstīšanas.** Kad izsaukuma signāla lauks ir tukšs, F2, Ins un pārējie ziņojumi ar kārtas numuru atkārto pēdējā ierakstītā QSO kontrolnumuru ar tā numuru (F1 un F3 – ne). Telefonijā apakšējā josla rāda numuru, kas jāatkārto balsī: «Ripeto 123 a …» (Atkārtot 123 stacijai …).

### Gaidošie izsaukuma signāli (Alt+A)

Esat RUN režīmā, un jūs sauc divas stacijas: ierakstiet pirmo izsaukuma signālu un nospiediet **Alt+A** (vai **Modifica › Metti in attesa il nominativo scritto** (Rediģēt › Ielikt gaidīšanā ierakstīto izsaukuma signālu)). Izsaukuma signāls nonāk rindā «In attesa» (Gaida), lauks atbrīvojas, un jūs strādājat ar otru. Kad QSO ierakstīts, pirmais gaidošais **pats nonāk laukā**: nekas netiek raidīts, atbildat jūs ar Enter. Darbojas CW, SSB un RTTY; CW un RTTY režīmā var arī veikt **Ctrl + klikšķi** uz izsaukuma signāla uztvertajā tekstā.

- **Klikšķis** uz gaidoša izsaukuma signāla: uzreiz laukā; **labais klikšķis**: noņemt. Krāsas ir tādas pašas kā band map.
- Jau nostrādātās stacijas tiek pievienotas ar brīdinājumu; ja **Lavora i doppi in RUN** (Strādāt ar atkārtotajiem RUN režīmā) ir izslēgts (15. nodaļa), tās netiek pievienotas.
- Ja šīs stacijas kontrolnumurs jau ir ierakstīts, izsaukuma signāls paliek laukā.
- Rinda iztukšojas, ja maināt režīmu, pārvietojaties par vairāk nekā 1 kHz vai pārejat uz S&P.

**Viens ziņojums.** RTTY režīmā, ja kāds gaida, Enter, kas noslēdz QSO, F3 vietā sūta vienu kopīgu ziņojumu, kas izsauc arī nākamo: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. CW režīmā tas notiek tikai tad, ja ieslēdzat **Nominativi in attesa in CW** (Gaidošie izsaukuma signāli CW) (15. nodaļa): `DL1ABC TU NOW OK2XYZ 5NN 124`. Telefonijā – nekad.

**Nepabeigts QSO VHF diapazonos.** No 50 MHz un augstāk, ja stacijai jau esat atbildējis vai kaut ko uztvēris un signāls pazūd, **Alt+A** to ieliek pie QSO **Da finire** (Nepabeigtie) zem laukiem. S&P režīmā tā tur nonāk vienmēr. Numurs atkal ir brīvs: ja stacija izsauc vēlreiz, tā saņems jaunu.

- **Klikšķis** uz izsaukuma signāla: frekvence, režīms un viss uztvertais atgriežas savās vietās, arī tās daļas, ko programma nebija sapratusi.
- **Labais klikšķis**: **Gira l'antenna a …°** (Pagriezt antenu uz …°), toreizējā virzienā, vai **Togli dall'elenco** (Noņemt no saraksta). Antena griežas tikai no šejienes.
- Redzami ir seši; pārējie ir zem **altri … ▾** (vēl … ▾).
- Saraksts saglabājas arī tad, ja aizverat programmu. Stacija no tā pazūd, kad ierakstāt QSO šajā diapazonā, arī ar izlabotu izsaukuma signālu; ja šo ierakstu atsaucat, tā atgriežas sarakstā, kamēr žurnāls paliek atvērts. IAC grupā katrs redz savas stacijas.

### Pārbaudes pirms ierakstīšanas

Pirms ierakstīšanas programma pārbauda laukus:

| Lauks | Pārbaude |
|---|---|
| Lokators | 6 rakstzīmes (vai 8; 4, kur nolikums to atļauj), derīgs |
| 4 rakstzīmju kvadrāts | derīgs, ja sacensībās vajadzīgs kvadrāts (piem., JN61); ja vajadzīgas 6 rakstzīmes, QSO ieraksta tikai ar Ctrl+Enter un tas dod 0 punktu, līdz to papildināt. 50 MHz diapazonā stacijām ārpus 1. reģiona pietiek ar 4 |
| Kārtas numurs | tikai cipari, ne vairāk kā 5 |
| CQ zona | 1–40 |
| ITU zona | 1–90 (IARU HF sacensībās arī asociācijas saīsinājums) |
| Lauks ar sarakstu | vērtība ir atļauto vērtību sarakstā (provinces, štati, sekcijas…) |

UBA sacensībās (UBA DX, PSK63, Spring, ON Contest) **UBA sekcija, kas nav sarakstā**, nebloķē: QSO tiek ierakstīts tā, kā rakstīts, un zem laukiem parādās «⚠ sezione … non in elenco — accettata come scritta» (sekcija … nav sarakstā — pieņemta, kā rakstīta); QSO nonāk arī pārskatāmo QSO sarakstā (File › Verifica del regolamento (Fails › Nolikuma pārbaude)). «XXX» (nebiedri) ir sarakstā: brīdinājuma nav, bet UBA DX tas neskaitās kā reizinātājs. Beļģijas speciālie izsaukuma signāli (OR, OS, OQ, OP0…) skaitās kā atsevišķs prefikss, aprēķināts kā WPX (OR50UBA → OR50, OS0S → OS0).

Tas pats attiecas uz štatiem, provincēm un sekcijām ARRL sacensībās (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day un QSO party: saīsinājumu, kura nav sarakstā, ieraksta tā, kā uzrakstīts, ar brīdinājumu, bet tas **nedod reizinātāju**, līdz to izlabojat. Saīsinājumi, kas apzīmē vienu un to pašu vietu, skaitās kā viens: PQ un QC, PEI un PE, NWT un NT, un gandrīz visur NL un NF.

Ja lauks nav derīgs, QSO netiek ierakstīts: ziņojums norāda, kas nav kārtībā, un fokuss pāriet uz lauku. **Ctrl+Enter** ieraksta tik un tā.

Ja **kontrolnumurs ir nepilnīgs**, ar Ctrl+Enter atveras logs «QSO incompleto» (Nepilnīgs QSO): tas pasaka, kā trūkst un ka šādā veidā QSO dod 0 punktu. **Salvalo lo stesso (S)** (Tomēr saglabāt (S)) ieliek to žurnālā ar «(da completare)» (jāpapildina), **Non salvarlo (N)** (Nesaglabāt (N)) to atmet, Esc atgriež laukos. Sadaļā **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Iestatījumi › Raiduztvērējs, manipulators un audio… › Nepilnīgs QSO) varat izvēlēties **Salva e consuma il numero** (Saglabāt un izlietot numuru): tad tas tiek saglabāts uzreiz, bez jautājumiem. Nevienā no šiem gadījumiem nekas netiek raidīts. Papildināms QSO nepadara par atkārtotu vēlāk veikto derīgo; kad to papildina, tas atgūst punktus.

**Šaubīgs izsaukuma signāls.** Ja izsaukuma signāla nav datubāzēs, bet ir līdzīgs, tiklīdz pārtraucat rakstīt (vai izejat no lauka), zem laukiem parādās «… non è nel database; forse …» (… nav datubāzē; varbūt …). Tas ir tikai brīdinājums: Enter tas neaptur.

**Nezināma valsts un portatīvās stacijas.** Zem laukiem var parādīties arī «paese sconosciuto: controlla il nominativo» (nezināma valsts: pārbaudiet izsaukuma signālu), ja cty.dat to neatpazīst, un «già collegato come IK1ABC alle 12:34» (jau strādāts kā IK1ABC plkst. 12:34), ja stacija jau ir žurnālā ar vai bez /P, /QRP, /M vai /A. Tos izslēdz sadaļā **Tasto Invio** (Enter taustiņš) (15. nodaļa).

Tālāk ir **maigie brīdinājumi**, kas prasa otru Enter:

- lokators atšķiras no šim izsaukuma signālam zināmā (ārpus VHF sacensībām; VHF skatīt zemāk);
- kārtas numurs daudz lielāks nekā pēdējās divās stundās saņemtie (vajadzīgi vismaz 10 QSO);
- frekvence ārpus visiem diapazoniem («… kHz è fuori da ogni banda: nel log andrebbe nei …» (… kHz ir ārpus visiem diapazoniem: žurnālā tas nonāktu diapazonā …)).
- neiespējams raports (piem., 95);
- nepabeigts izsaukuma signāls (piem., «IK8?»);

- IOTA: atsauce, kuras nav sarakstā, kas pieder citai DXCC valstij nekā izsaukuma signāls vai atšķiras no tās, kas zināma šim izsaukuma signālam (no žurnāla, call history, klastera spota vai valsts).

Pēc pirmā Enter parādās brīdinājums (dzeltenā krāsā, ar «Invio di nuovo per registrare», vēlreiz Enter, lai ierakstītu); pēc otrā Enter QSO tiek ierakstīts.

**VHF sacensības: lokators jāapstiprina.** Sacensībās ar lokatoru apmaiņu (no 50 MHz uz augšu), ja saņemtais lokators nesakrīt ar iepriekšējā QSO ar to pašu staciju šajā žurnālā, call history vai datubāzu (MasterVHF.dta, CALL3, EME/GHz, vhf.csv) lokatoru, pirms ierakstīšanas parādās īss jautājums, piemēram, «JN61FW atteso (call history): registro JN61FX?» (gaidīts JN61FW (call history): ierakstīt JN61FX?). **Enter** = Jā, QSO tiek ierakstīts ar rakstīto lokatoru; **Esc** = Nē, atgriežas lokatora laukā, lai to izlabotu. Ja stacija ir zināma vairākos kvadrātos un rakstītais lokators ir viens no tiem, nekas netiek jautāts. Neparasti attālumi sakaru laikā netiek atzīmēti, tikai nolikuma pārbaudē.

**Lokators un valsts.** Ja šajā kvadrātā nav zināma neviena šīs valsts stacija, zem laukiem parādās, piemēram, «JN41: qui non si conoscono stazioni DL» (JN41: šeit nav zināmas stacijas DL). Enter tas neaptur; sacensībās caur Mēnesi šā brīdinājuma nav.

**Nekad nedzirdēts lokators.** Ja ierakstāt QSO, kamēr lokators vēl ir pelēks, tātad programmas piedāvāts, QSO paliek atzīmēts ar «(loc. non confermato)» (lok. nav apstiprināts). Lai to apstiprinātu, pirms ierakstīšanas izejiet cauri laukam ar atstarpi, Tab vai Enter; vēlāk izmantojiet **Locatore confermato** (Lokators apstiprināts; Ctrl+labais klikšķis uz QSO) vai noņemiet atzīmi logā **Modifica QSO** (QSO labošana). Atzīme paliek jūsu žurnālā: iesūtāmajos failos tā nenonāk.

### IOTA: grupa un reizinātājs otrā režīmā

Sacensībās ar IOTA lauku (RSGB IOTA):

- kad laukā ir atsauce, pirmajā rindā zem laukiem parādās **atsauce · grupas nosaukums** (piem., «EU-017 · Eolie (Aeolian) Islands»); IOTA sarakstam jābūt mapē `dati` (2. nodaļa);
- pēc izsaukuma signāla ievadīšanas tukšais IOTA lauks pats aizpildās ar gaidāmo atsauci: vispirms no sacensību žurnāla, tad no call history, tad no pēdējā klastera spota ar atsauci komentārā, visbeidzot no DXCC valsts, ja tā atbilst vienai vienīgai IOTA grupai (piem., G = EU-005). Ja to izlabojat, paliek jūsējā;
- dzeltenā krāsā brīdinājumi: neeksistējoša atsauce, citas DXCC valsts atsauce, atšķiras no gaidāmās;
- sacensībās, kurās viens un tas pats reizinātājs tiek skaitīts pa diapazoniem **un pa režīmiem** (IOTA: CW un SSB), ja atsauce nostrādāta vienā režīmā, bet ne otrā, parādās, piemēram, «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 nostrādāta CW 20 m, trūkst SSB): ir laiks lūgt QSY uz telefoniju vai atcerēties to, kad stacija pāriet uz SSB.

### Komandas izsaukuma signāla laukā

Ierakstiet un nospiediet Enter:

| Rakstāt | Kas notiek |
|---|---|
| frekvence kHz (piem., `14025.3`) | QSY uz šo frekvenci |
| frekvence zem 1000 (piem., `025.3`) | QSY tajā pašā diapazonā: pašreizējie MHz tiek saglabāti |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | režīma maiņa |

### Atkārtotie, reizinātāji un rezultāts

Rezultāts tiek pārrēķināts automātiski pēc katra QSO, labojuma vai dzēšanas. Atkārtotie paliek žurnālā ar «(dupe)» un ir nulles vērti.

**/MM stacijas CQ WW sacensībās (CW, SSB un RTTY).** Jūras mobilajām stacijām nav valsts: tās skaitās tikai kā zonas reizinātājs, nekad kā valsts, bez brīdinājumiem. Zona ir tā, ko saņemat (mājas izsaukuma signāla zona netiek piedāvāta un netiek salīdzināta ar cty.dat); punktus skaita pēc šīs zonas kontinenta (I2XYZ/MM 15. zonā itālim ir 1 punkta vērts, nevis nulle kā tā pati valsts). Zonas, kas atrodas divos kontinentos (20, 28, 40), un /MM bez zonas skaitās kā cits kontinents. WPX sacensībās /MM nemaina prefiksu. Nosūtāmais kārtas numurs ir lielākais jau nosūtītais + 1, tāpēc pēc dzēšanas tas neatkārtojas. Vai tas ir vienots vai katrā diapazonā sākas no 001, nosaka sacensību nolikums (IARU R1 VHF/UHF/µW un gandrīz visas VHF sacensības ar km: pa diapazoniem; Field Day di Ferragosto: vienots). Dažās sacensībās tas ir atkarīgs no **kategorijas**: CQ WPX multi-two un multi-multi, ARI DX un Russian DX multi-multi, OK-OM DX multi-two un Trans-Tasman multi-multi tas katrā diapazonā sākas no 001, pārējās kategorijās ir vienots. Izvēli var izlasīt **Impostazioni › Dati e categoria di questo contest** (Iestatījumi › Šo sacensību dati un kategorija), rindā «Progressivo» (Kārtas numurs).

### Žurnāla labošana

| Darbība | Kā |
|---|---|
| QSO labošana | dubultklikšķis uz rindas vai **Modifica › Modifica QSO selezionato (o l'ultimo)** (Rediģēt › Labot atlasīto (vai pēdējo) QSO) |
| QSO dzēšana | Del uz rindas vai **Modifica › Cancella QSO selezionato** (Rediģēt › Dzēst atlasīto QSO); programma prasa apstiprinājumu |
| Pēdējās izmaiņas atsaukšana | **Ctrl+Shift+Z** vai **Modifica › Annulla ultima modifica al log** (Rediģēt › Atsaukt pēdējo žurnāla izmaiņu) |
| Ievades rindas notīrīšana | **Alt+W** |
| Pareizās valsts piešķiršana izsaukuma signālam | Ctrl+labais klikšķis uz QSO žurnālā, **… è di…** (… pieder…) |

**Pirms dzēšanas** logs parāda, kurš QSO tas ir un ko zaudējat (reizinātājus un punktus): **Cancella (C)** (Dzēst (C)), **Non contare, X-QSO (N)** (Neskaitīt, X-QSO (N)), **Annulla (A)** (Atcelt (A)). Enter un Esc atceļ. Jautājumu izslēdz ar **Modifica › Chiedi prima di cancellare** (Rediģēt › Jautāt pirms dzēšanas).

Logs **Modifica QSO** (QSO labošana):

| Lodziņš | Ko dara |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (UTC laiks) | QSO laiks |
| Frequenza (Frekvence) | kHz (14025.0) vai MHz (14.025); diapazons tiek pārrēķināts pēc frekvences |
| Modo (Režīms) | QSO režīms; pārejot no CW uz SSB, noklusējuma raporti 599 kļūst par 59 un otrādi, arī nosūtītajā kontrolnumurā |
| Nominativo (Izsaukuma signāls) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Saņemts: RST, Saņemts: Lokators, …) | pa laukam katram sacensību kontrolnumura elementam (kā atsevišķie ADIF lauki: RST_RCVD, SRX, GRIDSQUARE…); ja QSO ir papildu vērtības, parādās **Ricevuto: altro** (Saņemts: cits) |
| RST inviato (Nosūtītais RST) | ja to maināt un neaiztiekat nosūtīto kontrolnumuru, atjaunojas arī kontrolnumurs (RST_SENT ADIF failā) |
| Progressivo inviato (Nosūtītais kārtas numurs) | ja maināt numuru un neaiztiekat nosūtīto kontrolnumuru, tiek atjaunināts arī kontrolnumurs |
| Scambio inviato (Nosūtītais kontrolnumurs) | kā tas redzams Cabrillo (piem., 599 015) |
| Trasmettitore (Raidītājs) | tikai kategorijās ar diviem signāliem: kas veica QSO, TX1 vai TX2 (run vai mult); tā ir pēdējā Cabrillo kolonna |
| Registrato col CAT perso (Ierakstīts bez CAT) | tikai šādos QSO: noņemiet atzīmi, kad esat pārbaudījis diapazonu un frekvenci |
| Locatore non confermato (Neapstiprināts lokators) | tikai šādos QSO: noņemiet atzīmi, ja lokatoru tiešām esat dzirdējis; mainot lokatoru, tā pazūd pati |

Tiek labota kopija: QSO žurnālā mainās tikai ar OK. Ja laiks, frekvence vai kārtas numurs nav derīgs, logs paliek atvērts un pasaka, kas nav kārtībā; neiespējamu vērtību (82. zona, neesoša province) var paturēt ar **Salva lo stesso** (Tomēr saglabāt). Atsaukšana attiecas uz ierakstiem, labojumiem un dzēšanām, kas veikti kopš žurnāla atvēršanas; kopā saglabātu QTC sēriju noņem ar vienu reizi, un tāpat arī importu. Vairāku operatoru režīmā tā atsauc tikai šajā datorā paveikto un nonāk arī pārējās darbvietās. **Non contare (X-QSO)** (Neskaitīt): izvēles rūtiņa labošanas logā (labais klikšķis uz rindas) vai izvēlnes Modifica punkts atstāj QSO žurnālā ar 0 punktiem un bez reizinātājiem; rindā redzams «(non conta)», un Cabrillo failā tas ir `X-QSO:`, tāpēc korespondents nekļūst par «nav žurnālā». Ar staciju var strādāt vēlreiz. Arī importēta Cabrillo `X-QSO:` rindas netiek skaitītas. EDI failos tas ir rinda `ERROR`: 0 punktu, paliek laiks un jūsu nosūtītais numurs.

**Šis izsaukuma signāls pieder…** Ja cty.dat stacijai piešķir nepareizu valsti (ekspedīcija, speciāls izsaukuma signāls), labais klikšķis uz spota un **… è di…** (… pieder…) vai Ctrl+labais klikšķis uz QSO žurnālā: atrodiet valsti un, ja vajag, ierakstiet CQ un ITU zonu. Tas attiecas arī uz /P, /M un /QRP un uz visām sacensībām; punkti un reizinātāji tiek pārrēķināti uzreiz. Ar **Togli l'eccezione** (Noņemt izņēmumu) atkal ir tā, kā cty.dat.

### Darbības stundas un pārtraukumi (Ctrl+O)

Daudzi nolikumi ierobežo viena operatora darbības stundas: CQ WPX 36 stundas no 48, WAE 36 no 48, ARRL 10 m 36 no 48, Sweepstakes 24 no 30 (visām stacijām), ARRL RTTY Roundup 24 no 30 ar ne vairāk kā diviem pārtraukumiem, NAQP 10 no 12, IOTA 12 no 24 12 stundu kategorijā, CQ WW un WPX «Classic» 24 no 48, VHF «6 stundas» ne vairāk kā divos periodos. CQ WW, ARRL DX un IARU HF ierobežojumu nav. **Visualizza › Ore di attività e pause** (Skats › Darbības stundas un pārtraukumi) (Ctrl+O) rāda kategorijai, kas izvēlēta *Dati e categoria di questo contest* (Šo sacensību dati un kategorija):

- noteikumus: maksimālās stundas, minimālo pārtraukumu, maksimālo pārtraukumu vai periodu skaitu, 10 minūšu noteikumu un diapazona maiņas stundā multi kategorijās, ar avotu nolikumā (vēl neapstiprināti ierobežojumi atzīmēti kā pagaidu);
- lieliem cipariem izlietotās stundas, atlikušās (zaļā, oranžā zem 30 minūtēm, sarkanā, kad tās beigušās), notiekošo pārtraukumu un cik daudz pārtraukuma jums vēl jāietur, lai izturētu līdz beigām;
- sacensību laika joslu: darbība zilā, derīgi pārtraukumi zaļā, pārāk īsi robi (kas skaitās kā darbība) oranžā, deklarētie pārtraukumi virs joslas, «tagad» sarkanā;
- posmu bez QSO sarakstu: kuri skaitās pārtraukums un kuri ne;
- padomus: cikos beigsies stundas, ja strādājat bez apstāšanās, cik pārtraukumu atlicis, diennakts stundas ar līdz šim vismazāk QSO (labākās apstāties).

**Kā tās skaita.** Kā to dara žurnālu pārbaudītāji, katra minūte ar vismaz vienu QSO (vai QTC WAE sacensībās) ir darbība; minūšu virkne bez QSO ir derīgs pārtraukums tikai tad, ja sasniedz minimālo ilgumu, citādi tā skaitās kā darbība. Tāpēc starp diviem QSO atstājiet par vienu minūti vairāk nekā minimums: 60 minūšu pārtraukumam pēc QSO plkst. 12:00 nākamais plkst. 13:01 vai vēlāk (12:00 → 13:00 atstāj tikai 59 brīvas minūtes). Laiks pirms pirmā QSO un pēc pēdējā ir pārtraukums; Stew Perry sacensībās arī šīs minūtes skaitās kā darbība, ja robs ir īsāks par 30 minūtēm. ARRL RTTY Roundup derīgi ir tikai divi garākie pārtraukumi. Ja pārsniedzat ierobežojumu, programma pasaka, no kura laika un cik QSO var netikt ieskaitīti (daudzi nolikumi skaita tikai pirmās stundas). Tas ir tikai brīdinājums, izņemot VHF 6 stundu kategorijas (skat. zemāk): varat turpināt ierakstīt, un liekie QSO paliek žurnālā un rezultātā (arī Sweepstakes, 24 stundas no 30): lemj žurnālu pārbaudītājs.

**VHF 6 stundu kategorijas** (Trofeo ARI 59 un 60, Marconi 59, IARU 6H un līdzīgas). Skaitīšana sākas no pirmā QSO, un to nevar izvēlēties: derīgs ir pirmais pietiekami garais pārtraukums, mērot no viena QSO līdz nākamajam. Šeit pēc 6 stundām veiktie QSO paliek žurnālā, bet dod 0 punktu. Marconi sacensībās 6 stundas ir nepārtrauktas, ieskaitot pārtraukumus. Kur stundas skaita katram diapazonam atsevišķi (Trofeo ARI, Marconi, IARU 6H), arī logs un brīdinājumi katru diapazonu skaita atsevišķi: logs rāda izmantoto diapazonu vai pēdējā QSO diapazonu un uzraksta, kurš tas ir. Nolikuma pārbaudē diapazons ir rindas sākumā, piem., «2 m: …».

**Classic rezultāts.** Ja kategorijā ir papildkategorija CLASSIC (CQ WW, CQ WPX), zem rezultāta parādās «Classic (prime 24 h di attività)» (Classic (pirmās 24 darbības stundas)) ar tikai pirmo 24 darbības stundu rezultātu, skaitītu kā iepriekš ar vismaz 60 minūšu pārtraukumiem: nolikums nosaka, ka, ja žurnālā to ir vairāk, skaitās tikai pirmās 24. Ja tās esat pārsniedzis, rinda norāda, no kura laika QSO neskaitās Classic; parastais rezultāts paliek visa žurnāla. Tā pati rinda ir kopsavilkumā un nolikuma pārbaudē.

**FT4 Field Day, 12 stundu kategorijas.** Laukā «Laiks» izvēlieties 12-HOURS: programma pati ieskaita 12 UTC stundas ar visvairāk punktiem, arī ja tās nav pēc kārtas; blakus rezultātam redzams, piemēram, «(12/20 h)».

**Deklarētie pārtraukumi.** «Inizio pausa» (Pārtraukuma sākums) un «Fine pausa» (Pārtraukuma beigas) atzīmē pārtraukumu, ko ieturat pašlaik; «Aggiungi pausa…» (Pievienot pārtraukumu…) ievada to manuāli (`gg/mm hh:mm - gg/mm hh:mm`, arī tikai `hh:mm - hh:mm`, ar piezīmi aiz semikola). Programma pasaka, vai tas ir derīgs, pārāk īss vai tajā ir QSO. Vienmēr skaitās žurnāla minūtes bez QSO: pārtraukuma deklarēšana ļauj tam sekot. Sacensību sākumu nosaka no nolikuma un pirmā QSO; ar «Cambia inizio…» (Mainīt sākumu…) to izvēlaties paši. Sacensībās, kas notiek kārtās vai vakaros, manuāli ierakstītais sākums attiecas tikai uz savu kārtu – tās dienas kārtu ar tuvāko laiku: pārējie diapazoni un pārējie vakari patur savu laiku. **Izmēģinājuma QSO.** Sākuma laikā, ja žurnālā ir maz QSO (ne vairāk par 30), kas veikti iepriekšējās trīs stundās, programma jautā, vai tos arhivēt un sākt no 001; pilna žurnāla kopija paliek žurnālu mapē, failā `.prova-….yalog`. Logs nepārņem fokusu, tāpēc varat turpināt rakstīt. Ja nolikumā laiks nav norādīts, jautājums parādās tikai pēc tā izvēles ar «Cambia inizio…».

**Notiek pārtraukums.** Sacensībās ar stundu ierobežojumu pēc 10 minūtēm bez QSO blakus pulkstenim parādās, piemēram, «Pausa 0:42, valida alle 04:01» (Pārtraukums 0:42, derīgs no 04:01); kad tas kļūst derīgs, uzraksts ir «già valida» (jau derīgs). Ja atsākat pēdējās 20 minūtēs, pirms tas kļūst derīgs, un šis pārtraukums jums ir vajadzīgs, programma brīdina un komanda netiek izpildīta: atkārtojiet to, lai atsāktu, Esc – lai paliktu pārtraukumā. Ja jau saucat, tā neko neprasa.

**Laiks diapazonā.** Ja jūsu kategorijā ir 10 minūšu noteikums vai maksimālais maiņu skaits stundā, blakus pulkstenim redzams «20 m: libero alle 14:13» (20 m: brīvs no 14:13) un «cambi 9/10» (maiņas 9/10): tas attiecas arī uz viena operatora kategorijām (piemēram, EUHFC, kur skaitās arī režīma maiņa). Oranžs nozīmē, ka esat uz robežas, sarkans – ka QSO šobrīd pārkāptu noteikumu; ja pārejat pārāk agri, brīdinājums pasaka iemeslu. Ar vienu datoru raidīšana netiek bloķēta; ar vairākām darbvietām tīklā – tiek, izņemot mikrofonu (12. nodaļa, **TX VIETATO** (TX AIZLIEGTS)).

Abus skaitītājus un to brīdinājumus izslēdz darbības stundu logā (Ctrl+O).

**CQ Bande Basse Italia, 160 m.** Nolikums atļauj ne vairāk kā 10 minūtes no pirmā QSO 160 m diapazonā, tad 10 minūšu pauzi; QSO citā diapazonā noslēdz sesiju. Blakus pulkstenim ir atpakaļskaitīšana («160 m: līdz 18:42» vai «160 m: pauze līdz 18:53») ar brīdinājumu 2 minūtes pirms beigām. QSO pauzes laikā var reģistrēt, bet programma brīdina; tā to paziņo arī tad, ja pārejat uz 160 m, pirms pauze ir beigusies. Saņemto MDXC numuru raksta trešajā laukā: tas dod 10 punktus (20 par IQ un IY).

Kad atlikušas 30 un 10 darbības minūtes un kad tās beigušās, apakšējā joslā parādās brīdinājums (izslēdzams tajā pašā logā).

**Dators nomodā.** Sacensību laikā, kad žurnāls ir atvērts, dators nepāriet miega režīmā un ekrāns paliek ieslēgts; kad sacensības beigušās vai programma aizvērta, viss atkal ir kā iepriekš. Pēc noklusējuma tas ir ieslēgts, un to izslēdz šajā logā. Linux sistēmā vajadzīgs `systemd-inhibit`, Mac – `caffeinate`, parasti tie jau ir; Linux un Mac sistēmās tas vēl nav izmēģināts.

**Pulkstenis.** Palaišanas brīdī un pēc tam ik stundu programma vaicā laiku NTP serverim (pool.ntp.org, pēc tam time.google.com) un brīdina, ja datora pulkstenis kļūdās vairāk nekā par 2 sekundēm, norādot par cik: sinhronizējiet laiku operētājsistēmā, vislabāk pirms sacensībām, jo QSO laiki nāk no datora. Datora laiks netiek mainīts. Pārbaudi izslēdz vai uzreiz atkārto darbības stundu logā; ja nav tīkla vai UDP ports 123 ir slēgts, programma to paziņo vienu reizi: salīdziniet laiku paši.

### Nolikuma pārbaude un pārskatāmie QSO

**File › Verifica del regolamento** (Fails › Nolikuma pārbaude) pārbauda žurnālu pirms nosūtīšanas: kategoriju, kontrolnumurā nosūtīto jaudu virs kategorijas maksimuma (ARRL DX ārpus W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Nosūtītā jauda 1000 W, kategorija LOW (maks. 100 W))), neatļautus vai ārpus segmenta QSO, darbības stundas un pārtraukumus, Classic rezultātu, ja deklarēts, 10 minūšu noteikumu un diapazonu maiņas (skaitītas katram raidītājam un, kur nolikums to nosaka, arī pa režīmiem), kārtas numurus, kas nepieaug, kur un kad sūtīt žurnālu. Zem tā ir **QSO da rivedere** (pārskatāmo QSO) saraksts, pa vienam rindā ar iemeslu:

- izsaukuma signāls, kas nav MASTER.SCP (/P, /MM un līdzīgiem derīgs ir arī mājas izsaukuma signāls): «unico, non in MASTER.SCP» (unikāls, nav MASTER.SCP), ja to nostrādājāt tikai vienreiz, citādi – cik reizes;
- bez ielādēta MASTER.SCP – visi unikālie izsaukuma signāli;
- CQ vai ITU zona, kas atšķiras no gaidītās: no call history vai no cty.dat valstīs ar vienu zonu (ASV, Kanādai, Āzijas Krievijai, Austrālijai, Brazīlijai un citām valstīm ar vairākām zonām tikai no call history). CQ WW /MM stacijas netiek salīdzinātas.
- VHF sacensības (izņemot caur Mēnesi): attālums virs ticamā maksimuma diapazonam un režīmam, «spesso un locatore copiato male» (bieži nepareizi pārrakstīts lokators). Maksimumi telefonijā un CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 un 9 cm 1000, 6 un 3 cm 900, 24 GHz 600, milimetru viļņi 400–200; ar FT8/FT4 un meteoru izkliedi (MSK144, JT6M, FSK441) nedaudz vairāk (2 m: 2500 un 2400 km). 6 m (Es, F2) netiek pārbaudīti.
- ARRL 160 m: ARRL/RAC sekcija, kas nesakrīt ar izsaukuma signāla apgabalu (piem., W1ABC, kas pārraida STX; KH6 = PAC, KL7 = AK, KP4 = PR vai VI, VE3 = ONE/ONN/ONS/GH). QSO laikā tas pats brīdinājums parādās zem laukiem («— accettata come scritta» (pieņemta, kā rakstīta)), un QSO tiek ierakstīts, kāds tas ir: ASV drīkst strādāt ārpus sava apgabala, pārnēsājamais «W1ABC/5» skaitās 5. apgabalam.
- ārpus saraksta pieņemta vērtība (piem., «sezione QQQ non in elenco» (sekcija QQQ nav sarakstā) vai SP DX RTTY powiats, kas nav oficiālajā sarakstā);
- QSO, kas ierakstīts, kamēr CAT bija zudis: «controlla banda e frequenza» (pārbaudiet diapazonu un frekvenci);
- QSO, kas vairāku operatoru režīmā veikts, kamēr noteikums aizliedza raidīt: «controlla i cambi di banda» (pārbaudiet diapazona maiņas) (12. nodaļa);
- režīms, ko sacensības neparedz: 0 punktu;
- diapazons vai režīms šajā diapazonā, ko nolikums nepieļauj;
- papildināmie QSO ar norādi, kā trūkst, un pēc sacensību beigām veiktie QSO;
- neapstiprināts lokators un lokators, kas nesakrīt ar valsti;
- neiespējams raports un nepilnīgs izsaukuma signāls;
- nezināma valsts un viena un tā pati stacija, strādāta ar un bez /P, /QRP, /M vai /A;
- zona, province, sekcija, sala vai lokators, kas atšķiras no tiem, ko tā pati stacija sūtījusi pārējos QSO: «Zona 04, negli altri QSO 05» (zona 04, pārējos QSO 05);
- tikai vienreiz nostrādāts izsaukuma signāls, gandrīz tāds pats kā vairākkārt sasniegts: «simile a K5ZD, collegato 3 volte» (līdzīgs K5ZD, sakari: 3).

**ARRL 10 m, jaukts kontrolnumurs.** W/VE un XE (arī KH6 un KL7) pārraida štatu vai provinci, DX – kārtas numuru. Ja DX pārraida saīsinājumu vai W/VE/XE – skaitli, QSO tiek ierakstīts tā, kā rakstīts, ar nebloķējošu brīdinājumu zem laukiem («… — accettato come scritto» (pieņemts, kā rakstīts)); nolikuma pārbaude norāda, cik to ir. QSO ir savu punktu vērts; skaitlis štata vietā reizinātāju nedod, savukārt DX reizinātājs jebkurā gadījumā nāk no izsaukuma signāla.

**WAE QTC.** Pārbaude un Cabrillo kontrole pasaka arī, vai kāds jūsu nosūtītais QTC atšķiras no QSO, kāds tas tagad ir žurnālā («mandato «0648 DL1ABC 12», nel log adesso «0648 DL1ABD 12»» (nosūtīts «0648 DL1ABC 12», žurnālā tagad «0648 DL1ABD 12»)), vai arī šā QSO vairs nav. Failā paliek QTC tāds, kāds tas tiešām tika nosūtīts.

**Dubultklikšķis** uz rindas atver **Modifica QSO** (QSO labošana); pēc OK saraksts atjaunojas. Pareizie izsaukuma signāli paliek, kādi ir: saraksts kalpo to atkārtotai pārbaudei, tas neko nenoņem.

WAE sacensībās seko **QTC da rivedere** (pārskatāmo QTC) saraksts, viena rinda katrai sērijai: laiks ārpus sacensību perioda; uztvertās rindas izsaukuma signāls, kas nav MASTER.SCP (ja ielādēts); nepilnīga sērija (mazāk rindu, nekā norādīts «n/m») vai rinda bez laika, izsaukuma signāla vai numura; savu sēriju numerācija izlaista, atkārtota vai atpakaļgaitā, un tās pašas stacijas sērija saņemta divreiz; vairāk nekā 10 QTC ar to pašu staciju; QSO, kas paziņots pašai stacijai; QTC neatļautā virzienā (EU-EU vai DX-DX CW/SSB režīmā).

## 6. Makro F1–F12

Taustiņi F1–F12 (vai pogas ievades rindas labajā pusē) sūta pašreizējā režīma makro: CW, RTTY (arī PSK un citiem digitālajiem režīmiem) vai balss ziņojumu SSB, FM un AM režīmā. Uz pogas redzama makro etiķete.

**Labais klikšķis uz pogas**: atveras neliels logs ar šī taustiņa ziņojumu izmantotajā režīmā un komplektā; **Tutte le macro…** (Visi makro…) atver pilno logu.

**Atšķirīgi ziņojumi S&P režīmā.** Katram taustiņam var būt savs ziņojums S&P režīmam – CW, RTTY un telefonijā. Tas nav obligāts: ja tas ir tukšs, S&P režīmā der RUN ziņojums, un pēc noklusējuma visi ir tukši. Lai to ierakstītu, pārejiet uz S&P un veiciet labo klikšķi uz pogas: **Messaggio di RUN…** (RUN ziņojums…) atver RUN ziņojumu, **Togli la versione S&P** (Noņemt S&P versiju) atgriež kopīgo ziņojumu. Pogas ar S&P ziņojumu ir *slīprakstā*. Ja F1 S&P režīmā ir ziņojums bez «CQ» (piemēram, `QRL?`), tas neieslēdz RUN. QTC ziņojumiem ir tikai viens komplekts.

### Noklusējuma makro

| Taustiņš | CW | RTTY | SSB (etiķete) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Kontrolnumurs) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (Mans izsaukuma signāls) |
| F5 | `!` | `!` | Suo call (Viņa izsaukuma signāls) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** ir ziņojums bez taustiņa: to sūta ESM, kad trūkst tikai lokatora. CW un RTTY režīmam to raksta logā **Controlla i messaggi** (Pārbaudiet ziņojumus; skat. zemāk) vai ziņojumu logā, rindā **ESM: manca il locatore** (ESM: trūkst lokatora); telefonijā tas ir WAV fails, ko izvēlas tur pat.

### Ziņojumu pārbaude

Katru reizi, kad sākat jaunas sacensības, pēc pamatdatiem atveras **Controlla i messaggi** (Pārbaudiet ziņojumus). Katram sacensību režīmam ir sava cilne: kreisajā pusē redzams, kā katrs ziņojums ir uzrakstīts, labajā – kā tas izies ēterā, ar izsaukuma signāla piemēru. Šeit nekas netiek raidīts.

- Problēmas ir atzīmētas ar ⚠: CQ ir tukšs vai bez jūsu izsaukuma signāla, kontrolnumurs ir tukšs vai tā trūkst, neatpazīta komanda figūriekavās, WAV fails, kura vairs nav.
- CW un RTTY tekstu labojat turpat; telefonijā **▶** atskaņo failu, bez PTT.
- Sacensībās ar lokatoru pēdējā rinda, **ESM**, ir ziņojums «LOC?».
- **Vanno bene, comincia** (Viss kārtībā, sākt; arī Enter) saglabā; **Tutte le macro…** (Visi makro…) atver pilno logu; **Chiudi senza cambiare** (Aizvērt bez izmaiņām) atstāj visu, kā bija.

### Mainīgie

| Mainīgais | Kļūst par |
|---|---|
| `*` vai `{MYCALL}` | jūsu izsaukuma signālu |
| `!` vai `{CALL}` | izsaukuma signālu laukā |
| `#` vai `{NR}` | nosūtāmo kārtas numuru (3 cipari) |
| `{EXCH}` | nosūtāmo kontrolnumuru atbilstoši sacensībām; raports ir tas, kas ierakstīts laukā **RST tx** |
| `{LOC}` | jūsu lokatoru |
| `{WIPE}` | neraida: notīra ievades rindu |
| `{SPOT}` | neraida: nosūta uz klasteri laukā esošā izsaukuma signāla spotu pašreizējā frekvencē |
| `{LOG}` | ieraksta QSO pēc ziņojuma, CW, RTTY un fonijā. Ja kontrolnumurs nepilnīgs, neraida un brīdina; ja izsaukuma signāla lauks ir tukšs, tikai nosūta ziņojumu |
| `<` un `>` (tikai CW) | ātrums +2 vai −2 WPM no šīs vietas; ziņojuma beigās atgriežas ar PgUp / PgDn izvēlētais, arī ja to pa to laiku esat mainījis |
| `{CR}` (tikai RTTY) | jauna rinda šajā vietā |

CW režīmā 599 vienmēr kļūst par 5NN; kārtas numurā nulles un deviņnieki tiek saīsināti atbilstoši **Numeri tagliati in CW** (Saīsinātie skaitļi CW; 15. nodaļa). Zonas un citi lauki vienmēr paliek cipariem: CQ WW tiek nosūtīts «5NN 15», arī tad, ja QSO kārtas numurs ir tas pats skaitlis, kas zona. ARRL DX ārpus W/VE jauda tiek nosūtīta tieši tā, kā to ierakstāt stacijas datu laukā *Potenza (W)* (Jauda (W)) («5NN 100», «5NN 1000»): nekādu automātisku 1K vai KW un nekādu saīsinātu skaitļu; ja dodat priekšroku «KW» vai «1TT», ierakstiet tos makro.

Noklusējuma makro nav `{LOG}`: lai to lietotu, ierakstiet to atvadu ziņojuma beigās, piemēram, F3 = `TU * {LOG}`. Kad ESM ir ieslēgts, QSO tik un tā tiek ierakstīts tikai vienreiz.

### Automātiska jauna rinda RTTY

Makro loga RTTY sadaļā ir **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Automātiska jauna rinda — jauna rinda pirms un pēc katra RTTY makro, ieteicams), pēc noklusējuma ieslēgts. Katrs makro sākas jaunā rindā un beidzas ar jaunu rindu, kā MMTTY un sacensību programmās: uztvērējs katru raidījumu redz atsevišķā rindā. Izslēgtā stāvoklī tiek raidīts tikai teksts, kam seko atstarpe.

### N1MM makro imports

**File › Importa › Macro N1MM (.mc)…** (Fails › Importēt › N1MM makro (.mc)…) nolasa vienu vai vairākus `.mc` failus. Tiek izmantoti abu sadaļu, RUN un S&P, taustiņi F1–F12; S&P taustiņi, kas ir vienādi ar RUN taustiņiem, netiek kopēti. Grupu nosaka šādi: fails ar WAV vai «SSB» nosaukumā → balss ziņojumi; «Digi» vai «RTTY» nosaukumā vai `{TX}` tekstā → RTTY; citādi CW. N1MM mainīgie tiek konvertēti (`{SENTRST}` → 599, `#` → `{NR}`); YA-CONTEST nezināmie tiek noņemti.

## 7. CW

### Raidīšana

Manipulatoru izvēlas **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Iestatījumi › Raiduztvērējs, manipulators un audio › CW manipulācija):

| Izvēle | Kā raida |
|---|---|
| none | bez manipulatora |
| winkeyer | WinKeyer izvēlētajā portā; ātrums, svars un (izmantotā diapazona) PTT laiki nāk no YA-CONTEST |
| dtr / rts | seriālā porta DTR vai RTS līnija (arī tas pats ports, kas CAT, ar iekšējo tiltu) |
| audio | CW tonis uz raiduztvērēja audio ieeju; raiduztvērējs paliek USB/AM/FM režīmā; viens pēc otra nospiesti ziņojumi stājas rindā |
| cat | CW ģenerē raiduztvērējs caur CAT, ja Hamlib to atļauj |

Ar DTR/RTS, ja PTT izmanto to pašu līniju, ko manipulators, atsevišķs PTT netiek lietots.

**Ātrums.** PgUp / PgDn: ±2 WPM, uzreiz arī manipulatorā (no 10 līdz 60 WPM). Ātrums tiek saglabāts. Makro `<` un `>` to maina teksta daļai; ja šīs daļas laikā nospiežat PgUp vai PgDn, starpība paliek.

**CW caur CAT.** YA-CONTEST ātrums tiek nodots arī raiduztvērēja manipulatoram, ja tas pieņem komandu; citādi paliek raiduztvērējā iestatītais. **Yaesu** (piem., FTDX10, FT-891) raida tikai veselus vārdus: CW tastatūrā rakstītais iziet pēc atstarpes vai īsas pauzes, un katrs vārds gaida iepriekšējā beigas. Icom, Kenwood un Elecraft pieņem arī pa vienam burtam. **CW tastatūra caur CAT** (Iestatījumi › Raiduztvērējs, manipulators un audio) nosaka: automātiski, pa vienam burtam, veseliem vārdiem. Ja kaut kas nedarbojas, ieslēdziet **Detalizēts žurnāls**: fails `dettaglio.log` diagnostikas mapē parāda, kas nosūtīts, kad un ar kādu kļūdu.

**Svars.** **Peso del CW** (CW svars): 50 = normāls (svītra = 3 punkti), lielāks = smagākas zīmes, no 25 līdz 75. Attiecas uz DTR/RTS, WinKeyer un audio.

**Esc** uzreiz aptur raidīšanu neatkarīgi no tā, kur atrodas fokuss.

Raidītais teksts sarkanā krāsā parādās panelī **Testo ricevuto** (Uztvertais teksts), jaunā rindā, **pa rakstzīmei, kā tas iziet** (ar WinKeyer un ar manipulatoru caur DTR/RTS; ar CW caur CAT viss uzreiz sākumā), kad panelis ir redzams (CW ar ieslēgtu dekoderu). Pārtraucot ar **Esc**, redzat, līdz kurai vietai tika nosūtīts.

### CW tastatūra (Ctrl+K vai Alt+K)

Tikai CW režīmā. **Ctrl+K** vai **Alt+K** atver mazo logu **Tastiera CW** (CW tastatūra):

- atverot tiek ieslēgts PTT (pēc vairāku operatoru un pastiprinātāja pārbaudes);
- katra ierakstītā rakstzīme tiek nosūtīta uzreiz (Yaesu ar CW caur CAT – katrs vārds); dzēšana neatsauc jau nosūtīto;
- **Enter** vai atkārtoti **Ctrl+K** / **Alt+K** aizver logu pēc pēdējās rindā esošās rakstzīmes un izslēdz PTT;
- **Esc** uzreiz aptur raidīšanu un aizver, arī kamēr tiek gaidīts pēdējais vārds;
- nosūtītais teksts sarkanā krāsā parādās Testo ricevuto, kā tas iziet.

RTTY režīmā **Ctrl+K** / **Alt+K** turpretim pārvieto kursoru uz brīvā teksta paneli (sk. RTTY nodaļu).

Vajadzīgs konfigurēts CW manipulators; citā režīmā programma ziņo «Tastiera CW: passa prima in CW» (CW tastatūra: vispirms pārslēdzieties uz CW).

### Uztveršana: dekoders un ūdenskritums

Ja ieslēgts **Decodificatore CW** (CW dekoders; noklusējums), CW režīmā panelis **Testo ricevuto** (Uztvertais teksts) rāda tekstu, kas dekodēts no raiduztvērēja audio ieejas, ar **horizontālu ūdenskritumu** virs tā. Dekoders cēlies no IZ0JNY CWKey.

- Dekoders noķer signālu no raiduztvērēja nolasītā CW filtra robežās (ja raiduztvērējs to nepaziņo, tiek izmantots laukā **Filtro CW della radio** (Raiduztvērēja CW filtrs) ierakstītais, noklusējums 500 Hz) ap **Pitch CW** (noklusējums 600 Hz) un seko tam.
- **DeepCW** (e04 neironu tīkls, pārnesis IZ0JNY) daudz labāk uztver vājus un QSB skartus signālus, tekstam kavējoties apmēram 2 sekundes; ātrums un noķeršana paliek klasiskajam dekoderam. Windows 7 pakotnē tā nav.
- Paneļa statusa rinda rāda ātrumu (ar «~», kamēr nav noķerts), dekodēto frekvenci, pitch, SNR un to, vai DeepCW ir aktīvs.

**CW ūdenskritums.** Laiks plūst no kreisās uz labo pusi (tagadne labajā pusē), frekvence ir vertikāli. Dekodētā signāla josla ir izcelta, un zem tās parādās dekodētie burti, izlīdzināti ar zīmēm.

| Pele | Efekts |
|---|---|
| klikšķis uz pēdas | ar pieslēgtu raidītāju tas pārskaņojas uz signālu, kas nonāk uz pitch (nulles sitiens); bez raidītāja dekoders pārvietojas uz šo frekvenci |
| labais klikšķis uz pēdas | split: raidīšanas frekvence pāriet uz noklikšķināto signālu, uztveršana paliek, kur ir; labais klikšķis uz pitch līnijas = split izslēgts |
| ritenītis | redzamās sekundes (no 3 līdz 20): mazāk sekunžu = ritina ātrāk, zīmes platākas |
| Ctrl + ritenītis | intensitāte |
| Shift + ritenītis | spēcīgo signālu baltums: pie 0 skala beidzas ar zaļo |

Nolaižamā izvēlne paneļa virsrakstā izvēlas redzamās sekundes: 3, 5, 8, 10, 15, 20 s (noklusējums 10); izvēle tiek saglabāta.

Dekodētais teksts laiku nerāda; ar UTC laiku tas tiek ierakstīts failā `log/decodifica_AAAAMMGG.txt`.

**Izsaukuma signāli no dekodera.** Programma lasa dekodēto tekstu un iegūst no tā izsaukuma signālu arī tad, ja tas pienāk «salipis», kā tas notiek ar īstiem signāliem: tekstā «CQCQW3RJ W3R J W3RJ» tā atdala priekšā pielipušo CQ, savieno sadalītās daļas («W3R J» → W3RJ) un patur visbiežāk atkārtoto formu. Izsaukuma signāls ir derīgs, ja tas pienācis divreiz vai pēc CQ, TEST, DE vai QRZ; MASTER.SCP, call history un žurnāls to apstiprina (datubāzēm nezināmam izsaukuma signālam jābūt gan atkārtotam, gan pēc CQ). Kad tas ir atpazīts, izsaukuma signāls uztvertajā tekstā kļūst **zaļš** (klikšķis uz «CQCQW3RJ» ieliek W3RJ laukā), zem lauka un check partial augšā parādās **«Dal decodificatore: W3RJ (CQ)»** (No dekodera) (klikšķis = laukā), un band map tā frekvencē rodas **SKM** spots. **S&P** režīmā, ja izsaukuma signāla lauks ir tukšs, izsaukuma signāls tajā nonāk pats (lauks **Nominativo dal decodificatore** (Izsaukuma signāls no dekodera), pēc noklusējuma ieslēgts; nekad atkārtotam); **RUN** režīmā lauks netiek aiztikts: pietiek ar vienu klikšķi. Pēc QSY par vairāk nekā 150 Hz viss sākas no jauna.

**Audio skimeris (uztvērēja caurlaides josla).** Kad lauks ir ieslēgts (pēc noklusējuma), tas pats radio audio tiek nosūtīts arī skimerim, kas **vienlaikus dekodē visus CW filtra robežās** (no 200 līdz 3200 Hz tonim, līdz 8 signāliem, vispirms stiprākos, pat tikai 70 Hz attālumā), ne tikai to, kas ir uz pitch. Izsaukuma signāli, kas izsauc **CQ vai TEST** (piem., «CQ IZ0JNY», «TEST IZ0JNY») vai atkārtojas, nonāk band map kā **SKM** spoti (gaišzils rombs, «SKM nn wpm»), patiesajā frekvencē: dial + (tonis − pitch), CW-R režīmā otrādi. ĪV diapazonos tas, kurš atbild citai stacijai, tur nenonāk; to maina ar **Filtri › Skimmer: anche chi è in QSO** (Filtri › Skimeris: arī stacijas, kas ir QSO) (11. nodaļa). Lai redzētu vairāk, ieteicams plats filtrs (2,4–3 kHz): CW režīma noklusējuma filtrs ir 600 Hz, to var paplašināt ar Ctrl+Shift+F vai iestatījumos (10. nodaļa); raidīšanas laikā skimeris neklausās, un pēc katra QSY tas sāk no jauna. Paneļa statusa rinda rāda, cik kanālu ir atvērti un cik spotu tas devis. Tas labi tiek galā ar tīriem signāliem no aptuveni 5 dB virs trokšņa 500 Hz joslā (aptuveni 10 dB tā 31 Hz kanālā), pat pie 38 WPM; ar QRM, stipru QSB vai nevienmērīgu manipulēšanu ar roku tas var pazaudēt vai sajaukt rakstzīmes, tāpēc derīgs ir tikai tas, kas atkārtojas vai seko pēc CQ/TEST.

**MASTER.SCP un call history vadīta dekodēšana.** Kad lauks ir ieslēgts (pēc noklusējuma; Impostazioni › Radio, keyer e audio (Iestatījumi › Raiduztvērējs, manipulators un audio), derīgs CW un RTTY), dekodera un skimeru izsaukuma signāli tiek salīdzināti ar tiem, kurus sagaida dzirdēt: MASTER.SCP/Master.dta, call history, žurnālā jau esošie izsaukuma signāli un tie, kas ir band map (pēdējie divi sver vairāk). Salīdzināšana ņem vērā režīmam raksturīgās kļūdas: CW – samainīti, pazaudēti vai lieki punkti un svītras (E↔T, S↔H, H↔5), lieka E vai T priekšā vai beigās, sašķelta rakstzīme vai divas saplūdušas (W → AT), neatpazīta rakstzīme «*»; RTTY – pazaudēta burtu/ciparu pārslēgšana (DLQABC → DL1ABC) un kļūdaini koda biti; abos – pazaudētas atstarpes dēļ salipuši vārdi («DL1ABCTEST»). Vairākas viena izsaukuma signāla kopijas ar dažādām kļūdām tiek summētas. Noteikumi: nolasīts izsaukuma signāls, kas jau ir sarakstā, **netiek mainīts**, ja vien nav daudz stiprāku pierādījumu; pareizas formas izsaukuma signāls, kas nav nevienā sarakstā (**jauna stacija**), paliek, kāds ir, ar **«?»**, un tiek labots tikai tad, ja kandidāts jau ir žurnālā vai band map; teksts, kas nav izsaukuma signāls («TDL1ABC», «W*WP»), tiek labots tikai tad, ja kandidāts ir skaidri visticamākais. **Uztvertais teksts nekad netiek pārrakstīts**: panelī paliek dekodētais; piedāvājums «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» (No dekodera: DL1ABC (CQ · nolasīts TDL1ABC)) blakus rāda nolasīto tekstu; **neskaidrs** izsaukuma signāls parādās ar **«?»** un blāvāks, un S&P režīmā pats nonāk laukā tikai tad, ja vairākas reizes pienācis vienāds bez labojumiem (jauna stacija), nekad, ja tas ir neskaidrs labojums; band map neskaidrs SKM spots ir slīprakstā ar «?» un «forse …» (varbūt …, visticamākā alternatīva), labots spots komentārā norāda «letto …» (nolasīts …). RTTY režīmā izsaukuma signāli, kas izsaukti pēc CQ/TEST/DE/QRZ vai atkārtoti (arī Repeat Match { } vārdos), tiek izcelti un piedāvāti kā CW, bet lauks pats netiek aizpildīts. Sacensībās, kas aizliedz datubāzes (piem., WRTC), izmanto tikai žurnāla izsaukuma signālus. Mērījumi testa stendā (`YaBench calls`, sintētisks audio ar īstiem MASTER.SCP izsaukuma signāliem, katrs piektais izņemts no saraksta kā jauna stacija): pareizi izsaukuma signāli CW no 52 līdz 55 % (58 % ar band map), RTTY ar DeepRTTY no 66 līdz 68 % (73 % ar band map; pie −12 dB no 24 līdz 34 %, 48 % ar band map), neviens pareizs izsaukuma signāls nav nomainīts pret nepareizu un neviena jauna stacija nav sabojāta; sīkāk tools/bench/README.md.

## 8. RTTY

### Raidīšana

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Iestatījumi › Raiduztvērējs, manipulators un audio › RTTY raidīšana):

| Izvēle | Kā raida |
|---|---|
| afsk | audio toņi (mark un space) uz raiduztvērēju no skaņas kartes, LAN audio vai TCI |
| fsk-dtr | FSK seriālā porta DTR līnijā |
| fsk-rts | FSK RTS līnijā |
| fsk-uart | FSK no seriālā porta ar 45,45 bodiem |

**Tono mark** (Mark tonis; noklusējums 2125 Hz; veciem raiduztvērējiem var lietot 1275) un **Shift** (noklusējums 170 Hz) attiecas uz AFSK raidīšanu un uz uztveršanu. Tos var mainīt arī RTTY kolonnā (tālāk, «Uztveršana»). Hamlib nesniedz raiduztvērēja mark toni: FSK gadījumā ierakstiet šeit to pašu vērtību, kas ir raiduztvērēja izvēlnē.

**FSK caur DTR/RTS un koplietots ports.** FSK ports ir tas, kas izvēlēts laukā **Porta FSK** (FSK ports); ja tas ir tukšs – līnijas PTT ports, citādi CW caur DTR/RTS ports (piem., saskarne uz COM2), citādi CAT ports. Tādējādi FSK, CW un PTT var būt vienā portā. Ja FSK ir izvēlēts, bet līnija vai ports nav pieejami, programma **neraida** un par to ziņo: ar raiduztvērēju RTTY režīmā AFSK audio dotu tikai mark.

**Ritardo PTT → RTTY** (PTT → RTTY aizture; noklusējums 150 ms): pirms pirmās rakstzīmes. AFSK režīmā tiek raidīts mark tonis, FSK režīmā PTT paliek ieslēgts uz mark; uztvērējs noķer signālu un nezaudē pirmos burtus. Diapazonā ar priekšpastiprinātāju mastā aizture nav mazāka par izvēlēto minimumu (10. nodaļa). FSK režīmā raiduztvērējs izstaro, tiklīdz ieslēdzas PTT: tur vajadzīgs sequencer.

Raidītais teksts sarkanā krāsā parādās panelī **Testo ricevuto** (Uztvertais teksts), jaunā rindā, **kā tas iziet**: FSK režīmā pa rakstzīmei, kā to sūta manipulators, AFSK režīmā atbilstoši raidīšanas laikiem (PTT aiztures, mark tonis, apmēram 165 ms uz rakstzīmi pie 45,45 bodiem). AFSK ziņojums, kas nospiests, kamēr ēterā ir cits, gaida savu kārtu. Ar **Esc** apstājas viss, arī gaidošie ziņojumi, un atbalss apstājas tur, kur apstājās raidīšana. Failā `decodifica_AAAAMMGG.txt` tas ir atzīmēts ar `[TX]`.

### RTTY brīvais teksts

Zem uztvertā teksta, tikai RTTY režīmā, ir 2–3 rindu panelis brīva teksta rakstīšanai, kā MMTTY raidīšanas logs (mazos ekrānos tikai viena):

| Taustiņš | Ko dara |
|---|---|
| Enter vai sarkanā poga **TX** panelī | raida uzrakstīto tekstu (ar jaunu rindu pirms un pēc, ja RTTY makro lodziņš ir ieslēgts) un iztukšo paneli |
| Shift+Enter | jauna rinda panelī, neraidot |
| Esc | iztukšo paneli |
| Ctrl+K, Alt+K | RTTY režīmā pārvieto kursoru uz paneli |

**Raidīt rakstīšanas laikā** (neobligāti, makro logs, RTTY sadaļa): PTT ieslēdzas ar pirmo rakstzīmi, un burti iziet uzreiz, negaidot Enter. **Enter** (vai **TX**) beidz pēc pēdējā burta, **Esc** aptur visu; pēc 20 sekundēm bez rakstīšanas raidīšana beidzas pati. Dzēšana neatsauc jau nosūtīto. FSK režīmā, kad nerakstāt, tiek raidītas tukšgaitas rakstzīmes, kas uztur uztvērēja sinhronizāciju; AFSK režīmā teksts iziet grupās, un pauzēs toņa nav.

### Uztveršana

RTTY režīmā panelis **Testo ricevuto** (Uztvertais teksts) kreisajā pusē rāda OK2ZAW IonoTTY dzinēja tekstu, bet labajā pusē **kolonnu** ar spektru un **vertikālo ūdenskritumu**, **noskaņošanas krustu**, RTTY iestatījumiem un **raiduztvērēja noskaņošanas** vadīklām (zem krusta vai tam blakus, ja panelis ir zems). Statusa rinda ir virsrakstā.

| Vadīkla | Ko dara |
|---|---|
| statusa rinda | shift, pāra centrs (ar AFC nobīdi), SNR, noķerts / meklē, invertēts, izslēgts tonis |
| decoder: C (DeepRTTY) / A / B | kurš dekoders tiek rādīts; izvēle saglabājas starp palaišanas reizēm (noklusējums C) |
| AFC | dekoders seko pāra centram ±60 Hz robežās (izslēgts: ±20 Hz). Pēc noklusējuma ieslēgts |
| ATC | izlīdzina abus toņus: selektīvais fadings (tonis, kas pazūd) neizraisa rakstzīmju zudumu. Pēc noklusējuma ieslēgts |
| { } | Repeat Match ieslēgts vai izslēgts. Pēc noklusējuma ieslēgts |
| mark / shift | toņi Hz: tos ieraksta un apstiprina ar Enter vai maina ar bultiņām uz augšu/uz leju un ritenīti (±5 Hz). Dekoders, ūdenskritums, krusts un raiduztvērēja filtrs tiem seko |
| filtrs (piem., 250 Hz) | no raiduztvērēja nolasītais platums; klikšķis = šaurs / plats |
| Altre… (Citi…) | atver Impostazioni › Radio, keyer e audio (Iestatījumi › Raiduztvērējs, manipulators un audio) |

AFC, ATC, { }, mark un shift stājas spēkā uzreiz un tiek saglabāti.

**Noskaņošanas krusts.** Kā MMTTY XY scope: mark zīmē horizontālu elipsi (M), space – vertikālu (S). Kad noskaņojums ir pareizs, abas elipses ir taisnas un veido krustu; ja tās sasveras un kļūst īsākas, signāls nav noskaņots; ja viena pazūd, shift ir citāds vai šī toņa trūkst. Krusts izmanto iestatītos toņus, nevis tos, kam seko AFC, tāpēc redzams, cik vēl pietrūkst.

**Raiduztvērēja noskaņošana.** Tiem, kas raiduztvērēju lieto attālināti un kam noskaņošanas poga nav pa rokai: **−** un **+** pārskaņo raiduztvērēju par 1 kHz, 100 Hz vai 10 Hz (turot nospiestu, pārskaņošana turpinās), peles ritenītis virs paneļa – par 10 Hz (ar Shift par 100 Hz); RIT rinda pārskaņo tikai uztveršanu par 10 Hz, un klikšķis uz «RIT» to atiestata uz nulli. **Centra** (Centrēt) pārskaņo raiduztvērēju, līdz uztvertais RTTY signāls sakrīt ar iestatītajiem toņiem. Visos režīmos ritenītis darbojas arī uz augšā redzamās frekvences: mainās cipars zem peles. Raidīšanas laikā raiduztvērējs netiek pārskaņots. Ja panelis ir pārāk mazs, pogas neparādās un paliek ritenītis uz frekvences.

### Trīs dekoderi

| Dekoders | Kas tas ir |
|---|---|
| A | IonoTTY dekoders ar **raised cosine** toņu filtru (−6 dB = bodi), kā 2Tone |
| B | IonoTTY dekoders ar slīdošo summu, ATC un Bajesa sinhronizāciju; labāk iztur flutter un fadingu |
| C | **DeepRTTY**, e04 neironu tīkls: ar lielu pārsvaru labākais pie 45,45 Bd un 170 Hz |

Dekoders C strādā tikai pie 45,45 Bd ar 170 Hz shift. Ja tas nedarbojas (cits shift) vai viens tonis ir izslēgts, izvēloties C, tiek rādīts A. Ja ir MASTER.SCP, dekoders C to izmanto izsaukuma signālu labošanai. Datoros bez AVX2 un ar 1–2 procesoriem dekoders C strādā vieglajā režīmā (teksts kavējas apmēram 4 s).

Izmēģinājumu stenda mērījumi (2026. gada decembris, rakstzīmju kļūdas): ar balto troksni C nekļūdās līdz −6 dB un kļūdās 2 % pie −9 dB, savukārt A un B zaudē 4–14 % pat ar spēcīgu signālu. Vienīgais gadījums, kad A pārspēj C, ir 60 Hz CW blakus signālam. Raised cosine samazina A vidējo kļūdu no 16,1 līdz 15,4 %; B to pasliktina, tāpēc tas ir tikai A.

### RTTY ūdenskritums

Frekvence horizontāli. Augšā spektrs (10 dB uz iedaļu), zem tā ūdenskritums ar jaunāko rindu augšā. Oranžās līnijas ir mark (nepārtraukta) un space (raustīta), ar ±0,8 bodu joslu; zaļie trīsstūri rāda, kur AFC patiešām seko signālam (kad ir noķerts un SNR ir vismaz 6 dB). Zem peles divas raustītas līnijas rāda, kur pēc klikšķa nonāks mark un space, kā arī frekvenci Hz. Apakšā pa labi: AFC, SNR, REV, ja signāls ir invertēts, platums.

**Platums.** Ar skaņas karti vai LAN audio logs ir **600 Hz ap pāri** (ritenītis: 600, 500, 350 Hz): raiduztvērējs jau ir filtrējis, RTTY filtri ir šauri. SDR RTTY režīmā pašlaik vajadzīgs tikai skimerim (10. nodaļa), nevis šim ūdenskritumam.

| Pele | Efekts |
|---|---|
| klikšķis pa vidu starp abām pēdām | skaņošana: mark un space pārvietojas ap klikšķa punktu |
| klikšķis uz toņa (mark vai space) | to **izslēdz** (mute kā 2Tone), noder, ja vienā tonī ir QRM: dekodē no otra |
| atkārtots klikšķis uz izslēgtā toņa vai pāra centrā | tonis tiek atjaunots: atkal no abiem |
| labais klikšķis | HAM toņi: atgriežas pie iestatījumu mark un shift |
| ritenītis | platums (uz augšu = šaurāks) |
| Ctrl + ritenītis | spilgtums |
| Shift + ritenītis | kontrasts |

Platums, spilgtums un kontrasts tiek saglabāti. Izslēgtais tonis ir pārklāts ar pelēku un etiķetē ir «✕»; mute attiecas uz dekoderiem A un B.

### Repeat Match

2Tone (G3YYD) ideja. Sacensībās izsaukuma signāli un kontrolnumuri atkārtojas («IC8TEM IC8TEM», «599 123 123»). Kad vārds atkārtojas, kopijas tiek apvienotas: ar A un B **pa bitam** (bitu LLR), ar C **pa rakstzīmei** (tīkla ticamība). Apvienotais vārds parādās **starp { }**, gaiši zilā krāsā, rādītā vārda beigās, ja tas atšķiras no tikko saņemtajiem. Tiek ņemti vērā vismaz 3 rakstzīmju vārdi, meklējot starp pēdējiem 12.

### Klikšķināms teksts, cipari un burti

| Pele uz teksta | Efekts |
|---|---|
| klikšķis uz vārda | izsaukuma signāla laukā |
| Ctrl + klikšķis uz izsaukuma signāla | gaida: pēc pašreizējā QSO (skat. zemāk) |
| Shift + klikšķis | viss rindas kontrolnumurs (skatīt zemāk); ja rindā nav kontrolnumura, vārds kontrolnumura laukā |
| klikšķis uz skaitļa, 6 rakstzīmju lokatora vai vārda tikai no burtiem Q…P; ja izsaukuma signāls jau ierakstīts, arī uz saīsinājuma bez cipariem (KR, MA) | viss rindas kontrolnumurs, kā Shift + klikšķis |
| vilkšana | atlasa; klikšķis izmanto atlasi |
| labais klikšķis uz vārda | burti ↔ cipari (piem., «TOO» → «599», «QPQ» → «101»); vēlreiz – atgriežas saņemtajā veidā |

Ar labo klikšķi konvertētie vārdi ir oranžā krāsā.

**Teksta notīrīšana.** CW režīmā **labais klikšķis** uz uztvertā teksta, bet RTTY režīmā labais klikšķis nost no vārdiem atver izvēlni **Notīrīt tekstu**.

**Gaidošie izsaukuma signāli.** Kamēr strādājat ar vienu staciju, **Ctrl + klikšķis** uz cita izsaukuma signāla ieliek to gaidīšanā; RTTY režīmā rinda ir virs brīvā teksta. Kā tas darbojas, aprakstīts 5. nodaļā, «Gaidošie izsaukuma signāli (Alt+A)».

**Visas rindas kontrolnumurs.** Klikšķis uz kontrolnumura aizpilda visus laukus uzreiz, atkārtotās vērtības ņemot tikai vienreiz: «599 123 123» → 599 un 123; «599 KR KR» → 599 un KR; «599 05 MA 05 MA» → 599, 05 un MA. Izsaukuma signāli, TU, DE, BK un citi dienesta vārdi tiek izlaisti. Ja atkārtojumi nesakrīt («599 123 128»), laukā nonāk visticamākā vērtība (sarakstā esošā, pēc tam visbiežāk atkārtotā, pēc tam tuvākā no tās pašas stacijas jau saņemtajam kārtas numuram), un zem laukiem parādās **«scambio incerto: Nr 123/128 — controlla»** (neskaidrs kontrolnumurs: Nr 123/128 — pārbaudiet), līdz maināt laukus. Derīgs visās RTTY sacensībās un citos digitālajos režīmos.

**Zaudēti cipari (zaudēts FIGS).** RTTY režīmā skaitlis var pienākt burtos: augšējās rindas desmit burti (Q W E R T Y U I O P) ir cipari 1…0. Vērtība, kas nosūtīta uz skaitlisku lauku (RST, kārtas numurs, zona…), tiek konvertēta automātiski, bet tikai tad, ja rezultāts šim laukam ir ticams (RST 5x9, CQ zona 1–40…). Burtu laukos un izsaukuma signālā nekas nemainās. Vērtība nonāk pirmajā tukšajā kontrolnumura laukā (vai ar 599/59), izlaižot RST.

### WAE QTC RTTY režīmā

Kad QTC sesija ir atvērta (Ctrl+Z) uztveršanai, uztvertā teksta rindas pašas aizpilda tabulu gan ar atstarpēm (`0000 IC8TEM 999`), gan ar defisēm (`0000-IC8TEM-999`) vai slīpsvītrām; galvene `QTC 43/8` aizpilda sēriju.

Rindas meklē neliels **neironu tīkls**, kas darbojas datorā bez interneta: tas atpazīst laiku, izsaukuma signālu un numuru arī tad, ja kāda rakstzīme ir sabojāta vai apkārt ir cits teksts. Rindas, par kurām tas ir drošs, kļūst zaļas, pārējās – **dzeltenas**: apskatiet tekstu, tad apstipriniet ar **OK** vai lūdziet **AGN**. Ja viena un tā pati rinda divreiz pienāk atšķirīga, tā paliek dzeltena, līdz abas kopijas sakrīt.

> ⚠ Uzmanību: Ja uztveršanas kļūdu ir daudz, arī zaļa rinda var būt kļūdaina: vienas rakstzīmes nomaiņu pret citu iespējamu (DL5JS → DL6JS) no teksta nevar redzēt. Šaubu gadījumā lūdziet AGN. Tīkls ir apmācīts ar datorā veidotu RTTY tekstu, nevis ar ētera ierakstiem.

## 9. SSB, balss ziņojumi un QTC

### Balss ziņojumi kā WavPTT

SSB, FM un AM režīmā taustiņi F1–F12 katrs atskaņo vienu WAV failu, ar ieslēgtu PTT. Taustiņš, kas nospiests raidīšanas laikā, nonāk **rindā**: 50 ms pauze, un PTT paliek ieslēgts. **Esc** pārtrauc un iztukšo rindu.

Logā **Impostazioni › Macro e messaggi vocali…** (Iestatījumi › Makro un balss ziņojumi…), sadaļā Fonia (Telefonija):

| Lodziņš | Ko dara |
|---|---|
| Volume (Skaļums) | logaritmisks: 0 = klusums, 1 ≈ fails tāds, kāds tas ir (noklusējums), 50 ≈ ×32, 100 = ×1000; virsotnes virs maksimuma tiek ierobežotas |
| Filtro (Filtrs) | nav, 300–2700 Hz (noklusējums), 500–2400 Hz, 500–2100 Hz: 4. kārtas Butterworth joslas filtrs pēc kompresora |
| Compressore (Kompresors) | Spento (Izslēgts), 3 (noklusējums) … 13 dB: 2:1, spēcīgākās virsotnes samazinās par tik dB, pēc tam tikpat dB atjaunošanas |
| Ritardo PTT → voce (ms) (PTT → balss aizture) | gaidīšana starp PTT ieslēgšanu un ziņojuma sākumu, 0–300 (noklusējums 100) |

Katram taustiņam – rinda **SSB F1…F12**:

| Elements | Ko dara |
|---|---|
| Etichetta (Etiķete) | teksts uz pogas |
| Testo (Teksts) | atgādinājums, ko saka ziņojums |
| File WAV (WAV fails) | fails; ar **…** to izvēlas, un tas tiek nokopēts profila mapē `WAV` |
| ▶ | izmēģinājuma noklausīšanās caur noklusējuma skaņas karti, bez PTT, ar izvēlēto skaļumu, filtru un kompresoru |
| ■ | aptur noklausīšanos |
| composta (salikta) | pēc faila izsaukuma signāls tiek izrunāts pa burtiem |
| ieraksta | taustiņš ieraksta arī QSO, tāpat kā `{LOG}`; der arī bez WAV faila, ja atvadas sakāt balsī |

**Salikta balss.** Profila mapē `voce` (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**, Iestatījumi › Makro un balss ziņojumi… › Salikta balss › Atvērt mapi) ievietojiet pa vienam ierakstam katram burtam un ciparam: `a.wav` … `z.wav`, `0.wav` … `9.wav`, un `stroke.wav` slīpsvītrai «/». Ziņojums, kas atzīmēts kā «composta», ar šiem ierakstiem izrunā laukā esošo izsaukuma signālu.

> ℹ Piezīme: Linux un macOS failu nosaukumos tiek nošķirti lielie un mazie burti: lietojiet mazos burtus (`a.wav`).

**TCI.** Ar **Audio e PTT via TCI** (Audio un PTT caur TCI; 10. nodaļa) ziņojumi skaņas kartes vietā tiek sūtīti uz SunSDR/ExpertSDR raiduztvērēju caur TCI, ieskaitot PTT.

Raidīšanas laikā F poga apakšā pa labi rāda `▶ Fn etichetta` (etiķete). Ja faila nav, programma par to ziņo.

### QSO ierakstītājs

Sadaļā **Iestatījumi › Raiduztvērējs, manipulators un audio… › Audio** funkcija **QSO ierakstītājs** saglabā audio fragmentu katram QSO: pēc noklusējuma no 10 sekundēm pirms līdz 15 sekundēm pēc ierakstīšanas žurnālā. Tā ir izslēgta, kamēr to neieslēdzat. Audio tiek ņemts no tajā pašā sadaļā izvēlētās ieejas vai no tīkla, ja raiduztvērējs ir tīklā.

WAV faili atrodas mapē blakus žurnālam, apmēram 0,4 MB uz QSO. Pārsniedzot maksimālo vietu (pēc noklusējuma 2 GB žurnālam), vecākie tiek dzēsti. Lai noklausītos: Ctrl+labais klikšķis uz QSO žurnālā, **▶ Noklausīties šo QSO**. Atskaņošana notiek datora austiņās, nekad uz raiduztvērēju, un apstājas, ja raidāt; ja tā nesākas, izvēlieties **Uscita per l'ascolto** (Izeja klausīšanai; skat. zemāk).

### Pēdējo 30 sekunžu noklausīšanās

Nesapratāt izsaukuma signālu vai numuru? Ja sadaļā **Impostazioni › Radio, keyer e audio… › Audio** (Iestatījumi › Raiduztvērējs, manipulators un audio… › Audio) ir ieslēgts **Riascolto degli ultimi 30 secondi** (Pēdējo 30 sekunžu noklausīšanās; pēc noklusējuma izslēgts), **Alt+Y** ļauj vēlreiz noklausīties tikko uztverto; nospiežot vēlreiz, tas apstājas. **Alt+Shift+Y** to saglabā failā. To pašu dara atzīme **↺ 30 s** apakšējā joslā: klikšķis – noklausīties, labais klikšķis – saglabāt.

- Audio paliek tikai atmiņā, līdz to saglabājat. Faili `ascolto_…wav` ar datumu, laiku, izsaukuma signālu, diapazonu un režīmu nonāk audio mapē blakus žurnālam un paši netiek dzēsti.
- Jūsu raidījumu tur nav. Ja raidāt, noklausīšanās apstājas.
- Skaņa nāk no **Uscita per l'ascolto** (Izeja klausīšanai), tas ir, no datora austiņām: izvēlieties to tajā pašā sadaļā **Audio**. Noklausīšanās nesākas, ja šī izeja un **Uscita (verso la radio)** (Izeja (uz raiduztvērēju)) abas ir «predefinito» (noklusējums), ja tā ir viena un tā pati skaņas karte vai tām ir vienāds nosaukums, vai ja izvēlētās kartes vairs nav. Ziņojums «Riascolto fermo: …» (Noklausīšanās apturēta: …) pasaka iemeslu. Tas attiecas arī uz ierakstītajiem QSO.
- Ja izmanto 12 kHz IF, no skaņas kartes nenāk audio, ko noklausīties.

### Trokšņu slāpēšana uztveršanā (RNNoise)

> **SVARĪGI — klausās caur datoru, nevis caur raiduztvērēju.** Attīrītā skaņa nāk **tikai no datoram pievienotajām austiņām vai skaļruņiem** (izeja, kas izvēlēta **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Iestatījumi › Raiduztvērējs, manipulators un audio › Audio › Izeja klausīšanai)). **Raiduztvērēja** skaļrunis un austiņu ligzda turpina dot oriģinālo skaņu ar visu troksni: programma to nevar mainīt. Samaziniet raiduztvērēja skaļumu (vai pārslēdziet austiņas uz datoru), citādi dzirdēsiet abas skaņas kopā, nobīdītas par dažiem desmitiem milisekunžu. Pirmajā ieslēgšanas reizē programma to atgādina ar paziņojumu.

SSB, AM un FM režīmā programma var attīrīt uztverto skaņu ar **RNNoise** – nelielu neironu tīklu, kas noņem troksni no runas (Xiph.Org, BSD licence). Tā ir izmēģinājuma funkcija, **pēc noklusējuma izslēgta**.

Ceļš: raiduztvērēja skaņa (tā pati **Ingresso (dalla radio)** (Ieeja, no raiduztvērēja) kā dekoderiem vai raiduztvērēja tīkla audio ar **Audio dalla rete** (Audio no tīkla)) → 48 kHz → RNNoise pa 10 ms gabaliem → sajaukšana ar oriģinālu → datora **Uscita per l'ascolto** (Izeja klausīšanai).

| Lauks (Impostazioni › Radio, keyer e audio › Audio) | Noklusējums | Ko dara |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Trokšņu slāpēšana SSB (neironu tīkls RNNoise)) | izslēgts | ieslēdz attīrītu klausīšanos datora austiņās |
| Uscita per l'ascolto (cuffie del PC) (Izeja klausīšanai (datora austiņas)) | noklusējuma | datora skaņas karte vai austiņas; **nevis** raiduztvērējam pievienotā skaņas karte (tā vajadzīga raidīšanai). Atkārtotai noklausīšanai tā jāizvēlas, nevis jāatstāj noklusējuma |
| Miscela (% di audio ripulito) (Sajaukums (% attīrītās skaņas)) | 70 | 100 = tikai attīrīta skaņa; 70 = 70 % attīrīta un 30 % oriģināla; 0 = tikai oriģināla |
| Riserva audio (ms) (Audio rezerve (ms)) | 30 | rezerve starp ieeju un izeju: lielāka = mazāk pārtraukumu, bet lielāka aizture (ar raiduztvērēja tīkla audio vismaz 60) |

**Ctrl+Shift+N** (vai klikšķis uz `NR` apakšējā joslā, vai **Visualizza › Riduzione del rumore in SSB** (Skats › Trokšņu slāpēšana SSB)) to ieslēdz un izslēdz.

**Tikai telefonijā.** CW, RTTY un digitālajos režīmos skaņa iet cauri **nemainīta**: tīkls nemainīgus toņus uzskata par troksni un tos noņem (izmēģinājumos no 0 līdz −50 dB atkarībā no līmeņa, t. i., neprognozējami). Datora austiņas jebkurā gadījumā turpina skanēt.

> ℹ Piezīme: Ieejas karte paliek atvērta arī CW un RTTY dekoderiem: Windows un macOS to vienmēr atļauj; Linux vajadzīgs PulseAudio vai PipeWire (vai ALSA ierīce «default» ar dsnoop), citādi viens no tiem to nevar atvērt, un programma par to ziņo.

**Ko gaidīt** (mērījumi ar sintētisku runu, filtrētu 300–2700 Hz, un tās pašas joslas šņākoņu):

| Signāls/troksnis | Sajaukums 70 % | Sajaukums 100 % |
|---|---|---|
| 20 dB | šņākoņa starp vārdiem −9 dB, runa nemainīga | šņākoņa −16 dB, runa nemainīga, daži artefakti |
| 10 dB | šņākoņa −10 dB, runa −2 dB, saprotamība nemainīga | šņākoņa −26 dB, runa −2 dB, saprotamība nedaudz zemāka |
| 5 dB | šņākoņa −10 dB, runa −4 dB | runa −6 dB: zūd vārdu daļas |
| 0 dB | nekāda ieguvuma | noņem arī runu (−14 dB) |

Praksē: ar **stipriem un vidējiem** signāliem klausīšanās ir daudz mierīgāka (šņākoņa starp vārdiem pazūd); ar signāliem **uz robežas** samaziniet sajaukumu vai izslēdziet, jo tīkls var noņemt arī vāju runu. Tāpēc noklusējuma sajaukums ir 70 %.

**Aizture un CPU.** Aptuveni 60–70 ms no ieejas līdz austiņām (10 ms skaņas karte, 20 ms tīkls, rezerve, 10 ms izeja). RNNoise izmanto aptuveni 1–2 % viena kodola (0,12 ms uz katrām 10 ms skaņas 2,3 GHz Xeon procesorā) un mazāk nekā 1 MB atmiņas. Apakšējā joslā `NR 1,2 %` rāda izmantoto CPU; uzvirzot peli, redzama aizture, maksimums, runas varbūtība un skaņas pārtraukumi (kļūdas gadījumā arī diagnostikas failā).

**Kāpēc 2018. gada modelis.** Jaunākais RNNoise modelis (2025) noņem SSB runu, ja zemās frekvences zem 250–300 Hz ir nogrieztas, kā to dara jebkurš SSB filtrs (−20 dB pat tīrai runai); 2018. gada modelis (RNNoise 0.1.1) to atstāj neskartu. Sīkāk `native/rnnoise/README.md`.

### QTC (WAE)

WAE sacensībās **QTC sesiju** atver ar **Ctrl+Z**; kamēr tā ir aizvērta, tās panelis nav redzams. Katrs Ctrl+Z pāriet uz nākamo stāvokli: **uztveršana**, **raidīšana**, aizvērta. Virzieni, ko nolikums neatļauj, tiek izlaisti: CW un SSB režīmā eiropietim ir tikai uztveršana, bet stacijai ārpus Eiropas – tikai raidīšana. Ar peli var lietot divas pogas blakus laukiem, **Ricevi QTC** (Saņemt QTC) un **Trasmetti QTC** (Raidīt QTC), tikai WAE sacensībās; ieslēgtā ir zaļa, vēl viens klikšķis sesiju aizver.

Stacija, no kuras saņemat vai kurai sūtāt, ir tā, kas ierakstīta laukā **Nominativo** (Izsaukuma signāls) apakšā pa kreisi.

**Sērija.** `QTC 43/8` nozīmē: sērija numur 43 ar 8 QTC. Pirmais skaitlis skaita sērijas, sākot no 1, un to piešķir sūtītājs; tam nav nekāda sakara ar QSO kārtas numuriem. Raidot to ieliek programma, uztverot to ierakstāt jūs (vai programma to nolasa no RTTY teksta).

**Krāsas.** Katra šūna ir sarkana, ja datu trūkst, dzeltena, ja tie nesaskan vai ir jāpārbauda, un **zaļa, ja dati ir ticami**: laiks no 0000 līdz 2359, ticams izsaukuma signāls, numurs ar 1–4 cipariem. Zaļš nozīmē «uzrakstīts iespējamā formā», nevis «uztverts pareizi»: 5, kas noturēts par 6, paliek zaļš. Uztverot izsaukuma signāls, kura nav ne MASTER.SCP, ne žurnālā, paliek dzeltens; ja tas ir pareizs, rinda tik un tā tiek saglabāta.

**Uztveršana**

| Poga | Ko dara |
|---|---|
| Pronto (Gatavs) | paziņo, ka varat uztvert (`QRV`) |
| Intest. AGN (Galvene AGN) | vēlreiz lūdz galveni, t. i., sērijas numuru un QTC skaitu |
| AGN 1 … AGN 10 | vēlreiz lūdz šo rindu; kad tā pienāk no jauna, tā aizstāj iepriekšējo |
| AGN mancanti (Trūkstošās AGN) | uzreiz lūdz visas trūkstošās vai dzeltenās rindas; ar numuriem kreisajā pusē pats izvēlaties, kuras |
| Tutto AGN (Visu AGN) | vēlreiz lūdz visu sēriju |
| Roger | apstiprina rindas saņemšanu; CW un SSB režīmā tiek nosūtīts pats, nospiežot Enter uz numura |
| OK | RTTY režīmā: dzeltenā rinda der tāda, kāda tā ir |
| Salva (Saglabāt) | ieraksta QTC žurnālā un aizver |

**CW** un **SSB** režīmā ierakstiet diktēto rindu un uz numura nospiediet **Enter**: tiek nosūtīts roger (CW – tikai `R`), un kursors pāriet uz nākamo rindu. SSB režīmā roger pasaka balsī vai to pasaka WAV fails, ko izvēlas ar labo klikšķi uz pogas. **RTTY** režīmā rindas aizpildās pašas no uztvertā teksta (skat. RTTY nodaļu).

**Raidīšana.** Atverot rindas jau ir sagatavotas ar vecākajiem vēl nenodotajiem QSO: ne vairāk kā 10 vienai stacijai, nekad pašas šīs stacijas QSO. QSO, kas jau nosūtīts kā QTC, netiek sūtīts vēlreiz, arī ja pēc tam izlabojat tā izsaukuma signālu, laiku vai numuru; ar vecākām versijām veidotos un importētos žurnālos labojums var to atgriezt nosūtāmo vidū: tur pārbaudiet paši.

| Poga | Ko dara |
|---|---|
| Pronto? (Gatavs?) | jautā, vai otra stacija ir gatava (`QRV QTC?`, RTTY režīmā `R U QRV BK`) |
| Manda intest. (Sūtīt galveni) | nosūta vai atkārto galveni |
| Manda 1 … Manda 10 (Sūtīt 1 … Sūtīt 10) | nosūta vai atkārto šo rindu; ✓ = jau nosūtīta |
| Manda tutto (Sūtīt visu) | tikai RTTY: galvene, visas rindas un apstiprinājuma pieprasījums |
| Manda scelte (Sūtīt izvēlētās) | atkārto ar numuriem kreisajā pusē izvēlētās rindas |
| Prepara dal log (Sagatavot no žurnāla) | izveido sēriju no jauna |
| Salva (Saglabāt) | ieraksta QTC žurnālā |

CW un SSB režīmā sūta pa vienai rindai: Enter nosūta rindu un pāriet uz nākamo, jūs gaidāt roger. SSB režīmā lasāt balsī; ja jums ir burtu un ciparu WAV faili, to dara programma.

RTTY režīmā katrs QTC tiek raidīts **savā rindā**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Saņemto QTC saglabāšana.** Kad nospiežat «Salva» (Saglabāt), aizverat paneli vai pārejat uz citu staciju, programma apskata sēriju:

- ja tā ir **pilnīga un salasāma** (tik rindu, cik norādīts galvenē, nekas nav dzeltens), tā tiek ierakstīta automātiski;
- ja **kaut kā trūkst**, tā jautā, piemēram, «Ricevute 5 righe su 10 da W1AW: salvarle o cancellarle?» (Saņemtas 5 rindas no 10 no W1AW: saglabāt vai dzēst?), norādot iemeslus: **Salva** (Saglabāt) patur pilnīgās rindas, **Cancella** (Dzēst) tās atmet, **Continua a copiare** (Turpināt pierakstīt; arī Enter un Esc) atgriež pie sērijas.

Rindas vienmēr pieder stacijai, kas tās sūta: ja izlabojat tās izsaukuma signālu, tās tam seko; ja ierakstāt citu staciju, vispirms tiek sakārtotas iepriekšējās. Ja programma tiek aizvērta ar atvērtu sēriju, rindas nepazūd: atverot no jauna, redzams «… righe QTC di … non ancora salvate: Ctrl+Z per riprenderle» (… QTC rindas no … vēl nav saglabātas: Ctrl+Z, lai tās atjaunotu).

QTC nonāk žurnālā un rezultāts pieaug tikai tad, kad tie ir saglabāti: 1 punkts par QTC, abām stacijām. Raidot «Salva» (Saglabāt) pārbauda izsaukuma signālu, sēriju, laikus, numurus un ierobežojumu 10 vienai stacijai. Virziens, ko nolikums nepieļauj, tiek norādīts, bet ne aizliegts. Cabrillo tie parādās kā `QTC:` rindas.

Roger, AGN, gatavības un nobeiguma tekstus maina ar labo klikšķi uz attiecīgās pogas.

**QTC žurnālā.** Katram QTC žurnālā ir sava rinda, laika secībā un citā krāsā: kolonnā Modo (Režīms) ir «RQTC» (saņemts) vai «SQTC» (nosūtīts), kā N1MM programmā, kolonnā Nominativo (Izsaukuma signāls) – stacija, ar kuru to apmainījāt, kontrolnumura kolonnās – sērija, laiks, izsaukuma signāls un numurs, bet beigās «QTC ricevuto» (QTC saņemts) vai «QTC mandato» (QTC nosūtīts). Dubultklikšķis vai labais klikšķis, lai to labotu, Del, lai dzēstu (prasa apstiprinājumu); Ctrl+Shift+Z atsauc izmaiņu un kopā saglabātu sēriju noņem ar vienu reizi.

**QTC logs (Alt+Q).** Atver atsevišķu logu laukā esošajam izsaukuma signālam vai, ja lauks ir tukšs, pēdējam QSO. Eiropietim tas atveras režīmā **Ricezione** (Uztveršana): sērijā jau ir iespējamo rindu skaits (piem., «/10» vai «/3», ja jau esat saņēmis 7), un kursors ir uz sērijas numura, ko norāda sūtītājs; rindas virs 10 QTC ierobežojuma vienai stacijai ir atspējotas. CW un SSB režīmā ierakstiet diktētās rindas (Enter uz numura = nākamā rinda); RTTY režīmā noklikšķiniet uz uztvertā teksta rindām vai ielīmējiet tās laukā «Riga» (Rinda). **Ctrl+Enter** ieraksta sēriju; aizverot logu, ir spēkā tie paši noteikumi kā panelī. No ārpus Eiropas (vai izvēloties «Invio» (Sūtīšana)) logs sagatavo nākamo sēriju no vēl nenodoto QSO **rindas**: ne vairāk kā 10, nekad pašas stacijas QSO, nepārsniedzot ar to atlikušos QTC, ar sērijas numuru, kas seko pēdējam nosūtītajam; **Trasmetti serie** (Raidīt sēriju) to nosūta (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Atzīmēt kā nodotus) to ieraksta un sagatavo nākamo.

**Atgādinājums.** Pēc QSO ar staciju, kas vēl var jums dot QTC, parādās «QTC? 3 ancora possibili con W1AW» (QTC? vēl 3 iespējami ar W1AW); **Shift+Alt+Q** nosūta «QTC?» CW vai RTTY režīmā (telefonijā jautā balsī). Rakstot izsaukuma signālu, rinda zem laukiem rāda «QTC: 7 ricevuti, 3 ancora possibili» (QTC: saņemti 7, vēl iespējami 3).

**QTC virziens.** CW un SSB: tikai no ārpuseiropas stacijām Eiropas stacijām. RTTY: DARC nolikums (§12) saka «Only QTC traffic must be performed between different continents», t. i., starp dažādu kontinentu stacijām; eiropietim tas ir tas pats, kas «tikai ar pārējo pasauli». Tātad eiropietis RTTY režīmā ar tiem var apmainīties ar visu pasauli ārpus Eiropas, taču nolikums atļauj arī, piemēram, Japāna–Amerikas Savienotās Valstis: programma ievēro nolikumu.

**Reizinātāju svars.** WAE sacensībās jauna valsts 80 m ir ×4 vērta, 40 m ×3 un 20, 15 un 10 m ×2: rinda zem laukiem un band map to rāda («+4 molt.»). Eiropiešiem W, VE, VK, ZL, ZS, JA, BY, PY un Āzijas Krievija skaitās pa izsaukuma apgabaliem: pārnēsājamais K1ABC/6 skaitās apgabalam pēc slīpsvītras (W6).

## 10. Raiduztvērējs, PTT, TUNE, tīkla raiduztvērēji, pastiprinātāji, rotatori

Viss tiek iestatīts **Impostazioni › Radio, keyer e audio…** (Iestatījumi › Raiduztvērējs, manipulators un audio…); ar OK savienojums uzreiz tiek atjaunots. Katrs lodziņš aprakstīts 15. nodaļā.

### Raiduztvērēja pieslēgšana

| Savienojums | Lietojums |
|---|---|
| nessuna radio (bez raiduztvērēja) | frekvenci un režīmu maina manuāli |
| porta COM / USB (Hamlib) (COM / USB ports) | Hamlib YA-CONTEST iekšienē. Ar **Porta condivisa** (Koplietots ports) YA-CONTEST atver portu, un Hamlib darbojas caur iekšējo tiltu: CAT, PTT, CW un FSK var būt vienā portā (piem., IC-7300) |
| Icom in rete LAN (Icom LAN tīklā) | RS-BA1 protokols, kā wfview: YA-CONTEST piesakās caur UDP, un Hamlib runā CI-V caur lokālo tiltu |
| Kenwood TS-890 / TS-990 in rete LAN (LAN tīklā) | KNS: YA-CONTEST piesakās, un Hamlib runā CAT caur lokālo tiltu |
| rigctld esterno (ārējs rigctld) | Hamlib dēmons norādītajā adresē (noklusējums 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (attālais serveris) | stacijas raiduztvērējs caur IP-TRX-CTRL serveri blakus raiduztvērējam: CAT, PTT, CW un audio tīklā šifrēti (skat. «Attālā stacija ar IP-TRX-CTRL») |

Raiduztvērēju saraksts nāk no ielādētās Hamlib bibliotēkas (citādi no `data/hamlib_rigs.csv`): vispirms Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache, pēc tam citi ražotāji. Meklēšanai ierakstiet pirmos burtus. Skaitlis iekavās ir Hamlib modelis.

Ja raiduztvērējs neatbild vai atvienojas USB kabelis, programma pati mēģina vēlreiz: kad tas atgriežas, iestatījumi nav jāatver no jauna. Nolasītā frekvence nonāk joslā; raiduztvērēja režīms maina programmas režīmu (sacensībās tikai FT8/FT4 vai ar ieslēgtu WSJT-X DATA/USB tiek uzskatīts par FT8/FT4). Programma atceras pēdējo frekvenci katrā diapazonā un režīmā. Ja raiduztvērējs frekvenci noraida (diapazons, kura tam nav, pārsniegta robeža), ekrāns un žurnāls atgriežas pie patiesās.

**DATA nozīmē.** Daudzi raiduztvērēji režīmu DATA (USB-D, LSB-D) lieto gan RTTY, gan balss ziņojumiem no datora. Sadaļā **Impostazioni › Radio, keyer e audio…** (Iestatījumi › Raiduztvērējs, manipulators un audio…) izvēlieties, ko tas nozīmē žurnālam: **secondo il contest** (atkarībā no sacensībām; noklusējums), **RTTY** vai **SSB**. «Secondo il contest» nozīmē SSB sacensībās ar telefoniju un bez RTTY un digitālajiem režīmiem, RTTY – pārējās. Ar SSB raiduztvērējs paliek DATA režīmā.

**CAT zudis.** Ja raiduztvērējs vairs neatbild, frekvence kļūst sarkana ar uzrakstu «CAT perso» (CAT zudis), un žurnāls turpinās ar pēdējo nolasīto. Pie pirmā QSO logs jautā «Su che banda era il QSO con …?» (Kurā diapazonā bija QSO ar …?): ← → maina diapazonu, ↑ ↓ režīmu, Enter apstiprina, Esc atstāj, kā ir; pēc tam tas vairs nejautā, līdz CAT atgriežas. Šādiem QSO kolonnā Banda (Diapazons) ir «⚠», un tie nonāk pārskatāmo vidū (5. nodaļa). Kad CAT atgriežas, ekrāns atkal saskan ar raiduztvērēju. To izslēdz ar **Se il CAT cade** (Ja pārtrūkst CAT) (15. nodaļa).

**IC-9700: MAIN un SUB.** Programma strādā ar MAIN, no kura notiek raidīšana. Kad maināt diapazonu no raiduztvērēja paneļa, kā arī pieslēdzoties, var parādīties **ascolto 432,200 ?** (klausās 432,200 ?): vēl nav zināms, vai esat izvēlējies SUB vai diapazonu mainījis MAIN.

- **Programma to pārbauda pati**, pirms raida, piešķir numuru vai ieraksta: tā uz mirkli pāriet uz MAIN un atgriežas uz SUB.
- Ja MAIN ir citā diapazonā, ziņojums netiek raidīts un QSO netiek ierakstīts. Žurnāls, numurs un rotators pāriet uz šo diapazonu: apskatiet numuru un atkārtojiet.
- Ja raiduztvērējs jau raida vai neatbild, nekas netiek raidīts un ierakstīts: atlaidiet PTT un atkārtojiet.
- **Klikšķis uz «ascolto»** (klausās) to izlemj uzreiz: no tā brīža MAIN ir frekvencē, ko klausāties.

> ⚠ Uzmanību: Ar manuālu PTT programma iepriekš pārbaudīt nevar. Pēc diapazona maiņas no paneļa noklikšķiniet uz **ascolto** (klausās) un tikai tad raidiet: līdz tam pastiprinātājs un rotators paliek iepriekšējā diapazonā.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (līdz ±9900 Hz), redzams raiduztvērēja statusā.

**Atsevišķs filtrs katram režīmam.** Kad režīms mainās programmā vai raiduztvērējā, YA-CONTEST nosūta raiduztvērējam šī režīma filtra platumu: pēc noklusējuma 600 Hz CW, 250 Hz RTTY, 2400 Hz SSB. **Ctrl+Shift+F** (vai klikšķis uz «Filtro … Hz» apakšējā joslā) pārslēdz no šaurā uz plato un atpakaļ; ja filtru maināt raiduztvērējā, jūsu izvēle paliek spēkā līdz režīma maiņai. Katram raiduztvērējam ir savi platumi: ja tas izvēlas šaurāku par pieprasīto, programma mēģina nākamo. Raidīšanas laikā filtrs netiek aiztikts; AM un FM paliek raiduztvērēja filtrs. Darbojas ar Hamlib (kabelis un tīkls), rigctld un IP-TRX-CTRL, ja raiduztvērējs to atļauj.

**RTTY filtrs un toņi.** FSK gadījumā (raiduztvērējs RTTY režīmā) filtru pēc sava mark centrē pats raiduztvērējs. AFSK gadījumā raiduztvērējs ir LSB datu režīmā un tā filtra centrs ir 1500 Hz: ja mark ir 2125, 250 Hz filtrs toņus nogrieztu, tāpēc programma pieprasa platumu, kurā tie ietilpst (1700 Hz). Lai AFSK režīmā tiešām būtu 250 Hz, lietojiet mark **1415** ar shift 170: toņi nonāk filtra centrā.

### Tīkla raiduztvērēji ar LAN audio

Tīkla Icom un Kenwood raiduztvērējiem ierakstiet IP adresi, portu (0 = standarta: Icom 50001, Kenwood 60000), raiduztvērēja lietotāju un paroli. Ar **Audio dalla rete** (Audio no tīkla) uztveršana (CW, RTTY, ūdenskritums) un AFSK, balss ziņojumu un TUNE raidīšana notiek caur LAN, bez skaņas kartes. Icom: raiduztvērēja audio straume (ports 50003). Kenwood: KNS VoIP (UDP ports 60001; raiduztvērēja izvēlnē modulācijas avots jāiestata uz LAN).

> ⚠ Uzmanību: Audio tīklā vēl jāizmēģina: formāti ņemti no wfview un open890. Ar Kenwood, ja raiduztvērējam pieslēgta cita programma (ARCP-890), raiduztvērējs savienojumu noraida.

**Kā IP-TRX-CTRL.** Tiešais savienojums ar tīkla raiduztvērējiem izmanto dažus IP-TRX-CTRL (IC8TEM) risinājumus:
- Icom: plūsmu pieprasījumā vienmēr tiek sūtīts pilns raiduztvērēja identifikators (16 baiti), kā IP-TRX-CTRL un MSHV-IC8TEM: tas vajadzīgs IC-7300MK2;
- Icom: audio nekad netiek pieprasīts ar 24 kHz (raiduztvērēji šo kombināciju pieņem, bet pēc tam audio nesūta): izmanto 16 vai 48 kHz;
- Icom: **raiduztvērēja spektroskops** (CI-V komanda 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) pienāk tīkla CI-V plūsmā un kļūst par panadapteri: **Impostazioni › Radio › Panadapter › Sorgente** (Iestatījumi › Raiduztvērējs › Panadapteris › Avots) izvēlieties «Spettro della radio» (Raiduztvērēja spektrs). Spektroskopa rindas nenonāk līdz Hamlib. Ja raiduztvērējs pārstāj tās sūtīt (mainot spektroskopa iestatījumus), programma pēc 5 sekundēm tās atkal ieslēdz;
- Kenwood TS-890S: audio uz raiduztvērēju sākas vājināts (0,09, open890rc mērījums, ko pārņēma IP-TRX-CTRL), jo raiduztvērējs sasniedz skalas galu krietni pirms pilna PCM. Pirmajā reizē pārbaudiet ALC.

### Attālā stacija ar IP-TRX-CTRL

Ar **IP-TRX-CTRL** (IC8TEM programma) dators blakus raiduztvērējam darbojas kā **serveris**: vada raiduztvērēju (Hamlib, Icom vai Kenwood tīklā, TCI) un sūta tā audio. Ar savienojumu **IP-TRX-CTRL (server remoto)** (attālais serveris) YA-CONTEST ieņem IP-TRX-CTRL grafiskā klienta vietu: tieši runā tā protokolā, tāpēc **nav vajadzīgi virtuāli seriālie porti** ne starpprogrammas. Žurnāls ir operatora datorā, raiduztvērējs mājās vai klubā.

**Kas tiek pārraidīts.**
- **CAT**: frekvence, režīms, split (VFO B). Attālā raiduztvērēja frekvence ir parastā programmas frekvence: band map, žurnāls, klasteris un RadioInfo UDP diapazonu dekoderiem seko attālajam raiduztvērējam.
- **PTT**: no programmas (makro, balss ziņojumi, TUNE, manuāls PTT); YA-CONTEST to atjauno ik pēc 250 ms, un serveris to pats atlaiž pēc 1 sekundes bez atjaunošanas (savienojums pārtrūcis raidīšanas laikā). Datora PTT metode (DTR/RTS, VOX) šeit nav nozīmīga: PTT vienmēr iet caur serveri.
- **CW**: makro un ierakstītais teksts tiek sūtīti kā teksts, ar YA-CONTEST ātrumu. Serveris to raida ar tur izvēlēto metodi (raiduztvērēja keyer caur CAT vai manipulācija ar DTR/RTS): YA-CONTEST tas nav jāzina. Apakšējā joslā («Remoto…» padomā) un iestatījumos redzams, kā strādā serveris, piemēram, «PTT CAT · CW via CAT».
- **Audio austiņās**: uztveršana pienāk saspiesta (Opus, 16 kbit/s, 8 kHz) un nonāk CW un RTTY dekoderos, ūdenskritumā un **datoram pieslēgtajās austiņās** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC (Iestatījumi › Raiduztvērējs › IP-TRX-CTRL › Datora austiņas)). Ar ieslēgtu trokšņu slāpēšanu (Ctrl+Shift+N) SSB, AM un FM režīmā tas iet caur RNNoise.
- **Mikrofons un ziņojumi**: SSB, AM un FM režīmā PTT laikā datora mikrofons iet uz raiduztvērēju; balss ziņojumi (WAV), AFSK un TUNE iet pa tīkla audio, un tiem ir priekšroka pār mikrofonu.
- **Panadapteris** (platjoslas plūsma, neobligāta): raiduztvērēja spektrs, ja serveris to nodrošina (serverī: Iestatījumi › Panadapteris). Panadaptera avots: «Spettro della radio» (Raiduztvērēja spektrs).

> ℹ Svarīgi: Attālā raiduztvērēja audio dzirdams tikai austiņās vai skaļruņos, **kas pieslēgti datoram**. Raiduztvērējs ir tālu: tā austiņu ligzda un skaļrunis ir stacijā.

**Attālā raiduztvērēja vadība.** Panelī zem raiduztvērēja joslas, kamēr serveris ir pieslēgts, ir:
- **ATU**: raiduztvērēja antenas skaņotājs, ieslēgts vai atslēgts (serveris 0.6.3 vai jaunāks; neaktīvs, ja raiduztvērējs par to neziņo);
- **FIL**: raiduztvērējā tiešām iestatītais filtra platums; klikšķiniet, lai mainītu;
- **Atbloķēt SWR**: parādās, kad serveris apturējis raidīšanu augsta SWR dēļ. Pārbaudiet antenu, tad atbloķējiet.

Ja skaņotājs ir pieejams, poga **TUNE** sāk attālā raiduztvērēja skaņošanu. Ar serveri **0.6.3** skaņošana var uz dažām minūtēm bloķēt raidīšanu: atjauniniet serveri uz 0.6.4. Attālās stacijas rotatori aprakstīti sadaļā «Rotatori» (serveris 0.6.5 vai jaunāks).

**Nekāda QSY raidīšanas laikā.** Raidīšanas laikā (programmas PTT vai raiduztvērējs raida pēc servera ziņām) frekvence, režīms un split nemainās: programma par to brīdina. Arī serveris to atsaka (IP-TRX-CTRL opcija «nekādas frekvences maiņas raidīšanas laikā»).

**Servera sagatavošana (vienreiz).**
1. Raiduztvērēja datorā instalējiet IP-TRX-CTRL (versija 0.3.6 vai jaunāka; pārbaudīta 0.5.4) un iestatiet to kā **serveri** ar raiduztvērēju un audio.
2. **Impostazioni › PORTE APERTE SUL ROUTER** (Iestatījumi › MARŠRUTĒTĀJĀ ATVĒRTIE PORTI) izvēlieties divus fiksētus portus, **Controllo** (Vadība, TCP) un **Audio** (TCP un UDP), un nospiediet **Usa queste porte** (Lietot šos portus). Bez fiksētiem portiem serveris katrā startā izvēlas jaunus, un YA-CONTEST tos nezinātu.
3. No ārpuses: stacijas maršrutētājā pārsūtiet abus portus uz servera datoru (vai izmantojiet VPN). Lokālajā tīklā nekas nav vajadzīgs.

**YA-CONTEST pieslēgšana.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Iestatījumi › Raiduztvērējs, manipulators un audio › Savienojums): «IP-TRX-CTRL (server remoto)».
2. Cilne **IP-TRX-CTRL**: servera adrese (IP, nosaukums vai VPN adrese), vadības ports un audio ports.
3. **Abbinamento** (Sapārošana), tikai vienreiz: serverī atveriet «Abbina un nuovo client» (Sapārot jaunu klientu) un ierakstiet YA-CONTEST **10 ciparu skaitli** (derīgs 10 minūtes), tad **Abbina** (Sapārot). Alternatīvi servera **fiksēto 12 ciparu kodu**, ja tas ir ieslēgts (šādi sapārotie klienti parasti sāk **tikai klausīšanās** režīmā: tos iespējo serverī). Salīdziniet parādīto pirkstu nospiedumu (piem., «BA7E 5C3B AB82 5F24») ar servera nospiedumu, tad **OK**.
4. Izvēlieties datora austiņas un mikrofonu un **Flusso a banda larga** (Platjoslas plūsma).

Automātiskās servera meklēšanas MQTT brokeros, portu cikla un UPnP no IP-TRX-CTRL grafiskā klienta YA-CONTEST nav: adresi un portus ieraksta ar roku.

**Platjoslas plūsma: Automatico / Sempre / Mai (Automātiski / Vienmēr / Nekad).** Komandas un audio austiņās iet vienmēr; panadapteris (un nedaudz labāks audio uz raiduztvērēju, Opus 24 nevis 16 kbit/s) tikai tad, ja līnija iztur.
- **Automatico** (Automātiski, ieteicams): ik pēc 2 sekundēm programma mēra aizturi (ping), trīci (jitter) un audio zudumus, kā arī cik liela daļa gaidītā audio pienāk. Ja divos mērījumos pēc kārtas zudumi pārsniedz 3 %, trīce 40 ms, aizture 400 ms vai pienāk mazāk nekā 85 % audio, platjosla tiek **apturēta**: paliek tikai komandas un audio austiņās. Tā atgriežas pēc 10 sekundēm labas līnijas (zudumi zem 1 %, trīce zem 20 ms, aizture zem 250 ms); katra jauna apturēšana divkāršo gaidīšanu (līdz 2 minūtēm), lai panadapteris nemirgotu. Tās ir tās pašas robežas kā IP-TRX-CTRL 0.6.0.
- **Sempre** (Vienmēr): panadapteris iet arī pa sliktu līniju (var atņemt joslu audio).
- **Mai** (Nekad): tikai komandas un audio austiņās (lēnas mobilās līnijas, maksa par patēriņu).

**Apakšējā joslā** parādās «Remoto: banda larga» (Attāli: platjosla) vai «Remoto: solo comandi e audio» (Attāli: tikai komandas un audio, izcelts), ar mērījumiem padomā; panadapterī, kamēr spektrs nav pienācis, iemesls («banda larga sospesa, collegamento instabile», platjosla apturēta, nestabils savienojums).

**Citi klienti.** IP-TRX-CTRL serveris ļauj raidīt vienam operatoram vienlaikus. Ja kāds jau ir pieslēdzies, YA-CONTEST saņem «serveris aizņemts» un pats mēģina vēlreiz ik pēc 30 sekundēm vai pāriet **tikai klausīšanās** režīmā (audio un raiduztvērējs, bez raidīšanas). Ja pie raiduztvērēja raida vietējais operators, serveris uz dažām minūtēm bloķē attālo raidīšanu un par to paziņo.

**Drošība.**
- Visa datplūsma (komandas, audio, spektrs) ir šifrēta ar **AES-256-GCM**; katrai sesijai ir jaunas atslēgas (ECDH P-256 apmaiņa, autentificēta ar sapārošanas atslēgu: kas nozagtu atslēgu, nevarētu atšifrēt agrāk ierakstītas sesijas).
- **Sapārošanas atslēga** glabājas YA-CONTEST iestatījumos (impostazioni.json un tā kopijās `.buona` un `.illeggibile`) tāpat kā raiduztvērēju un pakalpojumu paroles: nedodiet šos failus citiem. Piekļuves atsaukšana: serverī tam klientam «atsaukt piekļuvi», YA-CONTEST «Dimentica» (Aizmirst).
- Skaitļi un atslēgas nekad nenonāk žurnālfailos: `diagnosi/remoto.log` ir tikai līnijas stāvokļi un mērījumi.
- Servera **fiksētais kods** ir ērts, bet mazāk drošs nekā pagaidu skaitlis: dodiet to tikai uzticamiem cilvēkiem. Pēc pārāk daudziem nepareiziem kodiem serveris aptur sapārošanu.
- Internetā atvērtie servera porti pieņem tikai sapārotus klientus; ar VPN tie nav jāatver.
- Par CW un PTT vienmēr lemj serveris: maksimālais raidīšanas laiks, SWR aizsardzība (raidīšana bloķēta pie augsta SWR, atbloķē serverī), vietējā operatora priekšroka.

### SDRplay CW uztveršanā un diversity

Kā NBMODES-IC8TEM, SDRplay uztvērējs (RSP1A, RSPdx, RSPduo…) var palīdzēt raiduztvērējam CW uztveršanā. Vajadzīgs SDRplay API, ko instalē no SDRplay vietnes: tas nav iekļauts YA-CONTEST. To ieslēdz **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Iestatījumi › Raiduztvērējs, manipulators un audio… › SDRplay CW uztveršanā), ar ieslēgtu CW dekoderi.

- SDR pats seko raiduztvērēja frekvencei. Tā centrs atrodas 25 kHz blakus signālam, lai traucējums centrā to neaizsegtu.
- **LO lock** (pēc noklusējuma ieslēgts, kā SDRuno poga LO LOCK): SDR centrs (LO) paliek uz vietas un pārvietojas tikai kanāls; no jauna centrē tikai tad, kad frekvence iziet no uztveramās joslas. Izslēgts: no jauna centrē arī tad, kad signāls tuvojas centram.
- No IQ iegūst CW kanālu, ar filtru tikpat platu kā raiduztvērējam un tajā pašā tonī (pitch).
- **Diversity** ieslēgta: raiduztvērējs un SDR strādā kopā. Programma nepārtraukti mēra aizturi starp abiem (skaņas karte pret USB) un to kompensē; ik pēc 10 ms dekoderis klausās uztvērēju ar labāko signālu un pārslēdzas ātrāk nekā piektdaļā sekundes, kad viens no abiem izbalē (fading). CW rindā redzams, kurš uztver, abu signāla un trokšņa attiecība un aizture.
- Diversity izslēgta: dekoderis klausās tikai SDR.

> ℹ Piezīme: Diversity strādā ar raiduztvērēja audio no skaņas kartes. Ar tīkla raiduztvērējiem (LAN audio) SDR var izmantot vienu pašu.

**TCI un ExtIO.** Panadapterim un skimeriem ir četri I/Q avoti: SDRplay, IC-7610 (tālāk), TCI un ExtIO. Avotu izvēlas logā **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Iestatījumi › Raiduztvērējs, manipulators un audio… › Panadapters › I/Q avots).

- **TCI (SunSDR un saderīgie)**: I/Q pienāk no ExpertSDR pa tīklu, bez citām programmām. Ieslēdziet TCI programmā ExpertSDR, pārbaudiet **Indirizzo TCI** (TCI adrese), pēc tam izvēlieties **TCI: ricevitore** (TCI: uztvērējs; 0 = pirmais) un **TCI: larghezza dell'I/Q** (TCI: I/Q platums; 48, 96, 192 vai 384 kHz). Spektra centrs ir tāds pats kā ExpertSDR; YA-CONTEST to pārvieto tikai tad, ja raiduztvērēja frekvence iziet ārpus uztvertās joslas. Ja savienojums pārtrūkst, programma pati mēģina vēlreiz.
- **ExtIO (Winrad/HDSDR DLL, tikai Windows)**: laukā **ExtIO: DLL del ricevitore** (ExtIO: uztvērēja DLL) ierakstiet ceļu uz ražotāja doto 32 vai 64 bitu DLL. DLL nav iekļauta YA-CONTEST un darbojas atsevišķā programmā: ja tā uzkaras, žurnāls turpina darboties. **ExtIO: finestra della DLL** (ExtIO: DLL logs) parāda tās vadības elementus (pastiprinājums, antena, iztveršanas frekvence); tās iestatījumi tiek saglabāti nākamajai reizei.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Skats › Panadapters (SDRplay / IC-7610)…) atver atsevišķu logu (to var pārvietot uz citu ekrānu) ar visas SDR uztvertās joslas (pēc noklusējuma 192 kHz) spektru (augšā) un ūdenskritumu (apakšā), arī ārpus CW: ja SDR vēl nav ieslēgts, tas tiek ieslēgts panadapteram. Logs atveras tikai tad, kad to izvēlaties: ja izvēlētā avota nav, tas izmanto raiduztvērēja spektru vai, ja arī tā nav, raiduztvērēja audio.

- skala augšā ir patiesajā frekvencē, arī ar transverteriem (raiduztvērēja vai SDR);
- **oranžā līnija** ir raiduztvērēja frekvence; zem peles raustīta līnija rāda šī punkta frekvenci;
- **klikšķis** uz signāla: raiduztvērējs pāriet uz šo frekvenci (ar raiduztvērēja transverteru – uz pareizo starpfrekvenci);
- **tālummaiņa**: platuma izvēlne (**viss**, 100, 50, 20, 10, 5 vai **3 kHz**) sašaurina spektru ap raiduztvērēja frekvenci; arī ar **+ / −** vai **Ctrl + ritenītis**. Zem aptuveni 30 kHz ar SDR vai ar IC-7610 I/Q spektrs tiek pārrēķināts smalkāk, un divas CW stacijas ar 50 Hz atstarpi redzamas atsevišķi; ja spektru jau gatavu dod raiduztvērējs, palielinās tikai zīmējums. Skats seko raiduztvērējam, un izvēlētais platums saglabājas;
- **peles ritenītis**: skalas dinamika (no 20 līdz 100 dB); **Shift + peles ritenītis**: bāzes līmenis;
- ar ieslēgtu **LO lock** logs paliek uz vietas, kamēr raiduztvērējs pārvietojas uztvertās joslas iekšienē; tas pārvietojas tikai tad, kad frekvence iziet ārpus malām.

**Split no panadaptera.** **Labais klikšķis** spektra punktā: radio raida šajā frekvencē un paliek uztveršanā tur, kur ir (split ar VFO B, caur Hamlib vai rigctld). Raidīšanas frekvence ir **sarkanā raustītā līnija** (ar «TX» un frekvenci apakšā un augšējā joslā). Lai izslēgtu split: **labais klikšķis uz sarkanās līnijas** vai poga **Split off**. Ja raidīšana bāku segmentos ir bloķēta (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Iestatījumi › Raiduztvērējs, manipulators un audio… › Transverteris › Bākas)), split šajos segmentos tiek noraidīts ar brīdinājumu; split režīmā bāku bloķēšana pārbauda raidīšanas, nevis uztveršanas frekvenci. Raidīšanas laikā split nav.

**Spoti spektrā.** Klastera spoti parādās virs spektra savā frekvencē, kā band map: izsaukuma signāls krāsots pēc stāvokļa (reizinātājs, atkārtots pārsvītrots, jauns), uzraksti izkārtoti vairākās rindās, lai nepārklātos (kuriem nepietiek vietas, paliek kā svītriņa pie frekvences). **Klikšķis uz izsaukuma signāla** = QSY, izsaukuma signāls laukā un S&P, kā band map; pele virs uzraksta parāda, kas to spotoja, un komentāru. Joslas lauks **Spot** tos paslēpj.

**UĪV sacensības: ON4KST tērzētava un klasteris.** Kad modulis **YA-CONTEST-VHF** ir atvērts un savienots ar ON4KST tērzētavu, ziņojumi ar sacensību diapazona frekvenci («QRV 144.300», «cq 144,050 cw», «144300», arī saīsinājums «.370», kas der pašreizējā diapazonā) nonāk panadapterī: stacija parādās spektrā ar **violetu** uzrakstu un rāmi. UĪV sacensībās (diapazoni no 50 MHz uz augšu) labajā pusē ir **kolonna** ar ON4KST ziņojumiem ar frekvenci (atzīmēti KST) un diapazona klastera spotiem, jaunākie augšā; klikšķis uz rindas = QSY un izsaukuma signāls laukā. Lauks **Elenco** (Saraksts) to rāda vai paslēpj. Ja nevēlaties, lai tērzētavas teksts pārvietotu stacijas, VHF moduļa iestatījumos izslēdziet **Atpazīt ziņojumos paziņotās frekvences**.

**Ātrums, vidējošana un krāsas.** Panadaptera joslā un **Impostazioni › Radio, keyer e audio… › Panadapter** (Iestatījumi › Raiduztvērējs, manipulators un audio… › Panadapters):

- **righe/s** (rindas/s): ūdenskrituma ātrums (no 2 līdz 40 rindām sekundē);
- **media** (vidējais): spektra vidējošana aptuveni N rindās (1 = nav): mierīgāka līnija labāk parāda vājus signālus;
- ūdenskrituma **colori** (krāsas): **blu notte** (nakts zila) (noklusējums) un **NBMODES default**, tās pašas, kas NBMODES-IC8TEM, tālāk klasiskā, uguns, pelēkās, fosfors, varavīksne; spektra līnija ir zaļa kā NBMODES-IC8TEM.
- **scala fissa** (fiksēta skala) (pati nepielāgojas): **bāzes līmenis** (dB) ir ūdenskrituma tumšākā krāsa un spektra apakša, **dinamika** (dB) sniedzas no bāzes līmeņa līdz gaišākajai krāsai. **base − / base +** (vai **Shift + peles ritenītis**) pārbīda bāzes līmeni, **peles ritenītis** maina dinamiku; **base = rumore** (bāze = troksnis) vienreiz iestata bāzes līmeni nedaudz zem pašreizējā trokšņa, pēc tam tas paliek nemainīgs. Lauks **Auto** (pēc noklusējuma izslēgts) liek bāzes līmenim sekot troksnim. Līmenis un dinamika tiek saglabāti.

Atverot ūdenskritums pildās no augšas: apakšā ir paletes zemākā krāsa, līdz vēsture sasniedz apakšu. Ar izvēles rūtiņu **Vienmēr redzams** panadapters kopā ar programmu pats atveras no jauna tajā pašā vietā un paliek virs galvenā loga. **Skats › Žurnāls augšā un spektrs apakšā** izvieto abus logus vienu virs otra pa visu ekrānu (vajag vismaz 1000 punktu augstu ekrānu).

**CW skimeris.** Gan ĪV, gan UĪV, sacensībās, kurās ir CW, un ar visiem četriem I/Q avotiem, kamēr SDR uztver (panadapters atvērts vai CW uztveršana no SDR), YA-CONTEST pats dekodē visa uztvertā diapazona CW: atrod šauros nesējus virs trokšņa (vispirms stiprākos, pēc noklusējuma līdz 24 vienlaikus), katru dekodē ar klasisko dekoderu un iegūst no tiem izsaukuma signālus. **UĪV diapazonos nav nepieciešams, lai stacija sauktu CQ:** tiek rādīti arī sakara laikā nolasītie izsaukuma signāli, pat ja ar citur pagrieztu antenu dzirdat tikai vienu no abām stacijām. Tā varat pagriezt antenu un mēģināt ar kādu no tām nodibināt sakaru. ĪV diapazonos tas, kurš atbild citai stacijai, band map nenonāk. Izvēle ir **Filtri › Skimmer: anche chi è in QSO** (Filtri › Skimeris: arī stacijas, kas ir QSO) (11. nodaļa). Saucējam ir **pilns** rombs un uzraksts «CQ»; stacijai, kas ir sakarā, ir **tukšs** rombs un «in QSO» (sakarā) (ne vienmēr ir zināms, kura no abām raida: «IK1ABC 599012» saka IK1ABC korespondents). Katrs izsaukuma signāls tiek **pārbaudīts**: ja tas ir zināms (MASTER.SCP, lokatoru datubāzes, žurnāls, band map, ON4KST tērzētava), tas tiek pievienots uzreiz; ja tas nav zināms, tas tiek pievienots tikai tad, ja nolasīts divreiz vai sauc CQ, un tam ir «?», līdz to atkal sadzird pēc vairāk nekā minūtes. Kļūdainas jau pārbaudītas stacijas kopijas tajā pašā frekvencē tiek atmestas. Tūlīt pēc tam raidītais lokators tiek likts blakus (SKM JN45). Skimera spotiem pirms izsaukuma signāla ir **gaišzils rombs** (pilns vai tukšs) un labajā pusē «SKM» ar ātrumu; panadapterī uzrakstam ir raustīts rāmis, bet sānu kolonnā – apzīmējums SKM. Frekvence ir nesēja patiesā frekvence (ar transverteriem). Izsaukuma signāli, kas beidzas ar **/B**, ir **bākas**, tāpat kā visas dekodēšanas bāku segmentos (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): **dzintara** krāsā, slīprakstā, ar uzrakstu «beacon»; tās nav ne jaunas, ne reizinātāji, Ctrl+Augšup/Lejup tās izlaiž, un klikšķis tikai aizved radio tās noklausīties, bez izsaukuma signāla laukā. Tas pats attiecas uz bākām, kas pienāk no klastera: tās atpazīst pēc /B, pēc segmenta vai pēc vārda «beacon» komentārā. Ja skimeris ir izslēgts, tas **ieslēdzas pats**, kad spektrā redzami CW signāli (iestatījumos **CW skimeris automātiski**); ja to izslēdzat ar roku, tas paliek izslēgts līdz nākamajai palaišanai. Panadaptera joslas lauks **Skimmer CW** to ieslēdz vai izslēdz (blakus: atvērtie kanāli un atrastie izsaukuma signāli); **Impostazioni › Radio, keyer e audio… › Panadapter** (Iestatījumi › Raiduztvērējs, manipulators un audio… › Panadapters) ir arī **kanālu** skaits un **minimālais SNR** (pēc noklusējuma 10 dB, mērīts aptuveni 100 Hz kanālā). Dekodēšana labi tiek galā ar signāliem no aptuveni 6 dB virs trokšņa 500 Hz joslā; zemāk, vai ar stipru QSB un nevienmērīgu manipulēšanu ar roku, tā var pazaudēt rakstzīmes vai tās sajaukt: izsaukuma signāls ar «?» band map, iespējams, ir kļūdains (tā nav MASTER.SCP, bet līdzīgs ir).

**Balsis SSB.** Ar atvērtu panadapteri sacensībās, kurās ir SSB, programma pēc spektra atpazīst, kur kāds runā, neklausoties balsi, un band map šajā frekvencē ieliek **SSB?**. Ja aizņemtā josla sasniedz 1500 Hz, frekvence tiek piešķirta SSB: atzīme kļūst par **SSB** ar platumu blakus, un spektrā redzams aizņemtais posms. Klikšķis (vai Ctrl+↑/↓) noskaņo raiduztvērēju uz turieni, neko neierakstot laukā. Atzīme nepasaka, kas tas ir. 500 Hz robežās no stacijas, kas jau nostrādāta S&P režīmā un redzēta pirms mazāk nekā pusstundas, tā kļūst pelēka, «forse IK2ABC» (varbūt IK2ABC): Ctrl+↑/↓ to izlaiž, bet klikšķis tik un tā aizved uz turieni, jo tā var būt cita stacija. Pelēko krāsu izslēdz izvēlnē **Filtri**. Atzīme pazūd 20 sekundes pēc pēdējās balss un atgriežas, ja kāds atkal runā. To izslēdz ar **Filtri › Atzīmēt panadapterī redzētās balsis (SSB?)**; sekundes maina sadaļā **Iestatījumi › Tīkls… › Band map**. Vajag signālus aptuveni 6–10 dB virs trokšņa un vismaz 12 kHz platu spektru; frekvence ir pareiza ar aptuveni 100–200 Hz precizitāti. Darbojas arī no VHF moduļa panadaptera.

**RTTY skimeris.** Ar tiem pašiem četriem avotiem sacensībās, kurās ir RTTY, tas atrod toņu pārus ar 170 Hz atstarpi un vienlaikus dekodē līdz 8 stacijām ar ātrumu 45,45 Bd. Izsaukuma signāli nonāk band map pēc tiem pašiem noteikumiem kā CW skimerim, ar komentāru «RTTY». Spota frekvence ir **mark** toņa frekvence: ar vienu klikšķi raiduztvērējs nonāk pareizajā vietā gan FSK, gan AFSK režīmā LSB. To ieslēdz un izslēdz atsevišķi ar lauku **Skimmer RTTY** panadaptera joslā vai iestatījumos.

**Raiduztvērēja spektrs ar Kenwood un Yaesu.** Ar avotu «Spettro della radio» (Raiduztvērēja spektrs) panadapteris rāda raiduztvērēja spektroskopu arī ar šiem modeļiem. CAT turpina darboties kā līdz šim.

- **Kenwood TS-890S un TS-990S tīklā**: pietiek ar LAN savienojumu. Tas ir ātrākais ceļš.
- **Kenwood TS-890S un TS-990S pa USB**: vajadzīgs koplietots ports (iekšējais tilts) un 115200 bodi gan raiduztvērējā, gan iestatījumos. TS-890S sūta aptuveni vienu rindu sekundē: ar to pietiek, lai vērotu diapazonu, bet ne skimerim. Raiduztvērējā spektram jābūt ieslēgtam; TS-890S izslēdziet EXPAND.
- **Yaesu FT-710**: spektrs nāk pa to pašu USB kabeli, taču vajadzīgas FTDI bibliotēkas **D2XX** un **LibFT4222**. Lejupielādējiet tās no FTDI vietnes (tās nav iekļautas YA-CONTEST) un ierakstiet mapi laukā **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: FTDI bibliotēkas). Raiduztvērējā iestatiet **SCU-LAN10** uz ON (OPERATION SETTING › GENERAL), izslēdziet to, ieslēdziet no jauna, pēc tam atvienojiet un atkal pievienojiet USB kabeli. Pienāk aptuveni 11 rindas sekundē.
- **Yaesu FTDX10 un FTDX101**: pa USB kabeli spektrs nenāk. Vajadzīgs adapteris aizmugurējā ACC ligzdā, piemēram, tāds kā MM5AGM projektā Yaesu_ACC_Spectrum. Izvēlieties tā portu laukā **Yaesu: porta dell'adattatore** (Yaesu: adaptera ports): tas atšķiras no CAT porta. Pienāk 25 rindas sekundē; FTDX101 gadījumā redzams uztvērējs Main.
- **Yaesu FTX-1 un FT-991**, **Kenwood TS-590**: tie nesūta spektru uz datoru. Tīkla kārba SCU-LAN10 netiek atbalstīta.

> ⚠ Uzmanību: šie avoti ir izmēģināti ar simulētiem raiduztvērējiem un Yaesu gadījumā ar īstu raiduztvērēju ierakstiem, bet vēl ne ar pievienotu raiduztvērēju. Pārbaudiet, vai zināmas frekvences signāls parādās pareizajā vietā.

**CW skimeris no spektroskopa (beta).** Paredzēts raiduztvērējiem, kas rāda spektru, bet neļauj to klausīties, piemēram, IC-7300. Bez SDR tas nolasa CW no spektroskopa rindām: Icom ar spektroskopu pa USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom tīklā, IP-TRX-CTRL vai iepriekš uzskaitītajiem Kenwood un Yaesu raiduztvērējiem. Izvēlieties avotu «Spettro della radio» (Raiduztvērēja spektrs): skimeris ieslēdzas pats, kad spektrs ir platāks par 3 kHz, un to izslēdz ar lauku **Skimmer CW dallo scopio (beta)** (CW skimeris no spektroskopa (beta)). Ar Icom pa USB vajadzīgs koplietots ports (iekšējais tilts), 115200 bodi un raiduztvērējā **CI-V USB Port** jāiestata uz «Unlink from [REMOTE]». Ar DeepCW lielākais nolasāmais ātrums ir aptuveni viens vārds minūtē uz katru rindu sekundē (ar 25 rindām – aptuveni 25 vārdi minūtē); ar klasisko dekoderu, kas ir vienīgais Windows 7 sistēmā, – apmēram uz pusi mazāks. Blakus laukam redzams, cik rindu sekundē pienāk, un lielākais ātrums.

**SDR pie raiduztvērēja IF ligzdas.** Dažiem raiduztvērējiem ir IF izeja SDR uztvērējam: Elecraft K3 – 8215 kHz. Kā avotu izvēlieties SDRplay vai ExtIO, atzīmējiet **SDR sulla presa IF della radio** (SDR pie raiduztvērēja IF ligzdas) un ierakstiet frekvenci laukā **IF della radio (kHz)** (raiduztvērēja IF). SDR paliek uz IF arī tad, kad maināt frekvenci (QSY): patiesās frekvences aprēķina programma. Klikšķis spektrā pārvieto raiduztvērēju par pareizo starpību, un skimeru spotiem ir staciju patiesā raidīšanas frekvence.

- **Verso dello spettro sulla IF** (spektra virziens IF): ja stacija, kas ir augstāk par raiduztvērēja frekvenci, redzama zemāk, izvēlieties pretējo virzienu;
- **Tara qui** (kalibrēt šeit): raiduztvērēja IF nedaudz nobīdās atkarībā no modulācijas un filtra. Precīzi, līdz nulles sitieniem, noskaņojiet spēcīgu staciju (SSB un RTTY gadījumā – nesēju) un panadaptera joslā nospiediet **Tara qui**: programma izmēra starpību un saglabā to šai modulācijai. Korekcijas var arī ierakstīt ar roku iestatījumos.

**Icom 12 kHz IF (beta).** IC-7300, IC-7300MK2, IC-705 un IC-9700 var audio vietā pa USB kabeli sūtīt 12 kHz IF. Ar avotu «IF 12 kHz di una Icom sul cavo USB» (Icom 12 kHz IF pa USB kabeli) var redzēt un dekodēt aptuveni 10 kHz ap raiduztvērēja frekvenci. Šī izeja ir aiz filtra, kas CW režīmā ir šaurs: tāpēc raiduztvērējs uztver **AM** režīmā un katram ziņojumam atgriežas **CW**, pēc tam atkal AM. Tādēļ ziņojums sākas ar nelielu aizkavi. CW klausās datora austiņās, nevis raiduztvērējā. Izejot no CW vai aizverot panadapteru, raiduztvērējs atgriežas iepriekšējā stāvoklī.

**IF ieslēdzas un izslēdzas kopā ar režīmu.** Pārejot uz CW, programma nolasa no radio, vai USB izeja jau ir uz IF, un maina to tikai vajadzības gadījumā. Izejot no CW, tā atgriež to uz skaņu (AF) un pārbauda, vai radio to izdarīja. Atgriežoties CW, IF ieslēdzas pati. Ja programma aizvērās nepareizi un radio palika AM, nākamajā palaišanā tā atgriež to CW un paziņo. Ar **Icom IF 12 kHz: anche in RTTY (beta)** tas viss attiecas arī uz RTTY.

**Kas tevi sauc split režīmā.** HF, RUN un ar ieslēgtu split panadaptera kolonna **Elenco** rāda, kas tevi sauc: izsaukuma signālu, frekvenci un stiprumu. Vispirms reizinātāji un jaunie; jau nostrādātie ir pelēki, beigās. Ar klikšķi tu klausies tur, un izsaukuma signāls nonāk laukā; raidīšana paliek vietā. Skimmerim jābūt ieslēgtam.

**Raiduztvērēja audio.** Rāda tikai aptuveni 3 kHz no filtra joslas. Tas ir rezerves variants, kad nav nekā cita; šeit darbojas audio skimeris (7. nodaļa).

**Ja izvēlētā avota nav vai tas apstājas**, panadapters pats pāriet uz rezerves variantu. Kad avots atgriežas, programma par to paziņo un aptur panadapteru: kad jums ērti, joslā nospiediet **Riapri con…** (Atvērt no jauna ar…).

> ⚠ Uzmanību: IF ligzda un 12 kHz IF ir izmēģinātas tikai ar simulētiem signāliem un raiduztvērējiem. Pirmajā mēģinājumā pārbaudiet, vai stacija ar zināmu frekvenci parādās pareizajā vietā.

Aizverot logu, SDR izslēdzas, ja tas nav vajadzīgs CW.

### IC-7610: I/Q no USB 3 porta panadapteram un skimerim

IC-7610 aizmugurē ir **USB 3** ligzda, kas sūta uztvērēja I/Q: 1,92 miljoni paraugu sekundē, t. i., aptuveni **±960 kHz** ap radio frekvenci. YA-CONTEST to var izmantot SDRplay vietā kā **panadaptera** un **CW un RTTY skimeru** avotu: tas pats spektrs, ūdenskritums, spotu uzraksti, klikšķis = QSY, labā poga = split, tālummaiņa. ĪV redzams gandrīz viss diapazons; UĪV, kad radio strādā transvertera starpfrekvencē, skala rāda patiesās frekvences (144 MHz, nevis 28 MHz), pateicoties radio transverterim (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Iestatījumi › Raiduztvērējs, manipulators un audio… › Transverteris › Tabula pa diapazoniem…)). Skimeri ar IC-7610 darbojas aptuveni ±200 kHz ap radio frekvenci (to I/Q tiek samazināts līdz 480 kS/s, lai nenoslogotu datoru). Diversity CW kanāls joprojām ir tikai SDRplay.

**Kas nepieciešams.**

- **FTDI D3XX draiveris** (IC-7610 USB 3 ligzda ir FTDI FT60x mikroshēma, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). To instalē lietotājs no FTDI vietnes (lapa «D3XX drivers»): Windows – FTD3XX.dll, Linux – libftd3xx.so, macOS – libftd3xx.dylib. **Tas nav iekļauts YA-CONTEST**, un programma to ielādē tikai tad, ja tas ir; bez tā IC-7610 panadapters paziņo, ka tā trūkst, un pārējā programma darbojas kā vienmēr. Icom draiveri izplata arī savā I/Q pakotnē HDSDR programmai (jāpārbauda ar instalēto versiju).
- **Labs USB 3 kabelis**, pievienots **tieši** datoram, bez centrmezgla. Ja ierīce pēc kāda laika pazūd, pievienojiet kabeli no jauna vai izslēdziet un atkal ieslēdziet radio.
- Radio CAT, pievienots kā parasti (USB 2, LAN vai COM): spektra centrs ir caur CAT nolasītā frekvence.
- Neviena cita programma (HDSDR vai līdzīga) tajā pašā laikā nedrīkst turēt atvērtu I/Q portu.

**Iestatījumi** (**Impostazioni › Radio, keyer e audio… › Panadapter** (Iestatījumi › Raiduztvērējs, manipulators un audio… › Panadapters)):

- **Sorgente I/Q** (I/Q avots): izvēlieties **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: D3XX bibliotēka): tukšs = bibliotēku meklē standarta ceļos; citādi fails (piem., `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) vai mape, kurā tā atrodas. Blakus rakstīts, vai bibliotēka ir atrasta;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: centra nobīde (Hz)) un **IC-7610: spettro invertito** (IC-7610: apgriezts spektrs): sk. tālāk.

Atverot panadapteru, YA-CONTEST atver USB 3 ligzdu, ieslēdz radio I/Q izeju (CI-V komanda 1A 0B 01) un aizverot to vienmēr izslēdz (1A 0B 00), arī izejot no programmas. Ja radio nav vai kabelis atvienojas, panadapters to uzraksta un pats mēģina vēlreiz ik pēc 3 sekundēm. Kad radio maina frekvenci, spektra centrs tai seko, un ūdenskritums slīd uz sāniem, nevis sāk no jauna.

**Jāpārbauda pirmajā izmēģinājumā ar radio.** Divas lietas nevarēja izmēģināt bez IC-7610:

1. **Kur ir centrs.** YA-CONTEST par I/Q centru uzskata caur CAT nolasīto radio frekvenci (VFO MAIN). Noskaņojiet zināmu signālu (bāku, kalibratora nesēju, CW staciju nulles sitienos) un paskatieties, vai radio oranžā līnija krīt uz signāla. Ja signāls šķiet nobīdīts par nemainīgu lielumu, ierakstiet starpību laukā **spostamento del centro (Hz)** (centra nobīde (Hz)) (pozitīva, ja I/Q centrs ir virs radio frekvences). Pārbaudiet arī, vai I/Q seko MAIN vai SUB uztvērējam un radio rādītajai frekvencei (piemēram, CW režīmā vai ar RIT); ja tas seko SUB, darba frekvenci turiet uz MAIN.
2. **Apgriezts spektrs.** Paceliet radio frekvenci par dažiem kHz: signāliem spektrā jāpārvietojas pa kreisi. Vai arī iestatiet radio dažus kHz zem zināma signāla: tam jāparādās pa labi no oranžās līnijas. Ja ir otrādi, atzīmējiet **spettro invertito** (apgriezts spektrs).

**Linux: USB ierīces atļaujas.** Bez atļaujām IC-7610 ir redzams, bet neatveras (panadapters to paziņo). Kā administrators izveidojiet failu `/etc/udev/rules.d/60-ic7610.rules` ar rindu, kas piešķir piekļuvi jūsu lietotāja grupai, nevis visiem (nekāda `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Pēc tam `sudo udevadm control --reload-rules && sudo udevadm trigger`, pārbaudiet, vai esat grupā (`groups`; ja ne: `sudo usermod -aG plugdev $USER` un pierakstieties no jauna), un pievienojiet kabeli no jauna. `plugdev` vietā varat izmantot atsevišķu grupu, kurai pieder tikai jūsu lietotājs.

> ℹ Piezīme: USB 3 ligzdas protokols (CI-V komandas caurulē 0x02, atbildes 0x82, 16 bitu I/Q 0x84) ir tas, ko dokumentējis Kristofa Berga DF7CB projekts ic7610ftdi (MIT licence). Ja vidē iestatīts YA_FAKE_IC7610=1, IC-7610 panadapters izmanto simulētu radio, lai saskarni varētu izmēģināt bez radio.

### Transverters

**Impostazioni › Radio, keyer e audio… › Transverter** (Iestatījumi › Raiduztvērējs, manipulators un audio… › Transverters):

- **Tabella per banda…** (Tabula pa diapazoniem…): norāda, kuros diapazonos raiduztvērējs strādā ar transverteru un ar kādu oscilatoru (skat. zemāk). Raiduztvērējs strādā starpfrekvencē (piem., 28 MHz), un transverters pārnes uz diapazonu (piem., 144 MHz ar oscilatoru 116 MHz). Programma rāda, reģistrē un sūta uz klasteri patieso frekvenci; kad maināt frekvenci (bandmap, izsaukuma signāla lauks, makro), raiduztvērējs saņem pareizo starpfrekvenci.
- **SDR sulla IF della radio** (SDR uz raiduztvērēja starpfrekvences) (pēc noklusējuma ieslēgts): SDR, kas pieslēgts raiduztvērēja transvertera starpfrekvencei, veic to pašu atņemšanu, RF − oscilators: ar 144,350 MHz un oscilatoru 116 MHz SDR pāriet uz 28,350 MHz, nevis uz 144,350.
- **Sull'SDR** (Uz SDR): SDR, kas uztver aiz sava transvertera (tam ir priekšroka pār rūtiņu augstāk).
- **Oscillatore sopra** (Oscilators augšā): transverteriem, kuros patiesā frekvence ir oscilators mīnus starpfrekvence. Tabulā pa diapazoniem tā ir rūtiņa **sopra** (augšā).

### Tabula pa diapazoniem: transverteris, pastiprinātājs un PTT

Logā **Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Iestatījumi › Raiduztvērējs, manipulators un audio… › Transverteris › Tabula pa diapazoniem…) katram diapazonam ir sava rinda. Mainot diapazonu, pareizā rinda stājas spēkā pati. Diapazons, ko neaiztiekat, darbojas kā vienmēr: tiešs raiduztvērējs, vispārīgie pastiprinātāja un PTT laiku iestatījumi.

| Kolonna | Ko dara |
|---|---|
| Radio (Raiduztvērējs) | tiešs vai ar transverteru |
| Oscillatore (MHz) (Oscilators) | šī diapazona transvertera oscilators (piem., 116, lai no 28 MHz iegūtu 144 MHz) |
| sopra (augšā) | oscilators ir augšā: patiesā frekvence ir oscilators mīnus starpfrekvence |
| ampli (past.) | noņemta = šajā diapazonā pastiprinātājs nestrādā |
| W max (W maks.) | maksimālā raiduztvērēja jauda: atgādinājums, kad nonākat diapazonā no programmas vai no raiduztvērēja paneļa, kā arī pieslēdzoties. Programma to neregulē |
| ritardo PTT (ms), coda PTT (ms) (PTT aizture, PTT aste) | tukši = vispārīgie |
| preampl. sul palo (priekšpast. mastā) | PTT paliek ieslēgts vismaz **Ritardo minimo col preamplificatore** (Minimālā aizture ar priekšpastiprinātāju) laiku pirms signāla |

**Ritardo minimo col preamplificatore** (Minimālā aizture ar priekšpastiprinātāju) ir tā paša loga augšā: pēc noklusējuma 200 ms, no 50 līdz 1000. Attiecas uz CW, balsi, RTTY un digitālajiem režīmiem. Ja ar šo oscilatoru raiduztvērējam būtu jāpāriet uz neiespējamu frekvenci, programma to paziņo, neraida un neko nemaina: frekvence, režīms un izsaukuma signāls paliek iepriekšējie. Tas attiecas arī uz spotiem, sked un QSO «Da finire» (Nepabeigtie).

**Divi diapazoni ar vienu un to pašu starpfrekvenci** (piemēram, 432 ar oscilatoru 404 un 1296 ar 1268, abi no 28 MHz): pārejot no viena uz otru, raiduztvērējs paliek uz vietas, bet pastiprinātājs un SO2R ierīce seko patiesajam diapazonam. Ja pastiprinātājam jāpāriet uz STBY, antenas un transverteri, ko vada SO2R ierīce, pārslēdzas tikai pēc apstiprinājuma. Ja apstiprinājums nepienāk, redzams «L'amplificatore non conferma lo STBY: antenne e transverter (SO2R) restano sulla banda di prima. Non trasmettere» (Pastiprinātājs neapstiprina STBY: antenas un transverters (SO2R) paliek iepriekšējā diapazonā. Neraidiet).

### Bākas (beacons)

**Impostazioni › Radio, keyer e audio…** (Iestatījumi › Raiduztvērējs, manipulators un audio…) rūtiņa **Beacon** (Bāka) (pēc noklusējuma ieslēgta) bloķē raidīšanu bāku segmentos: 144,400–144,500, 432,400–432,490 un 1296,800–1296,994 MHz (patiesā frekvence, arī ar transverteru). Tur var aiziet paklausīties, lai pārbaudītu frekvenci; ja mēģināt raidīt (makro, CW, balss, TUNE), parādās brīdinājums un raiduztvērējs nepāriet uz raidīšanu.

### PTT un aiztures

| PTT | Kā |
|---|---|
| cat | CAT komanda raiduztvērējam |
| dtr / rts | **Porta PTT** (PTT ports) līnija; tukšs = CW ports, ja CW ir caur DTR/RTS (piem., DTR = CW, RTS = PTT), citādi CAT ports |
| vox | programma nesūta nekādu komandu |

| Aizture | Noklusējums | Ko dara |
|---|---|---|
| Ritardo PTT → CW (PTT → CW aizture) | 50 ms | gaidīšana starp PTT un pirmo CW zīmi (raiduztvērējs un pastiprinātāja relejs) |
| Ritardo PTT → RTTY (PTT → RTTY aizture) | 150 ms | mark tonis (AFSK) vai PTT ieslēgts uz mark (FSK) pirms pirmās rakstzīmes |
| Ritardo PTT → voce (PTT → balss aizture) | 100 ms | makro logā; tiek skaitīta daļa, ko PTT vēl nav nogaidījis |
| Coda del PTT (PTT aste) | 30 ms | PTT paliek ieslēgts pēc ziņojuma beigām |

Aizturi un asti katram diapazonam var mainīt logā **Tabella per banda…** (Tabula pa diapazoniem…); kur ir priekšpastiprinātājs mastā, aizture nav mazāka par izvēlēto minimumu.

**PTT nav atlaists.** Radiofrekvences traucējumi USB kabelī vai CAT, kas pārtrūkst raidīšanas laikā, var atstāt raiduztvērēju raidīšanā. Ja programma prasa atgriezties uztveršanā un nesaņem apstiprinājumu, blakus frekvencei sarkanā krāsā parādās **«PTT non rilasciato: controlla la radio»** (PTT nav atlaists: pārbaudiet raiduztvērēju), un komanda tiek atkārtota ik sekundi, līdz raiduztvērējs atbild; **Esc** mēģina uzreiz. Uzraksts pazūd pats. Ja tas notiek bieži, uzlieciet kabeļiem ferītus.

**Maksimālais raidīšanas laiks** (pēc noklusējuma 120 sekundes, 15. nodaļa): ja ziņojums vai programmas vadītais PTT paliek ēterā ilgāk, raidīšana apstājas, arī automātiskais CQ; brīdinājums parādās 10 sekundes iepriekš. Skaitīšana sākas no jauna ar katru ziņojumu un katru tiešraidē ierakstītu rakstzīmi. Mikrofons un raiduztvērēja atslēga netiek skarti.

**Sargs.** Kopā ar programmu startē otrs YA-CONTEST process bez loga. Ja programma raidīšanas laikā avarē vai tiek piespiedu kārtā aizvērta, sargs uzreiz pārslēdz raiduztvērēju atpakaļ uz uztveršanu; ja programma iestrēgst, tas to dara pēc 5 sekundēm. Uztveršanas laikā tas nedara neko un aizveras kopā ar programmu. Ja lieto seriālo portu un programma ir pilnībā iestrēgusi, tas var rīkoties tikai pēc tam, kad aizverat programmu Uzdevumu pārvaldniekā. Ar IP-TRX-CTRL par to rūpējas serveris.

> ⚠ Uzmanību: Šīs aizsardzības nav izmēģinātas ar īstiem raiduztvērējiem, un tās neko nevar izdarīt, ja raiduztvērējs datoru vairs nedzird: turiet pa rokai raiduztvērēja vai pastiprinātāja slēdzi.

### TUNE

Poga **TUNE** raida nesēju tik sekundes, cik norādīts **TUNE (secondi)** (TUNE, sekundes; noklusējums 5, no 1 līdz 60). Lai apturētu, vēlreiz nospiediet TUNE vai Esc. Ziņojuma laikā TUNE nesākas; CW makro caur DTR/RTS, kas nospiests TUNE laikā, sākas beigās.

| Režīms | Ko raida |
|---|---|
| CW, SSB | raiduztvērējs pārslēdzas uz CW ar nospiestu atslēgu; ar audio manipulatoru – nepārtraukts tonis CW pitch frekvencē, raiduztvērējs paliek SSB |
| tikai CW caur CAT | nemainīgs nesējs RTTY režīmā, uz mark, ar PTT |
| RTTY | AFSK režīmā tikai mark tonis; FSK režīmā PTT ieslēgts ar līniju miera stāvoklī uz mark |

Pēc skaņošanas raiduztvērējs atgriežas iepriekšējā režīmā.

### Pastiprinātāji

Raiduztvērēja loga sadaļa **Amplificatore** (Pastiprinātājs):

| Modelis | Savienojums |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM S sērija (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200 vai tīkls |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400 vai tīkls |
| FlexRadio PowerGenius XL | tīkls |

Statuss redzams apakšējā joslā: OPER/STBY/TX, diapazons, jauda, SWR, temperatūra un iespējamais bojājums (ar ⚠, trauksmes krāsā). **Klikšķis** uz statusa: OPER/STBY. **Ctrl+klikšķis**: trauksmju atiestatīšana. Ar **Banda automatica** (Automātisks diapazons) pastiprinātājs seko raiduztvērēja diapazonam, bet nekad raidīšanas laikā. Ar SPE Expert **labais klikšķis** atver tā paneli.

**Pannello SPE Expert** (SPE Expert panelis; Impostazioni › Pannello SPE Expert…, Iestatījumi › SPE Expert panelis…): OPER, STBY, TUNE, antena, ieeja, jauda L/M/H, displeja apgaismojums, izslēgšana un mērinstrumenti: jauda, antenas SWR un SWR pirms ATU, spriegums, strāva, temperatūras. Raidīšanas laikā darbojas tikai STBY un apgaismojums; TUNE tikai STBY režīmā. Ja pastiprinātājs neparāda taustiņa iedarbību, programma to pasaka un komandu neatkārto: skatieties displejā. Ar Taurus 1.0K ir tikai OPER/STBY, apgaismojums un mērinstrumenti. To noņem ar **Pannello SPE Expert** (SPE Expert panelis) sadaļā Amplificatore (Pastiprinātājs).

**Accendi…** (Ieslēgt…) pēc apstiprinājuma ieslēdz Expert no datora, tikai ar USB kabeli. Ne caur tīklu, ne ar RS-232, ne ar Expert 1K-FA, ne ar Taurus 1.0K.

> UZMANĪBU: Ieslēgšana no datora nekad nav izmēģināta ar īstu pastiprinātāju.

> ⚠ Uzmanību: Pastiprinātāju protokoli ir pārbaudīti ar simulatoriem, kas veidoti pēc oficiālajiem dokumentiem, nevis ar īstu pastiprinātāju. Sīkāk `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Pastiprinātāja diapazoni

Pastiprinātājs strādā tikai **atļautajos** diapazonos: tajos, ko aptver modelis, atskaitot tos, kurus izslēdzat **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Iestatījumi › Raiduztvērējs, manipulators un audio… › Pastiprinātājs › Pastiprinātājam izslēgtie diapazoni) (piemēram, 6 m bez antenas vai 60 m, ja tur nevēlaties pastiprinātāju: Italab 60 m iet caur 40 m filtru, un tā ir jūsu izvēle). Izslēgts ir arī diapazons, kuram nav atzīmes **ampli** (past.) logā **Tabella per banda…** (Tabula pa diapazoniem…).

| Modelis | Aptvertie diapazoni |
|---|---|
| ACOM S sērija, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, ieskaitot 60 m |
| ACOM 2000A | 160–10 m, bez 60 un 6 m |
| PowerGenius XL | 160–6 m, bez 60 m |

Kad raiduztvērējs pāriet uz neatļautu diapazonu, rīkojas atbilstoši **Fuori dalle bande ammesse** (Ārpus atļautajiem diapazoniem):

- **STBY automatico** (Automātisks STBY) (noklusējums): pastiprinātājs pāriet uz STBY un raida bez tā; nekādas diapazona komandas uz šo diapazonu. Pirms katras programmas raidīšanas (CW, RTTY, balss, CW tastatūra) programma gaida, līdz pastiprinātājs apstiprina STBY: ja tas neapstiprina sekundes laikā, raidīšana nenotiek. Arī atļautā diapazonā tā līdz vienai sekundei gaida, līdz pastiprinātājs apstiprina diapazonu: ja tas neapstiprina, programma to pārslēdz uz STBY un raida tikai ar raiduztvērēju.
- **Blocca la trasmissione del programma** (Bloķēt programmas raidīšanu): nekāda PTT, kamēr neatgriežaties atļautā diapazonā.
- **Solo avviso** (Tikai brīdinājums).

Ar **Rimetti OPER** (Atjaunot OPER) pastiprinātājs, atgriežoties atļautā diapazonā, pats atgriežas OPER, bet tikai tad, ja STBY bija iestatījusi programma, bez trauksmēm un pēc tam, kad pastiprinātājs ir apstiprinājis pareizo diapazonu. Raidīšanas laikā nekad netiek sūtītas diapazona, STBY vai OPER komandas. Raidīšanas laikā pieprasīta diapazona maiņa vai STBY tiek nosūtīta, tiklīdz atgriežas uztveršana.

Sacensību diapazoni pastiprinātāju **nekad nebloķē**: ārpus sacensībām strādā arī diplomiem, ieskaitot WARC un 60 m. Ar **Avvisa quando la banda non è del contest aperto** (Brīdināt, ja diapazons nav atvērto sacensību diapazons) parādās tikai brīdinājums.

> ⚠ Uzmanību: Programma kontrolē tikai tos raidījumus, kas iet caur to. Kājas slēdža PTT, VOX vai pie raiduztvērēja pieslēgta atslēga, kā arī pastiprinātāji, kas paši seko raiduztvērējam (CAT, BCD, Flex), izvairās no kontroles: programma var tikai pārslēgt pastiprinātāju uz STBY. Pēc diapazona maiņas pirms PTT nospiešanas pagaidiet, līdz redzams STBY. Drošai bloķēšanai vajadzīga aparatūra (piemēram, KPA500 un KPA1500 INHIBIT līnija).

#### ACOM 2000A: uzsilšana, augstspriegums un «neatbild»

Ieslēdzot 2000A lampas uzsilst **2,5 minūtes** (ACOM rokasgrāmata, 4.1. p.; mazāk, ja to ieslēdzat atkal minūtes laikā pēc izslēgšanas). Šajā laikā pastiprinātājs paliek STBY, un raida tikai ar raiduztvērēju.

- Apakšējā joslā parādās **RISCALDAMENTO 2:13** (uzsilšana) ar atpakaļskaitīšanu. Atskaite sākas no pastiprinātāja ziņojuma «ieslēgšana izpildīta» vai no programmas nosūtītā ieslēgšanas impulsa.
- **OPER paliek bloķēts**, līdz pastiprinātājs apstiprina augstspriegumu: ziņojums «HV ON», pāreja uz OPERATE vai izmērīts augstspriegums virs 1000 V. Ja atskaite sasniedz nulli bez apstiprinājuma, josla rāda **RISCALDAMENTO: attesa alta tensione** (uzsilšana: gaida augstspriegumu) un OPER paliek bloķēts. Klikšķis uz OPER parāda iemeslu.
- Ja programma pieslēdzas jau ieslēgtam 2000A, augstspriegums pāris sekundēs pienāk no mērījumiem (pāris «pl» seriālajos mērījumos). Kamēr tas nav pienācis, josla rāda **HV non confermata** (HV nav apstiprināts).
- Pēc izslēgšanas (ar komandu vai tālvadības pults pogu) parādās **RAFFREDDAMENTO** (dzesēšana) ar pagājušajām minūtēm: ventilatori griežas, līdz pastiprinātājs pats izslēdzas.

**Amplificatore non risponde: è acceso?** (Pastiprinātājs neatbild: vai tas ir ieslēgts?) Ja pastiprinātājs (ACOM S vai 2000A) 5 sekundes neko nesūta, parādās šis brīdinājums. Ja programma prot to ieslēgt (DTR/RTS līnijas, pēc noklusējuma abas), brīdinājumam ir poga **Accendi** (Ieslēgt): tā sūta impulsu pa porta DTR/RTS līnijām (3 sekundes 2000A, 1 S sērijai). 2000A protokolā nav ieslēgšanas komandas: vajadzīgs kabelis, kas novada DTR/RTS uz ieslēgšanas ieeju. Kamēr pastiprinātājs klusē, arī **klikšķis uz pastiprinātāja stāvokļa** to ieslēdz, nevis pārslēdz OPER/STBY. Pēc izslēgšanas ar komandu brīdinājums neparādās, bet klikšķis ieslēgšanai darbojas joprojām.

**2000A kļūdu ziņojumi.** Pastiprinātājs sūta kļūdas kā numuru (Exx) un parametru. Ne protokols, ne oficiālā rokasgrāmata nenorāda, kāds teksts atbilst katram numuram, tāpēc josla rāda «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Kļūda Exx (parametrs yy): ziņojums ir ACOM tālvadības pults displejā). Īstais teksts ir displejā. Zemāk – ACOM 2000A rokasgrāmatas (2020. gada jūlijs) 8-1. tabulas ziņojumi, tulkoti, ar ieteicamo rīcību. Brīdinājumiem V1–V4 (noņemiet ierosmi, pārāk liela ierosme, zaudēti lietotāja dati, baterijas brīdinājums) jau ir savs nosaukums.

| Ziņojums displejā | Latviski | Ko darīt |
|---|---|---|
| ADC - OVERFLOW | A/D pārveidotājs ārpus skalas | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | antenas vadības bloka kļūme | pārbaudiet kabeli starp INTERFACE ligzdu un antenas bloku |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | antenas relejs aizvērts (vai atvērts), kad tam tā nevajadzētu būt | CTR |
| ARC FAULT | izlāde (loks) | mēģiniet vēlreiz; pārbaudiet kabeli, pārslēdzēju, antenu un zemējumu (vaļīgi kontakti, izolācija) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | automātiskā aizsardzība: ierosme noņemta | ierosme netika noņemta 10 s laikā pēc «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | diapazonu pārslēdzēja kļūme | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | kļūme vai pārāk zems nobīdes spriegums | SP5; CTR |
| CAT CONNECTION FAULT | CAT savienojuma kļūme | pārbaudiet CAT kabeli un pastiprinātāja un raiduztvērēja CAT iestatījumus |
| COVER INTERLOCK OPEN | vāka drošības slēdzis atvērts | pārbaudiet vāku; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF nepareizā brīdī | inducēta jauda no tuvumā esoša raidītāja? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | ierosmes frekvence ārpus diapazona | pārbaudiet raiduztvērēja frekvenci; SP5 |
| DRIVE POWER TOO HIGH | pārāk liela ierosme | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | pārāk liela ekranējošā tīkliņa / anoda strāva | RPA |
| FREQUENCY VIOLATION | neatļauta frekvence | vajadzīga izplatītāja atļauja šim diapazonam (licence) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | priekšējās / aizmugurējās lampas izplūdes gaiss pārāk karsts | gaisa ieejas (aizmugurē) un izeja (virs lampām) brīvas; RPA |
| G1: EXCESSIVE GRID CURRENT | pārāk liela vadības tīkliņa strāva | RPA |
| G2: CURRENT TOO HIGH | pārāk liela ekranējošā tīkliņa strāva | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | ekranējošā tīkliņa ķēdes kļūme | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | ekranējošā tīkliņa spriegums pārāk augsts / zems | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | kvēles strāva / spriegums ārpus robežām | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | kvēle ieslēgta pirms gaidīšanas laika sākuma | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | augstspriegums pārāk augsts / zems | RETE |
| HV TOO LOW AT POWER ON | pārāk zems augstspriegums ieslēdzot | pārbaudiet transformatora pieslēgumu (ACOM rokasgrāmata, 2.3. p.); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | ekranējošā / vadības tīkliņa / anoda strāva ir, kad tai vajadzētu būt nullei | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | ieejas relejs aizvērts, kad tam vajadzētu būt atvērtam | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | LOAD / TUNE kondensatora kļūme | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | saglabātie dati zaudēti: pārbaudiet bateriju | ACOM rokasgrāmata, 8.2. p. |
| LOW BATTERY DATA IS IN DANGER | baterija izlādējusies, dati apdraudēti | ACOM rokasgrāmata, 8.2. p. |
| LOW AIRFLOW | nepietiekama gaisa plūsma | brīvas gaisa ieejas; RPA |
| LOW GAIN | mazs pastiprinājums | RPA; pārbaudiet kabeli starp raiduztvērēja izeju un pastiprinātāja ieeju |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | mikroprocesora konflikts / QSK kļūme | SP5 (QSK gadījumā arī CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | motoru spriegums pārāk augsts / zems | RETE (pārāk zems: pārbaudiet arī transformatoru) |
| REFLECTED POWER TOO HIGH | pārāk liela atstarotā jauda | pārbaudiet kabeli, pārslēdzēju, antenu un zemējumu; noskaņojiet antenu uz minimālo SWR vai izmantojiet skaņotāju; mēģiniet citu antenu; inducēta RF no tuvumā esoša raidītāja? |
| REMOVE AND REDUCE DRIVE POWER | noņemiet un samaziniet ierosmi | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF uz anoda / tīkliņā, kad vajadzētu būt nullei | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | ekrāna spriegums ir pirms gaidīšanas beigām | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | iekšējā barošana ārpus robežām | RETE |

Saīsinājumi: **SP5** = izslēdziet pastiprinātāju uz 5 minūtēm un mēģiniet vēlreiz; **RPA** = samaziniet raiduztvērēja ierosmi un veiciet AUTO TUNE; **RETE** = pārbaudiet tīkla spriegumu un vai tas atbilst sprieguma pārslēdzējam; **CTR** = pārbaudiet vadības kabeli no raiduztvērēja uz KEY-IN ieeju.


### Rotatori

No viena līdz četriem rotatoriem, **Iestatījumi › Antenu rotatori…**. Iepriekšējās versijās konfigurētais rotators pats kļūst par rotatoru 1. Bez rotatoriem galvenais logs paliek, kāds bija.

| Tips | Savienojums |
|---|---|
| YA-ROT šajā datorā | UDP komandas portā 12000 un atgrieztā pozīcija portā 12001 (YA-ROT jābūt ieslēgtai «PstRotator» klausīšanai) |
| YA-ROT serveris tīklā | rotctld protokols: ports 4533 pirmajam rotatoram, 4534 otrajam… |
| Attālā stacija (IP-TRX-CTRL) | servera rotators 1–4 vai visi kopā, tajā pašā savienojumā, ko raiduztvērējs (serveris 0.6.5 vai jaunāks) |
| Hamlib | rotatora Hamlib modelis un ports |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | seriālais ports |
| PstRotator | UDP komandas (noklusējums 127.0.0.1:12000) |
| N1MM formāts | UDP, ports 12040 |

**Katram rotatoram**: nosaukums, krāsa (rādītājs un daiva kartē), **apkalpotie diapazoni** (nekas nav atzīmēts = visi), daivas platums, divvirzienu antena, rādījuma korekcija, **nobīde**, kad tos griež kopā (180 = antena uzstādīta otrādi), elevācija (ja rotatoram tā ir). **Rampa** liek rotatoram sākt un apstāties lēnām: 50% no ātruma, tad 75%, tad 100%, un pirms pienākšanas pretēji, ar brīvi izvēlētām sekundēm katram posmam. Tā darbojas ar Yaesu GS-232B un ar rotctld (YA-ROT server): pārējiem kontrolleriem nav ātruma komandas. Daiva vajadzīga kartei, brīdinājumam «fuori dal fascio» (ārpus staru kūļa) un automātiskajai griešanai; no 50 MHz un augstāk, ja VHF modulis ir atvērts, der modulī ierakstītais diapazona platums.

**Panelis.** Rinda zem raiduztvērēja joslas: pa kreisi vadītais rotators (**Visas** = izmantotā diapazona rotatori; mainot diapazonu, atkal ir Visas, un neviena antena nekustas), ar roku ierakstāmie grādi (ar elevāciju: `120/35`), **±°** (soļi pa 1, 2, 5 un 10 grādiem abos virzienos: secīgi klikšķi summējas), **→ DX**, **LP** (garais ceļš), **⟲** un **⟳** (brīva griešana) un **STOP**; tālāk katram rotatoram savs lodziņš ar vēja rozi, pozīciju, mērķi un, ja to ir vairāki, saviem **→ DX** un **STOP**. Ja izmantoto diapazonu neapkalpo neviens rotators, panelis to pasaka. Izslēdzams cilnē **Opcijas**. Ar **brīvo griešanu** antena griežas tajā virzienā, līdz nospiežat STOP, vai līdz gala atdurei vai aizliegta sektora malai; vajag rotatoru, kas ziņo savu pozīciju. No 50 MHz un augstāk blakus STOP parādās brīdinājums, kad ierakstītā stacija ir ārpus staru kūļa, vai arī VHF moduļa ieteiktais virziens: **Griezt** pagriež antenu turp. Ja opcijās ieslēgts **Stiprs vējš** (pēc noklusējuma izslēgts), programma ik pēc ceturtdaļstundas nolasa vēju no Open-Meteo un virs sliekšņa iesaka pagriezt antenu pa vējam; pati tā antenu nekustina. Ja VHF moduļa klausīšanās aplis apstājas, jo antenu esat pagriezis citādi, parādās **Aplis pauzē** ar **Turpināt** un **Atpakaļ uz …°**: antena kustas tikai pēc klikšķa.

| Taustiņš | Ko dara |
|---|---|
| Alt+L / Alt+Shift+L | pagriež diapazona rotatorus uz staciju izsaukuma signāla laukā / pa garo ceļu |
| Ctrl+Shift+B | **aptur visus rotatorus** |

Pēc **STOP** programma saka «fermo» (apstājies) tikai tad, kad redz, ka antena stāv. Ja STOP nepienāk, tā to atkārto divas minūtes un jums to paziņo; ja antena pēc trim STOP joprojām griežas, atslēdziet kontrollerim strāvu. EasyComm I protokolam nav STOP komandas.

**Aizliegtie sektori.** Tos raksta pa vienam rindā, grādos un pulksteņrādītāja virzienā, ja vēlaties, ar nosaukumu: `120-150 tetto del vicino`. Otrs intervāls tajā pašā rindā vai nosaukums, kurā ir divi ar defisi savienoti skaitļi (`casa 12-14`), tiek noraidīts. Agrākais pieraksts bez nosaukumiem un ar semikolu (`300-20; 90-110`) joprojām der. Sarkanā krāsā tie redzami uz vēja rozēm un kartē (to noņem cilnē **Opcijas**), un klausīšanās aplis izlaiž posmus, kas tajos iekrīt. Rotators tur negriežas un, ja to vada tieši, izvēlas ceļu, kas tos nešķērso; ja tāda nav, tas nekustas, un programma pasaka, kurš sektors to neļauj. Ar YA-ROT, PstRotator, N1MM formātu un attālo serveri tiek pārbaudīts tikai mērķis, jo ceļu izvēlas tie paši.

**Drošība.** Ja rotatoram dota komanda, bet pozīcija nemainās 10 sekundes, vai tas griežas ilgāk par 120 sekundēm, programma to aptur un brīdina (**Rotators iestrēdzis** un **Ilgākā griešanās**, 0 = kontrole izslēgta). Vajadzīgs rotators, kas ziņo savu pozīciju.

Pēc drošības apturēšanas automātiskā griešana, Mēness un klausīšanās aplis šo rotatoru vairs nekustina, līdz pirmo reizi to pagriežat ar roku; ar STOP nepietiek. Programma to atgādina: «Rotore …: fermato per sicurezza. Prova prima a girarlo a mano» (Rotators …: apturēts drošības dēļ. Vispirms pamēģiniet to pagriezt manuāli).

Ja rotators vispār neizkustas, komanda varēja pazust: programma to atkārto divas reizes ar brīdinājumu, pirms rotatoru apstādina. Kopējais laiks līdz apstādināšanai nemainās.

> ℹ Svarīgi: STOP un programmas pārbaudes neaizstāj rotatora gala slēdžus.

**Automātiska griešana** (cilne **Opcijas**): izvēlas atsevišķi ĪV, 50 un 70 MHz un no 144 MHz un augstāk, starp **nekad**, **tikai ja ārpus staru kūļa** un **vienmēr**. ĪV pēc noklusējuma ir **nekad**, un tam, kurš to bija ieslēdzis agrāk, tā saglabājas no 50 MHz un augstāk. Kad izsaukuma signāla laukā esošās stacijas lokators ir zināms (ierakstīts, no call history vai no KST tērzētavas), pēc 1,2 sekundēm bez rakstīšanas rotators pagriežas uz to; pie atšķirības zem 3° tas nekustas. Kamēr saucat CQ (RUN), antena pati negriežas nevienā diapazonā: parādās «ārpus staru kūļa» ar **Griezt** (ĪV tikai tad, ja šim diapazonam automātiskā griešana ir ieslēgta). Kamēr raidāt, arī ar manuāli nospiestu PTT, griešana nesākas. Pēc STOP vai manuālas komandas (grādi, **→ DX**, brīva griešana) antena šai stacijai pati vairs nesāk griezties, pat ja izlabojat tās izsaukuma signālu: panelis raksta «… ir 45° virzienā: ārpus staru kūļa» ar **Griezt**, un automātiskā griešana atsākas ar nākamo staciju. Tā nesākas arī stacijai, kas paņemta no QSO «Nepabeigtie». No 50 MHz un augstāk bez lokatora virziens paliek nezināms. Sacensībās caur Mēnesi antena nekad negriežas pati: tur rotatoru panelī ir **Mēness**. Ar vienu klikšķi antena seko Mēnesim azimutā un, ja rotatoram tā ir, elevācijā, pārvietojoties ik pēc 2° (solis un minimālais augstums ir opcijās); ja Mēness ir zemu, tā gaida, līdz tas uzlec augstāk. STOP vai jebkura cita rotatora komanda izslēdz sekošanu. Poga parādās sacensībās, kuru nosaukumā ir EME vai MOON, piemēram, ARRL EME.

**Gājiens un pārklāšanās (overlap).** Gājiena sākums un beigas pēc noklusējuma ir 0 un 360°. Daži rotatori griežas tālāk par pilnu apgriezienu, līdz 450° (piem., Yaesu G-450/G-800/G-1000 ar GS-232, daudzi SPID): ja **Gājiena beigas** pārsniedz 360, programma izvēlas **īsāko ceļu** no pašreizējās pozīcijas. Ja antena ir 400° (t. i., 40° pārklāšanās zonā) un jūs prasāt 30°, rotators iet uz 390°, nevis griežas atpakaļ 370°; no 350° uz 10° tas iet caur ziemeļiem un apstājas pie 370°. Attiecas uz GS-232, SPID, EasyComm un Hamlib (pārbaudiet, vai modelis pieņem vairāk nekā 359°). **Caur ziemeļiem (gala atdure dienvidos)** ir rotatoriem, kas šķērso ziemeļus; to pārklāšanās ir dienvidos, un to raksta laukā **Pārklāšanās dienvidos** (SPID, EasyComm un Hamlib; GS-232 – ne). Iestatījumu vednis katram rotatoram prasa gala atduri, pārklāšanos un sektorus, un tajā ir **Pārbaude: griezt par 10°**, kas sākas tikai ar klikšķi. YA-ROT, PstRotator un attālais serveris gājienu pārvalda paši.

### SO2R: OTRSP ierīce

YA-CONTEST vada SO2R pārslēdzējus ar protokolu **OTRSP** (K1XM Open Two Radio Switching Protocol): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI un līdzīgus. Iestata **Impostazioni › Radio, keyer e audio › SO2R** (Iestatījumi › Raiduztvērējs, manipulators un audio › SO2R).

| Lauks | Noklusējums | Ko dara |
|---|---|---|
| Dispositivo (Ierīce) | nav | OTRSP |
| Porta COM del dispositivo (Ierīces COM ports) | | pārslēdzēja seriālais ports (arī virtuāls) |
| Velocità (Ātrums) | 9600 | 9600 8N1 saskaņā ar protokolu |
| Cuffie (Austiņas) | tikai raiduztvērējs ar fokusu | mono (RX1/RX2), stereo ar 1. raiduztvērēju pa kreisi (RX1S/RX2S), apgriezts stereo (RX1R/RX2R) |
| Banda al dispositivo (Diapazons ierīcei) | izslēgts | katrā diapazona maiņā sūta BAND1 un AUX1 ar Yaesu BCD kodu (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), palīgizejām, ko izmanto kā diapazonu dekoderi |

Ko dara programma:

- Startējot tā vaicā nosaukumu un programmaparatūru (**?NAME**, **?FW**) un rāda tos joslā; dažas ierīces neatbild, un komandas tik un tā tiek sūtītas. Pēc tam sūta **TX1** un austiņu izvēli raiduztvērējam ar fokusu.
- **Pirms katras programmas raidīšanas** (CW, RTTY, balss, TUNE) tā pārnes raidīšanas fokusu uz raidošo raiduztvērēju (TX1/TX2) un gaida 20 ms relejiem. **Nekad raidīšanas laikā**: komanda tiek noraidīta.
- Austiņas seko raiduztvērējam ar fokusu izvēlētajā veidā. Ja ierīce neprot stereo vai apgriezto, tā izmanto to, ko prot (protokola noteikums).
- Ja ierīce lūdz pārtraukt raidīšanu (notikums **$AB**, piemēram, jo PTT laikā tās panelī nomainījāt raiduztvērēju), programma to pārtrauc.
- PTT un CW var iet pa tā paša porta RTS (PTT) un DTR (CW) līnijām: izvēlieties šo portu PTT (rts) un CW (dtr) cilnē **Trasmissione** (Raidīšana).

**Prova manuale** (Manuāls tests): poga **Prova manuale…** atver paneli ar TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, izeju AUX1 un vaicājumiem «?» (ping), ?NAME, ?FW, ?TX un ?RX. Zemāk ir žurnāls par to, kas iet caur portu. Izmanto jau ieslēgto ierīci vai atver logā izvēlēto portu.

> ⚠ Uzmanību: Šodien YA-CONTEST vada **tikai vienu raiduztvērēju**: fokuss vienmēr ir uz 1. raiduztvērēja, un 2. raiduztvērēju var pārbaudīt tikai no manuālā paneļa. Pilnam SO2R trūkst otrā raiduztvērēja (CAT), otrās ievades rindas, taustiņu fokusa un stereo maiņai (kā Ctrl+Alt DXLog) un mainīgā CQ abos raiduztvērējos. Protokols pārbaudīts ar simulētu ierīci, nevis ar īstu pārslēdzēju.

## 11. Klasteris un spoti

Logā **Impostazioni › Rete…** (Iestatījumi › Tīkls…), sadaļā **Cluster / RBN / skimmer**, izvēlieties mezglu no saraksta: 58 publiski mezgli ar CW/RTTY skimeriem (fails `data/clusters.csv`), vispirms RBN serveri, pēc tam Itālijas mezgli, Eiropas mezgli un pārējā pasaule. Blakus nosaukumam norādīts skimera tips. Vai arī izvēlieties vienu no divām **indirizzi tuoi** (savām adresēm; host:ports). Ar **Connetti all'avvio** (Pieslēgties palaišanas laikā) programma pieslēdzas ar jūsu izsaukuma signālu; pēc noklusējuma izslēgts. Ja klasteris 15 minūtes neko nesūta, programma pati pieslēdzas no jauna un to paziņo apakšējā joslā.

| Darbība | Ieteicamais mezgls |
|---|---|
| CW sacensības | tuvs mezgls ar CW skimeri |
| RTTY sacensības | `telnet.reversebeacon.net:7000` vai klasteris ar ieslēgtu RTTY (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

Sacensību laikā RBN plūsma ir simtiem spotu minūtē: labāk tuvs mezgls ar filtriem servera pusē. Filtru komandas ir `docs/CLUSTER.md`.

### Bandmap

Panelis **Bandmap e cluster** (Bandmap un klasteris) rāda pašreizējā diapazona spotus to frekvencē, bez skaita ierobežojuma (spots pazūd tikai tad, kad beidzas tā termiņš, pēc noklusējuma pēc 30 minūtēm), uz vertikāla lineāla kā QARTest:

- **lineāls kreisajā pusē** ar frekvencēm; **klikšķis uz lineāla**: raiduztvērējs pāriet uz šo frekvenci (padoms zem peles rāda, uz kurieni);
- **oranža līnija**: raiduztvērēja frekvence; bandmap tai seko;
- **atzīme «CQ»** ar raustītu līniju (tikai ĪV): vieta, kur saucāt CQ; klikšķis turp atgriež RUN režīmā, tāpat kā Ctrl+Q;
- **blāva atzīme «non chiamata»** (nav saukta): stacija, kas ierakstīta S&P režīmā un pamesta, pirms to izsaucāt (5. nodaļa). Uz klasteri tā netiek sūtīta;
- **peles ritenītis**: ritina diapazonu; **Ctrl + ritenītis** vai pogas **+ / −** virsrakstā: tālummaiņa (izvēle saglabājas);
- tuvas etiķetes nepārklājas: tās nolaižas par vienu rindu zemāk, ar svītriņu, kas norāda uz patieso frekvenci;
- visos automātiskajos izkārtojumos bandmap ir pirmā kolonna kreisajā pusē;
- **Ctrl+A**: parāda vai paslēpj bandmap (lielajā izkārtojumā kolonna aizveras un žurnāls kļūst platāks);
- **Impostazioni › Rete…** (Iestatījumi › Tīkls…), sadaļā **Band map**: **secība** (frekvences augošā vai dilstošā secībā no augšas uz leju) un **brīvās vietas**: ja rūtiņa ir atzīmēta, diapazona daļas, kas no jebkura spota ir vismaz 500 Hz (CW, RTTY, digitālie) vai 3,5 kHz (SSB, AM, FM) attālumā, tiek iekrāsotas izvēlētajā krāsā (pēc noklusējuma caurspīdīgi zaļā, #3338B000); abas vērtības maina tur. Tās aprēķina tikai no saņemtajiem spotiem: vieta bez spotiem ēterā ne vienmēr ir brīva. VHF un UHF diapazonos netiek ietverti bāku segmenti, viss, kas ir ārpus diapazona (146 MHz 2 m diapazonā), un telefonijā – apakšējā CW un EME daļa (zem 144,150). No 50 MHz un augstāk telefonijā attālums ir atkarīgs no spektrā redzamā stipruma: 3 kHz no vājām balsīm, līdz 10 kHz no ļoti stiprām. Ja automātiskais CQ sākas izsaukuma frekvences tuvumā (piem., 144,300), parādās brīdinājums, bet CQ tik un tā tiek raidīts. Tajā pašā sadaļā izvēlaties, **cik ilgi spoti paliek**, no 5 līdz 240 minūtēm: viens ilgums cilvēku rakstītajiem (klasteris un tērzētava) un viens automātiskajiem (RBN un skimeri), pēc noklusējuma 30 un 30. Tas pats ilgums attiecas uz panadapteri. Ja ar RBN band map ir pārāk pilna, samaziniet otro;

- krāsas kā N1MM: zaļā tie, kas ir vērti vismaz divus dažādus reizinātājus, sarkanā tie, kas ir vērti vienu, gaiši zilā jaunie, pelēkā pārsvītroti atkārtotie; blāvi pelēkā (nepārsvītrotas) stacijas, ar kurām nolikums jums neļauj veidot sakarus (ARRL DX no Itālijas: visi, kas nav W/VE). Tās paliek redzamas, brīvajās CQ vietās skaitās kā aizņemtas frekvences, un Ctrl+Augšup/Lejup tās izlaiž; statuss tiek pārrēķināts pēc žurnāla pie katras izmaiņas, pa diapazoniem un režīmiem; Reizinātāji ir izcelti: izsaukuma signāls uz pilna zaļa vai sarkana fona.
- **spota komentārs ir svarīgs**: programma no tā nolasa atvērtajām sacensībām vajadzīgās apmaiņas vērtības un pēc tām nosaka, vai spots ir reizinātājs. Tā atpazīst IOTA atsauces («IOTA EU-123», «EU123», «EU-123 Isle of X»), lokatorus («JN61FW»; ja ir divi lokatori formā «IO91<ES>JN70», derīgs ir otrais – spototās stacijas), CQ zonas («Z14», «zone 14», «CQZ 14») un ITU zonas («ITU 28»), sacensību sarakstu kodus (provinces, ASV štati, VE provinces, sekcijas…), ja komentārā ir tikai viens vai ir atslēgvārds («PROV NA», «STATE IN», «DOK P03»). Parasti vārdi, kas līdzinās kodiem (IN, OR, ME, NA, TO…), derīgi tikai pēc atslēgvārda. Tas, ko spots pateica, paliek zināms par staciju arī tad, ja vēlāk pienāk spots bez komentāra (piem., no RBN); ja komentārs neko nesaka, derīgi ir žurnāls, call history, valsts (IOTA) un zināmie lokatori;
- IOTA sacensībās blakus izsaukuma signālam ir nolasītā atsauce; ja reizinātājs jau nostrādāts spota režīmā, bet tajā pašā diapazonā trūkst otrā režīmā, parādās **→SSB** (vai **→CW**), un, pienākot spotam, apakšā īss ziņojums («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Tas attiecas uz visām sacensībām, kuru reizinātāji tiek skaitīti pa režīmiem;
- spoti no diapazoniem ārpus sacensībām netiek pieņemti; spoti režīmos ārpus sacensībām netiek rādīti (režīms ir tas, ko norāda spots, citādi to nosaka pēc frekvences);
- **tikai viena vieta**: katrai stacijai paliek tikai pēdējais spots diapazonam un režīmam; ja divi spoti ir 1 kHz robežās, derīga ir precīzākā frekvence. Nedrošajiem spotiem («forse …» (varbūt …)) nav reizinātāju piesātinātā fona;
- **klikšķis** uz spota: QSY, izsaukuma signāls laukā un pārslēgšana uz S&P, kā N1MM. Raiduztvērējs pārņem arī **spota režīmu**, ja spots to norāda, ja sacensībās ir tikai viens režīms vai ja frekvence ir skaidrā diapazona daļā (20 m: CW līdz 14070, SSB no 14112; 144, 432 un 1296 MHz: CW zem ,150, SSB no turienes un augstāk), un tikai tad, ja sacensības to paredz; neskaidrajās daļās režīms nemainās;
- **split un RIT** tiek izslēgti, pārejot uz spotu, ierakstot frekvenci vai mainot diapazonu; griežot VFO, tie paliek. Ja komentārā norādīts, kur stacija klausās («UP 2», «DN 1», «QSX 14205»), spots to rāda, un **otrs klikšķis uz tā paša spota ieslēdz split** uz šo frekvenci. «UP» bez skaitļa nozīmē 1 kHz CW un digitālajos režīmos, 5 kHz telefonijā;
- **Ctrl+↑ / Ctrl+↓**: iepriekšējais vai nākamais spots diapazonā, izlaižot atkārtotos, spotus «forse …» (varbūt …) un filtru paslēptos;
- **labais klikšķis** uz spota: noņemt to vai **… è di…** (… pieder…), lai piešķirtu stacijai pareizo valsti (5. nodaļa);
- **raidīšanas laikā** (CW, RTTY vai balss ziņojums, CW tastatūra, aizvērts PTT vai raiduztvērējs, kas ziņo par TX, arī ar mikrofona PTT vai kājas slēdzi) klikšķi uz spotiem un lineāla, Ctrl+↑/↓, klikšķi uz panadaptera etiķetēm un spektra un VHF moduļa pieprasītie QSY **nepārskaņo raiduztvērēju**: parādās tikai brīdinājums «In trasmissione: QSY bloccato» (Raida: QSY bloķēts). Tā neuzmanīgs klikšķis nemaina frekvenci (un pastiprinātāja vai diapazonu dekodera diapazonu), kamēr iet RF. Apstājas arī klausīšanās aplis un automātiskā griešana. Ja raiduztvērējs vienmēr rādās raidīšanā, izslēdziet **Trasmissione letta dalla radio** (No raiduztvērēja nolasīta raidīšana) (15. nodaļa).

**Filtri.** Poga **Filtri** (Filtri) band map virsrakstā atver izvēlni; izvēles saglabājas starp palaišanām un attiecas arī uz panadaptera etiķetēm (un VHF moduļa panadapteri) un Ctrl+↑/↓:

- **Rādīt sastrādātās stacijas to frekvencē**: S&P režīmā sastrādātās stacijas paliek band map tur, kur tās strādātas, laiku, kas izvēlēts laukā **Sastrādātās stacijas paturēt** (pēc noklusējuma 1 stunda). Ja klastera spots tās rāda citur, tās tiek pārvietotas uzreiz. Run režīmā veiktie QSO netiek atzīmēti: tur frekvence ir jūsu;
- **Atzīmēt panadapterī redzētās balsis (SSB?)**: skatiet panadapteri;
- **Voci dove c'è un collegato: in grigio («forse…») e saltate con Ctrl+Su/Giù** (Balsis, kur ir jau nostrādāta stacija: pelēkā krāsā («varbūt…») un izlaistas ar Ctrl+↑/↓): pēc noklusējuma ieslēgts;
- **Atmest FT8 un FT4 spotus**: pēc noklusējuma ieslēgts, noņem spotus, ko dažu klasteru FT8 skimeri desmitiem sūta vienā frekvencē. Tos atpazīst pēc modulācijas veida, komentāra vai frekvences. Neattiecas, ja strādājat FT8 vai FT4 vai tikai digitālās sacensībās;
- **Nascondi i doppi** (Slēpt atkārtotos);
- **Nascondi i già collegati (banda e modo)** (Slēpt jau nodibinātos (diapazons un režīms)): arī stacijas, ko nolikums ļautu nodibināt vēlreiz;
- **Solo moltiplicatori** (Tikai reizinātāji);
- **Nascondi oltre 800 km (dai 50 MHz in su)** (Slēpt tālākus par 800 km (no 50 MHz un augstāk)): pēc noklusējuma izslēgts; kilometrus maina **Impostazioni › Rete…** (Iestatījumi › Tīkls…). Stacijas bez zināma lokatora paliek, tāpat arī tās, kas jums rakstījušas tērzētavā vai kurām ar jums ir sked;
- **Un posto solo per stazione, banda e modo; salta gli spot «forse…»** (Tikai viena vieta katrai stacijai, diapazonam un režīmam; izlaiž spotus «varbūt…»): pēc noklusējuma ieslēgts;
- **Andando su uno spot metti la radio nel suo modo (CW, SSB, RTTY)** (Pārejot uz spotu, ieslēgt raiduztvērējam tā režīmu (CW, SSB, RTTY)): pēc noklusējuma ieslēgts;
- **Cambiando stazione spegni split e RIT, e proponi lo split degli spot «UP»** (Mainot staciju, izslēgt split un RIT un piedāvāt split spotiem «UP»): pēc noklusējuma ieslēgts;
- **Skimmer: anche chi è in QSO** (Skimeris: arī stacijas, kas ir QSO): vai rādīt arī stacijas, kuras šī datora skimeris dzird atbildam citai stacijai, nesaucot CQ. Izvēlas atsevišķi **ĪV** (pēc noklusējuma izslēgts) un **no 50 MHz un augstāk** (pēc noklusējuma ieslēgts);
- **Punti minimi** (Minimālie punkti): tikai spoti, kas būtu vērti vismaz tik punktus (stacijas, ar kurām nevar nodibināt sakarus, pazūd);
- **avoti**: klastera spoti, klastera RBN un skimmer, šī datora skimmer, ON4KST tērzētava (tikai panadapteris);
- **Mostra tutto** (Rādīt visu) noņem filtrus.
- **Brīdināt, kad mani ievieto spotā**: brīdinājums, kad jūsu izsaukuma signāls parādās klasterī, kamēr saucat CQ, un īpaši, ja frekvence vai signāls ir nepareizs. Pēc noklusējuma ieslēgts. Ja jūsu kategorijas nolikums aizliedz klasteri, neizmantojiet to.

Ar ieslēgtu filtru poga ir treknrakstā un rāda, cik spotus tā slēpj, piem., «Filtri (12)». Pelēkās stacijas, ar kurām nevar nodibināt sakarus, paliek redzamas, līdz filtrs tās noņem. Paslēptie spoti **tik un tā tiek skaitīti** kā aizņemtas frekvences brīvajās CQ vietās: paslēpts atkārtots nerada brīvu vietu tur, kur ēterā kāds ir.

Bez klastera panelī rakstīts «Cluster non collegato: Impostazioni › Rete.» (Klasteris nav pieslēgts: Iestatījumi › Tīkls.).

**Spota nosūtīšana.** Makro `{SPOT}` (noklusējums CW F10) nosūta `DX frequenza nominativo` (DX frekvence izsaukuma signāls) laukā esošajam izsaukuma signālam. **Alt+F3** dara to pašu; ja lauks ir tukšs, tas nosūta spotu par pēdējo šeit veikto QSO ar **tā** frekvenci, ja kopš tā nav pagājušas 10 minūtes. **Ctrl+Alt+F3** ieliek spotā jūs pašu: sacensībās, kur programma zina, ka tas ir aizliegts, tā vispirms prasa apstiprinājumu (**Manda lo stesso** (Tomēr sūtīt) vai **Annulla (Esc)** (Atcelt (Esc))); pārējās pārbaudiet nolikumu paši.

### Diapazonu atvēršanās (pēc spotiem)

**Skats › Diapazonu atvēršanās (pēc spotiem)…** katram šīs darbvietas ĪV diapazonam un kontinentam rāda, cik dažādu staciju dzirdēts no jūsu kontinenta pēdējās 10 minūtēs un kā tas mainījies pēdējās 3 stundās. No 5 stacijām diapazons tiek izcelts: tas ir atvērts. Klikšķis uz diapazona pārslēdz uz to raiduztvērēju. Vajadzīgs pieslēgts klasteris, vislabāk ar RBN.

### Kur mani dzird (RBN)

**Skats › Kur mani dzird (RBN)…** parāda, kuri skimeri dzird jūsu CQ: katram šīs darbvietas diapazonam un kontinentam – cik to ir pēdējās 15 minūtēs, signāla stipruma mediānu un pēdējo 3 stundu gaitu. Zemāk ir skimeru saraksts, sākot ar stiprāko. Tas palīdz izvēlēties diapazonu un antenu vai saprast, vai nav vērts mainīt frekvenci. Skimeri dzird tikai CW un RTTY, un vajadzīgs klastera mezgls, kas sūta RBN spotus.

## 12. Vairāki operatori

Vairākas YA-CONTEST kopijas tīklā koplieto žurnālu, ar raidīšanas interlock. Iestata **Impostazioni › Rete…** (Iestatījumi › Tīkls…), sadaļā **Multi-operatore (più PC in rete)** (Vairāki operatori, vairāki datori tīklā).

1. Visas darbvietas atver tās pašas sacensības.
2. Vienā darbvietā: **Collega più postazioni** (Savienot vairākas darbvietas) ieslēgts, **Questa postazione** (Šī darbvieta) = principale (galvenā).
3. Pārējās: secondaria (sekundārā), ar **Indirizzo della principale** (Galvenās darbvietas adrese; piem., 192.168.1.10).
4. **Nome della postazione** (Darbvietas nosaukums) katrā atšķirīgs (piem., RUN1, MULT; tukšs = datora nosaukums). Ja diviem datoriem ir vienāds nosaukums, otrais tiek noraidīts ar ziņojumu, kas liek to nomainīt.
5. Visās tas pats **Porta TCP** (TCP ports; noklusējums 12070). **Parola segreta** (Slepenais vārds) galvenā darbvieta izveido pati: pārējās tas nav jāraksta.
6. **Trasmettitore** (Raidītājs): 1 (run) vai 2 (mult / TX2).

**Datora pievienošana.** Pirmajā reizē sekundārā darbvieta lūdz atļauju pievienoties: abos datoros augšā parādās viens un tas pats 6 ciparu kods. Ja tas sakrīt, galvenajā darbvietā nospiediet **Accetta** (Pieņemt). Dators saņem vārdu un paliek starp **PC di fiducia** (Uzticamie datori; **Impostazioni › Rete…**, Iestatījumi › Tīkls…): nākamajās reizēs tas pievienojas pats. Pēc **Rifiuta** (Noraidīt) šis dators vairs neuzstāj: **Chiedi di nuovo** (Lūgt vēlreiz) mēģina no jauna.

Ja uzticams dators piesakās ar citu atslēgu, tīkls apstājas un jautā: **È lo stesso PC** (Tas ir tas pats dators) nospiediet tikai tad, ja to pārinstalējāt vai tajā ielikāt vecāku versiju. **Togli** (Noņemt) galvenajā darbvietā izslēdz datoru no tīkla un nomaina vārdu; pārējie jauno saņem paši.

Dators ar vecāku versiju neprot lūgt atļauju: atjauniniet to vai ievadiet tajā vārdu ar roku (**Mostra** (Rādīt) vai **Copia** (Kopēt) galvenajā darbvietā). Atjauniniet visus datorus kopā, nekad sacensību laikā.

Katras darbvietas QSO un QTC nonāk pārējo žurnālā; tāpat labojumi un dzēšanas. Jau aizpildīts žurnāls sākas ar pirmo sinhronizāciju. Savienojuma statuss redzams apakšējā joslā. Blakus žurnālam ir fails `.multiop.json` ar koplietošanas statusu. Sacensībās ar kārtas numuru numuru **rezervē galvenajā stacijā**, kad raidāt kontrolnumuru (telefonijā – kad pārejat no izsaukuma uz kontrolnumuru): tieši tas nonāk žurnālā, un, kamēr tīkls darbojas, divi operatori nekad neraida vienu un to pašu. Ja QSO neizdodas, numurs paliek kā robs virknē. Ja galvenā stacija neatbild, brīdinājums paziņo, ka tiek izmantots šī datora skaitītājs.

**Atšķirīgs žurnāls.** Ja sekundārās darbvietas žurnālā ir cits izsaukuma signāls (arī ja žurnāls ir tukšs) vai QSO, kas no tīkla QSO atšķiras vairāk nekā par 3 stundām, neviens QSO netiek apmainīts, līdz izvēlaties: **Log nuovo vuoto** (Jauns tukšs žurnāls; tas piepildās ar tīkla QSO, pašreizējais paliek arhīvā), **Unisci** (Apvienot; abi žurnāli visiem kļūst par vienu) vai **Annulla** (Atcelt; darbvieta paliek atvienota; **Collega** (Pieslēgt) joslā augšā mēģina vēlreiz). Īsi pirms sacensībām veikts izmēģinājuma žurnāls var izskatīties vienāds: pārbaudiet paši.

**Datoru laiks.** Ja kādas darbvietas pulkstenis no galvenās darbvietas pulksteņa atšķiras vairāk nekā par 2 sekundēm, parādās brīdinājums. Pulksteņi netiek mainīti: sinhronizējiet tos operētājsistēmā.

**CLEARLOG un dzēšana.** Tīklā žurnāls ir viens. **CLEARLOG** var dot tikai no galvenās darbvietas, un tas iztukšo žurnālu visās darbvietās, vispirms izveidojot tā kopiju (16. nodaļa). Arī ar Del izdzēsts QSO pazūd visās darbvietās: ja to veikusi cita darbvieta, jautājumā norādīts, kura.

### Tīkla darbvietas un ziņojumi (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (Skats › Tīkla darbvietas un ziņojumi…) (**Alt+J** vai **Alt+I**, kas to arī aizver) atver logu, kas rāda, ko dara katra darbvieta: operatoru, diapazonu, frekvenci, režīmu, RUN vai S&P, veiktos QSO, pēdējo QSO un diapazonus, ko tā var izmantot (kolonna **Sue bande** (Tās diapazoni)). Jūsu rinda ir izcelta; dzeltenais aplītis ir tam, kurš raida. Ja cita darbvieta ir izvēlējusies diapazonus, kas ir arī jūsu, to paziņo josla augšā: **Va bene così** (Labi, lai paliek) to noņem. Nekas netiek bloķēts.

- **Ziņojumi.** Rakstiet apakšā un nospiediet **Enter**: kursors atgriežas izsaukuma signālā. **Alt+G** uzreiz aizved uz rakstīšanu. Laukā **A:** (Kam) izvēlaties **tutti** (visas) vai vienu darbvietu, arī ar klikšķi uz tās rindas. Zvaigznīte atzīmē tikai jums rakstītos ziņojumus.
- **Passa nominativo** (Nodot izsaukuma signālu) nosūta izvēlētajai darbvietai laukā esošo izsaukuma signālu, frekvenci un režīmu. Saņēmējam parādās poga **Vai a …** (Iet uz …) un spots viņa band map.
- Kad pienāk ziņojums, logs parādās pats, un kursors paliek izsaukuma signālā. Ja noņemat **Compare da sola quando arriva un messaggio** (Atveras pats, kad pienāk ziņojums), aizvērta loga gadījumā ziņojums lasāms apakšējā joslā.

Ziņojumi paliek, kamēr programma ir atvērta.

### Ja galvenā darbvieta apstājas

Ja galvenā darbvieta atbild, bet datoru nepieņem, josla rāda «Non collegato» (Nav pieslēgts) un iemeslu: slepenais vārds, pulkstenis, jau aizņemts nosaukums, citas sacensības. Tādā gadījumā **Diventa principale** (Kļūt par galveno) neparādās: galvenās darbvietas būtu divas.

Pēc 5 sekundēm bez atbildes sekundārajās darbvietās augšā parādās josla «Rete caduta dalle …» (Tīkls pārtrūcis kopš …). Katrs turpina ierakstīt savā datorā.

1. **Tikai vienā datorā** nospiediet **Diventa principale** (Kļūt par galveno) un apstipriniet: no tā brīža kārtas numurus un raidīšanas atļaujas dod tas.
2. Pārējās tā paša lokālā tīkla darbvietas pieslēdzas tur pašas, un QSO tiek apvienoti bez dublikātiem. Ja izmanto VPN vai ja ugunsmūris bloķē paziņojumus (UDP, tas pats numurs, kas TCP portam), mainiet ar roku **Indirizzo della principale** (Galvenās darbvietas adrese) sadaļā **Impostazioni › Rete…** (Iestatījumi › Tīkls…).
3. Kad vecā galvenā darbvieta atgriežas, tā jautā, ko darīt: **Diventa secondaria** (Kļūt par sekundāro) vai **Resta principale** (Palikt par galveno).

Kārtas numuri, ko tīkla pārrāvuma laikā nosūtījušas divas darbvietas, tiek norādīti (**Vedi** (Skatīt) rāda sarakstu), bet nekad netiek mainīti: korespondenti ir pierakstījuši tieši tos. Tīkla pārrāvuma joslu izslēdz ar **Impostazioni › Rete… › Rete caduta** (Iestatījumi › Tīkls… › Tīkla pārrāvums).

### Raidīšanas noteikumi

Ja **Regole di trasmissione** (Raidīšanas noteikumi) ir iestatīts uz «Automatica (dal contest e dalla categoria)» (Automātiski, pēc sacensībām un kategorijas), noteikumi tiek ņemti no atvērto sacensību nolikuma un kategorijas (4. nodaļa):

| Kategorija | Sacensības | Noteikumi |
|---|---|---|
| single-op | visas | vienlaikus viens signāls; diapazona maiņas tikai tad, ja kategorija tās ierobežo (piem., EUHFC: 10 diapazona un režīma maiņas stundā) |
| MULTI-OP, LIMITED vai UNLIMITED | visas | viens signāls diapazonā |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | divi signāli dažādos diapazonos, ne vairāk kā 8 diapazona maiņas stundā katram raidītājam |
| MULTI-OP, TWO | ARRL DX | kā iepriekš, ar 6 maiņām stundā |
| MULTI-OP, TWO | IARU HF | divi signāli dažādos diapazonos |
| MULTI-OP, ONE | CQ WW CW un SSB, All Asian, ARI DX, Russian DX, SAC | run un mult stacija citā diapazonā, tikai jauni reizinātāji; 10 minūtes diapazonā |
| MULTI-OP, ONE | CQ WW RTTY | run un mult stacija citā diapazonā, tikai jauni reizinātāji; ne vairāk kā 8 diapazona maiņas stundā katram raidītājam |
| MULTI-OP | WAE | run un mult stacijas citos diapazonos, tikai jauni reizinātāji; 10 minūtes diapazonā tikai run stacijai |
| MULTI-OP, ONE | CQ WPX, ARRL DX | vienlaikus viens signāls, ne vairāk kā 10 diapazona maiņas stundā |
| MULTI-OP, ONE | IARU HF | vienlaikus viens signāls, 10 minūtes diapazonā |
| MULTI-OP, ONE | WW Digi | vienlaikus viens signāls, ne vairāk kā 8 diapazona maiņas stundā |
| MULTI-OP, ONE | ARRL 10 m | vienlaikus viens signāls |

Pārējās sacensības seko savam aprakstam. Logs norāda, kurš noteikums attiecas uz atvērtajām sacensībām. Pārējie saraksta punkti uzspiež konkrētu nolikumu.

Pirms katras raidīšanas (makro, balss, TUNE, CW tastatūra) darbvieta prasa atļauju; ja noteikumi to neatļauj, raidīšana nesākas, un apakšējā josla norāda iemeslu. Mult stacija raida tikai tad, ja pašreizējais izsaukuma signāls ir jauns reizinātājs, tur, kur to prasa noteikums.

**TX VIETATO** (TX AIZLIEGTS). Kad noteikums neļauj raidīt, virs žurnāla mirgo sarkans panelis ar dzeltenu uzrakstu **TX VIETATO**, iemeslu un atlikušo laiku: «20 m libera alle 18:32 · mancano 4:10» (20 m brīvs no 18:32 · atlicis 4:10), «cambi finiti: libera alle …» (maiņas izsmeltas: brīvs plkst. …), «stazione mult: solo nuovi moltiplicatori» (mult stacija: tikai jauni reizinātāji), «è la banda della run» (tas ir run diapazons) vai norādi, kura darbvieta raida. CW, RTTY, digitālie režīmi, balss ziņojumi un TUNE ir bloķēti, arī ja tīkls pārtrūkst; **mikrofons nav**: telefonijā izlemjat jūs. QSO, kas veikts, kamēr noteikums to aizliedza, paliek žurnālā un nonāk pārskatāmo vidū (5. nodaļa). Paneli izslēdz ar **Impostazioni › Rete… › TX VIETATO** (Iestatījumi › Tīkls… › TX AIZLIEGTS); bloķēšana paliek.

**Viens operators, divi datori un divi raiduztvērēji.** QSO ziņojums aptur otra raiduztvērēja CQ, arī automātisko; lai to atsāktu, nospiediet F1. Ja otrs raida QSO ziņojumu, jūsējais gaida un sākas pats, kad tas beidzas, ne ilgāk kā 30 sekundes; **Esc** to noņem. Šajā gadījumā otra raiduztvērēja signāls neizraisa **TX VIETATO**.

**Vairāki operatori vienā diapazonā.** QSO ir svarīgāks par CQ. Ja cita darbvieta veic QSO, jūsu automātiskais CQ apstājas, raidīšanas rinda pasaka, uz ko tiek gaidīts («CQ: aspetto, POSTO2 è in QSO con DL1ABC» (CQ: gaidu, POSTO2 ir QSO ar DL1ABC)), un pēc tam tas atsākas pats. Otras darbvietas QSO ir spēkā, kamēr tās laukā ir izsaukuma signāls, un 45 sekundes pēc tās pēdējās raidīšanas. Ar roku nospiests F1 bez automātiskā CQ sākas uzreiz. To izslēdz ar **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Iestatījumi › Tīkls… › Automātiskais CQ un citu QSO).

**Kas veica QSO.** Izsaukuma signāla laukā ierakstiet **RUN** vai **MULT**, lai norādītu, vai šis dators ir 1. vai 2. raidītājs. Arī ar vienu datoru tie attiecas uz turpmākajiem QSO, ja kategorijā ir divi signāli. Numurs nonāk pēdējā Cabrillo kolonnā, un to labo logā **Modifica QSO** (QSO labošana).

> ⚠ Uzmanību: Noteikumi nāk no sacensību aprakstiem, un nolikumi gadu no gada mainās: pārbaudiet tos pirms sacensībām. Vairāku operatoru režīms ir pārbaudīts tikai simulācijās, nevis ar diviem īstiem datoriem tīklā: izmēģiniet to pirms sacensībām.

### IAC grupā: vairāki operatori, katrs ar savu izsaukuma signālu

IAC sacensībās katru izsaukuma signālu lieto tikai tā īpašnieks. Grupa var strādāt ar vienu žurnālu, no viena datora vai no vairākiem datoriem tīklā: katram operatoram ir savi atkārtotie, savi bonusi, savi punkti un savi EDI faili. Ar sekcijas izsaukuma signālu (IQ) žurnāls paliek vienots, un operatori ir operatoru laukā.

**Operatori.** Logā **Impostazioni › Operatori, ognuno col suo nominativo…** (Iestatījumi › Operatori, katrs ar savu izsaukuma signālu…) nospiediet **Aggiungi un operatore** (Pievienot operatoru) un ierakstiet izsaukuma signālu, lokatoru, vatus, vārdu, e-pastu, PClub (ARI sekcijas kods, 3 rakstzīmes) un, ja vajag, apakškategoriju. Tukšs lokators un vati nozīmē žurnāla īpašnieka datus. Augšā ir noteikumi, kas jāzina pirms sākuma. Ja izlabojat izsaukuma signālu, arī īpašnieka, tas mainās jau veiktajos QSO un nepabeigtajos ierakstos, šeit un pārējās pieslēgtajās darbvietās; kas tur strādā ar šo izsaukuma signālu, saņem pareizo. Jaunu žurnālu sāk īpašnieks.

**Operatora maiņa.** Noklikšķiniet uz izsaukuma signāla blakus **Operatore:** (Operators:) zem laukiem un izvēlieties, kurš strādā tagad; vai arī ierakstiet **OPON** un nospiediet Enter. No tā brīža ziņojumos, QSO un rezultātā ir viņa izsaukuma signāls, lokators un jauda. Žurnālā kolonna **Operatore** (Operators) rāda, kuram pieder katrs QSO. Atverot žurnālu no jauna, turpina tas, kurš strādāja pēdējais.

**Vairāki datori tīklā.** Katrs QSO paliek tam, kurš to veica. Taču **operatoru dati tīklā netiek nodoti**: izsaukuma signāls, lokators un pārējais jāieraksta katrā datorā. Tiek nodots tikai izsaukuma signāla labojums, un tikai tajā brīdī pieslēgtajiem datoriem: datorā, kas bija atvienots, izlabojiet to arī tur. Ja pienāk QSO no operatora, kura tur nav, rindā **Operatore** parādās **⚠ NOMINATIVO: da completare** (⚠ IZSAUKUMA SIGNĀLS: jāpapildina): noklikšķiniet, pārbaudiet izsaukuma signālu un lokatoru, pēc tam **OK**. Viņa QSO neskaitās pārējiem; kamēr lokators ir tukšs, kilometrus skaita no īpašnieka lokatora. Ja izsaukuma signāla vietā ir «?», ierakstiet, kurš veica šos QSO.

**Kopēt no iepriekšējā žurnāla.** Sagatavo sarakstu, **neieraksta QSO**: nolikums prasa, lai katrs operators tiešām veiktu savu.

- Sarakstā ir stacijas, ar kurām šajā diapazonā un šajā kārtā strādājis iepriekšējais operators vai cits jūsu izvēlēts.
- Klikšķis uz stacijas vai **Alt+D** pirmajai ieliek laukos izsaukuma signālu un lokatoru, kas jāapstiprina. Frekvence nemainās, un nekas netiek raidīts.
- Izsauciet staciju un veiciet QSO: tas nonāk žurnālā ar Enter, ar savu raportu un savu laiku. Pēc tam stacija pazūd no saraksta.

**Viens EDI katram operatoram un diapazonam.** **File › Prepara i log EDI per l'invio…** (Fails › Sagatavot EDI žurnālus iesūtīšanai…) ieraksta tos visus kopā; ar **File di:** (Faili operatoram:) izvēlaties, kura operatora pārbaudi skatīt. Katrs nosūta savējos. Apakškategorija (NEWBIE, PORTATILE) nonāk faila piezīmēs. Ja importējat EDI, Cabrillo vai ADIF failu no operatora, kura žurnālā nav, viņš tiek iekļauts grupā ar saviem QSO; kopsavilkums pirms importēšanas to pasaka. Pēc tam operatoru logā pārbaudiet viņa datus.

**Kas tiek nosūtīts un ar kādu izsaukuma signālu.** QSO tiek nosūtīts tikai ar tā veicēja izsaukuma signālu. Kur pakalpojums pieņem tikai vienu izsaukuma signālu, pārējie QSO paliek ārpusē, un brīdinājums pasaka, cik to ir.

| Galamērķis | Kuri QSO tiek nosūtīti | Izsaukuma signāls |
|---|---|---|
| LoTW un QRZ no nosūtīšanas loga | pašreizējā operatora QSO; pārējiem nomainiet operatoru un atkārtojiet | pašreizējais operators, ar savu Station Location un savu QRZ atslēgu |
| QRZ darba laikā | īpašnieka QSO | īpašnieks |
| Club Log | tikai viena operatora QSO | tas, kas ierakstīts laukā **Nominativo del log** (Žurnāla izsaukuma signāls); ja tas ir tukšs, īpašnieks |
| QLog, ADIF, CSV, QSL etiķetes | visi | katram savs |
| UDP nosūtīšanas ceļi | visi; ja ceļam ir **nominativo di stazione** (stacijas izsaukuma signāls), tikai tā QSO | katram savs |
| Cabrillo un kopsavilkums | pašreizējā operatora QSO | pašreizējais operators |
| EDI | visi, viens fails katram operatoram un diapazonam | katram savs |
| Rezultāts tiešsaistē | pašreizējā operatora rezultāts | pašreizējais operators |
| Kopija stacijas žurnālā | šī žurnāla izsaukuma signāla QSO | stacijas žurnāla izsaukuma signāls |

> ℹ Piezīme: Brīdinājums parādās, ja jūsu izsaukuma signālam ir /QRP, /P vai /M vai ja grupā strādājat CW vai digitālajā režīmā: nolikums to aizliedz, programma nebloķē. Nekad divi operatori nedrīkst raidīt vienlaikus. Rindu **Operatore** (Operators) izslēdz ar **Operatori in gruppo** (Operatori grupā) (15. nodaļa).

## 13. Tīkls: Club Log, QRZ, QLog, rezultāts tiešsaistē, WSJT-X

Viss logā **Impostazioni › Rete…** (Iestatījumi › Tīkls…); ar OK savienojumi tiek atjaunoti.

### Citas programmas (UDP)

**Messaggi UDP come N1MM** (UDP ziņojumi kā N1MM) (uz 127.0.0.1:12060): RadioInfo un spoti, programmām kā HamContestMap, rotatoriem, statistikai un **tīkla diapazonu dekoderiem**. QSO tiek sūtīti pa sūtīšanas ceļiem. Vairākus galamērķus atdala ar atstarpi, piem., `127.0.0.1:12060 192.168.1.255:12060` (otrais ir mājas tīkla apraide).

**RadioInfo** tiek sūtīts **uzreiz** katrā diapazona, režīma, raidīšanas (TX sākums un beigas), split vai TX frekvences, Run/S&P maiņā, un kad frekvence pārvietojas vairāk par slieksni **RadioInfo subito oltre (Hz)** (RadioInfo uzreiz virs (Hz); noklusējums 1000 Hz; mazās nobīdes summējas). Biežas izmaiņas, kā ātri griezts VFO, tiek apvienotas: ne vairāk kā 5 paketes sekundē, un pēdējais stāvoklis vienmēr tiek nosūtīts. Bez izmaiņām tik un tā sūta ik pēc 10 sekundēm, kā N1MM. Paketē ir lauki no N1MM dokumentācijas: `Freq` un `TXFreq` **desmitos Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` un `FocusRadioNr` (šobrīd 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (dežūrējošais operators), `FunctionKeyCaption` (pēdējais lietotais F taustiņš), `RadioName` un `IsConnected` (caur CAT pieslēgtais raiduztvērējs).

**Tīkla diapazonu dekoderi.** Diapazonu dekoderi, kas lasa N1MM RadioInfo, piemēram, HRS (Ham Radio Server) **StationLink 8** un **GhostBD**, pārslēdz antenas un filtrus pēc `Freq` un `RadioNr`: pievienojiet galamērķim diapazonu dekodera adresi (vai tīkla apraidi) ar portu, kurā tas klausās, parasti 12060. StationLink skala ir «Hz per unit = 10». Ar tūlītēju sūtīšanu dekoderis pārslēdz uzreiz pēc diapazona maiņas, nevis līdz 10 sekundēm vēlāk.

**Vie d'invio dei QSO** (QSO sūtīšanas ceļi): katrs reģistrētais QSO tiek sūtīts pa visiem ieslēgtajiem ceļiem, cik vien vēlaties, katrs ar savu formātu, adresi un portu (vairāki adresāti ar «;»):

| Formāts | Kam | Piezīmes |
|---|---|---|
| N1MM (XML) | HamAward HamConnect (127.0.0.1:12060), N1MM un programmām, kas to lasa | arī QSO labojumi un dzēšanas |
| WSJT-X ADIF | stacijas žurnāliem, kas saņem QSO no WSJT-X (piem., Log4OM portā 2237), citiem žurnāla eksemplāriem | kā WSJT-X ziņojums «Logged ADIF» |
| ADIF | žurnāliem, kas pieņem QSO ADIF formātā caur UDP | tīrs ADIF teksts |

Ceļa **nominativo di stazione** (stacijas izsaukuma signāls) šajā ceļā aizstāj jūsējo: tas noder HamAward Award, kam vajadzīgs speciālās stacijas izsaukuma signāls. Savukārt IAC grupā ceļš sūta tikai šī izsaukuma signāla QSO (12. nodaļa). Pēc noklusējuma ir divi ceļi: HamConnect/N1MM un stacijas žurnāls portā 2237 (izslēgts).

> ⚠ Uzmanību: Nesūtiet ceļu uz to pašu portu, kurā YA-CONTEST saņem no WSJT-X: divas programmas vienā datorā nevar klausīties vienu un to pašu portu (izņemot multicast). YA-CONTEST pašu QSO, kas atgriežas, jebkurā gadījumā tiek ignorēti.

**WSJT-X / JTDX / MSHV / NBMODES** (pēc noklusējuma izslēgts, ports 2237): dekodējumi parādās Testo ricevuto (Uztvertais teksts), WSJT-X ierakstītie QSO automātiski nonāk žurnālā («Registrato da …», Ierakstījis …), ar dekodēto lokatoru, ja kontrolnumurā tā nav; tas pats QSO, kas pienāk divreiz, tiek atmests. Režīms seko WSJT-X tikai tad, ja raiduztvērējs ir DATA režīmā vai CAT nav; CW, SSB un FM paliek raiduztvērēja režīms. Sacensībās bez telefonijas tas seko arī SSB režīmā. Bez CAT diapazonu nosaka WSJT-X: 28,074 MHz ir 10 metri vai 144 MHz, ja logā **Tabella per banda…** (Tabula pa diapazoniem…) ir šis transverters un sacensības ir tikai VHF. Ja sacensības šo režīmu nepieļauj, QSO žurnālā nenonāk: tas paliek WSJT-X žurnālā, un ziņojums to pasaka. Ja portu jau izmanto cita programma (JTAlert, GridTracker, cita žurnāla programma), lietojiet **Indirizzo multicast** (Multicast adrese) 224.0.0.1, to pašu arī WSJT-X (Settings › Reporting › UDP Server): tā saņem visas. Skaitās tikai programmas, kas darbojas šajā datorā; ja jūsu WSJT-X ir citā datorā, ieslēdziet **Da un altro PC** (No cita datora).

### Rezultāts tiešsaistē

Rezultāts tiešsaistē publicē jūsu deklarēto rezultātu reāllaika rezultātu tablo, kamēr notiek sacensības. **Pēc noklusējuma tas ir izslēgts**: YA-CONTEST neko nesūta, līdz jūs to paši ieslēdzat.

**Kā ieslēgt.** Divos veidos, pēc izvēles:

- vienām sacensībām: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Iestatījumi › Šo sacensību dati un kategorija… › Sūtīt rezultātu) vai **Impostazioni › Rete… › Questo contest** (Iestatījumi › Tīkls… › Šīs sacensības);
- visām sacensībām: **Impostazioni › Rete… › Tutti i contest** (Iestatījumi › Tīkls… › Visas sacensības).

Jaunas sacensības vienmēr sākas izslēgtas, ja vien neesat izvēlējušies **Tutti i contest** (Visas sacensības).

**Ko sūta un kam.** Ik pēc **n minūtēm** (noklusējums 5, no 2 līdz 60) tiek nosūtīts XML ziņojums `<dynamicresults>`, tādā pašā formātā kā N1MM, Win-Test, DXLog un QARTest. Tajā ir:

- izsaukuma signāls, operatori (tikai izsaukuma signāli) un klubs;
- sacensību kategorija: operators, palīdzība (ASSISTED vai NON-ASSISTED), diapazoni, jauda, režīms, raidītāji, stacija, laiks un overlay;
- CQ un ITU zona, sekcija vai province, DXCC prefikss un lokators;
- katram diapazonam QSO, punkti un reizinātāji; pēc tam kopsummas un rezultāts.

Žurnāls netiek sūtīts: nekādu korespondentu izsaukuma signālu, nekāda e-pasta, nekādas adreses. Izvēlieties serverus:

| Serveris | Kā sūta | Konts |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST uz `https://contestonlinescore.com/post/`, XML UTF-8 kodējumā, HTTP Basic autentifikācija | Bezmaksas profils contestonlinescore.com/profile: **Nominativo COSB** (COSB izsaukuma signāls) un **Password COSB** (COSB parole). Galvenais izsaukuma signāls autentificē arī pārējos profila izsaukuma signālus. |
| **contestscope.com** (ContestScope) | Atsevišķi nesūta: ContestScope rāda rezultātus, kas nonāk COSB | Atzīmējot to, ieslēdzas COSB. ContestScope konts vajadzīgs tikai personiskajiem skatiem (MY RACE, Cockpit). |
| **contest.run** (R4WW Live Score) | POST uz `http://contest.run`, tas pats XML | Nav obligāti. Bez **utente** (lietotāja) un **password** (paroles) sūtīšana ir anonīma, un sacensību laikā izsaukuma signāls redzams daļēji paslēpts. Ar reģistrētu lietotāju (bez maksas, jāsakrīt ar sacensību izsaukuma signālu) rezultāts ir aizsargāts. Dokumentētā adrese nav šifrēta. |
| **Altri server** (Citi serveri) | Pa vienam rindā, tas pats XML (piem., `https://hamscore.com/postxml/`), ar kopīgiem **Utente** (Lietotājs) un **Password** (Parole) | Atkarībā no servera. |

Dažām sacensībām dažādos serveros ir atšķirīgi nosaukumi, un YA-CONTEST tos pielāgo pats. Piemēram, ARI sekciju sacensības kļūst par ARI-SEZIONI. IARU R1 VHF kļūst par VHF-REG-1 COSB un par REG1-50, REG1-145 vai REG1-432-UP contest.run, atkarībā no kategorijas diapazona.

**Kļūdas un atkārtoti mēģinājumi.** Josla rāda brīdinājumu tikai tad, kad mainās iznākums. Brīdinājumi ir itāliski: izsaukuma signāls vai parole nav pieņemta, sacensības slēgtas vai neatpazītas, kategorija noraidīta, serveris nav sasniedzams. Bez tīkla vai tad, ja serveris uz brīdi nedarbojas, sūtīšanu mēģina atkārtoti pēc 1, 2, 4… minūtēm, nekad biežāk par izvēlēto intervālu. Kļūdas, kas neatrisinās pašas, piemēram, nepareiza parole vai slēgtas sacensības, mēģina atkārtoti tikai nākamajā intervālā. Nozīme ir tikai pēdējam rezultātam: nenosūtītie starprezultāti tiek atmesti. **Ultimo invio** (Pēdējā sūtīšana) rāda iznākumu, un **Invia ora** (Sūtīt tagad) nosūta uzreiz ar jau saglabātajiem iestatījumiem.

**Kad tas tiek sūtīts.** Rezultāts tiek sūtīts automātiski sacensību laikā un līdz 6 stundām pēc beigām. Ja vēlāk atverat žurnālu, lai to labotu, nekas vairs netiek sūtīts; **Invia ora** (Sūtīt tagad) to tik un tā nosūta vienu reizi. Ja programma nezina sacensību datumus, tas tiek sūtīts vienmēr.

> ℹ Piezīme: Salīdzinot ar iepriekšējām versijām, sūtīšana ir pārgājusi uz contestonlinescore.com dokumentēto formātu: tīrs XML ar izsaukuma signālu un paroli. Agrāk tika sūtīts formas lauks bez autentifikācijas. Ja bijāt ieslēguši **Invia il punteggio** (Sūtīt rezultātu), izvēle saglabājas un attiecas uz visām sacensībām. Pirmajā palaišanas reizē brīdinājums atgādina ievadīt COSB izsaukuma signālu un paroli. Ja tas nebija ieslēgts, tas paliek izslēgts.

> ⚠ Uzmanību: Daži nolikumi ierobežo, ko NON-ASSISTED stacija drīkst skatīt sacensību laikā. ContestScope, piemēram, slēpj diapazonu detaļas atbilstoši deklarētajai kategorijai. Pārbaudiet sacensību nolikumu.

### Rezerves kopija

**Cartella di copia (anche cloud)** (Kopiju mape, arī mākonī): piemēram, OneDrive vai Dropbox mape vai USB zibatmiņa. Ierakstiet to vai izvēlieties ar **Sfoglia…** (Pārlūkot…). Žurnāls tiek kopēts ik pēc 10 QSO un ik pēc 10 minūtēm jaunā failā `… .copia-data-ora.yalog`; no katra žurnāla paliek pēdējās 5 kopijas.

Ja mapes nav, atverot jaunas sacensības, to piedāvā dzeltena josla augšā: **Scegli la cartella…** (Izvēlēties mapi…), **Non chiedermelo più** (Vairs nejautāt) vai **Chiudi** (Aizvērt) (lauks **Senza cartella** (Ja mapes nav)). Ja kopēšana pārstāj izdoties, piemēram, tāpēc, ka zibatmiņa ir atvienojusies, josla to paziņo ar iemeslu, līdz tā atsākas; atvērtais žurnāls nav skarts.

### Club Log

Ar **Invia i QSO a Club Log** (Sūtīt QSO uz Club Log) katrs tikko ierakstītais QSO tiek nosūtīts uz clublog.org sacensībās **DXpedition**; ar **Anche nei contest** (Arī sacensībās) – visās sacensībās. Bez tīkla QSO paliek rindā un tiek nosūtīti, kad tīkls atgriežas. Ja Club Log noraida kādu QSO, apakšējā josla pasaka, kuru un kāpēc, un pārējos turpina sūtīt. Vajadzīgs **E-mail**, **Password** (Parole; labāk Club Log «Application Password»), **Nominativo del log** (Žurnāla izsaukuma signāls; tukšs = atvērto sacensību izsaukuma signāls) un **Chiave API** (API atslēga), ko Club Log izsniedz pēc pieprasījuma savā palīdzības dienestā.

**File › Invia tutto il log a Club Log** (Fails › Sūtīt visu žurnālu uz Club Log) nosūta visu žurnālu vienā failā: pirmajai nosūtīšanai vai pēc ilgāka laika bez tīkla. IAC grupā tiek nosūtīti tikai viena izsaukuma signāla QSO (12. nodaļa).

### QRZ.com

**Cerca i nominativi su QRZ** (Meklēt izsaukuma signālus QRZ): pēc īsas rakstīšanas pauzes zem lauka parādās vārds, pilsēta, lokators, QSL manager un LoTW. Pilni dati – ar QRZ XML abonementu; bez tā – tikai daļa. **Invia i QSO al logbook QRZ** (Sūtīt QSO uz QRZ logbook; DXpedition vai arī sacensībās) ar **Chiave API del logbook** (Logbook API atslēga), ko nokopē no logbook iestatījumiem qrz.com vietnē. IAC grupā automātiski tiek nosūtīti tikai īpašnieka QSO (12. nodaļa).

> ℹ Piezīme: Sacensībās, kurās aizliegtas izsaukuma signālu datubāzes (WRTC), check partial izmanto tikai jau nostrādātos izsaukuma signālus, bet N+1 un QRZ ir izslēgti.

**LoTW un QRZ pēc sacensībām.** **File › Invia i QSO a LoTW e QRZ…** (Fails › Sūtīt QSO uz LoTW un QRZ…) nosūta uz abām platformām atvērtā žurnāla QSO, kurus vēl neesat nosūtījis. Tas der visām sacensībām un stacijas žurnālam. Atzīmējiet, kurp sūtīt, un nospiediet **Invia** (Sūtīt); zem katra punkta parādās rezultāts, un žurnālā paliek atzīmēts, kas jau nosūtīts. IAC grupā tiek nosūtīti tikai pašreizējā operatora QSO (12. nodaļa).

- **LoTW** darbojas caur ARRL programmu **TQSL**, kurai jābūt instalētai ar jūsu sertifikātu. Izvēlieties **Station Location** (tai jāatbilst žurnālā lietotajam izsaukuma signālam). Sertifikāta paroli, ja tāda ir, prasa TQSL.
- **QRZ.com** vajadzīga **Chiave API del logbook** (Logbook API atslēga), ko atradīsiet logbook iestatījumos qrz.com vietnē. QSO tiek sūtīti pa vienam, aptuveni divi sekundē: 1000 QSO aizņem apmēram desmit minūtes. **Ferma** (Apturēt) pārtrauc sūtīšanu; nākamajā reizē tā turpinās no vietas, kur apstājāties.

Atkārtotie un «Non contare» (Neskaitīt) QSO netiek sūtīti. Pēc nosūtīšanas izlabots QSO atgriežas starp sūtāmajiem. **Invia di nuovo anche i QSO già inviati** (Vēlreiz sūtīt arī jau nosūtītos QSO) sāk visu no sākuma: QRZ un LoTW atpazīst dublikātus.

### QLog

[QLog](https://github.com/foldynl/QLog) ir OK1MLG stacijas žurnāls. Ar **Invia i QSO a QLog** (Sūtīt QSO uz QLog; Impostazioni › Rete › QLog) katrs reģistrētais QSO nonāk arī QLog žurnālā, visās sacensībās (atkārtotie ne). **File › Invia tutto il log a QLog** (Fails › Sūtīt visu žurnālu uz QLog) sūta visu žurnālu un izlaiž QSO, kas QLog jau ir (tas pats izsaukuma signāls, diapazons, režīms un minūte): to var atkārtot, neradot dublikātus. Ir divas **Metodi** (Metodes):

- **Database (qlog.db)** (Datubāze): YA-CONTEST raksta tieši QLog failā. Tukšs **File qlog.db** (Fails qlog.db) = noklusējuma fails: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Pārlūkot…) citam failam. Pirms rakstīšanas YA-CONTEST pārbauda žurnāla shēmas versiju (pārbaudīta līdz 45) un vajadzīgās kolonnas: ja tās neatpazīst, neraksta un par to paziņo. Ar ieslēgtu **Copia di sicurezza** (Rezerves kopija) pirms katras sesijas pirmās rakstīšanas qlog.db tiek nokopēts blakus oriģinālam (`qlog.db.yacontest-data-ora.bak`, glabā pēdējās 5). **Prova** (Pārbaudīt) atver failu tikai lasīšanai un parāda tā shēmu.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST sūta katru QSO tāpat kā WSJT-X uz **Indirizzo UDP di QLog** (QLog UDP adrese; noklusējums 127.0.0.1:2237; QLog: Iestatījumi › WSJT-X). Tā ir drošākā metode, kamēr QLog ir atvērts: QLog pats reģistrē QSO ar savu stacijas profilu. Ja YA-CONTEST arī saņem no WSJT-X portā 2237, nomainiet vienu no diviem portiem.

Kas tiek pārraidīts: izsaukuma signāls, datums un laiks, frekvence, diapazons, režīms un apakšrežīms, atskaites, nosūtītā un saņemtā apmaiņa (STX/SRX un STX_STRING/SRX_STRING), lokators un attālums, ja ir, CONTEST_ID (sacensību Cabrillo nosaukums), operators, stacijas izsaukuma signāls un lokators, DXCC valsts, kontinents, CQ un ITU zonas (no cty.dat), jauda, komentārs. ADIF lauki bez kolonnas QLog (kā pilnā YA-CONTEST apmaiņa) nonāk QLog laukā «fields» un atkal parādās tā ADIF eksportos.

> ⚠ Uzmanību: Ar metodi Database un atvērtu QLog QSO failā ir uzreiz, bet QLog žurnāla tabula pati neatjaunojas: QLog tabulu pārlasa, kad maināt filtru vai meklējat, kad reģistrējat QSO QLog vai pēc restartēšanas. YA-CONTEST raksta tikai jaunas rindas un nekad neaiztiek QLog rindas: **YA-CONTEST veiktie labojumi un dzēšanas nenonāk QLog** (ne ar vienu metodi); tie jāatkārto QLog.

## 14. Eksports un žurnāla nosūtīšana

Izvēlne **File › Esporta** (Fails › Eksportēt):

| Punkts | Fails |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = pirmā QSO diena), Cabrillo 3 ar sacensību galveni un kategoriju, deklarēto rezultātu un QTC. Atveras tas pats logs, kas ar **Prepara il Cabrillo per l'invio** (Sagatavot Cabrillo iesūtīšanai) |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | viens fails katram diapazonam (REG1TEST), nekad dažādi diapazoni vienā failā: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, jūsu izvēlētajā mapē; ja nolikums prasa savu nosaukumu, tiek izmantots tas (Romagna: `NOMINATIVO_432F.edi`); katra SSB/CW QSO režīmu nosaka pēc abiem raportiem (2 cipari = telefonija, 3 cipari = CW): 1 SSB, 2 CW, 3 raidīts SSB un saņemts CW, 4 raidīts CW un saņemts SSB. Jauktam QSO pietiek izlabot saņemto raportu. Raporti, kas beidzas ar s, a vai m (59s, 55a), paliek, kā tos ierakstījāt, un režīmu nemaina |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (QSL etiķetes, CSV drukāšanai) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Rezultāta kopsavilkums…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO, punkti un reizinātāji pa diapazoniem, atkārtotie, QTC, ODX, rezultāts |

Cabrillo īpatnības atbilstoši nolikumiem:

- LOCATION: ASV un Kanādai štats vai sekcija, pārējiem «DX»; ARI Sezioni un 40/80 – ASC kods (vai NM);
- RST kontrolnumurā tikai tad, ja sacensības to paredz;
- saņemtais kārtas numurs ar 3 cipariem («7» → «007»);
- IOTA atsauces ar defisi (EU-031) sacensībās ar IOTA lauku;
- raidītāja kolonna WRTC, multi-two un tām multi-single kategorijām, kas pieļauj mult staciju;
- CQ WW RTTY: «DX» stacijām ārpus ASV un Kanādas; IOTA: CATEGORY-DXPEDITION.

**Imports.** **File › Importa › Log Cabrillo, ADIF o EDI…** (Fails › Importēt › Cabrillo, ADIF vai EDI žurnāls…) vispirms rāda visu izvēlēto failu kopsavilkumu: izsaukuma signāls, datumi, jaunie un žurnālā jau esošie QSO un brīdinājumi (citas sacensības, cits izsaukuma signāls, ārpus sacensību laika). Ar **Importa** (Importēt) programma blakus oriģinālam izveido žurnāla kopiju un pievieno QSO, izlaižot jau esošos (tas pats izsaukuma signāls, diapazons, režīms un minūte; ja failā vienā minūtē ir divi, bet žurnālā tikai viens, otrs tiek pievienots). WAE sacensībās no Cabrillo (arī no N1MM veidotā) tiek importēti arī **QTC**, gan saņemtie, gan nosūtītie, neatkārtojot jau esošos. **File › Importa › Definizione di contest N1MM (.udc)…** (Fails › Importēt › N1MM sacensību apraksts (.udc)…) pievieno sacensības (saglabātas profila mapē `contest`): pārbaudiet punktus un reizinātājus, UDC neapraksta visu. **Modifica › Annulla ultima modifica al log** (Rediģēt › Atsaukt pēdējo žurnāla izmaiņu) noņem visu kopā, arī QTC, un arī pārējās darbvietās.

**EDI faila imports.** Kopsavilkumā QSO jau ir žurnālā, ja tam ir tā pati stacija un diapazons 10 minūšu robežās (kur režīms ietekmē atkārtotos, CW un telefonija ir divi QSO). Rindas `ERROR` netiek importētas.

Žurnālu organizatoram nosūta caur tā vietni vai pa e-pastu, ar eksportēto Cabrillo (vai EDI) failu.

### Cabrillo sagatavošana iesūtīšanai

**File › Prepara il Cabrillo per l'invio…** (Fails › Sagatavot Cabrillo iesūtīšanai…) vienā logā vēlreiz pārbauda žurnālu un sagatavo failu:

- izvēlētā **kategorija** un pārējās iespējamās, ar katras QSO, punktiem, reizinātājiem un rezultātu un ar to, cik QSO paliktu ārpusē; **Passa a questa** (Pāriet uz šo) to nomaina;
- **deklarētais rezultāts**: jūsu kategorijas, nevis visa žurnāla rezultāts (ja, piemēram, esat 20 m kategorijā, skaitās 20 m);
- **kur sūtīt** un termiņš, aprēķināts pēc nolikuma: pārbaudiet to sacensību vietnē;
- **norādes**: trūkstoši dati (vārds, e-pasts, operatori), nepilnīgi kontrolnumuri, zonas 00, QSO ārpus sacensību laika, neparedzēti diapazoni vai režīmi un viss, ko atrod nolikuma pārbaude. Dubultklikšķis uz rindas: labot QSO.

**Salva il Cabrillo…** (Saglabāt Cabrillo…) ieraksta failu; to var saglabāt arī tad, ja norādes paliek. **Ricontrolla** (Pārbaudīt vēlreiz) aprēķina no jauna. **Log inviato** (Žurnāls nosūtīts) žurnālā atzīmē, ka to esat nosūtījis, un atzīmi noņem, nospiežot vēlreiz; tas ir arī EDI žurnālu logā.

**File › Quale categoria?…** (Fails › Kura kategorija?…) rāda tikai kategoriju salīdzinājumu, arī sacensību laikā. Pārbaudi izslēdz tur vai logā **Dati e categoria** (Dati un kategorija): tad deklarētais rezultāts ir visa žurnāla rezultāts.

**Vēl nenosūtītie žurnāli.** Palaišanas laikā logs atgādina par pabeigtajiem sacensību žurnāliem, kas vēl nav atzīmēti kā nosūtīti, ar termiņu un atlikušo laiku (līdz 7 dienām pēc tā): **Apri il log** (Atvērt žurnālu), **Log inviato** (Žurnāls nosūtīts) vai **Ricordamelo la prossima volta** (Atgādināt nākamreiz). To izslēdz tajā pašā logā vai sadaļā **Dati e categoria** (Dati un kategorija).

### EDI žurnālu sagatavošana iesūtīšanai

**File › Prepara i log EDI per l'invio…** (Fails › Sagatavot EDI žurnālus iesūtīšanai…) uzreiz ieraksta pa EDI failam katram nostrādātajam diapazonam mapē `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (pārnēsājamajā versijā – `profilo/EDI`; ar **Cambia cartella…** (Mainīt mapi…) izvēlaties citu), kā arī pārskatu `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, un pārbauda tos tā, kā to dara pārbaudes roboti (IARU/ARI robots, VHFcc, UBN pārskati). Augšā kopsavilkums pa diapazoniem: QSO, atkārtotie, punkti, rezultāts, ODX, sekcija un kategorija. Zemāk piezīmes, pa diapazoniem un vispirms kļūdas: trūkstoši, nederīgi vai 4 rakstzīmju lokatori; lokators, kas atšķiras no datubāzēs esošā (call history, MasterVHF, CALL3, vhf.csv: redzami abi) vai no tās pašas stacijas citā diapazonā dotā; lokators, kas sakrīt ar jūsējo; frekvence ārpus faila diapazona; neatzīmēti atkārtotie; QSO ārpus datumiem vai garāki par sacensību ilgumu; trūkstoši, neskaitliski, atkārtoti vai ar robiem RST un kārtas numuri; režīma kods, kas nesaskan ar RST; nederīgi izsaukuma signāli; nepilnīga galvene (PCall, PWWLo, PSect, PBand, RName, e-pasts RHBBS, operatori vairāku operatoru kategorijā, TName); pārrēķināti punkti, kopsummas un ODX; neparasti attālumi mikroviļņos. Eiropā lokatoru sacensību laikā nemaina: QSO, kas nosūtīts ar citu lokatoru, vai dažādu diapazonu faili ar atšķirīgu PWWLo ir kļūdas. Klikšķis uz piezīmes atlasa QSO žurnālā (dubultklikšķis žurnālā, lai to labotu); pēc tam **Ricontrolla e riscrivi** (Pārbaudīt vēlreiz un pārrakstīt). Ja nolikuma sekcija nav izvēlēta, logs to pasaka, un **Dati e categoria…** (Dati un kategorija…) ļauj to izvēlēties. **Apri cartella** (Atvērt mapi) parāda failus, kas gatavi augšupielādei sacensību vietnē. Ja EDI failu esat mainījis ar roku, programma to pati nepārraksta: tā jautā **Tieni il mio** (Paturēt manu) vai **Riscrivi** (Pārrakstīt). Paturētais fails paliek, kāds ir, arī ja vēlāk labojat žurnālu; **Ricontrolla e riscrivi** (Pārbaudīt vēlreiz un pārrakstīt) jautā no jauna.

**Kur sūtīt.** Augšā ir adrese, uz kuru sūtīt žurnālus, termiņš un nolikuma piezīmes, ar **Apri** (Atvērt), kas atver vietni vai e-pastu. Programma pati neko nenosūta. Ja diapazoniem termiņi ir dažādās dienās, kolonna **Entro il** (Līdz) blakus katram diapazonam rāda tā datumu; augšā un palaišanas atgādinājumā ir tuvākais. IAC grupā ir viens fails katram operatoram un katram diapazonam (12. nodaļa).

**Sekcija un stacijas dati.** Sekciju izvēlas tabulā katram diapazonam atsevišķi. **Stazione per banda…** (Stacija pa diapazoniem…) glabā katra diapazona jaudu, antenu, augstumu un raiduztvērēju un attiecas uz visām sacensībām; ja lauks ir tukšs, tiek izmantoti stacijas kopīgie dati. Ja failā ierakstītie operatori nav tie, kas veica QSO, to pasaka īpaša rinda, un **Usa chi ha fatto i QSO** (Ņemt QSO veicējus) tos sakārto; **Elenco della stazione** (Stacijas saraksts) atgriež iepriekšējo. Katram diapazonam atsevišķi izdarītās izvēles attiecas tikai uz šo žurnālu; ja maināt sekciju vai operatorus logā **Dati e categoria** (Dati un kategorija), visos diapazonos ir spēkā jaunie.

**QSO ar 0 punktiem.** QSO «Non contare» (Neskaitīt) tiek izvadīti kā rinda `ERROR`. Tie, kas veikti pēc beigām, pēc kategorijas 6 stundām, bez lokatora vai ar 4 rakstzīmju lokatoru, kur vajag 6, paliek failā ar 0 punktiem, ārpus kopsummām.

Pārbaude atzīmē arī: nekad neredzētu izsaukuma signālu, gandrīz tādu pašu kā zināms no tā paša lokatora, lokatoru, kas atšķiras no stacijas ierastā, izsaukuma signālus ar vairāk nekā 14 rakstzīmēm, rindas virs 75 rakstzīmēm, burtus ar diakritiskajām zīmēm, atkārtotus vai nevietā esošus galvenes ierakstus.

### Statistika un žurnālu pārbaude

**Fails › Statistika un žurnālu pārbaude…** izveido publicējamas tīmekļa lapas: rezultātu, QSO pa stundām un diapazoniem, kontinentus, reizinātājus, valstis un tuvināmu karti ar DXCC valstīm, call area, kvadrātiem un IOTA grupām. Sacensībās ar lokatoru ir arī attālumi un tālākie QSO. Lapas atveras arī bez interneta un ir nokopējamas tādas, kādas ir, jebkurā tīmekļa vietnē.

**Atvērtās sacensības**: jūsu žurnāla lapa.

**Žurnālu mape**: vairāku staciju Cabrillo, EDI vai `.yalog` žurnāli, piemēram, sacensību rīkotāja saņemtie. Programma atpazīst sacensības, pārrēķina rezultātus un katru QSO meklē korespondenta žurnālā. Iespējamie iznākumi:

| Iznākums | Nozīme |
|---|---|
| apstiprināts | abi žurnāli sakrīt |
| nav pārbaudāms | otra stacija žurnālu nav atsūtījusi: QSO ir derīgs |
| nepareizs izsaukuma signāls | QSO ir žurnālā stacijai ar gandrīz tādu pašu signālu: anulēts |
| nepareizs kontrolnumurs | ierakstītais kontrolnumurs nav pārraidītais: anulēts |
| nav otrā žurnālā | otra stacija žurnālu atsūtījusi, bet QSO tajā nav: anulēts |
| cits diapazons | abas stacijas to ierakstījušas dažādos diapazonos: anulēts |
| cits laiks | abi laiki pārāk atšķiras: QSO ir derīgs, ar brīdinājumu |
| nav atļauts | ārpus laika, neparedzēts diapazons vai nolikumā neatļauts: anulēts |

Pieļaujamo laika starpību un sodu izvēlas logā. RST netiek salīdzināts. WAE QTC rindas netiek krusteniski pārbaudītas. Rezultātu tabula ir programmas aprēķins, nevis sacensību oficiālais rezultāts.

**2–4 vienu un to pašu sacensību žurnālu salīdzinājums**: lapa ar rezultātu un QSO pa stundām, QSO un reizinātājiem pa diapazoniem, pārtraukumiem un stacijām, ar kurām sazinājies tikai viens. Katrai stacijai uzskaitīti garām palaistie reizinātāji ar laiku un izsaukuma signālu tam, kurš tos nostrādājis. Der arī jūsu dažādu gadu žurnāli. Lapā ir visu salīdzināto žurnālu QSO: publicējiet to tikai ar to autoru piekrišanu.

Zem katras stacijas kartes **Atkārtot sacensību gaitu** rāda sakarus tādā secībā, kādā tie notikuši; ar slīdni var pāriet uz precīzu laiku.

CW sacensībās pārbaude uzskaita arī visbiežāk nepareizi uztvertās zīmes, piemēram, 5 ierakstīts kā H: katram viņa paša privātajā failā, visu kopā – sākumlapā.

Rezultāts nonāk mapē `Documenti/YA-CONTEST/statistiche`: mape `sito` ir publicēšanai; mapē `rapporti-privati` ir fails katrai stacijai ar tās kļūdām, un to **nedrīkst publicēt**: katram nosūta viņa failu. Lapās nav vārdu, e-pasta adrešu, adrešu vai precīzu stacijas lokatoru, tikai kvadrāts (JN70).

IOTA grupas parādās kartē, ja esat lejupielādējis sarakstu (**Iestatījumi › Datubāzes**): aizpildītas – sasniegtās izvēlētajā diapazonā, tikai ar kontūru – sasniegtās citos diapazonos. Lapās nonāk tikai sasniegtās grupas, nevis saraksts.

Tas pats bez logiem, no komandrindas:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

Pirmajai komandai vajag tikai `--statistiche`, otrajai – divus žurnālus; pārējo var izlaist.

## 15. Iestatījumi, pa vienam logam

### Šīs darbvietas diapazoni

Atveras pats pirmajā reizē katrā datorā, nekad sacensību laikā, un to atkal atver ar **Impostazioni › Bande di questa postazione…** (Iestatījumi › Šīs darbvietas diapazoni…) (arī no izvēlnes **Aiuto** (Palīdzība)). Atzīmējiet diapazonus, ko varat izmantot no šejienes: pārējie pazūd no pogām, spotu brīdinājumiem un tabulām, bet netiek bloķēti.

- Ja raiduztvērējs pāriet uz neizvēlētu diapazonu, programma tam seko, ieraksta QSO un to paziņo vienu reizi, piedāvājot **Aggiungila** (Pievienot) vai **Nascondi** (Slēpt).
- Žurnālā jau esošie QSO vienmēr ir redzami un skaitās.
- Ja logu aizverat bez atbildes, paliek visi diapazoni.
- Lai vienmēr redzētu visu, izslēdziet **Impostazioni › Nascondi le bande che questa postazione non usa** (Iestatījumi › Slēpt diapazonus, ko šī darbvieta neizmanto).

### Iestatījumu vednis

Jaunā instalācijā tas pirmajā palaišanā atveras pats; kas atjaunina programmu, tas savukārt vienu reizi redz īsu vedni tikai ar **jaunajām opcijām**. Sacensību laikā tas neatveras. To var atvērt, kad vēlaties, ar **Aiuto › Verifica guidata delle impostazioni…** (Palīdzība › Iestatījumu vednis…), bet īso – ar **Aiuto › Opzioni nuove di questa versione…** (Palīdzība › Šīs versijas jaunās opcijas…). Redzami tikai tie soļi, kas vajadzīgi jūsu diapazoniem un iekārtām; **Mostra tutto** (Rādīt visu) parāda visus 16:

| Solis | Ko pārbauda |
|---|---|
| Lingua (Valoda) | izvēlņu un logu valoda |
| Stazione (Stacija) | izsaukuma signāls un lokators |
| Bande di questa postazione (Šīs darbvietas diapazoni) | diapazoni, ko izmantojat no šī datora, un vai VHF modulis atveras pats |
| Radio (Raiduztvērējs) | CAT savienojums ar pārbaudi «leggi frequenza e modo» (nolasīt frekvenci un režīmu; tikai nolasa) |
| Trasmissione (Raidīšana) | PTT, CW un RTTY, ar izmēģinājumu ēterā |
| Audio | raiduztvērēja skaņas karte ar līmeņa mērījumu (tikai klausīšanās) |
| Messaggi F1–F6 (Ziņojumi F1–F6) | pirmie seši ziņojumi |
| Avvisi in gara (Brīdinājumi sacensībās) | neatļauts režīms vai diapazons, sacensību beigas, jau nostrādātas balsis pelēkā krāsā |
| Contest VHF (VHF sacensības) | lokatori, nepabeigti QSO, vieta CQ saukšanai un VHF moduļa vednis |
| Cluster e rete (Klasteris un tīkls) | klasteris, rezultāts tiešsaistē un citi pakalpojumi |
| Rotore e amplificatore (Rotators un pastiprinātājs) | tikai tad, ja tos vadāt no datora: katra rotatora diapazoni, gala atdure, aizliegtie sektori un 10° pārbaude |
| Banche dati e ora (Datubāzes un laiks) | cty.dat, MASTER.SCP un datora pulkstenis |
| Copia di sicurezza (Rezerves kopija) | žurnāla kopiju mape |
| Aggiornamenti (Atjauninājumi) | vai tos meklēt un instalēt automātiski |
| Funzioni facoltative (Izvēles funkcijas) | brīvā ievade, atstarpe, kas izlaiž raportus, pēdējo 30 sekunžu noklausīšanās, slēpti tālie spoti: pēc noklusējuma viss izslēgts |
| Riepilogo (Kopsavilkums) | kas vēl jāpārbauda |

Blakus katram solim ir ✓ (kārtībā), **!** (jāpārbauda) vai **–** (netiek izmantots). Ar **Avanti** (Tālāk; arī Enter) un **Indietro** (Atpakaļ) pārvietojas; **Salta questo passo** (Izlaist šo soli) iet tālāk, un kopsavilkums to jums atgādina; **Finisci dopo** (Pabeigt vēlāk; vai Esc) aizver, un nākamajā palaišanā turpinās no turienes; **Non mostrarla più** (Vairs nerādīt) to izslēdz. Izvēles ir tās pašas, kas šīs nodaļas logos: vednis atver tos pašus logus. Pirmās palaišanas vedni izslēdz arī ar **Impostazioni › Verifica guidata al primo avvio** (Iestatījumi › Iestatījumu vednis pirmajā palaišanā). Īsajā vednī **Finisci dopo** atceras soli, bet tas pats vairs neatveras: to atradīsiet izvēlnē **Aiuto** (Palīdzība). To izslēdz ar **Impostazioni › Opzioni nuove dopo un aggiornamento** (Iestatījumi › Jaunās opcijas pēc atjaunināšanas).

> ⚠ Uzmanību: Solī **Trasmissione** (Raidīšana) poga TUNE tiešām raida izvēlēto sekunžu skaitu. Vispirms pieslēdziet slodzes ekvivalentu vai iestatiet minimālo jaudu brīvā frekvencē jūsu antenas diapazonā. Tā sākas tikai ar klikšķi vai atstarpes taustiņu, nekad ar Enter; Esc to aptur. Solī **Rotore e amplificatore** (Rotators un pastiprinātājs) poga **Prova: gira di 10°** (Pārbaude: griezt par 10°) tiešām pagriež antenu, tikai ar klikšķi; **STOP** to aptur.

### Stazione (Stacija)

| Lodziņš | Ko dara |
|---|---|
| Nominativo (Izsaukuma signāls) | jūsu izsaukuma signāls |
| Locatore (6 caratteri) (Lokators, 6 rakstzīmes) | attālumiem, azimutam un VHF sacensībām |
| Zona CQ, Zona ITU (CQ zona, ITU zona) | tiek noteiktas pēc izsaukuma signāla (cty.dat) pie katras maiņas; mainiet tās tikai tad, ja strādājat no citas zonas |
| Sezione / stato (ARRL, RAC…) (Sekcija / štats) | ASV un Kanādai štats vai sekcija; visiem pārējiem «DX», kas tiek aizpildīts automātiski |
| Provincia (Province) | Itālijas provinces saīsinājums (piem., NA): ARI DX, 40/80, Itālijas sacensības |
| Codice ASC Sezione ARI (ARI sekcijas ASC kods) | piem., C08: tiek ierakstīts LOCATION laukā ARI Sezioni un 40/80; tukšs = nav biedrs (NM) |
| Club e numero socio (Klubs un biedra numurs) | klubu sacensībām (piem., INORC 123, MF 456); tukšs = kārtas numurs |
| Riferimento IOTA (IOTA atsauce) | tikai tad, ja raidāt no salas (piem., EU-031) |
| Potenza (W) (Jauda) | |
| Antenna (Antena) | |

Ar OK sacensības tiek atvērtas no jauna, un punkti tiek pārrēķināti.

### Radio, keyer e audio (Raiduztvērējs, manipulators un audio)

**Radio (CAT con Hamlib)** (Raiduztvērējs, CAT ar Hamlib)

| Lodziņš | Noklusējums | Ko dara |
|---|---|---|
| Collegamento (Savienojums) | nessuna radio (bez raiduztvērēja) | 10. nodaļa |
| Radio (Raiduztvērējs) | | modelis no Hamlib saraksta |
| Porta COM del CAT (CAT COM ports) | | tikai COM/USB portam |
| Indirizzo IP della radio (Raiduztvērēja IP adrese) | | tikai LAN tīklam |
| Porta di rete (Tīkla ports) | 0 | 0 = standarta (Icom 50001, Kenwood 60000) |
| Utente della radio (Raiduztvērēja lietotājs) | | Icom: lietotājs no raiduztvērēja izvēlnes Tīkls; Kenwood: administrators vai KNS lietotājs |
| Password della radio (Raiduztvērēja parole) | | |
| Audio dalla rete (Audio no tīkla) | izslēgts | audio uztveršana un raidīšana caur LAN |
| Account Kenwood (Kenwood konts) | administrators | neatzīmēts = reģistrēts KNS lietotājs (TS-990S ir tikai viens konts) |
| Velocità (Ātrums) | 19200 | CAT porta bodi |
| Porta condivisa (ponte interno) (Koplietots ports, iekšējais tilts) | ieslēgts | nepieciešams, ja CAT, PTT un manipulācija ir vienā portā |
| Indirizzo rigctld (rigctld adrese) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Hamlib mape) | tukšs | tukšs = libhamlib programmas mapē un standarta ceļos |
| DATA significa (DATA nozīmē) | atkarībā no sacensībām | ko nozīmē raiduztvērēja režīms DATA: atkarībā no sacensībām, RTTY vai SSB (10. nodaļa) |
| Se il CAT cade (Ja pārtrūkst CAT) | ieslēgts | frekvence sarkanā krāsā, diapazona apstiprināšana pie pirmā QSO un kā pārskatāmi atzīmēti QSO (10. nodaļa) |

**Tasto Invio** (Enter taustiņš) (5. nodaļa)

| Lodziņš | Noklusējums | Ko dara |
|---|---|---|
| Con Invio (Ar Enter) | ESM | ESM kā N1MM vai CT/QARTest stils |
| Scrittura libera (Brīvā ievade) | izslēgts | viss QSO izsaukuma signāla laukā, jebkurā secībā (5. nodaļa) |
| Con Spazio (Ar Atstarpi) | izslēgts | atstarpe izlaiž jau ierakstītos raportus (59, 599); Tab vienmēr iet cauri visiem laukiem |
| Run/S&P automatico (Automātiskais Run/S&P) | ieslēgts | F1 ieslēdz RUN; griežot VFO prom no CQ, notiek pāreja uz S&P; tikai ĪV |
| Cambio di stazione in S&P (Stacijas maiņa S&P) | ieslēgts | griežot VFO, vēl nesauktais izsaukuma signāls tiek izņemts no lauka; tikai ĪV, virs 300 Hz CW un RTTY un 1 kHz telefonijā |
| Paese sconosciuto (Nezināma valsts) | ieslēgts | brīdina, ja cty.dat izsaukuma signālu nepazīst |
| Con e senza /P (Ar un bez /P) | ieslēgts | brīdina, ja stacija jau ir žurnālā ar vai bez /P, /QRP, /M, /A |
| Manca un pezzo (Trūkst vienas daļas) | ieslēgts | ar ESM RUN režīmā sacensībās ar lokatoru Enter prasa tikai to, kā trūkst: LOC? vai NR? |
| Doppi in RUN (Atkārtotie RUN režīmā) | ieslēgts | ar ESM Enter strādā arī ar atkārtotajiem; izslēgts – sūta taustiņu ar «QSO B4» (pēc noklusējuma F7) |
| Modo o banda non ammessi (Neatļauts režīms vai diapazons) | ieslēgts | brīdinājums zem laukiem atbilstoši izmantotajam diapazonam; QSO tik un tā tiek ierakstīts |
| Fine della gara (Sacensību beigas) | ieslēgts | atpakaļskaitīšana pēdējās 15 minūtēs; vēlāk veiktie QSO dod 0 |
| QSO a metà in VHF (Nepabeigti QSO VHF) | ieslēgts | no 50 MHz un augstāk Alt+A ieliek tos sarakstā «Da finire» (Nepabeigtie) |
| Operatori in gruppo (Operatori grupā) | ieslēgts | IAC sacensībās rinda «Operatore» (Operators) zem laukiem un vēlreiz strādājamās stacijas (12. nodaļa) |
| Locatore mai sentito (Nekad nedzirdēts lokators) | ieslēgts | atzīmē QSO ar piedāvātu un neapstiprinātu lokatoru |
| Locatore e paese (Lokators un valsts) | ieslēgts | brīdina, ja šajā kvadrātā nav zināma neviena šīs valsts stacija; ne sacensībās caur Mēnesi |
| Nominativi in attesa in CW (Gaidošie izsaukuma signāli CW) | izslēgts | RUN režīmā, ja kāds izsaukuma signāls gaida, Enter noslēdz QSO un izsauc nākamo vienā ziņojumā |
| QSO incompleto (Nepilnīgs QSO) | brīdina, ka QSO nav derīgs | ar Ctrl+Enter: jautā vai arī saglabā un izlieto numuru |

**Trasmissione** (Raidīšana)

| Lodziņš | Noklusējums | Ko dara |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (PTT → CW aizture) | 50 | 0–1000; katram diapazonam maina tabulā pa diapazoniem |
| Ritardo PTT → RTTY (ms) (PTT → RTTY aizture) | 150 | 0–2000 |
| Coda del PTT (ms) (PTT aste) | 30 | 0–2000; katram diapazonam maina tabulā pa diapazoniem |
| Trasmissione letta dalla radio (No raiduztvērēja nolasīta raidīšana) | ieslēgts | jautā raiduztvērējam, vai tas raida, arī ar mikrofona PTT vai kājas slēdzi; izslēdziet to, ja raiduztvērējs vienmēr rādās raidīšanā |
| IC-9700: MAIN e SUB (IC-9700: MAIN un SUB) | ieslēgts | žurnāls, numuri un rotators paliek uz MAIN (10. nodaļa); izslēgts – tie seko raiduztvērējā izvēlētajam uztvērējam |
| Tempo massimo di trasmissione (s) (Maksimālais raidīšanas laiks) | 120 | 0–3600; aptur ēterā palikušos ziņojumus un programmas PTT. 0 = bez ierobežojuma, zem 15 der 15 (10. nodaļa) |
| Porta PTT (DTR/RTS) (PTT ports) | tukšs | 10. nodaļa |
| Manipolazione CW (CW manipulācija) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (CW / Winkeyer ports) | tukšs | tukšs = PTT ports, ja PTT ir cita porta DTR/RTS (saskarne ar divām līnijām: DTR = CW, RTS = PTT), citādi CAT ports |
| Velocità CW (WPM) (CW ātrums) | 28 | 10–60; pēc tam maina ar PgUp/PgDn |
| Peso del CW (CW svars) | 50 | 25–75 |
| Audio e PTT via TCI (Audio un PTT caur TCI) | izslēgts | SunSDR / ExpertSDR: balss ziņojumi, AFSK un TUNE RTTY režīmā caur TCI, ieskaitot PTT |
| Indirizzo TCI (host:porta) (TCI adrese, host:ports) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE, sekundes) | 5 | 1–60 |
| Numeri tagliati in CW (Saīsinātie skaitļi CW) | solo 5NN | «solo 5NN» (tikai 5NN), «5NN, 0 → T», «5NN, 0 → T, 9 → N» nosūtāmajā kārtas numurā (piem., 001 → TT1) |
| Trasmissione RTTY (RTTY raidīšana) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (FSK ports) | tukšs | 8. nodaļa |
| Tono mark (Hz) (Mark tonis) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter** (Transverteris): Beacon (Bākas; pēc noklusējuma ieslēgts), poga **Tabella per banda…** (Tabula pa diapazoniem…; katra diapazona transverteris, pastiprinātājs, PTT laiki un priekšpastiprinātājs), SDR uz raiduztvērēja starpfrekvences un SDR transverteris: 10. nodaļa.

**Filtri della radio** (Raiduztvērēja filtri)

| Lodziņš | Noklusējums | Ko dara |
|---|---|---|
| Filtro per ogni modo (Filtrs katram režīmam) | ieslēgts | katrā režīma maiņā raiduztvērējs saņem šī režīma filtru |
| CW, stretto / largo (Hz) (CW, šaurs / plats) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, šaurs / plats) | 250 / 500 | 200–3000, ap toņiem |
| SSB, stretto / largo (Hz) (SSB, šaurs / plats) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (CW uztveršana)

| Lodziņš | Noklusējums | Ko dara |
|---|---|---|
| Decodificatore CW (CW dekoders) | ieslēgts | CW teksts no audio ieejas |
| DeepCW | ieslēgts, kur pieejams | pelēks, ja nav modeļa vai ONNX Runtime (Windows 7 pakotne) |
| Numeri abbreviati (Saīsinātie skaitļi) | ieslēgts | saņemtajā kārtas numurā N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (Raiduztvērēja CW filtrs) | 500 | platums, ko izmanto, ja raiduztvērējs savu nepaziņo: dekoders meklē tur, un ūdenskritums to rāda |
| Pitch CW (Hz) | 600 | raiduztvērējā iestatītais uztveramā CW tonis |
| Nominativo dal decodificatore (Izsaukuma signāls no dekodera) | ieslēgts | S&P režīmā atpazītais izsaukuma signāls pats nonāk tukšajā laukā; RUN režīmā tikai tiek piedāvāts |
| Decodifica guidata da MASTER.SCP e call history (MASTER.SCP un call history vadīta dekodēšana) | ieslēgts | dekodera un skimeru (CW un RTTY) izsaukuma signāli salīdzināti ar MASTER.SCP, call history, žurnālu un band map; neskaidrie ar «?», uztvertais teksts nekad netiek pārrakstīts |
| Skimmer audio (banda passante del ricevitore) (Audio skimeris, uztvērēja caurlaides josla) | ieslēgts | vienlaikus dekodē visus CW radio filtra robežās un ieliek tos band map (SKM) |
| Canali dello skimmer audio (Audio skimera kanāli) | 8 | vienlaikus dekodētie signāli (1–16) |
| SNR minimo dello skimmer audio (dB) (Audio skimera minimālais SNR, dB) | 10 | 4–30; zemāks = vairāk vāju signālu, bet vairāk kļūdu |

**Audio**: **Ingresso (dalla radio)** (Ieeja, no raiduztvērēja) un **Uscita (verso la radio)** (Izeja, uz raiduztvērēju), pēc noklusējuma – noklusējuma skaņas kartes. Tālāk **riduzione del rumore in SSB** (trokšņu slāpēšana SSB; RNNoise, pēc noklusējuma izslēgta), **Uscita per l'ascolto** (Izeja klausīšanai: **datora** austiņas vai skaļruņi; attīrītā skaņa dzirdama tikai tur, nevis caur raiduztvērēju; atkārtotai noklausīšanai tā jāizvēlas), **Miscela** (Sajaukums, 70 %) un **Riserva audio** (Audio rezerve, 30 ms), **Riascolto degli ultimi 30 secondi** (Pēdējo 30 sekunžu noklausīšanās; pēc noklusējuma izslēgta) un **Registratore dei QSO** (QSO ierakstītājs): 9. nodaļa.

**Schermo** (Ekrāns): **Disegno software** (Programmatiska zīmēšana) – ja ar veciem video draiveriem logs ir melns, mirgo vai sastingst; stājas spēkā no nākamās palaišanas.

**Amplificatore** (Pastiprinātājs): Modello (Modelis), Porta COM dell'ampli (Pastiprinātāja COM ports), Velocità (Ātrums; 0 = modeļa standarts), Indirizzo IP (IP adrese; tīkla pastiprinātājs; tukšs = COM ports), Porta di rete (Tīkla ports; 0 = standarta), Banda automatica (Automātisks diapazons; pēc noklusējuma ieslēgts), Pannello SPE Expert (SPE Expert panelis; pēc noklusējuma ieslēgts).

**SO2R (dispositivo OTRSP)** (SO2R, OTRSP ierīce): Dispositivo (Ierīce; noklusējums nav), Porta COM del dispositivo (Ierīces COM ports), Velocità (Ātrums; 9600), Cuffie (Austiņas; noklusējums tikai raiduztvērējs ar fokusu), Banda al dispositivo (Diapazons ierīcei; izslēgts) un poga **Prova manuale…** (Manuāls tests…). Sīkāk 10. nodaļā, «SO2R: OTRSP ierīce».

**Antenu rotatori**: atsevišķs logs (**Iestatījumi › Antenu rotatori…**) ar cilni «Opcijas» (automātiska griešana, brīdinājums ārpus staru kūļa, aizliegtie sektori sarkanā krāsā) un četrām cilnēm «Rotators» (10. nodaļa).

### Rete (Tīkls)

| Sadaļa | Lodziņi |
|---|---|
| Cluster / RBN / skimmer | Cluster (saraksts vai sava adrese), Indirizzo tuo n. 1 e n. 2 (Jūsu adrese Nr. 1 un Nr. 2), Connetti all'avvio (Pieslēgties palaišanas laikā) |
| Band map | secība, brīvās vietas ar krāsu un attālumiem; Tieni gli spot scritti da persone (Paturēt cilvēku rakstītos spotus; 30 minūtes) un Tieni gli spot automatici (Paturēt automātiskos spotus; 30 minūtes), no 5 līdz 240; CQ attālums no 50 MHz un augstāk no vājas balss (3000 Hz) un no ļoti stipras (10000 Hz); Frequenza di chiamata (Izsaukuma frekvence; brīdinājums, ieslēgts); Distanza per «Nascondi oltre… km» (Attālums opcijai «Slēpt tālākus par… km»; 800) (11. nodaļa) |
| Altri programmi (Citas programmas) | Messaggi UDP come N1MM, Destinazione e RadioInfo subito oltre (Hz) (UDP ziņojumi kā N1MM, Galamērķis un RadioInfo uzreiz virs (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (No cita datora; izslēgts), Porta UDP (UDP ports), Indirizzo multicast (Multicast adrese) |
| Punteggio online (Rezultāts tiešsaistē) | Questo contest (Šīs sacensības), Tutti i contest (Visas sacensības), Ogni (minuti) (Ik pēc, minūtes), contestonlinescore.com ar Nominativo e Password COSB (COSB izsaukuma signāls un parole), contestscope.com, contest.run ar Utente e Password (Lietotājs un parole), Altri server (Citi serveri) ar Utente e Password, Ultimo invio (Pēdējā sūtīšana) un Invia ora (Sūtīt tagad) |
| Aggiornamento automatico (Automātiskā atjaunināšana) | Cerca da solo le versioni nuove (Automātiski meklēt jaunas versijas); Versione nuova (Jauna versija: lejupielādēt un instalēt, kad aizveru programmu); Questa installazione (Šī instalācija): veids, pēdējā pārbaude un, ja vajadzīga, manuāli ierakstāmā komanda (2. nodaļa) |
| Backup (Rezerves kopija) | Cartella di copia (Kopiju mape); Senza cartella (Ja mapes nav: piedāvāt, kad atveru jaunas sacensības); Log di una versione più nuova (Jaunākas versijas žurnāls; brīdinājums, ieslēgts) |
| Club Log | Invia i QSO (Sūtīt QSO), Anche nei contest (Arī sacensībās), E-mail, Password (Parole), Nominativo del log (Žurnāla izsaukuma signāls), Chiave API (API atslēga) |
| QRZ.com | Cerca i nominativi (Meklēt izsaukuma signālus), Utente (Lietotājs), Password (Parole), Invia i QSO al logbook (Sūtīt QSO uz logbook), Anche nei contest (Arī sacensībās), Chiave API del logbook (Logbook API atslēga) |
| QLog | Invia i QSO a QLog (Sūtīt QSO uz QLog), Metodo (Metode: Database vai UDP), File qlog.db (Fails qlog.db) un Sfoglia (Pārlūkot), Copia di sicurezza (Rezerves kopija), Schemi più recenti (Jaunākas shēmas), Indirizzo UDP di QLog (QLog UDP adrese), Prova (Pārbaudīt) |
| Multi-operatore (Vairāki operatori) | Collega più postazioni (Savienot vairākas darbvietas), Questa postazione (Šī darbvieta), Nome (Nosaukums), Indirizzo della principale (Galvenās darbvietas adrese), Porta TCP (TCP ports), Parola segreta (Slepenais vārds), PC di fiducia (Uzticamie datori), Regole di trasmissione (Raidīšanas noteikumi), Trasmettitore (Raidītājs); Rete caduta (Tīkla pārrāvums; josla augšā, ieslēgta); TX VIETATO (TX AIZLIEGTS; sarkanais panelis virs žurnāla, ieslēgts); CQ automatico e QSO degli altri (Automātiskais CQ un citu QSO; ieslēgts) |

Nozīme izskaidrota 11., 12. un 13. nodaļā.

### Macro e messaggi vocali (Makro un balss ziņojumi)

Sadaļas **Macro CW** (CW makro) un **Macro RTTY** (RTTY makro; katrā 12 rindas; RTTY sadaļā arī **A capo automatico**, Automātiska jauna rinda) un **Fonia (SSB)** (Telefonija), katra arī **in S&P** (S&P režīmā; neobligāti: tukšs = tas pats RUN ziņojums): 6. un 9. nodaļa. Ar labo klikšķi uz F pogas maina tikai vienu ziņojumu.

### Izvēlnes īsumā

| Izvēlne | Punkti |
|---|---|
| File (Fails) | Jaunas sacensības, Atvērt žurnālu, Stacijas žurnāls, Atvērt žurnālu mapi; **Esporta** (Eksportēt: Cabrillo, ADIF, EDI, CSV, QSL uzlīmes, rezultāta kopsavilkums); **Importa** (Importēt: Cabrillo, ADIF vai EDI žurnāls, N1MM apraksts, N1MM makro); Sūtīt QSO uz LoTW un QRZ; Kopēt šīs sacensības stacijas žurnālā; Sūtīt visu žurnālu uz Club Log; Sūtīt visu žurnālu uz QLog; Sagatavot EDI žurnālus iesūtīšanai; Sagatavot Cabrillo iesūtīšanai; Kura kategorija?; Nolikuma pārbaude; Iziet (Alt+E); Statistika un žurnālu pārbaude |
| Modifica (Rediģēt) | Atsaukt pēdējo žurnāla labojumu (Ctrl+Shift+Z); Labot atlasīto vai pēdējo QSO (Ctrl+Shift+S); Dzēst atlasīto QSO (Del); Neskaitīt / atkal skaitīt atlasīto QSO (X-QSO); Jautāt pirms dzēšanas jā/nē; Ielikt gaidīšanā ierakstīto izsaukuma signālu (Alt+A); Piezīme notiekošajam QSO (Alt+N); Mainīt saņemto raportu (Alt+V); Mainīt nosūtīto raportu (Alt+Shift+V) |
| Visualizza (Skats) | Reizinātāji pa diapazoniem un režīmiem (Ctrl+M); Darbības stundas un pārtraukumi (Ctrl+O); Tempa gaita (Ctrl+R); Tīkla darbvietas un ziņojumi (Alt+J); Rakstīt ziņojumu darbvietām (Alt+G); Rezultāts (Alt+S); Rādīt/slēpt band map (Ctrl+A); Panadapters (SDRplay / IC-7610); Žurnāls augšā un spektrs apakšā; Atvērt VHF moduli; Trokšņu slāpēšana SSB (Ctrl+Shift+N); Raiduztvērēja filtrs šaurs / plats (Ctrl+Shift+F); Karte VHF sacensībās jā/nē; Žurnāla rindas (visas, pēdējās 5, 10, 15, 20); Paneļu izkārtojums; Fonti un izmērs; **Tema** (Tēma: sešas NBMODES tēmas un Arancione, Verde un Rosso); Diapazonu atvēršanās (pēc spotiem); Kur mani dzird (RBN) |
| Impostazioni (Iestatījumi) | Stacija; Šo sacensību dati un kategorija; Operatori, katrs ar savu izsaukuma signālu; Iestatījumu vednis pirmajā palaišanā jā/nē; Jaunās opcijas pēc atjaunināšanas jā/nē; Šīs darbvietas diapazoni; Slēpt diapazonus, ko šī darbvieta neizmanto, jā/nē; Automātiski VHF modulis VHF sacensībās jā/nē; Raiduztvērējs, manipulators un audio; Antenu rotatori; Tīkls; Makro un balss ziņojumi (ar pogu mapei `voce`); **Banche dati** (Datubāzes: lejupielādēt cty.dat un MASTER.SCP, atvērt mapi `dati`, IOTA saraksts: lejupielādes lapa un mape, pārlādēt datubāzes) |
| Aiuto (Palīdzība) | Lietotāja rokasgrāmata (Shift+F1; meklēšana tekstā Ctrl+F, nākamais rezultāts F3), Rokasgrāmata PDF, Īsinājumtaustiņi (Alt+H); Iestatījumu vednis; Šīs versijas jaunās opcijas; Šīs darbvietas diapazoni; Mainītie nolikumi, Pārbaudīt nolikumus tagad; Programmas atjauninājumi (Pārbaudīt tagad, Instalēt tagad, Atgriezties pie iepriekšējās versijas, automātiska pārbaude, instalēšana aizverot, testa versijas); diagnostikas fails; Par programmu un pateicības; Detalizēts žurnāls |

## 16. Īsinājumtaustiņi

| Taustiņš | Ko dara |
|---|---|
| Enter | ESM vai ierakstīšana CT stilā (5. nodaļa); pēc klikšķa uz žurnāla atgriežas izsaukuma signāla laukā |
| Ctrl+Enter | ieraksta, pat ja lauks neiztur pārbaudi; ar nepilnīgu kontrolnumuru jautā (5. nodaļa) |
| Atstarpe, Tab | nākamais lauks, ieskaitot raportus; ar brīvo ievadi izsaukuma signāla laukā atstarpe atdala daļas |
| Shift+Tab | iepriekšējais lauks |
| Alt+V / Alt+Shift+V | pāriet uz saņemto / nosūtīto raportu, ar jau atlasītu otro ciparu |
| Ins | viņa izsaukuma signāls + kontrolnumurs (telefonijā F5 + F2); ja lauks ir tukšs, atkārto pēdējā QSO kontrolnumuru |
| + (arī ciparu tastatūras) | CT stils: F3 (TU) un ierakstīt |
| F1–F12 | CW/RTTY makro vai balss ziņojumi |
| Esc | aptur raidīšanu (arī TUNE un balss ziņojumu rindu), neatkarīgi no fokusa |
| Ctrl+F1 / Ctrl+F2 | nākamais / iepriekšējais režīms no sacensību režīmiem (kā QARTest) |
| Alt+F1 / Alt+F2 | nākamais / iepriekšējais diapazons no sacensību un šīs darbvietas diapazoniem |
| Alt+F9 / Alt+F10 | CW ātrums −2 / +2 WPM |
| Ctrl+T | tune (tikai CW) |
| Ctrl+Home / Ctrl+End | pirmais / pēdējais žurnāla QSO |
| Alt+E | iziet no programmas; sacensību laikā, raidīšanas laikā vai ar pusrakstītu QSO vispirms jautā (**Chiudi** (Aizvērt) C, **Resta** (Palikt) R) |
| Ctrl+A | parāda vai paslēpj bandmap / klasteri |
| Ctrl+O | darbības stundas un pārtraukumi (5. nodaļa) |
| Ctrl+B / Ctrl+Shift+B | pagriež diapazona rotatorus pret staciju / aptur visus rotatorus |
| Ctrl+Shift+F | raiduztvērēja filtrs šaurs / plats CW, RTTY un SSB režīmā (10. nodaļa) |
| Ctrl+Shift+N | trokšņu slāpēšana SSB (RNNoise) ieslēgta / izslēgta; dzirdama tikai datoram pievienotajās austiņās (9. nodaļa) |
| Alt+F3 | spots klasterim par laukā esošo izsaukuma signālu; ja lauks ir tukšs, par pēdējo QSO ar tā frekvenci, ja kopš tā nav pagājušas 10 minūtes |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: savs izsaukuma signāls pašreizējā frekvencē (prasa apstiprinājumu, kur programma zina, ka tas ir aizliegts; pārējās sacensībās pārbaudiet paši) |
| Alt+T | komanda klasterim |
| Alt+N | piezīme notiekošajam QSO (paliek žurnālā) |
| Ctrl+Shift+S | rediģē izvēlēto vai pēdējo QSO (nosūtītais kārtas numurs) |
| Alt+R / Alt+S / Alt+Z / Alt+M | parāda paneli Punti (Punkti) (rate, kopsavilkums, zonas, reizinātāji) |
| Ctrl+R | logs «Andamento del rate» (Tempa gaita: QSO stundā, labākās 60/10 minūtes, prognoze, mērķis) |
| Ctrl+M | reizinātāju logs pa diapazoniem un režīmiem |
| Alt+W | notīra ievades rindu |
| Alt+U | RUN / S&P |
| Ctrl+Q | atgriež CQ frekvenci un režīmu, RUN režīmā |
| Alt+A | RUN režīmā ieliek gaidīšanā ierakstīto izsaukuma signālu un atbrīvo lauku; no 50 MHz un augstāk, ja stacijai jau esat atbildējis, ieliek to pie nepabeigtajiem QSO |
| Alt+D | IAC grupā, kad atvērts **Copia dal log precedente** (Kopēt no iepriekšējā žurnāla): pirmā vēlreiz strādājamā stacija nonāk laukos (12. nodaļa) |
| Alt+O / Alt+P / Alt+X | kad ekrānā ir VHF moduļa paziņojums, pirmajai rindai: Iet, Atbildēt, Pārcelt, Mēģināt vēlreiz vai Rakstīt tērzētavā / atlikt 5 minūtes (tikai sked) / aizvērt |
| Alt+Y / Alt+Shift+Y | vēlreiz noklausīties pēdējās 30 uztvertās sekundes / saglabāt tās failā (9. nodaļa) |
| Alt+J, Alt+I | vairāki operatori: tīkla darbvietas un ziņojumi, atver un aizver (12. nodaļa) |
| Alt+G | vairāki operatori: raksta ziņojumu visām darbvietām vai tikai vienai |
| Ctrl+Shift+Z | atsauc pēdējo žurnāla izmaiņu |
| Ctrl+Z | QTC sesija (WAE sacensības): uztveršana, tad raidīšana, tad aizvērta |
| Alt+Q | WAE QTC logs: uztveršana vai sērijas sūtīšana no ārpus Eiropas |
| Shift+Alt+Q | pieprasa «QTC?» CW vai RTTY režīmā |
| Ctrl+K, Alt+K | CW režīmā CW tastatūra; RTTY režīmā brīvā teksta panelis |
| Ctrl+↑ / Ctrl+↓ | iepriekšējais / nākamais neatkārtotais, drošais un filtru nepaslēptais spots (pārslēdz uz S&P; ne raidīšanas laikā) |
| PgUp / PgDn | CW ātrums ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotators uz staciju |
| Alt+Shift+L | rotators, garais ceļš |
| Del (žurnālā) | dzēš atlasīto QSO pēc apstiprinājuma |
| Alt+H | īsinājumtaustiņu logs (arī **Aiuto › Tasti rapidi**, Palīdzība › Īsinājumtaustiņi) |

**Comandi nel campo nominativo** (Komandas izsaukuma signāla laukā) (kā QARTest: tās ieraksta un apstiprina ar Enter):

| Komanda | Darbība |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | maina režīmu |
| BM | parāda vai paslēpj bandmap (= Ctrl+A) |
| RPT / NORPT | automātisks CQ ieslēgts / izslēgts: ar ieslēgtu RPT, RUN režīmā F1 (vai Enter ar tukšu lauku) palaiž CQ, kas pats atkārtojas pēc 3 s pauzes no ziņojuma beigām; tas apstājas, tiklīdz ieraksta izsaukuma signālu, ja maināt frekvenci, ar Esc, ar citu makro, pārejot uz S&P, ja ziņojums netiek raidīts, vai ar NORPT |
| RPTn | kā RPT ar n sekunžu pauzi (piem., RPT5), kas paliek kā iestatījums |
| CWABBREV vai CWA | saīsināti cipari CW kārtas numurā, katra komanda pāriet uz nākamo soli: nekādi → 0 = T → 0 = T un 9 = N |
| NOCWABBREV vai NOCWA | CW kārtas numurs ar cipariem (599 paliek 5NN) |
| LEADINGZERO vai LZ / NOLEADINGZERO vai NOLZ | CW kārtas numurs ar vai bez sākuma nullēm (001 / 1) |
| IMPORTCAB | importē Cabrillo, ADIF vai EDI žurnālu |
| RUN / MULT | šis dators ir RUN (TX1) vai MULT (TX2); ar vienu datoru attiecas uz turpmākajiem QSO, ja kategorijā ir divi signāli |
| OPON | maina pašreizējo operatoru (tas nonāk QSO, arī WSJT-X QSO); atverot citu žurnālu, atkal ir stacijas operators. IAC sacensībās izvēlas grupas operatoru, kas nāk ar savu izsaukuma signālu |
| CLEARLOG | izdzēš visus žurnāla QSO un QTC pēc tam, kad apstiprinājumam ierakstīts CANCELLA. Vispirms blakus žurnālam izveido tā kopiju (paliek pēdējās 5): ja kopija neizdodas, neko nedzēš. Vairāku operatoru režīmā tikai no galvenās darbvietas |
| SAVELOGX | žurnāla kopija diska X saknē (tikai Windows), piem., SAVELOGE; ja neizdodas, to paziņo |
| skaitlis | QSY: frekvence kHz (vai tikai kHz pašreizējā diapazonā) |

| Pele | Kur | Ko dara |
|---|---|---|
| klikšķis / labais klikšķis | režīma poga | nākamais režīms (HF diapazonos arī RTTY) / visi režīmi |
| labais klikšķis | F poga | atver šī taustiņa makro izmantotajā komplektā (RUN vai S&P) |
| klikšķis | diapazons joslā | QSY uz šo diapazonu |
| klikšķis / Ctrl+klikšķis | pastiprinātāja statuss | OPER/STBY / trauksmju atiestatīšana |
| labais klikšķis | pastiprinātāja statuss (SPE Expert) | Expert panelis |
| dubultklikšķis | žurnāla rinda | labo QSO |
| klikšķis / labais klikšķis | stacija starp QSO «Da finire» (Nepabeigtie) | atjauno frekvenci, režīmu un laukus / pagriež antenu vai noņem staciju |
| klikšķis / labais klikšķis | «↺ 30 s» apakšējā joslā | vēlreiz atskaņo pēdējās 30 sekundes / saglabā tās failā |
| klikšķis | izsaukuma signāls Check partial | izsaukuma signāla laukā |
| klikšķis | spots | QSY, spota režīms, izsaukuma signāls, S&P; otrs klikšķis uz spota «UP 2» ieslēdz split |
| klikšķis | atzīme «CQ» band map | atgriežas pie CQ, tāpat kā Ctrl+Q |
| klikšķis / Shift+klikšķis / labais klikšķis | Testo ricevuto (Uztvertais teksts) | izsaukuma signāls / kontrolnumurs / burti ↔ cipari |
| Ctrl+klikšķis | izsaukuma signāls panelī Testo ricevuto (Uztvertais teksts; CW un RTTY) | gaidīšanā (5. nodaļa) |
| labais klikšķis | uztvertais teksts CW režīmā vai nost no vārdiem RTTY režīmā | izvēlne «Notīrīt tekstu» |
| labais klikšķis | band map | noņem spotu zem peles, diapazona spotus vai visus; «… è di…» (… pieder…) |
| labais klikšķis | žurnāla rinda | labo QSO |
| Ctrl+labais klikšķis | žurnāla rinda | šī QSO izvēlne: labot, neskaitīt, dzēst, «… è di…» (… pieder…), noklausīties; un redzamo rindu skaits |
| labais klikšķis | žurnāla tukšā daļa | redzamo rindu skaits; atlasītajam QSO: labot, neskaitīt, dzēst, «… è di…» (… pieder…), noklausīties |
| klikšķis uz − un +, ritenītis | CW ātrums blakus TUNE | ±1 WPM |
| klikšķis, ritenītis | ūdenskritumi | 7. un 8. nodaļa |

## 17. Nolikumi: ikmēneša pārbaude un iekļautās sacensības

### Iekļautās sacensības

Apraksti ir 435 JSON faili mapē `data/contests/`; pilns saraksts ar Cabrillo kodu, režīmiem un noteikumu statusu ir `docs/CONTEST.md`. Katrs apraksts ir balstīts uz oficiālo nolikumu; tie, kas atzīmēti «da verificare» (jāpārbauda; apmēram piecdesmit), pirms sacensībām jāsalīdzina ar nolikumu. Atļauto vērtību saraksti (provinces, štati, sekcijas, apgabali…) ir mapē `data/lists/`; tajā pašā mapē var pievienot N1MM `.sec` un QARTest `.mlt` failus.

### Ikmēneša pārbaude

Reizi mēnesī, divas minūtes pēc palaišanas un netraucējot, programma lejupielādē oficiālās nolikumu lapas (301 sacensībām ir adrese) un salīdzina tās ar iepriekšējo reizi. Pirmā pārbaude tikai fiksē sākotnējo stāvokli.

- **Aiuto › Controlla adesso i regolamenti** (Palīdzība › Pārbaudīt nolikumus tagad): pārbaude uzreiz (dažas minūtes).
- **Aiuto › Regolamenti cambiati…** (Palīdzība › Mainītie nolikumi…): pēdējās pārbaudes datums un sacensības, kuru lapa ir mainījusies; klikšķis uz rindas atver oficiālo lapu. Vēlreiz pārbaudiet nolikumu un, ja vajadzīgs, punktus un reizinātājus.

Ja ir mainīti nolikumi, par to ziņo ziņojums apakšējā joslā.

## 18. Problēmas un diagnostikas faili

### Kļūdas

Neparedzēta kļūda programmu neaizver: raidīšana apstājas, parādās paziņojums **Errore imprevisto** (Neparedzēta kļūda) ar iemeslu, un darbs turpinās.

Kļūdas tiek rakstītas failā `errori.log` profila mapē `diagnosi` (**Aiuto › Apri cartella della diagnosi**, Palīdzība › Atvērt diagnostikas mapi). Pārsniedzot 2 MB, fails kļūst par `errori.log.1`, un tiek atvērts jauns.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Palīdzība › Izveidot diagnostikas failu, ko nosūtīt izstrādātājam…) jūsu izvēlētajā vietā saglabā zip arhīvu ar:

- `sistema.txt`: versija, sistēma, procesori, AVX2, audio, DeepRTTY, DeepCW, sacensības, QSO, datubāzes, raiduztvērējs;
- `errori.log` (un `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: iestatījumi bez parolēm, atslēgām, e-pasta adresēm, lietotājiem un adresēm.

Nekas netiek nosūtīts automātiski: zip arhīvu, ja vēlaties, nosūtāt jūs.

### Detalizēts žurnāls

**Aiuto › Registro dettagliato › Acceso** (Palīdzība › Detalizēts žurnāls › Ieslēgts) raksta failā `dettaglio.log` (mape `diagnosi`), ko dara programma, ar laikiem un kļūdām. Sākumā tas ir izslēgts: ieslēdziet, atkārtojiet problēmu un izveidojiet diagnostikas failu. Tajā pašā izvēlnē izvēlaties tēmas (radio, audio, tīkls, panadapteris, sacensības) un dzēšat žurnālu.

Tēma **Visi spoti un band map** pieraksta katru klastera rindu, atmestos spotus ar iemeslu, pārvietotās stacijas, SSB? atzīmes un klikšķus. Rindu ir daudz: ja tās nevajag, izslēdziet.

Laiki ir UTC, un vienādas tuvu esošas rindas tiek skaitītas. Paliek ne vairāk kā 4 faili pa 5 MB. Paroles, atslēgas un e-pasta adreses tiek izņemtas, un lokators tiek saīsināts līdz 6 zīmēm; izsaukuma signāli un noraidītie ziņojumi paliek.

Ja programma neatveras, palaidiet to ar `--verboso`: tā reģistrē visu no pirmā brīža, tikai tajā reizē. VHF modulis raksta failā `dettaglio-vhf.log`.

### Biežākās problēmas

| Problēma | Ko darīt |
|---|---|
| «il PTT non è pronto» (PTT nav gatavs) | nav PTT porta vai raiduztvērējs neatbild: pārbaudiet kabeli un **PTT** sadaļā Impostazioni › Radio (Iestatījumi › Raiduztvērējs). Nākamajā ziņojumā programma mēģina vēlreiz |
| «Hamlib non trovata» (Hamlib nav atrasta) | Windows: Hamlib ir pakotnē; Linux: instalējiet `libhamlib4`; macOS: Hamlib no Homebrew; vai ierakstiet **Cartella di Hamlib** (Hamlib mape) |
| «La porta del CAT è aperta da Hamlib» (CAT portu ir atvērusi Hamlib) | ieslēdziet **Porta condivisa (ponte interno)** (Koplietots ports, iekšējais tilts), lai izmantotu DTR/RTS tajā pašā portā |
| «CAT perso» (CAT zudis), frekvence sarkanā krāsā | raiduztvērējs neatbild: pārbaudiet kabeli, barošanu un portu. Žurnāls turpinās; apstipriniet diapazonu pie pirmā QSO (10. nodaļa) |
| «PTT non rilasciato: controlla la radio» (PTT nav atlaists: pārbaudiet raiduztvērēju) | apskatiet, vai raiduztvērējs vēl raida, un, ja vajag, izslēdziet to; Esc mēģina vēlreiz. Bieži vainīgi ir radiofrekvences traucējumi USB kabelī (10. nodaļa) |
| Linux sistēmā neatveras seriālais ports | pievienojiet lietotāju grupai `dialout` |
| RTTY FSK režīmā neraida | pārbaudiet FSK portu un līniju vai izvēlieties AFSK |
| «WSJT-X non collegato» (WSJT-X nav pieslēgts) | portu 2237 izmanto cita programma: lietojiet multicast adresi 224.0.0.1 |
| CW dekoders nav pieejams | audio ieeja var būt aizņemta: programma mēģina 5 reizes; pārbaudiet audio **Ingresso** (Ieeja) |
| melns logs, mirgošana, sastingšana | **Disegno software** (Programmatiska zīmēšana) logā Radio, keyer e audio; vai palaidiet ar `--render=software` (vai `--render=wgl` OpenGL) |
| dators ir lēns ar dekoderu C | vieglais režīms ieslēdzas automātiski datoros bez AVX2 ar 1–2 procesoriem; mainīgais `YA_DEEPRTTY=low` to ieslēdz piespiedu kārtā, `full` – izslēdz |
| «Nessuna banca dati» (Nav datubāzes) | iekopējiet Master.dta, MASTER.SCP vai call history mapē `dati` vai lejupielādējiet MASTER.SCP no izvēlnes |
| «Cluster non collegato» (Klasteris nav pieslēgts) | izvēlieties mezglu un ieslēdziet **Connetti all'avvio** (Pieslēgties palaišanas laikā); logā Stazione vajadzīgs izsaukuma signāls |

### Izmēģinājumi bez raiduztvērēja

Vides mainīgie `YA_RTTY_WAV` un `YA_CW_WAV` ar WAV faila ceļu aizstāj raiduztvērēja audio reāllaikā un atkārtoti: tie noder RTTY un CW dekoderu izmēģināšanai bez raiduztvērēja.

## 19. Licence un pateicības

YA-CONTEST ir brīva programmatūra: GNU General Public License v3.0 vai jaunāka (fails `LICENSE`). Bez jebkādas garantijas. Autors: IC8TEM.

| Daļa | Pateicības |
|---|---|
| RTTY dzinējs | OK2ZAW IonoTTY (GPL-3) |
| Dekoders C | e04 DeepRTTY, darbināts kā IonoSpotter |
| CW dekoders un ūdenskritums | IZ0JNY CWKey (GPL-3), kopā izstrādājis IC8TEM; palete no IC8TEM IP-TRX-CTRL |
| DeepCW | e04 tīkls (deepcw-engine, MIT), uz C# pārnesis IZ0JNY, ar ONNX Runtime (MIT, Microsoft) |
| CAT un rotatori | Hamlib (LGPL-2.1) |
| Rotatori un CALL3 | idejas un draiveri no IC8TEM YA-ROT |
| Icom tīklā | pārnests no wfview (GPL-3), kas savukārt balstīts uz kappanhang (HA2NON, ES1AKOS, W6EL) |
| Kenwood un Yaesu spektroskops | Kenwood komandu rokasgrāmatas; formāti (tikai dati) no wfview un N0RC n1mm-scope-bridge (GPL-3), MM5AGM Yaesu_ACC_Spectrum (GPL-3), open890 un G4IVV ts890-n1mm-spectrum (MIT) |
| Attālā stacija IP-TRX-CTRL | protokols, šifrēšana, sapārošana, kodeks un Icom spektroskops pārņemti no IC8TEM IP-TRX-CTRL (AGPL-3.0, autors atkārtoti izmantojis YA-CONTEST saskaņā ar GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), balstīts uz Xiph.Org un citu libopus |
| Italab | no IC8TEM PC Controller 1K |
| Pateicības | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Audio | miniaudio |
| Trokšņu slāpēšana SSB | RNNoise 0.1.1, autori Jean-Marc Valin, Xiph.Org un Mozilla (BSD-3-Clause, fails `RNNOISE-BSD.txt`) |
| Valstis | AD1C cty.dat (country-files.com) |
| CQ un ITU zonas | HB9HIL/hamradio-zones-geojson (MIT) |
| Statistikas karte | Natural Earth krasta līnijas un robežas (sabiedriskais īpašums); kartes stils un call area no IC8TEM YA-PROP (GPL-3), apgabali iegūti no Tim Makins EI8IC vietnes |
| Sūtīšana uz QLog | datubāzes un UDP ziņojumu formāts iegūts no OK1MLG QLog koda (GPL-3) |
| Saskarne | Avalonia (MIT); fonti Inter un Roboto Mono (SIL Open Font License) |
| RTTY idejas | MMTTY (AFC, ATC, ūdenskritums), G3YYD 2Tone (raised cosine, viena toņa mute, Repeat Match) |
| Balss ziņojumi | kā WavPTT |
| VHF modulis | ON4KST tērzēšana un aircraft scatter no NBMODES-IC8TEM (GPL-3, IC8TEM); ON4KST protokola formāts no DO5AMF KST4Contest (GPL-3); DL2ALF AirScout UDP formāts; diapazoni no vārda tērzētavā, ideja un piemēri no DL2ALF un DL8AAU wtKST (GPL-3); reljefs Copernicus DEM (DLR, Airbus, ES/ESA) |
| Iedvesma | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Sacensību noteikumi | no organizatoru oficiālajiem nolikumiem |

**Aiuto › Informazioni e crediti** (Palīdzība › Informācija un pateicības) programmā rāda versiju un pateicības.

## 20. VHF modulis: ON4KST tērzēšana un aircraft scatter

VHF modulis ir otra programma, **YA-CONTEST-VHF**, paredzēta otram ekrānam VHF/UHF sacensību laikā. To instalē kopā ar YA-CONTEST (izvēlnē Start: «YA-CONTEST VHF»), bet tā startē tikai tad, ja YA-CONTEST jau darbojas: citādi parādās brīdinājums un tā aizveras. Vienlaikus var būt atvērts tikai viens modulis: ja to atver vēlreiz, brīdinājums pasaka, ka viens jau ir. Tā galvenā programma paliek viegla. VHF sacensībās, kurās tiek izmantots kāds no šīs darbvietas diapazoniem, modulis atveras pats, nepārņemot tastatūru, un aizveras kopā ar programmu. Sacensībās, kurās ir arī ĪV diapazoni, tas atveras tikai tad, kad raiduztvērējs pāriet uz kādu no šiem diapazoniem no 50 MHz un augstāk. Ja to aizverat jūs, tas neatgriežas, līdz nomaināt sacensības. To atver arī ar **Visualizza › Apri il modulo VHF** (Skats › Atvērt VHF moduli); izslēdz ar **Impostazioni › Modulo VHF da solo nei contest VHF** (Iestatījumi › Automātiski VHF modulis VHF sacensībās).

> ℹ Piezīme: Savienojums starp abām programmām ir lokāls (127.0.0.1, ports 12071). To ieslēdz **Impostazioni › Rete… › Collegamento modulo VHF** (Iestatījumi › Tīkls… › VHF moduļa savienojums) (pēc noklusējuma ieslēgts).

### Ko tas ņem no YA-CONTEST

- jūsu izsaukuma signālu un lokatoru, sacensības un to diapazonus;
- žurnālu: ar ko jau esat nodibinājis sakarus un kuros diapazonos;
- raiduztvērēja diapazonu;
- izsaukuma signālu, ko rakstāt laukā: ja tas ir tērzēšanā, tas kļūst par izvēlēto staciju.

No moduļa varat nosūtīt izvēlēto izsaukuma signālu uz YA-CONTEST (**Metti nel campo** (Ielikt laukā) vai dubultklikšķis uz lietotāja) un pagriezt rotatoru pret to (**Gira il rotore** (Pagriezt rotatoru)); no sked arī frekvenci un režīmu (sk. **Sked** tālāk). Lokators tiek ielikts kā piedāvāts un ir jāapstiprina. Ja laukos ir pilnīgs, bet neierakstīts QSO, pirmā komanda brīdina, un otrā tiek izpildīta; raidīšanas laikā komanda netiek izpildīta.

### VHF moduļa vednis

**Procedura guidata** (Vednis) blakus **Impostazioni…** (Iestatījumi…) iestata moduli pa vienai lapai: savienojums, tērzētava, paziņojumi, lidmašīnas, antena, klausīšanās aplis, reljefs un tropo, panadapters, izvēles funkcijas. Tas rāda tikai lapas, kas noder sacensību diapazoniem un pieslēgtajām iekārtām; **Mostra tutto** (Rādīt visu) parāda visas.

- **Avanti** (Tālāk) apstiprina un saglabā lapu; **Salta** (Izlaist) atstāj to, kāda tā bija.
- **Finisci dopo** (Pabeigt vēlāk; vai Esc) iziet un patur visu, ko esat apstiprinājis; **Annulla** (Atcelt) atjauno visu, kā bija.
- **Prova la chat** (Pārbaudīt tērzētavu) un **Prova le fonti** (Pārbaudīt avotus) sākas tikai ar klikšķi.
- Pirmajā reizē to piedāvā rinda augšā, nekad sacensību laikā: **Comincia** (Sākt) to atver, **Togli questa riga** (Noņemt šo rindu) noņem rindu pavisam.

### ON4KST tērzēšana

Vajadzīgs konts on4kst.org (izsaukuma signāls un parole). Ierakstiet tos moduļa **Procedura guidata** (Vednis) vai **Impostazioni…** (Iestatījumi…); parole tiek pārsūtīta atklātā tekstā, tāpēc izmantojiet tādu, kas ir tikai tērzēšanai. Istaba tiek izvēlēta automātiski pēc diapazona (50/70 MHz, 144/432 MHz, mikroviļņi…) vai manuāli, un tā vienmēr ir norādīta statusa joslā. Ja maināt diapazonu un vajag citu istabu, parādās **Passa a …** (Pāriet uz …): tā mainās tikai tad, ja to nospiežat.

- Kreisajā pusē ziņojumi: oranžā jums adresētie, dzeltenā izvēlētās stacijas, pelēkā jūsējie.
- Labajā pusē lietotāji ar lokatoru, IARU attālumu km, azimutu, nākamo aircraft scatter logu (✈) un jau strādātajiem diapazoniem. **Zaļā** tie, ar kuriem pašreizējā diapazonā vēl jānodibina sakari, **pelēkā** tie, ar kuriem jau ir; slīprakstā prombūtnē esošie. **Nascondi già collegati** (Paslēpt jau strādātos) izņem tos no saraksta. Daudzi diapazonus raksta vārdā («Ronny 2m-9cm», «23/13/6/3», «SWL»): modulis tos rāda aiz «+», un **gaiši zilā krāsā** tos, kas norāda tikai citus diapazonus. Virs saraksta izvēlaties secību (izsaukums, azimuts, attālums), lielāko attālumu km, **Nascondi assenti** (Slēpt prombūtnē esošos) un **Solo questa banda** (Tikai šis diapazons); kas diapazonus nenorāda, vienmēr paliek sarakstā.
- **Enter** nosūta ziņojumu; ar ieslēgtu **Diretto a …** (Tieši stacijai …) tas kļūst par «/cq IZSAUKUMS …» tikai blakus norādītajai stacijai. Šo izsaukuma signālu maināt jūs, izvēloties staciju; kamēr rakstāt, tas pats nemainās, pat ja programmā YA-CONTEST laukā ieliekat citu izsaukuma signālu.
- **Gatavo ziņojumu pogas** (Sked tagad, Saucu jūs, Uzgaidiet, Paldies…) ieraksta tekstu rindā: to pārlasāt un nosūtāt jūs. Tās maina **Impostazioni…** (Iestatījumi…), pa vienai rindā, «uzraksts | teksts», ne vairāk kā 12; tekstā der `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` un `{TIME+10}`. Tukšs saraksts = bez pogām.
- Sacensībās, ja ziņojumā ir QSO dati (raports ar numuru vai lokatoru), brīdinājums to pasaka, jo daudzi nolikumi aizliedz tos nodot tērzētavā; lai to nosūtītu, vajag otru Enter.
- Ja lasāt vecos ziņojumus, saraksts nepārvietojas: **↓ N nuovi** (↓ jauni: N) aizved uz beigām.
- Kad kāds jums raksta vai tērzētava pārtrūkst, arī YA-CONTEST parādās dzeltena josla: **Rispondi** (Atbildēt; Alt+O) sagatavo atbildi. Ja laukā jau ir ziņojums citai stacijai, tas tur paliek, un modulis to pasaka: nosūtiet vai izdzēsiet to, pēc tam atbildiet.

> ⚠ Uzmanību: Modulis nekad pats neraksta tērzēšanā: katru ziņojumu sūtāt jūs.

### Sked

Zem lietotājiem ir panelis **Sked**. Modulis lasa ziņojumus starp jums un citu staciju (tiešus vai publiskus ar jūsu izsaukuma signālu) un atpazīst sked piedāvājumus ar frekvenci un laiku, piemēram, «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Tas saprot sked vārdus (piedāvājumi, apstiprinājumi, «paldies par QSO», atteikumi, «pēc 5 minūtēm», «tagad») angļu, itāļu, vācu (arī Šveices, Austrijas un Luksemburgas), franču (arī Beļģijas), nīderlandiešu/flāmu, dāņu, zviedru, norvēģu, islandiešu, somu, igauņu, latviešu, lietuviešu, poļu, čehu, slovāku, slovēņu, horvātu, serbu, bosniešu, melnkalniešu, maķedoniešu, bulgāru, krievu, ukraiņu, baltkrievu, rumāņu, ungāru, albāņu, grieķu, turku, spāņu, katalāņu, galisiešu, basku, portugāļu, maltiešu, īru, velsiešu, gruzīnu un armēņu valodā (arī rakstītus latīņu burtiem un bez diakritiskajām zīmēm). Katram sked: UTC laiks, izsaukuma signāls, lokators (no ziņojuma vai lietotāju saraksta), frekvence, diapazons, režīms un statuss.

| Statuss | Kad |
|---|---|
| proposto (piedāvāts) | viena no abām stacijām piedāvājusi frekvenci un laiku |
| confermato (apstiprināts) | pienācis «ok», «cfm», «rr», «va bene»… (arī tajā pašā ziņojumā, kur piedāvājums) |
| fatto (notika) | QSO ar šo staciju šajā diapazonā ir YA-CONTEST žurnālā vai tērzēšanā pienācis «tnx qso» |
| scaduto (beidzies) | kopš norunātā laika pagājušas 15 minūtes bez QSO |
| annullato (atcelts) | viena no abām stacijām tērzētavā atteikusies |

- Trīs minūtes iepriekš (maina **Impostazioni…** (Iestatījumi…)) un norunātajā laikā šeit un YA-CONTEST parādās dzeltena josla, kas paliek, līdz atbildat: **Vai** (Iet; Alt+O), **Aspetta** (Atlikt) par 2, 5 (Alt+P) vai 10 minūtēm vai ✕ (Alt+X). Sked rinda kļūst **oranža**, bet norunātajā laikā uz divām minūtēm **violeta**. Ar **Suono** (Skaņa) dzirdama arī sistēmas brīdinājuma skaņa.
- Brīdina par apstiprinātajiem sked un citu piedāvājumiem, nevis par jūsu neatbildētajiem uzaicinājumiem: tie paliek dzelteni un tiek noņemti 5 minūtes pēc norunātā laika.
- Paziņojums parādās arī tad, ja starp diviem sked ir mazāk nekā 5 minūtes vai ja pēc 5 minūtēm QSO nav: **Sposta …** (Pārcelt …) un **Riprova…** (Mēģināt vēlreiz…) sagatavo ziņojumu, nosūtāt jūs.
- **Vai** (Iet) (vai dubultklikšķis uz rindas, vai Enter): YA-CONTEST pāriet uz sked frekvenci (patieso: par transverteri parūpējas programma), iestata režīmu, ieliek izsaukuma signālu un lokatoru laukā un, ja ieslēgts **Gira il rotore** (Pagriezt rotatoru) un rotators ir konfigurēts, pagriež antenu pret staciju. **Shift+klikšķis** uz Vai (vai izvēlnes punkts ar labo pogu) pagriež pa garo ceļu. Raidīšanas laikā **Vai** neko nedara, un paziņojums paliek.
- **Nuovo…** (Jauns…), **Modifica…** (Labot…) un **Elimina** (Dzēst) (vai taustiņš Del) paredzēti sked, kas norunāti balsī, pa tālruni vai citā tērzēšanā. Ar labo pogu varat arī mainīt statusu.
- Sked tiek saglabāti katrai sesijai, profila mapē `sked`: atverot to pašu žurnālu atkal, saraksts atgriežas.

> ℹ Piezīme: Atpazīšana ir piesardzīga: ziņojums bez frekvences sacensību diapazonos vai bez laika vai sked vārda (sked, QRV, pse, try, ok…) neko nerada. Ja kāds sked trūkst, pievienojiet to ar **Nuovo…** (Jauns…).

### Aircraft scatter

Kad stacija izvēlēta, modulis meklē lidmašīnas, kas nākamo 15 minūšu laikā šķērso abu radiohorizontu netālu no trases (25 km koridors). Katrai rāda sākumu, ilgumu, reisu, lidojuma līmeni, attālumu no trases un pacēluma leņķi, kā redzams no jums un no DX. Violetā pašlaik atvērtie logi, sarkanā tie, kas atveras 3 minūšu laikā. **Testo AS in chat** (AS teksts tērzēšanā) sagatavo ziņojumu ar stiprākā atstarojuma laiku 2 līdz 15 minūšu robežās, ko pārlasīt un nosūtīt; rinda **Da proporre** (Ieteikums) pasaka, kura lidmašīna un cikos.

**Atstarojuma paziņojums.** Minūti pirms stiprākā atstarojuma uz izvēlēto staciju parādās paziņojums bez skaņas: **Scrivi in chat…** (Rakstīt tērzētavā…; Alt+O) sagatavo ziņojumu. Antena un raiduztvērējs nekustas. To izslēdz **Impostazioni…** (Iestatījumi…), sadaļā **Avvisi** (Brīdinājumi).

**Zona forte** pasaka, cik sekundes lidmašīna lido ļoti tuvu līnijai starp abām stacijām, kur atstarojums ir daudz stiprāks: 650 km ceļa vidū tie ir apmēram 5 km uz katru pusi 144 MHz un 1,7 km 432 MHz. **Riflessi laterali (beta)**, ko ieslēdz iestatījumos, palīdz, kad kalns aizver tiešo līniju: tas uzskaita lidmašīnas ārpus līnijas, ko redz abas stacijas. Abiem jāvērš antenas pret lidmašīnu, nevis pret otru staciju; klikšķis uz rindas pagriež tavu antenu. Zudumam ir divi vērtējumi, optimistisks un piesardzīgs, jo mērījumu vēl trūkst. Kalnus ņem vērā tikai ar Copernicus reljefu; ja AirScout ir aktīvs, saraksts neparādās.

**Rain scatter un FM.** Mikroviļņos, kad signāls atstarojas no lietus, balss SSB režīmā bieži pienāk izplūdusi: FM to parasti saprot labāk. IARU 1. reģiona nolikums pieļauj CW, SSB un FM; citās sacensībās FM ir atļauta tikai dažos diapazonos, un programma brīdina tikai tur, kur tā nav atļauta (Contest Romagna tā der no 10 GHz un augstāk). Atstarota signāla raportu var noslēgt ar «s», piemēram, 59s; ar «a», ja tas pienāk caur auroru.

Lidmašīnu avoti, mēģināti šādā secībā:

| Avots | Kas vajadzīgs |
|---|---|
| VRS serveris (Virtual Radar Server) | adrese, lietotājs un parole; **Importa il file .feed di AirScout** (Importēt AirScout .feed failu) nolasa tos no faila, ko jau izmantojat ar AirScout |
| airplanes.live | API atslēga (plāni šodien ir maksas) |
| adsb.fi | nekas: atvērti dati, tikai personiskai lietošanai |
| OpenSky | jūsu konta client_id un client_secret; pieprasījumi patērē dienas kredītus |

Akreditācijas dati paliek jūsu profila failā `modulo-vhf.json`, šajā datorā: tie nenonāk ne žurnālos, ne diagnostikas failos.

### AirScout

Ja izmantojat DL2ALF AirScout, ieslēdziet tā serveri AirScout opcijās (UDP, ports 9872): modulis prasa tam trasi līdz izvēlētajai stacijai un rāda tuvākās lidmašīnas ar to «potenciālu» (100 = noderīga tagad, 50 = var kļūt). **Mostra in AirScout** (Rādīt AirScout) atver trasi tā kartē. Ja AirScout neatbild 30 sekundes, modulis izmanto iekšējo aprēķinu.

### Reljefs (Copernicus)

Bez AirScout modulis var arī pārbaudīt tiešo redzamību pār reljefu, jūsu un DX līdz lidmašīnai, ar digitālo modeli Copernicus (GLO-90, ap 90 m; GLO-30 pēc pieprasījuma). Flīzes tiek lejupielādētas tikai tad, ja ieslēdzat **Scarica il terreno Copernicus** (Lejupielādēt Copernicus reljefu), un tikai gar trasi; tās paliek profila mapē `dem`. Atmiņā reljefs aizņem ne vairāk kā 300 MB. Logā **Impostazioni…** (Iestatījumi…), pozīcijā **Terreno sul disco** (Reljefs diskā), redzat, cik vietas tas aizņem, un ar **Svuota** (Iztukšot) to izdzēšat (pirmais klikšķis prasa apstiprinājumu); vajadzīgās zonas tiek lejupielādētas vēlreiz. Savas antenas augstumu ieraksta **Procedura guidata** (Vednis) vai **Impostazioni…** (Iestatījumi…), kur ir arī k koeficients (pēc noklusējuma 4/3).

> ℹ Piezīme: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### VHF rīki: Tropo, Starā, Vairāki diapazoni, MS / EME

Apakšā, blakus cilnei **Aircraft scatter**, ir piecas palīgcilnes sacensībām. Iestatījumi atrodas moduļa **Impostazioni…** (Iestatījumi…) apakšā, daļā «Strumenti VHF» (VHF rīki). Pirmā, **Virzienu padomdevējs**, pasaka, kurp izdevīgi pagriezt antenu: tā katrā virzienā saskaita vēl nesastrādāto staciju kilometrus (ON4KST tērzētava, clusteris, nākamo 10 minūšu skedi un ar mazu svaru lokatoru datubāzes) un nesen noklausītos virzienus pārvieto zemāk. **Griezt** vai klikšķis uz rozes pagriež antenu turp. **Klausīšanās aplis** pāriet no viena virziena uz nākamo ar jūsu ierakstītajiem laikiem (azimuts/sekundes, piem., `325/60, 0/60`), ar tiem, kas ņemti **No labākajiem virzieniem** vai **No blīvāk apdzīvotajiem mazajiem kvadrātiem**: tas gaida, kamēr raidāt vai laukā ir izsaukuma signāls, un tiek pauzēts, ja antenu pagriežat citādi. Posmi aizliegtajos sektoros tiek izlaisti. Kamēr saucat CQ, antena pati nekustas pat pauzēs, un aplis atsākas minūti pēc pēdējā CQ. Ar **Griezt arī, kamēr saucu CQ, ik pēc N CQ** (pēc noklusējuma izslēgts, N = 3) tas katrā virzienā raida N CQ, pēc pēdējā klausās visu pauzi un tad griež; automātiskais CQ gaida, līdz antena ir vietā, ne ilgāk kā pusotru minūti. Ja F1 nospiežat jūs, CQ sākas uzreiz. Blakus katram posmam ir pilsēta un 6 rakstzīmju mazie kvadrāti ar visvairāk stacijām tajā virzienā (piem., «Roma JN61FU 23, JN61GV 23»), saskaitīti IARU robota datubāzē (iaru.oevsv.at) 750 km attālumā no jums; attālumu maina laukā **Mazie kvadrāti līdz km**. **Visi mazie kvadrāti** atver pilnu sarakstu, kvadrātu pa kvadrātam un par visām valstīm: klikšķis pagriež antenu turp. Zemāk ir soļi pa **±1, ±2, ±5 un ±10** grādiem, **brīva griešana** abos virzienos un **STOP**. Ar **Ņemt vērā tropo prognozi** stacijas tālāk par 200 km sver vairāk tur, kur tropo ir atvērts. Darbojas no 144 MHz un augstāk; 50 un 70 MHz ar savu ķeksīti; ĪV tas ir izslēgts. Bez rotatora tas paliek atgādinājums griezt ar roku.

**Tropo** — troposfēriskās izplatīšanās prognoze nākamajām 72 stundām, aprēķināta ar IC8TEM **LIVETROPOVHF** dzinēju (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): William Hepburn (dxinfocentre.com) un F5LEN (tropo.f5len.org) tropo indeksa kartes tiek nolasītas krāsu pa krāsai un paraugotas pa lielo loku no jūsu lokatora uz galvenajām valstīm (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Ziemeļāfrika…). Lodziņā blakus **Atsvaidzināt** izvēlas avotu: abas kartes vai tikai vienu, vai arī **sava (GFS)**, kas ir noklusējums: LIVETROPOVHF «savu» prognozi, ko modulis aprēķina no GFS modeļa (NOAA) profiliem. Tā aptver aptuveni 1000 km ap jūsu 4 rakstzīmju kvadrātu, ik pa 3 stundām 3 dienām, ar to pašu indeksu no 0 līdz 10, 144 MHz diapazonam. Tā aptuveni pusotrā minūtē lejupielādē ap 1,5 MB, ja lejupielāde ir ieslēgta, katrā jaunā modeļa aprēķinā (četras reizes dienā); ja NOAA neatbild, tā mēģina ar Open-Meteo. Plānus viļņvadus pie zemes tā var nepamanīt.

- Tabulā ir viena rinda katram virzienam (azimuts un attālums) un viena kolonna ik pēc 6 stundām; skaitlis ir vidējais indekss trasē, Hepburn leģendas krāsās. «Fino a» (Līdz) ir attālums, līdz kuram vidējais paliek 3 vai vairāk.
- Roze kreisajā pusē rāda tos pašus virzienus stundā, kas izvēlēta **Ora** (Stunda): krāsainais stars sniedzas tik tālu, cik kanāls paliek atvērts.
- Augšā labākā gaidāmā atvēršanās, ar azimutu, uz kuru pagriezt antenu, un diapazoniem, ko izmēģināt (indekss 2–4: 144; 4–6: arī 432; 6–8: arī 1296; no 8: kanāls (duct), arī mikroviļņi), ierobežoti ar sacensību diapazoniem.
- Noklikšķiniet uz rindas (vai stara): sīkāka informācija un **Gira il rotore** (Pagriezt rotoru) tajā virzienā.
- Kartes tiek lejupielādētas tāpat kā LIVETROPOVHF (tās pašas lapas, tie paši faili, ik pēc 6 stundām) un glabātas profila mapē `tropo`: atkārtoti atverot moduli 6 stundu laikā, tās netiek lejupielādētas vēlreiz. Ja savienojums pusceļā pārtrūkst, trūkstošajām stundām paliek iepriekšējās kartes, un pēc stundas mēģina vēlreiz. Ja norādāt instalēta **LIVETROPOVHF** mapi un tur ir svaigas kartes (mape `Dati`), modulis izmanto tās, neko nelejupielādējot; **Apri LIVETROPOVHF** (Atvērt LIVETROPOVHF) palaiž programmu pilnajai kartei un reāllaika spotiem.

**Mappa tropo** (Tropo karte), poga moduļa augšā, atver logu ar prognozi, ko YA-CONTEST aprēķina no meteoroloģiskā modeļa GFS datiem. Krāsas ir no vājas līdz ļoti spēcīgai: ar bultiņām skatāt nākamās 24 stundas, ar pogām augšā maināt diapazonu. Logs neatņem tastatūru QSO laukam, un to varat novietot, kur vēlaties.

Tiklīdz logs atveras, modulis pats meklē viļņvadus, t. i., gaisa slāņus, kas nes signālu tālu. Zaļa līnija uz valsti: ticams viļņvads; oranža: iespējams; violeta pārtraukta: nepietiek datu; tieva pelēka: nav viļņvada. Zaļa vai oranža pārtraukta līnija nozīmē, ka viļņvads parādīsies vēlāk, stundās, kas norādītas zem valsts. Noklikšķinot uz valsts, apakšā lasāt, starp kādiem augstumiem ir viļņvads, vai jūsu antena ir tajā, kurās stundās (UTC) un kuros diapazonos. **Gira a…** (Griezt uz…) pagriež antenu; pati tā nekad nekustas.

Pirmajā reizē datu lejupielādei vajag apmēram divas minūtes, un to varat atcelt; pēc tam ne biežāk kā reizi 6 stundās. Logā **Impostazioni…** (Iestatījumi…), daļā «Strumenti VHF» (VHF rīki), izslēdzat pogu, automātisko meklēšanu vai lejupielādi un ierakstāt reljefa augstumu: ja tas ir tukšs, izmanto jau lejupielādētā reljefa augstumu vai, ja tā nav, modeļa augstumu, kas krastu un kalnu tuvumā var būt tālu no patiesā. Režģa šūnas ir ap 100 km: prognoze rāda, kur mēģināt, bet negarantē sakarus.

> ℹ Piezīme: Indekss ir modeļa prognoze: vienmēr apstipriniet ar bākām un klastera spotiem.

**Starā** — kas pašlaik atrodas antenas starojuma lapiņā. Azimutu iegūst no YA-CONTEST rotora (ar **Segui il rotore** (Sekot rotatoram)); bez rotora to izvēlaties manuāli. Stara platumu katram diapazonam iestata **Impostazioni…** (Iestatījumi…) (noklusējums 30° uz 144, 20° uz 432, 12° uz 1296). Kamēr modulis ir atvērts, tas attiecas arī uz YA-CONTEST brīdinājumu «fuori dal fascio» (ārpus staru kūļa).

- Avoti: ON4KST tērzētavas lietotāji (treknrakstā), klastera spoti no 50 MHz un augstāk ar lokatoru (no komentāra vai no datubāzēm), lokatoru datubāzes (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, no tām pašām mapēm kā YA-CONTEST).
- Pelēkā tie, ar kuriem jau strādājāt pašreizējā diapazonā, oranžā ar ★ jaunie kvadrāti; apakšā jauno kvadrātu saraksts tajā virzienā. Kārtošana pēc punktiem (vispirms jaunie) vai pēc attāluma.
- Klikšķis uz rindas ievieto izsaukuma signālu un lokatoru YA-CONTEST laukā.

**Vairāki diapazoni** — pēc katra QSO parādās augstākie sacensību diapazoni ar šo staciju: jau izdarīti vai vēl darāmi, kur tā ir aktīva (ON4KST tērzētava tagad, EME/GHz datubāze, iepriekšējo sacensību žurnāli žurnālu mapē) un punkti (IARU km). Noklikšķiniet uz diapazona, lai sagatavotu ziņojumu (noklusējums «QSY 432.200?», rediģējams). **Invia in chat e crea gli sked** (Sūtīt tērzētavā un izveidot sked) nosūta to privāti ON4KST tērzētavā un pievieno Sked sarakstam ierakstu katram vēl darāmajam diapazonam (pirmo pēc 3 minūtēm, tad ik pēc 3); **Solo sked** (Tikai sked) tērzētavā neraksta. Diapazoni, ko stacija norāda savā vārdā tērzētavā, ir atzīmēti ar «dichiarata in chat» (norādīts tērzētavā).

**MS / EME** — ierakstiet korespondenta lokatoru (vai izvēlieties staciju tērzētavā).

- Kreisajā pusē nākamie galveno meteoru plūsmu maksimumi (Kvadrantīdas, Lirīdas, Eta Akvarīdas, dienas Arietīdas un Zeta Perseīdas, Dienvidu Delta Akvarīdas, Perseīdas, Drakonīdas, Orionīdas, Leonīdas, Geminīdas, Ursīdas), ar datumu, ko katru gadu aprēķina no Saules garuma, un ZHR no IMO (International Meteor Organization) kalendāra. Noklikšķiniet uz plūsmas, lai to izvēlētos.
- Vidū, stundu pa stundai, radianta stāvoklis, skatoties no sakaru trases viduspunkta, un ražīguma novērtējums (dzeltenā labākās stundas): radiantam jābūt virs horizonta, vislabāk vidējā augstumā un sānis no trases. Puse norāda, uz kuru pusi pagriezt antenu par dažiem grādiem.
- Labajā pusē Mēness (azimuts un augstums no jums un no korespondenta) un nākamo 48 stundu EME logi, t. i., kad Mēness ir virs minimālā augstuma (noklusējums 5°) no abām stacijām. Mēness stāvoklis nāk no LIVETROPOVHF (precizitāte aptuveni 0,3°). Augšā ir arī jūsu atbalss Doplers un Doplers ar korespondentu, kā arī **Sekot Mēnesim**, kas liek YA-CONTEST rotatoram tam sekot (10. nodaļa, «Rotatori»).

### Panadapters VHF modulī

Cilne **Panadapter** (apakšā, blakus **Aircraft scatter**) rāda to pašu panadapteru kā YA-CONTEST — spektru, ūdenskritumu, tālummaiņu, fiksētu skalu, krāsas, klastera, ON4KST tērzētavas (violetā) un skimmera etiķetes —, bet otrajā ekrānā, kopā ar tērzētavu. **Stacca in una finestra** (Atdalīt logā) pārceļ to atsevišķā logā; aizverot to, panadapters atgriežas cilnē.

- **SDR vienlaikus izmanto tikai viena programma.** **Apri il panadapter** (Atvērt panadapteru) pieprasa SDR no YA-CONTEST: tur panadapters (un CW uztveršana no SDR) aizveras, un SDR atveras modulī. Ja atkal atverat panadapteru YA-CONTEST, modulis aizver savējo, un SDR atgriežas galvenajā programmā; aizverot moduli, SDR atbrīvojas. Lai SDR vienmēr paliktu galvenajā programmā, noņemiet atzīmi **Panadapter nel modulo VHF** (Panadapters VHF modulī) sadaļā **Impostazioni › Radio, keyer e audio… › Panadapter** (Iestatījumi › Raiduztvērējs, manipulators un audio… › Panadapters): modulis saņem atteikumu ar iemeslu.
- **Avots un iestatījumi** (SDRplay, IC-7610, TCI vai ExtIO, pastiprinājumi, transverteris, raiduztvērēja IF ligzda, IC-7610 nobīde un inversija, skimmera kanāli un slieksnis) paliek YA-CONTEST iestatījumi: modulis tos saņem ar savienojumu. Modulī izvēlas tikai ūdenskrituma ātrumu, vidējošanu, krāsas, skalu, spotus un skimmeru.
- **Klikšķus izpilda YA-CONTEST**: klikšķis = QSY, labā poga = split (TX uz noklikšķināto frekvenci; labā poga uz sarkanās līnijas = split izslēgts), klikšķis uz etiķetes = QSY un izsaukuma signāls laukā kā band map. Ir spēkā tie paši noteikumi kā galvenajā programmā: nekādas raidīšanas bāku segmentos, nekādu komandu raidīšanas laikā.
- **CW un RTTY skimmeri**: darbojas modulī ar I/Q, ko modulis saņem, katram ir sava izvēles rūtiņa; izsaukuma signāli nonāk YA-CONTEST band map (SKM, bākas dzintara krāsā) un atgriežas panadapterā kā etiķetes.

**IC-7610 virs 50 MHz.** IC-7610 uztver līdz 60 MHz (HF un 6 m). No 4 m un augstāk (70, 144, 432 MHz…) vajadzīgs raiduztvērēja transverteris (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Iestatījumi › Raiduztvērējs, manipulators un audio… › Transverteris › Tabula pa diapazoniem…)): tad skala rāda patieso frekvenci (SF + ģenerators), un klikšķi tiek atgriezti uz SF. Ja transvertera nav vai tā ģenerators neienes diapazonu raiduztvērēja pārklājumā, skalas vietā parādās brīdinājums «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 virs 50 MHz: vajadzīgs transverteris diapazonam …) ar pogu **Apri le impostazioni…** (Atvērt iestatījumus…) (atver cilni Transverter YA-CONTEST); skimmeris apstājas, kamēr skala nav patiesa. Tas pats noteikums attiecas uz YA-CONTEST panadapteru.
