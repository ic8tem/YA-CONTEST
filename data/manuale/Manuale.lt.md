# YA-CONTEST - Naudotojo vadovas

## 1. Kas yra YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") – tai radijo mėgėjų HF ir VHF varžybų žurnalo programa (logger), kurią parašė IC8TEM. Ji veikia Windows (nuo Windows 7 SP1 iki Windows 11), Linux ir macOS sistemose, parašyta C# kalba su .NET 8 ir Avalonia. Tai laisva programinė įranga: GNU General Public License v3.0 arba vėlesnė.

Programa turi **vieną langą**, kuris prisitaiko prie ekrano: nuo 1024×768 nešiojamojo kompiuterio iki 1920×1080 ir didesnio monitoriaus. Lange yra žurnalas (log), šaukinio laukas su kontroliniu numeriu, makrokomandos F1–F12, check partial, rezultatas, klasteris, žemėlapis, RTTY ir CW priimtas tekstas su jo kriokliu (waterfall) ir QTC skydelis WAE varžyboms.

Ką ji daro, trumpai:

| Dalis | Kas joje yra |
|---|---|
| Varžybos | 303 varžybų aprašai `data/contests/` aplanke (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE su QTC, RTTY varžybos, VHF IARU ir ARI, QSO party…); galima importuoti ir N1MM UDC aprašus |
| Rezultatas | realiuoju laiku: pakartotiniai ryšiai, daugikliai, šaukinio būsena kiekviename diapazone, atstumai ir azimutas, tempas (rate), ODX |
| Įvedimas | ESM Enter kaip N1MM arba CT/QARTest stilius, check partial (Master.dta, MASTER.SCP), N+1, call history, lokatoriai, kontrolinio numerio patikra prieš įrašant |
| Transiveris | CAT su Hamlib (COM/USB prievadas su vidiniu tiltu arba rigctld), tinklo transiveriai Icom ir Kenwood TS-890/TS-990 su LAN garsu, PTT, TUNE |
| CW | WinKeyer, DTR/RTS linijos, garso tonas arba CW per CAT; CW dekoderis su horizontaliu kriokliu ir DeepCW; CW klaviatūra |
| RTTY | priėmimas IonoTTY varikliu (dekoderiai A, B ir C = DeepRTTY), vertikalus krioklys kaip MMTTY, AFC, ATC, vieno tono mute, Repeat Match; siuntimas AFSK arba FSK |
| SSB | WAV balso pranešimai, apdorojami kaip WavPTT (garsumas, filtras, kompresorius), balsas, sudedamas raidė po raidės, TCI |
| Periferija | stiprintuvai (Italab, ACOM, SPE, Elecraft, PowerGenius XL), sukimo įrenginiai (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Tinklas | telnet klasteris su skimeriais, UDP kaip N1MM, WSJT-X/JTDX/MSHV, rezultatas internete, Club Log, QRZ.com, keli operatoriai su interlock |
| Eksportas | Cabrillo 3, ADIF, EDI (po vieną failą kiekvienam diapazonui), CSV, QSL etiketės, suvestinė; Cabrillo ir ADIF importas |
| Žurnalo saugumas | kiekvienas QSO iš karto įrašomas į diską, atšaukimas, atsarginė kopija į aplanką |

**Pagrindinės padėkos.** RTTY variklis: OK2ZAW IonoTTY (GPL-3). Dekoderis C: e04 DeepRTTY. CW dekoderis: IZ0JNY CWKey (GPL-3), kartu kūrė IC8TEM; e04 DeepCW (MIT) su ONNX Runtime. CAT ir sukimo įrenginiai: Hamlib (LGPL). Sukimo įrenginių protokolai ir CALL3 iš IC8TEM YA-ROT. Icom per tinklą: perkelta iš wfview. Šalys: AD1C cty.dat. CQ ir ITU zonų ribos: HB9HIL (MIT). Sąsaja: Avalonia; šriftai Inter ir Roboto Mono. Įkvėpimas: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). Visas sąrašas pateiktas 19 skyriuje.

> ⚠ Dėmesio: Varžybų taisykles, varžybų sąraše pažymėtas «da verificare» (reikia patikrinti), prieš varžybas reikia palyginti su oficialiais nuostatais.

## 2. Diegimas ir pirmasis paleidimas

### Paketai

.NET diegti nereikia: kiekviename pakete jau yra viskas.

| Paketas | Sistema | Pastabos |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bitų | su Hamlib, su DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bitų | to paties paketo diegimo programa |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bitų | su Hamlib, su DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | su Hamlib, su DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 ir naujesnės, 32 bitų | .NET 6, su Hamlib, **be DeepCW** |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 ir naujesnės | to paties paketo diegimo programa |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 ir naujesnės, 64 bitų | .NET 6, su Hamlib, **be DeepCW** |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bitų | Hamlib iš paketo `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib iš paketo `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib iš paketo `libhamlib4`, **be DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **be DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib iš Homebrew; programa nepasirašyta |

Paketai yra projekto *Releases* puslapyje GitHub svetainėje.

**Windows.** Su zip: išskleiskite aplanką ir paleiskite `YA-CONTEST.exe`. Su diegimo programa: sekite puslapius (italų, anglų arba ispanų kalba); galite pasirinkti piktogramą darbalaukyje. Diegimo programa prašo administratoriaus teisių arba įdiegia tik jums.

**Linux.** Išskleiskite ir paleiskite `./YA-CONTEST`. Transiveriui reikia paketo `libhamlib4`; nuosekliesiems prievadams jūsų naudotojas turi būti grupėje `dialout`.

**macOS.** Išskleiskite; programa nepasirašyta, todėl pirmą kartą atidarant sistema prašo patvirtinimo. Hamlib diegiamas su Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Duomenų aplankai

Nustatymai, žurnalai ir duomenų bazės laikomi ne programos aplanke, o profilio aplanke:

| Sistema | Profilio aplankas |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux ir macOS | `~/.config/YA-CONTEST` |
| Nešiojamoji versija | `profilo` programos aplanke |

Profilio aplanke:

| Failas arba aplankas | Turinys |
|---|---|
| `impostazioni.json` | visi nustatymai |
| `log` | žurnalai (`.yalog`) ir dienos dekoduotas tekstas (`decodifica_AAAAMMGG.txt`) |
| `dati` | duomenų bazės: Master.dta, MASTER.SCP, call history, CALL3, VHF failai |
| `voce` | įrašytos raidės ir skaitmenys sudedamajam balsui |
| `WAV` | balso pranešimų failai |
| `contest` | importuoti varžybų aprašai (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | atsisiųstas cty.dat (turi pirmenybę prieš programos failą) |
| `regolamenti.json` | paskutinės nuostatų patikros rezultatas |

**Nešiojamoji versija.** Pakete yra failas `portable.txt.esempio`. Pervadinkite jį į `portable.txt`: nuo tos akimirkos nustatymai ir žurnalai laikomi aplanke `profilo` šalia programos, pavyzdžiui, USB atmintinėje. Diegimo programa failo `portable.txt` nekopijuoja.

### Pirmasis paleidimas

1. Jei šaukinys dar nenustatytas, savaime atsidaro langas **Stazione** (Stotis): įrašykite šaukinį ir lokatorių (15 skyrius).
2. **File › Nuovo contest…** (Failas › Naujos varžybos…): pasirinkite varžybas (4 skyrius).
3. **Impostazioni › Radio, keyer e audio…** (Nustatymai › Transiveris, manipuliatorius ir garsas…): transiverio prijungimas, PTT, CW, RTTY, garsas.
4. **Impostazioni › Rete…** (Nustatymai › Tinklas…): klasteris, UDP, rezultatas internete.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Nustatymai › Duomenų bazės › Atsisiųsti atnaujintus cty.dat ir MASTER.SCP).
6. Telefonijai: **Impostazioni › Macro e messaggi vocali…** (Nustatymai › Makrokomandos ir balso pranešimai…).

### Duomenų bazių atnaujinimas

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** atsisiunčia `cty.dat` iš country-files.com (AD1C) ir `MASTER.SCP` iš supercheckpartial.com. Failai patenka į profilį; programa iš karto juos perskaito ir iš naujo atidaro varžybas, todėl šalys ir taškai perskaičiuojami. Pranešimas apatinėje juostoje nurodo, kas atnaujinta.

**Programos atnaujinimai.** Kiekvieną kartą paleidus (po 15 sekundžių) ir vėliau kas 6 valandas YA-CONTEST patikrina GitHub, ar yra naujesnė versija. Pagal numatytuosius nustatymus viską atlieka pati ir **niekada varžybų metu**: fone atsisiunčia naują versiją, patikrina, ar failas sutampa su paskelbtuoju (GitHub nurodyta SHA-256), praneša užrašu apačioje ir įdiegia **kai uždarote programą**; kitą kartą ji atsidaro jau atnaujinta. Žurnalas, nustatymai ir nešiojamasis profilis išlieka. Kaip atnaujinama, priklauso nuo to, kaip ją įdiegėte:

| Diegimas | Kaip atnaujinama |
|---|---|
| Windows su diegimo programa | Uždarant tyliai paleidžiama nauja diegimo programa (jei diegėte visiems naudotojams, Windows paprašo administratoriaus leidimo). |
| Linux su .deb paketu | Su apt, kaip ir likusi sistema: paketas pats prideda pasirašytą YA-CONTEST saugyklą, todėl atnaujinimas ateina per **Programinės įrangos atnaujinimus** arba su `sudo apt update && sudo apt upgrade`; jei sistemoje įjungti automatiniai atnaujinimai (unattended-upgrades), jis įdiegiamas ir savaime. Programa čia tik praneša. |
| Linux: `.rpm`, Arch, Slackware | Įdiegta iš rpm, Arch arba Slackware paketo: atsisiųskite naują iš laidos puslapio ir įdiekite ant viršaus. |
| Nešiojamasis aplankas (Windows zip, Linux tar.gz, macOS zip), `.AppImage`, `YA-CONTEST.app` | Uždarant naujas paketas nukopijuojamas ant aplanko: jūsų failai (profilis, portable.txt) neliečiami. Aplankas turi būti įrašomas; jei ne, atsidaro leidimo puslapis. |

**Aiuto › Aggiornamenti del programma** (Pagalba › Programos atnaujinimai) turi: **Controlla adesso** (Tikrinti dabar); **Installa ora l'aggiornamento scaricato (e riapri)** (Įdiegti atsisiųstą atnaujinimą dabar (ir vėl atidaryti)); **Controllo automatico all'avvio e ogni 6 ore** (Automatinė patikra paleidžiant ir kas 6 valandas) taip/ne; **Scarica da solo e installa alla chiusura** (Atsisiųsti pačiai ir įdiegti uždarant) taip/ne (pasirinkus «ne», atsidaro langas, kuris klausia: **Installa ora e riapri** (Įdiegti dabar ir vėl atidaryti), **Alla chiusura** (Uždarant), **Più tardi** (Vėliau), **Salta questa versione** (Praleisti šią versiją)); **Anche le versioni di prova** (Taip pat bandomosios versijos) taip/ne (pasirinkus «ne», ateina tik oficialios versijos).

Norėdami įdiegti Linux su apt (tik vieną kartą; vėliau atnaujinimai ateina savaime):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Arba atsisiųskite `ya-contest_<versione>_amd64.deb` iš leidimo puslapio ir įdiekite su `sudo apt install ./ya-contest_<versione>_amd64.deb`: saugykla pridedama savaime. Komandos yra `ya-contest` ir `ya-contest-vhf`, o abu įrašai yra programų meniu (Radijo mėgėjai). Norėdami viską pašalinti: `sudo apt purge ya-contest`.

**Pridėtos duomenų bazės.** Pakete jau yra `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (UTB lokatoriai) ir `vhfdb_eme_ghz.txt` (EME ir GHz) programos aplanke `data/db`: check partial, N+1 ir lokatoriai veikia iš karto. To paties pavadinimo failas profilio aplanke `dati` pakeičia pridėtąjį. Pirmą kartą paleidus, o vėliau kas 7 dienas programa pati atsisiunčia atnaujintus `cty.dat` ir `MASTER.SCP` (tyliai; pranešimas pasirodo tik tada, kai yra kas nors naujo). IARU roboto UTB lokatoriai patys nesiunčiami, nes svetainė to neleidžia programoms: lieka pridėtoji kopija, kol į aplanką `dati` įdėsite naują. Jei check partial neranda jokios duomenų bazės, skydelyje pasirodo įspėjimas su sprendimu.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Nustatymai › Duomenų bazės › Atidaryti duomenų bazių aplanką…) atidaro aplanką `dati`. Į jį galite rankiniu būdu nukopijuoti:

| Failas | Paskirtis |
|---|---|
| `*.dta` (Master.dta) | check partial; failas, kurio pavadinime yra «VHF», laikomas VHF duomenų baze |
| `*.scp` (MASTER.SCP) | check partial ir N+1; RTTY dekoderis C jį naudoja šaukiniams taisyti |
| `*history*.txt` | call history: jau žinomas šaukinio kontrolinis numeris. Jei pavadinimas prasideda varžybų kodu (pvz., `CQWWCW_history.txt`), jis galioja tik toms varžyboms |
| `CALL3*` | šaukinių lokatoriai (VHF) |
| `*VHF*.csv` | šaukinių lokatoriai (VHF) |
| `*EME*.txt` | EME stočių lokatoriai |
| `groups.json`, `dxcc_matches_one_iota.json` | oficialus IOTA sąrašas: grupės pavadinimas, nuorodos patikra, siūloma nuoroda (žr. toliau) |

Duomenų bazės nuskaitomos paleidžiant, fone; **Impostazioni › Banche dati › Ricarica le banche dati** (Nustatymai › Duomenų bazės › Iš naujo įkelti duomenų bazes) jas perskaito iš naujo be paleidimo iš naujo.

**IOTA sąrašas.** Oficialūs iota-world.org failai skirti asmeniniam nekomerciniam naudojimui, todėl jų nėra pakete ir programa pati jų neatsisiunčia. Atsisiųskite juos patys iš iota-world.org puslapio **Downloads** (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…** (Nustatymai › Duomenų bazės › IOTA sąrašas: iota-world.org puslapis Downloads…)): reikia `groups.json` ir `dxcc_matches_one_iota.json`. Įdėkite juos į aplanką `dati` (**Elenco IOTA: apri la cartella dove metterlo…** (IOTA sąrašas: atidaryti aplanką, kur jį dėti…)) ir iš naujo įkelkite duomenų bazes. Jei jų nėra, atidarius varžybas su IOTA lauku vieną kartą parodomas įspėjimas su sprendimu; programa vis tiek veikia, tik be grupių pavadinimų ir be nuorodų patikros.

## 3. Pagrindinis langas

Iš viršaus į apačią:

| Sritis | Kas joje yra |
|---|---|
| Meniu juosta | File, Modifica, Impostazioni, Aiuto (Failas, Taisa, Nustatymai, Pagalba); dešinėje varžybų pavadinimas, šaukinys ir UTC laikrodis |
| Transiverio juosta | dažnis, režimo mygtukas, RUN/S&P, TUNE, transiverio būsena; dešinėje varžybų diapazonai |
| Skydelių sritis | žurnalas, priimtas tekstas, QTC, check partial, taškai, klasteris, žemėlapis |
| Įvedimo eilutė | šaukinys, kontrolinio numerio laukai, trys informacijos eilutės; dešinėje makrokomandos F1–F12 3 eilutėse × 4 stulpeliuose |
| Būsenos juosta | QSO, taškai, daugikliai, QTC, ODX, tempas; rezultatas; stiprintuvas; dešinėje siųstas tekstas ir pranešimai |

### Transiverio juosta

- **Dažnis** kHz, nuskaitytas iš transiverio.
- **Režimo mygtukas**. Spustelėjimas: kitas režimas iš varžybų režimų; HF diapazonuose pereinama ir per RTTY, kai varžybos jo nenumato (įspėjimas primena, kad QSO verti 0 taškų). Dešinysis spustelėjimas: visi režimai (CW, SSB, RTTY, PSK, FT8, FT4, FM). Režimas, kurio nuostatai nenumato, pažymimas «non previsto dal regolamento: QSO a 0 punti» (nenumatyta nuostatuose: QSO už 0 taškų).
- **RUN / S&P**. Spustelėjimas: perjungia iš vieno į kitą (taip pat Alt+U). RUN režime mygtukas geltonas.
- **TUNE**: nešlys derinimui (10 skyrius). Derinant mygtukas pakeičia spalvą ir skaičiuoja sekundes.
- **− 28 WPM +** (tik CW režimu, šalia TUNE): CW greitis pele, po 1 WPM spustelėjimu arba ratuku; PgUp / PgDn – po 2.
- **Stoties skydelis** (nebūtinas): eilutė po juosta, tik jei yra sukimo įrenginys (10 skyrius, «Sukimo įrenginiai») arba nuotolinis transiveris su IP-TRX-CTRL.
- **Transiverio būsena**: transiverio pavadinimas ir ryšio būsena, split, RIT, manipuliatorius ir CW greitis, sukimo įrenginio azimutas, galimos RTTY klaidos.
- **Varžybų diapazonai** (dešinėje, ne daugiau kaip 10). Naudojamas diapazonas paryškintas; rašomam šaukiniui kiti diapazonai nuspalvinami: daugiklis, naujas, pakartotinis (perbrauktas). Spustelėjimas ant diapazono: QSY į paskutinį tame diapazone dabartiniu režimu naudotą dažnį, kitu atveju į tipinį dažnį.

### Būsenos juosta

Kairėje: `QSO`, `Punti` (taškai), `Molt.` (daugikliai), `QTC`, `ODX` (VHF), `Rate` (tempas) per paskutinius 10 QSO; toliau stambiais skaitmenimis rezultatas, stiprintuvo būsena ir, jei įjungtas, triukšmo slopinimas `NR 1,2 %` (naudojamas CPU; spustelėjimas = įjungia/išjungia). Dešinėje: paskutinio siuntimo tekstas (`TX: …` arba `▶ F1 …` telefonijoje) ir programos pranešimai, kurie dingsta po 8 sekundžių.

### Automatinis išdėstymas

Kai **Visualizza › Disposizione pannelli…** (Rodinys › Skydelių išdėstymas…) nustatyta «automatica» (automatinis, numatytasis), išdėstymas priklauso nuo lango pločio, padalyto iš dydžio, pasirinkto Caratteri e dimensione (Šriftai ir dydis):

| Plotis | Išdėstymas |
|---|---|
| mažiau nei 1200 px (kompaktiškas) | kairėje bandmap; toliau žurnalas, skaitmeniniuose režimuose po juo priimtas tekstas; dešinėje kortelės: Check, QTC, Punti, Mappa (Check, QTC, Taškai, Žemėlapis) |
| 1200–1700 px (vidutinis) | kairėje bandmap; žurnalas, fiksuotas Check partial, kortelės (Mappa, QTC, Punti) |
| daugiau nei 1700 px (platus) | kairėje bandmap; centre žurnalas, po juo greta priimtas tekstas ir QTC; dešinėje viršuje Check, apačioje kortelės (VHF varžybose su žemėlapiu: didelis žemėlapis viršuje dešinėje, Check ir Punti kortelėse po juo) |

VHF varžybose žemėlapis neprivalomas: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Rodinys › Žemėlapis VHF varžybose: taip/ne — keisti) (numatytasis taip).

Tarp stulpelių yra skirtukas, kurį tempiant pele stulpeliai platinami arba siaurinami (band map, žurnalas, check, taškai/žemėlapis); pasirinkti pločiai išlieka, kiekvienam išdėstymui.

Skydelis **Testo ricevuto** (Priimtas tekstas) rodomas tik skaitmeniniuose režimuose (RTTY, PSK, FT8, FT4) ir CW režime, kai įjungtas dekoderis. Skydelis **QTC** rodomas tik varžybose su QTC (WAE). Varžybose su lokatoriais žemėlapis yra lokatorių žemėlapis. Lokatorių žemėlapis perkeliamas tempiant jį pele; ratukas keičia mastelį (taškas po pele lieka vietoje); dvigubas spustelėjimas = vėl centruota pagal jūsų lokatorių. Spustelėjus tašką 15 sekundžių rodomos QSO detalės: šaukinys, laikas, diapazonas, režimas, išsiųstas ir priimtas kontrolinis numeris, km, taškai ir premija. Žemėlapio antraštėje: **Etichette** (Žymės) (kvadratų pavadinimai, kai yra vietos) ir **Confini** (Sienos) (pakrantės ir valstybių sienos, taip pat zonų žemėlapiuose); pasirinkimai išlieka. Pasirinkimas **Stati USA** (JAV valstijos) rodo 50 valstijų (Aliaska ir Havajai rėmelyje apačioje): žaliai – užmegztos (pagal priimtą kontrolinį numerį), apačioje – skaičius.

**Rezultato juosta.** Po radijo juosta, dideliais skaičiais: QSO, taškai, daugikliai (jei varžybose jų yra), QTC ir tempas. Radijo juostoje, šalia radijo būsenos: UTB varžybose **ODX** (šaukinys ir km), rezultatas juostos dešinėje; TB – **rezultatas**. Žurnale paskutinis stulpelis rodo naujus daugiklius ir, varžybose su premijomis (IAC: naujas kvadratas), tuo QSO gautą premiją (pvz., «bonus +500 JN61»).

**Žurnalo eilutės.** Dešiniuoju pelės mygtuku spustelėjus žurnalo eilutę atsiveria to QSO redagavimo langas (Gerai išsaugo, Atšaukti palieka kaip buvo; taškai bet kuriuo atveju perskaičiuojami iš naujo). Spustelėjus tuščią žurnalo dalį atsiveria meniu, kuriame pasirenkama, kiek eilučių rodyti (visas, paskutines 5, 10, 15, 20). **Visualizza › Righe del log: … — cambia** (Rodinys › Žurnalo eilutės: … — keisti) paeiliui perjungia: visos, paskutinės 5, 10, 15, 20. Pasirinkus skaičių, žurnalas užima tų eilučių aukštį, o likusi vieta tenka priimtam tekstui ir kriokliui.

### Pasirinktinis išdėstymas zonomis

Lange **Visualizza › Disposizione pannelli…** pažymėkite **Personalizzata** (Pasirinktinis) ir kiekvienam skydeliui pasirinkite zoną:

| Zona | Padėtis |
|---|---|
| Sinistra (Kairė) | kairysis stulpelis |
| Centro (Centras) | viršutinė centro dalis |
| Centro in basso (Centras apačioje) | apatinė centro dalis |
| Destra in alto (Dešinė viršuje) | dešinysis stulpelis, viršuje |
| Destra in basso (Dešinė apačioje) | dešinysis stulpelis, apačioje |
| Nascosto (Paslėptas) | skydelis nerodomas |

| Skydelis | Numatytoji zona |
|---|---|
| Log | Centro |
| Testo RTTY/CW (RTTY/CW tekstas) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (Taškai) | Destra in basso |
| Cluster | Sinistra |
| Mappa (Žemėlapis) | Destra in basso |

Keli skydeliai toje pačioje zonoje tampa kortelėmis. Tuščia zona išnyksta; jei nėra centro, paskutinis stulpelis užima likusią vietą. Skirtukai tarp zonų tempiami pele, o matmenys išsaugomi tarp paleidimų. **Ripristina le zone di serie** (Atkurti numatytąsias zonas) grąžina aukščiau pateiktą lentelę.

> ℹ Pastaba: Jei QTC nustatėte į «Nascosto», WAE varžybose Ctrl+Z grąžina jį į numatytąją zoną.

### Šriftai ir dydis

**Visualizza › Caratteri e dimensione…** (Rodinys › Šriftai ir dydis…):

| Laukelis | Ką daro |
|---|---|
| Interfaccia (Sąsaja) | meniu, skydelių, mygtukų ir langų šriftas. Numatytasis Inter (įtrauktas, perbrauktas nulis); arba sistemos šriftas |
| Spaziatura fissa (Fiksuoto pločio) | šaukinių, kontrolinio numerio laukų, žurnalo, priimto teksto šriftas. Numatytasis Roboto Mono (įtrauktas, perbrauktas nulis) |
| Dimensione (Dydis) | 80, 90, 100, 110, 125, 140, 160 %: padidina arba sumažina visą langą, įskaitant tekstą |
| Anteprima (Peržiūra) | bandomoji eilutė fiksuoto pločio šriftu |

Sąsajos šriftas visiškai įsigalioja nuo kito paleidimo; dydis ir fiksuoto pločio šriftas – iš karto (kai kurie laukai nuo kito paleidimo).

**Pagal lango dalis.** Po bendraisiais laukais yra lentelė su eilute kiekvienai lango daliai: Žurnalas, Bandmap ir cluster, Check partial, Priimtas tekstas (RTTY/CW), Taškai, QTC, Žemėlapis ir Įvesties eilutė (šaukinys, kontrolinio numerio laukai ir po jais esančios informacinės eilutės; klavišai F1–F12 – ne). Kiekvienai pasirinkite **šriftą** («come il resto» (kaip kita) = bendrasis) ir **dydį** punktais, taikomą pagrindiniam dalies tekstui (pavyzdžiui, check partial šaukiniams ar šaukinio laukui); «auto» = numatytasis dydis, nurodytas skliaustuose. Likusi dalies dalis (pavadinimai, antraštės, laukai) proporcingai didėja arba mažėja, įskaitant bandmap nupieštus šaukinius ir žemėlapio užrašus. Peržiūra rodo pasirinkimą; **Ripristina** (Atkurti) grąžina eilutę į «come il resto / auto», **Ripristina tutte le sezioni** (Atkurti visas dalis) grąžina visas. Pasirinkimai galioja iš karto po OK, be paleidimo iš naujo, ir pridedami prie bendrojo Dydžio (%).

**Tema** (Tema) (meniu Visualizza › Tema (Rodinys › Tema)) pasirenka vieną iš šešių NBMODES-IC8TEM temų: **Chiaro** (Šviesi), **Notte** (Naktis), **Nero** (Juoda), **Pastello azzurro** (Pastelinė mėlyna), **Malva** (Alyvinė) ir **Scia meteorica** (Meteoro pėdsakas) (Notte, Nero ir Scia meteorica yra tamsios) arba, po skiriamosios linijos, vieną iš trijų nuosavų YA-CONTEST temų, visos tamsios ir skirtos ilgiems seansams: **Arancione** (Oranžinė: šiltas rudas fonas, valdikliai oranžiniai, įspėjimai aukso geltonumo), **Verde** (Žalia: tamsiai žalia konsolė, antrosios serijos daugikliai laimų žalumo) ir **Rosso** (Raudona: beveik juodas fonas su raudonais akcentais, mažai mėlynos šviesos: tinka naktį). Visose trijose temose būsenų spalvos lieka aiškiai skirtingos: naujas šaukinys žydras (Rosso temoje blyškiai auksinis), naujas daugiklis raudonas, dublikatas pilkas perbrauktas. Taškas žymi naudojamą temą; pakeitimas galioja iš karto, be paleidimo iš naujo, taip pat band map, žemėlapiams ir dialogo langams, ir lieka išsaugotas. Numatytoji tema – Notte; kas naudojo senąją tamsią temą, gauna Notte, kas naudojo šviesią – Chiaro.

### Skydeliai

**Log** (Žurnalas). Stulpeliai: UTC, Banda, Modo, Nominativo (Diapazonas, Režimas, Šaukinys; pakartotiniams su «(dupe)»), Inviato (Išsiųsta), toliau po vieną priimtą lauką stulpelyje su varžybų etiketėmis, Pt (taškai) ir Molt. (nauji daugikliai; «×2», «×3», jei QSO duoda daugiau nei vieną). Dukart spustelėjus eilutę: QSO redagavimas. Del: ištrina pažymėtą QSO. Spustelėjus žurnalą pakanka rašyti: raidės, skaitmenys ir Enter grįžta į šaukinio lauką.

**Check partial.** Keturios grupės: šaukiniai iš MASTER.SCP/Master.dta, kuriuose yra tai, ką rašote (identiškas – spalvotas), **N+1** (šaukiniai, besiskiriantys vienu ženklu, surikiuoti pagal režimui būdingą klaidą), **Nel log** (Žurnale; paskutiniai QSO su panašiais šaukiniais; esami dabartiniame diapazone – pilki), **Call history / locatore** (Call history / lokatorius). Spustelėjus šaukinį: jis perkeliamas į šaukinio lauką.

**Daugikliai pagal diapazoną ir režimą** (**Visualizza › Moltiplicatori per banda e per modo…** (Rodinys › Daugikliai pagal diapazoną ir režimą…) arba **Ctrl+M**): langas su lentele kiekvienam daugiklio tipui (šalis, zona, IOTA, provincija…); prie kiekvienos užmegztos reikšmės varnelė tų diapazonų ir režimų (CW, SSB, DIG) stulpeliuose, kuriuose ją jau užmezgėte, o apačioje sumos. Jis atsinaujina pats po kiekvieno QSO; laukas **Cerca** (Ieškoti) filtruoja (pvz., DL, 14, EU-031). Po kiekviena lentele pateikiama santrauka: kiek užmegzta iš kiek galimų ir trūkstamųjų sąrašas, kai aibė žinoma (provincijos, JAV valstijos, sekcijos ir kiti varžybų sąrašai; CQ zonos 1–40 ir ITU zonos 1–90); IOTA atveju, įkėlus oficialų sąrašą, skaičius pagal žemynus (EU, AF, AS, NA, OC, SA, AN). Daugikliams, kurie skaičiuojami pagal diapazoną (pavyzdžiui, SP DX RTTY powiatai, 380 santrumpų), yra ir eilutė kiekvienam diapazonui, «20 m: lavorati 12 su 380, mancano 368» (20 m: užmegzta 12 iš 380, trūksta 368): spustelėjus ji atsidaro su tame diapazone trūkstamų sąrašu. Žemėlapyje pasirinkimas **Isole IOTA** (IOTA salos) oranžine spalva rodo užmegztas grupes ant visų sąrašo grupių.

**Tempo eiga** (**Visualizza › Andamento del rate…** (Rodinys › Tempo eiga…) arba **Ctrl+R**): langas, kuris pats atsinaujina po kiekvieno QSO (ir kas 30 sekundžių, nes paskutinių minučių tempas keičiasi ir be naujų QSO). Dublikatai neskaičiuojami.

- Viršuje tempai QSO/val.: **ultimi 10 QSO** (paskutiniai 10 QSO) ir **ultimi 100 QSO** (paskutiniai 100 QSO) (kaip būsenos juostoje: QSO, padalyti iš laiko nuo seniausio iš jų iki dabar), **ultimi 60 minuti** (paskutinės 60 minučių), **ultimi 10 minuti** (paskutinės 10 minučių) ir varžybų **migliori 60 minuti** (geriausios 60 minučių) bei **migliori 10 minuti** (geriausios 10 minučių) su laiku, kada jos baigėsi.
- Viršutinis grafikas: kiekvienos UTC valandos QSO, suskirstyti pagal **banda** (diapazoną), pagal **modo** (režimą) arba į **run / S&P** (pasirinkimas **Barre** (Stulpeliai)). Pastovios spalvos, kurias atskiria ir prastai spalvas matantys; kai diapazonų ar režimų daugiau nei aštuoni, paskutiniai patenka į «altre» (kiti). Užvedus pelę ant valandos, rodoma išsami informacija: QSO, taškai, nauji daugikliai, pasiskirstymas pagal diapazoną/režimą, run ir S&P, sukauptos vertės ir, jei yra, ankstesnis žurnalas tą pačią valandą.
- Apatinis grafikas su ta pačia laiko ašimi: sukaupti **QSO**, **punti dei QSO** (QSO taškai) arba **punteggio** (rezultatas) (pasirinkimas **Cumulato** (Sukauptai)). Taškuota linija tęsiasi iki varžybų pabaigos paskutinių 60 minučių tempu.
- **Confronta con** (Palyginti su): tų pačių varžybų žurnalas (paprastai praėjusių metų) iš žurnalų aplanko arba **Altro file…** (Kitas failas…); jis rodomas brūkšnine linija, sulygintas pagal valandas nuo pradžios, su sukauptais QSO arba taškais. **Togli** (Pašalinti) jį paslepia.
- Lentelės **Per banda** (Pagal diapazoną) ir **Per modo** (Pagal režimą): QSO, taškai, nauji daugikliai, dalis nuo bendro skaičiaus ir paskutinės valandos QSO.
- **Proiezione a fine contest** (Prognozė varžybų pabaigai): pradžia (pirmojo QSO pilna valanda) ir pabaiga (iš trukmės nuostatuose, jei apibrėžtis ją nurodo), vidutinis ir dabartinis tempas, kiek QSO bus pabaigoje dabartiniu ir vidutiniu tempu, ir apytikris rezultatas su dabartiniais daugikliais (iš tiesų jų dar daugės: tai atsargus įvertis).
- **Obiettivo** (Tikslas): įrašykite QSO ar taškų skaičių; langas parodo, kiek dar trūksta ir kokio tempo reikia iki pabaigos, palygindamas jį su dabartiniu. Tikslas lieka išsaugotas.

**Punteggio** (Rezultatas). Lentelė pagal diapazonus su QSO, taškais ir po stulpelį kiekvienam daugiklio tipui, toliau sumos, rezultatas, formulė, (nuo 50 MHz ir aukščiau) stulpeliai **Media pt** (Vid. tšk.) (taškai už QSO, pagal nuostatų skaičiavimą) ir **Media km** (Vid. km) (tikrasis vidutinis atstumas, be daugiklių ir premijinių taškų), pakartotiniai, tempas per paskutinius 10 ir 100 QSO bei trukmė.

**Bandmap e cluster** (Bandmap ir klasteris). Dabartinio diapazono paskutinių 30 minučių spotai, spustelimoje dažnių liniuotėje (11 skyrius).

**Mappa** (Žemėlapis). Trys vaizdai, pasirenkami skydelio išskleidžiamajame meniu: **Locatori (VHF)** (Lokatoriai), **Zone CQ** (CQ zonos), **Zone ITU** (ITU zonos). Pradinis vaizdas priklauso nuo varžybų.

- Lokatoriai: dirbti kvadratai žali, apskritimai ties 250, 500, 750 ir 1000 km, po liniją kiekvienam QSO (ilgiausia, ODX, geltona), sukimo įrenginio sektorius, ieškoma stotis kaip violetinis kvadratėlis, apačioje užrašytas ODX. Reikia jūsų lokatoriaus lange Stazione (Stotis).
- Zonos: pasaulio žemėlapis su dirbtomis zonomis žaliai ir dabartinio šaukinio zona geltonai; apačioje «zone lavorate: n/40» (dirbtos zonos; arba n/90).

## 4. Varžybų atidarymas ir Cabrillo antraštė

### Naujos varžybos

**File › Nuovo contest…** (Failas › Naujos varžybos…) atidaro varžybų sąrašą. Laukelyje **Cerca** (Ieškoti) įrašykite dalį pavadinimo arba Cabrillo kodo. Tai lentelė, viena eilutė varžyboms: **Data** (Data: kada varžybos vyks kitą kartą), **Contest** (Varžybos), **Cabrillo / titolo EDI** (Cabrillo / EDI pavadinimas: vardas, įrašomas į žurnalo failą), **Modi** (Režimai), **Bande** (Diapazonai), **Ore** (Valandos). Spustelėjus stulpelio pavadinimą rikiuojama, dar kartą spustelėjus – atvirkščiai; numatytoji tvarka yra pagal datą, nuo šiandien į priekį, o pasirinkimas išlieka. Įprastu šriftu parašyta data yra paskelbtoji; **≈** reiškia, kad ji apskaičiuota pagal varžybų taisyklę (pvz., «antrasis pilnas kovo savaitgalis») ir ją reikia patvirtinti; kursyvu rodomos varžybos, kurių žinomas tik mėnuo («giorno da fissare» (diena dar nenustatyta)), o pabaigoje – tos, kurių žinomas tik jau praėjęs kartas. Sustabdžius pelę ant eilutės pasirodo nuostatų tekstas. Dešinėje pasirenkama apimtis (**Tutti** (Visos), **HF**, **VHF / UHF / SHF**) ir datos (**Tutte le date** (Visos datos), **Solo date accertate** (Tik patvirtintos datos), **Prossimi 30 giorni** (Artimiausios 30 dienų)). Varžybos, skirtos kitos šalies stotims, arba tos, kuriose iš jūsų šalies taškų negaunama, rodomos **pilkai** su priežastimi šalia pavadinimo (pvz., «in classifica solo stazioni in Germania» (įskaitoje tik Vokietijos stotys), «da fuori W/VE non si fanno punti» (už W/VE ribų taškų negaunama)); šalis nustatoma iš šaukinio, nurodyto **Stazione** (Stotis). Jas vis tiek galima pasirinkti.

Paleidžiant programa iš naujo atidaro paskutines varžybas ir paskutinį žurnalą. Jei varžybos atidaromos nenurodžius žurnalo, failas yra `CODICE_AAAA.yalog`.

**Pagrindiniai duomenys prieš pradedant.** Pasirinkus varžybas mygtuku **Avanti** (Toliau) arba dukart spustelėjus, atsidaro forma su duomenimis, kurie pateks į Cabrillo arba EDI: šaukinys, lokatorius, zonos, galia, antena, adresas, duomenys, kuriuos šios varžybos naudoja kontroliniame numeryje (provincija, sekcija, IOTA, nario numeris), diapazonai ir režimai, vardas, el. paštas, klubas, operatoriai, kategorija arba EDI sekcija. Laukuose jau yra paskutinį kartą tose varžybose naudotos reikšmės arba bendrosios; **Rimetti i dati di Impostazioni › Stazione** (Grąžinti duomenis iš Nustatymai › Stotis) grąžina bendrąsias. Pakeitus šaukinį (pvz., EA8/IC8XYZ) zonos perskaičiuojamos. Kuriamo failo pavadinimas matomas po lokatoriumi. **Apri il contest** (Atidaryti varžybas) sukuria žurnalą; paspaudus **Annulla** (Atšaukti) lieka atidarytas ankstesnis.

**File › Apri log…** (Failas › Atidaryti žurnalą…) atidaro esamą `.yalog` žurnalą: varžybos, šaukinys, lokatorius ir kategorija vėl tampa tokie, su kokiais jis buvo sukurtas, nes jie įrašyti žurnale.

Kai atidarote varžybas:

- jei dabartinis režimas nėra tarp varžybų režimų, perjungiama į pirmąjį varžybų režimą;
- jei diapazonas nepriklauso varžyboms, perjungiama į vieną iš varžybų diapazonų;
- kontrolinio numerio laukai ir žurnalo stulpeliai atitinka nuostatus;
- antraštės duomenys ir kategorija grįžta į tuos, kurie išsaugoti toms varžyboms.

### Žurnalo failas

Žurnalas `.yalog` yra tekstinis failas, į kurį tik pridedama: kiekvienas įrašas, pakeitimas, ištrynimas ir QTC yra eilutė, iš karto įrašoma į diską. Jo pavadinimas – `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, pavyzdžiui, `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` («/» virsta «-»): du tų pačių varžybų žurnalai, vienas iš namų, kitas iš nešiojamos stoties, atskiriami iš pavadinimo. Jei pataisote šaukinį ar lokatorių, kai žurnalas atidarytas, pasikeičia ir failo pavadinimas (ne kelių operatorių režimu). Pirmoje eilutėje yra pagrindiniai žurnalo duomenys. Ankstesnėmis versijomis sukurti žurnalai išlaiko savo pavadinimą, o duomenis gauna pirmą kartą juos atidarius. Jei kompiuteris išsijungia, prarandamas daugiausia vykstantis QSO; po strigties pusiau įrašyta eilutė perskaitant praleidžiama. **File › Apri cartella dei log** (Failas › Atidaryti žurnalų aplanką) atidaro aplanką.

