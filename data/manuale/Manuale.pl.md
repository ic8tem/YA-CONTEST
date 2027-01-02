# YA-CONTEST - Instrukcja obsługi

## 1. Czym jest YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") to program do prowadzenia logu w krótkofalarskich zawodach KF i UKF, napisany przez IC8TEM. Działa w systemach Windows (od Windows 7 SP1 do Windows 11), Linux i macOS, w C# z .NET 8 i Avalonia. Jest wolnym oprogramowaniem: GNU General Public License v3.0 lub nowsza.

Program ma **jedno okno**, które dopasowuje się do ekranu: od laptopa 1024×768 po monitor 1920×1080 i większy. W oknie znajdują się log, pole znaku z wymianą, makra F1–F12, check partial, punktacja, klaster, mapa, tekst odebrany w RTTY i CW z wodospadem oraz panel QTC w WAE.

Co robi, w skrócie:

| Część | Co zawiera |
|---|---|
| Zawody | 435 definicji zawodów w `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE z QTC, zawody RTTY, UKF IARU i ARI, QSO party…); importuje się też definicje UDC z N1MM |
| Punktacja | w czasie rzeczywistym: duplikaty, mnożniki, status znaku na każdym paśmie, odległości i azymuty, tempo (rate), ODX |
| Wprowadzanie | Enter w trybie ESM jak w N1MM albo w stylu CT/QARTest, check partial (Master.dta, MASTER.SCP), N+1, call history, lokatory, kontrola wymiany przed zapisem |
| Radio | CAT przez Hamlib (port COM/USB z wewnętrznym mostkiem albo rigctld), radia sieciowe Icom i Kenwood TS-890/TS-990 z dźwiękiem przez LAN, PTT, TUNE |
| CW | WinKeyer, linie DTR/RTS, ton audio lub CW przez CAT; dekoder CW z poziomym wodospadem i DeepCW; klawiatura CW |
| RTTY | odbiór silnikiem IonoTTY (dekodery A, B i C = DeepRTTY), pionowy wodospad jak w MMTTY, AFC, ATC, wyciszenie jednego tonu, Repeat Match; nadawanie AFSK lub FSK |
| SSB | komunikaty głosowe WAV przetwarzane jak w WavPTT (głośność, filtr, kompresor), głos składany litera po literze, TCI |
| Urządzenia peryferyjne | wzmacniacze (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotory (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Sieć | klaster telnet ze skimmerami, UDP jak w N1MM, WSJT-X/JTDX/MSHV, wynik online, Club Log, QRZ.com, praca wielooperatorska z blokadą nadawania (interlock) |
| Eksport | Cabrillo 3, ADIF, EDI (jeden plik na pasmo), CSV, etykiety QSL, podsumowanie; import Cabrillo, ADIF i EDI |
| Bezpieczeństwo logu | każde QSO od razu zapisywane na dysk, cofanie, kopia zapasowa w folderze |

**Główne podziękowania.** Silnik RTTY: IonoTTY autorstwa OK2ZAW (GPL-3). Dekoder C: DeepRTTY autorstwa e04. Dekoder CW: CWKey autorstwa IZ0JNY (GPL-3), współtworzony z IC8TEM; DeepCW autorstwa e04 (MIT) z ONNX Runtime. CAT i rotory: Hamlib (LGPL). Protokoły rotorów i CALL3 z YA-ROT autorstwa IC8TEM. Icom w sieci: przeniesione z wfview. Kraje: cty.dat autorstwa AD1C. Granice stref CQ i ITU: HB9HIL (MIT). Interfejs: Avalonia; czcionki Inter i Roboto Mono. Inspiracja: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). Pełna lista jest w rozdziale 19.

> ⚠ Ostrzeżenie: Reguły zawodów oznaczone na liście zawodów «da verificare» (do sprawdzenia) należy przed zawodami porównać z oficjalnym regulaminem.

## 2. Instalacja i pierwsze uruchomienie

### Pakiety

Nie trzeba instalować .NET: każdy pakiet zawiera już wszystko.

| Pakiet | System | Uwagi |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bit | Hamlib w zestawie, z DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bit | instalator tego samego pakietu |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bit | Hamlib w zestawie, z DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib w zestawie, z DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 i nowsze, 32 bit | .NET 6, Hamlib w zestawie, **bez DeepCW**. Połączenia z internetem używają TLS 1.2: niewypróbowane w Windows 7 |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 i nowsze | instalator tego samego pakietu. Połączenia z internetem używają TLS 1.2: niewypróbowane w Windows 7 |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 i nowsze, 64 bit | .NET 6, Hamlib w zestawie, **bez DeepCW**. Połączenia z internetem używają TLS 1.2: niewypróbowane w Windows 7 |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bit | Hamlib z pakietu `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib z pakietu `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib z pakietu `libhamlib4`, **bez DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **bez DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib z Homebrew; aplikacja niepodpisana |

Pakiety znajdują się na stronie *Releases* projektu w serwisie GitHub.

**Windows.** Z plikiem zip: rozpakuj folder i uruchom `YA-CONTEST.exe`. Z instalatorem: przejdź przez kolejne strony (włoski, angielski lub hiszpański); możesz wybrać ikonę na pulpicie. Instalator prosi o uprawnienia administratora albo o instalację tylko dla ciebie.

**Ostrzeżenie Windows przy pierwszej instalacji.** YA-CONTEST dla Windows nie ma płatnego podpisu cyfrowego. Za pierwszym razem Windows może pokazać «System Windows ochronił ten komputer» z napisem «Nieznany wydawca». Pobieraj program tylko z oficjalnej strony, `https://github.com/ic8tem/YA-CONTEST/releases`. Jeśli pochodzi stamtąd, naciśnij **Więcej informacji**, a potem **Uruchom mimo to**. Aby mieć pewność, że plik jest tym opublikowanym, otwórz Wiersz polecenia w folderze pliku i wpisz `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: liczba musi być taka sama jak ta obok nazwy pliku w `SHA256SUMS.txt`, na tej samej stronie. Jeśli jest inna, nie otwieraj pliku i pobierz go ponownie.

**Linux.** Rozpakuj i uruchom `./YA-CONTEST`. Do obsługi radia potrzebny jest pakiet `libhamlib4`; do portów szeregowych twój użytkownik musi należeć do grupy `dialout`.

**macOS.** Rozpakuj; aplikacja nie jest podpisana, więc przy pierwszym otwarciu system prosi o potwierdzenie. Hamlib instaluje się przez Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Foldery danych

Ustawienia, logi i bazy danych nie są w folderze programu, lecz w folderze profilu:

| System | Folder profilu |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux i macOS | `~/.config/YA-CONTEST` |
| Wersja przenośna | `profilo` wewnątrz folderu programu |

W folderze profilu:

| Plik lub folder | Zawartość |
|---|---|
| `impostazioni.json` | wszystkie ustawienia |
| `impostazioni.buona.json` | kopia ustawień zrobiona przy ostatnim udanym uruchomieniu: program sam jej używa, jeśli plik się uszkodzi |
| `impostazioni.illeggibile-DATA.json` | uszkodzony plik, odłożony na bok |
| `edi-scritti.json` | służy do rozpoznawania plików EDI zmienionych ręcznie |
| `log` | logi (`.yalog`) i zdekodowany tekst z danego dnia (`decodifica_AAAAMMGG.txt`) |
| `dati` | bazy danych: Master.dta, MASTER.SCP, call history, CALL3, pliki UKF |
| `voce` | nagrane litery i cyfry do składanego głosu |
| `WAV` | pliki komunikatów głosowych |
| `contest` | zaimportowane definicje zawodów (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | pobrany cty.dat (ma pierwszeństwo przed plikiem programu) |
| `regolamenti.json` | wynik ostatniego sprawdzenia regulaminów |
| `eccezioni-nominativi.txt` | kraje, które sam przypisałeś znakom («… è di…» (… jest z…), rozdział 5) |

**Wersja przenośna.** W pakiecie jest plik `portable.txt.esempio`. Zmień jego nazwę na `portable.txt`: od tej chwili ustawienia i logi są w folderze `profilo` obok programu, na przykład na pendrivie USB. Instalator nie kopiuje `portable.txt`.

### Pierwsze uruchomienie

1. Za pierwszym razem na każdym komputerze otwiera się **Bande di questa postazione** (Pasma tego stanowiska): zaznacz te, których możesz stąd używać. Potem, w nowej instalacji, otwiera się **Verifica guidata** (Kontrola ustawień krok po kroku): krok po kroku sprawdza znak, radio, nadawanie, audio i resztę (rozdział 15). Jeśli ją wyłączyłeś, a brakuje znaku, otwiera się okno **Stazione** (Stacja): wpisz znak i lokator.
2. **File › Nuovo contest…** (Plik › Nowe zawody…): wybierz zawody (rozdział 4).
3. **Impostazioni › Radio, keyer e audio…** (Ustawienia › Radio, kluczownik i audio…): połączenie z radiem, PTT, CW, RTTY, audio.
4. **Impostazioni › Rete…** (Ustawienia › Sieć…): klaster, UDP, wynik online.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Ustawienia › Bazy danych › Pobierz aktualne cty.dat i MASTER.SCP).
6. Dla fonii: **Impostazioni › Macro e messaggi vocali…** (Ustawienia › Makra i komunikaty głosowe…).

### Aktualizacja baz danych

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Ustawienia › Bazy danych › Pobierz aktualne cty.dat i MASTER.SCP) pobiera `cty.dat` z country-files.com (AD1C) i `MASTER.SCP` z supercheckpartial.com. Pliki trafiają do profilu; program od razu je wczytuje, także w trakcie zawodów: kraje i punkty są przeliczane, a otwarty log zostaje taki, jaki jest, razem ze swoim Annulla (Cofnij). Komunikat na dolnym pasku mówi, co zostało zaktualizowane. Kraje, które sam poprawiłeś («… è di…» (… jest z…)), zostają.

**Aktualizacje programu.** Przy każdym uruchomieniu (po 15 sekundach) i potem co 6 godzin YA-CONTEST sprawdza na GitHubie, czy jest nowsza wersja. Domyślnie robi wszystko sam i **nigdy w trakcie zawodów**: podczas zawodów niczego nie szuka ani nie pobiera, czeka na ich koniec (**Controlla adesso** (Sprawdź teraz) działa zawsze). Potem pobiera nową wersję w tle, sprawdza, czy plik jest identyczny z opublikowanym (SHA-256 podany przez GitHub), informuje napisem na dole i instaluje ją **przy zamykaniu programu**; następnym razem otwiera się już zaktualizowany. Jeśli zawody z otwartego logu trwają albo ostatnie QSO było mniej niż godzinę temu, nic nie instaluje i czeka na następne zamknięcie. Tak samo, gdy właśnie wyłączasz komputer. Jeśli z tego samego folderu otwarta jest inna kopia YA-CONTEST albo moduł VHF otwarty przez ciebie, aktualizacja czeka na następne zamknięcie: w takim przypadku zamknij moduł przed programem. Moduł otwarty przez program zamyka się sam. Log, ustawienia i profil przenośny zostają. Te same opcje są w **Impostazioni › Rete… › Aggiornamento automatico** (Ustawienia › Sieć… › Automatyczna aktualizacja), razem z rodzajem instalacji i datą ostatniego sprawdzenia. Sposób aktualizacji zależy od tego, jak program zainstalowałeś:

| Instalacja | Jak się aktualizuje |
|---|---|
| Windows z instalatorem | Przy zamykaniu nowy instalator uruchamia się po cichu (jeśli instalowałeś dla wszystkich użytkowników, Windows prosi o uprawnienia administratora). |
| Linux z pakietem .deb | Przez apt, jak reszta systemu: pakiet sam dodaje podpisane repozytorium YA-CONTEST, więc aktualizacja przychodzi przez **Aktualizacje oprogramowania** lub poleceniem `sudo apt update && sudo apt upgrade`. Automatyczne aktualizacje systemu (unattended-upgrades) go nie ruszają, więc nie zmienia się w środku zawodów. Oprócz tego robi to program: pobiera nowy pakiet i instaluje go przy zamykaniu; system pyta o hasło. Jeśli apt już go zaktualizował, o nic nie pyta. |
| Linux: `.rpm`, Arch, Slackware | Program pobiera nowy pakiet i instaluje go przy zamykaniu; system pyta o hasło. |
| Folder przenośny (zip dla Windows, tar.gz dla Linuksa, zip dla macOS), `.AppImage`, `YA-CONTEST.app` | Przy zamykaniu nowa wersja zajmuje miejsce starej: twoje pliki (profil, portable.txt, log) nie są ruszane. Jeśli coś pójdzie nie tak, sama wraca poprzednia wersja. Przy `.AppImage` i `YA-CONTEST.app` stara zostaje obok, z nazwą kończącą się na `.vecchio`, dopóki nowa się nie otworzy: jeśli nowa się nie uruchamia, usuń ją i skasuj `.vecchio` z nazwy. Folder musi być zapisywalny; jeśli nie jest, otwiera się strona wydania. |

**Ile to trwa.** Podmiana plików to zwykle kwestia sekund; na wolnym lub obciążonym komputerze może potrwać parę minut. Jeśli w tym czasie klikniesz dwukrotnie YA-CONTEST, nie otworzy się od razu: poczeka do końca i otworzy się sam, tylko raz.

**Jeśli aktualizacja zostanie przerwana** (prąd, antywirus), przy folderze lub przy instalatorze Windows, przy pierwszym uruchomieniu YA-CONTEST przywraca poprzednią wersję, otwiera się ponownie i o tym informuje. Jeśli natomiast się nie otwiera, w jego folderze znajdziesz `RIPRISTINA-YA-CONTEST.cmd` (`ripristina-ya-contest.sh` w systemach Linux i Mac): kliknij dwukrotnie, a wróci poprzednia wersja. Plik istnieje tylko do chwili, gdy nowa wersja otworzy się poprawnie. Przy instalatorze Windows przywraca poprzednią wersję także sam, gdy zalogujesz się następnym razem; jeśli instalowałeś dla wszystkich użytkowników, może poprosić o zgodę administratora.

> ℹ Uwaga: jeśli ścieżka w Windows zawiera literę ze znakiem diakrytycznym (na przykład użytkownik «Nicolò»), do wersji 0.9.9 automatyczna aktualizacja się nie instalowała: tę wersję pobierz ręcznie, następne przyjdą same.

**Aiuto › Aggiornamenti del programma** (Pomoc › Aktualizacje programu) zawiera: **Controlla adesso** (Sprawdź teraz); **Installa ora l'aggiornamento scaricato (e riapri)** (Zainstaluj teraz pobraną aktualizację (i otwórz ponownie)); **Torna alla versione precedente…** (Wróć do poprzedniej wersji…); **Controllo automatico all'avvio e ogni 6 ore** (Automatyczne sprawdzanie przy uruchomieniu i co 6 godzin) tak/nie; **Scarica da solo e installa alla chiusura** (Pobieraj sam i instaluj przy zamykaniu) tak/nie (przy «nie» otwiera się okno z pytaniem: **Installa ora e riapri** (Zainstaluj teraz i otwórz ponownie), **Alla chiusura** (Przy zamykaniu), **Più tardi** (Później), **Salta questa versione** (Pomiń tę wersję)); **Anche le versioni di prova** (Także wersje testowe) tak/nie (przy «nie» przychodzą tylko wersje oficjalne).

**Powrót do poprzedniej wersji.** Jeśli nowa wersja ci nie odpowiada, **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Pomoc › Aktualizacje programu › Wróć do poprzedniej wersji…) pobiera tę, którą miałeś wcześniej, sprawdza ją i przywraca; log i ustawienia zostają. Odrzucona wersja nie instaluje się już sama: program czeka na następną. Potrzebny jest internet, a niżej niż do 0.9.5 zejść się nie da. Jeśli w nowej wersji otwierałeś logi, zrób najpierw ich kopię. Przy pakietach dla Linuksa program pobiera plik i podaje polecenie do wpisania.

**Pakiety dla Linuksa.** O hasło pyta system (polkit, polecenie `pkexec`), nie YA-CONTEST. Jeśli anulujesz, jeśli hasło jest błędne albo system jest zajęty, zostaje poprzednia wersja, a program mówi o tym raz; tej wersji sam już nie proponuje. W **Impostazioni › Rete… › Aggiornamento automatico** (Ustawienia › Sieć… › Automatyczna aktualizacja) znajdziesz przyczynę i polecenie do ręcznego wpisania; aby spróbować ponownie: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Pomoc › Aktualizacje programu › Sprawdź teraz). Jeśli brakuje `pkexec`, pakiet zostaje pobrany, a instalujesz go sam tym poleceniem. Tam, gdzie pakietów nie da się tak zainstalować (na przykład Fedora Silverblue), otwiera się strona wydania.

> ℹ Uwaga: Przy `.rpm`, Arch i Slackware automatyczna aktualizacja działa od wersji, która ją zawiera: tę instalujesz ręcznie, następne przychodzą same. Instalacji pakietów Linuksa z poziomu programu nie sprawdzono jeszcze na prawdziwych systemach.

Aby zainstalować w Linuksie przez apt (tylko raz; potem aktualizacje przychodzą same):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Albo pobierz `ya-contest_<versione>_amd64.deb` ze strony wydania i zainstaluj go poleceniem `sudo apt install ./ya-contest_<versione>_amd64.deb`: repozytorium dodaje się samo, za pierwszym razem; jeśli je potem usuniesz, nie wraca. Polecenia to `ya-contest` i `ya-contest-vhf`, a obie pozycje są w menu aplikacji (Krótkofalarstwo). Aby wszystko usunąć: `sudo apt purge ya-contest`.

**Dołączone bazy danych.** Pakiet zawiera już `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (lokatory UKF) i `vhfdb_eme_ghz.txt` (EME i GHz) w folderze programu `data/db`: check partial, N+1 i lokatory działają od razu. `vhf.csv` i `MasterVHF.dta` pochodzą z bazy danych europejskich zawodów UKF 1. Regionu IARU. Plik o tej samej nazwie w folderze `dati` profilu zastępuje dołączony. Przy pierwszym uruchomieniu, a potem co 7 dni, program sam pobiera aktualne `cty.dat` i `MASTER.SCP` (po cichu; komunikat pojawia się tylko, gdy jest coś nowego). Lokatory UKF z robota IARU nie pobierają się same, bo strona nie pozwala na to programom: zostaje dołączona kopia, dopóki nie umieścisz nowej w folderze `dati`. Jeśli check partial nie znajdzie żadnej bazy danych, w panelu pojawia się ostrzeżenie z rozwiązaniem.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Ustawienia › Bazy danych › Otwórz folder baz danych…) otwiera folder `dati`. Można do niego ręcznie skopiować:

| Plik | Zastosowanie |
|---|---|
| `*.dta` (Master.dta) | check partial; plik z «VHF» w nazwie traktowany jest jako baza UKF |
| `*.scp` (MASTER.SCP) | check partial i N+1; dekoder C w RTTY używa go do poprawiania znaków |
| `*history*.txt` | call history: znana już wymiana danego znaku. Jeśli nazwa zaczyna się od kodu zawodów (np. `CQWWCW_history.txt`), plik dotyczy tylko tych zawodów |
| `CALL3*` | lokatory znaków (UKF) |
| `*VHF*.csv` | lokatory znaków (UKF) |
| `*EME*.txt` | lokatory stacji EME |
| `groups.json`, `dxcc_matches_one_iota.json` | oficjalna lista IOTA: nazwa grupy, kontrola numeru referencyjnego, proponowany numer (zob. niżej) |

Bazy danych są wczytywane przy uruchomieniu, w tle; **Impostazioni › Banche dati › Ricarica le banche dati** (Ustawienia › Bazy danych › Wczytaj ponownie bazy danych) wczytuje je ponownie bez restartu.

**Lista IOTA.** Oficjalne pliki z iota-world.org są przeznaczone do osobistego, niekomercyjnego użytku, dlatego nie ma ich w pakiecie i program nie pobiera ich sam. Pobierz je samodzielnie ze strony **Downloads** serwisu iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…** (Ustawienia › Bazy danych › Lista IOTA: strona Downloads iota-world.org…)): potrzebne są `groups.json` i `dxcc_matches_one_iota.json`. Umieść je w folderze `dati` (**Elenco IOTA: apri la cartella dove metterlo…** (Lista IOTA: otwórz folder, do którego należy ją włożyć…)) i wczytaj ponownie bazy danych. Jeśli ich brakuje, przy otwarciu zawodów z polem IOTA raz pojawia się ostrzeżenie z rozwiązaniem; program działa mimo to, bez nazw grup i bez kontroli numerów referencyjnych.

## 3. Okno główne

Od góry do dołu:

| Strefa | Co zawiera |
|---|---|
| Pasek menu | File, Modifica, Visualizza, Impostazioni, Aiuto (Plik, Edycja, Widok, Ustawienia, Pomoc); po prawej nazwa zawodów, znak i zegar UTC; obok, gdy są potrzebne, trwająca przerwa, czasy na paśmie i odliczanie do końca zawodów (rozdział 5) |
| Pasek radia | częstotliwość, przycisk emisji, RUN/S&P, TUNE, stan radia; po prawej pasma zawodów spośród pasm tego stanowiska |
| Obszar paneli | log, tekst odebrany, QTC, check partial, punkty, klaster, mapa |
| Wiersz wprowadzania | znak, pola wymiany, trzy wiersze informacji oraz, gdy są potrzebne, ostrzeżenia i QSO «Da finire» (Do dokończenia); po prawej makra F1–F12 w 3 wierszach × 4 kolumnach |
| Pasek stanu | QSO, punkty, mnożniki, QTC, ODX, tempo; wynik; wzmacniacz; po prawej nadany tekst i komunikaty |

### Pasek radia

- **Częstotliwość** w kHz, odczytana z radia. Robi się czerwona, z napisem «CAT perso» (CAT zerwany), gdy radio przestaje odpowiadać (rozdział 10). Obok może pojawić się na czerwono «PTT non rilasciato: controlla la radio» (PTT niezwolnione: sprawdź radio; rozdział 10). Przy IC-9700, jeśli w radiu wybrany jest SUB, w wierszu poniżej pojawia się **ascolto 432,200 ⇄** (nasłuch 432,200 ⇄): log, numery i rotor zostają na MAIN, a kliknięcie zamienia je miejscami. Gdy na końcu jest «?», program nie wie jeszcze, który z dwóch odbiorników zmienił pasmo (rozdział 10).
- **Przycisk emisji**. Kliknięcie: następna emisja spośród przewidzianych w zawodach; na KF przechodzi się także przez RTTY, gdy zawody jej nie przewidują (ostrzeżenie przypomina, że takie QSO dają 0 punktów). Prawy przycisk: wszystkie emisje (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). Emisja nieprzewidziana w regulaminie jest oznaczona «non previsto dal regolamento: QSO a 0 punti» (nieprzewidziane w regulaminie: QSO za 0 punktów): takie QSO nie dają mnożników, a z tą stacją można zrobić QSO ponownie właściwą emisją. Emisja niedozwolona tylko na używanym paśmie ma obok napis «solo un avviso» (tylko ostrzeżenie): QSO i tak zostaje zapisane. FM i AM liczą się jak SSB.
- **RUN / S&P**. Kliknięcie: przełącza między nimi (także Alt+U). W trybie RUN przycisk jest żółty. Na KF zmienia się też sam: F1 włącza RUN, a odejście gałką VFO od częstotliwości CQ przełącza na S&P. **Ctrl+Q** wraca na częstotliwość i emisję CQ, w trybie RUN (rozdział 5).
- **TUNE**: nośna do strojenia (rozdział 10). Podczas strojenia przycisk zmienia kolor i odlicza sekundy.
- **− 28 WPM +** (tylko w CW, obok TUNE): prędkość CW myszą, 1 WPM na kliknięcie lub kółkiem; PgUp / PgDn o 2.
- **Panel stacji** (opcjonalny): jeden wiersz pod paskiem, tylko gdy jest rotor (rozdział 10, «Rotory») lub zdalne radio z IP-TRX-CTRL.
- **Stan radia**: nazwa radia i stan połączenia, split, RIT, kluczownik i prędkość CW, azymut rotora, ewentualne błędy RTTY.
- **Pasma zawodów** (po prawej, najwyżej 10), spośród pasm tego stanowiska (rozdział 15). Bieżące pasmo jest wyróżnione; dla wpisywanego znaku pozostałe pasma są pokolorowane: mnożnik, nowy, duplikat (przekreślony). Kliknięcie pasma: QSY na ostatnią częstotliwość użytą na tym paśmie w bieżącej emisji, a w przeciwnym razie na typową częstotliwość.

### Pasek stanu

Po lewej: `QSO`, `Punti` (punkty), `Molt.` (mnożniki), `QTC`, `ODX` (UKF), `Rate` (tempo) z ostatnich 10 QSO; dalej duży wynik, stan wzmacniacza oraz, gdy jest włączona, redukcja szumów `NR 1,2 %` (użycie CPU; kliknięcie = włącza/wyłącza). Przy włączonym odsłuchu ostatnich sekund jest też **↺ 30 s** (rozdział 9). Po prawej: tekst ostatniej transmisji (`TX: …` lub `▶ F1 …` w fonii) i komunikaty programu, które znikają po 8 sekundach.

### Układ automatyczny

Gdy w **Visualizza › Disposizione pannelli…** (Widok › Układ paneli…) wybrano «automatica» (automatyczny, domyślnie), układ zależy od szerokości okna podzielonej przez rozmiar wybrany w Caratteri e dimensione (Czcionki i rozmiar):

| Szerokość | Układ |
|---|---|
| poniżej 1200 px (kompaktowy) | po lewej mapa pasma; dalej log, pod nim tekst odebrany w emisjach cyfrowych; po prawej karty: Check, QTC, Punti, Mappa (punkty, mapa) |
| 1200–1700 px (średni) | po lewej mapa pasma; log, stały Check partial, karty (Mappa, QTC, Punti) |
| powyżej 1700 px (szeroki) | po lewej mapa pasma; pośrodku log, pod nim obok siebie tekst odebrany i QTC; po prawej Check u góry i karty na dole (w zawodach UKF z mapą: duża mapa w prawym górnym rogu, Check i Punti w kartach pod nią) |

W zawodach UKF mapa jest opcjonalna: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Widok › Mapa w zawodach UKF: tak/nie — zmień) (domyślnie tak).

Między kolumnami jest separator, który przeciąga się myszą, aby poszerzyć lub zwęzić kolumny (band map, log, check, punkty/mapa); wybrane szerokości zostają zapamiętane, dla każdego układu.

Panel **Testo ricevuto** (Tekst odebrany) pojawia się tylko w emisjach cyfrowych (RTTY, PSK, FT8, FT4) oraz w CW z włączonym dekoderem. Panel **QTC** pojawia się tylko w zawodach z QTC (WAE). W zawodach z lokatorami mapa jest mapą lokatorów. Mapę lokatorów przesuwa się, przeciągając ją myszą; kółko zmienia powiększenie (punkt pod myszą pozostaje w miejscu); dwuklik = znów wyśrodkowana na twoim lokatorze. Kliknięcie kropki pokazuje przez 15 sekund szczegóły QSO: znak, godzinę, pasmo, emisję, wymianę nadaną i odebraną, km, punkty i bonus. W tytule mapy: **Etichette** (Etykiety) (nazwy kwadratów, gdy jest miejsce) i **Confini** (Granice) (wybrzeża i granice państw, także na mapach stref); wybory zostają zapamiętane. Wybór **Stati USA** (Stany USA) pokazuje 50 stanów (Alaska i Hawaje w ramce na dole): na zielono te zaliczone (z odebranej wymiany), z liczbą na dole.

**Pasek wyniku.** Pod paskiem radia, dużymi cyframi: QSO, punkty, mnożniki (jeśli zawody je mają), QTC i tempo. W pasku radia, obok stanu radia: w zawodach UKF **ODX** (znak i km), z wynikiem po prawej w pasku; na KF **wynik**. W logu ostatnia kolumna pokazuje nowe mnożniki oraz, w zawodach z bonusami (IAC: nowy kwadrat), bonus zdobyty tym QSO (np. «bonus +500 JN61»).

**Niedozwolona emisja lub pasmo.** Jeśli regulamin nie dopuszcza emisji, na której jesteś na tym paśmie, pod polami pojawia się obramowany wiersz z przyczyną, na przykład «⚠ 2 m FM: …». To tylko ostrzeżenie: QSO i tak zostaje zapisane. Tam, gdzie FM jest dozwolone od 10 GHz w górę, na tych pasmach nie ostrzega. Wyłącza się je w **Tasto Invio** (Klawisz Enter; rozdział 15).

**Koniec zawodów.** W ostatnich 15 minutach obok zegara widać «Fine fra 12 min» (Koniec za 12 min), a potem «GARA FINITA» (KONIEC ZAWODÓW). QSO zrobione później zostają w logu z dopiskiem «(dopo la fine)» (po zakończeniu) i są warte 0 punktów. Dzieje się tak tylko tam, gdzie daty i czas trwania zawodów są pewne; początek poprawia się w oknie godzin aktywności (Ctrl+O). Wyłącza się to w **Tasto Invio** (Klawisz Enter; rozdział 15).

**Wiersze logu.** Kliknięcie prawym przyciskiem wiersza logu otwiera okno edycji tego QSO (OK zapisuje, Anuluj zostawia bez zmian; wynik jest zawsze przeliczany od nowa). Kliknięcie prawym przyciskiem pustej części logu otwiera menu wyboru liczby widocznych wierszy (wszystkie, ostatnie 5, 10, 15, 20), z pozycjami dla zaznaczonego QSO; **Ctrl+prawy przycisk** na wierszu otwiera je dla tego QSO. **Visualizza › Righe del log: … — cambia** (Widok › Wiersze logu: … — zmień) przełącza te same opcje kolejno. Przy liczbie log zajmuje wysokość tych wierszy, a reszta miejsca przypada tekstowi odebranemu i wodospadowi.

### Własny układ stref

W **Visualizza › Disposizione pannelli…** (Widok › Układ paneli…) zaznacz **Personalizzata** (Własny) i wybierz strefę dla każdego panelu:

| Strefa | Położenie |
|---|---|
| Sinistra (lewo) | kolumna po lewej |
| Centro (środek) | górna część środka |
| Centro in basso (środek dół) | dolna część środka |
| Destra in alto (prawo góra) | kolumna po prawej, u góry |
| Destra in basso (prawo dół) | kolumna po prawej, na dole |
| Nascosto (ukryty) | panel nie jest widoczny |

| Panel | Strefa domyślna |
|---|---|
| Log | Centro |
| Testo RTTY/CW (tekst RTTY/CW) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (punkty) | Destra in basso |
| Cluster (klaster) | Sinistra |
| Mappa (mapa) | Destra in basso |

Kilka paneli w tej samej strefie staje się kartami. Pusta strefa znika; bez środka ostatnia kolumna zajmuje resztę miejsca. Separatory między strefami przeciąga się myszą, a rozmiary są zachowywane między uruchomieniami. **Ripristina le zone di serie** (Przywróć strefy domyślne) przywraca powyższą tabelę.

> ℹ Uwaga: Jeśli panel QTC ustawiono na «Nascosto», w WAE Ctrl+Z przywraca go do jego strefy domyślnej.

### Czcionki i rozmiar

**Visualizza › Caratteri e dimensione…** (Widok › Czcionki i rozmiar…):

| Pole | Działanie |
|---|---|
| Interfaccia (interfejs) | czcionka menu, paneli, przycisków i okien. Domyślnie Inter (w zestawie, przekreślone zero); albo czcionka systemowa |
| Spaziatura fissa (stała szerokość) | czcionka znaków, pól wymiany, logu, tekstu odebranego. Domyślnie Roboto Mono (w zestawie, przekreślone zero) |
| Dimensione (rozmiar) | 80, 90, 100, 110, 125, 140, 160 %: powiększa lub pomniejsza całe okno, łącznie z tekstem |
| Anteprima (podgląd) | wiersz próbny czcionką o stałej szerokości |

Czcionka interfejsu działa w pełni od następnego uruchomienia; rozmiar i czcionka o stałej szerokości od razu (niektóre pola od następnego uruchomienia).

**Według części okna.** Pod polami ogólnymi jest tabela z jednym wierszem dla każdej części okna: Log, Bandmap i cluster, Check partial, Tekst odebrany (RTTY/CW), Punkty, QTC, Mapa i Wiersz wprowadzania (znak, pola wymiany i wiersze informacji poniżej; klawisze F1–F12 nie). Dla każdej wybierz **czcionkę** («come il resto» (jak reszta) = ogólna) i **rozmiar** w punktach, odniesiony do głównego tekstu części (na przykład znaków w check partial lub pola znaku); «auto» = rozmiar domyślny, podany w nawiasie. Reszta części (tytuły, nagłówki, pola) rośnie lub maleje proporcjonalnie, łącznie ze znakami rysowanymi w bandmap i napisami mapy. Podgląd pokazuje wybór; **Ripristina** (Przywróć) przywraca wiersz do «come il resto / auto», **Ripristina tutte le sezioni** (Przywróć wszystkie części) przywraca wszystkie. Wybory obowiązują od razu po OK, bez ponownego uruchamiania, i sumują się z ogólnym Rozmiarem (%).

**Tema** (Motyw) (menu Visualizza › Tema (Widok › Motyw)) wybiera jeden z sześciu motywów NBMODES-IC8TEM: **Chiaro** (Jasny), **Notte** (Noc), **Nero** (Czarny), **Pastello azzurro** (Pastelowy błękit), **Malva** (Lila) i **Scia meteorica** (Ślad meteoru) (Notte, Nero i Scia meteorica są ciemne) albo, za linią podziału, jeden z trzech własnych motywów YA-CONTEST, wszystkie ciemne i pomyślane na długie sesje: **Arancione** (Pomarańczowy: ciepłe brązowe tło, przyciski w kolorze pomarańczowym, ostrzeżenia w złotożółtym), **Verde** (Zielony: ciemnozielona konsola, mnożniki drugiej serii w kolorze limonkowym) i **Rosso** (Czerwony: tło prawie czarne z czerwonymi akcentami, mało niebieskiego światła: dobry na noc). W trzech motywach kolory stanu pozostają wyraźne: nowy znak w jasnoniebieskim (w Rosso w bladym złocie), nowy mnożnik w czerwonym, duplikat w szarym przekreślonym. Kropka oznacza używany motyw; zmiana działa od razu, bez restartu, także w band map, na mapach i w oknach dialogowych, i pozostaje zapisana. Domyślnym motywem jest Notte; kto używał starego ciemnego motywu, dostaje Notte, kto jasnego – Chiaro.

### Panele

**Log.** Kolumny: UTC, Banda (pasmo), Modo (emisja), Nominativo (znak, z «(dupe)» dla duplikatów), Inviato (nadane), dalej po jednej kolumnie na każde pole odebrane z etykietami zawodów, Pt (punkty) i Molt. (nowe mnożniki; «×2», «×3», jeśli QSO daje więcej niż jeden). W kolumnie Banda «⚠» oznacza QSO zrobione przy zerwanym CAT; «(da completare)» (do uzupełnienia) QSO zapisane z niepełną wymianą; «(dopo la fine)» (po zakończeniu) QSO zrobione po końcu zawodów, warte 0 punktów; «(loc. non confermato)» (lok. niepotwierdzony) lokator zaproponowany przez program i nigdy nieusłyszany. Dwukrotne kliknięcie wiersza: edycja QSO. Prawy przycisk na wierszu: to samo. Del: usuwa zaznaczone QSO, po pytaniu. Pozostałe opcje, między innymi **Locatore confermato** (Lokator potwierdzony) i **… è di…** (… jest z…: właściwy kraj, rozdział 5), są pod Ctrl+prawy przycisk na wierszu. Po kliknięciu w log wystarczy pisać: litery, cyfry i Enter wracają do pola znaku.

**Check partial.** Cztery grupy: znaki z MASTER.SCP/Master.dta zawierające to, co wpisujesz (identyczny wyróżniony kolorem), **N+1** (znaki różniące się jednym znakiem, posortowane według typowego dla emisji błędu), **Nel log** (w logu: ostatnie QSO z podobnymi znakami; na szaro te z bieżącego pasma), **Call history / locatore** (call history / lokator). Kliknięcie znaku: trafia do pola znaku.

**Mnożniki według pasma i emisji** (**Visualizza › Moltiplicatori per banda e per modo…** (Widok › Mnożniki według pasma i emisji…) lub **Ctrl+M**): okno z tabelą dla każdego rodzaju mnożnika (kraj, strefa, IOTA, prowincja…); dla każdej zaliczonej wartości znacznik w kolumnach pasm i emisji (CW, SSB, DIG), na których już ją zaliczyłeś, a na dole sumy. Tam, gdzie mnożnik liczy się na pasmo **i** na emisję, w polu pasma są litery emisji: **C** = CW, **S** = SSB, **R** = RTTY (**D** = cyfrowe, jeśli zawody dopuszczają więcej niż jedną); pełna = zrobione, blada = brakuje. Po najechaniu myszą widać pełną nazwę. Litery są też w ARI DX (C, S, R), gdzie jednak mnożnik liczy się tylko raz na pasmo. Aktualizuje się samo przy każdym QSO; pole **Cerca** (Szukaj) filtruje (np. DL, 14, EU-031). Pod każdą tabelą jest podsumowanie: ile zaliczyłeś z ilu możliwych i lista brakujących, gdy zbiór jest znany (prowincje, stany USA, sekcje i inne listy zawodów; strefy CQ 1–40 i ITU 1–90); w IOTA, po wczytaniu oficjalnej listy, liczba według kontynentów (EU, AF, AS, NA, OC, SA, AN). Dla mnożników liczonych na pasmo (na przykład powiaty w SP DX RTTY, 380 skrótów) jest też wiersz dla każdego pasma, «20 m: lavorati 12 su 380, mancano 368» (20 m: zaliczone 12 z 380, brakuje 368): kliknięcie otwiera go z listą brakujących na tym paśmie. Na mapie opcja **Isole IOTA** (Wyspy IOTA) pokazuje zaliczone grupy na pomarańczowo na tle wszystkich grup z listy.

**Przebieg rate** (**Visualizza › Andamento del rate…** (Widok › Przebieg rate…) lub **Ctrl+R**): okno, które samo się odświeża po każdej łączności (i co 30 sekund, bo rate z ostatnich minut zmienia się także bez nowych QSO). Duplikaty się nie liczą.

- U góry rate w QSO/godz.: **ultimi 10 QSO** (ostatnie 10 QSO) i **ultimi 100 QSO** (ostatnie 100 QSO) (jak na pasku stanu: QSO podzielone przez czas od najstarszego z nich do teraz), **ultimi 60 minuti** (ostatnie 60 minut), **ultimi 10 minuti** (ostatnie 10 minut) oraz **migliori 60 minuti** (najlepsze 60 minut) i **migliori 10 minuti** (najlepsze 10 minut) zawodów z godziną, o której się skończyły.
- Górny wykres: QSO z każdej godziny UTC, podzielone według **banda** (pasma), **modo** (emisji) lub na **run / S&P** (wybór **Barre** (Słupki)). Stałe kolory, rozróżnialne także dla osób słabo widzących kolory; powyżej ośmiu pasm lub emisji ostatnie trafiają do «altre» (inne). Po najechaniu myszą na godzinę pojawiają się szczegóły: QSO, punkty, nowe mnożniki, podział na pasma/emisje, run i S&P, wartości narastające i, jeśli jest, poprzedni log o tej samej godzinie.
- Dolny wykres, z tą samą osią czasu: narastające **QSO**, **punti dei QSO** (punkty za QSO) lub **punteggio** (wynik) (wybór **Cumulato** (Narastająco)). Kropkowana linia biegnie do końca zawodów z rate z ostatnich 60 minut.
- **Confronta con** (Porównaj z): log tych samych zawodów (zwykle z poprzedniego roku) z folderu logów albo **Altro file…** (Inny plik…); widać go przerywaną linią, wyrównany godzinami od startu, z narastającymi QSO lub punktami. **Togli** (Usuń) go ukrywa.
- Tabele **Per banda** (Według pasma) i **Per modo** (Według emisji): QSO, punkty, nowe mnożniki, udział w całości i QSO z ostatniej godziny.
- **Proiezione a fine contest** (Prognoza na koniec zawodów): początek (pełna godzina pierwszego QSO) i koniec (z czasu trwania w regulaminie, jeśli definicja go podaje), rate średni i bieżący, ile QSO na koniec zawodów przy bieżącym i przy średnim rate oraz szacowany wynik z obecnymi mnożnikami (w rzeczywistości jeszcze rosną: to ostrożne oszacowanie).
- **Obiettivo** (Cel): wpisz liczbę QSO lub punktów; okno mówi, ilu brakuje i jaki rate jest potrzebny do końca, porównując go z bieżącym. Cel pozostaje zapisany.

**Punteggio (punktacja).** Tabela według pasm z QSO, punktami i kolumną dla każdego rodzaju mnożnika, dalej sumy, wynik, wzór, (od 50 MHz w górę) kolumny **Media pt** (Śr. pkt) (punkty na QSO, według obliczenia z regulaminu) i **Media km** (Śr. km) (rzeczywista średnia odległość, bez mnożników i punktów bonusowych), duplikaty, tempo z ostatnich 10 i 100 QSO oraz czas trwania.

**Bandmap e cluster (mapa pasma i klaster).** Spoty z bieżącego pasma (domyślnie z ostatnich 30 minut), na klikalnej linijce częstotliwości (rozdział 11).

**Mappa (mapa).** Trzy widoki, z rozwijanego menu panelu: **Locatori (VHF)** (lokatory, UKF), **Zone CQ** (strefy CQ), **Zone ITU** (strefy ITU). Widok początkowy zależy od zawodów.

- Lokatory: zaliczone kwadraty na zielono, okręgi 250, 500, 750 i 1000 km, linia dla każdego QSO (najdłuższa, ODX, na żółto), sektor rotora, szukana stacja jako fioletowy kwadracik, ODX wypisany na dole. Potrzebny jest twój lokator w Stazione.
- Strefy: mapa świata z zaliczonymi strefami na zielono i strefą bieżącego znaku na żółto; na dole «zone lavorate: n/40» (zaliczone strefy: n/40, lub n/90).

## 4. Otwieranie zawodów i nagłówek Cabrillo

### Nowe zawody

**File › Nuovo contest…** (Plik › Nowe zawody…) otwiera listę zawodów. W polu **Cerca** (Szukaj) wpisz część nazwy lub kodu Cabrillo. Jest to tabela, jeden wiersz na zawody: **Data** (Data: najbliższy termin zawodów), **Contest** (Zawody), **Cabrillo / titolo EDI** (Cabrillo / tytuł EDI: nazwa zapisana w pliku logu), **Modi** (Emisje), **Bande** (Pasma), **Ore** (Godziny). Kliknięcie tytułu kolumny sortuje, kolejne odwraca; domyślnie kolejność jest według daty, od dziś w przód, a wybrane sortowanie zostaje zapamiętane. Data zapisana zwykłą czcionką jest datą opublikowaną; **≈** oznacza datę obliczoną z reguły zawodów (np. «secondo weekend completo di marzo» (drugi pełny weekend marca)), do potwierdzenia; kursywą są zawody, dla których znany jest tylko miesiąc («giorno da fissare» (dzień do ustalenia)), a na samym dole te, dla których znana jest tylko już miniona edycja. Po zatrzymaniu myszy na wierszu pojawia się tekst regulaminu. Po prawej wybiera się zakres (**Tutti** (Wszystkie), **HF**, **VHF / UHF / SHF**) i daty (**Tutte le date** (Wszystkie daty), **Solo date accertate** (Tylko potwierdzone daty), **Prossimi 30 giorni** (Najbliższe 30 dni)). Zawody zastrzeżone dla stacji z innego kraju albo takie, w których z twojego kraju nie zdobywa się punktów, są **wyszarzone** z powodem obok nazwy (np. «in classifica solo stazioni in Germania» (w klasyfikacji tylko stacje w Niemczech), «da fuori W/VE non si fanno punti» (spoza W/VE nie zdobywa się punktów)); kraj wynika ze znaku w **Stazione** (Stacja). Nadal można je wybrać.

Przy uruchomieniu program ponownie otwiera ostatnie zawody i ostatni log. Jeśli zawody są otwierane bez wskazanego logu, plik nazywa się `CODICE_AAAA.yalog`. Jeśli tego logu nie można znaleźć (pendrive, dysk sieciowy lub chmura jeszcze niegotowe), program zatrzymuje się i pyta: **Riprova** (Spróbuj ponownie), **Scegli il log** (Wybierz log) czy **Comincia un log nuovo** (Zacznij nowy log). Jeśli zaczniesz nowy log, poprzedni nie zostaje zapomniany: gdy znów się pojawi, program ci go zaproponuje.

**Zawody etapowe lub wieczorne.** Jeśli przy uruchomieniu etap z otwartego logu już się skończył, a inny etap tych samych zawodów trwa albo zaczyna się w ciągu 6 godzin, program sam otwiera nowy log z tymi samymi danymi i o tym informuje. Poprzedni log zostaje nienaruszony: znajdziesz go w **File › Apri log…** (Plik › Otwórz log…). Nie dzieje się tak z logiem, który sam otworzyłeś w ciągu ostatnich 24 godzin; w pracy wielooperatorskiej albo gdy daty nie są pewne, jest tylko ostrzeżenie. Wyłącza się to w **Dati e categoria** (Dane i kategoria), pozycja **Contest a tappe** (Zawody etapowe).

**Podstawowe dane przed rozpoczęciem.** Po wybraniu zawodów przyciskiem **Avanti** (Dalej) lub dwukrotnym kliknięciem otwiera się formularz z danymi, które trafią do Cabrillo lub EDI: znak, lokator, strefy, moc, antena, adres, dane, które te zawody umieszczają w wymianie (prowincja, sekcja, IOTA, numer członkowski), pasma i emisje, imię, e-mail, klub, operatorzy, kategoria lub sekcja EDI. Są już w nim wartości użyte ostatnio w tych zawodach albo wartości ogólne; **Rimetti i dati di Impostazioni › Stazione** (Przywróć dane z Ustawienia › Stacja) wraca do tych ogólnych. Po zmianie znaku (np. EA8/IC8XYZ) strefy są przeliczane. Nazwę pliku, który zostanie utworzony, widać pod lokatorem. **Apri il contest** (Otwórz zawody) tworzy log; po **Annulla** (Anuluj) otwarty zostaje poprzedni. Zaraz potem otwiera się **Controlla i messaggi** (Sprawdź komunikaty; rozdział 6).

**File › Apri log…** (Plik › Otwórz log…) otwiera istniejący log `.yalog`: zawody, znak, lokator i kategoria wracają do tych, z którymi go utworzono, bo są zapisane w logu.

Przy otwieraniu zawodów:

- jeśli bieżąca emisja nie należy do zawodów, wybierana jest pierwsza emisja zawodów;
- jeśli pasmo nie należy do zawodów, wybierane jest pasmo zawodów;
- pola wymiany i kolumny logu odpowiadają regulaminowi;
- dane nagłówka i kategoria wracają do zapisanych dla tych zawodów.

### Plik logu

Log `.yalog` to plik tekstowy, do którego tylko się dopisuje: każde wprowadzenie, edycja, usunięcie i QTC to wiersz od razu zapisywany na dysk. Nazywa się `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, na przykład `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` («/» zamienia się na «-»): dwa logi z tych samych zawodów, jeden z domu, a drugi z pracy portable, rozróżnisz po nazwie. Jeśli poprawisz znak lub lokator przy otwartym logu, zmieni się też nazwa pliku (nie w pracy wielooperatorskiej). W pierwszym wierszu są podstawowe dane logu. Logi z poprzednich wersji zachowują swoją nazwę i otrzymują te dane przy pierwszym otwarciu. Jeśli komputer się wyłączy, traci się najwyżej bieżące QSO; wiersz urwany po awarii jest pomijany przy ponownym odczycie. **File › Apri cartella dei log** (Plik › Otwórz folder logów) otwiera folder.

**Ten sam log otwarty dwa razy.** Jeśli log jest już otwarty w innej kopii YA-CONTEST, na tym komputerze lub na innym w sieci, tutaj otwiera się **tylko do odczytu**, z czerwonym paskiem u góry: możesz go przeglądać i eksportować, ale nie zapisywać, poprawiać ani usuwać. Dzięki temu numery kolejne się nie powtarzają. Aby pisać stąd, zamknij drugą kopię i naciśnij **Rileggi il log** (Odczytaj log ponownie) na pasku. Ustawienia zmienione w kopii otwartej tylko do odczytu też się nie zapisują. Przy dwóch kopiach otwartych na różnych logach każda zapisuje tylko to, co w niej zmieniłeś.

**Log z nowszej wersji.** Od wersji 1.0 w każdym logu zapisane jest, którą wersją YA-CONTEST został utworzony. Jeśli otworzysz log z nowszej wersji, na przykład na drugim, niezaktualizowanym komputerze, program najpierw robi jego kopię obok logu, `…_versione-1-2-0.copia-data-ora.yalog`, a potem informuje o tym na żółtym pasku u góry, podając ścieżkę kopii. Możesz pracować od razu: danych, których ta wersja nie zna, nie widać, ale przy poprawianiu QSO lub QTC zostają w logu. Kopia jest tylko jedna dla danego logu i wersji. Jeśli kopia się nie uda, pasek mówi dlaczego, a log i tak się otwiera. Ostrzeżenie pojawia się tylko wtedy, gdy format logu naprawdę się zmienił, nie przy każdej wersji; wyłącza się je w **Impostazioni › Rete › Backup** (Ustawienia › Sieć › Kopia zapasowa), pole **Log di una versione più nuova** (Log z nowszej wersji), ale kopia i tak jest robiona.

### Dane i kategoria tych zawodów

**Impostazioni › Dati e categoria di questo contest…** (Ustawienia › Dane i kategoria tych zawodów…) zawiera nagłówek Cabrillo, EDI i wyniku online. U góry **Stazione in questo contest** (Stacja w tych zawodach): znak i lokator używane tylko w tych zawodach (domyślnie ogólne z **Impostazioni › Stazione** (Ustawienia › Stacja); na przykład znak okolicznościowy lub lokator w pracy portable). W pasku radia, przed częstotliwością, pojawiają się znak i lokator otwartych zawodów. To te same dane co w formularzu, który otwiera się przed nowymi zawodami, i **należą do otwartego logu**: ich zmiana nie wpływa na inne logi. Dane identyczne z ogólnymi podążają za **Impostazioni › Stazione**, gdy je tam zmienisz.

Jeśli moc w watach przekracza limit wybranej kategorii, okno to mówi: «⚠ 1000 W superano il limite della categoria LOW (100 W): correggi la categoria o i watt, se è un errore.» (1000 W przekracza limit kategorii LOW (100 W): popraw kategorię lub waty, jeśli to pomyłka). To tylko ostrzeżenie. Jeśli zmienisz moc, strefę lub prowincję, gdy są już QSO, inne ostrzeżenie mówi, ile z nich ma jeszcze poprzednią wymianę: log sam się nie zmienia.

| Pole | Działanie |
|---|---|
| Nome, Email, Club (imię, e-mail, klub) | nagłówek logu |
| Operatori (multi-op) (operatorzy) | znaki operatorów |
| Operatore (operator) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (wspomaganie) | NON-ASSISTED, ASSISTED (jeśli używasz klastra, RBN lub skimmera) |
| Banda (pasmo) | ALL lub jedno pasmo (także VHF/UHF/SHF, np. 20M, 2M, 432) |
| Potenza (moc) | HIGH, LOW, QRP (limity są w regulaminie) |
| Modo (emisja) | MIXED, CW, SSB, RTTY, DIGI, FM; w zawodach jednoemisyjnych i tak obowiązuje emisja zawodów |
| Trasmettitori (nadajniki) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (stacja) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (czas) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (tylko jeśli przewiduje je regulamin) |
| Progressivo (numer kolejny) | tylko do odczytu: wspólny albo od 001 na każdym paśmie, zależnie od zawodów i kategorii |
| Controllo della categoria (kontrola kategorii) | **Prima dell'invio controlla i QSO fuori dalla categoria** (Przed wysłaniem sprawdź QSO poza kategorią): domyślnie włączone, dotyczy wszystkich zawodów. Gdy jest włączone, wynik deklarowany w Cabrillo jest wynikiem twojej kategorii; gdy wyłączone, wynikiem całego logu (rozdział 14) |
| Promemoria d'invio (przypomnienie o wysłaniu) | **All'avvio ricordami i log ancora da mandare** (Przy uruchomieniu przypominaj o logach jeszcze do wysłania): domyślnie włączone, dotyczy wszystkich zawodów (rozdział 14) |
| Contest a tappe (zawody etapowe) | **All'avvio apri un log nuovo se ne comincia un'altra** (Przy uruchomieniu otwórz nowy log, jeśli zaczyna się kolejny etap): domyślnie włączone, dotyczy wszystkich zawodów etapowych lub wieczornych |

Kategoria służy też w pracy wielooperatorskiej do wyboru reguł nadawania (rozdział 12). Z nakładką **CLASSIC** (CQ WW i CQ WPX) program sam liczy też wynik Classic, obok zwykłego (rozdział 5, *Ore di attività e pause* (Godziny aktywności i przerwy)); bez słowa CLASSIC w kategorii go nie liczy. Cabrillo zawiera wybraną przez ciebie kategorię. W IOTA zapisane już słowo DXPEDITION pozostaje.

**Log stacji.** **File › Log di stazione** (Plik › Log stacji) otwiera log do codziennej pracy, poza zawodami: jeden plik, `STATION_log.yalog`, który nigdy się nie kończy. Nie ma wyniku, mnożników ani duplikatów. Wpisuje się znak, raporty, imię, QTH i uwagi; pod polami widać «Mai collegato» (Nigdy nie zrobiona) albo ile razy i kiedy już pracowałeś z tą stacją.

**File › Copia questo contest nel log di stazione** (Plik › Kopiuj te zawody do logu stacji) dodaje QSO z otwartych zawodów, pomijając te, które już tam są.

## 5. Wprowadzanie QSO

### Pole znaku i wymiana

Wpisz znak: wszystko samo zamienia się na wielkie litery. Od 3 znaków pod polami pojawiają się trzy wiersze:

1. kraj, kontynent, strefa CQ, odległość w km i azymut;
2. **DOPPIO su questa banda** (duplikat na tym paśmie, na szaro), albo **Nuovo moltiplicatore: …** (nowy mnożnik), albo **Nuovo · n punti** (nowy · n punktów). Znak jest barwiony jak w N1MM: na **zielono**, jeśli jest wart co najmniej dwóch różnych mnożników (np. strefa CQ i kraj), na **czerwono**, jeśli jest wart jednego, przekreślony, jeśli jest duplikatem;
3. przy włączonym QRZ.com imię, miasto, lokator, QSL manager i LoTW (rozdział 13).

Pola wymiany zmieniają się w zależności od zawodów i, jeśli przewiduje to regulamin, od znaku (np. W/VE lub DX). W wierszu wprowadzania po znaku jest najpierw to, co nadajesz: **RST tx** (można je zmienić, na przykład w mieszanym QSO CW/SSB) i pogrubione **numer** oraz inne nadawane dane, gdy zawody je przewidują; potem to, co odbierasz (**RST rx**, numer, lokator, mnożnik). Pole RST wypełnia się samo wartością 599 (59 w fonii) i podąża za zmianą emisji: przy przejściu z CW na SSB 599 zmienia się w 59 i odwrotnie (raport wpisany przez ciebie, inny niż 59/599, zostaje). Program proponuje znaną już wymianę, w tej kolejności: **log tych zawodów** (najnowsze QSO z tą stacją), **call history**, a dla stref CQ i ITU **cty.dat**. Jeśli poprawisz strefę, zostaje twoja. Dla stacji ruchomych (/M, /MM, /AM, /R) pozycja z logu nie jest ponownie proponowana. W IARU HF stacje organizacji krajowych nadają skrót (DARC, R1…): pole przyjmuje go zamiast strefy ITU, a dla DA0HQ i podobnych nie jest proponowana żadna strefa. Wartość zaproponowana przez program (log, call history, strefa, IOTA, lokator) jest **szara i pochylona**, dopóki nie potwierdzisz jej w polu spacją, klawiszem Tab lub Enter albo nie wpiszesz jej ponownie: tak odróżniasz to, co usłyszałeś, od tego, czego oczekuje program. Zapis nie jest wstrzymywany; jeśli zmienisz znak, niepotwierdzona wartość zostaje zaktualizowana lub usunięta.

**Przechodzenie między polami.** Spacja lub Tab: następne pole, kolejno przez wszystkie: znak, RST tx, RST rx, numer, lokator. Shift+Tab: poprzednie pole. W obu raportach zaznaczona jest już druga cyfra: `2` zmienia 59 w 52. Jeśli wolisz od razu przejść do numeru, w **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Ustawienia › Radio, kluczownik i audio… › Klawisz Enter) włącz **Con Spazio: Salta i rapporti già scritti** (Spacja: Pomija raporty już wpisane); Tab zawsze przechodzi przez wszystkie pola.

**Zmiana raportu.** Z dowolnego pola **Alt+V** przechodzi do raportu odebranego, a **Alt+Shift+V** do nadanego, z zaznaczoną już drugą cyfrą; Enter, spacja lub Tab wracają tam, gdzie byłeś. Na końcu raportu możesz dopisać **s** (scatter), **a** (zorza) lub **m** (multipath): `59s`.

**Zmiana stacji.** Jeśli wybierzesz inną stację (spot, znak w tekście odebranym, w check partial), wiersz się czyści i zaczyna od nowa; jeśli tylko poprawiasz znak, wpisana już wymiana zostaje. Kompletnego, jeszcze niezapisanego QSO nie traci się jednym kliknięciem: za pierwszym razem pojawia się «⚠ QSO con … completo ma non registrato» (QSO z … kompletne, ale niezalogowane) i dopiero powtórzenie tego samego polecenia w ciągu 5 sekund je porzuca.

**Skrócone cyfry.** Przy włączonym **Numeri abbreviati** (Skrócone cyfry; domyślnie włączone, rozdział 15) w numerze kolejnym można wpisywać N = 9, T lub O = 0, A = 1: «1TN» zmienia się w 109 już podczas pisania. Log zapisuje cyfry.

### Wpisywanie swobodne: całe QSO w jednym wierszu

Jeśli wolisz wpisywać wszystko w jednym wierszu, jak w TACLog, włącz **Scrittura libera** (Wpisywanie swobodne) w **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Ustawienia › Radio, kluczownik i audio… › Klawisz Enter); domyślnie jest wyłączone. W polu znaku wpisz elementy w dowolnej kolejności, rozdzielone spacją: `IK1ABC JN45OM 59R 014`. Poniżej widać, dokąd trafia każdy z nich: na pomarańczowo wątpliwe, na czerwono nierozpoznane.

- **Spacja** rozdziela elementy; **Tab** wstawia je do pól i tam przechodzi; **Enter** umieszcza każdy element w jego polu, a QSO toczy się dalej jak zwykle.
- Nierozpoznany element zostaje w wierszu i QSO nie jest zapisywane, nawet przez Ctrl+Enter. Aby go poprawić, wpisz ten element ponownie.
- Jeśli element jest wątpliwy, do zapisania potrzebny jest drugi Enter.

| Wpisujesz | Oznacza |
|---|---|
| `59R` | raport odebrany 59 |
| `59SR`, `59AR`, `59MR` | raport odebrany, przez scatter, zorzę lub multipath |
| `59SS`, `59AS`, `59MS` | raport nadany, przez scatter, zorzę lub multipath |
| `59S` | raport odebrany, przez scatter; poniżej 5 GHz jest wątpliwy, bo może oznaczać «inviato» (nadany) |
| `45` | numer; jeśli to raport, wpisz `45R` |

### Enter: ESM lub styl CT/QARTest

Wybiera się go w **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Ustawienia › Radio, kluczownik i audio… › Klawisz Enter). Domyślnie jest ESM.

Do włączania i wyłączania podczas pracy służy przycisk **ESM** obok RUN: zielony = włączony. Przy włączonym ESM obramowane są przyciski F, które zostaną nadane po następnym Enterze. Działa w CW, RTTY i na fonii.

**Samoczynne przejście z RUN na S&P** (tylko KF; wyłącza się je przez **Run/S&P automatico** (Automatyczne Run/S&P), rozdział 15). F1 włącza RUN i zapamiętuje częstotliwość CQ, osobno dla każdego pasma. Jeśli przestroisz VFO o więcej niż 300 Hz w CW i RTTY albo o 1 kHz w fonii, program przechodzi na S&P; split się nie liczy. **Ctrl+Q** lub kliknięcie znacznika **CQ** na band map wraca na częstotliwość i emisję CQ, w trybie RUN. Jeśli zmienisz tryb sam, przyciskiem lub przez Alt+U, decydujesz ty, dopóki znów nie naciśniesz F1. Gdy częstotliwość się zmienia, automatyczne CQ się zatrzymuje.

**ESM (jak w N1MM)**, w RUN:

| Sytuacja | Enter wykonuje |
|---|---|
| pole znaku puste | F1 (CQ) |
| znak jest duplikatem | jak w pozostałych przypadkach: często ten, kto woła ponownie, nie ma cię w swoim logu. Przy wyłączonym **Lavora i doppi in RUN** (Rób duplikaty w RUN; rozdział 15): klawisz z «QSO B4» (domyślnie F7) |
| wymiana niepełna | F5 + F2 (jego znak i wymiana) i fokus na następne pole |
| odpowiedziano już temu znakowi, a kursor jest w polu wymiany, jeszcze pustym | F8 (AGN): prośba o powtórzenie |
| jak wyżej, ale w zawodach z lokatorem brakuje tylko lokatora albo tylko numeru | «LOC?» albo klawisz, który ma «NR?» w tekście lub w etykiecie (domyślnie F9): prosi tylko o to, czego brakuje |
| wymiana pełna | F3 (TU) i zapis QSO |
| wymiana pełna, ale znak poprawiono po odpowiedzi | F5 + F3 (poprawny znak i TU) i zapis QSO |
| wpisałeś inną stację w miejsce poprzedniej | F5 + F2 do nowej stacji; wymiana pierwszej zostaje usunięta |

W S&P:

| Sytuacja | Enter wykonuje |
|---|---|
| pole znaku puste | nic |
| kursor na znaku | F4 (mój znak), przy każdym naciśnięciu; kursor zostaje tam |
| kursor w wymianie, jeszcze niepełnej | F4 (mój znak) |
| kursor w wymianie, pełnej (nawet tylko zaproponowanej) | F2 (wymiana) i zapis |
| Ctrl+Enter przy pełnej wymianie | F2 (wymiana) i zapis, z dowolnego pola |

Gdy stacja ci odpowie, przejdź do wymiany spacją lub klawiszem Tab. Po odpowiedzi idzie się więc dalej tylko wtedy, gdy sam tak zdecydujesz, a wymiana zaproponowana przez program niczego sama nie zapisuje.

**Przestrojenie VFO w S&P** (tylko KF). Jeśli odejdziesz od stacji wpisanej, ale jeszcze niewywołanej, znak znika z pola, dzięki czemu nie zapiszesz stacji na częstotliwości innej. Zostaje na band map, tam gdzie był, z bladym znacznikiem «non chiamata» (niewywołana). Jeśli wpisałeś już wymianę, nic się nie zmienia. Wyłącza się to przez **Cambio di stazione in S&P** (Zmiana stacji w S&P; rozdział 15).

**Kiedy QSO trafia do logu.** QSO zostaje zapisane, gdy komunikat, który je kończy, naprawdę wychodzi w eter. Jeśli nie wyjdzie (radio lub port odłączone, PTT niegotowe, nadawanie niedozwolone, Esc przed rozpoczęciem), pola pozostają wypełnione i widać «⚠ … non registrato, il messaggio non è partito» (… niezalogowany, komunikat nie wyszedł): naciśnij ponownie Enter albo **Ctrl+Enter**, aby mimo to zapisać. Po Esc, gdy komunikat jest już w eterze, QSO jest w logu i program o tym mówi. Jeśli nie ma nic do nadania, zapis następuje od razu.

W fonii F5 + F2 to dwa komunikaty głosowe jeden po drugim, przy włączonym PTT.

**LOC? i NR?** W fonii, jeśli komunikat nie ma pliku WAV albo żaden klawisz nie nazywa się «NR?», nic nie jest nadawane, a ostrzeżenie mówi, by poprosić głosem: «Manca il numero: chiedilo a voce» (Brak numeru: poproś głosem). Aby prosił program, wybierz plik WAV i wpisz `NR?` w jego etykiecie. W CW i RTTY wychodzi AGN, jeśli komunikat «LOC?» jest pusty albo żaden klawisz nie ma «NR?». Aby zawsze mieć AGN, wyłącz **Manca un pezzo** (Brakuje części; rozdział 15).

**Styl CT/QARTest**: Enter zapisuje QSO, gdy wymiana jest pełna; Ins = jego znak i wymiana; + (także na klawiaturze numerycznej) = F3 (TU) i zapis. Jeśli brakuje pola: «⚠ manca …: QSO non registrato» (brak: … — QSO niezalogowane).

Klawisz **Ins** wysyła «jego znak + wymiana» także w trybie ESM.

**«NR?» po zapisaniu.** Przy pustym polu znaku F2, Ins i pozostałe komunikaty z numerem kolejnym powtarzają wymianę ostatniego zapisanego przez ciebie QSO, z jego numerem (F1 i F3 nie). W fonii dolny pasek pokazuje numer do powtórzenia głosem: «Ripeto 123 a …» (Powtarzam 123 do …).

### Znaki w kolejce (Alt+A)

Jesteś w RUN i woła cię dwóch naraz: wpisz pierwszy znak i naciśnij **Alt+A** (lub **Modifica › Metti in attesa il nominativo scritto** (Edycja › Ustaw wpisany znak w kolejce)). Znak trafia do wiersza «In attesa» (W kolejce), pole się zwalnia i robisz drugiego. Po zapisaniu QSO pierwszy z kolejki trafia **sam do pola**: nic nie jest nadawane, odpowiadasz sam klawiszem Enter. Działa w CW, SSB i RTTY; w CW i RTTY można też użyć **Ctrl + kliknięcie** na znaku w tekście odebranym.

- **Kliknięcie** znaku w kolejce: od razu do pola; **prawy przycisk**: usunięcie. Kolory są takie jak na band map.
- Stacje już zrobione wchodzą z ostrzeżeniem; przy wyłączonym **Lavora i doppi in RUN** (Rób duplikaty w RUN; rozdział 15) nie wchodzą.
- Jeśli wpisałeś już wymianę tej stacji, znak zostaje w polu.
- Wiersz się opróżnia, gdy zmienisz emisję, przestroisz się o więcej niż 1 kHz lub przejdziesz na S&P.

**Jeden komunikat.** W RTTY, gdy ktoś jest w kolejce, Enter kończący QSO wysyła zamiast F3 jeden wspólny komunikat, który woła też następnego: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. W CW dzieje się tak tylko po włączeniu **Nominativi in attesa in CW** (Znaki w kolejce w CW; rozdział 15): `DL1ABC TU NOW OK2XYZ 5NN 124`. W fonii nigdy.

**Niedokończone QSO na UKF.** Od 50 MHz w górę, jeśli odpowiedziałeś już stacji albo coś odebrałeś, a sygnał zanika, **Alt+A** umieszcza ją wśród QSO **Da finire** (Do dokończenia), pod polami. W S&P trafia tam zawsze. Numer się zwalnia: jeśli stacja zawoła ponownie, dostanie nowy.

- **Kliknięcie** znaku: częstotliwość, emisja i to, co odebrałeś, wracają na swoje miejsce, także elementy, których program nie rozpoznał.
- **Prawy przycisk**: **Gira l'antenna a …°** (Obróć antenę na …°), w ówczesnym kierunku, albo **Togli dall'elenco** (Usuń z listy). Antena obraca się tylko stąd.
- Widać sześć; pozostałe są w **altri … ▾** (kolejne … ▾).
- Lista zostaje także po zamknięciu programu. Stacja z niej znika, gdy zapiszesz QSO na tym paśmie, także z poprawionym znakiem; jeśli cofniesz ten zapis, wraca na listę, dopóki log jest otwarty. W grupie w IAC każdy widzi swoje.

### Kontrole przed zapisem

Przed zapisem program sprawdza pola:

| Pole | Kontrola |
|---|---|
| Lokator | 6 znaków (lub 8; 4 tam, gdzie dopuszcza to regulamin), poprawny |
| Kwadrat 4-znakowy | jeśli zawody wymagają kwadratu: poprawny (np. JN61); jeśli wymagają 6 znaków, QSO zapisuje się tylko przez Ctrl+Enter i jest warte 0 punktów, dopóki go nie uzupełnisz. Na 50 MHz dla stacji spoza Regionu 1 wystarczą 4 |
| Numer kolejny | tylko cyfry, najwyżej 5 |
| Strefa CQ | 1–40 |
| Strefa ITU | 1–90 (w IARU HF także skrót organizacji krajowej) |
| Pole z listą | wartość jest na liście dopuszczalnych (prowincje, stany, sekcje…) |

W zawodach UBA (UBA DX, PSK63, Spring, ON Contest) **sekcja UBA spoza listy** nie blokuje: QSO zapisuje się tak, jak zostało wpisane, a pod polami pojawia się «⚠ sezione … non in elenco — accettata come scritta» (sekcja … spoza listy — przyjęta tak, jak wpisana); QSO trafia też do QSO do sprawdzenia (File › Verifica del regolamento (Plik › Sprawdzenie regulaminu)). «XXX» (niebędący członkami) jest na liście: brak ostrzeżenia, ale w UBA DX nie liczy się jako mnożnik. Belgijskie znaki okolicznościowe (OR, OS, OQ, OP0…) liczą się jako osobny prefiks, wyznaczany jak w WPX (OR50UBA → OR50, OS0S → OS0).

To samo dotyczy stanów, prowincji i sekcji w zawodach ARRL (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day i w QSO party: skrót spoza listy zapisuje się tak, jak został wpisany, z ostrzeżeniem, ale **nie daje mnożnika**, dopóki go nie poprawisz. Skróty oznaczające to samo miejsce liczą się jako jeden: PQ i QC, PEI i PE, NWT i NT oraz prawie wszędzie NL i NF.

Jeśli pole jest błędne, QSO nie zostaje zapisane: komunikat mówi, co jest nie tak, a fokus przechodzi na to pole. **Ctrl+Enter** zapisuje mimo to.

Jeśli **wymiana jest niepełna**, Ctrl+Enter otwiera okno «QSO incompleto» (Niekompletne QSO): mówi, czego brakuje i że w tej postaci QSO jest warte 0 punktów. **Salvalo lo stesso (S)** (Zapisz mimo to) wpisuje je do logu z dopiskiem «(da completare)» (do uzupełnienia), **Non salvarlo (N)** (Nie zapisuj) je porzuca, Esc wraca do pól. W **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Ustawienia › Radio, kluczownik i audio… › Niekompletne QSO) możesz wybrać **Salva e consuma il numero** (Zapisz i zużyj numer): zapis następuje od razu, bez pytań. W żadnym z tych przypadków nic nie jest nadawane. QSO do uzupełnienia nie czyni duplikatem dobrego QSO zrobionego później; po uzupełnieniu odzyskuje punkty.

**Wątpliwy znak.** Jeśli znaku nie ma w bazach, a jest podobny, zaraz po tym, jak przestaniesz pisać (lub wyjdziesz z pola), pod polami pojawia się «… non è nel database; forse …» (… nie ma w bazie danych; może …). To tylko ostrzeżenie: nie zatrzymuje klawisza Enter.

**Nieznany kraj i stacje przenośne.** Pod polami może pojawić się też «paese sconosciuto: controlla il nominativo» (nieznany kraj: sprawdź znak), gdy cty.dat go nie rozpoznaje, oraz «già collegato come IK1ABC alle 12:34» (już zrobiony jako IK1ABC o 12:34), gdy stacja jest już w logu z /P, /QRP, /M lub /A albo bez. Wyłącza się je w **Tasto Invio** (Klawisz Enter; rozdział 15).

Dalej są **łagodne ostrzeżenia**, które wymagają drugiego Entera:

- lokator różny od znanego dla tego znaku (poza zawodami UKF; dla UKF patrz niżej);
- numer kolejny znacznie wyższy od odebranych w ostatnich dwóch godzinach (potrzeba co najmniej 10 QSO);
- częstotliwość poza wszystkimi pasmami («… kHz è fuori da ogni banda: nel log andrebbe nei …» (… kHz leży poza wszystkimi pasmami: w logu trafiłoby na …)).
- niemożliwy raport (np. 95);
- niedokończony znak (np. «IK8?»);

- IOTA: numer referencyjny, którego nie ma na liście, należący do innego kraju DXCC niż znak, lub inny niż ten, który wynika dla tego znaku (z logu, call history, spotu z klastra lub z kraju).

Przy pierwszym Enter pojawia się ostrzeżenie (na żółto, z «Invio di nuovo per registrare» — Enter ponownie, aby zapisać); przy drugim Enter QSO zostaje zapisane.

**Zawody UKF: lokator do potwierdzenia.** W zawodach z wymianą lokatora (od 50 MHz w górę), jeśli odebrany lokator nie zgadza się z lokatorem z poprzedniego QSO z tą samą stacją w tym logu, z call history lub z baz danych (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), przed zapisem pojawia się krótkie pytanie, na przykład «JN61FW atteso (call history): registro JN61FX?» (oczekiwany JN61FW (call history): zapisać JN61FX?). **Enter** = Tak, QSO zapisuje się z wpisanym lokatorem; **Esc** = Nie, powrót do pola lokatora, aby go poprawić. Jeśli stacja jest znana z kilku kwadratów, a wpisany lokator jest jednym z nich, program o nic nie pyta. Nietypowe odległości nie są zgłaszane w trakcie łączności, tylko przy sprawdzeniu regulaminu.

**Lokator i kraj.** Jeśli w tym kwadracie nie są znane stacje z tego kraju, pod polami pojawia się na przykład «JN41: qui non si conoscono stazioni DL» (JN41: nie są tu znane stacje DL). Nie zatrzymuje klawisza Enter; w zawodach przez Księżyc tego nie ma.

**Nieusłyszany lokator.** Jeśli zapiszesz QSO z lokatorem jeszcze szarym, czyli zaproponowanym przez program, QSO zostaje oznaczone «(loc. non confermato)» (lok. niepotwierdzony). Aby go potwierdzić, przejdź przez pole spacją, klawiszem Tab lub Enter przed zapisaniem; później użyj **Locatore confermato** (Lokator potwierdzony; Ctrl+prawy przycisk na QSO) albo usuń oznaczenie w **Modifica QSO** (Edycja QSO). Oznaczenie zostaje w twoim logu: nie trafia do plików do wysłania.

### IOTA: grupa i mnożnik na drugiej emisji

W zawodach z polem IOTA (RSGB IOTA):

- gdy pole zawiera numer referencyjny, w pierwszym wierszu pod polami pojawia się **numer · nazwa grupy** (np. «EU-017 · Eolie (Aeolian) Islands»); potrzebna jest lista IOTA w folderze `dati` (rozdział 2);
- po wpisaniu znaku puste pole IOTA wypełnia się samo oczekiwanym numerem: najpierw z logu zawodów, potem z call history, potem z ostatniego spotu z klastra z numerem w komentarzu, wreszcie z kraju DXCC, jeśli odpowiada on jednej grupie IOTA (np. G = EU-005). Jeśli go poprawisz, zostaje twój;
- na żółto ostrzeżenia: nieistniejący numer, z innego kraju DXCC, inny niż oczekiwany;
- w zawodach, w których ten sam mnożnik liczy się według pasma **i emisji** (IOTA: CW i SSB), jeśli numer został zaliczony na jednej emisji, a na drugiej nie, pojawia się np. «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 zaliczona na CW na 20 m, brak na SSB): to moment, by poprosić o QSY na fonię albo zapamiętać to, gdy stacja przejdzie na SSB.

### Polecenia w polu znaku

Wpisz i naciśnij Enter:

| Wpis | Efekt |
|---|---|
| częstotliwość w kHz (np. `14025.3`) | QSY na tę częstotliwość |
| częstotliwość poniżej 1000 (np. `025.3`) | QSY w tym samym paśmie: zachowane zostają bieżące MHz |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | zmiana emisji |

### Duplikaty, mnożniki i punktacja

Wynik przelicza się sam przy każdym QSO, edycji lub usunięciu. Duplikaty zostają w logu z «(dupe)» i są warte zero.

**Stacje /MM w CQ WW (CW, SSB i RTTY).** Stacje morskie ruchome nie mają kraju: liczą się tylko jako mnożnik strefy, nigdy jako kraj, bez ostrzeżeń. Strefa to ta, którą odbierasz (strefa znaku domowego nie jest proponowana ani porównywana z cty.dat); punkty liczy się według kontynentu tej strefy (I2XYZ/MM w strefie 15 jest wart 1 punkt dla Włocha, a nie zero jak ten sam kraj). Strefy leżące na dwóch kontynentach (20, 28, 40) i /MM bez strefy liczą się jako inny kontynent. W WPX /MM nie zmienia prefiksu. Nadawany numer kolejny to najwyższy już nadany + 1, więc po usunięciu się nie powtarza. Czy jest wspólny, czy zaczyna się od 001 na każdym paśmie, decyduje regulamin zawodów (IARU R1 VHF/UHF/µW i prawie wszystkie zawody UKF z km: osobno na pasmo; Field Day di Ferragosto: wspólny). W niektórych zawodach zależy to od **kategorii**: w CQ WPX multi-two i multi-multi, w ARI DX i Russian DX multi-multi, w OK-OM DX multi-two i w Trans-Tasman multi-multi zaczyna się od 001 na każdym paśmie, w pozostałych kategoriach jest wspólny. Wybór widać w **Impostazioni › Dati e categoria di questo contest** (Ustawienia › Dane i kategoria tych zawodów), w wierszu «Progressivo» (Numer kolejny).

### Poprawianie logu

| Czynność | Jak |
|---|---|
| Edytować QSO | dwukrotne kliknięcie wiersza lub **Modifica › Modifica QSO selezionato (o l'ultimo)** (Edycja › Edytuj zaznaczone (lub ostatnie) QSO) |
| Usunąć QSO | Del na wierszu lub **Modifica › Cancella QSO selezionato** (Edycja › Usuń zaznaczone QSO); program prosi o potwierdzenie |
| Cofnąć ostatnią zmianę | **Ctrl+Shift+Z** lub **Modifica › Annulla ultima modifica al log** (Edycja › Cofnij ostatnią zmianę w logu) |
| Wyczyścić wiersz wprowadzania | **Alt+W** |
| Przypisać znakowi właściwy kraj | Ctrl+prawy przycisk na QSO w logu, **… è di…** (… jest z…) |

**Przed usunięciem** okno mówi, które to QSO i co tracisz (mnożniki i punkty): **Cancella (C)** (Usuń), **Non contare, X-QSO (N)** (Nie licz, X-QSO), **Annulla (A)** (Anuluj). Enter i Esc anulują. Pytanie wyłącza się w **Modifica › Chiedi prima di cancellare** (Edycja › Pytaj przed usunięciem).

Okno **Modifica QSO** (Edycja QSO):

| Pole | Działanie |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (czas UTC) | czas QSO |
| Frequenza (częstotliwość) | w kHz (14025.0) lub w MHz (14.025); pasmo jest przeliczane z częstotliwości |
| Modo (emisja) | emisja QSO; przy przejściu z CW na SSB domyślne raporty 599 zmieniają się w 59 i odwrotnie, także w nadanej wymianie |
| Nominativo (znak) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Odebrane: RST, Odebrane: Lokator, …) | jedno pole dla każdego elementu wymiany w zawodach (jak osobne pola ADIF: RST_RCVD, SRX, GRIDSQUARE…); jeśli QSO ma dodatkowe wartości, pojawia się **Ricevuto: altro** (Odebrane: inne) |
| RST inviato (RST nadane) | jeśli je zmienisz i nie ruszysz nadanej wymiany, wymiana też się zaktualizuje (RST_SENT w ADIF) |
| Progressivo inviato (nadany numer kolejny) | jeśli zmienisz numer, a nie ruszysz nadanej wymiany, wymiana też się zaktualizuje |
| Scambio inviato (wymiana nadana) | tak, jak wygląda w Cabrillo (np. 599 015) |
| Trasmettitore (nadajnik) | tylko w kategoriach z dwoma sygnałami: kto zrobił QSO, TX1 czy TX2 (run czy mult); to ostatnia kolumna Cabrillo |
| Registrato col CAT perso (zalogowane bez CAT) | tylko w takich QSO: usuń oznaczenie po sprawdzeniu pasma i częstotliwości |
| Locatore non confermato (lokator niepotwierdzony) | tylko w takich QSO: usuń oznaczenie, jeśli naprawdę go usłyszałeś; po zmianie lokatora znika samo |

Edytowana jest kopia: QSO w logu zmienia się dopiero po OK. Jeśli godzina, częstotliwość lub numer kolejny są nieprawidłowe, okno pozostaje otwarte i mówi, co jest nie tak; niemożliwą wartość (strefa 82, nieistniejąca prowincja) można zachować przez **Salva lo stesso** (Zapisz mimo to). Cofanie dotyczy wprowadzeń, edycji i usunięć wykonanych od otwarcia logu; serię QTC zapisaną razem usuwa się za jednym razem, tak samo import. W pracy wielooperatorskiej cofa tylko to, co zrobiłeś na tym komputerze, i dociera też do pozostałych stanowisk. **Non contare (X-QSO)** (Nie licz): pole wyboru w oknie edycji (prawy przycisk na wierszu) albo pozycja menu Modifica zostawia QSO w logu z 0 punktów i bez mnożników; wiersz pokazuje «(non conta)», a w Cabrillo QSO wychodzi jako `X-QSO:`, dzięki czemu korespondent nie zostaje uznany za «nie ma w logu». Z tą stacją można pracować ponownie. Wiersze `X-QSO:` z zaimportowanego Cabrillo też się nie liczą. W plikach EDI łączność wychodzi jako wiersz `ERROR`: 0 punktów, zostają godzina i nadany przez ciebie numer.

**Ten znak jest z…** Jeśli cty.dat przypisuje stacji błędny kraj (wyprawa, znak okolicznościowy), prawy przycisk na spocie i **… è di…** (… jest z…) albo Ctrl+prawy przycisk na QSO w logu: wyszukaj kraj i, jeśli trzeba, wpisz strefy CQ i ITU. Działa też z /P, /M i /QRP, we wszystkich zawodach; punkty i mnożniki są od razu przeliczane. **Togli l'eccezione** (Usuń wyjątek) przywraca stan z cty.dat.

### Godziny aktywności i przerwy (Ctrl+O)

Wiele regulaminów ogranicza godziny aktywności pojedynczego operatora: CQ WPX 36 godzin z 48, WAE 36 z 48, ARRL 10 m 36 z 48, Sweepstakes 24 z 30 (wszystkie stacje), ARRL RTTY Roundup 24 z 30 z najwyżej dwiema przerwami, NAQP 10 z 12, IOTA 12 z 24 w kategorii 12-godzinnej, CQ WW i WPX «Classic» 24 z 48, VHF «6 godzin» w najwyżej dwóch okresach. CQ WW, ARRL DX i IARU HF nie mają limitów. **Visualizza › Ore di attività e pause** (Widok › Godziny aktywności i przerwy) (Ctrl+O) pokazuje, dla kategorii wybranej w *Dati e categoria di questo contest* (Dane i kategoria tych zawodów):

- zasady: maksymalne godziny, minimalną przerwę, maksymalną liczbę przerw lub okresów, zasadę 10 minut i zmiany pasma na godzinę w multi, ze źródłem w regulaminie (limity jeszcze niepotwierdzone są oznaczone jako tymczasowe);
- dużymi cyframi godziny wykorzystane, te, które zostały (zielony, pomarańczowy poniżej 30 minut, czerwony, gdy się skończyły), trwającą przerwę i ile przerwy musisz jeszcze zrobić, żeby dotrwać do końca;
- oś czasu zawodów: aktywność na niebiesko, ważne przerwy na zielono, za krótkie luki (liczone jako aktywność) na pomarańczowo, zgłoszone przerwy nad paskiem, «teraz» na czerwono;
- listę odcinków bez QSO, z tymi, które liczą się jako przerwa, i tymi, które nie;
- porady: o której skończą się godziny, jeśli pracujesz bez przerwy, ile przerw zostało, godziny doby z najmniejszą dotąd liczbą QSO (najlepsze na przerwę).

**Jak się je liczy.** Tak jak robią to log checkery, każda minuta z co najmniej jednym QSO (lub QTC w WAE) to aktywność; ciąg minut bez QSO jest ważną przerwą tylko wtedy, gdy osiąga minimalny czas, inaczej liczy się jako aktywność. Między dwoma QSO zostaw więc minutę więcej niż minimum: dla przerwy 60 minut, po QSO o 12:00 następne o 13:01 lub później (12:00 → 13:00 zostawia tylko 59 wolnych minut). Czas przed pierwszym QSO i po ostatnim to przerwa; w Stew Perry także te minuty liczą się jako aktywność, jeśli luka jest krótsza niż 30 minut. W ARRL RTTY Roundup liczą się tylko dwie najdłuższe przerwy. Jeśli przekroczysz limit, program podaje, od której godziny i ile QSO może się nie liczyć (wiele regulaminów liczy tylko pierwsze godziny). To tylko ostrzeżenie, z wyjątkiem 6-godzinnych kategorii UKF (niżej): możesz dalej zapisywać, a nadmiarowe QSO zostają w logu i w wyniku (także w Sweepstakes, 24 godziny z 30): decyduje log checker.

**6-godzinne kategorie UKF** (Trofeo ARI 59 i 60, Marconi 59, IARU 6H i podobne). Liczenie zaczyna się od pierwszego QSO i nie da się tego wybrać: ważna jest pierwsza wystarczająco długa przerwa, mierzona od QSO do QSO. Tutaj QSO zrobione po 6 godzinach zostają w logu, ale są warte 0 punktów. W Marconi 6 godzin liczy się ciągiem, razem z przerwami. Tam, gdzie godziny liczy się osobno dla każdego pasma (Trofeo ARI, Marconi, IARU 6H), także okno i ostrzeżenia liczą każde pasmo oddzielnie: okno pokazuje używane pasmo albo pasmo ostatniego QSO i pisze, które to. W sprawdzeniu regulaminu pasmo jest na początku wiersza, np. «2 m: …».

**Wynik Classic.** Jeśli w kategorii jest nakładka CLASSIC (CQ WW, CQ WPX), pod wynikiem pojawia się «Classic (prime 24 h di attività)» (Classic (pierwsze 24 h aktywności)) z wynikiem tylko z pierwszych 24 godzin aktywności, liczonych jak wyżej z przerwami co najmniej 60-minutowymi: regulamin mówi, że jeśli log ma ich więcej, liczą się tylko pierwsze 24. Jeśli je przekroczyłeś, wiersz podaje, od której godziny QSO nie liczą się do Classic; zwykły wynik pozostaje wynikiem całego logu. Ten sam wiersz jest w podsumowaniu i w sprawdzeniu regulaminu.

**FT4 Field Day, kategorie 12-godzinne.** W polu «Czas» wybierz 12-HOURS: program sam liczy 12 godzin zegarowych UTC z największą liczbą punktów, także nienastępujących po sobie; obok wyniku widać na przykład «(12/20 h)».

**Zgłoszone przerwy.** «Inizio pausa» (Początek przerwy) i «Fine pausa» (Koniec przerwy) oznaczają przerwę, którą właśnie robisz; «Aggiungi pausa…» (Dodaj przerwę…) wpisuje ją ręcznie (`gg/mm hh:mm - gg/mm hh:mm`, także samo `hh:mm - hh:mm`, z notatką po średniku). Program mówi, czy jest ważna, czy za krótka, albo czy jest w niej QSO. Zawsze liczą się minuty bez QSO w logu: zgłoszenie przerwy służy do jej śledzenia. Początek zawodów wynika z regulaminu i pierwszego QSO; przez «Cambia inizio…» (Zmień początek…) wybierasz go sam. W zawodach turowych lub wieczornych początek wpisany ręcznie dotyczy tylko swojej tury, tej z danego dnia o najbliższej godzinie: pozostałe pasma i pozostałe wieczory zachowują swoje godziny. **Próbne QSO.** O godzinie rozpoczęcia, jeśli w logu jest niewiele QSO (najwyżej 30) z poprzednich trzech godzin, program pyta, czy je zarchiwizować i zacząć od 001; pełna kopia logu zostaje w folderze logów, w pliku `.prova-….yalog`. Okno nie przejmuje fokusu, więc możesz dalej pisać. Jeśli regulamin nie podaje godziny, pytanie pojawia się dopiero po wybraniu jej przez «Cambia inizio…».

**Trwająca przerwa.** W zawodach z limitem godzin po 10 minutach bez QSO obok zegara pojawia się na przykład «Pausa 0:42, valida alle 04:01» (Przerwa 0:42, ważna o 04:01); gdy staje się ważna, zmienia się w «già valida» (już ważna). Jeśli wznowisz pracę w ostatnich 20 minutach, zanim będzie ważna, a tej przerwy potrzebujesz, program ostrzega i polecenie nie zostaje wykonane: powtórz je, aby wznowić, Esc, aby zostać na przerwie. Jeśli już wołasz, o nic nie pyta.

**Czasy na paśmie.** Jeśli twoja kategoria ma regułę 10 minut lub maksymalną liczbę zmian na godzinę, obok zegara widać «20 m: libero alle 14:13» (20 m: wolno od 14:13) i «cambi 9/10» (zmiany 9/10): dotyczy to także pojedynczych operatorów (na przykład w EUHFC, gdzie liczy się też zmiana emisji). Na pomarańczowo jesteś na granicy, na czerwono QSO zrobione teraz byłoby niezgodne z regułą; jeśli przejdziesz za wcześnie, ostrzeżenie mówi dlaczego. Przy jednym komputerze nadawanie nie jest blokowane; przy kilku stanowiskach w sieci tak, z wyjątkiem mikrofonu (rozdział 12, **TX VIETATO** (TX ZABRONIONE)).

Oba liczniki i ich ostrzeżenia wyłącza się w oknie godzin aktywności (Ctrl+O).

**CQ Bande Basse Italia, 160 m.** Regulamin pozwala na najwyżej 10 minut od pierwszego QSO na 160, potem 10 minut przerwy; QSO na innym paśmie kończy sesję. Obok zegara jest odliczanie («160 m: do 18:42» lub «160 m: przerwa do 18:53»), z ostrzeżeniem 2 minuty przed końcem. QSO podczas przerwy można zapisać, ale program ostrzega; mówi o tym także wtedy, gdy przejdziesz na 160 m przed końcem przerwy. Odebrany numer MDXC wpisuje się w trzecie pole: jest wart 10 punktów (20 za IQ i IY).

Gdy zostaje 30 i 10 minut aktywności, i gdy się skończą, na dolnym pasku pojawia się ostrzeżenie (wyłącza się je w tym samym oknie).

**Komputer nie zasypia.** W czasie zawodów, przy otwartym logu, komputer nie przechodzi w stan uśpienia, a ekran pozostaje włączony; po zawodach lub po zamknięciu programu wszystko wraca do poprzedniego stanu. Domyślnie jest włączone, wyłącza się w tym oknie. W systemie Linux potrzebny jest `systemd-inhibit`, na Macu `caffeinate`, zwykle już obecne; w systemach Linux i Mac nie zostało to jeszcze sprawdzone.

**Zegar.** Przy uruchomieniu, a potem co godzinę program pyta serwer NTP o czas (pool.ntp.org, potem time.google.com) i ostrzega, jeśli zegar komputera myli się o więcej niż 2 sekundy, podając o ile: zsynchronizuj czas w systemie operacyjnym, najlepiej przed zawodami, bo czasy QSO pochodzą z komputera. Czas komputera nie jest zmieniany. Sprawdzanie wyłącza się lub powtarza od razu w oknie godzin aktywności; jeśli nie ma sieci lub port UDP 123 jest zamknięty, program mówi o tym raz: porównaj czas ręcznie.

### Sprawdzenie regulaminu i QSO do sprawdzenia

**File › Verifica del regolamento** (Plik › Sprawdzenie regulaminu) sprawdza log przed wysłaniem: kategorię, moc nadawaną w wymianie powyżej maksimum kategorii (ARRL DX spoza W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Nadana moc 1000 W, kategoria LOW (maks. 100 W))), QSO niedozwolone lub poza segmentem, godziny aktywności i przerwy, wynik Classic, jeśli zadeklarowany, regułę 10 minut i zmiany pasma (liczone osobno dla nadajnika, a także dla emisji tam, gdzie mówi tak regulamin), numery kolejne, które nie rosną, dokąd i kiedy wysłać log. Pod spodem jest lista **QSO da rivedere** (QSO do sprawdzenia), po jednym w wierszu z powodem:

- znak, którego nie ma w MASTER.SCP (dla /P, /MM i podobnych liczy się też znak domowy): «unico, non in MASTER.SCP» (unikalny, brak w MASTER.SCP), jeśli zaliczyłeś go tylko raz, w przeciwnym razie ile razy;
- bez wczytanego MASTER.SCP wszystkie unikalne znaki;
- strefa CQ lub ITU inna niż oczekiwana: z call history albo z cty.dat w krajach z jedną strefą (dla USA, Kanady, azjatyckiej Rosji, Australii, Brazylii i innych krajów z wieloma strefami tylko z call history). Stacje /MM w CQ WW nie są porównywane.
- zawody UKF (oprócz tych przez Księżyc): odległość powyżej prawdopodobnego maksimum dla pasma i emisji, «spesso un locatore copiato male» (często źle przepisany lokator). Maksima w fonii i CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 i 9 cm 1000, 6 i 3 cm 900, 24 GHz 600, fale milimetrowe 400–200; z FT8/FT4 i meteor scatter (MSK144, JT6M, FSK441) nieco więcej (2 m: 2500 i 2400 km). Pasmo 6 m (Es, F2) nie jest sprawdzane.
- ARRL 160 m: sekcja ARRL/RAC niezgodna z obszarem znaku (np. W1ABC nadający STX; KH6 = PAC, KL7 = AK, KP4 = PR lub VI, VE3 = ONE/ONN/ONS/GH). W trakcie QSO to samo ostrzeżenie pojawia się pod polami («— accettata come scritta» (przyjęta tak, jak wpisana)), a QSO zapisuje się bez zmian: w USA można pracować poza własnym obszarem, przenośny «W1ABC/5» liczy się dla obszaru 5.
- wartość przyjęta spoza listy (np. «sezione QQQ non in elenco» (sekcja QQQ spoza listy) albo powiat w SP DX RTTY, którego nie ma na oficjalnej liście);
- QSO zapisane przy zerwanym CAT: «controlla banda e frequenza» (sprawdź pasmo i częstotliwość);
- QSO zrobione w pracy wielooperatorskiej, gdy reguła zabraniała nadawania: «controlla i cambi di banda» (sprawdź zmiany pasma; rozdział 12);
- emisja nieprzewidziana w zawodach: 0 punktów;
- pasmo lub emisja na tym paśmie, których regulamin nie dopuszcza;
- QSO do uzupełnienia, z tym, czego brakuje, oraz QSO zrobione po końcu zawodów;
- lokator niepotwierdzony i lokator niezgodny z krajem;
- niemożliwy raport i niepełny znak;
- nieznany kraj oraz ta sama stacja zrobiona z /P, /QRP, /M lub /A i bez;
- strefa, województwo, sekcja, wyspa lub lokator inne niż te, które ta sama stacja podała w pozostałych QSO: «Strefa 04, w innych QSO 05»;
- znak zrobiony tylko raz i prawie taki sam jak zrobiony kilka razy: «podobny do K5ZD, zrobiony 3 razy».

**ARRL 10 m, wymiana mieszana.** W/VE i XE (także KH6 i KL7) nadają stan lub prowincję, DX numer kolejny. Jeśli DX nada skrót albo W/VE/XE nada liczbę, QSO zapisuje się tak, jak zostało wpisane, z nieblokującym ostrzeżeniem pod polami («… — accettato come scritto» (przyjęte tak, jak wpisane)); sprawdzenie regulaminu podaje, ile ich jest. QSO jest warte swoich punktów; liczba zamiast stanu nie daje mnożnika, natomiast dla DX mnożnik i tak wynika ze znaku.

**QTC w WAE.** Sprawdzenie regulaminu i kontrole Cabrillo mówią też, czy nadane przez ciebie QTC różni się od QSO w jego obecnej postaci w logu («mandato «0648 DL1ABC 12», nel log adesso «0648 DL1ABD 12»» (nadano «0648 DL1ABC 12», w logu jest teraz «0648 DL1ABD 12»)) albo czy tego QSO już nie ma. W pliku zostaje QTC takie, jakie naprawdę nadano.

**Dwukrotne kliknięcie** wiersza otwiera **Modifica QSO** (Edycja QSO); po OK lista się odświeża. Poprawne znaki zostają bez zmian: lista służy do ich ponownego sprawdzenia, niczego nie usuwa.

W WAE dalej jest lista **QTC da rivedere** (QTC do sprawdzenia), jeden wiersz na serię: czas poza okresem zawodów; znak z odebranego wiersza, którego nie ma w MASTER.SCP (jeśli wczytany); niepełna seria (mniej wierszy niż zadeklarowano w «n/m») lub wiersz bez czasu, znaku lub numeru; numeracja własnych serii z pominięciem, powtórzeniem lub wstecz oraz seria od tej samej stacji odebrana dwa razy; więcej niż 10 QTC z tą samą stacją; QSO przekazane tej samej stacji; QTC w niedozwolonym kierunku (EU-EU albo DX-DX w CW/SSB).

## 6. Makra F1–F12

Klawisze F1–F12 (lub przyciski po prawej od wiersza wprowadzania) wysyłają makro bieżącej emisji: CW, RTTY (także PSK i inne emisje cyfrowe) lub komunikat głosowy w SSB, FM i AM. Na przycisku widnieje etykieta makra.

**Prawy przycisk myszy na przycisku**: otwiera się okienko z komunikatem tego klawisza, w używanej emisji i serii; **Tutte le macro…** (Wszystkie makra…) otwiera pełne okno.

**Inne komunikaty w S&P.** Każdy klawisz może mieć własny komunikat dla S&P, w CW, RTTY i fonii. Jest to opcjonalne: jeśli jest pusty, w S&P obowiązuje ten z RUN, a domyślnie wszystkie są puste. Aby go wpisać, przejdź na S&P i naciśnij prawy przycisk na przycisku: **Messaggio di RUN…** (Komunikat RUN…) otwiera ten z RUN, **Togli la versione S&P** (Usuń wersję S&P) wraca do wspólnego komunikatu. Przyciski z komunikatem S&P są pisane *kursywą*. Jeśli F1 w S&P ma komunikat bez «CQ» (na przykład `QRL?`), nie włącza RUN. Komunikaty QTC mają tylko jedną serię.

### Makra domyślne

| Klawisz | CW | RTTY | SSB (etykieta) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (wymiana) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (mój znak) |
| F5 | `!` | `!` | Suo call (jego znak) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** to komunikat bez klawisza: wysyła go ESM, gdy brakuje tylko lokatora. W CW i RTTY wpisuje się go w **Controlla i messaggi** (Sprawdź komunikaty; niżej) albo w oknie komunikatów, wiersz **ESM: manca il locatore** (ESM: brakuje lokatora); w fonii jest to plik WAV, który wybiera się tam.

### Sprawdzanie komunikatów (Controlla i messaggi)

Za każdym razem, gdy zaczynasz nowe zawody, po podstawowych danych otwiera się **Controlla i messaggi** (Sprawdź komunikaty). Jest tam zakładka dla każdej emisji zawodów: po lewej widać, jak komunikat jest zapisany, po prawej, jak wyjdzie w eter, z przykładowym znakiem. Tutaj nic nie jest nadawane.

- Problemy są oznaczone ⚠: CQ puste lub bez twojego znaku, wymiana pusta lub brakująca, nierozpoznane polecenie w nawiasach klamrowych, plik WAV, którego już nie ma.
- W CW i RTTY poprawiasz tekst na miejscu; w fonii **▶** odtwarza plik, bez PTT.
- W zawodach z lokatorem ostatni wiersz, **ESM**, to komunikat «LOC?».
- **Vanno bene, comincia** (Są w porządku, zaczynam; także Enter) zapisuje; **Tutte le macro…** (Wszystkie makra…) otwiera pełne okno; **Chiudi senza cambiare** (Zamknij bez zmian) zostawia wszystko tak, jak było.

### Zmienne

| Zmienna | Zamienia się na |
|---|---|
| `*` lub `{MYCALL}` | twój znak |
| `!` lub `{CALL}` | znak z pola |
| `#` lub `{NR}` | numer kolejny do nadania (3 cyfry) |
| `{EXCH}` | wymianę do nadania zgodnie z zawodami; raport pochodzi z pola **RST tx** |
| `{LOC}` | twój lokator |
| `{WIPE}` | nie nadaje: czyści wiersz wprowadzania |
| `{SPOT}` | nie nadaje: wysyła do klastra spot znaku z pola na bieżącej częstotliwości |
| `{LOG}` | loguje QSO po komunikacie, w CW, RTTY i na fonii. Przy niepełnej wymianie nie nadaje i ostrzega; przy pustym polu znaku tylko wysyła komunikat |
| `<` i `>` (tylko CW) | prędkość +2 lub −2 WPM od tego miejsca; na końcu komunikatu wraca prędkość wybrana przez PgUp / PgDn, nawet jeśli w międzyczasie ją zmieniłeś |
| `{CR}` (tylko RTTY) | nowy wiersz w tym miejscu |

W CW 599 zawsze staje się 5NN; w numerze kolejnym zera i dziewiątki skraca się zgodnie z **Numeri tagliati in CW** (Skrócone cyfry w CW, rozdział 15). Strefy i inne pola zawsze zostają w cyfrach: w CQ WW nadaje się «5NN 15», także gdy numer kolejny QSO jest tą samą liczbą co strefa. W ARRL DX spoza W/VE moc nadaje się dokładnie tak, jak wpiszesz ją w *Potenza (W)* (Moc (W)) w danych stacji («5NN 100», «5NN 1000»): bez automatycznego 1K czy KW i bez skróconych cyfr; jeśli wolisz «KW» albo «1TT», wpisz je w makrach.

Domyślne makra nie zawierają `{LOG}`: aby go użyć, dopisz go na końcu komunikatu z pozdrowieniem, na przykład F3 = `TU * {LOG}`. Przy włączonym ESM QSO i tak loguje się tylko raz.

### Automatyczny nowy wiersz w RTTY

W sekcji RTTY okna makr jest **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Automatyczny nowy wiersz — nowy wiersz przed i po każdym makrze RTTY, zalecane), domyślnie włączone. Każde makro zaczyna się w nowym wierszu i kończy znakiem nowego wiersza, jak w MMTTY i programach zawodniczych: odbierający widzi każdą relację w osobnym wierszu. Gdy wyłączone, nadawany jest tylko tekst ze spacją na końcu.

### Import makr N1MM

**File › Importa › Macro N1MM (.mc)…** (Plik › Importuj › Makra N1MM (.mc)…) wczytuje jeden lub kilka plików `.mc`. Używane są klawisze F1–F12 obu sekcji, RUN i S&P; klawisze S&P takie same jak w RUN nie są kopiowane. Grupa ustalana jest tak: plik z WAV lub z «SSB» w nazwie → komunikaty głosowe; «Digi» lub «RTTY» w nazwie albo `{TX}` w treści → RTTY; w pozostałych przypadkach CW. Zmienne N1MM są konwertowane (`{SENTRST}` → 599, `#` → `{NR}`); te, których YA-CONTEST nie zna, są usuwane.

## 7. CW

### Nadawanie

Kluczownik wybiera się w **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Ustawienia › Radio, kluczownik i audio › Kluczowanie CW):

| Wybór | Jak nadaje |
|---|---|
| none | bez kluczownika |
| winkeyer | WinKeyer na wybranym porcie; prędkość, waga i czasy PTT (używanego pasma) pochodzą z YA-CONTEST |
| dtr / rts | linia DTR lub RTS portu szeregowego (także tego samego co CAT, przez wewnętrzny mostek) |
| audio | ton CW na wejście audio radia, które pozostaje w USB/AM/FM; komunikaty wywoływane jeden po drugim ustawiają się w kolejce |
| cat | CW generuje radio przez CAT, jeśli Hamlib na to pozwala |

Przy DTR/RTS, jeśli PTT używa tej samej linii co kluczownik, osobne PTT nie jest używane.

**Prędkość.** PgUp / PgDn: ±2 WPM, od razu także w kluczowniku (od 10 do 60 WPM). Prędkość jest zapamiętywana. W makrach `<` i `>` zmieniają ją na odcinku; jeśli w trakcie tego odcinka naciśniesz PgUp lub PgDn, różnica zostaje.

**CW przez CAT.** Prędkość z YA-CONTEST trafia także do kluczownika radia, jeśli przyjmuje ono polecenie; w przeciwnym razie zostaje ta ustawiona w radiu. Radia **Yaesu** (np. FTDX10, FT-891) nadają tylko całe słowa: to, co piszesz na klawiaturze CW, wychodzi po spacji lub po krótkiej przerwie, a każde słowo czeka na koniec poprzedniego. Icom, Kenwood i Elecraft przyjmują także pojedyncze litery. **Klawiatura CW przez CAT** (Ustawienia › Radio, kluczownik i audio) pozwala wybrać: automatycznie, litera po literze, całymi słowami. Jeśli coś nie działa, włącz **Dziennik szczegółowy**: plik `dettaglio.log` w folderze diagnostyki mówi, co wyszło, kiedy i z jakim błędem.

**Waga.** **Peso del CW** (Waga CW): 50 = normalna (kreska = 3 kropki), wyżej = cięższe znaki, od 25 do 75. Dotyczy DTR/RTS, WinKeyer i audio.

**Esc** natychmiast zatrzymuje nadawanie, niezależnie od tego, gdzie jest fokus.

Nadany tekst pojawia się na czerwono w panelu **Testo ricevuto** (Tekst odebrany), w nowym wierszu, **znak po znaku w miarę nadawania** (z WinKeyer i kluczownikiem na DTR/RTS; przy CW przez CAT cały na starcie), gdy panel jest widoczny (CW z włączonym dekoderem). Jeśli przerwiesz klawiszem **Esc**, widzisz, dokąd doszło nadawanie.

### Klawiatura CW (Ctrl+K lub Alt+K)

Tylko w CW. **Ctrl+K** lub **Alt+K** otwiera okienko **Tastiera CW** (Klawiatura CW):

- przy otwarciu włącza się PTT (po sprawdzeniu pracy wielooperatorskiej i wzmacniacza);
- każdy wpisany znak jest od razu nadawany (przy CW przez CAT w radiach Yaesu — każde słowo); kasowanie nie cofa już nadanego;
- **Enter** lub ponownie **Ctrl+K** / **Alt+K** zamyka okienko po ostatnim znaku w kolejce i wyłącza PTT;
- **Esc** natychmiast zatrzymuje nadawanie i zamyka okienko, także podczas czekania na ostatnie słowo;
- nadany tekst pojawia się na czerwono w Testo ricevuto, w miarę nadawania.

W RTTY **Ctrl+K** / **Alt+K** przenosi natomiast kursor do pola wolnego tekstu (patrz rozdział RTTY).

Potrzebny jest skonfigurowany kluczownik CW; w innej emisji program mówi «Tastiera CW: passa prima in CW» (Klawiatura CW: najpierw przejdź na CW).

### Odbiór: dekoder i wodospad

Przy włączonym **Decodificatore CW** (Dekoder CW; domyślnie włączony) w emisji CW panel **Testo ricevuto** (Tekst odebrany) pokazuje tekst zdekodowany z wejścia audio z radia, a nad nim **poziomy wodospad**. Dekoder pochodzi z CWKey autorstwa IZ0JNY.

- Dekoder chwyta sygnał w obrębie filtra CW odczytanego z radia (jeśli radio go nie podaje, liczy się szerokość wpisana w polu **Filtro CW della radio**, Filtr CW radia, domyślnie 500 Hz) wokół **Pitch CW** (Ton CW; domyślnie 600 Hz) i podąża za nim.
- **DeepCW** (sieć neuronowa autorstwa e04, przeniesiona przez IZ0JNY) znacznie lepiej odbiera sygnały słabe i z QSB, z około 2-sekundowym opóźnieniem tekstu; prędkość i chwytanie sygnału pozostają po stronie klasycznego dekodera. Nie ma go w pakiecie dla Windows 7.
- Wiersz stanu panelu pokazuje prędkość (z «~», dopóki sygnał nie jest złapany), dekodowaną częstotliwość, ton, SNR i czy DeepCW jest aktywny.

**Wodospad CW.** Czas płynie od lewej do prawej (teraźniejszość po prawej), częstotliwość jest w pionie. Pasmo dekodowanego sygnału jest wyróżnione, a pod nim pojawiają się zdekodowane litery, wyrównane do znaków.

| Mysz | Efekt |
|---|---|
| kliknięcie śladu | przy podłączonym radiu radio przestraja się na sygnał, który trafia na pitch (zero beat); bez radia dekoder przestraja się na tę częstotliwość |
| kliknięcie prawym przyciskiem śladu | split: częstotliwość nadawania idzie na kliknięty sygnał, odbiór zostaje tam, gdzie jest; prawy przycisk na linii pitch = split wyłączony |
| kółko | widoczne sekundy (od 3 do 20): mniej sekund = szybsze przewijanie i szersze znaki |
| Ctrl + kółko | intensywność |
| Shift + kółko | biel silnych sygnałów: przy 0 skala kończy się na zielonym |

Menu rozwijane w tytule panelu wybiera widoczne sekundy: 3, 5, 8, 10, 15, 20 s (domyślnie 10); wybór jest zapamiętywany.

Zdekodowany tekst nie pokazuje czasu; z czasem UTC trafia do pliku `log/decodifica_AAAAMMGG.txt`.

**Znaki z dekodera.** Program czyta zdekodowany tekst i wydobywa z niego znak nawet wtedy, gdy przychodzi «sklejony», jak to bywa przy prawdziwych sygnałach: w «CQCQW3RJ W3R J W3RJ» odcina przyklejone z przodu CQ, łączy rozbite kawałki («W3R J» → W3RJ) i zostawia formę powtarzaną najczęściej. Znak jest ważny, jeśli przyszedł dwa razy lub po CQ, TEST, DE albo QRZ; MASTER.SCP, call history i log go potwierdzają (znak nieznany bazom danych musi być i powtórzony, i po CQ). Gdy zostanie rozpoznany, znak staje się **zielony** w tekście odebranym (kliknięcie «CQCQW3RJ» wstawia W3RJ do pola), pod polem i na górze check partial pojawia się **«Dal decodificatore: W3RJ (CQ)»** (Z dekodera) (kliknięcie = do pola), a w band map powstaje spot **SKM** na jego częstotliwości. W **S&P**, jeśli pole znaku jest puste, znak trafia tam sam (pole **Nominativo dal decodificatore** (Znak z dekodera), domyślnie włączone; nigdy dla duplikatu); w **RUN** pole pozostaje nietknięte: wystarczy jedno kliknięcie. Po QSY o więcej niż 150 Hz wszystko zaczyna się od nowa.

**Skimmer audio (pasmo przepustowe odbiornika).** Przy włączonym polu (domyślnie) ten sam dźwięk z radia trafia także do skimmera, który dekoduje **naraz wszystkie sygnały CW w filtrze** (od 200 do 3200 Hz tonu, do 8 sygnałów, najsilniejsze najpierw, nawet oddalone tylko o 70 Hz), nie tylko ten na pitchu. Znaki wołające **CQ lub TEST** (np. «CQ IZ0JNY», «TEST IZ0JNY») albo powtarzające się trafiają do band map jako spoty **SKM** (jasnoniebieski romb, «SKM nn wpm»), na rzeczywistej częstotliwości: dial + (ton − pitch), odwrotnie w CW-R. Na KF stacja odpowiadająca innej tam nie trafia; zmienia się to w **Filtri › Skimmer: anche chi è in QSO** (Filtry › Skimmer: także stacje w trakcie QSO; rozdział 11). Aby widzieć ich więcej, warto użyć szerokiego filtra (2,4–3 kHz): domyślny osobny filtr dla CW ma 600 Hz, poszerza się go przez Ctrl+Shift+F lub w ustawieniach (rozdział 10); podczas nadawania skimmer nie słucha, a przy każdym QSY startuje od nowa. Wiersz stanu panelu pokazuje, ile kanałów jest otwartych i ile spotów podał. Dobrze radzi sobie z czystymi sygnałami od około 5 dB ponad szumem w 500 Hz (około 10 dB w jego kanale 31 Hz), nawet przy 38 WPM; przy QRM, silnym QSB lub nieregularnym kluczowaniu ręcznym może gubić lub mylić znaki, dlatego liczy się tylko to, co się powtarza lub następuje po CQ/TEST.

**Dekodowanie wspomagane przez MASTER.SCP i call history.** Przy włączonym polu (domyślnie; Impostazioni › Radio, keyer e audio (Ustawienia › Radio, kluczownik i audio), dotyczy CW i RTTY) znaki z dekodera i skimmerów są porównywane z tymi, które spodziewamy się usłyszeć: MASTER.SCP/Master.dta, call history, znaki już w logu i te w band map (dwie ostatnie grupy ważą więcej). Porównanie uwzględnia typowe błędy emisji: w CW zamienione, zgubione lub dodatkowe kropki i kreski (E↔T, S↔H, H↔5), fałszywe E lub T z przodu lub z tyłu, rozbity znak albo dwa zlane (W → AT), nierozpoznany znak «*»; w RTTY zgubione przełączenie liter/cyfr (DLQABC → DL1ABC) i błędne bity kodu; w obu słowa sklejone przez zgubioną spację («DL1ABCTEST»). Wiele kopii tego samego znaku z różnymi błędami sumuje się. Zasady: odczytany znak, który już jest na liście, **nie jest zmieniany**, chyba że są dużo mocniejsze dowody; znak o poprawnej formie, którego nie ma na żadnej liście (**nowa stacja**), zostaje bez zmian, z **«?»**, i jest poprawiany tylko wtedy, gdy kandydat jest już w logu lub w band map; tekst, który nie jest znakiem («TDL1ABC», «W*WP»), jest poprawiany tylko wtedy, gdy kandydat jest wyraźnie najbardziej prawdopodobny. **Odebrany tekst nigdy nie jest przepisywany**: w panelu zostaje zdekodowany; propozycja «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» (Z dekodera: DL1ABC (CQ · odczytano TDL1ABC)) pokazuje obok odczytany tekst; **niepewny** znak pojawia się z **«?»** i bledszy, a w S&P trafia sam do pola tylko wtedy, gdy przyszedł kilka razy taki sam bez poprawek (nowa stacja), nigdy, gdy jest niepewną poprawką; w band map niepewny spot SKM jest kursywą z «?» i «forse …» (może …, najbardziej prawdopodobna alternatywa), poprawiony spot podaje w komentarzu «letto …» (odczytano …). W RTTY znaki wołane po CQ/TEST/DE/QRZ lub powtarzane (także wewnątrz słów { } Repeat Match) są wyróżniane i proponowane jak w CW, ale pole nie wypełnia się samo. W zawodach zabraniających baz danych (np. WRTC) używa się tylko znaków z logu. Pomiary na stanowisku testowym (`YaBench calls`, syntetyczny dźwięk z prawdziwymi znakami z MASTER.SCP, co piąty usunięty z listy jako nowa stacja): poprawne znaki w CW z 52 do 55 % (58 % z band map), w RTTY z DeepRTTY z 66 do 68 % (73 % z band map; przy −12 dB z 24 do 34 %, 48 % z band map), żaden poprawny znak nie został zmieniony na błędny i żadna nowa stacja nie została zepsuta; szczegóły w tools/bench/README.md.

## 8. RTTY

### Nadawanie

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Ustawienia › Radio, kluczownik i audio › Nadawanie RTTY):

| Wybór | Jak nadaje |
|---|---|
| afsk | tony audio (mark i space) do radia, z karty dźwiękowej, przez audio LAN lub przez TCI |
| fsk-dtr | FSK na linii DTR portu szeregowego |
| fsk-rts | FSK na linii RTS |
| fsk-uart | FSK z portu szeregowego z prędkością 45,45 bodu |

**Tono mark** (Ton mark; domyślnie 2125 Hz; dla starszych radiostacji można użyć 1275) i **Shift** (domyślnie 170 Hz) dotyczą nadawania AFSK i odbioru. Zmienia się je także w kolumnie RTTY (niżej, «Odbiór»). Hamlib nie podaje tonu mark radia: przy FSK wpisz tu tę samą wartość, co w menu radia.

**FSK na DTR/RTS i wspólny port.** Port FSK to ten wybrany w **Porta FSK** (Port FSK); jeśli jest pusty — port PTT na linii, w przeciwnym razie port CW na DTR/RTS (np. interfejs na COM2), a w przeciwnym razie port CAT. Dzięki temu FSK, CW i PTT mogą być na tym samym porcie. Jeśli wybrano FSK, ale linia lub port są niedostępne, program **nie nadaje** i informuje o tym: przy radiu w RTTY audio AFSK dałoby tylko mark.

**Ritardo PTT → RTTY** (Opóźnienie PTT → RTTY; domyślnie 150 ms): przed pierwszym znakiem. W AFSK nadawany jest ton mark, w FSK PTT pozostaje włączone na mark; odbierający łapie sygnał i nie traci pierwszych liter. Na paśmie z przedwzmacniaczem na maszcie opóźnienie nie schodzi poniżej wybranego minimum (rozdział 10). W FSK radio emituje sygnał zaraz po załączeniu PTT: tam potrzebny jest sekwencer.

Nadany tekst pojawia się na czerwono w panelu **Testo ricevuto** (Tekst odebrany), w nowym wierszu, **w miarę nadawania**: w FSK znak po znaku, tak jak wysyła je kluczownik, w AFSK zgodnie z czasem nadawania (opóźnienia PTT, ton mark, około 165 ms na znak przy 45,45 bodu). Komunikat AFSK wywołany, gdy inny jest w eterze, czeka na swoją kolej. Po **Esc** zatrzymuje się wszystko, razem z czekającymi komunikatami, a echo zatrzymuje się tam, gdzie zatrzymało się nadawanie. W pliku `decodifica_AAAAMMGG.txt` jest oznaczone `[TX]`.

### Wolny tekst RTTY

Pod tekstem odebranym, tylko w RTTY, jest pole na 2–3 wiersze do wpisywania wolnego tekstu, jak okno nadawania w MMTTY (na małych ekranach tylko jeden):

| Klawisz | Działanie |
|---|---|
| Enter lub czerwony przycisk **TX** w polu | nadaje wpisany tekst (z nowym wierszem przed i po, jeśli odpowiednie pole wyboru makr RTTY jest włączone) i czyści pole |
| Shift+Enter | nowy wiersz wewnątrz pola, bez nadawania |
| Esc | czyści pole |
| Ctrl+K, Alt+K | w RTTY przenoszą kursor do pola |

**Nadawaj podczas pisania** (opcjonalne, okno makr, sekcja RTTY): PTT włącza się przy pierwszym znaku, a litery wychodzą od razu, bez czekania na Enter. **Enter** (lub **TX**) kończy po ostatniej, **Esc** zatrzymuje wszystko; po 20 sekundach bez pisania nadawanie kończy się samo. Kasowanie nie cofa już nadanego. W FSK, gdy nie piszesz, wychodzą znaki spoczynkowe, które utrzymują synchronizację u odbierającego; w AFSK tekst wychodzi grupami, a w przerwach nie ma tonu.

### Odbiór

W RTTY panel **Testo ricevuto** (Tekst odebrany) pokazuje po lewej tekst silnika IonoTTY autorstwa OK2ZAW, a po prawej **kolumnę** z widmem i **pionowym wodospadem**, **krzyżem strojenia**, ustawieniami RTTY i elementami **strojenia radia** (pod krzyżem albo obok niego, gdy panel jest niski). Wiersz stanu znajduje się w tytule.

| Element | Działanie |
|---|---|
| wiersz stanu | shift, środek pary (z odchyleniem AFC), SNR, złapany / szukanie, odwrócony, wyciszony ton |
| decoder: C (DeepRTTY) / A / B | który dekoder jest pokazywany; wybór jest zachowywany między uruchomieniami (domyślnie C) |
| AFC | dekoder podąża za środkiem pary w zakresie ±60 Hz (wyłączone: ±20 Hz). Domyślnie włączone |
| ATC | wyrównuje oba tony: selektywny zanik (znikający jeden ton) nie powoduje utraty znaków. Domyślnie włączone |
| { } | Repeat Match włączony lub wyłączony. Domyślnie włączony |
| mark / shift | tony w Hz: wpisuje się je i zatwierdza klawiszem Enter albo zmienia strzałkami góra/dół i kółkiem myszy (±5 Hz). Dekoder, wodospad, krzyż i filtr radia dostosowują się do nich |
| filtr (np. 250 Hz) | szerokość odczytana z radia; kliknięcie = wąski / szeroki |
| Altre… (Inne…) | otwiera Impostazioni › Radio, keyer e audio (Ustawienia › Radio, kluczownik i audio) |

AFC, ATC, { }, mark i shift działają od razu i są zapamiętywane.

**Krzyż strojenia.** Jak XY scope w MMTTY: mark rysuje elipsę poziomą (M), a space pionową (S). Przy prawidłowym dostrojeniu obie elipsy są proste i tworzą krzyż; jeśli się pochylają i skracają, sygnał jest odstrojony; jeśli jedna znika, shift jest inny albo brakuje tego tonu. Krzyż używa tonów ustawionych, a nie tych śledzonych przez AFC, dzięki czemu widać, ile jeszcze brakuje do dostrojenia.

**Strojenie radia.** Dla tych, którzy używają radia zdalnie i nie mają pod ręką gałki strojenia: **−** i **+** przestrajają radio o 1 kHz, 100 Hz lub 10 Hz (przytrzymane stroją dalej), kółko myszy nad panelem o 10 Hz (z Shiftem o 100 Hz); wiersz RIT przesuwa tylko odbiór co 10 Hz, a kliknięcie «RIT» go zeruje. **Centra** (wyśrodkuj) przestraja radio, aż uchwycony sygnał RTTY trafi na ustawione tony. We wszystkich emisjach kółko działa także na częstotliwości u góry: zmienia się cyfra pod kursorem myszy. Podczas nadawania radio się nie przestraja. Jeśli panel jest zbyt mały, przyciski się nie pojawiają i pozostaje kółko na częstotliwości.

### Trzy dekodery

| Dekoder | Co to jest |
|---|---|
| A | dekoder IonoTTY z filtrem tonów **raised cosine** (−6 dB = szybkość w bodach), jak w 2Tone |
| B | dekoder IonoTTY z sumą ruchomą, ATC i bayesowską synchronizacją; lepiej znosi flutter i zaniki |
| C | **DeepRTTY**, sieć neuronowa autorstwa e04: zdecydowanie najlepszy przy 45,45 Bd i 170 Hz |

Dekoder C działa tylko przy 45,45 Bd z shiftem 170 Hz. Jeśli nie działa (inny shift) lub jeden ton jest wyciszony, przy wybranym C pokazywany jest A. Jeśli jest MASTER.SCP, dekoder C używa go do poprawiania znaków. Na komputerach bez AVX2 i z 1–2 procesorami dekoder C pracuje w trybie lekkim (tekst opóźniony o około 4 s).

Pomiary na stanowisku testowym (grudzień 2026, błędy znaków): przy białym szumie C nie myli się do −6 dB i myli się w 2 % przy −9 dB, podczas gdy A i B tracą 4–14 % nawet przy silnym sygnale. Jedyny przypadek, w którym A wygrywa z C, to CW w odległości 60 Hz obok sygnału. Raised cosine obniża średni błąd A z 16,1 do 15,4 %; w B go pogarsza, dlatego jest tylko w A.

### Wodospad RTTY

Częstotliwość w poziomie. U góry widmo (10 dB na działkę), pod nim wodospad z najnowszym wierszem u góry. Pomarańczowe linie to mark (ciągła) i space (przerywana), z pasem ±0,8 bodu; zielone trójkąty pokazują, gdzie AFC rzeczywiście śledzi sygnał (gdy jest złapany, a SNR wynosi co najmniej 6 dB). Pod kursorem myszy dwie przerywane linie pokazują, gdzie po kliknięciu znajdą się mark i space, oraz częstotliwość w Hz. Na dole po prawej: AFC, SNR, REV, gdy sygnał jest odwrócony, szerokość.

**Szerokość.** Z kartą dźwiękową lub audio LAN okno ma **600 Hz wokół pary** (kółko: 600, 500, 350 Hz): radio już przefiltrowało sygnał, filtry RTTY są wąskie. SDR służy dziś w RTTY tylko skimmerowi (rozdział 10), nie temu wodospadowi.

| Mysz | Efekt |
|---|---|
| kliknięcie w połowie między dwoma śladami | strojenie: mark i space przesuwają się wokół klikniętego punktu |
| kliknięcie tonu (mark lub space) | **wycisza** go (mute w stylu 2Tone), przydatne przy QRM na jednym tonie: dekodowanie odbywa się na drugim |
| ponowne kliknięcie wyciszonego tonu lub środka pary | ton wraca: znów na obu |
| kliknięcie prawym przyciskiem | tony HAM: powrót do mark i shiftu z ustawień |
| kółko | szerokość (w górę = węziej) |
| Ctrl + kółko | jasność |
| Shift + kółko | kontrast |

Szerokość, jasność i kontrast są zapamiętywane. Wyciszony ton jest przyszarzony z «✕» na etykiecie; wyciszenie dotyczy dekoderów A i B.

### Repeat Match

Pomysł z 2Tone (G3YYD). W zawodach znaki i wymiany się powtarzają («IC8TEM IC8TEM», «599 123 123»). Gdy słowo się powtarza, kopie są łączone: w A i B **bit po bicie** (LLR bitów), w C **znak po znaku** (pewność sieci). Połączone słowo pojawia się **w { }**, na błękitno, na końcu pokazanego słowa, jeśli różni się od tych odebranych tuż przedtem. Liczą się słowa co najmniej 3-znakowe, wyszukiwane wśród ostatnich 12.

### Klikalny tekst, cyfry i litery

| Mysz na tekście | Efekt |
|---|---|
| kliknięcie słowa | do pola znaku |
| Ctrl + klik na znaku | w kolejce: po bieżącym QSO (patrz niżej) |
| Shift + kliknięcie | cała wymiana z wiersza (patrz niżej); jeśli w wierszu nie ma wymiany, słowo do pola wymiany |
| kliknięcie liczby, 6-znakowego lokatora lub słowa złożonego tylko z liter Q…P; przy wpisanym już znaku także skrótu bez cyfr (KR, MA) | cała wymiana z wiersza, jak Shift + kliknięcie |
| przeciąganie | zaznacza; kliknięcie używa zaznaczenia |
| prawy przycisk na słowie | litery ↔ cyfry (np. «TOO» → «599», «QPQ» → «101»); ponownie — powrót do postaci odebranej |

Słowa przekształcone prawym przyciskiem pojawiają się na pomarańczowo.

**Czyszczenie tekstu.** W CW **prawy przycisk** na Tekście odebranym, a w RTTY prawy przycisk z dala od słów, otwiera menu **Wyczyść tekst**.

**Znaki w kolejce.** Gdy pracujesz z jedną stacją, **Ctrl + klik** na innym znaku ustawia go w kolejce; w RTTY wiersz jest nad tekstem dowolnym. Jak to działa, opisano w rozdziale 5, «Znaki w kolejce (Alt+A)».

**Wymiana z całego wiersza.** Kliknięcie wymiany wypełnia wszystkie pola naraz, biorąc powtórzone wartości tylko raz: «599 123 123» → 599 i 123; «599 KR KR» → 599 i KR; «599 05 MA 05 MA» → 599, 05 i MA. Znaki, TU, DE, BK i inne słowa służbowe są pomijane. Jeśli powtórzenia się nie zgadzają («599 123 128»), do pola trafia wartość najbardziej prawdopodobna (ta z listy, potem najczęściej powtarzana, potem najbliższa numerowi kolejnemu już odebranemu od tej samej stacji), a pod polami pojawia się **«scambio incerto: Nr 123/128 — controlla»** (niepewna wymiana: Nr 123/128 — sprawdź), dopóki nie zmienisz pól. Działa we wszystkich zawodach RTTY i w innych emisjach cyfrowych.

**Zgubione cyfry (zgubiony FIGS).** W RTTY liczba może dotrzeć jako litery: dziesięć liter górnego rzędu (Q W E R T Y U I O P) to cyfry 1…0. Wartość wysłana do pola liczbowego (RST, numer kolejny, strefa…) jest konwertowana automatycznie, ale tylko jeśli wynik jest wiarygodny dla tego pola (RST 5x9, strefa CQ 1–40…). W polach literowych i w znaku nic się nie zmienia. Wartość trafia do pierwszego pustego pola wymiany (lub z 599/59), z pominięciem RST.

### QTC w WAE w RTTY

Przy otwartej sesji QTC (Ctrl+Z) w odbiorze wiersze odebranego tekstu same wypełniają tabelę, zarówno ze spacjami (`0000 IC8TEM 999`), jak i z myślnikami (`0000-IC8TEM-999`) lub ukośnikami; nagłówek `QTC 43/8` wypełnia serię.

Wierszy szuka mała **sieć neuronowa**, która działa na komputerze, bez Internetu: rozpoznaje godzinę, znak i numer także wtedy, gdy któryś ze znaków jest zniekształcony albo wokół jest inny tekst. Wiersze, których jest pewna, stają się zielone, pozostałe **żółte**: spójrz na tekst, a potem potwierdź przyciskiem **OK** lub poproś o **AGN**. Jeśli ten sam wiersz przyjdzie dwa razy w różnej postaci, zostaje żółty, dopóki dwie kopie się nie zgodzą.

> ⚠ Ostrzeżenie: Przy wielu błędach odbioru nawet zielony wiersz może być błędny: znaku zamienionego na inny możliwy (DL5JS → DL6JS) nie widać w tekście. W razie wątpliwości poproś o AGN. Sieć jest wytrenowana na tekście RTTY wygenerowanym komputerowo, a nie na nagraniach z eteru.

## 9. SSB, komunikaty głosowe i QTC

### Komunikaty głosowe jak w WavPTT

W SSB, FM i AM klawisze F1–F12 odtwarzają każdy swój plik WAV, przy włączonym PTT. Klawisz naciśnięty podczas nadawania trafia **do kolejki**: 50 ms przerwy, a PTT pozostaje włączone. **Esc** przerywa i czyści kolejkę.

W **Impostazioni › Macro e messaggi vocali…** (Ustawienia › Makra i komunikaty głosowe…), sekcja Fonia (Fonia):

| Pole | Działanie |
|---|---|
| Volume (głośność) | logarytmiczna: 0 = cisza, 1 ≈ plik bez zmian (domyślnie), 50 ≈ ×32, 100 = ×1000; szczyty powyżej maksimum są ograniczane |
| Filtro (filtr) | brak, 300–2700 Hz (domyślnie), 500–2400 Hz, 500–2100 Hz: pasmowy filtr Butterwortha 4. rzędu, za kompresorem |
| Compressore (kompresor) | Spento (wył.), 3 (domyślnie) … 13 dB: 2:1, najsilniejsze szczyty spadają o tyle dB, potem tyle samo dB wzmocnienia wyrównującego |
| Ritardo PTT → voce (ms) (opóźnienie PTT → głos, ms) | czas między włączeniem PTT a początkiem komunikatu, 0–300 (domyślnie 100) |

Dla każdego klawisza wiersz **SSB F1…F12**:

| Element | Działanie |
|---|---|
| Etichetta (etykieta) | tekst na przycisku |
| Testo (tekst) | przypomnienie, co mówi komunikat |
| File WAV (plik WAV) | plik; przyciskiem **…** go wybierasz, a on zostaje skopiowany do folderu `WAV` profilu |
| ▶ | odsłuch próbny na domyślnej karcie dźwiękowej, bez PTT, z wybraną głośnością, filtrem i kompresorem |
| ■ | zatrzymuje odsłuch |
| composta (składany) | po pliku — znak wymawiany litera po literze |
| loguje | przycisk także loguje QSO, jak `{LOG}`; działa też bez pliku WAV, jeśli pozdrowienie mówisz głosem |

**Głos składany.** W folderze `voce` profilu (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**, Ustawienia › Makra i komunikaty głosowe… › Głos składany › Otwórz folder) umieść po jednym nagraniu na literę i cyfrę: `a.wav` … `z.wav`, `0.wav` … `9.wav` oraz `stroke.wav` dla ukośnika «/». Komunikat oznaczony «composta» wypowiada znak z pola za pomocą tych nagrań.

> ℹ Uwaga: W systemach Linux i macOS nazwy plików rozróżniają wielkie i małe litery: używaj małych (`a.wav`).

**TCI.** Z **Audio e PTT via TCI** (Audio i PTT przez TCI, rozdział 10) komunikaty trafiają do radia SunSDR/ExpertSDR przez TCI, łącznie z PTT, zamiast z karty dźwiękowej.

Przycisk F pokazuje podczas nadawania na dole po prawej `▶ Fn etichetta`. Jeśli brakuje pliku, program o tym informuje.

### Rejestrator QSO

W **Ustawienia › Radio, kluczownik i audio… › Audio** **Rejestrator QSO** zapisuje fragment dźwięku dla każdego QSO: domyślnie od 10 sekund przed do 15 sekund po zapisaniu w logu. Jest wyłączony, dopóki go nie włączysz. Bierze dźwięk z wejścia wybranego w tej samej sekcji lub z sieci w przypadku radiostacji sieciowych.

Pliki WAV są w folderze obok logu, ok. 0,4 MB na QSO. Po przekroczeniu maksymalnego miejsca (domyślnie 2 GB na log) usuwane są najstarsze. Aby odsłuchać: Ctrl+prawy przycisk na QSO w logu, **▶ Odsłuchaj to QSO**. Odsłuch idzie na słuchawki komputera, nigdy do radia, i zatrzymuje się, gdy nadajesz; jeśli nie startuje, wybierz **Uscita per l'ascolto** (Wyjście do odsłuchu; niżej).

### Odsłuch ostatnich 30 sekund

Nie zrozumiałeś znaku albo numeru? Przy włączonym **Riascolto degli ultimi 30 secondi** (Odsłuch ostatnich 30 sekund) w **Impostazioni › Radio, keyer e audio… › Audio** (Ustawienia › Radio, kluczownik i audio… › Audio; domyślnie wyłączone) **Alt+Y** odtwarza to, co właśnie odebrałeś; naciśnięte ponownie, zatrzymuje. **Alt+Shift+Y** zapisuje to do pliku. To samo robi znacznik **↺ 30 s** na dolnym pasku: kliknięcie odtwarza, prawy przycisk zapisuje.

- Dźwięk zostaje tylko w pamięci, dopóki go nie zapiszesz. Pliki, `ascolto_…wav` z datą, godziną, znakiem, pasmem i emisją, trafiają do folderu audio obok logu i nie są same usuwane.
- Twoich transmisji tam nie ma. Gdy nadajesz, odsłuch się zatrzymuje.
- Słychać go z **Uscita per l'ascolto** (Wyjście do odsłuchu), czyli w słuchawkach komputera: wybierz je w tej samej sekcji **Audio**. Odsłuch nie startuje, jeśli to wyjście i **Uscita (verso la radio)** (Wyjście, do radia) są oba ustawione na «predefinito» (domyślne), jeśli to ta sama karta lub mają tę samą nazwę, albo jeśli wybranej karty już nie ma. Komunikat «Riascolto fermo: …» (Odsłuch zatrzymany: …) podaje przyczynę. Dotyczy to także nagranych QSO.
- Przy IF 12 kHz z karty dźwiękowej nie ma dźwięku do odsłuchania.

### Redukcja szumów w odbiorze (RNNoise)

> **WAŻNE — słuchasz z komputera, nie z radia.** Oczyszczony dźwięk wychodzi **tylko ze słuchawek lub głośników podłączonych do komputera** (wyjście wybrane w **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Ustawienia › Radio, kluczownik i audio › Audio › Wyjście do odsłuchu)). Głośnik i gniazdo słuchawkowe **radia** nadal dają oryginalny dźwięk, z całym szumem: program nie może tego zmienić. Ścisz radio (albo przełóż słuchawki do komputera), inaczej usłyszysz oba dźwięki naraz, przesunięte o kilkadziesiąt milisekund. Przy pierwszym włączeniu program przypomina o tym komunikatem.

W SSB, AM i FM program może oczyścić dźwięk odbiorczy za pomocą **RNNoise**, małej sieci neuronowej usuwającej szum z mowy (Xiph.Org, licencja BSD). To funkcja testowa, **domyślnie wyłączona**.

Droga sygnału: dźwięk z radia (to samo **Ingresso (dalla radio)** (Wejście, z radia) co dla dekoderów albo dźwięk sieciowy radia przez **Audio dalla rete** (Audio z sieci)) → 48 kHz → RNNoise w kawałkach po 10 ms → miksowanie z oryginałem → **Uscita per l'ascolto** (Wyjście do odsłuchu) komputera.

| Pole (Impostazioni › Radio, keyer e audio › Audio) | Domyślnie | Co robi |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Redukcja szumów w SSB (sieć neuronowa RNNoise)) | wyłączone | włącza oczyszczony odsłuch w słuchawkach komputera |
| Uscita per l'ascolto (cuffie del PC) (Wyjście do odsłuchu (słuchawki komputera)) | domyślne | karta dźwiękowa lub słuchawki komputera; **nie** karta dźwiękowa podłączona do radia (ta służy do nadawania). Do odsłuchu nagrań trzeba je wybrać, a nie zostawiać domyślnego |
| Miscela (% di audio ripulito) (Miks (% oczyszczonego dźwięku)) | 70 | 100 = tylko oczyszczony dźwięk; 70 = 70 % oczyszczonego i 30 % oryginału; 0 = tylko oryginał |
| Riserva audio (ms) (Bufor audio (ms)) | 30 | zapas między wejściem a wyjściem: więcej = mniej przerw, ale większe opóźnienie (z dźwiękiem sieciowym radia co najmniej 60) |

**Ctrl+Shift+N** (albo kliknięcie `NR` na dolnym pasku, albo **Visualizza › Riduzione del rumore in SSB** (Widok › Redukcja szumów w SSB)) włącza ją i wyłącza.

**Tylko w fonii.** W CW, RTTY i emisjach cyfrowych dźwięk przechodzi **bez zmian**: sieć bierze stałe tony za szum i je usuwa (w próbach od 0 do −50 dB zależnie od poziomu, czyli nieprzewidywalnie). Słuchawki komputera i tak grają dalej.

> ℹ Uwaga: Karta wejściowa pozostaje otwarta także dla dekoderów CW i RTTY: Windows i macOS zawsze na to pozwalają; w Linuksie potrzebny jest PulseAudio lub PipeWire (albo urządzenie ALSA «default» z dsnoop), inaczej jeden z nich nie zdoła jej otworzyć i program to zgłosi.

**Czego się spodziewać** (pomiary z syntetyczną mową filtrowaną 300–2700 Hz i szumem w tym samym paśmie):

| Sygnał/szum | Miks 70 % | Miks 100 % |
|---|---|---|
| 20 dB | szum między słowami −9 dB, mowa bez zmian | szum −16 dB, mowa bez zmian, trochę artefaktów |
| 10 dB | szum −10 dB, mowa −2 dB, zrozumiałość bez zmian | szum −26 dB, mowa −2 dB, zrozumiałość nieco niższa |
| 5 dB | szum −10 dB, mowa −4 dB | mowa −6 dB: giną fragmenty słów |
| 0 dB | brak korzyści | usuwa też mowę (−14 dB) |

W praktyce: przy sygnałach **silnych i średnich** słuchanie jest dużo mniej męczące (szum między słowami znika); przy sygnałach **na granicy** zmniejsz miks albo wyłącz, bo sieć może usunąć też słabą mowę. Dlatego domyślny miks to 70 %.

**Opóźnienie i CPU.** Około 60–70 ms od wejścia do słuchawek (10 ms karta, 20 ms sieć, bufor, 10 ms wyjście). RNNoise używa około 1–2 % jednego rdzenia (0,12 ms na 10 ms dźwięku na Xeonie 2,3 GHz) i mniej niż 1 MB pamięci. Na dolnym pasku `NR 1,2 %` pokazuje użycie CPU; po najechaniu myszą widać opóźnienie, szczyt, prawdopodobieństwo mowy i przerwy w dźwięku (także w pliku diagnostycznym w razie błędu).

**Dlaczego model z 2018 roku.** Najnowszy model RNNoise (2025) usuwa mowę SSB, gdy basy poniżej 250–300 Hz są obcięte, jak robi każdy filtr SSB (−20 dB nawet przy czystej mowie); model z 2018 (RNNoise 0.1.1) zostawia ją nietkniętą. Szczegóły w `native/rnnoise/README.md`.

### QTC (WAE)

W zawodach WAE **sesję QTC** otwiera się klawiszami **Ctrl+Z**; dopóki jest zamknięta, jej panelu nie widać. Każde Ctrl+Z przechodzi do następnego stanu: **odbiór**, **nadawanie**, zamknięta. Kierunki, na które regulamin nie pozwala, są pomijane: w CW i SSB Europejczyk ma tylko odbiór, a stacja spoza Europy tylko nadawanie. Dla myszy są dwa przyciski **Ricevi QTC** (Odbieraj QTC) i **Trasmetti QTC** (Nadawaj QTC) obok pól, tylko w zawodach WAE; włączony jest zielony, kolejne kliknięcie zamyka sesję.

Stacja, od której odbierasz lub do której nadajesz, to ta w polu **Nominativo** (Znak) w lewym dolnym rogu.

**Seria.** `QTC 43/8` oznacza: seria numer 43, zawierająca 8 QTC. Pierwsza liczba numeruje serie od 1 w górę i nadaje ją stacja nadająca; nie ma nic wspólnego z numerami kolejnymi QSO. Przy nadawaniu wstawia ją program, przy odbiorze wpisujesz ją ty (albo jest odczytywana z tekstu RTTY).

**Kolory.** Każde pole jest czerwone, gdy brakuje danych, żółte, gdy coś się nie zgadza lub wymaga sprawdzenia, a **zielone, gdy dane są wiarygodne**: godzina od 0000 do 2359, prawdopodobny znak, numer od 1 do 4 cyfr. Zielony oznacza «zapisane w możliwy sposób», a nie «odebrane poprawnie»: 5 wzięte za 6 pozostaje zielone. Przy odbiorze znak, którego nie ma ani w MASTER.SCP, ani w logu, zostaje żółty; jeśli jest poprawny, wiersz i tak zostanie zapisany.

**Odbiór**

| Przycisk | Działanie |
|---|---|
| Pronto (Gotowy) | informuje, że możesz odbierać (`QRV`) |
| Intest. AGN (Nagłówek AGN) | prosi ponownie o nagłówek, czyli serię i liczbę QTC |
| AGN 1 … AGN 10 | prosi ponownie o ten wiersz; gdy przyjdzie, zastępuje poprzedni |
| AGN mancanti (AGN brakujących) | prosi naraz o wszystkie brakujące lub żółte wiersze; numerami po lewej wybierasz które |
| Tutto AGN (Wszystko AGN) | prosi ponownie o całą serię |
| Roger | potwierdza wiersz; w CW i SSB wysyła się samo po naciśnięciu Enter na numerze |
| OK | w RTTY: żółty wiersz jest w porządku |
| Salva (Zapisz) | wpisuje QTC do logu i zamyka |

W **CW** i **SSB** wpisz podyktowany wiersz i naciśnij **Enter** na numerze: wychodzi roger (w CW samo `R`), a kursor przechodzi do następnego wiersza. W SSB roger mówi się głosem albo odtwarza go plik WAV wybrany prawym przyciskiem myszy na przycisku. W **RTTY** wiersze wypełniają się same z odebranego tekstu (zob. rozdział o RTTY).

**Nadawanie.** Po otwarciu wiersze są już gotowe, z najstarszymi QSO jeszcze nieprzekazanymi: najwyżej 10 na stację, nigdy QSO z samą tą stacją. QSO nadanego już jako QTC nie nadaje się ponownie, nawet jeśli później poprawisz w nim znak, godzinę lub numer; w logach ze starszych wersji i w zaimportowanych poprawka może sprawić, że wróci do tych do nadania: tam sprawdź sam.

| Przycisk | Działanie |
|---|---|
| Pronto? (Gotowy?) | pyta, czy korespondent jest gotowy (`QRV QTC?`, w RTTY `R U QRV BK`) |
| Manda intest. (Nadaj nagłówek) | nadaje lub powtarza nagłówek |
| Manda 1 … Manda 10 (Nadaj 1 … 10) | nadaje lub powtarza ten wiersz; ✓ = już nadany |
| Manda tutto (Nadaj wszystko) | tylko RTTY: nagłówek, wszystkie wiersze i prośba o potwierdzenie |
| Manda scelte (Nadaj wybrane) | powtarza wiersze wybrane numerami po lewej |
| Prepara dal log (Przygotuj z logu) | układa serię od nowa |
| Salva (Zapisz) | wpisuje QTC do logu |

W CW i SSB pracuje się wiersz po wierszu: Enter nadaje wiersz i przechodzi do następnego, a ty czekasz na roger. W SSB czytasz głosem; jeśli masz pliki WAV liter i cyfr, robi to program.

W RTTY każde QTC jest nadawane **w osobnym wierszu**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Zapisywanie odebranych QTC.** Gdy naciskasz «Salva» (Zapisz), zamykasz panel lub przechodzisz do innej stacji, program sprawdza serię:

- jeśli jest **pełna i czytelna** (tyle wierszy, ile podaje nagłówek, nic na żółto), zapisuje się sama;
- jeśli **czegoś brakuje**, pyta, na przykład «Ricevute 5 righe su 10 da W1AW: salvarle o cancellarle?» (Odebrane wiersze: 5 z 10 od W1AW. Zapisać je czy usunąć?), podając przyczyny: **Salva** (Zapisz) zachowuje pełne wiersze, **Cancella** (Usuń) je wyrzuca, **Continua a copiare** (Odbieraj dalej; także Enter i Esc) wraca do serii.

Wiersze zawsze należą do stacji, która je nadaje: jeśli poprawisz jej znak, idą za nim, jeśli wpiszesz inną stację, najpierw trzeba się zająć nimi. Jeśli program zamknie się przy otwartej serii, wiersze nie giną: po ponownym otwarciu widać «… righe QTC di … non ancora salvate: Ctrl+Z per riprenderle» (Niezapisane jeszcze wiersze QTC (…) od …: Ctrl+Z, aby do nich wrócić).

QTC trafiają do logu, a wynik rośnie, dopiero gdy zostaną zapisane: 1 punkt za QTC, dla obu stacji. Przy nadawaniu «Salva» (Zapisz) sprawdza znak, serię, godziny, numery i limit 10 na stację. Kierunek, którego regulamin nie dopuszcza, jest sygnalizowany, ale nie zabroniony. W Cabrillo pojawiają się jako wiersze `QTC:`.

Teksty rogera, AGN, gotowości i zakończenia zmienia się prawym przyciskiem myszy na ich przycisku.

**QTC w logu.** Każde QTC ma w logu własny wiersz, w kolejności czasowej i w innym kolorze: w kolumnie Modo jest «RQTC» (odebrane) lub «SQTC» (nadane), jak w N1MM, w Nominativo stacja, z którą je wymieniono, w kolumnach wymiany seria, godzina, znak i numer, a na końcu «QTC ricevuto» (QTC odebrane) lub «QTC mandato» (QTC nadane). Dwukrotne kliknięcie lub prawy przycisk pozwala je poprawić, Del usuwa (pyta o potwierdzenie); Ctrl+Shift+Z cofa zmianę, a serię zapisaną razem usuwa za jednym razem.

**Okno QTC (Alt+Q).** Otwiera osobne okno dla znaku w polu albo, gdy pole jest puste, dla ostatniego QSO. Dla Europejczyka otwiera się w trybie **Ricezione** (Odbiór): seria ma już liczbę możliwych wierszy (np. «/10» albo «/3», jeśli odebrałeś już 7), a kursor stoi na numerze serii, który podaje nadawca; wiersze ponad limit 10 QTC na stację są wyłączone. W CW i SSB wpisujesz dyktowane wiersze (Enter na numerze = następny wiersz); w RTTY klikasz wiersze odebranego tekstu albo wklejasz je w pole «Riga» (Wiersz). **Ctrl+Enter** zapisuje serię; przy zamykaniu okna obowiązują te same zasady co w panelu. Spoza Europy (albo gdy wybierzesz «Invio» (Nadawanie)) okno przygotowuje następną serię z **kolejki** QSO jeszcze nieprzekazanych: najwyżej 10, nigdy QSO samej stacji, w granicach QTC, które z nią zostały, z numerem serii następującym po ostatnio nadanym; **Trasmetti serie** (Nadaj serię) ją nadaje (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Oznacz jako przekazane) ją zapisuje i przygotowuje następną.

**Przypomnienie.** Po QSO ze stacją, która może ci jeszcze dać QTC, pojawia się «QTC? 3 ancora possibili con W1AW» (QTC? jeszcze 3 możliwe z W1AW); **Shift+Alt+Q** nadaje «QTC?» w CW lub RTTY (w fonii pyta się głosem). Przy wpisywaniu znaku wiersz pod polami pokazuje «QTC: 7 ricevuti, 3 ancora possibili» (QTC: 7 odebranych, jeszcze 3 możliwe).

**Kierunek QTC.** CW i SSB: tylko od stacji spoza Europy do europejskich. RTTY: regulamin DARC (§12) mówi «Only QTC traffic must be performed between different continents», czyli między stacjami z różnych kontynentów; dla Europejczyka to to samo co «tylko z resztą świata». Europejczyk może więc wymieniać je w RTTY z całym światem poza Europą, ale regulamin pozwala też na przykład na Japonia–Stany Zjednoczone: program trzyma się regulaminu.

**Waga mnożników.** W WAE nowy kraj jest wart ×4 na 80 m, ×3 na 40 m i ×2 na 20, 15 i 10 m: wiersz pod polami i band map to pokazują («+4 molt.»). Dla Europejczyków W, VE, VK, ZL, ZS, JA, BY, PY i azjatycka Rosja liczą się według okręgów wywoławczych: przenośny K1ABC/6 liczy się dla okręgu po ukośniku (W6).

## 10. Radio, PTT, TUNE, radia sieciowe, wzmacniacze, rotory

Wszystko ustawia się w **Impostazioni › Radio, keyer e audio…** (Ustawienia › Radio, kluczownik i audio…); po OK połączenie od razu startuje ponownie. Każde pole jest opisane w rozdziale 15.

### Połączenie z radiem

| Połączenie | Zastosowanie |
|---|---|
| nessuna radio (bez radia) | częstotliwość i emisję zmienia się ręcznie |
| porta COM / USB (Hamlib) | Hamlib wewnątrz YA-CONTEST. Z **Porta condivisa** (Wspólny port) YA-CONTEST otwiera port, a Hamlib działa przez wewnętrzny mostek: CAT, PTT, CW i FSK mogą być na tym samym porcie (np. IC-7300) |
| Icom in rete LAN (Icom w sieci LAN) | protokół RS-BA1, jak w wfview: YA-CONTEST loguje się przez UDP, a Hamlib rozmawia w CI-V przez lokalny mostek |
| Kenwood TS-890 / TS-990 in rete LAN (w sieci LAN) | KNS: YA-CONTEST się loguje, a Hamlib rozmawia w CAT przez lokalny mostek |
| rigctld esterno (zewnętrzny rigctld) | demon Hamlib pod wpisanym adresem (domyślnie 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (zdalny serwer) | radio stacji przez serwer IP-TRX-CTRL obok radia: CAT, PTT, CW i audio szyfrowane w sieci (zob. «Stacja zdalna z IP-TRX-CTRL») |

Lista radiostacji pochodzi z załadowanej biblioteki Hamlib (w przeciwnym razie z `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache na początku, potem pozostałe marki. Wpisz pierwsze litery, aby wyszukać. Liczba w nawiasie to model Hamlib.

Jeśli radio nie odpowiada albo odłączy się kabel USB, program sam ponawia próby: gdy połączenie wróci, nie trzeba otwierać ustawień. Odczytana częstotliwość trafia na pasek radia; emisja radia zmienia emisję programu (w zawodach tylko FT8/FT4 lub przy aktywnym WSJT-X DATA/USB liczy się jako FT8/FT4). Program pamięta ostatnią częstotliwość na każdym paśmie i w każdej emisji. Jeśli radio odrzuci częstotliwość (pasmo, którego nie ma, przekroczony zakres), ekran i log wracają na rzeczywistą.

**DATA oznacza.** Wiele radiów używa trybu DATA (USB-D, LSB-D) zarówno do RTTY, jak i do komunikatów głosowych z komputera. W **Impostazioni › Radio, keyer e audio…** (Ustawienia › Radio, kluczownik i audio…) wybierasz, co oznacza on dla logu: **secondo il contest** (zależnie od zawodów; domyślnie), **RTTY** lub **SSB**. «Secondo il contest» oznacza SSB w zawodach z fonią i bez RTTY oraz emisji cyfrowych, a RTTY w pozostałych. Przy SSB radio zostaje w DATA.

**CAT zerwany.** Jeśli radio przestaje odpowiadać, częstotliwość robi się czerwona z napisem «CAT perso» (CAT zerwany), a log działa dalej z ostatnią odczytaną. Przy pierwszym QSO okno pyta «Su che banda era il QSO con …?» (Na jakim paśmie było QSO z …?): ← → zmienia pasmo, ↑ ↓ emisję, Enter potwierdza, Esc zostawia bez zmian; potem nie pyta już, dopóki CAT nie wróci. Tak zrobione QSO mają «⚠» w kolumnie Banda i trafiają do QSO do sprawdzenia (rozdział 5). Gdy CAT wraca, ekran znów zgadza się z radiem. Wyłącza się to przez **Se il CAT cade** (Gdy CAT się zerwie; rozdział 15).

**IC-9700: MAIN i SUB.** Program pracuje z MAIN, z którego się nadaje. Gdy zmieniasz pasmo z panelu radia oraz przy połączeniu, może pojawić się **ascolto 432,200 ?** (nasłuch 432,200 ?): nie wiadomo jeszcze, czy wybrałeś SUB, czy to MAIN zmienił pasmo.

- **Sprawdza to sam** przed nadawaniem, podaniem numeru lub zapisem: na chwilę przechodzi na MAIN i wraca na SUB.
- Jeśli MAIN jest na innym paśmie, komunikat nie wychodzi, a QSO nie jest zapisywane. Log, numer i rotor przechodzą na to pasmo: spójrz na numer i powtórz.
- Jeśli radio już nadaje albo nie odpowiada, nic nie jest nadawane ani zapisywane: puść PTT i powtórz.
- **Kliknięcie «ascolto»** (nasłuch) rozstrzyga to od razu: od tej chwili MAIN jest na częstotliwości, której słuchasz.

> ⚠ Ostrzeżenie: Przy ręcznym PTT program nie może sprawdzić tego wcześniej. Po zmianie pasma z panelu kliknij **ascolto** (nasłuch) i dopiero wtedy nadawaj: do tego momentu wzmacniacz i rotor zostają na poprzednim paśmie.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (do ±9900 Hz), pokazywane w stanie radia.

**Osobny filtr dla każdej emisji.** Gdy zmienia się emisja, z programu lub na radiu, YA-CONTEST wysyła do radia szerokość filtra dla tej emisji: domyślnie 600 Hz w CW, 250 Hz w RTTY, 2400 Hz w SSB. **Ctrl+Shift+F** (lub kliknięcie «Filtro … Hz» (Filtr … Hz) na dolnym pasku) przełącza między filtrem wąskim a szerokim; jeśli zmienisz filtr na radiu, twój wybór obowiązuje do zmiany emisji. Każde radio ma swoje szerokości: jeśli wybierze węższą od żądanej, program próbuje następnej. Podczas nadawania filtr nie jest ruszany; w AM i FM pozostaje filtr ustawiony w radiu. Działa z Hamlib (kabel i sieć), rigctld oraz IP-TRX-CTRL, jeśli radio na to pozwala.

**Filtr RTTY i tony.** W FSK (radio w trybie RTTY) filtr ustawia samo radio, centrując go na swoim tonie mark. W AFSK radio pracuje w trybie LSB z danymi, a jego filtr ma środek na 1500 Hz: przy mark 2125 filtr 250 Hz obciąłby tony, więc program żąda szerokości, która je obejmuje (1700 Hz). Aby naprawdę mieć 250 Hz w AFSK, użyj mark **1415** z shiftem 170: tony wypadają wtedy w środku filtra.

### Radia sieciowe z audio LAN

Dla sieciowych Icom i Kenwood wpisz adres IP, port (0 = standardowy: Icom 50001, Kenwood 60000), użytkownika i hasło radia. Z **Audio dalla rete** (Audio z sieci) odbiór (CW, RTTY, wodospad) oraz nadawanie AFSK, komunikatów głosowych i TUNE odbywają się przez LAN, bez karty dźwiękowej. Icom: strumień audio radia (port 50003). Kenwood: VoIP KNS (port UDP 60001; w menu radia źródło modulacji należy ustawić na LAN).

> ⚠ Ostrzeżenie: Audio sieciowe wymaga jeszcze testów: formaty zaczerpnięto z wfview i open890. W przypadku Kenwooda, jeśli z radiem połączony jest inny program (ARCP-890), radio odrzuca połączenie.

**Jak w IP-TRX-CTRL.** Bezpośrednie połączenie z radiami sieciowymi korzysta z kilku rozwiązań IP-TRX-CTRL (autorstwa IC8TEM):
- Icom: w żądaniu strumieni zawsze idzie pełny identyfikator radia (16 bajtów), jak w IP-TRX-CTRL i MSHV-IC8TEM: potrzebne dla IC-7300MK2;
- Icom: audio nigdy nie jest żądane z 24 kHz (radia przyjmują tę kombinację, ale potem nie wysyłają audio): używa się 16 lub 48 kHz;
- Icom: **skop radia** (polecenie CI-V 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) przychodzi strumieniem CI-V z sieci i staje się panadapterem: w **Impostazioni › Radio › Panadapter › Sorgente** (Ustawienia › Radio › Panadapter › Źródło) wybierz «Spettro della radio» (Widmo radia). Linie skopu nie trafiają do Hamlib. Jeśli radio przestanie je wysyłać (zmiany w ustawieniach skopu), program włącza je ponownie po 5 sekundach;
- Kenwood TS-890S: audio do radia startuje stłumione (0,09, pomiar open890rc przejęty przez IP-TRX-CTRL), bo radio osiąga pełną skalę dużo wcześniej niż pełny PCM. Za pierwszym razem sprawdź ALC.

### Stacja zdalna z IP-TRX-CTRL

Z **IP-TRX-CTRL** (program IC8TEM) komputer obok radia działa jako **serwer**: steruje radiem (Hamlib, Icom lub Kenwood w sieci, TCI) i wysyła jego audio. Przy połączeniu **IP-TRX-CTRL (server remoto)** (zdalny serwer) YA-CONTEST zastępuje graficznego klienta IP-TRX-CTRL: mówi bezpośrednio jego protokołem, więc **nie są potrzebne wirtualne porty szeregowe** ani programy pośredniczące. Logger jest na komputerze operatora, radio w domu lub w klubie.

**Co przechodzi.**
- **CAT**: częstotliwość, emisja, split (VFO B). Częstotliwość zdalnego radia jest zwykłą częstotliwością programu: band map, log, klaster i RadioInfo UDP do dekoderów pasma podążają za zdalnym radiem.
- **PTT**: z programu (makra, komunikaty głosowe, TUNE, ręczne PTT); YA-CONTEST odnawia je co 250 ms, a serwer sam je zwalnia po 1 sekundzie bez odnowienia (połączenie zerwane podczas nadawania). Metoda PTT komputera (DTR/RTS, VOX) tu się nie liczy: PTT zawsze idzie przez serwer.
- **CW**: makra i wpisany tekst wychodzą jako tekst, z prędkością YA-CONTEST. Serwer nadaje go metodą wybraną u siebie (keyer radia przez CAT albo kluczowanie na DTR/RTS): YA-CONTEST nie musi tego wiedzieć. Na dolnym pasku (podpowiedź «Remoto…») i w ustawieniach widać, jak pracuje serwer, na przykład «PTT CAT · CW via CAT».
- **Audio w słuchawkach**: odbiór przychodzi skompresowany (Opus, 16 kbit/s, 8 kHz) i trafia do dekoderów CW i RTTY, na wodospad i do **słuchawek podłączonych do komputera** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC (Ustawienia › Radio › IP-TRX-CTRL › Słuchawki komputera)). Przy włączonej redukcji szumów (Ctrl+Shift+N) przechodzi przez RNNoise w SSB, AM i FM.
- **Mikrofon i komunikaty**: w SSB, AM i FM podczas PTT mikrofon komputera idzie do radia; komunikaty głosowe (WAV), AFSK i TUNE idą audio sieciowym i mają pierwszeństwo przed mikrofonem.
- **Panadapter** (strumień szerokopasmowy, opcjonalny): widmo radia, jeśli serwer je udostępnia (na serwerze: Ustawienia › Panadapter). Źródło panadaptera: «Spettro della radio» (Widmo radia).

> ℹ Ważne: Audio zdalnego radia słychać tylko w słuchawkach lub głośnikach **podłączonych do komputera**. Radio jest daleko: jego gniazdo słuchawkowe i głośnik są na stacji.

**Sterowanie zdalnym radiem.** W panelu pod paskiem radia, dopóki serwer jest połączony, są:
- **ATU**: skrzynka antenowa radia, włączona lub wyłączona (serwer 0.6.3 lub nowszy; nieaktywne, jeśli radio jej nie zgłasza);
- **FIL**: szerokość filtra, którą radio naprawdę ma; kliknij, aby ją zmienić;
- **Odblokuj SWR**: pojawia się, gdy serwer zatrzymał nadawanie z powodu wysokiego SWR. Sprawdź antenę, potem odblokuj.

Jeśli skrzynka antenowa jest dostępna, przycisk **TUNE** uruchamia strojenie zdalnego radia. Z serwerem **0.6.3** strojenie może zablokować nadawanie na kilka minut: zaktualizuj serwer do 0.6.4. Rotory stacji zdalnej opisano w sekcji «Rotory» (serwer 0.6.5 lub nowszy).

**Bez QSY podczas nadawania.** Podczas nadawania (PTT programu lub radio nadające według serwera) częstotliwość, emisja i split się nie zmieniają: program informuje o tym komunikatem. Serwer też odmawia (opcja «brak zmian częstotliwości podczas nadawania» w IP-TRX-CTRL).

**Przygotowanie serwera (raz).**
1. Na komputerze radia zainstaluj IP-TRX-CTRL (wersja 0.3.6 lub nowsza; sprawdzona 0.5.4) i ustaw go jako **serwer** z radiem i audio.
2. W **Impostazioni › PORTE APERTE SUL ROUTER** (Ustawienia › PORTY OTWARTE NA ROUTERZE) wybierz dwa stałe porty, **Controllo** (Sterowanie, TCP) i **Audio** (TCP i UDP), i naciśnij **Usa queste porte** (Użyj tych portów). Bez stałych portów serwer przy każdym starcie wybiera nowe i YA-CONTEST by ich nie znał.
3. Spoza domu: przekieruj oba porty na routerze stacji do komputera serwera (lub użyj VPN). W sieci lokalnej nic nie trzeba.

**Podłączenie YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Ustawienia › Radio, keyer i audio › Połączenie): «IP-TRX-CTRL (server remoto)».
2. Zakładka **IP-TRX-CTRL**: adres serwera (IP, nazwa lub adres VPN), port sterowania i port audio.
3. **Abbinamento** (Parowanie), tylko raz: na serwerze otwórz «Abbina un nuovo client» (Sparuj nowego klienta) i wpisz w YA-CONTEST **10-cyfrową liczbę** (ważna 10 minut), potem **Abbina** (Sparuj). Alternatywnie **stały 12-cyfrowy kod** serwera, jeśli jest włączony (tak sparowani klienci zwykle startują w trybie **tylko nasłuch**: włącza się ich na serwerze). Porównaj pokazany odcisk (np. «BA7E 5C3B AB82 5F24») z odciskiem serwera, potem **OK**.
4. Wybierz słuchawki i mikrofon komputera oraz **Flusso a banda larga** (Strumień szerokopasmowy).

Automatycznego wyszukiwania serwera przez brokery MQTT, cyklu portów i UPnP z graficznego klienta IP-TRX-CTRL w YA-CONTEST nie ma: adres i porty wpisuje się ręcznie.

**Strumień szerokopasmowy: Automatico / Sempre / Mai (Automatycznie / Zawsze / Nigdy).** Polecenia i audio w słuchawkach przechodzą zawsze; panadapter (i nieco lepsze audio do radia, Opus 24 zamiast 16 kbit/s) tylko wtedy, gdy łącze wytrzymuje.
- **Automatico** (Automatycznie, zalecane): co 2 sekundy program mierzy opóźnienie (ping), jitter i utratę audio oraz jaka część oczekiwanego audio dociera. Jeśli w dwóch pomiarach z rzędu utrata przekroczy 3 %, jitter 40 ms, opóźnienie 400 ms lub dotrze mniej niż 85 % audio, pasmo szerokie zostaje **wstrzymane**: zostają tylko polecenia i audio w słuchawkach. Wraca po 10 sekundach dobrego łącza (utrata poniżej 1 %, jitter poniżej 20 ms, opóźnienie poniżej 250 ms); każde kolejne wstrzymanie podwaja czas oczekiwania (do 2 minut), żeby panadapter nie znikał i nie wracał. To te same progi co w IP-TRX-CTRL 0.6.0.
- **Sempre** (Zawsze): panadapter przechodzi nawet przy złym łączu (może zabrać pasmo audio).
- **Mai** (Nigdy): tylko polecenia i audio w słuchawkach (wolne łącza komórkowe, płatne za transfer).

Na **dolnym pasku** pojawia się «Remoto: banda larga» (Zdalnie: szerokie pasmo) albo «Remoto: solo comandi e audio» (Zdalnie: tylko polecenia i audio, wyróżnione), z pomiarami w podpowiedzi; w panadapterze, dopóki nie przyjdzie widmo, powód («banda larga sospesa, collegamento instabile», szerokie pasmo wstrzymane, niestabilne połączenie).

**Inni klienci.** Serwer IP-TRX-CTRL pozwala nadawać jednemu operatorowi naraz. Jeśli ktoś już jest, YA-CONTEST dostaje «serwer zajęty» i sam próbuje ponownie co 30 sekund albo przechodzi w **tylko nasłuch** (audio i radio, bez nadawania). Jeśli przy radiu nadaje operator lokalny, serwer blokuje zdalne nadawanie na kilka minut i o tym informuje.

**Bezpieczeństwo.**
- Cały ruch (polecenia, audio, widmo) jest szyfrowany **AES-256-GCM**; każda sesja ma nowe klucze (wymiana ECDH P-256 uwierzytelniona kluczem parowania: ktoś, kto ukradłby klucz, nie odszyfruje sesji nagranych wcześniej).
- **Klucz parowania** jest w ustawieniach YA-CONTEST (impostazioni.json i jego kopie `.buona` oraz `.illeggibile`), tak jak hasła radiów i serwisów: nie dawaj tych plików innym. Aby odebrać dostęp: na serwerze «odbierz dostęp» temu klientowi, w YA-CONTEST «Dimentica» (Zapomnij).
- Liczby i klucze nigdy nie trafiają do dzienników: w `diagnosi/remoto.log` są tylko stany i pomiary łącza.
- **Stały kod** serwera jest wygodny, ale mniej bezpieczny niż liczba tymczasowa: dawaj go tylko zaufanym osobom. Serwer wstrzymuje parowanie po zbyt wielu błędnych kodach.
- Porty serwera otwarte na internet przyjmują tylko sparowanych klientów; z VPN nie trzeba ich otwierać.
- O CW i PTT zawsze decyduje serwer: maksymalny czas nadawania, ochrona SWR (nadawanie zablokowane przy wysokim SWR, odblokowanie na serwerze), pierwszeństwo operatora lokalnego.

### SDRplay w odbiorze CW i diversity

Podobnie jak w NBMODES-IC8TEM, odbiornik SDRplay (RSP1A, RSPdx, RSPduo…) może wspierać radio w odbiorze CW. Potrzebne jest API SDRplay, które instaluje się ze strony SDRplay: nie jest dołączone do YA-CONTEST. Włącza się je w **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Ustawienia › Radio, kluczownik i audio… › SDRplay w odbiorze CW), przy włączonym dekoderze CW.

- SDR sam podąża za częstotliwością radia. Jego środek leży 25 kHz obok sygnału, aby zakłócenie w środku go nie przykrywało.
- **LO lock** (domyślnie włączone, jak przycisk LO LOCK w SDRuno): środek (LO) SDR stoi w miejscu i przesuwa się tylko kanał; ponowne wyśrodkowanie następuje tylko wtedy, gdy częstotliwość wyjdzie poza odbierane pasmo. Wyłączone: wyśrodkowuje się także wtedy, gdy sygnał zbliży się do środka.
- Z IQ uzyskuje się kanał CW, z filtrem tak szerokim jak w radiu i na tym samym tonie (pitch).
- **Diversity** włączone: radio i SDR pracują razem. Program na bieżąco mierzy opóźnienie między nimi (karta dźwiękowa kontra USB) i je kompensuje; co 10 ms dekoder słucha odbiornika z lepszym sygnałem i przełącza się w mniej niż jedną piątą sekundy, gdy jeden z nich wpada w zanik. W wierszu CW widać, który odbiera, stosunek sygnału do szumu obu i opóźnienie.
- Diversity wyłączone: dekoder słucha tylko SDR.

> ℹ Uwaga: Diversity działa z dźwiękiem radia z karty dźwiękowej. Przy radiach sieciowych (dźwięk przez LAN) można używać samego SDR.

**TCI i ExtIO.** Źródła I/Q dla panadaptera i skimmerów są cztery: SDRplay, IC-7610 (poniżej), TCI i ExtIO. Wybiera się je w **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Ustawienia › Radio, kluczownik i audio… › Panadapter › Źródło I/Q).

- **TCI (SunSDR i zgodne)**: I/Q przychodzi z ExpertSDR przez sieć, bez innych programów. Włącz TCI w ExpertSDR, sprawdź **Indirizzo TCI** (Adres TCI), a potem wybierz **TCI: ricevitore** (TCI: odbiornik; 0 = pierwszy) i **TCI: larghezza dell'I/Q** (TCI: szerokość I/Q; 48, 96, 192 lub 384 kHz). Środek widma jest taki jak w ExpertSDR; YA-CONTEST przesuwa go tylko wtedy, gdy częstotliwość radia wyjdzie poza odbierane pasmo. Jeśli połączenie się zerwie, program sam próbuje połączyć się ponownie.
- **ExtIO (DLL dla Winrad/HDSDR, tylko Windows)**: w **ExtIO: DLL del ricevitore** (ExtIO: DLL odbiornika) wpisz ścieżkę do biblioteki DLL od producenta, 32- lub 64-bitowej. DLL nie jest dołączona do YA-CONTEST i działa w osobnym programie: jeśli się zawiesi, log działa dalej. **ExtIO: finestra della DLL** (ExtIO: okno DLL) pokazuje jej elementy sterujące (wzmocnienie, antena, częstotliwość próbkowania); jej ustawienia są zapamiętywane na następny raz.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Widok › Panadapter (SDRplay / IC-7610)…) otwiera osobne okno (można je przenieść na inny ekran) z widmem (u góry) i wodospadem (u dołu) całego pasma odbieranego przez SDR (domyślnie 192 kHz), także poza CW: jeśli SDR nie jest jeszcze włączony, włącza się dla panadaptera. Okno otwiera się tylko wtedy, gdy je wybierzesz: jeśli brakuje wybranego źródła, korzysta z widma radia, a gdy i jego nie ma – z audio radia.

- skala u góry jest w prawdziwej częstotliwości, także z transwerterami (radia lub SDR);
- **pomarańczowa linia** to częstotliwość radia; pod myszą przerywana linia podaje częstotliwość danego punktu;
- **kliknięcie** sygnału: radio przechodzi na tę częstotliwość (z transwerterem radia — na właściwą p.cz.);
- **powiększenie**: menu szerokości (**wszystko**, 100, 50, 20, 10, 5 lub **3 kHz**) zawęża widmo wokół częstotliwości radia; także przyciskami **+ / −** lub **Ctrl + kółko**. Poniżej około 30 kHz, z SDR lub z I/Q z IC-7610, widmo jest przeliczane dokładniej i dwie stacje CW odległe o 50 Hz widać osobno; przy widmie dostarczanym już gotowe przez radio powiększa się tylko rysunek. Widok podąża za radiem, a wybrana szerokość zostaje;
- **kółko myszy**: dynamika skali (od 20 do 100 dB); **Shift + kółko myszy**: poziom bazowy;
- przy włączonym **LO lock** okno stoi w miejscu, gdy radio przesuwa się wewnątrz odbieranego pasma; przesuwa się dopiero, gdy częstotliwość wyjdzie poza krawędzie.

**Split z panadaptera.** **Prawy przycisk** na punkcie widma: radio nadaje na tej częstotliwości i pozostaje na odbiorze tam, gdzie jest (split z VFO B, przez Hamlib lub rigctld). Częstotliwość nadawania to **czerwona linia przerywana** (z «TX» i częstotliwością na dole oraz w górnym pasku). Aby wyłączyć split: **prawy przycisk na czerwonej linii** albo przycisk **Split off**. Jeśli nadawanie w segmentach beaconów jest zablokowane (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Ustawienia › Radio, kluczownik i audio… › Transwerter › Beacony)), split w tych segmentach jest odrzucany z ostrzeżeniem; w splicie blokada beaconów sprawdza częstotliwość nadawania, nie odbioru. Żadnego splitu podczas nadawania.

**Spoty na widmie.** Spoty z clustra pojawiają się nad widmem na swojej częstotliwości, jak w band map: znak w kolorze zależnym od stanu (mnożnik, duplikat przekreślony, nowy), etykiety rozłożone na kilka wierszy, by się nie nakładały (te, które nie znajdą miejsca, zostają kreską na częstotliwości). **Kliknięcie znaku** = QSY, znak w polu i S&P, jak w band map; mysz nad etykietą pokazuje, kto go zgłosił, i komentarz. Pole **Spot** w pasku je ukrywa.

**Zawody UKF: czat ON4KST i cluster.** Gdy moduł **YA-CONTEST-VHF** jest otwarty i połączony z czatem ON4KST, wiadomości zawierające częstotliwość z pasma zawodów («QRV 144.300», «cq 144,050 cw», «144300», także skrót «.370», ważny w bieżącym paśmie) trafiają do panadaptera: stacja pojawia się na widmie z **fioletową** etykietą i ramką. W zawodach UKF (pasma od 50 MHz w górę) po prawej jest **kolumna** z wiadomościami ON4KST z częstotliwością (oznaczonymi KST) i spotami clustra z pasma, najnowsze u góry; kliknięcie wiersza = QSY i znak w polu. Pole **Elenco** (Lista) ją pokazuje lub ukrywa. Jeśli nie chcesz, aby tekst czatu przesuwał stacje, w ustawieniach modułu VHF wyłącz **Rozpoznawaj częstotliwości podawane w wiadomościach**.

**Szybkość, uśrednianie i kolory.** W pasku panadaptera oraz w **Impostazioni › Radio, keyer e audio… › Panadapter** (Ustawienia › Radio, kluczownik i audio… › Panadapter):

- **righe/s** (wiersze/s): szybkość wodospadu (od 2 do 40 wierszy na sekundę);
- **media** (średnia): uśrednianie widma z około N wierszy (1 = brak): spokojniejsza linia lepiej pokazuje słabe sygnały;
- **colori** (kolory) wodospadu: **blu notte** (nocny błękit) (domyślnie) i **NBMODES default**, te same co w NBMODES-IC8TEM, potem klasyczna, ogień, szarości, fosfor, tęcza; linia widma jest zielona jak w NBMODES-IC8TEM.
- **scala fissa** (stała skala) (nie dopasowuje się sama): **poziom bazowy** (dB) to najciemniejszy kolor wodospadu i dno widma, **dynamika** (dB) sięga od poziomu bazowego do najjaśniejszego koloru. **base − / base +** (lub **Shift + kółko myszy**) przesuwają poziom bazowy, **kółko myszy** zmienia dynamikę; **base = rumore** (baza = szum) ustawia raz poziom bazowy tuż poniżej bieżącego szumu, potem pozostaje stały. Pole **Auto** (domyślnie wyłączone) sprawia, że poziom bazowy podąża za szumem. Poziom i dynamika są zapisywane.

Po otwarciu wodospad wypełnia się od góry: poniżej jest najniższy kolor palety, dopóki historia nie dojdzie do dołu. Z polem wyboru **Zawsze widoczny** panadapter sam otwiera się ponownie razem z programem, w tym samym miejscu, i pozostaje nad oknem głównym. **Widok › Log na górze i widmo na dole** układa oba okna jedno nad drugim na całym ekranie (potrzebny jest ekran o wysokości co najmniej 1000 punktów).

**Skimmer CW.** Na KF i UKF, w zawodach, w których jest CW, i ze wszystkimi czterema źródłami I/Q, dopóki SDR odbiera (otwarty panadapter lub odbiór CW z SDR), YA-CONTEST sam dekoduje CW w całym odbieranym paśmie: znajduje wąskie nośne ponad szumem (najsilniejsze najpierw, domyślnie do 24 naraz), dekoduje każdą klasycznym dekoderem i wydobywa z nich znaki. **Na UKF stacja nie musi wołać CQ:** zgłaszane są też znaki odczytane w trakcie łączności, nawet jeśli z anteną obróconą gdzie indziej słyszysz tylko jedną ze stacji. Możesz wtedy obrócić antenę i spróbować zrobić którąś z nich. Na KF stacja odpowiadająca innej nie trafia do band map. Wybiera się to w **Filtri › Skimmer: anche chi è in QSO** (Filtry › Skimmer: także stacje w trakcie QSO; rozdział 11). Kto woła, ma **pełny** romb i napis «CQ»; kto jest w trakcie łączności, ma **pusty** romb i «in QSO» (w QSO) (nie zawsze wiadomo, która z dwóch stacji nadaje: «IK1ABC 599012» mówi korespondent IK1ABC). Każdy znak jest **weryfikowany**: jeśli jest znany (MASTER.SCP, bazy lokatorów, log, band map, czat ON4KST), trafia tam od razu; jeśli jest nieznany, trafia tylko wtedy, gdy został odczytany dwa razy albo woła CQ, i ma «?», dopóki nie zostanie usłyszany ponownie po ponad minucie. Błędne kopie już zweryfikowanej stacji na tej samej częstotliwości są odrzucane. Lokator nadany zaraz potem trafia obok (SKM JN45). Spoty skimmera mają **jasnoniebieski romb** (pełny lub pusty) przed znakiem i «SKM» z prędkością po prawej; w panadapterze etykieta ma przerywaną ramkę, a w kolumnie bocznej skrót SKM. Częstotliwość to rzeczywista częstotliwość nośnej (z transwerterami). Znaki kończące się na **/B** to **beacony**, tak jak wszystkie dekodowania w segmentach beaconów (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): w kolorze **bursztynowym**, kursywą, z napisem «beacon»; nie są ani nowe, ani mnożnikami, Ctrl+Góra/Dół je pomija, a kliknięcie tylko przestraja radio, by ich posłuchać, bez znaku w polu. To samo dotyczy beaconów przychodzących z klastra: rozpoznaje się je po /B, po segmencie lub po słowie «beacon» w komentarzu. Jeśli jest wyłączony, **włącza się sam**, gdy w widmie widać sygnały CW (**Skimmer CW sam** w ustawieniach); jeśli wyłączysz go ręcznie, pozostanie wyłączony do następnego uruchomienia. Pole **Skimmer CW** w pasku panadaptera włącza go lub wyłącza (obok: otwarte kanały i znalezione znaki); w **Impostazioni › Radio, keyer e audio… › Panadapter** (Ustawienia › Radio, kluczownik i audio… › Panadapter) są też liczba **kanałów** i **minimalny SNR** (domyślnie 10 dB, mierzony w kanale o szerokości około 100 Hz). Dekodowanie dobrze radzi sobie z sygnałami od około 6 dB ponad szumem w 500 Hz; poniżej tego, lub przy silnym QSB i nieregularnym kluczowaniu ręcznym, może gubić znaki lub je mylić: znak z «?» w band map jest być może błędny (nie ma go w MASTER.SCP, ale jest podobny).

**Głosy w SSB.** Przy otwartym panadapterze, w zawodach z SSB, program rozpoznaje z widma, gdzie ktoś mówi, bez słuchania głosu, i stawia **SSB?** na band map na tej częstotliwości. Jeśli zajętość sięga 1500 Hz, częstotliwość jest przypisana do SSB: znak zmienia się w **SSB**, z szerokością obok, a w widmie widać zajęty odcinek. Kliknięcie (lub Ctrl+↑/↓) przestraja tam radio, niczego nie wpisując w pole. Znacznik nie mówi, kto to jest. W odległości do 500 Hz od stacji zrobionej już w S&P i widzianej mniej niż pół godziny temu robi się szary, «forse IK2ABC» (może IK2ABC): Ctrl+↑/↓ go pomija, a kliknięcie i tak tam przechodzi, bo może to być inna stacja. Szary kolor wyłącza się z menu **Filtry**. Znika 20 sekund po ostatnim głosie i wraca, gdy ktoś znów mówi. Wyłącza się go przez **Filtry › Oznaczaj głosy widziane na panadapterze (SSB?)**; sekundy zmienia się w **Ustawienia › Sieć… › Band map**. Potrzebne są sygnały około 6–10 dB ponad szumem i widmo o szerokości co najmniej 12 kHz; częstotliwość jest poprawna z dokładnością około 100–200 Hz. Działa też z panadaptera modułu VHF.

**Skimmer RTTY.** Z tymi samymi czterema źródłami, w zawodach, w których jest RTTY, znajduje pary tonów o odstępie 170 Hz i dekoduje do 8 stacji naraz z prędkością 45,45 Bd. Znaki trafiają do band map według tych samych reguł co w skimmerze CW, z komentarzem «RTTY». Częstotliwość spotu to częstotliwość **mark**: jedno kliknięcie ustawia radio we właściwym miejscu zarówno w FSK, jak i w AFSK na LSB. Włącza się go i wyłącza osobno polem **Skimmer RTTY** w pasku panadaptera lub w ustawieniach.

**Widmo radia w Kenwood i Yaesu.** Przy źródle «Spettro della radio» (Widmo radia) panadapter pokazuje skop radia także w tych modelach. CAT działa jak dotąd.

- **Kenwood TS-890S i TS-990S w sieci**: wystarczy połączenie LAN. To najszybsza droga.
- **Kenwood TS-890S i TS-990S przez USB**: potrzebne są porta condivisa (ponte interno) (wspólny port, wewnętrzny mostek) i 115200 bodów, w radiu i w ustawieniach. TS-890S wysyła około jednej linii na sekundę: to wystarcza do obserwowania pasma, ale nie dla skimmera. W radiu widmo musi być włączone; w TS-890S wyłącz EXPAND.
- **Yaesu FT-710**: widmo wychodzi tym samym kablem USB, ale potrzebne są biblioteki **D2XX** i **LibFT4222** firmy FTDI. Pobierasz je ze strony FTDI (nie są dołączone do YA-CONTEST) i wpisujesz folder w **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: biblioteki FTDI). W radiu ustaw **SCU-LAN10** na ON (OPERATION SETTING › GENERAL), wyłącz je i włącz ponownie, a potem odłącz i podłącz z powrotem kabel USB. Przychodzi około 11 linii na sekundę.
- **Yaesu FTDX10 i FTDX101**: kablem USB widmo nie wychodzi. Potrzebny jest adapter do tylnego gniazda ACC, taki jak z projektu Yaesu_ACC_Spectrum autorstwa MM5AGM. Jego port wybierz w **Yaesu: porta dell'adattatore** (Yaesu: port adaptera): jest inny niż port CAT. Przychodzi 25 linii na sekundę; w FTDX101 widać odbiornik Main.
- **Yaesu FTX-1 i FT-991**, **Kenwood TS-590**: nie wysyłają widma do PC. Moduł sieciowy SCU-LAN10 nie jest obsługiwany.

> ⚠ Ostrzeżenie: te źródła sprawdzono z symulowanymi radiami i, w przypadku Yaesu, z nagraniami z prawdziwych radiów, jeszcze nie z podłączonym radiem. Sprawdź, czy sygnał o znanej częstotliwości pojawia się we właściwym miejscu.

**Skimmer CW ze skopu (beta).** Dla radiów, które pokazują widmo, ale nie pozwalają go słuchać, jak IC-7300. Bez SDR odczytuje CW z linii skopu: Icom ze skopem przez USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom w sieci, IP-TRX-CTRL albo wymienione wyżej radia Kenwood i Yaesu. Wybierz źródło «Spettro della radio» (Widmo radia): skimmer włącza się sam, gdy widmo jest szersze niż 3 kHz, a wyłącza się go polem **Skimmer CW dallo scopio (beta)** (Skimmer CW ze skopu). Przy radiach Icom przez USB potrzebne są «Porta condivisa (ponte interno)» (wspólny port, wewnętrzny mostek), 115200 bodów, a w radiu **CI-V USB Port** ustawione na «Unlink from [REMOTE]». Z DeepCW największa czytelna prędkość to około jednego słowa na minutę na każdą linię na sekundę (przy 25 liniach około 25 słów na minutę); z klasycznym dekoderem, jedynym w Windows 7, mniej więcej połowa. Obok pola widać, ile linii na sekundę przychodzi i jaka jest największa prędkość.

**SDR na wyjściu IF radia.** Niektóre radia mają wyjście IF dla SDR: Elecraft K3 na 8215 kHz. Wybierz jako źródło SDRplay lub ExtIO, zaznacz **SDR sulla presa IF della radio** (SDR na wyjściu IF radia) i wpisz częstotliwość w polu **IF della radio (kHz)** (IF radia). SDR pozostaje na IF także wtedy, gdy robisz QSY: rzeczywiste częstotliwości oblicza program. Kliknięcie na widmie przestraja radio o właściwą różnicę, a spoty skimmerów mają rzeczywistą częstotliwość nadawania stacji.

- **Verso dello spettro sulla IF** (kierunek widma na IF): jeśli stacja położona wyżej niż radio widoczna jest niżej, wybierz kierunek przeciwny;
- **Tara qui** (skalibruj tutaj): IF radia przesuwa się nieco zależnie od emisji i filtru. Dostrój dokładnie, na dudnienia zerowe, silną stację (w SSB i RTTY nośną) i naciśnij **Tara qui** w pasku panadaptera: program mierzy różnicę i zapisuje ją dla tej emisji. Poprawki można też wpisać ręcznie w ustawieniach.

**IF 12 kHz radiów Icom (beta).** IC-7300, IC-7300MK2, IC-705 i IC-9700 mogą wysyłać kablem USB IF 12 kHz zamiast audio. Ze źródłem «IF 12 kHz di una Icom sul cavo USB» (IF 12 kHz radia Icom przez kabel USB) widać i dekoduje się około 10 kHz wokół częstotliwości radia. To wyjście jest za filtrem, który w CW jest wąski: dlatego radio odbiera w **AM** i przy każdym komunikacie wraca na **CW**, a potem znów na AM. Komunikat rusza więc z małym opóźnieniem. CW słucha się w słuchawkach komputera, nie z radia. Po wyjściu z CW lub zamknięciu panadaptera radio wraca do poprzedniego stanu.

**IF włącza się i wyłącza razem z emisją.** Gdy przechodzisz na CW, program odczytuje z radia, czy wyjście USB jest już na IF, i zmienia je tylko w razie potrzeby. Gdy wychodzisz z CW, przywraca dźwięk (AF) i sprawdza, czy radio to zrobiło. Po powrocie do CW IF włącza się sama. Jeśli program zamknął się nieprawidłowo i radio zostało w AM, przy następnym uruchomieniu przywraca CW i informuje o tym. Z opcją **Icom IF 12 kHz: anche in RTTY (beta)** wszystko to dotyczy także RTTY.

**Kto cię woła w splicie.** Na HF, w RUN i z włączonym splitem, kolumna **Elenco** w panadapterze pokazuje, kto cię woła: znak, częstotliwość i siłę. Najpierw mnożniki i nowe stacje; już zrobione są szare, na końcu. Jednym kliknięciem słuchasz tam, a znak trafia do pola; nadawanie zostaje na miejscu. Skimmer musi być włączony.

**Audio radia.** Pokazuje tylko około 3 kHz pasma filtru. To rozwiązanie zastępcze, gdy brakuje wszystkiego innego; pracuje tu skimmer audio (rozdział 7).

**Jeśli wybranego źródła brakuje lub przestaje działać**, panadapter sam przechodzi na rozwiązanie zastępcze. Gdy źródło wróci, program o tym powiadamia i zatrzymuje panadapter: naciśnij **Riapri con…** (Otwórz ponownie z…) w pasku, kiedy ci wygodnie.

> ⚠ Ostrzeżenie: wyjście IF i IF 12 kHz sprawdzono tylko z symulowanymi sygnałami i radiami. Przy pierwszej próbie sprawdź, czy stacja o znanej częstotliwości pojawia się we właściwym miejscu.

Po zamknięciu okna SDR się wyłącza, jeśli nie jest potrzebny do CW.

### IC-7610: I/Q z portu USB 3 dla panadaptera i skimmera

IC-7610 ma z tyłu gniazdo **USB 3**, które wysyła I/Q odbiornika: 1,92 miliona próbek na sekundę, czyli około **±960 kHz** wokół częstotliwości radia. YA-CONTEST może go używać zamiast SDRplay jako źródła dla **panadaptera** oraz **skimmerów CW i RTTY**: to samo widmo, wodospad, etykiety spotów, kliknięcie = QSY, prawy przycisk = split, zoom. Na KF widać prawie całe pasmo; na UKF, gdy radio pracuje na p.cz. transwertera, skala pokazuje rzeczywiste częstotliwości (144 MHz, nie 28 MHz) dzięki ustawieniu transwertera radia (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Ustawienia › Radio, kluczownik i audio… › Transwerter › Tabela pasm…)). Skimmery z IC-7610 działają w zakresie około ±200 kHz wokół częstotliwości radia (ich I/Q jest zredukowane do 480 kS/s, by nie obciążać komputera). Kanał CW w diversity pozostaje tylko dla SDRplay.

**Co jest potrzebne.**

- **Sterownik D3XX firmy FTDI** (gniazdo USB 3 w IC-7610 to układ FTDI FT60x, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Instaluje go użytkownik ze strony FTDI (strona «D3XX drivers»): w Windows FTD3XX.dll, w Linuksie libftd3xx.so, w macOS libftd3xx.dylib. **Nie jest dołączony do YA-CONTEST** i program ładuje go tylko wtedy, gdy jest dostępny; bez niego panadapter IC-7610 informuje, że go brakuje, a reszta programu działa jak zawsze. Icom rozpowszechnia sterownik także w swoim pakiecie I/Q dla HDSDR (do sprawdzenia z zainstalowaną wersją).
- **Dobry kabel USB 3** podłączony **bezpośrednio** do komputera, bez huba. Jeśli urządzenie po jakimś czasie znika, podłącz ponownie kabel lub wyłącz i włącz radio.
- CAT radia podłączony jak zwykle (USB 2, LAN lub COM): środkiem widma jest częstotliwość odczytana przez CAT.
- Żaden inny program (HDSDR lub podobny) nie może w tym samym czasie trzymać otwartego portu I/Q.

**Ustawienia** (**Impostazioni › Radio, keyer e audio… › Panadapter** (Ustawienia › Radio, kluczownik i audio… › Panadapter)):

- **Sorgente I/Q** (źródło I/Q): wybierz **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: biblioteka D3XX): puste = biblioteka jest szukana w standardowych ścieżkach; w przeciwnym razie plik (np. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) lub zawierający ją folder. Obok widać, czy biblioteka została znaleziona;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: przesunięcie środka (Hz)) i **IC-7610: spettro invertito** (IC-7610: odwrócone widmo): zob. niżej.

Przy otwarciu panadaptera YA-CONTEST otwiera gniazdo USB 3, włącza wyjście I/Q radia (komenda CI-V 1A 0B 01) i zawsze wyłącza je przy zamknięciu (1A 0B 00), także przy wyjściu z programu. Jeśli radia nie ma lub kabel się odłączy, panadapter to wypisuje i sam ponawia próbę co 3 sekundy. Gdy radio zmienia częstotliwość, środek widma podąża za nią, a wodospad przesuwa się w bok, zamiast zaczynać od nowa.

**Do sprawdzenia przy pierwszej próbie z radiem.** Dwóch rzeczy nie dało się sprawdzić bez IC-7610:

1. **Gdzie jest środek.** YA-CONTEST przyjmuje za środek I/Q częstotliwość radia odczytaną przez CAT (VFO MAIN). Dostrój znany sygnał (beacon, nośną kalibratora, stację CW na zero dudnień) i sprawdź, czy pomarańczowa linia radia wypada na sygnale. Jeśli sygnał jest przesunięty o stałą wartość, wpisz różnicę w **spostamento del centro (Hz)** (przesunięcie środka (Hz)) (dodatnią, jeśli środek I/Q jest powyżej częstotliwości radia). Sprawdź też, czy I/Q podąża za odbiornikiem MAIN czy SUB i za częstotliwością pokazywaną przez radio (na przykład w CW lub z RIT); jeśli podąża za SUB, trzymaj częstotliwość pracy na MAIN.
2. **Odwrócone widmo.** Podnieś częstotliwość radia o kilka kHz: sygnały na widmie powinny przesunąć się w lewo. Albo ustaw radio kilka kHz poniżej znanego sygnału: powinien pojawić się na prawo od pomarańczowej linii. Jeśli jest odwrotnie, zaznacz **spettro invertito** (odwrócone widmo).

**Linux: uprawnienia do urządzenia USB.** Bez uprawnień IC-7610 jest widoczny, ale się nie otwiera (panadapter to zgłasza). Jako administrator utwórz plik `/etc/udev/rules.d/60-ic7610.rules` z wierszem, który daje dostęp grupie twojego użytkownika, a nie wszystkim (żadnego `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Następnie `sudo udevadm control --reload-rules && sudo udevadm trigger`, sprawdź, czy należysz do grupy (`groups`; jeśli nie: `sudo usermod -aG plugdev $USER` i ponowne zalogowanie) i podłącz ponownie kabel. Zamiast `plugdev` możesz użyć osobnej grupy, do której należy tylko twój użytkownik.

> ℹ Uwaga: Protokół gniazda USB 3 (komendy CI-V w potoku 0x02, odpowiedzi w 0x82, 16-bitowe I/Q w 0x84) to ten opisany przez ic7610ftdi Christopha Berga DF7CB (licencja MIT). Z YA_FAKE_IC7610=1 w środowisku panadapter IC-7610 używa symulowanego radia, aby można było wypróbować interfejs bez radia.

### Transwerter

W **Impostazioni › Radio, keyer e audio… › Transverter** (Ustawienia › Radio, kluczownik i audio… › Transwerter):

- **Tabella per banda…** (Tabela pasm…): określa, na których pasmach radio pracuje z transwerterem i z jakim oscylatorem (niżej). Radio pracuje na częstotliwości pośredniej (np. 28 MHz), a transwerter przenosi na pasmo (np. 144 MHz z oscylatorem 116 MHz). Program pokazuje, zapisuje i wysyła do klastra prawdziwą częstotliwość; gdy zmieniasz częstotliwość (mapa pasma, pole znaku, makra), radio dostaje właściwą częstotliwość pośrednią.
- **SDR sulla IF della radio** (SDR na p.cz. radia) (domyślnie włączone): SDR podłączony do częstotliwości pośredniej transwertera radia wykonuje to samo odejmowanie, RF − oscylator: przy 144,350 MHz i oscylatorze 116 MHz SDR idzie na 28,350 MHz, a nie na 144,350.
- **Sull'SDR** (Na SDR): SDR odbierający za własnym transwerterem (ma pierwszeństwo przed polem powyżej).
- **Oscillatore sopra** (Oscylator powyżej): dla transwerterów, w których prawdziwa częstotliwość to oscylator minus p.cz. W tabeli pasm jest to pole **sopra** (powyżej).

### Tabela pasm: transwerter, wzmacniacz i PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Ustawienia › Radio, kluczownik i audio… › Transwerter › Tabela pasm…) ma jeden wiersz dla każdego pasma. Po zmianie pasma sam zaczyna obowiązywać właściwy wiersz. Pasmo, którego nie ruszasz, działa jak zawsze: radio bezpośrednio, ogólne ustawienia wzmacniacza i czasów PTT.

| Kolumna | Działanie |
|---|---|
| Radio | bezpośrednio albo z transwerterem |
| Oscillatore (MHz) (oscylator, MHz) | oscylator transwertera tego pasma (np. 116 dla 144 MHz z 28 MHz) |
| sopra (powyżej) | oscylator leży powyżej: prawdziwa częstotliwość to oscylator minus p.cz. |
| ampli (PA) | odznaczone = na tym paśmie wzmacniacz nie pracuje |
| W max (W maks.) | maksymalna moc z radia: przypomnienie, gdy przechodzisz na pasmo z programu lub z panelu radia, oraz przy połączeniu. Program jej nie reguluje |
| ritardo PTT (ms), coda PTT (ms) (opóźnienie PTT, podtrzymanie PTT) | puste = wartości ogólne |
| preampl. sul palo (przedwzm. na maszcie) | PTT pozostaje załączone co najmniej przez **Ritardo minimo col preamplificatore** (Minimalne opóźnienie z przedwzmacniaczem) przed sygnałem |

**Ritardo minimo col preamplificatore** (Minimalne opóźnienie z przedwzmacniaczem) jest u góry tego samego okna: domyślnie 200 ms, od 50 do 1000. Dotyczy CW, głosu, RTTY i emisji cyfrowych. Jeśli z tym oscylatorem radio musiałoby przejść na niemożliwą częstotliwość, program o tym mówi, nie nadaje i niczego nie zmienia: częstotliwość, emisja i znak pozostają poprzednie. Dotyczy to także spotów, skedów i QSO «Da finire» (Do dokończenia).

**Dwa pasma z tą samą częstotliwością pośrednią** (na przykład 432 z oscylatorem 404 i 1296 z 1268, oba z 28 MHz): przy przejściu z jednego na drugie radio stoi w miejscu, ale wzmacniacz i urządzenie SO2R podążają za prawdziwym pasmem. Jeśli wzmacniacz musi przejść w STBY, anteny i transwertery sterowane urządzeniem SO2R przełączają się dopiero po potwierdzeniu. Jeśli potwierdzenie nie nadejdzie, widać «L'amplificatore non conferma lo STBY: antenne e transverter (SO2R) restano sulla banda di prima. Non trasmettere» (Wzmacniacz nie potwierdza STBY: anteny i transwerter (SO2R) zostają na poprzednim paśmie. Nie nadawaj).

### Radiolatarnie (beacony)

W **Impostazioni › Radio, keyer e audio…** (Ustawienia › Radio, kluczownik i audio…) pole **Beacon** (Radiolatarnia) (domyślnie włączone) blokuje nadawanie w segmentach radiolatarni: 144,400–144,500, 432,400–432,490 i 1296,800–1296,994 MHz (prawdziwa częstotliwość, także z transwerterem). Można tam pójść posłuchać, aby sprawdzić częstotliwość; przy próbie nadawania (makra, CW, głos, TUNE) pojawia się ostrzeżenie i radio nie przechodzi na nadawanie.

### PTT i opóźnienia

| PTT | Jak |
|---|---|
| cat | polecenie CAT do radia |
| dtr / rts | linia portu **Porta PTT** (Port PTT); pusty = port CW, jeśli CW jest na DTR/RTS (np. DTR = CW, RTS = PTT), w przeciwnym razie port CAT |
| vox | program nie wysyła żadnego polecenia |

| Opóźnienie | Domyślnie | Działanie |
|---|---|---|
| Ritardo PTT → CW (opóźnienie PTT → CW) | 50 ms | czas między PTT a pierwszym znakiem CW (radio i przekaźnik wzmacniacza) |
| Ritardo PTT → RTTY (opóźnienie PTT → RTTY) | 150 ms | ton mark (AFSK) lub PTT włączone na mark (FSK) przed pierwszym znakiem |
| Ritardo PTT → voce (opóźnienie PTT → głos) | 100 ms | w oknie makr; liczy się ta część, której PTT jeszcze nie odczekało |
| Coda del PTT (podtrzymanie PTT) | 30 ms | PTT pozostaje włączone po końcu komunikatu |

Opóźnienie i podtrzymanie można zmieniać osobno dla każdego pasma w **Tabella per banda…** (Tabela pasm…); tam, gdzie jest przedwzmacniacz na maszcie, opóźnienie nie schodzi poniżej wybranego minimum.

**PTT niezwolnione.** Prąd w.cz. w kablu USB albo zerwanie CAT podczas nadawania może zostawić radio na nadawaniu. Jeśli program prosi o powrót na odbiór i nie dostaje potwierdzenia, obok częstotliwości pojawia się na czerwono **«PTT non rilasciato: controlla la radio»** (PTT niezwolnione: sprawdź radio), a polecenie powtarza się co sekundę, aż radio odpowie; **Esc** ponawia próbę od razu. Napis znika sam. Jeśli zdarza się to często, załóż ferryty na kable.

**Tempo massimo di trasmissione** (Maksymalny czas nadawania; domyślnie 120 sekund, rozdział 15): jeśli komunikat lub PTT sterowane przez program pozostaje w eterze dłużej, nadawanie zostaje zatrzymane, łącznie z automatycznym CQ; ostrzeżenie przychodzi 10 sekund wcześniej. Liczenie zaczyna się od nowa przy każdym komunikacie i przy każdym znaku pisanym na żywo. Mikrofonu i klucza radia to nie dotyczy.

**Strażnik.** Razem z programem uruchamia się drugi proces YA-CONTEST, bez okna. Jeśli program ulegnie awarii albo zostanie zamknięty na siłę podczas nadawania, strażnik od razu przełącza radio na odbiór; jeśli program się zawiesi, robi to po 5 sekundach. Przy odbiorze nie robi nic i zamyka się razem z programem. Przy porcie szeregowym i całkowicie zawieszonym programie może zadziałać dopiero, gdy zamkniesz program w Menedżerze zadań. Przy IP-TRX-CTRL dba o to serwer.

> ⚠ Ostrzeżenie: Tych zabezpieczeń nie sprawdzono z prawdziwymi radiami i nic nie mogą zrobić, jeśli radio nie słucha już komputera: miej pod ręką wyłącznik radia lub wzmacniacza.

### TUNE

Przycisk **TUNE** nadaje nośną przez czas ustawiony w **TUNE (secondi)** (TUNE, sekundy; domyślnie 5, od 1 do 60). Ponowne naciśnięcie TUNE lub Esc zatrzymuje. W trakcie komunikatu TUNE nie rusza; makro CW na DTR/RTS wywołane podczas TUNE rusza po jego zakończeniu.

| Emisja | Co nadaje |
|---|---|
| CW, SSB | radio przechodzi na CW z wciśniętym kluczem; z kluczownikiem audio ciągły ton o wysokości tonu CW, radio pozostaje w SSB |
| tylko CW przez CAT | stała nośna w RTTY, na mark, z PTT |
| RTTY | w AFSK tylko ton mark; w FSK włączone PTT z linią w spoczynku na mark |

Po zakończeniu strojenia radio wraca do poprzedniej emisji.

### Wzmacniacze

Sekcja **Amplificatore** (Wzmacniacz) okna radia:

| Model | Połączenie |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM seria S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200 lub sieć |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400 lub sieć |
| FlexRadio PowerGenius XL | sieć |

Stan pojawia się na dolnym pasku: OPER/STBY/TX, pasmo, moc, WFS, temperatura i ewentualna usterka (z ⚠, w kolorze alarmowym). **Kliknięcie** stanu: OPER/STBY. **Ctrl+kliknięcie**: reset alarmów. Z **Banda automatica** (Automatyczne pasmo) wzmacniacz podąża za pasmem radia, nigdy podczas nadawania. Przy SPE Expert **prawy przycisk** otwiera jego panel.

**Pannello SPE Expert** (Panel SPE Expert; Impostazioni › Pannello SPE Expert… (Ustawienia › Panel SPE Expert…)): OPER, STBY, TUNE, antena, wejście, moc L/M/H, podświetlenie wyświetlacza, wyłączanie oraz wskaźniki: moc, SWR anteny i SWR przed ATU, napięcie, prąd, temperatury. Podczas nadawania działają tylko STBY i podświetlenie; TUNE tylko w STBY. Jeśli wzmacniacz nie pokazuje skutku naciśnięcia klawisza, program o tym mówi i go nie powtarza: sprawdź wyświetlacz. Przy Taurusie 1.0K są tylko OPER/STBY, podświetlenie i wskaźniki. Panel usuwa się opcją **Pannello SPE Expert** (Panel SPE Expert) w sekcji Amplificatore (Wzmacniacz).

**Accendi…** (Włącz…) włącza Experta z komputera, tylko przez kabel USB, po potwierdzeniu. Nie przez sieć, nie przez RS-232, nie z Expertem 1K-FA ani z Taurusem 1.0K.

> ⚠ Ostrzeżenie: Włączania z komputera nigdy nie wypróbowano na prawdziwym wzmacniaczu.

> ⚠ Ostrzeżenie: Protokoły wzmacniaczy przetestowano na symulatorach zbudowanych według oficjalnej dokumentacji, a nie na prawdziwym wzmacniaczu. Szczegóły w `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Pasma wzmacniacza

Wzmacniacz pracuje tylko na pasmach **dozwolonych**: tych, które obejmuje model, z wyjątkiem tych, które wykluczysz w **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Ustawienia › Radio, kluczownik i audio… › Wzmacniacz › Pasma wykluczone dla PA) (na przykład 6 m bez anteny albo 60 m, jeśli nie chcesz tam PA: w Italabie 60 m przechodzi przez filtr 40 m i to twój wybór). Wykluczone jest też pasmo bez zaznaczonego pola **ampli** (PA) w **Tabella per banda…** (Tabela pasm…).

| Model | Obsługiwane pasma |
|---|---|
| ACOM seria S, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, łącznie z 60 m |
| ACOM 2000A | 160–10 m, bez 60 i 6 m |
| PowerGenius XL | 160–6 m, bez 60 m |

Gdy radio przechodzi na niedozwolone pasmo, działa ustawienie **Fuori dalle bande ammesse** (Poza dozwolonymi pasmami):

- **STBY automatico** (Automatyczne STBY) (domyślnie): PA przechodzi w STBY i nadaje się bez niego; żadnego polecenia pasma dla tego pasma. Przed każdym nadawaniem programu (CW, RTTY, głos, klawiatura CW) program czeka, aż PA potwierdzi STBY: jeśli nie potwierdzi w ciągu sekundy, program nie nadaje. Także na dozwolonym paśmie czeka do sekundy, aż PA potwierdzi pasmo: jeśli nie potwierdzi, przełącza go w STBY i nadaje samym radiem.
- **Blocca la trasmissione del programma** (Blokuj nadawanie programu): żadnego PTT, dopóki nie wrócisz na dozwolone pasmo.
- **Solo avviso** (Tylko ostrzeżenie).

Z opcją **Rimetti OPER** (Przywróć OPER) PA po powrocie na dozwolone pasmo sam wraca do OPER, ale tylko jeśli STBY ustawił program, bez alarmów i po potwierdzeniu przez PA właściwego pasma. Nigdy poleceń pasma, STBY ani OPER podczas nadawania. Zmiana pasma lub STBY zażądane podczas nadawania wychodzą, gdy tylko wróci odbiór.

Pasma zawodów **nigdy nie blokują** wzmacniacza: poza zawodami pracuje się też do dyplomów, łącznie z WARC i 60 m. Z opcją **Avvisa quando la banda non è del contest aperto** (Ostrzegaj, gdy pasmo nie należy do otwartych zawodów) pojawia się tylko ostrzeżenie.

> ⚠ Ostrzeżenie: Program kontroluje tylko nadawanie, które przez niego przechodzi. PTT z przełącznika nożnego, VOX lub klucz podłączony do radia oraz wzmacniacze, które same podążają za radiem (CAT, BCD, Flex), wymykają się kontroli: program może tylko przełączyć PA w STBY. Po zmianie pasma poczekaj, aż zobaczysz STBY, zanim naciśniesz PTT. Do pewnej blokady potrzebny jest sprzęt (na przykład linia INHIBIT w KPA500 i KPA1500).

#### ACOM 2000A: nagrzewanie, wysokie napięcie i «nie odpowiada»

Po włączeniu lampy 2000A nagrzewają się przez **2,5 minuty** (instrukcja ACOM, p. 4.1; krócej, jeśli włączysz go ponownie w ciągu minuty od wyłączenia). W tym czasie wzmacniacz pozostaje w STBY i nadaje się tylko z radia.

- Na dolnym pasku pojawia się **RISCALDAMENTO 2:13** (nagrzewanie) z odliczaniem. Odliczanie zaczyna się od komunikatu wzmacniacza «włączenie wykonane» albo od impulsu włączenia wysłanego przez program.
- **OPER pozostaje zablokowane**, dopóki wzmacniacz nie potwierdzi wysokiego napięcia: komunikat «HV ON», przejście w OPERATE albo pomiar wysokiego napięcia powyżej 1000 V. Jeśli odliczanie dojdzie do zera bez potwierdzenia, pasek pokazuje **RISCALDAMENTO: attesa alta tensione** (nagrzewanie: oczekiwanie na wysokie napięcie) i OPER pozostaje zablokowane. Kliknięcie OPER pokazuje powód.
- Jeśli program łączy się z 2000A już włączonym, wysokie napięcie przychodzi w ciągu paru sekund z pomiarów (para «pl» w pomiarach szeregowych). Dopóki nie przyjdzie, pasek pokazuje **HV non confermata** (HV niepotwierdzone).
- Po wyłączeniu (poleceniem lub przyciskiem pilota) pojawia się **RAFFREDDAMENTO** (chłodzenie) z upływającymi minutami: wentylatory pracują, dopóki wzmacniacz sam się nie wyłączy.

**Amplificatore non risponde: è acceso?** (Wzmacniacz nie odpowiada: czy jest włączony?) Jeśli wzmacniacz (ACOM S lub 2000A) nic nie wysyła przez 5 sekund, pojawia się to ostrzeżenie. Jeśli program umie go włączyć (linie DTR/RTS, domyślnie obie), ostrzeżenie ma przycisk **Accendi** (Włącz): wysyła impuls na liniach DTR/RTS portu (3 sekundy dla 2000A, 1 dla S). Protokół 2000A nie ma polecenia włączenia: potrzebny jest kabel doprowadzający DTR/RTS do wejścia włączania. Dopóki wzmacniacz milczy, także **kliknięcie stanu** wzmacniacza go włącza zamiast przełączać OPER/STBY. Po wyłączeniu poleceniem ostrzeżenie się nie pojawia, ale kliknięcie do włączenia działa nadal.

**Komunikaty błędów 2000A.** Wzmacniacz wysyła błędy jako numer (Exx) i parametr. Ani protokół, ani oficjalna instrukcja nie mówią, jakiemu tekstowi odpowiada każdy numer, więc pasek pokazuje «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Błąd Exx (parametr yy): komunikat jest na wyświetlaczu pilota ACOM). Prawdziwy tekst jest na wyświetlaczu. Poniżej komunikaty z tabeli 8-1 instrukcji ACOM 2000A (lipiec 2020), przetłumaczone, z zalecanym działaniem. Ostrzeżenia V1–V4 (zdejmij wysterowanie, wysterowanie za duże, dane użytkownika utracone, ostrzeżenie baterii) mają już swoją nazwę.

| Komunikat na wyświetlaczu | Po polsku | Co zrobić |
|---|---|---|
| ADC - OVERFLOW | przetwornik A/C poza zakresem | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | usterka jednostki sterowania anteną | sprawdź kabel między gniazdem INTERFACE a jednostką antenową |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | przekaźnik antenowy zamknięty (lub otwarty), gdy nie powinien | CTR |
| ARC FAULT | wyładowanie (łuk) | spróbuj ponownie; sprawdź kabel, przełącznik, antenę i uziemienie (luźne styki, izolacja) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | ochrona automatyczna: wysterowanie zdjęte | wysterowanie nie zostało zdjęte w ciągu 10 s od «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | usterka przełącznika pasm | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | usterka lub za niskie napięcie polaryzacji | SP5; CTR |
| CAT CONNECTION FAULT | usterka połączenia CAT | sprawdź kabel CAT i ustawienia CAT wzmacniacza i radia |
| COVER INTERLOCK OPEN | otwarty wyłącznik bezpieczeństwa pokrywy | sprawdź pokrywę; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF obecne w niewłaściwym momencie | moc indukowana z pobliskiego nadajnika? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | częstotliwość wysterowania poza zakresem | sprawdź częstotliwość radia; SP5 |
| DRIVE POWER TOO HIGH | wysterowanie za duże | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | za duży prąd siatki ekranującej / anody | RPA |
| FREQUENCY VIOLATION | niedozwolona częstotliwość | potrzebne odblokowanie tego pasma przez sprzedawcę (licencja) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | za gorące powietrze wylotowe przedniej / tylnej lampy | wloty powietrza (z tyłu) i wylot (nad lampami) wolne; RPA |
| G1: EXCESSIVE GRID CURRENT | za duży prąd siatki sterującej | RPA |
| G2: CURRENT TOO HIGH | za duży prąd siatki ekranującej | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | usterka obwodu siatki ekranującej | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | napięcie siatki ekranującej za wysokie / za niskie | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | prąd / napięcie żarzenia poza granicami | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | żarzenie włączone przed rozpoczęciem odliczania | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | wysokie napięcie za wysokie / za niskie | RETE |
| HV TOO LOW AT POWER ON | za niskie wysokie napięcie przy włączeniu | sprawdź podłączenie transformatora (instrukcja ACOM, p. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | prąd siatki ekranującej / sterującej / anody obecny, gdy powinien być zerowy | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | przekaźnik wejściowy zamknięty, gdy powinien być otwarty | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | usterka kondensatora LOAD / TUNE | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | utrata zapisanych danych: sprawdź baterię | instrukcja ACOM, p. 8.2 |
| LOW BATTERY DATA IS IN DANGER | słaba bateria, dane zagrożone | instrukcja ACOM, p. 8.2 |
| LOW AIRFLOW | za mały przepływ powietrza | wloty powietrza wolne; RPA |
| LOW GAIN | małe wzmocnienie | RPA; sprawdź kabel między wyjściem radia a wejściem wzmacniacza |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | konflikt mikroprocesora / usterka QSK | SP5 (dla QSK także CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | napięcie silników za wysokie / za niskie | RETE (za niskie: sprawdź też transformator) |
| REFLECTED POWER TOO HIGH | za duża moc odbita | sprawdź kabel, przełącznik, antenę i uziemienie; dostrój antenę na minimalny SWR lub użyj tunera; spróbuj innej anteny; RF indukowane z pobliskiego nadajnika? |
| REMOVE AND REDUCE DRIVE POWER | zdejmij i zmniejsz wysterowanie | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF na anodzie / na siatce, gdy powinno być zero | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | napięcie ekranu obecne przed końcem odliczania | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | zasilanie wewnętrzne poza granicami | RETE |

Skróty: **SP5** = wyłącz wzmacniacz na 5 minut i spróbuj ponownie; **RPA** = zmniejsz wysterowanie z radia i wykonaj AUTO TUNE; **RETE** = sprawdź napięcie sieci i czy odpowiada przełącznikowi napięcia; **CTR** = sprawdź kabel sterujący od radia do wejścia KEY-IN.


### Rotory

Od jednego do czterech rotorów, w **Ustawienia › Rotory antenowe…**. Rotor skonfigurowany w poprzednich wersjach sam staje się rotorem 1. Bez rotorów okno główne pozostaje takie jak wcześniej.

| Typ | Połączenie |
|---|---|
| YA-ROT na tym PC | polecenia UDP na porcie 12000 i zwrotna pozycja na 12001 (w YA-ROT musi być włączony nasłuch «PstRotator») |
| YA-ROT serwer w sieci | protokół rotctld: port 4533 dla pierwszego rotora, 4534 dla drugiego… |
| Stacja zdalna (IP-TRX-CTRL) | rotor 1–4 serwera albo wszystkie razem, przez to samo połączenie co radio (serwer 0.6.5 lub nowszy) |
| Hamlib | model rotora w Hamlib i port |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | port szeregowy |
| PstRotator | polecenia UDP (domyślnie 127.0.0.1:12000) |
| Format N1MM | UDP, port 12040 |

**Dla każdego rotora**: nazwa, kolor (wskazówka i wiązka na mapie), **obsługiwane pasma** (nic nie zaznaczono = wszystkie), szerokość wiązki, antena dwukierunkowa, korekta odczytu, **przesunięcie** przy wspólnym obracaniu (180 = antena zamontowana tyłem), elewacja (jeśli rotor ją ma). **Rampa** sprawia, że rotor rusza i zatrzymuje się łagodnie: 50% prędkości, potem 75%, potem 100%, a przed dojazdem odwrotnie, z dowolnie ustawianymi sekundami każdego odcinka. Działa z Yaesu GS-232B i z rotctld (YA-ROT server): inne sterowniki nie mają polecenia prędkości. Wiązka służy do mapy, do ostrzeżenia «fuori dal fascio» (poza wiązką) i do obrotu automatycznego; od 50 MHz w górę, przy otwartym module VHF, obowiązuje szerokość dla pasma wpisana w module.

**Panel.** Jeden wiersz pod paskiem radia: po lewej sterowany rotor (**Wszystkie** = rotory używanego pasma; po zmianie pasma wraca się na Wszystkie i żadna antena się nie rusza), stopnie do wpisania ręcznie (z elewacją: `120/35`), **±°** (kroki o 1, 2, 5 i 10 stopni w obie strony: kolejne kliknięcia się sumują), **→ DX**, **LP** (długa droga), **⟲** i **⟳** (swobodny obrót) i **STOP**; dalej pole dla każdego rotora z różą, pozycją, celem i, jeśli jest ich więcej niż jeden, własnymi **→ DX** i **STOP**. Jeśli żaden rotor nie obsługuje używanego pasma, panel o tym mówi. Wyłącza się go w zakładce **Opcje**. Przy **swobodnym obrocie** antena obraca się w tę stronę, dopóki nie naciśniesz STOP, lub do końca zakresu albo do krawędzi sektora zabronionego; potrzebny jest rotor, który podaje swoje położenie. Od 50 MHz w górę obok STOP pojawia się ostrzeżenie, gdy wpisana stacja jest poza wiązką, albo kierunek zalecany przez moduł VHF: **Obróć** kieruje tam antenę. Gdy w opcjach włączony jest **Silny wiatr** (domyślnie wyłączony), program co kwadrans odczytuje wiatr z Open-Meteo i powyżej progu proponuje ustawić antenę wzdłuż wiatru; sam jej nie rusza. Jeśli obchód nasłuchu z modułu VHF zatrzyma się, bo obróciłeś antenę w inny sposób, pojawia się **Obchód wstrzymany** z przyciskami **Wznów** i **Wróć na …°**: antena rusza się tylko po kliknięciu.

| Klawisz | Działanie |
|---|---|
| Alt+L / Alt+Shift+L | obraca rotory pasma w stronę stacji z pola znaku / długa droga |
| Ctrl+Shift+B | **zatrzymuje wszystkie rotory** |

Po **STOP** program pisze «fermo» (zatrzymany) dopiero, gdy widzi, że antena stoi. Jeśli STOP nie dociera, powtarza go przez dwie minuty i o tym mówi; jeśli antena nadal się obraca po trzech STOP, odłącz zasilanie sterownika. EasyComm I nie ma polecenia STOP.

**Sektory zabronione.** Wpisuje się je po jednym w wierszu, w stopniach i zgodnie z ruchem wskazówek zegara, z nazwą, jeśli chcesz: `120-150 tetto del vicino`. Drugi zakres w tym samym wierszu albo nazwa zawierająca dwie liczby połączone łącznikiem (`casa 12-14`) zostaje odrzucona. Poprzedni zapis, bez nazw i ze średnikiem (`300-20; 90-110`), nadal jest dobry. Widać je na czerwono na różach i na mapie (wyłącza się to w zakładce **Opcje**), a obchód nasłuchu pomija przystanki, które w nie wpadają. Rotor tam nie wjeżdża, a jeśli jest sterowany bezpośrednio, wybiera drogę, która przez nie nie przechodzi; jeśli takiej nie ma, nie rusza się, a program mówi, który sektor na to nie pozwala. Przy YA-ROT, PstRotator, formacie N1MM i serwerze zdalnym sprawdzany jest tylko cel, bo o drodze decydują one same.

**Bezpieczeństwo.** Jeśli rotor dostał polecenie, ale pozycja nie zmienia się przez 10 sekund, albo obraca się dłużej niż 120 sekund, program zatrzymuje go i ostrzega (**Zablokowany rotor** i **Najdłuższy obrót**, 0 = kontrola wyłączona). Potrzebny jest rotor, który podaje swoją pozycję.

Po zatrzymaniu ze względów bezpieczeństwa obrót automatyczny, Księżyc i obchód nasłuchu nie ruszają już tym rotorem, dopóki za pierwszym razem nie obrócisz go sam ręcznie; samo STOP nie wystarcza. Program o tym przypomina: «Rotore …: fermato per sicurezza. Prova prima a girarlo a mano» (Rotor …: zatrzymany ze względów bezpieczeństwa. Najpierw spróbuj obrócić go ręcznie).

Jeśli rotor w ogóle nie rusza, polecenie mogło zaginąć: zanim program zatrzyma rotor, powtarza je dwa razy, z ostrzeżeniem. Całkowity czas do zatrzymania pozostaje taki sam.

> ℹ Ważne: STOP i kontrole programu nie zastępują wyłączników krańcowych rotora.

**Obrót automatyczny** (zakładka **Opcje**): wybiera się go osobno dla KF, dla 50 i 70 MHz oraz od 144 MHz w górę, spośród **nigdy**, **tylko gdy poza wiązką** i **zawsze**. Na KF domyślnie jest **nigdy**, a kto miał go wcześniej włączony, znajdzie go od 50 MHz w górę. Gdy lokator stacji z pola znaku jest znany (wpisany, z call history lub z czatu KST), po 1,2 sekundy bez pisania rotor obraca się w jej stronę; nie rusza się przy różnicach poniżej 3°. Gdy wołasz CQ (RUN), nigdy nie obraca się sam, na żadnym paśmie: pojawia się «fuori dal fascio» (poza wiązką) z przyciskiem **Obróć** (na KF tylko wtedy, gdy dla tego pasma włączony jest obrót automatyczny). Podczas nadawania, także z PTT wciśniętym ręcznie, nie rusza. Po STOP albo ręcznym poleceniu (stopnie, **→ DX**, swobodny obrót) antena nie rusza już sama do tej stacji, nawet jeśli poprawisz jej znak: panel pisze «… è a 45°: fuori dal fascio» (… jest na 45°: poza wiązką) z przyciskiem **Obróć**, a obrót automatyczny wraca przy następnej stacji. Nie rusza także dla stacji przywróconej z QSO «Da finire» (Do dokończenia). Od 50 MHz w górę bez lokatora kierunek pozostaje nieznany. W zawodach przez Księżyc nigdy nie obraca się sam: tam jest przycisk **Księżyc** w panelu rotorów. Po jednym kliknięciu antena śledzi Księżyc w azymucie i, jeśli rotor ją ma, w elewacji, przesuwając się co 2° (krok i minimalna elewacja są w opcjach); jeśli Księżyc jest nisko, czeka, aż się wzniesie. STOP lub dowolne inne polecenie dla rotora wyłącza śledzenie. Przycisk pojawia się w zawodach z EME lub MOON w nazwie, takich jak ARRL EME.

**Zakres i overlap.** Początek i koniec zakresu to domyślnie 0 i 360°. Niektóre rotory obracają się ponad pełny obrót, do 450° (np. Yaesu G-450/G-800/G-1000 z GS-232, wiele SPID): gdy **Koniec zakresu** przekracza 360, program wybiera **najkrótszą drogę** od bieżącej pozycji. Jeśli antena jest na 400° (czyli 40° w overlapie), a prosisz o 30°, rotor idzie na 390° zamiast cofać się o 370°; z 350° w stronę 10° przechodzi przez północ i staje na 370°. Dotyczy GS-232, SPID, EasyComm i Hamlib (sprawdź, czy model przyjmuje więcej niż 359°). **Przez północ (ogranicznik na południu)** jest dla rotorów, które przechodzą przez północ; ich overlap leży na południu i wpisuje się go w **Overlap na południu** (SPID, EasyComm i Hamlib; GS-232 nie). Kontrola ustawień krok po kroku pyta o ograniczniki, overlap i sektory każdego rotora i ma przycisk **Próba: obróć o 10°**, który działa tylko po kliknięciu. YA-ROT, PstRotator i serwer zdalny same obsługują zakres.

### SO2R: urządzenie OTRSP

YA-CONTEST steruje przełącznikami SO2R protokołem **OTRSP** (Open Two Radio Switching Protocol K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI i podobne. Ustawia się w **Impostazioni › Radio, keyer e audio › SO2R** (Ustawienia › Radio, keyer i audio › SO2R).

| Pole | Domyślnie | Co robi |
|---|---|---|
| Dispositivo (urządzenie) | brak | OTRSP |
| Porta COM del dispositivo (port COM urządzenia) | | port szeregowy (także wirtualny) przełącznika |
| Velocità (prędkość) | 9600 | 9600 8N1 zgodnie z protokołem |
| Cuffie (słuchawki) | tylko radio z fokusem | mono (RX1/RX2), stereo z radiem 1 po lewej (RX1S/RX2S), stereo odwrócone (RX1R/RX2R) |
| Banda al dispositivo (pasmo do urządzenia) | wyłączone | przy każdej zmianie pasma wysyła BAND1 i AUX1 z kodem BCD Yaesu (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), dla wyjść pomocniczych używanych jako dekoder pasma |

Co robi program:

- Przy starcie pyta o nazwę i firmware (**?NAME**, **?FW**) i pokazuje je na pasku; niektóre urządzenia nie odpowiadają, a polecenia i tak wychodzą. Potem wysyła **TX1** i wybór słuchawek dla radia z fokusem.
- **Przed każdym nadawaniem** programu (CW, RTTY, głos, TUNE) przenosi fokus nadawania na radio, które nadaje (TX1/TX2), i czeka 20 ms na przekaźniki. **Nigdy podczas nadawania**: polecenie jest odrzucane.
- Słuchawki podążają za radiem z fokusem, w wybranym trybie. Jeśli urządzenie nie umie stereo albo odwróconego, używa tego, co umie (reguła protokołu).
- Jeśli urządzenie prosi o przerwanie nadawania (zdarzenie **$AB**, np. bo zmieniłeś radio na jego panelu podczas PTT), program je przerywa.
- PTT i CW mogą iść liniami RTS (PTT) i DTR (CW) tego samego portu: wybierz ten port dla PTT (rts) i dla CW (dtr) w zakładce **Trasmissione** (Nadawanie).

**Prova manuale** (Test ręczny): przycisk **Prova manuale…** otwiera panel z TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, wyjściem AUX1 i zapytaniami «?» (ping), ?NAME, ?FW, ?TX i ?RX. Poniżej jest dziennik tego, co przechodzi przez port. Używa już włączonego urządzenia albo otwiera port wybrany w oknie.

> ⚠ Ostrzeżenie: Dziś YA-CONTEST steruje **tylko jednym radiem**: fokus jest zawsze na radiu 1, a radio 2 można sprawdzić tylko z panelu ręcznego. Do pełnego SO2R brakuje drugiego radia (CAT), drugiej linii wprowadzania, klawiszy do zamiany fokusu i stereo (jak Ctrl+Alt w DXLog) i naprzemiennego CQ na dwóch radiach. Protokół sprawdzono z symulowanym urządzeniem, nie z prawdziwym przełącznikiem.

## 11. Klaster i spoty

W **Impostazioni › Rete…** (Ustawienia › Sieć…), sekcja **Cluster / RBN / skimmer**, wybierz węzeł z listy: 58 publicznych węzłów ze skimmerami CW/RTTY (plik `data/clusters.csv`), najpierw serwery RBN, potem węzły włoskie, europejskie i reszta świata. Obok nazwy jest typ skimmera. Albo wybierz jeden z dwóch **indirizzi tuoi** (twoich adresów, host:port). Z **Connetti all'avvio** (Połącz przy uruchomieniu) program łączy się z twoim znakiem; domyślnie wyłączone. Jeśli klaster przez 15 minut nic nie przysyła, program sam łączy się ponownie i mówi o tym na dolnym pasku.

| Aktywność | Zalecany węzeł |
|---|---|
| Zawody CW | bliski węzeł ze skimmerem CW |
| Zawody RTTY | `telnet.reversebeacon.net:7000` lub klaster z włączonym RTTY (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

W zawodach strumień RBN to setki spotów na minutę: lepiej użyć bliskiego węzła z filtrami po stronie serwera. Polecenia filtrów są w `docs/CLUSTER.md`.

### Bandmapa

Panel **Bandmap e cluster** (Mapa pasma i klaster) pokazuje spoty z bieżącego pasma na ich częstotliwości, bez ograniczenia liczby (spot znika dopiero, gdy wygaśnie, domyślnie po 30 minutach), na pionowej linijce jak w QARTest:

- **linijka po lewej** z częstotliwościami; **kliknięcie linijki**: radio przechodzi na tę częstotliwość (podpowiedź pod myszą mówi dokąd);
- **pomarańczowa linia**: częstotliwość radia; mapa pasma podąża za nią;
- **znacznik «CQ»** z przerywaną linią (tylko KF): tam, gdzie wołałeś; kliknięcie wraca tam w trybie RUN, jak Ctrl+Q;
- **blady znacznik «non chiamata»** (niewywołana): stacja wpisana w S&P i zostawiona, zanim ją zawołałeś (rozdział 5). Nie trafia do klastra;
- **kółko myszy**: przewija pasmo; **Ctrl + kółko** lub przyciski **+ / −** w tytule: powiększenie (wybór jest zapamiętywany);
- bliskie etykiety nie nachodzą na siebie: schodzą o wiersz niżej, z kreską wskazującą prawdziwą częstotliwość;
- we wszystkich układach automatycznych mapa pasma jest pierwszą kolumną po lewej;
- **Ctrl+A**: pokazuje lub ukrywa mapę pasma (w dużym układzie kolumna się zamyka, a log się poszerza);
- w **Impostazioni › Rete…** (Ustawienia › Sieć…), sekcja **Band map**: **kolejność** (częstotliwości rosnące lub malejące od góry do dołu) i **wolne miejsca**: jeśli pole jest zaznaczone, części pasma oddalone od każdego spotu o co najmniej 500 Hz (CW, RTTY, cyfrowe) lub 3,5 kHz (SSB, AM, FM) są barwione wybranym kolorem (domyślnie przezroczysta zieleń, #3338B000); obie wartości zmienia się tam. Są liczone wyłącznie z odebranych spotów: miejsce bez spotów nie musi być wolne w eterze. Na VHF i UHF pomijane są segmenty beaconów, to, co leży poza pasmem (146 MHz na 2 m), i, w fonii, dolna część dla CW i EME (poniżej 144,150). Od 50 MHz w górę, w fonii, odległość zależy od siły widocznej w widmie: 3 kHz od słabych głosów, do 10 kHz od bardzo silnych. Jeśli automatyczne CQ rusza blisko częstotliwości wywoławczej (np. 144,300), pojawia się ostrzeżenie, ale CQ i tak wychodzi. W tej samej sekcji wybierasz, **jak długo zostają spoty**, od 5 do 240 minut: jeden czas dla wpisanych przez ludzi (klaster i czat) i jeden dla automatycznych (RBN i skimmer), domyślnie 30 i 30. Ten sam czas obowiązuje w panadapterze. Jeśli z RBN band map jest zbyt zapełniona, zmniejsz ten drugi;

- kolory jak w N1MM: na zielono ci, którzy są warci co najmniej dwóch różnych mnożników, na czerwono ci, którzy są warci jednego, na błękitno nowe, na szaro i przekreślone duplikaty; na przygaszony szary (nieprzekreślone) stacje, z którymi regulamin nie pozwala ci pracować (ARRL DX z Włoch: wszyscy spoza W/VE). Pozostają widoczne, liczą się jako zajęte częstotliwości w wolnych miejscach do CQ, a Ctrl+Góra/Dół je pomija; stan jest przeliczany względem logu przy każdej zmianie, według pasma i emisji; Mnożniki są wyróżnione: znak na pełnym zielonym lub czerwonym tle.
- **komentarz spotu się liczy**: program odczytuje z niego wartości wymiany potrzebne w otwartych zawodach i na ich podstawie ocenia, czy spot jest mnożnikiem. Rozpoznaje numery IOTA («IOTA EU-123», «EU123», «EU-123 Isle of X»), lokatory («JN61FW»; przy dwóch lokatorach w postaci «IO91<ES>JN70» liczy się drugi, stacji spotowanej), strefy CQ («Z14», «zone 14», «CQZ 14») i ITU («ITU 28»), kody z list zawodów (prowincje, stany USA, prowincje VE, sekcje…), gdy w komentarzu jest tylko jeden lub występuje słowo kluczowe («PROV NA», «STATE IN», «DOK P03»). Zwykłe słowa podobne do kodów (IN, OR, ME, NA, TO…) liczą się tylko po słowie kluczowym. To, co podał spot, pozostaje znane dla stacji nawet wtedy, gdy później przyjdzie spot bez komentarza (np. z RBN); jeśli komentarz nic nie mówi, obowiązują log, call history, kraj (IOTA) i znane lokatory;
- w zawodach IOTA obok znaku widać odczytany numer; jeśli mnożnik jest już zaliczony na emisji spotu, ale brakuje go na drugiej emisji na tym samym paśmie, pojawia się **→SSB** (lub **→CW**), a po nadejściu spotu krótki komunikat na dole («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Dotyczy to wszystkich zawodów, w których mnożniki liczą się według emisji;
- spoty z pasm spoza zawodów nie są przyjmowane; spoty emisji spoza zawodów nie są pokazywane (emisja to ta zadeklarowana w spocie, a w przeciwnym razie wynika z częstotliwości);
- **jedno miejsce**: dla stacji zostaje tylko ostatni spot na pasmo i emisję; jeśli dwa spoty są w odległości do 1 kHz, liczy się dokładniejsza częstotliwość. Niepewne spoty («forse …», może …) nie mają pełnego tła mnożników;
- **kliknięcie** spotu: QSY, znak w polu i przejście na S&P, jak w N1MM. Radio przyjmuje też **emisję spotu**, jeśli spot ją podaje, jeśli zawody mają tylko jedną emisję albo jeśli częstotliwość leży w jednoznacznym odcinku pasma (20 m: CW do 14070, SSB od 14112; 144, 432 i 1296 MHz: CW poniżej ,150, SSB stamtąd w górę), i tylko wtedy, gdy przewidują ją zawody; w niejednoznacznych odcinkach emisja się nie zmienia;
- **split i RIT** wyłączają się przy przejściu na spot, wpisaniu częstotliwości lub zmianie pasma; przy kręceniu VFO zostają. Jeśli komentarz mówi, gdzie stacja słucha («UP 2», «DN 1», «QSX 14205»), spot to pokazuje, a **drugie kliknięcie tego samego spotu włącza split** na tę częstotliwość. «UP» bez liczby oznacza 1 kHz w CW i emisjach cyfrowych, 5 kHz w fonii;
- **Ctrl+↑ / Ctrl+↓**: poprzedni lub następny spot na paśmie, z pominięciem duplikatów, spotów «forse …» (może …) i tych ukrytych przez filtry;
- **prawy przycisk** na spocie: usunięcie go albo **… è di…** (… jest z…), aby przypisać stacji właściwy kraj (rozdział 5);
- **podczas nadawania** (komunikat CW, RTTY lub głosowy, klawiatura CW, zamknięte PTT albo radio zgłaszające TX, także z PTT mikrofonu lub przełącznika nożnego) kliknięcie spotów i linijki, Ctrl+↑/↓, kliknięcie etykiet i widma panadaptera oraz QSY żądane przez moduł VHF **nie przestrajają radia**: pojawia się tylko komunikat «In trasmissione: QSY bloccato» (Trwa nadawanie: QSY zablokowane). Dzięki temu nieuważne kliknięcie nie zmienia częstotliwości (ani pasma wzmacniacza lub dekodera pasma), gdy wychodzi RF. Zatrzymują się także obchód nasłuchu i obrót automatyczny. Jeśli według programu radio ciągle nadaje, wyłącz **Trasmissione letta dalla radio** (Nadawanie odczytane z radia; rozdział 15).

**Filtry.** Przycisk **Filtri** (Filtry) w tytule band mapy otwiera menu; wybory są pamiętane między uruchomieniami i dotyczą też etykiet panadaptera (i panadaptera modułu VHF) oraz Ctrl+↑/↓:

- **Pokazuj zrobione stacje na ich częstotliwości**: stacje zrobione w S&P zostają na band map tam, gdzie je zrobiono, przez czas wybrany w **Trzymaj zrobione stacje przez** (domyślnie 1 godzina). Jeśli spot z klastra podaje je gdzie indziej, od razu się przesuwają. QSO zrobione w Run nie są zaznaczane: tam częstotliwość jest twoja;
- **Oznaczaj głosy widziane na panadapterze (SSB?)**: zobacz panadapter;
- **Głosy tam, gdzie jest stacja już zrobiona: na szaro («może…») i pomijane przez Ctrl+↑/↓**: domyślnie włączone;
- **Odrzucaj spoty FT8 i FT4**: domyślnie włączone, usuwa spoty, które skimmery FT8 niektórych klastrów wysyłają dziesiątkami na tej samej częstotliwości. Rozpoznaje się je po emisji, komentarzu lub częstotliwości. Nie dotyczy, gdy pracujesz FT8 lub FT4 albo w zawodach wyłącznie cyfrowych;
- **Nascondi i doppi** (Ukryj duplikaty);
- **Nascondi i già collegati (banda e modo)** (Ukryj już zaliczone (pasmo i emisja)): także stacje, które regulamin pozwoliłby zaliczyć ponownie;
- **Solo moltiplicatori** (Tylko mnożniki);
- **Ukryj dalsze niż 800 km (od 50 MHz w górę)**: domyślnie wyłączone; kilometry zmienia się w **Impostazioni › Rete…** (Ustawienia › Sieć…). Kto nie ma znanego lokatora, zostaje, tak samo kto napisał do ciebie na czacie lub ma z tobą sked;
- **Jedno miejsce na stację, pasmo i emisję; pomija spoty «może…»**: domyślnie włączone;
- **Przechodząc na spot, ustaw radio w jego emisji (CW, SSB, RTTY)**: domyślnie włączone;
- **Przy zmianie stacji wyłącz split i RIT oraz proponuj split przy spotach «UP»**: domyślnie włączone;
- **Skimmer: także stacje w trakcie QSO**: czy pokazywać też stacje, które skimmer tego komputera słyszy, jak odpowiadają innej, nie wołając CQ. Wybiera się osobno **na KF** (domyślnie wyłączone) i **od 50 MHz w górę** (domyślnie włączone);
- **Punti minimi** (Minimum punktów): tylko spoty warte co najmniej tylu punktów (stacje, których nie można zaliczyć, znikają);
- **źródła**: spoty z klastra, RBN i skimmer klastra, skimmer tego komputera, czat ON4KST (tylko panadapter);
- **Mostra tutto** (Pokaż wszystko) usuwa filtry.
- **Ostrzegaj, gdy ktoś wyśle mój spot**: ostrzeżenie, gdy twój znak pojawi się w klastrze, kiedy wołasz CQ, a zwłaszcza gdy częstotliwość lub znak są błędne. Domyślnie włączone. Jeśli regulamin twojej kategorii zabrania klastra, nie korzystaj z tego.

Przy włączonym filtrze przycisk jest pogrubiony i mówi, ile spotów ukrywa, np. «Filtri (12)». Szare stacje, których nie można zaliczyć, pozostają widoczne, dopóki filtr ich nie usunie. Ukryte spoty **i tak się liczą** jako zajęte częstotliwości w wolnych miejscach na CQ: ukryty duplikat nie sprawi, że pojawi się wolne miejsce tam, gdzie ktoś jest w eterze.

Bez klastra panel wyświetla «Cluster non collegato: Impostazioni › Rete.» (Klaster niepołączony: Ustawienia › Sieć.).

**Wysyłanie spotu.** Makro `{SPOT}` (domyślnie CW F10) wysyła `DX frequenza nominativo` dla znaku z pola. **Alt+F3** robi to samo; przy pustym polu wysyła ostatnie QSO zrobione tutaj, z **jego** częstotliwością, jeśli jest sprzed mniej niż 10 minut. **Ctrl+Alt+F3** spotuje ciebie samego: w zawodach, w których program wie, że to zabronione, najpierw prosi o potwierdzenie (**Manda lo stesso** (Wyślij mimo to) lub **Annulla (Esc)** (Anuluj)); w pozostałych sam sprawdź regulamin.

### Otwarcia pasm (ze spotów)

**Widok › Otwarcia pasm (ze spotów)…** pokazuje dla każdego pasma KF tego stanowiska i kontynentu, ile różnych stacji słyszano z twojego kontynentu w ostatnich 10 minutach, oraz przebieg z ostatnich 3 godzin. Przy co najmniej 5 stacjach pasmo jest wyróżnione: jest otwarte. Kliknięcie pasma przestraja tam radio. Potrzebny jest połączony klaster, najlepiej z RBN.

### Gdzie mnie słyszą (RBN)

**Widok › Gdzie mnie słyszą (RBN)…** pokazuje, które skimmery słyszą twoje CQ: dla każdego pasma tego stanowiska i kontynentu, ile ich było w ostatnich 15 minutach, medianę siły sygnału i przebieg z ostatnich 3 godzin. Niżej jest lista skimmerów, od najmocniejszego. Pomaga wybrać pasmo i antenę albo ocenić, czy warto zmienić częstotliwość. Skimmery słyszą tylko CW i RTTY, a potrzebny jest węzeł klastra, który przesyła spoty RBN.

## 12. Praca wielooperatorska

Kilka kopii YA-CONTEST w sieci współdzieli log, z blokadą nadawania (interlock). Ustawia się to w **Impostazioni › Rete…** (Ustawienia › Sieć…), sekcja **Multi-operatore (più PC in rete)** (Wielu operatorów, kilka komputerów w sieci).

1. Wszystkie stanowiska otwierają te same zawody.
2. Na jednym stanowisku: **Collega più postazioni** (Połącz stanowiska) włączone, **Questa postazione** (To stanowisko) = principale (główne).
3. Na pozostałych: secondaria (pomocnicze), z **Indirizzo della principale** (Adres głównego; np. 192.168.1.10).
4. **Nome della postazione** (Nazwa stanowiska) różna na każdym (np. RUN1, MULT; puste = nazwa komputera). Jeśli dwa komputery mają tę samą nazwę, drugi zostaje odrzucony z komunikatem, by ją zmienić.
5. Ten sam **Porta TCP** (Port TCP; domyślnie 12070). **Parola segreta** (Tajne hasło) tworzy samo stanowisko główne: na pozostałych się go nie wpisuje.
6. **Trasmettitore** (Nadajnik): 1 (run) lub 2 (mult / TX2).

**Wejście komputera do sieci.** Za pierwszym razem stanowisko pomocnicze prosi o wejście: u góry, na obu komputerach, pojawia się ten sam 6-cyfrowy kod. Jeśli się zgadza, na stanowisku głównym naciśnij **Accetta** (Przyjmij). Komputer dostaje hasło i zostaje wśród **PC di fiducia** (Zaufane PC; **Impostazioni › Rete…** (Ustawienia › Sieć…)): następnym razem wchodzi sam. Po **Rifiuta** (Odrzuć) ten komputer nie nalega: **Chiedi di nuovo** (Poproś ponownie) próbuje jeszcze raz.

Jeśli zaufany komputer przedstawi się innym kluczem, sieć się zatrzymuje i pyta: **È lo stesso PC** (To ten sam PC) wybierz tylko wtedy, gdy zainstalowałeś go ponownie albo wgrałeś na niego starszą wersję. **Togli** (Usuń), na stanowisku głównym, usuwa komputer z sieci i zmienia hasło; pozostałe same dostają nowe.

Komputer ze starszą wersją nie umie poprosić o wejście: zaktualizuj go albo przepisz na niego hasło ręcznie (**Mostra** (Pokaż) lub **Copia** (Kopiuj) na stanowisku głównym). Aktualizuj wszystkie komputery razem, nigdy w trakcie zawodów.

QSO i QTC z każdego stanowiska trafiają do logu pozostałych; edycje i usunięcia również. Już wypełniony log jest przesyłany przy pierwszej synchronizacji. Stan połączenia pojawia się na dolnym pasku. Obok logu jest plik `.multiop.json` ze stanem współdzielenia. W zawodach z numerem kolejnym numer **rezerwuje się na stanowisku głównym**, gdy nadajesz wymianę (na fonii, gdy przechodzisz ze znaku do wymiany): to on trafia do logu i, dopóki sieć działa, dwaj operatorzy nigdy nie nadają tego samego. Jeśli QSO się nie uda, numer zostaje luką w serii. Jeśli stanowisko główne nie odpowiada, ostrzeżenie informuje, że używany jest licznik tego komputera.

**Inny log.** Jeśli log stanowiska pomocniczego ma inny znak (nawet jeśli jest pusty) albo QSO oddalone o więcej niż 3 godziny od tych w sieci, żadne QSO nie są wymieniane, dopóki nie wybierzesz: **Log nuovo vuoto** (Nowy pusty log; wypełnia się QSO z sieci, a obecny zostaje w archiwum), **Unisci** (Scal; dwa logi stają się jednym, dla wszystkich) lub **Annulla** (Anuluj; stanowisko pozostaje odłączone, a **Collega** (Połącz) na pasku u góry próbuje ponownie). Log próbny zrobiony tuż przed zawodami może wyglądać na ten sam: sprawdź sam.

**Czas komputerów.** Jeśli zegar któregoś stanowiska i zegar stanowiska głównego różnią się o więcej niż 2 sekundy, pojawia się ostrzeżenie. Zegary nie są zmieniane: zsynchronizuj je w systemie operacyjnym.

**CLEARLOG i usuwanie.** W sieci log jest jeden. **CLEARLOG** można wydać tylko ze stanowiska głównego i opróżnia on log wszystkich, po zrobieniu jego kopii (rozdział 16). Także QSO usunięte klawiszem Del znika ze wszystkich stanowisk: jeśli zrobiło je inne stanowisko, pytanie mówi, które.

### Stanowiska w sieci i wiadomości (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (Widok › Stanowiska w sieci i wiadomości…) (**Alt+J** lub **Alt+I**, które je także zamykają) otwiera okno pokazujące, co robi każde stanowisko: operator, pasmo, częstotliwość, emisja, RUN lub S&P, zrobione QSO, ostatnie QSO i pasma, których może używać (kolumna **Sue bande** (Jego pasma)). Twój wiersz jest wyróżniony; żółta kropka oznacza tego, kto nadaje. Jeśli inne stanowisko wybrało pasma, które są też twoje, mówi o tym pasek u góry: **Va bene così** (Może tak być) go usuwa. Niczego nie blokuje.

- **Wiadomości.** Napisz na dole i naciśnij **Enter**: kursor wraca do znaku. **Alt+G** od razu przenosi do pisania. W **A:** (Do:) wybierz **tutti** (wszystkie) albo tylko jedno stanowisko, także kliknięciem jego wiersza. Gwiazdka oznacza wiadomości napisane tylko do ciebie.
- **Passa nominativo** (Przekaż znak) wysyła do wybranego stanowiska znak z pola, częstotliwość i emisję. Kto go dostaje, ma przycisk **Vai a …** (Idź na …) i spot na swojej band map.
- Gdy przychodzi wiadomość, okno pojawia się samo, a kursor zostaje w znaku. Jeśli odznaczysz **Compare da sola quando arriva un messaggio** (Pojawia się samo, gdy przychodzi wiadomość), przy zamkniętym oknie wiadomość widać na dolnym pasku.

Wiadomości zostają, dopóki program jest otwarty.

### Gdy stanowisko główne przestaje działać

Jeśli stanowisko główne odpowiada, ale nie wpuszcza komputera, pasek pokazuje «Non collegato» (Brak połączenia) i powód: tajne hasło, zegar, nazwa już używana, inne zawody. W takim przypadku **Diventa principale** (Zostań głównym) się nie pojawia: byłyby dwa stanowiska główne.

Po 5 sekundach bez odpowiedzi na stanowiskach pomocniczych pojawia się u góry pasek «Rete caduta dalle …» (Sieć przerwana od …). Każdy dalej zapisuje na swoim komputerze.

1. Na **tylko jednym komputerze** naciśnij **Diventa principale** (Zostań głównym) i potwierdź: od tej chwili to on przydziela numery kolejne i zgody na nadawanie.
2. Pozostałe stanowiska w tej samej sieci lokalnej same się z nim łączą, a QSO się scalają, bez powtórzeń. Przy VPN albo gdy zapora blokuje ogłoszenia (UDP, ten sam numer co port TCP), zmień ręcznie **Indirizzo della principale** (Adres głównego) w **Impostazioni › Rete…** (Ustawienia › Sieć…).
3. Gdy wraca dawne stanowisko główne, pyta, co zrobić: **Diventa secondaria** (Zmień na pomocnicze) lub **Resta principale** (Pozostań głównym).

Numery kolejne nadane przez dwa stanowiska, gdy sieć była przerwana, są sygnalizowane (**Vedi** (Pokaż) pokazuje listę), ale nigdy zmieniane: korespondenci odebrali właśnie te. Pasek przerwanej sieci wyłącza się w **Impostazioni › Rete… › Rete caduta** (Ustawienia › Sieć… › Przerwana sieć).

### Reguły nadawania

Gdy **Regole di trasmissione** (Reguły nadawania) ustawiono na «Automatica (dal contest e dalla categoria)» (automatycznie, według zawodów i kategorii), reguły pochodzą z regulaminu otwartych zawodów i z kategorii (rozdział 4):

| Kategoria | Zawody | Reguły |
|---|---|---|
| single-op | wszystkie | jeden sygnał naraz; zmiany pasma tylko wtedy, gdy kategoria je ogranicza (np. EUHFC: 10 zmian pasma i emisji na godzinę) |
| MULTI-OP, LIMITED lub UNLIMITED | wszystkie | jeden sygnał na pasmo |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | dwa sygnały na różnych pasmach, najwyżej 8 zmian pasma na godzinę na nadajnik |
| MULTI-OP, TWO | ARRL DX | jak wyżej, z 6 zmianami na godzinę |
| MULTI-OP, TWO | IARU HF | dwa sygnały na różnych pasmach |
| MULTI-OP, ONE | CQ WW CW i SSB, All Asian, ARI DX, Russian DX, SAC | run plus stacja mnożnikowa na innym paśmie, tylko nowe mnożniki; 10 minut na pasmo |
| MULTI-OP, ONE | CQ WW RTTY | run plus stacja mnożnikowa na innym paśmie, tylko nowe mnożniki; najwyżej 8 zmian pasma na godzinę na nadajnik |
| MULTI-OP | WAE | run plus stacje mnożnikowe na innych pasmach, tylko nowe mnożniki; 10 minut na pasmo tylko dla run |
| MULTI-OP, ONE | CQ WPX, ARRL DX | jeden sygnał naraz, najwyżej 10 zmian pasma na godzinę |
| MULTI-OP, ONE | IARU HF | jeden sygnał naraz, 10 minut na pasmo |
| MULTI-OP, ONE | WW Digi | jeden sygnał naraz, najwyżej 8 zmian pasma na godzinę |
| MULTI-OP, ONE | ARRL 10 m | jeden sygnał naraz |

Pozostałe zawody kierują się swoją definicją. Okno pokazuje, która reguła obowiązuje dla otwartych zawodów. Pozostałe pozycje listy wymuszają konkretny regulamin.

Przed każdym nadawaniem (makro, głos, TUNE, klawiatura CW) stanowisko prosi o zgodę; jeśli reguły na to nie pozwalają, nadawanie nie startuje, a dolny pasek mówi dlaczego. Stacja mnożnikowa nadaje tylko wtedy, gdy bieżący znak jest nowym mnożnikiem, tam gdzie wymaga tego reguła.

**TX ZABRONIONE.** Gdy reguła nie pozwala nadawać, nad logiem miga czerwone pole z żółtym napisem **TX VIETATO** (TX ZABRONIONE), przyczyną i czasem, który pozostał: «20 m libera alle 18:32 · mancano 4:10» (20 m wolne o 18:32 · pozostało 4:10), «cambi finiti: libera alle …» (limit zmian wyczerpany: wolno o …), «stazione mult: solo nuovi moltiplicatori» (stacja mult: tylko nowe mnożniki), «è la banda della run» (to pasmo stacji run), albo które stanowisko nadaje. CW, RTTY, emisje cyfrowe, komunikaty głosowe i TUNE są zablokowane, także przy zerwanej sieci; **mikrofon nie**: w fonii decydujesz sam. QSO zrobione, gdy reguła tego zabraniała, zostaje w logu i trafia do QSO do sprawdzenia (rozdział 5). Pole wyłącza się w **Impostazioni › Rete… › TX VIETATO** (Ustawienia › Sieć… › TX ZABRONIONE); blokada zostaje.

**Jeden operator, dwa komputery i dwa radia.** Komunikat QSO zatrzymuje CQ drugiego radia, także automatyczne; aby je wznowić, naciśnij F1. Jeśli drugie radio właśnie wysyła komunikat QSO, twój czeka i wychodzi sam, gdy tamten się skończy, najwyżej przez 30 sekund; **Esc** go usuwa. Tutaj sygnał drugiego radia nie wywołuje **TX VIETATO** (TX ZABRONIONE).

**Kilku operatorów na tym samym paśmie.** QSO ma pierwszeństwo przed CQ. Jeśli inne stanowisko jest w trakcie QSO, twoje automatyczne CQ się zatrzymuje, wiersz transmisji mówi, na kogo się czeka («CQ: aspetto, POSTO2 è in QSO con DL1ABC» (CQ: czekam, POSTO2 ma QSO z DL1ABC)), a potem samo rusza dalej. QSO drugiego stanowiska liczy się, dopóki ma ono znak w polu, i przez 45 sekund od jego ostatniej transmisji. F1 naciśnięte ręcznie, bez automatycznego CQ, wychodzi od razu. Wyłącza się to w **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Ustawienia › Sieć… › Automatyczne CQ i QSO innych).

**Kto zrobił QSO.** Wpisz **RUN** lub **MULT** w polu znaku, aby określić, czy ten komputer jest nadajnikiem 1 czy 2. Także przy jednym komputerze dotyczy to następnych QSO, jeśli kategoria ma dwa sygnały. Numer trafia do ostatniej kolumny Cabrillo i poprawia się go w **Modifica QSO** (Edycja QSO).

> ⚠ Ostrzeżenie: Reguły pochodzą z definicji zawodów, a regulaminy zmieniają się z roku na rok: sprawdź je przed zawodami. Pracę wielooperatorską sprawdzono tylko w testach symulowanych, nie z dwoma prawdziwymi komputerami w sieci: zrób próbę przed zawodami.

### IAC w grupie: kilku operatorów, każdy z własnym znakiem

W IAC każdego znaku używa tylko jego właściciel. Grupa może pracować z jednym logiem, z tego samego komputera lub z kilku komputerów w sieci: każdy operator ma własne duplikaty, własne bonusy, własne punkty i własne pliki EDI. Ze znakiem sekcji (IQ) log pozostaje jeden, z operatorami wpisanymi w polu operatorów.

**Operatorzy.** W **Impostazioni › Operatori, ognuno col suo nominativo…** (Ustawienia › Operatorzy, każdy z własnym znakiem…) naciśnij **Aggiungi un operatore** (Dodaj operatora) i wpisz znak, lokator, waty, imię, e-mail, PClub (kod sekcji ARI, 3 znaki) oraz, jeśli trzeba, podkategorię. Puste lokator i waty są takie jak u właściciela logu. Na górze są zasady, które trzeba znać przed rozpoczęciem. Jeśli poprawisz znak, także znak właściciela, zmienia się on w już zrobionych QSO i we wpisach do dokończenia, tutaj i na pozostałych połączonych stanowiskach; kto tam pracuje pod tym znakiem, dostaje właściwy. Nowy log rozpoczyna właściciel.

**Zmiana operatora.** Kliknij znak obok **Operatore:** (Operator:), pod polami, i wybierz, kto teraz pracuje; albo wpisz **OPON** i naciśnij Enter. Od tej chwili znak, lokator i moc są jego w komunikatach, w QSO i w wyniku. W logu kolumna **Operatore** (Operator) mówi, czyje jest każde QSO. Po ponownym otwarciu logu zaczyna się od tego, kto ostatnio pracował.

**Kilka komputerów w sieci.** Każde QSO pozostaje tego, kto je zrobił. Ale **dane operatorów nie przechodzą przez sieć**: znak, lokator i resztę trzeba wpisać na każdym komputerze. Przechodzi tylko poprawka znaku, do komputerów połączonych w danej chwili: na komputerze, który był odłączony, popraw go także tam. Jeśli przyjdzie QSO operatora, którego tam nie ma, w wierszu **Operatore** (Operator) pojawia się **⚠ NOMINATIVO: da completare** (ZNAK: do uzupełnienia): kliknij, sprawdź znak i lokator, potem **OK**. Jego QSO nie liczą się innym; dopóki lokator jest pusty, kilometry liczy się od lokatora właściciela. Jeśli zamiast znaku jest «?», wpisz, kto zrobił te QSO.

**Kopiowanie z poprzedniego logu (Copia dal log precedente).** Przygotowuje listę, **nie zapisuje QSO**: regulamin wymaga, by każdy operator naprawdę zrobił swoje.

- Lista pokazuje stacje zrobione przez poprzedniego operatora albo innego, którego wybierzesz, na tym paśmie i w tej turze.
- Kliknięcie stacji albo **Alt+D** dla pierwszej wstawia do pól znak i lokator, do potwierdzenia. Częstotliwość się nie zmienia i nic nie jest nadawane.
- Zawołaj stację i zrób QSO: trafia do logu klawiszem Enter, z własnym raportem i własną godziną. Potem stacja znika z listy.

**Jeden EDI na operatora i na pasmo.** **File › Prepara i log EDI per l'invio…** (Plik › Przygotuj logi EDI do wysłania…) zapisuje je wszystkie naraz; przez **File di:** (Pliki operatora:) wybierasz, czyją kontrolę oglądać. Każdy wysyła swoje. Podkategoria (NEWBIE, PORTATILE) trafia do uwag w pliku. Jeśli zaimportujesz plik EDI, Cabrillo lub ADIF operatora, którego nie ma w logu, wchodzi on do grupy ze swoimi QSO; mówi o tym podsumowanie przed importem. Potem sprawdź jego dane wśród operatorów.

**Co wychodzi i pod jakim znakiem.** QSO wychodzi tylko pod znakiem tego, kto je zrobił. Tam, gdzie serwis przechowuje tylko jeden znak, pozostałe QSO są pomijane, a ostrzeżenie mówi, ile ich jest.

| Wyjście | Wysyłane QSO | Znak |
|---|---|---|
| LoTW oraz QRZ z okna wysyłania | tego, kto teraz pracuje; dla pozostałych zmień operatora i powtórz | kto pracuje, z jego Station Location i jego kluczem QRZ |
| QRZ, podczas pracy | właściciela | właściciel |
| Club Log | tylko jednego operatora | wpisany w **Nominativo del log** (Znak logu); jeśli puste, właściciel |
| QLog, ADIF, CSV, etykiety QSL | wszystkie | każdy swój |
| Drogi wysyłania UDP | wszystkie; jeśli droga ma **nominativo di stazione** (znak stacji), tylko jego | każdy swój |
| Cabrillo i podsumowanie | tego, kto teraz pracuje | kto pracuje |
| EDI | wszystkie, jeden plik na operatora i na pasmo | każdy swój |
| Wynik online | wynik tego, kto teraz pracuje | kto pracuje |
| Kopia do logu stacji | znaku tego logu | znak logu stacji |

> ℹ Uwaga: Ostrzeżenie pojawia się, jeśli twój znak ma /QRP, /P lub /M albo jeśli w grupie pracujesz w CW lub emisją cyfrową: regulamin tego zabrania, program nie blokuje. Nigdy dwaj operatorzy nadający jednocześnie. Wiersz **Operatore** (Operator) wyłącza się przez **Operatori in gruppo** (Operatorzy w grupie; rozdział 15).

## 13. Sieć: Club Log, QRZ, QLog, wynik online, WSJT-X

Wszystko w **Impostazioni › Rete…** (Ustawienia › Sieć…); po OK połączenia startują ponownie.

### Inne programy (UDP)

**Messaggi UDP come N1MM** (Komunikaty UDP jak N1MM) (do 127.0.0.1:12060): RadioInfo i spoty, dla programów takich jak HamContestMap, rotory, statystyki i **sieciowe dekodery pasma**. QSO wychodzą drogami wysyłki. Kilka celów oddziela się spacją, np. `127.0.0.1:12060 192.168.1.255:12060` (drugi to broadcast sieci domowej).

**RadioInfo** wychodzi **od razu** przy każdej zmianie pasma, emisji, nadawania (początek i koniec TX), splitu lub częstotliwości TX, Run/S&P oraz gdy częstotliwość przesunie się o więcej niż próg **RadioInfo subito oltre (Hz)** (RadioInfo od razu powyżej (Hz); domyślnie 1000 Hz; małe przesunięcia się sumują). Gęste zmiany, jak szybko kręcone VFO, są zbierane: najwyżej 5 pakietów na sekundę, a ostatni stan zawsze wychodzi. Bez zmian wychodzi i tak co 10 sekund, jak w N1MM. Pakiet ma pola z dokumentacji N1MM: `Freq` i `TXFreq` w **dziesiątkach Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` i `FocusRadioNr` (dziś 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (operator na zmianie), `FunctionKeyCaption` (ostatnio użyty klawisz F), `RadioName` i `IsConnected` (radio podłączone przez CAT).

**Sieciowe dekodery pasma.** Dekodery pasma czytające RadioInfo z N1MM, takie jak **StationLink 8** i **GhostBD** firmy HRS (Ham Radio Server), przełączają anteny i filtry według `Freq` i `RadioNr`: dodaj do celu adres dekodera pasma (lub broadcast sieci) z portem, na którym słucha, zwykle 12060. W StationLink skala to «Hz per unit = 10». Dzięki natychmiastowemu wysyłaniu dekoder przełącza chwilę po zmianie pasma, a nie do 10 sekund później.

**Vie d'invio dei QSO** (Drogi wysyłki QSO): każde zapisane QSO wychodzi wszystkimi włączonymi drogami, ile tylko chcesz, każda z własnym formatem, adresem i portem (kilka miejsc docelowych rozdzielonych «;»):

| Format | Dla | Uwagi |
|---|---|---|
| N1MM (XML) | HamConnect z HamAward (127.0.0.1:12060), N1MM i programy, które go czytają | także poprawki i usunięcia QSO |
| WSJT-X ADIF | logi stacyjne, które odbierają QSO z WSJT-X (np. Log4OM na 2237), inne instancje logu | jak komunikat «Logged ADIF» z WSJT-X |
| ADIF | logi, które przyjmują QSO w ADIF przez UDP | czysty tekst ADIF |

**nominativo di stazione** (znak stacji) danej drogi zastępuje na niej twój znak: służy do Award na HamAward, który wymaga znaku stacji okolicznościowej. W grupie w IAC droga wysyła natomiast tylko QSO tego znaku (rozdział 12). Domyślnie są dwie drogi: HamConnect/N1MM i log stacyjny na 2237 (wyłączona).

> ⚠ Ostrzeżenie: Nie wysyłaj drogi na ten sam port, na którym YA-CONTEST odbiera z WSJT-X: dwa programy na tym samym komputerze nie mogą nasłuchiwać tego samego portu (poza multicastem). Własne QSO YA-CONTEST, które wracają, i tak są ignorowane.

**WSJT-X / JTDX / MSHV / NBMODES** (domyślnie wyłączone, port 2237): dekodowania pojawiają się w Testo ricevuto (Tekst odebrany), QSO zapisane przez WSJT-X same trafiają do logu («Registrato da …», «Zapisane przez …»), ze zdekodowanym lokatorem, jeśli wymiana go nie zawiera; to samo QSO otrzymane dwukrotnie jest odrzucane. Emisja podąża za WSJT-X tylko wtedy, gdy radio jest w DATA albo nie ma CAT; w CW, SSB i FM zostaje emisja radia. W zawodach bez fonii podąża za nim także w SSB. Bez CAT pasmo podaje WSJT-X: 28,074 MHz to 10 metrów albo 144 MHz, jeśli w **Tabella per banda…** (Tabela pasm…) jest taki transwerter, a zawody są tylko UKF. Jeśli zawody nie dopuszczają tej emisji, QSO nie trafia do logu: zostaje w logu WSJT-X, a komunikat o tym mówi. Jeśli port jest już używany przez inny program (JTAlert, GridTracker, inny logger), użyj **Indirizzo multicast** (Adres multicast) 224.0.0.1, tego samego w WSJT-X (Settings › Reporting › UDP Server): wtedy odbierają wszyscy. Liczą się tylko programy działające na tym komputerze; jeśli twój WSJT-X jest na innym komputerze, włącz **Da un altro PC** (Z innego PC).

### Wynik online

Wynik online publikuje twój zgłoszony wynik na tablicach w czasie rzeczywistym w trakcie zawodów. **Domyślnie jest wyłączony**: YA-CONTEST nic nie wysyła, dopóki sam go nie włączysz.

**Jak go włączyć.** Na dwa sposoby, do wyboru:

- dla jednych zawodów: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Ustawienia › Dane i kategoria tych zawodów… › Wysyłaj wynik) albo **Impostazioni › Rete… › Questo contest** (Ustawienia › Sieć… › Te zawody);
- dla wszystkich zawodów: **Impostazioni › Rete… › Tutti i contest** (Ustawienia › Sieć… › Wszystkie zawody).

Nowe zawody zawsze startują z wyłączonym wysyłaniem, chyba że wybrałeś **Tutti i contest** (Wszystkie zawody).

**Co się wysyła i do kogo.** Co **n minut** (domyślnie 5, od 2 do 60) wychodzi wiadomość XML `<dynamicresults>`, w tym samym formacie co w N1MM, Win-Test, DXLog i QARTest. Zawiera:

- znak, operatorów (tylko znaki) i klub;
- kategorię zawodów: operator, wspomaganie (ASSISTED lub NON-ASSISTED), pasma, moc, emisja, nadajniki, stacja, czas i overlay;
- strefę CQ i ITU, sekcję lub prowincję, prefiks DXCC i lokator;
- dla każdego pasma QSO, punkty i mnożniki; potem sumy i wynik.

Log nie jest wysyłany: żadnych zrobionych znaków, żadnego e-maila, żadnego adresu. Wybierz serwery:

| Serwer | Jak się wysyła | Konto |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST na `https://contestonlinescore.com/post/`, XML w UTF-8, uwierzytelnianie HTTP Basic | Darmowy profil na contestonlinescore.com/profile: **Nominativo COSB** (znak COSB) i **Password COSB** (hasło COSB). Znak główny uwierzytelnia też pozostałe znaki z profilu. |
| **contestscope.com** (ContestScope) | Bez osobnego wysyłania: ContestScope pokazuje wyniki, które docierają do COSB | Zaznaczenie włącza COSB. Konto ContestScope jest potrzebne tylko do widoków osobistych (MY RACE, Cockpit). |
| **contest.run** (Live Score od R4WW) | POST na `http://contest.run`, ten sam XML | Opcjonalne. Bez **utente** (użytkownik) i **password** (hasło) wysyłanie jest anonimowe, a w trakcie zawodów znak jest częściowo ukryty. Z zarejestrowanym użytkownikiem (bezpłatnie, musi się zgadzać ze znakiem w zawodach) wynik jest chroniony. Udokumentowany adres nie jest szyfrowany. |
| **Altri server** (inne serwery) | Po jednym w wierszu, ten sam XML (np. `https://hamscore.com/postxml/`), ze wspólnymi **Utente** (użytkownik) i **Password** (hasło) | Zależnie od serwera. |

Niektóre zawody mają różne nazwy na różnych serwerach i YA-CONTEST sam je dopasowuje. Na przykład zawody sekcji ARI stają się ARI-SEZIONI. IARU R1 VHF staje się VHF-REG-1 w COSB i REG1-50, REG1-145 lub REG1-432-UP w contest.run, zależnie od pasma kategorii.

**Błędy i ponowne próby.** Pasek pokazuje ostrzeżenie tylko wtedy, gdy zmienia się wynik wysyłania. Ostrzeżenia są po włosku: znak lub hasło nieprzyjęte, zawody zamknięte lub nierozpoznane, kategoria odrzucona, serwer nieosiągalny. Bez sieci albo przy chwilowej awarii serwera wysyłanie jest ponawiane po 1, 2, 4… minutach, nigdy częściej niż wybrany interwał. Błędy, które nie znikają same, jak złe hasło czy zamknięte zawody, są ponawiane dopiero w następnym interwale. Liczy się tylko ostatni wynik: niewysłane wyniki pośrednie są odrzucane. **Ultimo invio** (Ostatnie wysłanie) pokazuje wynik, a **Invia ora** (Wyślij teraz) wysyła od razu, z już zapisanymi ustawieniami.

**Kiedy wychodzi.** Wynik wysyła się sam podczas zawodów i do 6 godzin po ich końcu. Jeśli później otworzysz log, aby go poprawić, nic już nie wychodzi; **Invia ora** (Wyślij teraz) wysyła go mimo to, jeden raz. Jeśli program nie zna dat zawodów, wysyła zawsze.

> ℹ Uwaga: W porównaniu z poprzednimi wersjami wysyłanie przeszło na format udokumentowany przez contestonlinescore.com: surowy XML ze znakiem i hasłem. Wcześniej wysyłane było pole formularza bez uwierzytelniania. Jeśli miałeś włączone **Invia il punteggio** (Wysyłaj wynik), wybór zostaje i obowiązuje dla wszystkich zawodów. Przy pierwszym uruchomieniu ostrzeżenie przypomina o wpisaniu znaku i hasła COSB. Jeśli było wyłączone, zostaje wyłączone.

> ⚠ Ostrzeżenie: Niektóre regulaminy ograniczają, na co stacja NON-ASSISTED może patrzeć w trakcie zawodów. ContestScope na przykład ukrywa szczegóły pasm według zgłoszonej kategorii. Sprawdź regulamin zawodów.

### Kopia zapasowa

**Cartella di copia (anche cloud)** (Folder kopii, także w chmurze): na przykład folder OneDrive lub Dropbox albo pendrive. Wpisz go lub wybierz przyciskiem **Sfoglia…** (Przeglądaj…). Log jest kopiowany co 10 QSO i co 10 minut do nowego pliku, `… .copia-data-ora.yalog`; zostaje 5 ostatnich kopii każdego logu.

Jeśli brakuje folderu, przy otwieraniu nowych zawodów proponuje go żółty pasek u góry: **Scegli la cartella…** (Wybierz folder…), **Non chiedermelo più** (Nie pytaj więcej) lub **Chiudi** (Zamknij) (pole **Senza cartella** (Bez folderu)). Jeśli kopia przestaje się udawać, na przykład dlatego, że pendrive się odłączył, pasek mówi o tym z podaniem przyczyny, dopóki kopiowanie nie wróci; otwarty log pozostaje nietknięty.

### Club Log

Z **Invia i QSO a Club Log** (Wysyłaj QSO do Club Log) każde właśnie zapisane QSO trafia do clublog.org w zawodach **DXpedition**; z **Anche nei contest** (Także w zawodach) we wszystkich zawodach. Bez sieci QSO czekają w kolejce i wychodzą, gdy sieć wróci. Jeśli Club Log odrzuci QSO, dolny pasek mówi które i dlaczego, a pozostałe są nadal wysyłane. Potrzebne są **E-mail**, **Password** (Hasło; najlepiej «Application Password» Club Log), **Nominativo del log** (Znak logu; puste = znak z otwartych zawodów) i **Chiave API** (Klucz API), który Club Log wydaje na prośbę skierowaną do swojego helpdesku.

**File › Invia tutto il log a Club Log** (Plik › Wyślij cały log do Club Log) wysyła cały log w jednym pliku: przy pierwszym wysłaniu lub po długim braku sieci. W grupie w IAC wychodzą tylko QSO jednego znaku (rozdział 12).

### QRZ.com

**Cerca i nominativi su QRZ** (Szukaj znaków w QRZ): po krótkiej przerwie w pisaniu pod polem pojawiają się imię, miasto, lokator, QSL manager i LoTW. Pełne dane z subskrypcją XML w QRZ; bez niej tylko część. **Invia i QSO al logbook QRZ** (Wysyłaj QSO do logbooka QRZ; DXpedition lub także w zawodach) z **Chiave API del logbook** (Klucz API logbooka), który kopiuje się z ustawień logbooka na qrz.com. W grupie w IAC same wychodzą tylko QSO właściciela (rozdział 12).

> ℹ Uwaga: W zawodach, które zabraniają baz danych znaków (WRTC), check partial używa tylko znaków już zrobionych, a N+1 i QRZ są wyłączone.

**LoTW i QRZ po zawodach.** **File › Invia i QSO a LoTW e QRZ…** (Plik › Wyślij QSO do LoTW i QRZ…) wysyła do obu serwisów te QSO z otwartego logu, których jeszcze nie wysłałeś. Działa dla każdych zawodów i dla logu stacji. Zaznacz, dokąd wysłać, i naciśnij **Invia** (Wyślij); pod każdą pozycją pojawia się wynik, a w logu zostaje odnotowane, co już wysłano. W grupie w IAC wychodzą tylko QSO operatora, który teraz pracuje (rozdział 12).

- **LoTW** działa przez program **TQSL** od ARRL, który musisz mieć zainstalowany ze swoim certyfikatem. Wybierz **Station Location** (musi dotyczyć znaku użytego w logu). O hasło certyfikatu, jeśli jest ustawione, pyta TQSL.
- **QRZ.com** wymaga **Chiave API del logbook** (Klucz API logbooka) z ustawień logbooka na qrz.com. QSO wysyłane są pojedynczo, około dwóch na sekundę: 1000 QSO to mniej więcej dziesięć minut. **Ferma** (Zatrzymaj) przerywa; następnym razem wysyłanie rusza od miejsca, w którym skończyłeś.

Duplikaty i QSO oznaczone «Non contare» (Nie licz) nie są wysyłane. QSO poprawione po wysłaniu wraca do tych do wysłania. **Invia di nuovo anche i QSO già inviati** (Wyślij ponownie także już wysłane QSO) zaczyna od początku: QRZ i LoTW rozpoznają duplikaty.

### QLog

[QLog](https://github.com/foldynl/QLog) to dziennik stacyjny OK1MLG. Z **Invia i QSO a QLog** (Wysyłaj QSO do QLog; Impostazioni › Rete › QLog) każde zapisane QSO trafia też do logu QLog, we wszystkich zawodach (duplikaty nie). **File › Invia tutto il log a QLog** (Plik › Wyślij cały log do QLog) wysyła cały log i pomija QSO, które QLog już ma (ten sam znak, pasmo, emisja i minuta): można to powtarzać bez tworzenia duplikatów. Są dwie **Metodi** (Metody):

- **Database (qlog.db)** (Baza danych): YA-CONTEST pisze bezpośrednio do pliku QLog. **File qlog.db** (Plik qlog.db) pusty = domyślny: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Przeglądaj…) dla innego pliku. Przed zapisem YA-CONTEST sprawdza wersję schematu logu (sprawdzona do 45) i potrzebne kolumny: jeśli ich nie rozpoznaje, nie pisze i o tym informuje. Z włączoną **Copia di sicurezza** (Kopia zapasowa) przed pierwszym zapisem w każdej sesji kopiuje qlog.db obok oryginału (`qlog.db.yacontest-data-ora.bak`, trzyma się ostatnie 5). **Prova** (Test) otwiera plik tylko do odczytu i pokazuje jego schemat.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST wysyła każde QSO tak jak WSJT-X na **Indirizzo UDP di QLog** (adres UDP QLog; domyślnie 127.0.0.1:2237; w QLog: Ustawienia › WSJT-X). To najbezpieczniejsza metoda, gdy QLog jest otwarty: QLog sam zapisuje QSO, ze swoim profilem stacji. Jeśli YA-CONTEST też odbiera z WSJT-X na 2237, zmień jeden z dwóch portów.

Co przechodzi: znak, data i godzina, częstotliwość, pasmo, emisja i podemisja, raporty, wymiana nadana i odebrana (STX/SRX i STX_STRING/SRX_STRING), lokator i odległość, jeśli są, CONTEST_ID (nazwa Cabrillo zawodów), operator, znak i lokator stacji, kraj DXCC, kontynent, strefy CQ i ITU (z cty.dat), moc, komentarz. Pola ADIF bez kolumny w QLog (jak pełna wymiana YA-CONTEST) trafiają do pola «fields» QLog i wracają w jego eksportach ADIF.

> ⚠ Ostrzeżenie: Przy metodzie Database i otwartym QLog QSO są w pliku od razu, ale tabela logu QLog sama się nie odświeża: QLog czyta tabelę ponownie, gdy zmienisz filtr lub szukasz, gdy zapiszesz QSO w QLog albo po ponownym uruchomieniu. YA-CONTEST pisze tylko nowe wiersze i nigdy nie dotyka wierszy QLog: **poprawki i usunięcia zrobione w YA-CONTEST nie docierają do QLog** (żadną z metod); trzeba je powtórzyć w QLog.

## 14. Eksport i wysyłanie logu

Menu **File › Esporta** (Plik › Eksportuj):

| Pozycja | Plik |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = dzień pierwszego QSO), Cabrillo 3 z nagłówkiem i kategorią zawodów, deklarowanym wynikiem i QTC. Otwiera się to samo okno co przez **Prepara il Cabrillo per l'invio** (Przygotuj Cabrillo do wysłania) |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | jeden plik na pasmo (REG1TEST), nigdy różne pasma w tym samym pliku: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, w wybranym folderze; jeśli regulamin wymaga własnej nazwy, używana jest ta nazwa (Romagna: `NOMINATIVO_432F.edi`); emisja każdego QSO w SSB/CW wynika z dwóch raportów (2 cyfry = fonia, 3 cyfry = CW): 1 SSB, 2 CW, 3 nadane SSB i odebrane CW, 4 nadane CW i odebrane SSB. Dla mieszanego QSO wystarczy poprawić odebrany raport. Raporty kończące się na s, a lub m (59s, 55a) zostają tak, jak je wpisałeś, i nie zmieniają emisji |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (etykiety QSL, CSV do druku) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (podsumowanie wyniku) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO, punkty i mnożniki według pasm, duplikaty, QTC, ODX, wynik |

Szczegóły Cabrillo zgodnie z regulaminami:

- LOCATION: stan lub sekcja dla USA i Kanady, «DX» dla pozostałych; dla ARI Sezioni i 40/80 kod ASC (lub NM);
- RST w wymianie tylko wtedy, gdy przewidują to zawody;
- odebrany numer kolejny 3-cyfrowy («7» → «007»);
- odnośniki IOTA w formie z myślnikiem (EU-031) w zawodach z polem IOTA;
- kolumna nadajnika dla WRTC, dla multi-two i dla multi-single, które dopuszczają stację mnożnikową;
- CQ WW RTTY: «DX» dla stacji spoza USA i Kanady; IOTA: CATEGORY-DXPEDITION.

**Import.** **File › Importa › Log Cabrillo, ADIF o EDI…** (Plik › Importuj › Log Cabrillo, ADIF lub EDI…) najpierw pokazuje podsumowanie wszystkich wybranych plików: znak, daty, QSO nowe i już obecne w logu oraz ostrzeżenia (inne zawody, inny znak, poza czasem zawodów). Po naciśnięciu **Importa** (Importuj) program robi kopię logu obok oryginału i dodaje QSO, pomijając te już obecne (ten sam znak, pasmo, emisja i minuta; jeśli w pliku są dwa w tej samej minucie, a w logu tylko jedno, drugie zostaje dodane). W zawodach WAE z pliku Cabrillo (także z N1MM) wczytywane są również **QTC**, odebrane i nadane, bez powtarzania tych, które już są w logu. **File › Importa › Definizione di contest N1MM (.udc)…** (Plik › Importuj › Definicja zawodów N1MM (.udc)…) dodaje zawody (zapisane w `contest` w profilu): sprawdź punkty i mnożniki, UDC nie opisuje wszystkich. **Modifica › Annulla ultima modifica al log** (Edycja › Cofnij ostatnią zmianę w logu) usuwa wszystko razem, łącznie z QTC, także na pozostałych stanowiskach.

**Import pliku EDI.** W podsumowaniu QSO jest już w logu, jeśli ma tę samą stację i pasmo w odstępie do 10 minut (tam, gdzie emisja liczy się przy duplikatach, CW i fonia to dwa QSO). Wiersze `ERROR` są pomijane.

Log wysyła się organizatorowi przez jego stronę lub e-mailem, z wyeksportowanym plikiem Cabrillo (lub EDI).

### Przygotowanie Cabrillo do wysłania

**File › Prepara il Cabrillo per l'invio…** (Plik › Przygotuj Cabrillo do wysłania…) ponownie sprawdza log i przygotowuje plik, w jednym oknie:

- wybrana **kategoria** i inne możliwe, z QSO, punktami, mnożnikami i wynikiem każdej oraz liczbą QSO, które zostałyby poza nią; **Passa a questa** (Przejdź na tę) ją zmienia;
- **wynik deklarowany**: dla twojej kategorii, nie dla całego logu (jeśli na przykład jesteś w 20 m, liczy się 20 m);
- **dokąd wysłać** i termin, obliczony z regulaminu: sprawdź go na stronie zawodów;
- **uwagi**: brakujące dane (imię, e-mail, operatorzy), niepełne wymiany, strefy 00, QSO poza godzinami, nieprzewidziane pasma lub emisje oraz to, co znajdzie sprawdzenie regulaminu. Dwukrotne kliknięcie wiersza: poprawiasz QSO.

**Salva il Cabrillo…** (Zapisz Cabrillo…) zapisuje plik; można zapisać także wtedy, gdy pozostały uwagi. **Ricontrolla** (Sprawdź ponownie) przelicza wszystko od nowa. **Log inviato** (Log wysłany) zaznacza w logu, że go wysłałeś, a ponowne naciśnięcie to cofa; jest także w oknie logów EDI.

**File › Quale categoria?…** (Plik › Która kategoria?…) pokazuje tylko porównanie kategorii, także w trakcie zawodów. Kontrolę wyłącza się tam lub w **Dati e categoria** (Dane i kategoria): wtedy wynik deklarowany jest wynikiem całego logu.

**Logi jeszcze do wysłania.** Przy uruchomieniu okno przypomina o logach zakończonych zawodów, jeszcze nieoznaczonych jako wysłane, z terminem i pozostałym czasem (do 7 dni po terminie): **Apri il log** (Otwórz log), **Log inviato** (Log wysłany) lub **Ricordamelo la prossima volta** (Przypomnij następnym razem). Wyłącza się to w tym samym oknie albo w **Dati e categoria** (Dane i kategoria).

### Przygotowanie logów EDI do wysłania

**File › Prepara i log EDI per l'invio…** (Plik › Przygotuj logi EDI do wysłania…) od razu zapisuje po jednym pliku EDI dla każdego zaliczonego pasma w `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (w wersji przenośnej w `profilo/EDI`; przyciskiem **Cambia cartella…** (Zmień folder…) wybierasz inny), plus raport `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, i sprawdza je tak jak roboty sprawdzające (robot IARU/ARI, VHFcc, raporty UBN). U góry podsumowanie według pasm: QSO, duplikaty, punkty, wynik, ODX, sekcja i kategoria. Poniżej uwagi, pasmo po paśmie i najpierw błędy: brakujące, nieprawidłowe lub 4-znakowe lokatory; lokator inny niż w bazach danych (call history, MasterVHF, CALL3, vhf.csv: widać oba) lub niż podany przez tę samą stację na innym paśmie; lokator taki sam jak twój; częstotliwość poza pasmem pliku; nieoznaczone duplikaty; QSO poza datami lub dłuższe niż czas trwania zawodów; RST i numery kolejne brakujące, nienumeryczne, powtórzone lub z lukami; kod emisji niezgodny z RST; nieprawidłowe znaki; niepełny nagłówek (PCall, PWWLo, PSect, PBand, RName, e-mail w RHBBS, operatorzy przy wielu operatorach, TName); przeliczone punkty, sumy i ODX; nietypowe odległości na mikrofalach. W Europie lokatora nie zmienia się w czasie zawodów: QSO nadane z innym lokatorem albo pliki różnych pasm z różnym PWWLo to błędy. Kliknięcie uwagi zaznacza QSO w logu (dwuklik w logu, by je poprawić); potem **Ricontrolla e riscrivi** (Sprawdź ponownie i zapisz). Jeśli nie wybrano sekcji regulaminu, okno o tym mówi, a **Dati e categoria…** (Dane i kategoria…) pozwala ją wybrać. **Apri cartella** (Otwórz folder) pokazuje pliki gotowe do wgrania na stronę zawodów. Jeśli zmieniłeś plik EDI ręcznie, program nie zapisuje go sam od nowa: pyta **Tieni il mio** (Zachowaj mój) czy **Riscrivi** (Zapisz od nowa). Zachowany plik zostaje bez zmian, nawet jeśli potem poprawisz log; **Ricontrolla e riscrivi** (Sprawdź ponownie i zapisz) pyta jeszcze raz.

**Dokąd wysłać.** U góry są adres, na który wysyła się logi, termin i uwagi z regulaminu, z przyciskiem **Apri** (Otwórz), który prowadzi na stronę lub do poczty. Program sam niczego nie wysyła. Jeśli terminy pasm przypadają w różne dni, kolumna **Entro il** (Do dnia) obok każdego pasma podaje jego datę; u góry i w przypomnieniu przy uruchomieniu jest najbliższa. W grupie w IAC jest jeden plik na każdego operatora i na każde pasmo (rozdział 12).

**Sekcja i dane stacji.** Sekcję wybiera się w tabeli osobno dla każdego pasma. **Stazione per banda…** (Stacja według pasma…) przechowuje moc, antenę, wysokość i radio każdego pasma i dotyczy wszystkich zawodów; puste pole przejmuje wspólną wartość stacji. Jeśli operatorzy wpisani w pliku nie są tymi, którzy zrobili QSO, mówi o tym wiersz, a **Usa chi ha fatto i QSO** (Użyj tych, którzy zrobili QSO) to naprawia; **Elenco della stazione** (Lista stacji) przywraca poprzednią. Wybory dokonane dla poszczególnych pasm dotyczą tylko tego logu; jeśli zmienisz sekcję lub operatorów w **Dati e categoria** (Dane i kategoria), nowe obowiązują na wszystkich pasmach.

**QSO za 0 punktów.** QSO «Non contare» (Nie licz) wychodzą jako wiersz `ERROR`. Zrobione po końcu zawodów, ponad 6 godzin kategorii, bez lokatora albo z lokatorem 4-znakowym tam, gdzie potrzeba 6, zostają w pliku z 0 punktów, poza sumami.

Weryfikacja zgłasza także: znak nigdy nie widziany i prawie taki sam jak znany z tego samego lokatora, lokator inny niż zwykły dla stacji, znaki dłuższe niż 14 znaków, wiersze ponad 75 znaków, litery z ogonkami, powtórzone lub przestawione pozycje w nagłówku.

### Statystyki i weryfikacja logów

**Plik › Statystyki i weryfikacja logów…** tworzy strony WWW do publikacji: wynik, QSO na godzinę i na pasmo, kontynenty, mnożniki, kraje oraz mapę do powiększania z krajami DXCC, call area, kwadratami i grupami IOTA. W zawodach z lokatorem są też odległości i najdalsze QSO. Strony otwierają się także bez Internetu i można je skopiować bez zmian na dowolny serwer WWW.

**Otwarte zawody**: strona twojego logu.

**Folder z logami**: logi Cabrillo, EDI lub `.yalog` wielu stacji, na przykład te otrzymane przez organizatora zawodów. Program rozpoznaje zawody, przelicza wyniki i szuka każdego QSO w logu korespondenta. Możliwe rezultaty:

| Rezultat | Znaczenie |
|---|---|
| potwierdzone | oba logi są zgodne |
| nie do sprawdzenia | druga stacja nie przysłała logu: QSO się liczy |
| błędny znak | QSO jest w logu stacji o prawie takim samym znaku: unieważnione |
| błędna wymiana | zapisana wymiana to nie ta, którą nadano: unieważnione |
| brak w drugim logu | druga stacja przysłała log, ale QSO w nim nie ma: unieważnione |
| inne pasmo | obie stacje zapisały je na różnych pasmach: unieważnione |
| inny czas | oba czasy zbyt się różnią: QSO się liczy, z ostrzeżeniem |
| niedozwolone | poza czasem, nieprzewidziane pasmo lub zabronione przez regulamin: unieważnione |

Dopuszczalną różnicę czasu i karę wybiera się w oknie. RST nie jest porównywany. Wiersze QTC z WAE nie są krzyżowo sprawdzane. Klasyfikacja to obliczenie programu, a nie oficjalny wynik zawodów.

**Porównanie 2–4 logów z tych samych zawodów**: strona z wynikiem i QSO godzina po godzinie, QSO i mnożnikami według pasm, przerwami i stacjami zrobionymi tylko przez jednego z porównywanych. Dla każdej stacji wymienia pominięte mnożniki, z czasem i znakiem tego, kto je zrobił. Nadają się też twoje logi z różnych lat. Strona zawiera QSO ze wszystkich porównywanych logów: opublikuj ją tylko za zgodą ich autorów.

Pod mapą każdej stacji **Odtwórz zawody** pokazuje łączności w kolejności, w jakiej następowały; suwakiem można przejść do wybranej godziny.

W zawodach CW weryfikacja wymienia też najczęściej źle odbierane znaki, na przykład 5 zapisane jako H: każdy dostaje swoje w raporcie prywatnym, a zbiorcze są na stronie startowej.

Rezultat trafia do `Documenti/YA-CONTEST/statistiche`: folder `sito` należy opublikować; folder `rapporti-privati` zawiera po jednym pliku na stację z jej błędami i **nie wolno go publikować**: każdemu wysyła się jego plik. Na stronach nie ma imion, e-maili, adresów ani dokładnych lokatorów stacji, tylko kwadrat (JN70).

Grupy IOTA pojawiają się na mapie, jeśli pobrano listę (**Ustawienia › Bazy danych**): wypełnione są zrobione na wybranym paśmie, sam kontur mają zrobione na innych pasmach. Na strony trafiają tylko zrobione grupy, nie cała lista.

To samo bez okien, z wiersza poleceń:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

Pierwsze polecenie wymaga tylko `--statistiche`, drugie dwóch logów; resztę można pominąć.

## 15. Ustawienia, okno po oknie

### Pasma tego stanowiska (Bande di questa postazione)

Otwiera się samo za pierwszym razem na każdym komputerze, nigdy w trakcie zawodów, a ponownie otwiera się je przez **Impostazioni › Bande di questa postazione…** (Ustawienia › Pasma tego stanowiska…) (także z menu **Aiuto** (Pomoc)). Zaznacz pasma, których możesz stąd używać: pozostałe znikają z przycisków, ostrzeżeń o spotach i tabel, ale nie są blokowane.

- Jeśli radio przejdzie na niewybrane pasmo, program podąża za nim, zapisuje i mówi o tym raz, z przyciskami **Aggiungila** (Dodaj je) lub **Nascondi** (Ukryj).
- QSO będące już w logu zawsze są widoczne i zawsze się liczą.
- Jeśli zamkniesz okno bez odpowiedzi, zostają wszystkie pasma.
- Aby zawsze widzieć wszystko, wyłącz **Impostazioni › Nascondi le bande che questa postazione non usa** (Ustawienia › Ukryj pasma, których to stanowisko nie używa).

### Kontrola ustawień krok po kroku (Verifica guidata)

W nowej instalacji otwiera się sama przy pierwszym uruchomieniu; kto aktualizuje, widzi natomiast, tylko raz, krótki przewodnik z samymi **nowymi opcjami**. Nie otwiera się w trakcie zawodów. Otwierasz ją ponownie, kiedy chcesz, przez **Aiuto › Verifica guidata delle impostazioni…** (Pomoc › Kontrola ustawień krok po kroku…), a krótki przewodnik przez **Aiuto › Opzioni nuove di questa versione…** (Pomoc › Nowe opcje tej wersji…). Widać tylko kroki potrzebne dla twoich pasm i twojego sprzętu; **Mostra tutto** (Pokaż wszystko) pokazuje wszystkie 16:

| Krok | Co sprawdza |
|---|---|
| Lingua (język) | język menu i okien |
| Stazione (stacja) | znak i lokator |
| Bande di questa postazione (pasma tego stanowiska) | pasma, których używasz z tego komputera, i czy moduł VHF otwiera się sam |
| Radio | połączenie CAT, z próbą «leggi frequenza e modo» (odczytaj częstotliwość i emisję; tylko odczyt) |
| Trasmissione (nadawanie) | PTT, CW i RTTY, z próbą w eterze |
| Audio | karta dźwiękowa radia, z pomiarem poziomu (tylko odsłuch) |
| Messaggi F1–F6 (komunikaty F1–F6) | sześć pierwszych komunikatów |
| Avvisi in gara (ostrzeżenia w zawodach) | niedozwolona emisja lub pasmo, koniec zawodów, głosy już zrobionych stacji na szaro |
| Contest VHF (zawody UKF) | lokatory, niedokończone QSO, miejsce na CQ i kreator konfiguracji modułu VHF |
| Cluster e rete (klaster i sieć) | klaster, wynik online i pozostałe serwisy |
| Rotore e amplificatore (rotor i wzmacniacz) | tylko jeśli sterujesz nimi z komputera: pasma każdego rotora, ograniczniki, sektory zabronione i próba 10° |
| Banche dati e ora (bazy danych i czas) | cty.dat, MASTER.SCP i zegar komputera |
| Copia di sicurezza (kopia zapasowa) | folder kopii logu |
| Aggiornamenti (aktualizacje) | czy szukać ich i instalować je samoczynnie |
| Funzioni facoltative (funkcje opcjonalne) | wpisywanie swobodne, Spacja pomijająca raporty, odsłuch ostatnich 30 sekund, ukryte dalekie spoty: wszystkie domyślnie wyłączone |
| Riepilogo (podsumowanie) | co zostało do sprawdzenia |

Obok każdego kroku jest ✓ (w porządku), **!** (do sprawdzenia) lub **–** (nieużywane). **Avanti** (Dalej; także Enter) i **Indietro** (Wstecz) przechodzą między krokami; **Salta questo passo** (Pomiń ten krok) idzie dalej, a podsumowanie o nim przypomina; **Finisci dopo** (Dokończ później; lub Esc) zamyka, a przy następnym uruchomieniu zaczyna się od tego miejsca; **Non mostrarla più** (Nie pokazuj więcej) ją wyłącza. Opcje są te same co w oknach z tego rozdziału: przewodnik otwiera te same okna. Uruchamianie przy pierwszym starcie wyłącza się też przez **Impostazioni › Verifica guidata al primo avvio** (Ustawienia › Kontrola ustawień krok po kroku przy pierwszym uruchomieniu). W krótkim przewodniku **Finisci dopo** (Dokończ później) zapamiętuje krok, ale przewodnik nie otwiera się już sam: znajdziesz go w **Aiuto** (Pomoc). Wyłącza się go przez **Impostazioni › Opzioni nuove dopo un aggiornamento** (Ustawienia › Nowe opcje po aktualizacji).

> ⚠ Ostrzeżenie: W kroku **Trasmissione** (Nadawanie) przycisk TUNE naprawdę nadaje, przez wybraną liczbę sekund. Najpierw podłącz sztuczne obciążenie albo ustaw minimalną moc na wolnej częstotliwości w paśmie swojej anteny. Rusza tylko po kliknięciu lub od spacji, nigdy od klawisza Enter; Esc go zatrzymuje. W kroku **Rotore e amplificatore** (Rotor i wzmacniacz) przycisk **Prova: gira di 10°** (Próba: obróć o 10°) naprawdę porusza anteną, tylko po kliknięciu; **STOP** ją zatrzymuje.

### Stacja (Stazione)

| Pole | Działanie |
|---|---|
| Nominativo (znak) | twój znak |
| Locatore (6 caratteri) (lokator, 6 znaków) | do odległości, azymutów i zawodów UKF |
| Zona CQ, Zona ITU (strefa CQ, strefa ITU) | ustalane ze znaku (cty.dat) przy każdej zmianie; zmieniaj je tylko, jeśli pracujesz z innej strefy |
| Sezione / stato (ARRL, RAC…) (sekcja / stan) | stan lub sekcja dla USA i Kanady; dla wszystkich innych «DX», wypełniane automatycznie |
| Provincia (prowincja) | skrót prowincji (np. NA): ARI DX, 40/80, zawody włoskie |
| Codice ASC Sezione ARI (kod ASC sekcji ARI) | np. C08: trafia do pola LOCATION dla ARI Sezioni i 40/80; puste = nie członek (NM) |
| Club e numero socio (klub i numer członkowski) | do zawodów klubowych (np. INORC 123, MF 456); puste = numer kolejny |
| Riferimento IOTA (odnośnik IOTA) | tylko jeśli nadajesz z wyspy (np. EU-031) |
| Potenza (W) (moc, W) | |
| Antenna (antena) | |

Po OK zawody otwierają się ponownie, a punkty są przeliczane.

### Radio, kluczownik i audio (Radio, keyer e audio)

**Radio (CAT con Hamlib)** (Radio, CAT przez Hamlib)

| Pole | Domyślnie | Działanie |
|---|---|---|
| Collegamento (połączenie) | nessuna radio | rozdział 10 |
| Radio | | model z listy Hamlib |
| Porta COM del CAT (port COM dla CAT) | | tylko dla portu COM/USB |
| Indirizzo IP della radio (adres IP radia) | | tylko dla sieci LAN |
| Porta di rete (port sieciowy) | 0 | 0 = standardowy (Icom 50001, Kenwood 60000) |
| Utente della radio (użytkownik radia) | | Icom: użytkownik z menu Sieć radia; Kenwood: administrator lub użytkownik KNS |
| Password della radio (hasło radia) | | |
| Audio dalla rete (audio z sieci) | wyłączone | odbiór i nadawanie audio przez LAN |
| Account Kenwood (konto Kenwood) | administrator | odznaczone = zarejestrowany użytkownik KNS (TS-990S ma tylko jedno konto) |
| Velocità (prędkość) | 19200 | szybkość portu CAT w bodach |
| Porta condivisa (ponte interno) (wspólny port, wewnętrzny mostek) | włączone | konieczne, gdy CAT, PTT i kluczowanie są na tym samym porcie |
| Indirizzo rigctld (adres rigctld) | 127.0.0.1:4532 | |
| Cartella di Hamlib (folder Hamlib) | puste | puste = libhamlib w folderze programu i w ścieżkach standardowych |
| DATA significa (DATA oznacza) | zależnie od zawodów | co oznacza tryb DATA radia: zależnie od zawodów, RTTY lub SSB (rozdział 10) |
| Se il CAT cade (gdy CAT się zerwie) | włączone | częstotliwość na czerwono, potwierdzenie pasma przy pierwszym QSO i QSO oznaczone do sprawdzenia (rozdział 10) |

**Tasto Invio** (Klawisz Enter; rozdział 5)

| Pole | Domyślnie | Działanie |
|---|---|---|
| Con Invio (Enter) | ESM | ESM jak w N1MM albo styl CT/QARTest |
| Scrittura libera (wpisywanie swobodne) | wyłączone | całe QSO w polu znaku, w dowolnej kolejności (rozdział 5) |
| Con Spazio (Spacja) | wyłączone | Spacja pomija raporty już wpisane (59, 599); Tab zawsze przechodzi przez wszystkie pola |
| Run/S&P automatico (automatyczne Run/S&P) | włączone | F1 włącza RUN, a odejście VFO od CQ przełącza na S&P; tylko na KF |
| Cambio di stazione in S&P (zmiana stacji w S&P) | włączone | przy kręceniu VFO jeszcze niewywołany znak znika z pola; tylko na KF, powyżej 300 Hz w CW i RTTY oraz 1 kHz w fonii |
| Paese sconosciuto (nieznany kraj) | włączone | ostrzega, jeśli cty.dat nie zna znaku |
| Con e senza /P (z /P i bez /P) | włączone | ostrzega, jeśli stacja jest już w logu z /P, /QRP, /M, /A lub bez |
| Manca un pezzo (brakuje części) | włączone | przy ESM w RUN, w zawodach z lokatorem, Enter prosi tylko o to, czego brakuje: LOC? lub NR? |
| Doppi in RUN (duplikaty w RUN) | włączone | przy ESM Enter robi także duplikaty; wyłączone: wysyła klawisz z «QSO B4» (domyślnie F7) |
| Modo o banda non ammessi (niedozwolona emisja lub pasmo) | włączone | ostrzeżenie pod polami, według używanego pasma; QSO i tak zostaje zapisane |
| Fine della gara (koniec zawodów) | włączone | odliczanie w ostatnich 15 minutach; QSO zrobione później są warte 0 |
| QSO a metà in VHF (niedokończone QSO na UKF) | włączone | od 50 MHz w górę Alt+A umieszcza je na liście «Da finire» (Do dokończenia) |
| Operatori in gruppo (operatorzy w grupie) | włączone | w IAC wiersz «Operatore» (Operator) pod polami i stacje do powtórzenia (rozdział 12) |
| Locatore mai sentito (nieusłyszany lokator) | włączone | oznacza QSO z lokatorem zaproponowanym i niepotwierdzonym |
| Locatore e paese (lokator i kraj) | włączone | ostrzega, jeśli w tym kwadracie nie są znane stacje z tego kraju; nie w zawodach przez Księżyc |
| Nominativi in attesa in CW (znaki w kolejce w CW) | wyłączone | w RUN, gdy znak jest w kolejce, Enter zamyka QSO i woła następnego w jednym komunikacie |
| QSO incompleto (niekompletne QSO) | ostrzega, że QSO jest nieważne | przez Ctrl+Enter: pyta albo zapisuje i zużywa numer |

**Trasmissione** (Nadawanie)

| Pole | Domyślnie | Działanie |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (opóźnienie PTT → CW, ms) | 50 | 0–1000; dla poszczególnych pasm zmienia się w Tabella per banda (Tabela pasm) |
| Ritardo PTT → RTTY (ms) (opóźnienie PTT → RTTY, ms) | 150 | 0–2000 |
| Coda del PTT (ms) (podtrzymanie PTT, ms) | 30 | 0–2000; dla poszczególnych pasm zmienia się w Tabella per banda (Tabela pasm) |
| Trasmissione letta dalla radio (nadawanie odczytane z radia) | włączone | pyta radio, czy nadaje, także z PTT mikrofonu lub przełącznika nożnego; wyłącz, jeśli według programu radio ciągle nadaje |
| IC-9700: MAIN e SUB (MAIN i SUB) | włączone | log, numery i rotor zostają na MAIN (rozdział 10); wyłączone: podążają za odbiornikiem wybranym w radiu |
| Tempo massimo di trasmissione (s) (maksymalny czas nadawania, s) | 120 | 0–3600; zatrzymuje komunikaty i PTT programu, które pozostały w eterze. 0 = bez ograniczenia, poniżej 15 liczy się jak 15 (rozdział 10) |
| Porta PTT (DTR/RTS) (port PTT) | puste | rozdział 10 |
| Manipolazione CW (kluczowanie CW) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (port CW / Winkeyer) | puste | puste = port PTT, jeśli PTT jest na DTR/RTS innego portu (interfejs z dwiema liniami: DTR = CW, RTS = PTT), w przeciwnym razie port CAT |
| Velocità CW (WPM) (prędkość CW) | 28 | 10–60; potem zmienia się klawiszami PgUp/PgDn |
| Peso del CW (waga CW) | 50 | 25–75 |
| Audio e PTT via TCI (audio i PTT przez TCI) | wyłączone | SunSDR / ExpertSDR: komunikaty głosowe, AFSK i TUNE w RTTY przez TCI, łącznie z PTT |
| Indirizzo TCI (host:porta) (adres TCI) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE, sekundy) | 5 | 1–60 |
| Numeri tagliati in CW (skrócone cyfry w CW) | solo 5NN | «solo 5NN» (tylko 5NN), «5NN, 0 → T», «5NN, 0 → T, 9 → N» w nadawanym numerze kolejnym (np. 001 → TT1) |
| Trasmissione RTTY (nadawanie RTTY) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (port FSK) | puste | rozdział 8 |
| Tono mark (Hz) (ton mark, Hz) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter** (Transwerter): Beacon (domyślnie włączone), przycisk **Tabella per banda…** (Tabela pasm…; transwerter, wzmacniacz, czasy PTT i przedwzmacniacz każdego pasma), SDR na p.cz. radia i transwerter SDR: rozdział 10.

**Filtri della radio** (Filtry radia)

| Pole | Domyślnie | Działanie |
|---|---|---|
| Filtro per ogni modo (filtr dla każdej emisji) | włączone | przy każdej zmianie emisji radio dostaje filtr przypisany do tej emisji |
| CW, stretto / largo (Hz) (CW, wąski / szeroki, Hz) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, wąski / szeroki, Hz) | 250 / 500 | 200–3000, wokół tonów |
| SSB, stretto / largo (Hz) (SSB, wąski / szeroki, Hz) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (Odbiór CW)

| Pole | Domyślnie | Działanie |
|---|---|---|
| Decodificatore CW (dekoder CW) | włączone | tekst CW z wejścia audio |
| DeepCW | włączone, gdzie dostępne | wyszarzone, jeśli brakuje modelu lub ONNX Runtime (pakiet Windows 7) |
| Numeri abbreviati (skrócone cyfry) | włączone | w odebranym numerze kolejnym N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (filtr CW radia, Hz) | 500 | szerokość używana, gdy radio nie podaje własnej: dekoder szuka w jej obrębie, a wodospad ją pokazuje |
| Pitch CW (Hz) (ton CW, Hz) | 600 | ton CW przy odbiorze ustawiony w radiu |
| Nominativo dal decodificatore (znak z dekodera) | włączone | w S&P rozpoznany znak trafia sam do pustego pola; w RUN jest tylko proponowany |
| Decodifica guidata da MASTER.SCP e call history (dekodowanie wspomagane przez MASTER.SCP i call history) | włączone | znaki z dekodera i skimmerów (CW i RTTY) porównywane z MASTER.SCP, call history, logiem i band map; niepewne z «?», odebrany tekst nigdy nie jest przepisywany |
| Skimmer audio (banda passante del ricevitore) (skimmer audio, pasmo przepustowe odbiornika) | włączone | dekoduje naraz wszystkie sygnały CW w filtrze radia i umieszcza je w band map (SKM) |
| Canali dello skimmer audio (kanały skimmera audio) | 8 | sygnały dekodowane naraz (1–16) |
| SNR minimo dello skimmer audio (dB) (minimalny SNR skimmera audio, dB) | 10 | 4–30; niższy = więcej słabych sygnałów, ale więcej błędów |

**Audio**: **Ingresso (dalla radio)** (Wejście, z radia) i **Uscita (verso la radio)** (Wyjście, do radia), domyślnie domyślne karty dźwiękowe. Dalej **riduzione del rumore in SSB** (redukcja szumów w SSB; RNNoise, domyślnie wyłączona), **Uscita per l'ascolto** (Wyjście do odsłuchu: słuchawki lub głośniki **komputera**; oczyszczony dźwięk słychać tylko tam, nie z radia; do odsłuchu nagrań trzeba je wybrać), **Miscela** (Miks, 70 %) i **Riserva audio** (Bufor audio, 30 ms), **Riascolto degli ultimi 30 secondi** (Odsłuch ostatnich 30 sekund; domyślnie wyłączony) i **Registratore dei QSO** (Rejestrator QSO): rozdział 9.

**Schermo** (Ekran): **Disegno software** (Renderowanie programowe) przy czarnym oknie, migotaniu lub zawieszaniu się ze starymi sterownikami grafiki; działa od następnego uruchomienia.

**Amplificatore** (Wzmacniacz): Modello (model), Porta COM dell'ampli (port COM wzmacniacza), Velocità (prędkość; 0 = standardowa dla modelu), Indirizzo IP (adres IP; wzmacniacz sieciowy; puste = port COM), Porta di rete (port sieciowy; 0 = standardowy), Banda automatica (automatyczne pasmo; domyślnie włączone), Pannello SPE Expert (panel SPE Expert; domyślnie włączony).

**SO2R (dispositivo OTRSP)** (SO2R, urządzenie OTRSP): Dispositivo (urządzenie; domyślnie brak), Porta COM del dispositivo (port COM urządzenia), Velocità (prędkość; 9600), Cuffie (słuchawki; domyślnie tylko radio z fokusem), Banda al dispositivo (pasmo do urządzenia; wyłączone) i przycisk **Prova manuale…** (Test ręczny…). Szczegóły w rozdziale 10, «SO2R: urządzenie OTRSP».

**Rotory antenowe**: osobne okno (**Ustawienia › Rotory antenowe…**), z zakładką Opcje (obrót automatyczny, ostrzeżenie «poza wiązką», sektory zabronione na czerwono) i czterema zakładkami Rotor (rozdział 10).

### Sieć (Rete)

| Sekcja | Pola |
|---|---|
| Cluster / RBN / skimmer | Cluster (klaster: lista lub twój adres), Indirizzo tuo n. 1 e n. 2 (twój adres nr 1 i nr 2), Connetti all'avvio (połącz przy uruchomieniu) |
| Band map (mapa pasma) | kolejność, wolne miejsca z kolorem i odległościami; Tieni gli spot scritti da persone (trzymaj spoty wpisane przez ludzi; 30 minut) i Tieni gli spot automatici (trzymaj spoty automatyczne; 30 minut), od 5 do 240; odległość CQ od 50 MHz w górę od słabego głosu (3000 Hz) i od bardzo silnego (10000 Hz); Frequenza di chiamata (częstotliwość wywoławcza: ostrzeżenie, włączone); Distanza per «Nascondi oltre… km» (odległość dla «Ukryj dalsze niż… km»; 800) (rozdział 11) |
| Altri programmi (inne programy) | Messaggi UDP come N1MM, Destinazione e RadioInfo subito oltre (Hz) (komunikaty UDP jak w N1MM, cel i RadioInfo od razu powyżej (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (z innego PC; wyłączone), Porta UDP (port UDP), Indirizzo multicast (adres multicast) |
| Punteggio online (wynik online) | Questo contest (te zawody), Tutti i contest (wszystkie zawody), Ogni (minuti) (co ile minut), contestonlinescore.com z Nominativo e Password COSB (znak i hasło COSB), contestscope.com, contest.run z Utente e Password (użytkownik i hasło), Altri server (inne serwery) z Utente e Password, Ultimo invio (ostatnie wysłanie) i Invia ora (wyślij teraz) |
| Aggiornamento automatico (automatyczna aktualizacja) | Cerca da solo le versioni nuove (sam szukaj nowych wersji); Versione nuova (nowa wersja: pobierz ją i zainstaluj, gdy zamykam program); Questa installazione (ta instalacja): rodzaj, ostatnie sprawdzenie i ewentualne polecenie ręczne (rozdział 2) |
| Backup (kopia zapasowa) | Cartella di copia (folder kopii); Senza cartella (bez folderu: proponuj go, gdy otwieram nowe zawody); Log di una versione più nuova (log z nowszej wersji: ostrzeżenie, włączone) |
| Club Log | Invia i QSO (wysyłaj QSO), Anche nei contest (także w zawodach), E-mail, Password (hasło), Nominativo del log (znak logu), Chiave API (klucz API) |
| QRZ.com | Cerca i nominativi (szukaj znaków), Utente (użytkownik), Password (hasło), Invia i QSO al logbook (wysyłaj QSO do logbooka), Anche nei contest (także w zawodach), Chiave API del logbook (klucz API logbooka) |
| QLog | Invia i QSO a QLog (wysyłaj QSO do QLog), Metodo (metoda: Database lub UDP), File qlog.db (plik qlog.db) i Sfoglia (przeglądaj), Copia di sicurezza (kopia zapasowa), Schemi più recenti (nowsze schematy), Indirizzo UDP di QLog (adres UDP QLog), Prova (test) |
| Multi-operatore (wielu operatorów) | Collega più postazioni (połącz stanowiska), Questa postazione (to stanowisko), Nome (nazwa), Indirizzo della principale (adres głównego), Porta TCP (port TCP), Parola segreta (tajne hasło), PC di fiducia (zaufane PC), Regole di trasmissione (reguły nadawania), Trasmettitore (nadajnik); Rete caduta (przerwana sieć: pasek u góry, włączony); TX VIETATO (TX zabronione: czerwone pole nad logiem, włączone); CQ automatico e QSO degli altri (automatyczne CQ i QSO innych; włączone) |

Znaczenie pól jest opisane w rozdziałach 11, 12 i 13.

### Makra i komunikaty głosowe (Macro e messaggi vocali)

Sekcje **Macro CW** (Makra CW) i **Macro RTTY** (Makra RTTY) (po 12 wierszy; w sekcji RTTY także **A capo automatico**, automatyczny nowy wiersz) oraz **Fonia (SSB)** (Fonia, SSB), każda także **w S&P** (opcjonalnie: puste = ten sam komunikat co w RUN): rozdziały 6 i 9. Prawym przyciskiem myszy na przycisku F zmienia się tylko jeden komunikat.

### Menu w skrócie

| Menu | Pozycje |
|---|---|
| File (Plik) | Nowe zawody, Otwórz log, Log stacji, Otwórz folder logów; **Esporta** (Eksportuj: Cabrillo, ADIF, EDI, CSV, etykiety QSL, podsumowanie wyniku); **Importa** (Importuj: log Cabrillo, ADIF lub EDI, definicja N1MM, makra N1MM); Wyślij QSO do LoTW i QRZ; Kopiuj te zawody do logu stacji; Wyślij cały log do Club Log; Wyślij cały log do QLog; Przygotuj logi EDI do wysłania; Przygotuj Cabrillo do wysłania; Która kategoria?; Sprawdzenie regulaminu; Zakończ (Alt+E); Statystyki i weryfikacja logów |
| Modifica (Edycja) | Cofnij ostatnią zmianę w logu (Ctrl+Shift+Z); Edytuj zaznaczone lub ostatnie QSO (Ctrl+Shift+S); Usuń zaznaczone QSO (Del); Nie licz / licz ponownie zaznaczone QSO (X-QSO); Pytaj przed usunięciem tak/nie; Ustaw wpisany znak w kolejce (Alt+A); Notatka do bieżącego QSO (Alt+N); Zmień raport odebrany (Alt+V); Zmień raport nadany (Alt+Shift+V) |
| Visualizza (Widok) | Mnożniki według pasma i emisji (Ctrl+M); Godziny aktywności i przerwy (Ctrl+O); Przebieg rate (Ctrl+R); Stanowiska w sieci i wiadomości (Alt+J); Napisz wiadomość do stanowisk (Alt+G); Wynik (Alt+S); Pokaż/ukryj band map (Ctrl+A); Panadapter (SDRplay / IC-7610); Log na górze i widmo na dole; Otwórz moduł VHF; Redukcja szumów w SSB (Ctrl+Shift+N); Filtr radia wąski / szeroki (Ctrl+Shift+F); Mapa w zawodach UKF tak/nie; Wiersze logu (wszystkie, ostatnie 5, 10, 15, 20); Układ paneli; Czcionki i rozmiar; **Tema** (Motyw: sześć motywów NBMODES oraz Arancione, Verde i Rosso); Otwarcia pasm (ze spotów); Gdzie mnie słyszą (RBN) |
| Impostazioni (Ustawienia) | Stacja; Dane i kategoria tych zawodów; Operatorzy, każdy z własnym znakiem; Kontrola ustawień krok po kroku przy pierwszym uruchomieniu tak/nie; Nowe opcje po aktualizacji tak/nie; Pasma tego stanowiska; Ukryj pasma, których to stanowisko nie używa tak/nie; Moduł VHF sam w zawodach UKF tak/nie; Radio, kluczownik i audio; Rotory antenowe; Sieć; Makra i komunikaty głosowe (z przyciskiem do folderu `voce`); **Banche dati** (Bazy danych: pobierz cty.dat i MASTER.SCP, otwórz folder `dati`, lista IOTA: strona pobierania i folder, wczytaj ponownie bazy danych) |
| Aiuto (Pomoc) | Instrukcja obsługi (Shift+F1; wyszukiwanie w tekście Ctrl+F, następne wystąpienie F3), Instrukcja w PDF, Skróty klawiszowe (Alt+H); Kontrola ustawień krok po kroku; Nowe opcje tej wersji; Pasma tego stanowiska; Zmienione regulaminy, Sprawdź regulaminy teraz; Aktualizacje programu (Sprawdź teraz, Zainstaluj teraz, Wróć do poprzedniej wersji, automatyczne sprawdzanie, instalacja przy zamykaniu, wersje testowe); plik diagnostyczny; Informacje i podziękowania; Dziennik szczegółowy |

## 16. Skróty klawiszowe

| Klawisz | Działanie |
|---|---|
| Enter | ESM lub zapis w stylu CT (rozdział 5); po kliknięciu w log wraca do pola znaku |
| Ctrl+Enter | zapisuje, nawet jeśli pole nie przechodzi kontroli; przy niepełnej wymianie pyta (rozdział 5) |
| Spacja, Tab | następne pole, łącznie z raportami; przy wpisywaniu swobodnym Spacja w polu znaku rozdziela elementy |
| Shift+Tab | poprzednie pole |
| Alt+V / Alt+Shift+V | przechodzi do raportu odebranego / nadanego, z zaznaczoną już drugą cyfrą |
| Ins | jego znak + wymiana (w fonii F5 + F2); przy pustym polu powtarza wymianę ostatniego QSO |
| + (także na klawiaturze numerycznej) | styl CT: F3 (TU) i zapis |
| F1–F12 | makra CW/RTTY lub komunikaty głosowe |
| Esc | zatrzymuje nadawanie (także TUNE i kolejkę komunikatów głosowych), niezależnie od fokusu |
| Ctrl+F1 / Ctrl+F2 | następna / poprzednia emisja spośród emisji zawodów (jak QARTest) |
| Alt+F1 / Alt+F2 | następne / poprzednie pasmo spośród pasm zawodów i tego stanowiska |
| Alt+F9 / Alt+F10 | szybkość CW −2 / +2 WPM |
| Ctrl+T | tune (tylko w CW) |
| Ctrl+Home / Ctrl+End | pierwsze / ostatnie QSO w logu |
| Alt+E | zamyka program; w trakcie zawodów, podczas nadawania lub przy QSO wpisanym do połowy najpierw pyta (**Chiudi** (Zamknij) C, **Resta** (Zostań) R) |
| Ctrl+A | pokazuje lub ukrywa mapę pasma / klaster |
| Ctrl+O | godziny aktywności i przerwy (rozdział 5) |
| Ctrl+B / Ctrl+Shift+B | obraca rotory pasma w stronę stacji / zatrzymuje wszystkie rotory |
| Ctrl+Shift+F | filtr radia wąski / szeroki w CW, RTTY i SSB (rozdział 10) |
| Ctrl+Shift+N | redukcja szumów w SSB (RNNoise) włączona / wyłączona; słychać ją tylko w słuchawkach podłączonych do komputera (rozdział 9) |
| Alt+F3 | spot do klastra dla znaku w polu; przy pustym polu dla ostatniego QSO z jego częstotliwością, jeśli jest sprzed mniej niż 10 minut |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: własny znak na bieżącej częstotliwości (prosi o potwierdzenie tam, gdzie program wie, że to zabronione; w pozostałych zawodach sprawdź sam) |
| Alt+T | polecenie do klastra |
| Alt+N | notatka do bieżącego QSO (zostaje w logu) |
| Ctrl+Shift+S | edytuje zaznaczone lub ostatnie QSO (wysłany numer kolejny) |
| Alt+R / Alt+S / Alt+Z / Alt+M | wysuwa na wierzch panel Punti (punkty) (rate, podsumowanie, strefy, mnożniki) |
| Ctrl+R | okno «Andamento del rate» (Przebieg rate: QSO na godzinę, najlepsze 60/10 minut, prognoza, cel) |
| Ctrl+M | okno mnożników według pasma i emisji |
| Alt+W | czyści wiersz wprowadzania |
| Alt+U | RUN / S&P |
| Ctrl+Q | wraca na częstotliwość i emisję CQ, w trybie RUN |
| Alt+A | w RUN ustawia wpisany znak w kolejce i zwalnia pole; od 50 MHz w górę, jeśli już mu odpowiedziałeś, umieszcza go wśród QSO do dokończenia |
| Alt+D | w grupie w IAC, przy otwartym **Copia dal log precedente** (Kopiuj z poprzedniego logu): pierwsza stacja do powtórzenia trafia do pól (rozdział 12) |
| Alt+O / Alt+P / Alt+X | przy ostrzeżeniu modułu VHF na ekranie, dla pierwszego wiersza: Idź, Odpowiedz, Przesuń, Ponów lub Napisz na czacie / poczekaj 5 minut (tylko sked) / zamknij |
| Alt+Y / Alt+Shift+Y | odtwarza ostatnie 30 sekund odbioru / zapisuje je do pliku (rozdział 9) |
| Alt+J, Alt+I | praca wielooperatorska: stanowiska w sieci i wiadomości, otwiera i zamyka (rozdział 12) |
| Alt+G | praca wielooperatorska: pisze wiadomość do wszystkich stanowisk lub do jednego |
| Ctrl+Shift+Z | cofa ostatnią zmianę w logu |
| Ctrl+Z | sesja QTC (zawody WAE): odbiór, potem nadawanie, potem zamknięta |
| Alt+Q | okno QTC w WAE: odbiór albo nadawanie serii spoza Europy |
| Shift+Alt+Q | prosi o «QTC?» w CW lub RTTY |
| Ctrl+K, Alt+K | w CW klawiatura CW; w RTTY pole wolnego tekstu |
| Ctrl+↑ / Ctrl+↓ | poprzedni / następny spot niebędący duplikatem, pewny i nieukryty przez filtry (przechodzi na S&P; nie podczas nadawania) |
| PgUp / PgDn | prędkość CW ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotor w kierunku stacji |
| Alt+Shift+L | rotor, droga długa |
| Del (w logu) | usuwa zaznaczone QSO, po potwierdzeniu |
| Alt+H | okno skrótów klawiszowych (także **Aiuto › Tasti rapidi**, Pomoc › Skróty klawiszowe) |

**Comandi nel campo nominativo** (Polecenia w polu znaku) (jak w QARTest: wpisuje się je i zatwierdza klawiszem Enter):

| Polecenie | Działanie |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | zmienia emisję |
| BM | pokazuje lub ukrywa mapę pasma (= Ctrl+A) |
| RPT / NORPT | automatyczne CQ włączone / wyłączone: przy włączonym RPT, w trybie RUN, F1 (lub Enter przy pustym polu) uruchamia CQ, które samo się powtarza po 3 s przerwy od końca komunikatu; zatrzymuje się, gdy tylko wpiszesz znak, gdy zmienisz częstotliwość, klawiszem Esc, innym makrem, przejściem na S&P, gdy komunikat nie wyjdzie, lub poleceniem NORPT |
| RPTn | jak RPT z przerwą n sekund (np. RPT5), która zostaje jako ustawienie |
| CWABBREV lub CWA | skrócone cyfry w numerze kolejnym CW, każde polecenie przechodzi do następnego kroku: brak → 0 = T → 0 = T i 9 = N |
| NOCWABBREV lub NOCWA | numer kolejny CW cyframi (599 pozostaje 5NN) |
| LEADINGZERO lub LZ / NOLEADINGZERO lub NOLZ | numer kolejny CW z zerami wiodącymi lub bez (001 / 1) |
| IMPORTCAB | importuje log Cabrillo, ADIF lub EDI |
| RUN / MULT | ten komputer to RUN (TX1) lub MULT (TX2); przy jednym komputerze dotyczy następnych QSO, jeśli kategoria ma dwa sygnały |
| OPON | zmienia bieżącego operatora (trafia do QSO, także tych z WSJT-X); po otwarciu innego logu wraca operator stacji. W IAC wybiera operatora z grupy, który wnosi własny znak |
| CLEARLOG | usuwa wszystkie QSO i QTC z logu po wpisaniu CANCELLA dla potwierdzenia. Najpierw robi jego kopię obok logu (zostaje 5 ostatnich): jeśli kopia się nie uda, niczego nie usuwa. W pracy wielooperatorskiej tylko ze stanowiska głównego |
| SAVELOGX | kopia logu w katalogu głównym dysku X (tylko Windows), np. SAVELOGE; jeśli się nie uda, mówi o tym |
| liczba | QSY: częstotliwość w kHz (lub tylko kHz w obrębie bieżącego pasma) |

| Mysz | Gdzie | Działanie |
|---|---|---|
| kliknięcie / prawy przycisk | przycisk emisji | następna emisja (na KF także RTTY) / wszystkie emisje |
| prawy przycisk | przycisk F | otwiera makro tego klawisza, w używanej serii (RUN lub S&P) |
| kliknięcie | pasmo na pasku radia | QSY na to pasmo |
| kliknięcie / Ctrl+kliknięcie | stan wzmacniacza | OPER/STBY / reset alarmów |
| prawy przycisk | stan wzmacniacza (SPE Expert) | panel Experta |
| dwukrotne kliknięcie | wiersz logu | edycja QSO |
| kliknięcie / prawy przycisk | stacja wśród QSO «Da finire» (Do dokończenia) | przywraca częstotliwość, emisję i pola / obraca antenę lub usuwa stację |
| kliknięcie / prawy przycisk | «↺ 30 s» na dolnym pasku | odtwarza ostatnie 30 sekund / zapisuje je do pliku |
| kliknięcie | znak w Check partial | do pola znaku |
| kliknięcie | spot | QSY, emisja spotu, znak, S&P; drugie kliknięcie spotu «UP 2» włącza split |
| kliknięcie | znacznik «CQ» na mapie pasma | wraca do CQ, jak Ctrl+Q |
| kliknięcie / Shift+kliknięcie / prawy przycisk | Testo ricevuto (tekst odebrany) | znak / wymiana / litery ↔ cyfry |
| Ctrl+kliknięcie | znak w Testo ricevuto (Tekst odebrany; CW i RTTY) | do kolejki (rozdział 5) |
| prawy przycisk | Tekst odebrany w CW albo z dala od słów w RTTY | menu «Wyczyść tekst» |
| prawy przycisk | mapa pasma | usuwa spot pod kursorem, spoty z pasma lub wszystkie; «… è di…» (… jest z…) |
| prawy przycisk | wiersz logu | edytuje QSO |
| Ctrl+prawy przycisk | wiersz logu | menu tego QSO: edytuj, nie licz, usuń, «… è di…» (… jest z…), odsłuchaj; oraz widoczne wiersze |
| prawy przycisk | puste miejsce w logu | widoczne wiersze; dla zaznaczonego QSO: edytuj, nie licz, usuń, «… è di…» (… jest z…), odsłuchaj |
| kliknięcie − i +, kółko | prędkość CW obok TUNE | ±1 WPM |
| kliknięcie, kółko | wodospady | rozdziały 7 i 8 |

## 17. Regulaminy: comiesięczna kontrola i dołączone zawody

### Dołączone zawody

Definicje to 435 plików JSON w `data/contests/`; pełna lista, z kodem Cabrillo, emisjami i stanem reguł, jest w `docs/CONTEST.md`. Każda definicja pochodzi z oficjalnego regulaminu; te oznaczone «da verificare» (do sprawdzenia; około pięćdziesięciu) należy przed zawodami porównać z regulaminem. Listy dopuszczalnych wartości (prowincje, stany, sekcje, hrabstwa…) są w `data/lists/`; do tego samego folderu można dodać pliki `.sec` z N1MM i `.mlt` z QARTest.

### Comiesięczna kontrola

Raz w miesiącu, dwie minuty po uruchomieniu i bez przeszkadzania, program pobiera oficjalne strony regulaminów (301 zawodów ma adres) i porównuje je z poprzednim razem. Pierwsza kontrola zapisuje tylko stan wyjściowy.

- **Aiuto › Controlla adesso i regolamenti** (Pomoc › Sprawdź teraz regulaminy): kontrola od razu (kilka minut).
- **Aiuto › Regolamenti cambiati…** (Pomoc › Zmienione regulaminy…): data ostatniej kontroli i zawody, których strona się zmieniła; kliknięcie wiersza otwiera oficjalną stronę. Sprawdź ponownie regulamin i w razie potrzeby punkty i mnożniki.

Jeśli są zmienione regulaminy, informuje o tym komunikat na dolnym pasku.

## 18. Problemy i pliki diagnostyczne

### Błędy

Nieoczekiwany błąd nie zamyka programu: nadawanie się zatrzymuje, pojawia się okno **Errore imprevisto** (Nieoczekiwany błąd) z przyczyną i pracuje się dalej.

Błędy zapisywane są w `errori.log` w folderze `diagnosi` profilu (**Aiuto › Apri cartella della diagnosi**, Pomoc › Otwórz folder diagnostyki). Powyżej 2 MB plik staje się `errori.log.1` i otwierany jest nowy.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Pomoc › Utwórz plik diagnostyczny dla twórców…) zapisuje plik zip w wybranym miejscu, zawierający:

- `sistema.txt`: wersja, system, procesory, AVX2, audio, DeepRTTY, DeepCW, zawody, QSO, bazy danych, radio;
- `errori.log` (i `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: ustawienia bez haseł, kluczy, adresów e-mail, użytkowników i adresów.

Nic nie jest wysyłane automatycznie: zip wysyłasz sam, jeśli chcesz.

### Dziennik szczegółowy

**Aiuto › Registro dettagliato › Acceso** (Pomoc › Dziennik szczegółowy › Włączony) zapisuje w `dettaglio.log` (folder `diagnosi`), co robi program, z czasami i błędami. Domyślnie jest wyłączony: włącz go, powtórz problem i utwórz plik diagnostyczny. W tym samym menu wybierasz tematy (radio, dźwięk, sieć, panadapter, zawody) i usuwasz dziennik.

Temat **Wszystkie spoty i band map** zapisuje każdą linię z klastra, odrzucone spoty z powodem, przesunięte stacje, znaczniki SSB? i kliknięcia. To dużo linii: jeśli nie są potrzebne, wyłącz go.

Czasy są w UTC, a jednakowe wiersze blisko siebie są zliczane. Zostają najwyżej 4 pliki po 5 MB. Hasła, klucze i adresy e-mail są usuwane, a lokator skracany do 6 znaków; znaki wywoławcze i nadane komunikaty zostają.

Jeśli program się nie otwiera, uruchom go z `--verboso`: zapisuje wszystko od pierwszej chwili, tylko ten jeden raz. Moduł VHF zapisuje w `dettaglio-vhf.log`.

### Częste problemy

| Problem | Co zrobić |
|---|---|
| «il PTT non è pronto» (PTT nie jest gotowe) | nie ma portu PTT albo radio nie odpowiada: sprawdź kabel i **PTT** w Impostazioni › Radio (Ustawienia › Radio). Przy następnym komunikacie program próbuje ponownie |
| «Hamlib non trovata» (nie znaleziono Hamlib) | Windows: Hamlib jest w pakiecie; Linux: zainstaluj `libhamlib4`; macOS: Hamlib z Homebrew; albo wpisz **Cartella di Hamlib** (folder Hamlib) |
| «La porta del CAT è aperta da Hamlib» (port CAT jest otwarty przez Hamlib) | włącz **Porta condivisa (ponte interno)** (wspólny port, wewnętrzny mostek), aby używać DTR/RTS na tym samym porcie |
| «CAT perso» (CAT zerwany), częstotliwość na czerwono | radio nie odpowiada: sprawdź kabel, zasilanie i port. Log działa dalej; potwierdź pasmo przy pierwszym QSO (rozdział 10) |
| «PTT non rilasciato: controlla la radio» (PTT niezwolnione: sprawdź radio) | sprawdź, czy radio wciąż nadaje, i w razie potrzeby je wyłącz; Esc ponawia próbę. Często to prąd w.cz. w kablu USB (rozdział 10) |
| port szeregowy nie otwiera się w Linuksie | dodaj użytkownika do grupy `dialout` |
| RTTY w FSK nie nadaje | sprawdź port i linię FSK albo wybierz AFSK |
| «WSJT-X non collegato» (WSJT-X niepołączony) | port 2237 jest używany przez inny program: użyj adresu multicast 224.0.0.1 |
| dekoder CW niedostępny | wejście audio może być zajęte: program próbuje 5 razy; sprawdź **Ingresso** (wejście) audio |
| czarne okno, migotanie, zawieszanie | **Disegno software** (renderowanie programowe) w Radio, keyer e audio; albo uruchom z `--render=software` (lub `--render=wgl` dla OpenGL) |
| komputer zwalnia z dekoderem C | tryb lekki włącza się sam na komputerach bez AVX2 z 1–2 procesorami; zmienna `YA_DEEPRTTY=low` go wymusza, `full` go wyłącza |
| «Nessuna banca dati» (brak bazy danych) | skopiuj Master.dta, MASTER.SCP lub call history do folderu `dati` albo pobierz MASTER.SCP z menu |
| «Cluster non collegato» (klaster niepołączony) | wybierz węzeł i włącz **Connetti all'avvio** (połącz przy uruchomieniu); potrzebny jest znak w Stazione |

### Testy bez radia

Zmienne środowiskowe `YA_RTTY_WAV` i `YA_CW_WAV`, ze ścieżką do pliku WAV, zastępują audio z radia, w czasie rzeczywistym i w pętli: służą do testowania dekoderów RTTY i CW bez radia.

## 19. Licencja i podziękowania

YA-CONTEST jest wolnym oprogramowaniem: GNU General Public License v3.0 lub nowsza (plik `LICENSE`). Bez żadnej gwarancji. Autor: IC8TEM.

| Część | Podziękowania |
|---|---|
| Silnik RTTY | IonoTTY autorstwa OK2ZAW (GPL-3) |
| Dekoder C | DeepRTTY autorstwa e04, uruchamiany jak w IonoSpotter |
| Dekoder i wodospad CW | CWKey autorstwa IZ0JNY (GPL-3), współtworzony z IC8TEM; paleta z IP-TRX-CTRL autorstwa IC8TEM |
| DeepCW | sieć autorstwa e04 (deepcw-engine, MIT), przeniesiona do C# przez IZ0JNY, z ONNX Runtime (MIT, Microsoft) |
| CAT i rotory | Hamlib (LGPL-2.1) |
| Rotory i CALL3 | pomysły i sterowniki z YA-ROT autorstwa IC8TEM |
| Icom w sieci | przeniesione z wfview (GPL-3), który z kolei opiera się na kappanhang (HA2NON, ES1AKOS, W6EL) |
| Skop Kenwood i Yaesu | instrukcje poleceń Kenwood; formaty (tylko dane) z wfview i n1mm-scope-bridge autorstwa N0RC (GPL-3), Yaesu_ACC_Spectrum autorstwa MM5AGM (GPL-3), open890 i ts890-n1mm-spectrum autorstwa G4IVV (MIT) |
| Stacja zdalna IP-TRX-CTRL | protokół, szyfrowanie, parowanie, kodek i skop Icom przejęte z IP-TRX-CTRL autorstwa IC8TEM (AGPL-3.0, ponownie użyte przez autora w YA-CONTEST na GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), na bazie libopus Xiph.Org i innych |
| Italab | z PC Controller 1K autorstwa IC8TEM |
| Podziękowania | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Audio | miniaudio |
| Redukcja szumów w SSB | RNNoise 0.1.1, autorzy Jean-Marc Valin, Xiph.Org i Mozilla (BSD-3-Clause, plik `RNNOISE-BSD.txt`) |
| Kraje | cty.dat autorstwa AD1C (country-files.com) |
| Strefy CQ i ITU | HB9HIL/hamradio-zones-geojson (MIT) |
| Mapa statystyk | wybrzeża i granice Natural Earth (domena publiczna); styl mapy i call area z YA-PROP autorstwa IC8TEM (GPL-3), obszary na podstawie strony Tima Makinsa EI8IC |
| Wysyłanie do QLog | format bazy danych i komunikatów UDP ustalony na podstawie kodu QLog autorstwa OK1MLG (GPL-3) |
| Interfejs | Avalonia (MIT); czcionki Inter i Roboto Mono (SIL Open Font License) |
| Pomysły do RTTY | MMTTY (AFC, ATC, wodospad), 2Tone autorstwa G3YYD (raised cosine, wyciszenie jednego tonu, Repeat Match) |
| Komunikaty głosowe | jak w WavPTT |
| Moduł VHF | czat ON4KST i aircraft scatter z NBMODES-IC8TEM (GPL-3, IC8TEM); format protokołu ON4KST z KST4Contest autorstwa DO5AMF (GPL-3); format UDP AirScouta autorstwa DL2ALF; pasma z imienia na czacie, pomysł i przykłady z wtKST autorstwa DL2ALF i DL8AAU (GPL-3); teren Copernicus DEM (DLR, Airbus, UE/ESA) |
| Inspiracja | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Reguły zawodów | z oficjalnych regulaminów organizatorów |

**Aiuto › Informazioni e crediti** (Pomoc › Informacje i podziękowania) pokazuje wersję i podziękowania wewnątrz programu.

## 20. Moduł VHF: czat ON4KST i aircraft scatter

Moduł VHF to drugi program, **YA-CONTEST-VHF**, przeznaczony na drugi ekran podczas zawodów VHF/UHF. Instaluje się razem z YA-CONTEST (w menu Start: «YA-CONTEST VHF»), ale uruchamia się tylko wtedy, gdy YA-CONTEST już działa: w przeciwnym razie pokazuje ostrzeżenie i się zamyka. Otwarty może być tylko jeden naraz: przy ponownym otwieraniu ostrzeżenie mówi, że już jest. Dzięki temu program główny pozostaje lekki. W zawodach UKF, które używają któregoś z pasm tego stanowiska, otwiera się sam, nie przejmując klawiatury, i zamyka razem z programem. W zawodach, które mają też pasma KF, otwiera się dopiero, gdy radio przejdzie na jedno z tych pasm od 50 MHz w górę. Jeśli zamkniesz go sam, nie wraca, dopóki nie zmienisz zawodów. Otwiera się go też przez **Visualizza › Apri il modulo VHF** (Widok › Otwórz moduł VHF); samoczynne otwieranie wyłącza się przez **Impostazioni › Modulo VHF da solo nei contest VHF** (Ustawienia › Moduł VHF sam w zawodach UKF).

> ℹ Uwaga: Połączenie między dwoma programami jest lokalne (127.0.0.1, port 12071). Włącza się je w **Impostazioni › Rete… › Collegamento modulo VHF** (Ustawienia › Sieć… › Połączenie z modułem VHF) (domyślnie włączone).

### Co pobiera z YA-CONTEST

- twój znak i lokator, zawody i ich pasma;
- log: z kim już masz łączność i na jakich pasmach;
- pasmo radia;
- znak, który wpisujesz w polu: jeśli jest na czacie, staje się wybraną stacją.

Z modułu możesz wysłać wybrany znak do YA-CONTEST (**Metti nel campo** (Wstaw do pola) lub dwuklik na użytkowniku) i obrócić rotor w jego stronę (**Gira il rotore** (Obróć rotor)); ze skedów także częstotliwość i emisję (zob. **Sked** niżej). Lokator trafia tam jako zaproponowany, do potwierdzenia. Jeśli w polach jest kompletne, niezapisane QSO, pierwsze polecenie ostrzega, a drugie zostaje wykonane; podczas nadawania polecenie nie jest wykonywane.

### Kreator konfiguracji modułu VHF (Procedura guidata)

**Procedura guidata** (Kreator konfiguracji), obok **Impostazioni…** (Ustawienia…), ustawia moduł strona po stronie: połączenie, czat, ostrzeżenia, samoloty, antena, obchód nasłuchu, teren i tropo, panadapter, funkcje opcjonalne. Pokazuje tylko strony przydatne dla pasm zawodów i podłączonych urządzeń; **Mostra tutto** (Pokaż wszystko) pokazuje wszystkie.

- **Avanti** (Dalej) potwierdza i zapisuje stronę; **Salta** (Pomiń) zostawia ją bez zmian.
- **Finisci dopo** (Dokończ później; lub Esc) wychodzi i zachowuje to, co potwierdziłeś; **Annulla** (Anuluj) przywraca wszystko tak, jak było.
- **Prova la chat** (Wypróbuj czat) i **Prova le fonti** (Wypróbuj źródła) działają tylko po kliknięciu.
- Za pierwszym razem proponuje go wiersz u góry, nigdy w trakcie zawodów: **Comincia** (Zacznij) go otwiera, **Togli questa riga** (Usuń ten wiersz) usuwa tę propozycję na zawsze.

### Czat ON4KST

Potrzebne jest konto na on4kst.org (znak i hasło). Wpisz je w **Procedura guidata** (Kreator konfiguracji) lub w **Impostazioni…** (Ustawienia…) modułu; hasło jest przesyłane otwartym tekstem, więc użyj takiego, które służy tylko do czatu. Pokój wybiera się sam na podstawie pasma (50/70 MHz, 144/432 MHz, mikrofale…) albo ręcznie i zawsze jest widoczny na pasku stanu. Jeśli zmienisz pasmo i potrzebny jest inny, pojawia się **Passa a …** (Przejdź do …): zmiana następuje tylko wtedy, gdy to naciśniesz.

- Po lewej wiadomości: na pomarańczowo te do ciebie, na żółto te od wybranej stacji, na szaro twoje.
- Po prawej użytkownicy z lokatorem, odległością IARU w km, azymutem, najbliższym oknem aircraft scatter (✈) i pasmami, na których już jest łączność. Na **zielono** ci, z którymi trzeba jeszcze zrobić łączność na bieżącym paśmie, na **szaro** ci, z którymi już jest; kursywą nieobecni. **Nascondi già collegati** (Ukryj już zaliczonych) usuwa ich z listy. Wielu wpisuje pasma w imieniu («Ronny 2m-9cm», «23/13/6/3», «SWL»): moduł pokazuje je po znaku «+», a na **jasnoniebiesko** tych, którzy podają tylko inne pasma. Nad listą wybierasz kolejność (znak, azymut, odległość), największą odległość w km, **Nascondi assenti** (Ukryj nieobecnych) i **Solo questa banda** (Tylko to pasmo); kto nie podaje pasm, zawsze zostaje na liście.
- **Enter** wysyła wiadomość; przy włączonym **Diretto a …** (Bezpośrednio do …) staje się ona «/cq ZNAK …» tylko dla stacji wpisanej tam obok. Ten znak zmieniasz sam, wybierając stację; podczas pisania sam się nie zmienia, nawet jeśli w YA-CONTEST wstawisz do pola inny znak.
- **Przyciski gotowych wiadomości** (Sked teraz, Wołam cię, Poczekaj, Dziękuję…) wpisują tekst do wiersza: czytasz go i sam wysyłasz. Zmienia się je w **Impostazioni…** (Ustawienia…), po jednej w wierszu, «napis | tekst», najwyżej 12; w tekście działają `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` i `{TIME+10}`. Pusta lista = brak przycisków.
- W zawodach, jeśli w wiadomości są dane QSO (raport z numerem lub lokatorem), ostrzeżenie o tym mówi, bo wiele regulaminów zabrania przekazywania ich na czacie; aby ją wysłać, potrzebny jest drugi Enter.
- Jeśli czytasz stare wiadomości, lista się nie przesuwa: **↓ N nuovi** (↓ nowe: N) przenosi na koniec.
- Gdy ktoś do ciebie napisze albo czat się zerwie, żółty pasek pojawia się także w YA-CONTEST: **Rispondi** (Odpowiedz; Alt+O) przygotowuje odpowiedź. Jeśli w polu jest już wiadomość do innej stacji, zostaje tam, a moduł o tym mówi: wyślij ją lub usuń, a potem odpowiedz.

> ⚠ Ostrzeżenie: Moduł nigdy sam nie pisze na czacie: każda wiadomość wychodzi od ciebie.

### Sked

Pod listą użytkowników znajduje się panel **Sked**. Moduł czyta wiadomości między tobą a inną stacją (bezpośrednie lub publiczne z twoim znakiem) i rozpoznaje propozycje skedów z częstotliwością i godziną, na przykład «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Rozumie słowa używane przy skedach (propozycje, potwierdzenia, «dzięki za QSO», rezygnacje, «za 5 minut», «teraz») po angielsku, włosku, niemiecku (także szwajcarskim, austriackim i luksemburskim), francusku (także belgijskim), niderlandzku/flamandzku, duńsku, szwedzku, norwesku, islandzku, fińsku, estońsku, łotewsku, litewsku, polsku, czesku, słowacku, słoweńsku, chorwacku, serbsku, bośniacku, czarnogórsku, macedońsku, bułgarsku, rosyjsku, ukraińsku, białorusku, rumuńsku, węgiersku, albańsku, grecku, turecku, hiszpańsku, katalońsku, galicyjsku, baskijsku, portugalsku, maltańsku, irlandzku, walijsku, gruzińsku i ormiańsku (także zapisane literami łacińskimi i bez znaków diakrytycznych). Dla każdego skedu: godzina UTC, znak, lokator (z wiadomości lub z listy użytkowników), częstotliwość, pasmo, emisja i stan.

| Stan | Kiedy |
|---|---|
| proposto (zaproponowany) | jedna z dwóch stacji zaproponowała częstotliwość i godzinę |
| confermato (potwierdzony) | przyszło «ok», «cfm», «rr», «va bene»… (także w tej samej wiadomości co propozycja) |
| fatto (zrobiony) | QSO z tą stacją na tym paśmie jest w logu YA-CONTEST albo na czacie przyszło «tnx qso» |
| scaduto (wygasły) | minęło 15 minut od ustalonej godziny bez QSO |
| annullato (anulowany) | jedna z dwóch stacji zrezygnowała na czacie |

- Trzy minuty przed godziną (zmienia się to w **Impostazioni…** (Ustawienia…)) i o czasie pojawia się żółty pasek, tutaj i w YA-CONTEST, który zostaje, dopóki nie odpowiesz: **Vai** (Idź; Alt+O), **Aspetta** (Poczekaj) 2, 5 (Alt+P) lub 10 minut, albo ✕ (Alt+X). Wiersz skedu staje się **pomarańczowy**, a o czasie **fioletowy** przez dwie minuty. Z włączonym **Suono** (Dźwięk) słychać też systemowy dźwięk ostrzeżenia.
- Powiadamiają skedy potwierdzone i propozycje innych, nie twoje zaproszenia bez odpowiedzi: te zostają na żółto i znikają 5 minut po ustalonej godzinie.
- Ostrzeżenie pojawia się także, gdy dwa skedy dzieli mniej niż 5 minut albo gdy po 5 minutach nie ma QSO: **Sposta …** (Przesuń …) i **Riprova…** (Ponów…) przygotowują wiadomość, a wysyłasz ją sam.
- **Vai** (Idź) (lub dwuklik na wierszu, lub Enter): YA-CONTEST przechodzi na częstotliwość skedu (rzeczywistą: o transwerter dba program), ustawia emisję, wstawia znak i lokator do pola i, przy włączonym **Gira il rotore** (Obróć rotor) i skonfigurowanym rotorze, obraca antenę w stronę stacji. **Shift+kliknięcie** na Vai (lub pozycja menu pod prawym przyciskiem) obraca antenę długą drogą (long path). Podczas nadawania **Vai** (Idź) nic nie robi, a ostrzeżenie zostaje.
- **Nuovo…** (Nowy…), **Modifica…** (Edytuj…) i **Elimina** (Usuń) (lub klawisz Del) służą do skedów umówionych głosem, przez telefon lub na innym czacie. Prawym przyciskiem można też zmienić stan.
- Skedy zapisują się dla każdej sesji, w folderze `sked` profilu: po ponownym otwarciu tego samego logu lista wraca.

> ℹ Uwaga: Rozpoznawanie jest ostrożne: wiadomość bez częstotliwości w pasmach zawodów albo bez godziny lub słowa skedowego (sked, QRV, pse, try, ok…) niczego nie tworzy. Jeśli brakuje jakiegoś skedu, dodaj go przyciskiem **Nuovo…** (Nowy…).

### Aircraft scatter

Po wybraniu stacji moduł szuka samolotów, które w ciągu najbliższych 15 minut przelecą nad horyzontem radiowym obu stacji w pobliżu trasy (korytarz 25 km). Dla każdego pokazuje początek, czas trwania, lot, poziom lotu, odległość od trasy i elewację widzianą od ciebie i od DX. Na fioletowo okna otwarte teraz, na czerwono te, które otworzą się w ciągu 3 minut. **Testo AS in chat** (Tekst AS na czat) przygotowuje wiadomość z godziną najsilniejszego odbicia za 2 do 15 minut, do przeczytania i wysłania; wiersz **Da proporre** (Do zaproponowania) mówi, który to samolot i o której godzinie.

**Ostrzeżenie o odbiciu.** Minutę przed najsilniejszym odbiciem w stronę wybranej stacji pojawia się ostrzeżenie, bez dźwięku: **Scrivi in chat…** (Napisz na czacie…; Alt+O) przygotowuje wiadomość. Antena i radio się nie ruszają. Wyłącza się je w **Impostazioni…** (Ustawienia…), sekcja **Avvisi** (Ostrzeżenia).

**Zona forte** mówi, przez ile sekund samolot przelatuje bardzo blisko linii między obiema stacjami, gdzie odbicie jest dużo silniejsze: w połowie trasy 650 km to około 5 km z każdej strony na 144 MHz i 1,7 km na 432 MHz. **Riflessi laterali (beta)**, włączane w ustawieniach, pomaga, gdy góra zamyka linię bezpośrednią: pokazuje samoloty poza linią widziane przez obie stacje. Obaj musicie skierować anteny na samolot, nie na drugą stację; kliknięcie wiersza obraca twoją antenę. Strata ma dwa oszacowania, optymistyczne i ostrożne, bo wciąż brakuje pomiarów. Góry są uwzględniane tylko z terenem Copernicus; przy aktywnym AirScout lista się nie pojawia.

**Rain scatter i FM.** Na mikrofalach, gdy sygnał odbija się od deszczu, głos w SSB często przychodzi zniekształcony: w FM zwykle rozumie się go lepiej. Regulamin IARU Region 1 dopuszcza CW, SSB i FM; inne zawody ograniczają FM do niektórych pasm, a program ostrzega tylko tam, gdzie nie jest dozwolone (w Contest Romagna FM jest ważne od 10 GHz w górę). Raport odbitego sygnału można zakończyć literą «s», na przykład 59s; literą «a», jeśli przychodzi przez zorzę.

Źródła danych o samolotach, próbowane w tej kolejności:

| Źródło | Co jest potrzebne |
|---|---|
| serwer VRS (Virtual Radar Server) | adres, użytkownik i hasło; **Importa il file .feed di AirScout** (Importuj plik .feed z AirScouta) wczytuje je z pliku, którego już używasz z AirScoutem |
| airplanes.live | klucz API (plany są dziś płatne) |
| adsb.fi | nic: otwarte dane, tylko do użytku osobistego |
| OpenSky | client_id i client_secret twojego konta; zapytania zużywają dzienne kredyty |

Dane logowania pozostają w pliku `modulo-vhf.json` twojego profilu, na tym komputerze: nie trafiają do logów ani do plików diagnostycznych.

### AirScout

Jeśli używasz AirScouta autorstwa DL2ALF, włącz jego serwer w opcjach AirScouta (UDP, port 9872): moduł pyta go o trasę do wybranej stacji i pokazuje najbliższe samoloty z ich «potencjałem» (100 = przydatny teraz, 50 = może się stać). **Mostra in AirScout** (Pokaż w AirScoucie) otwiera trasę na jego mapie. Jeśli AirScout nie odpowiada przez 30 sekund, moduł używa obliczeń wewnętrznych.

### Teren (Copernicus)

Bez AirScouta moduł może też sprawdzić widoczność optyczną nad terenem, twoją i DX do samolotu, za pomocą cyfrowego modelu Copernicus (GLO-90, około 90 m; GLO-30 na życzenie). Kafle pobiera się tylko wtedy, gdy włączysz **Scarica il terreno Copernicus** (Pobierz teren Copernicus), i tylko wzdłuż trasy; pozostają w folderze `dem` profilu. W pamięci teren zajmuje najwyżej 300 MB. W **Impostazioni…** (Ustawienia…), w pozycji **Terreno sul disco** (Teren na dysku), widać, ile miejsca zajmuje, a przyciskiem **Svuota** (Wyczyść) go usuwasz (pierwsze kliknięcie prosi o potwierdzenie); potrzebne obszary pobierają się ponownie. Wysokość swojej anteny wpisujesz w **Procedura guidata** (Kreator konfiguracji) lub w **Impostazioni…** (Ustawienia…), gdzie jest też współczynnik k (domyślnie 4/3).

> ℹ Uwaga: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### Narzędzia UKF: Tropo, W wiązce, Wielopasmowo, MS / EME

Na dole, obok zakładki **Aircraft scatter**, jest pięć zakładek pomocy w zawodach. Ustawienia są na końcu **Impostazioni…** (Ustawienia…) modułu, w części «Strumenti VHF» (Narzędzia UKF). Pierwsza, **Kierowanie**, mówi, gdzie warto obrócić antenę: sumuje kilometry stacji jeszcze do zrobienia w każdym kierunku (czat ON4KST, cluster, skedy na najbliższe 10 minut i z małą wagą bazy lokatorów), a niedawno słuchane kierunki przesuwa w dół. **Obróć** lub kliknięcie na róży kieruje tam antenę. **Obchód nasłuchu** przechodzi z jednego kierunku na drugi z czasami, które wpiszesz (azymut/sekundy, np. `325/60, 0/60`), z kierunkami wziętymi **Z najlepszych kierunków** lub **Z najliczniej obsadzonych małych kwadratów**: czeka, gdy nadajesz lub w polu jest znak, i zostaje wstrzymany, jeśli obrócisz antenę w inny sposób. Przystanki w sektorach zabronionych są pomijane. Gdy wołasz CQ, antena nie rusza się sama, nawet w przerwach, a obchód rusza ponownie minutę po ostatnim CQ. Z opcją **Obracaj także, gdy wołam CQ, co N CQ** (domyślnie wyłączona, N = 3) robi N razy CQ na kierunek, słucha przez całą przerwę po ostatnim, a potem obraca; automatyczne CQ czeka, aż antena dojedzie, najwyżej półtorej minuty. Jeśli sam naciśniesz F1, CQ wychodzi od razu. Przy każdym przystanku są miasto i 6-znakowe małe kwadraty z największą liczbą stacji w tym kierunku (np. «Roma JN61FU 23, JN61GV 23»), policzone w bazie robota IARU (iaru.oevsv.at) do 750 km od ciebie; odległość zmienia się w **Małe kwadraty do km**. **Wszystkie małe kwadraty** otwiera pełną listę, kwadrat po kwadracie i dla wszystkich krajów: kliknięcie kieruje tam antenę. Niżej są kroki **±1, ±2, ±5 i ±10** stopni, **swobodny obrót** w obie strony i **STOP**. Z opcją **Uwzględniaj prognozę tropo** stacje dalej niż 200 km mają większą wagę tam, gdzie tropo jest otwarte. Działa od 144 MHz w górę; na 50 i 70 MHz z własnym polem wyboru; na KF jest wyłączone. Bez rotora pozostaje przypomnieniem o ręcznym obracaniu.

**Tropo** — prognoza propagacji troposferycznej na najbliższe 72 godziny, liczona silnikiem **LIVETROPOVHF** autorstwa IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): mapy indeksu tropo Williama Hepburna (dxinfocentre.com) i F5LEN (tropo.f5len.org) są odczytywane kolor po kolorze i próbkowane wzdłuż koła wielkiego od twojego lokatora w stronę głównych krajów (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Afryka Północna…). W polu obok przycisku **Odśwież** wybiera się źródło: obie mapy lub tylko jedną, albo **własna (GFS)**, domyślne: prognozę «Propria» z LIVETROPOVHF, liczoną przez moduł z profili modelu GFS (NOAA). Obejmuje około 1000 km wokół twojego 4-znakowego kwadratu, co 3 godziny na 3 dni, z tym samym indeksem od 0 do 10, dla 144 MHz. Pobiera około 1,5 MB w półtorej minuty, jeśli pobieranie jest włączone, przy każdym nowym przebiegu modelu (cztery dziennie); jeśli NOAA nie odpowiada, próbuje Open-Meteo. Cienkie dukty przy ziemi mogą jej umknąć.

- Tabela ma wiersz na każdy kierunek (azymut i odległość) i kolumnę co 6 godzin; liczba to średni indeks na trasie, w kolorach legendy Hepburna. «Fino a» (Do) to odległość, do której średnia pozostaje na poziomie 3 lub wyżej.
- Róża po lewej pokazuje te same kierunki o godzinie wybranej w **Ora** (Godzina): kolorowy promień sięga tak daleko, jak daleko kanał pozostaje otwarty.
- U góry najlepsze przewidywane otwarcie, z azymutem, na który obrócić antenę, i pasmami do spróbowania (indeks 2–4: 144; 4–6: także 432; 6–8: także 1296; od 8: dukt, także mikrofale), ograniczonymi do pasm zawodów.
- Kliknięcie wiersza (lub promienia): szczegóły i **Gira il rotore** (Obróć rotor) w tym kierunku.
- Mapy są pobierane tak jak w LIVETROPOVHF (te same strony, te same pliki, co 6 godzin) i przechowywane w folderze `tropo` profilu: po ponownym otwarciu modułu w ciągu 6 godzin nie są pobierane ponownie. Jeśli łącze zerwie się w połowie, dla brakujących godzin zostają poprzednie mapy, a ponowna próba następuje po godzinie. Jeśli wskażesz folder zainstalowanego **LIVETROPOVHF** i są tam świeże mapy (folder `Dati`), moduł używa ich bez pobierania czegokolwiek; **Apri LIVETROPOVHF** (Otwórz LIVETROPOVHF) uruchamia program z pełną mapą i spotami w czasie rzeczywistym.

**Mappa tropo** (Mapa tropo), przycisk u góry modułu, otwiera okno z prognozą liczoną przez YA-CONTEST z danych modelu pogodowego GFS. Kolory idą od słabych do bardzo silnych warunków: strzałkami oglądasz najbliższe 24 godziny, przyciskami u góry zmieniasz pasmo. Okno nie odbiera klawiatury polu QSO i umieszczasz je, gdzie chcesz.

Gdy tylko się otworzy, moduł sam szuka duktów, czyli warstw powietrza, które niosą sygnał daleko. Zielona linia w stronę kraju: dukt prawdopodobny; pomarańczowa: możliwy; fioletowa przerywana: za mało danych; cienka szara: brak duktu. Przerywana zielona lub pomarańczowa linia oznacza, że dukt pojawi się później, o godzinach podanych pod krajem. Po kliknięciu kraju czytasz na dole, między jakimi wysokościami leży dukt, czy twoja antena jest wewnątrz, o jakich godzinach (UTC) i na jakich pasmach. **Gira a…** (Obróć na…) obraca antenę; sama nie rusza się nigdy.

Za pierwszym razem pobranie danych zajmuje około dwóch minut i można je anulować; potem najwyżej raz na 6 godzin. W **Impostazioni…** (Ustawienia…), w części «Strumenti VHF» (Narzędzia UKF), wyłączasz przycisk, automatyczne szukanie lub pobieranie i wpisujesz wysokość terenu: jeśli jest pusta, obowiązuje wysokość z już pobranego terenu albo, jeśli go brakuje, z modelu, która w pobliżu wybrzeży i gór może być daleka od prawdziwej. Oczka siatki mają około 100 km: prognoza mówi, gdzie próbować, nie gwarantuje łączności.

> ℹ Uwaga: Indeks to prognoza modelowa: zawsze potwierdzaj ją beaconami i spotami z klastra.

**W wiązce** — kto jest teraz w listku głównym anteny. Azymut pochodzi z rotora YA-CONTEST (z **Segui il rotore** (Śledź rotor)); bez rotora wybierasz go ręcznie. Szerokość wiązki dla pasma ustawia się w **Impostazioni…** (Ustawienia…) (domyślnie 30° na 144, 20° na 432, 12° na 1296). Dopóki moduł jest otwarty, obowiązuje ona także dla ostrzeżenia «fuori dal fascio» (poza wiązką) w YA-CONTEST.

- Źródła: użytkownicy czatu ON4KST (pogrubieni), spoty z klastra od 50 MHz w górę z lokatorem (z komentarza lub z baz danych), bazy lokatorów (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, z tych samych folderów co YA-CONTEST).
- Na szaro ci, z którymi już pracowałeś na bieżącym paśmie, na pomarańczowo z ★ nowe kwadraty; na dole lista nowych kwadratów w tym kierunku. Kolejność według punktów (najpierw nowe) lub według odległości.
- Kliknięcie wiersza wpisuje znak i lokator w pole YA-CONTEST.

**Wielopasmowo** — po każdym QSO pojawiają się wyższe pasma zawodów z tą stacją: już zrobione lub do zrobienia, gdzie jest aktywna (czat ON4KST teraz, baza EME/GHz, logi poprzednich zawodów w folderze logów) i punkty (km IARU). Kliknij pasmo, aby przygotować wiadomość (domyślnie «QSY 432.200?», do edycji). **Invia in chat e crea gli sked** (Wyślij na czacie i utwórz skedy) wysyła ją prywatnie na czacie ON4KST i dodaje do listy Sked pozycję dla każdego pasma do zrobienia (pierwsza za 3 minuty, potem co 3); **Solo sked** (Tylko sked) nie pisze na czacie. Pasma, które stacja podaje w swoim imieniu na czacie, są oznaczone «dichiarata in chat» (podane na czacie).

**MS / EME** — wpisz lokator korespondenta (lub wybierz stację na czacie).

- Po lewej najbliższe maksima głównych rojów meteorów (Kwadrantydy, Lirydy, Eta Akwarydy, dzienne Arietydy i Zeta Perseidy, Południowe Delta Akwarydy, Perseidy, Drakonidy, Orionidy, Leonidy, Geminidy, Ursydy), z datą liczoną co roku z długości ekliptycznej Słońca i ZHR z kalendarza IMO (International Meteor Organization). Kliknij rój, aby go wybrać.
- Pośrodku, godzina po godzinie, położenie radiantu widziane ze środka trasy łączności i szacunek wydajności (na żółto najlepsze godziny): radiant musi być nad horyzontem, najlepiej na średniej wysokości i z boku trasy. Strona mówi, w którą stronę przesunąć antenę o kilka stopni.
- Po prawej Księżyc (azymut i elewacja u ciebie i u korespondenta) oraz okna EME na najbliższe 48 godzin, czyli kiedy Księżyc jest powyżej minimalnej elewacji (domyślnie 5°) u obu stacji. Położenie Księżyca pochodzi z LIVETROPOVHF (dokładność około 0,3°). U góry są też Doppler twojego echa i Doppler z korespondentem oraz **Śledź Księżyc**, który każe go śledzić rotorowi YA-CONTEST (rozdział 10, «Rotory»).

### Panadapter w module UKF

Zakładka **Panadapter** (na dole, obok **Aircraft scatter**) pokazuje ten sam panadapter co YA-CONTEST — widmo, wodospad, zoom, stałą skalę, kolory, etykiety z klastra, czatu ON4KST (na fioletowo) i skimmera — ale na drugim ekranie, razem z czatem. **Stacca in una finestra** (Odłącz do okna) przenosi go do osobnego okna; po jego zamknięciu wraca do zakładki.

- **SDR używa tylko jeden program naraz.** **Apri il panadapter** (Otwórz panadapter) prosi YA-CONTEST o SDR: tam panadapter (i odbiór CW z SDR) się zamyka, a SDR otwiera się w module. Jeśli ponownie otworzysz panadapter w YA-CONTEST, moduł zamyka swój, a SDR wraca do programu głównego; po zamknięciu modułu SDR jest wolny. Aby SDR zawsze zostawał w programie głównym, odznacz **Panadapter nel modulo VHF** (Panadapter w module UKF) w **Impostazioni › Radio, keyer e audio… › Panadapter** (Ustawienia › Radio, kluczownik i audio… › Panadapter): moduł dostaje odmowę z powodem.
- **Źródło i ustawienia** (SDRplay, IC-7610, TCI lub ExtIO, wzmocnienia, transwerter, wyjście IF radia, przesunięcie i odwrócenie IC-7610, kanały i próg skimmera) pozostają te z YA-CONTEST: moduł otrzymuje je przy połączeniu. W module wybiera się tylko prędkość wodospadu, uśrednianie, kolory, skalę, spoty i skimmer.
- **Kliknięcia wykonuje YA-CONTEST**: kliknięcie = QSY, prawy przycisk = split (TX na klikniętej częstotliwości; prawy przycisk na czerwonej linii = split wyłączony), kliknięcie etykiety = QSY i znak w polu jak w band map. Obowiązują te same zasady co w programie głównym: brak nadawania w segmentach beaconów, żadnych poleceń podczas nadawania.
- **Skimmery CW i RTTY**: działają w module na I/Q, które moduł otrzymuje, każdy ma własne pole wyboru; znaki trafiają do band map YA-CONTEST (SKM, beacony na bursztynowo) i wracają na panadapter jako etykiety.

**IC-7610 powyżej 50 MHz.** IC-7610 odbiera do 60 MHz (KF i 6 m). Od 4 m w górę (70, 144, 432 MHz…) potrzebny jest transwerter radia (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Ustawienia › Radio, kluczownik i audio… › Transwerter › Tabela pasm…)): skala pokazuje wtedy prawdziwą częstotliwość (p.cz. + oscylator), a kliknięcia wracają na p.cz. Jeśli brakuje transwertera albo jego oscylator nie wprowadza pasma w zakres radia, zamiast skali pojawia się ostrzeżenie «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 powyżej 50 MHz: potrzebny transwerter dla pasma …) z przyciskiem **Apri le impostazioni…** (Otwórz ustawienia…) (otwiera zakładkę Transverter w YA-CONTEST); skimmer zatrzymuje się, dopóki skala nie jest prawdziwa. Ta sama zasada obowiązuje w panadapterze YA-CONTEST.
