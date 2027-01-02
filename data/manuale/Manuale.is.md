# YA-CONTEST - Notendahandbók

## 1. Hvað er YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") er dagbókarforrit fyrir HF- og VHF-keppnir radíóamatöra, skrifað af IC8TEM. Það keyrir á Windows (frá Windows 7 SP1 til Windows 11), Linux og macOS, í C# með .NET 8 og Avalonia. Það er frjáls hugbúnaður: GNU General Public License v3.0 eða síðari útgáfa.

Forritið hefur **aðeins einn glugga**, sem lagar sig að skjánum: frá fartölvu með 1024×768 upp í skjá með 1920×1080 og stærri. Í glugganum eru dagbókin, kallmerkjareiturinn með skiptiupplýsingunum, fjölvarnir F1–F12, check partial, stigin, cluster, kortið, móttekinn RTTY- og CW-texti með fossritinu, og QTC-spjaldið í WAE.

Hvað það gerir, í stuttu máli:

| Hluti | Innihald |
|---|---|
| Keppnir | 435 keppnisskilgreiningar í `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE með QTC, RTTY-keppnir, VHF IARU og ARI, QSO party…); einnig er hægt að flytja inn UDC-skilgreiningar frá N1MM |
| Stig | í rauntíma: tvítekningar, margfaldarar, staða kallmerkisins á hverju tíðnisviði, fjarlægðir og stefna (azimuth), rate, ODX |
| Innsláttur | Enter ESM eins og í N1MM eða í CT/QARTest-stíl, check partial (Master.dta, MASTER.SCP), N+1, call history, lokatorar, athugun skiptiupplýsinga áður en skráð er |
| Stöð | CAT með Hamlib (COM/USB-tengi með innri brú, eða rigctld), nettengdar stöðvar frá Icom og Kenwood TS-890/TS-990 með LAN-hljóði, PTT, TUNE |
| CW | WinKeyer, DTR/RTS-línur, hljóðtónn eða CW um CAT; CW-afkóðari með láréttu fossriti og DeepCW; CW-lyklaborð |
| RTTY | móttaka með IonoTTY-vélinni (afkóðarar A, B og C = DeepRTTY), lóðrétt fossrit eins og í MMTTY, AFC, ATC, þöggun eins tóns, Repeat Match; sending í AFSK eða FSK |
| SSB | WAV-talskilaboð unnin eins og í WavPTT (hljóðstyrkur, sía, þjappa), tal sett saman staf fyrir staf, TCI |
| Jaðarbúnaður | magnarar (Italab, ACOM, SPE, Elecraft, PowerGenius XL), snúningsmótorar (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Net | telnet-cluster með skimmer, UDP eins og í N1MM, WSJT-X/JTDX/MSHV, stig á netinu, Club Log, QRZ.com, margir stjórnendur með interlock |
| Útflutningur | Cabrillo 3, ADIF, EDI (ein skrá á hvert tíðnisvið), CSV, QSL-miðar, samantekt; innflutningur á Cabrillo, ADIF og EDI |
| Öryggi dagbókarinnar | hvert QSO er skrifað strax á disk, afturköllun, öryggisafrit í möppu |

**Helstu þakkir.** RTTY-vél: IonoTTY eftir OK2ZAW (GPL-3). Afkóðari C: DeepRTTY eftir e04. CW-afkóðari: CWKey eftir IZ0JNY (GPL-3), þróaður í samvinnu við IC8TEM; DeepCW eftir e04 (MIT) með ONNX Runtime. CAT og snúningsmótorar: Hamlib (LGPL). Samskiptareglur snúningsmótora og CALL3 úr YA-ROT eftir IC8TEM. Icom um net: flutt úr wfview. Lönd: cty.dat eftir AD1C. Mörk CQ- og ITU-svæða: HB9HIL (MIT). Viðmót: Avalonia; leturgerðirnar Inter og Roboto Mono. Innblástur: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). Heildarlistinn er í kafla 19.

> ⚠ Varúð: Keppnisreglur sem merktar eru «da verificare» (þarf að staðfesta) í keppnislistanum þarf að bera saman við opinberu reglurnar fyrir keppnina.

## 2. Uppsetning og fyrsta ræsing

### Pakkar

Ekki þarf að setja upp .NET: hver pakki inniheldur nú þegar allt.

| Pakki | Kerfi | Athugasemdir |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bita | Hamlib fylgir, með DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bita | uppsetningarforrit sama pakka |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bita | Hamlib fylgir, með DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib fylgir, með DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 og síðar, 32 bita | .NET 6, Hamlib fylgir, **án DeepCW**. Internettengingar nota TLS 1.2: ekki prófað á Windows 7 |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 og síðar | uppsetningarforrit sama pakka. Internettengingar nota TLS 1.2: ekki prófað á Windows 7 |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 og síðar, 64 bita | .NET 6, Hamlib fylgir, **án DeepCW**. Internettengingar nota TLS 1.2: ekki prófað á Windows 7 |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bita | Hamlib úr pakkanum `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib úr pakkanum `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib úr pakkanum `libhamlib4`, **án DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **án DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib úr Homebrew; forritið er ekki undirritað |

Pakkarnir eru á síðunni *Releases* í verkefninu á GitHub.

**Windows.** Með zip-skránni: afþjappaðu möppuna og ræstu `YA-CONTEST.exe`. Með uppsetningarforritinu: fylgdu síðunum (ítalska, enska eða spænska); þú getur valið tákn á skjáborðinu. Uppsetningarforritið biður um stjórnandaréttindi, eða um að setja aðeins upp fyrir þig.

**Viðvörun Windows við fyrstu uppsetningu.** YA-CONTEST fyrir Windows er ekki með keypta stafræna undirskrift. Í fyrsta skipti getur Windows sýnt «Windows protected your PC» (Windows verndaði tölvuna þína) með «óþekktum útgefanda». Sæktu forritið aðeins af opinberu síðunni, `https://github.com/ic8tem/YA-CONTEST/releases`. Ef þú sóttir það þangað skaltu smella á **More info** (Frekari upplýsingar) og síðan **Run anyway** (Keyra samt). Til að vera viss um að skráin sé sú sem var birt skaltu opna skipanalínuna (Command Prompt) í möppu skrárinnar og slá inn `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: talan verður að vera sú sama og stendur við heiti skrárinnar í `SHA256SUMS.txt` á sömu síðu. Ef hún er önnur skaltu ekki opna skrána heldur sækja hana aftur.

**Linux.** Afþjappaðu og ræstu `./YA-CONTEST`. Fyrir stöðina þarf pakkann `libhamlib4`; fyrir raðtengin þarf notandinn þinn að vera í hópnum `dialout`.

**macOS.** Afþjappaðu; forritið er ekki undirritað, svo kerfið biður um staðfestingu þegar það er opnað í fyrsta sinn. Hamlib er sett upp með Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Gagnamöppur

Stillingar, dagbækur og gagnagrunnar eru ekki í forritsmöppunni heldur í prófílmöppunni:

| Kerfi | Prófílmappa |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux og macOS | `~/.config/YA-CONTEST` |
| Ferðaútgáfa | `profilo` inni í forritsmöppunni |

Í prófílmöppunni:

| Skrá eða mappa | Innihald |
|---|---|
| `impostazioni.json` | allar stillingar |
| `impostazioni.buona.json` | afrit af stillingunum tekið við síðustu vel heppnuðu ræsingu: það er notað sjálfkrafa ef skráin skemmist |
| `impostazioni.illeggibile-DATA.json` | skemmda skráin, lögð til hliðar |
| `edi-scritti.json` | notað til að þekkja EDI-skrár sem breytt var handvirkt |
| `log` | dagbækurnar (`.yalog`) og afkóðaður texti dagsins (`decodifica_AAAAMMGG.txt`) |
| `dati` | gagnagrunnar: Master.dta, MASTER.SCP, call history, CALL3, VHF-skrár |
| `voce` | uppteknir stafir og tölustafir fyrir samsett tal |
| `WAV` | skrár talskilaboðanna |
| `contest` | innfluttar keppnisskilgreiningar (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | sótt cty.dat (gengur framar þeirri sem fylgir forritinu) |
| `regolamenti.json` | niðurstaða síðustu athugunar á reglunum |
| `eccezioni-nominativi.txt` | löndin sem þú hefur sjálf(ur) gefið kallmerkjum («… er frá…», kafli 5) |

**Ferðaútgáfa.** Í pakkanum er skráin `portable.txt.esempio`. Endurnefndu hana í `portable.txt`: upp frá því eru stillingar og dagbækur í möppunni `profilo` við hlið forritsins, til dæmis á USB-lykli. Uppsetningarforritið afritar ekki `portable.txt`.

### Fyrsta ræsing

1. Í fyrsta skipti á hverri tölvu opnast **Bande di questa postazione** (Tíðnisvið þessarar vinnustöðvar): merktu við þau sem þú getur notað héðan. Síðan opnast, í nýrri uppsetningu, **Verifica guidata** (Leiðsögn um stillingarnar): hún fer eitt skref í einu yfir kallmerki, stöð, sendingu, hljóð og annað (kafli 15). Ef þú hefur slökkt á henni og kallmerkið vantar opnast glugginn **Stazione** (Stöð): skrifaðu kallmerki og lokator.
2. **File › Nuovo contest…** (Skrá › Ný keppni…): veldu keppnina (kafli 4).
3. **Impostazioni › Radio, keyer e audio…** (Stillingar › Stöð, keyer og hljóð…): tenging stöðvarinnar, PTT, CW, RTTY, hljóð.
4. **Impostazioni › Rete…** (Stillingar › Net…): cluster, UDP, stig á netinu.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Stillingar › Gagnagrunnar › Sækja uppfærð cty.dat og MASTER.SCP).
6. Fyrir tal: **Impostazioni › Macro e messaggi vocali…** (Stillingar › Fjölvar og talskilaboð…).

### Uppfærsla gagnagrunna

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** sækir `cty.dat` frá country-files.com (AD1C) og `MASTER.SCP` frá supercheckpartial.com. Skrárnar fara í prófílinn; forritið les þær strax aftur, líka í miðri keppni: lönd og stig eru endurreiknuð og opna dagbókin helst eins og hún er og áfram er hægt að afturkalla í henni. Skilaboð í stikunni neðst segja hvað var uppfært. Löndin sem þú hefur leiðrétt («… er frá…») haldast.

**Uppfærslur forritsins.** Við hverja ræsingu (eftir 15 sekúndur) og síðan á 6 klukkustunda fresti athugar YA-CONTEST á GitHub hvort til sé nýrri útgáfa. Sjálfgefið sér það um allt sjálft og **aldrei á meðan keppni stendur**: í keppni leitar það ekki og sækir ekkert heldur bíður þar til henni lýkur (**Controlla adesso** (Athuga núna) virkar alltaf). Síðan sækir það nýju útgáfuna í bakgrunni, athugar að skráin sé eins og sú sem var birt (SHA-256 sem GitHub gefur upp), lætur vita með texta neðst og setur hana upp **þegar þú lokar forritinu**; næst opnast það þegar uppfært. Ef keppni opnu dagbókarinnar stendur yfir, eða síðasta QSO er innan við klukkustundar gamalt, setur það ekkert upp og bíður næstu lokunar. Hið sama gildir ef þú ert að slökkva á tölvunni. Ef annað eintak af YA-CONTEST er opið úr sömu möppu, eða VHF-einingin sem þú opnaðir sjálf(ur), bíður uppfærslan næstu lokunar: lokaðu þá einingunni á undan forritinu. Eining sem forritið opnaði lokast sjálf. Dagbókin, stillingarnar og ferðaprófíllinn haldast. Sömu valkostir eru í **Impostazioni › Rete… › Aggiornamento automatico** (Stillingar › Net… › Sjálfvirk uppfærsla), ásamt tegund uppsetningar og dagsetningu síðustu athugunar. Hvernig uppfært er fer eftir því hvernig þú settir það upp:

| Uppsetning | Hvernig uppfært er |
|---|---|
| Windows með uppsetningarforriti | Við lokun keyrir nýja uppsetningarforritið hljóðlaust (ef þú settir upp fyrir alla notendur biður Windows um stjórnandaheimild). |
| Linux með .deb-pakka | Með apt, eins og restin af kerfinu: pakkinn bætir sjálfur við undirrituðu safni YA-CONTEST, svo uppfærslan kemur með **Hugbúnaðaruppfærslum** eða með `sudo apt update && sudo apt upgrade`. Sjálfvirkar uppfærslur kerfisins (unattended-upgrades) hreyfa ekki við honum, svo að hann breytist ekki í miðri keppni. Auk þess sér forritið um hana: það sækir nýja pakkann og setur hann upp við lokun; kerfið biður þig um lykilorðið. Ef apt hefur þegar uppfært hann er ekki spurt um neitt. |
| Linux: `.rpm`, Arch, Slackware | Forritið sækir nýja pakkann og setur hann upp við lokun; kerfið biður þig um lykilorðið. |
| Ferðamappa (zip fyrir Windows, tar.gz fyrir Linux, zip fyrir macOS), `.AppImage`, `YA-CONTEST.app` | Við lokun kemur nýja útgáfan í stað þeirrar gömlu: þínar eigin skrár (prófíll, portable.txt, dagbækur) eru ekki snertar. Ef eitthvað fer úrskeiðis kemur fyrri útgáfan sjálfkrafa aftur. Með `.AppImage` og `YA-CONTEST.app` er gamla útgáfan áfram við hliðina, með heiti sem endar á `.vecchio`, þar til sú nýja hefur opnast: ef nýja útgáfan fer ekki í gang skaltu eyða henni og taka `.vecchio` af heitinu. Mappan þarf að vera skrifanleg; ef hún er það ekki opnast síða útgáfunnar. |

**Hversu langan tíma það tekur.** Skráaskiptin taka yfirleitt aðeins nokkrar sekúndur; á hægri eða önnum kafinni tölvu geta þau tekið nokkrar mínútur. Ef þú tvísmellir á YA-CONTEST á meðan opnast það ekki strax: það bíður þar til þeim lýkur og opnast sjálft, aðeins einu sinni.

**Ef uppfærslan rofnar** (rafmagn, vírusvörn), hvort sem er með möppunni eða uppsetningarforriti Windows, setur YA-CONTEST fyrri útgáfuna aftur inn við næstu ræsingu, opnast á ný og segir þér frá því. Ef það opnast hins vegar ekki finnur þú `RIPRISTINA-YA-CONTEST.cmd` í möppu þess (`ripristina-ya-contest.sh` á Linux og Mac): tvísmelltu á hana og fyrri útgáfan kemur aftur. Skráin er aðeins til þar til nýja útgáfan hefur opnast rétt. Með uppsetningarforritinu setur Windows fyrri útgáfuna líka sjálfkrafa aftur inn næst þegar þú skráir þig inn; ef þú settir upp fyrir alla notendur getur það beðið þig um leyfi stjórnanda tölvunnar.

> ℹ Athugasemd: ef slóðin í Windows inniheldur staf með broddi (til dæmis notandinn «Nicolò») gat sjálfvirka uppfærslan ekki sett sig upp til og með 0.9.9: sæktu þessa útgáfu handvirkt, þær næstu koma sjálfkrafa.

**Aiuto › Aggiornamenti del programma** (Hjálp › Uppfærslur forritsins) hefur: **Controlla adesso** (Athuga núna); **Installa ora l'aggiornamento scaricato (e riapri)** (Setja núna upp sóttu uppfærsluna (og opna aftur)); **Torna alla versione precedente…** (Fara aftur í fyrri útgáfu…); **Controllo automatico all'avvio e ogni 6 ore** (Sjálfvirk athugun við ræsingu og á 6 klst. fresti) já/nei; **Scarica da solo e installa alla chiusura** (Sækja sjálfkrafa og setja upp við lokun) já/nei (með «nei» opnast gluggi sem spyr: **Installa ora e riapri** (Setja upp núna og opna aftur), **Alla chiusura** (Við lokun), **Più tardi** (Seinna), **Salta questa versione** (Sleppa þessari útgáfu)); **Anche le versioni di prova** (Líka prufuútgáfur) já/nei (með «nei» koma aðeins opinberar útgáfur).

**Farið aftur í fyrri útgáfu.** Ef ný útgáfa hentar þér ekki sækir **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Hjálp › Uppfærslur forritsins › Fara aftur í fyrri útgáfu…) þá sem þú varst með áður, athugar hana og setur hana aftur inn; dagbækur og stillingar haldast. Útgáfan sem þú hafnaðir er ekki lengur sett upp sjálfkrafa: forritið bíður þeirrar næstu. Netsamband þarf og ekki er farið niður fyrir 0.9.5. Ef þú hefur opnað dagbækur með nýju útgáfunni skaltu fyrst taka afrit af þeim. Með Linux-pökkum sækir forritið skrána og gefur þér skipunina sem á að slá inn.

**Linux-pakkar.** Það er kerfið (polkit, skipunin `pkexec`) sem biður um lykilorðið, ekki YA-CONTEST. Ef þú hættir við, ef lykilorðið er rangt eða ef kerfið er upptekið helst fyrri útgáfan og forritið segir einu sinni frá því; sú útgáfa er ekki boðin aftur sjálfkrafa. Í **Impostazioni › Rete… › Aggiornamento automatico** (Stillingar › Net… › Sjálfvirk uppfærsla) finnur þú ástæðuna og skipunina sem gefa má handvirkt; til að reyna aftur: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Hjálp › Uppfærslur forritsins › Athuga núna). Ef `pkexec` vantar er pakkinn sóttur og þú setur hann upp með þeirri skipun. Þar sem ekki er hægt að setja pakka upp á þennan hátt (til dæmis Fedora Silverblue) opnast síða útgáfunnar.

> ℹ Athugasemd: Með `.rpm`, Arch og Slackware byrjar sjálfvirka uppfærslan með þeirri útgáfu sem inniheldur hana: hana setur þú upp handvirkt, þær næstu koma sjálfkrafa. Uppsetning Linux-pakka úr forritinu hefur ekki enn verið prófuð á raunverulegum kerfum.

Uppsetning á Linux með apt (aðeins einu sinni; eftir það koma uppfærslurnar sjálfar):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Eða sæktu `ya-contest_<versione>_amd64.deb` af síðu útgáfunnar og settu hann upp með `sudo apt install ./ya-contest_<versione>_amd64.deb`: safninu er bætt við sjálfkrafa í fyrsta sinn; ef þú fjarlægir það síðar kemur það ekki aftur. Skipanirnar eru `ya-contest` og `ya-contest-vhf`, og færslurnar tvær eru í forritavalmyndinni (Radíóamatörar). Til að fjarlægja allt: `sudo apt purge ya-contest`.

**Meðfylgjandi gagnagrunnar.** Pakkinn inniheldur þegar `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (VHF-lokatorar) og `vhfdb_eme_ghz.txt` (EME og GHz), í möppu forritsins `data/db`: check partial, N+1 og lokatorarnir virka strax. `vhf.csv` og `MasterVHF.dta` eru úr gagnagrunni evrópskra VHF-keppna IARU svæðis 1. Skrá með sama nafni í möppu sniðsins `dati` kemur í stað þeirrar sem fylgir. Við fyrstu ræsingu, og síðan á 7 daga fresti, sækir forritið sjálft uppfærð `cty.dat` og `MASTER.SCP` (hljóðlega; aðeins ef eitthvað nýtt er birtast skilaboð). VHF-lokatorar IARU-róbótsins eru ekki sóttir sjálfkrafa, því vefurinn leyfir það ekki forritum: meðfylgjandi afritið helst þar til þú setur nýtt í möppuna `dati`. Ef check partial finnur engan gagnagrunn birtist í spjaldinu viðvörun með úrræðinu.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Stillingar › Gagnagrunnar › Opna gagnagrunnsmöppu…) opnar möppuna `dati`. Þú getur afritað þangað handvirkt:

| Skrá | Notkun |
|---|---|
| `*.dta` (Master.dta) | check partial; heiti með «VHF» gildir sem VHF-gagnagrunnur |
| `*.scp` (MASTER.SCP) | check partial og N+1; RTTY-afkóðari C notar hana til að leiðrétta kallmerki |
| `*history*.txt` | call history: þegar þekktar skiptiupplýsingar kallmerkisins. Ef heitið byrjar á kóða keppninnar (t.d. `CQWWCW_history.txt`) gildir hún aðeins fyrir þá keppni |
| `CALL3*` | lokatorar kallmerkja (VHF) |
| `*VHF*.csv` | lokatorar kallmerkja (VHF) |
| `*EME*.txt` | lokatorar EME-stöðva |
| `groups.json`, `dxcc_matches_one_iota.json` | opinber IOTA-listi: heiti hópsins, athugun tilvísunar, tillaga að tilvísun (sjá neðar) |

Gagnagrunnarnir eru lesnir við ræsingu, í bakgrunni; **Impostazioni › Banche dati › Ricarica le banche dati** (Stillingar › Gagnagrunnar › Hlaða gagnagrunnum aftur) les þá aftur án endurræsingar.

**IOTA-listi.** Opinberu skrárnar frá iota-world.org eru til persónulegra nota sem ekki eru í hagnaðarskyni, svo þær eru ekki í pakkanum og forritið sækir þær ekki sjálft. Sæktu þær sjálf/ur af síðunni **Downloads** á iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…** (Stillingar › Gagnagrunnar › IOTA-listi: Downloads-síða iota-world.org…)): þú þarft `groups.json` og `dxcc_matches_one_iota.json`. Settu þær í möppuna `dati` (**Elenco IOTA: apri la cartella dove metterlo…** (IOTA-listi: opna möppuna sem hann á að fara í…)) og hlaðaðu gagnagrunnunum aftur. Ef þær vantar birtist viðvörunin með lausninni einu sinni þegar keppni með IOTA-reit er opnuð; forritið virkar samt, án heita hópanna og án athugunar á tilvísunum.

## 3. Aðalglugginn

Ofan frá og niður:

| Svæði | Innihald |
|---|---|
| Valmyndastika | File, Modifica, Visualizza, Impostazioni, Aiuto (Skrá, Breyta, Skoða, Stillingar, Hjálp); hægra megin heiti keppninnar, kallmerki og UTC-klukka; við hliðina, þegar þörf er á, yfirstandandi hlé, tímarnir á tíðnisviðinu og niðurtalning að lokum keppninnar (kafli 5) |
| Stöðvarrönd | tíðni, sendingarháttarhnappur, RUN/S&P, TUNE, staða stöðvarinnar; hægra megin tíðnisvið keppninnar meðal þeirra sem þessi vinnustöð hefur |
| Spjaldasvæði | dagbók, móttekinn texti, QTC, check partial, stig, cluster, kort |
| Innsláttarlína | kallmerki, skiptareitir, þrjár upplýsingalínur og, þegar þörf er á, viðvaranirnar og QSO «Da finire» (Ólokið); hægra megin fjölvarnir F1–F12 í 3 röðum × 4 dálkum |
| Stöðustika | QSO, stig, margfaldarar, QTC, ODX, rate; heildarstig; magnari; hægra megin sendur texti og skilaboð |

### Stöðvarrönd

- **Tíðni** í kHz, lesin úr stöðinni. Hún verður rauð, með textanum «CAT dottið út», þegar stöðin svarar ekki lengur (kafli 10). Við hliðina getur birst í rauðu «PTT ekki sleppt: athugaðu stöðina» (kafli 10). Með IC-9700 birtist í línunni fyrir neðan **hlustun 432,200 ⇄** ef SUB er valið á stöðinni: dagbók, númer og snúningsmótor haldast á MAIN og smellur víxlar þeim. Sé «?» aftast veit forritið ekki enn hvort viðtækjanna tveggja skipti um tíðnisvið (kafli 10).
- **Sendingarháttarhnappur**. Smellur: næsti sendingarháttur af þeim sem keppnin leyfir; á HF er RTTY líka með þótt keppnin geri ekki ráð fyrir því (viðvörun minnir á að QSO gefa 0 stig). Hægri smellur: allir sendingarhættir (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). Sendingarháttur sem reglurnar gera ekki ráð fyrir er merktur «non previsto dal regolamento: QSO a 0 punti» (ekki í reglunum: QSO á 0 stig): þau QSO gefa ekki margfaldara og hafa má samband við stöðina aftur í réttum sendingarhætti. Við sendingarhátt sem er aðeins óleyfður á tíðnisviðinu sem er í notkun stendur «aðeins viðvörun»: QSO-ið er samt skráð. FM og AM gilda sem SSB.
- **RUN / S&P**. Smellur: skiptir á milli (einnig Alt+U). Í RUN er hnappurinn gulur. Á HF skiptir hann líka sjálfkrafa: F1 setur í RUN, og þegar VFO er snúið burt frá CQ-tíðninni er farið í S&P. **Ctrl+Q** fer aftur á tíðni og sendingarhátt CQ, í RUN (kafli 5).
- **TUNE**: burðarbylgja til stillingar (kafli 10). Á meðan stillt er skiptir hnappurinn um lit og telur sekúndurnar.
- **− 28 WPM +** (aðeins í CW, við hlið TUNE): CW-hraðinn með músinni, 1 WPM á smell eða með músarhjólinu; PgUp / PgDn um 2.
- **Stöðvarspjald** (valfrjálst): ein lína undir röndinni, aðeins ef til er snúningsmótor (kafli 10, «Snúningsmótorar») eða fjarstýrð stöð með IP-TRX-CTRL.
- **Staða stöðvarinnar**: heiti stöðvarinnar og staða tengingar, split, RIT, keyer og CW-hraði, stefna snúningsmótorsins, hugsanlegar RTTY-villur.
- **Tíðnisvið keppninnar** (hægra megin, mest 10), meðal þeirra sem þessi vinnustöð hefur (kafli 15). Tíðnisviðið sem er í notkun er auðkennt; fyrir kallmerkið sem þú ert að slá inn eru hin tíðnisviðin lituð: margfaldari, nýtt, tvítekið (yfirstrikað). Smellur á tíðnisvið: QSY á síðast notuðu tíðni á því tíðnisviði í núverandi sendingarhætti, annars á dæmigerða tíðni.

### Stöðustika

Vinstra megin: `QSO`, `Punti` (stig), `Molt.` (margfaldarar), `QTC`, `ODX` (VHF), `Rate` yfir síðustu 10 QSO; síðan heildarstigin með stóru letri, staða magnarans og, ef kveikt er á henni, suðdeyfingin `NR 1,2 %` (notað CPU; smellur = kveikja/slökkva). Þegar kveikt er á afspilun er þar líka **↺ 30 s** (kafli 9). Hægra megin: texti síðustu sendingar (`TX: …` eða `▶ F1 …` í tali) og skilaboð forritsins, sem hverfa eftir 8 sekúndur.

### Sjálfvirk uppröðun

Þegar **Visualizza › Disposizione pannelli…** (Skoða › Uppröðun spjalda…) er stillt á «automatica» (sjálfvirkt, sjálfgefið) fer uppröðunin eftir breidd gluggans, deilt með stærðinni sem valin er í Caratteri e dimensione (Letur og stærð):

| Breidd | Uppröðun |
|---|---|
| undir 1200 px (þétt) | vinstra megin bandmap; síðan dagbók, undir henni móttekinn texti í stafrænum sendingarháttum; hægra megin flipar: Check, QTC, Punti, Mappa (Check, QTC, Stig, Kort) |
| 1200–1700 px (miðlungs) | vinstra megin bandmap; dagbók, föst Check partial, flipar (Mappa, QTC, Punti) |
| yfir 1700 px (breitt) | vinstra megin bandmap; í miðju dagbókin með móttekinn texta og QTC hlið við hlið fyrir neðan; hægra megin Check efst og flipar neðst (í VHF-keppnum með kortinu: stórt kort efst til hægri, Check og Punti í flipum fyrir neðan) |

Í VHF-keppnum er kortið valfrjálst: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Skoða › Kort í VHF-keppnum: já/nei — breyta) (sjálfgefið já).

Milli dálka er skil sem þú dregur með músinni til að breikka eða mjókka dálkana (band map, dagbók, check, stig/kort); valin breidd helst, fyrir hverja uppröðun.

Spjaldið **Testo ricevuto** (Móttekinn texti) birtist aðeins í stafrænum sendingarháttum (RTTY, PSK, FT8, FT4) og í CW þegar kveikt er á afkóðaranum. Spjaldið **QTC** birtist aðeins í keppnum með QTC (WAE). Í keppnum með lokatorum er kortið lokatorakort. Lokatorakortið er fært með því að draga það með músinni; músarhjólið breytir aðdrættinum (punkturinn undir músinni stendur kyrr); tvísmellur = aftur miðjað á lokatorinn þinn. Smellur á punkt sýnir í 15 sekúndur upplýsingar um QSO-ið: kallmerki, tíma, tíðnisvið, sendingarhátt, sendar og mótteknar skiptiupplýsingar, km, stig og bónus. Í titli kortsins: **Etichette** (Merkingar) (nöfn reitanna, þegar pláss er) og **Confini** (Landamæri) (strandlínur og landamæri ríkja, líka á svæðakortunum); valið helst. Valið **Stati USA** (Ríki Bandaríkjanna) sýnir 50 ríkin (Alaska og Havaí í rammanum neðst): græn þau sem hafa verið unnin (úr mótteknum skiptiupplýsingum), með talningunni neðst.

**Stigarönd.** Undir stöðvarröndinni, stórt: QSO, stig, margfaldarar (ef keppnin hefur þá), QTC og rate. Í stöðvarröndinni, við hlið stöðu stöðvarinnar: í VHF-keppnum **ODX** (kallmerki og km), með stigin til hægri í röndinni; á HF **stigin**. Í dagbókinni sýnir síðasti dálkurinn nýju margfaldarana og, í keppnum með bónus (IAC: nýr reitur), bónusinn sem fékkst með því QSO (t.d. «bonus +500 JN61»).

**Óleyfður háttur eða tíðnisvið.** Ef reglurnar leyfa ekki sendingarháttinn sem þú ert í á því tíðnisviði birtist undir reitunum rammalína með ástæðunni, til dæmis «⚠ 2 m FM: …». Þetta er aðeins viðvörun: QSO-ið er samt skráð. Þar sem FM er leyft frá 10 GHz og upp er ekki varað við á þeim tíðnisviðum. Slökkt er á þessu í **Tasto Invio** (Enter-lykill) (kafli 15).

**Lok keppninnar.** Síðustu 15 mínúturnar stendur við hlið klukkunnar «Lýkur eftir 12 mín» og síðan «KEPPNI LOKIÐ». QSO sem gerð eru eftir það haldast í dagbókinni með «(eftir lokin)» og gefa 0 stig. Þetta gerist aðeins þar sem dagsetningar og lengd keppninnar eru vissar; upphafið er leiðrétt í glugganum fyrir virka tíma (Ctrl+O). Slökkt er á þessu í **Tasto Invio** (Enter-lykill) (kafli 15).

**Línur dagbókar.** Hægri smellur á línu í dagbókinni opnar breytingaglugga fyrir það QSO (Í lagi vistar, Hætta við skilur það eftir eins og það var; stigin eru alltaf reiknuð upp á nýtt). Hægri smellur á tóma hluta dagbókarinnar opnar valmynd til að velja hve margar línur sjást (allar, síðustu 5, 10, 15, 20), með liðum fyrir valið QSO; **Ctrl+hægri smellur** á línu opnar hana fyrir það QSO. **Visualizza › Righe del log: … — cambia** (Skoða › Línur dagbókar: … — breyta) skiptir til skiptis milli allra, síðustu 5, 10, 15, 20. Með tölu fær dagbókin hæð þess línufjölda og afgangurinn af plássinu fer í móttekinn texta og fossritið.

### Sérsniðin uppröðun í svæði

Í **Visualizza › Disposizione pannelli…** hakar þú við **Personalizzata** (Sérsniðið) og velur svæði fyrir hvert spjald:

| Svæði | Staðsetning |
|---|---|
| Sinistra (Vinstri) | dálkur vinstra megin |
| Centro (Miðja) | efri hluti miðjunnar |
| Centro in basso (Miðja neðst) | neðri hluti miðjunnar |
| Destra in alto (Hægri efst) | dálkur hægra megin, efst |
| Destra in basso (Hægri neðst) | dálkur hægra megin, neðst |
| Nascosto (Falið) | spjaldið sést ekki |

| Spjald | Sjálfgefið svæði |
|---|---|
| Log (Dagbók) | Centro |
| Testo RTTY/CW (RTTY/CW-texti) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (Stig) | Destra in basso |
| Cluster | Sinistra |
| Mappa (Kort) | Destra in basso |

Mörg spjöld í sama svæði verða að flipum. Tómt svæði hverfur; án miðju tekur síðasti dálkurinn afganginn af plássinu. Skilin milli svæðanna eru dregin með músinni og stærðirnar haldast frá einni ræsingu til annarrar. **Ripristina le zone di serie** (Endurheimta sjálfgefin svæði) setur töfluna hér að ofan aftur á.

> ℹ Athugasemd: Ef þú hefur stillt QTC á «Nascosto» færir Ctrl+Z í WAE það aftur í sjálfgefið svæði sitt.

### Letur og stærð

**Visualizza › Caratteri e dimensione…** (Skoða › Letur og stærð…):

| Reitur | Hvað hann gerir |
|---|---|
| Interfaccia (Viðmót) | letur valmynda, spjalda, hnappa og glugga. Sjálfgefið Inter (fylgir, yfirstrikað núll); eða kerfisletur |
| Spaziatura fissa (Jafnbreitt letur) | letur kallmerkja, skiptareita, dagbókar, móttekins texta. Sjálfgefið Roboto Mono (fylgir, yfirstrikað núll) |
| Dimensione (Stærð) | 80, 90, 100, 110, 125, 140, 160 %: stækkar eða minnkar allan gluggann, textinn meðtalinn |
| Anteprima (Forskoðun) | prufulína með jafnbreiða letrinu |

Letur viðmótsins gildir að fullu frá næstu ræsingu; stærð og jafnbreitt letur strax (sumir reitir frá næstu ræsingu).

**Eftir hluta gluggans.** Undir almennu reitunum er tafla með einni línu fyrir hvern hluta gluggans: Dagbók, Bandmap og cluster, Check partial, Móttekinn texti (RTTY/CW), Stig, QTC, Kort og Innsláttarlína (kallmerki, skiptireitir og upplýsingalínurnar fyrir neðan; ekki F1–F12 lyklarnir). Fyrir hvern velur þú **leturgerð** («come il resto» (eins og hitt) = almenna letrið) og **stærð** í punktum, miðað við aðaltexta hlutans (til dæmis kallmerki check partial eða kallmerkjareitinn); «auto» = sjálfgefin stærð, skrifuð innan sviga. Restin af hlutanum (titlar, fyrirsagnir, reitir) stækkar eða minnkar í hlutfalli, þar á meðal kallmerkin sem teiknuð eru í bandmap og textar kortsins. Forskoðunin sýnir valið; **Ripristina** (Endurstilla) setur línu aftur á «come il resto / auto», **Ripristina tutte le sezioni** (Endurstilla alla hluta) setur þá alla aftur. Valið gildir strax eftir OK, án endurræsingar, og bætist við almennu Stærðina (%).

**Tema** (Þema) (valmyndin Visualizza › Tema (Skoða › Þema)) velur eitt af sex þemum NBMODES-IC8TEM: **Chiaro** (Ljóst), **Notte** (Nótt), **Nero** (Svart), **Pastello azzurro** (Pastelblátt), **Malva** (Fjólublátt) og **Scia meteorica** (Loftsteinaslóð) (Notte, Nero og Scia meteorica eru dökk), eða, á eftir skillínunni, eitt af þremur eigin þemum YA-CONTEST, öll dökk og hugsuð fyrir langar setur: **Arancione** (Appelsínugult: hlýr brúnn bakgrunnur, stjórnhnappar í appelsínugulu, viðvaranir í gullgulu), **Verde** (Grænt: dökkgræn stjórnborðsásýnd, margfaldarar annarrar raðar í límónugrænu) og **Rosso** (Rautt: nær svartur bakgrunnur með rauðum áherslum, lítið blátt ljós: hentar á nóttunni). Í þemunum þremur haldast stöðulitirnir aðgreindir: nýtt kallmerki í ljósbláu (í Rosso í fölu gulli), nýr margfaldari í rauðu, tvítekning í gráu yfirstrikuðu. Punkturinn merkir þemað sem er í notkun; skiptin gilda strax, án endurræsingar, líka fyrir band map, kort og samskiptaglugga, og haldast vistuð. Sjálfgefið þema er Notte; sá sem notaði gamla dökka þemað fær Notte, sá sem notaði ljósa fær Chiaro.

### Spjöldin

**Dagbók.** Dálkar: UTC, Banda, Modo, Nominativo (Tíðnisvið, Sendingarháttur, Kallmerki; með «(dupe)» fyrir tvítekningar), Inviato (Sent), síðan einn móttekinn reitur í hverjum dálki með merkingum keppninnar, Pt (stig) og Molt. (nýir margfaldarar; «×2», «×3» ef QSO-ið gefur fleiri en einn). Í dálkinum Banda merkir «⚠» QSO sem gert var þegar CAT var dottið út; «(ófullgert)» QSO sem vistað var með ófullgerðum skiptiupplýsingum; «(eftir lokin)» QSO sem gert var að keppni lokinni og gefur 0 stig; «(lok. óstaðfestur)» lokator sem forritið lagði til og aldrei heyrðist. Tvísmellur á línu: breyta QSO-inu. Hægri smellur á línu: hið sama. Del: eyðir völdu QSO, eftir spurningu. Fyrir aðra valkosti, þar á meðal **Locatore confermato** (Lokator staðfestur) og **… è di…** (… er frá…; rétta landið, kafli 5), Ctrl+hægri smellur á línuna. Eftir smell í dagbókinni er nóg að skrifa: stafir, tölustafir og Enter fara aftur í kallmerkjareitinn.

**Check partial.** Fjórir hópar: kallmerki úr MASTER.SCP/Master.dta sem innihalda það sem þú skrifar (það eins í lit), **N+1** (kallmerki sem munar einu tákni á, raðað eftir dæmigerðri villu sendingarháttarins), **Nel log** (Í dagbók: síðustu QSO með svipuðum kallmerkjum; þau á núverandi tíðnisviði í gráu), **Call history / locatore** (Call history / lokator). Smellur á kallmerki: það fer í kallmerkjareitinn.

**Margfaldarar eftir tíðnisviði og sendingarhætti** (**Visualizza › Moltiplicatori per banda e per modo…** (Skoða › Margfaldarar eftir tíðnisviði og sendingarhætti…) eða **Ctrl+M**): gluggi með töflu fyrir hverja tegund margfaldara (land, svæði, IOTA, hérað…); fyrir hvert unnið gildi hak í dálkum tíðnisviða og sendingarhátta (CW, SSB, DIG) þar sem þú hefur þegar unnið það, og neðst samtölurnar. Þar sem margfaldarinn gildir eftir tíðnisviði **og** sendingarhætti eru bókstafir sendingarháttanna í reit tíðnisviðsins: **C** = CW, **S** = SSB, **R** = RTTY (**D** = stafrænir hættir, ef keppnin leyfir fleiri en einn); skýr = komið, dauf = vantar. Þegar músin er færð yfir má lesa það fullum orðum. Bókstafirnir eru líka í ARI DX (C, S, R), en þar gildir margfaldarinn þó aðeins einu sinni á hverju tíðnisviði. Hann uppfærist sjálfur við hvert QSO; reiturinn **Cerca** (Leita) síar (t.d. DL, 14, EU-031). Undir hverri töflu er samantekt: hve marga þú hefur unnið af hve mörgum mögulegum og listi yfir þá sem vantar, þegar mengið er þekkt (héruð, fylki Bandaríkjanna, deildir og aðrir listar keppninnar; CQ-svæði 1–40 og ITU-svæði 1–90); í IOTA, með opinbera listann hlaðinn, fjöldinn eftir heimsálfum (EU, AF, AS, NA, OC, SA, AN). Fyrir margfaldara sem teljast eftir tíðnisviði (til dæmis powiat í SP DX RTTY, 380 skammstafanir) er líka lína fyrir hvert tíðnisvið, «20 m: lavorati 12 su 380, mancano 368» (20 m: 12 unnir af 380, 368 vantar): smellur opnar hana með lista yfir þá sem vantar á því tíðnisviði. Á kortinu sýnir valið **Isole IOTA** (IOTA-eyjar) unnu hópana í appelsínugulu ofan á öllum hópum listans.

**Þróun hraðans** (**Visualizza › Andamento del rate…** (Skoða › Þróun hraðans…) eða **Ctrl+R**): gluggi sem uppfærist sjálfur eftir hvert QSO (og á 30 sekúndna fresti, því hraði síðustu mínútna breytist líka án nýrra QSO). Tvítekningar teljast ekki.

- Efst hraðarnir í QSO/klst.: **ultimi 10 QSO** (síðustu 10 QSO) og **ultimi 100 QSO** (síðustu 100 QSO) (eins og í stöðustikunni: QSO deilt með tímanum frá því elsta þeirra til núna), **ultimi 60 minuti** (síðustu 60 mínútur), **ultimi 10 minuti** (síðustu 10 mínútur), og **migliori 60 minuti** (bestu 60 mínútur) og **migliori 10 minuti** (bestu 10 mínútur) keppninnar með tímanum þegar þeim lauk.
- Efra grafið: QSO hverrar UTC-klukkustundar, skipt eftir **banda** (tíðnisviði), eftir **modo** (sendingarhætti) eða í **run / S&P** (valið **Barre** (Súlur)). Fastir litir sem þeir sem sjá liti illa geta líka greint að; ef tíðnisvið eða sendingarhættir eru fleiri en átta fara þeir síðustu í «altre» (önnur). Þegar músin er færð yfir klukkustund birtast smáatriðin: QSO, stig, nýir margfaldarar, skipting eftir tíðnisviði/sendingarhætti, run og S&P, uppsöfnuð gildi og, ef til er, fyrri dagbókin á sömu klukkustund.
- Neðra grafið, með sama tímaás: uppsöfnuð **QSO**, **punti dei QSO** (stig QSO) eða **punteggio** (heildarstig) (valið **Cumulato** (Uppsafnað)). Punktalínan heldur áfram til loka keppninnar á hraða síðustu 60 mínútna.
- **Confronta con** (Bera saman við): dagbók úr sömu keppni (venjulega frá fyrra ári) úr dagbókamöppunni, eða **Altro file…** (Önnur skrá…); hún sést strikuð, jöfnuð eftir klukkustundum frá upphafi, með uppsöfnuðum QSO eða stigum. **Togli** (Fjarlægja) felur hana.
- Töflurnar **Per banda** (Eftir tíðnisviði) og **Per modo** (Eftir sendingarhætti): QSO, stig, nýir margfaldarar, hlutur af heildinni og QSO síðustu klukkustundar.
- **Proiezione a fine contest** (Spá til loka keppni): upphaf (heila klukkustund fyrsta QSO) og lok (út frá lengd í reglunum, ef skilgreiningin tilgreinir hana), meðalhraði og núverandi hraði, hve mörg QSO í lok keppni á núverandi hraða og á meðalhraða, og áætluð stig með margföldurunum eins og þeir eru núna (í raun fjölgar þeim enn: þetta er varfærið mat).
- **Obiettivo** (Markmið): skrifaðu fjölda QSO eða stiga; glugginn segir hve mörg vantar og hvaða hraða þarf til loka, borið saman við núverandi hraða. Markmiðið helst vistað.

**Stig.** Tafla eftir tíðnisviðum með QSO, stigum og einum dálki fyrir hverja tegund margfaldara, síðan samtölur, heildarstig, formúlan, (frá 50 MHz og upp) dálkarnir **Media pt** (Meðalstig) (stig á QSO, með útreikningi reglnanna) og **Media km** (Meðal-km) (raunverulegt meðaltal fjarlægðar, án margfaldara og bónusstiga), tvítekningar, rate yfir síðustu 10 og 100 QSO og tímalengd.

**Bandmap og cluster.** Spot á núverandi tíðnisviði (sjálfgefið frá síðustu 30 mínútum), á smellanlegri tíðnistiku (kafli 11).

**Kort.** Þrjár sýnir, úr fellivalmynd spjaldsins: **Locatori (VHF)** (Lokatorar), **Zone CQ** (CQ-svæði), **Zone ITU** (ITU-svæði). Upphafssýnin fer eftir keppninni.

- Lokatorar: unnir reitir í grænu, hringir við 250, 500, 750 og 1000 km, ein lína fyrir hvert QSO (sú lengsta, ODX, í gulu), geiri snúningsmótorsins, leitaða stöðin sem lítill fjólublár ferningur, ODX skrifað neðst. Lokatorinn þinn þarf að vera í Stazione (Stöð).
- Svæði: heimskort með unnum svæðum í grænu og svæði núverandi kallmerkis í gulu; neðst «zone lavorate: n/40» (unnin svæði: n/40, eða n/90).

## 4. Að opna keppni og Cabrillo-haus

### Ný keppni

**File › Nuovo contest…** (Skrá › Ný keppni…) opnar lista keppna. Í reitinn **Cerca** (Leita) skrifar þú hluta af heitinu eða Cabrillo-kóðanum. Þetta er tafla, ein lína á keppni: **Data** (Dagsetning: næst þegar keppnin fer fram), **Contest** (Keppni), **Cabrillo / titolo EDI** (Cabrillo / EDI-heiti: nafnið sem skrifað er í dagbókarskrána), **Modi** (Sendingarhættir), **Bande** (Tíðnisvið), **Ore** (Klukkustundir). Smellur á dálkheiti raðar, annar smellur snýr röðinni við; sjálfgefið er raðað eftir dagsetningu, frá deginum í dag og áfram, og valið helst. Dagsetning með venjulegu letri er sú sem hefur verið birt; **≈** þýðir að hún er reiknuð út frá reglu keppninnar (t.d. «önnur heila helgin í mars») og á eftir að staðfesta hana; skáletraðar eru keppnir þar sem aðeins mánuðurinn er þekktur («giorno da fissare» (dagur óákveðinn)) og neðst þær þar sem aðeins er vitað um keppni sem þegar er liðin. Þegar músin er kyrr yfir línu birtist texti reglnanna. Til hægri velur þú umfang (**Tutti** (Allt), **HF**, **VHF / UHF / SHF**) og dagsetningar (**Tutte le date** (Allar dagsetningar), **Solo date accertate** (Aðeins staðfestar dagsetningar), **Prossimi 30 giorni** (Næstu 30 dagar)). Keppnir sem eru fráteknar fyrir stöðvar í öðru landi, eða þar sem ekki fást stig frá þínu landi, sjást **gráar** með ástæðunni við hlið heitisins (t.d. «in classifica solo stazioni in Germania» (í röðuninni aðeins stöðvar í Þýskalandi), «da fuori W/VE non si fanno punti» (utan W/VE fást engin stig)); landið kemur úr kallmerkinu í **Stazione** (Stöð). Þær eru áfram veljanlegar.

Við ræsingu opnar forritið aftur síðustu keppni og síðustu dagbók. Ef keppni er opnuð án tilgreindrar dagbókar er skráin `CODICE_AAAA.yalog`. Ef sú dagbók finnst ekki (USB-lykill, netdiskur eða ský ekki tilbúið enn) stöðvast það og spyr: **Riprova** (Reyna aftur), **Scegli il log** (Velja dagbókina) eða **Comincia un log nuovo** (Byrja nýja dagbók). Ef þú byrjar nýja dagbók gleymist sú fyrri ekki: þegar hún birtist aftur býður forritið þér hana.

**Keppni í áföngum eða á kvöldum.** Ef áfanga opnu dagbókarinnar er lokið við ræsingu og annar áfangi sömu keppni stendur yfir, eða hefst innan 6 klukkustunda, opnar forritið sjálft nýja dagbók með sömu gögnum og segir frá því. Fyrri dagbókin helst óbreytt: þú finnur hana í **File › Apri log…** (Skrá › Opna dagbók…). Þetta gerist ekki með dagbók sem þú opnaðir sjálf(ur) síðasta sólarhringinn; í fjölstjórnendakeppni, eða ef dagsetningarnar eru ekki vissar, kemur aðeins viðvörun. Slökkt er á þessu í **Dati e categoria** (Gögn og flokkur), liðnum **Contest a tappe** (Keppni í áföngum).

**Grunngögnin áður en byrjað er.** Þegar keppni hefur verið valin með **Avanti** (Áfram) eða tvísmelli opnast eyðublað með gögnunum sem fara í Cabrillo eða EDI: kallmerki, lokator, svæði, afl, loftnet, heimilisfang, þau gögn sem þessi keppni notar í skiptunum (hérað, deild, IOTA, félagsnúmer), tíðnisvið og sendingarhættir, nafn, netfang, klúbbur, stjórnendur, flokkur eða EDI-deild. Gildin sem síðast voru notuð í þeirri keppni eru þegar komin inn, annars þau almennu; **Rimetti i dati di Impostazioni › Stazione** (Setja aftur gögnin úr Stillingar › Stöð) sækir þau almennu aftur. Ef kallmerkinu er breytt (t.d. EA8/IC8XYZ) eru svæðin reiknuð upp á nýtt. Heiti skrárinnar sem verður búin til sést undir lokatornum. **Apri il contest** (Opna keppnina) býr til dagbókina; með **Annulla** (Hætta við) helst sú fyrri opin. Strax á eftir opnast **Controlla i messaggi** (Athugaðu skilaboðin) (kafli 6).

**File › Apri log…** (Skrá › Opna dagbók…) opnar `.yalog`-dagbók sem þegar er til: keppni, kallmerki, lokator og flokkur verða aftur þau sem dagbókin var gerð með, því þau eru skrifuð í hana.

Þegar þú opnar keppni:

- ef núverandi sendingarháttur er ekki meðal þeirra sem keppnin leyfir er skipt yfir í fyrsta sendingarhátt keppninnar;
- ef tíðnisviðið tilheyrir ekki keppninni er farið á tíðnisvið keppninnar;
- skiptareitirnir og dálkar dagbókarinnar fylgja reglunum;
- gögn haussins og flokkur verða aftur þau sem vistuð eru fyrir þá keppni.

### Dagbókarskráin

`.yalog`-dagbókin er textaskrá sem aðeins er bætt við: hver innsláttur, breyting, eyðing og QTC er lína sem skrifuð er strax á disk. Skráin heitir `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, til dæmis `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` («/» verður «-»): tvær dagbækur úr sömu keppni, önnur að heiman og hin af ferðastöð, þekkjast í sundur á heitinu. Ef þú leiðréttir kallmerki eða lokator í opinni dagbók breytist skráarheitið líka (ekki með mörgum stjórnendum). Í fyrstu línunni eru grunngögn dagbókarinnar. Dagbækur úr fyrri útgáfum halda heiti sínu og fá gögnin þegar þú opnar þær í fyrsta sinn. Ef slokknar á tölvunni tapast í mesta lagi QSO-ið sem er í gangi; lína sem varð hálfkláruð eftir hrun er hunsuð við endurlestur. **File › Apri cartella dei log** (Skrá › Opna dagbókarmöppu) opnar möppuna.

**Sama dagbók opnuð tvisvar.** Ef dagbókin er þegar opin í öðru eintaki af YA-CONTEST, á þessari tölvu eða annarri á netinu, opnast hún hér **aðeins til lestrar**, með rauðum borða efst: þú getur skoðað hana og flutt út, en ekki skráð, leiðrétt eða eytt. Þannig endurtaka raðnúmerin sig ekki. Til að skrifa héðan skaltu loka hinu eintakinu og ýta á **Rileggi il log** (Lesa dagbókina aftur) í borðanum. Stillingar sem breytt er í eintaki sem er aðeins til lestrar vistast ekki heldur. Þegar tvö eintök eru opin með hvort sína dagbók vistar hvort þeirra aðeins það sem þú breyttir þar.

**Dagbók úr nýrri útgáfu.** Frá og með 1.0 er skráð í hverja dagbók með hvaða útgáfu YA-CONTEST hún var gerð. Ef þú opnar dagbók úr nýrri útgáfu, til dæmis á annarri tölvu sem ekki hefur verið uppfærð, tekur forritið fyrst afrit af henni við hlið dagbókarinnar, `…_versione-1-2-0.copia-data-ora.yalog`, og segir síðan frá því í gulum borða efst með slóð afritsins. Þú getur byrjað strax: gögn sem þessi útgáfa þekkir ekki sjást ekki, en þau haldast í dagbókinni þótt þú leiðréttir QSO eða QTC. Aðeins eitt afrit er tekið fyrir hverja dagbók og útgáfu. Ef afritið tekst ekki segir borðinn hvers vegna og dagbókin opnast samt. Viðvörunin birtist aðeins þegar snið dagbókarinnar hefur raunverulega breyst, ekki við hverja útgáfu; hún er tekin af í **Impostazioni › Rete › Backup** (Stillingar › Net › Öryggisafrit), reitnum **Log di una versione più nuova** (Dagbók úr nýrri útgáfu), en afritið er samt tekið.

### Gögn og flokkur þessarar keppni

**Impostazioni › Dati e categoria di questo contest…** (Stillingar › Gögn og flokkur þessarar keppni…) inniheldur haus Cabrillo, EDI og stiga á netinu. Efst, **Stazione in questo contest** (Stöð í þessari keppni): kallmerki og lokator sem aðeins eru notuð í þessari keppni (sjálfgefið þau almennu úr **Impostazioni › Stazione** (Stillingar › Stöð); til dæmis sérstakt kallmerki eða lokator á ferðastöð). Í stöðvarröndinni, á undan tíðninni, birtast kallmerki og lokator opnu keppninnar. Þetta eru sömu gögn og á eyðublaðinu sem opnast á undan nýrri keppni og þau **tilheyra opnu dagbókinni**: þótt þeim sé breytt hefur það engin áhrif á aðrar dagbækur. Þau sem eru eins og almennu gögnin fylgja **Impostazioni › Stazione** ef þú breytir þar.

Ef vöttin fara yfir mörk valins flokks segir glugginn frá því: «⚠ 1000 W eru yfir mörkum flokksins LOW (100 W): leiðréttu flokkinn eða vöttin ef þetta er villa.» Þetta er aðeins viðvörun. Ef þú breytir afli, svæði eða héraði þegar QSO eru þegar komin segir önnur viðvörun hve mörg þeirra eru enn með fyrri skiptiupplýsingar: dagbókin breytist ekki af sjálfu sér.

| Reitur | Hvað hann gerir |
|---|---|
| Nome, Email, Club (Nafn, netfang, klúbbur) | haus dagbókarinnar |
| Operatori (multi-op) (Stjórnendur) | kallmerki stjórnendanna |
| Operatore (Stjórnandi) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (Aðstoð) | NON-ASSISTED, ASSISTED (ef þú notar cluster, RBN eða skimmer) |
| Banda (Tíðnisvið) | ALL eða eitt tíðnisvið (einnig VHF/UHF/SHF, t.d. 20M, 2M, 432) |
| Potenza (Afl) | HIGH, LOW, QRP (mörkin eru í reglunum) |
| Modo (Sendingarháttur) | MIXED, CW, SSB, RTTY, DIGI, FM; í keppnum með einum sendingarhætti gildir hvort sem er sá sem keppnin tilgreinir |
| Trasmettitori (Sendar) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (Stöð) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (Tími) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (aðeins ef reglurnar gera ráð fyrir þeim) |
| Progressivo (Raðnúmer) | aðeins til lestrar: eitt, eða frá 001 á hverju tíðnisviði, eftir keppni og flokki |
| Controllo della categoria (Athugun flokks) | **Prima dell'invio controlla i QSO fuori dalla categoria** (Athuga fyrir sendingu QSO utan flokksins): sjálfgefið kveikt, gildir fyrir allar keppnir. Þegar kveikt er á því eru uppgefnu stigin í Cabrillo stig flokksins þíns; þegar slökkt er, stig allrar dagbókarinnar (kafli 14) |
| Promemoria d'invio (Áminning um sendingu) | **All'avvio ricordami i log ancora da mandare** (Minna mig við ræsingu á dagbækur sem á eftir að senda): sjálfgefið kveikt, gildir fyrir allar keppnir (kafli 14) |
| Contest a tappe (Keppni í áföngum) | **All'avvio apri un log nuovo se ne comincia un'altra** (Opna nýja dagbók við ræsingu ef annar áfangi hefst): sjálfgefið kveikt, gildir fyrir allar keppnir í áföngum eða á kvöldum |

Flokkurinn er einnig notaður með mörgum stjórnendum til að velja sendireglurnar (kafli 12). Með yfirflokknum **CLASSIC** (CQ WW og CQ WPX) reiknar forritið sjálft líka Classic-stigin, við hlið venjulegu stiganna (kafli 5, *Ore di attività e pause* (Virkir tímar og hlé)); án orðsins CLASSIC í flokknum reiknar það þau ekki. Cabrillo-skráin ber flokkinn sem þú valdir. Í IOTA helst orðið DXPEDITION ef það hefur þegar verið vistað.

**Stöðvardagbók.** **File › Log di stazione** (Skrá › Stöðvardagbók) opnar hversdagsdagbókina, utan keppna: eina skrá, `STATION_log.yalog`, sem aldrei tekur enda. Hún hefur hvorki stig, margfaldara né tvítekningar. Skráð eru kallmerki, skýrslur, nafn, QTH og athugasemdir; undir reitunum stendur «Mai collegato» (Aldrei unnin) eða hversu oft og hvenær þú hefur þegar unnið þá stöð.

**File › Copia questo contest nel log di stazione** (Skrá › Afrita þessa keppni í stöðvardagbókina) bætir við QSO úr opnu keppninni en sleppir þeim sem þegar eru þar.

## 5. Að skrá QSO

### Kallmerkjareiturinn og skiptiupplýsingarnar

Skrifaðu kallmerkið: allt breytist sjálfkrafa í hástafi. Frá 3 táknum birtast þrjár línur undir reitunum:

1. land, heimsálfa, CQ-svæði, fjarlægð í km og stefna;
2. **DOPPIO su questa banda** (TVÍTEKIÐ á þessu tíðnisviði, grátt), eða **Nuovo moltiplicatore: …** (Nýr margfaldari: …), eða **Nuovo · n punti** (Nýtt · n stig). Kallmerkið er litað eins og í N1MM: **grænt** ef það gefur minnst tvo ólíka margfaldara (t.d. CQ-svæði og land), **rautt** ef það gefur einn, yfirstrikað ef það er tvítekið;
3. þegar QRZ.com er virkt: nafn, borg, lokator, QSL-umsjónarmaður og LoTW (kafli 13).

Skiptareitirnir breytast eftir keppninni og, ef reglurnar gera ráð fyrir því, eftir kallmerkinu (t.d. W/VE eða DX). Í innsláttarlínunni kemur á eftir kallmerkinu fyrst það sem þú sendir: **RST tx** (má breyta, til dæmis í blönduðu CW/SSB QSO) og feitletrað **númerið** og önnur send gögn þegar keppnin krefst þeirra; síðan það sem þú tekur á móti (**RST rx**, númer, lokator, margfaldari). RST-reiturinn fyllist sjálfkrafa með 599 (59 í tali) og fylgir skiptum á sendingarhætti: þegar farið er úr CW í SSB verður 599 að 59 og öfugt (skýrsla sem þú skrifaðir sjálf/ur, önnur en 59/599, helst). Forritið leggur til þegar þekktar skiptiupplýsingar, í þessari röð: **dagbók þessarar keppni** (nýjasta QSO við stöðina), **call history** og, fyrir CQ- og ITU-svæði, **cty.dat**. Ef þú leiðréttir svæðið helst þitt gildi. Hjá þeim sem eru á ferð (/M, /MM, /AM, /R) er staðsetningin ekki lögð aftur til úr dagbókinni. Í IARU HF senda stöðvar landsfélaganna skammstöfun (DARC, R1…): reiturinn tekur við henni í stað ITU-svæðis, og fyrir DA0HQ og þess háttar er ekkert svæði lagt til. Gildi sem forritið leggur til (dagbók, call history, svæði, IOTA, lokator) er **grátt og skáletrað** þar til þú staðfestir það með bilslá, Tab eða Enter í reitnum eða skrifar það aftur: þannig greinir þú það sem þú heyrðir frá því sem forritið býst við. Skráningin stöðvast ekki; ef þú breytir kallmerkinu uppfærist óstaðfest gildi eða hverfur.

**Að fara á milli reita.** Bilslá eða Tab: næsti reitur, og farið er í gegnum þá alla: kallmerki, RST tx, RST rx, númer, lokator. Shift+Tab: fyrri reitur. Í báðum RST-skýrslunum er annar tölustafurinn þegar valinn: með `2` verður 59 að 52. Ef þú vilt heldur fara beint í númerið skaltu kveikja á **Con Spazio: Salta i rapporti già scritti** (Með bilslá: Sleppa RST sem þegar er útfyllt) í **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Stillingar › Stöð, keyer og hljóð… › Enter-lykill); Tab fer alltaf í gegnum alla reitina.

**Að breyta RST-skýrslunni.** Úr hvaða reit sem er fer **Alt+V** í mótteknu skýrsluna og **Alt+Shift+V** í þá sendu, með annan tölustafinn þegar valinn; Enter, bilslá eða Tab færa þig aftur þangað sem þú varst. Aftast í skýrsluna geturðu skrifað **s** (scatter), **a** (aurora) eða **m** (multipath): `59s`.

**Að skipta um stöð.** Ef þú velur aðra stöð (spot, kallmerki í mótteknum texta eða í check partial) hreinsast línan og byrjar upp á nýtt; ef þú ert aðeins að leiðrétta kallmerkið haldast skiptiupplýsingarnar sem þegar hafa verið skrifaðar. QSO sem er fullgert en ekki enn skráð tapast ekki með einum smelli: í fyrsta skipti birtist «⚠ QSO við … er fullgert en ekki skráð», og aðeins ef þú endurtekur sömu skipun innan 5 sekúndna er farið í burtu.

**Styttar tölur.** Þegar kveikt er á **Numeri abbreviati** (Styttar tölur) (sjálfgefið, kafli 15) getur þú skrifað í raðnúmerið N = 9, T eða O = 0, A = 1: «1TN» verður 109 á meðan þú skrifar. Dagbókin skráir tölustafina.

### Frjáls innsláttur: allt QSO-ið í einni línu

Ef þú vilt heldur skrifa allt í eina línu, eins og í TACLog, skaltu kveikja á **Scrittura libera** (Frjáls innsláttur) í **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Stillingar › Stöð, keyer og hljóð… › Enter-lykill) (sjálfgefið slökkt). Í kallmerkjareitinn skrifar þú hlutana í hvaða röð sem er, aðskilda með bili: `IK1ABC JN45OM 59R 014`. Fyrir neðan sést hvert hver þeirra fer: í appelsínugulu þeir vafasömu, í rauðu þeir sem skildust ekki.

- **Bilslá** aðskilur hlutana; **Tab** setur þá í reitina og fer þangað; **Enter** setur hvern hluta í sinn reit og QSO-ið heldur áfram eins og venjulega.
- Hluti sem skilst ekki verður eftir í línunni og QSO-ið er ekki skráð, ekki einu sinni með Ctrl+Enter. Til að leiðrétta skaltu skrifa hlutann aftur.
- Ef hluti er vafasamur þarf annað Enter til að skrá.

| Þú skrifar | Það þýðir |
|---|---|
| `59R` | móttekin skýrsla 59 |
| `59SR`, `59AR`, `59MR` | móttekin skýrsla, um scatter, aurora eða multipath |
| `59SS`, `59AS`, `59MS` | send skýrsla, um scatter, aurora eða multipath |
| `59S` | móttekin skýrsla, um scatter; undir 5 GHz er hún vafasöm, því hún getur þýtt «sent» |
| `45` | númerið; ef þetta er skýrslan skrifar þú `45R` |

### Enter: ESM eða CT/QARTest-stíll

Valið er í **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Stillingar › Stöð, keyer og hljóð… › Enter-lykill). Sjálfgefið er ESM.

Til að kveikja og slökkva á því í miðri keppni er hnappurinn **ESM** við hliðina á RUN: grænt = kveikt. Þegar ESM er kveikt hafa F-hnapparnir, sem verða sendir við næsta Enter, ramma. Virkar í CW, RTTY og tali.

**Sjálfkrafa úr RUN í S&P** (aðeins HF; slökkt með **Run/S&P automatico** (Sjálfvirkt Run/S&P), kafli 15). F1 setur í RUN og man CQ-tíðnina, eina á hverju tíðnisviði. Ef þú snýrð VFO um meira en 300 Hz í CW og RTTY, eða 1 kHz í tali, er farið í S&P; split telst ekki með. **Ctrl+Q**, eða smellur á merkið **CQ** í band map, fer aftur á tíðni og sendingarhátt CQ, í RUN. Ef þú skiptir sjálf(ur), með hnappnum eða Alt+U, ræður þú þar til þú ýtir aftur á F1. Ef tíðnin breytist stöðvast sjálfvirka CQ-ið.

**ESM (eins og í N1MM)**, í RUN:

| Aðstæður | Enter gerir |
|---|---|
| kallmerkjareitur tómur | F1 (CQ) |
| tvítekið kallmerki | eins og hin: sá sem kallar aftur er oft ekki með þig í dagbókinni sinni. Þegar slökkt er á **Lavora i doppi in RUN** (Hafa samband við tvítekna í RUN) (kafli 15): hnappurinn með «QSO B4» (sjálfgefið F7) |
| skiptiupplýsingar ófullgerðar | F5 + F2 (kallmerki hans og skiptiupplýsingar) og fókus á næsta reit |
| þú hefur þegar svarað því kallmerki og bendillinn er á skiptiupplýsingunum, enn tómum | F8 (AGN): biður um endurtekningu |
| eins og að ofan, en í keppni með lokator vantar aðeins lokatorinn, eða aðeins númerið | «LOC?», eða hnappurinn sem hefur «NR?» í texta sínum eða merkingu (sjálfgefið F9): biður aðeins um það sem vantar |
| skiptiupplýsingar fullgerðar | F3 (TU) og skráir QSO-ið |
| skiptiupplýsingar komnar, en þú leiðréttir kallmerkið eftir svarið | F5 + F3 (rétt kallmerki og TU) og skráir QSO |
| þú hefur skrifað aðra stöð ofan í þá fyrri | F5 + F2 til nýju stöðvarinnar; skiptiupplýsingum þeirrar fyrri er eytt |

Í S&P:

| Aðstæður | Enter gerir |
|---|---|
| kallmerkjareitur tómur | ekkert |
| bendill á kallmerkinu | F4 (mitt kallmerki), í hvert sinn sem þú ýtir; bendillinn verður kyrr þar |
| bendill í skiptiupplýsingunum, enn ófullgerðum | F4 (mitt kallmerki) |
| bendill í skiptiupplýsingunum, fullgerðum (líka aðeins tillögðum) | F2 (skiptiupplýsingar) og skráir |
| Ctrl+Enter með fullgerðum skiptiupplýsingum | F2 (skiptiupplýsingar) og skráir, úr hvaða reit sem er |

Þegar stöðin svarar þér ferðu í skiptiupplýsingarnar með bilslá eða Tab. Eftir svar er því aðeins haldið áfram ef þú ákveður það, og skiptiupplýsingar sem forritið leggur til skrá ekkert af sjálfu sér.

**VFO snúið í S&P** (aðeins HF). Ef þú færir þig frá stöð sem er skrifuð en hefur ekki enn verið kallað á hverfur kallmerkið úr reitnum, svo þú skráir ekki stöð á tíðni annarrar. Hún verður eftir í band map, þar sem hún var, með daufu merki «ekki kallað á». Ef þú hefur þegar skrifað skiptiupplýsingarnar er engu breytt. Slökkt er á þessu með **Cambio di stazione in S&P** (Skipt um stöð í S&P) (kafli 15).

**Hvenær QSO fer í dagbókina.** QSO-ið er skráð þegar skilaboðin sem ljúka því fara raunverulega af stað. Ef þau fara ekki af stað (stöðin eða tengið ótengt, PTT ekki tilbúið, sending ekki leyfð, Esc áður en hún byrjar) haldast reitirnir útfylltir og þú lest «⚠ … ekki skráð, skilaboðin fóru ekki af stað»: ýttu aftur á Enter, eða á **Ctrl+Enter** til að skrá samt. Með Esc þegar skilaboðin eru þegar í loftinu er QSO-ið í dagbókinni og forritið segir frá því. Ef ekkert þarf að senda er skráð strax.

Í tali eru F5 + F2 tvö talskilaboð hvort á eftir öðru, með PTT inni.

**LOC? og NR?** Í tali er ekkert sent ef skilaboðin hafa enga WAV-skrá eða ef enginn hnappur heitir «NR?», og viðvörun segir þér að biðja um það munnlega: «Númerið vantar: biddu um það munnlega». Ef forritið á að biðja um það skaltu velja WAV-skrá og skrifa `NR?` í merkingu hennar. Í CW og RTTY fer AGN af stað ef skilaboðin «LOC?» eru tóm eða ef enginn hnappur hefur «NR?». Til að fá alltaf AGN skaltu slökkva á **Manca un pezzo** (Hluta vantar) (kafli 15).

**CT/QARTest-stíll**: Enter skráir QSO-ið þegar skiptiupplýsingarnar eru fullgerðar; Ins = kallmerki hans og skiptiupplýsingar; + (líka á talnaborðinu) = F3 (TU) og skrá. Ef reit vantar: «⚠ vantar: …. QSO ekki skráð».

Hnappurinn **Ins** sendir «kallmerki hans + skiptiupplýsingar» einnig í ESM-ham.

**«NR?» eftir skráningu.** Þegar kallmerkjareiturinn er tómur endurtaka F2, Ins og önnur skilaboð með raðnúmeri skiptiupplýsingar síðasta QSO sem þú skráðir, með númeri þess (ekki F1 og F3). Í tali sýnir stikan neðst númerið sem þú átt að endurtaka munnlega: «Endurtek 123 til …».

### Kallmerki í bið (Alt+A)

Þú ert í RUN og tveir kalla á þig: skrifaðu fyrra kallmerkið og ýttu á **Alt+A** (eða **Modifica › Metti in attesa il nominativo scritto** (Breyta › Setja innslegna kallmerkið í bið)). Kallmerkið fer í línuna «Í bið», reiturinn losnar og þú vinnur hina stöðina. Þegar QSO-ið hefur verið skráð fer það fyrsta í bið **sjálfkrafa í reitinn**: ekkert er sent, þú svarar sjálf(ur) með Enter. Gildir í CW, SSB og RTTY; í CW og RTTY má líka nota **Ctrl + smell** á kallmerkið í mótteknum texta.

- **Smellur** á kallmerki í bið: strax í reitinn; **hægri smellur**: fjarlægt. Litirnir eru þeir sömu og í band map.
- Stöðvar sem þegar hefur verið haft samband við fara inn með viðvörun; þegar slökkt er á **Lavora i doppi in RUN** (Hafa samband við tvítekna í RUN) (kafli 15) fara þær ekki inn.
- Ef þú hefur þegar skrifað skiptiupplýsingar þeirrar stöðvar verður kallmerkið eftir í reitnum.
- Línan tæmist ef þú skiptir um sendingarhátt, ef þú færir þig um meira en 1 kHz eða ef þú ferð í S&P.

**Ein skilaboð.** Í RTTY, þegar einhver er í bið, sendir Enter sem lýkur QSO-inu ein skilaboð í stað F3 sem kalla líka á næsta: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. Í CW gerist það aðeins ef þú kveikir á **Nominativi in attesa in CW** (Kallmerki í bið í CW) (kafli 15): `DL1ABC TU NOW OK2XYZ 5NN 124`. Aldrei í tali.

**Hálfkláruð QSO á VHF.** Frá 50 MHz og upp, ef þú hefur þegar svarað stöð eða náð einhverju og merkið hverfur, setur **Alt+A** hana meðal QSO **Da finire** (Ólokið), undir reitunum. Í S&P fer hún alltaf þangað. Númerið losnar aftur: ef stöðin kallar á ný fær hún nýtt.

- **Smellur** á kallmerki: tíðni, sendingarháttur og það sem þú hafðir náð fara aftur á sinn stað, líka hlutarnir sem forritið hafði ekki skilið.
- **Hægri smellur**: **Gira l'antenna a …°** (Snúa loftnetinu í …°), í þá stefnu sem þá var, eða **Togli dall'elenco** (Fjarlægja af listanum). Loftnetið snýst aðeins héðan.
- Sex þeirra sjást; hin eru í **altri … ▾** (… í viðbót ▾).
- Listinn helst jafnvel þótt þú lokir forritinu. Stöðin fer af honum þegar þú skráir QSO-ið á því tíðnisviði, líka með leiðréttu kallmerki; ef þú afturkallar þá skráningu kemur hún aftur á listann, á meðan dagbókin er opin. Í hópi í IAC sér hver og einn sínar stöðvar.

### Athuganir áður en skráð er

Áður en skráð er athugar forritið reitina:

| Reitur | Athugun |
|---|---|
| Locatore (Lokator) | 6 tákn (eða 8; 4 þar sem reglurnar leyfa það), gildur |
| 4 stafa reitur | ef keppnin vill reitinn, gildur (t.d. JN61); ef hún vill 6 stafi er QSO-ið aðeins skráð með Ctrl+Enter og gefur 0 stig þar til þú fyllir hann út. Á 50 MHz nægja 4 fyrir þá sem eru utan svæðis 1 (Region 1) |
| Progressivo (Raðnúmer) | aðeins tölustafir, mest 5 |
| Zona CQ (CQ-svæði) | 1–40 |
| ITU-svæði | 1–90 (í IARU HF líka skammstöfun landsfélags) |
| Reitur með lista | gildið er á listanum yfir leyfileg gildi (héruð, ríki, deildir…) |

Í UBA-keppnum (UBA DX, PSK63, Spring, ON Contest) stöðvar **UBA-deild sem er ekki á listanum** ekki skráningu: QSO-ið er skráð eins og það er skrifað og undir reitunum birtist «⚠ sezione … non in elenco — accettata come scritta» (deild … ekki á lista — samþykkt eins og skrifuð); QSO-ið fer líka á lista yfir QSO til yfirferðar (File › Verifica del regolamento (Skrá › Reglnaathugun)). «XXX» (utanfélagsmenn) er á listanum: engin viðvörun, en í UBA DX gildir það ekki sem margfaldari. Sérstök belgísk kallmerki (OR, OS, OQ, OP0…) teljast sem sérstakt forskeyti, reiknað eins og í WPX (OR50UBA → OR50, OS0S → OS0).

Hið sama gildir um fylki, héruð og deildir í ARRL-keppnunum (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day og í QSO party: skammstöfun sem er ekki á listanum er skráð eins og hún er skrifuð, með viðvörun, en **gefur ekki margfaldarann** fyrr en þú leiðréttir hana. Skammstafanir sem tákna sama stað teljast sem ein: PQ og QC, PEI og PE, NWT og NT, og nær alls staðar NL og NF.

Ef reitur er ekki í lagi er QSO-ið ekki skráð: skilaboðin segja hvað er að og fókusinn fer á reitinn. **Ctrl+Enter** skráir samt.

Ef **skiptiupplýsingarnar eru ófullgerðar** opnast glugginn «Ófullgert QSO» með Ctrl+Enter: hann segir hvað vantar og að svona gefi QSO-ið 0 stig. **Salvalo lo stesso (S)** (Vista það samt (S)) setur það í dagbókina með «(ófullgert)», **Non salvarlo (N)** (Ekki vista það (N)) sleppir því, Esc fer aftur í reitina. Í **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Stillingar › Stöð, keyer og hljóð… › Ófullgert QSO) geturðu valið **Salva e consuma il numero** (Vista og nota númerið): þá er vistað strax, án spurninga. Í hvorugu tilvikinu er sent. Ófullgert QSO gerir ekki það góða sem kemur á eftir að tvítekningu; þegar það er fyllt út fær það stigin aftur.

**Vafasamt kallmerki.** Ef kallmerkið er ekki í gagnagrunnunum og svipað kallmerki er til birtist undir reitunum, um leið og þú hættir að skrifa (eða ferð úr reitnum), «… er ekki í gagnagrunninum; kannski …». Þetta er aðeins viðvörun: hún stöðvar ekki Enter.

**Óþekkt land og færanlegar stöðvar.** Undir reitunum getur líka birst «óþekkt land: athugaðu kallmerkið», þegar cty.dat þekkir það ekki, og «þegar haft samband sem IK1ABC kl. 12:34», þegar stöðin er þegar í dagbókinni með eða án /P, /QRP, /M eða /A. Slökkt er á þessu í **Tasto Invio** (Enter-lykill) (kafli 15).

Síðan eru það **mjúku viðvaranirnar**, sem krefjast annars Enter:

- lokator annar en sá sem þekktur er fyrir það kallmerki (utan VHF-keppna; á VHF sjá hér að neðan);
- raðnúmer miklu hærra en þau sem bárust síðustu tvær klukkustundir (minnst 10 QSO þarf);
- tíðni utan allra tíðnisviða («… kHz er utan allra tíðnisviða: í dagbókinni færi það á …»).
- ómöguleg skýrsla (t.d. 95);
- hálfskrifað kallmerki (t.d. «IK8?»);

- IOTA: tilvísun sem er ekki til í listanum, tilheyrir öðru DXCC-landi en kallmerkið, eða er önnur en sú sem er þekkt fyrir það kallmerki (úr dagbókinni, call history, klasa-spoti eða landinu).

Við fyrsta Enter birtist viðvörunin (í gulu, með «Invio di nuovo per registrare», Enter aftur til að skrá); við annað Enter er QSO-ið skráð.

**VHF-keppnir: lokator til staðfestingar.** Í keppnum með skiptum á lokator (frá 50 MHz og upp), ef móttekni lokatorinn passar ekki við þann úr fyrra QSO við sömu stöð í þessari dagbók, úr call history eða úr gagnagrunnunum (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), birtist stutt spurning áður en skráð er, til dæmis «JN61FW atteso (call history): registro JN61FX?» (JN61FW vænst (call history): skrá JN61FX?). **Enter** = Já, QSO-ið er skráð með skrifaða lokatornum; **Esc** = Nei, aftur í lokatorreitinn til að leiðrétta. Ef stöðin er þekkt í fleiri reitum og skrifaði lokatorinn er einn þeirra er ekki spurt. Óvenjulegar fjarlægðir eru ekki tilkynntar í umferð, aðeins í reglnaathuguninni.

**Lokator og land.** Ef engar stöðvar frá því landi eru þekktar í þeim reit birtist undir reitunum til dæmis «JN41: hér eru engar stöðvar þekktar frá DL». Það stöðvar ekki Enter; í keppnum um Tunglið er þetta ekki.

**Lokator aldrei heyrður.** Ef þú skráir með lokatorinn enn gráan, þ.e. tillagðan af forritinu, er QSO-ið áfram merkt «(lok. óstaðfestur)». Til að staðfesta hann skaltu fara í gegnum reitinn með bilslá, Tab eða Enter áður en þú skráir; eftir á notar þú **Locatore confermato** (Lokator staðfestur) (Ctrl+hægri smellur á QSO-ið) eða tekur merkið af í **Modifica QSO** (Breyta QSO). Merkið er aðeins í þinni dagbók: það fer ekki í skrárnar sem á að senda.

### IOTA: hópur og margfaldari í hinum sendingarhættinum

Í keppnum með IOTA-reit (RSGB IOTA):

- þegar reiturinn hefur tilvísun birtist á fyrstu línunni undir reitunum **tilvísun · heiti hóps** (t.d. «EU-017 · Eolie (Aeolian) Islands»); IOTA-listinn þarf að vera í möppunni `dati` (kafli 2);
- þegar kallmerkið hefur verið slegið inn fyllist tómi IOTA-reiturinn sjálfkrafa með væntanlegu tilvísuninni: fyrst þeirri úr dagbók keppninnar, svo úr call history, svo úr síðasta klasa-spoti með tilvísunina í athugasemdinni, loks úr DXCC-landinu ef það svarar til eins IOTA-hóps (t.d. G = EU-005). Ef þú leiðréttir hana stendur þín;
- viðvaranirnar í gulu: tilvísun sem er ekki til, tilheyrir öðru DXCC-landi, er önnur en sú væntanlega;
- í keppnum þar sem sami margfaldari telur eftir tíðnisviði **og sendingarhætti** (IOTA: CW og SSB) birtist, ef tilvísunin hefur verið unnin í öðrum hættinum en ekki hinum, til dæmis «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 unnin á CW á 20 m, vantar á SSB): þá er rétti tíminn til að biðja um QSY yfir á tal, eða muna það þegar stöðin fer yfir á SSB.

### Skipanir í kallmerkjareitnum

Skrifaðu og ýttu á Enter:

| Skrifaðu | Hvað gerist |
|---|---|
| tíðni í kHz (t.d. `14025.3`) | QSY á þá tíðni |
| tíðni undir 1000 (t.d. `025.3`) | QSY innan sama tíðnisviðs: núverandi MHz haldast |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | skipt um sendingarhátt |

### Tvítekningar, margfaldarar og stig

Stigin eru endurreiknuð sjálfkrafa við hvert QSO, hverja breytingu eða eyðingu. Tvítekningar haldast í dagbókinni með «(dupe)» og gilda núll.

**/MM-stöðvar í CQ WW (CW, SSB og RTTY).** Sjóstöðvar á ferð hafa ekkert land: þær gilda aðeins sem svæðismargfaldari, aldrei sem land, án viðvarana. Svæðið er það sem þú tekur á móti (svæði heimakallmerkisins er ekki lagt til og ekki borið saman við cty.dat); stigin reiknast út frá heimsálfu þess svæðis (I2XYZ/MM á svæði 15 gefur Ítala 1 stig, ekki núll eins og sama land). Svæði sem liggja á tveimur heimsálfum (20, 28, 40) og /MM án svæðis teljast önnur heimsálfa. Í WPX breytir /MM ekki forskeytinu. Sent raðnúmer er hæsta þegar senda númerið + 1, svo það endurtekur sig ekki eftir eyðingu. Hvort það er eitt eða byrjar á 001 á hverju tíðnisviði ræðst af reglum keppninnar (IARU R1 VHF/UHF/µW og nær allar VHF-keppnir með km: eftir tíðnisviði; Field Day di Ferragosto: eitt). Í sumum keppnum fer það eftir **flokknum**: í CQ WPX multi-two og multi-multi, í ARI DX og Russian DX multi-multi, í OK-OM DX multi-two og í Trans-Tasman multi-multi byrjar það á 001 á hverju tíðnisviði, í öðrum flokkum er það eitt. Valið sést í **Impostazioni › Dati e categoria di questo contest** (Stillingar › Gögn og flokkur þessarar keppni), línunni «Progressivo» (Raðnúmer).

### Að leiðrétta dagbókina

| Aðgerð | Hvernig |
|---|---|
| Breyta QSO | tvísmellur á línuna, eða **Modifica › Modifica QSO selezionato (o l'ultimo)** (Breyta › Breyta völdu QSO (eða því síðasta)) |
| Eyða QSO | Del á línunni, eða **Modifica › Cancella QSO selezionato** (Breyta › Eyða völdu QSO); forritið biður um staðfestingu |
| Afturkalla síðustu breytingu | **Ctrl+Shift+Z**, eða **Modifica › Annulla ultima modifica al log** (Breyta › Afturkalla síðustu breytingu á dagbók) |
| Hreinsa innsláttarlínuna | **Alt+W** |
| Gefa kallmerki rétta landið | Ctrl+hægri smellur á QSO-ið í dagbókinni, **… è di…** (… er frá…) |

**Áður en eytt er** segir gluggi hvaða QSO þetta er og hvað þú missir (margfaldara og stig): **Cancella (C)** (Eyða (C)), **Non contare, X-QSO (N)** (Ekki telja, X-QSO (N)), **Annulla (A)** (Hætta við (A)). Enter og Esc hætta við. Slökkt er á spurningunni í **Modifica › Chiedi prima di cancellare** (Breyta › Spyrja áður en eytt er).

Glugginn **Modifica QSO** (Breyta QSO):

| Reitur | Hvað hann gerir |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (UTC-tími) | tími QSO-sins |
| Frequenza (Tíðni) | í kHz (14025.0) eða í MHz (14.025); tíðnisviðið er endurreiknað út frá tíðninni |
| Modo (Sendingarháttur) | sendingarháttur QSO-sins; þegar farið er úr CW í SSB verða sjálfgefnu skýrslurnar 599 að 59, og öfugt, líka í sendu skiptiupplýsingunum |
| Nominativo (Kallmerki) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Móttekið: RST, Móttekið: Lokator, …) | einn reitur fyrir hvern lið í skiptiupplýsingum keppninnar (eins og aðskildu ADIF-reitirnir: RST_RCVD, SRX, GRIDSQUARE…); ef QSO-ið hefur fleiri gildi birtist **Ricevuto: altro** (Móttekið: annað) |
| RST inviato (Sent RST) | ef þú breytir því og snertir ekki sendu skiptiupplýsingarnar uppfærast skiptiupplýsingarnar líka (RST_SENT í ADIF) |
| Progressivo inviato (Sent raðnúmer) | ef þú breytir númerinu og snertir ekki sendu skiptiupplýsingarnar uppfærast skiptiupplýsingarnar líka |
| Scambio inviato (Sendar skiptiupplýsingar) | eins og þær birtast í Cabrillo (t.d. 599 015) |
| Trasmettitore (Sendir) | aðeins í flokkum með tvö merki: hver gerði QSO-ið, TX1 eða TX2 (run eða mult); þetta er síðasti dálkurinn í Cabrillo |
| Registrato col CAT perso (Skráð án CAT) | aðeins í þeim QSO: taktu merkið af þegar þú hefur athugað tíðnisvið og tíðni |
| Locatore non confermato (Lokator óstaðfestur) | aðeins í þeim QSO: taktu merkið af ef þú heyrðir hann í raun; ef lokatornum er breytt hverfur það sjálfkrafa |

Breytt er afriti: QSO-ið í dagbókinni breytist aðeins með OK. Ef tíminn, tíðnin eða raðnúmerið eru ekki gild helst glugginn opinn og segir hvað er að; ómögulegt gildi (svæði 82, hérað sem er ekki til) má halda með **Salva lo stesso** (Vista samt). Afturköllun gildir um innslátt, breytingar og eyðingar sem gerðar hafa verið síðan dagbókin var opnuð; röð QTC sem vistuð var saman er tekin af í einu lagi, og sama gildir um innflutning. Í fjölstjórnendakeppni afturkallar hún aðeins það sem þú gerðir á þessari tölvu, og það berst líka til hinna vinnustöðvanna. **Non contare (X-QSO)** (Ekki telja): gátreiturinn í breytingaglugganum (hægrismellur á línuna), eða liðurinn í valmyndinni Modifica, heldur QSO-inu í dagbókinni með 0 stigum og án margfaldara; línan sýnir «(telur ekki)» og í Cabrillo kemur það út sem `X-QSO:`, svo að mótstöðin teljist ekki «ekki í dagbók». Hægt er að hafa samband við stöðina aftur. `X-QSO:`-línur úr innfluttu Cabrillo teljast ekki heldur. Í EDI-skrám kemur það út sem `ERROR`-lína: 0 stig, en tíminn og númerið sem þú sendir haldast.

**Þetta kallmerki er frá…** Ef cty.dat gefur stöð rangt land (leiðangur, sérstakt kallmerki) skaltu hægrismella á spotið og velja **… è di…** (… er frá…), eða nota Ctrl+hægri smell á QSO-ið í dagbókinni: leitaðu að landinu og skrifaðu CQ- og ITU-svæði ef þarf. Gildir líka með /P, /M og /QRP, í öllum keppnum; stig og margfaldarar eru strax endurreiknuð. Með **Togli l'eccezione** (Fjarlægja undantekninguna) verður það aftur eins og í cty.dat.

### Virkir tímar og hlé (Ctrl+O)

Margar reglur takmarka virka tíma einmenningsstöðvar: CQ WPX 36 klst. af 48, WAE 36 af 48, ARRL 10 m 36 af 48, Sweepstakes 24 af 30 (allar stöðvar), ARRL RTTY Roundup 24 af 30 með mest tveimur hléum, NAQP 10 af 12, IOTA 12 af 24 í 12 klukkustunda flokknum, CQ WW og WPX «Classic» 24 af 48, VHF «6 klukkustundir» í mest tveimur tímabilum. CQ WW, ARRL DX og IARU HF hafa engin takmörk. **Visualizza › Ore di attività e pause** (Skoða › Virkir tímar og hlé) (Ctrl+O) sýnir, fyrir flokkinn sem valinn er í *Dati e categoria di questo contest* (Gögn og flokkur þessarar keppni):

- reglurnar: hámark klukkustunda, lágmarkshlé, hámarksfjölda hléa eða tímabila, 10 mínútna regluna og skipti á tíðnisviði á klukkustund hjá multi, með heimild í reglunum (takmörk sem ekki hafa verið staðfest eru merkt sem bráðabirgða);
- stórt notaða tíma, þá sem eftir eru (grænt, appelsínugult undir 30 mínútum, rautt þegar þeir eru búnir), hléið sem stendur yfir og hve mikið hlé þú þarft enn að taka til að ná til loka;
- tímalínu keppninnar: virkni í bláu, gild hlé í grænu, of stutt bil (sem teljast virkni) í appelsínugulu, tilkynnt hlé fyrir ofan stikuna, «núna» í rauðu;
- lista yfir kafla án QSO, hverjir gilda sem hlé og hverjir ekki;
- ráðin: hvenær tímarnir klárast ef þú vinnur án þess að stoppa, hve mörg hlé eru eftir, tímar sólarhringsins með fæst QSO hingað til (bestir til að stoppa).

**Hvernig þeir eru taldir.** Eins og dagbókaryfirferðin gerir er hver mínúta með a.m.k. einu QSO (eða QTC í WAE) virkni; röð mínútna án QSO er aðeins gilt hlé ef hún nær lágmarkslengd, annars telst hún virkni. Láttu því líða einni mínútu meira en lágmarkið milli tveggja QSO: fyrir 60 mínútna hlé, eftir QSO kl. 12:00 það næsta kl. 13:01 eða síðar (12:00 → 13:00 skilur aðeins eftir 59 lausar mínútur). Tíminn fyrir fyrsta QSO og eftir það síðasta er hlé; í Stew Perry teljast líka þær mínútur sem virkni ef bilið er styttra en 30 mínútur. Í ARRL RTTY Roundup gilda aðeins tvö lengstu hléin. Ef þú ferð yfir mörkin segir forritið frá hvaða tíma og hve mörg QSO eiga á hættu að teljast ekki (margar reglur telja aðeins fyrstu tímana). Þetta er aðeins viðvörun, nema í 6 tíma VHF-flokkunum (hér fyrir neðan): þú getur haldið áfram að skrá og aukaleg QSO haldast í dagbókinni og í stigunum (líka í Sweepstakes, 24 klst. af 30): dagbókaryfirferðin ákveður.

**6 tíma VHF-flokkar** (Trofeo ARI 59 og 60, Marconi 59, IARU 6H og svipaðir). Talningin byrjar á fyrsta QSO og er ekki valin: fyrsta nógu langa hléið gildir, mælt frá einu QSO til annars. Hér haldast QSO sem gerð eru eftir 6 tímana í dagbókinni en gefa 0 stig. Í Marconi eru 6 tímarnir samfelldir, hlé meðtalin. Þar sem tímarnir eru taldir á hverju tíðnisviði fyrir sig (Trofeo ARI, Marconi, IARU 6H) telja glugginn og viðvaranirnar líka hvert tíðnisvið fyrir sig: glugginn sýnir tíðnisviðið sem er í notkun, eða tíðnisvið síðasta QSO, og segir hvert það er. Í reglnaathuguninni stendur tíðnisviðið fremst í línunni, t.d. «2 m: …».

**Classic-stig.** Ef yfirflokkurinn CLASSIC er í flokknum (CQ WW, CQ WPX) birtist undir stigunum «Classic (prime 24 h di attività)» (Classic (fyrstu 24 virkir tímar)) með stigum aðeins fyrstu 24 virku tímanna, taldra eins og að ofan með hléum sem eru minnst 60 mínútur: reglurnar segja að ef dagbókin hefur fleiri teljist aðeins fyrstu 24. Ef þú hefur farið yfir þá segir línan frá hvaða tíma QSO teljast ekki fyrir Classic; venjulegu stigin eru áfram fyrir alla dagbókina. Sama lína er í samantektinni og í reglnaathuguninni.

**FT4 Field Day, 12 tíma flokkar.** Veldu 12-HOURS undir «Tími»: forritið telur sjálft þær 12 UTC-klukkustundir sem gefa flest stig, þótt þær séu ekki samfelldar; við hlið stiganna stendur til dæmis «(12/20 h)».

**Tilkynnt hlé.** «Inizio pausa» (Hefja hlé) og «Fine pausa» (Ljúka hléi) merkja hléið sem þú ert að taka; «Aggiungi pausa…» (Bæta við hléi…) skráir eitt handvirkt (`gg/mm hh:mm - gg/mm hh:mm`, líka bara `hh:mm - hh:mm`, með athugasemd á eftir semíkommunni). Forritið segir hvort það er gilt, of stutt eða hvort QSO er inni í því. Alltaf gilda mínúturnar án QSO í dagbókinni: að tilkynna hléið er til að fylgjast með því. Upphaf keppninnar er fundið úr reglunum og fyrsta QSO; með «Cambia inizio…» (Breyta upphafi…) velur þú það sjálf(ur). Í keppnum í umferðum eða á kvöldum gildir handskrifað upphaf aðeins fyrir sína umferð, þá sem er þann dag og næst þeim tíma: önnur tíðnisvið og önnur kvöld halda sínum tíma. **Prufu-QSO.** Ef fá QSO (mest 30) úr síðustu þremur klukkustundum eru í dagbókinni þegar keppnin byrjar spyr forritið hvort setja eigi þau í geymslu og byrja aftur frá 001; heilt afrit af dagbókinni verður eftir í dagbókarmöppunni, í skrá `.prova-….yalog`. Glugginn tekur ekki fókusinn, svo að þú getur haldið áfram að skrifa. Ef reglurnar tilgreina ekki tímann birtist spurningin aðeins eftir að þú velur hann með «Cambia inizio…».

**Hlé stendur yfir.** Í keppnum með tímamörkum birtist við hlið klukkunnar, eftir 10 mínútur án QSO, til dæmis «Hlé 0:42, gilt kl. 04:01»; þegar það er orðið gilt stendur «þegar gilt». Ef þú heldur áfram síðustu 20 mínúturnar áður en það verður gilt, og þú þarft á því hléi að halda, varar forritið við og skipunin fer ekki af stað: endurtaktu hana til að halda áfram, Esc til að vera áfram í hléi. Ef þú ert þegar að kalla er ekki spurt um neitt.

**Tímar á tíðnisviðinu.** Ef flokkurinn þinn hefur 10 mínútna regluna eða hámark skipta á klukkustund stendur við hlið klukkunnar «20 m: laust kl. 14:13» og «skipti 9/10»: þetta gildir líka fyrir einstaka stjórnendur (til dæmis í EUHFC, þar sem skipti um sendingarhátt teljast einnig með). Í appelsínugulu ertu við mörkin, í rauðu væri QSO núna utan reglna; ef þú færir þig of snemma segir viðvörun hvers vegna. Með einni tölvu er sendingin ekki stöðvuð; með fleiri vinnustöðvum á neti er hún það, nema hljóðneminn (kafli 12, **TX VIETATO** (TX BANNAÐ)).

Slökkt er á báðum talningunum og viðvörunum þeirra í glugganum fyrir virka tíma (Ctrl+O).

**CQ Bande Basse Italia, 160 m.** Reglurnar leyfa mest 10 mínútur frá fyrsta QSO á 160, síðan 10 mínútna hlé; QSO á öðru tíðnisviði lokar lotunni. Við hlið klukkunnar er niðurtalning («160 m: til 18:42» eða «160 m: hlé til 18:53»), með viðvörun 2 mínútum fyrir lok. Hægt er að skrá QSO í hléinu, en forritið varar við; það gerir það líka ef þú ferð á 160 m áður en hléinu er lokið. Móttekna MDXC-númerið er skrifað í þriðja reitinn: það gefur 10 stig (20 fyrir IQ og IY).

Þegar 30 og 10 mínútur af virkni eru eftir, og þegar þær klárast, birtist viðvörun í neðstu stikunni (slökkt á henni í sama glugga).

**Tölvan vakandi.** Á meðan keppni stendur og dagbókin er opin fer tölvan ekki í svefn og skjárinn helst kveiktur; þegar keppninni er lokið, eða forritinu hefur verið lokað, verður allt aftur eins og áður. Sjálfgefið er kveikt á þessu og slökkt er á því í þessum glugga. Á Linux þarf `systemd-inhibit`, á Mac `caffeinate`, sem eru yfirleitt þegar til staðar; á Linux og Mac hefur þetta ekki enn verið prófað.

**Klukka.** Við ræsingu og síðan á klukkustundar fresti spyr forritið NTP-þjón um tímann (pool.ntp.org, síðan time.google.com) og varar við ef klukka tölvunnar skeikar meira en 2 sekúndum, og hve miklu: samstilltu tímann í stýrikerfinu, helst fyrir keppnina, því tímar QSO koma frá tölvunni. Tíma tölvunnar er ekki breytt. Slökkt er á athuguninni, eða hún endurtekin strax, í glugganum fyrir virka tíma; ef ekkert net er eða UDP-gátt 123 er lokuð segir forritið einu sinni frá því: berðu tímann saman handvirkt.

### Reglnaathugun og QSO til yfirferðar

**File › Verifica del regolamento** (Skrá › Reglnaathugun) athugar dagbókina áður en hún er send: flokk, afl sent í skiptunum yfir hámarki flokksins (ARRL DX utan W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Sent afl 1000 W, flokkur LOW (hám. 100 W))), óleyfileg QSO eða utan hluta, virka tíma og hlé, Classic-stig ef þau eru gefin upp, 10 mínútna regluna og skipti á tíðnisviði (talin eftir sendi, og líka eftir sendingarhætti þar sem reglurnar segja svo), raðnúmer sem hækka ekki, hvert og hvenær á að senda dagbókina. Fyrir neðan er listi yfir **QSO da rivedere** (QSO til yfirferðar), eitt í línu með ástæðunni:

- kallmerki sem er ekki í MASTER.SCP (fyrir /P, /MM og þess háttar gildir líka heimakallmerkið): «unico, non in MASTER.SCP» (einstakt, ekki í MASTER.SCP) ef þú hefur aðeins unnið það einu sinni, annars hve oft;
- án hlaðinnar MASTER.SCP, öll einstök kallmerki;
- CQ- eða ITU-svæði annað en vænst var: úr call history, eða úr cty.dat í löndum með aðeins eitt svæði (fyrir Bandaríkin, Kanada, Rússland í Asíu, Ástralíu, Brasilíu og önnur lönd með fleiri svæði aðeins úr call history). /MM-stöðvar í CQ WW eru ekki bornar saman.
- VHF-keppnir (ekki þær um Tunglið): fjarlægð yfir líklegu hámarki fyrir tíðnisviðið og sendingarháttinn, «spesso un locatore copiato male» (oft rangt móttekinn lokator). Hámörk í tali og CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 og 9 cm 1000, 6 og 3 cm 900, 24 GHz 600, millimetrabylgjur 400–200; með FT8/FT4 og loftsteinadreifingu (MSK144, JT6M, FSK441) aðeins meira (2 m: 2500 og 2400 km). 6 m (Es, F2) eru ekki athugaðir.
- ARRL 160 m: ARRL/RAC-deild sem passar ekki við svæði kallmerkisins (t.d. W1ABC sem gefur STX; KH6 = PAC, KL7 = AK, KP4 = PR eða VI, VE3 = ONE/ONN/ONS/GH). Í QSO-inu birtist sama viðvörun undir reitunum («— accettata come scritta» (samþykkt eins og skrifuð)) og QSO-ið er skráð eins og það er: í Bandaríkjunum má starfa utan eigin svæðis, ferðastöðin «W1ABC/5» gildir fyrir svæði 5.
- gildi samþykkt utan listans (t.d. «sezione QQQ non in elenco» (deild QQQ ekki á listanum), eða powiat í SP DX RTTY sem er ekki á opinbera listanum);
- QSO skráð þegar CAT var dottið út: «athugaðu tíðnisvið og tíðni»;
- QSO gert í fjölstjórnendakeppni á meðan reglan bannaði sendingu: «athugaðu skipti um tíðnisvið» (kafli 12);
- sendingarháttur sem keppnin gerir ekki ráð fyrir: 0 stig;
- tíðnisvið, eða sendingarháttur á því tíðnisviði, sem reglurnar leyfa ekki;
- ófullgerð QSO, með því sem vantar, og QSO sem gerð voru eftir lok keppninnar;
- óstaðfestur lokator, og lokator sem passar ekki við landið;
- ómöguleg skýrsla og ófullgert kallmerki;
- óþekkt land, og sama stöð sem haft var samband við með og án /P, /QRP, /M eða /A;
- svæði, hérað, deild, eyja eða lokator sem er annað en sama stöð sendi í hinum QSO: «Svæði 04, í hinum QSO 05»;
- kallmerki sem náðist aðeins einu sinni og er næstum eins og annað sem náðist oftar: «líkist K5ZD, náð 3 sinnum».

**ARRL 10 m, blönduð skipti.** W/VE og XE (líka KH6 og KL7) senda fylki eða hérað, DX-stöðvar raðnúmer. Ef DX-stöð sendir skammstöfun eða W/VE/XE sendir tölu er QSO-ið skráð eins og það er skrifað, með viðvörun undir reitunum («… — accettato come scritto» (samþykkt eins og skrifað)) sem stöðvar ekki; reglnaathugunin segir hve mörg þau eru. QSO-ið gefur sín stig; tala í stað fylkis gefur ekki margfaldara, en fyrir DX-stöð kemur margfaldarinn samt úr kallmerkinu.

**QTC í WAE.** Reglnaathugunin og athuganir á Cabrillo segja líka frá því ef QTC sem þú hefur sent er ólíkt QSO-inu eins og það er núna í dagbókinni («sent «0648 DL1ABC 12», í dagbókinni er nú «0648 DL1ABD 12»»), eða ef það QSO er ekki lengur til. Í skránni helst QTC eins og það var raunverulega sent.

**Tvísmellur** á línu opnar **Modifica QSO** (Breyta QSO); eftir OK uppfærist listinn. Rétt kallmerki haldast eins og þau eru: listinn er til að endurskoða þau, hann fjarlægir ekkert.

Í WAE fylgir listi yfir **QTC da rivedere** (QTC til yfirferðar), ein lína á röð: tími utan keppnistímabilsins; kallmerki í móttekinni línu sem er ekki í MASTER.SCP (ef hlaðin); ófullkomin röð (færri línur en gefnar eru upp í «n/m») eða lína án tíma, kallmerkis eða númers; númering eigin raða sem hoppar, endurtekur sig eða fer aftur á bak, og röð frá sömu stöð móttekin tvisvar; fleiri en 10 QTC við sömu stöð; QSO tilkynnt stöðinni sjálfri; QTC í óleyfilegri átt (EU-EU, eða DX-DX í CW/SSB).

## 6. Fjölvar F1–F12

Hnapparnir F1–F12 (eða hnapparnir hægra megin við innsláttarlínuna) senda fjölva núverandi sendingarháttar: CW, RTTY (einnig PSK og aðrir stafrænir sendingarhættir) eða talskilaboðin í SSB, FM og AM. Á hnappnum birtist merki fjölvans.

**Hægri smellur á hnapp**: lítill gluggi opnast með skilaboðum þess hnapps, í þeim sendingarhætti og þeirri röð sem eru í notkun; **Tutte le macro…** (Allir fjölvar…) opnar allan gluggann.

**Önnur skilaboð í S&P.** Hver hnappur getur haft sín eigin skilaboð fyrir S&P, í CW, RTTY og tali. Þetta er valfrjálst: ef þau eru tóm gilda RUN-skilaboðin í S&P, og sjálfgefið eru þau öll tóm. Til að skrifa þau skaltu fara í S&P og hægrismella á hnappinn: **Messaggio di RUN…** (Skilaboð RUN…) opnar RUN-skilaboðin, **Togli la versione S&P** (Fjarlægja S&P-útgáfuna) fer aftur í sameiginlegu skilaboðin. Hnappar með S&P-skilaboðum eru *skáletraðir*. Ef F1 í S&P hefur skilaboð án «CQ» (til dæmis `QRL?`) setur hann ekki í RUN. QTC-skilaboðin eru aðeins ein röð.

### Sjálfgefnir fjölvar

| Hnappur | CW | RTTY | SSB (merki) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Skiptiupplýsingar) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (Mitt kallmerki) |
| F5 | `!` | `!` | Suo call (Hans kallmerki) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** eru skilaboð án hnapps: ESM sendir þau þegar aðeins lokatorinn vantar. Í CW og RTTY eru þau skrifuð í **Controlla i messaggi** (Athugaðu skilaboðin) (hér fyrir neðan) eða í skilaboðaglugganum, línunni **ESM: manca il locatore** (ESM: lokator vantar); í tali er þetta WAV-skrá, sem er valin þar.

### Athugaðu skilaboðin

Í hvert sinn sem þú byrjar nýja keppni opnast, á eftir grunngögnunum, **Controlla i messaggi** (Athugaðu skilaboðin). Þar er flipi fyrir hvern sendingarhátt keppninnar: vinstra megin hvernig hver skilaboð eru skrifuð, hægra megin hvernig þau fara í loftið, með kallmerki sem dæmi. Hér er ekkert sent.

- Vandamál eru merkt með ⚠: CQ tómt eða án kallmerkisins þíns, skiptiupplýsingar tómar eða vantar, óþekkt skipun í slaufusvigum, WAV-skrá sem er ekki lengur til.
- Í CW og RTTY leiðréttir þú textann þar; í tali spilar **▶** skrána, án PTT.
- Í keppnum með lokator er síðasta línan, **ESM**, skilaboðin «LOC?».
- **Vanno bene, comincia** (Þetta er í lagi, byrja) (líka Enter) vistar; **Tutte le macro…** (Allir fjölvar…) opnar allan gluggann; **Chiudi senza cambiare** (Loka án þess að breyta) skilur allt eftir eins og það var.

### Breytur

| Breyta | Verður |
|---|---|
| `*` eða `{MYCALL}` | kallmerkið þitt |
| `!` eða `{CALL}` | kallmerkið í reitnum |
| `#` eða `{NR}` | raðnúmerið sem á að senda (3 tölustafir) |
| `{EXCH}` | skiptiupplýsingarnar sem á að senda samkvæmt keppninni; RST-skýrslan er sú sem stendur í reitnum **RST tx** |
| `{LOC}` | lokatorinn þinn |
| `{WIPE}` | sendir ekki: hreinsar innsláttarlínuna |
| `{SPOT}` | sendir ekki: sendir spot kallmerkisins í reitnum á núverandi tíðni til cluster |
| `{LOG}` | skráir QSO eftir skilaboðin, í CW, RTTY og tali. Ef skiptiupplýsingar vantar er ekkert sent og varað við; ef kallmerkisreiturinn er tómur eru aðeins skilaboðin send |
| `<` og `>` (aðeins CW) | hraði +2 eða −2 WPM frá þeim stað; í lok skilaboðanna fer hann aftur í þann sem valinn var með PgUp / PgDn, jafnvel þótt þú hafir breytt honum á meðan |
| `{CR}` (aðeins RTTY) | ný lína á þeim stað |

Í CW verður 599 alltaf 5NN; í raðnúmerinu eru núll og níur stytt samkvæmt **Numeri tagliati in CW** (Styttar tölur í CW, kafli 15). Svæði og aðrir reitir eru alltaf í tölustöfum: í CQ WW er sent «5NN 15», líka þegar raðnúmer QSO-sins er sama tala og svæðið. Í ARRL DX utan W/VE er aflið sent nákvæmlega eins og þú skrifar það í *Potenza (W)* (Afl (W)) í gögnum stöðvarinnar («5NN 100», «5NN 1000»): ekkert sjálfvirkt 1K eða KW og engar styttar tölur; ef þú vilt frekar «KW» eða «1TT» skaltu skrifa þau í fjölvana.

Sjálfgefnu fjölvarnir eru ekki með `{LOG}`: til að nota það skaltu skrifa það aftast í kveðjuskilaboðin, til dæmis F3 = `TU * {LOG}`. Þegar ESM er kveikt er QSO samt aðeins skráð einu sinni.

### Sjálfvirk ný lína í RTTY

Í RTTY-hluta fjölvagluggans er **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Sjálfvirk ný lína — Ný lína á undan og eftir hverjum RTTY-fjölva (mælt með)), sjálfgefið kveikt. Hver fjölvi byrjar á nýrri línu og endar á línuskiptum, eins og í MMTTY og í keppnisforritum: sá sem tekur á móti sér hverja sendingu í eigin línu. Ef slökkt er á þessu er aðeins textinn sendur og bil á eftir.

### Að flytja inn fjölva úr N1MM

**File › Importa › Macro N1MM (.mc)…** (Skrá › Flytja inn › N1MM-fjölvar (.mc)…) les eina eða fleiri `.mc`-skrár. Notaðir eru hnapparnir F1–F12 úr báðum hlutunum, RUN og S&P; S&P-hnappar sem eru eins og RUN-hnapparnir eru ekki afritaðir. Hópurinn ræðst svona: skrá með WAV eða með «SSB» í heitinu → talskilaboð; «Digi» eða «RTTY» í heitinu, eða `{TX}` í textanum → RTTY; annars CW. Breytum N1MM er breytt (`{SENTRST}` → 599, `#` → `{NR}`); þær sem YA-CONTEST þekkir ekki eru fjarlægðar.

## 7. CW

### Sending

Keyerinn er valinn í **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Stillingar › Stöð, keyer og hljóð › CW-lyklun):

| Val | Hvernig er sent |
|---|---|
| none | enginn keyer |
| winkeyer | WinKeyer á völdu tengi; hraði, þyngd og PTT-tímar (tíðnisviðsins sem er í notkun) koma frá YA-CONTEST |
| dtr / rts | DTR- eða RTS-lína raðtengis (einnig sama tengi og CAT, með innri brúnni) |
| audio | CW-tónn inn á hljóðinngang stöðvarinnar, sem helst í USB/AM/FM; skilaboð sem ýtt er á hver á eftir öðrum fara í biðröð |
| cat | stöðin býr til CW um CAT, ef Hamlib leyfir það |

Með DTR/RTS er ekki notað sérstakt PTT ef PTT notar sömu línu og keyerinn.

**Hraði.** PgUp / PgDn: ±2 WPM, strax einnig á keyernum (frá 10 til 60 WPM). Hraðinn er vistaður. Í fjölvunum breyta `<` og `>` honum fyrir hluta; ef þú ýtir á PgUp eða PgDn meðan á þeim hluta stendur helst munurinn.

**CW um CAT.** Hraði YA-CONTEST fer líka til keyers stöðvarinnar, ef hún tekur við skipuninni; annars gildir hraðinn sem stilltur er á stöðinni. **Yaesu**-stöðvar (t.d. FTDX10, FT-891) senda aðeins heil orð: það sem þú skrifar á CW-lyklaborðið fer við bilið eða eftir stutt hlé, og hvert orð bíður þar til því fyrra lýkur. Icom, Kenwood og Elecraft taka líka einn staf í einu. **CW-lyklaborð um CAT** (Stillingar › Stöð, keyer og hljóð) velur: sjálfvirkt, staf fyrir staf, heil orð. Ef eitthvað virkar ekki skaltu kveikja á **Ítarleg skráning**: skráin `dettaglio.log` í greiningarmöppunni segir hvað var sent, hvenær og með hvaða villu.

**Þyngd.** **Peso del CW** (CW-þyngd): 50 = venjulegt (strik = 3 punktar), hærra = þyngri tákn, frá 25 til 75. Gildir fyrir DTR/RTS, WinKeyer og audio.

**Esc** stöðvar sendinguna strax, hvar sem fókusinn er.

Sendur texti birtist í rauðu í spjaldinu **Testo ricevuto** (Móttekinn texti), í nýrri línu, **tákn fyrir tákn á meðan hann er sendur** (með WinKeyer og með keyer á DTR/RTS; með CW um CAT allt í byrjun), þegar spjaldið er sýnilegt (CW með kveikt á afkóðaranum). Ef þú truflar með **Esc** sérðu hversu langt hann komst.

### CW-lyklaborð (Ctrl+K eða Alt+K)

Aðeins í CW. **Ctrl+K** eða **Alt+K** opnar litla gluggann **Tastiera CW** (CW-lyklaborð):

- þegar hann opnast er PTT sett inn (eftir athugun fyrir marga stjórnendur og magnara);
- hvert tákn sem þú skrifar er sent strax (með CW um CAT á Yaesu hvert orð); eyðing tekur ekki til baka það sem þegar hefur verið sent;
- **Enter**, eða aftur **Ctrl+K** / **Alt+K**, lokar glugganum eftir síðasta táknið í biðröðinni og sleppir PTT;
- **Esc** stöðvar sendinguna strax og lokar, líka á meðan beðið er eftir síðasta orðinu;
- sendur texti birtist í rauðu í Testo ricevuto á meðan hann er sendur.

Í RTTY færa **Ctrl+K** / **Alt+K** hins vegar bendilinn í spjaldið fyrir frjálsan texta (sjá kaflann um RTTY).

Það þarf stilltan CW-keyer; í öðrum sendingarhætti segir forritið «Tastiera CW: passa prima in CW» (CW-lyklaborð: skiptu fyrst í CW).

### Móttaka: afkóðari og fossrit

Þegar kveikt er á **Decodificatore CW** (CW-afkóðari) (sjálfgefið) sýnir spjaldið **Testo ricevuto** í CW textann sem afkóðaður er úr hljóðinngangi stöðvarinnar, með **lárétta fossritinu** fyrir ofan. Afkóðarinn kemur úr CWKey eftir IZ0JNY.

- Afkóðarinn læsist á merkið innan CW-síunnar sem lesin er úr stöðinni (ef stöðin gefur hana ekki upp gildir breiddin sem skráð er í **Filtro CW della radio** (CW-sía stöðvarinnar), sjálfgefið 500 Hz) í kringum **Pitch CW** (CW-tónhæð, sjálfgefið 600 Hz) og fylgir því.
- **DeepCW** (tauganet eftir e04, flutt af IZ0JNY) nemur veik merki og merki með QSB mun betur, með um 2 sekúndna töf á textanum; hraði og læsing koma áfram frá hefðbundna afkóðaranum. Það er ekki í pakkanum fyrir Windows 7.
- Stöðulína spjaldsins sýnir hraða (með «~» þar til hann er læstur), afkóðaða tíðni, tónhæð, SNR og hvort DeepCW er virkt.

**CW-fossritið.** Tíminn líður frá vinstri til hægri (nútíminn hægra megin), tíðnin er lóðrétt. Band afkóðaða merkisins er auðkennt og fyrir neðan birtast afkóðuðu stafirnir, í takt við táknin.

| Mús | Áhrif |
|---|---|
| smellur á slóð | með stöðina tengda færist stöðin á merkið, sem lendir á pitch (núllsláttur); án stöðvar færist afkóðarinn á þá tíðni |
| hægri smellur á slóð | split: senditíðnin fer á merkið sem smellt var á, móttakan helst þar sem hún er; hægri smellur á pitch-línuna = split af |
| skrunhjól | sýnilegar sekúndur (frá 3 til 20): færri sekúndur = rennur hraðar og táknin eru breiðari |
| Ctrl + skrunhjól | styrkur |
| Shift + skrunhjól | hvítt fyrir sterk merki: við 0 stöðvast kvarðinn við grænt |

Fellivalmyndin í titli spjaldsins velur sýnilegar sekúndur: 3, 5, 8, 10, 15, 20 s (sjálfgefið 10); valið helst.

Afkóðaði textinn sýnir ekki tíma; með UTC-tímum er hann vistaður í skránni `log/decodifica_AAAAMMGG.txt`.

**Kallmerki úr afkóðaranum.** Forritið les afkóðaða textann og dregur kallmerkið út jafnvel þegar það kemur «klesst saman», eins og gerist með raunveruleg merki: í «CQCQW3RJ W3R J W3RJ» losar það CQ sem límt er framan á, skeytir saman sundruðu bútunum («W3R J» → W3RJ) og heldur þeirri mynd sem oftast er endurtekin. Kallmerki gildir ef það hefur komið tvisvar eða á eftir CQ, TEST, DE eða QRZ; MASTER.SCP, call history og dagbókin staðfesta það (kallmerki sem gagnagrunnarnir þekkja ekki þarf bæði að vera endurtekið og koma á eftir CQ). Þegar það er greint verður kallmerkið **grænt** í mótteknum texta (smellur á «CQCQW3RJ» setur W3RJ í reitinn), undir reitnum og efst í check partial birtist **«Dal decodificatore: W3RJ (CQ)»** (Úr afkóðaranum) (smellur = í reitinn) og í band map verður til **SKM**-spot á tíðni þess. Í **S&P** fer kallmerkið sjálfkrafa í kallmerkjareitinn ef hann er tómur (reiturinn **Nominativo dal decodificatore** (Kallmerki úr afkóðaranum), sjálfgefið á; aldrei fyrir tvítekningu); í **RUN** er ekki snert við reitnum: einn smellur nægir. Eftir QSY um meira en 150 Hz byrjar það upp á nýtt.

**Hljóðskimmer (hleypisvið viðtækisins).** Þegar reiturinn er á (sjálfgefið) fer sama hljóð stöðvarinnar líka í skimmer sem afkóðar **öll CW-merki innan síunnar samtímis** (frá 200 til 3200 Hz tóni, allt að 8 merki, sterkustu fyrst, jafnvel með aðeins 70 Hz millibili), ekki aðeins það sem er á pitch. Kallmerki sem kalla **CQ eða TEST** (t.d. «CQ IZ0JNY», «TEST IZ0JNY») eða sem endurtaka sig fara í band map sem **SKM**-spot (ljósblár tígull, «SKM nn wpm»), á raunverulegri tíðni: dial + (tónn − pitch), öfugt í CW-R. Á HF fer sá sem svarar annarri stöð ekki þangað; því er breytt í **Filtri › Skimmer: anche chi è in QSO** (Síur › Skimmer: líka þeir sem eru í QSO) (kafli 11). Til að sjá fleiri borgar sig að nota breiða síu (2,4–3 kHz): sjálfgefna sían í CW er 600 Hz og hana má breikka með Ctrl+Shift+F eða í stillingunum (kafli 10); á meðan sent er hlustar skimmerinn ekki og við hvert QSY byrjar hann aftur. Stöðulína spjaldsins segir hve margar rásir eru opnar og hve mörg spot hann hefur gefið. Hann ræður vel við hrein merki frá um það bil 5 dB yfir suði í 500 Hz (um það bil 10 dB í eigin 31 Hz rás), jafnvel á 38 WPM; með QRM, sterku QSB eða óreglulegri handsendingu getur hann misst stafi eða lesið þá rangt, þess vegna gildir aðeins það sem endurtekur sig eða kemur á eftir CQ/TEST.

**Afkóðun studd af MASTER.SCP og call history.** Þegar reiturinn er á (sjálfgefið; Impostazioni › Radio, keyer e audio (Stillingar › Stöð, keyer og hljóð), gildir fyrir CW og RTTY) eru kallmerki afkóðarans og skimmeranna borin saman við þau sem búist er við að heyra: MASTER.SCP/Master.dta, call history, kallmerki sem þegar eru í dagbókinni og þau í band map (síðustu tvö vega meira). Samanburðurinn tekur mið af dæmigerðum villum sendingarháttarins: í CW punktar og strik sem víxlast, tapast eða bætast við (E↔T, S↔H, H↔5), stök E eða T fremst eða aftast, stafur sem klofnar eða tveir sem renna saman (W → AT), óþekktur stafur «*»; í RTTY tapað skipti bókstafa/tölustafa (DLQABC → DL1ABC) og rangir bitar kóðans; í báðum orð sem límast saman vegna tapaðs bils («DL1ABCTEST»). Mörg eintök af sama kallmerki með ólíkum villum leggjast saman. Reglurnar: lesið kallmerki sem þegar er á lista **er ekki breytt** nema með miklu sterkari rökum; kallmerki með rétt form sem er ekki á neinum lista (**ný stöð**) helst eins og það er, með **«?»**, og er aðeins leiðrétt ef frambjóðandinn er þegar í dagbókinni eða í band map; texti sem er ekki kallmerki («TDL1ABC», «W*WP») er aðeins leiðréttur ef frambjóðandinn er greinilega líklegastur. **Mótteknum texta er aldrei breytt**: í spjaldinu er afkóðaði textinn áfram; tillagan «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» (Úr afkóðaranum: DL1ABC (CQ · lesið TDL1ABC)) sýnir lesna textann við hliðina; **óvíst** kallmerki birtist með **«?»** og daufara, og í S&P fer það aðeins sjálfkrafa í reitinn ef það hefur borist eins mörgum sinnum án leiðréttinga (ný stöð), aldrei ef það er óviss leiðrétting; í band map er óvisst SKM-spot skáletrað með «?» og «forse …» (kannski …, líklegasti valkosturinn), leiðrétt spot sýnir «letto …» (lesið …) í athugasemdinni. Í RTTY eru kallmerki sem kölluð eru á eftir CQ/TEST/DE/QRZ eða endurtekin (líka innan { } orða Repeat Match) auðkennd og lögð til eins og í CW, en reiturinn fyllist ekki sjálfkrafa. Í keppnum sem banna gagnagrunna (t.d. WRTC) eru aðeins notuð kallmerki úr dagbókinni. Mælingar á prófunarbekknum (`YaBench calls`, tilbúið hljóð með raunverulegum kallmerkjum úr MASTER.SCP, eitt af hverjum fimm tekið af listanum sem ný stöð): rétt kallmerki í CW úr 52 í 55 % (58 % með band map), í RTTY með DeepRTTY úr 66 í 68 % (73 % með band map; við −12 dB úr 24 í 34 %, 48 % með band map), engu réttu kallmerki breytt í rangt og engin ný stöð skemmd; nánar í tools/bench/README.md.

## 8. RTTY

### Sending

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Stillingar › Stöð, keyer og hljóð › RTTY-sending):

| Val | Hvernig er sent |
|---|---|
| afsk | hljóðtónar (mark og space) til stöðvarinnar, frá hljóðkortinu, LAN-hljóðinu eða TCI |
| fsk-dtr | FSK á DTR-línu raðtengis |
| fsk-rts | FSK á RTS-línunni |
| fsk-uart | FSK frá raðtengi á 45,45 baud |

**Tono mark** (Mark-tónn, sjálfgefið 2125 Hz; fyrir eldri stöðvar má nota 1275) og **Shift** (sjálfgefið 170 Hz) gilda fyrir AFSK-sendingu og fyrir móttöku. Þeim má líka breyta í RTTY-dálkinum (hér að neðan, «Móttaka»). Hamlib gefur ekki upp mark-tón stöðvarinnar: í FSK skaltu skrifa hér sama gildi og er í valmynd stöðvarinnar.

**FSK á DTR/RTS og sameiginlegt tengi.** FSK-tengið er það sem valið er í **Porta FSK** (FSK-tengi); ef það er tómt, PTT-tengið um línu, annars CW-tengið á DTR/RTS (t.d. tengibúnaður á COM2), annars CAT-tengið. Þannig geta FSK, CW og PTT verið á sama tengi. Ef FSK er valið en línan eða tengið er ekki tiltækt **sendir forritið ekki** og segir frá því: með stöðina í RTTY myndi AFSK-hljóðið aðeins gefa mark.

**Ritardo PTT → RTTY** (Töf PTT → RTTY, sjálfgefið 150 ms): á undan fyrsta tákninu. Í AFSK er mark-tónninn sendur, í FSK helst PTT inni á mark; sá sem tekur á móti læsist og missir ekki fyrstu stafina. Á tíðnisviði með formagnara á mastrinu fer töfin ekki niður fyrir valið lágmark (kafli 10). Í FSK sendir stöðin út um leið og PTT lokast: þar þarf sequencer.

Sendur texti birtist í rauðu í spjaldinu **Testo ricevuto** (Móttekinn texti), í nýrri línu, **á meðan hann er sendur**: í FSK tákn fyrir tákn eins og keyerinn sendir það, í AFSK samkvæmt tímasetningu sendingarinnar (PTT-tafir, mark-tónn, um 165 ms á tákn á 45,45 baud). AFSK-skilaboð sem ýtt er á meðan önnur eru í loftinu bíða þar til röðin kemur að þeim. Með **Esc** stöðvast allt, líka skilaboð í bið, og bergmálið stöðvast þar sem sendingin stöðvaðist. Í skránni `decodifica_AAAAMMGG.txt` er það merkt `[TX]`.

### Frjáls RTTY-texti

Undir móttekna textanum er, aðeins í RTTY, 2–3 lína spjald til að skrifa frjálsan texta, eins og sendigluggi MMTTY (aðeins ein á litlum skjám):

| Hnappur | Hvað hann gerir |
|---|---|
| Enter, eða rauði hnappurinn **TX** á spjaldinu | sendir skrifaða textann (með nýrri línu á undan og eftir, ef hakað er við reitinn í RTTY-fjölvunum) og tæmir spjaldið |
| Shift+Enter | ný lína inni í spjaldinu, án þess að senda |
| Esc | tæmir spjaldið |
| Ctrl+K, Alt+K | færa í RTTY bendilinn í spjaldið |

**Senda á meðan ég skrifa** (valfrjálst, fjölvaglugginn, RTTY-hlutinn): PTT lokast við fyrsta staf og stafirnir fara strax, án þess að beðið sé eftir Enter. **Enter** (eða **TX**) lokar eftir þann síðasta, **Esc** stöðvar allt; eftir 20 sekúndur án innsláttar lýkur sendingunni sjálfkrafa. Eyðing tekur ekki til baka það sem þegar hefur verið sent. Í FSK eru send hvíldartákn þegar þú skrifar ekki, sem halda viðtakandanum læstum; í AFSK fer textinn í hópum og í hléum er enginn tónn.

### Móttaka

Í RTTY sýnir spjaldið **Testo ricevuto** (Móttekinn texti) textann frá IonoTTY-vél OK2ZAW til vinstri og til hægri **dálk** með rófinu og **lóðrétta fossritinu**, **stillikrossinum**, RTTY-stillingunum og hnöppunum fyrir **tíðnistillingu stöðvarinnar** (undir krossinum, eða við hliðina á honum ef spjaldið er lágt). Stöðulínan er í titlinum.

| Stýring | Hvað hún gerir |
|---|---|
| stöðulína | shift, miðja tónaparsins (með AFC-frávikinu), SNR, læst / leitar, öfugt, tónn útilokaður |
| decoder: C (DeepRTTY) / A / B | hvaða afkóðari er sýndur; valið helst milli ræsinga (sjálfgefið C) |
| AFC | afkóðarinn fylgir miðju tónaparsins innan ±60 Hz (slökkt: ±20 Hz). Sjálfgefið kveikt |
| ATC | jafnar tónana tvo: valbundin deyfing (tónn sem hverfur) veldur ekki tapi tákna. Sjálfgefið kveikt |
| { } | Repeat Match kveikt eða slökkt. Sjálfgefið kveikt |
| mark / shift | tónar í Hz: sláðu þá inn og staðfestu með Enter, eða notaðu örvarnar upp/niður og skrunhjólið (±5 Hz). Afkóðarinn, fossritið, krossinn og sía stöðvarinnar fylgja þeim |
| sía (t.d. 250 Hz) | breiddin sem lesin er úr stöðinni; smellur = þröng / breið |
| Altre… (Fleira…) | opnar Impostazioni › Radio, keyer e audio (Stillingar › Stöð, keyer og hljóð) |

AFC, ATC, { }, mark og shift gilda strax og eru vistuð.

**Stillikross.** Eins og XY scope í MMTTY: mark teiknar lárétta sporöskju (M), space lóðrétta (S). Þegar rétt er stillt eru báðar sporöskjurnar beinar og mynda kross; ef þær halla og styttast er merkið ekki rétt stillt; ef önnur hverfur er shift annað eða þann tón vantar. Krossinn notar stilltu tónana, ekki þá sem AFC eltir, og því sést hve miklu munar.

**Tíðnistilling stöðvarinnar.** Fyrir þá sem fjarstýra stöðinni og hafa ekki stillihnappinn fyrir framan sig: **−** og **+** færa stöðina um 1 kHz, 100 Hz eða 10 Hz (halda áfram ef þeim er haldið niðri), músarhjólið yfir spjaldinu um 10 Hz (með Shift 100 Hz); RIT-línan færir aðeins móttökuna um 10 Hz og smellur á «RIT» núllstillir það. **Centra** (Miðja) færir stöðina þar til RTTY-merkið sem fylgst er með lendir á stilltu tónunum. Í öllum sendingarháttum virkar músarhjólið líka á tíðnina efst: tölustafurinn undir músinni breytist. Stöðin færist ekki meðan á sendingu stendur. Ef spjaldið er of lítið birtast hnapparnir ekki og þá er músarhjólið á tíðninni eftir.

### Afkóðararnir þrír

| Afkóðari | Hvað hann er |
|---|---|
| A | IonoTTY-afkóðari með tónasíunni **raised cosine** (−6 dB = baud), eins og 2Tone |
| B | IonoTTY-afkóðari með hlaupandi summu, ATC og Bayes-tímasetningu; þolir betur flökt og deyfingu |
| C | **DeepRTTY**, tauganet eftir e04: langbestur á 45,45 Bd og 170 Hz |

Afkóðari C virkar aðeins á 45,45 Bd með 170 Hz shift. Ef hann keyrir ekki (annað shift) eða ef tónn er útilokaður er A sýndur þegar C er valinn. Ef MASTER.SCP er til notar afkóðari C hana til að leiðrétta kallmerki. Á tölvum án AVX2 og með 1–2 örgjörva vinnur afkóðari C í léttum ham (textinn um 4 s á eftir).

Mælingar á prófunarbekk (desember 2026, villur í táknum): með hvítu suði gerir C engar villur niður í −6 dB og 2 % villur við −9 dB, á meðan A og B tapa 4–14 % jafnvel með sterku merki. Eina tilvikið þar sem A slær C út er CW-merki 60 Hz við hlið merkisins. Raised cosine lækkar meðalvillu A úr 16,1 í 15,4 %; hjá B versnar hún, þess vegna er það aðeins í A.

### RTTY-fossritið

Tíðni lárétt. Efst rófið (10 dB á hvert bil), fyrir neðan fossritið með nýjustu línuna efst. Appelsínugulu línurnar eru mark (heil) og space (brotin), með bandi upp á ±0,8 baud; grænu þríhyrningarnir sýna hvar AFC fylgir merkinu í raun (þegar það er læst og SNR er minnst 6 dB). Undir músinni sýna tvær brotnar línur hvar mark og space lenda við smell, og tíðnina í Hz. Neðst til hægri: AFC, SNR, REV ef merkið er öfugt, breidd.

**Breidd.** Með hljóðkorti eða LAN-hljóði er glugginn **600 Hz í kringum tónaparið** (skrunhjól: 600, 500, 350 Hz): stöðin hefur þegar síað, RTTY-síurnar eru þröngar. Í dag nýtist SDR-tækið í RTTY aðeins skimmernum (kafli 10), ekki þessu fossriti.

| Mús | Áhrif |
|---|---|
| smellur mitt á milli slóðanna tveggja | stilling: mark og space færast í kringum smellta punktinn |
| smellur á tón (mark eða space) | **útilokar** hann (þöggun eins og í 2Tone), gagnlegt við QRM á einum tóni: afkóðað er á hinum |
| smellur aftur á útilokaða tóninn, eða í miðju tónaparsins | tónninn er tekinn aftur í notkun: aftur á báðum |
| hægri smellur | HAM-tónar: aftur í mark og shift úr stillingunum |
| skrunhjól | breidd (upp = þrengri) |
| Ctrl + skrunhjól | birtustig |
| Shift + skrunhjól | birtuskil |

Breidd, birtustig og birtuskil eru vistuð. Útilokaði tónninn birtist gráleitur með «✕» á merkinu; þöggunin gildir fyrir afkóðara A og B.

### Repeat Match

Hugmynd úr 2Tone (G3YYD). Í keppni eru kallmerki og skiptiupplýsingar endurtekin («IC8TEM IC8TEM», «599 123 123»). Þegar orð kemur aftur eru eintökin sameinuð: með A og B **bita fyrir bita** (LLR bitanna), með C **tákn fyrir tákn** (öryggi tauganetsins). Sameinaða orðið birtist **innan { }**, í ljósbláu, aftan við sýnda orðið, ef það er frábrugðið þeim sem bárust rétt á undan. Orð með minnst 3 táknum gilda, leitað meðal síðustu 12.

### Smellanlegur texti, tölustafir og bókstafir

| Mús á textanum | Áhrif |
|---|---|
| smellur á orð | í kallmerkjareitinn |
| Ctrl + smellur á kallmerki | í bið: unnið eftir yfirstandandi QSO (sjá neðar) |
| Shift + smellur | öll skipti línunnar (sjá hér að neðan); ef engin skipti eru í línunni, orðið í skiptareit |
| smellur á tölu, á 6 tákna lokator, eða á orð sem er aðeins úr bókstöfunum Q…P; þegar kallmerkið er þegar skrifað, líka á skammstöfun án tölustafa (KR, MA) | öll skipti línunnar, eins og Shift + smellur |
| draga | velur; smellurinn notar valið |
| hægri smellur á orð | bókstafir ↔ tölustafir (t.d. «TOO» → «599», «QPQ» → «101»); aftur: aftur eins og móttekið |

Orð sem breytt er með hægri smelli birtast í appelsínugulu.

**Að hreinsa textann.** Í CW opnar **hægri smellur** á móttekna textann, og í RTTY hægri smellur fjarri orðunum, valmyndina **Hreinsa textann**.

**Kallmerki í bið.** Á meðan þú vinnur eina stöð setur **Ctrl + smellur** á kallmerki annarrar hana í bið; í RTTY er línan fyrir ofan frjálsa textann. Hvernig þetta virkar stendur í kafla 5, «Kallmerki í bið (Alt+A)».

**Skipti allrar línunnar.** Smellur á skiptin fyllir alla reiti í einu og tekur endurtekin gildi aðeins einu sinni: «599 123 123» → 599 og 123; «599 KR KR» → 599 og KR; «599 05 MA 05 MA» → 599, 05 og MA. Kallmerkjum, TU, DE, BK og öðrum þjónustuorðum er sleppt. Ef endurtekningarnar passa ekki saman («599 123 128») fer líklegasta gildið í reitinn (það sem er á listanum, síðan það sem oftast er endurtekið, síðan það sem er næst raðnúmerinu sem þegar barst frá sömu stöð) og undir reitunum birtist **«scambio incerto: Nr 123/128 — controlla»** (óviss skipti: Nr 123/128 — athugaðu), þar til þú breytir reitunum. Gildir í öllum RTTY-keppnum og í öðrum stafrænum sendingarháttum.

**Tapaðir tölustafir (FIGS tapað).** Í RTTY getur tala borist sem bókstafir: tíu bókstafirnir í efstu röðinni (Q W E R T Y U I O P) eru tölustafirnir 1…0. Gildi sem sent er í tölureit (RST, raðnúmer, svæði…) er breytt sjálfkrafa, en aðeins ef niðurstaðan er trúverðug fyrir þann reit (RST 5x9, CQ-svæði 1–40…). Í bókstafareitum og í kallmerkinu breytist ekkert. Gildið fer í fyrsta tóma skiptareitinn (eða með 599/59), og hoppað er yfir RST.

### QTC í WAE í RTTY

Þegar QTC-lota er opin (Ctrl+Z) í móttöku fylla línur mótteknu textans sjálfar út töfluna, hvort sem er með bilum (`0000 IC8TEM 999`), bandstrikum (`0000-IC8TEM-999`) eða skástrikum; hausinn `QTC 43/8` fyllir út röðina.

Lítið **tauganet** sem keyrir á tölvunni, án internets, leitar að línunum: það þekkir tíma, kallmerki og númer jafnvel þótt stafur sé skemmdur eða annar texti sé í kring. Línur sem það er visst um verða grænar, hinar **gular**: líttu á textann og staðfestu svo með **OK** eða biddu um **AGN**. Ef sama línan kemur tvisvar og er ekki eins helst hún gul þar til bæði eintökin stemma.

> ⚠ Varúð: Þegar mikið er um móttökuvillur getur jafnvel græn lína verið röng: það sést ekki á textanum ef stafur hefur breyst í annan mögulegan (DL5JS → DL6JS). Í vafa skaltu biðja um AGN. Netið er þjálfað á RTTY-texta sem búinn var til í tölvu, ekki á upptökum úr loftinu.

## 9. SSB, talskilaboð og QTC

### Talskilaboð eins og í WavPTT

Í SSB, FM og AM spilar hver hnappur F1–F12 eina WAV-skrá, með PTT inni. Hnappur sem ýtt er á meðan sent er fer **í biðröð**: 50 ms hlé og PTT helst inni. **Esc** truflar og tæmir biðröðina.

Í **Impostazioni › Macro e messaggi vocali…** (Stillingar › Fjölvar og talskilaboð…), hlutanum Fonia (Tal):

| Reitur | Hvað hann gerir |
|---|---|
| Volume (Hljóðstyrkur) | lógaritmískur: 0 = þögn, 1 ≈ skráin eins og hún er (sjálfgefið), 50 ≈ ×32, 100 = ×1000; toppar yfir hámarki eru takmarkaðir |
| Filtro (Sía) | engin, 300–2700 Hz (sjálfgefið), 500–2400 Hz, 500–2100 Hz: Butterworth-bandhleypisía af 4. gráðu, á eftir þjöppunni |
| Compressore (Þjappa) | Spento (Slökkt), 3 (sjálfgefið) … 13 dB: 2:1, sterkustu topparnir lækka um þau dB, síðan jafnmörg dB endurheimt mögnun |
| Ritardo PTT → voce (ms) (Töf PTT → tal) | bið milli þess að PTT er sett inn og upphafs skilaboðanna, 0–300 (sjálfgefið 100) |

Fyrir hvern hnapp ein lína **SSB F1…F12**:

| Atriði | Hvað það gerir |
|---|---|
| Etichetta (Merki) | textinn á hnappnum |
| Testo (Texti) | áminning um hvað skilaboðin segja |
| File WAV (WAV-skrá) | skráin; með **…** velur þú hana og hún er afrituð í möppuna `WAV` í prófílnum |
| ▶ | prufuhlustun á sjálfgefnu hljóðkorti, án PTT, með völdum hljóðstyrk, síu og þjöppu |
| ■ | stöðvar hlustunina |
| composta (samsett) | á eftir skránni er kallmerkið sagt staf fyrir staf |
| skrá | lykillinn skráir líka QSO, eins og `{LOG}`; gildir líka án WAV-skrár, ef þú segir kveðjuna sjálf/ur |

**Samsett tal.** Í möppuna `voce` í prófílnum (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**, Stillingar › Fjölvar og talskilaboð… › Samsett tal › Opna möppuna) setur þú eina upptöku fyrir hvern bókstaf og tölustaf: `a.wav` … `z.wav`, `0.wav` … `9.wav`, og `stroke.wav` fyrir skástrikið «/». Skilaboð merkt «composta» segja kallmerkið í reitnum með þessum upptökum.

> ℹ Athugasemd: Á Linux og macOS gera skráarheiti greinarmun á hástöfum og lágstöfum: notaðu lágstafi (`a.wav`).

**TCI.** Með **Audio e PTT via TCI** (Hljóð og PTT um TCI, kafli 10) fara skilaboðin til SunSDR/ExpertSDR-stöðvarinnar um TCI, PTT meðtalið, í stað þess að fara frá hljóðkortinu.

F-hnappurinn sýnir neðst til hægri `▶ Fn merki` á meðan sent er. Ef skrána vantar segir forritið frá því.

### QSO-upptökutæki

Í **Stillingar › Stöð, keyer og hljóð… › Hljóð** vistar **QSO-upptökutæki** hljóðbút fyrir hvert QSO: sjálfgefið frá 10 sekúndum fyrir til 15 sekúndum eftir skráningu. Slökkt er á því þar til þú kveikir. Það tekur hljóðið af innganginum sem valinn er í sama hluta, eða af netinu fyrir netstöðvar.

WAV-skrárnar eru í möppu við hlið dagbókarinnar, um 0,4 MB á hvert QSO. Umfram hámarksplássið (sjálfgefið 2 GB á dagbók) er þeim elstu eytt. Til að hlusta aftur: Ctrl+hægri smellur á QSO-ið í dagbókinni, **▶ Hlusta aftur á þetta QSO**. Afspilunin fer í heyrnartól tölvunnar, aldrei í stöðina, og stöðvast ef þú sendir; ef hún fer ekki af stað skaltu velja **Uscita per l'ascolto** (Útgangur til hlustunar) (hér fyrir neðan).

### Afspilun síðustu 30 sekúndna

Náðir þú ekki kallmerkinu eða númerinu? Þegar kveikt er á **Riascolto degli ultimi 30 secondi** (Afspilun síðustu 30 sekúndna) í **Impostazioni › Radio, keyer e audio… › Audio** (Stillingar › Stöð, keyer og hljóð… › Hljóð) (sjálfgefið slökkt) spilar **Alt+Y** aftur það sem þú varst að taka á móti; sé ýtt aftur hættir það. **Alt+Shift+Y** vistar það í skrá. Hið sama gerir merkið **↺ 30 s** í stikunni neðst: smellur til að hlusta aftur, hægri smellur til að vista.

- Hljóðið er aðeins í minni þar til þú vistar það. Skrárnar, `ascolto_…wav` með dagsetningu, tíma, kallmerki, tíðnisviði og sendingarhætti, fara í hljóðmöppuna við hlið dagbókarinnar og er ekki eytt sjálfkrafa.
- Þínar eigin sendingar eru ekki með. Ef þú sendir stöðvast afspilunin.
- Hún heyrist úr **Uscita per l'ascolto** (Útgangi til hlustunar), þ.e. úr heyrnartólum tölvunnar: veldu hann í sama hluta, **Audio** (Hljóð). Afspilunin fer ekki af stað ef þessi útgangur og **Uscita (verso la radio)** (Útgangur (í stöðina)) eru báðir á «sjálfgefið», ef þeir eru sama kortið eða bera sama heiti, eða ef valda kortið er ekki lengur til. Skilaboðin «Afspilun stöðvuð: …» segja ástæðuna. Þetta gildir líka fyrir hljóðrituð QSO.
- Með 12 kHz IF berst ekkert hljóð úr kortinu til að hlusta aftur á.

### Suðdeyfing við móttöku (RNNoise)

> **MIKILVÆGT — hlustað er úr tölvunni, ekki úr stöðinni.** Hreinsaða hljóðið kemur **aðeins úr heyrnartólum eða hátölurum sem tengd eru tölvunni** (útgangurinn sem valinn er í **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Stillingar › Stöð, keyer og hljóð › Hljóð › Útgangur til hlustunar)). Hátalari og heyrnartólatengi **stöðvarinnar** gefa áfram upprunalega hljóðið, með öllu suðinu: forritið getur ekki breytt því. Lækkaðu í stöðinni (eða færðu heyrnartólin í tölvuna), annars heyrir þú bæði hljóðin saman, hliðruð um nokkra tugi millisekúndna. Í fyrsta sinn sem kveikt er minnir forritið á þetta með viðvörun.

Í SSB, AM og FM getur forritið hreinsað móttökuhljóðið með **RNNoise**, litlu tauganeti sem fjarlægir suð úr tali (Xiph.Org, BSD-leyfi). Þetta er tilraunaeiginleiki, **sjálfgefið slökkt**.

Leiðin er: hljóð stöðvarinnar (sami **Ingresso (dalla radio)** (Inngangur (frá stöðinni)) og afkóðararnir nota, eða nethljóð stöðvarinnar með **Audio dalla rete** (Hljóð af netinu)) → 48 kHz → RNNoise í 10 ms bútum → blöndun við upprunalega hljóðið → **Uscita per l'ascolto** (Útgangur til hlustunar) tölvunnar.

| Reitur (Impostazioni › Radio, keyer e audio › Audio) | Sjálfgefið | Hvað hann gerir |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Suðdeyfing í SSB (tauganet RNNoise)) | slökkt | kveikir á hreinsaðri hlustun í heyrnartólum tölvunnar |
| Uscita per l'ascolto (cuffie del PC) (Útgangur til hlustunar (heyrnartól tölvunnar)) | sjálfgefinn | hljóðkort eða heyrnartól tölvunnar; **ekki** hljóðkortið sem tengt er stöðinni (það er til sendingar). Fyrir afspilun þarf að velja hann, ekki skilja hann eftir á sjálfgefnu |
| Miscela (% di audio ripulito) (Blöndun (% hreinsaðs hljóðs)) | 70 | 100 = aðeins hreinsað hljóð; 70 = 70 % hreinsað og 30 % upprunalegt; 0 = aðeins upprunalegt |
| Riserva audio (ms) (Hljóðforði (ms)) | 30 | bil milli inngangs og útgangs: hærra = færri göt en meiri töf (með nethljóði stöðvarinnar minnst 60) |

**Ctrl+Shift+N** (eða smellur á `NR` í neðri slánni, eða **Visualizza › Riduzione del rumore in SSB** (Skoða › Suðdeyfing í SSB)) kveikir og slekkur á henni.

**Aðeins í tali.** Í CW, RTTY og stafrænum sendingarháttum fer hljóðið **óbreytt** í gegn: netið heldur að fastir tónar séu suð og fjarlægir þá (í prófunum frá 0 til −50 dB eftir styrk, þ.e. ófyrirsjáanlega). Heyrnartól tölvunnar halda samt áfram að hljóma.

> ℹ Athugasemd: Inngangskortið er líka opið fyrir CW- og RTTY-afkóðarana: Windows og macOS leyfa það alltaf; á Linux þarf PulseAudio eða PipeWire (eða ALSA-tækið «default» með dsnoop), annars getur annað þeirra ekki opnað það og forritið lætur vita.

**Við hverju má búast** (mælingar með tilbúnu tali síuðu 300–2700 Hz og suði á sama bandi):

| Merki/suð | Blöndun 70 % | Blöndun 100 % |
|---|---|---|
| 20 dB | suð milli orða −9 dB, tal óbreytt | suð −16 dB, tal óbreytt, nokkrir gallar |
| 10 dB | suð −10 dB, tal −2 dB, skiljanleiki óbreyttur | suð −26 dB, tal −2 dB, skiljanleiki aðeins minni |
| 5 dB | suð −10 dB, tal −4 dB | tal −6 dB: hlutar orða tapast |
| 0 dB | enginn ávinningur | fjarlægir líka talið (−14 dB) |

Í reynd: með **sterkum og miðlungs** merkjum er hlustunin mun þægilegri (suðið milli orða hverfur); með merkjum **á mörkunum** skaltu lækka blöndunina eða slökkva, því netið getur líka fjarlægt veikt tal. Þess vegna er sjálfgefin blöndun 70 %.

**Töf og CPU.** Um 60–70 ms frá inngangi að heyrnartólum (10 ms hljóðkort, 20 ms netið, forðinn, 10 ms útgangur). RNNoise notar um 1–2 % af einum kjarna (0,12 ms fyrir hverjar 10 ms af hljóði á 2,3 GHz Xeon) og minna en 1 MB af minni. Í neðri slánni sýnir `NR 1,2 %` notað CPU; þegar músin er yfir sjást töf, toppur, líkur á tali og göt í hljóðinu (líka í greiningarskránni ef villa kemur upp).

**Af hverju líkanið frá 2018.** Nýjasta líkan RNNoise (2025) fjarlægir SSB-tal þegar bassinn undir 250–300 Hz er skorinn af, eins og hver SSB-sía gerir (−20 dB líka á hreinu tali); líkanið frá 2018 (RNNoise 0.1.1) lætur það óskert. Nánar í `native/rnnoise/README.md`.

### QTC (WAE)

Í WAE-keppnum er **QTC-lotan** opnuð með **Ctrl+Z**; meðan hún er lokuð sést spjald hennar ekki. Hvert Ctrl+Z færir í næstu stöðu: **móttaka**, **sending**, lokuð. Áttum sem reglurnar leyfa ekki er sleppt: í CW og SSB hefur Evrópubúi aðeins móttöku, en sá sem er utan Evrópu aðeins sendingu. Með músinni má nota hnappana tvo við hlið reitanna, **Ricevi QTC** (Taka á móti QTC) og **Trasmetti QTC** (Senda QTC), aðeins í WAE-keppnum; sá virki er grænn og annar smellur lokar.

Stöðin sem þú tekur á móti frá, eða sendir til, er sú sem er í reitnum **Nominativo** (Kallmerki) neðst til vinstri.

**Röðin.** `QTC 43/8` þýðir: röð númer 43, með 8 QTC. Fyrri talan telur raðirnar frá 1 og upp úr og sendandinn gefur hana; hún kemur raðnúmerum QSO ekkert við. Í sendingu setur forritið hana inn, í móttöku skrifar þú hana (eða forritið les hana úr RTTY-textanum).

**Litirnir.** Hver reitur er rauður ef gögnin vantar, gulur ef þau stemma ekki eða þarf að athuga þau og **grænn þegar gögnin eru trúverðug**: tími milli 0000 og 2359, trúverðugt kallmerki, númer með 1 til 4 tölustöfum. Grænt þýðir «skrifað á mögulegan hátt», ekki «rétt móttekið»: 5 sem heyrðist sem 6 helst grænt. Í móttöku helst kallmerki sem er hvorki í MASTER.SCP né í dagbókinni gult; ef það er rétt vistast línan samt.

**Móttaka**

| Hnappur | Hvað hann gerir |
|---|---|
| Pronto (Tilbúinn) | segir að þú getir tekið á móti (`QRV`) |
| Intest. AGN (Haus AGN) | biður aftur um hausinn, þ.e. númer raðarinnar og fjölda QTC |
| AGN 1 … AGN 10 | biður aftur um þá línu; þegar hún kemur aftur tekur hún sæti þeirrar fyrri |
| AGN mancanti (AGN sem vantar) | biður í einu um allar línur sem vantar eða eru gular; með númerunum til vinstri velur þú sjálfur hverjar |
| Tutto AGN (Allt AGN) | biður aftur um alla röðina |
| Roger | staðfestir móttöku línunnar; í CW og SSB fer það sjálfkrafa þegar ýtt er á Enter á númerinu |
| OK | í RTTY: gula línan er í lagi eins og hún er |
| Salva (Vista) | setur QTC í dagbókina og lokar |

Í **CW** og **SSB** skrifar þú lesnu línuna og ýtir á **Enter** á númerinu: roger er sent (í CW aðeins `R`) og bendillinn fer í næstu línu. Í SSB er roger sagt munnlega, eða WAV-skrá sem valin er með hægrismelli á hnappinn segir það. Í **RTTY** fyllast línurnar sjálfar út úr mótteknum texta (sjá RTTY-kaflann).

**Sending.** Þegar opnað er eru línurnar þegar tilbúnar, með elstu QSO sem ekki hafa enn verið send áfram: í mesta lagi 10 á stöð, aldrei QSO stöðvarinnar sjálfrar. QSO sem þegar hefur verið sent sem QTC er ekki sent aftur, jafnvel þótt þú leiðréttir síðar kallmerki þess, tíma eða númer; í dagbókum sem gerðar voru með gömlum útgáfum og í innfluttum dagbókum getur leiðrétting sett það aftur meðal þeirra sem á að senda: athugaðu það þar.

| Hnappur | Hvað hann gerir |
|---|---|
| Pronto? (Tilbúinn?) | spyr hvort hin stöðin sé tilbúin (`QRV QTC?`, í RTTY `R U QRV BK`) |
| Manda intest. (Senda haus) | sendir hausinn eða endurtekur hann |
| Manda 1 … Manda 10 (Senda 1 … Senda 10) | sendir þá línu eða endurtekur hana; ✓ = þegar send |
| Manda tutto (Senda allt) | aðeins RTTY: haus, allar línurnar og beiðni um staðfestingu |
| Manda scelte (Senda valdar) | endurtekur línurnar sem valdar eru með númerunum til vinstri |
| Prepara dal log (Undirbúa úr dagbók) | setur röðina saman upp á nýtt |
| Salva (Vista) | setur QTC í dagbókina |

Í CW og SSB er farið eina línu í einu: Enter sendir línuna og fer í þá næstu, þú bíður eftir roger. Í SSB lest þú upphátt; ef þú átt WAV-skrár með bókstöfum og tölustöfum gerir forritið það.

Í RTTY fer hvert QTC út **í sinni eigin línu**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Að vista móttekin QTC.** Þegar þú ýtir á «Salva» (Vista), lokar spjaldinu eða ferð yfir í aðra stöð skoðar forritið röðina:

- ef hún er **fullgerð og læsileg** (jafn margar línur og hausinn segir, ekkert í gulu) er hún skráð sjálfkrafa;
- ef **eitthvað vantar** spyr það, til dæmis «5 línur mótteknar af 10 frá W1AW: vista þær eða eyða þeim?», með ástæðunum: **Salva** (Vista) heldur fullgerðu línunum, **Cancella** (Eyða) hendir þeim, **Continua a copiare** (Halda áfram að skrá) (líka Enter og Esc) fer aftur í röðina.

Línurnar tilheyra alltaf stöðinni sem sendir þær: ef þú leiðréttir kallmerki hennar fylgja þær því, ef þú skrifar aðra stöð er fyrst gengið frá þeim. Ef forritið lokast meðan röð er opin tapast línurnar ekki: þegar opnað er aftur lest þú «… QTC-línur frá … ekki enn vistaðar: Ctrl+Z til að halda áfram með þær».

QTC fara í dagbókina, og stigin hækka, aðeins þegar þau eru vistuð: 1 stig á QTC, fyrir báða. Í sendingu athugar «Salva» (Vista) kallmerki, röð, tíma, númer og hámarkið 10 á stöð. Bent er á stefnu sem reglurnar leyfa ekki, en hún er ekki bönnuð. Í Cabrillo birtast þau sem `QTC:`-línur.

Textunum fyrir roger, AGN, tilbúinn og lokun er breytt með hægrismelli á viðkomandi hnapp.

**QTC í dagbókinni.** Hvert QTC á sína eigin línu í dagbókinni, í tímaröð og í öðrum lit: í dálkinum Modo (Sendingarháttur) stendur «RQTC» (móttekið) eða «SQTC» (sent), eins og í N1MM, í Nominativo (Kallmerki) stöðin sem þú skiptist á því við, í skiptadálkunum röðin, tíminn, kallmerkið og númerið, og aftast «QTC ricevuto» (QTC móttekið) eða «QTC mandato» (QTC sent). Tvísmelltu eða hægrismelltu til að leiðrétta það, Del til að eyða því (beðið er um staðfestingu); Ctrl+Shift+Z afturkallar, og tekur röð sem vistuð var saman af í einu lagi.

**QTC-gluggi (Alt+Q).** Opnar sérstakan glugga fyrir kallmerkið í reitnum eða, ef hann er tómur, fyrir síðasta QSO. Fyrir Evrópubúa opnast hann í **Ricezione** (Móttaka): röðin hefur þegar fjölda mögulegra lína (t.d. «/10», eða «/3» ef þú hefur þegar tekið á móti 7) og bendillinn er á númeri raðarinnar, sem sendandinn gefur; línur umfram hámarkið 10 QTC á stöð eru óvirkar. Í CW og SSB skrifar þú lesnar línur (Enter á númerinu = næsta lína); í RTTY smellir þú á línur mótteknu textans eða límir þær í reitinn «Riga» (Lína). **Ctrl+Enter** skráir röðina; þegar glugganum er lokað gilda sömu reglur og í spjaldinu. Utan Evrópu (eða þegar þú velur «Invio» (Senda)) undirbýr glugginn næstu röð úr **biðröð** QSO sem ekki hafa enn verið send áfram: í mesta lagi 10, aldrei QSO stöðvarinnar sjálfrar, innan þeirra QTC sem eftir eru við hana, með raðnúmeri sem fylgir því síðasta senda; **Trasmetti serie** (Senda röð) sendir hana (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Merkja sem send) skráir hana og undirbýr þá næstu.

**Áminning.** Eftir QSO við stöð sem getur enn gefið þér QTC birtist «QTC? 3 ancora possibili con W1AW» (QTC? enn 3 möguleg með W1AW); **Shift+Alt+Q** sendir «QTC?» í CW eða RTTY (í tali er spurt munnlega). Þegar kallmerki er skrifað segir línan undir reitunum «QTC: 7 ricevuti, 3 ancora possibili» (QTC: 7 móttekin, enn 3 möguleg).

**Átt QTC.** CW og SSB: aðeins frá stöðvum utan Evrópu til evrópskra. RTTY: reglur DARC (§12) segja «Only QTC traffic must be performed between different continents», þ.e. milli stöðva í ólíkum heimsálfum; fyrir Evrópubúa er það sama og «aðeins við umheiminn». Evrópubúi getur því skipst á þeim í RTTY við allan heiminn utan Evrópu, en reglurnar leyfa líka til dæmis Japan–Bandaríkin: forritið fylgir reglunum.

**Vægi margfaldara.** Í WAE gildir nýtt land ×4 á 80 m, ×3 á 40 m og ×2 á 20, 15 og 10 m: línan undir reitunum og band map sýna það («+4 molt.»). Fyrir Evrópubúa teljast W, VE, VK, ZL, ZS, JA, BY, PY og Rússland í Asíu eftir kallsvæðum: ferðastöðin K1ABC/6 gildir fyrir svæðið á eftir skástrikinu (W6).

## 10. Stöð, PTT, TUNE, nettengdar stöðvar, magnarar, snúningsmótorar

Allt er stillt í **Impostazioni › Radio, keyer e audio…** (Stillingar › Stöð, keyer og hljóð…); með OK fer tengingin strax aftur af stað. Hverjum reit er lýst í kafla 15.

### Tenging stöðvarinnar

| Tenging | Notkun |
|---|---|
| nessuna radio (engin stöð) | tíðni og sendingarhætti er breytt handvirkt |
| porta COM / USB (Hamlib) (COM/USB-tengi) | Hamlib inni í YA-CONTEST. Með **Porta condivisa** (Sameiginlegt tengi) opnar YA-CONTEST tengið og Hamlib fer um innri brú: CAT, PTT, CW og FSK geta verið á sama tengi (t.d. IC-7300) |
| Icom in rete LAN (Icom um LAN-net) | samskiptaregla RS-BA1, eins og í wfview: YA-CONTEST skráir sig inn um UDP og Hamlib talar CI-V um staðbundnu brúna |
| Kenwood TS-890 / TS-990 in rete LAN (um LAN-net) | KNS: YA-CONTEST skráir sig inn og Hamlib talar CAT um staðbundnu brúna |
| rigctld esterno (ytri rigctld) | þjónusta (daemon) Hamlib, á skráðu vistfangi (sjálfgefið 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (fjarþjónn) | stöð stöðvarinnar um IP-TRX-CTRL-þjón við hlið stöðvarinnar: CAT, PTT, CW og hljóð dulkóðað um netið (sjá «Fjarstöð með IP-TRX-CTRL») |

Listi stöðva kemur úr hlaðna Hamlib-safninu (annars úr `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache efst, síðan önnur merki. Skrifaðu fyrstu stafina til að leita. Talan innan sviga er Hamlib-gerðin.

Ef stöðin svarar ekki, eða USB-kapallinn losnar, reynir forritið sjálft aftur: þegar hún kemur til baka þarf ekki að opna stillingarnar aftur. Lesna tíðnin fer í röndina; sendingarháttur stöðvarinnar breytir sendingarhætti forritsins (í keppni með aðeins FT8/FT4, eða þegar WSJT-X er virkt, gildir DATA/USB sem FT8/FT4). Forritið man síðustu tíðni á hverju tíðnisviði og í hverjum sendingarhætti. Ef stöðin hafnar tíðni (tíðnisvið sem hún hefur ekki, farið yfir mörk) fara skjárinn og dagbókin aftur á þá raunverulegu.

**DATA þýðir.** Margar stöðvar nota DATA-hátt (USB-D, LSB-D) bæði fyrir RTTY og fyrir talskilaboð úr tölvunni. Í **Impostazioni › Radio, keyer e audio…** (Stillingar › Stöð, keyer og hljóð…) velur þú hvað hann þýðir fyrir dagbókina: **secondo il contest** (eftir keppninni) (sjálfgefið), **RTTY** eða **SSB**. «Eftir keppninni» þýðir SSB í keppnum með tali og án RTTY eða stafrænna hátta, RTTY í hinum. Með SSB er stöðin áfram í DATA.

**CAT dottið út.** Ef stöðin svarar ekki lengur verður tíðnin rauð með textanum «CAT dottið út» og dagbókin heldur áfram með síðustu lesnu tíðni. Við fyrsta QSO spyr gluggi «Á hvaða tíðnisviði var QSO við …?»: ← → breytir tíðnisviðinu, ↑ ↓ sendingarhættinum, Enter staðfestir, Esc skilur það eftir eins og það er; eftir það er ekki spurt aftur fyrr en CAT kemur inn á ný. QSO sem gerð eru svona hafa «⚠» í dálkinum Banda (Tíðnisvið) og lenda meðal þeirra sem á að fara yfir (kafli 5). Þegar CAT kemur aftur stillir skjárinn sig aftur eftir stöðinni. Slökkt er á þessu með **Se il CAT cade** (Ef CAT dettur út) (kafli 15).

**IC-9700: MAIN og SUB.** Forritið vinnur með MAIN, sem sent er úr. Þegar þú skiptir um tíðnisvið á framhlið stöðvarinnar, og við tengingu, getur birst **hlustun 432,200 ?**: ekki er enn vitað hvort þú valdir SUB eða hvort það var MAIN sem skipti um tíðnisvið.

- **Forritið athugar það sjálft** áður en það sendir, gefur númer eða skráir: það fer andartak yfir á MAIN og aftur á SUB.
- Ef MAIN er á öðru tíðnisviði fara skilaboðin ekki af stað og QSO-ið er ekki skráð. Dagbók, númer og snúningsmótor færast á það tíðnisvið: líttu á númerið og endurtaktu.
- Ef stöðin er þegar að senda, eða svarar ekki, er hvorki sent né skráð: slepptu PTT og endurtaktu.
- **Smellur á «hlustun»** ákveður það strax: upp frá því er MAIN á tíðninni sem þú hlustar á.

> ⚠ Varúð: Með handvirku PTT getur forritið ekki athugað þetta fyrirfram. Eftir að skipt er um tíðnisvið á framhliðinni skaltu smella á **hlustun** og senda síðan: fram að því haldast magnari og snúningsmótor á fyrra tíðnisviði.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (allt að ±9900 Hz), sýnt í stöðu stöðvarinnar.

**Sérstök sía fyrir hvern sendingarhátt.** Þegar skipt er um sendingarhátt, í forritinu eða á stöðinni, sendir YA-CONTEST stöðinni síubreidd þess sendingarháttar: sjálfgefið 600 Hz í CW, 250 Hz í RTTY, 2400 Hz í SSB. **Ctrl+Shift+F** (eða smellur á «Filtro … Hz» í neðstu stikunni) skiptir úr þröngri síu í breiða og öfugt; ef þú breytir síunni á stöðinni helst þitt val þar til skipt er um sendingarhátt. Hver stöð hefur sínar breiddir: ef hún velur þrengri síu en beðið var um prófar forritið þá næstu. Í sendingu er ekki hreyft við síunni; í AM og FM helst sía stöðvarinnar. Virkar með Hamlib (snúra og net), rigctld og IP-TRX-CTRL, ef stöðin leyfir það.

**RTTY-sía og tónar.** Í FSK (stöðin í RTTY-ham) miðjar stöðin síuna sjálf við sitt eigið mark. Í AFSK er stöðin í LSB-gagnaham og miðja síunnar er við 1500 Hz: með mark 2125 myndi 250 Hz sía skera tónana burt, þess vegna biður forritið um breidd sem rúmar þá (1700 Hz). Til að hafa í raun 250 Hz í AFSK skaltu nota mark **1415** með shift 170: þá lenda tónarnir í miðri síunni.

### Nettengdar stöðvar með LAN-hljóði

Fyrir Icom og Kenwood um net slærð þú inn IP-vistfang, tengi (0 = staðlað: Icom 50001, Kenwood 60000), notanda og lykilorð stöðvarinnar. Með **Audio dalla rete** (Hljóð af neti) fara móttakan (CW, RTTY, fossrit) og sending AFSK, talskilaboða og TUNE um LAN, án hljóðkorts. Icom: hljóðstraumur stöðvarinnar (tengi 50003). Kenwood: VoIP KNS (UDP-tengi 60001; í valmynd stöðvarinnar þarf mótunargjafinn að vera stilltur á LAN).

> ⚠ Varúð: Nethljóðið á eftir að prófa: sniðin eru tekin úr wfview og open890. Með Kenwood hafnar stöðin tengingunni ef annað forrit (ARCP-890) er tengt við stöðina.

**Eins og í IP-TRX-CTRL.** Bein tenging við netstöðvar notar nokkrar lausnir úr IP-TRX-CTRL (eftir IC8TEM):
- Icom: í beiðninni um straumana fer alltaf fullt auðkenni stöðvarinnar (16 bæti), eins og í IP-TRX-CTRL og MSHV-IC8TEM: þetta þarf IC-7300MK2;
- Icom: aldrei er beðið um hljóð á 24 kHz (stöðvarnar samþykkja þá samsetningu en senda svo ekkert hljóð): notað er 16 eða 48 kHz;
- Icom: **skjár stöðvarinnar** (scope, CI-V-skipun 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) kemur á CI-V-straumnum um netið og verður panadapterinn: í **Impostazioni › Radio › Panadapter › Sorgente** (Stillingar › Stöð › Panadapter › Uppspretta) velurðu «Spettro della radio» (Róf stöðvarinnar). Línur skjásins berast ekki til Hamlib. Ef stöðin hættir að senda þær (breytingar á stillingum skjásins) kveikir forritið aftur á þeim eftir 5 sekúndur;
- Kenwood TS-890S: hljóðið til stöðvarinnar byrjar dempað (0,09, mæling open890rc sem IP-TRX-CTRL tók upp), því stöðin nær fullum kvarða löngu á undan fullu PCM. Athugaðu ALC í fyrsta sinn.

### Fjarstöð með IP-TRX-CTRL

Með **IP-TRX-CTRL** (forrit eftir IC8TEM) er PC við hlið stöðvarinnar **þjónn**: hún stýrir stöðinni (Hamlib, Icom eða Kenwood um net, TCI) og sendir hljóð hennar. Með tengingunni **IP-TRX-CTRL (server remoto)** (fjarþjónn) tekur YA-CONTEST sæti myndræna biðlarans í IP-TRX-CTRL: talar beint samskiptareglu hans, svo **engin sýndarraðtengi þarf** né forrit á milli. Dagbókarforritið er á tölvu stjórnandans, stöðin heima eða í klúbbnum.

**Hvað fer á milli.**
- **CAT**: tíðni, hamur, split (VFO B). Tíðni fjarstöðvarinnar er venjuleg tíðni forritsins: band map, dagbók, cluster og RadioInfo UDP til tíðnisviðsafkóðara fylgja fjarstöðinni.
- **PTT**: úr forritinu (fjölvar, talskilaboð, TUNE, handvirkt PTT); YA-CONTEST endurnýjar það á 250 ms fresti og þjónninn sleppir því sjálfur eftir 1 sekúndu án endurnýjunar (tenging rofnaði í sendingu). PTT-aðferð tölvunnar (DTR/RTS, VOX) skiptir ekki máli hér: PTT fer alltaf um þjóninn.
- **CW**: fjölvar og innsleginn texti fara sem texti, á hraða YA-CONTEST. Þjónninn sendir hann með aðferðinni sem þar er valin (keyer stöðvarinnar um CAT eða lyklun á DTR/RTS): YA-CONTEST þarf ekki að vita það. Í neðstu stikunni (vísbending «Remoto…») og í stillingunum sést hvernig þjónninn vinnur, t.d. «PTT CAT · CW via CAT».
- **Hljóð í heyrnartólum**: viðtakan kemur þjöppuð (Opus, 16 kbit/s, 8 kHz) og fer til CW- og RTTY-afkóðaranna, fossins og **heyrnartólanna tengdra tölvunni** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC (Stillingar › Stöð › IP-TRX-CTRL › Heyrnartól tölvunnar)). Með suðdeyfingu á (Ctrl+Shift+N) fer það um RNNoise í SSB, AM og FM.
- **Hljóðnemi og skilaboð**: í SSB, AM og FM fer hljóðnemi tölvunnar til stöðvarinnar meðan PTT er á; talskilaboð (WAV), AFSK og TUNE fara um nethljóðið og hafa forgang fram yfir hljóðnemann.
- **Panadapter** (breiðbandsstraumur, valfrjáls): róf stöðvarinnar, ef þjónninn veitir það (á þjóninum: Stillingar › Panadapter). Uppspretta panadaptersins: «Spettro della radio» (Róf stöðvarinnar).

> ℹ Mikilvægt: Hljóð fjarstöðvarinnar heyrist aðeins í heyrnartólum eða hátölurum **tengdum tölvunni**. Stöðin er langt í burtu: heyrnartólatengi hennar og hátalari eru á stöðinni.

**Stjórntæki fjarstýrðu stöðvarinnar.** Á spjaldinu undir rönd stöðvarinnar eru, meðan þjónninn er tengdur:
- **ATU**: loftnetsstillir stöðvarinnar, tengdur inn eða framhjá (þjónn 0.6.3 eða nýrri; óvirkur ef stöðin gefur hann ekki upp);
- **FIL**: síubreiddin sem stöðin er raunverulega með; smelltu til að breyta henni;
- **Aflétta SWR-læsingu**: birtist þegar þjónninn hefur stöðvað sendinguna vegna hás SWR. Athugaðu loftnetið og afléttu síðan læsingunni.

Ef loftnetsstillirinn er tiltækur ræsir hnappurinn **TUNE** stillingu loftnetsins á fjarstýrðu stöðinni. Með þjóni **0.6.3** getur stillingin lokað á sendingu í nokkrar mínútur: uppfærðu þjóninn í 0.6.4. Fjallað er um snúningsmótora fjarstöðvarinnar í kaflanum «Snúningsmótorar» (þjónn 0.6.5 eða nýrri).

**Ekkert QSY í sendingu.** Meðan sent er (PTT forritsins eða stöð í sendingu samkvæmt þjóninum) breytast tíðni, hamur og split ekki: forritið segir frá því með viðvörun. Þjónninn hafnar því líka (valkosturinn «engar tíðnibreytingar í sendingu» í IP-TRX-CTRL).

**Undirbúa þjóninn (einu sinni).**
1. Settu upp IP-TRX-CTRL á tölvu stöðvarinnar (útgáfa 0.3.6 eða nýrri; prófað með 0.5.4) og stilltu það sem **þjón** með stöð og hljóði.
2. Í **Impostazioni › PORTE APERTE SUL ROUTER** (Stillingar › OPIN TENGI Á BEINI) velurðu tvö föst tengi, **Controllo** (Stýring, TCP) og **Audio** (Hljóð, TCP og UDP), og ýtir á **Usa queste porte** (Nota þessi tengi). Án fastra tengja velur þjónninn ný við hverja ræsingu og YA-CONTEST þekkti þau ekki.
3. Utan heimilis: áframsendu tengin tvö á beini stöðvarinnar til tölvu þjónsins (eða notaðu VPN). Á staðarneti þarf ekkert.

**Tengja YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Stillingar › Stöð, keyer og hljóð › Tenging): «IP-TRX-CTRL (server remoto)».
2. Flipinn **IP-TRX-CTRL**: vistfang þjónsins (IP, nafn eða VPN-vistfang), stýritengi og hljóðtengi.
3. **Abbinamento** (Pörun), aðeins einu sinni: opnaðu «Abbina un nuovo client» (Para nýjan biðlara) á þjóninum og skrifaðu **10 stafa töluna** í YA-CONTEST (gildir í 10 mínútur), svo **Abbina** (Para). Annars **föst 12 stafa kóði** þjónsins, ef hann er virkur (biðlarar paraðir þannig byrja venjulega í **aðeins hlustun**: þeir eru virkjaðir á þjóninum). Berðu saman fingrafarið sem birtist (t.d. «BA7E 5C3B AB82 5F24») við fingrafar þjónsins, svo **OK**.
4. Veldu heyrnartól og hljóðnema tölvunnar og **Flusso a banda larga** (Breiðbandsstraumur).

Sjálfvirk leit að þjóninum á MQTT-miðlurum, tengjahringurinn og UPnP úr myndræna biðlara IP-TRX-CTRL eru ekki í YA-CONTEST: vistfang og tengi eru slegin inn handvirkt.

**Breiðbandsstraumur: Automatico / Sempre / Mai (Sjálfvirkt / Alltaf / Aldrei).** Skipanir og hljóð í heyrnartólum fara alltaf; panadapterinn (og aðeins betra hljóð til stöðvarinnar, Opus 24 í stað 16 kbit/s) aðeins ef línan þolir það.
- **Automatico** (Sjálfvirkt, mælt með): á 2 sekúndna fresti mælir forritið töf (ping), flökt (jitter) og hljóðtap og hve stór hluti væntanlegs hljóðs berst. Ef í tveimur mælingum í röð tapið fer yfir 3 %, flöktið yfir 40 ms, töfin yfir 400 ms eða minna en 85 % hljóðsins berst, er breiðbandið **sett í bið**: eftir eru aðeins skipanir og hljóð í heyrnartólum. Það kemur aftur eftir 10 sekúndur af góðri línu (tap undir 1 %, flökt undir 20 ms, töf undir 250 ms); hver ný bið tvöfaldar biðtímann (upp í 2 mínútur), svo panadapterinn komi ekki og fari. Þetta eru sömu þröskuldar og í IP-TRX-CTRL 0.6.0.
- **Sempre** (Alltaf): panadapterinn fer líka um slæma línu (getur tekið bandvídd frá hljóðinu).
- **Mai** (Aldrei): aðeins skipanir og hljóð í heyrnartólum (hægar farsímalínur, greitt eftir notkun).

Í **neðstu stikunni** birtist «Remoto: banda larga» (Fjar: breiðband) eða «Remoto: solo comandi e audio» (Fjar: aðeins skipanir og hljóð, auðkennt), með mælingunum í vísbendingunni; í panadapternum, þar til rófið berst, ástæðan («banda larga sospesa, collegamento instabile», breiðband í bið, óstöðug tenging).

**Aðrir biðlarar.** IP-TRX-CTRL-þjónn leyfir einum stjórnanda að senda í einu. Ef einhver er þegar tengdur fær YA-CONTEST «þjónn upptekinn» og reynir sjálft aftur á 30 sekúndna fresti, eða fer í **aðeins hlustun** (hljóð og stöð, engin sending). Ef stjórnandinn á staðnum sendir á stöðina lokar þjónninn á fjarsendingu í nokkrar mínútur og segir frá því.

**Öryggi.**
- Öll umferð (skipanir, hljóð, róf) er dulkóðuð með **AES-256-GCM**; hver lota hefur nýja lykla (ECDH P-256-skipti auðkennd með pörunarlyklinum: sá sem stæli lyklinum gæti ekki afkóðað lotur sem voru teknar upp áður).
- **Pörunarlykillinn** er í stillingum YA-CONTEST (impostazioni.json og afritum þess `.buona` og `.illeggibile`) eins og lykilorð stöðva og þjónusta: ekki láta aðra fá þær skrár. Til að afturkalla aðgang: á þjóninum «afturkalla aðgang» þess biðlara, í YA-CONTEST «Dimentica» (Gleyma).
- Tölur og lyklar fara aldrei í annála: í `diagnosi/remoto.log` eru aðeins stöður og mælingar línunnar.
- **Fasti kóðinn** þjónsins er þægilegur en ótryggari en tímabundna talan: gefðu hann aðeins traustu fólki. Þjónninn stöðvar pörun eftir of marga ranga kóða.
- Tengi þjónsins sem eru opin á netinu taka aðeins við pöruðum biðlurum; með VPN þarf ekki að opna þau.
- Þjónninn ræður alltaf CW og PTT: hámarks senditími, SWR-vörn (sending lokuð við hátt SWR, opnað á þjóninum), stjórnandi á staðnum hefur forgang.

### SDRplay í CW-móttöku og diversity

Eins og í NBMODES-IC8TEM getur SDRplay-viðtæki (RSP1A, RSPdx, RSPduo…) stutt stöðina í CW-móttöku. Til þess þarf API frá SDRplay, sem er sett upp af vefsíðu SDRplay: það fylgir ekki YA-CONTEST. Kveikt er á því í **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Stillingar › Stöð, keyer og hljóð… › SDRplay í CW-móttöku), með kveikt á CW-afkóðaranum.

- SDR-tækið fylgir tíðni stöðvarinnar sjálfkrafa. Miðja þess er 25 kHz til hliðar við merkið, svo truflunin í miðjunni hylji það ekki.
- **LO lock** (sjálfgefið kveikt, eins og hnappurinn LO LOCK í SDRuno): miðja (LO) SDR-tækisins helst kyrr og aðeins rásin færist; það er aðeins miðjað upp á nýtt þegar tíðnin fer út fyrir móttekna sviðið. Slökkt: það er líka miðjað upp á nýtt þegar merkið nálgast miðjuna.
- Úr IQ-gögnunum fæst CW-rásin, með síu jafnbreiða og síu stöðvarinnar og á sama tóni (pitch).
- **Diversity** kveikt: stöð og SDR vinna saman. Forritið mælir stöðugt seinkunina milli þeirra (hljóðkort á móti USB) og jafnar hana út; á 10 ms fresti hlustar afkóðarinn á viðtækið með betra merkið, og skiptir á innan við fimmtungi úr sekúndu þegar annað þeirra dofnar (fading). Í CW-línunni sést hvort tekur á móti, hlutfall merkis og suðs hjá báðum og seinkunin.
- Diversity slökkt: afkóðarinn hlustar aðeins á SDR-tækið.

> ℹ Athugasemd: Diversity vinnur með hljóði stöðvarinnar frá hljóðkortinu. Með nettengdum stöðvum (LAN-hljóð) má nota SDR-tækið eitt og sér.

**TCI og ExtIO.** I/Q-uppsprettur panadaptersins og skimmeranna eru fjórar: SDRplay, IC-7610 (hér að neðan), TCI og ExtIO. Þær eru valdar í **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Stillingar › Stöð, keyer og hljóð… › Panadapter › I/Q-uppspretta).

- **TCI (SunSDR og samhæf tæki)**: I/Q kemur frá ExpertSDR um netið, án annarra forrita. Kveiktu á TCI í ExpertSDR, athugaðu **Indirizzo TCI** (TCI-vistfang) og veldu svo **TCI: ricevitore** (TCI: viðtæki; 0 = það fyrsta) og **TCI: larghezza dell'I/Q** (TCI: breidd I/Q; 48, 96, 192 eða 384 kHz). Miðja rófsins er sú sama og í ExpertSDR; YA-CONTEST færir hana aðeins ef tíðni stöðvarinnar fer út fyrir móttekna sviðið. Ef tengingin rofnar reynir forritið sjálft aftur.
- **ExtIO (DLL fyrir Winrad/HDSDR, aðeins Windows)**: skrifaðu í **ExtIO: DLL del ricevitore** (ExtIO: DLL viðtækisins) slóðina að DLL-skránni frá framleiðandanum, 32 eða 64 bita. DLL-skráin fylgir ekki YA-CONTEST og keyrir í sérstöku forriti: ef hún frýs heldur dagbókin áfram. **ExtIO: finestra della DLL** (ExtIO: gluggi DLL-skrárinnar) sýnir stjórntæki hennar (mögnun, loftnet, sýnatökutíðni); stillingar hennar eru geymdar til næsta skiptis.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Skoða › Panadapter (SDRplay / IC-7610)…) opnar sérstakan glugga (það má færa hann á annan skjá) með rófinu (efst) og fossinum (neðst) fyrir allt sviðið sem SDR-tækið tekur á móti (sjálfgefið 192 kHz), líka utan CW: ef ekki er þegar kveikt á SDR-tækinu er kveikt á því fyrir panadapterinn. Glugginn opnast aðeins þegar þú velur það: ef valda uppsprettan er ekki tiltæk notar hann róf stöðvarinnar eða, ef það er ekki til, hljóðið úr henni.

- kvarðinn efst er í raunverulegu tíðninni, líka með transverterum (stöðvarinnar eða SDR-tækisins);
- **appelsínugula línan** er tíðni stöðvarinnar; undir músinni sýnir punktalína tíðni þess punkts;
- **smellur** á merki: stöðin fer á þá tíðni (með transverter stöðvarinnar, á réttu millitíðnina);
- **aðdráttur**: breiddarvalmyndin (**allt**, 100, 50, 20, 10, 5 eða **3 kHz**) þrengir rófið kringum tíðni stöðvarinnar; líka með **+ / −** eða **Ctrl + músarhjóli**. Undir um 30 kHz, með SDR eða með I/Q frá IC-7610, er rófið reiknað aftur með meiri upplausn og tvær CW-stöðvar með 50 Hz millibili sjást aðskildar; sé rófið tilbúið frá stöðinni stækkar aðeins teikningin. Sýnin fylgir stöðinni og valin breidd helst;
- **músarhjól**: kvik kvarðans (frá 20 til 100 dB); **Shift + músarhjól**: grunnstig;
- með kveikt á **LO lock** helst glugginn kyrr meðan stöðin færist innan móttekna sviðsins; hann færist aðeins þegar tíðnin fer út fyrir jaðrana.

**Split úr panadapternum.** **Hægrismellur** á punkt í rófinu: stöðin sendir á þeirri tíðni og heldur áfram að taka á móti þar sem hún er (split með VFO B, um Hamlib eða rigctld). Senditíðnin er **rauða punktalínan** (með «TX» og tíðninni neðst og í efri slánni). Til að slökkva á split: **hægrismellur á rauðu línuna** eða hnappurinn **Split off**. Ef sending í vitahlutunum er læst (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Stillingar › Stöð, keyer og hljóð… › Transverter › Vitar)), er split í þeim hlutum hafnað með viðvörun; í split athugar vitalæsingin senditíðnina, ekki móttökutíðnina. Ekkert split meðan sent er.

**Spot á rófinu.** Spot cluster birtast fyrir ofan rófið á sinni tíðni, eins og í band map: kallmerki í lit eftir stöðu (margfaldari, tvítekning yfirstrikuð, nýtt), merkingum dreift á nokkrar línur svo þær skarist ekki (þær sem fá ekki pláss verða strik á tíðninni). **Smellur á kallmerkið** = QSY, kallmerki í reitinn og S&P, eins og í band map; músin yfir merkingunni segir hver spottaði og athugasemdina. Reiturinn **Spot** í slánni felur þau.

**VHF-keppnir: ON4KST-spjall og cluster.** Þegar einingin **YA-CONTEST-VHF** er opin og tengd ON4KST-spjallinu berast skilaboð sem innihalda tíðni á tíðnisviði keppninnar («QRV 144.300», «cq 144,050 cw», «144300», líka styttingin «.370», sem gildir á núverandi tíðnisviði) til panadaptersins: stöðin birtist á rófinu með **fjólublárri** merkingu og ramma. Í VHF-keppnum (tíðnisvið frá 50 MHz og upp) er til hægri **dálkur** með ON4KST-skilaboðunum með tíðni (merkt KST) og spot cluster á tíðnisviðinu, nýjustu efst; smellur á línu = QSY og kallmerki í reitinn. Reiturinn **Elenco** (Listi) sýnir eða felur hann. Ef þú vilt ekki að texti spjallsins færi stöðvarnar skaltu slökkva á **Þekkja tíðnir sem tilkynntar eru í skilaboðum** í stillingum VHF-einingarinnar.

**Hraði, meðaltal og litir.** Í slá panadaptersins, og í **Impostazioni › Radio, keyer e audio… › Panadapter** (Stillingar › Stöð, keyer og hljóð… › Panadapter):

- **righe/s** (línur/s): hraði fossins (frá 2 til 40 línum á sekúndu);
- **media** (meðaltal): meðaltal rófsins yfir um það bil N línur (1 = ekkert): rólegri lína gerir veik merki sýnilegri;
- **colori** (litir) fossins: **blu notte** (næturblár) (sjálfgefið) og **NBMODES default**, þeir sömu og í NBMODES-IC8TEM, síðan klassískt, eldur, grátt, fosfór, regnbogi; rófslínan er græn eins og í NBMODES-IC8TEM.
- **scala fissa** (fastur kvarði) (aðlagast ekki sjálfur): **grunnstigið** (dB) er dekksti litur fossins og botn rófsins, **kvikið** (dB) nær frá grunnstiginu að ljósasta litnum. **base − / base +** (eða **Shift + músarhjól**) færa grunnstigið, **músarhjólið** breytir kvikinu; **base = rumore** (grunnur = suð) setur grunnstigið einu sinni rétt undir núverandi suð, síðan helst það fast. Reiturinn **Auto** (sjálfgefið slökkt) lætur grunnstigið fylgja suðinu. Stig og kvik eru vistuð.

Við opnun fyllist fossinn ofan frá: fyrir neðan er lægsti litur litaspjaldsins þar til sagan nær niður. Með reitnum **Alltaf sýnilegt** opnast panadapterinn aftur sjálfkrafa með forritinu, á sama stað, og helst ofan á aðalglugganum. **Skoða › Dagbók uppi og róf niðri** raðar gluggunum tveimur hvorum upp af öðrum yfir allan skjáinn (það þarf skjá sem er minnst 1000 punktar á hæð).

**CW-skimmer.** Á HF og VHF, í keppnum þar sem CW er leyft og með öllum fjórum I/Q-uppsprettunum, meðan SDR-tækið tekur á móti (panadapter opinn eða CW-móttaka úr SDR), afkóðar YA-CONTEST sjálft CW á öllu mótteknu tíðnisviðinu: það finnur mjóu burðarbylgjurnar yfir suðinu (sterkustu fyrst, sjálfgefið allt að 24 í einu), afkóðar hverja með klassíska afkóðaranum og dregur út kallmerkin. **Á VHF þarf stöðin ekki að kalla CQ:** kallmerki sem lesin eru inni í sambandi eru líka sýnd, jafnvel þótt þú heyrir aðeins í annarri stöðinni af því að loftnetið snýr annað. Þannig getur þú snúið loftnetinu og reynt að ná sambandi við aðra þeirra. Á HF fer sá sem svarar annarri stöð ekki í band map. Valið er í **Filtri › Skimmer: anche chi è in QSO** (Síur › Skimmer: líka þeir sem eru í QSO) (kafli 11). Sá sem kallar hefur **fylltan** tígul og textann «CQ»; sá sem er í sambandi hefur **tóman** tígul og «in QSO» (í QSO) (ekki er alltaf vitað hvor þeirra er að senda: «IK1ABC 599012» kemur frá viðmælanda IK1ABC). Hvert kallmerki er **sannreynt**: ef það er þekkt (MASTER.SCP, lokatoraskrár, dagbók, band map, ON4KST-spjall) fer það strax inn; ef það er óþekkt fer það aðeins inn ef það hefur verið lesið tvisvar eða kallar CQ, og ber þá «?» þar til heyrist í því aftur meira en mínútu síðar. Röngum afritum af stöð sem þegar hefur verið sannreynd á sömu tíðni er hent. Lokatorinn sem sendur er strax á eftir fer við hliðina (SKM JN45). Spot skimmersins hafa **ljósbláan tígul** (fylltan eða tóman) fyrir framan kallmerkið og «SKM» með hraðanum til hægri; í panadapternum hefur merkingin punktalínuramma og í hliðardálkinum skammstöfunina SKM. Tíðnin er raunveruleg tíðni burðarbylgjunnar (með transverterum). Kallmerki sem enda á **/B** eru **vitar**, og það eru líka allar afkóðanir í vitahlutunum (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): í **rafgulu**, skáletrað, með orðinu «beacon»; þau eru hvorki ný né margfaldarar, Ctrl+Upp/Niður sleppir þeim og smellurinn færir aðeins stöðina til að hlusta á þau, án kallmerkis í reitinn. Hið sama gildir um vita sem koma úr cluster: þeir þekkjast á /B, á tíðnibilinu eða á orðinu «beacon» í athugasemdinni. Ef slökkt er á honum **kviknar hann sjálfkrafa** þegar CW-merki sjást á rófinu (**CW-skimmer sjálfkrafa** í stillingunum); ef þú slekkur á honum handvirkt helst slökkt þar til forritið er ræst næst. Reiturinn **Skimmer CW** í slá panadaptersins kveikir eða slekkur á honum (við hliðina: opnar rásir og fundin kallmerki); í **Impostazioni › Radio, keyer e audio… › Panadapter** (Stillingar › Stöð, keyer og hljóð… › Panadapter) eru líka fjöldi **rása** og **lágmarks-SNR** (sjálfgefið 10 dB, mælt í rás um það bil 100 Hz). Afkóðunin ræður vel við merki frá um það bil 6 dB yfir suði í 500 Hz; þar fyrir neðan, eða með sterku QSB og óreglulegri handsendingu, getur hún misst stafi eða lesið þá rangt: kallmerki með «?» í band map er kannski rangt (það er ekki í MASTER.SCP en svipað kallmerki er það).

**Raddir í SSB.** Með panadapterinn opinn, í keppnum með SSB, greinir forritið út frá rófinu hvar einhver talar, án þess að hlusta á röddina, og setur **SSB?** á band map á þeirri tíðni. Ef upptekna sviðið nær 1500 Hz er tíðnin eignuð SSB: merkið verður **SSB**, með breiddina við hliðina, og á rófinu sést upptekni kaflinn. Smellur (eða Ctrl+Upp/Niður) færir stöðina þangað, án þess að skrifa neitt í reitinn. Merkið segir ekki hver það er. Innan 500 Hz frá stöð sem þegar hefur verið haft samband við í S&P og sást fyrir innan við hálftíma verður það grátt, «kannski IK2ABC»: Ctrl+Upp/Niður sleppir því, smellur fer samt þangað, því það getur verið önnur stöð. Slökkt er á gráa litnum í valmyndinni **Síur**. Það hverfur 20 sekúndum eftir síðustu rödd og kemur aftur ef einhver talar á ný. Slökkt er á því í **Síur › Merkja raddir sem sjást á panadapternum (SSB?)**; sekúndunum er breytt í **Stillingar › Net… › Band map**. Það þarf merki um 6–10 dB yfir suði og róf sem er minnst 12 kHz breitt; tíðnin er rétt innan um 100–200 Hz. Virkar líka frá panadapter VHF-einingarinnar.

**RTTY-skimmer.** Með sömu fjórum uppsprettum, í keppnum þar sem RTTY er leyft, finnur hann tónapör með 170 Hz bili og afkóðar allt að 8 stöðvar í einu á 45,45 Bd. Kallmerkin fara í band map eftir sömu reglum og hjá CW-skimmernum, með athugasemdinni «RTTY». Tíðni spotsins er tíðni **mark**-tónsins: með einum smelli fer stöðin á réttan stað, bæði í FSK og í AFSK á LSB. Kveikt og slökkt er á honum sérstaklega með reitnum **Skimmer RTTY** í slá panadaptersins eða í stillingunum.

**Róf stöðvarinnar með Kenwood og Yaesu.** Með uppsprettuna «Spettro della radio» (Róf stöðvarinnar) sýnir panadapterinn skjá stöðvarinnar (scope) einnig með þessum gerðum. CAT virkar áfram eins og áður.

- **Kenwood TS-890S og TS-990S um netið**: LAN-tengingin nægir. Það er hraðasta leiðin.
- **Kenwood TS-890S og TS-990S um USB**: það þarf samnýtta tengið (innri brú) og 115200 baud, bæði í stöðinni og í stillingunum. TS-890S sendir um eina línu á sekúndu: það dugar til að fylgjast með bandinu, en ekki fyrir skimmerinn. Kveikt þarf að vera á rófinu í stöðinni; á TS-890S skaltu slökkva á EXPAND.
- **Yaesu FT-710**: rófið kemur út um sömu USB-snúruna, en það þarf söfnin **D2XX** og **LibFT4222** frá FTDI. Þú sækir þau á vefsíðu FTDI (þau fylgja ekki YA-CONTEST) og skrifar möppuna í **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: FTDI-söfn). Stilltu **SCU-LAN10** á ON í stöðinni (OPERATION SETTING › GENERAL), slökktu á henni og kveiktu aftur, taktu svo USB-snúruna úr sambandi og tengdu hana aftur. Um 11 línur berast á sekúndu.
- **Yaesu FTDX10 og FTDX101**: rófið kemur ekki út um USB-snúruna. Það þarf millistykki í ACC-tengið að aftan, eins og það sem er í verkefninu Yaesu_ACC_Spectrum eftir MM5AGM. Veldu tengi þess í **Yaesu: porta dell'adattatore** (Yaesu: tengi millistykkisins): það er annað en CAT-tengið. 25 línur berast á sekúndu; á FTDX101 sést viðtækið Main.
- **Yaesu FTX-1 og FT-991**, **Kenwood TS-590**: þær senda ekki rófið í tölvuna. Netboxið SCU-LAN10 er ekki stutt.

> ⚠ Varúð: þessar uppsprettur hafa verið prófaðar með hermdum stöðvum og, fyrir Yaesu, með upptökum úr raunverulegum stöðvum, en ekki enn með tengdri stöð. Gakktu úr skugga um að merki á þekktri tíðni lendi á réttum stað.

**CW-skimmer af skjá stöðvarinnar (beta).** Fyrir stöðvar sem sýna rófið en leyfa ekki að hlustað sé á það, eins og IC-7300. Án SDR-tækis les hann CW úr línunum á skjánum (scope): Icom með skjáinn um USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom um netið, IP-TRX-CTRL eða Kenwood- og Yaesu-stöðvarnar sem taldar eru upp hér að ofan. Veldu uppsprettuna «Spettro della radio» (Róf stöðvarinnar): skimmerinn fer sjálfkrafa í gang þegar rófið er breiðara en 3 kHz, og slökkt er á honum með reitnum **Skimmer CW dallo scopio (beta)** (CW-skimmer af skjá stöðvarinnar (beta)). Með Icom um USB þarf samnýtta tengið (innri brú), 115200 baud og í stöðinni **CI-V USB Port** stillt á «Unlink from [REMOTE]». Með DeepCW er mesti læsilegi hraðinn um það bil eitt orð á mínútu fyrir hverja línu á sekúndu (með 25 línum um 25 orð á mínútu); með klassíska afkóðaranum, þeim eina á Windows 7, um það bil helmingurinn. Við hlið reitsins sést hve margar línur berast á sekúndu og mesti hraðinn.

**SDR sulla presa IF della radio** (SDR á IF-tengi stöðvarinnar). Sumar stöðvar eru með IF-útgang fyrir SDR-tæki: Elecraft K3 á 8215 kHz. Veldu SDRplay eða ExtIO sem uppsprettu, hakaðu við **SDR sulla presa IF della radio** og skrifaðu tíðnina í **IF della radio (kHz)** (IF stöðvarinnar, kHz). SDR-tækið situr áfram á IF-tíðninni þótt þú gerir QSY: forritið reiknar út raunverulegu tíðnirnar. Smellur á rófið færir stöðina um réttan mun, og spot skimmeranna bera raunverulega senditíðni stöðvanna.

- **Verso dello spettro sulla IF** (Stefna rófsins á IF): ef stöð sem er ofar en stöðin þín sést fyrir neðan skaltu velja gagnstæða stefnu;
- **Tara qui** (Kvarða hér): stöðin hliðrar IF aðeins eftir mótunarhætti og síu. Stilltu nákvæmlega á sterka stöð (í SSB og RTTY á burðarbylgju, á núllslætti) og ýttu á **Tara qui** á stiku panadaptersins: forritið mælir muninn og vistar hann fyrir þann mótunarhátt. Einnig má skrá leiðréttingarnar handvirkt í stillingunum.

**12 kHz IF í Icom (beta).** IC-7300, IC-7300MK2, IC-705 og IC-9700 geta sent 12 kHz IF um USB-snúruna í stað hljóðsins. Með uppsprettunni «IF 12 kHz di una Icom sul cavo USB» (12 kHz IF úr Icom um USB-snúru) sjást og afkóðast um 10 kHz í kringum tíðni stöðvarinnar. Þessi útgangur kemur á eftir síunni, sem er þröng í CW: þess vegna tekur stöðin á móti í **AM** og fer aftur í **CW** við hver skilaboð, síðan aftur í AM. Skilaboðin fara því af stað með smá töf. Hlustað er á CW í heyrnartólum tölvunnar, ekki úr stöðinni. Þegar farið er úr CW eða panadapternum lokað fer stöðin aftur í fyrra horf.

**IF kviknar og slokknar með mótuninni.** Þegar þú ferð í CW les forritið í stöðinni hvort USB-útgangurinn er þegar á IF og breytir honum aðeins ef þarf. Þegar þú ferð úr CW setur það hann aftur á hljóð (AF) og athugar að stöðin hafi gert það. Þegar þú kemur aftur í CW kviknar IF af sjálfu sér. Ef forritið lokaðist illa og stöðin varð eftir í AM setur það hana aftur í CW við næstu ræsingu og lætur vita. Með **Icom IF 12 kHz: anche in RTTY (beta)** gildir allt þetta líka um RTTY.

**Hver kallar á þig í split.** Á HF, í RUN og með split á, sýnir dálkurinn **Elenco** í panadapternum hverjir kalla á þig: kallmerki, tíðni og styrk. Fyrst margfaldarar og nýir; þeir sem þegar eru unnir eru gráir neðst. Með smelli hlustar þú þar og kallmerkið fer í reitinn; sendingin er kyrr. Skimmerinn verður að vera á.

**Hljóð stöðvarinnar.** Sýnir aðeins um 3 kHz síunnar. Þetta er varaleiðin þegar allt annað vantar; þar vinnur hljóðskimmerinn (7. kafli).

**Ef valda uppsprettan er ekki tiltæk eða stöðvast** skiptir panadapterinn sjálfur yfir á varaleiðina. Þegar uppsprettan kemur aftur lætur forritið vita og stöðvar panadapterinn: ýttu á **Riapri con…** (Opna aftur með…) á stikunni þegar þér hentar.

> ⚠ Varúð: IF-tengið og 12 kHz IF hafa aðeins verið prófuð með hermdum merkjum og stöðvum. Í fyrstu prófun skaltu athuga að stöð á þekktri tíðni lendi á réttum stað.

Þegar glugganum er lokað slokknar á SDR-tækinu, ef það þarf ekki fyrir CW.

### IC-7610: I/Q úr USB 3-tenginu fyrir panadapter og skimmer

IC-7610 hefur á bakhliðinni **USB 3**-tengi sem sendir I/Q viðtækisins: 1,92 milljónir sýna á sekúndu, þ.e. um það bil **±960 kHz** í kringum tíðni stöðvarinnar. YA-CONTEST getur notað það í stað SDRplay sem uppsprettu **panadaptersins** og **CW- og RTTY-skimmeranna**: sama róf, foss, merkingar spota, smellur = QSY, hægri hnappur = split, aðdráttur. Á HF sést nærri heilt tíðnisvið; á VHF, með stöðina á millitíðni transverters, sýnir kvarðinn raunverulegu tíðnirnar (144 MHz, ekki 28 MHz) þökk sé transverter stöðvarinnar (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Stillingar › Stöð, keyer og hljóð… › Transverter › Tafla eftir tíðnisviði…)). Með IC-7610 vinna skimmerarnir á um það bil ±200 kHz í kringum tíðni stöðvarinnar (I/Q þeirra er minnkað í 480 kS/s til að íþyngja ekki tölvunni). CW-rásin í diversity er áfram aðeins fyrir SDRplay.

**Það sem þarf.**

- **D3XX-rekil frá FTDI** (USB 3-tengi IC-7610 er FTDI FT60x-kubbur, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Notandinn setur hann upp af vef FTDI (síðan «D3XX drivers»): á Windows FTD3XX.dll, á Linux libftd3xx.so, á macOS libftd3xx.dylib. **Hann fylgir ekki YA-CONTEST** og forritið hleður honum aðeins ef hann er til staðar; án hans segir IC-7610-panadapterinn að hann vanti og restin af forritinu virkar eins og alltaf. Icom dreifir reklinum líka í I/Q-pakka sínum fyrir HDSDR (þarf að athuga með uppsettu útgáfunni).
- **Góða USB 3-snúru** tengda **beint** við tölvuna, án tengistöðvar (hub). Ef tækið hverfur eftir smástund skaltu tengja snúruna aftur eða slökkva og kveikja aftur á stöðinni.
- CAT stöðvarinnar tengt eins og venjulega (USB 2, LAN eða COM): miðja rófsins er tíðnin sem lesin er um CAT.
- Ekkert annað forrit (HDSDR eða álíka) má halda I/Q-tenginu opnu á sama tíma.

**Stillingar** (**Impostazioni › Radio, keyer e audio… › Panadapter** (Stillingar › Stöð, keyer og hljóð… › Panadapter)):

- **Sorgente I/Q** (I/Q-uppspretta): veldu **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: D3XX-safn): tómt = leitað er að safninu í stöðluðum slóðum; annars skráin (t.d. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) eða mappan sem inniheldur hana. Við hliðina stendur hvort safnið fannst;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: hliðrun miðju (Hz)) og **IC-7610: spettro invertito** (IC-7610: öfugt róf): sjá neðar.

Þegar panadapterinn er opnaður opnar YA-CONTEST USB 3-tengið, kveikir á I/Q-útgangi stöðvarinnar (CI-V-skipun 1A 0B 01) og slekkur alltaf á honum við lokun (1A 0B 00), líka þegar forritinu er lokað. Ef stöðin er ekki til staðar eða snúran losnar skrifar panadapterinn það og reynir sjálfur aftur á 3 sekúndna fresti. Þegar stöðin skiptir um tíðni fylgir miðja rófsins með og fossinn rennur til hliðar í stað þess að byrja upp á nýtt.

**Þarf að athuga við fyrstu prófun með stöðinni.** Tvennt var ekki hægt að prófa án IC-7610:

1. **Hvar miðjan er.** YA-CONTEST telur miðju I/Q vera tíðni stöðvarinnar sem lesin er um CAT (VFO MAIN). Stilltu á þekkt merki (vita, burðarbylgju kvörðunartækis, CW-stöð á núllsveiflu) og athugaðu hvort appelsínugula lína stöðvarinnar lendir á merkinu. Ef merkið virðist hliðrað um fasta stærð skaltu skrifa mismuninn í **spostamento del centro (Hz)** (hliðrun miðju (Hz)) (jákvæð ef miðja I/Q er ofan við tíðni stöðvarinnar). Athugaðu líka hvort I/Q fylgir MAIN- eða SUB-viðtækinu og tíðninni sem stöðin sýnir (til dæmis í CW eða með RIT); ef það fylgir SUB skaltu halda vinnutíðninni á MAIN.
2. **Öfugt róf.** Hækkaðu tíðni stöðvarinnar um nokkur kHz: merkin á rófinu eiga að færast til vinstri. Eða settu stöðina nokkur kHz undir þekkt merki: það á að birtast hægra megin við appelsínugulu línuna. Ef það er öfugt skaltu haka við **spettro invertito** (öfugt róf).

**Linux: heimildir á USB-tækinu.** Án heimilda birtist IC-7610 en opnast ekki (panadapterinn segir frá því). Búðu til sem stjórnandi skrána `/etc/udev/rules.d/60-ic7610.rules` með línu sem veitir hópi notandans þíns aðgang, ekki öllum (ekkert `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Síðan `sudo udevadm control --reload-rules && sudo udevadm trigger`, athugaðu að þú sért í hópnum (`groups`; ef ekki: `sudo usermod -aG plugdev $USER` og skráðu þig inn aftur) og tengdu snúruna aftur. Í stað `plugdev` geturðu notað sérstakan hóp sem aðeins notandinn þinn tilheyrir.

> ℹ Athugasemd: Samskiptareglur USB 3-tengisins (CI-V-skipanir á pípu 0x02, svör á 0x82, 16 bita I/Q á 0x84) eru þær sem ic7610ftdi eftir Christoph Berg DF7CB lýsir (MIT-leyfi). Með YA_FAKE_IC7610=1 í umhverfinu notar IC-7610-panadapterinn hermda stöð, til að prófa viðmótið án stöðvar.

### Transverter

Í **Impostazioni › Radio, keyer e audio… › Transverter** (Stillingar › Stöð, keyer og hljóð… › Transverter):

- **Tabella per banda…** (Tafla eftir tíðnisviði…): segir á hvaða tíðnisviðum stöðin vinnur með transverter, og með hvaða sveifli (hér fyrir neðan). Stöðin vinnur á millitíðninni (t.d. 28 MHz) og transverterinn færir upp á tíðnisviðið (t.d. 144 MHz með sveifli á 116 MHz). Forritið sýnir, skráir og sendir í cluster raunverulegu tíðnina; þegar þú skiptir um tíðni (bandmap, kallmerkjareitur, fjölvi) fær stöðin réttu millitíðnina.
- **SDR sulla IF della radio** (SDR á millitíðni stöðvarinnar) (sjálfgefið kveikt): SDR-tækið sem er tengt á millitíðni transverters stöðvarinnar gerir sama frádrátt, RF − sveifill: með 144,350 MHz og sveifli á 116 MHz fer SDR-tækið á 28,350 MHz, ekki á 144,350.
- **Sull'SDR** (Á SDR-tækinu): SDR-tæki sem tekur á móti á bak við eigin transverter (gengur fyrir reitnum hér að ofan).
- **Oscillatore sopra** (Sveifill fyrir ofan): fyrir transvertera þar sem raunveruleg tíðni er sveifill mínus millitíðni. Í töflunni eftir tíðnisviði er það reiturinn **sopra** (ofan).

### Tafla eftir tíðnisviði: transverter, magnari og PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Stillingar › Stöð, keyer og hljóð… › Transverter › Tafla eftir tíðnisviði…) hefur eina línu fyrir hvert tíðnisvið. Þegar skipt er um tíðnisvið tekur rétta línan sjálfkrafa gildi. Tíðnisvið sem þú snertir ekki vinnur eins og áður: stöðin bein, almennar stillingar magnara og PTT-tíma.

| Dálkur | Hvað hann gerir |
|---|---|
| Radio (Stöð) | bein, eða með transverter |
| Oscillatore (MHz) (Sveifill (MHz)) | sveifill transvertersins á því tíðnisviði (t.d. 116 fyrir 144 MHz úr 28 MHz) |
| sopra (ofan) | sveifillinn er fyrir ofan: raunveruleg tíðni er sveifill mínus millitíðni |
| ampli (magnari) | hak tekið af = magnarinn vinnur ekki á því tíðnisviði |
| W max (W hám.) | hámarksafl úr stöðinni: áminning þegar þú kemur á tíðnisviðið, úr forritinu eða af framhlið stöðvarinnar, og við tengingu. Forritið stillir það ekki |
| ritardo PTT (ms), coda PTT (ms) (PTT-töf (ms), PTT-eftirhald (ms)) | tómt = almennu gildin |
| preampl. sul palo (formagnari á mastri) | PTT er lokað á undan merkinu að minnsta kosti þann tíma sem stendur í **Ritardo minimo col preamplificatore** (Lágmarkstöf með formagnara) |

**Ritardo minimo col preamplificatore** (Lágmarkstöf með formagnara) er efst í sama glugga: sjálfgefið 200 ms, frá 50 til 1000. Gildir fyrir CW, tal, RTTY og stafræna hætti. Ef stöðin þyrfti með þeim sveifli að fara á ómögulega tíðni segir forritið frá því, sendir ekki og breytir engu: tíðni, sendingarháttur og kallmerki haldast eins og áður. Þetta gildir líka fyrir spot, sked og QSO «Da finire» (Ólokið).

**Tvö tíðnisvið með sömu millitíðni** (til dæmis 432 með sveifli 404 og 1296 með 1268, bæði úr 28 MHz): þegar farið er af öðru á hitt er stöðin kyrr, en magnari og SO2R-tæki fylgja raunverulega tíðnisviðinu. Ef magnarinn þarf að fara í STBY skipta loftnet og transverterar sem SO2R-tækið stýrir ekki fyrr en eftir staðfestinguna. Ef staðfestingin berst ekki lest þú «Magnarinn staðfestir ekki STBY: loftnet og transverterar (SO2R) haldast á fyrra tíðnisviði. Ekki senda».

### Vitar (beacons)

Í **Impostazioni › Radio, keyer e audio…** (Stillingar › Stöð, keyer og hljóð…) lokar reiturinn **Beacon** (Viti) (sjálfgefið kveikt) fyrir sendingu á vitasviðunum: 144,400–144,500, 432,400–432,490 og 1296,800–1296,994 MHz (raunveruleg tíðni, líka með transverter). Það má fara þangað og hlusta til að prófa tíðnina; ef reynt er að senda (fjölvi, CW, tal, TUNE) birtist viðvörun og stöðin fer ekki í sendingu.

### PTT og tafir

| PTT | Hvernig |
|---|---|
| cat | CAT-skipun til stöðvarinnar |
| dtr / rts | lína á **Porta PTT** (PTT-tengi); tómt = CW-tengið ef CW er á DTR/RTS (t.d. DTR = CW, RTS = PTT), annars CAT-tengið |
| vox | engin skipun frá forritinu |

| Töf | Sjálfgefið | Hvað hún gerir |
|---|---|---|
| Ritardo PTT → CW (Töf PTT → CW) | 50 ms | bið milli PTT og fyrsta CW-tákns (stöð og liði magnarans) |
| Ritardo PTT → RTTY (Töf PTT → RTTY) | 150 ms | mark-tónn (AFSK) eða PTT inni á mark (FSK) á undan fyrsta tákninu |
| Ritardo PTT → voce (Töf PTT → tal) | 100 ms | í fjölvaglugganum; aðeins sá hluti sem PTT hefur ekki þegar beðið er talinn |
| Coda del PTT (PTT-eftirhald) | 30 ms | PTT helst inni eftir lok skilaboðanna |

Töf og eftirhald má stilla fyrir hvert tíðnisvið í **Tabella per banda…** (Tafla eftir tíðnisviði…); þar sem formagnari er á mastrinu fer töfin ekki niður fyrir valið lágmark.

**PTT ekki sleppt.** Hátíðni í USB-snúrunni, eða CAT sem dettur út meðan þú sendir, getur skilið stöðina eftir í sendingu. Ef forritið biður um að fara aftur í móttöku og fær enga staðfestingu birtist í rauðu við hlið tíðninnar **«PTT ekki sleppt: athugaðu stöðina»** og skipunin er endurtekin á hverri sekúndu þar til stöðin svarar; **Esc** reynir strax aftur. Textinn hverfur sjálfkrafa. Ef þetta gerist oft skaltu setja ferrít á snúrurnar.

**Hámarkstími sendingar** (sjálfgefið 120 sekúndur, kafli 15): ef skilaboð eða PTT sem forritið stýrir eru lengur í loftinu stöðvast sendingin, sjálfvirkt CQ meðtalið; viðvörun kemur 10 sekúndum áður. Talningin byrjar aftur við hver skilaboð og hvern staf sem skrifaður er í beinni sendingu. Hljóðneminn og lykill stöðvarinnar eru ekki snert.

**Vörður.** Með forritinu fer annað YA-CONTEST-ferli í gang, án glugga. Ef forritið hrynur eða er þvingað til að loka á meðan það sendir setur vörðurinn stöðina strax aftur í móttöku; ef forritið frýs gerir hann það eftir 5 sekúndur. Í móttöku gerir hann ekkert og hann lokast með forritinu. Ef notað er raðtengi og forritið er alveg frosið getur hann aðeins gripið inn í eftir að þú lokar því úr Verkefnastjóra (Task Manager). Með IP-TRX-CTRL sér þjónninn um þetta.

> ⚠ Varúð: Þessar varnir hafa ekki verið prófaðar með raunverulegum stöðvum, og þær geta ekkert gert ef stöðin hlustar ekki lengur á tölvuna: hafðu rofa stöðvarinnar eða magnarans innan seilingar.

### TUNE

Hnappurinn **TUNE** sendir burðarbylgju í þann sekúndufjölda sem tilgreindur er í **TUNE (secondi)** (TUNE (sekúndur), sjálfgefið 5, frá 1 til 60). Ýttu aftur á TUNE, eða Esc, til að stöðva. TUNE fer ekki í gang á meðan skilaboð eru send; CW-fjölvi á DTR/RTS sem ýtt er á meðan á TUNE stendur fer af stað þegar því lýkur.

| Sendingarháttur | Hvað er sent |
|---|---|
| CW, SSB | stöðin fer í CW með lykilinn niðri; með hljóð-keyer samfelldur tónn á CW-tónhæðinni, stöðin helst í SSB |
| aðeins CW um CAT | föst burðarbylgja í RTTY, á mark, með PTT |
| RTTY | í AFSK aðeins mark-tónninn; í FSK PTT inni með línuna í hvíld á mark |

Að stillingu lokinni fer stöðin aftur í fyrri sendingarhátt.

### Magnarar

Hlutinn **Amplificatore** (Magnari) í stöðvarglugganum:

| Gerð | Tenging |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM serie S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, eða net |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, eða net |
| FlexRadio PowerGenius XL | net |

Staðan birtist í stikunni neðst: OPER/STBY/TX, tíðnisvið, afl, SWR, hitastig og hugsanleg bilun (með ⚠, í viðvörunarlit). **Smellur** á stöðuna: OPER/STBY. **Ctrl+smellur**: endurstilling viðvarana. Með **Banda automatica** (Sjálfvirkt tíðnisvið) fylgir magnarinn tíðnisviði stöðvarinnar, aldrei á meðan sent er. Með SPE Expert opnar **hægri smellur** spjald hans.

**Pannello SPE Expert** (SPE Expert-spjald) (Impostazioni › Pannello SPE Expert… (Stillingar › SPE Expert-spjald…)): OPER, STBY, TUNE, loftnet, inngangur, afl L/M/H, skjálýsing, hnappur til að slökkva, og mælarnir: afl, SWR loftnets og á undan ATU, spenna, straumur, hitastig. Í sendingu virka aðeins STBY og lýsingin; TUNE aðeins í STBY. Ef magnarinn sýnir ekki áhrif hnapps segir forritið frá því og endurtekur hann ekki: líttu á skjáinn. Með Taurus 1.0K eru aðeins OPER/STBY, lýsing og mælar. Spjaldið er tekið af með **Pannello SPE Expert** (SPE Expert-spjald) í hlutanum Amplificatore (Magnari).

**Accendi…** (Kveikja…) kveikir á Expert úr tölvunni, aðeins með USB-kaplinum og eftir staðfestingu. Ekki um net, ekki með RS-232, ekki með Expert 1K-FA né Taurus 1.0K.

> ⚠ Varúð: Aldrei hefur verið prófað að kveikja úr tölvunni á raunverulegum magnara.

> ⚠ Varúð: Samskiptareglur magnaranna hafa verið prófaðar með hermum sem byggðir eru á opinberu skjölunum, ekki á raunverulegum magnara. Nánar í `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Tíðnisvið magnarans

Magnarinn vinnur aðeins á **leyfðum** tíðnisviðum: þeim sem gerðin nær yfir, að frádregnum þeim sem þú útilokar í **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Stillingar › Stöð, keyer og hljóð… › Magnari › Tíðnisvið útilokuð fyrir magnarann) (til dæmis 6 m án loftnets, eða 60 m ef þú vilt ekki magnarann þar: á Italab fara 60 m í gegnum 40 m-síuna og það er þitt val). Tíðnisvið án haksins **ampli** (magnari) í **Tabella per banda…** (Tafla eftir tíðnisviði…) er líka útilokað.

| Gerð | Tíðnisvið |
|---|---|
| ACOM S-röð, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, 60 m meðtalin |
| ACOM 2000A | 160–10 m, án 60 og 6 m |
| PowerGenius XL | 160–6 m, án 60 m |

Þegar stöðin fer á tíðnisvið sem er ekki leyft, fer eftir **Fuori dalle bande ammesse** (Utan leyfðra tíðnisviða):

- **STBY automatico** (Sjálfvirkt STBY) (sjálfgefið): magnarinn fer í STBY og sent er án hans; engin tíðnisviðsskipun á það svið. Fyrir hverja sendingu forritsins (CW, RTTY, tal, CW-lyklaborð) bíður forritið eftir að magnarinn staðfesti STBY: ef hann staðfestir það ekki innan einnar sekúndu er ekki sent. Á leyfilegu tíðnisviði bíður það líka í allt að eina sekúndu eftir að magnarinn staðfesti tíðnisviðið: ef hann staðfestir það ekki setur forritið hann í STBY og sendir aðeins með stöðinni.
- **Blocca la trasmissione del programma** (Loka fyrir sendingu forritsins): ekkert PTT fyrr en þú ert aftur á leyfðu tíðnisviði.
- **Solo avviso** (Aðeins viðvörun).

Með **Rimetti OPER** (Endurheimta OPER) fer magnarinn sjálfur aftur í OPER þegar komið er aftur á leyfilegt tíðnisvið, en aðeins ef forritið setti STBY, án viðvörunar og eftir að magnarinn hefur staðfest rétt tíðnisvið. Aldrei skipanir um tíðnisvið, STBY eða OPER meðan sent er. Skipti um tíðnisvið eða STBY sem beðið er um í sendingu fara af stað um leið og komið er aftur í móttöku.

Tíðnisvið keppninnar **loka aldrei** fyrir magnarann: utan keppni er líka unnið fyrir viðurkenningar, WARC og 60 m meðtalin. Með **Avvisa quando la banda non è del contest aperto** (Vara við þegar tíðnisviðið er ekki í opinni keppni) birtist aðeins viðvörun.

> ⚠ Varúð: Forritið stjórnar aðeins sendingum sem fara í gegnum það. Fótrofa-PTT, VOX eða lykill tengdur stöðinni, og magnarar sem fylgja stöðinni sjálfir (CAT, BCD, Flex), sleppa undan stjórninni: forritið getur aðeins sett magnarann í STBY. Eftir skipti á tíðnisviði skaltu bíða þar til þú lest STBY áður en þú ýtir á PTT. Örugg lokun krefst vélbúnaðar (til dæmis INHIBIT-línunnar á KPA500 og KPA1500).

#### ACOM 2000A: upphitun, háspenna og «svarar ekki»

Við ræsingu hitna lampar 2000A í **2,5 mínútur** (ACOM-handbók, gr. 4.1; skemur ef kveikt er aftur innan mínútu frá því slökkt var). Á meðan er magnarinn í STBY og aðeins sent með stöðinni.

- Í neðstu stikunni birtist **RISCALDAMENTO 2:13** (upphitun) með niðurtalningu. Niðurtalningin byrjar við skilaboð magnarans «kveikt», eða við kveikjupúlsinn sem forritið sendir.
- **OPER er læst** þar til magnarinn staðfestir háspennuna: skilaboðin «HV ON», skipti í OPERATE, eða mæld háspenna yfir 1000 V. Ef niðurtalningin nær núlli án staðfestingar sýnir stikan **RISCALDAMENTO: attesa alta tensione** (upphitun: beðið eftir háspennu) og OPER er áfram læst. Smellur á OPER sýnir ástæðuna.
- Ef forritið tengist 2000A sem er þegar í gangi berst háspennan á nokkrum sekúndum úr mælingunum (parið «pl» í raðmælingunum). Þar til hún berst sýnir stikan **HV non confermata** (HV ekki staðfest).
- Eftir að slökkt er (skipun eða hnappur á fjarstýringu) birtist **RAFFREDDAMENTO** (kæling) með liðnum mínútum: vifturnar snúast þar til magnarinn slekkur á sér sjálfur.

**Amplificatore non risponde: è acceso?** (Magnarinn svarar ekki: er kveikt á honum?) Ef magnarinn (ACOM S eða 2000A) sendir ekkert í 5 sekúndur birtist þessi viðvörun. Ef forritið getur kveikt á honum (DTR/RTS-línur, sjálfgefið báðar) hefur viðvörunin hnappinn **Accendi** (Kveikja): hann sendir púlsinn á DTR/RTS-línum tengisins (3 sekúndur fyrir 2000A, 1 fyrir S). Samskiptaregla 2000A hefur enga kveikjuskipun: það þarf kapal sem leiðir DTR/RTS að kveikjuinnganginum. Meðan magnarinn þegir kveikir líka **smellur á stöðu** magnarans á honum í stað þess að gera OPER/STBY. Eftir að slökkt er með skipun birtist viðvörunin ekki, en smellurinn til að kveikja virkar áfram.

**Villuboð 2000A.** Magnarinn sendir villur sem númer (Exx) og færibreytu. Hvorki samskiptareglan né opinbera handbókin segja hvaða texti svarar til hvers númers, svo stikan sýnir «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Villa Exx (færibreyta yy): skilaboðin eru á skjá ACOM-fjarstýringarinnar). Raunverulegi textinn er á skjánum. Hér á eftir eru skilaboðin úr töflu 8-1 í handbók ACOM 2000A (júlí 2020), þýdd, með ráðlögðu úrræði. Viðvaranirnar V1–V4 (fjarlægðu örvun, of mikil örvun, notendagögn töpuð, rafhlöðuviðvörun) hafa þegar sitt eigið heiti.

| Skilaboð á skjánum | Á íslensku | Hvað á að gera |
|---|---|---|
| ADC - OVERFLOW | A/D-breytir yfir kvarða | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | bilun í loftnetsstýrieiningu | athugaðu kapalinn milli INTERFACE-tengisins og loftnetseiningarinnar |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | loftnetsliði lokaður (eða opinn) þegar hann ætti ekki að vera það | CTR |
| ARC FAULT | neistaflug (ljósbogi) | reyndu aftur; athugaðu kapal, rofa, loftnet og jarðtengingu (lausar snertur, einangrun) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | sjálfvirk vörn: örvun fjarlægð | örvunin var ekki fjarlægð innan 10 s frá «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | bilun í tíðnisviðsrofa | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | bilun eða of lág forspenna | SP5; CTR |
| CAT CONNECTION FAULT | bilun í CAT-tengingu | athugaðu CAT-kapalinn og CAT-stillingar magnara og stöðvar |
| COVER INTERLOCK OPEN | öryggisrofi loksins opinn | athugaðu lokið; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF á röngum tíma | afl spanað frá nálægum sendi? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | örvunartíðni utan sviðs | athugaðu tíðni stöðvarinnar; SP5 |
| DRIVE POWER TOO HIGH | of mikil örvun | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | of mikill skjágrindar- / forskautsstraumur | RPA |
| FREQUENCY VIOLATION | tíðni ekki leyfð | söluaðili þarf að opna fyrir það tíðnisvið (leyfi) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | útblástursloft fremri / aftari lampa of heitt | loftinntök (að aftan) og útblástur (ofan við lampana) laus; RPA |
| G1: EXCESSIVE GRID CURRENT | of mikill stýrigrindarstraumur | RPA |
| G2: CURRENT TOO HIGH | of mikill skjágrindarstraumur | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | bilun í skjágrindarrás | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | skjágrindarspenna of há / lág | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | glóðarstraumur / glóðarspenna utan marka | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | glóðarþræðir kveiktir áður en biðtími hófst | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | háspenna of há / lág | RETE |
| HV TOO LOW AT POWER ON | of lág háspenna við ræsingu | athugaðu tengingu spennisins (ACOM-handbók, gr. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | skjágrindar- / stýrigrindar- / forskautsstraumur til staðar þegar hann ætti að vera núll | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | inngangsliði lokaður þegar hann ætti að vera opinn | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | bilun í LOAD- / TUNE-þétti | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | vistuð gögn töpuð: athugaðu rafhlöðuna | ACOM-handbók, gr. 8.2 |
| LOW BATTERY DATA IS IN DANGER | lítil hleðsla á rafhlöðu, gögn í hættu | ACOM-handbók, gr. 8.2 |
| LOW AIRFLOW | ónógt loftflæði | loftinntök laus; RPA |
| LOW GAIN | lítil mögnun | RPA; athugaðu kapalinn milli útgangs stöðvarinnar og inngangs magnarans |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | árekstur í örgjörva / bilun í QSK | SP5 (fyrir QSK líka CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | mótorspenna of há / lág | RETE (of lág: athugaðu líka spenninn) |
| REFLECTED POWER TOO HIGH | of mikið endurkastað afl | athugaðu kapal, rofa, loftnet og jarðtengingu; stilltu loftnetið á lægsta SWR eða notaðu aðlögunarbúnað; reyndu annað loftnet; RF spanað frá nálægum sendi? |
| REMOVE AND REDUCE DRIVE POWER | fjarlægðu og minnkaðu örvunina | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF á forskauti / á grind þegar það ætti að vera núll | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | skjáspenna til staðar áður en biðtími er liðinn | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | innri aflgjafi utan marka | RETE |

Skammstafanir: **SP5** = slökktu á magnaranum í 5 mínútur og reyndu aftur; **RPA** = minnkaðu örvun stöðvarinnar og gerðu AUTO TUNE; **RETE** = athugaðu netspennuna og að hún passi við spennuvalið; **CTR** = athugaðu stýrikapalinn frá stöðinni að KEY-IN-inngangi.


### Snúningsmótorar

Einn til fjórir snúningsmótorar, í **Stillingar › Snúningsmótorar loftneta…**. Mótorinn sem stilltur var í eldri útgáfum verður sjálfkrafa snúningsmótor 1. Án snúningsmótora er aðalglugginn óbreyttur.

| Gerð | Tenging |
|---|---|
| YA-ROT á þessari tölvu | UDP-skipanir á tengi 12000 og staða send til baka á 12001 (í YA-ROT þarf hlustunin «PstRotator» að vera virk) |
| YA-ROT-þjónn á neti | rotctld-samskiptaregla: tengi 4533 fyrir fyrsta mótorinn, 4534 fyrir annan… |
| Fjarstöð (IP-TRX-CTRL) | snúningsmótor 1–4 á þjóninum, eða allir saman, um sömu tengingu og stöðin (þjónn 0.6.5 eða nýrri) |
| Hamlib | Hamlib-gerð snúningsmótorsins og tengi |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | raðtengi |
| PstRotator | UDP-skipanir (sjálfgefið 127.0.0.1:12000) |
| N1MM-snið | UDP, tengi 12040 |

**Fyrir hvern snúningsmótor**: nafn, litur (vísir og geislablað á kortinu), **tíðnisvið sem hann þjónar** (ekkert hakað = öll), breidd geislablaðs, tvíátta loftnet, leiðrétting á aflestri, **hliðrun** þegar þeim er snúið saman (180 = loftnet fest öfugt), hæðarhorn (ef mótorinn ræður við það). **Rampinn** lætur mótorinn fara mjúklega af stað og stöðvast mjúklega: 50% hraði, svo 75%, svo 100%, og öfugt áður en komið er á áfangastað, með valfrjálsum sekúndufjölda fyrir hvern kafla. Hann virkar með Yaesu GS-232B og með rotctld (YA-ROT server): aðrar stýringar hafa enga hraðaskipun. Geislablaðið er notað fyrir kortið, viðvörunina «utan geislans» og sjálfvirka snúninginn; frá 50 MHz og upp, þegar VHF-einingin er opin, gildir breiddin fyrir hvert tíðnisvið sem skráð er í einingunni.

**Spjald.** Ein lína undir rönd stöðvarinnar: til vinstri mótorinn sem er stýrt (**Allt** = mótorar tíðnisviðsins sem er í notkun; þegar skipt er um tíðnisvið er farið aftur á Allt og ekkert loftnet hreyfist), gráðurnar sem slá má inn handvirkt (með hæðarhorni: `120/35`), **±°** (skref upp á 1, 2, 5 og 10 gráður í báðar áttir: smellir í röð leggjast saman), **→ DX**, **LP** (lengri leiðin), **⟲** og **⟳** (frjáls snúningur) og **STOP**; síðan reitur fyrir hvern mótor með áttavitarós, stöðu, áfangastað og, ef þeir eru fleiri en einn, eigin **→ DX** og **STOP**. Ef enginn mótor þjónar tíðnisviðinu sem er í notkun segir spjaldið frá því. Slökkt er á því á flipanum **Valkostir**. Með **frjálsum snúningi** snýst loftnetið í þá átt þar til þú ýtir á STOP, eða að endastoppi eða jaðri bannaðs geira; það þarf mótor sem gefur upp stöðu sína. Frá 50 MHz og upp birtist við hliðina á STOP viðvörun þegar innslegin stöð er utan geislans, eða stefnan sem VHF-einingin mælir með: **Snúa** færir loftnetið þangað. Sé **Hvassviðri** virkt í valkostunum (sjálfgefið er slökkt) les forritið vindinn frá Open-Meteo á stundarfjórðungs fresti og leggur til, yfir mörkunum, að loftnetið sé stillt eftir vindstefnu; það hreyfir það ekki sjálft. Ef hlustunarhringur VHF-einingarinnar stöðvast af því að þú snerir loftnetinu á annan hátt birtist **Hringur í bið** með **Halda áfram** og **Aftur í …°**: loftnetið hreyfist aðeins við smellinn.

| Hnappur | Hvað hann gerir |
|---|---|
| Alt+L / Alt+Shift+L | snýr mótorum tíðnisviðsins að stöðinni í kallmerkjareitnum / lengri leiðin |
| Ctrl+Shift+B | **stöðvar alla snúningsmótora** |

Eftir **STOP** segir forritið «fermo» (stopp) aðeins þegar það sér að loftnetið er stopp. Ef STOP berst ekki endurtekur það skipunina í tvær mínútur og segir þér frá því; ef loftnetið snýst enn eftir þrjú STOP skaltu taka strauminn af stýringunni. EasyComm I hefur enga STOP-skipun.

**Bannaðir geirar.** Þeir eru skrifaðir einn í línu, í gráðum og réttsælis, með nafni ef þú vilt: `120-150 tetto del vicino`. Öðru bili í sömu línu, eða nafni sem inniheldur tvær tölur tengdar með bandstriki (`casa 12-14`), er hafnað. Fyrri rithátturinn, án nafna og með semíkommu (`300-20; 90-110`), gengur enn. Þeir sjást í rauðu á áttavitarósunum og á kortinu (tekið af á flipanum **Valkostir**), og hlustunarhringurinn sleppir áföngum sem lenda innan þeirra. Mótorinn fer ekki þangað og velur, sé honum stýrt beint, leið sem liggur ekki um þá; sé hún ekki til hreyfist hann ekki og forritið segir hvaða geiri kemur í veg fyrir það. Með YA-ROT, PstRotator, N1MM-sniðinu og fjarþjóninum er aðeins áfangastaðurinn athugaður, því þau ráða leiðinni sjálf.

**Öryggi.** Ef mótorinn hefur fengið skipun en staðan breytist ekki í 10 sekúndur, eða hann snýst lengur en 120 sekúndur, stöðvar forritið hann og varar við (**Snúningsmótor fastur** og **Lengsti snúningur**, 0 = slökkt á eftirliti). Til þess þarf mótor sem segir stöðu sína.

Eftir öryggisstöðvun hreyfa sjálfvirkur snúningur, Tunglið og hlustunarhringurinn þann mótor ekki framar fyrr en þú snýrð honum handvirkt í fyrsta sinn; STOP nægir ekki. Forritið minnir á það: «Snúningsmótor …: stöðvaður af öryggisástæðum. Prófaðu fyrst að snúa honum handvirkt».

Ef snúningsmótorinn fer alls ekki af stað getur skipunin hafa glatast: forritið endurtekur hana tvisvar, með viðvörun, áður en það stöðvar hann. Heildartíminn fram að stöðvun er sá sami.

> ℹ Mikilvægt: STOP og eftirlit forritsins koma ekki í stað endarofa snúningsmótorsins.

**Sjálfvirkur snúningur** (flipinn **Valkostir**): valið er sérstaklega fyrir HF, fyrir 50 og 70 MHz og frá 144 MHz og upp, á milli **aldrei**, **aðeins ef utan geislans** og **alltaf**. Á HF er sjálfgefið **aldrei**, og þeir sem höfðu kveikt á honum áður halda honum frá 50 MHz og upp. Þegar lokator stöðvarinnar í kallmerkjareitnum er þekktur (skrifaður, úr call history eða úr KST-spjallinu) snýst mótorinn að henni eftir 1,2 sekúndur án innsláttar; hann hreyfist ekki fyrir mun undir 3°. Á meðan þú kallar CQ (RUN) snýst loftnetið aldrei sjálft, á engu tíðnisviði: «utan geislans» birtist með **Snúa** (á HF aðeins ef kveikt er á sjálfvirkum snúningi fyrir það tíðnisvið). Á meðan þú sendir, líka með PTT haldið inni handvirkt, fer hann ekki af stað. Eftir STOP eða handvirka skipun (gráður, **→ DX**, frjáls snúningur) fer loftnetið ekki aftur af stað sjálft fyrir þá stöð, ekki einu sinni þótt þú leiðréttir kallmerki hennar: spjaldið skrifar «… er í 45°: utan geislans» með **Snúa**, og sjálfvirki snúningurinn heldur áfram með næstu stöð. Hann fer heldur ekki af stað fyrir stöð sem tekin er aftur upp úr QSO «Da finire» (Ólokið). Frá 50 MHz og upp er stefnan óþekkt ef lokator vantar. Í keppnum um Tunglið snýst loftnetið aldrei sjálft: þar er hnappurinn **Tunglið** á mótoraspjaldinu. Með einum smelli eltir loftnetið Tunglið, í áttarhorni og, ef mótorinn ræður við það, í hæðarhorni, og færist á 2° fresti (skrefið og lágmarkshæðarhornið eru í valkostunum); sé Tunglið lágt á lofti bíður það eftir að það rísi. STOP, eða hvaða önnur skipun til mótorsins sem er, slekkur á eltingunni. Hnappurinn birtist í keppnum með EME eða MOON í nafninu, eins og ARRL EME.

**Snúningssvið og yfirskörun.** Upphaf og endi snúningssviðsins eru sjálfgefið 0 og 360°. Sumir snúningsmótorar snúast lengra en heilan hring, upp í 450° (t.d. Yaesu G-450/G-800/G-1000 með GS-232, margir SPID): með **Endi snúningssviðs** yfir 360 fer forritið **stystu leið** frá núverandi stöðu. Ef loftnetið er á 400° (þ.e. 40° í yfirskörun) og þú biður um 30° fer mótorinn á 390° í stað þess að fara 370° til baka; frá 350° í átt að 10° fer hann um norður og stoppar á 370°. Gildir fyrir GS-232, SPID, EasyComm og Hamlib (athugaðu að gerðin taki við meira en 359°). **Um norður (endastopp í suðri)** er fyrir mótora sem fara yfir norður; yfirskörun þeirra er í suðri og er skráð í **Yfirskörun í suðri** (SPID, EasyComm og Hamlib; ekki GS-232). Leiðsögnin um stillingarnar spyr um endastopp, yfirskörun og geira fyrir hvern mótor, og hefur **Prófun: snúa um 10°**, sem fer aðeins af stað við smell. YA-ROT, PstRotator og fjarþjónninn sjá sjálf um snúningssviðið.

### SO2R: OTRSP-tæki

YA-CONTEST stýrir SO2R-rofum með samskiptareglunni **OTRSP** (Open Two Radio Switching Protocol frá K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI og svipuðum. Stillt í **Impostazioni › Radio, keyer e audio › SO2R** (Stillingar › Stöð, keyer og hljóð › SO2R).

| Reitur | Sjálfgefið | Hvað hann gerir |
|---|---|---|
| Dispositivo (Tæki) | ekkert | OTRSP |
| Porta COM del dispositivo (COM-tengi tækisins) | | raðtengi rofans (líka sýndartengi) |
| Velocità (Hraði) | 9600 | 9600 8N1 samkvæmt samskiptareglunni |
| Cuffie (Heyrnartól) | aðeins stöðin með fókus | mónó (RX1/RX2), steríó með stöð 1 vinstra megin (RX1S/RX2S), öfugt steríó (RX1R/RX2R) |
| Banda al dispositivo (Tíðnisvið til tækisins) | slökkt | við hvert skipti á tíðnisviði sendir BAND1 og AUX1 með Yaesu BCD-kóðanum (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), fyrir aukaútganga sem eru notaðir sem tíðnisviðsafkóðari |

Hvað forritið gerir:

- Við ræsingu spyr það um nafn og fastbúnað (**?NAME**, **?FW**) og sýnir þau í stikunni; sum tæki svara ekki, og skipanirnar fara samt. Svo sendir það **TX1** og val heyrnartóla fyrir stöðina með fókus.
- **Fyrir hverja sendingu** forritsins (CW, RTTY, tal, TUNE) færir það sendifókusinn á stöðina sem sendir (TX1/TX2) og bíður 20 ms eftir liðunum. **Aldrei í sendingu**: skipuninni er hafnað.
- Heyrnartólin fylgja stöðinni með fókus, á valinn hátt. Ef tækið getur ekki steríó, eða öfugt steríó, notar það það sem það getur (regla samskiptareglunnar).
- Ef tækið biður um að sending sé rofin (atburðurinn **$AB**, til dæmis af því að þú skiptir um stöð á spjaldi þess meðan PTT var á) rýfur forritið hana.
- PTT og CW geta farið um RTS- (PTT) og DTR-línu (CW) sama tengis: veldu það tengi fyrir PTT (rts) og fyrir CW (dtr) í flipanum **Trasmissione** (Sending).

**Prova manuale** (Handvirk prófun): hnappurinn **Prova manuale…** opnar spjald með TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, útganginum AUX1 og fyrirspurnunum «?» (ping), ?NAME, ?FW, ?TX og ?RX. Fyrir neðan er annáll þess sem fer um tengið. Notar tækið sem þegar er í gangi, eða opnar tengið sem er valið í glugganum.

> ⚠ Varúð: Í dag stýrir YA-CONTEST **aðeins einni stöð**: fókusinn er alltaf á stöð 1, og stöð 2 er aðeins hægt að prófa úr handvirka spjaldinu. Fyrir fullt SO2R vantar seinni stöðina (CAT), seinni innsláttarlínuna, lyklana til að skipta um fókus og steríó (eins og Ctrl+Alt í DXLog) og víxlað CQ milli stöðvanna tveggja. Samskiptareglan var prófuð með hermdu tæki, ekki með alvöru rofa.

## 11. Cluster og spot

Í **Impostazioni › Rete…** (Stillingar › Net…), hlutanum **Cluster / RBN / skimmer**, velur þú hnút af listanum: 58 opnir hnútar með CW/RTTY-skimmer (skráin `data/clusters.csv`), fyrst RBN-þjónarnir, síðan ítölsku hnútarnir, þeir evrópsku og afgangurinn af heiminum. Við hlið heitisins er tegund skimmersins. Eða veldu annað af tveimur **indirizzi tuoi** (eigin vistföngum, host:port). Með **Connetti all'avvio** (Tengjast við ræsingu) tengist forritið með kallmerkinu þínu; sjálfgefið er slökkt á því. Ef clusterinn sendir ekkert í 15 mínútur tengist forritið sjálfkrafa aftur og segir frá því í stikunni neðst.

| Starfsemi | Ráðlagður hnútur |
|---|---|
| CW-keppni | nálægur hnútur með CW-skimmer |
| RTTY-keppni | `telnet.reversebeacon.net:7000`, eða cluster með RTTY virkt (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

Í keppni er RBN-straumurinn hundruð spota á mínútu: betra er að nota nálægan hnút með síum á þjónsmegin. Síuskipanirnar eru í `docs/CLUSTER.md`.

### Bandmap

Spjaldið **Bandmap e cluster** (Bandmap og cluster) sýnir spot á núverandi tíðnisviði á sinni tíðni, án takmörkunar á fjölda (spot hverfur aðeins þegar það rennur út, sjálfgefið eftir 30 mínútur), á lóðréttri stiku eins og í QARTest:

- **stika til vinstri** með tíðnunum; **smellur á stikuna**: stöðin fer á þá tíðni (ábendingin undir músinni segir hvert);
- **appelsínugul lína**: tíðni stöðvarinnar; bandmap fylgir henni;
- **merkið «CQ»** með punktalínu (aðeins HF): þar sem þú varst að kalla; smellur fer aftur þangað í RUN, eins og Ctrl+Q;
- **dauft merki «ekki kallað á»**: stöð sem var skrifuð í S&P og yfirgefin áður en kallað var á hana (kafli 5). Það fer ekki í cluster;
- **músarhjól**: flettir um tíðnisviðið; **Ctrl + músarhjól** eða hnapparnir **+ / −** í titlinum: aðdráttur (valið helst);
- merki sem eru nálægt hvert öðru skarast ekki: þau færast eina línu niður, með striki sem bendir á raunverulegu tíðnina;
- í öllum sjálfvirkum uppsetningum er bandmap fyrsti dálkurinn vinstra megin;
- **Ctrl+A**: sýnir eða felur bandmap (í stóru uppsetningunni lokast dálkurinn og dagbókin breikkar);
- í **Impostazioni › Rete…** (Stillingar › Net…), hlutanum **Band map**: **röðin** (tíðnir hækkandi eða lækkandi ofan frá og niður) og **laus svæði**: ef hakað er í reitinn eru þau svæði tíðnisviðsins sem eru minnst 500 Hz (CW, RTTY, stafræn) eða 3,5 kHz (SSB, AM, FM) frá öllum spotum lituð með völdum lit (sjálfgefið gegnsær grænn, #3338B000); bæði gildin eru stillt þar. Þau eru reiknuð eingöngu út frá mótteknum spotum: svæði án spota er ekki endilega laust í loftinu. Á VHF og UHF eru undanskilin tíðnibil vitanna, það sem er utan tíðnisviðsins (146 MHz á 2 m) og, í tali, neðri hlutinn með CW og EME (undir 144,150). Frá 50 MHz og upp fer fjarlægðin í tali eftir styrknum sem sést á rófinu: 3 kHz frá veikum röddum, allt að 10 kHz frá mjög sterkum. Ef sjálfvirka CQ-ið fer af stað nálægt kalltíðninni (t.d. 144,300) birtist viðvörun, en CQ-ið fer samt af stað. Í sama hluta velur þú **hve lengi spot haldast**, frá 5 til 240 mínútna: einn tími fyrir þau sem fólk skrifar (cluster og spjall) og annar fyrir þau sjálfvirku (RBN og skimmer), sjálfgefið 30 og 30. Sami tími gildir í panadapternum. Ef band map er of full með RBN skaltu lækka þann síðari;

- litir eins og í N1MM: í grænu þeir sem gefa minnst tvo ólíka margfaldara, í rauðu þeir sem gefa einn, í ljósbláu ný, í gráu og yfirstrikaðar tvítekningar; í daufu gráu (ekki yfirstrikaðar) stöðvar sem reglurnar leyfa þér ekki að hafa samband við (ARRL DX frá Ítalíu: þær sem eru ekki W/VE). Þær haldast sýnilegar, teljast uppteknar tíðnir í lausu bilunum fyrir CQ og Ctrl+Upp/Niður hoppar yfir þær; staðan er endurreiknuð út frá dagbókinni við hverja breytingu, eftir tíðnisviði og sendingarhætti; Margfaldarar eru áberandi: kallmerki á heilum grænum eða rauðum grunni.
- **athugasemd spotsins skiptir máli**: forritið les úr henni þau skiptagildi sem opna keppnin þarf og notar þau til að segja hvort spotið sé margfaldari. Það þekkir IOTA-tilvísanir («IOTA EU-123», «EU123», «EU-123 Isle of X»), lokatora («JN61FW»; með tveimur lokatorum á forminu «IO91<ES>JN70» gildir sá seinni, sá sem spotaða stöðin hefur), CQ-svæði («Z14», «zone 14», «CQZ 14») og ITU-svæði («ITU 28»), kóða úr listum keppninnar (héruð, fylki Bandaríkjanna, VE-fylki, deildir…) þegar aðeins einn er í athugasemdinni eða lykilorðið stendur þar («PROV NA», «STATE IN», «DOK P03»). Algeng orð sem líkjast kóðum (IN, OR, ME, NA, TO…) gilda aðeins á eftir lykilorðinu. Það sem spot sagði er áfram þekkt fyrir stöðina jafnvel þegar seinna spot kemur án athugasemdar (t.d. frá RBN); ef athugasemdin segir ekkert gilda dagbókin, call history, landið (IOTA) og þekktir lokatorar;
- í IOTA-keppnum stendur lesna tilvísunin við hlið kallmerkisins; ef margfaldarinn hefur þegar verið unninn í sendingarhætti spotsins en vantar í hinum hættinum á sama tíðnisviði birtist **→SSB** (eða **→CW**), og þegar spotið kemur birtast stutt skilaboð neðst («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Þetta gildir um allar keppnir þar sem margfaldararnir telja eftir sendingarhætti;
- spot á tíðnisviðum utan keppninnar eru ekki tekin með; spot í sendingarháttum utan keppninnar eru ekki sýnd (sendingarhátturinn er sá sem tilgreindur er í spotinu, annars er hann leiddur af tíðninni);
- **aðeins eitt sæti**: af hverri stöð er aðeins síðasta spotið eftir á hvert tíðnisvið og sendingarhátt; ef tvö spot eru innan 1 kHz gildir nákvæmari tíðnin. Óviss spot («kannski …») hafa ekki fylltan grunn margfaldaranna;
- **smellur** á spot: QSY, kallmerki í reitinn og skipt yfir í S&P, eins og í N1MM. Stöðin tekur líka **sendingarhátt spotsins**, ef spotið segir frá honum, ef keppnin hefur aðeins einn sendingarhátt, eða ef tíðnin er á skýrum hluta tíðnisviðsins (20 m: CW upp að 14070, SSB frá 14112; 144, 432 og 1296 MHz: CW undir ,150, SSB þaðan og upp), og aðeins ef keppnin gerir ráð fyrir honum; á óvissum hlutum breytist sendingarhátturinn ekki;
- **split og RIT** slökkna þegar farið er á spot, tíðni er skrifuð eða skipt er um tíðnisvið; þegar VFO er snúið haldast þau. Ef athugasemdin segir hvar stöðin hlustar («UP 2», «DN 1», «QSX 14205») sýnir spotið það, og **annar smellur á sama spot kveikir á split** á þeirri tíðni. «UP» án tölu gildir 1 kHz í CW og stafrænum háttum, 5 kHz í tali;
- **Ctrl+↑ / Ctrl+↓**: fyrra eða næsta spot á tíðnisviðinu, og hoppað yfir tvítekningar, spot merkt «kannski …» og þau sem síurnar fela;
- **hægri smellur** á spot: fjarlægja það, eða **… è di…** (… er frá…) til að gefa stöðinni rétta landið (kafli 5);
- **í sendingu** (CW-, RTTY- eða talskilaboð, CW-lyklaborð, PTT lokað, eða stöðin segist vera í TX, líka með PTT hljóðnemans eða fótrofanum) gildir: smellur á spot og kvarðann, Ctrl+↑/↓, smellur á merkin og rófið í panadapternum og QSY sem VHF-einingin biður um **færa ekki stöðina**: aðeins viðvörunin «In trasmissione: QSY bloccato» (Í sendingu: QSY lokað) birtist. Þannig breytir óviljandi smellur ekki tíðninni (og tíðnisviði magnarans eða tíðnisviðsafkóðarans) meðan RF fer út. Hlustunarhringurinn og sjálfvirki snúningurinn stöðvast líka. Ef stöðin virðist alltaf vera í sendingu skaltu slökkva á **Trasmissione letta dalla radio** (Sending lesin úr stöðinni) (kafli 15).

**Síur.** Hnappurinn **Filtri** (Síur) í titli band map opnar valmynd; valið helst milli ræsinga og gildir líka fyrir merkin í panadapternum (og panadapter VHF-einingarinnar) og fyrir Ctrl+↑/↓:

- **Sýna þær sem haft hefur verið samband við á tíðni þeirra**: stöðvar sem haft var samband við í S&P haldast á band map þar sem þú vannst þær, í þann tíma sem valinn er í **Halda þeim sem haft hefur verið samband við í** (sjálfgefið 1 klukkustund). Ef spot frá cluster setur þær annars staðar færast þær strax. QSO sem gerð eru í Run eru ekki merkt: þar er tíðnin þín;
- **Merkja raddir sem sjást á panadapternum (SSB?)**: sjá panadapter;
- **Voci dove c'è un collegato: in grigio («forse…») e saltate con Ctrl+Su/Giù** (Raddir þar sem er stöð sem þegar hefur náðst: í gráu («kannski…») og sleppt með Ctrl+↑/↓): sjálfgefið kveikt;
- **Henda FT8- og FT4-spotum**: sjálfgefið á, fjarlægir spotin sem FT8-skimmerar sumra clustera senda í tugatali á sömu tíðni. Þau þekkjast á sendingarhættinum, athugasemdinni eða tíðninni. Gildir ekki ef þú vinnur á FT8 eða FT4 eða í keppni sem er eingöngu stafræn;
- **Nascondi i doppi** (Fela tvítekningar);
- **Nascondi i già collegati (banda e modo)** (Fela þegar tengdar (tíðnisvið og hamur)): líka stöðvar sem reglurnar leyfðu að tengja aftur;
- **Solo moltiplicatori** (Aðeins margfaldarar);
- **Nascondi oltre 800 km (dai 50 MHz in su)** (Fela lengra en 800 km (frá 50 MHz og upp)): sjálfgefið slökkt; kílómetrunum er breytt í **Impostazioni › Rete…** (Stillingar › Net…). Þeir sem hafa engan þekktan lokator sjást áfram, og sömuleiðis þeir sem hafa skrifað þér í spjallinu eða eiga sked við þig;
- **Un posto solo per stazione, banda e modo; salta gli spot «forse…»** (Aðeins eitt sæti á stöð, tíðnisvið og hátt; sleppir spotum merktum «kannski…»): sjálfgefið kveikt;
- **Andando su uno spot metti la radio nel suo modo (CW, SSB, RTTY)** (Setja stöðina í hátt spotsins þegar farið er á það (CW, SSB, RTTY)): sjálfgefið kveikt;
- **Cambiando stazione spegni split e RIT, e proponi lo split degli spot «UP»** (Slökkva á split og RIT þegar skipt er um stöð, og leggja til split fyrir spot með «UP»): sjálfgefið kveikt;
- **Skimmer: anche chi è in QSO** (Skimmer: líka þeir sem eru í QSO): hvort sýna eigi líka stöðvar sem skimmer þessarar tölvu heyrir svara annarri stöð, án þess að kalla CQ. Valið er sérstaklega **á HF** (sjálfgefið slökkt) og **frá 50 MHz og upp** (sjálfgefið kveikt);
- **Punti minimi** (Lágmarksstig): aðeins spot sem væru minnst svo mörgum stigum virði (stöðvar sem ekki má tengja hverfa);
- **uppsprettur**: spot frá cluster, RBN og skimmer frá cluster, skimmer þessarar tölvu, ON4KST-spjall (aðeins panadapter);
- **Mostra tutto** (Sýna allt) fjarlægir síurnar.
- **Vara við þegar ég er spotaður**: viðvörun þegar kallmerkið þitt birtist í cluster meðan þú kallar CQ, einkum ef tíðnin eða kallmerkið er rangt. Sjálfgefið kveikt. Ef reglur flokksins þíns banna cluster skaltu ekki nota það.

Þegar sía er á er hnappurinn feitletraður og segir hve mörg spot hann felur, t.d. «Filtri (12)». Gráar stöðvar sem ekki má tengja sjást þar til sía fjarlægir þær. Falin spot **teljast samt** sem uppteknar tíðnir í lausu bilunum fyrir CQ: falin tvítekning lætur ekki laust bil birtast þar sem einhver er í loftinu.

Án cluster segir spjaldið «Cluster non collegato: Impostazioni › Rete.» (Cluster ekki tengt: Stillingar › Net.).

**Að senda spot.** Fjölvinn `{SPOT}` (sjálfgefið CW F10) sendir `DX frequenza nominativo` fyrir kallmerkið í reitnum. **Alt+F3** gerir hið sama; þegar reiturinn er tómur sendir það síðasta QSO sem gert var hér, með tíðni **þess**, ef það er innan við 10 mínútna gamalt. **Ctrl+Alt+F3** spotar þig sjálfa(n): í keppnum þar sem forritið veit að það er bannað biður það fyrst um staðfestingu (**Manda lo stesso** (Senda samt) eða **Annulla (Esc)** (Hætta við (Esc))); í hinum athugar þú reglurnar sjálf(ur).

### Opnanir á tíðnisviðum (úr spotum)

**Skoða › Opnanir á tíðnisviðum (úr spotum)…** sýnir fyrir hvert HF-tíðnisvið þessarar vinnustöðvar og hverja heimsálfu hve margar ólíkar stöðvar heyrðust frá þinni heimsálfu síðustu 10 mínútur og þróunina síðustu 3 klst. Með að minnsta kosti 5 stöðvum er tíðnisviðið auðkennt: það er opið. Smellur á tíðnisviðið stillir stöðina þangað. Cluster þarf að vera tengt, helst með RBN.

### Hvar heyrist í mér (RBN)

**Skoða › Hvar heyrist í mér (RBN)…** sýnir hvaða skimmerar heyra CQ-kallið þitt: fyrir hvert tíðnisvið þessarar vinnustöðvar og hverja heimsálfu hve margir þeir eru síðustu 15 mínútur, miðgildi styrks og þróunina síðustu 3 klukkustundir. Fyrir neðan er listi yfir skimmerana, sá sterkasti fyrst. Hann hjálpar við að velja tíðnisvið og loftnet, eða sjá hvort borgar sig að skipta um tíðni. Skimmerar heyra aðeins CW og RTTY, og það þarf cluster-hnút sem sendir RBN-spot.

## 12. Margir stjórnendur

Mörg eintök af YA-CONTEST á neti deila dagbókinni, með sendi-interlock. Þetta er stillt í **Impostazioni › Rete…** (Stillingar › Net…), hlutanum **Multi-operatore (più PC in rete)** (Margir stjórnendur (margar tölvur á neti)).

1. Allar vinnustöðvar opna sömu keppni.
2. Á einni vinnustöð: kveikt á **Collega più postazioni** (Tengja saman vinnustöðvar), **Questa postazione** (Þessi vinnustöð) = principale (aðalstöð).
3. Á hinum: secondaria (aukastöð), með **Indirizzo della principale** (Vistfang aðalstöðvar, t.d. 192.168.1.10).
4. **Nome della postazione** (Heiti vinnustöðvar) mismunandi á hverri (t.d. RUN1, MULT; tómt = heiti tölvunnar). Ef tvær tölvur bera sama heiti er þeirri síðari hafnað með skilaboðum um að breyta því.
5. Sama **Porta TCP** (TCP-tengi, sjálfgefið 12070). Aðalstöðin býr sjálf til **Parola segreta** (Leyniorð): ekki þarf að skrifa það á hinum.
6. **Trasmettitore** (Sendir): 1 (run) eða 2 (mult / TX2).

**Að hleypa tölvu inn.** Í fyrsta sinn biður undirstöð um aðgang: efst á báðum tölvunum birtist sami 6 stafa kóðinn. Ef hann er eins skaltu ýta á **Accetta** (Samþykkja) á aðalstöðinni. Tölvan fær leyniorðið og er áfram meðal **PC di fiducia** (Traustar tölvur) (**Impostazioni › Rete…** (Stillingar › Net…)): eftir það fer hún sjálfkrafa inn. Eftir **Rifiuta** (Hafna) reynir sú tölva ekki aftur sjálf: **Chiedi di nuovo** (Biðja aftur) reynir á ný.

Ef traust tölva gefur upp annan lykil stöðvast netið og spyr: ýttu á **È lo stesso PC** (Þetta er sama tölvan) aðeins ef þú hefur sett hana upp aftur eða sett á hana eldri útgáfu. **Togli** (Fjarlægja), á aðalstöðinni, tekur tölvu út og breytir leyniorðinu; hinar fá nýja orðið sjálfkrafa.

Tölva með eldri útgáfu kann ekki að biðja um aðgang: uppfærðu hana, eða afritaðu leyniorðið þangað handvirkt (**Mostra** (Sýna) eða **Copia** (Afrita) á aðalstöðinni). Uppfærðu allar tölvurnar í einu, aldrei á meðan keppni stendur.

QSO og QTC hverrar vinnustöðvar berast í dagbók hinna; breytingar og eyðingar líka. Dagbók sem þegar er full byrjar með fyrstu samstillingunni. Staða tengingarinnar birtist í stikunni neðst. Við hlið dagbókarinnar er skráin `.multiop.json` með stöðu samnýtingarinnar. Í keppnum með raðnúmeri er númerið **tekið frá hjá aðalstöðinni** þegar þú sendir skiptiupplýsingarnar (í tali þegar þú ferð frá kallmerkinu yfir í skiptiupplýsingarnar): það er númerið sem fer í dagbókina og, á meðan netið virkar, senda tveir stjórnendur aldrei það sama. Ef QSO-ið klárast ekki verður númerið eyða í röðinni. Ef aðalstöðin svarar ekki segir viðvörun að teljari þeirrar tölvu sé notaður.

**Önnur dagbók.** Ef dagbók undirstöðvar er með annað kallmerki (líka þótt hún sé tóm), eða QSO sem eru meira en 3 klukkustundum frá QSO netsins, er engum QSO skipst á fyrr en þú velur: **Log nuovo vuoto** (Ný tóm dagbók) (fyllist með QSO netsins; núverandi dagbók er áfram í geymslu), **Unisci** (Sameina) (dagbækurnar tvær verða að einni, fyrir alla) eða **Annulla** (Hætta við) (vinnustöðin er áfram ótengd; **Collega** (Tengja), í borðanum efst, reynir aftur). Prufudagbók sem gerð var rétt fyrir keppnina getur litið eins út: athugaðu það sjálf(ur).

**Tími tölvanna.** Ef klukku vinnustöðvar og klukku aðalstöðvarinnar munar meira en 2 sekúndum birtist viðvörun. Klukkunum er ekki breytt: samstilltu þær í stýrikerfinu.

**CLEARLOG og eyðingar.** Á neti er dagbókin aðeins ein. **CLEARLOG** er aðeins hægt að gefa frá aðalstöðinni og það tæmir dagbók allra, eftir að afrit hefur verið tekið (kafli 16). QSO sem eytt er með Del hverfur líka af öllum vinnustöðvum: ef önnur vinnustöð gerði það segir spurningin hver það var.

### Vinnustöðvar á neti og skilaboð (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (Skoða › Vinnustöðvar á neti og skilaboð…) (**Alt+J** eða **Alt+I**, sem loka honum líka) opnar glugga sem segir hvað hver vinnustöð er að gera: stjórnandi, tíðnisvið, tíðni, sendingarháttur, RUN eða S&P, fjöldi QSO, síðasta QSO og tíðnisviðin sem hún getur notað (dálkurinn **Sue bande** (Tíðnisvið hennar)). Þín lína er auðkennd; guli punkturinn er hjá þeim sem sendir. Ef önnur vinnustöð hefur valið tíðnisvið sem eru líka þín segir borði efst frá því: **Va bene così** (Þetta er í lagi) fjarlægir hann. Ekkert er stöðvað.

- **Skilaboð.** Skrifaðu neðst og ýttu á **Enter**: bendillinn fer aftur í kallmerkið. **Alt+G** fer beint í skrifin. Í **A:** (Til:) velur þú **tutti** (öll) eða eina vinnustöð, líka með smelli á línu hennar. Stjarnan merkir skilaboð sem eru aðeins skrifuð til þín.
- **Passa nominativo** (Senda kallmerki áfram) sendir valinni vinnustöð kallmerkið í reitnum, tíðnina og sendingarháttinn. Viðtakandinn fær hnappinn **Vai a …** (Fara á …) og spotið í band map hjá sér.
- Þegar skilaboð berast birtist glugginn sjálfkrafa og bendillinn helst í kallmerkinu. Ef þú tekur hakið af **Compare da sola quando arriva un messaggio** (Birtist sjálfkrafa þegar skilaboð berast) og glugginn er lokaður eru skilaboðin lesin í stikunni neðst.

Skilaboðin haldast á meðan forritið er opið.

### Ef aðalstöðin stöðvast

Ef aðalstöðin svarar en hleypir tölvunni ekki inn stendur á borðanum «Non collegato» (Ekki tengt) og ástæðan: leyniorð, klukka, heiti þegar í notkun, önnur keppni. Í því tilviki birtist **Diventa principale** (Verða aðalstöð) ekki: þá væru aðalstöðvarnar tvær.

Eftir 5 sekúndur án svars birtist borðinn «Netið datt út kl. …» efst á undirstöðvunum. Hver og einn heldur áfram að skrá á sinni tölvu.

1. Á **aðeins einni tölvu** skaltu ýta á **Diventa principale** (Verða aðalstöð) og staðfesta: upp frá því gefur hún raðnúmerin og sendileyfin.
2. Hinar vinnustöðvarnar á sama staðarneti tengjast þangað sjálfkrafa og QSO-in sameinast, án tvítekninga. Með VPN, eða ef eldveggurinn lokar á tilkynningarnar (UDP, sama númer og TCP-tengið), skaltu breyta **Indirizzo della principale** (Vistfang aðalstöðvar) handvirkt í **Impostazioni › Rete…** (Stillingar › Net…).
3. Þegar gamla aðalstöðin kemur aftur spyr hún hvað eigi að gera: **Diventa secondaria** (Verða undirstöð) eða **Resta principale** (Vera áfram aðalstöð).

Bent er á raðnúmer sem tvær vinnustöðvar sendu á meðan netið var dottið út (**Vedi** (Skoða) sýnir listann), en þeim er aldrei breytt: viðmælendurnir hafa skráð þau. Slökkt er á borðanum um að netið hafi dottið út í **Impostazioni › Rete… › Rete caduta** (Stillingar › Net… › Net dottið út).

### Sendireglur

Þegar **Regole di trasmissione** (Sendireglur) er stillt á «Automatica (dal contest e dalla categoria)» (Sjálfvirkt (út frá keppni og flokki)) koma reglurnar úr reglum opnu keppninnar og úr flokknum (kafli 4):

| Flokkur | Keppni | Reglur |
|---|---|---|
| single-op | allar | eitt merki í einu; skipti á tíðnisviði aðeins ef flokkurinn takmarkar þau (t.d. EUHFC: 10 skipti á tíðnisviði og sendingarhætti á klukkustund) |
| MULTI-OP, LIMITED eða UNLIMITED | allar | eitt merki á hvert tíðnisvið |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | tvö merki á mismunandi tíðnisviðum, mest 8 skipti á tíðnisviði á klukkustund á hvern sendi |
| MULTI-OP, TWO | ARRL DX | eins og að ofan, með 6 skiptum á klukkustund |
| MULTI-OP, TWO | IARU HF | tvö merki á mismunandi tíðnisviðum |
| MULTI-OP, ONE | CQ WW CW og SSB, All Asian, ARI DX, Russian DX, SAC | run auk mult-stöðvar á öðru tíðnisviði, aðeins nýir margfaldarar; 10 mínútur á tíðnisvið |
| MULTI-OP, ONE | CQ WW RTTY | run auk mult-stöðvar á öðru tíðnisviði, aðeins nýir margfaldarar; mest 8 skipti á tíðnisviði á klukkustund á hvern sendi |
| MULTI-OP | WAE | run auk mult-stöðva á öðrum tíðnisviðum, aðeins nýir margfaldarar; 10 mínútur á tíðnisvið aðeins fyrir run |
| MULTI-OP, ONE | CQ WPX, ARRL DX | eitt merki í einu, mest 10 skipti á tíðnisviði á klukkustund |
| MULTI-OP, ONE | IARU HF | eitt merki í einu, 10 mínútur á tíðnisvið |
| MULTI-OP, ONE | WW Digi | eitt merki í einu, mest 8 skipti á tíðnisviði á klukkustund |
| MULTI-OP, ONE | ARRL 10 m | eitt merki í einu |

Aðrar keppnir fylgja sinni skilgreiningu. Glugginn segir hvaða regla gildir fyrir opnu keppnina. Hin atriðin á listanum þvinga fram ákveðnar reglur.

Fyrir hverja sendingu (fjölvi, tal, TUNE, CW-lyklaborð) biður vinnustöðin um leyfi; ef reglurnar leyfa það ekki fer sendingin ekki af stað og stikan neðst segir hvers vegna. Mult-stöðin sendir aðeins ef núverandi kallmerki er nýr margfaldari, þar sem reglan krefst þess.

**TX BANNAÐ.** Þegar reglan leyfir ekki sendingu blikkar rauður reitur ofan við dagbókina með gula textanum **TX BANNAÐ**, ástæðunni og tímanum sem eftir er: «20 m laust kl. 18:32 · 4:10 eftir», «skipti búin: laust kl. …», «mult-stöð: aðeins nýir margfaldarar», «er tíðnisvið run-stöðvarinnar», eða hvaða vinnustöð er að senda. CW, RTTY, stafrænir hættir, talskilaboð og TUNE eru stöðvuð, líka þótt netið detti út; **hljóðneminn ekki**: í tali ákveður þú. QSO sem gert er á meðan reglan bannaði það helst í dagbókinni og lendir meðal þeirra sem á að fara yfir (kafli 5). Slökkt er á reitnum í **Impostazioni › Rete… › TX VIETATO** (Stillingar › Net… › TX BANNAÐ); stöðvunin helst.

**Einn stjórnandi, tvær tölvur og tvær stöðvar.** Skilaboð QSO stöðva CQ hinnar stöðvarinnar, líka það sjálfvirka; til að byrja aftur ýtir þú á F1. Ef hin er að senda skilaboð QSO bíða þín og fara sjálfkrafa af stað þegar þeim lýkur, í mesta lagi 30 sekúndur; **Esc** fjarlægir þau. Hér lætur merki hinnar stöðvarinnar **TX VIETATO** (TX BANNAÐ) ekki birtast.

**Fleiri stjórnendur á sama tíðnisviði.** QSO gengur fyrir CQ. Ef önnur vinnustöð er í QSO stöðvast sjálfvirka CQ-ið þitt, sendilínan segir eftir hverjum er beðið («CQ: ég bíð, POSTO2 er í QSO við DL1ABC») og síðan heldur það sjálfkrafa áfram. QSO hinnar gildir á meðan hún er með kallmerkið í reitnum, og í 45 sekúndur frá síðustu sendingu hennar. F1 sem ýtt er á handvirkt, án sjálfvirks CQ, fer strax af stað. Slökkt er á þessu í **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Stillingar › Net… › Sjálfvirkt CQ og QSO annarra).

**Hver gerði QSO-ið.** Skrifaðu **RUN** eða **MULT** í kallmerkjareitinn til að segja hvort þessi tölva er sendir 1 eða 2. Líka með aðeins einni tölvu gildir þetta fyrir þau QSO sem á eftir koma, ef flokkurinn hefur tvö merki. Númerið fer í síðasta dálk Cabrillo og er leiðrétt í **Modifica QSO** (Breyta QSO).

> ⚠ Varúð: Reglurnar koma úr keppnisskilgreiningunum og keppnisreglur breytast frá ári til árs: athugaðu þær fyrir keppnina. Starf með mörgum stjórnendum hefur aðeins verið prófað með hermdum prófunum, ekki með tveimur raunverulegum tölvum á neti: gerðu prófun fyrir keppnina.

### IAC í hópi: fleiri stjórnendur, hver með sitt kallmerki

Í IAC má aðeins eigandi kallmerkis nota það. Hópur getur starfað með einni dagbók, á sömu tölvu eða á fleiri tölvum á neti: hver stjórnandi hefur sínar tvítekningar, sína bónusa, sín stig og sínar EDI-skrár. Með kallmerki deildar (IQ) er dagbókin áfram ein, með stjórnendurna í stjórnendareitnum.

**Stjórnendurnir.** Í **Impostazioni › Operatori, ognuno col suo nominativo…** (Stillingar › Stjórnendur, hver með sitt kallmerki…) ýtir þú á **Aggiungi un operatore** (Bæta við stjórnanda) og skrifar kallmerki, lokator, vött, nafn, netfang, PClub (kóða ARI-deildarinnar, 3 stafir) og, ef þarf, undirflokkinn. Tómur lokator og tóm vött þýða sömu gildi og hjá eiganda dagbókarinnar. Efst eru reglurnar sem þarf að þekkja áður en byrjað er. Ef þú leiðréttir kallmerki, líka kallmerki eigandans, breytist það í þeim QSO sem þegar eru gerð og í færslunum á listanum Ólokið, hér og á hinum tengdu vinnustöðvunum; sá sem er að stjórna þar með því kallmerki fær það rétta. Eigandinn byrjar nýja dagbók.

**Að skipta um stjórnanda.** Smelltu á kallmerkið við hliðina á **Operatore:** (Stjórnandi:), undir reitunum, og veldu hver stjórnar núna; eða skrifaðu **OPON** og Enter. Upp frá því eru kallmerki, lokator og afl hans í skilaboðunum, í QSO og í stigunum. Í dagbókinni segir dálkurinn **Operatore** (Stjórnandi) hver á hvert QSO. Þegar dagbókin er opnuð aftur er byrjað á þeim sem síðast stjórnaði.

**Fleiri tölvur á neti.** Hvert QSO tilheyrir áfram þeim sem gerði það. En **gögn stjórnendanna fara ekki um netið**: kallmerki, lokator og annað þarf að skrifa á hverri tölvu. Aðeins leiðrétting á kallmerki fer á milli, til þeirra tölva sem eru tengdar á þeirri stundu: á tölvu sem var ótengd skaltu leiðrétta það líka. Ef QSO berst frá stjórnanda sem er ekki þar birtist í línunni **Operatore** (Stjórnandi) **⚠ KALLMERKI: á eftir að fylla út**: smelltu, athugaðu kallmerki og lokator, síðan **OK**. QSO hans teljast ekki fyrir hina; á meðan lokatorinn er tómur eru km reiknaðir frá lokator eigandans. Ef «?» stendur í stað kallmerkisins skaltu skrifa hver gerði þau QSO.

**Afrita úr fyrri dagbók.** Undirbýr lista, **skráir ekki QSO**: reglurnar krefjast þess að hver stjórnandi geri sitt í raun.

- Listinn sýnir stöðvarnar sem fyrri stjórnandi, eða annar sem þú velur, hafði samband við á því tíðnisviði og í þeirri umferð.
- Smellur á stöð, eða **Alt+D** fyrir þá fyrstu, setur kallmerkið og lokatorinn í reitina, til staðfestingar. Tíðnin breytist ekki og ekkert er sent.
- Kallaðu á stöðina og gerðu QSO-ið: það fer í dagbókina með Enter, með sinni skýrslu og sínum tíma. Síðan hverfur stöðin af listanum.

**Ein EDI-skrá á hvern stjórnanda og hvert tíðnisvið.** **File › Prepara i log EDI per l'invio…** (Skrá › Undirbúa EDI-dagbækur til sendingar…) skrifar þær allar saman; með **File di:** (Skrár fyrir:) velur þú hvers athugun þú vilt skoða. Hver og einn sendir sínar. Undirflokkurinn (NEWBIE, PORTATILE) fer í athugasemdir skrárinnar. Ef þú flytur inn EDI-, Cabrillo- eða ADIF-skrá stjórnanda sem er ekki í dagbókinni fer hann inn í hópinn með sínum QSO; samantektin á undan innflutningnum segir frá því. Athugaðu síðan gögn hans meðal stjórnendanna.

**Hvað fer út, og með hvaða kallmerki.** QSO fer aðeins út með kallmerki þess sem gerði það. Þar sem þjónustan heldur aðeins einu kallmerki eru hin QSO skilin eftir og viðvörun segir hve mörg þau eru.

| Útgangur | QSO sem fara | Kallmerki |
|---|---|---|
| LoTW, og QRZ úr sendiglugganum | QSO þess sem stjórnar núna; fyrir hina skaltu skipta um stjórnanda og endurtaka | sá sem stjórnar, með sinni Station Location og sínum QRZ-lykli |
| QRZ, á meðan þú ert í loftinu | QSO eigandans | eigandinn |
| Club Log | QSO aðeins eins stjórnanda | það sem skráð er í **Nominativo del log** (Kallmerki dagbókar); ef það er tómt, eigandinn |
| QLog, ADIF, CSV, QSL-miðar | öll | hver með sitt |
| UDP-sendileiðir | öll; ef leiðin hefur **nominativo di stazione** (kallmerki stöðvar), aðeins QSO þess | hver með sitt |
| Cabrillo og samantekt | QSO þess sem stjórnar núna | sá sem stjórnar |
| EDI | öll, ein skrá á hvern stjórnanda og hvert tíðnisvið | hver með sitt |
| Stig á netinu | stig þess sem stjórnar núna | sá sem stjórnar |
| Afritun í stöðvardagbókina | QSO kallmerkis þeirrar dagbókar | kallmerki stöðvardagbókarinnar |

> ℹ Athugasemd: Viðvörun birtist ef kallmerkið þitt er með /QRP, /P eða /M, eða ef þú ert í CW eða stafrænum hætti í hópi: reglurnar banna það, forritið stöðvar það ekki. Aldrei tveir stjórnendur í sendingu samtímis. Slökkt er á línunni **Operatore** (Stjórnandi) með **Operatori in gruppo** (Stjórnendur í hóp) (kafli 15).

## 13. Net: Club Log, QRZ, QLog, stig á netinu, WSJT-X

Allt í **Impostazioni › Rete…** (Stillingar › Net…); með OK fara tengingarnar aftur af stað.

### Önnur forrit (UDP)

**Messaggi UDP come N1MM** (UDP-skilaboð eins og N1MM) (til 127.0.0.1:12060): RadioInfo og spot, fyrir forrit eins og HamContestMap, snúninga, tölfræði og **tíðnisviðsafkóðara á netinu**. QSO fara út um sendileiðirnar. Mörgum áfangastöðum er skipt með bili, t.d. `127.0.0.1:12060 192.168.1.255:12060` (sá seinni er útsending heimanetsins).

**RadioInfo** fer **strax** við hverja breytingu á tíðnisviði, ham, sendingu (upphaf og lok TX), split eða TX-tíðni, Run/S&P, og þegar tíðnin færist meira en þröskuldurinn **RadioInfo subito oltre (Hz)** (RadioInfo strax yfir (Hz); sjálfgefið 1000 Hz; litlar færslur leggjast saman). Þéttar breytingar, eins og hratt snúinn VFO, eru teknar saman: í mesta lagi 5 pakkar á sekúndu, og síðasta staðan fer alltaf. Án breytinga fer hann samt á 10 sekúndna fresti, eins og í N1MM. Pakkinn hefur reitina úr skjölun N1MM: `Freq` og `TXFreq` í **tugum Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` og `FocusRadioNr` (nú 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (stjórnandinn á vakt), `FunctionKeyCaption` (síðasti F-lykill notaður), `RadioName` og `IsConnected` (stöðin tengd um CAT).

**Tíðnisviðsafkóðarar á netinu.** Tíðnisviðsafkóðarar sem lesa RadioInfo frá N1MM, eins og **StationLink 8** og **GhostBD** frá HRS (Ham Radio Server), skipta um loftnet og síur eftir `Freq` og `RadioNr`: bættu vistfangi afkóðarans (eða útsendingu netsins) við áfangastaðinn, með tenginu sem hann hlustar á, venjulega 12060. Í StationLink er kvarðinn «Hz per unit = 10». Með tafarlausri sendingu skiptir afkóðarinn rétt eftir skiptin á tíðnisviði, ekki allt að 10 sekúndum síðar.

**Vie d'invio dei QSO** (Sendileiðir QSO): hvert skráð QSO fer út á öllum leiðum sem kveikt er á, eins mörgum og óskað er, hver með sitt snið, vistfang og gátt (fleiri viðtakendur með «;»):

| Snið | Fyrir | Athugasemdir |
|---|---|---|
| N1MM (XML) | HamConnect frá HamAward (127.0.0.1:12060), N1MM og forrit sem lesa það | einnig leiðréttingar og eyðingar QSO |
| WSJT-X ADIF | stöðvardagbækur sem taka við QSO frá WSJT-X (t.d. Log4OM á 2237), önnur tilvik dagbóka | eins og skilaboðin «Logged ADIF» frá WSJT-X |
| ADIF | dagbækur sem taka við QSO í ADIF um UDP | hreinn ADIF-texti |

**nominativo di stazione** (kallmerki stöðvar) leiðar kemur í stað þíns á þeirri leið: það nýtist fyrir Award á HamAward, sem vill kallmerki sérstöðvarinnar. Í hópi í IAC sendir leiðin hins vegar aðeins QSO þess kallmerkis (kafli 12). Sjálfgefið eru tvær leiðir: HamConnect/N1MM og stöðvardagbókin á 2237 (slökkt).

> ⚠ Varúð: Sendu ekki leið á sömu gátt og YA-CONTEST tekur við frá WSJT-X: tvö forrit á sömu vél geta ekki hlustað á sömu gátt (nema með multicast). Eigin QSO YA-CONTEST sem koma til baka eru hvort sem er hunsuð.

**WSJT-X / JTDX / MSHV / NBMODES** (sjálfgefið slökkt, tengi 2237): afkóðanirnar birtast í Testo ricevuto (Móttekinn texti), QSO sem WSJT-X skráir fara sjálfkrafa í dagbókina («Registrato da …», Skráð af …), með afkóðaða lokatornum ef skiptiupplýsingarnar innihalda hann ekki; sama QSO sem berst tvisvar er hent. Sendingarhátturinn fylgir WSJT-X aðeins ef stöðin er í DATA eða ef ekkert CAT er; í CW, SSB og FM gildir áfram sendingarháttur stöðvarinnar. Í keppnum án tals fylgir hann WSJT-X líka í SSB. Án CAT segir WSJT-X til um tíðnisviðið: 28,074 MHz eru 10 metrarnir, eða 144 MHz ef sá transverter er í **Tabella per banda…** (Tafla eftir tíðnisviði…) og keppnin er eingöngu VHF. Ef keppnin leyfir ekki þann sendingarhátt fer QSO-ið ekki í dagbókina: það er áfram í dagbók WSJT-X, og skilaboð segja frá því. Ef tengið er þegar í notkun hjá öðru forriti (JTAlert, GridTracker, öðru dagbókarforriti) skaltu nota **Indirizzo multicast** (Multicast-vistfang) 224.0.0.1, það sama í WSJT-X (Settings › Reporting › UDP Server): þannig taka allir á móti. Aðeins forrit sem keyra á þessari tölvu gilda; ef þitt WSJT-X er á annarri tölvu skaltu kveikja á **Da un altro PC** (Frá annarri tölvu).

### Stig á netinu

Stig á netinu birta uppgefin stig þín á rauntímastigatöflum meðan keppnin stendur. **Sjálfgefið er slökkt á þessu**: YA-CONTEST sendir ekkert fyrr en þú kveikir á því sjálf(ur).

**Hvernig kveikt er á því.** Á tvo vegu, eftir vali:

- fyrir eina keppni: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Stillingar › Gögn og flokkur þessarar keppni… › Senda stig), eða **Impostazioni › Rete… › Questo contest** (Stillingar › Net… › Þessi keppni);
- fyrir allar keppnir: **Impostazioni › Rete… › Tutti i contest** (Stillingar › Net… › Allar keppnir).

Nýjar keppnir byrja alltaf með slökkt, nema þú hafir valið **Tutti i contest** (Allar keppnir).

**Hvað er sent og til hvers.** Á **n mínútna** fresti (sjálfgefið 5, frá 2 til 60) fer XML-skeyti `<dynamicresults>`, sama snið og hjá N1MM, Win-Test, DXLog og QARTest. Það inniheldur:

- kallmerki, stjórnendur (aðeins kallmerkin) og klúbb;
- flokk keppninnar: stjórnandi, aðstoð (ASSISTED eða NON-ASSISTED), tíðnisvið, afl, sendingarháttur, sendar, stöð, tími og overlay;
- CQ- og ITU-svæði, deild eða hérað, DXCC-forskeyti og lokator;
- fyrir hvert tíðnisvið QSO, stig og margfaldarar; síðan samtölur og heildarstig.

Dagbókin er ekki send: engin kallmerki sem haft var samband við, ekkert netfang, ekkert heimilisfang. Veldu þjónana:

| Þjónn | Hvernig sent er | Aðgangur |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST á `https://contestonlinescore.com/post/`, XML í UTF-8, HTTP Basic-auðkenning | Ókeypis prófíll á contestonlinescore.com/profile: **Nominativo COSB** (COSB-kallmerki) og **Password COSB** (COSB-lykilorð). Aðalkallmerkið auðkennir líka hin kallmerki prófílsins. |
| **contestscope.com** (ContestScope) | Engin sérstök sending: ContestScope sýnir stigin sem berast til COSB | Að haka við það kveikir á COSB. ContestScope-aðgangur þarf aðeins fyrir persónulegar sýnir (MY RACE, Cockpit). |
| **contest.run** (Live Score frá R4WW) | POST á `http://contest.run`, sama XML | Valfrjálst. Án **utente** (notanda) og **password** (lykilorðs) er sendingin nafnlaus og meðan á keppni stendur er kallmerkið að hluta falið. Með skráðum notanda (ókeypis, verður að vera sama og kallmerki keppninnar) eru stigin varin. Skráða slóðin er ekki dulkóðuð. |
| **Altri server** (Aðrir þjónar) | Einn í línu, sama XML (t.d. `https://hamscore.com/postxml/`), með sameiginlegum **Utente** (Notandi) og **Password** (Lykilorð) | Fer eftir þjóninum. |

Sumar keppnir heita ólíkum nöfnum eftir þjónum og YA-CONTEST lagar þau sjálft. Til dæmis verður ARI-deildakeppnin ARI-SEZIONI. IARU R1 VHF verður VHF-REG-1 á COSB og REG1-50, REG1-145 eða REG1-432-UP á contest.run, eftir tíðnisviði flokksins.

**Villur og endurtilraunir.** Stikan sýnir aðeins viðvörun þegar niðurstaðan breytist. Viðvaranirnar eru á ítölsku: kallmerki eða lykilorð ekki samþykkt, keppni lokuð eða óþekkt, flokki hafnað, þjónn næst ekki. Án nets, eða þegar þjónninn er tímabundið óvirkur, er sendingin reynd aftur eftir 1, 2, 4… mínútur, aldrei oftar en valið bil. Villur sem leysast ekki af sjálfu sér, eins og rangt lykilorð eða lokuð keppni, eru aðeins reyndar aftur við næsta bil. Aðeins síðustu stigin gilda: millistig sem ekki voru send eru felld niður. **Ultimo invio** (Síðasta sending) sýnir niðurstöðuna og **Invia ora** (Senda núna) sendir strax, með stillingunum sem þegar eru vistaðar.

**Hvenær þau fara.** Stigin eru send sjálfkrafa á meðan á keppni stendur og allt að 6 klukkustundum eftir lok hennar. Ef þú opnar dagbókina síðar til að leiðrétta hana er ekkert sent lengur; **Invia ora** (Senda núna) sendir þau samt, einu sinni. Ef forritið þekkir ekki dagsetningar keppninnar eru þau alltaf send.

> ℹ Athugasemd: Miðað við fyrri útgáfur hefur sendingin færst yfir á sniðið sem contestonlinescore.com skjalfestir: hrátt XML með kallmerki og lykilorði. Áður var sendur formreitur án auðkenningar. Ef þú hafðir kveikt á **Invia il punteggio** (Senda stig) helst valið og gildir fyrir allar keppnir. Við fyrstu ræsingu minnir viðvörun á að slá inn COSB-kallmerki og -lykilorð. Ef slökkt var á því helst slökkt.

> ⚠ Varúð: Sumar reglur takmarka hvað NON-ASSISTED stöð má skoða meðan á keppni stendur. ContestScope felur til dæmis upplýsingar um tíðnisvið eftir uppgefnum flokki. Athugaðu reglur keppninnar.

### Öryggisafrit

**Cartella di copia (anche cloud)** (Afritunarmappa (líka í skýi)): til dæmis mappa OneDrive eða Dropbox, eða minnislykill. Skrifaðu hana inn eða veldu hana með **Sfoglia…** (Fletta…). Dagbókin er afrituð á 10 QSO fresti og á 10 mínútna fresti í nýja skrá, `… .copia-data-ora.yalog`; síðustu 5 afrit hverrar dagbókar haldast.

Ef möppuna vantar leggur gulur borði efst hana til þegar þú opnar nýja keppni: **Scegli la cartella…** (Velja möppu…), **Non chiedermelo più** (Ekki spyrja aftur) eða **Chiudi** (Loka) (reiturinn **Senza cartella** (Án möppu)). Ef afritunin hættir að takast, til dæmis af því að minnislykillinn losnaði, segir borðinn frá því með ástæðunni þar til hún heldur áfram; opna dagbókin er ekki snert.

### Club Log

Með **Invia i QSO a Club Log** (Senda QSO til Club Log) fer hvert nýskráð QSO til clublog.org í keppninni **DXpedition**; með **Anche nei contest** (Einnig í keppnum) í öllum keppnum. Án nets haldast QSO-in í biðröð og eru send þegar netið kemur aftur. Ef Club Log hafnar QSO segir stikan neðst hvaða QSO það er og hvers vegna, og hin halda áfram að fara. Það þarf **E-mail** (Netfang), **Password** (Lykilorð; helst «Application Password» frá Club Log), **Nominativo del log** (Kallmerki dagbókar; tómt = kallmerki opnu keppninnar) og **Chiave API** (API-lykil), sem Club Log lætur í té eftir beiðni til þjónustuborðs síns.

**File › Invia tutto il log a Club Log** (Skrá › Senda alla dagbókina til Club Log) sendir alla dagbókina í einni skrá: fyrir fyrstu sendingu eða eftir langan tíma án nets. Í hópi í IAC eru aðeins QSO eins kallmerkis send (kafli 12).

### QRZ.com

**Cerca i nominativi su QRZ** (Fletta upp kallmerkjum á QRZ): eftir stutt hlé í skrifum birtast nafn, borg, lokator, QSL-umsjónarmaður og LoTW undir reitnum. Full gögn með XML-áskrift QRZ; án hennar aðeins hluti. **Invia i QSO al logbook QRZ** (Senda QSO í QRZ-dagbókina; DXpedition, eða einnig í keppnum) með **Chiave API del logbook** (API-lykli dagbókarinnar), sem afritaður er úr stillingum dagbókarinnar á qrz.com. Í hópi í IAC eru aðeins QSO eigandans send sjálfkrafa (kafli 12).

> ℹ Athugasemd: Í keppnum sem banna kallmerkjagagnagrunna (WRTC) notar check partial aðeins þegar unnin kallmerki, og slökkt er á N+1 og QRZ.

**LoTW og QRZ að keppni lokinni.** **File › Invia i QSO a LoTW e QRZ…** (Skrá › Senda QSO til LoTW og QRZ…) sendir á báða staðina þau QSO úr opnu dagbókinni sem þú hefur ekki enn sent. Þetta gildir fyrir allar keppnir og fyrir stöðvardagbókina. Hakaðu við hvert á að senda og ýttu á **Invia** (Senda); undir hverjum lið birtist niðurstaðan og í dagbókinni er merkt hvað hefur þegar verið sent. Í hópi í IAC eru aðeins send QSO þess stjórnanda sem er við stjórnvölinn (kafli 12).

- **LoTW** fer í gegnum **TQSL** frá ARRL, sem þarf að vera uppsett með skírteininu þínu. Veldu **Station Location** (hún þarf að tilheyra kallmerkinu sem notað er í dagbókinni). Ef lykilorð er á skírteininu biður TQSL um það.
- **QRZ.com** þarf **Chiave API del logbook** (API-lykil dagbókarinnar), sem er í stillingum dagbókarinnar á qrz.com. QSO eru send eitt í einu, um tvö á sekúndu: 1000 QSO taka um tíu mínútur. **Ferma** (Stöðva) stöðvar sendinguna; næst er haldið áfram þar sem frá var horfið.

Tvítekningar og QSO merkt «Non contare» (Ekki telja) eru ekki send. QSO sem er leiðrétt eftir sendingu fer aftur í hóp þeirra sem á að senda. **Invia di nuovo anche i QSO già inviati** (Senda líka aftur QSO sem þegar hafa verið send) byrjar frá grunni: QRZ og LoTW þekkja tvítekin QSO.

### QLog

[QLog](https://github.com/foldynl/QLog) er stöðvardagbók OK1MLG. Með **Invia i QSO a QLog** (Senda QSO til QLog; Impostazioni › Rete › QLog) fer hvert skráð QSO líka í dagbók QLog, í öllum keppnum (tvítekningar ekki). **File › Invia tutto il log a QLog** (Skrá › Senda alla dagbókina til QLog) sendir alla dagbókina og sleppir QSO sem QLog hefur þegar (sama kallmerki, tíðnisvið, hamur og mínúta): það má endurtaka án þess að búa til tvítekningar. Það eru tvær **Metodi** (Aðferðir):

- **Database (qlog.db)** (Gagnagrunnur): YA-CONTEST skrifar beint í skrá QLog. **File qlog.db** (Skráin qlog.db) tóm = sjálfgefna skráin: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Fletta…) fyrir aðra skrá. Áður en skrifað er athugar YA-CONTEST skemaútgáfu dagbókarinnar (prófað upp í 45) og dálkana sem þarf: ef það þekkir þá ekki skrifar það ekki og segir frá því. Með **Copia di sicurezza** (Öryggisafrit) á er qlog.db afrituð við hlið frumritsins fyrir fyrstu skrift hverrar lotu (`qlog.db.yacontest-data-ora.bak`, síðustu 5 eru geymd). **Prova** (Prófa) opnar skrána aðeins til lestrar og sýnir skema hennar.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST sendir hvert QSO eins og WSJT-X gerir á **Indirizzo UDP di QLog** (UDP-vistfang QLog; sjálfgefið 127.0.0.1:2237; í QLog: Stillingar › WSJT-X). Það er öruggasta aðferðin meðan QLog er opið: QLog skráir QSO-ið sjálft, með eigin stöðvarsniði. Ef YA-CONTEST tekur líka við frá WSJT-X á 2237 skaltu breyta öðru tenginu.

Hvað fer á milli: kallmerki, dagsetning og tími, tíðni, tíðnisvið, hamur og undirhamur, merkjaskýrslur, send og móttekin skipti (STX/SRX og STX_STRING/SRX_STRING), reitur og fjarlægð ef til staðar, CONTEST_ID (Cabrillo-heiti keppninnar), stjórnandi, kallmerki og reitur stöðvarinnar, DXCC-land, heimsálfa, CQ- og ITU-svæði (úr cty.dat), afl, athugasemd. ADIF-reitir án dálks í QLog (eins og full skipti YA-CONTEST) fara í reitinn «fields» í QLog og koma aftur fram í ADIF-útflutningi þess.

> ⚠ Varúð: Með aðferðinni Database og QLog opið eru QSO strax í skránni, en dagbókartafla QLog uppfærist ekki sjálf: QLog les töfluna aftur þegar þú breytir síu eða leitar, þegar þú skráir QSO í QLog eða við endurræsingu. YA-CONTEST skrifar aðeins nýjar raðir og snertir aldrei raðir QLog: **leiðréttingar og eyðingar gerðar í YA-CONTEST berast ekki til QLog** (með hvorugri aðferðinni); þær þarf að endurtaka í QLog.

## 14. Útflutningur og innsending dagbókarinnar

Valmyndin **File › Esporta** (Skrá › Flytja út):

| Atriði | Skrá |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = dagur fyrsta QSO), Cabrillo 3 með haus og flokki keppninnar, uppgefnum stigum og QTC. Sami gluggi opnast og með **Prepara il Cabrillo per l'invio** (Undirbúa Cabrillo til sendingar) |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | ein skrá á hvert tíðnisvið (REG1TEST), aldrei ólík tíðnisvið í sömu skrá: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, í möppunni sem þú velur; ef reglurnar krefjast sérstaks heitis er það notað (Romagna: `NOMINATIVO_432F.edi`); sendingarháttur hvers QSO í SSB/CW er leiddur af skýrslunum tveimur (2 tölustafir = tal, 3 tölustafir = CW): 1 SSB, 2 CW, 3 sent SSB og móttekið CW, 4 sent CW og móttekið SSB. Fyrir blandað QSO nægir að leiðrétta mótteknu skýrsluna. Skýrslur sem enda á s, a eða m (59s, 55a) haldast eins og þú skrifaðir þær og breyta ekki sendingarhættinum |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (QSL-miðar (CSV til prentunar)…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Samantekt stiga…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO, stig og margfaldarar eftir tíðnisviðum, tvítekningar, QTC, ODX, heildarstig |

Sérkenni Cabrillo, samkvæmt reglunum:

- LOCATION: ríki eða deild fyrir Bandaríkin og Kanada, «DX» fyrir aðra; fyrir ARI Sezioni og 40/80 ASC-kóðinn (eða NM);
- RST í skiptiupplýsingunum aðeins ef keppnin gerir ráð fyrir því;
- móttekið raðnúmer með 3 tölustöfum («7» → «007»);
- IOTA-tilvísanir á forminu með bandstriki (EU-031) í keppnum með IOTA-reit;
- sendidálkur fyrir WRTC, fyrir multi-two og fyrir multi-single sem leyfir mult-stöð;
- CQ WW RTTY: «DX» fyrir stöðvar utan Bandaríkjanna og Kanada; IOTA: CATEGORY-DXPEDITION.

**Innflutningur.** **File › Importa › Log Cabrillo, ADIF o EDI…** (Skrá › Flytja inn › Cabrillo-, ADIF- eða EDI-dagbók…) sýnir fyrst samantekt um allar valdar skrár: kallmerki, dagsetningar, ný QSO og þau sem þegar eru í dagbókinni, og viðvaranirnar (önnur keppni, annað kallmerki, utan tíma). Með **Importa** (Flytja inn) tekur forritið afrit af dagbókinni við hlið frumritsins og bætir QSO-unum við en sleppir þeim sem þegar eru til (sama kallmerki, tíðnisvið, sendingarháttur og mínúta; ef tvö eru á sömu mínútu í skránni og aðeins eitt í dagbókinni fer hitt inn). Í WAE-keppnum koma einnig **QTC** úr Cabrillo-skránni (líka úr N1MM), bæði móttekin og send, án þess að endurtaka þau sem þegar eru til. **File › Importa › Definizione di contest N1MM (.udc)…** (Skrá › Flytja inn › N1MM-keppnisskilgreining (.udc)…) bætir við keppni (vistuð í `contest` í prófílnum): athugaðu stig og margfaldara, UDC lýsir þeim ekki öllum. **Modifica › Annulla ultima modifica al log** (Breyta › Afturkalla síðustu breytingu á dagbók) fjarlægir allt í einu, QTC meðtalin, líka á hinum vinnustöðvunum.

**Að flytja inn EDI-skrá.** Í samantektinni telst QSO þegar í dagbókinni ef það er við sömu stöð á sama tíðnisviði innan 10 mínútna (þar sem sendingarhátturinn skiptir máli fyrir tvítekningar eru CW og tal tvö QSO). `ERROR`-línur eru skildar eftir.

Dagbókin er send skipuleggjandanum á vefsíðu hans eða með tölvupósti, með útfluttu Cabrillo- (eða EDI-) skránni.

### Undirbúa Cabrillo til sendingar

**File › Prepara il Cabrillo per l'invio…** (Skrá › Undirbúa Cabrillo til sendingar…) fer aftur yfir dagbókina og undirbýr skrána, í einum glugga:

- valinn **flokkur** og aðrir mögulegir, með QSO, stigum, margföldurum og heildarstigum hvers þeirra og hve mörg QSO yrðu skilin eftir; **Passa a questa** (Skipta yfir í þennan) breytir honum;
- **uppgefin stig**: stig flokksins þíns, ekki allrar dagbókarinnar (ef þú ert til dæmis í 20 m teljast 20 m);
- **hvert er sent** og skilafresturinn, reiknaður út frá reglunum: athugaðu hann á vef keppninnar;
- **athugasemdirnar**: gögn sem vantar (nafn, netfang, stjórnendur), ófullgerðar skiptiupplýsingar, svæði 00, QSO utan tíma, tíðnisvið eða sendingarhættir sem ekki er gert ráð fyrir, og það sem reglnaathugunin finnur. Tvísmellur á línu: leiðréttu QSO-ið.

**Salva il Cabrillo…** (Vista Cabrillo…) skrifar skrána; hægt er að vista þótt athugasemdir séu eftir. **Ricontrolla** (Athuga aftur) reiknar upp á nýtt. **Log inviato** (Dagbók send) merkir í dagbókina að þú hafir sent hana, og er tekið af með því að ýta aftur; það er líka í glugga EDI-dagbókanna.

**File › Quale categoria?…** (Skrá › Hvaða flokkur?…) sýnir aðeins samanburð á flokkunum, líka á meðan á keppni stendur. Slökkt er á athuguninni þar eða í **Dati e categoria** (Gögn og flokkur): þá eru uppgefnu stigin stig allrar dagbókarinnar.

**Dagbækur sem á eftir að senda.** Við ræsingu minnir gluggi á dagbækur keppna sem er lokið og hafa ekki enn verið merktar sem sendar, með skilafrestinum og tímanum sem eftir er (allt að 7 dögum síðar): **Apri il log** (Opna dagbókina), **Log inviato** (Dagbók send) eða **Ricordamelo la prossima volta** (Minna mig á næst). Slökkt er á þessu í sama glugga eða í **Dati e categoria** (Gögn og flokkur).

### Undirbúa EDI-dagbækurnar til sendingar

**File › Prepara i log EDI per l'invio…** (Skrá › Undirbúa EDI-dagbækur til sendingar…) skrifar strax eina EDI-skrá fyrir hvert unnið tíðnisvið í `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (í ferðaútgáfunni í `profilo/EDI`; með **Cambia cartella…** (Skipta um möppu…) velur þú aðra), auk skýrslunnar `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, og athugar þær eins og yfirferðarróbótarnir gera (IARU/ARI-róbót, VHFcc, UBN-skýrslur). Efst samantekt eftir tíðnisviðum: QSO, tvítekningar, stig, heildarstig, ODX, deild og flokkur. Fyrir neðan athugasemdirnar, tíðnisvið fyrir tíðnisvið og villurnar fyrst: lokatorar sem vantar, eru ógildir eða 4 stafir; lokator sem er annar en sá í gagnagrunnunum (call history, MasterVHF, CALL3, vhf.csv: báðir sjást) eða sá sem sama stöð gaf á öðru tíðnisviði; lokator eins og þinn; tíðni utan tíðnisviðs skrárinnar; ómerktar tvítekningar; QSO utan dagsetninganna eða lengri en keppnistíminn; RST og raðnúmer sem vantar, eru ekki tölur, endurtekin eða með götum; kóði sendingarháttar sem passar ekki við RST; ógild kallmerki; ófullkominn haus (PCall, PWWLo, PSect, PBand, RName, netfang í RHBBS, stjórnendur í fjölstjórnendaflokki, TName); stig, samtölur og ODX endurreiknuð; óvenjulegar fjarlægðir á örbylgjum. Í Evrópu er lokatornum ekki breytt meðan á keppni stendur: QSO sent með öðrum lokator, eða skrár ólíkra tíðnisviða með ólíkum PWWLo, eru villur. Smellur á athugasemd velur QSO-ið í dagbókinni (tvísmelltu á dagbókina til að leiðrétta það); síðan **Ricontrolla e riscrivi** (Athuga aftur og endurskrifa). Ef deild reglnanna hefur ekki verið valin segir glugginn það og **Dati e categoria…** (Gögn og flokkur…) lætur þig velja hana. **Apri cartella** (Opna möppu) sýnir skrárnar sem eru tilbúnar til að hlaða upp á vef keppninnar. Ef þú hefur breytt EDI-skrá handvirkt endurskrifar forritið hana ekki sjálfkrafa: það spyr **Tieni il mio** (Halda minni) eða **Riscrivi** (Endurskrifa). Skrá sem haldið er helst eins og hún er þótt þú leiðréttir dagbókina síðar; **Ricontrolla e riscrivi** (Athuga aftur og endurskrifa) spyr á ný.

**Hvert er sent.** Efst eru vistfangið sem dagbækurnar eru sendar á, skilafresturinn og athugasemdir reglnanna, með **Apri** (Opna) til að fara á vefinn eða í póstinn. Forritið sendir ekkert sjálft. Ef skilafrestur tíðnisviðanna er ekki sama dag segir dálkurinn **Entro il** (Fyrir), við hlið hvers tíðnisviðs, dagsetningu þess; efst og í áminningunni við ræsingu er sú sem er næst. Í hópi í IAC er ein skrá fyrir hvern stjórnanda og hvert tíðnisvið (kafli 12).

**Deild og gögn stöðvarinnar.** Deildin er valin fyrir hvert tíðnisvið í töflunni. **Stazione per banda…** (Stöð eftir tíðnisviði…) geymir afl, loftnet, hæð og stöð hvers tíðnisviðs, og gildir fyrir allar keppnir; tómur reitur tekur almenna gildi stöðvarinnar. Ef stjórnendurnir sem skráðir eru í skrána eru ekki þeir sem gerðu QSO-in segir lína frá því og **Usa chi ha fatto i QSO** (Nota þá sem gerðu QSO) lagar það; **Elenco della stazione** (Listi stöðvarinnar) fer aftur í fyrri listann. Val sem gert er fyrir hvert tíðnisvið gildir aðeins fyrir þá dagbók; ef þú breytir deild eða stjórnendum í **Dati e categoria** (Gögn og flokkur) gilda þau nýju á öllum tíðnisviðum.

**QSO á 0 stig.** QSO merkt «Non contare» (Ekki telja) koma út sem `ERROR`-lína. Þau sem gerð eru eftir lokin, umfram 6 tíma flokksins, án lokators eða með 4 stafa lokator þar sem 6 þarf haldast í skránni með 0 stigum, utan samtalna.

Yfirferðin bendir einnig á: kallmerki sem aldrei hefur sést og er næstum eins og þekkt kallmerki úr sama lokator, lokator sem er annar en venjulega hjá stöð, kallmerki með fleiri en 14 stöfum, línur lengri en 75 stafir, stafi með broddum, endurteknar eða rangt raðaðar færslur í hausnum.

### Tölfræði og yfirferð dagbóka

**Skrá › Tölfræði og yfirferð dagbóka…** býr til vefsíður til birtingar: stig, QSO á klukkustund og eftir tíðnisviði, heimsálfur, margfaldara, lönd og stækkanlegt kort með DXCC-löndum, call areas, reitum og IOTA-hópum. Í keppnum með lokator eru einnig fjarlægðir og lengstu QSO. Síðurnar opnast líka án internets og hægt er að afrita þær óbreyttar á hvaða vefsvæði sem er.

**Opna keppnin**: síða dagbókarinnar þinnar.

**Mappa með dagbókum**: Cabrillo-, EDI- eða `.yalog`-dagbækur margra stöðva, til dæmis þær sem mótshaldari hefur fengið sendar. Forritið þekkir keppnina, endurreiknar stigin og leitar að hverju QSO í dagbók mótaðilans. Niðurstöðurnar eru:

| Niðurstaða | Merking |
|---|---|
| staðfest | dagbókunum tveimur ber saman |
| ekki hægt að sannreyna | hin stöðin sendi ekki dagbók: QSO gildir |
| rangt kallmerki | QSO er í dagbók stöðvar með næstum eins kallmerki: fellt |
| rangar skiptiupplýsingar | skráðu skiptiupplýsingarnar eru ekki þær sem sendar voru: fellt |
| ekki í hinni dagbókinni | hin stöðin sendi dagbók, en QSO er ekki þar: fellt |
| annað tíðnisvið | stöðvarnar tvær skráðu það á ólík tíðnisvið: fellt |
| annar tími | of langt er á milli tímanna tveggja: QSO gildir, með viðvörun |
| ekki leyft | utan tíma, tíðnisvið ekki í keppninni eða ekki leyft samkvæmt reglum: fellt |

Leyfður tímamunur og refsing eru valin í glugganum. RST er ekki borið saman. QTC-línur WAE eru ekki krossathugaðar. Röðunin er útreikningur forritsins, ekki opinber úrslit keppninnar.

**Samanburður á 2–4 dagbókum úr sömu keppni**: síða með stigum og QSO klukkustund fyrir klukkustund, QSO og margföldurum eftir tíðnisviði, hléum og stöðvum sem aðeins einn hafði samband við. Fyrir hverja stöð eru taldir upp margfaldararnir sem misstust, með tíma og kallmerki þess sem náði þeim. Þín eigin dagbók frá mismunandi árum gengur líka. Síðan inniheldur QSO úr öllum samanburðardagbókunum: birtu hana aðeins ef þeir sem gerðu þær samþykkja.

Undir korti hverrar stöðvar sýnir **Spila keppnina aftur** samböndin í þeirri röð sem þau komu; með sleðanum er farið á ákveðinn tíma.

Í CW-keppnum telur athugunin einnig upp þau tákn sem oftast voru rangt móttekin, til dæmis 5 skrifað sem H: hver fær sín í einkaskýrslunni, en allra birtast á upphafssíðunni.

Niðurstaðan fer í `Documenti/YA-CONTEST/statistiche`: möppuna `sito` má birta; möppan `rapporti-privati` hefur eina skrá fyrir hverja stöð með villum hennar og **hana má ekki birta**: hver fær sína. Á síðunum eru engin nöfn, netföng, heimilisföng né nákvæmur lokator stöðvarinnar, aðeins reiturinn (JN70).

IOTA-hóparnir birtast á kortinu ef þú hefur sótt listann (**Stillingar › Gagnagrunnar**): fylltir þeir sem náðust á valda tíðnisviðinu, aðeins með útlínu þeir sem náðust á öðrum tíðnisviðum. Á síðurnar fara aðeins hópar sem náðust, ekki listinn.

Það sama án glugga, frá skipanalínu:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

Fyrri skipunin þarf aðeins `--statistiche`, sú seinni tvær dagbækur; hinu má sleppa.

## 15. Stillingar, einn gluggi í einu

### Tíðnisvið þessarar vinnustöðvar

Opnast sjálfkrafa í fyrsta skipti á hverri tölvu, aldrei á meðan keppni stendur, og er opnað aftur úr **Impostazioni › Bande di questa postazione…** (Stillingar › Tíðnisvið þessarar vinnustöðvar…) (líka úr valmyndinni **Aiuto** (Hjálp)). Merktu við þau tíðnisvið sem þú getur notað héðan: hin hverfa af hnöppum, úr spotviðvörunum og töflum, en þeim er ekki lokað.

- Ef stöðin fer á tíðnisvið sem ekki var valið fylgir forritið henni, skráir og segir einu sinni frá því, með **Aggiungila** (Bæta því við) eða **Nascondi** (Fela).
- QSO sem þegar eru í dagbókinni sjást og teljast alltaf.
- Ef þú lokar glugganum án þess að svara haldast öll tíðnisvið.
- Til að sjá alltaf allt skaltu slökkva á **Impostazioni › Nascondi le bande che questa postazione non usa** (Stillingar › Fela tíðnisvið sem þessi vinnustöð notar ekki).

### Leiðsögn um stillingarnar

Í nýrri uppsetningu opnast hún sjálfkrafa við fyrstu ræsingu; þeir sem uppfæra sjá hins vegar, aðeins einu sinni, stutta leiðsögn með **nýju valkostunum** einum. Hún opnast ekki á meðan keppni stendur. Hún er opnuð aftur hvenær sem er úr **Aiuto › Verifica guidata delle impostazioni…** (Hjálp › Leiðsögn um stillingarnar…), og sú stutta úr **Aiuto › Opzioni nuove di questa versione…** (Hjálp › Nýir valkostir þessarar útgáfu…). Aðeins sjást skrefin sem tíðnisvið þín og tæki þurfa á að halda; **Mostra tutto** (Sýna allt) sýnir þau öll 16:

| Skref | Hvað er athugað |
|---|---|
| Lingua (Tungumál) | tungumál valmynda og glugga |
| Stazione (Stöð) | kallmerki og lokator |
| Bande di questa postazione (Tíðnisvið þessarar vinnustöðvar) | tíðnisviðin sem þú notar á þessari tölvu, og hvort VHF-einingin opnast sjálfkrafa |
| Radio (Stöð) | CAT-tenging, með prófuninni «lesa tíðni og hátt» (les aðeins) |
| Trasmissione (Sending) | PTT, CW og RTTY, með prófun í loftinu |
| Audio (Hljóð) | hljóðkort stöðvarinnar, með mælingu á styrknum (aðeins hlustun) |
| Messaggi F1–F6 (Skilaboð F1–F6) | fyrstu sex skilaboðin |
| Avvisi in gara (Viðvaranir í keppni) | óleyfður háttur eða tíðnisvið, lok keppninnar, raddir þegar unninna stöðva í gráu |
| Contest VHF (VHF-keppnir) | lokatorar, hálfkláruð QSO, bil fyrir CQ, og leiðsögn VHF-einingarinnar |
| Cluster e rete (Cluster og net) | cluster, stig á netinu og önnur þjónusta |
| Rotore e amplificatore (Snúningsmótor og magnari) | aðeins ef þú stýrir þeim úr tölvunni: tíðnisvið hvers mótors, endastopp, bannaðir geirar og 10° prófunin |
| Banche dati e ora (Gagnagrunnar og tími) | cty.dat, MASTER.SCP og klukka tölvunnar |
| Copia di sicurezza (Öryggisafrit) | mappa fyrir afrit dagbókarinnar |
| Aggiornamenti (Uppfærslur) | hvort leita eigi að þeim og setja þær upp sjálfkrafa |
| Funzioni facoltative (Valfrjálsir eiginleikar) | frjáls innsláttur, bilslá sem sleppir RST, afspilun síðustu 30 sekúndna, fjarlæg spot falin: allt sjálfgefið slökkt |
| Riepilogo (Yfirlit) | hvað á eftir að athuga |

Við hlið hvers skrefs er ✓ (í lagi), **!** (þarf að athuga) eða **–** (ekki notað). **Avanti** (Áfram) (líka Enter) og **Indietro** (Til baka) færa á milli; **Salta questo passo** (Sleppa þessu skrefi) heldur áfram og yfirlitið minnir þig á það; **Finisci dopo** (Ljúka síðar) (eða Esc) lokar, og við næstu ræsingu er haldið áfram þaðan; **Non mostrarla più** (Ekki sýna aftur) slekkur á henni. Valkostirnir eru þeir sömu og í gluggunum í þessum kafla: leiðsögnin opnar sömu glugga. Við fyrstu ræsingu er líka hægt að slökkva á henni í **Impostazioni › Verifica guidata al primo avvio** (Stillingar › Stillingaleiðsögn við fyrstu ræsingu). Í stuttu leiðsögninni man **Finisci dopo** (Ljúka síðar) skrefið, en hún opnast ekki aftur sjálfkrafa: þú finnur hana í **Aiuto** (Hjálp). Slökkt er á henni í **Impostazioni › Opzioni nuove dopo un aggiornamento** (Stillingar › Nýir valkostir eftir uppfærslu).

> ⚠ Varúð: Í skrefinu **Trasmissione** (Sending) sendir TUNE-hnappurinn í raun, í þann sekúndufjölda sem valinn er. Tengdu fyrst gerviálag, eða settu aflið í lágmark á lausri tíðni á tíðnisviði loftnetsins þíns. Hann fer aðeins af stað með smelli eða með bilslánni, aldrei með Enter; Esc stöðvar hann. Í skrefinu **Rotore e amplificatore** (Snúningsmótor og magnari) hreyfir hnappurinn **Prova: gira di 10°** (Prófun: snúa um 10°) loftnetið í raun, aðeins með smelli; **STOP** stöðvar það.

### Stazione (Stöð)

| Reitur | Hvað hann gerir |
|---|---|
| Nominativo (Kallmerki) | kallmerkið þitt |
| Locatore (6 caratteri) (Lokator (6 tákn)) | fyrir fjarlægðir, stefnu og VHF-keppnir |
| Zona CQ, Zona ITU (CQ-svæði, ITU-svæði) | leidd af kallmerkinu (cty.dat) við hverja breytingu; breyttu þeim aðeins ef þú starfar frá öðru svæði |
| Sezione / stato (ARRL, RAC…) (Deild / ríki) | ríki eða deild fyrir Bandaríkin og Kanada; allir aðrir «DX», sem fyllist sjálfkrafa |
| Provincia (Hérað) | skammstöfun héraðsins (t.d. NA): ARI DX, 40/80, ítalskar keppnir |
| Codice ASC Sezione ARI (ASC-kóði ARI-deildar) | t.d. C08: fer í reitinn LOCATION fyrir ARI Sezioni og 40/80; tómt = ekki félagi (NM) |
| Club e numero socio (Klúbbur og félagsnúmer) | fyrir klúbbakeppnir (t.d. INORC 123, MF 456); tómt = raðnúmer |
| Riferimento IOTA (IOTA-tilvísun) | aðeins ef þú sendir frá eyju (t.d. EU-031) |
| Potenza (W) (Afl) | |
| Antenna (Loftnet) | |

Með OK er keppnin opnuð aftur og stigin endurreiknuð.

### Radio, keyer e audio (Stöð, keyer og hljóð)

**Radio (CAT con Hamlib)** (Stöð (CAT með Hamlib))

| Reitur | Sjálfgefið | Hvað hann gerir |
|---|---|---|
| Collegamento (Tenging) | nessuna radio | kafli 10 |
| Radio (Stöð) | | gerð af lista Hamlib |
| Porta COM del CAT (COM-tengi CAT) | | aðeins fyrir COM/USB-tengi |
| Indirizzo IP della radio (IP-vistfang stöðvarinnar) | | aðeins fyrir LAN-net |
| Porta di rete (Nettengi) | 0 | 0 = staðlað (Icom 50001, Kenwood 60000) |
| Utente della radio (Notandi stöðvarinnar) | | Icom: notandi úr Net-valmynd stöðvarinnar; Kenwood: stjórnandi eða KNS-notandi |
| Password della radio (Lykilorð stöðvarinnar) | | |
| Audio dalla rete (Hljóð af neti) | slökkt | móttaka og sending hljóðs um LAN |
| Account Kenwood (Kenwood-aðgangur) | amministratore (stjórnandi) | ekki hakað = skráður KNS-notandi (TS-990S hefur aðeins einn aðgang) |
| Velocità (Hraði) | 19200 | baud CAT-tengisins |
| Porta condivisa (ponte interno) (Sameiginlegt tengi (innri brú)) | kveikt | nauðsynlegt þegar CAT, PTT og lyklun eru á sama tengi |
| Indirizzo rigctld (Vistfang rigctld) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Hamlib-mappa) | tómt | tómt = libhamlib í forritsmöppunni og í stöðluðum slóðum |
| DATA significa (DATA þýðir) | eftir keppninni | hvað DATA-háttur stöðvarinnar þýðir: eftir keppninni, RTTY eða SSB (kafli 10) |
| Se il CAT cade (Ef CAT dettur út) | kveikt | tíðni í rauðu, staðfesting á tíðnisviði við fyrsta QSO og QSO merkt til yfirferðar (kafli 10) |

**Tasto Invio** (Enter-lykill) (kafli 5)

| Reitur | Sjálfgefið | Hvað hann gerir |
|---|---|---|
| Con Invio (Með Enter) | ESM | ESM eins og í N1MM, eða CT/QARTest-stíll |
| Scrittura libera (Frjáls innsláttur) | slökkt | allt QSO-ið í kallmerkjareitnum, í hvaða röð sem er (kafli 5) |
| Con Spazio (Með bilslá) | slökkt | bilslá sleppir RST sem þegar er útfyllt (59, 599); Tab fer alltaf í gegnum alla reitina |
| Run/S&P automatico (Sjálfvirkt Run/S&P) | kveikt | F1 setur í RUN, þegar VFO er snúið burt frá CQ er farið í S&P; aðeins á HF |
| Cambio di stazione in S&P (Skipt um stöð í S&P) | kveikt | þegar VFO er snúið hverfur kallmerki sem ekki hefur enn verið kallað á úr reitnum; aðeins á HF, yfir 300 Hz í CW og RTTY og 1 kHz í tali |
| Paese sconosciuto (Óþekkt land) | kveikt | varar við ef cty.dat þekkir ekki kallmerkið |
| Con e senza /P (Með og án /P) | kveikt | varar við ef stöðin er þegar í dagbók með eða án /P, /QRP, /M, /A |
| Manca un pezzo (Hluta vantar) | kveikt | með ESM í RUN, í keppnum með lokator, biður Enter aðeins um það sem vantar: LOC? eða NR? |
| Doppi in RUN (Tvítekningar í RUN) | kveikt | með ESM hefur Enter líka samband við tvíteknar stöðvar; slökkt: sendir hnappinn með «QSO B4» (sjálfgefið F7) |
| Modo o banda non ammessi (Óleyfður háttur eða tíðnisvið) | kveikt | viðvörun undir reitunum, miðað við tíðnisviðið sem er í notkun; QSO-ið er samt skráð |
| Fine della gara (Lok keppninnar) | kveikt | niðurtalning síðustu 15 mínúturnar; QSO sem gerð eru eftir það gefa 0 |
| QSO a metà in VHF (Hálfkláruð QSO á VHF) | kveikt | frá 50 MHz og upp setur Alt+A þau á listann «Da finire» (Ólokið) |
| Operatori in gruppo (Stjórnendur í hóp) | kveikt | í IAC, línan «Operatore» (Stjórnandi) undir reitunum og stöðvarnar sem þarf að ná aftur (kafli 12) |
| Locatore mai sentito (Lokator aldrei heyrður) | kveikt | merkir QSO með tillögðum og óstaðfestum lokator |
| Locatore e paese (Lokator og land) | kveikt | varar við ef engar stöðvar frá því landi eru þekktar í þeim reit; ekki í keppnum um Tunglið |
| Nominativi in attesa in CW (Kallmerki í bið í CW) | slökkt | í RUN, með kallmerki í bið, lokar Enter QSO-inu og kallar á næsta í einum skilaboðum |
| QSO incompleto (Ófullgert QSO) | varar við að QSO sé ógilt | með Ctrl+Enter: spyr, eða vistar og notar númerið |

**Trasmissione** (Sending)

| Reitur | Sjálfgefið | Hvað hann gerir |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (Töf PTT → CW) | 50 | 0–1000; breytt fyrir hvert tíðnisvið í töflunni eftir tíðnisviði |
| Ritardo PTT → RTTY (ms) (Töf PTT → RTTY) | 150 | 0–2000 |
| Coda del PTT (ms) (PTT-eftirhald) | 30 | 0–2000; breytt fyrir hvert tíðnisvið í töflunni eftir tíðnisviði |
| Trasmissione letta dalla radio (Sending lesin úr stöðinni) | kveikt | spyr stöðina hvort hún sé að senda, líka með PTT hljóðnemans eða fótrofanum; slökktu á þessu ef stöðin virðist alltaf vera í sendingu |
| IC-9700: MAIN e SUB (IC-9700: MAIN og SUB) | kveikt | dagbók, númer og snúningsmótor haldast á MAIN (kafli 10); slökkt: þau fylgja viðtækinu sem valið er á stöðinni |
| Tempo massimo di trasmissione (s) (Hámarkstími sendingar (s)) | 120 | 0–3600; stöðvar skilaboð og PTT forritsins sem hafa orðið eftir í loftinu. 0 = engin takmörk, undir 15 gildir 15 (kafli 10) |
| Porta PTT (DTR/RTS) (PTT-tengi) | tómt | kafli 10 |
| Manipolazione CW (CW-lyklun) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (CW-/Winkeyer-tengi) | tómt | tómt = PTT-tengið ef PTT er á DTR/RTS annars tengis (viðmót með tveimur línum: DTR = CW, RTS = PTT), annars CAT-tengið |
| Velocità CW (WPM) (CW-hraði) | 28 | 10–60; síðan er honum breytt með PgUp/PgDn |
| Peso del CW (CW-þyngd) | 50 | 25–75 |
| Audio e PTT via TCI (Hljóð og PTT um TCI) | slökkt | SunSDR / ExpertSDR: talskilaboð, AFSK og TUNE í RTTY um TCI, PTT meðtalið |
| Indirizzo TCI (host:porta) (TCI-vistfang (host:port)) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE (sekúndur)) | 5 | 1–60 |
| Numeri tagliati in CW (Styttar tölur í CW) | solo 5NN (aðeins 5NN) | «solo 5NN», «5NN, 0 → T», «5NN, 0 → T, 9 → N» í senda raðnúmerinu (t.d. 001 → TT1) |
| Trasmissione RTTY (RTTY-sending) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (FSK-tengi) | tómt | kafli 8 |
| Tono mark (Hz) (Mark-tónn) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter**: Beacon (Vitar; sjálfgefið kveikt), hnappurinn **Tabella per banda…** (Tafla eftir tíðnisviði…) (transverter, magnari, PTT-tímar og formagnari hvers tíðnisviðs), SDR á millitíðni stöðvarinnar og transverter SDR-tækisins: kafli 10.

**Filtri della radio** (Síur stöðvarinnar)

| Reitur | Sjálfgefið | Hvað hann gerir |
|---|---|---|
| Filtro per ogni modo (Sía fyrir hvern sendingarhátt) | kveikt | í hvert sinn sem skipt er um sendingarhátt fær stöðin síu þess sendingarháttar |
| CW, stretto / largo (Hz) (CW, þröng / breið) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, þröng / breið) | 250 / 500 | 200–3000, í kringum tónana |
| SSB, stretto / largo (Hz) (SSB, þröng / breið) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (CW-móttaka)

| Reitur | Sjálfgefið | Hvað hann gerir |
|---|---|---|
| Decodificatore CW (CW-afkóðari) | kveikt | CW-texti úr hljóðinngangi |
| DeepCW | kveikt þar sem það er til | grátt ef líkanið eða ONNX Runtime vantar (Windows 7-pakkinn) |
| Numeri abbreviati (Styttar tölur) | kveikt | í mótteknu raðnúmeri N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (CW-sía stöðvarinnar) | 500 | breiddin sem er notuð þegar stöðin gefur sína ekki upp: afkóðarinn leitar þar og fossritið sýnir hana |
| Pitch CW (Hz) (CW-tónhæð) | 600 | CW-tónn í móttöku, stilltur á stöðinni |
| Nominativo dal decodificatore (Kallmerki úr afkóðaranum) | á | í S&P fer greinda kallmerkið sjálfkrafa í tóma reitinn; í RUN er því aðeins stungið upp á |
| Decodifica guidata da MASTER.SCP e call history (Afkóðun studd af MASTER.SCP og call history) | á | kallmerki afkóðarans og skimmeranna (CW og RTTY) borin saman við MASTER.SCP, call history, dagbók og band map; óviss með «?», mótteknum texta aldrei breytt |
| Skimmer audio (banda passante del ricevitore) (Hljóðskimmer, hleypisvið viðtækisins) | á | afkóðar öll CW-merki innan síu stöðvarinnar samtímis og setur þau í band map (SKM) |
| Canali dello skimmer audio (Rásir hljóðskimmersins) | 8 | merki afkóðuð samtímis (1–16) |
| SNR minimo dello skimmer audio (dB) (Lágmarks-SNR hljóðskimmersins, dB) | 10 | 4–30; lægra = fleiri veik merki en fleiri villur |

**Audio** (Hljóð): **Ingresso (dalla radio)** (Inngangur (úr stöðinni)) og **Uscita (verso la radio)** (Útgangur (í stöðina)), sjálfgefið sjálfgefin hljóðkort kerfisins. Síðan **riduzione del rumore in SSB** (suðdeyfing í SSB; RNNoise, sjálfgefið slökkt), **Uscita per l'ascolto** (Útgangur til hlustunar: heyrnartól eða hátalarar **tölvunnar**; hreinsaða hljóðið heyrist aðeins þar, ekki úr stöðinni; fyrir afspilun þarf að velja hann), **Miscela** (Blöndun, 70 %) og **Riserva audio** (Hljóðforði, 30 ms), **Riascolto degli ultimi 30 secondi** (Afspilun síðustu 30 sekúndna; sjálfgefið slökkt) og **Registratore dei QSO** (QSO-upptökutæki): kafli 9.

**Schermo** (Skjár): **Disegno software** (Hugbúnaðarteiknun) við svartan glugga, flökt eða frystingu með gömlum skjáreklum; gildir frá næstu ræsingu.

**Amplificatore** (Magnari): Modello (Gerð), Porta COM dell'ampli (COM-tengi magnarans), Velocità (Hraði; 0 = staðlað fyrir gerðina), Indirizzo IP (IP-vistfang; magnari á neti; tómt = COM-tengi), Porta di rete (Nettengi; 0 = staðlað), Banda automatica (Sjálfvirkt tíðnisvið, sjálfgefið kveikt), Pannello SPE Expert (SPE Expert-spjald, sjálfgefið kveikt).

**SO2R (dispositivo OTRSP)** (SO2R, OTRSP-tæki): Dispositivo (Tæki; sjálfgefið ekkert), Porta COM del dispositivo (COM-tengi tækisins), Velocità (Hraði; 9600), Cuffie (Heyrnartól; sjálfgefið aðeins stöðin með fókus), Banda al dispositivo (Tíðnisvið til tækisins; slökkt) og hnappurinn **Prova manuale…** (Handvirk prófun…). Nánar í kafla 10, «SO2R: OTRSP-tæki».

**Snúningsmótorar loftneta**: sérstakur gluggi (**Stillingar › Snúningsmótorar loftneta…**), með flipanum Valkostir (sjálfvirkur snúningur, viðvörun utan geislans, bannaðir geirar í rauðu) og fjórum flipum Snúningsmótor (kafli 10).

### Rete (Net)

| Hluti | Reitir |
|---|---|
| Cluster / RBN / skimmer | Cluster (listi eða eigið vistfang), Indirizzo tuo n. 1 e n. 2 (Eigið vistfang nr. 1 og nr. 2), Connetti all'avvio (Tengjast við ræsingu) |
| Band map | röð, laus bil með lit og fjarlægðum; Tieni gli spot scritti da persone (Halda spotum frá fólki, 30 mínútur) og Tieni gli spot automatici (Halda sjálfvirkum spotum, 30 mínútur), frá 5 til 240; fjarlægð CQ frá 50 MHz og upp, frá veikri rödd (3000 Hz) og frá mjög sterkri (10000 Hz); Frequenza di chiamata (Kalltíðni; viðvörun, kveikt); Distanza per «Nascondi oltre… km» (Fjarlægð fyrir «Fela lengra en… km», 800) (kafli 11) |
| Altri programmi (Önnur forrit) | Messaggi UDP come N1MM (UDP-skilaboð eins og í N1MM), Destinazione (Áfangastaður) e RadioInfo subito oltre (Hz) (RadioInfo strax yfir (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (Frá annarri tölvu, slökkt), Porta UDP (UDP-tengi), Indirizzo multicast (Multicast-vistfang) |
| Punteggio online (Stig á netinu) | Questo contest (Þessi keppni), Tutti i contest (Allar keppnir), Ogni (minuti) (Á (mínútna) fresti), contestonlinescore.com með Nominativo e Password COSB (COSB-kallmerki og -lykilorð), contestscope.com, contest.run með Utente e Password (Notandi og Lykilorð), Altri server (Aðrir þjónar) með Utente e Password, Ultimo invio (Síðasta sending) og Invia ora (Senda núna) |
| Aggiornamento automatico (Sjálfvirk uppfærsla) | Cerca da solo le versioni nuove (Leita sjálfkrafa að nýjum útgáfum); Versione nuova (Ný útgáfa: sækja hana og setja upp þegar ég loka forritinu); Questa installazione (Þessi uppsetning): tegund, síðasta athugun og hugsanleg skipun til að gefa handvirkt (kafli 2) |
| Backup (Öryggisafrit) | Cartella di copia (Afritunarmappa); Senza cartella (Án möppu: leggja hana til þegar ég opna nýja keppni); Log di una versione più nuova (Dagbók úr nýrri útgáfu: viðvörun, kveikt) |
| Club Log | Invia i QSO (Senda QSO), Anche nei contest (Einnig í keppnum), E-mail (Netfang), Password (Lykilorð), Nominativo del log (Kallmerki dagbókar), Chiave API (API-lykill) |
| QRZ.com | Cerca i nominativi (Fletta upp kallmerkjum), Utente (Notandi), Password (Lykilorð), Invia i QSO al logbook (Senda QSO í dagbókina), Anche nei contest, Chiave API del logbook (API-lykill dagbókar) |
| QLog | Invia i QSO a QLog (Senda QSO til QLog), Metodo (Aðferð: Database eða UDP), File qlog.db (Skráin qlog.db) og Sfoglia (Fletta), Copia di sicurezza (Öryggisafrit), Schemi più recenti (Nýrri skemu), Indirizzo UDP di QLog (UDP-vistfang QLog), Prova (Prófa) |
| Multi-operatore (Margir stjórnendur) | Collega più postazioni (Tengja saman vinnustöðvar), Questa postazione (Þessi vinnustöð), Nome (Heiti), Indirizzo della principale (Vistfang aðalstöðvar), Porta TCP (TCP-tengi), Parola segreta (Leyniorð), PC di fiducia (Traustar tölvur), Regole di trasmissione (Sendireglur), Trasmettitore (Sendir); Rete caduta (Net dottið út: borði efst, kveikt); TX VIETATO (TX BANNAÐ: rauður reitur ofan við dagbókina, kveikt); CQ automatico e QSO degli altri (Sjálfvirkt CQ og QSO annarra, kveikt) |

Merkingin er útskýrð í köflum 11, 12 og 13.

### Macro e messaggi vocali (Fjölvar og talskilaboð)

Hlutarnir **Macro CW** (CW-fjölvar) og **Macro RTTY** (RTTY-fjölvar) (12 línur hvor; í RTTY-hlutanum einnig **A capo automatico**, Sjálfvirk ný lína) og **Fonia (SSB)** (Tal (SSB)), hver þeirra líka **í S&P** (valfrjálst: tómt = sömu skilaboð og í RUN): kaflar 6 og 9. Með hægri smelli á F-hnapp er aðeins einum skilaboðum breytt.

### Valmyndirnar í stuttu máli

| Valmynd | Atriði |
|---|---|
| File (Skrá) | Ný keppni, Opna dagbók, Stöðvardagbók, Opna dagbókarmöppu; **Esporta** (Flytja út: Cabrillo, ADIF, EDI, CSV, QSL-merkimiðar, stigayfirlit); **Importa** (Flytja inn: Cabrillo-, ADIF- eða EDI-dagbók, N1MM-skilgreining, N1MM-fjölvar); Senda QSO til LoTW og QRZ; Afrita þessa keppni í stöðvardagbókina; Senda alla dagbókina til Club Log; Senda alla dagbókina til QLog; Undirbúa EDI-dagbækur til sendingar; Undirbúa Cabrillo til sendingar; Hvaða flokkur?; Reglnaathugun; Hætta (Alt+E); Tölfræði og yfirferð dagbóka |
| Modifica (Breyta) | Afturkalla síðustu breytingu á dagbókinni (Ctrl+Shift+Z); Breyta völdu eða síðasta QSO (Ctrl+Shift+S); Eyða völdu QSO (Del); Ekki telja / telja aftur valið QSO (X-QSO); Spyrja áður en eytt er já/nei; Setja innslegna kallmerkið í bið (Alt+A); Athugasemd við QSO í gangi (Alt+N); Breyta mótteknu RST (Alt+V); Breyta sendu RST (Alt+Shift+V) |
| Visualizza (Skoða) | Margfaldarar eftir tíðnisviði og sendingarhætti (Ctrl+M); Virkir tímar og hlé (Ctrl+O); Þróun hraðans (Ctrl+R); Vinnustöðvar á neti og skilaboð (Alt+J); Skrifa skilaboð til vinnustöðvanna (Alt+G); Stig (Alt+S); Sýna/fela band map (Ctrl+A); Panadapter (SDRplay / IC-7610); Dagbók uppi og róf niðri; Opna VHF-eininguna; Suðdeyfing í SSB (Ctrl+Shift+N); Sía stöðvarinnar þröng / breið (Ctrl+Shift+F); Kort í VHF-keppnum já/nei; Línur dagbókar (allar, síðustu 5, 10, 15, 20); Uppröðun spjalda; Letur og stærð; **Tema** (Þema: sex þemu NBMODES auk Arancione, Verde og Rosso); Opnanir á tíðnisviðum (úr spotum); Hvar heyrist í mér (RBN) |
| Impostazioni (Stillingar) | Stöð; Gögn og flokkur þessarar keppni; Stjórnendur, hver með sitt kallmerki; Stillingaleiðsögn við fyrstu ræsingu já/nei; Nýir valkostir eftir uppfærslu já/nei; Tíðnisvið þessarar vinnustöðvar; Fela tíðnisvið sem þessi vinnustöð notar ekki já/nei; VHF-eining sjálfkrafa í VHF-keppnum já/nei; Stöð, keyer og hljóð; Snúningsmótorar loftneta; Net; Fjölvar og talskilaboð (með hnappi fyrir möppuna `voce`); **Banche dati** (Gagnagrunnar: sækja cty.dat og MASTER.SCP, opna möppuna `dati`, IOTA-listi: niðurhalssíða og mappa, hlaða gagnagrunnum aftur) |
| Aiuto (Hjálp) | Notendahandbók (Shift+F1; leit í textanum Ctrl+F, næsta niðurstaða F3), Handbók á PDF, Flýtilyklar (Alt+H); Leiðsögn um stillingarnar; Nýir valkostir þessarar útgáfu; Tíðnisvið þessarar vinnustöðvar; Breyttar reglur, Athuga reglurnar núna; Uppfærslur forritsins (Athuga núna, Setja upp núna, Fara aftur í fyrri útgáfu, sjálfvirk athugun, uppsetning við lokun, prufuútgáfur); greiningarskrá; Um forritið og þakkir; Ítarleg skráning |

## 16. Flýtilyklar

| Hnappur | Hvað hann gerir |
|---|---|
| Enter | ESM eða skráning í CT-stíl (kafli 5); eftir smell í dagbókinni aftur í kallmerkjareitinn |
| Ctrl+Enter | skráir jafnvel þótt reitur standist ekki athugunina; með ófullgerðum skiptiupplýsingum er spurt (kafli 5) |
| Bilslá, Tab | næsti reitur, RST meðtalin; með frjálsum innslætti aðskilur bilslá hlutana í kallmerkjareitnum |
| Shift+Tab | fyrri reitur |
| Alt+V / Alt+Shift+V | fer í móttekna / senda skýrslu, með annan tölustafinn þegar valinn |
| Ins | kallmerki hans + skiptiupplýsingar (í tali F5 + F2); með tóman reit eru skiptiupplýsingar síðasta QSO endurteknar |
| + (líka á talnaborðinu) | CT-stíll: F3 (TU) og skrá |
| F1–F12 | CW-/RTTY-fjölvar eða talskilaboð |
| Esc | stöðvar sendinguna (einnig TUNE og biðröð talskilaboða), hvar sem fókusinn er |
| Ctrl+F1 / Ctrl+F2 | næsti / fyrri hamur meðal þeirra sem keppnin hefur (eins og QARTest) |
| Alt+F1 / Alt+F2 | næsta / fyrra tíðnisvið meðal þeirra sem keppnin og þessi vinnustöð hafa |
| Alt+F9 / Alt+F10 | CW-hraði −2 / +2 WPM |
| Ctrl+T | tune (aðeins í CW) |
| Ctrl+Home / Ctrl+End | fyrsta / síðasta QSO dagbókarinnar |
| Alt+E | lokar forritinu; í keppni, í sendingu eða með hálfskrifað QSO spyr það fyrst (**Chiudi** (Loka) C, **Resta** (Vera áfram) R) |
| Ctrl+A | sýnir eða felur bandmap / cluster |
| Ctrl+O | virkir tímar og hlé (kafli 5) |
| Ctrl+B / Ctrl+Shift+B | snýr mótorum tíðnisviðsins að stöðinni / stöðvar alla snúningsmótora |
| Ctrl+Shift+F | sía stöðvarinnar þröng / breið í CW, RTTY og SSB (kafli 10) |
| Ctrl+Shift+N | suðdeyfing í SSB (RNNoise) á / af; heyrist aðeins í heyrnartólum tengdum tölvunni (kafli 9) |
| Alt+F3 | spot í cluster fyrir kallmerkið í reitnum; með tóman reit, fyrir síðasta QSO með tíðni þess, ef það er innan við 10 mínútna gamalt |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: eigið kallmerki á núverandi tíðni (biður um staðfestingu þar sem forritið veit að það er bannað; í öðrum keppnum athugar þú það sjálf(ur)) |
| Alt+T | skipun til cluster |
| Alt+N | athugasemd við yfirstandandi QSO (helst í dagbókinni) |
| Ctrl+Shift+S | breytir völdu QSO eða því síðasta (sent raðnúmer) |
| Alt+R / Alt+S / Alt+Z / Alt+M | dregur fram spjaldið Punti (Stig) (rate, yfirlit, svæði, margfaldarar) |
| Ctrl+R | glugginn «Andamento del rate» (Þróun hraðans: QSO á klukkustund, bestu 60/10 mínútur, spá, markmið) |
| Ctrl+M | gluggi margfaldara eftir tíðnisviði og sendingarhætti |
| Alt+W | hreinsar innsláttarlínuna |
| Alt+U | RUN / S&P |
| Ctrl+Q | fer aftur á tíðni og sendingarhátt CQ, í RUN |
| Alt+A | í RUN setur innslegna kallmerkið í bið og losar reitinn; frá 50 MHz og upp, ef þú hefur þegar svarað því, setur það meðal ólokinna QSO |
| Alt+D | í hópi í IAC, með **Copia dal log precedente** (Afrita úr fyrri dagbók) opið: fyrsta stöðin sem þarf að ná aftur fer í reitina (kafli 12) |
| Alt+O / Alt+P / Alt+X | þegar viðvörun frá VHF-einingunni er á skjánum, á fyrstu línunni: Fara, Svara, Færa, Reyna aftur eða Skrifa í spjallið / bíða í 5 mínútur (aðeins sked) / loka |
| Alt+Y / Alt+Shift+Y | hlustar aftur á síðustu 30 mótteknu sekúndurnar / vistar þær í skrá (kafli 9) |
| Alt+J, Alt+I | margir stjórnendur: vinnustöðvar á neti og skilaboð, opnar og lokar (kafli 12) |
| Alt+G | margir stjórnendur: skrifar skilaboð til allra vinnustöðva eða aðeins einnar |
| Ctrl+Shift+Z | afturkallar síðustu breytingu á dagbókinni |
| Ctrl+Z | QTC-lota (WAE-keppnir): móttaka, síðan sending, síðan lokuð |
| Alt+Q | QTC-gluggi WAE: móttaka, eða sending raðar utan Evrópu |
| Shift+Alt+Q | biður um «QTC?» í CW eða RTTY |
| Ctrl+K, Alt+K | í CW CW-lyklaborðið; í RTTY spjaldið fyrir frjálsan texta |
| Ctrl+↑ / Ctrl+↓ | fyrra / næsta spot sem er hvorki tvítekið, óvisst né falið af síum (skiptir yfir í S&P; ekki í sendingu) |
| PgUp / PgDn | CW-hraði ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | loftnetinu snúið að stöðinni |
| Alt+Shift+L | loftnetinu snúið, long path |
| Del (í dagbókinni) | eyðir völdu QSO, eftir staðfestingu |
| Alt+H | gluggi með flýtilyklum (einnig **Aiuto › Tasti rapidi**, Hjálp › Flýtilyklar) |

**Comandi nel campo nominativo** (Skipanir í kallmerkjareitnum) (eins og í QARTest: þær eru skrifaðar og staðfestar með Enter):

| Skipun | Áhrif |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | skiptir um ham |
| BM | sýnir eða felur bandmap (= Ctrl+A) |
| RPT / NORPT | sjálfvirkt CQ kveikt / slökkt: með RPT kveikt, í RUN, ræsir F1 (eða Enter með tóman reit) CQ, sem endurtekur sig sjálft eftir 3 s hlé frá lokum skilaboðanna; það stöðvast um leið og kallmerki er skrifað, ef þú skiptir um tíðni, með Esc, með öðrum fjölva, með því að skipta yfir í S&P, ef skilaboðin fara ekki af stað eða með NORPT |
| RPTn | eins og RPT með n sekúndna hléi (t.d. RPT5), sem helst sem stilling |
| CWABBREV eða CWA | styttar tölur í CW-raðnúmerinu, hver skipun fer í næsta þrep: engar → 0 = T → 0 = T og 9 = N |
| NOCWABBREV eða NOCWA | CW-raðnúmer með tölustöfum (599 helst 5NN) |
| LEADINGZERO eða LZ / NOLEADINGZERO eða NOLZ | CW-raðnúmer með eða án núlla í byrjun (001 / 1) |
| IMPORTCAB | flytur inn Cabrillo-, ADIF- eða EDI-dagbók |
| RUN / MULT | þessi tölva er RUN (TX1) eða MULT (TX2); með aðeins einni tölvu gildir þetta fyrir þau QSO sem á eftir koma, ef flokkurinn hefur tvö merki |
| OPON | skiptir um núverandi stjórnanda (fer í QSO-in, líka þau úr WSJT-X); þegar önnur dagbók er opnuð er farið aftur á stjórnanda stöðvarinnar. Í IAC velur það stjórnanda hópsins, sem tekur kallmerki sitt með sér |
| CLEARLOG | eyðir öllum QSO og QTC í dagbókinni, eftir að CANCELLA hefur verið skrifað til staðfestingar. Fyrst er tekið afrit við hlið dagbókarinnar (síðustu 5 haldast): ef afritið tekst ekki er engu eytt. Með mörgum stjórnendum aðeins frá aðalstöðinni |
| SAVELOGX | afrit af dagbókinni í rót drifs X (aðeins Windows), t.d. SAVELOGE; ef það tekst ekki er sagt frá því |
| tala | QSY: tíðni í kHz (eða aðeins kHz innan núverandi tíðnisviðs) |

| Mús | Hvar | Hvað hún gerir |
|---|---|---|
| smellur / hægri smellur | sendingarháttarhnappur | næsti sendingarháttur (á HF líka RTTY) / allir sendingarhættir |
| hægri smellur | F-hnappur | opnar fjölva þess hnapps, í þeirri röð sem er í notkun (RUN eða S&P) |
| smellur | tíðnisvið í röndinni | QSY á það tíðnisvið |
| smellur / Ctrl+smellur | staða magnarans | OPER/STBY / endurstilling viðvarana |
| hægri smellur | staða magnarans (SPE Expert) | spjald fyrir Expert |
| tvísmellur | lína í dagbók | breytir QSO-inu |
| smellur / hægri smellur | stöð meðal QSO «Da finire» (Ólokið) | setur tíðni, sendingarhátt og reiti aftur inn / snýr loftnetinu eða fjarlægir hana |
| smellur / hægri smellur | «↺ 30 s» í stikunni neðst | hlustar aftur á síðustu 30 sekúndurnar / vistar þær í skrá |
| smellur | kallmerki í Check partial | í kallmerkjareitinn |
| smellur | spot | QSY, sendingarháttur spotsins, kallmerki, S&P; annar smellur á spot með «UP 2» kveikir á split |
| smellur | merkið «CQ» í band map | fer aftur á CQ, eins og Ctrl+Q |
| smellur / Shift+smellur / hægri smellur | Testo ricevuto (Móttekinn texti) | kallmerki / skiptiupplýsingar / bókstafir ↔ tölustafir |
| Ctrl+smellur | kallmerki í Testo ricevuto (Móttekinn texti) (CW og RTTY) | í bið (kafli 5) |
| hægri smellur | móttekinn texti í CW, eða fjarri orðunum í RTTY | valmyndin «Hreinsa textann» |
| hægri smellur | bandmap | fjarlægir spot undir músinni, spot tíðnisviðsins eða öll; «… er frá…» |
| hægri smellur | lína í dagbókinni | breytir QSO-inu |
| Ctrl+hægri smellur | lína í dagbókinni | valmynd þess QSO: breyta, ekki telja, eyða, «… er frá…», hlusta aftur; og sýnilegar línur |
| hægri smellur | tómur hluti dagbókarinnar | sýnilegar línur; fyrir valið QSO: breyta, ekki telja, eyða, «… er frá…», hlusta aftur |
| smellur á − og +, músarhjól | CW-hraði við hlið TUNE | ±1 WPM |
| smellur, skrunhjól | fossrit | kaflar 7 og 8 |

## 17. Reglur: mánaðarleg athugun og innifaldar keppnir

### Innifaldar keppnir

Skilgreiningarnar eru 435 JSON-skrár í `data/contests/`; heildarlistinn, með Cabrillo-kóða, sendingarháttum og stöðu reglnanna, er í `docs/CONTEST.md`. Hver skilgreining kemur úr opinberu reglunum; þær sem merktar eru «da verificare» (þarf að staðfesta, um fimmtíu) þarf að bera saman við reglurnar fyrir keppnina. Listar yfir leyfileg gildi (héruð, ríki, deildir, sýslur…) eru í `data/lists/`; í sömu möppu má bæta við `.sec`-skrám N1MM og `.mlt`-skrám QARTest.

### Mánaðarleg athugun

Einu sinni í mánuði, tveimur mínútum eftir ræsingu og án truflunar, sækir forritið opinberu síður reglnanna (301 keppni hefur vistfang) og ber þær saman við síðasta skipti. Fyrsta athugunin skráir aðeins upphafsstöðuna.

- **Aiuto › Controlla adesso i regolamenti** (Hjálp › Athuga reglurnar núna): athugun strax (nokkrar mínútur).
- **Aiuto › Regolamenti cambiati…** (Hjálp › Breyttar reglur…): dagsetning síðustu athugunar og keppnirnar þar sem síðan hefur breyst; smellur á línu opnar opinberu síðuna. Farðu aftur yfir reglurnar og, ef þarf, stig og margfaldara.

Ef reglur hafa breyst segja skilaboð í stikunni neðst frá því.

## 18. Vandamál og greiningarskrár

### Villur

Óvænt villa lokar ekki forritinu: sendingin stöðvast, tilkynningin **Errore imprevisto** (Óvænt villa) birtist með ástæðunni og haldið er áfram.

Villur eru skrifaðar í `errori.log` í möppunni `diagnosi` í prófílnum (**Aiuto › Apri cartella della diagnosi**, Hjálp › Opna greiningarmöppu). Yfir 2 MB verður skráin `errori.log.1` og ný er opnuð.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Hjálp › Búa til greiningarskrá (til að senda forritaranum)…) vistar zip-skrá þar sem þú velur, með:

- `sistema.txt`: útgáfa, kerfi, örgjörvar, AVX2, hljóð, DeepRTTY, DeepCW, keppni, QSO, gagnagrunnar, stöð;
- `errori.log` (og `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: stillingarnar án lykilorða, lykla, netfanga, notenda og vistfanga.

Ekkert er sent sjálfkrafa: þú sendir zip-skrána sjálf(ur) ef þú vilt.

### Ítarleg skráning

**Aiuto › Registro dettagliato › Acceso** (Hjálp › Ítarleg skráning › Kveikt) skrifar í `dettaglio.log` (mappan `diagnosi`) hvað forritið gerir, með tímum og villum. Slökkt er á þessu í upphafi: kveiktu á því, endurtaktu vandann og búðu til greiningarskrána. Í sömu valmynd velurðu efnin (talstöð, hljóð, net, panadapter, keppni) og eyðir skráningunni.

Efnisflokkurinn **Öll spot og band map** skráir hverja línu frá cluster, spotin sem er hent ásamt ástæðu, færðar stöðvar, SSB?-merkin og smellina. Þetta eru margar línur: ef þeirra er ekki þörf skaltu slökkva á honum.

Tímar eru í UTC og eins línur sem koma þétt eru taldar. Mest eru geymdar 4 skrár, 5 MB hver. Lykilorð, lyklar og netföng eru fjarlægð og staðsetningarreiturinn styttur í 6 stafi; kallmerki og send skeyti standa eftir.

Ef forritið opnast ekki skaltu ræsa það með `--verboso`: það skráir allt frá fyrstu stundu, aðeins í það skipti. VHF-einingin skrifar í `dettaglio-vhf.log`.

### Algeng vandamál

| Vandamál | Hvað á að gera |
|---|---|
| «il PTT non è pronto» (PTT er ekki tilbúið) | PTT-tengið er ekki til staðar eða stöðin svarar ekki: athugaðu kapalinn og **PTT** í Impostazioni › Radio (Stillingar › Stöð). Við næstu skilaboð reynir forritið aftur |
| «Hamlib non trovata» (Hamlib fannst ekki) | Windows: Hamlib er í pakkanum; Linux: settu upp `libhamlib4`; macOS: Hamlib úr Homebrew; eða fylltu út **Cartella di Hamlib** (Hamlib-mappa) |
| «La porta del CAT è aperta da Hamlib» (CAT-tengið er opið hjá Hamlib) | kveiktu á **Porta condivisa (ponte interno)** (Sameiginlegt tengi (innri brú)) til að nota DTR/RTS á sama tengi |
| «CAT dottið út», tíðni í rauðu | stöðin svarar ekki: athugaðu snúru, straum og tengi. Dagbókin heldur áfram; staðfestu tíðnisviðið við fyrsta QSO (kafli 10) |
| «PTT ekki sleppt: athugaðu stöðina» | gáðu hvort stöðin er enn í sendingu og slökktu á henni ef þarf; Esc reynir aftur. Oft er þetta hátíðni í USB-snúrunni (kafli 10) |
| raðtengið opnast ekki á Linux | bættu notandanum í hópinn `dialout` |
| RTTY í FSK sendir ekki | athugaðu FSK-tengi og -línu, eða veldu AFSK |
| «WSJT-X non collegato» (WSJT-X ekki tengt) | tengi 2237 er í notkun hjá öðru forriti: notaðu multicast-vistfangið 224.0.0.1 |
| CW-afkóðari ekki tiltækur | hljóðinngangurinn kann að vera upptekinn: forritið reynir 5 sinnum; athugaðu hljóð-**Ingresso** (Inngangur) |
| svartur gluggi, flökt, frysting | **Disegno software** (Hugbúnaðarteiknun) í Radio, keyer e audio; eða ræstu með `--render=software` (eða `--render=wgl` fyrir OpenGL) |
| tölvan er hæg með afkóðara C | létti hamurinn fer sjálfkrafa í gang á tölvum án AVX2 með 1–2 örgjörva; breytan `YA_DEEPRTTY=low` þvingar hann fram, `full` tekur hann af |
| «Nessuna banca dati» (Enginn gagnagrunnur) | afritaðu Master.dta, MASTER.SCP eða call history í möppuna `dati`, eða sæktu MASTER.SCP úr valmyndinni |
| «Cluster non collegato» (Cluster ekki tengt) | veldu hnút og kveiktu á **Connetti all'avvio** (Tengjast við ræsingu); kallmerkið þarf að vera í Stazione (Stöð) |

### Prófanir án stöðvar

Umhverfisbreyturnar `YA_RTTY_WAV` og `YA_CW_WAV`, með slóð á WAV-skrá, virka sem hljóð stöðvarinnar, í rauntíma og endurtekið: þær eru notaðar til að prófa RTTY- og CW-afkóðarana án stöðvar.

## 19. Leyfi og þakkir

YA-CONTEST er frjáls hugbúnaður: GNU General Public License v3.0 eða síðari útgáfa (skráin `LICENSE`). Engin ábyrgð. Höfundur: IC8TEM.

| Hluti | Þakkir |
|---|---|
| RTTY-vél | IonoTTY eftir OK2ZAW (GPL-3) |
| Afkóðari C | DeepRTTY eftir e04, keyrður eins og í IonoSpotter |
| CW-afkóðari og -fossrit | CWKey eftir IZ0JNY (GPL-3), þróaður í samvinnu við IC8TEM; litaspjald úr IP-TRX-CTRL eftir IC8TEM |
| DeepCW | tauganet eftir e04 (deepcw-engine, MIT), flutt í C# af IZ0JNY, með ONNX Runtime (MIT, Microsoft) |
| CAT og snúningsmótorar | Hamlib (LGPL-2.1) |
| Snúningsmótorar og CALL3 | hugmyndir og reklar úr YA-ROT eftir IC8TEM |
| Icom um net | flutt úr wfview (GPL-3), sem sjálft byggir á kappanhang (HA2NON, ES1AKOS, W6EL) |
| Skjár Kenwood- og Yaesu-stöðva | skipanahandbækur Kenwood; snið (aðeins gögnin) úr wfview og n1mm-scope-bridge eftir N0RC (GPL-3), Yaesu_ACC_Spectrum eftir MM5AGM (GPL-3), open890 og ts890-n1mm-spectrum eftir G4IVV (MIT) |
| Fjarstöð IP-TRX-CTRL | samskiptaregla, dulkóðun, pörun, kóðari og Icom-skjár teknir úr IP-TRX-CTRL eftir IC8TEM (AGPL-3.0, endurnýtt af höfundi í YA-CONTEST undir GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), byggt á libopus frá Xiph.Org og fleirum |
| Italab | úr PC Controller 1K eftir IC8TEM |
| Þakkir | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Hljóð | miniaudio |
| Suðdeyfing í SSB | RNNoise 0.1.1 eftir Jean-Marc Valin, Xiph.Org og Mozilla (BSD-3-Clause, skráin `RNNOISE-BSD.txt`) |
| Lönd | cty.dat eftir AD1C (country-files.com) |
| CQ- og ITU-svæði | HB9HIL/hamradio-zones-geojson (MIT) |
| Kort tölfræðinnar | strandlínur og landamæri frá Natural Earth (almenningseign); stíll korts og call areas úr YA-PROP eftir IC8TEM (GPL-3), svæði leidd af vef Tim Makins, EI8IC |
| Sending til QLog | snið gagnagrunnsins og UDP-skilaboðanna fengið úr kóða QLog eftir OK1MLG (GPL-3) |
| Viðmót | Avalonia (MIT); leturgerðirnar Inter og Roboto Mono (SIL Open Font License) |
| Hugmyndir fyrir RTTY | MMTTY (AFC, ATC, fossrit), 2Tone eftir G3YYD (raised cosine, þöggun eins tóns, Repeat Match) |
| Talskilaboð | eins og í WavPTT |
| VHF-eining | ON4KST-spjall og aircraft scatter úr NBMODES-IC8TEM (GPL-3, IC8TEM); snið ON4KST-samskiptareglunnar úr KST4Contest eftir DO5AMF (GPL-3); UDP-snið AirScout eftir DL2ALF; bönd úr nafninu í spjallinu, hugmynd og dæmi úr wtKST eftir DL2ALF og DL8AAU (GPL-3); landslag Copernicus DEM (DLR, Airbus, ESB/ESA) |
| Innblástur | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Keppnisreglur | úr opinberum reglum skipuleggjenda |

**Aiuto › Informazioni e crediti** (Hjálp › Um forritið og þakkir) sýnir útgáfu og þakkir inni í forritinu.

## 20. VHF-eining: ON4KST-spjall og aircraft scatter

VHF-einingin er annað forrit, **YA-CONTEST-VHF**, ætlað fyrir annan skjá í VHF/UHF-keppnum. Hún er sett upp með YA-CONTEST (í Start-valmyndinni: «YA-CONTEST VHF») en ræsist aðeins ef YA-CONTEST er þegar í gangi: annars birtist viðvörun og hún lokast. Aðeins ein er opin í einu: ef þú opnar hana aftur segir viðvörun þér að hún sé þegar opin. Þannig helst aðalforritið létt. Í VHF-keppnum sem nota eitthvert af tíðnisviðum þessarar vinnustöðvar opnast hún sjálfkrafa, án þess að taka lyklaborðið, og lokast með forritinu. Í keppnum sem hafa líka HF-tíðnisvið opnast hún aðeins þegar stöðin fer á eitt af þeim tíðnisviðum frá 50 MHz og upp. Ef þú lokar henni sjálf(ur) kemur hún ekki aftur fyrr en þú skiptir um keppni. Hún er líka opnuð úr **Visualizza › Apri il modulo VHF** (Skoða › Opna VHF-eininguna); slökkt er á þessu í **Impostazioni › Modulo VHF da solo nei contest VHF** (Stillingar › VHF-eining sjálfkrafa í VHF-keppnum).

> ℹ Athugasemd: Tengingin milli forritanna tveggja er staðbundin (127.0.0.1, gátt 12071). Kveikt er á henni í **Impostazioni › Rete… › Collegamento modulo VHF** (Stillingar › Net… › Tenging VHF-einingar) (sjálfgefið kveikt).

### Það sem hún sækir til YA-CONTEST

- kallmerkið þitt og staðsetningu (locator), keppnina og tíðnisvið hennar;
- dagbókina: hverja þú hefur þegar haft samband við og á hvaða tíðnisviðum;
- tíðnisvið stöðvarinnar;
- kallmerkið sem þú ert að skrifa í reitinn: ef það er í spjallinu verður það valin stöð.

Úr einingunni geturðu sent valið kallmerki til YA-CONTEST (**Metti nel campo** (Setja í reitinn), eða tvísmellt á notandann) og snúið loftnetinu að honum (**Gira il rotore** (Snúa loftnetinu)); úr sked líka tíðnina og sendingarháttinn (sjá **Sked** hér á eftir). Lokatorinn fer inn sem tillaga, til staðfestingar. Ef fullgert en óskráð QSO er í reitunum varar fyrsta skipunin við og sú seinni er framkvæmd; í sendingu er skipunin ekki framkvæmd.

### Leiðsögn VHF-einingarinnar

**Procedura guidata** (Leiðsögn), við hliðina á **Impostazioni…** (Stillingar…), stillir eininguna eina síðu í einu: tengingu, spjall, viðvaranir, flugvélar, loftnet, hlustunarhring, landslag og tropo, panadapter, valfrjálsa eiginleika. Hún sýnir aðeins þær síður sem nýtast tíðnisviðum keppninnar og tengdum tækjum; **Mostra tutto** (Sýna allt) sýnir þær allar.

- **Avanti** (Áfram) staðfestir og vistar síðuna; **Salta** (Sleppa) skilur hana eftir eins og hún var.
- **Finisci dopo** (Ljúka síðar) (eða Esc) hættir og heldur því sem þú hefur staðfest; **Annulla** (Hætta við) setur allt aftur eins og það var.
- **Prova la chat** (Prófa spjallið) og **Prova le fonti** (Prófa heimildirnar) fara aðeins af stað við smell.
- Í fyrsta skipti stingur lína efst upp á henni, aldrei á meðan keppni stendur: **Comincia** (Byrja) opnar hana, **Togli questa riga** (Fjarlægja þessa línu) fjarlægir línuna fyrir fullt og allt.

### ON4KST-spjall

Þú þarft aðgang á on4kst.org (kallmerki og lykilorð). Skrifaðu þau í **Procedura guidata** (Leiðsögn) eða í **Impostazioni…** (Stillingar…) einingarinnar; lykilorðið fer ódulkóðað, svo notaðu lykilorð sem er aðeins fyrir spjallið. Herbergið er valið sjálfkrafa eftir tíðnisviði (50/70 MHz, 144/432 MHz, örbylgjur…) eða handvirkt, og stendur alltaf í stöðustikunni. Ef þú skiptir um tíðnisvið og annað herbergi þarf birtist **Passa a …** (Skipta yfir í …): aðeins er skipt ef þú ýtir á það.

- Til vinstri skilaboðin: í appelsínugulu þau til þín, í gulu þau frá valinni stöð, í gráu þín eigin.
- Til hægri notendurnir með staðsetningu, IARU-fjarlægð í km, stefnu, næsta aircraft scatter-glugga (✈) og tíðnisvið sem þegar er búið að hafa samband á. Í **grænu** þeir sem eftir er að ná á núverandi tíðnisviði, í **gráu** þeir sem þegar er búið að ná; skáletraðir þeir sem eru fjarverandi. **Nascondi già collegati** (Fela þá sem búið er að ná) tekur þá af listanum. Margir skrifa böndin í nafnið («Ronny 2m-9cm», «23/13/6/3», «SWL»): einingin sýnir þau á eftir «+», og með **ljósbláu** þá sem gefa aðeins upp önnur bönd. Fyrir ofan listann velur þú röðina (kallmerki, stefna, fjarlægð), mestu fjarlægð í km, **Nascondi assenti** (Fela fjarverandi) og **Solo questa banda** (Aðeins þetta band); þeir sem gefa ekki upp bönd eru alltaf áfram á listanum.
- **Enter** sendir skilaboðin; þegar kveikt er á **Diretto a …** (Beint til …) verða þau «/cq KALLMERKI …» aðeins fyrir stöðina sem þar stendur við hliðina. Því kallmerki breytir þú með því að velja stöð; á meðan þú skrifar breytist það ekki sjálfkrafa, ekki einu sinni þótt þú setjir annað kallmerki í reitinn í YA-CONTEST.
- **Hnappar tilbúnu skilaboðanna** (Sked núna, Ég kalla, Bíða, Takk…) skrifa textann í línuna: þú lest hann yfir og sendir hann sjálf(ur). Þeim er breytt í **Impostazioni…** (Stillingar…), einn í línu, «áletrun | texti», mest 12; í textanum gilda `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` og `{TIME+10}`. Tómur listi = enginn hnappur.
- Ef gögn QSO-sins eru í skilaboðunum í keppni (skýrsla með númeri eða lokator) segir viðvörun frá því, þar sem margar reglur banna að gefa þau í spjalli; til að senda þau þarf annað Enter.
- Ef þú ert að lesa gömul skilaboð færist listinn ekki til: **↓ N ný** fer neðst.
- Þegar einhver skrifar þér, eða spjallið dettur út, birtist gulur borði líka í YA-CONTEST: **Rispondi** (Svara) (Alt+O) undirbýr svarið. Ef skilaboð til annarrar stöðvar eru þegar í reitnum verða þau þar áfram og einingin segir frá því: sendu þau eða eyddu þeim, svaraðu síðan.

> ⚠ Varúð: Einingin skrifar aldrei sjálf í spjallið: öll skilaboð koma frá þér.

### Sked

Undir notendunum er spjaldið **Sked**. Einingin les skilaboðin milli þín og annarrar stöðvar (bein, eða opinber með kallmerkinu þínu) og greinir sked-tillögur með tíðni og tíma, til dæmis «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Hún skilur orð sem notuð eru um sked (tillögur, staðfestingar, «takk fyrir QSO», afboðanir, «eftir 5 mínútur», «núna») á ensku, ítölsku, þýsku (líka svissneskri, austurrískri og lúxemborgskri), frönsku (líka belgískri), hollensku/flæmsku, dönsku, sænsku, norsku, íslensku, finnsku, eistnesku, lettnesku, litháísku, pólsku, tékknesku, slóvakísku, slóvensku, króatísku, serbnesku, bosnísku, svartfellsku, makedónsku, búlgörsku, rússnesku, úkraínsku, hvítrússnesku, rúmensku, ungversku, albönsku, grísku, tyrknesku, spænsku, katalónsku, galisísku, basknesku, portúgölsku, maltnesku, írsku, velsku, georgísku og armensku (líka skrifað með latneskum stöfum og án kommustafa). Fyrir hvert sked: UTC-tími, kallmerki, lokator (úr skilaboðunum eða notendalistanum), tíðni, tíðnisvið, sendingarháttur og staða.

| Staða | Hvenær |
|---|---|
| proposto (lagt til) | önnur stöðvanna tveggja hefur lagt til tíðni og tíma |
| confermato (staðfest) | komið hefur «ok», «cfm», «rr», «va bene»… (líka í sömu skilaboðum og tillagan) |
| fatto (lokið) | QSO við þá stöð á því tíðnisviði er í dagbók YA-CONTEST, eða «tnx qso» hefur komið í spjallinu |
| scaduto (útrunnið) | 15 mínútur eru liðnar frá umsömdum tíma án QSO |
| annullato (hætt við) | önnur stöðvanna tveggja hefur afboðað í spjallinu |

- Þremur mínútum fyrir tímann (breytt í **Impostazioni…** (Stillingar…)) og á tímanum birtist gulur borði, hér og í YA-CONTEST, sem helst þar til þú svarar: **Vai** (Fara) (Alt+O), **Aspetta** (Bíða) í 2, 5 (Alt+P) eða 10 mínútur, eða ✕ (Alt+X). Lína skedsins verður **appelsínugul**, og á tímanum **fjólublá** í tvær mínútur. Með **Suono** (Hljóð) heyrist líka viðvörunarhljóð kerfisins.
- Viðvörun kemur fyrir staðfest sked og tillögur annarra, ekki fyrir þín eigin boð sem ekki hefur verið svarað: þau haldast í gulu og hverfa 5 mínútum eftir tímann.
- Viðvörun birtist líka ef minna en 5 mínútur eru á milli tveggja sked, eða ef QSO-ið er ekki komið eftir 5 mínútur: **Sposta …** (Færa …) og **Riprova…** (Reyna aftur…) undirbúa skilaboðin, þú sendir þau.
- **Vai** (Fara) (eða tvísmellur á línuna, eða Enter): YA-CONTEST fer á tíðni skedsins (þá raunverulegu: forritið sér um transverterinn), stillir sendingarháttinn, setur kallmerkið og lokatorinn í reitinn og snýr, með **Gira il rotore** (Snúa loftnetinu) virkt og snúning stilltan, loftnetinu að stöðinni. **Shift+smellur** á Vai (eða valmyndaratriðið með hægri hnappi) snýr um langleiðina. Í sendingu gerir **Vai** ekkert og viðvörunin helst.
- **Nuovo…** (Nýtt…), **Modifica…** (Breyta…) og **Elimina** (Eyða) (eða Del-lykillinn) eru fyrir sked sem samið var um munnlega, í síma eða í öðru spjalli. Með hægri hnappi geturðu líka breytt stöðunni.
- Sked eru vistuð fyrir hverja lotu, í möppunni `sked` í prófílnum: þegar sama dagbók er opnuð aftur finnurðu listann aftur.

> ℹ Athugasemd: Greiningin er varfærin: skilaboð án tíðni innan tíðnisviða keppninnar, eða án tíma eða sked-orðs (sked, QRV, pse, try, ok…), búa ekkert til. Ef sked vantar skaltu bæta því við með **Nuovo…** (Nýtt…).

### Aircraft scatter

Þegar stöð er valin leitar einingin að flugvélum sem á næstu 15 mínútum fara yfir útvarpssjóndeildarhring ykkar beggja, nálægt leiðinni (25 km gangur). Fyrir hverja sýnir hún upphaf, lengd, flug, flughæð, fjarlægð frá leiðinni og hæðarhorn séð frá þér og frá DX. Í fjólubláu gluggar sem eru opnir núna, í rauðu þeir sem opnast innan 3 mínútna. **Testo AS in chat** (AS-texti í spjall) undirbýr skilaboð með tíma sterkustu speglunarinnar eftir 2 til 15 mínútur, til að lesa yfir og senda; línan **Da proporre** (Til að stinga upp á) segir hvaða flugvél það er og klukkan hvað.

**Viðvörun um speglun.** Mínútu fyrir sterkustu speglunina til valinnar stöðvar birtist viðvörun, án hljóðs: **Scrivi in chat…** (Skrifa í spjallið…) (Alt+O) undirbýr skilaboðin. Loftnet og stöð hreyfast ekki. Slökkt er á þessu í **Impostazioni…** (Stillingar…), hlutanum **Avvisi** (Viðvaranir).

**Zona forte** segir í hve margar sekúndur flugvélin fer mjög nálægt línunni milli stöðvanna tveggja, þar sem speglunin er miklu sterkari: á miðri 650 km leið eru það um 5 km til hvorrar hliðar á 144 MHz og 1,7 km á 432 MHz. **Riflessi laterali (beta)**, sem kveikt er á í stillingunum, hjálpar þegar fjall lokar beinu línunni: það sýnir flugvélar utan línunnar sem báðar stöðvar sjá. Þið verðið báðir að beina að flugvélinni, ekki að hinni stöðinni; smellur á línuna snýr loftnetinu þínu. Tapið hefur tvö möt, bjartsýnt og varfærið, því mælingar vantar enn. Fjöll eru aðeins talin með Copernicus-landslaginu; með AirScout virkt birtist listinn ekki.

**Rain scatter og FM.** Á örbylgjum, þegar merkið endurkastast af regni, er SSB-tal oft óskýrt: í FM skilst það yfirleitt betur. Reglur IARU svæðis 1 leyfa CW, SSB og FM; aðrar keppnir takmarka FM við sum tíðnisvið, og forritið varar aðeins við þar sem það er ekki leyft (í Contest Romagna gildir það frá 10 GHz og upp). Skýrslu endurkastaðs merkis má enda á «s», til dæmis 59s; á «a» ef það berst um aurora.

Heimildir um flugvélar, reyndar í þessari röð:

| Heimild | Það sem þarf |
|---|---|
| VRS-þjónn (Virtual Radar Server) | vistfang, notandi og lykilorð; **Importa il file .feed di AirScout** (Flytja inn .feed-skrá AirScout) les þau úr skránni sem þú notar þegar með AirScout |
| airplanes.live | API-lykill (áskriftir kosta í dag) |
| adsb.fi | ekkert: opin gögn, aðeins til einkanota |
| OpenSky | client_id og client_secret aðgangsins þíns; fyrirspurnir nota daglegar inneignir |

Innskráningarupplýsingarnar haldast í skránni `modulo-vhf.json` í prófílnum þínum, á þessari tölvu: þær enda hvorki í dagbókum (logs) né greiningarskrám.

### AirScout

Ef þú notar AirScout eftir DL2ALF, kveiktu á þjóni þess í stillingum AirScout (UDP, gátt 9872): einingin biður það um leiðina að valinni stöð og sýnir næstu flugvélar með «möguleika» sínum (100 = nothæft núna, 50 = getur orðið það). **Mostra in AirScout** (Sýna í AirScout) opnar leiðina á korti þess. Ef AirScout svarar ekki í 30 sekúndur notar einingin innri útreikninginn.

### Landslag (Copernicus)

Án AirScout getur einingin líka athugað sjónlínu yfir landslagið, þína og DX að flugvélinni, með stafræna líkaninu Copernicus (GLO-90, um 90 m; GLO-30 eftir óskum). Reitirnir eru aðeins sóttir ef þú kveikir á **Scarica il terreno Copernicus** (Sækja Copernicus-landslag) og aðeins meðfram leiðinni; þeir haldast í möppunni `dem` í prófílnum. Í minni tekur landslagið mest 300 MB. Í **Impostazioni…** (Stillingar…), við liðinn **Terreno sul disco** (Landslag á diski), sérðu hversu mikið pláss það tekur og með **Svuota** (Tæma) eyðir þú því (fyrsti smellurinn biður um staðfestingu); svæðin sem þörf er á eru sótt aftur. Hæð loftnetsins þíns er skráð í **Procedura guidata** (Leiðsögn) eða í **Impostazioni…** (Stillingar…), þar sem k-stuðullinn er líka (4/3 sjálfgefið).

> ℹ Athugasemd: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### VHF-verkfæri: Tropo, Í geislanum, Fjölbanda, MS / EME

Neðst, við hliðina á flipanum **Aircraft scatter**, eru fimm hjálparflipar fyrir keppnina. Stillingarnar eru neðst í **Impostazioni…** (Stillingar…) einingarinnar, í hlutanum «Strumenti VHF» (VHF-verkfæri). Sá fyrsti, **Stefnuráðgjöf**, segir hvert borgar sig að snúa loftnetinu: hann leggur saman kílómetra þeirra stöðva sem eftir er að ná í hverja stefnu (ON4KST-spjallið, cluster, skeds næstu 10 mínútna og, með litlu vægi, lokatoragagnagrunnana) og færir nýlega hlustaðar stefnur neðar. **Snúa**, eða smellur á rósina, færir loftnetið þangað. **Hlustunarhringur** fer úr einni stefnu í aðra með tímunum sem þú skrifar (stefna/sekúndur, t.d. `325/60, 0/60`), með þeim sem sóttir eru **Úr bestu stefnunum** eða **Úr þéttsetnustu smáreitunum**: hann bíður meðan þú sendir eða kallmerki er í reitnum, og fer í bið ef þú snýrð loftnetinu á annan hátt. Áföngum í bönnuðum geirum er sleppt. Á meðan þú kallar CQ hreyfist loftnetið ekki sjálft, ekki einu sinni í hléunum, og hringurinn fer aftur af stað mínútu eftir síðasta CQ. Með **Snúa líka á meðan ég kalla CQ, eftir hver N CQ** (sjálfgefið slökkt, N = 3) gerir hann N CQ í hverja stefnu, hlustar allt hléið eftir það síðasta og snýr síðan; sjálfvirka CQ-ið bíður eftir að loftnetið sé komið, í mesta lagi eina og hálfa mínútu. Ef þú ýtir sjálf(ur) á F1 fer CQ-ið strax af stað. Við hlið hvers áfanga standa borgin og þeir 6 tákna smáreitir sem hafa flestar stöðvar í þá stefnu (t.d. «Roma JN61FU 23, JN61GV 23»), talið í gagnagrunni IARU-þjarkans (iaru.oevsv.at) innan 750 km frá þér; fjarlægðinni er breytt í **Smáreitir innan km**. **Allir smáreitir** opnar allan listann, reit fyrir reit og fyrir öll lönd: smellur snýr loftnetinu þangað. Þar fyrir neðan eru skref upp á **±1, ±2, ±5 og ±10** gráður, **frjáls snúningur** í báðar áttir og **STOP**. Með **Taka tropo-spána með** vega stöðvar lengra en 200 km þyngra þar sem tropo er opið. Gildir frá 144 MHz og upp; á 50 og 70 MHz með sínu haki; á HF er slökkt á því. Án mótors er þetta áminning um að snúa handvirkt.

**Tropo** — spá um veðrahvolfsútbreiðslu næstu 72 klukkustundir, reiknuð með vél **LIVETROPOVHF** frá IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): kort af tropo-vísitölu William Hepburn (dxinfocentre.com) og F5LEN (tropo.f5len.org) eru lesin lit fyrir lit og tekin sýni eftir stórbaugnum frá lokatornum þínum í átt að helstu löndum (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Norður-Afríka…). Í reitnum við hliðina á **Uppfæra** er uppsprettan valin: kortin tvö eða aðeins annað þeirra, eða **eigin (GFS)**, sem er sjálfgefin: «eigin» spá LIVETROPOVHF sem einingin reiknar úr sniðum GFS-líkansins (NOAA). Hún nær um 1000 km í kringum 4 tákna reitinn þinn, á 3 klukkustunda fresti í 3 daga, með sömu vísitölu frá 0 til 10, fyrir 144 MHz. Hún sækir um 1,5 MB á einni og hálfri mínútu, ef kveikt er á niðurhali, við hverja nýja keyrslu líkansins (fjórar á dag); svari NOAA ekki reynir hún Open-Meteo. Þunnar rásir nálægt jörðu geta farið fram hjá henni.

- Taflan hefur eina röð fyrir hverja stefnu (áttarhorn og fjarlægð) og einn dálk fyrir hverjar 6 klukkustundir; talan er meðalvísitalan á leiðinni, í litum skýringar Hepburns. «Fino a» (Allt að) er fjarlægðin sem meðaltalið helst 3 eða hærra.
- Rósin til vinstri sýnir sömu stefnur á tímanum sem valinn er í **Ora** (Klukkustund): litaði geislinn nær eins langt og rásin helst opin.
- Efst besta opnun sem búist er við, með áttarhorninu sem snúa á loftnetinu í og tíðnisviðunum sem prófa á (vísitala 2–4: 144; 4–6: líka 432; 6–8: líka 1296; frá 8: rás (duct), líka örbylgjur), takmarkað við tíðnisvið keppninnar.
- Smelltu á röð (eða á geislann): nánari upplýsingar og **Gira il rotore** (Snúa snúningsmótornum) í þá stefnu.
- Kortin eru sótt eins og LIVETROPOVHF gerir (sömu síður, sömu skrár, á 6 klukkustunda fresti) og geymd í möppunni `tropo` í prófílnum: ef einingin er opnuð aftur innan 6 klukkustunda eru þau ekki sótt aftur. Ef línan dettur út í miðju kafi haldast fyrri kortin fyrir þá tíma sem vantar og reynt er aftur eftir klukkustund. Ef þú tilgreinir möppu uppsetts **LIVETROPOVHF** og þar eru nýleg kort (mappan `Dati`), notar einingin þau án þess að sækja neitt; **Apri LIVETROPOVHF** (Opna LIVETROPOVHF) ræsir forritið fyrir heildarkortið og spot í rauntíma.

**Mappa tropo** (Tropo-kort), hnappurinn efst í einingunni, opnar glugga með spánni sem YA-CONTEST reiknar úr gögnum GFS-veðurlíkansins. Litirnir fara frá veiku upp í mjög sterkt: með örvunum skoðar þú næstu 24 klukkustundir, með hnöppunum efst skiptir þú um tíðnisvið. Glugginn tekur ekki lyklaborðið af QSO-reitnum og þú hefur hann þar sem þú vilt.

Um leið og hann opnast leitar einingin sjálf að leiðslulögum, þ.e. loftlögum sem bera merkið langt. Græn lína í átt að landi: líklegt leiðslulag; appelsínugul: mögulegt; fjólublá strikalína: ónóg gögn; grá og mjó: ekkert leiðslulag. Græn eða appelsínugul strikalína þýðir að leiðslulagið kemur síðar, á þeim tímum sem standa undir landinu. Með smelli á land lestu neðst milli hvaða hæða leiðslulagið er, hvort loftnetið þitt er inni í því, á hvaða tímum (UTC) og á hvaða tíðnisviðum. **Gira a…** (Snúa í…) snýr loftnetinu; það hreyfist aldrei af sjálfu sér.

Í fyrsta sinn tekur um tvær mínútur að sækja gögnin, og þú getur hætt við það; eftir það í mesta lagi einu sinni á 6 klukkustunda fresti. Í **Impostazioni…** (Stillingar…), í hlutanum «Strumenti VHF» (VHF-verkfæri), slekkur þú á hnappnum, sjálfvirku leitinni eða niðurhalinu, og skrifar landhæðina: ef hún er tóm gildir hæðin úr landslaginu sem þegar hefur verið sótt eða, ef það vantar, hæð líkansins, sem getur verið fjarri lagi nálægt ströndum og fjöllum. Möskvarnir eru um 100 km: spáin segir hvar á að reyna, en tryggir ekki sambandið.

> ℹ Athugasemd: Vísitalan er líkanaspá: staðfestu alltaf með vitum og spotum frá klasanum.

**Í geislanum** — hver er núna innan geisla loftnetsins. Áttarhornið kemur frá snúningsmótor YA-CONTEST (með **Segui il rotore** (Fylgja snúningsmótornum)); án snúningsmótors velur þú það handvirkt. Geislabreidd fyrir hvert tíðnisvið er stillt í **Impostazioni…** (Stillingar…) (sjálfgefið 30° á 144, 20° á 432, 12° á 1296). Á meðan einingin er opin gildir hún líka fyrir viðvörunina «utan geislans» í YA-CONTEST.

- Heimildir: notendur ON4KST-spjallsins (feitletraðir), spot frá klasanum frá 50 MHz og upp með lokator (úr athugasemdinni eða úr gagnagrunnunum), lokatoragagnagrunnar (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, úr sömu möppum og YA-CONTEST).
- Í gráu þeir sem þú hefur þegar haft samband við á núverandi tíðnisviði, í appelsínugulu með ★ nýir reitir; neðst listi yfir nýja reiti í þeirri stefnu. Röðun eftir stigum (nýir fyrst) eða eftir fjarlægð.
- Smellur á röð setur kallmerki og lokator í reit YA-CONTEST.

**Fjölbanda** — eftir hvert QSO birtast hærri tíðnisvið keppninnar með þeirri stöð: þegar gerð eða ógerð, hvar hún reynist virk (ON4KST-spjall núna, EME/GHz-gagnagrunnur, dagbækur fyrri keppna í dagbókamöppunni) og stigin (IARU-km). Smelltu á tíðnisvið til að undirbúa skilaboðin (sjálfgefið «QSY 432.200?», breytanlegt). **Invia in chat e crea gli sked** (Senda í spjall og búa til sked) sendir þau í einkaskilaboðum á ON4KST-spjallinu og bætir á Sked-listann færslu fyrir hvert ógert tíðnisvið (það fyrsta eftir 3 mínútur, síðan á 3 mínútna fresti); **Solo sked** (Aðeins sked) skrifar ekki í spjallið. Böndin sem stöðin gefur upp í nafni sínu í spjallinu eru merkt «dichiarata in chat» (gefið upp í spjallinu).

**MS / EME** — skrifaðu lokator mótstöðvarinnar (eða veldu stöð í spjallinu).

- Til vinstri næstu hámörk helstu loftsteinadrífanna (Kvaðrantítar, Lýrítar, Eta Akvarítar, Aríetítar og Zeta Perseítar að degi, Suður-Delta Akvarítar, Perseítar, Drakonítar, Óríonítar, Leonítar, Geminítar, Ursítar), með dagsetningu reiknaða á hverju ári út frá sólarlengd og ZHR úr dagatali IMO (International Meteor Organization). Smelltu á drífu til að velja hana.
- Í miðjunni, klukkustund fyrir klukkustund, staða geislapunktsins séð frá miðpunkti sambandsins og mat á afköstum (bestu tímarnir í gulu): geislapunkturinn þarf að vera ofan sjóndeildarhrings, helst í miðlungshæð og til hliðar við leiðina. Hliðin segir í hvora áttina á að færa loftnetið um nokkrar gráður.
- Til hægri Tunglið (áttarhorn og hæðarhorn frá þér og frá mótstöðinni) og EME-gluggar næstu 48 klukkustunda, þ.e. þegar Tunglið er ofan lágmarkshæðarhorns (sjálfgefið 5°) frá báðum stöðvum. Staða Tunglsins kemur frá LIVETROPOVHF (nákvæmni um 0,3°). Efst eru líka Doppler þíns eigin bergmáls og sá við mótstöðina, og **Elta Tunglið**, sem lætur snúningsmótor YA-CONTEST elta það (kafli 10, «Snúningsmótorar»).

### Panadapter í VHF-einingunni

Flipinn **Panadapter** (neðst, við hliðina á **Aircraft scatter**) sýnir sama panadapter og YA-CONTEST — róf, foss, aðdrátt, fastan kvarða, liti, merki frá klasa, ON4KST-spjalli (í fjólubláu) og skimmer — en á öðrum skjánum, ásamt spjallinu. **Stacca in una finestra** (Losa í glugga) flytur hann í sérstakan glugga; þegar honum er lokað fer hann aftur í flipann.

- **Aðeins eitt forrit í einu notar SDR-ið.** **Apri il panadapter** (Opna panadapter) biður YA-CONTEST um SDR-ið: þar lokast panadapterinn (og CW-móttakan frá SDR-inu) og SDR-ið opnast í einingunni. Ef þú opnar panadapterinn aftur í YA-CONTEST lokar einingin sínum og SDR-ið fer aftur til aðalforritsins; þegar einingunni er lokað losnar SDR-ið. Til að halda SDR-inu alltaf í aðalforritinu skaltu taka hakið af **Panadapter nel modulo VHF** (Panadapter í VHF-einingunni) í **Impostazioni › Radio, keyer e audio… › Panadapter** (Stillingar › Stöð, keyer og hljóð… › Panadapter): einingin fær nei með ástæðu.
- **Uppspretta og stillingar** (SDRplay, IC-7610, TCI eða ExtIO, mögnun, transverter, IF-tengi stöðvarinnar, hliðrun og umsnúningur IC-7610, rásir og þröskuldur skimmersins) haldast þær sem eru í YA-CONTEST: einingin fær þær með tengingunni. Í einingunni er aðeins valinn hraði fossins, meðaltalning, litir, kvarði, spot og skimmer.
- **YA-CONTEST framkvæmir smellina**: smellur = QSY, hægri smellur = split (TX á smelltu tíðninni; hægri smellur á rauðu línuna = split af), smellur á merki = QSY og kallmerki í reitinn eins og í band map. Sömu reglur gilda og í aðalforritinu: engin sending í vitasviðunum, engar skipanir meðan sent er.
- **CW- og RTTY-skimmer**: keyra í einingunni á I/Q sem einingin tekur á móti, hvor með sinn reit; kallmerkin fara í band map YA-CONTEST (SKM, vitar í rafgulu) og koma aftur á panadapterinn sem merki.

**IC-7610 yfir 50 MHz.** IC-7610 tekur á móti upp að 60 MHz (HF og 6 m). Frá 4 m og upp (70, 144, 432 MHz…) þarf transverter stöðvarinnar (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Stillingar › Stöð, keyer og hljóð… › Transverter › Tafla eftir tíðnisviði…)): kvarðinn sýnir þá raunverulegu tíðnina (millitíðni + sveifluvaki) og smellirnir fara aftur á millitíðnina. Ef transverterinn vantar, eða sveifluvaki hans færir tíðnisviðið ekki inn fyrir svið stöðvarinnar, birtist í stað kvarðans viðvörunin «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 yfir 50 MHz: transverter þarf fyrir tíðnisviðið …) með hnappnum **Apri le impostazioni…** (Opna stillingar…) (opnar flipann Transverter í YA-CONTEST); skimmerinn stöðvast meðan kvarðinn er ekki raunverulegur. Sama regla gildir í panadapter YA-CONTEST.