### Šių varžybų duomenys ir kategorija

**Impostazioni › Dati e categoria di questo contest…** (Nustatymai › Šių varžybų duomenys ir kategorija…) apima Cabrillo, EDI ir internetinio rezultato antraštę. Viršuje – **Stazione in questo contest** (Stotis šiose varžybose): šaukinys ir lokatorius, naudojami tik šiose varžybose (numatytieji – bendrieji iš **Impostazioni › Stazione** (Nustatymai › Stotis); pavyzdžiui, specialus šaukinys arba nešiojamos stoties lokatorius). Radijo juostoje prieš dažnį rodomi atidarytų varžybų šaukinys ir lokatorius. Tai tie patys duomenys kaip formoje, kuri atsidaro prieš naujas varžybas, ir jie **priklauso atidarytam žurnalui**: juos pakeitus kiti žurnalai nesikeičia. Su bendraisiais sutampantys duomenys seka **Impostazioni › Stazione**, jei ją pakeičiate.

| Laukelis | Ką daro |
|---|---|
| Nome, Email, Club (Vardas, El. paštas, Klubas) | žurnalo antraštė |
| Operatori (multi-op) (Operatoriai) | operatorių šaukiniai |
| Operatore (Operatorius) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (Pagalba) | NON-ASSISTED, ASSISTED (jei naudojate klasterį, RBN arba skimerį) |
| Banda (Diapazonas) | ALL arba vienas diapazonas (taip pat VHF/UHF/SHF, pvz., 20M, 2M, 432) |
| Potenza (Galia) | HIGH, LOW, QRP (ribos nurodytos nuostatuose) |
| Modo (Režimas) | MIXED, CW, SSB, RTTY, DIGI, FM; vieno režimo varžybose bet kuriuo atveju galioja varžybų režimas |
| Trasmettitori (Siųstuvai) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (Stotis) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (Laikas) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (tik jei numato nuostatai) |

Kategorija taip pat naudojama keliems operatoriams pasirinkti siuntimo taisykles (12 skyrius). Su papildoma kategorija **CLASSIC** (CQ WW ir CQ WPX) programa pati apskaičiuoja ir Classic rezultatą, šalia įprastinio (5 skyrius, *Ore di attività e pause* (Veiklos valandos ir pertraukos)); be žodžio CLASSIC kategorijoje jo neskaičiuoja. Cabrillo nurodoma jūsų pasirinkta kategorija. IOTA varžybose jau išsaugotas žodis DXPEDITION išlieka.

**Stoties žurnalas.** **File › Log di stazione** (Failas › Stoties žurnalas) atidaro kasdienį, ne varžybų, žurnalą: vieną failą `STATION_log.yalog`, kuris niekada nesibaigia. Jame nėra rezultato, daugiklių ir pakartotinių. Įvedamas šaukinys, raportai, vardas, QTH ir pastabos; po laukais rodoma «Mai collegato» (Niekada nedirbta) arba kiek kartų ir kada jau dirbote su ta stotimi.

**File › Copia questo contest nel log di stazione** (Failas › Kopijuoti šias varžybas į stoties žurnalą) prideda atidarytų varžybų QSO, praleisdama tuos, kurie ten jau yra.

## 5. QSO įvedimas

### Šaukinio laukas ir kontrolinis numeris

Įrašykite šaukinį: viskas savaime virsta didžiosiomis raidėmis. Nuo 3 simbolių po laukais atsiranda trys eilutės:

1. šalis, žemynas, CQ zona, atstumas km ir azimutas;
2. **DOPPIO su questa banda** (PAKARTOTINIS šiame diapazone; pilka), arba **Nuovo moltiplicatore: …** (Naujas daugiklis), arba **Nuovo · n punti** (Naujas · n taškų). Šaukinys nuspalvinamas kaip N1MM: **žaliai**, jei vertas bent dviejų skirtingų daugiklių (pvz., CQ zona ir šalis), **raudonai**, jei vertas vieno, perbrauktas, jei pakartotinis;
3. kai įjungtas QRZ.com, vardas, miestas, lokatorius, QSL manager ir LoTW (13 skyrius).

Kontrolinio numerio laukai keičiasi pagal varžybas ir, jei numato nuostatai, pagal šaukinį (pvz., W/VE arba DX). Įvesties eilutėje po šaukinio pirmiausia eina tai, ką siunčiate: **RST tx** (galima keisti, pavyzdžiui, mišriame CW/SSB QSO) ir paryškintai **numeris** bei kiti siunčiami duomenys, kai varžybos to reikalauja; po to tai, ką priimate (**RST rx**, numeris, lokatorius, daugiklis). RST laukas savaime užpildomas 599 (telefonijoje 59) ir seka režimo keitimą: perėjus iš CW į SSB 599 tampa 59 ir atvirkščiai (jūsų pačių įrašytas raportas, kitoks nei 59/599, lieka). CQ ir ITU zonų laukai užpildomi iš cty.dat; jei zoną pataisote, lieka jūsų reikšmė. Call history užpildo tuščius laukus jau žinomu kontroliniu numeriu. Programos siūloma reikšmė (call history, zona, IOTA, lokatorius) rodoma **pilkai ir kursyvu**, kol lauke jos nepatvirtinate tarpu, Tab ar Enter arba neperrašote: taip atskiriate, ką išgirdote, nuo to, ko tikisi programa. Įrašymas nestabdomas; pakeitus šaukinį nepatvirtinta reikšmė atnaujinama arba pašalinama.

**Judėjimas tarp laukų.** Tarpas arba Tab: kitas laukas; einant pirmyn jau užpildytas RST laukas praleidžiamas. Shift+Tab: ankstesnis laukas.

**Sutrumpinti skaičiai.** Kai įjungta **Numeri abbreviati** (Sutrumpinti skaičiai; numatytasis, 15 skyrius), eilės numeryje galite rašyti N = 9, T arba O = 0, A = 1: «1TN» rašant virsta 109. Žurnale įrašomi skaitmenys.

### Enter: ESM arba CT/QARTest stilius

Pasirenkama **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Nustatymai › Transiveris, manipuliatorius ir garsas… › Enter klavišas). Numatytasis yra ESM.

Norint jį įjungti ir išjungti dirbant, šalia RUN yra mygtukas **ESM**: žalias = įjungtas. Kai ESM įjungtas, F mygtukai, kurie suveiks paspaudus kitą Enter, turi rėmelį. Veikia CW, RTTY ir telefonijoje.

**ESM (kaip N1MM)**, RUN režime:

| Situacija | Enter atlieka |
|---|---|
| šaukinio laukas tuščias | F1 (CQ) |
| pakartotinis šaukinys | F6 (QSO B4) |
| kontrolinis numeris nepilnas | F5 + F2 (jo šaukinys ir kontrolinis numeris) ir fokusas į kitą lauką |
| jau atsakėte tam šaukiniui ir žymeklis yra dar tuščiame kontroliniame numeryje | F8 (AGN): prašo pakartoti |
| kontrolinis numeris pilnas | F3 (TU) ir įrašo QSO |
| kontrolinis numeris pilnas, bet po atsakymo pataisėte šaukinį | F5 + F3 (teisingas šaukinys ir TU) ir įrašo QSO |

S&P režime:

| Situacija | Enter atlieka |
|---|---|
| šaukinio laukas tuščias | nieko |
| kontrolinis numeris nepilnas | F4 (mano šaukinys) ir fokusas į kitą lauką |
| kontrolinis numeris pilnas | F2 (kontrolinis numeris) ir įrašo |

Telefonijoje F5 + F2 yra du balso pranešimai vienas po kito, kai PTT įjungtas.

**CT/QARTest stilius**: Enter įrašo QSO, kai kontrolinis numeris pilnas; Ins = jo šaukinys ir kontrolinis numeris; + = F3 (TU) ir įrašyti.

Klavišas **Ins** siunčia «jo šaukinys + kontrolinis numeris» ir ESM režime.

### Patikros prieš įrašant

Prieš įrašydama programa patikrina laukus:

| Laukas | Patikra |
|---|---|
| Lokatorius | 6 simboliai (arba 8; 4, kur leidžia nuostatai), galiojantis |
| 4 simbolių kvadratas | galiojantis (pvz., JN61) |
| Eilės numeris | tik skaitmenys, ne daugiau kaip 5 |
| CQ zona | 1–40 |
| ITU zona | 1–90 |
| Laukas su sąrašu | reikšmė yra leidžiamų reikšmių sąraše (provincijos, valstijos, sekcijos…) |

UBA varžybose (UBA DX, PSK63, Spring, ON Contest) **UBA sekcija, kurios nėra sąraše**, neblokuoja: QSO įrašomas taip, kaip parašyta, o po laukais pasirodo «⚠ sezione … non in elenco — accettata come scritta» (sekcijos … nėra sąraše — priimta kaip parašyta); QSO taip pat patenka tarp peržiūrėtinų QSO (File › Verifica del regolamento (Failas › Nuostatų patikra)). «XXX» (ne nariai) yra sąraše: įspėjimo nėra, bet UBA DX varžybose tai nelaikoma daugikliu. Belgijos specialieji šaukiniai (OR, OS, OQ, OP0…) skaičiuojami kaip atskiras prefiksas, apskaičiuotas kaip WPX (OR50UBA → OR50, OS0S → OS0).

Jei laukas netinkamas, QSO neįrašomas: pranešimas nurodo, kas negerai, o fokusas pereina į tą lauką. **Ctrl+Enter** įrašo vis tiek.

Toliau yra **švelnūs įspėjimai** – dažniausios klaidos tikrinant žurnalus:

- šaukinio nėra duomenų bazėse, tačiau yra panašių («forse …», galbūt …);
- lokatorius skiriasi nuo žinomo tam šaukiniui (ne VHF varžybose; VHF atveju žr. toliau);
- eilės numeris daug didesnis nei gauti per paskutines dvi valandas (reikia bent 10 QSO).

- IOTA: nuoroda, kurios nėra sąraše, kitos DXCC šalies nei šaukinio, arba kitokia nei žinoma tam šaukiniui (iš žurnalo, call history, klasterio spoto ar šalies).

Po pirmo Enter rodomas įspėjimas (geltonai, su «Invio di nuovo per registrare», dar kartą Enter, kad įrašytumėte); po antro Enter QSO įrašomas.

**VHF varžybos: lokatorių reikia patvirtinti.** Varžybose, kuriose keičiamasi lokatoriais (nuo 50 MHz ir aukščiau), jei gautas lokatorius nesutampa su ankstesnio QSO su ta pačia stotimi šiame žurnale, call history ar duomenų bazių (MasterVHF.dta, CALL3, EME/GHz, vhf.csv) lokatoriumi, prieš įrašant pasirodo trumpas klausimas, pavyzdžiui, «JN61FW atteso (call history): registro JN61FX?» (laukta JN61FW (call history): įrašyti JN61FX?). **Enter** = Taip, QSO įrašomas su parašytu lokatoriumi; **Esc** = Ne, grįžtama į lokatoriaus lauką jį pataisyti. Jei stotis žinoma keliuose kvadratuose ir parašytas lokatorius yra vienas iš jų, nieko neklausiama. Neįprasti atstumai ryšio metu nepažymimi, tik nuostatų patikroje.

### IOTA: grupė ir daugiklis kitame režime

Varžybose su IOTA lauku (RSGB IOTA):

- kai lauke yra nuoroda, pirmoje eilutėje po laukais parodoma **nuoroda · grupės pavadinimas** (pvz., «EU-017 · Eolie (Aeolian) Islands»); tam IOTA sąrašas turi būti aplanke `dati` (2 skyrius);
- įvedus šaukinį, tuščias IOTA laukas pats užpildomas tikėtina nuoroda: pirmiausia iš varžybų žurnalo, tada iš call history, tada iš paskutinio klasterio spoto su nuoroda komentare, galiausiai iš DXCC šalies, jei ji atitinka vienintelę IOTA grupę (pvz., G = EU-005). Jei ją pataisote, lieka jūsų;
- geltonai įspėjimai: neegzistuojanti nuoroda, kitos DXCC šalies, kitokia nei tikėtina;
- varžybose, kuriose tas pats daugiklis skaičiuojamas pagal diapazoną **ir pagal režimą** (IOTA: CW ir SSB), jei nuoroda užmegzta viename režime, bet ne kitame, parodoma, pavyzdžiui, «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 užmegzta CW 20 m, trūksta SSB): metas paprašyti QSY į telefoniją arba tai prisiminti, kai stotis pereis į SSB.

### Komandos šaukinio lauke

Įrašykite ir paspauskite Enter:

| Rašote | Kas įvyksta |
|---|---|
| dažnis kHz (pvz., `14025.3`) | QSY į tą dažnį |
| dažnis mažesnis nei 1000 (pvz., `025.3`) | QSY tame pačiame diapazone: išlaikomi dabartiniai MHz |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | režimo pakeitimas |

### Pakartotiniai, daugikliai ir rezultatas

Rezultatas perskaičiuojamas savaime po kiekvieno QSO, pakeitimo ar ištrynimo. Pakartotiniai lieka žurnale su «(dupe)» ir verti nulio.

**/MM stotys CQ WW varžybose (CW, SSB ir RTTY).** Jūrinės mobiliosios stotys neturi šalies: jos galioja tik kaip zonos daugiklis, niekada kaip šalis, be įspėjimų. Zona yra ta, kurią gaunate (namų šaukinio zona nesiūloma ir nelyginama su cty.dat); taškai skaičiuojami pagal tos zonos žemyną (I2XYZ/MM 15 zonoje italui vertas 1 taško, ne nulio kaip ta pati šalis). Zonos, esančios dviejuose žemynuose (20, 28, 40), ir /MM be zonos laikomos kitu žemynu. WPX varžybose /MM nekeičia prefikso. Siunčiamas eilės numeris yra didžiausias jau išsiųstas + 1, todėl po ištrynimo jis nesikartoja. Ar jis bendras, ar kiekviename diapazone prasideda nuo 001, nusprendžia varžybų nuostatai (IARU R1 VHF/UHF/µW ir beveik visos VHF varžybos su km: pagal diapazoną; Field Day di Ferragosto: bendras): pasirinkimą galima perskaityti **Impostazioni › Dati e categoria di questo contest** (Nustatymai › Šių varžybų duomenys ir kategorija), eilutėje «Progressivo» (Eilės numeris).

### Žurnalo taisymas

| Veiksmas | Kaip |
|---|---|
| QSO keitimas | dukart spustelėti eilutę arba **Modifica › Modifica QSO selezionato (o l'ultimo)** (Taisa › Keisti pažymėtą (arba paskutinį) QSO) |
| QSO ištrynimas | Del ant eilutės arba **Modifica › Cancella QSO selezionato** (Taisa › Ištrinti pažymėtą QSO) |
| Paskutinio pakeitimo atšaukimas | **Ctrl+Shift+Z** arba **Modifica › Annulla ultima modifica al log** (Taisa › Atšaukti paskutinį žurnalo pakeitimą) |
| Įvedimo eilutės išvalymas | **Alt+W** |

Langas **Modifica QSO** (QSO keitimas):

| Laukelis | Ką daro |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (UTC laikas) | QSO laikas |
| Frequenza (kHz) (Dažnis) | diapazonas perskaičiuojamas pagal dažnį |
| Modo (Režimas) | QSO režimas |
| Nominativo (Šaukinys) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Priimta: RST, Priimta: Lokatorius, …) | po lauką kiekvienam varžybų kontrolinio numerio elementui (kaip atskiri ADIF laukai: RST_RCVD, SRX, GRIDSQUARE…); jei QSO turi papildomų reikšmių, atsiranda **Ricevuto: altro** (Priimta: kita) |
| RST inviato (Išsiųstas RST) | jei jį pakeisite neliesdami išsiųsto kontrolinio numerio, kontrolinis numeris taip pat atsinaujins (RST_SENT ADIF faile) |
| Progressivo inviato (Išsiųstas eilės numeris) | jei pakeičiate numerį ir neliečiate išsiųsto kontrolinio numerio, atnaujinamas ir kontrolinis numeris |
| Scambio inviato (Išsiųstas kontrolinis numeris) | taip, kaip rodoma Cabrillo (pvz., 599 015) |

Keičiama kopija: QSO žurnale pasikeičia tik paspaudus OK. Atšaukimas galioja įrašams, pakeitimams ir ištrynimams, atliktiems nuo žurnalo atidarymo. **Non contare (X-QSO)** (Neskaičiuoti): žymimasis langelis redagavimo lange (dešinysis klavišas ant eilutės) arba meniu Modifica punktas palieka QSO žurnale su 0 taškų ir be daugiklių; eilutė rodo «(non conta)», o Cabrillo faile ji išvedama kaip `X-QSO:`, todėl korespondentas netampa «nėra žurnale». Su stotimi galima dirbti dar kartą. Importuoto Cabrillo `X-QSO:` eilutės taip pat neskaičiuojamos. EDI failuose, kuriuose X-QSO nėra, QSO išvedamas su 0 taškų.

### Veiklos valandos ir pertraukos (Ctrl+O)

Daugelis nuostatų riboja vieno operatoriaus veiklos valandas: CQ WPX 36 val. iš 48, WAE 36 iš 48, ARRL 10 m 36 iš 48, Sweepstakes 24 iš 30 (visoms stotims), ARRL RTTY Roundup 24 iš 30 su ne daugiau kaip dviem pertraukomis, NAQP 10 iš 12, IOTA 12 iš 24 12 valandų kategorijoje, CQ WW ir WPX «Classic» 24 iš 48, VHF «6 valandos» ne daugiau kaip dviem laikotarpiais. CQ WW, ARRL DX ir IARU HF apribojimų neturi. **Visualizza › Ore di attività e pause** (Rodinys › Veiklos valandos ir pertraukos) (Ctrl+O) rodo kategorijai, pasirinktai *Dati e categoria di questo contest* (Šių varžybų duomenys ir kategorija):

- taisykles: didžiausią valandų skaičių, mažiausią pertrauką, didžiausią pertraukų ar laikotarpių skaičių, 10 minučių taisyklę ir diapazono keitimus per valandą multi kategorijose, su šaltiniu nuostatuose (dar nepatvirtinti apribojimai pažymėti kaip laikini);
- dideliais skaičiais išnaudotas valandas, likusias (žalia, oranžinė mažiau nei 30 minučių, raudona, kai baigėsi), vykstančią pertrauką ir kiek pertraukos dar turite padaryti, kad ištemptumėte iki pabaigos;
- varžybų laiko juostą: veikla mėlyna, galiojančios pertraukos žalios, per trumpi tarpai (skaičiuojami kaip veikla) oranžiniai, deklaruotos pertraukos virš juostos, «dabar» raudona;
- atkarpų be QSO sąrašą: kurios laikomos pertrauka, o kurios ne;
- patarimus: kada baigsis valandos, jei dirbsite nesustodami, kiek pertraukų liko, paros valandas, kuriomis iki šiol buvo mažiausiai QSO (geriausios sustoti).

**Kaip skaičiuojama.** Kaip daro žurnalų tikrintuvai, kiekviena minutė su bent vienu QSO (arba QTC per WAE) yra veikla; minučių be QSO seka yra galiojanti pertrauka tik tada, kai pasiekia mažiausią trukmę, kitaip skaičiuojama kaip veikla. Todėl tarp dviejų QSO palikite viena minute daugiau nei minimumas: 60 minučių pertraukai po QSO 12:00 kitas 13:01 ar vėliau (12:00 → 13:00 palieka tik 59 laisvas minutes). Laikas iki pirmojo QSO ir po paskutiniojo yra pertrauka; Stew Perry varžybose ir šios minutės laikomos veikla, jei tarpas trumpesnis nei 30 minučių. ARRL RTTY Roundup galioja tik dvi ilgiausios pertraukos. Jei viršijate ribą, programa nurodo, nuo kurios valandos ir kiek QSO gali būti neįskaityta (daugelis nuostatų skaičiuoja tik pirmąsias valandas). Tai tik įspėjimas: galite toliau įrašinėti, o papildomi QSO lieka žurnale ir rezultate (taip pat Sweepstakes, 24 valandos iš 30): sprendžia žurnalų tikrintuvas.

**Classic rezultatas.** Jei kategorijoje yra papildoma kategorija CLASSIC (CQ WW, CQ WPX), po rezultatu pasirodo «Classic (prime 24 h di attività)» (Classic (pirmosios 24 veiklos valandos)) su tik pirmųjų 24 veiklos valandų rezultatu, skaičiuojant kaip aukščiau su bent 60 minučių pertraukomis: nuostatuose sakoma, kad jei žurnale jų daugiau, skaičiuojamos tik pirmosios 24. Jei jas viršijote, eilutė nurodo, nuo kurios valandos QSO neįskaitomi į Classic; įprastinis rezultatas lieka viso žurnalo. Ta pati eilutė yra santraukoje ir nuostatų patikroje.

**FT4 Field Day, 12 valandų kategorijos.** Lauke «Laikas» pasirinkite 12-HOURS: programa pati įskaito 12 UTC valandų, davusių daugiausia taškų, net jei jos ne iš eilės; šalia rezultato matyti, pavyzdžiui, «(12/20 h)».

**Deklaruotos pertraukos.** «Inizio pausa» (Pertraukos pradžia) ir «Fine pausa» (Pertraukos pabaiga) pažymi dabar daromą pertrauką; «Aggiungi pausa…» (Pridėti pertrauką…) įrašo ją rankiniu būdu (`gg/mm hh:mm - gg/mm hh:mm`, arba tik `hh:mm - hh:mm`, su pastaba po kabliataškio). Programa nurodo, ar ji galioja, ar per trumpa, ar joje yra QSO. Visada skaičiuojamos žurnalo minutės be QSO: deklaruoti pertrauką reikia tam, kad ją sektumėte. Varžybų pradžia nustatoma iš nuostatų ir pirmojo QSO; su «Cambia inizio…» (Keisti pradžią…) ją pasirenkate patys. **Bandomieji QSO.** Pradžios valandą, jei žurnale yra nedaug QSO (ne daugiau kaip 30), padarytų per tris ankstesnes valandas, programa klausia, ar juos archyvuoti ir pradėti iš naujo nuo 001; visa žurnalo kopija lieka žurnalų aplanke, faile `.prova-….yalog`. Langas neperima fokusavimo, todėl galite rašyti toliau. Jei nuostatuose laikas nenurodytas, klausimas pasirodo tik pasirinkus jį su «Cambia inizio…».

**CQ Bande Basse Italia, 160 m.** Nuostatai leidžia daugiausia 10 minučių nuo pirmojo QSO 160 m diapazone, paskui 10 minučių pertrauką; QSO kitame diapazone užbaigia seansą. Šalia laikrodžio rodomas atgalinis skaičiavimas («160 m: iki 18:42» arba «160 m: pertrauka iki 18:53») su įspėjimu likus 2 minutėms iki pabaigos. QSO per pertrauką galima įrašyti, bet programa įspėja. Gautas MDXC numeris rašomas trečiame lauke: jis vertas 10 taškų (20 už IQ ir IY).

Kai lieka 30 ir 10 veiklos minučių ir kai jos baigiasi, apatinėje juostoje pasirodo įspėjimas (išjungiamas tame pačiame lange).

**Laikrodis.** Paleidžiant programa paklausia laiko NTP serverio (pool.ntp.org, paskui time.google.com) ir įspėja, jei kompiuterio laikrodis klysta daugiau nei 2 sekundėmis, nurodydama kiek: jį reikia pataisyti Windows prieš varžybas, nes QSO laikas imamas iš kompiuterio. Kompiuterio laikas nekeičiamas. Patikrinimas išjungiamas arba tuoj pat pakartojamas veiklos valandų lange; jei nėra tinklo arba UDP 123 prievadas uždarytas, nieko neįvyksta.

### Nuostatų patikra ir peržiūrėtini QSO

**File › Verifica del regolamento** (Failas › Nuostatų patikra) patikrina žurnalą prieš siuntimą: kategoriją, kontroliniame numeryje siunčiamą galią, viršijančią kategorijos maksimumą (ARRL DX už W/VE ribų: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Siunčiama galia 1000 W, kategorija LOW (maks. 100 W))), neleistinus ar už segmento ribų QSO, veiklos valandas ir pertraukas, Classic rezultatą, jei deklaruotas, 10 minučių taisyklę ir diapazonų keitimus multi kategorijose, nedidėjančius eilės numerius, kur ir kada siųsti žurnalą. Po juo pateikiamas **QSO da rivedere** (peržiūrėtini QSO) sąrašas, po vieną eilutėje su priežastimi:

- šaukinys, kurio nėra MASTER.SCP (/P, /MM ir panašiems galioja ir namų šaukinys): «unico, non in MASTER.SCP» (unikalus, nėra MASTER.SCP), jei jį užmezgėte tik kartą, kitaip – kiek kartų;
- neįkėlus MASTER.SCP – visi unikalūs šaukiniai;
- CQ ar ITU zona, kitokia nei tikėtasi: iš call history arba iš cty.dat šalyse, turinčiose tik vieną zoną (JAV, Kanadai, Azijos Rusijai, Australijai, Brazilijai ir kitoms kelių zonų šalims – tik iš call history). CQ WW /MM stotys nelyginamos.
- VHF varžybos: atstumas, viršijantis tikėtiną diapazono ir režimo maksimumą, «spesso un locatore copiato male» (dažnai neteisingai nurašytas lokatorius). Maksimumai telefonijoje ir CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 ir 9 cm 1000, 6 ir 3 cm 900, 24 GHz 600, milimetrinės bangos 400–200; su FT8/FT4 ir meteorų sklaida (MSK144, JT6M, FSK441) šiek tiek daugiau (2 m: 2500 ir 2400 km). 6 m (Es, F2) netikrinami.
- ARRL 160 m: ARRL/RAC sekcija, nesutampanti su šaukinio sritimi (pvz., W1ABC, perduodantis STX; KH6 = PAC, KL7 = AK, KP4 = PR arba VI, VE3 = ONE/ONN/ONS/GH). QSO metu tas pats įspėjimas pasirodo po laukais («— accettata come scritta» (priimta kaip parašyta)), o QSO įrašomas toks, koks yra: JAV galima dirbti už savo srities ribų, nešiojamasis «W1ABC/5» priskiriamas 5 sričiai.
- už sąrašo ribų priimta reikšmė (pvz., «sezione QQQ non in elenco» (sekcijos QQQ nėra sąraše) UBA varžybose arba SP DX RTTY powiatas, kurio nėra oficialiame sąraše).
- zona, provincija, sekcija, sala ar lokatorius, besiskiriantys nuo tų, kuriuos ta pati stotis siuntė kituose QSO: «Zona 04, negli altri QSO 05» (zona 04, kituose QSO 05);
- tik vieną kartą dirbtas šaukinys, beveik toks pat kaip kelis kartus susisiektas: «simile a K5ZD, collegato 3 volte» (panašus į K5ZD, ryšių: 3).

**ARRL 10 m, mišrus kontrolinis numeris.** W/VE ir XE (taip pat KH6 ir KL7) perduoda valstiją ar provinciją, DX – eilės numerį. Jei DX perduoda santrumpą arba W/VE/XE – skaičių, QSO įrašomas taip, kaip parašyta, su neblokuojančiu įspėjimu po laukais («… — accettato come scritto» (priimta kaip parašyta)); nuostatų patikra nurodo, kiek tokių yra. QSO vertas savo taškų; skaičius vietoj valstijos daugiklio neduoda, o DX daugiklis vis tiek nustatomas iš šaukinio.

**Dukart spustelėjus** eilutę atidaromas **Modifica QSO** (QSO redagavimas); po OK sąrašas atnaujinamas. Teisingi šaukiniai lieka tokie, kokie yra: sąrašas skirtas juos dar kartą patikrinti, jis nieko nepašalina.

WAE varžybose toliau pateikiamas **QTC da rivedere** (peržiūrėtini QTC) sąrašas, po eilutę serijai: laikas už varžybų laikotarpio ribų; priimtos eilutės šaukinys, kurio nėra MASTER.SCP (jei įkeltas); nepilna serija (mažiau eilučių nei nurodyta «n/m») arba eilutė be laiko, šaukinio ar numerio; savų serijų numeracija praleista, pakartota ar atgal, ir tos pačios stoties serija gauta du kartus; daugiau nei 10 QTC su ta pačia stotimi; QSO, praneštas pačiai stočiai; neleistinos krypties QTC (EU-EU arba DX-DX CW/SSB režime).

## 6. Makrokomandos F1–F12

Klavišai F1–F12 (arba mygtukai įvedimo eilutės dešinėje) siunčia dabartinio režimo makrokomandą: CW, RTTY (taip pat PSK ir kitų skaitmeninių režimų) arba balso pranešimą SSB, FM ir AM režimuose. Ant mygtuko rodoma makrokomandos etiketė.

**Dešinysis spustelėjimas ant mygtuko**: atsidaro **Macro e messaggi vocali** (Makrokomandos ir balso pranešimai) būtent ties to klavišo ir to režimo lauku.

### Numatytosios makrokomandos

| Klavišas | CW | RTTY | SSB (etiketė) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Kontrolinis numeris) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (Mano šaukinys) |
| F5 | `!` | `!` | Suo call (Jo šaukinys) |
| F6 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F7 | `?` | `AGN?` | ? |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

### Kintamieji

| Kintamasis | Pakeičiamas į |
|---|---|
| `*` arba `{MYCALL}` | jūsų šaukinį |
| `!` arba `{CALL}` | šaukinį lauke |
| `#` arba `{NR}` | siunčiamą eilės numerį (3 skaitmenys) |
| `{EXCH}` | siunčiamą kontrolinį numerį pagal varžybas |
| `{LOC}` | jūsų lokatorių |
| `{WIPE}` | nesiunčia: išvalo įvedimo eilutę |
| `{SPOT}` | nesiunčia: į klasterį siunčia lauke esančio šaukinio spotą dabartiniu dažniu |
| `{LOG}` | įrašo QSO po pranešimo, CW, RTTY ir telefonijoje. Jei kontrolinis numeris nepilnas, nesiunčia ir įspėja; jei šaukinio laukas tuščias, tik išsiunčia pranešimą |
| `<` ir `>` (tik CW) | greitis +2 arba −2 WPM nuo tos vietos; pranešimo pabaigoje grįžtama prie ankstesnio |
| `{CR}` (tik RTTY) | nauja eilutė toje vietoje |

