# YA-CONTEST - Manual de utilizare

## 1. Ce este YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") este un logger pentru concursurile radioamatoricești HF și VHF, scris de IC8TEM. Rulează pe Windows (de la Windows 7 SP1 la Windows 11), Linux și macOS, în C# cu .NET 8 și Avalonia. Este software liber: GNU General Public License v3.0 sau ulterioară.

Programul are **o singură fereastră**, care se adaptează la ecran: de la laptopul cu 1024×768 la monitorul de 1920×1080 și mai mare. În fereastră se află logul, câmpul indicativului cu schimbul de control, macro-urile F1–F12, check partial, punctajul, clusterul, harta, textul recepționat în RTTY și CW cu cascada sa (waterfall) și panoul QTC pentru WAE.

Ce face, pe scurt:

| Parte | Ce conține |
|---|---|
| Concursuri | 435 de definiții de concurs în `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE cu QTC, concursuri RTTY, VHF IARU și ARI, QSO party…); se pot importa și definițiile UDC din N1MM |
| Punctaj | în timp real: dubluri, multiplicatori, starea indicativului pe fiecare bandă, distanțe și azimut, rată, ODX |
| Introducere | Enter ESM ca în N1MM sau stil CT/QARTest, check partial (Master.dta, MASTER.SCP), N+1, call history, locatoare, verificarea schimbului înainte de înregistrare |
| Stație radio | CAT cu Hamlib (port COM/USB cu punte internă, sau rigctld), stații în rețea Icom și Kenwood TS-890/TS-990 cu audio LAN, PTT, TUNE |
| CW | WinKeyer, liniile DTR/RTS, ton audio sau CW prin CAT; decodor CW cu cascadă orizontală și DeepCW; tastatură CW |
| RTTY | recepție cu motorul IonoTTY (decodoarele A, B și C = DeepRTTY), cascadă verticală ca în MMTTY, AFC, ATC, mute pe un ton, Repeat Match; emisie AFSK sau FSK |
| SSB | mesaje vocale WAV prelucrate ca în WavPTT (volum, filtru, compresor), voce compusă literă cu literă, TCI |
| Periferice | amplificatoare (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotoare (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Rețea | cluster telnet cu skimmer, UDP ca în N1MM, WSJT-X/JTDX/MSHV, punctaj online, Club Log, QRZ.com, multi-operator cu interlock |
| Exporturi | Cabrillo 3, ADIF, EDI (un fișier pe bandă), CSV, etichete QSL, rezumat; import din Cabrillo, ADIF și EDI |
| Siguranța logului | fiecare QSO este scris imediat pe disc, anulare, copie de siguranță într-un dosar |

**Credite principale.** Motor RTTY: IonoTTY de OK2ZAW (GPL-3). Decodor C: DeepRTTY de e04. Decodor CW: CWKey de IZ0JNY (GPL-3), dezvoltat împreună cu IC8TEM; DeepCW de e04 (MIT) cu ONNX Runtime. CAT și rotoare: Hamlib (LGPL). Protocoalele rotoarelor și CALL3 din YA-ROT de IC8TEM. Icom în rețea: portare din wfview. Țări: cty.dat de AD1C. Limitele zonelor CQ și ITU: HB9HIL (MIT). Interfață: Avalonia; fonturi Inter și Roboto Mono. Inspirație: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). Lista completă este în capitolul 19.

> ⚠ Atenție: Regulile concursurilor marcate «da verificare» (de verificat) în lista concursurilor trebuie comparate cu regulamentul oficial înainte de concurs.

## 2. Instalare și prima pornire

### Pachete

Nu trebuie instalat .NET: fiecare pachet conține deja tot ce trebuie.

| Pachet | Sistem | Note |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 pe 64 de biți | Hamlib inclus, cu DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 pe 64 de biți | programul de instalare al aceluiași pachet |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 pe 32 de biți | Hamlib inclus, cu DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib inclus, cu DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 și ulterioare, 32 de biți | .NET 6, Hamlib inclus, **fără DeepCW**. Conexiunile la internet folosesc TLS 1.2: neîncercat pe Windows 7 |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 și ulterioare | programul de instalare al aceluiași pachet. Conexiunile la internet folosesc TLS 1.2: neîncercat pe Windows 7 |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 și ulterioare, 64 de biți | .NET 6, Hamlib inclus, **fără DeepCW**. Conexiunile la internet folosesc TLS 1.2: neîncercat pe Windows 7 |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux pe 64 de biți | Hamlib din pachetul `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib din pachetul `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib din pachetul `libhamlib4`, **fără DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **fără DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib din Homebrew; aplicație nesemnată |

Pachetele se găsesc pe pagina *Releases* a proiectului pe GitHub.

**Windows.** Cu arhiva zip: dezarhivează dosarul și pornește `YA-CONTEST.exe`. Cu programul de instalare: urmează paginile (italiană, engleză sau spaniolă); poți alege pictograma de pe desktop. Programul de instalare cere drepturi de administrator, sau instalarea doar pentru tine.

**Avertismentul Windows la prima instalare.** YA-CONTEST pentru Windows nu are semnătura digitală cu plată. Prima dată Windows poate afișa «PC protetto da Windows» (Windows v-a protejat PC-ul) cu «autore sconosciuto» (editor necunoscut). Descarcă programul doar de pe pagina oficială, `https://github.com/ic8tem/YA-CONTEST/releases`. Dacă l-ai luat de acolo, apasă **Ulteriori informazioni** (Mai multe informații) și apoi **Esegui comunque** (Executare în orice caz). Ca să fii sigur că fișierul este cel publicat, deschide Linia de comandă în dosarul fișierului și scrie `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: numărul trebuie să fie egal cu cel de lângă numele fișierului din `SHA256SUMS.txt`, pe aceeași pagină. Dacă este diferit, nu-l deschide și descarcă-l din nou.

**Linux.** Dezarhivează și pornește `./YA-CONTEST`. Pentru stația radio este nevoie de pachetul `libhamlib4`; pentru porturile seriale utilizatorul tău trebuie să fie în grupul `dialout`.

**macOS.** Dezarhivează; aplicația nu este semnată, deci sistemul cere confirmare la prima deschidere. Hamlib se instalează cu Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Dosarele de date

Setările, logurile și bazele de date nu stau în dosarul programului, ci în dosarul profilului:

| Sistem | Dosarul profilului |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux și macOS | `~/.config/YA-CONTEST` |
| Versiunea portabilă | `profilo` în dosarul programului |

În dosarul profilului:

| Fișier sau dosar | Conținut |
|---|---|
| `impostazioni.json` | toate setările |
| `impostazioni.buona.json` | copia setărilor făcută la ultima pornire reușită: se folosește singură dacă fișierul se deteriorează |
| `impostazioni.illeggibile-DATA.json` | fișierul deteriorat, pus deoparte |
| `edi-scritti.json` | servește la recunoașterea fișierelor EDI modificate manual |
| `log` | logurile (`.yalog`) și textul decodat al zilei (`decodifica_AAAAMMGG.txt`) |
| `dati` | baze de date: Master.dta, MASTER.SCP, call history, CALL3, fișiere VHF |
| `voce` | literele și cifrele înregistrate pentru vocea compusă |
| `WAV` | fișierele mesajelor vocale |
| `contest` | definiții de concurs importate (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | cty.dat descărcat (are prioritate față de cel al programului) |
| `regolamenti.json` | rezultatul ultimei verificări a regulamentelor |
| `eccezioni-nominativi.txt` | țările pe care le-ai dat tu indicativelor («… è di…» (… este din…), capitolul 5) |

**Versiunea portabilă.** În pachet există fișierul `portable.txt.esempio`. Redenumește-l în `portable.txt`: din acel moment setările și logurile stau în dosarul `profilo` de lângă program, de exemplu pe un stick USB. Programul de instalare nu copiază `portable.txt`.

### Prima pornire

1. Prima dată, pe fiecare PC se deschide **Bande di questa postazione** (Benzile acestui post): bifează-le pe cele pe care le poți folosi de aici. Apoi, la o instalare nouă, se deschide **Verifica guidata** (Verificare ghidată): pas cu pas verifică indicativul, stația, emisia, sunetul și restul (capitolul 15). Dacă ai oprit-o și lipsește indicativul, se deschide fereastra **Stazione** (Stație): scrie indicativul și locatorul.
2. **File › Nuovo contest…** (Fișier › Concurs nou…): alege concursul (capitolul 4).
3. **Impostazioni › Radio, keyer e audio…** (Setări › Stație, keyer și audio…): conectarea stației, PTT, CW, RTTY, audio.
4. **Impostazioni › Rete…** (Setări › Rețea…): cluster, UDP, punctaj online.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Setări › Baze de date › Descarcă cty.dat și MASTER.SCP actualizate).
6. Pentru fonie: **Impostazioni › Macro e messaggi vocali…** (Setări › Macro-uri și mesaje vocale…).

### Actualizarea bazelor de date

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** descarcă `cty.dat` de pe country-files.com (AD1C) și `MASTER.SCP` de pe supercheckpartial.com. Fișierele ajung în profil; programul le recitește imediat, și în timpul concursului: țările și punctele se recalculează, iar logul deschis rămâne cum este, inclusiv comanda Anulează. Un mesaj în bara de jos spune ce a fost actualizat. Țările pe care le-ai corectat tu («… è di…») rămân.

**Actualizările programului.** La fiecare pornire (după 15 secunde) și apoi la fiecare 6 ore, YA-CONTEST verifică pe GitHub dacă există o versiune mai nouă. Implicit face totul singur și **niciodată în timpul concursului**: în concurs nu caută și nu descarcă nimic, așteaptă sfârșitul (**Controlla adesso** (Verifică acum) funcționează mereu). Apoi descarcă noua versiune în fundal, verifică dacă fișierul este identic cu cel publicat (SHA-256 declarat de GitHub), anunță printr-un mesaj jos și o instalează **când închizi programul**; data următoare se deschide deja actualizat. Dacă este în desfășurare concursul logului deschis sau ultimul QSO este de acum mai puțin de o oră, nu instalează nimic și așteaptă închiderea următoare. La fel dacă tocmai oprești PC-ul. Dacă din același dosar este deschisă altă copie a YA-CONTEST sau modulul VHF pornit de tine, actualizarea așteaptă închiderea următoare: în acest caz închide modulul înaintea programului. Cel deschis de program se închide singur. Logul, setările și profilul portabil rămân. Aceleași opțiuni sunt în **Impostazioni › Rete… › Aggiornamento automatico** (Setări › Rețea… › Actualizare automată), cu tipul instalării și data ultimei verificări. Modul de actualizare depinde de cum l-ai instalat:

| Instalare | Cum se actualizează |
|---|---|
| Windows cu setup-ul | La închidere pornește noul setup în mod silențios (dacă ai instalat pentru toți utilizatorii, Windows cere permisiunea de administrator). |
| Linux cu pachetul .deb | Cu apt, ca restul sistemului: pachetul adaugă singur arhiva semnată a YA-CONTEST, deci actualizarea vine prin **Actualizări software** sau cu `sudo apt update && sudo apt upgrade`. Actualizările automate ale sistemului (unattended-upgrades) nu îl ating, așa că nu se schimbă în plin concurs. În plus o face și programul: descarcă pachetul nou și îl instalează la închidere; sistemul îți cere parola. Dacă apt l-a actualizat deja, nu cere nimic. |
| Linux: `.rpm`, Arch, Slackware | Programul descarcă pachetul nou și îl instalează la închidere; sistemul îți cere parola. |
| Dosar portabil (zip pentru Windows, tar.gz pentru Linux, zip pentru macOS), `.AppImage`, `YA-CONTEST.app` | La închidere versiunea nouă ia locul celei vechi: fișierele tale (profilul, portable.txt, logurile) nu sunt atinse. Dacă ceva nu merge bine, revine singură versiunea dinainte. Cu `.AppImage` și `YA-CONTEST.app` cea veche rămâne alături, cu numele terminat în `.vecchio`, până când cea nouă s-a deschis: dacă cea nouă nu pornește, șterge-o și scoate `.vecchio` din nume. Dosarul trebuie să poată fi scris; dacă nu, se deschide pagina release-ului. |

**Cât durează.** Schimbul fișierelor este de obicei o chestiune de secunde; pe un PC lent sau încărcat poate dura vreo două minute. Dacă între timp faci dublu clic pe YA-CONTEST, nu se deschide imediat: așteaptă sfârșitul și se deschide singur, o singură dată.

**Dacă actualizarea se întrerupe** (curent, antivirus), cu dosarul sau cu setup-ul de Windows, la prima pornire YA-CONTEST pune la loc versiunea dinainte, se redeschide și îți spune. Dacă în schimb nu se deschide, în dosarul lui găsești `RIPRISTINA-YA-CONTEST.cmd` (`ripristina-ya-contest.sh` pe Linux și Mac): fă dublu clic și revine versiunea dinainte. Fișierul există doar până când versiunea nouă s-a deschis cu bine. Cu setup-ul, Windows pune la loc versiunea dinainte și singur, prima dată când intri din nou în sesiune; dacă l-ai instalat pentru toți utilizatorii, îți poate cere permisiunea de administrator.

> ℹ Notă: dacă în calea Windows apare un accent (de exemplu utilizatorul «Nicolò»), până la 0.9.9 actualizarea automată nu se instala: descarcă manual această versiune, următoarele vin singure.

**Aiuto › Aggiornamenti del programma** (Ajutor › Actualizările programului) are: **Controlla adesso** (Verifică acum); **Installa ora l'aggiornamento scaricato (e riapri)** (Instalează acum actualizarea descărcată și redeschide); **Torna alla versione precedente…** (Revino la versiunea anterioară…); **Controllo automatico all'avvio e ogni 6 ore** (Verificare automată la pornire și la fiecare 6 ore) da/nu; **Scarica da solo e installa alla chiusura** (Descarcă singur și instalează la închidere) da/nu (cu «nu» se deschide o fereastră care întreabă: **Installa ora e riapri** (Instalează acum și redeschide), **Alla chiusura** (La închidere), **Più tardi** (Mai târziu), **Salta questa versione** (Sari peste această versiune)); **Anche le versioni di prova** (Și versiunile de test) da/nu (cu «nu» vin doar versiunile oficiale).

**Revenirea la versiunea anterioară.** Dacă o versiune nouă nu îți convine, **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Ajutor › Actualizările programului › Revino la versiunea anterioară…) o descarcă pe cea pe care o aveai înainte, o verifică și o pune la loc; logurile și setările rămân. Versiunea respinsă nu se mai instalează singură: programul o așteaptă pe următoarea. E nevoie de internet și nu se coboară sub 0.9.5. Dacă ai deschis loguri cu versiunea nouă, fă mai întâi o copie a lor. Cu pachetele Linux programul descarcă fișierul și îți dă comanda de scris.

**Pachetele Linux.** Parola o cere sistemul (polkit, comanda `pkexec`), nu YA-CONTEST. Dacă anulezi, dacă parola este greșită sau dacă sistemul este ocupat, rămâne versiunea dinainte și programul o spune o dată; acea versiune nu se mai propune singură. În **Impostazioni › Rete… › Aggiornamento automatico** (Setări › Rețea… › Actualizare automată) găsești motivul și comanda de dat manual; ca să încerci din nou: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Ajutor › Actualizările programului › Verifică acum). Dacă `pkexec` lipsește, pachetul se descarcă și îl instalezi tu cu acea comandă. Acolo unde pachetele nu se pot instala astfel (de exemplu Fedora Silverblue) se deschide pagina release-ului.

> ℹ Notă: Cu `.rpm`, Arch și Slackware actualizarea automată începe de la versiunea care o conține: pe aceea o instalezi manual, următoarele vin singure. Instalarea pachetelor Linux din program nu a fost încă încercată pe sisteme reale.

Pentru a instala pe Linux cu apt (o singură dată; apoi actualizările vin singure):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Sau descarcă `ya-contest_<versione>_amd64.deb` de pe pagina release-ului și instalează-l cu `sudo apt install ./ya-contest_<versione>_amd64.deb`: arhiva se adaugă singură, prima dată; dacă apoi o elimini, nu mai revine. Comenzile sunt `ya-contest` și `ya-contest-vhf`, iar cele două intrări sunt în meniul de aplicații (Radioamatori). Pentru a elimina totul: `sudo apt purge ya-contest`.

**Baze de date incluse.** Pachetul conține deja `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (locatoare VHF) și `vhfdb_eme_ghz.txt` (EME și GHz), în dosarul `data/db` al programului: check partial, N+1 și locatoarele funcționează imediat. `vhf.csv` și `MasterVHF.dta` provin din baza de date a concursurilor europene VHF ale IARU Regiunea 1. Un fișier cu același nume în dosarul `dati` al profilului îl înlocuiește pe cel inclus. La prima pornire, apoi la fiecare 7 zile, programul descarcă singur `cty.dat` și `MASTER.SCP` actualizate (în liniște; apare un mesaj doar dacă e ceva nou). Locatoarele VHF ale robotului IARU nu se descarcă singure, pentru că site-ul nu permite asta programelor: rămâne copia inclusă până când pui una nouă în dosarul `dati`. Dacă check partial nu găsește nicio bază de date, în panou apare un avertisment cu remediul.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Setări › Baze de date › Deschide dosarul bazelor de date…) deschide dosarul `dati`. Poți copia acolo manual:

| Fișier | Utilizare |
|---|---|
| `*.dta` (Master.dta) | check partial; un nume care conține «VHF» este tratat ca bază de date VHF |
| `*.scp` (MASTER.SCP) | check partial și N+1; decodorul C pentru RTTY îl folosește pentru a corecta indicativele |
| `*history*.txt` | call history: schimbul deja cunoscut al indicativului. Dacă numele începe cu codul concursului (ex. `CQWWCW_history.txt`) este valabil doar pentru acel concurs |
| `CALL3*` | locatoarele indicativelor (VHF) |
| `*VHF*.csv` | locatoarele indicativelor (VHF) |
| `*EME*.txt` | locatoarele stațiilor EME |
| `groups.json`, `dxcc_matches_one_iota.json` | lista oficială IOTA: numele grupului, verificarea referinței, referința propusă (vezi mai jos) |

Bazele de date se citesc la pornire, în fundal; **Impostazioni › Banche dati › Ricarica le banche dati** (Setări › Baze de date › Reîncarcă bazele de date) le recitește fără repornire.

**Lista IOTA.** Fișierele oficiale de pe iota-world.org sunt pentru uz personal necomercial, de aceea nu sunt în pachet și programul nu le descarcă singur. Descarcă-le tu de pe pagina **Downloads** a iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…**): sunt necesare `groups.json` și `dxcc_matches_one_iota.json`. Pune-le în dosarul `dati` (**Elenco IOTA: apri la cartella dove metterlo…**, Lista IOTA: deschide dosarul unde se pune) și reîncarcă bazele de date. Dacă lipsesc, la deschiderea unui concurs cu câmpul IOTA apare o dată avertismentul cu remediul; programul funcționează oricum, fără numele grupurilor și fără verificarea referințelor.

## 3. Fereastra principală

De sus în jos:

| Zonă | Ce conține |
|---|---|
| Bara de meniuri | File, Modifica, Visualizza, Impostazioni, Aiuto (Fișier, Editare, Vizualizare, Setări, Ajutor); în dreapta numele concursului, indicativul și ceasul UTC; alături, când e nevoie, pauza în curs, timpii pe bandă și numărătoarea inversă până la sfârșitul concursului (capitolul 5) |
| Banda stației | frecvența, butonul modului, RUN/S&P, TUNE, starea stației; în dreapta benzile concursului dintre cele ale acestui post |
| Zona panourilor | log, text recepționat, QTC, check partial, puncte, cluster, hartă |
| Rândul de introducere | indicativ, câmpurile schimbului, trei rânduri de informații și, când e nevoie, avertismentele și QSO-urile «Da finire» (De terminat); în dreapta macro-urile F1–F12 pe 3 rânduri × 4 coloane |
| Bara de stare | QSO, puncte, multiplicatori, QTC, ODX, rată; punctaj; amplificator; în dreapta textul emis și mesajele |

### Banda stației

- **Frecvența** în kHz, citită de la stație. Devine roșie, cu textul «CAT perso» (CAT pierdut), când stația nu mai răspunde (capitolul 10). Alături poate apărea cu roșu «PTT non rilasciato: controlla la radio» (PTT neeliberat: verifică stația; capitolul 10). La IC-9700, dacă pe stație este ales SUB, pe rândul de dedesubt apare **ascolto 432,200 ⇄** (ascultare 432,200 ⇄): logul, numerele și rotorul rămân pe MAIN, iar un clic le schimbă între ele. Cu «?» la sfârșit programul nu știe încă care dintre cele două receptoare a schimbat banda (capitolul 10).
- **Butonul modului**. Clic: modul următor dintre cele ale concursului; în HF se trece și prin RTTY când concursul nu îl prevede (un avertisment amintește că QSO-urile valorează 0 puncte). Clic dreapta: toate modurile (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). Un mod pe care regulamentul nu îl prevede este marcat «non previsto dal regolamento: QSO a 0 punti» (neprevăzut în regulament: QSO-uri cu 0 puncte): acele QSO-uri nu dau multiplicatori, iar stația se poate lucra din nou în modul corect. Un mod nepermis doar pe banda folosită are scris alături «solo un avviso» (doar avertisment): QSO-ul se înregistrează oricum. FM și AM contează ca SSB.
- **RUN / S&P**. Clic: trece de la unul la celălalt (și Alt+U). În RUN butonul este galben. În HF se schimbă și singur: F1 trece în RUN, iar dacă rotești VFO-ul departe de frecvența CQ-ului se trece în S&P. **Ctrl+Q** revine la frecvența și la modul CQ-ului, în RUN (capitolul 5).
- **TUNE**: purtătoare pentru acord (capitolul 10). În timpul acordului butonul își schimbă culoarea și numără secundele.
- **− 28 WPM +** (doar în CW, lângă TUNE): viteza CW cu mouse-ul, 1 WPM pe clic sau cu rotița; PgUp / PgDn cu 2.
- **Panoul stației** (opțional): un rând sub bandă, doar dacă există un rotor (capitolul 10, «Rotoare») sau o stație la distanță cu IP-TRX-CTRL.
- **Starea stației**: numele stației și starea conexiunii, split, RIT, keyerul și viteza CW, azimutul rotorului, eventualele erori RTTY.
- **Benzile concursului** (în dreapta, cel mult 10), dintre cele ale acestui post (capitolul 15). Banda folosită este evidențiată; pentru indicativul pe care îl scrii celelalte benzi sunt colorate: multiplicator, nou, dublură (tăiat). Clic pe o bandă: QSY pe ultima frecvență folosită pe acea bandă în modul curent, altfel pe o frecvență tipică.

### Bara de stare

În stânga: `QSO`, `Punti` (puncte), `Molt.` (multiplicatori), `QTC`, `ODX` (VHF), `Rate` (rată) pe ultimele 10 QSO-uri; apoi punctajul cu cifre mari, starea amplificatorului și, dacă este pornită, reducerea zgomotului `NR 1,2 %` (procesorul folosit; clic = pornește/oprește). Cu reascultarea pornită există și **↺ 30 s** (capitolul 9). În dreapta: textul ultimei emisii (`TX: …` sau `▶ F1 …` în fonie) și mesajele programului, care dispar după 8 secunde.

### Aranjare automată

Cu **Visualizza › Disposizione pannelli…** (Vizualizare › Aranjarea panourilor…) pe «automatica» (automată, implicit) aranjarea depinde de lățimea ferestrei, împărțită la mărimea aleasă în Caratteri e dimensione (Fonturi și mărime):

| Lățime | Aranjare |
|---|---|
| sub 1200 px (compactă) | în stânga bandmap-ul; apoi logul, dedesubt textul recepționat în modurile digitale; în dreapta file: Check, QTC, Punti, Mappa (Check, QTC, Puncte, Hartă) |
| 1200–1700 px (medie) | în stânga bandmap-ul; log, Check partial fix, file (Mappa, QTC, Punti) |
| peste 1700 px (lată) | în stânga bandmap-ul; la mijloc logul, cu textul recepționat și QTC alăturate dedesubt; în dreapta Check sus și filele jos (în concursurile VHF cu harta: hartă mare sus în dreapta, Check și Punti în file dedesubt) |

În concursurile VHF harta este opțională: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Vizualizare › Hartă în concursurile VHF: da/nu — schimbă) (implicit da).

Între o coloană și alta există un separator care se trage cu mouse-ul pentru a lărgi sau îngusta coloanele (band map, log, check, puncte/hartă); lățimile alese rămân, pentru fiecare dispunere.

Panoul **Testo ricevuto** (Text recepționat) apare doar în modurile digitale (RTTY, PSK, FT8, FT4) și în CW cu decodorul pornit. Panoul **QTC** apare doar în concursurile cu QTC (WAE). În concursurile cu locatoare harta este cea a locatoarelor. Harta locatoarelor se mută trăgând-o cu mouse-ul; rotița schimbă zoomul (punctul de sub mouse rămâne pe loc); dublu clic = din nou centrată pe locatorul tău. Un clic pe un punct arată timp de 15 secunde detaliile QSO-ului: indicativ, oră, bandă, mod, schimb trimis și primit, km, puncte și bonus. În titlul hărții: **Etichette** (Etichete) (numele pătratelor, când e loc) și **Confini** (Granițe) (coaste și granițe de stat, și pe hărțile zonelor); alegerile rămân. Alegerea **Stati USA** (Statele SUA) arată cele 50 de state (Alaska și Hawaii în caseta de jos): verzi cele lucrate (din schimbul primit), cu numărătoarea jos.

**Banda punctajului.** Sub banda stației, cu litere mari: QSO-uri, puncte, multiplicatori (dacă concursul îi are), QTC și rată. În banda stației, lângă starea stației: în concursurile VHF **ODX** (indicativ și km), cu punctajul în dreapta în bandă; în HF **punctajul**. În log ultima coloană arată multiplicatorii noi și, în concursurile cu bonus (IAC: pătrat nou), bonusul obținut cu acel QSO (ex. «bonus +500 JN61»).

**Mod sau bandă nepermise.** Dacă regulamentul nu admite modul în care ești pe acea bandă, sub câmpuri apare un rând cu chenar și cu motivul, de exemplu «⚠ 2 m FM: …». Este doar un avertisment: QSO-ul se înregistrează oricum. Acolo unde FM este admisă de la 10 GHz în sus, pe acele benzi nu avertizează. Se oprește din **Tasto Invio** (Tasta Enter; capitolul 15).

**Sfârșitul concursului.** În ultimele 15 minute, lângă ceas citești «Fine fra 12 min» (Sfârșit peste 12 min), apoi «GARA FINITA» (CONCURS ÎNCHEIAT). QSO-urile făcute după aceea rămân în log cu «(dopo la fine)» (după sfârșit) și valorează 0 puncte. Se întâmplă doar acolo unde datele și durata concursului sunt sigure; începutul se corectează în orele de activitate (Ctrl+O). Se oprește din **Tasto Invio** (Tasta Enter; capitolul 15).

**Rândurile logului.** Clic dreapta pe un rând din log deschide fereastra de modificare a acelui QSO (OK salvează, Anulează îl lasă cum era; punctajul se recalculează de la zero în orice caz). Clic dreapta pe partea goală a logului deschide meniul pentru a alege câte rânduri se văd (toate, ultimele 5, 10, 15, 20), cu opțiunile pentru QSO-ul selectat; **Ctrl+clic dreapta** pe un rând îl deschide pentru acel QSO. Același lucru din **Visualizza › Righe del log: … — cambia** (Vizualizare › Rânduri în log: … — schimbă), care trece pe rând prin opțiuni. Cu un număr, logul ia înălțimea acelor rânduri, iar restul spațiului merge la textul recepționat și la cascadă.

### Aranjare personalizată pe zone

În **Visualizza › Disposizione pannelli…** bifează **Personalizzata** (Personalizată) și alege o zonă pentru fiecare panou:

| Zonă | Poziție |
|---|---|
| Sinistra (Stânga) | coloana din stânga |
| Centro (Centru) | partea de sus a centrului |
| Centro in basso (Centru jos) | partea de jos a centrului |
| Destra in alto (Dreapta sus) | coloana din dreapta, sus |
| Destra in basso (Dreapta jos) | coloana din dreapta, jos |
| Nascosto (Ascuns) | panoul nu se vede |

| Panou | Zona implicită |
|---|---|
| Log | Centro |
| Testo RTTY/CW (Text RTTY/CW) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (Puncte) | Destra in basso |
| Cluster | Sinistra |
| Mappa (Hartă) | Destra in basso |

Mai multe panouri în aceeași zonă devin file. O zonă goală dispare; fără centru, ultima coloană ia restul spațiului. Separatoarele dintre zone se trag cu mouse-ul, iar dimensiunile se păstrează de la o pornire la alta. **Ripristina le zone di serie** (Restabilește zonele implicite) readuce tabelul de mai sus.

> ℹ Notă: Dacă ai pus QTC pe «Nascosto», Ctrl+Z în WAE îl readuce în zona sa implicită.

### Fonturi și mărime

**Visualizza › Caratteri e dimensione…** (Vizualizare › Fonturi și mărime…):

| Casetă | Ce face |
|---|---|
| Interfaccia (Interfață) | fontul pentru meniuri, panouri, butoane și ferestre. Implicit Inter (inclus, zero tăiat); sau un font al sistemului |
| Spaziatura fissa (Spațiere fixă) | fontul pentru indicative, câmpurile schimbului, log, text recepționat. Implicit Roboto Mono (inclus, zero tăiat) |
| Dimensione (Mărime) | 80, 90, 100, 110, 125, 140, 160 %: mărește sau micșorează toată fereastra, inclusiv textul |
| Anteprima (Previzualizare) | un rând de probă cu fontul cu spațiere fixă |

Fontul interfeței se aplică complet de la următoarea pornire; mărimea și spațierea fixă imediat (unele câmpuri de la următoarea pornire).

**Pe secțiuni ale ferestrei.** Sub casetele generale există un tabel cu un rând pentru fiecare parte a ferestrei: Log, Bandmap și cluster, Check partial, Text primit (RTTY/CW), Puncte, QTC, Hartă și Rândul de introducere (indicativul, câmpurile schimbului și rândurile de informații de dedesubt; tastele F1–F12 nu). Pentru fiecare alegi **fontul** («come il resto» (ca restul) = cel general) și **mărimea** în puncte, raportată la textul principal al secțiunii (de exemplu indicativele din check partial sau câmpul indicativului); «auto» = mărimea implicită, scrisă între paranteze. Restul secțiunii (titluri, antete, câmpuri) crește sau scade proporțional, inclusiv indicativele desenate în bandmap și textele hărții. Previzualizarea arată alegerea; **Ripristina** (Resetează) readuce un rând la «come il resto / auto», **Ripristina tutte le sezioni** (Resetează toate secțiunile) le readuce pe toate. Alegerile sunt valabile imediat după OK, fără repornire, și se adună la Mărimea generală (%).

**Tema** (meniul Visualizza › Tema, Vizualizare › Temă) alege una dintre cele șase teme din NBMODES-IC8TEM: **Chiaro** (Deschisă), **Notte** (Noapte), **Nero** (Negru), **Pastello azzurro** (Bleu pastel), **Malva** (Mov) și **Scia meteorica** (Dâră meteorică) (Notte, Nero și Scia meteorica sunt întunecate), sau, după linia de separare, una dintre cele trei teme proprii ale YA-CONTEST, toate întunecate și gândite pentru sesiunile lungi: **Arancione** (Portocaliu: fond brun cald, comenzi în portocaliu, avertismente în galben auriu), **Verde** (Verde: consolă verde închis, multiplicatorii din a doua serie în verde lime) și **Rosso** (Roșu: fond aproape negru cu accente roșii, puțină lumină albastră: potrivit pentru noapte). În cele trei teme culorile de stare rămân distincte: indicativ nou în bleu (în Rosso în auriu pal), multiplicator nou în roșu, dublură în gri tăiat. Punctul marchează tema folosită; schimbarea are efect imediat, fără repornire, și pentru band map, hărți și ferestrele de dialog, și rămâne salvată. Implicit tema este Notte; cine folosea vechea temă întunecată regăsește Notte, cine folosea tema deschisă regăsește Chiaro.

### Panourile

**Log.** Coloane: UTC, Banda, Modo, Nominativo (Bandă, Mod, Indicativ; cu «(dupe)» pentru dubluri), Inviato (Trimis), apoi câte un câmp recepționat pe coloană cu etichetele concursului, Pt (puncte) și Molt. (multiplicatori noi; «×2», «×3» dacă QSO-ul aduce mai mulți). În coloana Banda (Bandă) «⚠» marchează un QSO făcut cu CAT-ul pierdut; «(da completare)» (de completat) un QSO salvat cu schimbul incomplet; «(dopo la fine)» (după sfârșit) un QSO făcut după încheierea concursului, care valorează 0 puncte; «(loc. non confermato)» (loc. neconfirmat) un locator propus de program și niciodată auzit. Dublu clic pe un rând: editarea QSO-ului. Clic dreapta pe un rând: la fel. Del: șterge QSO-ul selectat, după o întrebare. Pentru celelalte opțiuni, între care **Locatore confermato** (Locator confirmat) și **… è di…** (… este din…; țara corectă, capitolul 5), Ctrl+clic dreapta pe rând. După un clic pe log este suficient să scrii: literele, cifrele și Enter revin în câmpul indicativului.

**Check partial.** Patru grupuri: indicativele din MASTER.SCP/Master.dta care conțin ce scrii (cel identic colorat), **N+1** (indicative care diferă printr-un semn, ordonate după eroarea tipică a modului), **Nel log** (În log; ultimele QSO-uri cu indicative asemănătoare; în gri cele de pe banda curentă), **Call history / locatore** (Call history / locator). Clic pe un indicativ: trece în câmpul indicativului.

**Multiplicatori pe bandă și pe mod** (**Visualizza › Moltiplicatori per banda e per modo…** (Vizualizare › Multiplicatori pe bandă și pe mod…) sau **Ctrl+M**): o fereastră cu un tabel pentru fiecare tip de multiplicator (țară, zonă, IOTA, provincie…); pentru fiecare valoare lucrată, o bifă în coloanele benzilor și modurilor (CW, SSB, DIG) în care ai lucrat-o deja, iar jos totalurile. Unde multiplicatorul contează pe bandă **și** pe mod, în caseta benzii sunt literele modurilor: **C** = CW, **S** = SSB, **R** = RTTY (**D** = digitale, dacă concursul admite mai multe); plină = făcut, ștearsă = lipsește. Trecând cu mouse-ul se citește pe larg. Literele apar și în ARI DX (C, S, R), unde însă multiplicatorul contează o singură dată pe bandă. Se actualizează singură la fiecare QSO; caseta **Cerca** (Caută) filtrează (ex. DL, 14, EU-031). Sub fiecare tabel este rezumatul: câți ai lucrat din câți sunt posibili și lista celor care lipsesc, când mulțimea este cunoscută (provincii, state SUA, secțiuni și celelalte liste ale concursului; zonele CQ 1–40 și ITU 1–90); la IOTA, cu lista oficială încărcată, numărătoarea pe continente (EU, AF, AS, NA, OC, SA, AN). Pentru multiplicatorii care contează pe bandă (de exemplu powiat-urile din SP DX RTTY, 380 de sigle) există și un rând pe bandă, «20 m: lavorati 12 su 380, mancano 368» (lucrați 12 din 380, lipsesc 368): un clic îl deschide cu lista celor care lipsesc pe acea bandă. Pe hartă, opțiunea **Isole IOTA** (Insule IOTA) arată grupurile lucrate în portocaliu peste toate grupurile din listă.

**Andamento del rate** (Evoluția rate-ului) (**Visualizza › Andamento del rate…** (Vizualizare › Evoluția rate-ului…) sau **Ctrl+R**): o fereastră care se actualizează singură după fiecare QSO (și la fiecare 30 de secunde, pentru că rate-ul ultimelor minute se schimbă și fără QSO-uri noi). Dublurile nu contează.

- Sus rate-urile în QSO/oră: **ultimi 10 QSO** (ultimele 10 QSO) și **ultimi 100 QSO** (ultimele 100 QSO) (ca în bara de stare: QSO-urile împărțite la timpul de la cel mai vechi dintre ele până acum), **ultimi 60 minuti** (ultimele 60 de minute), **ultimi 10 minuti** (ultimele 10 minute), și **migliori 60 minuti** (cele mai bune 60 de minute) și **migliori 10 minuti** (cele mai bune 10 minute) din concurs, cu ora la care s-au încheiat.
- Graficul de sus: QSO-urile din fiecare oră UTC, împărțite pe **bandă**, pe **mod** sau în **run / S&P** (alegerea **Barre** (Bare)). Culori fixe și ușor de deosebit și de cine nu vede bine culorile; peste opt benzi sau moduri ultimele intră la «altele». Trecând cu mouse-ul peste o oră apare detaliul: QSO, puncte, multiplicatori noi, împărțirea pe bandă/mod, run și S&P, cumulatele și, dacă există, logul precedent la aceeași oră.
- Graficul de dedesubt, cu aceeași axă a timpului: **QSO-urile**, **punctele QSO-urilor** sau **punctajul** cumulate (alegerea **Cumulato** (Cumulat)). Linia punctată continuă până la sfârșitul concursului cu rate-ul ultimelor 60 de minute.
- **Confronta con** (Compară cu): un log al aceluiași concurs (de obicei cel de anul trecut) din dosarul logurilor, sau **Altro file…** (Alt fișier…); se vede cu linie întreruptă, aliniat pe ore de la început, cu QSO-urile sau punctele cumulate. **Togli** (Elimină) îl ascunde.
- Tabelele **Per banda** (Pe bandă) și **Per modo** (Pe mod): QSO, puncte, multiplicatori noi, procentul din total și QSO-urile din ultima oră.
- **Proiezione a fine contest** (Proiecție la sfârșitul concursului): începutul (ora întreagă a primului QSO) și sfârșitul (din durata regulamentului, dacă definiția o indică), rate mediu și actual, câte QSO-uri la sfârșitul concursului cu rate-ul actual și cu rate-ul mediu, și un punctaj estimat cu multiplicatorii de acum (în realitate mai cresc: este o estimare prudentă).
- **Obiettivo** (Obiectiv): scrii un număr de QSO-uri sau de puncte; fereastra spune câte mai lipsesc și ce rate trebuie până la sfârșit, comparându-l cu cel actual. Obiectivul rămâne salvat.

**Punteggio** (Punctaj). Tabel pe benzi cu QSO, puncte și câte o coloană pentru fiecare tip de multiplicator, apoi totalurile, punctajul, formula, (de la 50 MHz în sus) coloanele **Media pt** (Medie pct) (puncte pe QSO, cu calculul din regulament) și **Media km** (Medie km) (media reală a distanței, fără multiplicatori și fără puncte bonus), dublurile, rata pe ultimele 10 și 100 de QSO-uri și durata.

**Bandmap e cluster** (Bandmap și cluster). Spoturile de pe banda curentă (implicit din ultimele 30 de minute), pe o riglă de frecvențe pe care se poate face clic (capitolul 11).

**Mappa** (Hartă). Trei vederi, din meniul derulant al panoului: **Locatori (VHF)** (Locatoare), **Zone CQ** (Zone CQ), **Zone ITU** (Zone ITU). Vederea inițială depinde de concurs.

- Locatoare: pătratele lucrate în verde, cercuri la 250, 500, 750 și 1000 km, o linie pentru fiecare QSO (cea mai lungă, ODX, în galben), sectorul rotorului, stația căutată ca pătrățel violet, ODX scris jos. Este nevoie de locatorul tău în Stazione (Stație).
- Zone: planiglob cu zonele lucrate în verde și zona indicativului curent în galben; jos «zone lavorate: n/40» (zone lucrate; sau n/90).

## 4. Deschiderea unui concurs și antetul Cabrillo

### Concurs nou

**File › Nuovo contest…** (Fișier › Concurs nou…) deschide lista concursurilor. În caseta **Cerca** (Caută) scrie o parte din nume sau din codul Cabrillo. Este un tabel, cu un rând pe concurs: **Data** (data următoarei ediții), **Contest** (Concurs), **Cabrillo / titolo EDI** (Cabrillo / titlu EDI: numele scris în fișierul logului), **Modi** (Moduri), **Bande** (Benzi), **Ore** (Ore). Un clic pe titlul unei coloane sortează, încă un clic inversează; implicit ordinea este după dată, de azi înainte, iar alegerea rămâne. O dată scrisă normal este cea publicată; **≈** înseamnă calculată după regula concursului (de ex. «al doilea weekend complet din martie»), de confirmat; cu cursive apar concursurile la care se știe doar luna («giorno da fissare» (zi de stabilit)) și, la sfârșit, cele la care se cunoaște doar o ediție deja trecută. Dacă oprești mouse-ul pe un rând, apare textul regulamentului. În dreapta se aleg domeniul (**Tutti** (Toate), **HF**, **VHF / UHF / SHF**) și datele (**Tutte le date** (Toate datele), **Solo date accertate** (Doar date confirmate), **Prossimi 30 giorni** (Următoarele 30 de zile)). Concursurile rezervate stațiilor din altă țară, sau în care din țara ta nu se fac puncte, apar **cu gri** cu motivul lângă nume (de ex. «in classifica solo stazioni in Germania» (în clasament doar stații din Germania), «da fuori W/VE non si fanno punti» (din afara W/VE nu se fac puncte)); țara vine din indicativul din **Stazione** (Stație). Rămân selectabile.

La pornire programul redeschide ultimul concurs și ultimul log. Dacă se deschide un concurs fără un log indicat, fișierul este `CODICE_AAAA.yalog`. Dacă acel log nu se găsește (stick USB, disc de rețea sau cloud încă nepregătite), se oprește și întreabă: **Riprova** (Încearcă din nou), **Scegli il log** (Alege logul) sau **Comincia un log nuovo** (Începe un log nou). Dacă începi un log nou, cel dinainte nu se uită: când reapare, programul ți-l propune.

**Concursuri pe etape sau pe seri.** Dacă la pornire etapa logului deschis s-a încheiat și alta a aceluiași concurs este în curs sau începe în cel mult 6 ore, programul deschide singur un log nou cu aceleași date și o spune. Logul dinainte rămâne intact: îl regăsești în **File › Apri log…** (Fișier › Deschide log…). Nu se întâmplă cu un log pe care l-ai deschis tu în ultimele 24 de ore; în multi-operator sau dacă datele nu sunt sigure, există doar un avertisment. Se oprește din **Dati e categoria** (Date și categorie), opțiunea **Contest a tappe** (Concursuri pe etape).

**Datele de bază înainte de a începe.** După ce alegi concursul cu **Avanti** (Înainte) (sau cu dublu clic) se deschide formularul cu datele care vor intra în Cabrillo sau în EDI: indicativ, locator, zone, putere, antenă, adresă, cele pe care acest concurs le pune în schimb (provincie, secțiune, IOTA, număr de membru), benzi și moduri, nume, e-mail, club, operatori, categorie sau secțiune EDI. Găsești deja valorile folosite ultima dată în acel concurs sau, dacă nu, pe cele generale; **Rimetti i dati di Impostazioni › Stazione** (Pune la loc datele din Setări › Stație) revine la acestea din urmă. Când schimbi indicativul (de ex. EA8/IC8XYZ), zonele se recalculează. Numele fișierului care va fi creat se vede sub locator. **Apri il contest** (Deschide concursul) creează logul; cu **Annulla** (Anulează) rămâne deschis cel dinainte. Imediat după aceea se deschide **Controlla i messaggi** (Verifică mesajele; capitolul 6).

**File › Apri log…** (Fișier › Deschide log…) deschide un log `.yalog` existent: concursul, indicativul, locatorul și categoria redevin cele cu care a fost făcut, pentru că sunt scrise în log.

Când deschizi un concurs:

- dacă modul curent nu este printre cele ale concursului, se trece pe primul mod al concursului;
- dacă banda nu face parte din concurs, se trece pe o bandă a concursului;
- câmpurile schimbului și coloanele logului urmează regulamentul;
- datele antetului și categoria revin la cele salvate pentru acel concurs.

### Fișierul logului

Logul `.yalog` este un fișier text în care doar se adaugă: fiecare introducere, modificare, ștergere și QTC este un rând scris imediat pe disc. Se numește `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, de exemplu `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` («/» devine «-»): două loguri ale aceluiași concurs, unul de acasă și unul în portabil, se deosebesc după nume. Dacă corectezi indicativul sau locatorul cu logul deschis, se schimbă și numele fișierului (nu și în multi-operator). Pe primul rând se află datele de bază ale logului. Logurile făcute cu versiunile anterioare își păstrează numele și primesc datele prima dată când le deschizi. Dacă PC-ul se oprește, se pierde cel mult QSO-ul în curs; un rând rămas la jumătate după un crash este sărit la recitire. **File › Apri cartella dei log** (Fișier › Deschide dosarul logurilor) deschide dosarul.

**Același log deschis de două ori.** Dacă logul este deja deschis în altă copie a YA-CONTEST, pe acest PC sau pe altul din rețea, aici se deschide **doar pentru citire**, cu o bandă roșie sus: îl poți privi și exporta, dar nu poți înregistra, corecta sau șterge. Astfel numerele de ordine nu se repetă. Ca să scrii de aici, închide cealaltă copie și apasă **Rileggi il log** (Recitește logul) din bandă. Nici setările schimbate dintr-o copie doar pentru citire nu se salvează. Cu două copii deschise pe loguri diferite, fiecare salvează doar ce ai schimbat acolo.

**Log făcut cu o versiune mai nouă.** De la 1.0, în fiecare log este scris cu ce versiune de YA-CONTEST a fost făcut. Dacă deschizi un log al unei versiuni mai noi, de exemplu pe un al doilea PC neactualizat, programul face mai întâi o copie lângă log, `…_versione-1-2-0.copia-data-ora.yalog`, apoi o spune într-o bandă galbenă sus, cu calea copiei. Poți lucra imediat: datele pe care această versiune nu le cunoaște nu se văd, dar când corectezi un QSO sau un QTC rămân în log. Copia este una singură pentru fiecare log și versiune. Dacă copia nu reușește, banda spune de ce, iar logul se deschide oricum. Avertismentul apare doar când formatul logului s-a schimbat cu adevărat, nu la fiecare versiune; se scoate din **Impostazioni › Rete › Backup** (Setări › Rețea › Copie de rezervă), caseta **Log di una versione più nuova** (Log al unei versiuni mai noi), dar copia se face oricum.

### Datele și categoria acestui concurs

**Impostazioni › Dati e categoria di questo contest…** (Setări › Datele și categoria acestui concurs…) conține antetul pentru Cabrillo, EDI și punctajul online. Sus, **Stazione in questo contest** (Stația în acest concurs): indicativul și locatorul folosite doar în acest concurs (implicit cele generale din **Impostazioni › Stazione** (Setări › Stație); de exemplu un indicativ special sau un locator în portabil). În banda stației, înaintea frecvenței, apar indicativul și locatorul concursului deschis. Sunt aceleași date ca în formularul care se deschide înaintea unui concurs nou și **aparțin logului deschis**: schimbarea lor nu afectează celelalte loguri. Cele identice cu cele generale urmează **Impostazioni › Stazione** dacă le schimbi acolo.

Dacă wații depășesc limita categoriei alese, fereastra o spune: «⚠ 1000 W superano il limite della categoria LOW (100 W): correggi la categoria o i watt, se è un errore.» (1000 W depășesc limita categoriei LOW (100 W): corectează categoria sau wații, dacă este o greșeală). Este doar un avertisment. Dacă schimbi puterea, zona sau provincia când există deja QSO-uri, alt avertisment spune câte au încă schimbul dinainte: logul nu se schimbă singur.

| Casetă | Ce face |
|---|---|
| Nome, Email, Club (Nume, Email, Club) | antetul logului |
| Operatori (multi-op) (Operatori) | indicativele operatorilor |
| Operatore (Operator) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (Asistență) | NON-ASSISTED, ASSISTED (dacă folosești cluster, RBN sau skimmer) |
| Banda (Bandă) | ALL sau o singură bandă (și VHF/UHF/SHF, ex. 20M, 2M, 432) |
| Potenza (Putere) | HIGH, LOW, QRP (limitele sunt în regulament) |
| Modo (Mod) | MIXED, CW, SSB, RTTY, DIGI, FM; în concursurile cu un singur mod este valabil oricum cel al concursului |
| Trasmettitori (Emițătoare) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (Stație) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (Timp) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (doar dacă regulamentul le prevede) |
| Număr de ordine | doar se citește: unic, sau de la 001 pe fiecare bandă, în funcție de concurs și de categorie |
| Verificarea categoriei | **Prima dell'invio controlla i QSO fuori dalla categoria** (Înainte de trimitere verifică QSO-urile din afara categoriei): implicit pornit, valabil pentru toate concursurile. Pornit, punctajul declarat în Cabrillo este cel al categoriei tale; oprit, cel al întregului log (capitolul 14) |
| Memento de trimitere | **All'avvio ricordami i log ancora da mandare** (La pornire amintește-mi logurile încă de trimis): implicit pornit, valabil pentru toate concursurile (capitolul 14) |
| Concursuri pe etape | **All'avvio apri un log nuovo se ne comincia un'altra** (La pornire deschide un log nou dacă începe altă etapă): implicit pornit, valabil pentru toate concursurile pe etape sau pe seri |

Categoria servește și la multi-operator pentru alegerea regulilor de emisie (capitolul 12). Cu overlay-ul **CLASSIC** (CQ WW și CQ WPX) programul calculează singur și punctajul Classic, lângă cel normal (capitolul 5, *Ore de activitate și pauze*); fără cuvântul CLASSIC în categorie nu îl calculează. Cabrillo poartă categoria pe care ai ales-o. În IOTA cuvântul DXPEDITION deja salvat rămâne.

**Logul stației.** **File › Log di stazione** (Fișier › Logul stației) deschide logul de zi cu zi, din afara concursurilor: un singur fișier, `STATION_log.yalog`, care nu se termină niciodată. Nu are punctaj, multiplicatori și nici dubluri. Se introduc indicativul, rapoartele, numele, QTH-ul și note; sub câmpuri scrie «Mai collegato» (Niciodată lucrat) sau de câte ori și când ai mai lucrat acea stație.

**File › Copia questo contest nel log di stazione** (Fișier › Copiază acest concurs în logul stației) adaugă QSO-urile concursului deschis, sărind peste cele care există deja.

## 5. Introducerea QSO-urilor

### Câmpul indicativului și schimbul

Scrie indicativul: totul trece singur în majuscule. De la 3 caractere apar sub câmpuri trei rânduri:

1. țara, continentul, zona CQ, distanța în km și azimutul;
2. **DOPPIO su questa banda** (DUBLURĂ pe această bandă; gri), sau **Nuovo moltiplicatore: …** (Multiplicator nou), sau **Nuovo · n punti** (Nou · n puncte). Indicativul se colorează ca în N1MM: **verde** dacă valorează cel puțin doi multiplicatori diferiți (de ex. zona CQ și țara), **roșu** dacă valorează unul, tăiat dacă este dublură;
3. cu QRZ.com activ, numele, orașul, locatorul, QSL managerul și LoTW (capitolul 13).

Câmpurile schimbului se schimbă în funcție de concurs și, dacă regulamentul prevede, în funcție de indicativ (ex. W/VE sau DX). În rândul de introducere, după indicativ, vine mai întâi ce trimiți: **RST tx** (se poate schimba, de exemplu într-un QSO mixt CW/SSB) și îngroșat **numărul** și celelalte date trimise, când concursul le prevede; apoi ce primești (**RST rx**, număr, locator, multiplicator). Câmpul RST se completează singur cu 599 (59 în fonie) și urmează schimbarea modului: trecând de la CW la SSB, 599 devine 59 și invers (un raport scris de tine, diferit de 59/599, rămâne). Programul propune schimbul deja cunoscut, în această ordine: **logul acestui concurs** (cel mai recent QSO cu stația), **call history**, iar pentru zonele CQ și ITU **cty.dat**. Dacă corectezi zona, rămâne valoarea ta. Pentru cei aflați în mișcare (/M, /MM, /AM, /R) poziția nu se propune din nou din log. În IARU HF stațiile asociațiilor trimit sigla (DARC, R1…): câmpul o acceptă în locul zonei ITU, iar pentru DA0HQ și altele asemenea nu se propune nicio zonă. O valoare propusă de program (log, call history, zonă, IOTA, locator) este **gri și cursivă** până când o confirmi cu Spațiu, Tab sau Enter în câmp ori o scrii din nou: așa deosebești ce ai auzit de ce se așteaptă programul. Înregistrarea nu se oprește; dacă schimbi indicativul, o valoare neconfirmată se actualizează sau dispare.

**Deplasarea între câmpuri.** Spațiu sau Tab: câmpul următor, trecând prin toate: indicativ, RST tx, RST rx, număr, locator. Shift+Tab: câmpul anterior. La cele două rapoarte este deja selectată a doua cifră: cu `2`, 59 devine 52. Dacă preferi să mergi direct la număr, în **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Setări › Stație, keyer și audio… › Tasta Enter) activează **Con Spazio: Salta i rapporti già scritti** (Cu Spațiu: Sare peste rapoartele deja scrise); Tab trece întotdeauna prin toate câmpurile.

**Schimbarea raportului.** Din orice câmp **Alt+V** merge la raportul primit și **Alt+Shift+V** la cel trimis, cu a doua cifră deja selectată; Enter, Spațiu sau Tab te duc înapoi unde erai. La sfârșitul raportului poți scrie **s** (scatter), **a** (auroră) sau **m** (multipath): `59s`.

**Schimbarea stației.** Dacă alegi altă stație (un spot, un indicativ din textul recepționat, din check partial), rândul se golește și începe de la capăt; dacă doar corectezi indicativul, schimbul deja scris rămâne. Un QSO complet și încă neînregistrat nu se pierde cu un clic: prima dată apare «⚠ QSO con … completo ma non registrato» (QSO cu … complet, dar neînregistrat) și doar dacă repeți aceeași comandă în cel mult 5 secunde se trece mai departe.

**Numere prescurtate.** Cu **Numeri abbreviati** (Numere prescurtate) pornit (implicit, capitolul 15), în numărul de ordine poți scrie N = 9, T sau O = 0, A = 1: «1TN» devine 109 în timp ce scrii. Logul înregistrează cifrele.

### Scriere liberă: tot QSO-ul pe un rând

Dacă preferi să scrii totul pe un rând, ca în TACLog, activează **Scrittura libera** (Scriere liberă) în **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Setări › Stație, keyer și audio… › Tasta Enter; implicit este oprită). În câmpul indicativului scrii bucățile în orice ordine, separate printr-un spațiu: `IK1ABC JN45OM 59R 014`. Dedesubt se citește unde merge fiecare: cu portocaliu cele îndoielnice, cu roșu cele neînțelese.

- **Spațiu** separă bucățile; **Tab** le pune în câmpuri și trece acolo; **Enter** pune fiecare bucată în câmpul ei, iar QSO-ul continuă ca de obicei.
- O bucată neînțeleasă rămâne pe rând și QSO-ul nu se înregistrează, nici măcar cu Ctrl+Enter. Ca s-o corectezi, scrie bucata din nou.
- Dacă o bucată este îndoielnică, pentru înregistrare e nevoie de un al doilea Enter.

| Scrii | Înseamnă |
|---|---|
| `59R` | raport primit 59 |
| `59SR`, `59AR`, `59MR` | raport primit, prin scatter, auroră sau multipath |
| `59SS`, `59AS`, `59MS` | raport trimis, prin scatter, auroră sau multipath |
| `59S` | raport primit, prin scatter; sub 5 GHz este îndoielnic, pentru că poate însemna «trimis» |
| `45` | numărul; dacă este raportul, scrie `45R` |

### Enter: ESM sau stil CT/QARTest

Se alege în **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Setări › Stație, keyer și audio… › Tasta Enter). Implicit este ESM.

Pentru a-l porni și opri în timp ce operezi există butonul **ESM** lângă RUN: verde = pornit. Cu ESM pornit, butoanele F care vor pleca la următorul Enter au un chenar. Funcționează în CW, RTTY și fonie.

**Din RUN în S&P, singur** (doar HF; se oprește cu **Run/S&P automatico** (Run/S&P automat), capitolul 15). F1 trece în RUN și reține frecvența CQ-ului, câte una pe bandă. Dacă rotești VFO-ul cu mai mult de 300 Hz în CW și RTTY sau de 1 kHz în fonie, se trece în S&P; splitul nu contează. **Ctrl+Q** sau un clic pe semnul **CQ** din band map revine la frecvența și la modul CQ-ului, în RUN. Dacă schimbi tu, cu butonul sau cu Alt+U, hotărăști tu până când apeși din nou F1. Dacă frecvența se schimbă, CQ-ul automat se oprește.

**ESM (ca în N1MM)**, în RUN:

| Situație | Enter face |
|---|---|
| câmpul indicativului gol | F1 (CQ) |
| indicativ dublură | ca ceilalți: adesea cine cheamă din nou nu te are în logul lui. Cu **Lavora i doppi in RUN** (Lucrează dublurile în RUN) oprit (capitolul 15): tasta cu «QSO B4» (implicit F7) |
| schimb incomplet | F5 + F2 (indicativul lui și schimbul) și focus pe câmpul următor |
| ai răspuns deja acelui indicativ și cursorul este pe schimb, încă gol | F8 (AGN): cere repetarea |
| ca mai sus, dar într-un concurs cu locator lipsește doar locatorul sau doar numărul | «LOC?» sau tasta care are «NR?» în text ori în etichetă (implicit F9): cere doar ce lipsește |
| schimb complet | F3 (TU) și înregistrează QSO-ul |
| schimb complet, dar ai corectat indicativul după răspuns | F5 + F3 (indicativul corect și TU) și înregistrează QSO-ul |
| ai scris altă stație peste cea dinainte | F5 + F2 către stația nouă; schimbul primei se șterge |

În S&P:

| Situație | Enter face |
|---|---|
| câmpul indicativului gol | nimic |
| cursorul pe indicativ | F4 (indicativul meu), de fiecare dată când apeși; cursorul rămâne acolo |
| cursorul în schimb, încă incomplet | F4 (indicativul meu) |
| cursorul în schimb, complet (chiar și doar propus) | F2 (schimbul) și înregistrează |
| Ctrl+Enter cu schimbul complet | F2 (schimbul) și înregistrează, din orice câmp |

Când stația îți răspunde, treci în schimb cu Spațiu sau Tab. Deci după un răspuns se merge mai departe doar dacă hotărăști tu, iar un schimb propus de program nu înregistrează nimic singur.

**VFO rotit în S&P** (doar HF). Dacă te muți de la o stație scrisă, dar încă nechemată, indicativul se scoate din câmp, ca să nu înregistrezi o stație pe frecvența alteia. Rămâne în band map, unde era, cu un semn șters «non chiamata» (nechemată). Dacă ai scris deja schimbul, nu se atinge nimic. Se oprește cu **Cambio di stazione in S&P** (Schimbarea stației în S&P; capitolul 15).

**Când intră QSO-ul în log.** QSO-ul se înregistrează când mesajul care îl încheie pleacă cu adevărat. Dacă nu pleacă (stație sau port neconectat, PTT nepregătit, emisie nepermisă, Esc înainte să înceapă), câmpurile rămân pline și se citește «⚠ … non registrato, il messaggio non è partito» (… neînregistrat, mesajul nu a plecat): apasă din nou Enter, sau **Ctrl+Enter** pentru a înregistra oricum. Cu Esc când mesajul este deja în aer, QSO-ul este în log și programul o spune. Dacă nu este nimic de transmis, se înregistrează imediat.

În fonie F5 + F2 sunt două mesaje vocale unul după altul, cu PTT-ul închis.

**LOC? și NR?** În fonie, dacă mesajul nu are un fișier WAV sau nicio tastă nu se numește «NR?», nu se transmite nimic și un avertisment îți spune să-l ceri cu vocea: «Manca il numero: chiedilo a voce» (Lipsește numărul: cere-l cu voce). Ca să-l ceară programul, alege un fișier WAV și scrie `NR?` în eticheta lui. În CW și RTTY pleacă AGN dacă mesajul «LOC?» este gol sau dacă nicio tastă nu are «NR?». Ca să ai mereu AGN, oprește **Manca un pezzo** (Lipsește o bucată; capitolul 15).

**Stil CT/QARTest**: Enter înregistrează QSO-ul când schimbul este complet; Ins = indicativul lui și schimbul; + (și cel de pe tastatura numerică) = F3 (TU) și înregistrează. Dacă lipsește un câmp: «⚠ manca …: QSO non registrato» (lipsește …: QSO neînregistrat).

Tasta **Ins** trimite «indicativul lui + schimbul» și în modul ESM.

**«NR?» după înregistrare.** Cu câmpul indicativului gol, F2, Ins și celelalte mesaje cu număr de ordine repetă schimbul ultimului QSO înregistrat, cu numărul lui (F1 și F3 nu). În fonie bara de jos îți arată numărul de repetat cu vocea: «Ripeto 123 a …» (Repet 123 către …).

### Indicative în așteptare (Alt+A)

Ești în RUN și te cheamă două stații: scrie primul indicativ și apasă **Alt+A** (sau **Modifica › Metti in attesa il nominativo scritto** (Editare › Pune în așteptare indicativul scris)). Indicativul trece pe rândul «In attesa» (În așteptare), câmpul se eliberează și o lucrezi pe cealaltă. După înregistrarea QSO-ului, primul din așteptare trece **singur în câmp**: nu se transmite nimic, răspunzi tu cu Enter. Valabil în CW, SSB și RTTY; în CW și RTTY se poate face și **Ctrl + clic** pe indicativul din textul recepționat.

- **Clic** pe un indicativ în așteptare: în câmp imediat; **clic dreapta**: se scoate. Culorile sunt cele din band map.
- Stațiile deja lucrate intră cu un avertisment; cu **Lavora i doppi in RUN** (Lucrează dublurile în RUN) oprit (capitolul 15) nu intră.
- Dacă ai scris deja schimbul acelei stații, indicativul rămâne în câmp.
- Rândul se golește dacă schimbi modul, dacă te muți cu peste 1 kHz sau dacă treci în S&P.

**Un singur mesaj.** În RTTY, cu cineva în așteptare, Enter-ul care încheie QSO-ul trimite în locul lui F3 un mesaj unic care îl cheamă și pe următorul: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. În CW se întâmplă doar dacă activezi **Nominativi in attesa in CW** (Indicative în așteptare în CW; capitolul 15): `DL1ABC TU NOW OK2XYZ 5NN 124`. În fonie niciodată.

**QSO-uri neterminate în VHF.** De la 50 MHz în sus, dacă i-ai răspuns deja unei stații sau ai copiat ceva și semnalul dispare, **Alt+A** o pune printre QSO-urile **Da finire** (De terminat), sub câmpuri. În S&P ajunge mereu acolo. Numărul redevine liber: dacă stația cheamă din nou, va primi unul nou.

- **Clic** pe un indicativ: frecvența, modul și ce copiaseși revin la locul lor, chiar și bucățile pe care programul nu le înțelesese.
- **Clic dreapta**: **Gira l'antenna a …°** (Rotește antena la …°), în direcția de atunci, sau **Togli dall'elenco** (Elimină din listă). Antena se rotește doar de aici.
- Se văd șase; celelalte sunt în **altri … ▾** (încă … ▾).
- Lista rămâne și dacă închizi programul. Stația iese din ea când înregistrezi QSO-ul pe acea bandă, chiar și cu indicativul corectat; dacă anulezi acea înregistrare, revine în listă, cât timp logul rămâne deschis. În grup, în IAC, fiecare le vede pe ale lui.

### Verificări înainte de înregistrare

Înainte de înregistrare programul verifică câmpurile:

| Câmp | Verificare |
|---|---|
| Locator | 6 caractere (sau 8; 4 unde regulamentul permite), valid |
| Pătrat de 4 caractere | dacă regulamentul cere pătratul, valid (ex. JN61); dacă cere 6 caractere, QSO-ul se înregistrează doar cu Ctrl+Enter și valorează 0 puncte până când îl completezi. Pe 50 MHz, pentru cei din afara Regiunii 1, ajung 4 |
| Număr de ordine | doar cifre, cel mult 5 |
| Zona CQ | 1–40 |
| Zona ITU | 1–90 (în IARU HF și sigla unei asociații) |
| Câmp cu listă | valoarea este în lista admisă (provincii, state, secții…) |

În concursurile UBA (UBA DX, PSK63, Spring, ON Contest) o **secțiune UBA care nu este în listă** nu blochează: QSO-ul se înregistrează așa cum e scris și sub câmpuri apare «⚠ sezione … non in elenco — accettata come scritta» (secțiune … în afara listei — acceptată așa cum e scrisă); QSO-ul ajunge și printre QSO-urile de revăzut (File › Verifica del regolamento). «XXX» (nemembri) este în listă: niciun avertisment, dar în UBA DX nu contează ca multiplicator. Indicativele speciale belgiene (OR, OS, OQ, OP0…) contează ca prefix separat, calculat ca în WPX (OR50UBA → OR50, OS0S → OS0).

Același lucru este valabil pentru state, provincii și secții în concursurile ARRL (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day și în QSO party: o siglă din afara listei se înregistrează așa cum e scrisă, cu avertismentul, dar **nu dă multiplicatorul** până când nu o corectezi. Siglele care indică același loc contează ca una singură: PQ și QC, PEI și PE, NWT și NT și, aproape peste tot, NL și NF.

Dacă un câmp nu este corect, QSO-ul nu se înregistrează: mesajul spune ce nu este în regulă, iar focusul trece pe câmp. **Ctrl+Enter** înregistrează oricum.

Dacă **schimbul este incomplet**, cu Ctrl+Enter se deschide fereastra «QSO incompleto» (QSO incomplet): spune ce lipsește și că astfel QSO-ul valorează 0 puncte. **Salvalo lo stesso (S)** (Salvează-l oricum) îl pune în log cu «(da completare)» (de completat), **Non salvarlo (N)** (Nu-l salva) renunță la el, Esc revine în câmpuri. În **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Setări › Stație, keyer și audio… › QSO incomplet) poți alege **Salva e consuma il numero** (Salvează și consumă numărul): se salvează imediat, fără întrebări. În niciunul din cele două cazuri nu se transmite. Un QSO de completat nu îl face dublură pe cel bun făcut după aceea; când îl completezi își recapătă punctele.

**Indicativ îndoielnic.** Dacă indicativul nu este în bazele de date și există unul asemănător, imediat ce te oprești din scris (sau ieși din câmp) apare sub câmpuri «… non è nel database; forse …» (… nu este în baza de date; poate …). Este doar un avertisment: nu oprește Enter.

**Țară necunoscută și stații portabile.** Sub câmpuri poate apărea și «paese sconosciuto: controlla il nominativo» (țară necunoscută: verifică indicativul), când cty.dat nu îl recunoaște, și «già collegato come IK1ABC alle 12:34» (deja lucrat ca IK1ABC la 12:34), când stația este deja în log cu sau fără /P, /QRP, /M ori /A. Se opresc din **Tasto Invio** (Tasta Enter; capitolul 15).

Apoi există **avertismentele ușoare**, care cer un al doilea Enter:

- locator diferit de cel cunoscut pentru acel indicativ (în afara concursurilor VHF; pentru VHF vezi mai jos);
- număr de ordine mult mai mare decât cele primite în ultimele două ore (sunt necesare cel puțin 10 QSO-uri);
- frecvență în afara oricărei benzi («… kHz è fuori da ogni banda: nel log andrebbe nei …» (… kHz este în afara oricărei benzi: în log ar ajunge pe …)).
- raport imposibil (ex. 95);
- indicativ rămas pe jumătate (ex. «IK8?»);

- IOTA: referință care nu există în listă, a altei țări DXCC decât indicativul, sau diferită de cea care rezultă pentru acel indicativ (din log, din call history, dintr-un spot din cluster sau din țară).

La primul Enter apare avertismentul (în galben, cu «Invio di nuovo per registrare», Enter din nou pentru înregistrare); la al doilea Enter QSO-ul se înregistrează.

**Concursuri VHF: locator de confirmat.** În concursurile cu schimb de locator (de la 50 MHz în sus), dacă locatorul primit nu se potrivește cu cel din QSO-ul anterior cu aceeași stație din acest log, din call history sau din bazele de date (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), înainte de înregistrare apare o mică întrebare, de exemplu «JN61FW atteso (call history): registro JN61FX?» (JN61FW așteptat (call history): înregistrez JN61FX?). **Enter** = Da, QSO-ul se înregistrează cu locatorul scris; **Esc** = Nu, se revine în câmpul locatorului pentru corectare. Dacă stația este cunoscută în mai multe pătrate și locatorul scris este unul dintre ele, nu întreabă nimic. Distanțele neobișnuite nu se semnalează în timpul traficului, doar la verificarea regulamentului.

**Locator și țară.** Dacă în acel pătrat nu se cunosc stații din acea țară, sub câmpuri apare de exemplu «JN41: qui non si conoscono stazioni DL» (JN41: aici nu se cunosc stații DL). Nu oprește Enter; în concursurile via Lună nu există.

**Locator neauzit.** Dacă înregistrezi cu locatorul încă gri, deci propus de program, QSO-ul rămâne marcat «(loc. non confermato)» (loc. neconfirmat). Ca să-l confirmi, treci prin câmp cu Spațiu, Tab sau Enter înainte de înregistrare; după aceea folosește **Locatore confermato** (Locator confirmat; Ctrl+clic dreapta pe QSO) sau scoate marcajul din **Modifica QSO** (Modificare QSO). Marcajul rămâne în logul tău: nu iese în fișierele de trimis.

### IOTA: grupul și multiplicatorul în celălalt mod

În concursurile cu câmpul IOTA (RSGB IOTA):

- când câmpul are o referință, pe primul rând sub câmpuri apare **riferimento · nome del gruppo** (referință · numele grupului) (ex. «EU-017 · Eolie (Aeolian) Islands»); este necesară lista IOTA în dosarul `dati` (capitolul 2);
- după ce ai scris indicativul, câmpul IOTA gol se completează singur cu referința așteptată: întâi cea din logul concursului, apoi call history, apoi ultimul spot din cluster cu referința în comentariu, în fine țara DXCC dacă aceasta corespunde unui singur grup IOTA (ex. G = EU-005). Dacă o corectezi, rămâne a ta;
- în galben avertismentele: referință inexistentă, a altei țări DXCC, diferită de cea așteptată;
- în concursurile în care același multiplicator contează pe bandă **și pe mod** (IOTA: CW și SSB), dacă referința a fost lucrată într-un mod și nu în celălalt apare de exemplu «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 lucrată în CW pe 20 m, lipsește în SSB): e momentul să ceri un QSY în fonie, sau să-ți amintești când stația trece în SSB.

### Comenzi în câmpul indicativului

Scrie și apasă Enter:

| Scrii | Se întâmplă |
|---|---|
| o frecvență în kHz (ex. `14025.3`) | QSY pe acea frecvență |
| o frecvență sub 1000 (ex. `025.3`) | QSY în aceeași bandă: se păstrează MHz-ii curenți |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | schimbarea modului |

### Dubluri, multiplicatori și punctaj

Punctajul se recalculează singur la fiecare QSO, modificare sau ștergere. Dublurile rămân în log cu «(dupe)» și valorează zero.

**Stații /MM în CQ WW (CW, SSB și RTTY).** Stațiile maritime mobile nu au țară: contează doar ca multiplicator de zonă, niciodată ca țară, fără avertismente. Zona este cea pe care o primești (nu se propune cea a indicativului de acasă și nu se compară cu cty.dat); punctele se calculează după continentul acelei zone (I2XYZ/MM în zona 15 valorează 1 punct pentru un italian, nu zero ca aceeași țară). Zonele aflate pe două continente (20, 28, 40) și o /MM fără zonă contează ca alt continent. În WPX /MM nu schimbă prefixul. Numărul de ordine trimis este cel mai mare deja trimis + 1, deci după o ștergere nu se repetă. Unic sau de la 001 pe fiecare bandă hotărăște regulamentul concursului (IARU R1 VHF/UHF/µW și aproape toate concursurile VHF pe km: pe bandă; Field Day di Ferragosto: unic). În unele concursuri depinde de **categorie**: în CQ WPX multi-two și multi-multi, în ARI DX și în Russian DX multi-multi, în OK-OM DX multi-two și în Trans-Tasman multi-multi reîncepe de la 001 pe fiecare bandă, în celelalte categorii este unic. Alegerea se vede în **Impostazioni › Dati e categoria di questo contest** (Setări › Datele și categoria acestui concurs), rândul «Progressivo» (Număr de ordine).

### Corectarea logului

| Acțiune | Cum |
|---|---|
| Modificarea unui QSO | dublu clic pe rând, sau **Modifica › Modifica QSO selezionato (o l'ultimo)** (Editare › Modifică QSO-ul selectat (sau ultimul)) |
| Ștergerea unui QSO | Del pe rând, sau **Modifica › Cancella QSO selezionato** (Editare › Șterge QSO-ul selectat); programul cere confirmare |
| Anularea ultimei modificări | **Ctrl+Shift+Z**, sau **Modifica › Annulla ultima modifica al log** (Editare › Anulează ultima modificare a logului) |
| Ștergerea rândului de introducere | **Alt+W** |
| A da unui indicativ țara corectă | Ctrl+clic dreapta pe QSO în log, **… è di…** (… este din…) |

**Înainte de ștergere** o fereastră spune care QSO este și ce pierzi (multiplicatori și puncte): **Cancella (C)** (Șterge), **Non contare, X-QSO (N)** (Nu număra, X-QSO), **Annulla (A)** (Anulează). Enter și Esc anulează. Întrebarea se oprește din **Modifica › Chiedi prima di cancellare** (Editare › Întreabă înainte de ștergere).

Fereastra **Modifica QSO** (Modificare QSO):

| Casetă | Ce face |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (Ora UTC) | ora QSO-ului |
| Frequenza (Frecvență) | în kHz (14025.0) sau în MHz (14.025); banda se recalculează din frecvență |
| Modo (Mod) | modul QSO-ului; trecând de la CW la SSB rapoartele implicite 599 devin 59 și invers, și în schimbul trimis |
| Nominativo (Indicativ) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Primit: RST, Primit: Locator, …) | o casetă pentru fiecare element al schimbului concursului (ca în câmpurile separate ale ADIF: RST_RCVD, SRX, GRIDSQUARE…); dacă QSO-ul are valori în plus apare **Ricevuto: altro** (Primit: altele) |
| RST inviato (RST trimis) | dacă îl schimbi și nu atingi schimbul trimis, se actualizează și schimbul (RST_SENT în ADIF) |
| Progressivo inviato (Număr de ordine trimis) | dacă schimbi numărul și nu atingi schimbul trimis, se actualizează și schimbul |
| Scambio inviato (Schimb trimis) | așa cum apare în Cabrillo (ex. 599 015) |
| Trasmettitore (Emițător) | doar în categoriile cu două semnale: cine a făcut QSO-ul, TX1 sau TX2 (run sau mult); este ultima coloană din Cabrillo |
| Registrato col CAT perso (Înregistrat cu CAT-ul pierdut) | doar la acele QSO-uri: scoate marcajul după ce ai verificat banda și frecvența |
| Locatore non confermato (Locator neconfirmat) | doar la acele QSO-uri: scoate marcajul dacă l-ai auzit cu adevărat; dacă schimbi locatorul, dispare singur |

Se modifică o copie: QSO-ul din log se schimbă doar cu OK. Dacă ora, frecvența sau numărul de ordine nu sunt valide, fereastra rămâne deschisă și spune ce nu este în regulă; o dată imposibilă (zona 82, o provincie care nu există) se poate păstra cu **Salva lo stesso** (Salvează oricum). Anularea este valabilă pentru introducerile, modificările și ștergerile făcute de când logul este deschis; o serie de QTC salvată împreună se scoate dintr-o singură dată, la fel și un import. În multi-operator anulează doar ce ai făcut pe acest PC și ajunge și la celelalte posturi. **Non contare (X-QSO)** (Nu număra): caseta din fereastra de modificare (clic dreapta pe rând) sau opțiunea din meniul Modifica păstrează QSO-ul în log cu 0 puncte și fără multiplicatori; rândul arată «(non conta)», iar în Cabrillo iese ca `X-QSO:`, astfel corespondentul nu apare ca «nu este în log». Stația poate fi lucrată din nou. Nici rândurile `X-QSO:` ale unui Cabrillo importat nu se numără. În fișierele EDI iese ca rând `ERROR`: 0 puncte, rămân ora și numărul pe care l-ai trimis.

**Acest indicativ este din…** Dacă cty.dat îi dă unei stații țara greșită (o expediție, un indicativ special), clic dreapta pe spot și **… è di…** (… este din…), sau Ctrl+clic dreapta pe QSO în log: caută țara și, dacă e nevoie, scrie zona CQ și ITU. Este valabil și cu /P, /M și /QRP, pentru toate concursurile; punctele și multiplicatorii se recalculează imediat. Cu **Togli l'eccezione** (Elimină excepția) revine ca în cty.dat.

### Ore de activitate și pauze (Ctrl+O)

Multe regulamente limitează orele de activitate ale operatorului unic: CQ WPX 36 de ore din 48, WAE 36 din 48, ARRL 10 m 36 din 48, Sweepstakes 24 din 30 (toate stațiile), ARRL RTTY Roundup 24 din 30 cu cel mult două pauze, NAQP 10 din 12, IOTA 12 din 24 la categoria 12 ore, CQ WW și WPX «Classic» 24 din 48, VHF «6 ore» în cel mult două perioade. CQ WW, ARRL DX și IARU HF nu au limite. **Visualizza › Ore di attività e pause** (Vizualizare › Ore de activitate și pauze) (Ctrl+O) arată, pentru categoria aleasă în *Dati e categoria di questo contest* (Datele și categoria acestui concurs):

- regulile: ore maxime, pauză minimă, număr maxim de pauze sau de perioade, regula celor 10 minute și schimbările de bandă pe oră la multi, cu sursa din regulament (limitele încă neconfirmate sunt marcate ca provizorii);
- mare, orele folosite, cele rămase (verde, portocaliu sub 30 de minute, roșu când s-au terminat), pauza în curs și câtă pauză mai trebuie să faci ca să ajungi la final;
- linia timpului concursului: activitate cu albastru, pauze valide cu verde, goluri prea scurte (care contează ca activitate) cu portocaliu, pauze declarate deasupra barei, «acum» cu roșu;
- lista intervalelor fără QSO, cu cele care contează ca pauză și cele care nu;
- sfaturile: la ce oră se termină orele dacă operezi fără oprire, câte pauze mai rămân, orele din zi cu cele mai puține QSO-uri până acum (cele mai bune pentru oprire).

**Cum se numără.** Ca la log checkere, fiecare minut cu cel puțin un QSO (sau un QTC la WAE) este activitate; o serie de minute fără QSO este pauză validă doar dacă atinge durata minimă, altfel contează ca activitate. Între două QSO-uri lasă deci un minut în plus față de minim: pentru o pauză de 60 de minute, după un QSO la 12:00 următorul la 13:01 sau mai târziu (12:00 → 13:00 lasă doar 59 de minute libere). Timpul dinaintea primului QSO și de după ultimul este pauză; la Stew Perry și acele minute contează ca activitate dacă golul e mai scurt de 30 de minute. La ARRL RTTY Roundup contează doar cele mai lungi două pauze. Dacă depășești limita, programul spune de la ce oră și câte QSO-uri riscă să nu conteze (multe regulamente numără doar primele ore). Este doar un avertisment, cu excepția categoriilor VHF de 6 ore (mai jos): poți continua să înregistrezi, iar QSO-urile în plus rămân în log și în punctaj (și în Sweepstakes, 24 de ore din 30): decide log checker-ul.

**Categorii VHF de 6 ore** (Trofeo ARI 59 și 60, Marconi 59, IARU 6H și altele asemenea). Numărătoarea începe de la primul QSO și nu se alege: contează prima pauză suficient de lungă, măsurată de la un QSO la altul. Aici QSO-urile făcute după cele 6 ore rămân în log, dar valorează 0 puncte. În Marconi cele 6 ore sunt consecutive, cu tot cu pauze. Unde orele se numără bandă cu bandă (Trofeo ARI, Marconi, IARU 6H), și fereastra, și avertismentele numără fiecare bandă separat: fereastra arată banda folosită sau pe cea a ultimului QSO și scrie care este. La verificarea regulamentului banda este în fața rândului, de ex. «2 m: …».

**Punctaj Classic.** Dacă în categorie există overlay-ul CLASSIC (CQ WW, CQ WPX), sub punctaj apare «Classic (prime 24 h di attività)» (Classic, primele 24 h de activitate) cu punctajul doar al primelor 24 de ore de activitate, numărate ca mai sus cu pauze de cel puțin 60 de minute: regulamentul spune că, dacă logul are mai multe, contează doar primele 24. Dacă le-ai depășit, rândul spune de la ce oră QSO-urile nu contează pentru Classic; punctajul normal rămâne cel al întregului log. Același rând este în rezumat și în verificarea regulamentului.

**FT4 Field Day, categoriile de 12 ore.** La «Timp» alege 12-HOURS: programul numără singur cele 12 ore de ceas UTC cu cele mai multe puncte, chiar dacă nu sunt consecutive; lângă scor citești de exemplu «(12/20 h)».

**Pauze declarate.** «Inizio pausa» (Începutul pauzei) și «Fine pausa» (Sfârșitul pauzei) marchează pauza pe care o faci; «Aggiungi pausa…» (Adaugă pauză…) scrie una de mână (`gg/mm hh:mm - gg/mm hh:mm`, sau doar `hh:mm - hh:mm`, cu o notă după punct și virgulă). Programul spune dacă e validă, dacă e prea scurtă sau dacă în ea e un QSO. Contează mereu minutele fără QSO din log: declararea pauzei servește la urmărirea ei. Începutul concursului se deduce din regulament și din primul QSO; cu «Cambia inizio…» (Schimbă începutul…) îl alegi tu. În concursurile pe etape sau pe seri, începutul scris de mână este valabil doar pentru etapa lui, cea din ziua respectivă cu ora cea mai apropiată: celelalte benzi și celelalte seri își păstrează orarul. **QSO-uri de probă.** La ora de început, dacă în log sunt puține QSO-uri (cel mult 30) făcute în cele trei ore dinainte, programul întreabă dacă să le arhiveze și să reînceapă de la 001; o copie completă a logului rămâne în dosarul logurilor, într-un fișier `.prova-….yalog`. Fereastra nu preia focalizarea, deci poți continua să scrii. Dacă regulamentul nu indică ora, întrebarea apare doar după ce o alegi cu «Cambia inizio…».

**Pauză în curs.** În concursurile cu limită de ore, după 10 minute fără QSO lângă ceas apare de exemplu «Pausa 0:42, valida alle 04:01» (Pauză 0:42, valabilă la 04:01); când este valabilă devine «già valida» (deja valabilă). Dacă reiei în ultimele 20 de minute înainte să fie valabilă și ai nevoie de acea pauză, programul te avertizează și comanda nu pleacă: repet-o ca să reiei, Esc ca să rămâi în pauză. Dacă deja chemi, nu întreabă nimic.

**Timpii pe bandă.** Dacă categoria ta are regula celor 10 minute sau un maxim de schimbări pe oră, lângă ceas citești «20 m: libero alle 14:13» (20 m: liber la 14:13) și «cambi 9/10» (schimbări 9/10): valabil și pentru stațiile cu un singur operator (de exemplu în EUHFC, unde contează și schimbarea modului). Cu portocaliu ești la limită, cu roșu un QSO acum încalcă regula; dacă te muți prea devreme, un avertisment spune de ce. Cu un singur PC emisia nu se blochează; cu mai multe posturi în rețea da, cu excepția microfonului (capitolul 12, **TX VIETATO** (TX INTERZIS)).

Cele două numărători și avertismentele lor se opresc din fereastra orelor de activitate (Ctrl+O).

**CQ Bande Basse Italia, 160 m.** Regulamentul permite cel mult 10 minute de la primul QSO în 160, apoi 10 de pauză; un QSO în altă bandă încheie sesiunea. Lângă ceas este numărătoarea inversă („160 m: până la 18:42” sau „160 m: pauză până la 18:53”), cu un avertisment cu 2 minute înainte de final. Un QSO în timpul pauzei se poate înregistra, dar programul avertizează; o spune și dacă treci pe 160 m înainte ca pauza să se fi terminat. Numărul MDXC primit se scrie în al treilea câmp: valorează 10 puncte (20 pentru IQ și IY).

Când mai rămân 30 și 10 minute de activitate, și când se termină, apare un avertisment în bara de jos (se dezactivează în aceeași fereastră).

**PC treaz.** În timpul concursului, cu logul deschis, PC-ul nu intră în repaus și ecranul rămâne aprins; după încheierea concursului sau după închiderea programului totul revine ca înainte. Implicit este pornit și se oprește din această fereastră. Pe Linux e nevoie de `systemd-inhibit`, pe Mac de `caffeinate`, de obicei deja prezente; pe Linux și Mac nu a fost încă încercat.

**Ceas.** La pornire și apoi la fiecare oră programul cere ora unui server NTP (pool.ntp.org, apoi time.google.com) și avertizează dacă ceasul PC-ului greșește cu mai mult de 2 secunde, spunând cu cât: sincronizează ora în sistemul de operare, mai bine înainte de concurs, pentru că orele QSO-urilor vin de la PC. Ora PC-ului nu este schimbată. Verificarea se dezactivează, sau se reface imediat, în fereastra orelor de activitate; dacă nu există rețea sau portul UDP 123 e închis, programul o spune o dată: compară ora manual.

### Verificarea regulamentului și QSO-uri de revăzut

**File › Verifica del regolamento** (Fișier › Verificarea regulamentului) verifică logul înainte de trimitere: categoria, puterea trimisă în schimb peste maximul categoriei (ARRL DX din afara W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)»), QSO-uri neadmise sau în afara segmentului, orele de activitate și pauzele, punctajul Classic dacă e declarat, regula celor 10 minute și schimbările de bandă (numărate pe emițător și, unde regulamentul o spune, și pe mod), numerele de ordine care nu cresc, unde și când se trimite logul. Dedesubt este lista **QSO da rivedere** (QSO-uri de revăzut), câte unul pe rând cu motivul:

- indicativ care nu este în MASTER.SCP (pentru /P, /MM și altele asemenea contează și indicativul de acasă): «unico, non in MASTER.SCP» (unic, nu e în MASTER.SCP) dacă l-ai lucrat o singură dată, altfel de câte ori;
- fără MASTER.SCP încărcat, toate indicativele unice;
- zonă CQ sau ITU diferită de cea așteptată: din call history, sau din cty.dat în țările cu o singură zonă (pentru SUA, Canada, Rusia asiatică, Australia, Brazilia și celelalte țări cu mai multe zone doar din call history). Stațiile /MM din CQ WW nu se compară.
- concursuri VHF (nu cele via Lună): distanță peste maximul plauzibil pentru bandă și mod, «spesso un locatore copiato male» (adesea un locator copiat greșit). Maxime în fonie și CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 și 9 cm 1000, 6 și 3 cm 900, 24 GHz 600, unde milimetrice 400–200; cu FT8/FT4 și meteor scatter (MSK144, JT6M, FSK441) ceva mai mult (2 m: 2500 și 2400 km). Banda de 6 m (Es, F2) nu se verifică.
- ARRL 160 m: secțiune ARRL/RAC care nu se potrivește cu zona indicativului (de ex. W1ABC care transmite STX; KH6 = PAC, KL7 = AK, KP4 = PR sau VI, VE3 = ONE/ONN/ONS/GH). În timpul QSO-ului același avertisment apare sub câmpuri («— accettata come scritta», acceptată așa cum e scrisă) și QSO-ul se înregistrează așa cum e: în SUA se poate lucra în afara propriei zone, portabilul «W1ABC/5» contează pentru zona 5.
- valoare acceptată în afara listei (de ex. «sezione QQQ non in elenco», sau un powiat din SP DX RTTY care nu este în lista oficială);
- QSO înregistrat cu CAT-ul pierdut: «controlla banda e frequenza» (verifică banda și frecvența);
- QSO făcut în multi-operator în timp ce regula interzicea emisia: «controlla i cambi di banda» (verifică schimbările de bandă; capitolul 12);
- mod pe care concursul nu îl prevede: 0 puncte;
- bandă, sau mod pe acea bandă, pe care regulamentul nu le admite;
- QSO-uri de completat, cu ceea ce lipsește, și QSO-uri făcute după sfârșitul concursului;
- locator neconfirmat și locator care nu se potrivește cu țara;
- raport imposibil și indicativ incomplet;
- țară necunoscută și aceeași stație lucrată cu și fără /P, /QRP, /M sau /A;
- zonă, provincie, secție, insulă sau locator diferite de cele pe care aceeași stație le-a transmis în celelalte QSO-uri: «Zona 04, în celelalte QSO-uri 05»;
- indicativ lucrat o singură dată și aproape identic cu unul lucrat de mai multe ori: «asemănător cu K5ZD, lucrat de 3 ori».

**ARRL 10 m, schimb mixt.** W/VE și XE (și KH6 și KL7) transmit statul sau provincia, DX-urile un număr de ordine. Dacă un DX transmite o siglă sau un W/VE/XE transmite un număr, QSO-ul se înregistrează așa cum e scris, cu un avertisment sub câmpuri («… — accettato come scritto», acceptat așa cum e scris) care nu blochează; verificarea regulamentului spune câte sunt. QSO-ul își valorează punctele; un număr în locul statului nu dă multiplicatorul, în timp ce pentru un DX multiplicatorul vine oricum din indicativ.

**QTC-urile din WAE.** Verificarea și controalele Cabrillo spun și dacă un QTC pe care l-ai trimis diferă de QSO-ul așa cum este acum în log («mandato «0648 DL1ABC 12», nel log adesso «0648 DL1ABD 12»» (trimis «0648 DL1ABC 12», în log acum «0648 DL1ABD 12»)) sau dacă acel QSO nu mai există. În fișier rămâne QTC-ul așa cum a fost trimis cu adevărat.

**Dublu clic** pe un rând deschide **Modifica QSO** (Modificare QSO); după OK lista se actualizează. Indicativele corecte rămân cum sunt: lista servește la reverificarea lor, nu șterge nimic.

În WAE urmează lista **QTC da rivedere** (QTC-uri de revăzut), câte un rând pe serie: oră în afara perioadei concursului; indicativ al unui rând primit care nu este în MASTER.SCP (dacă e încărcat); serie incompletă (mai puține rânduri decât cele declarate în «n/m») sau rând fără oră, indicativ sau număr; numerotarea propriilor serii sărită, repetată sau înapoi, și serie de la aceeași stație primită de două ori; mai mult de 10 QTC cu aceeași stație; QSO raportat chiar stației respective; QTC în direcția nepermisă (EU-EU, sau DX-DX în CW/SSB).

## 6. Macro-uri F1–F12

Tastele F1–F12 (sau butoanele din dreapta rândului de introducere) trimit macro-ul modului curent: CW, RTTY (și PSK și celelalte moduri digitale) sau mesajul vocal în SSB, FM și AM. Pe buton apare eticheta macro-ului.

**Clic dreapta pe un buton**: se deschide o mică fereastră cu mesajul acelei taste, în modul și în seria folosite; **Tutte le macro…** (Toate macro-urile…) deschide fereastra completă.

**Mesaje diferite în S&P.** Fiecare tastă poate avea un mesaj propriu pentru S&P, în CW, RTTY și fonie. Este opțional: dacă este gol, în S&P este valabil cel de RUN, iar implicit sunt toate goale. Ca să-l scrii, treci în S&P și fă clic dreapta pe buton: **Messaggio di RUN…** (Mesajul de RUN…) îl deschide pe cel de RUN, **Togli la versione S&P** (Elimină versiunea S&P) revine la mesajul comun. Butoanele cu un mesaj S&P sunt *cursive*. Dacă F1 în S&P are un mesaj fără «CQ» (de exemplu `QRL?`), nu trece în RUN. Mesajele QTC-urilor sunt o singură serie.

### Macro-uri implicite

| Tastă | CW | RTTY | SSB (etichetă) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Schimb) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (Indicativul meu) |
| F5 | `!` | `!` | Suo call (Indicativul lui) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** este un mesaj fără tastă: îl trimite ESM când lipsește doar locatorul. În CW și RTTY se scrie în **Controlla i messaggi** (Verifică mesajele; mai jos) sau în fereastra mesajelor, rândul **ESM: manca il locatore** (ESM: lipsește locatorul); în fonie este un fișier WAV, care se alege acolo.

### Verifică mesajele

De fiecare dată când începi un concurs nou, după datele de bază, se deschide **Controlla i messaggi** (Verifică mesajele). Există o filă pentru fiecare mod al concursului: în stânga cum este scris fiecare mesaj, în dreapta cum va ieși în eter, cu un indicativ de exemplu. Aici nu se transmite nimic.

- Problemele sunt marcate cu ⚠: CQ gol sau fără indicativul tău, schimb gol sau lipsă, comandă între acolade nerecunoscută, fișier WAV care nu mai există.
- În CW și RTTY corectezi textul acolo; în fonie **▶** redă fișierul, fără PTT.
- În concursurile cu locator ultimul rând, **ESM**, este mesajul «LOC?».
- **Vanno bene, comincia** (Sunt bune, începe; și Enter) salvează; **Tutte le macro…** (Toate macro-urile…) deschide fereastra completă; **Chiudi senza cambiare** (Închide fără modificări) lasă totul cum era.

### Variabile

| Variabilă | Devine |
|---|---|
| `*` sau `{MYCALL}` | indicativul tău |
| `!` sau `{CALL}` | indicativul din câmp |
| `#` sau `{NR}` | numărul de ordine de trimis (3 cifre) |
| `{EXCH}` | schimbul de trimis conform concursului; raportul este cel din caseta **RST tx** |
| `{LOC}` | locatorul tău |
| `{WIPE}` | nu emite: șterge rândul de introducere |
| `{SPOT}` | nu emite: trimite la cluster spotul indicativului din câmp pe frecvența curentă |
| `{LOG}` | înregistrează QSO-ul după mesaj, în CW, RTTY și fonie. Cu schimbul incomplet nu emite și te avertizează; cu câmpul indicativului gol trimite doar mesajul |
| `<` și `>` (doar CW) | viteză +2 sau −2 WPM din acel punct; la sfârșitul mesajului revine cea aleasă cu PgUp / PgDn, chiar dacă ai schimbat-o între timp |
| `{CR}` (doar RTTY) | rând nou în acel punct |

În CW 599 devine întotdeauna 5NN; în numărul de ordine zerourile și nouarii se prescurtează conform **Numeri tagliati in CW** (Numere prescurtate în CW; capitolul 15). Zonele și celelalte câmpuri rămân mereu în cifre: în CQ WW se transmite «5NN 15», chiar și când numărul de ordine al QSO-ului este același cu numărul zonei. În ARRL DX din afara W/VE puterea se transmite exact cum o scrii în *Potenza (W)* (Putere (W)) din datele stației («5NN 100», «5NN 1000»): fără 1K sau KW automate și fără numere tăiate; dacă preferi «KW» sau «1TT» scrie-le în macro-uri.

Macro-urile implicite nu au `{LOG}`: pentru a-l folosi, scrie-l la sfârșitul mesajului de salut, de exemplu F3 = `TU * {LOG}`. Cu ESM pornit, QSO-ul se înregistrează oricum o singură dată.

### Rând nou automat în RTTY

În secțiunea RTTY a ferestrei macro-urilor există **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Rând nou automat — rând nou înainte și după fiecare macro RTTY, recomandat), pornit implicit. Fiecare macro începe pe un rând nou și se termină cu un rând nou, ca în MMTTY și în programele de concurs: cel care recepționează vede fiecare transmisie pe un rând propriu. Oprit, se emite doar textul urmat de un spațiu.

### Importul macro-urilor din N1MM

**File › Importa › Macro N1MM (.mc)…** (Fișier › Importă › Macro-uri N1MM) citește unul sau mai multe fișiere `.mc`. Se folosesc tastele F1–F12 din cele două secțiuni, RUN și S&P; tastele S&P identice cu cele de RUN nu se copiază. Grupul se deduce astfel: fișier cu WAV sau cu «SSB» în nume → mesaje vocale; «Digi» sau «RTTY» în nume, sau `{TX}` în text → RTTY; altfel CW. Variabilele N1MM se convertesc (`{SENTRST}` → 599, `#` → `{NR}`); cele pe care YA-CONTEST nu le cunoaște se elimină.

## 7. CW

### Emisie

Keyerul se alege în **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Setări › Stație, keyer și audio › Manipulare CW):

| Opțiune | Cum emite |
|---|---|
| none | niciun keyer |
| winkeyer | WinKeyer pe portul ales; viteza, ponderea și timpii PTT (ai benzii folosite) vin din YA-CONTEST |
| dtr / rts | linia DTR sau RTS a unui port serial (și același cu cel al CAT, cu puntea internă) |
| audio | ton CW spre intrarea audio a stației, care rămâne în USB/AM/FM; mesajele apăsate unul după altul intră în coadă |
| cat | CW-ul este generat de stație prin CAT, dacă Hamlib permite |

Cu DTR/RTS, dacă PTT-ul folosește aceeași linie ca keyerul, nu se folosește un PTT separat.

**Viteza.** PgUp / PgDn: ±2 WPM, imediat și pe keyer (de la 10 la 60 WPM). Viteza rămâne salvată. În macro-uri `<` și `>` o schimbă pe o porțiune; dacă apeși PgUp sau PgDn în timpul acelei porțiuni, diferența rămâne.

**CW prin CAT.** Viteza din YA-CONTEST ajunge și la keyerul stației, dacă acceptă comanda; altfel rămâne cea setată pe stație. Stațiile **Yaesu** (ex. FTDX10, FT-891) transmit doar cuvinte întregi: ce scrii pe tastatura CW pleacă la spațiu sau după o scurtă pauză, iar fiecare cuvânt așteaptă sfârșitul celui dinainte. Icom, Kenwood și Elecraft acceptă și câte o literă. **Tastatură CW prin CAT** (Setări › Stație, keyer și audio) alege: automat, literă cu literă, pe cuvinte întregi. Dacă ceva nu merge, pornește **Jurnal detaliat**: fișierul `dettaglio.log` din dosarul de diagnostic spune ce a plecat, când și cu ce eroare.

**Ponderea.** **Peso del CW** (Ponderea CW): 50 = normal (linia = 3 puncte), mai mare = semne mai grele, de la 25 la 75. Este valabilă pentru DTR/RTS, WinKeyer și audio.

**Esc** oprește imediat emisia, oriunde ar fi focusul.

Textul emis apare cu roșu în panoul **Testo ricevuto** (Text recepționat), pe un rând nou, **caracter cu caracter pe măsură ce iese** (cu WinKeyer și cu keyerul pe DTR/RTS; cu CW prin CAT tot la pornire), când panoul este vizibil (CW cu decodorul pornit). Dacă întrerupi cu **Esc** vezi până unde s-a ajuns.

### Tastatura CW (Ctrl+K sau Alt+K)

Doar în CW. **Ctrl+K** sau **Alt+K** deschide fereastra mică **Tastiera CW** (Tastatură CW):

- la deschidere se închide PTT-ul (după verificarea multi-operator și a amplificatorului);
- fiecare caracter pe care îl scrii pleacă imediat (la CW prin CAT cu Yaesu, fiecare cuvânt); ștergerea nu retrage ce a fost deja emis;
- **Enter**, sau din nou **Ctrl+K** / **Alt+K**, închide fereastra după ultimul caracter din coadă și deschide PTT-ul;
- **Esc** oprește imediat emisia și închide, chiar și în timp ce se așteaptă ultimul cuvânt;
- textul trimis apare cu roșu în Testo ricevuto, pe măsură ce iese.

În RTTY **Ctrl+K** / **Alt+K** duce în schimb cursorul în panoul de text liber (vezi capitolul RTTY).

Este nevoie de un keyer CW configurat; în alt mod programul spune «Tastiera CW: passa prima in CW» (Tastatură CW: treci mai întâi în CW).

### Recepție: decodor și cascadă

Cu **Decodificatore CW** (Decodor CW) pornit (implicit), în modul CW panoul **Testo ricevuto** (Text recepționat) arată textul decodat de la intrarea audio a stației, cu **cascada orizontală** deasupra. Decodorul provine din CWKey de IZ0JNY.

- Decodorul se sincronizează pe semnal în interiorul filtrului CW citit de la stație (dacă stația nu îl comunică, cel scris în **Filtro CW della radio** (Filtrul CW al stației), implicit 500 Hz) în jurul **Pitch CW** (implicit 600 Hz) și îl urmărește.
- **DeepCW** (rețea neuronală de e04, portare de IZ0JNY) copiază mult mai bine semnalele slabe și cu QSB, cu circa 2 secunde de întârziere a textului; viteza și sincronizarea rămân ale decodorului clasic. Nu există în pachetul pentru Windows 7.
- Rândul de stare al panoului arată viteza (cu «~» cât timp nu este sincronizat), frecvența decodată, pitch-ul, SNR și dacă DeepCW este activ.

**Cascada CW.** Timpul curge de la stânga la dreapta (prezentul în dreapta), frecvența este pe verticală. Banda semnalului decodat este evidențiată, iar dedesubt apar literele decodate, aliniate cu semnele.

| Mouse | Efect |
|---|---|
| clic pe o urmă | cu stația conectată, stația se mută pe semnal, care ajunge pe pitch (bătăi zero); fără stație, decodorul trece pe acea frecvență |
| clic dreapta pe o urmă | split: frecvența de emisie trece pe semnalul pe care s-a dat clic, recepția rămâne unde este; clic dreapta pe linia pitch = split oprit |
| rotiță | secunde vizibile (de la 3 la 20): mai puține secunde = derulează mai repede și semnele sunt mai late |
| Ctrl + rotiță | intensitate |
| Shift + rotiță | albul semnalelor puternice: la 0 scala se oprește la verde |

Meniul derulant din titlul panoului alege secundele vizibile: 3, 5, 8, 10, 15, 20 s (implicit 10); alegerea se păstrează.

Textul decodat nu arată orele; cu orele UTC ajunge în fișierul `log/decodifica_AAAAMMGG.txt`.

**Indicative din decodor.** Programul citește textul decodat și extrage indicativul chiar și când sosește «lipit», cum se întâmplă cu semnalele reale: în «CQCQW3RJ W3R J W3RJ» desparte CQ lipit în față, reunește bucățile rupte («W3R J» → W3RJ) și păstrează forma repetată de mai multe ori. Un indicativ e valabil dacă a sosit de două ori sau după CQ, TEST, DE sau QRZ; MASTER.SCP, call history și logul îl confirmă (unul pe care bazele de date nu-l cunosc trebuie să fie și repetat, și după CQ). Când îl recunoaște, indicativul devine **verde** în textul recepționat (clicul pe «CQCQW3RJ» pune W3RJ în câmp), sub câmp și în capul check partial apare **«Dal decodificatore: W3RJ (CQ)»** (Din decodor; clic = în câmp) și în band map apare un spot **SKM** pe frecvența lui. În **S&P**, dacă câmpul indicativului e gol, indicativul ajunge acolo singur (caseta **Nominativo dal decodificatore** (Indicativ din decodor), implicit pornită; niciodată pentru o dublură); în **RUN** câmpul nu se atinge: ajunge un clic. După un QSY de peste 150 Hz se reia de la capăt.

**Skimmer audio (banda de trecere a receptorului).** Cu caseta pornită implicit, același audio al stației merge și la un skimmer care decodează **împreună toate CW-urile din filtru** (de la 200 la 3200 Hz de notă, până la 8 semnale, cele mai puternice primele, separate chiar și doar cu 70 Hz), nu doar pe cel de pe pitch. Indicativele care cheamă **CQ sau TEST** (ex. «CQ IZ0JNY», «TEST IZ0JNY») sau care se repetă intră în band map ca spoturi **SKM** (romb albastru deschis, «SKM nn wpm»), pe frecvența reală: dial + (notă − pitch), inversat în CW-R. În HF cine răspunde altei stații nu intră acolo; se schimbă din **Filtri › Skimmer: anche chi è in QSO** (Filtre › Skimmer: și cine este în QSO; capitolul 11). Ca să vezi mai multe, e bine filtrul larg (2,4–3 kHz): filtrul dedicat implicit în CW este de 600 Hz și se lărgește cu Ctrl+Shift+F sau din setări (capitolul 10); în timpul emisiei skimmerul nu ascultă și la fiecare QSY o ia de la capăt. Rândul de stare al panoului spune câte canale sunt deschise și câte spoturi a dat. Face față bine semnalelor curate de la circa 5 dB peste zgomot în 500 Hz (circa 10 dB în canalul lui de 31 Hz), chiar și la 38 WPM; cu QRM, QSB puternic sau manipulare manuală neregulată poate pierde sau greși caractere, de aceea contează doar ce se repetă sau urmează după CQ/TEST.

**Decodare ghidată de MASTER.SCP și call history.** Cu caseta pornită implicit (Impostazioni › Radio, keyer e audio, valabilă pentru CW și RTTY) indicativele decodorului și ale skimmerelor se compară cu cele pe care te aștepți să le auzi: MASTER.SCP/Master.dta, call history, indicativele deja în log și cele din band map (ultimele două contează mai mult). Comparația ține cont de erorile tipice ale modului: în CW puncte și linii schimbate, pierdute sau în plus (E↔T, S↔H, H↔5), un E sau un T parazit înainte sau după, un caracter rupt sau două contopite (W → AT), un caracter nerecunoscut «*»; în RTTY comutarea litere/cifre pierdută (DLQABC → DL1ABC) și biții greșiți ai codului; în ambele cuvintele lipite din cauza spațiului pierdut («DL1ABCTEST»). Mai multe copii ale aceluiași indicativ cu erori diferite se adună. Regulile: un indicativ citit care este deja într-o listă **nu se schimbă** decât cu dovezi mult mai puternice; unul care are forma corectă dar nu e în nicio listă (o **stație nouă**) rămâne cum e, cu **«?»**, și se corectează doar dacă candidatul este deja în log sau în band map; un text care nu este un indicativ («TDL1ABC», «W*WP») se corectează doar dacă candidatul este clar cel mai probabil. **Textul primit nu se rescrie niciodată**: în panou rămâne cel decodat; propunerea «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» arată textul citit alături; un indicativ **nesigur** apare cu **«?»** și mai estompat, iar în S&P intră singur în câmp doar dacă a sosit identic de mai multe ori fără corecturi (stație nouă), niciodată dacă e o corectură nesigură; în band map un spot SKM nesigur este cursiv cu «?» și «forse …» (poate …, alternativa cea mai probabilă), unul corectat poartă «letto …» (citit …) în comentariu. În RTTY indicativele chemate după CQ/TEST/DE/QRZ sau repetate (și în cuvintele { } din Repeat Match) sunt evidențiate și propuse ca în CW, dar câmpul nu se completează singur. În concursurile care interzic bazele de date (de ex. WRTC) se folosesc doar indicativele din log. Măsurători pe banc (`YaBench calls`, audio sintetic cu indicative reale din MASTER.SCP, unul din cinci scos din listă ca stație nouă): indicative corecte în CW de la 52 la 55 % (58 % cu band map), în RTTY cu DeepRTTY de la 66 la 68 % (73 % cu band map; la −12 dB de la 24 la 34 %, 48 % cu band map), niciun indicativ corect schimbat într-unul greșit și nicio stație nouă stricată; detalii în tools/bench/README.md.

## 8. RTTY

### Emisie

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Setări › Stație, keyer și audio › Emisie RTTY):

| Opțiune | Cum emite |
|---|---|
| afsk | tonuri audio (mark și space) spre stație, de la placa audio, audio LAN sau TCI |
| fsk-dtr | FSK pe linia DTR a unui port serial |
| fsk-rts | FSK pe linia RTS |
| fsk-uart | FSK de la un port serial la 45,45 baud |

**Tono mark** (Ton mark; implicit 2125 Hz; pentru stații vechi se poate folosi 1275) și **Shift** (implicit 170 Hz) sunt valabile pentru emisia AFSK și pentru recepție. Se schimbă și din coloana RTTY (mai jos, «Recepție»). Hamlib nu dă tonul mark al stației: în FSK scrie aici aceeași valoare ca în meniul stației.

**FSK pe DTR/RTS și port partajat.** Portul FSK este cel ales în **Porta FSK** (Port FSK); dacă este gol, cel al PTT-ului pe linie, altfel cel al CW-ului pe DTR/RTS (ex. o interfață pe COM2), altfel cel al CAT. Astfel FSK, CW și PTT pot sta pe același port. Dacă FSK este ales, dar linia sau portul nu sunt disponibile, programul **nu emite** și spune acest lucru: cu stația în RTTY, audio AFSK ar da doar mark-ul.

**Ritardo PTT → RTTY** (Întârziere PTT → RTTY; implicit 150 ms): înaintea primului caracter. În AFSK se emite tonul mark, în FSK PTT-ul rămâne închis pe mark; cel care recepționează se sincronizează și nu pierde primele litere. Pe o bandă cu preamplificatorul pe pilon întârzierea nu coboară sub minimul ales (capitolul 10). În FSK stația emite imediat ce se închide PTT-ul: acolo e nevoie de un sequencer.

Textul emis apare cu roșu în panoul **Testo ricevuto** (Text recepționat), pe un rând nou, **pe măsură ce iese**: în FSK caracter cu caracter, așa cum îl trimite keyerul, în AFSK urmând timpii emisiei (întârzierile PTT, tonul mark, circa 165 ms pe caracter la 45,45 baud). Un mesaj AFSK apăsat în timp ce altul este în aer își așteaptă rândul. Cu **Esc** se oprește tot, inclusiv mesajele în așteptare, iar ecoul se oprește acolo unde s-a oprit emisia. În fișierul `decodifica_AAAAMMGG.txt` este marcat `[TX]`.

### Text liber RTTY

Sub textul recepționat, doar în RTTY, există un panou de 2–3 rânduri pentru scrierea textului liber, ca fereastra de emisie din MMTTY (unul singur pe ecranele mici):

| Tastă | Ce face |
|---|---|
| Enter sau butonul roșu **TX** din panou | emite textul scris (cu rând nou înainte și după, dacă caseta din macro-urile RTTY este bifată) și golește panoul |
| Shift+Enter | trece pe rând nou în panou, fără a emite |
| Esc | golește panoul |
| Ctrl+K, Alt+K | în RTTY duc cursorul în panou |

**Transmite în timp ce scriu** (opțional, fereastra macro-urilor, secțiunea RTTY): PTT-ul se închide la primul caracter și literele pleacă imediat, fără să aștepte Enter. **Enter** (sau **TX**) încheie după ultima, **Esc** oprește tot; după 20 de secunde fără tastare emisia se încheie singură. Ștergerea nu retrage ce a fost deja emis. În FSK, când nu scrii, pleacă caracterele de repaus care îl țin sincronizat pe cel care recepționează; în AFSK textul pleacă în grupuri, iar în pauze nu există ton.

### Recepție

În RTTY panoul **Testo ricevuto** (Text recepționat) arată în stânga textul motorului IonoTTY de OK2ZAW, iar în dreapta o **coloană** cu spectrul și **cascada verticală**, **crucea de acord**, setările RTTY și comenzile pentru **acordul stației radio** (sub cruce sau lângă ea, dacă panoul este scund). Rândul de stare este în titlu.

| Comandă | Ce face |
|---|---|
| rândul de stare | shift, centrul perechii (cu deviația AFC), SNR, sincronizat / în căutare, inversat, ton exclus |
| decoder: C (DeepRTTY) / A / B | ce decodor se afișează; alegerea se păstrează de la o pornire la alta (implicit C) |
| AFC | decodorul urmărește centrul perechii în ±60 Hz (oprit: ±20 Hz). Implicit pornit |
| ATC | egalizează cele două tonuri: fadingul selectiv (un ton care dispare) nu face să se piardă caracterele. Implicit pornit |
| { } | Repeat Match pornit sau oprit. Implicit pornit |
| mark / shift | tonurile în Hz: se scriu și se confirmă cu Enter, sau săgeți sus/jos și rotiță (±5 Hz). Decodorul, cascada, crucea și filtrul stației le urmează |
| filtru (ex. 250 Hz) | lățimea citită de la stație; clic = îngust / larg |
| Altre… (Altele…) | deschide Impostazioni › Radio, keyer e audio (Setări › Stație, keyer și audio) |

AFC, ATC, { }, mark și shift se aplică imediat și rămân salvate.

**Crucea de acord.** Ca XY scope din MMTTY: mark desenează o elipsă orizontală (M), space una verticală (S). La acordul corect cele două elipse sunt drepte și în cruce; dacă se înclină și se scurtează, semnalul este dezacordat; dacă una dispare, shiftul este diferit sau lipsește tonul respectiv. Crucea folosește tonurile setate, nu pe cele urmărite de AFC, așa că se vede cât mai lipsește.

**Acordul stației radio.** Pentru cine folosește stația de la distanță și nu are în față butonul de acord: **−** și **+** mută stația cu 1 kHz, 100 Hz sau 10 Hz (ținute apăsat, continuă), iar rotița pe panou, cu 10 Hz (cu Shift 100 Hz); rândul RIT mută doar recepția, cu 10 Hz, iar un clic pe «RIT» îl aduce la zero. **Centra** (Centrează) mută stația până când semnalul RTTY urmărit cade pe tonurile setate. În toate modurile rotița funcționează și pe frecvența de sus: se schimbă cifra de sub mouse. În timpul emisiei stația nu se mută. Dacă panoul este prea mic, butoanele nu apar și rămâne rotița pe frecvență.

### Cele trei decodoare

| Decodor | Ce este |
|---|---|
| A | decodorul IonoTTY cu filtrul de tonuri **raised cosine** (−6 dB = baud), ca în 2Tone |
| B | decodorul IonoTTY cu sumă mobilă, ATC și sincronizare bayesiană; rezistă mai bine la flutter și fading |
| C | **DeepRTTY**, rețea neuronală de e04: de departe cel mai bun la 45,45 Bd și 170 Hz |

Decodorul C lucrează doar la 45,45 Bd cu shift de 170 Hz. Dacă nu rulează (shift diferit) sau dacă un ton este exclus, cu C ales se afișează A. Dacă există MASTER.SCP, decodorul C îl folosește pentru a corecta indicativele. Pe PC-urile fără AVX2 și cu 1–2 procesoare decodorul C lucrează în mod ușor (textul are circa 4 s întârziere).

Măsurători pe bancul de probă (decembrie 2026, erori pe caractere): cu zgomot alb C nu greșește până la −6 dB și greșește 2 % la −9 dB, în timp ce A și B pierd 4–14 % chiar și cu semnal puternic. Singurul caz în care A îl bate pe C este un CW de 60 Hz lângă semnal. Raised cosine scade eroarea medie a lui A de la 16,1 la 15,4 %; la B o înrăutățește, de aceea este doar pe A.

### Cascada RTTY

Frecvența pe orizontală. Sus spectrul (10 dB pe diviziune), dedesubt cascada, cu rândul cel mai nou sus. Liniile portocalii sunt mark (continuă) și space (punctată), cu o bandă de ±0,8 baud; triunghiurile verzi arată unde AFC urmărește efectiv semnalul (când este sincronizat și SNR este de cel puțin 6 dB). Sub mouse două linii punctate arată unde vor ajunge mark și space la clic, precum și frecvența în Hz. Jos în dreapta: AFC, SNR, REV dacă semnalul este inversat, lățimea.

**Lățimea.** Cu placă audio sau audio LAN fereastra este de **600 Hz în jurul perechii** (rotiță: 600, 500, 350 Hz): stația a filtrat deja, filtrele RTTY sunt înguste. Astăzi SDR-ul servește în RTTY doar la skimmer (capitolul 10), nu la această cascadă.

| Mouse | Efect |
|---|---|
| clic la jumătatea distanței dintre cele două urme | acord: mark și space se mută în jurul punctului pe care s-a dat clic |
| clic pe un ton (mark sau space) | îl **exclude** (mute ca în 2Tone), util cu QRM pe un ton: se decodează pe celălalt |
| clic din nou pe tonul exclus, sau în centrul perechii | tonul este reluat: din nou pe ambele |
| clic dreapta | tonuri HAM: revine la mark și shift din setări |
| rotiță | lățime (în sus = mai îngustă) |
| Ctrl + rotiță | luminozitate |
| Shift + rotiță | contrast |

Lățimea, luminozitatea și contrastul rămân salvate. Tonul exclus apare voalat cu gri, cu «✕» pe etichetă; mute-ul este valabil pentru decodoarele A și B.

### Repeat Match

Idee din 2Tone (G3YYD). Într-un concurs indicativele și schimburile se repetă («IC8TEM IC8TEM», «599 123 123»). Când un cuvânt revine, copiile se combină: cu A și B **bit cu bit** (LLR-ul biților), cu C **caracter cu caracter** (încrederea rețelei). Cuvântul combinat apare **între { }**, în albastru deschis, la sfârșitul cuvântului afișat, dacă diferă de cele primite chiar înainte. Contează cuvintele de cel puțin 3 caractere, căutate printre ultimele 12.

### Text pe care se poate da clic, cifre și litere

| Mouse pe text | Efect |
|---|---|
| clic pe un cuvânt | în câmpul indicativului |
| Ctrl + clic pe un indicativ | în așteptare: se lucrează după QSO-ul în curs (vezi mai jos) |
| Shift + clic | tot schimbul rândului (vezi mai jos); dacă rândul nu conține un schimb, cuvântul într-un câmp al schimbului |
| clic pe un număr, pe un locator de 6 caractere sau pe un cuvânt format doar din literele Q…P; cu indicativul deja scris, și pe o siglă fără cifre (KR, MA) | tot schimbul rândului, ca Shift + clic |
| tragere | selectează; clicul folosește selecția |
| clic dreapta pe un cuvânt | litere ↔ cifre (ex. «TOO» → «599», «QPQ» → «101»); din nou, revine cum a fost recepționat |

Cuvintele convertite cu clic dreapta apar în portocaliu.

**Ștergerea textului.** În CW **clic dreapta** pe Text recepționat, iar în RTTY clic dreapta departe de cuvinte, deschide meniul **Șterge textul**.

**Indicative în așteptare.** Cât lucrezi o stație, **Ctrl + clic** pe alt indicativ îl pune în așteptare; în RTTY rândul este deasupra textului liber. Cum funcționează este în capitolul 5, «Indicative în așteptare (Alt+A)».

**Schimbul întregului rând.** Un clic pe schimb completează toate câmpurile deodată, luând valorile repetate o singură dată: «599 123 123» → 599 și 123; «599 KR KR» → 599 și KR; «599 05 MA 05 MA» → 599, 05 și MA. Indicativele, TU, DE, BK și celelalte cuvinte de serviciu se sar. Dacă repetițiile nu coincid («599 123 128») în câmp ajunge valoarea cea mai probabilă (cea din listă, apoi cea mai repetată, apoi cea mai apropiată de numărul de ordine deja primit de la aceeași stație) și sub câmpuri apare **«scambio incerto: Nr 123/128 — controlla»** (schimb nesigur: verifică), până când schimbi câmpurile. Este valabil în toate concursurile RTTY și în celelalte moduri digitale.

**Cifre pierdute (FIGS pierdut).** În RTTY un număr poate sosi în litere: cele zece litere din rândul de sus (Q W E R T Y U I O P) sunt cifrele 1…0. O valoare trimisă într-un câmp numeric (RST, număr de ordine, zonă…) se convertește singură, dar doar dacă rezultatul este plauzibil pentru acel câmp (RST 5x9, zona CQ 1–40…). În câmpurile alfabetice și în indicativ nu se schimbă nimic. Valoarea ajunge în primul câmp gol al schimbului (sau cu 599/59), sărind peste RST.

### QTC în WAE în RTTY

Cu sesiunea QTC deschisă (Ctrl+Z) la recepție, rândurile textului primit completează singure tabelul, atât cu spații (`0000 IC8TEM 999`), cât și cu liniuțe (`0000-IC8TEM-999`) sau cu bare oblice; antetul `QTC 43/8` completează seria.

Rândurile sunt căutate de o mică **rețea neuronală** care rulează pe PC, fără Internet: recunoaște ora, indicativul și numărul chiar și când un caracter este stricat sau mai e alt text în jur. Rândurile de care este sigură devin verzi, celelalte **galbene**: uită-te la text, apoi confirmă cu **OK** sau cere **AGN**. Dacă același rând vine de două ori diferit, rămâne galben până când cele două copii coincid.

> ⚠ Atenție: Când sunt multe erori de recepție, chiar și un rând verde poate fi greșit: un caracter schimbat în altul posibil (DL5JS → DL6JS) nu se observă în text. Dacă ai dubii, cere AGN. Rețeaua este antrenată pe text RTTY generat pe calculator, nu pe înregistrări din eter.

## 9. SSB, mesaje vocale și QTC

### Mesaje vocale ca în WavPTT

În SSB, FM și AM tastele F1–F12 redau fiecare câte un fișier WAV, cu PTT-ul închis. O tastă apăsată în timpul emisiei intră **în coadă**: 50 ms de pauză, iar PTT-ul rămâne închis. **Esc** întrerupe și golește coada.

În **Impostazioni › Macro e messaggi vocali…** (Setări › Macro-uri și mesaje vocale…), secțiunea Fonia (Fonie):

| Casetă | Ce face |
|---|---|
| Volume (Volum) | logaritmic: 0 = liniște, 1 ≈ fișierul așa cum este (implicit), 50 ≈ ×32, 100 = ×1000; vârfurile peste maxim sunt limitate |
| Filtro (Filtru) | niciunul, 300–2700 Hz (implicit), 500–2400 Hz, 500–2100 Hz: trece-bandă Butterworth de ordinul 4, după compresor |
| Compressore (Compresor) | Spento (Oprit), 3 (implicit) … 13 dB: 2:1, vârfurile cele mai puternice scad cu acei dB, apoi tot atâția dB de recuperare |
| Ritardo PTT → voce (ms) (Întârziere PTT → voce) | așteptarea dintre închiderea PTT-ului și începutul mesajului, 0–300 (implicit 100) |

Pentru fiecare tastă, un rând **SSB F1…F12**:

| Element | Ce face |
|---|---|
| Etichetta (Etichetă) | textul de pe buton |
| Testo (Text) | memento despre ce spune mesajul |
| File WAV (Fișier WAV) | fișierul; cu **…** îl alegi și este copiat în dosarul `WAV` al profilului |
| ▶ | ascultare de probă pe placa audio implicită, fără PTT, cu volumul, filtrul și compresorul alese |
| ■ | oprește ascultarea |
| composta (compusă) | după fișier, indicativul spus literă cu literă |
| înregistrează | tasta înregistrează și QSO-ul, ca `{LOG}`; e valabil și fără fișier WAV, dacă salutul îl spui cu vocea |

**Voce compusă.** În dosarul `voce` al profilului (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**, Setări › Macro-uri și mesaje vocale… › Voce compusă › Deschide dosarul) pune câte o înregistrare pentru fiecare literă și cifră: `a.wav` … `z.wav`, `0.wav` … `9.wav`, și `stroke.wav` pentru bara «/». Un mesaj marcat «composta» spune indicativul din câmp cu aceste înregistrări.

> ℹ Notă: Pe Linux și macOS numele fișierelor fac diferența între majuscule și minuscule: folosește minuscule (`a.wav`).

**TCI.** Cu **Audio e PTT via TCI** (Audio și PTT prin TCI; capitolul 10) mesajele ajung la stația SunSDR/ExpertSDR prin TCI, inclusiv PTT, în loc de placa audio.

Butonul F arată jos în dreapta `▶ Fn etichetta` (etichetă) în timpul emisiei. Dacă fișierul lipsește, programul spune acest lucru.

### Înregistrator de QSO-uri

În **Setări › Stație, keyer și audio… › Audio**, **Înregistrator de QSO-uri** salvează o bucată de sunet pentru fiecare QSO: implicit de la 10 secunde înainte până la 15 secunde după înregistrarea în log. Este oprit până îl pornești. Preia sunetul de la intrarea aleasă în aceeași secțiune, sau din rețea pentru stațiile în rețea.

Fișierele WAV stau într-un dosar lângă log, circa 0,4 MB pe QSO. Peste spațiul maxim (implicit 2 GB pentru fiecare log) se șterg cele mai vechi. Pentru reascultare: Ctrl+clic dreapta pe QSO în log, **▶ Reascultă acest QSO**. Reascultarea merge în căștile PC-ului, niciodată în stație, și se oprește dacă emiți; dacă nu pornește, alege **Uscita per l'ascolto** (Ieșire pentru ascultare; mai jos).

### Reascultarea ultimelor 30 de secunde

Nu ai înțeles indicativul sau numărul? Cu **Riascolto degli ultimi 30 secondi** (Reascultarea ultimelor 30 de secunde) pornită, în **Impostazioni › Radio, keyer e audio… › Audio** (Setări › Stație, keyer și audio… › Audio; implicit este oprită), **Alt+Y** îți redă din nou ce tocmai ai recepționat; apăsat încă o dată, se oprește. **Alt+Shift+Y** salvează într-un fișier. Același lucru din semnul **↺ 30 s** din bara de jos: clic pentru reascultare, clic dreapta pentru salvare.

- Sunetul rămâne doar în memorie până când îl salvezi. Fișierele, `ascolto_…wav` cu dată, oră, indicativ, bandă și mod, merg în dosarul audio de lângă log și nu se șterg singure.
- Emisiile tale nu sunt incluse. Dacă emiți, reascultarea se oprește.
- Se aude din **Uscita per l'ascolto** (Ieșire pentru ascultare), adică din căștile PC-ului: alege-o în aceeași secțiune **Audio**. Reascultarea nu pornește dacă această ieșire și **Uscita (verso la radio)** (Ieșire, spre stație) sunt amândouă pe «predefinito» (implicit), dacă sunt aceeași placă sau au același nume ori dacă placa aleasă nu mai există. Mesajul «Riascolto fermo: …» (Reascultare oprită: …) spune motivul. Este valabil și pentru QSO-urile înregistrate audio.
- Cu IF la 12 kHz, de la placa audio nu vine sunet de reascultat.

### Reducerea zgomotului la recepție (RNNoise)

> **IMPORTANT — se ascultă de la PC, nu de la radio.** Audio curățat iese **doar prin căștile sau difuzoarele conectate la PC** (ieșirea aleasă în **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Setări › Stație, keyer și audio › Audio › Ieșire pentru ascultare)). Difuzorul și mufa de căști **ale stației radio** dau în continuare audio original, cu tot zgomotul: programul nu îl poate schimba. Coboară volumul stației (sau mută căștile pe PC), altfel auzi cele două semnale audio împreună, decalate cu câteva zeci de milisecunde. La prima pornire programul amintește acest lucru printr-un avertisment.

În SSB, AM și FM programul poate curăța audio de recepție cu **RNNoise**, o mică rețea neuronală care elimină zgomotul din voce (Xiph.Org, licență BSD). Este o funcție de test, **oprită implicit**.

Traseul este: audio de la stație (aceeași **Ingresso (dalla radio)** (Intrare, de la stație) ca decodoarele, sau audio de rețea al stației cu **Audio dalla rete** (Audio din rețea)) → 48 kHz → RNNoise în bucăți de 10 ms → amestec cu originalul → **Uscita per l'ascolto** (Ieșire pentru ascultare) a PC-ului.

| Casetă (Impostazioni › Radio, keyer e audio › Audio) | Implicit | Ce face |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Reducerea zgomotului în SSB, rețea neuronală RNNoise) | oprită | pornește ascultarea curățată în căștile PC-ului |
| Uscita per l'ascolto (cuffie del PC) (Ieșire pentru ascultare, căștile PC-ului) | implicită | placa sau căștile PC-ului; **nu** placa de sunet conectată la stație (aceea servește la emisie). Pentru reascultare trebuie aleasă, nu lăsată implicită |
| Miscela (% di audio ripulito) (Amestec, % de audio curățat) | 70 | 100 = doar audio curățat; 70 = 70 % curățat și 30 % original; 0 = doar original |
| Riserva audio (ms) (Rezervă audio (ms)) | 30 | marjă între intrare și ieșire: mai mare = mai puține goluri dar mai multă întârziere (cu audio de rețea al stației cel puțin 60) |

**Ctrl+Shift+N** (sau un clic pe `NR` în bara de jos, sau **Visualizza › Riduzione del rumore in SSB** (Vizualizare › Reducerea zgomotului în SSB)) o pornește și o oprește.

**Doar în fonie.** În CW, RTTY și în modurile digitale audio trece **așa cum este**: rețeaua confundă tonurile fixe cu zgomotul și le elimină (în teste de la 0 la −50 dB în funcție de nivel, deci imprevizibil). Căștile PC-ului continuă oricum să sune.

> ℹ Notă: Placa de intrare rămâne deschisă și de decodoarele CW și RTTY: Windows și macOS permit asta mereu; pe Linux e nevoie de PulseAudio sau PipeWire (sau de dispozitivul ALSA «default» cu dsnoop), altfel unul dintre cele două nu reușește să o deschidă și programul semnalează acest lucru.

**La ce să te aștepți** (măsurători cu voce sintetică filtrată 300–2700 Hz și fâșâit în aceeași bandă):

| Semnal/zgomot | Amestec 70 % | Amestec 100 % |
|---|---|---|
| 20 dB | fâșâit între cuvinte −9 dB, voce neschimbată | fâșâit −16 dB, voce neschimbată, câteva artefacte |
| 10 dB | fâșâit −10 dB, voce −2 dB, inteligibilitate neschimbată | fâșâit −26 dB, voce −2 dB, inteligibilitate puțin mai scăzută |
| 5 dB | fâșâit −10 dB, voce −4 dB | voce −6 dB: se pierd bucăți de cuvinte |
| 0 dB | niciun avantaj | elimină și vocea (−14 dB) |

În practică: cu semnale **puternice și medii** ascultarea este mult mai odihnitoare (fâșâitul dintre cuvinte dispare); cu semnale **la limită** coboară amestecul sau oprește funcția, pentru că rețeaua poate elimina și vocea slabă. De aceea amestecul implicit este 70 %.

**Întârziere și procesor.** Circa 60–70 ms de la intrare la căști (10 ms placa, 20 ms rețeaua, rezerva, 10 ms ieșirea). RNNoise folosește circa 1–2 % dintr-un nucleu (0,12 ms la fiecare 10 ms de audio pe un Xeon la 2,3 GHz) și mai puțin de 1 MB de memorie. În bara de jos `NR 1,2 %` arată procesorul folosit; trecând cu mouse-ul peste el se văd întârzierea, vârful, probabilitatea de voce și golurile audio (și în fișierul de diagnostic în caz de eroare).

**De ce modelul din 2018.** Modelul cel mai recent al RNNoise (2025) elimină vocea SSB când basele sub 250–300 Hz sunt tăiate, cum face orice filtru SSB (−20 dB chiar și pe voce curată); cel din 2018 (RNNoise 0.1.1) o lasă intactă. Detalii în `native/rnnoise/README.md`.

### QTC (WAE)

În concursurile WAE, **sesiunea QTC** se deschide cu **Ctrl+Z**; cât timp este închisă, panoul ei nu se vede. Fiecare Ctrl+Z trece la starea următoare: **recepție**, **emisie**, închisă. Direcțiile pe care regulamentul nu le permite sunt sărite: în CW și SSB un european are doar recepția, iar cine este în afara Europei doar emisia. Cu mouse-ul ai cele două butoane **Ricevi QTC** (Primește QTC) și **Trasmetti QTC** (Transmite QTC) lângă câmpuri, doar în concursurile WAE; cel activ este verde, încă un clic închide sesiunea.

Stația de la care primești, sau căreia îi trimiți, este cea din câmpul **Nominativo** (Indicativ) din stânga jos.

**Seria.** `QTC 43/8` înseamnă: seria numărul 43, cu 8 QTC-uri. Primul număr numără seriile începând de la 1 și îl dă cel care trimite; nu are nicio legătură cu numerele de ordine ale QSO-urilor. La emisie îl pune programul, la recepție îl scrii tu (sau îl citește din textul RTTY).

**Culorile.** Fiecare casetă este roșie dacă lipsește, galbenă dacă nu se potrivește sau trebuie verificată, **verde când datele sunt plauzibile**: ora între 0000 și 2359, indicativ plauzibil, număr de 1 până la 4 cifre. Verde înseamnă «scris într-un mod posibil», nu «copiat corect»: un 5 luat drept 6 rămâne verde. La recepție, un indicativ care nu este nici în MASTER.SCP, nici în log rămâne galben; dacă este corect, rândul se salvează oricum.

**Recepția**

| Buton | Ce face |
|---|---|
| Pronto (Gata) | spune că ești gata să primești (`QRV`) |
| Intest. AGN (Antet AGN) | cere din nou antetul, adică seria și numărul de QTC-uri |
| AGN 1 … AGN 10 | cere din nou acel rând; când revine, ia locul celui dinainte |
| AGN mancanti (AGN pentru cele lipsă) | cere împreună toate rândurile lipsă sau galbene; cu numerele din stânga alegi tu care |
| Tutto AGN (Tot AGN) | cere din nou toată seria |
| Roger | confirmă rândul; în CW și SSB pleacă singur cu Enter pe număr |
| OK | în RTTY: rândul galben este bun așa |
| Salva (Salvează) | pune QTC-urile în log și închide |

În **CW** și **SSB** scrie rândul dictat și apasă **Enter** pe număr: pleacă roger-ul (în CW doar `R`) și cursorul trece la rândul următor. În SSB roger-ul se spune cu vocea sau îl spune un fișier WAV ales cu clic dreapta pe buton. În **RTTY** rândurile se completează singure din textul primit (vezi capitolul RTTY).

**Emisia.** La deschidere rândurile sunt deja pregătite, cu cele mai vechi QSO-uri încă netransmise: cel mult 10 pe stație, niciodată QSO-urile stației însăși. Un QSO deja trimis ca QTC nu se mai trimite, chiar dacă îi corectezi apoi indicativul, ora sau numărul; în logurile făcute cu versiuni vechi și în cele importate o corectură îl poate readuce printre cele de trimis: acolo verifică.

| Buton | Ce face |
|---|---|
| Pronto? (Gata?) | întreabă dacă celălalt este gata (`QRV QTC?`, în RTTY `R U QRV BK`) |
| Manda intest. (Trimite antetul) | trimite, sau repetă, antetul |
| Manda 1 … Manda 10 (Trimite 1 … 10) | trimite, sau repetă, acel rând; ✓ = deja trimis |
| Manda tutto (Trimite tot) | doar RTTY: antetul, toate rândurile și cererea de confirmare |
| Manda scelte (Trimite cele alese) | repetă rândurile alese cu numerele din stânga |
| Prepara dal log (Pregătește din log) | recompune seria |
| Salva (Salvează) | pune QTC-urile în log |

În CW și SSB se merge rând cu rând: Enter trimite rândul și trece la următorul, iar tu aștepți roger-ul. În SSB citești cu vocea; dacă ai fișierele WAV ale literelor și cifrelor, o face programul.

În RTTY fiecare QTC iese **pe rândul lui**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Salvarea QTC-urilor primite.** Când apeși «Salva» (Salvează), închizi panoul sau treci la altă stație, programul se uită la serie:

- dacă este **completă și lizibilă** (atâtea rânduri câte spune antetul, nimic cu galben), se înregistrează singură;
- dacă **lipsește ceva**, întreabă, de exemplu «Ricevute 5 righe su 10 da W1AW: salvarle o cancellarle?» (Primite 5 rânduri din 10 de la W1AW: le salvez sau le șterg?), cu motivele: **Salva** (Salvează) păstrează rândurile complete, **Cancella** (Șterge) le aruncă, **Continua a copiare** (Continuă copierea; și Enter sau Esc) revine la serie.

Rândurile aparțin mereu stației care le trimite: dacă îi corectezi indicativul, o urmează; dacă scrii altă stație, mai întâi se rezolvă acelea. Dacă programul se închide cu seria deschisă, rândurile nu se pierd: la redeschidere citești «… righe QTC di … non ancora salvate: Ctrl+Z per riprenderle» (… rânduri QTC ale … încă nesalvate: Ctrl+Z pentru a le relua).

QTC-urile intră în log, iar punctajul crește, doar când sunt salvate: 1 punct pe QTC, pentru amândoi. La transmitere «Salva» (Salvează) verifică indicativul, seria, orele, numerele și limita de 10 pe stație. O direcție pe care regulamentul nu o admite se semnalează, dar nu se interzice. În Cabrillo apar ca rânduri `QTC:`.

Textele pentru roger, AGN, gata și încheiere se schimbă cu clic dreapta pe butonul lor.

**QTC în log.** Fiecare QTC are rândul lui în log, în ordine cronologică și cu altă culoare: în coloana Modo (Mod) apare «RQTC» (primit) sau «SQTC» (trimis), ca în N1MM, în Nominativo (Indicativ) stația cu care l-ai schimbat, în coloanele schimbului seria, ora, indicativul și numărul, iar la sfârșit «QTC ricevuto» (QTC primit) sau «QTC mandato» (QTC trimis). Dublu clic sau clic dreapta pentru a-l corecta, Del pentru a-l șterge (cere confirmare); Ctrl+Shift+Z anulează și scoate dintr-o singură dată o serie salvată împreună.

**Fereastra QTC (Alt+Q).** Deschide o fereastră separată pentru indicativul din câmp sau, dacă e gol, pentru ultimul QSO. Ca european se deschide în **Ricezione** (Recepție): seria are deja numărul de rânduri posibile (de ex. «/10», sau «/3» dacă ai primit deja 7) și cursorul pe numărul seriei, pe care îl dă cel care o trimite; rândurile peste limita de 10 QTC pe stație sunt dezactivate. În CW și SSB scrie rândurile dictate (Enter pe număr = rândul următor); în RTTY dă clic pe rândurile textului primit sau lipește-le în câmpul «Riga» (Rând). **Ctrl+Enter** înregistrează seria; la închiderea ferestrei sunt valabile aceleași reguli ca la panou. Din afara Europei (sau când alegi «Invio» (Trimitere)) fereastra pregătește seria următoare din **coada** QSO-urilor încă netransmise: cel mult 10, niciodată QSO-urile stației însăși, în limita QTC-urilor rămase cu ea, cu numărul de serie care urmează după ultimul trimis; **Trasmetti serie** (Transmite seria) o trimite (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Marchează ca transmise) o înregistrează și o pregătește pe următoarea.

**Memento.** După un QSO cu o stație care încă îți poate da QTC apare «QTC? 3 ancora possibili con W1AW» (încă 3 posibile cu W1AW); **Shift+Alt+Q** trimite «QTC?» în CW sau RTTY (în fonie se cere cu vocea). Când scrii un indicativ, rândul de sub câmpuri spune «QTC: 7 ricevuti, 3 ancora possibili» (7 primite, încă 3 posibile).

**Direcția QTC-urilor.** CW și SSB: doar de la extraeuropeni la europeni. RTTY: regulamentul DARC (§12) spune «Only QTC traffic must be performed between different continents», adică între stații de pe continente diferite; pentru un european este același lucru cu «doar cu restul lumii». Un european le poate deci schimba în RTTY cu toată lumea din afara Europei, dar regulamentul permite și, de exemplu, Japonia–Statele Unite: programul urmează regulamentul.

**Ponderea multiplicatorilor.** În WAE o țară nouă valorează ×4 pe 80 m, ×3 pe 40 m și ×2 pe 20, 15 și 10 m: rândul de sub câmpuri și band map o arată («+4 molt.»). Pentru europeni W, VE, VK, ZL, ZS, JA, BY, PY și Rusia asiatică contează pe zone de apel: un portabil K1ABC/6 valorează zona de după bară (W6).

## 10. Stația radio, PTT, TUNE, stații în rețea, amplificatoare, rotoare

Totul se setează în **Impostazioni › Radio, keyer e audio…** (Setări › Stație, keyer și audio…); cu OK conexiunea repornește imediat. Fiecare casetă este descrisă în capitolul 15.

### Conectarea stației

| Conexiune | Utilizare |
|---|---|
| nessuna radio (nicio stație) | frecvența și modul se schimbă manual |
| porta COM / USB (Hamlib) (port COM / USB) | Hamlib în YA-CONTEST. Cu **Porta condivisa** (Port partajat) YA-CONTEST deschide portul și Hamlib trece printr-o punte internă: CAT, PTT, CW și FSK pot sta pe același port (ex. IC-7300) |
| Icom in rete LAN (Icom în rețea LAN) | protocolul RS-BA1, ca în wfview: YA-CONTEST face login UDP și Hamlib vorbește CI-V prin puntea locală |
| Kenwood TS-890 / TS-990 in rete LAN (în rețea LAN) | KNS: YA-CONTEST face login și Hamlib vorbește CAT prin puntea locală |
| rigctld esterno (rigctld extern) | demonul Hamlib, la adresa scrisă (implicit 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (server la distanță) | stația prin intermediul unui server IP-TRX-CTRL aflat lângă stație: CAT, PTT, CW și audio criptate în rețea (vezi «Stație la distanță cu IP-TRX-CTRL») |

Lista stațiilor provine din biblioteca Hamlib încărcată (altfel din `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache la început, apoi celelalte mărci. Scrie primele litere pentru a căuta. Numărul din paranteză este modelul Hamlib.

Dacă stația nu răspunde sau cablul USB se desprinde, programul reîncearcă singur: când revine, nu trebuie redeschise setările. Frecvența citită ajunge în banda stației; modul stației schimbă modul programului (într-un concurs doar FT8/FT4, sau cu WSJT-X activ, DATA/USB este tratat ca FT8/FT4). Programul memorează ultima frecvență pe fiecare bandă și mod. Dacă stația refuză o frecvență (bandă pe care nu o are, limită depășită), ecranul și logul revin la cea reală.

**DATA înseamnă.** Multe stații folosesc modul DATA (USB-D, LSB-D) atât pentru RTTY, cât și pentru mesajele vocale de la PC. În **Impostazioni › Radio, keyer e audio…** (Setări › Stație, keyer și audio…) alegi ce înseamnă pentru log: **secondo il contest** (după concurs; implicit), **RTTY** sau **SSB**. «Secondo il contest» înseamnă SSB în concursurile cu fonie și fără RTTY sau moduri digitale, RTTY în celelalte. Cu SSB stația rămâne în DATA.

**CAT pierdut.** Dacă stația nu mai răspunde, frecvența devine roșie cu textul «CAT perso» (CAT pierdut), iar logul continuă cu ultima citită. La primul QSO o fereastră întreabă «Su che banda era il QSO con …?» (Pe ce bandă a fost QSO-ul cu …?): ← → schimbă banda, ↑ ↓ modul, Enter confirmă, Esc lasă cum este; apoi nu mai întreabă până nu revine CAT-ul. QSO-urile făcute astfel au «⚠» în coloana Banda (Bandă) și ajung printre cele de revăzut (capitolul 5). Când revine CAT-ul, ecranul se realiniază cu stația. Se oprește cu **Se il CAT cade** (Dacă CAT-ul cade; capitolul 15).

**IC-9700: MAIN și SUB.** Programul lucrează cu MAIN, de unde se emite. Când schimbi banda de pe panoul stației, și la conectare, poate apărea **ascolto 432,200 ?** (ascultare 432,200 ?): nu se știe încă dacă ai ales SUB sau dacă MAIN este cel care a schimbat banda.

- **O verifică singur** înainte de a emite, de a da un număr sau de a înregistra: trece o clipă pe MAIN și revine pe SUB.
- Dacă MAIN este pe altă bandă, mesajul nu pleacă și QSO-ul nu se înregistrează. Logul, numărul și rotorul trec pe acea bandă: uită-te la număr și repetă.
- Dacă stația emite deja sau nu răspunde, nu se transmite și nu se înregistrează: eliberează PTT-ul și repetă.
- **Un clic pe «ascolto»** (ascultare) hotărăște imediat: de acolo înainte MAIN este pe frecvența pe care o asculți.

> ⚠ Atenție: Cu PTT-ul acționat manual programul nu poate verifica înainte. După o schimbare de bandă de pe panou fă clic pe **ascolto** (ascultare) și apoi emite: până atunci amplificatorul și rotorul rămân pe banda dinainte.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (până la ±9900 Hz), afișat în starea stației.

**Filtru dedicat pentru fiecare mod.** Când se schimbă modul, din program sau de la stație, YA-CONTEST trimite stației lățimea filtrului pentru modul respectiv: implicit 600 Hz în CW, 250 Hz în RTTY, 2400 Hz în SSB. **Ctrl+Shift+F** (sau un clic pe «Filtro … Hz» (Filtru … Hz) în bara de jos) trece de la îngust la larg și invers; dacă schimbi filtrul de la stație, alegerea ta rămâne până la schimbarea modului. Fiecare stație are lățimile ei: dacă alege una mai îngustă decât cea cerută, programul o încearcă pe următoarea. În emisie filtrul nu este modificat; în AM și FM rămâne cel al stației. Funcționează cu Hamlib (cablu și rețea), rigctld și IP-TRX-CTRL, dacă stația permite.

**Filtrul RTTY și tonurile.** În FSK (stația în modul RTTY) stația însăși centrează filtrul pe propriul mark. În AFSK stația este în LSB date, iar filtrul ei este centrat pe 1500 Hz: cu mark 2125 un filtru de 250 Hz ar tăia tonurile, așa că programul cere lățimea care le cuprinde (1700 Hz). Ca să ai cu adevărat 250 Hz în AFSK, folosește mark **1415** cu shift 170: tonurile cad în centrul filtrului.

### Stații în rețea cu audio LAN

Pentru Icom și Kenwood în rețea scrie adresa IP, portul (0 = standard: Icom 50001, Kenwood 60000), utilizatorul și parola stației. Cu **Audio dalla rete** (Audio din rețea) recepția (CW, RTTY, cascadă) și emisia AFSK, a mesajelor vocale și a TUNE trec prin LAN, fără placă audio. Icom: fluxul audio al stației (port 50003). Kenwood: VoIP KNS (port UDP 60001; în meniul stației sursa de modulație trebuie pusă pe LAN).

> ⚠ Atenție: Audio în rețea este încă de testat: formatele sunt preluate din wfview și open890. Cu Kenwood, dacă alt program (ARCP-890) este conectat la stație, stația refuză conexiunea.

**Ca în IP-TRX-CTRL.** Legătura directă cu stațiile în rețea folosește câteva soluții din IP-TRX-CTRL (de la IC8TEM):
- Icom: în cererea fluxurilor merge mereu identificatorul complet al stației (16 octeți), ca în IP-TRX-CTRL și MSHV-IC8TEM: e necesar pentru IC-7300MK2;
- Icom: audio nu se cere niciodată la 24 kHz (stațiile acceptă combinația, dar apoi nu trimit audio): se folosește 16 sau 48 kHz;
- Icom: **spectrul stației** (comanda CI-V 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) sosește pe fluxul CI-V de rețea și devine panadapterul: în **Impostazioni › Radio › Panadapter › Sorgente** (Setări › Stație › Panadapter › Sursă) alege «Spettro della radio» (Spectrul stației). Liniile spectrului nu ajung la Hamlib. Dacă stația nu le mai trimite (schimbări în setările spectrului), programul le repornește după 5 secunde;
- Kenwood TS-890S: audio spre stație pleacă atenuat (0,09, măsurătoare din open890rc preluată de IP-TRX-CTRL), pentru că stația ajunge la capătul de scală mult înainte de PCM plin. Verifică ALC-ul prima dată.

### Stație la distanță cu IP-TRX-CTRL

Cu **IP-TRX-CTRL** (program de la IC8TEM) un PC aflat lângă stație face pe **serverul**: comandă stația (Hamlib, Icom sau Kenwood în rețea, TCI) și îi trimite audio. Cu legătura **IP-TRX-CTRL (server remoto)** (server la distanță) YA-CONTEST ia locul clientului grafic al IP-TRX-CTRL: vorbește direct protocolul lui, deci **nu sunt necesare porturi seriale virtuale** și nici programe intermediare. Loggerul e pe PC-ul operatorului, stația acasă sau la club.

**Ce trece.**
- **CAT**: frecvență, mod, split (VFO B). Frecvența stației la distanță este frecvența normală a programului: band map, log, cluster, RadioInfo UDP spre band decodere urmăresc stația la distanță.
- **PTT**: din program (macro-uri, mesaje vocale, TUNE, PTT manual); YA-CONTEST îl reînnoiește la fiecare 250 ms, iar serverul îl ridică singur după 1 secundă fără reînnoire (legătură căzută în emisie). Metoda PTT a PC-ului (DTR/RTS, VOX) aici nu contează: PTT-ul trece mereu prin server.
- **CW**: macro-urile și textul tastat pleacă ca text, cu viteza din YA-CONTEST. Serverul îl emite cu metoda aleasă acolo (keyerul stației prin CAT sau manipulare pe DTR/RTS): YA-CONTEST nu trebuie să știe. În bara de jos (indiciul de la «Remoto…») și în setări se vede cum lucrează serverul, de exemplu «PTT CAT · CW via CAT».
- **Audio în căști**: recepția sosește comprimată (Opus, 16 kbit/s, 8 kHz) și merge la decodoarele CW și RTTY, la cascadă și la **căștile conectate la PC** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC — Setări › Stație › IP-TRX-CTRL › Căștile PC-ului). Cu reducerea zgomotului pornită (Ctrl+Shift+N) trece prin RNNoise în SSB, AM și FM.
- **Microfon și mesaje**: în SSB, AM și FM, în timpul PTT, microfonul PC-ului merge la stație; mesajele vocale (WAV), AFSK și TUNE trec prin audio de rețea și au prioritate față de microfon.
- **Panadapter** (flux de bandă largă, opțional): spectrul stației, dacă serverul îl furnizează (pe server: Impostazioni › Panadapter). Sursa panadapterului: «Spettro della radio» (Spectrul stației).

> ⚠ Important: Audio stației la distanță se aude doar în căștile sau difuzoarele **conectate la PC**. Stația e departe: mufa ei de căști și difuzorul ei sunt la stație.

**Comenzile stației la distanță.** În panoul de sub banda stației, cât timp serverul este conectat, se află:
- **ATU**: acordorul de antenă al stației, activat sau dezactivat (server 0.6.3 sau mai nou; inactiv dacă stația nu îl declară);
- **FIL**: lățimea filtrului pe care stația o are de fapt; clic pentru a o schimba;
- **Deblochează SWR**: apare când serverul a oprit emisia din cauza SWR-ului mare. Verifică antena, apoi deblochează.

Dacă acordorul de antenă este disponibil, butonul **TUNE** pornește acordul stației la distanță. Cu serverul **0.6.3** acordul poate bloca emisia câteva minute: actualizează serverul la 0.6.4. Rotoarele stației la distanță sunt în secțiunea «Rotoare» (server 0.6.5 sau mai nou).

**Fără QSY în emisie.** Cât timp se emite (PTT-ul programului sau stația în emisie după server) frecvența, modul și split-ul nu se schimbă: programul o spune printr-un avertisment. Și serverul refuză (opțiunea «fără schimbări de frecvență în emisie» din IP-TRX-CTRL).

**Pregătirea serverului (o dată).**
1. Pe PC-ul stației instalează IP-TRX-CTRL (versiunea 0.3.6 sau mai nouă; încercată 0.5.4) și configurează-l ca **server** cu stație și audio.
2. În **Impostazioni › PORTE APERTE SUL ROUTER** (Setări › Porturi deschise pe router) alege două porturi fixe, **Controllo** (Control, TCP) și **Audio** (TCP și UDP), și apasă **Usa queste porte** (Folosește aceste porturi). Fără porturi fixe serverul alege altele noi la fiecare pornire și YA-CONTEST nu le-ar ști.
3. Din afara casei: redirecționează cele două porturi pe routerul stației spre PC-ul serverului (sau folosește un VPN). În rețeaua locală nu trebuie nimic.

**Conectarea YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Setări › Stație, keyer și audio › Conexiune): «IP-TRX-CTRL (server remoto)».
2. Fila **IP-TRX-CTRL**: adresa serverului (IP, nume sau adresă VPN), portul de control și portul audio.
3. **Abbinamento** (Asociere), o singură dată: pe server deschide «Abbina un nuovo client» (Asociază un client nou) și scrie în YA-CONTEST **numărul de 10 cifre** (valabil 10 minute), apoi **Abbina** (Asociază). Ca alternativă, **codul fix de 12 cifre** al serverului, dacă e activ (clienții asociați așa pornesc de obicei în **doar ascultare**: se activează pe server). Compară amprenta afișată (ex. «BA7E 5C3B AB82 5F24») cu cea a serverului, apoi **OK**.
4. Alege căștile și microfonul PC-ului și **Flusso a banda larga** (Flux de bandă largă).

Găsirea automată a serverului pe brokerii MQTT, ciclul porturilor și UPnP-ul clientului grafic IP-TRX-CTRL nu există în YA-CONTEST: adresa și porturile se scriu de mână.

**Flusso a banda larga: Automatico / Sempre / Mai.** (Flux de bandă largă: Automat / Mereu / Niciodată) Comenzile și audio în căști trec mereu; panadapterul (și un audio spre stație ceva mai bun, Opus 24 în loc de 16 kbit/s) doar dacă linia face față.
- **Automatico** (Automat, recomandat): la fiecare 2 secunde programul măsoară întârzierea (ping), jitterul și pierderea audio și cât din audio așteptat sosește. Dacă la două măsurători la rând pierderea depășește 3 %, jitterul 40 ms, întârzierea 400 ms sau sosește mai puțin de 85 % din audio, banda largă **se suspendă**: rămân doar comenzile și audio în căști. Revine după 10 secunde de linie bună (pierdere sub 1 %, jitter sub 20 ms, întârziere sub 250 ms); fiecare nouă suspendare dublează așteptarea (până la 2 minute), ca panadapterul să nu vină și să plece. Sunt aceleași praguri ca în IP-TRX-CTRL 0.6.0.
- **Sempre** (Mereu): panadapterul trece și cu linie proastă (poate lua bandă de la audio).
- **Mai** (Niciodată): doar comenzi și audio în căști (linii mobile lente, cu plată pe consum).

În **bara de jos** apare «Remoto: banda larga» (bandă largă) sau «Remoto: solo comandi e audio» (doar comenzi și audio, evidențiat), cu măsurătorile în indiciu; în panadapter, până sosește spectrul, motivul («banda larga sospesa, collegamento instabile»: bandă largă suspendată, legătură instabilă).

**Alți clienți.** Un server IP-TRX-CTRL lasă să emită un singur operator o dată. Dacă e deja cineva, YA-CONTEST primește «server occupato» (server ocupat) și reîncearcă singur la fiecare 30 de secunde, sau intră în **doar ascultare** (audio și stație, fără emisie). Dacă la stație emite operatorul local, serverul blochează emisia de la distanță câteva minute și o spune.

**Securitate.**
- Tot traficul (comenzi, audio, spectru) este criptat cu **AES-256-GCM**; fiecare sesiune are chei noi (schimb ECDH P-256 autentificat cu cheia asocierii: cine ar fura cheia n-ar putea decripta sesiunile înregistrate înainte).
- **Cheia asocierii** stă în setările YA-CONTEST (impostazioni.json și copiile lui `.buona` și `.illeggibile`), ca parolele stațiilor și ale serviciilor: nu da acele fișiere altora. Pentru a retrage accesul: pe server «togli l'accesso» (retrage accesul) acelui client, în YA-CONTEST «Dimentica» (Uită).
- Numerele și cheile nu ajung niciodată în jurnale: în `diagnosi/remoto.log` sunt doar stări și măsurători ale liniei.
- **Codul fix** al serverului e comod, dar mai puțin sigur decât numărul temporar: dă-l doar persoanelor de încredere. Serverul suspendă asocierile după prea multe coduri greșite.
- Porturile serverului deschise spre internet acceptă doar clienți asociați; cu un VPN nu trebuie deschise.
- CW-ul și PTT-ul le decide mereu serverul: timp maxim de emisie, protecție SWR (emisie blocată cu SWR mare, deblocare de pe server), operatorul local are prioritate.

### SDRplay la recepția CW și diversity

Ca în NBMODES-IC8TEM, un receptor SDRplay (RSP1A, RSPdx, RSPduo…) poate însoți stația la recepția CW. Este nevoie de API-ul SDRplay, care se instalează de pe site-ul SDRplay: nu este inclus în YA-CONTEST. Se activează din **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Setări › Stație, keyer și audio… › SDRplay la recepția CW), cu decodorul CW pornit.

- SDR-ul urmărește singur frecvența stației. Centrul lui stă la 25 kHz lângă semnal, astfel încât perturbația din centru să nu-l acopere.
- **LO lock** (implicit activ, ca butonul LO LOCK din SDRuno): centrul (LO) SDR-ului rămâne pe loc și se mută doar canalul; se recentrează doar când frecvența iese din banda recepționată. Dezactivat: se recentrează și când semnalul se apropie de centru.
- Din IQ se obține canalul CW, cu filtrul la fel de larg ca al stației și pe aceeași notă (pitch).
- **Diversity** activ: stația și SDR-ul lucrează împreună. Programul măsoară continuu întârzierea dintre cele două (placa de sunet față de USB) și o compensează; la fiecare 10 ms decodorul ascultă receptorul cu semnalul mai bun și comută în mai puțin de o cincime de secundă când unul dintre ele intră în fading. Pe rândul CW se vede cine recepționează, raportul semnal/zgomot al ambelor și întârzierea.
- Diversity dezactivat: decodorul ascultă doar SDR-ul.

> ℹ Notă: Diversity lucrează cu audio-ul stației de pe placa de sunet. Cu stațiile în rețea (audio LAN) se poate folosi doar SDR-ul.

**TCI și ExtIO.** Sursele I/Q ale panadapterului și ale skimmerelor sunt patru: SDRplay, IC-7610 (mai jos), TCI și ExtIO. Se aleg în **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Setări › Stație, keyer și audio… › Panadapter › Sursă I/Q).

- **TCI (SunSDR și compatibile)**: I/Q-ul vine de la ExpertSDR prin rețea, fără alte programe. Activează TCI în ExpertSDR, verifică **Indirizzo TCI** (Adresa TCI), apoi alege **TCI: ricevitore** (TCI: receptor; 0 = primul) și **TCI: larghezza dell'I/Q** (TCI: lățimea I/Q-ului; 48, 96, 192 sau 384 kHz). Centrul spectrului este cel din ExpertSDR; YA-CONTEST îl mută doar dacă frecvența stației iese din banda recepționată. Dacă legătura cade, reîncearcă singur.
- **ExtIO (DLL de Winrad/HDSDR, doar Windows)**: scrie în **ExtIO: DLL del ricevitore** (ExtIO: DLL-ul receptorului) calea DLL-ului furnizat de producător, pe 32 sau pe 64 de biți. DLL-ul nu este inclus în YA-CONTEST și rulează într-un program separat: dacă se blochează, logul merge mai departe. **ExtIO: finestra della DLL** (ExtIO: fereastra DLL-ului) arată comenzile lui (câștig, antenă, rată de eșantionare); setările lui se păstrează pentru data viitoare.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Vizualizare › Panadapter (SDRplay / IC-7610)…) deschide o fereastră separată (se poate muta pe alt ecran) cu spectrul (sus) și cascada (jos) întregii benzi recepționate de SDR (implicit 192 kHz), și în afara CW: dacă SDR-ul nu e deja pornit, pornește pentru panadapter. Fereastra se deschide numai când o alegi: dacă sursa aleasă lipsește, folosește spectrul stației sau, dacă nu există, audio-ul ei.

- scala de sus este în frecvența adevărată, și cu transverterele (al stației sau al SDR-ului);
- **linia portocalie** este frecvența stației; sub mouse o linie punctată arată frecvența punctului;
- **clic** pe un semnal: stația trece pe acea frecvență (cu transverterul stației, pe FI corectă);
- **zoom**: meniul de lățime (**tot**, 100, 50, 20, 10, 5 sau **3 kHz**) îngustează spectrul în jurul frecvenței stației; și cu **+ / −** sau **Ctrl + rotiță**. Sub circa 30 kHz, cu un SDR sau cu I/Q-ul IC-7610, spectrul se recalculează mai fin și două stații CW la 50 Hz se văd separat; cu un spectru deja calculat de stație se mărește doar desenul. Vederea urmărește stația, iar lățimea aleasă rămâne;
- **rotița**: dinamica scalei (de la 20 la 100 dB); **Shift + rotița**: nivelul de bază;
- cu **LO lock** activ fereastra rămâne pe loc cât timp stația se mută în interiorul benzii recepționate; se mută doar când frecvența iese din margini.

**Split din panadapter.** **Clic dreapta** pe un punct al spectrului: stația transmite pe acea frecvență și rămâne în recepție acolo unde este (split cu VFO B, prin Hamlib sau rigctld). Frecvența de transmisie este **linia roșie punctată** (cu «TX» și frecvența jos și în bara de sus). Pentru a opri split-ul: **clic dreapta pe linia roșie** sau butonul **Split off**. Dacă transmisia în segmentele balizelor este blocată (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Setări › Stație, keyer și audio… › Transverter › Balize)), split-ul în acele segmente este refuzat cu un avertisment; în split, blocarea balizelor verifică frecvența de transmisie, nu pe cea de recepție. Fără split în timpul transmisiei.

**Spoturi pe spectru.** Spoturile din cluster apar deasupra spectrului pe frecvența lor, ca în band map: indicativul colorat după stare (multiplicator, dublură tăiată, nou), etichete așezate pe mai multe rânduri ca să nu se suprapună (cele care nu găsesc loc rămân o liniuță pe frecvență). **Clic pe indicativ** = QSY, indicativul în câmp și S&P, ca în band map; mouse-ul deasupra etichetei arată cine l-a spotat și comentariul. Caseta **Spot** din bară le ascunde.

**Concursuri VHF: chat ON4KST și cluster.** Cu modulul **YA-CONTEST-VHF** deschis și conectat la chatul ON4KST, mesajele care conțin o frecvență din banda concursului («QRV 144.300», «cq 144,050 cw», «144300», și prescurtarea «.370», valabilă în banda curentă) ajung la panadapter: stația apare pe spectru cu eticheta **violet** și un chenar. În concursurile VHF (benzi de la 50 MHz în sus), în dreapta există o **coloană** cu mesajele ON4KST cu frecvență (marcate KST) și spoturile din cluster ale benzii, cele mai recente sus; un clic pe un rând = QSY și indicativul în câmp. Caseta **Elenco** (Listă) o arată sau o ascunde. Dacă nu vrei ca textul din chat să mute stațiile, în setările modulului VHF oprește **Recunoaște frecvențele anunțate în mesaje**.

**Viteză, medie și culori.** În bara panadapterului și în **Impostazioni › Radio, keyer e audio… › Panadapter** (Setări › Stație, keyer și audio… › Panadapter):

- **righe/s** (rânduri/s): viteza cascadei (de la 2 la 40 de rânduri pe secundă);
- **media** (medie): media spectrului pe aproximativ N rânduri (1 = deloc): o linie mai liniștită face semnalele slabe mai vizibile;
- **colori** (culorile) cascadei: **blu notte** (albastru de noapte) (implicit) și **NBMODES default**, aceleași ca în NBMODES-IC8TEM, apoi clasică, foc, nuanțe de gri, fosfor, curcubeu; linia spectrului este verde ca în NBMODES-IC8TEM.
- **scala fissa** (scală fixă) (nu se adaptează singură): **nivelul de bază** (dB) este culoarea cea mai închisă a cascadei și fundul spectrului, **dinamica** (dB) merge de la nivelul de bază la culoarea cea mai deschisă. **base − / base +** (sau **Shift + rotița**) mută nivelul de bază, **rotița** schimbă dinamica; **base = rumore** (bază = zgomot) pune o dată nivelul de bază chiar sub zgomotul de acum, apoi rămâne fix. Caseta **Auto** (implicit oprită) face nivelul de bază să urmeze zgomotul. Nivelul și dinamica rămân salvate.

La deschidere cascada se umple de sus: dedesubt este culoarea cea mai joasă a paletei până când istoricul ajunge jos. Cu caseta **Mereu vizibil** panadapterul se redeschide singur odată cu programul, în același loc, și rămâne deasupra ferestrei principale. **Vizualizare › Log sus și spectru jos** așază cele două ferestre una deasupra celeilalte pe tot ecranul (e nevoie de un ecran înalt de cel puțin 1000 de puncte).

**Skimmer CW.** În HF și în VHF, în concursurile care au CW și cu oricare dintre cele patru surse I/Q, cât timp SDR-ul recepționează (panadapter deschis sau recepție CW din SDR), YA-CONTEST decodează singur CW-ul din toată banda recepționată: găsește purtătoarele înguste de deasupra zgomotului (cele mai puternice întâi, până la 24 deodată implicit), decodează fiecare cu decodorul clasic și extrage indicativele. **În VHF nu e nevoie să cheme CQ:** sunt semnalate și indicativele citite în timpul unei legături, chiar dacă, cu antena rotită în altă parte, auzi doar unul dintre cei doi. Astfel poți roti antena și încerca să lucrezi unul dintre ei. În HF cine răspunde altei stații nu intră în band map. Alegerea este în **Filtri › Skimmer: anche chi è in QSO** (Filtre › Skimmer: și cine este în QSO; capitolul 11). Cine cheamă are rombul **plin** și scrisul «CQ»; cine este în legătură are rombul **gol** și «in QSO» (în QSO) (nu se știe mereu care dintre cei doi emite: «IK1ABC 599012» o spune corespondentul lui IK1ABC). Fiecare indicativ este **verificat**: dacă este cunoscut (MASTER.SCP, arhivele de locatoare, log, band map, chatul ON4KST), intră imediat; dacă este necunoscut, intră numai dacă a fost citit de două ori sau cheamă CQ și poartă «?» până când este auzit din nou după mai mult de un minut. Copiile greșite ale unei stații deja verificate pe aceeași frecvență se elimină. Locatorul transmis imediat după merge alături (SKM JN45). Spoturile skimmerului au un **romb albastru deschis** (plin sau gol) în fața indicativului și «SKM» cu viteza în dreapta; în panadapter eticheta are un chenar punctat, iar în coloana laterală sigla SKM. Frecvența este cea reală a purtătoarei (cu transverterele). Indicativele care se termină în **/B** sunt **balize**, la fel toate decodările din segmentele balizelor (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): în **chihlimbariu**, cursiv, cu scrisul «beacon»; nu sunt nici noi, nici multiplicatori, Ctrl+Sus/Jos le sare, iar clicul doar duce stația să le asculte, fără indicativ în câmp. La fel este pentru balizele care vin din cluster: se recunosc după /B, după segment sau după cuvântul «beacon» din comentariu. Dacă este oprit, **pornește singur** când pe spectru se văd semnale CW (**Skimmer CW automat** în setări); dacă îl oprești manual, rămâne oprit până la următoarea pornire. Caseta **Skimmer CW** din bara panadapterului îl pornește sau îl oprește (alături: canale deschise și indicative găsite); în **Impostazioni › Radio, keyer e audio… › Panadapter** (Setări › Stație, keyer și audio… › Panadapter) se află și numărul de **canale** și **SNR-ul minim** (10 dB implicit, măsurat în canalul de aproximativ 100 Hz). Decodarea face față bine semnalelor de la aproximativ 6 dB peste zgomot în 500 Hz; sub acest nivel, sau cu QSB puternic și manipulare manuală neregulată, poate pierde caractere sau le poate greși: un indicativ cu «?» în band map este poate greșit (nu este în MASTER.SCP, dar unul asemănător este).

**Voci în SSB.** Cu panadapterul deschis, în concursurile care au SSB, programul recunoaște din spectru unde vorbește cineva, fără să asculte vocea, și pune **SSB?** în band map pe acea frecvență. Dacă lățimea ocupată ajunge la 1500 Hz, frecvența este atribuită SSB-ului: semnul devine **SSB**, cu lățimea alături, iar pe spectru se vede porțiunea ocupată. Un clic (sau Ctrl+↑/↓) duce stația acolo, fără să scrie nimic în câmp. Semnul nu spune cine este. La cel mult 500 Hz de o stație deja lucrată în S&P și văzută acum mai puțin de jumătate de oră devine gri, «forse IK2ABC» (poate IK2ABC): Ctrl+↑/↓ îl sare, un clic merge oricum acolo, pentru că poate fi alta. Griul se oprește din meniul **Filtre**. Dispare la 20 de secunde după ultima voce și revine dacă cineva vorbește din nou. Se oprește din **Filtre › Semnalează vocile văzute pe panadapter (SSB?)**; secundele se schimbă în **Setări › Rețea… › Band map**. Sunt necesare semnale cu circa 6–10 dB peste zgomot și un spectru larg de cel puțin 12 kHz; frecvența este corectă cu o abatere de circa 100–200 Hz. Funcționează și din panadapterul modulului VHF.

**Skimmer RTTY.** Cu aceleași patru surse, în concursurile care au RTTY, găsește perechile de tonuri la 170 Hz distanță și decodează până la 8 stații deodată la 45,45 Bd. Indicativele merg în band map cu aceleași reguli ca la skimmerul CW și cu comentariul «RTTY». Frecvența spotului este cea a **mark**-ului: cu un clic stația ajunge la locul potrivit atât în FSK, cât și în AFSK pe LSB. Se pornește și se oprește separat, cu caseta **Skimmer RTTY**, din bara panadapterului sau din setări.

**Spectrul stației cu Kenwood și Yaesu.** Cu sursa «Spettro della radio» (Spectrul stației), panadapterul arată spectrul stației și la aceste modele. CAT-ul funcționează în continuare ca înainte.

- **Kenwood TS-890S și TS-990S în rețea**: ajunge conexiunea LAN. Este calea cea mai rapidă.
- **Kenwood TS-890S și TS-990S prin USB**: sunt necesare porta condivisa (ponte interno) (port partajat, punte internă) și 115200 baud, în stație și în setări. TS-890S trimite circa o linie pe secundă: e suficient pentru a urmări banda, nu și pentru skimmer. Pe stație, afișarea spectrului trebuie să fie pornită; pe TS-890S oprește EXPAND.
- **Yaesu FT-710**: spectrul iese pe același cablu USB, dar sunt necesare bibliotecile **D2XX** și **LibFT4222** de la FTDI. Le descarci de pe site-ul FTDI (nu sunt incluse în YA-CONTEST) și scrii folderul în **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: biblioteci FTDI). În stație pune **SCU-LAN10** pe ON (OPERATION SETTING › GENERAL), oprește-o, pornește-o din nou, apoi scoate și reconectează cablul USB. Sosesc circa 11 linii pe secundă.
- **Yaesu FTDX10 și FTDX101**: pe cablul USB spectrul nu iese. E nevoie de un adaptor la mufa ACC din spate, cum este cel din proiectul Yaesu_ACC_Spectrum al lui MM5AGM. Alege portul lui în **Yaesu: porta dell'adattatore** (Yaesu: portul adaptorului): este diferit de cel pentru CAT. Sosesc 25 de linii pe secundă; la FTDX101 se vede receptorul Main.
- **Yaesu FTX-1 și FT-991**, **Kenwood TS-590**: nu trimit spectrul la PC. Unitatea de rețea SCU-LAN10 nu este gestionată.

> ⚠ Atenție: aceste surse au fost încercate cu stații simulate și, pentru Yaesu, cu înregistrări de la stații reale, încă nu cu o stație conectată. Verifică dacă un semnal de frecvență cunoscută apare la locul corect.

**Skimmer CW dallo scopio (beta)** (Skimmer CW din spectrul stației, beta). Pentru stațiile care arată spectrul, dar nu permit să-l asculți, cum este IC-7300. Fără SDR, citește CW-ul din liniile spectrului stației: Icom cu spectrul prin USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom în rețea, IP-TRX-CTRL sau stațiile Kenwood și Yaesu enumerate mai sus. Alege sursa «Spettro della radio» (Spectrul stației): skimmerul pornește singur când spectrul este mai lat de 3 kHz și se oprește cu caseta **Skimmer CW dallo scopio (beta)**. La stațiile Icom prin USB sunt necesare portul partajat (puntea internă), 115200 baud și, în stație, **CI-V USB Port** pe «Unlink from [REMOTE]». Cu DeepCW viteza maximă care poate fi citită este de circa un cuvânt pe minut pentru fiecare linie pe secundă (cu 25 de linii, circa 25 de cuvinte pe minut); cu decodorul clasic, singurul pe Windows 7, cam jumătate. Lângă casetă apar liniile pe secundă care sosesc și viteza maximă.

**SDR pe ieșirea IF a stației.** Unele stații au o ieșire IF pentru un SDR: Elecraft K3 pe 8215 kHz. Alege ca sursă SDRplay sau ExtIO, bifează **SDR sulla presa IF della radio** (SDR pe ieșirea IF a stației) și scrie frecvența în **IF della radio (kHz)** (IF a stației, kHz). SDR-ul rămâne fix pe IF și când faci QSY: programul este cel care calculează frecvențele reale. Un clic pe spectru mută stația cu diferența corectă, iar spoturile skimmerelor au frecvența reală de emisie a stațiilor.

- **Verso dello spettro sulla IF** (Sensul spectrului pe IF): dacă o stație aflată mai sus de frecvența stației tale apare mai jos, alege sensul opus;
- **Tara qui** (Calibrează aici): stația deplasează puțin IF în funcție de mod și de filtru. Acordează bine o stație puternică (în SSB și RTTY o purtătoare, la bătaie zero) și apasă **Tara qui** în bara panadapterului: programul măsoară diferența și o salvează pentru acel mod. Corecțiile se pot scrie și manual în setări.

**IF de 12 kHz la Icom (beta).** IC-7300, IC-7300MK2, IC-705 și IC-9700 pot trimite pe cablul USB o IF de 12 kHz în locul audio-ului. Cu sursa «IF 12 kHz di una Icom sul cavo USB» (IF 12 kHz a unui Icom pe cablul USB) se văd și se decodează circa 10 kHz în jurul frecvenței stației. Această ieșire vine după filtru, care în CW este îngust: de aceea stația recepționează în **AM** și revine în **CW** la fiecare mesaj, apoi din nou în AM. Mesajul pleacă deci cu o mică întârziere. CW-ul se ascultă în căștile PC-ului, nu din stație. La ieșirea din CW sau la închiderea panadapterului stația revine cum era.

**IF se aprinde și se stinge odată cu modul.** Când treci în CW, programul citește din radio dacă ieșirea USB este deja pe IF și o schimbă doar dacă e nevoie. Când ieși din CW, o readuce pe audio (AF) și verifică dacă radioul a făcut-o. Revenind în CW, IF se reaprinde singură. Dacă programul s-a închis greșit și radioul a rămas în AM, la următoarea pornire îl readuce în CW și anunță. Cu **Icom IF 12 kHz: anche in RTTY (beta)** toate acestea sunt valabile și pentru RTTY.

**Cine te cheamă în split.** În HF, în RUN și cu split-ul pornit, coloana **Elenco** a panadapterului arată cine te cheamă: indicativ, frecvență și tărie. Întâi multiplicatorii și cei noi; cei deja lucrați sunt gri, la sfârșit. Cu un clic asculți acolo și indicativul intră în câmp; emisia rămâne unde este. Skimmerul trebuie să fie pornit.

**Audio-ul stației.** Arată doar cei circa 3 kHz ai filtrului. Este soluția de rezervă când lipsește tot restul; acolo lucrează skimmerul audio (capitolul 7).

**Dacă sursa aleasă lipsește sau se oprește**, panadapterul trece singur la soluția de rezervă. Când sursa revine, programul anunță și oprește panadapterul: apasă **Riapri con…** (Redeschide cu…) în bară când îți convine.

> ⚠ Atenție: ieșirea IF și IF de 12 kHz au fost încercate numai cu semnale și stații simulate. La prima probă verifică dacă o stație cu frecvență cunoscută apare la locul corect.

La închiderea ferestrei SDR-ul se oprește, dacă nu e necesar pentru CW.

### IC-7610: I/Q prin portul USB 3 pentru panadapter și skimmer

IC-7610 are pe spate o mufă **USB 3** care trimite I/Q-ul receptorului: 1,92 milioane de eșantioane pe secundă, adică circa **±960 kHz** în jurul frecvenței stației. YA-CONTEST o poate folosi în locul unui SDRplay ca sursă pentru **panadapter** și pentru **skimmerele CW și RTTY**: același spectru, cascadă, etichete ale spoturilor, clic = QSY, buton dreapta = split, zoom. În HF se vede aproape o bandă întreagă; în VHF, cu stația pe FI-ul unui transverter, scala arată frecvențele reale (144 MHz, nu 28 MHz) datorită transverterului stației (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…**, Setări › Stație, keyer și audio… › Transverter › Tabel pe benzi…). Skimmerele cu IC-7610 lucrează pe circa ±200 kHz în jurul frecvenței stației (I/Q-ul lor e redus la 480 kS/s ca să nu încarce PC-ul). Canalul CW în diversity rămâne doar al SDRplay.

**Ce trebuie.**

- **Driverul D3XX de la FTDI** (mufa USB 3 a IC-7610 este un cip FTDI FT60x, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Îl instalează utilizatorul de pe site-ul FTDI (pagina «D3XX drivers»): pe Windows FTD3XX.dll, pe Linux libftd3xx.so, pe macOS libftd3xx.dylib. **Nu este inclus în YA-CONTEST** și programul îl încarcă doar dacă există; fără el, panadapterul IC-7610 spune că lipsește, iar restul programului funcționează ca de obicei. Icom distribuie driverul și în pachetul său I/Q pentru HDSDR (de verificat cu versiunea instalată).
- Un **cablu USB 3 bun** conectat **direct** la PC, fără hub. Dacă dispozitivul dispare după un timp, reconectează cablul sau oprește și repornește stația.
- CAT-ul stației conectat ca de obicei (USB 2, LAN sau COM): centrul spectrului este frecvența citită prin CAT.
- Niciun alt program (HDSDR sau similare) nu trebuie să țină deschis portul I/Q în același timp.

**Setări** (**Impostazioni › Radio, keyer e audio… › Panadapter**):

- **Sorgente I/Q** (Sursă I/Q): alege **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: biblioteca D3XX): gol = caută biblioteca în căile standard; altfel fișierul (ex. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) sau dosarul care o conține. Alături scrie dacă biblioteca a fost găsită;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: deplasarea centrului) și **IC-7610: spettro invertito** (IC-7610: spectru inversat): vezi mai jos.

La deschiderea panadapterului, YA-CONTEST deschide mufa USB 3, pornește ieșirea I/Q a stației (comanda CI-V 1A 0B 01) și o oprește întotdeauna la închidere (1A 0B 00), și când se iese din program. Dacă stația lipsește sau cablul se desprinde, panadapterul o scrie și reîncearcă singur la fiecare 3 secunde. Când stația schimbă frecvența, centrul spectrului o urmează și cascada alunecă lateral în loc să o ia de la capăt.

**De verificat la prima probă cu stația.** Două lucruri nu s-au putut testa fără un IC-7610:

1. **Unde e centrul.** YA-CONTEST consideră centrul I/Q-ului frecvența stației citită prin CAT (VFO MAIN). Acordează un semnal cunoscut (un beacon, o purtătoare de calibrator, o stație în CW la bătăi zero) și uită-te dacă linia portocalie a stației cade pe semnal. Dacă semnalul apare deplasat cu o cantitate fixă, scrie diferența în **spostamento del centro (Hz)** (pozitivă dacă centrul I/Q este peste frecvența stației). Verifică și dacă I/Q-ul urmează receptorul MAIN sau SUB și frecvența afișată de stație (de exemplu în CW sau cu RIT); dacă urmează SUB, ține frecvența de lucru pe MAIN.
2. **Spectru inversat.** Urcă frecvența stației cu câțiva kHz: semnalele de pe spectru trebuie să se deplaseze spre stânga. Sau pune stația cu câțiva kHz sub un semnal cunoscut: trebuie să apară în dreapta liniei portocalii. Dacă e invers, bifează **spettro invertito**.

**Linux: permisiuni pe dispozitivul USB.** Fără permisiuni IC-7610 apare, dar nu se deschide (panadapterul o spune). Creează ca administrator fișierul `/etc/udev/rules.d/60-ic7610.rules` cu un rând care dă acces grupului utilizatorului tău, nu tuturor (fără `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Apoi `sudo udevadm control --reload-rules && sudo udevadm trigger`, verifică că ești în grup (`groups`; dacă lipsește: `sudo usermod -aG plugdev $USER` și o nouă autentificare) și reconectează cablul. În locul lui `plugdev` poți folosi un grup dedicat din care face parte doar utilizatorul tău.

> ℹ Notă: Protocolul mufei USB 3 (comenzi CI-V pe canalul 0x02, răspunsuri pe 0x82, I/Q pe 16 biți pe 0x84) este cel documentat de ic7610ftdi al lui Christoph Berg DF7CB (licență MIT). Cu YA_FAKE_IC7610=1 în mediu, panadapterul IC-7610 folosește o stație simulată, pentru a încerca interfața fără stație.

### Transverter

În **Impostazioni › Radio, keyer e audio… › Transverter** (Setări › Stație, keyer și audio… › Transverter):

- **Tabella per banda…** (Tabel pe benzi…): spune pe ce benzi stația lucrează cu transverterul și cu ce oscilator (mai jos). Stația lucrează pe frecvența intermediară (de ex. 28 MHz) și transverterul duce în bandă (de ex. 144 MHz cu oscilator pe 116 MHz). Programul afișează, înregistrează și trimite în cluster frecvența adevărată; când schimbi frecvența (bandmap, câmpul indicativului, macro-uri) stația primește frecvența intermediară corectă.
- **SDR sulla IF della radio** (SDR pe FI a stației) (implicit activ): SDR-ul conectat pe frecvența intermediară a transverterului stației face aceeași scădere, RF − oscilator: cu 144,350 MHz și oscilator de 116 MHz SDR-ul merge pe 28,350 MHz, nu pe 144,350.
- **Sull'SDR** (Pe SDR): un SDR care recepționează în spatele propriului transverter (are prioritate față de bifa de mai sus).
- **Oscillatore sopra** (Oscilator deasupra): pentru transverterele la care frecvența adevărată este oscilator minus FI. În tabelul pe benzi este caseta **sopra** (deasupra).

### Tabel pe benzi: transverter, amplificator și PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Setări › Stație, keyer și audio… › Transverter › Tabel pe benzi…) are câte un rând pentru fiecare bandă. La schimbarea benzii se aplică singur rândul potrivit. O bandă pe care nu o atingi lucrează ca de obicei: stație directă, amplificator și timpi PTT generali.

| Coloană | Ce face |
|---|---|
| Radio (Stație) | directă, sau cu transverterul |
| Oscillatore (MHz) (Oscilator) | oscilatorul transverterului acelei benzi (ex. 116 pentru 144 MHz de la 28 MHz) |
| sopra (deasupra) | oscilatorul este deasupra: frecvența adevărată este oscilator minus FI |
| ampli | nebifată = pe acea bandă amplificatorul nu lucrează |
| W max | puterea maximă de la stație: un memento când ajungi pe bandă, din program sau de pe panoul stației, și la conectare. Programul nu o reglează |
| ritardo PTT (ms), coda PTT (ms) (întârziere PTT, coadă PTT) | goale = cele generale |
| preampl. sul palo (preampl. pe pilon) | PTT-ul rămâne închis cel puțin cât **Ritardo minimo col preamplificatore** (Întârziere minimă cu preamplificatorul) înainte de semnal |

**Ritardo minimo col preamplificatore** (Întârziere minimă cu preamplificatorul) este sus în aceeași fereastră: implicit 200 ms, de la 50 la 1000. Este valabilă pentru CW, voce, RTTY și moduri digitale. Dacă, cu acel oscilator, stația ar trebui să meargă pe o frecvență imposibilă, programul o spune, nu transmite și nu schimbă nimic: frecvența, modul și indicativul rămân cele dinainte. Este valabil și pentru spoturi, sked-uri și QSO-urile «Da finire» (De terminat).

**Două benzi cu aceeași frecvență intermediară** (de exemplu 432 cu oscilator 404 și 1296 cu 1268, amândouă de la 28 MHz): trecând de la una la alta stația rămâne pe loc, dar amplificatorul și dispozitivul SO2R urmează banda adevărată. Dacă amplificatorul trebuie să treacă în STBY, antenele și transverterele comandate de dispozitivul SO2R se schimbă doar după confirmare. Dacă confirmarea nu sosește, citești «L'amplificatore non conferma lo STBY: antenne e transverter (SO2R) restano sulla banda di prima. Non trasmettere» (Amplificatorul nu confirmă STBY: antenele și transverterul (SO2R) rămân pe banda dinainte. Nu emite).

### Balize (beacon)

În **Impostazioni › Radio, keyer e audio…** (Setări › Stație, keyer și audio…) bifa **Beacon** (Baliză) (implicit activă) blochează emisia în segmentele balizelor: 144,400–144,500, 432,400–432,490 și 1296,800–1296,994 MHz (frecvența adevărată, și cu transverterul). Se poate merge acolo pentru ascultare, ca verificare a frecvenței; dacă încerci să emiți (macro-uri, CW, voce, TUNE) apare un avertisment și stația nu trece pe emisie.

### PTT și întârzieri

| PTT | Cum |
|---|---|
| cat | comandă CAT către stație |
| dtr / rts | linia din **Porta PTT** (Port PTT); gol = portul CW-ului dacă CW-ul este pe DTR/RTS (ex. DTR = CW, RTS = PTT), altfel portul CAT |
| vox | nicio comandă din program |

| Întârziere | Implicit | Ce face |
|---|---|---|
| Ritardo PTT → CW (Întârziere PTT → CW) | 50 ms | așteptarea dintre PTT și primul semn CW (stația și releul amplificatorului) |
| Ritardo PTT → RTTY (Întârziere PTT → RTTY) | 150 ms | tonul mark (AFSK) sau PTT închis pe mark (FSK) înaintea primului caracter |
| Ritardo PTT → voce (Întârziere PTT → voce) | 100 ms | în fereastra macro-urilor; se numără partea pe care PTT-ul nu a așteptat-o deja |
| Coda del PTT (Coada PTT) | 30 ms | PTT-ul rămâne închis după sfârșitul mesajului |

Întârzierea și coada se pot schimba bandă cu bandă în **Tabella per banda…** (Tabel pe benzi…); unde există preamplificatorul pe pilon, întârzierea nu coboară sub minimul ales.

**PTT neeliberat.** Radiofrecvența din cablul USB sau CAT-ul care cade în timp ce emiți poate lăsa stația în emisie. Dacă programul cere revenirea la recepție și nu primește confirmare, lângă frecvență apare cu roșu **«PTT non rilasciato: controlla la radio»** (PTT neeliberat: verifică stația), iar comanda se repetă în fiecare secundă până când stația răspunde; **Esc** reîncearcă imediat. Textul dispare singur. Dacă se întâmplă des, pune ferite pe cabluri.

**Timp maxim de emisie** (implicit 120 de secunde, capitolul 15): dacă un mesaj sau PTT-ul comandat de program rămâne în aer mai mult, emisia se oprește, inclusiv CQ-ul automat; un avertisment vine cu 10 secunde înainte. Numărătoarea reîncepe la fiecare mesaj și la fiecare caracter scris în direct. Microfonul și manipulatorul stației nu sunt atinse.

**Supraveghetorul.** Împreună cu programul pornește un al doilea proces YA-CONTEST, fără fereastră. Dacă programul se închide pe neașteptate sau este închis forțat în timp ce emite, supraveghetorul readuce imediat stația la recepție; dacă programul rămâne blocat, o face după 5 secunde. La recepție nu face nimic și se închide odată cu programul. Cu un port serial și programul blocat complet poate acționa doar după ce îl închizi din Managerul de activități. Cu IP-TRX-CTRL se ocupă serverul.

> ⚠ Atenție: Aceste protecții nu au fost încercate cu stații reale și nu pot face nimic dacă stația nu mai ascultă PC-ul: ține la îndemână întrerupătorul stației sau al amplificatorului.

### TUNE

Butonul **TUNE** emite o purtătoare timp de secundele din **TUNE (secondi)** (TUNE, secunde; implicit 5, de la 1 la 60). Apasă din nou TUNE, sau Esc, pentru a opri. În timpul unui mesaj TUNE nu pornește; un macro CW pe DTR/RTS apăsat în timpul TUNE pleacă la sfârșit.

| Mod | Ce emite |
|---|---|
| CW, SSB | stația trece în CW cu cheia apăsată; cu keyerul audio un ton continuu la pitch-ul CW, stația rămâne în SSB |
| doar CW prin CAT | purtătoare fixă în RTTY, pe mark, cu PTT |
| RTTY | în AFSK doar tonul mark; în FSK PTT închis cu linia în repaus pe mark |

La sfârșitul acordului stația revine în modul dinainte.

### Amplificatoare

Secțiunea **Amplificatore** (Amplificator) din fereastra stației:

| Model | Conexiune |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM seria S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, sau rețea |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, sau rețea |
| FlexRadio PowerGenius XL | rețea |

Starea apare în bara de jos: OPER/STBY/TX, banda, puterea, SWR, temperatura și o eventuală defecțiune (cu ⚠, în culoarea de alarmă). **Clic** pe stare: OPER/STBY. **Ctrl+clic**: resetarea alarmelor. Cu **Banda automatica** (Bandă automată) amplificatorul urmează banda stației, niciodată în timpul emisiei. Cu un SPE Expert, **clic dreapta** îi deschide panoul.

**Pannello SPE Expert** (Panou SPE Expert; Impostazioni › Pannello SPE Expert…, Setări › Panou SPE Expert…): OPER, STBY, TUNE, antena, intrarea, puterea L/M/H, lumina afișajului, oprirea și instrumentele: puterea, SWR la antenă și înainte de ATU, tensiunea, curentul, temperaturile. În emisie sunt valabile doar STBY și lumina; TUNE doar în STBY. Dacă amplificatorul nu arată efectul unei taste, programul o spune și nu o repetă: uită-te la afișaj. Cu Taurus 1.0K există doar OPER/STBY, lumina și instrumentele. Se elimină cu **Pannello SPE Expert** (Panou SPE Expert) din secțiunea Amplificatore (Amplificator).

**Accendi…** (Pornește…) pornește Expert-ul de la PC doar cu cablul USB, după o confirmare. Nu prin rețea, nu cu RS-232, nu cu Expert 1K-FA și nici cu Taurus 1.0K.

> ⚠ Atenție: Pornirea de la PC nu a fost încercată niciodată pe un amplificator real.

> ⚠ Atenție: Protocoalele amplificatoarelor au fost testate cu simulatoare construite pe baza documentației oficiale, nu pe un amplificator real. Detalii în `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Benzile amplificatorului

Amplificatorul lucrează doar pe benzile **admise**: cele pe care le acoperă modelul, minus cele pe care le excluzi în **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Setări › Stație, keyer și audio… › Amplificator › Benzi excluse pentru amplificator) (de exemplu 6 m fără antenă, sau 60 m dacă nu vrei amplificatorul acolo: la Italab 60 m trece prin filtrul de 40 m și este alegerea ta). Și o bandă fără bifa **ampli** în **Tabella per banda…** (Tabel pe benzi…) este exclusă.

| Model | Benzi acoperite |
|---|---|
| ACOM seria S, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, inclusiv 60 m |
| ACOM 2000A | 160–10 m, fără 60 și 6 m |
| PowerGenius XL | 160–6 m, fără 60 m |

Când stația trece pe o bandă neadmisă, conform **Fuori dalle bande ammesse** (În afara benzilor admise):

- **STBY automatico** (STBY automat) (implicit): amplificatorul trece în STBY și se emite fără el; nicio comandă de bandă spre acea bandă. Înainte de fiecare emisie a programului (CW, RTTY, voce, tastatură CW) programul așteaptă ca amplificatorul să confirme STBY: dacă nu-l confirmă într-o secundă, nu emite. Și pe o bandă admisă așteaptă până la o secundă ca amplificatorul să confirme banda: dacă nu o confirmă, îl pune în STBY și emite doar cu stația.
- **Blocca la trasmissione del programma** (Blochează emisia programului): niciun PTT până nu revii pe o bandă admisă.
- **Solo avviso** (Doar avertisment).

Cu **Rimetti OPER** (Repune OPER) amplificatorul revine singur în OPER la întoarcerea pe o bandă admisă, dar doar dacă STBY a fost pus de program, fără alarme și după ce amplificatorul a confirmat banda corectă. Niciodată comenzi de bandă, STBY sau OPER în timpul emisiei. O schimbare de bandă sau un STBY cerut în timpul emisiei pleacă imediat ce se revine la recepție.

Benzile concursului **nu blochează niciodată** amplificatorul: în afara concursului se lucrează și pentru diplome, inclusiv WARC și 60 m. Cu **Avvisa quando la banda non è del contest aperto** (Avertizează când banda nu este a concursului deschis) apare doar un avertisment.

> ⚠ Atenție: Programul controlează doar emisiile care trec prin el. PTT-ul cu pedală, VOX-ul sau manipulatorul conectat la stație, și amplificatoarele care urmăresc singure stația (CAT, BCD, Flex), scapă controlului: programul poate doar să pună amplificatorul în STBY. După o schimbare de bandă așteaptă să citești STBY înainte de a apăsa PTT-ul. Pentru o blocare sigură e nevoie de hardware (de exemplu linia INHIBIT a KPA500 și KPA1500).

#### ACOM 2000A: încălzire, înaltă tensiune și «non risponde» (nu răspunde)

La pornire tuburile lui 2000A se încălzesc **2 minute și jumătate** (manualul ACOM, par. 4.1; mai puțin dacă îl repornești în cel mult un minut de la oprire). În acest timp amplificatorul rămâne în STBY și se emite doar cu stația.

- În bara de jos apare **RISCALDAMENTO 2:13** (încălzire) cu numărătoarea inversă. Numărătoarea pornește de la mesajul «accensione eseguita» (pornire efectuată) al amplificatorului sau de la impulsul de pornire trimis de program.
- **OPER rămâne blocat** până când amplificatorul confirmă înalta tensiune: mesajul «HV ON», trecerea în OPERATE sau măsurarea înaltei tensiuni peste 1000 V. Dacă numărătoarea ajunge la zero fără confirmare, bara arată **RISCALDAMENTO: attesa alta tensione** (încălzire: așteptare înaltă tensiune) și OPER rămâne blocat. Clicul pe OPER arată motivul.
- Dacă programul se conectează la un 2000A deja pornit, înalta tensiune sosește în câteva secunde din măsurători (perechea «pl» în măsurătorile implicite). Până sosește, bara arată **HV non confermata** (HV neconfirmată).
- După oprire (comandă sau butonul telecomenzii) apare **RAFFREDDAMENTO** (răcire) cu minutele trecute: ventilatoarele merg până când amplificatorul se oprește singur.

**Amplificatore non risponde: è acceso?** (Amplificatorul nu răspunde: e pornit?) Dacă amplificatorul (ACOM S sau 2000A) nu trimite nimic 5 secunde, apare acest avertisment. Dacă programul știe să-l pornească (liniile DTR/RTS, implicit amândouă), avertismentul are butonul **Accendi** (Pornește): trimite impulsul pe liniile DTR/RTS ale portului (3 secunde pentru 2000A, 1 pentru seria S). Protocolul lui 2000A nu are o comandă de pornire: e nevoie de cablul care duce DTR/RTS la intrarea de pornire. Cât timp amplificatorul tace, și **clicul pe starea** amplificatorului îl pornește în loc să facă OPER/STBY. După o oprire comandată avertismentul nu apare, dar clicul pentru pornire rămâne.

**Mesajele de eroare ale lui 2000A.** Amplificatorul trimite erorile ca număr (Exx) și parametru. Nici protocolul, nici manualul oficial nu spun cărui text îi corespunde fiecare număr, așa că bara arată «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Eroare Exx, parametrul yy: mesajul e pe afișajul telecomenzii ACOM). Textul adevărat e pe afișaj. Mai jos, mesajele din tabelul 8-1 al manualului ACOM 2000A (iulie 2020), traduse, cu remediul recomandat. Avertismentele V1–V4 (scoate excitația, excitație prea mare, date utilizator pierdute, avertisment baterie) au deja numele lor.

| Mesaj pe afișaj | În română | Ce faci |
|---|---|---|
| ADC - OVERFLOW | convertor A/D peste scală | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | defect al unității de control al antenei | verifică cablul dintre mufa INTERFACE și unitatea de antenă |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | releu de antenă închis (sau deschis) când n-ar trebui | CTR |
| ARC FAULT | descărcare (arc) | reîncearcă; verifică cablul, comutatorul, antena și pământarea (contacte slăbite, izolație) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | protecție automată: excitație scoasă | excitația nu a fost scoasă în 10 s după «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | defect al comutatorului de bandă | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | defect sau tensiune de polarizare prea mică | SP5; CTR |
| CAT CONNECTION FAULT | defect al legăturii CAT | verifică cablul CAT și setările CAT ale amplificatorului și stației |
| COVER INTERLOCK OPEN | întrerupătorul de siguranță al capacului deschis | verifică capacul; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF prezentă în momentul greșit | putere indusă de un emițător apropiat? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | frecvența de excitație în afara gamei | verifică frecvența stației; SP5 |
| DRIVE POWER TOO HIGH | excitație prea mare | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | curent de grilă ecran / anodic excesiv | RPA |
| FREQUENCY VIOLATION | frecvență nepermisă | e nevoie de activarea de la distribuitor pentru acea bandă (licență) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | aerul de ieșire al tubului din față / spate prea cald | prizele de aer (în spate) și ieșirea (deasupra tuburilor) libere; RPA |
| G1: EXCESSIVE GRID CURRENT | curent de grilă de comandă excesiv | RPA |
| G2: CURRENT TOO HIGH | curent de grilă ecran prea mare | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | defect al circuitului grilei ecran | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | tensiune de grilă ecran prea mare / mică | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | curent / tensiune de filament în afara limitelor | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | filamente pornite înainte de începutul timpului de așteptare | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | înaltă tensiune prea mare / mică | RETE |
| HV TOO LOW AT POWER ON | înaltă tensiune prea mică la pornire | verifică legăturile transformatorului (manualul ACOM, par. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | curent de grilă ecran / de comandă / anodic prezent când ar trebui să fie zero | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | releu de intrare închis când ar trebui să fie deschis | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | defect al condensatorului LOAD / TUNE | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | date memorate pierdute: verifică bateria | manualul ACOM, par. 8.2 |
| LOW BATTERY DATA IS IN DANGER | baterie descărcată, date în pericol | manualul ACOM, par. 8.2 |
| LOW AIRFLOW | flux de aer insuficient | prizele de aer libere; RPA |
| LOW GAIN | câștig mic | RPA; verifică cablul dintre ieșirea stației și intrarea amplificatorului |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | conflict al microprocesorului / defect QSK | SP5 (pentru QSK și CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | tensiunea motoarelor prea mare / mică | RETE (prea mică: verifică și transformatorul) |
| REFLECTED POWER TOO HIGH | reflectată prea mare | verifică cablul, comutatorul, antena și pământarea; reglează antena pentru SWR minim sau folosește un tuner; încearcă altă antenă; RF indusă de un emițător apropiat? |
| REMOVE AND REDUCE DRIVE POWER | scoate și redu excitația | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF pe anod / în grilă când ar trebui să fie zero | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | tensiune de ecran prezentă înainte de sfârșitul așteptării | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | alimentare internă în afara limitelor | RETE |

Abrevieri: **SP5** = oprește amplificatorul 5 minute și reîncearcă; **RPA** = redu excitația stației și fă AUTO TUNE; **RETE** = verifică tensiunea rețelei și că se potrivește cu selectorul de tensiune; **CTR** = verifică cablul de comandă de la stație la intrarea KEY-IN.


### Rotoare

De la unu la patru rotoare, în **Setări › Rotoare de antenă…**. Rotorul configurat în versiunile anterioare devine singur rotorul 1. Fără rotoare, fereastra principală rămâne cum era.

| Tip | Conexiune |
|---|---|
| YA-ROT pe acest PC | comenzi UDP pe portul 12000 și poziția de retur pe 12001 (în YA-ROT trebuie să fie activă ascultarea «PstRotator») |
| YA-ROT server în rețea | protocol rotctld: portul 4533 pentru primul rotor, 4534 pentru al doilea… |
| Stație la distanță (IP-TRX-CTRL) | rotorul 1–4 al serverului sau toate împreună, pe aceeași conexiune ca stația (server 0.6.5 sau mai nou) |
| Hamlib | modelul Hamlib al rotorului și portul |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | port serial |
| PstRotator | comenzi UDP (implicit 127.0.0.1:12000) |
| Format N1MM | UDP, port 12040 |

**Pentru fiecare rotor**: nume, culoare (acul și lobul pe hartă), **benzi deservite** (nimic bifat = toate), lățimea lobului, antenă bidirecțională, corecția citirii, **decalaj** pentru rotirea împreună (180 = antenă montată invers), elevație (dacă rotorul o are). **Rampa** face ca rotorul să pornească și să se oprească lin: 50% din viteză, apoi 75%, apoi 100% și invers înainte de a ajunge, cu secundele fiecărei porțiuni la alegere. Funcționează cu Yaesu GS-232B și cu rotctld (YA-ROT server): celelalte controlere nu au o comandă de viteză. Lobul servește pentru hartă, pentru avertismentul «fuori dal fascio» (în afara lobului) și pentru rotirea automată; de la 50 MHz în sus, cu modulul VHF deschis, este valabilă lățimea pe bandă scrisă în modul.

**Panou.** Un rând sub banda stației: în stânga rotorul comandat (**Toate** = cele ale benzii folosite; la schimbarea benzii se revine la Toate și nicio antenă nu se mișcă), gradele de scris manual (cu elevația: `120/35`), **±°** (pași de 1, 2, 5 și 10 grade în ambele sensuri: clicurile succesive se adună), **→ DX**, **LP** (cale lungă), **⟲** și **⟳** (rotire liberă) și **STOP**; apoi o casetă pentru fiecare rotor, cu roza vânturilor, poziția, destinația și, dacă sunt mai multe, propriile **→ DX** și **STOP**. Dacă niciun rotor nu deservește banda folosită, panoul o spune. Se oprește din fila **Opțiuni**. Cu **rotirea liberă** antena se rotește în acel sens până apeși STOP sau până la capătul cursei ori la marginea unui sector interzis; e nevoie de un rotor care își spune poziția. De la 50 MHz în sus, lângă STOP, apare avertismentul când stația scrisă este în afara lobului sau direcția recomandată de modulul VHF: **Rotește** duce antena acolo. Cu **Vânt puternic** pornit în opțiuni (implicit este oprit), programul citește vântul de la Open-Meteo la fiecare sfert de oră și, peste prag, propune așezarea antenei pe direcția vântului; nu o mișcă singur. Dacă turul de ascultare al modulului VHF se oprește pentru că ai rotit antena altfel, apare **Tur în pauză** cu **Reia** și **Înapoi la …°**: antena se mișcă doar cu un clic.

| Tastă | Ce face |
|---|---|
| Alt+L / Alt+Shift+L | rotește rotoarele benzii spre stația din câmpul indicativului / cale lungă |
| Ctrl+Shift+B | **oprește toate rotoarele** |

După un **STOP** programul spune «fermo» (oprit) doar când vede că antena s-a oprit. Dacă STOP nu ajunge, îl repetă timp de două minute și îți spune; dacă antena încă se rotește după trei STOP-uri, întrerupe alimentarea controlerului. EasyComm I nu are comanda STOP.

**Sectoare interzise.** Se scriu câte unul pe rând, în grade și în sensul acelor de ceasornic, cu un nume dacă vrei: `120-150 tetto del vicino`. Un al doilea interval pe același rând, sau un nume care conține două numere unite prin cratimă (`casa 12-14`), este refuzat. Modul dinainte, fără nume și cu punct și virgulă (`300-20; 90-110`), este în continuare bun. Se văd cu roșu pe roze și pe hartă (se scot din fila **Opțiuni**), iar turul de ascultare sare etapele care cad în ele. Rotorul nu merge acolo și, dacă este comandat direct, alege un drum care nu le traversează; dacă nu există, nu se mișcă și programul spune ce sector îl împiedică. Cu YA-ROT, PstRotator, formatul N1MM și serverul la distanță se verifică doar destinația, pentru că drumul îl hotărăsc ele.

**Siguranță.** Dacă rotorul este comandat, dar poziția nu se schimbă timp de 10 secunde, sau se rotește de peste 120 de secunde, programul îl oprește și avertizează (**Rotor blocat** și **Rotirea cea mai lungă**, 0 = control oprit). E nevoie de un rotor care își spune poziția.

După o oprire de siguranță, rotirea automată, Luna și turul de ascultare nu mai mișcă acel rotor până când nu îl rotești tu manual prima dată; STOP-ul nu este de ajuns. Programul îți amintește: «Rotore …: fermato per sicurezza. Prova prima a girarlo a mano» (Rotor …: oprit din motive de siguranță. Încearcă mai întâi să-l rotești manual).

Dacă rotorul nu pornește deloc, este posibil să se fi pierdut comanda: programul o repetă de două ori, cu un avertisment, înainte de a-l opri. Timpul total până la oprire rămâne același.

> ⚠ Important: STOP-ul și controalele programului nu înlocuiesc limitatoarele de cursă ale rotorului.

**Rotire automată** (fila **Opțiuni**): se alege separat pentru HF, pentru 50 și 70 MHz și de la 144 MHz în sus, între **niciodată**, **doar dacă e în afara lobului** și **mereu**. În HF implicit este **niciodată**, iar cine o avea pornită o regăsește de la 50 MHz în sus. Când locatorul stației din câmpul indicativului este cunoscut (scris, din call history sau din chatul KST), după 1,2 secunde fără tastare rotorul se întoarce spre ea; nu se mișcă pentru diferențe sub 3°. Cât chemi CQ (RUN) nu se rotește niciodată singur, pe nicio bandă: apare «în afara lobului» cu **Rotește** (în HF doar dacă pentru acea bandă rotirea automată este pornită). Cât emiți, și cu PTT-ul apăsat manual, nu pornește. După un STOP sau o comandă manuală (grade, **→ DX**, rotire liberă) antena nu mai pornește singură pentru acea stație, nici dacă îi corectezi indicativul: panoul scrie «… este la 45°: în afara lobului» cu **Rotește**, iar rotirea automată se reia cu stația următoare. Nu pornește nici pentru o stație reluată din QSO-urile «De terminat». De la 50 MHz în sus, fără locator, direcția rămâne necunoscută. În concursurile via Lună nu se rotește niciodată singur: acolo există **Luna**, în panoul rotoarelor. Cu un clic antena urmărește Luna, în azimut și, dacă rotorul o are, în elevație, deplasându-se la fiecare 2° (pasul și elevația minimă sunt în opțiuni); dacă Luna e jos, așteaptă să urce. STOP sau orice altă comandă dată rotorului oprește urmărirea. Butonul apare în concursurile cu EME sau MOON în nume, cum este ARRL EME.

**Cursă și overlap.** Începutul și sfârșitul cursei sunt implicit 0 și 360°. Unele rotoare se rotesc peste o tură completă, până la 450° (ex. Yaesu G-450/G-800/G-1000 cu GS-232, multe SPID): cu **Sfârșitul cursei** peste 360 programul ia **drumul cel mai scurt** de la poziția actuală. Dacă antena e la 400° (adică 40° în overlap) și ceri 30°, rotorul merge la 390° în loc să se întoarcă 370°; de la 350° spre 10° trece prin nord și se oprește la 370°. Valabil pentru GS-232, SPID, EasyComm și Hamlib (verifică dacă modelul acceptă mai mult de 359°). **Trecere prin Nord (limita cursei la Sud)** este pentru rotoarele care traversează nordul; overlap-ul lor este la Sud și se scrie în **Overlap la Sud** (SPID, EasyComm și Hamlib; GS-232 nu). Verificarea ghidată cere limita cursei, overlap-ul și sectoarele pentru fiecare rotor și are **Probă: rotește cu 10°**, care pornește doar cu un clic. YA-ROT, PstRotator și serverul la distanță gestionează singure cursa.

### SO2R: dispozitiv OTRSP

YA-CONTEST comandă comutatoarele SO2R cu protocolul **OTRSP** (Open Two Radio Switching Protocol de la K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI și altele asemănătoare. Se configurează în **Impostazioni › Radio, keyer e audio › SO2R** (Setări › Stație, keyer și audio › SO2R).

| Casetă | Implicit | Ce face |
|---|---|---|
| Dispositivo (Dispozitiv) | niciunul | OTRSP |
| Porta COM del dispositivo (Portul COM al dispozitivului) | | portul serial (și virtual) al comutatorului |
| Velocità (Viteză) | 9600 | 9600 8N1 conform protocolului |
| Cuffie (Căști) | doar stația cu focus | mono (RX1/RX2), stereo cu stația 1 în stânga (RX1S/RX2S), stereo inversat (RX1R/RX2R) |
| Banda al dispositivo (Banda la dispozitiv) | oprit | la fiecare schimbare de bandă trimite BAND1 și AUX1 cu codul BCD Yaesu (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), pentru ieșirile auxiliare folosite ca decodor de bandă |

Ce face programul:

- La pornire cere numele și firmware-ul (**?NAME**, **?FW**) și le arată în bară; unele dispozitive nu răspund, iar comenzile pleacă oricum. Apoi trimite **TX1** și alegerea căștilor pentru stația cu focus.
- **Înainte de fiecare emisie** a programului (CW, RTTY, voce, TUNE) mută focusul de emisie pe stația care emite (TX1/TX2) și așteaptă 20 ms pentru relee. **Niciodată în timpul emisiei**: comanda este refuzată.
- Căștile urmăresc stația cu focus, în modul ales. Dacă dispozitivul nu știe stereo sau stereo inversat, folosește ce știe (regula protocolului).
- Dacă dispozitivul cere întreruperea emisiei (evenimentul **$AB**, de exemplu pentru că ai schimbat stația de pe panoul lui în timpul PTT), programul o întrerupe.
- PTT și CW pot trece prin liniile RTS (PTT) și DTR (CW) ale aceluiași port: alege acel port pentru PTT (rts) și pentru CW (dtr) în fila **Trasmissione** (Emisie).

**Prova manuale** (Test manual): butonul **Prova manuale…** (Test manual…) deschide un panou cu TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, ieșirea AUX1 și interogările «?» (ping), ?NAME, ?FW, ?TX și ?RX. Dedesubt e jurnalul a ceea ce trece pe port. Folosește dispozitivul deja pornit sau deschide portul ales în fereastră.

> ⚠ Atenție: Azi YA-CONTEST comandă **o singură stație**: focusul e mereu pe stația 1, iar stația 2 se încearcă doar din panoul manual. Pentru SO2R complet lipsesc a doua stație (CAT), al doilea rând de introducere, tastele pentru schimbarea focusului și a stereo (ca Ctrl+Alt din DXLog) și CQ alternat între cele două stații. Protocolul a fost încercat cu un dispozitiv simulat, nu cu un comutator real.

## 11. Cluster și spoturi

În **Impostazioni › Rete…** (Setări › Rețea…), secțiunea **Cluster / RBN / skimmer**, alege un nod din listă: 58 de noduri publice cu skimmer CW/RTTY (fișierul `data/clusters.csv`), întâi serverele RBN, apoi nodurile italiene, cele europene și restul lumii. Lângă nume este tipul de skimmer. Sau alege una dintre cele două **indirizzi tuoi** (adrese proprii; host:port). Cu **Connetti all'avvio** (Conectare la pornire) programul se conectează cu indicativul tău; implicit este oprit. Dacă clusterul nu mai trimite nimic timp de 15 minute, programul se reconectează singur și o spune în bara de jos.

| Activitate | Nod recomandat |
|---|---|
| Concurs CW | un nod apropiat cu skimmer CW |
| Concurs RTTY | `telnet.reversebeacon.net:7000`, sau un cluster cu RTTY activat (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

În concurs fluxul RBN înseamnă sute de spoturi pe minut: mai bine un nod apropiat cu filtre pe server. Comenzile filtrelor sunt în `docs/CLUSTER.md`.

### Bandmap

Panoul **Bandmap e cluster** (Bandmap și cluster) arată spoturile de pe banda curentă la frecvența lor, fără limită de număr (un spot dispare doar când expiră, implicit după 30 de minute), pe o riglă verticală ca în QARTest:

- **rigla din stânga** cu frecvențele; **clic pe riglă**: stația trece pe acea frecvență (indiciul de sub mouse spune unde);
- **linia portocalie**: frecvența stației; bandmap-ul o urmărește;
- **semnul «CQ»** cu o linie întreruptă (doar HF): unde chemai; un clic revine acolo în RUN, ca Ctrl+Q;
- **semnul șters «non chiamata»** (nechemată): o stație scrisă în S&P și lăsată înainte de a o chema (capitolul 5). Nu merge în cluster;
- **rotița**: derulează banda; **Ctrl + rotiță** sau butoanele **+ / −** din titlu: zoom (alegerea rămâne);
- etichetele apropiate nu se suprapun: coboară cu un rând, cu o liniuță care arată frecvența adevărată;
- în toate dispunerile automate bandmap-ul este prima coloană din stânga;
- **Ctrl+A**: afișează sau ascunde bandmap-ul (în dispunerea mare coloana se închide și logul se lărgește);
- în **Impostazioni › Rete…** (Setări › Rețea…), secțiunea **Band map**: **ordinea** (frecvențe crescătoare sau descrescătoare de sus în jos) și **spațiile libere**: dacă bifa este activă, zonele benzii aflate la cel puțin 500 Hz (CW, RTTY, digitale) sau 3,5 kHz (SSB, AM, FM) de orice spot se colorează cu culoarea aleasă (implicit verde transparent, #3338B000); cele două valori se schimbă acolo. Sunt calculate doar din spoturile primite: un spațiu fără spoturi nu este neapărat liber în eter. În VHF și UHF rămân în afară segmentele balizelor, ce se află dincolo de bandă (146 MHz pe 2 m) și, în fonie, partea de jos pentru CW și EME (sub 144,150). De la 50 MHz în sus, în fonie, distanța depinde de tăria văzută pe spectru: 3 kHz față de vocile slabe, până la 10 kHz față de cele foarte puternice. Dacă CQ-ul automat pornește aproape de frecvența de apel (ex. 144,300) apare un avertisment, dar CQ-ul pleacă oricum. În aceeași secțiune alegi **cât rămân spoturile**, de la 5 la 240 de minute: o durată pentru cele scrise de oameni (cluster și chat) și una pentru cele automate (RBN și skimmer), implicit 30 și 30. Aceeași durată este valabilă pentru panadapter. Dacă band map-ul este prea plin din cauza RBN, micșoreaz-o pe a doua;

- culori ca în N1MM: în verde cei care valorează cel puțin doi multiplicatori diferiți, în roșu cei care valorează unul, în albastru deschis cei noi, în gri tăiat dublurile; în gri stins (netăiate) stațiile pe care regulamentul nu te lasă să le lucrezi (ARRL DX din Italia: cei care nu sunt W/VE). Rămân vizibile, contează ca frecvențe ocupate în spațiile libere pentru CQ, iar Ctrl+Sus/Jos le sare; starea se recalculează pe baza logului la fiecare schimbare, pe bandă și pe mod; Multiplicatorii sunt evidențiați: indicativ pe fond plin verde sau roșu.
- **comentariul spotului contează**: programul citește din el valorile schimbului care contează pentru concursul deschis și le folosește ca să spună dacă spotul e un multiplicator. Recunoaște referințele IOTA («IOTA EU-123», «EU123», «EU-123 Isle of X»), locatoarele («JN61FW»; cu două locatoare în forma «IO91<ES>JN70» contează al doilea, al stației semnalate), zonele CQ («Z14», «zone 14», «CQZ 14») și ITU («ITU 28»), codurile listelor concursului (provincii, state SUA, provincii VE, secțiuni…) când în comentariu e unul singur sau e cuvântul-cheie («PROV NA», «STATE IN», «DOK P03»). Cuvintele obișnuite care seamănă cu coduri (IN, OR, ME, NA, TO…) contează doar după cuvântul-cheie. Ce a spus un spot rămâne cunoscut pentru stație chiar și când sosește un spot ulterior fără comentariu (ex. din RBN); dacă comentariul nu spune nimic, contează logul, call history, țara (IOTA) și locatoarele cunoscute;
- în concursurile IOTA lângă indicativ e referința citită; dacă multiplicatorul e deja lucrat în modul spotului dar lipsește în celălalt mod pe aceeași bandă apare **→SSB** (sau **→CW**), iar la sosirea spotului un mesaj scurt jos («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Valabil pentru toate concursurile ai căror multiplicatori contează pe mod;
- spoturile de pe benzi din afara concursului nu intră; spoturile în moduri din afara concursului nu se afișează (modul este cel declarat de spot, altfel se deduce din frecvență);
- **un singur loc**: dintr-o stație rămâne doar ultimul spot pe bandă și mod; dacă două spoturi sunt la cel mult 1 kHz, contează frecvența mai precisă. Spoturile nesigure («forse …» (poate …)) nu au fundalul plin al multiplicatorilor;
- **clic** pe un spot: QSY, indicativul în câmp și trecere în S&P, ca în N1MM. Stația ia și **modul spotului**, dacă spotul îl spune, dacă concursul are un singur mod sau dacă frecvența este într-o porțiune clară a benzii (20 m: CW până la 14070, SSB de la 14112; 144, 432 și 1296 MHz: CW sub ,150, SSB de acolo în sus), și doar dacă concursul îl prevede; în porțiunile nesigure modul nu se schimbă;
- **splitul și RIT-ul** se opresc când mergi pe un spot, scrii o frecvență sau schimbi banda; când rotești VFO-ul rămân. Dacă comentariul spune unde ascultă stația («UP 2», «DN 1», «QSX 14205»), spotul o arată, iar **un al doilea clic pe același spot pornește splitul** pe acea frecvență. «UP» fără număr înseamnă 1 kHz în CW și moduri digitale, 5 kHz în fonie;
- **Ctrl+↑ / Ctrl+↓**: spotul anterior sau următor de pe bandă, sărind peste dubluri, peste spoturile «forse …» (poate …) și peste cele ascunse de filtre;
- **clic dreapta** pe un spot: îl scoți, sau **… è di…** (… este din…) ca să-i dai stației țara corectă (capitolul 5);
- **în timpul emisiei** (mesaj CW, RTTY sau vocal, tastatura CW, PTT închis, sau stația care spune că e în TX, și cu PTT-ul microfonului sau cu pedala) clicul pe spoturi și pe riglă, Ctrl+↑/↓, clicul pe etichetele și pe spectrul panadapterului și QSY-urile cerute de modulul VHF **nu mută stația**: apare doar avertismentul «In trasmissione: QSY bloccato» (în emisie: QSY blocat). Astfel un clic neatent nu schimbă frecvența (și banda amplificatorului sau a band decoderului) cât timp iese RF. Se opresc și turul de ascultare și rotirea automată. Dacă stația apare mereu în emisie, oprește **Trasmissione letta dalla radio** (Emisie citită de la stație; capitolul 15).

**Filtre.** Butonul **Filtri** (Filtre) din titlul band map-ului deschide un meniu; alegerile rămân de la o pornire la alta și sunt valabile și pentru etichetele panadapterului (și ale panadapterului modulului VHF) și pentru Ctrl+↑/↓:

- **Arată stațiile lucrate pe frecvența lor**: stațiile lucrate în S&P rămân în band map acolo unde le-ai lucrat, pe durata aleasă în **Păstrează stațiile lucrate timp de** (implicit 1 oră). Dacă un spot din cluster le dă în altă parte, se mută imediat. QSO-urile făcute în Run nu se marchează: acolo frecvența este a ta;
- **Semnalează vocile văzute pe panadapter (SSB?)**: vezi panadapterul;
- **Voci dove c'è un collegato: in grigio («forse…») e saltate con Ctrl+Su/Giù** (Voci unde este o stație lucrată: cu gri («poate…») și sărite cu Ctrl+Sus/Jos): implicit pornit;
- **Ignoră spoturile FT8 și FT4**: implicit activ, elimină spoturile pe care skimmerele FT8 ale unor clustere le trimit cu zecile pe aceeași frecvență. Se recunosc după mod, comentariu sau frecvență. Nu se aplică dacă lucrezi în FT8 sau FT4 ori într-un concurs exclusiv digital;
- **Nascondi i doppi** (Ascunde dublurile);
- **Nascondi i già collegati (banda e modo)** (Ascunde stațiile deja lucrate, bandă și mod): și stațiile pe care regulamentul le-ar permite din nou;
- **Solo moltiplicatori** (Doar multiplicatori);
- **Nascondi oltre 800 km (dai 50 MHz in su)** (Ascunde peste 800 km, de la 50 MHz în sus): implicit oprit; km se schimbă din **Impostazioni › Rete…** (Setări › Rețea…). Cine nu are un locator cunoscut rămâne, la fel și cine ți-a scris în chat sau are un sked cu tine;
- **Un posto solo per stazione, banda e modo; salta gli spot «forse…»** (Un singur loc pentru fiecare stație, bandă și mod; sare peste spoturile «poate…»): implicit pornit;
- **Andando su uno spot metti la radio nel suo modo (CW, SSB, RTTY)** (Când mergi pe un spot, pune stația în modul lui): implicit pornit;
- **Cambiando stazione spegni split e RIT, e proponi lo split degli spot «UP»** (La schimbarea stației oprește splitul și RIT-ul și propune splitul spoturilor «UP»): implicit pornit;
- **Skimmer: anche chi è in QSO** (Skimmer: și cine este în QSO): dacă să arate și stațiile pe care skimmerul acestui PC le aude răspunzând alteia, fără să cheme CQ. Se alege separat **in HF** (în HF; implicit oprit) și **dai 50 MHz in su** (de la 50 MHz în sus; implicit pornit);
- **Punti minimi** (Puncte minime): doar spoturile care ar valora cel puțin atâtea puncte (stațiile care nu se pot lucra dispar);
- **sursele**: spoturi din cluster, RBN și skimmer din cluster, skimmerul acestui PC, chat ON4KST (doar panadapter);
- **Mostra tutto** (Arată tot) scoate filtrele.
- **Anunță-mă când sunt spotat**: un anunț când indicativul tău apare în cluster în timp ce chemi CQ, mai ales dacă frecvența sau indicativul sunt greșite. Implicit este pornit. Dacă regulamentul categoriei tale interzice clusterul, nu îl folosi.

Cu un filtru pornit butonul e îngroșat și spune câte spoturi ascunde, ex. «Filtri (12)». Stațiile gri care nu se pot lucra rămân vizibile până când un filtru le scoate. Spoturile ascunse **contează oricum** ca frecvențe ocupate în spațiile libere pentru CQ: un dublu ascuns nu face să apară un spațiu liber acolo unde în eter e cineva.

Fără cluster panoul spune «Cluster non collegato: Impostazioni › Rete.» (Cluster neconectat: Setări › Rețea.).

**Trimiterea unui spot.** Macro-ul `{SPOT}` (implicit CW F10) trimite `DX frequenza nominativo` pentru indicativul din câmp. **Alt+F3** face același lucru; cu câmpul gol trimite ultimul QSO făcut aici, cu frecvența **lui**, dacă are mai puțin de 10 minute. **Ctrl+Alt+F3** te semnalează pe tine: în concursurile unde programul știe că este interzis cere mai întâi confirmare (**Manda lo stesso** (Trimite oricum) sau **Annulla (Esc)** (Anulează)); în celelalte verifică tu regulamentul.

### Deschideri de bandă (din spoturi)

**Vizualizare › Deschideri de bandă (din spoturi)…** arată, pentru fiecare bandă HF a acestui post și continent, câte stații diferite au fost auzite de pe continentul tău în ultimele 10 minute și evoluția din ultimele 3 ore. Cu cel puțin 5 stații banda este evidențiată: e deschisă. Un clic pe bandă duce stația acolo. Este nevoie de cluster conectat, de preferință cu RBN.

### Unde sunt auzit (RBN)

**Vizualizare › Unde sunt auzit (RBN)…** arată ce skimmere îți aud CQ-ul: pentru fiecare bandă a acestui post și continent câte sunt în ultimele 15 minute, intensitatea mediană și evoluția din ultimele 3 ore. Dedesubt este lista skimmerelor, de la cel mai puternic. Servește la alegerea benzii și a antenei sau ca să vezi dacă merită să schimbi frecvența. Skimmerele aud numai CW și RTTY și este nevoie de un nod de cluster care trimite spoturile RBN.

## 12. Multi-operator

Mai multe copii ale YA-CONTEST în rețea partajează logul, cu interlock de emisie. Se setează în **Impostazioni › Rete…** (Setări › Rețea…), secțiunea **Multi-operatore (più PC in rete)** (Multi-operator, mai multe PC-uri în rețea).

1. Toate posturile deschid același concurs.
2. Pe un post: **Collega più postazioni** (Conectează mai multe posturi) pornit, **Questa postazione** (Acest post) = principale (principal).
3. Pe celelalte: secondaria (secundar), cu **Indirizzo della principale** (Adresa postului principal; ex. 192.168.1.10).
4. **Nome della postazione** (Numele postului) diferit pe fiecare (ex. RUN1, MULT; gol = numele PC-ului). Dacă două PC-uri au același nume, al doilea este refuzat cu un mesaj care spune să-l schimbi.
5. Același **Porta TCP** (Port TCP; implicit 12070). **Parola segreta** (Parolă secretă) o creează singur postul principal: pe celelalte nu trebuie scrisă.
6. **Trasmettitore** (Emițător): 1 (run) sau 2 (mult / TX2).

**Cum intră un PC.** Prima dată un post secundar cere să intre: sus, pe cele două PC-uri, apare același cod de 6 cifre. Dacă se potrivește, pe postul principal apasă **Accetta** (Acceptă). PC-ul primește parola și rămâne printre **PC di fiducia** (PC-uri de încredere; **Impostazioni › Rete…**, Setări › Rețea…): data următoare intră singur. După un **Rifiuta** (Refuză) acel PC nu insistă: **Chiedi di nuovo** (Cere din nou) încearcă iar.

Dacă un PC de încredere se prezintă cu o cheie diferită, rețeaua se oprește și întreabă: **È lo stesso PC** (Este același PC) doar dacă l-ai reinstalat sau ai pus pe el o versiune mai veche. **Togli** (Elimină), pe postul principal, scoate un PC și schimbă parola; celelalte o primesc singure pe cea nouă.

Un PC cu o versiune mai veche nu știe să ceară: actualizează-l sau copiază parola pe el manual (**Mostra** (Arată) sau **Copia** (Copiază) pe postul principal). Actualizează toate PC-urile împreună, niciodată în timpul concursului.

QSO-urile și QTC-urile fiecărui post ajung în logul celorlalte; la fel modificările și ștergerile. Un log deja plin pornește cu prima sincronizare. Starea conexiunii apare în bara de jos. Lângă log se află fișierul `.multiop.json` cu starea partajării. În concursurile cu număr de ordine, numărul se **rezervă de la postul principal** când transmiți schimbul (în fonie, când treci de la indicativ la schimb): acesta intră în log și, cât timp rețeaua funcționează, doi operatori nu trimit niciodată același număr. Dacă QSO-ul nu se încheie, numărul rămâne un gol în serie. Dacă postul principal nu răspunde, un avertisment spune că se folosește contorul acelui PC.

**Log diferit.** Dacă logul unui post secundar are alt indicativ (chiar dacă este gol), sau QSO-uri la distanță de mai mult de 3 ore de cele din rețea, nu se schimbă niciun QSO până nu alegi: **Log nuovo vuoto** (Log nou gol; se umple cu QSO-urile din rețea; cel de acum rămâne în arhivă), **Unisci** (Unește; cele două loguri devin unul, pentru toți) sau **Annulla** (Anulează; postul rămâne deconectat; **Collega** (Conectează), în banda de sus, încearcă din nou). Un log de probă făcut cu puțin înainte de concurs poate părea identic: verifică tu.

**Ora PC-urilor.** Dacă ceasul unui post și cel al postului principal diferă cu mai mult de 2 secunde, apare un avertisment. Ceasurile nu sunt schimbate: sincronizează-le în sistemul de operare.

**CLEARLOG și ștergeri.** În rețea logul este unul singur. **CLEARLOG** se poate da doar de la postul principal și golește logul tuturor, după ce face o copie (capitolul 16). Și un QSO șters cu Del dispare de la toate posturile: dacă l-a făcut alt post, întrebarea spune care.

### Posturi în rețea și mesaje (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (Vizualizare › Posturi în rețea și mesaje…; **Alt+J** sau **Alt+I**, care o și închid) deschide o fereastră care spune ce face fiecare post: operator, bandă, frecvență, mod, RUN sau S&P, QSO-uri făcute, ultimul QSO și benzile pe care le poate folosi (coloana **Sue bande** (Benzile lui)). Rândul tău este evidențiat; bulina galbenă este a celui care emite. Dacă alt post a ales benzi care sunt și ale tale, o spune o bandă sus: **Va bene così** (E bine așa) o scoate. Nu blochează nimic.

- **Mesaje.** Scrie jos și apasă **Enter**: cursorul revine în indicativ. **Alt+G** te duce direct la scris. În **A:** (Către) alegi **tutti** (toți) sau un singur post, și cu un clic pe rândul lui. Asteriscul marchează mesajele scrise doar ție.
- **Passa nominativo** (Transmite indicativul) trimite postului ales indicativul din câmp, frecvența și modul. Cine îl primește găsește butonul **Vai a …** (Du-te la …) și spotul în band map-ul lui.
- Când sosește un mesaj fereastra apare singură, iar cursorul rămâne în indicativ. Dacă debifezi **Compare da sola quando arriva un messaggio** (Apare singură când sosește un mesaj), cu fereastra închisă mesajul se citește în bara de jos.

Mesajele rămân cât timp programul este deschis.

### Dacă postul principal se oprește

Dacă postul principal răspunde, dar nu lasă PC-ul să intre, banda spune «Non collegato» (Neconectat) și motivul: parola secretă, ceasul, un nume deja folosit, un concurs diferit. În acest caz **Diventa principale** (Devino principal) nu apare: ar fi două.

După 5 secunde fără răspuns, pe posturile secundare apare sus banda «Rete caduta dalle …» (Rețea căzută de la …). Fiecare continuă să înregistreze pe PC-ul lui.

1. Pe **un singur PC** apasă **Diventa principale** (Devino principal) și confirmă: de acolo înainte numerele de ordine și permisiunile de emisie le dă el.
2. Celelalte posturi din aceeași rețea locală se conectează singure acolo și QSO-urile se unesc, fără dubluri. Cu un VPN, sau dacă firewallul blochează anunțurile (UDP, același număr ca portul TCP), schimbă manual **Indirizzo della principale** (Adresa postului principal) în **Impostazioni › Rete…** (Setări › Rețea…).
3. Când revine vechiul post principal, întreabă ce să facă: **Diventa secondaria** (Devino secundar) sau **Resta principale** (Rămâi principal).

Numerele de ordine trimise de două posturi cât timp rețeaua era căzută sunt semnalate (**Vedi** (Vezi) arată lista), niciodată schimbate: corespondenții le-au copiat pe acelea. Banda rețelei căzute se oprește din **Impostazioni › Rete… › Rete caduta** (Setări › Rețea… › Rețea căzută).

### Reguli de emisie

Cu **Regole di trasmissione** (Reguli de emisie) pe «Automatica (dal contest e dalla categoria)» (Automată, din concurs și din categorie) regulile provin din regulamentul concursului deschis și din categorie (capitolul 4):

| Categorie | Concurs | Reguli |
|---|---|---|
| single-op | toate | un singur semnal odată; schimbările de bandă doar dacă le limitează categoria (ex. EUHFC: 10 schimbări de bandă și mod pe oră) |
| MULTI-OP, LIMITED sau UNLIMITED | toate | un semnal pe bandă |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | două semnale pe benzi diferite, cel mult 8 schimbări de bandă pe oră pentru fiecare emițător |
| MULTI-OP, TWO | ARRL DX | ca mai sus, cu 6 schimbări pe oră |
| MULTI-OP, TWO | IARU HF | două semnale pe benzi diferite |
| MULTI-OP, ONE | CQ WW CW și SSB, All Asian, ARI DX, Russian DX, SAC | run plus stație mult pe altă bandă, doar multiplicatori noi; 10 minute pe bandă |
| MULTI-OP, ONE | CQ WW RTTY | run plus stație mult pe altă bandă, doar multiplicatori noi; cel mult 8 schimbări de bandă pe oră pentru fiecare emițător |
| MULTI-OP | WAE | run plus stații mult pe alte benzi, doar multiplicatori noi; 10 minute pe bandă doar pentru run |
| MULTI-OP, ONE | CQ WPX, ARRL DX | un singur semnal odată, cel mult 10 schimbări de bandă pe oră |
| MULTI-OP, ONE | IARU HF | un singur semnal odată, 10 minute pe bandă |
| MULTI-OP, ONE | WW Digi | un singur semnal odată, cel mult 8 schimbări de bandă pe oră |
| MULTI-OP, ONE | ARRL 10 m | un singur semnal odată |

Celelalte concursuri își urmează definiția. Fereastra spune ce regulă este valabilă pentru concursul deschis. Celelalte opțiuni din listă impun un anumit regulament.

Înaintea fiecărei emisii (macro, voce, TUNE, tastatură CW) postul cere permisiunea; dacă regulile nu permit, emisia nu pornește, iar bara de jos spune de ce. Stația mult emite doar dacă indicativul curent este un multiplicator nou, acolo unde regula o cere.

**TX INTERZIS.** Când regula nu permite emisia, deasupra logului clipește un panou roșu cu textul galben **TX VIETATO** (TX INTERZIS), motivul și cât mai este: «20 m libera alle 18:32 · mancano 4:10» (20 m liberă la 18:32 · mai sunt 4:10), «cambi finiti: libera alle …» (schimbări epuizate: liberă la …), «stazione mult: solo nuovi moltiplicatori» (stație mult: doar multiplicatori noi), «è la banda della run» (este banda stației run), sau ce post emite. CW, RTTY, modurile digitale, mesajele vocale și TUNE sunt blocate, chiar dacă rețeaua cade; **microfonul nu**: în fonie hotărăști tu. Un QSO făcut în timp ce regula îl interzicea rămâne în log și ajunge printre cele de revăzut (capitolul 5). Panoul se oprește din **Impostazioni › Rete… › TX VIETATO** (Setări › Rețea… › TX INTERZIS); blocarea rămâne.

**Un operator, două PC-uri și două stații.** Mesajul unui QSO oprește CQ-ul celeilalte stații, și pe cel automat; ca să-l reiei apasă F1. Dacă cealaltă trimite mesajul unui QSO, al tău așteaptă și pleacă singur când acela se termină, cel mult 30 de secunde; **Esc** îl scoate. Aici semnalul celeilalte stații nu face să apară **TX VIETATO** (TX INTERZIS).

**Mai mulți operatori pe aceeași bandă.** QSO-ul are prioritate față de CQ. Dacă alt post este în QSO, CQ-ul tău automat se oprește, rândul emisiei spune pe cine se așteaptă («CQ: aspetto, POSTO2 è in QSO con DL1ABC» (CQ: aștept, POSTO2 este în QSO cu DL1ABC)) și apoi se reia singur. QSO-ul celuilalt contează cât timp are indicativul în câmp și încă 45 de secunde de la ultima lui emisie. F1 apăsat manual, fără CQ automat, pleacă imediat. Se oprește din **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Setări › Rețea… › CQ automat și QSO-urile celorlalți).

**Cine a făcut QSO-ul.** Scrie **RUN** sau **MULT** în câmpul indicativului ca să spui dacă acest PC este emițătorul 1 sau 2. Și cu un singur PC sunt valabile pentru QSO-urile care urmează, dacă categoria are două semnale. Numărul merge în ultima coloană din Cabrillo și se corectează în **Modifica QSO** (Modificare QSO).

> ⚠ Atenție: Regulile vin din definițiile concursurilor, iar regulamentele se schimbă de la un an la altul: verifică-le înainte de concurs. Modul multi-operator a fost încercat doar cu teste simulate, nu cu două PC-uri reale în rețea: fă o probă înainte de concurs.

### IAC în grup: mai mulți operatori, fiecare cu indicativul lui

În IAC fiecare indicativ îl folosește doar titularul lui. Un grup poate opera cu un singur log, de pe același PC sau de pe mai multe PC-uri în rețea: fiecare operator are dublurile lui, bonusurile lui, punctele lui și fișierele lui EDI. Cu un indicativ de secție (IQ) logul rămâne unic, cu operatorii în câmpul operatorilor.

**Operatorii.** În **Impostazioni › Operatori, ognuno col suo nominativo…** (Setări › Operatori, fiecare cu indicativul lui…) apasă **Aggiungi un operatore** (Adaugă un operator) și scrie indicativul, locatorul, wații, numele, e-mailul, PClub (codul secției ARI, 3 caractere) și, dacă e nevoie, subcategoria. Locatorul și wații goi sunt cei ai titularului logului. Sus se află regulile de știut înainte de a începe. Dacă corectezi un indicativ, chiar și pe cel al titularului, se schimbă în QSO-urile deja făcute și în cele de terminat, aici și pe celelalte posturi conectate; cine operează acolo cu acel indicativ îl ia pe cel corect. Un log nou îl începe titularul.

**Schimbarea operatorului.** Clic pe indicativul de lângă **Operatore:** (Operator), sub câmpuri, și alegi cine operează acum; sau scrie **OPON** și Enter. De acolo indicativul, locatorul și puterea sunt ale lui în mesaje, în QSO-uri și în punctaj. În log coloana **Operatore** (Operator) spune al cui este fiecare QSO. La redeschiderea logului se pornește de la cel care opera.

**Mai multe PC-uri în rețea.** Fiecare QSO rămâne al celui care l-a făcut. Dar **datele operatorilor nu trec prin rețea**: indicativul, locatorul și restul trebuie scrise pe fiecare PC. Trece doar corectarea unui indicativ, la PC-urile conectate în acel moment: pe un PC care era deconectat, corectează-l și acolo. Dacă sosește un QSO al unui operator care acolo nu există, pe rândul **Operatore** (Operator) apare **⚠ NOMINATIVO: da completare** (INDICATIV: de completat): clic, verifică indicativul și locatorul, apoi **OK**. QSO-urile lui nu contează pentru ceilalți; cât timp locatorul este gol, km se calculează de la cel al titularului. Dacă în locul indicativului este «?», scrie cine a făcut acele QSO-uri.

**Copierea din logul anterior.** Pregătește o listă, **nu înregistrează QSO-uri**: regulamentul cere ca fiecare operator să-și facă într-adevăr QSO-ul lui.

- Lista arată stațiile lucrate de operatorul dinainte, sau de altul pe care îl alegi, pe acea bandă și în acea etapă.
- Un clic pe o stație, sau **Alt+D** pentru prima, pune în câmpuri indicativul și locatorul, de confirmat. Frecvența nu se schimbă și nu se transmite nimic.
- Cheamă stația și fă QSO-ul: intră în log cu Enter, cu propriul raport și propria oră. Apoi stația dispare din listă.

**Un EDI pentru fiecare operator și bandă.** **File › Prepara i log EDI per l'invio…** (Fișier › Pregătește logurile EDI pentru trimitere…) le scrie pe toate împreună; cu **File di:** (Fișierele lui) alegi a cui verificare o privești. Fiecare le trimite pe ale lui. Subcategoria (NEWBIE, PORTATILE) ajunge în notele fișierului. Dacă imporți fișierul EDI, Cabrillo sau ADIF al unui operator care nu există în log, acesta intră în grup cu QSO-urile lui; rezumatul dinaintea importului o spune. Apoi verifică-i datele printre operatori.

**Ce iese și cu ce indicativ.** Un QSO iese doar cu indicativul celui care l-a făcut. Unde serviciul ține un singur indicativ, celelalte QSO-uri rămân în afară și un avertisment spune câte sunt.

| Ieșire | QSO-uri care pleacă | Indicativ |
|---|---|---|
| LoTW și QRZ din fereastra de trimitere | cele ale operatorului de acum; pentru ceilalți schimbă operatorul și repetă | cine operează, cu Station Location și cheia lui QRZ |
| QRZ, în timp ce operezi | cele ale titularului | titularul |
| Club Log | cele ale unui singur operator | cel scris în **Nominativo del log** (Indicativul logului); dacă este gol, titularul |
| QLog, ADIF, CSV, etichete QSL | toate | fiecare cu al lui |
| Căi de trimitere UDP | toate; dacă o cale are un **nominativo di stazione** (indicativul stației), doar ale lui | fiecare cu al lui |
| Cabrillo și rezumat | cele ale operatorului de acum | cine operează |
| EDI | toate, câte un fișier pentru fiecare operator și bandă | fiecare cu al lui |
| Punctaj online | punctajul celui care operează acum | cine operează |
| Copiere în logul stației | cele ale indicativului acelui log | cel al logului stației |

> ℹ Notă: Un avertisment apare dacă indicativul tău are /QRP, /P sau /M, ori dacă în grup ești în CW sau în moduri digitale: regulamentul le interzice, programul nu blochează. Niciodată doi operatori în emisie în același timp. Rândul **Operatore** (Operator) se oprește cu **Operatori in gruppo** (Operatori în grup; capitolul 15).

## 13. Rețea: Club Log, QRZ, QLog, punctaj online, WSJT-X

Totul în **Impostazioni › Rete…** (Setări › Rețea…); cu OK conexiunile repornesc.

### Alte programe (UDP)

**Messaggi UDP come N1MM** (Mesaje UDP ca N1MM) (spre 127.0.0.1:12060): RadioInfo și spoturi, pentru programe ca HamContestMap, rotoare, statistici și **band decodere în rețea**. QSO-urile pleacă prin căile de trimitere. Mai multe destinații se separă cu un spațiu, ex. `127.0.0.1:12060 192.168.1.255:12060` (a doua este broadcastul rețelei de acasă).

**RadioInfo** pleacă **imediat** la fiecare schimbare de bandă, de mod, de emisie (început și sfârșit TX), de split sau de frecvență TX, de Run/S&P, și când frecvența se mută mai mult decât pragul **RadioInfo subito oltre (Hz)** (RadioInfo imediat peste, Hz) (implicit 1000 Hz; mutările mici se adună). Schimbările dese, ca VFO-ul rotit repede, se grupează: cel mult 5 pachete pe secundă și pleacă mereu ultima stare. Fără schimbări pleacă oricum la fiecare 10 secunde, ca în N1MM. Pachetul are câmpurile din documentația N1MM: `Freq` și `TXFreq` în **zeci de Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` și `FocusRadioNr` (azi 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (operatorul de serviciu), `FunctionKeyCaption` (ultima tastă F folosită), `RadioName` și `IsConnected` (stația conectată prin CAT).

**Band decodere în rețea.** Band decoderele care citesc RadioInfo din N1MM, ca **StationLink 8** și **GhostBD** de la HRS (Ham Radio Server), comută antene și filtre după `Freq` și `RadioNr`: adaugă la destinație adresa band decoderului (sau broadcastul rețelei) cu portul pe care ascultă, de obicei 12060. În StationLink scala este «Hz per unit = 10». Cu trimiterea imediată band decoderul comută imediat după schimbarea de bandă, nu până la 10 secunde mai târziu.

**Vie d'invio dei QSO** (Căi de trimitere a QSO-urilor): fiecare QSO înregistrat pleacă pe toate căile activate, câte vrei, fiecare cu formatul, adresa și portul său (mai multe destinații cu «;»):

| Format | Pentru | Note |
|---|---|---|
| N1MM (XML) | HamConnect din HamAward (127.0.0.1:12060), N1MM și programele care îl citesc | și corecturile și ștergerile de QSO |
| WSJT-X ADIF | loguri de stație care primesc QSO-urile de la WSJT-X (ex. Log4OM pe 2237), alte instanțe de log | ca mesajul «Logged ADIF» al WSJT-X |
| ADIF | loguri care acceptă un QSO în ADIF prin UDP | text ADIF pur |

**nominativo di stazione** (indicativul stației) al unei căi îl înlocuiește pe al tău pe acea cale: servește pentru un Award pe HamAward, care vrea indicativul stației speciale. În grup, în IAC, calea trimite în schimb doar QSO-urile acelui indicativ (capitolul 12). Implicit sunt două căi: HamConnect/N1MM și logul de stație pe 2237 (dezactivată).

> ⚠ Atenție: Nu trimite o cale pe același port pe care YA-CONTEST primește de la WSJT-X: două programe pe aceeași mașină nu pot asculta același port (în afară de multicast). QSO-urile proprii ale YA-CONTEST care se întorc sunt oricum ignorate.

**WSJT-X / JTDX / MSHV / NBMODES** (implicit oprit, port 2237): decodările apar în Testo ricevuto (Text recepționat), QSO-urile înregistrate de WSJT-X intră singure în log («Registrato da …», Înregistrat de …), cu locatorul decodat dacă schimbul nu îl conține; același QSO sosit de două ori este eliminat. Modul urmează WSJT-X doar dacă stația este în DATA sau dacă nu există CAT; în CW, SSB și FM rămâne cel al stației. În concursurile fără fonie îl urmează și în SSB. Fără CAT banda o spune WSJT-X: 28,074 MHz înseamnă 10 metri, sau 144 MHz dacă în **Tabella per banda…** (Tabel pe benzi…) există acel transverter și concursul este doar VHF. Dacă concursul nu admite acel mod, QSO-ul nu intră în log: rămâne în cel al WSJT-X și un mesaj o spune. Dacă portul este deja folosit de alt program (JTAlert, GridTracker, alt logger), folosește **Indirizzo multicast** (Adresă multicast) 224.0.0.1, aceeași în WSJT-X (Settings › Reporting › UDP Server): astfel primesc toate. Contează doar programele care rulează pe acest PC; dacă WSJT-X-ul tău este pe alt calculator, activează **Da un altro PC** (De pe alt PC).

### Punctaj online

Punctajul online publică punctajul tău declarat pe tabele în timp real cât timp concursul e în desfășurare. **Implicit este oprit**: YA-CONTEST nu trimite nimic până nu îl pornești tu.

**Cum se pornește.** În două moduri, la alegere:

- pentru un singur concurs: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Setări › Datele și categoria acestui concurs… › Trimite punctajul), sau **Impostazioni › Rete… › Questo contest** (Setări › Rețea… › Acest concurs);
- pentru toate concursurile: **Impostazioni › Rete… › Tutti i contest** (Setări › Rețea… › Toate concursurile).

Concursurile noi pornesc mereu oprite, în afară de cazul în care ai ales **Tutti i contest** (Toate concursurile).

**Ce se trimite și cui.** La fiecare **n minute** (implicit 5, de la 2 la 60) pleacă un mesaj XML `<dynamicresults>`, același format ca la N1MM, Win-Test, DXLog și QARTest. Conține:

- indicativul, operatorii (doar indicativele) și clubul;
- categoria concursului: operator, asistență (ASSISTED sau NON-ASSISTED), benzi, putere, mod, emițătoare, stație, timp și overlay;
- zona CQ și ITU, secțiunea sau provincia, prefixul DXCC și locatorul;
- pentru fiecare bandă QSO, puncte și multiplicatori; apoi totalurile și punctajul.

Logul nu este trimis: niciun indicativ contactat, niciun e-mail, nicio adresă. Alegi serverele:

| Server | Cum se trimite | Cont |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST la `https://contestonlinescore.com/post/`, XML în UTF-8, autentificare HTTP Basic | Profil gratuit pe contestonlinescore.com/profile: **Nominativo COSB** (Indicativ COSB) și **Password COSB** (Parolă COSB). Indicativul principal autentifică și celelalte indicative din profil. |
| **contestscope.com** (ContestScope) | Nicio trimitere separată: ContestScope arată punctajele ajunse la COSB | Bifarea lui pornește COSB. Contul ContestScope servește doar pentru vederile personale (MY RACE, Cockpit). |
| **contest.run** (Live Score de la R4WW) | POST la `http://contest.run`, același XML | Opțional. Fără **utente** (utilizator) și **password** (parolă) trimiterea e anonimă și în timpul concursului indicativul apare parțial ascuns. Cu un utilizator înregistrat (gratuit, trebuie să coincidă cu indicativul din concurs) punctajul e protejat. Adresa documentată nu este criptată. |
| **Altri server** (Alte servere) | Câte unul pe rând, același XML (ex. `https://hamscore.com/postxml/`), cu **Utente** (Utilizator) și **Password** (Parolă) comune | După server. |

Unele concursuri au nume diferite de la un server la altul, iar YA-CONTEST le adaptează singur. De exemplu Contest delle Sezioni ARI devine ARI-SEZIONI. IARU R1 VHF devine VHF-REG-1 pe COSB și REG1-50, REG1-145 sau REG1-432-UP pe contest.run, după banda categoriei.

**Erori și reîncercări.** Bara arată un avertisment doar când rezultatul se schimbă. Avertismentele sunt în italiană: indicativ sau parolă neacceptate, concurs închis sau nerecunoscut, categorie refuzată, server inaccesibil. Fără rețea, sau cu serverul temporar nefuncțional, trimiterea se reîncearcă după 1, 2, 4… minute, niciodată mai des decât intervalul ales. Erorile care nu se rezolvă singure, cum ar fi o parolă greșită sau un concurs închis, se reîncearcă doar la intervalul următor. Contează doar ultimul punctaj: cele intermediare netrimise se aruncă. **Ultimo invio** (Ultima trimitere) arată rezultatul, iar **Invia ora** (Trimite acum) trimite imediat, cu setările deja salvate.

**Când pleacă.** Punctajul pleacă singur în timpul concursului și până la 6 ore după sfârșit. Dacă redeschizi logul mai târziu ca să-l corectezi, nu mai pleacă nimic; **Invia ora** (Trimite acum) îl trimite oricum, o dată. Dacă programul nu cunoaște datele concursului, pleacă mereu.

> ℹ Notă: Față de versiunile anterioare trimiterea a trecut la formatul documentat de contestonlinescore.com: XML brut cu indicativ și parolă. Înainte se trimitea un câmp de formular fără autentificare. Dacă porniseși **Invia il punteggio** (Trimite punctajul), alegerea rămâne și se aplică tuturor concursurilor. La prima pornire un avertisment îți amintește să introduci indicativul și parola COSB. Dacă nu îl porniseși, rămâne oprit.

> ⚠ Atenție: Unele regulamente limitează ce poate privi o stație NON-ASSISTED în timpul concursului. ContestScope, de exemplu, ascunde detaliile pe bandă după categoria declarată. Verifică regulamentul concursului.

### Backup

**Cartella di copia (anche cloud)** (Dosar de copiere, și cloud): de exemplu dosarul OneDrive sau Dropbox, ori un stick USB. Scrie-l sau alege-l cu **Sfoglia…** (Răsfoiește…). Logul se copiază la fiecare 10 QSO-uri și la fiecare 10 minute într-un fișier nou, `… .copia-data-ora.yalog`; rămân ultimele 5 copii ale fiecărui log.

Dacă dosarul lipsește, când deschizi un concurs nou o bandă galbenă sus îl propune: **Scegli la cartella…** (Alege dosarul…), **Non chiedermelo più** (Nu mă mai întreba) sau **Chiudi** (Închide) (caseta **Senza cartella** (Fără dosar)). Dacă logul nu se mai poate copia, de exemplu pentru că stick-ul s-a desprins, banda o spune cu motivul până când copierea se reia; logul deschis nu este atins.

### Club Log

Cu **Invia i QSO a Club Log** (Trimite QSO-urile la Club Log) fiecare QSO abia înregistrat ajunge la clublog.org în concursul **DXpedition**; cu **Anche nei contest** (Și în concursuri) în toate concursurile. Fără rețea QSO-urile rămân în coadă și pleacă atunci când rețeaua revine. Dacă Club Log refuză un QSO, bara de jos spune care și de ce, iar celelalte pleacă în continuare. Sunt necesare **E-mail**, **Password** (Parolă; mai bine «Application Password» din Club Log), **Nominativo del log** (Indicativul logului; gol = cel al concursului deschis) și **Chiave API** (Cheie API), pe care Club Log o dă la cerere prin helpdesk-ul său.

**File › Invia tutto il log a Club Log** (Fișier › Trimite tot logul la Club Log) trimite tot logul într-un fișier: pentru prima trimitere sau după o lungă absență a rețelei. În grup, în IAC, pleacă doar QSO-urile unui singur indicativ (capitolul 12).

### QRZ.com

**Cerca i nominativi su QRZ** (Caută indicativele pe QRZ): după o scurtă pauză în scriere, sub câmp apar numele, orașul, locatorul, QSL managerul și LoTW. Date complete cu abonamentul XML de la QRZ; fără el, doar o parte. **Invia i QSO al logbook QRZ** (Trimite QSO-urile în logbook-ul QRZ; DXpedition, sau și în concursuri) cu **Chiave API del logbook** (Cheia API a logbook-ului), care se copiază din setările logbook-ului pe qrz.com. În grup, în IAC, pleacă singure doar QSO-urile titularului (capitolul 12).

> ℹ Notă: În concursurile care interzic bazele de date de indicative (WRTC), check partial folosește doar indicativele deja lucrate, iar N+1 și QRZ sunt oprite.

**LoTW și QRZ după concurs.** **File › Invia i QSO a LoTW e QRZ…** (Fișier › Trimite QSO-urile la LoTW și QRZ…) trimite celor două platforme QSO-urile din logul deschis pe care nu le-ai trimis încă. Este valabil pentru orice concurs și pentru logul stației. Bifează unde să trimită și apasă **Invia** (Trimite); sub fiecare opțiune apare rezultatul, iar în log rămâne marcat ce a plecat deja. În grup, în IAC, pleacă doar QSO-urile operatorului de serviciu (capitolul 12).

- **LoTW** trece prin **TQSL** de la ARRL, pe care trebuie să îl ai instalat cu certificatul tău. Alege **Station Location** (trebuie să fie a indicativului folosit în log). Parola certificatului, dacă există, o cere TQSL.
- **QRZ.com** are nevoie de **Chiave API del logbook** (Cheia API a logbook-ului), din setările logbook-ului pe qrz.com. QSO-urile pleacă unul câte unul, cam două pe secundă: 1000 de QSO-uri durează vreo zece minute. **Ferma** (Oprește) întrerupe; data viitoare se reia de unde ai rămas.

Dublurile și QSO-urile «Non contare» (Nu număra) nu se trimit. Un QSO corectat după trimitere revine printre cele de trimis. **Invia di nuovo anche i QSO già inviati** (Trimite din nou și QSO-urile deja trimise) o ia de la capăt: QRZ și LoTW recunosc dublurile.

### QLog

[QLog](https://github.com/foldynl/QLog) este logbook-ul de stație al lui OK1MLG. Cu **Invia i QSO a QLog** (Trimite QSO-urile la QLog) (Impostazioni › Rete › QLog — Setări › Rețea › QLog) fiecare QSO înregistrat ajunge și în logul QLog, în toate concursurile (dublurile nu). **File › Invia tutto il log a QLog** (Fișier › Trimite tot logul la QLog) trimite logul întreg și sare peste QSO-urile pe care QLog le are deja (același indicativ, bandă, mod și minut): se poate repeta fără a crea dubluri. Există două **Metode**:

- **Database (qlog.db)** (Bază de date): YA-CONTEST scrie direct în fișierul QLog. **File qlog.db** (Fișier qlog.db) gol = cel implicit: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Răsfoiește…) pentru alt fișier. Înainte de a scrie, YA-CONTEST verifică versiunea schemei logului (încercată până la 45) și coloanele necesare: dacă nu le recunoaște nu scrie și o spune. Cu **Copia di sicurezza** (Copie de siguranță) pornită, înainte de prima scriere din fiecare sesiune copiază qlog.db lângă original (`qlog.db.yacontest-data-ora.bak`, se păstrează ultimele 5). **Prova** (Test) deschide fișierul doar în citire și îi arată schema.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST trimite fiecare QSO cum îl trimite WSJT-X la **Indirizzo UDP di QLog** (Adresa UDP a QLog) (implicit 127.0.0.1:2237; în QLog: Setări › WSJT-X). Este metoda cea mai sigură cât timp QLog e deschis: QLog înregistrează singur QSO-ul, cu profilul lui de stație. Dacă și YA-CONTEST primește de la WSJT-X pe 2237, schimbă unul dintre cele două porturi.

Ce trece: indicativ, dată și oră, frecvență, bandă, mod și submod, rapoarte, schimb trimis și primit (STX/SRX și STX_STRING/SRX_STRING), locator și distanță dacă există, CONTEST_ID (numele Cabrillo al concursului), operator, indicativul și locatorul stației, țara DXCC, continent, zonele CQ și ITU (din cty.dat), putere, comentariu. Câmpurile ADIF fără o coloană în QLog (ca schimbul complet din YA-CONTEST) merg în câmpul «fields» al QLog și ies din nou în exporturile lui ADIF.

> ⚠ Atenție: Cu metoda Database și QLog deschis, QSO-urile sunt imediat în fișier, dar tabelul logului din QLog nu se actualizează singur: QLog recitește tabelul când schimbi filtrul sau cauți, când înregistrezi un QSO în QLog sau la repornire. YA-CONTEST scrie doar rânduri noi și nu le atinge niciodată pe cele din QLog: **corecturile și ștergerile făcute în YA-CONTEST nu ajung în QLog** (cu niciuna dintre metode); trebuie repetate în QLog.

## 14. Exporturi și trimiterea logului

Meniul **File › Esporta** (Fișier › Exportă):

| Opțiune | Fișier |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = ziua primului QSO), Cabrillo 3 cu antetul și categoria concursului, punctajul declarat și QTC-urile. Se deschide aceeași fereastră ca la **Prepara il Cabrillo per l'invio** (Pregătește Cabrillo pentru trimitere) |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | câte un fișier pe bandă (REG1TEST), niciodată benzi diferite în același fișier: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, în dosarul pe care îl alegi; dacă regulamentul cere un nume propriu, se folosește acela (Romagna: `NOMINATIVO_432F.edi`); modul fiecărui QSO în SSB/CW se deduce din cele două rapoarte (2 cifre = fonie, 3 cifre = CW): 1 SSB, 2 CW, 3 transmis SSB și primit CW, 4 transmis CW și primit SSB. Pentru un QSO mixt e suficient să corectezi raportul primit. Rapoartele care se termină cu s, a sau m (59s, 55a) rămân cum le-ai scris și nu schimbă modul |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (Etichete QSL, CSV pentru tipărire) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Rezumatul punctajului…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO-uri, puncte și multiplicatori pe bandă, dubluri, QTC, ODX, punctaj |

Particularități ale Cabrillo, conform regulamentelor:

- LOCATION: statul sau secția pentru SUA și Canada, «DX» pentru ceilalți; pentru ARI Sezioni și 40/80 codul ASC (sau NM);
- RST în schimb doar dacă concursul îl prevede;
- numărul de ordine recepționat pe 3 cifre («7» → «007»);
- referințele IOTA în forma cu cratimă (EU-031) în concursurile cu câmp IOTA;
- coloana emițătorului pentru WRTC, pentru multi-two și pentru multi-single care admit stația mult;
- CQ WW RTTY: «DX» pentru stațiile din afara SUA și Canadei; IOTA: CATEGORY-DXPEDITION.

**Import.** **File › Importa › Log Cabrillo, ADIF o EDI…** (Fișier › Importă › Log Cabrillo, ADIF sau EDI…) arată mai întâi un rezumat al tuturor fișierelor alese: indicativul, datele, QSO-urile noi și cele deja în log, și avertismentele (alt concurs, alt indicativ, în afara orarului). Cu **Importa** (Importă) programul face o copie a logului lângă original și adaugă QSO-urile, sărind peste cele deja prezente (același indicativ, bandă, mod și minut; dacă în fișier sunt două în același minut și în log unul singur, celălalt intră). În concursurile WAE, din Cabrillo (și din cel al N1MM) intră și **QTC-urile**, primite și trimise, fără a le repeta pe cele care există deja. **File › Importa › Definizione di contest N1MM (.udc)…** (Fișier › Importă › Definiție de concurs N1MM) adaugă un concurs (salvat în `contest` în profil): verifică punctele și multiplicatorii, UDC nu le descrie pe toate. **Modifica › Annulla ultima modifica al log** (Editare › Anulează ultima modificare a logului) elimină totul odată, inclusiv QTC-urile, și pe celelalte posturi.

**Importul unui fișier EDI.** În rezumat, un QSO este deja în log dacă are aceeași stație și bandă la cel mult 10 minute (unde modul contează pentru dubluri, CW și fonie sunt două QSO-uri). Rândurile `ERROR` rămân în afară.

Trimiterea logului către organizator se face de pe site-ul acestuia sau prin e-mail, cu fișierul Cabrillo (sau EDI) exportat.

### Pregătirea fișierului Cabrillo pentru trimitere

**File › Prepara il Cabrillo per l'invio…** (Fișier › Pregătește Cabrillo pentru trimitere…) verifică din nou logul și pregătește fișierul, într-o singură fereastră:

- **categoria** aleasă și celelalte posibile, cu QSO-urile, punctele, multiplicatorii și punctajul fiecăreia și câte QSO-uri ar rămâne în afară; **Passa a questa** (Treci la aceasta) o schimbă;
- **punctajul declarat**: cel al categoriei tale, nu al întregului log (dacă de exemplu ești în categoria de 20 m, contează doar banda de 20 m);
- **unde se trimite** și termenul, calculat din regulament: verifică-l pe site-ul concursului;
- **semnalările**: date lipsă (nume, e-mail, operatori), schimburi incomplete, zone 00, QSO-uri în afara orarului, benzi sau moduri neprevăzute și ce găsește verificarea regulamentului. Dublu clic pe un rând: corectezi QSO-ul.

**Salva il Cabrillo…** (Salvează Cabrillo…) scrie fișierul; se poate salva și dacă rămân semnalări. **Ricontrolla** (Reverifică) reface calculul. **Log inviato** (Log trimis) marchează în log că l-ai trimis și se scoate apăsând din nou; există și în fereastra logurilor EDI.

**File › Quale categoria?…** (Fișier › Ce categorie?…) arată doar comparația între categorii, și în timpul concursului. Verificarea se oprește acolo sau în **Dati e categoria** (Date și categorie): atunci punctajul declarat este cel al întregului log.

**Loguri încă de trimis.** La pornire o fereastră amintește logurile de concurs terminate și încă nemarcate ca trimise, cu termenul și timpul rămas (până la 7 zile după): **Apri il log** (Deschide logul), **Log inviato** (Log trimis) sau **Ricordamelo la prossima volta** (Amintește-mi data viitoare). Se oprește din aceeași fereastră sau din **Dati e categoria** (Date și categorie).

### Pregătirea logurilor EDI pentru trimitere

**File › Prepara i log EDI per l'invio…** (Fișier › Pregătește logurile EDI pentru trimitere…) scrie imediat câte un fișier EDI pentru fiecare bandă lucrată în `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (în versiunea portabilă în `profilo/EDI`; cu **Cambia cartella…** (Schimbă dosarul…) alegi altul), plus raportul `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, și le verifică așa cum fac roboții de corectare (robotul IARU/ARI, VHFcc, rapoartele UBN). Sus, rezumatul pe bandă: QSO-uri, dubluri, puncte, punctaj, ODX, secțiune și categorie. Dedesubt, semnalările, bandă cu bandă și întâi erorile: locatoare lipsă, invalide sau de 4 caractere; locator diferit de cel din bazele de date (call history, MasterVHF, CALL3, vhf.csv: se văd amândouă) sau de cel dat de aceeași stație pe altă bandă; locator egal cu al tău; frecvență în afara benzii fișierului; dubluri nemarcate; QSO-uri în afara datelor sau mai lungi decât durata concursului; RST și numere de ordine lipsă, nenumerice, repetate sau cu goluri; cod de mod care nu se potrivește cu RST-urile; indicative invalide; antet incomplet (PCall, PWWLo, PSect, PBand, RName, e-mail în RHBBS, operatori pentru multi-operator, TName); puncte, totaluri și ODX recalculate; distanțe neobișnuite pe microunde. În Europa locatorul nu se schimbă în timpul concursului: un QSO trimis cu alt locator, sau fișiere ale unor benzi diferite cu PWWLo diferite, sunt erori. Un clic pe o semnalare selectează QSO-ul în log (dublu clic pe log pentru a-l corecta); apoi **Ricontrolla e riscrivi** (Verifică din nou și rescrie). Dacă secțiunea din regulament nu a fost aleasă, fereastra o spune și **Dati e categoria…** (Date și categorie…) te lasă s-o alegi. **Apri cartella** (Deschide dosarul) arată fișierele gata de încărcat pe site-ul concursului. Dacă ai modificat manual un fișier EDI, programul nu îl rescrie singur: întreabă **Tieni il mio** (Păstrează-l pe al meu) sau **Riscrivi** (Rescrie). Un fișier păstrat rămâne cum este chiar dacă apoi corectezi logul; **Ricontrolla e riscrivi** întreabă din nou.

**Unde se trimite.** Sus se află adresa la care se trimit logurile, termenul și notele regulamentului, cu **Apri** (Deschide) ca să mergi la site sau la e-mail. Programul nu trimite nimic singur. Dacă benzile au termene în zile diferite, coloana **Entro il** (Până la), lângă fiecare bandă, spune data ei; sus și în mementoul de la pornire este cea mai apropiată. În grup, în IAC, există câte un fișier pentru fiecare operator și pentru fiecare bandă (capitolul 12).

**Secțiunea și datele stației.** Secțiunea se alege bandă cu bandă în tabel. **Stazione per banda…** (Stație pe bandă…) păstrează puterea, antena, înălțimea și stația radio ale fiecărei benzi și este valabilă pentru toate concursurile; o casetă goală ia data unică a stației. Dacă operatorii scriși în fișier nu sunt cei care au făcut QSO-urile, un rând o spune și **Usa chi ha fatto i QSO** (Folosește-i pe cei care au făcut QSO-urile) îi corectează; **Elenco della stazione** (Lista stației) revine la cea dinainte. Alegerile făcute bandă cu bandă sunt valabile doar pentru acel log; dacă schimbi secțiunea sau operatorii în **Dati e categoria** (Date și categorie), cele noi sunt valabile pe toate benzile.

**QSO-uri cu 0 puncte.** QSO-urile «Non contare» (Nu număra) ies ca rând `ERROR`. Cele făcute după sfârșit, peste cele 6 ore ale categoriei, fără locator sau cu locatorul de 4 caractere unde sunt necesare 6, rămân în fișier cu 0 puncte, în afara totalurilor.

Verificarea semnalează și: un indicativ nevăzut până acum și aproape identic cu unul cunoscut din același locator, un locator diferit de cel obișnuit al unei stații, indicative de peste 14 caractere, rânduri de peste 75 de caractere, litere cu diacritice, intrări repetate sau în altă ordine în antet.

### Statistici și verificarea logurilor

**Fișier › Statistici și verificarea logurilor…** creează pagini web de publicat: punctaj, QSO pe oră și pe bandă, continente, multiplicatori, țări și o hartă care se poate mări, cu țări DXCC, call areas, pătrate și grupuri IOTA. În concursurile cu locator există și distanțele și cele mai îndepărtate QSO-uri. Paginile se deschid și fără Internet și se copiază așa cum sunt pe orice spațiu web.

**Concursul deschis**: pagina logului tău.

**Un dosar de loguri**: logurile Cabrillo, EDI sau `.yalog` ale mai multor stații, de exemplu cele primite de organizatorul unui concurs. Programul recunoaște concursul, recalculează punctajele și caută fiecare QSO în logul corespondentului. Rezultatele sunt:

| Rezultat | Semnificație |
|---|---|
| confirmat | cele două loguri concordă |
| neverificabil | cealaltă stație nu a trimis logul: QSO-ul contează |
| indicativ greșit | QSO-ul este în logul unei stații cu un indicativ aproape identic: anulat |
| schimb greșit | schimbul notat nu este cel transmis: anulat |
| nu este în celălalt log | cealaltă stație a trimis logul, dar QSO-ul nu există în el: anulat |
| bandă diferită | cele două stații l-au notat pe benzi diferite: anulat |
| oră diferită | cele două ore sunt prea depărtate: QSO-ul contează, cu un avertisment |
| neadmis | în afara orarului, bandă neprevăzută sau nepermis de regulament: anulat |

Diferența de oră admisă și penalizarea se aleg în fereastră. RST nu se compară. Rândurile QTC din WAE nu se încrucișează. Clasamentul este un calcul al programului, nu rezultatul oficial al concursului.

**Comparație între 2–4 loguri din același concurs**: o pagină cu punctajul și QSO oră de oră, QSO și multiplicatori pe bandă, pauzele și stațiile lucrate de unul singur. Pentru fiecare stație enumeră multiplicatorii ratați, cu ora și indicativul celor care i-au lucrat. Merg și logurile tale din ani diferiți. Pagina conține toate QSO din logurile comparate: public-o numai dacă autorii lor sunt de acord.

Sub harta fiecărei stații, **Revezi concursul** arată legăturile în ordinea în care au venit; cu cursorul se ajunge la o oră precisă.

În concursurile CW verificarea enumeră și caracterele copiate greșit cel mai des, de exemplu 5 scris H: fiecăruia ale sale în raportul privat, ale tuturor pe pagina de start.

Rezultatul ajunge în `Documenti/YA-CONTEST/statistiche`: dosarul `sito` este de publicat; dosarul `rapporti-privati` are câte un fișier pentru fiecare stație cu greșelile ei și **nu trebuie publicat**: se trimite fiecăruia al lui. În pagini nu există nume, e-mailuri, adrese sau locatoare precise ale stației, doar pătratul (JN70).

Grupurile IOTA apar pe hartă dacă ai descărcat lista (**Setări › Baze de date**): pline cele lucrate pe banda aleasă, doar cu contur cele lucrate pe alte benzi. În pagini ajung doar grupurile lucrate, nu lista.

Același lucru fără ferestre, din linia de comandă:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

Prima comandă are nevoie doar de `--statistiche`, a doua de două loguri; restul se poate omite.

## 15. Setări, câte o fereastră pe rând

### Benzile acestui post

Se deschide singură prima dată pe fiecare PC, niciodată în timpul unui concurs, și se redeschide din **Impostazioni › Bande di questa postazione…** (Setări › Benzile acestui post…; și din meniul **Aiuto** (Ajutor)). Bifează benzile pe care le poți folosi de aici: celelalte dispar din butoane, din avertismentele de spot și din tabele, dar nu se blochează.

- Dacă stația trece pe o bandă nealeasă, programul o urmează, înregistrează și o spune o dată, cu **Aggiungila** (Adaug-o) sau **Nascondi** (Ascunde).
- QSO-urile deja din log se văd și contează mereu.
- Dacă închizi fereastra fără să răspunzi, rămân toate benzile.
- Ca să vezi mereu totul, oprește **Impostazioni › Nascondi le bande che questa postazione non usa** (Setări › Ascunde benzile pe care acest post nu le folosește).

### Verificare ghidată

La o instalare nouă se deschide singură la prima pornire; cine actualizează vede în schimb, o singură dată, un ghid scurt doar cu **opțiunile noi**. Nu se deschide în timpul unui concurs. Se redeschide când vrei din **Aiuto › Verifica guidata delle impostazioni…** (Ajutor › Verificare ghidată a setărilor…), iar cel scurt din **Aiuto › Opzioni nuove di questa versione…** (Ajutor › Opțiuni noi ale acestei versiuni…). Se văd doar pașii utili pentru benzile și echipamentele tale; **Mostra tutto** (Arată tot) îi arată pe toți 16:

| Pas | Ce verifică |
|---|---|
| Lingua (Limbă) | limba meniurilor și a ferestrelor |
| Stazione (Stație) | indicativul și locatorul |
| Bande di questa postazione (Benzile acestui post) | benzile pe care le folosești de pe acest PC și dacă modulul VHF se deschide singur |
| Radio (Stație radio) | conexiunea CAT, cu proba «leggi frequenza e modo» (citește frecvența și modul; doar citește) |
| Trasmissione (Emisie) | PTT, CW și RTTY, cu o probă în eter |
| Audio | placa de sunet a stației, cu măsurarea nivelului (doar ascultare) |
| Messaggi F1–F6 (Mesaje F1–F6) | primele șase mesaje |
| Avvisi in gara (Avertismente în concurs) | mod sau bandă nepermise, sfârșitul concursului, vocile deja lucrate cu gri |
| Contest VHF (Concursuri VHF) | locatoare, QSO-uri neterminate, spațiu pentru CQ și configurarea ghidată a modulului VHF |
| Cluster e rete (Cluster și rețea) | cluster, punctaj online și celelalte servicii |
| Rotore e amplificatore (Rotor și amplificator) | doar dacă le comanzi de la PC: benzile fiecărui rotor, limita cursei, sectoarele interzise și proba de 10° |
| Banche dati e ora (Baze de date și oră) | cty.dat, MASTER.SCP și ceasul PC-ului |
| Copia di sicurezza (Copie de siguranță) | dosarul copiilor logului |
| Aggiornamenti (Actualizări) | dacă să le caute și să le instaleze singur |
| Funzioni facoltative (Funcții opționale) | scriere liberă, Spațiu care sare peste rapoarte, reascultarea ultimelor 30 de secunde, spoturi îndepărtate ascunse: toate oprite implicit |
| Riepilogo (Rezumat) | ce mai rămâne de verificat |

Lângă fiecare pas este ✓ (în regulă), **!** (de verificat) sau **–** (nefolosit). **Avanti** (Înainte; și Enter) și **Indietro** (Înapoi) te mută; **Salta questo passo** (Sari peste acest pas) merge mai departe, iar rezumatul ți-l amintește; **Finisci dopo** (Termină mai târziu; sau Esc) închide, iar la pornirea următoare se reia de acolo; **Non mostrarla più** (Nu o mai arăta) o oprește. Opțiunile sunt cele din ferestrele acestui capitol: ghidul deschide aceleași ferestre. La prima pornire se oprește și din **Impostazioni › Verifica guidata al primo avvio** (Setări › Verificare ghidată la prima pornire). În ghidul scurt **Finisci dopo** (Termină mai târziu) reține pasul, dar nu se redeschide singur: îl regăsești în **Aiuto** (Ajutor). Se oprește din **Impostazioni › Opzioni nuove dopo un aggiornamento** (Setări › Opțiuni noi după o actualizare).

> ⚠ Atenție: La pasul **Trasmissione** (Emisie) butonul TUNE emite cu adevărat, pentru secundele alese. Conectează mai întâi o sarcină artificială sau pune puterea la minimum pe o frecvență liberă din banda antenei tale. Pornește doar cu un clic sau cu bara de spațiu, niciodată cu Enter; Esc îl oprește. La pasul **Rotore e amplificatore** (Rotor și amplificator) butonul **Prova: gira di 10°** (Probă: rotește cu 10°) mișcă antena cu adevărat, doar cu un clic; **STOP** o oprește.

### Stazione (Stație)

| Casetă | Ce face |
|---|---|
| Nominativo (Indicativ) | indicativul tău |
| Locatore (6 caratteri) (Locator, 6 caractere) | pentru distanțe, azimut și concursuri VHF |
| Zona CQ, Zona ITU | deduse din indicativ (cty.dat) la fiecare schimbare; schimbă-le doar dacă lucrezi din altă zonă |
| Sezione / stato (ARRL, RAC…) (Secție / stat) | statul sau secția pentru SUA și Canada; toți ceilalți «DX», care se completează singur |
| Provincia (Provincie) | prescurtarea provinciei (ex. NA): ARI DX, 40/80, concursuri italiene |
| Codice ASC Sezione ARI (Cod ASC al secției ARI) | ex. C08: intră în câmpul LOCATION pentru ARI Sezioni și 40/80; gol = nemembru (NM) |
| Club e numero socio (Club și număr de membru) | pentru concursurile de club (ex. INORC 123, MF 456); gol = număr de ordine |
| Riferimento IOTA (Referință IOTA) | doar dacă emiți de pe o insulă (ex. EU-031) |
| Potenza (W) (Putere) | |
| Antenna (Antenă) | |

Cu OK concursul se redeschide și punctele se recalculează.

### Radio, keyer e audio (Stație, keyer și audio)

**Radio (CAT con Hamlib)** (Stație, CAT cu Hamlib)

| Casetă | Implicit | Ce face |
|---|---|---|
| Collegamento (Conexiune) | nessuna radio (nicio stație) | capitolul 10 |
| Radio (Stație) | | modelul din lista Hamlib |
| Porta COM del CAT (Port COM pentru CAT) | | doar pentru port COM/USB |
| Indirizzo IP della radio (Adresa IP a stației) | | doar pentru rețeaua LAN |
| Porta di rete (Port de rețea) | 0 | 0 = standard (Icom 50001, Kenwood 60000) |
| Utente della radio (Utilizatorul stației) | | Icom: utilizatorul din meniul Rețea al stației; Kenwood: administrator sau utilizator KNS |
| Password della radio (Parola stației) | | |
| Audio dalla rete (Audio din rețea) | oprit | recepție și emisie audio prin LAN |
| Account Kenwood (Cont Kenwood) | administrator | debifat = utilizator înregistrat KNS (TS-990S are un singur cont) |
| Velocità (Viteză) | 19200 | baud pentru portul CAT |
| Porta condivisa (ponte interno) (Port partajat, punte internă) | pornit | necesar când CAT, PTT și manipularea stau pe același port |
| Indirizzo rigctld (Adresa rigctld) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Dosarul Hamlib) | gol | gol = libhamlib în dosarul programului și în căile standard |
| DATA significa (DATA înseamnă) | după concurs | ce înseamnă modul DATA al stației: după concurs, RTTY sau SSB (capitolul 10) |
| Se il CAT cade (Dacă CAT-ul cade) | pornit | frecvența cu roșu, confirmarea benzii la primul QSO și QSO-uri marcate pentru revăzut (capitolul 10) |

**Tasto Invio** (Tasta Enter; capitolul 5)

| Casetă | Implicit | Ce face |
|---|---|---|
| Con Invio (Cu Enter) | ESM | ESM ca în N1MM, sau stil CT/QARTest |
| Scrittura libera (Scriere liberă) | oprit | tot QSO-ul în câmpul indicativului, în orice ordine (capitolul 5) |
| Con Spazio (Cu Spațiu) | oprit | Spațiu sare peste rapoartele deja scrise (59, 599); Tab trece întotdeauna prin toate câmpurile |
| Run/S&P automatico (Run/S&P automat) | pornit | F1 trece în RUN; rotind VFO-ul departe de CQ se trece în S&P; doar în HF |
| Cambio di stazione in S&P (Schimbarea stației în S&P) | pornit | la rotirea VFO-ului indicativul încă nechemat se scoate din câmp; doar în HF, peste 300 Hz în CW și RTTY și 1 kHz în fonie |
| Paese sconosciuto (Țară necunoscută) | pornit | avertizează dacă cty.dat nu cunoaște indicativul |
| Con e senza /P (Cu și fără /P) | pornit | avertizează dacă stația este deja în log cu sau fără /P, /QRP, /M, /A |
| Manca un pezzo (Lipsește o bucată) | pornit | cu ESM în RUN, în concursurile cu locator, Enter cere doar ce lipsește: LOC? sau NR? |
| Doppi in RUN (Dubluri în RUN) | pornit | cu ESM Enter lucrează și dublurile; oprit, trimite tasta cu «QSO B4» (implicit F7) |
| Modo o banda non ammessi (Mod sau bandă nepermise) | pornit | avertisment sub câmpuri, după banda folosită; QSO-ul se înregistrează oricum |
| Fine della gara (Sfârșitul concursului) | pornit | numărătoare în ultimele 15 minute; QSO-urile făcute după valorează 0 |
| QSO a metà in VHF (QSO-uri neterminate în VHF) | pornit | de la 50 MHz în sus Alt+A le pune în lista «Da finire» (De terminat) |
| Operatori in gruppo (Operatori în grup) | pornit | în IAC, rândul «Operatore» (Operator) sub câmpuri și stațiile de refăcut (capitolul 12) |
| Locatore mai sentito (Locator neauzit) | pornit | marchează QSO-urile cu locatorul propus și neconfirmat |
| Locatore e paese (Locator și țară) | pornit | avertizează dacă în acel pătrat nu se cunosc stații din acea țară; nu în concursurile via Lună |
| Nominativi in attesa in CW (Indicative în așteptare în CW) | oprit | în RUN, cu un indicativ în așteptare, Enter încheie QSO-ul și îl cheamă pe următorul într-un singur mesaj |
| QSO incompleto (QSO incomplet) | avertizează că QSO-ul nu este valid | cu Ctrl+Enter: întreabă, sau salvează și consumă numărul |

**Trasmissione** (Emisie)

| Casetă | Implicit | Ce face |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (Întârziere PTT → CW) | 50 | 0–1000; se schimbă pe bandă în Tabella per banda (Tabel pe benzi) |
| Ritardo PTT → RTTY (ms) (Întârziere PTT → RTTY) | 150 | 0–2000 |
| Coda del PTT (ms) (Coada PTT) | 30 | 0–2000; se schimbă pe bandă în Tabella per banda (Tabel pe benzi) |
| Trasmissione letta dalla radio (Emisie citită de la stație) | pornită | întreabă stația dacă emite, și cu PTT-ul microfonului sau cu pedala; oprește-o dacă stația apare mereu în emisie |
| IC-9700: MAIN e SUB (IC-9700: MAIN și SUB) | pornit | logul, numerele și rotorul rămân pe MAIN (capitolul 10); oprit, urmează receptorul ales pe stație |
| Tempo massimo di trasmissione (s) (Timp maxim de emisie) | 120 | 0–3600; oprește mesajele și PTT-ul programului rămase în aer. 0 = nicio limită, sub 15 se aplică 15 (capitolul 10) |
| Porta PTT (DTR/RTS) (Port PTT) | gol | capitolul 10 |
| Manipolazione CW (Manipulare CW) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (Port CW / Winkeyer) | gol | gol = portul PTT dacă PTT-ul este pe DTR/RTS al altui port (interfață cu două linii: DTR = CW, RTS = PTT), altfel portul CAT |
| Velocità CW (WPM) (Viteză CW) | 28 | 10–60; apoi se schimbă cu PgUp/PgDn |
| Peso del CW (Ponderea CW) | 50 | 25–75 |
| Audio e PTT via TCI (Audio și PTT prin TCI) | oprit | SunSDR / ExpertSDR: mesaje vocale, AFSK și TUNE în RTTY prin TCI, inclusiv PTT |
| Indirizzo TCI (host:porta) (Adresa TCI, host:port) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE, secunde) | 5 | 1–60 |
| Numeri tagliati in CW (Numere prescurtate în CW) | solo 5NN | «solo 5NN» (doar 5NN), «5NN, 0 → T», «5NN, 0 → T, 9 → N» în numărul de ordine trimis (ex. 001 → TT1) |
| Trasmissione RTTY (Emisie RTTY) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (Port FSK) | gol | capitolul 8 |
| Tono mark (Hz) (Ton mark) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter**: Beacon (Baliză; implicit pornit), butonul **Tabella per banda…** (Tabel pe benzi…; transverter, amplificator, timpii PTT și preamplificatorul fiecărei benzi), SDR pe FI a stației și transverterul SDR-ului: capitolul 10.

**Filtri della radio** (Filtrele stației)

| Casetă | Implicit | Ce face |
|---|---|---|
| Filtro per ogni modo (Filtru pentru fiecare mod) | pornit | la fiecare schimbare de mod stația ia filtrul modului respectiv |
| CW, stretto / largo (Hz) (CW, îngust / larg) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, îngust / larg) | 250 / 500 | 200–3000, în jurul tonurilor |
| SSB, stretto / largo (Hz) (SSB, îngust / larg) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (Recepție CW)

| Casetă | Implicit | Ce face |
|---|---|---|
| Decodificatore CW (Decodor CW) | pornit | text CW de la intrarea audio |
| DeepCW | pornit unde există | gri dacă modelul sau ONNX Runtime lipsesc (pachetul Windows 7) |
| Numeri abbreviati (Numere prescurtate) | pornit | în numărul de ordine recepționat N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (Filtrul CW al stației) | 500 | lățimea folosită când stația nu o comunică pe a ei: decodorul caută acolo, iar cascada o afișează |
| Pitch CW (Hz) | 600 | tonul CW la recepție setat pe stație |
| Nominativo dal decodificatore (Indicativ din decodor) | pornit | în S&P indicativul recunoscut ajunge singur în câmpul gol; în RUN este doar propus |
| Decodifica guidata da MASTER.SCP e call history (Decodare ghidată de MASTER.SCP și call history) | pornit | indicativele decodorului și ale skimmerelor (CW și RTTY) comparate cu MASTER.SCP, call history, log și band map; cele nesigure cu «?», textul primit nu e rescris niciodată |
| Skimmer audio (banda passante del ricevitore) (Skimmer audio, banda de trecere a receptorului) | pornit | decodează împreună toate CW-urile din filtrul stației și le pune în band map (SKM) |
| Canali dello skimmer audio (Canale ale skimmerului audio) | 8 | semnale decodate împreună (1–16) |
| SNR minimo dello skimmer audio (dB) (SNR minim al skimmerului audio) | 10 | 4–30; mai mic = mai multe semnale slabe, dar mai multe erori |

**Audio**: **Ingresso (dalla radio)** (Intrare, de la stație) și **Uscita (verso la radio)** (Ieșire, spre stație), implicit plăcile implicite. Apoi **reducerea zgomotului în SSB** (RNNoise, oprită implicit), **Uscita per l'ascolto** (Ieșire pentru ascultare: căștile sau difuzoarele **PC-ului**; audio curățat se aude doar acolo, nu de la stație; pentru reascultare trebuie aleasă), **Miscela** (Amestec, 70 %) și **Riserva audio** (Rezervă audio, 30 ms), **Riascolto degli ultimi 30 secondi** (Reascultarea ultimelor 30 de secunde, oprită implicit) și **Registratore dei QSO** (Înregistrator de QSO-uri): capitolul 9.

**Schermo** (Ecran): **Disegno software** (Desenare software) pentru fereastră neagră, pâlpâire sau blocări cu drivere video vechi; se aplică de la următoarea pornire.

**Amplificatore** (Amplificator): Modello (Model), Porta COM dell'ampli (Port COM al amplificatorului), Velocità (Viteză; 0 = standardul modelului), Indirizzo IP (Adresă IP; amplificator în rețea; gol = port COM), Porta di rete (Port de rețea; 0 = standard), Banda automatica (Bandă automată; implicit pornit), Pannello SPE Expert (Panou SPE Expert; implicit pornit).

**SO2R (dispositivo OTRSP)** (SO2R, dispozitiv OTRSP): Dispositivo (Dispozitiv; implicit niciunul), Porta COM del dispositivo (Portul COM al dispozitivului), Velocità (Viteză; 9600), Cuffie (Căști; implicit doar stația cu focus), Banda al dispositivo (Banda la dispozitiv; oprit) și butonul **Prova manuale…** (Test manual…). Detalii în capitolul 10, «SO2R: dispozitiv OTRSP».

**Rotoare de antenă**: fereastră separată (**Setări › Rotoare de antenă…**), cu fila Opțiuni (rotire automată, avertisment în afara lobului, sectoare interzise cu roșu) și patru file Rotor (capitolul 10).

### Rete (Rețea)

| Secțiune | Casete |
|---|---|
| Cluster / RBN / skimmer | Cluster (listă sau adresă proprie), Indirizzo tuo n. 1 e n. 2 (Adresa ta nr. 1 și nr. 2), Connetti all'avvio (Conectare la pornire) |
| Band map | ordine, spații libere cu culoare și distanțe; Tieni gli spot scritti da persone (Păstrează spoturile scrise de oameni, 30 de minute) și Tieni gli spot automatici (Păstrează spoturile automate, 30 de minute), de la 5 la 240; distanța CQ-ului de la 50 MHz în sus, față de o voce slabă (3000 Hz) și față de una foarte puternică (10000 Hz); Frequenza di chiamata (Frecvență de apel: avertisment, pornit); Distanza per «Nascondi oltre… km» (Distanță pentru «Ascunde peste… km», 800) (capitolul 11) |
| Altri programmi (Alte programe) | Messaggi UDP come N1MM, Destinazione e RadioInfo subito oltre (Hz) (Mesaje UDP ca N1MM, Destinație și RadioInfo imediat peste, Hz); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (De pe alt PC, oprit), Porta UDP (Port UDP), Indirizzo multicast (Adresă multicast) |
| Punteggio online (Punctaj online) | Questo contest (Acest concurs), Tutti i contest (Toate concursurile), Ogni (minuti) (La fiecare, minute), contestonlinescore.com cu Nominativo și Password COSB (Indicativ și Parolă COSB), contestscope.com, contest.run cu Utente și Password (Utilizator și Parolă), Altri server (Alte servere) cu Utente și Password, Ultimo invio (Ultima trimitere) și Invia ora (Trimite acum) |
| Aggiornamento automatico (Actualizare automată) | Cerca da solo le versioni nuove (Caută singur versiunile noi); Versione nuova (Versiune nouă: descarc-o și instaleaz-o când închid programul); Questa installazione (Această instalare): tipul, ultima verificare și eventuala comandă manuală (capitolul 2) |
| Backup (Copie de rezervă) | Cartella di copia (Dosar de copiere); Senza cartella (Fără dosar: propune-l când deschid un concurs nou); Log di una versione più nuova (Log al unei versiuni mai noi: avertisment, pornit) |
| Club Log | Invia i QSO (Trimite QSO-urile), Anche nei contest (Și în concursuri), E-mail, Password (Parolă), Nominativo del log (Indicativul logului), Chiave API (Cheie API) |
| QRZ.com | Cerca i nominativi (Caută indicativele), Utente (Utilizator), Password (Parolă), Invia i QSO al logbook (Trimite QSO-urile în logbook), Anche nei contest (Și în concursuri), Chiave API del logbook (Cheia API a logbook-ului) |
| QLog | Invia i QSO a QLog (Trimite QSO-urile la QLog), Metodo (Metodă: Database sau UDP), File qlog.db (Fișier qlog.db) și Sfoglia (Răsfoiește), Copia di sicurezza (Copie de siguranță), Schemi più recenti (Scheme mai noi), Indirizzo UDP di QLog (Adresa UDP a QLog), Prova (Test) |
| Multi-operatore (Multi-operator) | Collega più postazioni (Conectează mai multe posturi), Questa postazione (Acest post), Nome (Nume), Indirizzo della principale (Adresa postului principal), Porta TCP (Port TCP), Parola segreta (Parolă secretă), PC di fiducia (PC-uri de încredere), Regole di trasmissione (Reguli de emisie), Trasmettitore (Emițător); Rete caduta (Rețea căzută: banda de sus, pornită); TX VIETATO (TX INTERZIS: panoul roșu de deasupra logului, pornit); CQ automatico e QSO degli altri (CQ automat și QSO-urile celorlalți, pornit) |

Semnificația este în capitolele 11, 12 și 13.

### Macro e messaggi vocali (Macro-uri și mesaje vocale)

Secțiunile **Macro CW** și **Macro RTTY** (câte 12 rânduri; în secțiunea RTTY și **A capo automatico**, Rând nou automat) și **Fonia (SSB)** (Fonie), fiecare și **in S&P** (în S&P; opțională: gol = același mesaj ca în RUN): capitolele 6 și 9. Cu clic dreapta pe un buton F se schimbă un singur mesaj.

### Meniurile pe scurt

| Meniu | Opțiuni |
|---|---|
| File (Fișier) | Concurs nou, Deschide log, Logul stației, Deschide dosarul logurilor; **Esporta** (Exportă: Cabrillo, ADIF, EDI, CSV, etichete QSL, rezumat); **Importa** (Importă: log Cabrillo, ADIF sau EDI, definiție N1MM, macro-uri N1MM); Trimite QSO-urile la LoTW și QRZ; Copiază acest concurs în logul stației; Trimite tot logul la Club Log; Trimite tot logul la QLog; Pregătește logurile EDI pentru trimitere; Pregătește Cabrillo pentru trimitere; Ce categorie?; Verificarea regulamentului; Ieșire (Alt+E); Statistici și verificarea logurilor |
| Modifica (Editare) | Anulează ultima modificare a logului (Ctrl+Maiusc+Z); Modifică QSO-ul selectat sau ultimul (Ctrl+Maiusc+S); Șterge QSO-ul selectat (Canc); Nu număra / numără din nou QSO-ul selectat (X-QSO); Întreabă înainte de ștergere da/nu; Pune în așteptare indicativul scris (Alt+A); Notă pentru QSO-ul în curs (Alt+N); Schimbă raportul primit (Alt+V); Schimbă raportul trimis (Alt+Maiusc+V) |
| Visualizza (Vizualizare) | Multiplicatori pe bandă și pe mod (Ctrl+M); Ore de activitate și pauze (Ctrl+O); Evoluția rate-ului (Ctrl+R); Posturi în rețea și mesaje (Alt+J); Scrie un mesaj posturilor (Alt+G); Punctaj (Alt+S); Afișează/ascunde band map (Ctrl+A); Panadapter (SDRplay / IC-7610); Log sus și spectru jos; Deschide modulul VHF; Reducerea zgomotului în SSB (Ctrl+Shift+N); Filtrul stației îngust / larg (Ctrl+Shift+F); Hartă în concursurile VHF da/nu; Rânduri în log (toate, ultimele 5, 10, 15, 20); Aranjarea panourilor; Fonturi și mărime; **Tema** (Temă: cele șase teme din NBMODES plus Arancione, Verde și Rosso); Deschideri de bandă (din spoturi); Unde sunt auzit (RBN) |
| Impostazioni (Setări) | Stație; Datele și categoria acestui concurs; Operatori, fiecare cu indicativul lui; Verificare ghidată la prima pornire da/nu; Opțiuni noi după o actualizare da/nu; Benzile acestui post; Ascunde benzile pe care acest post nu le folosește da/nu; Modulul VHF se deschide singur în concursurile VHF da/nu; Stație, keyer și audio; Rotoare de antenă; Rețea; Macro-uri și mesaje vocale (cu butonul pentru dosarul `voce`); **Banche dati** (Baze de date: descarcă cty.dat și MASTER.SCP, deschide dosarul `dati`, lista IOTA: pagina de descărcări și dosarul, reîncarcă bazele de date) |
| Aiuto (Ajutor) | Manual de utilizare (Maiusc+F1; căutare în text Ctrl+F, rezultatul următor F3), Manual în PDF, Taste rapide (Alt+H); Verificare ghidată a setărilor; Opțiuni noi ale acestei versiuni; Benzile acestui post; Regulamente schimbate, Verifică acum regulamentele; Actualizările programului (Verifică acum, Instalează acum, Revino la versiunea anterioară, verificare automată, instalare la închidere, versiuni de test); fișier de diagnostic; Informații și credite; Jurnal detaliat |

## 16. Taste rapide

| Tastă | Ce face |
|---|---|
| Enter | ESM sau înregistrare în stil CT (capitolul 5); după un clic pe log revine la câmpul indicativului |
| Ctrl+Enter | înregistrează chiar dacă un câmp nu trece verificarea; cu schimbul incomplet întreabă (capitolul 5) |
| Spațiu, Tab | câmpul următor, inclusiv rapoartele; cu scrierea liberă, în indicativ Spațiu separă bucățile |
| Shift+Tab | câmpul anterior |
| Alt+V / Alt+Shift+V | merge la raportul primit / trimis, cu a doua cifră deja selectată |
| Ins | indicativul lui + schimbul (în fonie F5 + F2); cu câmpul gol repetă schimbul ultimului QSO |
| + (și de pe tastatura numerică) | stil CT: F3 (TU) și înregistrează |
| F1–F12 | macro-uri CW/RTTY sau mesaje vocale |
| Esc | oprește emisia (și TUNE și coada mesajelor vocale), oriunde ar fi focusul |
| Ctrl+F1 / Ctrl+F2 | modul următor / anterior dintre cele ale concursului (ca în QARTest) |
| Alt+F1 / Alt+F2 | banda următoare / anterioară dintre cele ale concursului și ale acestui post |
| Alt+F9 / Alt+F10 | viteza CW −2 / +2 WPM |
| Ctrl+T | tune (doar în CW) |
| Ctrl+Home / Ctrl+End | primul / ultimul QSO din log |
| Alt+E | închide programul; în concurs, în emisie sau cu un QSO scris pe jumătate întreabă înainte (**Chiudi** (Închide) C, **Resta** (Rămâi) R) |
| Ctrl+A | afișează sau ascunde bandmap-ul / clusterul |
| Ctrl+O | ore de activitate și pauze (capitolul 5) |
| Ctrl+B / Ctrl+Shift+B | rotește rotoarele benzii spre stație / oprește toate rotoarele |
| Ctrl+Shift+F | filtrul stației îngust / larg în CW, RTTY și SSB (capitolul 10) |
| Ctrl+Shift+N | reducerea zgomotului în SSB (RNNoise) pornită / oprită; se aude doar în căștile conectate la PC (capitolul 9) |
| Alt+F3 | spot în cluster pentru indicativul din câmp; cu câmpul gol, pentru ultimul QSO cu frecvența lui, dacă are mai puțin de 10 minute |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: propriul indicativ pe frecvența curentă (cere confirmare unde programul știe că este interzis; în celelalte concursuri verifică tu) |
| Alt+T | comandă către cluster |
| Alt+N | notă pentru QSO-ul în curs (rămâne în log) |
| Ctrl+Shift+S | modifică QSO-ul selectat sau ultimul (numărul de ordine trimis) |
| Alt+R / Alt+S / Alt+Z / Alt+M | aduce în față panoul Punti (Puncte) (rate, sumar, zone, multiplicatori) |
| Ctrl+R | fereastra «Andamento del rate» (Evoluția rate-ului) (QSO pe oră, cele mai bune 60/10 minute, proiecție, obiectiv) |
| Ctrl+M | fereastra multiplicatorilor pe bandă și pe mod |
| Alt+W | șterge rândul de introducere |
| Alt+U | RUN / S&P |
| Ctrl+Q | revine la frecvența și la modul CQ-ului, în RUN |
| Alt+A | în RUN pune în așteptare indicativul scris și eliberează câmpul; de la 50 MHz în sus, dacă i-ai răspuns deja, îl pune printre QSO-urile de terminat |
| Alt+D | în grup, în IAC, cu **Copia dal log precedente** (Copiază din logul anterior) deschis: prima stație de refăcut intră în câmpuri (capitolul 12) |
| Alt+O / Alt+P / Alt+X | cu un avertisment al modulului VHF pe ecran, pe primul rând: Du-te, Răspunde, Mută, Încearcă din nou sau Scrie în chat / așteaptă 5 minute (doar sked) / închide |
| Alt+Y / Alt+Shift+Y | redă din nou ultimele 30 de secunde recepționate / le salvează într-un fișier (capitolul 9) |
| Alt+J, Alt+I | multi-operator: posturi în rețea și mesaje, deschide și închide (capitolul 12) |
| Alt+G | multi-operator: scrie un mesaj tuturor posturilor sau unuia singur |
| Ctrl+Shift+Z | anulează ultima modificare a logului |
| Ctrl+Z | sesiunea QTC (concursuri WAE): recepție, apoi emisie, apoi închisă |
| Alt+Q | fereastra QTC din WAE: recepție, sau trimiterea seriei din afara Europei |
| Shift+Alt+Q | cere «QTC?» în CW sau RTTY |
| Ctrl+K, Alt+K | în CW tastatura CW; în RTTY panoul de text liber |
| Ctrl+↑ / Ctrl+↓ | spotul anterior / următor care nu este dublură, nu este nesigur și nu e ascuns de filtre (trece în S&P; nu în timpul emisiei) |
| PgUp / PgDn | viteza CW ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotorul spre stație |
| Alt+Shift+L | rotorul, drumul lung |
| Del (pe log) | șterge QSO-ul selectat, după confirmare |
| Alt+H | fereastra tastelor rapide (și **Aiuto › Tasti rapidi**, Ajutor › Taste rapide) |

**Comandi nel campo nominativo** (Comenzi în câmpul indicativului) (ca în QARTest: se scriu și se confirmă cu Enter):

| Comandă | Efect |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | schimbă modul |
| BM | afișează sau ascunde bandmap-ul (= Ctrl+A) |
| RPT / NORPT | CQ automat pornit / oprit: cu RPT pornit, în RUN, F1 (sau Enter cu câmpul gol) pornește CQ-ul, care se repetă singur după o pauză de 3 s de la sfârșitul mesajului; se oprește imediat ce scrii un indicativ, dacă schimbi frecvența, cu Esc, cu alt macro, trecând în S&P, dacă mesajul nu pleacă sau cu NORPT |
| RPTn | ca RPT cu o pauză de n secunde (de ex. RPT5), care rămâne ca setare |
| CWABBREV sau CWA | cifre abreviate în numărul de ordine CW, fiecare comandă trece la pasul următor: niciuna → 0 = T → 0 = T și 9 = N |
| NOCWABBREV sau NOCWA | număr de ordine CW cu cifre (599 rămâne 5NN) |
| LEADINGZERO sau LZ / NOLEADINGZERO sau NOLZ | număr de ordine CW cu sau fără zerouri inițiale (001 / 1) |
| IMPORTCAB | importă un log Cabrillo, ADIF sau EDI |
| RUN / MULT | acest PC este RUN (TX1) sau MULT (TX2); cu un singur PC este valabil pentru QSO-urile care urmează, dacă categoria are două semnale |
| OPON | schimbă operatorul curent (intră în QSO-uri, și în cele din WSJT-X); la deschiderea altui log se revine la cel al stației. În IAC alege operatorul grupului, care își aduce indicativul |
| CLEARLOG | șterge toate QSO-urile și QTC-urile din log, după ce scrii CANCELLA pentru confirmare. Înainte face o copie lângă log (rămân ultimele 5): dacă logul nu se poate copia, nu șterge nimic. În multi-operator doar de la postul principal |
| SAVELOGX | copie a logului în rădăcina unității X (doar Windows), de ex. SAVELOGE; dacă nu reușește, o spune |
| un număr | QSY: frecvența în kHz (sau doar kHz în banda curentă) |

| Mouse | Unde | Ce face |
|---|---|---|
| clic / clic dreapta | butonul modului | modul următor (în HF și RTTY) / toate modurile |
| clic dreapta | butonul F | deschide macro-ul acelei taste, în seria folosită (RUN sau S&P) |
| clic | bandă în banda stației | QSY pe acea bandă |
| clic / Ctrl+clic | starea amplificatorului | OPER/STBY / resetarea alarmelor |
| clic dreapta | starea amplificatorului (SPE Expert) | panoul Expert-ului |
| dublu clic | rând din log | modifică QSO-ul |
| clic / clic dreapta | stație printre QSO-urile «Da finire» (De terminat) | pune la loc frecvența, modul și câmpurile / rotește antena sau o elimină |
| clic / clic dreapta | «↺ 30 s» în bara de jos | redă din nou ultimele 30 de secunde / le salvează într-un fișier |
| clic | indicativ în Check partial | în câmpul indicativului |
| clic | spot | QSY, modul spotului, indicativ, S&P; un al doilea clic pe un spot «UP 2» pornește splitul |
| clic | semnul «CQ» din band map | revine la CQ, ca Ctrl+Q |
| clic / Shift+clic / clic dreapta | Testo ricevuto (Text recepționat) | indicativ / schimb / litere ↔ cifre |
| Ctrl+clic | indicativ în Testo ricevuto (Text recepționat; CW și RTTY) | în așteptare (capitolul 5) |
| clic dreapta | Text recepționat în CW, sau departe de cuvinte în RTTY | meniul «Șterge textul» |
| clic dreapta | band map | elimină spotul de sub mouse, pe cele ale benzii sau pe toate; «… è di…» (… este din…) |
| clic dreapta | rând din log | modifică QSO-ul |
| Ctrl+clic dreapta | rând din log | meniul acelui QSO: modifică, nu număra, șterge, «… è di…» (… este din…), reascultă; și rândurile vizibile |
| clic dreapta | spațiu gol din log | rândurile vizibile; pentru QSO-ul selectat: modifică, nu număra, șterge, «… è di…» (… este din…), reascultă |
| clic pe − și +, rotiță | viteza CW lângă TUNE | ±1 WPM |
| clic, rotiță | cascade | capitolele 7 și 8 |

## 17. Regulamente: verificare lunară și concursuri incluse

### Concursuri incluse

Definițiile sunt 435 de fișiere JSON în `data/contests/`; lista completă, cu codul Cabrillo, modurile și starea regulilor, este în `docs/CONTEST.md`. Fiecare definiție provine din regulamentul oficial; cele marcate «da verificare» (de verificat; aproximativ cincizeci) trebuie comparate cu regulamentul înainte de concurs. Listele valorilor admise (provincii, state, secții, comitate…) sunt în `data/lists/`; în același dosar se pot adăuga fișierele `.sec` din N1MM și `.mlt` din QARTest.

### Verificare lunară

O dată pe lună, la două minute după pornire și fără să deranjeze, programul descarcă paginile oficiale ale regulamentelor (301 concursuri au adresa) și le compară cu data trecută. Prima verificare înregistrează doar situația de pornire.

- **Aiuto › Controlla adesso i regolamenti** (Ajutor › Verifică acum regulamentele): verificare imediată (câteva minute).
- **Aiuto › Regolamenti cambiati…** (Ajutor › Regulamente modificate…): data ultimei verificări și concursurile a căror pagină s-a schimbat; clic pe un rând deschide pagina oficială. Reverifică regulamentul și, dacă este nevoie, punctele și multiplicatorii.

Dacă există regulamente modificate, un mesaj în bara de jos o spune.

## 18. Probleme și fișiere de diagnostic

### Erori

O eroare neprevăzută nu închide programul: emisia se oprește, apare avertismentul **Errore imprevisto** (Eroare neprevăzută) cu motivul și se continuă.

Erorile se scriu în `errori.log` în dosarul `diagnosi` al profilului (**Aiuto › Apri cartella della diagnosi**, Ajutor › Deschide dosarul de diagnostic). Peste 2 MB fișierul devine `errori.log.1` și se deschide unul nou.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Ajutor › Creează fișier de diagnostic, de trimis dezvoltatorului…) salvează o arhivă zip unde alegi, cu:

- `sistema.txt`: versiune, sistem, procesoare, AVX2, audio, DeepRTTY, DeepCW, concurs, QSO-uri, baze de date, stație;
- `errori.log` (și `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: setările fără parole, chei, e-mailuri, utilizatori și adrese.

Nimic nu pleacă singur: arhiva zip o trimiți tu, dacă vrei.

### Jurnal detaliat

**Aiuto › Registro dettagliato › Acceso** (Ajutor › Jurnal detaliat › Pornit) scrie în `dettaglio.log` (dosarul `diagnosi`) ce face programul, cu timpi și erori. Implicit este oprit: pornește-l, repetă problema și creează fișierul de diagnostic. În același meniu alegi subiectele (radio, audio, rețea, panadapter, concurs) și ștergi jurnalul.

Subiectul **Toate spoturile și band map** scrie fiecare linie din cluster, spoturile ignorate cu motivul, stațiile mutate, semnele SSB? și clicurile. Sunt multe linii: dacă nu sunt necesare, oprește-l.

Orele sunt în UTC, iar liniile identice și apropiate se numără. Rămân cel mult 4 fișiere de 5 MB. Parolele, cheile și adresele de e-mail se elimină, iar locatorul se scurtează la 6 caractere; rămân indicativele și mesajele transmise.

Dacă programul nu se deschide, pornește-l cu `--verboso`: înregistrează totul din prima clipă, doar de acea dată. Modulul VHF scrie în `dettaglio-vhf.log`.

### Probleme frecvente

| Problemă | Ce trebuie făcut |
|---|---|
| «il PTT non è pronto» (PTT-ul nu este pregătit) | portul PTT nu există sau stația nu răspunde: verifică cablul și **PTT** în Impostazioni › Radio (Setări › Stație, keyer și audio). La mesajul următor programul încearcă din nou |
| «Hamlib non trovata» (Hamlib negăsit) | Windows: Hamlib este în pachet; Linux: instalează `libhamlib4`; macOS: Hamlib din Homebrew; sau scrie **Cartella di Hamlib** (Dosarul Hamlib) |
| «La porta del CAT è aperta da Hamlib» (Portul CAT este deschis de Hamlib) | pornește **Porta condivisa (ponte interno)** (Port partajat, punte internă) pentru a folosi DTR/RTS pe același port |
| «CAT perso» (CAT pierdut), frecvența cu roșu | stația nu răspunde: verifică cablul, alimentarea și portul. Logul continuă; confirmă banda la primul QSO (capitolul 10) |
| «PTT non rilasciato: controlla la radio» (PTT neeliberat: verifică stația) | uită-te dacă stația este încă în emisie și, dacă e nevoie, oprește-o; Esc reîncearcă. Adesea este radiofrecvență în cablul USB (capitolul 10) |
| portul serial nu se deschide pe Linux | adaugă utilizatorul în grupul `dialout` |
| RTTY în FSK nu emite | verifică portul și linia FSK, sau alege AFSK |
| «WSJT-X non collegato» (WSJT-X neconectat) | portul 2237 este folosit de alt program: folosește adresa multicast 224.0.0.1 |
| decodorul CW nu este disponibil | intrarea audio poate fi ocupată: programul reîncearcă de 5 ori; verifică **Ingresso** (Intrare) audio |
| fereastră neagră, pâlpâire, blocări | **Disegno software** (Desenare software) în Radio, keyer e audio; sau pornește cu `--render=software` (sau `--render=wgl` pentru OpenGL) |
| PC-ul este lent cu decodorul C | modul ușor pornește singur pe PC-urile fără AVX2 cu 1–2 procesoare; variabila `YA_DEEPRTTY=low` îl forțează, `full` îl elimină |
| «Nessuna banca dati» (Nicio bază de date) | copiază Master.dta, MASTER.SCP sau call history în dosarul `dati`, sau descarcă MASTER.SCP din meniu |
| «Cluster non collegato» (Cluster neconectat) | alege un nod și pornește **Connetti all'avvio** (Conectare la pornire); este nevoie de indicativ în Stazione |

### Teste fără stație

Variabilele de mediu `YA_RTTY_WAV` și `YA_CW_WAV`, cu calea unui fișier WAV, țin locul audio-ului stației, în timp real și în buclă: servesc la testarea decodoarelor RTTY și CW fără stație.

## 19. Licență și credite

YA-CONTEST este software liber: GNU General Public License v3.0 sau ulterioară (fișierul `LICENSE`). Nicio garanție. Autor: IC8TEM.

| Parte | Credite |
|---|---|
| Motor RTTY | IonoTTY de OK2ZAW (GPL-3) |
| Decodor C | DeepRTTY de e04, rulat ca în IonoSpotter |
| Decodor și cascadă CW | CWKey de IZ0JNY (GPL-3), dezvoltat împreună cu IC8TEM; paleta de culori din IP-TRX-CTRL de IC8TEM |
| DeepCW | rețea de e04 (deepcw-engine, MIT), portare în C# de IZ0JNY, cu ONNX Runtime (MIT, Microsoft) |
| CAT și rotoare | Hamlib (LGPL-2.1) |
| Rotoare și CALL3 | idei și drivere din YA-ROT de IC8TEM |
| Icom în rețea | portare din wfview (GPL-3), bazat la rândul său pe kappanhang (HA2NON, ES1AKOS, W6EL) |
| Spectrul Kenwood și Yaesu | manualele de comenzi Kenwood; formatele (doar datele) din wfview și n1mm-scope-bridge de N0RC (GPL-3), Yaesu_ACC_Spectrum de MM5AGM (GPL-3), open890 și ts890-n1mm-spectrum de G4IVV (MIT) |
| Stație la distanță IP-TRX-CTRL | protocol, criptare, asociere, codec și spectrul Icom preluate din IP-TRX-CTRL de la IC8TEM (AGPL-3.0, refolosit de autor în YA-CONTEST sub GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), din libopus de la Xiph.Org și alții |
| Italab | din PC Controller 1K de IC8TEM |
| Mulțumiri | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Audio | miniaudio |
| Reducerea zgomotului în SSB | RNNoise 0.1.1 de Jean-Marc Valin, Xiph.Org și Mozilla (BSD-3-Clause, fișierul `RNNOISE-BSD.txt`) |
| Țări | cty.dat de AD1C (country-files.com) |
| Zone CQ și ITU | HB9HIL/hamradio-zones-geojson (MIT) |
| Harta statisticilor | coaste și frontiere Natural Earth (domeniu public); stilul hărții și call areas din YA-PROP de IC8TEM (GPL-3), zone obținute de pe site-ul lui Tim Makins EI8IC |
| Trimitere la QLog | formatul bazei de date și al mesajelor UDP derivat din codul QLog al lui OK1MLG (GPL-3) |
| Interfață | Avalonia (MIT); fonturi Inter și Roboto Mono (SIL Open Font License) |
| Idei pentru RTTY | MMTTY (AFC, ATC, cascadă), 2Tone de G3YYD (raised cosine, mute pe un ton, Repeat Match) |
| Mesaje vocale | ca în WavPTT |
| Modul VHF | chat ON4KST și aircraft scatter din NBMODES-IC8TEM (GPL-3, IC8TEM); formatul protocolului ON4KST din KST4Contest de DO5AMF (GPL-3); formatul UDP al AirScout de DL2ALF; benzi din numele din chat, idee și exemple din wtKST de DL2ALF și DL8AAU (GPL-3); teren Copernicus DEM (DLR, Airbus, UE/ESA) |
| Inspirație | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Regulile concursurilor | din regulamentele oficiale ale organizatorilor |

**Aiuto › Informazioni e crediti** (Ajutor › Informații și credite) arată versiunea și creditele în program.

## 20. Modul VHF: chat ON4KST și aircraft scatter

Modulul VHF este un al doilea program, **YA-CONTEST-VHF**, gândit pentru un al doilea ecran în timpul concursurilor VHF/UHF. Se instalează împreună cu YA-CONTEST (în meniul Start: «YA-CONTEST VHF») dar pornește doar dacă YA-CONTEST rulează deja: altfel afișează un avertisment și se închide. Se deschide doar unul o dată: dacă îl deschizi din nou, un avertisment îți spune că există deja. Astfel programul principal rămâne ușor. În concursurile VHF care folosesc una dintre benzile acestui post se deschide singur, fără să preia tastatura, și se închide odată cu programul. În concursurile care au și benzi HF se deschide doar când stația trece pe una dintre acele benzi de la 50 MHz în sus. Dacă îl închizi tu, nu revine până nu schimbi concursul. Se deschide și din **Visualizza › Apri il modulo VHF** (Vizualizare › Deschide modulul VHF); se oprește din **Impostazioni › Modulo VHF da solo nei contest VHF** (Setări › Modulul VHF se deschide singur în concursurile VHF).

> ℹ Notă: Legătura dintre cele două programe este locală (127.0.0.1, portul 12071). Se activează din **Impostazioni › Rete… › Collegamento modulo VHF** (Setări › Rețea… › Legătura cu modulul VHF) (activă implicit).

### Ce preia din YA-CONTEST

- indicativul și locatorul tău, concursul și benzile lui;
- logul: cu cine ai lucrat deja și pe ce benzi;
- banda stației;
- indicativul pe care îl scrii în câmp: dacă este în chat, devine stația aleasă.

Din modul poți trimite către YA-CONTEST indicativul ales (**Metti nel campo** (Pune în câmp), sau dublu clic pe utilizator) și poți roti rotorul spre el (**Gira il rotore** (Rotește rotorul)); din sked-uri și frecvența și modul (vezi **Sked** mai jos). Locatorul intră ca propus, de confirmat. Dacă în câmpuri este un QSO complet neînregistrat, prima comandă avertizează și a doua se execută; în timpul emisiei comanda nu este executată.

### Configurarea ghidată a modulului VHF

**Procedura guidata** (Configurare ghidată), lângă **Impostazioni…** (Setări…), setează modulul pagină cu pagină: conexiune, chat, avertismente, avioane, antenă, tur de ascultare, teren și tropo, panadapter, funcții opționale. Arată doar paginile utile pentru benzile concursului și pentru echipamentele conectate; **Mostra tutto** (Arată tot) le arată pe toate.

- **Avanti** (Înainte) confirmă și salvează pagina; **Salta** (Sari) o lasă cum era.
- **Finisci dopo** (Termină mai târziu; sau Esc) iese și păstrează ce ai confirmat; **Annulla** (Anulează) pune totul la loc cum era.
- **Prova la chat** (Testează chatul) și **Prova le fonti** (Testează sursele) pornesc doar cu un clic.
- Prima dată un rând de sus o propune, niciodată în timpul unui concurs: **Comincia** (Începe) o deschide, **Togli questa riga** (Elimină acest rând) scoate rândul pentru totdeauna.

### Chat ON4KST

E nevoie de un cont pe on4kst.org (indicativ și parolă). Scrie-le în **Procedura guidata** (Configurare ghidată) sau în **Impostazioni…** (Setări…) ale modulului; parola circulă necriptată, așa că folosește una doar pentru chat. Camera se alege singură după bandă (50/70 MHz, 144/432 MHz, microunde…) sau manual și este mereu scrisă în bara de stare. Dacă schimbi banda și e nevoie de alta, apare **Passa a …** (Treci la …): se schimbă doar dacă îl apeși.

- În stânga mesajele: în portocaliu cele pentru tine, în galben cele ale stației alese, în gri ale tale.
- În dreapta utilizatorii cu locator, distanța IARU în km, azimut, următoarea fereastră de aircraft scatter (✈) și benzile deja lucrate. În **verde** cei de lucrat pe banda curentă, în **gri** cei deja lucrați; cu italice cei absenți. **Nascondi già collegati** (Ascunde pe cei deja lucrați) îi scoate din listă. Mulți scriu benzile în nume («Ronny 2m-9cm», «23/13/6/3», «SWL»): modulul le arată după un «+», iar cu **albastru deschis** pe cei care declară doar alte benzi. Deasupra listei alegi ordinea (indicativ, azimut, distanță), distanța maximă în km, **Nascondi assenti** (Ascunde absenții) și **Solo questa banda** (Doar această bandă); cine nu declară benzi rămâne mereu în listă.
- **Enter** trimite mesajul; cu **Diretto a …** (Direct către …) pornit devine un «/cq INDICATIV …» doar pentru stația scrisă alături. Acel indicativ îl schimbi tu alegând o stație; în timp ce scrii nu se schimbă singur, nici dacă în YA-CONTEST pui alt indicativ în câmp.
- **Butoanele cu mesaje pregătite** (Sked acum, Te chem, Așteaptă, Mulțumesc…) scriu textul pe rând: îl recitești și îl trimiți tu. Se schimbă din **Impostazioni…** (Setări…), câte unul pe rând, «scritta | testo» (etichetă | text), cel mult 12; în text se pot folosi `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` și `{TIME+10}`. Listă goală = niciun buton.
- În concurs, dacă mesajul conține datele QSO-ului (raport cu număr sau locator), un avertisment o spune, pentru că multe regulamente interzic transmiterea lor în chat; ca să-l trimiți e nevoie de un al doilea Enter.
- Dacă citești mesajele vechi, lista nu se mișcă: **↓ N nuovi** (↓ N noi) te duce la sfârșit.
- Când cineva îți scrie sau chatul cade, apare o bandă galbenă și în YA-CONTEST: **Rispondi** (Răspunde; Alt+O) pregătește răspunsul. Dacă în casetă este deja un mesaj pentru altă stație, rămâne acolo și modulul o spune: trimite-l sau șterge-l, apoi răspunde.

> ⚠ Atenție: Modulul nu scrie niciodată singur în chat: fiecare mesaj pleacă de la tine.

### Sked

Sub utilizatori este panoul **Sked**. Modulul citește mesajele dintre tine și o altă stație (directe, sau publice cu indicativul tău) și recunoaște propunerile de sked cu frecvență și oră, de exemplu «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Înțelege cuvintele sked-urilor (propuneri, confirmări, «mulțumesc pentru QSO», renunțări, «peste 5 minute», «acum») în engleză, italiană, germană (și elvețiană, austriacă și luxemburgheză), franceză (și belgiană), olandeză/flamandă, daneză, suedeză, norvegiană, islandeză, finlandeză, estonă, letonă, lituaniană, poloneză, cehă, slovacă, slovenă, croată, sârbă, bosniacă, muntenegreană, macedoneană, bulgară, rusă, ucraineană, belarusă, română, maghiară, albaneză, greacă, turcă, spaniolă, catalană, galiciană, bască, portugheză, malteză, irlandeză, galeză, georgiană și armeană (și scrise cu litere latine și fără diacritice). Pentru fiecare sked: ora UTC, indicativul, locatorul (din mesaj sau din lista de utilizatori), frecvența, banda, modul și starea.

| Stare | Când |
|---|---|
| proposto (propus) | una dintre cele două stații a propus frecvența și ora |
| confermato (confirmat) | a sosit un «ok», «cfm», «rr», «va bene»… (și în același mesaj cu propunerea) |
| fatto (făcut) | QSO-ul cu acea stație pe acea bandă este în logul YA-CONTEST, sau în chat a sosit «tnx qso» |
| scaduto (expirat) | au trecut 15 minute de la ora fixată fără QSO |
| annullato (anulat) | una dintre cele două stații a renunțat în chat |

- Cu trei minute înainte (se schimbă din **Impostazioni…** (Setări…)) și la oră apare o bandă galbenă, aici și în YA-CONTEST, care rămâne până când răspunzi: **Vai** (Du-te; Alt+O), **Aspetta** (Așteaptă) 2, 5 (Alt+P) sau 10 minute, ori ✕ (Alt+X). Rândul sked-ului devine **portocaliu**, iar la oră **violet** timp de două minute. Cu **Suono** (Sunet) se aude și sunetul de avertizare al sistemului.
- Avertizează sked-urile confirmate și propunerile celorlalți, nu invitațiile tale fără răspuns: acelea rămân cu galben și se scot la 5 minute după oră.
- Un avertisment apare și dacă două sked-uri sunt la mai puțin de 5 minute unul de altul sau dacă după 5 minute QSO-ul nu există: **Sposta …** (Mută …) și **Riprova…** (Încearcă din nou…) pregătesc mesajul, îl trimiți tu.
- **Vai** (Du-te; sau dublu clic pe rând, sau Enter): YA-CONTEST trece pe frecvența sked-ului (cea reală: de transverter se ocupă programul), pune modul, indicativul și locatorul în câmp și, cu **Gira il rotore** (Rotește rotorul) activ și un rotor configurat, rotește antena spre stație. **Maiusc+clic** pe Vai (sau opțiunea din meniul butonului dreapta) rotește pe drumul lung. În timpul emisiei **Vai** (Du-te) nu face nimic, iar avertismentul rămâne.
- **Nuovo…** (Nou…), **Modifica…** (Modifică…) și **Elimina** (Șterge; sau tasta Canc) servesc pentru sked-urile stabilite verbal, la telefon sau în alt chat. Cu butonul dreapta poți schimba și starea.
- Sked-urile se salvează pe sesiune, în dosarul `sked` al profilului: redeschizând același log regăsești lista.

> ℹ Notă: Recunoașterea este prudentă: un mesaj fără frecvență în benzile concursului, sau fără o oră sau un cuvânt de sked (sked, QRV, pse, try, ok…), nu creează nimic. Dacă lipsește un sked, adaugă-l cu **Nuovo…** (Nou…).

### Aircraft scatter

Odată aleasă o stație, modulul caută avioanele care în următoarele 15 minute trec deasupra orizontului radio al amândurora, aproape de traseu (coridor de 25 km). Pentru fiecare arată începutul, durata, zborul, nivelul de zbor, distanța față de traseu și elevația văzută de tine și de DX. În violet ferestrele deschise acum, în roșu cele care se deschid în 3 minute. **Testo AS in chat** (Text AS în chat) pregătește un mesaj cu ora celei mai puternice reflexii dintre 2 și 15 minute, de recitit și trimis; rândul **Da proporre** (De propus) spune ce avion și la ce oră.

**Avertismentul de reflexie.** Cu un minut înainte de cea mai puternică reflexie spre stația aleasă apare un avertisment, fără sunet: **Scrivi in chat…** (Scrie în chat…; Alt+O) pregătește mesajul. Antena și stația nu se mișcă. Se oprește din **Impostazioni…** (Setări…), secțiunea **Avvisi** (Avertismente).

**Zona forte** spune câte secunde trece avionul foarte aproape de linia dintre cele două stații, unde reflexia este mult mai puternică: la jumătatea unui traseu de 650 km sunt circa 5 km pe fiecare parte la 144 MHz și 1,7 km la 432 MHz. **Riflessi laterali (beta)**, de pornit în setări, ajută când un munte închide linia directă: listează avioanele din afara liniei văzute de ambele stații. Trebuie să îndreptați amândoi antenele spre avion, nu spre cealaltă stație; un clic pe rând rotește antena ta. Pierderea are două estimări, una optimistă și una prudentă, pentru că încă lipsesc măsurători. Munții contează doar cu relieful Copernicus; cu AirScout activ lista nu apare.

**Rain scatter și FM.** Pe microunde, când semnalul se reflectă pe ploaie, vocea în SSB ajunge adesea neclară: în FM de obicei se înțelege mai bine. Regulamentul IARU Regiunea 1 admite CW, SSB și FM; alte concursuri limitează FM la câteva benzi, iar programul avertizează doar unde nu este admisă (în Contest Romagna este permisă de la 10 GHz în sus). Raportul unui semnal reflectat se poate încheia cu «s», de exemplu 59s; cu «a» dacă vine prin auroră.

Sursele avioanelor, încercate în această ordine:

| Sursă | Ce trebuie |
|---|---|
| server VRS (Virtual Radar Server) | adresă, utilizator și parolă; **Importa il file .feed di AirScout** (Importă fișierul .feed din AirScout) le citește din fișierul pe care îl folosești deja cu AirScout |
| airplanes.live | o cheie API (azi planurile sunt cu plată) |
| adsb.fi | nimic: date deschise, doar pentru uz personal |
| OpenSky | client_id și client_secret ale contului tău; cererile consumă credite zilnice |

Datele de acces rămân în fișierul `modulo-vhf.json` din profilul tău, pe acest calculator: nu ajung în loguri și nici în fișierele de diagnoză.

### AirScout

Dacă folosești AirScout de DL2ALF, activează serverul lui în opțiunile AirScout (UDP, portul 9872): modulul îi cere traseul spre stația aleasă și arată avioanele cele mai apropiate cu «potențialul» lor (100 = util acum, 50 = poate deveni). **Mostra in AirScout** (Arată în AirScout) deschide traseul pe harta lui. Dacă AirScout nu răspunde timp de 30 de secunde, modulul folosește calculul intern.

### Teren (Copernicus)

Fără AirScout modulul poate verifica și vizibilitatea directă peste teren, a ta și a DX-ului spre avion, cu modelul digital Copernicus (GLO-90, circa 90 m; GLO-30 la cerere). Plăcile se descarcă doar dacă activezi **Scarica il terreno Copernicus** (Descarcă terenul Copernicus) și doar de-a lungul traseului; rămân în dosarul `dem` al profilului. În memorie terenul ocupă cel mult 300 MB. În **Impostazioni…** (Setări…), la **Terreno sul disco** (Teren pe disc), citești cât spațiu ocupă și cu **Svuota** (Golește) îl ștergi (primul clic cere confirmare); zonele necesare se descarcă din nou. Înălțimea antenei tale se scrie în **Procedura guidata** (Configurare ghidată) sau în **Impostazioni…** (Setări…), unde se află și factorul k (implicit 4/3).

> ℹ Notă: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### Instrumente VHF: Tropo, Nel fascio, Multibanda, MS / EME

Jos, lângă fila **Aircraft scatter**, sunt cinci file de ajutor pentru concurs. Setările sunt la capătul **Impostazioni…** (Setări…) ale modulului, în partea «Strumenti VHF» (Instrumente VHF). Prima, **Orientare**, spune încotro merită rotită antena: adună kilometrii stațiilor încă de lucrat în fiecare direcție (chatul ON4KST, clusterul, skedurile din următoarele 10 minute și, cu pondere mică, bazele de date de locatoare) și coboară direcțiile ascultate de curând. **Rotește** sau un clic pe roză duce antena acolo. **Turul de ascultare** trece de la o direcție la alta cu timpii pe care îi scrii (azimut/secunde, ex. `325/60, 0/60`), cu cei preluați **Din cele mai bune direcții** sau **Din subpătratele cele mai populate**: așteaptă cât transmiți sau există un indicativ în câmp și intră în pauză dacă rotești antena altfel. Etapele din sectoarele interzise se sar. Cât chemi CQ antena nu se mișcă singură, nici măcar în pauze, iar turul se reia la un minut după ultimul CQ. Cu **Rotește și cât chem CQ, la fiecare N CQ** (implicit oprită, N = 3) face N CQ-uri pe direcție, ascultă toată pauza după ultimul, apoi rotește; CQ-ul automat așteaptă ca antena să ajungă, cel mult un minut și jumătate. Dacă apeși tu F1, CQ-ul pleacă imediat. Lângă fiecare etapă apar orașul și subpătratele de 6 caractere cu cele mai multe stații în acea direcție (ex. «Roma JN61FU 23, JN61GV 23»), numărate în baza de date a robotului IARU (iaru.oevsv.at) la cel mult 750 km de tine; distanța se schimbă în **Subpătrate până la km**. **Toate subpătratele** deschide lista completă, pătrat cu pătrat și pentru toate țările: un clic rotește antena acolo. Dedesubt sunt pașii de **±1, ±2, ±5 și ±10** grade, **rotirea liberă** în ambele sensuri și **STOP**. Cu **Ține cont de prognoza tropo**, stațiile la peste 200 km cântăresc mai mult acolo unde tropo este deschis. Valabil de la 144 MHz în sus; pe 50 și 70 MHz cu caseta proprie; în HF este oprit. Fără rotor rămâne un memento de rotit manual.

**Tropo** — prognoza propagării troposferice pentru următoarele 72 de ore, calculată cu motorul **LIVETROPOVHF** al lui IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): hărțile indicelui tropo ale lui William Hepburn (dxinfocentre.com) și F5LEN (tropo.f5len.org) se citesc culoare cu culoare și se eșantionează de-a lungul cercului mare de la locatorul tău spre țările principale (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Africa de Nord…). În caseta de lângă **Actualizează** se alege sursa: cele două hărți sau una singură ori **proprie (GFS)**, cea implicită: prognoza «Proprie» a LIVETROPOVHF, calculată de modul din profilurile modelului GFS (NOAA). Acoperă circa 1000 km în jurul pătratului tău de 4 caractere, din 3 în 3 ore timp de 3 zile, cu același indice de la 0 la 10, pentru 144 MHz. Descarcă circa 1,5 MB într-un minut și jumătate, dacă descărcarea este activată, la fiecare rulare nouă a modelului (patru pe zi); dacă NOAA nu răspunde, încearcă Open-Meteo. Ducturile subțiri de lângă sol îi pot scăpa.

- Tabelul are un rând pe direcție (azimut și distanță) și o coloană la fiecare 6 ore; numărul este indicele mediu pe traseu, cu culorile legendei lui Hepburn. «Fino a» (Până la) este distanța până la care media rămâne de la 3 în sus.
- Roza din stânga arată aceleași direcții la ora aleasă în **Ora** (Ora): raza colorată ajunge până unde ductul rămâne deschis.
- Sus, cea mai bună deschidere prevăzută, cu azimutul spre care să rotești antena și benzile de încercat (indice 2–4: 144; 4–6: și 432; 6–8: și 1296; de la 8: duct, și microundele), limitate la benzile concursului.
- Clic pe un rând (sau pe rază): detalii și **Gira il rotore** (Rotește rotorul) spre acea direcție.
- Hărțile se descarcă așa cum face LIVETROPOVHF (aceleași pagini, aceleași fișiere, la fiecare 6 ore) și se păstrează în dosarul `tropo` al profilului: redeschizând modulul în 6 ore nu se descarcă din nou. Dacă linia cade la jumătate, pentru orele lipsă rămân hărțile dinainte și se încearcă din nou după o oră. Dacă indici dosarul unui **LIVETROPOVHF** instalat și acolo sunt hărți recente (dosarul `Dati`), modulul le folosește pe acelea fără să descarce nimic; **Apri LIVETROPOVHF** (Deschide LIVETROPOVHF) pornește programul pentru harta completă și spoturile în timp real.

**Mappa tropo** (Hartă tropo), butonul din partea de sus a modulului, deschide o fereastră cu prognoza calculată de YA-CONTEST din datele modelului meteo GFS. Culorile merg de la slab la foarte puternic: cu săgețile privești următoarele 24 de ore, cu butoanele de sus schimbi banda. Fereastra nu ia tastatura din câmpul QSO-ului și o pui unde vrei.

Imediat ce se deschide, modulul caută singur ducturile, adică straturile de aer care duc semnalul departe. Linie verde spre o țară: duct probabil; portocalie: posibil; violet întreruptă: date insuficiente; gri subțire: niciun duct. O linie verde sau portocalie întreruptă înseamnă că ductul apare mai târziu, la orele scrise sub țară. Cu un clic pe o țară citești jos între ce altitudini se află ductul, dacă antena ta este înăuntru, la ce ore (UTC) și pe ce benzi. **Gira a…** (Rotește la…) rotește antena; singură nu se mișcă niciodată.

Prima dată e nevoie de circa două minute pentru descărcarea datelor, pe care o poți anula; apoi cel mult o dată la 6 ore. În **Impostazioni…** (Setări…), în partea «Strumenti VHF» (Instrumente VHF), oprești butonul, căutarea automată sau descărcarea și scrii altitudinea terenului: dacă este goală, contează cea a terenului deja descărcat sau, dacă lipsește, cea a modelului, care lângă coaste și munți poate fi departe de cea reală. Celulele au circa 100 km: prognoza spune unde să încerci, nu garantează legătura.

> ℹ Notă: Indicele este o prognoză de model: confirmă mereu cu baliza și cu spoturile din cluster.

**Nel fascio** (În lob) — cine e acum în lobul antenei. Azimutul vine de la rotorul YA-CONTEST (cu **Segui il rotore** (Urmărește rotorul)); fără rotor îl alegi de mână. Lățimea lobului pe bandă se setează în **Impostazioni…** (Setări…) (implicit 30° pe 144, 20° pe 432, 12° pe 1296). Cât timp modulul este deschis, este valabilă și pentru avertismentul «fuori dal fascio» (în afara lobului) din YA-CONTEST.

- Surse: utilizatorii chatului ON4KST (îngroșat), spoturile din cluster de la 50 MHz în sus cu locator (din comentariu sau din bazele de date), bazele de date de locatoare (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, din aceleași dosare ca YA-CONTEST).
- Cu gri cei pe care i-ai lucrat deja pe banda curentă, cu portocaliu și ★ pătratele noi; jos lista pătratelor noi în acea direcție. Ordine după puncte (întâi cele noi) sau după distanță.
- Un clic pe un rând pune indicativul și locatorul în câmpul din YA-CONTEST.

**Multibanda** (Multibandă) — după fiecare QSO apar benzile mai înalte ale concursului cu acea stație: deja făcute sau de făcut, unde apare activă (chatul ON4KST acum, baza de date EME/GHz, logurile concursurilor anterioare din dosarul logurilor) și punctele (km IARU). Clic pe o bandă pentru a pregăti mesajul (implicit «QSY 432.200?», modificabil). **Invia in chat e crea gli sked** (Trimite în chat și creează sked-urile) îl trimite în privat în chatul ON4KST și adaugă în lista Sked o intrare pentru fiecare bandă de făcut (prima peste 3 minute, apoi la fiecare 3); **Solo sked** (Doar sked) nu scrie în chat. Benzile pe care stația le declară în numele din chat sunt marcate «dichiarata in chat» (declarată în chat).

**MS / EME** — scrii locatorul corespondentului (sau alegi o stație în chat).

- În stânga următoarele maxime ale principalelor ploi de meteori (Quadrantide, Lyride, Eta Aquaride, Arietide și Zeta Perseide diurne, Delta Aquaride Sud, Perseide, Draconide, Orionide, Leonide, Geminide, Urside), cu data calculată în fiecare an din longitudinea solară și ZHR din calendarul IMO (International Meteor Organization). Clic pe un roi pentru a-l alege.
- În centru, oră cu oră, poziția radiantului văzută din punctul de mijloc al legăturii și o estimare a randamentului (cu galben orele cele mai bune): radiantul trebuie să fie deasupra orizontului, mai bine la înălțime medie și lateral față de traseu. Partea spune în ce direcție să muți antena câteva grade.
- În dreapta Luna (azimut și elevație de la tine și de la corespondent) și ferestrele EME din următoarele 48 de ore, adică atunci când Luna e deasupra elevației minime (implicit 5°) de la ambele stații. Poziția Lunii vine din LIVETROPOVHF (precizie de circa 0,3°). Sus se află și Doppler-ul propriului ecou și cel cu corespondentul, precum și **Urmărește Luna**, care face ca rotorul YA-CONTEST să o urmărească (capitolul 10, «Rotoare»).

### Panadapter în modulul VHF

Fila **Panadapter** (jos, lângă **Aircraft scatter**) arată același panadapter ca în YA-CONTEST — spectru, cascadă, zoom, scară fixă, culori, etichete de cluster, chat ON4KST (cu violet) și skimmer — dar pe al doilea ecran, împreună cu chatul. **Stacca in una finestra** (Desprinde într-o fereastră) îl mută într-o fereastră separată; închizând-o revine în filă.

- **Un singur program o dată folosește SDR-ul.** **Apri il panadapter** (Deschide panadapterul) cere SDR-ul de la YA-CONTEST: acolo panadapterul (și recepția CW din SDR) se închide și SDR-ul se deschide în modul. Dacă redeschizi panadapterul în YA-CONTEST, modulul îl închide pe al său și SDR-ul revine la programul principal; închizând modulul SDR-ul devine liber. Ca să ții mereu SDR-ul în programul principal debifează **Panadapter nel modulo VHF** (Panadapter în modulul VHF) în **Impostazioni › Radio, keyer e audio… › Panadapter** (Setări › Radio, keyer și audio… › Panadapter): modulul primește un refuz cu motivul.
- **Sursa și setările** (SDRplay, IC-7610, TCI sau ExtIO, câștiguri, transverter, ieșirea IF a stației, deplasarea și inversarea IC-7610, canalele și pragul skimmerului) rămân cele din YA-CONTEST: modulul le primește odată cu legătura. Din modul se aleg doar viteza cascadei, media, culorile, scara, spoturile și skimmerul.
- **Clicurile le execută YA-CONTEST**: clic = QSY, buton dreapta = split (TX pe frecvența pe care s-a dat clic; buton dreapta pe linia roșie = split oprit), clic pe o etichetă = QSY și indicativul în câmp ca în band map. Se aplică aceleași reguli ca în programul principal: nicio emisie în segmentele balizelor, nicio comandă în timpul emisiei.
- **Skimmer CW și RTTY**: rulează în modul pe I/Q-ul pe care îl primește modulul, fiecare cu caseta lui; indicativele merg în band map-ul din YA-CONTEST (SKM, balizele cu chihlimbariu) și revin pe panadapter ca etichete.

**IC-7610 peste 50 MHz.** IC-7610 recepționează până la 60 MHz (HF și 6 m). De la 4 m în sus (70, 144, 432 MHz…) e nevoie de transverterul stației (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Setări › Stație, keyer și audio… › Transverter › Tabel pe benzi…)): scara arată atunci frecvența reală (IF + oscilator) și clicurile revin pe IF. Dacă transverterul lipsește, sau oscilatorul său nu aduce banda în acoperirea stației, în locul scării apare avertismentul «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 peste 50 MHz: e nevoie de transverter… pentru banda …) cu butonul **Apri le impostazioni…** (Deschide setările…) (deschide fila Transverter în YA-CONTEST); skimmerul se oprește până când scara e reală. Aceeași regulă se aplică în panadapterul din YA-CONTEST.
