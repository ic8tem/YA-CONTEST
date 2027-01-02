# YA-CONTEST - Uživatelská příručka

## 1. Co je YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") je program pro vedení deníku v radioamatérských závodech na KV a VKV, jehož autorem je IC8TEM. Běží ve Windows (od Windows 7 SP1 po Windows 11), Linuxu a macOS, je napsán v C# s .NET 8 a Avalonia. Je to svobodný software: GNU General Public License v3.0 nebo novější.

Program má **jediné okno**, které se přizpůsobí obrazovce: od notebooku 1024×768 po monitor 1920×1080 a větší. V okně je deník, pole značky se soutěžním kódem, makra F1–F12, check partial, bodování, cluster, mapa, přijatý text RTTY a CW s vodopádem a panel QTC ve WAE.

Co umí, v kostce:

| Část | Co obsahuje |
|---|---|
| Závody | 435 definic závodů v `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE s QTC, závody RTTY, VKV IARU a ARI, QSO party…); importují se i definice UDC z N1MM |
| Bodování | v reálném čase: duplicitní spojení, násobiče, stav značky na každém pásmu, vzdálenosti a azimuty, rate, ODX |
| Zadávání | Enter v režimu ESM jako v N1MM nebo ve stylu CT/QARTest, check partial (Master.dta, MASTER.SCP), N+1, call history, lokátory, kontrola soutěžního kódu před uložením |
| Transceiver | CAT přes Hamlib (port COM/USB s interním můstkem nebo rigctld), síťové transceivery Icom a Kenwood TS-890/TS-990 se zvukem po LAN, PTT, TUNE |
| CW | WinKeyer, linky DTR/RTS, zvukový tón nebo CW přes CAT; dekodér CW s vodorovným vodopádem a DeepCW; CW klávesnice |
| RTTY | příjem jádrem IonoTTY (dekodéry A, B a C = DeepRTTY), svislý vodopád jako v MMTTY, AFC, ATC, potlačení jednoho tónu, Repeat Match; vysílání AFSK nebo FSK |
| SSB | hlasové zprávy WAV zpracované jako ve WavPTT (hlasitost, filtr, kompresor), hlas skládaný písmeno po písmenu, TCI |
| Periferie | zesilovače (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotátory (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Síť | telnetový cluster se skimmery, UDP jako v N1MM, WSJT-X/JTDX/MSHV, online skóre, Club Log, QRZ.com, provoz více operátorů s blokováním vysílání (interlock) |
| Export | Cabrillo 3, ADIF, EDI (jeden soubor na pásmo), CSV, štítky QSL, souhrn; import Cabrillo, ADIF a EDI |
| Bezpečnost deníku | každé spojení se okamžitě zapíše na disk, zpět, záložní kopie do složky |

**Hlavní poděkování.** Jádro RTTY: IonoTTY od OK2ZAW (GPL-3). Dekodér C: DeepRTTY od e04. Dekodér CW: CWKey od IZ0JNY (GPL-3), spoluvývoj IC8TEM; DeepCW od e04 (MIT) s ONNX Runtime. CAT a rotátory: Hamlib (LGPL). Protokoly rotátorů a CALL3 z YA-ROT od IC8TEM. Síťové Icomy: převzato z wfview. Země: cty.dat od AD1C. Hranice zón CQ a ITU: HB9HIL (MIT). Rozhraní: Avalonia; písma Inter a Roboto Mono. Inspirace: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). Úplný seznam je v kapitole 19.

> ⚠ Upozornění: Pravidla závodů označená v seznamu závodů «da verificare» (k ověření) je třeba před závodem porovnat s oficiálními propozicemi.

## 2. Instalace a první spuštění

### Balíčky

.NET není třeba instalovat: každý balíček už obsahuje vše potřebné.

| Balíček | Systém | Poznámky |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bit | Hamlib přiložen, s DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bit | instalátor téhož balíčku |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bit | Hamlib přiložen, s DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib přiložen, s DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 a novější, 32 bit | .NET 6, Hamlib přiložen, **bez DeepCW**. Připojení k internetu používají TLS 1.2: na Windows 7 nevyzkoušeno |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 a novější | instalátor téhož balíčku. Připojení k internetu používají TLS 1.2: na Windows 7 nevyzkoušeno |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 a novější, 64 bit | .NET 6, Hamlib přiložen, **bez DeepCW**. Připojení k internetu používají TLS 1.2: na Windows 7 nevyzkoušeno |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bit | Hamlib z balíčku `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib z balíčku `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib z balíčku `libhamlib4`, **bez DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **bez DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib z Homebrew; aplikace není podepsaná |

Balíčky jsou na stránce *Releases* projektu na GitHubu.

**Windows.** Se zipem: rozbalte složku a spusťte `YA-CONTEST.exe`. S instalátorem: projděte stránky (italsky, anglicky nebo španělsky); můžete zvolit ikonu na ploše. Instalátor žádá o oprávnění správce, nebo o instalaci jen pro vás.

**Upozornění Windows při první instalaci.** YA-CONTEST pro Windows nemá placený digitální podpis. Poprvé mohou Windows zobrazit «Systém Windows ochránil váš počítač» s údajem «neznámý vydavatel». Program stahujte jen z oficiální stránky `https://github.com/ic8tem/YA-CONTEST/releases`. Pokud ho máte odtud, stiskněte **Další informace** a pak **Přesto spustit**. Chcete-li mít jistotu, že je soubor shodný se zveřejněným, otevřete ve složce souboru Příkazový řádek a napište `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: číslo musí být stejné jako to vedle názvu souboru v `SHA256SUMS.txt` na téže stránce. Liší-li se, soubor neotvírejte a stáhněte ho znovu.

**Linux.** Rozbalte a spusťte `./YA-CONTEST`. Pro transceiver je potřeba balíček `libhamlib4`; pro sériové porty musí být váš uživatel ve skupině `dialout`.

**macOS.** Rozbalte; aplikace není podepsaná, proto systém při prvním otevření žádá o potvrzení. Hamlib se instaluje přes Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Složky s daty

Nastavení, deníky a databáze nejsou ve složce programu, ale ve složce profilu:

| Systém | Složka profilu |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux a macOS | `~/.config/YA-CONTEST` |
| Přenosná verze | `profilo` uvnitř složky programu |

Ve složce profilu:

| Soubor nebo složka | Obsah |
|---|---|
| `impostazioni.json` | veškerá nastavení |
| `impostazioni.buona.json` | kopie nastavení vytvořená při posledním úspěšném spuštění: použije se sama, když se soubor poškodí |
| `impostazioni.illeggibile-DATA.json` | poškozený soubor, odložený stranou |
| `edi-scritti.json` | slouží k rozpoznání souborů EDI změněných ručně |
| `log` | deníky (`.yalog`) a dekódovaný text daného dne (`decodifica_AAAAMMGG.txt`) |
| `dati` | databáze: Master.dta, MASTER.SCP, call history, CALL3, soubory VKV |
| `voce` | nahraná písmena a číslice pro skládaný hlas |
| `WAV` | soubory hlasových zpráv |
| `contest` | importované definice závodů (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | stažený cty.dat (má přednost před souborem programu) |
| `regolamenti.json` | výsledek poslední kontroly propozic |
| `eccezioni-nominativi.txt` | země, které jste značkám přiřadili sami («… je z…», kapitola 5) |

**Přenosná verze.** V balíčku je soubor `portable.txt.esempio`. Přejmenujte ho na `portable.txt`: od té chvíle jsou nastavení a deníky ve složce `profilo` vedle programu, například na USB flash disku. Instalátor `portable.txt` nekopíruje.

### První spuštění

1. Poprvé se na každém PC otevře **Bande di questa postazione** (Pásma tohoto pracoviště): označte ta, která odsud můžete používat. Potom se při nové instalaci otevře **Verifica guidata** (Průvodce nastavením): krok za krokem zkontroluje značku, transceiver, vysílání, zvuk a ostatní (kapitola 15). Pokud jste ho vypnuli a značka chybí, otevře se okno **Stazione** (Stanice): napište značku a lokátor.
2. **File › Nuovo contest…** (Soubor › Nový závod…): vyberte závod (kapitola 4).
3. **Impostazioni › Radio, keyer e audio…** (Nastavení › Transceiver, klíčovač a zvuk…): připojení transceiveru, PTT, CW, RTTY, zvuk.
4. **Impostazioni › Rete…** (Nastavení › Síť…): cluster, UDP, online skóre.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Nastavení › Databáze › Stáhnout aktuální cty.dat a MASTER.SCP).
6. Pro fone: **Impostazioni › Macro e messaggi vocali…** (Nastavení › Makra a hlasové zprávy…).

### Aktualizace databází

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Nastavení › Databáze › Stáhnout aktuální cty.dat a MASTER.SCP) stáhne `cty.dat` z country-files.com (AD1C) a `MASTER.SCP` ze supercheckpartial.com. Soubory se uloží do profilu; program je ihned znovu načte, i během závodu: země a body se přepočítají a otevřený deník zůstane, jak je, i se svou funkcí Zpět. Zpráva ve spodní liště řekne, co bylo aktualizováno. Země, které jste opravili sami («… je z…»), zůstanou.

**Aktualizace programu.** Při každém spuštění (po 15 sekundách) a pak každých 6 hodin YA-CONTEST zkontroluje na GitHubu, zda existuje novější verze. Ve výchozím nastavení vše udělá sám a **nikdy během závodu**: při závodě nic nehledá ani nestahuje, počká na konec (**Controlla adesso** (Zkontrolovat nyní) funguje vždy). Potom stáhne novou verzi na pozadí, ověří, že soubor je shodný se zveřejněným (SHA-256 uvedený na GitHubu), upozorní nápisem dole a nainstaluje ji **při zavření programu**; příště se už otevře aktualizovaný. Pokud závod otevřeného deníku právě probíhá nebo je poslední spojení staré méně než hodinu, nic nenainstaluje a počká na další zavření. Totéž platí, když vypínáte PC. Je-li ze stejné složky otevřená další kopie YA-CONTEST nebo modul VHF, který jste otevřeli sami, aktualizace počká na další zavření: v takovém případě zavřete modul dřív než program. Modul otevřený programem se zavře sám. Deník, nastavení i přenosný profil zůstanou. Stejné volby jsou v **Impostazioni › Rete… › Aggiornamento automatico** (Nastavení › Síť… › Automatická aktualizace), i s typem instalace a datem poslední kontroly. Způsob aktualizace závisí na tom, jak jste program nainstalovali:

| Instalace | Jak se aktualizuje |
|---|---|
| Windows se setupem | Při zavření se tiše spustí nový setup (pokud jste instalovali pro všechny uživatele, Windows požádá o oprávnění správce). |
| Linux s balíčkem .deb | Přes apt, jako zbytek systému: balíček sám přidá podepsaný archiv YA-CONTEST, takže aktualizace přijde přes **Aggiornamenti software** (Aktualizace softwaru) nebo příkazem `sudo apt update && sudo apt upgrade`. Automatické aktualizace systému (unattended-upgrades) se ho netýkají, takže se nezmění uprostřed závodu. Navíc to udělá i program: stáhne nový balíček a při zavření ho nainstaluje; systém se vás zeptá na heslo. Pokud ho už apt aktualizoval, na nic se neptá. |
| Linux: `.rpm`, Arch, Slackware | Program stáhne nový balíček a při zavření ho nainstaluje; systém se vás zeptá na heslo. |
| Přenosná složka (zip pro Windows, tar.gz pro Linux, zip pro macOS), `.AppImage`, `YA-CONTEST.app` | Při zavření nahradí nová verze starou: vaše soubory (profil, portable.txt, deníky) zůstanou nedotčené. Když se něco nepovede, vrátí se sama předchozí verze. U `.AppImage` a `YA-CONTEST.app` zůstane stará verze vedle, s názvem končícím na `.vecchio`, dokud se nová neotevře: pokud se nová nespustí, smažte ji a odstraňte `.vecchio` z názvu. Složka musí být zapisovatelná; pokud není, otevře se stránka vydání. |

**Jak dlouho to trvá.** Výměna souborů je obvykle otázkou sekund; na pomalém nebo vytíženém PC může trvat pár minut. Pokud mezitím dvakrát klepnete na YA-CONTEST, neotevře se hned: počká na konec a otevře se sám, jen jednou.

**Když se aktualizace přeruší** (výpadek proudu, antivirus), u složky nebo u setupu pro Windows, YA-CONTEST při prvním spuštění vrátí předchozí verzi, znovu se otevře a oznámí to. Pokud se naopak neotevře, najdete v jeho složce `RIPRISTINA-YA-CONTEST.cmd` (`ripristina-ya-contest.sh` v Linuxu a na Macu): dvojklikem na něj se vrátí předchozí verze. Soubor tam je jen do chvíle, než se nová verze v pořádku otevře. U setupu vrátí Windows předchozí verzi i samy, při vašem příštím přihlášení; pokud jste instalovali pro všechny uživatele, mohou vás požádat o oprávnění správce.

> ℹ Poznámka: má-li cesta ve Windows písmeno s diakritikou (například uživatel «Nicolò»), až do verze 0.9.9 se automatická aktualizace nenainstalovala: tuto verzi stáhněte ručně, další už přijdou samy.

**Aiuto › Aggiornamenti del programma** (Nápověda › Aktualizace programu) obsahuje: **Controlla adesso** (Zkontrolovat nyní); **Installa ora l'aggiornamento scaricato (e riapri)** (Nainstalovat staženou aktualizaci nyní (a znovu otevřít)); **Torna alla versione precedente…** (Vrátit se k předchozí verzi…); **Controllo automatico all'avvio e ogni 6 ore** (Automatická kontrola při spuštění a každých 6 hodin) ano/ne; **Scarica da solo e installa alla chiusura** (Stáhnout automaticky a nainstalovat při zavření) ano/ne (při «ne» se otevře okno s dotazem: **Installa ora e riapri** (Nainstalovat nyní a znovu otevřít), **Alla chiusura** (Při zavření), **Più tardi** (Později), **Salta questa versione** (Přeskočit tuto verzi)); **Anche le versioni di prova** (I testovací verze) ano/ne (při «ne» přicházejí jen oficiální verze).

**Návrat k předchozí verzi.** Pokud vám nová verze nevyhovuje, **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Nápověda › Aktualizace programu › Vrátit se k předchozí verzi…) stáhne tu, kterou jste měli předtím, zkontroluje ji a vrátí; deník i nastavení zůstanou. Odmítnutá verze se už sama nenainstaluje: program počká na další. Je potřeba internet a pod verzi 0.9.5 se jít nedá. Pokud jste v nové verzi otevřeli nějaké deníky, nejdřív si je zkopírujte. U balíčků pro Linux program soubor stáhne a ukáže vám příkaz, který máte napsat.

**Balíčky pro Linux.** Na heslo se ptá systém (polkit, příkaz `pkexec`), ne YA-CONTEST. Když dotaz zrušíte, heslo je chybné nebo je systém zaneprázdněný, zůstane předchozí verze a program to jednou oznámí; tato verze se už sama nenabídne. V **Impostazioni › Rete… › Aggiornamento automatico** (Nastavení › Síť… › Automatická aktualizace) najdete důvod a příkaz k ručnímu spuštění; nový pokus: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Nápověda › Aktualizace programu › Zkontrolovat nyní). Pokud `pkexec` chybí, balíček se stáhne a nainstalujete ho tímto příkazem sami. Tam, kde se balíčky takto instalovat nedají (například Fedora Silverblue), se otevře stránka vydání.

> ℹ Poznámka: U `.rpm`, Arch a Slackware funguje automatická aktualizace až od verze, která ji obsahuje: tu nainstalujte ručně, další už přijdou samy. Instalace balíčků pro Linux z programu zatím nebyla vyzkoušena na skutečných systémech.

Instalace v Linuxu přes apt (jen jednou; pak aktualizace přicházejí samy):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Nebo stáhněte `ya-contest_<versione>_amd64.deb` ze stránky vydání a nainstalujte ho příkazem `sudo apt install ./ya-contest_<versione>_amd64.deb`: archiv se přidá sám, poprvé; pokud ho pak odeberete, už se nevrátí. Příkazy jsou `ya-contest` a `ya-contest-vhf` a obě položky jsou v nabídce aplikací (Radioamatéři). Odstranění všeho: `sudo apt purge ya-contest`.

**Přiložené databáze.** Balíček už obsahuje `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (lokátory VKV) a `vhfdb_eme_ghz.txt` (EME a GHz) ve složce programu `data/db`: check partial, N+1 a lokátory fungují hned. `vhf.csv` a `MasterVHF.dta` pocházejí z databáze evropských VKV závodů 1. oblasti IARU. Soubor se stejným názvem ve složce profilu `dati` nahradí ten přiložený. Při prvním spuštění a pak každých 7 dní program sám stáhne aktuální `cty.dat` a `MASTER.SCP` (potichu; zpráva se objeví, jen když je něco nového). Lokátory VKV z robota IARU se samy nestahují, protože web to programům nedovoluje: zůstává přiložená kopie, dokud nevložíte novou do složky `dati`. Pokud check partial nenajde žádnou databázi, objeví se v panelu upozornění s nápravou.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Nastavení › Databáze › Otevřít složku databází…) otevře složku `dati`. Můžete do ní ručně zkopírovat:

| Soubor | Použití |
|---|---|
| `*.dta` (Master.dta) | check partial; soubor s «VHF» v názvu platí jako databáze VKV |
| `*.scp` (MASTER.SCP) | check partial a N+1; dekodér C v RTTY ho používá k opravě značek |
| `*history*.txt` | call history: již známý soutěžní kód značky. Pokud název začíná kódem závodu (např. `CQWWCW_history.txt`), platí jen pro tento závod |
| `CALL3*` | lokátory značek (VKV) |
| `*VHF*.csv` | lokátory značek (VKV) |
| `*EME*.txt` | lokátory stanic EME |
| `groups.json`, `dxcc_matches_one_iota.json` | oficiální seznam IOTA: název skupiny, kontrola reference, navržená reference (viz níže) |

Databáze se načítají při spuštění, na pozadí; **Impostazioni › Banche dati › Ricarica le banche dati** (Nastavení › Databáze › Znovu načíst databáze) je načte znovu bez restartu.

**Seznam IOTA.** Oficiální soubory z iota-world.org jsou určeny pro osobní nekomerční použití, proto nejsou v balíčku a program je sám nestahuje. Stáhněte si je sami ze stránky **Downloads** na iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…** (Nastavení › Databáze › Seznam IOTA: stránka Downloads na iota-world.org…)): potřebujete `groups.json` a `dxcc_matches_one_iota.json`. Uložte je do složky `dati` (**Elenco IOTA: apri la cartella dove metterlo…** (Seznam IOTA: otevřít složku, kam ho uložit…)) a databáze znovu načtěte. Pokud chybějí, při otevření závodu s polem IOTA se jednou zobrazí upozornění s nápravou; program funguje i tak, jen bez názvů skupin a bez kontroly referencí.

## 3. Hlavní okno

Shora dolů:

| Oblast | Co obsahuje |
|---|---|
| Lišta nabídek | File, Modifica, Visualizza, Impostazioni, Aiuto (Soubor, Úpravy, Zobrazení, Nastavení, Nápověda); vpravo název závodu, značka a hodiny UTC; vedle nich, když je to potřeba, probíhající přestávka, časy na pásmu a odpočet do konce závodu (kapitola 5) |
| Pruh transceiveru | kmitočet, tlačítko druhu provozu, RUN/S&P, TUNE, stav transceiveru; vpravo ta pásma závodu, která používá toto pracoviště |
| Oblast panelů | deník, přijatý text, QTC, check partial, body, cluster, mapa |
| Řádek zadávání | značka, pole soutěžního kódu, tři informační řádky a, když je to potřeba, upozornění a spojení «K dokončení»; vpravo makra F1–F12 ve 3 řádcích × 4 sloupcích |
| Stavový řádek | spojení, body, násobiče, QTC, ODX, rate; skóre; zesilovač; vpravo odvysílaný text a zprávy |

### Pruh transceiveru

- **Kmitočet** v kHz, načtený z transceiveru. Když transceiver přestane odpovídat, zčervená a objeví se nápis «CAT ztracen» (kapitola 10). Vedle se může červeně objevit «PTT nerozepnuto: zkontrolujte transceiver» (kapitola 10). U IC-9700, je-li na transceiveru zvolen SUB, se v řádku pod tím objeví **poslech 432,200 ⇄**: deník, čísla a rotátor zůstávají na MAIN a klepnutí je prohodí. S «?» na konci program ještě neví, který z obou přijímačů změnil pásmo (kapitola 10).
- **Tlačítko druhu provozu**. Klepnutí: další druh provozu z těch, které závod připouští; na KV se prochází i přes RTTY, když ho závod nepřipouští (upozornění připomene, že taková spojení jsou za 0 bodů). Pravé tlačítko: všechny druhy provozu (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). Druh provozu, který propozice nepřipouštějí, je označen «non previsto dal regolamento: QSO a 0 punti» (není v propozicích: spojení za 0 bodů): taková spojení nedávají násobiče a se stanicí lze navázat spojení znovu správným druhem provozu. U druhu provozu, který není povolen jen na používaném pásmu, je připsáno «jen upozornění»: spojení se přesto zapíše. FM a AM platí jako SSB.
- **RUN / S&P**. Klepnutí: přepíná mezi nimi (také Alt+U). V RUN je tlačítko žluté. Na KV se mění i samo: F1 přepne do RUN a otočením VFO pryč z kmitočtu CQ se přejde do S&P. **Ctrl+Q** se vrátí na kmitočet a druh provozu CQ, v RUN (kapitola 5).
- **TUNE**: nosná pro ladění (kapitola 10). Během ladění tlačítko mění barvu a počítá sekundy.
- **− 28 WPM +** (jen v CW, vedle TUNE): rychlost CW myší, 1 WPM na klepnutí nebo kolečkem; PgUp / PgDn o 2.
- **Panel stanice** (volitelný): jeden řádek pod pruhem, jen když je k dispozici rotátor (kapitola 10, «Rotátory») nebo vzdálený transceiver s IP-TRX-CTRL.
- **Stav transceiveru**: název transceiveru a stav spojení, split, RIT, klíčovač a rychlost CW, azimut rotátoru, případné chyby RTTY.
- **Pásma závodu** (vpravo, nejvýše 10), z pásem tohoto pracoviště (kapitola 15). Aktuální pásmo je zvýrazněné; pro psanou značku jsou ostatní pásma obarvena: násobič, nové, duplicitní (přeškrtnuté). Klepnutí na pásmo: QSY na poslední kmitočet použitý na tom pásmu aktuálním druhem provozu, jinak na typický kmitočet.

### Stavový řádek

Vlevo: `QSO`, `Punti` (body), `Molt.` (násobiče), `QTC`, `ODX` (VKV), `Rate` z posledních 10 spojení; pak velké skóre a stav zesilovače. Je-li zapnuté, je tam i potlačení šumu `NR 1,2 %` (využití CPU; klepnutí = zapnout/vypnout). Se zapnutým přehráváním je tam také **↺ 30 s** (kapitola 9). Vpravo: text posledního vysílání (`TX: …` nebo `▶ F1 …` na fone) a zprávy programu, které po 8 sekundách zmizí.

### Automatické rozvržení

Je-li v **Visualizza › Disposizione pannelli…** (Zobrazení › Rozvržení panelů…) zvoleno «automatica» (automatické, výchozí), rozvržení závisí na šířce okna dělené velikostí zvolenou v Caratteri e dimensione (Písma a velikost):

| Šířka | Rozvržení |
|---|---|
| méně než 1200 px (kompaktní) | vlevo mapa pásma; pak deník, pod ním přijatý text v digitálních druzích provozu; vpravo karty: Check, QTC, Punti, Mappa (body, mapa) |
| 1200–1700 px (střední) | vlevo mapa pásma; deník, pevný Check partial, karty (Mappa, QTC, Punti) |
| přes 1700 px (široké) | vlevo mapa pásma; uprostřed deník, pod ním vedle sebe přijatý text a QTC; vpravo Check nahoře a karty dole (ve VKV závodech s mapou: velká mapa vpravo nahoře, Check a Punti v kartách pod ní) |

Ve VKV závodech je mapa volitelná: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Zobrazení › Mapa ve VKV závodech: ano/ne — změnit) (výchozí ano).

Mezi sloupci je dělicí čára, kterou tažením myší sloupce rozšíříte nebo zúžíte (band map, deník, check, body/mapa); zvolené šířky zůstanou, pro každé rozložení.

Panel **Testo ricevuto** (Přijatý text) se zobrazí jen v digitálních druzích provozu (RTTY, PSK, FT8, FT4) a v CW se zapnutým dekodérem. Panel **QTC** se zobrazí jen v závodech s QTC (WAE). V závodech s lokátory je mapa mapou lokátorů. Mapu lokátorů posunete tažením myší; kolečko mění přiblížení (bod pod myší zůstává na místě); dvojklik = znovu vystředěno na váš lokátor. Klik na tečku zobrazí na 15 sekund podrobnosti spojení: značku, čas, pásmo, druh provozu, odeslaný a přijatý soutěžní kód, km, body a bonus. V titulku mapy: **Etichette** (Popisky) (názvy čtverců, když je místo) a **Confini** (Hranice) (pobřeží a státní hranice, i na mapách zón); volby zůstanou. Volba **Stati USA** (Státy USA) zobrazí 50 států (Aljaška a Havaj v rámečku dole): zeleně navázané (podle přijatého soutěžního kódu), s počtem dole.

**Pruh skóre.** Pod pruhem transceiveru, velkým písmem: spojení, body, násobiče (pokud je závod má), QTC a rate. V pruhu transceiveru vedle stavu transceiveru: ve VKV závodech **ODX** (značka a km), se skóre vpravo v pruhu; na KV **skóre**. V deníku poslední sloupec ukazuje nové násobiče a v závodech s bonusy (IAC: nový čtverec) bonus získaný tímto spojením (např. «bonus +500 JN61»).

**Nepovolený druh provozu nebo pásmo.** Pokud propozice na daném pásmu váš druh provozu nedovolují, objeví se pod poli orámovaný řádek s důvodem, například «⚠ 2 m FM: …». Je to jen upozornění: spojení se přesto zapíše. Kde je FM povolena od 10 GHz výše, na těchto pásmech neupozorňuje. Vypíná se v **Tasto Invio** (Klávesa Enter) (kapitola 15).

**Konec závodu.** V posledních 15 minutách vedle hodin čtete «Konec za 12 min», pak «KONEC ZÁVODU». Pozdější spojení zůstanou v deníku s poznámkou «(po konci)» a jsou za 0 bodů. Děje se to jen tam, kde jsou datum a trvání závodu jisté; začátek se opraví v hodinách provozu (Ctrl+O). Vypíná se v **Tasto Invio** (Klávesa Enter) (kapitola 15).

**Řádky deníku.** Klepnutí pravým tlačítkem na řádek deníku otevře okno pro úpravu toho spojení (OK uloží, Zrušit ponechá beze změny; skóre se v každém případě přepočítá od začátku). Klepnutí pravým tlačítkem na prázdnou část deníku otevře nabídku, kolik řádků zobrazit (vše, posledních 5, 10, 15, 20), s položkami pro vybrané spojení; **Ctrl+pravé tlačítko** na řádku ji otevře pro to spojení. Totéž z **Visualizza › Righe del log: … — cambia** (Zobrazení › Řádky deníku: … — změnit), které volby postupně přepíná. S číslem zabere deník výšku těchto řádků a zbytek místa připadne přijatému textu a vodopádu.

### Vlastní rozvržení do oblastí

V **Visualizza › Disposizione pannelli…** (Zobrazení › Rozvržení panelů…) zaškrtněte **Personalizzata** (Vlastní) a pro každý panel zvolte oblast:

| Oblast | Umístění |
|---|---|
| Sinistra (vlevo) | levý sloupec |
| Centro (střed) | horní část středu |
| Centro in basso (střed dole) | dolní část středu |
| Destra in alto (vpravo nahoře) | pravý sloupec, nahoře |
| Destra in basso (vpravo dole) | pravý sloupec, dole |
| Nascosto (skrytý) | panel není vidět |

| Panel | Výchozí oblast |
|---|---|
| Log (deník) | Centro |
| Testo RTTY/CW (text RTTY/CW) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (body) | Destra in basso |
| Cluster | Sinistra |
| Mappa (mapa) | Destra in basso |

Více panelů ve stejné oblasti se stane kartami. Prázdná oblast zmizí; bez středu zabere zbytek místa poslední sloupec. Oddělovače mezi oblastmi se přetahují myší a rozměry zůstávají zachovány mezi spuštěními. **Ripristina le zone di serie** (Obnovit výchozí oblasti) vrátí tabulku výše.

> ℹ Poznámka: Pokud jste QTC nastavili na «Nascosto», ve WAE ho Ctrl+Z vrátí do jeho výchozí oblasti.

### Písma a velikost

**Visualizza › Caratteri e dimensione…** (Zobrazení › Písma a velikost…):

| Pole | Co dělá |
|---|---|
| Interfaccia (rozhraní) | písmo nabídek, panelů, tlačítek a oken. Výchozí Inter (přiloženo, přeškrtnutá nula); nebo systémové písmo |
| Spaziatura fissa (neproporcionální) | písmo značek, polí soutěžního kódu, deníku, přijatého textu. Výchozí Roboto Mono (přiloženo, přeškrtnutá nula) |
| Dimensione (velikost) | 80, 90, 100, 110, 125, 140, 160 %: zvětší nebo zmenší celé okno včetně textu |
| Anteprima (náhled) | zkušební řádek neproporcionálním písmem |

Písmo rozhraní platí plně od příštího spuštění; velikost a neproporcionální písmo ihned (některá pole od příštího spuštění).

**Podle částí okna.** Pod obecnými poli je tabulka s jedním řádkem pro každou část okna: Deník, Bandmap a cluster, Check partial, Přijatý text (RTTY/CW), Body, QTC, Mapa a Řádek zadávání (značka, pole soutěžního kódu a informační řádky pod nimi; klávesy F1–F12 ne). U každé zvolte **písmo** («come il resto» (jako zbytek) = obecné) a **velikost** v bodech, vztaženou k hlavnímu textu části (například značky v check partial nebo pole značky); «auto» = výchozí velikost, uvedená v závorce. Zbytek části (titulky, záhlaví, pole) se úměrně zvětší nebo zmenší, včetně značek kreslených v bandmap a popisků mapy. Náhled ukazuje volbu; **Ripristina** (Obnovit) vrátí řádek na «come il resto / auto», **Ripristina tutte le sezioni** (Obnovit všechny části) vrátí všechny. Volby platí hned po OK, bez restartu, a přičítají se k obecné Velikosti (%).

**Tema** (nabídka Visualizza › Tema (Zobrazení › Motiv)) vybírá jeden ze šesti motivů NBMODES-IC8TEM: **Chiaro** (Světlý), **Notte** (Noc), **Nero** (Černý), **Pastello azzurro** (Pastelově modrý), **Malva** (Slézový) a **Scia meteorica** (Meteorická stopa) (Notte, Nero a Scia meteorica jsou tmavé), nebo, za dělicí čarou, jeden ze tří vlastních motivů YA-CONTEST, všechny tmavé a určené pro dlouhé relace: **Arancione** (Oranžový: teplé hnědé pozadí, ovládací prvky oranžově, upozornění zlatožlutě), **Verde** (Zelený: tmavě zelená konzole, násobiče druhé řady limetkově zeleně) a **Rosso** (Červený: téměř černé pozadí s červenými akcenty, málo modrého světla: vhodný na noc). Ve třech motivech zůstávají stavové barvy rozlišitelné: nová značka světle modře (v Rosso bledě zlatě), nový násobič červeně, duplikát šedě přeškrtnutý. Tečka označuje použitý motiv; změna platí ihned, bez restartu, i pro band map, mapy a dialogová okna, a zůstává uložena. Výchozí motiv je Notte; kdo používal starý tmavý motiv, najde Notte, kdo světlý, najde Chiaro.

### Panely

**Log (deník).** Sloupce: UTC, Banda (pásmo), Modo (druh provozu), Nominativo (značka, s «(dupe)» u duplicitních), Inviato (odesláno), pak jeden sloupec pro každé přijaté pole s popisky závodu, Pt (body) a Molt. (nové násobiče; «×2», «×3», pokud spojení přináší více než jeden). Ve sloupci pásma «⚠» označuje spojení navázané bez CAT; «(k doplnění)» spojení uložené s neúplným soutěžním kódem; «(po konci)» spojení navázané po konci závodu, které je za 0 bodů; «(lok. nepotvrzen)» lokátor navržený programem, který jste vůbec neslyšeli. Dvojklik na řádek: úprava spojení. Pravé tlačítko na řádku: totéž. Delete: po dotazu smaže vybrané spojení. Ostatní volby, mezi nimi **Locatore confermato** (Lokátor potvrzen) a **… è di…** (… je z…; správná země, kapitola 5), jsou pod Ctrl+pravým tlačítkem na řádku. Po klepnutí do deníku stačí psát: písmena, číslice a Enter se vrátí do pole značky.

**Check partial.** Čtyři skupiny: značky z MASTER.SCP/Master.dta, které obsahují to, co píšete (shodná barevně), **N+1** (značky lišící se jedním znakem, seřazené podle typické chyby daného druhu provozu), **Nel log** (v deníku: poslední spojení s podobnými značkami; šedě ta na aktuálním pásmu), **Call history / locatore** (call history / lokátor). Klepnutí na značku: přesune se do pole značky.

**Násobiče podle pásma a druhu provozu** (**Visualizza › Moltiplicatori per banda e per modo…** (Zobrazení › Násobiče podle pásma a druhu provozu…) nebo **Ctrl+M**): okno s tabulkou pro každý typ násobiče (země, zóna, IOTA, provincie…); u každé navázané hodnoty zaškrtnutí ve sloupcích pásem a druhů provozu (CW, SSB, DIG), kde jste ji už navázali, a dole součty. Kde násobič platí pro pásmo **i** pro druh provozu, jsou v políčku pásma písmena druhů provozu: **C** = CW, **S** = SSB, **R** = RTTY (**D** = digitální, pokud jich závod připouští víc); plné = hotovo, bledé = chybí. Po najetí myší se zobrazí celý text. Písmena jsou i v ARI DX (C, S, R), kde ale násobič platí na každém pásmu jen jednou. Aktualizuje se samo při každém spojení; pole **Cerca** (Hledat) filtruje (např. DL, 14, EU-031). Pod každou tabulkou je souhrn: kolik jste jich navázali z kolika možných a seznam chybějících, pokud je množina známá (provincie, státy USA, sekce a ostatní seznamy závodu; zóny CQ 1–40 a ITU 1–90); u IOTA s načteným oficiálním seznamem počet podle kontinentů (EU, AF, AS, NA, OC, SA, AN). U násobičů, které se počítají po pásmech (například powiaty v SP DX RTTY, 380 zkratek), je i řádek pro každé pásmo, «20 m: lavorati 12 su 380, mancano 368» (20 m: navázáno 12 z 380, chybí 368): klepnutím se otevře se seznamem těch, které na tom pásmu chybějí. V mapě volba **Isole IOTA** (ostrovy IOTA) zobrazí navázané skupiny oranžově nad všemi skupinami seznamu.

**Průběh rate** (**Visualizza › Andamento del rate…** (Zobrazení › Průběh rate…) nebo **Ctrl+R**): okno, které se samo aktualizuje po každém spojení (a každých 30 sekund, protože rate posledních minut se mění i bez nových spojení). Duplikáty se nepočítají.

- Nahoře rate ve spojeních za hodinu: **posledních 10 QSO** a **posledních 100 QSO** (jako ve stavovém řádku: spojení dělená časem od nejstaršího z nich do teď), **posledních 60 minut**, **posledních 10 minut** a **nejlepších 60 minut** a **nejlepších 10 minut** závodu s časem, kdy skončily.
- Horní graf: spojení každé hodiny UTC, rozdělená podle **pásma**, podle **druhu provozu** nebo na **run / S&P** (volba **Barre** (Sloupce)). Pevné barvy rozlišitelné i pro ty, kdo špatně vidí barvy; nad osm pásem nebo druhů provozu jdou poslední do «altre» (ostatní). Po najetí myší na hodinu se zobrazí podrobnosti: spojení, body, nové násobiče, rozdělení podle pásma/druhu provozu, run a S&P, kumulované hodnoty a, pokud je, předchozí deník ve stejnou hodinu.
- Dolní graf se stejnou časovou osou: kumulovaná **QSO**, **body za QSO** nebo **skóre** (volba **Cumulato** (Kumulovaně)). Tečkovaná čára pokračuje až do konce závodu při rate posledních 60 minut.
- **Confronta con** (Porovnat s): deník stejného závodu (obvykle z předchozího roku) ze složky deníků, nebo **Altro file…** (Jiný soubor…); zobrazí se čárkovaně, zarovnaný podle hodin od začátku, s kumulovanými spojeními nebo body. **Togli** (Odebrat) ho skryje.
- Tabulky **Per banda** (Podle pásma) a **Per modo** (Podle druhu provozu): spojení, body, nové násobiče, podíl na celku a spojení za poslední hodinu.
- **Proiezione a fine contest** (Projekce na konec závodu): začátek (celá hodina prvního spojení) a konec (z délky v pravidlech, pokud ji definice uvádí), průměrný a aktuální rate, kolik spojení na konci závodu při aktuálním a při průměrném rate a odhadované skóre s dnešními násobiči (ve skutečnosti ještě rostou: je to opatrný odhad).
- **Obiettivo** (Cíl): napište počet spojení nebo bodů; okno řekne, kolik jich chybí a jaký rate je potřeba do konce, a porovná ho s aktuálním. Cíl zůstává uložen.

**Punteggio (bodování).** Tabulka po pásmech se spojeními, body a sloupcem pro každý typ násobiče, pak součty, skóre, vzorec, (od 50 MHz výše) sloupce **Media pt** (Průměr b.) (body na spojení, podle výpočtu v propozicích) a **Media km** (Průměr km) (skutečný průměr vzdálenosti, bez násobičů a bonusových bodů), duplicitní spojení, rate z posledních 10 a 100 spojení a doba trvání.

**Bandmap e cluster (mapa pásma a cluster).** Spoty z aktuálního pásma (ve výchozím stavu za posledních 30 minut) na klikatelném kmitočtovém pravítku (kapitola 11).

**Mappa (mapa).** Tři pohledy z rozbalovací nabídky panelu: **Locatori (VHF)** (lokátory, VKV), **Zone CQ** (zóny CQ), **Zone ITU** (zóny ITU). Výchozí pohled závisí na závodě.

- Lokátory: navázané čtverce zeleně, kružnice 250, 500, 750 a 1000 km, čára pro každé spojení (nejdelší, ODX, žlutě), výseč rotátoru, hledaná stanice jako fialový čtvereček, ODX vypsané dole. Je potřeba váš lokátor ve Stazione.
- Zóny: mapa světa s navázanými zónami zeleně a zónou aktuální značky žlutě; dole «zone lavorate: n/40» (navázané zóny: n/40, nebo n/90).

## 4. Otevření závodu a hlavička Cabrillo

### Nový závod

**File › Nuovo contest…** (Soubor › Nový závod…) otevře seznam závodů. Do pole **Cerca** (Hledat) napište část názvu nebo kódu Cabrillo. Je to tabulka, jeden řádek na závod: **Data** (Datum: kdy se závod jede příště), **Contest** (Závod), **Cabrillo / titolo EDI** (Cabrillo / název EDI: název zapsaný v souboru deníku), **Modi** (Druhy provozu), **Bande** (Pásma), **Ore** (Hodiny). Klik na titulek sloupce řadí, další klik pořadí obrátí; výchozí je řazení podle data, od dneška dál, a zvolené řazení zůstane. Datum psané normálním písmem je zveřejněné; **≈** znamená vypočtené z pravidla závodu (např. «secondo weekend completo di marzo» (druhý celý víkend v březnu)), je třeba ho ověřit; kurzívou jsou závody, u nichž je znám jen měsíc («giorno da fissare» (den bude určen)), a úplně dole ty, u nichž je znám jen už proběhlý ročník. Když myš zastavíte na řádku, zobrazí se text propozic. Vpravo se volí rozsah (**Tutti** (Vše), **HF**, **VHF / UHF / SHF**) a data (**Tutte le date** (Všechna data), **Solo date accertate** (Jen ověřená data), **Prossimi 30 giorni** (Příštích 30 dní)). Závody vyhrazené stanicím jiné země nebo ty, v nichž z vaší země nezískáte body, jsou zobrazeny **šedě** s důvodem vedle názvu (např. «in classifica solo stazioni in Germania» (hodnoceny jen stanice v Německu), «da fuori W/VE non si fanno punti» (mimo W/VE se body nezískávají)); země se určí ze značky v **Stazione** (Stanice). Zůstávají volitelné.

Při spuštění program znovu otevře poslední závod a poslední deník. Pokud se závod otevře bez určeného deníku, soubor je `CODICE_AAAA.yalog`. Když se ten deník nenajde (flash disk, síťový disk nebo cloud ještě nejsou připravené), program se zastaví a zeptá se: **Riprova** (Zkusit znovu), **Scegli il log** (Zvolit deník) nebo **Comincia un log nuovo** (Začít nový deník). Začnete-li nový deník, na předchozí se nezapomene: až se znovu objeví, program vám ho nabídne.

**Závody na etapy nebo večery.** Pokud při spuštění etapa otevřeného deníku už skončila a jiná etapa téhož závodu probíhá nebo začíná do 6 hodin, program sám otevře nový deník se stejnými údaji a oznámí to. Předchozí deník zůstane beze změn: najdete ho v **File › Apri log…** (Soubor › Otevřít deník…). Neděje se to u deníku, který jste v posledních 24 hodinách otevřeli sami; při provozu více operátorů, nebo když data nejsou jistá, se zobrazí jen upozornění. Vypíná se v **Dati e categoria** (Údaje a kategorie), položka **Contest a tappe** (Etapové závody).

**Základní údaje, než začnete.** Po výběru závodu tlačítkem **Avanti** (Další) nebo dvojklikem se otevře formulář s údaji, které půjdou do Cabrillo nebo EDI: značka, lokátor, zóny, výkon, anténa, adresa, údaje, které tento závod dává do výměny (provincie, sekce, IOTA, členské číslo), pásma a druhy provozu, jméno, e-mail, klub, operátoři, kategorie nebo sekce EDI. Předvyplněné jsou hodnoty, které jste v tomto závodě použili naposledy, jinak ty obecné; **Rimetti i dati di Impostazioni › Stazione** (Vrátit údaje z Nastavení › Stanice) obnoví ty obecné. Při změně značky (např. EA8/IC8XYZ) se zóny přepočítají. Název souboru, který se vytvoří, je vidět pod lokátorem. **Apri il contest** (Otevřít závod) vytvoří deník; po **Annulla** (Zrušit) zůstane otevřený ten předchozí. Hned potom se otevře **Controlla i messaggi** (Kontrola zpráv) (kapitola 6).

**File › Apri log…** (Soubor › Otevřít deník…) otevře existující deník `.yalog`: závod, značka, lokátor a kategorie se vrátí na ty, s nimiž vznikl, protože jsou zapsané v deníku.

Při otevření závodu:

- pokud aktuální druh provozu nepatří do závodu, přepne se na první druh provozu závodu;
- pokud pásmo nepatří do závodu, přepne se na pásmo závodu;
- pole soutěžního kódu a sloupce deníku se řídí propozicemi;
- údaje hlavičky a kategorie se vrátí na hodnoty uložené pro tento závod.

### Soubor deníku

Deník `.yalog` je textový soubor, do kterého se pouze připisuje: každé zadání, úprava, smazání a QTC je řádek okamžitě zapsaný na disk. Jmenuje se `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, například `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` («/» se změní na «-»): dva deníky téhož závodu, jeden z domova a druhý z přechodného QTH, se poznají podle názvu. Opravíte-li při otevřeném deníku značku nebo lokátor, změní se i název souboru (ne při provozu více operátorů). V prvním řádku jsou základní údaje deníku. Deníky z předchozích verzí si ponechají svůj název a údaje dostanou při prvním otevření. Pokud se počítač vypne, ztratí se nejvýše rozpracované spojení; řádek zůstavší napůl po havárii se při opětovném čtení přeskočí. **File › Apri cartella dei log** (Soubor › Otevřít složku deníků) otevře složku.

**Stejný deník otevřený dvakrát.** Je-li deník už otevřen v jiné kopii YA-CONTEST, na tomto PC nebo na jiném v síti, otevře se zde **jen pro čtení**, s červeným pruhem nahoře: můžete ho prohlížet a exportovat, ale ne zapisovat, opravovat ani mazat. Pořadová čísla se tak neopakují. Chcete-li psát odsud, zavřete druhou kopii a v pruhu stiskněte **Rileggi il log** (Znovu načíst deník). Neuloží se ani nastavení změněná v kopii otevřené jen pro čtení. Jsou-li otevřené dvě kopie s různými deníky, každá uloží jen to, co jste změnili v ní.

**Deník vytvořený v novější verzi.** Od verze 1.0 je v každém deníku zapsáno, kterou verzí YA-CONTEST byl vytvořen. Když otevřete deník z novější verze, například na druhém PC, které není aktualizované, program nejdřív vedle deníku vytvoří jeho kopii, `…_versione-1-2-0.copia-data-ora.yalog`, a pak to oznámí ve žlutém pruhu nahoře i s cestou ke kopii. Pracovat můžete hned: údaje, které tato verze nezná, nejsou vidět, ale při opravě spojení nebo QTC v deníku zůstanou. Kopie je jen jedna pro každý deník a verzi. Když se kopie nepodaří, pruh řekne proč a deník se přesto otevře. Upozornění se objeví jen tehdy, když se formát deníku opravdu změnil, ne při každé verzi; vypíná se v **Impostazioni › Rete › Backup** (Nastavení › Síť › Záloha), políčko **Log di una versione più nuova** (Deník z novější verze), kopie se ale vytvoří vždy.

### Údaje a kategorie tohoto závodu

**Impostazioni › Dati e categoria di questo contest…** (Nastavení › Údaje a kategorie tohoto závodu…) obsahuje hlavičku Cabrillo, EDI a online skóre. Nahoře **Stazione in questo contest** (Stanice v tomto závodě): značka a lokátor použité jen v tomto závodě (výchozí jsou obecné z **Impostazioni › Stazione** (Nastavení › Stanice); například příležitostná značka nebo lokátor při provozu z přechodného QTH). V pruhu transceiveru se před kmitočtem zobrazí značka a lokátor otevřeného závodu. Jsou to tytéž údaje jako ve formuláři, který se otevírá před novým závodem, a **patří k otevřenému deníku**: jejich změna se ostatních deníků nedotkne. Údaje shodné s obecnými se řídí podle **Impostazioni › Stazione**, když je tam změníte.

Pokud watty překročí limit zvolené kategorie, okno to oznámí: «⚠ 1000 W překračuje limit kategorie LOW (100 W): opravte kategorii nebo watty, je-li to chyba.» Je to jen upozornění. Když změníte výkon, zónu nebo provincii a v deníku už jsou spojení, další upozornění řekne, kolik jich má ještě předchozí soutěžní kód: deník se sám nezmění.

| Pole | Co dělá |
|---|---|
| Nome, Email, Club (jméno, e-mail, klub) | hlavička deníku |
| Operatori (multi-op) (operátoři) | značky operátorů |
| Operatore (operátor) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (asistence) | NON-ASSISTED, ASSISTED (pokud používáte cluster, RBN nebo skimmer) |
| Banda (pásmo) | ALL nebo jediné pásmo (také VHF/UHF/SHF, např. 20M, 2M, 432) |
| Potenza (výkon) | HIGH, LOW, QRP (limity jsou v propozicích) |
| Modo (druh provozu) | MIXED, CW, SSB, RTTY, DIGI, FM; v závodech jediného druhu provozu přesto platí druh provozu závodu |
| Trasmettitori (vysílače) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (stanice) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (čas) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (jen pokud je propozice připouštějí) |
| Progressivo (pořadové číslo) | jen ke čtení: průběžné, nebo od 001 na každém pásmu, podle závodu a kategorie |
| Controllo della categoria (kontrola kategorie) | **Prima dell'invio controlla i QSO fuori dalla categoria** (Před odesláním zkontrolovat spojení mimo kategorii): ve výchozím stavu zapnuto, platí pro všechny závody. Je-li zapnuto, deklarované skóre v Cabrillu je skóre vaší kategorie; je-li vypnuto, skóre celého deníku (kapitola 14) |
| Promemoria d'invio (připomínka odeslání) | **All'avvio ricordami i log ancora da mandare** (Při spuštění připomenout deníky, které ještě nebyly odeslány): ve výchozím stavu zapnuto, platí pro všechny závody (kapitola 14) |
| Contest a tappe (etapové závody) | **All'avvio apri un log nuovo se ne comincia un'altra** (Při spuštění otevřít nový deník, začíná-li další etapa): ve výchozím stavu zapnuto, platí pro všechny závody na etapy nebo večery |

Kategorie slouží i při provozu více operátorů k volbě pravidel vysílání (kapitola 12). S overlayem **CLASSIC** (CQ WW a CQ WPX) program sám spočítá i skóre Classic vedle normálního (kapitola 5, *Hodiny provozu a přestávky*); bez slova CLASSIC v kategorii ho nepočítá. Cabrillo obsahuje kategorii, kterou jste zvolili. V IOTA již uložené slovo DXPEDITION zůstává.

**Staniční deník.** **File › Log di stazione** (Soubor › Staniční deník) otevře deník pro každodenní provoz mimo závody: jediný soubor `STATION_log.yalog`, který nikdy nekončí. Nemá skóre, násobiče ani duplicitní spojení. Zadává se značka, reporty, jméno, QTH a poznámky; pod poli je vidět «Mai collegato» (Dosud bez spojení), nebo kolikrát a kdy jste už se stanicí pracovali.

**File › Copia questo contest nel log di stazione** (Soubor › Zkopírovat tento závod do staničního deníku) přidá spojení z otevřeného závodu a vynechá ta, která tam už jsou.

## 5. Zadávání spojení

### Pole značky a soutěžní kód

Napište značku: vše se samo převede na velká písmena. Od 3 znaků se pod poli zobrazí tři řádky:

1. země, kontinent, zóna CQ, vzdálenost v km a azimut;
2. **DOPPIO su questa banda** (duplicitní na tomto pásmu, šedě), nebo **Nuovo moltiplicatore: …** (nový násobič), nebo **Nuovo · n punti** (nové · n bodů). Značka se obarví jako v N1MM: **zeleně**, má-li cenu aspoň dvou různých násobičů (např. zóna CQ a země), **červeně**, má-li cenu jednoho, přeškrtnutě, je-li duplicitní;
3. se zapnutým QRZ.com jméno, město, lokátor, QSL manažer a LoTW (kapitola 13).

Pole soutěžního kódu se mění podle závodu a, pokud to propozice stanoví, podle značky (např. W/VE nebo DX). V řádku zadávání je za značkou nejprve to, co odesíláte: **RST tx** (lze změnit, například ve smíšeném spojení CW/SSB) a tučně **číslo** a další odesílané údaje, pokud je závod vyžaduje; pak to, co přijímáte (**RST rx**, číslo, lokátor, násobič). Pole RST se samo vyplní hodnotou 599 (59 na fone) a sleduje změnu druhu provozu: při přechodu z CW na SSB se 599 změní na 59 a naopak (report, který jste napsali sami a který není 59/599, zůstane). Program navrhuje už známý soutěžní kód, a to v tomto pořadí: **deník tohoto závodu** (nejnovější spojení se stanicí), **call history** a pro zóny CQ a ITU **cty.dat**. Pokud zónu opravíte, zůstane vaše. U stanic, které se pohybují (/M, /MM, /AM, /R), se poloha z deníku znovu nenabízí. V IARU HF posílají stanice organizací zkratku (DARC, R1…): pole ji přijme místo zóny ITU a pro DA0HQ a podobné se žádná zóna nenavrhuje. Hodnota navržená programem (deník, call history, zóna, IOTA, lokátor) je **šedá a kurzívou**, dokud ji v poli nepotvrdíte mezerníkem, klávesou Tab nebo Enter, nebo ji nepřepíšete: tak odlišíte, co jste slyšeli, od toho, co program očekává. Zápis se nezastaví; když změníte značku, nepotvrzená hodnota se aktualizuje nebo odstraní.

**Pohyb mezi poli.** Mezerník nebo Tab: další pole, postupně přes všechna: značka, RST tx, RST rx, číslo, lokátor. Shift+Tab: předchozí pole. V obou reportech je už vybraná druhá číslice: klávesou `2` se z 59 stane 52. Chcete-li jít raději rovnou na číslo, zapněte v **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Nastavení › Transceiver, klíčovač a zvuk… › Klávesa Enter) **Con Spazio: Salta i rapporti già scritti** (Mezerníkem: Přeskočit už vyplněné reporty); Tab prochází vždy všemi poli.

**Změna reportu.** Z kteréhokoli pole přejde **Alt+V** na přijatý report a **Alt+Shift+V** na odeslaný, s už vybranou druhou číslicí; Enter, mezerník nebo Tab vás vrátí tam, kde jste byli. Na konec reportu můžete připsat **s** (scatter), **a** (aurora) nebo **m** (multipath): `59s`.

**Změna stanice.** Když zvolíte jinou stanici (spot, značku v přijatém textu, v check partial), řádek se vyčistí a začíná se znovu; když jen opravujete značku, už zapsaný soutěžní kód zůstane. O úplné a ještě nezapsané spojení nepřijdete jedním klepnutím: poprvé se objeví «⚠ Spojení s … je úplné, ale nezapsané» a teprve když stejný příkaz zopakujete do 5 sekund, přejde se dál.

**Zkrácená čísla.** Se zapnutým **Numeri abbreviati** (Zkrácená čísla; výchozí zapnuto, kapitola 15) můžete v pořadovém čísle psát N = 9, T nebo O = 0, A = 1: «1TN» se během psaní změní na 109. Do deníku se zapíší číslice.

### Volný zápis: celé spojení na jednom řádku

Píšete-li raději vše na jeden řádek, jako v TACLogu, zapněte **Scrittura libera** (Volný zápis) v **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Nastavení › Transceiver, klíčovač a zvuk… › Klávesa Enter) (ve výchozím stavu je vypnutý). Do pole značky napište jednotlivé části v libovolném pořadí, oddělené mezerou: `IK1ABC JN45OM 59R 014`. Pod polem vidíte, kam která patří: oranžově nejisté, červeně nerozpoznané.

- **Mezerník** odděluje části; **Tab** je vloží do polí a přejde na ně; **Enter** vloží každou část do jejího pole a spojení pokračuje jako obvykle.
- Nerozpoznaná část zůstane v řádku a spojení se nezapíše, ani s Ctrl+Enter. Opravíte ji tak, že ji napíšete znovu.
- Je-li některá část nejistá, je k zápisu potřeba druhý Enter.

| Napíšete | Znamená |
|---|---|
| `59R` | přijatý report 59 |
| `59SR`, `59AR`, `59MR` | přijatý report, přes scatter, auroru nebo multipath |
| `59SS`, `59AS`, `59MS` | odeslaný report, přes scatter, auroru nebo multipath |
| `59S` | přijatý report, přes scatter; pod 5 GHz je nejistý, protože může znamenat «odeslaný» |
| `45` | číslo; je-li to report, napište `45R` |

### Enter: ESM nebo styl CT/QARTest

Volí se v **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Nastavení › Transceiver, klíčovač a zvuk… › Klávesa Enter). Výchozí je ESM.

K zapnutí a vypnutí během provozu slouží tlačítko **ESM** vedle RUN: zelená = zapnuto. Se zapnutým ESM mají rámeček tlačítka F, která se vyšlou při příštím Enteru. Funguje v CW, RTTY i fone.

**Automaticky z RUN do S&P** (jen KV; vypíná se pomocí **Run/S&P automatico** (Automatické Run/S&P), kapitola 15). F1 přepne do RUN a zapamatuje si kmitočet CQ, jeden pro každé pásmo. Otočíte-li VFO o více než 300 Hz v CW a RTTY nebo o 1 kHz na fone, přejde se do S&P; split se nepočítá. **Ctrl+Q** nebo klepnutí na značku **CQ** v band map se vrátí na kmitočet a druh provozu CQ, v RUN. Když přepnete sami, tlačítkem nebo Alt+U, rozhodujete vy, dokud znovu nestisknete F1. Změní-li se kmitočet, automatické CQ se zastaví.

**ESM (jako v N1MM)**, v RUN:

| Situace | Enter provede |
|---|---|
| pole značky prázdné | F1 (CQ) |
| duplicitní značka | jako ostatní: kdo volá znovu, často vás nemá v deníku. S vypnutým **Lavora i doppi in RUN** (Navazovat duplicitní spojení v RUN) (kapitola 15): klávesa s «QSO B4» (výchozí F7) |
| neúplný soutěžní kód | F5 + F2 (jeho značka a soutěžní kód) a fokus na další pole |
| té značce jste už odpověděli a kurzor je na kódu, zatím prázdném | F8 (AGN): žádá o zopakování |
| jako výše, ale v závodě s lokátorem chybí jen lokátor, nebo jen číslo | «LOC?», nebo klávesa, která má «NR?» v textu nebo v popisku (výchozí F9): ptá se jen na to, co chybí |
| úplný soutěžní kód | F3 (TU) a uloží spojení |
| kód úplný, ale značku jste po odpovědi opravili | F5 + F3 (správná značka a TU) a uloží spojení |
| přes předchozí stanici jste napsali jinou | F5 + F2 nové stanici; soutěžní kód té první se smaže |

V S&P:

| Situace | Enter provede |
|---|---|
| pole značky prázdné | nic |
| kurzor na značce | F4 (moje značka) při každém stisku; kurzor tam zůstane |
| kurzor v soutěžním kódu, ještě neúplném | F4 (moje značka) |
| kurzor v soutěžním kódu, úplném (i jen navrženém) | F2 (soutěžní kód) a uloží |
| Ctrl+Enter s úplným soutěžním kódem | F2 (soutěžní kód) a uloží, z kteréhokoli pole |

Když vám stanice odpoví, přejděte do soutěžního kódu mezerníkem nebo klávesou Tab. Po odpovědi se tedy pokračuje jen tehdy, když se tak rozhodnete, a kód navržený programem sám nic nezapíše.

**Otočení VFO v S&P** (jen KV). Když se odladíte od stanice, kterou jste napsali, ale ještě nezavolali, značka se z pole odstraní, takže nezapíšete stanici na kmitočtu jiné. Zůstane v band map tam, kde byla, s bledou značkou «nevolaná». Pokud jste už zapsali soutěžní kód, nic se nemění. Vypíná se pomocí **Cambio di stazione in S&P** (Změna stanice v S&P) (kapitola 15).

**Kdy jde spojení do deníku.** Spojení se zapíše, když zpráva, která ho uzavírá, opravdu odejde. Pokud neodejde (odpojený transceiver nebo port, nepřipravené PTT, nepovolené vysílání, Esc dřív, než začne), pole zůstanou vyplněná a objeví se «⚠ … nezapsáno, zpráva neodešla»: stiskněte znovu Enter, nebo **Ctrl+Enter**, chcete-li přesto zapsat. Při Esc, když už je zpráva na pásmu, je spojení v deníku a program to oznámí. Není-li co vysílat, zapíše se hned.

Na fone jsou F5 + F2 dvě hlasové zprávy po sobě, se zapnutým PTT.

**LOC? a NR?** Na fone, pokud zpráva nemá soubor WAV nebo se žádná klávesa nejmenuje «NR?», se nic nevysílá a upozornění vám řekne, abyste si o údaj řekli hlasem: «Chybí číslo: řekněte si o něj hlasem». Aby se ptal program, zvolte soubor WAV a do jeho popisku napište `NR?`. V CW a RTTY odejde AGN, je-li zpráva «LOC?» prázdná nebo nemá-li žádná klávesa «NR?». Chcete-li vždy AGN, vypněte **Manca un pezzo** (Chybí část kódu) (kapitola 15).

**Styl CT/QARTest**: Enter uloží spojení, když je soutěžní kód úplný; Ins = jeho značka a soutěžní kód; + (i na numerické klávesnici) = F3 (TU) a uloží. Chybí-li některé pole: «⚠ chybí …: spojení nezapsáno».

Klávesa **Ins** odešle «jeho značka + soutěžní kód» i v režimu ESM.

**«NR?» po zápisu.** S prázdným polem značky zopakují F2, Ins a ostatní zprávy s pořadovým číslem soutěžní kód posledního spojení, které jste zapsali, s jeho číslem (F1 a F3 ne). Na fone vám spodní lišta ukáže číslo, které máte zopakovat hlasem: «Opakuji 123 stanici …».

### Čekající značky (Alt+A)

Jste v RUN a volají vás dvě stanice: napište první značku a stiskněte **Alt+A** (nebo **Modifica › Metti in attesa il nominativo scritto** (Úpravy › Zařadit napsanou značku do čekání)). Značka přejde do řádku «Čekají», pole se uvolní a děláte druhou stanici. Po zapsání spojení přejde první čekající **sama do pole**: nic se nevysílá, odpovíte vy klávesou Enter. Platí v CW, SSB i RTTY; v CW a RTTY lze také použít **Ctrl + klepnutí** na značku v přijatém textu.

- **Klepnutí** na čekající značku: hned do pole; **pravé tlačítko**: odebrat. Barvy jsou stejné jako v band map.
- Už navázané stanice se zařadí s upozorněním; s vypnutým **Lavora i doppi in RUN** (Navazovat duplicitní spojení v RUN) (kapitola 15) se nezařadí.
- Pokud jste už zapsali soutěžní kód té stanice, značka zůstane v poli.
- Řádek se vyprázdní, když změníte druh provozu, přeladíte se o více než 1 kHz nebo přejdete do S&P.

**Jediná zpráva.** V RTTY, když někdo čeká, vyšle Enter, který uzavírá spojení, místo F3 jedinou zprávu, která zavolá i dalšího: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. V CW se to děje jen tehdy, když zapnete **Nominativi in attesa in CW** (Čekající značky v CW) (kapitola 15): `DL1ABC TU NOW OK2XYZ 5NN 124`. Na fone nikdy.

**Nedokončená spojení na VKV.** Od 50 MHz výše, pokud jste už stanici odpověděli nebo jste něco přijali a signál zmizí, **Alt+A** ji zařadí mezi spojení **Da finire** (K dokončení) pod poli. V S&P tam jde vždy. Číslo se uvolní: když stanice zavolá znovu, dostane nové.

- **Klepnutí** na značku: kmitočet, druh provozu a to, co jste přijali, se vrátí na své místo, i části, které program nerozpoznal.
- **Pravé tlačítko**: **Gira l'antenna a …°** (Natočit anténu na …°), tedy do tehdejšího směru, nebo **Togli dall'elenco** (Odebrat ze seznamu). Anténa se otáčí jen odsud.
- Vidět je jich šest; ostatní jsou v **altri … ▾** (další: … ▾).
- Seznam zůstane, i když program zavřete. Stanice z něj zmizí, když na tom pásmu spojení zapíšete, i s opravenou značkou; když tento zápis vrátíte zpět, vrátí se do seznamu, dokud je deník otevřený. Ve skupině v IAC vidí každý své.

### Kontroly před uložením

Před uložením program kontroluje pole:

| Pole | Kontrola |
|---|---|
| Lokátor | 6 znaků (nebo 8; 4 tam, kde to propozice připouštějí), platný |
| 4znakový čtverec | pokud závod chce čtverec, platný (např. JN61); pokud chce 6 znaků, spojení se zapíše jen s Ctrl+Enter a je za 0 bodů, dokud ho nedoplníte. Na 50 MHz u stanic mimo Region 1 stačí 4 |
| Pořadové číslo | jen číslice, nejvýše 5 |
| Zóna CQ | 1–40 |
| Zóna ITU | 1–90 (v IARU HF také zkratka organizace) |
| Pole se seznamem | hodnota je v seznamu přípustných (provincie, státy, sekce…) |

V závodech UBA (UBA DX, PSK63, Spring, ON Contest) **sekce UBA, která není v seznamu**, nic neblokuje: spojení se uloží tak, jak je zapsané, a pod poli se objeví «⚠ sezione … non in elenco — accettata come scritta» (sekce … není v seznamu — přijata, jak je zapsána); spojení se také zařadí mezi spojení ke kontrole (File › Verifica del regolamento (Soubor › Kontrola podmínek)). «XXX» (nečlenové) v seznamu je: žádné upozornění, ale v UBA DX neplatí jako násobič. Belgické speciální značky (OR, OS, OQ, OP0…) se počítají jako samostatný prefix, určený jako ve WPX (OR50UBA → OR50, OS0S → OS0).

Totéž platí pro státy, provincie a sekce v závodech ARRL (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day a v QSO party: zkratka mimo seznam se zapíše tak, jak je napsaná, s upozorněním, ale **nedává násobič**, dokud ji neopravíte. Zkratky, které označují totéž místo, se počítají jako jedna: PQ a QC, PEI a PE, NWT a NT a téměř všude NL a NF.

Pokud pole nevyhovuje, spojení se neuloží: zpráva řekne, co je špatně, a fokus přejde na dané pole. **Ctrl+Enter** uloží i tak.

Je-li **soutěžní kód neúplný**, Ctrl+Enter otevře okno «Neúplné spojení»: řekne, co chybí a že takto je spojení za 0 bodů. **Salvalo lo stesso (S)** (Přesto uložit (S)) ho uloží do deníku s poznámkou «(k doplnění)», **Non salvarlo (N)** (Neukládat (N)) ho zahodí, Esc se vrátí do polí. V **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Nastavení › Transceiver, klíčovač a zvuk… › Neúplné spojení) můžete zvolit **Salva e consuma il numero** (Uložit a spotřebovat číslo): uloží se hned, bez dotazu. Ani v jednom případě se nevysílá. Spojení k doplnění nedělá z pozdějšího dobrého spojení duplicitní; po doplnění získá body zpět.

**Podezřelá značka.** Když značka není v databázích a existuje podobná, jakmile přestanete psát (nebo opustíte pole), objeví se pod poli «… není v databázi; možná …». Je to jen upozornění: Enter nezastaví.

**Neznámá země a přenosné stanice.** Pod poli se může objevit také «neznámá země: zkontrolujte značku», když ji cty.dat nezná, a «už navázáno jako IK1ABC v 12:34», když už je stanice v deníku s /P, /QRP, /M nebo /A, či bez nich. Vypínají se v **Tasto Invio** (Klávesa Enter) (kapitola 15).

Dále jsou tu **měkká upozornění**, která vyžadují druhý Enter:

- lokátor jiný než ten známý pro tuto značku (mimo VKV závody; pro VKV viz níže);
- pořadové číslo mnohem vyšší než čísla přijatá za poslední dvě hodiny (je potřeba aspoň 10 spojení);
- kmitočet mimo všechna pásma («… kHz je mimo všechna pásma: v deníku by šlo do …»).
- nemožný report (např. 95);
- nedopsaná značka (např. «IK8?»);

- IOTA: reference, která v seznamu neexistuje, patří k jiné zemi DXCC než značka, nebo se liší od té, která je pro tu značku známá (z deníku, z call history, ze spotu clusteru nebo ze země).

Při prvním Enter se zobrazí upozornění (žlutě, s «Invio di nuovo per registrare» — znovu Enter pro uložení); při druhém Enter se spojení uloží.

**VKV závody: lokátor k potvrzení.** V závodech s výměnou lokátoru (od 50 MHz výše), pokud přijatý lokátor nesouhlasí s lokátorem z předchozího spojení se stejnou stanicí v tomto deníku, z call history nebo z databází (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), objeví se před uložením krátký dotaz, například «JN61FW atteso (call history): registro JN61FX?» (očekáván JN61FW (call history): uložit JN61FX?). **Enter** = Ano, spojení se uloží se zapsaným lokátorem; **Esc** = Ne, vrátíte se do pole lokátoru a opravíte ho. Je-li stanice známa ve více čtvercích a zapsaný lokátor je jedním z nich, program se na nic neptá. Neobvyklé vzdálenosti se během provozu nehlásí, jen v kontrole podmínek.

**Lokátor a země.** Nejsou-li v daném čtverci známy stanice z té země, objeví se pod poli například «JN41: zde nejsou známy stanice DL». Enter nezastaví; v závodech přes Měsíc se nezobrazuje.

**Neslyšený lokátor.** Když spojení zapíšete s lokátorem ještě šedým, tedy navrženým programem, zůstane označené «(lok. nepotvrzen)». Potvrdíte ho tak, že před zápisem projdete polem mezerníkem, klávesou Tab nebo Enter; později použijte **Locatore confermato** (Lokátor potvrzen) (Ctrl+pravé tlačítko na spojení) nebo označení odstraňte v okně **Modifica QSO** (Úprava spojení). Označení zůstává ve vašem deníku: do souborů k odeslání se nezapisuje.

### IOTA: skupina a násobič v druhém druhu provozu

V závodech s polem IOTA (RSGB IOTA):

- když pole obsahuje referenci, v prvním řádku pod poli se zobrazí **reference · název skupiny** (např. «EU-017 · Eolie (Aeolian) Islands»); seznam IOTA musí být ve složce `dati` (kapitola 2);
- po zadání značky se prázdné pole IOTA samo vyplní očekávanou referencí: nejprve z deníku závodu, pak z call history, pak z posledního spotu clusteru s referencí v komentáři, nakonec ze země DXCC, pokud odpovídá jediné skupině IOTA (např. G = EU-005). Pokud ji opravíte, zůstane vaše;
- žlutě upozornění: neexistující reference, reference jiné země DXCC, reference odlišná od očekávané;
- v závodech, kde se stejný násobič počítá podle pásma **i podle druhu provozu** (IOTA: CW a SSB), pokud je reference navázaná v jednom druhu provozu a ve druhém ne, zobrazí se například «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 navázána v CW na 20 m, chybí v SSB): je čas požádat o QSY na fone, nebo si to zapamatovat, až stanice přejde na SSB.

### Příkazy v poli značky

Napište a stiskněte Enter:

| Napíšete | Stane se |
|---|---|
| kmitočet v kHz (např. `14025.3`) | QSY na tento kmitočet |
| kmitočet pod 1000 (např. `025.3`) | QSY v rámci téhož pásma: aktuální MHz zůstanou |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | změna druhu provozu |

### Duplicitní spojení, násobiče a body

Skóre se samo přepočítá při každém spojení, úpravě nebo smazání. Duplicitní spojení zůstanou v deníku s «(dupe)» a mají nulovou hodnotu.

**Stanice /MM v CQ WW (CW, SSB a RTTY).** Námořní mobilní stanice nemají zemi: platí jen jako násobič zóny, nikdy jako země, bez upozornění. Zóna je ta, kterou přijmete (zóna domovské značky se nenabízí a neporovnává se s cty.dat); body se počítají podle kontinentu této zóny (I2XYZ/MM v zóně 15 má pro Itala hodnotu 1 bodu, ne nulu jako stejná země). Zóny ležící na dvou kontinentech (20, 28, 40) a /MM bez zóny se počítají jako jiný kontinent. Ve WPX /MM nemění prefix. Odesílané pořadové číslo je nejvyšší již odeslané + 1, takže se po smazání neopakuje. Zda je průběžné, nebo od 001 na každém pásmu, rozhodují podmínky závodu (IARU R1 VHF/UHF/µW a téměř všechny VKV závody na km: pro každé pásmo; Field Day di Ferragosto: průběžné). V některých závodech závisí na **kategorii**: v CQ WPX multi-two a multi-multi, v ARI DX a Russian DX multi-multi, v OK-OM DX multi-two a v Trans-Tasman multi-multi začíná od 001 na každém pásmu, v ostatních kategoriích je průběžné. Volbu najdete v **Impostazioni › Dati e categoria di questo contest** (Nastavení › Údaje a kategorie tohoto závodu), řádek «Progressivo» (Pořadové číslo).

### Oprava deníku

| Akce | Jak |
|---|---|
| Upravit spojení | dvojklik na řádek, nebo **Modifica › Modifica QSO selezionato (o l'ultimo)** (Úpravy › Upravit vybrané spojení (nebo poslední)) |
| Smazat spojení | Delete na řádku, nebo **Modifica › Cancella QSO selezionato** (Úpravy › Smazat vybrané spojení); program žádá potvrzení |
| Vrátit poslední změnu | **Ctrl+Shift+Z**, nebo **Modifica › Annulla ultima modifica al log** (Úpravy › Vrátit poslední změnu deníku) |
| Vymazat řádek zadávání | **Alt+W** |
| Přiřadit značce správnou zemi | Ctrl+pravé tlačítko na spojení v deníku, **… è di…** (… je z…) |

**Před smazáním** okno řekne, o které spojení jde a o co přijdete (násobiče a body): **Cancella (C)** (Smazat (C)), **Non contare, X-QSO (N)** (Nepočítat, X-QSO (N)), **Annulla (A)** (Zrušit (A)). Enter i Esc akci zruší. Dotaz se vypíná v **Modifica › Chiedi prima di cancellare** (Úpravy › Před smazáním se zeptat).

Okno **Modifica QSO** (Úprava spojení):

| Pole | Co dělá |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (čas UTC) | čas spojení |
| Frequenza (kmitočet) | v kHz (14025.0) nebo v MHz (14.025); pásmo se přepočítá z kmitočtu |
| Modo (druh provozu) | druh provozu spojení; při přechodu z CW na SSB se výchozí reporty 599 změní na 59 a naopak, i v odeslaném soutěžním kódu |
| Nominativo (značka) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Přijato: RST, Přijato: Lokátor, …) | jedno pole pro každou položku soutěžního kódu závodu (jako samostatná pole ADIF: RST_RCVD, SRX, GRIDSQUARE…); má-li spojení hodnoty navíc, objeví se **Ricevuto: altro** (Přijato: ostatní) |
| RST inviato (Odeslané RST) | pokud ho změníte a nesáhnete na odeslaný soutěžní kód, aktualizuje se i soutěžní kód (RST_SENT v ADIF) |
| Progressivo inviato (odeslané pořadové číslo) | pokud změníte číslo a nesáhnete na odeslaný soutěžní kód, aktualizuje se i soutěžní kód |
| Scambio inviato (odeslaný soutěžní kód) | jak se zobrazí v Cabrillo (např. 599 015) |
| Trasmettitore (vysílač) | jen v kategoriích se dvěma signály: kdo spojení navázal, TX1 nebo TX2 (run nebo mult); v Cabrillu je to poslední sloupec |
| Registrato col CAT perso (zapsáno bez CAT) | jen u takových spojení: označení odstraňte, až zkontrolujete pásmo a kmitočet |
| Locatore non confermato (lokátor nepotvrzen) | jen u takových spojení: označení odstraňte, pokud jste ho opravdu slyšeli; při změně lokátoru zmizí samo |

Upravuje se kopie: spojení v deníku se změní až po OK. Není-li čas, kmitočet nebo pořadové číslo platné, okno zůstane otevřené a řekne, co je špatně; nemožný údaj (zóna 82, neexistující provincie) lze ponechat pomocí **Salva lo stesso** (Přesto uložit). Funkce zpět platí pro zadání, úpravy a smazání provedená od otevření deníku; série QTC uložená najednou se odebere jedním krokem, a stejně tak import. Při provozu více operátorů vrací jen to, co jste udělali na tomto PC, a přenese se i na ostatní pracoviště. **Non contare (X-QSO)** (Nepočítat): zaškrtávací políčko v okně úprav (pravé tlačítko na řádku) nebo položka v nabídce Modifica ponechá spojení v deníku s 0 body a bez násobičů; řádek ukazuje «(non conta)» (nepočítá se) a v Cabrillu vyjde jako `X-QSO:`, takže protistanice není hodnocena jako «není v deníku». Se stanicí lze navázat spojení znovu. Nepočítají se ani řádky `X-QSO:` z importovaného Cabrilla. V souborech EDI vyjde jako řádek `ERROR`: 0 bodů, čas a číslo, které jste odeslali, zůstanou.

**Tato značka je z…** Když cty.dat přiřadí stanici špatnou zemi (expedice, příležitostná značka), pravé tlačítko na spotu a **… è di…** (… je z…), nebo Ctrl+pravé tlačítko na spojení v deníku: vyhledejte zemi a podle potřeby napište zónu CQ a ITU. Platí i s /P, /M a /QRP a pro všechny závody; body a násobiče se hned přepočítají. Pomocí **Togli l'eccezione** (Zrušit výjimku) bude vše zase jako v cty.dat.

### Hodiny provozu a přestávky (Ctrl+O)

Mnoho pravidel omezuje hodiny provozu jednotlivého operátora: CQ WPX 36 hodin ze 48, WAE 36 ze 48, ARRL 10 m 36 ze 48, Sweepstakes 24 z 30 (všechny stanice), ARRL RTTY Roundup 24 z 30 s nejvýše dvěma přestávkami, NAQP 10 z 12, IOTA 12 z 24 v kategorii 12 hodin, CQ WW a WPX «Classic» 24 ze 48, VHF «6 hodin» v nejvýše dvou úsecích. CQ WW, ARRL DX a IARU HF žádné omezení nemají. **Visualizza › Ore di attività e pause** (Zobrazení › Hodiny provozu a přestávky) (Ctrl+O) ukazuje pro kategorii zvolenou v *Dati e categoria di questo contest* (Údaje a kategorie tohoto závodu):

- pravidla: maximum hodin, minimální přestávku, nejvyšší počet přestávek nebo úseků, pravidlo 10 minut a změny pásma za hodinu u multi, se zdrojem v pravidlech (dosud nepotvrzené limity jsou označeny jako předběžné);
- velkým písmem využité hodiny, zbývající hodiny (zeleně, oranžově pod 30 minut, červeně když došly), probíhající přestávku a kolik přestávky musíte ještě udělat, abyste došli do konce;
- časovou osu závodu: provoz modře, platné přestávky zeleně, příliš krátké mezery (které se počítají jako provoz) oranžově, ohlášené přestávky nad pruhem, «teď» červeně;
- seznam úseků bez spojení, s těmi, které platí jako přestávka, i s těmi, které ne;
- rady: v kolik hodin hodiny dojdou, když budete vysílat bez přerušení, kolik přestávek zbývá, hodiny dne s dosud nejmenším počtem spojení (nejlepší na přestávku).

**Jak se počítá.** Stejně jako u log checkerů je každá minuta s alespoň jedním spojením (nebo jedním QTC ve WAE) provoz; řada minut bez spojení je platná přestávka jen tehdy, když dosáhne minimální délky, jinak se počítá jako provoz. Mezi dvěma spojeními proto nechte o minutu víc, než je minimum: pro přestávku 60 minut po spojení ve 12:00 další ve 13:01 nebo později (12:00 → 13:00 nechá jen 59 volných minut). Čas před prvním spojením a po posledním je přestávka; ve Stew Perry se i tyto minuty počítají jako provoz, pokud je mezera kratší než 30 minut. V ARRL RTTY Roundup platí jen dvě nejdelší přestávky. Pokud limit překročíte, program řekne, od kolika hodin a kolik spojení se nemusí započítat (mnoho pravidel počítá jen první hodiny). Je to jen upozornění, kromě 6hodinových kategorií na VKV (viz níže): můžete dál zapisovat a spojení navíc zůstanou v deníku i ve skóre (i ve Sweepstakes, 24 hodin z 30): rozhodne log checker.

**6hodinové kategorie na VKV** (Trofeo ARI 59 a 60, Marconi 59, IARU 6H a podobné). Čas běží od prvního spojení a nedá se zvolit: platí první dostatečně dlouhá přestávka, měřená od jednoho spojení k druhému. Zde spojení navázaná po uplynutí 6 hodin zůstanou v deníku, ale jsou za 0 bodů. V Marconi jde 6 hodin v kuse, včetně přestávek. Kde se hodiny počítají pro každé pásmo zvlášť (Trofeo ARI, Marconi, IARU 6H), počítají i okno a upozornění každé pásmo samostatně: okno ukazuje používané pásmo, nebo pásmo posledního spojení, a napíše které. V kontrole propozic je pásmo na začátku řádku, např. «2 m: …».

**Skóre Classic.** Je-li v kategorii overlay CLASSIC (CQ WW, CQ WPX), objeví se pod skóre «Classic (prime 24 h di attività)» (Classic (prvních 24 h provozu)) se skóre jen za prvních 24 hodin provozu, počítaných jako výše s přestávkami aspoň 60 minut: podmínky říkají, že má-li deník víc, počítá se jen prvních 24. Pokud jste je překročili, řádek uvede, od kterého času se spojení do Classic nepočítají; normální skóre zůstává za celý deník. Stejný řádek je v souhrnu i v kontrole podmínek.

**FT4 Field Day, dvanáctihodinové kategorie.** V poli «Čas» zvolte 12-HOURS: program sám započítá 12 hodin UTC s nejvíce body, i když nejdou po sobě; vedle skóre je pak například «(12/20 h)».

**Ohlášené přestávky.** «Inizio pausa» (Začátek přestávky) a «Fine pausa» (Konec přestávky) označují přestávku, kterou právě děláte; «Aggiungi pausa…» (Přidat přestávku…) zapíše přestávku ručně (`gg/mm hh:mm - gg/mm hh:mm`, i jen `hh:mm - hh:mm`, s poznámkou za středníkem). Program řekne, zda je platná, zda je příliš krátká nebo zda je v ní spojení. Vždy se počítají minuty bez spojení v deníku: ohlášení přestávky slouží k jejímu sledování. Začátek závodu se odvozuje z pravidel a z prvního spojení; pomocí «Cambia inizio…» (Změnit začátek…) ho zvolíte sami. V závodech na kola nebo večery platí ručně zapsaný začátek jen pro své kolo, tedy pro to v daný den s nejbližším časem: ostatní pásma a ostatní večery si svůj čas ponechají. **Zkušební spojení.** V čas začátku, pokud je v deníku málo spojení (nejvýše 30) z předchozích tří hodin, se program zeptá, zda je archivovat a začít znovu od 001; úplná kopie deníku zůstane ve složce deníků v souboru `.prova-….yalog`. Okno nepřebírá fokus, takže můžete dál psát. Pokud pravidla čas neuvádějí, otázka se objeví až poté, co ho zvolíte pomocí «Cambia inizio…».

**Probíhající přestávka.** V závodech s omezeným počtem hodin se po 10 minutách bez spojení objeví vedle hodin například «Přestávka 0:42, platná v 04:01»; jakmile platí, změní se na «už platná». Když začnete znovu v posledních 20 minutách předtím, než začne platit, a tuto přestávku potřebujete, program upozorní a příkaz se neprovede: zopakujte ho, chcete-li pokračovat v provozu, Esc, chcete-li zůstat v přestávce. Pokud už voláte, na nic se neptá.

**Časy na pásmu.** Má-li vaše kategorie pravidlo 10 minut nebo nejvyšší počet změn za hodinu, vidíte vedle hodin «20 m: volno v 14:13» a «změny 9/10»: platí i pro jednotlivé operátory (například v EUHFC, kde se počítá i změna druhu provozu). Oranžová znamená, že jste na hranici, červená, že by spojení právě teď porušilo pravidlo; přeladíte-li se příliš brzy, upozornění řekne proč. S jediným PC se vysílání neblokuje; s více pracovišti v síti ano, kromě mikrofonu (kapitola 12, **TX ZAKÁZÁNO**).

Oba odpočty a jejich upozornění se vypínají v okně hodin provozu (Ctrl+O).

**CQ Bande Basse Italia, 160 m.** Pravidla dovolují nejvýše 10 minut od prvního QSO na 160, pak 10 minut přestávku; QSO na jiném pásmu ukončí relaci. Vedle hodin je odpočet («160 m: do 18:42» nebo «160 m: přestávka do 18:53»), s upozorněním 2 minuty před koncem. QSO během přestávky lze zapsat, ale program upozorní; oznámí to i tehdy, když na 160 m přejdete dřív, než přestávka skončí. Přijaté číslo MDXC se píše do třetího pole: platí za 10 bodů (20 za IQ a IY).

Když zbývá 30 a 10 minut provozu a když dojdou, objeví se upozornění ve spodní liště (vypíná se ve stejném okně).

**PC zůstává vzhůru.** Během závodu, když je deník otevřený, PC nepřejde do režimu spánku a obrazovka zůstane zapnutá; po skončení závodu nebo po zavření programu je vše jako dřív. Ve výchozím stavu je to zapnuto a vypíná se v tomto okně. V Linuxu je potřeba `systemd-inhibit`, na Macu `caffeinate`, obvykle už jsou v systému; v Linuxu a na Macu to ještě nebylo vyzkoušeno.

**Hodiny.** Při spuštění a pak každou hodinu se program zeptá na čas serveru NTP (pool.ntp.org, pak time.google.com) a upozorní, pokud se hodiny PC liší o více než 2 sekundy, a řekne o kolik: synchronizujte čas v operačním systému, nejlépe před závodem, protože časy spojení pocházejí z PC. Čas PC se nemění. Kontrola se vypíná nebo hned opakuje v okně hodin provozu; pokud není síť nebo je port UDP 123 zavřený, program to jednou oznámí: porovnejte čas ručně.

### Kontrola podmínek a spojení ke kontrole

**File › Verifica del regolamento** (Soubor › Kontrola propozic) zkontroluje deník před odesláním: kategorii, výkon odeslaný v kódu nad maximum kategorie (ARRL DX mimo W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Odeslaný výkon 1000 W, kategorie LOW (max 100 W))), nepovolená spojení nebo spojení mimo segment, hodiny provozu a přestávky, skóre Classic, je-li deklarováno, pravidlo 10 minut a změny pásma (počítané na vysílač, a kde to propozice stanoví, i pro druh provozu), pořadová čísla, která nerostou, kam a kdy deník poslat. Pod tím je seznam **QSO da rivedere** (spojení ke kontrole), jedno na řádek s důvodem:

- značka, která není v MASTER.SCP (u /P, /MM a podobných platí i domovská značka): «unico, non in MASTER.SCP» (jedinečná, není v MASTER.SCP), pokud jste ji navázali jen jednou, jinak kolikrát;
- bez načteného MASTER.SCP všechny jedinečné značky;
- zóna CQ nebo ITU jiná než očekávaná: z call history, nebo z cty.dat u zemí s jedinou zónou (u USA, Kanady, asijského Ruska, Austrálie, Brazílie a dalších zemí s více zónami jen z call history). Stanice /MM v CQ WW se neporovnávají.
- VKV závody (ne ty přes Měsíc): vzdálenost nad věrohodné maximum pro pásmo a druh provozu, «spesso un locatore copiato male» (často špatně zapsaný lokátor). Maxima pro fone a CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 a 9 cm 1000, 6 a 3 cm 900, 24 GHz 600, milimetrové vlny 400–200; s FT8/FT4 a meteor scatter (MSK144, JT6M, FSK441) o něco víc (2 m: 2500 a 2400 km). Pásmo 6 m (Es, F2) se nekontroluje.
- ARRL 160 m: sekce ARRL/RAC, která nesouhlasí s oblastí značky (např. W1ABC, který předá STX; KH6 = PAC, KL7 = AK, KP4 = PR nebo VI, VE3 = ONE/ONN/ONS/GH). Během spojení se stejné upozornění objeví pod poli («— accettata come scritta» (přijata, jak je zapsána)) a spojení se uloží, jak je: v USA lze vysílat mimo vlastní oblast, přenosná «W1ABC/5» platí pro oblast 5.
- hodnota přijatá mimo seznam (např. «sezione QQQ non in elenco» (sekce QQQ není v seznamu) nebo powiat v SP DX RTTY, který není v oficiálním seznamu);
- spojení zapsané bez CAT: «zkontrolujte pásmo a kmitočet»;
- spojení navázané při provozu více operátorů, když pravidlo zakazovalo vysílat: «zkontrolujte změny pásma» (kapitola 12);
- druh provozu, který závod nepřipouští: 0 bodů;
- pásmo, nebo druh provozu na tom pásmu, které propozice nedovolují;
- spojení k doplnění s údajem, co chybí, a spojení navázaná po konci závodu;
- nepotvrzený lokátor a lokátor, který nesouhlasí se zemí;
- nemožný report a neúplná značka;
- neznámá země a stejná stanice navázaná s /P, /QRP, /M nebo /A i bez nich;
- zóna, okres, sekce, ostrov nebo lokátor jiné než ty, které tatáž stanice předala v ostatních spojeních: «Zóna 04, v ostatních spojeních 05»;
- značka udělaná jen jednou a téměř stejná jako značka navázaná víckrát: «podobná K5ZD, navázáno 3krát».

**ARRL 10 m, smíšený kód.** W/VE a XE (také KH6 a KL7) předávají stát nebo provincii, DX stanice pořadové číslo. Pokud DX stanice předá zkratku nebo W/VE/XE předá číslo, spojení se uloží, jak je zapsané, s neblokujícím upozorněním pod poli («… — accettato come scritto» (… — přijato, jak je zapsáno)); kontrola podmínek uvede, kolik jich je. Spojení má svou bodovou hodnotu; číslo místo státu nedává násobič, zatímco u DX stanice násobič stejně vyplývá ze značky.

**QTC ve WAE.** Kontrola propozic i kontroly Cabrilla také řeknou, zda se QTC, které jste odeslali, liší od spojení, jak je teď v deníku («odesláno «0648 DL1ABC 12», v deníku je teď «0648 DL1ABD 12»»), nebo zda to spojení už neexistuje. V souboru zůstane QTC tak, jak bylo opravdu odesláno.

**Dvojklik** na řádek otevře **Modifica QSO** (Upravit spojení); po OK se seznam aktualizuje. Správné značky zůstanou, jak jsou: seznam slouží k jejich opětovné kontrole, nic neodstraňuje.

Ve WAE následuje seznam **QTC da rivedere** (QTC ke kontrole), jeden řádek na sérii: čas mimo dobu závodu; značka z přijatého řádku, která není v MASTER.SCP (je-li načten); neúplná série (méně řádků, než je uvedeno v «n/m») nebo řádek bez času, značky či čísla; číslování vlastních sérií přeskočené, opakované nebo pozpátku a série od stejné stanice přijatá dvakrát; víc než 10 QTC se stejnou stanicí; spojení hlášené samotné stanici; QTC v nepovoleném směru (EU-EU nebo DX-DX v CW/SSB).

## 6. Makra F1–F12

Klávesy F1–F12 (nebo tlačítka vpravo od řádku zadávání) odešlou makro aktuálního druhu provozu: CW, RTTY (také PSK a ostatní digitální druhy) nebo hlasovou zprávu v SSB, FM a AM. Na tlačítku je popisek makra.

**Pravé tlačítko myši na tlačítku**: otevře se malé okno se zprávou této klávesy v používaném druhu provozu a v používané sadě; **Tutte le macro…** (Všechna makra…) otevře úplné okno.

**Jiné zprávy v S&P.** Každá klávesa může mít vlastní zprávu pro S&P, v CW, RTTY i na fone. Je nepovinná: je-li prázdná, platí v S&P ta z RUN, a ve výchozím stavu jsou všechny prázdné. Chcete-li ji napsat, přejděte do S&P a stiskněte na tlačítku pravé tlačítko myši: **Messaggio di RUN…** (Zpráva pro RUN…) otevře zprávu pro RUN, **Togli la versione S&P** (Odebrat verzi S&P) se vrátí ke společné zprávě. Tlačítka se zprávou pro S&P jsou *kurzívou*. Má-li F1 v S&P zprávu bez «CQ» (například `QRL?`), nepřepne do RUN. Zprávy pro QTC mají jen jednu sadu.

### Výchozí makra

| Klávesa | CW | RTTY | SSB (popisek) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (soutěžní kód) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (moje značka) |
| F5 | `!` | `!` | Suo call (jeho značka) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** je zpráva bez klávesy: posílá ji ESM, když chybí jen lokátor. V CW a RTTY se píše v okně **Controlla i messaggi** (Kontrola zpráv) (viz níže) nebo v okně zpráv, řádek **ESM: manca il locatore** (ESM: chybí lokátor); na fone je to soubor WAV, který se volí tamtéž.

### Kontrola zpráv

Pokaždé, když začínáte nový závod, se po základních údajích otevře **Controlla i messaggi** (Kontrola zpráv). Pro každý druh provozu závodu je tam jedna karta: vlevo je, jak je která zpráva napsaná, vpravo, jak půjde na pásmo, s příkladem značky. Nic se zde nevysílá.

- Problémy jsou označeny ⚠: prázdné CQ nebo CQ bez vaší značky, prázdný nebo chybějící soutěžní kód, nerozpoznaný příkaz ve složených závorkách, soubor WAV, který už neexistuje.
- V CW a RTTY opravíte text přímo tam; na fone **▶** přehraje soubor, bez PTT.
- V závodech s lokátorem je poslední řádek, **ESM**, zpráva «LOC?».
- **Vanno bene, comincia** (Jsou v pořádku, začít) (také Enter) uloží; **Tutte le macro…** (Všechna makra…) otevře úplné okno; **Chiudi senza cambiare** (Zavřít beze změn) nechá vše, jak bylo.

### Proměnné

| Proměnná | Nahradí se |
|---|---|
| `*` nebo `{MYCALL}` | vaší značkou |
| `!` nebo `{CALL}` | značkou z pole |
| `#` nebo `{NR}` | pořadovým číslem k odeslání (3 číslice) |
| `{EXCH}` | soutěžní kód k odeslání podle závodu; report je ten z pole **RST tx** |
| `{LOC}` | vaším lokátorem |
| `{WIPE}` | nevysílá: vymaže řádek zadávání |
| `{SPOT}` | nevysílá: pošle do clusteru spot značky z pole na aktuálním kmitočtu |
| `{LOG}` | po zprávě zapíše spojení, v CW, RTTY i fone. Při neúplném kódu nevysílá a upozorní; s prázdným polem značky jen pošle zprávu |
| `<` a `>` (jen CW) | rychlost +2 nebo −2 WPM od tohoto místa; na konci zprávy se vrátí ta, kterou jste zvolili klávesami PgUp / PgDn, i když jste ji mezitím změnili |
| `{CR}` (jen RTTY) | nový řádek v tomto místě |

V CW se 599 vždy změní na 5NN; v pořadovém čísle se nuly a devítky zkracují podle **Numeri tagliati in CW** (Zkrácená čísla v CW, kapitola 15). Zóny a ostatní pole zůstávají vždy v číslicích: v CQ WW se vysílá «5NN 15», i když je pořadové číslo spojení stejné číslo jako zóna. V ARRL DX mimo W/VE se výkon vysílá přesně tak, jak ho zapíšete do *Potenza (W)* (Výkon (W)) v údajích stanice («5NN 100», «5NN 1000»): žádné automatické 1K nebo KW a žádná zkrácená čísla; dáváte-li přednost «KW» nebo «1TT», napište je do maker.

Výchozí makra `{LOG}` neobsahují: chcete-li ho používat, napište ho na konec zprávy s pozdravem, například F3 = `TU * {LOG}`. Se zapnutým ESM se spojení i tak zapíše jen jednou.

### Automatický nový řádek v RTTY

V sekci RTTY okna maker je **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Automatický nový řádek — nový řádek před a po každém makru RTTY, doporučeno), ve výchozím stavu zapnuté. Každé makro začne na novém řádku a skončí novým řádkem, jako v MMTTY a v závodních programech: přijímající vidí každou relaci na samostatném řádku. Je-li vypnuté, vysílá se jen text následovaný mezerou.

### Import maker z N1MM

**File › Importa › Macro N1MM (.mc)…** (Soubor › Importovat › Makra N1MM (.mc)…) načte jeden nebo více souborů `.mc`. Použijí se klávesy F1–F12 obou sekcí, RUN a S&P; klávesy S&P shodné s klávesami RUN se nekopírují. Skupina se určí takto: soubor s WAV nebo se «SSB» v názvu → hlasové zprávy; «Digi» nebo «RTTY» v názvu, nebo `{TX}` v textu → RTTY; jinak CW. Proměnné N1MM se převedou (`{SENTRST}` → 599, `#` → `{NR}`); ty, které YA-CONTEST nezná, se odstraní.

## 7. CW

### Vysílání

Klíčovač se volí v **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Nastavení › Transceiver, klíčovač a zvuk › Klíčování CW):

| Volba | Jak vysílá |
|---|---|
| none | žádný klíčovač |
| winkeyer | WinKeyer na zvoleném portu; rychlost, váha a časy PTT (pro používané pásmo) přicházejí z YA-CONTEST |
| dtr / rts | linka DTR nebo RTS sériového portu (i téhož jako CAT, přes interní můstek) |
| audio | tón CW do zvukového vstupu transceiveru, který zůstává v USB/AM/FM; zprávy stisknuté jedna po druhé se řadí do fronty |
| cat | CW generuje transceiver přes CAT, pokud to Hamlib umožňuje |

U DTR/RTS, pokud PTT používá stejnou linku jako klíčovač, samostatné PTT se nepoužívá.

**Rychlost.** PgUp / PgDn: ±2 WPM, ihned i na klíčovači (od 10 do 60 WPM). Rychlost zůstane uložená. V makrech ji `<` a `>` mění pro úsek textu; stisknete-li během tohoto úseku PgUp nebo PgDn, rozdíl zůstane.

**CW přes CAT.** Rychlost z YA-CONTEST jde i do klíčovače transceiveru, pokud příkaz přijímá; jinak zůstane ta nastavená na transceiveru. Transceivery **Yaesu** (např. FTDX10, FT-891) vysílají jen celá slova: co napíšete na CW klávesnici, odejde po mezeře nebo po krátké pauze a každé slovo čeká na konec předchozího. Icom, Kenwood a Elecraft přijímají i jednotlivá písmena. **CW klávesnice přes CAT** (Nastavení › Transceiver, klíčovač a zvuk) nabízí volby: automaticky, písmeno po písmenu, po celých slovech. Pokud něco nefunguje, zapněte **Podrobný protokol**: soubor `dettaglio.log` ve složce diagnostiky říká, co odešlo, kdy a s jakou chybou.

**Váha.** **Peso del CW** (Váha CW): 50 = normální (čárka = 3 tečky), vyšší = těžší značky, od 25 do 75. Platí pro DTR/RTS, WinKeyer a audio.

**Esc** okamžitě zastaví vysílání, ať je fokus kdekoli.

Odvysílaný text se zobrazí červeně v panelu **Testo ricevuto** (Přijatý text), na novém řádku, **znak po znaku tak, jak odchází** (s WinKeyerem a s klíčovačem na DTR/RTS; u CW přes CAT celý hned při startu), pokud je panel viditelný (CW se zapnutým dekodérem). Pokud přerušíte klávesou **Esc**, vidíte, kam až vysílání došlo.

### CW klávesnice (Ctrl+K nebo Alt+K)

Jen v CW. **Ctrl+K** nebo **Alt+K** otevře okénko **Tastiera CW** (CW klávesnice):

- při otevření se zapne PTT (po kontrole provozu více operátorů a zesilovače);
- každý napsaný znak se ihned odvysílá (u CW přes CAT na Yaesu každé slovo); mazání nevrátí již odvysílané;
- **Enter**, nebo znovu **Ctrl+K** / **Alt+K**, zavře okénko po posledním znaku ve frontě a vypne PTT;
- **Esc** okamžitě zastaví vysílání a zavře okénko, i když se čeká na poslední slovo;
- odeslaný text se zobrazuje červeně v Testo ricevuto, tak jak odchází.

V RTTY naopak **Ctrl+K** / **Alt+K** přesune kurzor do pole volného textu (viz kapitola RTTY).

Je potřeba nakonfigurovaný CW klíčovač; v jiném druhu provozu program hlásí «Tastiera CW: passa prima in CW» (CW klávesnice: nejprve přepněte na CW).

### Příjem: dekodér a vodopád

Se zapnutým **Decodificatore CW** (Dekodér CW; výchozí zapnuto) v druhu provozu CW panel **Testo ricevuto** (Přijatý text) ukazuje text dekódovaný ze zvukového vstupu od transceiveru a nad ním **vodorovný vodopád**. Dekodér pochází z CWKey od IZ0JNY.

- Dekodér zachytí signál uvnitř CW filtru načteného z transceiveru (pokud ho transceiver nesděluje, platí šířka zapsaná v poli **Filtro CW della radio**, CW filtr transceiveru, výchozí 500 Hz) kolem **Pitch CW** (Výška tónu CW; výchozí 600 Hz) a sleduje ho.
- **DeepCW** (neuronová síť od e04, převod IZ0JNY) mnohem lépe zachytí slabé signály a signály s QSB, se zpožděním textu asi 2 sekundy; rychlost a zachycení zůstávají na klasickém dekodéru. V balíčku pro Windows 7 není.
- Stavový řádek panelu ukazuje rychlost (s «~», dokud není zachycen), dekódovaný kmitočet, výšku tónu, SNR a zda je DeepCW aktivní.

**Vodopád CW.** Čas plyne zleva doprava (přítomnost vpravo), kmitočet je svisle. Pás dekódovaného signálu je zvýrazněný a pod ním se objevují dekódovaná písmena, zarovnaná se značkami.

| Myš | Účinek |
|---|---|
| klepnutí na stopu | s připojeným transceiverem se transceiver přeladí na signál, který padne na pitch (zero beat); bez transceiveru se dekodér přeladí na tento kmitočet |
| klepnutí pravým tlačítkem na stopu | split: vysílací kmitočet jde na klepnutý signál, příjem zůstává, kde je; pravé tlačítko na čáře pitch = split vypnut |
| kolečko | viditelné sekundy (od 3 do 20): méně sekund = rychlejší posun a širší značky |
| Ctrl + kolečko | intenzita |
| Shift + kolečko | bílá u silných signálů: při 0 končí stupnice na zelené |

Rozbalovací nabídka v záhlaví panelu volí viditelné sekundy: 3, 5, 8, 10, 15, 20 s (výchozí 10); volba zůstane uložená.

Dekódovaný text nezobrazuje časy; s časy UTC se zapisuje do souboru `log/decodifica_AAAAMMGG.txt`.

**Značky z dekodéru.** Program čte dekódovaný text a vyčte z něj značku, i když přijde «slepená», jak se u skutečných signálů stává: v «CQCQW3RJ W3R J W3RJ» oddělí CQ přilepené na začátku, spojí rozdělené kousky («W3R J» → W3RJ) a ponechá tvar opakovaný nejčastěji. Značka platí, pokud přišla dvakrát nebo po CQ, TEST, DE či QRZ; MASTER.SCP, call history a deník ji potvrzují (značka, kterou databáze neznají, musí být opakovaná i po CQ). Když ji program rozpozná, značka v přijatém textu **zezelená** (klepnutí na «CQCQW3RJ» vloží W3RJ do pole), pod polem a nahoře v check partial se zobrazí **«Dal decodificatore: W3RJ (CQ)»** (Z dekodéru) (klepnutí = do pole) a v band map vznikne spot **SKM** na jejím kmitočtu. V **S&P**, je-li pole značky prázdné, značka se tam vloží sama (zaškrtávací pole **Nominativo dal decodificatore** (Značka z dekodéru), ve výchozím stavu zapnuté; nikdy pro duplicitní); v **RUN** se pole nemění: stačí klepnutí. Po QSY o více než 150 Hz se začíná znovu.

**Zvukový skimmer (propustné pásmo přijímače).** Při zapnutém zaškrtávacím poli (výchozí) jde stejný zvuk z transceiveru také do skimmeru, který dekóduje **současně všechna CW uvnitř filtru** (tón od 200 do 3200 Hz, až 8 signálů, nejsilnější první, vzdálené i jen 70 Hz), nejen to na pitchi. Značky, které volají **CQ nebo TEST** (např. «CQ IZ0JNY», «TEST IZ0JNY») nebo se opakují, jdou do band map jako spoty **SKM** (světle modrý kosočtverec, «SKM nn wpm») na skutečném kmitočtu: dial + (tón − pitch), obráceně v CW-R. Na KV se tam nedostane ten, kdo odpovídá jiné stanici; mění se to ve **Filtri › Skimmer: anche chi è in QSO** (Filtry › Skimmer: i stanice ve spojení) (kapitola 11). Abyste jich viděli víc, pomůže široký filtr (2,4–3 kHz): výchozí samostatný filtr pro CW má 600 Hz, rozšíří se pomocí Ctrl+Shift+F nebo v nastavení (kapitola 10); během vysílání skimmer neposlouchá a po každém QSY začíná znovu. Stavový řádek panelu ukazuje, kolik kanálů je otevřeno a kolik spotů dal. Čisté signály zvládá dobře zhruba od 5 dB nad šumem v 500 Hz (asi 10 dB v jeho kanálu 31 Hz), i při 38 WPM; při QRM, silném QSB nebo nepravidelném ručním klíčování může znaky ztratit nebo splést, proto platí jen to, co se opakuje nebo následuje po CQ/TEST.

**Dekódování vedené MASTER.SCP a call history.** Se zaškrtávacím políčkem, které je ve výchozím stavu zapnuté (Impostazioni › Radio, keyer e audio (Nastavení › Transceiver, klíčovač a zvuk), platí pro CW i RTTY), se značky z dekodéru a skimmerů porovnávají s těmi, které očekáváte, že uslyšíte: MASTER.SCP/Master.dta, call history, značky již v deníku a ty v band map (poslední dvě mají větší váhu). Porovnání zohledňuje typické chyby druhu provozu: v CW zaměněné, ztracené nebo přebývající tečky a čárky (E↔T, S↔H, H↔5), falešné E nebo T na začátku či na konci, rozdělený znak nebo dva sloučené (W → AT), nerozpoznaný znak «*»; v RTTY ztracené přepnutí písmena/číslice (DLQABC → DL1ABC) a chybné bity kódu; v obou slova slepená ztracenou mezerou («DL1ABCTEST»). Více kopií stejné značky s různými chybami se sčítá. Pravidla: přečtená značka, která už v některém seznamu je, **se nemění**, ledaže jsou důkazy mnohem silnější; značka správného tvaru, která v žádném seznamu není (**nová stanice**), zůstane, jak je, s **«?»**, a opraví se, jen když kandidát už je v deníku nebo v band map; text, který není značkou («TDL1ABC», «W*WP»), se opraví, jen když je kandidát zjevně nejpravděpodobnější. **Přijatý text se nikdy nepřepisuje**: v okně zůstává dekódovaný; návrh «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» (Z dekodéru: DL1ABC (CQ · přečteno TDL1ABC)) ukazuje vedle přečtený text; **nejistá** značka se zobrazí s **«?»** a slaběji a v S&P jde sama do pole jen tehdy, přišla-li vícekrát stejná bez oprav (nová stanice), nikdy jde-li o nejistou opravu; v band map je nejistý SKM spot kurzívou s «?» a «forse …» (možná …, nejpravděpodobnější alternativa), opravený nese v komentáři «letto …» (přečteno …). V RTTY se značky volané po CQ/TEST/DE/QRZ nebo opakované (i uvnitř slov { } funkce Repeat Match) zvýrazní a navrhnou jako v CW, ale pole se samo nevyplní. V závodech, které zakazují databáze (např. WRTC), se používají jen značky z deníku. Měření na zkušebním stavu (`YaBench calls`, syntetický zvuk se skutečnými značkami z MASTER.SCP, každá pátá odebrána ze seznamu jako nová stanice): správné značky v CW z 52 na 55 % (58 % s band map), v RTTY s DeepRTTY z 66 na 68 % (73 % s band map; při −12 dB z 24 na 34 %, 48 % s band map), žádná správná značka nezměněná na špatnou a žádná nová stanice nepokažená; podrobnosti v tools/bench/README.md.

## 8. RTTY

### Vysílání

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Nastavení › Transceiver, klíčovač a zvuk › Vysílání RTTY):

| Volba | Jak vysílá |
|---|---|
| afsk | zvukové tóny (mark a space) do transceiveru, ze zvukové karty, ze zvuku po LAN nebo přes TCI |
| fsk-dtr | FSK na lince DTR sériového portu |
| fsk-rts | FSK na lince RTS |
| fsk-uart | FSK ze sériového portu rychlostí 45,45 Bd |

**Tono mark** (Tón mark; výchozí 2125 Hz; u starších transceiverů lze použít 1275) a **Shift** (výchozí 170 Hz) platí pro vysílání AFSK i pro příjem. Mění se také ve sloupci RTTY (níže, «Příjem»). Hamlib tón mark transceiveru neposkytuje: při FSK sem zapište stejnou hodnotu, jaká je v menu transceiveru.

**FSK na DTR/RTS a sdílený port.** Port FSK je ten zvolený v **Porta FSK** (Port FSK); je-li prázdný, port PTT na lince, jinak port CW na DTR/RTS (např. rozhraní na COM2), jinak port CAT. FSK, CW a PTT tak mohou být na stejném portu. Pokud je zvoleno FSK, ale linka nebo port nejsou k dispozici, program **nevysílá** a oznámí to: s transceiverem v RTTY by zvuk AFSK dal jen mark.

**Ritardo PTT → RTTY** (Zpoždění PTT → RTTY; výchozí 150 ms): před prvním znakem. V AFSK se vysílá tón mark, v FSK zůstává PTT zapnuté na mark; přijímající se zachytí a neztratí první písmena. Na pásmu s předzesilovačem na stožáru zpoždění neklesne pod zvolené minimum (kapitola 10). V FSK transceiver vysílá, jakmile se PTT sepne: tam je potřeba sekvencer.

Odvysílaný text se zobrazí červeně v panelu **Testo ricevuto** (Přijatý text), na novém řádku, **tak, jak odchází**: v FSK znak po znaku tak, jak ho posílá klíčovač, v AFSK podle časování vysílání (zpoždění PTT, tón mark, asi 165 ms na znak při 45,45 Bd). Zpráva AFSK spuštěná, když je na pásmu jiná, počká, až na ni přijde řada. Po **Esc** se zastaví vše, včetně čekajících zpráv, a ozvěna se zastaví tam, kde se zastavilo vysílání. V souboru `decodifica_AAAAMMGG.txt` je označena `[TX]`.

### Volný text RTTY

Pod přijatým textem, jen v RTTY, je pole o 2–3 řádcích pro psaní volného textu, jako vysílací okno MMTTY (na malých obrazovkách jen jeden):

| Klávesa | Co dělá |
|---|---|
| Enter nebo červené tlačítko **TX** v poli | odvysílá napsaný text (s novým řádkem před a po, je-li zapnuté příslušné políčko maker RTTY) a vyprázdní pole |
| Shift+Enter | nový řádek uvnitř pole, bez vysílání |
| Esc | vyprázdní pole |
| Ctrl+K, Alt+K | v RTTY přesunou kurzor do pole |

**Vysílat při psaní** (volitelné, okno maker, část RTTY): PTT se zapne s prvním znakem a písmena odcházejí hned, bez čekání na Enter. **Enter** (nebo **TX**) ukončí po posledním, **Esc** zastaví vše; po 20 sekundách bez psaní se vysílání ukončí samo. Mazání nevrátí již odvysílané. V FSK, když nepíšete, odcházejí klidové znaky, které udržují protistanici zachycenou; v AFSK odchází text po skupinách a v pauzách není žádný tón.

### Příjem

V RTTY panel **Testo ricevuto** (Přijatý text) ukazuje vlevo text jádra IonoTTY od OK2ZAW a vpravo **sloupec** se spektrem a **svislým vodopádem**, **ladicím křížem**, nastavením RTTY a ovládáním **ladění transceiveru** (pod křížem, nebo vedle něj, když je panel nízký). Stavový řádek je v záhlaví.

| Prvek | Co dělá |
|---|---|
| stavový řádek | shift, střed dvojice (s odchylkou AFC), SNR, zachyceno / hledání, invertováno, potlačený tón |
| decoder: C (DeepRTTY) / A / B | který dekodér se zobrazuje; volba zůstává mezi spuštěními (výchozí C) |
| AFC | dekodér sleduje střed dvojice v rozsahu ±60 Hz (vypnuto: ±20 Hz). Výchozí zapnuto |
| ATC | vyrovnává oba tóny: selektivní únik (mizení jednoho tónu) nezpůsobí ztrátu znaků. Výchozí zapnuto |
| { } | Repeat Match zapnut nebo vypnut. Výchozí zapnuto |
| mark / shift | tóny v Hz: zapíší se a potvrdí klávesou Enter, nebo se mění šipkami nahoru/dolů a kolečkem (±5 Hz). Dekodér, vodopád, kříž i filtr transceiveru se jim přizpůsobí |
| filtr (např. 250 Hz) | šířka načtená z transceiveru; klepnutí = úzký / široký |
| Altre… (Další…) | otevře Impostazioni › Radio, keyer e audio (Nastavení › Transceiver, klíčovač a zvuk) |

AFC, ATC, { }, mark a shift platí ihned a zůstávají uložené.

**Ladicí kříž.** Jako XY scope v MMTTY: mark kreslí vodorovnou elipsu (M), space svislou (S). Při správném naladění jsou obě elipsy rovné a tvoří kříž; když se naklánějí a zkracují, je signál rozladěný; když jedna zmizí, je shift jiný nebo daný tón chybí. Kříž používá nastavené tóny, ne ty, které sleduje AFC, takže je vidět, kolik ještě chybí do správného naladění.

**Ladění transceiveru.** Pro toho, kdo používá transceiver na dálku a nemá ladicí knoflík před sebou: **−** a **+** přeladí transceiver o 1 kHz, 100 Hz nebo 10 Hz (při podržení ladí dál), kolečko myši nad panelem o 10 Hz (se Shiftem o 100 Hz); řádek RIT posouvá jen příjem po 10 Hz a klepnutí na «RIT» ho vynuluje. **Centra** (vystředit) přelaďuje transceiver, dokud zachycený signál RTTY nepadne na nastavené tóny. Ve všech druzích provozu funguje kolečko i na kmitočtu nahoře: mění se číslice pod myší. Během vysílání se transceiver nepřelaďuje. Je-li panel příliš malý, tlačítka se nezobrazí a zůstává kolečko na kmitočtu.

### Tři dekodéry

| Dekodér | Co to je |
|---|---|
| A | dekodér IonoTTY s filtrem tónů **raised cosine** (−6 dB = modulační rychlost), jako 2Tone |
| B | dekodér IonoTTY s klouzavým součtem, ATC a bayesovským časováním; lépe snáší flutter a úniky |
| C | **DeepRTTY**, neuronová síť od e04: zdaleka nejlepší při 45,45 Bd a 170 Hz |

Dekodér C pracuje jen při 45,45 Bd se shiftem 170 Hz. Pokud neběží (jiný shift) nebo je jeden tón potlačen, při zvoleném C se zobrazí A. Je-li k dispozici MASTER.SCP, dekodér C ho používá k opravě značek. Na počítačích bez AVX2 a s 1–2 procesory pracuje dekodér C v odlehčeném režimu (text se zpožděním asi 4 s).

Měření na zkušebním stendu (prosinec 2026, chyby ve znacích): v bílém šumu C nechybuje až do −6 dB a při −9 dB chybuje ve 2 %, zatímco A a B ztrácejí 4–14 % i při silném signálu. Jediný případ, kdy A porazí C, je CW 60 Hz vedle signálu. Raised cosine snižuje průměrnou chybu A z 16,1 na 15,4 %; u B ji zhoršuje, proto je jen u A.

### Vodopád RTTY

Kmitočet vodorovně. Nahoře spektrum (10 dB na dílek), pod ním vodopád s nejnovějším řádkem nahoře. Oranžové čáry jsou mark (plná) a space (čárkovaná), s pásem ±0,8 Bd; zelené trojúhelníky ukazují, kde AFC skutečně sleduje signál (když je zachycen a SNR je alespoň 6 dB). Pod myší ukazují dvě čárkované čáry, kam se po klepnutí přesunou mark a space, a kmitočet v Hz. Vpravo dole: AFC, SNR, REV při invertovaném signálu, šířka.

**Šířka.** Se zvukovou kartou nebo zvukem po LAN je okno **600 Hz kolem dvojice** (kolečko: 600, 500, 350 Hz): transceiver už signál odfiltroval, filtry RTTY jsou úzké. SDR dnes v RTTY slouží jen skimmeru (kapitola 10), ne tomuto vodopádu.

| Myš | Účinek |
|---|---|
| klepnutí doprostřed mezi dvě stopy | ladění: mark a space se posunou kolem bodu klepnutí |
| klepnutí na tón (mark nebo space) | **potlačí** ho (mute ve stylu 2Tone), užitečné při QRM na jednom tónu: dekóduje se z druhého |
| nové klepnutí na potlačený tón nebo do středu dvojice | tón se obnoví: opět z obou |
| klepnutí pravým tlačítkem | tóny HAM: návrat k mark a shiftu z nastavení |
| kolečko | šířka (nahoru = užší) |
| Ctrl + kolečko | jas |
| Shift + kolečko | kontrast |

Šířka, jas a kontrast zůstávají uložené. Potlačený tón je zašedlý s «✕» na popisku; potlačení platí pro dekodéry A a B.

### Repeat Match

Nápad z 2Tone (G3YYD). V závodě se značky a soutěžní kódy opakují («IC8TEM IC8TEM», «599 123 123»). Když se slovo vrátí, kopie se zkombinují: u A a B **bit po bitu** (LLR bitů), u C **znak po znaku** (jistota sítě). Zkombinované slovo se objeví **v { }**, světle modře, na konci zobrazeného slova, pokud se liší od slov přijatých těsně předtím. Platí slova s alespoň 3 znaky, hledaná mezi posledními 12.

### Klikatelný text, číslice a písmena

| Myš na textu | Účinek |
|---|---|
| klepnutí na slovo | do pole značky |
| Ctrl + klik na značku | čeká: udělá se po probíhajícím QSO (viz níže) |
| Shift + klepnutí | celý soutěžní kód řádku (viz níže); není-li v řádku kód, slovo do pole soutěžního kódu |
| klepnutí na číslo, na 6znakový lokátor nebo na slovo složené jen z písmen Q…P; s už zapsanou značkou i na zkratku bez číslic (KR, MA) | celý soutěžní kód řádku, jako Shift + klepnutí |
| tažení | vybírá; klepnutí použije výběr |
| pravé tlačítko na slově | písmena ↔ číslice (např. «TOO» → «599», «QPQ» → «101»); znovu — návrat k přijaté podobě |

Slova převedená pravým tlačítkem se zobrazují oranžově.

**Vymazání textu.** V CW **pravé tlačítko** na Přijatém textu a v RTTY pravé tlačítko mimo slova otevře nabídku **Vymazat text**.

**Čekající značky.** Když děláte jednu stanici, **Ctrl + klik** na jinou značku ji zařadí mezi čekající; v RTTY je řádek nad volným textem. Jak to funguje, je popsáno v kapitole 5, «Čekající značky (Alt+A)».

**Kód z celého řádku.** Klepnutí na kód vyplní všechna pole najednou a opakované hodnoty vezme jen jednou: «599 123 123» → 599 a 123; «599 KR KR» → 599 a KR; «599 05 MA 05 MA» → 599, 05 a MA. Značky, TU, DE, BK a ostatní provozní slova se přeskočí. Pokud se opakování neshodují («599 123 128»), do pole jde nejpravděpodobnější hodnota (ta ze seznamu, pak nejčastěji opakovaná, pak nejbližší k číslu už přijatému od stejné stanice) a pod poli se objeví **«scambio incerto: Nr 123/128 — controlla»** (nejistý kód: Nr 123/128 — zkontrolujte), dokud pole nezměníte. Platí ve všech RTTY závodech a v ostatních digitálních druzích provozu.

**Ztracené číslice (ztracený FIGS).** V RTTY může číslo dorazit jako písmena: deset písmen horní řady (Q W E R T Y U I O P) jsou číslice 1…0. Hodnota poslaná do číselného pole (RST, pořadové číslo, zóna…) se převede sama, ale jen pokud je výsledek pro dané pole věrohodný (RST 5x9, zóna CQ 1–40…). V písmenných polích a ve značce se nic nemění. Hodnota jde do prvního prázdného pole soutěžního kódu (nebo s 599/59), RST se přeskočí.

### QTC ve WAE v RTTY

Při otevřené relaci QTC (Ctrl+Z) v příjmu řádky přijatého textu samy vyplňují tabulku, ať s mezerami (`0000 IC8TEM 999`), s pomlčkami (`0000-IC8TEM-999`) nebo s lomítky; hlavička `QTC 43/8` vyplní sérii.

Řádky vyhledává malá **neuronová síť**, která běží v PC bez internetu: rozpozná čas, značku a číslo, i když je některý znak poškozený nebo je kolem jiný text. Řádky, kterými si je jistá, zezelenají, ostatní **zežloutnou**: podívejte se na text a pak potvrďte tlačítkem **OK**, nebo požádejte o **AGN**. Přijde-li tentýž řádek dvakrát různě, zůstane žlutý, dokud se dvě kopie neshodnou.

> ⚠ Upozornění: Při mnoha chybách příjmu může být chybný i zelený řádek: znak zaměněný za jiný možný (DL5JS → DL6JS) se z textu nepozná. V případě pochybností požádejte o AGN. Síť je natrénovaná na textu RTTY vytvořeném počítačem, ne na nahrávkách z éteru.

## 9. SSB, hlasové zprávy a QTC

### Hlasové zprávy jako ve WavPTT

V SSB, FM a AM přehrávají klávesy F1–F12 každá jeden soubor WAV, se zapnutým PTT. Klávesa stisknutá během vysílání jde **do fronty**: 50 ms pauza a PTT zůstává zapnuté. **Esc** přeruší a vyprázdní frontu.

V **Impostazioni › Macro e messaggi vocali…** (Nastavení › Makra a hlasové zprávy…), sekce Fonia (Fone):

| Pole | Co dělá |
|---|---|
| Volume (hlasitost) | logaritmická: 0 = ticho, 1 ≈ soubor beze změny (výchozí), 50 ≈ ×32, 100 = ×1000; špičky nad maximum se omezí |
| Filtro (filtr) | žádný, 300–2700 Hz (výchozí), 500–2400 Hz, 500–2100 Hz: pásmová propust Butterworth 4. řádu, za kompresorem |
| Compressore (kompresor) | Spento (vypnuto), 3 (výchozí) … 13 dB: 2:1, nejsilnější špičky klesnou o tolik dB, pak stejný počet dB zesílení |
| Ritardo PTT → voce (ms) (zpoždění PTT → hlas, ms) | prodleva mezi zapnutím PTT a začátkem zprávy, 0–300 (výchozí 100) |

Pro každou klávesu řádek **SSB F1…F12**:

| Prvek | Co dělá |
|---|---|
| Etichetta (popisek) | text na tlačítku |
| Testo (text) | připomínka, co zpráva říká |
| File WAV (soubor WAV) | soubor; tlačítkem **…** ho vyberete a zkopíruje se do složky `WAV` profilu |
| ▶ | zkušební poslech na výchozí zvukové kartě, bez PTT, se zvolenou hlasitostí, filtrem a kompresorem |
| ■ | zastaví poslech |
| composta (skládaný) | po souboru značka vyslovená písmeno po písmenu |
| zapíše | tlačítko také zapíše spojení, jako `{LOG}`; platí i bez souboru WAV, pokud pozdrav říkáte hlasem |

**Skládaný hlas.** Do složky `voce` profilu (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**, Nastavení › Makra a hlasové zprávy… › Skládaný hlas › Otevřít složku) vložte jednu nahrávku pro každé písmeno a číslici: `a.wav` … `z.wav`, `0.wav` … `9.wav` a `stroke.wav` pro lomítko «/». Zpráva označená «composta» vysloví značku z pole pomocí těchto nahrávek.

> ℹ Poznámka: V Linuxu a macOS rozlišují názvy souborů velká a malá písmena: používejte malá (`a.wav`).

**TCI.** S **Audio e PTT via TCI** (Zvuk a PTT přes TCI, kapitola 10) jdou zprávy do transceiveru SunSDR/ExpertSDR přes TCI, včetně PTT, místo ze zvukové karty.

Tlačítko F během vysílání zobrazuje vpravo dole `▶ Fn etichetta`. Pokud soubor chybí, program to oznámí.

### Záznamník spojení

V **Nastavení › Transceiver, klíčovač a zvuk… › Zvuk** ukládá **Záznamník spojení** kousek zvuku pro každé spojení: výchozí je od 10 sekund před do 15 sekund po zápisu do deníku. Dokud ho nezapnete, je vypnutý. Zvuk bere ze vstupu zvoleného ve stejné části, u síťových transceiverů ze sítě.

Soubory WAV jsou ve složce vedle deníku, asi 0,4 MB na spojení. Nad největší prostor (výchozí 2 GB na deník) se mažou nejstarší. Přehrání: Ctrl+pravé tlačítko na spojení v deníku, **▶ Přehrát toto spojení**. Přehrává se do sluchátek PC, nikdy do transceiveru, a zastaví se, když vysíláte; pokud se nespustí, zvolte **Uscita per l'ascolto** (Výstup pro poslech) (viz níže).

### Přehrání posledních 30 sekund

Nerozuměli jste značce nebo číslu? Se zapnutým **Riascolto degli ultimi 30 secondi** (Přehrání posledních 30 sekund) v **Impostazioni › Radio, keyer e audio… › Audio** (Nastavení › Transceiver, klíčovač a zvuk… › Zvuk) (ve výchozím stavu je vypnuté) vám **Alt+Y** znovu přehraje, co jste právě přijali; dalším stiskem přestane. **Alt+Shift+Y** to uloží do souboru. Totéž umí značka **↺ 30 s** ve spodní liště: klepnutí přehraje, pravé tlačítko uloží.

- Zvuk zůstává jen v paměti, dokud ho neuložíte. Soubory `ascolto_…wav` s datem, časem, značkou, pásmem a druhem provozu jdou do složky zvuku vedle deníku a samy se nemažou.
- Vaše vysílání v něm není. Když vysíláte, přehrávání se zastaví.
- Slyšet je z **Uscita per l'ascolto** (Výstup pro poslech), tedy ze sluchátek PC: zvolte ho v téže části **Audio** (Zvuk). Přehrávání se nespustí, pokud jsou tento výstup i **Uscita (verso la radio)** (Výstup (do transceiveru)) oba nastavené na «výchozí», pokud jde o tutéž kartu nebo mají stejný název, nebo pokud zvolená karta už neexistuje. Zpráva «Přehrávání zastaveno: …» řekne důvod. Platí to i pro nahraná spojení.
- S IF 12 kHz nepřichází ze zvukové karty žádný zvuk k přehrání.

### Potlačení šumu při příjmu (RNNoise)

> **DŮLEŽITÉ — posloucháte z PC, ne z transceiveru.** Vyčištěný zvuk jde **jen do sluchátek nebo reproduktorů připojených k PC** (výstup zvolený v **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Nastavení › Transceiver, klíčovač a zvuk › Zvuk › Výstup pro poslech)). Reproduktor a konektor sluchátek **transceiveru** dál dávají původní zvuk s veškerým šumem: program to změnit nemůže. Ztlumte hlasitost transceiveru (nebo přepojte sluchátka do PC), jinak uslyšíte oba zvuky současně, posunuté o několik desítek milisekund. Při prvním zapnutí to program připomene upozorněním.

V SSB, AM a FM může program vyčistit přijímaný zvuk pomocí **RNNoise**, malé neuronové sítě pro odstranění šumu z řeči (Xiph.Org, licence BSD). Je to testovací funkce, **ve výchozím stavu vypnutá**.

Cesta je: zvuk z transceiveru (stejný **Ingresso (dalla radio)** (Vstup (z transceiveru)) jako u dekodérů, nebo síťový zvuk transceiveru přes **Audio dalla rete** (Zvuk ze sítě)) → 48 kHz → RNNoise po úsecích 10 ms → smíchání s originálem → **Uscita per l'ascolto** (Výstup pro poslech) PC.

| Políčko (Impostazioni › Radio, keyer e audio › Audio) | Výchozí | Co dělá |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Potlačení šumu v SSB (neuronová síť RNNoise)) | vypnuto | zapne vyčištěný poslech ve sluchátkách PC |
| Uscita per l'ascolto (cuffie del PC) (Výstup pro poslech (sluchátka PC)) | výchozí | zvuková karta nebo sluchátka PC; **ne** zvuková karta připojená k transceiveru (ta slouží k vysílání). Pro přehrávání ho je třeba zvolit, ne nechat výchozí |
| Miscela (% di audio ripulito) (Směs (% vyčištěného zvuku)) | 70 | 100 = jen vyčištěný zvuk; 70 = 70 % vyčištěného a 30 % původního; 0 = jen původní |
| Riserva audio (ms) (Zvuková rezerva (ms)) | 30 | rezerva mezi vstupem a výstupem: vyšší = méně výpadků, ale větší zpoždění (se síťovým zvukem transceiveru aspoň 60) |

**Ctrl+Shift+N** (nebo klepnutí na `NR` v dolní liště, nebo **Visualizza › Riduzione del rumore in SSB** (Zobrazit › Potlačení šumu v SSB)) ho zapne a vypne.

**Jen ve fone.** V CW, RTTY a digitálních druzích provozu prochází zvuk **beze změny**: síť považuje stálé tóny za šum a odstraní je (ve zkouškách od 0 do −50 dB podle úrovně, tedy nepředvídatelně). Sluchátka PC přesto hrají dál.

> ℹ Poznámka: Vstupní zvuková karta zůstává otevřená i pro dekodéry CW a RTTY: Windows a macOS to vždy dovolí; v Linuxu je potřeba PulseAudio nebo PipeWire (nebo zařízení ALSA «default» s dsnoop), jinak ji jeden z nich nedokáže otevřít a program to ohlásí.

**Co čekat** (měření se syntetickou řečí filtrovanou na 300–2700 Hz a šumem ve stejném pásmu):

| Signál/šum | Směs 70 % | Směs 100 % |
|---|---|---|
| 20 dB | šum mezi slovy −9 dB, řeč beze změny | šum −16 dB, řeč beze změny, některé artefakty |
| 10 dB | šum −10 dB, řeč −2 dB, srozumitelnost beze změny | šum −26 dB, řeč −2 dB, srozumitelnost o něco nižší |
| 5 dB | šum −10 dB, řeč −4 dB | řeč −6 dB: ztrácejí se části slov |
| 0 dB | žádná výhoda | odstraní i řeč (−14 dB) |

V praxi: se **silnými a středními** signály je poslech mnohem méně únavný (šum mezi slovy zmizí); se signály **na hranici** snižte směs nebo funkci vypněte, protože síť může odstranit i slabou řeč. Proto je výchozí směs 70 %.

**Zpoždění a CPU.** Asi 60–70 ms od vstupu do sluchátek (10 ms zvukové karty, 20 ms sítě, rezerva, 10 ms výstupu). RNNoise využije asi 1–2 % jednoho jádra (0,12 ms na každých 10 ms zvuku na Xeonu 2,3 GHz) a méně než 1 MB paměti. V dolní liště `NR 1,2 %` ukazuje využití CPU; po najetí myší se zobrazí zpoždění, špička, pravděpodobnost řeči a výpadky zvuku (při chybě i v diagnostickém souboru).

**Proč model z roku 2018.** Nejnovější model RNNoise (2025) odstraňuje řeč SSB, když jsou basy pod 250–300 Hz oříznuté, jak to dělá každý SSB filtr (−20 dB i u čisté řeči); model z roku 2018 (RNNoise 0.1.1) ji nechá nedotčenou. Podrobnosti v `native/rnnoise/README.md`.

### QTC (WAE)

V závodech WAE se **relace QTC** otevírá klávesami **Ctrl+Z**; dokud je zavřená, její panel není vidět. Každé Ctrl+Z přejde do dalšího stavu: **příjem**, **vysílání**, zavřeno. Směry, které propozice nedovolují, se přeskočí: v CW a SSB má Evropan jen příjem, stanice mimo Evropu jen vysílání. Pro myš jsou vedle polí dvě tlačítka **Ricevi QTC** (Přijímat QTC) a **Trasmetti QTC** (Vysílat QTC), jen v závodech WAE; zapnuté je zelené, další klik relaci zavře.

Stanice, od které přijímáte nebo které posíláte, je ta v poli **Nominativo** (Značka) vlevo dole.

**Série.** `QTC 43/8` znamená: série číslo 43 s 8 QTC. První číslo počítá série od 1 nahoru a určuje ho ten, kdo vysílá; s pořadovými čísly spojení nemá nic společného. Při vysílání ho doplní program, při příjmu ho zapíšete vy (nebo se přečte z textu RTTY).

**Barvy.** Každé políčko je červené, když údaj chybí, žluté, když nesedí nebo je třeba ho zkontrolovat, a **zelené, když je údaj věrohodný**: čas mezi 0000 a 2359, pravděpodobná značka, číslo s 1 až 4 číslicemi. Zelená znamená «zapsáno možným způsobem», ne «přijato správně»: 5 přijatá jako 6 zůstane zelená. Při příjmu zůstane značka, která není v MASTER.SCP ani v deníku, žlutá; je-li správná, řádek se stejně uloží.

**Příjem**

| Tlačítko | Co dělá |
|---|---|
| Pronto (Připraven) | oznámí, že můžete přijímat (`QRV`) |
| Intest. AGN (Hlavička AGN) | znovu si vyžádá hlavičku, tedy sérii a počet QTC |
| AGN 1 … AGN 10 | znovu si vyžádá daný řádek; když přijde, nahradí ten předchozí |
| AGN mancanti (AGN chybějících) | vyžádá si najednou všechny chybějící nebo žluté řádky; čísly vlevo zvolíte, které |
| Tutto AGN (Vše AGN) | znovu si vyžádá celou sérii |
| Roger | potvrdí řádek; v CW a SSB se odešle samo po stisku Enter na čísle |
| OK | v RTTY: žlutý řádek je v pořádku |
| Salva (Uložit) | zapíše QTC do deníku a zavře |

V **CW** a **SSB** napište diktovaný řádek a na čísle stiskněte **Enter**: odešle se roger (v CW jen `R`) a kurzor přejde na další řádek. V SSB se roger říká hlasem, nebo ho řekne soubor WAV zvolený pravým tlačítkem myši na tlačítku. V **RTTY** se řádky vyplňují samy z přijatého textu (viz kapitolu RTTY).

**Vysílání.** Po otevření jsou řádky už připravené, s nejstaršími dosud nepředanými spojeními: nejvýše 10 na stanici, nikdy spojení se stanicí samotnou. Spojení už odeslané jako QTC se znovu neposílá, ani když později opravíte jeho značku, čas nebo číslo; v denících ze starších verzí a v importovaných ho oprava může vrátit mezi ta k odeslání: tam to zkontrolujte.

| Tlačítko | Co dělá |
|---|---|
| Pronto? (Připraven?) | zeptá se, zda je protistanice připravena (`QRV QTC?`, v RTTY `R U QRV BK`) |
| Manda intest. (Poslat hlavičku) | pošle nebo zopakuje hlavičku |
| Manda 1 … Manda 10 (Poslat 1 … 10) | pošle nebo zopakuje daný řádek; ✓ = už odesláno |
| Manda tutto (Poslat vše) | jen RTTY: hlavička, všechny řádky a žádost o potvrzení |
| Manda scelte (Poslat vybrané) | zopakuje řádky vybrané čísly vlevo |
| Prepara dal log (Připravit z deníku) | sestaví sérii znovu |
| Salva (Uložit) | zapíše QTC do deníku |

V CW a SSB se postupuje po jednom řádku: Enter pošle řádek a přejde na další, vy čekáte na roger. V SSB čtete hlasem; máte-li soubory WAV s písmeny a číslicemi, udělá to program.

V RTTY se každé QTC vysílá **na vlastním řádku**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Uložení přijatých QTC.** Když stisknete «Salva» (Uložit), zavřete panel nebo přejdete na jinou stanici, program se podívá na sérii:

- je-li **úplná a čitelná** (tolik řádků, kolik uvádí záhlaví, nic žlutě), zapíše se sama;
- když **něco chybí**, zeptá se, například «Přijato 5 řádků z 10 od W1AW: uložit je, nebo smazat?», i s důvody: **Salva** (Uložit) ponechá úplné řádky, **Cancella** (Smazat) je zahodí, **Continua a copiare** (Pokračovat v příjmu) (také Enter a Esc) se vrátí k sérii.

Řádky patří vždy stanici, která je posílá: když opravíte její značku, jdou s ní, když napíšete jinou stanici, nejdřív se vyřeší ony. Zavře-li se program s otevřenou sérií, řádky se neztratí: po novém otevření čtete «… řádků QTC od … ještě neuloženo: Ctrl+Z je vrátí».

QTC se do deníku dostanou a skóre vzroste, až když jsou uložená: 1 bod za QTC pro obě stanice. Při vysílání «Salva» (Uložit) zkontroluje značku, sérii, časy, čísla a limit 10 na stanici. Směr, který propozice nedovolují, se ohlásí, ale nezakáže. V Cabrillo jsou jako řádky `QTC:`.

Texty pro roger, AGN, připravenost a ukončení se mění pravým tlačítkem myši na příslušném tlačítku.

**QTC v deníku.** Každé QTC má v deníku vlastní řádek, seřazený podle času a v jiné barvě: ve sloupci Modo je «RQTC» (přijaté) nebo «SQTC» (odeslané) jako v N1MM, v Nominativo stanice, se kterou jste si ho vyměnili, ve sloupcích výměny série, čas, značka a číslo, na konci «QTC ricevuto» (přijaté QTC) nebo «QTC mandato» (odeslané QTC). Dvojklikem nebo pravým tlačítkem ho opravíte, klávesou Delete smažete (žádá potvrzení); Ctrl+Shift+Z vrátí změnu zpět a sérii uloženou najednou odebere jedním krokem.

**Okno QTC (Alt+Q).** Otevře samostatné okno pro značku v poli, nebo, je-li prázdné, pro poslední spojení. Pro Evropana se otevře v režimu **Ricezione** (Příjem): série už má počet možných řádků (např. «/10», nebo «/3», pokud jste už 7 přijali) a kurzor na čísle série, které udává odesílatel; řádky nad limit 10 QTC na stanici jsou vypnuté. V CW a SSB napište diktované řádky (Enter na čísle = další řádek); v RTTY klepněte na řádky přijatého textu nebo je vložte do pole «Riga» (Řádek). **Ctrl+Enter** uloží sérii; při zavření okna platí stejná pravidla jako u panelu. Mimo Evropu (nebo když zvolíte «Invio» (Odeslání)) okno připraví další sérii z **fronty** dosud nepředaných spojení: nejvýše 10, nikdy spojení samotné stanice, v rámci QTC, která s ní zbývají, s číslem série následujícím po posledním odeslaném; **Trasmetti serie** (Vyslat sérii) ji vyšle (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Označit jako předané) ji uloží a připraví další.

**Připomínka.** Po spojení se stanicí, která vám ještě může dát QTC, se objeví «QTC? 3 ancora possibili con W1AW» (QTC? ještě 3 možné s W1AW); **Shift+Alt+Q** vyšle «QTC?» v CW nebo RTTY (ve fone se ptáte hlasem). Při psaní značky řádek pod poli ukáže «QTC: 7 ricevuti, 3 ancora possibili» (QTC: 7 přijato, ještě 3 možné).

**Směr QTC.** CW a SSB: jen od mimoevropských stanic k evropským. RTTY: podmínky DARC (§12) říkají «Only QTC traffic must be performed between different continents», tedy mezi stanicemi různých kontinentů; pro Evropana je to totéž jako «jen se zbytkem světa». Evropan si je tedy v RTTY může vyměňovat s celým světem mimo Evropu, ale propozice dovolují například i Japonsko–Spojené státy: program se řídí propozicemi.

**Váha násobičů.** Ve WAE má nová země hodnotu ×4 na 80 m, ×3 na 40 m a ×2 na 20, 15 a 10 m: ukazuje to řádek pod poli i band map («+4 molt.» (+4 nás.)). Pro Evropany se W, VE, VK, ZL, ZS, JA, BY, PY a asijské Rusko počítají podle oblasti značky: přenosná K1ABC/6 platí pro oblast za lomítkem (W6).

## 10. Transceiver, PTT, TUNE, síťové transceivery, zesilovače, rotátory

Vše se nastavuje v **Impostazioni › Radio, keyer e audio…** (Nastavení › Transceiver, klíčovač a zvuk…); po OK se spojení ihned znovu naváže. Každé pole je popsáno v kapitole 15.

### Připojení transceiveru

| Připojení | Použití |
|---|---|
| nessuna radio (žádný transceiver) | kmitočet a druh provozu se mění ručně |
| porta COM / USB (Hamlib) | Hamlib uvnitř YA-CONTEST. S **Porta condivisa** (Sdílený port) YA-CONTEST otevře port a Hamlib jde přes interní můstek: CAT, PTT, CW a FSK mohou být na stejném portu (např. IC-7300) |
| Icom in rete LAN (Icom v síti LAN) | protokol RS-BA1, jako wfview: YA-CONTEST se přihlásí přes UDP a Hamlib komunikuje CI-V přes lokální můstek |
| Kenwood TS-890 / TS-990 in rete LAN (v síti LAN) | KNS: YA-CONTEST se přihlásí a Hamlib komunikuje CAT přes lokální můstek |
| rigctld esterno (externí rigctld) | démon Hamlib na zadané adrese (výchozí 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (vzdálený server) | transceiver stanice přes server IP-TRX-CTRL vedle transceiveru: CAT, PTT, CW a zvuk šifrované po síti (viz «Vzdálená stanice s IP-TRX-CTRL») |

Seznam transceiverů pochází z načtené knihovny Hamlib (jinak z `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache nahoře, pak ostatní značky. Pro hledání napište první písmena. Číslo v závorce je model Hamlib.

Pokud transceiver neodpovídá nebo se odpojí kabel USB, program to sám zkouší znovu: až se vrátí, není třeba znovu otevírat nastavení. Načtený kmitočet se zobrazí v pruhu; druh provozu transceiveru mění druh provozu programu (v závodě jen FT8/FT4, nebo s aktivním WSJT-X, platí DATA/USB jako FT8/FT4). Program si pamatuje poslední kmitočet na každém pásmu a druhu provozu. Když transceiver kmitočet odmítne (pásmo, které nemá, překročený limit), obrazovka i deník se vrátí na ten skutečný.

**DATA znamená.** Mnoho transceiverů používá režim DATA (USB-D, LSB-D) jak pro RTTY, tak pro hlasové zprávy z PC. V **Impostazioni › Radio, keyer e audio…** (Nastavení › Transceiver, klíčovač a zvuk…) zvolte, co má znamenat pro deník: **secondo il contest** (podle závodu; výchozí), **RTTY** nebo **SSB**. «Podle závodu» znamená SSB v závodech s fone a bez RTTY i digitálních druhů provozu, v ostatních RTTY. Se SSB transceiver zůstane v DATA.

**CAT ztracen.** Když transceiver přestane odpovídat, kmitočet zčervená s nápisem «CAT ztracen» a deník pokračuje s posledním načteným. Při prvním spojení se okno zeptá «Na kterém pásmu bylo spojení s …?»: ← → mění pásmo, ↑ ↓ druh provozu, Enter potvrdí, Esc nechá, jak je; pak už se neptá, dokud se CAT nevrátí. Takto zapsaná spojení mají ve sloupci pásma «⚠» a zařadí se mezi ta ke kontrole (kapitola 5). Když se CAT vrátí, obrazovka se znovu srovná s transceiverem. Vypíná se pomocí **Se il CAT cade** (Když vypadne CAT) (kapitola 15).

**IC-9700: MAIN a SUB.** Program pracuje s MAIN, ze kterého se vysílá. Když změníte pásmo na panelu transceiveru, a také při připojení, se může objevit **poslech 432,200 ?**: ještě se neví, zda jste zvolili SUB, nebo zda pásmo změnil MAIN.

- **Zkontroluje to sám** před vysíláním, před přidělením čísla nebo před zápisem: na okamžik přejde na MAIN a vrátí se na SUB.
- Je-li MAIN na jiném pásmu, zpráva neodejde a spojení se nezapíše. Deník, číslo a rotátor přejdou na to pásmo: podívejte se na číslo a příkaz zopakujte.
- Pokud transceiver už vysílá nebo neodpovídá, nevysílá se ani nezapisuje: uvolněte PTT a příkaz zopakujte.
- **Klepnutí na «poslech»** o tom rozhodne hned: od té chvíle je MAIN na kmitočtu, který posloucháte.

> ⚠ Upozornění: Při ručním PTT to program předem zkontrolovat nemůže. Po změně pásma na panelu klepněte na **poslech** a teprve pak vysílejte: do té doby zůstávají zesilovač a rotátor na předchozím pásmu.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (až ±9900 Hz), zobrazený ve stavu transceiveru.

**Samostatný filtr pro každý druh provozu.** Když se změní druh provozu, z programu nebo na transceiveru, YA-CONTEST pošle transceiveru šířku filtru pro tento druh provozu: výchozí je 600 Hz pro CW, 250 Hz pro RTTY, 2400 Hz pro SSB. **Ctrl+Shift+F** (nebo klepnutí na «Filtro … Hz» (Filtr … Hz) ve spodní liště) přepíná mezi úzkým a širokým filtrem; pokud filtr změníte na transceiveru, vaše volba platí až do změny druhu provozu. Každý transceiver má své šířky: když zvolí užší, než jaká byla požadována, program zkusí následující. Během vysílání se filtr nemění; v AM a FM zůstává filtr transceiveru. Funguje s Hamlib (kabel i síť), rigctld a IP-TRX-CTRL, pokud to transceiver umožňuje.

**Filtr RTTY a tóny.** Při FSK (transceiver v režimu RTTY) si filtr vystředí sám transceiver na svůj mark. Při AFSK je transceiver v datovém režimu LSB a jeho filtr má střed na 1500 Hz: s mark 2125 by filtr 250 Hz tóny odřízl, proto program požádá o šířku, do které se vejdou (1700 Hz). Chcete-li mít při AFSK opravdu 250 Hz, použijte mark **1415** se shiftem 170: tóny padnou do středu filtru.

### Síťové transceivery se zvukem po LAN

U síťových Icomů a Kenwoodů zadejte IP adresu, port (0 = standardní: Icom 50001, Kenwood 60000), uživatele a heslo transceiveru. S **Audio dalla rete** (Zvuk ze sítě) jde příjem (CW, RTTY, vodopád) a vysílání AFSK, hlasových zpráv a TUNE po LAN, bez zvukové karty. Icom: zvukový proud transceiveru (port 50003). Kenwood: VoIP KNS (port UDP 60001; v nabídce transceiveru musí být zdroj modulace nastaven na LAN).

> ⚠ Upozornění: Zvuk po síti je třeba ještě vyzkoušet: formáty jsou převzaty z wfview a open890. Je-li ke Kenwoodu připojen jiný program (ARCP-890), transceiver připojení odmítne.

**Jako v IP-TRX-CTRL.** Přímé spojení s transceivery v síti používá některá řešení z IP-TRX-CTRL (od IC8TEM):
- Icom: v žádosti o proudy je vždy úplný identifikátor transceiveru (16 bajtů), jako v IP-TRX-CTRL a MSHV-IC8TEM: potřebuje ho IC-7300MK2;
- Icom: zvuk se nikdy nežádá na 24 kHz (transceivery tuto kombinaci přijmou, ale pak neposílají zvuk): používá se 16 nebo 48 kHz;
- Icom: **scope transceiveru** (příkaz CI-V 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) přichází síťovým proudem CI-V a stává se panadapterem: v **Impostazioni › Radio › Panadapter › Sorgente** (Nastavení › Transceiver › Panadapter › Zdroj) zvolte «Spettro della radio» (Spektrum transceiveru). Řádky scope se k Hamlibu nedostanou. Když je transceiver přestane posílat (změny v nastavení scope), program je po 5 sekundách znovu zapne;
- Kenwood TS-890S: zvuk do transceiveru začíná zeslabený (0,09, měření open890rc převzaté IP-TRX-CTRL), protože transceiver dosáhne plného rozsahu dávno před plným PCM. Poprvé zkontrolujte ALC.

### Vzdálená stanice s IP-TRX-CTRL

S **IP-TRX-CTRL** (program od IC8TEM) slouží PC vedle transceiveru jako **server**: ovládá transceiver (Hamlib, Icom nebo Kenwood v síti, TCI) a posílá jeho zvuk. Se spojením **IP-TRX-CTRL (server remoto)** (vzdálený server) zaujme YA-CONTEST místo grafického klienta IP-TRX-CTRL: mluví přímo jeho protokolem, takže **nejsou potřeba virtuální sériové porty** ani programy mezi tím. Deník je na PC operátora, transceiver doma nebo v klubu.

**Co se přenáší.**
- **CAT**: kmitočet, druh provozu, split (VFO B). Kmitočet vzdáleného transceiveru je normální kmitočet programu: band map, deník, cluster, UDP RadioInfo do pásmových dekodérů sledují vzdálený transceiver.
- **PTT**: z programu (makra, hlasové zprávy, TUNE, ruční PTT); YA-CONTEST ho obnovuje každých 250 ms a server ho sám uvolní po 1 sekundě bez obnovení (spojení spadlo během vysílání). Metoda PTT na PC (DTR/RTS, VOX) zde neplatí: PTT jde vždy přes server.
- **CW**: makra a psaný text odcházejí jako text, rychlostí YA-CONTEST. Server ho vysílá metodou zvolenou tam (klíčovač transceiveru přes CAT nebo klíčování na DTR/RTS): YA-CONTEST to nemusí vědět. Na spodní liště (nápověda u «Remoto…») a v nastavení je vidět, jak server pracuje, například «PTT CAT · CW via CAT».
- **Zvuk do sluchátek**: příjem přichází komprimovaný (Opus, 16 kbit/s, 8 kHz) a jde do dekodérů CW a RTTY, do vodopádu a do **sluchátek připojených k PC** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC (Nastavení › Transceiver › IP-TRX-CTRL › Sluchátka PC)). Se zapnutým potlačením šumu (Ctrl+Shift+N) prochází v SSB, AM a FM přes RNNoise.
- **Mikrofon a zprávy**: v SSB, AM a FM jde během PTT mikrofon PC do transceiveru; hlasové zprávy (WAV), AFSK a TUNE jdou přes síťový zvuk a mají přednost před mikrofonem.
- **Panadapter** (širokopásmový proud, volitelný): spektrum transceiveru, pokud ho server poskytuje (na serveru: Nastavení › Panadapter). Zdroj panadapteru: «Spettro della radio» (Spektrum transceiveru).

> ⚠ Důležité: Zvuk vzdáleného transceiveru je slyšet jen ze sluchátek nebo reproduktorů **připojených k PC**. Transceiver je daleko: jeho konektor sluchátek a jeho reproduktor jsou na stanici.

**Ovládání vzdáleného transceiveru.** V panelu pod pruhem transceiveru jsou, dokud je server připojen:
- **ATU**: anténní tuner transceiveru, zapnutý nebo vyřazený (server 0.6.3 nebo novější; neaktivní, pokud ho transceiver nehlásí);
- **FIL**: šířka filtru, kterou transceiver opravdu má; klepnutím ji změníte;
- **Odblokovat SWR**: objeví se, když server zastavil vysílání kvůli vysokému SWR. Zkontrolujte anténu, pak odblokujte.

Je-li anténní tuner k dispozici, tlačítko **TUNE** spustí ladění vzdáleného transceiveru. Se serverem **0.6.3** může ladění na několik minut zablokovat vysílání: aktualizujte server na 0.6.4. Rotátory vzdálené stanice jsou v části «Rotátory» (server 0.6.5 nebo novější).

**Žádné QSY při vysílání.** Během vysílání (PTT programu nebo transceiver vysílá podle serveru) nelze měnit kmitočet, druh provozu ani split: program to oznámí upozorněním. Server to také odmítne (volba IP-TRX-CTRL «žádné změny kmitočtu při vysílání»).

**Příprava serveru (jednou).**
1. Na PC u transceiveru nainstalujte IP-TRX-CTRL (verze 0.3.6 nebo novější; vyzkoušena 0.5.4) a nastavte ho jako **server** s transceiverem a zvukem.
2. V **Impostazioni › PORTE APERTE SUL ROUTER** (Nastavení › OTEVŘENÉ PORTY NA ROUTERU) zvolte dva pevné porty, **Controllo** (Řízení, TCP) a **Audio** (Zvuk, TCP a UDP), a stiskněte **Usa queste porte** (Použít tyto porty). Bez pevných portů server při každém startu zvolí nové a YA-CONTEST by je neznal.
3. Zvenku: přesměrujte oba porty na routeru stanice na PC serveru (nebo použijte VPN). V místní síti není potřeba nic.

**Připojení YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Nastavení › Transceiver, klíčovač a zvuk › Spojení): «IP-TRX-CTRL (server remoto)».
2. Karta **IP-TRX-CTRL**: adresa serveru (IP, jméno nebo adresa VPN), řídicí port a zvukový port.
3. **Abbinamento** (Spárování), jen jednou: na serveru otevřete «Abbina un nuovo client» (Spárovat nového klienta) a napište do YA-CONTEST **desetimístné číslo** (platí 10 minut), pak **Abbina** (Spárovat). Případně **pevný dvanáctimístný kód** serveru, pokud je zapnutý (takto spárovaní klienti obvykle začínají v režimu **jen poslech**: povolují se na serveru). Porovnejte zobrazený otisk (např. «BA7E 5C3B AB82 5F24») s otiskem serveru, pak **OK**.
4. Zvolte sluchátka a mikrofon PC a **Flusso a banda larga** (Širokopásmový proud).

Automatické hledání serveru přes MQTT brokery, cyklus portů a UPnP grafického klienta IP-TRX-CTRL v YA-CONTEST nejsou: adresa a porty se zadávají ručně.

**Širokopásmový proud: Automatico / Sempre / Mai (Automaticky / Vždy / Nikdy).** Příkazy a zvuk do sluchátek jdou vždy; panadapter (a o něco lepší zvuk do transceiveru, Opus 24 místo 16 kbit/s) jen tehdy, když to linka unese.
- **Automatico** (Automaticky, doporučeno): každé 2 sekundy program měří zpoždění (ping), jitter a ztrátu zvuku a jaká část očekávaného zvuku dorazí. Pokud ve dvou měřeních za sebou ztráta překročí 3 %, jitter 40 ms, zpoždění 400 ms nebo dorazí méně než 85 % zvuku, širokopásmový proud se **pozastaví**: zůstanou jen příkazy a zvuk do sluchátek. Vrátí se po 10 sekundách dobré linky (ztráta pod 1 %, jitter pod 20 ms, zpoždění pod 250 ms); každé další pozastavení zdvojnásobí čekání (až na 2 minuty), aby panadapter neblikal. Jsou to stejné prahy jako v IP-TRX-CTRL 0.6.0.
- **Sempre** (Vždy): panadapter jde i při špatné lince (může ubrat pásmo zvuku).
- **Mai** (Nikdy): jen příkazy a zvuk do sluchátek (pomalé mobilní linky placené podle objemu).

Na **spodní liště** se objeví «Remoto: banda larga» (Vzdáleně: širokopásmově) nebo «Remoto: solo comandi e audio» (Vzdáleně: jen příkazy a zvuk, zvýrazněno), s měřeními v nápovědě; v panadapteru, dokud nedorazí spektrum, důvod («banda larga sospesa, collegamento instabile» (širokopásmový proud pozastaven, nestabilní spojení)).

**Další klienti.** Server IP-TRX-CTRL nechá vysílat jen jednoho operátora najednou. Pokud už tam někdo je, YA-CONTEST dostane «server occupato» (server obsazen) a sám to zkouší znovu každých 30 sekund, nebo přejde do režimu **jen poslech** (zvuk a transceiver, žádné vysílání). Pokud u transceiveru vysílá místní operátor, server zablokuje vzdálené vysílání na několik minut a oznámí to.

**Bezpečnost.**
- Veškerý provoz (příkazy, zvuk, spektrum) je šifrován **AES-256-GCM**; každá relace má nové klíče (výměna ECDH P-256 ověřená párovacím klíčem: kdo by klíč ukradl, nemohl by dešifrovat dříve zaznamenané relace).
- **Párovací klíč** je v nastavení YA-CONTEST (impostazioni.json a jeho kopie `.buona` a `.illeggibile`) jako hesla transceiverů a služeb: ty soubory nikomu nedávejte. Odebrání přístupu: na serveru «togli l'accesso» (odebrat přístup) tomuto klientovi, v YA-CONTEST «Dimentica» (Zapomenout).
- Čísla a klíče se nikdy nezapisují do protokolů: v `diagnosi/remoto.log` jsou jen stavy a měření linky.
- **Pevný kód** serveru je pohodlný, ale méně bezpečný než dočasné číslo: dávejte ho jen důvěryhodným lidem. Server po příliš mnoha špatných kódech párování pozastaví.
- Porty serveru otevřené do internetu přijímají jen spárované klienty; s VPN je otevírat netřeba.
- O CW a PTT vždy rozhoduje server: maximální doba vysílání, ochrana PSV (vysílání zablokováno při vysokém PSV, odblokování ze serveru), přednost místního operátora.

### SDRplay při příjmu CW a diversity

Stejně jako v NBMODES-IC8TEM může přijímač SDRplay (RSP1A, RSPdx, RSPduo…) doplnit transceiver při příjmu CW. Je potřeba API SDRplay, které se instaluje z webu SDRplay: není součástí YA-CONTEST. Zapíná se v **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Nastavení › Transceiver, klíčovač a zvuk… › SDRplay při příjmu CW), se zapnutým dekodérem CW.

- SDR sleduje kmitočet transceiveru samo. Jeho střed leží 25 kHz vedle signálu, aby ho rušení uprostřed nezakrylo.
- **LO lock** (ve výchozím stavu zapnuto, jako tlačítko LO LOCK v SDRuno): střed (LO) SDR zůstává na místě a posouvá se jen kanál; znovu se vystředí jen tehdy, když kmitočet opustí přijímané pásmo. Vypnuto: vystředí se i tehdy, když se signál přiblíží ke středu.
- Z IQ se získá kanál CW, s filtrem stejně širokým jako u transceiveru a na stejném tónu (pitch).
- **Diversity** zapnutá: transceiver a SDR pracují společně. Program průběžně měří zpoždění mezi nimi (zvuková karta proti USB) a vyrovnává ho; každých 10 ms dekodér poslouchá přijímač s lepším signálem a přepne za méně než pětinu sekundy, když jeden z nich zasáhne únik. V řádku CW je vidět, který přijímá, odstup signálu od šumu u obou a zpoždění.
- Diversity vypnutá: dekodér poslouchá jen SDR.

> ℹ Poznámka: Diversity pracuje se zvukem transceiveru ze zvukové karty. U síťových transceiverů (zvuk po LAN) lze použít samotné SDR.

**TCI a ExtIO.** Zdroje I/Q pro panadapter a skimmery jsou čtyři: SDRplay, IC-7610 (viz níže), TCI a ExtIO. Volí se v **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Nastavení › Transceiver, klíčovač a zvuk… › Panadapter › Zdroj I/Q).

- **TCI (SunSDR a kompatibilní)**: I/Q přichází z ExpertSDR po síti, bez dalších programů. Povolte TCI v ExpertSDR, zkontrolujte **Indirizzo TCI** (Adresa TCI) a pak zvolte **TCI: ricevitore** (TCI: přijímač; 0 = první) a **TCI: larghezza dell'I/Q** (TCI: šířka I/Q; 48, 96, 192 nebo 384 kHz). Střed spektra je ten z ExpertSDR; YA-CONTEST ho posune, jen když se kmitočet transceiveru dostane mimo přijímané pásmo. Když spojení vypadne, program se sám zkusí připojit znovu.
- **ExtIO (DLL pro Winrad/HDSDR, jen Windows)**: do **ExtIO: DLL del ricevitore** (ExtIO: DLL přijímače) zadejte cestu ke knihovně DLL od výrobce, 32bitové nebo 64bitové. DLL není součástí YA-CONTEST a běží v samostatném programu: když se zasekne, deník funguje dál. **ExtIO: finestra della DLL** (ExtIO: okno DLL) zobrazí její ovládání (zesílení, anténa, vzorkovací kmitočet); její nastavení se pamatuje pro příště.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Zobrazení › Panadapter (SDRplay / IC-7610)…) otevře samostatné okno (lze ho přesunout na jinou obrazovku) se spektrem (nahoře) a vodopádem (dole) celého pásma přijímaného SDR (výchozí 192 kHz), i mimo CW: pokud SDR ještě neběží, zapne se kvůli panadapteru. Okno se otevře, jen když si to zvolíte: pokud zvolený zdroj chybí, použije spektrum transceiveru, a není-li k dispozici, jeho audio.

- stupnice nahoře je ve skutečném kmitočtu, i s transvertory (transceiveru nebo SDR);
- **oranžová čára** je kmitočet transceiveru; pod myší ukazuje přerušovaná čára kmitočet daného bodu;
- **klik** na signál: transceiver přejde na ten kmitočet (s transvertorem transceiveru na správnou mezifrekvenci);
- **zoom**: nabídka šířky (**vše**, 100, 50, 20, 10, 5 nebo **3 kHz**) zúží spektrum kolem kmitočtu transceiveru; také tlačítky **+ / −** nebo **Ctrl + kolečko**. Pod přibližně 30 kHz se se SDR nebo s I/Q z IC-7610 spektrum přepočítá jemněji a dvě stanice CW vzdálené 50 Hz jsou vidět odděleně; u spektra, které už hotové dodává transceiver, se zvětší jen obrázek. Pohled sleduje transceiver a zvolená šířka zůstává;
- **kolečko myši**: dynamika stupnice (20 až 100 dB); **Shift + kolečko myši**: základní úroveň;
- se zapnutým **LO lock** okno stojí, zatímco se transceiver pohybuje uvnitř přijímaného pásma; posune se, až když kmitočet opustí okraje.

**Split z panadapteru.** **Pravé tlačítko** na bodě spektra: transceiver vysílá na tomto kmitočtu a přijímá tam, kde je (split s VFO B, přes Hamlib nebo rigctld). Kmitočet vysílání je **červená čárkovaná čára** (s «TX» a kmitočtem dole a v horní liště). Vypnutí splitu: **pravé tlačítko na červené čáře** nebo tlačítko **Split off**. Je-li vysílání v segmentech majáků zablokováno (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Nastavení › Transceiver, klíčovač a zvuk… › Transvertor › Majáky)), split v těchto segmentech se odmítne s upozorněním; při splitu blokace majáků kontroluje kmitočet vysílání, ne příjmu. Během vysílání žádný split.

**Spoty ve spektru.** Spoty z clusteru se zobrazí nad spektrem na svém kmitočtu, jako v band map: značka barevně podle stavu (násobič, duplicitní přeškrtnutá, nová), popisky rozložené do více řádků, aby se nepřekrývaly (ty, které nenajdou místo, zůstanou čárkou na kmitočtu). **Klik na značku** = QSY, značka do pole a S&P, jako v band map; myš nad popiskem ukáže, kdo spot poslal, a komentář. Pole **Spot** v liště je skryje.

**VKV závody: chat ON4KST a cluster.** S otevřeným modulem **YA-CONTEST-VHF** připojeným k chatu ON4KST dorazí zprávy obsahující kmitočet v pásmu závodu («QRV 144.300», «cq 144,050 cw», «144300», i zkratka «.370», platná v aktuálním pásmu) do panadapteru: stanice se ve spektru objeví s **fialovým** popiskem a rámečkem. Ve VKV závodech (pásma od 50 MHz výše) je vpravo **sloupec** se zprávami ON4KST s kmitočtem (označené KST) a spoty clusteru z pásma, nejnovější nahoře; klik na řádek = QSY a značka do pole. Pole **Elenco** (Seznam) ho zobrazí nebo skryje. Pokud nechcete, aby text chatu přesouval stanice, vypněte v nastavení VHF modulu **Rozpoznávat kmitočty ohlášené ve zprávách**.

**Rychlost, průměrování a barvy.** V liště panadapteru a v **Impostazioni › Radio, keyer e audio… › Panadapter** (Nastavení › Transceiver, klíčovač a zvuk… › Panadapter):

- **righe/s** (řádky/s): rychlost vodopádu (2 až 40 řádků za sekundu);
- **media** (průměr): průměrování spektra přes zhruba N řádků (1 = žádné): klidnější čára lépe ukáže slabé signály;
- **colori** (barvy) vodopádu: **blu notte** (noční modrá) (výchozí) a **NBMODES default**, stejné jako v NBMODES-IC8TEM, pak klasická, oheň, šedé, fosfor, duha; čára spektra je zelená jako v NBMODES-IC8TEM.
- **scala fissa** (pevná stupnice) (sama se nepřizpůsobuje): **základní úroveň** (dB) je nejtmavší barva vodopádu a dno spektra, **dynamika** (dB) vede od základní úrovně k nejsvětlejší barvě. **base − / base +** (nebo **Shift + kolečko myši**) posouvají základní úroveň, **kolečko myši** mění dynamiku; **base = rumore** (základ = šum) jednou nastaví základní úroveň těsně pod aktuální šum, pak zůstane pevná. Pole **Auto** (ve výchozím stavu vypnuté) nechá základní úroveň sledovat šum. Úroveň a dynamika zůstávají uložené.

Po otevření se vodopád plní shora: dole je nejnižší barva palety, dokud historie nedojde až dolů. Se zaškrtávacím políčkem **Vždy viditelný** se panadapter s programem sám znovu otevře, na stejném místě, a zůstane nad hlavním oknem. **Zobrazení › Deník nahoře a spektrum dole** uspořádá obě okna nad sebe přes celou obrazovku (je potřeba obrazovka vysoká alespoň 1000 bodů).

**CW skimmer.** Na KV i VKV, v závodech, ve kterých je CW, a se všemi čtyřmi zdroji I/Q, dokud SDR přijímá (otevřený panadapter nebo příjem CW z SDR), YA-CONTEST sám dekóduje CW v celém přijímaném pásmu: najde úzké nosné nad šumem (nejsilnější první, ve výchozím stavu až 24 najednou), každou dekóduje klasickým dekodérem a získá z nich značky. **Na VKV stanice nemusí volat CQ:** hlásí se i značky přečtené uprostřed spojení, i když s anténou otočenou jinam slyšíte jen jednu ze stanic. Můžete tak anténu otočit a zkusit některou z nich udělat. Na KV se ten, kdo odpovídá jiné stanici, do band map nedostane. Volba je ve **Filtri › Skimmer: anche chi è in QSO** (Filtry › Skimmer: i stanice ve spojení) (kapitola 11). Kdo volá, má **plný** kosočtverec a nápis «CQ»; kdo má právě spojení, má **prázdný** kosočtverec a «in QSO» (ve spojení) (ne vždy je jasné, která z obou stanic vysílá: «IK1ABC 599012» říká protistanice IK1ABC). Každá značka se **ověřuje**: je-li známá (MASTER.SCP, databáze lokátorů, deník, band map, chat ON4KST), zapíše se hned; je-li neznámá, zapíše se jen tehdy, byla-li přečtena dvakrát nebo volá CQ, a nese «?», dokud ji znovu neuslyšíte po více než minutě. Chybné kopie již ověřené stanice na stejném kmitočtu se zahazují. Lokátor vyslaný hned potom se přidá vedle (SKM JN45). Spoty skimmeru mají před značkou **světle modrý kosočtverec** (plný nebo prázdný) a vpravo «SKM» s rychlostí; v panadapteru má popisek čárkovaný rámeček a v bočním sloupci zkratku SKM. Kmitočet je skutečný kmitočet nosné (s transvertory). Značky končící na **/B** jsou **majáky**, stejně jako všechna dekódování v segmentech majáků (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): **jantarově**, kurzívou, s nápisem «beacon»; nejsou nové ani násobiče, Ctrl+Nahoru/Dolů je přeskočí a klik jen naladí transceiver k poslechu, bez značky v poli. Totéž platí pro majáky, které přicházejí z clusteru: poznají se podle /B, podle segmentu nebo podle slova «beacon» v komentáři. Když je vypnutý, **zapne se sám**, jakmile jsou ve spektru vidět CW signály (**CW skimmer sám** v nastavení); když ho vypnete ručně, zůstane vypnutý do dalšího spuštění. Pole **Skimmer CW** v liště panadapteru ho zapne nebo vypne (vedle: otevřené kanály a nalezené značky); v **Impostazioni › Radio, keyer e audio… › Panadapter** (Nastavení › Transceiver, klíčovač a zvuk… › Panadapter) je také počet **kanálů** a **minimální SNR** (výchozí 10 dB, měřeno v kanálu o šířce asi 100 Hz). Dekódování dobře zvládá signály zhruba od 6 dB nad šumem v 500 Hz; pod tím, nebo při silném QSB a nepravidelném ručním klíčování, může znaky ztratit nebo splést: značka s «?» v band map je možná chybná (není v MASTER.SCP, ale podobná ano).

**Hlasy v SSB.** S otevřeným panadapterem program v závodech se SSB rozpozná ze spektra, kde někdo mluví, aniž by hlas poslouchal, a na tento kmitočet vloží do band map **SSB?**. Dosáhne-li obsazená šířka 1500 Hz, kmitočet se přiřadí SSB: značka se změní na **SSB**, se šířkou vedle, a ve spektru je vidět obsazený úsek. Kliknutí (nebo Ctrl+Nahoru/Dolů) tam naladí transceiver, aniž by se něco zapsalo do pole. Značka neříká, kdo to je. Do 500 Hz od stanice, kterou jste už navázali v S&P a která byla vidět před méně než půl hodinou, zešedne, «možná IK2ABC»: Ctrl+Nahoru/Dolů ji přeskočí, kliknutí tam přesto přeladí, protože to může být jiná. Šedá se vypíná v nabídce **Filtry**. Zmizí 20 sekund po posledním hlasu a vrátí se, když někdo znovu promluví. Vypíná se v **Filtry › Označovat hlasy viděné na panadapteru (SSB?)**; sekundy se mění v **Nastavení › Síť… › Band map**. Jsou potřeba signály asi 6–10 dB nad šumem a spektrum široké nejméně 12 kHz; kmitočet je přesný asi na 100–200 Hz. Funguje to i z panadapteru VHF modulu.

**RTTY skimmer.** Se stejnými čtyřmi zdroji hledá v závodech, ve kterých je RTTY, dvojice tónů s odstupem 170 Hz a dekóduje až 8 stanic najednou rychlostí 45,45 Bd. Značky jdou do band map podle stejných pravidel jako u CW skimmeru, s komentářem «RTTY». Kmitočet spotu je kmitočet **mark**: jedním kliknutím se transceiver naladí na správné místo jak při FSK, tak při AFSK na LSB. Zapíná a vypíná se samostatně polem **Skimmer RTTY** v liště panadapteru nebo v nastavení.

**Spektrum transceiveru u Kenwood a Yaesu.** Se zdrojem «Spettro della radio» (Spektrum transceiveru) ukazuje panadapter scope transceiveru i u těchto modelů. CAT funguje dál jako dřív.

- **Kenwood TS-890S a TS-990S po síti**: stačí připojení LAN. Je to nejrychlejší cesta.
- **Kenwood TS-890S a TS-990S přes USB**: je potřeba porta condivisa (ponte interno) (sdílený port, interní můstek) a 115200 baudů, v transceiveru i v nastavení. TS-890S posílá asi jeden řádek za sekundu: na sledování pásma to stačí, pro skimmer ne. Na transceiveru musí být zobrazení spektra zapnuté; na TS-890S vypněte EXPAND.
- **Yaesu FT-710**: spektrum jde po stejném kabelu USB, ale jsou potřeba knihovny **D2XX** a **LibFT4222** od FTDI. Stáhnete je z webu FTDI (nejsou součástí YA-CONTEST) a složku zapíšete do **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: knihovny FTDI). V transceiveru nastavte **SCU-LAN10** na ON (OPERATION SETTING › GENERAL), vypněte ho a znovu zapněte, pak odpojte a znovu připojte kabel USB. Přichází asi 11 řádků za sekundu.
- **Yaesu FTDX10 a FTDX101**: po kabelu USB spektrum nevychází. Je potřeba adaptér do zadního konektoru ACC, jako je ten z projektu Yaesu_ACC_Spectrum od MM5AGM. Jeho port zvolte v **Yaesu: porta dell'adattatore** (Yaesu: port adaptéru): je jiný než port CAT. Přichází 25 řádků za sekundu; u FTDX101 je vidět přijímač Main.
- **Yaesu FTX-1 a FT-991**, **Kenwood TS-590**: spektrum do PC neposílají. Síťová jednotka SCU-LAN10 není podporována.

> ⚠ Upozornění: tyto zdroje byly vyzkoušeny se simulovanými transceivery a u Yaesu se záznamy ze skutečných transceiverů, zatím ne s připojeným transceiverem. Zkontrolujte, že se signál o známém kmitočtu zobrazí na správném místě.

**CW skimmer ze scope (beta).** Pro transceivery, které spektrum zobrazují, ale neumožňují ho poslouchat, jako IC-7300. Bez SDR čte CW z řádků scope: Icom se scope přes USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom po síti, IP-TRX-CTRL nebo výše uvedené transceivery Kenwood a Yaesu. Zvolte zdroj «Spettro della radio» (Spektrum transceiveru): skimmer se zapne sám, když je spektrum širší než 3 kHz, a vypíná se polem **Skimmer CW dallo scopio (beta)** (CW skimmer ze scope). U transceiverů Icom přes USB je potřeba «Porta condivisa (ponte interno)» (sdílený port, interní můstek), 115200 baudů a v transceiveru **CI-V USB Port** nastavený na «Unlink from [REMOTE]». S DeepCW je nejvyšší čitelná rychlost přibližně jedno slovo za minutu na každý řádek za sekundu (s 25 řádky asi 25 slov za minutu); s klasickým dekodérem, jediným na Windows 7, asi polovina. Vedle pole je vidět, kolik řádků za sekundu přichází a jaká je nejvyšší rychlost.

**SDR na mf výstupu transceiveru.** Některé transceivery mají IF výstup pro SDR: Elecraft K3 na 8215 kHz. Jako zdroj zvolte SDRplay nebo ExtIO, zaškrtněte **SDR sulla presa IF della radio** (SDR na IF výstupu transceiveru) a zadejte kmitočet do **IF della radio (kHz)** (IF transceiveru (kHz)). SDR zůstává na IF i při QSY: skutečné kmitočty počítá program. Kliknutí do spektra posune transceiver o správný rozdíl a spoty skimmerů mají skutečný vysílací kmitočet stanic.

- **Verso dello spettro sulla IF** (Směr spektra na IF): pokud se stanice výše než transceiver zobrazuje níže, zvolte opačný směr;
- **Tara qui** (Kalibrovat zde): transceiver posouvá IF trochu podle módu a filtru. Přesně nalaďte silnou stanici (v SSB a RTTY nosnou, do nulového zázněje) a stiskněte **Tara qui** v liště panadapteru: program změří rozdíl a uloží ho pro daný mód. Korekce lze také zadat ručně v nastavení.

**IF 12 kHz u transceiverů Icom (beta).** IC-7300, IC-7300MK2, IC-705 a IC-9700 mohou po USB kabelu posílat místo audia IF na 12 kHz. Se zdrojem «IF 12 kHz di una Icom sul cavo USB» (IF 12 kHz z Icom po USB kabelu) se zobrazí a dekóduje asi 10 kHz kolem kmitočtu transceiveru. Tento výstup je až za filtrem, který je v CW úzký: proto transceiver přijímá v **AM** a při každé zprávě se vrací do **CW**, potom znovu do AM. Zpráva se tedy spustí s malým zpožděním. CW se poslouchá ve sluchátkách PC, ne z transceiveru. Po opuštění CW nebo zavření panadapteru se transceiver vrátí do původního stavu.

**IF se zapíná a vypíná s druhem provozu.** Při přechodu na CW program přečte z rádia, zda je výstup USB už na IF, a změní ho jen v případě potřeby. Při opuštění CW ho vrátí na zvuk (AF) a ověří, že to rádio provedlo. Po návratu do CW se IF zapne sama. Pokud se program ukončil chybně a rádio zůstalo v AM, při dalším spuštění ho vrátí do CW a oznámí to. S volbou **Icom IF 12 kHz: anche in RTTY (beta)** to vše platí i pro RTTY.

**Kdo vás volá ve splitu.** Na KV, v RUN a se zapnutým splitem ukazuje sloupec **Elenco** v panadaptéru, kdo vás volá: značku, kmitočet a sílu. Nejdřív násobiče a nové stanice; už udělané jsou šedé na konci. Kliknutím posloucháte tam a značka jde do pole; vysílání zůstává na místě. Skimmer musí být zapnutý.

**Audio transceiveru.** Ukazuje jen asi 3 kHz filtru. Je to záložní řešení, když chybí vše ostatní; tam pracuje audio skimmer (kapitola 7).

**Pokud zvolený zdroj chybí nebo se zastaví**, panadapter sám přejde na záložní řešení. Když se zdroj vrátí, program to oznámí a panadapter zastaví: až se vám to bude hodit, stiskněte v liště **Riapri con…** (Znovu otevřít s…).

> ⚠ Upozornění: IF výstup a IF 12 kHz byly vyzkoušeny jen se simulovanými signály a transceivery. Při první zkoušce zkontrolujte, že stanice se známým kmitočtem padne na správné místo.

Po zavření okna se SDR vypne, pokud není potřeba pro CW.

### IC-7610: I/Q z portu USB 3 pro panadapter a skimmer

IC-7610 má vzadu zásuvku **USB 3**, která posílá I/Q přijímače: 1,92 milionu vzorků za sekundu, tedy asi **±960 kHz** kolem kmitočtu transceiveru. YA-CONTEST ji může místo SDRplay použít jako zdroj pro **panadapter** a **skimmery CW a RTTY**: stejné spektrum, vodopád, štítky spotů, klepnutí = QSY, pravé tlačítko = split, zoom. Na KV je vidět téměř celé pásmo; na VKV, s transceiverem na mezifrekvenci transvertoru, ukazuje stupnice skutečné kmitočty (144 MHz, ne 28 MHz) díky transvertoru transceiveru (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Nastavení › Transceiver, klíčovač a zvuk… › Transvertor › Tabulka podle pásem…)). Skimmery s IC-7610 pracují v rozsahu asi ±200 kHz kolem kmitočtu transceiveru (jejich I/Q se snižuje na 480 kS/s, aby nezatěžovalo PC). Kanál CW v diversity zůstává jen pro SDRplay.

**Co je potřeba.**

- **Ovladač D3XX od FTDI** (zásuvka USB 3 na IC-7610 je čip FTDI FT60x, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Instaluje ho uživatel z webu FTDI (stránka «D3XX drivers»): ve Windows FTD3XX.dll, v Linuxu libftd3xx.so, v macOS libftd3xx.dylib. **Není součástí YA-CONTEST** a program ho načte, jen když je k dispozici; bez něj panadapter IC-7610 hlásí, že chybí, a zbytek programu funguje jako vždy. Icom ovladač distribuuje také ve svém balíčku I/Q pro HDSDR (nutno ověřit s nainstalovanou verzí).
- **Dobrý kabel USB 3** připojený **přímo** k PC, bez rozbočovače. Pokud zařízení po čase zmizí, kabel znovu připojte nebo transceiver vypněte a zapněte.
- CAT transceiveru připojený jako obvykle (USB 2, LAN nebo COM): střed spektra je kmitočet přečtený přes CAT.
- Žádný jiný program (HDSDR apod.) nesmí mít port I/Q ve stejnou dobu otevřený.

**Nastavení** (**Impostazioni › Radio, keyer e audio… › Panadapter** (Nastavení › Transceiver, klíčovač a zvuk… › Panadapter)):

- **Sorgente I/Q** (zdroj I/Q): zvolte **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: knihovna D3XX): prázdné = hledat knihovnu ve standardních cestách; jinak soubor (např. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) nebo složka, která ji obsahuje. Vedle je uvedeno, zda byla knihovna nalezena;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: posun středu (Hz)) a **IC-7610: spettro invertito** (IC-7610: převrácené spektrum): viz níže.

Při otevření panadapteru YA-CONTEST otevře zásuvku USB 3, zapne výstup I/Q transceiveru (příkaz CI-V 1A 0B 01) a při zavření ho vždy vypne (1A 0B 00), i při ukončení programu. Pokud transceiver chybí nebo se kabel odpojí, panadapter to vypíše a sám to zkouší znovu každé 3 sekundy. Když transceiver změní kmitočet, střed spektra ho následuje a vodopád se posune do strany, místo aby začínal znovu.

**K ověření při první zkoušce s transceiverem.** Dvě věci se bez IC-7610 nedaly vyzkoušet:

1. **Kde je střed.** YA-CONTEST považuje za střed I/Q kmitočet transceiveru přečtený přes CAT (VFO MAIN). Nalaďte známý signál (majáček, nosnou kalibrátoru, stanici CW naladěnou na nulový zázněj) a podívejte se, zda oranžová čára transceiveru padne na signál. Pokud se signál jeví posunutý o pevnou hodnotu, zapište rozdíl do **spostamento del centro (Hz)** (posun středu (Hz)) (kladný, je-li střed I/Q nad kmitočtem transceiveru). Zkontrolujte také, zda I/Q sleduje přijímač MAIN nebo SUB a kmitočet zobrazený transceiverem (například v CW nebo s RIT); pokud sleduje SUB, držte pracovní kmitočet na MAIN.
2. **Převrácené spektrum.** Zvyšte kmitočet transceiveru o několik kHz: signály ve spektru se musí posunout doleva. Nebo nastavte transceiver několik kHz pod známý signál: musí se objevit vpravo od oranžové čáry. Pokud je to obráceně, zaškrtněte **spettro invertito** (převrácené spektrum).

**Linux: oprávnění k zařízení USB.** Bez oprávnění se IC-7610 zobrazí, ale neotevře se (panadapter to oznámí). Jako správce vytvořte soubor `/etc/udev/rules.d/60-ic7610.rules` s řádkem, který dává přístup skupině vašeho uživatele, ne všem (žádné `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Pak `sudo udevadm control --reload-rules && sudo udevadm trigger`, zkontrolujte, že jste ve skupině (`groups`; pokud ne: `sudo usermod -aG plugdev $USER` a nové přihlášení), a kabel znovu připojte. Místo `plugdev` můžete použít vlastní skupinu, do které patří jen váš uživatel.

> ℹ Poznámka: Protokol zásuvky USB 3 (příkazy CI-V na rouře 0x02, odpovědi na 0x82, 16bitové I/Q na 0x84) je ten, který zdokumentoval ic7610ftdi od Christopha Berga DF7CB (licence MIT). S YA_FAKE_IC7610=1 v prostředí používá panadapter IC-7610 simulovaný transceiver, aby šlo rozhraní vyzkoušet bez transceiveru.

### Transvertor

V **Impostazioni › Radio, keyer e audio… › Transverter** (Nastavení › Transceiver, klíčovač a zvuk… › Transvertor):

- **Tabella per banda…** (Tabulka podle pásem…): určuje, na kterých pásmech pracuje transceiver s transvertorem a s jakým oscilátorem (viz níže). Transceiver pracuje na mezifrekvenci (např. 28 MHz) a transvertor ji převádí do pásma (např. 144 MHz s oscilátorem 116 MHz). Program zobrazuje, zapisuje a posílá do clusteru skutečný kmitočet; když měníte kmitočet (mapa pásma, pole značky, makra), dostane transceiver správnou mezifrekvenci.
- **SDR sulla IF della radio** (SDR na mezifrekvenci transceiveru) (ve výchozím stavu zapnuto): SDR připojené na mezifrekvenci transvertoru transceiveru dělá stejné odečtení, RF − oscilátor: při 144,350 MHz a oscilátoru 116 MHz jde SDR na 28,350 MHz, ne na 144,350.
- **Sull'SDR** (Na SDR): SDR, které přijímá za vlastním transvertorem (má přednost před políčkem výše).
- **Oscillatore sopra** (Oscilátor nahoře): pro transvertory, u nichž je skutečný kmitočet oscilátor minus mezifrekvence. V tabulce podle pásem je to políčko **sopra** (nahoře).

### Tabulka podle pásem: transvertor, zesilovač a PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Nastavení › Transceiver, klíčovač a zvuk… › Transvertor › Tabulka podle pásem…) má řádek pro každé pásmo. Při změně pásma začne sám platit správný řádek. Pásmo, které nezměníte, funguje jako vždy: transceiver přímo, zesilovač a obecné časy PTT.

| Sloupec | Co dělá |
|---|---|
| Radio (transceiver) | přímo, nebo s transvertorem |
| Oscillatore (MHz) (oscilátor, MHz) | oscilátor transvertoru pro toto pásmo (např. 116 pro 144 MHz z 28 MHz) |
| sopra (nahoře) | oscilátor je nahoře: skutečný kmitočet je oscilátor minus mezifrekvence |
| ampli (PA) | nezaškrtnuto = na tomto pásmu zesilovač nepracuje |
| W max | nejvyšší výkon z transceiveru: připomínka, když přejdete na pásmo z programu nebo z panelu transceiveru, a při připojení. Program ho nenastavuje |
| ritardo PTT (ms), coda PTT (ms) (zpoždění PTT, doběh PTT) | prázdné = obecné hodnoty |
| preampl. sul palo (předzes. na stožáru) | PTT zůstane před signálem sepnuté nejméně po dobu **Ritardo minimo col preamplificatore** (Minimální zpoždění s předzesilovačem) |

**Ritardo minimo col preamplificatore** (Minimální zpoždění s předzesilovačem) je nahoře v témže okně: výchozí 200 ms, od 50 do 1000. Platí pro CW, hlas, RTTY i digitální druhy provozu. Kdyby měl transceiver s daným oscilátorem jít na nemožný kmitočet, program to oznámí, nevysílá a nic nezmění: kmitočet, druh provozu a značka zůstanou předchozí. Platí to i pro spoty, skedy a spojení «K dokončení».

**Dvě pásma se stejnou mezifrekvencí** (například 432 s oscilátorem 404 a 1296 s 1268, obě z 28 MHz): při přechodu z jednoho na druhé se transceiver nepřeladí, ale zesilovač a zařízení SO2R se řídí skutečným pásmem. Pokud má zesilovač přejít do STBY, antény a transvertory ovládané zařízením SO2R se přepnou až po potvrzení. Když potvrzení nepřijde, čtete «Zesilovač nepotvrzuje STBY: antény a transvertory (SO2R) zůstávají na předchozím pásmu. Nevysílejte».

### Majáky

V **Impostazioni › Radio, keyer e audio…** (Nastavení › Transceiver, klíčovač a zvuk…) políčko **Beacon** (Maják) (ve výchozím stavu zapnuté) blokuje vysílání v úsecích majáků: 144,400–144,500, 432,400–432,490 a 1296,800–1296,994 MHz (skutečný kmitočet, i s transvertorem). Lze tam jít poslouchat a ověřit si kmitočet; při pokusu vysílat (makra, CW, hlas, TUNE) se objeví upozornění a transceiver nepřejde na vysílání.

### PTT a zpoždění

| PTT | Jak |
|---|---|
| cat | příkaz CAT transceiveru |
| dtr / rts | linka portu **Porta PTT** (Port PTT); prázdný = port CW, je-li CW na DTR/RTS (např. DTR = CW, RTS = PTT), jinak port CAT |
| vox | žádný příkaz z programu |

| Zpoždění | Výchozí | Co dělá |
|---|---|---|
| Ritardo PTT → CW (zpoždění PTT → CW) | 50 ms | prodleva mezi PTT a první značkou CW (transceiver a relé zesilovače) |
| Ritardo PTT → RTTY (zpoždění PTT → RTTY) | 150 ms | tón mark (AFSK) nebo PTT zapnuté na mark (FSK) před prvním znakem |
| Ritardo PTT → voce (zpoždění PTT → hlas) | 100 ms | v okně maker; počítá se ta část, kterou PTT ještě nečekalo |
| Coda del PTT (doběh PTT) | 30 ms | PTT zůstane zapnuté po skončení zprávy |

Zpoždění a doběh lze měnit pro každé pásmo zvlášť v **Tabella per banda…** (Tabulka podle pásem…); kde je předzesilovač na stožáru, zpoždění neklesne pod zvolené minimum.

**PTT nerozepnuto.** Vysokofrekvenční energie v kabelu USB nebo výpadek CAT během vysílání může nechat transceiver ve vysílání. Když program žádá o návrat na příjem a nedostane potvrzení, objeví se vedle kmitočtu červeně **«PTT nerozepnuto: zkontrolujte transceiver»** a příkaz se opakuje každou sekundu, dokud transceiver neodpoví; **Esc** to zkusí hned znovu. Nápis zmizí sám. Pokud se to stává často, dejte na kabely ferity.

**Nejdelší doba vysílání** (výchozí 120 sekund, kapitola 15): když zpráva nebo PTT ovládané programem zůstane na pásmu déle, vysílání se zastaví, včetně automatického CQ; 10 sekund předtím přijde upozornění. Čas se počítá znovu při každé zprávě a při každém znaku psaném přímo. Mikrofonu a klíče připojeného k transceiveru se to netýká.

**Hlídač.** Spolu s programem se spustí druhý proces YA-CONTEST, bez okna. Když program během vysílání spadne nebo je násilně ukončen, hlídač hned vrátí transceiver na příjem; když program zamrzne, udělá to po 5 sekundách. Při příjmu nedělá nic a zavře se s programem. Se sériovým portem a zcela zamrzlým programem může zasáhnout, až když program ukončíte ve Správci úloh. S IP-TRX-CTRL se o to stará server.

> ⚠ Upozornění: Tyto ochrany nebyly vyzkoušeny se skutečnými transceivery a nezmohou nic, když transceiver PC už neposlouchá: mějte po ruce vypínač transceiveru nebo zesilovače.

### TUNE

Tlačítko **TUNE** vysílá nosnou po dobu **TUNE (secondi)** (TUNE, sekundy; výchozí 5, od 1 do 60). Opětovné stisknutí TUNE nebo Esc zastaví. Během zprávy se TUNE nespustí; makro CW přes DTR/RTS stisknuté během TUNE odejde po jeho skončení.

| Druh provozu | Co vysílá |
|---|---|
| CW, SSB | transceiver přejde do CW se stisknutým klíčem; s klíčovačem audio souvislý tón o výšce CW tónu, transceiver zůstane v SSB |
| jen CW přes CAT | stálá nosná v RTTY, na mark, s PTT |
| RTTY | v AFSK jen tón mark; v FSK zapnuté PTT s linkou v klidu na mark |

Po skončení ladění se transceiver vrátí do předchozího druhu provozu.

### Zesilovače

Sekce **Amplificatore** (Zesilovač) okna transceiveru:

| Model | Připojení |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM řada S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, nebo síť |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, nebo síť |
| FlexRadio PowerGenius XL | síť |

Stav se zobrazí ve spodní liště: OPER/STBY/TX, pásmo, výkon, PSV, teplota a případná porucha (s ⚠, v poplachové barvě). **Klepnutí** na stav: OPER/STBY. **Ctrl+klepnutí**: reset poplachů. S **Banda automatica** (Automatické pásmo) zesilovač sleduje pásmo transceiveru, nikdy během vysílání. U SPE Expert otevře **pravé tlačítko** jeho panel.

**Pannello SPE Expert** (Panel SPE Expert; Impostazioni › Pannello SPE Expert…, Nastavení › Panel SPE Expert…): OPER, STBY, TUNE, anténa, vstup, výkon L/M/H, podsvícení displeje, vypnutí a měřidla: výkon, PSV antény a před ATU, napětí, proud, teploty. Při vysílání platí jen STBY a podsvícení; TUNE jen ve STBY. Pokud se na zesilovači účinek tlačítka neprojeví, program to oznámí a příkaz neopakuje: podívejte se na displej. U Taurusu 1.0K jsou jen OPER/STBY, podsvícení a měřidla. Vypíná se volbou **Pannello SPE Expert** (Panel SPE Expert) v oddílu Amplificatore (Zesilovač).

**Accendi…** (Zapnout…) zapne Expert z PC jen kabelem USB, po potvrzení. Ne po síti, ne přes RS-232, ne u Expertu 1K-FA ani u Taurusu 1.0K.

> ⚠ Upozornění: Zapnutí z PC nebylo nikdy vyzkoušeno na skutečném zesilovači.

> ⚠ Upozornění: Protokoly zesilovačů byly vyzkoušeny se simulátory postavenými podle oficiální dokumentace, ne na skutečném zesilovači. Podrobnosti v `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Pásma zesilovače

Zesilovač pracuje jen na **povolených** pásmech: těch, která model pokrývá, kromě těch, která vyloučíte v **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Nastavení › Transceiver, klíčovač a zvuk… › Zesilovač › Pásma vyloučená pro PA) (například 6 m bez antény nebo 60 m, pokud tam PA nechcete: u Italabu jdou 60 m přes filtr pro 40 m a je to vaše volba). Vyloučené je i pásmo, které nemá v **Tabella per banda…** (Tabulka podle pásem…) zaškrtnuto **ampli** (PA).

| Model | Pokrytá pásma |
|---|---|
| ACOM řada S, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, včetně 60 m |
| ACOM 2000A | 160–10 m, bez 60 a 6 m |
| PowerGenius XL | 160–6 m, bez 60 m |

Když transceiver přejde na nepovolené pásmo, platí volba **Fuori dalle bande ammesse** (Mimo povolená pásma):

- **STBY automatico** (Automatické STBY) (výchozí): PA přejde do STBY a vysílá se bez něj; žádný příkaz pásma pro to pásmo. Před každým vysíláním programu (CW, RTTY, hlas, CW klávesnice) program čeká, až PA STBY potvrdí: nepotvrdí-li ho do jedné sekundy, nevysílá. I na povoleném pásmu čeká až jednu sekundu, než PA pásmo potvrdí: nepotvrdí-li ho, přepne ho do STBY a vysílá jen s transceiverem.
- **Blocca la trasmissione del programma** (Blokovat vysílání programu): žádné PTT, dokud se nevrátíte na povolené pásmo.
- **Solo avviso** (Jen upozornění).

S volbou **Rimetti OPER** (Obnovit OPER) se PA po návratu na povolené pásmo sám vrátí do OPER, ale jen pokud STBY nastavil program, bez alarmů a poté, co PA potvrdí správné pásmo. Nikdy příkazy pásma, STBY ani OPER během vysílání. Změna pásma nebo STBY vyžádané během vysílání se provedou hned po návratu na příjem.

Pásma závodu zesilovač **nikdy neblokují**: mimo závod se pracuje i pro diplomy, včetně WARC a 60 m. S volbou **Avvisa quando la banda non è del contest aperto** (Upozornit, když pásmo nepatří do otevřeného závodu) se objeví jen upozornění.

> ⚠ Upozornění: Program kontroluje jen vysílání, která jdou přes něj. PTT nožním spínačem, VOX nebo klíč připojený k transceiveru a zesilovače, které samy sledují transceiver (CAT, BCD, Flex), kontrole unikají: program může PA jen přepnout do STBY. Po změně pásma počkejte, až uvidíte STBY, a teprve pak stiskněte PTT. Na spolehlivé blokování je potřeba hardware (například linka INHIBIT u KPA500 a KPA1500).

#### ACOM 2000A: nažhavení, vysoké napětí a «neodpovídá»

Po zapnutí se elektronky 2000A žhaví **2 a půl minuty** (manuál ACOM, odst. 4.1; méně, pokud ho znovu zapnete do minuty po vypnutí). Po tuto dobu zůstává zesilovač v STBY a vysílá se jen s transceiverem.

- Na spodní liště se objeví **RISCALDAMENTO 2:13** (NAŽHAVOVÁNÍ 2:13) s odpočtem. Odpočet začíná od zprávy zesilovače «zapnutí provedeno» nebo od zapínacího impulsu poslaného programem.
- **OPER zůstává zablokovaný**, dokud zesilovač nepotvrdí vysoké napětí: zpráva «HV ON», přechod do OPERATE nebo měření vysokého napětí nad 1000 V. Pokud odpočet dojde na nulu bez potvrzení, lišta ukáže **RISCALDAMENTO: attesa alta tensione** (NAŽHAVOVÁNÍ: čeká se na vysoké napětí) a OPER zůstane zablokovaný. Klik na OPER ukáže důvod.
- Pokud se program připojí k již zapnutému 2000A, vysoké napětí přijde během pár sekund z měření (dvojice «pl» ve standardních měřeních). Dokud nepřijde, lišta ukazuje **HV non confermata** (VN nepotvrzeno).
- Po vypnutí (příkazem nebo tlačítkem dálkového ovládání) se objeví **RAFFREDDAMENTO** (CHLAZENÍ) s uplynulými minutami: ventilátory běží, dokud se zesilovač sám nevypne.

**Amplificatore non risponde: è acceso?** (Zesilovač neodpovídá: je zapnutý?) Pokud zesilovač (ACOM S nebo 2000A) 5 sekund nic nepošle, objeví se toto upozornění. Pokud ho program umí zapnout (linky DTR/RTS, výchozí obě), má upozornění tlačítko **Accendi** (Zapnout): pošle impuls na linky DTR/RTS portu (3 sekundy pro 2000A, 1 pro S). Protokol 2000A nemá příkaz pro zapnutí: je potřeba kabel, který přivede DTR/RTS na zapínací vstup. Dokud zesilovač mlčí, i **klik na stav** zesilovače ho zapne místo přepnutí OPER/STBY. Po vypnutí příkazem se upozornění neobjeví, ale klik pro zapnutí zůstává.

**Chybové zprávy 2000A.** Zesilovač posílá chyby jako číslo (Exx) a parametr. Ani protokol, ani oficiální manuál neříkají, jakému textu které číslo odpovídá, proto lišta ukazuje «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Chyba Exx (parametr yy): zpráva je na displeji dálkového ovládání ACOM). Skutečný text je na displeji. Níže zprávy z tabulky 8-1 manuálu ACOM 2000A (červenec 2020), přeložené, s doporučenou nápravou. Varování V1–V4 (uberte buzení, buzení příliš vysoké, ztracená uživatelská data, varování baterie) už mají své jméno.

| Zpráva na displeji | Česky | Co dělat |
|---|---|---|
| ADC - OVERFLOW | převodník A/D mimo rozsah | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | porucha anténní řídicí jednotky | zkontrolujte kabel mezi konektorem INTERFACE a anténní jednotkou |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | anténní relé sepnuté (nebo rozepnuté), když by nemělo | CTR |
| ARC FAULT | výboj (oblouk) | zkuste znovu; zkontrolujte kabel, přepínač, anténu a uzemnění (uvolněné kontakty, izolace) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | automatická ochrana: buzení odebráno | buzení nebylo odebráno do 10 s od «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | porucha přepínače pásem | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | porucha nebo příliš nízké předpětí | SP5; CTR |
| CAT CONNECTION FAULT | porucha spojení CAT | zkontrolujte kabel CAT a nastavení CAT zesilovače i transceiveru |
| COVER INTERLOCK OPEN | bezpečnostní spínač krytu rozepnutý | zkontrolujte kryt; SP5 |
| DETECTED RF POWER AT WRONG TIME | VF ve špatnou chvíli | výkon indukovaný blízkým vysílačem? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | kmitočet buzení mimo rozsah | zkontrolujte kmitočet transceiveru; SP5 |
| DRIVE POWER TOO HIGH | buzení příliš vysoké | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | nadměrný proud stínicí mřížky / anody | RPA |
| FREQUENCY VIOLATION | nepovolený kmitočet | je potřeba povolení prodejce pro to pásmo (licence) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | výstupní vzduch přední / zadní elektronky příliš horký | volné přívody vzduchu (vzadu) a výstup (nad elektronkami); RPA |
| G1: EXCESSIVE GRID CURRENT | nadměrný proud řídicí mřížky | RPA |
| G2: CURRENT TOO HIGH | proud stínicí mřížky příliš vysoký | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | porucha obvodu stínicí mřížky | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | napětí stínicí mřížky příliš vysoké / nízké | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | proud / napětí žhavení mimo meze | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | žhavení zapnuté před začátkem čekací doby | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | vysoké napětí příliš vysoké / nízké | RETE |
| HV TOO LOW AT POWER ON | vysoké napětí při zapnutí příliš nízké | zkontrolujte zapojení transformátoru (manuál ACOM, odst. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | proud stínicí / řídicí mřížky / anody přítomen, když by měl být nulový | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | vstupní relé sepnuté, když by mělo být rozepnuté | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | porucha kondenzátoru LOAD / TUNE | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | uložená data ztracena: zkontrolujte baterii | manuál ACOM, odst. 8.2 |
| LOW BATTERY DATA IS IN DANGER | slabá baterie, data v ohrožení | manuál ACOM, odst. 8.2 |
| LOW AIRFLOW | nedostatečný průtok vzduchu | volné přívody vzduchu; RPA |
| LOW GAIN | nízký zisk | RPA; zkontrolujte kabel mezi výstupem transceiveru a vstupem zesilovače |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | konflikt mikroprocesoru / porucha QSK | SP5 (u QSK také CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | napětí motorů příliš vysoké / nízké | RETE (příliš nízké: zkontrolujte i transformátor) |
| REFLECTED POWER TOO HIGH | odražený výkon příliš vysoký | zkontrolujte kabel, přepínač, anténu a uzemnění; nalaďte anténu na minimální PSV nebo použijte tuner; zkuste jinou anténu; VF indukované blízkým vysílačem? |
| REMOVE AND REDUCE DRIVE POWER | uberte a snižte buzení | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | VF na anodě / mřížce, když by mělo být nulové | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | napětí stínicí mřížky přítomno před koncem čekání | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | vnitřní napájení mimo meze | RETE |

Zkratky: **SP5** = vypněte zesilovač na 5 minut a zkuste znovu; **RPA** = snižte buzení transceiveru a proveďte AUTO TUNE; **RETE** = zkontrolujte síťové napětí a zda odpovídá přepínači napětí; **CTR** = zkontrolujte řídicí kabel od transceiveru ke vstupu KEY-IN.


### Rotátory

Jeden až čtyři rotátory, v **Nastavení › Anténní rotátory…**. Rotátor nastavený v předchozích verzích se sám stane rotátorem 1. Bez rotátorů zůstává hlavní okno stejné jako dřív.

| Typ | Připojení |
|---|---|
| YA-ROT na tomto PC | příkazy UDP na portu 12000 a zpětně hlášená poloha na 12001 (v YA-ROT musí být zapnutý poslech «PstRotator») |
| YA-ROT server v síti | protokol rotctld: port 4533 pro první rotátor, 4534 pro druhý… |
| Vzdálená stanice (IP-TRX-CTRL) | rotátor 1–4 serveru, nebo všechny společně, stejným spojením jako transceiver (server 0.6.5 nebo novější) |
| Hamlib | model rotátoru v Hamlib a port |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | sériový port |
| PstRotator | příkazy UDP (výchozí 127.0.0.1:12000) |
| Formát N1MM | UDP, port 12040 |

**Pro každý rotátor**: název, barva (ručička a svazek na mapě), **obsluhovaná pásma** (nic nezaškrtnuto = všechna), šířka svazku, obousměrná anténa, korekce čtení, **posun** pro společné otáčení (180 = anténa namontovaná obráceně), elevace (pokud ji rotátor má). **Rampa** zajistí pomalý rozjezd a zastavení rotátoru: 50 % rychlosti, pak 75 %, pak 100 % a před cílem opačně, s volitelným počtem sekund pro každý úsek. Funguje s Yaesu GS-232B a s rotctld (YA-ROT server): ostatní ovladače nemají příkaz pro rychlost. Svazek slouží pro mapu, pro upozornění «mimo svazek» a pro automatické natáčení; od 50 MHz výše platí při otevřeném modulu VHF šířka podle pásma zapsaná v modulu.

**Panel.** Jeden řádek pod pruhem transceiveru: vlevo ovládaný rotátor (**Vše** = rotátory používaného pásma; při změně pásma se volba vrátí na Vše a žádná anténa se nepohne), stupně k ručnímu zadání (s elevací: `120/35`), **±°** (kroky po 1, 2, 5 a 10 stupních oběma směry: kliknutí po sobě se sčítají), **→ DX**, **LP** (dlouhá cesta), **⟲** a **⟳** (volné otáčení) a **STOP**; pak pole pro každý rotátor s růžicí, polohou, cílem a, je-li jich víc, s vlastními **→ DX** a **STOP**. Pokud používané pásmo žádný rotátor neobsluhuje, panel to oznámí. Vypíná se na kartě **Možnosti**. Při **volném otáčení** se anténa otáčí daným směrem, dokud nestisknete STOP, nebo až na konec dráhy či okraj zakázaného sektoru; je potřeba rotátor, který hlásí svou polohu. Od 50 MHz výše se vedle STOP objeví upozornění, když je napsaná stanice mimo svazek, nebo směr doporučený modulem VHF: **Natočit** tam natočí anténu. Je-li v možnostech zapnutý **Silný vítr** (ve výchozím stavu je vypnutý), program každou čtvrthodinu čte vítr z Open-Meteo a nad prahem navrhne natočit anténu po větru; sám s ní nepohne. Když se poslechová obchůzka modulu VHF zastaví, protože jste anténu natočili jinak, objeví se **Obchůzka pozastavena** s **Pokračovat** a **Zpět na …°**: anténa se pohne jen po klepnutí.

| Klávesa | Co dělá |
|---|---|
| Alt+L / Alt+Shift+L | natočí rotátory pásma ke stanici v poli značky / dlouhá cesta |
| Ctrl+Shift+B | **zastaví všechny rotátory** |

Po **STOP** program hlásí «zastaven», teprve když vidí, že anténa stojí. Pokud STOP nedorazí, opakuje ho dvě minuty a oznámí to; pokud se anténa po třech STOP stále otáčí, odpojte řídicí jednotku od napájení. EasyComm I nemá příkaz STOP.

**Zakázané sektory.** Zapisují se po jednom na řádek, ve stupních a ve směru hodinových ručiček, a chcete-li, i s názvem: `120-150 tetto del vicino`. Druhý interval na stejném řádku nebo název, ve kterém jsou dvě čísla spojená pomlčkou (`casa 12-14`), se odmítne. Dřívější způsob, bez názvů a se středníkem (`300-20; 90-110`), stále platí. Jsou vidět červeně na růžicích a na mapě (skrývají se na kartě **Možnosti**) a poslechová obchůzka přeskakuje zastávky, které do nich padnou. Rotátor do nich nejde, a pokud je ovládán přímo, zvolí cestu, která jimi neprochází; když taková není, nepohne se a program oznámí, který sektor tomu brání. S YA-ROT, PstRotator, formátem N1MM a vzdáleným serverem se kontroluje jen cíl, protože o cestě rozhodují samy.

**Bezpečnost.** Pokud rotátor dostal povel, ale poloha se 10 sekund nemění, nebo se otáčí déle než 120 sekund, program ho zastaví a upozorní (**Zablokovaný rotátor** a **Nejdelší otáčení**, 0 = kontrola vypnuta). Je potřeba rotátor, který hlásí svou polohu.

Po bezpečnostním zastavení automatické natáčení, Měsíc ani poslechová obchůzka tímto rotátorem už nepohnou, dokud ho poprvé neotočíte ručně; samotný STOP nestačí. Program to připomene: «Rotátor …: z bezpečnostních důvodů zastaven. Nejdřív ho zkuste natočit ručně».

Pokud se rotátor vůbec nerozběhne, příkaz se mohl ztratit: program ho dvakrát zopakuje s upozorněním a teprve pak rotátor zastaví. Celková doba do zastavení zůstává stejná.

> ⚠ Důležité: STOP a kontroly programu nenahrazují koncové spínače rotátoru.

**Automatické natáčení** (karta **Možnosti**): volí se zvlášť pro KV, pro 50 a 70 MHz a od 144 MHz výše, z možností **nikdy**, **jen když je mimo svazek** a **vždy**. Na KV je ve výchozím stavu **nikdy** a kdo ho měl dříve zapnuté, najde ho od 50 MHz výše. Když je lokátor stanice v poli značky známý (napsaný, z call history nebo z chatu KST), rotátor se po 1,2 sekundy bez psaní natočí jejím směrem; při rozdílech pod 3° se nehýbe. Když voláte CQ (RUN), nikdy se neotáčí sám, na žádném pásmu: objeví se «mimo svazek» s **Natočit** (na KV jen tehdy, je-li pro to pásmo automatické natáčení zapnuté). Když vysíláte, i s ručně sepnutým PTT, nespustí se. Po STOP nebo po ručním příkazu (stupně, **→ DX**, volné otáčení) se anténa kvůli té stanici už sama nerozjede, ani když opravíte její značku: panel napíše «… je na 45°: mimo svazek» s **Natočit** a automatické natáčení pokračuje až s další stanicí. Nespustí se ani pro stanici obnovenou ze spojení «K dokončení». Od 50 MHz výše zůstává bez lokátoru směr neznámý. V závodech přes Měsíc se nikdy neotáčí sám: tam je na panelu rotátorů tlačítko **Měsíc**. Jedním kliknutím anténa sleduje Měsíc v azimutu a, pokud ji rotátor má, v elevaci a posouvá se každé 2° (krok a minimální elevace jsou v možnostech); je-li Měsíc nízko, počká, až vystoupá. STOP nebo jakýkoli jiný příkaz rotátoru sledování vypne. Tlačítko se zobrazuje v závodech s EME nebo MOON v názvu, jako ARRL EME.

**Rozsah a přesah (overlap).** Začátek a konec rozsahu jsou ve výchozím stavu 0 a 360°. Některé rotátory se otáčejí přes celou otáčku, až do 450° (např. Yaesu G-450/G-800/G-1000 s GS-232, mnoho SPID): je-li **Konec rozsahu** nad 360, program volí **nejkratší cestu** z aktuální polohy. Je-li anténa na 400° (tj. 40° v přesahu) a požádáte o 30°, rotátor jde na 390° místo otočení o 370° zpět; z 350° směrem k 10° projde přes sever a zastaví na 370°. Platí pro GS-232, SPID, EasyComm a Hamlib (ověřte, že model přijímá více než 359°). **Přes sever (doraz na jihu)** je pro rotátory, které procházejí severem; jejich přesah je na jihu a zapisuje se do **Přesah na jihu** (SPID, EasyComm a Hamlib; GS-232 ne). Průvodce nastavením se ptá na dorazy, přesah a sektory každého rotátoru a má **Zkouška: otočit o 10°**, která se spustí jen klepnutím. YA-ROT, PstRotator a vzdálený server řídí rozsah samy.

### SO2R: zařízení OTRSP

YA-CONTEST ovládá přepínače SO2R protokolem **OTRSP** (Open Two Radio Switching Protocol od K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI a podobné. Nastavuje se v **Impostazioni › Radio, keyer e audio › SO2R** (Nastavení › Transceiver, klíčovač a zvuk › SO2R).

| Pole | Výchozí | Co dělá |
|---|---|---|
| Dispositivo (Zařízení) | žádné | OTRSP |
| Porta COM del dispositivo (Port COM zařízení) | | sériový port (i virtuální) přepínače |
| Velocità (Rychlost) | 9600 | 9600 8N1 podle protokolu |
| Cuffie (Sluchátka) | jen transceiver s fokusem | mono (RX1/RX2), stereo s transceiverem 1 vlevo (RX1S/RX2S), obrácené stereo (RX1R/RX2R) |
| Banda al dispositivo (Pásmo do zařízení) | vypnuto | při každé změně pásma pošle BAND1 a AUX1 s kódem BCD Yaesu (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), pro pomocné výstupy používané jako pásmový dekodér |

Co program dělá:

- Při startu se zeptá na jméno a firmware (**?NAME**, **?FW**) a ukáže je na liště; některá zařízení neodpovídají, a příkazy se přesto posílají. Pak pošle **TX1** a volbu sluchátek pro transceiver s fokusem.
- **Před každým vysíláním** programu (CW, RTTY, hlas, TUNE) přesune vysílací fokus na vysílající transceiver (TX1/TX2) a počká 20 ms na relé. **Nikdy během vysílání**: příkaz se odmítne.
- Sluchátka sledují transceiver s fokusem ve zvoleném režimu. Pokud zařízení neumí stereo nebo obrácené stereo, použije, co umí (pravidlo protokolu).
- Pokud zařízení žádá přerušení vysílání (událost **$AB**, například protože jste během PTT přepnuli transceiver na jeho panelu), program ho přeruší.
- PTT a CW mohou jít přes linky RTS (PTT) a DTR (CW) téhož portu: zvolte ten port pro PTT (rts) a pro CW (dtr) na kartě **Trasmissione** (Vysílání).

**Ruční zkouška**: tlačítko **Prova manuale…** (Ruční zkouška…) otevře panel s TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, výstupem AUX1 a dotazy «?» (ping), ?NAME, ?FW, ?TX a ?RX. Pod nimi je protokol toho, co prochází portem. Použije již zapnuté zařízení, nebo otevře port zvolený v okně.

> ⚠ Upozornění: Dnes YA-CONTEST ovládá **jen jeden transceiver**: fokus je vždy na transceiveru 1 a transceiver 2 lze vyzkoušet jen z ručního panelu. Pro úplné SO2R chybí druhý transceiver (CAT), druhý vstupní řádek, klávesy pro přepnutí fokusu a sterea (jako Ctrl+Alt v DXLogu) a střídavé CQ na obou transceiverech. Protokol byl vyzkoušen se simulovaným zařízením, ne se skutečným přepínačem.

## 11. Cluster a spoty

V **Impostazioni › Rete…** (Nastavení › Síť…), sekce **Cluster / RBN / skimmer**, zvolte uzel ze seznamu: 58 veřejných uzlů se skimmery CW/RTTY (soubor `data/clusters.csv`), nejprve servery RBN, pak italské uzly, evropské a zbytek světa. Vedle názvu je typ skimmeru. Nebo zvolte jednu ze dvou **indirizzi tuoi** (vašich adres, host:port). S **Connetti all'avvio** (Připojit při spuštění) se program připojí s vaší značkou; výchozí vypnuto. Pokud cluster 15 minut nic nepošle, program se sám znovu připojí a oznámí to ve spodní liště.

| Činnost | Doporučený uzel |
|---|---|
| Závody CW | blízký uzel se skimmerem CW |
| Závody RTTY | `telnet.reversebeacon.net:7000`, nebo cluster s povoleným RTTY (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

V závodě je tok RBN stovky spotů za minutu: lepší je blízký uzel s filtry na straně serveru. Příkazy filtrů jsou v `docs/CLUSTER.md`.

### Bandmapa

Panel **Bandmap e cluster** (Mapa pásma a cluster) ukazuje spoty z aktuálního pásma na jejich kmitočtu, bez omezení počtu (spot zmizí, až když vyprší, ve výchozím stavu po 30 minutách), na svislém pravítku jako v QARTestu:

- **pravítko vlevo** s kmitočty; **klik na pravítko**: transceiver přejde na ten kmitočet (tip pod myší ukazuje kam);
- **oranžová čára**: kmitočet transceiveru; mapa pásma ho sleduje;
- **značka «CQ»** s čárkovanou čarou (jen KV): kde jste volali; klepnutím se tam vrátíte v RUN, jako s Ctrl+Q;
- **bledá značka «nevolaná»**: stanice, kterou jste v S&P napsali a opustili dřív, než jste ji zavolali (kapitola 5). Do clusteru nejde;
- **kolečko myši**: posouvá pásmo; **Ctrl + kolečko** nebo tlačítka **+ / −** v titulku: zoom (volba se pamatuje);
- blízké popisky se nepřekrývají: posunou se o řádek níž, s čárkou, která ukazuje na skutečný kmitočet;
- ve všech automatických rozloženích je mapa pásma prvním sloupcem vlevo;
- **Ctrl+A**: zobrazí nebo skryje mapu pásma (ve velkém rozložení se sloupec zavře a deník se rozšíří);
- v **Impostazioni › Rete…** (Nastavení › Síť…), oddíl **Band map**: **pořadí** (kmitočty vzestupně nebo sestupně shora dolů) a **volná místa**: je-li políčko zaškrtnuté, části pásma vzdálené od každého spotu nejméně 500 Hz (CW, RTTY, digitální) nebo 3,5 kHz (SSB, AM, FM) se obarví zvolenou barvou (výchozí průhledná zelená, #3338B000); obě hodnoty se mění tamtéž. Počítají se jen z přijatých spotů: místo bez spotů nemusí být na pásmu skutečně volné. Na VKV a UHF se vynechávají segmenty majáků, vše, co je za koncem pásma (146 MHz na 2 m), a na fone spodní část pro CW a EME (pod 144,150). Od 50 MHz výše závisí na fone odstup na síle viděné ve spektru: 3 kHz od slabých hlasů, až 10 kHz od velmi silných. Když se automatické CQ spustí blízko volacího kmitočtu (např. 144,300), objeví se upozornění, ale CQ se přesto odešle. Ve stejném oddílu zvolíte, **jak dlouho spoty zůstanou**, od 5 do 240 minut: jedna doba pro ty, které píší lidé (cluster a chat), a druhá pro automatické (RBN a skimmer), výchozí 30 a 30. Stejná doba platí i pro panadapter. Je-li s RBN band map příliš plná, snižte tu druhou;

- barvy jako v N1MM: zeleně ti, kdo mají cenu aspoň dvou různých násobičů, červeně ti, kdo mají cenu jednoho, světle modře nové, šedě a přeškrtnutě duplicitní; bledě šedě (nepřeškrtnuté) stanice, se kterými vám podmínky nedovolí navázat spojení (ARRL DX z Itálie: kdo není W/VE). Zůstávají viditelné, počítají se jako obsazené kmitočty ve volných mezerách pro CQ a Ctrl+Nahoru/Dolů je přeskočí; stav se přepočítá podle deníku při každé změně, podle pásma a druhu provozu; Násobiče jsou zvýrazněné: značka na plném zeleném nebo červeném pozadí.
- **komentář spotu se počítá**: program v něm čte hodnoty výměny, které otevřený závod potřebuje, a podle nich určí, zda je spot násobič. Rozpozná reference IOTA («IOTA EU-123», «EU123», «EU-123 Isle of X»), lokátory («JN61FW»; se dvěma lokátory ve tvaru «IO91<ES>JN70» platí druhý, lokátor spotované stanice), zóny CQ («Z14», «zone 14», «CQZ 14») a ITU («ITU 28»), kódy seznamů závodu (provincie, státy USA, provincie VE, sekce…), pokud je v komentáři jen jeden nebo je tam klíčové slovo («PROV NA», «STATE IN», «DOK P03»). Běžná slova podobná kódům (IN, OR, ME, NA, TO…) platí jen po klíčovém slově. Co spot řekl, zůstává pro stanici známé, i když později přijde spot bez komentáře (např. z RBN); pokud komentář nic neříká, platí deník, call history, země (IOTA) a známé lokátory;
- v závodech IOTA je vedle značky přečtená reference; pokud je násobič už navázán v druhu provozu spotu, ale na stejném pásmu chybí v druhém druhu provozu, zobrazí se **→SSB** (nebo **→CW**) a při příchodu spotu krátká zpráva dole («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Platí pro všechny závody, jejichž násobiče se počítají podle druhu provozu;
- spoty z pásem mimo závod se nepřijímají; spoty druhů provozu mimo závod se nezobrazují (druh provozu je ten uvedený ve spotu, jinak se odvodí z kmitočtu);
- **jen jedno místo**: od každé stanice zůstává jen poslední spot na pásmo a druh provozu; jsou-li dva spoty do 1 kHz od sebe, platí přesnější kmitočet. Nejisté spoty («možná …») nemají plné pozadí násobičů;
- **klepnutí** na spot: QSY, značka do pole a přechod do S&P, jako N1MM. Transceiver převezme i **druh provozu spotu**, pokud ho spot uvádí, pokud má závod jediný druh provozu nebo pokud je kmitočet v jednoznačné části pásma (20 m: CW do 14070, SSB od 14112; 144, 432 a 1296 MHz: CW pod ,150, SSB odtud výš), a jen když ho závod připouští; v nejednoznačných částech se druh provozu nemění;
- **split a RIT** se vypnou, když přejdete na spot, napíšete kmitočet nebo změníte pásmo; při otáčení VFO zůstanou. Když komentář říká, kde stanice poslouchá («UP 2», «DN 1», «QSX 14205»), spot to ukáže a **druhé klepnutí na tentýž spot zapne split** na ten kmitočet. «UP» bez čísla znamená 1 kHz v CW a digitálních druzích provozu, 5 kHz na fone;
- **Ctrl+↑ / Ctrl+↓**: předchozí nebo další spot na pásmu; duplicitní spoty, spoty «možná …» a spoty skryté filtry se přeskočí;
- **pravé tlačítko** na spotu: odebrat ho, nebo **… è di…** (… je z…) pro přiřazení správné země stanici (kapitola 5);
- **během vysílání** (zpráva CW, RTTY nebo hlasová, CW klávesnice, sepnuté PTT nebo transceiver hlásí TX, i při PTT z mikrofonu nebo nožním spínačem) klik na spoty a na pravítko, Ctrl+↑/↓, klik na štítky a na spektrum panadapteru a QSY vyžádané modulem VHF **nepřeladí transceiver**: objeví se jen upozornění «In trasmissione: QSY bloccato» (Při vysílání: QSY zablokováno). Nepozorný klik tak nezmění kmitočet (ani pásmo zesilovače či pásmového dekodéru), zatímco jde ven VF. Zastaví se i poslechová obchůzka a automatické natáčení. Pokud se transceiver jeví jako stále vysílající, vypněte **Trasmissione letta dalla radio** (Vysílání zjištěné z transceiveru) (kapitola 15).

**Filtry.** Tlačítko **Filtri** (Filtry) v titulku band map otevře nabídku; volby se pamatují od jednoho spuštění k dalšímu a platí i pro štítky panadapteru (i panadapteru v modulu VHF) a pro Ctrl+↑/↓:

- **Zobrazovat udělané stanice na jejich kmitočtu**: stanice udělané v S&P zůstávají na band map tam, kde jste je udělali, po dobu zvolenou v **Ponechat udělané stanice po dobu** (výchozí 1 hodina). Pokud je spot z clusteru uvádí jinde, hned se přesunou. QSO udělaná v režimu Run se neoznačují: tam je kmitočet váš;
- **Označovat hlasy viděné na panadapteru (SSB?)**: viz panadapter;
- **Hlasy tam, kde je už navázaná stanice: šedě («možná…») a přeskočené pomocí Ctrl+Nahoru/Dolů**: ve výchozím stavu zapnuto;
- **Zahazovat spoty FT8 a FT4**: ve výchozím stavu zapnuto, odstraní spoty, které FT8 skimmery některých clusterů posílají po desítkách na stejném kmitočtu. Poznají se podle druhu provozu, komentáře nebo kmitočtu. Neplatí, pokud pracujete provozem FT8 nebo FT4 nebo v čistě digitálním závodě;
- **Nascondi i doppi** (Skrýt duplicitní);
- **Nascondi i già collegati (banda e modo)** (Skrýt již navázané (pásmo a druh provozu)): i stanice, které by pravidla dovolila navázat znovu;
- **Solo moltiplicatori** (Jen násobiče);
- **Skrýt nad 800 km (od 50 MHz výše)**: ve výchozím stavu vypnuto; kilometry se mění v **Nastavení › Síť…**. Kdo nemá známý lokátor, zůstává vidět, stejně jako ten, kdo vám napsal v chatu nebo s vámi má sked;
- **Jen jedno místo na stanici, pásmo a druh provozu; přeskočit spoty «možná…»**: ve výchozím stavu zapnuto;
- **Při přechodu na spot přepnout transceiver do jeho druhu provozu (CW, SSB, RTTY)**: ve výchozím stavu zapnuto;
- **Při změně stanice vypnout split a RIT a nabídnout split spotů «UP»**: ve výchozím stavu zapnuto;
- **Skimmer: i stanice ve spojení**: zda ukazovat i stanice, které skimmer na tomto PC slyší odpovídat jiné, aniž by volaly CQ. Volí se zvlášť **na KV** (výchozí vypnuto) a **od 50 MHz výše** (výchozí zapnuto);
- **Punti minimi** (Minimum bodů): jen spoty, které by měly hodnotu alespoň tolika bodů (stanice, se kterými nelze navázat spojení, zmizí);
- **zdroje**: spoty z clusteru, RBN a skimmery z clusteru, skimmer tohoto PC, chat ON4KST (jen panadapter);
- **Mostra tutto** (Zobrazit vše) zruší filtry.
- **Upozornit, když mě někdo spotne**: upozornění, když se vaše značka objeví v clusteru, zatímco voláte CQ, a zvlášť pokud je kmitočet nebo značka špatně. Výchozí stav je zapnuto. Pokud propozice vaší kategorie cluster zakazují, nepoužívejte ho.

Se zapnutým filtrem je tlačítko tučné a říká, kolik spotů skrývá, např. «Filtri (12)». Šedé stanice, se kterými nelze navázat spojení, zůstanou viditelné, dokud je filtr neodstraní. Skryté spoty se **přesto počítají** jako obsazené kmitočty ve volných místech pro CQ: skrytý duplicitní spot nezpůsobí, že se objeví volné místo tam, kde je někdo na pásmu.

Bez clusteru panel hlásí «Cluster non collegato: Impostazioni › Rete.» (Cluster nepřipojen: Nastavení › Síť.).

**Odeslání spotu.** Makro `{SPOT}` (výchozí CW F10) odešle `DX frequenza nominativo` pro značku v poli. **Alt+F3** udělá totéž; s prázdným polem odešle poslední spojení navázané zde, s **jeho** kmitočtem, není-li starší než 10 minut. **Ctrl+Alt+F3** ohlásí vás samotné: v závodech, o kterých program ví, že je to v nich zakázané, se nejdřív zeptá (**Manda lo stesso** (Přesto odeslat) nebo **Annulla (Esc)** (Zrušit (Esc))); v ostatních si propozice ověřte sami.

### Otevření pásem (ze spotů)

**Zobrazení › Otevření pásem (ze spotů)…** ukazuje pro každé KV pásmo tohoto pracoviště a kontinent, kolik různých stanic bylo slyšet z vašeho kontinentu za posledních 10 minut, a průběh za poslední 3 hodiny. S aspoň 5 stanicemi je pásmo zvýrazněné: je otevřené. Klepnutí na pásmo na něj přeladí transceiver. Je potřeba připojený cluster, nejlépe s RBN.

### Kde mě slyší (RBN)

**Zobrazení › Kde mě slyší (RBN)…** ukazuje, které skimmery slyší vaše CQ: pro každé pásmo tohoto pracoviště a kontinent, kolik jich bylo za posledních 15 minut, medián síly signálu a průběh za poslední 3 hodiny. Níže je seznam skimmerů od nejsilnějšího. Pomáhá zvolit pásmo a anténu nebo posoudit, zda se vyplatí změnit kmitočet. Skimmery slyší jen CW a RTTY a je potřeba uzel clusteru, který posílá spoty RBN.

## 12. Provoz více operátorů

Více kopií YA-CONTEST v síti sdílí deník, s blokováním vysílání (interlock). Nastavuje se v **Impostazioni › Rete…** (Nastavení › Síť…), sekce **Multi-operatore (più PC in rete)** (Více operátorů, více PC v síti).

1. Všechna pracoviště otevřou stejný závod.
2. Na jednom pracovišti: **Collega più postazioni** (Propojit pracoviště) zapnuto, **Questa postazione** (Toto pracoviště) = principale (hlavní).
3. Na ostatních: secondaria (vedlejší), s **Indirizzo della principale** (Adresa hlavního; např. 192.168.1.10).
4. **Nome della postazione** (Název pracoviště) na každém jiný (např. RUN1, MULT; prázdný = název PC). Mají-li dvě PC stejný název, druhé se odmítne se zprávou, že ho máte změnit.
5. Stejný **Porta TCP** (Port TCP; výchozí 12070). **Parola segreta** (Tajné heslo) vytvoří hlavní pracoviště samo: na ostatních se nepíše.
6. **Trasmettitore** (Vysílač): 1 (run) nebo 2 (mult / TX2).

**Vstup PC do sítě.** Vedlejší pracoviště poprvé žádá o vstup: nahoře se na obou PC objeví stejný 6místný kód. Pokud souhlasí, stiskněte na hlavním **Accetta** (Přijmout). PC dostane heslo a zůstane mezi **PC di fiducia** (Důvěryhodná PC) (**Impostazioni › Rete…**, Nastavení › Síť…): příště už vstoupí samo. Po **Rifiuta** (Odmítnout) to PC dál nenaléhá: **Chiedi di nuovo** (Požádat znovu) to zkusí znovu.

Pokud se důvěryhodné PC hlásí s jiným klíčem, síť se zastaví a zeptá se: **È lo stesso PC** (Je to totéž PC) jen tehdy, když jste ho přeinstalovali nebo na něj dali starší verzi. **Togli** (Odebrat) na hlavním pracovišti vyřadí PC a změní heslo; ostatní dostanou nové sama.

PC se starší verzí o vstup požádat neumí: aktualizujte ho, nebo na něj heslo zkopírujte ručně (**Mostra** (Zobrazit) nebo **Copia** (Kopírovat) na hlavním). Aktualizujte všechna PC najednou, nikdy během závodu.

Spojení i QTC z každého pracoviště přicházejí do deníku ostatních; úpravy a smazání také. Již zaplněný deník se přenese při první synchronizaci. Stav propojení se zobrazuje ve spodní liště. Vedle deníku je soubor `.multiop.json` se stavem sdílení. V závodech s pořadovým číslem se číslo **rezervuje u hlavního pracoviště**, když vysíláte soutěžní kód (na fone když přejdete ze značky na kód): právě to se zapíše do deníku, a dokud síť funguje, dva operátoři nikdy nevyšlou stejné. Když se spojení nedokončí, zůstane číslo mezerou v řadě. Pokud hlavní pracoviště neodpovídá, upozornění oznámí, že se používá počítadlo daného PC.

**Jiný deník.** Má-li deník vedlejšího pracoviště jinou značku (i když je prázdný), nebo spojení vzdálená více než 3 hodiny od těch v síti, nevyměňují se žádná spojení, dokud nezvolíte: **Log nuovo vuoto** (Nový prázdný deník) (naplní se spojeními ze sítě; ten současný zůstane v archivu), **Unisci** (Sloučit) (z obou deníků bude jeden, pro všechny) nebo **Annulla** (Zrušit) (pracoviště zůstane odpojené; **Collega** (Připojit) v pruhu nahoře to zkusí znovu). Zkušební deník vytvořený krátce před závodem může vypadat stejně: zkontrolujte to sami.

**Čas PC.** Když se hodiny některého pracoviště a hlavního liší o více než 2 sekundy, objeví se upozornění. Hodiny se nemění: synchronizujte je v operačním systému.

**CLEARLOG a mazání.** V síti je deník jen jeden. **CLEARLOG** lze zadat jen z hlavního pracoviště a vyprázdní deník všech, poté co vytvoří jeho kopii (kapitola 16). I spojení smazané klávesou Delete zmizí u všech: navázalo-li ho jiné pracoviště, dotaz řekne které.

### Pracoviště v síti a zprávy (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (Zobrazení › Pracoviště v síti a zprávy…) (**Alt+J** nebo **Alt+I**, které ho i zavřou) otevře okno, které ukazuje, co které pracoviště dělá: operátor, pásmo, kmitočet, druh provozu, RUN nebo S&P, počet spojení, poslední spojení a pásma, která může používat (sloupec **Sue bande** (Jeho pásma)). Váš řádek je zvýrazněný; žlutý bod má ten, kdo vysílá. Pokud jiné pracoviště zvolilo pásma, která jsou i vaše, oznámí to pruh nahoře: **Va bene così** (V pořádku) ho odstraní. Nic neblokuje.

- **Zprávy.** Pište dole a stiskněte **Enter**: kurzor se vrátí do značky. **Alt+G** přejde rovnou k psaní. V **A:** (Komu) zvolíte **tutti** (všichni), nebo jediné pracoviště, i klepnutím na jeho řádek. Hvězdička označuje zprávy psané jen vám.
- **Passa nominativo** (Předat značku) pošle zvolenému pracovišti značku z pole, kmitočet a druh provozu. Příjemce najde tlačítko **Vai a …** (Jít na …) a spot ve své band map.
- Když přijde zpráva, okno se zobrazí samo a kurzor zůstane ve značce. Pokud zrušíte **Compare da sola quando arriva un messaggio** (Zobrazí se sám, když přijde zpráva), při zavřeném okně se zpráva čte ve spodní liště.

Zprávy zůstávají, dokud je program otevřený.

### Když se hlavní pracoviště zastaví

Pokud hlavní pracoviště odpovídá, ale PC nepustí dovnitř, pruh ukáže «Nepřipojeno» a důvod: tajné heslo, hodiny, už použitý název, jiný závod. V tom případě se **Diventa principale** (Stát se hlavním) neobjeví: hlavní pracoviště by pak byla dvě.

Po 5 sekundách bez odpovědi se na vedlejších pracovištích objeví nahoře pruh «Síť vypadla v …». Každý zapisuje dál na svém PC.

1. Na **jediném PC** stiskněte **Diventa principale** (Stát se hlavním) a potvrďte: od té chvíle přiděluje pořadová čísla a povolení k vysílání ono.
2. Ostatní pracoviště ve stejné místní síti se k němu připojí sama a spojení se sloučí, bez duplicit. S VPN, nebo když firewall blokuje oznámení (UDP, stejné číslo jako port TCP), změňte ručně **Indirizzo della principale** (Adresa hlavního) v **Impostazioni › Rete…** (Nastavení › Síť…).
3. Když se původní hlavní pracoviště vrátí, zeptá se, co má dělat: **Diventa secondaria** (Stát se vedlejším), nebo **Resta principale** (Zůstat hlavním).

Pořadová čísla, která během výpadku sítě odeslala dvě pracoviště, se ohlásí (**Vedi** (Zobrazit) ukáže seznam), ale nikdy se nemění: protistanice přijaly právě je. Pruh o výpadku sítě se vypíná v **Impostazioni › Rete… › Rete caduta** (Nastavení › Síť… › Výpadek sítě).

### Pravidla vysílání

Jsou-li **Regole di trasmissione** (Pravidla vysílání) nastavena na «Automatica (dal contest e dalla categoria)» (automaticky, podle závodu a kategorie), pravidla vycházejí z propozic otevřeného závodu a z kategorie (kapitola 4):

| Kategorie | Závod | Pravidla |
|---|---|---|
| single-op | všechny | jeden signál najednou; změny pásma jen tehdy, když je kategorie omezuje (např. EUHFC: 10 změn pásma a druhu provozu za hodinu) |
| MULTI-OP, LIMITED nebo UNLIMITED | všechny | jeden signál na pásmo |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | dva signály na různých pásmech, nejvýše 8 změn pásma za hodinu na vysílač |
| MULTI-OP, TWO | ARRL DX | jako výše, se 6 změnami za hodinu |
| MULTI-OP, TWO | IARU HF | dva signály na různých pásmech |
| MULTI-OP, ONE | CQ WW CW a SSB, All Asian, ARI DX, Russian DX, SAC | run a navíc stanice mult na jiném pásmu, jen nové násobiče; 10 minut na pásmo |
| MULTI-OP, ONE | CQ WW RTTY | run a navíc stanice mult na jiném pásmu, jen nové násobiče; nejvýše 8 změn pásma za hodinu na vysílač |
| MULTI-OP | WAE | run a navíc stanice mult na jiných pásmech, jen nové násobiče; 10 minut na pásmo jen pro run |
| MULTI-OP, ONE | CQ WPX, ARRL DX | jeden signál najednou, nejvýše 10 změn pásma za hodinu |
| MULTI-OP, ONE | IARU HF | jeden signál najednou, 10 minut na pásmo |
| MULTI-OP, ONE | WW Digi | jeden signál najednou, nejvýše 8 změn pásma za hodinu |
| MULTI-OP, ONE | ARRL 10 m | jeden signál najednou |

Ostatní závody se řídí svou definicí. Okno ukazuje, které pravidlo platí pro otevřený závod. Ostatní položky seznamu vynutí určitá pravidla.

Před každým vysíláním (makro, hlas, TUNE, CW klávesnice) pracoviště žádá o povolení; pokud to pravidla nedovolí, vysílání nezačne a spodní lišta řekne proč. Stanice mult vysílá jen tehdy, je-li aktuální značka nový násobič, tam kde to pravidlo vyžaduje.

**TX ZAKÁZÁNO.** Když pravidlo nedovoluje vysílat, bliká nad deníkem červený rámeček se žlutým nápisem **TX ZAKÁZÁNO**, důvodem a zbývajícím časem: «20 m volno v 18:32 · zbývá 4:10», «změny vyčerpány: volno v …», «stanice mult: jen nové násobiče», «je to pásmo stanice run», nebo které pracoviště právě vysílá. CW, RTTY, digitální druhy provozu, hlasové zprávy a TUNE jsou blokované, i když síť vypadne; **mikrofon ne**: na fone rozhodujete vy. Spojení navázané v době, kdy to pravidlo zakazovalo, zůstane v deníku a zařadí se mezi ta ke kontrole (kapitola 5). Rámeček se vypíná v **Impostazioni › Rete… › TX VIETATO** (Nastavení › Síť… › TX ZAKÁZÁNO); blokování zůstává.

**Jeden operátor, dvě PC a dva transceivery.** Zpráva patřící ke spojení zastaví CQ druhého transceiveru, i automatické; znovu ho spustíte klávesou F1. Pokud druhý transceiver právě vysílá zprávu ke spojení, vaše počká a odejde sama, jakmile skončí, nejvýše 30 sekund; **Esc** ji zruší. Signál druhého transceiveru zde nevyvolá **TX ZAKÁZÁNO**.

**Více operátorů na stejném pásmu.** Spojení má přednost před CQ. Když má jiné pracoviště právě spojení, vaše automatické CQ se zastaví, řádek vysílání řekne, na koho se čeká («CQ: čekám, POSTO2 má spojení s DL1ABC»), a pak pokračuje samo. Spojení druhého pracoviště platí, dokud má značku v poli, a ještě 45 sekund od jeho posledního vysílání. F1 stisknuté ručně, bez automatického CQ, odejde hned. Vypíná se v **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Nastavení › Síť… › Automatické CQ a spojení ostatních).

**Kdo spojení navázal.** Napište **RUN** nebo **MULT** do pole značky, chcete-li určit, zda je toto PC vysílač 1 nebo 2. I s jediným PC platí pro následující spojení, má-li kategorie dva signály. Číslo jde do posledního sloupce Cabrilla a opravuje se v okně **Modifica QSO** (Úprava spojení).

> ⚠ Upozornění: Pravidla pocházejí z definic závodů a propozice se rok od roku mění: před závodem je zkontrolujte. Provoz více operátorů byl vyzkoušen jen simulovanými zkouškami, ne se dvěma skutečnými PC v síti: před závodem si ho vyzkoušejte.

### IAC ve skupině: více operátorů, každý se svou značkou

V IAC používá každou značku jen její držitel. Skupina může pracovat s jediným deníkem, z jednoho PC nebo z více PC v síti: každý operátor má své duplicity, své bonusy, své body a své soubory EDI. Se značkou sekce (IQ) zůstává deník společný, s operátory v poli operátorů.

**Operátoři.** V **Impostazioni › Operatori, ognuno col suo nominativo…** (Nastavení › Operátoři, každý se svou značkou…) stiskněte **Aggiungi un operatore** (Přidat operátora) a napište značku, lokátor, watty, jméno, e-mail, PClub (kód sekce ARI, 3 znaky) a podle potřeby podkategorii. Prázdný lokátor a watty jsou ty od držitele deníku. Nahoře jsou pravidla, která je třeba znát, než začnete. Když opravíte značku, i značku držitele, změní se v už navázaných spojeních i v položkách k dokončení, zde i na ostatních připojených pracovištích; kdo tam s touto značkou právě pracuje, převezme správnou. Nový deník začíná držitel.

**Změna operátora.** Klepněte na značku vedle **Operatore:** (Operátor:) pod poli a zvolte, kdo teď vysílá; nebo napište **OPON** a Enter. Od té chvíle jsou značka, lokátor a výkon ve zprávách, spojeních i skóre jeho. Sloupec **Operatore** (Operátor) v deníku říká, čí které spojení je. Po novém otevření deníku se pokračuje s tím, kdo vysílal naposledy.

**Více PC v síti.** Každé spojení zůstává tomu, kdo ho navázal. Ale **údaje operátorů se po síti nepřenášejí**: značku, lokátor a ostatní je třeba napsat na každém PC. Přenáší se jen oprava značky, na PC, která jsou v tu chvíli připojená: na PC, které bylo odpojené, ji opravte i tam. Když přijde spojení operátora, který tam není, objeví se v řádku **Operatore** (Operátor) **⚠ ZNAČKA: k doplnění**: klepněte, zkontrolujte značku a lokátor, pak **OK**. Jeho spojení se ostatním nepočítají; dokud je lokátor prázdný, počítají se km od lokátoru držitele. Je-li místo značky «?», napište, kdo ta spojení navázal.

**Kopírování z předchozího deníku.** Připraví seznam, **nezapisuje spojení**: propozice chtějí, aby každý operátor opravdu navázal své.

- Seznam ukazuje stanice, které na tom pásmu a v tom kole navázal předchozí operátor nebo jiný, kterého zvolíte.
- Klepnutí na stanici, nebo **Alt+D** pro první, vloží do polí značku a lokátor k potvrzení. Kmitočet se nemění a nic se nevysílá.
- Zavolejte stanici a navažte spojení: do deníku se zapíše klávesou Enter, se svým reportem a svým časem. Pak stanice ze seznamu zmizí.

**Jeden EDI na operátora a na pásmo.** **File › Prepara i log EDI per l'invio…** (Soubor › Připravit deníky EDI k odeslání…) je zapíše všechny najednou; pomocí **File di:** (Soubory od:) zvolíte, čí kontrolu chcete vidět. Každý odesílá své. Podkategorie (NEWBIE, PORTATILE) jde do poznámek souboru. Když importujete soubor EDI, Cabrillo nebo ADIF operátora, který v deníku není, přidá se do skupiny se svými spojeními; oznámí to souhrn před importem. Potom zkontrolujte jeho údaje mezi operátory.

**Co odchází a pod jakou značkou.** Spojení odchází jen pod značkou toho, kdo ho navázal. Kde služba vede jedinou značku, ostatní spojení zůstanou stranou a upozornění řekne, kolik jich je.

| Výstup | Spojení, která odejdou | Značka |
|---|---|---|
| LoTW, a QRZ z okna odesílání | spojení toho, kdo teď vysílá; pro ostatní změňte operátora a zopakujte | kdo vysílá, se svou Station Location a svým klíčem QRZ |
| QRZ během provozu | spojení držitele | držitel |
| Club Log | spojení jediného operátora | značka zapsaná v **Nominativo del log** (Značka deníku); je-li prázdná, držitel |
| QLog, ADIF, CSV, štítky QSL | všechna | každý svou |
| Cesty odesílání UDP | všechna; má-li cesta **nominativo di stazione** (značka stanice), jen její | každý svou |
| Cabrillo a souhrn | spojení toho, kdo teď vysílá | kdo vysílá |
| EDI | všechna, jeden soubor na operátora a na pásmo | každý svou |
| Online skóre | skóre toho, kdo teď vysílá | kdo vysílá |
| Kopie do staničního deníku | spojení se značkou toho deníku | značka staničního deníku |

> ℹ Poznámka: Upozornění se objeví, když má vaše značka /QRP, /P nebo /M, nebo když jste ve skupině v CW či digitálním provozu: propozice je zakazují, program neblokuje. Nikdy nesmějí dva operátoři vysílat zároveň. Řádek **Operatore** (Operátor) se vypíná pomocí **Operatori in gruppo** (Operátoři ve skupině) (kapitola 15).

## 13. Síť: Club Log, QRZ, QLog, online skóre, WSJT-X

Vše v **Impostazioni › Rete…** (Nastavení › Síť…); po OK se spojení znovu navážou.

### Ostatní programy (UDP)

**Messaggi UDP come N1MM** (UDP zprávy jako N1MM) (na 127.0.0.1:12060): RadioInfo a spoty, pro programy jako HamContestMap, rotátory, statistiky a **síťové pásmové dekodéry**. QSO odcházejí odesílacími cestami. Více cílů se odděluje mezerou, např. `127.0.0.1:12060 192.168.1.255:12060` (druhý je broadcast domácí sítě).

**RadioInfo** se posílá **hned** při každé změně pásma, druhu provozu, vysílání (začátek a konec TX), splitu nebo kmitočtu TX, Run/S&P a když se kmitočet posune o víc než práh **RadioInfo subito oltre (Hz)** (RadioInfo ihned nad (Hz)) (výchozí 1000 Hz; malé posuny se sčítají). Husté změny, jako rychle točené VFO, se sdružují: nejvýše 5 paketů za sekundu a vždy odejde poslední stav. Bez změn se posílá i tak každých 10 sekund, jako N1MM. Paket má pole podle dokumentace N1MM: `Freq` a `TXFreq` v **desítkách Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` a `FocusRadioNr` (dnes 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (operátor ve službě), `FunctionKeyCaption` (naposledy použitá klávesa F), `RadioName` a `IsConnected` (transceiver připojený přes CAT).

**Síťové pásmové dekodéry.** Pásmové dekodéry, které čtou RadioInfo z N1MM, jako **StationLink 8** a **GhostBD** od HRS (Ham Radio Server), přepínají antény a filtry podle `Freq` a `RadioNr`: přidejte do cíle adresu pásmového dekodéru (nebo broadcast sítě) s portem, na kterém poslouchá, obvykle 12060. Ve StationLinku je měřítko «Hz per unit = 10». S okamžitým odesíláním dekodér přepne chvilku po změně pásma, ne až za 10 sekund.

**Vie d'invio dei QSO** (Odesílací cesty QSO): každé zapsané QSO odchází po všech zapnutých cestách, kolika chcete, každá s vlastním formátem, adresou a portem (více cílů oddělených «;»):

| Formát | Pro | Poznámky |
|---|---|---|
| N1MM (XML) | HamConnect od HamAward (127.0.0.1:12060), N1MM a programy, které ho čtou | také opravy a mazání QSO |
| WSJT-X ADIF | staniční deníky, které přijímají QSO z WSJT-X (např. Log4OM na 2237), další instance deníku | jako zpráva «Logged ADIF» z WSJT-X |
| ADIF | deníky, které přijímají QSO v ADIF přes UDP | čistý text ADIF |

**nominativo di stazione** (značka stanice) dané cesty nahradí na té cestě vaši: slouží pro Award na HamAward, který chce značku speciální stanice. Ve skupině v IAC naopak cesta posílá jen spojení s touto značkou (kapitola 12). Ve výchozím stavu jsou dvě cesty: HamConnect/N1MM a staniční deník na 2237 (vypnutá).

> ⚠ Upozornění: Neposílejte cestu na stejný port, na kterém YA-CONTEST přijímá z WSJT-X: dva programy na stejném počítači nemohou poslouchat stejný port (kromě multicastu). Vlastní QSO YA-CONTEST, která se vrátí, se tak jako tak ignorují.

**WSJT-X / JTDX / MSHV / NBMODES** (výchozí vypnuto, port 2237): dekódování se objevují v Testo ricevuto (Přijatý text), spojení uložená ve WSJT-X se sama zapíší do deníku («Registrato da …», «Zapsáno z …»), s dekódovaným lokátorem, pokud ho soutěžní kód neobsahuje; stejné spojení přijaté dvakrát se zahodí. Druh provozu se řídí WSJT-X jen tehdy, je-li transceiver v DATA nebo není-li CAT; v CW, SSB a FM zůstává ten z transceiveru. V závodech bez fone se jím řídí i v SSB. Bez CAT určuje pásmo WSJT-X: 28,074 MHz je 10 metrů, nebo 144 MHz, je-li v **Tabella per banda…** (Tabulka podle pásem…) takový transvertor a závod je jen na VKV. Pokud závod daný druh provozu nepřipouští, spojení se do deníku nezapíše: zůstane v deníku WSJT-X a zpráva to oznámí. Pokud port už používá jiný program (JTAlert, GridTracker, jiný deník), použijte **Indirizzo multicast** (Adresa multicast) 224.0.0.1, stejnou ve WSJT-X (Settings › Reporting › UDP Server): tak přijímají všichni. Berou se jen programy, které běží na tomto PC; je-li váš WSJT-X na jiném počítači, zapněte **Da un altro PC** (Z jiného PC).

### Online skóre

Online skóre zveřejňuje vaše deklarované skóre na tabulích v reálném čase, zatímco závod probíhá. **Ve výchozím stavu je vypnuté**: YA-CONTEST nic neposílá, dokud ho nezapnete.

**Jak ho zapnout.** Dvěma způsoby, podle volby:

- jen pro jeden závod: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Nastavení › Údaje a kategorie tohoto závodu… › Odesílat skóre), nebo **Impostazioni › Rete… › Questo contest** (Nastavení › Síť… › Tento závod);
- pro všechny závody: **Impostazioni › Rete… › Tutti i contest** (Nastavení › Síť… › Všechny závody).

Nové závody začínají vždy vypnuté, pokud jste nezvolili **Tutti i contest** (Všechny závody).

**Co se posílá a komu.** Každých **n minut** (výchozí 5, od 2 do 60) odchází zpráva XML `<dynamicresults>`, ve stejném formátu jako u N1MM, Win-Test, DXLog a QARTest. Obsahuje:

- značku, operátory (jen značky) a klub;
- kategorii závodu: operátor, asistence (ASSISTED nebo NON-ASSISTED), pásma, výkon, druh provozu, vysílače, stanice, čas a overlay;
- zónu CQ a ITU, sekci nebo provincii, prefix DXCC a lokátor;
- pro každé pásmo spojení, body a násobiče; pak součty a skóre.

Deník se neposílá: žádné navázané značky, žádný e-mail, žádná adresa. Zvolte servery:

| Server | Jak se posílá | Účet |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST na `https://contestonlinescore.com/post/`, XML v UTF-8, ověření HTTP Basic | Bezplatný profil na contestonlinescore.com/profile: **Nominativo COSB** (značka COSB) a **Password COSB** (heslo COSB). Hlavní značka ověřuje i ostatní značky profilu. |
| **contestscope.com** (ContestScope) | Žádné samostatné odesílání: ContestScope ukazuje skóre, která dorazila do COSB | Zaškrtnutí zapne COSB. Účet ContestScope je potřeba jen pro osobní pohledy (MY RACE, Cockpit). |
| **contest.run** (Live Score od R4WW) | POST na `http://contest.run`, stejné XML | Nepovinné. Bez **utente** (uživatel) a **password** (heslo) je odesílání anonymní a během závodu se značka zobrazuje částečně skrytá. S registrovaným uživatelem (zdarma, musí se shodovat se značkou v závodě) je skóre chráněné. Dokumentovaná adresa není šifrovaná. |
| **Altri server** (Další servery) | Jeden na řádek, stejné XML (např. `https://hamscore.com/postxml/`), se společným **Utente** (Uživatel) a **Password** (Heslo) | Podle serveru. |

Některé závody mají na různých serverech různé názvy a YA-CONTEST je sám přizpůsobí. Například Contest delle Sezioni ARI se stane ARI-SEZIONI. IARU R1 VHF se stane VHF-REG-1 na COSB a REG1-50, REG1-145 nebo REG1-432-UP na contest.run, podle pásma kategorie.

**Chyby a opakování.** Lišta ukáže upozornění jen tehdy, když se výsledek změní. Upozornění jsou v italštině: značka nebo heslo nepřijaty, závod uzavřen nebo nerozpoznán, kategorie odmítnuta, server nedostupný. Bez sítě, nebo když je server dočasně mimo provoz, se odeslání opakuje po 1, 2, 4… minutách, nikdy častěji než ve zvoleném intervalu. Chyby, které se samy nevyřeší, jako špatné heslo nebo uzavřený závod, se opakují až v dalším intervalu. Platí jen poslední skóre: neodeslaná mezilehlá se zahazují. **Ultimo invio** (Poslední odeslání) ukazuje výsledek a **Invia ora** (Odeslat nyní) pošle hned, s již uloženým nastavením.

**Kdy se odesílá.** Skóre se odesílá samo během závodu a až 6 hodin po jeho konci. Když deník otevřete později kvůli opravám, už se nic neodešle; **Invia ora** (Odeslat nyní) ho přesto jednou pošle. Pokud program nezná data závodu, odesílá vždy.

> ℹ Poznámka: Oproti předchozím verzím přešlo odesílání na formát dokumentovaný contestonlinescore.com: surové XML se značkou a heslem. Dříve se posílalo pole formuláře bez ověření. Pokud jste měli zapnuté **Invia il punteggio** (odesílat skóre), volba zůstává a platí pro všechny závody. Při prvním spuštění upozornění připomene zadat značku a heslo COSB. Pokud jste ho zapnuté neměli, zůstává vypnuté.

> ⚠ Upozornění: Některá pravidla omezují, na co se smí stanice NON-ASSISTED během závodu dívat. ContestScope například skrývá podrobnosti o pásmech podle deklarované kategorie. Zkontrolujte pravidla závodu.

### Záloha

**Cartella di copia (anche cloud)** (Složka kopie, i cloudová): například složka OneDrive nebo Dropbox, nebo flash disk. Napište ji nebo ji vyberte pomocí **Sfoglia…** (Procházet…). Deník se kopíruje každých 10 spojení a každých 10 minut do nového souboru, `… .copia-data-ora.yalog`; z každého deníku zůstává posledních 5 kopií.

Pokud složka chybí, žlutý pruh nahoře ji při otevření nového závodu navrhne: **Scegli la cartella…** (Zvolit složku…), **Non chiedermelo più** (Už se neptat) nebo **Chiudi** (Zavřít) (políčko **Senza cartella** (Bez složky)). Když se kopie přestane dařit, například proto, že se flash disk odpojil, pruh to hlásí i s důvodem, dokud se zase nerozběhne; otevřeného deníku se to netýká.

### Club Log

S **Invia i QSO a Club Log** (Odesílat spojení do Club Log) jde každé právě uložené spojení na clublog.org v závodě **DXpedition**; s **Anche nei contest** (I v závodech) ve všech závodech. Bez sítě zůstanou spojení ve frontě a odejdou, až se síť vrátí. Když Club Log některé spojení odmítne, spodní lišta řekne které a proč a ostatní se odesílají dál. Je potřeba **E-mail**, **Password** (Heslo; lépe «Application Password» Club Logu), **Nominativo del log** (Značka deníku; prázdné = značka otevřeného závodu) a **Chiave API** (Klíč API), který Club Log vydá na žádost své podpory.

**File › Invia tutto il log a Club Log** (Soubor › Odeslat celý deník do Club Log) odešle celý deník v jednom souboru: pro první odeslání nebo po dlouhém výpadku sítě. Ve skupině v IAC odejdou jen spojení jedné značky (kapitola 12).

### QRZ.com

**Cerca i nominativi su QRZ** (Hledat značky na QRZ): po krátké pauze v psaní se pod polem objeví jméno, město, lokátor, QSL manažer a LoTW. Úplné údaje s předplatným XML na QRZ; bez něj jen část. **Invia i QSO al logbook QRZ** (Odesílat spojení do logbooku QRZ; DXpedition, nebo i v závodech) s **Chiave API del logbook** (Klíč API logbooku), který se zkopíruje z nastavení logbooku na qrz.com. Ve skupině v IAC odcházejí sama jen spojení držitele (kapitola 12).

> ℹ Poznámka: V závodech, které zakazují databáze značek (WRTC), check partial používá jen již navázané značky, N+1 a QRZ jsou vypnuté.

**LoTW a QRZ po závodě.** **File › Invia i QSO a LoTW e QRZ…** (Soubor › Odeslat spojení na LoTW a QRZ…) pošle na obě služby ta spojení z otevřeného deníku, která jste ještě neodeslali. Platí pro každý závod i pro staniční deník. Zaškrtněte, kam odesílat, a stiskněte **Invia** (Odeslat); pod každou položkou se objeví výsledek a v deníku zůstane poznamenáno, co už odešlo. Ve skupině v IAC odejdou jen spojení operátora, který je právě na řadě (kapitola 12).

- **LoTW** jde přes program **TQSL** od ARRL, který musíte mít nainstalovaný se svým certifikátem. Zvolte **Station Location** (musí patřit ke značce použité v deníku). Heslo k certifikátu, je-li nastavené, si vyžádá TQSL.
- **QRZ.com** vyžaduje **Chiave API del logbook** (Klíč API logbooku) z nastavení logbooku na qrz.com. Spojení se odesílají po jednom, asi dvě za sekundu: 1000 spojení trvá zhruba deset minut. **Ferma** (Zastavit) odesílání přeruší; příště se pokračuje tam, kde jste skončili.

Duplicitní spojení a spojení označená «Non contare» (Nepočítat) se neodesílají. Spojení opravené po odeslání se vrátí mezi ta k odeslání. **Invia di nuovo anche i QSO già inviati** (Znovu odeslat i už odeslaná spojení) začne od začátku: QRZ a LoTW duplicity poznají.

### QLog

[QLog](https://github.com/foldynl/QLog) je staniční deník od OK1MLG. S **Invia i QSO a QLog** (Posílat QSO do QLog) (Impostazioni › Rete › QLog (Nastavení › Síť › QLog)) jde každé zapsané QSO také do deníku QLog, ve všech závodech (duplicitní ne). **File › Invia tutto il log a QLog** (Soubor › Odeslat celý deník do QLog) pošle celý deník a přeskočí QSO, která QLog už má (stejná značka, pásmo, druh provozu a minuta): lze to opakovat bez vzniku duplicit. Jsou dvě **Metodi** (Metody):

- **Database (qlog.db)** (Databáze): YA-CONTEST zapisuje přímo do souboru QLog. **File qlog.db** (Soubor qlog.db) prázdný = výchozí: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Procházet…) pro jiný soubor. Před zápisem YA-CONTEST zkontroluje verzi schématu deníku (vyzkoušeno do 45) a potřebné sloupce: pokud je nepozná, nezapisuje a oznámí to. Se zapnutou **Copia di sicurezza** (Záložní kopie) před prvním zápisem každé relace zkopíruje qlog.db vedle originálu (`qlog.db.yacontest-data-ora.bak`, uchovává se posledních 5). **Prova** (Zkouška) otevře soubor jen pro čtení a ukáže jeho schéma.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST posílá každé QSO tak jako WSJT-X na **Indirizzo UDP di QLog** (Adresa UDP QLog) (výchozí 127.0.0.1:2237; v QLog: Nastavení › WSJT-X). Je to nejbezpečnější metoda, když je QLog otevřený: QLog zapíše QSO sám, se svým profilem stanice. Pokud YA-CONTEST také přijímá z WSJT-X na 2237, změňte jeden z obou portů.

Co se přenáší: značka, datum a čas, kmitočet, pásmo, druh provozu a poddruh, reporty, odeslaný a přijatý kód (STX/SRX a STX_STRING/SRX_STRING), lokátor a vzdálenost, jsou-li, CONTEST_ID (název závodu v Cabrillu), operátor, značka a lokátor stanice, země DXCC, kontinent, zóny CQ a ITU (z cty.dat), výkon, komentář. Pole ADIF bez sloupce v QLog (jako úplný kód YA-CONTEST) jdou do pole «fields» v QLog a znovu se objeví v jeho exportech ADIF.

> ⚠ Upozornění: S metodou Databáze a otevřeným QLog jsou QSO v souboru hned, ale tabulka deníku v QLog se sama neobnoví: QLog tabulku znovu načte, když změníte filtr nebo hledáte, když zapíšete QSO v QLog nebo při restartu. YA-CONTEST zapisuje jen nové řádky a nikdy nesahá na řádky QLog: **opravy a mazání provedené v YA-CONTEST se do QLog nedostanou** (žádnou z obou metod); je třeba je zopakovat v QLog.

## 14. Exporty a odeslání deníku

Nabídka **File › Esporta** (Soubor › Export):

| Položka | Soubor |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = den prvního spojení), Cabrillo 3 s hlavičkou a kategorií závodu, deklarovaným skóre a QTC. Otevře se stejné okno jako **Prepara il Cabrillo per l'invio** (Připravit Cabrillo k odeslání) |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | jeden soubor na pásmo (REG1TEST), nikdy různá pásma v jednom souboru: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, ve zvolené složce; pokud propozice chtějí vlastní název, použije se ten (Romagna: `NOMINATIVO_432F.edi`); druh provozu každého spojení v SSB/CW se odvodí z obou reportů (2 číslice = fone, 3 číslice = CW): 1 SSB, 2 CW, 3 vysíláno SSB a přijato CW, 4 vysíláno CW a přijato SSB. U smíšeného spojení stačí opravit přijatý report. Reporty, které končí na s, a nebo m (59s, 55a), zůstanou tak, jak jste je napsali, a druh provozu nemění |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (štítky QSL, CSV pro tisk) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (souhrn skóre) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: spojení, body a násobiče po pásmech, duplicitní, QTC, ODX, skóre |

Zvláštnosti Cabrillo podle propozic:

- LOCATION: stát nebo sekce pro USA a Kanadu, «DX» pro ostatní; pro ARI Sezioni a 40/80 kód ASC (nebo NM);
- RST v soutěžním kódu jen tehdy, když to závod stanoví;
- přijaté pořadové číslo trojmístné («7» → «007»);
- reference IOTA ve tvaru s pomlčkou (EU-031) v závodech s polem IOTA;
- sloupec vysílače pro WRTC, pro multi-two a pro multi-single, které připouštějí stanici mult;
- CQ WW RTTY: «DX» pro stanice mimo USA a Kanadu; IOTA: CATEGORY-DXPEDITION.

**Import.** **File › Importa › Log Cabrillo, ADIF o EDI…** (Soubor › Importovat › Deník Cabrillo, ADIF nebo EDI…) nejdřív ukáže souhrn všech zvolených souborů: značku, data, spojení nová a už v deníku a upozornění (jiný závod, jiná značka, mimo dobu závodu). Po stisknutí **Importa** (Importovat) program vytvoří vedle originálu kopii deníku a přidá spojení, přičemž přeskočí již existující (stejná značka, pásmo, druh provozu a minuta; jsou-li v souboru dvě ve stejné minutě a v deníku jen jedno, druhé se přidá). V závodech WAE se z Cabrilla (i z N1MM) načtou také **QTC**, přijatá i odeslaná, bez opakování těch, která už v deníku jsou. **File › Importa › Definizione di contest N1MM (.udc)…** (Soubor › Importovat › Definice závodu N1MM (.udc)…) přidá závod (uložený v `contest` v profilu): zkontrolujte body a násobiče, UDC je nepopisuje všechny. **Modifica › Annulla ultima modifica al log** (Úpravy › Vrátit poslední změnu deníku) odebere vše najednou, včetně QTC, i ostatním pracovištím.

**Import souboru EDI.** V souhrnu je spojení už v deníku, má-li stejnou stanici a pásmo do 10 minut (kde se druh provozu počítá pro duplicity, jsou CW a fone dvě spojení). Řádky `ERROR` se vynechají.

Deník se pořadateli odesílá přes jeho web nebo e-mailem, s exportovaným souborem Cabrillo (nebo EDI).

### Příprava Cabrilla k odeslání

**File › Prepara il Cabrillo per l'invio…** (Soubor › Připravit Cabrillo k odeslání…) znovu zkontroluje deník a připraví soubor, vše v jednom okně:

- zvolená **kategorie** a ostatní možné, u každé spojení, body, násobiče a skóre a kolik spojení by zůstalo stranou; **Passa a questa** (Přejít na tuto) ji změní;
- **deklarované skóre**: skóre vaší kategorie, ne celého deníku (jste-li například v 20 m, počítají se 20 m);
- **kam se odesílá** a uzávěrka vypočítaná z propozic: ověřte ji na webu závodu;
- **hlášení**: chybějící údaje (jméno, e-mail, operátoři), neúplné soutěžní kódy, zóny 00, spojení mimo čas závodu, pásma nebo druhy provozu mimo propozice a to, co najde kontrola propozic. Dvojklik na řádek: opravte spojení.

**Salva il Cabrillo…** (Uložit Cabrillo…) zapíše soubor; uložit lze, i když nějaká hlášení zůstávají. **Ricontrolla** (Zkontrolovat znovu) vše přepočítá. **Log inviato** (Deník odeslán) v deníku označí, že jste ho odeslali, a dalším stiskem se označení zruší; je i v okně deníků EDI.

**File › Quale categoria?…** (Soubor › Která kategorie?…) ukáže jen porovnání kategorií, i během závodu. Kontrola se vypíná tam nebo v **Dati e categoria** (Údaje a kategorie): deklarované skóre je pak skóre celého deníku.

**Deníky, které je ještě třeba odeslat.** Při spuštění okno připomene deníky ze skončených závodů, které ještě nejsou označené jako odeslané, s uzávěrkou a zbývajícím časem (až 7 dní po ní): **Apri il log** (Otevřít deník), **Log inviato** (Deník odeslán) nebo **Ricordamelo la prossima volta** (Připomenout příště). Vypíná se v témže okně nebo v **Dati e categoria** (Údaje a kategorie).

### Příprava deníků EDI k odeslání

**File › Prepara i log EDI per l'invio…** (Soubor › Připravit deníky EDI k odeslání…) hned zapíše jeden soubor EDI pro každé navázané pásmo do `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (v přenosné verzi do `profilo/EDI`; pomocí **Cambia cartella…** (Změnit složku…) zvolíte jinou), k tomu zprávu `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, a zkontroluje je tak, jak to dělají vyhodnocovací roboti (robot IARU/ARI, VHFcc, zprávy UBN). Nahoře souhrn po pásmech: spojení, duplicitní, body, skóre, ODX, sekce a kategorie. Pod ním upozornění, pásmo po pásmu a nejprve chyby: chybějící, neplatné nebo čtyřznakové lokátory; lokátor odlišný od lokátoru v databázích (call history, MasterVHF, CALL3, vhf.csv: zobrazí se oba) nebo od lokátoru, který tatáž stanice dala na jiném pásmu; lokátor shodný s vaším; kmitočet mimo pásmo souboru; neoznačená duplicitní spojení; spojení mimo data nebo delší než trvání závodu; RST a pořadová čísla chybějící, nečíselná, opakovaná nebo s mezerami; kód druhu provozu, který nesouhlasí s RST; neplatné značky; neúplná hlavička (PCall, PWWLo, PSect, PBand, RName, e-mail v RHBBS, operátoři u více operátorů, TName); přepočtené body, součty a ODX; neobvyklé vzdálenosti na mikrovlnách. V Evropě se lokátor během závodu nemění: spojení odeslané s jiným lokátorem nebo soubory různých pásem s různým PWWLo jsou chyby. Klik na upozornění vybere spojení v deníku (dvojklik na deník pro opravu); pak **Ricontrolla e riscrivi** (Znovu zkontrolovat a přepsat). Není-li zvolena sekce propozic, okno to oznámí a **Dati e categoria…** (Údaje a kategorie…) ji nechá zvolit. **Apri cartella** (Otevřít složku) ukáže soubory připravené k nahrání na web závodu. Pokud jste soubor EDI změnili ručně, program ho sám nepřepíše: zeptá se **Tieni il mio** (Ponechat můj) nebo **Riscrivi** (Přepsat). Ponechaný soubor zůstane, jak je, i když pak deník opravíte; **Ricontrolla e riscrivi** (Znovu zkontrolovat a přepsat) se zeptá znovu.

**Kam se odesílá.** Nahoře je adresa, na kterou se deníky posílají, uzávěrka a poznámky z propozic, s **Apri** (Otevřít) pro přechod na web nebo do pošty. Program sám nic neposílá. Mají-li pásma uzávěrku v různé dny, uvádí sloupec **Entro il** (Do) vedle každého pásma jeho datum; nahoře a v připomínce při spuštění je to nejbližší. Ve skupině v IAC je jeden soubor pro každého operátora a pro každé pásmo (kapitola 12).

**Sekce a údaje stanice.** Sekce se volí pro každé pásmo v tabulce. **Stazione per banda…** (Stanice podle pásem…) uchovává výkon, anténu, výšku a transceiver pro každé pásmo a platí pro všechny závody; prázdné pole převezme společný údaj stanice. Pokud operátoři zapsaní v souboru nejsou ti, kdo spojení navázali, řádek to oznámí a **Usa chi ha fatto i QSO** (Použít ty, kdo spojení navázali) to napraví; **Elenco della stazione** (Seznam stanice) se vrátí k předchozímu. Volby provedené pro jednotlivá pásma platí jen pro tento deník; když změníte sekci nebo operátory v **Dati e categoria** (Údaje a kategorie), platí nové na všech pásmech.

**Spojení za 0 bodů.** Spojení «Nepočítat» vyjdou jako řádek `ERROR`. Ta, která byla navázána po konci závodu, po 6 hodinách kategorie, bez lokátoru nebo se 4znakovým lokátorem tam, kde je jich potřeba 6, zůstanou v souboru s 0 body, mimo součty.

Kontrola hlásí také: značku nikdy neviděnou a téměř stejnou jako známou ze stejného lokátoru, lokátor jiný než obvyklý u stanice, značky delší než 14 znaků, řádky přes 75 znaků, písmena s diakritikou, opakované nebo přeházené položky v hlavičce.

### Statistiky a kontrola deníků

**Soubor › Statistiky a kontrola deníků…** vytvoří webové stránky ke zveřejnění: skóre, QSO za hodinu a po pásmech, kontinenty, násobiče, země a zvětšitelnou mapu se zeměmi DXCC, call area, čtverci a skupinami IOTA. V závodech s lokátorem jsou i vzdálenosti a nejvzdálenější spojení. Stránky se otevřou i bez internetu a dají se beze změny zkopírovat na jakýkoli web.

**Otevřený závod**: stránka vašeho deníku.

**Složka s deníky**: deníky Cabrillo, EDI nebo `.yalog` více stanic, například ty, které dostal pořadatel závodu. Program rozpozná závod, přepočítá skóre a každé spojení hledá v deníku protistanice. Možné výsledky:

| Výsledek | Význam |
|---|---|
| potvrzeno | oba deníky souhlasí |
| nelze ověřit | druhá stanice deník neposlala: spojení platí |
| chybná značka | spojení je v deníku stanice s téměř stejnou značkou: zrušeno |
| chybný kód | zapsaný kód není ten, který byl vyslán: zrušeno |
| není v druhém deníku | druhá stanice deník poslala, ale spojení v něm není: zrušeno |
| jiné pásmo | obě stanice ho zapsaly na různá pásma: zrušeno |
| jiný čas | oba časy se příliš liší: spojení platí, s upozorněním |
| nepřípustné | mimo čas, neplatné pásmo nebo nedovolené propozicemi: zrušeno |

Povolený rozdíl času a pokuta se volí v okně. RST se neporovnává. Řádky QTC z WAE se křížově nekontrolují. Pořadí je výpočet programu, ne oficiální výsledek závodu.

**Srovnání 2–4 deníků ze stejného závodu**: stránka se skóre a QSO hodinu po hodině, QSO a násobiči podle pásem, přestávkami a stanicemi, se kterými pracoval jen jeden z nich. U každé stanice vypíše zmeškané násobiče s časem a značkou toho, kdo je udělal. Hodí se i vaše deníky z různých let. Stránka obsahuje spojení ze všech srovnávaných deníků: zveřejněte ji jen se souhlasem jejich autorů.

Pod mapou každé stanice ukazuje **Přehrát závod** spojení v pořadí, jak přibývala; posuvníkem se přejde na přesný čas.

V závodech CW vypisuje kontrola také nejčastěji špatně přijaté znaky, například 5 zapsáno jako H: každý má své v soukromé zprávě, souhrnné jsou na úvodní stránce.

Výsledek se uloží do `Documenti/YA-CONTEST/statistiche`: složka `sito` je ke zveřejnění; složka `rapporti-privati` obsahuje pro každou stanici soubor s jejími chybami a **nesmí se zveřejnit**: každému se posílá jeho soubor. Na stránkách nejsou jména, e-maily, adresy ani přesné lokátory stanice, jen čtverec (JN70).

Skupiny IOTA se na mapě objeví, pokud jste stáhli seznam (**Nastavení › Databáze**): vyplněné jsou navázané na zvoleném pásmu, jen s obrysem navázané na jiných pásmech. Do stránek se dostanou jen navázané skupiny, ne celý seznam.

Totéž bez oken, z příkazového řádku:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

První příkaz potřebuje jen `--statistiche`, druhý dva deníky; zbytek lze vynechat.

## 15. Nastavení, okno po okně

### Pásma tohoto pracoviště (Bande di questa postazione)

Otevře se samo poprvé na každém PC, nikdy během závodu, a znovu se otevírá z **Impostazioni › Bande di questa postazione…** (Nastavení › Pásma tohoto pracoviště…) (také z nabídky **Aiuto** (Nápověda)). Označte pásma, která odsud můžete používat: ostatní zmizí z tlačítek, z upozornění na spoty a z tabulek, ale neblokují se.

- Když transceiver přejde na nezvolené pásmo, program ho sleduje, zapisuje a jednou to oznámí, s **Aggiungila** (Přidat ho) nebo **Nascondi** (Skrýt).
- Spojení, která už jsou v deníku, jsou vidět a počítají se vždy.
- Když okno zavřete bez odpovědi, zůstanou všechna pásma.
- Chcete-li vidět vždy vše, vypněte **Impostazioni › Nascondi le bande che questa postazione non usa** (Nastavení › Skrýt pásma, která toto pracoviště nepoužívá).

### Průvodce nastavením (Verifica guidata)

Při nové instalaci se otevře sám při prvním spuštění; kdo aktualizuje, uvidí místo něj, jen jednou, krátkého průvodce pouze s **novými volbami**. Během závodu se neotevírá. Kdykoli ho znovu otevřete z **Aiuto › Verifica guidata delle impostazioni…** (Nápověda › Průvodce nastavením…) a krátkého z **Aiuto › Opzioni nuove di questa versione…** (Nápověda › Nové volby této verze…). Vidět jsou jen kroky potřebné pro vaše pásma a vaše zařízení; **Mostra tutto** (Zobrazit vše) ukáže všech 16:

| Krok | Co kontroluje |
|---|---|
| Lingua (Jazyk) | jazyk nabídek a oken |
| Stazione (Stanice) | značka a lokátor |
| Bande di questa postazione (Pásma tohoto pracoviště) | pásma, která používáte z tohoto PC, a zda se modul VHF otevírá sám |
| Radio (Transceiver) | připojení CAT, se zkouškou «přečíst kmitočet a druh provozu» (jen čte) |
| Trasmissione (Vysílání) | PTT, CW a RTTY, se zkouškou na pásmu |
| Audio (Zvuk) | zvuková karta transceiveru, s měřením úrovně (jen poslech) |
| Messaggi F1–F6 (Zprávy F1–F6) | prvních šest zpráv |
| Avvisi in gara (Upozornění v závodě) | nepovolený druh provozu nebo pásmo, konec závodu, hlasy už navázaných stanic šedě |
| Contest VHF (VKV závody) | lokátory, nedokončená spojení, místo pro CQ a průvodce modulu VHF |
| Cluster e rete (Cluster a síť) | cluster, online skóre a ostatní služby |
| Rotore e amplificatore (Rotátor a zesilovač) | jen když je ovládáte z PC: pásma každého rotátoru, dorazy, zakázané sektory a zkouška o 10° |
| Banche dati e ora (Databáze a čas) | cty.dat, MASTER.SCP a hodiny PC |
| Copia di sicurezza (Záložní kopie) | složka kopií deníku |
| Aggiornamenti (Aktualizace) | zda je vyhledávat a instalovat automaticky |
| Funzioni facoltative (Nepovinné funkce) | volný zápis, mezerník přeskakující reporty, přehrání posledních 30 sekund, skryté vzdálené spoty: ve výchozím stavu vše vypnuté |
| Riepilogo (Souhrn) | co ještě zbývá zkontrolovat |

Vedle každého kroku je ✓ (v pořádku), **!** (ke kontrole) nebo **–** (nepoužívá se). **Avanti** (Další) (také Enter) a **Indietro** (Zpět) přecházejí mezi kroky; **Salta questo passo** (Přeskočit tento krok) jde dál a souhrn vám ho připomene; **Finisci dopo** (Dokončit později) (nebo Esc) zavře a při dalším spuštění se pokračuje odtud; **Non mostrarla più** (Už nezobrazovat) ho vypne. Volby jsou stejné jako v oknech popsaných v této kapitole: průvodce otevírá táž okna. Při prvním spuštění se vypíná také z **Impostazioni › Verifica guidata al primo avvio** (Nastavení › Průvodce nastavením při prvním spuštění). V krátkém průvodci si **Finisci dopo** krok pamatuje, ale průvodce se sám znovu neotevře: najdete ho v **Aiuto** (Nápověda). Vypíná se z **Impostazioni › Opzioni nuove dopo un aggiornamento** (Nastavení › Nové volby po aktualizaci).

> ⚠ Upozornění: V kroku **Trasmissione** (Vysílání) tlačítko TUNE opravdu vysílá, po zvolený počet sekund. Nejdřív připojte umělou zátěž, nebo nastavte výkon na minimum na volném kmitočtu v pásmu vaší antény. Spustí se jen klepnutím nebo mezerníkem, nikdy klávesou Enter; Esc ho zastaví. V kroku **Rotore e amplificatore** (Rotátor a zesilovač) tlačítko **Prova: gira di 10°** (Zkouška: otočit o 10°) opravdu pohne anténou, jen po klepnutí; **STOP** ji zastaví.

### Stanice (Stazione)

| Pole | Co dělá |
|---|---|
| Nominativo (značka) | vaše značka |
| Locatore (6 caratteri) (lokátor, 6 znaků) | pro vzdálenosti, azimuty a VKV závody |
| Zona CQ, Zona ITU (zóna CQ, zóna ITU) | odvozené ze značky (cty.dat) při každé změně; měňte je jen tehdy, vysíláte-li z jiné zóny |
| Sezione / stato (ARRL, RAC…) (sekce / stát) | stát nebo sekce pro USA a Kanadu; všichni ostatní «DX», vyplní se samo |
| Provincia (provincie) | zkratka provincie (např. NA): ARI DX, 40/80, italské závody |
| Codice ASC Sezione ARI (kód ASC sekce ARI) | např. C08: jde do pole LOCATION pro ARI Sezioni a 40/80; prázdné = nečlen (NM) |
| Club e numero socio (klub a členské číslo) | pro klubové závody (např. INORC 123, MF 456); prázdné = pořadové číslo |
| Riferimento IOTA (reference IOTA) | jen pokud vysíláte z ostrova (např. EU-031) |
| Potenza (W) (výkon, W) | |
| Antenna (anténa) | |

Po OK se závod znovu otevře a body se přepočítají.

### Transceiver, klíčovač a zvuk (Radio, keyer e audio)

**Radio (CAT con Hamlib)** (Transceiver, CAT přes Hamlib)

| Pole | Výchozí | Co dělá |
|---|---|---|
| Collegamento (připojení) | nessuna radio | kapitola 10 |
| Radio (transceiver) | | model ze seznamu Hamlib |
| Porta COM del CAT (port COM pro CAT) | | jen pro port COM/USB |
| Indirizzo IP della radio (IP adresa transceiveru) | | jen pro síť LAN |
| Porta di rete (síťový port) | 0 | 0 = standardní (Icom 50001, Kenwood 60000) |
| Utente della radio (uživatel transceiveru) | | Icom: uživatel z nabídky Síť transceiveru; Kenwood: správce nebo uživatel KNS |
| Password della radio (heslo transceiveru) | | |
| Audio dalla rete (zvuk ze sítě) | vypnuto | příjem a vysílání zvuku po LAN |
| Account Kenwood (účet Kenwood) | správce | nezaškrtnuto = registrovaný uživatel KNS (TS-990S má jen jeden účet) |
| Velocità (rychlost) | 19200 | modulační rychlost portu CAT |
| Porta condivisa (ponte interno) (sdílený port, interní můstek) | zapnuto | nutné, když jsou CAT, PTT a klíčování na stejném portu |
| Indirizzo rigctld (adresa rigctld) | 127.0.0.1:4532 | |
| Cartella di Hamlib (složka Hamlib) | prázdné | prázdné = libhamlib ve složce programu a ve standardních cestách |
| DATA significa (DATA znamená) | podle závodu | co znamená režim DATA transceiveru: podle závodu, RTTY nebo SSB (kapitola 10) |
| Se il CAT cade (když vypadne CAT) | zapnuto | kmitočet červeně, potvrzení pásma při prvním spojení a spojení označená ke kontrole (kapitola 10) |

**Tasto Invio** (Klávesa Enter) (kapitola 5)

| Pole | Výchozí | Co dělá |
|---|---|---|
| Con Invio (s Enterem) | ESM | ESM jako v N1MM, nebo styl CT/QARTest |
| Scrittura libera (volný zápis) | vypnuto | celé spojení v poli značky, v libovolném pořadí (kapitola 5) |
| Con Spazio (mezerníkem) | vypnuto | mezerník přeskakuje už vyplněné reporty (59, 599); Tab prochází vždy všemi poli |
| Run/S&P automatico (automatické Run/S&P) | zapnuto | F1 přepne do RUN, otočením VFO pryč od CQ se přejde do S&P; jen na KV |
| Cambio di stazione in S&P (změna stanice v S&P) | zapnuto | při otáčení VFO se z pole odstraní značka, kterou jste ještě nezavolali; jen na KV, nad 300 Hz v CW a RTTY a 1 kHz na fone |
| Paese sconosciuto (neznámá země) | zapnuto | upozorní, když cty.dat značku nezná |
| Con e senza /P (s /P a bez /P) | zapnuto | upozorní, když už je stanice v deníku s /P, /QRP, /M, /A nebo bez nich |
| Manca un pezzo (chybí část kódu) | zapnuto | s ESM v RUN se v závodech s lokátorem Enter ptá jen na to, co chybí: LOC? nebo NR? |
| Doppi in RUN (duplicitní v RUN) | zapnuto | s ESM naváže Enter i duplicitní spojení; je-li vypnuto, vyšle zprávu klávesy s «QSO B4» (výchozí F7) |
| Modo o banda non ammessi (nepovolený druh provozu nebo pásmo) | zapnuto | upozornění pod poli podle používaného pásma; spojení se přesto zapíše |
| Fine della gara (konec závodu) | zapnuto | odpočet v posledních 15 minutách; pozdější spojení jsou za 0 bodů |
| QSO a metà in VHF (nedokončená spojení na VKV) | zapnuto | od 50 MHz výše je Alt+A zařadí do seznamu «K dokončení» |
| Operatori in gruppo (operátoři ve skupině) | zapnuto | v IAC řádek «Operátor» pod poli a stanice, které je třeba navázat znovu (kapitola 12) |
| Locatore mai sentito (neslyšený lokátor) | zapnuto | označí spojení s navrženým a nepotvrzeným lokátorem |
| Locatore e paese (lokátor a země) | zapnuto | upozorní, když v daném čtverci nejsou známy stanice z té země; ne v závodech přes Měsíc |
| Nominativi in attesa in CW (čekající značky v CW) | vypnuto | v RUN, když značka čeká, Enter ukončí spojení a zavolá dalšího jedinou zprávou |
| QSO incompleto (neúplné spojení) | upozorní, že spojení není platné | s Ctrl+Enter: zeptá se, nebo uloží a spotřebuje číslo |

**Trasmissione** (Vysílání)

| Pole | Výchozí | Co dělá |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (zpoždění PTT → CW, ms) | 50 | 0–1000; pro jednotlivá pásma se mění v tabulce podle pásem |
| Ritardo PTT → RTTY (ms) (zpoždění PTT → RTTY, ms) | 150 | 0–2000 |
| Coda del PTT (ms) (doběh PTT, ms) | 30 | 0–2000; pro jednotlivá pásma se mění v tabulce podle pásem |
| Trasmissione letta dalla radio (vysílání zjištěné z transceiveru) | zapnuto | ptá se transceiveru, zda vysílá, i při PTT z mikrofonu nebo nožním spínačem; vypněte ho, pokud se transceiver jeví jako stále vysílající |
| IC-9700: MAIN e SUB (IC-9700: MAIN a SUB) | zapnuto | deník, čísla a rotátor zůstávají na MAIN (kapitola 10); je-li vypnuto, řídí se přijímačem zvoleným na transceiveru |
| Tempo massimo di trasmissione (s) (nejdelší doba vysílání, s) | 120 | 0–3600; zastaví zprávy a PTT programu, které zůstaly na pásmu. 0 = bez omezení, pod 15 platí 15 (kapitola 10) |
| Porta PTT (DTR/RTS) (port PTT) | prázdné | kapitola 10 |
| Manipolazione CW (klíčování CW) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (port CW / Winkeyer) | prázdné | prázdné = port PTT, je-li PTT na DTR/RTS jiného portu (rozhraní se dvěma linkami: DTR = CW, RTS = PTT), jinak port CAT |
| Velocità CW (WPM) (rychlost CW) | 28 | 10–60; pak se mění klávesami PgUp/PgDn |
| Peso del CW (váha CW) | 50 | 25–75 |
| Audio e PTT via TCI (zvuk a PTT přes TCI) | vypnuto | SunSDR / ExpertSDR: hlasové zprávy, AFSK a TUNE v RTTY přes TCI, včetně PTT |
| Indirizzo TCI (host:porta) (adresa TCI) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE, sekundy) | 5 | 1–60 |
| Numeri tagliati in CW (zkrácená čísla v CW) | solo 5NN | «solo 5NN» (jen 5NN), «5NN, 0 → T», «5NN, 0 → T, 9 → N» v odesílaném pořadovém čísle (např. 001 → TT1) |
| Trasmissione RTTY (vysílání RTTY) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (port FSK) | prázdné | kapitola 8 |
| Tono mark (Hz) (tón mark, Hz) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter** (Transvertor): Beacon (majáky; výchozí zapnuto), tlačítko **Tabella per banda…** (Tabulka podle pásem…) (transvertor, zesilovač, časy PTT a předzesilovač pro každé pásmo), SDR na mezifrekvenci transceiveru a transvertor SDR: kapitola 10.

**Filtri della radio** (Filtry transceiveru)

| Pole | Výchozí | Co dělá |
|---|---|---|
| Filtro per ogni modo (filtr pro každý druh provozu) | zapnuto | při každé změně druhu provozu se na transceiveru nastaví filtr pro tento druh provozu |
| CW, stretto / largo (Hz) (CW, úzký / široký, Hz) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, úzký / široký, Hz) | 250 / 500 | 200–3000, kolem tónů |
| SSB, stretto / largo (Hz) (SSB, úzký / široký, Hz) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (Příjem CW)

| Pole | Výchozí | Co dělá |
|---|---|---|
| Decodificatore CW (dekodér CW) | zapnuto | text CW ze zvukového vstupu |
| DeepCW | zapnuto, kde je k dispozici | zašedlé, pokud chybí model nebo ONNX Runtime (balíček Windows 7) |
| Numeri abbreviati (zkrácená čísla) | zapnuto | v přijatém pořadovém čísle N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (CW filtr transceiveru, Hz) | 500 | šířka použitá, když transceiver svou šířku nesděluje: dekodér v ní hledá a vodopád ji zobrazuje |
| Pitch CW (Hz) (výška tónu CW, Hz) | 600 | výška tónu CW při příjmu nastavená na transceiveru |
| Nominativo dal decodificatore (značka z dekodéru) | zapnuto | v S&P jde rozpoznaná značka sama do prázdného pole; v RUN je jen nabídnuta |
| Decodifica guidata da MASTER.SCP e call history (Dekódování vedené MASTER.SCP a call history) | zapnuto | značky z dekodéru a skimmerů (CW a RTTY) porovnané s MASTER.SCP, call history, deníkem a band map; nejisté s «?», přijatý text se nikdy nepřepisuje |
| Skimmer audio (banda passante del ricevitore) (zvukový skimmer, propustné pásmo přijímače) | zapnuto | dekóduje současně všechna CW uvnitř filtru transceiveru a vkládá je do band map (SKM) |
| Canali dello skimmer audio (kanály zvukového skimmeru) | 8 | současně dekódované signály (1–16) |
| SNR minimo dello skimmer audio (dB) (minimální SNR zvukového skimmeru, dB) | 10 | 4–30; nižší = více slabých signálů, ale více chyb |

**Audio** (Zvuk): **Ingresso (dalla radio)** (Vstup, z transceiveru) a **Uscita (verso la radio)** (Výstup, do transceiveru), výchozí jsou výchozí zvukové karty. Dále **riduzione del rumore in SSB** (potlačení šumu v SSB) (RNNoise, ve výchozím stavu vypnuté), **Uscita per l'ascolto** (Výstup pro poslech) (sluchátka nebo reproduktory **PC**: vyčištěný zvuk je slyšet jen tam, ne z transceiveru; pro přehrávání ho je třeba zvolit), **Miscela** (Směs) (70 %) a **Riserva audio** (Zvuková rezerva) (30 ms), **Riascolto degli ultimi 30 secondi** (Přehrání posledních 30 sekund) (ve výchozím stavu vypnuté) a **Registratore dei QSO** (Záznamník spojení): kapitola 9.

**Schermo** (Obrazovka): **Disegno software** (Softwarové vykreslování) při černém okně, blikání nebo zamrzání se starými ovladači grafiky; platí od příštího spuštění.

**Amplificatore** (Zesilovač): Modello (model), Porta COM dell'ampli (port COM zesilovače), Velocità (rychlost; 0 = standardní pro model), Indirizzo IP (IP adresa; síťový zesilovač; prázdné = port COM), Porta di rete (síťový port; 0 = standardní), Banda automatica (automatické pásmo; výchozí zapnuto), Pannello SPE Expert (panel SPE Expert; výchozí zapnuto).

**SO2R (dispositivo OTRSP)** (SO2R (zařízení OTRSP)): Dispositivo (zařízení; výchozí žádné), Porta COM del dispositivo (port COM zařízení), Velocità (rychlost; 9600), Cuffie (sluchátka; výchozí jen transceiver s fokusem), Banda al dispositivo (pásmo do zařízení; vypnuto) a tlačítko **Prova manuale…** (Ruční zkouška…). Podrobnosti v kapitole 10, «SO2R: zařízení OTRSP».

**Anténní rotátory**: samostatné okno (**Nastavení › Anténní rotátory…**) s kartou Možnosti (automatické natáčení, upozornění mimo svazek, zakázané sektory červeně) a čtyřmi kartami Rotátor (kapitola 10).

### Síť (Rete)

| Sekce | Pole |
|---|---|
| Cluster / RBN / skimmer | Cluster (seznam nebo vaše adresa), Indirizzo tuo n. 1 e n. 2 (vaše adresa č. 1 a č. 2), Connetti all'avvio (připojit při spuštění) |
| Band map | pořadí, volná místa s barvou a vzdálenostmi; Tieni gli spot scritti da persone (držet spoty psané lidmi; 30 minut) a Tieni gli spot automatici (držet automatické spoty; 30 minut), od 5 do 240; odstup CQ od 50 MHz výše, od slabého hlasu (3000 Hz) a od velmi silného (10000 Hz); Frequenza di chiamata (volací kmitočet; upozornění, zapnuto); Distanza per «Nascondi oltre… km» (vzdálenost pro «Skrýt nad… km»; 800) (kapitola 11) |
| Altri programmi (ostatní programy) | Messaggi UDP come N1MM, Destinazione e RadioInfo subito oltre (Hz) (zprávy UDP jako v N1MM, cíl a RadioInfo ihned nad (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (z jiného PC; vypnuto), Porta UDP (port UDP), Indirizzo multicast (adresa multicast) |
| Punteggio online (online skóre) | Questo contest (tento závod), Tutti i contest (všechny závody), Ogni (minuti) (každých, minut), contestonlinescore.com s Nominativo a Password COSB (značka a heslo COSB), contestscope.com, contest.run s Utente (uživatel) a Password, Altri server (další servery) s Utente a Password, Ultimo invio (poslední odeslání) a Invia ora (odeslat nyní) |
| Aggiornamento automatico (automatická aktualizace) | Cerca da solo le versioni nuove (automaticky hledat nové verze); Versione nuova (nová verze: stáhnout a nainstalovat, až program zavřu); Questa installazione (tato instalace): typ, poslední kontrola a případný příkaz k ručnímu spuštění (kapitola 2) |
| Backup (záloha) | Cartella di copia (složka kopie); Senza cartella (bez složky: navrhnout ji, když otevírám nový závod); Log di una versione più nuova (deník z novější verze; upozornění, zapnuto) |
| Club Log | Invia i QSO (odesílat spojení), Anche nei contest (i v závodech), E-mail, Password (heslo), Nominativo del log (značka deníku), Chiave API (klíč API) |
| QRZ.com | Cerca i nominativi (hledat značky), Utente (uživatel), Password (heslo), Invia i QSO al logbook (odesílat spojení do logbooku), Anche nei contest (i v závodech), Chiave API del logbook (klíč API logbooku) |
| QLog | Invia i QSO a QLog (posílat QSO do QLog), Metodo (metoda: Database nebo UDP), File qlog.db e Sfoglia (soubor qlog.db a procházet), Copia di sicurezza (záložní kopie), Schemi più recenti (novější schémata), Indirizzo UDP di QLog (adresa UDP QLog), Prova (zkouška) |
| Multi-operatore (více operátorů) | Collega più postazioni (propojit pracoviště), Questa postazione (toto pracoviště), Nome (název), Indirizzo della principale (adresa hlavního), Porta TCP (port TCP), Parola segreta (tajné heslo), PC di fiducia (důvěryhodná PC), Regole di trasmissione (pravidla vysílání), Trasmettitore (vysílač); Rete caduta (výpadek sítě; pruh nahoře, zapnuto); TX VIETATO (TX ZAKÁZÁNO; červený rámeček nad deníkem, zapnuto); CQ automatico e QSO degli altri (automatické CQ a spojení ostatních; zapnuto) |

Význam polí je popsán v kapitolách 11, 12 a 13.

### Makra a hlasové zprávy (Macro e messaggi vocali)

Sekce **Macro CW** (Makra CW) a **Macro RTTY** (Makra RTTY) (každá 12 řádků; v sekci RTTY také **A capo automatico**, automatický nový řádek) a **Fonia (SSB)** (Fone, SSB), každá i **v S&P** (nepovinné: prázdné = stejná zpráva jako v RUN): kapitoly 6 a 9. Pravým tlačítkem myši na tlačítku F se mění jen jedna zpráva.

### Nabídky v kostce

| Nabídka | Položky |
|---|---|
| File (Soubor) | Nový závod, Otevřít deník, Staniční deník, Otevřít složku deníků; **Esporta** (Export: Cabrillo, ADIF, EDI, CSV, štítky QSL, souhrn skóre); **Importa** (Import: deník Cabrillo, ADIF nebo EDI, definice N1MM, makra N1MM); Odeslat spojení na LoTW a QRZ; Zkopírovat tento závod do staničního deníku; Odeslat celý deník do Club Log; Odeslat celý deník do QLog; Připravit deníky EDI k odeslání; Připravit Cabrillo k odeslání; Která kategorie?; Kontrola propozic; Konec (Alt+E); Statistiky a kontrola deníků |
| Modifica (Úpravy) | Vrátit poslední změnu deníku (Ctrl+Shift+Z); Upravit vybrané nebo poslední spojení (Ctrl+Shift+S); Smazat vybrané spojení (Del); Nepočítat / znovu počítat vybrané spojení (X-QSO); Před smazáním se zeptat ano/ne; Zařadit napsanou značku do čekání (Alt+A); Poznámka k aktuálnímu spojení (Alt+N); Změnit přijatý report (Alt+V); Změnit odeslaný report (Alt+Shift+V) |
| Visualizza (Zobrazení) | Násobiče podle pásma a druhu provozu (Ctrl+M); Hodiny provozu a přestávky (Ctrl+O); Průběh rate (Ctrl+R); Pracoviště v síti a zprávy (Alt+J); Napsat zprávu pracovištím (Alt+G); Skóre (Alt+S); Band map zobrazit/skrýt (Ctrl+A); Panadapter (SDRplay / IC-7610); Deník nahoře a spektrum dole; Otevřít modul VHF; Potlačení šumu v SSB (Ctrl+Shift+N); Filtr transceiveru úzký / široký (Ctrl+Shift+F); Mapa ve VKV závodech ano/ne; Řádky deníku (všechny, posledních 5, 10, 15, 20); Rozvržení panelů; Písma a velikost; **Tema** (Motiv: šest motivů NBMODES a navíc Arancione, Verde a Rosso); Otevření pásem (ze spotů); Kde mě slyší (RBN) |
| Impostazioni (Nastavení) | Stanice; Údaje a kategorie tohoto závodu; Operátoři, každý se svou značkou; Průvodce nastavením při prvním spuštění ano/ne; Nové volby po aktualizaci ano/ne; Pásma tohoto pracoviště; Skrýt pásma, která toto pracoviště nepoužívá ano/ne; Modul VHF automaticky ve VKV závodech ano/ne; Transceiver, klíčovač a zvuk; Anténní rotátory; Síť; Makra a hlasové zprávy (s tlačítkem pro složku `voce`); **Banche dati** (Databáze: stáhnout cty.dat a MASTER.SCP, otevřít složku `dati`, seznam IOTA: stránka ke stažení a složka, znovu načíst databáze) |
| Aiuto (Nápověda) | Uživatelská příručka (Shift+F1; hledání v textu Ctrl+F, další výskyt F3), Příručka v PDF, Klávesové zkratky (Alt+H); Průvodce nastavením; Nové volby této verze; Pásma tohoto pracoviště; Změněné propozice, Zkontrolovat propozice nyní; Aktualizace programu (Zkontrolovat nyní, Nainstalovat nyní, Vrátit se k předchozí verzi, automatická kontrola, instalace při zavření, testovací verze); diagnostický soubor; O programu a poděkování; Podrobný protokol |

## 16. Klávesové zkratky

| Klávesa | Co dělá |
|---|---|
| Enter | ESM nebo uložení ve stylu CT (kapitola 5); po klepnutí do deníku se vrátí do pole značky |
| Ctrl+Enter | uloží, i když pole neprojde kontrolou; při neúplném soutěžním kódu se zeptá (kapitola 5) |
| Mezerník, Tab | další pole, včetně reportů; při volném zápisu mezerník v poli značky odděluje části |
| Shift+Tab | předchozí pole |
| Alt+V / Alt+Shift+V | přejde na přijatý / odeslaný report, s už vybranou druhou číslicí |
| Ins | jeho značka + soutěžní kód (na fone F5 + F2); s prázdným polem zopakuje soutěžní kód posledního spojení |
| + (i na numerické klávesnici) | styl CT: F3 (TU) a uloží |
| F1–F12 | makra CW/RTTY nebo hlasové zprávy |
| Esc | zastaví vysílání (i TUNE a frontu hlasových zpráv), ať je fokus kdekoli |
| Ctrl+F1 / Ctrl+F2 | další / předchozí druh provozu z těch v závodě (jako QARTest) |
| Alt+F1 / Alt+F2 | další / předchozí pásmo z těch, která patří do závodu i k tomuto pracovišti |
| Alt+F9 / Alt+F10 | rychlost CW −2 / +2 WPM |
| Ctrl+T | tune (jen v CW) |
| Ctrl+Home / Ctrl+End | první / poslední QSO v deníku |
| Alt+E | ukončí program; během závodu, při vysílání nebo s rozepsaným spojením se nejdřív zeptá (**Chiudi** (Zavřít) C, **Resta** (Zůstat) R) |
| Ctrl+A | zobrazí nebo skryje mapu pásma / cluster |
| Ctrl+O | hodiny provozu a přestávky (kapitola 5) |
| Ctrl+B / Ctrl+Shift+B | natočí rotátory pásma ke stanici / zastaví všechny rotátory |
| Ctrl+Shift+F | filtr transceiveru úzký / široký v CW, RTTY a SSB (kapitola 10) |
| Ctrl+Shift+N | potlačení šumu v SSB (RNNoise) zapnuto / vypnuto; slyšet jen ve sluchátkách připojených k PC (kapitola 9) |
| Alt+F3 | spot do clusteru pro značku v poli; s prázdným polem pro poslední spojení s jeho kmitočtem, není-li starší než 10 minut |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: vlastní značka na aktuálním kmitočtu (žádá potvrzení tam, kde program ví, že je to zakázané; v ostatních závodech si to ověřte sami) |
| Alt+T | příkaz pro cluster |
| Alt+N | poznámka k probíhajícímu QSO (zůstane v deníku) |
| Ctrl+Shift+S | upraví vybrané nebo poslední QSO (odeslané pořadové číslo) |
| Alt+R / Alt+S / Alt+Z / Alt+M | přenese do popředí panel Punti (body) (rate, souhrn, zóny, násobiče) |
| Ctrl+R | okno «Andamento del rate» (Průběh rate) (spojení za hodinu, nejlepších 60/10 minut, projekce, cíl) |
| Ctrl+M | okno násobičů podle pásma a druhu provozu |
| Alt+W | vymaže řádek zadávání |
| Alt+U | RUN / S&P |
| Ctrl+Q | vrátí se na kmitočet a druh provozu CQ, v RUN |
| Alt+A | v RUN zařadí napsanou značku do čekání a uvolní pole; od 50 MHz výše, pokud jste jí už odpověděli, ji zařadí mezi spojení k dokončení |
| Alt+D | ve skupině v IAC, s otevřeným **Copia dal log precedente** (Kopírovat z předchozího deníku): první stanice, kterou je třeba navázat znovu, jde do polí (kapitola 12) |
| Alt+O / Alt+P / Alt+X | když je zobrazené upozornění modulu VHF, pro první řádek: Jdi, Odpovědět, Přesunout, Zkusit znovu nebo Napsat do chatu / počkat 5 minut (jen skedy) / zavřít |
| Alt+Y / Alt+Shift+Y | přehraje posledních 30 přijatých sekund / uloží je do souboru (kapitola 9) |
| Alt+J, Alt+I | více operátorů: pracoviště v síti a zprávy, otevře a zavře (kapitola 12) |
| Alt+G | více operátorů: napíše zprávu všem pracovištím nebo jednomu |
| Ctrl+Shift+Z | vrátí poslední změnu deníku |
| Ctrl+Z | relace QTC (závody WAE): příjem, pak vysílání, pak zavřeno |
| Alt+Q | okno QTC pro WAE: příjem, nebo odeslání série mimo Evropu |
| Shift+Alt+Q | požádá o «QTC?» v CW nebo RTTY |
| Ctrl+K, Alt+K | v CW CW klávesnice; v RTTY pole volného textu |
| Ctrl+↑ / Ctrl+↓ | předchozí / další spot, který není duplicitní, nejistý ani skrytý filtry (přepne do S&P; ne při vysílání) |
| PgUp / PgDn | rychlost CW ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotátor na stanici |
| Alt+Shift+L | rotátor, dlouhá cesta |
| Delete (v deníku) | smaže vybrané spojení, po potvrzení |
| Alt+H | okno klávesových zkratek (také **Aiuto › Tasti rapidi**, Nápověda › Klávesové zkratky) |

**Comandi nel campo nominativo** (Příkazy v poli značky) (jako v QARTestu: napíšou se a potvrdí Enterem):

| Příkaz | Účinek |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | změní druh provozu |
| BM | zobrazí nebo skryje mapu pásma (= Ctrl+A) |
| RPT / NORPT | automatické CQ zapnuto / vypnuto: se zapnutým RPT v režimu RUN spustí F1 (nebo Enter s prázdným polem) CQ, které se samo opakuje po pauze 3 s od konce zprávy; zastaví se, jakmile napíšete značku, změníte kmitočet, klávesou Esc, jiným makrem, přechodem do S&P, když zpráva neodejde, nebo příkazem NORPT |
| RPTn | jako RPT s pauzou n sekund (např. RPT5), která zůstane jako nastavení |
| CWABBREV nebo CWA | zkrácené číslice v pořadovém čísle CW, každý příkaz přejde na další krok: žádné → 0 = T → 0 = T a 9 = N |
| NOCWABBREV nebo NOCWA | pořadové číslo CW číslicemi (599 zůstává 5NN) |
| LEADINGZERO nebo LZ / NOLEADINGZERO nebo NOLZ | pořadové číslo CW s úvodními nulami nebo bez nich (001 / 1) |
| IMPORTCAB | importuje deník Cabrillo, ADIF nebo EDI |
| RUN / MULT | tento počítač je RUN (TX1) nebo MULT (TX2); s jediným PC platí pro následující spojení, má-li kategorie dva signály |
| OPON | změní aktuálního operátora (jde do spojení, i do těch z WSJT-X); po otevření jiného deníku se vrátí operátor stanice. V IAC volí operátora skupiny, který vysílá pod svou značkou |
| CLEARLOG | smaže všechna spojení a QTC deníku poté, co pro potvrzení napíšete CANCELLA. Nejdřív vedle deníku vytvoří jeho kopii (zůstává posledních 5): pokud se kopie nepodaří, nic nesmaže. Při provozu více operátorů jen z hlavního pracoviště |
| SAVELOGX | kopie deníku do kořene jednotky X (jen Windows), např. SAVELOGE; pokud se nepodaří, oznámí to |
| číslo | QSY: kmitočet v kHz (nebo jen kHz v rámci aktuálního pásma) |

| Myš | Kde | Co dělá |
|---|---|---|
| klepnutí / pravé tlačítko | tlačítko druhu provozu | další druh provozu (na KV i RTTY) / všechny druhy provozu |
| pravé tlačítko | tlačítko F | otevře makro této klávesy, v používané sadě (RUN nebo S&P) |
| klepnutí | pásmo v pruhu | QSY na toto pásmo |
| klepnutí / Ctrl+klepnutí | stav zesilovače | OPER/STBY / reset poplachů |
| pravé tlačítko | stav zesilovače (SPE Expert) | panel zesilovače Expert |
| dvojklik | řádek deníku | úprava spojení |
| klepnutí / pravé tlačítko | stanice mezi spojeními «K dokončení» | obnoví kmitočet, druh provozu a pole / natočí anténu nebo ji odebere |
| klepnutí / pravé tlačítko | «↺ 30 s» ve spodní liště | přehraje posledních 30 sekund / uloží je do souboru |
| klepnutí | značka v Check partial | do pole značky |
| klepnutí | spot | QSY, druh provozu spotu, značka, S&P; druhé klepnutí na spot «UP 2» zapne split |
| klepnutí | značka «CQ» v band map | návrat k CQ, jako Ctrl+Q |
| klepnutí / Shift+klepnutí / pravé tlačítko | Testo ricevuto (přijatý text) | značka / soutěžní kód / písmena ↔ číslice |
| Ctrl+klepnutí | značka v Přijatém textu (CW a RTTY) | do čekání (kapitola 5) |
| pravé tlačítko | Přijatý text v CW, nebo mimo slova v RTTY | nabídka «Vymazat text» |
| pravé tlačítko | mapa pásma | odebere spot pod myší, spoty z pásma nebo všechny; «… je z…» |
| pravé tlačítko | řádek deníku | úprava spojení |
| Ctrl+pravé tlačítko | řádek deníku | nabídka pro to spojení: upravit, nepočítat, smazat, «… je z…», přehrát; a počet zobrazených řádků |
| pravé tlačítko | prázdná část deníku | počet zobrazených řádků; pro vybrané spojení: upravit, nepočítat, smazat, «… je z…», přehrát |
| klepnutí na − a +, kolečko | rychlost CW vedle TUNE | ±1 WPM |
| klepnutí, kolečko | vodopády | kapitoly 7 a 8 |

## 17. Propozice: měsíční kontrola a přiložené závody

### Přiložené závody

Definice jsou 435 souborů JSON v `data/contests/`; úplný seznam s kódem Cabrillo, druhy provozu a stavem pravidel je v `docs/CONTEST.md`. Každá definice vychází z oficiálních propozic; ty označené «da verificare» (k ověření; asi padesát) je třeba před závodem porovnat s propozicemi. Seznamy přípustných hodnot (provincie, státy, sekce, hrabství…) jsou v `data/lists/`; do téže složky lze přidat soubory `.sec` z N1MM a `.mlt` z QARTest.

### Měsíční kontrola

Jednou za měsíc, dvě minuty po spuštění a bez rušení, program stáhne oficiální stránky propozic (301 závodů má adresu) a porovná je s minulou kontrolou. První kontrola jen zaznamená výchozí stav.

- **Aiuto › Controlla adesso i regolamenti** (Nápověda › Zkontrolovat propozice nyní): kontrola ihned (několik minut).
- **Aiuto › Regolamenti cambiati…** (Nápověda › Změněné propozice…): datum poslední kontroly a závody, jejichž stránka se změnila; klepnutí na řádek otevře oficiální stránku. Propozice znovu zkontrolujte a v případě potřeby i body a násobiče.

Jsou-li nějaké propozice změněné, oznámí to zpráva ve spodní liště.

## 18. Problémy a diagnostické soubory

### Chyby

Neočekávaná chyba program nezavře: vysílání se zastaví, objeví se upozornění **Errore imprevisto** (Neočekávaná chyba) s důvodem a pokračuje se dál.

Chyby se zapisují do `errori.log` ve složce `diagnosi` profilu (**Aiuto › Apri cartella della diagnosi**, Nápověda › Otevřít složku diagnostiky). Nad 2 MB se soubor změní na `errori.log.1` a otevře se nový.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Nápověda › Vytvořit diagnostický soubor pro vývojáře…) uloží zip na zvolené místo, s obsahem:

- `sistema.txt`: verze, systém, procesory, AVX2, zvuk, DeepRTTY, DeepCW, závod, spojení, databáze, transceiver;
- `errori.log` (a `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: nastavení bez hesel, klíčů, e-mailů, uživatelů a adres.

Nic se neodesílá samo: zip pošlete sami, pokud chcete.

### Podrobný protokol

**Aiuto › Registro dettagliato › Acceso** (Nápověda › Podrobný protokol › Zapnuto) zapisuje do `dettaglio.log` (složka `diagnosi`), co program dělá, s časy a chybami. Ve výchozím stavu je vypnutý: zapněte ho, zopakujte problém a vytvořte diagnostický soubor. Ve stejné nabídce zvolíte témata (rádio, zvuk, síť, panadaptér, závod) a protokol smažete.

Téma **Všechny spoty a band map** zapisuje každý řádek z clusteru, zahozené spoty s důvodem, přesunuté stanice, značky SSB? a kliknutí. Je to hodně řádků: pokud je nepotřebujete, vypněte je.

Časy jsou v UTC a stejné řádky krátce po sobě se počítají. Zůstávají nejvýše 4 soubory po 5 MB. Hesla, klíče a e-maily se odstraní a lokátor se zkrátí na 6 znaků; volací značky a vyslané zprávy zůstávají.

Pokud se program neotevře, spusťte ho s `--verboso`: zaznamenává vše od prvního okamžiku, jen pro toto spuštění. Modul VHF zapisuje do `dettaglio-vhf.log`.

### Časté problémy

| Problém | Co dělat |
|---|---|
| «il PTT non è pronto» (PTT není připraveno) | port PTT chybí nebo transceiver neodpovídá: zkontrolujte kabel a **PTT** v Impostazioni › Radio (Nastavení › Transceiver). Při další zprávě to program zkusí znovu |
| «Hamlib non trovata» (Hamlib nenalezen) | Windows: Hamlib je v balíčku; Linux: nainstalujte `libhamlib4`; macOS: Hamlib z Homebrew; nebo zadejte **Cartella di Hamlib** (složka Hamlib) |
| «La porta del CAT è aperta da Hamlib» (port CAT je otevřen Hamlibem) | zapněte **Porta condivisa (ponte interno)** (sdílený port, interní můstek), abyste mohli používat DTR/RTS na stejném portu |
| «CAT ztracen», kmitočet červeně | transceiver neodpovídá: zkontrolujte kabel, napájení a port. Deník pokračuje; při prvním spojení potvrďte pásmo (kapitola 10) |
| «PTT nerozepnuto: zkontrolujte transceiver» | podívejte se, zda transceiver ještě vysílá, a je-li to nutné, vypněte ho; Esc to zkusí znovu. Často jde o vysokofrekvenční energii v kabelu USB (kapitola 10) |
| sériový port se v Linuxu neotevře | přidejte uživatele do skupiny `dialout` |
| RTTY v FSK nevysílá | zkontrolujte port a linku FSK, nebo zvolte AFSK |
| «WSJT-X non collegato» (WSJT-X nepřipojen) | port 2237 používá jiný program: použijte adresu multicast 224.0.0.1 |
| dekodér CW není k dispozici | zvukový vstup může být obsazen: program to zkusí 5krát; zkontrolujte zvukový **Ingresso** (vstup) |
| černé okno, blikání, zamrzání | **Disegno software** (softwarové vykreslování) v Radio, keyer e audio; nebo spusťte s `--render=software` (nebo `--render=wgl` pro OpenGL) |
| PC je s dekodérem C pomalé | odlehčený režim se sám zapne na PC bez AVX2 s 1–2 procesory; proměnná `YA_DEEPRTTY=low` ho vynutí, `full` ho vypne |
| «Nessuna banca dati» (žádná databáze) | zkopírujte Master.dta, MASTER.SCP nebo call history do složky `dati`, nebo stáhněte MASTER.SCP z nabídky |
| «Cluster non collegato» (cluster nepřipojen) | zvolte uzel a zapněte **Connetti all'avvio** (připojit při spuštění); je potřeba značka ve Stazione |

### Zkoušky bez transceiveru

Proměnné prostředí `YA_RTTY_WAV` a `YA_CW_WAV` s cestou k souboru WAV nahradí zvuk z transceiveru, v reálném čase a ve smyčce: slouží ke zkoušení dekodérů RTTY a CW bez transceiveru.

## 19. Licence a poděkování

YA-CONTEST je svobodný software: GNU General Public License v3.0 nebo novější (soubor `LICENSE`). Bez jakékoli záruky. Autor: IC8TEM.

| Část | Poděkování |
|---|---|
| Jádro RTTY | IonoTTY od OK2ZAW (GPL-3) |
| Dekodér C | DeepRTTY od e04, spouštěný jako v IonoSpotter |
| Dekodér a vodopád CW | CWKey od IZ0JNY (GPL-3), spoluvývoj IC8TEM; paleta z IP-TRX-CTRL od IC8TEM |
| DeepCW | síť od e04 (deepcw-engine, MIT), převod do C# IZ0JNY, s ONNX Runtime (MIT, Microsoft) |
| CAT a rotátory | Hamlib (LGPL-2.1) |
| Rotátory a CALL3 | nápady a ovladače z YA-ROT od IC8TEM |
| Síťové Icomy | převzato z wfview (GPL-3), který vychází z kappanhang (HA2NON, ES1AKOS, W6EL) |
| Scope Kenwood a Yaesu | příručky příkazů Kenwood; formáty (jen data) z wfview a n1mm-scope-bridge od N0RC (GPL-3), Yaesu_ACC_Spectrum od MM5AGM (GPL-3), open890 a ts890-n1mm-spectrum od G4IVV (MIT) |
| Vzdálená stanice IP-TRX-CTRL | protokol, šifrování, párování, kodek a scope Icom převzaty z IP-TRX-CTRL od IC8TEM (AGPL-3.0, autorem znovu použito v YA-CONTEST pod GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), podle libopus od Xiph.Org a dalších |
| Italab | z PC Controller 1K od IC8TEM |
| Poděkování | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Zvuk | miniaudio |
| Potlačení šumu v SSB | RNNoise 0.1.1 od Jean-Marca Valina, Xiph.Org a Mozilla (BSD-3-Clause, soubor `RNNOISE-BSD.txt`) |
| Země | cty.dat od AD1C (country-files.com) |
| Zóny CQ a ITU | HB9HIL/hamradio-zones-geojson (MIT) |
| Mapa statistik | pobřeží a hranice Natural Earth (volné dílo); styl mapy a call area z YA-PROP od IC8TEM (GPL-3), oblasti odvozené z webu Tima Makinse EI8IC |
| Odesílání do QLog | formát databáze a zpráv UDP odvozený z kódu QLog od OK1MLG (GPL-3) |
| Rozhraní | Avalonia (MIT); písma Inter a Roboto Mono (SIL Open Font License) |
| Nápady pro RTTY | MMTTY (AFC, ATC, vodopád), 2Tone od G3YYD (raised cosine, potlačení jednoho tónu, Repeat Match) |
| Hlasové zprávy | jako WavPTT |
| Modul VHF | chat ON4KST a aircraft scatter z NBMODES-IC8TEM (GPL-3, IC8TEM); formát protokolu ON4KST z KST4Contest od DO5AMF (GPL-3); formát UDP AirScoutu od DL2ALF; pásma ze jména v chatu, nápad a příklady z wtKST od DL2ALF a DL8AAU (GPL-3); terén Copernicus DEM (DLR, Airbus, EU/ESA) |
| Inspirace | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Pravidla závodů | z oficiálních propozic pořadatelů |

**Aiuto › Informazioni e crediti** (Nápověda › O programu a poděkování) zobrazí verzi a poděkování přímo v programu.

## 20. Modul VHF: chat ON4KST a aircraft scatter

Modul VHF je druhý program, **YA-CONTEST-VHF**, určený pro druhou obrazovku při závodech VHF/UHF. Instaluje se spolu s YA-CONTEST (v nabídce Start: «YA-CONTEST VHF»), ale spustí se jen tehdy, když YA-CONTEST už běží: jinak zobrazí upozornění a zavře se. Otevřený může být vždy jen jeden: když ho otevřete znovu, upozornění vám řekne, že už běží. Hlavní program tak zůstává lehký. Ve VKV závodech, které používají některé z pásem tohoto pracoviště, se otevře sám, aniž by převzal klávesnici, a zavře se spolu s programem. V závodech, které mají i KV pásma, se otevře, až když transceiver přejde na některé z oněch pásem od 50 MHz výše. Když ho zavřete sami, nevrátí se, dokud nezměníte závod. Otevřít ho lze i z **Visualizza › Apri il modulo VHF** (Zobrazení › Otevřít modul VHF); vypíná se z **Impostazioni › Modulo VHF da solo nei contest VHF** (Nastavení › Modul VHF automaticky ve VKV závodech).

> ℹ Poznámka: Spojení mezi oběma programy je místní (127.0.0.1, port 12071). Zapíná se v **Impostazioni › Rete… › Collegamento modulo VHF** (Nastavení › Síť… › Spojení s modulem VHF) (ve výchozím stavu zapnuto).

### Co přebírá z YA-CONTEST

- vaši značku a lokátor, závod a jeho pásma;
- deník: s kým už jste spojení navázali a na kterých pásmech;
- pásmo transceiveru;
- značku, kterou píšete do pole: je-li v chatu, stane se vybranou stanicí.

Z modulu můžete vybranou značku poslat do YA-CONTEST (**Metti nel campo** (Vložit do pole) nebo dvojklik na uživatele) a natočit k ní rotátor (**Gira il rotore** (Natočit rotátor)); ze skedů také kmitočet a druh provozu (viz **Sked** níže). Lokátor se vloží jako navržený, k potvrzení. Je-li v polích úplné a nezapsané spojení, první příkaz upozorní a druhý se provede; při vysílání se příkaz neprovede.

### Průvodce modulu VHF

**Procedura guidata** (Průvodce), vedle **Impostazioni…** (Nastavení…), nastaví modul po jednotlivých stránkách: spojení, chat, upozornění, letadla, anténa, poslechová obchůzka, terén a tropo, panadapter, nepovinné funkce. Ukazuje jen stránky užitečné pro pásma závodu a připojená zařízení; **Mostra tutto** (Zobrazit vše) je ukáže všechny.

- **Avanti** (Další) stránku potvrdí a uloží; **Salta** (Přeskočit) ji nechá, jak byla.
- **Finisci dopo** (Dokončit později) (nebo Esc) skončí a ponechá to, co jste potvrdili; **Annulla** (Zrušit) vrátí vše, jak bylo.
- **Prova la chat** (Vyzkoušet chat) a **Prova le fonti** (Vyzkoušet zdroje) se spustí jen klepnutím.
- Poprvé ho navrhne řádek nahoře, nikdy během závodu: **Comincia** (Začít) ho otevře, **Togli questa riga** (Odebrat tento řádek) řádek navždy odstraní.

### Chat ON4KST

Je potřeba účet na on4kst.org (značka a heslo). Zadejte je v **Procedura guidata** (Průvodce) nebo v **Impostazioni…** (Nastavení…) modulu; heslo se přenáší nešifrovaně, použijte proto takové, které je jen pro chat. Místnost se vybere sama podle pásma (50/70 MHz, 144/432 MHz, mikrovlny…) nebo ručně a je vždy napsaná ve stavovém řádku. Když změníte pásmo a je potřeba jiná, objeví se **Passa a …** (Přejít do …): místnost se změní, jen když ho stisknete.

- Vlevo zprávy: oranžově ty pro vás, žlutě ty od vybrané stanice, šedě vaše.
- Vpravo uživatelé s lokátorem, vzdáleností IARU v km, azimutem, příštím oknem aircraft scatter (✈) a pásmy, kde už je spojení. **Zeleně** ti, s nimiž je na aktuálním pásmu ještě třeba navázat spojení, **šedě** ti, s nimiž už je; kurzívou nepřítomní. **Nascondi già collegati** (Skrýt již navázaná) je odstraní ze seznamu. Mnozí píší pásma do jména («Ronny 2m-9cm», «23/13/6/3», «SWL»): modul je ukazuje za znakem «+» a **světle modře** ty, kdo uvádějí jen jiná pásma. Nad seznamem zvolíte pořadí (značka, azimut, vzdálenost), největší vzdálenost v km, **Nascondi assenti** (Skrýt nepřítomné) a **Solo questa banda** (Jen toto pásmo); kdo žádná pásma neuvádí, zůstává v seznamu vždy.
- **Enter** zprávu odešle; je-li zapnuto **Diretto a …** (Přímo pro …), stane se z ní «/cq NOMINATIVO …» jen pro stanici napsanou vedle. Tuto značku měníte vy výběrem stanice; během psaní se sama nemění, ani když v YA-CONTEST vložíte do pole jinou značku.
- **Tlačítka připravených zpráv** (Sked teď, Volám vás, Čekejte, Díky…) napíšou text do řádku: přečtete si ho a odešlete sami. Mění se v **Impostazioni…** (Nastavení…), jedno na řádek, «nápis | text», nejvýše 12; v textu platí `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` a `{TIME+10}`. Prázdný seznam = žádné tlačítko.
- Jsou-li v závodě ve zprávě údaje o spojení (report s číslem nebo lokátorem), upozornění to oznámí, protože mnohé propozice je zakazují předávat v chatu; k odeslání je potřeba druhý Enter.
- Když čtete starší zprávy, seznam se neposouvá: **↓ N nuovi** (↓ nové: N) přejde na konec.
- Když vám někdo napíše nebo chat vypadne, objeví se žlutý pruh i v YA-CONTEST: **Rispondi** (Odpovědět) (Alt+O) připraví odpověď. Je-li v poli už zpráva pro jinou stanici, zůstane tam a modul to oznámí: odešlete ji nebo smažte, pak odpovězte.

> ⚠ Upozornění: Modul nikdy nepíše do chatu sám: každá zpráva odchází od vás.

### Sked

Pod uživateli je panel **Sked**. Modul čte zprávy mezi vámi a jinou stanicí (přímé nebo veřejné s vaší značkou) a rozpoznává návrhy skedů s kmitočtem a časem, například «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Rozumí slovům skedů (návrhy, potvrzení, «díky za QSO», odmítnutí, «za 5 minut», «teď») v angličtině, italštině, němčině (i švýcarské, rakouské a lucemburské), francouzštině (i belgické), nizozemštině/vlámštině, dánštině, švédštině, norštině, islandštině, finštině, estonštině, lotyštině, litevštině, polštině, češtině, slovenštině, slovinštině, chorvatštině, srbštině, bosenštině, černohorštině, makedonštině, bulharštině, ruštině, ukrajinštině, běloruštině, rumunštině, maďarštině, albánštině, řečtině, turečtině, španělštině, katalánštině, galicijštině, baskičtině, portugalštině, maltštině, irštině, velštině, gruzínštině a arménštině (i psaných latinkou a bez diakritiky). Pro každý sked: čas UTC, značka, lokátor (ze zprávy nebo ze seznamu uživatelů), kmitočet, pásmo, druh provozu a stav.

| Stav | Kdy |
|---|---|
| proposto (navržen) | jedna ze dvou stanic navrhla kmitočet a čas |
| confermato (potvrzen) | přišlo «ok», «cfm», «rr», «va bene»… (i ve stejné zprávě jako návrh) |
| fatto (hotovo) | spojení s tou stanicí na tom pásmu je v deníku YA-CONTEST, nebo v chatu přišlo «tnx qso» |
| scaduto (prošlý) | od dohodnutého času uplynulo 15 minut bez spojení |
| annullato (zrušeno) | jeden z obou se v chatu vzdal |

- Tři minuty předtím (mění se v **Impostazioni…** (Nastavení…)) a v daný čas se objeví žlutý pruh, zde i v YA-CONTEST, který zůstane, dokud neodpovíte: **Vai** (Jdi) (Alt+O), **Aspetta** (Počkat) 2, 5 (Alt+P) nebo 10 minut, nebo ✕ (Alt+X). Řádek skedu **zoranžoví** a v daný čas na dvě minuty **zfialoví**. Se zaškrtnutým **Suono** (Zvuk) zazní i systémový výstražný zvuk.
- Upozorňují potvrzené skedy a návrhy ostatních, ne vaše pozvání bez odpovědi: ta zůstanou žlutě a zmizí 5 minut po daném čase.
- Upozornění se objeví i tehdy, když jsou dva skedy méně než 5 minut od sebe, nebo když po 5 minutách spojení není: **Sposta …** (Přesunout …) a **Riprova…** (Zkusit znovu…) připraví zprávu, odešlete ji vy.
- **Vai** (Jdi) (nebo dvojklik na řádek, nebo Enter): YA-CONTEST přejde na kmitočet skedu (skutečný: o transvertor se postará program), nastaví druh provozu, vloží značku a lokátor do pole a se zapnutým **Gira il rotore** (Natočit rotátor) a nastaveným rotátorem natočí anténu ke stanici. **Shift+klepnutí** na Vai (nebo položka nabídky pravého tlačítka) natočí po dlouhé cestě. Při vysílání **Vai** nedělá nic a upozornění zůstane.
- **Nuovo…** (Nový…), **Modifica…** (Upravit…) a **Elimina** (Smazat) (nebo klávesa Del) slouží pro skedy domluvené hlasem, telefonem nebo v jiném chatu. Pravým tlačítkem lze také změnit stav.
- Skedy se ukládají pro každou relaci, do složky `sked` v profilu: při opětovném otevření stejného deníku najdete seznam znovu.

> ℹ Poznámka: Rozpoznávání je opatrné: zpráva bez kmitočtu v pásmech závodu, nebo bez času či slova skedu (sked, QRV, pse, try, ok…), nevytvoří nic. Pokud sked chybí, přidejte ho pomocí **Nuovo…** (Nový…).

### Aircraft scatter

Po výběru stanice modul hledá letadla, která v příštích 15 minutách přeletí nad rádiovým horizontem obou stanic poblíž trasy (koridor 25 km). U každého ukáže začátek, trvání, let, letovou hladinu, vzdálenost od trasy a elevaci z vašeho pohledu a z pohledu DX. Fialově okna otevřená právě teď, červeně ta, která se otevřou do 3 minut. **Testo AS in chat** (Text AS do chatu) připraví zprávu s časem nejsilnějšího odrazu mezi 2. a 15. minutou, kterou si přečtete a odešlete; řádek **Da proporre** (K navržení) řekne, které letadlo a v kolik hodin.

**Upozornění na odraz.** Minutu před nejsilnějším odrazem směrem ke zvolené stanici se objeví upozornění, bez zvuku: **Scrivi in chat…** (Napsat do chatu…) (Alt+O) připraví zprávu. Anténa ani transceiver se nepohnou. Vypíná se v **Impostazioni…** (Nastavení…), oddíl **Avvisi** (Upozornění).

**Zona forte** říká, kolik sekund letadlo letí velmi blízko spojnice obou stanic, kde je odraz mnohem silnější: v polovině trasy 650 km je to asi 5 km na každou stranu na 144 MHz a 1,7 km na 432 MHz. **Riflessi laterali (beta)**, zapíná se v nastavení, pomáhá, když přímou linii uzavírá hora: vypíše letadla mimo linii, která vidí obě stanice. Oba musíte mířit na letadlo, ne na druhou stanici; kliknutí na řádek otočí vaši anténu. Ztráta má dva odhady, optimistický a opatrný, protože měření zatím chybí. Hory se počítají jen s terénem Copernicus; při aktivním AirScoutu se seznam nezobrazí.

**Rain scatter a FM.** Na mikrovlnách, když se signál odráží od deště, přichází hlas v SSB často rozmazaný: v FM bývá obvykle lépe rozumět. Propozice IARU Regionu 1 dovolují CW, SSB a FM; jiné závody omezují FM na některá pásma a program upozorní jen tam, kde není povolena (v Contest Romagna platí od 10 GHz výše). Report odraženého signálu lze zakončit «s», například 59s; «a», pokud přichází přes auroru.

Zdroje letadel, zkoušené v tomto pořadí:

| Zdroj | Co je potřeba |
|---|---|
| server VRS (Virtual Radar Server) | adresa, uživatel a heslo; **Importa il file .feed di AirScout** (Importovat soubor .feed z AirScoutu) je načte ze souboru, který už používáte s AirScoutem |
| airplanes.live | klíč API (tarify jsou dnes placené) |
| adsb.fi | nic: otevřená data, jen pro osobní použití |
| OpenSky | client_id a client_secret vašeho účtu; dotazy spotřebovávají denní kredity |

Přihlašovací údaje zůstávají v souboru `modulo-vhf.json` vašeho profilu, na tomto počítači: nedostanou se do deníků ani do diagnostických souborů.

### AirScout

Používáte-li AirScout od DL2ALF, zapněte jeho server v nastavení AirScoutu (UDP, port 9872): modul se ho zeptá na trasu k vybrané stanici a ukáže nejbližší letadla s jejich «potenciálem» (100 = užitečné teď, 50 = může se stát užitečným). **Mostra in AirScout** (Zobrazit v AirScoutu) otevře trasu v jeho mapě. Pokud AirScout neodpoví 30 sekund, modul použije vnitřní výpočet.

### Terén (Copernicus)

Bez AirScoutu umí modul ověřit i přímou viditelnost přes terén, vaši i DX k letadlu, pomocí digitálního modelu Copernicus (GLO-90, asi 90 m; GLO-30 na požádání). Dlaždice se stahují jen tehdy, zapnete-li **Scarica il terreno Copernicus** (Stáhnout terén Copernicus), a jen podél trasy; zůstávají ve složce `dem` profilu. V paměti zabere terén nejvýše 300 MB. V **Impostazioni…** (Nastavení…), u položky **Terreno sul disco** (Terén na disku), vidíte, kolik místa zabírá, a tlačítkem **Svuota** (Vyprázdnit) ho smažete (první klepnutí žádá o potvrzení); potřebné oblasti se stáhnou znovu. Výška vaší antény se zapisuje v **Procedura guidata** (Průvodce) nebo v **Impostazioni…** (Nastavení…), kde je i činitel k (výchozí 4/3).

> ℹ Poznámka: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### Nástroje VHF: Tropo, Ve svazku, Vícepásmově, MS / EME

Dole, vedle záložky **Aircraft scatter**, je pět pomocných záložek pro závod. Nastavení je na konci **Impostazioni…** (Nastavení…) modulu, v části «Strumenti VHF» (Nástroje VHF). První, **Směrování**, říká, kam se vyplatí natočit anténu: sečte kilometry stanic, které v každém směru zbývá navázat (chat ON4KST, cluster, skedy na nejbližších 10 minut a s malou vahou databáze lokátorů), a nedávno poslouchané směry posune níž. **Natočit** nebo kliknutí na růžici tam natočí anténu. **Poslechová obchůzka** přechází z jednoho směru na druhý s časy, které napíšete (azimut/sekundy, např. `325/60, 0/60`), se směry převzatými **Z nejlepších směrů** nebo **Z nejobsazenějších čtverečků**: čeká, když vysíláte nebo je v poli značka, a pozastaví se, když anténu natočíte jinak. Zastávky v zakázaných sektorech se přeskakují. Když voláte CQ, anténa se sama nepohne, ani v pauzách, a obchůzka se rozběhne znovu minutu po posledním CQ. S **Otáčet i při volání CQ, každých N CQ** (ve výchozím stavu vypnuto, N = 3) udělá N CQ na směr, po posledním poslouchá celou pauzu a pak se otočí; automatické CQ čeká, až anténa dojede, nejvýše minutu a půl. Stisknete-li F1 sami, CQ odejde hned. U každé zastávky je město a 6znakové čtverečky s nejvíce stanicemi v tom směru (např. «Roma JN61FU 23, JN61GV 23»), spočítané v databázi robota IARU (iaru.oevsv.at) do 750 km od vás; vzdálenost se mění v **Čtverečky do km**. **Všechny čtverečky** otevře úplný seznam, čtverec po čtverci a pro všechny země: kliknutím tam natočíte anténu. Pod tím jsou kroky po **±1, ±2, ±5 a ±10** stupních, **volné otáčení** oběma směry a **STOP**. Se **Zohlednit předpověď tropo** mají stanice vzdálené přes 200 km větší váhu tam, kde je tropo otevřené. Platí od 144 MHz výše; na 50 a 70 MHz s vlastním zaškrtávacím políčkem; na KV je vypnuto. Bez rotátoru zůstává jako připomínka k ručnímu natáčení.

**Tropo** — předpověď troposférického šíření na příštích 72 hodin, počítaná jádrem **LIVETROPOVHF** od IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): mapy tropo indexu Williama Hepburna (dxinfocentre.com) a F5LEN (tropo.f5len.org) se čtou barvu po barvě a vzorkují se podél ortodromy z vašeho lokátoru směrem k hlavním zemím (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, severní Afrika…). V poli vedle tlačítka **Obnovit** se volí zdroj: obě mapy nebo jen jedna, případně **vlastní (GFS)**, která je výchozí: předpověď «Propria» z LIVETROPOVHF, kterou modul počítá z profilů modelu GFS (NOAA). Pokrývá asi 1000 km kolem vašeho 4znakového čtverce, po 3 hodinách na 3 dny, se stejným indexem od 0 do 10, pro 144 MHz. Stáhne asi 1,5 MB za minutu a půl, je-li stahování zapnuté, při každém novém běhu modelu (čtyři denně); když NOAA neodpovídá, zkusí Open-Meteo. Tenké dukty blízko země jí mohou uniknout.

- Tabulka má jeden řádek pro každý směr (azimut a vzdálenost) a jeden sloupec každých 6 hodin; číslo je průměrný index na trase, v barvách Hepburnovy legendy. «Fino a» (Až do) je vzdálenost, do které průměr zůstává na 3 nebo výš.
- Růžice vlevo ukazuje stejné směry v čase zvoleném v **Ora** (Čas): barevný paprsek sahá tak daleko, kam zůstává dukt otevřený.
- Nahoře nejlepší předpovídané otevření, s azimutem, na který natočit anténu, a pásmy, která zkusit (index 2–4: 144; 4–6: i 432; 6–8: i 1296; od 8: dukt, i mikrovlny), omezenými na pásma závodu.
- Klepnutí na řádek (nebo na paprsek): podrobnosti a **Gira il rotore** (Otočit rotátor) tím směrem.
- Mapy se stahují stejně jako v LIVETROPOVHF (stejné stránky, stejné soubory, každých 6 hodin) a uchovávají se ve složce `tropo` profilu: při novém otevření modulu do 6 hodin se znovu nestahují. Když linka v půlce vypadne, zůstanou pro chybějící hodiny předchozí mapy a po hodině se to zkusí znovu. Pokud zadáte složku nainstalovaného **LIVETROPOVHF** a jsou v ní čerstvé mapy (složka `Dati`), modul použije ty a nic nestahuje; **Apri LIVETROPOVHF** (Otevřít LIVETROPOVHF) spustí program pro úplnou mapu a spoty v reálném čase.

**Mappa tropo** (Mapa tropo), tlačítko nahoře v modulu, otevře okno s předpovědí, kterou YA-CONTEST počítá z dat meteorologického modelu GFS. Barvy jdou od «slabé» po «velmi silné»: šipkami procházíte příštích 24 hodin, tlačítky nahoře měníte pásmo. Okno neodebírá klávesnici poli spojení a umístíte ho, kam chcete.

Jakmile se otevře, modul sám hledá dukty, tedy vrstvy vzduchu, které nesou signál daleko. Zelená čára k některé zemi: pravděpodobný dukt; oranžová: možný; fialová čárkovaná: nedostatek dat; tenká šedá: žádný dukt. Zelená nebo oranžová čárkovaná čára znamená, že dukt přijde později, v hodinách napsaných pod názvem země. Po klepnutí na některou zemi dole čtete, mezi jakými výškami dukt leží, zda je vaše anténa uvnitř, ve kterých hodinách (UTC) a na kterých pásmech. **Gira a…** (Natočit na…) natočí anténu; sama se nikdy nepohne.

Poprvé jsou ke stažení dat potřeba asi dvě minuty a stahování můžete zrušit; potom nejvýše jednou za 6 hodin. V **Impostazioni…** (Nastavení…), v části «Strumenti VHF» (Nástroje VHF), vypnete tlačítko, automatické hledání nebo stahování a napíšete výšku terénu: je-li prázdná, platí výška z už staženého terénu, nebo pokud chybí, výška z modelu, která může být u pobřeží a hor daleko od skutečnosti. Buňky sítě mají asi 100 km: předpověď říká, kde to zkusit, spojení nezaručuje.

> ℹ Poznámka: Index je modelová předpověď: vždy ho ověřte pomocí majáků a spotů z clusteru.

**Nel fascio** (Ve svazku) — kdo je právě uvnitř laloku antény. Azimut přichází z rotátoru YA-CONTEST (s **Segui il rotore** (Sledovat rotátor)); bez rotátoru ho zvolíte ručně. Šířka svazku pro každé pásmo se nastavuje v **Impostazioni…** (Nastavení…) (výchozí 30° na 144, 20° na 432, 12° na 1296). Dokud je modul otevřený, platí i pro upozornění «mimo svazek» v YA-CONTEST.

- Zdroje: uživatelé chatu ON4KST (tučně), spoty z clusteru od 50 MHz výš s lokátorem (z komentáře nebo z databází), databáze lokátorů (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, ze stejných složek jako YA-CONTEST).
- Šedě ti, s nimiž už máte spojení na aktuálním pásmu, oranžově s ★ nové čtverce; dole seznam nových čtverců v tom směru. Řazení podle bodů (nejdřív nové) nebo podle vzdálenosti.
- Klepnutí na řádek vloží značku a lokátor do pole YA-CONTEST.

**Multibanda** (Vícepásmově) — po každém spojení se zobrazí vyšší pásma závodu s touto stanicí: již navázaná nebo zbývající, kde se jeví jako aktivní (chat ON4KST právě teď, databáze EME/GHz, deníky předchozích závodů ve složce deníků) a body (km IARU). Klepnutím na pásmo připravíte zprávu (výchozí «QSY 432.200?», lze upravit). **Invia in chat e crea gli sked** (Poslat do chatu a vytvořit skedy) ji pošle soukromě v chatu ON4KST a přidá do seznamu Sked jednu položku pro každé zbývající pásmo (první za 3 minuty, pak každé 3); **Solo sked** (Jen skedy) do chatu nepíše. Pásma, která stanice uvádí ve jménu v chatu, jsou označena «dichiarata in chat» (uvedeno v chatu).

**MS / EME** — napište lokátor protistanice (nebo vyberte stanici v chatu).

- Vlevo nejbližší maxima hlavních meteorických rojů (Kvadrantidy, Lyridy, Eta Akvaridy, denní Arietidy a Zeta Perseidy, Jižní Delta Akvaridy, Perseidy, Drakonidy, Orionidy, Leonidy, Geminidy, Ursidy), s datem počítaným každý rok ze sluneční délky a ZHR z kalendáře IMO (International Meteor Organization). Klepnutím na roj ho vyberete.
- Uprostřed, hodinu po hodině, poloha radiantu viděná ze středu trasy a odhad výtěžnosti (nejlepší hodiny žlutě): radiant musí být nad obzorem, nejlépe ve střední výšce a stranou od trasy. Strana říká, kam posunout anténu o několik stupňů.
- Vpravo Měsíc (azimut a elevace od vás a od protistanice) a okna EME na příštích 48 hodin, tedy kdy je Měsíc nad minimální elevací (výchozí 5°) z obou stanic. Poloha Měsíce pochází z LIVETROPOVHF (přesnost asi 0,3°). Nahoře je také Doppler vaší ozvěny a Doppler s protistanicí a tlačítko **Sledovat Měsíc**, které ho nechá sledovat rotátorem v YA-CONTEST (kapitola 10, «Rotátory»).

### Panadapter v modulu VHF

Záložka **Panadapter** (dole, vedle **Aircraft scatter**) ukazuje stejný panadapter jako YA-CONTEST — spektrum, vodopád, zoom, pevnou stupnici, barvy, štítky z clusteru, chat ON4KST (fialově) a skimmer — ale na druhé obrazovce, spolu s chatem. **Stacca in una finestra** (Oddělit do okna) ho přesune do samostatného okna; po jeho zavření se vrátí do záložky.

- **SDR používá vždy jen jeden program.** **Apri il panadapter** (Otevřít panadapter) si vyžádá SDR od YA-CONTEST: tam se panadapter (a příjem CW ze SDR) zavře a SDR se otevře v modulu. Když panadapter v YA-CONTEST znovu otevřete, modul svůj zavře a SDR se vrátí hlavnímu programu; zavřením modulu se SDR uvolní. Chcete-li SDR nechat vždy v hlavním programu, zrušte zaškrtnutí **Panadapter nel modulo VHF** (Panadapter v modulu VHF) v **Impostazioni › Radio, keyer e audio… › Panadapter** (Nastavení › Transceiver, klíčovač a zvuk… › Panadapter): modul dostane odmítnutí s důvodem.
- **Zdroj a nastavení** (SDRplay, IC-7610, TCI nebo ExtIO, zesílení, transvertor, mf výstup transceiveru, posun a inverze IC-7610, kanály a práh skimmeru) zůstávají ta z YA-CONTEST: modul je dostává spolu se spojením. V modulu se volí jen rychlost vodopádu, průměrování, barvy, stupnice, spoty a skimmer.
- **Klepnutí provádí YA-CONTEST**: klepnutí = QSY, pravé tlačítko = split (TX na klepnutém kmitočtu; pravé tlačítko na červené čáře = split vypnutý), klepnutí na štítek = QSY a značka do pole jako v band map. Platí stejná pravidla jako v hlavním programu: žádné vysílání v úsecích majáků, žádný příkaz během vysílání.
- **Skimmery CW a RTTY**: běží v modulu na I/Q, které modul dostává, každý má své zaškrtávací pole; značky jdou do band map YA-CONTEST (SKM, majáky jantarově) a vracejí se na panadapter jako štítky.

**IC-7610 nad 50 MHz.** IC-7610 přijímá do 60 MHz (KV a 6 m). Od 4 m výš (70, 144, 432 MHz…) je třeba transvertor transceiveru (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Nastavení › Transceiver, klíčovač a zvuk… › Transvertor › Tabulka podle pásem…)): stupnice pak ukazuje skutečný kmitočet (mezifrekvence + oscilátor) a klepnutí se vracejí na mezifrekvenci. Pokud transvertor chybí, nebo jeho oscilátor nedostane pásmo do rozsahu transceiveru, místo stupnice se objeví upozornění «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 nad 50 MHz: je třeba transvertor … pro pásmo …) s tlačítkem **Apri le impostazioni…** (Otevřít nastavení…) (otevře záložku Transverter v YA-CONTEST); skimmer se zastaví, dokud stupnice není skutečná. Stejné pravidlo platí i v panadapteru YA-CONTEST.