CW režime 599 visada virsta 5NN; eilės numeryje nuliai ir devynetai trumpinami pagal **Numeri tagliati in CW** (Sutrumpinti skaičiai CW; 15 skyrius). Zonos ir kiti laukai visada lieka skaitmenimis: CQ WW siunčiama «5NN 15», net kai QSO eilės numeris yra tas pats skaičius kaip zona. ARRL DX už W/VE ribų galia siunčiama tiksliai taip, kaip ją parašote stoties duomenų lauke *Potenza (W)* (Galia (W)) («5NN 100», «5NN 1000»): jokių automatinių 1K ar KW ir jokių sutrumpintų skaičių; jei norite «KW» ar «1TT», įrašykite juos į makrokomandas.

Numatytosiose makrokomandose `{LOG}` nėra: norėdami jį naudoti, įrašykite atsisveikinimo pranešimo gale, pavyzdžiui, F3 = `TU * {LOG}`. Kai ESM įjungtas, QSO vis tiek įrašomas tik vieną kartą.

### Automatinė nauja eilutė RTTY

Makrokomandų lango RTTY skiltyje yra **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Automatinė nauja eilutė — nauja eilutė prieš ir po kiekvienos RTTY makrokomandos, rekomenduojama), įjungta pagal numatytuosius nustatymus. Kiekviena makrokomanda prasideda naujoje eilutėje ir baigiasi nauja eilute, kaip MMTTY ir varžybų programose: priimantysis kiekvieną perdavimą mato atskiroje eilutėje. Išjungus siunčiamas tik tekstas ir po jo tarpas.

### N1MM makrokomandų importas

**File › Importa › Macro N1MM (.mc)…** (Failas › Importuoti › N1MM makrokomandos (.mc)…) nuskaito vieną ar daugiau `.mc` failų. Naudojami pirmosios skilties (RUN) klavišai F1–F12; po jų einančios S&P makrokomandos nenuskaitomos. Grupė nustatoma taip: failas su WAV arba «SSB» pavadinime → balso pranešimai; «Digi» arba «RTTY» pavadinime arba `{TX}` tekste → RTTY; kitu atveju CW. N1MM kintamieji konvertuojami (`{SENTRST}` → 599, `#` → `{NR}`); YA-CONTEST nežinomi kintamieji pašalinami.

## 7. CW

### Siuntimas

Manipuliatorius pasirenkamas **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Nustatymai › Transiveris, manipuliatorius ir garsas › CW manipuliavimas):

| Pasirinkimas | Kaip siunčia |
|---|---|
| none | be manipuliatoriaus |
| winkeyer | WinKeyer pasirinktame prievade; greitis, svoris ir PTT laikai imami iš YA-CONTEST |
| dtr / rts | nuosekliojo prievado DTR arba RTS linija (ir tas pats prievadas kaip CAT, su vidiniu tiltu) |
| audio | CW tonas į transiverio garso įėjimą; transiveris lieka USB/AM/FM režime |
| cat | CW generuoja transiveris per CAT, jei leidžia Hamlib |

Naudojant DTR/RTS, jei PTT naudoja tą pačią liniją kaip manipuliatorius, atskiras PTT nenaudojamas.

**Greitis.** PgUp / PgDn: ±2 WPM, iš karto ir manipuliatoriuje (nuo 10 iki 60 WPM). Greitis išsaugomas. Makrokomandose `<` ir `>` jį pakeičia daliai teksto.

**CW per CAT.** YA-CONTEST greitis perduodamas ir transiverio manipuliatoriui, jei jis priima komandą; kitaip lieka transiveryje nustatytas greitis. **Yaesu** (pvz., FTDX10, FT-891) siunčia tik ištisus žodžius: tai, ką rašote CW klaviatūroje, išeina paspaudus tarpą arba po trumpos pauzės, ir kiekvienas žodis laukia ankstesnio pabaigos. Icom, Kenwood ir Elecraft priima ir po vieną raidę. **CW klaviatūra per CAT** (Nustatymai › Transiveris, manipuliatorius ir garsas) nustato: automatiškai, po vieną raidę, ištisais žodžiais. Jei kas neveikia, įjunkite **Išsamus žurnalas**: failas `dettaglio.log` diagnostikos aplanke parodo, kas išsiųsta, kada ir su kokia klaida.

**Svoris.** **Peso del CW** (CW svoris): 50 = normalus (brūkšnys = 3 taškai), didesnis = sunkesni ženklai, nuo 25 iki 75. Galioja DTR/RTS, WinKeyer ir audio.

**Esc** iš karto sustabdo siuntimą, kad ir kur būtų fokusas.

Siunčiamas tekstas raudonai rodomas skydelyje **Testo ricevuto** (Priimtas tekstas), naujoje eilutėje, **simbolis po simbolio, kai išeina** (su WinKeyer ir su manipuliatoriumi per DTR/RTS; su CW per CAT – visas pradžioje), kai skydelis matomas (CW su įjungtu dekoderiu). Nutraukę su **Esc** matote, kiek buvo išsiųsta.

### CW klaviatūra (Ctrl+K arba Alt+K)

Tik CW režime. **Ctrl+K** arba **Alt+K** atidaro mažą langą **Tastiera CW** (CW klaviatūra):

- atidarant įjungiamas PTT (po kelių operatorių ir stiprintuvo patikros);
- kiekvienas įvestas simbolis išsiunčiamas iš karto (Yaesu su CW per CAT – kiekvienas žodis); ištrynimas neatšaukia jau išsiųsto;
- **Enter** arba dar kartą **Ctrl+K** / **Alt+K** uždaro langą po paskutinio eilėje esančio simbolio ir išjungia PTT;
- **Esc** iš karto sustabdo siuntimą ir uždaro, net kai laukiama paskutinio žodžio;
- išsiųstas tekstas raudonai rodomas Testo ricevuto, kai išeina.

RTTY režime **Ctrl+K** / **Alt+K** perkelia žymeklį į laisvo teksto skydelį (žr. RTTY skyrių).

Reikia sukonfigūruoto CW manipuliatoriaus; kitame režime programa praneša «Tastiera CW: passa prima in CW» (CW klaviatūra: pirmiausia perjunkite į CW).

### Priėmimas: dekoderis ir krioklys

Kai įjungtas **Decodificatore CW** (CW dekoderis; numatytasis), CW režime skydelis **Testo ricevuto** (Priimtas tekstas) rodo tekstą, dekoduotą iš transiverio garso įėjimo, o virš jo – **horizontalų krioklį**. Dekoderis kilęs iš IZ0JNY CWKey.

- Dekoderis užsifiksuoja ant signalo iš transiverio nuskaityto CW filtro ribose (jei transiveris jo nepraneša, naudojamas įrašytasis lauke **Filtro CW della radio** (Transiverio CW filtras), numatytasis 500 Hz) aplink **Pitch CW** (numatytasis 600 Hz) ir jį seka.
- **DeepCW** (e04 neuroninis tinklas, perkėlė IZ0JNY) daug geriau priima silpnus ir QSB paveiktus signalus, tekstas vėluoja apie 2 sekundes; greitis ir užsifiksavimas lieka klasikinio dekoderio. Windows 7 pakete jo nėra.
- Skydelio būsenos eilutė rodo greitį (su «~», kol neužsifiksuota), dekoduojamą dažnį, pitch, SNR ir ar įjungtas DeepCW.

**CW krioklys.** Laikas bėga iš kairės į dešinę (dabartis dešinėje), dažnis – vertikaliai. Dekoduojamo signalo juosta paryškinta, o po ja rodomos dekoduotos raidės, sulygiuotos su ženklais.

| Pelė | Poveikis |
|---|---|
| spustelėjimas ant pėdsako | prijungus radiją, radija persiderina į signalą, kuris atsiduria ties pitch (nulinis mušimas); be radijos dekoderis persikelia į tą dažnį |
| dešinysis spustelėjimas ant pėdsako | split: siuntimo dažnis pereina į spustelėtą signalą, priėmimas lieka, kur buvo; dešinysis spustelėjimas ant pitch linijos = split išjungtas |
| ratukas | matomos sekundės (nuo 3 iki 20): mažiau sekundžių = slenka greičiau, ženklai platesni |
| Ctrl + ratukas | intensyvumas |
| Shift + ratukas | stiprių signalų baltumas: ties 0 skalė baigiasi žalia |

Išskleidžiamasis meniu skydelio pavadinime pasirenka matomas sekundes: 3, 5, 8, 10, 15, 20 s (numatytasis 10); pasirinkimas išsaugomas.

Dekoduotas tekstas laiko nerodo; su UTC laiku jis įrašomas į failą `log/decodifica_AAAAMMGG.txt`.

**Šaukiniai iš dekoderio.** Programa skaito dekoduotą tekstą ir iš jo išgauna šaukinį net tada, kai jis ateina «suklijuotas», kaip būna su tikrais signalais: tekste «CQCQW3RJ W3R J W3RJ» ji atskiria priekyje prilipusį CQ, vėl sujungia suskaidytas dalis («W3R J» → W3RJ) ir palieka dažniausiai pasikartojusią formą. Šaukinys galioja, jei atėjo du kartus arba po CQ, TEST, DE ar QRZ; MASTER.SCP, call history ir žurnalas jį patvirtina (duomenų bazėms nežinomas šaukinys turi būti ir pakartotas, ir po CQ). Atpažintas šaukinys priimtame tekste tampa **žalias** (spustelėjus «CQCQW3RJ», į lauką įrašomas W3RJ), po lauku ir check partial viršuje parodoma **«Dal decodificatore: W3RJ (CQ)»** (Iš dekoderio) (spustelėjimas = į lauką), o band map jo dažnyje atsiranda **SKM** spotas. **S&P** režime, jei šaukinio laukas tuščias, šaukinys įrašomas pats (laukas **Nominativo dal decodificatore** (Šaukinys iš dekoderio), numatytai įjungtas; niekada pakartotiniam); **RUN** režime laukas neliečiamas: užtenka vieno spustelėjimo. Po didesnio nei 150 Hz QSY pradedama iš naujo.

**Garso skimeris (imtuvo praleidžiamoji juosta).** Kai laukas įjungtas (numatytai), tas pats radijo garsas taip pat siunčiamas skimeriui, kuris **vienu metu dekoduoja visus CW filtro viduje** (nuo 200 iki 3200 Hz tono, iki 8 signalų, pirmiausia stipriausius, net nutolusius tik 70 Hz), ne tik esantį ties pitch. Šaukiniai, kurie kviečia **CQ arba TEST** (pvz., «CQ IZ0JNY», «TEST IZ0JNY») arba kartojasi, patenka į band map kaip **SKM** spotai (žydras rombas, «SKM nn wpm»), tikruoju dažniu: dial + (tonas − pitch), CW-R režime atvirkščiai. Kad matytumėte daugiau, verta naudoti platų filtrą (2,4–3 kHz): numatytasis CW režimo filtras yra 600 Hz, jis praplatinamas su Ctrl+Shift+F arba nustatymuose (10 skyrius); siuntimo metu skimeris neklauso, o po kiekvieno QSY pradeda iš naujo. Skydelio būsenos eilutė rodo, kiek kanalų atidaryta ir kiek spotų jis pateikė. Jis gerai susidoroja su švariais signalais nuo maždaug 5 dB virš triukšmo 500 Hz juostoje (apie 10 dB jo 31 Hz kanale), net esant 38 WPM; esant QRM, stipriam QSB ar netolygiam rankiniam manipuliavimui jis gali prarasti ar supainioti ženklus, todėl galioja tik tai, kas kartojasi arba eina po CQ/TEST.

**MASTER.SCP ir call history valdomas dekodavimas.** Kai laukas įjungtas (numatytai; Impostazioni › Radio, keyer e audio (Nustatymai › Transiveris, manipuliatorius ir garsas), galioja CW ir RTTY), dekoderio ir skimerių šaukiniai lyginami su tais, kuriuos tikimasi išgirsti: MASTER.SCP/Master.dta, call history, jau žurnale esantys šaukiniai ir esantys band map (pastarieji du sveria daugiau). Lyginant atsižvelgiama į tipines režimo klaidas: CW – sukeisti, prarasti ar pertekliniai taškai ir brūkšniai (E↔T, S↔H, H↔5), klaidinga E ar T priekyje ar gale, suskilęs ženklas arba du susilieję (W → AT), neatpažintas ženklas «*»; RTTY – prarastas raidžių/skaitmenų perjungimas (DLQABC → DL1ABC) ir klaidingi kodo bitai; abiem atvejais dėl prarasto tarpo suklijuoti žodžiai («DL1ABCTEST»). Kelios to paties šaukinio kopijos su skirtingomis klaidomis sumuojamos. Taisyklės: perskaitytas šaukinys, kuris jau yra sąraše, **nekeičiamas**, nebent yra daug stipresnių įrodymų; tinkamos formos šaukinys, kurio nėra jokiame sąraše (**nauja stotis**), lieka toks, koks yra, su **«?»**, ir taisomas tik tada, kai kandidatas jau yra žurnale arba band map; tekstas, kuris nėra šaukinys («TDL1ABC», «W*WP»), taisomas tik tada, kai kandidatas aiškiai labiausiai tikėtinas. **Priimtas tekstas niekada neperrašomas**: skydelyje lieka dekoduotas tekstas; pasiūlymas «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» (Iš dekoderio: DL1ABC (CQ · perskaityta TDL1ABC)) šalia rodo perskaitytą tekstą; **neaiškus** šaukinys rodomas su **«?»** ir blankesnis, o S&P režime pats patenka į lauką tik tada, kai keletą kartų atėjo vienodas be pataisymų (nauja stotis), niekada, jei tai neaiškus pataisymas; band map neaiškus SKM spotas rodomas kursyvu su «?» ir «forse …» (galbūt …, labiausiai tikėtina alternatyva), pataisytas spotas komentare nurodo «letto …» (perskaityta …). RTTY režime šaukiniai, kviečiami po CQ/TEST/DE/QRZ arba kartojami (taip pat Repeat Match { } žodžiuose), paryškinami ir pasiūlomi kaip CW, bet laukas pats neužpildomas. Varžybose, kurios draudžia duomenų bazes (pvz., WRTC), naudojami tik žurnalo šaukiniai. Matavimai bandymų stende (`YaBench calls`, sintetinis garsas su tikrais MASTER.SCP šaukiniais, vienas iš penkių pašalintas iš sąrašo kaip nauja stotis): teisingi šaukiniai CW nuo 52 iki 55 % (58 % su band map), RTTY su DeepRTTY nuo 66 iki 68 % (73 % su band map; esant −12 dB nuo 24 iki 34 %, 48 % su band map), nė vienas teisingas šaukinys nepakeistas klaidingu ir nė viena nauja stotis nesugadinta; išsamiau tools/bench/README.md.

## 8. RTTY

### Siuntimas

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Nustatymai › Transiveris, manipuliatorius ir garsas › RTTY siuntimas):

| Pasirinkimas | Kaip siunčia |
|---|---|
| afsk | garso tonai (mark ir space) į transiverį iš garso plokštės, LAN garso arba TCI |
| fsk-dtr | FSK nuosekliojo prievado DTR linijoje |
| fsk-rts | FSK RTS linijoje |
| fsk-uart | FSK iš nuosekliojo prievado 45,45 bodo greičiu |

**Tono mark** (Mark tonas; numatytasis 2125 Hz; seniems transiveriams galima naudoti 1275) ir **Shift** (numatytasis 170 Hz) galioja AFSK siuntimui ir priėmimui. Juos galima keisti ir RTTY stulpelyje (žemiau, «Priėmimas»). Hamlib nepateikia transiverio mark tono: FSK atveju čia įrašykite tą pačią reikšmę kaip transiverio meniu.

**FSK per DTR/RTS ir bendras prievadas.** FSK prievadas yra tas, kuris pasirinktas lauke **Porta FSK** (FSK prievadas); jei jis tuščias – linijinio PTT prievadas, kitu atveju CW per DTR/RTS prievadas (pvz., sąsaja COM2), kitu atveju CAT prievadas. Taip FSK, CW ir PTT gali būti tame pačiame prievade. Jei pasirinktas FSK, bet linija ar prievadas nepasiekiami, programa **nesiunčia** ir apie tai praneša: kai transiveris RTTY režime, AFSK garsas duotų tik mark.

**Ritardo PTT → RTTY** (PTT → RTTY delsa; numatytasis 150 ms): prieš pirmąjį simbolį. AFSK režime siunčiamas mark tonas, FSK režime PTT lieka įjungtas ant mark; priimantysis užsifiksuoja ir nepraranda pirmųjų raidžių.

Siunčiamas tekstas raudonai rodomas skydelyje **Testo ricevuto** (Priimtas tekstas), naujoje eilutėje, **kai išeina**: FSK režime simbolis po simbolio, kaip jį siunčia manipuliatorius, AFSK režime pagal siuntimo laikus (PTT delsos, mark tonas, apie 165 ms vienam simboliui esant 45,45 bodo). Su **Esc** aidas sustoja ten, kur sustojo siuntimas. Faile `decodifica_AAAAMMGG.txt` jis pažymimas `[TX]`.

### RTTY laisvas tekstas

Po priimtu tekstu, tik RTTY režime, yra 2–3 eilučių skydelis laisvam tekstui rašyti, kaip MMTTY siuntimo langas (mažuose ekranuose tik viena):

| Klavišas | Ką daro |
|---|---|
| Enter arba raudonas mygtukas **TX** skydelyje | išsiunčia parašytą tekstą (su nauja eilute prieš ir po, jei RTTY makrokomandų laukelis įjungtas) ir išvalo skydelį |
| Shift+Enter | nauja eilutė skydelyje, nesiunčiant |
| Esc | išvalo skydelį |
| Ctrl+K, Alt+K | RTTY režime perkelia žymeklį į skydelį |

**Siųsti rašant** (nebūtina, makrokomandų langas, RTTY dalis): PTT įsijungia su pirmuoju simboliu ir raidės išeina iš karto, nelaukiant Enter. **Enter** (arba **TX**) baigia po paskutinės raidės, **Esc** sustabdo viską; po 20 sekundžių be rašymo siuntimas baigiasi pats. Ištrynimas neatšaukia jau išsiųsto. FSK režimu, kai nerašote, siunčiami tuščiosios eigos simboliai, išlaikantys priimančiojo sinchronizaciją; AFSK režimu tekstas siunčiamas grupėmis ir per pauzes tono nėra.

### Priėmimas

RTTY režime skydelis **Testo ricevuto** (Priimtas tekstas) kairėje rodo OK2ZAW IonoTTY variklio tekstą, o dešinėje – **stulpelį** su spektru ir **vertikaliu kriokliu**, **derinimo kryžiumi**, RTTY nustatymais ir **transiverio derinimo** valdikliais (po kryžiumi arba šalia jo, jei skydelis žemas). Būsenos eilutė yra pavadinime.

| Valdiklis | Ką daro |
|---|---|
| būsenos eilutė | shift, poros centras (su AFC poslinkiu), SNR, užsifiksuota / ieško, invertuota, išjungtas tonas |
| decoder: C (DeepRTTY) / A / B | kuris dekoderis rodomas; pasirinkimas išsaugomas tarp paleidimų (numatytasis C) |
| AFC | dekoderis seka poros centrą ±60 Hz ribose (išjungus: ±20 Hz). Numatytasis įjungtas |
| ATC | išlygina abu tonus: selektyvusis fadingas (dingstantis tonas) nesukelia simbolių praradimo. Numatytasis įjungtas |
| { } | Repeat Match įjungtas arba išjungtas. Numatytasis įjungtas |
| mark / shift | tonai Hz: įrašomi ir patvirtinami Enter klavišu arba keičiami rodyklėmis aukštyn/žemyn ir ratuku (±5 Hz). Dekoderis, krioklys, kryžius ir transiverio filtras prisitaiko prie jų |
| filtras (pvz., 250 Hz) | iš transiverio nuskaitytas plotis; spustelėjimas = siauras / platus |
| Altre… (Kiti…) | atidaro Impostazioni › Radio, keyer e audio (Nustatymai › Transiveris, manipuliatorius ir garsas) |

AFC, ATC, { }, mark ir shift įsigalioja iš karto ir išsaugomi.

**Derinimo kryžius.** Kaip MMTTY XY scope: mark piešia horizontalią elipsę (M), space – vertikalią (S). Tiksliai suderinus abi elipsės yra tiesios ir sudaro kryžių; jei jos pasvyra ir sutrumpėja, signalas nesuderintas; jei viena dingsta, shift yra kitoks arba to tono nėra. Kryžius naudoja nustatytus tonus, o ne tuos, kuriuos seka AFC, todėl matyti, kiek dar trūksta.

**Transiverio derinimas.** Tiems, kurie transiverį valdo per atstumą ir neturi prieš save derinimo rankenėlės: **−** ir **+** perderina transiverį 1 kHz, 100 Hz arba 10 Hz žingsniu (laikant nuspaudus derinama toliau), pelės ratukas virš skydelio – 10 Hz (su Shift 100 Hz); RIT eilutė perderina tik priėmimą 10 Hz žingsniu, o spustelėjus «RIT» jis nustatomas į nulį. **Centra** (Centruoti) perderina transiverį tol, kol sekamas RTTY signalas atsiduria ties nustatytais tonais. Visuose režimuose ratukas veikia ir ant viršuje rodomo dažnio: keičiasi po pele esantis skaitmuo. Siuntimo metu transiveris neperderinamas. Jei skydelis per mažas, mygtukai nerodomi ir lieka ratukas ant dažnio.

### Trys dekoderiai

| Dekoderis | Kas tai |
|---|---|
| A | IonoTTY dekoderis su **raised cosine** tonų filtru (−6 dB = bodai), kaip 2Tone |
| B | IonoTTY dekoderis su slenkančia suma, ATC ir Bajeso sinchronizacija; geriau atlaiko flutter ir fadingą |
| C | **DeepRTTY**, e04 neuroninis tinklas: neabejotinai geriausias esant 45,45 Bd ir 170 Hz |

Dekoderis C veikia tik esant 45,45 Bd ir 170 Hz shift. Jei jis neveikia (kitas shift) arba vienas tonas išjungtas, pasirinkus C rodomas A. Jei yra MASTER.SCP, dekoderis C jį naudoja šaukiniams taisyti. Kompiuteriuose be AVX2 ir su 1–2 procesoriais dekoderis C veikia lengvuoju režimu (tekstas vėluoja apie 4 s).

Bandymų stendo matavimai (2026 m. gruodis, simbolių klaidos): su baltuoju triukšmu C neklysta iki −6 dB ir klysta 2 % ties −9 dB, o A ir B praranda 4–14 % net esant stipriam signalui. Vienintelis atvejis, kai A pranoksta C, yra 60 Hz CW šalia signalo. Raised cosine sumažina vidutinę A klaidą nuo 16,1 iki 15,4 %; B ją padidina, todėl jis naudojamas tik A.

### RTTY krioklys

Dažnis horizontaliai. Viršuje spektras (10 dB padalai), po juo krioklys, naujausia eilutė viršuje. Oranžinės linijos – mark (ištisinė) ir space (brūkšninė), su ±0,8 bodo juosta; žali trikampiai rodo, kur AFC iš tikrųjų seka signalą (kai užsifiksuota ir SNR ne mažesnis kaip 6 dB). Po pele dvi brūkšninės linijos rodo, kur spustelėjus atsidurs mark ir space, bei dažnį Hz. Apačioje dešinėje: AFC, SNR, REV, jei signalas invertuotas, plotis.

**Plotis.** Su garso plokšte ar LAN garsu langas yra **600 Hz aplink porą** (ratukas: 600, 500, 350 Hz): transiveris jau filtravo, RTTY filtrai siauri. Visa 0–3000 Hz juosta bus reikalinga su SDR, kuris šiandien dar nėra priėmimo šaltinis.

| Pelė | Poveikis |
|---|---|
| spustelėjimas per vidurį tarp dviejų pėdsakų | derinimas: mark ir space persikelia aplink spustelėtą tašką |
| spustelėjimas ant tono (mark arba space) | jį **išjungia** (mute kaip 2Tone), naudinga, kai viename tone QRM: dekoduojama iš kito |
| dar kartą spustelėjimas ant išjungto tono arba poros centre | tonas grąžinamas: vėl iš abiejų |
| dešinysis spustelėjimas | HAM tonai: grįžtama prie nustatymų mark ir shift |
| ratukas | plotis (aukštyn = siauresnis) |
| Ctrl + ratukas | ryškumas |
| Shift + ratukas | kontrastas |

Plotis, ryškumas ir kontrastas išsaugomi. Išjungtas tonas rodomas pridengtas pilka spalva su «✕» etiketėje; mute galioja dekoderiams A ir B.

### Repeat Match

2Tone (G3YYD) idėja. Varžybose šaukiniai ir kontroliniai numeriai kartojami («IC8TEM IC8TEM», «599 123 123»). Kai žodis pasikartoja, kopijos sujungiamos: su A ir B **bitas po bito** (bitų LLR), su C **simbolis po simbolio** (tinklo patikimumas). Sujungtas žodis rodomas **tarp { }**, žydrai, rodomo žodžio pabaigoje, jei jis skiriasi nuo ką tik gautų. Skaičiuojami bent 3 simbolių žodžiai, ieškomi tarp paskutinių 12.

### Spustelėjamas tekstas, skaitmenys ir raidės

| Pelė ant teksto | Poveikis |
|---|---|
| spustelėjimas ant žodžio | į šaukinio lauką |
| Ctrl + spustelėjimas ant šaukinio | laukia: po vykstančio QSO (žr. žemiau) |
| Shift + spustelėjimas | visas eilutės kontrolinis numeris (žr. toliau); jei eilutėje kontrolinio numerio nėra, žodis į kontrolinio numerio lauką |
| spustelėjimas ant skaičiaus, 6 simbolių lokatoriaus arba žodžio, sudaryto tik iš raidžių Q…P; jau įrašius šaukinį, ir ant santrumpos be skaitmenų (KR, MA) | visas eilutės kontrolinis numeris, kaip Shift + spustelėjimas |
| tempimas | pažymi; spustelėjimas naudoja pažymėtą tekstą |
| dešinysis spustelėjimas ant žodžio | raidės ↔ skaitmenys (pvz., «TOO» → «599», «QPQ» → «101»); dar kartą – grįžta į gautą pavidalą |

Dešiniuoju spustelėjimu konvertuoti žodžiai rodomi oranžiškai.

**Teksto išvalymas.** CW režimu **dešinysis spustelėjimas** ant priimto teksto, o RTTY režimu dešinysis spustelėjimas atokiau nuo žodžių atidaro meniu **Išvalyti tekstą**.

**Laukiantys šaukiniai.** Kol dirbate su viena stotimi, **Ctrl + spustelėjimas** ant kito šaukinio įrašo jį į laukiančius, eilutėje virš laisvo teksto, juostos žemėlapio spalvomis. RUN režimu įrašius QSO kitas pats patenka į lauką; paspaudus Enter (ESM) vietoj F3 išsiunčiamas vienas pranešimas: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. Spustelėjus laukiantį šaukinį: iškart į lauką; dešiniuoju: pašalinamas. Jau dirbtos stotys neįtraukiamos; pakeitus modą arba dažnį daugiau kaip 1 kHz, eilutė ištuštėja.

**Visos eilutės kontrolinis numeris.** Spustelėjus kontrolinį numerį, visi laukai užpildomi iš karto, pakartotas reikšmes imant tik vieną kartą: «599 123 123» → 599 ir 123; «599 KR KR» → 599 ir KR; «599 05 MA 05 MA» → 599, 05 ir MA. Šaukiniai, TU, DE, BK ir kiti tarnybiniai žodžiai praleidžiami. Jei pakartojimai nesutampa («599 123 128»), į lauką įrašoma labiausiai tikėtina reikšmė (esanti sąraše, paskui dažniausiai kartojama, paskui artimiausia jau gautam tos pačios stoties eilės numeriui), o po laukais rodoma **«scambio incerto: Nr 123/128 — controlla»** (neaiškus kontrolinis numeris: Nr 123/128 — patikrinkite), kol nepakeisite laukų. Galioja visose RTTY varžybose ir kituose skaitmeniniuose režimuose.

**Prarasti skaitmenys (prarastas FIGS).** RTTY režime skaičius gali ateiti raidėmis: dešimt viršutinės eilės raidžių (Q W E R T Y U I O P) yra skaitmenys 1…0. Reikšmė, nusiųsta į skaitinį lauką (RST, eilės numeris, zona…), konvertuojama savaime, bet tik jei rezultatas tikėtinas tam laukui (RST 5x9, CQ zona 1–40…). Raidiniuose laukuose ir šaukinyje niekas nesikeičia. Reikšmė patenka į pirmą tuščią kontrolinio numerio lauką (arba su 599/59), praleidžiant RST.

### WAE QTC RTTY režime

Kai QTC seansas atidarytas (Ctrl+Z) priėmimui, priimto teksto eilutės pačios užpildo lentelę – tiek su tarpais (`0000 IC8TEM 999`), tiek su brūkšneliais (`0000-IC8TEM-999`) ar pasvirais brūkšniais; antraštė `QTC 43/8` užpildo seriją.

Eilučių ieško nedidelis **neuroninis tinklas**, veikiantis kompiuteryje be interneto: jis atpažįsta laiką, šaukinį ir numerį net tada, kai koks nors ženklas sugadintas arba aplink yra kito teksto. Eilutės, dėl kurių jis tikras, tampa žalios, kitos – **geltonos**: pažiūrėkite į tekstą, tada patvirtinkite mygtuku **OK** arba prašykite **AGN**. Jei ta pati eilutė du kartus gaunama skirtinga, ji lieka geltona, kol abi kopijos sutaps.

> ⚠ Dėmesio: Kai priėmimo klaidų daug, net žalia eilutė gali būti klaidinga: vieno ženklo pasikeitimo kitu galimu (DL5JS → DL6JS) iš teksto nematyti. Jei abejojate, prašykite AGN. Tinklas apmokytas naudojant kompiuteriu sukurtą RTTY tekstą, o ne eterio įrašus.

## 9. SSB, balso pranešimai ir QTC

### Balso pranešimai kaip WavPTT

SSB, FM ir AM režimuose klavišai F1–F12 kiekvienas atkuria po vieną WAV failą, kai PTT įjungtas. Klavišas, paspaustas siuntimo metu, patenka **į eilę**: 50 ms pauzė, o PTT lieka įjungtas. **Esc** nutraukia ir išvalo eilę.

Lange **Impostazioni › Macro e messaggi vocali…** (Nustatymai › Makrokomandos ir balso pranešimai…), skiltyje Fonia (Telefonija):

| Laukelis | Ką daro |
|---|---|
| Volume (Garsumas) | logaritminis: 0 = tyla, 1 ≈ failas toks, koks yra (numatytasis), 50 ≈ ×32, 100 = ×1000; viršūnės virš maksimumo apribojamos |
| Filtro (Filtras) | nėra, 300–2700 Hz (numatytasis), 500–2400 Hz, 500–2100 Hz: 4-osios eilės Butterworth juostinis filtras po kompresoriaus |
| Compressore (Kompresorius) | Spento (Išjungtas), 3 (numatytasis) … 13 dB: 2:1, stipriausios viršūnės sumažinamos tiek dB, po to tiek pat dB atstatymo |
| Ritardo PTT → voce (ms) (PTT → balso delsa) | laukimas tarp PTT įjungimo ir pranešimo pradžios, 0–300 (numatytasis 100) |

Kiekvienam klavišui – eilutė **SSB F1…F12**:

| Elementas | Ką daro |
|---|---|
| Etichetta (Etiketė) | tekstas ant mygtuko |
| Testo (Tekstas) | priminimas, ką sako pranešimas |
| File WAV (WAV failas) | failas; su **…** jį pasirenkate ir jis nukopijuojamas į profilio aplanką `WAV` |
| ▶ | bandomasis perklausymas per numatytąją garso plokštę, be PTT, su pasirinktu garsumu, filtru ir kompresoriumi |
| ■ | sustabdo perklausymą |
| composta (sudedamas) | po failo šaukinys ištariamas raidė po raidės |
| įrašo | klavišas taip pat įrašo QSO, kaip `{LOG}`; galioja ir be WAV failo, jei atsisveikinimą sakote balsu |

**Sudedamas balsas.** Profilio aplanke `voce` (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**, Nustatymai › Makrokomandos ir balso pranešimai… › Sudedamas balsas › Atidaryti aplanką) įdėkite po vieną įrašą kiekvienai raidei ir skaitmeniui: `a.wav` … `z.wav`, `0.wav` … `9.wav`, ir `stroke.wav` brūkšniui «/». Pranešimas, pažymėtas «composta», šiais įrašais ištaria lauke esantį šaukinį.

> ℹ Pastaba: Linux ir macOS sistemose failų pavadinimuose skiriamos didžiosios ir mažosios raidės: naudokite mažąsias (`a.wav`).

**TCI.** Su **Audio e PTT via TCI** (Garsas ir PTT per TCI; 10 skyrius) pranešimai vietoj garso plokštės siunčiami į SunSDR/ExpertSDR transiverį per TCI, įskaitant PTT.

Siuntimo metu F mygtukas apačioje dešinėje rodo `▶ Fn etichetta` (etiketė). Jei failo nėra, programa apie tai praneša.

### QSO įrašymo įrenginys

Skiltyje **Nustatymai › Transiveris, manipuliatorius ir garsas… › Garsas** funkcija **QSO įrašymo įrenginys** išsaugo garso atkarpą kiekvienam QSO: pagal numatymą nuo 10 sekundžių prieš iki 15 sekundžių po įrašymo į žurnalą. Ji išjungta, kol jos neįjungiate. Garsą ima iš toje pačioje skiltyje pasirinktos įvesties arba iš tinklo, kai transiveriai tinkliniai.

WAV failai laikomi aplanke šalia žurnalo, apie 0,4 MB vienam QSO. Viršijus didžiausią vietą (pagal numatymą 2 GB žurnalui), trinami seniausi. Norėdami perklausyti: dešiniuoju spustelėkite QSO žurnale, **▶ Perklausyti šį QSO**. Perklausa eina į kompiuterio ausines, niekada į transiverį, ir sustoja, jei siunčiate.

### Triukšmo slopinimas priimant (RNNoise)

> **SVARBU — klausomasi per kompiuterį, ne per transiverį.** Išvalytas garsas sklinda **tik iš prie kompiuterio prijungtų ausinių ar garsiakalbių** (išėjimas, pasirinktas **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Nustatymai › Transiveris, manipuliatorius ir garsas › Garsas › Išėjimas klausymuisi)). **Transiverio** garsiakalbis ir ausinių lizdas ir toliau duoda originalų garsą su visu triukšmu: programa negali to pakeisti. Sumažinkite transiverio garsą (arba perjunkite ausines į kompiuterį), kitaip girdėsite abu garsus kartu, pasislinkusius keliomis dešimtimis milisekundžių. Pirmą kartą įjungus programa tai primena pranešimu.

