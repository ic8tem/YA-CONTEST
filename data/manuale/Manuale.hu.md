# YA-CONTEST - Felhasználói kézikönyv

## 1. Mi a YA-CONTEST

A YA-CONTEST ("Yet Another CONTEST logger") rövidhullámú és URH rádióamatőr versenyekhez készült naplózóprogram, szerzője IC8TEM. Windowson (Windows 7 SP1-től Windows 11-ig), Linuxon és macOS-en fut, C# nyelven, .NET 8-cal és Avaloniával készült. Szabad szoftver: GNU General Public License v3.0 vagy újabb.

A programnak **egyetlen ablaka** van, amely alkalmazkodik a képernyőhöz: az 1024×768-as laptoptól az 1920×1080-as és nagyobb monitorig. Az ablakban van a napló, a hívójelmező a versenyszámmal, az F1–F12 makrók, a check partial, a pontszámítás, a cluster, a térkép, az RTTY-ben és CW-ben vett szöveg a vízesésével, valamint a WAE-ben a QTC-panel.

Röviden, mit tud:

| Rész | Mit tartalmaz |
|---|---|
| Versenyek | 435 versenydefiníció a `data/contests/` mappában (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE QTC-vel, RTTY-versenyek, IARU és ARI URH, QSO party…); az N1MM UDC-definíciói is importálhatók |
| Pontszámítás | valós időben: duplák, szorzók, a hívójel állapota minden sávon, távolságok és azimutok, rate, ODX |
| Bevitel | Enter ESM módban, mint az N1MM-ben, vagy CT/QARTest stílusban, check partial (Master.dta, MASTER.SCP), N+1, call history, lokátorok, a versenyszám ellenőrzése rögzítés előtt |
| Rádió | CAT Hamlibbel (COM/USB port belső híddal, vagy rigctld), hálózati Icom és Kenwood TS-890/TS-990 rádiók LAN-hanggal, PTT, TUNE |
| CW | WinKeyer, DTR/RTS vonalak, hangfrekvenciás hang vagy CW CAT-on keresztül; CW-dekóder vízszintes vízeséssel és DeepCW; CW-billentyűzet |
| RTTY | vétel az IonoTTY motorral (A, B és C = DeepRTTY dekóder), függőleges vízesés, mint az MMTTY-ben, AFC, ATC, egy hang némítása, Repeat Match; adás AFSK vagy FSK módon |
| SSB | WAV hangüzenetek, feldolgozás a WavPTT-hez hasonlóan (hangerő, szűrő, kompresszor), betűnként összerakott hang, TCI |
| Perifériák | végerősítők (Italab, ACOM, SPE, Elecraft, PowerGenius XL), antennaforgatók (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Hálózat | telnet cluster skimmerekkel, UDP mint az N1MM-ben, WSJT-X/JTDX/MSHV, online pontszám, Club Log, QRZ.com, többoperátoros üzem adásreteszeléssel (interlock) |
| Exportálás | Cabrillo 3, ADIF, EDI (sávonként egy fájl), CSV, QSL-címkék, összesítő; Cabrillo, ADIF és EDI importálása |
| Naplóbiztonság | minden QSO azonnal lemezre íródik, visszavonás, biztonsági másolat egy mappába |

**Fő köszönetnyilvánítás.** RTTY-motor: IonoTTY, OK2ZAW (GPL-3). C dekóder: DeepRTTY, e04. CW-dekóder: CWKey, IZ0JNY (GPL-3), társfejlesztő IC8TEM; DeepCW, e04 (MIT), ONNX Runtime-mal. CAT és forgatók: Hamlib (LGPL). A forgatóprotokollok és a CALL3 az IC8TEM-féle YA-ROT-ból. Hálózati Icom: átültetés a wfview-ból. Országok: AD1C cty.dat-ja. CQ- és ITU-zónahatárok: HB9HIL (MIT). Felület: Avalonia; Inter és Roboto Mono betűtípus. Inspiráció: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). A teljes lista a 19. fejezetben található.

> ⚠ Figyelem: A versenylistában «da verificare» (ellenőrizendő) jelölésű versenyszabályokat a verseny előtt össze kell vetni a hivatalos versenykiírással.

## 2. Telepítés és első indítás

### Csomagok

A .NET-et nem kell telepíteni: minden csomag már mindent tartalmaz.

| Csomag | Rendszer | Megjegyzés |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bit | Hamlib mellékelve, DeepCW-vel |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bit | ugyanennek a csomagnak a telepítője |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bit | Hamlib mellékelve, DeepCW-vel |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib mellékelve, DeepCW-vel |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 és újabb, 32 bit | .NET 6, Hamlib mellékelve, **DeepCW nélkül**. Az internetkapcsolatok TLS 1.2-t használnak: Windows 7-en nem próbáltuk |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 és újabb | ugyanennek a csomagnak a telepítője. Az internetkapcsolatok TLS 1.2-t használnak: Windows 7-en nem próbáltuk |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 és újabb, 64 bit | .NET 6, Hamlib mellékelve, **DeepCW nélkül**. Az internetkapcsolatok TLS 1.2-t használnak: Windows 7-en nem próbáltuk |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bit | Hamlib a `libhamlib4` csomagból |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib a `libhamlib4` csomagból |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib a `libhamlib4` csomagból, **DeepCW nélkül** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **DeepCW nélkül** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib Homebrew-ból; az alkalmazás nincs aláírva |

A csomagok a projekt GitHub-oldalán, a *Releases* lapon találhatók.

**Windows.** A zip-pel: csomagolja ki a mappát, és indítsa el a `YA-CONTEST.exe` fájlt. A telepítővel: kövesse az oldalakat (olasz, angol vagy spanyol nyelven); asztali ikont is választhat. A telepítő rendszergazdai jogot kér, vagy felajánlja, hogy csak az Ön számára telepít.

**A Windows figyelmeztetése az első telepítéskor.** A Windowsra készült YA-CONTEST nem rendelkezik fizetős digitális aláírással. Első alkalommal a Windows megjelenítheti «A Windows megvédte az Ön számítógépét» üzenetet, «ismeretlen közzétevő» jelzéssel. A programot csak a hivatalos oldalról töltse le: `https://github.com/ic8tem/YA-CONTEST/releases`. Ha onnan való, nyomja meg a **További információ**, majd a **Futtatás mindenképpen** gombot. Ha meg akar győződni arról, hogy a fájl azonos a közzétettel, nyissa meg a Parancssort a fájl mappájában, és írja be: `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: a számnak egyeznie kell azzal, amely ugyanazon az oldalon, a `SHA256SUMS.txt` fájlban a fájl neve mellett áll. Ha eltér, ne nyissa meg, és töltse le újra.

**Linux.** Csomagolja ki, és indítsa el a `./YA-CONTEST` fájlt. A rádióhoz a `libhamlib4` csomag kell; a soros portokhoz a felhasználónak a `dialout` csoportban kell lennie.

**macOS.** Csomagolja ki; az alkalmazás nincs aláírva, ezért a rendszer az első megnyitáskor megerősítést kér. A Hamlib Homebrew-val telepíthető. `.dmg` → YA-CONTEST.app → `/Applications`.

### Adatmappák

A beállítások, naplók és adatbázisok nem a program mappájában, hanem a profilmappában vannak:

| Rendszer | Profilmappa |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux és macOS | `~/.config/YA-CONTEST` |
| Hordozható változat | `profilo` a program mappáján belül |

A profilmappán belül:

| Fájl vagy mappa | Tartalom |
|---|---|
| `impostazioni.json` | az összes beállítás |
| `impostazioni.buona.json` | a beállítások másolata az utolsó sikeres indításból: ha a fájl megsérül, a program magától ezt használja |
| `impostazioni.illeggibile-DATA.json` | a félretett sérült fájl |
| `edi-scritti.json` | a kézzel módosított EDI-fájlok felismeréséhez kell |
| `log` | a naplók (`.yalog`) és a napi dekódolt szöveg (`decodifica_AAAAMMGG.txt`) |
| `dati` | adatbázisok: Master.dta, MASTER.SCP, call history, CALL3, URH-fájlok |
| `voce` | felvett betűk és számjegyek az összerakott hanghoz |
| `WAV` | a hangüzenetek fájljai |
| `contest` | importált versenydefiníciók (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | letöltött cty.dat (elsőbbséget élvez a program sajátjával szemben) |
| `regolamenti.json` | a versenykiírások legutóbbi ellenőrzésének eredménye |
| `eccezioni-nominativi.txt` | az országok, amelyeket Ön adott meg a hívójelekhez («… országa…», 5. fejezet) |

**Hordozható változat.** A csomagban van egy `portable.txt.esempio` fájl. Nevezze át `portable.txt` névre: ettől kezdve a beállítások és a naplók a program melletti `profilo` mappában vannak, például USB-kulcson. A telepítő nem másolja a `portable.txt` fájlt.

### Első indítás

1. Minden PC-n az első alkalommal megnyílik a **Bande di questa postazione** (A munkahely sávjai) ablak: jelölje be azokat, amelyeket innen használhat. Ezután új telepítésnél megnyílik a **Verifica guidata** (Vezetett ellenőrzés): lépésről lépésre ellenőrzi a hívójelet, a rádiót, az adást, a hangot és a többit (15. fejezet). Ha kikapcsolta, és a hívójel hiányzik, a **Stazione** (Állomás) ablak nyílik meg: írja be a hívójelet és a lokátort.
2. **File › Nuovo contest…** (Fájl › Új verseny…): válassza ki a versenyt (4. fejezet).
3. **Impostazioni › Radio, keyer e audio…** (Beállítások › Rádió, billentyűző és hang…): a rádió csatlakoztatása, PTT, CW, RTTY, hang.
4. **Impostazioni › Rete…** (Beállítások › Hálózat…): cluster, UDP, online pontszám.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Beállítások › Adatbázisok › Friss cty.dat és MASTER.SCP letöltése).
6. Fóniához: **Impostazioni › Macro e messaggi vocali…** (Beállítások › Makrók és hangüzenetek…).

### Az adatbázisok frissítése

Az **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Beállítások › Adatbázisok › Friss cty.dat és MASTER.SCP letöltése) letölti a `cty.dat` fájlt a country-files.com-ról (AD1C) és a `MASTER.SCP` fájlt a supercheckpartial.com-ról. A fájlok a profilba kerülnek; a program azonnal újraolvassa őket, verseny közben is: az országok és a pontok újraszámolódnak, a megnyitott napló pedig változatlan marad, a visszavonási lehetőségével együtt. Az alsó sávban egy üzenet jelzi, mi frissült. Az Ön által javított országok («… országa…») megmaradnak.

**Programfrissítések.** Minden induláskor (15 másodperc után), majd 6 óránként a YA-CONTEST megnézi a GitHubon, van-e újabb verzió. Alapértelmezés szerint mindent maga végez, és **soha nem verseny közben**: verseny alatt semmit sem keres és semmit sem tölt le, megvárja a végét (a **Controlla adesso** (Ellenőrzés most) mindig működik). Utána a háttérben letölti az új verziót, ellenőrzi, hogy a fájl azonos-e a közzétettel (a GitHub által megadott SHA-256), lent egy felirattal jelzi, és **a program bezárásakor** telepíti; a következő alkalommal már frissítve nyílik meg. Ha a megnyitott napló versenye folyamatban van, vagy az utolsó QSO egy óránál frissebb, semmit sem telepít, és a következő bezárást várja meg. Ugyanígy, ha éppen leállítja a PC-t. Ha ugyanabból a mappából a YA-CONTEST egy másik példánya is fut, vagy az Ön által megnyitott VHF-modul, a frissítés a következő bezárásra vár: ilyenkor a modult a program előtt zárja be. Amelyiket a program nyitotta meg, magától bezárul. A napló, a beállítások és a hordozható profil megmaradnak. Ugyanezek a választások megtalálhatók itt: **Impostazioni › Rete… › Aggiornamento automatico** (Beállítások › Hálózat… › Automatikus frissítés), a telepítés típusával és az utolsó ellenőrzés dátumával együtt. A frissítés módja attól függ, hogyan telepítette:

| Telepítés | Hogyan frissül |
|---|---|
| Windows, telepítővel | Bezáráskor csendben elindul az új telepítő (ha minden felhasználónak telepítette, a Windows rendszergazdai engedélyt kér). |
| Linux, .deb csomaggal | Apt-tal, mint a rendszer többi része: a csomag magától hozzáadja a YA-CONTEST aláírt tárolóját, így a frissítés a **Szoftverfrissítések** révén vagy a `sudo apt update && sudo apt upgrade` paranccsal érkezik. A rendszer automatikus frissítései (unattended-upgrades) nem nyúlnak hozzá, így a verseny kellős közepén nem változik meg. Ezenfelül a program is elvégzi: letölti az új csomagot, és bezáráskor telepíti; a jelszót a rendszer kéri. Ha az apt már frissítette, nem kér semmit. |
| Linux: `.rpm`, Arch, Slackware | A program letölti az új csomagot, és bezáráskor telepíti; a jelszót a rendszer kéri. |
| Hordozható mappa (Windows zip, Linux tar.gz, macOS zip), `.AppImage`, `YA-CONTEST.app` | Bezáráskor az új verzió a régi helyére lép: az Ön fájljaihoz (profil, portable.txt, naplók) nem nyúl. Ha valami nem sikerül, magától visszaáll az előző verzió. Az `.AppImage` és a `YA-CONTEST.app` esetén a régi mellette marad, `.vecchio` végű néven, amíg az új meg nem nyílt: ha az új nem indul el, törölje, és vegye le a `.vecchio` végződést a névről. A mappának írhatónak kell lennie; ha nem az, a kiadás oldala nyílik meg. |

**Mennyi ideig tart.** A fájlok cseréje általában másodpercek kérdése; lassú vagy leterhelt PC-n néhány percig is eltarthat. Ha közben duplán kattint a YA-CONTEST-re, nem nyílik meg azonnal: megvárja a végét, és magától megnyílik, csak egyszer.

**Ha a frissítés megszakad** (áramszünet, vírusirtó), akár a mappánál, akár a Windows-telepítőnél, a YA-CONTEST az első induláskor visszateszi az előző verziót, újra megnyílik, és ezt jelzi. Ha viszont nem nyílik meg, a mappájában ott a `RIPRISTINA-YA-CONTEST.cmd` (Linuxon és Macen `ripristina-ya-contest.sh`): kattintson rá duplán, és visszaáll az előző verzió. A fájl csak addig van ott, amíg az új verzió rendben meg nem nyílt. Telepítő esetén a Windows magától is visszateszi az előző verziót, amikor legközelebb bejelentkezik; ha minden felhasználónak telepítette, rendszergazdai engedélyt kérhet.

> ℹ Megjegyzés: ha a Windows elérési útjában ékezet van (például a «Nicolò» felhasználónál), a 0.9.9-es verzióig az automatikus frissítés nem települt: ezt a verziót kézzel töltse le, a következők már maguktól érkeznek.

Az **Aiuto › Aggiornamenti del programma** (Súgó › Programfrissítések) tartalma: **Controlla adesso** (Ellenőrzés most); **Installa ora l'aggiornamento scaricato (e riapri)** (A letöltött frissítés telepítése most (és újranyitás)); **Torna alla versione precedente…** (Visszatérés az előző verzióra…); **Controllo automatico all'avvio e ogni 6 ore** (Automatikus ellenőrzés induláskor és 6 óránként) igen/nem; **Scarica da solo e installa alla chiusura** (Letöltés magától és telepítés bezáráskor) igen/nem («nem» esetén egy ablak kérdez: **Installa ora e riapri** (Telepítés most és újranyitás), **Alla chiusura** (Bezáráskor), **Più tardi** (Később), **Salta questa versione** (Ennek a verziónak a kihagyása)); **Anche le versioni di prova** (A tesztverziók is) igen/nem («nem» esetén csak a hivatalos verziók érkeznek).

**Visszatérés az előző verzióra.** Ha egy új verzió nem felel meg, az **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Súgó › Programfrissítések › Visszatérés az előző verzióra…) letölti a korábban használtat, ellenőrzi és visszateszi; a naplók és a beállítások megmaradnak. Az elvetett verzió többé nem települ magától: a program a következőt várja meg. Internet kell hozzá, és a 0.9.5 alá nem lehet visszamenni. Ha az új verzióval naplókat nyitott meg, előbb készítsen róluk másolatot. Linux-csomagoknál a program letölti a fájlt, és megadja a beírandó parancsot.

**Linux-csomagok.** A jelszót a rendszer kéri (polkit, `pkexec` parancs), nem a YA-CONTEST. Ha megszakítja, ha a jelszó hibás, vagy ha a rendszer foglalt, az előző verzió marad, és a program ezt egyszer jelzi; azt a verziót magától nem ajánlja fel újra. Az **Impostazioni › Rete… › Aggiornamento automatico** (Beállítások › Hálózat… › Automatikus frissítés) alatt megtalálja az okot és a kézzel kiadandó parancsot; újrapróbáláshoz: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Súgó › Programfrissítések › Ellenőrzés most). Ha a `pkexec` hiányzik, a csomag letöltődik, és azzal a paranccsal Ön telepíti. Ahol a csomagok így nem telepíthetők (például Fedora Silverblue), a kiadás oldala nyílik meg.

> ℹ Megjegyzés: `.rpm`, Arch és Slackware esetén az automatikus frissítés attól a verziótól működik, amely már tartalmazza: azt kézzel telepíti, a következők maguktól érkeznek. A Linux-csomagok programból való telepítését valódi rendszereken még nem próbáltuk ki.

Telepítés Linuxon apt-tal (egyszer kell; utána a frissítések maguktól jönnek):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Vagy töltse le a `ya-contest_<versione>_amd64.deb` fájlt a kiadás oldaláról, és telepítse a `sudo apt install ./ya-contest_<versione>_amd64.deb` paranccsal: a tároló első alkalommal magától hozzáadódik; ha később eltávolítja, nem kerül vissza. A parancsok `ya-contest` és `ya-contest-vhf`, a két bejegyzés pedig az alkalmazásmenüben van (Rádióamatőrök). Minden eltávolítása: `sudo apt purge ya-contest`.

**Mellékelt adatbázisok.** A csomag már tartalmazza a `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (URH lokátorok) és `vhfdb_eme_ghz.txt` (EME és GHz) fájlt a program `data/db` mappájában: a check partial, az N+1 és a lokátorok azonnal működnek. A `vhf.csv` és a `MasterVHF.dta` az IARU 1. régió európai URH-versenyeinek adatbázisából származik. A profil `dati` mappájában lévő azonos nevű fájl a mellékelt helyébe lép. Az első induláskor, majd 7 naponta a program magától letölti a frissített `cty.dat` és `MASTER.SCP` fájlt (csendben; csak ha van valami új, jelenik meg üzenet). Az IARU robot URH lokátorai nem töltődnek le maguktól, mert a webhely ezt programoknak nem engedi: a mellékelt példány marad, amíg újat nem tesz a `dati` mappába. Ha a check partial nem talál adatbázist, a panelen figyelmeztetés jelenik meg a megoldással.

Az **Impostazioni › Banche dati › Apri cartella banche dati…** (Beállítások › Adatbázisok › Adatbázismappa megnyitása…) megnyitja a `dati` mappát. Kézzel ide másolhatók:

| Fájl | Használat |
|---|---|
| `*.dta` (Master.dta) | check partial; a nevében «VHF»-et tartalmazó fájl URH-adatbázisnak számít |
| `*.scp` (MASTER.SCP) | check partial és N+1; az RTTY C dekódere a hívójelek javítására használja |
| `*history*.txt` | call history: a hívójel már ismert versenyszáma. Ha a név a verseny kódjával kezdődik (pl. `CQWWCW_history.txt`), csak arra a versenyre érvényes |
| `CALL3*` | hívójelek lokátorai (URH) |
| `*VHF*.csv` | hívójelek lokátorai (URH) |
| `*EME*.txt` | EME-állomások lokátorai |
| `groups.json`, `dxcc_matches_one_iota.json` | hivatalos IOTA-lista: a csoport neve, a hivatkozás ellenőrzése, javasolt hivatkozás (lásd lent) |

Az adatbázisok beolvasása induláskor, a háttérben történik; az **Impostazioni › Banche dati › Ricarica le banche dati** (Beállítások › Adatbázisok › Adatbázisok újratöltése) újraolvassa őket újraindítás nélkül.

**IOTA-lista.** Az iota-world.org hivatalos fájljai személyes, nem kereskedelmi használatra szólnak, ezért nincsenek a csomagban, és a program magától nem tölti le őket. Töltse le őket saját maga az iota-world.org **Downloads** oldaláról (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…** (Beállítások › Adatbázisok › IOTA-lista: az iota-world.org Downloads oldala…)): a `groups.json` és a `dxcc_matches_one_iota.json` kell. Tegye őket a `dati` mappába (**Elenco IOTA: apri la cartella dove metterlo…** (IOTA-lista: a célmappa megnyitása…)), és töltse újra az adatbázisokat. Ha hiányoznak, egy IOTA-mezős verseny megnyitásakor egyszer megjelenik a figyelmeztetés a teendővel; a program így is működik, csak a csoportnevek és a hivatkozások ellenőrzése nélkül.

## 3. A főablak

Fentről lefelé:

| Terület | Mit tartalmaz |
|---|---|
| Menüsor | File, Modifica, Visualizza, Impostazioni, Aiuto (Fájl, Szerkesztés, Nézet, Beállítások, Súgó); jobbra a verseny neve, a hívójel és az UTC-óra; mellette, amikor kell, a folyamatban lévő szünet, a sávon töltött idő és a verseny végéig tartó visszaszámlálás (5. fejezet) |
| Rádiósáv | frekvencia, üzemmódgomb, RUN/S&P, TUNE, a rádió állapota; jobbra a verseny sávjai, amelyeket ez a munkahely használ |
| Panelterület | napló, vett szöveg, QTC, check partial, pontok, cluster, térkép |
| Beviteli sor | hívójel, a versenyszám mezői, három információs sor, és amikor kell, a figyelmeztetések és a «Da finire» (Befejezendő) QSO-k; jobbra az F1–F12 makrók 3 sorban × 4 oszlopban |
| Állapotsor | QSO, pontok, szorzók, QTC, ODX, rate; pontszám; erősítő; jobbra a kiadott szöveg és az üzenetek |

### Rádiósáv

- **Frekvencia** kHz-ben, a rádióból kiolvasva. Piros lesz, «CAT megszakadt» felirattal, ha a rádió már nem válaszol (10. fejezet). Mellette pirossal megjelenhet: «A PTT nem engedett el: ellenőrizze a rádiót» (10. fejezet). IC-9700-nál, ha a rádión a SUB van kiválasztva, az alatta lévő sorban **hallgatás: 432,200 ⇄** látszik: a napló, a számok és a forgató a MAIN-en marad, egy kattintás pedig felcseréli őket. Ha a végén «?» áll, a program még nem tudja, a két vevő közül melyik váltott sávot (10. fejezet).
- **Üzemmódgomb**. Kattintás: a verseny üzemmódjai közül a következő; rövidhullámon az RTTY is sorra kerül, ha a verseny nem engedi (figyelmeztetés emlékeztet, hogy ezek a QSO-k 0 pontot érnek). Jobb gomb: minden üzemmód (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). A versenykiírásban nem szereplő üzemmód jelölése «non previsto dal regolamento: QSO a 0 punti» (a kiírás nem engedi: 0 pontos QSO): ezek a QSO-k nem adnak szorzót, és az állomással a helyes üzemmódban újra lehet dolgozni. A csak az aktuális sávon nem megengedett üzemmód mellett «csak figyelmeztetés» áll: a QSO így is rögzül. Az FM és az AM SSB-nek számít.
- **RUN / S&P**. Kattintás: váltás a kettő között (Alt+U is). RUN módban a gomb sárga. HF-en magától is vált: az F1 RUN-ba tesz, a VFO-t a CQ frekvenciájáról elforgatva pedig S&P-re vált. A **Ctrl+Q** visszatér a CQ frekvenciájára és üzemmódjára, RUN-ban (5. fejezet).
- **TUNE**: vivő hangoláshoz (10. fejezet). Hangolás közben a gomb színt vált és számolja a másodperceket.
- **− 28 WPM +** (csak CW-ben, a TUNE mellett): a CW-sebesség egérrel, kattintásonként 1 WPM vagy a görgővel; PgUp / PgDn 2-vel.
- **Az állomás panelje** (választható): egy sor a sáv alatt, csak ha van forgató (10. fejezet, «Forgatók») vagy távoli rádió IP-TRX-CTRL-lel.
- **A rádió állapota**: a rádió neve és a kapcsolat állapota, split, RIT, billentyűző és CW-sebesség, a forgató azimutja, esetleges RTTY-hibák.
- **A verseny sávjai** (jobbra, legfeljebb 10), azok közül, amelyeket ez a munkahely használ (15. fejezet). Az aktuális sáv kiemelt; az éppen beírt hívójelhez a többi sáv színezett: szorzó, új, dupla (áthúzva). Kattintás egy sávra: QSY az adott sávon az aktuális üzemmódban utoljára használt frekvenciára, ennek hiányában egy jellemző frekvenciára.

### Állapotsor

Balra: `QSO`, `Punti` (pontok), `Molt.` (szorzók), `QTC`, `ODX` (URH), `Rate` az utolsó 10 QSO alapján; utána nagyban a pontszám, az erősítő állapota és, ha be van kapcsolva, a zajcsökkentés `NR 1,2 %` (felhasznált CPU; kattintás = be/ki). Bekapcsolt visszahallgatásnál ott van a **↺ 30 s** is (9. fejezet). Jobbra: az utolsó adás szövege (`TX: …` vagy fóniában `▶ F1 …`) és a program üzenetei, amelyek 8 másodperc után eltűnnek.

### Automatikus elrendezés

Ha az **Visualizza › Disposizione pannelli…** (Nézet › Panelelrendezés…) értéke «automatica» (automatikus, alapértelmezett), az elrendezés az ablak szélességétől függ, elosztva a Caratteri e dimensione (Betűtípusok és méret) alatt választott mérettel:

| Szélesség | Elrendezés |
|---|---|
| 1200 px alatt (kompakt) | balra a sávtérkép; utána a napló, alatta digitális üzemmódokban a vett szöveg; jobbra fülek: Check, QTC, Punti, Mappa (pontok, térkép) |
| 1200–1700 px (közepes) | balra a sávtérkép; napló, rögzített Check partial, fülek (Mappa, QTC, Punti) |
| 1700 px felett (széles) | balra a sávtérkép; középen a napló, alatta egymás mellett a vett szöveg és a QTC; jobbra fent a Check, lent a fülek (URH-versenyekben térképpel: nagy térkép jobbra fent, alatta fülekben a Check és a Punti) |

URH-versenyekben a térkép elhagyható: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Nézet › Térkép URH-versenyekben: igen/nem — módosítás) (alapértelmezés: igen).

Az oszlopok között egérrel húzható elválasztó van, amellyel az oszlopok (band map, napló, check, pontok/térkép) szélesebbé vagy keskenyebbé tehetők; a választott szélességek megmaradnak, minden elrendezéshez.

A **Testo ricevuto** (Vett szöveg) panel csak digitális üzemmódokban (RTTY, PSK, FT8, FT4) és bekapcsolt dekóderrel CW-ben jelenik meg. A **QTC** panel csak a QTC-t használó versenyekben (WAE) jelenik meg. Lokátoros versenyekben a térkép a lokátortérkép. A lokátortérkép egérrel húzva mozgatható; a görgő a nagyítást változtatja (az egér alatti pont helyben marad); dupla kattintás = újra a saját lokátorára középre igazítva. Egy pöttyre kattintva 15 másodpercig látszanak a QSO részletei: hívójel, idő, sáv, üzemmód, adott és vett versenyszám, km, pontok és bónusz. A térkép címsorában: **Etichette** (Feliratok) (a négyzetek nevei, ha van hely) és **Confini** (Határok) (partvonalak és országhatárok, a zónatérképeken is); a választások megmaradnak. A **Stati USA** (USA-államok) választás az 50 államot mutatja (Alaszka és Hawaii a lenti keretben): zölddel a megdolgozottak (a vett versenyszám alapján), lent a számlálóval.

**Pontszámsáv.** A rádiósáv alatt, nagy betűkkel: QSO-k, pontok, szorzók (ha a versenyben vannak), QTC-k és rate. A rádiósávban, a rádió állapota mellett: URH versenyekben az **ODX** (hívójel és km), a pontszám jobbra a sávban; rövidhullámon a **pontszám**. A naplóban az utolsó oszlop az új szorzókat mutatja, a bónuszos versenyekben (IAC: új négyzet) pedig az adott QSO-val szerzett bónuszt (pl. «bonus +500 JN61»).

**Nem megengedett üzemmód vagy sáv.** Ha a kiírás azon a sávon nem engedi az aktuális üzemmódot, a mezők alatt keretezett sor jelenik meg az okkal, például «⚠ 2 m FM: …». Ez csak figyelmeztetés: a QSO így is rögzül. Ahol az FM 10 GHz-től felfelé megengedett, ott azokon a sávokon nem figyelmeztet. Kikapcsolása: **Tasto Invio** (Enter billentyű; 15. fejezet).

**A verseny vége.** Az utolsó 15 percben az óra mellett «Vége 12 perc múlva», majd «A VERSENY VÉGET ÉRT» olvasható. Az utána készült QSO-k «(a vége után)» jelöléssel a naplóban maradnak, és 0 pontot érnek. Ez csak ott történik, ahol a verseny dátuma és időtartama biztos; a kezdés az aktív órák ablakában javítható (Ctrl+O). Kikapcsolása: **Tasto Invio** (Enter billentyű; 15. fejezet).

**Naplósorok.** A napló egy sorára jobb gombbal kattintva megnyílik az adott QSO szerkesztőablaka (OK ment, Mégse változatlanul hagyja; a pontszám minden esetben elölről újraszámolódik). A napló üres részére jobb gombbal kattintva menü nyílik, ahol kiválasztható, hány sor látszik (mind, utolsó 5, 10, 15, 20), a kijelölt QSO-ra vonatkozó pontokkal együtt; a **Ctrl+jobb gomb** egy soron ahhoz a QSO-hoz nyitja meg. A **Visualizza › Righe del log: … — cambia** (Nézet › Naplósorok: … — módosítás) ugyanezek között vált sorban. Szám esetén a napló ennyi sor magasságát foglalja el, a maradék hely a vett szövegé és a vízesésé.

### Egyéni zónás elrendezés

Az **Visualizza › Disposizione pannelli…** (Nézet › Panelelrendezés…) ablakban jelölje be a **Personalizzata** (Egyéni) lehetőséget, és válasszon zónát minden panelnek:

| Zóna | Elhelyezkedés |
|---|---|
| Sinistra (bal) | bal oldali oszlop |
| Centro (közép) | a közép felső része |
| Centro in basso (közép lent) | a közép alsó része |
| Destra in alto (jobb fent) | jobb oldali oszlop, fent |
| Destra in basso (jobb lent) | jobb oldali oszlop, lent |
| Nascosto (rejtett) | a panel nem látható |

| Panel | Alapértelmezett zóna |
|---|---|
| Log (napló) | Centro |
| Testo RTTY/CW (RTTY/CW szöveg) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (pontok) | Destra in basso |
| Cluster | Sinistra |
| Mappa (térkép) | Destra in basso |

Az ugyanabba a zónába tett panelek fülekké válnak. Az üres zóna eltűnik; közép nélkül az utolsó oszlop kapja a maradék helyet. A zónák közötti elválasztók egérrel húzhatók, és a méretek indításról indításra megmaradnak. A **Ripristina le zone di serie** (Alapértelmezett zónák visszaállítása) visszaállítja a fenti táblázatot.

> ℹ Megjegyzés: Ha a QTC-t «Nascosto» értékre állította, a WAE-ben a Ctrl+Z visszahelyezi az alapértelmezett zónájába.

### Betűtípusok és méret

**Visualizza › Caratteri e dimensione…** (Nézet › Betűtípusok és méret…):

| Mező | Mit csinál |
|---|---|
| Interfaccia (felület) | a menük, panelek, gombok és ablakok betűtípusa. Alapértelmezés szerint Inter (mellékelve, áthúzott nulla); vagy egy rendszerbetűtípus |
| Spaziatura fissa (fix szélességű) | a hívójelek, a versenyszám-mezők, a napló és a vett szöveg betűtípusa. Alapértelmezés szerint Roboto Mono (mellékelve, áthúzott nulla) |
| Dimensione (méret) | 80, 90, 100, 110, 125, 140, 160 %: az egész ablakot nagyítja vagy kicsinyíti, a szöveggel együtt |
| Anteprima (előnézet) | próbasor a fix szélességű betűtípussal |

A felület betűtípusa teljesen a következő indítástól érvényes; a méret és a fix szélességű betűtípus azonnal (néhány mező a következő indítástól).

**Ablakrészenként.** Az általános mezők alatt egy táblázat van, az ablak minden részének egy sorral: Napló, Bandmap és cluster, Check partial, Vett szöveg (RTTY/CW), Pontok, QTC, Térkép és Beviteli sor (hívójel, versenyszám-mezők és az alattuk lévő információs sorok; az F1–F12 billentyűk nem). Mindegyiknél válassza ki a **betűtípust** («come il resto» (mint a többi) = az általános) és a **méretet** pontban, a rész fő szövegére vonatkoztatva (például a check partial hívójeleire vagy a hívójelmezőre); «auto» = alapértelmezett méret, zárójelben feltüntetve. A rész többi eleme (címek, fejlécek, mezők) arányosan nő vagy csökken, a bandmapben rajzolt hívójelekkel és a térkép felirataival együtt. Az előnézet mutatja a választást; a **Ripristina** (Visszaállítás) egy sort «come il resto / auto» értékre állít vissza, a **Ripristina tutte le sezioni** (Minden rész visszaállítása) mindet. A választások OK után azonnal érvényesek, újraindítás nélkül, és hozzáadódnak az általános Mérethez (%).

A **Tema** (Téma) (Visualizza › Tema menü (Nézet › Téma)) az NBMODES-IC8TEM hat témájának egyikét választja: **Chiaro** (Világos), **Notte** (Éjszaka), **Nero** (Fekete), **Pastello azzurro** (Pasztellkék), **Malva** (Mályva) és **Scia meteorica** (Meteornyom) (a Notte, a Nero és a Scia meteorica sötét), vagy az elválasztó vonal után a YA-CONTEST három saját témájának egyikét, mind sötétek és hosszú műszakokra készültek: **Arancione** (Narancs: meleg barna háttér, narancssárga vezérlők, aranysárga figyelmeztetések), **Verde** (Zöld: sötétzöld konzol, a második sorozat szorzói limezöldben) és **Rosso** (Piros: majdnem fekete háttér piros kiemelésekkel, kevés kék fény: éjszakára való). A három témában az állapotszínek jól elkülönülnek: új hívójel világoskékben (a Rossóban halvány aranyban), új szorzó pirosban, dupla szürkén áthúzva. A pont a használt témát jelöli; a váltás azonnal érvényes, újraindítás nélkül, a band mapre, a térképekre és a párbeszédablakokra is, és mentve marad. Alapértelmezés szerint a téma Notte; aki a régi sötét témát használta, a Notte-t kapja, aki a világosat, a Chiaro-t.

### A panelek

**Log (napló).** Oszlopok: UTC, Banda (sáv), Modo (üzemmód), Nominativo (hívójel, a duplákon «(dupe)» jelöléssel), Inviato (adott), majd minden vett mezőnek egy oszlop a verseny feliratával, Pt (pontok) és Molt. (új szorzók; «×2», «×3», ha a QSO egynél többet hoz). A Banda oszlopban a «⚠» megszakadt CAT mellett készült QSO-t jelöl; a «(kiegészítendő)» hiányos versenyszámmal mentett QSO-t; «(a vége után)» a verseny vége után készült, 0 pontot érő QSO-t; «(nem megerősített lok.)» a program által javasolt, de sosem hallott lokátort. Dupla kattintás egy soron: a QSO szerkesztése. Jobb gomb egy soron: ugyanaz. Delete: törli a kijelölt QSO-t, kérdés után. A többi lehetőséghez, köztük a **Locatore confermato** (Lokátor megerősítve) és a **… è di…** (… országa…; a helyes ország, 5. fejezet) ponthoz Ctrl+jobb gomb a soron. A naplóra kattintás után elég gépelni: a betűk, számjegyek és az Enter visszakerülnek a hívójelmezőbe.

**Check partial.** Négy csoport: a MASTER.SCP/Master.dta azon hívójelei, amelyek tartalmazzák a beírtakat (a pontosan egyező színesen), **N+1** (egy jelben eltérő hívójelek, az üzemmódra jellemző hiba szerint rendezve), **Nel log** (a naplóban: a hasonló hívójelű utolsó QSO-k; szürkével az aktuális sávon lévők), **Call history / locatore** (call history / lokátor). Kattintás egy hívójelre: a hívójelmezőbe kerül.

**Szorzók sávonként és üzemmódonként** (**Visualizza › Moltiplicatori per banda e per modo…** (Nézet › Szorzók sávonként és üzemmódonként…) vagy **Ctrl+M**): ablak minden szorzótípushoz egy táblázattal (ország, zóna, IOTA, megye…); minden megdolgozott értéknél pipa azoknak a sávoknak és üzemmódoknak (CW, SSB, DIG) az oszlopában, ahol már megdolgozta, alul az összegekkel. Ahol a szorzó sávonként **és** üzemmódonként számít, a sáv cellájában az üzemmódok betűi állnak: **C** = CW, **S** = SSB, **R** = RTTY (**D** = digitális, ha a verseny egynél többet enged); telt = megvan, halvány = hiányzik. Az egeret fölé víve teljes szöveggel olvasható. A betűk az ARI DX-ben is megjelennek (C, S, R), ott azonban a szorzó sávonként csak egyszer számít. Minden QSO-nál magától frissül; a **Cerca** (Keresés) mező szűr (pl. DL, 14, EU-031). Minden táblázat alatt összesítés áll: hányat dolgozott meg a lehetségesek közül, és a hiányzók listája, ha a halmaz ismert (megyék, USA-államok, szekciók és a verseny többi listája; CQ-zónák 1–40 és ITU-zónák 1–90); IOTA-nál, betöltött hivatalos listával, a kontinensenkénti szám (EU, AF, AS, NA, OC, SA, AN). A sávonként számító szorzóknál (például az SP DX RTTY powiatjai, 380 rövidítés) sávonként is van egy sor, «20 m: lavorati 12 su 380, mancano 368» (20 m: 12 megdolgozva 380-ból, 368 hiányzik): egy kattintás megnyitja az adott sávon hiányzók listájával. A térképen az **Isole IOTA** (IOTA-szigetek) választás narancssárgával mutatja a megdolgozott csoportokat a lista összes csoportja fölött.

**A rate alakulása** (**Visualizza › Andamento del rate…** (Nézet › A rate alakulása…) vagy **Ctrl+R**): ablak, amely minden QSO után magától frissül (és 30 másodpercenként, mert az utolsó percek rate-je új QSO nélkül is változik). A duplák nem számítanak.

- Felül a rate-ek QSO/órában: **ultimi 10 QSO** (utolsó 10 QSO) és **ultimi 100 QSO** (utolsó 100 QSO) (mint az állapotsorban: a QSO-k osztva a legrégebbitől mostanáig eltelt idővel), **ultimi 60 minuti** (utolsó 60 perc), **ultimi 10 minuti** (utolsó 10 perc), valamint a verseny **migliori 60 minuti** (legjobb 60 perc) és **migliori 10 minuti** (legjobb 10 perc) értéke a befejezésük idejével.
- A felső grafikon: minden UTC-óra QSO-i, **banda** (sáv), **modo** (üzemmód) szerint vagy **run / S&P** bontásban (**Barre** (Oszlopok) választó). Rögzített színek, amelyeket a színeket rosszul látók is meg tudnak különböztetni; nyolcnál több sáv vagy üzemmód esetén az utolsók az «altre» (egyéb) csoportba kerülnek. Ha az egeret egy óra fölé viszi, megjelenik a részletezés: QSO-k, pontok, új szorzók, a sáv/üzemmód szerinti bontás, run és S&P, az összesítettek és, ha van, az előző napló ugyanabban az órában.
- Az alsó grafikon, ugyanazzal az időtengellyel: az összesített **QSO**, **punti dei QSO** (QSO-pontok) vagy **punteggio** (pontszám) (**Cumulato** (Összesített) választó). A pontozott vonal a verseny végéig folytatódik az utolsó 60 perc rate-jével.
- **Confronta con** (Összehasonlítás ezzel): ugyanannak a versenynek egy naplója (általában a tavalyi) a naplómappából, vagy **Altro file…** (Másik fájl…); szaggatott vonallal látszik, a kezdettől számított órák szerint igazítva, az összesített QSO-kkal vagy pontokkal. A **Togli** (Eltávolítás) elrejti.
- A **Per banda** (Sávonként) és **Per modo** (Üzemmódonként) táblázat: QSO-k, pontok, új szorzók, részesedés az összesből és az utolsó óra QSO-i.
- **Proiezione a fine contest** (Előrejelzés a verseny végére): kezdet (az első QSO egész órája) és vég (a szabályzat szerinti időtartamból, ha a definíció megadja), átlagos és jelenlegi rate, hány QSO lesz a végén a jelenlegi és az átlagos rate-tel, és becsült pontszám a mostani szorzókkal (valójában még nőnek: ez óvatos becslés).
- **Obiettivo** (Cél): írjon be egy QSO- vagy pontszámot; az ablak megmondja, mennyi hiányzik még, és milyen rate kell a végéig, összevetve a jelenlegivel. A cél mentve marad.

**Punteggio (pontszámítás).** Sávonkénti táblázat QSO-kkal, pontokkal és minden szorzótípusnak egy oszloppal, majd az összegek, a pontszám, a képlet, (50 MHz-től felfelé) a **Media pt** (Átl. pont) (pont QSO-nként, a versenykiírás szerinti számítással) és a **Media km** (Átl. km) (a távolság valódi átlaga, szorzók és bónuszpontok nélkül) oszlop, a duplák, a rate az utolsó 10 és 100 QSO alapján és az időtartam.

**Bandmap e cluster (sávtérkép és cluster).** Az aktuális sáv spotjai (alapértelmezés szerint az utolsó 30 percből), kattintható frekvenciavonalzón (11. fejezet).

**Mappa (térkép).** Három nézet a panel legördülő menüjéből: **Locatori (VHF)** (lokátorok, URH), **Zone CQ** (CQ-zónák), **Zone ITU** (ITU-zónák). A kezdő nézet a versenytől függ.

- Lokátorok: a megdolgozott négyzetek zölddel, 250, 500, 750 és 1000 km-es körök, minden QSO-hoz egy vonal (a leghosszabb, az ODX, sárgával), a forgató szektora, a keresett állomás lila négyzetként, lent kiírva az ODX. Kell hozzá az Ön lokátora a Stazione ablakban.
- Zónák: világtérkép a megdolgozott zónákkal zölddel és az aktuális hívójel zónájával sárgával; lent «zone lavorate: n/40» (megdolgozott zónák: n/40, vagy n/90).

## 4. Verseny megnyitása és a Cabrillo-fejléc

### Új verseny

A **File › Nuovo contest…** (Fájl › Új verseny…) megnyitja a versenyek listáját. A **Cerca** (Keresés) mezőbe írja be a név vagy a Cabrillo-kód egy részét. Ez egy táblázat, versenyenként egy sorral: **Data** (Dátum: mikor rendezik legközelebb), **Contest** (Verseny), **Cabrillo / titolo EDI** (Cabrillo / EDI-cím: a naplófájlba írt név), **Modi** (Üzemmódok), **Bande** (Sávok), **Ore** (Órák). Egy oszlopcímre kattintva rendez, újabb kattintás megfordítja; alapértelmezés szerint dátum szerint rendez, a mai naptól előre, és a választott rendezés megmarad. A normál betűvel írt dátum a közzétett; a **≈** azt jelenti, hogy a verseny szabályából számított (pl. «secondo weekend completo di marzo» (március második teljes hétvégéje)), ezért ellenőrizendő; dőlt betűvel állnak azok a versenyek, amelyeknek csak a hónapja ismert («giorno da fissare» (a nap még kitűzendő)), a lista végén pedig azok, amelyeknek csak egy már lezajlott kiadása ismert. Ha az egeret egy soron megállítja, megjelenik a versenykiírás szövege. Jobbra választható a kör (**Tutti** (Mind), **HF**, **VHF / UHF / SHF**) és a dátumok (**Tutte le date** (Minden dátum), **Solo date accertate** (Csak biztos dátumok), **Prossimi 30 giorni** (Következő 30 nap)). A más ország állomásainak fenntartott versenyek, vagy amelyekben az Ön országából nem lehet pontot szerezni, **szürkén** látszanak, a név mellett az okkal (pl. «in classifica solo stazioni in Germania» (az eredménylistán csak németországi állomások), «da fuori W/VE non si fanno punti» (W/VE-n kívülről nincs pont)); az ország a **Stazione** (Állomás) hívójeléből adódik. Továbbra is kiválaszthatók.

Induláskor a program újranyitja az utolsó versenyt és az utolsó naplót. Ha a verseny megadott napló nélkül nyílik meg, a fájl neve `CODICE_AAAA.yalog`. Ha az a napló nem található (a pendrive, a hálózati meghajtó vagy a felhő még nem áll készen), a program megáll és megkérdezi: **Riprova** (Újra), **Scegli il log** (Napló kiválasztása) vagy **Comincia un log nuovo** (Új napló kezdése). Ha új naplót kezd, a korábbit a program nem felejti el: amikor újra megjelenik, felajánlja.

**Többfordulós vagy több estés versenyek.** Ha induláskor a megnyitott napló fordulója véget ért, és ugyanannak a versenynek egy másik fordulója folyamatban van vagy 6 órán belül kezdődik, a program magától új naplót nyit ugyanazokkal az adatokkal, és ezt jelzi. Az előző napló érintetlen marad: a **File › Apri log…** (Fájl › Napló megnyitása…) alatt megtalálja. Nem történik meg azzal a naplóval, amelyet Ön nyitott meg az utolsó 24 órában; több operátoros üzemben, vagy ha a dátumok nem biztosak, csak figyelmeztetés van. Kikapcsolása: **Dati e categoria** (Adatok és kategória), **Contest a tappe** (Többfordulós verseny) pont.

**Az alapadatok kezdés előtt.** Ha a versenyt az **Avanti** (Tovább) gombbal vagy dupla kattintással kiválasztotta, megnyílik az űrlap azokkal az adatokkal, amelyek a Cabrillo- vagy az EDI-fájlba kerülnek: hívójel, lokátor, zónák, teljesítmény, antenna, cím, az adott verseny cseréjében szereplő adatok (tartomány, szekció, IOTA, tagsági szám), sávok és üzemmódok, név, e-mail, klub, operátorok, kategória vagy EDI-szekció. Már ki van töltve az ebben a versenyben legutóbb használt értékekkel, vagy ha ilyen nincs, az általánosakkal; a **Rimetti i dati di Impostazioni › Stazione** (A Beállítások › Állomás adatainak visszaállítása) az utóbbiakhoz tér vissza. A hívójel módosításakor (pl. EA8/IC8XYZ) a zónákat újraszámolja. A létrehozandó fájl neve a lokátor alatt olvasható. Az **Apri il contest** (Verseny megnyitása) létrehozza a naplót; az **Annulla** (Mégse) után az előző marad nyitva. Rögtön utána megnyílik a **Controlla i messaggi** (Üzenetek ellenőrzése) ablak (6. fejezet).

A **File › Apri log…** (Fájl › Napló megnyitása…) megnyit egy meglévő `.yalog` naplót: a verseny, a hívójel, a lokátor és a kategória ismét az lesz, amellyel készült, mert a naplóba vannak írva.

Verseny megnyitásakor:

- ha az aktuális üzemmód nem tartozik a versenyhez, a verseny első üzemmódjára vált;
- ha a sáv nem tartozik a versenyhez, a verseny egyik sávjára vált;
- a versenyszám mezői és a napló oszlopai a versenykiírást követik;
- a fejléc adatai és a kategória az erre a versenyre mentett értékekre állnak vissza.

### A naplófájl

A `.yalog` napló csak hozzáírásra szolgáló szövegfájl: minden bevitel, módosítás, törlés és QTC egy sor, amely azonnal lemezre íródik. A neve `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, például `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` (a «/» helyén «-» áll): ugyanannak a versenynek két naplója, az egyik otthonról, a másik kitelepülésről, a nevéről megkülönböztethető. Ha nyitott naplónál kijavítja a hívójelet vagy a lokátort, a fájl neve is megváltozik (többoperátoros üzemben nem). Az első sorban a napló alapadatai vannak. A korábbi verziókkal készült naplók megtartják a nevüket, és az első megnyitáskor kapják meg az adatokat. Ha a számítógép kikapcsol, legfeljebb a folyamatban lévő QSO vész el; az összeomlás után félbemaradt sort újraolvasáskor kihagyja. Az **File › Apri cartella dei log** (Fájl › Naplómappa megnyitása) megnyitja a mappát.

**Ugyanaz a napló kétszer megnyitva.** Ha a napló már nyitva van a YA-CONTEST egy másik példányában, ezen a PC-n vagy a hálózat egy másik gépén, itt **csak olvasásra** nyílik meg, felül piros csíkkal: megnézheti és exportálhatja, de nem rögzíthet, nem javíthat és nem törölhet. Így a sorszámok nem ismétlődnek. Ha innen akar írni, zárja be a másik példányt, és nyomja meg a csíkon a **Rileggi il log** (Napló újraolvasása) gombot. A csak olvasásra megnyitott példányban módosított beállítások sem kerülnek mentésre. Ha két példány különböző naplókkal van nyitva, mindegyik csak azt menti, amit ott módosított.

**Újabb verzióval készült napló.** Az 1.0-tól minden naplóban benne van, a YA-CONTEST melyik verziójával készült. Ha egy újabb verzió naplóját nyitja meg, például egy nem frissített második PC-n, a program előbb másolatot készít róla a napló mellé, `…_versione-1-2-0.copia-data-ora.yalog`, majd felül egy sárga csíkban jelzi, a másolat elérési útjával. Azonnal dolgozhat: azok az adatok, amelyeket ez a verzió nem ismer, nem látszanak, de egy QSO vagy QTC javításakor a naplóban maradnak. Naplónként és verziónként egyetlen másolat készül. Ha a másolás nem sikerül, a csík megmondja, miért, és a napló így is megnyílik. A figyelmeztetés csak akkor jelenik meg, ha a napló formátuma valóban megváltozott, nem minden verziónál; kikapcsolása: **Impostazioni › Rete › Backup** (Beállítások › Hálózat › Biztonsági mentés), **Log di una versione più nuova** (Újabb verzió naplója) jelölőnégyzet, de a másolat akkor is elkészül.

### A verseny adatai és kategóriája

Az **Impostazioni › Dati e categoria di questo contest…** (Beállítások › A verseny adatai és kategóriája…) tartalmazza a Cabrillo, az EDI és az online pontszám fejlécét. Legfelül a **Stazione in questo contest** (Állomás ebben a versenyben): csak ebben a versenyben használt hívójel és lokátor (alapértelmezésként az általánosak az **Impostazioni › Stazione** (Beállítások › Állomás) menüből; például különleges hívójel vagy hordozható lokátor). A rádiósávban, a frekvencia előtt a megnyitott verseny hívójele és lokátora látszik. Ezek ugyanazok az adatok, mint az új verseny előtt megnyíló űrlapon, és **a megnyitott naplóhoz tartoznak**: a módosításuk nem érinti a többi naplót. Az általánosakkal megegyező adatok követik az **Impostazioni › Stazione** változásait.

Ha a watt meghaladja a választott kategória határát, az ablak jelzi: «⚠ 1000 W meghaladja a(z) LOW kategória határát (100 W): javítsa a kategóriát vagy a wattot, ha hibás.» Ez csak figyelmeztetés. Ha a teljesítményt, a zónát vagy a megyét akkor módosítja, amikor már vannak QSO-k, egy másik figyelmeztetés megmondja, hányban szerepel még az előző versenyszám: a napló magától nem változik.

| Mező | Mit csinál |
|---|---|
| Nome, Email, Club (név, e-mail, klub) | a napló fejléce |
| Operatori (multi-op) (operátorok) | az operátorok hívójelei |
| Operatore (operátor) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (segítség) | NON-ASSISTED, ASSISTED (ha clustert, RBN-t vagy skimmert használ) |
| Banda (sáv) | ALL vagy egyetlen sáv (VHF/UHF/SHF is, pl. 20M, 2M, 432) |
| Potenza (teljesítmény) | HIGH, LOW, QRP (a határok a versenykiírásban) |
| Modo (üzemmód) | MIXED, CW, SSB, RTTY, DIGI, FM; együzemmódos versenyekben mindenképp a verseny üzemmódja érvényes |
| Trasmettitori (adók) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (állomás) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (idő) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (csak ha a versenykiírás előírja) |
| Progressivo (Sorszám) | csak olvasható: egyetlen sorozat, vagy minden sávon 001-től, a verseny és a kategória szerint |
| Controllo della categoria (A kategória ellenőrzése) | **Prima dell'invio controlla i QSO fuori dalla categoria** (Beküldés előtt ellenőrizze a kategórián kívüli QSO-kat): alapértelmezés szerint be, minden versenyre érvényes. Bekapcsolva a Cabrillóban bejelentett pontszám az Ön kategóriájáé; kikapcsolva a teljes naplóé (14. fejezet) |
| Promemoria d'invio (Beküldési emlékeztető) | **All'avvio ricordami i log ancora da mandare** (Induláskor emlékeztessen a még beküldendő naplókra): alapértelmezés szerint be, minden versenyre érvényes (14. fejezet) |
| Contest a tappe (Többfordulós verseny) | **All'avvio apri un log nuovo se ne comincia un'altra** (Induláskor nyisson új naplót, ha új forduló kezdődik): alapértelmezés szerint be, minden többfordulós vagy több estés versenyre érvényes |

A kategória a többoperátoros üzemben az adási szabályok kiválasztására is szolgál (12. fejezet). A **CLASSIC** overlay-jel (CQ WW és CQ WPX) a program a normál mellett magától kiszámolja a Classic pontszámot is (5. fejezet, *Ore di attività e pause* (Aktív órák és szünetek)); a CLASSIC szó nélkül a kategóriában nem számolja. A Cabrillo a választott kategóriát tartalmazza. Az IOTA-ban a már elmentett DXPEDITION szó megmarad.

**Állomásnapló.** A **File › Log di stazione** (Fájl › Állomásnapló) megnyitja a mindennapi, versenyeken kívüli forgalom naplóját: egyetlen fájl, a `STATION_log.yalog`, amely soha nem ér véget. Nincs benne pontszám, szorzó, sem dupla. A hívójelet, a riportokat, a nevet, a QTH-t és a megjegyzéseket kell beírni; a mezők alatt a «Mai collegato» (Még nem volt összeköttetés) felirat olvasható, vagy az, hogy hányszor és mikor dolgozott már azzal az állomással.

A **File › Copia questo contest nel log di stazione** (Fájl › A verseny másolása az állomásnaplóba) hozzáadja a megnyitott verseny QSO-it, kihagyva azokat, amelyek már benne vannak.

## 5. QSO-k bevitele

### A hívójelmező és a versenyszám

Írja be a hívójelet: minden magától nagybetűssé válik. 3 karaktertől a mezők alatt három sor jelenik meg:

1. ország, kontinens, CQ-zóna, távolság km-ben és azimut;
2. **DOPPIO su questa banda** (dupla ezen a sávon, szürkével), vagy **Nuovo moltiplicatore: …** (új szorzó), vagy **Nuovo · n punti** (új · n pont). A hívójel úgy színeződik, mint az N1MM-ben: **zöld**, ha legalább két különböző szorzót ér (pl. CQ-zóna és ország), **piros**, ha egyet ér, áthúzott, ha dupla;
3. bekapcsolt QRZ.com esetén név, város, lokátor, QSL manager és LoTW (13. fejezet).

A versenyszám mezői a versenytől és – ha a kiírás így rendelkezik – a hívójeltől függően változnak (pl. W/VE vagy DX). A beviteli sorban a hívójel után először az áll, amit ad: **RST tx** (módosítható, például vegyes CW/SSB QSO-ban) és félkövérrel a **sorszám** és a többi adott adat, ha a verseny előírja; utána az, amit vesz (**RST rx**, sorszám, lokátor, szorzó). Az RST mező magától kitöltődik 599-cel (fóniában 59-cel), és követi az üzemmódváltást: CW-ről SSB-re váltva a 599-ből 59 lesz és fordítva (az Ön által beírt, 59/599-től eltérő riport megmarad). A program a már ismert versenyszámot javasolja, ebben a sorrendben: **e verseny naplója** (a legutóbbi QSO az állomással), a **call history**, a CQ- és ITU-zónákhoz pedig a **cty.dat**. Ha javítja a zónát, az Öné marad. A mozgó állomások (/M, /MM, /AM, /R) helyzetét nem ajánlja fel újra a naplóból. Az IARU HF-ben a szövetségek állomásai a rövidítésüket adják (DARC, R1…): a mező ezt az ITU-zóna helyett elfogadja, a DA0HQ-nál és a hozzá hasonlóknál pedig nem javasol zónát. A program által javasolt érték (napló, call history, zóna, IOTA, lokátor) **szürke és dőlt**, amíg a mezőben szóközzel, Tabbal vagy Enterrel meg nem erősíti, vagy újra be nem írja: így megkülönböztetheti, amit hallott, attól, amit a program vár. A naplózás nem áll le; ha módosítja a hívójelet, a meg nem erősített érték frissül vagy törlődik.

**Mozgás a mezők között.** Szóköz vagy Tab: következő mező, mindegyiken végighaladva: hívójel, RST tx, RST rx, sorszám, lokátor. Shift+Tab: előző mező. A két riportban már a második számjegy van kijelölve: a `2` leütésével az 59-ből 52 lesz. Ha inkább rögtön a sorszámra lépne, az **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Beállítások › Rádió, billentyűző és hang… › Enter billentyű) alatt kapcsolja be: **Con Spazio: Salta i rapporti già scritti** (Szóközzel: A már beírt riportok átugrása); a Tab mindig minden mezőn végighalad.

**A riport módosítása.** Bármelyik mezőből az **Alt+V** a vett riportra, az **Alt+Shift+V** az adott riportra lép, a második számjegy már ki van jelölve; az Enter, a Szóköz vagy a Tab visszaviszi oda, ahol volt. A riport végére írhat **s** (scatter), **a** (aurora) vagy **m** (multipath) betűt: `59s`.

**Állomásváltás.** Ha másik állomást választ (egy spotot, egy hívójelet a vett szövegben vagy a check partialban), a sor kiürül és elölről kezdődik; ha csak a hívójelet javítja, a már beírt versenyszám megmarad. Egy teljes, de még nem rögzített QSO nem vész el egyetlen kattintással: először a «⚠ A QSO teljes, de nincs rögzítve: …» jelenik meg, és csak akkor lép tovább, ha 5 másodpercen belül megismétli ugyanazt a parancsot.

**Rövidített számok.** Bekapcsolt **Numeri abbreviati** (Rövidített számok; alapértelmezés szerint be, 15. fejezet) esetén a sorszámba írhat N = 9, T vagy O = 0, A = 1 jelet: «1TN» gépelés közben 109-re változik. A napló számjegyeket rögzít.

### Szabad bevitel: a teljes QSO egy sorban

Ha inkább mindent egy sorba írna, mint a TACLogban, kapcsolja be a **Scrittura libera** (Szabad bevitel) lehetőséget itt: **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Beállítások › Rádió, billentyűző és hang… › Enter billentyű; alapértelmezés szerint ki van kapcsolva). A hívójelmezőbe a részeket tetszőleges sorrendben írja, szóközzel elválasztva: `IK1ABC JN45OM 59R 014`. Alatta olvasható, melyik hová kerül: narancssárgával a kétesek, pirossal a nem értettek.

- A **Szóköz** elválasztja a részeket; a **Tab** a mezőkbe teszi őket, és oda lép; az **Enter** minden részt a mezőjébe tesz, és a QSO a szokásos módon folytatódik.
- A nem értett rész a sorban marad, és a QSO nem rögzül, még Ctrl+Enterrel sem. A javításhoz írja újra a részt.
- Ha egy rész kétes, a rögzítéshez második Enter kell.

| Beírás | Jelentés |
|---|---|
| `59R` | vett riport: 59 |
| `59SR`, `59AR`, `59MR` | vett riport, scatteren, aurórán vagy multipathon át |
| `59SS`, `59AS`, `59MS` | adott riport, scatteren, aurórán vagy multipathon át |
| `59S` | vett riport, scatteren át; 5 GHz alatt kétes, mert azt is jelentheti: «adott» |
| `45` | a sorszám; ha riport, írja így: `45R` |

### Enter: ESM vagy CT/QARTest stílus

Az **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Beállítások › Rádió, billentyűző és hang… › Enter billentyű) alatt választható. Alapértelmezés: ESM.

Üzem közbeni be- és kikapcsolásához ott a RUN melletti **ESM** gomb: zöld = bekapcsolva. Bekapcsolt ESM-mel keretet kapnak azok az F gombok, amelyek a következő Enterre elindulnak. CW-ben, RTTY-ben és fóniában működik.

**RUN-ból S&P-be magától** (csak HF; kikapcsolása: **Run/S&P automatico** (Automatikus Run/S&P), 15. fejezet). Az F1 RUN-ba tesz, és megjegyzi a CQ frekvenciáját, sávonként egyet. Ha a VFO-t CW-ben és RTTY-ben több mint 300 Hz-cel, fóniában több mint 1 kHz-cel elforgatja, S&P-re vált; a split nem számít. A **Ctrl+Q**, vagy egy kattintás a sávtérkép **CQ** jelére, visszatér a CQ frekvenciájára és üzemmódjára, RUN-ban. Ha Ön vált a gombbal vagy az Alt+U-val, Ön dönt, amíg újra meg nem nyomja az F1-et. Ha a frekvencia megváltozik, az automatikus CQ leáll.

**ESM (mint az N1MM-ben)**, RUN módban:

| Helyzet | Az Enter hatása |
|---|---|
| üres hívójelmező | F1 (CQ) |
| dupla hívójel | mint a többi: aki újra hív, gyakran nem szerepel vele a naplójában. Kikapcsolt **Lavora i doppi in RUN** (Duplák megdolgozása RUN-ban) mellett (15. fejezet): a «QSO B4» szövegű billentyű (alapértelmezés: F7) |
| hiányos versenyszám | F5 + F2 (az ő hívójele és a versenyszám), a fókusz a következő mezőre ugrik |
| arra a hívójelre már válaszolt, és a kurzor a még üres versenyszámon van | F8 (AGN): ismétlést kér |
| mint fent, de lokátoros versenyben csak a lokátor vagy csak a szám hiányzik | «LOC?», vagy az a billentyű, amelynek szövegében vagy feliratában «NR?» van (alapértelmezés: F9): csak azt kéri, ami hiányzik |
| teljes versenyszám | F3 (TU) és a QSO rögzítése |
| teljes versenyszám, de a hívójelet a válasz után javította | F5 + F3 (helyes hívójel és TU) és a QSO rögzítése |
| az előző helyére másik állomást írt be | F5 + F2 az új állomásnak; az előző versenyszáma törlődik |

S&P módban:

| Helyzet | Az Enter hatása |
|---|---|
| üres hívójelmező | semmi |
| kurzor a hívójelen | F4 (saját hívójel), minden lenyomásra; a kurzor ott marad |
| kurzor a még hiányos versenyszámban | F4 (saját hívójel) |
| kurzor a teljes (akár csak javasolt) versenyszámban | F2 (versenyszám) és rögzítés |
| Ctrl+Enter teljes versenyszámmal | F2 (versenyszám) és rögzítés, bármelyik mezőből |

Amikor az állomás válaszol Önnek, Szóközzel vagy Tabbal lépjen a versenyszámra. Válasz után tehát csak akkor halad tovább, ha Ön úgy dönt, és egy, a program által javasolt versenyszám magától semmit sem rögzít.

**A VFO elforgatása S&P-ben** (csak HF). Ha elhangol egy beírt, de még nem hívott állomásról, a hívójel törlődik a mezőből, így nem rögzít egy állomást egy másik frekvenciáján. A sávtérképen ott marad, ahol volt, halvány «nem hívott» jelöléssel. Ha már beírta a versenyszámot, semmihez nem nyúl. Kikapcsolása: **Cambio di stazione in S&P** (Állomásváltás S&P-ben; 15. fejezet).

**Mikor kerül a QSO a naplóba.** A QSO akkor rögzül, amikor a lezáró üzenet valóban elindul. Ha nem indul el (a rádió vagy a port nincs csatlakoztatva, a PTT nem kész, az adás nem megengedett, Esc még a kezdete előtt), a mezők kitöltve maradnak, és ez olvasható: «⚠ … nincs rögzítve, az üzenet nem indult el»: nyomja meg újra az Entert, vagy a **Ctrl+Enter** billentyűket, ha így is rögzíteni akarja. Ha az Escet már futó üzenetnél nyomja meg, a QSO a naplóban van, és a program ezt jelzi. Ha nincs mit adni, azonnal rögzül.

Fóniában az F5 + F2 két egymás utáni hangüzenet, bekapcsolt PTT mellett.

**LOC? és NR?** Fóniában, ha az üzenethez nincs WAV-fájl, vagy egyik billentyű neve sem «NR?», semmi nem megy ki, és egy figyelmeztetés arra kéri, hogy szóban kérdezze meg: «Hiányzik a szám: kérje szóban». Ha azt akarja, hogy a program kérje, válasszon WAV-fájlt, és írja a feliratába: `NR?`. CW-ben és RTTY-ben AGN megy ki, ha a «LOC?» üzenet üres, vagy ha egyik billentyűn sincs «NR?». Ha mindig AGN-t szeretne, kapcsolja ki: **Manca un pezzo** (Hiányzik egy rész; 15. fejezet).

**CT/QARTest stílus**: az Enter rögzíti a QSO-t, ha a versenyszám teljes; Ins = az ő hívójele és a versenyszám; + (a számbillentyűzeté is) = F3 (TU) és rögzítés. Ha egy mező hiányzik: «⚠ hiányzik …: a QSO nincs rögzítve».

Az **Ins** billentyű ESM módban is elküldi az «ő hívójele + versenyszám» üzenetet.

**«NR?» rögzítés után.** Üres hívójelmezőnél az F2, az Ins és a többi sorszámos üzenet az utoljára rögzített QSO versenyszámát ismétli, annak a sorszámával (az F1 és az F3 nem). Fóniában az alsó sáv mutatja a szóban megismétlendő számot: «123 ismétlése neki: …».

### Várakozó hívójelek (Alt+A)

RUN-ban van, és ketten hívják: írja be az első hívójelet, és nyomja meg az **Alt+A** billentyűket (vagy **Modifica › Metti in attesa il nominativo scritto** (Szerkesztés › A beírt hívójel várólistára tétele)). A hívójel a «Várakozik» sorba kerül, a mező felszabadul, és Ön megdolgozza a másikat. A QSO rögzítése után az első várakozó **magától a mezőbe** kerül: semmi nem megy ki, Ön válaszol az Enterrel. CW-ben, SSB-ben és RTTY-ben működik; CW-ben és RTTY-ben a vett szövegben lévő hívójelre **Ctrl + kattintás** is megfelel.

- **Kattintás** egy várakozó hívójelre: azonnal a mezőbe; **jobb gomb**: törlés. A színek a sávtérképéi.
- A már megdolgozott állomások figyelmeztetéssel kerülnek be; kikapcsolt **Lavora i doppi in RUN** (Duplák megdolgozása RUN-ban) mellett (15. fejezet) nem kerülnek be.
- Ha annak az állomásnak a versenyszámát már beírta, a hívójel a mezőben marad.
- A sor kiürül, ha üzemmódot vált, ha 1 kHz-nél többet elhangol, vagy ha S&P-re vált.

**Egyetlen üzenet.** RTTY-ben, ha valaki várakozik, a QSO-t lezáró Enter az F3 helyett egyetlen üzenetet küld, amely a következőt is hívja: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. CW-ben ez csak akkor történik, ha bekapcsolja: **Nominativi in attesa in CW** (Várakozó hívójelek CW-ben; 15. fejezet): `DL1ABC TU NOW OK2XYZ 5NN 124`. Fóniában soha.

**Félbemaradt QSO-k URH-n.** 50 MHz-től felfelé, ha már válaszolt egy állomásnak vagy vett tőle valamit, és a jel eltűnik, az **Alt+A** a **Da finire** (Befejezendő) QSO-k közé teszi, a mezők alá. S&P-ben mindig oda kerül. A szám újra szabad lesz: ha az állomás ismét hív, újat kap.

- **Kattintás** egy hívójelre: a frekvencia, az üzemmód és minden, amit vett, visszakerül a helyére, azok a részek is, amelyeket a program nem értett.
- **Jobb gomb**: **Gira l'antenna a …°** (Antenna forgatása ide: …°), az akkori irányba, vagy **Togli dall'elenco** (Törlés a listáról). Az antenna csak innen fordul.
- Hat látszik; a többi itt van: **még … ▾**.
- A lista a program bezárása után is megmarad. Az állomás akkor kerül le róla, amikor azon a sávon rögzíti a QSO-t, javított hívójellel is; ha visszavonja ezt a rögzítést, visszakerül a listára, amíg a napló nyitva marad. Csoportos üzemben az IAC-ben mindenki a sajátjait látja.

### Ellenőrzések rögzítés előtt

Rögzítés előtt a program ellenőrzi a mezőket:

| Mező | Ellenőrzés |
|---|---|
| Lokátor | 6 karakter (vagy 8; 4, ahol a kiírás megengedi), érvényes |
| 4 karakteres négyzet | ha a verseny négyzetet kér: érvényes (pl. JN61); ha 6 karaktert kér, a QSO csak Ctrl+Enterrel rögzül, és 0 pontot ér, amíg ki nem egészíti. 50 MHz-en az 1. régión kívülieknél elég a 4 |
| Sorszám | csak számjegyek, legfeljebb 5 |
| CQ-zóna | 1–40 |
| ITU-zóna | 1–90 (az IARU HF-ben egy szövetség rövidítése is) |
| Listás mező | az érték szerepel a megengedett listában (megyék, államok, szekciók…) |

Az UBA-versenyekben (UBA DX, PSK63, Spring, ON Contest) a **listában nem szereplő UBA-szekció** nem blokkol: a QSO úgy rögzül, ahogy beírta, és a mezők alatt megjelenik a «⚠ sezione … non in elenco — accettata come scritta» (… szekció nincs a listában — beírt formában elfogadva); a QSO az ellenőrizendő QSO-k közé is bekerül (File › Verifica del regolamento (Fájl › Szabályzat-ellenőrzés)). Az «XXX» (nem tagok) szerepel a listában: nincs figyelmeztetés, de az UBA DX-ben nem számít szorzónak. A belga különleges hívójelek (OR, OS, OQ, OP0…) külön prefixnek számítanak, a WPX szerint számolva (OR50UBA → OR50, OS0S → OS0).

Ugyanez érvényes az államokra, megyékre és szekciókra az ARRL-versenyekben (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), a CQ 160-ban, a CQ WW RTTY-ben, a NAQP-ban, a North American Sprintben, a RAC-ban, a Russian DX-ben, a Winter Field Dayben és a QSO partykban: a listán kívüli rövidítés úgy rögzül, ahogy beírta, figyelmeztetéssel, de **nem ad szorzót**, amíg ki nem javítja. Az ugyanazt a helyet jelölő rövidítések egynek számítanak: PQ és QC, PEI és PE, NWT és NT, és szinte mindenhol NL és NF.

Ha egy mező hibás, a QSO nem rögzül: az üzenet megmondja, mi a hiba, és a fókusz a mezőre ugrik. A **Ctrl+Enter** mindenképp rögzít.

Ha a **versenyszám hiányos**, Ctrl+Enterre megnyílik a «Hiányos QSO» ablak: megmondja, mi hiányzik, és hogy így a QSO 0 pontot ér. A **Salvalo lo stesso (S)** (Mentés így is (S)) «(kiegészítendő)» jelöléssel a naplóba teszi, a **Non salvarlo (N)** (Ne mentse (N)) elveti, az Esc visszatér a mezőkhöz. Az **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Beállítások › Rádió, billentyűző és hang… › Hiányos QSO) alatt választhatja a **Salva e consuma il numero** (Mentés, a szám elhasználódik) lehetőséget: azonnal ment, kérdés nélkül. Adás egyik esetben sincs. A kiegészítendő QSO nem teszi duplává az utána készült jót; ha kiegészíti, visszakapja a pontjait.

**Kétes hívójel.** Ha a hívójel nincs az adatbázisokban, és van hozzá hasonló, amint abbahagyja a gépelést (vagy kilép a mezőből), a mezők alatt megjelenik: «… nincs az adatbázisban; talán …». Ez csak figyelmeztetés: nem állítja meg az Entert.

**Ismeretlen ország és kitelepült állomások.** A mezők alatt megjelenhet az «ismeretlen ország: ellenőrizze a hívójelet» is, ha a cty.dat nem ismeri fel, és a «már megdolgozva így: IK1ABC, ekkor: 12:34», ha az állomás /P, /QRP, /M vagy /A jelzéssel vagy anélkül már a naplóban van. Kikapcsolásuk: **Tasto Invio** (Enter billentyű; 15. fejezet).

Ezután jönnek az **enyhe figyelmeztetések**, amelyek második Entert kérnek:

- a lokátor eltér az adott hívójelnél ismerttől (URH-versenyeken kívül; URH-n lásd alább);
- a sorszám sokkal magasabb az utolsó két órában vettekénél (legalább 10 QSO kell hozzá);
- a frekvencia minden sávon kívül esik («… kHz minden sávon kívül esik: a naplóban ide kerülne: …»).
- lehetetlen riport (pl. 95);
- félbemaradt hívójel (pl. «IK8?»);

- IOTA: a listában nem létező hivatkozás, a hívójelétől eltérő DXCC-országé, vagy eltér attól, ami az adott hívójelhez ismert (a naplóból, a call historyból, egy cluster-spotból vagy az országból).

Az első Enterre megjelenik a figyelmeztetés (sárgával, «Invio di nuovo per registrare» – Enter újra a rögzítéshez); a második Enterre a QSO rögzül.

**URH-versenyek: megerősítendő lokátor.** Lokátorcserés versenyekben (50 MHz-től felfelé), ha a vett lokátor nem egyezik az ugyanazzal az állomással ebben a naplóban lévő előző QSO-éval, a call historyéval vagy az adatbázisokéval (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), rögzítés előtt egy rövid kérdés jelenik meg, például «JN61FW atteso (call history): registro JN61FX?» (JN61FW várt (call history): rögzítsem a JN61FX-et?). **Enter** = Igen, a QSO a beírt lokátorral rögzül; **Esc** = Nem, vissza a lokátormezőre a javításhoz. Ha az állomás több négyzetben ismert, és a beírt lokátor ezek egyike, nem kérdez. A szokatlan távolságokat forgalom közben nem jelzi, csak a szabályzat-ellenőrzésben.

**Lokátor és ország.** Ha abban a négyzetben nem ismert állomás abból az országból, a mezők alatt például ez jelenik meg: «JN41: itt nem ismert DL állomás». Nem állítja meg az Entert; a Holdon keresztüli versenyeken nincs.

**Sosem hallott lokátor.** Ha úgy rögzít, hogy a lokátor még szürke, vagyis a program javasolta, a QSO-n «(nem megerősített lok.)» jelölés marad. Megerősítéséhez rögzítés előtt haladjon át a mezőn Szóközzel, Tabbal vagy Enterrel; utólag használja a **Locatore confermato** (Lokátor megerősítve) pontot (Ctrl+jobb gomb a QSO-n), vagy vegye ki a jelölést a **Modifica QSO** (QSO módosítása) ablakban. A jelölés az Ön naplójában marad: a beküldendő fájlokba nem kerül bele.

### IOTA: csoport és szorzó a másik üzemmódban

Az IOTA-mezős versenyekben (RSGB IOTA):

- ha a mezőben van hivatkozás, a mezők alatti első sorban megjelenik a **hivatkozás · csoportnév** (pl. «EU-017 · Eolie (Aeolian) Islands»); ehhez az IOTA-listának a `dati` mappában kell lennie (2. fejezet);
- a hívójel beírása után az üres IOTA-mező magától kitöltődik a várt hivatkozással: először a verseny naplójából, aztán a call historyból, aztán az utolsó olyan cluster-spotból, amelynek megjegyzésében szerepel a hivatkozás, végül a DXCC-országból, ha az egyetlen IOTA-csoportnak felel meg (pl. G = EU-005). Ha kijavítja, az Öné marad;
- sárgával a figyelmeztetések: nem létező hivatkozás, más DXCC-országé, eltér a várttól;
- azokban a versenyekben, ahol ugyanaz a szorzó sávonként **és üzemmódonként** számít (IOTA: CW és SSB), ha a hivatkozást az egyik üzemmódban megdolgozta, a másikban nem, megjelenik például: «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 megdolgozva CW-n 20 m-en, SSB-n hiányzik): ilyenkor érdemes QSY-t kérni fóniára, vagy észben tartani, amikor az állomás SSB-re vált.

### Parancsok a hívójelmezőben

Írja be, és nyomja meg az Entert:

| Beírás | Hatás |
|---|---|
| frekvencia kHz-ben (pl. `14025.3`) | QSY erre a frekvenciára |
| 1000 alatti frekvencia (pl. `025.3`) | QSY ugyanazon a sávon belül: az aktuális MHz megmarad |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | üzemmódváltás |

### Duplák, szorzók és pontszám

A pontszám minden QSO, módosítás vagy törlés után magától újraszámolódik. A duplák «(dupe)» jelöléssel a naplóban maradnak, és nulla pontot érnek.

**/MM állomások a CQ WW-ben (CW, SSB és RTTY).** A tengeri mobil állomásoknak nincs országuk: csak zónaszorzónak számítanak, soha nem országnak, figyelmeztetés nélkül. A zóna az, amit vesz (a hazai hívójel zónáját nem ajánlja fel, és nem veti össze a cty.dat-tal); a pontok annak a zónának a kontinense szerint számolódnak (az I2XYZ/MM a 15-ös zónában egy olasznak 1 pontot ér, nem nullát, mint ugyanaz az ország). A két kontinens határán lévő zónák (20, 28, 40) és a zóna nélküli /MM más kontinensnek számítanak. A WPX-ben a /MM nem változtatja meg a prefixet. Az adott sorszám a legnagyobb már elküldött + 1, így törlés után sem ismétlődik. Hogy egyetlen sorozat vagy minden sávon 001-től indul, azt a verseny szabályzata dönti el (IARU R1 VHF/UHF/µW és szinte minden km-alapú URH-verseny: sávonként; Field Day di Ferragosto: egyetlen). Néhány versenyben a **kategóriától** függ: a CQ WPX multi-two és multi-multi, az ARI DX és a Russian DX multi-multi, az OK-OM DX multi-two és a Trans-Tasman multi-multi kategóriájában minden sávon 001-től indul, a többi kategóriában egyetlen sorozat. A választás az **Impostazioni › Dati e categoria di questo contest** (Beállítások › A verseny adatai és kategóriája) «Progressivo» (Sorszám) sorában olvasható.

### A napló javítása

| Művelet | Hogyan |
|---|---|
| QSO módosítása | dupla kattintás a soron, vagy **Modifica › Modifica QSO selezionato (o l'ultimo)** (Szerkesztés › Kijelölt QSO módosítása (vagy az utolsóé)) |
| QSO törlése | Delete a soron, vagy **Modifica › Cancella QSO selezionato** (Szerkesztés › Kijelölt QSO törlése); a program megerősítést kér |
| Az utolsó módosítás visszavonása | **Ctrl+Shift+Z**, vagy **Modifica › Annulla ultima modifica al log** (Szerkesztés › A napló utolsó módosításának visszavonása) |
| A beviteli sor törlése | **Alt+W** |
| A helyes ország megadása egy hívójelhez | Ctrl+jobb gomb a naplóban lévő QSO-n, **… è di…** (… országa…) |

**Törlés előtt** egy ablak megmondja, melyik QSO-ról van szó, és mit veszít (szorzókat és pontokat): **Cancella (C)** (Törlés (C)), **Non contare, X-QSO (N)** (Ne számítson, X-QSO (N)), **Annulla (A)** (Mégse (A)). Az Enter és az Esc megszakítja. A kérdés kikapcsolása: **Modifica › Chiedi prima di cancellare** (Szerkesztés › Kérdezzen törlés előtt).

A **Modifica QSO** (QSO módosítása) ablak:

| Mező | Mit csinál |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (UTC-idő) | a QSO időpontja |
| Frequenza (frekvencia) | kHz-ben (14025.0) vagy MHz-ben (14.025); a sáv a frekvenciából újraszámolódik |
| Modo (üzemmód) | a QSO üzemmódja; CW-ről SSB-re váltva az alapértelmezett 599-es riportokból 59 lesz és fordítva, az adott versenyszámban is |
| Nominativo (hívójel) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Vett: RST, Vett: Lokátor, …) | egy mező a verseny versenyszámának minden eleméhez (mint az ADIF külön mezői: RST_RCVD, SRX, GRIDSQUARE…); ha a QSO-nak további értékei vannak, megjelenik a **Ricevuto: altro** (Vett: egyéb) |
| RST inviato (Adott RST) | ha megváltoztatja, és nem nyúl az adott versenyszámhoz, a versenyszám is frissül (RST_SENT az ADIF-ben) |
| Progressivo inviato (adott sorszám) | ha a számot módosítja, de az adott versenyszámhoz nem nyúl, a versenyszám is frissül |
| Scambio inviato (adott versenyszám) | ahogy a Cabrillóban megjelenik (pl. 599 015) |
| Trasmettitore (adó) | csak a két jelet engedő kategóriákban: ki készítette a QSO-t, TX1 vagy TX2 (run vagy mult); ez a Cabrillo utolsó oszlopa |
| Registrato col CAT perso (Rögzítve megszakadt CAT-tal) | csak ezeknél a QSO-knál: a sáv és a frekvencia ellenőrzése után vegye ki a jelölést |
| Locatore non confermato (Meg nem erősített lokátor) | csak ezeknél a QSO-knál: vegye ki a jelölést, ha valóban hallotta; a lokátor módosításakor magától eltűnik |

Egy másolatot szerkeszt: a naplóban lévő QSO csak az OK-ra változik. Ha az időpont, a frekvencia vagy a sorszám érvénytelen, az ablak nyitva marad, és megmondja, mi a hiba; egy lehetetlen adat (82-es zóna, nem létező megye) a **Salva lo stesso** (Mentés így is) gombbal megtartható. A visszavonás a napló megnyitása óta végzett bevitelekre, módosításokra és törlésekre vonatkozik; az együtt mentett QTC-sorozat egyetlen lépésben törlődik, és ugyanígy egy importálás is. Több operátoros üzemben csak azt vonja vissza, amit ezen a PC-n végzett, és ez a többi munkahelyre is eljut. **Non contare (X-QSO)** (Ne számítson): a szerkesztőablak jelölőnégyzete (jobb kattintás a sorra) vagy a Modifica menü pontja a QSO-t 0 ponttal és szorzó nélkül a naplóban hagyja; a sorban «(non conta)» látszik, a Cabrillóban pedig `X-QSO:` sorként szerepel, így az ellenállomás nem lesz «nincs a naplóban». Az állomással újra lehet dolgozni. Az importált Cabrillo `X-QSO:` sorai sem számítanak. Az EDI-fájlokban `ERROR` sorként jelenik meg: 0 pont, de az időpont és az Ön által adott szám megmarad.

**A hívójel országa…** Ha a cty.dat rossz országot rendel egy állomáshoz (expedíció, különleges hívójel), jobb gomb a spoton és **… è di…** (… országa…), vagy Ctrl+jobb gomb a naplóban lévő QSO-n: keresse meg az országot, és ha kell, írja be a CQ- és az ITU-zónát. /P, /M és /QRP jelzéssel is érvényes, minden versenyre; a pontok és a szorzók azonnal újraszámolódnak. A **Togli l'eccezione** (Kivétel törlése) után ismét a cty.dat szerinti lesz.

### Aktív órák és szünetek (Ctrl+O)

Sok szabályzat korlátozza az egyéni operátor aktív óráit: CQ WPX 36 óra a 48-ból, WAE 36 a 48-ból, ARRL 10 m 36 a 48-ból, Sweepstakes 24 a 30-ból (minden állomás), ARRL RTTY Roundup 24 a 30-ból legfeljebb két szünettel, NAQP 10 a 12-ből, IOTA 12 a 24-ből a 12 órás kategóriában, CQ WW és WPX «Classic» 24 a 48-ból, VHF «6 óra» legfeljebb két szakaszban. A CQ WW, az ARRL DX és az IARU HF nem korlátoz. A **Visualizza › Ore di attività e pause** (Nézet › Aktív órák és szünetek) (Ctrl+O) a *Dati e categoria di questo contest* (E verseny adatai és kategóriája) pontban választott kategóriára mutatja:

- a szabályokat: legtöbb óra, legrövidebb szünet, szünetek vagy szakaszok legnagyobb száma, 10 perces szabály és óránkénti sávváltások multinál, a szabályzati forrással (a még nem megerősített korlátok ideiglenesként jelölve);
- nagy számokkal a felhasznált órákat, a hátralévőket (zöld, 30 perc alatt narancs, piros, ha elfogytak), a folyamatban lévő szünetet és azt, hogy mennyi szünetet kell még tartania, hogy kitartson a végéig;
- a verseny idővonalát: tevékenység kékkel, érvényes szünetek zölddel, túl rövid rések (amelyek tevékenységnek számítanak) naranccsal, a bejelentett szünetek a sáv fölött, «most» pirossal;
- a QSO nélküli szakaszok listáját: melyik számít szünetnek és melyik nem;
- a tanácsokat: mikor fogynak el az órák, ha megállás nélkül forgalmaz, hány szünet maradt, a nap mely óráiban volt eddig a legkevesebb QSO (ezek a legjobbak a megállásra).

**Hogyan számolódnak.** Ahogy a naplóellenőrzők teszik, minden perc, amelyben legalább egy QSO (vagy a WAE-ben egy QTC) van, tevékenység; QSO nélküli percek sora csak akkor érvényes szünet, ha eléri a legrövidebb időtartamot, különben tevékenységnek számít. Két QSO között tehát hagyjon egy perccel többet a minimumnál: 60 perces szünethez egy 12:00-s QSO után a következő 13:01-kor vagy később (12:00 → 13:00 csak 59 szabad percet hagy). Az első QSO előtti és az utolsó utáni idő szünet; a Stew Perryben ezek a percek is tevékenységnek számítanak, ha a rés 30 percnél rövidebb. Az ARRL RTTY Roundupban csak a két leghosszabb szünet számít. Ha túllépi a korlátot, a program megmondja, hány órától és hány QSO-t fenyeget, hogy nem számít (sok szabályzat csak az első órákat számolja). Ez csak figyelmeztetés, kivéve a 6 órás URH-kategóriákat (lásd lent): tovább rögzíthet, és a többlet QSO-k a naplóban és a pontszámban maradnak (a Sweepstakesben is, 24 óra a 30-ból): a naplóellenőrző dönt.

**6 órás URH-kategóriák** (Trofeo ARI 59 és 60, Marconi 59, IARU 6H és hasonlók). A számlálás az első QSO-tól indul, és nem választható: az első elég hosszú szünet számít, egyik QSO-tól a másikig mérve. Itt a 6 óra után készült QSO-k a naplóban maradnak, de 0 pontot érnek. A Marconiban a 6 óra folyamatos, a szüneteket is beleértve. Ahol az órák sávonként számítanak (Trofeo ARI, Marconi, IARU 6H), az ablak és a figyelmeztetések is külön számolják az egyes sávokat: az ablak az aktuális sávot vagy az utolsó QSO sávját mutatja, és kiírja, melyik az. A szabályzat-ellenőrzésben a sáv a sor elején áll, pl. «2 m: …».

**Classic pontszám.** Ha a kategóriában szerepel a CLASSIC overlay (CQ WW, CQ WPX), a pontszám alatt megjelenik a «Classic (prime 24 h di attività)» (Classic (az első 24 aktív óra)) sor, csak az első 24 aktív óra pontszámával, a fentiek szerint, legalább 60 perces szünetekkel számolva: a szabályzat szerint, ha a naplóban több van, csak az első 24 számít. Ha túllépte, a sor megmondja, hány órától nem számítanak a QSO-k a Classicba; a normál pontszám az egész naplóé marad. Ugyanez a sor szerepel az összesítésben és a szabályzat-ellenőrzésben.

**FT4 Field Day, 12 órás kategóriák.** A «Idő» mezőben válaszd a 12-HOURS értéket: a program magától a legtöbb pontot hozó 12 UTC-órát számolja, akkor is, ha nem egymás utániak; a pontszám mellett például ez áll: «(12/20 h)».

**Bejelentett szünetek.** Az «Inizio pausa» (Szünet kezdete) és a «Fine pausa» (Szünet vége) jelöli a most tartott szünetet; az «Aggiungi pausa…» (Szünet hozzáadása…) kézzel rögzít egyet (`gg/mm hh:mm - gg/mm hh:mm`, vagy csak `hh:mm - hh:mm`, a pontosvessző után megjegyzéssel). A program megmondja, érvényes-e, túl rövid-e, vagy van-e benne QSO. Mindig a napló QSO nélküli percei számítanak: a szünet bejelentése a követését szolgálja. A verseny kezdete a szabályzatból és az első QSO-ból adódik; a «Cambia inizio…» (Kezdés módosítása…) gombbal maga választhatja meg. A többfordulós vagy több estés versenyekben a kézzel beírt kezdés csak a saját fordulójára érvényes, az aznapira, amelynek az időpontja a legközelebb esik: a többi sáv és a többi este megtartja a maga idejét. **Próba-QSO-k.** Ha a kezdés időpontjában a naplóban kevés (legfeljebb 30), az előző három órában készült QSO van, a program megkérdezi, hogy archiválja-e őket, és induljon-e újra 001-től; a napló teljes másolata a naplók mappájában marad egy `.prova-….yalog` fájlban. Az ablak nem veszi át a fókuszt, így tovább írhat. Ha a szabályzat nem ad meg időpontot, a kérdés csak akkor jelenik meg, miután azt a «Cambia inizio…» gombbal kiválasztotta.

**Folyamatban lévő szünet.** Az óraszámkorlátos versenyekben 10 perc QSO nélküli idő után az óra mellett megjelenik például: «Szünet 0:42, érvényes ekkor: 04:01»; amikor érvényessé válik, «már érvényes» lesz belőle. Ha az érvényesség előtti utolsó 20 percben folytatja, és szüksége van arra a szünetre, a program figyelmeztet, és a parancs nem indul el: ismételje meg a folytatáshoz, az Esc-kel szünetben marad. Ha már éppen hív, nem kérdez semmit.

**A sávon töltött idő.** Ha a kategóriájában 10 perces szabály van, vagy óránként korlátozott a váltások száma, az óra mellett ez olvasható: «20 m: szabad ekkor: 14:13» és «váltások: 9/10»: az egyéni operátorokra is érvényes (például az EUHFC-ben, ahol az üzemmódváltás is számít). Narancssárga: a határon van; piros: egy most készült QSO szabálytalan; ha túl korán vált, figyelmeztetés mondja meg, miért. Egyetlen PC-vel az adás nem tiltódik le; több hálózatba kötött munkahellyel igen, a mikrofon kivételével (12. fejezet, **TX VIETATO** (ADÁS TILTVA)).

A két számláló és a figyelmeztetéseik az aktív órák ablakában kapcsolhatók ki (Ctrl+O).

**CQ Bande Basse Italia, 160 m.** A szabályzat 160 m-en az első QSO-tól legfeljebb 10 percet enged, utána 10 perc szünet; egy másik sávon készült QSO lezárja a szakaszt. Az óra mellett visszaszámlálás látható («160 m: eddig: 18:42» vagy «160 m: szünet eddig: 18:53»), a vége előtt 2 perccel figyelmeztetéssel. A szünet alatt készült QSO rögzíthető, de a program figyelmeztet; akkor is szól, ha a szünet vége előtt vált a 160 m-re. A vett MDXC számot a harmadik mezőbe kell írni: 10 pontot ér (IQ és IY esetén 20-at).

Amikor 30 és 10 perc tevékenység marad, és amikor elfogy, figyelmeztetés jelenik meg az alsó sávban (ugyanabban az ablakban kapcsolható ki).

**Ébren tartott PC.** Verseny közben, megnyitott naplóval, a PC nem alszik el, és a képernyő bekapcsolva marad; a verseny végén, vagy a program bezárásakor, minden visszaáll a korábbira. Alapértelmezés szerint be van kapcsolva, és ebben az ablakban kapcsolható ki. Linuxon `systemd-inhibit`, Macen `caffeinate` kell hozzá, ezek általában megvannak; Linuxon és Macen még nem próbáltuk ki.

**Óra.** Indításkor, majd óránként a program egy NTP-szervertől kéri le az időt (pool.ntp.org, majd time.google.com), és figyelmeztet, ha a PC órája 2 másodpercnél többel téved, megadva, mennyivel: szinkronizálja az időt az operációs rendszerben, lehetőleg a verseny előtt, mert a QSO-k időpontja a PC-ről jön. A PC idejét a program nem változtatja meg. Az ellenőrzés az aktív órák ablakában kapcsolható ki vagy ismételhető meg azonnal; ha nincs hálózat, vagy az UDP 123-as port zárva van, a program egyszer jelzi: hasonlítsa össze az időt kézzel.

### Szabályzat-ellenőrzés és ellenőrizendő QSO-k

A **File › Verifica del regolamento** (Fájl › Szabályzat-ellenőrzés) beküldés előtt ellenőrzi a naplót: kategória, a versenyszámban küldött, a kategória maximumát meghaladó teljesítmény (ARRL DX W/VE-n kívülről: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Küldött teljesítmény 1000 W, LOW kategória (max. 100 W))), nem megengedett vagy szegmensen kívüli QSO-k, aktív órák és szünetek, Classic pontszám, ha megadta, a 10 perces szabály és a sávváltások (adónként számolva, és ahol a kiírás előírja, üzemmódonként is), nem növekvő sorszámok, hová és mikor kell beküldeni a naplót. Alatta a **QSO da rivedere** (ellenőrizendő QSO-k) listája, soronként egy, az okkal:

- a MASTER.SCP-ben nem szereplő hívójel (/P, /MM és hasonlók esetén a hazai hívójel is számít): «unico, non in MASTER.SCP» (egyedi, nincs a MASTER.SCP-ben), ha csak egyszer dolgozta meg, különben hányszor;
- betöltött MASTER.SCP nélkül az összes egyedi hívójel;
- a vártnál eltérő CQ- vagy ITU-zóna: a call historyból, vagy az egyzónás országokban a cty.dat-ból (az USA, Kanada, ázsiai Oroszország, Ausztrália, Brazília és a többi többzónás ország esetén csak a call historyból). A CQ WW /MM állomásait nem veti össze.
- URH-versenyek (a Holdon keresztüliek nem): a sávhoz és üzemmódhoz képest valószínű maximumot meghaladó távolság, «spesso un locatore copiato male» (gyakran rosszul leírt lokátor). Maximumok fóniában és CW-ben: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 és 9 cm 1000, 6 és 3 cm 900, 24 GHz 600, milliméteres hullámok 400–200; FT8/FT4-gyel és meteorszórással (MSK144, JT6M, FSK441) valamivel több (2 m: 2500 és 2400 km). A 6 m-t (Es, F2) nem ellenőrzi.
- ARRL 160 m: a hívójel körzetével nem egyező ARRL/RAC-szekció (pl. STX-et adó W1ABC; KH6 = PAC, KL7 = AK, KP4 = PR vagy VI, VE3 = ONE/ONN/ONS/GH). QSO közben ugyanez a figyelmeztetés jelenik meg a mezők alatt («— accettata come scritta» (beírt formában elfogadva)), és a QSO úgy rögzül, ahogy van: az USA-ban saját körzeten kívül is lehet forgalmazni, a hordozható «W1ABC/5» az 5-ös körzetbe számít.
- a listán kívül elfogadott érték (pl. «sezione QQQ non in elenco» (QQQ szekció nincs a listában), vagy az SP DX RTTY olyan powiatja, amely nincs a hivatalos listában);
- megszakadt CAT-tal rögzített QSO: «ellenőrizze a sávot és a frekvenciát»;
- több operátoros üzemben olyankor készült QSO, amikor a szabály tiltotta az adást: «ellenőrizze a sávváltásokat» (12. fejezet);
- a versenyben nem szereplő üzemmód: 0 pont;
- a kiírás által nem megengedett sáv, vagy azon a sávon nem megengedett üzemmód;
- kiegészítendő QSO-k a hiányzó adattal, és a verseny vége után készült QSO-k;
- meg nem erősített lokátor, és az országgal nem egyező lokátor;
- lehetetlen riport és hiányos hívójel;
- ismeretlen ország, és ugyanaz az állomás /P, /QRP, /M vagy /A jelzéssel és anélkül is megdolgozva;
- a zóna, megye, szekció, sziget vagy lokátor eltér attól, amit ugyanaz az állomás a többi QSO-ban küldött: «Zóna 04, a többi QSO-ban 05»;
- csak egyszer megdolgozott hívójel, amely majdnem azonos egy többször megdolgozottal: «hasonló ehhez: K5ZD, 3 alkalommal megdolgozva».

**ARRL 10 m, vegyes versenyszám.** A W/VE és XE (a KH6 és KL7 is) államot vagy tartományt ad, a DX-ek sorszámot. Ha egy DX rövidítést ad, vagy egy W/VE/XE számot, a QSO úgy rögzül, ahogy beírta, egy nem blokkoló figyelmeztetéssel a mezők alatt («… — accettato come scritto» (beírt formában elfogadva)); a szabályzat-ellenőrzés megmondja, hány ilyen van. A QSO megéri a pontjait; az állam helyett adott szám nem ad szorzót, míg egy DX-nél a szorzó mindenképp a hívójelből jön.

**A WAE QTC-i.** Az ellenőrzés és a Cabrillo ellenőrzései azt is jelzik, ha egy Ön által küldött QTC eltér attól, ahogy a QSO most a naplóban szerepel («elküldve: «0648 DL1ABC 12», a naplóban most «0648 DL1ABD 12»»), vagy ha az a QSO már nincs meg. A fájlban a QTC úgy marad, ahogy valóban elküldte.

**Dupla kattintás** egy soron megnyitja a **Modifica QSO** (QSO szerkesztése) ablakot; OK után a lista frissül. A helyes hívójelek úgy maradnak, ahogy vannak: a lista az újraellenőrzésre szolgál, semmit sem töröl.

A WAE-ben ezután a **QTC da rivedere** (ellenőrizendő QTC-k) listája következik, sorozatonként egy sor: a verseny időszakán kívüli időpont; egy vett sor hívójele, amely nincs a MASTER.SCP-ben (ha be van töltve); hiányos sorozat (kevesebb sor, mint az «n/m»-ben megadott) vagy idő, hívójel vagy szám nélküli sor; a saját sorozatok kihagyott, ismétlődő vagy visszafelé haladó számozása, és ugyanattól az állomástól kétszer vett sorozat; több mint 10 QTC ugyanazzal az állomással; magának az állomásnak jelentett QSO; nem megengedett irányú QTC (EU-EU, vagy CW/SSB-ben DX-DX).

## 6. F1–F12 makrók

Az F1–F12 billentyűk (vagy a beviteli sortól jobbra lévő gombok) az aktuális üzemmód makróját küldik: CW, RTTY (PSK és más digitális üzemmódok is), illetve SSB, FM és AM esetén a hangüzenetet. A gombon a makró felirata látható.

**Jobb kattintás egy gombon**: kis ablak nyílik annak a billentyűnek az üzenetével, az éppen használt üzemmódban és sorozatban; a **Tutte le macro…** (Minden makró…) a teljes ablakot nyitja meg.

**Eltérő üzenetek S&P-ben.** Minden billentyűnek lehet saját üzenete S&P-re, CW-ben, RTTY-ben és fóniában. Nem kötelező: ha üres, S&P-ben a RUN üzenete érvényes, és alapértelmezés szerint mind üres. A beírásához váltson S&P-re, és kattintson a gombra jobb gombbal: a **Messaggio di RUN…** (RUN üzenete…) a RUN üzenetét nyitja meg, a **Togli la versione S&P** (S&P-változat törlése) visszatér a közös üzenethez. Azok a gombok, amelyeknek S&P-üzenetük van, *dőlt betűsek*. Ha az F1 S&P-üzenetében nincs «CQ» (például `QRL?`), nem tesz RUN-ba. A QTC-üzeneteknek csak egy sorozata van.

### Alapértelmezett makrók

| Billentyű | CW | RTTY | SSB (felirat) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (versenyszám) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (saját hívójel) |
| F5 | `!` | `!` | Suo call (az ő hívójele) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

A **LOC?** billentyű nélküli üzenet: az ESM küldi, amikor csak a lokátor hiányzik. CW-ben és RTTY-ben a **Controlla i messaggi** (Üzenetek ellenőrzése; lásd lent) ablakban vagy az üzenetek ablakában, az **ESM: manca il locatore** (ESM: hiányzik a lokátor) sorban írható be; fóniában WAV-fájl, amelyet ott lehet kiválasztani.

### Üzenetek ellenőrzése

Valahányszor új versenyt kezd, az alapadatok után megnyílik a **Controlla i messaggi** (Üzenetek ellenőrzése) ablak. A verseny minden üzemmódjának van egy füle: balra az, ahogyan az üzenet be van írva, jobbra az, ahogyan a levegőbe megy, egy példahívójellel. Itt semmit sem ad le.

- A hibákat ⚠ jelöli: üres vagy az Ön hívójele nélküli CQ, üres vagy hiányzó versenyszám, fel nem ismert kapcsos zárójeles parancs, már nem létező WAV-fájl.
- CW-ben és RTTY-ben a szöveget ott javíthatja; fóniában a **▶** lejátssza a fájlt, PTT nélkül.
- A lokátoros versenyekben az utolsó sor, az **ESM**, a «LOC?» üzenet.
- A **Vanno bene, comincia** (Rendben vannak, indulás; az Enter is) ment; a **Tutte le macro…** (Minden makró…) a teljes ablakot nyitja meg; a **Chiudi senza cambiare** (Bezárás módosítás nélkül) mindent változatlanul hagy.

### Változók

| Változó | Mivé alakul |
|---|---|
| `*` vagy `{MYCALL}` | az Ön hívójele |
| `!` vagy `{CALL}` | a mezőben lévő hívójel |
| `#` vagy `{NR}` | az elküldendő sorszám (3 számjegy) |
| `{EXCH}` | a verseny szerint elküldendő versenyszám; a riport az **RST tx** mezőé |
| `{LOC}` | az Ön lokátora |
| `{WIPE}` | nem ad: törli a beviteli sort |
| `{SPOT}` | nem ad: a mezőben lévő hívójel spotját elküldi a clusternek az aktuális frekvencián |
| `{LOG}` | az üzenet után rögzíti a QSO-t, CW-ben, RTTY-ben és fóniában. Hiányos versenyszámnál nem ad és figyelmeztet; üres hívójelmezőnél csak az üzenetet küldi |
| `<` és `>` (csak CW) | sebesség +2 vagy −2 WPM ettől a ponttól; az üzenet végén visszaáll a PgUp / PgDn billentyűvel választott sebesség, akkor is, ha közben módosította |
| `{CR}` (csak RTTY) | sortörés ezen a ponton |

CW-ben az 599 mindig 5NN lesz; a sorszámban a nullák és kilencesek rövidítése a **Numeri tagliati in CW** (Rövidített számok CW-ben, 15. fejezet) szerint történik. A zónák és a többi mező mindig számjegyekkel maradnak: a CQ WW-ben «5NN 15» megy ki, akkor is, ha a QSO sorszáma ugyanaz a szám, mint a zóna. Az ARRL DX-ben W/VE-n kívülről a teljesítmény pontosan úgy megy ki, ahogy az állomásadatok *Potenza (W)* (Teljesítmény (W)) mezőjébe írta («5NN 100», «5NN 1000»): nincs automatikus 1K vagy KW, és nincsenek rövidített számok; ha a «KW»-t vagy az «1TT»-t szereti, írja bele a makrókba.

Az alapértelmezett makrókban nincs `{LOG}`: ha használni akarja, írja a köszönő üzenet végére, például F3 = `TU * {LOG}`. Bekapcsolt ESM-mel a QSO ekkor is csak egyszer rögzül.

### Automatikus sortörés RTTY-ben

A makróablak RTTY szakaszában van az **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Automatikus sortörés — sortörés minden RTTY-makró előtt és után, ajánlott), alapértelmezés szerint bekapcsolva. Minden makró új sorban kezdődik és sortöréssel végződik, mint az MMTTY-ben és a versenyprogramokban: a vevő minden adást külön sorban lát. Kikapcsolva csak a szöveg megy ki, egy szóközzel a végén.

### N1MM-makrók importálása

A **File › Importa › Macro N1MM (.mc)…** (Fájl › Importálás › N1MM-makrók (.mc)…) beolvas egy vagy több `.mc` fájlt. A két szakasz, a RUN és az S&P F1–F12 billentyűit használja; a RUN-éval azonos S&P-billentyűket nem másolja át. A csoportot így állapítja meg: WAV-ot vagy a nevében «SSB»-t tartalmazó fájl → hangüzenetek; «Digi» vagy «RTTY» a névben, vagy `{TX}` a szövegben → RTTY; egyébként CW. Az N1MM változói átalakulnak (`{SENTRST}` → 599, `#` → `{NR}`); amelyeket a YA-CONTEST nem ismer, azok törlődnek.

## 7. CW

### Adás

A billentyűzőt az **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Beállítások › Rádió, billentyűző és hang › CW-billentyűzés) helyen kell kiválasztani:

| Választás | Hogyan ad |
|---|---|
| none | nincs billentyűző |
| winkeyer | WinKeyer a kiválasztott porton; a sebességet, a súlyozást és (az aktuális sáv) PTT-időzítését a YA-CONTEST adja |
| dtr / rts | soros port DTR vagy RTS vonala (akár a CAT-tal azonos porté is, a belső híddal) |
| audio | CW-hang a rádió hangbemenetére, amely USB/AM/FM módban marad; az egymás után megnyomott üzenetek sorba állnak |
| cat | a CW-t a rádió állítja elő CAT-on keresztül, ha a Hamlib lehetővé teszi |

DTR/RTS esetén, ha a PTT ugyanazt a vonalat használja, mint a billentyűző, külön PTT-t nem használ.

**Sebesség.** PgUp / PgDn: ±2 WPM, azonnal a billentyűzőn is (10 és 60 WPM között). A sebesség mentésre kerül. A makrókban a `<` és `>` egy szakaszra módosítja; ha ezalatt nyomja meg a PgUp vagy a PgDn billentyűt, a különbség megmarad.

**CW CAT-on át.** A YA-CONTEST sebessége a rádió billentyűzőjére is átmegy, ha az elfogadja a parancsot; különben a rádión beállított marad. A **Yaesu** rádiók (pl. FTDX10, FT-891) csak egész szavakat adnak: amit a CW-billentyűzeten ír, szóközre vagy rövid szünet után megy ki, és minden szó megvárja az előző végét. Az Icom, a Kenwood és az Elecraft betűnként is elfogadja. A **CW-billentyűzet CAT-on át** (Beállítások › Rádió, billentyűző és hang) választéka: automatikus, betűnként, egész szavanként. Ha valami nem működik, kapcsolja be a **Részletes napló** opciót: a diagnosztika mappájában lévő `dettaglio.log` fájl megmutatja, mi ment ki, mikor és milyen hibával.

**Súlyozás.** **Peso del CW** (CW-súlyozás): 50 = normál (vonás = 3 pont), magasabb = nehezebb jelek, 25-től 75-ig. DTR/RTS, WinKeyer és audio esetén érvényes.

Az **Esc** azonnal leállítja az adást, bárhol is legyen a fókusz.

A kiadott szöveg pirossal jelenik meg a **Testo ricevuto** (Vett szöveg) panelen, új sorban, **karakterenként, ahogy kimegy** (WinKeyerrel és DTR/RTS billentyűzővel; CAT-os CW-nél az egész rögtön az induláskor), ha a panel látható (CW bekapcsolt dekóderrel). Ha **Esc**-kel megszakítja, látja, meddig jutott az adás.

### CW-billentyűzet (Ctrl+K vagy Alt+K)

Csak CW-ben. A **Ctrl+K** vagy **Alt+K** megnyitja a **Tastiera CW** (CW-billentyűzet) kis ablakot:

- megnyitáskor bekapcsol a PTT (a többoperátoros üzem és az erősítő ellenőrzése után);
- minden beírt karakter azonnal kimegy (a Yaesu rádiók CAT-os CW-jénél minden szó); a törlés nem hívja vissza a már kiadottat;
- az **Enter**, vagy ismét a **Ctrl+K** / **Alt+K**, a sorban álló utolsó karakter után bezárja az ablakot és kikapcsolja a PTT-t;
- az **Esc** azonnal leállítja az adást és bezárja az ablakot, akkor is, ha még az utolsó szóra vár;
- az elküldött szöveg kimenet közben pirossal jelenik meg a Testo ricevuto panelen.

RTTY-ben a **Ctrl+K** / **Alt+K** ehelyett a szabad szöveg mezőjébe viszi a kurzort (lásd az RTTY fejezetet).

Beállított CW-billentyűző kell; más üzemmódban a program ezt írja: «Tastiera CW: passa prima in CW» (CW-billentyűzet: előbb váltson CW-re).

### Vétel: dekóder és vízesés

Bekapcsolt **Decodificatore CW** (CW-dekóder; alapértelmezés szerint be) esetén CW üzemmódban a **Testo ricevuto** (Vett szöveg) panel a rádió hangbemenetéről dekódolt szöveget mutatja, fölötte a **vízszintes vízeséssel**. A dekóder az IZ0JNY-féle CWKey-ből származik.

- A dekóder a rádióból kiolvasott CW-szűrőn belül (ha a rádió nem közli, a **Filtro CW della radio**, azaz A rádió CW-szűrője mezőbe írt szélességen belül, alapértelmezés 500 Hz), a **Pitch CW** (CW-hangmagasság; alapértelmezés 600 Hz) körül ragadja meg a jelet, és követi.
- A **DeepCW** (e04 neurális hálózata, IZ0JNY átültetése) sokkal jobban veszi a gyenge és QSB-s jeleket, körülbelül 2 másodperces szövegkéséssel; a sebesség és a jelbefogás a klasszikus dekóderé marad. A Windows 7-es csomagban nincs benne.
- A panel állapotsora mutatja a sebességet («~» jellel, amíg nincs befogva), a dekódolt frekvenciát, a hangmagasságot, az SNR-t, és hogy a DeepCW aktív-e.

**A CW-vízesés.** Az idő balról jobbra halad (a jelen jobbra), a frekvencia függőleges. A dekódolt jel sávja kiemelt, alatta jelennek meg a dekódolt betűk, a jelekhez igazítva.

| Egér | Hatás |
|---|---|
| kattintás egy nyomra | csatlakoztatott rádiónál a rádió a jelre hangol, így a jel a pitch-re esik (zéró lebegés); rádió nélkül a dekóder erre a frekvenciára áll |
| jobb kattintás egy nyomra | split: az adási frekvencia a kattintott jelre kerül, a vétel marad, ahol van; jobb kattintás a pitch vonalára = split ki |
| görgő | látható másodpercek (3 és 20 között): kevesebb másodperc = gyorsabb görgetés és szélesebb jelek |
| Ctrl + görgő | intenzitás |
| Shift + görgő | az erős jelek fehérje: 0-nál a skála a zöldnél véget ér |

A panel címsorában lévő legördülő menü választja ki a látható másodperceket: 3, 5, 8, 10, 15, 20 s (alapértelmezés 10); a választás megmarad.

A dekódolt szöveg nem mutat időpontokat; UTC-időpontokkal a `log/decodifica_AAAAMMGG.txt` fájlba kerül.

**Hívójelek a dekóderből.** A program olvassa a dekódolt szöveget, és akkor is kinyeri belőle a hívójelet, ha «összegabalyodva» érkezik, ahogy valódi jeleknél történik: a «CQCQW3RJ W3R J W3RJ» szövegben leválasztja az elé tapadt CQ-t, összeilleszti a széttört darabokat («W3R J» → W3RJ), és a többször ismétlődő alakot tartja meg. Egy hívójel akkor érvényes, ha kétszer érkezett, vagy CQ, TEST, DE vagy QRZ után; a MASTER.SCP, a call history és a napló megerősíti (amelyet az adatbázisok nem ismernek, annak ismétlődnie is kell, és CQ után is kell állnia). Ha felismeri, a hívójel **zöld** lesz a vett szövegben (a «CQCQW3RJ»-re kattintva W3RJ kerül a mezőbe), a mező alatt és a check partial tetején megjelenik a **«Dal decodificatore: W3RJ (CQ)»** (A dekóderből) felirat (kattintás = a mezőbe), és a band mapben **SKM** spot keletkezik a frekvenciáján. **S&P**-ben, ha a hívójelmező üres, a hívójel magától odakerül (**Nominativo dal decodificatore** (Hívójel a dekóderből) mező, alapból bekapcsolva; duplánál soha); **RUN**-ban a mező érintetlen marad: elég egy kattintás. 150 Hz-nél nagyobb QSY után elölről kezdi.

**Hang-skimmer (a vevő áteresztősávja).** Az alapból bekapcsolt mezővel a rádió ugyanazon hangja egy skimmerhez is eljut, amely **egyszerre dekódolja a szűrőn belüli összes CW-t** (200-tól 3200 Hz-es hangig, legfeljebb 8 jelet, a legerősebbeket először, akár csak 70 Hz-es távolságban), nem csak a pitch-en lévőt. A **CQ-t vagy TEST-et** hívó (pl. «CQ IZ0JNY», «TEST IZ0JNY») vagy ismétlődő hívójelek **SKM** spotként kerülnek a band mapbe (világoskék rombusz, «SKM nn wpm»), a valódi frekvencián: dial + (hang − pitch), CW-R-ben fordítva. HF-en nem kerül oda, aki egy másik állomásnak válaszol; ez itt módosítható: **Filtri › Skimmer: anche chi è in QSO** (Szűrők › Skimmer: a QSO-ban lévők is; 11. fejezet). Hogy többet lásson, érdemes széles szűrőt használni (2,4–3 kHz): a CW saját szűrője alapértelmezés szerint 600 Hz, a Ctrl+Shift+F billentyűkkel vagy a beállításokban szélesíthető (10. fejezet); adás közben a skimmer nem figyel, és minden QSY-nál újraindul. A panel állapotsora mutatja, hány csatorna van nyitva és hány spotot adott. Jól bírja a tiszta jeleket kb. 5 dB-től a zaj fölött 500 Hz-ben (kb. 10 dB a saját 31 Hz-es csatornájában), 38 WPM-en is; QRM, erős QSB vagy szabálytalan kézi billentyűzés mellett karaktereket veszíthet vagy téveszthet, ezért csak az számít, ami ismétlődik vagy CQ/TEST után jön.

**MASTER.SCP és call history által vezetett dekódolás.** A bekapcsolt mezővel (alapértelmezés; Impostazioni › Radio, keyer e audio (Beállítások › Rádió, billentyűző és hang), CW-re és RTTY-re érvényes) a dekóder és a skimmerek hívójeleit összeveti azokkal, amelyeket hallani várható: MASTER.SCP/Master.dta, call history, a naplóban már szereplő és a band mapen lévő hívójelek (ez utóbbi kettő többet nyom). Az összevetés figyelembe veszi az üzemmód jellegzetes hibáit: CW-ben a felcserélt, elveszett vagy fölösleges pontokat és vonásokat (E↔T, S↔H, H↔5), egy elé vagy mögé került hamis E-t vagy T-t, egy kettétört vagy két összeolvadt karaktert (W → AT), egy fel nem ismert «*» karaktert; RTTY-ben az elveszett betű/szám váltást (DLQABC → DL1ABC) és a kód hibás bitjeit; mindkettőben az elveszett szóköz miatt összetapadt szavakat («DL1ABCTEST»). Ugyanannak a hívójelnek különböző hibájú példányai összeadódnak. A szabályok: a beolvasott hívójel, amely már szerepel egy listában, **nem változik**, hacsak nincs sokkal erősebb bizonyíték; amelyiknek helyes a formája, de egyik listában sincs (**új állomás**), úgy marad, ahogy van, **«?»**-lel, és csak akkor javítódik, ha a jelölt már a naplóban vagy a band mapen van; a nem hívójel szöveg («TDL1ABC», «W*WP») csak akkor javítódik, ha a jelölt egyértelműen a legvalószínűbb. A **vett szöveget soha nem írja át**: a panelen a dekódolt marad; a «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» (A dekóderből: DL1ABC (CQ · olvasva TDL1ABC)) javaslat mellette mutatja a beolvasott szöveget; a **bizonytalan** hívójel **«?»**-lel és halványabban jelenik meg, és S&P-ben csak akkor kerül magától a mezőbe, ha többször ugyanúgy, javítás nélkül érkezett (új állomás), bizonytalan javítás esetén soha; a band mapen a bizonytalan SKM spot dőlt betűs, «?»-lel és «forse …» (talán …) megjegyzéssel (a legvalószínűbb alternatíva), a javított spot megjegyzésében «letto …» (olvasva …) áll. RTTY-ben a CQ/TEST/DE/QRZ után hívott vagy ismételt hívójeleket (a Repeat Match { } szavaiban is) kiemeli és felajánlja, mint CW-ben, de a mezőt nem tölti ki magától. Az adatbázisokat tiltó versenyekben (pl. WRTC) csak a napló hívójeleit használja. Mérések a próbapadon (`YaBench calls`, szintetikus hang a MASTER.SCP valódi hívójeleivel, ötből egy új állomásként kivéve a listából): helyes hívójelek CW-ben 52-ről 55 %-ra (58 % band mappel), RTTY-ben DeepRTTY-vel 66-ról 68 %-ra (73 % band mappel; −12 dB-nél 24-ről 34 %-ra, 48 % band mappel), egyetlen helyes hívójel sem változott hibássá, és egyetlen új állomás sem romlott el; részletek a tools/bench/README.md-ben.

## 8. RTTY

### Adás

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Beállítások › Rádió, billentyűző és hang › RTTY-adás):

| Választás | Hogyan ad |
|---|---|
| afsk | hangfrekvenciás hangok (mark és space) a rádió felé, hangkártyáról, LAN-hangon vagy TCI-n keresztül |
| fsk-dtr | FSK egy soros port DTR vonalán |
| fsk-rts | FSK az RTS vonalon |
| fsk-uart | FSK egy soros portról 45,45 baudon |

A **Tono mark** (Mark-hang; alapértelmezés 2125 Hz; régi rádióknál 1275 is használható) és a **Shift** (alapértelmezés 170 Hz) az AFSK-adásra és a vételre is érvényes. Az RTTY-oszlopban is módosíthatók (lentebb, «Vétel»). A Hamlib nem adja meg a rádió mark-hangját: FSK-ban írja be ide ugyanazt az értéket, amely a rádió menüjében szerepel.

**FSK DTR/RTS-en és közös port.** Az FSK-port a **Porta FSK** (FSK-port) mezőben választott port; ha üres, a vonalas PTT portja, ennek hiányában a DTR/RTS-es CW portja (pl. egy COM2-n lévő interfész), ennek hiányában a CAT portja. Így az FSK, a CW és a PTT ugyanazon a porton lehet. Ha FSK van kiválasztva, de a vonal vagy a port nem elérhető, a program **nem ad**, és ezt jelzi: RTTY módban lévő rádiónál az AFSK-hang csak markot adna.

**Ritardo PTT → RTTY** (PTT → RTTY késleltetés; alapértelmezés 150 ms): az első karakter előtt. AFSK-ban a mark-hang megy ki, FSK-ban a PTT bekapcsolva marad a markon; a vevő befogja a jelet, és nem veszíti el az első betűket. Olyan sávon, ahol előerősítő van az árbocon, a késleltetés nem megy a kiválasztott legkisebb érték alá (10. fejezet). FSK-ban a rádió a PTT zárásakor azonnal sugároz: ott szekvencer kell.

A kiadott szöveg pirossal jelenik meg a **Testo ricevuto** (Vett szöveg) panelen, új sorban, **ahogy kimegy**: FSK-ban karakterenként, ahogy a billentyűző küldi, AFSK-ban az adás időzítését követve (PTT-késleltetések, mark-hang, 45,45 baudon karakterenként kb. 165 ms). Ha egy AFSK-üzenetet akkor indít, amikor egy másik éppen megy, megvárja a sorát. Az **Esc** mindent leállít, a várakozó üzeneteket is, és a visszhang ott áll meg, ahol az adás megállt. A `decodifica_AAAAMMGG.txt` fájlban `[TX]` jelöli.

### Szabad RTTY-szöveg

A vett szöveg alatt, csak RTTY-ben, van egy 2–3 soros mező szabad szöveg írásához, mint az MMTTY adóablaka (kis képernyőn csak egy):

| Billentyű | Mit csinál |
|---|---|
| Enter vagy a mezőben lévő piros **TX** gomb | kiadja a beírt szöveget (előtte és utána sortöréssel, ha az RTTY-makrók megfelelő jelölőnégyzete be van kapcsolva) és kiüríti a mezőt |
| Shift+Enter | sortörés a mezőn belül, adás nélkül |
| Esc | kiüríti a mezőt |
| Ctrl+K, Alt+K | RTTY-ben a mezőbe viszik a kurzort |

**Adás írás közben** (választható, a makrók ablaka, RTTY szakasz): a PTT az első karakternél bekapcsol, és a betűk azonnal kimennek, az Enter megvárása nélkül. Az **Enter** (vagy a **TX**) az utolsó után zár, az **Esc** mindent leállít; 20 másodperc írás nélküli szünet után az adás magától befejeződik. A törlés nem hívja vissza a már kiadottat. FSK-ban, amikor nem ír, üresjárati karakterek mennek ki, amelyek szinkronban tartják a vevő állomást; AFSK-ban a szöveg csoportokban megy ki, és a szünetekben nincs hang.

### Vétel

RTTY-ben a **Testo ricevuto** (Vett szöveg) panel bal oldalán az OK2ZAW-féle IonoTTY motor szövege látható, jobb oldalán pedig egy **oszlop** a spektrummal és a **függőleges vízeséssel**, a **hangolókereszttel**, az RTTY-beállításokkal és a **rádió hangolásának** kezelőszerveivel (a kereszt alatt, vagy alacsony panelnél mellette). Az állapotsor a címsorban van.

| Vezérlő | Mit csinál |
|---|---|
| állapotsor | shift, a hangpár közepe (az AFC eltolásával), SNR, befogva / keresés, fordított, némított hang |
| decoder: C (DeepRTTY) / A / B | melyik dekóder látszik; a választás indításról indításra megmarad (alapértelmezés C) |
| AFC | a dekóder ±60 Hz-en belül követi a hangpár közepét (kikapcsolva: ±20 Hz). Alapértelmezés szerint be |
| ATC | kiegyenlíti a két hangot: a szelektív fading (az egyik hang eltűnése) nem okoz karaktervesztést. Alapértelmezés szerint be |
| { } | Repeat Match be vagy ki. Alapértelmezés szerint be |
| mark / shift | hangok Hz-ben: beírhatók és Enterrel jóváhagyhatók, vagy a fel/le nyilakkal és az egérgörgővel állíthatók (±5 Hz). A dekóder, a vízesés, a kereszt és a rádió szűrője követi őket |
| szűrő (pl. 250 Hz) | a rádióból kiolvasott szélesség; kattintás = keskeny / széles |
| Altre… (Továbbiak…) | megnyitja az Impostazioni › Radio, keyer e audio (Beállítások › Rádió, billentyűző és hang) ablakot |

Az AFC, az ATC, a { }, a mark és a shift azonnal érvényes, és mentésre kerül.

**Hangolókereszt.** Olyan, mint az MMTTY XY scope-ja: a mark vízszintes ellipszist rajzol (M), a space függőlegeset (S). Helyes hangolásnál a két ellipszis egyenesen áll és keresztet alkot; ha megdőlnek és megrövidülnek, a jel el van hangolva; ha az egyik eltűnik, más a shift, vagy hiányzik az a hang. A kereszt a beállított hangokat használja, nem az AFC által követetteket, így látszik, mennyi hiányzik még a pontos hangoláshoz.

**A rádió hangolása.** Azoknak, akik távolról használják a rádiót, és nincs előttük a hangológomb: a **−** és a **+** 1 kHz-cel, 100 Hz-cel vagy 10 Hz-cel hangolja el a rádiót (nyomva tartva folyamatosan), az egérgörgő a panel fölött 10 Hz-cel (Shifttel 100 Hz-cel); a RIT sora csak a vételt tolja el 10 Hz-enként, a «RIT»-re kattintva pedig nullázódik. A **Centra** (középre) addig hangolja a rádiót, amíg a befogott RTTY-jel a beállított hangokra nem kerül. A görgő minden üzemmódban a fenti frekvencián is működik: az egér alatti számjegy változik. Adás közben a rádió nem hangolódik el. Ha a panel túl kicsi, a gombok nem jelennek meg, és marad a görgő a frekvencián.

### A három dekóder

| Dekóder | Mi ez |
|---|---|
| A | IonoTTY-dekóder **raised cosine** hangszűrővel (−6 dB = baudsebesség), mint a 2Tone |
| B | IonoTTY-dekóder mozgó összeggel, ATC-vel és bayesi időzítéssel; jobban bírja a fluttert és a fadinget |
| C | **DeepRTTY**, e04 neurális hálózata: messze a legjobb 45,45 Bd-on és 170 Hz-en |

A C dekóder csak 45,45 Bd-on, 170 Hz-es shifttel működik. Ha nem fut (más shift), vagy az egyik hang némítva van, a C választása esetén az A látszik. Ha van MASTER.SCP, a C dekóder a hívójelek javítására használja. AVX2 nélküli, 1–2 processzoros gépeken a C dekóder könnyített módban dolgozik (a szöveg kb. 4 s késéssel jön).

Tesztpadi mérések (2026. december, karakterhibák): fehér zajban a C −6 dB-ig nem hibázik, −9 dB-nél 2 %-ot hibázik, míg az A és a B erős jelnél is 4–14 %-ot veszít. Az egyetlen eset, amikor az A legyőzi a C-t, egy 60 Hz-re lévő CW-jel a jel mellett. A raised cosine az A átlagos hibáját 16,1-ről 15,4 %-ra csökkenti; a B-nél ront rajta, ezért csak az A-ban van.

### Az RTTY-vízesés

A frekvencia vízszintes. Fent a spektrum (10 dB osztásonként), alatta a vízesés, a legújabb sor felül. A narancssárga vonalak a mark (folytonos) és a space (szaggatott), ±0,8 baudos sávval; a zöld háromszögek mutatják, hol követi ténylegesen az AFC a jelet (ha be van fogva, és az SNR legalább 6 dB). Az egér alatt két szaggatott vonal mutatja, hova kerül a mark és a space kattintásra, valamint a frekvenciát Hz-ben. Jobbra lent: AFC, SNR, REV, ha a jel fordított, szélesség.

**Szélesség.** Hangkártyával vagy LAN-hanggal az ablak **600 Hz a hangpár körül** (görgő: 600, 500, 350 Hz): a rádió már szűrt, az RTTY-szűrők keskenyek. Az SDR ma RTTY-ben csak a skimmerhez használható (10. fejezet), ehhez a vízeséshez nem.

| Egér | Hatás |
|---|---|
| kattintás a két nyom közé | hangolás: a mark és a space a kattintott pont köré kerül |
| kattintás egy hangra (mark vagy space) | **némítja** (2Tone-szerű mute), hasznos, ha QRM van az egyik hangon: a másikon dekódol |
| újabb kattintás a némított hangra vagy a hangpár közepére | a hang visszatér: ismét mindkettőn |
| jobb kattintás | HAM-hangok: vissza a beállításokban szereplő markra és shiftre |
| görgő | szélesség (felfelé = keskenyebb) |
| Ctrl + görgő | fényerő |
| Shift + görgő | kontraszt |

A szélesség, a fényerő és a kontraszt mentésre kerül. A némított hang szürkén fátyolozott, a feliratán «✕» jellel; a némítás az A és B dekóderre érvényes.

### Repeat Match

A 2Tone (G3YYD) ötlete. Versenyben a hívójelek és a versenyszámok ismétlődnek («IC8TEM IC8TEM», «599 123 123»). Ha egy szó visszatér, a másolatok egyesülnek: az A-nál és a B-nél **bitenként** (a bitek LLR-je), a C-nél **karakterenként** (a hálózat megbízhatósága). Az egyesített szó **{ } között**, világoskékkel jelenik meg a mutatott szó végén, ha eltér az éppen előtte vettektől. Legalább 3 karakteres szavak számítanak, az utolsó 12 között keresve.

### Kattintható szöveg, számjegyek és betűk

| Egér a szövegen | Hatás |
|---|---|
| kattintás egy szóra | a hívójelmezőbe |
| Ctrl + kattintás egy hívójelre | várakozik: a folyamatban lévő QSO után (lásd lent) |
| Shift + kattintás | a sor teljes versenyszáma (lásd alább); ha a sorban nincs versenyszám, a szó egy versenyszám-mezőbe |
| kattintás egy számra, 6 karakteres lokátorra vagy csak Q…P betűkből álló szóra; ha a hívójel már be van írva, számjegy nélküli rövidítésre is (KR, MA) | a sor teljes versenyszáma, mint Shift + kattintásnál |
| húzás | kijelöl; a kattintás a kijelölést használja |
| jobb gomb egy szón | betűk ↔ számjegyek (pl. «TOO» → «599», «QPQ» → «101»); újra: vissza a vett alakra |

A jobb gombbal átalakított szavak narancssárgával jelennek meg.

**A szöveg törlése.** CW-ben a Vett szövegen a **jobb gomb**, RTTY-ben pedig a szavaktól távol a jobb gomb megnyitja a **Szöveg törlése** menüt.

**Várakozó hívójelek.** Miközben egy állomással dolgozik, a **Ctrl + kattintás** egy másik hívójelére várakozásba teszi azt; RTTY-ben a sor a szabad szöveg fölött van. A működése az 5. fejezetben található, «Várakozó hívójelek (Alt+A)».

**A teljes sor versenyszáma.** A versenyszámra kattintva egyszerre töltődik ki minden mező, az ismételt értékeket egyszer véve: «599 123 123» → 599 és 123; «599 KR KR» → 599 és KR; «599 05 MA 05 MA» → 599, 05 és MA. A hívójeleket, a TU, DE, BK és más szolgálati szavakat kihagyja. Ha az ismétlések nem egyeznek («599 123 128»), a mezőbe a legvalószínűbb érték kerül (a listában szereplő, aztán a legtöbbször ismételt, aztán az ugyanattól az állomástól már vett sorszámhoz legközelebbi), és a mezők alatt megjelenik a **«scambio incerto: Nr 123/128 — controlla»** (bizonytalan versenyszám: Nr 123/128 — ellenőrizze), amíg nem módosítja a mezőket. Minden RTTY-versenyben és a többi digitális üzemmódban érvényes.

**Elveszett számjegyek (elveszett FIGS).** RTTY-ben egy szám betűkként is megérkezhet: a felső sor tíz betűje (Q W E R T Y U I O P) az 1…0 számjegy. A numerikus mezőbe (RST, sorszám, zóna…) küldött érték magától átalakul, de csak ha az eredmény az adott mezőben hihető (RST 5x9, CQ-zóna 1–40…). Betűs mezőkben és a hívójelben semmi sem változik. Az érték a versenyszám első üres (vagy 599/59-et tartalmazó) mezőjébe kerül, az RST-t átugorva.

### QTC a WAE-ben RTTY-ben

Nyitott QTC-munkamenetnél (Ctrl+Z), vételkor a vett szöveg sorai maguktól kitöltik a táblázatot, akár szóközökkel (`0000 IC8TEM 999`), akár kötőjelekkel (`0000-IC8TEM-999`) vagy perjelekkel érkeznek; a `QTC 43/8` fejléc kitölti a sorozatot.

A sorokat egy kis **neurális hálózat** keresi meg, amely a PC-n fut, internet nélkül: akkor is felismeri az időt, a hívójelet és a számot, ha egy karakter sérült, vagy más szöveg van körülötte. Azok a sorok, amelyekben biztos, zöldek lesznek, a többi **sárga**: nézze meg a szöveget, majd erősítse meg az **OK** gombbal, vagy kérjen **AGN**-t. Ha ugyanaz a sor kétszer eltérően érkezik, sárga marad, amíg a két példány meg nem egyezik.

> ⚠ Figyelem: Sok vételi hiba esetén a zöld sor is lehet hibás: ha egy karakter egy másik lehetségesre változott (DL5JS → DL6JS), az a szövegből nem látszik. Kétség esetén kérjen AGN-t. A hálózat számítógéppel előállított RTTY-szövegen tanult, nem az éterből készült felvételeken.

## 9. SSB, hangüzenetek és QTC

### Hangüzenetek a WavPTT-hez hasonlóan

SSB-ben, FM-ben és AM-ben az F1–F12 billentyűk egy-egy WAV-fájlt játszanak le, bekapcsolt PTT mellett. Adás közben lenyomott billentyű **sorba kerül**: 50 ms szünet, a PTT bekapcsolva marad. Az **Esc** megszakít, és kiüríti a sort.

Az **Impostazioni › Macro e messaggi vocali…** (Beállítások › Makrók és hangüzenetek…) ablak Fonia (Fónia) szakaszában:

| Mező | Mit csinál |
|---|---|
| Volume (hangerő) | logaritmikus: 0 = csend, 1 ≈ a fájl változatlanul (alapértelmezés), 50 ≈ ×32, 100 = ×1000; a maximum feletti csúcsokat korlátozza |
| Filtro (szűrő) | nincs, 300–2700 Hz (alapértelmezés), 500–2400 Hz, 500–2100 Hz: negyedrendű Butterworth sáváteresztő, a kompresszor után |
| Compressore (kompresszor) | Spento (ki), 3 (alapértelmezés) … 13 dB: 2:1, a legerősebb csúcsok ennyi dB-lel csökkennek, majd ugyanennyi dB visszaerősítés |
| Ritardo PTT → voce (ms) (PTT → hang késleltetés, ms) | várakozás a PTT bekapcsolása és az üzenet kezdete között, 0–300 (alapértelmezés 100) |

Minden billentyűhöz egy **SSB F1…F12** sor:

| Elem | Mit csinál |
|---|---|
| Etichetta (felirat) | a gomb szövege |
| Testo (szöveg) | emlékeztető, mit mond az üzenet |
| File WAV (WAV-fájl) | a fájl; a **…** gombbal választja ki, és a profil `WAV` mappájába másolódik |
| ▶ | próbahallgatás az alapértelmezett hangkártyán, PTT nélkül, a választott hangerővel, szűrővel és kompresszorral |
| ■ | leállítja a hallgatást |
| composta (összerakott) | a fájl után a hívójel betűnként kimondva |
| rögzít | a gomb a QSO-t is rögzíti, mint a `{LOG}`; WAV-fájl nélkül is érvényes, ha a köszönést élőszóban mondja |

**Összerakott hang.** A profil `voce` mappájába (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**, Beállítások › Makrók és hangüzenetek… › Összerakott hang › A mappa megnyitása) tegyen egy-egy felvételt minden betűhöz és számjegyhez: `a.wav` … `z.wav`, `0.wav` … `9.wav`, valamint `stroke.wav` a «/» törtvonalhoz. A «composta» jelölésű üzenet ezekkel a felvételekkel mondja ki a mezőben lévő hívójelet.

> ℹ Megjegyzés: Linuxon és macOS-en a fájlnevek megkülönböztetik a kis- és nagybetűket: kisbetűket használjon (`a.wav`).

**TCI.** Az **Audio e PTT via TCI** (Hang és PTT TCI-n keresztül, 10. fejezet) beállítással az üzenetek TCI-n keresztül, a PTT-vel együtt mennek a SunSDR/ExpertSDR rádióhoz, nem a hangkártyáról.

Adás közben az F gomb jobbra lent ezt mutatja: `▶ Fn etichetta`. Ha a fájl hiányzik, a program jelzi.

### QSO-felvevő

A **Beállítások › Rádió, billentyűző és hang… › Hang** alatt a **QSO-felvevő** minden QSO-hoz elment egy hangrészletet: alapértelmezés szerint a naplóba rögzítés előtti 10 másodperctől az utána következő 15 másodpercig. Amíg be nem kapcsolja, ki van kapcsolva. A hangot az ugyanitt választott bemenetről veszi, hálózati rádióknál a hálózatról.

A WAV-fájlok a napló melletti mappában vannak, QSO-nként kb. 0,4 MB. A legnagyobb hely (alapértelmezés: naplónként 2 GB) fölött a legrégebbiek törlődnek. Visszahallgatás: Ctrl+jobb gomb a QSO-n a naplóban, **▶ A QSO visszahallgatása**. A visszajátszás a PC fejhallgatójára megy, soha a rádióra, és leáll, ha ad; ha nem indul el, válassza ki az **Uscita per l'ascolto** (Kimenet a hallgatáshoz; lásd lent) értékét.

### Az utolsó 30 másodperc visszahallgatása

Nem értette a hívójelet vagy a számot? Ha be van kapcsolva a **Riascolto degli ultimi 30 secondi** (Az utolsó 30 másodperc visszahallgatása) itt: **Impostazioni › Radio, keyer e audio… › Audio** (Beállítások › Rádió, billentyűző és hang… › Hang; alapértelmezés szerint ki), az **Alt+Y** újra lejátssza, amit éppen vett; ismét megnyomva abbahagyja. Az **Alt+Shift+Y** fájlba menti. Ugyanez az alsó sáv **↺ 30 s** jeléről: kattintás a visszahallgatáshoz, jobb gomb a mentéshez.

- A hang csak a memóriában van, amíg el nem menti. A fájlok, `ascolto_…wav` dátummal, időponttal, hívójellel, sávval és üzemmóddal, a napló melletti hangmappába kerülnek, és nem törlődnek maguktól.
- A saját adásai nincsenek benne. Ha ad, a visszahallgatás leáll.
- Az **Uscita per l'ascolto** (Kimenet a hallgatáshoz) kimeneten szól, vagyis a PC fejhallgatójában: ugyanabban az **Audio** (Hang) szakaszban válassza ki. A visszahallgatás nem indul el, ha ez a kimenet és az **Uscita (verso la radio)** (Kimenet (a rádió felé)) egyaránt «alapértelmezett», ha ugyanaz a hangkártya vagy azonos a nevük, vagy ha a kiválasztott hangkártya már nincs meg. Az «A visszahallgatás áll: …» üzenet megmondja az okot. A rögzített QSO-kra is érvényes.
- 12 kHz-es KF-fel a hangkártyáról nem érkezik visszahallgatható hang.

### Zajcsökkentés vételkor (RNNoise)

> **FONTOS — a PC-n keresztül hallgatja, nem a rádión.** A megtisztított hang **csak a PC-hez csatlakoztatott fejhallgatóból vagy hangszórókból** szól (az **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Beállítások › Rádió, billentyűző és hang › Hang › Kimenet a hallgatáshoz) alatt választott kimenet). **A rádió** hangszórója és fejhallgató-csatlakozója továbbra is az eredeti hangot adja, minden zajjal együtt: ezen a program nem tud változtatni. Vegye le a rádió hangerejét (vagy tegye át a fejhallgatót a PC-re), különben a két hangot együtt hallja, néhány tíz milliszekundum eltolással. Az első bekapcsoláskor a program egy figyelmeztetéssel emlékeztet erre.

SSB-ben, AM-ben és FM-ben a program meg tudja tisztítani a vett hangot az **RNNoise**-zal, egy kis neurális hálóval, amely a beszédből eltávolítja a zajt (Xiph.Org, BSD-licenc). Ez próbafunkció, **alapból kikapcsolva**.

Az útvonal: a rádió hangja (ugyanaz az **Ingresso (dalla radio)** (Bemenet, a rádióból), mint a dekóderekhez, vagy a rádió hálózati hangja az **Audio dalla rete** (Hang a hálózatról) beállítással) → 48 kHz → RNNoise 10 ms-os darabokban → keverés az eredetivel → a PC **Uscita per l'ascolto** (Kimenet a hallgatáshoz) kimenete.

| Mező (Impostazioni › Radio, keyer e audio › Audio) | Alapértelmezés | Mit csinál |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Zajcsökkentés SSB-ben (RNNoise neurális háló)) | ki | bekapcsolja a megtisztított hallgatást a PC fejhallgatóján |
| Uscita per l'ascolto (cuffie del PC) (Kimenet a hallgatáshoz (a PC fejhallgatója)) | alapértelmezett | a PC hangkártyája vagy fejhallgatója; **nem** a rádióhoz csatlakoztatott hangkártya (az az adáshoz kell). A visszahallgatáshoz ki kell választani, nem maradhat alapértelmezett |
| Miscela (% di audio ripulito) (Keverés (megtisztított hang %-a)) | 70 | 100 = csak megtisztított hang; 70 = 70 % megtisztított és 30 % eredeti; 0 = csak eredeti |
| Riserva audio (ms) (Hangtartalék (ms)) | 30 | tartalék a bemenet és a kimenet között: magasabb = kevesebb kiesés, de több késés (a rádió hálózati hangjával legalább 60) |

A **Ctrl+Shift+N** (vagy kattintás az alsó sáv `NR` feliratára, vagy a **Visualizza › Riduzione del rumore in SSB** (Nézet › Zajcsökkentés SSB-ben)) be- és kikapcsolja.

**Csak fóniában.** CW-ben, RTTY-ben és a digitális üzemmódokban a hang **változatlanul** halad át: a háló az állandó hangokat zajnak nézi és eltávolítja (a próbákban 0 és −50 dB között a szinttől függően, tehát kiszámíthatatlanul). A PC fejhallgatója ettől még szól.

> ℹ Megjegyzés: A bemeneti hangkártya a CW- és RTTY-dekóderek számára is nyitva marad: a Windows és a macOS ezt mindig engedi; Linuxon PulseAudio vagy PipeWire kell (vagy az ALSA «default» eszköz dsnooppal), különben a kettő közül az egyik nem tudja megnyitni, és a program jelzi.

**Mire számíthat** (mérések 300–2700 Hz-re szűrt szintetikus beszéddel és ugyanilyen sávú zajjal):

| Jel/zaj | Keverés 70 % | Keverés 100 % |
|---|---|---|
| 20 dB | zaj a szavak között −9 dB, beszéd változatlan | zaj −16 dB, beszéd változatlan, néhány műtermék |
| 10 dB | zaj −10 dB, beszéd −2 dB, érthetőség változatlan | zaj −26 dB, beszéd −2 dB, érthetőség kissé alacsonyabb |
| 5 dB | zaj −10 dB, beszéd −4 dB | beszéd −6 dB: szódarabok vesznek el |
| 0 dB | nincs előny | a beszédet is eltávolítja (−14 dB) |

A gyakorlatban: **erős és közepes** jeleknél a hallgatás sokkal pihentetőbb (a szavak közötti zaj eltűnik); **határon lévő** jeleknél csökkentse a keverést vagy kapcsolja ki, mert a háló a gyenge beszédet is eltávolíthatja. Ezért alapértelmezett a 70 %-os keverés.

**Késés és CPU.** Kb. 60–70 ms a bemenettől a fejhallgatóig (10 ms hangkártya, 20 ms a háló, a tartalék, 10 ms kimenet). Az RNNoise egy mag kb. 1–2 %-át használja (0,12 ms 10 ms hangonként egy 2,3 GHz-es Xeonon) és kevesebb mint 1 MB memóriát. Az alsó sávban az `NR 1,2 %` a felhasznált CPU-t mutatja; az egeret fölé víve látszik a késés, a csúcs, a beszéd valószínűsége és a hangkiesések (hiba esetén a diagnosztikai fájlban is).

**Miért a 2018-as modell.** Az RNNoise legújabb modellje (2025) eltávolítja az SSB-beszédet, ha a 250–300 Hz alatti mélyek le vannak vágva, ahogy minden SSB-szűrő teszi (−20 dB tiszta beszéden is); a 2018-as (RNNoise 0.1.1) érintetlenül hagyja. Részletek: `native/rnnoise/README.md`.

### QTC (WAE)

A WAE-versenyekben a **QTC-munkamenet** a **Ctrl+Z** billentyűkkel nyílik meg; amíg zárva van, a panelje nem látszik. Minden Ctrl+Z a következő állapotra vált: **vétel**, **adás**, zárva. A szabályzat által nem engedett irányokat átugorja: CW-ben és SSB-ben egy európainak csak vétel van, egy Európán kívülinek csak adás. Egérrel a mezők melletti két gomb használható, a **Ricevi QTC** (QTC vétele) és a **Trasmetti QTC** (QTC adása), csak a WAE-versenyekben; a bekapcsolt zöld, még egy kattintás lezárja.

Az az állomás, amelytől vesz, vagy amelynek küld, a bal alsó **Nominativo** (Hívójel) mezőben lévő.

**A sorozat.** A `QTC 43/8` jelentése: 43-as számú sorozat, 8 QTC-vel. Az első szám 1-től kezdve számozza a sorozatokat, és a küldő adja; semmi köze a QSO-k sorszámaihoz. Adáskor a program írja be, vételkor Ön (vagy az RTTY-szövegből olvassa ki a program).

**A színek.** Minden cella piros, ha hiányzik az adat, sárga, ha nem stimmel vagy ellenőrizni kell, és **zöld, ha az adat hihető**: 0000 és 2359 közötti idő, lehetséges hívójel, 1–4 számjegyű szám. A zöld azt jelenti, hogy «lehetséges módon van leírva», nem azt, hogy «helyesen lett véve»: a 6-nak vett 5-ös zöld marad. Vételkor az a hívójel, amely sem a MASTER.SCP-ben, sem a naplóban nincs meg, sárga marad; ha helyes, a sor így is elmenthető.

**Vétel**

| Gomb | Mit csinál |
|---|---|
| Pronto (Kész) | közli, hogy készen áll a vételre (`QRV`) |
| Intest. AGN (Fejléc AGN) | újra kéri a fejlécet, vagyis a sorozatot és a QTC-k számát |
| AGN 1 … AGN 10 | újra kéri azt a sort; amikor megérkezik, a korábbi helyére kerül |
| AGN mancanti (Hiányzók AGN) | egyszerre kéri az összes hiányzó vagy sárga sort; a bal oldali számokkal választhatja ki, melyeket |
| Tutto AGN (Mind AGN) | újra kéri az egész sorozatot |
| Roger | nyugtázza a sort; CW-ben és SSB-ben magától elindul, ha a számon Entert nyom |
| OK | RTTY-ben: a sárga sor így jó |
| Salva (Mentés) | beírja a QTC-ket a naplóba, és bezár |

**CW**-ben és **SSB**-ben írja be a diktált sort, és nyomjon **Enter**-t a számon: elindul a nyugtázás (roger; CW-ben csak `R`), és a kurzor a következő sorra lép. SSB-ben a nyugtázást élőszóban mondja be, vagy a gombra jobb egérgombbal kattintva kiválasztott WAV-fájl mondja be. **RTTY**-ben a sorok maguktól kitöltődnek a vett szövegből (lásd az RTTY-fejezetet).

**Adás.** Megnyitáskor a sorok már készen állnak, a legrégebbi, még át nem adott QSO-kkal: állomásonként legfeljebb 10, soha nem magának az állomásnak a QSO-i. A QTC-ként már elküldött QSO nem megy el újra, akkor sem, ha utóbb javítja a hívójelét, az időpontját vagy a számát; a régi verziókkal készült és az importált naplókban egy javítás visszateheti az elküldendők közé: ott ellenőrizze.

| Gomb | Mit csinál |
|---|---|
| Pronto? (Kész?) | megkérdezi, készen áll-e az ellenállomás (`QRV QTC?`, RTTY-ben `R U QRV BK`) |
| Manda intest. (Fejléc küldése) | elküldi vagy megismétli a fejlécet |
| Manda 1 … Manda 10 (Küldés 1 … 10) | elküldi vagy megismétli azt a sort; ✓ = már elküldve |
| Manda tutto (Minden küldése) | csak RTTY: fejléc, az összes sor és a nyugtázás kérése |
| Manda scelte (Kijelöltek küldése) | megismétli a bal oldali számokkal kiválasztott sorokat |
| Prepara dal log (Előkészítés a naplóból) | újra összeállítja a sorozatot |
| Salva (Mentés) | beírja a QTC-ket a naplóba |

CW-ben és SSB-ben soronként halad: az Enter elküldi a sort és a következőre lép, Ön pedig megvárja a nyugtázást. SSB-ben élőszóban olvassa fel; ha megvannak a betűk és számjegyek WAV-fájljai, a program végzi el.

RTTY-ben minden QTC **külön sorban** megy ki:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**A vett QTC-k mentése.** Amikor megnyomja a «Salva» (Mentés) gombot, bezárja a panelt, vagy másik állomásra vált, a program megnézi a sorozatot:

- ha **teljes és olvasható** (annyi sor, amennyit a fejléc mond, semmi sárgával), magától rögzül;
- ha **hiányzik valami**, kérdez, például «5 vett sor a 10-ből, W1AW: menti vagy törli?», az okokkal együtt: a **Salva** (Mentés) megtartja a teljes sorokat, a **Cancella** (Törlés) eldobja őket, a **Continua a copiare** (Vétel folytatása; az Enter és az Esc is) visszatér a sorozathoz.

A sorok mindig azé az állomásé, amelyik küldi őket: ha javítja a hívójelét, vele mennek; ha másik állomást ír be, előbb ezeket kell elintézni. Ha a program nyitott sorozatnál bezárul, a sorok nem vesznek el: az újbóli megnyitáskor ez olvasható: «… még nem mentett QTC-sor ettől: …. Visszahozásuk: Ctrl+Z».

A QTC-k csak mentéskor kerülnek a naplóba, és a pontszám is csak ekkor nő: QTC-nként 1 pont, mindkét állomásnak. Adásnál a «Salva» (Mentés) ellenőrzi a hívójelet, a sorozatot, az időpontokat, a számokat és az állomásonkénti 10-es korlátot. A kiírás által nem engedett irányt jelzi, de nem tiltja. A Cabrillo-fájlban `QTC:` sorokként jelennek meg.

A nyugtázás, az AGN, a készenlét és a befejezés szövege a megfelelő gombra jobb egérgombbal kattintva módosítható.

**QTC a naplóban.** Minden QTC-nek saját sora van a naplóban, időrendben és más színnel: a Modo oszlopban «RQTC» (vett) vagy «SQTC» (küldött) áll, mint az N1MM-ben, a Nominativo oszlopban az az állomás, amellyel a QTC-t cserélte, a csere oszlopaiban a sorozat, az idő, a hívójel és a szám, a végén pedig «QTC ricevuto» (vett QTC) vagy «QTC mandato» (küldött QTC). Dupla kattintással vagy a jobb gombbal javítható, a Delete törli (megerősítést kér); a Ctrl+Shift+Z visszavonja a módosítást, és az együtt mentett sorozatot egyetlen lépésben törli.

**QTC-ablak (Alt+Q).** Külön ablakot nyit a mezőben lévő hívójelhez, vagy ha az üres, az utolsó QSO-hoz. Európaiként **Ricezione** (Vétel) módban nyílik: a sorozatban már benne van a lehetséges sorok száma (pl. «/10», vagy «/3», ha már 7-et vett), a kurzor pedig a sorozat számán áll, amelyet a küldő ad meg; az állomásonkénti 10 QTC-s korláton túli sorok ki vannak kapcsolva. CW-ben és SSB-ben írja be a diktált sorokat (Enter a számon = következő sor); RTTY-ben kattintson a vett szöveg soraira, vagy illessze be őket a «Riga» (Sor) mezőbe. A **Ctrl+Enter** rögzíti a sorozatot; az ablak bezárásakor ugyanazok a szabályok érvényesek, mint a panelnél. Európán kívülről (vagy ha az «Invio» (Küldés) lehetőséget választja) az ablak a még át nem adott QSO-k **sorából** készíti elő a következő sorozatot: legfeljebb 10, soha nem magának az állomásnak a QSO-it, a vele még hátralévő QTC-k keretén belül, az utoljára küldött utáni sorozatszámmal; a **Trasmetti serie** (Sorozat adása) elküldi (`QTC 3/10 3/10 1234 DL1ABC 567 …`), a **Segna come passati** (Megjelölés átadottként) rögzíti és előkészíti a következőt.

**Emlékeztető.** Egy olyan állomással való QSO után, amely még adhat Önnek QTC-t, megjelenik: «QTC? 3 ancora possibili con W1AW» (QTC? még 3 lehetséges W1AW-val); a **Shift+Alt+Q** «QTC?»-t küld CW-ben vagy RTTY-ben (fóniában szóban kérdezze). Hívójel beírásakor a mezők alatti sor ezt mondja: «QTC: 7 ricevuti, 3 ancora possibili» (QTC: 7 véve, még 3 lehetséges).

**A QTC-k iránya.** CW és SSB: csak Európán kívüliektől európaiaknak. RTTY: a DARC szabályzata (§12) szerint «Only QTC traffic must be performed between different continents», vagyis különböző kontinensek állomásai között; egy európainak ez ugyanaz, mint «csak a világ többi részével». Egy európai tehát RTTY-ben az egész Európán kívüli világgal cserélhet QTC-t, de a szabályzat megengedi például a Japán–Egyesült Államok irányt is: a program a szabályzatot követi.

**A szorzók súlya.** A WAE-ben egy új ország 80 m-en ×4-et, 40 m-en ×3-at, 20, 15 és 10 m-en ×2-t ér: a mezők alatti sor és a band map mutatja («+4 molt.»). Az európaiak számára W, VE, VK, ZL, ZS, JA, BY, PY és ázsiai Oroszország hívókörzetenként számít: a hordozható K1ABC/6 a törtvonal utáni körzetet éri (W6).

## 10. Rádió, PTT, TUNE, hálózati rádiók, erősítők, forgatók

Mindent az **Impostazioni › Radio, keyer e audio…** (Beállítások › Rádió, billentyűző és hang…) ablakban kell beállítani; OK-ra a kapcsolat azonnal újraindul. Minden mező leírása a 15. fejezetben található.

### A rádió csatlakoztatása

| Csatlakozás | Használat |
|---|---|
| nessuna radio (nincs rádió) | a frekvenciát és az üzemmódot kézzel kell váltani |
| porta COM / USB (Hamlib) | Hamlib a YA-CONTEST-en belül. A **Porta condivisa** (Közös port) beállítással a YA-CONTEST nyitja meg a portot, a Hamlib pedig egy belső hídon át dolgozik: a CAT, PTT, CW és FSK ugyanazon a porton lehet (pl. IC-7300) |
| Icom in rete LAN (Icom LAN-hálózaton) | RS-BA1 protokoll, mint a wfview: a YA-CONTEST UDP-n bejelentkezik, a Hamlib pedig a helyi hídon keresztül CI-V-n beszél |
| Kenwood TS-890 / TS-990 in rete LAN (LAN-hálózaton) | KNS: a YA-CONTEST bejelentkezik, a Hamlib pedig a helyi hídon keresztül CAT-on beszél |
| rigctld esterno (külső rigctld) | a Hamlib démonja a megadott címen (alapértelmezés 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (távoli szerver) | az állomás rádiója a rádió mellett futó IP-TRX-CTRL szerveren át: CAT, PTT, CW és hang titkosítva a hálózaton (lásd «Távoli állomás IP-TRX-CTRL-lel») |

A rádiók listája a betöltött Hamlib könyvtárból származik (ennek hiányában a `data/hamlib_rigs.csv` fájlból): elöl Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache, utána a többi gyártó. Kereséshez írja be az első betűket. A zárójelben lévő szám a Hamlib-modell.

Ha a rádió nem válaszol, vagy kihúzódik az USB-kábel, a program magától újrapróbálkozik: amikor visszatér, nem kell újra megnyitni a beállításokat. A kiolvasott frekvencia a rádiósávba kerül; a rádió üzemmódja megváltoztatja a program üzemmódját (csak FT8/FT4 versenyben, vagy aktív WSJT-X esetén a DATA/USB FT8/FT4-nek számít). A program megjegyzi az utolsó frekvenciát minden sávon és üzemmódban. Ha a rádió visszautasít egy frekvenciát (nem létező sáv, túllépett határ), a képernyő és a napló visszatér a valódira.

**A DATA jelentése.** Sok rádió a DATA üzemmódot (USB-D, LSB-D) az RTTY-hez és a PC-ről adott hangüzenetekhez egyaránt használja. Az **Impostazioni › Radio, keyer e audio…** (Beállítások › Rádió, billentyűző és hang…) ablakban válassza ki, mit jelentsen a naplónak: **secondo il contest** (a verseny szerint; alapértelmezés), **RTTY** vagy **SSB**. «A verseny szerint» SSB-t jelent a fóniás, RTTY és digitális üzemmód nélküli versenyekben, a többiben RTTY-t. SSB esetén a rádió DATA-ban marad.

**Megszakadt CAT.** Ha a rádió már nem válaszol, a frekvencia piros lesz «CAT megszakadt» felirattal, és a napló az utoljára kiolvasottal folytatódik. Az első QSO-nál egy ablak megkérdezi: «Melyik sávon volt a QSO ezzel: …?»: ← → a sávot váltja, ↑ ↓ az üzemmódot, az Enter megerősít, az Esc változatlanul hagyja; utána nem kérdez többet, amíg a CAT vissza nem tér. Az így készült QSO-k a Banda oszlopban «⚠» jelet kapnak, és az ellenőrizendők közé kerülnek (5. fejezet). Amikor a CAT visszatér, a képernyő ismét a rádióhoz igazodik. Kikapcsolása: **Se il CAT cade** (Ha megszakad a CAT; 15. fejezet).

**IC-9700: MAIN és SUB.** A program a MAIN-nel dolgozik, ahonnan az adás megy. Amikor a rádió előlapján sávot vált, valamint csatlakozáskor, megjelenhet: **hallgatás: 432,200 ?**: még nem tudni, hogy a SUB-ot választotta-e, vagy a MAIN váltott sávot.

- **Magától ellenőrzi**, mielőtt ad, számot oszt vagy rögzít: egy pillanatra a MAIN-re vált, majd vissza a SUB-ra.
- Ha a MAIN másik sávon van, az üzenet nem indul el, és a QSO nem rögzül. A napló, a szám és a forgató arra a sávra vált: nézze meg a számot, és ismételje meg.
- Ha a rádió már ad, vagy nem válaszol, nincs adás és nincs rögzítés: engedje el a PTT-t, és ismételje meg.
- **Egy kattintás a «hallgatás» feliratra** azonnal eldönti: onnantól a MAIN azon a frekvencián van, amelyet hallgat.

> ⚠ Figyelem: Kézi PTT-nél a program nem tud előre ellenőrizni. Ha az előlapon sávot váltott, kattintson a **hallgatás** feliratra, és csak azután adjon: addig az erősítő és a forgató az előző sávon marad.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (legfeljebb ±9900 Hz), a rádió állapotában látható.

**Külön szűrő minden üzemmódhoz.** Amikor az üzemmód megváltozik, akár a programból, akár a rádión, a YA-CONTEST elküldi a rádiónak az adott üzemmód szűrőszélességét: alapértelmezés szerint CW-ben 600 Hz, RTTY-ben 250 Hz, SSB-ben 2400 Hz. A **Ctrl+Shift+F** (vagy kattintás az alsó sávon a «Filtro … Hz» (Szűrő … Hz) feliratra) a keskeny és a széles szűrő között vált; ha a rádión állít szűrőt, a választása az üzemmód váltásáig megmarad. Minden rádiónak megvannak a saját szélességei: ha a kértnél keskenyebbet választ, a program a következővel próbálkozik. Adás közben a szűrő nem változik; AM-ben és FM-ben a rádió szűrője marad. Hamlibbel (kábelen és hálózaton), rigctld-vel és IP-TRX-CTRL-lel működik, ha a rádió engedi.

**RTTY-szűrő és hangok.** FSK-ban (a rádió RTTY üzemmódban van) a szűrőt maga a rádió állítja középre a saját mark-hangjához. AFSK-ban a rádió adat-LSB üzemmódban van, és a szűrőjének közepe 1500 Hz: 2125-ös mark mellett egy 250 Hz-es szűrő levágná a hangokat, ezért a program akkora szélességet kér, amelybe beleférnek (1700 Hz). Ha AFSK-ban valóban 250 Hz-et szeretne, használjon **1415**-ös markot 170-es shifttel: a hangok ekkor a szűrő közepére esnek.

### Hálózati rádiók LAN-hanggal

Hálózati Icom és Kenwood esetén írja be a rádió IP-címét, portját (0 = szabványos: Icom 50001, Kenwood 60000), felhasználónevét és jelszavát. Az **Audio dalla rete** (Hang a hálózatról) beállítással a vétel (CW, RTTY, vízesés), valamint az AFSK, a hangüzenetek és a TUNE adása LAN-on megy, hangkártya nélkül. Icom: a rádió hangfolyama (50003-as port). Kenwood: KNS VoIP (60001-es UDP-port; a rádió menüjében a modulációs forrást LAN-ra kell állítani).

> ⚠ Figyelem: A hálózati hang még kipróbálandó: a formátumok a wfview-ból és az open890-ből származnak. Kenwoodnál, ha egy másik program (ARCP-890) csatlakozik a rádióhoz, a rádió elutasítja a kapcsolatot.

**Ahogy az IP-TRX-CTRL-ben.** A hálózati rádiók közvetlen kapcsolata néhány megoldást az IP-TRX-CTRL-ből (IC8TEM) használ:
- Icom: a folyamok kérésében mindig a rádió teljes azonosítója megy (16 bájt), mint az IP-TRX-CTRL-ben és az MSHV-IC8TEM-ben: az IC-7300MK2-nek kell;
- Icom: a hangot soha nem kéri 24 kHz-en (a rádiók elfogadják ezt a kombinációt, de utána nem küldenek hangot): 16 vagy 48 kHz-et használ;
- Icom: a **rádió spektrumképe** (CI-V parancs 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) a hálózati CI-V folyamon érkezik, és ebből lesz a panadapter: az **Impostazioni › Radio › Panadapter › Sorgente** (Beállítások › Rádió › Panadapter › Forrás) alatt válassza a «Spettro della radio» (A rádió spektruma) lehetőséget. A spektrumkép sorai nem jutnak el a Hamlibhez. Ha a rádió abbahagyja a küldésüket (a spektrumkép beállításainak módosítása), a program 5 másodperc múlva újra bekapcsolja;
- Kenwood TS-890S: a rádió felé menő hang csillapítva indul (0,09, az open890rc mérése, amelyet az IP-TRX-CTRL átvett), mert a rádió jóval a teljes PCM előtt eléri a skála végét. Először ellenőrizze az ALC-t.

### Távoli állomás IP-TRX-CTRL-lel

Az **IP-TRX-CTRL** (IC8TEM programja) használatával a rádió melletti PC a **szerver**: vezérli a rádiót (Hamlib, hálózati Icom vagy Kenwood, TCI) és küldi a hangját. Az **IP-TRX-CTRL (server remoto)** (távoli szerver) kapcsolattal a YA-CONTEST az IP-TRX-CTRL grafikus kliense helyébe lép: közvetlenül annak protokollját beszéli, így **nem kellenek virtuális soros portok**, sem közbülső programok. A napló az operátor PC-jén van, a rádió otthon vagy a klubban.

**Mi megy át.**
- **CAT**: frekvencia, üzemmód, split (VFO B). A távoli rádió frekvenciája a program szokásos frekvenciája: a band map, a napló, a cluster és a sávdekóderek felé menő RadioInfo UDP a távoli rádiót követi.
- **PTT**: a programból (makrók, hangüzenetek, TUNE, kézi PTT); a YA-CONTEST 250 ms-onként megújítja, a szerver pedig 1 másodperc megújítás nélkül magától elengedi (adás közben megszakadt kapcsolat). A PC PTT-módja (DTR/RTS, VOX) itt nem számít: a PTT mindig a szerveren át megy.
- **CW**: a makrók és a begépelt szöveg szövegként mennek, a YA-CONTEST sebességével. A szerver az ott választott módon adja le (a rádió keyere CAT-on át vagy billentyűzés DTR/RTS-en): a YA-CONTEST-nek ezt nem kell tudnia. Az alsó sávban («Remoto…» buboréksúgója) és a beállításokban látható, hogyan dolgozik a szerver, például «PTT CAT · CW via CAT».
- **Hang a fejhallgatóban**: a vétel tömörítve érkezik (Opus, 16 kbit/s, 8 kHz), és a CW- és RTTY-dekóderekhez, a vízeséshez és a **PC-hez csatlakoztatott fejhallgatóhoz** megy (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC (Beállítások › Rádió › IP-TRX-CTRL › A PC fejhallgatója)). Bekapcsolt zajcsökkentéssel (Ctrl+Shift+N) SSB-n, AM-en és FM-en az RNNoise-on halad át.
- **Mikrofon és üzenetek**: SSB-n, AM-en és FM-en PTT alatt a PC mikrofonja a rádióhoz megy; a hangüzenetek (WAV), az AFSK és a TUNE a hálózati hangon mennek, és elsőbbségük van a mikrofonnal szemben.
- **Panadapter** (szélessávú folyam, választható): a rádió spektruma, ha a szerver szolgáltatja (a szerveren: Beállítások › Panadapter). A panadapter forrása: «Spettro della radio» (A rádió spektruma).

> ℹ Fontos: A távoli rádió hangja csak a **PC-hez csatlakoztatott** fejhallgatóban vagy hangszórókban hallható. A rádió messze van: a fejhallgató-csatlakozója és a hangszórója az állomáson van.

**A távoli rádió kezelőszervei.** A rádiósáv alatti panelen, amíg a szerver csatlakozik, ezek láthatók:
- **ATU**: a rádió antennahangolója, bekapcsolva vagy kiiktatva (0.6.3-as vagy újabb szerver; inaktív, ha a rádió nem jelzi);
- **FIL**: a szűrőnek a rádióban ténylegesen beállított szélessége; kattintson a módosításhoz;
- **SWR-tiltás feloldása**: akkor jelenik meg, ha a szerver a nagy SWR miatt leállította az adást. Ellenőrizze az antennát, majd oldja fel a tiltást.

Ha az antennahangoló elérhető, a **TUNE** gomb a távoli rádió hangolását indítja el. A **0.6.3**-as szerverrel a hangolás néhány percre letilthatja az adást: frissítse a szervert a 0.6.4-es verzióra. A távoli állomás forgatóiról a «Forgatók» szakasz szól (0.6.5-ös vagy újabb szerver).

**Adás közben nincs QSY.** Adás közben (a program PTT-je vagy a szerver szerint adó rádió) a frekvencia, az üzemmód és a split nem változik: a program figyelmeztetéssel jelzi. A szerver is elutasítja (az IP-TRX-CTRL «adás közben nincs frekvenciaváltás» opciója).

**A szerver előkészítése (egyszer).**
1. A rádió PC-jére telepítse az IP-TRX-CTRL-t (0.3.6 vagy újabb verzió; a 0.5.4-gyel kipróbálva), és állítsa be **szervernek** rádióval és hanggal.
2. Az **Impostazioni › PORTE APERTE SUL ROUTER** (Beállítások › A ROUTEREN NYITOTT PORTOK) alatt válasszon két fix portot, **Controllo** (Vezérlés, TCP) és **Audio** (Hang, TCP és UDP), majd nyomja meg a **Usa queste porte** (Ezen portok használata) gombot. Fix portok nélkül a szerver minden indításkor újakat választ, és a YA-CONTEST nem ismerné őket.
3. Otthonon kívülről: továbbítsa a két portot az állomás routerén a szerver PC-jére (vagy használjon VPN-t). Helyi hálózaton semmi sem kell.

**A YA-CONTEST csatlakoztatása.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Beállítások › Rádió, keyer és hang › Csatlakozás): «IP-TRX-CTRL (server remoto)».
2. **IP-TRX-CTRL** fül: a szerver címe (IP, név vagy VPN-cím), vezérlőport és hangport.
3. **Abbinamento** (Párosítás), csak egyszer: a szerveren nyissa meg az «Abbina un nuovo client» (Új kliens párosítása) ablakot, és írja be a YA-CONTEST-be a **10 jegyű számot** (10 percig érvényes), majd **Abbina** (Párosítás). Másik lehetőség a szerver **12 jegyű fix kódja**, ha be van kapcsolva (az így párosított kliensek általában **csak hallgatás** módban indulnak: a szerveren kell engedélyezni őket). Hasonlítsa össze a megjelenő ujjlenyomatot (pl. «BA7E 5C3B AB82 5F24») a szerverével, majd **OK**.
4. Válassza ki a PC fejhallgatóját és mikrofonját, valamint a **Flusso a banda larga** (Szélessávú folyam) módját.

A szerver automatikus megkeresése MQTT brókereken, a portok váltogatása és az IP-TRX-CTRL grafikus kliensének UPnP-je a YA-CONTEST-ben nincs meg: a címet és a portokat kézzel kell beírni.

**Szélessávú folyam: Automatico / Sempre / Mai (Automatikus / Mindig / Soha).** A parancsok és a fejhallgató hangja mindig átmennek; a panadapter (és egy kicsit jobb hang a rádió felé, Opus 24 a 16 kbit/s helyett) csak akkor, ha a vonal bírja.
- **Automatico** (Automatikus, ajánlott): 2 másodpercenként a program méri a késleltetést (ping), a jittert és a hangvesztést, valamint hogy a várt hang mekkora része érkezik meg. Ha két egymást követő mérésben a veszteség 3 % fölött, a jitter 40 ms fölött, a késleltetés 400 ms fölött van, vagy a hang kevesebb mint 85 %-a érkezik meg, a szélessáv **szünetel**: csak a parancsok és a fejhallgató hangja maradnak. 10 másodperc jó vonal után tér vissza (veszteség 1 % alatt, jitter 20 ms alatt, késleltetés 250 ms alatt); minden újabb szünet megduplázza a várakozást (legfeljebb 2 percig), így a panadapter nem villog ki-be. Ezek ugyanazok a küszöbök, mint az IP-TRX-CTRL 0.6.0-ban.
- **Sempre** (Mindig): a panadapter rossz vonalon is átmegy (sávszélességet vehet el a hangtól).
- **Mai** (Soha): csak parancsok és fejhallgató-hang (lassú, forgalom szerint fizetett mobilkapcsolatok).

Az **alsó sávban** «Remoto: banda larga» (Távoli: szélessáv) vagy «Remoto: solo comandi e audio» (Távoli: csak parancsok és hang, kiemelve) jelenik meg, a mérésekkel a buboréksúgóban; a panadapterben, amíg nem érkezik spektrum, az ok («banda larga sospesa, collegamento instabile», szélessáv szüneteltetve, instabil kapcsolat).

**Más kliensek.** Egy IP-TRX-CTRL szerver egyszerre egy operátort enged adni. Ha már van valaki, a YA-CONTEST «a szerver foglalt» üzenetet kap, és 30 másodpercenként magától újrapróbálja, vagy **csak hallgatás** módba lép (hang és rádió, adás nélkül). Ha a rádiónál a helyi operátor ad, a szerver néhány percre letiltja a távoli adást, és ezt jelzi.

**Biztonság.**
- Minden forgalom (parancsok, hang, spektrum) **AES-256-GCM** titkosítású; minden munkamenetnek új kulcsai vannak (a párosítási kulccsal hitelesített ECDH P-256 kulcscsere: aki ellopná a kulcsot, nem tudná visszafejteni a korábban rögzített munkameneteket).
- A **párosítási kulcs** a YA-CONTEST beállításaiban van (impostazioni.json, valamint a `.buona` és az `.illeggibile` másolata), mint a rádiók és szolgáltatások jelszavai: ne adja oda ezeket a fájlokat másnak. A hozzáférés megvonása: a szerveren «hozzáférés megvonása» az adott kliensnél, a YA-CONTEST-ben «Dimentica» (Elfelejtés).
- Számok és kulcsok soha nem kerülnek a naplófájlokba: a `diagnosi/remoto.log` fájlban csak a vonal állapotai és mérései vannak.
- A szerver **fix kódja** kényelmes, de kevésbé biztonságos, mint az ideiglenes szám: csak megbízható embereknek adja meg. A szerver túl sok hibás kód után felfüggeszti a párosítást.
- A szerver internet felé nyitott portjai csak párosított klienseket fogadnak; VPN-nel nem kell megnyitni őket.
- A CW-ről és a PTT-ről mindig a szerver dönt: maximális adásidő, SWR-védelem (magas SWR-nél tiltott adás, feloldás a szerveren), a helyi operátor elsőbbsége.

### SDRplay a CW-vételben és diversity

Ahogy az NBMODES-IC8TEM-ben, egy SDRplay vevő (RSP1A, RSPdx, RSPduo…) segítheti a rádiót a CW-vételben. Szükség van az SDRplay API-ra, amely az SDRplay honlapjáról telepíthető: nem része a YA-CONTEST-nek. Bekapcsolása: **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Beállítások › Rádió, billentyűző és hang… › SDRplay a CW-vételben), bekapcsolt CW-dekóderrel.

- Az SDR magától követi a rádió frekvenciáját. A közepe 25 kHz-cel a jel mellett van, így a középen lévő zavar nem takarja el.
- **LO lock** (alapértelmezés szerint bekapcsolva, mint az SDRuno LO LOCK gombja): az SDR közepe (LO) egy helyben marad, és csak a csatorna mozdul; csak akkor középre igazít újra, ha a frekvencia kilép a vett sávból. Kikapcsolva: akkor is újra középre igazít, ha a jel a középhez közelít.
- Az IQ-ból áll elő a CW-csatorna, a rádióéval azonos szélességű szűrővel és ugyanazon a hangmagasságon (pitch).
- **Diversity** bekapcsolva: a rádió és az SDR együtt dolgozik. A program folyamatosan méri a kettő közötti késleltetést (hangkártya kontra USB), és kiegyenlíti; 10 ms-onként a dekóder a jobb jelű vevőt hallgatja, és egy ötöd másodpercnél rövidebb idő alatt vált, ha valamelyik elhalkul (fading). A CW-sorban látszik, melyik vesz éppen, mindkettő jel-zaj viszonya és a késleltetés.
- Diversity kikapcsolva: a dekóder csak az SDR-t hallgatja.

> ℹ Megjegyzés: A diversity a rádió hangkártyáról érkező hangjával működik. Hálózati rádióknál (LAN-hang) az SDR önmagában használható.

**TCI és ExtIO.** A panadapternek és a skimmereknek négyféle I/Q forrása lehet: SDRplay, IC-7610 (lásd lent), TCI és ExtIO. Az **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Beállítások › Rádió, billentyűző és hang… › Panadapter › I/Q forrás) alatt lehet választani közülük.

- **TCI (SunSDR és kompatibilisek)**: az I/Q az ExpertSDR-ből érkezik hálózaton, más program nélkül. Engedélyezze a TCI-t az ExpertSDR-ben, ellenőrizze az **Indirizzo TCI** (TCI-cím) mezőt, majd válassza ki a **TCI: ricevitore** (TCI: vevő; 0 = az első) és a **TCI: larghezza dell'I/Q** (TCI: az I/Q szélessége; 48, 96, 192 vagy 384 kHz) értékét. A spektrum közepét az ExpertSDR adja; a YA-CONTEST csak akkor tolja el, ha a rádió frekvenciája kilép a vett sávból. Ha a kapcsolat megszakad, a program magától újra próbálkozik.
- **ExtIO (Winrad/HDSDR DLL, csak Windows)**: az **ExtIO: DLL del ricevitore** (ExtIO: a vevő DLL-je) mezőbe írja be a gyártótól kapott, 32 vagy 64 bites DLL elérési útját. A DLL nem része a YA-CONTEST-nek, és külön programban fut: ha lefagy, a napló tovább működik. Az **ExtIO: finestra della DLL** (ExtIO: a DLL ablaka) megmutatja a kezelőszerveit (erősítés, antenna, mintavételi frekvencia); a beállításait a program megjegyzi a következő alkalomra.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Nézet › Panadapter (SDRplay / IC-7610)…) külön ablakot nyit (áthelyezhető egy másik képernyőre) az SDR által vett teljes sáv (alapértelmezés szerint 192 kHz) spektrumával (fent) és vízesésével (lent), CW-n kívül is: ha az SDR még nincs bekapcsolva, a panadapterhez bekapcsol. Az ablak csak akkor nyílik meg, ha ezt választod: ha a kiválasztott forrás hiányzik, a rádió spektrumát használja, vagy ha az sincs, a rádió hangját.

- a fenti skála a valódi frekvenciát mutatja, transzverterekkel is (a rádióéval vagy az SDR-ével);
- a **narancssárga vonal** a rádió frekvenciája; az egér alatt szaggatott vonal mutatja az adott pont frekvenciáját;
- **kattintás** egy jelre: a rádió arra a frekvenciára áll (a rádió transzverterével a helyes KF-re);
- **nagyítás**: a szélesség menüje (**teljes**, 100, 50, 20, 10, 5 vagy **3 kHz**) a rádió frekvenciája köré szűkíti a spektrumot; a **+ / −** vagy a **Ctrl + görgő** is használható. Kb. 30 kHz alatt, SDR-rel vagy az IC-7610 I/Q-jával, a spektrum finomabban újraszámolódik, és két, egymástól 50 Hz-re lévő CW-állomás külön látszik; ha a spektrumot a rádió már készen adja, csak a rajz nagyítódik. A nézet követi a rádiót, és a választott szélesség megmarad;
- **egérgörgő**: a skála dinamikája (20 és 100 dB között); **Shift + egérgörgő**: alapszint;
- bekapcsolt **LO lock** mellett az ablak áll, miközben a rádió a vett sávon belül mozog; csak akkor mozdul el, ha a frekvencia kilép a széleken.

**Split a panadapterből.** **Jobb kattintás** a spektrum egy pontján: a rádió azon a frekvencián ad, és vételen ott marad, ahol van (split a VFO B-vel, Hamlibon vagy rigctld-n keresztül). Az adási frekvencia a **piros szaggatott vonal** (alul és a felső sávban «TX» felirattal és a frekvenciával). A split kikapcsolása: **jobb kattintás a piros vonalon** vagy a **Split off** gomb. Ha az adás a jeladószegmensekben tiltva van (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Beállítások › Rádió, billentyűző és hang… › Transverter › Jeladók)), a split ezekben a szegmensekben figyelmeztetéssel elutasításra kerül; splitben a jeladótiltás az adási frekvenciát ellenőrzi, nem a vételit. Adás közben nincs split.

**Spotok a spektrumon.** A cluster spotjai a spektrum fölött jelennek meg a frekvenciájukon, mint a band mapben: a hívójel színe az állapottól függ (szorzó, dupla áthúzva, új), a feliratok több sorba rendeződnek, hogy ne fedjék egymást (amelyek nem férnek el, vonalkaként maradnak a frekvencián). **Kattintás a hívójelre** = QSY, hívójel a mezőbe és S&P, mint a band mapben; az egér a felirat fölött megmutatja, ki spottolta, és a megjegyzést. A sáv **Spot** mezője elrejti őket.

**URH versenyek: ON4KST chat és cluster.** Ha a **YA-CONTEST-VHF** modul nyitva van és csatlakozik az ON4KST chathez, a verseny sávjába eső frekvenciát tartalmazó üzenetek («QRV 144.300», «cq 144,050 cw», «144300», a jelenlegi sávban érvényes «.370» rövidítés is) eljutnak a panadapterhez: az állomás **lila** felirattal és kerettel jelenik meg a spektrumon. URH versenyekben (50 MHz-től felfelé) jobbra egy **oszlop** van a frekvenciát tartalmazó ON4KST üzenetekkel (KST jelöléssel) és a sáv cluster spotjaival, a legújabbak felül; egy sorra kattintva = QSY és hívójel a mezőbe. Az **Elenco** (Lista) mező megjeleníti vagy elrejti. Ha nem szeretné, hogy a chat szövege elmozdítsa az állomásokat, a VHF modul beállításaiban kapcsolja ki ezt: **Az üzenetekben bejelentett frekvenciák felismerése**.

**Sebesség, átlagolás és színek.** A panadapter sávjában és az **Impostazioni › Radio, keyer e audio… › Panadapter** (Beállítások › Rádió, billentyűző és hang… › Panadapter) helyen:

- **righe/s** (sor/s): a vízesés sebessége (2 és 40 sor/másodperc között);
- **media** (átlag): a spektrum átlagolása kb. N sorra (1 = nincs): a nyugodtabb vonalon jobban látszanak a gyenge jelek;
- a vízesés **colori** (színei): **blu notte** (éjkék) (alapértelmezett) és **NBMODES default**, ugyanazok, mint az NBMODES-IC8TEM-ben, majd klasszikus, tűz, szürkék, foszfor, szivárvány; a spektrum vonala zöld, mint az NBMODES-IC8TEM-ben.
- **scala fissa** (rögzített skála) (nem igazodik magától): az **alapszint** (dB) a vízesés legsötétebb színe és a spektrum alja, a **dinamika** (dB) az alapszinttől a legvilágosabb színig tart. A **base − / base +** (vagy **Shift + egérgörgő**) az alapszintet tolja el, az **egérgörgő** a dinamikát változtatja; a **base = rumore** (alap = zaj) egyszer a jelenlegi zaj alá állítja az alapszintet, utána rögzített marad. Az **Auto** mező (alapból kikapcsolva) az alapszintet a zajhoz igazítja. A szint és a dinamika mentve marad.

Megnyitáskor a vízesés felülről töltődik fel: alatta a paletta legalsó színe látszik, amíg az előzmények le nem érnek. A **Mindig látható** jelölővel a panadapter a programmal együtt magától újra megnyílik ugyanott, és a főablak fölött marad. A **Nézet › Napló fent, spektrum lent** a két ablakot egymás fölé rendezi a teljes képernyőn (legalább 1000 pont magas képernyő kell).

**CW skimmer.** HF-en és URH-n, azokban a versenyekben, amelyekben van CW, mind a négy I/Q forrással, amíg az SDR vesz (panadapter nyitva vagy CW-vétel az SDR-ről), a YA-CONTEST magától dekódolja a teljes vett sáv CW-jét: megkeresi a zaj fölötti keskeny vivőket (a legerősebbeket először, alapból egyszerre legfeljebb 24-et), mindegyiket a klasszikus dekóderrel dekódolja, és kinyeri belőlük a hívójeleket. **URH-n nem kell, hogy az állomás CQ-t hívjon:** az összeköttetés közben olvasott hívójeleket is jelzi, még akkor is, ha a másfelé fordított antennával csak az egyik felet hallja. Így odafordíthatja az antennát, és megpróbálhatja valamelyiket megdolgozni. HF-en nem kerül a band mapbe, aki egy másik állomásnak válaszol. A választás helye: **Filtri › Skimmer: anche chi è in QSO** (Szűrők › Skimmer: a QSO-ban lévők is; 11. fejezet). Aki hív, annak **teli** rombusza és «CQ» felirata van; aki összeköttetésben van, annak **üres** rombusza és «in QSO» (QSO-ban) felirata (nem mindig tudni, hogy a kettő közül ki ad éppen: az «IK1ABC 599012» szöveget IK1ABC ellenállomása mondja). Minden hívójel **ellenőrzésre** kerül: ha ismert (MASTER.SCP, lokátor-adatbázisok, napló, band map, ON4KST chat), azonnal bekerül; ha ismeretlen, csak akkor, ha kétszer lett olvasva vagy CQ-t hív, és addig viseli a «?» jelet, amíg több mint egy perccel később újra nem halljuk. Egy már ellenőrzött állomás ugyanazon a frekvencián vett hibás másolatait a program eldobja. A közvetlenül utána adott lokátor mellé kerül (SKM JN45). A skimmer spotjai előtt **világoskék rombusz** (teli vagy üres) áll, jobbra «SKM» a sebességgel; a panadapterben a feliratnak szaggatott kerete van, az oldalsó oszlopban pedig SKM jelölése. A frekvencia a vivő valódi frekvenciája (transzverterekkel is). A **/B**-re végződő hívójelek **jeladók**, és azok a jeladószegmensekben (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz) lévő összes dekódolás is: **borostyánszínnel**, dőlten, «beacon» felirattal; nem újak és nem szorzók, a Ctrl+Fel/Le átugorja őket, a kattintás pedig csak odaviszi a rádiót meghallgatni őket, hívójel nélkül a mezőben. Ugyanez érvényes a clusterről érkező jeladókra: a /B, a szegmens vagy a megjegyzésben lévő «beacon» szó alapján ismerhetők fel. Ha ki van kapcsolva, **magától bekapcsol**, amikor a spektrumban CW jelek látszanak (a beállításokban **CW-skimmer magától**); ha kézzel kikapcsolja, a következő indításig kikapcsolva marad. A panadapter sávjában lévő **Skimmer CW** mező be- vagy kikapcsolja (mellette: nyitott csatornák és talált hívójelek); az **Impostazioni › Radio, keyer e audio… › Panadapter** (Beállítások › Rádió, billentyűző és hang… › Panadapter) helyen a **csatornák** száma és a **minimális SNR** is beállítható (alapból 10 dB, kb. 100 Hz-es csatornában mérve). A dekódolás jól bírja a 500 Hz-ben kb. 6 dB-lel a zaj fölötti jeleket; alatta, vagy erős QSB és szabálytalan kézi billentyűzés mellett, karaktereket veszíthet vagy téveszthet: a band mapben «?»-lel jelölt hívójel talán hibás (nincs a MASTER.SCP-ben, de egy hasonló igen).

**Hangok SSB-ben.** Nyitott panadapterrel, azokban a versenyekben, amelyekben van SSB, a program a spektrumból felismeri, hol beszél valaki, a hang meghallgatása nélkül, és **SSB?** jelet tesz a band mapre azon a frekvencián. Ha a foglalt sáv eléri az 1500 Hz-et, a frekvencia SSB-hez lesz rendelve: a jel **SSB** lesz, mellette a szélességgel, a spektrumban pedig látszik a foglalt szakasz. Egy kattintás (vagy Ctrl+Fel/Le) oda állítja a rádiót, anélkül hogy bármit írna a mezőbe. A jel nem mondja meg, ki az. Egy S&P-ben már megdolgozott és fél óránál nem régebben látott állomástól 500 Hz-en belül szürke lesz, «talán IK2ABC»: a Ctrl+Fel/Le átugorja, egy kattintás mégis odaviszi, mert lehet, hogy másvalaki. A szürke jelölés a **Szűrők** menüben kapcsolható ki. Az utolsó hang után 20 másodperccel eltűnik, és visszatér, ha valaki újra megszólal. Itt kapcsolható ki: **Szűrők › A panadapteren látott hangok jelzése (SSB?)**; a másodpercek itt módosíthatók: **Beállítások › Hálózat… › Band map**. Körülbelül 6–10 dB-lel a zaj feletti jelek és legalább 12 kHz széles spektrum szükséges; a frekvencia körülbelül 100–200 Hz-en belül pontos. A VHF modul panadapteréről is működik.

**RTTY skimmer.** Ugyanazzal a négy forrással, azokban a versenyekben, amelyekben van RTTY, megkeresi a 170 Hz-es hangpárokat, és egyszerre legfeljebb 8 állomást dekódol 45,45 Bd sebességgel. A hívójelek ugyanazokkal a szabályokkal kerülnek a band mapbe, mint a CW skimmernél, «RTTY» megjegyzéssel. A spot frekvenciája a **mark** frekvenciája: egy kattintással a rádió a megfelelő helyre áll FSK-ban és LSB-n adott AFSK-ban is. Külön kapcsolható be és ki a **Skimmer RTTY** mezővel, a panadapter sávjában vagy a beállításokban.

**A rádió spektruma Kenwood és Yaesu rádióval.** A «Spettro della radio» (A rádió spektruma) forrással a panadapter ezeknél a modelleknél is mutatja a rádió spektrumképét. A CAT ugyanúgy működik, mint eddig.

- **Kenwood TS-890S és TS-990S hálózaton**: elég a LAN-kapcsolat. Ez a leggyorsabb út.
- **Kenwood TS-890S és TS-990S USB-n**: porta condivisa (ponte interno) (közös port, belső híd) és 115200 baud kell, a rádióban és a beállításokban is. A TS-890S kb. egy sort küld másodpercenként: a sáv figyeléséhez elég, a skimmerhez nem. A rádión a spektrumkijelzésnek bekapcsolva kell lennie; a TS-890S-en kapcsolja ki az EXPAND funkciót.
- **Yaesu FT-710**: a spektrum ugyanazon az USB-kábelen jön ki, de kellenek hozzá az FTDI **D2XX** és **LibFT4222** könyvtárai. Az FTDI webhelyéről töltheti le őket (a YA-CONTEST nem tartalmazza), a mappát pedig a **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: FTDI-könyvtárak) mezőbe írja be. A rádióban állítsa az **SCU-LAN10** menüpontot ON-ra (OPERATION SETTING › GENERAL), kapcsolja ki, majd be a rádiót, utána húzza ki és dugja vissza az USB-kábelt. Kb. 11 sor érkezik másodpercenként.
- **Yaesu FTDX10 és FTDX101**: az USB-kábelen nem jön ki a spektrum. Adapter kell a hátsó ACC csatlakozóra, például az MM5AGM Yaesu_ACC_Spectrum projektjében szereplő. A portját a **Yaesu: porta dell'adattatore** (Yaesu: az adapter portja) mezőben válassza ki: ez nem azonos a CAT portjával. 25 sor érkezik másodpercenként; az FTDX101-nél a Main vevő látszik.
- **Yaesu FTX-1 és FT-991**, **Kenwood TS-590**: nem küldik a spektrumot a PC-re. Az SCU-LAN10 hálózati egységet a program nem kezeli.

> ⚠ Figyelem: ezeket a forrásokat szimulált rádiókkal, Yaesu esetében valódi rádiókról készült felvételekkel próbálták ki, csatlakoztatott rádióval még nem. Ellenőrizze, hogy egy ismert frekvenciájú jel a megfelelő helyen jelenik-e meg.

**CW skimmer a spektrumképből (béta).** Azokhoz a rádiókhoz, amelyek mutatják a spektrumot, de nem engedik meghallgatni, mint az IC-7300. SDR nélkül, a spektrumkép soraiból olvassa a CW-t: Icom USB-n érkező spektrumképpel (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), hálózati Icom, IP-TRX-CTRL vagy a fent felsorolt Kenwood és Yaesu rádiók. Válassza a «Spettro della radio» (A rádió spektruma) forrást: a skimmer magától bekapcsol, ha a spektrum 3 kHz-nél szélesebb, és a **Skimmer CW dallo scopio (beta)** (CW skimmer a spektrumképből) mezővel kapcsolható ki. Icom rádióknál USB-n kell hozzá a «Porta condivisa (ponte interno)» (közös port, belső híd), 115200 baud, a rádióban pedig a **CI-V USB Port** «Unlink from [REMOTE]» állása. DeepCW-vel a legnagyobb olvasható sebesség kb. percenként egy szó minden másodpercenkénti sor után (25 sorral kb. percenként 25 szó); a klasszikus dekóderrel, amely Windows 7 alatt az egyetlen, kb. ennek a fele. A mező mellett látható, hány sor érkezik másodpercenként, és mekkora a legnagyobb sebesség.

**SDR sulla presa IF della radio** (SDR a rádió IF-aljzatán). Egyes rádióknak van IF-kimenete SDR számára: az Elecraft K3-nak 8215 kHz-en. Forrásnak válassza az SDRplayt vagy az ExtIO-t, jelölje be az **SDR sulla presa IF della radio** mezőt, és írja be a frekvenciát az **IF della radio (kHz)** (A rádió IF-je, kHz) mezőbe. Az SDR akkor is az IF-en marad, amikor QSY-zik: a valódi frekvenciákat a program számítja ki. A spektrumra kattintva a rádió a megfelelő különbséggel hangolódik el, és a skimmerek spotjai az állomások valódi adási frekvenciáját mutatják.

- **Verso dello spettro sulla IF** (A spektrum iránya az IF-en): ha a rádiónál magasabban lévő állomás alatta látszik, válassza az ellenkező irányt;
- **Tara qui** (Kalibrálás itt): a rádió az üzemmódtól és a szűrőtől függően kissé eltolja az IF-et. Hangoljon pontosan egy erős állomásra (SSB-ben és RTTY-ben egy vivőre, zéró lebegésig), és nyomja meg a **Tara qui** gombot a panadapter sávjában: a program megméri az eltérést, és elmenti az adott üzemmódhoz. A korrekciók a beállításokban kézzel is beírhatók.

**Az Icom rádiók 12 kHz-es IF-je (béta).** Az IC-7300, IC-7300MK2, IC-705 és IC-9700 a hang helyett 12 kHz-es IF-et küldhet az USB-kábelen. Az «IF 12 kHz di una Icom sul cavo USB» (Egy Icom 12 kHz-es IF-je az USB-kábelen) forrással a rádió körüli kb. 10 kHz látható és dekódolható. Ez a kimenet a szűrő után van, amely CW-ben keskeny: ezért a rádió **AM**-ben vesz, és minden üzenetnél visszavált **CW**-re, majd újra AM-re. Az üzenet ezért kis késéssel indul. A CW a PC fejhallgatójából hallható, nem a rádióból. A CW-ből kilépve vagy a panadaptert bezárva a rádió visszaáll az eredeti állapotába.

**Az IF az üzemmóddal kapcsol be és ki.** CW-re váltáskor a program kiolvassa a rádióból, hogy az USB-kimenet már IF-en van-e, és csak szükség esetén változtatja meg. CW-ből kilépve visszaállítja hangra (AF), és ellenőrzi, hogy a rádió megtette-e. CW-be visszatérve az IF magától újra bekapcsol. Ha a program rosszul záródott be, és a rádió AM-ben maradt, a következő indításkor visszateszi CW-be, és jelzi. Az **Icom IF 12 kHz: anche in RTTY (beta)** beállítással mindez RTTY-re is érvényes.

**Ki hív splitben.** HF-en, RUN-ban és bekapcsolt splittel a panadapter **Elenco** oszlopa mutatja, ki hív téged: hívójel, frekvencia és erősség. Elöl a szorzók és az újak; a már megdolgozottak szürkék, a végén. Kattintásra ott hallgatsz, és a hívójel a mezőbe kerül; az adás a helyén marad. A skimmernek bekapcsolva kell lennie.

**A rádió hangja.** Csak a szűrő kb. 3 kHz-ét mutatja. Ez a tartalék megoldás, ha minden más hiányzik; itt a hangalapú skimmer dolgozik (7. fejezet).

**Ha a kiválasztott forrás hiányzik vagy leáll**, a panadapter magától a tartalékra vált. Amikor a forrás visszatér, a program jelzi, és leállítja a panadaptert: nyomja meg a **Riapri con…** (Újranyitás ezzel…) gombot a sávban, amikor Önnek megfelel.

> ⚠ Figyelem: az IF-aljzatot és a 12 kHz-es IF-et csak szimulált jelekkel és rádiókkal próbáltuk ki. Az első próbánál ellenőrizze, hogy egy ismert frekvenciájú állomás a megfelelő helyre kerül-e.

Az ablak bezárásakor az SDR kikapcsol, ha nincs rá szükség a CW-hez.

### IC-7610: I/Q az USB 3 portról a panadapterhez és a skimmerhez

Az IC-7610 hátoldalán van egy **USB 3** aljzat, amely a vevő I/Q-ját adja: másodpercenként 1,92 millió minta, azaz kb. **±960 kHz** a rádió frekvenciája körül. A YA-CONTEST egy SDRplay helyett ezt is használhatja a **panadapter**, valamint a **CW és RTTY skimmer** forrásaként: ugyanaz a spektrum, vízesés, spotfeliratok, kattintás = QSY, jobb gomb = split, nagyítás. HF-en szinte egy egész sáv látszik; URH-n, ha a rádió egy transzverter KF-jén van, a skála a valódi frekvenciákat mutatja (144 MHz, nem 28 MHz) a rádió transzverterének köszönhetően (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Beállítások › Rádió, billentyűző és hang… › Transzverter › Sávtáblázat…)). Az IC-7610-zel a skimmerek a rádió frekvenciája körüli kb. ±200 kHz-en működnek (az I/Q-juk 480 kS/s-ra csökken, hogy ne terhelje a PC-t). A diversity CW-csatorna továbbra is csak SDRplay-jel megy.

**Mi kell hozzá.**

- Az **FTDI D3XX meghajtó** (az IC-7610 USB 3 aljzata egy FTDI FT60x chip, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). A felhasználó telepíti az FTDI oldaláról («D3XX drivers» oldal): Windowson FTD3XX.dll, Linuxon libftd3xx.so, macOS-en libftd3xx.dylib. **Nincs benne a YA-CONTEST-ben**, és a program csak akkor tölti be, ha megvan; nélküle az IC-7610 panadapter jelzi, hogy hiányzik, a program többi része pedig a szokásos módon működik. Az Icom a meghajtót a HDSDR-hez készült I/Q csomagjában is terjeszti (a telepített verzióval ellenőrizendő).
- Egy **jó USB 3 kábel**, **közvetlenül** a PC-hez csatlakoztatva, hub nélkül. Ha az eszköz egy idő után eltűnik, csatlakoztassa újra a kábelt, vagy kapcsolja ki és be a rádiót.
- A rádió CAT-ja a szokásos módon csatlakoztatva (USB 2, LAN vagy COM): a spektrum közepe a CAT-on olvasott frekvencia.
- Más program (HDSDR vagy hasonló) nem tarthatja nyitva egyidejűleg az I/Q portot.

**Beállítások** (**Impostazioni › Radio, keyer e audio… › Panadapter** (Beállítások › Rádió, billentyűző és hang… › Panadapter)):

- **Sorgente I/Q** (I/Q forrás): válassza az **IC-7610 (USB 3 I/Q)** lehetőséget;
- **IC-7610: libreria D3XX** (IC-7610: D3XX könyvtár): üres = a könyvtárat a szabványos útvonalakon keresi; egyébként a fájl (pl. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) vagy az azt tartalmazó mappa. Mellette olvasható, hogy a könyvtár megvan-e;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: középeltolás (Hz)) és **IC-7610: spettro invertito** (IC-7610: fordított spektrum): lásd lent.

A panadapter megnyitásakor a YA-CONTEST megnyitja az USB 3 aljzatot, bekapcsolja a rádió I/Q kimenetét (CI-V parancs 1A 0B 01), és bezáráskor mindig kikapcsolja (1A 0B 00), a programból való kilépéskor is. Ha a rádió nincs ott vagy a kábel kilazul, a panadapter kiírja, és 3 másodpercenként magától újrapróbálja. Amikor a rádió frekvenciát vált, a spektrum közepe követi, a vízesés pedig oldalra csúszik ahelyett, hogy elölről kezdené.

**Az első rádiós próbánál ellenőrizendő.** Két dolgot nem lehetett IC-7610 nélkül kipróbálni:

1. **Hol van a közép.** A YA-CONTEST az I/Q közepének a rádió CAT-on olvasott frekvenciáját tekinti (VFO MAIN). Hangoljon egy ismert jelre (jeladó, kalibrátorvivő, nullázott CW-állomás), és nézze meg, hogy a rádió narancssárga vonala a jelre esik-e. Ha a jel állandó mértékkel eltolva látszik, írja a különbséget a **spostamento del centro (Hz)** (középeltolás (Hz)) mezőbe (pozitív, ha az I/Q közepe a rádió frekvenciája fölött van). Azt is ellenőrizze, hogy az I/Q a MAIN vagy a SUB vevőt követi-e, és a rádió által mutatott frekvenciát (például CW-ben vagy RIT-tel); ha a SUB-ot követi, a munkafrekvenciát tartsa a MAIN-en.
2. **Fordított spektrum.** Emelje meg néhány kHz-cel a rádió frekvenciáját: a spektrumon a jeleknek balra kell elmozdulniuk. Vagy állítsa a rádiót néhány kHz-cel egy ismert jel alá: a narancssárga vonaltól jobbra kell megjelennie. Ha fordítva van, jelölje be a **spettro invertito** (fordított spektrum) mezőt.

**Linux: jogosultságok az USB-eszközön.** Jogosultságok nélkül az IC-7610 megjelenik, de nem nyílik meg (a panadapter jelzi). Rendszergazdaként hozza létre a `/etc/udev/rules.d/60-ic7610.rules` fájlt egy sorral, amely a felhasználója csoportjának ad hozzáférést, nem mindenkinek (nincs `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Ezután `sudo udevadm control --reload-rules && sudo udevadm trigger`, ellenőrizze, hogy benne van-e a csoportban (`groups`; ha nincs: `sudo usermod -aG plugdev $USER` és új bejelentkezés), majd csatlakoztassa újra a kábelt. A `plugdev` helyett használhat egy külön csoportot is, amelynek csak az Ön felhasználója a tagja.

> ℹ Megjegyzés: Az USB 3 aljzat protokollja (CI-V parancsok a 0x02 csövön, válaszok a 0x82-n, 16 bites I/Q a 0x84-en) az, amelyet Christoph Berg DF7CB ic7610ftdi projektje dokumentál (MIT licenc). Ha a környezetben YA_FAKE_IC7610=1 van megadva, az IC-7610 panadapter szimulált rádiót használ, így a felület rádió nélkül is kipróbálható.

### Transzverter

**Impostazioni › Radio, keyer e audio… › Transverter** (Beállítások › Rádió, billentyűző és hang… › Transzverter):

- **Tabella per banda…** (Sávtáblázat…): megadja, mely sávokon dolgozik a rádió transzverterrel, és milyen oszcillátorral (lásd lent). A rádió a középfrekvencián dolgozik (pl. 28 MHz), és a transzverter viszi a sávba (pl. 144 MHz 116 MHz-es oszcillátorral). A program a valódi frekvenciát mutatja, naplózza és küldi a clusterbe; amikor frekvenciát vált (sávtérkép, hívójelmező, makrók), a rádió a helyes középfrekvenciát kapja.
- **SDR sulla IF della radio** (SDR a rádió KF-jén) (alapértelmezés szerint bekapcsolva): a rádió transzverterének középfrekvenciájára kötött SDR ugyanazt a kivonást végzi, RF − oszcillátor: 144,350 MHz és 116 MHz-es oszcillátor esetén az SDR 28,350 MHz-re áll, nem 144,350-re.
- **Sull'SDR** (Az SDR-en): saját transzvertere mögött vevő SDR (elsőbbsége van a fenti jelölőnégyzettel szemben).
- **Oscillatore sopra** (Oszcillátor felül): olyan transzverterekhez, amelyeknél a valódi frekvencia oszcillátor mínusz KF. A sávtáblázatban ez a **sopra** (felül) jelölőnégyzet.

### Sávtáblázat: transzverter, erősítő és PTT

Az **Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Beállítások › Rádió, billentyűző és hang… › Transzverter › Sávtáblázat…) minden sávhoz egy sort tartalmaz. Sávváltáskor magától a megfelelő sor érvényes. Amelyik sávhoz nem nyúl, az a szokásos módon működik: közvetlen rádió, az erősítő és a PTT-idők az általános beállítás szerint.

| Oszlop | Mit csinál |
|---|---|
| Radio (Rádió) | közvetlen, vagy transzverterrel |
| Oscillatore (MHz) (Oszcillátor, MHz) | az adott sáv transzverterének oszcillátora (pl. 116 a 144 MHz-hez 28 MHz-ről) |
| sopra (felül) | az oszcillátor felül van: a valódi frekvencia oszcillátor mínusz KF |
| ampli (erősítő) | kikapcsolva = azon a sávon az erősítő nem dolgozik |
| W max (max. W) | a rádió legnagyobb teljesítménye: emlékeztető, amikor a programból vagy a rádió előlapjáról a sávra ér, valamint csatlakozáskor. A program nem szabályozza |
| ritardo PTT (ms), coda PTT (ms) (PTT-késleltetés, PTT-utótartás, ms) | üres = az általános értékek |
| preampl. sul palo (árboc-előerősítő) | a PTT a jel előtt legalább a **Ritardo minimo col preamplificatore** (Legkisebb késleltetés előerősítővel) idejéig zárva van |

A **Ritardo minimo col preamplificatore** (Legkisebb késleltetés előerősítővel) ugyanennek az ablaknak a tetején van: alapértelmezés 200 ms, 50 és 1000 között állítható. CW-re, beszédre, RTTY-re és digitális üzemmódokra érvényes. Ha azzal az oszcillátorral a rádiónak lehetetlen frekvenciára kellene mennie, a program ezt jelzi, nem ad, és semmit sem módosít: a frekvencia, az üzemmód és a hívójel a korábbi marad. A spotokra, a skedekre és a «Da finire» (Befejezendő) QSO-kra is érvényes.

**Két sáv azonos középfrekvenciával** (például 432 a 404-es és 1296 az 1268-as oszcillátorral, mindkettő 28 MHz-ről): egyikről a másikra váltva a rádió nem mozdul, de az erősítő és az SO2R-eszköz a valódi sávot követi. Ha az erősítőnek STBY-ba kell mennie, az SO2R-eszközzel vezérelt antennák és transzverterek csak a megerősítés után váltanak. Ha a megerősítés nem érkezik meg, ez olvasható: «Az erősítő nem erősíti meg az STBY-t: az antennák és a transzverter (SO2R) az előző sávon maradnak. Ne adjon».

### Jeladók (beaconök)

**Impostazioni › Radio, keyer e audio…** (Beállítások › Rádió, billentyűző és hang…) ablakban a **Beacon** (Jeladó) jelölőnégyzet (alapértelmezés szerint bekapcsolva) letiltja az adást a jeladók szakaszaiban: 144,400–144,500, 432,400–432,490 és 1296,800–1296,994 MHz (valódi frekvencia, transzverterrel is). Oda lehet menni hallgatózni, hogy ellenőrizze a frekvenciát; ha adni próbál (makrók, CW, beszéd, TUNE), figyelmeztetés jelenik meg, és a rádió nem megy adásba.

### PTT és késleltetések

| PTT | Hogyan |
|---|---|
| cat | CAT-parancs a rádiónak |
| dtr / rts | a **Porta PTT** (PTT-port) vonala; üres = a CW portja, ha a CW DTR/RTS-en van (pl. DTR = CW, RTS = PTT), egyébként a CAT portja |
| vox | a program nem küld parancsot |

| Késleltetés | Alapértelmezés | Mit csinál |
|---|---|---|
| Ritardo PTT → CW (PTT → CW késleltetés) | 50 ms | várakozás a PTT és az első CW-jel között (rádió és az erősítő relé) |
| Ritardo PTT → RTTY (PTT → RTTY késleltetés) | 150 ms | mark-hang (AFSK) vagy a markon bekapcsolt PTT (FSK) az első karakter előtt |
| Ritardo PTT → voce (PTT → hang késleltetés) | 100 ms | a makróablakban; az a rész számít, amelyet a PTT még nem várt ki |
| Coda del PTT (PTT-utánfutás) | 30 ms | a PTT az üzenet vége után bekapcsolva marad |

A késleltetés és az utótartás sávonként módosítható a **Tabella per banda…** (Sávtáblázat…) ablakban; ahol árboc-előerősítő van, a késleltetés nem megy a kiválasztott legkisebb érték alá.

**A PTT nem engedett el.** Az USB-kábelbe jutó rádiófrekvencia, vagy az adás közben megszakadó CAT adásban hagyhatja a rádiót. Ha a program vételre váltást kér, és nem kap megerősítést, a frekvencia mellett pirossal megjelenik: **«A PTT nem engedett el: ellenőrizze a rádiót»**, és a parancs másodpercenként megismétlődik, amíg a rádió nem válaszol; az **Esc** azonnal újrapróbálja. A felirat magától eltűnik. Ha gyakran előfordul, tegyen ferriteket a kábelekre.

**Leghosszabb adásidő** (alapértelmezés 120 másodperc, 15. fejezet): ha egy üzenet vagy a program által vezérelt PTT ennél tovább marad adásban, az adás leáll, az automatikus CQ is; 10 másodperccel előtte figyelmeztetés érkezik. A számlálás minden üzenetnél és minden élőben beírt karakternél újraindul. A mikrofonhoz és a rádió billentyűjéhez nem nyúl.

**Őrfolyamat.** A programmal együtt elindul egy második, ablak nélküli YA-CONTEST-folyamat. Ha a program adás közben összeomlik vagy kényszerítve bezárják, az őrfolyamat azonnal vételre állítja vissza a rádiót; ha a program lefagy, ezt 5 másodperc után teszi meg. Vételben nem csinál semmit, és a programmal együtt bezárul. Soros portnál és teljesen lefagyott programnál csak azután tud beavatkozni, hogy Ön a Feladatkezelőből bezárta a programot. IP-TRX-CTRL esetén erről a szerver gondoskodik.

> ⚠ Figyelem: Ezeket a védelmeket valódi rádiókkal nem próbáltuk ki, és tehetetlenek, ha a rádió már nem hallgat a PC-re: tartsa kéznél a rádió vagy az erősítő kapcsolóját.

### TUNE

A **TUNE** gomb a **TUNE (secondi)** (TUNE, másodperc; alapértelmezés 5, 1-től 60-ig) ideig vivőt ad. A TUNE újbóli megnyomása vagy az Esc leállítja. Üzenet közben a TUNE nem indul el; a TUNE alatt megnyomott DTR/RTS-es CW-makró a végén indul.

| Üzemmód | Mit ad |
|---|---|
| CW, SSB | a rádió CW-re vált lenyomott billentyűvel; audio billentyűzővel folyamatos hang a CW-hangmagasságon, a rádió SSB-ben marad |
| csak CAT-os CW | állandó vivő RTTY-ben, a markon, PTT-vel |
| RTTY | AFSK-ban csak a mark-hang; FSK-ban bekapcsolt PTT, a vonal nyugalmi állapotban a markon |

A hangolás végén a rádió visszatér az előző üzemmódba.

### Erősítők

A rádióablak **Amplificatore** (Erősítő) szakasza:

| Modell | Csatlakozás |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM S sorozat (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, vagy hálózat |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, vagy hálózat |
| FlexRadio PowerGenius XL | hálózat |

Az állapot az alsó sávban jelenik meg: OPER/STBY/TX, sáv, teljesítmény, állóhullám-arány, hőmérséklet és esetleges hiba (⚠ jellel, riasztási színnel). **Kattintás** az állapotra: OPER/STBY. **Ctrl+kattintás**: a riasztások törlése. A **Banda automatica** (Automatikus sáv) beállítással az erősítő követi a rádió sávját, adás közben soha. SPE Expert esetén a **jobb gomb** megnyitja a paneljét.

**Pannello SPE Expert** (SPE Expert panel) (Impostazioni › Pannello SPE Expert…, Beállítások › SPE Expert panel…): OPER, STBY, TUNE, antenna, bemenet, L/M/H teljesítmény, a kijelző világítása, kikapcsolás, valamint a műszerek: teljesítmény, az antenna és az ATU előtti pont állóhullám-aránya, feszültség, áram, hőmérsékletek. Adás közben csak az STBY és a világítás működik; a TUNE csak STBY-ban. Ha az erősítőn nem látszik egy gombnyomás hatása, a program jelzi, és nem ismétli meg: nézze meg a kijelzőt. A Taurus 1.0K-nál csak az OPER/STBY, a világítás és a műszerek érhetők el. Kikapcsolható az Amplificatore (Erősítő) szakasz **Pannello SPE Expert** (SPE Expert panel) beállításával.

Az **Accendi…** (Bekapcsolás…) megerősítés után a PC-ről kapcsolja be az Expertet, kizárólag USB-kábellel. Hálózaton nem, RS-232-n sem, és az Expert 1K-FA-nál, valamint a Taurus 1.0K-nál sem.

> ⚠ Figyelem: A PC-ről való bekapcsolást valódi erősítőn még soha nem próbáltuk.

> ⚠ Figyelem: Az erősítőprotokollokat a hivatalos dokumentáció alapján épített szimulátorokkal próbálták ki, nem valódi erősítővel. Részletek: `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Az erősítő sávjai

Az erősítő csak az **engedélyezett** sávokon dolgozik: azokon, amelyeket a modell lefed, kivéve azokat, amelyeket kizár itt: **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Beállítások › Rádió, billentyűző és hang… › Erősítő › Az erősítőből kizárt sávok) (például a 6 m antenna nélkül, vagy a 60 m, ha ott nem akarja az erősítőt: az Italabon a 60 m a 40 m-es szűrőn megy át, és ez az Ön döntése). Az a sáv is ki van zárva, amelynél a **Tabella per banda…** (Sávtáblázat…) ablakban az **ampli** (erősítő) nincs bejelölve.

| Modell | Lefedett sávok |
|---|---|
| ACOM S sorozat, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, a 60 m-rel együtt |
| ACOM 2000A | 160–10 m, 60 és 6 m nélkül |
| PowerGenius XL | 160–6 m, 60 m nélkül |

Ha a rádió nem engedélyezett sávra megy, a **Fuori dalle bande ammesse** (Az engedélyezett sávokon kívül) beállítás szerint:

- **STBY automatico** (Automatikus STBY) (alapértelmezés): az erősítő STBY-ba megy, és nélküle ad; arra a sávra semmilyen sávparancs nem megy. A program minden adása előtt (CW, RTTY, hang, CW-billentyűzet) a program megvárja, hogy az erősítő visszaigazolja az STBY-t: ha egy másodpercen belül nem igazolja vissza, nem ad. Engedélyezett sávon is vár legfeljebb egy másodpercet, hogy az erősítő visszaigazolja a sávot: ha nem igazolja vissza, STBY-ba teszi, és csak a rádióval ad.
- **Blocca la trasmissione del programma** (A program adásának tiltása): nincs PTT, amíg vissza nem tér egy engedélyezett sávra.
- **Solo avviso** (Csak figyelmeztetés).

A **Rimetti OPER** (OPER visszaállítása) beállítással az erősítő engedélyezett sávra visszatérve magától visszamegy OPER-be, de csak ha az STBY-t a program állította be, riasztás nélkül, és miután az erősítő visszaigazolta a helyes sávot. Adás közben soha nincs sáv-, STBY- vagy OPER-parancs. Az adás közben kért sávváltás vagy STBY a vételre való visszatéréskor azonnal végrehajtódik.

A verseny sávjai **soha nem tiltják** le az erősítőt: versenyen kívül diplomákért is forgalmazunk, a WARC- és a 60 m-es sávval együtt. Az **Avvisa quando la banda non è del contest aperto** (Figyelmeztetés, ha a sáv nem a megnyitott versenyé) beállítással csak figyelmeztetés jelenik meg.

> ⚠ Figyelem: A program csak a rajta keresztül menő adásokat ellenőrzi. A lábkapcsolós PTT, a VOX vagy a rádióhoz csatlakoztatott billentyű, valamint a rádiót maguktól követő erősítők (CAT, BCD, Flex) kikerülik az ellenőrzést: a program csak STBY-ba tudja tenni az erősítőt. Sávváltás után várja meg, amíg az STBY felirat megjelenik, és csak azután nyomja meg a PTT-t. Biztos tiltáshoz hardver kell (például a KPA500 és a KPA1500 INHIBIT vonala).

#### ACOM 2000A: bemelegedés, nagyfeszültség és «nem válaszol»

Bekapcsoláskor a 2000A csövei **2 és fél percig** melegednek (ACOM kézikönyv, 4.1. pont; kevesebb, ha kikapcsolás után egy percen belül kapcsolja vissza). Ezalatt az erősítő STBY-ban marad, és csak a rádióval lehet adni.

- Az alsó sávban megjelenik a **RISCALDAMENTO 2:13** (bemelegedés) visszaszámlálással. A visszaszámlálás az erősítő «bekapcsolás megtörtént» üzenetétől vagy a program által küldött bekapcsoló impulzustól indul.
- Az **OPER tiltva marad**, amíg az erősítő meg nem erősíti a nagyfeszültséget: «HV ON» üzenet, átváltás OPERATE-be, vagy 1000 V fölötti mért nagyfeszültség. Ha a visszaszámlálás megerősítés nélkül nullára ér, a sáv **RISCALDAMENTO: attesa alta tensione** (bemelegedés: várakozás a nagyfeszültségre) feliratot mutat, és az OPER tiltva marad. Az OPER-re kattintás megmutatja az okot.
- Ha a program egy már bekapcsolt 2000A-hoz csatlakozik, a nagyfeszültség néhány másodperc alatt megérkezik a mérésekből (a «pl» pár a soros mérésekben). Amíg nem érkezik meg, a sáv **HV non confermata** (HV nincs megerősítve) feliratot mutat.
- Kikapcsolás után (parancs vagy a távvezérlő gombja) megjelenik a **RAFFREDDAMENTO** (hűtés) az eltelt percekkel: a ventilátorok addig forognak, amíg az erősítő magától ki nem kapcsol.

**Amplificatore non risponde: è acceso?** (Az erősítő nem válaszol: be van kapcsolva?) Ha az erősítő (ACOM S vagy 2000A) 5 másodpercig semmit sem küld, megjelenik ez a figyelmeztetés. Ha a program be tudja kapcsolni (DTR/RTS vonalak, alapértelmezés szerint mindkettő), a figyelmeztetésen van egy **Accendi** (Bekapcsolás) gomb: impulzust küld a port DTR/RTS vonalain (3 másodperc a 2000A-nak, 1 az S-eknek). A 2000A protokolljában nincs bekapcsoló parancs: kell egy kábel, amely a DTR/RTS-t a bekapcsoló bemenetre vezeti. Amíg az erősítő hallgat, az erősítő **állapotára kattintás** is bekapcsolja az OPER/STBY helyett. Parancsra történt kikapcsolás után a figyelmeztetés nem jelenik meg, de a bekapcsoló kattintás megmarad.

**A 2000A hibaüzenetei.** Az erősítő a hibákat számként (Exx) és paraméterként küldi. Sem a protokoll, sem a hivatalos kézikönyv nem mondja meg, melyik számhoz milyen szöveg tartozik, ezért a sáv ezt mutatja: «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Exx hiba (yy paraméter): az üzenet az ACOM távvezérlő kijelzőjén van). A valódi szöveg a kijelzőn van. Alább az ACOM 2000A kézikönyv (2020. július) 8-1. táblázatának üzenetei, fordítással és a javasolt teendővel. A V1–V4 figyelmeztetéseknek (vegye le a vezérlést, túl nagy vezérlés, elveszett felhasználói adatok, akkumulátor-figyelmeztetés) már megvan a nevük.

| Üzenet a kijelzőn | Magyarul | Teendő |
|---|---|---|
| ADC - OVERFLOW | A/D átalakító túlvezérelve | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | az antennavezérlő egység hibája | ellenőrizze a kábelt az INTERFACE aljzat és az antennaegység között |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | az antennarelé zárva (vagy nyitva), amikor nem kellene | CTR |
| ARC FAULT | átütés (ív) | próbálja újra; ellenőrizze a kábelt, a kapcsolót, az antennát és a földelést (laza érintkezők, szigetelés) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | automatikus védelem: vezérlés levéve | a vezérlést nem vették le 10 s-on belül a «REMOVE AND REDUCE DRIVE POWER» után |
| BAND SWITCH SYSTEM MALFUNCTION | a sávváltó hibája | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | hiba vagy túl alacsony előfeszültség | SP5; CTR |
| CAT CONNECTION FAULT | a CAT-kapcsolat hibája | ellenőrizze a CAT-kábelt és az erősítő és a rádió CAT-beállításait |
| COVER INTERLOCK OPEN | a fedél biztonsági kapcsolója nyitva | ellenőrizze a fedelet; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF rossz pillanatban | közeli adó által indukált teljesítmény? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | a vezérlés frekvenciája tartományon kívül | ellenőrizze a rádió frekvenciáját; SP5 |
| DRIVE POWER TOO HIGH | túl nagy vezérlés | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | túl nagy segédrács- / anódáram | RPA |
| FREQUENCY VIOLATION | nem engedélyezett frekvencia | a forgalmazónak engedélyeznie kell azt a sávot (licenc) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | az első / hátsó cső kilépő levegője túl meleg | a légbeömlők (hátul) és a kifúvó (a csövek fölött) legyenek szabadok; RPA |
| G1: EXCESSIVE GRID CURRENT | túl nagy vezérlőrácsáram | RPA |
| G2: CURRENT TOO HIGH | túl nagy segédrácsáram | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | a segédrács-áramkör hibája | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | túl magas / alacsony segédrácsfeszültség | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | fűtőáram / fűtőfeszültség határon kívül | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | a fűtés a várakozási idő kezdete előtt bekapcsolt | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | túl magas / alacsony nagyfeszültség | RETE |
| HV TOO LOW AT POWER ON | túl alacsony nagyfeszültség bekapcsoláskor | ellenőrizze a transzformátor bekötését (ACOM kézikönyv, 2.3. pont); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | segédrács- / vezérlőrács- / anódáram van jelen, amikor nullának kellene lennie | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | a bemeneti relé zárva, amikor nyitva kellene lennie | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | a LOAD / TUNE kondenzátor hibája | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | a tárolt adatok elvesztek: ellenőrizze az akkumulátort | ACOM kézikönyv, 8.2. pont |
| LOW BATTERY DATA IS IN DANGER | gyenge akkumulátor, az adatok veszélyben | ACOM kézikönyv, 8.2. pont |
| LOW AIRFLOW | elégtelen légáramlás | szabad légbeömlők; RPA |
| LOW GAIN | alacsony erősítés | RPA; ellenőrizze a kábelt a rádió kimenete és az erősítő bemenete között |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | mikroprocesszor-ütközés / QSK-hiba | SP5 (a QSK-nál CTR is) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | túl magas / alacsony motorfeszültség | RETE (túl alacsony: a transzformátort is ellenőrizze) |
| REFLECTED POWER TOO HIGH | túl nagy reflektált teljesítmény | ellenőrizze a kábelt, a kapcsolót, az antennát és a földelést; hangolja az antennát minimális SWR-re, vagy használjon tunert; próbáljon másik antennát; közeli adó által indukált RF? |
| REMOVE AND REDUCE DRIVE POWER | vegye le és csökkentse a vezérlést | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF az anódon / a rácson, amikor nullának kellene lennie | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | segédrácsfeszültség a várakozás vége előtt | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | belső tápfeszültség határon kívül | RETE |

Rövidítések: **SP5** = kapcsolja ki az erősítőt 5 percre, és próbálja újra; **RPA** = csökkentse a rádió vezérlését, és végezze el az AUTO TUNE-t; **RETE** = ellenőrizze a hálózati feszültséget, és hogy megfelel-e a feszültségválasztónak; **CTR** = ellenőrizze a rádiótól a KEY-IN bemenetig menő vezérlőkábelt.


### Forgatók

Egy–négy forgató, a **Beállítások › Antennaforgatók…** alatt. A korábbi verziókban beállított forgató magától az 1. forgató lesz. Forgatók nélkül a főablak olyan marad, mint eddig.

| Típus | Csatlakozás |
|---|---|
| YA-ROT ezen a PC-n | UDP-parancsok a 12000-es porton és visszajelzett pozíció a 12001-esen (a YA-ROT-ban be kell kapcsolni a «PstRotator» figyelést) |
| YA-ROT szerver a hálózaton | rotctld protokoll: 4533-as port az első forgatóhoz, 4534-es a másodikhoz… |
| Távoli állomás (IP-TRX-CTRL) | a szerver 1–4. forgatója, vagy mind együtt, a rádióéval azonos kapcsolaton (0.6.5-ös vagy újabb szerver) |
| Hamlib | a forgató Hamlib-modellje és a port |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | soros port |
| PstRotator | UDP-parancsok (alapértelmezés 127.0.0.1:12000) |
| N1MM-formátum | UDP, 12040-es port |

**Minden forgatóhoz**: név, szín (mutató és nyaláb a térképen), **kiszolgált sávok** (nincs jelölés = mind), a nyaláb szélessége, kétirányú antenna, a leolvasás korrekciója, **eltolás** az együttes forgatáshoz (180 = fordítva felszerelt antenna), eleváció (ha a forgatónak van). A **rámpa** lassan indítja és állítja meg a forgatót: a sebesség 50%-a, majd 75%, majd 100%, érkezés előtt pedig fordítva, szakaszonként választható másodpercekkel. Yaesu GS-232B-vel és rotctld-vel (YA-ROT server) működik: a többi vezérlőnek nincs sebességparancsa. A nyaláb a térképhez, a «nyalábon kívül» figyelmeztetéshez és az automatikus forgatáshoz kell; 50 MHz-től felfelé, nyitott VHF-modullal, a modulban sávonként beírt szélesség érvényes.

**Panel.** Egy sor a rádiósáv alatt: balra a vezérelt forgató (**Mind** = a használt sáv forgatói; sávváltáskor visszaáll a Mind értékre, és egyetlen antenna sem mozdul), a kézzel beírható fok (elevációval: `120/35`), **±°** (1, 2, 5 és 10 fokos lépések mindkét irányban: az egymás utáni kattintások összeadódnak), **→ DX**, **LP** (hosszú út), **⟲** és **⟳** (szabad forgatás) és **STOP**; utána forgatónként egy mező a szélrózsával, a helyzettel, a céllal és, ha több van, a saját **→ DX** és **STOP** gombbal. Ha egyetlen forgató sem szolgálja ki a használt sávot, a panel ezt jelzi. Az **Opciók** fülön kapcsolható ki. A **szabad forgatással** az antenna abba az irányba forog, amíg STOP-ot nem nyom, vagy a végállásig, illetve egy tiltott szektor széléig; olyan forgató kell, amely jelzi a helyzetét. 50 MHz-től felfelé a STOP mellett figyelmeztetés jelenik meg, ha a beírt állomás a nyalábon kívül van, vagy a VHF modul által javasolt irány: a **Forgat** oda viszi az antennát. Ha az opciókban be van kapcsolva az **Erős szél** (alapból ki van kapcsolva), a program negyedóránként beolvassa a szelet az Open-Meteótól, és a küszöb fölött javasolja az antenna szélirányba állítását; magától nem mozdítja. Ha a VHF-modul lehallgató köre azért áll meg, mert az antennát másképp forgatta el, megjelenik **A kör szünetel** felirat a **Folytatás** és a **Vissza ide: …°** gombbal: az antenna csak kattintásra mozdul.

| Billentyű | Mit csinál |
|---|---|
| Alt+L / Alt+Shift+L | a sáv forgatóit a hívójelmezőben lévő állomás felé fordítja / hosszú út |
| Ctrl+Shift+B | **minden forgatót leállít** |

**STOP** után a program csak akkor írja ki, hogy «fermo» (áll), amikor látja, hogy az antenna megállt. Ha a STOP nem érkezik meg, két percig ismétli, és jelzi; ha az antenna három STOP után is forog, áramtalanítsa a vezérlőt. Az EasyComm I-nek nincs STOP parancsa.

**Tiltott szektorok.** Soronként egyet kell beírni, fokban és az óramutató járása szerint, ha akarja, névvel: `120-150 tetto del vicino`. Ugyanabban a sorban egy második tartományt, vagy olyan nevet, amelyben két szám kötőjellel kapcsolódik (`casa 12-14`), a program visszautasít. A korábbi mód, nevek nélkül és pontosvesszővel (`300-20; 90-110`), továbbra is jó. Pirossal látszanak a rózsákon és a térképen (az **Opciók** fülön kikapcsolható), a lehallgató kör pedig átugorja a beléjük eső szakaszokat. A forgató nem megy oda, és közvetlen vezérlésnél olyan utat választ, amely nem halad át rajtuk; ha nincs ilyen, nem mozdul, és a program megmondja, melyik szektor akadályozza. YA-ROT, PstRotator, N1MM-formátum és távoli szerver esetén csak a cél ellenőrzése történik meg, mert az útról azok döntenek.

**Biztonság.** Ha a forgató parancsot kapott, de a helyzete 10 másodpercig nem változik, vagy több mint 120 másodperce forog, a program leállítja és figyelmeztet (**Elakadt forgató** és **Leghosszabb forgás**, 0 = ellenőrzés kikapcsolva). Olyan forgató kell hozzá, amely jelzi a helyzetét.

Biztonsági leállítás után az automatikus forgatás, a Hold és a lehallgató kör nem mozgatja többé azt a forgatót, amíg Ön először kézzel el nem forgatja; a STOP nem elég. A program emlékezteti: «Forgató …: biztonsági okból leállítva. Előbb próbálja kézzel forgatni».

Ha a rotor el sem indul, a parancs elveszhetett: a program figyelmeztetéssel kétszer megismétli, mielőtt leállítaná a rotort. A leállásig tartó teljes idő ugyanannyi marad.

> ℹ Fontos: A STOP és a program ellenőrzései nem helyettesítik a forgató végálláskapcsolóit.

**Automatikus forgatás** (**Opciók** fül): külön választható HF-re, 50 és 70 MHz-re, valamint 144 MHz-től felfelé a **soha**, **csak ha a nyalábon kívül** és **mindig** közül. HF-en alapból **soha**, és aki korábban bekapcsolta, annak 50 MHz-től felfelé megmarad. Ha a hívójelmezőben lévő állomás lokátora ismert (beírva, a call historyból vagy a KST chatből), 1,2 másodperc gépelés nélküli szünet után a forgató felé fordul; 3° alatti eltérésnél nem mozdul. Amíg CQ-t hív (RUN), magától sosem forog, egyetlen sávon sem: a «nyalábon kívül» jelenik meg a **Forgat** gombbal (HF-en csak akkor, ha azon a sávon az automatikus forgatás be van kapcsolva). Adás közben, kézzel lenyomott PTT-nél is, nem indul el. STOP vagy kézi parancs (fok, **→ DX**, szabad forgatás) után az antenna annál az állomásnál nem indul el újra magától, akkor sem, ha javítja a hívójelét: a panel kiírja: «… iránya 45°: a nyalábon kívül» a **Forgat** gombbal, az automatikus forgatás pedig a következő állomásnál folytatódik. A «Befejezendő» QSO-k közül visszavett állomásnál sem indul el. 50 MHz-től felfelé lokátor nélkül az irány ismeretlen marad. A Holdon keresztüli versenyeken magától sosem forog: ott a forgatók paneljén a **Hold** gomb van. Egy kattintásra az antenna követi a Holdat azimutban és, ha a forgatónak van, elevációban, 2°-onként mozdulva (a lépés és a legkisebb eleváció az opciókban van); ha a Hold alacsonyan van, megvárja, amíg feljebb kel. A STOP vagy bármely más forgatóparancs kikapcsolja a követést. A gomb azokon a versenyeken jelenik meg, amelyek nevében EME vagy MOON szerepel, mint az ARRL EME.

**Elfordulás és átfedés (overlap).** Az elfordulás kezdete és vége alapértelmezés szerint 0 és 360°. Egyes forgatók a teljes fordulaton túl is forognak, 450°-ig (pl. Yaesu G-450/G-800/G-1000 GS-232-vel, sok SPID): ha **Az elfordulás vége** 360 fölött van, a program a **legrövidebb utat** választja a jelenlegi helyzetből. Ha az antenna 400°-on áll (azaz 40°-on az átfedésben), és 30°-ot kér, a forgató 390°-ra megy ahelyett, hogy 370°-ot visszaforogna; 350°-ról 10° felé északon át megy, és 370°-on áll meg. A GS-232, SPID, EasyComm és Hamlib típusokra érvényes (ellenőrizze, hogy a modell elfogad-e 359°-nál többet). Az **Északon átfordul (végállás délen)** az északon áthaladó forgatókhoz való; az átfedésük délen van, és az **Átfedés délen** mezőbe kell beírni (SPID, EasyComm és Hamlib; a GS-232 nem). A vezetett ellenőrzés minden forgatóhoz megkérdezi a végállást, az átfedést és a szektorokat, és van benne **Próba: forgatás 10°-kal** gomb, amely csak kattintásra indul. A YA-ROT, a PstRotator és a távoli szerver maga kezeli az elfordulást.

### SO2R: OTRSP eszköz

A YA-CONTEST az **OTRSP** protokollal (K1XM Open Two Radio Switching Protocolja) vezérli az SO2R kapcsolókat: YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI és hasonlók. Beállítása: **Impostazioni › Radio, keyer e audio › SO2R** (Beállítások › Rádió, keyer és hang › SO2R).

| Mező | Alapértelmezés | Mit csinál |
|---|---|---|
| Dispositivo (eszköz) | nincs | OTRSP |
| Porta COM del dispositivo (az eszköz COM-portja) | | a kapcsoló soros portja (virtuális is lehet) |
| Velocità (sebesség) | 9600 | 9600 8N1 a protokoll szerint |
| Cuffie (fejhallgató) | csak a fókuszban lévő rádió | mono (RX1/RX2), sztereó, az 1. rádió balra (RX1S/RX2S), fordított sztereó (RX1R/RX2R) |
| Banda al dispositivo (sáv az eszköznek) | kikapcsolva | minden sávváltáskor BAND1-et és AUX1-et küld a Yaesu BCD kóddal (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), a sávdekóderként használt segédkimenetekhez |

Mit csinál a program:

- Induláskor lekérdezi a nevet és a firmware-t (**?NAME**, **?FW**), és megjeleníti a sávban; egyes eszközök nem válaszolnak, a parancsok ettől még kimennek. Utána **TX1**-et és a fejhallgató-beállítást küldi a fókuszban lévő rádióhoz.
- A program **minden adása előtt** (CW, RTTY, hang, TUNE) az adási fókuszt az adó rádióra viszi (TX1/TX2), és 20 ms-ot vár a relékre. **Adás közben soha**: a parancsot elutasítja.
- A fejhallgató a választott módon követi a fókuszban lévő rádiót. Ha az eszköz nem tud sztereót vagy fordított sztereót, azt használja, amit tud (a protokoll szabálya).
- Ha az eszköz az adás megszakítását kéri (**$AB** esemény, például mert PTT közben a paneljén rádiót váltott), a program megszakítja.
- A PTT és a CW ugyanannak a portnak az RTS (PTT) és DTR (CW) vonalán is mehet: válassza ezt a portot a PTT-hez (rts) és a CW-hez (dtr) a **Trasmissione** (Adás) fülön.

**Prova manuale** (Kézi próba): a **Prova manuale…** gomb panelt nyit TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R gombokkal, az AUX1 kimenettel és a «?» (ping), ?NAME, ?FW, ?TX és ?RX lekérdezésekkel. Alatta a porton átmenő forgalom naplója. A már bekapcsolt eszközt használja, vagy megnyitja az ablakban választott portot.

> ⚠ Figyelem: Ma a YA-CONTEST **csak egy rádiót** vezérel: a fókusz mindig az 1. rádión van, a 2. rádió csak a kézi panelről próbálható. A teljes SO2R-hez hiányzik a második rádió (CAT), a második beviteli sor, a fókusz és a sztereó váltására szolgáló billentyűk (mint a DXLog Ctrl+Alt-ja) és a két rádió közötti váltakozó CQ. A protokollt szimulált eszközzel próbálták ki, nem valódi kapcsolóval.

## 11. Cluster és spotok

Az **Impostazioni › Rete…** (Beállítások › Hálózat…) ablak **Cluster / RBN / skimmer** szakaszában válasszon csomópontot a listából: 58 nyilvános csomópont CW/RTTY skimmerrel (`data/clusters.csv` fájl), elöl az RBN-szerverek, majd az olasz, az európai csomópontok és a világ többi része. A név mellett a skimmer típusa látható. Vagy válassza a két **indirizzi tuoi** (saját cím, host:port) egyikét. A **Connetti all'avvio** (Csatlakozás induláskor) beállítással a program az Ön hívójelével csatlakozik; alapértelmezés szerint ki. Ha a cluster 15 percig nem küld semmit, a program magától újracsatlakozik, és ezt az alsó sávban jelzi.

| Tevékenység | Javasolt csomópont |
|---|---|
| CW-versenyek | közeli csomópont CW-skimmerrel |
| RTTY-versenyek | `telnet.reversebeacon.net:7000`, vagy RTTY-t engedélyező cluster (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

Versenyben az RBN-folyam percenként több száz spot: jobb egy közeli csomópont szerveroldali szűrőkkel. A szűrőparancsok a `docs/CLUSTER.md` fájlban vannak.

### A sávtérkép

A **Bandmap e cluster** (Sávtérkép és cluster) panel az aktuális sáv spotjait mutatja a saját frekvenciájukon, számbeli korlát nélkül (egy spot csak lejáratkor tűnik el, alapértelmezés szerint 30 perc után), függőleges vonalzón, mint a QARTestben:

- **vonalzó bal oldalon** a frekvenciákkal; **kattintás a vonalzóra**: a rádió arra a frekvenciára áll (az egér alatti tipp megmutatja, hová);
- **narancssárga vonal**: a rádió frekvenciája; a sávtérkép követi;
- **«CQ» jel** szaggatott vonallal (csak HF): ahol hívott; egy kattintás visszavisz oda RUN-ba, mint a Ctrl+Q;
- **halvány «nem hívott» jel**: S&P-ben beírt, de hívás előtt otthagyott állomás (5. fejezet). Nem megy ki a clusterbe;
- **egérgörgő**: görgeti a sávot; **Ctrl + görgő** vagy a címsor **+ / −** gombjai: nagyítás (a beállítás megmarad);
- az egymáshoz közeli feliratok nem fedik egymást: egy sorral lejjebb kerülnek, egy kis vonallal, amely a valódi frekvenciára mutat;
- minden automatikus elrendezésben a sávtérkép az első oszlop balra;
- **Ctrl+A**: megjeleníti vagy elrejti a sávtérképet (a nagy elrendezésben az oszlop bezárul, és a napló kiszélesedik);
- az **Impostazioni › Rete…** (Beállítások › Hálózat…) ablakban, **Band map** szakasz: a **sorrend** (frekvenciák fentről lefelé növekvő vagy csökkenő sorrendben) és a **szabad helyek**: ha a jelölőnégyzet be van kapcsolva, a sáv azon részei, amelyek minden spottól legalább 500 Hz-re (CW, RTTY, digitális) vagy 3,5 kHz-re (SSB, AM, FM) vannak, a választott színnel színeződnek (alapértelmezés szerint átlátszó zöld, #3338B000); mindkét érték ott módosítható. Csak a beérkezett spotokból számolódnak: egy spot nélküli hely nem feltétlenül szabad az éterben. URH-n és UHF-en kimaradnak a jeladószegmensek, a sávon túli rész (2 m-en 146 MHz) és fóniában az alsó CW- és EME-szakasz (144,150 alatt). 50 MHz-től felfelé fóniában a távolság a spektrumban látott erősségtől függ: 3 kHz a gyenge hangoktól, legfeljebb 10 kHz a nagyon erősektől. Ha az automatikus CQ a hívófrekvencia közelében indul (pl. 144,300), figyelmeztetés jelenik meg, de a CQ így is elindul. Ugyanebben a szakaszban választja ki, **meddig maradnak meg a spotok**, 5 és 240 perc között: egy időtartam az emberek által írtakhoz (cluster és chat), egy az automatikusakhoz (RBN és skimmer), alapértelmezés szerint 30 és 30. Ugyanez az időtartam érvényes a panadapterre is. Ha az RBN miatt a sávtérkép túl zsúfolt, csökkentse a másodikat;

- színek, mint az N1MM-ben: zölddel azok, akik legalább két különböző szorzót érnek, pirossal azok, akik egyet, világoskékkel az újak, szürkén áthúzva a duplák; halvány szürkén (nem áthúzva) azok az állomások, amelyekkel a szabályzat szerint nem forgalmazhat (ARRL DX Olaszországból: aki nem W/VE). Láthatók maradnak, foglalt frekvenciának számítanak a CQ-hoz keresett szabad helyeknél, és a Ctrl+Fel/Le átugorja őket; az állapot minden változáskor újraszámolódik a napló alapján, sávonként és üzemmódonként; A szorzók kiemelve láthatók: hívójel tömör zöld vagy piros háttéren.
- **a spot megjegyzése számít**: a program kiolvassa belőle a megnyitott versenyhez szükséges csereértékeket, és ezek alapján dönti el, szorzó-e a spot. Felismeri az IOTA-hivatkozásokat («IOTA EU-123», «EU123», «EU-123 Isle of X»), a lokátorokat («JN61FW»; két lokátor esetén «IO91<ES>JN70» alakban a második számít, a spotolt állomásé), a CQ-zónákat («Z14», «zone 14», «CQZ 14») és az ITU-zónákat («ITU 28»), a verseny listáinak kódjait (megyék, USA-államok, VE-tartományok, szekciók…), ha a megjegyzésben csak egy van, vagy ott áll a kulcsszó («PROV NA», «STATE IN», «DOK P03»). A kódokra hasonlító gyakori szavak (IN, OR, ME, NA, TO…) csak a kulcsszó után számítanak. Amit egy spot közölt, az ismert marad az állomásra akkor is, ha később megjegyzés nélküli spot érkezik (pl. az RBN-ről); ha a megjegyzés semmit sem mond, a napló, a call history, az ország (IOTA) és az ismert lokátorok érvényesek;
- IOTA versenyekben a hívójel mellett ott a kiolvasott hivatkozás; ha a szorzó a spot üzemmódjában már megvan, de ugyanazon a sávon a másik üzemmódban hiányzik, megjelenik a **→SSB** (vagy **→CW**), és a spot érkezésekor alul egy rövid üzenet («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Minden olyan versenyre érvényes, amelynek szorzói üzemmódonként számítanak;
- a versenyen kívüli sávok spotjai nem kerülnek be; a versenyen kívüli üzemmódok spotjai nem látszanak (az üzemmód a spotban megadott, ennek hiányában a frekvenciából következik);
- **csak egy hely**: egy állomásnak sávonként és üzemmódonként csak az utolsó spotja marad meg; ha két spot 1 kHz-en belül van, a pontosabb frekvencia számít. A bizonytalan spotoknak («talán …») nincs meg a szorzók tömör háttere;
- **kattintás** egy spotra: QSY, a hívójel a mezőbe kerül, és S&P-re vált, mint az N1MM-ben. A rádió a **spot üzemmódját** is felveszi, ha a spot megadja, ha a versenynek csak egy üzemmódja van, vagy ha a frekvencia a sáv egyértelmű szakaszában van (20 m: CW 14070-ig, SSB 14112-től; 144, 432 és 1296 MHz: CW ,150 alatt, SSB onnan felfelé), és csak akkor, ha a versenyben szerepel; a bizonytalan szakaszokon az üzemmód nem változik;
- a **split és a RIT** kikapcsol, ha egy spotra lép, frekvenciát ír be vagy sávot vált; a VFO forgatásakor megmarad. Ha a megjegyzés megmondja, hol hallgat az állomás («UP 2», «DN 1», «QSX 14205»), a spot ezt mutatja, és **ugyanarra a spotra egy második kattintás bekapcsolja a splitet** azon a frekvencián. A szám nélküli «UP» CW-ben és digitálisban 1 kHz-et, fóniában 5 kHz-et jelent;
- **Ctrl+↑ / Ctrl+↓**: előző vagy következő spot a sávon, a duplákat, a «talán …» spotokat és a szűrők által elrejtetteket átugorva;
- **jobb gomb** egy spoton: eltávolítás, vagy **… è di…** (… országa…), amellyel az állomáshoz megadja a helyes országot (5. fejezet);
- **adás közben** (CW-, RTTY- vagy hangüzenet, CW-billentyűzet, zárt PTT, vagy a rádió jelzi, hogy TX-ben van, a mikrofon PTT-jével vagy a pedállal is) a spotokra és a vonalzóra kattintás, a Ctrl+↑/↓, a panadapter címkéire és spektrumára kattintás és a VHF modul által kért QSY **nem hangolja el a rádiót**: csak az «In trasmissione: QSY bloccato» (Adás: QSY tiltva) figyelmeztetés jelenik meg. Így egy figyelmetlen kattintás nem változtatja meg a frekvenciát (és az erősítő vagy a sávdekóder sávját), miközben RF megy ki. A lehallgató kör és az automatikus forgatás is megáll. Ha a rádió mindig adásban lévőnek látszik, kapcsolja ki: **Trasmissione letta dalla radio** (Adásállapot a rádióból; 15. fejezet).

**Szűrők.** A band map címsorában lévő **Filtri** (Szűrők) gomb menüt nyit; a választások indításról indításra megmaradnak, és a panadapter címkéire (és a VHF modul panadapterére), valamint a Ctrl+↑/↓-ra is érvényesek:

- **A megdolgozottak mutatása a frekvenciájukon**: az S&P-ben megdolgozott állomások a band mapen ott maradnak, ahol dolgozott velük, az **A megdolgozottak megtartása** alatt választott ideig (alapértelmezés: 1 óra). Ha egy cluster-spot máshol mutatja őket, azonnal átkerülnek. A Run módban készült QSO-k nem jelölődnek: ott a frekvencia az öné;
- **A panadapteren látott hangok jelzése (SSB?)**: lásd: panadapter;
- **Hangok, ahol már megdolgozott állomás van: szürkén («talán…»), a Ctrl+Fel/Le átugorja**: alapértelmezés szerint bekapcsolva;
- **Az FT8 és FT4 spotok eldobása**: alapértelmezés szerint bekapcsolva; eltávolítja azokat a spotokat, amelyeket egyes clusterek FT8 skimmerei tucatjával küldenek ugyanarra a frekvenciára. Az üzemmódról, a megjegyzésről vagy a frekvenciáról ismerhetők fel. Nem érvényes, ha FT8-ban vagy FT4-ben, illetve csak digitális versenyben dolgozik;
- **Nascondi i doppi** (Duplák elrejtése);
- **Nascondi i già collegati (banda e modo)** (Már összeköttetett állomások elrejtése (sáv és üzemmód)): azokat is, amelyeket a szabályzat újra engedne;
- **Solo moltiplicatori** (Csak szorzók);
- **Elrejtés 800 km-en túl (50 MHz-től felfelé)**: alapértelmezés szerint kikapcsolva; a km az **Impostazioni › Rete…** (Beállítások › Hálózat…) ablakban módosítható. Akinek nincs ismert lokátora, megmarad, és az is, aki a chatben írt Önnek vagy skedje van Önnel;
- **Állomásonként, sávonként és üzemmódonként egy hely; a «talán…» spotok átugrása**: alapértelmezés szerint bekapcsolva;
- **Spotra lépéskor a rádió a spot üzemmódjára vált (CW, SSB, RTTY)**: alapértelmezés szerint bekapcsolva;
- **Állomásváltáskor a split és a RIT kikapcsol, és az «UP» spotokhoz splitet ajánl**: alapértelmezés szerint bekapcsolva;
- **Skimmer: a QSO-ban lévők is**: mutassa-e azokat az állomásokat is, amelyeket ennek a PC-nek a skimmere egy másiknak válaszolni hall, CQ-hívás nélkül. Külön választható **HF-en** (alapértelmezés szerint ki) és **50 MHz-től felfelé** (alapértelmezés szerint be);
- **Punti minimi** (Legkevesebb pont): csak azok a spotok, amelyek legalább ennyi pontot érnének (a nem összeköttethető állomások eltűnnek);
- a **források**: cluster-spotok, a cluster RBN- és skimmer-spotjai, ennek a PC-nek a skimmere, ON4KST chat (csak panadapter);
- **Mostra tutto** (Minden mutatása) kikapcsolja a szűrőket.
- **Figyelmeztessen, ha spottolnak**: figyelmeztetés, ha a hívójele megjelenik a clusterben, miközben CQ-t hív, különösen ha a frekvencia vagy a hívójel hibás. Alapértelmezés szerint bekapcsolva. Ha a kategóriájának kiírása tiltja a clustert, ne használja.

Bekapcsolt szűrőnél a gomb félkövér, és kiírja, hány spotot rejt el, pl. «Filtri (12)». A szürke, nem összeköttethető állomások láthatók maradnak, amíg egy szűrő el nem tünteti őket. Az elrejtett spotok **ettől még számítanak** foglalt frekvenciaként a CQ-hoz szabad helyek keresésében: egy elrejtett dupla miatt nem jelenik meg szabad hely ott, ahol az éterben valaki van.

Cluster nélkül a panel ezt írja: «Cluster non collegato: Impostazioni › Rete.» (A cluster nincs csatlakoztatva: Beállítások › Hálózat.).

**Spot küldése.** A `{SPOT}` makró (alapértelmezés: CW F10) elküldi: `DX frequenza nominativo`, a mezőben lévő hívójellel. Az **Alt+F3** ugyanezt teszi; üres mezőnél az utoljára itt készített QSO-t küldi, a **saját** frekvenciájával, ha 10 percnél frissebb. A **Ctrl+Alt+F3** saját magát spotolja: azokban a versenyekben, ahol a program tudja, hogy tilos, előbb megerősítést kér (**Manda lo stesso** (Küldés így is) vagy **Annulla (Esc)** (Mégse (Esc))); a többinél Ön ellenőrizze a kiírást.

### Sávnyitások (spotok alapján)

A **Nézet › Sávnyitások (spotok alapján)…** a munkahely minden rövidhullámú sávjára és minden földrészre megmutatja, hány különböző állomást hallottak az Ön földrészéről az utolsó 10 percben, és az utolsó 3 óra alakulását. Legalább 5 állomásnál a sáv ki van emelve: nyitva van. A sávra kattintva a rádió odahangol. Csatlakoztatott cluster kell, lehetőleg RBN-nel.

### Hol hallanak (RBN)

A **Nézet › Hol hallanak (RBN)…** megmutatja, mely skimmerek hallják a CQ-ját: a munkahely minden sávjára és földrészenként, hányan voltak az utolsó 15 percben, a jelerősség mediánját és az utolsó 3 óra alakulását. Alatta a skimmerek listája látható, a legerősebbtől. Segít sávot és antennát választani, vagy eldönteni, érdemes-e frekvenciát váltani. A skimmerek csak CW-t és RTTY-t hallanak, és RBN-spotokat küldő cluster-csomópont kell.

## 12. Többoperátoros üzem

A YA-CONTEST több, hálózatba kötött példánya közösen használja a naplót, adásreteszeléssel (interlock). A beállítás helye: **Impostazioni › Rete…** (Beállítások › Hálózat…), **Multi-operatore (più PC in rete)** (Több operátor, több PC hálózatban) szakasz.

1. Minden munkahely ugyanazt a versenyt nyitja meg.
2. Az egyik munkahelyen: **Collega più postazioni** (Munkahelyek összekapcsolása) bekapcsolva, **Questa postazione** (Ez a munkahely) = principale (fő).
3. A többin: secondaria (mellék), az **Indirizzo della principale** (A fő munkahely címe; pl. 192.168.1.10) megadásával.
4. **Nome della postazione** (Munkahely neve) mindegyiken más (pl. RUN1, MULT; üres = a PC neve). Ha két PC-nek azonos a neve, a program a másodikat visszautasítja, és üzenetben kéri, hogy módosítsa.
5. Ugyanaz a **Porta TCP** (TCP-port; alapértelmezés 12070). A **Parola segreta** (Titkos szó) értékét a fő munkahely magától létrehozza: a többin nem kell beírni.
6. **Trasmettitore** (Adó): 1 (run) vagy 2 (mult / TX2).

**Egy PC beléptetése.** Az első alkalommal a másodlagos munkahely belépést kér: felül, mindkét PC-n ugyanaz a 6 jegyű kód jelenik meg. Ha egyezik, a fő munkahelyen nyomja meg az **Accetta** (Elfogadás) gombot. A PC megkapja a szót, és a **PC di fiducia** (Megbízható PC-k) között marad (**Impostazioni › Rete…**, Beállítások › Hálózat…): legközelebb már magától lép be. Egy **Rifiuta** (Elutasítás) után az a PC nem próbálkozik tovább: a **Chiedi di nuovo** (Új kérés) újra megpróbálja.

Ha egy megbízható PC eltérő kulccsal jelentkezik, a hálózat megáll és kérdez: az **È lo stesso PC** (Ugyanaz a PC) gombot csak akkor nyomja meg, ha újratelepítette, vagy régebbi verziót tett rá. A **Togli** (Eltávolítás) a fő munkahelyen kilépteti a PC-t, és megváltoztatja a szót; a többiek magától megkapják az újat.

A régebbi verziót futtató PC nem tud belépést kérni: frissítse, vagy írja be rajta kézzel a szót (**Mostra** (Mutatás) vagy **Copia** (Másolás) a fő munkahelyen). Az összes PC-t egyszerre frissítse, soha ne folyamatban lévő verseny alatt.

Minden munkahely QSO-i és QTC-i bekerülnek a többi naplójába; a módosítások és törlések is. Egy már kitöltött napló az első szinkronizáláskor kerül át. A kapcsolat állapota az alsó sávban jelenik meg. A napló mellett van a `.multiop.json` fájl a megosztás állapotával. A sorszámos versenyeken a számot a program **a fő munkahelytől foglalja le**, amikor leadja a versenyszámot (fóniában, amikor a hívójelről a versenyszámra lép): ez kerül a naplóba, és amíg a hálózat működik, két operátor soha nem adja ugyanazt. Ha a QSO meghiúsul, a szám hézag marad a sorban. Ha a fő munkahely nem válaszol, figyelmeztetés jelzi, hogy az adott PC számlálója van használatban.

**Eltérő napló.** Ha egy másodlagos munkahely naplójában más a hívójel (akkor is, ha a napló üres), vagy a QSO-i több mint 3 órára esnek a hálózatéitól, egyetlen QSO sem cserélődik, amíg nem választ: **Log nuovo vuoto** (Új üres napló; a hálózat QSO-ival telik meg, a mostani az archívumban marad), **Unisci** (Egyesítés; a két naplóból egy lesz, mindenkinek) vagy **Annulla** (Mégse; a munkahely nem csatlakozik, a felső csíkon a **Collega** (Csatlakozás) újra megpróbálja). Egy röviddel a verseny előtt készült próbanapló azonosnak tűnhet: ellenőrizze Ön.

**A PC-k ideje.** Ha egy munkahely órája és a fő munkahelyé több mint 2 másodperccel eltér, figyelmeztetés jelenik meg. Az órákat a program nem állítja át: szinkronizálja őket az operációs rendszerben.

**CLEARLOG és törlések.** A hálózaton a napló közös. A **CLEARLOG** csak a fő munkahelyről adható ki, és mindenki naplóját kiüríti, miután másolatot készített róla (16. fejezet). A Delete billentyűvel törölt QSO is mindenhonnan eltűnik: ha másik munkahely készítette, a kérdés megmondja, melyik.

### Munkahelyek a hálózaton és üzenetek (Alt+J)

A **Visualizza › Postazioni in rete e messaggi…** (Nézet › Munkahelyek a hálózaton és üzenetek…) (**Alt+J** vagy **Alt+I**, ezek be is zárják) olyan ablakot nyit, amely megmutatja, mit csinál az egyes munkahely: operátor, sáv, frekvencia, üzemmód, RUN vagy S&P, elkészült QSO-k, utolsó QSO, és a sávok, amelyeket használhat (**Sue bande** (Saját sávok) oszlop). Az Ön sora ki van emelve; a sárga pont azt jelöli, aki éppen ad. Ha egy másik munkahely olyan sávokat választott, amelyek az Önéi is, felül egy csík jelzi: a **Va bene così** (Jó így) eltünteti. Semmit sem tilt le.

- **Üzenetek.** Alul írja be, és nyomja meg az **Entert**: a kurzor visszatér a hívójelre. Az **Alt+G** azonnal a beíráshoz visz. Az **A:** (címzett) mezőben válassza a **tutti** (mind) lehetőséget vagy egyetlen munkahelyet, akár a sorára kattintva. A csillag a csak Önnek írt üzeneteket jelöli.
- A **Passa nominativo** (Hívójel átadása) a kiválasztott munkahelynek elküldi a mezőben lévő hívójelet, a frekvenciát és az üzemmódot. Aki kapja, az a **Vai a …** (Ide: …) gombot látja, és a spotot a saját sávtérképén.
- Amikor üzenet érkezik, az ablak magától megjelenik, a kurzor pedig a hívójelen marad. Ha kikapcsolja a **Compare da sola quando arriva un messaggio** (Magától megjelenik, ha üzenet érkezik) lehetőséget, zárt ablaknál az üzenet az alsó sávban olvasható.

Az üzenetek addig maradnak meg, amíg a program nyitva van.

### Ha a fő munkahely leáll

Ha a fő munkahely válaszol, de nem engedi be a PC-t, a csíkon a «Non collegato» (Nincs csatlakoztatva) felirat és az ok olvasható: titkos szó, óra, már használt név, eltérő verseny. Ilyenkor a **Diventa principale** (Legyen fő munkahely) nem jelenik meg: különben kettő lenne belőle.

5 másodperc válasz nélkül a másodlagos munkahelyeken felül megjelenik az «A hálózat … óta nem működik» csík. Mindenki tovább rögzít a saját PC-jén.

1. **Egyetlen PC-n** nyomja meg a **Diventa principale** (Legyen fő munkahely) gombot, és erősítse meg: onnantól az adja a sorszámokat és az adási engedélyeket.
2. Ugyanannak a helyi hálózatnak a többi munkahelye magától oda csatlakozik, és a QSO-k ismétlődés nélkül egyesülnek. VPN esetén, vagy ha a tűzfal letiltja a hirdetéseket (UDP, a TCP-porttal azonos szám), módosítsa kézzel az **Indirizzo della principale** (A fő munkahely címe) mezőt itt: **Impostazioni › Rete…** (Beállítások › Hálózat…).
3. Amikor a régi fő munkahely visszatér, megkérdezi, mit tegyen: **Diventa secondaria** (Legyen másodlagos) vagy **Resta principale** (Maradjon fő munkahely).

Azokat a sorszámokat, amelyeket a hálózat kiesése alatt két munkahely is kiadott, a program jelzi (a **Vedi** (Megnézem) mutatja a listát), de soha nem módosítja: az ellenállomások azokat vették. A megszakadt hálózat csíkja itt kapcsolható ki: **Impostazioni › Rete… › Rete caduta** (Beállítások › Hálózat… › Hálózat megszakadt).

### Adási szabályok

Ha a **Regole di trasmissione** (Adási szabályok) értéke «Automatica (dal contest e dalla categoria)» (automatikus, a verseny és a kategória alapján), a szabályok a megnyitott verseny kiírásából és a kategóriából (4. fejezet) adódnak:

| Kategória | Verseny | Szabályok |
|---|---|---|
| single-op | mind | egyszerre egy jel; sávváltás csak akkor korlátozott, ha a kategória korlátozza (pl. EUHFC: óránként 10 sáv- és üzemmódváltás) |
| MULTI-OP, LIMITED vagy UNLIMITED | mind | sávonként egy jel |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | két jel különböző sávokon, adónként óránként legfeljebb 8 sávváltás |
| MULTI-OP, TWO | ARRL DX | mint fent, óránként 6 váltással |
| MULTI-OP, TWO | IARU HF | két jel különböző sávokon |
| MULTI-OP, ONE | CQ WW CW és SSB, All Asian, ARI DX, Russian DX, SAC | run és egy mult állomás másik sávon, csak új szorzók; sávonként 10 perc |
| MULTI-OP, ONE | CQ WW RTTY | run és egy mult állomás másik sávon, csak új szorzók; adónként óránként legfeljebb 8 sávváltás |
| MULTI-OP | WAE | run és mult állomások más sávokon, csak új szorzók; sávonként 10 perc csak a runra |
| MULTI-OP, ONE | CQ WPX, ARRL DX | egyszerre egy jel, óránként legfeljebb 10 sávváltás |
| MULTI-OP, ONE | IARU HF | egyszerre egy jel, sávonként 10 perc |
| MULTI-OP, ONE | WW Digi | egyszerre egy jel, óránként legfeljebb 8 sávváltás |
| MULTI-OP, ONE | ARRL 10 m | egyszerre egy jel |

A többi verseny a saját definícióját követi. Az ablak megmutatja, melyik szabály érvényes a megnyitott versenyre. A lista többi eleme egy adott szabályrendszert kényszerít.

Minden adás előtt (makró, hang, TUNE, CW-billentyűzet) a munkahely engedélyt kér; ha a szabályok nem engedik, az adás nem indul el, és az alsó sáv megmondja, miért. A mult állomás csak akkor ad, ha az aktuális hívójel új szorzó, ahol a szabály ezt előírja.

**TX VIETATO (ADÁS TILTVA).** Amikor a szabály nem engedi az adást, a napló fölött piros mező villog sárga **ADÁS TILTVA** felirattal, az okkal és a hátralévő idővel: «20 m szabad ekkor: 18:32 · még 4:10», «nincs több váltás: szabad ekkor: …», «mult állomás: csak új szorzók», «ez a run sávja», vagy hogy melyik munkahely ad éppen. A CW, az RTTY, a digitális üzemmódok, a hangüzenetek és a TUNE le van tiltva, akkor is, ha a hálózat megszakad; **a mikrofon nem**: fóniában Ön dönt. A szabály tiltása alatt készült QSO a naplóban marad, és az ellenőrizendők közé kerül (5. fejezet). A mező itt kapcsolható ki: **Impostazioni › Rete… › TX VIETATO** (Beállítások › Hálózat… › ADÁS TILTVA); a tiltás megmarad.

**Egy operátor, két PC és két rádió.** Egy QSO üzenete leállítja a másik rádió CQ-ját, az automatikusat is; a folytatáshoz nyomja meg az F1-et. Ha a másik éppen egy QSO üzenetét adja, az Öné vár, és magától elindul, amikor az véget ér, legfeljebb 30 másodpercig; az **Esc** törli. Itt a másik rádió jele miatt nem jelenik meg az **ADÁS TILTVA**.

**Több operátor ugyanazon a sávon.** A QSO elsőbbséget élvez a CQ-val szemben. Ha egy másik munkahely QSO-ban van, az Ön automatikus CQ-ja leáll, az adás sora megmondja, kire vár («CQ: várok, POSTO2 QSO-ban van: DL1ABC»), majd magától folytatja. A másik QSO-ja addig számít, amíg a hívójel a mezőjében van, és az utolsó adásától még 45 másodpercig. A kézzel megnyomott F1, automatikus CQ nélkül, azonnal indul. Kikapcsolása: **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Beállítások › Hálózat… › Automatikus CQ és a többiek QSO-i).

**Ki készítette a QSO-t.** Írja a **RUN** vagy a **MULT** szót a hívójelmezőbe, hogy megadja, ez a PC az 1. vagy a 2. adó. Egyetlen PC-vel is érvényes az ezután következő QSO-kra, ha a kategóriában két jel lehet. A szám a Cabrillo utolsó oszlopába kerül, és a **Modifica QSO** (QSO módosítása) ablakban javítható.

> ⚠ Figyelem: A szabályok a versenydefiníciókból származnak, és a kiírások évről évre változnak: a verseny előtt ellenőrizze őket. A több operátoros üzemet csak szimulált próbákkal ellenőriztük, nem két valódi, hálózatba kötött PC-vel: a verseny előtt végezzen próbát.

### IAC csoportban: több operátor, mindenki saját hívójellel

Az IAC-ben minden hívójelet csak a tulajdonosa használhat. Egy csoport dolgozhat egyetlen naplóval, ugyanarról a PC-ről vagy több hálózatba kötött PC-ről: minden operátornak megvannak a saját duplái, bónuszai, pontjai és EDI-fájljai. Szekcióhívójellel (IQ) a napló egységes marad, az operátorokkal az operátorok mezőjében.

**Az operátorok.** Az **Impostazioni › Operatori, ognuno col suo nominativo…** (Beállítások › Operátorok, mindenki saját hívójellel…) ablakban nyomja meg az **Aggiungi un operatore** (Operátor hozzáadása) gombot, és írja be a hívójelet, a lokátort, a wattot, a nevet, az e-mailt, a PClubot (az ARI-szekció kódja, 3 karakter) és ha kell, az alkategóriát. Az üres lokátor és watt a napló tulajdonosáé. Felül olvashatók a kezdés előtt tudnivaló szabályok. Ha kijavít egy hívójelet, akár a tulajdonosét is, az a már elkészített QSO-kban és a befejezendő tételekben is megváltozik, itt és a többi csatlakoztatott munkahelyen; aki ott éppen azzal a hívójellel dolgozik, megkapja a helyeset. Új naplót a tulajdonos kezd.

**Operátorváltás.** Kattintson a mezők alatti **Operatore:** (Operátor:) melletti hívójelre, és válassza ki, ki dolgozik most; vagy írja be: **OPON**, és Enter. Onnantól az üzenetekben, a QSO-kban és a pontszámban az ő hívójele, lokátora és teljesítménye szerepel. A naplóban az **Operatore** (Operátor) oszlop mutatja, kié az egyes QSO. A napló újbóli megnyitásakor az folytatja, aki utoljára dolgozott.

**Több PC a hálózaton.** Minden QSO azé marad, aki készítette. De **az operátorok adatai nem mennek át a hálózaton**: a hívójelet, a lokátort és a többit minden PC-n be kell írni. Csak a hívójel javítása megy át, az éppen csatlakoztatott PC-kre: amelyik PC nem volt csatlakoztatva, azon is javítsa ki. Ha olyan operátor QSO-ja érkezik, aki ott nem szerepel, az **Operatore** (Operátor) sorban megjelenik: **⚠ HÍVÓJEL: kiegészítendő**: kattintson rá, ellenőrizze a hívójelet és a lokátort, majd **OK**. Az ő QSO-i a többieknek nem számítanak; amíg a lokátor üres, a km a tulajdonosétól számolódik. Ha a hívójel helyén «?» áll, írja be, ki készítette azokat a QSO-kat.

**Másolás az előző naplóból.** Listát készít elő, **nem rögzít QSO-kat**: a kiírás megköveteli, hogy minden operátor valóban elkészítse a sajátját.

- A lista azokat az állomásokat mutatja, amelyeket az előző vagy egy kiválasztott másik operátor dolgozott meg, azon a sávon és abban a fordulóban.
- Egy kattintás egy állomásra, vagy az elsőhöz az **Alt+D**, a mezőkbe teszi a hívójelet és a megerősítendő lokátort. A frekvencia nem változik, és semmi sem megy ki.
- Hívja az állomást, és készítse el a QSO-t: Enterrel kerül a naplóba, a saját riportjával és a saját időpontjával. Utána az állomás eltűnik a listáról.

**Operátoronként és sávonként egy EDI.** A **File › Prepara i log EDI per l'invio…** (Fájl › EDI-naplók előkészítése beküldésre…) egyszerre írja meg mindet; a **File di:** (Fájlok:) mezőben választja ki, kinek az ellenőrzését nézi. Mindenki a sajátját küldi be. Az alkategória (NEWBIE, PORTATILE) a fájl megjegyzéseibe kerül. Ha olyan operátor EDI-, Cabrillo- vagy ADIF-fájlját importálja, aki nincs a naplóban, a QSO-ival együtt bekerül a csoportba; ezt az importálás előtti összesítő jelzi. Utána ellenőrizze az adatait az operátorok között.

**Mi megy ki, és milyen hívójellel.** Egy QSO csak annak a hívójelével megy ki, aki készítette. Ahol a szolgáltatás egyetlen hívójelet kezel, a többi QSO kimarad, és egy figyelmeztetés megmondja, hány ilyen van.

| Kimenet | Kimenő QSO-k | Hívójel |
|---|---|---|
| LoTW, és a QRZ a küldés ablakából | azéi, aki most dolgozik; a többiekhez váltson operátort, és ismételje meg | aki dolgozik, a saját Station Locationjával és QRZ-kulcsával |
| QRZ, forgalmazás közben | a tulajdonoséi | tulajdonos |
| Club Log | egyetlen operátoréi | a **Nominativo del log** (A napló hívójele) mezőbe írt; ha üres, a tulajdonos |
| QLog, ADIF, CSV, QSL-címkék | mind | mindenkinek a sajátja |
| UDP küldési utak | mind; ha az útnak van **nominativo di stazione** (állomás hívójele) értéke, csak azéi | mindenkinek a sajátja |
| Cabrillo és összesítő | azéi, aki most dolgozik | aki dolgozik |
| EDI | mind, operátoronként és sávonként egy fájl | mindenkinek a sajátja |
| Online pontszám | annak a pontszáma, aki most dolgozik | aki dolgozik |
| Másolat az állomásnaplóba | annak a naplónak a hívójeléhez tartozók | az állomásnaplóé |

> ℹ Megjegyzés: Figyelmeztetés jelenik meg, ha a hívójelében /QRP, /P vagy /M van, vagy ha csoportban CW-ben vagy digitálisban dolgozik: a kiírás tiltja, a program nem akadályozza meg. Soha ne adjon egyszerre két operátor. Az **Operatore** (Operátor) sor az **Operatori in gruppo** (Csoportos operátorok) beállítással kapcsolható ki (15. fejezet).

## 13. Hálózat: Club Log, QRZ, QLog, online pontszám, WSJT-X

Minden az **Impostazioni › Rete…** (Beállítások › Hálózat…) ablakban; OK-ra a kapcsolatok újraindulnak.

### Más programok (UDP)

**Messaggi UDP come N1MM** (N1MM-szerű UDP-üzenetek) (a 127.0.0.1:12060 címre): RadioInfo és spotok, olyan programoknak, mint a HamContestMap, forgatók, statisztikák és **hálózati sávdekóderek**. A QSO-k a küldési utakon mennek ki. Több célt szóközzel kell elválasztani, pl. `127.0.0.1:12060 192.168.1.255:12060` (a második az otthoni hálózat broadcast címe).

A **RadioInfo** **azonnal** kimegy minden sáv-, üzemmód- és adásváltáskor (TX eleje és vége), split vagy TX-frekvencia változásakor, Run/S&P váltáskor, és amikor a frekvencia többet mozdul, mint a **RadioInfo subito oltre (Hz)** (RadioInfo azonnal e fölött (Hz); alapértelmezés 1000 Hz; a kis elmozdulások összeadódnak) küszöb. A sűrű változásokat, mint a gyorsan tekert VFO, összegyűjti: legfeljebb 5 csomag másodpercenként, és mindig az utolsó állapot megy ki. Változás nélkül is kimegy 10 másodpercenként, mint az N1MM-ben. A csomag mezői az N1MM dokumentációja szerint: `Freq` és `TXFreq` **tíz Hz-es egységekben** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` és `FocusRadioNr` (jelenleg 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (a soros operátor), `FunctionKeyCaption` (az utoljára használt F-billentyű), `RadioName` és `IsConnected` (CAT-on csatlakoztatott rádió).

**Hálózati sávdekóderek.** Az N1MM RadioInfóját olvasó sávdekóderek, mint a HRS (Ham Radio Server) **StationLink 8** és **GhostBD** eszköze, a `Freq` és a `RadioNr` alapján kapcsolják az antennákat és szűrőket: adja hozzá a célhoz a sávdekóder címét (vagy a hálózat broadcast címét) azzal a porttal, amelyen figyel, általában 12060. A StationLinkben a skála «Hz per unit = 10». Az azonnali küldéssel a sávdekóder rögtön a sávváltás után kapcsol, nem csak legfeljebb 10 másodperccel később.

**Vie d'invio dei QSO** (QSO-k küldési útjai): minden naplózott QSO az összes bekapcsolt úton kimegy, ahányat csak akar, mindegyik saját formátummal, címmel és porttal (több cél «;»-vel elválasztva):

| Formátum | Kinek | Megjegyzés |
|---|---|---|
| N1MM (XML) | a HamAward HamConnectje (127.0.0.1:12060), az N1MM és az azt olvasó programok | a QSO-k javításai és törlései is |
| WSJT-X ADIF | állomásnaplók, amelyek a WSJT-X-től kapják a QSO-kat (pl. Log4OM a 2237-en), más naplópéldányok | mint a WSJT-X «Logged ADIF» üzenete |
| ADIF | naplók, amelyek UDP-n ADIF-ben fogadnak QSO-t | tiszta ADIF-szöveg |

Egy út **nominativo di stazione** (állomás hívójele) mezője azon az úton felváltja az Önét: egy HamAward Awardhoz kell, amely a különleges állomás hívójelét kéri. Az IAC-ben, csoportban viszont az út csak annak a hívójelnek a QSO-it küldi (12. fejezet). Alapértelmezés szerint két út van: HamConnect/N1MM és az állomásnapló a 2237-en (kikapcsolva).

> ⚠ Figyelem: Ne küldjön utat ugyanarra a portra, amelyen a YA-CONTEST a WSJT-X-től fogad: ugyanazon a gépen két program nem figyelheti ugyanazt a portot (kivéve multicast esetén). A YA-CONTEST visszaérkező saját QSO-it a program mindenképp figyelmen kívül hagyja.

**WSJT-X / JTDX / MSHV / NBMODES** (alapértelmezés szerint ki, 2237-es port): a dekódolások a Testo ricevuto (Vett szöveg) panelen jelennek meg, a WSJT-X által rögzített QSO-k maguktól bekerülnek a naplóba («Registrato da …», «Rögzítette: …»), a dekódolt lokátorral, ha a versenyszám nem tartalmazza; a kétszer érkezett ugyanazon QSO-t eldobja. Az üzemmód csak akkor követi a WSJT-X-et, ha a rádió DATA-ban van, vagy ha nincs CAT; CW-ben, SSB-ben és FM-ben a rádióé marad. A fónia nélküli versenyekben SSB-ben is követi. CAT nélkül a sávot a WSJT-X mondja meg: 28,074 MHz a 10 méter, vagy a 144 MHz, ha a **Tabella per banda…** (Sávtáblázat…) tartalmazza azt a transzvertert, és a verseny csak URH-s. Ha a verseny nem engedi azt az üzemmódot, a QSO nem kerül a naplóba: a WSJT-X naplójában marad, és ezt üzenet jelzi. Ha a portot már egy másik program használja (JTAlert, GridTracker, másik napló), használja a 224.0.0.1 **Indirizzo multicast** (Multicast-cím) beállítást, ugyanezt a WSJT-X-ben is (Settings › Reporting › UDP Server): így mindenki vesz. Csak az ezen a PC-n futó programok számítanak; ha az Ön WSJT-X-e másik számítógépen fut, kapcsolja be a **Da un altro PC** (Másik PC-ről) beállítást.

### Online pontszám

Az online pontszám a bejelentett pontszámát valós idejű eredménytáblákon teszi közzé, amíg a verseny tart. **Alapértelmezésként ki van kapcsolva**: a YA-CONTEST semmit sem küld, amíg Ön be nem kapcsolja.

**Hogyan kapcsolható be.** Kétféleképpen, tetszés szerint:

- egyetlen versenyre: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Beállítások › E verseny adatai és kategóriája… › Pontszám küldése), vagy **Impostazioni › Rete… › Questo contest** (Beállítások › Hálózat… › Ez a verseny);
- minden versenyre: **Impostazioni › Rete… › Tutti i contest** (Beállítások › Hálózat… › Minden verseny).

Az új versenyek mindig kikapcsolva indulnak, hacsak nem a **Tutti i contest** (Minden verseny) lehetőséget választotta.

**Mit és kinek küld.** **n percenként** (alapértelmezés 5, 2 és 60 között) elindul egy `<dynamicresults>` XML-üzenet, ugyanabban a formátumban, mint az N1MM, a Win-Test, a DXLog és a QARTest. Tartalma:

- hívójel, operátorok (csak a hívójelek) és klub;
- a verseny kategóriája: operátor, segítség (ASSISTED vagy NON-ASSISTED), sávok, teljesítmény, üzemmód, adók, állomás, idő és overlay;
- CQ- és ITU-zóna, szekció vagy megye, DXCC-előtag és lokátor;
- sávonként QSO-k, pontok és szorzók; majd az összesítések és a pontszám.

A naplót nem küldi el: sem a megdolgozott hívójeleket, sem e-mailt, sem címet. Válassza ki a szervereket:

| Szerver | Hogyan küldi | Fiók |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST a `https://contestonlinescore.com/post/` címre, UTF-8 XML, HTTP Basic hitelesítés | Ingyenes profil a contestonlinescore.com/profile oldalon: **Nominativo COSB** (COSB hívójel) és **Password COSB** (COSB jelszó). A fő hívójel a profil többi hívójelét is hitelesíti. |
| **contestscope.com** (ContestScope) | Nincs külön küldés: a ContestScope a COSB-hez érkezett pontszámokat mutatja | A bejelölése bekapcsolja a COSB-t. A ContestScope-fiók csak a személyes nézetekhez kell (MY RACE, Cockpit). |
| **contest.run** (R4WW Live Score) | POST a `http://contest.run` címre, ugyanaz az XML | Nem kötelező. **utente** (felhasználó) és **password** (jelszó) nélkül a küldés névtelen, és a verseny alatt a hívójel részben rejtve látszik. Regisztrált felhasználóval (ingyenes, egyeznie kell a verseny hívójelével) a pontszám védett. A dokumentált cím nem titkosított. |
| **Altri server** (egyéb szerverek) | Soronként egy, ugyanaz az XML (pl. `https://hamscore.com/postxml/`), közös **Utente** (felhasználó) és **Password** (jelszó) adatokkal | A szervertől függ. |

Egyes versenyeknek szerverenként más a neve, ezeket a YA-CONTEST magától átírja. Például az ARI szekcióverseny ARI-SEZIONI lesz. Az IARU R1 VHF a COSB-n VHF-REG-1, a contest.run oldalon pedig REG1-50, REG1-145 vagy REG1-432-UP lesz, a kategória sávja szerint.

**Hibák és újrapróbálkozások.** A sáv csak akkor jelez, ha az eredmény megváltozik. A figyelmeztetések olaszul jelennek meg: hívójel vagy jelszó nem elfogadott, a verseny lezárt vagy ismeretlen, a kategória elutasítva, a szerver nem érhető el. Hálózat nélkül, vagy ha a szerver átmenetileg nem működik, a küldés 1, 2, 4… perc múlva újra próbálkozik, de soha nem gyakrabban a választott időköznél. A magától meg nem oldódó hibákat, például rossz jelszót vagy lezárt versenyt, csak a következő időköznél próbálja újra. Csak az utolsó pontszám számít: az el nem küldött köztes pontszámok elvesznek. Az **Ultimo invio** (Utolsó küldés) az eredményt mutatja, az **Invia ora** (Küldés most) azonnal küld a már mentett beállításokkal.

**Mikor megy ki.** A pontszám a verseny alatt és a vége után 6 óráig magától megy ki. Ha később javítás miatt újra megnyitja a naplót, már semmi nem megy ki; az **Invia ora** (Küldés most) ekkor is elküldi, egyszer. Ha a program nem ismeri a verseny dátumait, mindig kimegy.

> ℹ Megjegyzés: A korábbi verziókhoz képest a küldés a contestonlinescore.com által dokumentált formátumra váltott: nyers XML hívójellel és jelszóval. Korábban hitelesítés nélküli űrlapmezőt küldött. Ha be volt kapcsolva az **Invia il punteggio** (Pontszám küldése), a választás megmarad, és minden versenyre érvényes. Az első indításkor egy figyelmeztetés emlékeztet a COSB hívójel és jelszó megadására. Ha nem volt bekapcsolva, kikapcsolva marad.

> ⚠ Figyelem: Egyes szabályzatok korlátozzák, mit nézhet egy NON-ASSISTED állomás a verseny alatt. A ContestScope például a bejelentett kategória szerint elrejti a sávrészleteket. Ellenőrizze a verseny szabályzatát.

### Biztonsági mentés

**Cartella di copia (anche cloud)** (Másolási mappa, felhőben is): például a OneDrive vagy a Dropbox mappája, vagy egy pendrive. Írja be, vagy válassza ki a **Sfoglia…** (Tallózás…) gombbal. A napló 10 QSO-nként és 10 percenként új fájlba másolódik, `… .copia-data-ora.yalog`; minden naplónak az utolsó 5 másolata marad meg.

Ha nincs ilyen mappa, új verseny megnyitásakor felül egy sárga csík ajánlja fel: **Scegli la cartella…** (Mappa kiválasztása…), **Non chiedermelo più** (Ne kérdezze többet) vagy **Chiudi** (Bezárás) (**Senza cartella** (Mappa nélkül) jelölőnégyzet). Ha a másolás többé nem sikerül, például mert a pendrive levált, a csík az okkal együtt jelzi, amíg helyre nem áll; a megnyitott naplóhoz nem nyúl.

### Club Log

Az **Invia i QSO a Club Log** (QSO-k küldése a Club Lognak) beállítással minden frissen rögzített QSO a **DXpedition** versenyben megy a clublog.org-ra; az **Anche nei contest** (Versenyekben is) beállítással minden versenyben. Hálózat nélkül a QSO-k sorban várnak, és a hálózat visszatérésekor mennek el. Ha a Club Log elutasít egy QSO-t, az alsó sáv megmondja, melyiket és miért, a többi pedig továbbra is kimegy. Kell hozzá **E-mail**, **Password** (Jelszó; inkább a Club Log «Application Password»-je), **Nominativo del log** (A napló hívójele; üres = a megnyitott versenyé) és **Chiave API** (API-kulcs), amelyet a Club Log a helpdeskjénél kérve ad ki.

A **File › Invia tutto il log a Club Log** (Fájl › A teljes napló elküldése a Club Lognak) a teljes naplót egy fájlban küldi el: az első küldéshez vagy hosszú hálózatkiesés után. Az IAC-ben, csoportban csak egyetlen hívójel QSO-i mennek ki (12. fejezet).

### QRZ.com

**Cerca i nominativi su QRZ** (Hívójelek keresése a QRZ-n): rövid gépelési szünet után a mező alatt megjelenik a név, a város, a lokátor, a QSL manager és a LoTW. Teljes adatok a QRZ XML-előfizetéssel; nélküle csak egy részük. **Invia i QSO al logbook QRZ** (QSO-k küldése a QRZ logbookba; DXpedition, vagy versenyekben is) a **Chiave API del logbook** (Logbook API-kulcs) használatával, amely a qrz.com logbook-beállításaiból másolható ki. Az IAC-ben, csoportban csak a tulajdonos QSO-i mennek ki maguktól (12. fejezet).

> ℹ Megjegyzés: A hívójel-adatbázisokat tiltó versenyekben (WRTC) a check partial csak a már megdolgozott hívójeleket használja, az N+1 és a QRZ ki van kapcsolva.

**LoTW és QRZ a verseny után.** A **File › Invia i QSO a LoTW e QRZ…** (Fájl › QSO-k küldése a LoTW-re és a QRZ-re…) a megnyitott napló még el nem küldött QSO-it küldi el a két szolgáltatásnak. Minden versenyre és az állomásnaplóra is érvényes. Jelölje be, hová küldje, és nyomja meg az **Invia** (Küldés) gombot; minden tétel alatt megjelenik az eredmény, a naplóban pedig megmarad, hogy mi ment már el. Az IAC-ben, csoportban csak az éppen soros operátor QSO-i mennek ki (12. fejezet).

- A **LoTW** az ARRL **TQSL** programján keresztül működik, amelynek a tanúsítványával együtt telepítve kell lennie. Válassza ki a **Station Location** beállítást (a naplóban használt hívójelhez kell tartoznia). A tanúsítvány jelszavát, ha van, a TQSL kéri.
- A **QRZ.com** a **Chiave API del logbook** (Logbook API-kulcs) megadását kéri, amely a qrz.com logbook-beállításaiban található. A QSO-k egyenként mennek el, másodpercenként körülbelül kettő: 1000 QSO nagyjából tíz perc. A **Ferma** (Leállítás) megszakítja; legközelebb onnan folytatja, ahol abbamaradt.

A duplákat és a «Non contare» (Ne számítson) jelölésű QSO-kat nem küldi el. Az elküldés után kijavított QSO visszakerül az elküldendők közé. Az **Invia di nuovo anche i QSO già inviati** (A már elküldött QSO-k újraküldése is) elölről kezdi: a QRZ és a LoTW felismeri az ismétlődéseket.

### QLog

A [QLog](https://github.com/foldynl/QLog) OK1MLG állomásnaplója. Az **Invia i QSO a QLog** (QSO-k küldése a QLognak; Impostazioni › Rete › QLog) beállítással minden rögzített QSO a QLog naplójába is bekerül, minden versenyben (a duplák nem). A **File › Invia tutto il log a QLog** (Fájl › A teljes napló elküldése a QLognak) az egész naplót elküldi, és kihagyja azokat a QSO-kat, amelyek a QLogban már megvannak (azonos hívójel, sáv, üzemmód és perc): ismételhető, nem keletkeznek duplikátumok. Két **Metodi** (Módszer) van:

- **Database (qlog.db)** (Adatbázis): a YA-CONTEST közvetlenül a QLog fájljába ír. Üres **File qlog.db** (qlog.db fájl) = az alapértelmezett: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; más fájlhoz **Sfoglia…** (Tallózás…). Írás előtt a YA-CONTEST ellenőrzi a napló sémaverzióját (a 45-ig kipróbálva) és a szükséges oszlopokat: ha nem ismeri fel őket, nem ír, és ezt jelzi. Bekapcsolt **Copia di sicurezza** (Biztonsági mentés) esetén minden munkamenet első írása előtt a qlog.db-t az eredeti mellé másolja (`qlog.db.yacontest-data-ora.bak`, az utolsó 5 marad meg). A **Prova** (Próba) csak olvasásra nyitja meg a fájlt, és megmutatja a sémáját.
- **UDP (WSJT-X Logged ADIF)**: a YA-CONTEST minden QSO-t úgy küld, ahogy a WSJT-X, az **Indirizzo UDP di QLog** (A QLog UDP-címe; alapértelmezés 127.0.0.1:2237; a QLogban: Beállítások › WSJT-X) címre. Ez a legbiztonságosabb módszer, amíg a QLog nyitva van: a QLog maga rögzíti a QSO-t a saját állomásprofiljával. Ha a YA-CONTEST is a 2237-es porton fogad a WSJT-X-től, változtassa meg a két port egyikét.

Mi megy át: hívójel, dátum és idő, frekvencia, sáv, üzemmód és alüzemmód, riportok, adott és vett csereszöveg (STX/SRX és STX_STRING/SRX_STRING), lokátor és távolság, ha van, CONTEST_ID (a verseny Cabrillo-neve), operátor, az állomás hívójele és lokátora, DXCC-ország, kontinens, CQ- és ITU-zóna (a cty.dat-ból), teljesítmény, megjegyzés. A QLogban oszlop nélküli ADIF-mezők (mint a YA-CONTEST teljes csereszövege) a QLog «fields» mezőjébe kerülnek, és visszajönnek az ADIF-exportjaiban.

> ⚠ Figyelem: Database módszernél nyitott QLoggal a QSO-k azonnal a fájlban vannak, de a QLog naplótáblája nem frissül magától: a QLog akkor olvassa újra a táblát, amikor szűrőt vált vagy keres, amikor a QLogban rögzít egy QSO-t, vagy újraindításkor. A YA-CONTEST csak új sorokat ír, és soha nem nyúl a QLog soraihoz: **a YA-CONTEST-ben végzett javítások és törlések nem jutnak el a QLoghoz** (egyik módszerrel sem); ezeket a QLogban meg kell ismételni.

## 14. Exportálás és a napló beküldése

**File › Esporta** (Fájl › Exportálás) menü:

| Menüpont | Fájl |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = az első QSO napja), Cabrillo 3 a verseny fejlécével és kategóriájával, a bejelentett pontszámmal és a QTC-kkel. Ugyanaz az ablak nyílik meg, mint a **Prepara il Cabrillo per l'invio** (Cabrillo előkészítése beküldésre) menüpontnál |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | sávonként egy fájl (REG1TEST), soha nem különböző sávok ugyanabban a fájlban: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, a választott mappában; ha a kiírás saját nevet kér, azt használja (Romagna: `NOMINATIVO_432F.edi`); az SSB/CW QSO-k üzemmódja a két riportból adódik (2 számjegy = fónia, 3 számjegy = CW): 1 SSB, 2 CW, 3 adás SSB és vétel CW, 4 adás CW és vétel SSB. Vegyes QSO-nál elég a vett riportot kijavítani. Az s, a vagy m végű riportok (59s, 55a) úgy maradnak, ahogy beírta, és nem változtatják meg az üzemmódot |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (QSL-címkék, CSV nyomtatáshoz) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (pontszám-összesítő) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO-k, pontok és szorzók sávonként, duplák, QTC, ODX, pontszám |

A Cabrillo sajátosságai a versenykiírások szerint:

- LOCATION: állam vagy szekció USA és Kanada esetén, «DX» a többieknél; az ARI Sezioni és a 40/80 versenyben az ASC-kód (vagy NM);
- RST a versenyszámban csak akkor, ha a verseny előírja;
- a vett sorszám 3 számjeggyel («7» → «007»);
- az IOTA-hivatkozások kötőjeles formában (EU-031) az IOTA-mezős versenyekben;
- adóoszlop a WRTC, a multi-two és a mult állomást megengedő multi-single esetén;
- CQ WW RTTY: «DX» az USA-n és Kanadán kívüli állomásoknak; IOTA: CATEGORY-DXPEDITION.

**Importálás.** A **File › Importa › Log Cabrillo, ADIF o EDI…** (Fájl › Importálás › Cabrillo-, ADIF- vagy EDI-napló…) előbb összesítőt mutat az összes kiválasztott fájlról: hívójel, dátumok, új és a naplóban már meglévő QSO-k, valamint a figyelmeztetések (másik verseny, másik hívójel, versenyidőn kívül). Az **Importa** (Importálás) gombra a program másolatot készít a naplóról az eredeti mellé, és hozzáadja a QSO-kat, a már meglévőket (azonos hívójel, sáv, üzemmód és perc) kihagyva; ha a fájlban ugyanabban a percben kettő van, a naplóban pedig csak egy, a másik bekerül. A WAE-versenyeknél a Cabrillo-fájlból (az N1MM-éből is) a **QTC-k** is bekerülnek, a vettek és a küldöttek egyaránt, a már meglévők ismétlése nélkül. A **File › Importa › Definizione di contest N1MM (.udc)…** (Fájl › Importálás › N1MM versenydefiníció (.udc)…) hozzáad egy versenyt (a profil `contest` mappájába mentve): ellenőrizze a pontokat és a szorzókat, az UDC nem írja le mindet. A **Modifica › Annulla ultima modifica al log** (Szerkesztés › A napló utolsó módosításának visszavonása) egyszerre eltávolít mindent, a QTC-ket is, a többi munkahelyről is.

**EDI-fájl importálása.** Az összesítőben egy QSO akkor számít a naplóban már meglévőnek, ha az állomás és a sáv azonos, 10 percen belül (ahol az üzemmód számít a dupláknál, a CW és a fónia két QSO). Az `ERROR` sorok kimaradnak.

A napló beküldése a szervezőnek az ő honlapján vagy e-mailben történik, az exportált Cabrillo- (vagy EDI-) fájllal.

### A Cabrillo előkészítése beküldésre

A **File › Prepara il Cabrillo per l'invio…** (Fájl › Cabrillo előkészítése beküldésre…) újra ellenőrzi a naplót, és előkészíti a fájlt, egyetlen ablakban:

- a kiválasztott **kategória** és a többi lehetséges, mindegyiknél a QSO-kkal, a pontokkal, a szorzókkal és a pontszámmal, valamint azzal, hány QSO maradna ki; a **Passa a questa** (Váltás erre) módosítja;
- a **bejelentett pontszám**: az Ön kategóriájáé, nem a teljes naplóé (ha például 20 m-es kategóriában van, a 20 m számít);
- **hová kell küldeni**, és a kiírásból számított határidő: ellenőrizze a verseny webhelyén;
- a **jelzések**: hiányzó adatok (név, e-mail, operátorok), hiányos versenyszámok, 00-s zónák, időn kívüli QSO-k, nem szereplő sávok vagy üzemmódok, és mindaz, amit a szabályzat-ellenőrzés talál. Dupla kattintás egy sorra: a QSO javítása.

A **Salva il Cabrillo…** (Cabrillo mentése…) megírja a fájlt; akkor is menthető, ha maradtak jelzések. A **Ricontrolla** (Újraellenőrzés) újra elvégzi a számítást. A **Log inviato** (Napló beküldve) a naplóban megjelöli, hogy elküldte, és újbóli megnyomásra törlődik; az EDI-naplók ablakában is megvan.

A **File › Quale categoria?…** (Fájl › Melyik kategória?…) csak a kategóriák összehasonlítását mutatja, verseny közben is. Az ellenőrzés ott vagy a **Dati e categoria** (Adatok és kategória) ablakban kapcsolható ki: ekkor a bejelentett pontszám a teljes naplóé.

**Még beküldendő naplók.** Induláskor egy ablak emlékeztet azokra a befejezett versenynaplókra, amelyek még nincsenek beküldöttként megjelölve, a határidővel és a hátralévő idővel (a határidő után még 7 napig): **Apri il log** (Napló megnyitása), **Log inviato** (Napló beküldve) vagy **Ricordamelo la prossima volta** (Emlékeztessen legközelebb). Ugyanabban az ablakban vagy a **Dati e categoria** (Adatok és kategória) alatt kapcsolható ki.

### Az EDI naplók előkészítése beküldésre

A **File › Prepara i log EDI per l'invio…** (Fájl › EDI naplók előkészítése beküldésre…) azonnal ír egy EDI fájlt minden megdolgozott sávhoz a `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` mappába (a hordozható változatban: `profilo/EDI`; a **Cambia cartella…** (Mappa módosítása…) gombbal másikat választhat), valamint a `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt` jelentést, és úgy ellenőrzi őket, ahogy a kiértékelő robotok (IARU/ARI robot, VHFcc, UBN-jelentések). Felül a sávonkénti összesítő: QSO-k, duplák, pontok, pontszám, ODX, szekció és kategória. Alatta a megjegyzések, sávonként és elöl a hibák: hiányzó, érvénytelen vagy 4 karakteres lokátorok; az adatbázisokban (call history, MasterVHF, CALL3, vhf.csv: mindkettő látszik) lévőtől vagy az ugyanazon állomás által másik sávon megadottól eltérő lokátor; az Önével azonos lokátor; a fájl sávján kívüli frekvencia; jelöletlen duplák; a dátumokon kívüli vagy a verseny időtartamánál hosszabb QSO-k; hiányzó, nem numerikus, ismétlődő vagy hézagos RST-k és sorszámok; az RST-kkel nem egyező üzemmódkód; érvénytelen hívójelek; hiányos fejléc (PCall, PWWLo, PSect, PBand, RName, e-mail az RHBBS-ben, operátorok a többoperátoros kategóriában, TName); újraszámolt pontok, összegek és ODX; szokatlan távolságok a mikrohullámokon. Európában a lokátor a verseny alatt nem változik: a más lokátorral küldött QSO, vagy a különböző sávok eltérő PWWLo-jú fájljai hibák. Egy megjegyzésre kattintva kijelölődik a QSO a naplóban (dupla kattintás a naplóban a javításhoz); utána **Ricontrolla e riscrivi** (Újraellenőrzés és újraírás). Ha a versenykiírás szekciója nincs kiválasztva, az ablak jelzi, és a **Dati e categoria…** (Adatok és kategória…) segítségével kiválasztható. Az **Apri cartella** (Mappa megnyitása) megmutatja a verseny webhelyére feltöltésre kész fájlokat. Ha kézzel módosított egy EDI-fájlt, a program nem írja újra magától, hanem megkérdezi: **Tieni il mio** (Az enyém marad) vagy **Riscrivi** (Újraírás). A megtartott fájl akkor is változatlan marad, ha később javítja a naplót; a **Ricontrolla e riscrivi** (Újraellenőrzés és újraírás) újra megkérdezi.

**Hová kell küldeni.** Felül látható a cím, ahová a naplókat küldeni kell, a határidő és a kiírás megjegyzései, az **Apri** (Megnyitás) gombbal, amely a webhelyre vagy a levelezőbe visz. A program magától semmit sem küld el. Ha a sávok határideje különböző napokra esik, az **Entro il** (Határidő) oszlop minden sáv mellett a saját dátumát mutatja; felül és az induláskori emlékeztetőben a legközelebbi látszik. Az IAC-ben, csoportban operátoronként és sávonként egy fájl van (12. fejezet).

**Szekció és állomásadatok.** A szekció sávonként választható a táblázatban. A **Stazione per banda…** (Állomás sávonként…) minden sávhoz tárolja a teljesítményt, az antennát, a magasságot és a rádiót, és minden versenyre érvényes; az üres mező az állomás közös adatát veszi át. Ha a fájlba írt operátorok nem azok, akik a QSO-kat készítették, egy sor jelzi, és az **Usa chi ha fatto i QSO** (A QSO-k készítőinek beírása) rendbe teszi; az **Elenco della stazione** (Az állomás listája) visszatér az előzőhöz. A sávonkénti választások csak arra a naplóra érvényesek; ha a **Dati e categoria** (Adatok és kategória) ablakban módosítja a szekciót vagy az operátorokat, az újak érvényesek minden sávon.

**0 pontos QSO-k.** A «Non contare» (Ne számítson) QSO-k `ERROR` sorként mennek ki. A verseny vége után, a kategória 6 óráján túl, lokátor nélkül, vagy 6 karakter helyett 4 karakteres lokátorral készültek a fájlban maradnak 0 ponttal, az összegeken kívül.

Az ellenőrzés jelzi még: a még nem látott, de ugyanabból a lokátorból ismerthez majdnem azonos hívójelet, az állomás megszokottjától eltérő lokátort, a 14 karakternél hosszabb hívójeleket, a 75 karakternél hosszabb sorokat, az ékezetes betűket, a fejléc ismétlődő vagy rossz sorrendű elemeit.

### Statisztika és naplóellenőrzés

A **Fájl › Statisztika és naplóellenőrzés…** közzétehető weboldalakat készít: pontszám, QSO óránként és sávonként, földrészek, szorzók, országok és nagyítható térkép a DXCC-országokkal, call area-kkal, négyzetekkel és IOTA-csoportokkal. A lokátoros versenyekben a távolságok és a legtávolabbi QSO-k is szerepelnek. Az oldalak internet nélkül is megnyílnak, és változtatás nélkül átmásolhatók bármely tárhelyre.

**A megnyitott verseny**: a saját naplója oldala.

**Naplómappa**: több állomás Cabrillo-, EDI- vagy `.yalog` naplói, például amelyeket egy verseny rendezője kapott. A program felismeri a versenyt, újraszámolja a pontszámokat, és minden QSO-t megkeres az ellenállomás naplójában. A lehetséges eredmények:

| Eredmény | Jelentés |
|---|---|
| visszaigazolt | a két napló egyezik |
| nem ellenőrizhető | a másik állomás nem küldött naplót: a QSO érvényes |
| hibás hívójel | a QSO egy majdnem azonos hívójelű állomás naplójában van: törölve |
| hibás versenyszám | a beírt versenyszám nem az, amit leadtak: törölve |
| nincs a másik naplóban | a másik állomás küldött naplót, de a QSO nincs benne: törölve |
| eltérő sáv | a két állomás más sávra írta: törölve |
| eltérő időpont | a két időpont túl messze van: a QSO érvényes, figyelmeztetéssel |
| nem megengedett | időn kívül, a versenyben nem szereplő sávon vagy a kiírás szerint tiltott: törölve |

A megengedett időeltérés és a büntetés az ablakban választható. Az RST-t nem veti össze. A WAE QTC-sorait nem ellenőrzi keresztbe. A rangsor a program számítása, nem a verseny hivatalos eredménye.

**Ugyanazon verseny 2–4 naplójának összehasonlítása**: egy oldal a pontszámmal és a QSO-kkal óráról órára, a QSO-kkal és szorzókkal sávonként, a szünetekkel és a csak egyikük által megdolgozott állomásokkal. Minden állomásnál felsorolja a kimaradt szorzókat, az időponttal és azok hívójelével, akik megdolgozták őket. A saját, különböző évekből való naplói is megfelelnek. Az oldal az összes összehasonlított napló QSO-it tartalmazza: csak a készítőik hozzájárulásával tegye közzé.

Az egyes állomások térképe alatt a **Verseny visszajátszása** az összeköttetéseket érkezésük sorrendjében mutatja; a csúszkával adott időpontra lehet ugrani.

CW-versenyekben az ellenőrzés a leggyakrabban rosszul vett karaktereket is felsorolja, például 5 helyett H beírva: mindenki a sajátjait a privát jelentésben kapja, az összesített a kezdőoldalon van.

Az eredmény a `Documenti/YA-CONTEST/statistiche` mappába kerül: a `sito` mappa közzétehető; a `rapporti-privati` mappában állomásonként egy fájl van a hibáival, és **nem szabad közzétenni**: mindenkinek a sajátját kell elküldeni. Az oldalakon nincsenek nevek, e-mail-címek, postacímek és pontos állomáslokátorok, csak a négyzet (JN70).

Az IOTA-csoportok akkor jelennek meg a térképen, ha letöltötte a listát (**Beállítások › Adatbázisok**): a kiválasztott sávon megdolgozottak kitöltve, a más sávokon megdolgozottak csak körvonallal. Az oldalakra csak a megdolgozott csoportok kerülnek, a lista nem.

Ugyanez ablakok nélkül, parancssorból:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

Az első parancshoz csak a `--statistiche` kell, a másodikhoz két napló; a többi elhagyható.

## 15. Beállítások, ablakról ablakra

### A munkahely sávjai

Minden PC-n az első alkalommal magától nyílik meg, verseny közben soha, és újra megnyitható itt: **Impostazioni › Bande di questa postazione…** (Beállítások › A munkahely sávjai…) (az **Aiuto** (Súgó) menüből is). Jelölje be azokat a sávokat, amelyeket innen használhat: a többi eltűnik a gombok közül, a spotfigyelmeztetésekből és a táblázatokból, de nincs letiltva.

- Ha a rádió nem kiválasztott sávra vált, a program követi, rögzít, és egyszer jelzi, **Aggiungila** (Hozzáadás) vagy **Nascondi** (Elrejtés) gombbal.
- A már naplózott QSO-k mindig látszanak és számítanak.
- Ha válasz nélkül zárja be az ablakot, minden sáv megmarad.
- Ha mindig mindent látni akar, kapcsolja ki: **Impostazioni › Nascondi le bande che questa postazione non usa** (Beállítások › A munkahely által nem használt sávok elrejtése).

### Vezetett ellenőrzés

Új telepítésnél az első induláskor magától megnyílik; aki frissít, az ehelyett egyetlen alkalommal rövid útmutatót lát, csak az **új beállításokkal**. Verseny közben nem nyílik meg. Bármikor újra megnyitható: **Aiuto › Verifica guidata delle impostazioni…** (Súgó › Beállítások vezetett ellenőrzése…), a rövid pedig: **Aiuto › Opzioni nuove di questa versione…** (Súgó › A verzió új beállításai…). Csak azok a lépések látszanak, amelyek az Ön sávjaihoz és készülékeihez kellenek; a **Mostra tutto** (Mindent mutat) mind a 16-ot megmutatja:

| Lépés | Mit ellenőriz |
|---|---|
| Lingua (Nyelv) | a menük és az ablakok nyelve |
| Stazione (Állomás) | hívójel és lokátor |
| Bande di questa postazione (A munkahely sávjai) | az erről a PC-ről használt sávok, és hogy a VHF-modul magától megnyílik-e |
| Radio (Rádió) | CAT-kapcsolat, a «frekvencia és üzemmód beolvasása» próbával (csak olvas) |
| Trasmissione (Adás) | PTT, CW és RTTY, adáspróbával |
| Audio (Hang) | a rádió hangkártyája, szintméréssel (csak hallgatás) |
| Messaggi F1–F6 (F1–F6 üzenetek) | az első hat üzenet |
| Avvisi in gara (Figyelmeztetések verseny közben) | nem megengedett üzemmód vagy sáv, a verseny vége, már megdolgozott hangok szürkén |
| Contest VHF (VHF-versenyek) | lokátorok, félbemaradt QSO-k, hely a CQ-hoz és a VHF-modul varázslója |
| Cluster e rete (Cluster és hálózat) | cluster, online pontszám és a többi szolgáltatás |
| Rotore e amplificatore (Forgató és erősítő) | csak ha a PC-ről vezérli őket: az egyes forgatók sávjai, végállás, tiltott szektorok és a 10°-os próba |
| Banche dati e ora (Adatbázisok és óra) | cty.dat, MASTER.SCP és a PC órája |
| Copia di sicurezza (Biztonsági mentés) | a napló másolatainak mappája |
| Aggiornamenti (Frissítések) | keresse-e és telepítse-e őket magától |
| Funzioni facoltative (Választható funkciók) | szabad bevitel, a riportokat átugró Szóköz, az utolsó 30 másodperc visszahallgatása, távoli spotok elrejtése: alapértelmezés szerint mind kikapcsolva |
| Riepilogo (Összefoglalás) | mi maradt ellenőrzésre |

Minden lépés mellett ✓ (rendben), **!** (ellenőrizendő) vagy **–** (nem használt) áll. Az **Avanti** (Tovább; az Enter is) és az **Indietro** (Vissza) lépteti; a **Salta questo passo** (Lépés kihagyása) továbbmegy, és az összefoglalás emlékeztet rá; a **Finisci dopo** (Befejezem később; vagy Esc) bezárja, és a következő induláskor onnan folytatódik; a **Non mostrarla più** (Ne mutassa többet) kikapcsolja. A választások ugyanazok, mint e fejezet ablakaiban: az útmutató ugyanazokat az ablakokat nyitja meg. Az első induláskori megjelenés itt is kikapcsolható: **Impostazioni › Verifica guidata al primo avvio** (Beállítások › Vezetett ellenőrzés az első induláskor). A rövid útmutatóban a **Finisci dopo** (Befejezem később) megjegyzi a lépést, de nem nyílik meg magától: az **Aiuto** (Súgó) menüben találja. Kikapcsolása: **Impostazioni › Opzioni nuove dopo un aggiornamento** (Beállítások › Új beállítások frissítés után).

> ⚠ Figyelem: A **Trasmissione** (Adás) lépésben a TUNE gomb valóban ad, a kiválasztott másodpercekig. Előbb csatlakoztasson műterhelést, vagy állítsa a teljesítményt minimumra, az antennája sávjának egy szabad frekvenciáján. Csak kattintásra vagy a szóközbillentyűre indul, Enterre soha; az Esc leállítja. A **Rotore e amplificatore** (Forgató és erősítő) lépésben a **Prova: gira di 10°** (Próba: forgatás 10°-kal) gomb valóban mozgatja az antennát, csak kattintásra; a **STOP** leállítja.

### Állomás (Stazione)

| Mező | Mit csinál |
|---|---|
| Nominativo (hívójel) | az Ön hívójele |
| Locatore (6 caratteri) (lokátor, 6 karakter) | távolságokhoz, azimutokhoz és URH-versenyekhez |
| Zona CQ, Zona ITU (CQ-zóna, ITU-zóna) | minden változtatáskor a hívójelből (cty.dat) adódnak; csak akkor módosítsa, ha másik zónából forgalmaz |
| Sezione / stato (ARRL, RAC…) (szekció / állam) | állam vagy szekció USA és Kanada esetén; mindenki másnak «DX», magától kitöltődik |
| Provincia (megye) | az olasz megye rövidítése (pl. NA): ARI DX, 40/80, olasz versenyek |
| Codice ASC Sezione ARI (ARI-szekció ASC-kódja) | pl. C08: a LOCATION mezőbe kerül az ARI Sezioni és a 40/80 versenyben; üres = nem tag (NM) |
| Club e numero socio (klub és tagszám) | klubversenyekhez (pl. INORC 123, MF 456); üres = sorszám |
| Riferimento IOTA (IOTA-hivatkozás) | csak ha szigetről forgalmaz (pl. EU-031) |
| Potenza (W) (teljesítmény, W) | |
| Antenna (antenna) | |

OK-ra a verseny újranyílik, és a pontok újraszámolódnak.

### Rádió, billentyűző és hang (Radio, keyer e audio)

**Radio (CAT con Hamlib)** (Rádió, CAT Hamlibbel)

| Mező | Alapértelmezés | Mit csinál |
|---|---|---|
| Collegamento (csatlakozás) | nessuna radio | 10. fejezet |
| Radio (rádió) | | modell a Hamlib listájából |
| Porta COM del CAT (CAT COM-port) | | csak COM/USB porthoz |
| Indirizzo IP della radio (a rádió IP-címe) | | csak LAN-hálózathoz |
| Porta di rete (hálózati port) | 0 | 0 = szabványos (Icom 50001, Kenwood 60000) |
| Utente della radio (a rádió felhasználója) | | Icom: a rádió Hálózat menüjének felhasználója; Kenwood: rendszergazda vagy KNS-felhasználó |
| Password della radio (a rádió jelszava) | | |
| Audio dalla rete (hang a hálózatról) | ki | hangvétel és -adás LAN-on |
| Account Kenwood (Kenwood-fiók) | rendszergazda | kikapcsolva = regisztrált KNS-felhasználó (a TS-990S-nek csak egy fiókja van) |
| Velocità (sebesség) | 19200 | a CAT-port baudsebessége |
| Porta condivisa (ponte interno) (közös port, belső híd) | be | szükséges, ha a CAT, a PTT és a billentyűzés ugyanazon a porton van |
| Indirizzo rigctld (rigctld-cím) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Hamlib-mappa) | üres | üres = libhamlib a program mappájában és a szabványos útvonalakon |
| DATA significa (A DATA jelentése) | a verseny szerint | mit jelent a rádió DATA üzemmódja: a verseny szerint, RTTY vagy SSB (10. fejezet) |
| Se il CAT cade (Ha megszakad a CAT) | be | piros frekvencia, a sáv megerősítése az első QSO-nál, és ellenőrizendőként megjelölt QSO-k (10. fejezet) |

**Tasto Invio** (Enter billentyű; 5. fejezet)

| Mező | Alapértelmezés | Mit csinál |
|---|---|---|
| Con Invio (Enterrel) | ESM | ESM, mint az N1MM-ben, vagy CT/QARTest stílus |
| Scrittura libera (Szabad bevitel) | ki | a teljes QSO a hívójelmezőben, tetszőleges sorrendben (5. fejezet) |
| Con Spazio (Szóközzel) | ki | a Szóköz átugorja a már beírt riportokat (59, 599); a Tab mindig minden mezőn végighalad |
| Run/S&P automatico (Automatikus Run/S&P) | be | az F1 RUN-ba tesz, a VFO-t a CQ-ról elforgatva S&P-re vált; csak HF-en |
| Cambio di stazione in S&P (Állomásváltás S&P-ben) | be | a VFO forgatásakor a még nem hívott hívójel törlődik a mezőből; csak HF-en, CW-ben és RTTY-ben 300 Hz, fóniában 1 kHz fölött |
| Paese sconosciuto (Ismeretlen ország) | be | figyelmeztet, ha a cty.dat nem ismeri a hívójelet |
| Con e senza /P (/P-vel és anélkül) | be | figyelmeztet, ha az állomás /P, /QRP, /M, /A jelzéssel vagy anélkül már a naplóban van |
| Manca un pezzo (Hiányzik egy rész) | be | ESM-mel RUN-ban, lokátoros versenyekben az Enter csak azt kéri, ami hiányzik: LOC? vagy NR? |
| Doppi in RUN (Duplák RUN-ban) | be | ESM-mel az Enter a duplákat is megdolgozza; kikapcsolva a «QSO B4» szövegű billentyűt küldi (alapértelmezés: F7) |
| Modo o banda non ammessi (Nem megengedett üzemmód vagy sáv) | be | figyelmeztetés a mezők alatt, az aktuális sávot nézve; a QSO így is rögzül |
| Fine della gara (A verseny vége) | be | visszaszámlálás az utolsó 15 percben; az utána készült QSO-k 0 pontot érnek |
| QSO a metà in VHF (Félbemaradt QSO-k VHF-en) | be | 50 MHz-től felfelé az Alt+A a «Da finire» (Befejezendő) listára teszi őket |
| Operatori in gruppo (Csoportos operátorok) | be | az IAC-ben az «Operatore» (Operátor) sor a mezők alatt és az újra megdolgozandó állomások (12. fejezet) |
| Locatore mai sentito (Sosem hallott lokátor) | be | megjelöli a javasolt, de meg nem erősített lokátorú QSO-kat |
| Locatore e paese (Lokátor és ország) | be | figyelmeztet, ha abban a négyzetben nem ismert állomás abból az országból; a Holdon keresztüli versenyeken nem |
| Nominativi in attesa in CW (Várakozó hívójelek CW-ben) | ki | RUN-ban, várakozó hívójelnél, az Enter egyetlen üzenettel lezárja a QSO-t, és hívja a következőt |
| QSO incompleto (Hiányos QSO) | figyelmeztet, hogy a QSO nem érvényes | Ctrl+Enterrel: kérdez, vagy ment, és a szám elhasználódik |

**Trasmissione** (Adás)

| Mező | Alapértelmezés | Mit csinál |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (PTT → CW késleltetés, ms) | 50 | 0–1000; sávonként a Sávtáblázatban módosítható |
| Ritardo PTT → RTTY (ms) (PTT → RTTY késleltetés, ms) | 150 | 0–2000 |
| Coda del PTT (ms) (PTT-utánfutás, ms) | 30 | 0–2000; sávonként a Sávtáblázatban módosítható |
| Trasmissione letta dalla radio (Adásállapot a rádióból) | be | megkérdezi a rádiótól, hogy éppen ad-e, a mikrofon PTT-jével vagy a pedállal is; kapcsolja ki, ha a rádió mindig adásban lévőnek látszik |
| IC-9700: MAIN e SUB (IC-9700: MAIN és SUB) | be | a napló, a számok és a forgató a MAIN-en marad (10. fejezet); kikapcsolva a rádión kiválasztott vevőt követik |
| Tempo massimo di trasmissione (s) (Leghosszabb adásidő, s) | 120 | 0–3600; leállítja a program adásban maradt üzeneteit és PTT-jét. 0 = nincs korlát, 15 alatt 15 érvényes (10. fejezet) |
| Porta PTT (DTR/RTS) (PTT-port) | üres | 10. fejezet |
| Manipolazione CW (CW-billentyűzés) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (CW / Winkeyer port) | üres | üres = a PTT portja, ha a PTT egy másik port DTR/RTS vonalán van (kétvonalas interfész: DTR = CW, RTS = PTT), egyébként a CAT portja |
| Velocità CW (WPM) (CW-sebesség) | 28 | 10–60; utána PgUp/PgDn billentyűvel változtatható |
| Peso del CW (CW-súlyozás) | 50 | 25–75 |
| Audio e PTT via TCI (hang és PTT TCI-n) | ki | SunSDR / ExpertSDR: hangüzenetek, AFSK és TUNE RTTY-ben TCI-n keresztül, PTT-vel együtt |
| Indirizzo TCI (host:porta) (TCI-cím) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE, másodperc) | 5 | 1–60 |
| Numeri tagliati in CW (rövidített számok CW-ben) | solo 5NN | «solo 5NN» (csak 5NN), «5NN, 0 → T», «5NN, 0 → T, 9 → N» az adott sorszámban (pl. 001 → TT1) |
| Trasmissione RTTY (RTTY-adás) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (FSK-port) | üres | 8. fejezet |
| Tono mark (Hz) (mark-hang, Hz) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter** (Transzverter): Beacon (alapértelmezés szerint be), a **Tabella per banda…** (Sávtáblázat…) gomb (minden sáv transzvertere, erősítője, PTT-időzítése és előerősítője), SDR a rádió KF-jén és az SDR transzvertere: 10. fejezet.

**Filtri della radio** (A rádió szűrői)

| Mező | Alapértelmezés | Mit csinál |
|---|---|---|
| Filtro per ogni modo (szűrő minden üzemmódhoz) | be | minden üzemmódváltáskor a rádió az adott üzemmód szűrőjét kapja |
| CW, stretto / largo (Hz) (CW, keskeny / széles, Hz) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, keskeny / széles, Hz) | 250 / 500 | 200–3000, a hangok körül |
| SSB, stretto / largo (Hz) (SSB, keskeny / széles, Hz) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (CW-vétel)

| Mező | Alapértelmezés | Mit csinál |
|---|---|---|
| Decodificatore CW (CW-dekóder) | be | CW-szöveg a hangbemenetről |
| DeepCW | be, ahol elérhető | szürke, ha a modell vagy az ONNX Runtime hiányzik (Windows 7-es csomag) |
| Numeri abbreviati (rövidített számok) | be | a vett sorszámban N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (a rádió CW-szűrője, Hz) | 500 | akkor használt szélesség, ha a rádió nem közli a sajátját: a dekóder ebben keres, a vízesés ezt mutatja |
| Pitch CW (Hz) (CW-hangmagasság, Hz) | 600 | a rádión beállított vételi CW-hangmagasság |
| Nominativo dal decodificatore (hívójel a dekóderből) | be | S&P-ben a felismert hívójel magától az üres mezőbe kerül; RUN-ban csak javaslat |
| Decodifica guidata da MASTER.SCP e call history (MASTER.SCP és call history által vezetett dekódolás) | be | a dekóder és a skimmerek hívójelei (CW és RTTY) összevetve a MASTER.SCP-vel, a call historyval, a naplóval és a band mappel; a bizonytalanok «?»-lel, a vett szöveg soha nincs átírva |
| Skimmer audio (banda passante del ricevitore) (hang-skimmer, a vevő áteresztősávja) | be | egyszerre dekódolja a rádió szűrőjén belüli összes CW-t, és a band mapbe teszi őket (SKM) |
| Canali dello skimmer audio (a hang-skimmer csatornái) | 8 | egyszerre dekódolt jelek (1–16) |
| SNR minimo dello skimmer audio (dB) (a hang-skimmer minimális SNR-je, dB) | 10 | 4–30; alacsonyabb = több gyenge jel, de több hiba |

**Audio** (Hang): **Ingresso (dalla radio)** (Bemenet, a rádióból) és **Uscita (verso la radio)** (Kimenet, a rádió felé), alapértelmezés szerint az alapértelmezett hangkártyák. Ezután a **riduzione del rumore in SSB** (zajcsökkentés SSB-ben; RNNoise, alapból ki), az **Uscita per l'ascolto** (Kimenet a hallgatáshoz: **a PC** fejhallgatója vagy hangszórói; a megtisztított hang csak ott hallható, a rádión nem; a visszahallgatáshoz ki kell választani), a **Miscela** (Keverés, 70 %) és a **Riserva audio** (Hangtartalék, 30 ms), a **Riascolto degli ultimi 30 secondi** (Az utolsó 30 másodperc visszahallgatása; alapból ki) és a **Registratore dei QSO** (QSO-felvevő): 9. fejezet.

**Schermo** (Képernyő): **Disegno software** (Szoftveres rajzolás) fekete ablak, villogás vagy lefagyás esetén régi videóillesztőkkel; a következő indítástól érvényes.

**Amplificatore** (Erősítő): Modello (modell), Porta COM dell'ampli (az erősítő COM-portja), Velocità (sebesség; 0 = a modell szabványos értéke), Indirizzo IP (IP-cím; hálózati erősítő; üres = COM-port), Porta di rete (hálózati port; 0 = szabványos), Banda automatica (automatikus sáv; alapértelmezés szerint be), Pannello SPE Expert (SPE Expert panel; alapértelmezés szerint be).

**SO2R (dispositivo OTRSP)** (SO2R, OTRSP eszköz): Dispositivo (eszköz; alapértelmezés nincs), Porta COM del dispositivo (az eszköz COM-portja), Velocità (sebesség; 9600), Cuffie (fejhallgató; alapértelmezés csak a fókuszban lévő rádió), Banda al dispositivo (sáv az eszköznek; kikapcsolva) és a **Prova manuale…** (Kézi próba…) gomb. Részletek a 10. fejezetben, «SO2R: OTRSP eszköz».

**Antennaforgatók**: külön ablak (**Beállítások › Antennaforgatók…**), az Opciók füllel (automatikus forgatás, nyalábon kívüli figyelmeztetés, tiltott szektorok pirossal) és négy Forgató füllel (10. fejezet).

### Hálózat (Rete)

| Szakasz | Mezők |
|---|---|
| Cluster / RBN / skimmer | Cluster (lista vagy saját cím), Indirizzo tuo n. 1 e n. 2 (1. és 2. saját cím), Connetti all'avvio (csatlakozás induláskor) |
| Band map (sávtérkép) | sorrend, szabad helyek színnel és távolságokkal; Tieni gli spot scritti da persone (Kézzel írt spotok megtartása, 30 perc) és Tieni gli spot automatici (Automatikus spotok megtartása, 30 perc), 5 és 240 között; a CQ távolsága 50 MHz-től felfelé egy gyenge hangtól (3000 Hz) és egy nagyon erőstől (10000 Hz); Frequenza di chiamata (Hívófrekvencia; figyelmeztetés, be); Távolság az «Elrejtés … km-en túl» szűrőhöz (800) (11. fejezet) |
| Altri programmi (más programok) | Messaggi UDP come N1MM, Destinazione e RadioInfo subito oltre (Hz) (UDP-üzenetek mint az N1MM-ben, célcím és RadioInfo azonnal e fölött (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (másik PC-ről; ki), Porta UDP (UDP-port), Indirizzo multicast (multicast-cím) |
| Punteggio online (online pontszám) | Questo contest (ez a verseny), Tutti i contest (minden verseny), Ogni (minuti) (gyakoriság, perc), contestonlinescore.com Nominativo e Password COSB adatokkal (COSB hívójel és jelszó), contestscope.com, contest.run Utente e Password adatokkal (felhasználó és jelszó), Altri server (egyéb szerverek) Utente e Password adatokkal, Ultimo invio (utolsó küldés) és Invia ora (küldés most) |
| Aggiornamento automatico (Automatikus frissítés) | Cerca da solo le versioni nuove (Az új verziók automatikus keresése); Versione nuova (Új verzió: letöltés, és telepítés a program bezárásakor); Questa installazione (Ez a telepítés): típus, utolsó ellenőrzés és az esetleges kézi parancs (2. fejezet) |
| Backup (Biztonsági mentés) | Cartella di copia (Másolási mappa); Senza cartella (Mappa nélkül: ajánlja fel új verseny megnyitásakor); Log di una versione più nuova (Újabb verzió naplója; figyelmeztetés, be) |
| Club Log | Invia i QSO (QSO-k küldése), Anche nei contest (versenyekben is), E-mail, Password (jelszó), Nominativo del log (a napló hívójele), Chiave API (API-kulcs) |
| QRZ.com | Cerca i nominativi (hívójelek keresése), Utente (felhasználó), Password (jelszó), Invia i QSO al logbook (QSO-k küldése a logbookba), Anche nei contest (versenyekben is), Chiave API del logbook (logbook API-kulcs) |
| QLog | Invia i QSO a QLog (QSO-k küldése a QLognak), Metodo (módszer: Database vagy UDP), File qlog.db (qlog.db fájl) e Sfoglia (tallózás), Copia di sicurezza (biztonsági mentés), Schemi più recenti (újabb sémák), Indirizzo UDP di QLog (a QLog UDP-címe), Prova (próba) |
| Multi-operatore (több operátor) | Collega più postazioni (munkahelyek összekapcsolása), Questa postazione (ez a munkahely), Nome (név), Indirizzo della principale (a fő munkahely címe), Porta TCP (TCP-port), Parola segreta (titkos szó), PC di fiducia (megbízható PC-k), Regole di trasmissione (adási szabályok), Trasmettitore (adó); Rete caduta (hálózat megszakadt; felső csík, be); TX VIETATO (ADÁS TILTVA; piros mező a napló fölött, be); CQ automatico e QSO degli altri (automatikus CQ és a többiek QSO-i; be) |

A mezők jelentése a 11., 12. és 13. fejezetben olvasható.

### Makrók és hangüzenetek (Macro e messaggi vocali)

A **Macro CW** (CW-makrók) és a **Macro RTTY** (RTTY-makrók) szakasz (mindkettő 12 sor; az RTTY szakaszban az **A capo automatico**, automatikus sortörés is) és a **Fonia (SSB)** (Fónia, SSB), mindegyik **in S&P** (S&P-ben) is (nem kötelező: üres = ugyanaz az üzenet, mint RUN-ban): 6. és 9. fejezet. Egy F gombon jobb kattintással egyetlen üzenet módosítható.

### A menük röviden

| Menü | Menüpontok |
|---|---|
| File | Új verseny, Napló megnyitása, Állomásnapló, Naplómappa megnyitása; **Esporta** (Exportálás: Cabrillo, ADIF, EDI, CSV, QSL-címkék, összesítés); **Importa** (Importálás: Cabrillo-, ADIF- vagy EDI-napló, N1MM-definíció, N1MM-makrók); QSO-k küldése a LoTW-re és a QRZ-re; A verseny másolása az állomásnaplóba; A teljes napló elküldése a Club Lognak; A teljes napló elküldése a QLognak; EDI-naplók előkészítése beküldésre; Cabrillo előkészítése beküldésre; Melyik kategória?; Szabályzat-ellenőrzés; Kilépés (Alt+E); Statisztika és naplóellenőrzés |
| Modifica (Szerkesztés) | Utolsó naplómódosítás visszavonása (Ctrl+Shift+Z); Kijelölt vagy utolsó QSO módosítása (Ctrl+Shift+S); Kijelölt QSO törlése (Del); A kijelölt QSO ne számítson / újra számítson (X-QSO); Kérdezzen törlés előtt igen/nem; A beírt hívójel várólistára tétele (Alt+A); Megjegyzés a folyamatban lévő QSO-hoz (Alt+N); A vett riport módosítása (Alt+V); Az adott riport módosítása (Alt+Shift+V) |
| Visualizza (Nézet) | Szorzók sávonként és üzemmódonként (Ctrl+M); Aktív órák és szünetek (Ctrl+O); A rate alakulása (Ctrl+R); Munkahelyek a hálózaton és üzenetek (Alt+J); Üzenet írása a munkahelyeknek (Alt+G); Pontszám (Alt+S); Band map megjelenítése/elrejtése (Ctrl+A); Panadapter (SDRplay / IC-7610); Napló fent, spektrum lent; VHF-modul megnyitása; Zajcsökkentés SSB-ben (Ctrl+Shift+N); A rádió szűrője keskeny / széles (Ctrl+Shift+F); Térkép URH-versenyekben igen/nem; Naplósorok (mind, utolsó 5, 10, 15, 20); Panelelrendezés; Betűtípusok és méret; **Tema** (Téma: az NBMODES hat témája, valamint az Arancione, a Verde és a Rosso); Sávnyitások (spotok alapján); Hol hallanak (RBN) |
| Impostazioni (Beállítások) | Állomás; A verseny adatai és kategóriája; Operátorok, mindenki saját hívójellel; Vezetett ellenőrzés az első induláskor igen/nem; Új beállítások frissítés után igen/nem; A munkahely sávjai; A munkahely által nem használt sávok elrejtése igen/nem; VHF-modul automatikus megnyitása VHF-versenyekben igen/nem; Rádió, billentyűző és hang; Antennaforgatók; Hálózat; Makrók és hangüzenetek (gombbal a `voce` mappához); **Banche dati** (Adatbázisok: cty.dat és MASTER.SCP letöltése, a `dati` mappa megnyitása, IOTA-lista: letöltési oldal és mappa, adatbázisok újratöltése) |
| Aiuto (Súgó) | Kézikönyv (Shift+F1; keresés a szövegben Ctrl+F, következő találat F3), PDF kézikönyv, Gyorsbillentyűk (Alt+H); Beállítások vezetett ellenőrzése; A verzió új beállításai; A munkahely sávjai; Módosult szabályzatok, Szabályzatok ellenőrzése most; Programfrissítések (Ellenőrzés most, Telepítés most, Visszatérés az előző verzióra, automatikus ellenőrzés, telepítés bezáráskor, tesztverziók); diagnosztikai fájl; Névjegy és köszönetnyilvánítás; Részletes napló |

## 16. Gyorsbillentyűk

| Billentyű | Mit csinál |
|---|---|
| Enter | ESM vagy CT-stílusú rögzítés (5. fejezet); a naplóra kattintás után visszavisz a hívójelmezőbe |
| Ctrl+Enter | akkor is rögzít, ha egy mező nem megy át az ellenőrzésen; hiányos versenyszámnál kérdez (5. fejezet) |
| Szóköz, Tab | következő mező, a riportokat is beleértve; szabad bevitelnél a hívójelmezőben a Szóköz elválasztja a részeket |
| Shift+Tab | előző mező |
| Alt+V / Alt+Shift+V | a vett / adott riportra lép, a második számjegy már kijelölve |
| Ins | az ő hívójele + versenyszám (fóniában F5 + F2); üres mezőnél az utolsó QSO versenyszámát ismétli |
| + (a számbillentyűzeté is) | CT-stílus: F3 (TU) és rögzítés |
| F1–F12 | CW/RTTY-makrók vagy hangüzenetek |
| Esc | leállítja az adást (a TUNE-t és a hangüzenetsort is), bárhol legyen a fókusz |
| Ctrl+F1 / Ctrl+F2 | következő / előző üzemmód a verseny üzemmódjai közül (mint a QARTest) |
| Alt+F1 / Alt+F2 | következő / előző sáv a verseny és e munkahely sávjai közül |
| Alt+F9 / Alt+F10 | CW-sebesség −2 / +2 WPM |
| Ctrl+T | tune (csak CW-ben) |
| Ctrl+Home / Ctrl+End | a napló első / utolsó QSO-ja |
| Alt+E | kilép a programból; verseny közben, adáskor vagy félig beírt QSO esetén előbb kérdez (**Chiudi** (Bezárás) C, **Resta** (Maradás) R) |
| Ctrl+A | megjeleníti vagy elrejti a sávtérképet / clustert |
| Ctrl+O | aktív órák és szünetek (5. fejezet) |
| Ctrl+B / Ctrl+Shift+B | a sáv forgatóit az állomás felé fordítja / minden forgatót leállít |
| Ctrl+Shift+F | a rádió szűrője keskeny / széles CW-ben, RTTY-ben és SSB-ben (10. fejezet) |
| Ctrl+Shift+N | zajcsökkentés SSB-ben (RNNoise) be / ki; csak a PC-hez csatlakoztatott fejhallgatón hallható (9. fejezet) |
| Alt+F3 | spot a clusterbe a mezőben lévő hívójelről; üres mezőnél az utolsó QSO-ról, annak frekvenciájával, ha 10 percnél frissebb |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: a saját hívójel az aktuális frekvencián (megerősítést kér, ahol a program tudja, hogy tilos; a többi versenynél Ön ellenőrizze) |
| Alt+T | parancs a clusternek |
| Alt+N | megjegyzés a folyamatban lévő QSO-hoz (a naplóban marad) |
| Ctrl+Shift+S | szerkeszti a kijelölt vagy az utolsó QSO-t (küldött sorszám) |
| Alt+R / Alt+S / Alt+Z / Alt+M | előhozza a Punti (pontok) panelt (rate, összesítés, zónák, szorzók) |
| Ctrl+R | «Andamento del rate» ablak (A rate alakulása: QSO óránként, legjobb 60/10 perc, előrejelzés, cél) |
| Ctrl+M | a sávonkénti és üzemmódonkénti szorzók ablaka |
| Alt+W | törli a beviteli sort |
| Alt+U | RUN / S&P |
| Ctrl+Q | visszatér a CQ frekvenciájára és üzemmódjára, RUN-ban |
| Alt+A | RUN-ban várólistára teszi a beírt hívójelet, és felszabadítja a mezőt; 50 MHz-től felfelé, ha már válaszolt neki, a befejezendő QSO-k közé teszi |
| Alt+D | csoportban az IAC-ben, nyitott **Copia dal log precedente** (Másolás az előző naplóból) mellett: az első újra megdolgozandó állomás a mezőkbe kerül (12. fejezet) |
| Alt+O / Alt+P / Alt+X | ha a VHF-modul figyelmeztetése látható, a legfelső sorra: Indulás, Válasz, Áthelyezés, Újra vagy Írás a chatbe / 5 perc várakozás (csak sked) / bezárás |
| Alt+Y / Alt+Shift+Y | visszajátssza az utolsó 30 vett másodpercet / fájlba menti (9. fejezet) |
| Alt+J, Alt+I | több operátor: munkahelyek a hálózaton és üzenetek, megnyitás és bezárás (12. fejezet) |
| Alt+G | több operátor: üzenetet ír minden munkahelynek vagy csak egynek |
| Ctrl+Shift+Z | visszavonja a napló utolsó módosítását |
| Ctrl+Z | QTC-munkamenet (WAE-versenyek): vétel, aztán adás, aztán zárva |
| Alt+Q | a WAE QTC-ablaka: vétel, vagy a sorozat küldése Európán kívülről |
| Shift+Alt+Q | «QTC?» kérése CW-ben vagy RTTY-ben |
| Ctrl+K, Alt+K | CW-ben a CW-billentyűzet; RTTY-ben a szabad szöveg mezője |
| Ctrl+↑ / Ctrl+↓ | előző / következő nem dupla, nem bizonytalan és szűrők által el nem rejtett spot (S&P-re vált; adás közben nem) |
| PgUp / PgDn | CW-sebesség ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | forgatás az állomás felé |
| Alt+Shift+L | forgatás, hosszú út |
| Delete (a naplóban) | megerősítés után törli a kijelölt QSO-t |
| Alt+H | a gyorsbillentyűk ablaka (**Aiuto › Tasti rapidi**, Súgó › Gyorsbillentyűk is) |

**Comandi nel campo nominativo** (Parancsok a hívójelmezőben) (mint a QARTestben: beírjuk és Enterrel nyugtázzuk):

| Parancs | Hatás |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | üzemmódot vált |
| BM | megjeleníti vagy elrejti a sávtérképet (= Ctrl+A) |
| RPT / NORPT | automatikus CQ be / ki: bekapcsolt RPT mellett, RUN-ban az F1 (vagy üres mezőnél az Enter) elindítja a CQ-t, amely az üzenet végétől számított 3 s szünet után magától ismétlődik; leáll, amint hívójelet ír, ha frekvenciát vált, Esc-re, másik makróra, S&P-re váltáskor, ha az üzenet nem indul el, vagy NORPT-re |
| RPTn | mint az RPT, n másodperces szünettel (pl. RPT5), ami beállításként megmarad |
| CWABBREV vagy CWA | rövidített számjegyek a CW sorszámban, minden parancs a következő lépésre visz: semmi → 0 = T → 0 = T és 9 = N |
| NOCWABBREV vagy NOCWA | CW sorszám számjegyekkel (az 599 marad 5NN) |
| LEADINGZERO vagy LZ / NOLEADINGZERO vagy NOLZ | CW sorszám vezető nullákkal vagy nélkülük (001 / 1) |
| IMPORTCAB | Cabrillo-, ADIF- vagy EDI-naplót importál |
| RUN / MULT | ez a gép RUN (TX1) vagy MULT (TX2); egyetlen PC-vel az ezután következő QSO-kra érvényes, ha a kategóriában két jel lehet |
| OPON | módosítja az aktuális operátort (bekerül a QSO-kba, a WSJT-X-ből jövőkbe is); másik napló megnyitásakor visszatér az állomáséhoz. Az IAC-ben a csoport operátorát választja ki, aki a saját hívójelét hozza |
| CLEARLOG | törli a napló összes QSO-ját és QTC-jét, miután megerősítésként beírta: CANCELLA. Előtte másolatot készít a napló mellé (az utolsó 5 marad meg): ha a másolás nem sikerül, semmit sem töröl. Több operátoros üzemben csak a fő munkahelyről |
| SAVELOGX | a napló másolata az X meghajtó gyökerébe (csak Windows), pl. SAVELOGE; ha nem sikerül, jelzi |
| egy szám | QSY: frekvencia kHz-ben (vagy csak a kHz az aktuális sávon belül) |

| Egér | Hol | Mit csinál |
|---|---|---|
| kattintás / jobb gomb | üzemmódgomb | következő üzemmód (rövidhullámon az RTTY is) / minden üzemmód |
| jobb gomb | F gomb | megnyitja annak a billentyűnek a makróját, az éppen használt sorozatban (RUN vagy S&P) |
| kattintás | sáv a rádiósávban | QSY arra a sávra |
| kattintás / Ctrl+kattintás | az erősítő állapota | OPER/STBY / riasztások törlése |
| jobb gomb | az erősítő állapota (SPE Expert) | az Expert panelje |
| dupla kattintás | naplósor | a QSO módosítása |
| kattintás / jobb gomb | állomás a «Da finire» (Befejezendő) QSO-k között | visszaállítja a frekvenciát, az üzemmódot és a mezőket / odafordítja az antennát, vagy törli |
| kattintás / jobb gomb | «↺ 30 s» az alsó sávban | visszajátssza az utolsó 30 másodpercet / fájlba menti |
| kattintás | hívójel a Check partialban | a hívójelmezőbe |
| kattintás | spot | QSY, a spot üzemmódja, hívójel, S&P; egy «UP 2» spotra egy második kattintás bekapcsolja a splitet |
| kattintás | «CQ» jel a sávtérképen | visszatér a CQ-hoz, mint a Ctrl+Q |
| kattintás / Shift+kattintás / jobb gomb | Testo ricevuto (vett szöveg) | hívójel / versenyszám / betűk ↔ számjegyek |
| Ctrl+kattintás | hívójel a Testo ricevuto (Vett szöveg) panelen (CW és RTTY) | várakozásba (5. fejezet) |
| jobb gomb | Vett szöveg CW-ben, vagy RTTY-ben a szavaktól távol | «Szöveg törlése» menü |
| jobb gomb | sávtérkép | eltávolítja az egér alatti spotot, a sáv spotjait vagy az összeset; «… országa…» |
| jobb gomb | naplósor | a QSO módosítása |
| Ctrl+jobb gomb | naplósor | annak a QSO-nak a menüje: módosítás, ne számítson, törlés, «… országa…», visszahallgatás; és a látható sorok |
| jobb gomb | a napló üres része | látható sorok; a kijelölt QSO-hoz: módosítás, ne számítson, törlés, «… országa…», visszahallgatás |
| kattintás a − és + jelre, görgő | CW-sebesség a TUNE mellett | ±1 WPM |
| kattintás, görgő | vízesések | 7. és 8. fejezet |

## 17. Versenykiírások: havi ellenőrzés és mellékelt versenyek

### Mellékelt versenyek

A definíciók 435 JSON-fájl a `data/contests/` mappában; a teljes lista Cabrillo-kóddal, üzemmódokkal és a szabályok állapotával a `docs/CONTEST.md` fájlban van. Minden definíció a hivatalos kiírásból származik; a «da verificare» (ellenőrizendő) jelölésűeket (körülbelül ötvenet) a verseny előtt össze kell vetni a kiírással. A megengedett értékek listái (megyék, államok, szekciók, grófságok…) a `data/lists/` mappában vannak; ugyanebbe a mappába tehetők az N1MM `.sec` és a QARTest `.mlt` fájljai.

### Havi ellenőrzés

Havonta egyszer, két perccel az indítás után és zavarás nélkül, a program letölti a versenykiírások hivatalos oldalait (301 versenynek van címe), és összeveti őket az előzővel. Az első ellenőrzés csak a kiinduló állapotot rögzíti.

- **Aiuto › Controlla adesso i regolamenti** (Súgó › Versenykiírások ellenőrzése most): azonnali ellenőrzés (néhány perc).
- **Aiuto › Regolamenti cambiati…** (Súgó › Megváltozott versenykiírások…): az utolsó ellenőrzés dátuma és azok a versenyek, amelyek oldala megváltozott; egy sorra kattintva megnyílik a hivatalos oldal. Ellenőrizze újra a kiírást, és ha kell, a pontokat és a szorzókat.

Ha vannak megváltozott kiírások, az alsó sávban egy üzenet jelzi.

## 18. Problémák és diagnosztikai fájlok

### Hibák

Egy váratlan hiba nem zárja be a programot: az adás leáll, megjelenik az **Errore imprevisto** (Váratlan hiba) figyelmeztetés az okkal, és a munka folytatható.

A hibák a profil `diagnosi` mappájában lévő `errori.log` fájlba íródnak (**Aiuto › Apri cartella della diagnosi**, Súgó › Diagnosztikai mappa megnyitása). 2 MB felett a fájlból `errori.log.1` lesz, és új nyílik.

Az **Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Súgó › Diagnosztikai fájl létrehozása a fejlesztőnek…) egy zip-fájlt ment a választott helyre, a következőkkel:

- `sistema.txt`: verzió, rendszer, processzorok, AVX2, hang, DeepRTTY, DeepCW, verseny, QSO-k, adatbázisok, rádió;
- `errori.log` (és `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: a beállítások jelszavak, kulcsok, e-mail-címek, felhasználók és címek nélkül.

Semmi sem megy el magától: a zipet Ön küldi el, ha akarja.

### Részletes napló

**Aiuto › Registro dettagliato › Acceso** (Súgó › Részletes napló › Bekapcsolva) a `dettaglio.log` fájlba (`diagnosi` mappa) írja, mit csinál a program, időkkel és hibákkal. Alapból ki van kapcsolva: kapcsold be, ismételd meg a hibát, és készítsd el a diagnosztikai fájlt. Ugyanebben a menüben választod ki a témákat (rádió, hang, hálózat, panadapter, verseny), és törlöd a naplót.

A **Minden spot és a band map** témakör a cluster minden sorát, az eldobott spotokat az indokkal, az áthelyezett állomásokat, az SSB? jeleket és a kattintásokat rögzíti. Ez sok sor: ha nincs rá szükség, kapcsolja ki.

Az idők UTC-ben vannak, az egymáshoz közeli azonos sorokat a program megszámolja. Legfeljebb 4 darab 5 MB-os fájl marad meg. A jelszavak, kulcsok és e-mail-címek kimaradnak, a lokátor 6 karakterre rövidül; a hívójelek és az elküldött üzenetek megmaradnak.

Ha a program nem nyílik meg, indítsd a `--verboso` kapcsolóval: az első pillanattól mindent rögzít, csak arra az egy alkalomra. A VHF-modul a `dettaglio-vhf.log` fájlba ír.

### Gyakori problémák

| Probléma | Teendő |
|---|---|
| «il PTT non è pronto» (a PTT nem kész) | a PTT portja hiányzik, vagy a rádió nem válaszol: ellenőrizze a kábelt és a **PTT** beállítást itt: Impostazioni › Radio (Beállítások › Rádió). A következő üzenetnél a program újra megpróbálja |
| «Hamlib non trovata» (Hamlib nem található) | Windows: a Hamlib benne van a csomagban; Linux: telepítse a `libhamlib4` csomagot; macOS: Hamlib Homebrew-ból; vagy adja meg a **Cartella di Hamlib** (Hamlib-mappa) mezőt |
| «La porta del CAT è aperta da Hamlib» (a CAT-portot a Hamlib nyitotta meg) | kapcsolja be a **Porta condivisa (ponte interno)** (közös port, belső híd) beállítást, hogy ugyanazon a porton DTR/RTS-t használhasson |
| «CAT megszakadt», piros frekvencia | a rádió nem válaszol: ellenőrizze a kábelt, a tápellátást és a portot. A napló folytatódik; az első QSO-nál erősítse meg a sávot (10. fejezet) |
| «A PTT nem engedett el: ellenőrizze a rádiót» | nézze meg, adásban van-e még a rádió, és ha kell, kapcsolja ki; az Esc újrapróbálja. Gyakran az USB-kábelbe jutó rádiófrekvencia okozza (10. fejezet) |
| a soros port Linuxon nem nyílik meg | vegye fel a felhasználót a `dialout` csoportba |
| az FSK-s RTTY nem ad | ellenőrizze az FSK-portot és -vonalat, vagy válassza az AFSK-t |
| «WSJT-X non collegato» (WSJT-X nincs csatlakoztatva) | a 2237-es portot egy másik program használja: használja a 224.0.0.1 multicast-címet |
| a CW-dekóder nem érhető el | a hangbemenet foglalt lehet: a program 5-ször újrapróbálja; ellenőrizze a hang **Ingresso** (bemenet) beállítását |
| fekete ablak, villogás, lefagyás | **Disegno software** (szoftveres rajzolás) a Radio, keyer e audio ablakban; vagy indítsa `--render=software` kapcsolóval (vagy `--render=wgl` az OpenGL-hez) |
| a gép lassú a C dekóderrel | a könnyített mód magától bekapcsol az AVX2 nélküli, 1–2 processzoros gépeken; a `YA_DEEPRTTY=low` változó kikényszeríti, a `full` kikapcsolja |
| «Nessuna banca dati» (nincs adatbázis) | másolja a Master.dta, MASTER.SCP vagy call history fájlt a `dati` mappába, vagy töltse le a MASTER.SCP-t a menüből |
| «Cluster non collegato» (a cluster nincs csatlakoztatva) | válasszon csomópontot és kapcsolja be a **Connetti all'avvio** (csatlakozás induláskor) beállítást; kell a hívójel a Stazione ablakban |

### Próbák rádió nélkül

A `YA_RTTY_WAV` és `YA_CW_WAV` környezeti változók egy WAV-fájl elérési útjával a rádió hangját helyettesítik, valós időben és ismétlődve: az RTTY- és CW-dekóderek rádió nélküli kipróbálására szolgálnak.

## 19. Licenc és köszönetnyilvánítás

A YA-CONTEST szabad szoftver: GNU General Public License v3.0 vagy újabb (`LICENSE` fájl). Semmilyen garancia nincs. Szerző: IC8TEM.

| Rész | Köszönet |
|---|---|
| RTTY-motor | IonoTTY, OK2ZAW (GPL-3) |
| C dekóder | DeepRTTY, e04, az IonoSpotterhez hasonlóan futtatva |
| CW-dekóder és -vízesés | CWKey, IZ0JNY (GPL-3), társfejlesztő IC8TEM; paletta az IC8TEM-féle IP-TRX-CTRL-ből |
| DeepCW | e04 hálózata (deepcw-engine, MIT), C#-ra átültette IZ0JNY, ONNX Runtime-mal (MIT, Microsoft) |
| CAT és forgatók | Hamlib (LGPL-2.1) |
| Forgatók és CALL3 | ötletek és meghajtók az IC8TEM-féle YA-ROT-ból |
| Hálózati Icom | átültetés a wfview-ból (GPL-3), amely maga a kappanhangon alapul (HA2NON, ES1AKOS, W6EL) |
| Kenwood és Yaesu spektrumkép | a Kenwood parancskézikönyvei; a formátumok (csak az adatok) a wfview-ból és az N0RC-féle n1mm-scope-bridge-ből (GPL-3), az MM5AGM-féle Yaesu_ACC_Spectrumból (GPL-3), az open890-ből és a G4IVV-féle ts890-n1mm-spectrumból (MIT) |
| Távoli állomás IP-TRX-CTRL | protokoll, titkosítás, párosítás, kodek és Icom spektrumkép az IC8TEM IP-TRX-CTRL-jéből (AGPL-3.0, a szerző újrahasznosította a YA-CONTEST-ben GPL-3.0 alatt) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), a Xiph.Org és mások libopusa alapján |
| Italab | az IC8TEM-féle PC Controller 1K-ból |
| Köszönet | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Hang | miniaudio |
| Zajcsökkentés SSB-ben | RNNoise 0.1.1, Jean-Marc Valin, Xiph.Org és Mozilla (BSD-3-Clause, `RNNOISE-BSD.txt` fájl) |
| Országok | AD1C cty.dat-ja (country-files.com) |
| CQ- és ITU-zónák | HB9HIL/hamradio-zones-geojson (MIT) |
| Statisztikai térkép | Natural Earth partvonalak és határok (közkincs); a térkép stílusa és a call area IC8TEM YA-PROP programjából (GPL-3), a területek Tim Makins EI8IC webhelye alapján |
| Küldés a QLognak | az adatbázis és az UDP-üzenetek formátuma OK1MLG QLogjának kódjából (GPL-3) |
| Felület | Avalonia (MIT); Inter és Roboto Mono betűtípus (SIL Open Font License) |
| Ötletek az RTTY-hez | MMTTY (AFC, ATC, vízesés), G3YYD 2Tone-ja (raised cosine, egy hang némítása, Repeat Match) |
| Hangüzenetek | mint a WavPTT |
| VHF-modul | ON4KST-chat és aircraft scatter az NBMODES-IC8TEM-ből (GPL-3, IC8TEM); az ON4KST-protokoll formátuma DO5AMF KST4Contestjéből (GPL-3); DL2ALF AirScoutjának UDP-formátuma; sávok a chatbeli névből, ötlet és példák DL2ALF és DL8AAU wtKST-jéből (GPL-3); Copernicus DEM domborzat (DLR, Airbus, EU/ESA) |
| Inspiráció | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Versenyszabályok | a szervezők hivatalos versenykiírásaiból |

Az **Aiuto › Informazioni e crediti** (Súgó › Névjegy és köszönetnyilvánítás) a programon belül mutatja a verziót és a köszönetnyilvánítást.

## 20. VHF-modul: ON4KST-chat és aircraft scatter

A VHF-modul egy második program, a **YA-CONTEST-VHF**, amely VHF/UHF-versenyek alatt egy második képernyőre készült. A YA-CONTEST-tel együtt települ (a Start menüben: «YA-CONTEST VHF»), de csak akkor indul el, ha a YA-CONTEST már fut: különben figyelmeztet és bezárul. Egyszerre csak egy nyitható meg: ha újra megnyitja, figyelmeztetés jelzi, hogy már fut. Így a főprogram könnyű marad. Azokban az URH-versenyekben, amelyek e munkahely valamelyik sávját használják, magától megnyílik, a billentyűzet átvétele nélkül, és a programmal együtt bezárul. Azokban a versenyekben, amelyekben HF-sávok is vannak, csak akkor nyílik meg, amikor a rádió valamelyik ilyen, 50 MHz-től felfelé eső sávra vált. Ha Ön zárja be, nem tér vissza, amíg versenyt nem vált. Innen is megnyitható: **Visualizza › Apri il modulo VHF** (Nézet › VHF-modul megnyitása); kikapcsolása: **Impostazioni › Modulo VHF da solo nei contest VHF** (Beállítások › VHF-modul automatikus megnyitása VHF-versenyekben).

> ℹ Megjegyzés: A két program közti kapcsolat helyi (127.0.0.1, 12071-es port). Bekapcsolása: **Impostazioni › Rete… › Collegamento modulo VHF** (Beállítások › Hálózat… › VHF-modul kapcsolata) (alapértelmezés szerint bekapcsolva).

### Amit a YA-CONTEST-től átvesz

- az Ön hívójelét és lokátorát, a versenyt és annak sávjait;
- a naplót: kivel és mely sávokon dolgozott már;
- a rádió sávját;
- a mezőbe éppen beírt hívójelet: ha a chatben van, ő lesz a kiválasztott állomás.

A modulból elküldheti a kiválasztott hívójelet a YA-CONTEST-nek (**Metti nel campo** (Mezőbe tesz), vagy dupla kattintás a felhasználón), és felé forgathatja a forgatót (**Gira il rotore** (Forgató indítása)); a skedekből a frekvenciát és az üzemmódot is (lásd lent: **Sked**). A lokátor javasoltként kerül be, meg kell erősíteni. Ha a mezőkben teljes, de nem rögzített QSO van, az első parancs figyelmeztet, a második végrehajtódik; adás közben a parancs nem hajtódik végre.

### A VHF-modul varázslója

A **Procedura guidata** (Varázsló), az **Impostazioni…** (Beállítások…) mellett, oldalanként állítja be a modult: kapcsolat, chat, figyelmeztetések, repülők, antenna, lehallgató kör, domborzat és tropo, panadapter, választható funkciók. Csak a verseny sávjaihoz és a csatlakoztatott készülékekhez hasznos oldalakat mutatja; a **Mostra tutto** (Mindent mutat) mindet megmutatja.

- Az **Avanti** (Tovább) megerősíti és menti az oldalt; a **Salta** (Átugrás) változatlanul hagyja.
- A **Finisci dopo** (Befejezem később; vagy Esc) kilép, és megtartja, amit megerősített; az **Annulla** (Mégse) mindent visszaállít a korábbira.
- A **Prova la chat** (Chat kipróbálása) és a **Prova le fonti** (Források kipróbálása) csak kattintásra indul.
- Az első alkalommal felül egy sor ajánlja fel, verseny közben soha: a **Comincia** (Kezdés) megnyitja, a **Togli questa riga** (Sor eltávolítása) végleg eltünteti.

### ON4KST-chat

Szükség van egy on4kst.org-fiókra (hívójel és jelszó). Ezeket a modul **Procedura guidata** (Varázsló) vagy **Impostazioni…** (Beállítások…) ablakában adja meg; a jelszó titkosítás nélkül utazik, ezért csak a chathez használt jelszót adjon meg. A szoba a sáv alapján magától választódik (50/70 MHz, 144/432 MHz, mikrohullám…), vagy kézzel, és az állapotsorban mindig olvasható. Ha sávot vált, és másik szoba kell, megjelenik: **Passa a …** (Váltás ide: …): csak akkor vált, ha megnyomja.

- Bal oldalon az üzenetek: narancssárgával az Önnek szólók, sárgával a kiválasztott állomáséi, szürkével a sajátjai.
- Jobb oldalon a felhasználók lokátorral, IARU-távolsággal km-ben, azimuttal, a következő aircraft scatter ablakkal (✈) és a már dolgozott sávokkal. **Zölddel** azok, akikkel az aktuális sávon még dolgozni kell, **szürkével** azok, akikkel már megvan; dőlt betűvel a távol lévők. A **Nascondi già collegati** (Már dolgozottak elrejtése) kiveszi őket a listából. Sokan a nevükbe írják a sávokat («Ronny 2m-9cm», «23/13/6/3», «SWL»): a modul egy «+» után mutatja őket, és **világoskékkel** azokat, akik csak más sávokat adnak meg. A lista fölött választhatja ki a sorrendet (hívójel, azimut, távolság), a legnagyobb távolságot km-ben, valamint az **Nascondi assenti** (Távollévők elrejtése) és az **Solo questa banda** (Csak ez a sáv) beállítást; aki nem ad meg sávot, mindig a listában marad.
- Az **Enter** elküldi az üzenetet; bekapcsolt **Diretto a …** (Közvetlen neki: …) mellett «/cq HÍVÓJEL …» lesz belőle, csak az ott mellette kiírt állomásnak. Azt a hívójelet Ön változtatja meg egy állomás kiválasztásával; írás közben magától nem változik, akkor sem, ha a YA-CONTEST-ben másik hívójelet tesz a mezőbe.
- A **kész üzenetek gombjai** (Sked most, Hívom, Várjon, Köszönöm…) a szöveget a sorba írják: Ön elolvassa és elküldi. Az **Impostazioni…** (Beállítások…) ablakban módosíthatók, soronként egy, «felirat | szöveg», legfeljebb 12; a szövegben használható: `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` és `{TIME+10}`. Üres lista = nincs gomb.
- Verseny közben, ha az üzenetben a QSO adatai szerepelnek (riport számmal vagy lokátorral), figyelmeztetés jelzi, mert sok kiírás tiltja ezek chatben való átadását; az elküldéshez második Enter kell.
- Ha régi üzeneteket olvas, a lista nem mozdul el: a **↓ N új** a végére visz.
- Amikor valaki ír Önnek, vagy a chat megszakad, a YA-CONTEST-ben is sárga csík jelenik meg: a **Rispondi** (Válasz; Alt+O) előkészíti a választ. Ha a mezőben már van egy másik állomásnak szánt üzenet, az ott marad, és a modul ezt jelzi: küldje el vagy törölje, azután válaszoljon.

> ⚠ Figyelem: A modul soha nem ír magától a chatbe: minden üzenetet Ön küld.

### Sked

A felhasználók alatt található a **Sked** panel. A modul olvassa az Ön és egy másik állomás közötti üzeneteket (közvetlen, vagy nyilvános, az Ön hívójelével), és felismeri a frekvenciát és időpontot tartalmazó sked-javaslatokat, például «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Érti a skedek szavait (javaslatok, megerősítések, «köszönöm a QSO-t», lemondások, «5 perc múlva», «most») angolul, olaszul, németül (svájci, osztrák és luxemburgi változatban is), franciául (belgában is), hollandul/flamandul, dánul, svédül, norvégul, izlandiul, finnül, észtül, lettül, litvánul, lengyelül, csehül, szlovákul, szlovénül, horvátul, szerbül, bosnyákul, montenegróiul, macedónul, bolgárul, oroszul, ukránul, beloruszul, románul, magyarul, albánul, görögül, törökül, spanyolul, katalánul, galíciaiul, baszkul, portugálul, máltaiul, írül, walesiül, grúzul és örményül (latin betűkkel és ékezetek nélkül írva is). Minden skednél: UTC idő, hívójel, lokátor (az üzenetből vagy a felhasználólistából), frekvencia, sáv, üzemmód és állapot.

| Állapot | Mikor |
|---|---|
| proposto (javasolt) | a két állomás egyike frekvenciát és időpontot javasolt |
| confermato (megerősített) | megérkezett egy «ok», «cfm», «rr», «va bene»… (a javaslattal azonos üzenetben is) |
| fatto (kész) | az adott állomással azon a sávon létrejött QSO benne van a YA-CONTEST naplójában, vagy a chatben megérkezett a «tnx qso» |
| scaduto (lejárt) | a megbeszélt időpont óta 15 perc telt el QSO nélkül |
| annullato (megszakítva) | a kettő közül az egyik lemondta a chatben |

- Három perccel előtte (az **Impostazioni…** (Beállítások…) ablakban módosítható) és az időpontban sárga csík jelenik meg, itt és a YA-CONTEST-ben, és addig marad, amíg nem válaszol: **Vai** (Indulás; Alt+O), **Aspetta** (Várakozás) 2, 5 (Alt+P) vagy 10 percet, vagy ✕ (Alt+X). A sked sora **narancssárga** lesz, az időpontban pedig két percig **lila**. A **Suono** (Hang) bekapcsolásával a rendszer figyelmeztető hangja is megszólal.
- A megerősített skedek és mások javaslatai figyelmeztetnek, az Ön megválaszolatlan meghívásai nem: azok sárgák maradnak, és az időpont után 5 perccel törlődnek.
- Akkor is figyelmeztetés jelenik meg, ha két sked között 5 percnél kevesebb van, vagy ha 5 perc múlva sincs meg a QSO: a **Sposta …** (… áthelyezése…) és a **Riprova…** (Újra…) előkészíti az üzenetet, Ön küldi el.
- **Vai** (Indulás) (vagy dupla kattintás a soron, vagy Enter): a YA-CONTEST a sked frekvenciájára megy (a valódira: a transzverterrel a program foglalkozik), beállítja az üzemmódot, a mezőbe teszi a hívójelet és a lokátort, és bekapcsolt **Gira il rotore** (Forgató indítása) és beállított forgató esetén az antennát az állomás felé fordítja. **Shift+kattintás** a Vai gombon (vagy a jobb gombos menü megfelelő pontja) a hosszú úton fordít. Adás közben a **Vai** (Indulás) nem csinál semmit, és a figyelmeztetés megmarad.
- A **Nuovo…** (Új…), a **Modifica…** (Szerkesztés…) és az **Elimina** (Törlés) (vagy a Del billentyű) a szóban, telefonon vagy másik chatben megbeszélt skedekhez való. Jobb gombbal az állapot is módosítható.
- A skedek munkamenetenként mentődnek, a profil `sked` mappájába: ugyanazt a naplót újra megnyitva a lista visszatér.

> ℹ Megjegyzés: A felismerés óvatos: az az üzenet, amelyben nincs a verseny sávjaiba eső frekvencia, vagy nincs időpont vagy sked-szó (sked, QRV, pse, try, ok…), nem hoz létre semmit. Ha egy sked hiányzik, vegye fel a **Nuovo…** (Új…) gombbal.

### Aircraft scatter

Egy állomás kiválasztása után a modul megkeresi azokat a repülőgépeket, amelyek a következő 15 percben mindkét állomás rádióhorizontja felett haladnak el, az útvonal közelében (25 km-es folyosó). Mindegyiknél mutatja a kezdetet, az időtartamot, a járatot, a repülési szintet, az útvonaltól mért távolságot és az Ön, illetve a DX felől látott elevációt. Lilával a most nyitott ablakok, pirossal a 3 percen belül nyílók. A **Testo AS in chat** (AS-szöveg a chatbe) üzenetet készít a 2 és 15 perc közötti legerősebb visszaverődés időpontjával, amelyet átolvas és elküld; a **Da proporre** (Javasolható) sor megmondja, melyik repülő és mikor.

**Visszaverődés-figyelmeztetés.** Egy perccel a kiválasztott állomás felé várt legerősebb visszaverődés előtt figyelmeztetés jelenik meg, hang nélkül: a **Scrivi in chat…** (Írás a chatbe…; Alt+O) előkészíti az üzenetet. Az antenna és a rádió nem mozdul. Kikapcsolása: **Impostazioni…** (Beállítások…), **Avvisi** (Figyelmeztetések) szakasz.

A **Zona forte** megmondja, hány másodpercig halad a gép nagyon közel a két állomás közti vonalhoz, ahol a visszaverődés sokkal erősebb: egy 650 km-es út felénél ez oldalanként kb. 5 km 144 MHz-en és 1,7 km 432 MHz-en. A beállításokban bekapcsolható **Riflessi laterali (beta)** akkor segít, ha hegy zárja el a közvetlen vonalat: felsorolja a vonalon kívüli gépeket, amelyeket mindkét állomás lát. Mindkettőtöknek a gépre kell irányítania, nem a másik állomásra; a sorra kattintva az antennád elfordul. A veszteségre két becslés van, egy optimista és egy óvatos, mert mérések még hiányoznak. A hegyek csak a Copernicus-domborzattal számítanak; aktív AirScout mellett a lista nem jelenik meg.

**Rain scatter és FM.** Mikrohullámon, amikor a jel az esőről verődik vissza, az SSB-beszéd gyakran elmosódottan érkezik: FM-ben általában jobban érthető. Az IARU 1. régió kiírása engedi a CW-t, az SSB-t és az FM-et; más versenyek az FM-et néhány sávra korlátozzák, és a program csak ott figyelmeztet, ahol nem megengedett (a Contest Romagnában 10 GHz-től felfelé érvényes). A visszavert jel riportja «s»-sel zárható, például 59s; «a»-val, ha aurórán át érkezik.

A repülőgépek forrásai, ebben a sorrendben kipróbálva:

| Forrás | Mi kell hozzá |
|---|---|
| VRS-szerver (Virtual Radar Server) | cím, felhasználó és jelszó; az **Importa il file .feed di AirScout** (AirScout .feed fájl importálása) abból a fájlból olvassa be őket, amelyet már az AirScouttal használ |
| airplanes.live | egy API-kulcs (a csomagok ma fizetősek) |
| adsb.fi | semmi: nyílt adatok, csak személyes használatra |
| OpenSky | a fiókja client_id és client_secret adata; a lekérdezések napi krediteket fogyasztanak |

A hitelesítő adatok a profilja `modulo-vhf.json` fájljában maradnak, ezen a számítógépen: nem kerülnek sem naplókba, sem diagnosztikai fájlokba.

### AirScout

Ha DL2ALF AirScoutját használja, kapcsolja be a szerverét az AirScout beállításaiban (UDP, 9872-es port): a modul elkéri tőle az útvonalat a kiválasztott állomásig, és mutatja a legközelebbi repülőgépeket a «potenciáljukkal» (100 = most hasznos, 50 = azzá válhat). A **Mostra in AirScout** (Megjelenítés az AirScoutban) megnyitja az útvonalat a térképén. Ha az AirScout 30 másodpercig nem válaszol, a modul a belső számítást használja.

### Domborzat (Copernicus)

AirScout nélkül a modul a domborzat feletti optikai rálátást is ellenőrizheti, az Önét és a DX-ét a repülőgépre, a Copernicus digitális modellel (GLO-90, kb. 90 m; GLO-30 kérésre). A csempék csak akkor töltődnek le, ha bekapcsolja a **Scarica il terreno Copernicus** (Copernicus-domborzat letöltése) beállítást, és csak az útvonal mentén; a profil `dem` mappájában maradnak. A memóriában a domborzat legfeljebb 300 MB-ot foglal. Az **Impostazioni…** (Beállítások…) ablak **Terreno sul disco** (Domborzat a lemezen) sorában olvasható, mennyi helyet foglal, és a **Svuota** (Ürítés) gombbal törölheti (az első kattintás megerősítést kér); a szükséges területek újra letöltődnek. Az antennája magasságát a **Procedura guidata** (Varázsló) vagy az **Impostazioni…** (Beállítások…) ablakban adja meg; az utóbbiban van a k-tényező is (alapértelmezés szerint 4/3).

> ℹ Megjegyzés: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### URH-eszközök: Tropo, Nyalábban, Többsávos, MS / EME

Lent, az **Aircraft scatter** fül mellett öt segédfül van a versenyhez. A beállításaik a modul **Impostazioni…** (Beállítások…) ablakának alján vannak, a «Strumenti VHF» (URH-eszközök) részben. Az első, az **Irányjavaslat**, megmondja, merre érdemes forgatni az antennát: irányonként összeadja a még meg nem dolgozott állomások kilométereit (ON4KST chat, cluster, a következő 10 perc skedjei és kis súllyal a lokátor-adatbázisok), és lejjebb sorolja a nemrég lehallgatott irányokat. A **Forgat**, vagy egy kattintás a rózsán, oda viszi az antennát. A **Lehallgató kör** egyik irányról a másikra lép a beírt idők szerint (azimut/másodperc, pl. `325/60, 0/60`), illetve **A legjobb irányokból** vagy **A legsűrűbb kisnégyzetekből** vett idők szerint: vár, amíg ad, vagy hívójel van a mezőben, és szünetel, ha másképp forgatja az antennát. A tiltott szektorokba eső szakaszok kimaradnak. Amíg CQ-t hív, az antenna magától nem mozdul, a szünetekben sem, és a kör az utolsó CQ után egy perccel folytatódik. A **CQ-hívás közben is forogjon, ennyi CQ után: N** beállítással (alapértelmezés szerint ki, N = 3) irányonként N CQ-t ad, az utolsó után végighallgatja a teljes szünetet, azután fordul; az automatikus CQ megvárja, amíg az antenna odaér, legfeljebb másfél percig. Ha Ön nyomja meg az F1-et, a CQ azonnal indul. Minden szakasz mellett ott a város és az abban az irányban legtöbb állomást tartalmazó 6 karakteres kisnégyzetek (pl. «Roma JN61FU 23, JN61GV 23»), az IARU-robot adatbázisában (iaru.oevsv.at) az Öntől 750 km-en belül megszámolva; a távolság a **Kisnégyzetek ennyi km-en belül** mezőben módosítható. Az **Összes kisnégyzet** megnyitja a teljes listát, négyzetenként és minden országra: egy kattintás odafordítja az antennát. Alatta a **±1, ±2, ±5 és ±10** fokos lépések, a **szabad forgatás** mindkét irányban és a **STOP** található. **A tropo-előrejelzés figyelembevétele** bekapcsolásával a 200 km-nél távolabbi állomások nagyobb súllyal számítanak ott, ahol nyitott a tropo. 144 MHz-től felfelé érvényes; 50 és 70 MHz-en a saját jelölőjével; HF-en ki van kapcsolva. Forgató nélkül emlékeztető marad a kézi forgatáshoz.

**Tropo** — a troposzférikus terjedés előrejelzése a következő 72 órára, az IC8TEM **LIVETROPOVHF** motorjával számolva (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): William Hepburn (dxinfocentre.com) és F5LEN (tropo.f5len.org) tropoindex-térképeit színről színre olvassa, és az Ön lokátorától a fő országok felé tartó főkör mentén mintavételezi (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Észak-Afrika…). A **Frissítés** melletti mezőben választható a forrás: a két térkép vagy csak az egyik, illetve a **saját (GFS)**, ez az alapértelmezés: a LIVETROPOVHF «saját» előrejelzése, amelyet a modul a GFS-modell (NOAA) profiljaiból számol. Kb. 1000 km-t fed le az Ön 4 karakteres négyzete körül, 3 óránként 3 napra, ugyanazzal a 0-tól 10-ig terjedő indexszel, 144 MHz-re. Kb. másfél perc alatt mintegy 1,5 MB-ot tölt le, ha a letöltés be van kapcsolva, a modell minden új futtatásakor (naponta négyszer); ha a NOAA nem válaszol, az Open-Meteóval próbálkozik. A talaj közeli vékony csatornák elkerülhetik a figyelmét.

- A táblázatban irányonként egy sor (azimut és távolság) és 6 óránként egy oszlop van; a szám az útvonal menti átlagindex, Hepburn jelmagyarázatának színeivel. A «Fino a» (Eddig) az a távolság, ameddig az átlag 3 vagy afölött marad.
- A bal oldali rózsa ugyanezeket az irányokat mutatja az **Ora** (Óra) mezőben választott időpontban: a színes sugár addig ér, ameddig a csatorna nyitva marad.
- Felül a legjobb várható nyitás, az azimuttal, amerre az antennát forgatni kell, és a kipróbálandó sávokkal (index 2–4: 144; 4–6: 432 is; 6–8: 1296 is; 8-tól: csatorna, a mikrohullámok is), a verseny sávjaira szűkítve.
- Kattintás egy sorra (vagy a sugárra): részletek és **Gira il rotore** (Rotor forgatása) abba az irányba.
- A térképeket úgy tölti le, mint a LIVETROPOVHF (ugyanazok az oldalak, ugyanazok a fájlok, 6 óránként), és a profil `tropo` mappájában tárolja: ha 6 órán belül újranyitja a modult, nem tölti le őket újra. Ha a kapcsolat félúton megszakad, a hiányzó órákra a korábbi térképek maradnak meg, és egy óra múlva újra próbálkozik. Ha megadja egy telepített **LIVETROPOVHF** mappáját, és ott friss térképek vannak (`Dati` mappa), a modul azokat használja letöltés nélkül; az **Apri LIVETROPOVHF** (LIVETROPOVHF megnyitása) elindítja a programot a teljes térképhez és a valós idejű spotokhoz.

A **Mappa tropo** (Tropotérkép) gomb a modul tetején ablakot nyit a YA-CONTEST által a GFS időjárási modell adataiból számolt előrejelzéssel. A színek a gyengétől a nagyon erősig terjednek: a nyilakkal a következő 24 órát nézheti végig, a felső gombokkal sávot válthat. Az ablak nem veszi el a billentyűzetet a QSO-mezőtől, és oda teheti, ahová akarja.

Amint megnyílik, a modul magától keresi a hullámcsatornákat, vagyis azokat a légrétegeket, amelyek messzire viszik a jelet. Zöld vonal egy ország felé: valószínű csatorna; narancssárga: lehetséges; szaggatott lila: nincs elég adat; vékony szürke: nincs csatorna. A szaggatott zöld vagy narancssárga vonal azt jelenti, hogy a csatorna később alakul ki, az ország alá írt órákban. Egy országra kattintva alul olvasható, milyen magasságok között van a csatorna, benne van-e az antennája, mely órákban (UTC) és mely sávokon. A **Gira a…** (Forgatás ide…) elforgatja az antennát; magától soha nem mozdul.

Első alkalommal kb. két perc kell az adatok letöltéséhez, ezt megszakíthatja; utána legfeljebb 6 óránként egyszer. Az **Impostazioni…** (Beállítások…) ablak «Strumenti VHF» (URH-eszközök) részében kikapcsolhatja a gombot, az automatikus keresést vagy a letöltést, és beírhatja a terepmagasságot: ha üres, a már letöltött domborzaté érvényes, vagy ha az hiányzik, a modellé, amely partok és hegyek közelében messze lehet a valóságtól. A rácscellák kb. 100 km-esek: az előrejelzés megmutatja, hol érdemes próbálkozni, de nem garantálja az összeköttetést.

> ℹ Megjegyzés: Az index modellen alapuló előrejelzés: mindig erősítse meg a jeladókkal és a cluster spotjaival.

**Nyalábban** — kik vannak most az antenna főnyalábjában. Az azimut a YA-CONTEST forgatójától jön (a **Segui il rotore** (Forgató követése) opcióval); forgató nélkül kézzel választja ki. A sávonkénti nyalábszélesség az **Impostazioni…** (Beállítások…) ablakban állítható (alapértelmezés 30° a 144-en, 20° a 432-n, 12° az 1296-on). Amíg a modul nyitva van, a YA-CONTEST «nyalábon kívül» figyelmeztetésére is érvényes.

- Források: az ON4KST chat felhasználói (félkövérrel), cluster spotok 50 MHz-től felfelé lokátorral (a megjegyzésből vagy az adatbázisokból), lokátor-adatbázisok (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, ugyanazokból a mappákból, mint a YA-CONTEST).
- Szürkével akiket az aktuális sávon már megdolgozott, narancssárgával és ★ jellel az új négyzetek; alul az abban az irányban lévő új négyzetek listája. Rendezés pontok (először az újak) vagy távolság szerint.
- Egy sorra kattintva a hívójel és a lokátor a YA-CONTEST mezőjébe kerül.

**Többsávos** — minden QSO után megjelennek a verseny magasabb sávjai azzal az állomással: már megvan vagy még hiányzik, hol aktív (ON4KST chat most, EME/GHz adatbázis, korábbi versenyek naplói a naplómappában) és a pontok (IARU km). Egy sávra kattintva előkészíti az üzenetet (alapértelmezés «QSY 432.200?», módosítható). Az **Invia in chat e crea gli sked** (Küldés a chatbe és skedek létrehozása) privátban elküldi az ON4KST chatben, és a Sked listához minden hiányzó sávhoz hozzáad egy tételt (az elsőt 3 perc múlva, aztán 3 percenként); a **Solo sked** (Csak sked) nem ír a chatbe. Azok a sávok, amelyeket az állomás a chatbeli nevében megad, «dichiarata in chat» (a chatben megadva) jelölést kapnak.

**MS / EME** — írja be az ellenállomás lokátorát (vagy válasszon egy állomást a chatben).

- Balra a fő meteorrajok következő maximumai (Quadrantidák, Lyridák, Éta Aquaridák, nappali Arietidák és Zéta Perseidák, Déli Delta Aquaridák, Perseidák, Draconidák, Orionidák, Leonidák, Geminidák, Ursidák), a dátum évente a Nap ekliptikai hosszúságából számolva, a ZHR az IMO (International Meteor Organization) naptárából. Kattintson egy rajra a kiválasztásához.
- Középen, óráról órára, a radiáns helyzete az összeköttetés felezőpontjából nézve és a várható hozam becslése (sárgával a legjobb órák): a radiánsnak a horizont fölött kell lennie, legjobb közepes magasságban és az útvonalhoz képest oldalt. Az oldal megmondja, merre kell néhány fokkal elfordítani az antennát.
- Jobbra a Hold (azimut és eleváció Önnél és az ellenállomásnál) és a következő 48 óra EME-ablakai, vagyis amikor a Hold mindkét állomásról a legkisebb eleváció (alapértelmezés 5°) fölött van. A Hold helyzete a LIVETROPOVHF-ből jön (kb. 0,3° pontossággal). Felül a saját visszhang és az ellenállomással való Doppler is látszik, valamint a **Hold követése**, amely a YA-CONTEST forgatójával követteti a Holdat (10. fejezet, «Forgatók»).

### Panadapter az URH-modulban

A **Panadapter** fül (lent, az **Aircraft scatter** mellett) ugyanazt a panadaptert mutatja, mint a YA-CONTEST — spektrum, vízesés, zoom, rögzített skála, színek, cluster-címkék, ON4KST chat (lilával) és skimmer —, de a második képernyőn, a chattel együtt. A **Stacca in una finestra** (Leválasztás ablakba) külön ablakba teszi; ha bezárja, visszakerül a fülre.

- **Az SDR-t egyszerre csak egy program használja.** Az **Apri il panadapter** (Panadapter megnyitása) elkéri az SDR-t a YA-CONTEST-től: ott a panadapter (és az SDR-ről jövő CW-vétel) bezárul, és az SDR a modulban nyílik meg. Ha a YA-CONTEST-ben újra megnyitja a panadaptert, a modul bezárja a sajátját, és az SDR visszakerül a főprogramhoz; a modul bezárásakor az SDR felszabadul. Ha az SDR-t mindig a főprogramban akarja tartani, vegye ki a pipát a **Panadapter nel modulo VHF** (Panadapter az URH-modulban) elől az **Impostazioni › Radio, keyer e audio… › Panadapter** (Beállítások › Rádió, billentyűző és hang… › Panadapter) helyen: a modul indoklással ellátott elutasítást kap.
- **A forrás és a beállítások** (SDRplay, IC-7610, TCI vagy ExtIO, erősítések, transzverter, a rádió IF-aljzata, az IC-7610 eltolása és invertálása, a skimmer csatornái és küszöbe) a YA-CONTEST-éi maradnak: a modul a kapcsolattal kapja meg őket. A modulban csak a vízesés sebessége, az átlagolás, a színek, a skála, a spotok és a skimmer választható.
- **A kattintásokat a YA-CONTEST hajtja végre**: kattintás = QSY, jobb gomb = split (TX a kattintott frekvencián; jobb gomb a piros vonalon = split ki), kattintás egy címkére = QSY és hívójel a mezőbe, mint a band mapben. Ugyanazok a szabályok érvényesek, mint a főprogramban: nincs adás a jeladószegmensekben, nincs parancs adás közben.
- **CW és RTTY skimmer**: a modulban futnak a modul által kapott I/Q-n, mindegyiknek saját jelölőnégyzete van; a hívójelek a YA-CONTEST band mapjébe kerülnek (SKM, jeladók borostyánszínnel), és címkeként visszatérnek a panadapterre.

**IC-7610 50 MHz fölött.** Az IC-7610 60 MHz-ig vesz (HF és 6 m). 4 m-től felfelé (70, 144, 432 MHz…) a rádió transzvertere kell (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Beállítások › Rádió, billentyűző és hang… › Transzverter › Sávtáblázat…)): a skála ekkor a valódi frekvenciát mutatja (KF + oszcillátor), és a kattintások a KF-re térnek vissza. Ha a transzverter hiányzik, vagy az oszcillátora nem hozza a sávot a rádió lefedettségébe, a skála helyén ez a figyelmeztetés jelenik meg: «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 50 MHz fölött: transzverter kell a … sávhoz) az **Apri le impostazioni…** (Beállítások megnyitása…) gombbal (a YA-CONTEST Transverter fülét nyitja meg); a skimmer leáll, amíg a skála nem valódi. Ugyanez a szabály érvényes a YA-CONTEST panadapterében.