SSB, AM ir FM režimuose programa gali išvalyti priimamą garsą su **RNNoise** – nedideliu neuroniniu tinklu, šalinančiu triukšmą iš kalbos (Xiph.Org, BSD licencija). Tai bandomoji funkcija, **numatytai išjungta**.

Kelias: transiverio garsas (tas pats **Ingresso (dalla radio)** (Įėjimas, iš transiverio) kaip dekoderių, arba transiverio tinklo garsas su **Audio dalla rete** (Garsas iš tinklo)) → 48 kHz → RNNoise 10 ms dalimis → maišymas su originalu → kompiuterio **Uscita per l'ascolto** (Išėjimas klausymuisi).

| Laukas (Impostazioni › Radio, keyer e audio › Audio) | Numatytai | Ką daro |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Triukšmo slopinimas SSB (neuroninis tinklas RNNoise)) | išjungta | įjungia išvalytą klausymąsi kompiuterio ausinėse |
| Uscita per l'ascolto (cuffie del PC) (Išėjimas klausymuisi (kompiuterio ausinės)) | numatytasis | kompiuterio garso plokštė ar ausinės; **ne** prie transiverio prijungta garso plokštė (ji skirta siuntimui) |
| Miscela (% di audio ripulito) (Maišymas (% išvalyto garso)) | 70 | 100 = tik išvalytas garsas; 70 = 70 % išvalyto ir 30 % originalaus; 0 = tik originalus |
| Riserva audio (ms) (Garso rezervas (ms)) | 30 | atsarga tarp įėjimo ir išėjimo: didesnė = mažiau trūkių, bet daugiau vėlinimo (su transiverio tinklo garsu bent 60) |

**Ctrl+Shift+N** (arba spustelėjimas ant `NR` apatinėje juostoje, arba **Visualizza › Riduzione del rumore in SSB** (Rodinys › Triukšmo slopinimas SSB)) jį įjungia ir išjungia.

**Tik telefonijoje.** CW, RTTY ir skaitmeniniuose režimuose garsas praeina **nepakitęs**: tinklas pastovius tonus palaiko triukšmu ir juos pašalina (bandymuose nuo 0 iki −50 dB priklausomai nuo lygio, t. y. nenuspėjamai). Kompiuterio ausinės bet kuriuo atveju toliau skamba.

> ℹ Pastaba: Įėjimo plokštė lieka atidaryta ir CW bei RTTY dekoderiams: Windows ir macOS tai visada leidžia; Linux reikia PulseAudio arba PipeWire (arba ALSA įrenginio «default» su dsnoop), kitaip vienas iš jų negali jos atidaryti ir programa apie tai praneša.

**Ko tikėtis** (matavimai su sintetine kalba, filtruota 300–2700 Hz, ir tos pačios juostos šnypštimu):

| Signalas/triukšmas | Maišymas 70 % | Maišymas 100 % |
|---|---|---|
| 20 dB | šnypštimas tarp žodžių −9 dB, kalba nepakitusi | šnypštimas −16 dB, kalba nepakitusi, keli artefaktai |
| 10 dB | šnypštimas −10 dB, kalba −2 dB, suprantamumas nepakitęs | šnypštimas −26 dB, kalba −2 dB, suprantamumas šiek tiek mažesnis |
| 5 dB | šnypštimas −10 dB, kalba −4 dB | kalba −6 dB: prarandamos žodžių dalys |
| 0 dB | jokios naudos | pašalina ir kalbą (−14 dB) |

Praktiškai: su **stipriais ir vidutiniais** signalais klausytis daug ramiau (šnypštimas tarp žodžių dingsta); su signalais **ties riba** sumažinkite maišymą arba išjunkite, nes tinklas gali pašalinti ir silpną kalbą. Todėl numatytasis maišymas yra 70 %.

**Vėlinimas ir CPU.** Apie 60–70 ms nuo įėjimo iki ausinių (10 ms garso plokštė, 20 ms tinklas, rezervas, 10 ms išėjimas). RNNoise naudoja apie 1–2 % vieno branduolio (0,12 ms kas 10 ms garso 2,3 GHz Xeon procesoriuje) ir mažiau nei 1 MB atminties. Apatinėje juostoje `NR 1,2 %` rodo naudojamą CPU; užvedus pelę matyti vėlinimas, pikas, kalbos tikimybė ir garso trūkiai (taip pat diagnostikos faile įvykus klaidai).

**Kodėl 2018 m. modelis.** Naujausias RNNoise modelis (2025) pašalina SSB kalbą, kai žemieji dažniai žemiau 250–300 Hz nukirpti, kaip daro bet kuris SSB filtras (−20 dB net švariai kalbai); 2018 m. modelis (RNNoise 0.1.1) palieka ją nepaliestą. Išsamiau `native/rnnoise/README.md`.

### QTC (WAE)

WAE varžybose **QTC seansas** atidaromas klavišais **Ctrl+Z**; kol jis uždarytas, jo skydelio nematyti. Kiekvienas Ctrl+Z perjungia į kitą būseną: **priėmimas**, **siuntimas**, uždaryta. Nuostatų neleidžiamos kryptys praleidžiamos: CW ir SSB režimais europietis turi tik priėmimą, o esantis už Europos ribų – tik siuntimą. Pele galima naudoti du mygtukus šalia laukų, **Ricevi QTC** (Priimti QTC) ir **Trasmetti QTC** (Siųsti QTC), tik WAE varžybose; įjungtasis yra žalias, dar kartą spustelėjus seansas uždaromas.

Stotis, iš kurios priimate arba kuriai siunčiate, yra ta, kuri įrašyta lauke **Nominativo** (Šaukinys) apačioje kairėje.

**Serija.** `QTC 43/8` reiškia: serija numeris 43, joje 8 QTC. Pirmasis skaičius skaičiuoja serijas nuo 1 ir jį suteikia siuntėjas; jis neturi nieko bendra su QSO eilės numeriais. Siunčiant jį įrašo programa, priimant įrašote jūs (arba programa jį perskaito iš RTTY teksto).

**Spalvos.** Kiekvienas langelis yra raudonas, jei duomenų trūksta, geltonas, jei jie nesutampa arba juos reikia patikrinti, ir **žalias, kai duomenys tikėtini**: laikas nuo 0000 iki 2359, tikėtinas šaukinys, 1–4 skaitmenų numeris. Žalia reiškia «parašyta galima forma», o ne «priimta teisingai»: 5, palaikytas 6, lieka žalias. Priimant šaukinys, kurio nėra nei MASTER.SCP, nei žurnale, lieka geltonas; jei jis teisingas, eilutė vis tiek įrašoma.

**Priėmimas**

| Mygtukas | Ką daro |
|---|---|
| Pronto (Pasiruošęs) | praneša, kad galite priimti (`QRV`) |
| Intest. AGN (Antraštė AGN) | dar kartą prašo antraštės, t. y. serijos numerio ir QTC skaičiaus |
| AGN 1 … AGN 10 | dar kartą prašo tos eilutės; gauta iš naujo ji pakeičia ankstesnę |
| AGN mancanti (Trūkstamų AGN) | iš karto prašo visų trūkstamų arba geltonų eilučių; numeriais kairėje pats pasirenkate, kurių |
| Tutto AGN (Visko AGN) | dar kartą prašo visos serijos |
| Roger | patvirtina, kad eilutė priimta; CW ir SSB režimais išsiunčiamas pats, paspaudus Enter ant numerio |
| OK | RTTY režimu: geltona eilutė tinka tokia, kokia yra |
| Salva (Įrašyti) | įrašo QTC į žurnalą |

**CW** ir **SSB** režimais įrašykite diktuojamą eilutę ir ant numerio paspauskite **Enter**: išsiunčiamas roger (CW – tik `R`), o žymeklis pereina į kitą eilutę. SSB režimu roger pasakomas balsu arba jį pasako WAV failas, pasirenkamas dešiniuoju mygtuku spustelėjus mygtuką. **RTTY** režimu eilutės užsipildo pačios iš priimto teksto (žr. RTTY skyrių).

**Siuntimas.** Atidarius eilutės jau paruoštos, su seniausiais dar neperduotais QSO: daugiausia 10 vienai stočiai, niekada pačios tos stoties QSO.

| Mygtukas | Ką daro |
|---|---|
| Pronto? (Pasiruošęs?) | klausia, ar kita stotis pasiruošusi (`QRV QTC?`, RTTY režimu `R U QRV BK`) |
| Manda intest. (Siųsti antraštę) | išsiunčia arba pakartoja antraštę |
| Manda 1 … Manda 10 (Siųsti 1 … Siųsti 10) | išsiunčia arba pakartoja tą eilutę; ✓ = jau išsiųsta |
| Manda tutto (Siųsti viską) | tik RTTY: antraštė, visos eilutės ir prašymas patvirtinti |
| Manda scelte (Siųsti pasirinktas) | pakartoja numeriais kairėje pasirinktas eilutes |
| Prepara dal log (Paruošti iš žurnalo) | iš naujo sudaro seriją |
| Salva (Įrašyti) | įrašo QTC į žurnalą |

CW ir SSB režimais siunčiama po vieną eilutę: Enter išsiunčia eilutę ir pereina prie kitos, o jūs laukiate roger. SSB režimu skaitote balsu; jei turite raidžių ir skaitmenų WAV failus, tai padaro programa.

RTTY režimu kiekvienas QTC siunčiamas **atskiroje eilutėje**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Salva (Įrašyti).** Tik paspaudus «Salva» QTC patenka į žurnalą ir rezultatas didėja: 1 taškas už QTC, abiem stotims. Prieš tai patikrinamas šaukinys, serija, laikai, numeriai, dublikatai ir 10 vienai stočiai riba. Jei eilučių mažiau, nei pranešta, programa įspėja; dar kartą paspauskite «Salva», kad išsaugotumėte priimtąsias. Cabrillo jie pateikiami kaip `QTC:` eilutės.

Roger, AGN, pasirengimo ir pabaigos tekstai keičiami dešiniuoju mygtuku spustelėjus jų mygtuką.

**QTC žurnale.** Kiekvienas QTC žurnale turi savo eilutę, laiko tvarka ir kita spalva: stulpelyje Modo (Režimas) rašoma «RQTC» (priimtas) arba «SQTC» (išsiųstas), kaip N1MM programoje, stulpelyje Nominativo (Šaukinys) – stotis, su kuria juo apsikeitėte, kontrolinio numerio stulpeliuose – serija, laikas, šaukinys ir numeris, o gale – «QTC ricevuto» (QTC priimtas) arba «QTC mandato» (QTC išsiųstas). Dukart arba dešiniuoju mygtuku spustelėjus jį galima pataisyti, Del ištrina; Ctrl+Shift+Z atšaukia.

**QTC langas (Alt+Q).** Atidaro atskirą langą lauke esančiam šaukiniui arba, jei laukas tuščias, paskutiniam QSO. Europiečiui jis atsidaro režimu **Ricezione** (Priėmimas): serijoje jau yra galimų eilučių skaičius (pvz., «/10», arba «/3», jei jau gavote 7), o žymeklis yra ant serijos numerio, kurį nurodo siuntėjas; eilutės virš 10 QTC vienai stočiai ribos išjungtos. CW ir SSB režimuose įrašykite diktuojamas eilutes (Enter ant numerio = kita eilutė); RTTY spustelėkite priimto teksto eilutes arba įklijuokite jas į lauką «Riga» (Eilutė). **Ctrl+Enter** įrašo seriją. Iš už Europos ribų (arba pasirinkus «Invio» (Siuntimas)) langas paruošia kitą seriją iš dar neperduotų QSO **eilės**: daugiausia 10, niekada pačios stoties QSO, neviršijant su ja likusių QTC, su serijos numeriu, einančiu po paskutinio išsiųsto; **Trasmetti serie** (Siųsti seriją) ją išsiunčia (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Pažymėti kaip perduotus) ją įrašo ir paruošia kitą.

**Priminimas.** Po QSO su stotimi, kuri dar gali jums duoti QTC, pasirodo «QTC? 3 ancora possibili con W1AW» (QTC? dar 3 galimi su W1AW); **Shift+Alt+Q** siunčia «QTC?» CW arba RTTY režimu (telefonijoje klausiama balsu). Rašant šaukinį, eilutė po laukais rodo «QTC: 7 ricevuti, 3 ancora possibili» (QTC: gauta 7, dar galimi 3).

**QTC kryptis.** CW ir SSB: tik iš ne Europos stočių Europos stotims. RTTY: DARC nuostatai (§12) sako «Only QTC traffic must be performed between different continents», t. y. tarp skirtingų žemynų stočių; europiečiui tai tas pats, kas «tik su likusiu pasauliu». Taigi europietis RTTY režimu gali jais keistis su visu pasauliu už Europos ribų, tačiau nuostatai leidžia ir, pavyzdžiui, Japonija–Jungtinės Valstijos: programa laikosi nuostatų.

**Daugiklių svoris.** WAE varžybose nauja šalis 80 m verta ×4, 40 m ×3, o 20, 15 ir 10 m ×2: eilutė po laukais ir band map tai rodo («+4 molt.»). Europiečiams W, VE, VK, ZL, ZS, JA, BY, PY ir Azijos Rusija skaičiuojamos pagal šaukinių sritis: nešiojamasis K1ABC/6 priskiriamas sričiai po brūkšnio (W6).

## 10. Transiveris, PTT, TUNE, tinklo transiveriai, stiprintuvai, sukimo įrenginiai

Viskas nustatoma **Impostazioni › Radio, keyer e audio…** (Nustatymai › Transiveris, manipuliatorius ir garsas…); paspaudus OK ryšys iš karto paleidžiamas iš naujo. Kiekvienas laukelis aprašytas 15 skyriuje.

### Transiverio prijungimas

| Ryšys | Paskirtis |
|---|---|
| nessuna radio (be transiverio) | dažnis ir režimas keičiami rankiniu būdu |
| porta COM / USB (Hamlib) (COM / USB prievadas) | Hamlib YA-CONTEST viduje. Su **Porta condivisa** (Bendras prievadas) YA-CONTEST atidaro prievadą, o Hamlib veikia per vidinį tiltą: CAT, PTT, CW ir FSK gali būti tame pačiame prievade (pvz., IC-7300) |
| Icom in rete LAN (Icom LAN tinkle) | RS-BA1 protokolas, kaip wfview: YA-CONTEST prisijungia per UDP, o Hamlib kalba CI-V per vietinį tiltą |
| Kenwood TS-890 / TS-990 in rete LAN (LAN tinkle) | KNS: YA-CONTEST prisijungia, o Hamlib kalba CAT per vietinį tiltą |
| rigctld esterno (išorinis rigctld) | Hamlib demonas nurodytu adresu (numatytasis 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (nuotolinis serveris) | stoties transiveris per IP-TRX-CTRL serverį šalia transiverio: CAT, PTT, CW ir garsas šifruoti tinkle (žr. «Nuotolinė stotis su IP-TRX-CTRL») |

Transiverių sąrašas imamas iš įkeltos Hamlib bibliotekos (kitu atveju iš `data/hamlib_rigs.csv`): pirmiausia Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache, po to kiti gamintojai. Paieškai įrašykite pirmąsias raides. Skaičius skliaustuose yra Hamlib modelis.

Jei transiveris neatsako, programa pati bando iš naujo. Nuskaitytas dažnis rodomas juostoje; transiverio režimas pakeičia programos režimą (varžybose tik FT8/FT4 arba kai įjungtas WSJT-X, DATA/USB laikomas FT8/FT4). Programa įsimena paskutinį dažnį kiekviename diapazone ir režime.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (iki ±9900 Hz), rodoma transiverio būsenoje.

**Atskiras filtras kiekvienam režimui.** Kai režimas pakeičiamas programoje arba transiveryje, YA-CONTEST nusiunčia transiveriui to režimo filtro plotį: numatytai 600 Hz CW, 250 Hz RTTY, 2400 Hz SSB. **Ctrl+Shift+F** (arba spustelėjimas ant «Filtro … Hz» apatinėje juostoje) perjungia iš siauro į platų ir atgal; jei filtrą pakeičiate transiveryje, jūsų pasirinkimas lieka iki režimo pakeitimo. Kiekvienas transiveris turi savo pločius: jei jis parenka siauresnį, nei prašyta, programa bando kitą iš eilės. Siuntimo metu filtras neliečiamas; AM ir FM lieka transiverio filtras. Veikia su Hamlib (kabeliu ir tinklu), rigctld ir IP-TRX-CTRL, jei transiveris tai leidžia.

**RTTY filtras ir tonai.** FSK atveju (transiveris RTTY režime) filtrą pagal savo mark centruoja pats transiveris. AFSK atveju transiveris veikia LSB duomenų režimu ir jo filtro centras yra ties 1500 Hz: kai mark 2125, 250 Hz filtras nukirptų tonus, todėl programa prašo pločio, į kurį jie telpa (1700 Hz). Norėdami AFSK režime tikrai turėti 250 Hz, naudokite mark **1415** su shift 170: tonai patenka į filtro centrą.

### Tinklo transiveriai su LAN garsu

Tinklo Icom ir Kenwood transiveriams įrašykite IP adresą, prievadą (0 = standartinis: Icom 50001, Kenwood 60000), transiverio naudotoją ir slaptažodį. Su **Audio dalla rete** (Garsas iš tinklo) priėmimas (CW, RTTY, krioklys) ir AFSK, balso pranešimų bei TUNE siuntimas vyksta per LAN, be garso plokštės. Icom: transiverio garso srautas (prievadas 50003). Kenwood: KNS VoIP (UDP prievadas 60001; transiverio meniu moduliacijos šaltinis turi būti nustatytas į LAN).

> ⚠ Dėmesio: Garsas per tinklą dar turi būti išbandytas: formatai paimti iš wfview ir open890. Su Kenwood, jei prie transiverio prijungta kita programa (ARCP-890), transiveris atmeta ryšį.

**Kaip IP-TRX-CTRL.** Tiesioginis ryšys su tinklo transiveriais naudoja kai kuriuos IP-TRX-CTRL (IC8TEM) sprendimus:
- Icom: srautų užklausoje visada siunčiamas visas transiverio identifikatorius (16 baitų), kaip IP-TRX-CTRL ir MSHV-IC8TEM: to reikia IC-7300MK2;
- Icom: garsas niekada neprašomas 24 kHz dažniu (transiveriai priima tokį derinį, bet paskui garso nesiunčia): naudojama 16 arba 48 kHz;
- Icom: **transiverio spektroskopas** (CI-V komanda 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) ateina tinklo CI-V srautu ir tampa panadapteriu: **Impostazioni › Radio › Panadapter › Sorgente** (Nustatymai › Transiveris › Panadapteris › Šaltinis) pasirinkite «Spettro della radio» (Transiverio spektras). Spektroskopo eilutės nepasiekia Hamlib. Jei transiveris nustoja jas siųsti (pakeitus spektroskopo nustatymus), programa po 5 sekundžių vėl jas įjungia;
- Kenwood TS-890S: garsas į transiverį pradedamas susilpnintas (0,09, open890rc matavimas, perimtas IP-TRX-CTRL), nes transiveris pasiekia skalės galą gerokai anksčiau nei pilnas PCM. Pirmą kartą patikrinkite ALC.

### Nuotolinė stotis su IP-TRX-CTRL

Su **IP-TRX-CTRL** (IC8TEM programa) kompiuteris šalia transiverio veikia kaip **serveris**: valdo transiverį (Hamlib, Icom ar Kenwood tinkle, TCI) ir siunčia jo garsą. Su ryšiu **IP-TRX-CTRL (server remoto)** (nuotolinis serveris) YA-CONTEST užima IP-TRX-CTRL grafinio kliento vietą: tiesiogiai kalba jo protokolu, todėl **nereikia virtualių nuoseklių prievadų** nei tarpinių programų. Žurnalas yra operatoriaus kompiuteryje, transiveris namie arba klube.

**Kas perduodama.**
- **CAT**: dažnis, režimas, split (VFO B). Nuotolinio transiverio dažnis yra įprastas programos dažnis: band map, žurnalas, klasteris ir RadioInfo UDP diapazonų dekoderiams seka nuotolinį transiverį.
- **PTT**: iš programos (makrokomandos, balso pranešimai, TUNE, rankinis PTT); YA-CONTEST jį atnaujina kas 250 ms, o serveris pats jį atleidžia po 1 sekundės be atnaujinimo (ryšys nutrūko siunčiant). Kompiuterio PTT būdas (DTR/RTS, VOX) čia nesvarbus: PTT visada eina per serverį.
- **CW**: makrokomandos ir įvestas tekstas siunčiami kaip tekstas, YA-CONTEST greičiu. Serveris jį perduoda ten pasirinktu būdu (transiverio raktas per CAT arba manipuliavimas DTR/RTS): YA-CONTEST to žinoti nereikia. Apatinėje juostoje («Remoto…» patarime) ir nustatymuose matyti, kaip dirba serveris, pavyzdžiui, «PTT CAT · CW via CAT».
- **Garsas ausinėse**: priėmimas ateina suspaustas (Opus, 16 kbit/s, 8 kHz) ir eina į CW ir RTTY dekoderius, krioklį ir **prie kompiuterio prijungtas ausines** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC (Nustatymai › Transiveris › IP-TRX-CTRL › Kompiuterio ausinės)). Įjungus triukšmo slopinimą (Ctrl+Shift+N) SSB, AM ir FM režimuose eina per RNNoise.
- **Mikrofonas ir pranešimai**: SSB, AM ir FM režimuose per PTT kompiuterio mikrofonas eina į transiverį; balso pranešimai (WAV), AFSK ir TUNE eina tinklo garsu ir turi pirmenybę prieš mikrofoną.
- **Panadapteris** (plačiajuostis srautas, nebūtinas): transiverio spektras, jei serveris jį teikia (serveryje: Nustatymai › Panadapteris). Panadapterio šaltinis: «Spettro della radio» (Transiverio spektras).

> ℹ Svarbu: Nuotolinio transiverio garsas girdimas tik per ausines ar garsiakalbius, **prijungtus prie kompiuterio**. Transiveris toli: jo ausinių lizdas ir garsiakalbis yra stotyje.

**Nuotolinio transiverio valdikliai.** Skydelyje po transiverio juosta, kol serveris prijungtas, yra:
- **ATU**: transiverio antenos derintuvas, įjungtas arba išjungtas (serveris 0.6.3 arba naujesnis; neaktyvus, jei transiveris apie jį nepraneša);
- **FIL**: filtro plotis, iš tikrųjų nustatytas transiveryje; spustelėkite, kad pakeistumėte;
- **Atblokuoti SWR**: pasirodo, kai serveris sustabdo siuntimą dėl didelio SWR. Patikrinkite anteną, tada atblokuokite.

Jei derintuvas pasiekiamas, mygtukas **TUNE** paleidžia nuotolinio transiverio derinimą. Su serveriu **0.6.3** derinimas gali kelioms minutėms užblokuoti siuntimą: atnaujinkite serverį iki 0.6.4. Nuotolinės stoties sukimo įrenginiai aprašyti dalyje «Sukimo įrenginiai» (serveris 0.6.5 arba naujesnis).

**Jokio QSY siunčiant.** Siunčiant (programos PTT arba transiveris siunčia pagal serverį) dažnis, režimas ir split nesikeičia: programa praneša įspėjimu. Serveris taip pat atsisako (IP-TRX-CTRL parinktis «jokių dažnio pakeitimų siunčiant»).

**Serverio paruošimas (vieną kartą).**
1. Transiverio kompiuteryje įdiekite IP-TRX-CTRL (0.3.6 ar naujesnę versiją; išbandyta 0.5.4) ir nustatykite jį kaip **serverį** su transiveriu ir garsu.
2. **Impostazioni › PORTE APERTE SUL ROUTER** (Nustatymai › MARŠRUTIZATORIUJE ATIDARYTI PRIEVADAI) pasirinkite du fiksuotus prievadus, **Controllo** (Valdymas, TCP) ir **Audio** (Garsas, TCP ir UDP), ir paspauskite **Usa queste porte** (Naudoti šiuos prievadus). Be fiksuotų prievadų serveris kiekvieno paleidimo metu renkasi naujus, ir YA-CONTEST jų nežinotų.
3. Iš už namų: stoties maršrutizatoriuje nukreipkite abu prievadus į serverio kompiuterį (arba naudokite VPN). Vietiniame tinkle nieko nereikia.

**YA-CONTEST prijungimas.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Nustatymai › Transiveris, raktas ir garsas › Ryšys): «IP-TRX-CTRL (server remoto)».
2. Kortelė **IP-TRX-CTRL**: serverio adresas (IP, vardas arba VPN adresas), valdymo prievadas ir garso prievadas.
3. **Abbinamento** (Susiejimas), tik vieną kartą: serveryje atidarykite «Abbina un nuovo client» (Susieti naują klientą) ir įrašykite YA-CONTEST **10 skaitmenų skaičių** (galioja 10 minučių), tada **Abbina** (Susieti). Arba serverio **fiksuotą 12 skaitmenų kodą**, jei jis įjungtas (taip susieti klientai paprastai pradeda **tik klausymo** režimu: juos įgalina serveryje). Palyginkite rodomą piršto atspaudą (pvz., «BA7E 5C3B AB82 5F24») su serverio, tada **OK**.
4. Pasirinkite kompiuterio ausines ir mikrofoną bei **Flusso a banda larga** (Plačiajuostis srautas).

Automatinio serverio paieškos MQTT brokeriuose, prievadų ciklo ir UPnP iš IP-TRX-CTRL grafinio kliento YA-CONTEST nėra: adresas ir prievadai įrašomi rankiniu būdu.

**Plačiajuostis srautas: Automatico / Sempre / Mai (Automatiškai / Visada / Niekada).** Komandos ir garsas ausinėse eina visada; panadapteris (ir šiek tiek geresnis garsas į transiverį, Opus 24 vietoj 16 kbit/s) tik tada, kai linija atlaiko.
- **Automatico** (Automatiškai, rekomenduojama): kas 2 sekundes programa matuoja vėlinimą (ping), drebėjimą (jitter) ir garso nuostolius bei kokia laukiamo garso dalis atkeliauja. Jei du matavimus iš eilės nuostoliai viršija 3 %, drebėjimas 40 ms, vėlinimas 400 ms arba atkeliauja mažiau nei 85 % garso, plačioji juosta **sustabdoma**: lieka tik komandos ir garsas ausinėse. Ji grįžta po 10 sekundžių geros linijos (nuostoliai mažiau nei 1 %, drebėjimas mažiau nei 20 ms, vėlinimas mažiau nei 250 ms); kiekvienas naujas sustabdymas padvigubina laukimą (iki 2 minučių), kad panadapteris nemirksėtų. Tai tos pačios ribos kaip IP-TRX-CTRL 0.6.0.
- **Sempre** (Visada): panadapteris eina net ir esant blogai linijai (gali atimti pralaidumą iš garso).
- **Mai** (Niekada): tik komandos ir garsas ausinėse (lėtos mobiliosios linijos, mokama už srautą).

**Apatinėje juostoje** rodoma «Remoto: banda larga» (Nuotolinis: plačioji juosta) arba «Remoto: solo comandi e audio» (Nuotolinis: tik komandos ir garsas, paryškinta), su matavimais patarime; panadapteryje, kol neateina spektras, priežastis («banda larga sospesa, collegamento instabile», plačioji juosta sustabdyta, nestabilus ryšys).

**Kiti klientai.** IP-TRX-CTRL serveris leidžia siųsti vienam operatoriui vienu metu. Jei kas nors jau prisijungęs, YA-CONTEST gauna «serveris užimtas» ir pats bando iš naujo kas 30 sekundžių arba pereina į **tik klausymą** (garsas ir transiveris, be siuntimo). Jei prie transiverio siunčia vietinis operatorius, serveris kelioms minutėms blokuoja nuotolinį siuntimą ir apie tai praneša.

**Saugumas.**
- Visas srautas (komandos, garsas, spektras) šifruojamas **AES-256-GCM**; kiekviena sesija turi naujus raktus (ECDH P-256 mainai, autentifikuoti susiejimo raktu: pavogęs raktą negalėtų iššifruoti anksčiau įrašytų sesijų).
- **Susiejimo raktas** yra YA-CONTEST nustatymuose (impostazioni.json), kaip ir transiverių bei paslaugų slaptažodžiai: neduokite šio failo kitiems. Prieigai atšaukti: serveryje tam klientui «atšaukti prieigą», YA-CONTEST «Dimentica» (Pamiršti).
- Skaičiai ir raktai niekada nepatenka į žurnalus: `diagnosi/remoto.log` yra tik linijos būsenos ir matavimai.
- Serverio **fiksuotas kodas** patogus, bet mažiau saugus nei laikinas skaičius: duokite jį tik patikimiems žmonėms. Po per daug klaidingų kodų serveris sustabdo susiejimą.
- Į internetą atidaryti serverio prievadai priima tik susietus klientus; su VPN jų atidaryti nereikia.
- Apie CW ir PTT visada sprendžia serveris: didžiausias siuntimo laikas, SWR apsauga (siuntimas blokuojamas esant aukštam SWR, atblokuojama serveryje), vietinio operatoriaus pirmenybė.

### SDRplay CW priėmime ir diversity

Kaip NBMODES-IC8TEM, SDRplay imtuvas (RSP1A, RSPdx, RSPduo…) gali padėti transiveriui priimant CW. Reikia SDRplay API, kuri įdiegiama iš SDRplay svetainės: ji neįtraukta į YA-CONTEST. Įjungiama **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Nustatymai › Transiveris, manipuliatorius ir garsas… › SDRplay CW priėmime), kai CW dekoderis įjungtas.

- SDR pats seka transiverio dažnį. Jo centras yra 25 kHz šalia signalo, kad trikdis centre jo neuždengtų.
- **LO lock** (numatytai įjungta, kaip SDRuno mygtukas LO LOCK): SDR centras (LO) lieka vietoje ir juda tik kanalas; iš naujo centruojama tik tada, kai dažnis išeina iš priimamos juostos. Išjungta: centruojama ir tada, kai signalas priartėja prie centro.
- Iš IQ gaunamas CW kanalas, su filtru tokio pat pločio kaip transiverio ir tuo pačiu tonu (pitch).
- **Diversity** įjungta: transiveris ir SDR dirba kartu. Programa nuolat matuoja vėlinimą tarp jų (garso plokštė prieš USB) ir jį kompensuoja; kas 10 ms dekoderis klausosi imtuvo su geresniu signalu ir persijungia greičiau nei per penktadalį sekundės, kai vienas iš jų nusilpsta (fading). CW eilutėje matyti, kuris priima, abiejų signalo ir triukšmo santykis bei vėlinimas.
- Diversity išjungta: dekoderis klausosi tik SDR.

> ℹ Pastaba: Diversity veikia su transiverio garsu iš garso plokštės. Su tinklo transiveriais (LAN garsas) SDR galima naudoti vieną.

**TCI ir ExtIO.** Panadapteris ir skimeriai turi keturis I/Q šaltinius: SDRplay, IC-7610 (žemiau), TCI ir ExtIO. Šaltinis pasirenkamas lange **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Nustatymai › Transiveris, manipuliatorius ir garsas… › Panadapteris › I/Q šaltinis).

- **TCI (SunSDR ir suderinami)**: I/Q ateina iš ExpertSDR per tinklą, be jokių kitų programų. Įjunkite TCI programoje ExpertSDR, patikrinkite **Indirizzo TCI** (TCI adresas), tada pasirinkite **TCI: ricevitore** (TCI: imtuvas; 0 = pirmasis) ir **TCI: larghezza dell'I/Q** (TCI: I/Q plotis; 48, 96, 192 arba 384 kHz). Spektro centras yra toks, koks nustatytas ExpertSDR; YA-CONTEST jį perkelia tik tada, kai transiverio dažnis išeina už priimamos juostos. Nutrūkus ryšiui, programa pati bando prisijungti iš naujo.
- **ExtIO (Winrad/HDSDR DLL, tik Windows)**: lauke **ExtIO: DLL del ricevitore** (ExtIO: imtuvo DLL) įrašykite kelią iki gamintojo pateiktos 32 arba 64 bitų DLL. DLL nėra įtraukta į YA-CONTEST ir veikia atskiroje programoje: jei ji užstringa, žurnalas veikia toliau. **ExtIO: finestra della DLL** (ExtIO: DLL langas) parodo jos valdiklius (stiprinimas, antena, diskretizavimo dažnis); jos nustatymai įsimenami kitam kartui.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Rodinys › Panadapteris (SDRplay / IC-7610)…) atveria atskirą langą (jį galima perkelti į kitą ekraną) su viso SDR priimamo ruožo (numatytai 192 kHz) spektru (viršuje) ir kriokliu (apačioje), ir ne CW režime: jei SDR dar neįjungtas, jis įjungiamas panadapteriui. Langas atsidaro tik tada, kai jį pasirenkate: jei pasirinkto šaltinio nėra, naudojamas transiverio spektras, o jei ir jo nėra – transiverio garsas.

- skalė viršuje rodo tikrąjį dažnį, ir su transverteriais (transiverio ar SDR);
- **oranžinė linija** yra transiverio dažnis; po pele punktyrinė linija rodo to taško dažnį;
- **spustelėjimas** ant signalo: transiveris pereina į tą dažnį (su transiverio transverteriu – į teisingą tarpinį dažnį);
- **mastelis**: pločio meniu (**viskas**, 100, 50, 20, 10, 5 arba **3 kHz**) susiaurina spektrą aplink transiverio dažnį; taip pat su **+ / −** arba **Ctrl + ratukas**. Maždaug žemiau 30 kHz, su SDR arba su IC-7610 I/Q, spektras perskaičiuojamas smulkiau ir dvi CW stotys, esančios 50 Hz atstumu, matomos atskirai; kai spektras gaunamas jau paruoštas iš transiverio, padidinamas tik brėžinys. Vaizdas seka transiverį, o pasirinktas plotis išlieka;
- **pelės ratukas**: skalės dinamika (nuo 20 iki 100 dB); **Shift + pelės ratukas**: bazinis lygis;
- kai **LO lock** įjungtas, langas lieka vietoje, kol transiveris juda priimamo ruožo viduje; jis pasislenka tik tada, kai dažnis išeina už kraštų.

**Split iš panadapterio.** **Dešinysis spustelėjimas** spektro taške: radijas siunčia tuo dažniu ir lieka priimti ten, kur yra (split su VFO B, per Hamlib arba rigctld). Siuntimo dažnis – **raudona punktyrinė linija** (su «TX» ir dažniu apačioje bei viršutinėje juostoje). Norint išjungti split: **dešinysis spustelėjimas ant raudonos linijos** arba mygtukas **Split off**. Jei siuntimas švyturių ruožuose užblokuotas (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Nustatymai › Transiveris, manipuliatorius ir garsas… › Transverteris › Švyturiai)), split tuose ruožuose atmetamas su įspėjimu; split režime švyturių blokavimas tikrina siuntimo, o ne priėmimo dažnį. Siuntimo metu split nėra.

**Spotai spektre.** Klasterio spotai rodomi virš spektro savo dažniu, kaip band map: šaukinys spalvotas pagal būseną (daugiklis, pakartotinis perbrauktas, naujas), žymės išdėstytos keliomis eilutėmis, kad nepersidengtų (kurioms neužtenka vietos, lieka brūkšneliu ties dažniu). **Spustelėjimas ant šaukinio** = QSY, šaukinys į lauką ir S&P, kaip band map; pelė virš žymės parodo, kas paskelbė spotą, ir komentarą. Juostos laukas **Spot** juos paslepia.

**UTB varžybos: ON4KST pokalbiai ir klasteris.** Kai modulis **YA-CONTEST-VHF** atidarytas ir prisijungęs prie ON4KST pokalbių, žinutės su varžybų diapazono dažniu («QRV 144.300», «cq 144,050 cw», «144300», taip pat santrumpa «.370», galiojanti dabartiniame diapazone) pasiekia panadapterį: stotis atsiranda spektre su **violetine** žyme ir rėmeliu. UTB varžybose (diapazonai nuo 50 MHz) dešinėje yra **stulpelis** su ON4KST žinutėmis, kuriose yra dažnis (pažymėtos KST), ir diapazono klasterio spotais, naujausi viršuje; spustelėjus eilutę = QSY ir šaukinys į lauką. Laukas **Elenco** (Sąrašas) jį rodo arba slepia. Jei nenorite, kad pokalbių tekstas perkeltų stotis, VHF modulio nustatymuose išjunkite **Atpažinti žinutėse paskelbtus dažnius**.

**Greitis, vidurkinimas ir spalvos.** Panadapterio juostoje ir **Impostazioni › Radio, keyer e audio… › Panadapter** (Nustatymai › Transiveris, manipuliatorius ir garsas… › Panadapteris):

- **righe/s** (eilučių/s): krioklio greitis (nuo 2 iki 40 eilučių per sekundę);
- **media** (vidurkis): spektro vidurkinimas per maždaug N eilučių (1 = jokio): ramesnė linija geriau parodo silpnus signalus;
- krioklio **colori** (spalvos): **blu notte** (nakties mėlyna) (numatytoji) ir **NBMODES default**, tokios pat kaip NBMODES-IC8TEM, toliau klasikinė, ugnis, pilkos, fosforas, vaivorykštė; spektro linija žalia kaip NBMODES-IC8TEM.
- **scala fissa** (fiksuota skalė) (pati nesiderina): **bazinis lygis** (dB) yra tamsiausia krioklio spalva ir spektro dugnas, **dinamika** (dB) siekia nuo bazinio lygio iki šviesiausios spalvos. **base − / base +** (arba **Shift + pelės ratukas**) perstumia bazinį lygį, **pelės ratukas** keičia dinamiką; **base = rumore** (bazė = triukšmas) vieną kartą nustato bazinį lygį šiek tiek žemiau dabartinio triukšmo, paskui jis lieka fiksuotas. Laukas **Auto** (numatytai išjungtas) leidžia baziniam lygiui sekti triukšmą. Lygis ir dinamika išsaugomi.

Atidarius krioklys pildomas nuo viršaus: apačioje yra žemiausia paletės spalva, kol istorija pasiekia apačią. Pažymėjus **Visada matomas**, panadapteris kartu su programa pats vėl atsidaro toje pačioje vietoje ir lieka virš pagrindinio lango. **Rodinys › Žurnalas viršuje, spektras apačioje** išdėsto du langus vieną virš kito per visą ekraną (reikia bent 1000 taškų aukščio ekrano).

**CW skimeris.** Ir KB, ir UTB, varžybose, kuriose yra CW, ir su visais keturiais I/Q šaltiniais, kol SDR priima (panadapteris atidarytas arba CW priėmimas iš SDR), YA-CONTEST pats dekoduoja viso priimamo diapazono CW: randa siauras nešlius virš triukšmo (pirmiausia stipriausius, numatytai iki 24 vienu metu), kiekvieną dekoduoja klasikiniu dekoderiu ir išgauna šaukinius. **Nebūtina, kad stotis kviestų CQ:** rodomi ir ryšio metu perskaityti šaukiniai, net jei, antenai esant nukreiptai kitur, girdite tik vieną iš dviejų stočių. Taip galite pasukti anteną ir pabandyti su viena iš jų užmegzti ryšį. Kviečianti stotis turi **pilną** rombą ir užrašą «CQ»; ryšį palaikanti – **tuščią** rombą ir «in QSO» (vyksta QSO) (ne visada žinoma, kuri iš dviejų siunčia: «IK1ABC 599012» sako IK1ABC korespondentas). Kiekvienas šaukinys **patikrinamas**: jei jis žinomas (MASTER.SCP, lokatorių duomenų bazės, žurnalas, band map, ON4KST pokalbiai), įtraukiamas iš karto; jei nežinomas, įtraukiamas tik tada, kai perskaitytas du kartus arba kviečia CQ, ir turi «?», kol vėl neišgirstamas praėjus daugiau nei minutei. Klaidingos jau patikrintos stoties kopijos tuo pačiu dažniu atmetamos. Iškart po jo išsiųstas lokatorius dedamas šalia (SKM JN45). Skimerio spotai turi **žydrą rombą** (pilną arba tuščią) prieš šaukinį ir «SKM» su greičiu dešinėje; panadapteryje žymė turi punktyrinį rėmelį, o šoniniame stulpelyje – santrumpą SKM. Dažnis yra tikrasis nešlio dažnis (su transverteriais). Šaukiniai, kurie baigiasi **/B**, yra **švyturiai**, kaip ir visi dekodavimai švyturių ruožuose (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): **gintaro** spalva, kursyvu, su užrašu «beacon»; jie nėra nei nauji, nei daugikliai, Ctrl+Aukštyn/Žemyn juos praleidžia, o spustelėjimas tik nuveda radiją jų paklausyti, be šaukinio lauke. Jei jis išjungtas, **įsijungia pats**, kai spektre matomi CW signalai (nustatymuose **CW skimeris automatiškai**); jei išjungiate jį ranka, jis lieka išjungtas iki kito paleidimo. Panadapterio juostos laukas **Skimmer CW** jį įjungia arba išjungia (šalia: atidaryti kanalai ir rasti šaukiniai); **Impostazioni › Radio, keyer e audio… › Panadapter** (Nustatymai › Transiveris, manipuliatorius ir garsas… › Panadapteris) taip pat yra **kanalų** skaičius ir **mažiausias SNR** (numatytai 10 dB, matuojamas maždaug 100 Hz kanale). Dekodavimas gerai susidoroja su signalais nuo maždaug 6 dB virš triukšmo 500 Hz juostoje; žemiau, arba esant stipriam QSB ir netolygiam rankiniam manipuliavimui, gali prarasti ženklų arba juos supainioti: šaukinys su «?» band map galbūt klaidingas (jo nėra MASTER.SCP, bet panašus yra).

**Balsai SSB.** Kai panadapteris atidarytas, varžybose, kuriose yra SSB, programa iš spektro atpažįsta, kur kas nors kalba, nesiklausydama balso, ir band map tame dažnyje padeda **SSB?**. Jei užimta juosta siekia 1500 Hz, dažnis priskiriamas SSB: žyma tampa **SSB** su pločiu šalia, o spektre matoma užimta atkarpa. Spustelėjimas (arba Ctrl+Aukštyn/Žemyn) nuveda transiverį ten, nieko neįrašydamas į lauką. Žyma nepasako, kas tai: ji atsiranda ir jau dirbtos stoties dažnyje, nes tai gali būti kita stotis. Ji išnyksta praėjus 20 sekundžių po paskutinio balso ir grįžta, jei kas nors vėl prabyla. Išjungiama per **Filtrai › Žymėti panadapteryje matomus balsus (SSB?)**; sekundės keičiamos **Nustatymai › Tinklas… › Band map**. Reikia signalų, maždaug 6–10 dB viršijančių triukšmą, ir bent 12 kHz pločio spektro; dažnis tikslus maždaug 100–200 Hz ribose. Veikia ir iš VHF modulio panadapterio.

**RTTY skimeris.** Su tais pačiais keturiais šaltiniais varžybose, kuriose yra RTTY, jis randa 170 Hz tarpo tonų poras ir vienu metu dekoduoja iki 8 stočių 45,45 Bd sparta. Šaukiniai patenka į band map pagal tas pačias taisykles kaip ir CW skimerio, su komentaru «RTTY». Spoto dažnis yra **mark** tono dažnis: vienu spustelėjimu transiveris atsiduria tinkamoje vietoje ir FSK, ir AFSK per LSB. Jis įjungiamas ir išjungiamas atskirai lauku **Skimmer RTTY** panadapterio juostoje arba nustatymuose.

**Transiverio spektras su Kenwood ir Yaesu.** Pasirinkus šaltinį «Spettro della radio» (Transiverio spektras), panadapteris rodo transiverio spektroskopą ir su šiais modeliais. CAT veikia kaip anksčiau.

- **Kenwood TS-890S ir TS-990S tinkle**: pakanka LAN jungties. Tai greičiausias kelias.
- **Kenwood TS-890S ir TS-990S per USB**: reikia bendro prievado (vidinis tiltas) ir 115200 bodų spartos tiek transiveryje, tiek nustatymuose. TS-890S siunčia maždaug vieną eilutę per sekundę: to pakanka diapazonui stebėti, bet ne skimeriui. Transiveryje spektras turi būti įjungtas; TS-890S išjunkite EXPAND.
- **Yaesu FT-710**: spektras perduodamas tuo pačiu USB kabeliu, bet reikia FTDI bibliotekų **D2XX** ir **LibFT4222**. Jas atsisiųskite iš FTDI svetainės (į YA-CONTEST jos neįtrauktos) ir įrašykite aplanką lauke **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: FTDI bibliotekos). Transiveryje nustatykite **SCU-LAN10** į ON (OPERATION SETTING › GENERAL), išjunkite jį, vėl įjunkite, tada atjunkite ir vėl prijunkite USB kabelį. Ateina maždaug 11 eilučių per sekundę.
- **Yaesu FTDX10 ir FTDX101**: USB kabeliu spektras neperduodamas. Reikia adapterio į galinį ACC lizdą, pavyzdžiui, tokio kaip MM5AGM projekto Yaesu_ACC_Spectrum. Jo prievadą pasirinkite lauke **Yaesu: porta dell'adattatore** (Yaesu: adapterio prievadas): jis skiriasi nuo CAT prievado. Ateina 25 eilutės per sekundę; FTDX101 atveju matomas imtuvas Main.
- **Yaesu FTX-1 ir FT-991**, **Kenwood TS-590**: spektro į kompiuterį nesiunčia. Tinklo dėžutė SCU-LAN10 nepalaikoma.

> ⚠ Dėmesio: šie šaltiniai išbandyti su imituotais transiveriais, o Yaesu atveju ir su tikrų transiverių įrašais, bet dar ne su prijungtu transiveriu. Patikrinkite, ar žinomo dažnio signalas atsiduria teisingoje vietoje.

**CW skimeris iš spektroskopo (beta).** Skirtas transiveriams, kurie rodo spektrą, bet neleidžia jo klausytis, pavyzdžiui, IC-7300. Be SDR jis skaito CW iš spektroskopo eilučių: Icom su spektroskopu per USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom tinkle, IP-TRX-CTRL arba aukščiau išvardytais Kenwood ir Yaesu transiveriais. Pasirinkite šaltinį «Spettro della radio» (Transiverio spektras): skimeris įsijungia pats, kai spektras platesnis nei 3 kHz, o išjungiamas lauku **Skimmer CW dallo scopio (beta)** (CW skimeris iš spektroskopo (beta)). Su Icom per USB reikia bendro prievado (vidinis tiltas), 115200 bodų spartos ir transiveryje **CI-V USB Port** nustatyti į «Unlink from [REMOTE]». Su DeepCW didžiausias įskaitomas greitis yra maždaug vienas žodis per minutę kiekvienai eilutei per sekundę (esant 25 eilutėms – apie 25 žodžius per minutę); su klasikiniu dekoderiu, vieninteliu Windows 7 sistemoje, – maždaug perpus mažesnis. Šalia lauko rodoma, kiek eilučių per sekundę ateina ir koks didžiausias greitis.

**SDR transiverio IF lizde.** Kai kurie transiveriai turi IF išėjimą SDR imtuvui: Elecraft K3 – 8215 kHz dažniu. Pasirinkite šaltinį SDRplay arba ExtIO, pažymėkite **SDR sulla presa IF della radio** (SDR transiverio IF lizde) ir įrašykite dažnį lauke **IF della radio (kHz)** (transiverio IF). SDR lieka ties IF ir tada, kai keičiate dažnį (QSY): tikruosius dažnius apskaičiuoja programa. Spustelėjimas spektre pastumia transiverį reikiamu skirtumu, o skimerių spotuose nurodomas tikrasis stočių siuntimo dažnis.

- **Verso dello spettro sulla IF** (spektro kryptis IF): jei aukštesniu už transiverį dažniu esanti stotis matoma žemiau, pasirinkite priešingą kryptį;
- **Tara qui** (kalibruoti čia): transiverio IF šiek tiek pasislenka keičiant moduliaciją ir filtrą. Tiksliai, iki nulinių mušimų, suderinkite stiprią stotį (SSB ir RTTY atveju – nešlį) ir paspauskite **Tara qui** panadapterio juostoje: programa išmatuoja skirtumą ir įrašo jį tai moduliacijai. Pataisas galima įrašyti ir ranka nustatymuose.

**Icom 12 kHz IF (beta).** IC-7300, IC-7300MK2, IC-705 ir IC-9700 vietoj garso gali siųsti USB kabeliu 12 kHz IF. Su šaltiniu «IF 12 kHz di una Icom sul cavo USB» (Icom 12 kHz IF USB kabeliu) matoma ir dekoduojama maždaug 10 kHz aplink transiverio dažnį. Šis išėjimas yra po filtro, kuris CW režime siauras: todėl transiveris priima **AM** režimu ir kiekvienam pranešimui grįžta į **CW**, o paskui vėl į AM. Dėl to pranešimas prasideda su nedideliu vėlavimu. CW klausomasi per kompiuterio ausines, ne per transiverį. Išėjus iš CW arba uždarius panadapterį transiveris grąžinamas į ankstesnę būseną.

**IF įsijungia ir išsijungia kartu su režimu.** Kai pereini į CW, programa perskaito iš radijo, ar USB išėjimas jau yra IF, ir keičia jį tik jei reikia. Kai išeini iš CW, grąžina jį į garsą (AF) ir patikrina, ar radijas tai padarė. Grįžus į CW, IF įsijungia pati. Jei programa užsidarė blogai ir radijas liko AM, kitą kartą paleidus ji grąžina jį į CW ir praneša. Su **Icom IF 12 kHz: anche in RTTY (beta)** visa tai galioja ir RTTY.

**Kas tave kviečia split režimu.** HF, RUN ir įjungus split, panadapterio stulpelis **Elenco** rodo, kas tave kviečia: šaukinį, dažnį ir stiprumą. Pirma daugikliai ir nauji; jau padaryti yra pilki, pabaigoje. Spustelėjus klausai ten, o šaukinys patenka į lauką; siuntimas lieka vietoje. Skimmeris turi būti įjungtas.

**Transiverio garsas.** Rodo tik apie 3 kHz filtro ruožą. Tai atsarginis variantas, kai nėra nieko kito; čia veikia garso skimeris (7 skyrius).

**Jei pasirinkto šaltinio nėra arba jis sustoja**, panadapteris pats pereina prie atsarginio varianto. Kai šaltinis vėl atsiranda, programa apie tai praneša ir sustabdo panadapterį: kai jums patogu, juostoje paspauskite **Riapri con…** (Atverti iš naujo su…).

> ⚠ Dėmesio: IF lizdas ir 12 kHz IF išbandyti tik su imituotais signalais ir transiveriais. Per pirmą bandymą patikrinkite, ar žinomo dažnio stotis atsiduria reikiamoje vietoje.

Uždarius langą SDR išjungiamas, jei jo nereikia CW.

### IC-7610: I/Q iš USB 3 prievado panadapteriui ir skimeriui

IC-7610 galinėje dalyje turi **USB 3** lizdą, kuris perduoda imtuvo I/Q: 1,92 milijono imčių per sekundę, t. y. apie **±960 kHz** aplink radijo dažnį. YA-CONTEST gali jį naudoti vietoj SDRplay kaip **panadapterio** ir **CW bei RTTY skimerių** šaltinį: tas pats spektras, krioklys, spotų žymės, spustelėjimas = QSY, dešinysis mygtukas = split, mastelis. KB matomas beveik visas diapazonas; UTB, kai radijas veikia transverterio tarpiniu dažniu, skalė rodo tikruosius dažnius (144 MHz, ne 28 MHz) dėl radijo transverterio nustatymo (**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio** (Nustatymai › Transiveris, manipuliatorius ir garsas… › Transverteris › Radijuje)). Skimeriai su IC-7610 veikia maždaug ±200 kHz aplink radijo dažnį (jiems skirtas I/Q sumažinamas iki 480 kS/s, kad neapkrautų kompiuterio). Diversity CW kanalas lieka tik SDRplay.

**Ko reikia.**

- **FTDI D3XX tvarkyklės** (IC-7610 USB 3 lizdas yra FTDI FT60x lustas, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Naudotojas ją įdiegia iš FTDI svetainės (puslapis «D3XX drivers»): Windows – FTD3XX.dll, Linux – libftd3xx.so, macOS – libftd3xx.dylib. **Ji nėra įtraukta į YA-CONTEST**, ir programa ją įkelia tik jei ji yra; be jos IC-7610 panadapteris praneša, kad jos trūksta, o likusi programos dalis veikia kaip visada. Icom tvarkyklę taip pat platina savo I/Q pakete HDSDR programai (reikia patikrinti su įdiegta versija).
- **Gero USB 3 kabelio**, prijungto **tiesiai** prie kompiuterio, be šakotuvo. Jei įrenginys po kurio laiko dingsta, iš naujo prijunkite kabelį arba išjunkite ir vėl įjunkite radiją.
- Radijo CAT, prijungto kaip įprasta (USB 2, LAN ar COM): spektro centras yra per CAT nuskaitytas dažnis.
- Jokia kita programa (HDSDR ar panaši) tuo pat metu neturi laikyti atidaryto I/Q prievado.

**Nustatymai** (**Impostazioni › Radio, keyer e audio… › Panadapter** (Nustatymai › Transiveris, manipuliatorius ir garsas… › Panadapteris)):

- **Sorgente I/Q** (I/Q šaltinis): pasirinkite **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: D3XX biblioteka): tuščia = biblioteka ieškoma standartiniuose keliuose; kitaip failas (pvz., `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) arba ją turintis aplankas. Šalia nurodoma, ar biblioteka rasta;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: centro poslinkis (Hz)) ir **IC-7610: spettro invertito** (IC-7610: apverstas spektras): žr. toliau.

Atidarant panadapterį YA-CONTEST atidaro USB 3 lizdą, įjungia radijo I/Q išvestį (CI-V komanda 1A 0B 01) ir uždarant visada ją išjungia (1A 0B 00), taip pat išeinant iš programos. Jei radijo nėra arba kabelis atsijungia, panadapteris tai parašo ir pats bando iš naujo kas 3 sekundes. Kai radijas keičia dažnį, spektro centras seka paskui, o krioklys slenka į šoną, užuot pradėjęs iš naujo.

**Patikrinti per pirmąjį bandymą su radiju.** Dviejų dalykų nepavyko išbandyti be IC-7610:

1. **Kur yra centras.** YA-CONTEST I/Q centru laiko per CAT nuskaitytą radijo dažnį (VFO MAIN). Suderinkite žinomą signalą (švyturį, kalibratoriaus nešlį, CW stotį nuliniu mušimu) ir pažiūrėkite, ar oranžinė radijo linija patenka ant signalo. Jei signalas atrodo pasislinkęs pastoviu dydžiu, skirtumą įrašykite į **spostamento del centro (Hz)** (centro poslinkis (Hz)) (teigiamas, jei I/Q centras yra virš radijo dažnio). Taip pat patikrinkite, ar I/Q seka MAIN ar SUB imtuvą ir radijo rodomą dažnį (pavyzdžiui, CW režime ar su RIT); jei seka SUB, darbo dažnį laikykite MAIN imtuve.
2. **Apverstas spektras.** Pakelkite radijo dažnį keliais kHz: signalai spektre turi pasislinkti į kairę. Arba nustatykite radiją keliais kHz žemiau žinomo signalo: jis turi atsirasti į dešinę nuo oranžinės linijos. Jei yra atvirkščiai, pažymėkite **spettro invertito** (apverstas spektras).

**Linux: USB įrenginio teisės.** Be teisių IC-7610 matomas, bet neatsidaro (panadapteris tai praneša). Kaip administratorius sukurkite failą `/etc/udev/rules.d/60-ic7610.rules` su eilute, kuri suteikia prieigą jūsų naudotojo grupei, o ne visiems (jokio `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Tada `sudo udevadm control --reload-rules && sudo udevadm trigger`, patikrinkite, ar esate grupėje (`groups`; jei ne: `sudo usermod -aG plugdev $USER` ir prisijunkite iš naujo), ir iš naujo prijunkite kabelį. Vietoj `plugdev` galite naudoti atskirą grupę, kuriai priklauso tik jūsų naudotojas.

> ℹ Pastaba: USB 3 lizdo protokolas (CI-V komandos kanalu 0x02, atsakymai 0x82, 16 bitų I/Q 0x84) yra tas, kurį aprašė Christopho Bergo DF7CB projektas ic7610ftdi (MIT licencija). Aplinkoje nustačius YA_FAKE_IC7610=1, IC-7610 panadapteris naudoja imituotą radiją, kad sąsają būtų galima išbandyti be radijo.

### Transverteris

**Impostazioni › Radio, keyer e audio… › Transverter** (Nustatymai › Transiveris, manipuliatorius ir garsas… › Transverteris):

- **Sulla radio** (Ant transiverio): transiveris dirba tarpiniu dažniu (pvz., 28 MHz), o transverteris perkelia į diapazoną (pvz., 144 MHz su 116 MHz osciliatoriumi). Programa rodo, registruoja ir siunčia į klasterį tikrąjį dažnį; kai keičiate dažnį (bandmap, šaukinio laukas, makrokomandos), transiveris gauna teisingą tarpinį dažnį.
- **SDR sulla IF della radio** (SDR ant transiverio tarpinio dažnio) (numatytai įjungta): SDR, prijungtas prie transiverio transverterio tarpinio dažnio, atlieka tą pačią atimtį, RF − osciliatorius: esant 144,350 MHz ir 116 MHz osciliatoriui SDR eina į 28,350 MHz, ne į 144,350.
- **Sull'SDR** (Ant SDR): SDR, priimantis už savo transverterio (turi pirmenybę prieš aukščiau esantį langelį).
- **Oscillatore sopra** (Osciliatorius viršuje): transverteriams, kuriuose tikrasis dažnis yra osciliatorius minus tarpinis dažnis.

### Švyturiai (beacons)

**Impostazioni › Radio, keyer e audio…** (Nustatymai › Transiveris, manipuliatorius ir garsas…) langelis **Beacon** (Švyturys) (numatytai įjungtas) blokuoja siuntimą švyturių ruožuose: 144,400–144,500, 432,400–432,490 ir 1296,800–1296,994 MHz (tikrasis dažnis, ir su transverteriu). Ten galima nueiti paklausyti, kad patikrintumėte dažnį; jei bandote siųsti (makrokomandos, CW, balsas, TUNE), pasirodo įspėjimas ir transiveris nepereina į siuntimą.

### PTT ir delsos

| PTT | Kaip |
|---|---|
| cat | CAT komanda transiveriui |
| dtr / rts | **Porta PTT** (PTT prievadas) linija; tuščias = CW prievadas, jei CW per DTR/RTS (pvz., DTR = CW, RTS = PTT), kitu atveju CAT prievadas |
| vox | programa nesiunčia jokios komandos |

| Delsa | Numatytoji | Ką daro |
|---|---|---|
| Ritardo PTT → CW (PTT → CW delsa) | 50 ms | laukimas tarp PTT ir pirmojo CW ženklo (transiveris ir stiprintuvo relė) |
| Ritardo PTT → RTTY (PTT → RTTY delsa) | 150 ms | mark tonas (AFSK) arba PTT įjungtas ant mark (FSK) prieš pirmąjį simbolį |
| Ritardo PTT → voce (PTT → balso delsa) | 100 ms | makrokomandų lange; skaičiuojama dalis, kurios PTT dar nelaukė |
| Coda del PTT (PTT uodega) | 30 ms | PTT lieka įjungtas pasibaigus pranešimui |

### TUNE

Mygtukas **TUNE** siunčia nešlį tiek sekundžių, kiek nurodyta **TUNE (secondi)** (TUNE, sekundės; numatytasis 5, nuo 1 iki 60). Norėdami sustabdyti, dar kartą paspauskite TUNE arba Esc.

| Režimas | Ką siunčia |
|---|---|
| CW, SSB | transiveris persijungia į CW su nuspaustu raktu; su audio manipuliatoriumi – nepertraukiamas tonas CW pitch dažniu, transiveris lieka SSB |
| tik CW per CAT | pastovus nešlys RTTY režime, ant mark, su PTT |
| RTTY | AFSK režime tik mark tonas; FSK režime PTT įjungtas, linija ramybės būsenoje ant mark |

Baigus derinti, transiveris grįžta į ankstesnį režimą.

### Stiprintuvai

Transiverio lango skiltis **Amplificatore** (Stiprintuvas):

| Modelis | Ryšys |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM S serija (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200 arba tinklas |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400 arba tinklas |
| FlexRadio PowerGenius XL | tinklas |

Būsena rodoma apatinėje juostoje: OPER/STBY/TX, diapazonas, galia, SWR, temperatūra ir galimas gedimas (su ⚠, aliarmo spalva). **Spustelėjimas** ant būsenos: OPER/STBY. **Ctrl+spustelėjimas**: aliarmų atstatymas. Su **Banda automatica** (Automatinis diapazonas) stiprintuvas seka transiverio diapazoną, bet niekada siuntimo metu.

> ⚠ Dėmesio: Stiprintuvų protokolai išbandyti su simuliatoriais, sukurtais pagal oficialius dokumentus, o ne su tikru stiprintuvu. Išsamiau `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Stiprintuvo diapazonai

Stiprintuvas dirba tik **leidžiamuose** diapazonuose: tuose, kuriuos apima modelis, atėmus tuos, kuriuos išskiriate **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Nustatymai › Transiveris, manipuliatorius ir garsas… › Stiprintuvas › Stiprintuvui išskirti diapazonai) (pavyzdžiui, 6 m be antenos arba 60 m, jei ten nenorite stiprintuvo: Italab 60 m eina per 40 m filtrą, ir tai jūsų pasirinkimas).

| Modelis | Apimami diapazonai |
|---|---|
| ACOM S serija, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, įskaitant 60 m |
| ACOM 2000A | 160–10 m, be 60 ir 6 m |
| PowerGenius XL | 160–6 m, be 60 m |

Kai transiveris pereina į neleidžiamą diapazoną, veikiama pagal **Fuori dalle bande ammesse** (Už leidžiamų diapazonų):

- **STBY automatico** (Automatinis STBY) (numatytasis): stiprintuvas pereina į STBY ir siunčiama be jo; jokios diapazono komandos tam diapazonui. Prieš kiekvieną programos siuntimą (CW, RTTY, balsas, CW klaviatūra) programa laukia, kol stiprintuvas patvirtins STBY: jei per sekundę nepatvirtina, nesiunčiama.
- **Blocca la trasmissione del programma** (Blokuoti programos siuntimą): jokio PTT, kol negrįšite į leidžiamą diapazoną.
- **Solo avviso** (Tik įspėjimas).

Su **Rimetti OPER** (Grąžinti OPER) stiprintuvas grįžus į leidžiamą diapazoną pats grįžta į OPER, bet tik jei STBY buvo nustatęs programa, be aliarmų ir stiprintuvui patvirtinus teisingą diapazoną. Siunčiant niekada nesiunčiamos diapazono, STBY ar OPER komandos.

Varžybų diapazonai **niekada neblokuoja** stiprintuvo: ne varžybų metu dirbama ir diplomams, įskaitant WARC ir 60 m. Su **Avvisa quando la banda non è del contest aperto** (Įspėti, kai diapazonas nepriklauso atidarytoms varžyboms) pasirodo tik įspėjimas.

> ⚠ Dėmesio: Programa kontroliuoja tik tuos siuntimus, kurie eina per ją. Kojinio jungiklio PTT, VOX ar prie transiverio prijungtas raktas bei stiprintuvai, kurie patys seka transiverį (CAT, BCD, Flex), išvengia kontrolės: programa gali tik perjungti stiprintuvą į STBY. Patikimam blokavimui reikia aparatinės įrangos (pavyzdžiui, KPA500 ir KPA1500 INHIBIT linijos).

#### ACOM 2000A: įšilimas, aukšta įtampa ir «neatsako»

Įjungus 2000A lempos šyla **2,5 minutės** (ACOM instrukcija, 4.1 p.; trumpiau, jei įjungiate per minutę po išjungimo). Tuo metu stiprintuvas lieka STBY ir siunčiama tik transiveriu.

- Apatinėje juostoje rodoma **RISCALDAMENTO 2:13** (įšilimas) su atgaline atskaita. Atskaita prasideda nuo stiprintuvo pranešimo «įjungimas atliktas» arba nuo programos išsiųsto įjungimo impulso.
- **OPER lieka užblokuotas**, kol stiprintuvas nepatvirtina aukštos įtampos: pranešimas «HV ON», perėjimas į OPERATE arba išmatuota aukšta įtampa virš 1000 V. Jei atskaita pasiekia nulį be patvirtinimo, juosta rodo **RISCALDAMENTO: attesa alta tensione** (įšilimas: laukiama aukštos įtampos) ir OPER lieka užblokuotas. Spustelėjus OPER parodoma priežastis.
- Jei programa prisijungia prie jau įjungto 2000A, aukšta įtampa iš matavimų gaunama per porą sekundžių (pora «pl» nuosekliuose matavimuose). Kol ji negauta, juosta rodo **HV non confermata** (HV nepatvirtinta).
- Po išjungimo (komanda arba nuotolinio pulto mygtuku) rodoma **RAFFREDDAMENTO** (aušinimas) su praėjusiomis minutėmis: ventiliatoriai sukasi, kol stiprintuvas pats išsijungia.

**Amplificatore non risponde: è acceso?** (Stiprintuvas neatsako: ar jis įjungtas?) Jei stiprintuvas (ACOM S arba 2000A) 5 sekundes nieko nesiunčia, rodomas šis įspėjimas. Jei programa moka jį įjungti (DTR/RTS linijos, numatytai abi), įspėjimas turi mygtuką **Accendi** (Įjungti): jis siunčia impulsą prievado DTR/RTS linijomis (3 sekundės 2000A, 1 S serijai). 2000A protokolas neturi įjungimo komandos: reikia kabelio, kuris DTR/RTS veda į įjungimo įėjimą. Kol stiprintuvas tyli, ir **spustelėjimas ant stiprintuvo būsenos** jį įjungia, o ne perjungia OPER/STBY. Po išjungimo komanda įspėjimas nerodomas, bet spustelėjimas įjungimui lieka.

**2000A klaidų pranešimai.** Stiprintuvas siunčia klaidas kaip numerį (Exx) ir parametrą. Nei protokolas, nei oficiali instrukcija nenurodo, kokį tekstą atitinka kiekvienas numeris, todėl juosta rodo «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Klaida Exx (parametras yy): pranešimas yra ACOM nuotolinio pulto ekrane). Tikrasis tekstas yra ekrane. Žemiau – ACOM 2000A instrukcijos (2020 m. liepa) 8-1 lentelės pranešimai, išversti, su rekomenduojamu sprendimu. Įspėjimai V1–V4 (nuimkite žadinimą, per stiprus žadinimas, prarasti naudotojo duomenys, baterijos įspėjimas) jau turi savo pavadinimą.

| Pranešimas ekrane | Lietuviškai | Ką daryti |
|---|---|---|
| ADC - OVERFLOW | A/D keitiklis už skalės ribų | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | antenos valdymo bloko gedimas | patikrinkite kabelį tarp INTERFACE lizdo ir antenos bloko |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | antenos relė uždaryta (arba atidaryta), kai neturėtų būti | CTR |
| ARC FAULT | išlydis (lankas) | bandykite dar kartą; patikrinkite kabelį, perjungiklį, anteną ir įžeminimą (laisvi kontaktai, izoliacija) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | automatinė apsauga: žadinimas nuimtas | žadinimas nebuvo nuimtas per 10 s po «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | diapazonų perjungiklio gedimas | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | gedimas arba per žema poslinkio įtampa | SP5; CTR |
| CAT CONNECTION FAULT | CAT ryšio gedimas | patikrinkite CAT kabelį ir stiprintuvo bei transiverio CAT nustatymus |
| COVER INTERLOCK OPEN | dangčio apsauginis jungiklis atidarytas | patikrinkite dangtį; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF netinkamu metu | galia indukuota iš netoliese esančio siųstuvo? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | žadinimo dažnis už diapazono ribų | patikrinkite transiverio dažnį; SP5 |
| DRIVE POWER TOO HIGH | per stiprus žadinimas | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | per didelė ekraninio tinklelio / anodo srovė | RPA |
| FREQUENCY VIOLATION | neleistinas dažnis | reikia pardavėjo leidimo tam diapazonui (licencija) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | per karštas priekinės / galinės lempos išeinantis oras | oro įėjimai (gale) ir išėjimas (virš lempų) laisvi; RPA |
| G1: EXCESSIVE GRID CURRENT | per didelė valdymo tinklelio srovė | RPA |
| G2: CURRENT TOO HIGH | per didelė ekraninio tinklelio srovė | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | ekraninio tinklelio grandinės gedimas | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | ekraninio tinklelio įtampa per aukšta / per žema | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | kaitinimo srovė / įtampa už ribų | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | kaitinimas įjungtas prieš prasidedant laukimo laikui | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | aukšta įtampa per aukšta / per žema | RETE |
| HV TOO LOW AT POWER ON | per žema aukšta įtampa įjungiant | patikrinkite transformatoriaus prijungimą (ACOM instrukcija, 2.3 p.); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | ekraninio / valdymo tinklelio / anodo srovė yra, kai turėtų būti nulis | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | įėjimo relė uždaryta, kai turėtų būti atidaryta | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | LOAD / TUNE kondensatoriaus gedimas | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | prarasti išsaugoti duomenys: patikrinkite bateriją | ACOM instrukcija, 8.2 p. |
| LOW BATTERY DATA IS IN DANGER | išsikrovusi baterija, duomenims gresia pavojus | ACOM instrukcija, 8.2 p. |
| LOW AIRFLOW | nepakankamas oro srautas | laisvi oro įėjimai; RPA |
| LOW GAIN | mažas stiprinimas | RPA; patikrinkite kabelį tarp transiverio išėjimo ir stiprintuvo įėjimo |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | mikroprocesoriaus konfliktas / QSK gedimas | SP5 (QSK atveju ir CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | variklių įtampa per aukšta / per žema | RETE (per žema: patikrinkite ir transformatorių) |
| REFLECTED POWER TOO HIGH | per didelė atspindėta galia | patikrinkite kabelį, perjungiklį, anteną ir įžeminimą; suderinkite anteną mažiausiam SWR arba naudokite derintuvą; išbandykite kitą anteną; RF indukuota iš netoliese esančio siųstuvo? |
| REMOVE AND REDUCE DRIVE POWER | nuimkite ir sumažinkite žadinimą | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF ant anodo / tinklelyje, kai turėtų būti nulis | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | ekrano įtampa yra prieš pasibaigiant laukimui | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | vidinis maitinimas už ribų | RETE |

Santrumpos: **SP5** = išjunkite stiprintuvą 5 minutėms ir bandykite dar kartą; **RPA** = sumažinkite transiverio žadinimą ir atlikite AUTO TUNE; **RETE** = patikrinkite tinklo įtampą ir ar ji atitinka įtampos perjungiklį; **CTR** = patikrinkite valdymo kabelį nuo transiverio iki KEY-IN įėjimo.


### Sukimo įrenginiai

Nuo vieno iki keturių sukimo įrenginių, **Nustatymai › Antenų sukimo įrenginiai…**. Ankstesnėse versijose sukonfigūruotas įrenginys pats tampa sukimo įrenginiu 1. Be sukimo įrenginių pagrindinis langas lieka toks, koks buvo.

| Tipas | Ryšys |
|---|---|
| YA-ROT šiame kompiuteryje | UDP komandos 12000 prievadu ir grąžinama padėtis 12001 prievadu (YA-ROT turi būti įjungtas «PstRotator» klausymas) |
| YA-ROT serveris tinkle | rotctld protokolas: prievadas 4533 pirmajam sukimo įrenginiui, 4534 antrajam… |
| Nuotolinė stotis (IP-TRX-CTRL) | serverio sukimo įrenginys 1–4 arba visi kartu, tuo pačiu ryšiu kaip transiveris (serveris 0.6.5 arba naujesnis) |
| Hamlib | sukimo įrenginio Hamlib modelis ir prievadas |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | nuoseklusis prievadas |
| PstRotator | UDP komandos (numatytasis 127.0.0.1:12000) |
| N1MM formatas | UDP, prievadas 12040 |

**Kiekvienam sukimo įrenginiui**: pavadinimas, spalva (rodyklė ir lapelis žemėlapyje), **aptarnaujami diapazonai** (nepažymėta nieko = visi), lapelio plotis, dvikryptė antena, rodmens pataisa, **poslinkis**, kai sukami kartu (180 = antena sumontuota atbulai), vietos kampas (jei įrenginys tai turi). **Rampa** leidžia sukimo įrenginiui pradėti ir sustoti švelniai: 50 % greičio, tada 75 %, tada 100 %, o prieš pasiekiant tikslą – atvirkščiai, kiekvienos atkarpos sekundės pasirenkamos. Ji veikia su Yaesu GS-232B ir su rotctld (YA-ROT server): kiti valdikliai neturi greičio komandos.

**Skydelis.** Eilutė po transiverio juosta: kairėje valdomas sukimo įrenginys (**Visos** = naudojamo diapazono įrenginiai), ranka įrašomi laipsniai (su vietos kampu: `120/35`), **±°** (žingsniai po 1, 2, 5 ir 10 laipsnių abiem kryptimis: paeiliui spaudžiant jie sumuojasi), **→ DX**, **LP** (ilgasis kelias), **⟲** ir **⟳** (laisvas sukimas) ir **STOP**; toliau po langelį kiekvienam įrenginiui su krypčių rože, padėtimi, tikslu ir, jei jų keli, savais **→ DX** ir **STOP**. Išjungiamas kortelėje **Parinktys**. Naudojant **laisvą sukimą**, antena sukasi ta kryptimi, kol paspaudžiate STOP, arba iki galinės atramos ar uždrausto sektoriaus krašto; reikia sukimo įrenginio, kuris praneša savo padėtį. Nuo 50 MHz šalia STOP atsiranda įspėjimas, kai įrašyta stotis yra už spindulio ribų, arba VHF modulio patariama kryptis: **Sukti** nuveda anteną ten. Parinktyse įjungus **Stiprus vėjas** (numatyta išjungta), programa kas ketvirtį valandos nuskaito vėją iš Open-Meteo ir, viršijus ribą, pasiūlo pasukti anteną pavėjui; pati ji antenos nejudina.

| Klavišas | Ką daro |
|---|---|
| Alt+L / Alt+Shift+L | pasuka diapazono sukimo įrenginius į stotį, esančią šaukinio lauke / ilguoju keliu |
| Ctrl+Shift+B | **sustabdo visus sukimo įrenginius** |

**Draudžiami sektoriai.** Rašomi laipsniais, pagal laikrodžio rodyklę, atskirti «;»: `300-20; 90-110`. Sukimo įrenginys ten nesisuka ir, jei valdomas tiesiogiai, renkasi kelią, kuris jų nekerta; jei tokio nėra, jis nejuda ir programa apie tai praneša. Su YA-ROT, PstRotator, N1MM formatu ir nuotoliniu serveriu tikrinamas tik tikslas, nes kelią parenka jie patys.

**Sauga.** Jei sukimo įrenginiui duota komanda, bet padėtis nesikeičia 10 sekundžių, arba jis sukasi ilgiau nei 120 sekundžių, programa jį sustabdo ir įspėja (**Sukimo įrenginys užstrigo** ir **Ilgiausias sukimas**, 0 = kontrolė išjungta). Reikia sukimo įrenginio, kuris praneša savo padėtį.

Jei rotatorius visai nepajuda, komanda galėjo pasimesti: programa ją pakartoja du kartus su įspėjimu, prieš sustabdydama rotatorių. Bendras laikas iki sustabdymo nesikeičia.

> ℹ Svarbu: STOP ir programos patikros nepakeičia sukimo įrenginio galinių jungiklių.

**Automatinis sukimas** (kortelė **Parinktys**): pasirenkama atskirai KB, 50 ir 70 MHz ir nuo 144 MHz, iš **niekada**, **tik jei už spindulio ribų** ir **visada**. KB numatyta **niekada**, o kas buvo jį įjungęs anksčiau, tam jis lieka nuo 50 MHz. Kai stoties, esančios šaukinio lauke, lokatorius žinomas (įrašytas, iš call history arba iš KST pokalbių), po 1,2 sekundės be rašymo sukimo įrenginys pasisuka jos link; esant mažesniam nei 3° skirtumui jis nejuda. Varžybose per Mėnulį antena pati niekada nesisuka: ten sukimo įrenginių skydelyje yra **Mėnulis**. Vienu spustelėjimu antena pradeda sekti Mėnulį azimutu ir, jei įrenginys tai turi, vietos kampu, pasislinkdama kas 2° (žingsnis ir mažiausias aukštis yra parinktyse); jei Mėnulis žemai, ji laukia, kol jis pakils. STOP arba bet kuri kita sukimo įrenginio komanda sekimą išjungia. Mygtukas atsiranda varžybose, kurių pavadinime yra EME arba MOON, pavyzdžiui, ARRL EME.

**Eiga ir persidengimas (overlap).** Eigos pradžia ir pabaiga pagal numatymą yra 0 ir 360°. Kai kurie sukimo įrenginiai sukasi daugiau nei pilną ratą, iki 450° (pvz., Yaesu G-450/G-800/G-1000 su GS-232, daug SPID): kai **Eigos pabaiga** viršija 360, programa renkasi **trumpiausią kelią** nuo dabartinės padėties. Jei antena ties 400° (t. y. 40° persidengime) ir prašote 30°, įrenginys suksis į 390°, o ne grįš atgal 370°; iš 350° link 10° eis per šiaurę ir sustos ties 370°. Taikoma GS-232, SPID, EasyComm ir Hamlib (patikrinkite, ar modelis priima daugiau nei 359°). **Galinė atrama pietuose** skirta sukimo įrenginiams, kurie pereina per šiaurę. YA-ROT, PstRotator ir nuotolinis serveris eigą valdo patys.

### SO2R: OTRSP įrenginys

YA-CONTEST valdo SO2R perjungiklius protokolu **OTRSP** (K1XM Open Two Radio Switching Protocol): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI ir panašius. Nustatoma **Impostazioni › Radio, keyer e audio › SO2R** (Nustatymai › Transiveris, raktas ir garsas › SO2R).

| Laukas | Numatytasis | Ką daro |
|---|---|---|
| Dispositivo (Įrenginys) | jokio | OTRSP |
| Porta COM del dispositivo (Įrenginio COM prievadas) | | perjungiklio nuoseklusis prievadas (ir virtualus) |
| Velocità (Greitis) | 9600 | 9600 8N1 pagal protokolą |
| Cuffie (Ausinės) | tik transiveris su fokusu | mono (RX1/RX2), stereo su 1 transiveriu kairėje (RX1S/RX2S), atvirkštinis stereo (RX1R/RX2R) |
| Banda al dispositivo (Diapazonas įrenginiui) | išjungta | kiekvieną kartą keičiant diapazoną siunčia BAND1 ir AUX1 su Yaesu BCD kodu (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), pagalbiniams išėjimams, naudojamiems kaip diapazonų dekoderis |

Ką daro programa:

- Paleidžiant paklausia pavadinimo ir programinės įrangos versijos (**?NAME**, **?FW**) ir rodo juos juostoje; kai kurie įrenginiai neatsako, o komandos vis tiek siunčiamos. Tada siunčia **TX1** ir ausinių pasirinkimą transiveriui su fokusu.
- **Prieš kiekvieną programos siuntimą** (CW, RTTY, balsas, TUNE) perkelia siuntimo fokusą į siunčiantį transiverį (TX1/TX2) ir laukia 20 ms relėms. **Niekada siuntimo metu**: komanda atmetama.
- Ausinės seka transiverį su fokusu, pasirinktu būdu. Jei įrenginys nemoka stereo arba atvirkštinio, naudoja tai, ką moka (protokolo taisyklė).
- Jei įrenginys prašo nutraukti siuntimą (įvykis **$AB**, pavyzdžiui, nes per PTT jo skydelyje perjungėte transiverį), programa jį nutraukia.
- PTT ir CW gali eiti to paties prievado RTS (PTT) ir DTR (CW) linijomis: pasirinkite tą prievadą PTT (rts) ir CW (dtr) kortelėje **Trasmissione** (Siuntimas).

**Prova manuale** (Rankinis bandymas): mygtukas **Prova manuale…** atidaro skydelį su TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, išėjimu AUX1 ir užklausomis «?» (ping), ?NAME, ?FW, ?TX ir ?RX. Apačioje yra žurnalas to, kas eina per prievadą. Naudoja jau įjungtą įrenginį arba atidaro lange pasirinktą prievadą.

> ⚠ Dėmesio: Šiandien YA-CONTEST valdo **tik vieną transiverį**: fokusas visada ant 1 transiverio, o 2 transiverį galima išbandyti tik iš rankinio skydelio. Pilnam SO2R trūksta antro transiverio (CAT), antros įvesties eilutės, klavišų fokusui ir stereo perjungti (kaip Ctrl+Alt DXLog) ir pakaitinio CQ dviem transiveriais. Protokolas išbandytas su imituotu įrenginiu, ne su tikru perjungikliu.

## 11. Klasteris ir spotai

Lange **Impostazioni › Rete…** (Nustatymai › Tinklas…), skiltyje **Cluster / RBN / skimmer**, pasirinkite mazgą iš sąrašo: 58 viešieji mazgai su CW/RTTY skimeriais (failas `data/clusters.csv`), pirmiausia RBN serveriai, po to Italijos mazgai, Europos mazgai ir likęs pasaulis. Šalia pavadinimo nurodytas skimerio tipas. Arba pasirinkite vieną iš dviejų **indirizzi tuoi** (savų adresų; host:prievadas). Su **Connetti all'avvio** (Prisijungti paleidžiant) programa prisijungia jūsų šaukiniu; pagal numatytuosius nustatymus išjungta.

| Veikla | Rekomenduojamas mazgas |
|---|---|
| CW varžybos | artimas mazgas su CW skimeriu |
| RTTY varžybos | `telnet.reversebeacon.net:7000` arba klasteris su įjungtu RTTY (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

Varžybų metu RBN srautas siekia šimtus spotų per minutę: geriau artimas mazgas su filtrais serverio pusėje. Filtrų komandos pateiktos `docs/CLUSTER.md`.

### Bandmap

Skydelis **Bandmap e cluster** (Bandmap ir klasteris) rodo dabartinio diapazono paskutinių 30 minučių spotus (ne daugiau kaip 200) jų dažnyje, vertikalioje liniuotėje kaip QARTest:

- **liniuotė kairėje** su dažniais; **spustelėjimas liniuotėje**: transiveris pereina į tą dažnį (patarimas po pele rodo, kur);
- **oranžinė linija**: transiverio dažnis; bandmap seka jį;
- **pelės ratukas**: slenka diapazonu; **Ctrl + ratukas** arba mygtukai **+ / −** pavadinime: mastelis (pasirinkimas išlieka);
- artimos etiketės nepersidengia: jos nusileidžia viena eilute žemiau, su brūkšneliu, rodančiu tikrąjį dažnį;
- visuose automatiniuose išdėstymuose bandmap yra pirmasis stulpelis kairėje;
- **Ctrl+A**: parodo arba paslepia bandmap (dideliame išdėstyme stulpelis užsidaro ir žurnalas praplatėja);
- **Impostazioni › Rete…** (Nustatymai › Tinklas…), skyriuje **Band map**: **tvarka** (dažniai didėjantys arba mažėjantys iš viršaus į apačią) ir **laisvi tarpai**: jei langelis pažymėtas, diapazono sritys, nutolusios nuo bet kurio spoto bent 500 Hz (CW, RTTY, skaitmeniniai) arba 3,5 kHz (SSB, AM, FM), nuspalvinamos pasirinkta spalva (numatyta permatoma žalia, #3338B000); abi reikšmės keičiamos ten. Jie skaičiuojami tik iš gautų spotų: tarpas be spotų eteryje nebūtinai laisvas;

- spalvos kaip N1MM: žaliai tie, kurie verti bent dviejų skirtingų daugiklių, raudonai tie, kurie verti vieno, žydrai nauji, pilkai perbraukti pakartotiniai; blankiai pilkai (neperbraukti) stotys, su kuriomis nuostatai neleidžia jums užmegzti ryšio (ARRL DX iš Italijos: visi, kas nėra W/VE). Jos lieka matomos, laisvose CQ vietose laikomos užimtais dažniais, o Ctrl+Aukštyn/Žemyn jas praleidžia; būsena perskaičiuojama pagal žurnalą po kiekvieno pakeitimo, pagal diapazoną ir režimą; Daugikliai išryškinti: šaukinys vientisame žaliame arba raudoname fone.
- **spoto komentaras svarbus**: programa iš jo nuskaito atidarytoms varžyboms reikalingas apsikeitimo reikšmes ir pagal jas nusprendžia, ar spotas yra daugiklis. Ji atpažįsta IOTA nuorodas («IOTA EU-123», «EU123», «EU-123 Isle of X»), lokatorius («JN61FW»; kai yra du lokatoriai pavidalu «IO91<ES>JN70», galioja antrasis – spotintos stoties), CQ zonas («Z14», «zone 14», «CQZ 14») ir ITU zonas («ITU 28»), varžybų sąrašų kodus (provincijos, JAV valstijos, VE provincijos, sekcijos…), kai komentare yra tik vienas arba yra raktinis žodis («PROV NA», «STATE IN», «DOK P03»). Įprasti žodžiai, panašūs į kodus (IN, OR, ME, NA, TO…), galioja tik po raktinio žodžio. Ką pasakė spotas, lieka žinoma tai stočiai net tada, kai vėliau ateina spotas be komentaro (pvz., iš RBN); jei komentaras nieko nesako, galioja žurnalas, call history, šalis (IOTA) ir žinomi lokatoriai;
- IOTA varžybose šalia šaukinio rodoma nuskaityta nuoroda; jei daugiklis jau užmegztas spoto režimu, bet tame pačiame diapazone trūksta kitu režimu, parodoma **→SSB** (arba **→CW**), o atėjus spotui apačioje trumpas pranešimas («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Tai galioja visoms varžyboms, kurių daugikliai skaičiuojami pagal režimą;
- spotai iš varžybose nenaudojamų diapazonų nepriimami; spotai varžybose nenaudojamais režimais nerodomi (režimas yra spote nurodytas, kitu atveju nustatomas pagal dažnį);
- **spustelėjimas** ant spoto: QSY, šaukinys į lauką ir perjungimas į S&P, kaip N1MM;
- **Ctrl+↑ / Ctrl+↓**: ankstesnis arba kitas spotas diapazone, praleidžiant pakartotinius ir filtrų paslėptus spotus;
- **siuntimo metu** (CW, RTTY ar balso pranešimas, CW klaviatūra, įjungtas PTT arba transiveris, pranešantis apie TX) spustelėjimai ant spotų ir liniuotės, Ctrl+↑/↓, spustelėjimai ant panadapterio žymių ir spektro bei VHF modulio prašomi QSY **neperderina transiverio**: rodomas tik įspėjimas «In trasmissione: QSY bloccato» (Siunčiama: QSY užblokuotas). Taip neatsargus spustelėjimas nepakeičia dažnio (ir stiprintuvo ar diapazonų dekoderio diapazono), kol eina RF.

**Filtrai.** Mygtukas **Filtri** (Filtrai) band map pavadinime atidaro meniu; pasirinkimai išlieka tarp paleidimų ir galioja ir panadapterio žymėms (bei VHF modulio panadapteriui) ir Ctrl+↑/↓:

- **Rodyti dirbtas stotis jų dažnyje**: S&P režimu dirbtos stotys lieka band map ten, kur jas dirbote, tiek laiko, kiek pasirinkta **Laikyti dirbtas stotis** (numatyta 1 valanda). Jei klasterio spotas rodo jas kitur, jos iškart perkeliamos. Run režimu padaryti QSO nežymimi: ten dažnis yra jūsų;
- **Žymėti panadapteryje matomus balsus (SSB?)**: žr. panadapterį;
- **Atmesti FT8 ir FT4 spotus**: numatytai įjungta, pašalina spotus, kuriuos kai kurių klasterių FT8 skimmer dešimtimis siunčia tame pačiame dažnyje. Jie atpažįstami iš režimo, komentaro arba dažnio. Netaikoma, jei dirbate FT8 ar FT4 režimu arba vien skaitmeninėse varžybose;
- **Nascondi i doppi** (Slėpti pakartotinius);
- **Nascondi i già collegati (banda e modo)** (Slėpti jau užmegztus (diapazonas ir režimas)): ir stotis, kurias taisyklės leistų užmegzti dar kartą;
- **Solo moltiplicatori** (Tik daugikliai);
- **Punti minimi** (Mažiausi taškai): tik spotai, kurie būtų verti bent tiek taškų (stotys, su kuriomis negalima užmegzti ryšio, dingsta);
- **šaltiniai**: klasterio spotai, klasterio RBN ir skimmer, šio kompiuterio skimmer, ON4KST pokalbiai (tik panadapteris);
- **Mostra tutto** (Rodyti viską) panaikina filtrus.
- **Įspėti, kai paskelbiamas mano spotas**: įspėjimas, kai jūsų šaukinys pasirodo klasteryje, kol kviečiate CQ, ypač jei dažnis ar šaukinys neteisingi. Pagal numatymą įjungta. Jei jūsų kategorijos nuostatai draudžia klasterį, šios funkcijos nenaudokite.

Įjungus filtrą mygtukas paryškinamas ir rodo, kiek spotų slepia, pvz., «Filtri (12)». Pilkos stotys, su kuriomis negalima užmegzti ryšio, lieka matomos, kol jų nepašalina filtras. Paslėpti spotai **vis tiek skaičiuojami** kaip užimti dažniai laisvose CQ vietose: paslėptas pakartotinis nesukuria laisvos vietos ten, kur eteryje kažkas yra.

Be klasterio skydelyje rašoma «Cluster non collegato: Impostazioni › Rete.» (Klasteris neprijungtas: Nustatymai › Tinklas.).

**Spoto siuntimas.** Makrokomanda `{SPOT}` (numatytoji CW F10) siunčia `DX frequenza nominativo` (DX dažnis šaukinys) lauke esančiam šaukiniui.

### Diapazonų atsivėrimai (pagal spotus)

**Rodinys › Diapazonų atsivėrimai (pagal spotus)…** rodo kiekvienam HF diapazonui ir žemynui, kiek skirtingų stočių girdėta iš jūsų žemyno per pastarąsias 10 minučių ir kaip tai kito per pastarąsias 3 valandas. Kai stočių bent 5, diapazonas paryškinamas: jis atviras. Spustelėjus diapazoną, transiveris pereina į jį. Reikia prijungto klasterio, geriausia su RBN.

### Kur mane girdi (RBN)

**Rodinys › Kur mane girdi (RBN)…** parodo, kurie skimeriai girdi jūsų CQ: kiekvienam diapazonui ir žemynui – kiek jų per pastarąsias 15 minučių, signalo stiprio medianą ir pastarųjų 3 valandų eigą. Žemiau yra skimerių sąrašas, pradedant stipriausiu. Tai padeda pasirinkti diapazoną ir anteną arba pamatyti, ar verta keisti dažnį. Skimeriai girdi tik CW ir RTTY, ir reikia klasterio mazgo, siunčiančio RBN spotus.

## 12. Keli operatoriai

Kelios YA-CONTEST kopijos tinkle dalijasi žurnalu, su siuntimo interlock. Nustatoma **Impostazioni › Rete…** (Nustatymai › Tinklas…), skiltyje **Multi-operatore (più PC in rete)** (Keli operatoriai, keli kompiuteriai tinkle).

1. Visos darbo vietos atidaro tas pačias varžybas.
2. Vienoje darbo vietoje: **Collega più postazioni** (Sujungti kelias darbo vietas) įjungta, **Questa postazione** (Ši darbo vieta) = principale (pagrindinė).
3. Kitose: secondaria (antrinė), su **Indirizzo della principale** (Pagrindinės darbo vietos adresas; pvz., 192.168.1.10).
4. **Nome della postazione** (Darbo vietos pavadinimas) kiekvienoje skirtingas (pvz., RUN1, MULT; tuščias = kompiuterio pavadinimas).
5. Visose tas pats **Porta TCP** (TCP prievadas; numatytasis 12070) ir tas pats **Parola segreta** (Slaptažodis).
6. **Trasmettitore** (Siųstuvas): 1 (run) arba 2 (mult / TX2).

Kiekvienos darbo vietos QSO patenka į kitų žurnalą; taip pat ir pakeitimai bei ištrynimai. Jau užpildytas žurnalas pradedamas pirmuoju sinchronizavimu. Ryšio būsena ir gauti pokalbio pranešimai rodomi apatinėje juostoje. Šalia žurnalo yra failas `.multiop.json` su bendrinimo būsena. Varžybose su eilės numeriu numeris **rezervuojamas pagrindinėje stotyje**, kai perduodate kontrolinį numerį (telefonija – kai pereinate nuo šaukinio prie kontrolinio numerio): būtent jis įrašomas į žurnalą, ir du operatoriai niekada nesiunčia to paties. Jei QSO nepavyksta, numeris lieka tarpu sekoje. Jei pagrindinė stotis neatsako, įspėjimas praneša, kad naudojamas to kompiuterio skaitiklis.

### Siuntimo taisyklės

Kai **Regole di trasmissione** (Siuntimo taisyklės) nustatyta «Automatica (dal contest e dalla categoria)» (Automatinės, pagal varžybas ir kategoriją), taisyklės imamos iš atidarytų varžybų nuostatų ir kategorijos (4 skyrius):

| Kategorija | Varžybos | Taisyklės |
|---|---|---|
| single-op | visos | Multi-Single (10 minučių): vienu metu vienas signalas |
| MULTI-OP, LIMITED arba UNLIMITED | visos | be apribojimų (multi-multi): po vieną signalą diapazone |
| MULTI-OP, TWO | CQ WW, CQ WPX | varžybų Multi-Two: du signalai skirtinguose diapazonuose, 8 diapazono keitimai per laikrodžio valandą kiekvienam siųstuvui |
| MULTI-OP, TWO | kitos | bendroji Multi-Two (8 keitimai/val. kiekvienam TX) |
| MULTI-OP, ONE | CQ WW, CQ WPX, ARRL DX | Multi-Single su mult stotimi kitame diapazone tik naujiems daugikliams, 10 minučių taisyklė |
| MULTI-OP, ONE | IARU HF, WAE, All Asian | vienu metu vienas signalas, 10 minučių diapazone, be mult stoties |
| MULTI-OP, ONE | WW Digi | vienu metu vienas signalas, ne daugiau kaip 8 diapazono keitimai per valandą |
| MULTI-OP, ONE | kitos | Multi-Single (10 minučių) |

Langas nurodo, kuri taisyklė galioja atidarytoms varžyboms. Kiti sąrašo punktai priverstinai nustato konkrečias nuostatas.

Prieš kiekvieną siuntimą (makrokomanda, balsas, TUNE, CW klaviatūra) darbo vieta prašo leidimo; jei taisyklės neleidžia, siuntimas nepradedamas, o apatinė juosta nurodo priežastį. Darbo vieta TX2 siunčia tik tada, kai dabartinis šaukinys yra naujas daugiklis, ten, kur to reikalauja taisyklė.

> ⚠ Dėmesio: ARRL DX, WAE, All Asian ir WW Digi taisyklės kode pažymėtos kaip tikrintinos pagal galiojančius nuostatus.

## 13. Tinklas: Club Log, QRZ, QLog, rezultatas internete, WSJT-X

Viskas lange **Impostazioni › Rete…** (Nustatymai › Tinklas…); paspaudus OK ryšiai paleidžiami iš naujo.

### Kitos programos (UDP)

**Messaggi UDP come N1MM** (UDP pranešimai kaip N1MM) (į 127.0.0.1:12060): RadioInfo ir spotai, programoms kaip HamContestMap, sukimo įrenginiams, statistikai ir **tinklo diapazonų dekoderiams**. QSO siunčiami siuntimo keliais. Kelios paskirties vietos atskiriamos tarpu, pvz., `127.0.0.1:12060 192.168.1.255:12060` (antroji – namų tinklo transliacija).

**RadioInfo** siunčiamas **iš karto** kiekvieną kartą pasikeitus diapazonui, režimui, siuntimui (TX pradžia ir pabaiga), split ar TX dažniui, Run/S&P, ir kai dažnis pasislenka daugiau nei riba **RadioInfo subito oltre (Hz)** (RadioInfo iš karto virš (Hz); numatytoji 1000 Hz; maži poslinkiai sumuojami). Tankūs pakeitimai, kaip greitai sukamas VFO, sujungiami: ne daugiau kaip 5 paketai per sekundę, ir visada išsiunčiama paskutinė būsena. Be pakeitimų vis tiek siunčiamas kas 10 sekundžių, kaip N1MM. Paketas turi laukus pagal N1MM dokumentaciją: `Freq` ir `TXFreq` **dešimtimis Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` ir `FocusRadioNr` (šiandien 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (budintis operatorius), `FunctionKeyCaption` (paskutinis naudotas F klavišas), `RadioName` ir `IsConnected` (per CAT prijungtas transiveris).

**Tinklo diapazonų dekoderiai.** Diapazonų dekoderiai, skaitantys N1MM RadioInfo, kaip HRS (Ham Radio Server) **StationLink 8** ir **GhostBD**, perjungia antenas ir filtrus pagal `Freq` ir `RadioNr`: pridėkite prie paskirties vietos diapazonų dekoderio adresą (arba tinklo transliaciją) su prievadu, kurio jis klausosi, dažniausiai 12060. StationLink skalė yra «Hz per unit = 10». Su siuntimu iš karto dekoderis perjungia iškart po diapazono pakeitimo, o ne iki 10 sekundžių vėliau.

**Vie d'invio dei QSO** (QSO siuntimo keliai): kiekvienas užregistruotas QSO išsiunčiamas visais įjungtais keliais, kiek tik norite, kiekvienas su savo formatu, adresu ir prievadu (kelios paskirties vietos su «;»):

| Formatas | Kam | Pastabos |
|---|---|---|
| N1MM (XML) | HamAward HamConnect (127.0.0.1:12060), N1MM ir jį skaitančioms programoms | taip pat QSO pataisymai ir ištrynimai |
| WSJT-X ADIF | stoties žurnalams, kurie priima QSO iš WSJT-X (pvz., Log4OM prievade 2237), kitiems žurnalo egzemplioriams | kaip WSJT-X pranešimas «Logged ADIF» |
| ADIF | žurnalams, kurie priima QSO ADIF formatu per UDP | grynas ADIF tekstas |

Kelio **nominativo di stazione** (stoties šaukinys) tame kelyje pakeičia jūsų šaukinį: tai skirta HamAward Award, kuriam reikia specialiosios stoties šaukinio. Numatytai yra du keliai: HamConnect/N1MM ir stoties žurnalas prievade 2237 (išjungtas).

> ⚠ Dėmesio: Nesiųskite kelio į tą patį prievadą, kuriuo YA-CONTEST priima iš WSJT-X: dvi programos tame pačiame kompiuteryje negali klausytis to paties prievado (išskyrus multicast). Grįžtantys paties YA-CONTEST QSO bet kuriuo atveju ignoruojami.

**WSJT-X / JTDX / MSHV / NBMODES** (numatytasis išjungta, prievadas 2237): dekodavimai rodomi Testo ricevuto (Priimtas tekstas), WSJT-X įrašyti QSO savaime patenka į žurnalą («Registrato da …», Įrašė …), su dekoduotu lokatoriumi, jei kontroliniame numeryje jo nėra; tas pats QSO, atėjęs du kartus, atmetamas. Režimas seka WSJT-X. Jei prievadą jau naudoja kita programa (JTAlert, GridTracker, kita žurnalo programa), naudokite **Indirizzo multicast** (Multicast adresas) 224.0.0.1, tą patį ir WSJT-X (Settings › Reporting › UDP Server): taip gauna visos.

### Rezultatas internete

Rezultatas internete skelbia jūsų deklaruotą rezultatą realaus laiko rezultatų lentose, kol vyksta varžybos. **Pagal numatytuosius nustatymus jis išjungtas**: YA-CONTEST nieko nesiunčia, kol patys jo neįjungsite.

**Kaip įjungti.** Dviem būdais, pasirinktinai:

- vienoms varžyboms: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Nustatymai › Šių varžybų duomenys ir kategorija… › Siųsti rezultatą) arba **Impostazioni › Rete… › Questo contest** (Nustatymai › Tinklas… › Šios varžybos);
- visoms varžyboms: **Impostazioni › Rete… › Tutti i contest** (Nustatymai › Tinklas… › Visos varžybos).

Naujos varžybos visada pradedamos išjungus, nebent pasirinkote **Tutti i contest** (Visos varžybos).

**Kas siunčiama ir kam.** Kas **n minučių** (numatytasis 5, nuo 2 iki 60) išsiunčiamas XML pranešimas `<dynamicresults>`, tokio paties formato kaip N1MM, Win-Test, DXLog ir QARTest. Jame yra:

- šaukinys, operatoriai (tik šaukiniai) ir klubas;
- varžybų kategorija: operatorius, pagalba (ASSISTED arba NON-ASSISTED), diapazonai, galia, režimas, siųstuvai, stotis, laikas ir overlay;
- CQ ir ITU zona, sekcija ar provincija, DXCC prefiksas ir lokatorius;
- kiekvienam diapazonui QSO, taškai ir daugikliai; paskui sumos ir rezultatas.

Žurnalas nesiunčiamas: jokių korespondentų šaukinių, jokio el. pašto, jokio adreso. Pasirinkite serverius:

| Serveris | Kaip siunčiama | Paskyra |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST į `https://contestonlinescore.com/post/`, XML UTF-8 koduote, HTTP Basic autentifikacija | Nemokamas profilis contestonlinescore.com/profile: **Nominativo COSB** (COSB šaukinys) ir **Password COSB** (COSB slaptažodis). Pagrindinis šaukinys autentifikuoja ir kitus profilio šaukinius. |
| **contestscope.com** (ContestScope) | Atskirai nesiunčiama: ContestScope rodo rezultatus, gautus COSB | Pažymėjus įjungiamas COSB. ContestScope paskyra reikalinga tik asmeniniams vaizdams (MY RACE, Cockpit). |
| **contest.run** (R4WW Live Score) | POST į `http://contest.run`, tas pats XML | Nebūtina. Be **utente** (naudotojo) ir **password** (slaptažodžio) siuntimas anoniminis, o varžybų metu šaukinys rodomas iš dalies paslėptas. Su registruotu naudotoju (nemokamai, turi sutapti su varžybų šaukiniu) rezultatas apsaugotas. Dokumentuotas adresas nešifruotas. |
| **Altri server** (Kiti serveriai) | Po vieną eilutėje, tas pats XML (pvz., `https://hamscore.com/postxml/`), su bendrais **Utente** (Naudotojas) ir **Password** (Slaptažodis) | Priklauso nuo serverio. |

Kai kurios varžybos skirtinguose serveriuose vadinasi skirtingai, ir YA-CONTEST jas pritaiko pats. Pavyzdžiui, ARI sekcijų varžybos tampa ARI-SEZIONI. IARU R1 VHF tampa VHF-REG-1 COSB ir REG1-50, REG1-145 arba REG1-432-UP contest.run, pagal kategorijos diapazoną.

**Klaidos ir pakartotiniai bandymai.** Juosta rodo įspėjimą tik tada, kai pasikeičia rezultatas. Įspėjimai yra itališki: šaukinys ar slaptažodis nepriimtas, varžybos uždarytos ar neatpažintos, kategorija atmesta, serveris nepasiekiamas. Be tinklo arba kai serveris laikinai neveikia, siuntimas kartojamas po 1, 2, 4… minučių, bet niekada dažniau nei pasirinktas intervalas. Klaidos, kurios neišsisprendžia pačios, pvz., neteisingas slaptažodis ar uždarytos varžybos, kartojamos tik kitu intervalu. Svarbus tik paskutinis rezultatas: neišsiųsti tarpiniai atmetami. **Ultimo invio** (Paskutinis siuntimas) rodo rezultatą, o **Invia ora** (Siųsti dabar) siunčia iš karto su jau išsaugotais nustatymais.

> ℹ Pastaba: Palyginti su ankstesnėmis versijomis, siuntimas perėjo prie contestonlinescore.com dokumentuoto formato: grynas XML su šaukiniu ir slaptažodžiu. Anksčiau buvo siunčiamas formos laukas be autentifikacijos. Jei buvote įjungę **Invia il punteggio** (Siųsti rezultatą), pasirinkimas lieka ir galioja visoms varžyboms. Pirmą kartą paleidus įspėjimas primena įvesti COSB šaukinį ir slaptažodį. Jei nebuvo įjungta, lieka išjungta.

> ⚠ Dėmesio: Kai kurios nuostatos riboja, ką NON-ASSISTED stotis gali žiūrėti varžybų metu. Pavyzdžiui, ContestScope slepia diapazonų detales pagal deklaruotą kategoriją. Patikrinkite varžybų nuostatus.

### Atsarginė kopija

**Cartella di copia (anche cloud)** (Kopijų aplankas, gali būti debesyje): pavyzdžiui, OneDrive arba Dropbox aplankas. Žurnalas kopijuojamas kas 10 QSO ir kas 10 minučių.

### Club Log

Su **Invia i QSO a Club Log** (Siųsti QSO į Club Log) kiekvienas ką tik įrašytas QSO siunčiamas į clublog.org varžybose **DXpedition**; su **Anche nei contest** (Ir varžybose) – visose varžybose. Nesant tinklo QSO lieka eilėje ir išsiunčiami, kai tinklas atsiranda. Reikia **E-mail**, **Password** (Slaptažodis; geriau Club Log «Application Password»), **Nominativo del log** (Žurnalo šaukinys; tuščias = stoties šaukinys) ir **Chiave API** (API raktas), kurį Club Log suteikia paprašius per savo pagalbos tarnybą.

**File › Invia tutto il log a Club Log** (Failas › Siųsti visą žurnalą į Club Log) siunčia visą žurnalą vienu failu: pirmajam siuntimui arba po ilgo tinklo nebuvimo.

### QRZ.com

**Cerca i nominativi su QRZ** (Ieškoti šaukinių QRZ): po trumpos rašymo pertraukos po lauku rodomas vardas, miestas, lokatorius, QSL manager ir LoTW. Pilni duomenys – su QRZ XML prenumerata; be jos – tik dalis. **Invia i QSO al logbook QRZ** (Siųsti QSO į QRZ logbook; DXpedition arba ir varžybose) su **Chiave API del logbook** (Logbook API raktas), kuris nukopijuojamas iš logbook nustatymų qrz.com svetainėje.

> ℹ Pastaba: Varžybose, kuriose draudžiamos šaukinių duomenų bazės (WRTC), check partial naudoja tik jau dirbtus šaukinius, o N+1 ir QRZ išjungti.

**LoTW ir QRZ pasibaigus varžyboms.** **File › Invia i QSO a LoTW e QRZ…** (Failas › Siųsti QSO į LoTW ir QRZ…) į abi platformas išsiunčia atidaryto žurnalo QSO, kurių dar neišsiuntėte. Tinka visoms varžyboms ir stoties žurnalui. Pažymėkite, kur siųsti, ir paspauskite **Invia** (Siųsti); po kiekvienu punktu parodomas rezultatas, o žurnale lieka pažymėta, kas jau išsiųsta.

- **LoTW** veikia per ARRL programą **TQSL**, kuri turi būti įdiegta su jūsų sertifikatu. Pasirinkite **Station Location** (ji turi priklausyti žurnale naudojamam šaukiniui). Sertifikato slaptažodžio, jei jis yra, paprašo TQSL.
- **QRZ.com** reikalauja **Chiave API del logbook** (Logbook API raktas), kurį rasite logbook nustatymuose qrz.com svetainėje. QSO siunčiami po vieną, maždaug du per sekundę: 1000 QSO trunka apie dešimt minučių. **Ferma** (Stabdyti) nutraukia siuntimą; kitą kartą tęsiama nuo ten, kur sustota.

Pakartotiniai ir «Non contare» (Neskaičiuoti) QSO nesiunčiami. Po išsiuntimo pataisytas QSO grįžta tarp siunčiamų. **Invia di nuovo anche i QSO già inviati** (Dar kartą siųsti ir jau išsiųstus QSO) pradeda viską iš naujo: QRZ ir LoTW atpažįsta dublikatus.

### QLog

[QLog](https://github.com/foldynl/QLog) yra OK1MLG stoties žurnalas. Su **Invia i QSO a QLog** (Siųsti QSO į QLog; Impostazioni › Rete › QLog) kiekvienas įrašytas QSO patenka ir į QLog žurnalą, visose varžybose (pakartotiniai ne). **File › Invia tutto il log a QLog** (Failas › Siųsti visą žurnalą į QLog) siunčia visą žurnalą ir praleidžia QSO, kuriuos QLog jau turi (tas pats šaukinys, diapazonas, režimas ir minutė): galima kartoti nesukuriant dublikatų. Yra du **Metodi** (Metodai):

- **Database (qlog.db)** (Duomenų bazė): YA-CONTEST rašo tiesiai į QLog failą. Tuščias **File qlog.db** (Failas qlog.db) = numatytasis: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Naršyti…) kitam failui. Prieš rašydama YA-CONTEST patikrina žurnalo schemos versiją (išbandyta iki 45) ir reikalingus stulpelius: jei jų neatpažįsta, nerašo ir apie tai praneša. Įjungus **Copia di sicurezza** (Atsarginė kopija), prieš pirmą kiekvienos sesijos įrašymą qlog.db nukopijuojamas šalia originalo (`qlog.db.yacontest-data-ora.bak`, laikomos paskutinės 5). **Prova** (Bandyti) atidaro failą tik skaitymui ir parodo jo schemą.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST siunčia kiekvieną QSO taip, kaip WSJT-X, į **Indirizzo UDP di QLog** (QLog UDP adresas; numatytasis 127.0.0.1:2237; QLog: Nustatymai › WSJT-X). Tai saugiausias metodas, kai QLog atidarytas: QLog pats įrašo QSO su savo stoties profiliu. Jei YA-CONTEST taip pat priima iš WSJT-X per 2237, pakeiskite vieną iš dviejų prievadų.

Kas perduodama: šaukinys, data ir laikas, dažnis, diapazonas, režimas ir porežimis, raportai, išsiųsti ir gauti kontroliniai numeriai (STX/SRX ir STX_STRING/SRX_STRING), lokatorius ir atstumas, jei yra, CONTEST_ID (varžybų Cabrillo pavadinimas), operatorius, stoties šaukinys ir lokatorius, DXCC šalis, žemynas, CQ ir ITU zonos (iš cty.dat), galia, komentaras. ADIF laukai be stulpelio QLog (kaip visas YA-CONTEST kontrolinis numeris) patenka į QLog lauką «fields» ir vėl išeina jo ADIF eksportuose.

> ⚠ Dėmesio: Naudojant metodą Database su atidarytu QLog, QSO iš karto būna faile, bet QLog žurnalo lentelė pati neatsinaujina: QLog lentelę perskaito iš naujo, kai keičiate filtrą ar ieškote, kai įrašote QSO QLog arba paleidus iš naujo. YA-CONTEST rašo tik naujas eilutes ir niekada neliečia QLog eilučių: **YA-CONTEST atlikti pataisymai ir ištrynimai nepasiekia QLog** (nė vienu metodu); juos reikia pakartoti QLog.

## 14. Eksportas ir žurnalo siuntimas

Meniu **File › Esporta** (Failas › Eksportuoti):

| Punktas | Failas |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = pirmojo QSO diena), Cabrillo 3 su varžybų antrašte ir kategorija, deklaruotu rezultatu ir QTC |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | po vieną failą kiekvienam diapazonui (REG1TEST), niekada skirtingi diapazonai tame pačiame faile: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, jūsų pasirinktame aplanke; kiekvieno SSB/CW QSO režimas nustatomas iš dviejų raportų (2 skaitmenys = telefonija, 3 skaitmenys = CW): 1 SSB, 2 CW, 3 išsiųsta SSB ir priimta CW, 4 išsiųsta CW ir priimta SSB. Mišriam QSO pakanka pataisyti priimtą raportą |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (QSL etiketės, CSV spausdinimui) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Rezultato suvestinė…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO, taškai ir daugikliai pagal diapazonus, pakartotiniai, QTC, ODX, rezultatas |

Cabrillo ypatumai pagal nuostatus:

- LOCATION: JAV ir Kanadai valstija arba sekcija, kitiems «DX»; ARI Sezioni ir 40/80 – ASC kodas (arba NM);
- RST kontroliniame numeryje tik tada, jei jį numato varžybos;
- gautas eilės numeris trimis skaitmenimis («7» → «007»);
- IOTA nuorodos su brūkšneliu (EU-031) varžybose su IOTA lauku;
- siųstuvo stulpelis WRTC ir multi-two;
- CQ WW RTTY: «DX» stotims už JAV ir Kanados ribų; IOTA: CATEGORY-DXPEDITION.

**Importas.** **File › Importa › Log Cabrillo o ADIF…** (Failas › Importuoti › Cabrillo arba ADIF žurnalas…) prideda QSO prie atidarytų varžybų, praleisdamas jau esamus (tas pats šaukinys, diapazonas, režimas ir laikas). WAE varžybose iš Cabrillo (taip pat ir N1MM sukurto) įkeliami ir **QTC**, priimti bei išsiųsti, nekartojant jau esamų. **File › Importa › Definizione di contest N1MM (.udc)…** (Failas › Importuoti › N1MM varžybų aprašas (.udc)…) prideda varžybas (išsaugomos profilio aplanke `contest`): patikrinkite taškus ir daugiklius, UDC aprašo ne viską.

Žurnalas organizatoriui siunčiamas per jo svetainę arba el. paštu, su eksportuotu Cabrillo (arba EDI) failu.

### EDI žurnalų paruošimas siuntimui

**File › Prepara i log EDI per l'invio…** (Failas › Paruošti EDI žurnalus siuntimui…) iš karto įrašo po EDI failą kiekvienam diapazonui, kuriame dirbta, į `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (mygtuku **Cambia cartella…** (Keisti aplanką…) pasirenkate kitą), taip pat ataskaitą `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, ir patikrina juos taip, kaip tai daro tikrinimo robotai (IARU/ARI robotas, VHFcc, UBN ataskaitos). Viršuje suvestinė pagal diapazonus: QSO, pakartotiniai, taškai, rezultatas, ODX, sekcija ir kategorija. Žemiau pastabos, pagal diapazonus ir pirmiausia klaidos: trūkstami, neteisingi arba 4 ženklų lokatoriai; lokatorius, kuris skiriasi nuo esančio duomenų bazėse (call history, MasterVHF, CALL3, vhf.csv: rodomi abu) arba nuo tos pačios stoties nurodyto kitame diapazone; lokatorius, sutampantis su jūsų; dažnis už failo diapazono ribų; nepažymėti pakartotiniai; QSO už datų ribų arba ilgesni už varžybų trukmę; trūkstami, neskaitiniai, pasikartojantys arba su spragomis RST ir eilės numeriai; režimo kodas, nesutampantis su RST; neteisingi šaukiniai; nepilna antraštė (PCall, PWWLo, PSect, PBand, RName, el. paštas RHBBS, operatoriai kelių operatorių kategorijoje, TName); perskaičiuoti taškai, sumos ir ODX; neįprasti atstumai mikrobangose. Europoje lokatorius varžybų metu nekeičiamas: QSO, išsiųstas su kitu lokatoriumi, arba skirtingų diapazonų failai su skirtingu PWWLo yra klaidos. Spustelėjus pastabą QSO pažymimas žurnale (dukart spustelėkite žurnale, kad pataisytumėte); tada **Ricontrolla e riscrivi** (Tikrinti dar kartą ir perrašyti). Jei nuostatų sekcija nepasirinkta, langas tai praneša, o **Dati e categoria…** (Duomenys ir kategorija…) leidžia ją pasirinkti. **Apri cartella** (Atidaryti aplanką) parodo failus, paruoštus įkelti į varžybų svetainę.

Patikra taip pat pažymi: niekur nematytą šaukinį, beveik tokį pat kaip žinomas iš to paties lokatoriaus, lokatorių, besiskiriantį nuo įprasto stoties lokatoriaus, ilgesnius nei 14 ženklų šaukinius, ilgesnes nei 75 ženklų eilutes, raides su diakritikais, pasikartojančius ar ne savo vietoje esančius antraštės įrašus.

### Statistika ir žurnalų patikra

**Failas › Statistika ir žurnalų patikra…** sukuria skelbti skirtus tinklalapius: rezultatą, QSO per valandą ir pagal diapazonus, žemynus, daugiklius, šalis ir didinamą žemėlapį su DXCC šalimis, call area, kvadratais ir IOTA grupėmis. Varžybose su lokatoriumi yra ir atstumai bei tolimiausi QSO. Puslapiai atsidaro ir be interneto ir nukopijuojami tokie, kokie yra, į bet kurią interneto svetainių talpyklą.

**Atidarytos varžybos**: jūsų žurnalo puslapis.

**Žurnalų aplankas**: kelių stočių Cabrillo, EDI arba `.yalog` žurnalai, pavyzdžiui, gauti varžybų organizatoriaus. Programa atpažįsta varžybas, perskaičiuoja rezultatus ir ieško kiekvieno QSO korespondento žurnale. Galimi įvertinimai:

| Įvertinimas | Reikšmė |
|---|---|
| patvirtintas | abu žurnalai sutampa |
| nepatikrinama | kita stotis žurnalo neatsiuntė: QSO galioja |
| neteisingas šaukinys | QSO yra stoties su beveik tokiu pat šaukiniu žurnale: anuliuojamas |
| neteisingas kontrolinis numeris | užrašytas kontrolinis numeris nėra tas, kuris buvo perduotas: anuliuojamas |
| nėra kitame žurnale | kita stotis žurnalą atsiuntė, bet QSO jame nėra: anuliuojamas |
| kitas diapazonas | dvi stotys jį užrašė skirtinguose diapazonuose: anuliuojamas |
| kitas laikas | abu laikai per daug skiriasi: QSO galioja, su įspėjimu |
| neleidžiama | ne varžybų laiku, nenumatytas diapazonas arba draudžiama nuostatų: anuliuojamas |

Leidžiamas laiko skirtumas ir bauda pasirenkami lange. RST nelyginamas. WAE QTC eilutės kryžmiškai netikrinamos. Rezultatų lentelė yra programos skaičiavimas, o ne oficialus varžybų rezultatas.

**2–4 tų pačių varžybų žurnalų palyginimas**: puslapis su rezultatu ir QSO kas valandą, QSO ir daugikliais pagal diapazoną, pertraukomis ir stotimis, kurias susisiekė tik vienas. Kiekvienai stočiai išvardijami praleisti daugikliai su laiku ir šaukiniu to, kas juos susisiekė. Tinka ir jūsų skirtingų metų žurnalai. Puslapyje yra visų lyginamų žurnalų QSO: skelbkite jį tik sutikus jų autoriams.

Po kiekvienos stoties žemėlapiu **Peržiūrėti varžybų eigą** rodo ryšius ta tvarka, kuria jie buvo užmegzti; slankikliu pereinama į tikslų laiką.

CW varžybose patikra taip pat išvardija dažniausiai klaidingai priimamus ženklus, pavyzdžiui, 5 įrašytas kaip H: kiekvienam – jo paties asmeniniame faile, visų – pradiniame puslapyje.

Rezultatas įrašomas į `Documenti/YA-CONTEST/statistiche`: aplankas `sito` skirtas skelbti; aplanke `rapporti-privati` yra po failą kiekvienai stočiai su jos klaidomis, ir jo **skelbti negalima**: kiekvienam nusiunčiamas jo failas. Puslapiuose nėra vardų, el. pašto, adresų nei tikslių stoties lokatorių, tik kvadratas (JN70).

IOTA grupės rodomos žemėlapyje, jei atsisiuntėte sąrašą (**Nustatymai › Duomenų bazės**): užpildytos – susisiektos pasirinktame diapazone, tik su kontūru – susisiektos kituose diapazonuose. Į puslapius patenka tik susisiektos grupės, o ne visas sąrašas.

Tas pats be langų, iš komandinės eilutės:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

Pirmajai komandai reikia tik `--statistiche`, antrajai – dviejų žurnalų; visa kita galima praleisti.

## 15. Nustatymai, po vieną langą

### Stazione (Stotis)

| Laukelis | Ką daro |
|---|---|
| Nominativo (Šaukinys) | jūsų šaukinys |
| Locatore (6 caratteri) (Lokatorius, 6 simboliai) | atstumams, azimutui ir VHF varžyboms |
| Zona CQ, Zona ITU (CQ zona, ITU zona) | nustatomos pagal šaukinį (cty.dat) po kiekvieno pakeitimo; keiskite jas tik dirbdami iš kitos zonos |
| Sezione / stato (ARRL, RAC…) (Sekcija / valstija) | JAV ir Kanadai valstija arba sekcija; visiems kitiems «DX», įrašomas savaime |
| Provincia (Provincija) | Italijos provincijos santrumpa (pvz., NA): ARI DX, 40/80, Italijos varžybos |
| Codice ASC Sezione ARI (ARI sekcijos ASC kodas) | pvz., C08: įrašomas į LOCATION lauką ARI Sezioni ir 40/80 varžybose; tuščias = ne narys (NM) |
| Club e numero socio (Klubas ir nario numeris) | klubų varžyboms (pvz., INORC 123, MF 456); tuščias = eilės numeris |
| Riferimento IOTA (IOTA nuoroda) | tik jei dirbate iš salos (pvz., EU-031) |
| Potenza (W) (Galia) | |
| Antenna (Antena) | |

Paspaudus OK varžybos atidaromos iš naujo, o taškai perskaičiuojami.

### Radio, keyer e audio (Transiveris, manipuliatorius ir garsas)

**Radio (CAT con Hamlib)** (Transiveris, CAT su Hamlib)

| Laukelis | Numatytasis | Ką daro |
|---|---|---|
| Collegamento (Ryšys) | nessuna radio (be transiverio) | 10 skyrius |
| Radio (Transiveris) | | modelis iš Hamlib sąrašo |
| Porta COM del CAT (CAT COM prievadas) | | tik COM/USB prievadui |
| Indirizzo IP della radio (Transiverio IP adresas) | | tik LAN tinklui |
| Porta di rete (Tinklo prievadas) | 0 | 0 = standartinis (Icom 50001, Kenwood 60000) |
| Utente della radio (Transiverio naudotojas) | | Icom: naudotojas iš transiverio meniu Tinklas; Kenwood: administratorius arba KNS naudotojas |
| Password della radio (Transiverio slaptažodis) | | |
| Audio dalla rete (Garsas iš tinklo) | išjungta | garso priėmimas ir siuntimas per LAN |
| Account Kenwood (Kenwood paskyra) | administratorius | nepažymėta = registruotas KNS naudotojas (TS-990S turi tik vieną paskyrą) |
| Velocità (Greitis) | 19200 | CAT prievado bodai |
| Porta condivisa (ponte interno) (Bendras prievadas, vidinis tiltas) | įjungta | būtina, kai CAT, PTT ir manipuliavimas yra tame pačiame prievade |
| Indirizzo rigctld (rigctld adresas) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Hamlib aplankas) | tuščias | tuščias = libhamlib programos aplanke ir standartiniuose keliuose |

**Trasmissione** (Siuntimas)

| Laukelis | Numatytasis | Ką daro |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (PTT → CW delsa) | 50 | 0–1000 |
| Ritardo PTT → RTTY (ms) (PTT → RTTY delsa) | 150 | 0–2000 |
| Coda del PTT (ms) (PTT uodega) | 30 | 0–2000 |
| Porta PTT (DTR/RTS) (PTT prievadas) | tuščias | 10 skyrius |
| Manipolazione CW (CW manipuliavimas) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (CW / Winkeyer prievadas) | tuščias | tuščias = PTT prievadas, jei PTT yra kito prievado DTR/RTS (sąsaja su dviem linijomis: DTR = CW, RTS = PTT), kitu atveju CAT prievadas |
| Velocità CW (WPM) (CW greitis) | 28 | 10–60; vėliau keičiamas PgUp/PgDn |
| Peso del CW (CW svoris) | 50 | 25–75 |
| Audio e PTT via TCI (Garsas ir PTT per TCI) | išjungta | SunSDR / ExpertSDR: balso pranešimai, AFSK ir TUNE RTTY režime per TCI, įskaitant PTT |
| Indirizzo TCI (host:porta) (TCI adresas, host:prievadas) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE, sekundės) | 5 | 1–60 |
| Numeri tagliati in CW (Sutrumpinti skaičiai CW) | solo 5NN | «solo 5NN» (tik 5NN), «5NN, 0 → T», «5NN, 0 → T, 9 → N» siunčiamame eilės numeryje (pvz., 001 → TT1) |
| Trasmissione RTTY (RTTY siuntimas) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (FSK prievadas) | tuščias | 8 skyrius |
| Tono mark (Hz) (Mark tonas) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Filtri della radio** (Transiverio filtrai)

| Laukelis | Numatytasis | Ką daro |
|---|---|---|
| Filtro per ogni modo (Filtras kiekvienam režimui) | įjungta | kaskart pakeitus režimą transiveris gauna to režimo filtrą |
| CW, stretto / largo (Hz) (CW, siauras / platus) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, siauras / platus) | 250 / 500 | 200–3000, aplink tonus |
| SSB, stretto / largo (Hz) (SSB, siauras / platus) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (CW priėmimas)

| Laukelis | Numatytasis | Ką daro |
|---|---|---|
| Decodificatore CW (CW dekoderis) | įjungta | CW tekstas iš garso įėjimo |
| DeepCW | įjungta, kur yra | pilkas, jei nėra modelio arba ONNX Runtime (Windows 7 paketas) |
| Numeri abbreviati (Sutrumpinti skaičiai) | įjungta | gautame eilės numeryje N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (Transiverio CW filtras) | 500 | plotis, naudojamas, kai transiveris nepraneša savojo: dekoderis ieško ten, o krioklys jį rodo |
| Pitch CW (Hz) | 600 | transiveryje nustatytas priimamo CW tonas |
| Nominativo dal decodificatore (Šaukinys iš dekoderio) | įjungta | S&P režime atpažintas šaukinys pats įrašomas į tuščią lauką; RUN režime tik pasiūlomas |
| Decodifica guidata da MASTER.SCP e call history (MASTER.SCP ir call history valdomas dekodavimas) | įjungta | dekoderio ir skimerių (CW ir RTTY) šaukiniai lyginami su MASTER.SCP, call history, žurnalu ir band map; neaiškūs su «?», priimtas tekstas niekada neperrašomas |
| Skimmer audio (banda passante del ricevitore) (Garso skimeris, imtuvo praleidžiamoji juosta) | įjungta | vienu metu dekoduoja visus CW radijo filtro viduje ir įrašo juos į band map (SKM) |
| Canali dello skimmer audio (Garso skimerio kanalai) | 8 | vienu metu dekoduojami signalai (1–16) |
| SNR minimo dello skimmer audio (dB) (Garso skimerio mažiausias SNR, dB) | 10 | 4–30; mažesnis = daugiau silpnų signalų, bet daugiau klaidų |

**Audio** (Garsas): **Ingresso (dalla radio)** (Įėjimas, iš transiverio) ir **Uscita (verso la radio)** (Išėjimas, į transiverį), pagal numatytuosius nustatymus – numatytosios garso plokštės. Toliau **riduzione del rumore in SSB** (triukšmo slopinimas SSB; RNNoise, numatytai išjungta), **Uscita per l'ascolto** (Išėjimas klausymuisi: **kompiuterio** ausinės ar garsiakalbiai; išvalytas garsas girdimas tik ten, ne per transiverį), **Miscela** (Maišymas, 70 %) ir **Riserva audio** (Garso rezervas, 30 ms): 9 skyrius.

**Schermo** (Ekranas): **Disegno software** (Programinis piešimas) – kai su senomis vaizdo tvarkyklėmis langas juodas, mirga arba stringa; galioja nuo kito paleidimo.

**Amplificatore** (Stiprintuvas): Modello (Modelis), Porta COM dell'ampli (Stiprintuvo COM prievadas), Velocità (Greitis; 0 = modelio standartas), Indirizzo IP (IP adresas; tinklo stiprintuvas; tuščias = COM prievadas), Porta di rete (Tinklo prievadas; 0 = standartinis), Banda automatica (Automatinis diapazonas; numatytasis įjungta).

**SO2R (dispositivo OTRSP)** (SO2R, OTRSP įrenginys): Dispositivo (Įrenginys; numatytasis jokio), Porta COM del dispositivo (Įrenginio COM prievadas), Velocità (Greitis; 9600), Cuffie (Ausinės; numatytasis tik transiveris su fokusu), Banda al dispositivo (Diapazonas įrenginiui; išjungta) ir mygtukas **Prova manuale…** (Rankinis bandymas…). Išsamiau 10 skyriuje, «SO2R: OTRSP įrenginys».

**Antenų sukimo įrenginiai**: atskiras langas (**Nustatymai › Antenų sukimo įrenginiai…**) su kortele «Parinktys» ir keturiomis kortelėmis «Sukimo įrenginys» (10 skyrius).

### Rete (Tinklas)

| Skiltis | Laukeliai |
|---|---|
| Cluster / RBN / skimmer | Cluster (sąrašas arba savas adresas), Indirizzo tuo n. 1 e n. 2 (Jūsų adresas Nr. 1 ir Nr. 2), Connetti all'avvio (Prisijungti paleidžiant) |
| Altri programmi (Kitos programos) | Messaggi UDP come N1MM, Destinazione e RadioInfo subito oltre (Hz) (UDP pranešimai kaip N1MM, Paskirtis ir RadioInfo iš karto virš (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Porta UDP (UDP prievadas), Indirizzo multicast (Multicast adresas) |
| Punteggio online (Rezultatas internete) | Questo contest (Šios varžybos), Tutti i contest (Visos varžybos), Ogni (minuti) (Kas, minutės), contestonlinescore.com su Nominativo e Password COSB (COSB šaukinys ir slaptažodis), contestscope.com, contest.run su Utente e Password (Naudotojas ir slaptažodis), Altri server (Kiti serveriai) su Utente e Password, Ultimo invio (Paskutinis siuntimas) ir Invia ora (Siųsti dabar) |
| Backup (Atsarginė kopija) | Cartella di copia (Kopijų aplankas) |
| Club Log | Invia i QSO (Siųsti QSO), Anche nei contest (Ir varžybose), E-mail, Password (Slaptažodis), Nominativo del log (Žurnalo šaukinys), Chiave API (API raktas) |
| QRZ.com | Cerca i nominativi (Ieškoti šaukinių), Utente (Naudotojas), Password (Slaptažodis), Invia i QSO al logbook (Siųsti QSO į logbook), Anche nei contest (Ir varžybose), Chiave API del logbook (Logbook API raktas) |
| QLog | Invia i QSO a QLog (Siųsti QSO į QLog), Metodo (Metodas: Database arba UDP), File qlog.db (Failas qlog.db) ir Sfoglia (Naršyti), Copia di sicurezza (Atsarginė kopija), Schemi più recenti (Naujesnės schemos), Indirizzo UDP di QLog (QLog UDP adresas), Prova (Bandyti) |
| Multi-operatore (Keli operatoriai) | Collega più postazioni (Sujungti kelias darbo vietas), Questa postazione (Ši darbo vieta), Nome (Pavadinimas), Indirizzo della principale (Pagrindinės darbo vietos adresas), Porta TCP (TCP prievadas), Parola segreta (Slaptažodis), Regole di trasmissione (Siuntimo taisyklės), Trasmettitore (Siųstuvas) |

Reikšmės paaiškintos 11, 12 ir 13 skyriuose.

### Macro e messaggi vocali (Makrokomandos ir balso pranešimai)

Skiltys **Macro CW** (CW makrokomandos) ir **Macro RTTY** (RTTY makrokomandos; po 12 eilučių; RTTY skiltyje dar ir **A capo automatico**, Automatinė nauja eilutė) bei **Fonia (SSB)** (Telefonija): 6 ir 9 skyriai. Langas atidaromas ir dešiniuoju spustelėjimu ant F mygtuko.

### Meniu trumpai

| Meniu | Punktai |
|---|---|
| File (Failas) | Naujos varžybos, Atidaryti žurnalą, Atidaryti žurnalų aplanką; **Esporta** (Eksportuoti: Cabrillo, ADIF, EDI, CSV, QSL etiketės, rezultatų suvestinė); **Importa** (Importuoti: Cabrillo arba ADIF žurnalas, N1MM aprašas, N1MM makrokomandos); Siųsti visą žurnalą į Club Log; Siųsti visą žurnalą į QLog; Paruošti EDI žurnalus siuntimui; Taisyklių patikra; Išeiti (Alt+E); Statistika ir žurnalų patikra |
| Modifica (Taisa) | Atšaukti paskutinį žurnalo pakeitimą (Ctrl+Shift+Z); Keisti pažymėtą arba paskutinį QSO (Ctrl+Shift+S); Ištrinti pažymėtą QSO (Del); Neskaičiuoti / vėl skaičiuoti pažymėtą QSO (X-QSO); Pastaba vykstančiam QSO (Alt+N) |
| Visualizza (Rodinys) | Daugikliai pagal diapazoną ir režimą (Ctrl+M); Veiklos valandos ir pertraukos (Ctrl+O); Tempo eiga (Ctrl+R); Rezultatas (Alt+S); Rodyti / slėpti band map (Ctrl+A); Panadapteris (SDRplay / IC-7610); Transiverio filtras siauras / platus (Ctrl+Shift+F); Žemėlapis VHF varžybose taip/ne; Žurnalo eilutės (visos, paskutinės 5, 10, 15, 20); Skydelių išdėstymas; Šriftai ir dydis; **Tema** (Tema: šešios NBMODES temos ir Arancione, Verde bei Rosso); Diapazonų atsivėrimai (pagal spotus); Kur mane girdi (RBN) |
| Impostazioni (Nustatymai) | Stotis; Šių varžybų duomenys ir kategorija; Transiveris, manipuliatorius ir garsas; Tinklas; Makrokomandos ir balso pranešimai (su mygtuku aplankui `voce`); **Banche dati** (Duomenų bazės: atsisiųsti cty.dat ir MASTER.SCP, atidaryti aplanką `dati`, IOTA sąrašas: atsisiuntimo puslapis ir aplankas, iš naujo įkelti duomenų bazes) |
| Aiuto (Pagalba) | Naudotojo vadovas (Shift+F1; paieška tekste Ctrl+F, kitas rezultatas F3), Vadovas PDF formatu, Spartieji klavišai (Alt+H); Pasikeitusios taisyklės, Tikrinti taisykles dabar; Programos atnaujinimai (Tikrinti dabar, Įdiegti dabar, automatinė patikra, diegimas uždarant, bandomosios versijos); diagnostikos failas; Apie ir padėkos; Išsamus žurnalas |

## 16. Spartieji klavišai

| Klavišas | Ką daro |
|---|---|
| Enter | ESM arba įrašymas CT stiliumi (5 skyrius); spustelėjus žurnalą grįžta į šaukinio lauką |
| Ctrl+Enter | įrašo, net jei laukas nepraeina patikros |
| Tarpas, Tab | kitas laukas (praleidžia jau užpildytą RST) |
| Shift+Tab | ankstesnis laukas |
| Ins | jo šaukinys + kontrolinis numeris (telefonijoje F5 + F2) |
| + | CT stilius: F3 (TU) ir įrašyti |
| F1–F12 | CW/RTTY makrokomandos arba balso pranešimai |
| Esc | sustabdo siuntimą (taip pat TUNE ir balso pranešimų eilę), kad ir kur būtų fokusas |
| Ctrl+F1 / Ctrl+F2 | kita / ankstesnė moduliacija iš varžybų turimų (kaip QARTest) |
| Alt+F1 / Alt+F2 | kitas / ankstesnis diapazonas iš varžybų turimų |
| Alt+F9 / Alt+F10 | CW greitis −2 / +2 WPM |
| Ctrl+T | tune (tik CW) |
| Ctrl+Home / Ctrl+End | pirmas / paskutinis žurnalo QSO |
| Alt+E | išeina iš programos |
| Ctrl+A | parodo arba paslepia bandmap / klasterį |
| Ctrl+O | veiklos valandos ir pertraukos (5 skyrius) |
| Ctrl+B / Ctrl+Shift+B | pasuka diapazono sukimo įrenginius į stotį / sustabdo visus sukimo įrenginius |
| Ctrl+Shift+F | transiverio filtras siauras / platus CW, RTTY ir SSB režimuose (10 skyrius) |
| Ctrl+Shift+N | triukšmo slopinimas SSB (RNNoise) įjungtas / išjungtas; girdimas tik per prie kompiuterio prijungtas ausines (9 skyrius) |
| Alt+F3 | spotas į klasterį apie lauke esantį šaukinį (arba paskutinio QSO) |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: savo šaukinys dabartiniame dažnyje (patikrinkite, ar nuostatai tai leidžia) |
| Alt+T | komanda klasteriui |
| Alt+N | pastaba vykstančiam QSO (lieka žurnale) |
| Ctrl+Shift+S | redaguoja pasirinktą arba paskutinį QSO (išsiųstas eilės numeris) |
| Alt+R / Alt+S / Alt+Z / Alt+M | parodo skydelį Punti (Taškai) (rate, suvestinė, zonos, daugikliai) |
| Ctrl+R | langas «Andamento del rate» (Tempo eiga: QSO per valandą, geriausios 60/10 minučių, prognozė, tikslas) |
| Ctrl+M | daugiklių pagal diapazoną ir režimą langas |
| Alt+W | išvalo įvedimo eilutę |
| Alt+U | RUN / S&P |
| Ctrl+Shift+Z | atšaukia paskutinį žurnalo pakeitimą |
| Ctrl+Z | QTC seansas (WAE varžybos): priėmimas, tada siuntimas, tada uždaryta |
| Alt+Q | WAE QTC langas: priėmimas arba serijos siuntimas iš už Europos ribų |
| Shift+Alt+Q | prašo «QTC?» CW arba RTTY režimu |
| Ctrl+K, Alt+K | CW režime CW klaviatūra; RTTY režime laisvo teksto skydelis |
| Ctrl+↑ / Ctrl+↓ | ankstesnis / kitas nepakartotinis ir filtrų nepaslėptas spotas (perjungia į S&P; ne siuntimo metu) |
| PgUp / PgDn | CW greitis ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | sukimo įrenginys į stotį |
| Alt+Shift+L | sukimo įrenginys, ilgasis kelias |
| Del (žurnale) | ištrina pažymėtą QSO |
| Alt+H | sparčiųjų klavišų langas (taip pat **Aiuto › Tasti rapidi**, Pagalba › Spartieji klavišai) |

**Comandi nel campo nominativo** (Komandos šaukinio lauke) (kaip QARTest: įrašomos ir patvirtinamos Enter):

| Komanda | Poveikis |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | pakeičia moduliaciją |
| BM | parodo arba paslepia bandmap (= Ctrl+A) |
| RPT / NORPT | automatinis CQ įjungtas / išjungtas: kai RPT įjungtas, RUN režime F1 (arba Enter su tuščiu lauku) paleidžia CQ, kuris pats kartojasi po 3 s pauzės nuo pranešimo pabaigos; jis sustoja, kai tik įrašomas šaukinys, su Esc, su kita makrokomanda, perėjus į S&P arba su NORPT |
| RPTn | kaip RPT su n sekundžių pauze (pvz., RPT5), kuri lieka kaip nustatymas |
| CWABBREV arba CWA | sutrumpinti skaičiai CW eilės numeryje, kiekviena komanda pereina į kitą žingsnį: jokių → 0 = T → 0 = T ir 9 = N |
| NOCWABBREV arba NOCWA | CW eilės numeris skaitmenimis (599 lieka 5NN) |
| LEADINGZERO arba LZ / NOLEADINGZERO arba NOLZ | CW eilės numeris su pradiniais nuliais arba be jų (001 / 1) |
| IMPORTCAB | importuoja Cabrillo arba ADIF žurnalą |
| RUN / MULT | keli operatoriai: šis kompiuteris yra RUN (TX1) arba MULT (TX2) |
| OPON | pakeičia dabartinį operatorių (įrašomas į QSO) |
| CLEARLOG | ištrina visus žurnalo QSO, patvirtinimui įrašius CANCELLA |
| SAVELOGX | žurnalo kopija disko X šaknyje (tik Windows), pvz., SAVELOGE |
| skaičius | QSY: dažnis kHz (arba tik kHz dabartiniame diapazone) |

| Pelė | Kur | Ką daro |
|---|---|---|
| spustelėjimas / dešinysis spustelėjimas | režimo mygtukas | kitas režimas (HF diapazonuose ir RTTY) / visi režimai |
| dešinysis spustelėjimas | F mygtukas | atidaro to klavišo makrokomandą |
| spustelėjimas | diapazonas juostoje | QSY į tą diapazoną |
| spustelėjimas / Ctrl+spustelėjimas | stiprintuvo būsena | OPER/STBY / aliarmų atstatymas |
| dvigubas spustelėjimas | žurnalo eilutė | keičia QSO |
| spustelėjimas | šaukinys Check partial | į šaukinio lauką |
| spustelėjimas | spotas | QSY, šaukinys, S&P |
| spustelėjimas / Shift+spustelėjimas / dešinysis spustelėjimas | Testo ricevuto (Priimtas tekstas) | šaukinys / kontrolinis numeris / raidės ↔ skaitmenys |
| dešinysis spustelėjimas | priimtas tekstas CW režimu arba atokiau nuo žodžių RTTY režimu | meniu «Išvalyti tekstą» |
| dešinysis spustelėjimas | bandmap | pašalina spotą po pelės žymekliu, diapazono spotus arba visus |
| − ir + spustelėjimas, ratukas | CW greitis šalia TUNE | ±1 WPM |
| spustelėjimas, ratukas | kriokliai | 7 ir 8 skyriai |

## 17. Nuostatai: mėnesinė patikra ir įtrauktos varžybos

### Įtrauktos varžybos

Aprašai – tai 303 JSON failai aplanke `data/contests/`; visas sąrašas su Cabrillo kodu, režimais ir taisyklių būsena pateiktas `docs/CONTEST.md`. Kiekvienas aprašas paremtas oficialiais nuostatais; pažymėtus «da verificare» (reikia patikrinti; apie penkiasdešimt) prieš varžybas reikia palyginti su nuostatais. Leidžiamų reikšmių sąrašai (provincijos, valstijos, sekcijos, apskritys…) yra aplanke `data/lists/`; į tą patį aplanką galima pridėti N1MM `.sec` ir QARTest `.mlt` failus.

### Mėnesinė patikra

Kartą per mėnesį, praėjus dviem minutėms po paleidimo ir netrukdydama, programa atsisiunčia oficialius nuostatų puslapius (301 varžybos turi adresą) ir palygina juos su ankstesniu kartu. Pirmoji patikra tik užfiksuoja pradinę būseną.

- **Aiuto › Controlla adesso i regolamenti** (Pagalba › Tikrinti nuostatus dabar): patikra iš karto (kelios minutės).
- **Aiuto › Regolamenti cambiati…** (Pagalba › Pasikeitę nuostatai…): paskutinės patikros data ir varžybos, kurių puslapis pasikeitė; spustelėjus eilutę atidaromas oficialus puslapis. Iš naujo patikrinkite nuostatus ir, jei reikia, taškus bei daugiklius.

Jei yra pasikeitusių nuostatų, apie tai praneša pranešimas apatinėje juostoje.

## 18. Problemos ir diagnostikos failai

### Klaidos

Klaidos rašomos į `errori.log` profilio aplanke `diagnosi` (**Aiuto › Apri cartella della diagnosi**, Pagalba › Atidaryti diagnostikos aplanką). Viršijus 2 MB failas tampa `errori.log.1` ir atidaromas naujas.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Pagalba › Sukurti diagnostikos failą, siųsti kūrėjui…) jūsų pasirinktoje vietoje išsaugo zip archyvą, kuriame yra:

- `sistema.txt`: versija, sistema, procesoriai, AVX2, garsas, DeepRTTY, DeepCW, varžybos, QSO, duomenų bazės, transiveris;
- `errori.log` (ir `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: nustatymai be slaptažodžių, raktų, el. pašto adresų, naudotojų ir adresų.

Niekas nesiunčiama savaime: zip archyvą, jei norite, siunčiate jūs.

### Išsamus žurnalas

**Aiuto › Registro dettagliato › Acceso** (Pagalba › Išsamus žurnalas › Įjungta) rašo į `dettaglio.log` (aplankas `diagnosi`), ką daro programa, su laikais ir klaidomis. Iš pradžių jis išjungtas: įjunkite, pakartokite problemą ir sukurkite diagnostikos failą. Tame pačiame meniu pasirenkate temas (radijas, garsas, tinklas, panadapteris, varžybos) ir ištrinate žurnalą.

Tema **Visi spotai ir band map** įrašo kiekvieną klasterio eilutę, atmestus spotus su priežastimi, perkeltas stotis, SSB? žymas ir spustelėjimus. Eilučių daug: jei jų nereikia, išjunkite.

Laikai yra UTC, o vienodos greta esančios eilutės skaičiuojamos. Lieka daugiausia 4 failai po 5 MB. Slaptažodžiai, raktai ir el. pašto adresai pašalinami, lokatorius sutrumpinamas iki 6 ženklų; šaukiniai ir išsiųsti pranešimai lieka.

Jei programa neatsidaro, paleiskite ją su `--verboso`: ji įrašo viską nuo pirmos akimirkos, tik tą kartą. VHF modulis rašo į `dettaglio-vhf.log`.

### Dažnos problemos

| Problema | Ką daryti |
|---|---|
| «Hamlib non trovata» (Hamlib nerasta) | Windows: Hamlib yra pakete; Linux: įdiekite `libhamlib4`; macOS: Hamlib iš Homebrew; arba įrašykite **Cartella di Hamlib** (Hamlib aplankas) |
| «La porta del CAT è aperta da Hamlib» (CAT prievadą atidarė Hamlib) | įjunkite **Porta condivisa (ponte interno)** (Bendras prievadas, vidinis tiltas), kad galėtumėte naudoti DTR/RTS tame pačiame prievade |
| Linux sistemoje neatsidaro nuoseklusis prievadas | pridėkite naudotoją į grupę `dialout` |
| RTTY FSK režimu nesiunčia | patikrinkite FSK prievadą ir liniją arba pasirinkite AFSK |
| «WSJT-X non collegato» (WSJT-X neprijungtas) | prievadą 2237 naudoja kita programa: naudokite multicast adresą 224.0.0.1 |
| CW dekoderis nepasiekiamas | garso įėjimas gali būti užimtas: programa bando 5 kartus; patikrinkite garso **Ingresso** (Įėjimas) |
| juodas langas, mirgėjimas, strigimas | **Disegno software** (Programinis piešimas) lange Radio, keyer e audio; arba paleiskite su `--render=software` (arba `--render=wgl` OpenGL) |
| kompiuteris lėtas su dekoderiu C | lengvasis režimas įsijungia savaime kompiuteriuose be AVX2 su 1–2 procesoriais; kintamasis `YA_DEEPRTTY=low` jį priverstinai įjungia, `full` išjungia |
| «Nessuna banca dati» (Nėra duomenų bazės) | nukopijuokite Master.dta, MASTER.SCP arba call history į aplanką `dati` arba atsisiųskite MASTER.SCP per meniu |
| «Cluster non collegato» (Klasteris neprijungtas) | pasirinkite mazgą ir įjunkite **Connetti all'avvio** (Prisijungti paleidžiant); lange Stazione reikia šaukinio |

### Bandymai be transiverio

Aplinkos kintamieji `YA_RTTY_WAV` ir `YA_CW_WAV` su WAV failo keliu atstoja transiverio garsą realiuoju laiku ir kartojant: jie skirti RTTY ir CW dekoderiams išbandyti be transiverio.

## 19. Licencija ir padėkos

YA-CONTEST yra laisva programinė įranga: GNU General Public License v3.0 arba vėlesnė (failas `LICENSE`). Jokių garantijų. Autorius: IC8TEM.

| Dalis | Padėkos |
|---|---|
| RTTY variklis | OK2ZAW IonoTTY (GPL-3) |
| Dekoderis C | e04 DeepRTTY, vykdomas kaip IonoSpotter |
| CW dekoderis ir krioklys | IZ0JNY CWKey (GPL-3), kartu kūrė IC8TEM; paletė iš IC8TEM IP-TRX-CTRL |
| DeepCW | e04 tinklas (deepcw-engine, MIT), į C# perkėlė IZ0JNY, su ONNX Runtime (MIT, Microsoft) |
| CAT ir sukimo įrenginiai | Hamlib (LGPL-2.1) |
| Sukimo įrenginiai ir CALL3 | idėjos ir tvarkyklės iš IC8TEM YA-ROT |
| Icom per tinklą | perkelta iš wfview (GPL-3), kuris savo ruožtu paremtas kappanhang (HA2NON, ES1AKOS, W6EL) |
| Kenwood ir Yaesu spektroskopas | Kenwood komandų vadovai; formatai (tik duomenys) iš wfview ir N0RC n1mm-scope-bridge (GPL-3), MM5AGM Yaesu_ACC_Spectrum (GPL-3), open890 ir G4IVV ts890-n1mm-spectrum (MIT) |
| Nuotolinė stotis IP-TRX-CTRL | protokolas, šifravimas, susiejimas, kodekas ir Icom spektroskopas perimti iš IC8TEM IP-TRX-CTRL (AGPL-3.0, autoriaus pakartotinai panaudota YA-CONTEST pagal GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), pagal Xiph.Org ir kitų libopus |
| Italab | iš IC8TEM PC Controller 1K |
| Padėka | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Garsas | miniaudio |
| Triukšmo slopinimas SSB | RNNoise 0.1.1, autoriai Jean-Marc Valin, Xiph.Org ir Mozilla (BSD-3-Clause, failas `RNNOISE-BSD.txt`) |
| Šalys | AD1C cty.dat (country-files.com) |
| CQ ir ITU zonos | HB9HIL/hamradio-zones-geojson (MIT) |
| Statistikos žemėlapis | Natural Earth krantų linijos ir sienos (viešoji nuosavybė); žemėlapio stilius ir call area iš IC8TEM YA-PROP (GPL-3), sritys gautos iš Tim Makins EI8IC svetainės |
| Siuntimas į QLog | duomenų bazės ir UDP pranešimų formatas nustatytas iš OK1MLG QLog kodo (GPL-3) |
| Sąsaja | Avalonia (MIT); šriftai Inter ir Roboto Mono (SIL Open Font License) |
| RTTY idėjos | MMTTY (AFC, ATC, krioklys), G3YYD 2Tone (raised cosine, vieno tono mute, Repeat Match) |
| Balso pranešimai | kaip WavPTT |
| VHF modulis | ON4KST pokalbiai ir aircraft scatter iš NBMODES-IC8TEM (GPL-3, IC8TEM); ON4KST protokolo formatas iš DO5AMF KST4Contest (GPL-3); DL2ALF AirScout UDP formatas; diapazonai iš vardo pokalbiuose, idėja ir pavyzdžiai iš DL2ALF ir DL8AAU wtKST (GPL-3); reljefas Copernicus DEM (DLR, Airbus, ES/ESA) |
| Įkvėpimas | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Varžybų taisyklės | iš oficialių organizatorių nuostatų |

**Aiuto › Informazioni e crediti** (Pagalba › Informacija ir padėkos) programoje rodo versiją ir padėkas.

## 20. VHF modulis: ON4KST pokalbiai ir aircraft scatter

VHF modulis yra antra programa, **YA-CONTEST-VHF**, skirta antram ekranui per VHF/UHF varžybas. Ji įdiegiama kartu su YA-CONTEST (meniu Start: «YA-CONTEST VHF»), bet paleidžiama tik jei YA-CONTEST jau veikia: kitaip parodomas įspėjimas ir ji užsidaro. Taip pagrindinė programa lieka lengva.

> ℹ Pastaba: Ryšys tarp dviejų programų yra vietinis (127.0.0.1, prievadas 12071). Jis įjungiamas **Impostazioni › Rete e cluster… › Collegamento modulo VHF** (Nustatymai › Tinklas ir klasteris… › VHF modulio ryšys) (numatytai įjungtas).

### Ką jis gauna iš YA-CONTEST

- jūsų šaukinį ir lokatorių, varžybas ir jų diapazonus;
- žurnalą: su kuo jau užmezgėte ryšį ir kuriuose diapazonuose;
- transiverio diapazoną;
- šaukinį, kurį rašote lauke: jei jis yra pokalbiuose, jis tampa pasirinkta stotimi.

Iš modulio galite nusiųsti pasirinktą šaukinį į YA-CONTEST (**Metti nel campo** (Įrašyti į lauką) arba dukart spustelėkite naudotoją) ir pasukti sukimo įrenginį į jį (**Gira il rotore** (Pasukti antenas)); iš sked – taip pat dažnį ir režimą (žr. **Sked** toliau).

### ON4KST pokalbiai

Reikia paskyros on4kst.org (šaukinys ir slaptažodis). Įrašykite juos modulio **Impostazioni…** (Nustatymai…); slaptažodis perduodamas atviru tekstu, todėl naudokite jį tik pokalbiams. Kambarys parenkamas automatiškai pagal diapazoną (50/70 MHz, 144/432 MHz, mikrobangos…) arba rankiniu būdu.

- Kairėje pranešimai: oranžiniai skirti jums, geltoni pasirinktos stoties, pilki jūsų.
- Dešinėje naudotojai su lokatoriumi, IARU atstumu km, azimutu, kitu aircraft scatter langu (✈) ir jau dirbtais diapazonais. **Žaliai** tie, su kuriais dabartiniame diapazone dar reikia užmegzti ryšį, **pilkai** tie, su kuriais jau užmegztas; kursyvu nesantys. **Nascondi già collegati** (Slėpti jau dirbtus) pašalina juos iš sąrašo. Daugelis diapazonus rašo varde («Ronny 2m-9cm», «23/13/6/3», «SWL»): modulis juos rodo po «+», o **žydrai** – tuos, kurie nurodo tik kitus diapazonus. Virš sąrašo pasirenkate tvarką (šaukinys, azimutas, atstumas), didžiausią atstumą km, **Nascondi assenti** (Slėpti nesančius) ir **Solo questa banda** (Tik šis diapazonas); kas diapazonų nenurodo, visada lieka sąraše.
- **Enter** siunčia pranešimą; su **Diretto alla stazione scelta** (Tiesiogiai pasirinktai stočiai) jis tampa «/cq ŠAUKINYS …» tik jai.

> ⚠ Dėmesio: Modulis niekada pats nerašo į pokalbius: kiekvienas pranešimas siunčiamas jūsų.

### Sked

Po naudotojų sąrašu yra skydelis **Sked**. Modulis skaito pranešimus tarp jūsų ir kitos stoties (tiesioginius arba viešus su jūsų šaukiniu) ir atpažįsta sked pasiūlymus su dažniu ir laiku, pavyzdžiui, «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Jis supranta sked žodžius (pasiūlymai, patvirtinimai, «ačiū už QSO», atsisakymai, «po 5 minučių», «dabar») anglų, italų, vokiečių (taip pat šveicarų, austrų ir liuksemburgiečių), prancūzų (taip pat belgų), olandų / flamandų, danų, švedų, norvegų, islandų, suomių, estų, latvių, lietuvių, lenkų, čekų, slovakų, slovėnų, kroatų, serbų, bosnių, juodkalniečių, makedonų, bulgarų, rusų, ukrainiečių, baltarusių, rumunų, vengrų, albanų, graikų, turkų, ispanų, katalonų, galisų, baskų, portugalų, maltiečių, airių, valų, gruzinų ir armėnų kalbomis (taip pat parašytus lotyniškomis raidėmis ir be diakritikų). Kiekvienam sked: UTC laikas, šaukinys, lokatorius (iš pranešimo arba naudotojų sąrašo), dažnis, diapazonas, režimas ir būsena.

| Būsena | Kada |
|---|---|
| proposto (pasiūlytas) | viena iš dviejų stočių pasiūlė dažnį ir laiką |
| confermato (patvirtintas) | atėjo «ok», «cfm», «rr», «va bene»… (taip pat tame pačiame pranešime kaip pasiūlymas) |
| fatto (įvykęs) | QSO su ta stotimi tame diapazone yra YA-CONTEST žurnale arba pokalbyje atėjo «tnx qso» |
| scaduto (pasibaigęs) | nuo sutarto laiko praėjo 15 minučių be QSO |

- Minutę prieš laiką eilutė tampa **oranžinė**, nustatytu laiku – **violetinė** (dvi minutes); virš sąrašo ir YA-CONTEST pranešimų eilutėje parodomas įspėjimas. Įjungus **Suono** (Garsas), girdimas ir sistemos įspėjamasis garsas.
- **Vai** (Eiti) (arba dukart spustelėkite eilutę, arba Enter): YA-CONTEST pereina į sked dažnį (tikrąjį: transverteriu pasirūpina programa), nustato režimą, įrašo šaukinį ir lokatorių į lauką ir, kai įjungta **Gira il rotore** (Pasukti antenas) ir sukonfigūruotas sukimo įrenginys, pasuka anteną į stotį. **Shift+spustelėjimas** ant Vai (arba meniu punktas dešiniuoju mygtuku) pasuka ilguoju keliu.
- **Nuovo…** (Naujas…), **Modifica…** (Keisti…) ir **Elimina** (Ištrinti) (arba klavišas Del) skirti sked, sutartiems balsu, telefonu ar kitame pokalbyje. Dešiniuoju mygtuku taip pat galite pakeisti būseną.
- Sked išsaugomi kiekvienai sesijai, profilio aplanke `sked`: vėl atidarius tą patį žurnalą, sąrašas grąžinamas.

> ℹ Pastaba: Atpažinimas atsargus: pranešimas be dažnio varžybų diapazonuose arba be laiko ar sked žodžio (sked, QRV, pse, try, ok…) nieko nesukuria. Jei sked trūksta, pridėkite jį mygtuku **Nuovo…** (Naujas…).

### Aircraft scatter

Pasirinkus stotį, modulis ieško lėktuvų, kurie per artimiausias 15 minučių praskris virš abiejų radijo horizonto netoli trasos (25 km koridorius). Kiekvienam rodoma pradžia, trukmė, skrydis, skrydžio lygis, atstumas nuo trasos ir pakilimo kampas, matomas iš jūsų ir iš DX. Violetiniai dabar atviri langai, raudoni tie, kurie atsidaro per 3 minutes. **Testo AS in chat** (AS tekstas į pokalbius) paruošia pranešimą su kitu langu, kurį perskaitote ir išsiunčiate.

**Zona forte** pasako, kiek sekundžių lėktuvas skrenda labai arti linijos tarp dviejų stočių, kur atspindys daug stipresnis: 650 km kelio viduryje tai apie 5 km į kiekvieną pusę 144 MHz ir 1,7 km 432 MHz. **Riflessi laterali (beta)**, įjungiama nustatymuose, padeda, kai kalnas uždaro tiesioginę liniją: išvardija lėktuvus už linijos, kuriuos mato abi stotys. Abu turite nukreipti antenas į lėktuvą, ne į kitą stotį; spustelėjus eilutę pasukama tavo antena. Nuostolis turi du įverčius, optimistinį ir atsargų, nes matavimų dar trūksta. Kalnai įskaičiuojami tik su Copernicus reljefu; kai AirScout aktyvus, sąrašas nerodomas.

Lėktuvų šaltiniai, bandomi šia tvarka:

| Šaltinis | Ko reikia |
|---|---|
| VRS serveris (Virtual Radar Server) | adresas, naudotojas ir slaptažodis; **Importa il file .feed di AirScout** (Importuoti AirScout .feed failą) nuskaito juos iš failo, kurį jau naudojate su AirScout |
| airplanes.live | API raktas (planai šiandien mokami) |
| adsb.fi | nieko: atviri duomenys, tik asmeniniam naudojimui |
| OpenSky | jūsų paskyros client_id ir client_secret; užklausos naudoja dienos kreditus |

Prisijungimo duomenys lieka jūsų profilio faile `modulo-vhf.json`, šiame kompiuteryje: jie nepatenka nei į žurnalus, nei į diagnostikos failus.

### AirScout

Jei naudojate DL2ALF AirScout, įjunkite jo serverį AirScout parinktyse (UDP, prievadas 9872): modulis paprašo jo trasos iki pasirinktos stoties ir rodo artimiausius lėktuvus su jų «potencialu» (100 = naudinga dabar, 50 = gali tapti). **Mostra in AirScout** (Rodyti AirScout) atidaro trasą jo žemėlapyje. Jei AirScout neatsako 30 sekundžių, modulis naudoja vidinį skaičiavimą.

### Reljefas (Copernicus)

Be AirScout modulis taip pat gali patikrinti optinį matomumą virš reljefo, jūsų ir DX iki lėktuvo, naudodamas skaitmeninį modelį Copernicus (GLO-90, apie 90 m; GLO-30 pageidaujant). Plytelės atsisiunčiamos tik jei įjungiate **Scarica il terreno Copernicus** (Atsisiųsti Copernicus reljefą) ir tik palei trasą; jos lieka profilio aplanke `dem`. Modulio **Impostazioni…** (Nustatymai…) taip pat pasirenkate savo antenos aukštį ir k koeficientą (numatytai 4/3).

> ℹ Pastaba: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### VHF įrankiai: Tropo, Spindulyje, Keli diapazonai, MS / EME

Apačioje, šalia kortelės **Aircraft scatter**, yra penkios pagalbinės kortelės varžyboms. Nustatymai yra modulio **Impostazioni…** (Nustatymai…) apačioje, dalyje «Strumenti VHF» (VHF įrankiai). Pirmoji, **Krypties patarimai**, parodo, kur verta pasukti anteną: ji kiekvienai krypčiai sudeda dar nedirbtų stočių kilometrus (ON4KST pokalbiai, clusteris, artimiausių 10 minučių skedai ir, mažu svoriu, lokatorių duomenų bazės) ir nuleidžia neseniai klausytas kryptis. **Sukti** arba spustelėjimas ant rožės nuveda anteną ten. **Klausymo ratas** pereina nuo vienos krypties prie kitos jūsų įrašytais laikais (azimutas/sekundės, pvz., `325/60, 0/60`), laikais, paimtais **Iš geriausių krypčių** arba **Iš tankiausių mažųjų kvadratų**: jis laukia, kol siunčiate arba lauke yra šaukinys, ir pristabdomas, jei anteną pasukate kitaip. Šalia kiekvieno etapo nurodytas miestas ir 6 simbolių mažieji kvadratai, kuriuose ta kryptimi daugiausia stočių (pvz., «Roma JN61FU 23, JN61GV 23»), suskaičiuoti IARU roboto duomenų bazėje (iaru.oevsv.at) 750 km atstumu nuo jūsų; atstumas keičiamas lauke **Mažieji kvadratai iki km**. **Visi mažieji kvadratai** atveria visą sąrašą, kvadratas po kvadrato ir visoms šalims: spustelėjus antena pasukama ten. Žemiau yra žingsniai po **±1, ±2, ±5 ir ±10** laipsnių, **laisvas sukimas** abiem kryptimis ir **STOP**. Pažymėjus **Atsižvelgti į tropo prognozę**, toliau nei 200 km esančios stotys sveria daugiau ten, kur tropo atviras. Galioja nuo 144 MHz; 50 ir 70 MHz su savo varnele; KB išjungta. Be sukimo įrenginio lieka priminimas sukti ranka.

**Tropo** — troposferinio sklidimo prognozė kitoms 72 valandoms, apskaičiuota IC8TEM **LIVETROPOVHF** varikliu (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): William Hepburn (dxinfocentre.com) ir F5LEN (tropo.f5len.org) tropo indekso žemėlapiai skaitomi spalva po spalvos ir imami mėginiai didžiuoju apskritimu nuo jūsų lokatoriaus link pagrindinių šalių (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Šiaurės Afrika…). Laukelyje šalia **Atnaujinti** pasirenkamas šaltinis: abu žemėlapiai arba tik vienas, arba **sava (GFS)** – LIVETROPOVHF «sava» prognozė, kurią modulis apskaičiuoja iš GFS modelio (NOAA) profilių. Ji apima maždaug 1000 km aplink jūsų 4 simbolių kvadratą, kas 3 valandas 3 dienoms, su tuo pačiu indeksu nuo 0 iki 10, 144 MHz diapazonui. Ji per pusantros minutės atsisiunčia apie 1,5 MB, tik jei ją pasirenkate, per kiekvieną naują modelio skaičiavimą (keturis kartus per dieną); jei NOAA neatsako, bando per Open-Meteo. Plonų bangolaidžių prie žemės ji gali nepastebėti.

- Lentelėje viena eilutė kiekvienai krypčiai (azimutas ir atstumas) ir vienas stulpelis kas 6 valandas; skaičius yra vidutinis indeksas trasoje, Hepburn legendos spalvomis. «Fino a» (Iki) – atstumas, iki kurio vidurkis išlieka 3 ar didesnis.
- Rožė kairėje rodo tas pačias kryptis valandą, pasirinktą **Ora** (Valanda): spalvotas spindulys siekia tiek, kiek kanalas lieka atviras.
- Viršuje geriausias tikėtinas atsivėrimas, su azimutu, į kurį pasukti anteną, ir diapazonais, kuriuos verta išbandyti (indeksas 2–4: 144; 4–6: dar 432; 6–8: dar 1296; nuo 8: kanalas (duct), dar ir mikrobangos), apribotais varžybų diapazonais.
- Spustelėkite eilutę (arba spindulį): išsami informacija ir **Gira il rotore** (Pasukti rotorių) ta kryptimi.
- Žemėlapiai atsisiunčiami taip, kaip daro LIVETROPOVHF (tie patys puslapiai, tie patys failai, kas 6 valandas), ir saugomi profilio aplanke `tropo`: vėl atidarius modulį per 6 valandas, jie iš naujo nesiunčiami. Jei nurodote įdiegto **LIVETROPOVHF** aplanką ir ten yra naujų žemėlapių (aplankas `Dati`), modulis naudoja juos nieko nesiųsdamas; **Apri LIVETROPOVHF** (Atidaryti LIVETROPOVHF) paleidžia programą su visu žemėlapiu ir realaus laiko spotais.

> ℹ Pastaba: Indeksas yra modelio prognozė: visada patvirtinkite švyturiais ir klasterio spotais.

**Spindulyje** — kas dabar yra antenos spindulio lape. Azimutas gaunamas iš YA-CONTEST rotoriaus (su **Segui il rotore** (Sekti rotorių)); be rotoriaus jį pasirenkate rankiniu būdu. Spindulio plotis kiekvienam diapazonui nustatomas **Impostazioni…** (Nustatymai…) (numatytasis 30° 144, 20° 432, 12° 1296).

- Šaltiniai: ON4KST pokalbių naudotojai (paryškinti), klasterio spotai nuo 50 MHz ir aukščiau su lokatoriumi (iš komentaro arba iš duomenų bazių), lokatorių duomenų bazės (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, iš tų pačių aplankų kaip YA-CONTEST).
- Pilka spalva tie, su kuriais jau dirbote dabartiniame diapazone, oranžine su ★ nauji kvadratai; apačioje naujų kvadratų ta kryptimi sąrašas. Rikiuojama pagal taškus (pirma nauji) arba pagal atstumą.
- Spustelėjus eilutę šaukinys ir lokatorius įrašomi į YA-CONTEST lauką.

**Keli diapazonai** — po kiekvieno QSO parodomi aukštesni varžybų diapazonai su ta stotimi: jau padaryti ar dar ne, kur ji aktyvi (ON4KST pokalbiai dabar, EME/GHz duomenų bazė, ankstesnių varžybų žurnalai žurnalų aplanke) ir taškai (IARU km). Spustelėkite diapazoną, kad paruoštumėte pranešimą (numatytasis «QSY 432.200?», keičiamas). **Invia in chat e crea gli sked** (Siųsti į pokalbį ir sukurti sked) išsiunčia jį privačiai ON4KST pokalbiuose ir į Sked sąrašą įtraukia po įrašą kiekvienam dar nepadarytam diapazonui (pirmas po 3 minučių, paskui kas 3); **Solo sked** (Tik sked) į pokalbius nerašo. Diapazonai, kuriuos stotis nurodo savo varde pokalbiuose, pažymėti «dichiarata in chat» (nurodyta pokalbiuose).

**MS / EME** — įrašykite korespondento lokatorių (arba pasirinkite stotį pokalbiuose).

- Kairėje artimiausi pagrindinių meteorų srautų maksimumai (Kvadrantidai, Lyridai, Eta Akvaridai, dieniniai Arietidai ir Zeta Perseidai, Pietiniai Delta Akvaridai, Perseidai, Drakonidai, Orionidai, Leonidai, Geminidai, Ursidai), su data, kasmet apskaičiuojama pagal Saulės ilgumą, ir ZHR iš IMO (International Meteor Organization) kalendoriaus. Spustelėkite srautą, kad jį pasirinktumėte.
- Viduryje, valanda po valandos, radianto padėtis, matoma iš ryšio trasos vidurio taško, ir našumo įvertis (geltonai geriausios valandos): radiantas turi būti virš horizonto, geriausia vidutiniame aukštyje ir šone trasos atžvilgiu. Šonas rodo, į kurią pusę keliais laipsniais pasukti anteną.
- Dešinėje Mėnulis (azimutas ir aukštis nuo jūsų ir nuo korespondento) ir kitų 48 valandų EME langai, t. y. kada Mėnulis yra virš mažiausio aukščio (numatytasis 5°) iš abiejų stočių. Mėnulio padėtis gaunama iš LIVETROPOVHF (tikslumas apie 0,3°). Viršuje taip pat rodomas jūsų aido ir ryšio su korespondentu Doplerio poslinkis bei yra **Sekti Mėnulį**, leidžiantis YA-CONTEST sukimo įrenginiui jį sekti (10 skyrius, «Sukimo įrenginiai»).

### Panadapteris VHF modulyje

Kortelė **Panadapter** (apačioje, šalia **Aircraft scatter**) rodo tą patį panadapterį kaip YA-CONTEST — spektrą, krioklį, priartinimą, fiksuotą skalę, spalvas, klasterio, ON4KST pokalbių (violetine) ir skimmerio žymes — tik antrame ekrane, kartu su pokalbiais. **Stacca in una finestra** (Atskirti į langą) perkelia jį į atskirą langą; uždarius jį, panadapteris grįžta į kortelę.

- **SDR vienu metu naudoja tik viena programa.** **Apri il panadapter** (Atidaryti panadapterį) paprašo SDR iš YA-CONTEST: ten panadapteris (ir CW priėmimas iš SDR) užsidaro, o SDR atsidaro modulyje. Jei vėl atidarote panadapterį YA-CONTEST, modulis uždaro savąjį ir SDR grįžta į pagrindinę programą; uždarius modulį SDR atsilaisvina. Kad SDR visada liktų pagrindinėje programoje, nuimkite žymę nuo **Panadapter nel modulo VHF** (Panadapteris VHF modulyje) per **Impostazioni › Radio, keyer e audio… › Panadapter** (Nustatymai › Transiveris, manipuliatorius ir garsas… › Panadapteris): modulis gauna atsisakymą su priežastimi.
- **Šaltinis ir nustatymai** (SDRplay, IC-7610, TCI arba ExtIO, stiprinimai, transverteris, transiverio IF lizdas, IC-7610 poslinkis ir inversija, skimmerio kanalai ir slenkstis) lieka YA-CONTEST: modulis juos gauna su ryšiu. Modulyje pasirenkama tik krioklio sparta, vidurkinimas, spalvos, skalė, spotai ir skimmeris.
- **Spustelėjimus vykdo YA-CONTEST**: spustelėjimas = QSY, dešinysis mygtukas = split (TX ties spustelėtu dažniu; dešinysis mygtukas ant raudonos linijos = split išjungtas), spustelėjimas ant žymės = QSY ir šaukinys lauke kaip band map. Galioja tos pačios taisyklės kaip pagrindinėje programoje: jokio siuntimo švyturių segmentuose, jokių komandų siuntimo metu.
- **CW ir RTTY skimmeriai**: veikia modulyje su I/Q, kurį gauna modulis, kiekvienas turi savo žymimąjį laukelį; šaukiniai patenka į YA-CONTEST band map (SKM, švyturiai gintarine spalva) ir grįžta į panadapterį kaip žymės.

**IC-7610 virš 50 MHz.** IC-7610 priima iki 60 MHz (HF ir 6 m). Nuo 4 m ir aukščiau (70, 144, 432 MHz…) reikia radijo stoties transverterio (**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio** (Nustatymai › Transiveris, manipuliatorius ir garsas… › Transverteris › Radijo stotyje)): tada skalė rodo tikrąjį dažnį (TD + generatorius), o spustelėjimai grąžinami į TD. Jei transverterio nėra arba jo generatorius neperkelia diapazono į radijo stoties aprėptį, vietoje skalės pasirodo įspėjimas «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 virš 50 MHz: reikia transverterio diapazonui …) su mygtuku **Apri le impostazioni…** (Atidaryti nustatymus…) (atidaro Transverter kortelę YA-CONTEST); skimmeris sustoja, kol skalė nėra tikra. Ta pati taisyklė galioja YA-CONTEST panadapteryje.
